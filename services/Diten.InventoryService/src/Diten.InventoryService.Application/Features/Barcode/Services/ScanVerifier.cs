using System.Globalization;
using Diten.InventoryService.Application.Common.Upstream;
using Diten.InventoryService.Application.Features.Barcode.Ports;
using Diten.InventoryService.Application.Features.BarcodeScans;
using Diten.InventoryService.Application.Features.PutawayTasks.Services;
using Diten.InventoryService.Application.Features.Recall.Ports;
using Diten.InventoryService.Application.Features.Traceability.Ports;
using Diten.InventoryService.Domain.Barcode.Entities;
using Diten.InventoryService.Domain.Barcode.Enums;
using Diten.InventoryService.Domain.Barcode.Repositories;
using Diten.InventoryService.Domain.Barcode.Rules;
using Diten.InventoryService.Domain.Enums;
using Diten.InventoryService.Domain.Traceability.Entities;
using Diten.InventoryService.Domain.Traceability.Rules;

namespace Diten.InventoryService.Application.Features.Barcode.Services;

/// <summary>What the server made of one scan: the verdict, what was read and resolved, and the text key of its message.</summary>
public sealed record ScanVerification(ScanVerdict Verdict, ScanParsed Parsed, ScanResolved Resolved, bool FoundStock, ScanQuerySummaryDto? Query);

/// <summary>
/// The server-side verification of a scan (pack §8.3, §8.4; SCAN-BUNDLE draft §6.2 – §6.4): parse → resolve → compare with the work's
/// expectation. ALL verification is here — the client sends the raw value and the context only. Parsing is MOD-0174's
/// <see cref="Gs1CodeParser"/> (MOD-0182 has no GS1 parser and no AI table of its own, AC-10); the putaway target rules are MOD-0178's own
/// checks called read-only; recall and expiry are MOD-0177's and MOD-0176's rules. Nothing is written here. A dependency that cannot be read
/// throws <see cref="BarcodeStoreUnavailableException"/> — the scan answers 503 and no event is written (AC-30). No answer of this class
/// carries an expected quantity; a "what is this?" answer hides every quantity that an open blind count's bin takes part in (AC-14, AC-16).
/// </summary>
public sealed class ScanVerifier
{
    private const int MaxCandidateSkus = 200;

    private readonly IScanContextReader _reader;
    private readonly IBarcodeRepository _repository;
    private readonly IRecallLotStatusReader _recall;
    private readonly ITraceSkuDirectory _skus;
    private readonly IProductMasterClient _products;
    private readonly PutawayChecks _putaway;

    public ScanVerifier(IScanContextReader reader, IBarcodeRepository repository, IRecallLotStatusReader recall, ITraceSkuDirectory skus,
        IProductMasterClient products, PutawayChecks putaway)
    {
        _reader = reader;
        _repository = repository;
        _recall = recall;
        _skus = skus;
        _products = products;
        _putaway = putaway;
    }

    /// <summary>What the parser reads from the raw value, without resolving anything (a device-state or closed-context event still records it).</summary>
    public static ScanParsed Parse(string raw, DateTimeOffset now)
        => Gs1CodeParser.TryParse(raw, DateOnly.FromDateTime(now.UtcDateTime), out var code)
            ? new ScanParsed
            {
                Kind = ScanParsedKind.Gs1,
                Gtin = Gs1CodeParser.Gtin14(code.Gtin) ?? code.Gtin,
                Lot = code.Lot is null ? null : LotIdentityPolicy.NormalizeLotNumber(code.Lot),
                ExpiryRaw = code.ExpiryRaw,
                Expiry = code.Expiry,
                Serial = code.Serial is null ? null : LotIdentityPolicy.NormalizeSerial(code.Serial)
            }
            : new ScanParsed { Kind = ScanParsedKind.Plain };

    /// <summary>A value that is shaped like a GS1 element string (symbology identifier, GS separator or bracketed AIs) but did not parse.</summary>
    private static bool LooksLikeGs1(string raw) => raw.StartsWith(']') || raw.Contains(ScanContextRules.GroupSeparator) || raw.TrimStart().StartsWith('(');

