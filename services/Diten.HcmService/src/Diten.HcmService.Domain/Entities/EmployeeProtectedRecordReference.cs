namespace Diten.HcmService.Domain.Entities;

/// <summary>Names one record that holds encrypted values, without the values.</summary>
public sealed record EmployeeProtectedRecordReference(Guid TenantId, Guid RecordId);
