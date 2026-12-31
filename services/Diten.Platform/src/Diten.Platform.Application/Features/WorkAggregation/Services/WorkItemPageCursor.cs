using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Diten.Platform.Application.Features.WorkAggregation.Queries;

namespace Diten.Platform.Application.Features.WorkAggregation.Services;

/// <summary>
/// MOD-0024-FU01 §4.3 — where a page ended: the sort key of its last item, and which question it was a page of.
///
/// <para><b>A position, not an offset.</b> The next page is what sorts AFTER this key, so an item that finishes between
/// two requests cannot shift the rest by one and hide a row.</para>
///
/// <para><b>Not signed, deliberately.</b> A cursor whose position was edited is a valid question about another place in
/// the caller's OWN list — the list is rebuilt for the caller on every request — so there is nothing for a signature to
/// protect. What is refused is a cursor that cannot be read, is of another generation, or belongs to another filter:
/// answering that last one would be a silently wrong page.</para>
/// </summary>
public sealed record WorkItemPageCursor(WorkItemPageCursor.SortKey Position, string FilterDigest)
{
    private const int Version = 1;

    /// <summary>The cursor that continues after <paramref name="last"/>.</summary>
    public static WorkItemPageCursor After(WorkItemProjectionDto last, WorkItemPageFilter filter)
        => new(SortKey.Of(last), DigestOf(filter));

    public string Encode()
        => Convert.ToBase64String(JsonSerializer.SerializeToUtf8Bytes(
                new Wire(Version, Position.DueAtTicks, Position.ProviderCode, Position.Id, FilterDigest)))
            .TrimEnd('=').Replace('+', '-').Replace('/', '_');

    /// <summary>True only for a cursor this generation wrote for exactly this question.</summary>
    public static bool TryRead(string? raw, WorkItemPageFilter filter, out WorkItemPageCursor? cursor)
    {
        cursor = Decode(raw);
        if (cursor is null || cursor.FilterDigest != DigestOf(filter))
        {
            cursor = null;
            return false;
        }

        return true;
    }

    private static WorkItemPageCursor? Decode(string? raw)
    {
        if (string.IsNullOrEmpty(raw))
        {
            return null;
        }

        try
        {
            var base64 = raw.Replace('-', '+').Replace('_', '/');
            var wire = JsonSerializer.Deserialize<Wire>(
                Convert.FromBase64String(base64.PadRight((base64.Length + 3) / 4 * 4, '=')));

            return wire is { Version: Version, ProviderCode: not null, Id: not null, FilterDigest: not null }
                   && wire.DueAtTicks >= DateTimeOffset.MinValue.UtcTicks
                   && wire.DueAtTicks <= DateTimeOffset.MaxValue.UtcTicks
                ? new WorkItemPageCursor(new SortKey(wire.DueAtTicks, wire.ProviderCode, wire.Id), wire.FilterDigest)
                : null;
        }
        catch (Exception ex) when (ex is FormatException or JsonException)
        {
            return null;
        }
    }

    // The question, without its page size: asking for the rest in smaller pages is still the same question.
    private static string DigestOf(WorkItemPageFilter filter)
        => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join(
            '|',
            filter.Scope,
            filter.Tab,
            filter.Status,
            filter.Segment,
            filter.SlaRiskOnly,
            filter.DueBefore?.UtcTicks))), 0, 16);

    /// <summary>
    /// The page's TOTAL order: due date (none last), then provider code, then id. The two tie-breaks are ordinal so the
    /// order does not depend on the server's culture; without them, items due at the same instant could swap between two
    /// requests, and one of them would be shown twice while another is never shown.
    /// </summary>
    public readonly record struct SortKey(long DueAtTicks, string ProviderCode, string Id) : IComparable<SortKey>
    {
        public static SortKey Of(WorkItemProjectionDto item)
            => new((item.DueAt ?? DateTimeOffset.MaxValue).UtcTicks, item.Source.ProviderCode, item.Id ?? string.Empty);

        public int CompareTo(SortKey other)
        {
            var byDueAt = DueAtTicks.CompareTo(other.DueAtTicks);
            if (byDueAt != 0)
            {
                return byDueAt;
            }

            var byProvider = string.CompareOrdinal(ProviderCode, other.ProviderCode);
            return byProvider != 0 ? byProvider : string.CompareOrdinal(Id, other.Id);
        }
    }

    private sealed record Wire(
        [property: JsonPropertyName("v")] int Version,
        [property: JsonPropertyName("d")] long DueAtTicks,
        [property: JsonPropertyName("p")] string? ProviderCode,
        [property: JsonPropertyName("i")] string? Id,
        [property: JsonPropertyName("f")] string? FilterDigest);
}
