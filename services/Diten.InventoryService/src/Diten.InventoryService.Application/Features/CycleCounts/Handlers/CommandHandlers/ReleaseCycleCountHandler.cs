using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.CycleCounting;
using Diten.InventoryService.Application.Features.CycleCounting.Services;
using Diten.InventoryService.Application.Features.CycleCounts.Commands;
using Diten.InventoryService.Domain.CycleCounting.Entities;
using Diten.InventoryService.Domain.CycleCounting.Enums;
using Diten.InventoryService.Domain.CycleCounting.Repositories;
using Diten.InventoryService.Domain.CycleCounting.Rules;
using Diten.InventoryService.Domain.Enums;
using Diten.InventoryService.Domain.Traceability.Repositories;
using Diten.InventoryService.Domain.Traceability.Rules;
using MediatR;

namespace Diten.InventoryService.Application.Features.CycleCounts.Handlers.CommandHandlers;

/// <summary>
/// <c>releaseCycleCount</c> (pack §8.2; AC-2, AC-4, AC-13, AC-52 (a)). Draft only. <c>SnapshotAt</c> = the moment the release begins on
/// MOD-0181's own clock. ONE snapshot transaction (pack §8.2 rule 4): the scope bins, their AVAILABLE balance rows with stock (Q-8 = A) and the
/// window's movement ids are read from one snapshot; then the count (compare-and-set), a claim for EVERY scope bin (an empty bin too — F-6;
/// the partial unique index refuses a bin another open count holds → 409 <c>COUNT_SCOPE_OVERLAP</c>, the loser keeps nothing), the
/// <c>Snapshot</c> lines and the <c>Released</c> event (counts only — no expected quantity, F-13). PRODUCT-MASTER's serial flags are read
/// OUTSIDE the transaction, from a plain pre-read of the scope's SKUs: a SKU that arrives between that pre-read and the snapshot ends the attempt
/// without a write and its flags are read before the next attempt (at most three). No ledger movement is ever blocked (Q-6 = B).
/// <para>MOD-0181-FU01 (pack §8.1, AC-5): the same pre-read (<c>ScopePreviewAsync</c> — the scope's bins, SKU keys and registered lot ids) also
/// fills the display values before the transaction opens: SKU code / name from the SAME <c>getSku</c> call as the serial flag, the bin codes
/// from ONE location read, the lot numbers from ONE lot read. A key that was read and has no value is cached as "none" (never read again). The
/// snapshot transaction writes the lines from that cache only — no read and no HTTP call inside it; a SKU, bin or lot that arrives in between
/// takes the same fallback as a late SKU flag. A display value that cannot be read never refuses the release. The <c>Released</c> event does not
/// carry them.</para>
/// </summary>
public sealed class ReleaseCycleCountHandler : CycleCountCommandHandler, IRequestHandler<ReleaseCycleCountCommand, Response<CycleCountDto>>
{
    private const int MaxAttempts = 3;

    private readonly CycleCountProductFlags _products;
    private readonly ILotRepository _lots;

    public ReleaseCycleCountHandler(ICycleCountRepository repository, CycleCountSupport support, CycleCountProductFlags products, ILotRepository lots)
        : base(repository, support)
    {
        _products = products;
        _lots = lots;
    }

