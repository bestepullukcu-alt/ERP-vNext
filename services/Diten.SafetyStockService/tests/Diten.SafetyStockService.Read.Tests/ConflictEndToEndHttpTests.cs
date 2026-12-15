using System.Net;
using System.Text.Json;
using Diten.SafetyStockService.Application.Features.ManualQuantities;
using Diten.SafetyStockService.Persistence;
using MongoDB.Driver;
using Xunit;

namespace Diten.SafetyStockService.Read.Tests;

/// <summary>
/// WP-MOD0191-DL1-TEST-GAPS G-4 (AC-S06, PP-1 condition 4): revision / approval / concurrency conflicts answer HTTP 409
/// end to end (real <c>Program</c> host, T-6 guarded, real replica set) with zero partial change — record, trail, receipt
/// counts and the record's technical <c>Version</c> equal before and after — and the policy's business revision moves
/// independently of the technical Version.
/// </summary>
public sealed class ConflictEndToEndHttpTests
{
    private static ManualClock Noon() => new(new DateTimeOffset(2026, 10, 20, 12, 0, 0, TimeSpan.Zero));

    [Fact]
    public async Task AC_S06a_PolicyRevision_WithStaleExpectedVersion_Is409_AndChangesNothing()
    {
        using var host = new Dl1GapHost(Noon(), PolicyMutationMongoTests.Context());
        var actors = Actors.New();
        var policy = await ApprovedPolicyAsync(host, actors);
        var before = await TenantFootprint.ReadAsync(host.Context, actors.Tenant);

        var stale = await host.SendAsync(HttpMethod.Post, $"{Dl1GapHost.Route}/{policy.PolicyId:D}/revisions",
            actors.AuthorToken, actors.Company,
            new { sourceRevisionId = policy.RevisionId, coverageDays = 9, expectedVersion = policy.Version - 1, reason = "Coverage change" });

        Assert.Equal(HttpStatusCode.Conflict, stale.Status);
        Assert.Equal(before, await TenantFootprint.ReadAsync(host.Context, actors.Tenant));
        // The same command with the current version is accepted: the 409 above came from the version alone.
        var current = await host.SendAsync(HttpMethod.Post, $"{Dl1GapHost.Route}/{policy.PolicyId:D}/revisions",
            actors.AuthorToken, actors.Company,
            new { sourceRevisionId = policy.RevisionId, coverageDays = 9, expectedVersion = policy.Version, reason = "Coverage change" });
        Assert.Equal(HttpStatusCode.Created, current.Status);
    }

    [Fact]
    public async Task AC_S06b_ManualQuantitySubmitAndApprove_WithStaleVersion_Are409_AndChangeNothing()
    {
        using var host = new Dl1GapHost(Noon(), PolicyMutationMongoTests.Context());
        var actors = Actors.New();
        var policy = await ApprovedPolicyAsync(host, actors);
        var draft = await CreateQuantityAsync(host, actors, policy);
        Assert.Equal(1, draft.Version);

        var beforeSubmit = await TenantFootprint.ReadAsync(host.Context, actors.Tenant);
        var submit = await Transition(host, actors.AuthorToken, actors, policy, draft.Id, "submit", draft.Version + 1);
        Assert.Equal(HttpStatusCode.Conflict, submit);
        Assert.Equal(beforeSubmit, await TenantFootprint.ReadAsync(host.Context, actors.Tenant));
        Assert.Equal((ManualQuantityStates.Draft, 1L), await StateAsync(host.Context, draft.Id));

        Assert.Equal(HttpStatusCode.OK, await Transition(host, actors.AuthorToken, actors, policy, draft.Id, "submit", 1));
        var beforeApprove = await TenantFootprint.ReadAsync(host.Context, actors.Tenant);
        var approve = await Transition(host, actors.ReviewerToken, actors, policy, draft.Id, "approve", 1);
        Assert.Equal(HttpStatusCode.Conflict, approve);
        Assert.Equal(beforeApprove, await TenantFootprint.ReadAsync(host.Context, actors.Tenant));
        Assert.Equal((ManualQuantityStates.InReview, 2L), await StateAsync(host.Context, draft.Id));
        Assert.Equal(2, await TrailAsync(host.Context, actors.Tenant, draft.Id));
    }

