using System.Text.Json;
using Diten.BuildingBlocks.Eventing;
using Diten.Platform.API.Security;
using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Contracts.Audit;
using Diten.Platform.Application.Contracts.Eventing;
using Diten.Platform.Application.Features.Audit;
using Diten.Platform.Application.Features.SubscriptionPlans.Commands;
using Diten.Platform.Application.Tests.Persistence;
using Diten.Platform.Common.Authorization;
using Diten.Platform.Common.Tenancy;
using Diten.Platform.Domain.Entities;
using Diten.Platform.Domain.Entities.Audit;
using Diten.Platform.Domain.Entities.RecordCodes;
using Diten.Platform.Domain.Enums;
using Diten.Platform.Domain.Enums.RecordCodes;
using Diten.Platform.Domain.Features.RecordCodes;
using Diten.Platform.Domain.Repositories;
using Diten.Platform.Infrastructure.Persistence;
using Diten.Platform.Infrastructure.Persistence.Repositories;
using Diten.Platform.Infrastructure.Persistence.Schema;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.Platform.Application.Tests.RecordCodes;

/// <summary>
/// MOD-0040-FU02 DL-4 (AC-25, AC-87, AC-88, AC-89 HTTP arm; CT-1) — subscription plans (MOD-0361) bound to the engine's
/// tenant-less Platform arm, measured with PRODUCTION code over real HTTP: the shipped <c>SubscriptionPlansController</c>
/// under the production <c>PlatformActor</c> policy and <c>TenantResolutionMiddleware</c>, the production validation
/// pipeline, the global-applicability coordinator, the engine and its Platform stores, the in-transaction door and the outbox
/// processor, on a real replica set. The legacy plans are written by the production start-up seed. The doubles are the
/// principal's token, the integration-event writer (one document per event; it also notes the plan's transaction) and the
/// transaction fault probe, which refuses that one transaction's commit.
/// </summary>
public sealed class SubscriptionPlanRecordCodeHttpTests : IClassFixture<ReplicaSetClassFixture>
{
    private static readonly Guid Admin = Guid.Parse("40fc0005-0000-4000-8000-0000000000a1");
    private static readonly Guid Tenant = Guid.Parse("40fc0005-0000-4000-8000-00000000a0e1");
    private const string Plans = "/api/platform/subscription-plans";
    private const string Reason = "Ticari ad kullanılıyor";
    private const string ChangeReason = "Plan adı yeniden düzenlendi";
    private const string PlatformClaims = "record_code_platform_claims";
    private const string PlatformCounters = "record_code_platform_counters";

    private readonly DisposableMongoReplicaSet _mongo;

    public SubscriptionPlanRecordCodeHttpTests(ReplicaSetClassFixture replicaSet) => _mongo = replicaSet.Mongo;

    private static string AdminToken(string actorType = "platform_admin") =>
        RecordCodeHttpHost.Token(actorType, "00000000-0000-0000-0000-000000000001", Admin,
            "platform.subscription-plans.create", "platform.subscription-plans.update", "platform.subscription-plans.read");

    // ── AC-87 (AC-25) ───────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC87_a_plan_without_a_code_takes_the_prefixless_code_and_a_platform_global_record()
    {
        using var host = await PlanHost.StartAsync(_mongo);

        var first = await host.CreateAsync(AdminToken(), code: null, name: "Bir");
        var second = await host.CreateAsync(AdminToken(), code: null, name: "İki");

        Assert.Equal((201, 201), (first.Status, second.Status));
        Assert.Equal(("PLN-000001", "PLN-000002"), ((await host.PlanAsync(first.Id))!.Code, (await host.PlanAsync(second.Id))!.Code));
        Assert.True(RecordCodeFormat.IsValidPlatformCode("PLN-000001"));

        var claim = Assert.Single(await host.ClaimsAsync(), c => c.RecordId == first.Id);
        Assert.Equal(("PLN", "PLN-000001", RecordCodeClaimStatus.Active, RecordCodeClaimOrigin.System),
            (claim.RecordType, claim.Code, claim.Status, claim.Origin));
        Assert.Equal(2L, (await host.Host.Collection(PlatformCounters).Find(FilterDefinition<BsonDocument>.Empty).SingleAsync())["LastNumber"].ToInt64());

        var events = (await host.Host.DeliveredAuditEventsAsync()).Where(e => e.EntityId == first.Id).ToList();
        Assert.Equal(2, events.Count);
        Assert.Single(events, e => e.RequestType == nameof(CreateSubscriptionPlanCommand));
        var claimed = Assert.Single(events, e => e.RequestType == "ClaimRecordCodeCommand");
        Assert.Equal(AuditTenantIds.PlatformSystemTenantId, claimed.TenantId);
        Assert.Null(claimed.TargetTenantId);
        Assert.Equal((AuditActorType.PlatformAdministrator, Admin, "Diten.Platform", AuditOutcome.Succeeded),
            (claimed.ActorType, claimed.ActorId!.Value, claimed.SourceService, claimed.Outcome));
        Assert.Equal("PLN", claimed.Metadata["RecordType"]);
        Assert.False(claimed.Metadata.ContainsKey("AllocationIdempotencyKey"));

        // No tenant's record-code collection holds a row.
        foreach (var collection in new[] { "record_code_counters", "record_code_allocations", "record_code_claims" })
        {
            Assert.Equal(0, await host.Host.CountAsync(collection));
        }

        // Neither platform collection carries a tenant field.
        Assert.All(await host.Host.Collection(PlatformClaims).Find(FilterDefinition<BsonDocument>.Empty).ToListAsync(), row => Assert.False(row.Contains("TenantId")));
        Assert.All(await host.Host.Collection(PlatformCounters).Find(FilterDefinition<BsonDocument>.Empty).ToListAsync(), row => Assert.False(row.Contains("TenantId")));
    }

