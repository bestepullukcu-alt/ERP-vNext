using Diten.InventoryService.Application.Features.ScanDevices.Commands;
using Diten.InventoryService.Domain.Barcode.Rules;
using FluentValidation;

namespace Diten.InventoryService.Application.Features.ScanDevices.Validators;

/// <summary>
/// Pack §12 — the heartbeat body's shape: appVersion 1..40, batteryPercent 0..100 when given. It validates the BODY, not the command: the
/// handler runs it after the device identity gate (403 before 400 — pack §8.1), so it is not a pipeline validator of the command.
/// </summary>
public sealed class RecordDeviceHeartbeatValidator : AbstractValidator<DeviceHeartbeatInput>
{
    public RecordDeviceHeartbeatValidator()
    {
        RuleFor(x => x.AppVersion).Must(ScanDeviceRules.IsAppVersion)
            .WithMessage($"appVersion is required ({ScanDeviceRules.MinAppVersionLength}-{ScanDeviceRules.MaxAppVersionLength} characters).");
        RuleFor(x => x.BatteryPercent).Must(b => b is null || ScanDeviceRules.IsBatteryPercent(b.Value))
            .WithMessage($"batteryPercent must be 0-{ScanDeviceRules.MaxBatteryPercent}.");
    }

    /// <summary>The first shape error of the body, or null.</summary>
    public static string? Error(DeviceHeartbeatInput body) => new RecordDeviceHeartbeatValidator().Validate(body).Errors.FirstOrDefault()?.ErrorMessage;
}