    [Fact]
    public async Task AC_S06c_TwoReviewersApproveTheSameVersionConcurrently_ExactlyOne200_One409()
    {
        using var host = new Dl1GapHost(Noon(), PolicyMutationMongoTests.Context());
        var actors = Actors.New();
        var policy = await ApprovedPolicyAsync(host, actors);
        var secondReviewer = Dl1GapHost.Token(actors.Tenant, Guid.NewGuid(), Dl1GapHost.ReviewerPermissions);
        for (var round = 0; round < 5; round++)
        {
            var record = await CreateQuantityAsync(host, actors, policy, new DateOnly(2026, 11, 2).AddDays(7 * round));
            Assert.Equal(HttpStatusCode.OK, await Transition(host, actors.AuthorToken, actors, policy, record.Id, "submit", 1));
            var before = await TenantFootprint.ReadAsync(host.Context, actors.Tenant);

            using var start = new ManualResetEventSlim(false);
            var first = Task.Run(async () => { start.Wait(); return await Transition(host, actors.ReviewerToken, actors, policy, record.Id, "approve", 2); });
            var second = Task.Run(async () => { start.Wait(); return await Transition(host, secondReviewer, actors, policy, record.Id, "approve", 2); });
            start.Set();
            var statuses = await Task.WhenAll(first, second);

            Assert.Equal(new[] { HttpStatusCode.OK, HttpStatusCode.Conflict }, statuses.OrderBy(s => (int)s));
            // Only the winner's effect: one version step, one trail row, one receipt; the loser left nothing.
            Assert.Equal((ManualQuantityStates.Approved, 3L), await StateAsync(host.Context, record.Id));
            Assert.Equal(3, await TrailAsync(host.Context, actors.Tenant, record.Id));
            var after = await TenantFootprint.ReadAsync(host.Context, actors.Tenant);
            Assert.Equal(before.QuantityReceipts + 1, after.QuantityReceipts);
            Assert.Equal(before.PolicyAudit + 1, after.PolicyAudit);
            Assert.Equal((before.Quantities, before.Policies, before.Revisions, before.PolicyReceipts),
                (after.Quantities, after.Policies, after.Revisions, after.PolicyReceipts));
        }
    }

    [Fact]
    public async Task AC_S06d_BusinessRevisionMovesIndependentlyOfTechnicalVersion_AndA409MovesNeither()
    {
        using var host = new Dl1GapHost(Noon(), PolicyMutationMongoTests.Context());
        var actors = Actors.New();
        var policy = await ApprovedPolicyAsync(host, actors);
        var start = await PolicyAsync(host.Context, policy.PolicyId);

        // Manual quantity commands advance the policy's technical lock Version, not its business revision.
        var record = await CreateQuantityAsync(host, actors, policy);
        Assert.Equal(HttpStatusCode.OK, await Transition(host, actors.AuthorToken, actors, policy, record.Id, "submit", 1));
        var middle = await PolicyAsync(host.Context, policy.PolicyId);
        Assert.Equal(start.Policy.Version + 2, middle.Policy.Version);
        Assert.Equal(start.Policy.CurrentRevisionId, middle.Policy.CurrentRevisionId);
        Assert.Equal((start.Revision.Version, start.Revision.State), (middle.Revision.Version, middle.Revision.State));

        // A 409 (stale business revision version) moves neither the business revision nor the technical Version.
        var stale = await host.SendAsync(HttpMethod.Post, $"{Dl1GapHost.Route}/{policy.PolicyId:D}/revisions",
            actors.AuthorToken, actors.Company,
            new { sourceRevisionId = policy.RevisionId, coverageDays = 8, expectedVersion = policy.Version + 1, reason = "Coverage change" });
        Assert.Equal(HttpStatusCode.Conflict, stale.Status);
        var after = await PolicyAsync(host.Context, policy.PolicyId);
        Assert.Equal((middle.Policy.Version, middle.Policy.CurrentRevisionId, middle.Revision.Version),
            (after.Policy.Version, after.Policy.CurrentRevisionId, after.Revision.Version));

        // The business revision moves (new revision id, its own Version 1) while the technical Version steps once.
        var revised = await host.SendAsync(HttpMethod.Post, $"{Dl1GapHost.Route}/{policy.PolicyId:D}/revisions",
            actors.AuthorToken, actors.Company,
            new { sourceRevisionId = policy.RevisionId, coverageDays = 8, expectedVersion = policy.Version, reason = "Coverage change" });
        Assert.Equal(HttpStatusCode.Created, revised.Status);
        var moved = await PolicyAsync(host.Context, policy.PolicyId);
        Assert.NotEqual(after.Policy.CurrentRevisionId, moved.Policy.CurrentRevisionId);
        Assert.Equal(policy.RevisionId.ToString("D"), moved.Revision.PreviousRevisionId);
        Assert.Equal(1, moved.Revision.Version);
        Assert.Equal(after.Policy.Version + 1, moved.Policy.Version);
    }

