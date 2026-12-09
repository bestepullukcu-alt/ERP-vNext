using Diten.ProcurementService.Api.Tests.TestInfrastructure;
using Diten.ProcurementService.Application.Features.Grn.PoLink;
using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Persistence;
using Diten.ProcurementService.Persistence.Grn;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using static Diten.ProcurementService.Api.Tests.Grn.PoLink.PoLinkHarness;

namespace Diten.ProcurementService.Api.Tests.Grn.PoLink;

/// <summary>
/// MOD-0142 DL-6 AC-P14 (sahip kararı G-1; inceleme F-2, F-3) — the maintenance job <see cref="GrnLegacyPoLineRelink"/> on the
/// test replica set, with pre-DL-6 receipts seeded straight into the store: (i)–(xiv). The job is run here only against the
/// test database; it is not run against any environment in this slice ("apply" is the environment owner's step).
/// </summary>
[Collection(ProcurementMongoCollection.Name)]
public sealed class GrnLegacyPoLineRelinkTests(ProcurementMongoReplicaSet mongo) : PoLinkMongoTestBase(mongo)
{
    private const string Po = "PO-LEGACY";

    private GrnLegacyPoLineRelink Job(int chunkSize = GrnLegacyPoLineRelink.DefaultChunkSize, Func<GrnRelinkAttempt, CancellationToken, Task>? beforeWrite = null)
        => new(Mongo.Client, Database, chunkSize, beforeWrite);

    private IMongoCollection<BsonDocument> RawGrns => Database.GetCollection<BsonDocument>(GrnIndexConfiguration.GrnCollectionName);

    private IMongoCollection<BsonDocument> RawOrders => Database.GetCollection<BsonDocument>(RequisitionPoIndexConfiguration.PurchaseOrderCollectionName);

    private async Task<List<BsonDocument>> Snapshot()
    {
        var all = await RawGrns.Find(FilterDefinition<BsonDocument>.Empty).ToListAsync();
        all.AddRange(await RawOrders.Find(FilterDefinition<BsonDocument>.Empty).ToListAsync());
        all.AddRange(await Database.GetCollection<BsonDocument>(GrnIndexConfiguration.ReceiptGuardCollectionName).Find(FilterDefinition<BsonDocument>.Empty).ToListAsync());
        return all;
    }

    /// <summary>A receipt as a pre-DL-6 build wrote it (no poLineId check).</summary>
    private async Task<GoodsReceipt> Seed(string grnId, string poId, GrnStatus status = GrnStatus.Posted, Guid? tenant = null, Guid? company = null,
        bool deleted = false, params (string? PoLineId, string ItemId, string UomId, string Quantity)[] lines)
    {
        var receipt = new GoodsReceipt
        {
            TenantId = tenant ?? Tenant, LegalEntityId = company ?? LeA, GrnId = grnId, PoId = poId, WarehouseId = Warehouse, LocationId = Location,
            Status = status, PostingState = status == GrnStatus.Draft ? GrnPostingState.InProgress : GrnPostingState.Completed, IsDeleted = deleted,
            IdempotencyKey = "legacy-" + grnId, Version = 5,
            Lines = lines.Select((l, i) => new GrnLine
            {
                PoLineId = l.PoLineId, ItemId = l.ItemId, SkuId = Sku1, UomId = l.UomId, Quantity = l.Quantity,
                InventoryTransactionId = $"txn-{grnId}-{i}", LotId = $"lot-{grnId}-{i}"
            }).ToList()
        };
        await H.Grns.InsertOneAsync(receipt);
        return receipt;
    }

    private Task<GoodsReceipt> Grn(string grnId) => H.Grns.Find(x => x.GrnId == grnId).SingleAsync();

