using System.IdentityModel.Tokens.Jwt;
using System.Reflection;
using System.Text.Json;
using Diten.Platform.API.Security;
using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Contracts.Audit;
using Diten.Platform.Application.Contracts.RecordCodes;
using Diten.Platform.Application.Features.Audit;
using Diten.Platform.Application.Features.RecordCodes;
using Diten.Platform.Application.Features.RecordCodes.Commands;
using Diten.Platform.Application.Tests.Persistence;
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
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using Xunit.Abstractions;

namespace Diten.Platform.Application.Tests.RecordCodes;

/// <summary>
/// MOD-0040-FU02 DL-3 AC-63…AC-74 — the İKİSİ DE engine end to end on a real replica set: the shipped port
/// (<see cref="InProcessRecordCodeAssignments"/>) resolved from the production container (<c>AddApplication</c>), the production
/// MediatR pipeline and handlers, the DL-1 allocation, the production <c>RecordCodeClaimRepository</c> /
/// <c>RecordCodeCounterRepository</c>, <c>PlatformTransactionExecutor</c>, the canonical in-transaction door and refusal writer
/// and the production outbox processor. The principal is a token validated with the Platform's settings into the request's
/// <see cref="HttpContext"/> — the production <c>JwtTenantAuthorizationContext</c> and <c>ClaimsActorPermissionContext</c> read it.
/// Test doubles only WRAP: a recording / skipping / failing wrapper around the claim store (sequential, no barrier — the r11
/// lesson), a recorder in front of the DL-1 command, and a door that answers <c>false</c> when armed.
/// </summary>
[Collection(DisposableMongoReplicaSetCollection.Name)]
[Trait("Category", "Mongo")]
public sealed class RecordCodeAssignmentMongoTests : IClassFixture<ReplicaSetClassFixture>
{
    private static readonly Guid TenantA = Guid.Parse("40fc0003-0000-4000-8000-00000000a0e1");
    private static readonly Guid TenantB = Guid.Parse("40fc0003-0000-4000-8000-00000000b0e1");
    private static readonly Guid Suspended = Guid.Parse("40fc0003-0000-4000-8000-00000000c0e1");
    private static readonly Guid UserA = Guid.Parse("40fc0003-0000-4000-8000-0000000000e1");
    private static readonly Guid UserB = Guid.Parse("40fc0003-0000-4000-8000-0000000000e2");
    private const string TaskTypesManage = "platform.tasks.task-types.manage";
    private const string Reason = "Ekip kısaltması kullanılıyor";
    private const string ChangeReason = "Ekip kısaltmasına geçildi";

    private readonly DisposableMongoReplicaSet _mongo;
    private readonly ITestOutputHelper _output;

    public RecordCodeAssignmentMongoTests(ReplicaSetClassFixture replicaSet, ITestOutputHelper output)
    {
        _mongo = replicaSet.Mongo;
        _output = output;
    }

    private static string Token(Guid? tenant = null, Guid? user = null, params string[] keys) =>
        RecordCodeHttpHost.TenantUserToken(tenant ?? TenantA, user ?? UserA, keys.Length == 0 ? [TaskTypesManage] : keys);

    private Task<AssignmentHost> HostAsync(string orgPrefix = "GMG", bool alignGroupPrefix = true) =>
        AssignmentHost.StartAsync(_mongo, orgPrefix, alignGroupPrefix);

    // ── AC-63 ───────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC63_a_reserved_or_malformed_code_is_refused_by_claim_and_change()
    {
        using var host = await HostAsync();
        var r1 = Guid.NewGuid();

        var reserved = await host.ClaimAsync(Token(), r1, "GMG-TTY-000050", Reason);
        var lowerReserved = await host.ClaimAsync(Token(), r1, "gmg-tty-000050", Reason);
        var malformed = await host.ClaimAsync(Token(), r1, "A_B", Reason);
        Assert.Equal((400, "RECORD_CODE_PATTERN_RESERVED"), Pair(reserved));
        Assert.Equal((400, "RECORD_CODE_PATTERN_RESERVED"), Pair(lowerReserved));
        Assert.Equal((400, "RECORD_CODE_MANUAL_FORMAT_INVALID"), Pair(malformed));
        Assert.Equal(0, await host.ClaimCountAsync());

        Assert.Equal(200, (await host.ClaimAsync(Token(), r1, "denetim", Reason)).StatusCode);
        var changeReserved = await host.ChangeAsync(Token(), r1, "DENETIM", "PLN-000001", ChangeReason);
        var changeMalformed = await host.ChangeAsync(Token(), r1, "DENETIM", "Şube Açılışı", ChangeReason);
        Assert.Equal((400, "RECORD_CODE_PATTERN_RESERVED"), Pair(changeReserved));
        Assert.Equal((400, "RECORD_CODE_MANUAL_FORMAT_INVALID"), Pair(changeMalformed));
        Assert.Equal("DENETIM", Assert.Single(await host.ClaimsAsync()).Code);

        var refusals = (await host.Host.DeliveredAuditEventsAsync()).Where(IsRefusal).ToList();
        Assert.Equal(5, refusals.Count);
        Assert.All(refusals, refusal =>
        {
            Assert.Equal(AuditOutcome.Failed, refusal.Outcome);
            Assert.Equal(11, Convert.ToInt32(refusal.Metadata["EvaluationStep"]));
            Assert.False(refusal.Metadata.ContainsKey("AttemptedCode"));
        });
        Assert.Equal(3, refusals.Count(r => r.RequestType == "ClaimRecordCodeCommand"));
        Assert.Equal(2, refusals.Count(r => r.RequestType == "ChangeRecordCodeCommand"));
    }

    // ── AC-64 ───────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC64_a_manual_code_or_a_change_without_a_reason_is_refused_and_written()
    {
        using var host = await HostAsync();
        var r1 = Guid.NewGuid();
        var refusedReasons = new[] { null, "", "   ", "dokuz-kar", new string('x', 501) };

        foreach (var reason in refusedReasons)
        {
            Assert.Equal((400, "RECORD_CODE_REASON_REQUIRED"), Pair(await host.ClaimAsync(Token(), r1, "DENETIM", reason)));
        }

        Assert.Equal(0, await host.ClaimCountAsync());

        var ten = await host.ClaimAsync(Token(), r1, "DENETIM", "on-karakter");
        var fiveHundred = await host.ClaimAsync(Token(), Guid.NewGuid(), "DENETIM-500", new string('y', 500));
        var trimmed = await host.ClaimAsync(Token(), Guid.NewGuid(), "DENETIM-T", "  " + ChangeReason + "  ");
        Assert.Equal((200, 200, 200), (ten.StatusCode, fiveHundred.StatusCode, trimmed.StatusCode));

        foreach (var reason in refusedReasons)
        {
            Assert.Equal((400, "RECORD_CODE_REASON_REQUIRED"), Pair(await host.ChangeAsync(Token(), r1, "DENETIM", "DENETIM-2", reason!)));
        }

        Assert.Equal("DENETIM", (await host.ActiveAsync(r1))!.Code);

        // A system code with a filled reason is refused — never silently ignored; nothing reaches the DL-1 allocation.
        var systemWithReason = await host.ClaimAsync(Token(), Guid.NewGuid(), null, Reason);
        Assert.Equal((400, "RECORD_CODE_REQUEST_INVALID"), Pair(systemWithReason));
        Assert.Empty(host.Hooks.SentAllocations);

        var events = await host.Host.DeliveredAuditEventsAsync();
        var refusals = events.Where(IsRefusal).ToList();
        Assert.Equal(11, refusals.Count);
        Assert.All(refusals, refusal => Assert.Equal(AuditOutcome.Failed, refusal.Outcome));
        Assert.Equal(10, refusals.Count(r => Convert.ToInt32(r.Metadata["EvaluationStep"]) == 10));
        Assert.Equal(6, Convert.ToInt32(Assert.Single(refusals, r => Convert.ToInt32(r.Metadata["EvaluationStep"]) == 6).Metadata["EvaluationStep"]));
        Assert.All(refusals, refusal =>
        {
            Assert.False(refusal.Metadata.ContainsKey("Reason"));
            Assert.DoesNotContain(refusal.Metadata.Values, value => value is string text && (text.Contains("dokuz") || text.Contains("xxxxxxxxxx")));
        });

        var claimed = events.Where(e => IsSuccess(e, "ClaimRecordCodeCommand")).ToList();
        Assert.Equal(3, claimed.Count);
        Assert.Contains(claimed, e => (string?)e.Metadata["Reason"] == "on-karakter");
        Assert.Contains(claimed, e => (string?)e.Metadata["Reason"] == new string('y', 500));
        Assert.Contains(claimed, e => (string?)e.Metadata["Reason"] == ChangeReason);
    }

