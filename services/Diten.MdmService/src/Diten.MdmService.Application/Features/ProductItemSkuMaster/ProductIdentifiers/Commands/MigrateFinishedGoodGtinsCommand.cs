using System.Text.Json.Serialization;
using Diten.MdmService.Application.Contracts.Audit;
using Diten.MdmService.Application.Features.ProductLegalEntityScopes;
using Diten.Shared.Core;
using MediatR;

namespace Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers.Commands;

/// <summary>
/// MOD-0290-FU07 DL-1 (K-11, K-17, N-4) — moves one sales-box GTIN of a tenant's Finished Goods into the ledger. Sent
/// only by the start-up migration runner, through MediatR, as the system actor <c>system:mdm-gtin-migration</c>
/// (path b: one audit record per written row, <c>product-identifier.migrated</c>). Born fenced: a tenant whose fence
/// is closed is skipped. A refusal (nothing to migrate, tenant skipped, ledger not ready) writes nothing and is reported
/// by a log line and a counter, not by an audit record (pack §15).
/// </summary>
public sealed record MigrateFinishedGoodGtinsCommand(Guid TenantId, string Gtin)
    : IRequest<Response<ProductIdentifierMigrationResult>>, IAuditableCommand, IAuditMetadataProvider, IAuditDetailsProvider,
      IAuditTenantProvider, IAuditSystemActor, IAuditFailureRepeatFilter, IProductLegalEntityScopeInventoryMutation
{
    [JsonIgnore]
    public AuditDetails AuditDetails { get; } = new();

    [JsonIgnore]
    public Guid AuditTenantId => TenantId;

    public AuditMetadata GetAuditMetadata() => ProductIdentifierAudit.Metadata(AuditOperation.Create);

    public bool ShouldAuditFailure(string? refusalCode) => false;
}

/// <param name="ProductIdentifierId">The row written; null when nothing was written.</param>
/// <param name="ReportedFinishedGoodIds">The other holders of the GTIN — no row (K-11), reported.</param>
public sealed record ProductIdentifierMigrationResult(
    Guid? ProductIdentifierId,
    Guid? FinishedGoodId,
    string? Status,
    IReadOnlyList<Guid> ReportedFinishedGoodIds);
