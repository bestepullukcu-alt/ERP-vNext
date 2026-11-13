using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Diten.InventoryService.Application.Common;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode.Ports;
using Diten.InventoryService.Domain.Barcode.Entities;
using Diten.InventoryService.Domain.Barcode.Repositories;

namespace Diten.InventoryService.Application.Features.Barcode.Services;

/// <summary>
/// What every MOD-0182 command shares (the MOD-0181 <c>CycleCountSupport</c> / MOD-0180 <c>WaveSupport</c> pattern, own copy so the modules
/// stay apart): the caller scope and name, the clock, the request language and its texts, the idempotency-key and If-Match rules (draft §1
/// rules 6–7), the request fingerprint, the command idempotency record and the refusals.
/// </summary>
public sealed partial class BarcodeSupport
{
    public const string DateTimeFormat = "yyyy-MM-dd'T'HH:mm:ss.fff'Z'";

    private static readonly JsonSerializerOptions StoredJson = new(JsonSerializerDefaults.Web) { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };

    private readonly ITenantContext _tenant;
    private readonly ICorrelationContext _correlation;
    private readonly BarcodeTime _clock;
    private readonly IBarcodeRequestLanguage _language;
    private readonly IPostingActorName? _actorName;

    public BarcodeSupport(ITenantContext tenant, ICorrelationContext correlation, BarcodeTime clock, IBarcodeRequestLanguage language,
        IPostingActorName? actorName = null)
    {
        _tenant = tenant;
        _correlation = correlation;
        _clock = clock;
        _language = language;
        _actorName = actorName;
    }

    public Guid UserId => _tenant.UserId;

    /// <summary>The acting user's display name (the token's name); the user id when the token carries none.</summary>
    public string UserName => _actorName?.Current is { Length: > 0 } name ? name : _tenant.UserId.ToString("D");

    public Guid LegalEntityId => _tenant.LegalEntityId;

    public Guid CorrelationId => _correlation.CorrelationId;

    public DateTimeOffset Now() => _clock.Now();

    /// <summary>One of the seven languages (AC-28); English for anything else.</summary>
    public string Language => BarcodeText.Normal(_language.Current);

    public string Text(string key, params object?[] args) => BarcodeText.Of(Language, key, args);

    // ── refusals (the message is the code's text in the request language) ──────────────────────────────────

    public Response<T> Fail<T>(string code, int status, IReadOnlyDictionary<string, object?>? details = null)
        => Response<T>.Fail(code, Text(BarcodeText.ErrorKey(code)), status, details);

    public Response<T> Invalid<T>(string detail)
        => Response<T>.Fail(InventoryErrorCodes.InvalidRequest, Text(BarcodeText.ErrorKey(InventoryErrorCodes.InvalidRequest), detail), 400);

    public Response<T> KeyReused<T>() => Fail<T>(InventoryErrorCodes.IdempotencyKeyReused, 400);

    public Response<T> Conflict<T>() => Fail<T>(BarcodeErrorCodes.Conflict, 409);

    public Response<T> Unavailable<T>() => Fail<T>(BarcodeErrorCodes.InventoryUnavailable, 503);

    public Response<T> DeviceKeyInvalid<T>() => Fail<T>(BarcodeErrorCodes.DeviceKeyInvalid, 403);

    // ── command idempotency (pack §4.11, §8.1) ────────────────────────────────────────────────────────────

    /// <summary>
    /// The idempotency record of a command: the operation, the caller, the key, the fingerprint and the SECRET-FREE answer. The body type is
    /// the answer's stored shape — it has no member for a device key, a pairing code or a PIN, so none can be written here.
    /// </summary>
    public BarcodeCommandRequest Request<TStored>(string op, string key, string fingerprint, Guid? targetId, int status, TStored body, DateTimeOffset at)
        where TStored : class => new()
    {
        Id = Guid.NewGuid(),
        CreatedAt = at,
        RequestOp = op,
        ActorUserId = UserId,
        IdempotencyKey = key,
        RequestFingerprint = fingerprint,
        TargetId = targetId,
        ResponseStatus = status,
        ResponseBody = ToStored(body)
    };

    public static string ToStored<T>(T body) where T : class => JsonSerializer.Serialize(body, StoredJson);

    public static T FromStored<T>(string body) where T : class
        => JsonSerializer.Deserialize<T>(body, StoredJson) ?? throw new InvalidOperationException("A stored answer could not be read.");

    /// <summary>
    /// The caller's earlier use of this key for this operation: null = not used; otherwise the stored record, or — when the fingerprint
    /// differs — a 400. Looked up BEFORE existence, If-Match, state and uniqueness (draft §1 rule 6).
    /// </summary>
    public async Task<(BarcodeCommandRequest? Earlier, Response<T>? Reused)> EarlierAsync<T>(IBarcodeRepository repository, string op, string key,
        string fingerprint, CancellationToken ct)
    {
        var earlier = await repository.FindRequestAsync(UserId, op, key, ct);
        if (earlier is null) return (null, null);
        return earlier.RequestFingerprint == fingerprint ? (earlier, null) : (null, KeyReused<T>());
    }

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
        return key.Length is < BarcodeContract.MinIdempotencyKeyLength or > BarcodeContract.MaxIdempotencyKeyLength
            ? $"idempotencyKey must be {BarcodeContract.MinIdempotencyKeyLength}-{BarcodeContract.MaxIdempotencyKeyLength} characters."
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
    /// SHA-256 over the named fields (order-sensitive): operation + target + normalized body; no header enters. A PIN is NEVER a field here
    /// (pack §8.1, r4 F-3) — the callers pass their field lists without one, and <c>BarcodeArchitectureTests</c> reads those lists.
    /// </summary>
    public static string Fingerprint(params (string Name, string? Value)[] fields)
    {
        var text = string.Join("\n", fields.Select(f => $"{f.Name}={f.Value ?? "\u0000"}"));
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
    }

    public static bool TryParseId(string? raw, out Guid id)
        => Guid.TryParseExact(raw, "D", out id) && string.Equals(raw, id.ToString("D"), StringComparison.Ordinal);

    public static string? Trimmed(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    public static string Wire(DateTimeOffset value) => value.UtcDateTime.ToString(DateTimeFormat, CultureInfo.InvariantCulture);

    public static string? Wire(DateTimeOffset? value) => value is null ? null : Wire(value.Value);

    public static string Int(int value) => value.ToString(CultureInfo.InvariantCulture);
}

/// <summary>Paging of the MOD-0182 lists: page ≥ 1 (default 1), pageSize 1–200 (default 25). Not numbers → null (400).</summary>
public static class BarcodePaging
{
    public static (int Page, int PageSize)? Parse(string? page, string? pageSize)
    {
        var p = 1;
        var s = BarcodeContract.DefaultPageSize;
        if (page is not null && (!int.TryParse(page, NumberStyles.None, CultureInfo.InvariantCulture, out p) || p < 1))
            return null;
        if (pageSize is not null && (!int.TryParse(pageSize, NumberStyles.None, CultureInfo.InvariantCulture, out s) || s is < 1 or > BarcodeContract.MaxPageSize))
            return null;
        return (p, s);
    }
}
