using Diten.MdmService.Application.Contracts.Audit;
using Diten.Shared.Core;
using MediatR;

namespace Diten.MdmService.Application.Features.LegalEntity.Commands;

/// <summary>
/// MOD-0220 §22.3.1 B.5 (MDM-0220-DL1) — the one-time legacy approval backfill of ONE row: an eligible row (element absent
/// or 1 Draft) becomes APPROVED, with its durable receipt in the same transaction (path c) and the central audit record
/// (path b). A system command: sent only by <c>LegalEntityApprovalStatusBackfillRunner</c> at start-up, with the row's tenant
/// (no user token — <see cref="IAuditTenantProvider"/>), recorded as the system's act (<see cref="IAuditSystemActor"/>).
/// No controller action, no HTTP route, no permission, no validator. <c>LegalEntityId</c> is the first Guid member, so the
/// forwarded EntityId is the legal entity. A replica that lost the race (not applicable) records nothing.
/// </summary>
public sealed record BackfillLegacyLegalEntityApprovalStatusCommand(Guid LegalEntityId, Guid TenantId)
    : IRequest<Response<NoContent>>, IAuditableCommand, IAuditMetadataProvider, IAuditDetailsProvider,
        IAuditTenantProvider, IAuditSystemActor, IAuditFailureRepeatFilter
{
    public const string InvalidCode = "LEGAL_ENTITY_APPROVAL_BACKFILL_INVALID";
    public const string FailedCode = "LEGAL_ENTITY_APPROVAL_BACKFILL_FAILED";
    public const string NotApplicableCode = "LEGAL_ENTITY_APPROVAL_BACKFILL_NOT_APPLICABLE";
    public const string Reason = "LEGACY_RECORD_BACKFILL";

    public AuditMetadata GetAuditMetadata() => new(
        Category: AuditCategory.MasterData, Operation: AuditOperation.Update,
        EntityType: "LegalEntity", SourceModule: "legal-entity");

    public AuditDetails AuditDetails { get; } = new();

    public Guid AuditTenantId => TenantId;

    public bool ShouldAuditFailure(string? refusalCode) => !string.Equals(refusalCode, "LEGAL_ENTITY_APPROVAL_BACKFILL_NOT_APPLICABLE", StringComparison.Ordinal);
}
