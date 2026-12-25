using System.Text.Json;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using Diten.SupplyChainService.Domain.Features.SandopPlans;
using Diten.SupplyChainService.Infrastructure.Features.SandopPlans;
using Diten.SupplyChainService.Persistence.Features.SandopPlans;

namespace Diten.SupplyChainService.Tests.SandopPlans;

/// <summary>
/// MOD-0190 DL-4 (pack §27.4 S-D2, §27.5 AA-11 / GG-2 / GG-3, §27.7, §27.8) on the real repository and a real replica set.
/// A "person" is an actor id in the same tenant and legal entity (the token's sub, SandopScope.ActorId). AC-SG03…AC-SG07 and
/// AC-SG11 (a)–(e); the role-permission and order rows (AC-SG01, AC-SG08) are over HTTP in SandopSignOffHttpTests.
/// </summary>
[Collection("SandopMongoFailpoint")]
public sealed class SandopSignOffGovernanceTests
{
    private static readonly string[] Roles = ["DemandPlanning", "SupplyPlanning", "Finance", "Operations", "Executive"];
    private static readonly string[] Effects = ["sandop_plans", "sandop_snapshots", "sandop_sign_offs", "sandop_receipts", "sandop_audit", "sandop_outbox"];

    private sealed record Seed(SandopRepository Repo, IMongoDatabase Db, SandopScope Scope, DemandFixtureReader Fixture, Guid Plan, Guid Snapshot);

    private static async Task<Seed> Seeded(string? appName = null)
    {
        var (h, db, s, f) = await SandopTestHost.Open(appName);
        var created = await SandopTestHost.Mutate(h, s, f, SandopAction.Create, null, Key(), SandopTestHost.Create());
        Assert.Equal(201, created.Status);
        var plan = SandopTestHost.Id(created, "sandopPlanId");
        var captured = await SandopTestHost.Mutate(h, s, f, SandopAction.Capture, plan, Key(), SandopTestHost.Capture());
        Assert.Equal(201, captured.Status);
        return new Seed(h, db, s, f, plan, SandopTestHost.Id(captured, "snapshotId"));
    }

    private static string Key() => "k-" + Guid.NewGuid();
    private static SandopScope Person(Seed seed) => seed.Scope with { ActorId = Guid.NewGuid() };
    private static JsonElement Sign(Guid snapshot, string role, string decision = "Approved") =>
        SandopTestHost.J(JsonSerializer.Serialize(new { snapshotId = snapshot, role, decision }));

    private static Task<SandopResult> SignAs(Seed seed, SandopScope person, Guid snapshot, string role, string decision = "Approved", string? key = null) =>
        SandopTestHost.Mutate(seed.Repo, person, seed.Fixture, SandopAction.SignOff, seed.Plan, key ?? Key(), Sign(snapshot, role, decision));

    private static async Task<Guid> Capture(Seed seed)
    {
        var captured = await SandopTestHost.Mutate(seed.Repo, seed.Scope, seed.Fixture, SandopAction.Capture, seed.Plan, Key(), SandopTestHost.Capture());
        Assert.Equal(201, captured.Status);
        return SandopTestHost.Id(captured, "snapshotId");
    }

    private static async Task<JsonElement> Plan(Seed seed)
    {
        var read = await seed.Repo.ReadAsync(seed.Scope, SandopAction.Get, seed.Plan, CancellationToken.None);
        Assert.Equal(200, read.Status);
        return JsonDocument.Parse(read.Body!).RootElement.Clone();
    }

    private static async Task<string> Status(Seed seed) => (await Plan(seed)).GetProperty("status").GetString()!;

    private static Task<BsonDocument> RawPlan(Seed seed, Guid? id = null) =>
        seed.Db.GetCollection<BsonDocument>("sandop_plans").Find(new BsonDocument("_id", (id ?? seed.Plan).ToString())).SingleAsync();

    private static BsonDocument Scoped(SandopScope s) => new() { { "TenantId", s.TenantId.ToString() }, { "LegalEntityId", s.LegalEntityId.ToString() } };
    private static async Task<long[]> Counts(Seed seed) =>
        await Task.WhenAll(Effects.Select(n => seed.Db.GetCollection<BsonDocument>(n).CountDocumentsAsync(Scoped(seed.Scope))));

