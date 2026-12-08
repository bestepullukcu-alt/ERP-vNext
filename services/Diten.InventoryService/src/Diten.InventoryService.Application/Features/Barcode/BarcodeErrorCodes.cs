namespace Diten.InventoryService.Application.Features.Barcode;

/// <summary>
/// SCAN-BUNDLE's own HTTP error codes (draft §5.1; pack §8.15) — the DL-1 and DL-4 ones. The codes it reuses (<c>INVALID_REQUEST</c>,
/// <c>IDEMPOTENCY_KEY_REUSED</c>, <c>UNKNOWN_LOCATION</c>, <c>LEGAL_ENTITY_MASTER_UNAVAILABLE</c>) stay <c>InventoryErrorCodes</c>'. A scan
/// RESULT code is not here — it is <c>ScanReasonCodes</c> (the body of a 201).
/// </summary>
public static class BarcodeErrorCodes
{
    /// <summary>403 — no device header, no such device in the company, no key on the device, or the key's hash does not match. Nothing is written.</summary>
    public const string DeviceKeyInvalid = "BARCODE_DEVICE_KEY_INVALID";

    /// <summary>404 — no such device, or another tenant's / company's.</summary>
    public const string DeviceNotFound = "BARCODE_DEVICE_NOT_FOUND";

    /// <summary>404 — no such scan event, another tenant's / company's, or (override) another user's.</summary>
    public const string ScanNotFound = "BARCODE_SCAN_NOT_FOUND";

    /// <summary>404 — the scan's work (task, count, outbound) does not exist for the company or is not of the scan's warehouse.</summary>
    public const string ContextNotFound = "BARCODE_CONTEXT_NOT_FOUND";

    /// <summary>404 — an unknown or used pairing code, or another tenant's / company's.</summary>
    public const string PairingNotFound = "BARCODE_PAIRING_NOT_FOUND";

    /// <summary>409 — stale If-Match.</summary>
    public const string Conflict = "BARCODE_CONFLICT";

    /// <summary>409 — the device state machine does not allow the transition.</summary>
    public const string InvalidState = "BARCODE_INVALID_STATE";

    /// <summary>409 — the installation id is already registered in the company.</summary>
    public const string DeviceAlreadyRegistered = "BARCODE_DEVICE_ALREADY_REGISTERED";

    /// <summary>409 — another device of the company that is not blocked holds the name.</summary>
    public const string DeviceNameTaken = "BARCODE_DEVICE_NAME_TAKEN";

    /// <summary>409 — the scan event was already overridden.</summary>
    public const string AlreadyOverridden = "BARCODE_ALREADY_OVERRIDDEN";

    /// <summary>400 — the block / re-activation reason is missing or not 10..500 characters.</summary>
    public const string ReasonRequired = "BARCODE_REASON_REQUIRED";

    /// <summary>422 — the scan's result cannot be overridden (even with a valid PIN).</summary>
    public const string OverrideNotAllowed = "BARCODE_OVERRIDE_NOT_ALLOWED";

    /// <summary>422 — the supervisor is the user who scanned.</summary>
    public const string OverrideSelf = "BARCODE_OVERRIDE_SELF";

    /// <summary>422 — the supervisor has no PIN, or it expired.</summary>
    public const string PinNotSet = "BARCODE_PIN_NOT_SET";

    /// <summary>422 — wrong PIN. The body carries no attempt count and no remaining tries.</summary>
    public const string PinInvalid = "BARCODE_PIN_INVALID";

    /// <summary>423 — the supervisor's PIN is locked; <c>details.lockedUntil</c> (UTC). No remaining tries.</summary>
    public const string PinLocked = "BARCODE_PIN_LOCKED";

    /// <summary>
    /// 422 — the session holds another user's event (DL-1); DL-3: the session gate refuses the session (no valid uuid after <c>scan-session:</c>,
    /// an unprefixed scanRef in a scan-required warehouse — CCC-79 —, no own event, a step not taken, another bin, too old).
    /// </summary>
    public const string SessionInvalid = "BARCODE_SESSION_INVALID";

    // ── DL-3 (pack §8.7, §8.15; borrowed by WMS-BUNDLE 1.4.0 / WMS-COUNT-BUNDLE 1.4.0 — CCC-35 (a), never copied there) ──

    /// <summary>422 — a confirmation in a scan-required warehouse came without a scanRef (absent or empty).</summary>
    public const string SessionRequired = "BARCODE_SESSION_REQUIRED";

    /// <summary>422 — the session is already bound to a confirmation (one session, one confirmation).</summary>
    public const string SessionConsumed = "BARCODE_SESSION_CONSUMED";

    /// <summary>422 — the pairing code expired.</summary>
    public const string PairingExpired = "BARCODE_PAIRING_EXPIRED";

    /// <summary>422 — the installation id does not match the code's device, or the device is blocked.</summary>
    public const string PairingInvalid = "BARCODE_PAIRING_INVALID";

    /// <summary>422 — the company's MDM code is not 2..5 capital letters (the number's prefix).</summary>
    public const string CompanyCodeInvalid = "BARCODE_COMPANY_CODE_INVALID";

    /// <summary>503 — the number could not be issued; no device was created.</summary>
    public const string RecordCodeUnavailable = "BARCODE_RECORD_CODE_UNAVAILABLE";

    // ── DL-4 (pack §8.15; draft §5.1) ──

    /// <summary>404 — no such label template, or another tenant's / company's (draft §9: an added name, like the four DL-1 404s).</summary>
    public const string LabelTemplateNotFound = "LABEL_TEMPLATE_NOT_FOUND";

    /// <summary>404 — no such label print job (or its file), or another tenant's / company's (an added name).</summary>
    public const string LabelPrintNotFound = "LABEL_PRINT_NOT_FOUND";

    /// <summary>409 — another template of the company holds the name (case-insensitive).</summary>
    public const string LabelTemplateNameTaken = "LABEL_TEMPLATE_NAME_TAKEN";

    /// <summary>
    /// 422 — the template or a source cannot be printed: the template is missing, inactive or of another kind; the kind is not printed in DL-4;
    /// a location is unknown, not a labelable shelf, has none below it or its code is not Code 128 text; more than 500 labels; the reprinted job
    /// is missing or of another kind. <c>details.reason</c> names which.
    /// </summary>
    public const string LabelSourceInvalid = "LABEL_SOURCE_INVALID";

    /// <summary>422 — a reprint without its reason code.</summary>
    public const string LabelReprintReasonRequired = "LABEL_REPRINT_REASON_REQUIRED";

    /// <summary>503 — Mongo / LOCATION / PRODUCT-MASTER / MOD-0178 / MOD-0181 could not be read, or the attempt trail not written. Nothing is written.</summary>
    public const string InventoryUnavailable = "BARCODE_INVENTORY_UNAVAILABLE";
}
