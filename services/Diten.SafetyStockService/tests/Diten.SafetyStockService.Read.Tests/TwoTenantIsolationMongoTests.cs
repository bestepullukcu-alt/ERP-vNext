using System.Net;
using Diten.SafetyStockService.Application;
using Diten.SafetyStockService.Application.Features.ManualQuantities;
using Diten.SafetyStockService.Persistence;
using Xunit;
using static Diten.SafetyStockService.Read.Tests.K1Series;

namespace Diten.SafetyStockService.Read.Tests;

/// <summary>
/// WP-MOD0191-DL1-TEST-GAPS G-2 (AC-S02, PP-1 condition 2): two tenants × two legal entities on the real stores — the
/// legal entity GUIDs are the SAME in both tenants and every scope uses the SAME SKU / warehouse, so only Tenant and
/// LegalEntity separate the data. Every scope is seeded through the production commands (policy create / submit /
/// approve, manual quantity create / submit / approve / activate; no direct document writes). From each scope, every
/// other scope's records are invisible to reads (list / one / revision / effective) and writes (policy submit / revise,
/// manual quantity create / submit / approve / activate) answer NotFound with zero effect. One read and one write path
/// each also run through the real HTTP host (T-6 guarded).
/// </summary>
public sealed class TwoTenantIsolationMongoTests
{
    private static readonly DateOnly Monday = new(2026, 10, 19);
    private static readonly DateOnly Sunday = new(2026, 10, 25);
    private static readonly DateOnly Asked = new(2026, 10, 21);
    private static ManualClock Noon() => new(new DateTimeOffset(2026, 10, 20, 12, 0, 0, TimeSpan.Zero));

    [Fact]
    public async Task AC_S02_Stores_TwoTenantsTwoCompanies_SeeAndChangeOnlyTheirOwnScope()
    {
        var context = PolicyMutationMongoTests.Context();
        var scopes = await SeedAsync(context);
        var tenants = scopes.Select(s => s.Series.Tenant).Distinct().ToArray();
        var before = await FootprintsAsync(context, tenants);
        var reads = new MongoPolicyReadStore(context);
        var policies = new MongoPolicyMutationStore(context, new PolicyAuditAppender(context), Noon());

        foreach (var attacker in scopes)
        {
            var a = attacker.Series;
            // Reads: the list holds only the attacker's own policy; the effective read finds only its own Active record.
            var listed = await reads.ListAsync(a.Tenant, a.Company, All, default);
            Assert.Equal(new[] { a.Policy.PolicyId }, listed.Select(p => p.Id).ToArray());
            var effective = await a.Store.ReadEffectiveAsync(new(a.Tenant, a.Company, a.Reviewer, a.Sku, a.Warehouse, Asked),
                All, "EA", default);
            Assert.Equal(ManualQuantityStatus.Found, effective.Status);
            Assert.Equal(attacker.Active.Id, effective.Value!.Id);

            foreach (var victim in scopes.Where(s => s != attacker))
            {
                var v = victim.Series;
                var pair = $"{attacker.Name} -> {victim.Name}";
                Assert.True(await reads.GetPolicyAsync(a.Tenant, a.Company, v.Policy.PolicyId, All, default) is null, pair);
                Assert.True(await reads.GetRevisionAsync(a.Tenant, a.Company, v.Policy.PolicyId, v.Policy.RevisionId, All,
                    default) is null, pair);

                Assert.Equal((pair, PolicyMutationStatus.NotFound), (pair, (await policies.ExecuteAsync(new(PolicyOperation.Revise,
                    a.Tenant, a.Company, a.Author, v.Policy.PolicyId, v.Policy.RevisionId, Guid.Empty, Guid.Empty, 9,
                    v.Policy.Version, "Cross scope", Key()), All, default)).Status));
                Assert.Equal((pair, PolicyMutationStatus.NotFound), (pair, (await policies.ExecuteAsync(new(PolicyOperation.Submit,
                    a.Tenant, a.Company, a.Author, v.Policy.PolicyId, v.Policy.RevisionId, Guid.Empty, Guid.Empty, null,
                    v.Policy.Version, null, Key()), All, default)).Status));

                Assert.Equal((pair, ManualQuantityStatus.NotFound), (pair, (await a.Store.ExecuteAsync(new ManualQuantityCommand(
                    ManualQuantityOperation.Create, a.Tenant, a.Company, a.Author, v.Policy.PolicyId, v.Policy.RevisionId,
                    Guid.Empty, a.Sku, a.Warehouse, 99m, Monday, Sunday, "Cross scope", null, Key()), All, "EA", default)).Status));
                Assert.Equal((pair, ManualQuantityStatus.NotFound), (pair, (await a.Store.ExecuteAsync(new ManualQuantityCommand(
                    ManualQuantityOperation.Submit, a.Tenant, a.Company, a.Author, v.Policy.PolicyId, v.Policy.RevisionId,
                    victim.Draft.Id, a.Sku, a.Warehouse, null, null, null, null, victim.Draft.Version, Key()), All, "EA",
                    default)).Status));
                Assert.Equal((pair, ManualQuantityStatus.NotFound), (pair, (await a.Store.ExecuteAsync(new ManualQuantityCommand(
                    ManualQuantityOperation.Approve, a.Tenant, a.Company, a.Reviewer, v.Policy.PolicyId, v.Policy.RevisionId,
                    victim.InReview.Id, a.Sku, a.Warehouse, null, null, null, null, victim.InReview.Version, Key()), All, "EA",
                    default)).Status));
                Assert.Equal((pair, ManualQuantityStatus.NotFound), (pair, (await a.Store.ExecuteAsync(
                    v.Activation(victim.Approved, actor: a.Author, tenant: a.Tenant, company: a.Company), All, "EA",
                    default)).Status));
            }
        }

        Assert.Equal(before, await FootprintsAsync(context, tenants));
        foreach (var scope in scopes)
            await AssertUntouchedAsync(scope);
    }

