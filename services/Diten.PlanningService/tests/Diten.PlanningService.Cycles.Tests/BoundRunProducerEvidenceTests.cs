using Diten.BuildingBlocks.Eventing;
using Diten.PlanningService.Application.Features.DemandPlanning;
using Diten.PlanningService.Domain.Features.DemandPlanning;
using Diten.PlanningService.Infrastructure.Features.DemandPlanning;
using Diten.PlanningService.Persistence.Features.DemandPlanning;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;
using Xunit;

namespace Diten.PlanningService.Cycles.Tests;

// MOD-0188 DL-3 (bound-run 1.0.0 producer side): the binding is supplied by the
// seam's test twin; the durable MOD-0189 binding is out of scope (AC-BR18).
public sealed partial class PublishedRevisionMongoIntegrationTests
{
    private sealed class BindingTwin : IBoundRunBindingReader
    {
        private readonly Dictionary<Guid, BoundRunBinding> _bindings = new();
        public BoundRunBindingLookupOutcome Mode { get; set; } = BoundRunBindingLookupOutcome.Bound;
        public Guid? AnswerWithRun { get; set; }
        public bool Throws { get; set; }
        public int Calls { get; private set; }

        public void Bind(BoundRunBinding binding) => _bindings[binding.RunId] = binding;

        public Task<BoundRunBindingLookup> ReadAsync(Guid tenantId, Guid legalEntityId,
            Guid runId, Guid skuId, Guid warehouseId, CancellationToken cancellationToken)
        {
            Calls++;
            if (Throws) throw new InvalidOperationException("Binding twin outage.");
            _bindings.TryGetValue(AnswerWithRun ?? runId, out var binding);
            // Every answer carries the stored binding object, even a negative one:
            // the reader must honour the outcome, not the presence of a binding.
            var outcome = binding is null && Mode == BoundRunBindingLookupOutcome.Bound
                ? BoundRunBindingLookupOutcome.NotBound : Mode;
            return Task.FromResult(new BoundRunBindingLookup(outcome, binding));
        }
    }

    private sealed class FixedReadAuthority(SnapshotReadAuthorityEvidence evidence)
        : IInternalSnapshotReadAuthority
    {
        public Task<SnapshotReadAuthorityEvidence> VerifyAsync(Guid tenantId,
            Guid legalEntityId, Guid revisionId, Guid actorId,
            CancellationToken cancellationToken) => Task.FromResult(evidence);
    }

    private sealed record BoundFixtureData(DemandRevisionDraft Draft,
        PublishedRevisionManifest BindingTimeManifest, ManualDraftMongoStore Drafts,
        PublishedRevisionMongoStore Published, DemandPlanningMongoContext Context);

