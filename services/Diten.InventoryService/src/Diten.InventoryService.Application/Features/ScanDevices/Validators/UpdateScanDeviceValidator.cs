using Diten.InventoryService.Application.Features.ScanDevices.Commands;
using FluentValidation;

namespace Diten.InventoryService.Application.Features.ScanDevices.Validators;

/// <summary>Pack §12 — the editable members' shape: name 2..80, a non-empty warehouse id when given, note at most 500.</summary>
public sealed class UpdateScanDeviceValidator : AbstractValidator<UpdateScanDeviceCommand>
{
    public UpdateScanDeviceValidator() => RuleFor(x => x.Device)
        .Custom((device, context) => ScanDeviceShape.NameAndNote(device.Name, device.WarehouseId, device.Note, context));
}
