using Diten.InventoryService.Application.Features.Barcode.Ports;
using ZXing;
using ZXing.QrCode;
using ZXing.QrCode.Internal;

namespace Diten.InventoryService.Api.Barcode;

/// <summary>
/// The device pairing QR (pack §8.2; owner decision Q-6 = ZXing.Net, Apache-2.0): ZXing.Net encodes the content into a QR module matrix and
/// <see cref="BarcodePng"/> writes the matrix as an 8-bit greyscale PNG — no drawing library and no second package. The content carries the
/// one-time pairing code: it is not logged, cached or kept; the bytes exist only in the answer that carries them.
/// </summary>
public sealed class PairingQrRenderer : IPairingQrRenderer
{
    private const int Size = 320;
    private const int QuietZoneModules = 4;

    public byte[] Png(string content)
    {
        var hints = new Dictionary<EncodeHintType, object>
        {
            [EncodeHintType.ERROR_CORRECTION] = ErrorCorrectionLevel.M,
            [EncodeHintType.MARGIN] = QuietZoneModules,
            [EncodeHintType.CHARACTER_SET] = "UTF-8"
        };
        return BarcodePng.FromMatrix(new QRCodeWriter().encode(content, BarcodeFormat.QR_CODE, Size, Size, hints));
    }
}
