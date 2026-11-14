using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Diten.InventoryService.Application.Common;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Ports;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Entities;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Repositories;

namespace Diten.InventoryService.Application.Features.ThirdPartyLogistics.Services;

/// <summary>
/// What every MOD-0179 command shares (the MOD-0181 / MOD-0180 / MOD-0182 support pattern, own copy so the modules stay apart): the caller
/// scope and name, the clock, the request language and its texts, the idempotency-key and If-Match rules (draft §1 rules 6–7), the request
/// fingerprint, the command idempotency record with its replay, the keyed transaction and the refusals.
/// </summary>
public sealed partial class ThirdPartySupport
{
    public const string DateTimeFormat = "yyyy-MM-dd'T'HH:mm:ss.fff'Z'";

    private static readonly JsonSerializerOptions StoredJson = new(JsonSerializerDefaults.Web) { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };

    private readonly ITenantContext _tenant;
    private readonly ICorrelationContext _correlation;
    private readonly ThirdPartyTime _clock;
    private readonly IThirdPartyRequestLanguage _language;
    private readonly IThirdPartyRepository _repository;
    private readonly IPostingActorName? _actorName;

    public ThirdPartySupport(ITenantContext tenant, ICorrelationContext correlation, ThirdPartyTime clock, IThirdPartyRequestLanguage language,
        IThirdPartyRepository repository, IPostingActorName? actorName = null)
    {
        _tenant = tenant;
        _correlation = correlation;
        _clock = clock;
        _language = language;
        _repository = repository;
        _actorName = actorName;
    }

    public Guid UserId => _tenant.UserId;

    /// <summary>The acting user's display name (the token's name); the user id when the token carries none.</summary>
    public string UserName => TokenName ?? _tenant.UserId.ToString("D");

    /// <summary>The token name of the acting user; null when the token carries none.</summary>
    public string? TokenName => _actorName?.Current is { Length: > 0 } name ? name : null;

    public Guid CorrelationId => _correlation.CorrelationId;

    public DateTimeOffset Now() => _clock.Now();

    /// <summary>One of the seven languages; English for anything else.</summary>
    public string Language => ThirdPartyText.Normal(_language.Current);

    public string Text(string key, params object?[] args) => ThirdPartyText.Of(Language, key, args);

    // ── refusals (the message is the code's text in the request language) ──────────────────────────────────

    public Response<T> Fail<T>(string code, int status, IReadOnlyDictionary<string, object?>? details = null)
        => Response<T>.Fail(code, Text(ThirdPartyText.ErrorKey(code)), status, details);

    /// <summary>400 <c>VALIDATION_FAILED</c> with what is wrong.</summary>
    public Response<T> Invalid<T>(string detail)
        => Response<T>.Fail(ThirdPartyErrorCodes.ValidationFailed, Text(ThirdPartyText.ErrorKey(ThirdPartyErrorCodes.ValidationFailed), detail), 400);

    public Response<T> KeyReused<T>() => Fail<T>(InventoryErrorCodes.IdempotencyKeyReused, 400);

    public Response<T> NotFound<T>() => Fail<T>(ThirdPartyErrorCodes.NotFound, 404);

    public Response<T> Conflict<T>() => Fail<T>(ThirdPartyErrorCodes.Conflict, 409);

    public Response<T> InvalidState<T>(string status)
        => Fail<T>(ThirdPartyErrorCodes.InvalidState, 409, new Dictionary<string, object?> { ["status"] = status });

    public Response<T> Unavailable<T>() => Fail<T>(ThirdPartyErrorCodes.InventoryUnavailable, 503);

    // ── command idempotency (pack §4.8, §8.1) ─────────────────────────────────────────────────────────────

    /// <summary>
    /// The caller's earlier use of this key for this operation: null = not used; otherwise the FIRST answer (its status and body), or — when
    /// the fingerprint differs — 400. Looked up BEFORE existence, If-Match, state and uniqueness (pack §8.1; AC-8).
    /// </summary>
    public async Task<Response<T>?> ReplayAsync<T>(string op, string key, string fingerprint, CancellationToken ct) where T : class
    {
        var earlier = await _repository.FindRequestAsync(UserId, op, key, ct);
        if (earlier is null) return null;
        return earlier.RequestFingerprint == fingerprint
            ? Response<T>.Success(FromStored<T>(earlier.ResponseBody), earlier.ResponseStatus)
            : KeyReused<T>();
    }

    /// <summary>
    /// A command's keyed write: <paramref name="write"/> (false = it changed nothing — the version moved) and the idempotency record of
    /// <paramref name="answer"/>, in ONE transaction. True = written; false = lost (the version moved, or a concurrent twin stored the key
    /// first) — the caller re-reads the key before answering 409. Any other unique-index refusal surfaces to the caller.
    /// </summary>
    public async Task<bool> SaveAsync<T>(string op, string key, string fingerprint, Guid entityId, int status, T answer,
        Func<IThirdPartyWriteSession, CancellationToken, Task<bool>> write, CancellationToken ct) where T : class
    {
        var record = new ThirdPartyCommandRequest
        {
            Id = Guid.NewGuid(),
            CreatedAt = Now(),
            Version = 1,
            RequestOp = op,
            ActorUserId = UserId,
            IdempotencyKey = key,
            RequestFingerprint = fingerprint,
            TargetId = entityId,
            ResponseStatus = status,
            ResponseBody = ToStored(answer)
        };

        try
        {
            var outcome = await _repository.InTransactionAsync(async (session, tx) =>
            {
                if (!await write(session, tx)) return new ThirdPartyWriteOutcome(0, entityId);
                await session.InsertRequestAsync(record, tx);
                return new ThirdPartyWriteOutcome(1, entityId);
            }, ct);
            return outcome.Affected == 1;
        }
        catch (ThirdPartyDuplicateException ex) when (ex.Index == ThirdPartyUniqueIndex.CommandRequest)
        {
            return false;
        }
    }