    // ── AC-65 ───────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC65_a_preview_reserves_nothing()
    {
        using var host = await HostAsync();

        var first = await host.PreviewAsync(Token());
        var second = await host.PreviewAsync(Token());

        Assert.Equal((200, 200), (first.StatusCode, second.StatusCode));
        Assert.Equal(new RecordCodePreviewResult("GMG-TTY-000001", false), first.Data);
        Assert.Equal(first.Data, second.Data);
        Assert.Equal("{\"suggestedCode\":\"GMG-TTY-000001\",\"isReserved\":false}", JsonSerializer.Serialize(first.Data));
        foreach (var collection in new[] { "record_code_counters", "record_code_allocations", "record_code_claims", "audit_outbox" })
        {
            Assert.Equal(0, await host.Host.CountAsync(collection));
        }

        Assert.Equal(BsonNull.Value, (await host.Host.Collection("record_code_group_prefixes")
                .Find(new BsonDocument("TenantId", new BsonBinaryData(TenantA, GuidRepresentation.Standard))).SingleAsync())
            .GetValue("LockedAtUtc", BsonNull.Value));

        var r1 = Guid.NewGuid();
        Assert.Equal("GMG-TTY-000001", (await host.ClaimAsync(Token(), r1)).Data!.Code);
        Assert.Equal("GMG-TTY-000002", (await host.PreviewAsync(Token())).Data!.SuggestedCode);

        // A preview is a promise, not an allocation: another record's claim in between takes the number.
        var r3 = Guid.NewGuid();
        Assert.Equal("GMG-TTY-000002", (await host.PreviewAsync(Token())).Data!.SuggestedCode);
        Assert.Equal("GMG-TTY-000002", (await host.ClaimAsync(Token(), Guid.NewGuid())).Data!.Code);
        Assert.Equal("GMG-TTY-000003", (await host.ClaimAsync(Token(), r3)).Data!.Code);
    }

    [Fact]
    public async Task AC65_preview_and_claim_refuse_the_same_group_prefix_states()
    {
        using (var missing = await HostAsync(alignGroupPrefix: false))
        {
            var preview = await missing.PreviewAsync(Token());
            var claim = await missing.ClaimAsync(Token(), Guid.NewGuid());
            Assert.Equal((409, "GROUP_PREFIX_MISSING"), Pair(preview));
            Assert.Equal((409, "GROUP_PREFIX_MISSING"), Pair(claim));
        }

        using var mismatch = await AssignmentHost.StartAsync(_mongo, "GMX", alignGroupPrefix: false, seedGroupPrefix: "GMG");
        var mismatchPreview = await mismatch.PreviewAsync(Token());
        var mismatchClaim = await mismatch.ClaimAsync(Token(), Guid.NewGuid());
        Assert.Equal((409, "GROUP_PREFIX_MISMATCH"), Pair(mismatchPreview));
        Assert.Equal((409, "GROUP_PREFIX_MISMATCH"), Pair(mismatchClaim));
        Assert.Equal(0, await mismatch.Host.CountAsync("record_code_claims"));
    }

    // ── AC-66 ───────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC66_a_system_claim_is_one_dl1_allocation_and_one_claim_row()
    {
        using var host = await HostAsync();
        var recordId = Guid.NewGuid();

        var claimed = await host.ClaimAsync(Token(), recordId);

        Assert.Equal(200, claimed.StatusCode);
        Assert.Equal(new RecordCodeClaimResult("GMG-TTY-000001", RecordCodeClaimOrigin.System, false), claimed.Data);
        var sent = Assert.Single(host.Hooks.SentAllocations);
        Assert.Equal((RecordCodePrefixScope.Group, (Guid?)null, $"tty:{recordId:N}", "Diten.Platform"),
            (sent.Request!.PrefixScope, sent.Request.LegalEntityId, sent.Request.IdempotencyKey, sent.CallerService));
        Assert.Equal(36, sent.Request.IdempotencyKey.Length);
        var ledger = Assert.Single(await host.Host.Collection("record_code_allocations").Find(FilterDefinition<BsonDocument>.Empty).ToListAsync());
        Assert.Equal(("Diten.Platform", "GMG-TTY-000001"), (ledger["CallerService"].AsString, ledger["Code"].AsString));
        var claim = Assert.Single(await host.ClaimsAsync());
        Assert.Equal((RecordCodeClaimStatus.Active, RecordCodeClaimOrigin.System, (string?)null, recordId), (claim.Status, claim.Origin, claim.Reason, claim.RecordId));
        var events = await host.Host.DeliveredAuditEventsAsync();
        Assert.Equal(2, events.Count);
        Assert.Single(events, e => e.RequestType == "AllocateRecordCodeCommand" && (string?)e.Metadata["EventName"] == "platform.record-code.allocated");
        Assert.Equal($"tty:{recordId:N}", Assert.Single(events, e => IsSuccess(e, "ClaimRecordCodeCommand")).Metadata["AllocationIdempotencyKey"]);

        var again = await host.ClaimAsync(Token(), recordId);
        Assert.Equal(new RecordCodeClaimResult("GMG-TTY-000001", RecordCodeClaimOrigin.System, true), again.Data);
        Assert.Single(host.Hooks.SentAllocations);
        Assert.Equal(1, await host.Host.CountAsync("record_code_allocations"));
        Assert.Equal(1, await host.ClaimCountAsync());
        Assert.Equal(2, (await host.Host.DeliveredAuditEventsAsync()).Count);
        Assert.Equal(1L, (await host.Host.Collection("record_code_counters").Find(FilterDefinition<BsonDocument>.Empty).SingleAsync())["LastNumber"].ToInt64());
    }

    [Fact]
    public async Task AC66_an_allocation_refusal_or_a_suspended_tenant_writes_no_claim_and_one_refusal_row()
    {
        using (var missing = await HostAsync(alignGroupPrefix: false))
        {
            var refused = await missing.ClaimAsync(Token(), Guid.NewGuid());

            Assert.Equal((409, "GROUP_PREFIX_MISSING"), Pair(refused));
            Assert.Equal(0, await missing.ClaimCountAsync());
            var events = await missing.Host.DeliveredAuditEventsAsync();
            Assert.Equal("platform.record-code.allocation-refused", (string?)Assert.Single(events).Metadata["EventName"]);
            Assert.DoesNotContain(events, IsRefusal);
        }

        using var host = await HostAsync();
        var suspended = await host.ClaimAsync(Token(Suspended), Guid.NewGuid());

        Assert.Equal((403, "RECORD_CODE_TENANT_NOT_ACTIVE"), Pair(suspended));
        Assert.Empty(host.Hooks.SentAllocations);
        Assert.Equal(0, await host.ClaimCountAsync());
        var refusal = Assert.Single(await host.Host.DeliveredAuditEventsAsync());
        Assert.True(IsRefusal(refusal));
        Assert.Equal((AuditOutcome.Denied, 1, Suspended), (refusal.Outcome, Convert.ToInt32(refusal.Metadata["EvaluationStep"]), refusal.TenantId));
    }

    [Fact]
    public async Task AC66_a_lost_second_transaction_is_503_and_the_same_record_then_gets_the_same_code()
    {
        using var host = await HostAsync();
        var recordId = Guid.NewGuid();

        host.Hooks.FailNextInsert = true;
        var lost = await host.ClaimAsync(Token(), recordId);

        Assert.Equal((503, "RECORD_CODE_UNAVAILABLE"), Pair(lost));
        Assert.Equal(0, await host.ClaimCountAsync());
        Assert.Equal("GMG-TTY-000001", Assert.Single(await host.Host.Collection("record_code_allocations").Find(FilterDefinition<BsonDocument>.Empty).ToListAsync())["Code"].AsString);

        var again = await host.ClaimAsync(Token(), recordId);
        Assert.Equal(new RecordCodeClaimResult("GMG-TTY-000001", RecordCodeClaimOrigin.System, false), again.Data);
        Assert.Equal(1, await host.ClaimCountAsync());
        Assert.Equal(1, await host.Host.CountAsync("record_code_allocations"));
        Assert.Equal(2, host.Hooks.SentAllocations.Count);
    }

    // ── AC-67 ───────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC67_a_manual_claim_is_unique_per_type_retired_codes_included()
    {
        using var host = await HostAsync();
        var r1 = Guid.NewGuid();
        var r2 = Guid.NewGuid();

        var claimed = await host.ClaimAsync(Token(), r1, "denetim", "  " + Reason + " ");

        Assert.Equal(new RecordCodeClaimResult("DENETIM", RecordCodeClaimOrigin.Manual, false), claimed.Data);
        Assert.Equal((0L, 0L), (await host.Host.CountAsync("record_code_counters"), await host.Host.CountAsync("record_code_allocations")));
        var row = Assert.Single(await host.ClaimsAsync());
        Assert.Equal((RecordCodeClaimStatus.Active, RecordCodeClaimOrigin.Manual, Reason), (row.Status, row.Origin, row.Reason));
        Assert.Single(await host.Host.DeliveredAuditEventsAsync(), e => IsSuccess(e, "ClaimRecordCodeCommand"));

        Assert.Equal(new RecordCodeClaimResult("DENETIM", RecordCodeClaimOrigin.Manual, true), (await host.ClaimAsync(Token(), r1, "DENETIM", Reason)).Data);
        Assert.Equal((409, "RECORD_CODE_ALREADY_ASSIGNED"), Pair(await host.ClaimAsync(Token(), r1, "BASKA", Reason)));

        host.Hooks.Calls.Clear();
        Assert.Equal((409, "RECORD_CODE_TAKEN"), Pair(await host.ClaimAsync(Token(), r2, "DENETIM", Reason)));
        Assert.DoesNotContain("InsertAsync", host.Hooks.Calls);

        Assert.Equal(200, (await host.ChangeAsync(Token(), r1, "DENETIM", "DENETIM-YENI", ChangeReason)).StatusCode);
        host.Hooks.Calls.Clear();
        Assert.Equal((409, "RECORD_CODE_TAKEN"), Pair(await host.ClaimAsync(Token(), r2, "DENETIM", Reason)));
        Assert.DoesNotContain("InsertAsync", host.Hooks.Calls);

        var taken = (await host.Host.DeliveredAuditEventsAsync()).Where(e => IsRefusal(e) && (string?)e.Metadata["ReasonCode"] == "RECORD_CODE_TAKEN").ToList();
        Assert.Equal(2, taken.Count);
        Assert.All(taken, refusal =>
        {
            Assert.Equal(13, Convert.ToInt32(refusal.Metadata["EvaluationStep"]));
            Assert.Equal("DENETIM", refusal.Metadata["AttemptedCode"]);
            Assert.Equal(r2, refusal.EntityId);
        });
        Assert.Equal(2, await host.ClaimCountAsync()); // r1's retired DENETIM and its DENETIM-YENI; r2 holds nothing
    }

