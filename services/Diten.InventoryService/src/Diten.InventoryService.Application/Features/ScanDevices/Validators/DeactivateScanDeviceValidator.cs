using Diten.InventoryService.Application.Features.ScanDevices.Commands;
using FluentValidation;

namespace Diten.InventoryService.Application.Features.ScanDevices.Validators;

/// <summary>
/// Pack §12 — the block command's shape. The reason's own rule (10..500, 400 <c>BARCODE_REASON_REQUIRED</c>) is the handler's, so that the
/// answer carries the reason code rather than the generic one; here only the target is checked.
/// </summary>
public sealed class DeactivateScanDeviceValidator : AbstractValidator<DeactivateScanDeviceCommand>
{
    public DeactivateScanDeviceValidator() => RuleFor(x => x.DeviceId).Custom((id, context) =>
    {
        if (id == Guid.Empty) ScanDeviceShape.Fail(context, "deviceId must be a non-empty UUID.");
    });
}
