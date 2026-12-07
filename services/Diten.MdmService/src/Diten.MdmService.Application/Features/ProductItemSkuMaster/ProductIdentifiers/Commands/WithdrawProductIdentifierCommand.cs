using System.Text.Json.Serialization;
using Diten.MdmService.Application.Contracts.Audit;
using Diten.MdmService.Application.Features.ProductLegalEntityScopes;
using Diten.Shared.Core;
using MediatR;

namespace Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers.Commands;

/// <summary>
/// MOD-0290-FU07 DL-1 — withdraws a row while its target is a draft (soft delete; the GTIN is free again). A non-draft
/// target is 409 GTIN_WITHDRAW_NOT_DRAFT (GR-1: no bulk delete, no delete of a live record's identifier).
/// </summary>
public sealed record WithdrawProductIdentifierCommand(
    Guid ProductIdentifierId,
    int ExpectedVersion,
    Guid OperationId)
    : IRequest<Response<ProductIdentifierView>>, IAuditableCommand, IAuditMetadataProvider, IAuditDetailsProvider,
      IProductLegalEntityScopeInventoryMutation
{
    [JsonIgnore]
    public AuditDetails AuditDetails { get; } = new();

    public AuditMetadata GetAuditMetadata() => ProductIdentifierAudit.Metadata(AuditOperation.Delete);
}
