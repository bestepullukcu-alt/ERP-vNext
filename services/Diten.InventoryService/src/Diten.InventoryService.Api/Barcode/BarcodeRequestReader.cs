using System.Text.Json;
using Diten.InventoryService.Application.Features.Barcode.Services;
using Diten.InventoryService.Application.Features.BarcodeScans;
using Diten.InventoryService.Application.Features.BarcodeSettings;
using Diten.InventoryService.Application.Features.LabelPrints;
using Diten.InventoryService.Application.Features.LabelTemplates;
using Diten.InventoryService.Application.Features.ScanDevices;
using Diten.InventoryService.Application.Features.ScanDevices.Commands;

namespace Diten.InventoryService.Api.Barcode;

/// <summary>
/// Reads the SCAN-BUNDLE request bodies from raw JSON (the MOD-0181 / MOD-0180 request-reader rules, own copy so the modules stay apart): the
/// body is a JSON object; only the members of its schema are accepted (a server member such as <c>number</c>, <c>status</c>, <c>keySet</c>
/// is an unknown member → 400); a scope member (<c>tenantId</c> / <c>legalEntityId</c>) is refused wherever it appears, nested objects
/// included (pack §4, AC-5); strings are strings; ids are canonical UUIDs; a JSON null is the member's absence (draft §1 rule 4). A violation
/// is a contract 400 <c>INVALID_REQUEST</c>. No value read here is logged — the PIN, the pairing code and the raw value pass through untouched.
/// </summary>
public static class BarcodeRequestReader
{
    private static readonly string[] ScopeProperties = ["tenantId", "legalEntityId", "tenant_id", "legal_entity_id"];

    public sealed record ReadResult<T>(T? Value, string? Error) where T : class
    {
        public static ReadResult<T> Fail(string error) => new(null, error);
    }

    public sealed class FormatException(string message) : Exception(message);

    public sealed class Body(JsonElement root)
    {
        public string? String(string name) => Str(root, name);

        public Guid? OptionalUuid(string name) => Id(root, name);

        public int? OptionalInt(string name)
        {
            if (!root.TryGetProperty(name, out var value) || value.ValueKind == JsonValueKind.Null) return null;
            return value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var number) ? number : throw new FormatException($"{name} must be a whole number.");
        }

        public int Int(string name) => OptionalInt(name) ?? throw new FormatException($"{name} is required and must be a whole number.");

        /// <summary>A nested object with exactly the allowed members, or null when the member is absent.</summary>
        public Body? Object(string name, IReadOnlySet<string> allowed)
        {
            if (!root.TryGetProperty(name, out var value) || value.ValueKind == JsonValueKind.Null) return null;
            if (value.ValueKind != JsonValueKind.Object) throw new FormatException($"{name} must be an object.");
            CheckMembers(value, allowed, name + ".");
            return new Body(value);
        }

        /// <summary>The registration form (draft §4.1 <c>registerScanDevice</c>).</summary>
        public ScanDeviceRegistrationInput Registration() => new(String("name"), String("deviceType"), String("platform"), String("installationId"),
            OptionalUuid("warehouseId"), String("note"), String("keyDelivery"));

        /// <summary>The editable members (draft §4.1 <c>updateScanDevice</c>).</summary>
        public ScanDeviceUpdateInput Update() => new(String("name"), OptionalUuid("warehouseId"), String("note"));

        /// <summary>The heartbeat (draft §4.1 <c>recordDeviceHeartbeat</c>).</summary>
        public DeviceHeartbeatInput Heartbeat() => new(String("appVersion"), OptionalInt("batteryPercent"));

        /// <summary>The scan (draft §4.1 <c>recordScan</c>).</summary>
        public RecordScanInput Scan()
        {
            var context = Object("context", ContextMembers) ?? throw new FormatException("context is required.");
            var manual = Object("manual", ManualMembers);
            return new RecordScanInput(OptionalUuid("sessionId"), OptionalUuid("warehouseId"), String("source"), String("rawValue"), context.String("kind"),
                context.OptionalUuid("refId"), context.String("lineRef"), context.String("step"), manual is not null, manual?.String("reasonCode"),
                manual?.String("note"), String("capturedAt"));
        }

        /// <summary>The override (draft §4.1 <c>overrideScan</c>).</summary>
        public OverrideScanInput Override() => new(OptionalUuid("supervisorUserId"), String("pin"), String("note"));

