namespace Diten.InventoryService.Infrastructure.Authorization;

/// <summary>
/// MOD-0182 permission keys — sub-namespace <c>warehouse.barcode.*</c>, owned by MOD-0182 (pack §14; owner decision Q-1 = A; PKS-001 §4 names
/// the sub-namespace as MOD-0182's inside MOD-0178's <c>warehouse.*</c>). All Tenant scope; no new verb. <see cref="Implemented"/> are the keys
/// the controllers enforce so far — exactly what the manifest declares; the label keys came with DL-4, the trace keys (DL-7) come with their
/// slice. There is no <c>delete</c> key: a device is blocked, a scan event is insert-only (pack §10 G-0182-01).
/// </summary>
public static class BarcodePermissions
{
    /// <summary>The sub-namespace every MOD-0182 key starts with — and no MOD-0178 key does (pack §14, AC-6).</summary>
    public const string Prefix = "warehouse.barcode.";

    /// <summary>Send a scan (every context, the query included), the device heartbeat and the override endpoint (the worker's token; the supervisor's authority is the PIN record).</summary>
    public const string ScansCreate = "warehouse.barcode.scans.create";

    /// <summary>Scan event list, detail and the monitor's cards.</summary>
    public const string ScanEventsRead = "warehouse.barcode.scan-events.read";

    /// <summary>Being a supervisor: setting one's own PIN. It does NOT guard the override endpoint.</summary>
    public const string ScanOverridesApprove = "warehouse.barcode.scan-overrides.approve";

    /// <summary>Device list and health.</summary>
    public const string DevicesRead = "warehouse.barcode.devices.read";

    /// <summary>Register a device (the phone's first start) and pair it with a one-time code.</summary>
    public const string DevicesCreate = "warehouse.barcode.devices.create";

    /// <summary>Edit a device's name, warehouse and note.</summary>
    public const string DevicesUpdate = "warehouse.barcode.devices.update";

    /// <summary>Approve a pending device; re-activate a blocked one.</summary>
    public const string DevicesActivate = "warehouse.barcode.devices.activate";

    /// <summary>Block a device (reason required).</summary>
    public const string DevicesDeactivate = "warehouse.barcode.devices.deactivate";

    /// <summary>Read the company setting.</summary>
    public const string SettingsRead = "warehouse.barcode.settings.read";

    /// <summary>Write the company setting (Tier 3).</summary>
    public const string SettingsConfigure = "warehouse.barcode.settings.configure";

    /// <summary>Label template list and detail (DL-4).</summary>
    public const string LabelTemplatesRead = "warehouse.barcode.label-templates.read";

    /// <summary>Create a label template (DL-4).</summary>
    public const string LabelTemplatesCreate = "warehouse.barcode.label-templates.create";

    /// <summary>Edit a label template, its default flag included (DL-4).</summary>
    public const string LabelTemplatesUpdate = "warehouse.barcode.label-templates.update";

    /// <summary>Re-activate an inactive label template (Tier 2, DL-4).</summary>
    public const string LabelTemplatesActivate = "warehouse.barcode.label-templates.activate";

    /// <summary>Deactivate a label template (Tier 2, DL-4) — templates are never deleted.</summary>
    public const string LabelTemplatesDeactivate = "warehouse.barcode.label-templates.deactivate";

    /// <summary>Print job list, detail and the PDF download (DL-4).</summary>
    public const string LabelPrintsRead = "warehouse.barcode.label-prints.read";

    /// <summary>Print and reprint labels; the preview needs it too (DL-4).</summary>
    public const string LabelPrintsCreate = "warehouse.barcode.label-prints.create";

    /// <summary>The keys DL-1's controllers enforce (pack §14 "Dilim" column) — exactly the manifest's.</summary>
    public static readonly IReadOnlyList<string> Dl1 =
    [
        ScansCreate, ScanEventsRead, ScanOverridesApprove, DevicesRead, DevicesCreate, DevicesUpdate, DevicesActivate, DevicesDeactivate, SettingsRead,
        SettingsConfigure
    ];

    /// <summary>The keys DL-4's controllers add (pack §14): the label templates and the print jobs.</summary>
    public static readonly IReadOnlyList<string> Dl4 =
    [
        LabelTemplatesRead, LabelTemplatesCreate, LabelTemplatesUpdate, LabelTemplatesActivate, LabelTemplatesDeactivate, LabelPrintsRead, LabelPrintsCreate
    ];

    /// <summary>Every key the controllers enforce so far.</summary>
    public static IReadOnlyList<string> Implemented => [.. Dl1, .. Dl4];
}
