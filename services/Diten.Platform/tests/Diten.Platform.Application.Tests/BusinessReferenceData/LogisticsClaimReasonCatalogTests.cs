using System.Reflection;
using System.Text.Json;
using Diten.Platform.Application.Features.BusinessReferenceData.Services;
using Diten.Platform.Domain.Entities;
using Xunit;

namespace Diten.Platform.Application.Tests.BusinessReferenceData;

/// <summary>
/// WP-0187-BRD-01 (CCC-4, CCC-45; XMC-001 CCC-40) — the MOD-0187 Claims reason catalog
/// (<c>supplychain-claims-reference.json</c>) read through the SAME production code the startup catalog loader runs
/// (duplicate-property guard, <c>Parse</c>, <c>NormalizeSet</c>) and the version attribute contract a draft must pass before
/// publish. Also: the set is required by the development catalog load and listed as consumable (the Web Claims screen reads
/// it through consumable-sets for any tenant role). Precedent: <see cref="CrmVisitReferenceCatalogTests"/>.
/// </summary>
public sealed class LogisticsClaimReasonCatalogTests
{
    private const string CatalogFile = "supplychain-claims-reference.json";
    private const string SetCode = "logistics-claim-reason";
    private static readonly string[] Languages = ["tr", "fr", "es", "zh", "ar", "ru"];

    private static readonly string[] Codes =
    [
        "TRANSIT_DAMAGE", "PACKAGING_DAMAGE", "WET_OR_CONTAMINATED", "TEMPERATURE_EXCURSION", "SHORTAGE", "LOST",
        "WRONG_DELIVERY", "LATE_DELIVERY", "OTHER"
    ];

    private static string ApiDirectory() => Path.Combine(RepoPaths.Root(), "services", "Diten.Platform", "src", "Diten.Platform.API");

    private static string SeedDirectory() => Path.Combine(ApiDirectory(), "Seed", "business-reference-data");

    private static T InvokeLoader<T>(string method, params object[] args)
    {
        var info = typeof(BusinessReferenceDataCatalogLoaderService)
            .GetMethod(method, BindingFlags.NonPublic | BindingFlags.Static)
            ?? throw new MissingMethodException(nameof(BusinessReferenceDataCatalogLoaderService), method);
        return (T)info.Invoke(null, args)!;
    }

    private static BusinessReferenceDataCatalogSetDocument Set()
    {
        var payload = File.ReadAllText(Path.Combine(SeedDirectory(), CatalogFile));
        typeof(BusinessReferenceDataCatalogLoaderService)
            .GetMethod("ValidateNoDuplicateJsonProperties", BindingFlags.NonPublic | BindingFlags.Static)!
            .Invoke(null, [payload]);
        var document = InvokeLoader<BusinessReferenceDataCatalogDocument>("Parse", payload);
        Assert.Equal("BusinessReferenceData", document.Module); // the loader refuses any other module (invalid_catalog_module)
        Assert.Equal("2026.12.07-supplychain-claims-reference", document.CatalogVersion);
        var set = Assert.Single(document.Sets);
        return InvokeLoader<BusinessReferenceDataCatalogSetDocument>("NormalizeSet", set);
    }

    [Fact] // T-9
    public void Catalog_parses_through_the_production_loader_as_one_tenant_set_with_9_active_values()
    {
        var set = Set();
        Assert.Equal(SetCode, set.SetCode);
        Assert.Equal("Logistics Claim Reason", set.SetName);
        Assert.Equal("tenant", set.ScopeType);
        Assert.Equal("Active", set.Status);
        Assert.Equal(Codes, set.Values.Select(v => v.ValueCode));
        Assert.All(set.Values, v => Assert.True(v.IsActive, v.ValueCode));
        Assert.Equal(Enumerable.Range(1, 9).Select(i => i * 10), set.Values.Select(v => v.SortOrder));
    }

