using System.Diagnostics;
using System.Net;
using System.Text.Json;
using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Features.Commercial.PreOrders;
using Diten.CrmService.Application.Features.Commercial.PreOrders.Commands;
using Diten.CrmService.Application.Features.Commercial.PreOrders.Queries;
using Diten.CrmService.Application.Features.VisitEvidence;
using Diten.CrmService.Application.Features.VisitPlanning.MyAccounts;
using Diten.CrmService.Application.Tests.Commercial.Pricing;
using Diten.CrmService.Application.Tests.Fu01;
using Diten.CrmService.Domain.Entities;
using Diten.CrmService.Domain.Entities.Commercial;
using Diten.CrmService.Domain.Repositories;
using Diten.CrmService.Persistence.Repositories;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.JsonWebTokens;
using MongoDB.Driver;
using Xunit;
using AccountRow = Diten.CrmService.Domain.Entities.Account;

namespace Diten.CrmService.Application.Tests.Commercial.PreOrders;

/// <summary>
/// MOD-0168-FU02 DL-3 — the rep's countries (§4.3) on the production handlers and pipeline (the stores in memory): the two
/// pickers and every point of the order that takes a pharmacy or a depot. AC-11, AC-24, AC-25, AC-30…AC-33, AC-37, AC-41, F-31.
/// The Mongo half (AC-26, AC-30) is <see cref="PreOrderFu02RepCountryMongoTests"/>.
/// </summary>
public sealed class PreOrderFu02RepCountryTests : PreOrderTestBase
{
    private static readonly Guid AzPharmacy = Guid.Parse("e5000000-0000-4000-8000-0000000000b1");
    private static readonly Guid KgPharmacy = Guid.Parse("e5000000-0000-4000-8000-0000000000b2");
    private static readonly Guid AzDepot = Guid.Parse("e5000000-0000-4000-8000-0000000000b3");
    private static readonly Guid KgDepot = Guid.Parse("e5000000-0000-4000-8000-0000000000b4");
    private readonly PickerStores _s;

    public PreOrderFu02RepCountryTests() : this(new PickerStores()) { }

    private PreOrderFu02RepCountryTests(PickerStores stores) : base(stores.Register)
    {
        _s = stores;
        _s.Accounts.Items = W.Accounts.Items;
        Add(AzPharmacy, "Aptek Bakı", "pharmacy", "AZ");
        Add(KgPharmacy, "Дарыкана", "pharmacy", "KG");
        Add(AzDepot, "Bakı Deposu", "distributor", "az");                             // the stored lower-case spelling is recognized too
    }

    // ── AC-24: where the countries come from ─────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task C1_a_rep_on_territories_of_two_countries_sells_in_both_and_in_no_third()
    {
        Assign("TR", PreOrderWorld.Pharmacy);
        Assign("az", AzPharmacy, KgPharmacy);                                        // the KG pharmacy hangs on the AZ territory

        var depots = Ok(await Depots());
        Assert.Equal(new[] { "AZ", "TR" }, depots.Countries);
        Assert.Contains(depots.Items, i => i.AccountId == AzDepot && i.CountryCode == "AZ");
        Assert.Contains(depots.Items, i => i.AccountId == PreOrderWorld.Depot && i.CountryCode == "TR");
        Assert.Equal(new[] { AzPharmacy, PreOrderWorld.Pharmacy }, Ok(await Pharmacies()).Items.Select(i => i.AccountId));
        foreach (var (pharmacy, depot) in new[] { (PreOrderWorld.Pharmacy, PreOrderWorld.Depot), (AzPharmacy, AzDepot) })
        {
            Assert.Equal(201, (await Create(pharmacy, depot)).StatusCode);
        }

        Assert.Equal((400, PreOrderErrors.PharmacyInvalid), Refusal(await Create(KgPharmacy, PreOrderWorld.Depot)));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("other")]
    [InlineData("AZE")]
    [InlineData(" ")]
    public async Task C2_an_assignment_without_a_recognized_country_counts_as_the_company_s_and_is_not_lost_beside_another(string? unrecognized)
    {
        Assign("AZ", AzPharmacy);
        Assign(unrecognized, PreOrderWorld.Pharmacy);

        Assert.Equal(new[] { "AZ", "TR" }, Ok(await Depots()).Countries);
        Assert.Equal(new[] { AzPharmacy, PreOrderWorld.Pharmacy }, Ok(await Pharmacies()).Items.Select(i => i.AccountId));
        Assert.Equal(201, (await Create(PreOrderWorld.Pharmacy, AzDepot)).StatusCode);
    }

    [Fact]
    public async Task C3_the_territory_s_country_replaces_the_company_s_which_is_then_not_even_asked()
    {
        Assign("AZ", AzPharmacy);
        W.Seats.Down = true;                                                          // the company is asked at the Platform

        Assert.Equal(new[] { "AZ" }, Ok(await Depots()).Countries);
        Assert.Equal(AzPharmacy, Assert.Single(Ok(await Pharmacies()).Items).AccountId);
        W.Seats.Down = false;
        Assert.Equal((400, PreOrderErrors.PharmacyInvalid), Refusal(await Create(PreOrderWorld.Pharmacy, AzDepot)));
    }

