using Diten.InventoryService.Application.Common;
using Diten.InventoryService.Application.Features.BarcodeSettings.Commands;
using Diten.InventoryService.Domain.Barcode.Rules;
using FluentValidation;

namespace Diten.InventoryService.Application.Features.BarcodeSettings.Validators;

/// <summary>
/// Pack §4.4, §12 — every member of the setting inside its range (400 <c>INVALID_REQUEST</c>, nothing written; AC-22); DL-3: at most
/// <see cref="BarcodeSettingsRules.MaxScanRequiredWarehouses"/> scan-required warehouses (whether each is the company's ACTIVE warehouse is
/// the handler's read — 422 <c>UNKNOWN_LOCATION</c>).
/// </summary>
public sealed class UpdateBarcodeSettingsValidator : AbstractValidator<UpdateBarcodeSettingsCommand>
{
    public UpdateBarcodeSettingsValidator() => RuleFor(x => x.Settings).Custom((s, context) =>
    {
        var error = BarcodeSettingsRules.RangeError(s.SilentDeviceHours, s.LowBatteryPercent, s.PinMaxAttempts, s.PinLockMinutes, s.PinValidityDays,
            s.ScanSessionMaxMinutes);
        if (error is null && s.ScanRequiredWarehouseIds is { Count: > BarcodeSettingsRules.MaxScanRequiredWarehouses })
            error = $"scanRequiredWarehouseIds must hold at most {BarcodeSettingsRules.MaxScanRequiredWarehouses} warehouses.";
        if (error is not null)
            context.AddFailure(new FluentValidation.Results.ValidationFailure("request", error) { ErrorCode = InventoryErrorCodes.InvalidRequest });
    });
}