    [Fact]
    public async Task AC87_a_plan_transaction_that_does_not_commit_leaves_nothing_not_even_a_counter_step()
    {
        using var host = await PlanHost.StartAsync(_mongo);
        Assert.Equal(201, (await host.CreateAsync(AdminToken(), code: null, name: "Bir")).Status);
        var eventsBefore = (await host.Host.DeliveredAuditEventsAsync()).Count;
        host.Hooks.FailCommits = true;

        var lost = await host.CreateAsync(AdminToken(), code: null, name: "İki");

        host.Hooks.FailCommits = false;
        Assert.True(lost.Status >= 500, lost.Raw); // the plan endpoints answer an uncommitted transaction as before DL-4
        Assert.Equal(1, await host.Host.CountAsync(PlatformCollections.SubscriptionPlans));
        Assert.Single(await host.ClaimsAsync());
        Assert.Equal(1L, (await host.Host.Collection(PlatformCounters).Find(FilterDefinition<BsonDocument>.Empty).SingleAsync())["LastNumber"].ToInt64());
        Assert.Equal(eventsBefore, (await host.Host.DeliveredAuditEventsAsync()).Count);

        // The number was never taken: the next plan gets it.
        var next = await host.CreateAsync(AdminToken(), code: null, name: "İki");
        Assert.Equal("PLN-000002", (await host.PlanAsync(next.Id))!.Code);
    }

    // ── AC-88 — create ──────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC88_a_typed_code_is_normalised_as_before_then_claimed_with_its_reason()
    {
        using var host = await PlanHost.StartAsync(_mongo);

        var spaced = await host.CreateAsync(AdminToken(), "Kurumsal Plus", codeReason: Reason);
        var turkish = await host.CreateAsync(AdminToken(), "Öğrenci", name: "Öğrenci", codeReason: Reason);
        var sameAfterNormalising = await host.CreateAsync(AdminToken(), "kurumsal_plus", name: "Kopya", codeReason: Reason);

        Assert.Equal((201, "KURUMSAL-PLUS"), (spaced.Status, (await host.PlanAsync(spaced.Id))!.Code));
        Assert.Equal((201, "OGRENCI"), (turkish.Status, (await host.PlanAsync(turkish.Id))!.Code));
        Assert.Equal((409, "RECORD_CODE_TAKEN"), (sameAfterNormalising.Status, sameAfterNormalising.Reason));

        var claim = Assert.Single(await host.ClaimsAsync(), c => c.RecordId == spaced.Id);
        Assert.Equal((RecordCodeClaimStatus.Active, RecordCodeClaimOrigin.Manual, Reason), (claim.Status, claim.Origin, claim.Reason));
        Assert.Equal(0, await host.Host.CountAsync(PlatformCounters));
        Assert.Single(await host.Host.DeliveredAuditEventsAsync(), e => e.RequestType == "ClaimRecordCodeCommand" && e.EntityId == spaced.Id);
    }

