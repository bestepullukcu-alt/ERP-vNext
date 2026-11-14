using System.Text.Json;
using Diten.InventoryService.Application.Features.ThirdPartyChannels;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Services;
using Diten.InventoryService.Application.Features.ThirdPartyMappings;
using Diten.InventoryService.Application.Features.ThirdPartyPartners;

namespace Diten.InventoryService.Api.ThirdPartyLogistics;

/// <summary>
/// Reads the 3PL-BUNDLE request bodies from raw JSON (the MOD-0181 / MOD-0180 / MOD-0182 request-reader rules, own copy so the modules stay
/// apart): the body is a JSON object; ONLY the members of its schema are accepted — a server member (<c>status</c>, <c>partnerCode</c>,
/// <c>inboundKeyId</c>, <c>version</c>) and ANY secret or reference member (<c>secretRefs</c>, <c>ref</c>, a secret value) is an unknown
/// member → 400 (pack §8.5, AC-9: the client can neither send a secret nor choose a reference); a scope member (<c>tenantId</c> /
/// <c>legalEntityId</c>) is refused wherever it appears, nested objects included (pack §4, AC-6); strings are strings; ids are canonical
/// UUIDs; a JSON null is the member's absence (draft §1 rule 4). A violation is a contract 400 <c>VALIDATION_FAILED</c>.
/// </summary>
public static class ThirdPartyRequestReader
{
    private static readonly string[] ScopeProperties = ["tenantId", "legalEntityId", "tenant_id", "legal_entity_id"];

    public sealed record ReadResult<T>(T? Value, string? Error) where T : class
    {
        public static ReadResult<T> Fail(string error) => new(null, error);
    }

    public sealed class FormatException(string message) : Exception(message);

    public sealed class Body(JsonElement root)
    {
        public string? String(string name)
        {
            if (!root.TryGetProperty(name, out var value) || value.ValueKind == JsonValueKind.Null) return null;
            return value.ValueKind == JsonValueKind.String ? value.GetString() : throw new FormatException($"{name} must be a string.");
        }

        public Guid? OptionalUuid(string name)
        {
            var raw = String(name);
            if (raw is null) return null;
            return ThirdPartySupport.TryParseId(raw, out var id) ? id : throw new FormatException($"{name} must be a canonical UUID.");
        }

        /// <summary>An array of canonical UUID strings, or null when the member is absent.</summary>
        public IReadOnlyList<Guid>? UuidList(string name)
        {
            if (!root.TryGetProperty(name, out var value) || value.ValueKind == JsonValueKind.Null) return null;
            if (value.ValueKind != JsonValueKind.Array) throw new FormatException($"{name} must be an array.");
            var ids = new List<Guid>();
            foreach (var item in value.EnumerateArray())
            {
                if (item.ValueKind != JsonValueKind.String || !ThirdPartySupport.TryParseId(item.GetString(), out var id))
                    throw new FormatException($"{name} must hold canonical UUIDs.");
                ids.Add(id);
            }

            return ids;
        }

        public int? OptionalInt(string name)
        {
            if (!root.TryGetProperty(name, out var value) || value.ValueKind == JsonValueKind.Null) return null;
            return value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var number) ? number : throw new FormatException($"{name} must be a whole number.");
        }

        public int Int(string name) => OptionalInt(name) ?? throw new FormatException($"{name} is required and must be a whole number.");

        public decimal Decimal(string name)
        {
            if (!root.TryGetProperty(name, out var value) || value.ValueKind == JsonValueKind.Null) throw new FormatException($"{name} is required and must be a number.");
            return value.ValueKind == JsonValueKind.Number && value.TryGetDecimal(out var number) ? number : throw new FormatException($"{name} must be a number.");
        }

