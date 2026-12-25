using System.Text.RegularExpressions;
using Diten.Platform.Domain.Entities.Leave;
using Diten.Platform.Domain.Enums.Leave;

namespace Diten.Platform.Application.Features.Leave.Services;

/// <summary>MOD-0280-FU02 — the rules of a leave type and the words its enums are sent and shown as.</summary>
public static class LeaveTypeRules
{
    /// <summary>The one unit a caller may send.</summary>
    public const string DayUnit = "day";

    // \z, because $ would also accept a trailing line break.
    private static readonly Regex CodePattern = new(@"^[A-Z][A-Z0-9_]{1,31}\z", RegexOptions.CultureInvariant);

    public static bool IsValidCode(string? code) => code is not null && CodePattern.IsMatch(code);

    /// <summary>The four categories a caller may choose, spelled exactly. The locked health category is not one of them.</summary>
    public static bool TryParseCategory(string? text, out LeaveCategory category)
    {
        LeaveCategory? parsed = text switch
        {
            "annual" => LeaveCategory.Annual,
            "excuse" => LeaveCategory.Excuse,
            "unpaid" => LeaveCategory.Unpaid,
            "other" => LeaveCategory.Other,
            _ => null
        };
        category = parsed.GetValueOrDefault();
        return parsed.HasValue;
    }

    /// <summary>The category of a request the validator accepted.</summary>
    public static LeaveCategory CategoryOf(string? text)
        => TryParseCategory(text, out var category)
            ? category
            : throw new InvalidOperationException("The category was not validated.");

    public static string TextOf(LeaveCategory category) => category.ToString().ToLowerInvariant();

    public static string TextOf(LeaveUnit unit) => unit.ToString().ToLowerInvariant();

    /// <summary>Empty, or 0.5–365 in steps of 0.5.</summary>
    public static bool IsValidMaxDays(decimal? days) => days is null || (days >= 0.5m && IsDays(days.Value));

    /// <summary>Empty, or 0–365 in steps of 0.5 and only for a type that reduces the balance.</summary>
    public static bool IsValidCarryOverLimit(decimal? days, bool reducesBalance)
        => days is null || (reducesBalance && days >= 0m && IsDays(days.Value));

    public static LeaveTypeDto ToDto(LeaveType type) => new(
        type.Id, type.Code, type.LabelText, TextOf(type.Category), TextOf(type.Unit), type.ReducesBalance,
        type.RequiresApproval, type.MaxDaysPerRequest, type.CarryOverLimitDays, type.IsActive, type.HasEntitlements,
        type.Version);

    private static bool IsDays(decimal days) => days <= LeaveLimits.MaxDays && days % 0.5m == 0m;
}