    [Theory]
    [InlineData("PLN 000123", Reason, 400, "RECORD_CODE_PATTERN_RESERVED")]
    [InlineData("PLN_000123", Reason, 400, "RECORD_CODE_PATTERN_RESERVED")]
    [InlineData("Plan.Pro", Reason, 400, "RECORD_CODE_MANUAL_FORMAT_INVALID")]
    [InlineData("AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA", Reason, 400, "RECORD_CODE_MANUAL_FORMAT_INVALID")] // 41 after normalising
    [InlineData("___", Reason, 400, "RECORD_CODE_MANUAL_FORMAT_INVALID")] // normalises to nothing: refused, never a system code
    [InlineData("KURUMSAL", null, 400, "RECORD_CODE_REASON_REQUIRED")]
    [InlineData(null, Reason, 400, "RECORD_CODE_REQUEST_INVALID")]
    public async Task AC88_a_refused_plan_code_writes_no_plan(string? code, string? codeReason, int status, string reasonCode)
    {
        using var host = await PlanHost.StartAsync(_mongo);

        var answer = await host.CreateAsync(AdminToken(), code, codeReason: codeReason);

        Assert.Equal((status, reasonCode), (answer.Status, answer.Reason));
        Assert.Equal(0, await host.Host.CountAsync(PlatformCollections.SubscriptionPlans));
        Assert.Empty(await host.ClaimsAsync());
        var refusal = Assert.Single(await host.Host.DeliveredAuditEventsAsync());
        Assert.Equal(("platform.record-code.claim-refused", AuditTenantIds.PlatformSystemTenantId), ((string?)refusal.Metadata["EventName"], refusal.TenantId));
        Assert.Null(refusal.TargetTenantId);
    }

    // ── AC-88 — update ──────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC88_an_update_that_keeps_the_code_never_asks_the_engine_and_a_blank_code_is_still_400()
    {
        using var host = await PlanHost.StartAsync(_mongo);
        var plan = await host.CreateAsync(AdminToken(), code: null, name: "Bir");
        var claimsBefore = await host.ClaimSnapshotAsync();

        var renamed = await host.UpdateAsync(AdminToken(), plan.Id, "PLN-000001", "Bir yeni ad");
        var blank = await host.UpdateAsync(AdminToken(), plan.Id, null, "Boş");
        var whitespace = await host.UpdateAsync(AdminToken(), plan.Id, "   ", "Boş");
        var normalisesToNothing = await host.UpdateAsync(AdminToken(), plan.Id, "___", "Boş");
        var reasonWithoutChange = await host.UpdateAsync(AdminToken(), plan.Id, "pln-000001", "Başka ad", ChangeReason);

        Assert.Equal(204, renamed.Status);
        // A blank code never reaches the handler, exactly as before DL-4. A missing code is answered by the framework's
        // required-member check; a code of spaces by the code rule — which now lives in the update validator (F-2).
        Assert.Equal(400, blank.Status);
        using (var problem = JsonDocument.Parse(blank.Raw))
        {
            Assert.Contains(problem.RootElement.GetProperty("errors").GetProperty("Code").EnumerateArray(),
                message => message.GetString()!.Contains("required", StringComparison.OrdinalIgnoreCase));
        }

        Assert.Equal(400, whitespace.Status);
        Assert.Contains("Code is required.", whitespace.Raw);
        Assert.Equal(400, normalisesToNothing.Status);
        Assert.Contains("Code must be between 2 and 50 characters after canonical normalization.", normalisesToNothing.Raw);
        Assert.Equal((400, "RECORD_CODE_REQUEST_INVALID"), (reasonWithoutChange.Status, reasonWithoutChange.Reason));

        var stored = (await host.PlanAsync(plan.Id))!;
        Assert.Equal(("PLN-000001", "Bir yeni ad"), (stored.Code, stored.Name));
        Assert.Equal(claimsBefore, await host.ClaimSnapshotAsync());
    }

