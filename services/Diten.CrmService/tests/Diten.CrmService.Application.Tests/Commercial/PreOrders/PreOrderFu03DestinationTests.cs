using System.Text.Json;
using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Features.Commercial.PreOrders;
using Diten.CrmService.Application.Features.Commercial.PreOrders.Commands;
using Diten.CrmService.Application.Features.Commercial.PreOrders.Queries;
using Diten.CrmService.Application.Features.Commercial.Pricing;
using Diten.CrmService.Application.Features.Commercial.Pricing.Contracts;
using Diten.CrmService.Application.Tests.Commercial.Pricing;
using Diten.CrmService.Domain.Entities.Commercial;
using Xunit;
using AccountRow = Diten.CrmService.Domain.Entities.Account;

namespace Diten.CrmService.Application.Tests.Commercial.PreOrders;

/// <summary>
/// MOD-0156-FU03 DL-2 — the order's destination country on the production handlers and the production evaluator (the stores in memory):
/// AC-11, AC-12, AC-13, AC-18, AC-35. The company is of TR, the rep sells in AZ and TR; the rule keys tell which rule was chosen.
/// </summary>
public sealed class PreOrderFu03DestinationTests : PreOrderTestBase
{
    private const int General = 1, Turkey = 2, Azerbaijan = 3;
    private static readonly Guid AzPharmacy = Guid.Parse("e5000000-0000-4000-8000-0000000000c1");
    private static readonly Guid AzDepot = Guid.Parse("e5000000-0000-4000-8000-0000000000c2");
    private static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web);

    public PreOrderFu03DestinationTests() : this(new PickerStores()) { }

    private PreOrderFu03DestinationTests(PickerStores stores) : base(stores.Register)
    {
        stores.Accounts.Items = W.Accounts.Items;
        Add(AzPharmacy, "Aptek", "pharmacy", "AZ");
        Add(AzDepot, "Depo", "distributor", "AZ");
        stores.AssignRep(PreOrderWorld.Rep, stores.Territory("AZ"), W.Clock.Now, AzPharmacy);
        stores.AssignRep(PreOrderWorld.Rep, stores.Territory("TR"), W.Clock.Now, PreOrderWorld.Pharmacy);
        W.Rules.Store.Clear();
        W.Settings.Store.Single().ApprovalMode = PreOrderApprovalModes.AutoWithinLimits;
    }

    // ── AC-11: the preview and the submission ────────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData("AZ", Azerbaijan)]
    [InlineData("az", Azerbaijan)]
    [InlineData("TR", Turkey)]
    public async Task AC11_the_preview_and_the_submission_choose_the_rule_of_the_pharmacy_s_country(string country, int expected)
    {
        Seed(General, 50);
        Seed(Turkey, 45, "TR");
        Seed(Azerbaijan, 40, "AZ", soft: 4);
        Country(AzPharmacy, country);

        var preview = Ok(await Preview(AzPharmacy));
        var line = Assert.Single(preview.Lines);
        Assert.Equal(expected, KeyOf(line.RuleKey));

        var sent = Ok(await Send(AzPharmacy));
        var stored = W.Stored(sent.Id);
        Assert.Equal((expected, preview.RuleSetFingerprint), (KeyOf(stored.Lines[0].RuleRef!.RuleKey), stored.Evaluation!.RuleSetFingerprint));
        Assert.Equal((country.ToUpperInvariant(), "TR"), (stored.DestinationCountryCode, stored.CountryCode));        // our company's country keeps its meaning
        Assert.Equal(line.Findings.Select(f => f.Code), stored.Lines[0].Findings.Select(f => f.Code));
        Assert.Equal((preview.Outcome, preview.ApprovalRequired), (stored.Evaluation.Outcome, stored.ApprovalRequirement!.Required));
        Assert.Equal(expected == Azerbaijan ? new[] { PricingReasonCodes.DiscountSoftExceeded } : [], stored.Lines[0].Findings.Select(f => f.Code));
    }

    /// <summary>The list, its currency and the tier stay our company's: only the rule follows the destination.</summary>
    [Fact]
    public async Task AC11_the_price_list_stays_the_one_of_the_company_s_country()
    {
        Seed(Azerbaijan, 40, "AZ");

        var preview = Ok(await Preview(AzPharmacy));

        Assert.Equal((PricingModes.Priced, "TRY", 412.60m), (preview.Mode, preview.Currency, preview.Lines[0].UnitPrice));
    }

    // ── AC-12: fixed at the submission ───────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC12_the_order_keeps_the_country_of_the_submission_when_the_pharmacy_moves()
    {
        W.Settings.Store.Single().ApprovalMode = PreOrderApprovalModes.Always;
        var draft = await Signed(AzPharmacy);
        Assert.Null(W.Stored(draft).DestinationCountryCode);                          // nothing is fixed before the submission
        Assert.Equal("AZ", Ok(await Submit(draft)).DestinationCountryCode);

        Country(AzPharmacy, "TR");

        Assert.Equal("AZ", Ok(await W.Send(new GetPreOrderByIdQuery(draft), PreOrderWorld.Rep)).DestinationCountryCode);
        Assert.Equal("AZ", Ok(await Decide(draft, PreOrderDecisions.Approve)).DestinationCountryCode);
        Assert.Equal("AZ", W.Stored(draft).DestinationCountryCode);
    }

    [Theory]
    [InlineData("TR", "TR")]
    [InlineData(null, null)]
    public async Task AC12_a_returned_order_takes_the_country_of_its_new_submission(string? now, string? expected)
    {
        W.Settings.Store.Single().ApprovalMode = PreOrderApprovalModes.Always;
        var draft = await Signed(AzPharmacy);
        Ok(await Submit(draft));
        Ok(await Decide(draft, PreOrderDecisions.RequestChanges, "adet"));
        await Sign(draft);
        Country(AzPharmacy, now);

        Assert.Equal(expected, Ok(await Submit(draft)).DestinationCountryCode);
        Assert.Equal(expected, W.Stored(draft).DestinationCountryCode);
    }

    /// <summary>A returned order carries the country of its last submission; it goes with the pharmacy it was read from.</summary>
    [Theory]
    [InlineData(false, "AZ")]
    [InlineData(true, null)]
    public async Task AC12_editing_a_returned_order_drops_the_country_only_when_the_pharmacy_changes(bool another, string? expected)
    {
        W.Settings.Store.Single().ApprovalMode = PreOrderApprovalModes.Always;
        var draft = await Signed(AzPharmacy);
        Ok(await Submit(draft));
        Ok(await Decide(draft, PreOrderDecisions.RequestChanges, "adet"));
        Country(AzPharmacy, "TR");                                                    // the same pharmacy that moved keeps the submission's country

        var edited = Ok(await W.Send(new UpdatePreOrderCommand(draft, Input(AzDepot, another ? PreOrderWorld.Pharmacy : AzPharmacy)), PreOrderWorld.Rep));

        Assert.Equal((PreOrderStatuses.Draft, expected), (edited.Status, edited.DestinationCountryCode));
        Assert.Equal(expected, W.Stored(draft).DestinationCountryCode);
    }

    // ── AC-13: an unknown country ────────────────────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("Az")]
    [InlineData("AZE")]
    [InlineData(" AZ")]
    public async Task AC13_an_unknown_country_sends_the_order_to_approval_when_a_country_rule_could_have_applied(string? country)
    {
        Seed(General, 50);
        Seed(Azerbaijan, 40, "AZ");
        Country(AzPharmacy, country);

        var preview = Ok(await Preview(AzPharmacy));
        Assert.Equal((General, PricingOutcomes.Soft, true), (KeyOf(preview.Lines[0].RuleKey), preview.Lines[0].Outcome, preview.ApprovalRequired));
        Assert.Equal((PricingReasonCodes.DestinationUnknown, PricingFindingSeverities.Soft, 0),
            (preview.Lines[0].Findings.Single().Code, preview.Lines[0].Findings.Single().Severity, preview.Lines[0].Findings.Single().Params.Count));

        var sent = Ok(await Send(AzPharmacy));
        Assert.Equal((PreOrderStatuses.PendingApproval, null), (sent.Status, sent.DestinationCountryCode));
        Assert.Equal(new[] { PreOrderApprovalReasons.SoftExceeded }, sent.ApprovalRequirement!.Reasons);
        var line = Assert.Single(sent.Lines);
        Assert.Equal((General, PricingOutcomes.Soft, PricingReasonCodes.DestinationUnknown), (KeyOf(line.RuleRef!.RuleKey), line.Outcome, Assert.Single(line.Findings).Code));
    }

    [Theory]
    [InlineData(null, false)]                                                         // unknown, but no country rule exists
    [InlineData("TR", true)]                                                          // a country rule exists, the country is known
    public async Task AC13_without_a_country_rule_or_with_a_known_country_nothing_is_found_and_nobody_is_asked(string? country, bool countryRule)
    {
        Seed(General, 50);
        if (countryRule)
        {
            Seed(Azerbaijan, 40, "AZ");
        }

        Country(AzPharmacy, country);

        var preview = Ok(await Preview(AzPharmacy));
        Assert.Equal((0, false), (preview.Lines[0].Findings.Count, preview.ApprovalRequired));
        var sent = Ok(await Send(AzPharmacy));
        Assert.Equal((PreOrderStatuses.Transmitted, 0), (sent.Status, sent.Lines[0].Findings.Count));
    }

    // ── AC-35: no pharmacy is not an unknown country ─────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC35_a_preview_without_a_pharmacy_gives_today_s_lines_and_no_finding_about_the_country()
    {
        Seed(General, 50);
        var today = Ok(await Preview(null));
        Seed(Turkey, 1, "TR");
        Seed(Azerbaijan, 1, "AZ");

        var preview = Ok(await Preview(null));

        Assert.Equal((General, 0, false), (KeyOf(preview.Lines[0].RuleKey), preview.Lines[0].Findings.Count, preview.ApprovalRequired));
        Assert.Equal((PreviewRuleStates.Final, PreviewRuleStates.PharmacyRequired), (today.RuleState, preview.RuleState));   // DL-3 (AC-24) says what is missing
        Assert.Equal(JsonSerializer.Serialize(today), JsonSerializer.Serialize(preview with { RuleState = today.RuleState }));
        Assert.Equal(JsonSerializer.Serialize(today), JsonSerializer.Serialize(Ok(await Preview(null, AzDepot)) with { Distributor = null, RuleState = today.RuleState }));
    }

    [Fact]
    public async Task AC35_a_pharmacy_that_is_none_is_refused_and_never_an_unknown_country()
    {
        Seed(Azerbaijan, 40, "AZ");
        foreach (var pharmacy in new[] { Guid.NewGuid(), AzDepot, PreOrderWorld.ForeignPharmacy })
        {
            var refused = await Preview(pharmacy);
            Assert.Equal((400, PreOrderErrors.PharmacyInvalid), (refused.StatusCode, Code(refused)));
        }
    }

    // ── AC-18: the client that knows nothing of it ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC18_the_requests_have_no_new_member_and_a_body_of_today_is_previewed_created_and_sent()
    {
        Assert.Equal(["PharmacyAccountId", "DepotAccountId", "RequestedDeliveryDate", "Note", "VisitId", "Lines", "ExpectedVersion"], Members(typeof(PreOrderInput)));
        Assert.Equal(["PharmacyAccountId", "Lines", "DepotAccountId"], Members(typeof(PreOrderPreviewInput)));
        var lines = $$"""[{"skuId":"{{PricingWorld.Sku("TUT")}}","quantity":20,"mf":{"buy":10,"free":2},"discountPct":5}]""";
        var body = $$"""{"pharmacyAccountId":"{{AzPharmacy}}","depotAccountId":"{{AzDepot}}","requestedDeliveryDate":null,"note":null,"visitId":null,"lines":{{lines}}}""";
        Seed(Azerbaijan, 40, "AZ");

        var preview = Ok(await W.Send(new PreviewPreOrderQuery(JsonSerializer.Deserialize<PreOrderPreviewInput>(body, Web)!), PreOrderWorld.Rep));
        Assert.Equal(Azerbaijan, KeyOf(preview.Lines[0].RuleKey));
        var created = Ok(await W.Send(new CreatePreOrderCommand(JsonSerializer.Deserialize<PreOrderInput>(body, Web)!), PreOrderWorld.Rep));
        await Sign(created.Id);
        var sent = JsonSerializer.SerializeToElement(Ok(await Submit(created.Id)), Web);
        Assert.Equal(("AZ", "TR"), (sent.GetProperty("destinationCountryCode").GetString(), sent.GetProperty("countryCode").GetString()));
        Assert.DoesNotContain("costBearer", sent.GetRawText(), StringComparison.OrdinalIgnoreCase);
    }

    private static string[] Members(Type type) => type.GetProperties().Select(p => p.Name).ToArray();

    // ── the steps ────────────────────────────────────────────────────────────────────────────────────────────────

    private void Seed(int key, decimal hard, string? country = null, decimal? soft = null)
    {
        var rule = RuleScopeWorld.Entity(key, hard, country);
        rule.MaxDiscountPct.Soft = soft;
        W.Rules.Store.Add(rule);
    }

    private static int? KeyOf(Guid? key) => key is { } k ? BitConverter.ToInt32(k.ToByteArray(), 0) : null;

    private void Country(Guid account, string? country) => W.Accounts.Items.Single(a => a.Id == account).CountryRef = country;

    private Task<Response<PreOrderPreviewDto>> Preview(Guid? pharmacy, Guid? depot = null)
        => W.Send(new PreviewPreOrderQuery(new PreOrderPreviewInput(pharmacy, [Line("TUT", 20, (10, 2), 5m)], depot)), PreOrderWorld.Rep);

    private async Task<Guid> Signed(Guid pharmacy)
    {
        var draft = (await Draft(input: Input(AzDepot, pharmacy))).Id;
        await Sign(draft);
        return draft;
    }

    private async Task<Response<PreOrderDto>> Send(Guid pharmacy) => await Submit(await Signed(pharmacy));

    private void Add(Guid id, string name, string type, string? country)
        => W.Accounts.Items.Add(new AccountRow
        {
            Id = id, TenantId = PreOrderWorld.Tenant, AccountName = name, AccountCode = "ACC-" + id.ToString("N")[^6..], AccountType = type, CountryRef = country,
            ResponsiblePersonEmail = "siparis@depo.test", Status = "active"
        });
}