    /// <summary>The standard world: order 10 × Item1 (line 1) + 5 × Item2 (line 2), Approved (status never written pre-DL-6).</summary>
    private Task<PurchaseOrder> StandardOrder(string poId = Po, PoStatus status = PoStatus.Approved)
        => H.SeedOrder(poId, status, OrderLine("1", "10"), OrderLine("2", "5", Item2));

    // ── (i)–(iv), (vii): what is linked, what is reported; dry-run writes nothing ───────────────────────────────

    [Fact]
    public async Task ACP14_i_to_iv_vii_dry_run_counts_and_lists_every_unlinked_line_with_its_outcome_and_changes_nothing()
    {
        await StandardOrder();
        await H.SeedOrder("PO-TWIN", PoStatus.Approved, OrderLine("1", "5"), OrderLine("2", "5"));      // same item + unit twice
        await Seed("GRN-01", Po, lines: (null, Item1, "BOX", "4"));                                     // (i) empty, one candidate
        await Seed("GRN-02", Po, lines: ("99", Item2, "BOX", "1"));                                     // (ii) not a line of the order, one candidate
        await Seed("GRN-03", "PO-TWIN", lines: (null, Item1, "BOX", "1"));                              // (iii) two candidates
        await Seed("GRN-04", Po, lines: [(null, Item1, "EA", "1"), ("1", Item1, "BOX", "1")]);          // (iv) unit differs; second line already linked
        var before = await Snapshot();

        var report = await Job().RunAsync(GrnRelinkMode.DryRun);

        Assert.Equal(4, report.UnlinkedLines);
        Assert.Equal(4, report.UnlinkedReceipts);
        Assert.Equal(2, report.Linkable);
        Assert.Equal(0, report.Linked);
        Assert.Equal(GrnRelinkOutcome.Linkable, report.Rows.Single(r => r.GrnId == "GRN-01").Outcome);
        Assert.Equal("1", report.Rows.Single(r => r.GrnId == "GRN-01").TargetPoLineId);
        Assert.Equal("2", report.Rows.Single(r => r.GrnId == "GRN-02").TargetPoLineId);
        Assert.Equal(GrnRelinkOutcome.SeveralCandidates, report.Rows.Single(r => r.GrnId == "GRN-03").Outcome);
        Assert.Equal(GrnRelinkOutcome.NoCandidate, report.Rows.Single(r => r.GrnId == "GRN-04").Outcome);
        Assert.Equal(before, await Snapshot());                                                          // (vii) not one document changed
    }

    [Fact]
    public async Task ACP14_i_ii_iii_iv_apply_links_only_single_candidates()
    {
        await StandardOrder();
        await H.SeedOrder("PO-TWIN", PoStatus.Approved, OrderLine("1", "5"), OrderLine("2", "5"));
        await Seed("GRN-01", Po, lines: (null, Item1, "BOX", "4"));
        await Seed("GRN-02", Po, lines: ("99", Item2, "BOX", "1"));
        await Seed("GRN-03", "PO-TWIN", lines: (null, Item1, "BOX", "1"));
        await Seed("GRN-04", Po, lines: (null, Item1, "EA", "1"));

        var report = await Job().RunAsync(GrnRelinkMode.Apply);

        Assert.Equal(2, report.Linked);
        Assert.Equal("1", (await Grn("GRN-01")).Lines[0].PoLineId);
        Assert.Equal("2", (await Grn("GRN-02")).Lines[0].PoLineId);
        Assert.Null((await Grn("GRN-03")).Lines[0].PoLineId);
        Assert.Null((await Grn("GRN-04")).Lines[0].PoLineId);
    }

    // ── (v), (vi): out of scope receipts, other company / tenant ───────────────────────────────────────────────

