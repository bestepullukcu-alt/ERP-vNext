using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Domain.Repositories;

namespace Diten.ProcurementService.Application.Features.Grn.PoLink;

/// <summary>
/// MOD-0142 DL-6 §8 (c) (K-159; Revizyon 5 F-1, Revizyon 7 F-1) — the final write of a receipt or a reverse that belongs to
/// a purchase order: the order is read, its status computed from its <c>Posted</c> receipts (the one being finished
/// included when it is <c>Posted</c>, never twice) and written with the GRN in ONE transaction — <c>Version</c> + 1 even when
/// the status does not change (write skew). A version conflict rolls both back; the order and its receipts are read again
/// and the write is tried ONCE more. A second conflict throws <see cref="GrnPurchaseOrderWriteConflictException"/>: the
/// caller's FU01 path answers it (record: <c>Uncertain</c> + 503; reverse: still <c>Posted</c> + 503).
/// An order that is gone or not Approved / PartiallyReceived / Received is not written; the GRN's own final write runs.
/// </summary>
public static class GrnPurchaseOrderStatusWriter
{
    public const int Attempts = 2;

    public static async Task<bool> SaveFinalAsync(
        IGrnRepository receipts, IPurchaseOrderRepository orders, GoodsReceipt entity, string claimToken, CancellationToken cancellationToken)
    {
        for (var attempt = 1; ; attempt++)
        {
            var order = await orders.GetByPoIdAsync(entity.PoId!, cancellationToken);
            if (order is null || !GrnPoLinkRules.IsStatusTracked(order.Status))
            {
                return await receipts.SaveClaimedAsync(entity, entity.Version, claimToken, enlistCentralAudit: true, cancellationToken);
            }

            var posted = (await receipts.GetAllAsync(entity.PoId, GrnStatus.Posted, cancellationToken))
                .Where(r => r.Id != entity.Id)
                .ToList();
            if (entity.Status == GrnStatus.Posted)
            {
                posted.Add(entity);
            }

            var status = GrnPoLinkRules.ComputeStatus(order, posted);
            try
            {
                return await receipts.SaveClaimedWithPurchaseOrderAsync(
                    entity, entity.Version, claimToken, new GrnPurchaseOrderStatusWrite(order.Id, order.Version, status), cancellationToken);
            }
            catch (GrnPurchaseOrderWriteConflictException) when (attempt < Attempts)
            {
                // read again, try once more
            }
        }
    }
}
