using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Diten.CrmService.Api.Controllers.Commercial;
using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Features.Commercial.PreOrders;
using Diten.CrmService.Application.Features.Commercial.PreOrders.Commands;
using Diten.CrmService.Application.Features.Commercial.PreOrders.Queries;
using Diten.CrmService.Application.Features.Commercial.Sellers;
using Diten.CrmService.Application.Tests.Commercial.Pricing;
using Diten.CrmService.Domain.Entities;
using Diten.CrmService.Domain.Entities.Commercial;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Xunit;
using AccountRow = Diten.CrmService.Domain.Entities.Account;

namespace Diten.CrmService.Application.Tests.Commercial.PreOrders;

/// <summary>MOD-0168-FU02 DL-1 — the distributor is the selling party of a pre-order, on the production handlers and pipeline with
/// the stores in memory: AC-1…AC-3, AC-17, AC-28, AC-29, AC-34. The real Mongo part is <see cref="PreOrderFu02DistributorMongoTests"/>.</summary>
public sealed class PreOrderFu02DistributorTests : PreOrderTestBase
{
    private static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web);
    private int _code;

    private AccountRow Account(string name, Guid? parent = null, string type = "distributor", string? country = "TR")
    {
        var account = new AccountRow
        {
            Id = Guid.NewGuid(), TenantId = PreOrderWorld.Tenant, AccountName = name, AccountCode = $"FU02-{++_code:D3}", AccountType = type,
            ParentAccountId = parent, CountryRef = country, AddressLine = name + " Cad. 5", ResponsiblePersonEmail = "depo@fu02.test", Status = "active"
        };
        W.Accounts.Items.Add(account);
        return account;
    }

    private AccountRow Of(Guid id) => W.Accounts.Items.Single(a => a.Id == id);

    private void Link(Guid sub, Guid main, DateTimeOffset? to = null) => W.Relationships.Items.Add(new AccountRelationship
    {
        TenantId = PreOrderWorld.Tenant, SourceAccountId = sub, TargetAccountId = main, RelationshipType = SellerResolver.SubDistributorRelationship,
        Status = "active", ValidTo = to
    });

    private async Task<PreOrderDistributor?> ContextOf(Guid? depot) => Ok(await W.Send(new GetPreOrderContextQuery(depot), PreOrderWorld.Rep)).Distributor;

    private async Task<PreOrderPreviewDto> PreviewOf(Guid? depot)
        => Ok(await W.Send(new PreviewPreOrderQuery(new PreOrderPreviewInput(PreOrderWorld.Pharmacy, [Line("TUT", 20, (10, 2), 5m)], depot)), PreOrderWorld.Rep));

    private static string Json(object? value) => JsonSerializer.Serialize(value);

    // ── AC-1: who sells ──────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC1_the_order_keeps_the_topmost_distributor_above_the_depot_and_the_depot_itself_without_one()
    {
        var top = Account("Ana Distribütör");
        var middle = Account("Bölge Distribütörü", top.Id, "wholesaler");
        var depot = Account("Kadıköy Depo", middle.Id);
        var deep = Account("Kadıköy Şube Depo", depot.Id);
        var underPharmacy = Account("Eczane Altı Depo", PreOrderWorld.Pharmacy);
        var closed = Account("Kapanan Distribütör");
        closed.IsDeleted = true;
        var underClosed = Account("Yetim Depo", closed.Id);
        var sub = Account("Alt Distribütör", top.Id);
        var underSub = Account("Alt Distribütör Depo", sub.Id);
        Link(sub.Id, top.Id);
        var former = Account("Eski Alt Distribütör", top.Id);
        Link(former.Id, top.Id, W.Clock.Now.AddDays(-1));

        foreach (var (asked, seller) in new[]
                 {
                     (Of(PreOrderWorld.Depot), Of(PreOrderWorld.Depot)), (top, top), (middle, top), (depot, top), (deep, top),
                     (underPharmacy, underPharmacy), (underClosed, underClosed), (sub, sub), (underSub, sub), (former, top)
                 })
        {
            var order = await Draft(input: Input(asked.Id));

            Assert.True(seller.Id == order.Distributor?.AccountId, $"{asked.AccountName}: {order.Distributor?.Name}");
            Assert.Equal((seller.AccountName, seller.AccountCode, seller.AddressLine), (order.Distributor!.Name, order.Distributor.AccountCode, order.Distributor.Address));
            Assert.Equal(asked.Id, order.Depot!.AccountId);                          // the depot is still the depot
            Assert.Equal(Json(order.Distributor), Json(W.Stored(order.Id).Distributor));
        }
    }

    [Fact]
    public async Task AC1_the_order_keeps_the_countries_of_its_parties_as_the_accounts_carry_them()
    {
        Of(PreOrderWorld.Pharmacy).CountryRef = "tr";
        var seller = Account("Ana Distribütör", country: "AZ");
        var depot = Account("Depo", seller.Id, country: "TR");
        var order = await Draft(input: Input(depot.Id));
        Assert.Equal(("tr", "TR", "AZ"), (order.Pharmacy.CountryCode, order.Depot!.CountryCode, order.Distributor!.CountryCode));

        seller.CountryRef = "";                                                       // a blank one is no country (a pharmacy's: U1; a depot always has one, S-CC)
        order = await Draft(input: Input(depot.Id));
        Assert.Equal(("tr", "TR", null), (order.Pharmacy.CountryCode, order.Depot!.CountryCode, order.Distributor!.CountryCode));
        await Sign(order.Id);
        depot.CountryRef = "tr";
        Assert.Equal("tr", Ok(await Submit(order.Id)).Depot!.CountryCode);           // the snapshot of the submission
    }

    [Fact]
    public async Task AC1_an_order_without_a_depot_has_no_distributor_and_parents_that_do_not_end_or_cannot_be_read_never_mean_the_depot_itself()
    {
        var none = await Draft(input: Input() with { DepotAccountId = null });
        Assert.Null(none.Distributor);

        var a = Account("A");
        var b = Account("B", a.Id);
        a.ParentAccountId = b.Id;
        var own = Account("Depo", Account("Ana").Id);
        var signed = await Draft(input: Input(own.Id));
        await Sign(signed.Id);
        foreach (var (depot, status, code) in new[] { (b.Id, 400, PreOrderErrors.DepotInvalid), (own.Id, 503, PreOrderErrors.ContextUnavailable) })
        {
            W.Relationships.Down = status == 503;
            var count = W.Orders.Store.Count;
            var created = await W.Send(new CreatePreOrderCommand(Input(depot)), PreOrderWorld.Rep);
            var updated = await W.Send(new UpdatePreOrderCommand(none.Id, Input(depot)));
            var context = await W.Send(new GetPreOrderContextQuery(depot));
            var preview = await W.Send(new PreviewPreOrderQuery(new PreOrderPreviewInput(null, [Line("TUT")], depot)));
            Assert.Equal((status, code), (created.StatusCode, Code(created)));
            Assert.Equal((status, code), (updated.StatusCode, Code(updated)));
            Assert.Equal((status, code), (context.StatusCode, Code(context)));
            Assert.Equal((status, code), (preview.StatusCode, Code(preview)));
            Assert.Equal(count, W.Orders.Store.Count);
        }

        var submitted = await Submit(signed.Id);
        Assert.Equal((503, PreOrderErrors.ContextUnavailable), (submitted.StatusCode, Code(submitted)));
        Assert.NotNull(W.Stored(signed.Id).Signature);                               // an unread parent is not a changed one
    }

    // ── AC-2 / AC-3: what does not change ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC2_the_seller_block_the_number_and_the_prefix_stay_our_company_s()
    {
        var alone = await Draft();
        var distributor = Account("Ana Distribütör");
        var order = await Draft(input: Input(Account("Depo", distributor.Id).Id));

        Assert.Equal(distributor.Id, order.Distributor!.AccountId);
        Assert.Equal(Json(alone.Seller), Json(order.Seller));
        Assert.Equal((PreOrderWorld.LeTr, "MG", "GM-TR", "Grand Medical TR"), (order.Seller.LegalEntityId, order.Seller.Prefix, order.Seller.Code, order.Seller.Name));
        Assert.Equal(("MG-ORD-000001", "MG-ORD-000002"), (alone.Code, order.Code));
        await Sign(order.Id);
        var sent = Ok(await Submit(order.Id));
        Assert.Equal((Json(alone.Seller), "MG-ORD-000002", "TR"), (Json(sent.Seller), sent.Code, sent.CountryCode));
    }

    [Fact]
    public async Task AC3_after_the_submission_a_renamed_or_moved_account_does_not_change_the_order_s_distributor()
    {
        var distributor = Account("Ana Distribütör");
        var depot = Account("Depo", distributor.Id);
        var pending = await Pending(input: Input(depot.Id));
        var kept = Json(pending.Distributor);
        Assert.Contains(distributor.Id.ToString("D"), kept);
        Assert.Equal(distributor.Id.ToString("D"), pending.Events.Single(e => e.Type == PreOrderEventTypes.Submitted).Payload["distributor"]);

        distributor.AccountName = "Yeni Unvan";
        distributor.CountryRef = "AZ";
        depot.ParentAccountId = Account("Başka Distribütör").Id;

        Assert.Equal(kept, Json(Ok(await W.Send(new GetPreOrderByIdQuery(pending.Id), PreOrderWorld.Rep)).Distributor));
        var approved = Ok(await Decide(pending.Id, PreOrderDecisions.Approve));
        Assert.Equal((PreOrderStatuses.Transmitted, kept), (approved.Status, Json(approved.Distributor)));
        Assert.Equal(kept, Json(W.Stored(pending.Id).Distributor));
    }

    [Fact]
    public async Task S21_the_history_names_the_distributor_by_its_account_id_only()
    {
        var first = Account("Birinci");
        var second = Account("İkinci");
        var draft = await Draft(input: Input(Account("Depo 1", first.Id).Id));
        Assert.Equal(first.Id.ToString("D"), draft.Events.Single(e => e.Type == PreOrderEventTypes.Created).Payload["distributor"]);

        var moved = Ok(await W.Send(new UpdatePreOrderCommand(draft.Id, Input(Account("Depo 2", second.Id).Id))));
        var payload = moved.Events.Single(e => e.Type == PreOrderEventTypes.Updated).Payload;
        Assert.Equal(new[] { "depot.new", "depot.old", "distributor.new", "distributor.old" }, payload.Keys.Order(StringComparer.Ordinal));
        Assert.Equal((first.Id.ToString("D"), second.Id.ToString("D")), (payload["distributor.old"], payload["distributor.new"]));
        Assert.DoesNotContain("Birinci", Json(moved.Events), StringComparison.Ordinal);
    }

    // ── AC-17: a client that does not know the new fields ────────────────────────────────────────────────────────

    [Fact]
    public async Task AC17_an_old_client_creates_edits_previews_copies_and_sends_as_before_and_its_retry_key_still_answers()
    {
        var lines = "\"lines\":[{\"skuId\":\"" + PricingWorld.Sku("TUT").ToString("D") + "\",\"quantity\":20,\"mf\":{\"buy\":10,\"free\":2},\"discountPct\":5}]";
        var body = "{\"pharmacyAccountId\":\"" + PreOrderWorld.Pharmacy.ToString("D") + "\",\"depotAccountId\":\"" + PreOrderWorld.Depot.ToString("D") + "\",\"note\":\"Not\"," + lines + "}";
        var input = JsonSerializer.Deserialize<PreOrderInput>(body, Web)!;

        // the retry key: the fingerprint of this body is what the version before FU02 stored
        Assert.Equal("v1:" + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(body))).ToLowerInvariant(), PreOrderIdempotencyKeys.FingerprintOf(input));
        var first = Ok(await W.Send(new CreatePreOrderCommand(input, PreOrderIdempotencyStamp.ForCreate("old-client", input)), PreOrderWorld.Rep));
        var again = Ok(await W.Send(new FindPreOrderIdempotentReplayQuery(PreOrderIdempotencyEndpoints.Create, "old-client", PreOrderIdempotencyKeys.FingerprintOf(input))));
        Assert.Equal(first.Id, again.Id);

        // the preview: with a pharmacy, without one (the price list needs none) and without a depot
        foreach (var old in new[] { "{\"pharmacyAccountId\":\"" + PreOrderWorld.Pharmacy.ToString("D") + "\"," + lines + "}", "{" + lines + "}" })
        {
            var preview = Ok(await W.Send(new PreviewPreOrderQuery(JsonSerializer.Deserialize<PreOrderPreviewInput>(old, Web)!)));
            Assert.Equal(("priced", 1), (preview.Mode, preview.Lines.Count));
            Assert.Null(preview.Distributor);
        }

        var edited = Ok(await W.Send(new UpdatePreOrderCommand(first.Id, input with { Note = "Yeni not", ExpectedVersion = first.Version })));
        await Sign(edited.Id);
        var pending = Ok(await Submit(edited.Id));
        Assert.Equal((PreOrderStatuses.PendingApproval, "Yeni not"), (pending.Status, pending.Note));
        Ok(await Decide(pending.Id, PreOrderDecisions.Reject, "x"));
        var copy = Ok(await W.Send(new CopyPreOrderCommand(pending.Id), PreOrderWorld.Rep));
        Assert.Equal((PreOrderStatuses.Draft, PreOrderWorld.Depot), (copy.Status, copy.Distributor!.AccountId));
    }

    [Fact]
    public async Task AC1_a_copy_asks_again_who_sells()
    {
        var first = Account("Birinci");
        var depot = Account("Depo", first.Id);
        var pending = await Pending(input: Input(depot.Id));
        Ok(await Decide(pending.Id, PreOrderDecisions.Reject, "x"));
        var second = Account("İkinci");
        depot.ParentAccountId = second.Id;

        var copy = Ok(await W.Send(new CopyPreOrderCommand(pending.Id), PreOrderWorld.Rep));

        Assert.Equal((second.Id, first.Id), (copy.Distributor!.AccountId, W.Stored(pending.Id).Distributor!.AccountId));
    }

    // ── AC-28: what a representative must not see ────────────────────────────────────────────────────────────────

    [Fact]
    public void AC28_no_answer_to_the_representative_has_a_campaign_strategy_or_cost_bearer_field()
    {
        var seen = new HashSet<Type>();
        var names = new List<string>();
        foreach (var root in new[]
                 {
                     typeof(PreOrderContextDto), typeof(PreOrderPreviewDto), typeof(PreOrderPharmacyPickerDto), typeof(PreOrderDepotPickerDto),
                     typeof(PreOrderDto), typeof(PreOrderPageDto), typeof(PreOrderPharmacyHistoryDto)
                 })
        {
            Collect(root, seen, names);
        }

        Assert.Superset(new HashSet<Type> { typeof(PreOrderPreviewLineDto), typeof(PreOrderFindingDto), typeof(PreOrderLineDto), typeof(PreOrderDistributor), typeof(PreOrderRowDto) }, seen);
        Assert.Contains("PreOrderPreviewLineDto.NetAmount", names);
        string[] forbidden = ["campaign", "strategy", "costbearer", "playbook"];
        Assert.DoesNotContain(names, n => forbidden.Any(f => n[(n.IndexOf('.') + 1)..].Contains(f, StringComparison.OrdinalIgnoreCase)));
    }

    /// <summary>Every public property of the type and of everything it holds (lists, dictionaries, nullables included).</summary>
    private static void Collect(Type type, HashSet<Type> seen, List<string> names)
    {
        foreach (var argument in type.GetGenericArguments())
        {
            Collect(argument, seen, names);
        }

        if (type.IsArray)
        {
            Collect(type.GetElementType()!, seen, names);
        }

        if (type.Namespace?.StartsWith("Diten", StringComparison.Ordinal) != true || type.IsEnum || !seen.Add(type))
        {
            return;
        }

        foreach (var property in type.GetProperties())
        {
            names.Add(type.Name + "." + property.Name);
            Collect(property.PropertyType, seen, names);
        }
    }

    // ── AC-29: the screen shows what the order will keep ─────────────────────────────────────────────────────────

    [Fact]
    public async Task AC29_context_and_preview_give_the_distributor_the_order_would_keep_and_none_without_a_depot()
    {
        var distributor = Account("Ana Distribütör");
        var depot = Account("Depo", distributor.Id);
        var order = await Draft(input: Input(depot.Id));

        var preview = await PreviewOf(depot.Id);
        Assert.Equal(distributor.Id, order.Distributor!.AccountId);
        Assert.Equal(Json(order.Distributor), Json(preview.Distributor));
        Assert.Equal(Json(order.Distributor), Json(await ContextOf(depot.Id)));

        var without = await PreviewOf(null);
        Assert.Null(without.Distributor);
        Assert.Null(await ContextOf(null));
        Assert.Equal(Json(without), Json(preview with { Distributor = null }));      // the price does not depend on the depot in this slice
    }

    [Fact]
    public async Task AC29_a_depot_that_is_not_one_is_refused_and_a_blank_one_is_no_depot()
    {
        W.As(PreOrderWorld.Rep);
        var controller = new PreOrdersController(W.Get<IMediator>());
        foreach (var (asked, status) in new[] { ("not-an-id", 400), (PreOrderWorld.Pharmacy.ToString("D"), 400), (Guid.NewGuid().ToString("D"), 400), (" ", 200), (null, 200), (PreOrderWorld.Depot.ToString("D"), 200) })
        {
            var answer = Assert.IsType<Response<PreOrderContextDto>>(Assert.IsAssignableFrom<ObjectResult>(await controller.Context(asked, default)).Value);
            Assert.Equal((status, status == 400 ? PreOrderErrors.DepotInvalid : ""), (answer.StatusCode, Code(answer)));
            Assert.Equal(asked == PreOrderWorld.Depot.ToString("D"), answer.Data?.Distributor is not null);
        }
    }

    // ── AC-34: the signature belongs to one depot and one distributor ────────────────────────────────────────────

    private async Task<PreOrderDto> Signed(Guid? depot)
    {
        var draft = await Draft(input: Input() with { DepotAccountId = depot });
        return await Sign(draft.Id);
    }

    private async Task AssertSignature(bool kept, PreOrderDto signed, PreOrderInput input)
    {
        var updated = Ok(await W.Send(new UpdatePreOrderCommand(signed.Id, input)));
        Assert.Equal(kept, updated.Signature is not null);
        Assert.Equal(kept, W.Stored(signed.Id).Signature is not null);
        Assert.Equal(kept ? 0 : 1, updated.Events.Count(e => e.Type == PreOrderEventTypes.SignatureCleared));
        if (!kept)
        {
            Assert.Equal(signed.Signature!.BinaryRef.ToString("D"), updated.Events.Single(e => e.Type == PreOrderEventTypes.SignatureCleared).Payload["binaryRef"]);
        }
    }

    [Fact]
    public async Task AC34_another_depot_of_the_same_distributor_or_a_first_or_removed_depot_clears_the_signature()
    {
        var distributor = Account("Ana Distribütör");
        var one = Account("Depo 1", distributor.Id);
        var two = Account("Depo 2", distributor.Id);

        await AssertSignature(false, await Signed(one.Id), Input(two.Id));
        await AssertSignature(false, await Signed(null), Input(one.Id));
        await AssertSignature(false, await Signed(one.Id), Input() with { DepotAccountId = null });
        await AssertSignature(true, await Signed(one.Id), Input(one.Id) with { Note = "Başka not" });
        await AssertSignature(true, await Signed(null), Input() with { DepotAccountId = null, Note = "Başka not" });
    }

    [Fact]
    public async Task AC34_the_same_depot_under_another_distributor_clears_the_signature_when_the_draft_is_saved()
    {
        var depot = Account("Depo", Account("Birinci").Id);
        var signed = await Signed(depot.Id);
        depot.ParentAccountId = Account("İkinci").Id;

        await AssertSignature(false, signed, Input(depot.Id));
    }

    /// <summary>A draft from before FU02: a depot, a signature, no distributor.</summary>
    private async Task<PreOrderDto> Legacy(Guid depot)
    {
        var signed = await Signed(depot);
        W.Orders.Store.Single(o => o.Id == signed.Id).Distributor = null;
        return signed;
    }

    [Fact]
    public async Task AC34_a_draft_from_before_the_change_only_gets_its_distributor_and_keeps_the_signature()
    {
        var distributor = Account("Ana Distribütör");
        var depot = Account("Depo", distributor.Id);

        var saved = await Legacy(depot.Id);
        await AssertSignature(true, saved, Input(depot.Id) with { Note = "Başka not" });
        Assert.Equal(distributor.Id, W.Stored(saved.Id).Distributor!.AccountId);

        var sent = Ok(await Submit((await Legacy(depot.Id)).Id));
        Assert.Equal((PreOrderStatuses.PendingApproval, distributor.Id), (sent.Status, sent.Distributor!.AccountId));
        Assert.NotNull(sent.Signature);
        await AssertSignature(false, await Legacy(depot.Id), Input(Account("Depo 2", distributor.Id).Id)); // another depot is still another depot
    }

    [Fact]
    public async Task AC34_a_submission_that_finds_another_distributor_is_refused_and_leaves_the_draft_unsigned()
    {
        var first = Account("Birinci");
        var second = Account("İkinci");
        var depot = Account("Depo", first.Id);
        var signed = await Signed(depot.Id);
        depot.ParentAccountId = second.Id;

        var refused = await Submit(signed.Id);

        Assert.Equal((422, PreOrderErrors.SignatureRequired), (refused.StatusCode, Code(refused)));
        var draft = W.Stored(signed.Id);
        Assert.Equal((PreOrderStatuses.Draft, 0, signed.Version + 1, second.Id), (draft.Status, draft.SubmissionNo, draft.Version, draft.Distributor!.AccountId));
        Assert.Null(draft.Signature);
        Assert.Equal(signed.Signature!.BinaryRef.ToString("D"), draft.Events.Single(e => e.Type == PreOrderEventTypes.SignatureCleared).Payload["binaryRef"]);
        var payload = draft.Events.Single(e => e.Type == PreOrderEventTypes.Updated).Payload;
        Assert.Equal(2, payload.Count);
        Assert.Equal((first.Id.ToString("D"), second.Id.ToString("D")), (payload["distributor.old"], payload["distributor.new"]));
        Assert.DoesNotContain(draft.Events, e => e.Type == PreOrderEventTypes.Submitted);
        Assert.Empty(W.Links.Store);

        // the version the caller had is gone; with the new one the pharmacist signs again and the order goes
        var stale = await W.Send(new CapturePreOrderSignatureCommand(signed.Id, new PreOrderSignatureInput("Ecz. Ali Veli", Png, "image/png", signed.Version)));
        Assert.Equal(409, stale.StatusCode);
        var again = Ok(await W.Send(new CapturePreOrderSignatureCommand(signed.Id, new PreOrderSignatureInput("Ecz. Ali Veli", Png, "image/png", draft.Version))));
        var sent = Ok(await W.Send(new SubmitPreOrderCommand(signed.Id, new PreOrderVersionInput(again.Version))));
        Assert.Equal((PreOrderStatuses.PendingApproval, second.Id), (sent.Status, sent.Distributor!.AccountId));
    }

    [Fact]
    public async Task AC34_a_draft_from_before_the_change_gets_its_distributor_with_the_signature_and_a_later_seller_is_seen()
    {
        var first = Account("Birinci");
        var second = Account("İkinci");
        var depot = Account("Depo", first.Id);
        var draft = await Draft(input: Input(depot.Id));
        W.Orders.Store.Single(o => o.Id == draft.Id).Distributor = null;               // a draft from before FU02, not signed yet
        var sign = new CapturePreOrderSignatureCommand(draft.Id, new PreOrderSignatureInput("Ecz. Ali Veli", Png, "image/png", draft.Version));

        W.Relationships.Down = true;
        var unread = await W.Send(sign);
        Assert.Equal((503, PreOrderErrors.ContextUnavailable), (unread.StatusCode, Code(unread)));
        Assert.Equal((null, null, draft.Version), (W.Stored(draft.Id).Signature, W.Stored(draft.Id).Distributor, W.Stored(draft.Id).Version));
        Assert.Empty(W.Evidence.Stored);                                               // the image is not kept either
        W.Relationships.Down = false;

        var signed = Ok(await W.Send(sign));
        Assert.Equal((first.Id, "Birinci"), (signed.Distributor!.AccountId, signed.Distributor.Name));
        var filled = signed.Events.Single(e => e.Type == PreOrderEventTypes.Updated).Payload;
        Assert.Equal((2, null, first.Id.ToString("D")), (filled.Count, filled["distributor.old"], filled["distributor.new"]));

        depot.ParentAccountId = second.Id;
        var refused = await Submit(draft.Id);
        Assert.Equal((422, PreOrderErrors.SignatureRequired), (refused.StatusCode, Code(refused)));
        Assert.Equal((null, second.Id), (W.Stored(draft.Id).Signature, W.Stored(draft.Id).Distributor!.AccountId));
    }

    [Fact]
    public async Task AC34_a_signature_without_a_depot_or_with_a_known_distributor_asks_nobody_who_sells()
    {
        var none = await Draft(input: Input() with { DepotAccountId = null });
        var known = await Draft(input: Input(Account("Depo", Account("Ana").Id).Id));
        W.Relationships.Down = true;

        Assert.Null((await Sign(none.Id)).Distributor);
        Assert.DoesNotContain((await Sign(known.Id)).Events, e => e.Type == PreOrderEventTypes.Updated);
    }

    [Fact]
    public async Task AC3_the_submission_keeps_the_distributor_s_name_address_and_country_of_that_day()
    {
        var distributor = Account("Eski Unvan");
        var signed = await Signed(Account("Depo", distributor.Id).Id);
        (distributor.AccountName, distributor.AddressLine, distributor.CountryRef) = ("Yeni Unvan", "Yeni Cad. 9", "AZ");

        var sent = Ok(await Submit(signed.Id));

        Assert.Equal((distributor.Id, "Yeni Unvan", "Yeni Cad. 9", "AZ"),
            (sent.Distributor!.AccountId, sent.Distributor.Name, sent.Distributor.Address, sent.Distributor.CountryCode));
        Assert.Equal(Json(sent.Distributor), Json(W.Stored(signed.Id).Distributor));
    }

    [Fact]
    public async Task AC34_a_draft_somebody_saved_meanwhile_is_a_conflict_and_keeps_what_they_saved()
    {
        var depot = Account("Depo", Account("Birinci").Id);
        var signed = await Signed(depot.Id);
        depot.ParentAccountId = Account("İkinci").Id;
        W.Orders.BeforeNextReplace = () => W.Orders.Store.Single(o => o.Id == signed.Id).Version++;

        var refused = await Submit(signed.Id);

        Assert.Equal((409, PreOrderErrors.Stale), (refused.StatusCode, Code(refused)));
        Assert.NotNull(W.Stored(signed.Id).Signature);
    }
}