        /// <summary>The whole company setting (draft §4.1 <c>updateBarcodeSettings</c>): every member named.</summary>
        public BarcodeSettingsInput Settings() => new(Int("silentDeviceHours"), Int("lowBatteryPercent"), Int("pinMaxAttempts"), Int("pinLockMinutes"),
            Int("pinValidityDays"), Int("scanSessionMaxMinutes"), OptionalUuids("scanRequiredWarehouseIds"));

        /// <summary>An array of canonical UUIDs, or null when the member is absent (DL-3 <c>scanRequiredWarehouseIds</c>).</summary>
        public IReadOnlyList<Guid>? OptionalUuids(string name)
            => Strings(name)?.Select(raw => BarcodeSupport.TryParseId(raw, out var id) ? id : throw new FormatException($"{name} must hold canonical UUIDs."))
                .ToList();

        public bool? OptionalBool(string name)
        {
            if (!root.TryGetProperty(name, out var value) || value.ValueKind == JsonValueKind.Null) return null;
            return value.ValueKind switch
            {
                JsonValueKind.True => true,
                JsonValueKind.False => false,
                _ => throw new FormatException($"{name} must be true or false.")
            };
        }

        /// <summary>An array of strings, or null when the member is absent.</summary>
        public IReadOnlyList<string>? Strings(string name)
        {
            if (!root.TryGetProperty(name, out var value) || value.ValueKind == JsonValueKind.Null) return null;
            if (value.ValueKind != JsonValueKind.Array) throw new FormatException($"{name} must be an array of strings.");
            return value.EnumerateArray()
                .Select(item => item.ValueKind == JsonValueKind.String ? item.GetString()! : throw new FormatException($"{name} must be an array of strings."))
                .ToList();
        }

        /// <summary>The print sources (draft §4.4): an array of objects with exactly <c>locationId</c> and <c>scope</c>.</summary>
        public IReadOnlyList<LabelSourceInput>? Sources()
        {
            if (!root.TryGetProperty("sources", out var value) || value.ValueKind == JsonValueKind.Null) return null;
            if (value.ValueKind != JsonValueKind.Array) throw new FormatException("sources must be an array.");
            return value.EnumerateArray().Select((item, i) =>
            {
                if (item.ValueKind != JsonValueKind.Object) throw new FormatException("every source must be an object.");
                CheckMembers(item, SourceMembers, $"sources[{i}].");
                return new LabelSourceInput(Id(item, "locationId"), Str(item, "scope"));
            }).ToList();
        }

        /// <summary>The template form (draft §4.4 <c>createLabelTemplate</c>).</summary>
        public LabelTemplateInput LabelTemplate() => new(String("name"), String("labelType"), String("size"), Strings("humanReadableFields"),
            OptionalBool("isDefault"), String("note"));

        /// <summary>The template's editable members (draft §4.4 <c>updateLabelTemplate</c>).</summary>
        public LabelTemplateUpdateInput LabelTemplateUpdate() => new(String("name"), String("size"), Strings("humanReadableFields"), OptionalBool("isDefault"),
            String("note"));

        /// <summary>The preview form (draft §4.4 <c>previewLabel</c>).</summary>
        public LabelPreviewInput LabelPreview() => new(String("labelType"), OptionalUuid("templateId"), Sources(), OptionalInt("copies"), String("language"));

