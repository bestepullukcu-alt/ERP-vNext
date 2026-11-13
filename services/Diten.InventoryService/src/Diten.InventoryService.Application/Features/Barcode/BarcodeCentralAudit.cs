using Diten.BuildingBlocks.CentralAudit;
using Diten.InventoryService.Application.Common;

namespace Diten.InventoryService.Application.Features.Barcode;

/// <summary>
/// BL-501 — what every MOD-0182 write command tells Platform's central audit log (pack §8.12, §21; the <c>WaveCentralAudit</c> pattern).
/// Category is the service's <see cref="InventoryCentralAudit.Category"/>; the source module is the manifest's module code. The record carries
/// no name and no body — and never a PIN, a device key, a pairing code or a hash of one.
/// </summary>
public static class BarcodeCentralAudit
{
    /// <summary>= <c>BarcodeRfidManifestProvider.ModuleCode</c> (pack §14).</summary>
    public const string Module = "BARCODE-RFID";

    public static CentralAuditMetadata For(string operation, string entityType) => new(InventoryCentralAudit.Category, operation, entityType, Module);
}
