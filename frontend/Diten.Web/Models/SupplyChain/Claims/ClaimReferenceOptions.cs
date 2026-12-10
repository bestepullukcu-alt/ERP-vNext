using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace Diten.Web.Models.SupplyChain.Claims;

/// <summary>
/// WP-0187-BRD-01 (CCC-4, CCC-8, CCC-43, CCC-44) — the two "New claim" lists of MOD-0187 Claims, projected from a
/// Reference Data published-values answer (Platform consumable-sets route, <c>Response&lt;PublishedValues&gt;</c>) to the one
/// shape the browser receives: <c>{ state, items: [ { code, label } ] }</c>. Pure: it never sees an <c>HttpClient</c>.
///
/// <para>Rules (WP §2.2): only <c>isActive == true</c> rows; ordered by <c>sortOrder</c>, then <c>code</c> (ordinal); a row whose
/// trimmed code is empty is dropped; a repeated code (case-insensitive) is kept once; a currency must match the contract
/// pattern <c>^[A-Z]{3}$</c>. The label is <c>attributes.label_{lang}</c> for the UI language, else <c>label</c> (the
/// <c>OutboundDtos.TextFor</c> rule, written here so Claims takes no dependency on the Warehouse model). The code itself is
/// passed on as published — it is what the panel sends as the frozen <c>reasonCode</c> / <c>currency</c> string.
/// Description, attributes and the version number never reach the browser.</para>
/// </summary>
public static class ClaimReferenceOptions
{
    public const string ReasonSetCode = "logistics-claim-reason";
    public const string CurrencySetCode = "currency-minor-units";
    public const string Ok = "ok";
    public const string Unavailable = "unavailable";

    // SHIPMENT-BUNDLE createClaim currency pattern (shipment-bundle.openapi.yaml, ClaimModels.cs).
    private static readonly Regex CurrencyPattern = new("^[A-Z]{3}$", RegexOptions.CultureInvariant);

    public sealed record Option(string Code, string Label);

    public sealed record OptionList(string State, IReadOnlyList<Option> Items)
    {
        public static OptionList NotAvailable { get; } = new(Unavailable, []);

        public JsonObject ToJson() => new()
        {
            ["state"] = State,
            ["items"] = new JsonArray(Items.Select(item => (JsonNode)new JsonObject
            {
                ["code"] = item.Code,
                ["label"] = item.Label
            }).ToArray())
        };
    }

    /// <summary>
    /// Projects a published-values body. <paramref name="body"/> null, not JSON, or without <c>data.items</c> → unavailable.
    /// </summary>
    public static OptionList Project(string? body, string? language, bool currency)
    {
        if (string.IsNullOrWhiteSpace(body)) return OptionList.NotAvailable;
        JsonNode? root;
        try { root = JsonNode.Parse(body); }
        catch (JsonException) { return OptionList.NotAvailable; }

        if (root is not JsonObject envelope || Property(envelope, "data") is not JsonObject data
            || Property(data, "items") is not JsonArray rows)
        {
            return OptionList.NotAvailable;
        }

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var items = rows.OfType<JsonObject>()
            .Where(row => Property(row, "isActive") is JsonValue active && active.GetValueKind() == JsonValueKind.True)
            .Select(row => (Code: Text(row, "code"), Row: row, Sort: Number(row, "sortOrder")))
            .Where(x => !string.IsNullOrWhiteSpace(x.Code))
            .Where(x => !currency || CurrencyPattern.IsMatch(x.Code!))
            .OrderBy(x => x.Sort)
            .ThenBy(x => x.Code, StringComparer.Ordinal)
            .Where(x => seen.Add(x.Code!.Trim()))
            .Select(x => new Option(x.Code!, LabelFor(x.Row, language) ?? x.Code!))
            .ToList();
        return new OptionList(Ok, items);
    }

    /// <summary>The label in <paramref name="language"/> (two letters): its <c>label_&lt;lang&gt;</c> attribute when present, else the label.</summary>
    public static string? LabelFor(JsonObject row, string? language)
    {
        if (!string.IsNullOrWhiteSpace(language) && Property(row, "attributes") is JsonObject attributes
            && Text(attributes, "label_" + language.Trim().ToLowerInvariant()) is { } localized
            && !string.IsNullOrWhiteSpace(localized))
        {
            return localized;
        }

        var label = Text(row, "label");
        return string.IsNullOrWhiteSpace(label) ? null : label;
    }

    private static JsonNode? Property(JsonObject node, string name)
    {
        if (node.TryGetPropertyValue(name, out var exact)) return exact;
        foreach (var (key, value) in node)
        {
            if (string.Equals(key, name, StringComparison.OrdinalIgnoreCase)) return value;
        }

        return null;
    }

    private static string? Text(JsonObject node, string name) =>
        Property(node, name) is JsonValue value && value.GetValueKind() == JsonValueKind.String ? value.GetValue<string>() : null;

    private static long Number(JsonObject node, string name) =>
        Property(node, name) is JsonValue value && value.GetValueKind() == JsonValueKind.Number && value.TryGetValue<long>(out var number)
            ? number
            : 0;
}
