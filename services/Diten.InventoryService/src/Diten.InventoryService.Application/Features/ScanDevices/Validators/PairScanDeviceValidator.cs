using Diten.InventoryService.Application.Features.Barcode;
using Diten.InventoryService.Application.Features.Barcode.Services;
using Diten.InventoryService.Application.Features.ScanDevices.Commands;
using Diten.InventoryService.Domain.Barcode.Rules;
using FluentValidation;

namespace Diten.InventoryService.Application.Features.ScanDevices.Validators;

/// <summary>Pack §12 — the pairing body's shape: a 43-character base64url code and an installation id of the registration's shape.</summary>
public sealed class PairScanDeviceValidator : AbstractValidator<PairScanDeviceCommand>
{
    public PairScanDeviceValidator() => RuleFor(x => x).Custom((command, context) =>
    {
        if (!BarcodeSecrets.IsShaped(command.PairingCode))
            ScanDeviceShape.Fail(context, $"pairingCode must be {BarcodeContract.SecretLength} base64url characters.");
        if (!ScanDeviceRules.IsInstallationId(command.InstallationId)) ScanDeviceShape.Fail(context, ScanDeviceShape.InstallationIdMessage);
    });
}
