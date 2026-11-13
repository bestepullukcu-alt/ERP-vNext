using Diten.InventoryService.Application.Common;
using Diten.InventoryService.Application.Features.BarcodeSettings.Commands;
using Diten.InventoryService.Domain.Barcode.Rules;
using FluentValidation;

namespace Diten.InventoryService.Application.Features.BarcodeSettings.Validators;

/// <summary>Pack §4.4, §12 — every member of the setting inside its range (400 <c>INVALID_REQUEST</c>, nothing written; AC-22).</summary>
public sealed class UpdateBarcodeSettingsValidator : AbstractValidator<UpdateBarcodeSettingsCommand>
{
    public UpdateBarcodeSettingsValidator() => RuleFor(x => x.Settings).Custom((s, context) =>
    {
        var error = BarcodeSettingsRules.RangeError(s.SilentDeviceHours, s.LowBatteryPercent, s.PinMaxAttempts, s.PinLockMinutes, s.PinValidityDays,
            s.ScanSessionMaxMinutes);
        if (error is not null)
            context.AddFailure(new FluentValidation.Results.ValidationFailure("request", error) { ErrorCode = InventoryErrorCodes.InvalidRequest });
    });
}
