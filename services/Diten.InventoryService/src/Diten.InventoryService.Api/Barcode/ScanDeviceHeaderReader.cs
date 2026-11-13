using Diten.InventoryService.Application.Features.Barcode;
using Diten.InventoryService.Application.Features.Barcode.Services;

namespace Diten.InventoryService.Api.Barcode;

/// <summary>
/// Reads the device headers of a request (pack §8.1): <c>X-Scan-Device-Id</c> and <c>X-Scan-Device-Key</c>, exactly as they arrived. It
/// judges nothing — the device identity gate is the handler's (403 <c>BARCODE_DEVICE_KEY_INVALID</c>) — and it never logs the key.
/// </summary>
public static class ScanDeviceHeaderReader
{
    public static DeviceCredentials Read(HttpRequest request)
    {
        var id = request.Headers[BarcodeContract.DeviceIdHeader].ToString();
        var key = request.Headers[BarcodeContract.DeviceKeyHeader].ToString();
        return new DeviceCredentials(id.Length == 0 ? null : id, key.Length == 0 ? null : key);
    }
}
