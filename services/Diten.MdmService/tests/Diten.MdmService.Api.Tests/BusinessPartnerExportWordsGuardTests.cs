using System.Globalization;
using System.Resources;
using System.Xml.Linq;
using Diten.MdmService.Api.Controllers;
using Diten.MdmService.Application.Features.BusinessPartner;
using Xunit;

namespace Diten.MdmService.Api.Tests;

/// <summary>
/// MOD-0049-FU01 AC-27 — the localization guards of the Business Partner register (WP-0049-FU01-DL2 K-8).
///
/// <para>(a) THE FILE IS THE SCREEN (BL-452): every word the export writes — the eight column headers, the two status
/// words and the role word — is the word the screen shows, in each of the seven tenant languages. The export's resx (MDM)
/// is compared with the screen's resx (Web) value by value; the file's title is there and translated.</para>
///
/// <para>(b) Every refusal code of <see cref="BusinessPartnerErrorCodes"/> has its sentence in the screen's resources under
/// <c>Error.{CODE}</c> in all seven languages (MdmService has no error message resources of its own: what it writes into
/// <c>errors</c> is technical English and is never shown).</para>
/// </summary>
public sealed class BusinessPartnerExportWordsGuardTests
{
    private static readonly string[] Keys =
    [
        "Code", "LegalName", "ShortName", "CountryCode", "City", "Roles", "Status", "UpdatedAt",
        "Status_Active", "Status_Inactive", "Role_ThirdPartyLogistics"
    ];

    private static readonly ResourceManager Export =
        new("Diten.MdmService.Api.Resources.BusinessPartnerExport", typeof(BusinessPartnersController).Assembly);

    public static readonly TheoryData<string> Languages = new() { "en", "tr", "fr", "es", "zh", "ar", "ru" };

    [Theory]
    [MemberData(nameof(Languages))]
    public void AC27a_every_export_word_is_the_word_the_business_partner_screen_shows(string language)
    {
        var screen = Screen(language);
        var culture = CultureInfo.GetCultureInfo(language);

        Assert.All(Keys, key =>
        {
            Assert.True(screen.ContainsKey(key), $"{language}: the screen has no '{key}'");
            Assert.Equal(screen[key], Export.GetString(key, culture));
        });
        Assert.False(string.IsNullOrWhiteSpace(Export.GetString("Title", culture)));
        if (language != "en")
        {
            Assert.NotEqual(Export.GetString("Title", CultureInfo.InvariantCulture), Export.GetString("Title", culture));
        }
    }

    [Fact]
    public void AC27a_the_guard_holds_every_word_of_the_export_resource()
    {
        // A word added to the export without being added here would leave the file and the screen free to differ.
        var words = Export.GetResourceSet(CultureInfo.InvariantCulture, createIfNotExists: true, tryParents: true)!
            .Cast<System.Collections.DictionaryEntry>().Select(x => (string)x.Key).Order(StringComparer.Ordinal);
        Assert.Equal(Keys.Append("Title").Order(StringComparer.Ordinal), words);
    }

    [Theory]
    [MemberData(nameof(Languages))]
    public void AC27b_every_refusal_code_has_its_sentence_on_the_screen(string language)
    {
        var screen = Screen(language);
        var english = Screen("en");
        Assert.Equal(19, BusinessPartnerErrorCodes.All.Count);

        Assert.All(BusinessPartnerErrorCodes.All, code =>
        {
            var key = $"Error.{code}";
            Assert.True(screen.TryGetValue(key, out var sentence), $"{language}: the screen has no '{key}'");
            Assert.False(string.IsNullOrWhiteSpace(sentence), $"{language}: '{key}' is empty");
            // Translated outside English: no language is left with the English sentence.
            if (language != "en") Assert.NotEqual(english[key], sentence);
        });
    }

    private static Dictionary<string, string> Screen(string language) =>
        XDocument.Load(Path.Combine(RepositoryRoot(), "frontend", "Diten.Web", "Resources", "Views", "MasterData",
                "BusinessPartners", $"BusinessPartnersIndex.{language}.resx"))
            .Root!.Elements("data")
            .ToDictionary(x => (string)x.Attribute("name")!, x => (string?)x.Element("value") ?? string.Empty, StringComparer.Ordinal);

    private static string RepositoryRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (Directory.Exists(Path.Combine(dir.FullName, "frontend", "Diten.Web")) && Directory.Exists(Path.Combine(dir.FullName, "services")))
                return dir.FullName;
        }

        throw new InvalidOperationException("Repository root not found above the test output.");
    }
}