    private static async Task<List<BsonDocument>> SignOffAudits(Seed seed)
    {
        var filter = Scoped(seed.Scope);
        filter.Add("PlanId", seed.Plan.ToString());
        filter.Add("Operation", "SignOff");
        return await seed.Db.GetCollection<BsonDocument>("sandop_audit").Find(filter).ToListAsync();
    }

    private static async Task ApproveRoles(Seed seed, Guid snapshot, IEnumerable<string> roles)
    {
        foreach (var role in roles) Assert.Equal(201, (await SignAs(seed, Person(seed), snapshot, role)).Status);
    }

    // ── AC-SG03 (S-D2) ───────────────────────────────────────────────────────────────────────────────────────────────

    [Fact] // AC-SG03: a second role of the same person, sequentially, is refused by the index and classified — zero writes
    public async Task AC_SG03_same_person_second_role_on_the_same_snapshot_is_409_SIGN_OFF_SAME_ACTOR_with_zero_writes()
    {
        var seed = await Seeded();
        var person = Person(seed);
        Assert.Equal(201, (await SignAs(seed, person, seed.Snapshot, "Finance")).Status);
        var before = await Counts(seed);
        var version = (await RawPlan(seed))["Version"].ToInt64();

        var second = await SignAs(seed, person, seed.Snapshot, "Executive");

        Assert.Equal(409, second.Status);
        Assert.Equal("SIGN_OFF_SAME_ACTOR", second.Code);
        Assert.Equal(before, await Counts(seed));
        Assert.Equal(version, (await RawPlan(seed))["Version"].ToInt64());
    }

    [Fact] // AC-SG03: same person, same role → the r1 code; the double collision also answers SIGN_OFF_ALREADY_RECORDED
    public async Task AC_SG03_same_person_same_role_is_SIGN_OFF_ALREADY_RECORDED()
    {
        var seed = await Seeded();
        var person = Person(seed);
        Assert.Equal(201, (await SignAs(seed, person, seed.Snapshot, "Finance")).Status);
        var before = await Counts(seed);
        var again = await SignAs(seed, person, seed.Snapshot, "Finance", "Rejected");
        Assert.Equal(409, again.Status);
        Assert.Equal("SIGN_OFF_ALREADY_RECORDED", again.Code);
        Assert.Equal(before, await Counts(seed));
    }

    [Fact] // AC-SG03: "the same snapshot" — another snapshot of the same plan is another signature set
    public async Task AC_SG03_same_person_other_role_on_another_snapshot_is_201()
    {
        var seed = await Seeded();
        var person = Person(seed);
        Assert.Equal(201, (await SignAs(seed, person, seed.Snapshot, "Finance")).Status);
        var s2 = await Capture(seed);
        Assert.Equal(201, (await SignAs(seed, person, s2, "Executive")).Status);
    }

    // ── AC-SG04 (S-D3, GG-3) ─────────────────────────────────────────────────────────────────────────────────────────

    [Fact] // AC-SG04: five people on the current snapshot — InReview after the fourth, Approved after the fifth
    public async Task AC_SG04_five_people_approving_the_current_snapshot_approve_the_plan_on_the_fifth()
    {
        var seed = await Seeded();
        await ApproveRoles(seed, seed.Snapshot, Roles.Take(4));
        Assert.Equal("InReview", await Status(seed));
        Assert.Equal(201, (await SignAs(seed, Person(seed), seed.Snapshot, Roles[4])).Status);
        Assert.Equal("Approved", await Status(seed));
        Assert.Equal(seed.Snapshot.ToString(), (await Plan(seed)).GetProperty("currentSnapshotId").GetString());
    }

    [Fact] // AC-SG04: five approvals spread over two snapshots leave the plan InReview
    public async Task AC_SG04_five_approvals_spread_over_two_snapshots_stay_in_review()
    {
        var seed = await Seeded();
        await ApproveRoles(seed, seed.Snapshot, Roles.Take(3));
        var s2 = await Capture(seed);
        await ApproveRoles(seed, s2, Roles.Skip(3));
        Assert.Equal("InReview", await Status(seed));
    }

