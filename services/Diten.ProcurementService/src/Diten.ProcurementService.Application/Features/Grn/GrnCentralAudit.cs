using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Diten.BuildingBlocks.CentralAudit;
using Diten.ProcurementService.Application.Common;
using Diten.ProcurementService.Application.Features.Grn.Commands;
using Diten.ProcurementService.Application.Features.Grn.Validators;
using Diten.Shared.Core;

namespace Diten.ProcurementService.Application.Features.Grn;

/// <summary>
/// MOD-0142-FU01 §21 "Audited Events" (BL-501, path b): the central record each marked GRN command files. Category
/// <c>MasterData</c> (Platform's <c>AuditCategory</c> has no purchasing value — the MOD-0140 / INVENTORY choice), source
/// module <c>procurement-grn</c>, entity <c>GoodsReceipt</c>. The record never carries the request body, the token, the
/// <c>Idempotency-Key</c> value or the resolution note (AUD-001 §3). Only a command that SUCCEEDS and whose final state
/// write enlisted the row files it — a failed or half-way command leaves none (S-12: K2, no extra record).
/// </summary>
internal static class GrnCentralAudit
{
    public const string Category = "MasterData";
    public const string SourceModule = "procurement-grn";
    public const string Entity = "GoodsReceipt";

    public static CentralAuditMetadata Of(string operation) => new(Category, operation, Entity, SourceModule);
}

/// <summary>
/// MOD-0142-FU01 §4 <c>RequestFingerprint</c>: SHA-256 (hex) over the normalized request body AND the caller's user id
/// (r3, F-10). Normalized = trimmed text, canonical Decimal (<c>100</c> = <c>100.000</c>), lot number by TRACE's rule
/// (trim + upper case), enum members by name. The same key with another body or another user is
/// 409 <c>IDEMPOTENCY_KEY_REUSED</c>.
/// </summary>
internal static class GrnRequestFingerprint
{
    public static string Compute(RecordGrnCommand request, Guid userId)
    {
        var lines = (request.Lines ?? new List<GrnLineInput>()).Select(l => new SortedDictionary<string, object?>(StringComparer.Ordinal)
        {
            ["itemId"] = Text(l.ItemId),
            ["lotNumber"] = string.IsNullOrWhiteSpace(l.LotNumber) ? null : TraceLotRequest.Normalize(l.LotNumber),
            ["poLineId"] = Text(l.PoLineId),
            ["quantity"] = Quantity(l.Quantity),
            ["serialIds"] = l.SerialIds is { Count: > 0 } ? l.SerialIds : null,
            ["skuId"] = Text(l.SkuId),
            ["skuLevel"] = GrnValidationRules.TryParseSkuLevel(l.SkuLevel, out var level) ? level.ToString() : Text(l.SkuLevel),
            ["toStockStatus"] = GrnValidationRules.TryParseStockStatus(l.ToStockStatus, out var status) ? status.ToString() : Text(l.ToStockStatus),
            ["uomId"] = Text(l.UomId)
        }).ToList();

        var canonical = new SortedDictionary<string, object?>(StringComparer.Ordinal)
        {
            ["externalRef"] = Text(request.ExternalRef),
            ["lines"] = lines,
            ["locationId"] = Text(request.LocationId),
            ["poId"] = Text(request.PoId),
            ["sourceSystem"] = Text(request.SourceSystem),
            ["userId"] = userId.ToString("D"),
            ["warehouseId"] = Text(request.WarehouseId)
        };

        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(canonical))));
    }

    private static string? Text(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static string? Quantity(string? value)
        => GrnValidationRules.TryParseDecimal(value, out var parsed)
            ? (parsed / 1.000000000000000000000000000000m).ToString(CultureInfo.InvariantCulture)
            : Text(value);
}

/// <summary>§8.3 "Tarihler": every date GRN sends to INVENTORY is UTC and whole milliseconds, produced once.</summary>
internal static class GrnClock
{
    public static DateTimeOffset NowMs(TimeProvider clock)
    {
        var utc = clock.GetUtcNow().ToUniversalTime();
        return new DateTimeOffset(utc.Ticks - (utc.Ticks % TimeSpan.TicksPerMillisecond), TimeSpan.Zero);
    }
}

/// <summary>
/// A failed GRN answer: <c>errors[0]</c> is the code (the house envelope), <c>errorDetails</c> names the code again with its
/// text in the request's language (<see cref="GrnErrorText"/>, 7 languages) plus what the caller needs to act on.
/// </summary>
internal static class GrnFailure
{
    public static Response<T> Of<T>(string code, int status, string? language, IReadOnlyDictionary<string, object?>? extra = null)
    {
        var details = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["code"] = code,
            ["message"] = GrnErrorText.Message(code, language)
        };
        if (extra is not null)
        {
            foreach (var pair in extra)
            {
                details[pair.Key] = pair.Value;
            }
        }

        return Response<T>.Fail(code, status, details);
    }
}
