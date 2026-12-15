using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Diten.MdmService.Application.Features.ProductItemSkuMaster.Lifecycle;
using Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers;
using Diten.MdmService.Application.Features.ProductItemSkuMaster.StockBehaviour;
using Diten.MdmService.Application.Features.ProductMaster;
using Diten.MdmService.Domain.Entities;
using Diten.MdmService.Domain.Enums;
using Diten.MdmService.Domain.Repositories;
using Diten.MdmService.Domain.ValueObjects;
using Diten.MdmService.Persistence.Repositories;
using MongoDB.Driver;
using Xunit;

namespace Diten.MdmService.Api.Tests;

/// <summary>
/// MOD-0290-FU07 DL-1 over HTTP (pack AC-1…AC-5, AC-15, AC-16, AC-18), on the host's throwaway replica set: the ledger
/// doors /api/product-identifiers and /api/gs1-company-prefixes (keys enforced, not declared — DL-1), the contract
/// resolution GET /api/product-master/identifiers/{gtin}, tenant and legal-entity scope, the §12 status matrix.
/// </summary>
[Collection(MdmHttpCollection.Name)]
public sealed class ProductIdentifierHttpTests(MdmHttpHost host)
{
    private readonly ProductIdentifierHttpWorld _world = new(host, Guid.NewGuid());

    [Fact]
    public async Task Each_level_assignment_is_201_and_stores_the_padded_gtin14()
    {
        var client = _world.Client();
        foreach (var length in new[] { 8, 12, 13, 14 })
        {
            var item = await _world.SeedItemAsync(ItemLifecycleStatus.Active);
            var lsku = await _world.SeedLskuAsync(ProductIdentityLifecycleStatus.IdentityApproved);
            var finishedGood = await _world.SeedFinishedGoodAsync(ProductIdentityLifecycleStatus.IdentityApproved);
            foreach (var (level, kind, target) in new[]
                     {
                         ("Item", "Item", item.Id), ("Lsku", "Lsku", lsku.Id),
                         ("Case", "FinishedGood", finishedGood.Id), ("Pallet", "FinishedGood", finishedGood.Id)
                     })
            {
                var input = ProductIdentifierHttpWorld.Gtin(length);
                var response = await _world.AssignAsync(client, input, level, kind, target);
                var body = await Envelope.ReadAsync(response);
                Assert.True(response.StatusCode == HttpStatusCode.Created, $"{level} × {length}: {(int)response.StatusCode} {body}");
                var padded = input.PadLeft(14, '0');
                Assert.Equal(padded, body.GetProperty("data").GetProperty("gtin").GetString());
                var stored = await _world.RowAsync(padded);
                Assert.Equal((padded, level, target), (stored!.Gtin, stored.PackagingLevel.ToString(), stored.TargetId));
            }
        }
    }

    [Fact]
    public async Task A_wrong_check_digit_is_422_gtin_invalid_and_nothing_is_written()
    {
        var client = _world.Client();
        var item = await _world.SeedItemAsync(ItemLifecycleStatus.Active);
        foreach (var input in new[] { "4006381333932", "140063813339380", "400638133393A", "4006381333" })
        {
            var response = await _world.AssignAsync(client, input, "Item", "Item", item.Id);
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.Equal(ProductIdentifierCodes.GtinInvalid, Envelope.FirstError(await Envelope.ReadAsync(response)));
        }
        Assert.Empty(await _world.RowsAsync());
    }

    [Fact]
    public async Task The_same_gtin_on_another_level_target_or_a_retired_row_is_409_gtin_conflict()
    {
        var client = _world.Client();
        var item = await _world.SeedItemAsync(ItemLifecycleStatus.Active);
        var other = await _world.SeedItemAsync(ItemLifecycleStatus.Active);
        var lsku = await _world.SeedLskuAsync(ProductIdentityLifecycleStatus.IdentityApproved);
        var gtin = ProductIdentifierHttpWorld.Gtin(14);
        var assigned = await _world.AssignAsync(client, gtin, "Item", "Item", item.Id);
        Assert.Equal(HttpStatusCode.Created, assigned.StatusCode);
        var row = (await _world.RowAsync(gtin))!;

        await AssertConflict(_world.AssignAsync(client, gtin, "Lsku", "Lsku", lsku.Id));          // another level
        await AssertConflict(_world.AssignAsync(client, gtin, "Item", "Item", other.Id));         // another target
        Assert.Equal(HttpStatusCode.OK, (await _world.RetireAsync(client, row.Id, row.Version, "Withdrawn from the market")).StatusCode);
        await AssertConflict(_world.AssignAsync(client, gtin, "Item", "Item", other.Id));         // a retired row (AK-3)
        Assert.Single(await _world.RowsAsync());

        static async Task AssertConflict(Task<HttpResponseMessage> call)
        {
            var response = await call;
            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
            Assert.Equal(ProductIdentifierCodes.GtinConflict, Envelope.FirstError(await Envelope.ReadAsync(response)));
        }
    }

    [Fact]
    public async Task Two_concurrent_assignments_of_one_gtin_let_exactly_one_succeed()
    {
        var client = _world.Client();
        var items = new[]
        {
            await _world.SeedItemAsync(ItemLifecycleStatus.Active), await _world.SeedItemAsync(ItemLifecycleStatus.Active),
            await _world.SeedItemAsync(ItemLifecycleStatus.Active), await _world.SeedItemAsync(ItemLifecycleStatus.Active)
        };
        var gtin = ProductIdentifierHttpWorld.Gtin(14);

        var responses = await Task.WhenAll(items.Select(item => _world.AssignAsync(client, gtin, "Item", "Item", item.Id)));

        Assert.Single(responses, response => response.StatusCode == HttpStatusCode.Created);
        Assert.All(responses.Where(response => response.StatusCode != HttpStatusCode.Created),
            response => Assert.Equal(HttpStatusCode.Conflict, response.StatusCode));
        Assert.Single(await _world.RowsAsync());
    }