    [Fact] // AC-SG04: four on S1, capture S2, fifth on S1 → 201 InReview, current S2; five new on S2 approve (count reset)
    public async Task AC_SG04_an_old_snapshot_never_completes_approval_and_a_new_capture_resets_the_count()
    {
        var seed = await Seeded();
        await ApproveRoles(seed, seed.Snapshot, Roles.Take(4));
        var s2 = await Capture(seed);
        Assert.Equal(201, (await SignAs(seed, Person(seed), seed.Snapshot, Roles[4])).Status);
        var plan = await Plan(seed);
        Assert.Equal("InReview", plan.GetProperty("status").GetString());
        Assert.Equal(s2.ToString(), plan.GetProperty("currentSnapshotId").GetString());

        await ApproveRoles(seed, s2, Roles.Take(4));
        Assert.Equal("InReview", await Status(seed));
        Assert.Equal(201, (await SignAs(seed, Person(seed), s2, Roles[4])).Status);
        Assert.Equal("Approved", await Status(seed));
    }

    // ── AC-SG05 (S-D3, GG-3, GG-2) ───────────────────────────────────────────────────────────────────────────────────

    [Theory] // AC-SG05: a Rejected on the current snapshot rejects at once — first sign-off or after approvals
    [InlineData(0)]
    [InlineData(3)]
    public async Task AC_SG05_a_rejection_on_the_current_snapshot_rejects_the_plan_and_closes_capture_and_sign_off(int approvalsFirst)
    {
        var seed = await Seeded();
        await ApproveRoles(seed, seed.Snapshot, Roles.Take(approvalsFirst));
        var rejected = await SignAs(seed, Person(seed), seed.Snapshot, Roles[4], "Rejected");
        Assert.Equal(201, rejected.Status);
        Assert.Equal("Rejected", await Status(seed));
        Assert.Equal(seed.Plan.ToString(), (await RawPlan(seed))["UniquenessRelease"].AsString);

        var signOffsBefore = await seed.Db.GetCollection<BsonDocument>("sandop_sign_offs").Find(Scoped(seed.Scope)).ToListAsync();
        var before = await Counts(seed);
        var capture = await SandopTestHost.Mutate(seed.Repo, seed.Scope, seed.Fixture, SandopAction.Capture, seed.Plan, Key(), SandopTestHost.Capture());
        Assert.Equal((409, "SANDOP_PLAN_STATE_CONFLICT"), (capture.Status, capture.Code));
        var sign = await SignAs(seed, Person(seed), seed.Snapshot, Roles[0]);
        Assert.Equal((409, "SANDOP_SIGN_OFF_STATE_CONFLICT"), (sign.Status, sign.Code));
        Assert.Equal(before, await Counts(seed));
        var signOffsAfter = await seed.Db.GetCollection<BsonDocument>("sandop_sign_offs").Find(Scoped(seed.Scope)).ToListAsync();
        Assert.Equal(signOffsBefore.Select(d => d.ToJson()), signOffsAfter.Select(d => d.ToJson()));
    }

    [Fact] // AC-SG05: a Rejected on an older snapshot is recorded (201) and changes nothing; no UniquenessRelease
    public async Task AC_SG05_a_rejection_on_an_old_snapshot_is_recorded_and_the_plan_stays_in_review()
    {
        var seed = await Seeded();
        await Capture(seed);
        var rejected = await SignAs(seed, Person(seed), seed.Snapshot, "Finance", "Rejected");
        Assert.Equal(201, rejected.Status);
        Assert.Equal("InReview", await Status(seed));
        Assert.False((await RawPlan(seed)).Contains("UniquenessRelease"));
    }

    // ── AC-SG06 (AA-11, §27.8) ───────────────────────────────────────────────────────────────────────────────────────