    public async Task<ScanVerification> VerifyAsync(ScanWork? work, ScanContext context, Guid warehouseId, Guid? sessionId, string raw, DateTimeOffset now,
        CancellationToken ct)
    {
        var kind = context.Kind;
        var parsed = Parse(raw, now);
        var resolved = new ScanResolved();
        var plain = raw.Trim();

        if (kind == ScanContextKind.Query) return await QueryAsync(parsed, resolved, warehouseId, plain, now, ct);
        if (work!.Closed) return Done(ScanContextRules.Rejected(kind, ScanReasonCodes.ContextClosed), parsed, resolved);

        if (context.Step == ScanStep.Location)
        {
            // a bin code is a plain code: the exact code inside the warehouse, whatever the parser thought of the characters
            var bin = await _reader.BinByCodeAsync(warehouseId, plain, ct);
            if (bin is null) return Done(ScanContextRules.Rejected(kind, parsed.Kind == ScanParsedKind.Plain && LooksLikeGs1(raw) ? ScanReasonCodes.Unreadable : ScanReasonCodes.UnknownBarcode), parsed, resolved);
            parsed = new ScanParsed { Kind = ScanParsedKind.Plain };
            resolved.LocationId = bin.Id;
            resolved.LocationCode = bin.Code;
            var verdict = kind switch
            {
                ScanContextKind.Putaway => ScanContextRules.PutawayLocation(work.PlannedToLocationId, bin.Id, await PassesPutawayTargetAsync(work, bin.Id, ct)),
                ScanContextKind.Pick => ScanContextRules.PickLocation(work.FromLocationId ?? Guid.Empty, bin.Id),
                _ => ScanContextRules.CountLocation(work.ScopeBinIds.Contains(bin.Id))
            };
            return Done(verdict, parsed, resolved);
        }

        if (context.Step == ScanStep.Package) return Done(ScanContextRules.Rejected(kind, ScanReasonCodes.UnknownBarcode), parsed, resolved);
        if (parsed.Kind == ScanParsedKind.Plain && LooksLikeGs1(raw)) return Done(ScanContextRules.Rejected(kind, ScanReasonCodes.Unreadable), parsed, resolved);

        // ── Product / Lot / Serial: the product first, then the lot, then the serial ─────────────────────────
        var candidates = Candidates(work);
        var verdictSoFar = ScanVerdict.Accepted;
        (Guid SkuId, SkuLevel Level)? sku = candidates.Count == 1 ? candidates[0] : null;

        if (context.Step == ScanStep.Product || parsed.Gtin is not null)
        {
            if (parsed.Kind == ScanParsedKind.Plain) return Done(ScanContextRules.Rejected(kind, ScanReasonCodes.UnknownBarcode), parsed, resolved);
            var product = await ProductAsync(kind, parsed.Gtin, candidates, ct);
            sku = product.Sku ?? sku;
            if (product.Verdict.Outcome == ScanOutcome.Rejected) return await DoneAsync(product.Verdict, parsed, resolved, sku, product.FoundStock, ct);
            if (product.FoundStock) return await DoneAsync(ScanVerdict.Accepted, parsed, resolved, null, true, ct);
            verdictSoFar = product.Verdict;
        }

        var lotNumber = context.Step == ScanStep.Lot && parsed.Lot is null && parsed.Kind == ScanParsedKind.Plain ? LotIdentityPolicy.NormalizeLotNumber(plain) : parsed.Lot;
        var serial = context.Step == ScanStep.Serial && parsed.Serial is null && parsed.Kind == ScanParsedKind.Plain ? LotIdentityPolicy.NormalizeSerial(plain) : parsed.Serial;
        if (context.Step == ScanStep.Lot && lotNumber is null) return Done(ScanContextRules.Rejected(kind, ScanReasonCodes.UnknownBarcode), parsed, resolved);
        if (context.Step == ScanStep.Serial && serial is null) return Done(ScanContextRules.Rejected(kind, ScanReasonCodes.UnknownBarcode), parsed, resolved);
        if (parsed.Kind == ScanParsedKind.Plain)
        {
            if (context.Step == ScanStep.Lot) parsed.Lot = lotNumber;
            if (context.Step == ScanStep.Serial) parsed.Serial = serial;
        }

        var foundStock = false;
        if (lotNumber is not null)
        {
            var lot = await FindLotAsync(lotNumber, sku, candidates, ct);
            if (lot is null)
            {
                // the number is no registered lot of the expected product(s)
                if (kind == ScanContextKind.Count) return await DoneAsync(ScanVerdict.Accepted, parsed, resolved, sku, true, ct);
                var missing = context.Step == ScanStep.Lot ? ScanReasonCodes.UnknownBarcode : ScanReasonCodes.DifferentLot;
                return await DoneAsync(ScanContextRules.Rejected(kind, missing), parsed, resolved, sku, false, ct);
            }

            sku ??= (lot.SkuId, lot.SkuLevel);
            resolved.LotId = lot.Id;
            resolved.LotNumber = lot.LotNumber;
            var lotId = lot.Id.ToString("D");
            var matches = kind is ScanContextKind.Putaway or ScanContextKind.Pick
                ? work.LotId is null || string.Equals(work.LotId, lotId, StringComparison.OrdinalIgnoreCase)
                : work.Lines.Any(l => l.SkuId == lot.SkuId && string.Equals(l.LotId, lotId, StringComparison.OrdinalIgnoreCase));
            var mismatch = parsed.Expiry is { } scanned && lot.ExpiryDate is { } stored && DateOnly.FromDateTime(stored.UtcDateTime) != scanned;
            var lotVerdict = ScanContextRules.Lot(kind, await RecalledAsync(lotId, ct), LotPostingRules.IsExpiredOn(lot, now), mismatch,
                matches || kind == ScanContextKind.Count);
            foundStock = kind == ScanContextKind.Count && !matches;
            // a rejection ends here (and so does every non-Count lot verdict)
            if (lotVerdict.Outcome == ScanOutcome.Rejected || (!lotVerdict.IsAccepted && kind != ScanContextKind.Count))
                return await DoneAsync(lotVerdict, parsed, resolved, sku, false, ct);
            if (!lotVerdict.IsAccepted)
            {
                // r9 F-4 (DL-3): a Count's expired / recalled WARNING does not end the evaluation — the code-vs-record expiry check and the
                // serial check still run and their code replaces the warning; only a scan that stays the warning keeps its found-stock mark
                if (mismatch) return await DoneAsync(ScanContextRules.Rejected(kind, ScanReasonCodes.LotDataMismatch), parsed, resolved, sku, false, ct);
                verdictSoFar = lotVerdict;
            }
        }

        if (serial is not null && sessionId is { } session && await _repository.SerialSeenInSessionAsync(session, serial, ct))
            return await DoneAsync(ScanContextRules.Serial(kind, true), parsed, resolved, sku, false, ct);

        return await DoneAsync(verdictSoFar, parsed, resolved, sku, foundStock, ct);
    }