    [Fact]
    public async Task The_gtin_index_keeps_retired_rows_so_a_direct_second_insert_is_refused()
    {
        // The pre-check is skipped on purpose: the production class map and index, two documents straight into the store.
        _ = new ProductIdentifierRepository(host.Database, _world.Tenant());
        var rows = host.Database.GetCollection<ProductIdentifier>(ProductIdentifierRepository.CollectionName);
        var gtin = ProductIdentifierHttpWorld.Gtin(14);
        await rows.InsertOneAsync(_world.NewRow(gtin, ProductIdentifierStatus.Retired));

        var second = await Assert.ThrowsAsync<MongoWriteException>(() =>
            rows.InsertOneAsync(_world.NewRow(gtin, ProductIdentifierStatus.Active)));

        Assert.Equal(ServerErrorCategory.DuplicateKey, second.WriteError.Category);
        Assert.Contains(ProductIdentifierRepository.GtinIndexName, second.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Another_tenants_identifier_target_and_gtin_are_404_and_its_gtin_does_not_block()
    {
        var owner = new ProductIdentifierHttpWorld(host, Guid.NewGuid());
        var ownerItem = await owner.SeedItemAsync(ItemLifecycleStatus.Active);
        var gtin = ProductIdentifierHttpWorld.Gtin(14);
        Assert.Equal(HttpStatusCode.Created, (await owner.AssignAsync(owner.Client(), gtin, "Item", "Item", ownerItem.Id)).StatusCode);
        var ownerRow = (await owner.RowAsync(gtin))!;

        var client = _world.Client();
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync($"api/product-identifiers/{ownerRow.Id:D}")).StatusCode);
        var list = await Envelope.ReadAsync(await client.GetAsync("api/product-identifiers"));
        Assert.Equal(0, list.GetProperty("data").GetProperty("totalCount").GetInt32());
        var resolved = await client.GetAsync($"api/product-master/identifiers/{gtin}");
        Assert.Equal(HttpStatusCode.NotFound, resolved.StatusCode);
        Assert.Equal(ProductIdentifierCodes.UnknownGtin,
            (await Envelope.ReadAsync(resolved)).GetProperty("error").GetProperty("code").GetString());
        var foreignTarget = await _world.AssignAsync(client, ProductIdentifierHttpWorld.Gtin(14), "Item", "Item", ownerItem.Id);
        Assert.Equal(HttpStatusCode.NotFound, foreignTarget.StatusCode);
        Assert.Equal(ProductIdentifierCodes.TargetNotFound, Envelope.FirstError(await Envelope.ReadAsync(foreignTarget)));
        Assert.Equal(HttpStatusCode.NotFound,
            (await _world.RetireAsync(client, ownerRow.Id, ownerRow.Version, "not mine")).StatusCode);

        // The owner's GTIN does not block this tenant.
        var mine = await _world.SeedItemAsync(ItemLifecycleStatus.Active);
        var assigned = await _world.AssignAsync(client, gtin, "Item", "Item", mine.Id);
        Assert.True(assigned.StatusCode == HttpStatusCode.Created, await assigned.Content.ReadAsStringAsync());
        Assert.Equal(ProductIdentifierStatus.Active, (await owner.RowAsync(gtin))!.Status);
    }

    [Fact]
    public async Task Retirement_needs_a_reason_and_a_retired_gtin_resolves_with_status_retired()
    {
        var client = _world.Client();
        var finishedGood = await _world.SeedFinishedGoodAsync(ProductIdentityLifecycleStatus.IdentityApproved);
        var gtin = ProductIdentifierHttpWorld.Gtin(14);
        Assert.Equal(HttpStatusCode.Created, (await _world.AssignAsync(client, gtin, "Case", "FinishedGood", finishedGood.Id)).StatusCode);
        var row = (await _world.RowAsync(gtin))!;

        var noReason = await _world.RetireAsync(client, row.Id, row.Version, null);
        var blank = await _world.RetireAsync(client, row.Id, row.Version, "   ");
        var retired = await _world.RetireAsync(client, row.Id, row.Version, "Case pack discontinued");

        Assert.Equal(HttpStatusCode.BadRequest, noReason.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, blank.StatusCode);
        Assert.Equal(HttpStatusCode.OK, retired.StatusCode);
        var stored = (await _world.RowAsync(gtin))!;
        Assert.Equal((ProductIdentifierStatus.Retired, "Case pack discontinued"), (stored.Status, stored.RetirementReason));
        var resolved = await Envelope.ReadAsync(await client.GetAsync($"api/product-master/identifiers/{gtin}"));
        Assert.Equal("Retired", resolved.GetProperty("status").GetString());
        Assert.Equal("Active", resolved.GetProperty("targetLifecycleStatus").GetString());

        // The target retires after: the identifier's status and the target's stay apart (pack §13).
        await _world.SetFinishedGoodStatusAsync(finishedGood.Id, ProductIdentityLifecycleStatus.Retired);
        var after = await Envelope.ReadAsync(await client.GetAsync($"api/product-master/identifiers/{gtin}"));
        Assert.Equal(("Retired", "Retired"),
            (after.GetProperty("status").GetString(), after.GetProperty("targetLifecycleStatus").GetString()));
    }