    [Fact] // AC-SG06: the transition's audit row, one sign-off event per sign-off, no other event type
    public async Task AC_SG06_the_transition_is_audited_in_the_sign_off_row_and_no_new_event_type_exists()
    {
        var seed = await Seeded();
        var old = seed.Snapshot;
        var current = await Capture(seed);
        Assert.Equal(201, (await SignAs(seed, Person(seed), old, "Finance")).Status);
        await ApproveRoles(seed, current, Roles);

        var audits = await SignOffAudits(seed);
        Assert.Equal(6, audits.Count);
        var transition = Assert.Single(audits, a => a["PlanStatusAfter"].AsString == "Approved");
        Assert.Equal("InReview", transition["PlanStatusBefore"].AsString);
        Assert.Equal(current.ToString(), transition["SnapshotId"].AsString);
        var oldRow = Assert.Single(audits, a => a["SnapshotId"].AsString == old.ToString());
        Assert.Equal(("InReview", "InReview"), (oldRow["PlanStatusBefore"].AsString, oldRow["PlanStatusAfter"].AsString));
        Assert.All(audits.Where(a => a != transition), a => Assert.Equal("InReview", a["PlanStatusAfter"].AsString));

        var events = (await seed.Db.GetCollection<BsonDocument>("sandop_outbox").Find(Scoped(seed.Scope)).ToListAsync())
            .Select(x => JsonDocument.Parse(x["Envelope"].AsString).RootElement.GetProperty("eventType").GetString()).ToList();
        Assert.Equal(6, events.Count(e => e == "sandop.sign-off.recorded.v1"));
        Assert.All(events, e => Assert.Contains(e, new[] { "sandop.plan.created.v1", "sandop.snapshot.captured.v1", "sandop.sign-off.recorded.v1" }));
        Assert.Equal(1 + 2 + 6, events.Count);
    }

    // AC-SG06: a fault after the sign-off insert leaves nothing — no sign-off, no status, no UniquenessRelease; replay writes
    // nothing. Two fault points: the receipt insert, and the plan's status write itself (SG-S9: a status written in a separate
    // update after the transaction would leave the sign-off recorded and the plan InReview).
    [Theory]
    [InlineData("insert", "sandop_receipts")]
    [InlineData("update", "sandop_plans")]
    public async Task AC_SG06_a_fault_after_the_sign_off_insert_rolls_back_the_rejection_and_a_replay_changes_nothing(string command, string collection)
    {
        var app = "mod0190-dl4-fault-" + Guid.NewGuid();
        var seed = await Seeded(app);
        var person = Person(seed);
        var key = Key();
        var before = await Counts(seed);
        var data = new BsonDocument { { "failCommands", new BsonArray { command } }, { "namespace", "DitenSupplyChain_Mod0190_Test." + collection }, { "appName", app }, { "errorCode", 2 } };
        var configured = await FailPoint.Configure(seed.Db, data, 1);
        SandopResult failed;
        BsonDocument disabled;
        try { failed = await SignAs(seed, person, seed.Snapshot, "Finance", "Rejected", key); }
        finally { disabled = await FailPoint.Disable(seed.Db); }
        Assert.Equal(1, FailPoint.Hits(configured, disabled));
        Assert.Equal((503, "DEPENDENCY_UNAVAILABLE"), (failed.Status, failed.Code));
        Assert.Equal(before, await Counts(seed));
        var raw = await RawPlan(seed);
        Assert.Equal("InReview", raw["Status"].AsString);
        Assert.False(raw.Contains("UniquenessRelease"));

        var recorded = await SignAs(seed, person, seed.Snapshot, "Finance", "Rejected", key);
        Assert.Equal(201, recorded.Status);
        Assert.Equal("Rejected", await Status(seed));
        var afterFirst = await Counts(seed);
        var replay = await SignAs(seed, person, seed.Snapshot, "Finance", "Rejected", key);
        Assert.Equal((201, recorded.Body), (replay.Status, replay.Body));
        Assert.Equal(afterFirst, await Counts(seed));
        Assert.Equal(1, (await SignOffAudits(seed)).Count(a => a["PlanStatusAfter"].AsString == "Rejected"));
    }

    // ── AC-SG07 (§27.7) — engelle eşzamanlı, gerçek çoğaltma kümesi ──────────────────────────────────────────────────

    private static async Task<SandopResult[]> Together(params Func<Task<SandopResult>>[] calls)
    {
        using var gate = new SemaphoreSlim(0);
        var tasks = calls.Select(call => Task.Run(async () => { await gate.WaitAsync(); return await call(); })).ToArray();
        gate.Release(calls.Length);
        return await Task.WhenAll(tasks);
    }

