using System.Text.Json.Nodes;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using Diten.SupplyChainService.Application.Common;
using Diten.SupplyChainService.Infrastructure.Features.SandopPlans;
using Diten.SupplyChainService.Tests.Common;

namespace Diten.SupplyChainService.Tests.SandopPlans;

/// <summary>
/// MOD-0190 DL-4 over HTTP on the shared bounded-slice host (Common/SandopCapacityHttpHost, unchanged): AC-SG01 (S-D1
/// role-per-key permission), AC-SG03's tenant-admin line, AC-SG06's central record and AC-SG08 (the §27.6 order).
/// "Zero writes" = no new document in the five S&amp;OP effect collections nor in central_audit_outbox.
/// </summary>
[Collection(SandopCapacityHttpCollection.Name)]
public sealed class SandopSignOffHttpTests
{
    private const string Plans = "/api/supply-chain/sandop-plans";
    private static readonly string[] Roles = ["DemandPlanning", "SupplyPlanning", "Finance", "Operations", "Executive"];
    private static readonly string[] Written = ["sandop_plans", "sandop_snapshots", "sandop_sign_offs", "sandop_receipts", "sandop_audit", "sandop_outbox", "central_audit_outbox"];
    private readonly SandopCapacityHttpHost _host;
    public SandopSignOffHttpTests(SandopCapacityHttpHost host) => _host = host;

    private static string Key() => "k-" + Guid.NewGuid();
    private static string RoleKey(string role) => SandopPermissions.SignOffRoleKeys[role];
    private string Signer(params string[] permissions) => _host.Token(permissions: permissions, actor: Guid.NewGuid());

    private static JsonObject CaptureBody() => new()
    {
        ["demandPlanId"] = "dp-2027", ["demandPlanVersion"] = "3", ["sourceCapturedAt"] = "2026-09-15T09:45:00Z",
        ["sourceChecksum"] = "sha256:abc", ["supplyInputRefs"] = new JsonArray()
    };
    private static JsonObject SignBody(Guid snapshot, string role, string decision = "Approved") =>
        new() { ["snapshotId"] = snapshot, ["role"] = role, ["decision"] = decision };

    private async Task<(Guid Plan, Guid Snapshot)> Seed()
    {
        var token = _host.Token();
        var created = await _host.Send("POST", Plans, SandopCapacityHttpHost.SandopPlan(), token, Key());
        Assert.Equal(201, created.Status);
        var plan = Guid.Parse(created.Json!["sandopPlanId"]!.GetValue<string>());
        var captured = await _host.Send("POST", $"{Plans}/{plan}/snapshots", CaptureBody(), token, Key());
        Assert.Equal(201, captured.Status);
        return (plan, Guid.Parse(captured.Json!["snapshotId"]!.GetValue<string>()));
    }

    private Task<SandopCapacityHttpHost.Reply> Sign(Guid plan, JsonNode body, string token, string? key = null, Guid? legalEntity = null) =>
        _host.Send("POST", $"{Plans}/{plan}/sign-offs", body, token, key ?? Key(), legalEntity: legalEntity);

    private async Task<long[]> Counts() =>
        await Task.WhenAll(Written.Select(n => _host.Database.GetCollection<BsonDocument>(n).CountDocumentsAsync(FilterDefinition<BsonDocument>.Empty)));

    private async Task<string> Status(Guid plan) =>
        (await _host.Send("GET", $"{Plans}/{plan}", null, _host.Token(), Key())).Json!["status"]!.GetValue<string>();

    /// <summary>A plan that belongs to another tenant: a copy of a real plan document with another TenantId.</summary>
    private async Task<Guid> ForeignPlan(Guid plan)
    {
        var plans = _host.Database.GetCollection<BsonDocument>("sandop_plans");
        var copy = await plans.Find(new BsonDocument("_id", plan.ToString())).SingleAsync();
        var foreign = Guid.NewGuid();
        copy["_id"] = foreign.ToString();
        copy["TenantId"] = Guid.NewGuid().ToString();
        copy["HorizonStart"] = "1900-01-01"; // its own key: the copy must not collide with the original on the active-plan guard
        await plans.InsertOneAsync(copy);
        return foreign;
    }