    [Fact]
    public async Task Every_cell_of_the_target_status_matrix_answers_as_section_12()
    {
        var client = _world.Client();
        // Draft · pending / approved · item PendingActivation / Active / Deactivated: assign ✔, withdraw only on a draft,
        // retire ✔, resolve ✔.
        var live = new List<(string Name, string Level, string Kind, Func<Task<Guid>> Seed, bool Draft)>
        {
            ("FG Draft", "Case", "FinishedGood", async () => (await _world.SeedFinishedGoodAsync(ProductIdentityLifecycleStatus.Draft)).Id, true),
            ("FG Pending", "Case", "FinishedGood", async () => (await _world.SeedFinishedGoodAsync(ProductIdentityLifecycleStatus.PendingIdentityApproval)).Id, false),
            ("FG Approved", "Case", "FinishedGood", async () => (await _world.SeedFinishedGoodAsync(ProductIdentityLifecycleStatus.IdentityApproved)).Id, false),
            ("LSKU Draft", "Lsku", "Lsku", async () => (await _world.SeedLskuAsync(ProductIdentityLifecycleStatus.Draft)).Id, true),
            ("LSKU Pending", "Lsku", "Lsku", async () => (await _world.SeedLskuAsync(ProductIdentityLifecycleStatus.PendingIdentityApproval)).Id, false),
            ("LSKU Approved", "Lsku", "Lsku", async () => (await _world.SeedLskuAsync(ProductIdentityLifecycleStatus.IdentityApproved)).Id, false),
            ("Item Draft", "Item", "Item", async () => (await _world.SeedItemAsync(ItemLifecycleStatus.Draft)).Id, true),
            ("Item PendingActivation", "Item", "Item", async () => (await _world.SeedItemAsync(ItemLifecycleStatus.PendingActivation)).Id, false),
            ("Item Active", "Item", "Item", async () => (await _world.SeedItemAsync(ItemLifecycleStatus.Active)).Id, false),
            ("Item Deactivated", "Item", "Item", async () => (await _world.SeedItemAsync(ItemLifecycleStatus.Deactivated)).Id, false)
        };
        foreach (var (name, level, kind, seed, draft) in live)
        {
            // assign + resolve + withdraw on one target, assign + retire on another.
            var target = await seed();
            var gtin = ProductIdentifierHttpWorld.Gtin(14);
            Assert.True((await _world.AssignAsync(client, gtin, level, kind, target)).StatusCode == HttpStatusCode.Created, name);
            Assert.True((await client.GetAsync($"api/product-master/identifiers/{gtin}")).StatusCode == HttpStatusCode.OK, name);
            var row = (await _world.RowAsync(gtin))!;
            var withdrawn = await _world.WithdrawAsync(client, row.Id, row.Version);
            if (draft)
            {
                Assert.True(withdrawn.StatusCode == HttpStatusCode.OK, name);
                Assert.Null(await _world.RowAsync(gtin));
                Assert.True((await client.GetAsync($"api/product-master/identifiers/{gtin}")).StatusCode == HttpStatusCode.NotFound, name);
            }
            else
            {
                Assert.True(withdrawn.StatusCode == HttpStatusCode.Conflict, name);
                Assert.Equal(ProductIdentifierCodes.WithdrawNotDraft, Envelope.FirstError(await Envelope.ReadAsync(withdrawn)));
            }
            var second = await seed();
            var retireGtin = ProductIdentifierHttpWorld.Gtin(14);
            Assert.True((await _world.AssignAsync(client, retireGtin, level, kind, second)).StatusCode == HttpStatusCode.Created, name);
            var toRetire = (await _world.RowAsync(retireGtin))!;
            Assert.True((await _world.RetireAsync(client, toRetire.Id, toRetire.Version, "matrix")).StatusCode == HttpStatusCode.OK, name);
        }

        // Retired target: assign 409 TARGET_RETIRED, withdraw 409, retire ✔, resolve ✔ with targetLifecycleStatus Retired.
        foreach (var (level, kind) in new[] { ("Case", "FinishedGood"), ("Lsku", "Lsku"), ("Item", "Item") })
        {
            var target = await _world.SeedTargetAsync(kind);
            var gtin = ProductIdentifierHttpWorld.Gtin(14);
            Assert.Equal(HttpStatusCode.Created, (await _world.AssignAsync(client, gtin, level, kind, target)).StatusCode);
            await _world.RetireTargetAsync(kind, target);
            var assign = await _world.AssignAsync(client, ProductIdentifierHttpWorld.Gtin(14), level == "Case" ? "Pallet" : level, kind, target);
            Assert.Equal((HttpStatusCode.Conflict, ProductIdentifierCodes.TargetRetired),
                (assign.StatusCode, Envelope.FirstError(await Envelope.ReadAsync(assign))));
            var row = (await _world.RowAsync(gtin))!;
            var withdraw = await _world.WithdrawAsync(client, row.Id, row.Version);
            Assert.Equal((HttpStatusCode.Conflict, ProductIdentifierCodes.WithdrawNotDraft),
                (withdraw.StatusCode, Envelope.FirstError(await Envelope.ReadAsync(withdraw))));
            var resolved = await Envelope.ReadAsync(await client.GetAsync($"api/product-master/identifiers/{gtin}"));
            Assert.Equal(("Active", "Retired"),
                (resolved.GetProperty("status").GetString(), resolved.GetProperty("targetLifecycleStatus").GetString()));
            Assert.Equal(HttpStatusCode.OK, (await _world.RetireAsync(client, row.Id, row.Version, "target retired")).StatusCode);
        }

        // Cancelled Finished Good draft (kept): assign 409 TARGET_DRAFT_CANCELLED; its rows were withdrawn — resolve 404.
        var cancelledGood = await _world.SeedFinishedGoodAsync(ProductIdentityLifecycleStatus.Draft);
        var cancelledGtin = ProductIdentifierHttpWorld.Gtin(14);
        Assert.Equal(HttpStatusCode.Created, (await _world.AssignAsync(client, cancelledGtin, "Case", "FinishedGood", cancelledGood.Id)).StatusCode);
        await _world.CancelFinishedGoodDraftAsync(cancelledGood.Id);
        var onCancelled = await _world.AssignAsync(client, ProductIdentifierHttpWorld.Gtin(14), "Pallet", "FinishedGood", cancelledGood.Id);
        Assert.Equal((HttpStatusCode.Conflict, ProductIdentifierCodes.TargetDraftCancelled),
            (onCancelled.StatusCode, Envelope.FirstError(await Envelope.ReadAsync(onCancelled))));
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync($"api/product-master/identifiers/{cancelledGtin}")).StatusCode);

        // Cancelled LSKU draft (soft-deleted): assign 404 TARGET_NOT_FOUND; its row was withdrawn — resolve 404.
        var cancelledLsku = await _world.SeedLskuAsync(ProductIdentityLifecycleStatus.Draft);
        var lskuGtin = ProductIdentifierHttpWorld.Gtin(14);
        Assert.Equal(HttpStatusCode.Created, (await _world.AssignAsync(client, lskuGtin, "Lsku", "Lsku", cancelledLsku.Id)).StatusCode);
        await _world.CancelLskuDraftAsync(cancelledLsku.Id);
        var onDeleted = await _world.AssignAsync(client, ProductIdentifierHttpWorld.Gtin(14), "Lsku", "Lsku", cancelledLsku.Id);
        Assert.Equal((HttpStatusCode.NotFound, ProductIdentifierCodes.TargetNotFound),
            (onDeleted.StatusCode, Envelope.FirstError(await Envelope.ReadAsync(onDeleted))));
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync($"api/product-master/identifiers/{lskuGtin}")).StatusCode);
    }

    [Fact]
    public async Task Own_origin_and_prefix_rules_answer_422_and_409()
    {
        var client = _world.Client();
        var item = await _world.SeedItemAsync(ItemLifecycleStatus.Active);
        var prefix = ProductIdentifierHttpWorld.Prefix(7);
        var underPrefix = ProductIdentifierHttpWorld.GtinUnder(prefix);

        var noPrefix = await _world.AssignAsync(client, underPrefix, "Item", "Item", item.Id, origin: "Own");
        Assert.Equal((HttpStatusCode.UnprocessableEntity, ProductIdentifierCodes.PrefixMismatch),
            (noPrefix.StatusCode, Envelope.FirstError(await Envelope.ReadAsync(noPrefix))));
        Assert.Equal(HttpStatusCode.Created, (await _world.AddPrefixAsync(client, prefix)).StatusCode);
        var own = await _world.AssignAsync(client, underPrefix, "Item", "Item", item.Id, origin: "Own");
        Assert.True(own.StatusCode == HttpStatusCode.Created, await own.Content.ReadAsStringAsync());
        Assert.Equal(ProductIdentifierOrigin.Own, (await _world.RowAsync(underPrefix))!.Origin);
        var gtin8 = await _world.AssignAsync(client, ProductIdentifierHttpWorld.Gtin(8),
            "Item", "Item", (await _world.SeedItemAsync(ItemLifecycleStatus.Active)).Id, origin: "Own");
        Assert.Equal((HttpStatusCode.UnprocessableEntity, ProductIdentifierCodes.PrefixMismatch),
            (gtin8.StatusCode, Envelope.FirstError(await Envelope.ReadAsync(gtin8))));

        foreach (var invalid in new[] { "868", "8680012345678", "86800A1" })
        {
            var response = await _world.AddPrefixAsync(client, invalid);
            Assert.Equal((HttpStatusCode.UnprocessableEntity, ProductIdentifierCodes.PrefixInvalid),
                (response.StatusCode, Envelope.FirstError(await Envelope.ReadAsync(response))));
        }
        foreach (var conflicting in new[] { prefix, prefix + "34", prefix[..5] })
        {
            var response = await _world.AddPrefixAsync(client, conflicting);
            Assert.Equal((HttpStatusCode.Conflict, ProductIdentifierCodes.PrefixConflict),
                (response.StatusCode, Envelope.FirstError(await Envelope.ReadAsync(response))));
        }
    }

    [Fact]
    public async Task Out_of_scope_finished_good_and_lsku_targets_are_404_on_every_door_and_absent_from_the_list()
    {
        var inScope = await _world.SeedProductAsync();
        var outOfScope = await _world.SeedProductAsync();
        await _world.EnforceScopeAsync(inScope.Product.Id);
        var client = _world.Client();
        var visibleGood = await _world.SeedFinishedGoodAsync(ProductIdentityLifecycleStatus.Draft, inScope.Gsku);
        var hiddenGood = await _world.SeedFinishedGoodAsync(ProductIdentityLifecycleStatus.Draft, outOfScope.Gsku);
        var hiddenLsku = await _world.SeedLskuAsync(ProductIdentityLifecycleStatus.Draft, outOfScope.Gsku);

        var visible = await _world.AssignAsync(client, ProductIdentifierHttpWorld.Gtin(14), "Case", "FinishedGood", visibleGood.Id);
        Assert.True(visible.StatusCode == HttpStatusCode.Created, await visible.Content.ReadAsStringAsync());
        foreach (var (level, kind, target) in new[] { ("Case", "FinishedGood", hiddenGood.Id), ("Lsku", "Lsku", hiddenLsku.Id) })
        {
            var response = await _world.AssignAsync(client, ProductIdentifierHttpWorld.Gtin(14), level, kind, target);
            Assert.Equal((HttpStatusCode.NotFound, ProductIdentifierCodes.TargetNotFound),
                (response.StatusCode, Envelope.FirstError(await Envelope.ReadAsync(response))));
        }

        // Rows that exist on the out-of-scope targets (written before the scope): every door answers 404.
        var hiddenRows = new[]
        {
            await _world.InsertRowAsync(ProductIdentifierPackagingLevel.Pallet, ProductIdentifierTargetKind.FinishedGood, hiddenGood.Id),
            await _world.InsertRowAsync(ProductIdentifierPackagingLevel.Lsku, ProductIdentifierTargetKind.Lsku, hiddenLsku.Id)
        };
        foreach (var row in hiddenRows)
        {
            Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync($"api/product-identifiers/{row.Id:D}")).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync($"api/product-master/identifiers/{row.Gtin}")).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await _world.RetireAsync(client, row.Id, row.Version, "hidden")).StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await _world.WithdrawAsync(client, row.Id, row.Version)).StatusCode);
        }
        var list = (await Envelope.ReadAsync(await client.GetAsync("api/product-identifiers"))).GetProperty("data");
        Assert.Equal(1, list.GetProperty("totalCount").GetInt32());
        Assert.Equal(visibleGood.Id, Assert.Single(list.GetProperty("items").EnumerateArray()).GetProperty("targetId").GetGuid());
    }

    [Fact]
    public async Task Item_rows_are_visible_whatever_the_legal_entity_scope()
    {
        var product = await _world.SeedProductAsync();
        await _world.EnforceScopeAsync(product.Product.Id, answerCandidates: false);
        var client = _world.Client();
        var item = await _world.SeedItemAsync(ItemLifecycleStatus.Active);
        var gtin = ProductIdentifierHttpWorld.Gtin(14);

        var assigned = await _world.AssignAsync(client, gtin, "Item", "Item", item.Id);

        Assert.True(assigned.StatusCode == HttpStatusCode.Created, await assigned.Content.ReadAsStringAsync());
        var row = (await _world.RowAsync(gtin))!;
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync($"api/product-identifiers/{row.Id:D}")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync($"api/product-master/identifiers/{gtin}")).StatusCode);
        var list = (await Envelope.ReadAsync(await client.GetAsync("api/product-identifiers"))).GetProperty("data");
        Assert.Equal(1, list.GetProperty("totalCount").GetInt32());
    }

    [Fact]
    public async Task Sales_box_rows_are_422_on_the_ledger_doors()
    {
        var client = _world.Client();
        var finishedGood = await _world.SeedFinishedGoodAsync(ProductIdentityLifecycleStatus.Draft);
        var gtin = ProductIdentifierHttpWorld.Gtin(14);

        var viaLedger = await _world.AssignAsync(client, gtin, "SalesBox", "FinishedGood", finishedGood.Id);
        Assert.Equal((HttpStatusCode.UnprocessableEntity, ProductIdentifierCodes.UseFinishedGoodEndpoint),
            (viaLedger.StatusCode, Envelope.FirstError(await Envelope.ReadAsync(viaLedger))));

        // The Finished Good door writes the sales-box row; the ledger doors leave it alone.
        var door = new HttpRequestMessage(HttpMethod.Put, $"api/finished-goods/{finishedGood.Id:D}/gtin")
        {
            Content = JsonContent.Create(new { expectedVersion = finishedGood.Version, gtin })
        };
        door.Headers.Add("Idempotency-Key", Guid.NewGuid().ToString("D"));
        var fgClient = _world.Client(StockBehaviourPermissions.EditFinishedGood);
        var written = await fgClient.SendAsync(door);
        Assert.True(written.StatusCode == HttpStatusCode.OK, await written.Content.ReadAsStringAsync());
        var row = (await _world.RowAsync(gtin))!;
        Assert.Equal(ProductIdentifierPackagingLevel.SalesBox, row.PackagingLevel);
        foreach (var response in new[]
                 {
                     await _world.RetireAsync(client, row.Id, row.Version, "sales box"),
                     await _world.WithdrawAsync(client, row.Id, row.Version)
                 })
            Assert.Equal((HttpStatusCode.UnprocessableEntity, ProductIdentifierCodes.UseFinishedGoodEndpoint),
                (response.StatusCode, Envelope.FirstError(await Envelope.ReadAsync(response))));
        Assert.Equal(ProductIdentifierStatus.Active, (await _world.RowAsync(gtin))!.Status);
    }

    [Fact]
    public async Task Own_assignment_under_a_retired_prefix_is_422_gtin_prefix_mismatch()
    {
        var client = _world.Client();
        var prefix = ProductIdentifierHttpWorld.Prefix(9);
        var added = await Envelope.ReadAsync(await _world.AddPrefixAsync(client, prefix));
        var prefixId = added.GetProperty("data").GetProperty("id").GetGuid();
        var before = await _world.AssignAsync(client, ProductIdentifierHttpWorld.GtinUnder(prefix), "Item", "Item",
            (await _world.SeedItemAsync(ItemLifecycleStatus.Active)).Id, origin: "Own");
        Assert.True(before.StatusCode == HttpStatusCode.Created, await before.Content.ReadAsStringAsync());

        Assert.Equal(HttpStatusCode.OK, (await _world.RetirePrefixAsync(client, prefixId, 0)).StatusCode);
        var after = await _world.AssignAsync(client, ProductIdentifierHttpWorld.GtinUnder(prefix), "Item", "Item",
            (await _world.SeedItemAsync(ItemLifecycleStatus.Active)).Id, origin: "Own");

        Assert.Equal((HttpStatusCode.UnprocessableEntity, ProductIdentifierCodes.PrefixMismatch),
            (after.StatusCode, Envelope.FirstError(await Envelope.ReadAsync(after))));
        // The Own GTIN issued under it stays valid.
        Assert.Single(await _world.RowsAsync(), row => row.Status == ProductIdentifierStatus.Active && row.Origin == ProductIdentifierOrigin.Own);
    }

    [Fact]
    public async Task The_same_idempotency_key_on_prefix_commands_writes_once()
    {
        var client = _world.Client();
        var prefix = ProductIdentifierHttpWorld.Prefix(8);
        var key = Guid.NewGuid();

        var first = await _world.AddPrefixAsync(client, prefix, key);
        var again = await _world.AddPrefixAsync(client, prefix, key);
        var other = await _world.AddPrefixAsync(client, ProductIdentifierHttpWorld.Prefix(8), key);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, again.StatusCode);
        Assert.True((await Envelope.ReadAsync(again)).GetProperty("data").GetProperty("isReplay").GetBoolean());
        Assert.Equal((HttpStatusCode.Conflict, ProductIdentifierCodes.IdempotencyKeyConflict),
            (other.StatusCode, Envelope.FirstError(await Envelope.ReadAsync(other))));
        var stored = Assert.Single(await _world.PrefixesAsync());
        var retireKey = Guid.NewGuid();
        Assert.Equal(HttpStatusCode.OK, (await _world.RetirePrefixAsync(client, stored.Id, 0, retireKey)).StatusCode);
        var retiredAgain = await _world.RetirePrefixAsync(client, stored.Id, 0, retireKey);
        Assert.Equal(HttpStatusCode.OK, retiredAgain.StatusCode);
        Assert.True((await Envelope.ReadAsync(retiredAgain)).GetProperty("data").GetProperty("isReplay").GetBoolean());
        var retired = Assert.Single(await _world.PrefixesAsync());
        Assert.Equal((Gs1CompanyPrefixStatus.Retired, 1), (retired.Status, retired.Version));
    }
}