    [Fact]
    public async Task AC88_a_changed_code_is_a_reasoned_change_in_the_plans_own_transaction()
    {
        using var host = await PlanHost.StartAsync(_mongo);
        var plan = await host.CreateAsync(AdminToken(), code: null, name: "Bir");

        var noReason = await host.UpdateAsync(AdminToken(), plan.Id, "kurumsal plus", "Değişmemeli");
        Assert.Equal((400, "RECORD_CODE_REASON_REQUIRED"), (noReason.Status, noReason.Reason));
        Assert.Equal(("PLN-000001", "Bir"), ((await host.PlanAsync(plan.Id))!.Code, (await host.PlanAsync(plan.Id))!.Name));

        var changed = await host.UpdateAsync(AdminToken(), plan.Id, "kurumsal plus", "Bir", ChangeReason);

        Assert.Equal(204, changed.Status);
        Assert.Equal("KURUMSAL-PLUS", (await host.PlanAsync(plan.Id))!.Code);
        Assert.Equal("KURUMSAL-PLUS", await host.ProjectionCodeAsync(plan.Id));
        var claims = (await host.ClaimsAsync()).OrderBy(c => c.ClaimedAtUtc).ToList();
        Assert.Equal(new[] { ("PLN-000001", RecordCodeClaimStatus.Retired), ("KURUMSAL-PLUS", RecordCodeClaimStatus.Active) }, claims.Select(c => (c.Code, c.Status)));
        Assert.Equal(("KURUMSAL-PLUS", RecordCodeClaimOrigin.Manual, ChangeReason), (claims[0].ReplacedByCode, claims[1].Origin, claims[1].Reason));
        Assert.Equal(1L, (await host.Host.Collection(PlatformCounters).Find(FilterDefinition<BsonDocument>.Empty).SingleAsync())["LastNumber"].ToInt64());

        var events = await host.Host.DeliveredAuditEventsAsync();
        var changeRow = Assert.Single(events, e => e.RequestType == "ChangeRecordCodeCommand" && e.Outcome == AuditOutcome.Succeeded);
        Assert.Equal(("PLN-000001", "KURUMSAL-PLUS", ChangeReason, AuditActorType.PlatformAdministrator),
            ((string?)changeRow.BeforeState!["Code"], (string?)changeRow.AfterState!["Code"], (string?)changeRow.Metadata["Reason"], changeRow.ActorType));
        Assert.Equal(AuditTenantIds.PlatformSystemTenantId, changeRow.TenantId);
        Assert.Null(changeRow.TargetTenantId);
        Assert.Single(events, e => e.RequestType == nameof(UpdateSubscriptionPlanCommand));

        var history = await host.HistoryAsync(AdminToken(), plan.Id);
        Assert.Equal(new[] { "PLN-000001", "KURUMSAL-PLUS" }, history.Data!.Value.EnumerateArray().Select(row => row.GetProperty("code").GetString()));
    }

    [Fact]
    public async Task AC88_a_code_change_that_does_not_commit_leaves_the_plan_the_projection_and_the_ledger_as_they_were()
    {
        using var host = await PlanHost.StartAsync(_mongo);
        var plan = await host.CreateAsync(AdminToken(), code: null, name: "Bir");
        var claimsBefore = await host.ClaimSnapshotAsync();
        var eventsBefore = (await host.Host.DeliveredAuditEventsAsync()).Count;
        host.Hooks.FailCommits = true;

        var lost = await host.UpdateAsync(AdminToken(), plan.Id, "kurumsal plus", "Bir", ChangeReason);

        host.Hooks.FailCommits = false;
        Assert.True(lost.Status >= 500, lost.Raw); // the plan endpoints answer an uncommitted transaction as before DL-4
        Assert.Equal("PLN-000001", (await host.PlanAsync(plan.Id))!.Code);
        Assert.Equal("PLN-000001", await host.ProjectionCodeAsync(plan.Id));
        Assert.Equal(claimsBefore, await host.ClaimSnapshotAsync());
        Assert.Equal(eventsBefore, (await host.Host.DeliveredAuditEventsAsync()).Count);
    }

