using Diten.InventoryService.Domain.Barcode.Enums;
using Diten.InventoryService.Domain.Enums;
using Diten.InventoryService.Domain.Traceability.Entities;

namespace Diten.InventoryService.Application.Features.Barcode.Ports;

/// <summary>One line of the work a scan belongs to: a count line's key, or an outbound allocation's SKU + lot.</summary>
public sealed record ScanWorkLine(Guid? LocationId, Guid SkuId, SkuLevel SkuLevel, string? LotId);

/// <summary>
/// What a scan needs to know of its work (pack §8.4) — a MOD-0178 putaway or pick task, a MOD-0178 outbound (Pack) or a MOD-0181 count. Read
/// only; it carries NO expected quantity and no stock (pack §2.3 rule 4).
/// </summary>
public sealed record ScanWork(ScanContextKind Kind, Guid Id, Guid WarehouseId, bool Closed, Guid? SkuId, SkuLevel? SkuLevel, string? LotId,
    Guid? FromLocationId, Guid? PlannedToLocationId, IReadOnlyCollection<Guid> ScopeBinIds, IReadOnlyList<ScanWorkLine> Lines);

/// <summary>A bin (or storage location) of the company found by its code inside one warehouse.</summary>
public sealed record ScanBin(Guid Id, string Code);

/// <summary>A stock row of a "what is this?" answer: status and on-hand quantity. Never returned for an open blind count's bin.</summary>
public sealed record ScanStockRow(Guid LocationId, StockStatus Status, decimal OnHand, string? BaseUomId);

/// <summary>
/// MOD-0182's READ-ONLY view of the other modules (pack §2.3 rule 2; AC-26): MOD-0178 tasks and outbounds, MOD-0181 counts and bin claims,
/// LOCATION bins, MOD-0174 lots and the MOD-0173 balances — <c>Find</c> only, every read bound to the caller's Tenant + LegalEntity. A store
/// that cannot be read throws <c>BarcodeStoreUnavailableException</c> (503, nothing written).
/// </summary>
public interface IScanContextReader
{
    /// <summary>The work of the caller's company, or null (unknown, another company's or tenant's).</summary>
    Task<ScanWork?> WorkAsync(ScanContextKind kind, Guid refId, CancellationToken cancellationToken = default);

    /// <summary>The active stockable bin / storage location whose code is exactly <paramref name="code"/> inside the warehouse.</summary>
    Task<ScanBin?> BinByCodeAsync(Guid warehouseId, string code, CancellationToken cancellationToken = default);

    /// <summary>The lot of one SKU by its number.</summary>
    Task<Lot?> LotOfSkuAsync(Guid skuId, SkuLevel level, string lotNumber, CancellationToken cancellationToken = default);

    /// <summary>
    /// The company's lots carrying this number (a lot number is not unique across SKUs) — ONLY for the "what is this?" query, where no SKU
    /// is known before DL-5's GTIN resolution (XMC-001, owner's OK 2026-11-13); every other lot read is <see cref="LotOfSkuAsync"/>.
    /// </summary>
    Task<IReadOnlyList<Lot>> LotsByNumberAsync(string lotNumber, CancellationToken cancellationToken = default);

    /// <summary>Which of the bins are under an OPEN bin claim of a BLIND MOD-0181 count (pack §2.3 rule 4, AC-16).</summary>
    Task<IReadOnlySet<Guid>> OpenBlindCountBinsAsync(IReadOnlyCollection<Guid> binIds, CancellationToken cancellationToken = default);

    /// <summary>The on-hand rows of one bin (every status).</summary>
    Task<IReadOnlyList<ScanStockRow>> StockAtBinAsync(Guid binId, CancellationToken cancellationToken = default);

    /// <summary>The on-hand rows of one lot in one warehouse (every bin, every status).</summary>
    Task<IReadOnlyList<ScanStockRow>> StockOfLotAsync(Guid warehouseId, Guid lotId, CancellationToken cancellationToken = default);
}