    [Fact]
    public async Task AC67_a_unique_index_violation_behind_a_skipped_pre_check_is_409_never_500_or_503()
    {
        using var host = await HostAsync();
        var r1 = Guid.NewGuid();
        var r2 = Guid.NewGuid();
        await host.ClaimAsync(Token(), r1, "DENETIM", Reason);

        host.Hooks.SkipCodeExists = 1;
        var codeIndex = await host.ClaimAsync(Token(), r2, "DENETIM", Reason);

        Assert.Equal((409, "RECORD_CODE_TAKEN"), Pair(codeIndex));
        var conflict = Assert.IsType<RecordCodeClaimConflictException>(host.Hooks.InsertExceptions.Single());
        Assert.Equal("ux_record_code_claims_tenant_type_code", conflict.IndexName);
        var duplicate = Assert.IsType<MongoWriteException>(conflict.InnerException);
        Assert.Equal(ServerErrorCategory.DuplicateKey, duplicate.WriteError.Category);

        host.Hooks.InsertExceptions.Clear();
        host.Hooks.SkipFindActive = 1;
        var recordIndex = await host.ClaimAsync(Token(), r1, "BASKA", Reason);

        Assert.Equal((409, "RECORD_CODE_ALREADY_ASSIGNED"), Pair(recordIndex));
        Assert.Equal("ux_record_code_claims_tenant_type_record_active",
            Assert.IsType<RecordCodeClaimConflictException>(host.Hooks.InsertExceptions.Single()).IndexName);

        var refusals = (await host.Host.DeliveredAuditEventsAsync()).Where(IsRefusal).ToList();
        Assert.Equal(2, refusals.Count);
        Assert.All(refusals, refusal => Assert.Equal(15, Convert.ToInt32(refusal.Metadata["EvaluationStep"])));
        Assert.Equal(1, await host.ClaimCountAsync());
    }

    [Fact]
    public async Task AC67_the_same_record_and_code_racing_twice_is_a_replay_whichever_index_reports()
    {
        using var host = await HostAsync();
        var r1 = Guid.NewGuid();
        await host.ClaimAsync(Token(), r1, "DENETIM", Reason);

        // (a) a real E11000: both pre-checks skipped once, the insert breaks both unique indexes; the server names one.
        host.Hooks.SkipFindActive = 1;
        host.Hooks.SkipCodeExists = 1;
        var real = await host.ClaimAsync(Token(), r1, "DENETIM", Reason);

        Assert.Equal(new RecordCodeClaimResult("DENETIM", RecordCodeClaimOrigin.Manual, true), real.Data);
        var reported = Assert.IsType<RecordCodeClaimConflictException>(host.Hooks.InsertExceptions.Single()).IndexName;
        _output.WriteLine($"AC-67 (a) measurement: the server reported the duplicate on index '{reported}'.");
        Assert.Contains(reported, new[] { "ux_record_code_claims_tenant_type_code", "ux_record_code_claims_tenant_type_record_active" });
        Assert.Equal(1, await host.ClaimCountAsync());
        var events = await host.Host.DeliveredAuditEventsAsync();
        Assert.Single(events, e => IsSuccess(e, "ClaimRecordCodeCommand"));
        Assert.DoesNotContain(events, IsRefusal);

        // (b) the deterministic arms: the store throws the conflict without writing, for each index in turn.
        foreach (var index in new[] { "ux_record_code_claims_tenant_type_code", "ux_record_code_claims_tenant_type_record_active" })
        {
            host.Hooks.SkipFindActive = 1;
            host.Hooks.SkipCodeExists = 1;
            host.Hooks.ConflictOnInsert = index;
            var replay = await host.ClaimAsync(Token(), r1, "DENETIM", Reason);
            Assert.Equal(new RecordCodeClaimResult("DENETIM", RecordCodeClaimOrigin.Manual, true), replay.Data);
        }

        host.Hooks.SkipCodeExists = 1;
        host.Hooks.ConflictOnInsert = "ux_record_code_claims_tenant_type_code";
        Assert.Equal((409, "RECORD_CODE_TAKEN"), Pair(await host.ClaimAsync(Token(), Guid.NewGuid(), "DENETIM", Reason)));
        Assert.Equal(1, await host.ClaimCountAsync());
    }

    // ── AC-68 ───────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC68_a_reasoned_change_retires_the_old_code_and_writes_one_row_with_the_five_elements()
    {
        using var host = await HostAsync();
        var r1 = Guid.NewGuid();
        await host.ClaimAsync(Token(), r1);
        await host.Host.ProcessOutboxAsync();
        await host.Host.Collection(AuditCollectionNames.AuditEvents).DeleteManyAsync(FilterDefinition<BsonDocument>.Empty);

        var changed = await host.ChangeAsync(Token(), r1, "GMG-TTY-000001", "denetim", "  " + ChangeReason + "  ");

        Assert.Equal(new RecordCodeChangeResult("GMG-TTY-000001", "DENETIM"), changed.Data);
        var rows = await host.ClaimsAsync();
        var retired = Assert.Single(rows, c => c.Code == "GMG-TTY-000001");
        Assert.Equal((RecordCodeClaimStatus.Retired, UserA, "DENETIM"), (retired.Status, retired.RetiredBy, retired.ReplacedByCode));
        Assert.NotNull(retired.RetiredAtUtc);
        var active = Assert.Single(rows, c => c.Code == "DENETIM");
        Assert.Equal((RecordCodeClaimStatus.Active, RecordCodeClaimOrigin.Manual, ChangeReason), (active.Status, active.Origin, active.Reason));

        var row = Assert.Single(await host.Host.DeliveredAuditEventsAsync());
        Assert.Equal(("ChangeRecordCodeCommand", AuditOperation.Update, "RecordCodeClaim", (Guid?)r1),
            (row.RequestType, row.Operation, row.EntityType, row.EntityId));
        Assert.Equal("GMG-TTY-000001", row.BeforeState!["Code"]);
        Assert.Equal("DENETIM", row.AfterState!["Code"]);
        Assert.Equal(ChangeReason, row.Metadata["Reason"]);
        Assert.Equal("TTY", row.Metadata["RecordType"]);
        Assert.Equal((AuditActorType.TenantUser, (Guid?)UserA, "Diten.Platform", AuditOutcome.Succeeded),
            (row.ActorType, row.ActorId, row.SourceService, row.Outcome));
        Assert.True(row.OccurredAtUtc > DateTimeOffset.UtcNow.AddMinutes(-5));

        Assert.Equal(200, (await host.ChangeAsync(Token(), r1, "DENETIM", "DENETIM-2", ChangeReason)).StatusCode);
        var history = await host.HistoryAsync(Token(), r1);
        Assert.Equal(200, history.StatusCode);
        Assert.Equal(new[] { "GMG-TTY-000001", "DENETIM", "DENETIM-2" }, history.Data!.Select(h => h.Code));
        Assert.Equal(new[] { RecordCodeClaimOrigin.System, RecordCodeClaimOrigin.Manual, RecordCodeClaimOrigin.Manual }, history.Data!.Select(h => h.Origin));
        Assert.Equal(new[] { RecordCodeClaimStatus.Retired, RecordCodeClaimStatus.Retired, RecordCodeClaimStatus.Active }, history.Data!.Select(h => h.Status));
        Assert.Equal(new string?[] { null, ChangeReason, ChangeReason }, history.Data!.Select(h => h.Reason));
        Assert.All(history.Data!, h => Assert.Equal(UserA, h.ClaimedBy));
        Assert.Equal(new[] { "DENETIM", "DENETIM-2", null }, history.Data!.Select(h => h.ReplacedByCode));
    }

    [Fact]
    public async Task AC68_a_stale_unchanged_taken_or_reserved_change_is_refused_and_changes_nothing()
    {
        using var host = await HostAsync();
        var r1 = Guid.NewGuid();
        await host.ClaimAsync(Token(), r1);
        await host.ChangeAsync(Token(), r1, "GMG-TTY-000001", "DENETIM", ChangeReason);
        await host.ChangeAsync(Token(), r1, "DENETIM", "DENETIM-2", ChangeReason);
        await host.Host.ProcessOutboxAsync();
        await host.Host.Collection(AuditCollectionNames.AuditEvents).DeleteManyAsync(FilterDefinition<BsonDocument>.Empty);
        var before = await host.SnapshotAsync();

        Assert.Equal((409, "RECORD_CODE_CONFLICT"), Pair(await host.ChangeAsync(Token(), r1, "DENETIM", "YENI", ChangeReason)));
        Assert.Equal((400, "RECORD_CODE_UNCHANGED"), Pair(await host.ChangeAsync(Token(), r1, "DENETIM-2", "denetim-2", ChangeReason)));
        host.Hooks.Calls.Clear();
        Assert.Equal((409, "RECORD_CODE_TAKEN"), Pair(await host.ChangeAsync(Token(), r1, "DENETIM-2", "DENETIM", ChangeReason)));
        Assert.DoesNotContain("RetireIfActiveAsync", host.Hooks.Calls);
        Assert.DoesNotContain("InsertAsync", host.Hooks.Calls);
        Assert.Equal((400, "RECORD_CODE_PATTERN_RESERVED"), Pair(await host.ChangeAsync(Token(), r1, "DENETIM-2", "GMG-TTY-000001", ChangeReason)));

        Assert.Equal(before, await host.SnapshotAsync());
        var refusals = await host.Host.DeliveredAuditEventsAsync();
        Assert.Equal(4, refusals.Count);
        Assert.All(refusals, refusal => Assert.Equal(AuditOutcome.Failed, refusal.Outcome));
        Assert.Equal(new[] { 8, 12, 13, 11 }, refusals.OrderBy(r => r.WrittenAtUtc).Select(r => Convert.ToInt32(r.Metadata["EvaluationStep"])));
    }