    // ── AC-88 — legacy plans (F-1 c) ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC88_a_seeded_plans_code_changes_with_a_reason_and_its_old_code_enters_the_ledger_retired()
    {
        using var host = await PlanHost.StartAsync(_mongo);
        await host.SeedDefaultPlansAsync();
        var free = (await host.PlanByCodeAsync("FREE"))!;

        // Only the name: nothing enters the ledger (Q-22 A).
        var renamed = await host.UpdateAsync(AdminToken(), free.Id, "FREE", "Ücretsiz", plan: free);
        Assert.Equal(204, renamed.Status);
        Assert.Empty(await host.ClaimsAsync());

        var noReason = await host.UpdateAsync(AdminToken(), free.Id, "temel", "Ücretsiz", plan: free);
        Assert.Equal((400, "RECORD_CODE_REASON_REQUIRED"), (noReason.Status, noReason.Reason));
        Assert.Equal("FREE", (await host.PlanAsync(free.Id))!.Code);
        Assert.Empty(await host.ClaimsAsync());
        var historyOfLegacy = await host.HistoryAsync(AdminToken(), free.Id);
        Assert.Equal((404, "RECORD_CODE_NOT_ASSIGNED"), (historyOfLegacy.Status, historyOfLegacy.Reason));

        var changed = await host.UpdateAsync(AdminToken(), free.Id, "temel", "Ücretsiz", ChangeReason, plan: free);

        Assert.Equal(204, changed.Status);
        Assert.Equal("TEMEL", (await host.PlanAsync(free.Id))!.Code);
        Assert.Equal("TEMEL", await host.ProjectionCodeAsync(free.Id));
        var claims = (await host.ClaimsAsync()).Where(c => c.RecordId == free.Id).OrderBy(c => c.ClaimedAtUtc).ToList();
        Assert.Equal(2, claims.Count);
        var (legacy, manual) = (claims[0], claims[1]);
        Assert.Equal(("FREE", RecordCodeClaimOrigin.Legacy, RecordCodeClaimStatus.Retired, "TEMEL", Admin),
            (legacy.Code, legacy.Origin, legacy.Status, legacy.ReplacedByCode, legacy.RetiredBy!.Value));
        Assert.Null(legacy.Reason);
        Assert.Equal(Milliseconds(free.CreatedAt.UtcDateTime), Milliseconds(legacy.ClaimedAtUtc));
        Assert.Equal(("TEMEL", RecordCodeClaimOrigin.Manual, RecordCodeClaimStatus.Active, ChangeReason), (manual.Code, manual.Origin, manual.Status, manual.Reason));
        Assert.Equal(0, await host.Host.CountAsync(PlatformCounters));

        var events = (await host.Host.DeliveredAuditEventsAsync()).Where(e => e.EntityId == free.Id).ToList();
        var changeRow = Assert.Single(events, e => e.RequestType == "ChangeRecordCodeCommand" && e.Outcome == AuditOutcome.Succeeded);
        Assert.Equal(("FREE", "TEMEL", ChangeReason, legacy.Id.ToString("D"), AuditActorType.PlatformAdministrator),
            ((string?)changeRow.BeforeState!["Code"], (string?)changeRow.AfterState!["Code"], (string?)changeRow.Metadata["Reason"],
                (string?)changeRow.Metadata["RetiredClaimId"], changeRow.ActorType));
        Assert.DoesNotContain(events, e => e.RequestType == "ClaimRecordCodeCommand");
        Assert.Contains(events, e => e.RequestType == nameof(UpdateSubscriptionPlanCommand)
                                     && e.AfterState is not null && e.AfterState.TryGetValue("Code", out var after) && (string?)after == "TEMEL");

        var history = await host.HistoryAsync(AdminToken(), free.Id);
        Assert.Equal(new[] { ("FREE", "Legacy"), ("TEMEL", "Manual") },
            history.Data!.Value.EnumerateArray().Select(row => (row.GetProperty("code").GetString()!, row.GetProperty("origin").GetString()!)));

        // The old code is in the ledger for good (RCS-001 §5.8): no plan gets it again.
        var reuse = await host.CreateAsync(AdminToken(), "free", name: "Yeniden", codeReason: Reason);
        Assert.Equal((409, "RECORD_CODE_TAKEN"), (reuse.Status, reuse.Reason));

        // Nothing on this path answers RECORD_CODE_IMMUTABLE.
        Assert.All(new[] { renamed, noReason, changed, reuse }, answer => Assert.NotEqual("RECORD_CODE_IMMUTABLE", answer.Reason));
    }

    [Fact]
    public async Task AC88_a_legacy_change_that_does_not_commit_leaves_no_legacy_row()
    {
        using var host = await PlanHost.StartAsync(_mongo);
        await host.SeedDefaultPlansAsync();
        var free = (await host.PlanByCodeAsync("FREE"))!;
        var eventsBefore = (await host.Host.DeliveredAuditEventsAsync()).Count;
        host.Hooks.FailCommits = true;

        var lost = await host.UpdateAsync(AdminToken(), free.Id, "temel", free.Name, ChangeReason, plan: free);

        host.Hooks.FailCommits = false;
        Assert.True(lost.Status >= 500, lost.Raw); // the plan endpoints answer an uncommitted transaction as before DL-4
        Assert.Equal("FREE", (await host.PlanAsync(free.Id))!.Code);
        Assert.Equal("FREE", await host.ProjectionCodeAsync(free.Id));
        Assert.Empty(await host.ClaimsAsync());
        Assert.Equal(eventsBefore, (await host.Host.DeliveredAuditEventsAsync()).Count);
    }

    [Fact]
    public async Task AC88_a_new_code_or_a_stored_code_the_books_already_hold_is_refused()
    {
        using var host = await PlanHost.StartAsync(_mongo);
        await host.SeedDefaultPlansAsync();
        var starter = (await host.PlanByCodeAsync("STARTER"))!;
        var professional = (await host.PlanByCodeAsync("PROFESSIONAL"))!;

        // The new code is another legacy plan's stored code: the consumer's probe sees it.
        var taken = await host.UpdateAsync(AdminToken(), starter.Id, "enterprise", starter.Name, ChangeReason, plan: starter);
        Assert.Equal((409, "RECORD_CODE_TAKEN"), (taken.Status, taken.Reason));

        // The ledger already holds PROFESSIONAL for another record: the ledger and the plan disagree.
        await host.SeedClaimAsync("PROFESSIONAL", Guid.NewGuid());
        var conflict = await host.UpdateAsync(AdminToken(), professional.Id, "uzman", professional.Name, ChangeReason, plan: professional);

        Assert.Equal((409, "RECORD_CODE_CONFLICT"), (conflict.Status, conflict.Reason));
        Assert.Equal(("STARTER", "PROFESSIONAL"), ((await host.PlanAsync(starter.Id))!.Code, (await host.PlanAsync(professional.Id))!.Code));
        Assert.Single(await host.ClaimsAsync());
    }