    [Fact] // Y-1: the last two roles at once — both 201, Approved, one audit row carrying the transition
    public async Task AC_SG07_Y1_last_two_approvals_at_once_approve_the_plan()
    {
        for (var round = 0; round < 3; round++)
        {
            var seed = await Seeded();
            await ApproveRoles(seed, seed.Snapshot, Roles.Take(3));
            var results = await Together(() => SignAs(seed, Person(seed), seed.Snapshot, Roles[3]), () => SignAs(seed, Person(seed), seed.Snapshot, Roles[4]));
            Assert.All(results, r => Assert.True(r.Status == 201, $"{r.Status} {r.Code}"));
            Assert.Equal("Approved", await Status(seed));
            Assert.Single(await SignOffAudits(seed), a => a["PlanStatusAfter"].AsString == "Approved");
        }
    }

    [Fact] // Y-2: the fifth role approved by one person and rejected by another at once — exactly one serial history
    public async Task AC_SG07_Y2_approval_and_rejection_race_has_exactly_one_serial_outcome()
    {
        for (var round = 0; round < 3; round++)
        {
            var seed = await Seeded();
            await ApproveRoles(seed, seed.Snapshot, Roles.Take(4));
            var results = await Together(() => SignAs(seed, Person(seed), seed.Snapshot, Roles[4], "Approved"), () => SignAs(seed, Person(seed), seed.Snapshot, Roles[4], "Rejected"));
            Assert.Single(results, r => r.Status == 201);
            var loser = Assert.Single(results, r => r.Status != 201);
            Assert.Equal((409, "SANDOP_SIGN_OFF_STATE_CONFLICT"), (loser.Status, loser.Code));
            var status = await Status(seed);
            Assert.Equal(results[0].Status == 201 ? "Approved" : "Rejected", status);
            var rejections = await seed.Db.GetCollection<BsonDocument>("sandop_sign_offs").CountDocumentsAsync(new BsonDocument { { "PlanId", seed.Plan.ToString() }, { "Decision", "Rejected" } });
            if (status == "Approved") Assert.Equal(0, rejections);
        }
    }

    [Fact] // Y-2 (r8, extra): an old-snapshot rejection racing the current snapshot's fifth approval — the plan is Approved in both orders
    public async Task AC_SG07_Y2_old_snapshot_rejection_racing_the_fifth_current_approval_leaves_the_plan_approved()
    {
        for (var round = 0; round < 3; round++)
        {
            var seed = await Seeded();
            var s2 = await Capture(seed);
            await ApproveRoles(seed, s2, Roles.Take(4));
            var results = await Together(() => SignAs(seed, Person(seed), s2, Roles[4]), () => SignAs(seed, Person(seed), seed.Snapshot, "Finance", "Rejected"));
            Assert.Equal(201, results[0].Status);
            Assert.True(results[1].Status == 201 || (results[1].Status, results[1].Code) == (409, "SANDOP_SIGN_OFF_STATE_CONFLICT"), $"{results[1].Status} {results[1].Code}");
            Assert.Equal("Approved", await Status(seed));
            var oldRejections = await seed.Db.GetCollection<BsonDocument>("sandop_sign_offs").CountDocumentsAsync(new BsonDocument { { "SnapshotId", seed.Snapshot.ToString() }, { "Decision", "Rejected" } });
            Assert.Equal(results[1].Status == 201 ? 1 : 0, oldRejections);
        }
    }

    [Fact] // Y-3: the same person signs two roles on one snapshot at once — one 201, one SIGN_OFF_SAME_ACTOR, one sign-off
    public async Task AC_SG07_Y3_same_person_two_roles_at_once_records_exactly_one()
    {
        for (var round = 0; round < 3; round++)
        {
            var seed = await Seeded();
            var person = Person(seed);
            var results = await Together(() => SignAs(seed, person, seed.Snapshot, "Finance"), () => SignAs(seed, person, seed.Snapshot, "Executive"));
            Assert.Single(results, r => r.Status == 201);
            var loser = Assert.Single(results, r => r.Status != 201);
            Assert.Equal((409, "SIGN_OFF_SAME_ACTOR"), (loser.Status, loser.Code));
            Assert.Equal(1, await seed.Db.GetCollection<BsonDocument>("sandop_sign_offs").CountDocumentsAsync(new BsonDocument("PlanId", seed.Plan.ToString())));
        }
    }

