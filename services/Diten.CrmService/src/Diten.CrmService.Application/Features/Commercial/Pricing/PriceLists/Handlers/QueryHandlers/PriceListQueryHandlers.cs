using ClosedXML.Excel;
using Diten.CrmService.Application.Common;
using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Features.Commercial.Pricing.PriceLists.Queries;
using Diten.CrmService.Application.Features.Commercial.Sellers;
using Diten.CrmService.Domain.Entities;
using Diten.CrmService.Domain.Entities.Commercial;
using Diten.CrmService.Domain.Repositories.Commercial;
using MediatR;

namespace Diten.CrmService.Application.Features.Commercial.Pricing.PriceLists.Handlers.QueryHandlers;

/// <summary>WP-VW-W6 W6-BE-b — the price list reads. Tenant scoped (another tenant's id → 404); the phase of a published list
/// is derived at read time; a list in review older than the reconcile window is checked against MOD-0023 first.</summary>
public sealed class PriceListQueryHandlers :
    IRequestHandler<GetPriceListListQuery, Response<PriceListPageDto>>,
    IRequestHandler<GetPriceListByIdQuery, Response<PriceListDto>>,
    IRequestHandler<GetPriceListItemsQuery, Response<PriceListItemPageDto>>,
    IRequestHandler<GetPriceListExportQuery, Response<PriceListExportDto>>
{
    private readonly ITenantContext _tenant;
    private readonly IPriceListRepository _lists;
    private readonly IPriceListItemRepository _items;
    private readonly SellerResolver _sellers;
    private readonly PricingApprovalReconciler? _reconciler;
    private readonly TimeProvider _clock;

    public PriceListQueryHandlers(ITenantContext tenant, IPriceListRepository lists, IPriceListItemRepository items,
        SellerResolver sellers, PricingApprovalReconciler? reconciler = null, TimeProvider? clock = null)
    {
        _tenant = tenant;
        _lists = lists;
        _items = items;
        _sellers = sellers;
        _reconciler = reconciler;
        _clock = clock ?? TimeProvider.System;
    }

    public async Task<Response<PriceListPageDto>> Handle(GetPriceListListQuery request, CancellationToken ct)
    {
        if (_tenant.TenantId is not { } tenantId)
        {
            return PricingCommon.Invalid<PriceListPageDto>("Tenant context is required.");
        }

        var (page, size) = Paging(request.Page, request.PageSize);
        var status = PricingCommon.Clean(request.Status)?.ToLowerInvariant();
        var isPhase = PricingCommon.In(status, PriceListPhases.All);
        if (status is not null && !isPhase && !PricingCommon.In(status, PriceListStatuses.All))
        {
            return PricingCommon.Invalid<PriceListPageDto>($"status is a list status or a phase ({string.Join(" / ", PriceListPhases.All)}).");
        }

        if (!TryOwner(request.Seller, out var owner))
        {
            return PricingCommon.Invalid<PriceListPageDto>(OwnerMessage);
        }

        var filter = new PriceListFilter(request.LegalEntityId, PricingCommon.Clean(request.CountryCode)?.ToUpperInvariant(),
            request.Currency is null ? null : PricingCommon.NormalizeCurrency(request.Currency), PricingCommon.Clean(request.Kind)?.ToLowerInvariant(),
            status is null ? null : new[] { isPhase ? PriceListStatuses.Published : status }, PricingCommon.Clean(request.Search), owner);
        var today = PricingCommon.Today(_clock);

        if (isPhase)
        {
            // a phase is derived: read the published lists of the filter, keep the phase, page in memory (lists are few). The
            // distributors of ALL of them are found before the page is cut: the total counts them too.
            var (all, _) = await _lists.ListAsync(tenantId, filter, 0, int.MaxValue, ct);
            if (await PhaseReaderAsync(tenantId, all, today, ct) is not { } phases)
            {
                return PricingCommon.AccountsUnavailable<PriceListPageDto>();
            }

            var rows = all.Where(l => l.TenantId == tenantId)
                .Select(phases)
                .Where(d => d.Phase == status)
                .ToList();
            return Response<PriceListPageDto>.Success(new PriceListPageDto(rows.Skip((page - 1) * size).Take(size).ToList(), rows.Count, page, size));
        }

        var (items, total) = await _lists.ListAsync(tenantId, filter, (page - 1) * size, size, ct);
        items = await ReconcileAsync(tenantId, items, ct);
        return await PhaseReaderAsync(tenantId, items, today, ct) is { } toDto
            ? Response<PriceListPageDto>.Success(new PriceListPageDto(
                items.Where(l => l.TenantId == tenantId).Select(toDto).ToList(), total, page, size))
            : PricingCommon.AccountsUnavailable<PriceListPageDto>();
    }

    public async Task<Response<PriceListDto>> Handle(GetPriceListByIdQuery request, CancellationToken ct)
    {
        if (_tenant.TenantId is not { } tenantId)
        {
            return PricingCommon.Invalid<PriceListDto>("Tenant context is required.");
        }

        var list = await GetAsync(tenantId, request.Id, ct);
        if (list is null)
        {
            return PricingCommon.NotFound<PriceListDto>();
        }

        list = (await ReconcileAsync(tenantId, new[] { list }, ct)).Single();
        return await PhaseReaderAsync(tenantId, new[] { list }, PricingCommon.Today(_clock), ct) is { } toDto
            ? Response<PriceListDto>.Success(toDto(list))
            : PricingCommon.AccountsUnavailable<PriceListDto>();
    }

    public async Task<Response<PriceListItemPageDto>> Handle(GetPriceListItemsQuery request, CancellationToken ct)
    {
        if (_tenant.TenantId is not { } tenantId)
        {
            return PricingCommon.Invalid<PriceListItemPageDto>("Tenant context is required.");
        }

        var list = await GetAsync(tenantId, request.Id, ct);
        if (list is null)
        {
            return PricingCommon.NotFound<PriceListItemPageDto>();
        }

        var diff = PricingCommon.Clean(request.Diff)?.ToLowerInvariant();
        if (diff is not null && diff != "previous")
        {
            return PricingCommon.Invalid<PriceListItemPageDto>("diff is 'previous' or absent.");
        }

        var (page, size) = Paging(request.Page, request.PageSize);
        var (items, total) = await _items.ListAsync(tenantId, list.Id, PricingCommon.Clean(request.Search), (page - 1) * size, size, ct);
        items = items.Where(i => i.TenantId == tenantId && !i.IsDeleted).ToList();
        if (diff is null || list.PreviousPriceListId is not { } previousId || await GetAsync(tenantId, previousId, ct) is not { } previous)
        {
            return Response<PriceListItemPageDto>.Success(new PriceListItemPageDto(items.Select(i => PriceListMapping.ToDto(i)).ToList(), total,
                page, size, diff is null ? null : Array.Empty<PriceListItemDto>()));
        }

        var previousItems = (await _items.ListAllAsync(tenantId, previous.Id, ct)).Where(i => !i.IsDeleted && i.TenantId == tenantId)
            .GroupBy(i => i.SkuId).ToDictionary(g => g.Key, g => g.First());
        var current = (await _items.ListAllAsync(tenantId, list.Id, ct)).Where(i => !i.IsDeleted).Select(i => i.SkuId).ToHashSet();
        var removed = previousItems.Values.Where(p => !current.Contains(p.SkuId))
            .OrderBy(p => p.SkuCode, StringComparer.Ordinal)
            .Select(p => PriceListMapping.ToDto(p, new PriceListItemDiffDto(PriceListDiffKinds.Removed, p.DepotPrice, p.PharmacistPurchasePrice,
                p.PublicPrice, p.VatRate)))
            .ToList();
        return Response<PriceListItemPageDto>.Success(new PriceListItemPageDto(
            items.Select(i => PriceListMapping.ToDto(i, PriceListMapping.Diff(i, previousItems.GetValueOrDefault(i.SkuId)))).ToList(),
            total, page, size, removed));
    }

    public async Task<Response<PriceListExportDto>> Handle(GetPriceListExportQuery request, CancellationToken ct)
    {
        if (_tenant.TenantId is not { } tenantId)
        {
            return PricingCommon.Invalid<PriceListExportDto>("Tenant context is required.");
        }

        using var workbook = new XLWorkbook();
        string fileName;
        if (request.PriceListId is { } listId)
        {
            var list = await GetAsync(tenantId, listId, ct);
            if (list is null)
            {
                return PricingCommon.NotFound<PriceListExportDto>();
            }

            var sheet = workbook.AddWorksheet("items");
            var header = new[] { "skuCode", "skuName", "gtin", "depotPrice", "pharmacistPurchasePrice", "publicPrice", "vatRate", "currency" };
            for (var c = 0; c < header.Length; c++)
            {
                sheet.Cell(1, c + 1).Value = header[c];
            }

            var row = 2;
            foreach (var item in (await _items.ListAllAsync(tenantId, list.Id, ct)).Where(i => !i.IsDeleted && i.TenantId == tenantId)
                         .OrderBy(i => i.SkuCode, StringComparer.Ordinal))
            {
                sheet.Cell(row, 1).Value = item.SkuCode;
                sheet.Cell(row, 2).Value = item.SkuName;
                sheet.Cell(row, 3).Value = item.Gtin;
                sheet.Cell(row, 4).Value = item.DepotPrice;
                sheet.Cell(row, 5).Value = item.PharmacistPurchasePrice;
                sheet.Cell(row, 6).Value = item.PublicPrice;
                sheet.Cell(row, 7).Value = item.VatRate;
                sheet.Cell(row, 8).Value = list.Currency;
                row++;
            }

            fileName = $"price-list-{list.LegalEntityCode ?? list.LegalEntityId.ToString("N")[..8]}-{list.CountryCode}-v{list.ListVersion}.xlsx";
        }
        else
        {
            if (!TryOwner(request.Seller, out var owner))
            {
                return PricingCommon.Invalid<PriceListExportDto>(OwnerMessage);
            }

            var status = PricingCommon.Clean(request.Status)?.ToLowerInvariant();
            var (lists, _) = await _lists.ListAsync(tenantId, new PriceListFilter(request.LegalEntityId,
                PricingCommon.Clean(request.CountryCode)?.ToUpperInvariant(), request.Currency is null ? null : PricingCommon.NormalizeCurrency(request.Currency),
                PricingCommon.Clean(request.Kind)?.ToLowerInvariant(),
                status is null || PricingCommon.In(status, PriceListPhases.All) ? null : new[] { status }, Owner: owner), 0, int.MaxValue, ct);
            if (await PhaseReaderAsync(tenantId, lists, PricingCommon.Today(_clock), ct) is not { } toDto)
            {
                return PricingCommon.AccountsUnavailable<PriceListExportDto>();
            }

            var sheet = workbook.AddWorksheet("price-lists");
            var header = new[] { "name", "legalEntity", "country", "currency", "kind", "validFrom", "validTo", "status", "items", "version" };
            for (var c = 0; c < header.Length; c++)
            {
                sheet.Cell(1, c + 1).Value = header[c];
            }

            var row = 2;
            foreach (var dto in lists.Where(l => l.TenantId == tenantId).Select(toDto)
                         .Where(d => status is null || !PricingCommon.In(status, PriceListPhases.All) || d.Phase == status))
            {
                sheet.Cell(row, 1).Value = dto.Name;
                sheet.Cell(row, 2).Value = dto.LegalEntityCode ?? dto.LegalEntityName;
                sheet.Cell(row, 3).Value = dto.CountryCode;
                sheet.Cell(row, 4).Value = dto.Currency;
                sheet.Cell(row, 5).Value = dto.Kind;
                sheet.Cell(row, 6).Value = dto.ValidFrom.ToString("yyyy-MM-dd");
                sheet.Cell(row, 7).Value = dto.EffectiveValidTo?.ToString("yyyy-MM-dd");
                sheet.Cell(row, 8).Value = dto.Badge;
                sheet.Cell(row, 9).Value = dto.ItemCount;
                sheet.Cell(row, 10).Value = dto.ListVersion;
                row++;
            }

            fileName = "price-lists.xlsx";
        }

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return Response<PriceListExportDto>.Success(new PriceListExportDto(fileName,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", stream.ToArray()));
    }

    private async Task<PriceList?> GetAsync(Guid tenantId, Guid id, CancellationToken ct)
        => await _lists.GetByIdAsync(tenantId, id, ct) is { } list && list.TenantId == tenantId && !list.IsDeleted ? list : null;

    /// <summary>The rows of these lists with their phases: the published lists of their owners in one read, and the distributor of
    /// every distinct owner account in one resolution. Null = the accounts cannot be read (503, no guessed phase).</summary>
    private async Task<Func<PriceList, PriceListDto>?> PhaseReaderAsync(Guid tenantId, IReadOnlyCollection<PriceList> lists, DateOnly today,
        CancellationToken ct)
    {
        var keys = lists.Select(l => (l.LegalEntityId, CountryCode: l.SellerAccountId is null ? l.CountryCode : string.Empty, l.SellerAccountId))
            .Distinct().ToList();
        var published = keys.Count == 0 ? Array.Empty<PriceList>() : await _lists.ListPublishedForAsync(tenantId, keys, ct);
        var owners = lists.Where(l => l.IsPublished() && l.SellerAccountId is not null).Select(l => l.SellerAccountId!.Value).Distinct().ToList();
        IReadOnlyDictionary<Guid, SellerResolution> sellers = new Dictionary<Guid, SellerResolution>();
        if (owners.Count > 0)
        {
            if (await _sellers.ResolveManyAsync(tenantId, owners, ct) is not { } found)
            {
                return null;
            }

            sellers = found;
        }

        return list => PriceListMapping.ToDto(list, published, today,
            list.SellerAccountId is { } owner && sellers.TryGetValue(owner, out var seller) ? seller.DistributorAccountId : null);
    }

    private const string OwnerMessage = "seller is 'own', an account id or absent.";

    /// <summary>MOD-0156-FU04 §12 — <c>seller</c>: absent = every list (no filter), <c>own</c> = our company's, an account id.</summary>
    private static bool TryOwner(string? seller, out PriceListOwnerFilter? owner)
    {
        owner = null;
        var value = PricingCommon.Clean(seller);
        if (value is null)
        {
            return true;
        }

        if (string.Equals(value, "own", StringComparison.OrdinalIgnoreCase))
        {
            owner = new PriceListOwnerFilter(null);
            return true;
        }

        if (!Guid.TryParse(value, out var accountId) || accountId == Guid.Empty)
        {
            return false;
        }

        owner = new PriceListOwnerFilter(accountId);
        return true;
    }

    private async Task<IReadOnlyList<PriceList>> ReconcileAsync(Guid tenantId, IReadOnlyList<PriceList> lists, CancellationToken ct)
    {
        if (_reconciler is null || lists.All(l => l.OpenRound() is null))
        {
            return lists;
        }

        if (await _reconciler.ReconcileAsync(tenantId, PricingApprovalKinds.PriceList, lists, ct) == 0)
        {
            return lists;
        }

        var reloaded = new List<PriceList>(lists.Count);
        foreach (var list in lists)
        {
            reloaded.Add(await GetAsync(tenantId, list.Id, ct) ?? list);
        }

        return reloaded;
    }

    internal static (int Page, int Size) Paging(int? page, int? size)
        => (Math.Max(1, page ?? 1), Math.Clamp(size ?? PricingLimits.DefaultPageSize, 1, PricingLimits.MaxPageSize));
}