    // ── AC-88 — CT-1 (WP §3) ────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC88_CT1_a_system_number_whose_code_the_ledger_took_in_as_legacy_is_skipped()
    {
        using var host = await PlanHost.StartAsync(_mongo);
        var legacy = await host.SeedLegacyPlanAsync("PLN-000002");

        // (1) The legacy plan's pattern-shaped code is changed: it enters the ledger, retired.
        var changed = await host.UpdateAsync(AdminToken(), legacy.Id, "kurumsal ek", legacy.Name, ChangeReason, plan: legacy);
        Assert.Equal(204, changed.Status);
        var legacyRow = Assert.Single(await host.ClaimsAsync(), c => c.Code == "PLN-000002");
        Assert.Equal((RecordCodeClaimOrigin.Legacy, RecordCodeClaimStatus.Retired), (legacyRow.Origin, legacyRow.Status));

        // (2), (3) Two plans without a code: 000001, then 000003 — 000002 stands in the ledger and is skipped.
        var first = await host.CreateAsync(AdminToken(), code: null, name: "Bir");
        var second = await host.CreateAsync(AdminToken(), code: null, name: "İki");

        Assert.Equal((201, "PLN-000001"), (first.Status, (await host.PlanAsync(first.Id))!.Code));
        Assert.Equal((201, "PLN-000003"), (second.Status, (await host.PlanAsync(second.Id))?.Code));
        Assert.Single(await host.ClaimsAsync(), c => c.Code == "PLN-000002");
        Assert.Equal(3L, (await host.Host.Collection(PlatformCounters).Find(FilterDefinition<BsonDocument>.Empty).SingleAsync())["LastNumber"].ToInt64());
    }

    // ── AC-89 (HTTP arm) ────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC89_a_partner_administrator_and_a_tenant_user_never_reach_the_engine()
    {
        using var host = await PlanHost.StartAsync(_mongo, partner: true);
        var tenantUser = RecordCodeHttpHost.TenantUserToken(Tenant, Admin, "platform.subscription-plans.create");

        var asPartner = await host.CreateAsync(AdminToken("partner_admin"), code: null);
        var asTenantUser = await host.CreateAsync(tenantUser, code: null);

        Assert.Equal((403, 403), (asPartner.Status, asTenantUser.Status));
        Assert.Equal(0, await host.Host.CountAsync(PlatformCollections.SubscriptionPlans));
        Assert.Equal(0, await host.Host.CountAsync(PlatformClaims));
        Assert.Equal(0, await host.Host.CountAsync(PlatformCounters));
        Assert.Equal(0, await host.Host.CountAsync(AuditCollectionNames.AuditOutbox));
    }

    // ── harness ─────────────────────────────────────────────────────────────────────────────────────────────

    /// <summary>WP §4 note 2 — a BSON date keeps milliseconds; the plan's <c>CreatedAt</c> keeps ticks.</summary>
    private static DateTime Milliseconds(DateTime value) =>
        new(value.Ticks - value.Ticks % TimeSpan.TicksPerMillisecond, DateTimeKind.Utc);

    internal sealed class PlanHooks : IPlatformTransactionFaultProbe
    {
        /// <summary>
        /// While set, the PLAN's transaction — the coordinator's, the one its integration event is written in — cannot
        /// establish its commit result. Every other transaction commits: a write that left the plan's transaction would stay.
        /// </summary>
        public bool FailCommits { get; set; }

        /// <summary>The transaction the coordinator last wrote its integration event in.</summary>
        public Guid? PlanTransaction { get; set; }

        public Task BeforeCommitAsync(IPlatformTransactionSession session, int commitAttempt, CancellationToken ct) =>
            FailCommits && session.TransactionId == PlanTransaction ? throw RecordCodeFaults.UnknownCommit() : Task.CompletedTask;

        public Task AfterCommitAsync(IPlatformTransactionSession session, int commitAttempt, CancellationToken ct) => Task.CompletedTask;
    }

    internal sealed record PlanAnswer(int Status, string? Reason, Guid Id, JsonElement? Data, string Raw);

    /// <summary>One host per test: the record-code host plus the subscription-plan endpoints' production wiring.</summary>
    internal sealed class PlanHost : IDisposable
    {
        private static int _databases;

        private PlanHost(RecordCodeHttpHost host, PlanHooks hooks)
        {
            Host = host;
            Hooks = hooks;
        }