    [Fact] // Y-4 (r8): S1's fifth approval racing an S2 capture — (i) Approved and the capture 409, or (ii) S2 current, InReview
    public async Task AC_SG07_Y4_last_approval_racing_a_capture_has_exactly_one_serial_outcome()
    {
        for (var round = 0; round < 3; round++)
        {
            var seed = await Seeded();
            await ApproveRoles(seed, seed.Snapshot, Roles.Take(4));
            var results = await Together(() => SignAs(seed, Person(seed), seed.Snapshot, Roles[4]),
                () => SandopTestHost.Mutate(seed.Repo, seed.Scope, seed.Fixture, SandopAction.Capture, seed.Plan, Key(), SandopTestHost.Capture()));
            Assert.Equal(201, results[0].Status);
            var plan = await Plan(seed);
            if (results[1].Status == 201)
            {
                Assert.Equal("InReview", plan.GetProperty("status").GetString());
                var s2 = SandopTestHost.Id(results[1], "snapshotId");
                Assert.Equal(s2.ToString(), plan.GetProperty("currentSnapshotId").GetString());
                Assert.Equal(0, await seed.Db.GetCollection<BsonDocument>("sandop_sign_offs").CountDocumentsAsync(new BsonDocument("SnapshotId", s2.ToString())));
            }
            else
            {
                Assert.Equal((409, "SANDOP_PLAN_STATE_CONFLICT"), (results[1].Status, results[1].Code));
                Assert.Equal("Approved", plan.GetProperty("status").GetString());
                Assert.Equal(seed.Snapshot.ToString(), plan.GetProperty("currentSnapshotId").GetString());
            }
        }
    }

    [Fact] // Y-5 (r8): five people approve the current snapshot at once — five 201, Approved, one transition row, five events, no 503
    public async Task AC_SG07_Y5_five_concurrent_approvers_all_succeed_and_approve_the_plan()
    {
        for (var round = 0; round < 3; round++)
        {
            var seed = await Seeded();
            var results = await Together(Roles.Select(role => (Func<Task<SandopResult>>)(() => SignAs(seed, Person(seed), seed.Snapshot, role))).ToArray());
            Assert.All(results, r => Assert.True(r.Status == 201, $"{r.Status} {r.Code}"));
            Assert.Equal("Approved", await Status(seed));
            var audits = await SignOffAudits(seed);
            Assert.Equal(5, audits.Count);
            Assert.Single(audits, a => a["PlanStatusAfter"].AsString == "Approved");
            var events = (await seed.Db.GetCollection<BsonDocument>("sandop_outbox").Find(new BsonDocument("PlanId", seed.Plan.ToString())).ToListAsync())
                .Count(x => JsonDocument.Parse(x["Envelope"].AsString).RootElement.GetProperty("eventType").GetString() == "sandop.sign-off.recorded.v1");
            Assert.Equal(5, events);
        }
    }

    // AC-SG07 r9 (F-5): the retry budget measured from behaviour with a server fail point on a write inside the transaction —
    // a WriteConflict labelled TransientTransactionError, n times, on the collection the action writes once per attempt.
    public static TheoryData<string, int, int, string?> Budgets => new()
    {
        { "sign", 4, 201, null }, { "sign", 5, 503, "DEPENDENCY_UNAVAILABLE" },
        { "create", 2, 201, null }, { "create", 3, 503, "DEPENDENCY_UNAVAILABLE" },
        { "capture", 2, 201, null }, { "capture", 3, 503, "DEPENDENCY_UNAVAILABLE" }
    };