    public async Task<Response<CycleCountDto>> Handle(ReleaseCycleCountCommand request, CancellationToken ct)
    {
        const string op = CycleCountContract.OpReleaseCycleCount;
        var fingerprint = CycleCountSupport.Fingerprint(("op", op), ("countId", request.CountId.ToString("D")));
        if (await ReplayAsync(request.CountId, op, request.IdempotencyKey, fingerprint, ct) is { } replay) return replay;

        var count = await Repository.FindAsync(request.CountId, ct);
        if (count is null) return CycleCountSupport.NotFound<CycleCountDto>();
        if (count.Version != request.ExpectedVersion) return CycleCountSupport.Conflict<CycleCountDto>();
        if (!CycleCountRules.IsDraft(count)) return CycleCountSupport.InvalidState<CycleCountDto>(count.Status);

        var snapshotAt = Support.Now();
        var scope = new CycleCountScopeRequest(count.WarehouseId, count.CountType == CycleCountType.Full, count.ScopeLocationIds, count.ScopeSkuIds,
            CycleCountRules.WindowStart(snapshotAt));
        var shown = new DisplayCache();
        // DL-3 (Q-24 = A): the line limit is the company setting (default 2000)
        var limit = CycleCountPolicy.Of(await Repository.FindSettingsAsync(ct)).MaxLinesPerCount;
        try
        {
            // the flags of the scope's SKUs — and the display values of its SKUs, bins and lots — BEFORE the snapshot transaction (no HTTP call
            // and no extra read while it is open): normally ONE snapshot attempt
            var preview = await Repository.ScopePreviewAsync(scope, ct);
            if (await FillAsync(shown, preview.Skus, preview.BinIds, preview.LotIds, ct) is { } refusal) return refusal;
        }
        catch (CycleCountInventoryUnavailableException)
        {
            return CycleCountSupport.Fail<CycleCountDto>(CycleCountErrorCodes.InventoryUnavailable, "The stock of the scope could not be read; nothing was written.", 503);
        }

        for (var attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            Attempt result;
            try
            {
                result = await TryReleaseAsync(count, scope, snapshotAt, shown, limit, request.IdempotencyKey, fingerprint, ct);
            }
            catch (CycleCountDuplicateException ex)
            {
                if (await ReplayAsync(count.Id, op, request.IdempotencyKey, fingerprint, ct) is { } twin) return twin;
                return ex.Index == CycleCountUniqueIndex.BinClaim
                    ? CycleCountSupport.Fail<CycleCountDto>(CycleCountErrorCodes.ScopeOverlap,
                        "A bin of this scope is already being counted by another open count.", 409)
                    : CycleCountSupport.Conflict<CycleCountDto>();
            }
            catch (CycleCountInventoryUnavailableException)
            {
                return CycleCountSupport.Fail<CycleCountDto>(CycleCountErrorCodes.InventoryUnavailable, "The stock snapshot could not be read; nothing was written.", 503);
            }

            switch (result.Kind)
            {
                case AttemptKind.Released:
                    return Response<CycleCountDto>.Success(CycleCountReads.Dto(result.Count!));
                case AttemptKind.Refused:
                    return result.Refusal!;
                case AttemptKind.Lost:
                    return await ReplayAsync(count.Id, op, request.IdempotencyKey, fingerprint, ct) ?? CycleCountSupport.Conflict<CycleCountDto>();
                case AttemptKind.NeedsFlags:
                    // only a race: a SKU, bin or lot that reached the scope after the pre-read — read outside the transaction, then try again
                    if (await FillAsync(shown, result.MissingFlags!, result.MissingBins!, result.MissingLots!, ct) is { } refusal) return refusal;
                    break;
            }
        }

        return CycleCountSupport.Fail<CycleCountDto>(CycleCountErrorCodes.Conflict, "The scope kept changing while it was read; retry the release.", 409);
    }

    private enum AttemptKind
    {
        Released,
        Refused,
        Lost,
        NeedsFlags
    }

    private sealed record Attempt(AttemptKind Kind, CycleCount? Count = null, Response<CycleCountDto>? Refusal = null,
        IReadOnlyList<(Guid ItemId, Guid SkuId, SkuLevel Level)>? MissingFlags = null, IReadOnlyList<Guid>? MissingBins = null,
        IReadOnlyList<Guid>? MissingLots = null);

    /// <summary>
    /// What the release read OUTSIDE its snapshot transaction, by key: the SKU's serial flag with its code / name, the bin's code and the
    /// registered lot's number. A key that is present with a null value was read and has none — it is not read again.
    /// </summary>
    private sealed class DisplayCache
    {
        public Dictionary<(Guid ItemId, Guid SkuId, SkuLevel Level), CycleCountProductFlags.CycleCountSkuFlags> Skus { get; } = [];

