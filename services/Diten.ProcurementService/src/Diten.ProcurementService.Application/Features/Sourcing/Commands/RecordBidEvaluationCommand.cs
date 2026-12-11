using Diten.BuildingBlocks.CentralAudit;
using Diten.Shared.Core;
using MediatR;

namespace Diten.ProcurementService.Application.Features.Sourcing.Commands;

/// <summary>
/// recordBidEvaluation (MOD-0145 DL-6; P-4, M-5, V-3, H-7; POST /api/sourcing/events/{rfxId}/bids/{bidId}/evaluation,
/// procurement.sourcing.evaluate). <see cref="EvaluationScore"/> is the body's decimal text (null = empty body / missing);
/// <see cref="IfMatch"/> the raw <c>If-Match</c> header (the bid's version; 0 is valid); <see cref="IdempotencyKey"/> the raw
/// <c>Idempotency-Key</c>. No validator is registered (pack §10, Revizyon 3 F-1): the rules live in the handler so the order
/// is 403 → 404 → replay → 409 → 422. §21: <c>Update</c> · <c>Bid</c> (bid-evaluation-recorded).
/// </summary>
public sealed record RecordBidEvaluationCommand(
    string RfxId,
    string BidId,
    string? EvaluationScore,
    string? IfMatch,
    string? IdempotencyKey) : IRequest<Response<BidDto>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => SourcingCentralAudit.Of("Update", "Bid");

    /// <summary>The bid's Id is handed over inside the score transaction (<c>CentralAuditTransaction.EnlistAsync</c>).</summary>
    public Guid? CentralAuditEntityId(object? response) => null;
}
