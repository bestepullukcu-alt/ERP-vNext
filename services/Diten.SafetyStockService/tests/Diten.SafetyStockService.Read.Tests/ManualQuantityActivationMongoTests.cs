using Diten.SafetyStockService.Application;
using Diten.SafetyStockService.Application.Features.ManualQuantities;
using Diten.SafetyStockService.Persistence;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using static Diten.SafetyStockService.Read.Tests.K1Series;

namespace Diten.SafetyStockService.Read.Tests;

/// <summary>
/// MOD-0191 DL-2 — activation (§23.2, K1) on a real replica set: AC-S12, AC-S13, AC-S14, AC-S15 (a), AC-S22 (activation),
/// AC-S32, AC-S35 (a)(c), AC-S38 (a). Every case runs on the production <see cref="ManualQuantityMongoStore"/>.
/// </summary>
public sealed class ManualQuantityActivationMongoTests
{
    private static readonly DateOnly Monday = new(2026, 10, 19);
    private static readonly DateOnly Sunday = new(2026, 10, 25);
    private static ManualClock Noon() => new(new DateTimeOffset(2026, 10, 20, 12, 0, 0, TimeSpan.Zero));

    [PolicyMutationMongoFact]
    public async Task AC_S12_Activation_MakesApprovedActive_AndKeepsEveryBusinessFieldByteForByte()
    {
        var series = await StartAsync(PolicyMutationMongoTests.Context(), Noon());
        var approved = await series.ApprovedAsync(Monday, Sunday, 12m);
        var raw = PolicyMutationMongoTests.Context().ManualQuantities.Database
            .GetCollection<BsonDocument>("mod0191_manual_quantities");
        var before = await raw.Find(new BsonDocument("_id", approved.Id.ToString("D"))).FirstAsync();
        var policyVersion = await series.PolicyVersionAsync();

        // S-2: the preparer, who also submitted, activates; the reviewer is a different person — two people suffice.
        var activated = await series.ActivateAsync(approved, series.Author);

        Assert.Equal(ManualQuantityStatus.Updated, activated.Status);
        Assert.Equal(ManualQuantityStates.Active, activated.Value?.State);
        Assert.Equal(approved.Version + 1, activated.Value?.Version);
        var after = await raw.Find(new BsonDocument("_id", approved.Id.ToString("D"))).FirstAsync();
        var changed = new[] { "State", "Version", "ActivatedBy", "ActivatedAtUtc", "ActivationSource", "UpdatedAtUtc" };
        var stable = before.Elements.Where(e => !changed.Contains(e.Name)).ToList();
        Assert.Contains(stable, e => e.Name == "Quantity");
        Assert.Equal(stable.Select(e => e.Name), after.Elements.Where(e => !changed.Contains(e.Name)).Select(e => e.Name));
        foreach (var element in stable)
            Assert.Equal(element.Value, after[element.Name]);
        var document = await series.DocumentAsync(approved.Id);
        Assert.Equal(series.Author.ToString("D"), document.ActivatedBy);
        Assert.Equal(ManualQuantityActivationSources.Command, document.ActivationSource);
        Assert.Equal(series.Clock.Now.UtcDateTime, document.ActivatedAtUtc);
        Assert.Equal(ManualQuantityKinds.Manual, document.Kind);
        Assert.Equal(policyVersion + 1, await series.PolicyVersionAsync());
        var row = await series.Context.Audit.Find(a => a.RevisionId == approved.Id.ToString("D") &&
            a.Operation == "safety-stock.manual-quantity-activated").SingleAsync();
        Assert.Equal((series.Tenant.ToString("D"), series.Company.ToString("D"), series.Author.ToString("D")),
            (row.TenantId, row.LegalEntityId, row.ActorId));
        Assert.Equal(("Approved", "Active", "Command", 3L, 4L, 12m, "EA"),
            (row.BeforeState, row.AfterState, row.ActivationSource, row.PreviousVersion, row.NextVersion, row.Quantity, row.BaseUomId));
        Assert.Equal(4, await series.TrailCountAsync(approved.Id));

        var effective = await series.ReadAsync(new DateOnly(2026, 10, 21));
        Assert.Equal(ManualQuantityStatus.Found, effective.Status);
        Assert.Equal((12m, "EA", approved.PolicyRevisionId, 4L),
            (effective.Value!.Quantity, effective.Value.BaseUomId, effective.Value.PolicyRevisionId, effective.Value.Version));
    }

