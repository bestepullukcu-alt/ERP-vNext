namespace Diten.HcmService.Domain.Entities;

/// <summary>The states an employment is written with. The stored field stays text: older records hold other, lower-case values.</summary>
public static class EmploymentStatuses
{
    public const string Pending = "Pending";
    public const string Active = "Active";
    public const string Cancelled = "Cancelled";

    public static bool IsOpen(string status) => status is Pending or Active;
}