/// <summary>
/// MOD-0290-FU07 DL-1 — one tenant's world on the HTTP host (records, ledger rows, prefixes, an enforced scope) for the
/// identifier tests. GTINs are random GTIN-14s per call (a fresh tenant each test; the index is per tenant).
/// </summary>
internal sealed class ProductIdentifierHttpWorld(MdmHttpHost host, Guid tenant)
{
    public static readonly string[] AllKeys =
    [
        ProductIdentifierPermissions.Read, ProductIdentifierPermissions.Assign, ProductIdentifierPermissions.Retire,
        ProductIdentifierPermissions.ManageGs1CompanyPrefixes, ProductMasterContract.ReadPermission
    ];

    public Guid TenantId => tenant;
    public Guid User { get; } = Guid.NewGuid();

    public HttpClient Client(params string[] keys)
    {
        var client = host.Client(host.Token(tenant, User, keys.Length == 0 ? AllKeys : keys));
        client.DefaultRequestHeaders.Add("X-Tenant-Id", tenant.ToString("D"));
        return client;
    }

    public Diten.MdmService.Application.Common.TenantContext Tenant()
    {
        var context = new Diten.MdmService.Application.Common.TenantContext();
        context.SetTenant(tenant);
        return context;
    }

    // ------------------------------------------------------------------------------------------- GTINs

