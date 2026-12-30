using Diten.BuildingBlocks.CentralAudit;
using Diten.HcmService.Application.Common.Audit;
using Diten.HcmService.Application.Common.Models;
using Diten.HcmService.Domain.Entities;
using MediatR;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Commands;

/// <summary>
/// Encrypts the values of some records of one tenant again under the current keys. Only the renewal job sends it; no endpoint does.
/// </summary>
/// <param name="CorrelationId">Of this batch only; the audit row carries the same one, so the log line of the batch is found from it.</param>
public sealed record RenewEmployeeFieldProtectionCommand(
    EmployeeProtectedCollection Collection,
    Guid TenantId,
    IReadOnlyList<Guid> RecordIds,
    Guid CorrelationId)
    : IRequest<Response<FieldProtectionRenewalResponse>>, ICentralAuditRegulated, ICentralAuditEventName
{
    public const int MaximumRecords = 100;

    public CentralAuditMetadata CentralAudit => HcmAudit.Metadata("Update", nameof(EmployeeProtectionKeyCheck));

    public string CentralAuditEventName => HcmAuditEventNames.ProtectionRenewed;

    /// <summary>The key the batch moved to, as its first use was recorded.</summary>
    public Guid? CentralAuditEntityId(object? response) => (response as Response<FieldProtectionRenewalResponse>)?.Data?.KeyCheckId;

    public CentralAuditFailureClass ClassifyFailure(object? response, Exception? exception)
        => HcmAudit.Classify(response, exception, isSystemCommand: true);
}