    [Fact]
    public async Task C4_without_an_assignment_the_company_s_country_counts()
    {
        var pharmacies = Ok(await Pharmacies());
        Assert.Equal(MyTerritoryStatuses.Unassigned, pharmacies.TerritoryStatus);
        Assert.Equal(new[] { PreOrderWorld.Pharmacy2, PreOrderWorld.Pharmacy }, pharmacies.Items.Select(i => i.AccountId));
        var depots = Ok(await Depots());
        Assert.Equal(new[] { "TR" }, depots.Countries);
        Assert.DoesNotContain(depots.Items, i => i.AccountId == AzDepot);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task C5_an_unrecognized_company_country_is_422_everywhere_when_the_rule_falls_on_it(bool assignedWithoutCountry)
    {
        var draft = await Signed();
        if (assignedWithoutCountry)
        {
            Assign("AZ", AzPharmacy);
            Assign("AZE", PreOrderWorld.Pharmacy);
        }

        W.Mdm.LegalEntities[PreOrderWorld.LeTr] = W.Mdm.LegalEntities[PreOrderWorld.LeTr] with { CountryCode = "AZE" };

        var noSeat = (422, PreOrderErrors.NoSeat);
        var pharmacies = await Pharmacies();
        Assert.Equal(noSeat, Refusal(pharmacies));
        Assert.Null(pharmacies.Data);
        Assert.Equal(noSeat, Refusal(await Depots()));
        Assert.Equal(noSeat, Refusal(await Depots(scope: "all")));
        Assert.Equal(noSeat, Refusal(await Create(PreOrderWorld.Pharmacy, PreOrderWorld.Depot)));
        Assert.Equal(noSeat, Refusal(await Preview(PreOrderWorld.Pharmacy)));
        Assert.Equal(noSeat, Refusal(await Preview(null, PreOrderWorld.Depot)));
        Assert.Equal(noSeat, Refusal(await Context(PreOrderWorld.Depot)));
        Assert.Equal(noSeat, Refusal(await Update(draft, PreOrderWorld.Pharmacy, PreOrderWorld.Depot)));
        Assert.Equal(noSeat, Refusal(await Submit(draft)));
        Assert.Equal(PreOrderStatuses.Draft, Assert.Single(W.Orders.Store).Status);
    }

    [Fact]
    public async Task C6_an_unreadable_territory_is_503_everywhere_and_never_no_assignment()
    {
        var draft = await Signed();
        var version = W.Stored(draft).Version;
        _s.TerritoryDown = true;

        var down = (503, PreOrderErrors.ContextUnavailable);
        Assert.Equal(down, Refusal(await Pharmacies()));
        Assert.Equal(down, Refusal(await Depots()));
        Assert.Equal(down, Refusal(await Depots(scope: "all")));
        Assert.Equal(down, Refusal(await Create(PreOrderWorld.Pharmacy, PreOrderWorld.Depot)));
        Assert.Equal(down, Refusal(await Preview(PreOrderWorld.Pharmacy)));
        Assert.Equal(down, Refusal(await Update(draft, PreOrderWorld.Pharmacy, PreOrderWorld.Depot)));
        Assert.Equal(down, Refusal(await Submit(draft)));
        Assert.Equal((1, version), (W.Orders.Store.Count, W.Stored(draft).Version));
        Assert.Equal(down, Refusal(await Preview(null, PreOrderWorld.Depot)));
        Assert.Equal(down, Refusal(await Context(PreOrderWorld.Depot)));
        Assert.Equal(200, (await Preview(null)).StatusCode);                          // AC-17: without a pharmacy and a depot nothing is checked
        Assert.Equal(200, (await Context(null)).StatusCode);
    }

    /// <summary>F-31 — the empty set handed straight to the picker's filter and to the order's checks: neither reads on.</summary>
    [Fact]
    public async Task C7_an_empty_country_set_lets_nothing_through()
    {
        var none = Array.Empty<string>();
        foreach (var filter in new[] { PreOrderCountryRule.PharmacyRows(none, true), PreOrderCountryRule.PharmacyRows(none, false), PreOrderCountryRule.DepotRows(none) })
        {
            Assert.False(filter.HasAnyBranch);
        }

        Assign("TR", PreOrderWorld.Pharmacy);
        Country(PreOrderWorld.Pharmacy, null);
        var parts = W.Get<Diten.CrmService.Application.Features.Commercial.PreOrders.Handlers.CommandHandlers.PreOrderParts>();
        var scope = new PreOrderRepScope(none, _s.ResourceAssignments.Items);
        foreach (var pharmacy in new[] { PreOrderWorld.Pharmacy, PreOrderWorld.Pharmacy2 })                 // no country (in the territory) / TR
        {
            Assert.Equal((400, PreOrderErrors.PharmacyInvalid), Refusal((await parts.PharmacyAsync<PreOrderDto>(PreOrderWorld.Tenant, pharmacy, scope, default)).Error!));
        }

        Assert.Equal((400, PreOrderErrors.DepotInvalid), Refusal((await parts.DepotAsync<PreOrderDto>(PreOrderWorld.Tenant, PreOrderWorld.Depot, scope, default)).Error!));
    }

    [Fact]
    public async Task C8_the_countries_are_read_again_at_the_submission()
    {
        var assignment = Assign("AZ", AzPharmacy);
        var draft = Ok(await Create(AzPharmacy, AzDepot)).Id;
        await Sign(draft);
        assignment.ValidTo = W.Clock.Now.AddMinutes(-1);                              // the territory was taken away while the draft was open

        Assert.Equal((400, PreOrderErrors.PharmacyInvalid), Refusal(await Submit(draft)));
        Assert.Equal(PreOrderStatuses.Draft, W.Stored(draft).Status);
    }

    [Fact]
    public async Task C9_a_pharmacy_without_a_country_is_503_when_the_territory_s_accounts_cannot_be_read()
    {
        Assign("TR", PreOrderWorld.Pharmacy);
        Country(PreOrderWorld.Pharmacy, null);
        _s.CoverageDown = true;

        var down = (503, PreOrderErrors.ContextUnavailable);
        Assert.Equal(down, Refusal(await Pharmacies()));
        Assert.Equal(down, Refusal(await Create(PreOrderWorld.Pharmacy, PreOrderWorld.Depot)));
        Assert.Equal(down, Refusal(await Preview(PreOrderWorld.Pharmacy)));
        Assert.Equal(down, Refusal(await Depots(PreOrderWorld.Pharmacy)));
        Assert.Empty(W.Orders.Store);
        Assert.Equal(201, (await Create(PreOrderWorld.Pharmacy2, PreOrderWorld.Depot)).StatusCode); // its country is known: the territory is not asked
    }

    [Fact]
    public async Task C10_an_assignment_that_starts_later_gives_no_country_yet()
    {
        var assignment = Assign("AZ", AzPharmacy);
        assignment.ValidFrom = W.Clock.Now.AddDays(1);

        Assert.Equal(new[] { "TR" }, Ok(await Depots()).Countries);
        Assert.Equal(MyTerritoryStatuses.Unassigned, Ok(await Pharmacies()).TerritoryStatus);
        Assert.Equal((400, PreOrderErrors.PharmacyInvalid), Refusal(await Create(AzPharmacy, PreOrderWorld.Depot)));

        assignment.ValidFrom = W.Clock.Now;                                           // from its first moment on it counts
        Assert.Equal(new[] { "AZ" }, Ok(await Depots()).Countries);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task C11_a_company_that_cannot_be_read_is_503_and_never_no_seat(bool platform)
    {
        var draft = (await Draft()).Id;
        W.Seats.Down = platform;
        W.Mdm.Down = !platform;

        var down = (503, PreOrderErrors.ContextUnavailable);
        Assert.Equal(down, Refusal(await Pharmacies()));
        Assert.Equal(down, Refusal(await Depots()));
        Assert.Equal(down, Refusal(await Create(PreOrderWorld.Pharmacy, PreOrderWorld.Depot)));
        Assert.Equal(down, Refusal(await Preview(PreOrderWorld.Pharmacy)));
        Assert.Equal(down, Refusal(await Update(draft, PreOrderWorld.Pharmacy, PreOrderWorld.Depot)));
        Assert.Single(W.Orders.Store);
    }

    [Fact]
    public async Task C12_an_edit_measures_the_caller_s_company_now_not_the_order_s()
    {
        var draft = (await Draft()).Id;
        W.Seats.Add(PreOrderWorld.Rep, PreOrderWorld.LeKg);                           // the rep moved to the KG company; the order stays TR's
        Add(KgDepot, "Депо", "distributor", "KG");

        Assert.Equal((400, PreOrderErrors.PharmacyInvalid), Refusal(await Update(draft, PreOrderWorld.Pharmacy, KgDepot)));
        Assert.Equal((400, PreOrderErrors.DepotInvalid), Refusal(await Update(draft, KgPharmacy, PreOrderWorld.Depot)));
        Assert.Equal(200, (await Update(draft, KgPharmacy, KgDepot)).StatusCode);
        Assert.Equal(PreOrderWorld.LeTr, W.Stored(draft).Seller.LegalEntityId);
    }

    // ── the submission while the Platform is down (CT 2026-12-29) ────────────────────────────────────────────────

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task S1_a_submission_with_the_platform_down_falls_back_to_the_company_country_stored_on_the_order(bool assignedWithoutCountry)
    {
        var draft = await Signed();
        if (assignedWithoutCountry)
        {
            Assign("AZE", PreOrderWorld.Pharmacy);
        }

        W.Seats.Down = true;
        W.Managers.Down = true;

        Country(PreOrderWorld.Pharmacy, "AZ");                                        // the country rule itself still runs
        Assert.Equal((400, PreOrderErrors.PharmacyInvalid), Refusal(await Submit(draft)));
        Country(PreOrderWorld.Pharmacy, "TR");
        var sent = Ok(await Submit(draft));
        Assert.Equal(PreOrderStatuses.PendingApproval, sent.Status);
        Assert.Contains(sent.Events, e => e.Type == PreOrderEventTypes.ApproverUnresolved);
    }

    [Theory]
    [InlineData("TUR")]
    [InlineData("")]
    public async Task S2_a_stored_country_that_is_not_recognized_leaves_the_submission_at_503(string stored)
    {
        var draft = await Signed();
        W.Orders.Store.Single(o => o.Id == draft).CountryCode = stored;
        W.Seats.Down = true;

        Assert.Equal((503, PreOrderErrors.ContextUnavailable), Refusal(await Submit(draft)));
        Assert.Equal(PreOrderStatuses.Draft, W.Stored(draft).Status);
    }

    [Fact]
    public async Task S3_the_stored_country_replaces_neither_a_missing_seat_nor_an_unreadable_territory()
    {
        var draft = await Signed();
        W.Seats.Remove(PreOrderWorld.Rep);
        Assert.Equal((422, PreOrderErrors.NoSeat), Refusal(await Submit(draft)));

        W.Seats.Down = true;
        _s.TerritoryDown = true;
        Assert.Equal((503, PreOrderErrors.ContextUnavailable), Refusal(await Submit(draft)));
        Assert.Equal(PreOrderStatuses.Draft, W.Stored(draft).Status);
    }

    [Fact]
    public async Task S4_a_submission_does_not_add_the_company_s_country_to_the_territory_s()
    {
        Assign("AZ", AzPharmacy);                                                     // a TR company's rep who sells in AZ
        Email(AzDepot);
        var draft = Ok(await Create(AzPharmacy, AzDepot)).Id;
        await Sign(draft);
        Country(AzDepot, "TR");

        Assert.Equal((400, PreOrderErrors.DepotInvalid), Refusal(await Submit(draft)));
        Assert.Equal(PreOrderStatuses.Draft, W.Stored(draft).Status);
    }

    // ── AC-11 / AC-25: the depot picker ──────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task D1_scope_all_lists_every_depot_of_the_country_with_the_linked_ones_marked_and_without_it_today_s_rule_runs_in_the_country()
    {
        Email(AzDepot);
        _s.Link(PreOrderWorld.Pharmacy, PreOrderWorld.Depot);

        var all = Ok(await Depots(PreOrderWorld.Pharmacy, "all"));
        Assert.Equal((PreOrderDepotPickerSources.All, 2L), (all.Source, all.TotalCount));
        Assert.Equal(new[] { (PreOrderWorld.DepotNoEmail, false, "TR"), (PreOrderWorld.Depot, true, "TR") }, all.Items.Select(i => (i.AccountId, i.Linked, i.CountryCode!)));
        Assert.Equal(new[] { "TR" }, all.Countries);

        var today = Ok(await Depots(PreOrderWorld.Pharmacy));
        Assert.Equal((PreOrderDepotPickerSources.Linked, PreOrderWorld.Depot, true), (today.Source, Assert.Single(today.Items).AccountId, today.Items[0].Linked));
        var type = Ok(await Depots(PreOrderWorld.Pharmacy2));
        Assert.Equal((PreOrderDepotPickerSources.Type, 2L), (type.Source, type.TotalCount));
        Assert.DoesNotContain(type.Items, i => i.Linked);
        Assert.DoesNotContain(Ok(await Depots(scope: "all")).Items, i => i.Linked);    // no pharmacy → nothing to be linked to
    }

    [Fact]
    public async Task D2_a_linked_depot_of_another_country_is_not_listed_and_the_country_s_depots_come_instead()
    {
        _s.Link(PreOrderWorld.Pharmacy, AzDepot);

        var depots = Ok(await Depots(PreOrderWorld.Pharmacy));
        Assert.Equal((PreOrderDepotPickerSources.Type, 2L), (depots.Source, depots.TotalCount));
        Assert.DoesNotContain(depots.Items, i => i.AccountId == AzDepot || i.Linked);
        Assert.DoesNotContain(Ok(await Depots(PreOrderWorld.Pharmacy, "all")).Items, i => i.AccountId == AzDepot || i.Linked);

        _s.Link(PreOrderWorld.Pharmacy, PreOrderWorld.DepotNoEmail);                   // beside a link at home: only that one
        var beside = Ok(await Depots(PreOrderWorld.Pharmacy));
        Assert.Equal((PreOrderDepotPickerSources.Linked, PreOrderWorld.DepotNoEmail), (beside.Source, Assert.Single(beside.Items).AccountId));
    }

    [Theory]
    [InlineData("ALL")]
    [InlineData("linked")]
    public async Task D3_another_scope_is_refused(string scope)
        => Assert.Equal((400, PreOrderErrors.PickerQueryInvalid), Refusal(await Depots(PreOrderWorld.Pharmacy, scope)));

    // ── AC-30: the pharmacy picker (the Mongo twin below) ────────────────────────────────────────────────────────

    [Fact]
    public async Task H1_a_pharmacy_of_another_country_inside_the_territory_is_not_offered()
    {
        Assign("TR", PreOrderWorld.Pharmacy, AzPharmacy);

        var picker = Ok(await Pharmacies());
        Assert.Equal((MyTerritoryStatuses.Assigned, 1L), (picker.TerritoryStatus, picker.TotalCount));
        Assert.Equal(PreOrderWorld.Pharmacy, Assert.Single(picker.Items).AccountId);
    }

    // ── AC-31 / AC-37: the order ─────────────────────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData("create")]
    [InlineData("update")]
    [InlineData("copy")]
    [InlineData("submit")]
    [InlineData("preview")]
    [InlineData("depot-picker")]
    public async Task O1_another_country_s_pharmacy_gets_the_answer_of_a_missing_one_and_nothing_is_written(string at)
    {
        var (foreign, missing) = await Twice(at, () =>
        {
            var id = Guid.NewGuid();
            Add(id, "Eczane", "pharmacy", "TR");
            return id;
        }, PreOrderWorld.Depot, isPharmacy: true, country: "AZ");

        Assert.Equal((400, PreOrderErrors.PharmacyInvalid), (foreign.Status, foreign.Code));
        Assert.Equal(missing, foreign);
    }

    [Theory]
    [InlineData("create", "AZ")]
    [InlineData("update", "AZ")]
    [InlineData("copy", "AZ")]
    [InlineData("submit", "AZ")]
    [InlineData("create", null)]
    [InlineData("create", "")]
    [InlineData("create", "AZE")]
    [InlineData("create", "Tr")]
    [InlineData("create", " TR")]
    [InlineData("submit", null)]
    [InlineData("submit", "Tr")]
    [InlineData("context", "AZ")]
    [InlineData("context", null)]
    [InlineData("context", "Tr")]
    [InlineData("preview", "AZ")]
    [InlineData("preview", null)]
    [InlineData("preview", "Tr")]
    [InlineData("sign", "AZ")]
    [InlineData("sign", null)]
    public async Task O2_a_depot_of_another_country_or_of_none_gets_the_answer_of_a_missing_one_and_nothing_is_written(string at, string? country)
    {
        var (foreign, missing) = await Twice(at, () =>
        {
            var id = Guid.NewGuid();
            Add(id, "Depo", "distributor", "TR");
            Email(id);
            return id;
        }, PreOrderWorld.Pharmacy, isPharmacy: false, country);

        Assert.Equal((400, PreOrderErrors.DepotInvalid), (foreign.Status, foreign.Code));
        Assert.Equal(missing, foreign);
    }

    /// <summary>The same call twice: on an account that is of <paramref name="country"/> now, and on one that is deleted.</summary>
    private async Task<(Answer Foreign, Answer Missing)> Twice(string at, Func<Guid> account, Guid other, bool isPharmacy, string? country)
    {
        async Task<Answer> Run(Action<AccountRow> becomes)
        {
            var id = account();
            var (pharmacy, depot) = isPharmacy ? (id, other) : (other, id);
            Guid order = default;
            switch (at)
            {
                case "update": order = (await Draft()).Id; break;
                case "submit": order = Ok(await Create(pharmacy, depot)).Id; await Sign(order); break;
                case "sign": order = await SignedBeforeFu02(pharmacy, depot); break;
                case "copy":
                    order = (await Pending(input: Input(depot, pharmacy))).Id;
                    Ok(await Decide(order, PreOrderDecisions.Reject, "no"));                      // only a rejected / cancelled order is copied
                    break;
            }

            becomes(W.Accounts.Items.Single(a => a.Id == id));
            var before = (JsonSerializer.Serialize(W.Orders.Store), W.Evidence.Stored.Count);
            Answer answer = at switch
            {
                "create" => new(await Create(pharmacy, depot)),
                "update" => new(await Update(order, pharmacy, depot)),
                "copy" => new(await W.Send(new CopyPreOrderCommand(order), PreOrderWorld.Rep)),
                "submit" => new(await Submit(order)),
                "preview" => new(await Preview(pharmacy, depot)),
                "context" => new(await Context(depot)),
                "sign" => new(await SignAgain(order)),
                "depot-picker" => new(await Depots(pharmacy)),
                _ => throw new ArgumentOutOfRangeException(nameof(at))
            };
            Assert.Equal(before, (JsonSerializer.Serialize(W.Orders.Store), W.Evidence.Stored.Count));
            return answer;
        }

        return (await Run(a => a.CountryRef = country), await Run(a => a.IsDeleted = true));
    }

    private sealed record Answer(int Status, string Code, string Body)
    {
        public Answer(Response<PreOrderDto> r) : this(r.StatusCode, First(r), JsonSerializer.Serialize(r)) { }
        public Answer(Response<PreOrderPreviewDto> r) : this(r.StatusCode, First(r), JsonSerializer.Serialize(r)) { }
        public Answer(Response<PreOrderContextDto> r) : this(r.StatusCode, First(r), JsonSerializer.Serialize(r)) { }
        public Answer(Response<PreOrderDepotPickerDto> r) : this(r.StatusCode, First(r), JsonSerializer.Serialize(r)) { }

        private static string First<T>(Response<T> r) => r.Errors?.FirstOrDefault() ?? string.Empty;
    }

    [Fact]
    public async Task O3_a_draft_whose_pharmacy_is_elsewhere_now_is_read_and_discarded_but_not_edited_or_sent()
    {
        var draft = await Signed();
        Country(PreOrderWorld.Pharmacy, "AZ");

        Assert.Equal((400, PreOrderErrors.PharmacyInvalid), Refusal(await Update(draft, PreOrderWorld.Pharmacy, PreOrderWorld.Depot)));
        Assert.Equal((400, PreOrderErrors.PharmacyInvalid), Refusal(await Submit(draft)));
        Assert.Equal("Eczane Şifa", Ok(await W.Send(new GetPreOrderByIdQuery(draft), PreOrderWorld.Rep)).Pharmacy.Name);
        Assert.Equal(PreOrderStatuses.Cancelled, Ok(await W.Send(new DiscardPreOrderCommand(draft, new PreOrderVersionInput()), PreOrderWorld.Rep)).Status);
    }

    [Fact]
    public async Task O4_a_sent_order_of_another_country_is_seen_approved_and_transmitted_and_only_its_copy_is_refused()
    {
        var pending = await Pending();
        var refused = await Pending();
        Country(PreOrderWorld.Pharmacy, "AZ");
        Country(PreOrderWorld.Depot, "AZ");

        Assert.Equal(PreOrderStatuses.Transmitted, Ok(await Decide(pending.Id, PreOrderDecisions.Approve)).Status);
        Assert.Equal(PreOrderStatuses.Rejected, Ok(await Decide(refused.Id, PreOrderDecisions.Reject, "no")).Status);
        Assert.Equal((400, PreOrderErrors.PharmacyInvalid), Refusal(await W.Send(new CopyPreOrderCommand(refused.Id), PreOrderWorld.Rep)));
    }

    // ── AC-32: no key widens it ──────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task K1_the_read_all_keys_widen_neither_the_pickers_nor_the_order_but_an_existing_order_stays_visible()
    {
        string[] keys = [.. PreOrderWorld.RepKeys, PreOrderPermissions.ReadAll, "crm.account.read-all"];
        var existing = await Pending();
        Country(PreOrderWorld.Pharmacy, "AZ");

        Assert.Equal((400, PreOrderErrors.PharmacyInvalid),
            Refusal(await W.Send(new CreatePreOrderCommand(Input(PreOrderWorld.Depot, AzPharmacy)), PreOrderWorld.OtherRep, keys)));
        Assert.Equal((400, PreOrderErrors.DepotInvalid),
            Refusal(await W.Send(new CreatePreOrderCommand(Input(AzDepot, PreOrderWorld.Pharmacy2)), PreOrderWorld.OtherRep, keys)));
        Assert.Equal((400, PreOrderErrors.PharmacyInvalid),
            Refusal(await W.Send(new PreviewPreOrderQuery(new PreOrderPreviewInput(AzPharmacy, [Line("TUT")])), PreOrderWorld.OtherRep, keys)));
        Assert.Equal((400, PreOrderErrors.DepotInvalid),
            Refusal(await W.Send(new PreviewPreOrderQuery(new PreOrderPreviewInput(null, [Line("TUT")], AzDepot)), PreOrderWorld.OtherRep, keys)));
        Assert.Equal((400, PreOrderErrors.DepotInvalid), Refusal(await W.Send(new GetPreOrderContextQuery(AzDepot), PreOrderWorld.OtherRep, keys)));
        Assert.Equal(PreOrderWorld.Pharmacy2, Assert.Single(Ok(await W.Send(new GetPreOrderPharmacyPickerQuery(), PreOrderWorld.OtherRep, keys)).Items).AccountId);
        Assert.Equal(existing.Id, Ok(await W.Send(new GetPreOrderByIdQuery(existing.Id), PreOrderWorld.OtherRep, keys)).Id);
    }

    // ── AC-33: a pharmacy without a recognized country ───────────────────────────────────────────────────────────

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("AZE")]
    [InlineData("Tr")]
    [InlineData("Az")]
    [InlineData(" TR")]
    public async Task U1_a_pharmacy_without_a_recognized_country_is_offered_and_ordered_only_inside_the_territory(string? country)
    {
        Country(PreOrderWorld.Pharmacy, country);
        Country(PreOrderWorld.Pharmacy2, country);
        Assign("TR", PreOrderWorld.Pharmacy);

        Assert.Equal(PreOrderWorld.Pharmacy, Assert.Single(Ok(await Pharmacies()).Items).AccountId);
        var created = Ok(await Create(PreOrderWorld.Pharmacy, PreOrderWorld.Depot));
        Assert.Equal(string.IsNullOrEmpty(country) ? null : country, created.Pharmacy.CountryCode); // as the account carries it, a blank one is none
        var order = created.Id;
        await Sign(order);
        Assert.Equal(200, (await Preview(PreOrderWorld.Pharmacy)).StatusCode);
        Assert.Equal(200, (await Depots(PreOrderWorld.Pharmacy)).StatusCode);
        Ok(await Submit(order));

        var refused = (400, PreOrderErrors.PharmacyInvalid);
        Assert.Equal(refused, Refusal(await Create(PreOrderWorld.Pharmacy2, PreOrderWorld.Depot)));
        Assert.Equal(refused, Refusal(await Preview(PreOrderWorld.Pharmacy2)));
        Assert.Equal(refused, Refusal(await Depots(PreOrderWorld.Pharmacy2)));

        // a rep without an assignment has no territory it could be inside of
        Assert.Empty(Ok(await W.Send(new GetPreOrderPharmacyPickerQuery(), PreOrderWorld.OtherRep)).Items);
        Assert.Equal(refused, Refusal(await W.Send(new CreatePreOrderCommand(Input(PreOrderWorld.Depot, PreOrderWorld.Pharmacy)), PreOrderWorld.OtherRep)));
    }

    // ── AC-41: the context, the preview and the signature of an old draft (DL-1's depot under DL-3's rule) ─────────

    [Fact]
    public async Task A1_context_and_preview_take_the_depots_of_the_rep_s_territories_and_not_the_company_s()
    {
        Assign("AZ", AzPharmacy);                                                     // a TR company's rep who sells in AZ

        Assert.Equal(AzDepot, Ok(await Context(AzDepot)).Distributor!.AccountId);
        Assert.Equal(AzDepot, Ok(await Preview(AzPharmacy, AzDepot)).Distributor!.AccountId);
        Assert.Equal((400, PreOrderErrors.DepotInvalid), Refusal(await Context(PreOrderWorld.Depot)));
        Assert.Equal((400, PreOrderErrors.DepotInvalid), Refusal(await Preview(AzPharmacy, PreOrderWorld.Depot)));

        W.Accounts.Items.Single(a => a.Id == AzDepot).ParentAccountId = PreOrderWorld.Depot; // the depot's country counts, not its distributor's
        Assert.Equal(PreOrderWorld.Depot, Ok(await Context(AzDepot)).Distributor!.AccountId);
        Assert.Equal(PreOrderWorld.Depot, Ok(await Preview(AzPharmacy, AzDepot)).Distributor!.AccountId);
    }

    /// <summary>A draft from before FU02 reads its depot at the signature: the countries must be readable there too.</summary>
    [Fact]
    public async Task A2_an_old_draft_is_not_signed_while_the_rep_s_countries_cannot_be_read()
    {
        var draft = await SignedBeforeFu02(PreOrderWorld.Pharmacy, PreOrderWorld.Depot);
        var (before, images) = (JsonSerializer.Serialize(W.Orders.Store), W.Evidence.Stored.Count);
        foreach (var platform in new[] { true, false })
        {
            W.Seats.Down = platform;
            _s.TerritoryDown = !platform;
            Assert.Equal((503, PreOrderErrors.ContextUnavailable), Refusal(await SignAgain(draft)));
            Assert.Equal((before, images), (JsonSerializer.Serialize(W.Orders.Store), W.Evidence.Stored.Count));
        }

        _s.TerritoryDown = false;
        Assert.Equal(PreOrderWorld.Depot, Ok(await SignAgain(draft)).Distributor!.AccountId);
    }

    /// <summary>A draft that has its distributor reads no depot at the signature, as today: the submission refuses the depot.</summary>
    [Fact]
    public async Task A3_a_draft_with_its_distributor_is_signed_without_a_read_and_the_submission_refuses_the_depot()
    {
        var draft = (await Draft()).Id;
        Country(PreOrderWorld.Depot, "AZ");

        Assert.NotNull(Ok(await SignAgain(draft)).Signature);
        Assert.Equal((400, PreOrderErrors.DepotInvalid), Refusal(await Submit(draft)));
        Assert.NotNull(W.Stored(draft).Signature);
    }

    /// <summary>R2-1 — "Cancel and open a new order" on a sent order whose depot is in another country now: the form's production
    /// script asks, the PRODUCTION preview answers. Refused → nothing is cancelled before the user is asked.</summary>
    [Fact]
    public async Task A4_the_way_out_of_a_sent_order_with_a_foreign_depot_asks_the_real_preview_and_cancels_nothing()
    {
        var pending = await Pending();
        var sent = Ok(await Decide(pending.Id, PreOrderDecisions.Approve));
        Assert.Equal(PreOrderStatuses.Transmitted, sent.Status);
        var shown = JsonSerializer.Serialize(Ok(await W.Send(new GetPreOrderByIdQuery(sent.Id), PreOrderWorld.Rep)), Web);

        // what the page sends, asked once with a preview that does not answer
        var question = WayOut(shown, 503, "{\"errors\":[\"pre_order_context_unavailable\"]}");
        Assert.Equal(["POST /preview"], Calls(question));
        var input = question.GetProperty("calls")[0].GetProperty("body").Deserialize<PreOrderPreviewInput>(Web)!;
        Assert.Equal((PreOrderWorld.Pharmacy, PreOrderWorld.Depot), (input.PharmacyAccountId, input.DepotAccountId));

        async Task<JsonElement> Click()
        {
            var answer = await W.Send(new PreviewPreOrderQuery(input), PreOrderWorld.Rep);
            return WayOut(shown, answer.StatusCode, JsonSerializer.Serialize(answer, Web));
        }

        Country(PreOrderWorld.Depot, "AZ");
        var refused = await Click();
        Assert.Equal(["POST /preview"], Calls(refused));                              // no cancellation, no copy
        Assert.Equal("DEPOT GONE ONLY CANCEL?", Assert.Single(refused.GetProperty("asked").EnumerateArray()).GetString());

        Country(PreOrderWorld.Depot, "TR");
        var opened = await Click();
        Assert.Equal(["POST /preview", $"POST /orders/{sent.Id:D}/cancel", $"POST /orders/{sent.Id:D}/copy"], Calls(opened));
        Assert.Empty(opened.GetProperty("asked").EnumerateArray());
    }

    private static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web);

