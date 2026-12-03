namespace Diten.InventoryService.Application.Features.Barcode;

/// <summary>
/// SCAN-BUNDLE v1 (draft <c>docs/analysis/contracts/drafts/scan-bundle-v1-proposal.md</c>, owner MOD-0182) — the constants DL-1 and DL-4 serve: module
/// id, the device headers, idempotency-key bounds, paging, the pairing rules and the <c>operationId</c>s stored as <c>RequestOp</c> on the
/// command idempotency records (pack §4.11).
/// </summary>
public static class BarcodeContract
{
    public const string ModuleId = "MOD-0182";

    public const string ContractVersion = "v1";

    public const string DeviceIdHeader = "X-Scan-Device-Id";
    public const string DeviceKeyHeader = "X-Scan-Device-Key";
    public const string AcceptLanguageHeader = "Accept-Language";

    public const int MinIdempotencyKeyLength = 8;
    public const int MaxIdempotencyKeyLength = 100;

    public const int DefaultPageSize = 25;
    public const int MaxPageSize = 200;

    /// <summary>The <c>RecordCodeRules</c> type of a device's number (pack §8.13, §22: MOD-0178's temporary counter, type DVC).</summary>
    public const string DeviceRecordType = "DVC";

    /// <summary>A pairing code lives ten minutes (pack §8.2). A constant, not a setting.</summary>
    public const int PairingCodeLifetimeMinutes = 10;

    /// <summary>What the pairing QR carries: the scheme, its version and the code — no tenant and no company (pack §8.2).</summary>
    public const string PairingQrPrefix = "diten-scan-pair:1:";

    /// <summary>A device key and a pairing code are 32 random bytes, base64url without padding.</summary>
    public const int SecretBytes = 32;
    public const int SecretLength = 43;

    /// <summary>The scan-event list reads at most 31 days (pack §8.14); without a range, the last 24 hours.</summary>
    public const int MaxScanListDays = 31;
    public const int DefaultScanListHours = 24;

    /// <summary>How many of a device's latest override attempts its detail shows.</summary>
    public const int DeviceAttemptCount = 20;

    // SCAN-BUNDLE operationIds of the DL-1 writes (draft §4.1)
    public const string OpRecordScan = "recordScan";
    public const string OpOverrideScan = "overrideScan";
    public const string OpRegisterScanDevice = "registerScanDevice";
    public const string OpPairScanDevice = "pairScanDevice";
    public const string OpUpdateScanDevice = "updateScanDevice";
    public const string OpActivateScanDevice = "activateScanDevice";
    public const string OpDeactivateScanDevice = "deactivateScanDevice";
    public const string OpUpdateBarcodeSettings = "updateBarcodeSettings";
    public const string OpSetSupervisorPin = "setSupervisorPin";

    // SCAN-BUNDLE operationIds of the DL-4 writes (draft §4.4)
    public const string OpCreateLabelTemplate = "createLabelTemplate";
    public const string OpUpdateLabelTemplate = "updateLabelTemplate";
    public const string OpActivateLabelTemplate = "activateLabelTemplate";
    public const string OpDeactivateLabelTemplate = "deactivateLabelTemplate";
    public const string OpCreateLabelPrintJob = "createLabelPrintJob";

    /// <summary>The <c>RecordCodeRules</c> type of a print job's number (pack §8.13, §22: MOD-0178's temporary counter, type LBL).</summary>
    public const string LabelRecordType = "LBL";

    /// <summary>The media type of a print job's file.</summary>
    public const string PdfContentType = "application/pdf";

    // body notices (draft §5.3) — not HTTP errors
    public const string DeviceKeyNotReplayed = "BARCODE_DEVICE_KEY_NOT_REPLAYED";
    public const string PairingCodeNotReplayed = "BARCODE_PAIRING_CODE_NOT_REPLAYED";
    public const string BlindCountOpen = "BLIND_COUNT_OPEN";

    // ScanQuerySummary.kind (draft §3.4)
    public const string QueryLocation = "Location";
    public const string QueryLot = "Lot";
}
