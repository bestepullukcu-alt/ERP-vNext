namespace Diten.HcmService.Domain.Entities;

/// <summary>The states an employment is written with. The stored field stays text: older records hold other, lower-case values.</summary>
public static class EmploymentStatuses
{
    public const string Pending = "Pending";
    public const string Active = "Active";
    public const string Cancelled = "Cancelled";

    public static bool IsOpen(string status) => status is Pending or Active;

    /// <summary>
    /// The values of older records under which the employee still holds the position. Such a record has no open mark, so it
    /// is recognised by its value.
    /// </summary>
    public static readonly IReadOnlyList<string> LegacyOpen = ["active", "leave", "suspended"];

    /// <summary>The older value of <see cref="Active"/>.</summary>
    public const string LegacyActive = "active";

    /// <summary>Whether an employment is current: marked open, or an older record with one of <see cref="LegacyOpen"/>.</summary>
    public static bool IsCurrentlyOpen(bool isOpen, string? status)
        => isOpen || (status is not null && LegacyOpen.Contains(status, StringComparer.Ordinal));
}