    private static string[] Calls(JsonElement page)
        => page.GetProperty("calls").EnumerateArray().Select(c => c.GetProperty("method").GetString() + " " + c.GetProperty("url").GetString()).ToArray();

    /// <summary>The order form's production scripts in Node (the Web project's own harness): the order is on the screen, the button
    /// is pressed, a reason is given and the question — if any — is answered "no".</summary>
    private static JsonElement WayOut(string order, int status, string body)
    {
        var harness = JsonSerializer.Serialize(Path.Combine(MongoScript.RepositoryRoot(), "frontend", "Diten.Web", "tests", "pre-order-form-harness.js"));
        var file = Path.Combine(Path.GetTempPath(), $"fu02-wayout-{Guid.NewGuid():N}.js");
        File.WriteAllText(file, $$"""
            const { open } = require({{harness}});
            (async () => {
              const order = {{order}};
              const page = await open(order, { 'data-order-id': order.id });
              await page.settle();                                  // the page's own first preview is over
              Object.assign(page.crm, { preview: { status: {{status}}, body: {{body}} }, reason: 'why', confirms: false });
              page.calls.length = 0;
              await page.click('po-lock-action');
              await new Promise((r) => setTimeout(r, 20));
              process.stdout.write(JSON.stringify({ calls: page.calls, asked: page.asked }));
              process.exit(0);
            })().catch((e) => { console.error(e); process.exit(1); });
            """);
        try
        {
            var start = new ProcessStartInfo("node")
            {
                UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true, RedirectStandardError = true,
                StandardOutputEncoding = System.Text.Encoding.UTF8, StandardErrorEncoding = System.Text.Encoding.UTF8
            };
            start.ArgumentList.Add(file);
            using var process = Process.Start(start) ?? throw new InvalidOperationException("node did not start.");
            var error = process.StandardError.ReadToEndAsync();
            var output = process.StandardOutput.ReadToEnd();
            process.WaitForExit();
            Assert.True(process.ExitCode == 0, output + error.GetAwaiter().GetResult());
            return JsonDocument.Parse(output).RootElement;
        }
        finally
        {
            File.Delete(file);
        }
    }