    // ── product ───────────────────────────────────────────────────────────────────────────────────────────

    private static IReadOnlyList<(Guid SkuId, SkuLevel Level)> Candidates(ScanWork work)
        => work is { SkuId: { } skuId, SkuLevel: { } level }
            ? [(skuId, level)]
            : work.Lines.Select(l => (l.SkuId, l.SkuLevel)).Distinct().Take(MaxCandidateSkus).ToList();

    private async Task<(ScanVerdict Verdict, (Guid SkuId, SkuLevel Level)? Sku, bool FoundStock)> ProductAsync(ScanContextKind kind, string? scannedGtin,
        IReadOnlyList<(Guid SkuId, SkuLevel Level)> candidates, CancellationToken ct)
    {
        // a GS1 string without a product identifier is never a verified product (pack §8.4, r4 F-7)
        if (string.IsNullOrEmpty(scannedGtin)) return (ScanContextRules.Product(kind, null, null), null, false);

        if (candidates.Count == 1 && kind is ScanContextKind.Putaway or ScanContextKind.Pick)
        {
            // ONE expected product: its master-data identifier decides (equal → accepted, other → wrong product, none → the warning)
            var single = candidates[0];
            return (ScanContextRules.Product(kind, scannedGtin, Gs1CodeParser.Gtin14(await GtinAsync(single.SkuId, single.Level, ct))), single, false);
        }

        // several expected products (count lines, an outbound's picked allocations): the one that carries the identifier
        var anyMasterGtin = false;
        foreach (var candidate in candidates)
        {
            var expected = Gs1CodeParser.Gtin14(await GtinAsync(candidate.SkuId, candidate.Level, ct));
            if (expected is null) continue;
            anyMasterGtin = true;
            if (ScanContextRules.Product(kind, scannedGtin, expected).IsAccepted) return (ScanVerdict.Accepted, candidate, false);
        }

        // no expected product carries this identifier
        if (kind == ScanContextKind.Count) return (ScanVerdict.Accepted, null, true);
        return (anyMasterGtin || candidates.Count == 0 ? ScanContextRules.Rejected(kind, ScanReasonCodes.WrongProduct) : ScanContextRules.Product(kind, scannedGtin, null),
            null, false);
    }

    private async Task<string?> GtinAsync(Guid skuId, SkuLevel level, CancellationToken ct)
    {
        try
        {
            return (await _skus.GetSkuAsync(skuId, level, ct))?.Gtin;
        }
        catch (ProductMasterUnavailableException ex)
        {
            throw new BarcodeStoreUnavailableException("PRODUCT-MASTER could not be reached.", ex);
        }
    }

    // ── lot ───────────────────────────────────────────────────────────────────────────────────────────────

