using System.Text.Json.Serialization;
using Diten.MdmService.Application.Contracts.Audit;
using Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers;
using Diten.Shared.Core;
using MediatR;

namespace Diten.MdmService.Application.Features.Gs1CompanyPrefixes.Commands;

/// <summary>MOD-0290-FU07 DL-1 — adds a tenant-wide GS1 company prefix (4–12 digits; no prefix / extension of an active one).</summary>
public sealed record AddGs1CompanyPrefixCommand(Guid OperationId, string? Prefix)
    : IRequest<Response<Gs1CompanyPrefixView>>, IAuditableCommand, IAuditMetadataProvider, IAuditDetailsProvider
{
    [JsonIgnore]
    public AuditDetails AuditDetails { get; } = new();

    public AuditMetadata GetAuditMetadata() =>
        ProductIdentifierAudit.Metadata(AuditOperation.Create, ProductIdentifierAudit.PrefixEntityType);
}

/// <summary>MOD-0290-FU07 DL-1 — retires a prefix: its Own GTINs stay valid, a new Own GTIN under it is refused.</summary>
public sealed record RetireGs1CompanyPrefixCommand(Guid Gs1CompanyPrefixId, int ExpectedVersion, Guid OperationId)
    : IRequest<Response<Gs1CompanyPrefixView>>, IAuditableCommand, IAuditMetadataProvider, IAuditDetailsProvider
{
    [JsonIgnore]
    public AuditDetails AuditDetails { get; } = new();

    public AuditMetadata GetAuditMetadata() =>
        ProductIdentifierAudit.Metadata(AuditOperation.Deactivate, ProductIdentifierAudit.PrefixEntityType);
}