    // ── the steps ────────────────────────────────────────────────────────────────────────────────────────────────

    private static (int, string) Refusal<T>(Response<T> r) => (r.StatusCode, Code(r));

    private TerritoryResourceAssignment Assign(string? country, params Guid[] accounts)
        => _s.AssignRep(PreOrderWorld.Rep, _s.Territory(country), W.Clock.Now, accounts);

    private void Country(Guid account, string? country) => W.Accounts.Items.Single(a => a.Id == account).CountryRef = country;

    private void Email(Guid account) => W.Accounts.Items.Single(a => a.Id == account).ResponsiblePersonEmail = "siparis@depo.test";

    private Task<Response<PreOrderPharmacyPickerDto>> Pharmacies() => W.Send(new GetPreOrderPharmacyPickerQuery(), PreOrderWorld.Rep);

    private Task<Response<PreOrderDepotPickerDto>> Depots(Guid? pharmacy = null, string? scope = null)
        => W.Send(new GetPreOrderDepotPickerQuery(pharmacy, Scope: scope), PreOrderWorld.Rep);

    private Task<Response<PreOrderDto>> Create(Guid pharmacy, Guid depot) => W.Send(new CreatePreOrderCommand(Input(depot, pharmacy)), PreOrderWorld.Rep);

    private Task<Response<PreOrderDto>> Update(Guid id, Guid pharmacy, Guid depot) => W.Send(new UpdatePreOrderCommand(id, Input(depot, pharmacy)), PreOrderWorld.Rep);

