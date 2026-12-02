using Diten.BuildingBlocks.CentralAudit;
using Diten.Shared.Core;
using MediatR;

namespace Diten.ProcurementService.Application.Features.Grn.Commands;

/// <summary>
/// MOD-0142-FU01 (r3, F-2; O-R3-2): mark a <c>CompensationBlocked</c> GRN "resolved manually" with a mandatory note.
/// §21: <c>LifecycleTransition</c> · <c>GoodsReceipt</c> (<c>ManuallyResolved</c>); the note never enters the central record.
/// </summary>
public sealed record ResolveGrnCompensationCommand(string GrnId, string? Note) : IRequest<Response<GrnResponseDto>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => GrnCentralAudit.Of("LifecycleTransition");

    public Guid? CentralAuditEntityId(object? response) => (response as Response<GrnResponseDto>)?.Data?.Id;
}