    [Fact]
    public async Task AC68_a_change_commits_all_or_nothing()
    {
        using var host = await HostAsync();
        var r1 = Guid.NewGuid();
        await host.ClaimAsync(Token(), r1, "DENETIM", Reason);
        var before = await host.SnapshotAsync();

        // (a) the new row's insert fails once inside the transaction: the retirement rolls back with it.
        host.Hooks.FailNextInsert = true;
        Assert.Equal((503, "RECORD_CODE_UNAVAILABLE"), Pair(await host.ChangeAsync(Token(), r1, "DENETIM", "YENI", ChangeReason)));
        Assert.Equal(before, await host.SnapshotAsync());

        // (b) the in-transaction door answers false: the same.
        host.Hooks.DoorAnswersFalse = true;
        Assert.Equal((503, "RECORD_CODE_UNAVAILABLE"), Pair(await host.ChangeAsync(Token(), r1, "DENETIM", "YENI", ChangeReason)));
        host.Hooks.DoorAnswersFalse = false;
        Assert.Equal(before, await host.SnapshotAsync());

        var events = await host.Host.DeliveredAuditEventsAsync();
        Assert.DoesNotContain(events, e => IsSuccess(e, "ChangeRecordCodeCommand"));
        Assert.Equal(2, events.Count(e => IsRefusal(e) && (string?)e.Metadata["ReasonCode"] == "RECORD_CODE_UNAVAILABLE"));
    }

    // ── AC-69 ───────────────────────────────────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData("ORG", "platform.organization-units.create")]
    [InlineData("POS", "platform.positions.create")]
    public async Task AC69_an_automatic_type_cannot_be_claimed_changed_or_locked(string recordType, string key)
    {
        using var host = await HostAsync();
        var token = Token(keys: key);
        var record = Guid.NewGuid();

        var answers = new[]
        {
            Pair(await host.AsAsync(token, port => port.ClaimAsync(new InProcessRecordCodeClaimRequest(recordType, record, "DENETIM", Reason), default))),
            Pair(await host.AsAsync(token, port => port.ClaimAsync(new InProcessRecordCodeClaimRequest(recordType, record, null, null), default))),
            Pair(await host.AsAsync(token, port => port.ChangeAsync(new InProcessRecordCodeChangeRequest(recordType, record, "A1", "B2", ChangeReason), default))),
            Pair(await host.AsAsync(token, port => port.LockAsync(recordType, record, default)))
        };

        Assert.All(answers, answer => Assert.Equal((409, "RECORD_CODE_IMMUTABLE"), answer));
        foreach (var collection in new[] { "record_code_claims", "record_code_counters", "record_code_allocations" })
        {
            Assert.Equal(0, await host.Host.CountAsync(collection));
        }

        var refusals = await host.Host.DeliveredAuditEventsAsync();
        Assert.Equal(4, refusals.Count);
        Assert.All(refusals, refusal =>
        {
            Assert.True(IsRefusal(refusal));
            Assert.Equal((AuditOutcome.Failed, 5, recordType), (refusal.Outcome, Convert.ToInt32(refusal.Metadata["EvaluationStep"]), (string?)refusal.Metadata["RecordType"]));
        });
    }

    // ── AC-70 ───────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC70_a_usage_lock_is_written_once_and_stops_every_change()
    {
        using var host = await HostAsync();
        var r1 = Guid.NewGuid();
        await host.ClaimAsync(Token(), r1, "DENETIM", Reason);
        await host.Host.ProcessOutboxAsync();
        await host.Host.Collection(AuditCollectionNames.AuditEvents).DeleteManyAsync(FilterDefinition<BsonDocument>.Empty);

        var first = await host.LockAsync(Token(), r1);

        Assert.Equal(200, first.StatusCode);
        Assert.True(first.Data!.LockedNow);
        var lockedRow = (await host.ActiveAsync(r1))!;
        Assert.Equal(UserA, lockedRow.LockedBy);
        Assert.NotNull(lockedRow.LockedAtUtc);
        var tableG = Assert.Single(await host.Host.DeliveredAuditEventsAsync());
        Assert.Equal(("LockRecordCodeCommand", "DENETIM"), (tableG.RequestType, (string?)tableG.Metadata["Code"]));
        Assert.True(tableG.BeforeState!.ContainsKey("LockedAtUtc"));
        Assert.Null(tableG.BeforeState["LockedAtUtc"]);

        var second = await host.LockAsync(Token(), r1);
        Assert.False(second.Data!.LockedNow);
        Assert.Equal(lockedRow.LockedAtUtc, (await host.ActiveAsync(r1))!.LockedAtUtc);
        Assert.Equal(lockedRow.LockedAtUtc, second.Data.LockedAtUtc);
        Assert.Single(await host.Host.DeliveredAuditEventsAsync());

        var before = await host.SnapshotAsync();
        Assert.Equal((409, "RECORD_CODE_LOCKED"), Pair(await host.ChangeAsync(Token(), r1, "DENETIM", "YENI", ChangeReason)));
        Assert.Equal(before, await host.SnapshotAsync());

        // The lock asks for no type key (the consumer's own command is the gate), but a record must hold a code.
        var r2 = Guid.NewGuid();
        await host.ClaimAsync(Token(), r2, "IKINCI", Reason);
        Assert.Equal(200, (await host.LockAsync(Token(keys: "platform.tasks.read"), r2)).StatusCode);
        Assert.Equal((404, "RECORD_CODE_NOT_ASSIGNED"), Pair(await host.LockAsync(Token(), Guid.NewGuid())));

        var refusals = (await host.Host.DeliveredAuditEventsAsync()).Where(IsRefusal).ToList();
        Assert.Equal(AuditOutcome.Failed, Assert.Single(refusals, r => (string?)r.Metadata["ReasonCode"] == "RECORD_CODE_LOCKED").Outcome);
        Assert.Equal(AuditOutcome.Denied, Assert.Single(refusals, r => (string?)r.Metadata["ReasonCode"] == "RECORD_CODE_NOT_ASSIGNED").Outcome);
    }

    [Fact]
    public async Task AC70_a_lock_written_after_the_change_s_pre_check_stops_the_change()
    {
        using var host = await HostAsync();
        var r1 = Guid.NewGuid();
        await host.ClaimAsync(Token(), r1, "DENETIM", Reason);

        // Right after the change handler's read, the lock lands on the same record (sequential, no barrier).
        host.Hooks.AfterFindActive = () => host.Host.Collection("record_code_claims").UpdateOneAsync(
            new BsonDocument("RecordId", new BsonBinaryData(r1, GuidRepresentation.Standard)),
            new BsonDocument("$set", new BsonDocument("LockedAtUtc", DateTime.UtcNow)));
        var answer = await host.ChangeAsync(Token(), r1, "DENETIM", "YENI", ChangeReason);

        Assert.Equal((409, "RECORD_CODE_LOCKED"), Pair(answer));
        var row = Assert.Single(await host.ClaimsAsync());
        Assert.Equal(("DENETIM", RecordCodeClaimStatus.Active), (row.Code, row.Status));
        Assert.Equal(15, Convert.ToInt32(Assert.Single(await host.Host.DeliveredAuditEventsAsync(), IsRefusal).Metadata["EvaluationStep"]));
    }

    /// <summary>
    /// The lock is written once (<c>$ifNull</c>): another lock that lands between this request's read and its write keeps its time
    /// and its person — this request answers <c>LockedNow = false</c> with the stored time and writes no Table G (S-108).
    /// </summary>
    [Fact]
    public async Task AC70_a_lock_that_lands_after_the_read_keeps_the_first_lock_s_time_and_person()
    {
        using var host = await HostAsync();
        var r1 = Guid.NewGuid();
        await host.ClaimAsync(Token(), r1, "DENETIM", Reason);
        var firstLock = new DateTime(2026, 11, 13, 8, 0, 0, DateTimeKind.Utc);

        host.Hooks.AfterFindActive = () => host.Host.Collection("record_code_claims").UpdateOneAsync(
            new BsonDocument("RecordId", new BsonBinaryData(r1, GuidRepresentation.Standard)),
            new BsonDocument("$set", new BsonDocument
            {
                { "LockedAtUtc", firstLock },
                { "LockedBy", new BsonBinaryData(UserB, GuidRepresentation.Standard) }
            }));
        var answer = await host.LockAsync(Token(), r1);

        Assert.Equal(200, answer.StatusCode);
        Assert.False(answer.Data!.LockedNow);
        Assert.Equal(firstLock, answer.Data.LockedAtUtc);
        var row = (await host.ActiveAsync(r1))!;
        Assert.Equal((firstLock, (Guid?)UserB), (row.LockedAtUtc, row.LockedBy));
        Assert.DoesNotContain(await host.Host.DeliveredAuditEventsAsync(), e => IsSuccess(e, "LockRecordCodeCommand"));
    }

