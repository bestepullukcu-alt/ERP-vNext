using Diten.Platform.Application.Contracts.Audit;
using Diten.Platform.Application.Features.Audit;
using Diten.Platform.Domain.Enums;
using Xunit;

namespace Diten.Platform.Application.Tests.Audit;

/// <summary>
/// P12-PLATFORM-BANK-AUDIT-MAP-01 (MOD-0289 DL-1, WP-0289-DL1 P-12; D142/D143) — the ten bank / branch intents MDM sends
/// (<c>BankAuditIntentFactory</c>: aggregate <c>Bank</c> / <c>BankBranch</c>, operation the <c>MasterDataAuditOperation</c>
/// name) map on their own aggregate, and the acceptance service accepts them instead of answering MappingUnsupported.
/// </summary>
public sealed class TrustedSourceAuditIntentBankMapTests
{
    public static IEnumerable<object[]> BankMappings()
    {
        yield return ["Bank", "BankCreated", AuditOperation.Create, "1"];
        yield return ["Bank", "BankUpdated", AuditOperation.Update, "2"];
        yield return ["Bank", "BankActivated", AuditOperation.Activate, "3"];
        yield return ["Bank", "BankDeactivated", AuditOperation.Deactivate, "4"];
        yield return ["Bank", "BankDeleted", AuditOperation.Delete, "5"];
        yield return ["BankBranch", "BankBranchCreated", AuditOperation.Create, "6"];
        yield return ["BankBranch", "BankBranchUpdated", AuditOperation.Update, "7"];
        yield return ["BankBranch", "BankBranchActivated", AuditOperation.Activate, "8"];
        yield return ["BankBranch", "BankBranchDeactivated", AuditOperation.Deactivate, "9"];
        yield return ["BankBranch", "BankBranchDeleted", AuditOperation.Delete, "10"];
    }

    [Theory]
    [MemberData(nameof(BankMappings))]
    public void P12_bank_and_branch_pairs_map_to_their_own_entity_and_operation(
        string aggregate, string operation, AuditOperation expected, string ordinal)
    {
        Assert.True(TrustedSourceAuditIntentOperationMap.TryMap(aggregate, operation, out var entity, out var actual));
        Assert.Equal(aggregate, entity);
        Assert.Equal(expected, actual);
        Assert.Contains(operation, TrustedSourceAuditIntentOperationMap.MappedOperationNames);
        _ = ordinal;
    }

    [Theory]
    [MemberData(nameof(BankMappings))]
    public void P12_bank_and_branch_pairs_reject_wrong_aggregate_case_and_numeric_aliases(
        string aggregate, string operation, AuditOperation expected, string ordinal)
    {
        _ = expected;
        var otherAggregate = aggregate == "Bank" ? "BankBranch" : "Bank";
        foreach (var wrong in new[] { otherAggregate, "BankAccount", "GlobalProduct", aggregate.ToLowerInvariant(), aggregate + " " })
            Assert.False(TrustedSourceAuditIntentOperationMap.TryMap(wrong, operation, out _, out _));
        foreach (var invalid in new[] { ordinal, operation.ToLowerInvariant(), operation + " ", operation + ".extra", "*" })
            Assert.False(TrustedSourceAuditIntentOperationMap.TryMap(aggregate, invalid, out _, out _));
    }

    [Theory]
    [MemberData(nameof(BankMappings))]
    public async Task P12_an_MDM_bank_intent_is_accepted_not_mapping_unsupported(
        string aggregate, string operation, AuditOperation expected, string ordinal)
    {
        _ = ordinal;
        var outbox = new CapturingOutbox();
        var service = new TrustedSourceAuditIntentAcceptanceService(outbox,
            new FixedTimeProvider(TrustedSourceAuditIntentTestData.Now),
            new Diten.Platform.Application.Tests.Tasks.FakeUserDisplayNameResolver(),
            new Diten.Platform.Common.Tenancy.TenantContext(),
            Microsoft.Extensions.Logging.Abstractions.NullLogger<TrustedSourceAuditIntentAcceptanceService>.Instance);
        var aggregateId = Guid.Parse("30000000-0000-0000-0000-000000000003");
        // The shape BankAuditIntentFactory writes: source Diten.MDM, the aggregate / operation by name, snapshot "Aggregate/{id:N}/{post}".
        var envelope = TrustedSourceAuditIntentTestData.Envelope() with
        {
            AggregateType = aggregate,
            AggregateId = aggregateId,
            Operation = operation,
            PreVersion = -1,
            PostVersion = 0,
            Sequence = 1,
            SnapshotReference = $"{aggregate}/{aggregateId:N}/0"
        };

        var result = await service.AcceptAsync(envelope);

        Assert.NotEqual(TrustedSourceAuditIntentAcceptanceResult.AcceptanceStatus.MappingUnsupported, result.Status);
        Assert.Equal(TrustedSourceAuditIntentAcceptanceResult.AcceptanceStatus.Accepted, result.Status);
        Assert.Equal(1, outbox.Calls);
        Assert.Equal(aggregate, outbox.EntityType);
        Assert.Equal(expected, outbox.Operation);
    }

    [Fact]
    public async Task P12_a_bank_operation_on_the_branch_aggregate_is_still_mapping_unsupported()
    {
        var outbox = new CapturingOutbox();
        var service = new TrustedSourceAuditIntentAcceptanceService(outbox,
            new FixedTimeProvider(TrustedSourceAuditIntentTestData.Now),
            new Diten.Platform.Application.Tests.Tasks.FakeUserDisplayNameResolver(),
            new Diten.Platform.Common.Tenancy.TenantContext(),
            Microsoft.Extensions.Logging.Abstractions.NullLogger<TrustedSourceAuditIntentAcceptanceService>.Instance);
        var envelope = TrustedSourceAuditIntentTestData.Envelope() with { AggregateType = "BankBranch", Operation = "BankCreated" };

        var result = await service.AcceptAsync(envelope);

        Assert.Equal(TrustedSourceAuditIntentAcceptanceResult.AcceptanceStatus.MappingUnsupported, result.Status);
        Assert.Equal(0, outbox.Calls);
    }

    private sealed class CapturingOutbox : ITrustedSourceAuditIntentOutbox
    {
        public int Calls { get; private set; }
        public string? EntityType { get; private set; }
        public AuditOperation Operation { get; private set; }

        public Task<TrustedSourceAuditIntentAcceptanceResult> AcceptAsync(
            TrustedSourceAuditIntentEnvelope envelope,
            string centralIdempotencyKey,
            string sourceIntentFingerprint,
            string mappedEntityType,
            AuditOperation mappedOperation,
            TrustedSourceAuditActor actor,
            CancellationToken ct = default)
        {
            Calls++;
            EntityType = mappedEntityType;
            Operation = mappedOperation;
            return Task.FromResult(TrustedSourceAuditIntentAcceptanceResult.Accepted(new(
                "ack",
                centralIdempotencyKey,
                envelope.ContractVersion,
                TrustedSourceAuditIntentTestData.Now,
                false)));
        }
    }

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
