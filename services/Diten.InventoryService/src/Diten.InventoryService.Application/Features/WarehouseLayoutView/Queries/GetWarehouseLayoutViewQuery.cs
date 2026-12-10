using Diten.InventoryService.Application.Common.Models;
using MediatR;

namespace Diten.InventoryService.Application.Features.WarehouseLayoutView.Queries;

/// <summary>
/// <c>GET /api/warehouse/layout-view?warehouseId=&amp;zoneId=&amp;includeInactive=</c> (MOD-0178-FU02 §8.2) — raw query strings, checked by
/// <c>GetWarehouseLayoutViewValidator</c>. <paramref name="IncludeStockDetail"/> is NOT a parameter: the controller sets it from the caller's
/// token (<c>inventory.stock.read</c>, AA-17); no query value can turn it on. The scope comes from the token + the selected company.
/// </summary>
public sealed record GetWarehouseLayoutViewQuery(string? WarehouseId, string? ZoneId, string? IncludeInactive, bool IncludeStockDetail)
    : IRequest<Response<WarehouseLayoutViewDto>>;