    private static readonly IConfiguration BoundCursorConfiguration =
        new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["DemandPlanning:SnapshotCursorSigningKey"] =
                "MOD0188-test-only-cursor-signing-key-32-bytes"
        }).Build();

    private static DemandRevisionDraft WarehouseDraft(Guid tenant, Guid legalEntity,
        Guid creator, IReadOnlyList<string> warehouses, DateOnly? firstWeekOverride = null)
    {
        var firstWeek = firstWeekOverride ?? FirstWeek;
        var cycle = new PlanningCycle
        {
            Id = Guid.NewGuid(), TenantId = tenant, LegalEntityId = legalEntity,
            AsOfDate = firstWeek.AddDays(-3), CalendarId = "ISO-8601",
            CalendarVersion = "1", TimeZoneId = "Asia/Baku",
            HorizonStart = firstWeek, HorizonEnd = firstWeek.AddDays(363),
            PlanningPeriodKey = firstWeek.ToString("yyyy-MM-dd"),
            Weeks = Enumerable.Range(0, 52).Select(index => new PlanningWeek
            {
                Number = index + 1, WeekStart = firstWeek.AddDays(index * 7),
                WeekEnd = firstWeek.AddDays(index * 7 + 6)
            }).ToList()
        };
        var series = warehouses.Select((warehouse, seriesIndex) => new VerifiedDraftSeries(
            Guid.NewGuid(), warehouse, "EA", Enumerable.Range(1, 52).Select(number =>
                new ManualDraftWeekInput(number, firstWeek.AddDays((number - 1) * 7),
                    firstWeek.AddDays((number - 1) * 7 + 6), DraftWeekValueKind.Known,
                    10m + seriesIndex)).ToArray())).ToArray();
        return Assert.IsType<DemandRevisionDraft>(ManualDraftFactory.Create(cycle,
            tenant, legalEntity, creator, "Verified manual fixture", Now, series).Data);
    }

    private static async Task<BoundFixtureData> BoundFixture(
        IReadOnlyList<string> warehouses, bool supersede, string databaseName = "mod0188_tests")
    {
        var (drafts, published, context) = Open(databaseName: databaseName);
        var tenant = Guid.NewGuid(); var legalEntity = Guid.NewGuid();
        var creator = Guid.NewGuid(); var reviewer = Guid.NewGuid();
        var draft = WarehouseDraft(tenant, legalEntity, creator, warehouses);
        await Approve(drafts, draft, creator, reviewer);
        Assert.Equal(PublishOutcome.Published,
            (await Publish(published, draft, reviewer)).Outcome);
        // The binding is taken while the revision is Published (contract §7 item 3).
        var manifest = (await published.ReadSnapshotAsync(tenant, legalEntity,
            draft.Id, default))!.Value.Manifest;
        if (supersede)
        {
            var replacement = Draft(tenant, legalEntity, Guid.NewGuid(), FirstWeek);
            await Approve(drafts, replacement, replacement.CreatedBy, Guid.NewGuid());
            Assert.Equal(PublishOutcome.Published,
                (await Publish(published, replacement, Guid.NewGuid())).Outcome);
        }
        return new(draft, manifest, drafts, published, context);
    }

    private static BoundRunBinding BindingOf(PublishedRevisionManifest manifest,
        Guid runId, Guid skuId, Guid warehouseId) =>
        new(runId, manifest.TenantId, manifest.LegalEntityId, manifest.PlanningCycleId,
            manifest.RevisionId, manifest.StateVersion, manifest.ContentVersion,
            new BoundRunDemandIntegrity(manifest.ChecksumScheme, manifest.Checksum),
            manifest.ExpectedRowCount, skuId, warehouseId);

    private static BoundRunDemandReader BoundReader(PublishedRevisionMongoStore published,
        IBoundRunBindingReader seam, IInternalSnapshotReadAuthority userAuthority,
        TimeProvider? clock = null) =>
        new(seam, userAuthority, published, BoundCursorConfiguration,
            clock ?? new TestClock(Now));

    private static (Guid SkuId, Guid WarehouseId) UuidSeries(DemandRevisionDraft draft,
        int index) => (draft.Series[index].SkuId, Guid.Parse(draft.Series[index].WarehouseId));

    private static void AssertNoContent(BoundRunReadResult result, BoundRunReadOutcome expected)
    {
        Assert.Equal(expected, result.Outcome);
        Assert.Null(result.Page);
    }

    // AC-D30, AC-D36 (system actor), AC-D37 (a); sabotage S-1, S-10.
    [ManualDraftMongoFact]
    public async Task BoundRun_SupersededContent_OnlyThroughVerifiedBindingForItsOwnSeries()
    {
        var fixture = await BoundFixture([Guid.NewGuid().ToString("D"),
            Guid.NewGuid().ToString("D")], supersede: true);
        var draft = fixture.Draft;
        var (sku, warehouse) = UuidSeries(draft, 0);
        var (otherSku, otherWarehouse) = UuidSeries(draft, 1);
        var run = Guid.NewGuid(); var otherRun = Guid.NewGuid();
        var twin = new BindingTwin();
        twin.Bind(BindingOf(fixture.BindingTimeManifest, run, sku, warehouse));
        twin.Bind(BindingOf(fixture.BindingTimeManifest, otherRun, otherSku, otherWarehouse));
        var reader = BoundReader(fixture.Published, twin, new ReadAuthority([draft]));
        var system = BoundRunReadActor.System(Guid.NewGuid());
        Task<BoundRunReadResult> Read(Guid runId, Guid skuId, Guid warehouseId) =>
            reader.ReadPageAsync(draft.TenantId, draft.LegalEntityId, runId, skuId,
                warehouseId, system, null, null, default);

        // Positive control: the bound run reads its own Superseded series only.
        var found = await Read(run, sku, warehouse);
        Assert.Equal(BoundRunReadOutcome.Found, found.Outcome);
        Assert.Equal(DemandRevisionState.Superseded, found.Page!.State);
        Assert.Equal(draft.Id, found.Page.RevisionId);
        Assert.Equal(52, found.Page.Rows.Count);
        Assert.All(found.Page.Rows, row =>
        {
            Assert.Equal(sku, row.SkuId);
            Assert.Equal(draft.Series[0].WarehouseId, row.WarehouseId);
        });
        Assert.Null(found.Page.NextCursor);

        // Series outside the binding (present in the revision) gives no content.
        AssertNoContent(await Read(run, otherSku, otherWarehouse), BoundRunReadOutcome.OutOfSeries);
        // No binding at all.
        AssertNoContent(await Read(Guid.NewGuid(), sku, warehouse), BoundRunReadOutcome.NotBound);
        // Another run's binding answered for this run.
        twin.AnswerWithRun = otherRun;
        AssertNoContent(await Read(run, otherSku, otherWarehouse), BoundRunReadOutcome.BindingMismatch);
        twin.AnswerWithRun = null;
        // Negative seam answers that still carry a stale binding object.
        twin.Mode = BoundRunBindingLookupOutcome.NotBound;
        AssertNoContent(await Read(run, sku, warehouse), BoundRunReadOutcome.NotBound);
        twin.Mode = BoundRunBindingLookupOutcome.RunRevisionMismatch;
        AssertNoContent(await Read(run, sku, warehouse), BoundRunReadOutcome.BindingMismatch);
        twin.Mode = BoundRunBindingLookupOutcome.ScopeRevoked;
        AssertNoContent(await Read(run, sku, warehouse), BoundRunReadOutcome.ScopeRevoked);
        twin.Mode = BoundRunBindingLookupOutcome.SourceUnavailable;
        AssertNoContent(await Read(run, sku, warehouse), BoundRunReadOutcome.AuthorityUnavailable);
        twin.Mode = BoundRunBindingLookupOutcome.Bound;
        twin.Throws = true;
        AssertNoContent(await Read(run, sku, warehouse), BoundRunReadOutcome.AuthorityUnavailable);

        // Production registration (CCC-26): the unconfigured seam never binds.
        var production = BoundReader(fixture.Published, new UnconfiguredBoundRunBindingReader(),
            new ReadAuthority([draft]));
        AssertNoContent(await production.ReadPageAsync(draft.TenantId, draft.LegalEntityId,
            run, sku, warehouse, system, null, null, default), BoundRunReadOutcome.NotBound);
    }

    // AC-D30, AC-D37 (a): every binding field is checked against the snapshot.
    [ManualDraftMongoFact]
    public async Task BoundRun_BindingFieldsAreReverifiedAgainstTheSnapshot()
    {
        var fixture = await BoundFixture([Guid.NewGuid().ToString("D")], supersede: false);
        var draft = fixture.Draft;
        var (sku, warehouse) = UuidSeries(draft, 0);
        var run = Guid.NewGuid();
        var exact = BindingOf(fixture.BindingTimeManifest, run, sku, warehouse);
        var system = BoundRunReadActor.System(Guid.NewGuid());
        async Task<BoundRunReadResult> ReadWith(BoundRunBinding binding)
        {
            var twin = new BindingTwin { AnswerWithRun = binding.RunId };
            twin.Bind(binding);
            return await BoundReader(fixture.Published, twin, new ReadAuthority([draft]))
                .ReadPageAsync(draft.TenantId, draft.LegalEntityId, run, sku, warehouse,
                    system, null, null, default);
        }

        Assert.Equal(BoundRunReadOutcome.Found, (await ReadWith(exact)).Outcome);
        var otherDigest = new string(exact.DemandIntegrity.Digest.Reverse().ToArray());
        AssertNoContent(await ReadWith(exact with
        {
            DemandIntegrity = exact.DemandIntegrity with { Digest = otherDigest }
        }), BoundRunReadOutcome.BindingMismatch);
        AssertNoContent(await ReadWith(exact with
        {
            DemandIntegrity = exact.DemandIntegrity with { DefinitionId = "MOD0188-CANONICAL-2/SHA-256" }
        }), BoundRunReadOutcome.BindingMismatch);
        AssertNoContent(await ReadWith(exact with
        {
            DemandIntegrity = exact.DemandIntegrity with { Digest = exact.DemandIntegrity.Digest.ToLowerInvariant() }
        }), BoundRunReadOutcome.BindingMismatch);
        AssertNoContent(await ReadWith(exact with { DemandContentVersion = exact.DemandContentVersion + 1 }),
            BoundRunReadOutcome.BindingMismatch);
        AssertNoContent(await ReadWith(exact with { DemandStateVersion = exact.DemandStateVersion + 1 }),
            BoundRunReadOutcome.BindingMismatch);
        AssertNoContent(await ReadWith(exact with { PlanningCycleId = Guid.NewGuid() }),
            BoundRunReadOutcome.BindingMismatch);
        AssertNoContent(await ReadWith(exact with { DemandRevisionId = Guid.NewGuid() }),
            BoundRunReadOutcome.NotFound);
        AssertNoContent(await ReadWith(exact with { TenantId = Guid.NewGuid() }),
            BoundRunReadOutcome.BindingMismatch);
        AssertNoContent(await ReadWith(exact with { LegalEntityId = Guid.NewGuid() }),
            BoundRunReadOutcome.BindingMismatch);
        AssertNoContent(await ReadWith(exact with { RunId = Guid.NewGuid() }),
            BoundRunReadOutcome.BindingMismatch);

        // Invalidated content stays on the audit path, binding or not.
        Assert.Equal(InvalidationOutcome.Invalidated, (await Invalidate(Invalidator(draft,
            fixture.Drafts, fixture.Published, fixture.Context), draft)).Outcome);
        AssertNoContent(await ReadWith(exact), BoundRunReadOutcome.StateDenied);
    }

    // AC-D31: page limits, cursor binding and the expected row count; S-3, S-4, S-5.
    [ManualDraftMongoFact]
    public async Task BoundRun_PageSizeCursorAndExpectedRowCountGuards()
    {
        var fixture = await BoundFixture([Guid.NewGuid().ToString("D")], supersede: true);
        var draft = fixture.Draft;
        var (sku, warehouse) = UuidSeries(draft, 0);
        var run = Guid.NewGuid(); var sameRevisionRun = Guid.NewGuid();
        var twin = new BindingTwin();
        twin.Bind(BindingOf(fixture.BindingTimeManifest, run, sku, warehouse));
        twin.Bind(BindingOf(fixture.BindingTimeManifest, sameRevisionRun, sku, warehouse));
        var clock = new TestClock(Now);
        var reader = BoundReader(fixture.Published, twin, new ReadAuthority([draft]), clock);
        var system = BoundRunReadActor.System(Guid.NewGuid());
        Task<BoundRunReadResult> Read(Guid runId, int? size, string? cursor) =>
            reader.ReadPageAsync(draft.TenantId, draft.LegalEntityId, runId, sku,
                warehouse, system, size, cursor, default);

        Assert.Equal(200, IInternalBoundRunDemandReader.DefaultPageSize);
        Assert.Equal(500, IInternalBoundRunDemandReader.MaximumPageSize);
        AssertNoContent(await Read(run, 501, null), BoundRunReadOutcome.InvalidPageSize);
        AssertNoContent(await Read(run, 0, null), BoundRunReadOutcome.InvalidPageSize);
        var maximum = await Read(run, 500, null);
        Assert.Equal(BoundRunReadOutcome.Found, maximum.Outcome);
        Assert.Equal(52, maximum.Page!.Rows.Count);
        var defaulted = await Read(run, null, null);
        Assert.Equal(52, defaulted.Page!.Rows.Count);
        Assert.Null(defaulted.Page.NextCursor);

        var first = await Read(run, 10, null);
        var cursor = Assert.IsType<string>(first.Page!.NextCursor);
        var second = await Read(run, 10, cursor);
        Assert.Equal(BoundRunReadOutcome.Found, second.Outcome);
        Assert.Equal(11, second.Page!.Rows[0].WeekNumber);

        var dot = cursor.IndexOf('.');
        var tampered = cursor[..(dot + 1)] + (cursor[dot + 1] == 'A' ? "B" : "A") + cursor[(dot + 2)..];
        AssertNoContent(await Read(run, 10, tampered), BoundRunReadOutcome.InvalidCursor);
        AssertNoContent(await Read(sameRevisionRun, 10, cursor), BoundRunReadOutcome.InvalidCursor);
        AssertNoContent(await Read(run, 11, cursor), BoundRunReadOutcome.InvalidCursor);
        clock.Now = Now.AddMinutes(31);
        AssertNoContent(await Read(run, 10, cursor), BoundRunReadOutcome.InvalidCursor);
        clock.Now = Now.AddMinutes(29);
        Assert.Equal(BoundRunReadOutcome.Found, (await Read(run, 10, cursor)).Outcome);

        // Total rows must equal the bound demandExpectedRowCount: no partial page.
        var countTwin = new BindingTwin();
        var countReader = BoundReader(fixture.Published, countTwin, new ReadAuthority([draft]));
        foreach (var delta in new[] { 1, -1 })
        {
            countTwin.Bind(BindingOf(fixture.BindingTimeManifest, run, sku, warehouse) with
            {
                DemandExpectedRowCount = fixture.BindingTimeManifest.ExpectedRowCount + delta
            });
            AssertNoContent(await countReader.ReadPageAsync(draft.TenantId,
                draft.LegalEntityId, run, sku, warehouse, system, 10, null, default),
                BoundRunReadOutcome.RowCountMismatch);
        }
    }

    // AC-D31: a cursor from another series of the same revision is refused.
    [ManualDraftMongoFact]
    public async Task BoundRun_CursorCannotCrossSeriesOrSnapshotReader()
    {
        var fixture = await BoundFixture([Guid.NewGuid().ToString("D"),
            Guid.NewGuid().ToString("D")], supersede: false);
        var draft = fixture.Draft;
        var first = UuidSeries(draft, 0); var second = UuidSeries(draft, 1);
        var runA = Guid.NewGuid(); var runB = Guid.NewGuid();
        var twin = new BindingTwin();
        twin.Bind(BindingOf(fixture.BindingTimeManifest, runA, first.SkuId, first.WarehouseId));
        twin.Bind(BindingOf(fixture.BindingTimeManifest, runB, second.SkuId, second.WarehouseId));
        var reader = BoundReader(fixture.Published, twin, new ReadAuthority([draft]));
        var system = BoundRunReadActor.System(Guid.NewGuid());
        var pageA = await reader.ReadPageAsync(draft.TenantId, draft.LegalEntityId, runA,
            first.SkuId, first.WarehouseId, system, 10, null, default);
        var cursorA = Assert.IsType<string>(pageA.Page!.NextCursor);
        AssertNoContent(await reader.ReadPageAsync(draft.TenantId, draft.LegalEntityId, runB,
            second.SkuId, second.WarehouseId, system, 10, cursorA, default),
            BoundRunReadOutcome.InvalidCursor);
        var snapshot = await Reader(fixture.Published, draft).ReadPageAsync(draft.TenantId,
            draft.LegalEntityId, draft.Id, Guid.NewGuid(), 10, null, default);
        var snapshotCursor = Assert.IsType<string>(snapshot.Data!.NextCursor);
        AssertNoContent(await reader.ReadPageAsync(draft.TenantId, draft.LegalEntityId, runA,
            first.SkuId, first.WarehouseId, system, 10, snapshotCursor, default),
            BoundRunReadOutcome.InvalidCursor);
    }

    // AC-D37 (a): the seam is asked before every page; S-12.
    [ManualDraftMongoFact]
    public async Task BoundRun_SeamIsAskedBeforeEveryPage()
    {
        var fixture = await BoundFixture([Guid.NewGuid().ToString("D")], supersede: true);
        var draft = fixture.Draft;
        var (sku, warehouse) = UuidSeries(draft, 0);
        var run = Guid.NewGuid();
        var twin = new BindingTwin();
        twin.Bind(BindingOf(fixture.BindingTimeManifest, run, sku, warehouse));
        var reader = BoundReader(fixture.Published, twin, new ReadAuthority([draft]));
        var system = BoundRunReadActor.System(Guid.NewGuid());
        var pages = 0; var rows = 0; string? cursor = null;
        do
        {
            var page = await reader.ReadPageAsync(draft.TenantId, draft.LegalEntityId, run,
                sku, warehouse, system, 10, cursor, default);
            Assert.Equal(BoundRunReadOutcome.Found, page.Outcome);
            pages++; rows += page.Page!.Rows.Count;
            cursor = page.Page.NextCursor;
        } while (cursor is not null);
        Assert.Equal(6, pages);
        Assert.Equal(52, rows);
        Assert.Equal(6, twin.Calls);

        var firstPage = await reader.ReadPageAsync(draft.TenantId, draft.LegalEntityId, run,
            sku, warehouse, system, 10, null, default);
        var next = Assert.IsType<string>(firstPage.Page!.NextCursor);
        foreach (var mode in new[] { BoundRunBindingLookupOutcome.ScopeRevoked,
                     BoundRunBindingLookupOutcome.RunRevisionMismatch,
                     BoundRunBindingLookupOutcome.NotBound })
        {
            twin.Mode = mode;
            var denied = await reader.ReadPageAsync(draft.TenantId, draft.LegalEntityId, run,
                sku, warehouse, system, 10, next, default);
            Assert.NotEqual(BoundRunReadOutcome.Found, denied.Outcome);
            Assert.Null(denied.Page);
        }
    }

    // AC-D36: inside a user request the user is the reader; S-10 (system series limit).
    [ManualDraftMongoFact]
    public async Task BoundRun_UserReaderNeedsPermissionScopeAndSeries_SystemReaderOnlyBoundSeries()
    {
        var fixture = await BoundFixture([Guid.NewGuid().ToString("D"),
            Guid.NewGuid().ToString("D")], supersede: true);
        var draft = fixture.Draft;
        var (sku, warehouse) = UuidSeries(draft, 0);
        var (otherSku, otherWarehouse) = UuidSeries(draft, 1);
        var run = Guid.NewGuid();
        var twin = new BindingTwin();
        twin.Bind(BindingOf(fixture.BindingTimeManifest, run, sku, warehouse));
        var user = BoundRunReadActor.User(Guid.NewGuid());
        Task<BoundRunReadResult> ReadAs(IInternalSnapshotReadAuthority authority,
            BoundRunReadActor actor, Guid skuId, Guid warehouseId) =>
            BoundReader(fixture.Published, twin, authority).ReadPageAsync(draft.TenantId,
                draft.LegalEntityId, run, skuId, warehouseId, actor, null, null, default);

        Assert.Equal(BoundRunReadOutcome.Found,
            (await ReadAs(new ReadAuthority([draft]), user, sku, warehouse)).Outcome);
        AssertNoContent(await ReadAs(new ReadAuthority([draft], hasPermission: false),
            user, sku, warehouse), BoundRunReadOutcome.PermissionDenied);
        AssertNoContent(await ReadAs(new ReadAuthority([draft], sourceAvailable: false),
            user, sku, warehouse), BoundRunReadOutcome.AuthorityUnavailable);
        AssertNoContent(await ReadAs(new ReadAuthority([draft], inScope: false),
            user, sku, warehouse), BoundRunReadOutcome.NotFound);
        // The user's current scope no longer contains the bound series.
        var narrowed = new FixedReadAuthority(new SnapshotReadAuthorityEvidence(true, true,
            true, draft.TenantId, draft.LegalEntityId, draft.Id,
            [(otherSku, draft.Series[1].WarehouseId)]));
        AssertNoContent(await ReadAs(narrowed, user, sku, warehouse), BoundRunReadOutcome.NotFound);
        // Permission and current scope do not widen a bound read beyond the run's series.
        AssertNoContent(await ReadAs(new ReadAuthority([draft]), user, otherSku, otherWarehouse),
            BoundRunReadOutcome.OutOfSeries);

        // Outside a request: system actor, bound series only, no user authority needed.
        var system = BoundRunReadActor.System(Guid.NewGuid());
        var closedUserAuthority = new ReadAuthority([draft], sourceAvailable: false);
        Assert.Equal(BoundRunReadOutcome.Found,
            (await ReadAs(closedUserAuthority, system, sku, warehouse)).Outcome);
        AssertNoContent(await ReadAs(closedUserAuthority, system, otherSku, otherWarehouse),
            BoundRunReadOutcome.OutOfSeries);
        AssertNoContent(await ReadAs(closedUserAuthority, system, sku, otherWarehouse),
            BoundRunReadOutcome.OutOfSeries);
        AssertNoContent(await ReadAs(closedUserAuthority, BoundRunReadActor.System(Guid.Empty),
            sku, warehouse), BoundRunReadOutcome.NotFound);
    }

    // AC-D34: a producer warehouse text that is not a UUID fails closed at the boundary.
    [ManualDraftMongoFact]
    public async Task BoundRun_NonUuidProducerWarehouse_FailsClosed()
    {
        var fixture = await BoundFixture(["WH-1"], supersede: true);
        var draft = fixture.Draft;
        var sku = draft.Series[0].SkuId;
        var run = Guid.NewGuid();
        var twin = new BindingTwin();
        var someWarehouse = Guid.NewGuid();
        twin.Bind(BindingOf(fixture.BindingTimeManifest, run, sku, someWarehouse));
        var result = await BoundReader(fixture.Published, twin, new ReadAuthority([draft]))
            .ReadPageAsync(draft.TenantId, draft.LegalEntityId, run, sku, someWarehouse,
                BoundRunReadActor.System(Guid.NewGuid()), null, null, default);
        AssertNoContent(result, BoundRunReadOutcome.InvalidWarehouseId);
    }

    // AC-D34 / AC-D35: the digest is verified over the producer's own bytes; the
    // warehouse text is matched by UUID value and never reformatted; S-8.
    [ManualDraftMongoFact]
    public async Task BoundRun_DigestUsesProducerBytesWithoutWarehouseReformatting()
    {
        var warehouse = Guid.NewGuid();
        var producerText = warehouse.ToString("D").ToUpperInvariant();
        var fixture = await BoundFixture([producerText], supersede: true);
        var draft = fixture.Draft;
        var sku = draft.Series[0].SkuId;
        var run = Guid.NewGuid();
        var twin = new BindingTwin();
        twin.Bind(BindingOf(fixture.BindingTimeManifest, run, sku, warehouse));
        var result = await BoundReader(fixture.Published, twin, new ReadAuthority([draft]))
            .ReadPageAsync(draft.TenantId, draft.LegalEntityId, run, sku, warehouse,
                BoundRunReadActor.System(Guid.NewGuid()), null, null, default);
        Assert.Equal(BoundRunReadOutcome.Found, result.Outcome);
        Assert.Equal(producerText, result.Page!.ProducerWarehouseId);
        Assert.All(result.Page.Rows, row => Assert.Equal(producerText, row.WarehouseId));

        var (manifest, parts) = await ReadPersisted(draft.TenantId, draft.LegalEntityId,
            draft.Id, fixture.Context);
        Assert.Equal(producerText, Assert.Single(parts).WarehouseId);
        Assert.Equal(producerText, Assert.Single(manifest.SelectedSeries).WarehouseId);
        var contractDigest = ContractDigest(manifest, parts);
        Assert.Equal(contractDigest, manifest.Checksum);
        Assert.Equal(contractDigest, fixture.BindingTimeManifest.Checksum);
        Assert.Equal(contractDigest, result.Page.DemandIntegrity.Digest);
        // Reformatting the warehouse would yield a different digest.
        var reformattedPart = parts[0];
        reformattedPart.WarehouseId = warehouse.ToString("D");
        manifest.SelectedSeries = [manifest.SelectedSeries[0] with { WarehouseId = warehouse.ToString("D") }];
        Assert.NotEqual(contractDigest, ContractDigest(manifest, [reformattedPart]));
    }

    // AC-D35: the producer digest of a fixed snapshot is pinned (same before and
    // after DL-3, non-UUID and upper-case warehouse texts included); S-8.
    [Fact]
    public void ProducerDigest_FixedSnapshot_IsPinned()
    {
        var weekStart = new DateOnly(2026, 10, 5);
        var actor = Guid.Parse("aaaaaaaa-0000-4000-8000-000000000001");
        var manifest = new PublishedRevisionManifest
        {
            TenantId = Guid.Parse("aaaaaaaa-0000-4000-8000-000000000002"),
            LegalEntityId = Guid.Parse("aaaaaaaa-0000-4000-8000-000000000003"),
            RevisionId = Guid.Parse("aaaaaaaa-0000-4000-8000-000000000004"),
            PlanningCycleId = Guid.Parse("aaaaaaaa-0000-4000-8000-000000000005"),
            PlanningPeriodKey = "2026-10-05", AsOfDate = new DateOnly(2026, 10, 2),
            CalendarId = "ISO-8601", CalendarVersion = "1", TimeZoneId = "Asia/Baku",
            HorizonStart = weekStart, HorizonEnd = weekStart.AddDays(363),
            Weeks = Enumerable.Range(0, 52).Select(index => new PlanningWeek
            {
                Number = index + 1, WeekStart = weekStart.AddDays(index * 7),
                WeekEnd = weekStart.AddDays(index * 7 + 6)
            }).ToList(),
            ContentVersion = 0, StateVersion = 3, ExpectedPartCount = 2, ExpectedRowCount = 104,
            CreatedBy = actor, SignificantEditorIds = [actor],
            ReviewedBy = Guid.Parse("aaaaaaaa-0000-4000-8000-000000000006"),
            ReviewedAt = new DateTimeOffset(2026, 10, 6, 12, 2, 0, TimeSpan.Zero),
            ReviewReason = "Checked all weeks",
            PublishedBy = Guid.Parse("aaaaaaaa-0000-4000-8000-000000000007"),
            PublishedAt = new DateTimeOffset(2026, 10, 6, 12, 3, 0, TimeSpan.Zero)
        };
        var sku = Guid.Parse("aaaaaaaa-0000-4000-8000-000000000008");
        PublishedRevisionPart Part(string warehouse, decimal quantity) => new()
        {
            TenantId = manifest.TenantId, LegalEntityId = manifest.LegalEntityId,
            RevisionId = manifest.RevisionId, SkuId = sku, WarehouseId = warehouse,
            BaseUomId = "EA", Rows = manifest.Weeks.Select(week => new PublishedWeekRow(
                week.Number, week.WeekStart, week.WeekEnd, DraftWeekValueKind.Known,
                quantity, DraftWeekSource.Manual, "Verified manual fixture", actor,
                new DateTimeOffset(2026, 10, 6, 12, 0, 0, TimeSpan.Zero))).ToList()
        };
        var parts = new[] { Part("WH-1", 10m), Part("BBBBBBBB-0000-4000-8000-000000000009", 11m) };
        manifest.SelectedSeries = parts.Select(x => new PublishedSeriesScope(x.SkuId,
            x.WarehouseId, x.BaseUomId)).ToList();
        var digest = PublishedSnapshotIntegrity.Calculate(manifest, parts);
        Assert.Equal(ContractDigest(manifest, parts), digest);
        Assert.Equal(PinnedFixedSnapshotDigest, digest);
    }

    // Computed with origin/main 108e6137e (before DL-3); must not change.
    private const string PinnedFixedSnapshotDigest =
        "805C8D730CEBE27521A3F59DB4D7D458B0F190D415FFE193F70F680B721D2C06";

    // AC-D37 (b): process-restart equivalent — a fresh Mongo context and reader see the
    // same verified snapshot, a committed event survives and is delivered once, and a
    // replayed publish has no second effect.
    [ManualDraftMongoFact]
    public async Task BoundRun_AfterRestartEquivalent_SnapshotAndPendingEventSurvive()
    {
        var (_, _, cleanup) = Open(databaseName: "mod0188_restart_tests");
        await cleanup.Outbox.DeleteManyAsync(Builders<DemandOutboxMessage>.Filter.Empty);
        var fixture = await BoundFixture([Guid.NewGuid().ToString("D")], supersede: false,
            databaseName: "mod0188_restart_tests");
        var draft = fixture.Draft;
        var (sku, warehouse) = UuidSeries(draft, 0);

        // "Restart": nothing from the first process is reused.
        var (drafts, published, context) = Open(databaseName: "mod0188_restart_tests");
        var run = Guid.NewGuid();
        var twin = new BindingTwin();
        twin.Bind(BindingOf(fixture.BindingTimeManifest, run, sku, warehouse));
        var result = await BoundReader(published, twin, new ReadAuthority([draft]))
            .ReadPageAsync(draft.TenantId, draft.LegalEntityId, run, sku, warehouse,
                BoundRunReadActor.System(Guid.NewGuid()), null, null, default);
        Assert.Equal(BoundRunReadOutcome.Found, result.Outcome);
        Assert.Equal(fixture.BindingTimeManifest.Checksum, result.Page!.DemandIntegrity.Digest);

        var pending = await context.Outbox.Find(x => x.TenantId == draft.TenantId &&
            x.LegalEntityId == draft.LegalEntityId && x.RevisionId == draft.Id).SingleAsync();
        Assert.NotEqual("Published", pending.DeliveryState);
        var transport = new RecordingDemandTransport();
        var processor = new EventOutboxPublisherProcessor(new DemandRevisionOutboxStore(context),
            transport, new EventOutboxPublisherOptions(10, 3, TimeSpan.Zero,
                TimeSpan.Zero, TimeSpan.FromMinutes(5)));
        Assert.Equal(EventOutboxPublishOutcome.Published,
            Assert.Single(await processor.PublishPendingAsync()).Outcome);
        Assert.Empty(await processor.PublishPendingAsync());
        Assert.Equal(pending.EventId, Assert.Single(transport.Delivered).EventId);

        Assert.Equal(PublishOutcome.Replayed,
            (await Publish(published, draft, fixture.BindingTimeManifest.PublishedBy)).Outcome);
        Assert.Equal(1, await context.Outbox.CountDocumentsAsync(x =>
            x.TenantId == draft.TenantId && x.LegalEntityId == draft.LegalEntityId));
        Assert.Equal(DemandRevisionState.Published, (await drafts.ReadAsync(draft.TenantId,
            draft.LegalEntityId, draft.Id, default))!.State);
    }
}
