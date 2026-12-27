using Diten.MdmService.Domain.Entities;

namespace Diten.MdmService.Application.Tests.CompetitorProducts;

/// <summary>
/// WP-MDM-COMP-UI — a FIXED competitor list (fixed ids, times and statuses; nothing from the clock or Guid.NewGuid), stored
/// straight into the repository, so a list answer serializes to the same bytes on every run: the base for the
/// "the legacy call answers byte for byte what it answered before" record (E2-2) and for the contract tests (E2-1, E2-3).
/// </summary>
internal static class CompetitorListSeed
{
    public static readonly Guid Ours = CompetitorHarness.Tutukon;
    public static readonly Guid Other = CompetitorHarness.Uroflex;

    public static Guid IdOf(int n) => Guid.Parse($"00000000-0000-0000-0000-{n:D12}");

    private static readonly DateTimeOffset T0 = new(2026, 1, 1, 8, 0, 0, TimeSpan.Zero);

    /// <summary>34 records: 26 active / inactive with prices in TR and AE (some unpriced), 3 merged, 2 rejected, 2 proposed,
    /// one other-tenant row. Names repeat across companies ("Aynı Ad"), Turkish letters and aliases are in the search.</summary>
    public static async Task SeedAsync(InMemoryCompetitorRepository repository, Guid tenant, Guid otherTenant)
    {
        foreach (var record in Records(tenant, otherTenant))
        {
            await repository.InsertAsync(record, default);
        }
    }

    public static IEnumerable<CompetitorProduct> Records(Guid tenant, Guid otherTenant)
    {
        var names = new[]
        {
            "Vastarel MR", "Koronex 100", "Tamsulin", "Prostavit", "Diaform", "Ürofleks Generik", "İndap SR", "Çardak",
            "Şifa Plus", "Glukofen", "Alfa Bloker", "Beta Kalp", "Gama Damla", "Delta Krem", "Epsilon", "Zeta Şurup",
            "Eta Tablet", "Teta Kapsül", "İota Merhem", "Kappa İnhaler"
        };
        var n = 1;
        foreach (var name in names)
        {
            var i = n;
            yield return Make(tenant, i, name, $"Firma {(char)('A' + i % 5)}", i % 4 == 0 ? CompetitorProductStatuses.Inactive : CompetitorProductStatuses.Active,
                prices: i % 3 == 0 ? [] : i % 3 == 1 ? [Price("TR", 100 + i, "reimbursed")] : [Price("TR", 50 + i, "not_reimbursed"), Price("AE", 10 + i, "unknown", "AED")],
                aliases: i % 5 == 0 ? [name + " Eski"] : []);
            n++;
        }

        // the same name at six companies: only the id tells them apart (stored in DESCENDING id order on purpose)
        for (var k = 6; k >= 1; k--)
        {
            yield return Make(tenant, 100 + k, "Aynı Ad", $"Şirket {k}", CompetitorProductStatuses.Active, [Price("TR", 70 + k, "reimbursed")], []);
        }

        yield return Make(tenant, 201, "Birleşmiş Bir", "Firma M", CompetitorProductStatuses.Merged, [Price("TR", 1, "reimbursed")], [], mergedInto: IdOf(1));
        yield return Make(tenant, 202, "Birleşmiş İki", "Firma M", CompetitorProductStatuses.Merged, [], [], mergedInto: IdOf(2));
        yield return Make(tenant, 203, "Alfa Birleşik", "Firma M", CompetitorProductStatuses.Merged, [], [], mergedInto: IdOf(11));
        yield return Make(tenant, 301, "Reddedilen Bir", "Firma R", CompetitorProductStatuses.Rejected, [], []);
        yield return Make(tenant, 302, "Reddedilen İki", "Firma R", CompetitorProductStatuses.Rejected, [], []);
        yield return Make(tenant, 401, "Önerilen Alfa", "Firma P", CompetitorProductStatuses.Proposed, [], [], proposedBy: "u-manager");
        yield return Make(tenant, 402, "Önerilen Beta", "Firma P", CompetitorProductStatuses.Proposed, [], [], proposedBy: "u-rep-b");
        yield return Make(otherTenant, 901, "Alfa Başka Kiracı", "Firma X", CompetitorProductStatuses.Active, [Price("TR", 5, "reimbursed")], []);
    }

    private static CompetitorCountryPrice Price(string market, decimal price, string reimbursement, string currency = "TRY") => new()
    {
        MarketCode = market, BoxPrice = price, CurrencyCode = currency, ReimbursementStatusCode = reimbursement,
        ValidFrom = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), Source = "SGK"
    };

    private static CompetitorProduct Make(Guid tenant, int n, string name, string company, string status, List<CompetitorCountryPrice> prices,
        List<string> aliases, Guid? mergedInto = null, string? proposedBy = null) => new()
    {
        Id = IdOf(n),
        TenantId = tenant,
        Name = name,
        NormalizedKey = $"{company}|{name}|{n}".ToLowerInvariant(),
        Aliases = aliases,
        Company = company,
        ActiveIngredients = [n % 2 == 0 ? "trimetazidin" : "tamsulosin"],
        FormCode = n % 2 == 0 ? "modified-release-tablet" : "tablet",
        Strength = $"{n} mg",
        AtcCode = "C01EB15",
        CompetesWithGlobalProductIds = n % 2 == 0 ? [Ours] : [Ours, Other],
        Status = status,
        MergedIntoId = mergedInto,
        CountryPrices = prices,
        ProposedBy = proposedBy,
        ProposedAt = proposedBy is null ? null : new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc),
        CreatedBy = "u-seed",
        CreatedAt = T0.AddHours(n),
        UpdatedBy = n % 2 == 0 ? "u-editor" : null,
        UpdatedAt = n % 2 == 0 ? T0.AddDays(n % 17).AddMinutes(n) : null,
        Version = 1
    };
}