    private async Task<Lot?> FindLotAsync(string lotNumber, (Guid SkuId, SkuLevel Level)? sku, IReadOnlyList<(Guid SkuId, SkuLevel Level)> candidates,
        CancellationToken ct)
    {
        if (sku is { } known) return await _reader.LotOfSkuAsync(known.SkuId, known.Level, lotNumber, ct);
        // several expected products: the lot is read per product by its identity key (MOD-0174's LotIdentityPolicy) — never by number alone
        foreach (var candidate in candidates)
        {
            if (await _reader.LotOfSkuAsync(candidate.SkuId, candidate.Level, lotNumber, ct) is { } lot) return lot;
        }

        return null;
    }

    private async Task<bool> RecalledAsync(string lotId, CancellationToken ct)
    {
        try
        {
            return (await _recall.UnderRecallAsync([lotId], ct)).Contains(lotId);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            throw new BarcodeStoreUnavailableException("The recall status of the lot could not be read.", ex);
        }
    }

    // ── putaway target ────────────────────────────────────────────────────────────────────────────────────

    /// <summary>MOD-0178's own target and storage-condition checks, called read-only (pack §8.4): true = MOD-0178 would accept this bin.</summary>
    private async Task<bool> PassesPutawayTargetAsync(ScanWork work, Guid binId, CancellationToken ct)
    {
        var target = await _putaway.TargetAsync<object>(work.WarehouseId, work.FromLocationId ?? Guid.Empty, binId, ct);
        if (target is { StatusCode: >= 500 }) throw new BarcodeStoreUnavailableException("The target location could not be checked.");
        if (target is not null) return false;
        if (work is not { SkuId: { } skuId, SkuLevel: { } level }) return true;
        var fit = await _putaway.StorageFitAsync<object>(skuId, level, binId, ct);
        if (fit is { StatusCode: >= 500 }) throw new BarcodeStoreUnavailableException("PRODUCT-MASTER could not be reached.");
        return fit is null;
    }

    // ── "what is this?" ───────────────────────────────────────────────────────────────────────────────────

    private async Task<ScanVerification> QueryAsync(ScanParsed parsed, ScanResolved resolved, Guid warehouseId, string plain, DateTimeOffset now, CancellationToken ct)
    {
        // DL-1 order (pack §8.3): bin code → lot number → unknown (SSCC and GTIN come with DL-5)
        if (parsed.Kind == ScanParsedKind.Plain && await _reader.BinByCodeAsync(warehouseId, plain, ct) is { } bin)
        {
            resolved.LocationId = bin.Id;
            resolved.LocationCode = bin.Code;
            return new ScanVerification(ScanVerdict.Accepted, parsed, resolved, false, await QuerySummaryAsync(resolved, warehouseId, now, ct));
        }

        var lotNumber = parsed.Lot ?? (parsed.Kind == ScanParsedKind.Plain ? LotIdentityPolicy.NormalizeLotNumber(plain) : null);
        var lot = lotNumber is null ? null : (await _reader.LotsByNumberAsync(lotNumber, ct)).FirstOrDefault();
        if (lot is null) return Done(ScanContextRules.Rejected(ScanContextKind.Query, ScanReasonCodes.UnknownBarcode), parsed, resolved);

        resolved.LotId = lot.Id;
        resolved.LotNumber = lot.LotNumber;
        await FillSkuAsync(resolved, (lot.SkuId, lot.SkuLevel), ct);
        return new ScanVerification(ScanVerdict.Accepted, parsed, resolved, false, await QuerySummaryAsync(resolved, warehouseId, now, ct));
    }

