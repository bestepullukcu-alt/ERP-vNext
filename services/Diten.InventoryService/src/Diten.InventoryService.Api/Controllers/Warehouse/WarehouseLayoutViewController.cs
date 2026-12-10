using Diten.InventoryService.Application.Features.WarehouseLayoutView.Queries;
using Diten.InventoryService.Infrastructure.Authorization;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diten.InventoryService.Api.Controllers.Warehouse;

/// <summary>
/// MOD-0178-FU02 DL-1 — <c>GET /api/warehouse/layout-view</c> (pack §8.2): the layout of one warehouse in one read. GET only, no body, no key;
/// <c>warehouse.layout-view.read</c> (AC-1). The stock detail is opened ONLY by the caller's token (<c>inventory.stock.read</c>, the same claim
/// test as the permission handler — AA-17, AC-39); no query value can open it. The answer differs per caller, so it is never cached:
/// <c>Cache-Control: no-store</c> on every answer that reaches this action (AC-42). The scope (tenant + company, the forbidden scope query keys,
/// header ≠ token) is the shared <c>/api/warehouse</c> middleware's (AC-8). No business rule here.
/// </summary>
[Route("api/warehouse")]
[Authorize]
public sealed class WarehouseLayoutViewController : CustomBaseController
{
    private readonly IMediator _mediator;

    public WarehouseLayoutViewController(IMediator mediator) => _mediator = mediator;

    [HttpGet("layout-view")]
    [HasPermission(WarehousePermissions.LayoutViewRead)]
    public async Task<IActionResult> LayoutView([FromQuery] string? warehouseId, [FromQuery] string? zoneId, [FromQuery] string? includeInactive,
        CancellationToken ct)
    {
        Response.Headers.CacheControl = "no-store";
        var query = new GetWarehouseLayoutViewQuery(warehouseId, zoneId, includeInactive, IncludeStockDetail: Holds(InventoryPermissions.Read));
        return CreateActionResultInstance(await _mediator.Send(query, ct));
    }

    /// <summary>The same claim test as <see cref="PermissionAuthorizationHandler"/> (claim type "permission", case-insensitive).</summary>
    private bool Holds(string permission)
        => User.Claims.Any(c => c.Type == "permission" && string.Equals(c.Value, permission, StringComparison.OrdinalIgnoreCase));
}
