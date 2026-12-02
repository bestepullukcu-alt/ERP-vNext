using Diten.BuildingBlocks.CentralAudit;
using Diten.Shared.Core;
using MediatR;

namespace Diten.ProcurementService.Application.Features.Grn.Commands;

/// <summary>Toplu soft delete (public GrnId listesi; ASSUMPTION-GRN-03). Yalnız Draft olanlar silinir; silinen
/// adedini döner. Hard delete YOK.</summary>
public sealed record BulkDeleteGrnCommand(List<string> GrnIds) : IRequest<Response<int>>, ICentralAuditDeclaration
{
    /// <summary>§21: one command, ONE <c>Delete</c> · <c>GoodsReceipt</c> row whatever N ≥ 1 is (no entity id); N = 0 writes nothing.</summary>
    public CentralAuditMetadata CentralAudit => GrnCentralAudit.Of("Delete");

    public Guid? CentralAuditEntityId(object? response) => null;
}
