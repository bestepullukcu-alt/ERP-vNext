namespace Diten.InventoryService.Domain.Barcode.Rules;

/// <summary>
/// The scan RESULT codes (pack §8.3; SCAN-BUNDLE draft §6.2). They are the body's <c>reasonCode</c>, never an HTTP error: the event is written
/// and the answer is 201 (pack §2.3 rule 3).
/// </summary>
public static class ScanReasonCodes
{
    public const string Unreadable = "UNREADABLE";
    public const string UnknownBarcode = "UNKNOWN_BARCODE";
    public const string WrongProduct = "WRONG_PRODUCT";
    public const string ProductNotVerifiable = "PRODUCT_NOT_VERIFIABLE";
    public const string WrongLocation = "WRONG_LOCATION";
    public const string DifferentLot = "DIFFERENT_LOT";
    public const string LotExpired = "LOT_EXPIRED";
    public const string LotRecalled = "LOT_RECALLED";
    public const string LotDataMismatch = "LOT_DATA_MISMATCH";
    public const string SerialDuplicate = "SERIAL_DUPLICATE";
    public const string DevicePending = "DEVICE_PENDING";
    public const string DeviceBlocked = "DEVICE_BLOCKED";
    public const string DeviceWrongWarehouse = "DEVICE_WRONG_WAREHOUSE";
    public const string ContextClosed = "CONTEXT_CLOSED";

    public static readonly IReadOnlyList<string> All =
    [
        Unreadable, UnknownBarcode, WrongProduct, ProductNotVerifiable, WrongLocation, DifferentLot, LotExpired, LotRecalled, LotDataMismatch,
        SerialDuplicate, DevicePending, DeviceBlocked, DeviceWrongWarehouse, ContextClosed
    ];
}
