namespace Diten.InventoryService.Persistence.Barcode;

/// <summary>
/// MOD-0182 collections in the InventoryService database (pack §3, §4.10; prefix <c>wms_barcode_</c>). A class of its own — never MOD-0178's
/// <c>WarehouseCollections</c> (the MOD-0181 <c>CycleCountCollections</c> / MOD-0180 <c>WaveCollections</c> pattern). None is stock: no
/// document carries an OnHand / Available / Reserved total (pack §2.3 rule 1) — the stock is the MOD-0173 ledger's. DL-1, DL-3 and DL-4
/// collections; the SSCC (DL-5), RFID (DL-6) and trace (DL-7) collections come with their slices.
/// </summary>
public static class BarcodeCollections
{
    /// <summary>Device registrations (mutable, Version CAS; never deleted — a device is blocked).</summary>
    public const string Devices = "wms_barcode_devices";

    /// <summary>Scan events (insert-only; the request key of a scan lives on its event).</summary>
    public const string ScanEvents = "wms_barcode_scan_events";

    /// <summary>Supervisor overrides (insert-only; at most one per scan event).</summary>
    public const string ScanOverrides = "wms_barcode_scan_overrides";

    /// <summary>Supervisor PINs (hash only; one per user and company).</summary>
    public const string SupervisorPins = "wms_barcode_supervisor_pins";

    /// <summary>One setting per company.</summary>
    public const string Settings = "wms_barcode_settings";

    /// <summary>The idempotency records of every write command except the scan and the heartbeat (insert-only; no secret).</summary>
    public const string CommandRequests = "wms_barcode_command_requests";

    /// <summary>The local trail of failed override attempts (insert-only; no PIN).</summary>
    public const string OverrideAttempts = "wms_barcode_override_attempts";

    /// <summary>DL-4: label templates (mutable, Version CAS; never deleted — a template is deactivated).</summary>
    public const string LabelTemplates = "wms_barcode_label_templates";

    /// <summary>DL-4: label print jobs (insert-only; a reprint is a new job).</summary>
    public const string LabelPrints = "wms_barcode_label_prints";

    /// <summary>DL-4: the PDF of each print job (insert-only; what was hashed is what is downloaded).</summary>
    public const string LabelFiles = "wms_barcode_label_files";

    /// <summary>DL-3: one session, one MOD-0178 / MOD-0181 confirmation (insert-only, unique session; written in the confirmation's transaction).</summary>
    public const string SessionBindings = "wms_barcode_session_bindings";

    public static readonly IReadOnlyList<string> All =
        [Devices, ScanEvents, ScanOverrides, SupervisorPins, Settings, CommandRequests, OverrideAttempts, LabelTemplates, LabelPrints, LabelFiles, SessionBindings];
}