    [PolicyMutationMongoFact]
    public async Task AC_S12_S13Boundary_UsesTheInjectedUtcDay_YesterdayConflicts_TodayActivates()
    {
        // The record ends on 2026-10-19. One millisecond before midnight it ends "today"; at midnight it ended "yesterday".
        var series = await StartAsync(PolicyMutationMongoTests.Context(),
            new(new DateTimeOffset(2026, 10, 20, 0, 0, 0, TimeSpan.Zero)));
        var approved = await series.ApprovedAsync(new DateOnly(2026, 10, 13), new DateOnly(2026, 10, 19));
        var receipts = await series.ReceiptCountAsync();

        Assert.Equal(ManualQuantityStatus.Conflict, (await series.ActivateAsync(approved)).Status);
        var unchanged = await series.DocumentAsync(approved.Id);
        Assert.Equal((ManualQuantityStates.Approved, 3L, (string?)null), (unchanged.State, unchanged.Version, unchanged.ActivatedBy));
        Assert.Equal(3, await series.TrailCountAsync(approved.Id));
        Assert.Equal(receipts, await series.ReceiptCountAsync());

        series.Clock.Now = new DateTimeOffset(2026, 10, 19, 23, 59, 59, 999, TimeSpan.Zero);
        Assert.Equal(ManualQuantityStatus.Updated, (await series.ActivateAsync(approved)).Status);
    }

    [PolicyMutationMongoFact]
    public async Task AC_S13_OverlappingActive_Conflicts_SharedDayCounts_AdjacentRangeActivates()
    {
        var series = await StartAsync(PolicyMutationMongoTests.Context(), Noon());
        var first = await series.ApprovedAsync(Monday, Sunday, 10m);
        // S-3: approval no longer checks overlap — both overlapping records are approved.
        var sharesSunday = await series.ApprovedAsync(Sunday, new DateOnly(2026, 10, 31), 11m);
        var adjacent = await series.ApprovedAsync(new DateOnly(2026, 10, 26), new DateOnly(2026, 11, 1), 13m);
        Assert.Equal(ManualQuantityStatus.Updated, (await series.ActivateAsync(first)).Status);
        var receipts = await series.ReceiptCountAsync();
        var policyVersion = await series.PolicyVersionAsync();

        Assert.Equal(ManualQuantityStatus.Conflict, (await series.ActivateAsync(sharesSunday)).Status);
        var blocked = await series.DocumentAsync(sharesSunday.Id);
        Assert.Equal((ManualQuantityStates.Approved, 3L), (blocked.State, blocked.Version));
        Assert.Equal(3, await series.TrailCountAsync(sharesSunday.Id));
        Assert.Equal(4, await series.TrailCountAsync(first.Id));
        Assert.Equal(ManualQuantityStates.Active, (await series.DocumentAsync(first.Id)).State);
        Assert.Equal(receipts, await series.ReceiptCountAsync());
        Assert.Equal(policyVersion, await series.PolicyVersionAsync());
        Assert.Equal(10m, (await series.ReadAsync(Sunday)).Value?.Quantity);

        // End + 1 day = start: touching ranges do not overlap.
        Assert.Equal(ManualQuantityStatus.Updated, (await series.ActivateAsync(adjacent)).Status);
    }

    [PolicyMutationMongoFact]
    public async Task AC_S13_ConcurrentActivationOfTwoOverlappingRecords_ExactlyOneWins()
    {
        var series = await StartAsync(PolicyMutationMongoTests.Context(), Noon());
        var left = await series.ApprovedAsync(Monday, Sunday, 10m);
        var right = await series.ApprovedAsync(new DateOnly(2026, 10, 22), new DateOnly(2026, 10, 28), 11m);

        var results = await Task.WhenAll(series.ActivateAsync(left), series.ActivateAsync(right));

        Assert.Single(results, r => r.Status == ManualQuantityStatus.Updated);
        Assert.Single(results, r => r.Status == ManualQuantityStatus.Conflict);
        Assert.Equal(1, await series.Context.ManualQuantities.CountDocumentsAsync(q =>
            q.TenantId == series.Tenant.ToString("D") && q.State == ManualQuantityStates.Active));
    }

    [PolicyMutationMongoFact]
    public async Task AC_S14_TheApproverCannotActivate_PreparerWhoAlsoSubmittedCan()
    {
        var series = await StartAsync(PolicyMutationMongoTests.Context(), Noon());
        var approved = await series.ApprovedAsync(Monday, Sunday);
        var policyVersion = await series.PolicyVersionAsync();

        Assert.Equal(ManualQuantityStatus.Conflict, (await series.ActivateAsync(approved, series.Reviewer)).Status);
        Assert.Equal(ManualQuantityStates.Approved, (await series.DocumentAsync(approved.Id)).State);
        Assert.Equal(3, await series.TrailCountAsync(approved.Id));
        Assert.Equal(policyVersion, await series.PolicyVersionAsync());

        var document = await series.DocumentAsync(approved.Id);
        Assert.Equal(document.PreparedBy, document.SubmittedBy);
        Assert.Equal(ManualQuantityStatus.Updated, (await series.ActivateAsync(approved, series.Author)).Status);
    }