    [Fact] // T-10
    public void Every_value_carries_all_seven_languages()
    {
        var set = Set();
        Assert.Equal(Languages.Select(l => "label_" + l), set.AttributeDefinitions.Select(d => d.AttributeCode));
        Assert.All(set.AttributeDefinitions, d => Assert.True(d.IsRequired, d.AttributeCode));
        var labels = 0;
        foreach (var value in set.Values)
        {
            Assert.False(string.IsNullOrWhiteSpace(value.DisplayName)); // en
            foreach (var language in Languages)
            {
                Assert.True(value.Attributes.TryGetValue("label_" + language, out var label) && !string.IsNullOrWhiteSpace(label),
                    $"{value.ValueCode}: label_{language}");
                Assert.NotEqual(value.ValueCode, label);
                Assert.NotEqual(value.DisplayName, label);
                labels++;
            }
        }

        Assert.Equal(9 * 6, labels);
        var byCode = set.Values.ToDictionary(v => v.ValueCode!);
        Assert.Equal("Damaged in transit", byCode["TRANSIT_DAMAGE"].DisplayName);
        Assert.Equal("Taşıma sırasında hasar", byCode["TRANSIT_DAMAGE"].Attributes["label_tr"]);
        Assert.Equal("Diğer", byCode["OTHER"].Attributes["label_tr"]);
    }

    [Fact] // T-11
    public void The_set_passes_the_production_attribute_contract_a_draft_must_meet_before_publish()
    {
        var validate = typeof(BusinessReferenceDataValidationService)
            .GetMethod("ValidateAttributeContract", BindingFlags.NonPublic | BindingFlags.Static)!;
        var set = Set();
        var version = new BusinessReferenceDataVersion
        {
            TenantId = Guid.Empty,
            AttributeDefinitions = set.AttributeDefinitions.Select(d => new BusinessReferenceDataAttributeDefinition
            {
                AttributeCode = d.AttributeCode!, DisplayName = d.DisplayName!, DataType = d.DataType!, IsRequired = d.IsRequired
            }).ToList(),
            Values = set.Values.Select(v => new BusinessReferenceDataValue
            {
                ValueCode = v.ValueCode!, DisplayName = v.DisplayName!, Description = v.Description,
                IsActive = v.IsActive, SortOrder = v.SortOrder,
                Attributes = v.Attributes.Count == 0 ? null : v.Attributes.ToDictionary(x => x.Key, x => x.Value)
            }).ToList()
        };

        var issues = (List<string>)validate.Invoke(null, [version])!;
        Assert.True(issues.Count == 0, string.Join("; ", issues));

        // the gate itself: a value missing a required label is refused
        version.Values[0].Attributes!.Remove("label_ar");
        Assert.Contains((List<string>)validate.Invoke(null, [version])!, i => i.Contains("missing required attribute"));
    }

    [Fact] // T-12a
    public void No_other_catalog_declares_the_set()
    {
        foreach (var file in Directory.EnumerateFiles(SeedDirectory(), "*.json")
                     .Where(f => !f.EndsWith(CatalogFile, StringComparison.OrdinalIgnoreCase)))
        {
            using var json = JsonDocument.Parse(File.ReadAllText(file));
            if (json.RootElement.TryGetProperty("sets", out var sets))
            {
                Assert.DoesNotContain(sets.EnumerateArray().Select(s => s.GetProperty("set_code").GetString()), c => c == SetCode);
            }
        }
    }

    [Fact] // T-12b
    public void The_set_is_required_by_the_development_load_and_consumable()
    {
        static JsonElement Read(string file) => JsonDocument.Parse(File.ReadAllText(Path.Combine(ApiDirectory(), file)),
            new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true }).RootElement;

        var required = Read("appsettings.Development.json").GetProperty("BusinessReferenceData").GetProperty("CatalogLoad")
            .GetProperty("RequiredSetCodes").EnumerateArray().Select(x => x.GetString()).ToList();
        Assert.Contains(SetCode, required);
        Assert.Contains("currency-minor-units", required); // the currency list the same panel reads, untouched

        var consumable = Read("appsettings.json").GetProperty("BusinessReferenceData").GetProperty("ConsumableSets")
            .EnumerateArray().Select(x => x.GetString()).ToList();
        Assert.Contains(SetCode, consumable);
        Assert.Contains("currency-minor-units", consumable);
        Assert.Contains(SetCode, BusinessReferenceDataConsumableSetsOptions.DefaultConsumableSets);
    }
}
