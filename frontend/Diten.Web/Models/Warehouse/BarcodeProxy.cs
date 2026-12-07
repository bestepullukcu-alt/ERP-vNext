using System.Security.Claims;
using System.Text.Json.Nodes;
using Diten.Web.Models.Inventory;
using Diten.Web.Models.Quarantine;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Diten.Web.Models.Warehouse;

/// <summary>MOD-0182 permission keys the four DL-2 screens gate on (pack §14) — defined by InventoryService (<c>BarcodePermissions</c>).</summary>
public static class BarcodePermissionKeys
{
    public const string ScanEventsRead = "warehouse.barcode.scan-events.read";
    public const string ScanOverridesApprove = "warehouse.barcode.scan-overrides.approve";
    public const string DevicesRead = "warehouse.barcode.devices.read";
    public const string DevicesCreate = "warehouse.barcode.devices.create";
    public const string DevicesUpdate = "warehouse.barcode.devices.update";
    public const string DevicesActivate = "warehouse.barcode.devices.activate";
    public const string DevicesDeactivate = "warehouse.barcode.devices.deactivate";
    public const string SettingsRead = "warehouse.barcode.settings.read";
    public const string SettingsConfigure = "warehouse.barcode.settings.configure";

    // DL-4 (pack §14): the label templates and the label prints (the preview needs the print key)
    public const string LabelTemplatesRead = "warehouse.barcode.label-templates.read";
    public const string LabelTemplatesCreate = "warehouse.barcode.label-templates.create";
    public const string LabelTemplatesUpdate = "warehouse.barcode.label-templates.update";
    public const string LabelTemplatesActivate = "warehouse.barcode.label-templates.activate";
    public const string LabelTemplatesDeactivate = "warehouse.barcode.label-templates.deactivate";
    public const string LabelPrintsRead = "warehouse.barcode.label-prints.read";
    public const string LabelPrintsCreate = "warehouse.barcode.label-prints.create";
}

/// <summary>
/// What the four MOD-0182 MVC proxies share (pack §11): the door to Gateway 5000 <c>/api/warehouse/barcode…</c> — the cycle-count door, which
/// already carries the cookie bearer, <c>X-Tenant-Id</c>, the selected company, <c>Idempotency-Key</c> / <c>If-Match</c> and the PAGE's
/// <c>Accept-Language</c> on every request — the contract enums the screens offer, the body reads and the contract-shaped refusal. The browser
/// never calls 5067 or the Gateway.
/// </summary>
public static class BarcodeProxy
{
    public const string Base = "/api/warehouse/barcode";

    public static readonly IReadOnlyList<string> Outcomes = ["Accepted", "Warning", "Rejected"];
    public static readonly IReadOnlyList<string> ContextKinds = ["Putaway", "Pick", "Count", "Pack", "Query"];
    public static readonly IReadOnlyList<string> DeviceStatuses = ["Pending", "Active", "Blocked"];
    public static readonly IReadOnlyList<string> DeviceTypes = ["PhoneCamera", "HandheldScanner", "RfidReader"];
    public static readonly IReadOnlyList<string> Platforms = ["Android", "iOS", "Other"];

    // DL-4 (SCAN-BUNDLE §3.14–§3.17): the label enums the two label screens offer
    public static readonly IReadOnlyList<string> LabelTypes = ["Location", "LotCase", "Sscc"];
    public static readonly IReadOnlyList<string> LabelSizes = ["100x150", "100x50", "50x25"];
    public static readonly IReadOnlyList<string> TemplateStatuses = ["Active", "Inactive"];
    public static readonly IReadOnlyList<string> SourceScopes = ["Single", "Below"];
    public static readonly IReadOnlyList<string> ReprintReasons = ["Damaged", "Lost", "PrinterError", "Relabel", "Other"];
    public static readonly IReadOnlyList<string> LabelLanguages = ["en", "tr", "fr", "es", "zh", "ar", "ru"];

    /// <summary>The kinds DL-4 previews and prints (CT F-3): the shelf label. Lot / case and SSCC labels print from DL-5 on.</summary>
    public static readonly IReadOnlyList<string> PrintableLabelTypes = ["Location"];

