using Diten.MdmService.Domain.Enums;
using Diten.MdmService.Domain.Repositories;
using Diten.Shared.Core;
using MediatR;

namespace Diten.MdmService.Application.Features.LegalEntity.Handlers.CommandHandlers;

/// <summary>
/// MOD-0220 §22.3.1 B.5 (MDM-0220-DL1): an empty id → 400 INVALID; the store's transfer written → 204 with the audit
/// details (before null | DRAFT, after APPROVED, reason LEGACY_RECORD_BACKFILL — a code, never a sentence); no longer
/// eligible → 409 NOT_APPLICABLE; not written or unknown → 503 FAILED (the runner stops the start).
/// </summary>
public sealed class BackfillLegacyLegalEntityApprovalStatusHandler
    : IRequestHandler<Commands.BackfillLegacyLegalEntityApprovalStatusCommand, Response<NoContent>>
{
    private readonly ILegalEntityApprovalStatusBackfillStore _store;

    public BackfillLegacyLegalEntityApprovalStatusHandler(ILegalEntityApprovalStatusBackfillStore store)
    {
        _store = store;
    }

    public async Task<Response<NoContent>> Handle(
        Commands.BackfillLegacyLegalEntityApprovalStatusCommand request, CancellationToken cancellationToken)
    {
        if (request.LegalEntityId == Guid.Empty || request.TenantId == Guid.Empty)
        {
            return Response<NoContent>.Fail(Commands.BackfillLegacyLegalEntityApprovalStatusCommand.InvalidCode, 400);
        }

        var transfer = await _store.TransferAsync(request.TenantId, request.LegalEntityId, cancellationToken);
        switch (transfer.Outcome)
        {
            case BrandWriteOutcome.Written:
                request.AuditDetails.Change("approvalStatus",
                    transfer.BeforeApprovalStatus == LegalEntityApprovalStatus.Draft ? "DRAFT" : null, "APPROVED");
                request.AuditDetails.Set("reason", Commands.BackfillLegacyLegalEntityApprovalStatusCommand.Reason);
                return Response<NoContent>.SuccessWithoutData(204);
            case BrandWriteOutcome.Stale:
                return Response<NoContent>.Fail(Commands.BackfillLegacyLegalEntityApprovalStatusCommand.NotApplicableCode, 409);
            default:
                return Response<NoContent>.Fail(Commands.BackfillLegacyLegalEntityApprovalStatusCommand.FailedCode, 503);
        }
    }
}