    /// <summary>A random GTIN of the given length (8 / 12 / 13 / 14) with its GS1 check digit.</summary>
    public static string Gtin(int length)
    {
        var body = string.Concat(Enumerable.Range(0, length - 1).Select(i => (char)('0' + Random.Shared.Next(i == 0 ? 1 : 0, 10))));
        return body + CheckDigit(body);
    }

    public static string Prefix(int length) =>
        "9" + string.Concat(Enumerable.Range(0, length - 1).Select(_ => (char)('0' + Random.Shared.Next(0, 10))));

    /// <summary>A GTIN-14 whose 13 digits after the indicator start with the prefix.</summary>
    public static string GtinUnder(string prefix)
    {
        var body = "0" + prefix + string.Concat(Enumerable.Range(0, 12 - prefix.Length).Select(_ => (char)('0' + Random.Shared.Next(0, 10))));
        return body + CheckDigit(body);
    }

    private static char CheckDigit(string body)
    {
        var sum = body.Reverse().Select((c, i) => (c - '0') * (i % 2 == 0 ? 3 : 1)).Sum();
        return (char)('0' + (10 - sum % 10) % 10);
    }

    // ------------------------------------------------------------------------------------------- doors

    public Task<HttpResponseMessage> AssignAsync(HttpClient client, string gtin, string level, string kind, Guid targetId,
        string origin = "External", Guid? key = null) =>
        Post(client, "api/product-identifiers", new { gtin, packagingLevel = level, targetKind = kind, targetId, origin }, key);