    /// <summary>
    /// The summary of a resolved Query scan (draft §3.4) — computed NOW, also for a replay, so the blind-count rule is always the current one:
    /// a bin under an open blind count, or a lot total that such a bin's balance takes part in, shows NO quantity at all (the bin is never
    /// left out to show the rest — the difference would give the blind bin's quantity away).
    /// </summary>
    public async Task<ScanQuerySummaryDto?> QuerySummaryAsync(ScanResolved resolved, Guid warehouseId, DateTimeOffset now, CancellationToken ct)
    {
        if (resolved.LocationId is { } binId)
        {
            var rows = await _reader.StockAtBinAsync(binId, ct);
            var hidden = (await _reader.OpenBlindCountBinsAsync([binId], ct)).Count > 0;
            return Summary(BarcodeContract.QueryLocation, rows, hidden, null, null);
        }

        if (resolved.LotId is not { } lotId) return null;
        var lotRows = await _reader.StockOfLotAsync(warehouseId, lotId, ct);
        var blind = await _reader.OpenBlindCountBinsAsync(lotRows.Select(r => r.LocationId).Distinct().ToList(), ct);
        var lot = resolved.LotNumber is null || resolved.SkuId is not { } skuId || !Enum.TryParse<SkuLevel>(resolved.SkuLevel, out var level)
            ? null
            : await _reader.LotOfSkuAsync(skuId, level, resolved.LotNumber, ct);
        var expiry = lot?.ExpiryDate is { } date ? DateOnly.FromDateTime(date.UtcDateTime).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) : null;
        return Summary(BarcodeContract.QueryLot, lotRows, blind.Count > 0, expiry, await RecalledAsync(lotId.ToString("D"), ct));
    }

    private static ScanQuerySummaryDto Summary(string kind, IReadOnlyList<ScanStockRow> rows, bool hidden, string? expiry, bool? recalled) => new()
    {
        Kind = kind,
        Expiry = expiry,
        Recalled = recalled,
        Buckets = hidden
            ? null
            : rows.Where(r => Bucket(r.Status) is not null).GroupBy(r => Bucket(r.Status)!.Value).OrderBy(g => g.Key)
                .Select(g => new ScanStockBucketDto(g.Key.ToString(), g.Sum(r => r.OnHand).ToString("0.000", CultureInfo.InvariantCulture),
                    g.Select(r => r.BaseUomId).FirstOrDefault(u => !string.IsNullOrEmpty(u)))).ToList(),
        QuantitiesHidden = hidden ? true : null,
        HiddenReason = hidden ? BarcodeContract.BlindCountOpen : null
    };

    /// <summary>The three buckets of the answer (pack §8.4): available / quarantine / blocked. Stock in transit is in none of them.</summary>
    private static ScanStockBucket? Bucket(StockStatus status) => status switch
    {
        StockStatus.Available => ScanStockBucket.Available,
        StockStatus.Quarantine or StockStatus.QualityInspection => ScanStockBucket.Quarantine,
        StockStatus.InTransit => null,
        _ => ScanStockBucket.Blocked
    };

    // ── answers ───────────────────────────────────────────────────────────────────────────────────────────

    private static ScanVerification Done(ScanVerdict verdict, ScanParsed parsed, ScanResolved resolved, bool foundStock = false)
        => new(verdict, parsed, resolved, foundStock, null);

    private async Task<ScanVerification> DoneAsync(ScanVerdict verdict, ScanParsed parsed, ScanResolved resolved, (Guid SkuId, SkuLevel Level)? sku,
        bool foundStock, CancellationToken ct)
    {
        if (sku is not null) await FillSkuAsync(resolved, sku.Value, ct);
        return new ScanVerification(verdict, parsed, resolved, foundStock, null);
    }

    /// <summary>The SKU's code and name for the screen (a screen never shows an id — pack §4).</summary>
    private async Task FillSkuAsync(ScanResolved resolved, (Guid SkuId, SkuLevel Level) sku, CancellationToken ct)
    {
        resolved.SkuId = sku.SkuId;
        resolved.SkuLevel = sku.Level.ToString();
        try
        {
            var reference = await _products.GetSkuAsync(sku.SkuId, sku.Level, ct);
            resolved.SkuCode = reference?.CanonicalCode;
            // the SKU's OWN name (PRODUCT-MASTER getSku name — owner decision 2026-11-13), never the product's; none → the member is not written
            resolved.SkuName = string.IsNullOrWhiteSpace(reference?.Name) ? null : reference.Name;
            if (Guid.TryParse(reference?.ItemId, out var itemId)) resolved.ItemId = itemId;
        }
        catch (ProductMasterUnavailableException ex)
        {
            throw new BarcodeStoreUnavailableException("PRODUCT-MASTER could not be reached.", ex);
        }
    }

    /// <summary>The text key of a verdict's message; the Pick texts tell the worker to see the supervisor (the allocation must change).</summary>
    public static string MessageKey(ScanVerdict verdict, bool foundStock, ScanContextKind kind)
    {
        if (verdict.IsAccepted) return kind == ScanContextKind.Query ? "Scan.Query" : foundStock ? "Scan.FoundStock" : "Scan.Accepted";
        var key = BarcodeText.ScanKey(verdict.ReasonCode!);
        if (verdict is { ReasonCode: ScanReasonCodes.ProductNotVerifiable, Outcome: ScanOutcome.Rejected }) return key + ".Label";
        var allocationBound = verdict.ReasonCode is ScanReasonCodes.WrongLocation or ScanReasonCodes.DifferentLot;
        return kind == ScanContextKind.Pick && allocationBound ? key + ".Pick" : key;
    }
}