    [Fact]
    public async Task ACP14_v_vi_drafts_reversed_deleted_and_other_company_or_tenant_receipts_are_neither_counted_nor_changed()
    {
        var otherTenant = Guid.NewGuid();
        await StandardOrder();
        await Seed("GRN-DRAFT", Po, GrnStatus.Draft, lines: (null, Item1, "BOX", "1"));
        await Seed("GRN-REV", Po, GrnStatus.Reversed, lines: (null, Item1, "BOX", "1"));
        await Seed("GRN-DEL", Po, deleted: true, lines: (null, Item1, "BOX", "1"));
        // the same poId in another company and another tenant — there is NO order of that code in their scope
        await Seed("GRN-LEB", Po, company: LeB, lines: (null, Item1, "BOX", "1"));
        await Seed("GRN-TEN", Po, tenant: otherTenant, lines: (null, Item1, "BOX", "1"));
        var before = await Snapshot();

        var dry = await Job().RunAsync(GrnRelinkMode.DryRun);
        Assert.DoesNotContain(dry.Rows, r => r.GrnId is "GRN-DRAFT" or "GRN-REV" or "GRN-DEL");
        Assert.Equal(GrnRelinkOutcome.OrderNotFound, dry.Rows.Single(r => r.GrnId == "GRN-LEB").Outcome);
        Assert.Equal(GrnRelinkOutcome.OrderNotFound, dry.Rows.Single(r => r.GrnId == "GRN-TEN").Outcome);

        var apply = await Job().RunAsync(GrnRelinkMode.Apply);

        Assert.Equal(0, apply.Linked);
        Assert.Equal(before, await Snapshot());
    }

    // ── (viii), (ix), (x), (xi): apply, verify, status, what is never touched ──────────────────────────────────

    [Fact]
    public async Task ACP14_viii_apply_then_verify_finds_no_linkable_line_and_a_second_apply_changes_nothing()
    {
        await StandardOrder();
        await Seed("GRN-01", Po, lines: (null, Item1, "BOX", "4"));
        await Seed("GRN-02", Po, lines: (null, Item1, "EA", "1"));                                     // stays unlinked (reported)

        Assert.Equal(1, (await Job().RunAsync(GrnRelinkMode.Apply)).Linked);
        var verify = await Job().RunAsync(GrnRelinkMode.Verify);
        Assert.Equal(0, verify.Linkable);
        Assert.True(verify.Passed);
        Assert.Equal(1, verify.UnlinkedLines);                                                          // the no-candidate line is still reported

        var snapshot = await Snapshot();
        var second = await Job().RunAsync(GrnRelinkMode.Apply);
        Assert.Equal(0, second.Linked);
        Assert.Empty(second.StatusChanges);
        Assert.Equal(snapshot, await Snapshot());
    }

    [Fact]
    public async Task ACP14_ix_after_apply_the_order_status_counts_only_linked_lines_and_closed_or_cancelled_or_draft_orders_keep_theirs()
    {
        await StandardOrder();
        await Seed("GRN-01", Po, lines: (null, Item2, "BOX", "5"));                                    // line 2 full once linked
        await Seed("GRN-02", Po, lines: (null, Item1, "EA", "10"));                                    // no candidate: does NOT fill line 1
        await H.SeedOrder("PO-CLOSED", PoStatus.Closed, OrderLine("1", "10"));
        await H.SeedOrder("PO-CANCELLED", PoStatus.Cancelled, OrderLine("1", "10"));
        await H.SeedOrder("PO-DRAFT", PoStatus.Draft, OrderLine("1", "10"));
        await Seed("GRN-C", "PO-CLOSED", lines: (null, Item1, "BOX", "10"));
        await Seed("GRN-X", "PO-CANCELLED", lines: (null, Item1, "BOX", "10"));
        await Seed("GRN-D", "PO-DRAFT", lines: (null, Item1, "BOX", "10"));
        var closed = await H.Order("PO-CLOSED");
        var cancelled = await H.Order("PO-CANCELLED");
        var draft = await H.Order("PO-DRAFT");
        var order = await H.Order(Po);

        var dry = await Job().RunAsync(GrnRelinkMode.DryRun);
        Assert.Equal(new GrnRelinkStatusChange(Tenant, LeA, Po, PoStatus.Approved, PoStatus.PartiallyReceived), Assert.Single(dry.StatusChanges));

        await Job().RunAsync(GrnRelinkMode.Apply);

        var after = await H.Order(Po);
        Assert.Equal(PoStatus.PartiallyReceived, after.Status);                                         // not Received: GRN-02 is not counted
        Assert.Equal(order.Version + 1, after.Version);
        foreach (var untouched in new[] { closed, cancelled, draft })
        {
            var now = await H.Order(untouched.PoId);
            Assert.Equal(untouched.Status, now.Status);
            Assert.Equal(untouched.Version, now.Version);
        }
    }