    /// <summary>
    /// CT decision on review F-1 (2026-11-13): the lock filter carries the code read before the transaction. A change that lands
    /// between the lock's read and its write leaves a new code the caller never saw: 409 <c>RECORD_CODE_CONFLICT</c>, nothing locked.
    /// </summary>
    [Fact]
    public async Task AC70_a_code_changed_after_the_lock_s_read_is_a_conflict_and_nothing_is_locked()
    {
        using var host = await HostAsync();
        var r1 = Guid.NewGuid();
        await host.ClaimAsync(Token(), r1, "DENETIM", Reason);

        host.Hooks.AfterFindActive = async () =>
            Assert.Equal(200, (await host.ChangeAsync(Token(), r1, "DENETIM", "YENI-KOD", ChangeReason)).StatusCode);
        var answer = await host.LockAsync(Token(), r1);

        Assert.Equal((409, "RECORD_CODE_CONFLICT"), Pair(answer));
        var rows = await host.ClaimsAsync();
        Assert.All(rows, row => Assert.Null(row.LockedAtUtc));
        Assert.Equal("YENI-KOD", Assert.Single(rows, r => r.Status == RecordCodeClaimStatus.Active).Code);
        var events = await host.Host.DeliveredAuditEventsAsync();
        Assert.DoesNotContain(events, e => IsSuccess(e, "LockRecordCodeCommand"));
        var refusal = Assert.Single(events, IsRefusal);
        Assert.Equal(("LockRecordCodeCommand", 15, AuditOutcome.Failed), (refusal.RequestType, Convert.ToInt32(refusal.Metadata["EvaluationStep"]), refusal.Outcome));
    }

    [Fact]
    public void AC70_the_claim_store_can_only_add_retire_and_lock()
    {
        var expected = new[] { "CodeExistsAsync", "FindActiveAsync", "InsertAsync", "ListHistoryAsync", "LockIfUnlockedAsync", "RetireIfActiveAsync" };
        Assert.Equal(expected, typeof(IRecordCodeClaimRepository).GetMethods().Select(m => m.Name).Distinct().OrderBy(n => n, StringComparer.Ordinal));
        var forbidden = new[] { "Unlock", "Delete", "Remove", "Replace", "Update", "Set" };
        foreach (var type in new[] { typeof(IRecordCodeClaimRepository), typeof(RecordCodeClaimRepository) })
        {
            Assert.DoesNotContain(type.GetMembers(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly),
                member => forbidden.Any(prefix => member.Name.StartsWith(prefix, StringComparison.Ordinal)));
        }
    }

    // ── AC-71 ───────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC71_the_claim_collection_carries_its_named_tenant_first_indexes()
    {
        using var host = await HostAsync();
        Assert.Contains(PlatformSchemaManifest.All, c => c.Name == PlatformCollections.RecordCodeClaims && c.Profile == SchemaProfile.RecordCodes);
        Assert.True(typeof(Diten.Platform.Common.Persistence.TenantScopedEntity).IsAssignableFrom(typeof(RecordCodeClaim)));

        var indexes = (await (await host.Host.Collection("record_code_claims").Indexes.ListAsync()).ToListAsync())
            .Where(index => index["name"].AsString != "_id_")
            .ToDictionary(index => index["name"].AsString);

        Assert.Equal(3, indexes.Count);
        var code = indexes["ux_record_code_claims_tenant_type_code"];
        Assert.Equal(new BsonDocument { { "TenantId", 1 }, { "RecordType", 1 }, { "Code", 1 } }, code["key"].AsBsonDocument);
        Assert.True(code["unique"].ToBoolean());
        Assert.False(code.Contains("partialFilterExpression"));
        var active = indexes["ux_record_code_claims_tenant_type_record_active"];
        Assert.Equal(new BsonDocument { { "TenantId", 1 }, { "RecordType", 1 }, { "RecordId", 1 } }, active["key"].AsBsonDocument);
        Assert.True(active["unique"].ToBoolean());
        Assert.Equal(new BsonDocument("Status", (int)RecordCodeClaimStatus.Active), active["partialFilterExpression"].AsBsonDocument);
        var time = indexes["ix_record_code_claims_tenant_type_record_time"];
        Assert.Equal(new BsonDocument { { "TenantId", 1 }, { "RecordType", 1 }, { "RecordId", 1 }, { "ClaimedAtUtc", 1 } }, time["key"].AsBsonDocument);
        Assert.False(time.Contains("unique"));
    }

    // ── AC-72 ───────────────────────────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Set-up K-72 (r15, F-2): A and B active, both aligned to GMG. B first: five system claims (B's counter at 5), record
    /// <c>r</c> as <c>DENETIM</c>, record <c>rB</c> (only in B) as <c>SADECE-B</c>. Then A: the same <c>r</c> as <c>DENETIM</c>
    /// (uniqueness is per tenant); A has no counter. Each step names the predicate whose removal turns it red (S-109).
    /// </summary>
    [Fact]
    public async Task AC72_a_tenant_never_reads_or_writes_another_tenant_s_claims()
    {
        using var host = await HostAsync();
        var a = Token(TenantA, UserA);
        var b = Token(TenantB, UserB);
        var r = Guid.NewGuid();
        var rB = Guid.NewGuid();
        for (var i = 0; i < 5; i++)
        {
            Assert.Equal(200, (await host.ClaimAsync(b, Guid.NewGuid())).StatusCode);
        }

        Assert.Equal(200, (await host.ClaimAsync(b, r, "DENETIM", Reason)).StatusCode);
        Assert.Equal(200, (await host.ClaimAsync(b, rB, "SADECE-B", Reason)).StatusCode);
        Assert.Equal(200, (await host.ClaimAsync(a, r, "DENETIM", Reason)).StatusCode);
        Assert.Equal(1, await host.Host.CountAsync("record_code_counters"));
        var bRows = await host.SnapshotAsync(TenantB);

        // (1) the unsessioned FindActiveAsync — a lock of B's record is the one 404, the same body as a record that never existed.
        var lockOfB = await host.LockAsync(a, rB);
        var lockOfNothing = await host.LockAsync(a, Guid.NewGuid());
        Assert.Equal((404, "RECORD_CODE_NOT_ASSIGNED"), Pair(lockOfB));
        Assert.Equal((lockOfNothing.StatusCode, lockOfNothing.ReasonCode, string.Join("|", lockOfNothing.Errors)),
            (lockOfB.StatusCode, lockOfB.ReasonCode, string.Join("|", lockOfB.Errors)));
        Assert.Equal(bRows, await host.SnapshotAsync(TenantB));

        // (2) the sessioned FindActiveAsync (the re-read after an E11000).
        host.Hooks.ConflictOnInsert = "ux_record_code_claims_tenant_type_code";
        Assert.Equal((409, "RECORD_CODE_TAKEN"), Pair(await host.ClaimAsync(a, rB, "SADECE-B", Reason)));

        // (3) CodeExistsAsync — B's code is free in A.
        var r3 = Guid.NewGuid();
        Assert.Equal(new RecordCodeClaimResult("SADECE-B", RecordCodeClaimOrigin.Manual, false), (await host.ClaimAsync(a, r3, "SADECE-B", Reason)).Data);

        // (4) RetireIfActiveAsync — A's pre-read is handed a copy of B's row in A's tenant once.
        var bRow = (await host.ClaimsAsync(TenantB)).Single(c => c.RecordId == rB);
        host.Hooks.FakeActive = CopyInto(bRow, TenantA);
        Assert.Equal((409, "RECORD_CODE_CONFLICT"), Pair(await host.ChangeAsync(a, rB, "SADECE-B", "YENI-A", ChangeReason)));
        Assert.Equal(bRows, await host.SnapshotAsync(TenantB));

        // (5) LockIfUnlockedAsync — the same copy; a miss is never a success (S-116).
        host.Hooks.FakeActive = CopyInto(bRow, TenantA);
        Assert.Equal((409, "RECORD_CODE_CONFLICT"), Pair(await host.LockAsync(a, rB)));
        Assert.Equal(bRows, await host.SnapshotAsync(TenantB));

        // (6) ListHistoryAsync — A sees its own row of r only.
        var history = await host.HistoryAsync(a, r);
        Assert.Equal(UserA, Assert.Single(history.Data!).ClaimedBy);

        // (7) PeekLastNumberAsync — A has no counter.
        Assert.Equal("GMG-TTY-000001", (await host.PreviewAsync(a)).Data!.SuggestedCode);

        // Without a wrapper: B's record is not found by a change or a history either.
        Assert.Equal((404, "RECORD_CODE_NOT_ASSIGNED"), Pair(await host.ChangeAsync(a, rB, "SADECE-B", "YENI-A", ChangeReason)));
        Assert.Equal((404, "RECORD_CODE_NOT_ASSIGNED"), Pair(await host.HistoryAsync(a, rB)));
        Assert.Equal(bRows, await host.SnapshotAsync(TenantB));

        var refusals = (await host.Host.DeliveredAuditEventsAsync()).Where(IsRefusal).ToList();
        Assert.All(refusals, refusal => Assert.Equal(TenantA, refusal.TenantId));
        Assert.All(refusals.Where(x => (string?)x.Metadata["ReasonCode"] == "RECORD_CODE_NOT_ASSIGNED"), x => Assert.Equal(AuditOutcome.Denied, x.Outcome));
    }

