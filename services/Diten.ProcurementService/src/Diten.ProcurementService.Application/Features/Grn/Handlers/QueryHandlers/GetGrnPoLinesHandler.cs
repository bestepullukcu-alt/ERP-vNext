using Diten.ProcurementService.Application.Common;
using Diten.ProcurementService.Application.Features.Grn.PoLink;
using Diten.ProcurementService.Application.Features.Grn.Queries;
using Diten.ProcurementService.Domain.Repositories;
using Diten.Shared.Core;
using MediatR;

namespace Diten.ProcurementService.Application.Features.Grn.Handlers.QueryHandlers;

/// <summary>
/// MOD-0142 DL-6 (sahip kararları Y-1, Q-4 (a); §8 (f)) — <c>GET /api/grn/po-lines/{poId}</c>. Order of answers (new endpoint):
/// 403 (controller, <c>procurement.grn.create</c>) → 404 <c>NOT_FOUND</c> (no order, deleted, another company's or tenant's —
/// tenant + company scoped read, nothing leaks) → 422 <c>PO_NOT_RECEIVABLE</c> (not Approved / PartiallyReceived). A read: no
/// write, no audit row, no MDM call. The received quantity is the X-1 rule's own count.
/// </summary>
public sealed class GetGrnPoLinesHandler : IRequestHandler<GetGrnPoLinesQuery, Response<GrnPoLinesDto>>
{
    private readonly IPurchaseOrderRepository _purchaseOrders;
    private readonly IGrnRepository _receipts;
    private readonly IUpstreamCallContext _context;

    public GetGrnPoLinesHandler(IPurchaseOrderRepository purchaseOrders, IGrnRepository receipts, IUpstreamCallContext context)
    {
        _purchaseOrders = purchaseOrders;
        _receipts = receipts;
        _context = context;
    }

    public async Task<Response<GrnPoLinesDto>> Handle(GetGrnPoLinesQuery request, CancellationToken cancellationToken)
    {
        var poId = request.PoId?.Trim();
        var order = string.IsNullOrEmpty(poId) ? null : await _purchaseOrders.GetByPoIdAsync(poId, cancellationToken);
        if (order is null)
        {
            return Response<GrnPoLinesDto>.Fail(GrnErrorCodes.NotFound, 404);
        }

        if (!GrnPoLinkRules.IsReceivable(order.Status))
        {
            return GrnFailure.Of<GrnPoLinesDto>(GrnPoLinkErrorCodes.PoNotReceivable, 422, _context.Language);
        }

        var counted = GrnPoLinkRules.QuantityByLine(
            (await _receipts.GetAllAsync(order.PoId, null, cancellationToken)).Where(GrnPoLinkRules.CountsForQuantity));

        var lines = order.Lines.Select(line =>
        {
            var ordered = GrnPoLinkRules.Parse(line.Quantity);
            var received = counted.GetValueOrDefault(line.PoLineId);
            var remaining = Math.Max(0m, ordered - received);
            return new GrnPoLineDto(line.PoLineId, line.ItemId, line.SkuId, line.UomId,
                GrnPoLinkRules.Format(ordered), GrnPoLinkRules.Format(received), GrnPoLinkRules.Format(remaining), remaining == 0m);
        }).ToList();

        return Response<GrnPoLinesDto>.Success(new GrnPoLinesDto(order.PoId, order.Status.ToString(), lines));
    }
}
