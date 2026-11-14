using System.Globalization;
using System.Text.RegularExpressions;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Entities;
using Diten.InventoryService.Domain.ThirdPartyLogistics.Enums;

namespace Diten.InventoryService.Domain.ThirdPartyLogistics.Rules;

/// <summary>
/// The pure rules of a 3PL partner link (pack §4.1, §8.2, §12): the state machine Active ⇄ Suspended, the reason of a transition, the
/// warehouse count and the note. No I/O.
/// </summary>
public static class ThirdPartyPartnerRules
{
    public const int MinReasonLength = 10;
    public const int MaxReasonLength = 500;
    public const int MinWarehouses = 1;
    public const int MaxWarehouses = 20;
    public const int MaxContractNoteLength = 2000;
    public const int MaxPersonNameLength = 120;

    /// <summary>The trimmed reason of a suspension / activation / channel close / open when it is 10..500 characters; otherwise null.</summary>
    public static string? Reason(string? raw)
    {
        var trimmed = raw?.Trim();
        return trimmed is { Length: >= MinReasonLength and <= MaxReasonLength } ? trimmed : null;
    }

    public static bool CanSuspend(ThirdPartyPartnerStatus status) => status == ThirdPartyPartnerStatus.Active;

    public static bool CanActivate(ThirdPartyPartnerStatus status) => status == ThirdPartyPartnerStatus.Suspended;

    /// <summary>1..20 ids, none empty, none repeated.</summary>
    public static bool AreWarehouseIds(IReadOnlyList<Guid>? ids)
        => ids is { Count: >= MinWarehouses and <= MaxWarehouses } && ids.All(id => id != Guid.Empty) && ids.Distinct().Count() == ids.Count;

    /// <summary>False when the note is longer than 2000 characters; <paramref name="note"/> is the trimmed note or null.</summary>
    public static bool ContractNote(string? raw, out string? note)
    {
        note = string.IsNullOrWhiteSpace(raw) ? null : raw.Trim();
        return note is null || note.Length <= MaxContractNoteLength;
    }

    /// <summary>False when the name is longer than 120 characters; <paramref name="name"/> is the trimmed name or null.</summary>
    public static bool PersonName(string? raw, out string? name)
    {
        name = string.IsNullOrWhiteSpace(raw) ? null : raw.Trim();
        return name is null || name.Length <= MaxPersonNameLength;
    }
}

/// <summary>Pack §4.1.1 (M-2) — the partner thresholds: the defaults of owner decision Q-6 and the allowed ranges.</summary>
public static partial class ThirdPartyThresholdRules
{
    public const int DefaultShipmentConfirmMaxMinutes = 120;
    public const int DefaultReceiptConfirmMaxMinutes = 240;
    public const int DefaultStockReportMaxAgeHours = 26;
    public const decimal DefaultErrorRateTargetPercent = 1.0m;

    public const int MinConfirmMinutes = 5;
    public const int MaxShipmentConfirmMinutes = 2880;
    public const int MaxReceiptConfirmMinutes = 10080;
    public const int MinStockReportHours = 1;
    public const int MaxStockReportHours = 168;

    public static ThirdPartyThresholds Defaults() => new()
    {
        ShipmentConfirmMaxMinutes = DefaultShipmentConfirmMaxMinutes,
        ReceiptConfirmMaxMinutes = DefaultReceiptConfirmMaxMinutes,
        StockReportMaxAgeHours = DefaultStockReportMaxAgeHours,
        StockReportExpectedLocalTime = null,
        ErrorRateTargetPercent = DefaultErrorRateTargetPercent
    };

    /// <summary>null = every threshold is inside its range; otherwise what is wrong (the first failure).</summary>
    public static string? Error(int shipmentConfirmMaxMinutes, int receiptConfirmMaxMinutes, int stockReportMaxAgeHours, string? stockReportExpectedLocalTime,
        decimal errorRateTargetPercent)
    {
        if (shipmentConfirmMaxMinutes is < MinConfirmMinutes or > MaxShipmentConfirmMinutes)
            return Range("shipmentConfirmMaxMinutes", MinConfirmMinutes, MaxShipmentConfirmMinutes);
        if (receiptConfirmMaxMinutes is < MinConfirmMinutes or > MaxReceiptConfirmMinutes)
            return Range("receiptConfirmMaxMinutes", MinConfirmMinutes, MaxReceiptConfirmMinutes);
        if (stockReportMaxAgeHours is < MinStockReportHours or > MaxStockReportHours)
            return Range("stockReportMaxAgeHours", MinStockReportHours, MaxStockReportHours);
        if (stockReportExpectedLocalTime is not null && !LocalTime().IsMatch(stockReportExpectedLocalTime))
            return "stockReportExpectedLocalTime must be HH:mm.";
        if (errorRateTargetPercent is < 0m or > 100m || decimal.Round(errorRateTargetPercent, 1) != errorRateTargetPercent)
            return "errorRateTargetPercent must be 0-100 with at most one decimal.";
        return null;
    }

    private static string Range(string name, int min, int max)
        => string.Create(CultureInfo.InvariantCulture, $"{name} must be {min}-{max}.");

    [GeneratedRegex("^([01][0-9]|2[0-3]):[0-5][0-9]$")]
    private static partial Regex LocalTime();
}

/// <summary>
/// Pack §8.10.1 (Q-9; AC-61) — a 3PL warehouse holds its stock in EXACTLY ONE active stockable location. Pure: the caller counts the
/// warehouse's active stockable descendants in LOCATION and this rule says what the count means.
/// </summary>
public static class ThirdPartyLocationRule
{
    public static ThirdPartyLocationRuleState Evaluate(int activeStockableLocations)
        => activeStockableLocations == 1 ? ThirdPartyLocationRuleState.Valid
            : activeStockableLocations <= 0 ? ThirdPartyLocationRuleState.NoStockLocation
            : ThirdPartyLocationRuleState.MultipleStockLocations;

    public static bool IsValid(int activeStockableLocations) => Evaluate(activeStockableLocations) == ThirdPartyLocationRuleState.Valid;
}
