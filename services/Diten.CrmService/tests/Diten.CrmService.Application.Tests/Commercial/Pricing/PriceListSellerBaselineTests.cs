using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Diten.CrmService.Application.Features.Commercial.Pricing;
using Diten.CrmService.Application.Features.Commercial.Pricing.Contracts;
using Diten.CrmService.Domain.Entities.Commercial;
using Xunit;

namespace Diten.CrmService.Application.Tests.Commercial.Pricing;

/// <summary>
/// MOD-0156-FU04 DL-1 — AC-1: while no distributor list exists, every evaluation (its fingerprint included) is what it was before
/// the change. The expected digests were measured on the code BEFORE DL-1 (origin/main 4bfac330b) and are never recomputed.
/// </summary>
public sealed class PriceListSellerBaselineTests : IDisposable
{
    private readonly PricingWorld _w = new();

    public void Dispose() => _w.Dispose();

    [Theory]
    [InlineData("in-force", "6A8EB6AA5A4F911F")]
    [InlineData("own-end-passed", "D16A6132B2057EC3")]
    [InlineData("newer-took-over", "DD9F05CC9CA635AD")]
    [InlineData("planned-only", "D16A6132B2057EC3")]
    [InlineData("other-country", "D16A6132B2057EC3")]
    public async Task AC1_without_a_distributor_list_every_evaluation_is_the_one_before_the_change(string scenario, string digest)
    {
        var today = _w.Today;
        switch (scenario)
        {
            case "in-force":
                Seed(1, today.AddDays(-30), null);
                break;
            case "own-end-passed":
                Seed(1, today.AddDays(-30), today.AddDays(-1));
                break;
            case "newer-took-over":
                Seed(1, today.AddDays(-30), null);
                Seed(2, today.AddDays(-2), null);
                break;
            case "planned-only":
                Seed(1, today.AddDays(3), null);
                break;
            default:
                Seed(1, today.AddDays(-30), null, "AE");
                break;
        }

        _w.SeedDemoRules(PricingWorld.LeTr);
        var number = 0;
        foreach (var rule in _w.Rules.Store)
        {
            rule.RuleKey = Fixed(100 + number);
            rule.Id = Fixed(200 + number++);
        }

        var request = new EvaluationRequest(PricingWorld.Tenant, PricingWorld.LeTr, "TR", today, PriceTiers.PharmacistPurchase, null,
        [
            new EvaluationLine(1, PricingWorld.Sku("TUT"), 25, new MfInput(10, 2), 4m),
            new EvaluationLine(2, PricingWorld.Sku("ALM"), 120, new MfInput(10, 3), 14m),
            new EvaluationLine(3, PricingWorld.Sku("GLU"), 5, null, null),
            new EvaluationLine(4, PricingWorld.Sku("AL5"), 5, null, null)
        ]);
        var result = await _w.Get<IPricingEvaluator>().EvaluateAsync(request);

        // MOD-0156-FU03 added the cost bearer to the applied rule, MOD-0156-FU04 DL-2 the owner and the end to the list; the digests
        // are of the result without them, and only their "our company, open, not expired" values are taken out
        var text = JsonSerializer.Serialize(result).Replace(",\"CostBearer\":\"own-company\"", string.Empty)
            .Replace(",\"SellerAccountId\":null,\"SellerAccountName\":null,\"ValidTo\":null,\"Expired\":false", string.Empty);
        Assert.Equal(digest, Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text)))[..16]);
    }

    private static Guid Fixed(int n) => new(n, 0, 0, new byte[8]);

    private void Seed(int n, DateOnly from, DateOnly? to, string country = "TR")
    {
        var list = _w.SeedPublishedList(PricingWorld.LeTr, country, "TRY", from, PricingWorld.TrPrices, 10m + n, validTo: to);
        foreach (var item in _w.Items.Store.Where(i => i.PriceListId == list.Id))
        {
            item.PriceListId = Fixed(n);
        }

        list.Id = list.FamilyId = Fixed(n);
    }
}