        public Dictionary<Guid, string?> BinCodes { get; } = [];

        public Dictionary<Guid, string?> LotNumbers { get; } = [];

        /// <summary>Pack §4.1: a registered lot's number from the cache; a typed lot text is the number itself; no lot, no number.</summary>
        public string? LotNumber(string? lotId)
            => LotPostingRules.IsRegisteredLotForm(lotId, out var id) ? LotNumbers.GetValueOrDefault(id) : CycleCountSupport.Trimmed(lotId);
    }

    /// <summary>
    /// Reads — outside any transaction, in this order — the PRODUCT-MASTER flags + code / name of <paramref name="skus"/> (one <c>getSku</c> per
    /// SKU), the codes of <paramref name="bins"/> (one read) and the numbers of <paramref name="lots"/> (one read) into the cache. Only the
    /// PRODUCT-MASTER read can refuse (as before MOD-0181-FU01); a bin or lot without a value is cached as none.
    /// </summary>
    private async Task<Response<CycleCountDto>?> FillAsync(DisplayCache shown, IReadOnlyCollection<(Guid ItemId, Guid SkuId, SkuLevel Level)> skus,
        IReadOnlyCollection<Guid> bins, IReadOnlyCollection<Guid> lots, CancellationToken ct)
    {
        var (read, refusal) = await _products.SerialFlagsAsync<CycleCountDto>(skus, ct);
        if (refusal is not null) return refusal;
        foreach (var (key, value) in read!) shown.Skus[key] = value;

        if (bins.Count > 0)
        {
            var codes = (await Repository.LocationNamesAsync(bins, ct)).ToDictionary(x => x.Id, x => CycleCountSupport.Trimmed(x.Code));
            foreach (var bin in bins) shown.BinCodes[bin] = codes.GetValueOrDefault(bin);
        }

        if (lots.Count > 0)
        {
            var numbers = (await _lots.FindManyAsync(lots, ct)).ToDictionary(x => x.Id, x => CycleCountSupport.Trimmed(x.LotNumber));
            foreach (var lot in lots) shown.LotNumbers[lot] = numbers.GetValueOrDefault(lot);
        }

        return null;
    }

