using System.Globalization;
using System.Resources;
using System.Xml.Linq;
using Diten.MdmService.Api.Controllers;
using Xunit;

namespace Diten.MdmService.Api.Tests;

/// <summary>
/// WP-MDM-COMP-UI §NE 2 — THE FILE IS THE SCREEN: every word the competitor products export writes (headers, statuses,
/// dosage forms, "unnamed product") is the word the competitor products screen shows, in each of the seven tenant languages.
/// The export's resx (MDM) is compared with the screen's resx (web) value by value.
/// </summary>
public sealed class CompetitorExportWordsGuardTests
{
    private static readonly ResourceManager Export =
        new("Diten.MdmService.Api.Resources.CompetitorExport", typeof(CompetitorProductsController).Assembly);

    [Theory]
    [InlineData("en")]
    [InlineData("tr")]
    [InlineData("fr")]
    [InlineData("es")]
    [InlineData("zh")]
    [InlineData("ar")]
    [InlineData("ru")]
    public void Every_export_word_is_the_word_the_competitor_screen_shows(string language)
    {
        var screen = Words(Path.Combine(RepositoryRoot(), "frontend", "Diten.Web", "Resources", "Views", "MasterData", "CompetitorProducts",
            $"CompetitorProductsIndex.{language}.resx"));
        var exportFile = Path.Combine(RepositoryRoot(), "services", "Diten.MdmService", "src", "Diten.MdmService.Api", "Resources",
            language == "en" ? "CompetitorExport.resx" : $"CompetitorExport.{language}.resx");
        var keys = Words(exportFile).Keys.ToList();
        var culture = CultureInfo.GetCultureInfo(language);

        Assert.Contains("ColName", keys);
        Assert.Contains("ColPricedCountries", keys);
        Assert.Contains("Form_modified_release_tablet", keys);
        Assert.All(keys, key => Assert.Equal(screen[key], Export.GetString(key, culture)));
        if (language != "en")
        {
            Assert.NotEqual(Export.GetString("Title", CultureInfo.InvariantCulture), Export.GetString("Title", culture));
        }
    }

    private static Dictionary<string, string> Words(string path)
        => XDocument.Load(path).Root!.Elements("data").ToDictionary(x => (string)x.Attribute("name")!, x => (string)x.Element("value")!);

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
