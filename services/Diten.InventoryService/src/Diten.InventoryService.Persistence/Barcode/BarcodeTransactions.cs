using Diten.BuildingBlocks.CentralAudit;
using Diten.InventoryService.Domain.Barcode.Repositories;
using MongoDB.Driver;

namespace Diten.InventoryService.Persistence.Barcode;

/// <summary>
/// THE one transaction call site of MOD-0182 (pack §5.1 X-6 (b); the MOD-0181 <c>CycleCountRepository.InTransactionAsync</c> pattern): every
/// MOD-0182 command that writes in a transaction runs through here, so <c>CentralAuditDeclarationTests</c> counts exactly one new
/// <c>WithTransactionAsync</c> call site for the whole module. The marked command's central-audit event commits with the transaction — and
/// only when the work changed a record (a replay or a refused command enlists nothing and leaves no central record).
/// </summary>
internal static class BarcodeTransactions
{
    public static async Task<BarcodeWriteOutcome> InTransactionAsync(IMongoClient client,
        Func<IClientSessionHandle, CancellationToken, Task<BarcodeWriteOutcome>> work, CancellationToken cancellationToken)
    {
        using var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
        return await session.WithTransactionAsync(
            async (s, ct) =>
            {
                var outcome = await work(s, ct);
                // BL-501: the marked command's central-audit event commits with this transaction — and only when it changed a record.
                if (outcome.Affected > 0) await CentralAuditTransaction.EnlistAsync(s, outcome.EntityId, ct);
                return outcome;
            },
            new TransactionOptions(ReadConcern.Snapshot, writeConcern: WriteConcern.WMajority),
            cancellationToken);
    }
}