    [Fact]
    public async Task AC_S02_Http_ForeignScopeReadsAre404OrOwnOnly_AndWritesAre404WithZeroEffect()
    {
        var context = PolicyMutationMongoTests.Context();
        var scopes = await SeedAsync(context);
        var tenants = scopes.Select(s => s.Series.Tenant).Distinct().ToArray();
        using var host = new Dl1GapHost(Noon(), context);
        var before = await FootprintsAsync(context, tenants);

        foreach (var attacker in scopes)
        {
            var a = attacker.Series;
            var reader = Dl1GapHost.Token(a.Tenant, a.Reviewer, Dl1GapHost.ReviewerPermissions);
            var writer = Dl1GapHost.Token(a.Tenant, a.Author, Dl1GapHost.AuthorPermissions);
            var list = await host.SendAsync(HttpMethod.Get, Dl1GapHost.Route, reader, a.Company);
            Assert.Equal(HttpStatusCode.OK, list.Status);
            Assert.Equal(new[] { a.Policy.PolicyId },
                list.Body.GetProperty("data").EnumerateArray().Select(p => p.GetProperty("id").GetGuid()).ToArray());
            var effective = await host.SendAsync(HttpMethod.Get, $"{Dl1GapHost.Route}/manual-quantities/effective" +
                $"?skuId={a.Sku:D}&warehouseId={a.Warehouse:D}&asOf=2026-10-21", reader, a.Company);
            Assert.Equal(HttpStatusCode.OK, effective.Status);
            Assert.Equal((a.Policy.RevisionId, attacker.Active.Version + 1),
                (effective.Body.GetProperty("data").GetProperty("policyRevisionId").GetGuid(),
                 effective.Body.GetProperty("data").GetProperty("recordVersion").GetInt64()));

            foreach (var victim in scopes.Where(s => s != attacker))
            {
                var v = victim.Series;
                var pair = $"{attacker.Name} -> {victim.Name}";
                Assert.Equal((pair, HttpStatusCode.NotFound), (pair, (await host.SendAsync(HttpMethod.Get,
                    $"{Dl1GapHost.Route}/{v.Policy.PolicyId:D}", reader, a.Company)).Status));
                Assert.Equal((pair, HttpStatusCode.NotFound), (pair, (await host.SendAsync(HttpMethod.Post,
                    $"{Dl1GapHost.Route}/{v.Policy.PolicyId:D}/manual-quantities", writer, a.Company, new
                    {
                        policyRevisionId = v.Policy.RevisionId, skuId = a.Sku, warehouseId = a.Warehouse, quantity = 99m,
                        effectiveFrom = "2026-10-19", effectiveUntil = "2026-10-25", reason = "Cross scope"
                    })).Status));
                Assert.Equal((pair, HttpStatusCode.NotFound), (pair, (await host.SendAsync(HttpMethod.Post,
                    $"{Dl1GapHost.Route}/{v.Policy.PolicyId:D}/manual-quantities/{victim.Approved.Id:D}/activate", writer,
                    a.Company, new
                    {
                        policyRevisionId = v.Policy.RevisionId, skuId = a.Sku, warehouseId = a.Warehouse,
                        expectedVersion = victim.Approved.Version
                    })).Status));
            }
        }

        Assert.Equal(before, await FootprintsAsync(context, tenants));
        foreach (var scope in scopes)
            await AssertUntouchedAsync(scope);
    }

