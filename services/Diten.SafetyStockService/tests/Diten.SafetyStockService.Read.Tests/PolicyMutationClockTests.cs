using Diten.SafetyStockService.Application;
using Diten.SafetyStockService.Persistence;
using MongoDB.Driver;
using Xunit;

namespace Diten.SafetyStockService.Read.Tests;

/// <summary>
/// MOD-0191 SMALL-01 (CCC-7 a): the policy mutation store takes every instant from the injected clock — policy and revision
/// timestamps, the decision instant and each audit record. Measured only at hand-set instants, never against the real clock.
/// </summary>
public sealed class PolicyMutationClockTests
{
    private static readonly DateTimeOffset T0 = new(2031, 5, 17, 8, 0, 0, TimeSpan.Zero);

    [PolicyMutationMongoFact]
    public async Task CreateSubmitApprove_StampEveryInstantFromTheInjectedClock()
    {
        var context = PolicyMutationMongoTests.Context();
        var clock = new ManualClock(T0);
        var store = new MongoPolicyMutationStore(context, new PolicyAuditAppender(context), clock);
        var tenant = Guid.NewGuid();
        var company = Guid.NewGuid();
        var sku = Guid.NewGuid();
        var warehouse = Guid.NewGuid();
        var author = Guid.NewGuid();
        var reviewer = Guid.NewGuid();
        var created0 = T0.UtcDateTime;
        var submitted1 = T0.AddHours(1).UtcDateTime;
        var approved2 = T0.AddHours(2).UtcDateTime;

        var created = Receipt(await store.ExecuteAsync(new(PolicyOperation.Create, tenant, company, author, Guid.Empty,
            Guid.Empty, sku, warehouse, 5, null, null, K1Series.Key()), K1Series.All, default), PolicyMutationStatus.Created);
        var policy = await Policy(context, tenant, created);
        Assert.Equal(created0, policy.CreatedAtUtc);
        Assert.Equal(created0, policy.UpdatedAtUtc);
        var revision = await Revision(context, tenant, created);
        Assert.Equal(created0, revision.CreatedAtUtc);
        Assert.Equal(created0, revision.UpdatedAtUtc);
        Assert.Null(revision.DecidedAtUtc);

        clock.Now = T0.AddHours(1);
        var submitted = Receipt(await store.ExecuteAsync(new(PolicyOperation.Submit, tenant, company, author,
            created.PolicyId, created.RevisionId, sku, warehouse, null, created.Version, null, K1Series.Key()),
            K1Series.All, default), PolicyMutationStatus.Updated);
        policy = await Policy(context, tenant, submitted);
        Assert.Equal(created0, policy.CreatedAtUtc);
        Assert.Equal(submitted1, policy.UpdatedAtUtc);
        revision = await Revision(context, tenant, submitted);
        Assert.Equal(created0, revision.CreatedAtUtc);
        Assert.Equal(submitted1, revision.UpdatedAtUtc);
        Assert.Null(revision.DecidedAtUtc);

        clock.Now = T0.AddHours(2);
        var approved = Receipt(await store.ExecuteAsync(new(PolicyOperation.Approve, tenant, company, reviewer,
            submitted.PolicyId, submitted.RevisionId, sku, warehouse, null, submitted.Version, null, K1Series.Key()),
            K1Series.All, default), PolicyMutationStatus.Updated);
        Assert.Equal("Approved", approved.State);
        policy = await Policy(context, tenant, approved);
        Assert.Equal(created0, policy.CreatedAtUtc);
        Assert.Equal(approved2, policy.UpdatedAtUtc);
        revision = await Revision(context, tenant, approved);
        Assert.Equal(created0, revision.CreatedAtUtc);
        Assert.Equal(approved2, revision.UpdatedAtUtc);
        Assert.Equal(approved2, revision.DecidedAtUtc);

        var audits = await context.Audit.Find(a => a.TenantId == tenant.ToString("D") && a.LegalEntityId == company.ToString("D"))
            .ToListAsync();
        Assert.Equal(3, audits.Count);
        Assert.Equal(created0, Assert.Single(audits, a => a.Operation == nameof(PolicyOperation.Create)).OccurredAtUtc);
        Assert.Equal(submitted1, Assert.Single(audits, a => a.Operation == nameof(PolicyOperation.Submit)).OccurredAtUtc);
        Assert.Equal(approved2, Assert.Single(audits, a => a.Operation == nameof(PolicyOperation.Approve)).OccurredAtUtc);
    }

    private static PolicyMutationReceipt Receipt(PolicyMutationResult result, PolicyMutationStatus expected)
    {
        Assert.Equal(expected, result.Status);
        return Assert.IsType<PolicyMutationReceipt>(result.Receipt);
    }

    private static Task<PolicyDocument> Policy(SafetyStockMongoContext context, Guid tenant, PolicyMutationReceipt receipt)
        => context.Policies.Find(p => p.Id == receipt.PolicyId.ToString("D") && p.TenantId == tenant.ToString("D")).SingleAsync();

    private static Task<PolicyRevisionDocument> Revision(SafetyStockMongoContext context, Guid tenant, PolicyMutationReceipt receipt)
        => context.Revisions.Find(r => r.Id == receipt.RevisionId.ToString("D") && r.TenantId == tenant.ToString("D")).SingleAsync();
}
