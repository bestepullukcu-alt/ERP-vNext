using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Features.Commercial.Pricing.PriceLists.Validators;
using Diten.CrmService.Domain.Entities.Commercial;
using Diten.CrmService.Domain.Repositories.Commercial;

namespace Diten.CrmService.Application.Features.Commercial.Pricing.PriceLists;

/// <summary>
/// WP-VW-W6 W6-BE-b — EK-1: the items of a DRAFT list, added / changed / removed by hand, through the SAME checks an
/// imported row passes (<see cref="PriceListItemValidator"/> + the SKU checks below). Every change goes to the change log.
/// <para>MOD-0156-FU04 §4.1 — two steps: <see cref="PrepareAsync"/> runs every check and the MDM read and writes nothing; the
/// caller then records the person on the list; only then <see cref="WriteAsync"/> touches an item.</para>
/// </summary>
public sealed class PriceListItemWriter
{
    private readonly IPriceListItemRepository _items;
    private readonly IPricingSkuDirectory _skus;
    private readonly PricingChangeLogWriter _log;

    public PriceListItemWriter(IPriceListItemRepository items, IPricingSkuDirectory skus, PricingChangeLogWriter log)
    {
        _items = items;
        _skus = skus;
        _log = log;
    }

    /// <summary>A checked batch, ready to write.</summary>
    public sealed record Batch(IReadOnlyList<PriceListItemInput> Upserts, IReadOnlyList<Guid> Removals,
        IReadOnlyDictionary<Guid, PriceListItem> Existing, IReadOnlyDictionary<Guid, PricingSku> Skus)
    {
        public static readonly Batch Empty = new(Array.Empty<PriceListItemInput>(), Array.Empty<Guid>(),
            new Dictionary<Guid, PriceListItem>(), new Dictionary<Guid, PricingSku>());

        public bool IsEmpty => Upserts.Count == 0 && Removals.Count == 0;
    }

    /// <summary>Checks the item changes of a draft list (MDM included); a refusal, else the batch. Nothing is written.</summary>
    public async Task<(Response<PriceListDto>? Refusal, Batch Batch)> PrepareAsync(PriceList list, IReadOnlyList<PriceListItemInput>? upserts,
        IReadOnlyList<Guid>? removals, CancellationToken ct)
    {
        upserts ??= Array.Empty<PriceListItemInput>();
        removals ??= Array.Empty<Guid>();
        if (upserts.Count == 0 && removals.Count == 0)
        {
            return (null, Batch.Empty);
        }

        // 1) shape + prices — the shared item check (EK-1)
        foreach (var input in upserts)
        {
            if (input.ItemId is null && (input.SkuId is null || input.SkuId == Guid.Empty))
            {
                return Refuse(PricingErrors.PriceListItemInvalid, "A new item needs its SKU.", 400);
            }

            if (PriceListItemValidator.CheckPrices(input.DepotPrice, input.PharmacistPurchasePrice, input.PublicPrice, input.VatRate) is { } problem)
            {
                return Refuse(PricingErrors.PriceListItemInvalid, problem, 400);
            }

            if (list.SellerAccountId is not null
                && PriceListItemValidator.CheckSellerPrices(input.DepotPrice, input.PharmacistPurchasePrice, input.PublicPrice) is { } zero)
            {
                return Refuse(PricingErrors.PriceListItemInvalid, zero, 400);
            }
        }

        // 2) the existing items the batch touches, and the SKUs it adds
        var existing = (await _items.ListAllAsync(list.TenantId, list.Id, ct)).Where(i => !i.IsDeleted && i.TenantId == list.TenantId).ToList();
        var byId = existing.ToDictionary(i => i.Id);
        foreach (var id in removals.Concat(upserts.Where(u => u.ItemId is not null).Select(u => u.ItemId!.Value)))
        {
            if (!byId.ContainsKey(id))
            {
                return (PricingCommon.NotFound<PriceListDto>(), Batch.Empty);
            }
        }

        var newSkus = upserts.Where(u => u.ItemId is null).Select(u => u.SkuId!.Value).ToList();
        if (newSkus.Count != newSkus.Distinct().Count())
        {
            return Refuse(PricingErrors.PriceListItemDuplicate, "The same SKU appears twice in the request.", 409);
        }

        var removed = removals.ToHashSet();
        var remainingSkus = existing.Where(i => !removed.Contains(i.Id)).Select(i => i.SkuId).ToHashSet();
        if (newSkus.FirstOrDefault(remainingSkus.Contains) is { } duplicate && duplicate != Guid.Empty)
        {
            return Refuse(PricingErrors.PriceListItemDuplicate, $"The SKU {duplicate:D} is already in the list.", 409);
        }

        IReadOnlyDictionary<Guid, PricingSku> skus = new Dictionary<Guid, PricingSku>();
        if (newSkus.Count > 0)
        {
            var read = await _skus.ReadAsync(newSkus, ct);
            if (read is null)
            {
                return (PricingCommon.MdmUnavailable<PriceListDto>(), Batch.Empty);
            }

            skus = read;
            foreach (var skuId in newSkus)
            {
                if (!skus.TryGetValue(skuId, out var sku))
                {
                    return Refuse(PricingErrors.SkuInvalid, $"The SKU {skuId:D} does not exist.", 400);
                }

                if (sku.IsRetired)
                {
                    return Refuse(PricingErrors.SkuRetired, $"The SKU {sku.Code} is Retired and cannot be priced.", 400);
                }
            }
        }

        return (null, new Batch(upserts, removals, byId, skus));

        static (Response<PriceListDto>?, Batch) Refuse(string code, string message, int status)
            => (PricingCommon.Fail<PriceListDto>(code, message, status), Batch.Empty);
    }