    private Task<Response<PreOrderPreviewDto>> Preview(Guid? pharmacy, Guid? depot = null)
        => W.Send(new PreviewPreOrderQuery(new PreOrderPreviewInput(pharmacy, [Line("TUT")], depot)), PreOrderWorld.Rep);

    private Task<Response<PreOrderContextDto>> Context(Guid? depot) => W.Send(new GetPreOrderContextQuery(depot), PreOrderWorld.Rep);

    private Task<Response<PreOrderDto>> SignAgain(Guid id)
        => W.Send(new CapturePreOrderSignatureCommand(id, new PreOrderSignatureInput("Ecz. Ali Veli", Png, "image/png", W.Stored(id).Version)), PreOrderWorld.Rep);

    /// <summary>A signed draft from before FU02: its depot is there, its distributor is not.</summary>
    private async Task<Guid> SignedBeforeFu02(Guid pharmacy, Guid depot)
    {
        var id = Ok(await Create(pharmacy, depot)).Id;
        await Sign(id);
        W.Orders.Store.Single(o => o.Id == id).Distributor = null;
        return id;
    }

    private async Task<Guid> Signed()
    {
        var draft = await Draft();
        await Sign(draft.Id);
        return draft.Id;
    }

    private void Add(Guid id, string name, string type, string? country)
        => W.Accounts.Items.Add(new AccountRow
        {
            Id = id, TenantId = PreOrderWorld.Tenant, AccountName = name, AccountCode = "ACC-" + id.ToString("N")[^6..], AccountType = type, CountryRef = country,
            Status = "active"
        });
}