    // ── AC-SG01 ──────────────────────────────────────────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData("DemandPlanning")]
    [InlineData("SupplyPlanning")]
    [InlineData("Finance")]
    [InlineData("Operations")]
    [InlineData("Executive")]
    public async Task AC_SG01_each_role_key_alone_or_sign_off_record_alone_signs_and_another_role_key_or_none_is_403(string role)
    {
        // (a) only this role's key, no .sign-off.record → 201
        var (planA, snapshotA) = await Seed();
        var a = await Sign(planA, SignBody(snapshotA, role), Signer(RoleKey(role)));
        Assert.True(a.Status == 201, $"(a) {role}: {a.Status} {a.Body}");

        // (b) only .sign-off.record → 201 (the published meaning is not narrowed, PKS-001 §2)
        var (planB, snapshotB) = await Seed();
        var b = await Sign(planB, SignBody(snapshotB, role), Signer(SandopPermissions.SignOff));
        Assert.True(b.Status == 201, $"(b) {role}: {b.Status} {b.Body}");

        // (c) only another role's key → 403 FORBIDDEN, zero writes; a foreign tenant's plan id is 403 too (no plan read)
        var (planC, snapshotC) = await Seed();
        var other = Roles.First(r => r != role);
        var before = await Counts();
        var c = await Sign(planC, SignBody(snapshotC, role), Signer(RoleKey(other)));
        Assert.Equal((403, "FORBIDDEN"), (c.Status, c.Code));
        Assert.Equal(before, await Counts());
        var foreign = await ForeignPlan(planC);
        before = await Counts();
        var cForeign = await Sign(foreign, SignBody(snapshotC, role), Signer(RoleKey(other)));
        Assert.Equal((403, "FORBIDDEN"), (cForeign.Status, cForeign.Code));
        Assert.Equal(before, await Counts());

        // (d) none of the six sign-off keys → 403 at the gate
        var d = await Sign(planC, SignBody(snapshotC, role), Signer(SandopPermissions.Read, SandopPermissions.Create, SandopPermissions.Capture));
        Assert.Equal((403, "FORBIDDEN"), (d.Status, d.Code));
        Assert.Equal(before, await Counts());
    }

    // ── AC-SG03 / AC-SG08: same person ───────────────────────────────────────────────────────────────────────────────

    [Fact] // the tenant admin (every key, .sign-off.record included) has no exception
    public async Task AC_SG03_a_tenant_admin_signing_a_second_role_is_409_SIGN_OFF_SAME_ACTOR_with_zero_writes()
    {
        var (plan, snapshot) = await Seed();
        var admin = _host.Token(permissions: SandopCapacityHttpHost.AllPermissions.Concat(SandopPermissions.SignOffRoleKeys.Values).ToArray(), actor: Guid.NewGuid());
        Assert.Equal(201, (await Sign(plan, SignBody(snapshot, "Finance"), admin)).Status);
        var before = await Counts();
        var second = await Sign(plan, SignBody(snapshot, "Executive"), admin);
        Assert.Equal((409, "SIGN_OFF_SAME_ACTOR"), (second.Status, second.Code));
        var same = await Sign(plan, SignBody(snapshot, "Finance", "Rejected"), admin);
        Assert.Equal((409, "SIGN_OFF_ALREADY_RECORDED"), (same.Status, same.Code));
        Assert.Equal(before, await Counts());
    }

    // ── AC-SG06: the central record of the transition ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC_SG06_each_sign_off_files_one_central_Update_record_and_a_replay_files_none()
    {
        var (plan, snapshot) = await Seed();
        var central = _host.Database.GetCollection<BsonDocument>("central_audit_outbox");
        var filter = new BsonDocument { { "RequestType", "RecordSandopSignOffCommand" }, { "EntityId", plan.ToString() } };
        for (var i = 0; i < 4; i++) Assert.Equal(201, (await Sign(plan, SignBody(snapshot, Roles[i]), Signer(RoleKey(Roles[i])))).Status);
        var key = Key();
        var last = Signer(RoleKey(Roles[4]));
        Assert.Equal(201, (await Sign(plan, SignBody(snapshot, Roles[4]), last, key)).Status);
        Assert.Equal("Approved", await Status(plan));

        var records = await central.Find(filter).ToListAsync();
        Assert.Equal(5, records.Count);
        Assert.All(records, r =>
        {
            Assert.Equal(SupplyChainCentralAudit.Update, r["Operation"].AsString);
            Assert.Equal(SupplyChainCentralAudit.SandopModule, r["SourceModule"].AsString);
        });
        var before = await Counts();
        var replay = await Sign(plan, SignBody(snapshot, Roles[4]), last, key);
        Assert.Equal(201, replay.Status);
        Assert.Equal(before, await Counts());
        Assert.Equal(5, await central.CountDocumentsAsync(filter));
    }