    [Fact]
    public async Task AC72_every_store_method_refuses_an_empty_platform_or_foreign_tenant_and_touches_nothing()
    {
        using var host = await HostAsync();
        var rB = Guid.NewGuid();
        await host.ClaimAsync(Token(TenantB, UserB), rB, "SADECE-B", Reason);
        var bRows = await host.SnapshotAsync(TenantB);
        var dbContext = new PlatformDbContext(_mongo.Client, host.Host.Database);
        var executor = new PlatformTransactionExecutor(dbContext);

        foreach (var (context, tenant) in new[] { (Tenant(TenantA), Guid.Empty), (Platform(TenantB), TenantB), (Tenant(TenantA), TenantB) })
        {
            var claims = new RecordCodeClaimRepository(dbContext, context);
            var counters = new RecordCodeCounterRepository(dbContext, context);
            var calls = new Func<Task>[]
            {
                () => claims.FindActiveAsync(tenant, "TTY", rB),
                () => claims.CodeExistsAsync(tenant, "TTY", "SADECE-B"),
                () => claims.ListHistoryAsync(tenant, "TTY", rB),
                () => counters.PeekLastNumberAsync(tenant, "GMG", "TTY"),
                () => executor.ExecuteAsync((session, token) => claims.FindActiveAsync(session, tenant, "TTY", rB, token)),
                () => executor.ExecuteAsync((session, token) => claims.RetireIfActiveAsync(session, tenant, "TTY", rB, "SADECE-B", UserA, "YENI", DateTime.UtcNow, token)),
                () => executor.ExecuteAsync((session, token) => claims.LockIfUnlockedAsync(session, tenant, "TTY", rB, "SADECE-B", UserA, DateTime.UtcNow, token)),
                () => executor.ExecuteAsync(async (session, token) =>
                {
                    await claims.InsertAsync(session, tenant, CopyInto((await host.ClaimsAsync(TenantB)).Single(), tenant), token);
                    return true;
                })
            };
            foreach (var call in calls)
            {
                await Assert.ThrowsAsync<RecordCodeTenantPredicateViolationException>(call);
            }
        }

        Assert.Equal(bRows, await host.SnapshotAsync(TenantB));
    }

    [Fact]
    public async Task AC72_a_suspended_tenant_is_refused_on_every_request_like_the_dl1_allocation()
    {
        using var host = await HostAsync();
        var token = Token(Suspended);
        var record = Guid.NewGuid();

        var answers = new[]
        {
            Pair(await host.PreviewAsync(token)),
            Pair(await host.ClaimAsync(token, record, "DENETIM", Reason)),
            Pair(await host.ClaimAsync(token, record)),
            Pair(await host.ChangeAsync(token, record, "A1", "B2", ChangeReason)),
            Pair(await host.LockAsync(token, record)),
            Pair(await host.HistoryAsync(token, record))
        };

        Assert.All(answers, answer => Assert.Equal((403, "RECORD_CODE_TENANT_NOT_ACTIVE"), answer));
        Assert.Empty(host.Hooks.SentAllocations);
        var refusals = await host.Host.DeliveredAuditEventsAsync();
        Assert.Equal(4, refusals.Count);
        Assert.All(refusals, refusal => Assert.Equal((AuditOutcome.Denied, Suspended, 1),
            (refusal.Outcome, refusal.TenantId, Convert.ToInt32(refusal.Metadata["EvaluationStep"]))));

        var allocation = await RecordCodeHttpHost.ReadAsync(await host.Host.AllocateAsync(
            RecordCodeHttpHost.TenantUserToken(Suspended, UserA, "finance-treasury.payment-batches.create"),
            RecordCodeHttpHost.Body("PAY", null, Guid.NewGuid(), "parity")));
        Assert.Equal((403, "RECORD_CODE_TENANT_NOT_ACTIVE"), (allocation.Status, allocation.Reason));
    }

    // ── AC-73 ───────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC73_a_user_without_the_type_key_is_refused_and_written()
    {
        using var host = await HostAsync();
        var r1 = Guid.NewGuid();
        await host.ClaimAsync(Token(), r1, "DENETIM", Reason);
        await host.Host.ProcessOutboxAsync();
        await host.Host.Collection(AuditCollectionNames.AuditEvents).DeleteManyAsync(FilterDefinition<BsonDocument>.Empty);
        var without = Token(keys: "platform.tasks.read");

        Assert.Equal((403, "RECORD_CODE_PERMISSION_MISSING"), Pair(await host.PreviewAsync(without)));
        Assert.Equal((403, "RECORD_CODE_PERMISSION_MISSING"), Pair(await host.HistoryAsync(without, r1)));
        Assert.Empty(await host.Host.DeliveredAuditEventsAsync());

        Assert.Equal((403, "RECORD_CODE_PERMISSION_MISSING"), Pair(await host.ClaimAsync(without, Guid.NewGuid(), "YENI", Reason)));
        Assert.Equal((403, "RECORD_CODE_PERMISSION_MISSING"), Pair(await host.ChangeAsync(without, r1, "DENETIM", "YENI", ChangeReason)));
        var pln = await host.AsAsync(Token(), port => port.ClaimAsync(new InProcessRecordCodeClaimRequest("PLN", Guid.NewGuid(), "STARTER", Reason), default));
        Assert.Equal((403, "RECORD_CODE_FORBIDDEN"), Pair(pln));

        var refusals = await host.Host.DeliveredAuditEventsAsync();
        Assert.Equal(3, refusals.Count);
        Assert.All(refusals, refusal => Assert.Equal(AuditOutcome.Denied, refusal.Outcome));
        Assert.Equal(new[] { 3, 4, 4 }, refusals.Select(r => Convert.ToInt32(r.Metadata["EvaluationStep"])).OrderBy(s => s));
        Assert.Empty(host.Hooks.SentAllocations);
        Assert.Equal("DENETIM", (await host.ActiveAsync(r1))!.Code);
    }

    // ── AC-74 ───────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC74_tables_E_F_and_G_go_through_the_door_in_the_business_transaction()
    {
        using var host = await HostAsync();
        var r1 = Guid.NewGuid();

        await host.ClaimAsync(Token(), r1, "DENETIM", Reason);
        var claimId = (await host.ActiveAsync(r1))!.Id;
        await host.ChangeAsync(Token(), r1, "DENETIM", "DENETIM-2", ChangeReason);
        var newClaimId = (await host.ActiveAsync(r1))!.Id;
        await host.LockAsync(Token(), r1);

        var outbox = await host.Host.Collection("audit_outbox").Find(FilterDefinition<BsonDocument>.Empty).ToListAsync();
        Assert.Equal(
            new[] { $"record-code:changed:{newClaimId:N}", $"record-code:claimed:{claimId:N}", $"record-code:locked:{newClaimId:N}" },
            outbox.Select(o => o["IdempotencyKey"].AsString).OrderBy(k => k, StringComparer.Ordinal));

        var events = await host.Host.DeliveredAuditEventsAsync();
        Assert.Equal(3, events.Count);
        Assert.All(events, e =>
        {
            Assert.Equal((TenantA, (Guid?)TenantA, "Diten.Platform", "MOD-0040-FU02"), (e.TenantId, e.TargetTenantId, e.SourceService, e.SourceModule));
            Assert.Equal((AuditCategory.PlatformConfiguration, AuditActorType.TenantUser, (Guid?)UserA, AuditOutcome.Succeeded),
                (e.Category, e.ActorType, e.ActorId, e.Outcome));
            Assert.Equal(("RecordCodeClaim", (Guid?)r1, "TTY"), (e.EntityType, e.EntityId, (string?)e.Metadata["RecordType"]));
        });

        var claimed = Assert.Single(events, e => e.RequestType == "ClaimRecordCodeCommand");
        Assert.Equal((AuditOperation.Create, "platform.record-code.claimed"), (claimed.Operation, (string?)claimed.Metadata["EventName"]));
        Assert.Equal(("DENETIM", "Manual", "Active", "TTY", r1.ToString("D")),
            ((string?)claimed.AfterState!["Code"], (string?)claimed.AfterState["Origin"], (string?)claimed.AfterState["Status"],
                (string?)claimed.AfterState["RecordType"], (string?)claimed.AfterState["RecordId"]));
        Assert.Equal((claimId.ToString("D"), Reason), ((string?)claimed.Metadata["ClaimId"], (string?)claimed.Metadata["Reason"]));
        Assert.False(claimed.Metadata.ContainsKey("AllocationIdempotencyKey"));

        var changed = Assert.Single(events, e => e.RequestType == "ChangeRecordCodeCommand");
        Assert.Equal((AuditOperation.Update, "platform.record-code.changed", claimId.ToString("D"), newClaimId.ToString("D")),
            (changed.Operation, (string?)changed.Metadata["EventName"], (string?)changed.Metadata["RetiredClaimId"], (string?)changed.Metadata["NewClaimId"]));

        var locked = Assert.Single(events, e => e.RequestType == "LockRecordCodeCommand");
        Assert.Equal((AuditOperation.Update, "platform.record-code.locked", "DENETIM-2"),
            (locked.Operation, (string?)locked.Metadata["EventName"], (string?)locked.Metadata["Code"]));
        Assert.NotNull(locked.AfterState!["LockedAtUtc"]);
    }