    public Task<HttpResponseMessage> RetireAsync(HttpClient client, Guid id, int version, string? reason, Guid? key = null) =>
        Post(client, $"api/product-identifiers/{id:D}/retire", new { expectedVersion = version, reason }, key);

    public Task<HttpResponseMessage> WithdrawAsync(HttpClient client, Guid id, int version, Guid? key = null) =>
        Post(client, $"api/product-identifiers/{id:D}/withdraw", new { expectedVersion = version }, key);

    public Task<HttpResponseMessage> AddPrefixAsync(HttpClient client, string prefix, Guid? key = null) =>
        Post(client, "api/gs1-company-prefixes", new { prefix }, key);

    public Task<HttpResponseMessage> RetirePrefixAsync(HttpClient client, Guid id, int version, Guid? key = null) =>
        Post(client, $"api/gs1-company-prefixes/{id:D}/retire", new { expectedVersion = version }, key);

    private static Task<HttpResponseMessage> Post(HttpClient client, string path, object body, Guid? key)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, path) { Content = JsonContent.Create(body) };
        request.Headers.Add("Idempotency-Key", (key ?? Guid.NewGuid()).ToString("D"));
        return client.SendAsync(request);
    }

    // ------------------------------------------------------------------------------------------- the store

    private IMongoCollection<ProductIdentifier> Rows =>
        host.Database.GetCollection<ProductIdentifier>(ProductIdentifierRepository.CollectionName);

    public async Task<ProductIdentifier?> RowAsync(string gtin14) =>
        await Rows.Find(x => x.TenantId == tenant && x.Gtin == gtin14 && !x.IsDeleted).FirstOrDefaultAsync();

    public async Task<List<ProductIdentifier>> RowsAsync() =>
        await Rows.Find(x => x.TenantId == tenant && !x.IsDeleted).ToListAsync();

    public async Task<List<Gs1CompanyPrefix>> PrefixesAsync()
    {
        _ = new Gs1CompanyPrefixRepository(host.Database, Tenant());
        return await host.Database.GetCollection<Gs1CompanyPrefix>(Gs1CompanyPrefixRepository.CollectionName)
            .Find(x => x.TenantId == tenant).ToListAsync();
    }

    public ProductIdentifier NewRow(string gtin, ProductIdentifierStatus status) => new()
    {
        Id = Guid.NewGuid(), TenantId = tenant, Gtin = gtin, PackagingLevel = ProductIdentifierPackagingLevel.Item,
        TargetKind = ProductIdentifierTargetKind.Item, TargetId = Guid.NewGuid(), TargetCode = "IT-000000000001",
        Origin = ProductIdentifierOrigin.External, Status = status, AssignedAt = DateTimeOffset.UtcNow
    };

    public async Task<ProductIdentifier> InsertRowAsync(ProductIdentifierPackagingLevel level, ProductIdentifierTargetKind kind, Guid targetId)
    {
        var row = new ProductIdentifier
        {
            Gtin = Gtin(14), PackagingLevel = level, TargetKind = kind, TargetId = targetId, TargetCode = "CODE-" + targetId.ToString("N")[..8],
            Origin = ProductIdentifierOrigin.External, Status = ProductIdentifierStatus.Active, AssignedAt = DateTimeOffset.UtcNow
        };
        var written = await new ProductIdentifierRepository(host.Database, Tenant()).InsertAsync(row);
        Assert.Equal(ProductIdentifierWriteOutcome.Written, written.Outcome);
        return written.Row!;
    }

    // ------------------------------------------------------------------------------------------- records

    public sealed record ProductChain(GlobalProduct Product, Gsku Gsku);

    public async Task<ProductChain> SeedProductAsync()
    {
        var product = new GlobalProduct
        {
            Id = Guid.NewGuid(), TenantId = tenant, CanonicalCode = Code("GP"), GlobalProductName = "Identifier Parent",
            GlobalProductNameNormalized = "IDENTIFIER PARENT " + Guid.NewGuid().ToString("N"),
            CodeReservationId = Guid.NewGuid(), LifecycleStatus = ProductIdentityLifecycleStatus.IdentityApproved
        };
        var revision = new ProductDefinitionRevision
        {
            Id = Guid.NewGuid(), TenantId = tenant, GlobalProductId = product.Id, RevisionIdentifier = "REV-001",
            CreationCommandId = "REV:" + Guid.NewGuid().ToString("N"), LifecycleStatus = ProductIdentityLifecycleStatus.IdentityApproved
        };
        var gsku = new Gsku
        {
            Id = Guid.NewGuid(), TenantId = tenant, ProductDefinitionRevisionId = revision.Id, CanonicalCode = Code("GS"),
            CodeReservationId = Guid.NewGuid(), CreationCommandId = Guid.NewGuid().ToString("N"),
            PackApplicabilityCode = "SCALAR_QUANTITY_APPLIES", PackQuantity = 16m, PackUomCode = "C62",
            LifecycleStatus = ProductIdentityLifecycleStatus.IdentityApproved, Version = 2
        };
        await host.Database.GetCollection<GlobalProduct>("mdm_global_products").InsertOneAsync(product);
        await host.Database.GetCollection<ProductDefinitionRevision>("mdm_product_definition_revisions").InsertOneAsync(revision);
        await host.Database.GetCollection<Gsku>("mdm_gskus").InsertOneAsync(gsku);
        return new(product, gsku);
    }

    public async Task<Lsku> SeedLskuAsync(ProductIdentityLifecycleStatus status, Gsku? gsku = null)
    {
        gsku ??= (await SeedProductAsync()).Gsku;
        var lsku = new Lsku
        {
            Id = Guid.NewGuid(), TenantId = tenant, GskuId = gsku.Id, CanonicalCode = Code("LS"), CodeReservationId = Guid.NewGuid(),
            CreationCommandId = Guid.NewGuid().ToString("N"), MarketCode = "M" + Guid.NewGuid().ToString("N")[..6],
            LifecycleStatus = status, Version = 2
        };
        await host.Database.GetCollection<Lsku>("mdm_lskus").InsertOneAsync(lsku);
        return lsku;
    }

    public async Task<FinishedGood> SeedFinishedGoodAsync(ProductIdentityLifecycleStatus status, Gsku? gsku = null)
    {
        gsku ??= (await SeedProductAsync()).Gsku;
        var finishedGood = new FinishedGood
        {
            Id = Guid.NewGuid(), TenantId = tenant, GskuId = gsku.Id, CanonicalCode = Code("FG"), CodeReservationId = Guid.NewGuid(),
            CreationCommandId = Guid.NewGuid().ToString("N"), LifecycleStatus = status, Version = 1
        };
        await host.Database.GetCollection<FinishedGood>("mdm_finished_goods").InsertOneAsync(finishedGood);
        return finishedGood;
    }

    public async Task<Item> SeedItemAsync(ItemLifecycleStatus status)
    {
        var item = new Item
        {
            TenantId = tenant, CanonicalCode = Code("IT"), CodeReservationId = Guid.NewGuid(),
            CreationCommandId = "it-" + Guid.NewGuid().ToString("N"), Name = "Identifier Item", NameNormalized = "IDENTIFIER ITEM",
            NameKey = "ACTIVE_INGREDIENT|" + Guid.NewGuid().ToString("N"), MaterialType = ItemMaterialType.ActiveIngredient,
            BaseUomCode = "KGM", LotControlled = true, Stockable = false, LifecycleStatus = status,
            ActivationKind = status == ItemLifecycleStatus.PendingActivation ? ItemActivationKind.Activation : null
        };
        await host.Database.GetCollection<Item>("mdm_items").InsertOneAsync(item);
        return item;
    }

    public async Task<Guid> SeedTargetAsync(string kind) => kind switch
    {
        "FinishedGood" => (await SeedFinishedGoodAsync(ProductIdentityLifecycleStatus.IdentityApproved)).Id,
        "Lsku" => (await SeedLskuAsync(ProductIdentityLifecycleStatus.IdentityApproved)).Id,
        _ => (await SeedItemAsync(ItemLifecycleStatus.Active)).Id
    };

    public Task RetireTargetAsync(string kind, Guid id) => kind switch
    {
        "FinishedGood" => SetFinishedGoodStatusAsync(id, ProductIdentityLifecycleStatus.Retired),
        "Lsku" => host.Database.GetCollection<Lsku>("mdm_lskus").UpdateOneAsync(x => x.Id == id,
            Builders<Lsku>.Update.Set(x => x.LifecycleStatus, ProductIdentityLifecycleStatus.Retired)),
        _ => host.Database.GetCollection<Item>("mdm_items").UpdateOneAsync(x => x.Id == id,
            Builders<Item>.Update.Set(x => x.LifecycleStatus, ItemLifecycleStatus.Retired))
    };

    public Task SetFinishedGoodStatusAsync(Guid id, ProductIdentityLifecycleStatus status) =>
        host.Database.GetCollection<FinishedGood>("mdm_finished_goods").UpdateOneAsync(x => x.Id == id,
            Builders<FinishedGood>.Update.Set(x => x.LifecycleStatus, status));

    /// <summary>The production Finished Good store's audited draft cancel (its transaction withdraws the ledger rows).</summary>
    public async Task CancelFinishedGoodDraftAsync(Guid id)
    {
        var repository = new FinishedGoodRepository(host.Database, Tenant());
        var current = (await repository.GetByIdAsync(id))!;
        var actor = Guid.NewGuid();
        var operationId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;
        var intent = FinishedGoodDraftCancellationAuditIntentFactory.Create(current, current.Version, operationId, actor,
            "CREATED_BY_MISTAKE", now);
        var cancelled = await repository.CancelDraftAsync(current.Id, current.Version, new FinishedGoodDraftCancellation
        {
            OperationId = operationId,
            Fingerprint = FinishedGoodDraftCancellationAuditIntentFactory.Fingerprint(current.TenantId, current.Id,
                current.Version, "CREATED_BY_MISTAKE", actor),
            IntentId = intent.IntentId, IdempotencyKey = intent.IdempotencyKey, EvidenceHash = intent.EvidenceHash,
            ReasonCode = "CREATED_BY_MISTAKE", RequesterSubjectId = actor, BaseVersion = current.Version, RequestedAtUtc = now
        }, intent);
        Assert.True(cancelled.Succeeded, cancelled.ErrorCode);
    }

    /// <summary>The production LSKU store's audited draft cancel (soft delete + the ledger row, one transaction).</summary>
    public async Task CancelLskuDraftAsync(Guid id)
    {
        var repository = new LskuRepository(host.Database, Tenant());
        var current = (await repository.GetByIdAsync(id))!;
        var intent = LskuIdentityLifecycleAuditIntentFactory.CreateDraftCancelled(current, current.Version, Guid.NewGuid(),
            Guid.NewGuid(), "CREATED_BY_MISTAKE", DateTimeOffset.UtcNow);
        var cancelled = await repository.CancelDraftAsync(current.Id, current.Version, intent);
        Assert.True(cancelled.Succeeded, cancelled.ErrorCode);
    }

    /// <summary>The ProductMasterS4HttpTests pattern: an Enforced rollout where only <paramref name="onlyProduct"/> is in scope.</summary>
    public async Task EnforceScopeAsync(Guid onlyProduct, bool answerCandidates = true)
    {
        var legalEntity = Guid.NewGuid();
        await host.Database.GetCollection<LegalEntity>("mdm_legal_entities").InsertOneAsync(new LegalEntity
        {
            Id = legalEntity, TenantId = tenant, Code = "LE-" + legalEntity.ToString("N")[..8], LegalName = "Scope",
            OperationalStatus = LegalEntityOperationalStatus.Active, IsDeleted = false
        });
        if (answerCandidates) host.Scopes.Answer(tenant, legalEntity);
        var rollout = ProductLegalEntityScopeRolloutState.CreatePreparation(tenant, Guid.NewGuid(), Guid.NewGuid(),
            DateTimeOffset.UtcNow.AddMinutes(-1));
        rollout.Mode = ProductLegalEntityScopeRolloutMode.Enforced;
        await host.Database.GetCollection<ProductLegalEntityScopeRolloutState>("mdm_product_legal_entity_scope_rollout_states")
            .InsertOneAsync(rollout);
        await host.Database.GetCollection<ProductLegalEntityScopePolicy>("mdm_product_legal_entity_scope_policies")
            .InsertOneAsync(ProductLegalEntityScopePolicy.Create(tenant, onlyProduct, Guid.NewGuid(),
                ProductLegalEntityScopeMode.GroupWide, [], Guid.NewGuid(), DateTimeOffset.UtcNow.AddMinutes(-1)));
    }

    private static string Code(string prefix) => $"{prefix}-{Random.Shared.NextInt64(100_000_000_000, 999_999_999_999):D12}";
}