        public RecordCodeHttpHost Host { get; }
        public PlanHooks Hooks { get; }

        public static async Task<PlanHost> StartAsync(DisposableMongoReplicaSet mongo, bool partner = false)
        {
            var hooks = new PlanHooks();
            var options = new RecordCodeHostOptions
            {
                FaultProbe = hooks,
                AdministratorRecord = partner ? ActorType.PartnerAdmin : ActorType.PlatformAdmin,
                ConfigureServices = services =>
                {
                    services.AddScoped<IActorPermissionContext, ClaimsActorPermissionContext>();
                    services.AddScoped<IRecordCodeClaimRepository, RecordCodeClaimRepository>();
                    services.AddScoped<IRecordCodeCounterReader, RecordCodeCounterRepository>();
                    services.AddScoped<IRecordCodePlatformClaimRepository, RecordCodePlatformClaimRepository>();
                    services.AddScoped<IRecordCodePlatformCounterRepository, RecordCodePlatformCounterRepository>();
                    services.AddScoped<CanonicalTransactionalAuditOutboxWriter>();
                    services.AddScoped<ITransactionalAuditOutboxWriter>(provider => provider.GetRequiredService<CanonicalTransactionalAuditOutboxWriter>());
                    services.AddScoped<ITransactionalAuditRefusalWriter>(provider => provider.GetRequiredService<CanonicalTransactionalAuditOutboxWriter>());

                    services.AddScoped<ISubscriptionPlanRepository, SubscriptionPlanRepository>();
                    services.AddScoped<ITransactionalSubscriptionPlanRepository>(provider => (SubscriptionPlanRepository)provider.GetRequiredService<ISubscriptionPlanRepository>());
                    services.AddScoped<IEntitlementStateVersionRepository, EntitlementStateVersionRepository>();
                    services.AddScoped<IGlobalApplicabilityStateRepository, GlobalApplicabilityStateRepository>();
                    services.AddScoped<ITransactionalIntegrationEventWriter>(provider =>
                        new DocumentPerEventWriter(provider.GetRequiredService<IPlatformDbContext>(), hooks));
                }
            };

            var host = await RecordCodeHttpHost.StartAsync(mongo, $"diten_record_code_pln_{Interlocked.Increment(ref _databases)}", options, Tenant);
            await PlatformSchemaManifest.ApplyAsync(host.Database, new[] { SchemaProfile.Core });
            return new PlanHost(host, hooks);
        }

        private static string Body(string? code, string name, string? codeReason, SubscriptionPlan? plan = null) =>
            JsonSerializer.Serialize(new Dictionary<string, object?>
            {
                ["code"] = code,
                ["name"] = name,
                ["description"] = plan?.Description,
                ["isActive"] = plan?.IsActive ?? true,
                ["isDefault"] = plan?.IsDefault ?? false,
                ["sortOrder"] = plan?.SortOrder ?? 0,
                ["priceMonthly"] = plan?.PriceMonthly,
                ["priceYearly"] = plan?.PriceYearly,
                ["currency"] = plan?.Currency,
                ["isTrialPlan"] = plan?.IsTrialPlan ?? false,
                ["trialDurationDays"] = plan?.TrialDurationDays,
                ["defaultQuotas"] = plan?.DefaultQuotas,
                ["includedFeatures"] = plan?.IncludedFeatures,
                ["includedModuleKeys"] = plan?.IncludedModuleKeys,
                ["codeReason"] = codeReason
            });

        private static async Task<PlanAnswer> ReadAsync(HttpResponseMessage response)
        {
            var text = await response.Content.ReadAsStringAsync();
            using var document = JsonDocument.Parse(string.IsNullOrEmpty(text) ? "{}" : text);
            var root = document.RootElement;
            var reason = root.TryGetProperty("reason_code", out var r) && r.ValueKind == JsonValueKind.String ? r.GetString() : null;
            JsonElement? data = root.TryGetProperty("data", out var d) && d.ValueKind is not (JsonValueKind.Null or JsonValueKind.Undefined) ? d.Clone() : null;
            var id = data is { ValueKind: JsonValueKind.String } text1 && Guid.TryParse(text1.GetString(), out var parsed) ? parsed : Guid.Empty;
            return new PlanAnswer((int)response.StatusCode, reason, id, data, text);
        }

        public async Task<PlanAnswer> CreateAsync(string token, string? code, string name = "Plan", string? codeReason = null) =>
            await ReadAsync(await Host.SendAsync(HttpMethod.Post, Plans, token, Body(code, name, codeReason)));