    [Fact]
    public async Task AC74_a_door_that_answers_false_leaves_no_business_row()
    {
        using var host = await HostAsync();
        var r1 = Guid.NewGuid();
        await host.ClaimAsync(Token(), r1, "DENETIM", Reason);

        host.Hooks.DoorAnswersFalse = true;
        var claim = await host.ClaimAsync(Token(), Guid.NewGuid(), "IKINCI", Reason);
        var systemClaim = await host.ClaimAsync(Token(), Guid.NewGuid());
        var locked = await host.LockAsync(Token(), r1);
        host.Hooks.DoorAnswersFalse = false;

        Assert.Equal((503, "RECORD_CODE_UNAVAILABLE"), Pair(claim));
        Assert.Equal((503, "RECORD_CODE_UNAVAILABLE"), Pair(systemClaim));
        Assert.Equal((503, "RECORD_CODE_UNAVAILABLE"), Pair(locked));
        var row = Assert.Single(await host.ClaimsAsync());
        Assert.Null(row.LockedAtUtc);
    }

    [Fact]
    public async Task AC74_refusals_follow_table_H_and_a_refusal_row_that_cannot_be_written_never_changes_the_answer()
    {
        using var host = await HostAsync();
        var r1 = Guid.NewGuid();
        await host.ClaimAsync(Token(), r1, "DENETIM", Reason);
        await host.Host.ProcessOutboxAsync();
        await host.Host.Collection(AuditCollectionNames.AuditEvents).DeleteManyAsync(FilterDefinition<BsonDocument>.Empty);
        var missing = Guid.NewGuid();

        await host.LockAsync(Token(), missing);
        await host.ClaimAsync(Token(), Guid.NewGuid(), "denetim", Reason);
        await host.ChangeAsync(Token(), r1, "DENETIM", "YENI", "kisa");

        var refusals = await host.Host.DeliveredAuditEventsAsync();
        var notAssigned = Assert.Single(refusals, r => (string?)r.Metadata["ReasonCode"] == "RECORD_CODE_NOT_ASSIGNED");
        Assert.Equal((AuditOutcome.Denied, (Guid?)missing, "platform.record-code.lock-refused", AuditOperation.Update),
            (notAssigned.Outcome, notAssigned.EntityId, (string?)notAssigned.Metadata["EventName"], notAssigned.Operation));
        Assert.Equal((7, "TTY"), (Convert.ToInt32(notAssigned.Metadata["EvaluationStep"]), (string?)notAssigned.Metadata["RecordType"]));
        Assert.False(notAssigned.Metadata.ContainsKey("AttemptedCode"));
        var taken = Assert.Single(refusals, r => (string?)r.Metadata["ReasonCode"] == "RECORD_CODE_TAKEN");
        Assert.Equal((AuditOutcome.Failed, "DENETIM", "platform.record-code.claim-refused", AuditOperation.Create),
            (taken.Outcome, (string?)taken.Metadata["AttemptedCode"], (string?)taken.Metadata["EventName"], taken.Operation));
        var reason = Assert.Single(refusals, r => (string?)r.Metadata["ReasonCode"] == "RECORD_CODE_REASON_REQUIRED");
        Assert.Equal((AuditOutcome.Failed, "platform.record-code.change-refused"), (reason.Outcome, (string?)reason.Metadata["EventName"]));
        Assert.False(reason.Metadata.ContainsKey("AttemptedCode"));
        Assert.All(refusals, r => Assert.Equal("RecordCodeClaim", r.EntityType));

        host.Hooks.RefusalWriterAnswersFalse = true;
        Assert.Equal((404, "RECORD_CODE_NOT_ASSIGNED"), Pair(await host.LockAsync(Token(), Guid.NewGuid())));
        host.Hooks.RefusalWriterAnswersFalse = false;
        Assert.Contains(host.Logs, log => log.Level == LogLevel.Warning && log.Message.Contains("was not inserted", StringComparison.Ordinal));
    }

    [Fact]
    public void AC74_the_three_commands_are_written_by_their_handlers_not_by_the_behavior()
    {
        foreach (var command in new[] { typeof(ClaimRecordCodeCommand), typeof(ChangeRecordCodeCommand), typeof(LockRecordCodeCommand) })
        {
            Assert.False(typeof(IAuditableCommand).IsAssignableFrom(command), command.Name);
            Assert.False(typeof(ITransactionOwnedAuditCommand).IsAssignableFrom(command), command.Name);
            Assert.DoesNotContain(command, TransactionOwnedAuditCommands.Authorized);
        }
    }

    // ── harness ─────────────────────────────────────────────────────────────────────────────────────────────

    private static (int, string?) Pair<T>(Response<T> response) => (response.StatusCode, response.ReasonCode);

    private static bool IsRefusal(AuditEvent e) =>
        (string?)e.Metadata.GetValueOrDefault("EventName") is "platform.record-code.claim-refused" or "platform.record-code.change-refused"
            or "platform.record-code.lock-refused";

    private static bool IsSuccess(AuditEvent e, string requestType) =>
        e.RequestType == requestType && e.Outcome == AuditOutcome.Succeeded && !IsRefusal(e);

    private static RecordCodeClaim CopyInto(RecordCodeClaim row, Guid tenant) => new()
    {
        Id = Guid.NewGuid(), TenantId = tenant, RecordType = row.RecordType, RecordId = row.RecordId, Code = row.Code, Origin = row.Origin,
        Status = row.Status, Reason = row.Reason, ClaimedAtUtc = row.ClaimedAtUtc, ClaimedBy = row.ClaimedBy, CorrelationId = row.CorrelationId
    };

    private static TenantContext Tenant(Guid tenantId)
    {
        var context = new TenantContext();
        context.SetTenant(tenantId);
        return context;
    }

    private static TenantContext Platform(Guid targetTenantId)
    {
        var context = new TenantContext();
        context.SetPlatformContext(targetTenantId);
        return context;
    }

    /// <summary>The test's knobs, shared by every scope of one host; one-shot knobs reset themselves.</summary>
    internal sealed class AssignmentHooks
    {
        public List<AllocateRecordCodeCommand> SentAllocations { get; } = [];
        public List<string> Calls { get; } = [];
        public List<Exception> InsertExceptions { get; } = [];
        public bool FailNextInsert { get; set; }
        public string? ConflictOnInsert { get; set; }
        public int SkipCodeExists { get; set; }
        public int SkipFindActive { get; set; }
        public RecordCodeClaim? FakeActive { get; set; }
        public Func<Task>? AfterFindActive { get; set; }
        public bool DoorAnswersFalse { get; set; }
        public bool RefusalWriterAnswersFalse { get; set; }
    }

    /// <summary>One host per test: the record-code host's production wiring plus the engine's store and the principal plumbing.</summary>
    internal sealed class AssignmentHost : IDisposable
    {
        private static int _databases;

        private AssignmentHost(RecordCodeHttpHost host, AssignmentHooks hooks, CapturingLogs logs)
        {
            Host = host;
            Hooks = hooks;
            LogProvider = logs;
        }

        public RecordCodeHttpHost Host { get; }
        public AssignmentHooks Hooks { get; }
        private CapturingLogs LogProvider { get; }
        public List<(LogLevel Level, string Message)> Logs => LogProvider.Entries.ToList();

        public static async Task<AssignmentHost> StartAsync(
            DisposableMongoReplicaSet mongo, string orgPrefix, bool alignGroupPrefix, string? seedGroupPrefix = null)
        {
            var hooks = new AssignmentHooks();
            var logs = new CapturingLogs();
            var options = new RecordCodeHostOptions
            {
                OrgPrefix = orgPrefix,
                ConfigureServices = services =>
                {
                    services.AddSingleton<ILoggerProvider>(logs);
                    services.AddScoped<IActorPermissionContext, ClaimsActorPermissionContext>();
                    services.AddScoped<RecordCodeClaimRepository>();
                    services.AddScoped<IRecordCodeClaimRepository>(provider => new RecordingClaims(provider.GetRequiredService<RecordCodeClaimRepository>(), hooks));
                    services.AddScoped<IRecordCodeCounterReader, RecordCodeCounterRepository>();
                    services.AddScoped<CanonicalTransactionalAuditOutboxWriter>();
                    services.AddScoped<ITransactionalAuditOutboxWriter>(provider =>
                        new ArmedDoor(provider.GetRequiredService<CanonicalTransactionalAuditOutboxWriter>(), hooks));
                    services.AddScoped<ITransactionalAuditRefusalWriter>(provider =>
                        new ArmedRefusalWriter(provider.GetRequiredService<CanonicalTransactionalAuditOutboxWriter>(), hooks));
                    services.AddTransient<IPipelineBehavior<AllocateRecordCodeCommand, Response<RecordCodeAllocationResult>>>(_ => new AllocationRecorder(hooks));
                }
            };

            var host = await RecordCodeHttpHost.StartAsync(mongo, $"diten_record_code_assign_{Interlocked.Increment(ref _databases)}", options, TenantA, TenantB);
            await host.SeedTenantAsync(Suspended, TenantStatus.Suspended);
            if (alignGroupPrefix)
            {
                await host.SeedGroupPrefixAsync(TenantA, orgPrefix);
                await host.SeedGroupPrefixAsync(TenantB, orgPrefix);
                await host.SeedGroupPrefixAsync(Suspended, orgPrefix);
            }
            else if (seedGroupPrefix is not null)
            {
                await host.SeedGroupPrefixAsync(TenantA, seedGroupPrefix);
            }

            return new AssignmentHost(host, hooks, logs);
        }

