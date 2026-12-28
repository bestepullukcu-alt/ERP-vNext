using System.Globalization;
using System.Resources;
using Diten.BuildingBlocks.ListExport;
using Diten.MdmService.Application.Features.CompetitorProducts;

namespace Diten.MdmService.Api.Export;

/// <summary>
/// WP-MDM-COMP-UI §NE 2 — the competitor products export's columns: name, other names, company, active ingredients, form,
/// strength, ATC, our products it competes with (by NAME), countries (codes), how many of them are priced, status, last
/// change. Headers, statuses and dosage forms are the words the screen shows, in the request culture
/// (Resources/CompetitorExport.*.resx, seven tenant languages — the screen's own words, held equal by a guard test). No person
/// column (names live in another service) and no report usage (the CRM's). Dates are ISO with UTC time, so a spreadsheet
/// sorts them.
/// </summary>
internal static class CompetitorExportColumns
{
    public const string Screen = "competitor-products";

    private static readonly ResourceManager Text = new("Diten.MdmService.Api.Resources.CompetitorExport", typeof(CompetitorExportColumns).Assembly);

    public static string Label(string key, CultureInfo culture) => Text.GetString(key, culture) ?? key;

    // A status / form the resources do not name (added later) is written as it came, never as a resource key.
    private static string Word(string prefix, string? value, CultureInfo culture)
        => string.IsNullOrEmpty(value) ? string.Empty : Text.GetString(prefix + value.Replace('-', '_'), culture) ?? value;

    private static string Products(CompetitorProductDto row, IReadOnlyDictionary<Guid, string> names, CultureInfo culture)
        => string.Join(", ", row.CompetesWithGlobalProductIds.Select(id => names.TryGetValue(id, out var name) && !string.IsNullOrWhiteSpace(name)
            ? name
            : Label("UnknownProduct", culture)));

    /// <summary>The set for one export: our products' names come with the rows (tenant-scoped).</summary>
    public static ListExportColumnSet<CompetitorProductDto> For(IReadOnlyDictionary<Guid, string> productNames) => new(
    [
        new("name", c => Label("ColName", c), (x, _) => x.Name),
        new("aliases", c => Label("FieldAliases", c), (x, _) => string.Join(", ", x.Aliases)),
        new("company", c => Label("ColCompany", c), (x, _) => x.Company),
        new("activeIngredients", c => Label("ColIngredient", c), (x, _) => string.Join(" + ", x.ActiveIngredients)),
        new("formCode", c => Label("FieldForm", c), (x, c) => Word("Form_", x.FormCode, c)),
        new("strength", c => Label("FieldStrength", c), (x, _) => x.Strength),
        new("atcCode", c => Label("FieldAtc", c), (x, _) => x.AtcCode),
        new("competesWithGlobalProductIds", c => Label("ColOurs", c), (x, c) => Products(x, productNames, c)),
        new("countryPrices", c => Label("ColCountries", c), (x, _) => string.Join(", ", x.CountryPrices.Select(p => p.MarketCode))),
        new("pricedCount", c => Label("ColPricedCountries", c), (x, _) => x.CountryPrices.Count.ToString(CultureInfo.InvariantCulture)), // a stored country row always carries its box price (the screen's "n/m priced")
        new("status", c => Label("ColStatus", c), (x, c) => Word("Status_", x.Status, c)),
        new("updatedAt", c => Label("ColLast", c),
            (x, _) => (x.UpdatedAt ?? x.CreatedAt).UtcDateTime.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture))
    ]);

    /// <summary>The keys a request may name (the same for every export).</summary>
    public static readonly IReadOnlyList<string> Keys = For(new Dictionary<Guid, string>()).Keys;
}