        /// <summary>A nested object with exactly the allowed members, or null when the member is absent.</summary>
        public Body? Object(string name, IReadOnlySet<string> allowed)
        {
            if (!root.TryGetProperty(name, out var value) || value.ValueKind == JsonValueKind.Null) return null;
            if (value.ValueKind != JsonValueKind.Object) throw new FormatException($"{name} must be an object.");
            CheckMembers(value, allowed, name + ".");
            return new Body(value);
        }

        /// <summary>The partner link form (draft §4.1 <c>createThirdPartyPartner</c> / <c>updateThirdPartyPartner</c>).</summary>
        public ThirdPartyPartnerFormInput Partner() => new(OptionalUuid("businessPartnerId"), UuidList("warehouseIds"), OptionalUuid("responsibleUserId"),
            String("responsibleUserName"), String("contractNote"));

        /// <summary>The thresholds (draft §4.1 <c>updateThirdPartyThresholds</c>): every member named.</summary>
        public ThirdPartyThresholdsInput Thresholds() => new(Int("shipmentConfirmMaxMinutes"), Int("receiptConfirmMaxMinutes"), Int("stockReportMaxAgeHours"),
            String("stockReportExpectedLocalTime"), Decimal("errorRateTargetPercent"));

        /// <summary>The channel form (draft §4.1 <c>createThirdPartyChannel</c> / <c>updateThirdPartyChannel</c>) — the API settings are secret-free.</summary>
        public ThirdPartyChannelFormInput Channel()
        {
            var api = Object("api", ApiMembers);
            return new ThirdPartyChannelFormInput(OptionalUuid("partnerId"), String("type"), String("name"), UuidList("warehouseIds"),
                api is null ? null : new ThirdPartyApiInput(api.String("outboundBaseUrl"), api.String("authType"), api.OptionalInt("timeoutSeconds")));
        }

        /// <summary>The mapping form (draft §4.1 <c>createThirdPartyMapping</c>).</summary>
        public ThirdPartyMappingFormInput Mapping() => new(OptionalUuid("partnerId"), String("kind"), String("ourRef"), String("partnerValue"));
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

    // ── members (draft §4.1) ──
    public static readonly HashSet<string> PartnerCreateMembers = new(StringComparer.Ordinal)
        { "idempotencyKey", "businessPartnerId", "warehouseIds", "responsibleUserId", "responsibleUserName", "contractNote" };

    public static readonly HashSet<string> PartnerUpdateMembers = new(StringComparer.Ordinal)
        { "idempotencyKey", "warehouseIds", "responsibleUserId", "responsibleUserName", "contractNote" };

    public static readonly HashSet<string> ReasonMembers = new(StringComparer.Ordinal) { "idempotencyKey", "reason" };

    public static readonly HashSet<string> ThresholdMembers = new(StringComparer.Ordinal)
    {
        "idempotencyKey", "shipmentConfirmMaxMinutes", "receiptConfirmMaxMinutes", "stockReportMaxAgeHours", "stockReportExpectedLocalTime", "errorRateTargetPercent"
    };

    public static readonly HashSet<string> ChannelCreateMembers = new(StringComparer.Ordinal) { "idempotencyKey", "partnerId", "type", "name", "warehouseIds", "api" };

    public static readonly HashSet<string> ChannelUpdateMembers = new(StringComparer.Ordinal) { "idempotencyKey", "name", "warehouseIds", "api" };

    /// <summary>The secret-free API settings — there is no member for a key, a secret, a reference or the inbound key id.</summary>
    public static readonly HashSet<string> ApiMembers = new(StringComparer.Ordinal) { "outboundBaseUrl", "authType", "timeoutSeconds" };

    public static readonly HashSet<string> MappingCreateMembers = new(StringComparer.Ordinal) { "idempotencyKey", "partnerId", "kind", "ourRef", "partnerValue" };

    public static readonly HashSet<string> MappingUpdateMembers = new(StringComparer.Ordinal) { "idempotencyKey", "partnerValue" };

    public static readonly HashSet<string> KeyOnlyMembers = new(StringComparer.Ordinal) { "idempotencyKey" };
}