        /// <summary>Runs <paramref name="act"/> as the token's user: a validated principal in the request's context, its tenant resolved.</summary>
        public async Task<T> AsAsync<T>(string token, Func<IInProcessRecordCodeAssignments, Task<T>> act)
        {
            var principal = new JwtSecurityTokenHandler { MapInboundClaims = false }
                .ValidateToken(token, RecordCodeHttpHost.ValidationParameters(), out _);
            using var scope = Host.Services.CreateScope();
            var accessor = scope.ServiceProvider.GetRequiredService<IHttpContextAccessor>();
            var previous = accessor.HttpContext;
            accessor.HttpContext = new DefaultHttpContext { User = principal, RequestServices = scope.ServiceProvider };
            try
            {
                ((TenantContext)scope.ServiceProvider.GetRequiredService<ITenantContext>())
                    .SetTenant(Guid.Parse(principal.FindFirst("tenant_id")!.Value));
                return await act(scope.ServiceProvider.GetRequiredService<IInProcessRecordCodeAssignments>());
            }
            finally
            {
                accessor.HttpContext = previous;
            }
        }

        public Task<Response<RecordCodePreviewResult>> PreviewAsync(string token) =>
            AsAsync(token, port => port.PreviewAsync("TTY", default));

        public Task<Response<RecordCodeClaimResult>> ClaimAsync(string token, Guid recordId, string? manualCode = null, string? reason = null) =>
            AsAsync(token, port => port.ClaimAsync(new InProcessRecordCodeClaimRequest("TTY", recordId, manualCode, reason), default));

        public Task<Response<RecordCodeChangeResult>> ChangeAsync(string token, Guid recordId, string expected, string newCode, string reason) =>
            AsAsync(token, port => port.ChangeAsync(new InProcessRecordCodeChangeRequest("TTY", recordId, expected, newCode, reason), default));

        public Task<Response<RecordCodeLockResult>> LockAsync(string token, Guid recordId) =>
            AsAsync(token, port => port.LockAsync("TTY", recordId, default));

        public Task<Response<IReadOnlyList<RecordCodeHistoryEntry>>> HistoryAsync(string token, Guid recordId) =>
            AsAsync(token, port => port.GetHistoryAsync("TTY", recordId, default));

        public async Task<List<RecordCodeClaim>> ClaimsAsync(Guid? tenant = null) =>
            await Host.Database.GetCollection<RecordCodeClaim>("record_code_claims")
                .Find(c => c.TenantId == (tenant ?? TenantA)).ToListAsync();

        public Task<long> ClaimCountAsync() => Host.CountAsync("record_code_claims");

        public async Task<RecordCodeClaim?> ActiveAsync(Guid recordId, Guid? tenant = null) =>
            (await ClaimsAsync(tenant)).SingleOrDefault(c => c.RecordId == recordId && c.Status == RecordCodeClaimStatus.Active);

        /// <summary>Every claim row of the tenant as raw BSON, in a stable order — "nothing changed" is equality of two snapshots.</summary>
        public async Task<string> SnapshotAsync(Guid? tenant = null) =>
            string.Join("\n", (await Host.Collection("record_code_claims")
                    .Find(new BsonDocument("TenantId", new BsonBinaryData(tenant ?? TenantA, GuidRepresentation.Standard))).ToListAsync())
                .Select(row => row.ToJson()).OrderBy(json => json, StringComparer.Ordinal));

        public void Dispose() => Host.Dispose();
    }

    /// <summary>The production claim store, wrapped: it records each call and, when armed, skips, substitutes or fails once.</summary>
    private sealed class RecordingClaims(IRecordCodeClaimRepository inner, AssignmentHooks hooks) : IRecordCodeClaimRepository
    {
        public async Task InsertAsync(IPlatformTransactionSession session, Guid tenantId, RecordCodeClaim claim, CancellationToken cancellationToken = default)
        {
            hooks.Calls.Add(nameof(InsertAsync));
            if (hooks.FailNextInsert)
            {
                hooks.FailNextInsert = false;
                throw new ClaimInsertLostException();
            }

            if (hooks.ConflictOnInsert is { } index)
            {
                hooks.ConflictOnInsert = null;
                throw new RecordCodeClaimConflictException(index, new InvalidOperationException("staged (test)"));
            }

            try
            {
                await inner.InsertAsync(session, tenantId, claim, cancellationToken);
            }
            catch (Exception exception)
            {
                hooks.InsertExceptions.Add(exception);
                throw;
            }
        }

        public Task<bool> RetireIfActiveAsync(IPlatformTransactionSession session, Guid tenantId, string recordType, Guid recordId,
            string expectedCode, Guid retiredBy, string replacedByCode, DateTime retiredAtUtc, CancellationToken cancellationToken = default)
        {
            hooks.Calls.Add(nameof(RetireIfActiveAsync));
            return inner.RetireIfActiveAsync(session, tenantId, recordType, recordId, expectedCode, retiredBy, replacedByCode, retiredAtUtc, cancellationToken);
        }

        public Task<RecordCodeClaimLockResult> LockIfUnlockedAsync(IPlatformTransactionSession session, Guid tenantId, string recordType,
            Guid recordId, string expectedCode, Guid lockedBy, DateTime lockedAtUtc, CancellationToken cancellationToken = default)
        {
            hooks.Calls.Add(nameof(LockIfUnlockedAsync));
            return inner.LockIfUnlockedAsync(session, tenantId, recordType, recordId, expectedCode, lockedBy, lockedAtUtc, cancellationToken);
        }

        public async Task<RecordCodeClaim?> FindActiveAsync(Guid tenantId, string recordType, Guid recordId, CancellationToken cancellationToken = default)
        {
            hooks.Calls.Add(nameof(FindActiveAsync));
            RecordCodeClaim? found;
            if (hooks.SkipFindActive > 0)
            {
                hooks.SkipFindActive--;
                found = null;
            }
            else if (hooks.FakeActive is { } fake)
            {
                hooks.FakeActive = null;
                found = fake;
            }
            else
            {
                found = await inner.FindActiveAsync(tenantId, recordType, recordId, cancellationToken);
            }

            if (hooks.AfterFindActive is { } after)
            {
                hooks.AfterFindActive = null;
                await after();
            }

            return found;
        }

        public Task<RecordCodeClaim?> FindActiveAsync(IPlatformTransactionSession session, Guid tenantId, string recordType, Guid recordId,
            CancellationToken cancellationToken = default)
        {
            hooks.Calls.Add(nameof(FindActiveAsync) + "(session)");
            return inner.FindActiveAsync(session, tenantId, recordType, recordId, cancellationToken);
        }

        public Task<bool> CodeExistsAsync(Guid tenantId, string recordType, string code, CancellationToken cancellationToken = default)
        {
            hooks.Calls.Add(nameof(CodeExistsAsync));
            if (hooks.SkipCodeExists > 0)
            {
                hooks.SkipCodeExists--;
                return Task.FromResult(false);
            }

            return inner.CodeExistsAsync(tenantId, recordType, code, cancellationToken);
        }

        public Task<IReadOnlyList<RecordCodeClaim>> ListHistoryAsync(Guid tenantId, string recordType, Guid recordId, CancellationToken cancellationToken = default)
        {
            hooks.Calls.Add(nameof(ListHistoryAsync));
            return inner.ListHistoryAsync(tenantId, recordType, recordId, cancellationToken);
        }
    }

    /// <summary>The canonical door; when armed it answers <c>false</c> — the invariant violation the handlers must abort on.</summary>
    private sealed class ArmedDoor(CanonicalTransactionalAuditOutboxWriter inner, AssignmentHooks hooks) : ITransactionalAuditOutboxWriter
    {
        public Task<bool> TryEnqueueAsync(IPlatformTransactionSession session, AuditOutboxWriteRequest request, CancellationToken ct = default) =>
            hooks.DoorAnswersFalse ? Task.FromResult(false) : inner.TryEnqueueAsync(session, request, ct);
    }

    /// <summary>The canonical refusal writer; when armed it answers <c>false</c>.</summary>
    private sealed class ArmedRefusalWriter(CanonicalTransactionalAuditOutboxWriter inner, AssignmentHooks hooks) : ITransactionalAuditRefusalWriter
    {
        public Task<bool> TryEnqueueRefusalAsync(IPlatformTransactionSession session, AuditOutboxWriteRequest request, AuditOutcome outcome,
            CancellationToken ct = default) =>
            hooks.RefusalWriterAnswersFalse ? Task.FromResult(false) : inner.TryEnqueueRefusalAsync(session, request, outcome, ct);
    }

    /// <summary>Records every DL-1 command the engine sends through <see cref="ISender"/>, then lets it run.</summary>
    private sealed class AllocationRecorder(AssignmentHooks hooks)
        : IPipelineBehavior<AllocateRecordCodeCommand, Response<RecordCodeAllocationResult>>
    {
        public Task<Response<RecordCodeAllocationResult>> Handle(
            AllocateRecordCodeCommand request,
            RequestHandlerDelegate<Response<RecordCodeAllocationResult>> next,
            CancellationToken cancellationToken)
        {
            hooks.SentAllocations.Add(request);
            return next();
        }
    }

    private sealed class CapturingLogs : ILoggerProvider
    {
        public System.Collections.Concurrent.ConcurrentQueue<(LogLevel Level, string Message)> Entries { get; } = new();

        public ILogger CreateLogger(string categoryName) => new Logger(Entries);

        public void Dispose()
        {
        }

        private sealed class Logger(System.Collections.Concurrent.ConcurrentQueue<(LogLevel Level, string Message)> entries) : ILogger
        {
            public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

            public bool IsEnabled(LogLevel logLevel) => true;

            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) =>
                entries.Enqueue((logLevel, formatter(state, exception)));
        }
    }
}

/// <summary>A lost claim insert inside the transaction — a <see cref="MongoException"/>, as the driver raises one (AC-66, AC-68 a).</summary>
internal sealed class ClaimInsertLostException() : MongoException("claim insert lost (test)");
