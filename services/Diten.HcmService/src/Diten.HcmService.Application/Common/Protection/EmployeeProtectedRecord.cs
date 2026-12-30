namespace Diten.HcmService.Application.Common.Protection;

/// <summary>The record an encrypted value belongs to. It is part of the authenticated data: moved elsewhere, the value does not open.</summary>
public sealed record EmployeeProtectedRecord(Guid TenantId, string Kind, Guid RecordId)
{
    public const string DraftKind = "EmployeeDraftSession";
    public const string EmployeeKind = "Employee";
    public const string HistoryKind = "EmployeeChangeHistory";

    public static EmployeeProtectedRecord Draft(Guid tenantId, Guid draftSessionId) => new(tenantId, DraftKind, draftSessionId);

    public static EmployeeProtectedRecord Employee(Guid tenantId, Guid employeeId) => new(tenantId, EmployeeKind, employeeId);

    public static EmployeeProtectedRecord History(Guid tenantId, Guid historyId) => new(tenantId, HistoryKind, historyId);
}