    [PolicyMutationMongoFact]
    public async Task Activation_OutsideApproved_OrStaleVersion_Conflicts()
    {
        var series = await StartAsync(PolicyMutationMongoTests.Context(), Noon());
        var draft = Ok((await series.CreateAsync(Monday, Sunday)).Value);
        Assert.Equal(ManualQuantityStatus.Conflict, (await series.ActivateAsync(draft)).Status);
        var inReview = Ok((await series.SubmitAsync(draft)).Value);
        Assert.Equal(ManualQuantityStatus.Conflict, (await series.ActivateAsync(inReview)).Status);
        var approved = Ok((await series.ApproveAsync(inReview)).Value);
        Assert.Equal(ManualQuantityStatus.Conflict, (await series.Store.ExecuteAsync(
            series.Activation(approved, version: 2), All, "EA", default)).Status);
        var active = Ok((await series.ActivateAsync(approved)).Value);
        Assert.Equal(ManualQuantityStatus.Conflict, (await series.ActivateAsync(active)).Status);
        Assert.Equal(4, await series.TrailCountAsync(approved.Id));
    }

    [PolicyMutationMongoFact]
    public async Task AC_S22_SameKeySameBody_ReplaysWithoutASecondRow_SameKeyOtherBody_Conflicts()
    {
        var series = await StartAsync(PolicyMutationMongoTests.Context(), Noon());
        var approved = await series.ApprovedAsync(Monday, Sunday);
        var command = series.Activation(approved);

        var first = await series.Store.ExecuteAsync(command, All, "EA", default);
        var replay = await series.Store.ExecuteAsync(command, All, "EA", default);

        Assert.Equal(ManualQuantityStatus.Updated, first.Status);
        Assert.Equal(first, replay);
        Assert.Equal(4, await series.TrailCountAsync(approved.Id));
        Assert.Equal(ManualQuantityStatus.Conflict,
            (await series.Store.ExecuteAsync(command with { ExpectedVersion = 4 }, All, "EA", default)).Status);
        Assert.Equal(4, await series.TrailCountAsync(approved.Id));
    }

    [PolicyMutationMongoFact]
    public async Task AC_S22_TrailRowFailure_LeavesZeroBusinessEffect()
    {
        var series = await StartAsync(PolicyMutationMongoTests.Context(), Noon());
        var approved = await series.ApprovedAsync(Monday, Sunday);
        var broken = series.WithStore(new ThrowingAuditAppender(series.Context,
            row => row.Operation == "safety-stock.manual-quantity-activated"));
        var receipts = await series.ReceiptCountAsync();
        var policyVersion = await series.PolicyVersionAsync();

        Assert.Equal(ManualQuantityStatus.Unavailable, (await broken.ActivateAsync(approved)).Status);

        var document = await series.DocumentAsync(approved.Id);
        Assert.Equal((ManualQuantityStates.Approved, 3L, (string?)null), (document.State, document.Version, document.ActivatedBy));
        Assert.Equal(3, await series.TrailCountAsync(approved.Id));
        Assert.Equal(receipts, await series.ReceiptCountAsync());
        Assert.Equal(policyVersion, await series.PolicyVersionAsync());
    }

    [PolicyMutationMongoFact]
    public async Task AC_S38a_ActivationOnAnotherTenantsOrCompanysRecord_IsNotFoundWithZeroEffect()
    {
        var series = await StartAsync(PolicyMutationMongoTests.Context(), Noon());
        var approved = await series.ApprovedAsync(Monday, Sunday);
        var policyVersion = await series.PolicyVersionAsync();

        Assert.Equal(ManualQuantityStatus.NotFound, (await series.Store.ExecuteAsync(
            series.Activation(approved, tenant: Guid.NewGuid()), All, "EA", default)).Status);
        Assert.Equal(ManualQuantityStatus.NotFound, (await series.Store.ExecuteAsync(
            series.Activation(approved, company: Guid.NewGuid()), All, "EA", default)).Status);

        Assert.Equal(ManualQuantityStates.Approved, (await series.DocumentAsync(approved.Id)).State);
        Assert.Equal(3, await series.TrailCountAsync(approved.Id));
        Assert.Equal(policyVersion, await series.PolicyVersionAsync());
        Assert.Equal(0, await series.Context.ManualQuantityReceipts.CountDocumentsAsync(r =>
            r.QuantityId == approved.Id.ToString("D") && r.State == ManualQuantityStates.Active));
    }