    /// <summary>Each kind's human-readable fields (pack §8.9) — the service's LabelRules.AllowedFields.</summary>
    public static readonly IReadOnlyDictionary<string, IReadOnlyList<string>> LabelFields = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
    {
        ["Location"] = ["BinCode", "WarehousePath", "Role"],
        ["LotCase"] = ["ProductName", "SkuCode", "Gtin", "Lot", "Expiry"],
        ["Sscc"] = ["Sscc", "ShipperCompany", "PackageNumber", "OutboundNumber", "ShipToCity", "ShipToDistrict", "ShipToPostalCode"]
    };

    /// <summary>Every human-readable field of every kind, in the order above.</summary>
    public static IReadOnlyList<string> AllLabelFields => [.. LabelFields.Values.SelectMany(f => f)];

    /// <summary>The scan-event list reads at most 31 days (pack §8.14, AC-35) — the same limit the service enforces.</summary>
    public const int MaxListDays = 31;

    public static CycleCountGatewayClient? Gateway(HttpClient http, string gatewayUrl, HttpRequest request, ClaimsPrincipal user)
        => CycleCountProxy.Gateway(http, gatewayUrl, request, user);

    public static JsonNode? Node(GatewayReply reply) => CycleCountProxy.Node(reply);

    public static string? Text(JsonNode? node, string name) => CycleCountProxy.Text(node, name);

    public static IActionResult Error(int status, string? code, string message, string? correlationId, object? details = null)
        => CycleCountProxy.Error(status, code, message, correlationId, details);

    /// <summary>A reason / note of 10..500 characters after trimming (pack §12), or null.</summary>
    public static string? Reason(string? raw)
    {
        var text = raw?.Trim();
        return text is { Length: >= 10 and <= 500 } ? text : null;
    }

    /// <summary>The names of the warehouses a row names by id (LOCATION master, read in one batch); an id that cannot be read is simply absent.</summary>
    public static async Task<IReadOnlyDictionary<string, string>> WarehouseNamesAsync(InventoryGatewayClient? inventory, IEnumerable<string?> warehouseIds, CancellationToken ct)
    {
        var ids = warehouseIds.Where(id => WarehouseProxy.TryId(id, out _)).Select(id => id!).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        if (inventory is null || ids.Count == 0) return new Dictionary<string, string>();
        var labels = await MasterLabelResolver.ResolveAsync(inventory, [], [], ids, ct);
        var names = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var id in ids)
            if (labels.Location(id) is { Length: > 0 } label) names[id] = label;
        return names;
    }

    /// <summary>AuthService's user lookup for a picker (label only) — the cycle-count form's source.</summary>
    public static string PeopleSearchPath(string? search) => QuarantinePeople.SearchPath(search);

    public static JsonArray PeopleOptions(string body) => QuarantinePeople.Options(body);
}

/// <summary>
/// SCAN-BUNDLE / INVENTORY error code → resx key (pack §8.15 "kullanıcı metni kodun 7 dildeki karşılığıdır"). The code is never the message
/// and "403" / "Forbidden" never reach the reader (UAS-001 §5). Unknown codes fall back by HTTP status. Every MOD-0182 screen family carries
/// every key.
/// </summary>
public static class BarcodeErrorMessages
{
    public static readonly IReadOnlyList<string> Codes =
    [
        "BARCODE_DEVICE_NOT_FOUND", "BARCODE_SCAN_NOT_FOUND", "BARCODE_CONFLICT", "BARCODE_INVALID_STATE", "BARCODE_DEVICE_ALREADY_REGISTERED",
        "BARCODE_DEVICE_NAME_TAKEN", "BARCODE_REASON_REQUIRED", "BARCODE_COMPANY_CODE_INVALID", "BARCODE_RECORD_CODE_UNAVAILABLE",
        "BARCODE_INVENTORY_UNAVAILABLE", "BARCODE_PIN_LOCKED",
        // DL-4 (SCAN-BUNDLE §5.1)
        "LABEL_TEMPLATE_NOT_FOUND", "LABEL_PRINT_NOT_FOUND", "LABEL_TEMPLATE_NAME_TAKEN", "LABEL_SOURCE_INVALID", "LABEL_REPRINT_REASON_REQUIRED",
        // passed through from INVENTORY / the platform
        "IDEMPOTENCY_KEY_REUSED", "INVALID_REQUEST", "UNKNOWN_LOCATION", "LEGAL_ENTITY_MASTER_UNAVAILABLE", "VALIDATION_ERROR",
        InventoryGatewayClient.CompanyNotSelected
    ];