/// <summary>
/// The real CRM host (JWT, policies, MVC) with the real Mongo stores of a test-owned mongod for the pickers. Two seams beside
/// <see cref="Fu01ApiFactory"/>'s: every user sits in one company (the Platform seat) and that company's MDM record.
/// </summary>
public sealed class PreOrderPickerApiHost : IDisposable
{
    private readonly Fu01ApiFactory _inner = new();
    private readonly WebApplicationFactory<Program> _host;

    public PreOrderPickerApiHost()
    {
        _host = _inner.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
        {
            services.AddSingleton<IOrganizationSeatReader>(new EverySeat());
            var mdm = new FakePreOrderMdm();
            mdm.LegalEntities[PreOrderWorld.LeTr] = new PreOrderLegalEntity(PreOrderWorld.LeTr, "GM-TR", "Grand Medical TR", "TR", "TRY");
            services.AddSingleton<IPreOrderMdmDirectory>(mdm);
        }));
        Database = _host.Services.CreateScope().ServiceProvider.GetRequiredService<IMongoDatabase>();
        _inner.Accounts = new AccountRepository(Database);
    }

    public IMongoDatabase Database { get; }

    public IServiceProvider Services => _host.Services;

    public string Token(Guid tenant, params string[] permissions) => _inner.Token(tenant, permissions);

    public async Task<HttpResponseMessage> SendAsync(HttpMethod method, string url, string token, Guid tenant)
    {
        using var client = _host.CreateClient();
        using var request = new HttpRequestMessage(method, url);
        request.Headers.Authorization = new("Bearer", token);
        request.Headers.Add("X-Tenant-Id", tenant.ToString());
        var response = await client.SendAsync(request);
        await response.Content.LoadIntoBufferAsync();
        return response;
    }

    public void Dispose()
    {
        _host.Dispose();
        _inner.Dispose();
    }

    private sealed class EverySeat : IOrganizationSeatReader
    {
        public Task<OrganizationSeatResult> GetAsync(string userId, CancellationToken cancellationToken)
            => Task.FromResult(new OrganizationSeatResult(true, new OrganizationSeat(Guid.NewGuid(), "REP", null, null, PreOrderWorld.LeTr, DateTimeOffset.UnixEpoch)));

        public Task<OrganizationSeatBulkResult> LookupAsync(IReadOnlyCollection<string> userIds, CancellationToken cancellationToken) => throw new NotSupportedException();
    }
}

