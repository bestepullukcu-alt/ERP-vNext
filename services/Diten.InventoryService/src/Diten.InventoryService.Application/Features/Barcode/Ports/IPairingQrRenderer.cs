namespace Diten.InventoryService.Application.Features.Barcode.Ports;

/// <summary>
/// Draws the device pairing QR (pack §8.2; SCAN-BUNDLE draft §3.2 <c>pairing.qrPng</c>): a QR code of the given content as PNG bytes. The
/// drawing library lives behind this port (the service's PDF-renderer pattern); the content carries the one-time code, so an implementation
/// must not log or keep it.
/// </summary>
public interface IPairingQrRenderer
{
    byte[] Png(string content);
}
