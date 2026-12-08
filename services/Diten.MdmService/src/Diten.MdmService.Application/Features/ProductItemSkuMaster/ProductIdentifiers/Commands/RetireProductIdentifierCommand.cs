using System.Text.Json.Serialization;
using Diten.MdmService.Application.Contracts.Audit;
using Diten.MdmService.Application.Features.ProductLegalEntityScopes;
using Diten.Shared.Core;
using MediatR;

namespace Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers.Commands;

/// <summary>MOD-0290-FU07 DL-1 — Active → Retired (terminal) with a reason; the GTIN is never handed out again (AK-3).</summary>
public sealed record RetireProductIdentifierCommand(
    Guid ProductIdentifierId,
    int ExpectedVersion,
    Guid OperationId,
    string? Reason)
    : IRequest<Response<ProductIdentifierView>>, IAuditableCommand, IAuditMetadataProvider, IAuditDetailsProvider,
      IProductLegalEntityScopeInventoryMutation
{
    [JsonIgnore]
    public AuditDetails AuditDetails { get; } = new();

    public AuditMetadata GetAuditMetadata() => ProductIdentifierAudit.Metadata(AuditOperation.Deactivate);
}