    [Fact]
    public async Task ACP14_x_quantities_transactions_lots_status_posting_state_and_the_guard_are_not_changed()
    {
        await StandardOrder();
        var seeded = await Seed("GRN-01", Po, lines: [(null, Item1, "BOX", "4"), (null, Item2, "BOX", "2")]);
        await H.Guards.InsertOneAsync(new GrnPoReceiptGuard
        {
            Id = GrnPoReceiptGuard.IdOf(Tenant, LeA, Po), TenantId = Tenant, LegalEntityId = LeA, PoId = Po, Version = 7, UpdatedAt = DateTimeOffset.UtcNow
        });
        var guard = (await H.Guard(Po))!;

        await Job().RunAsync(GrnRelinkMode.Apply);

        var after = await Grn("GRN-01");
        Assert.Equal(new[] { "1", "2" }, after.Lines.Select(l => l.PoLineId));
        Assert.Equal(seeded.Lines.Select(l => (l.Quantity, l.InventoryTransactionId, l.LotId, l.ItemId, l.SkuId, l.UomId)),
            after.Lines.Select(l => (l.Quantity, l.InventoryTransactionId, l.LotId, l.ItemId, l.SkuId, l.UomId)));
        Assert.Equal(GrnStatus.Posted, after.Status);
        Assert.Equal(GrnPostingState.Completed, after.PostingState);
        var guardAfter = (await H.Guard(Po))!;
        Assert.Equal((guard.Version, guard.UpdatedAt), (guardAfter.Version, guardAfter.UpdatedAt));
        Assert.Equal(0, Upstream.CallCount);                                                            // no stock client call
    }

    [Fact]
    public async Task ACP14_xi_after_apply_the_picker_and_the_quantity_rule_count_the_linked_quantity()
    {
        await StandardOrder(status: PoStatus.Approved);
        await Seed("GRN-01", Po, lines: (null, Item1, "BOX", "10"));
        var beforeLink = await H.PoLines(Po);
        Assert.Equal(0m, GrnPoLinkRules.Parse(beforeLink.Data!.Lines.Single(l => l.PoLineId == "1").ReceivedQuantity));

        await Job().RunAsync(GrnRelinkMode.Apply);

        var picker = await H.PoLines(Po);
        var line = picker.Data!.Lines.Single(l => l.PoLineId == "1");
        Assert.Equal(10m, GrnPoLinkRules.Parse(line.ReceivedQuantity));
        Assert.True(line.Completed);
        var over = await H.Record("k-after-link", Po, Line("1", "1"));
        Assert.Equal(422, over.StatusCode);
        Assert.Contains(GrnPoLinkErrorCodes.PoQuantityExceeded, over.Errors);
    }

    // ── (xii), (xiii): per-order transactions and retries ──────────────────────────────────────────────────────