    public const string NoPermission = "Barcode.Error.NoPermission";
    public const string SessionExpired = "Barcode.Error.SessionExpired";
    public const string ServiceUnavailable = "Barcode.Error.ServiceUnavailable";
    public const string NotFound = "Barcode.Error.NotFound";
    public const string Conflict = "Barcode.Error.Conflict";
    public const string Invalid = "Barcode.Error.Invalid";
    public const string TooLarge = "Barcode.Error.TooLarge";
    public const string Generic = "Barcode.Error.Generic";

    /// <summary>Every key this class can return — the parity test asserts each is in all seven files of every MOD-0182 family.</summary>
    public static IEnumerable<string> AllKeys =>
        Codes.Select(c => "Barcode.Error." + c).Concat([NoPermission, SessionExpired, ServiceUnavailable, NotFound, Conflict, Invalid, TooLarge, Generic]);

    public static string KeyFor(string? code, int status)
    {
        if (code is not null && Codes.Contains(code, StringComparer.Ordinal)) return "Barcode.Error." + code;
        return status switch
        {
            401 => SessionExpired,
            403 => NoPermission,
            404 => NotFound,
            409 or 412 => Conflict,
            400 or 422 => Invalid,
            413 => TooLarge,
            0 or 502 or 503 or 504 => ServiceUnavailable,
            _ => Generic
        };
    }
}

/// <summary>The body of a scan-device write the form script sends to its same-origin proxy (no asp-for binding).</summary>
public sealed class ScanDeviceWriteRequest
{
    public string? IdempotencyKey { get; set; }
    public string? IfMatch { get; set; }
    public string? Name { get; set; }
    public string? DeviceType { get; set; }
    public string? Platform { get; set; }
    public string? InstallationId { get; set; }
    public string? WarehouseId { get; set; }
    public string? Note { get; set; }
    public string? Reason { get; set; }
}

/// <summary>The body of the settings form (pack §4.4): the whole setting, written with <c>If-Match</c>.</summary>
public sealed class BarcodeSettingsWriteRequest
{
    public string? IdempotencyKey { get; set; }
    public string? IfMatch { get; set; }
    public int? SilentDeviceHours { get; set; }
    public int? LowBatteryPercent { get; set; }
    public int? PinMaxAttempts { get; set; }
    public int? PinLockMinutes { get; set; }
    public int? PinValidityDays { get; set; }
    public int? ScanSessionMaxMinutes { get; set; }

    /// <summary>MOD-0182 DL-3 (CCC-37 (a)) — the warehouses where a confirmation needs a scan session; null = not sent (the stored list stays).</summary>
    public List<string?>? ScanRequiredWarehouseIds { get; set; }
}

/// <summary>The body of the supervisor's own PIN form. The PIN is never printed: no log line, no exception text and no model dump carries it.</summary>
public sealed class SupervisorPinWriteRequest
{
    public string? IdempotencyKey { get; set; }
    public string? Pin { get; set; }

    public override string ToString() => $"{nameof(SupervisorPinWriteRequest)} {{ IdempotencyKey = {IdempotencyKey}, Pin = *** }}";
}

/// <summary>The body of a label-template write the form script sends to its same-origin proxy (no asp-for binding).</summary>
public sealed class LabelTemplateWriteRequest
{
    public string? IdempotencyKey { get; set; }
    public string? IfMatch { get; set; }
    public string? Name { get; set; }
    public string? LabelType { get; set; }
    public string? Size { get; set; }
    public List<string>? HumanReadableFields { get; set; }
    public bool? IsDefault { get; set; }
    public string? Note { get; set; }
}

/// <summary>One source of a label print: a location and how far it reaches (Single = the shelf itself, Below = every shelf under it).</summary>
public sealed class LabelSourceWriteRequest
{
    public string? LocationId { get; set; }
    public string? Scope { get; set; }
}

/// <summary>The body of a label preview / print the "Yeni basım" panel sends; a reprint carries the earlier job, a reason code and a note.</summary>
public sealed class LabelPrintWriteRequest
{
    public string? IdempotencyKey { get; set; }
    public string? LabelType { get; set; }
    public string? TemplateId { get; set; }
    public List<LabelSourceWriteRequest>? Sources { get; set; }
    public int? Copies { get; set; }
    public string? Language { get; set; }
    public string? ReprintOfJobId { get; set; }
    public string? ReprintReasonCode { get; set; }
    public string? ReprintNote { get; set; }
}