        /// <summary>The print form (draft §4.4 <c>createLabelPrintJob</c>).</summary>
        public LabelPrintInput LabelPrint() => new(String("labelType"), OptionalUuid("templateId"), Sources(), OptionalInt("copies"), String("language"),
            OptionalBool("isReprint"), OptionalUuid("reprintOfJobId"), String("reprintReasonCode"), String("reprintNote"));
    }

    public static async Task<ReadResult<T>> ReadAsync<T>(Stream stream, IReadOnlySet<string> allowed, Func<Body, T> map, CancellationToken ct) where T : class
    {
        JsonDocument document;
        try
        {
            document = await JsonDocument.ParseAsync(stream, cancellationToken: ct);
        }
        catch (JsonException)
        {
            return ReadResult<T>.Fail("The body is not valid JSON.");
        }

        using (document)
        {
            if (document.RootElement.ValueKind != JsonValueKind.Object) return ReadResult<T>.Fail("The body must be a JSON object.");
            try
            {
                CheckMembers(document.RootElement, allowed, string.Empty);
                return new ReadResult<T>(map(new Body(document.RootElement.Clone())), null);
            }
            catch (FormatException ex)
            {
                return ReadResult<T>.Fail(ex.Message);
            }
        }
    }

    private static void CheckMembers(JsonElement element, IReadOnlySet<string> allowed, string path)
    {
        foreach (var property in element.EnumerateObject())
        {
            if (ScopeProperties.Contains(property.Name, StringComparer.OrdinalIgnoreCase))
                throw new FormatException($"{path}{property.Name} is never accepted from a body; the scope comes from the token and the company selector.");
            if (!allowed.Contains(property.Name)) throw new FormatException($"Unknown member '{path}{property.Name}'.");
        }
    }

    private static string? Str(JsonElement element, string name)
    {
        if (!element.TryGetProperty(name, out var value) || value.ValueKind == JsonValueKind.Null) return null;
        return value.ValueKind == JsonValueKind.String ? value.GetString() : throw new FormatException($"{name} must be a string.");
    }

    private static Guid? Id(JsonElement element, string name)
    {
        var raw = Str(element, name);
        if (raw is null) return null;
        return BarcodeSupport.TryParseId(raw, out var id) ? id : throw new FormatException($"{name} must be a canonical UUID.");
    }

    // ── members (draft §4.1) ──
    public static readonly HashSet<string> RegisterMembers = new(StringComparer.Ordinal)
        { "idempotencyKey", "name", "deviceType", "platform", "installationId", "warehouseId", "note", "keyDelivery" };

    public static readonly HashSet<string> UpdateMembers = new(StringComparer.Ordinal) { "idempotencyKey", "name", "warehouseId", "note" };

    public static readonly HashSet<string> ReasonMembers = new(StringComparer.Ordinal) { "idempotencyKey", "reason" };

    public static readonly HashSet<string> PairMembers = new(StringComparer.Ordinal) { "idempotencyKey", "pairingCode", "installationId" };

    public static readonly HashSet<string> HeartbeatMembers = new(StringComparer.Ordinal) { "appVersion", "batteryPercent" };

    public static readonly HashSet<string> ScanMembers = new(StringComparer.Ordinal)
        { "idempotencyKey", "sessionId", "warehouseId", "source", "rawValue", "context", "manual", "capturedAt" };

    public static readonly HashSet<string> ContextMembers = new(StringComparer.Ordinal) { "kind", "refId", "lineRef", "step" };

    public static readonly HashSet<string> ManualMembers = new(StringComparer.Ordinal) { "reasonCode", "note" };

    public static readonly HashSet<string> OverrideMembers = new(StringComparer.Ordinal) { "idempotencyKey", "supervisorUserId", "pin", "note" };

    public static readonly HashSet<string> SettingsMembers = new(StringComparer.Ordinal)
        { "idempotencyKey", "silentDeviceHours", "lowBatteryPercent", "pinMaxAttempts", "pinLockMinutes", "pinValidityDays", "scanSessionMaxMinutes",
            "scanRequiredWarehouseIds" };

    public static readonly HashSet<string> PinMembers = new(StringComparer.Ordinal) { "idempotencyKey", "pin" };

    // ── members (draft §4.4, DL-4) ──
    public static readonly HashSet<string> LabelTemplateMembers = new(StringComparer.Ordinal)
        { "idempotencyKey", "name", "labelType", "size", "humanReadableFields", "isDefault", "note" };

    public static readonly HashSet<string> LabelTemplateUpdateMembers = new(StringComparer.Ordinal)
        { "idempotencyKey", "name", "size", "humanReadableFields", "isDefault", "note" };

    public static readonly HashSet<string> KeyOnlyMembers = new(StringComparer.Ordinal) { "idempotencyKey" };

    public static readonly HashSet<string> SourceMembers = new(StringComparer.Ordinal) { "locationId", "scope" };

    public static readonly HashSet<string> LabelPreviewMembers = new(StringComparer.Ordinal) { "labelType", "templateId", "sources", "copies", "language" };

    public static readonly HashSet<string> LabelPrintMembers = new(StringComparer.Ordinal)
        { "idempotencyKey", "labelType", "templateId", "sources", "copies", "language", "isReprint", "reprintOfJobId", "reprintReasonCode", "reprintNote" };
}
