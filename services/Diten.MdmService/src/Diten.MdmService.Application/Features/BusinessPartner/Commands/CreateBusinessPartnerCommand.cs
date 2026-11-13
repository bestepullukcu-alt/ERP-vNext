using Diten.MdmService.Application.Contracts.Audit;
using Diten.Shared.Core;
using MediatR;

namespace Diten.MdmService.Application.Features.BusinessPartner.Commands;

// `Actor` is the audit identity (CreatedBy / UpdatedBy / StatusChangedBy): the controller reads the JWT subject and passes
// it in. It is audit metadata only — authorization stays on [HasPermission].
//
// Audited twice over (Q-2 = A): the central trail (IAuditableCommand → Platform, path b, best effort) and the partner's
// own append-only history (BusinessPartnerHistoryEntry), written in the same transaction as the partner, so a failed
// hand-over to Platform loses nothing. `CorrelationId` ties both to the request. The central record carries NAMES only
// for personal fields and for LegalName / ShortName (AUD-001 §3, F-11).
public sealed record CreateBusinessPartnerCommand(CreateBusinessPartnerRequest Request, string? Actor = null, string? CorrelationId = null)
    : IRequest<Response<Guid>>, IAuditableCommand, IAuditMetadataProvider, IAuditDetailsProvider
{
    public AuditDetails AuditDetails { get; } = new();

    public AuditMetadata GetAuditMetadata() => new(
        Category: AuditCategory.MasterData, Operation: AuditOperation.Create,
        EntityType: BusinessPartnerAudit.EntityType, SourceModule: BusinessPartnerAudit.SourceModule);
}
