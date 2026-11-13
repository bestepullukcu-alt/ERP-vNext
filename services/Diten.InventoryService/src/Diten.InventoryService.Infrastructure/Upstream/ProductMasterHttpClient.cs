using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using Diten.InventoryService.Application.Common.Upstream;
using Diten.InventoryService.Domain.Enums;
using Diten.InventoryService.Domain.Rules;

namespace Diten.InventoryService.Infrastructure.Upstream;

/// <summary>
/// Typed HTTP client for PRODUCT-MASTER-BUNDLE v1 (frozen, MOD-0290). Paths are the contract's, relative to the
/// configured base URL: <c>POST validate</c>, <c>GET products/{itemId}</c>, <c>GET skus/{skuId}?level=</c>,
/// <c>GET skus/{skuId}/uom</c>. Model A only; never the MDM database (pack §2).
/// </summary>
public sealed class ProductMasterHttpClient : IProductMasterClient
{
    private readonly HttpClient _http;

    public ProductMasterHttpClient(HttpClient http) => _http = http;

    public async Task<IReadOnlyList<ProductRefValidation>> ValidateRefsAsync(IReadOnlyList<ProductRefQuery> refs, CancellationToken cancellationToken = default)
    {
        var body = new
        {
            refs = refs.Select(r => new Dictionary<string, string?>
            {
                ["itemId"] = r.ItemId?.ToString(),
                ["skuId"] = r.SkuId?.ToString(),
                ["skuLevel"] = r.SkuLevel.HasValue ? WireNames.ToWire(r.SkuLevel.Value) : null
            }.Where(p => p.Value is not null).ToDictionary(p => p.Key, p => p.Value)).ToArray()
        };

        var results = await UpstreamHttp.SendAsync(
            _http,
            () => new HttpRequestMessage(HttpMethod.Post, "validate") { Content = JsonContent.Create(body) },
            notFoundIsAbsent: false,
            root => UpstreamHttp.RequiredArray(root, "results").EnumerateArray()
                .Select(ParseValidation)
                .ToList(),
            Unavailable,
            cancellationToken);
        return results!;
    }

    public Task<ProductReference?> GetProductAsync(Guid itemId, CancellationToken cancellationToken = default)
        => UpstreamHttp.SendAsync(
            _http,
            () => new HttpRequestMessage(HttpMethod.Get, $"products/{itemId}"),
            notFoundIsAbsent: true,
            root => new ProductReference(
                UpstreamHttp.RequiredString(root, "itemId"),
                UpstreamHttp.OptionalString(root, "lifecycleStatus"),
                UpstreamHttp.OptionalString(root, "baseUomId"),
                // WP-0173-PM1: deprecated (OD-1) and nullable — absent / null / not a boolean stays UNKNOWN, never false.
                UpstreamHttp.NullableBool(root, "lotControlled"),
                UpstreamHttp.NullableBool(root, "serialControlled"),
                UpstreamHttp.OptionalString(root, "canonicalCode"),
                UpstreamHttp.OptionalString(root, "name")),
            Unavailable,
            cancellationToken);

    public Task<SkuReference?> GetSkuAsync(Guid skuId, SkuLevel level, CancellationToken cancellationToken = default)
        => UpstreamHttp.SendAsync(
            _http,
            () => new HttpRequestMessage(HttpMethod.Get, $"skus/{skuId}?level={Uri.EscapeDataString(WireNames.ToWire(level))}"),
            notFoundIsAbsent: true,
            root => new SkuReference(
                UpstreamHttp.RequiredString(root, "skuId"),
                UpstreamHttp.OptionalString(root, "skuLevel"),
                UpstreamHttp.OptionalString(root, "itemId"),
                // WP-0173-PM1 (v1.1): the authoritative stock behaviour; open enums carried as text, unknown flags stay null.
                UpstreamHttp.OptionalString(root, "lifecycleStatus"),
                UpstreamHttp.NullableBool(root, "lotControlled"),
                UpstreamHttp.NullableBool(root, "serialControlled"),
                // WP-0174-ITEM (O-PM1-3): an explicit false refuses; missing stays null.
                UpstreamHttp.NullableBool(root, "stockable"),
                // WP-0176-F1 (v1.1 SkuRef :729-732): the shelf-life days — unknown stays null ("Tanımsız"), never 0.
                NullableDays(root, "shelfLifeDays"),
                NullableDays(root, "retestDays"),
                NullableDays(root, "minRemainingShelfLifeDays"),
                // WP-MVP1-FIX-LIVE2: the SKU code for display (evidence packs); absent stays null.
                UpstreamHttp.OptionalString(root, "canonicalCode"),
                // MOD-0178 DL-1 (pack §5, §8.12): the storage conditions — absent / not a list of codes stays null (unknown), never [].
                StorageConditions(root),
                // XMC-001 X-1 (owner decision 2026-11-13): the SKU's own name for display; absent stays null.
                UpstreamHttp.OptionalString(root, "name")),
            Unavailable,
            cancellationToken);