    [PolicyMutationMongoFact]
    public async Task Activation_FailsClosedOnBrokenTrail_AndRefusesAChangedBaseUnit()
    {
        var series = await StartAsync(PolicyMutationMongoTests.Context(), Noon());
        var tampered = await series.ApprovedAsync(Monday, Sunday);
        await series.Context.Audit.UpdateOneAsync(a => a.RevisionId == tampered.Id.ToString("D") &&
            a.Operation == "safety-stock.manual-quantity-submitted",
            Builders<PolicyAuditDocument>.Update.Set(a => a.ActorId, Guid.NewGuid().ToString("D")));
        Assert.Equal(ManualQuantityStatus.Unavailable, (await series.ActivateAsync(tampered)).Status);
        Assert.Equal(ManualQuantityStates.Approved, (await series.DocumentAsync(tampered.Id)).State);

        var other = await series.ApprovedAsync(new DateOnly(2026, 11, 2), new DateOnly(2026, 11, 8));
        Assert.Equal(ManualQuantityStatus.Conflict, (await series.ActivateAsync(other, baseUom: "KG")).Status);
        Assert.Equal(ManualQuantityStates.Approved, (await series.DocumentAsync(other.Id)).State);
    }

    [PolicyMutationMongoFact]
    public async Task AC_S15a_EffectiveRead_ApprovedOnlyIsNotFound_ActiveIsFound_BrokenActiveIsUnavailable()
    {
        var series = await StartAsync(PolicyMutationMongoTests.Context(), Noon());
        var approved = await series.ApprovedAsync(Monday, Sunday, 9m);
        var asOf = new DateOnly(2026, 10, 21);

        Assert.Equal(ManualQuantityStatus.NotFound, (await series.ReadAsync(asOf)).Status);

        Assert.Equal(ManualQuantityStatus.Updated, (await series.ActivateAsync(approved)).Status);
        var found = await series.ReadAsync(asOf);
        Assert.Equal(ManualQuantityStatus.Found, found.Status);
        Assert.Equal((9m, "EA", Monday, Sunday, approved.PolicyRevisionId),
            (found.Value!.Quantity, found.Value.BaseUomId, found.Value.EffectiveFrom, found.Value.EffectiveUntil,
                found.Value.PolicyRevisionId));

        await series.Context.Audit.DeleteOneAsync(a => a.RevisionId == approved.Id.ToString("D") &&
            a.Operation == "safety-stock.manual-quantity-activated");
        Assert.Equal(ManualQuantityStatus.Unavailable, (await series.ReadAsync(asOf)).Status);
    }

    [PolicyMutationMongoFact]
    public async Task AC_S32_ActiveReadSurvivesEveryStateOfANewPolicyRevision()
    {
        var series = await StartAsync(PolicyMutationMongoTests.Context(), Noon());
        var approved = await series.ApprovedAsync(Monday, Sunday, 8m);
        Assert.Equal(ManualQuantityStatus.Updated, (await series.ActivateAsync(approved)).Status);
        var asOf = new DateOnly(2026, 10, 22);

        async Task AssertOwnRevisionAsync()
        {
            var read = await series.ReadAsync(asOf);
            Assert.Equal(ManualQuantityStatus.Found, read.Status);
            Assert.Equal((8m, "EA", Monday, Sunday, approved.PolicyRevisionId),
                (read.Value!.Quantity, read.Value.BaseUomId, read.Value.EffectiveFrom, read.Value.EffectiveUntil,
                    read.Value.PolicyRevisionId));
        }

        await series.PolicyAsync(PolicyOperation.Revise, 7);
        await AssertOwnRevisionAsync();
        await series.PolicyAsync(PolicyOperation.Submit);
        await AssertOwnRevisionAsync();
        await series.PolicyAsync(PolicyOperation.Reject);
        await AssertOwnRevisionAsync();
        await series.PolicyAsync(PolicyOperation.Revise, 9);
        await series.PolicyAsync(PolicyOperation.Submit);
        await series.PolicyAsync(PolicyOperation.Approve);
        await AssertOwnRevisionAsync();

        // The record's own revision must still be approved with its approval trail: without it the read is 503.
        await series.Context.Audit.DeleteOneAsync(a => a.RevisionId == approved.PolicyRevisionId.ToString("D") &&
            a.Operation == "Approve");
        Assert.Equal(ManualQuantityStatus.Unavailable, (await series.ReadAsync(asOf)).Status);
    }

