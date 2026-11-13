using System.Globalization;
using System.Resources;
using Diten.BuildingBlocks.ListExport;
using Diten.MdmService.Application.Features.BusinessPartner;

namespace Diten.MdmService.Api.Export;

/// <summary>
/// MOD-0049-FU01 (BL-452) — the business partner register export's columns, in the screen's column order. Headers, the
/// status and the role names are the words the screen shows, in the request culture
/// (Resources/BusinessPartnerExport.*.resx, seven tenant languages).
///
/// <para>The set is over the LIST item (WP F-3), not the detail: a list item carries no contact, address line, district,
/// postal code or clear tax number, so no column here can ever read one. The tax number has no column at all — not even
/// masked (AC-12, AC-16).</para>
/// </summary>
internal static class BusinessPartnerExportColumns
{
    public const string Screen = "business-partners";

    private static readonly ResourceManager Text =
        new("Diten.MdmService.Api.Resources.BusinessPartnerExport", typeof(BusinessPartnerExportColumns).Assembly);

    public static string Label(string key, CultureInfo culture) => Text.GetString(key, culture) ?? key;

    // A status / role the resources do not name (added later) is written as it came, never as a resource key.
    private static string Word(string prefix, string? value, CultureInfo culture)
        => string.IsNullOrEmpty(value) ? string.Empty : Text.GetString(prefix + value, culture) ?? value;

    public static readonly ListExportColumnSet<BusinessPartnerListItemDto> Set = new(
    [
        new("code", c => Label("Code", c), (x, _) => x.Code),
        new("legalName", c => Label("LegalName", c), (x, _) => x.LegalName),
        new("shortName", c => Label("ShortName", c), (x, _) => x.ShortName),
        new("countryCode", c => Label("CountryCode", c), (x, _) => x.CountryCode),
        new("city", c => Label("City", c), (x, _) => x.City),
        new("roles", c => Label("Roles", c), (x, c) => string.Join(", ", x.Roles.Select(role => Word("Role_", role, c)))),
        new("status", c => Label("Status", c), (x, c) => Word("Status_", x.Status, c)),
        new("updatedAt", c => Label("UpdatedAt", c),
            (x, _) => x.UpdatedAt?.UtcDateTime.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture) ?? string.Empty)
    ]);
}