    // ── AC-SG08 (§27.6 order) ────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC_SG08_the_role_check_comes_after_the_body_and_the_MDM_step_and_before_the_plan_read()
    {
        var (plan, snapshot) = await Seed();
        var foreign = await ForeignPlan(plan);
        var roleless = Signer(RoleKey("Finance")); // signs as Executive below: no .sign-off.record, no Executive key
        var roleKeyed = Signer(RoleKey("Executive"));
        var before = await Counts();

        // role-keyless + another tenant's plan → 403; role-keyed + another tenant's plan → 404
        var r1 = await Sign(foreign, SignBody(snapshot, "Executive"), roleless);
        Assert.Equal((403, "FORBIDDEN"), (r1.Status, r1.Code));
        var r2 = await Sign(foreign, SignBody(snapshot, "Executive"), roleKeyed);
        Assert.Equal((404, "UNKNOWN_SANDOP_PLAN"), (r2.Status, r2.Code));

        // none of the six + malformed body → 403 at the gate; role-keyless + malformed body → 400
        var malformed = new JsonObject { ["snapshotId"] = "not-a-guid", ["role"] = "Executive" };
        var r3 = await Sign(plan, malformed, Signer(SandopPermissions.Read));
        Assert.Equal((403, "FORBIDDEN"), (r3.Status, r3.Code));
        var r4 = await Sign(plan, malformed, roleless);
        Assert.Equal(400, r4.Status);

        // role-keyless + a foreign legal entity → 404 (MDM step before the role check); MDM unreachable → 503
        try
        {
            _host.LegalEntityValidator.Outcome = LegalEntityScopeOutcome.NotReferenceable;
            var r5 = await Sign(plan, SignBody(snapshot, "Executive"), roleless, legalEntity: Guid.NewGuid());
            Assert.Equal((404, "UNKNOWN_SANDOP_PLAN"), (r5.Status, r5.Code));
            _host.LegalEntityValidator.Outcome = LegalEntityScopeOutcome.Unavailable;
            var r6 = await Sign(plan, SignBody(snapshot, "Executive"), roleless);
            Assert.Equal((503, "DEPENDENCY_UNAVAILABLE"), (r6.Status, r6.Code));
        }
        finally { _host.LegalEntityValidator.Outcome = LegalEntityScopeOutcome.Valid; }
        Assert.Equal(before, await Counts());

        // role-keyed + another plan's snapshot → 422
        var (_, otherSnapshot) = await Seed();
        var r7 = await Sign(plan, SignBody(otherSnapshot, "Executive"), roleKeyed);
        Assert.Equal((422, "INVALID_SNAPSHOT_REFERENCE"), (r7.Status, r7.Code));

        // same person + same role → ALREADY_RECORDED; another role → SAME_ACTOR
        var person = Signer(SandopPermissions.SignOff);
        Assert.Equal(201, (await Sign(plan, SignBody(snapshot, "Finance"), person)).Status);
        var r8 = await Sign(plan, SignBody(snapshot, "Finance"), person);
        Assert.Equal((409, "SIGN_OFF_ALREADY_RECORDED"), (r8.Status, r8.Code));
        var r9 = await Sign(plan, SignBody(snapshot, "Operations"), person);
        Assert.Equal((409, "SIGN_OFF_SAME_ACTOR"), (r9.Status, r9.Code));

        // role-keyed + an Approved plan → 409 SANDOP_SIGN_OFF_STATE_CONFLICT
        foreach (var role in Roles.Where(r => r != "Finance"))
            Assert.Equal(201, (await Sign(plan, SignBody(snapshot, role), Signer(RoleKey(role)))).Status);
        Assert.Equal("Approved", await Status(plan));
        var r10 = await Sign(plan, SignBody(snapshot, "Executive"), roleKeyed);
        Assert.Equal((409, "SANDOP_SIGN_OFF_STATE_CONFLICT"), (r10.Status, r10.Code));
    }
}