    [PolicyMutationMongoFact]
    public async Task AC_S35ac_NewPolicyRevision_DoesNotLockRecordsOfTheOldRevision_ButBlocksNewNormalRecords()
    {
        var series = await StartAsync(PolicyMutationMongoTests.Context(), Noon());
        var oldRevision = series.Policy.RevisionId;
        // Three records per state of the new revision: one to submit, one to approve, one to activate (ranges disjoint).
        var start = new DateOnly(2026, 11, 2);
        var records = new List<(ManualQuantityReceipt Draft, ManualQuantityReceipt InReview, ManualQuantityReceipt Approved)>();
        for (var i = 0; i < 4; i++)
        {
            var week = start.AddDays(21 * i);
            var draft = Ok((await series.CreateAsync(week, week.AddDays(6))).Value);
            var inReview = Ok((await series.SubmitAsync(Ok((await series.CreateAsync(week.AddDays(7), week.AddDays(13))).Value))).Value);
            var approved = await series.ApprovedAsync(week.AddDays(14), week.AddDays(20));
            records.Add((draft, inReview, approved));
        }

        async Task AssertUnlockedAsync(int index, string newRevisionState)
        {
            var (draft, inReview, approved) = records[index];
            Assert.Equal(newRevisionState, series.Policy.State);
            // Body revision different from the record's own → 409 and zero effect.
            Assert.Equal(ManualQuantityStatus.Conflict, (await series.SubmitAsync(draft, series.Policy.RevisionId)).Status);
            Assert.Equal(ManualQuantityStatus.Conflict, (await series.ApproveAsync(inReview, series.Policy.RevisionId)).Status);
            Assert.Equal(ManualQuantityStatus.Conflict, (await series.ActivateAsync(approved, revision: series.Policy.RevisionId)).Status);
            Assert.Equal((ManualQuantityStates.Draft, ManualQuantityStates.InReview, ManualQuantityStates.Approved),
                ((await series.DocumentAsync(draft.Id)).State, (await series.DocumentAsync(inReview.Id)).State,
                    (await series.DocumentAsync(approved.Id)).State));
            // Own (old, approved) revision → 200.
            Assert.Equal(ManualQuantityStatus.Updated, (await series.SubmitAsync(draft)).Status);
            Assert.Equal(ManualQuantityStatus.Updated, (await series.ApproveAsync(inReview)).Status);
            Assert.Equal(ManualQuantityStatus.Updated, (await series.ActivateAsync(approved)).Status);
            Assert.Equal(oldRevision, (await series.ReadAsync(approved.EffectiveFrom)).Value?.PolicyRevisionId);
        }

        await series.PolicyAsync(PolicyOperation.Revise, 7);
        await AssertUnlockedAsync(0, "Draft");
        Assert.Equal(ManualQuantityStatus.Conflict, (await series.CreateAsync(start, start, revision: series.Policy.RevisionId)).Status);
        Assert.Equal(ManualQuantityStatus.Conflict, (await series.CreateAsync(start, start, revision: oldRevision)).Status);
        await series.PolicyAsync(PolicyOperation.Submit);
        await AssertUnlockedAsync(1, "InReview");
        Assert.Equal(ManualQuantityStatus.Conflict, (await series.CreateAsync(start, start, revision: series.Policy.RevisionId)).Status);
        await series.PolicyAsync(PolicyOperation.Reject);
        await AssertUnlockedAsync(2, "Rejected");
        Assert.Equal(ManualQuantityStatus.Conflict, (await series.CreateAsync(start, start, revision: series.Policy.RevisionId)).Status);
        await series.PolicyAsync(PolicyOperation.Revise, 9);
        await series.PolicyAsync(PolicyOperation.Submit);
        await series.PolicyAsync(PolicyOperation.Approve);
        await AssertUnlockedAsync(3, "Approved");

        // AC-S35 (c): once the new revision is approved, a new normal record binds to it; the old one no longer takes new records.
        Assert.Equal(ManualQuantityStatus.Conflict, (await series.CreateAsync(start, start, revision: oldRevision)).Status);
        var bound = await series.CreateAsync(start, start, revision: series.Policy.RevisionId);
        Assert.Equal(ManualQuantityStatus.Created, bound.Status);
        Assert.Equal(series.Policy.RevisionId, bound.Value?.PolicyRevisionId);
    }
}
