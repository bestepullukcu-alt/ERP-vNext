using Diten.HcmService.Domain.Entities;

namespace Diten.HcmService.Persistence;

/// <summary>The collections of the service.</summary>
public static class HcmCollections
{
    public const string DraftSessions = "hcm_employee_draft_sessions";
    public const string Employees = "hcm_employees";
    public const string EmploymentRecords = "hcm_employment_records";
    public const string ChangeHistory = "hcm_employee_change_history";
    public const string ProtectionKeys = "hcm_employee_protection_keys";

    public static string NameOf(EmployeeProtectedCollection collection)
        => collection switch
        {
            EmployeeProtectedCollection.DraftSessions => DraftSessions,
            EmployeeProtectedCollection.Employees => Employees,
            EmployeeProtectedCollection.ChangeHistory => ChangeHistory,
            _ => throw new ArgumentOutOfRangeException(nameof(collection))
        };
}