        /// <param name="plan">The stored plan whose other fields the update repeats (a legacy plan's prices, quotas, flags).</param>
        public async Task<PlanAnswer> UpdateAsync(string token, Guid id, string? code, string name, string? codeReason = null, SubscriptionPlan? plan = null) =>
            await ReadAsync(await Host.SendAsync(HttpMethod.Put, $"{Plans}/{id}", token, Body(code, name, codeReason, plan)));

        public async Task<PlanAnswer> HistoryAsync(string token, Guid id) =>
            await ReadAsync(await Host.SendAsync(HttpMethod.Get, $"{Plans}/{id}/code-history", token));

        public async Task<SubscriptionPlan?> PlanAsync(Guid id) =>
            await Host.Database.GetCollection<SubscriptionPlan>(PlatformCollections.SubscriptionPlans).Find(p => p.Id == id).FirstOrDefaultAsync();

        public async Task<SubscriptionPlan?> PlanByCodeAsync(string code) =>
            await Host.Database.GetCollection<SubscriptionPlan>(PlatformCollections.SubscriptionPlans).Find(p => p.Code == code).FirstOrDefaultAsync();

        public async Task<string?> ProjectionCodeAsync(Guid planId) =>
            (await Host.Database.GetCollection<GlobalApplicabilityState>(GlobalApplicabilityStateRepository.CollectionName)
                .Find(s => s.SourceId == planId).FirstOrDefaultAsync())?.Code;

        public async Task<List<RecordCodePlatformClaim>> ClaimsAsync() =>
            await Host.Database.GetCollection<RecordCodePlatformClaim>(PlatformClaims).Find(FilterDefinition<RecordCodePlatformClaim>.Empty).ToListAsync();

        public async Task<string> ClaimSnapshotAsync() =>
            string.Join("\n", (await Host.Collection(PlatformClaims).Find(FilterDefinition<BsonDocument>.Empty).ToListAsync())
                .Select(row => row.ToJson()).OrderBy(json => json, StringComparer.Ordinal));

        /// <summary>The plans as production creates them at start-up (FREE, STARTER, PROFESSIONAL, ENTERPRISE) — no ownership row.</summary>
        public async Task SeedDefaultPlansAsync()
        {
            using var scope = Host.Services.CreateScope();
            ((TenantContext)scope.ServiceProvider.GetRequiredService<ITenantContext>()).SetPlatformContext(Guid.Empty);
            var seeded = await scope.ServiceProvider.GetRequiredService<ISender>().Send(new SeedDefaultSubscriptionPlansCommand());
            Assert.True(seeded.IsSuccessful, string.Join(" | ", seeded.Errors));
        }

        /// <summary>A plan created before the engine: its code in the plan alone, created a day ago, with its projection.</summary>
        public async Task<SubscriptionPlan> SeedLegacyPlanAsync(string code)
        {
            var plan = new SubscriptionPlan { Code = code, Name = code, IsActive = true, CreatedAt = DateTimeOffset.UtcNow.AddDays(-1) };
            await Host.Database.GetCollection<SubscriptionPlan>(PlatformCollections.SubscriptionPlans).InsertOneAsync(plan);
            return plan;
        }

        /// <summary>A ledger row another record holds (an arrangement the engine itself would never leave beside a plan).</summary>
        public Task SeedClaimAsync(string code, Guid recordId) =>
            Host.Database.GetCollection<RecordCodePlatformClaim>(PlatformClaims).InsertOneAsync(new RecordCodePlatformClaim
            {
                RecordType = "PLN", RecordId = recordId, Code = code, Origin = RecordCodeClaimOrigin.Manual, Status = RecordCodeClaimStatus.Active,
                Reason = Reason, ClaimedAtUtc = DateTime.UtcNow, ClaimedBy = Admin, CorrelationId = "seed"
            });

        public void Dispose() => Host.Dispose();
    }

    /// <summary>One document per integration event, in the business transaction (the precedent of the subscription Mongo tests).</summary>
    private sealed class DocumentPerEventWriter(IPlatformDbContext context, PlanHooks hooks) : ITransactionalIntegrationEventWriter
    {
        public async Task<EventEnvelope<T>> EnqueueAsync<T>(IPlatformTransactionSession session, T value, EventPublishOptions options,
            CancellationToken cancellationToken = default) where T : IIntegrationEvent
        {
            hooks.PlanTransaction = session.TransactionId;
            await context.Database.GetCollection<BsonDocument>("outbox_events").InsertOneAsync(
                PlatformMongoTransactionSession.Require(session, context),
                new BsonDocument("EventId", options.EventId!.Value.ToString()), cancellationToken: cancellationToken);
            return new(new(options.EventId.Value, value.EventName, value.EventVersion, options.CorrelationId!.Value, null,
                options.TenantId, options.Producer!, options.OccurredAtUtc!.Value), value);
        }
    }
}