    /// <summary>
    /// WP-0176-F1: a PRODUCT-MASTER day count — a JSON integer ≥ 0, else null. Absent, <c>null</c>, a string, a fraction or a negative
    /// number are "not stated" (PRODUCT-MASTER O-1: "Alan yok = bilinmiyor; false / 0 varsayılmaz") — never 0, so a missing minimum
    /// remaining shelf life is never read as "no minimum" (KF-C applies the rule only to a stated value).
    /// </summary>
    internal static int? NullableDays(JsonElement element, string property)
        => element.TryGetProperty(property, out var value) && value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var days) && days >= 0
            ? days
            : null;

    /// <summary>
    /// MOD-0178 DL-1: <c>SkuRef.storageConditions</c> (v1.1 <c>StorageConditionCode[]</c>, open enum) — an array of non-empty strings, else
    /// null. Absent, <c>null</c>, not an array or an entry that is not a code is "not stated" (PRODUCT-MASTER O-1): MOD-0178 then refuses with
    /// <c>WMS_STORAGE_CONDITIONS_UNKNOWN</c> instead of reading it as "no conditions" (pack §8.12, fail-closed). An empty array is "no conditions".
    /// </summary>
    internal static IReadOnlyList<string>? StorageConditions(JsonElement element)
    {
        if (!element.TryGetProperty("storageConditions", out var value) || value.ValueKind != JsonValueKind.Array) return null;
        var codes = new List<string>();
        foreach (var entry in value.EnumerateArray())
        {
            if (entry.ValueKind != JsonValueKind.String || entry.GetString() is not { Length: > 0 } code) return null;
            codes.Add(code);
        }

        return codes;
    }

    /// <summary>
    /// The contract declares no 404 for <c>getSkuUom</c>; a 404 is still read as "no conversion data" (→ 422
    /// <c>UOM_CONVERSION_MISSING</c>) rather than an outage, since the SKU itself was already confirmed.
    /// </summary>
    public Task<SkuUomInfo?> GetSkuUomAsync(Guid skuId, CancellationToken cancellationToken = default)
        => UpstreamHttp.SendAsync(
            _http,
            () => new HttpRequestMessage(HttpMethod.Get, $"skus/{skuId}/uom"),
            notFoundIsAbsent: true,
            root => new SkuUomInfo(
                UpstreamHttp.RequiredString(root, "baseUomId"),
                root.TryGetProperty("conversions", out var conversions) && conversions.ValueKind == JsonValueKind.Array
                    ? conversions.EnumerateArray().Select(ParseConversion).Where(c => c is not null).Select(c => c!).ToList()
                    : []),
            Unavailable,
            cancellationToken);

    /// <summary>
    /// A <c>ValidateResponse</c> entry must name an item or a sku and state <c>exists</c> as a boolean. Anything else
    /// is an answer outside the contract — not "unknown", but "cannot trust the master" (fail-closed).
    /// </summary>
    private static ProductRefValidation ParseValidation(JsonElement r)
    {
        var itemId = UpstreamHttp.OptionalString(r, "itemId");
        var skuId = UpstreamHttp.OptionalString(r, "skuId");
        if (itemId is null && skuId is null)
        {
            throw new FormatException("A validateRefs result names neither itemId nor skuId.");
        }

        return new ProductRefValidation(itemId, skuId, UpstreamHttp.OptionalString(r, "skuLevel"), UpstreamHttp.RequiredBool(r, "exists"),
            UpstreamHttp.OptionalString(r, "lifecycleStatus"), UpstreamHttp.OptionalString(r, "itemKind"));
    }

    /// <summary>A conversion with an unreadable factor is dropped (never guessed); a missing path then yields 422.</summary>
    private static UomConversionRule? ParseConversion(JsonElement c)
    {
        var from = UpstreamHttp.OptionalString(c, "fromUom");
        var to = UpstreamHttp.OptionalString(c, "toUom");
        if (from is null || to is null
            || !InventoryQuantity.TryParseContractDecimal(UpstreamHttp.OptionalString(c, "numerator"), out var numerator)
            || !InventoryQuantity.TryParseContractDecimal(UpstreamHttp.OptionalString(c, "denominator"), out var denominator))
        {
            return null;
        }

        return new UomConversionRule(from, to, numerator, denominator,
            ParseTime(UpstreamHttp.OptionalString(c, "effectiveFrom")),
            ParseTime(UpstreamHttp.OptionalString(c, "effectiveTo")));
    }

    private static DateTimeOffset? ParseTime(string? raw)
        => raw is not null && DateTimeOffset.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var value)
            ? value
            : null;

    private static Exception Unavailable(string message, Exception? inner) => new ProductMasterUnavailableException(message, inner);
}