    [Theory]
    [MemberData(nameof(Budgets))]
    public async Task AC_SG07_retry_budget_is_five_for_sign_off_and_three_for_create_and_capture(string action, int times, int expected, string? code)
    {
        var app = "mod0190-dl4-budget-" + Guid.NewGuid();
        var (h, db, s, f) = await SandopTestHost.Open(app);
        Guid? plan = null;
        Guid snapshot = Guid.Empty;
        if (action != "create")
        {
            var created = await SandopTestHost.Mutate(h, s, f, SandopAction.Create, null, Key(), SandopTestHost.Create());
            plan = SandopTestHost.Id(created, "sandopPlanId");
            if (action == "sign")
                snapshot = SandopTestHost.Id(await SandopTestHost.Mutate(h, s, f, SandopAction.Capture, plan, Key(), SandopTestHost.Capture()), "snapshotId");
        }
        var (op, collection, body) = action switch
        {
            "sign" => (SandopAction.SignOff, "sandop_sign_offs", Sign(snapshot, "Finance")),
            "create" => (SandopAction.Create, "sandop_plans", SandopTestHost.Create()),
            _ => (SandopAction.Capture, "sandop_snapshots", SandopTestHost.Capture())
        };
        var seed = new Seed(h, db, s, f, plan ?? Guid.Empty, snapshot);
        var before = await Counts(seed);
        var key = Key();
        var data = new BsonDocument
        {
            { "failCommands", new BsonArray { "insert" } }, { "namespace", "DitenSupplyChain_Mod0190_Test." + collection }, { "appName", app },
            { "errorCode", 112 }, { "errorLabels", new BsonArray { "TransientTransactionError" } }
        };
        var configured = await FailPoint.Configure(db, data, times);
        SandopResult result;
        BsonDocument disabled;
        try { result = await SandopTestHost.Mutate(h, s, f, op, plan, key, body); }
        finally { disabled = await FailPoint.Disable(db); }

        Assert.Equal(times, FailPoint.Hits(configured, disabled));
        Assert.True(expected == result.Status, $"{action} × {times}: expected {expected}, got {result.Status} {result.Code}");
        Assert.Equal(code, result.Code);
        var after = await Counts(seed);
        if (expected == 503)
        {
            Assert.Equal(before, after);
            var retried = await SandopTestHost.Mutate(h, s, f, op, plan, key, body);
            Assert.Equal(201, retried.Status);
        }
        else
        {
            // one row per effect collection the action writes (receipt, audit, outbox, and its own document)
            Assert.Equal(1, after[Array.IndexOf(Effects, collection)] - before[Array.IndexOf(Effects, collection)]);
            Assert.Equal(1, after[3] - before[3]);
            Assert.Equal(1, after[4] - before[4]);
            Assert.Equal(1, after[5] - before[5]);
        }
    }

    // ── SG-S19: the double-collision classifier (unit; no production hook) ───────────────────────────────────────────

    [Theory]
    [InlineData("sandop_role_snapshot", null, "SIGN_OFF_ALREADY_RECORDED")]
    [InlineData("sandop_actor_snapshot", true, "SIGN_OFF_ALREADY_RECORDED")]
    [InlineData("sandop_actor_snapshot", false, "SIGN_OFF_SAME_ACTOR")]
    [InlineData("sandop_actor_snapshot", null, null)]
    [InlineData("sandop_receipt_identity", null, null)]
    [InlineData(null, null, null)]
    public void SG_S19_duplicate_key_classification_lets_the_same_role_win_and_never_invents_a_conflict(string? index, bool? sameRole, string? code)
        => Assert.Equal(code, SandopSignOffConflict.Classify(index, sameRole));

    [Fact]
    public void Plan_status_rule_counts_only_the_current_snapshot()
    {
        Assert.Equal("Approved", SandopPlanStatusRule.After(true, "Approved", Roles));
        Assert.Equal("InReview", SandopPlanStatusRule.After(true, "Approved", Roles.Take(4).ToArray()));
        Assert.Equal("InReview", SandopPlanStatusRule.After(false, "Approved", Roles));
        Assert.Equal("Rejected", SandopPlanStatusRule.After(true, "Rejected", []));
        Assert.Equal("InReview", SandopPlanStatusRule.After(false, "Rejected", []));
    }

    // ── AC-SG11 (a)–(e) (GG-2) ───────────────────────────────────────────────────────────────────────────────────────

    private static async Task<Seed> Rejected()
    {
        var seed = await Seeded();
        Assert.Equal(201, (await SignAs(seed, Person(seed), seed.Snapshot, "Finance", "Rejected")).Status);
        Assert.Equal("Rejected", await Status(seed));
        return seed;
    }

    private static Task<SandopResult> CreateSame(Seed seed) =>
        SandopTestHost.Mutate(seed.Repo, seed.Scope, seed.Fixture, SandopAction.Create, null, Key(), SandopTestHost.Create());

