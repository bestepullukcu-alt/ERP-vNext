using Diten.InventoryService.Application.Common;
using Diten.InventoryService.Application.Features.ScanDevices.Commands;
using Diten.InventoryService.Domain.Barcode.Enums;
using Diten.InventoryService.Domain.Barcode.Rules;
using FluentValidation;

namespace Diten.InventoryService.Application.Features.ScanDevices.Validators;

/// <summary>Shape failures of the device forms are 400 <c>INVALID_REQUEST</c> with nothing written.</summary>
internal static class ScanDeviceShape
{
    public const string InstallationIdMessage = "installationId must be 8-100 characters of letters, digits, dot, underscore, colon or hyphen.";

    public static void Fail<T>(ValidationContext<T> context, string message)
        => context.AddFailure(new FluentValidation.Results.ValidationFailure("request", message) { ErrorCode = InventoryErrorCodes.InvalidRequest });

    /// <summary>An exact enum name (no number, no other casing).</summary>
    public static bool IsName<TEnum>(string? value) where TEnum : struct, Enum
        => Enum.TryParse<TEnum>(value, false, out var parsed) && Enum.IsDefined(parsed) && value == parsed.ToString();

    public static void NameAndNote<T>(string? name, Guid? warehouseId, string? note, ValidationContext<T> context)
    {
        if (ScanDeviceRules.Name(name) is null) Fail(context, $"name must be {ScanDeviceRules.MinNameLength}-{ScanDeviceRules.MaxNameLength} characters.");
        if (warehouseId == Guid.Empty) Fail(context, "warehouseId must be a non-empty UUID.");
        if (!ScanDeviceRules.Note(note, out _)) Fail(context, $"note must be at most {ScanDeviceRules.MaxNoteLength} characters.");
    }
}

/// <summary>Pack §12 — the registration form's shape: name 2..80, the type / platform / key-delivery enums, the installation id's shape, the note.</summary>
public sealed class RegisterScanDeviceValidator : AbstractValidator<RegisterScanDeviceCommand>
{
    public RegisterScanDeviceValidator() => RuleFor(x => x.Device).Custom((device, context) =>
    {
        ScanDeviceShape.NameAndNote(device.Name, device.WarehouseId, device.Note, context);
        if (!ScanDeviceShape.IsName<ScanDeviceType>(device.DeviceType))
            ScanDeviceShape.Fail(context, "deviceType must be one of " + string.Join(", ", Enum.GetNames<ScanDeviceType>()) + ".");
        if (!ScanDeviceShape.IsName<ScanDevicePlatform>(device.Platform))
            ScanDeviceShape.Fail(context, "platform must be one of " + string.Join(", ", Enum.GetNames<ScanDevicePlatform>()) + ".");
        if (!ScanDeviceRules.IsInstallationId(device.InstallationId)) ScanDeviceShape.Fail(context, ScanDeviceShape.InstallationIdMessage);
        if (device.KeyDelivery is not null && !ScanDeviceShape.IsName<DeviceKeyDelivery>(device.KeyDelivery))
            ScanDeviceShape.Fail(context, "keyDelivery must be one of " + string.Join(", ", Enum.GetNames<DeviceKeyDelivery>()) + ".");
    });
}