    /// <summary>Writes a checked batch — removals (soft), changes, additions; each with its change-log line. Null = done, else the
    /// refusal (an item was changed by someone else meanwhile).</summary>
    public async Task<Response<PriceListDto>?> WriteAsync(PriceList list, Batch batch, string? actor, CancellationToken ct)
    {
        var (upserts, removals, byId, skus) = batch;
        var entries = new List<PricingChangeLog>();
        foreach (var id in removals)
        {
            var item = byId[id];
            item.IsDeleted = true;
            item.DeletedAt = DateTimeOffset.UtcNow;
            item.UpdatedBy = actor;
            if (!await _items.ReplaceAsync(item, item.Version, ct))
            {
                return PricingCommon.Stale<PriceListDto>();
            }

            entries.Add(_log.Entry(list.TenantId, PricingChangeEntityTypes.PriceListItem, item.Id, item.Version, list.Id,
                PricingChangeActions.ItemRemoved, actor, PricingChangeLogWriter.Diff(("sku", item.SkuCode, null))));
        }

        foreach (var input in upserts.Where(u => u.ItemId is not null))
        {
            var item = byId[input.ItemId!.Value];
            var changes = PricingChangeLogWriter.Diff(
                ("depotPrice", item.DepotPrice, input.DepotPrice), ("pharmacistPurchasePrice", item.PharmacistPurchasePrice, input.PharmacistPurchasePrice),
                ("publicPrice", item.PublicPrice, input.PublicPrice), ("vatRate", item.VatRate, input.VatRate));
            if (changes.Count == 0)
            {
                continue;
            }

            item.DepotPrice = input.DepotPrice;
            item.PharmacistPurchasePrice = input.PharmacistPurchasePrice;
            item.PublicPrice = input.PublicPrice;
            item.VatRate = input.VatRate!.Value;
            item.UpdatedBy = actor;
            item.UpdatedAt = DateTimeOffset.UtcNow;
            if (!await _items.ReplaceAsync(item, item.Version, ct))
            {
                return PricingCommon.Stale<PriceListDto>();
            }

            entries.Add(_log.Entry(list.TenantId, PricingChangeEntityTypes.PriceListItem, item.Id, item.Version, list.Id,
                PricingChangeActions.ItemChanged, actor, changes));
        }

        foreach (var input in upserts.Where(u => u.ItemId is null))
        {
            var sku = skus[input.SkuId!.Value];
            var item = new PriceListItem
            {
                TenantId = list.TenantId, PriceListId = list.Id, SkuId = sku.SkuId, SkuLevel = sku.SkuLevel, SkuCode = sku.Code, SkuName = sku.Name,
                Gtin = sku.Gtin, DepotPrice = input.DepotPrice, PharmacistPurchasePrice = input.PharmacistPurchasePrice, PublicPrice = input.PublicPrice,
                VatRate = input.VatRate!.Value, CreatedBy = actor
            };
            await _items.InsertAsync(item, ct);
            entries.Add(_log.Entry(list.TenantId, PricingChangeEntityTypes.PriceListItem, item.Id, item.Version, list.Id,
                PricingChangeActions.ItemAdded, actor, PricingChangeLogWriter.Created(("sku", sku.Code), ("depotPrice", item.DepotPrice),
                    ("pharmacistPurchasePrice", item.PharmacistPurchasePrice), ("publicPrice", item.PublicPrice), ("vatRate", item.VatRate))));
        }

        await _log.WriteManyAsync(entries, ct);
        return null;
    }
}
