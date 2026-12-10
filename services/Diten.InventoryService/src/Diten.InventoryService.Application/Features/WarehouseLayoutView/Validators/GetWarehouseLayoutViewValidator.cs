using Diten.InventoryService.Application.Common;
using Diten.InventoryService.Application.Features.Warehouse.Services;
using Diten.InventoryService.Application.Features.WarehouseLayoutView.Queries;
using FluentValidation;

namespace Diten.InventoryService.Application.Features.WarehouseLayoutView.Validators;

/// <summary>
/// MOD-0178-FU02 §12 — <c>warehouseId</c> required UUID, <c>zoneId</c> optional UUID (the WMS family's lower-case "D" spelling —
/// <see cref="WarehouseSupport.TryParseId"/>), <c>includeInactive</c> optional and exactly <c>true</c> / <c>false</c> (the WMS GET
/// precedent, <c>GetScanEventListHandler</c>). Any failure → 400 <c>INVALID_REQUEST</c> before the handler, so the reader is never called (AC-8).
/// </summary>
public sealed class GetWarehouseLayoutViewValidator : AbstractValidator<GetWarehouseLayoutViewQuery>
{
    public GetWarehouseLayoutViewValidator()
    {
        RuleFor(x => x.WarehouseId).Must(raw => WarehouseSupport.TryParseId(raw, out _))
            .WithMessage("warehouseId is required and must be a UUID.").WithErrorCode(InventoryErrorCodes.InvalidRequest);
        RuleFor(x => x.ZoneId).Must(raw => raw is null || WarehouseSupport.TryParseId(raw, out _))
            .WithMessage("zoneId must be a UUID.").WithErrorCode(InventoryErrorCodes.InvalidRequest);
        RuleFor(x => x.IncludeInactive).Must(raw => raw is null or "true" or "false")
            .WithMessage("includeInactive must be true or false.").WithErrorCode(InventoryErrorCodes.InvalidRequest);
    }
}