    internal sealed record Actors(Guid Tenant, Guid Company, Guid Author, Guid Reviewer, Guid Sku, Guid Warehouse)
    {
        public static Actors New() => new(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        public string AuthorToken => Dl1GapHost.Token(Tenant, Author, Dl1GapHost.AuthorPermissions);
        public string ReviewerToken => Dl1GapHost.Token(Tenant, Reviewer, Dl1GapHost.ReviewerPermissions);
    }

    internal sealed record PolicyRef(Guid PolicyId, Guid RevisionId, long Version);
    internal sealed record QuantityRef(Guid Id, long Version);

    /// <summary>Create (author) → submit (author) → approve (reviewer), all over HTTP; returns the approved revision.</summary>
    internal static async Task<PolicyRef> ApprovedPolicyAsync(Dl1GapHost host, Actors actors)
    {
        var created = await host.SendAsync(HttpMethod.Post, Dl1GapHost.Route, actors.AuthorToken, actors.Company,
            new { skuId = actors.Sku, warehouseId = actors.Warehouse, coverageDays = 5 });
        Assert.Equal(HttpStatusCode.Created, created.Status);
        var policy = Policy(created.Body);
        var submitted = await host.SendAsync(HttpMethod.Post,
            $"{Dl1GapHost.Route}/{policy.PolicyId:D}/revisions/{policy.RevisionId:D}/submit", actors.AuthorToken,
            actors.Company, new { expectedVersion = policy.Version });
        Assert.Equal(HttpStatusCode.OK, submitted.Status);
        policy = Policy(submitted.Body);
        var approved = await host.SendAsync(HttpMethod.Post,
            $"{Dl1GapHost.Route}/{policy.PolicyId:D}/revisions/{policy.RevisionId:D}/approve", actors.ReviewerToken,
            actors.Company, new { expectedVersion = policy.Version });
        Assert.Equal(HttpStatusCode.OK, approved.Status);
        policy = Policy(approved.Body);
        Assert.Equal("Approved", approved.Body.GetProperty("data").GetProperty("state").GetString());
        return policy;
    }

    internal static async Task<QuantityRef> CreateQuantityAsync(Dl1GapHost host, Actors actors, PolicyRef policy,
        DateOnly? from = null)
    {
        var start = from ?? new DateOnly(2026, 10, 19);
        var created = await host.SendAsync(HttpMethod.Post, $"{Dl1GapHost.Route}/{policy.PolicyId:D}/manual-quantities",
            actors.AuthorToken, actors.Company, new
            {
                policyRevisionId = policy.RevisionId, skuId = actors.Sku, warehouseId = actors.Warehouse, quantity = 12m,
                effectiveFrom = start.ToString("yyyy-MM-dd"), effectiveUntil = start.AddDays(6).ToString("yyyy-MM-dd"),
                reason = "Manual safety buffer"
            });
        Assert.Equal(HttpStatusCode.Created, created.Status);
        var data = created.Body.GetProperty("data");
        return new(data.GetProperty("id").GetGuid(), data.GetProperty("version").GetInt64());
    }

    internal static async Task<HttpStatusCode> Transition(Dl1GapHost host, string token, Actors actors, PolicyRef policy,
        Guid quantity, string operation, long expectedVersion)
    {
        using var request = Dl1GapHost.Request(HttpMethod.Post,
            $"{Dl1GapHost.Route}/{policy.PolicyId:D}/manual-quantities/{quantity:D}/{operation}", token, actors.Company,
            new { policyRevisionId = policy.RevisionId, skuId = actors.Sku, warehouseId = actors.Warehouse, expectedVersion });
        using var response = await host.Client.SendAsync(request);
        return response.StatusCode;
    }

    private static PolicyRef Policy(JsonElement body)
    {
        var data = body.GetProperty("data");
        return new(data.GetProperty("policyId").GetGuid(), data.GetProperty("revisionId").GetGuid(),
            data.GetProperty("version").GetInt64());
    }

    private static async Task<(string, long)> StateAsync(SafetyStockMongoContext context, Guid id)
    {
        var document = await context.ManualQuantities.Find(q => q.Id == id.ToString("D")).SingleAsync();
        return (document.State, document.Version);
    }

    private static Task<long> TrailAsync(SafetyStockMongoContext context, Guid tenant, Guid id) =>
        context.Audit.CountDocumentsAsync(a => a.TenantId == tenant.ToString("D") && a.RevisionId == id.ToString("D"));

    private static async Task<(PolicyDocument Policy, PolicyRevisionDocument Revision)> PolicyAsync(
        SafetyStockMongoContext context, Guid policyId)
    {
        var policy = await context.Policies.Find(p => p.Id == policyId.ToString("D")).SingleAsync();
        var revision = await context.Revisions.Find(r => r.Id == policy.CurrentRevisionId).SingleAsync();
        return (policy, revision);
    }
}