    public static string ToStored<T>(T body) where T : class => JsonSerializer.Serialize(body, StoredJson);

    public static T FromStored<T>(string body) where T : class
        => JsonSerializer.Deserialize<T>(body, StoredJson) ?? throw new InvalidOperationException("A stored answer could not be read.");

    // ── request rules ─────────────────────────────────────────────────────────────────────────────────────

    /// <summary>Draft §1 rule 6: header and body key both present, equal after trim, 8–100 characters.</summary>
    public static string? KeyError(string? header, string? body, out string key)
    {
        key = body?.Trim() ?? string.Empty;
        var headerKey = header?.Trim();
        if (string.IsNullOrEmpty(headerKey) || key.Length == 0)
            return "Both the Idempotency-Key header and body idempotencyKey are required.";
        if (!string.Equals(headerKey, key, StringComparison.Ordinal))
            return "The Idempotency-Key header must equal body idempotencyKey.";
        return key.Length is < ThirdPartyContract.MinIdempotencyKeyLength or > ThirdPartyContract.MaxIdempotencyKeyLength
            ? $"idempotencyKey must be {ThirdPartyContract.MinIdempotencyKeyLength}-{ThirdPartyContract.MaxIdempotencyKeyLength} characters."
            : null;
    }

    /// <summary><c>W/"n"</c> or <c>"n"</c> → n; anything else → −1 (never matches → 409).</summary>
    public static int ExpectedVersion(string? ifMatch)
    {
        var match = ifMatch is null ? Match.Empty : ETag().Match(ifMatch.Trim());
        return match.Success && int.TryParse(match.Groups[1].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var v) ? v : -1;
    }

    [GeneratedRegex("^(?:W/)?\"([0-9]{1,9})\"$")]
    private static partial Regex ETag();

    /// <summary>
    /// SHA-256 over the named fields (order-sensitive): operation + target + normalized body; no header enters. v1.0 requests carry no secret
    /// value, so the fingerprint covers the whole body (pack §4.8).
    /// </summary>
    public static string Fingerprint(params (string Name, string? Value)[] fields)
    {
        var text = string.Join("\n", fields.Select(f => $"{f.Name}={f.Value ?? "\u0000"}"));
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
    }

    /// <summary>Ids as one fingerprint value: sorted, so the order of a set does not matter.</summary>
    public static string Ids(IEnumerable<Guid> ids) => string.Join(",", ids.Select(id => id.ToString("D")).Order(StringComparer.Ordinal));

    public static bool TryParseId(string? raw, out Guid id)
        => Guid.TryParseExact(raw, "D", out id) && string.Equals(raw, id.ToString("D"), StringComparison.Ordinal);

    public static string? Trimmed(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    public static string Wire(DateTimeOffset value) => value.UtcDateTime.ToString(DateTimeFormat, CultureInfo.InvariantCulture);

    public static string? Wire(DateTimeOffset? value) => value is null ? null : Wire(value.Value);

    public static string Int(int value) => value.ToString(CultureInfo.InvariantCulture);

    public static string Number(decimal value) => value.ToString(CultureInfo.InvariantCulture);

    /// <summary>An exact enum name (no number, no other casing).</summary>
    public static bool IsName<TEnum>(string? value) where TEnum : struct, Enum
        => Enum.TryParse<TEnum>(value, false, out var parsed) && Enum.IsDefined(parsed) && value == parsed.ToString();

    /// <summary>The enum values of a repeatable query parameter; null = one of them is not an exact name.</summary>
    public static IReadOnlyList<TEnum>? Names<TEnum>(IEnumerable<string> raw) where TEnum : struct, Enum
    {
        var values = new List<TEnum>();
        foreach (var item in raw)
        {
            if (!IsName<TEnum>(item)) return null;
            values.Add(Enum.Parse<TEnum>(item));
        }

        return values;
    }
}

/// <summary>Paging of the MOD-0179 lists: page ≥ 1 (default 1), pageSize 1–200 (default 25). Not numbers → null (400).</summary>
public static class ThirdPartyPaging
{
    public static (int Page, int PageSize)? Parse(string? page, string? pageSize)
    {
        var p = 1;
        var s = ThirdPartyContract.DefaultPageSize;
        if (page is not null && (!int.TryParse(page, NumberStyles.None, CultureInfo.InvariantCulture, out p) || p < 1))
            return null;
        if (pageSize is not null && (!int.TryParse(pageSize, NumberStyles.None, CultureInfo.InvariantCulture, out s) || s is < 1 or > ThirdPartyContract.MaxPageSize))
            return null;
        return (p, s);
    }
}