    private sealed record Scope(string Name, K1Series Series, ManualQuantityReceipt Active,
        ManualQuantityReceipt Approved, ManualQuantityReceipt InReview, ManualQuantityReceipt Draft);

    /// <summary>T1/LE1, T1/LE2, T2/LE1, T2/LE2 — LE1 and LE2 are the same GUIDs in both tenants; one SKU / warehouse.</summary>
    private static async Task<Scope[]> SeedAsync(SafetyStockMongoContext context)
    {
        var (t1, t2, le1, le2, sku, warehouse) =
            (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var scopes = new List<Scope>();
        foreach (var (name, tenant, company) in new[] { ("T1/LE1", t1, le1), ("T1/LE2", t1, le2), ("T2/LE1", t2, le1), ("T2/LE2", t2, le2) })
        {
            var series = await StartAsync(context, Noon(), tenant: tenant, company: company, sku: sku, warehouse: warehouse);
            var approvedForActive = await series.ApprovedAsync(Monday, Sunday, 12m);
            var active = Ok((await series.ActivateAsync(approvedForActive, series.Author)).Value);
            Assert.Equal(ManualQuantityStates.Active, active.State);
            var approved = await series.ApprovedAsync(Sunday.AddDays(1), Sunday.AddDays(7), 13m);
            var inReview = Ok((await series.SubmitAsync(Ok((await series.CreateAsync(Monday, Sunday, 14m)).Value))).Value);
            var draft = Ok((await series.CreateAsync(Monday, Sunday, 15m)).Value);
            scopes.Add(new(name, series, approvedForActive, approved, inReview, draft));
        }
        return scopes.ToArray();
    }

    private static async Task<TenantFootprint[]> FootprintsAsync(SafetyStockMongoContext context, Guid[] tenants)
    {
        var result = new List<TenantFootprint>();
        foreach (var tenant in tenants) result.Add(await TenantFootprint.ReadAsync(context, tenant));
        return result.ToArray();
    }

    private static async Task AssertUntouchedAsync(Scope scope)
    {
        foreach (var (record, state, version) in new[]
                 {
                     (scope.Active, ManualQuantityStates.Active, 4L), (scope.Approved, ManualQuantityStates.Approved, 3L),
                     (scope.InReview, ManualQuantityStates.InReview, 2L), (scope.Draft, ManualQuantityStates.Draft, 1L)
                 })
        {
            var document = await scope.Series.DocumentAsync(record.Id);
            Assert.Equal((scope.Name, state, version, scope.Series.Company.ToString("D")),
                (scope.Name, document.State, document.Version, document.LegalEntityId));
        }
    }
}
