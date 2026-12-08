using Diten.ProcurementService.Application.Common;
using Diten.ProcurementService.Application.Features.Grn.Commands;
using Diten.ProcurementService.Domain.Repositories;
using Diten.Shared.Core;
using MediatR;
using GoodsReceiptEntity = Diten.ProcurementService.Domain.Entities.GoodsReceipt;

namespace Diten.ProcurementService.Application.Features.Grn.Handlers.CommandHandlers;

/// <summary>
/// Bulk soft delete (ASSUMPTION-GRN-03). MOD-0142-FU01 WP F-5 / owner decision 2026-11-27 (2) item 7 — ALL OR NOTHING:
/// identifiers that are unknown, another tenant's / company's or already deleted are skipped silently (no information
/// leak); if ONE of the found records cannot be deleted (state or lease) NONE is deleted — 409 (<c>GRN_POSTING_IN_PROGRESS</c>
/// when a lease is live, otherwise <c>INVALID_STATE</c>) naming the records and their codes. All deletable → one Mongo
/// transaction of F-1 conditional writes; fewer writes than records rolls it back. N ≥ 1 → 200 + N and ONE central-audit
/// row; N = 0 → 200 + 0, no row.
/// </summary>
public sealed class BulkDeleteGrnHandler : IRequestHandler<BulkDeleteGrnCommand, Response<int>>
{
    private readonly IGrnRepository _repository;
    private readonly IUpstreamCallContext _context;
    private readonly TimeProvider _clock;

    public BulkDeleteGrnHandler(IGrnRepository repository, IUpstreamCallContext context, TimeProvider clock)
    {
        _repository = repository;
        _context = context;
        _clock = clock;
    }

    public async Task<Response<int>> Handle(BulkDeleteGrnCommand request, CancellationToken cancellationToken)
    {
        var codes = (request.GrnIds ?? new List<string>())
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct(StringComparer.Ordinal)
            .ToList();

        if (codes.Count == 0)
        {
            return Response<int>.Fail("No identifiers provided for bulk deletion.");
        }

        var found = new List<GoodsReceiptEntity>();
        foreach (var code in codes)
        {
            if (await _repository.GetByGrnIdAsync(code, cancellationToken) is { } entity)
            {
                found.Add(entity);
            }
        }

        if (found.Count == 0)
        {
            return Response<int>.Success(0);
        }

        // One record that cannot be deleted stops them all — before anything is written.
        var now = _clock.GetUtcNow();
        var refused = found
            .Where(e => e.HasLiveClaim(now) || !e.IsDeletableState())
            .Select(e => (e.GrnId, Code: e.HasLiveClaim(now) ? GrnErrorCodes.PostingInProgress : GrnErrorCodes.InvalidState))
            .ToList();
        if (refused.Count > 0)
        {
            return Refuse(refused);
        }

        if (await _repository.BulkDeleteConditionalAsync(found.Select(e => (e.Id, e.Version)).ToList(), now, cancellationToken))
        {
            return Response<int>.Success(found.Count);
        }

        // A record changed between the read and the write: the transaction was rolled back. Name what stands in the way now.
        var changed = new List<(string GrnId, string Code)>();
        foreach (var entity in found)
        {
            var again = await _repository.GetByIdIncludingDeletedAsync(entity.Id, cancellationToken);
            if (again is null || again.IsDeleted || again.Version != entity.Version || again.HasLiveClaim(now) || !again.IsDeletableState())
            {
                changed.Add((entity.GrnId, GrnDeleteRefusal.Classify(again, now).Code));
            }
        }

        return Refuse(changed);
    }

    private Response<int> Refuse(IReadOnlyList<(string GrnId, string Code)> refused)
    {
        var code = refused.Any(r => r.Code == GrnErrorCodes.InvalidState) && refused.All(r => r.Code != GrnErrorCodes.PostingInProgress)
            ? GrnErrorCodes.InvalidState
            : GrnErrorCodes.PostingInProgress;
        return GrnFailure.Of<int>(code, 409, _context.Language, new Dictionary<string, object?>
        {
            ["refused"] = refused.Select(r => new Dictionary<string, object?> { ["grnId"] = r.GrnId, ["code"] = r.Code }).ToList()
        });
    }
}