    [Fact]
    public async Task ACP14_xii_an_order_whose_write_keeps_failing_is_rolled_back_alone_and_reported_the_others_are_linked()
    {
        await StandardOrder("PO-1");
        await StandardOrder("PO-2");
        await Seed("GRN-A1", "PO-1", lines: (null, Item1, "BOX", "1"));
        var second = await Seed("GRN-A2", "PO-1", lines: (null, Item1, "BOX", "1"));
        await Seed("GRN-B1", "PO-2", lines: (null, Item1, "BOX", "1"));
        var po1 = await H.Order("PO-1");

        // every attempt for PO-1: another writer moves GRN-A2 on — GRN-A1 is written first in the transaction, then A2 fails
        var report = await Job(beforeWrite: async (attempt, _) =>
        {
            if (attempt.PoId == "PO-1")
            {
                await H.Grns.UpdateOneAsync(x => x.Id == second.Id, Builders<GoodsReceipt>.Update.Inc(x => x.Version, 1));
            }
        }).RunAsync(GrnRelinkMode.Apply);

        Assert.Equal(new GrnRelinkConflict(Tenant, LeA, "PO-1"), Assert.Single(report.Conflicts));
        var a1 = await Grn("GRN-A1");
        Assert.Null(a1.PoLineId());
        Assert.Equal(5, a1.Version);                                                                    // rolled back with the order's transaction
        Assert.Null((await Grn("GRN-A2")).PoLineId());
        Assert.Equal(po1.Version, (await H.Order("PO-1")).Version);
        Assert.Equal("1", (await Grn("GRN-B1")).PoLineId());
        Assert.False((await Job().RunAsync(GrnRelinkMode.Verify)).Passed);
    }

    [Theory]
    [InlineData(1, true)]
    [InlineData(4, false)]
    public async Task ACP14_xiii_a_conflict_is_read_again_and_retried_four_in_a_row_is_reported_and_the_next_apply_links_it(int conflicts, bool linkedInFirstRun)
    {
        var seeded = await Seed("GRN-01", Po, lines: (null, Item1, "BOX", "4"));
        await StandardOrder();
        var injected = 0;

        var report = await Job(beforeWrite: async (_, _) =>
        {
            if (++injected <= conflicts)
            {
                await H.Grns.UpdateOneAsync(x => x.Id == seeded.Id, Builders<GoodsReceipt>.Update.Inc(x => x.Version, 1));
            }
        }).RunAsync(GrnRelinkMode.Apply);

        Assert.Equal(linkedInFirstRun, (await Grn("GRN-01")).PoLineId() == "1");
        Assert.Equal(linkedInFirstRun ? 0 : 1, report.Conflicts.Count);
        if (!linkedInFirstRun)
        {
            Assert.Equal(1, (await Job().RunAsync(GrnRelinkMode.Apply)).Linked);
            Assert.Equal("1", (await Grn("GRN-01")).PoLineId());
        }

        Assert.True((await Job().RunAsync(GrnRelinkMode.Verify)).Passed);
    }

    // ── (xiv): chunks ──────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task ACP14_xiv_dry_run_in_chunks_of_two_counts_the_same_as_one_chunk()
    {
        for (var i = 1; i <= 5; i++)
        {
            await StandardOrder($"PO-{i}");
            await Seed($"GRN-{i}", $"PO-{i}", lines: [(null, Item1, "BOX", "1"), (null, Item2, "EA", "1")]);
        }

        var whole = await Job().RunAsync(GrnRelinkMode.DryRun);
        var chunked = await Job(chunkSize: 2).RunAsync(GrnRelinkMode.DryRun);

        Assert.Equal(10, whole.UnlinkedLines);
        Assert.Equal((whole.UnlinkedLines, whole.Linkable, whole.UnlinkedReceipts), (chunked.UnlinkedLines, chunked.Linkable, chunked.UnlinkedReceipts));
        Assert.Single(whole.Progress);
        Assert.Equal(3, chunked.Progress.Count);                                                        // 2 + 2 + 1
        Assert.Equal("PO-5", chunked.Progress[^1].LastPoId);
    }
}

internal static class RelinkTestExtensions
{
    /// <summary>The first line's order line id.</summary>
    public static string? PoLineId(this GoodsReceipt receipt) => receipt.Lines[0].PoLineId;
}