    [Fact] // AC-SG11 (a), (c), (d)
    public async Task AC_SG11_a_rejected_plan_releases_its_key_a_third_plan_collides_and_two_rejected_plans_coexist()
    {
        var seed = await Rejected();
        var next = await CreateSame(seed);
        Assert.Equal(201, next.Status);
        var nextId = SandopTestHost.Id(next, "sandopPlanId");
        Assert.False((await RawPlan(seed, nextId)).Contains("UniquenessRelease"));
        Assert.Equal(seed.Plan.ToString(), (await RawPlan(seed))["UniquenessRelease"].AsString);

        var before = await Counts(seed);
        var third = await CreateSame(seed);
        Assert.Equal((409, "SANDOP_PLAN_ALREADY_EXISTS"), (third.Status, third.Code));
        Assert.Equal(before, await Counts(seed));

        // (d): reject the second plan too — two Rejected plans on the same key, and a third plan opens
        var second = seed with { Plan = nextId };
        var s = SandopTestHost.Id(await SandopTestHost.Mutate(seed.Repo, seed.Scope, seed.Fixture, SandopAction.Capture, nextId, Key(), SandopTestHost.Capture()), "snapshotId");
        Assert.Equal(201, (await SignAs(second, Person(seed), s, "Executive", "Rejected")).Status);
        Assert.Equal(201, (await CreateSame(seed)).Status);
        Assert.Equal(2, await seed.Db.GetCollection<BsonDocument>("sandop_plans").CountDocumentsAsync(new BsonDocument { { "TenantId", seed.Scope.TenantId.ToString() }, { "Status", "Rejected" } }));
    }

    [Theory] // AC-SG11 (b): Draft, InReview and Approved keep the key (r1 409, zero writes)
    [InlineData("Draft")]
    [InlineData("InReview")]
    [InlineData("Approved")]
    public async Task AC_SG11_draft_in_review_and_approved_plans_keep_the_key(string state)
    {
        var (h, db, s, f) = await SandopTestHost.Open();
        var created = await SandopTestHost.Mutate(h, s, f, SandopAction.Create, null, Key(), SandopTestHost.Create());
        var plan = SandopTestHost.Id(created, "sandopPlanId");
        var seed = new Seed(h, db, s, f, plan, Guid.Empty);
        if (state != "Draft")
        {
            seed = seed with { Snapshot = await Capture(seed) };
            if (state == "Approved") await ApproveRoles(seed, seed.Snapshot, Roles);
        }
        Assert.Equal(state, await Status(seed));
        var before = await Counts(seed);
        var duplicate = await CreateSame(seed);
        Assert.Equal((409, "SANDOP_PLAN_ALREADY_EXISTS"), (duplicate.Status, duplicate.Code));
        Assert.Equal(before, await Counts(seed));
    }

    [Fact] // AC-SG11 (e): two creates at once after a rejection — exactly one 201 and one 409, one new plan on the key
    public async Task AC_SG11_two_concurrent_creates_after_a_rejection_open_exactly_one_plan()
    {
        for (var round = 0; round < 3; round++)
        {
            var seed = await Rejected();
            var results = await Together(() => CreateSame(seed), () => CreateSame(seed));
            Assert.Single(results, r => r.Status == 201);
            var loser = Assert.Single(results, r => r.Status != 201);
            Assert.Equal((409, "SANDOP_PLAN_ALREADY_EXISTS"), (loser.Status, loser.Code));
            Assert.Equal(1, await seed.Db.GetCollection<BsonDocument>("sandop_plans").CountDocumentsAsync(new BsonDocument { { "TenantId", seed.Scope.TenantId.ToString() }, { "Status", "Draft" } }));
        }
    }
}

/// <summary>Server fail point helpers (the SandopAtomicityTests seam, ölçüm 26–27): the hit count is the count difference.</summary>
internal static class FailPoint
{
    public static Task<BsonDocument> Configure(IMongoDatabase db, BsonDocument data, int times) =>
        db.Client.GetDatabase("admin").RunCommandAsync<BsonDocument>(new BsonDocument { { "configureFailPoint", "failCommand" }, { "mode", new BsonDocument("times", times) }, { "data", data } });
    public static Task<BsonDocument> Disable(IMongoDatabase db) =>
        db.Client.GetDatabase("admin").RunCommandAsync<BsonDocument>(new BsonDocument { { "configureFailPoint", "failCommand" }, { "mode", "off" } });
    public static int Hits(BsonDocument configured, BsonDocument disabled) => disabled["count"].ToInt32() - configured["count"].ToInt32();
}
