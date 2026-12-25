namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster;

/// <summary>The values a hiring request accepts in its three code fields.</summary>
public static class EmployeeDraftCodes
{
    public static readonly IReadOnlyList<string> WorkerTypes = ["permanent", "intern"];
    public static readonly IReadOnlyList<string> ContractTypes = ["indefinite", "fixed-term"];
    public static readonly IReadOnlyList<string> WorkModes = ["full-time", "part-time"];
}