/// <summary>MOD-0168-FU02 DL-3 — the pickers' production queries on Mongo, through the endpoint: AC-11, AC-26, AC-30, AC-33, F-31.</summary>
[Collection(nameof(Fu01ApiCollection))]
public sealed class PreOrderFu02RepCountryMongoTests : IClassFixture<PreOrderPickerApiHost>
{
    private const string Pharmacies = "/api/commercial/pre-orders/pickers/pharmacies";
    private const string Depots = "/api/commercial/pre-orders/pickers/depots";
    private static readonly string?[] Unrecognized = [null, "", "AZE", "Az", "Tr", " TR", "TR "];

    private readonly PreOrderPickerApiHost _host;
    private readonly Guid _tenant = Guid.NewGuid();
    private readonly string _token;
    private readonly string _rep;

    public PreOrderFu02RepCountryMongoTests(PreOrderPickerApiHost host)
    {
        _host = host;
        _token = host.Token(_tenant, PreOrderPermissions.Create);
        _rep = new JsonWebToken(_token).Subject;
    }

    [Fact]
    public async Task M1_a_depot_without_a_recognized_country_or_of_another_one_is_never_listed()
    {
        await Account("Depo TR", "distributor", "TR");
        await Account("Depo tr", "wholesaler", "tr");
        await Account("Depo AZ", "distributor", "AZ");
        foreach (var country in Unrecognized)
        {
            await Account($"Depo [{country ?? "null"}]", "distributor", country);
        }

        foreach (var url in new[] { Depots, Depots + "?scope=all", Depots + "?scope=" })
        {
            var data = await Data(url);
            Assert.Equal(new[] { "Depo TR", "Depo tr" }, Names(data));
            Assert.Equal(2, data.GetProperty("totalCount").GetInt32());
            Assert.Equal(new[] { "TR" }, data.GetProperty("countries").EnumerateArray().Select(c => c.GetString()));
            Assert.All(data.GetProperty("items").EnumerateArray(), i => Assert.Equal(("TR", false), (i.GetProperty("countryCode").GetString(), i.GetProperty("linked").GetBoolean())));
        }

        Assert.Equal("all", (await Data(Depots + "?scope=all")).GetProperty("source").GetString());
        var refused = await _host.SendAsync(HttpMethod.Get, Depots + "?scope=x", _token, _tenant);
        Assert.Equal(HttpStatusCode.BadRequest, refused.StatusCode);
        Assert.Contains(PreOrderErrors.PickerQueryInvalid, await refused.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task M2_a_user_without_an_assignment_gets_only_the_company_s_country_s_pharmacies()
    {
        await Account("Eczane TR", "pharmacy", "TR");
        await Account("Eczane AZ", "pharmacy", "AZ");
        await Account("Eczane ülkesiz", "pharmacy", null);

        var data = await Data(Pharmacies);
        Assert.Equal("unassigned", data.GetProperty("territoryStatus").GetString());
        Assert.Equal(new[] { "Eczane TR" }, Names(data));
    }

    [Fact]
    public async Task M3_an_assigned_rep_gets_the_territory_s_pharmacies_of_its_country_and_those_without_a_recognized_one()
    {
        var covered = new List<Guid> { await Account("Eczane AZ", "pharmacy", "AZ"), await Account("Eczane TR", "pharmacy", "TR") };
        foreach (var country in Unrecognized)
        {
            covered.Add(await Account($"Eczane x[{country ?? "null"}]", "pharmacy", country));
        }

        await Account("Eczane TR dışarıda", "pharmacy", "TR");
        await Account("Eczane x dışarıda", "pharmacy", null);
        await Assign("TR", covered);

        var data = await Data(Pharmacies);
        Assert.Equal("assigned", data.GetProperty("territoryStatus").GetString());
        Assert.Equal(new[] { "Eczane TR" }.Concat(Unrecognized.Select(c => $"Eczane x[{c ?? "null"}]")).Order(StringComparer.Ordinal), Names(data).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task M4_a_rep_of_two_countries_gets_the_pharmacies_of_both_and_of_no_third()
    {
        await Assign("TR", [await Account("Eczane TR", "pharmacy", "TR"), await Account("Eczane KG", "pharmacy", "KG")]);
        await Assign("AZ", [await Account("Eczane AZ", "pharmacy", "AZ")]);

        Assert.Equal(new[] { "Eczane AZ", "Eczane TR" }, Names(await Data(Pharmacies)));
    }

    [Fact]
    public async Task M5_an_empty_country_set_reads_no_account()
    {
        await Account("Eczane TR", "pharmacy", "TR");
        var ghost = await Account("Eczane ülkesiz", "pharmacy", null);
        await Account("Depo TR", "distributor", "TR");
        var accounts = new AccountRepository(_host.Database);

        foreach (var filter in new[] { PreOrderCountryRule.PharmacyRows([], true), PreOrderCountryRule.PharmacyRows([], false), PreOrderCountryRule.DepotRows([]) })
        {
            var (items, total, _) = await accounts.ListAsync(_tenant, null, 1, 25, null, null, null, null, null, null, filter, default);
            var (inside, _, _) = await accounts.ListAsync(_tenant, null, 1, 25, null, null, null, null, [ghost], null, filter, default);
            Assert.Equal((0, 0L, 0), (items.Count, total, inside.Count));
        }
    }

    private static string?[] Names(JsonElement picker) => picker.GetProperty("items").EnumerateArray().Select(i => i.GetProperty("name").GetString()).ToArray();

    private async Task<JsonElement> Data(string url)
    {
        var response = await _host.SendAsync(HttpMethod.Get, url, _token, _tenant);
        Assert.True(response.StatusCode == HttpStatusCode.OK, await response.Content.ReadAsStringAsync());
        return JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement.GetProperty("data").Clone();
    }

    private async Task<Guid> Account(string name, string type, string? country)
    {
        var account = new AccountRow { TenantId = _tenant, AccountName = name, AccountCode = "ACC-" + Guid.NewGuid().ToString("N")[..8], AccountType = type, CountryRef = country, Status = "active" };
        await new AccountRepository(_host.Database).InsertAsync(account, default);
        return account.Id;
    }

    /// <summary>The caller on a new territory of <paramref name="country"/>, through the production stores.</summary>
    private async Task Assign(string country, IReadOnlyCollection<Guid> accounts)
    {
        using var scope = _host.Services.CreateScope();
        var from = DateTimeOffset.UtcNow.AddMonths(-1);
        var model = new TerritoryModel { TenantId = _tenant, ModelCode = "M-" + country, Name = country, CountryScope = country, Status = "active", EffectiveFrom = from };
        var node = new TerritoryNode { TenantId = _tenant, ModelId = model.Id, TerritoryCode = "N-" + country, Name = country, Status = "active", EffectiveFrom = from };
        await scope.ServiceProvider.GetRequiredService<ITerritoryModelRepository>().InsertAsync(model, default);
        await scope.ServiceProvider.GetRequiredService<ITerritoryNodeRepository>().InsertAsync(node, default);
        await scope.ServiceProvider.GetRequiredService<ITerritoryResourceAssignmentRepository>().InsertAsync(new TerritoryResourceAssignment
        {
            TenantId = _tenant, ModelId = model.Id, TerritoryId = node.Id, Resource = new TerritoryResourceRef { ResourceId = _rep, ResourceType = "user" },
            CoverageScope = TerritoryCoverageScopes.ExactTerritory, Status = "active", ValidFrom = from
        }, default);
        await scope.ServiceProvider.GetRequiredService<IAccountTerritoryAssignmentRepository>().InsertManyAsync(accounts.Select(a => new AccountTerritoryAssignment
        {
            TenantId = _tenant, AccountId = a, TerritoryModelId = model.Id, TerritoryNodeId = node.Id, AssignmentStatus = "active", EffectiveFrom = from
        }).ToList(), default);
    }
}
