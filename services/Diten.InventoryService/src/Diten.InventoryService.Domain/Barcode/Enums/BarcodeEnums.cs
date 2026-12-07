namespace Diten.InventoryService.Domain.Barcode.Enums;

/// <summary>MOD-0182 device type (pack §4.1). Registration data only — the server does not change behaviour by type.</summary>
public enum ScanDeviceType
{
    PhoneCamera,
    HandheldScanner,
    RfidReader
}

/// <summary>MOD-0182 device platform (pack §4.1). Registration data only.</summary>
public enum ScanDevicePlatform
{
    Android,
    iOS,
    Other
}

/// <summary>The device state machine (pack §8.2): Pending → Active → Blocked → Active. A device is never deleted.</summary>
public enum ScanDeviceStatus
{
    Pending,
    Active,
    Blocked
}

/// <summary>How the device key reaches the phone at registration (pack §8.2): in the answer (the phone itself calls) or by QR pairing (Web).</summary>
public enum DeviceKeyDelivery
{
    Direct,
    Pairing
}

/// <summary>Where a scan came from (pack §4.2). <see cref="Manual"/> needs a reason (S-10).</summary>
public enum ScanSource
{
    Scanner,
    Camera,
    Rfid,
    Manual
}

/// <summary>What the parser made of the raw value (pack §4.2): a GS1 element string or a plain code.</summary>
public enum ScanParsedKind
{
    Gs1,
    Plain
}

/// <summary>The work a scan belongs to (pack §4.2, §8.4).</summary>
public enum ScanContextKind
{
    Putaway,
    Pick,
    Count,
    Pack,
    Query
}

/// <summary>The step of the work the scan answers (pack §4.2, §8.4).</summary>
public enum ScanStep
{
    Location,
    Product,
    Lot,
    Serial,
    Package
}

/// <summary>The verdict of a scan (pack §4.2). It is the RESULT of the scan, never an HTTP error (pack §2.3 rule 3).</summary>
public enum ScanOutcome
{
    Accepted,
    Warning,
    Rejected
}

/// <summary>Why a value was typed instead of scanned (pack §8.5, S-10). <see cref="Other"/> needs a note.</summary>
public enum ManualReasonCode
{
    ScannerFault,
    DamagedBarcode,
    NoLabel,
    NoCameraPermission,
    Other
}

/// <summary>A failed override attempt's local trail (pack §4.3, §8.5): a wrong PIN, the wrong PIN that set the lock, or a try while locked.</summary>
public enum OverrideAttemptResult
{
    PinInvalid,
    LockSet,
    Locked
}

/// <summary>The status bucket of a "what is this?" answer (pack §8.4 Query).</summary>
public enum ScanStockBucket
{
    Available,
    Quarantine,
    Blocked
}

/// <summary>
/// The label kinds (pack §4.6, §8.9): a shelf label (<see cref="Location"/>, DL-4), a lot / case label (<see cref="LotCase"/>, DL-5) and an SSCC
/// label (<see cref="Sscc"/>, DL-5). A template can be made for every kind; DL-4 previews and prints <see cref="Location"/> only.
/// </summary>
public enum LabelType
{
    Location,
    LotCase,
    Sscc
}

/// <summary>A label template is deactivated, never deleted (pack §4.6).</summary>
public enum LabelTemplateStatus
{
    Active,
    Inactive
}

/// <summary>Why a label is printed again (pack §8.9, S-10). <see cref="Other"/> needs a note.</summary>
public enum LabelReprintReason
{
    Damaged,
    Lost,
    PrinterError,
    Relabel,
    Other
}

/// <summary>
/// How a print source names its shelves (pack §8.9 "tek tek ya da bölge altındaki hepsi"): <see cref="Single"/> — the node itself is the
/// shelf; <see cref="Below"/> — every labelable shelf under the node (a warehouse, a storage location or a zone).
/// </summary>
public enum LabelSourceScope
{
    Single,
    Below
}

/// <summary>DL-3 (pack §4.5): the confirmation a scan session is bound to. Packing is not one (the MOD-0178 package endpoints take no scanRef).</summary>
public enum ScanSessionTargetKind
{
    PutawayConfirmation,
    PickConfirmation,
    CountEntry,
    CountFoundLine
}
