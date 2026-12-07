using System.Text.Json.Serialization;
using Diten.MdmService.Application.Contracts.Audit;
using Diten.MdmService.Application.Features.ProductLegalEntityScopes;
using Diten.Shared.Core;
using MediatR;

namespace Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers.Commands;

/// <summary>
/// MOD-0290-FU07 DL-1 — binds a GTIN to an item (Item), an LSKU (Lsku) or a Finished Good's case / pallet (Case,
/// Pallet). The sales box is the Finished Good door's (422 GTIN_LEVEL_USE_FINISHED_GOOD_ENDPOINT). Born fenced (K-14).
/// </summary>
public sealed record AssignProductIdentifierCommand(
    Guid OperationId,
    string? Gtin,
    string? PackagingLevel,
    string? TargetKind,
    Guid TargetId,
    string? Origin)
    : IRequest<Response<ProductIdentifierView>>, IAuditableCommand, IAuditMetadataProvider, IAuditDetailsProvider,
      IProductLegalEntityScopeInventoryMutation
{
    [JsonIgnore]
    public AuditDetails AuditDetails { get; } = new();

    public AuditMetadata GetAuditMetadata() => ProductIdentifierAudit.Metadata(AuditOperation.Assign);
}