    private async Task<Attempt> TryReleaseAsync(CycleCount count, CycleCountScopeRequest scope, DateTimeOffset snapshotAt, DisplayCache shown, int limit,
        string key, string fingerprint, CancellationToken ct)
    {
        Attempt result = new(AttemptKind.Lost);
        await Repository.InTransactionAsync(async (session, tx) =>
        {
            var snapshot = await session.ReadScopeSnapshotAsync(scope, tx);
            if (snapshot.BinIds.Count == 0)
            {
                result = new Attempt(AttemptKind.Refused, Refusal: CycleCountSupport.Fail<CycleCountDto>(CycleCountErrorCodes.ScopeEmpty,
                    "The scope has no active stockable location to count.", 422));
                return new CycleCountWriteOutcome(0, count.Id);
            }

            if (snapshot.BinIds.Count > limit || snapshot.Rows.Count > limit)
            {
                result = new Attempt(AttemptKind.Refused, Refusal: CycleCountSupport.Fail<CycleCountDto>(CycleCountErrorCodes.ScopeTooLarge,
                    "The scope is larger than one count may hold; split it.", 422, new Dictionary<string, object?>
                    {
                        ["binCount"] = snapshot.BinIds.Count, ["lineCount"] = snapshot.Rows.Count, ["maxLinesPerCount"] = limit
                    }));
                return new CycleCountWriteOutcome(0, count.Id);
            }

            // a key the pre-read never named (it reached the scope since): name it, write nothing, read it outside the transaction
            var missing = snapshot.Rows.Select(r => (r.ItemId, r.SkuId, r.SkuLevel)).Distinct().Where(k => !shown.Skus.ContainsKey(k)).ToList();
            var missingBins = snapshot.Rows.Select(r => r.LocationId).Distinct().Where(b => !shown.BinCodes.ContainsKey(b)).ToList();
            var missingLots = snapshot.Rows.Select(r => LotPostingRules.IsRegisteredLotForm(r.LotId, out var lot) ? lot : (Guid?)null)
                .Where(l => l is not null && !shown.LotNumbers.ContainsKey(l.Value)).Select(l => l!.Value).Distinct().ToList();
            if (missing.Count > 0 || missingBins.Count > 0 || missingLots.Count > 0)
            {
                result = new Attempt(AttemptKind.NeedsFlags, MissingFlags: missing, MissingBins: missingBins, MissingLots: missingLots);
                return new CycleCountWriteOutcome(0, count.Id);
            }

            var now = Support.Now();
            var copy = Copy(count);
            copy.Status = CycleCountStatus.Released;
            copy.SnapshotAt = snapshotAt;
            copy.ScopeBinIds = [.. snapshot.BinIds];
            copy.SnapshotTransactionIds = [.. snapshot.TransactionIds];
            copy.LineCount = snapshot.Rows.Count;
            copy.Version = count.Version + 1;
            copy.UpdatedAt = now;

            var lines = snapshot.Rows
                .OrderBy(r => r.LocationId).ThenBy(r => r.SkuId).ThenBy(r => r.LotId, StringComparer.Ordinal)
                .Select(r =>
                {
                    var sku = shown.Skus[(r.ItemId, r.SkuId, r.SkuLevel)];
                    return new CycleCountLine
                    {
                        Id = Guid.NewGuid(), CreatedAt = now, Version = 1, CountId = count.Id, WarehouseId = count.WarehouseId, LocationId = r.LocationId,
                        ItemId = r.ItemId, SkuId = r.SkuId, SkuLevel = r.SkuLevel, LotId = r.LotId, StockStatus = r.StockStatus, BaseUomId = r.BaseUomId,
                        Origin = CycleCountLineOrigin.Snapshot, ExpectedQuantity = r.OnHand, SerialControlled = sku.SerialControlled,
                        Status = CycleCountLineStatus.Open,
                        // MOD-0181-FU01 (pack §4.1): written once, from the cache only — nothing is read inside this transaction
                        LocationCode = shown.BinCodes[r.LocationId],
                        SkuCode = sku.SkuCode,
                        SkuName = sku.SkuName,
                        LotNumber = shown.LotNumber(r.LotId)
                    };
                }).ToList();
            var claims = snapshot.BinIds.Select(bin => new CycleCountBinClaim
            {
                Id = Guid.NewGuid(), CreatedAt = now, Version = 1, BinId = bin, CountId = count.Id, Open = true, ClaimedAt = now
            }).ToList();
            // F-13: the Released event carries counts only — never a per-line expected quantity
            var released = Support.Event(copy, CycleCountEventKind.Released, now, new Dictionary<string, string?>
            {
                ["snapshotAt"] = CycleCountSupport.Wire(snapshotAt), ["binCount"] = CycleCountSupport.Int(snapshot.BinIds.Count),
                ["lineCount"] = CycleCountSupport.Int(lines.Count), ["claimedBinCount"] = CycleCountSupport.Int(claims.Count)
            }, key, CycleCountContract.OpReleaseCycleCount, fingerprint);

            if (!await session.ReplaceCountAsync(copy, count.Version, tx))
            {
                result = new Attempt(AttemptKind.Lost);
                return new CycleCountWriteOutcome(0, count.Id);
            }

            await session.InsertBinClaimsAsync(claims, tx);
            await session.InsertLinesAsync(lines, tx);
            await session.InsertEventsAsync([released], tx);
            result = new Attempt(AttemptKind.Released, copy);
            return new CycleCountWriteOutcome(1, count.Id);
        }, ct);
        return result;
    }
}
