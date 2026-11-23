using System.Text.Json;
using Diten.Platform.API.Security;
using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Contracts.Audit;
using Diten.Platform.Application.Features.Audit;
using Diten.Platform.Application.Features.DocumentManagementMasterRegister.Services;
using Diten.Platform.Application.Tests.Persistence;
using Diten.Platform.Application.Tests.Tasks;
using Diten.Platform.Common.Authorization;
using Diten.Platform.Domain.Entities.Audit;
using Diten.Platform.Domain.Entities.RecordCodes;
using Diten.Platform.Domain.Entities.Tasks;
using Diten.Platform.Domain.Enums;
using Diten.Platform.Domain.Enums.RecordCodes;
using Diten.Platform.Domain.Repositories;
using Diten.Platform.Infrastructure.Persistence;
using Diten.Platform.Infrastructure.Persistence.Repositories;
using Diten.Platform.Infrastructure.Persistence.Schema;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.Platform.Application.Tests.RecordCodes;

/// <summary>
/// MOD-0040-FU02 DL-4 (AC-77 … AC-83, AC-85) — the task-type catalogue (MOD-0024) bound to the İKİSİ DE engine, measured
/// with PRODUCTION code over real HTTP: the shipped <c>TasksController</c>, <c>TenantResolutionMiddleware</c>, the production
/// MediatR pipeline, handlers, engine and stores, <see cref="PlatformTransactionExecutor"/>, the in-transaction door
/// (<see cref="CanonicalTransactionalAuditOutboxWriter"/>) and the outbox processor, on a real replica set. The only doubles
/// are the principal's token, the document-effectiveness port (no type here names a document) and thin wrappers AROUND the
/// production task-type store and door that record a session or fail once.
/// </summary>
public sealed class TaskTypeRecordCodeHttpTests : IClassFixture<ReplicaSetClassFixture>
{
    private static readonly Guid TenantA = Guid.Parse("40fc0004-0000-4000-8000-00000000a0e1");
    private static readonly Guid TenantB = Guid.Parse("40fc0004-0000-4000-8000-00000000b0e1");
    private static readonly Guid UserA = Guid.Parse("40fc0004-0000-4000-8000-0000000000e1");
    private static readonly Guid UserB = Guid.Parse("40fc0004-0000-4000-8000-0000000000e2");
    private const string Manage = "platform.tasks.task-types.manage";
    private const string Reason = "Ekip kısaltması kullanılıyor";
    private const string ChangeReason = "Ekip kısaltmasına geçildi";
    private const string Types = "/api/v1/tasks/task-types";

    private readonly DisposableMongoReplicaSet _mongo;

    public TaskTypeRecordCodeHttpTests(ReplicaSetClassFixture replicaSet) => _mongo = replicaSet.Mongo;

    private static string Token(Guid? tenant = null, Guid? user = null, params string[] keys) =>
        RecordCodeHttpHost.TenantUserToken(tenant ?? TenantA, user ?? UserA, keys.Length == 0 ? [Manage] : keys);

    // ── AC-77 ───────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC77_a_type_without_a_code_takes_the_system_code_in_the_types_own_transaction()
    {
        using var host = await TypeHost.StartAsync(_mongo);

        var first = await host.CreateAsync(Token(), code: null);
        var second = await host.CreateAsync(Token(), code: null, name: "İkinci");

        Assert.Equal((201, "GMG-TTY-000001"), (first.Status, first.Code));
        Assert.Equal((201, "GMG-TTY-000002"), (second.Status, second.Code));
        Assert.Equal("GMG-TTY-000001", (await host.TypeAsync(first.Id))!.Code);

        var claim = Assert.Single(await host.ClaimsAsync(), c => c.RecordId == first.Id);
        Assert.Equal((RecordCodeClaimStatus.Active, RecordCodeClaimOrigin.System, "GMG-TTY-000001"), (claim.Status, claim.Origin, claim.Code));
        Assert.Null(claim.Reason);

        var events = await host.Host.DeliveredAuditEventsAsync();
        var allocated = Assert.Single(events, e => Event(e) == "platform.record-code.allocated" && (string?)e.AfterState!["Code"] == "GMG-TTY-000001");
        Assert.Equal($"tty:{first.Id:N}", allocated.Metadata["IdempotencyKey"]);
        var claimed = Assert.Single(events, e => Event(e) == "platform.record-code.claimed" && e.EntityId == first.Id);
        Assert.Equal(("ClaimRecordCodeCommand", AuditOutcome.Succeeded, TenantA), (claimed.RequestType, claimed.Outcome, claimed.TenantId));
        Assert.Equal($"tty:{first.Id:N}", claimed.Metadata["AllocationIdempotencyKey"]);
    }

    [Fact]
    public async Task AC77_a_type_transaction_that_does_not_commit_leaves_no_type_no_claim_and_no_claim_record()
    {
        using var host = await TypeHost.StartAsync(_mongo);
        host.Hooks.FailTypeCommit = true;

        var answer = await host.CreateAsync(Token(), code: null);

        Assert.Equal((503, "RECORD_CODE_UNAVAILABLE"), (answer.Status, answer.Reason));
        Assert.Equal(0, await host.Host.CountAsync(PlatformCollections.TaskTypes));
        Assert.Empty(await host.ClaimsAsync());
        var events = await host.Host.DeliveredAuditEventsAsync();
        Assert.DoesNotContain(events, e => Event(e) == "platform.record-code.claimed");
        // The DL-1 allocation ran in its own transaction: the number stays a gap (RCS-001 §5.8).
        Assert.Equal(1, await host.Host.CountAsync("record_code_allocations"));
        Assert.Single(events, e => Event(e) == "platform.record-code.allocated");
    }

    // ── AC-78 ───────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC78_a_typed_code_with_a_reason_is_claimed_and_touches_no_counter()
    {
        using var host = await TypeHost.StartAsync(_mongo);

        var answer = await host.CreateAsync(Token(), "denetim", codeReason: "  " + Reason + "  ");

        Assert.Equal((201, "DENETIM"), (answer.Status, answer.Code));
        Assert.Equal("DENETIM", (await host.TypeAsync(answer.Id))!.Code);
        var claim = Assert.Single(await host.ClaimsAsync());
        Assert.Equal((RecordCodeClaimStatus.Active, RecordCodeClaimOrigin.Manual, Reason), (claim.Status, claim.Origin, claim.Reason));
        Assert.Equal(0, await host.Host.CountAsync("record_code_counters"));
        Assert.Equal(0, await host.Host.CountAsync("record_code_allocations"));
        Assert.Single(await host.Host.DeliveredAuditEventsAsync(), e => Event(e) == "platform.record-code.claimed");
    }

    [Theory]
    [InlineData("DENETIM", null, 400, "RECORD_CODE_REASON_REQUIRED", 10)]
    [InlineData("A_B", Reason, 400, "RECORD_CODE_MANUAL_FORMAT_INVALID", 11)]
    [InlineData("AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA", Reason, 400, "RECORD_CODE_MANUAL_FORMAT_INVALID", 11)] // 41 characters
    [InlineData("GMG-TTY-000050", Reason, 400, "RECORD_CODE_PATTERN_RESERVED", 11)]
    [InlineData(null, Reason, 400, "RECORD_CODE_REQUEST_INVALID", 6)]
    public async Task AC78_a_refused_code_writes_no_type_and_the_engines_refusal_row(
        string? code, string? codeReason, int status, string reasonCode, int step)
    {
        using var host = await TypeHost.StartAsync(_mongo);

        var answer = await host.CreateAsync(Token(), code, codeReason: codeReason);

        Assert.Equal((status, reasonCode), (answer.Status, answer.Reason));
        Assert.Equal(0, await host.Host.CountAsync(PlatformCollections.TaskTypes));
        Assert.Empty(await host.ClaimsAsync());
        var refusal = Assert.Single(await host.Host.DeliveredAuditEventsAsync());
        Assert.Equal(("platform.record-code.claim-refused", reasonCode, step),
            (Event(refusal), (string?)refusal.Metadata["ReasonCode"], Convert.ToInt32(refusal.Metadata["EvaluationStep"])));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task AC78_a_code_an_older_type_still_holds_outside_the_ledger_is_taken(bool retired)
    {
        using var host = await TypeHost.StartAsync(_mongo);
        await host.SeedLegacyTypeAsync("DENETIM", active: !retired);

        var answer = await host.CreateAsync(Token(), "denetim", codeReason: Reason);

        Assert.Equal((409, "RECORD_CODE_TAKEN"), (answer.Status, answer.Reason));
        Assert.Equal(1, await host.Host.CountAsync(PlatformCollections.TaskTypes));
        Assert.Empty(await host.ClaimsAsync());
        var refusal = Assert.Single(await host.Host.DeliveredAuditEventsAsync());
        Assert.Equal(13, Convert.ToInt32(refusal.Metadata["EvaluationStep"]));
    }

    [Fact]
    public async Task AC78_another_types_retired_code_is_taken()
    {
        using var host = await TypeHost.StartAsync(_mongo);
        var first = await host.CreateAsync(Token(), "denetim", codeReason: Reason);
        var version = (await host.TypeAsync(first.Id))!.Version;
        Assert.Equal(200, (await host.ChangeCodeAsync(Token(), first.Id, "DENETIM", "kalite", ChangeReason, version)).Status);

        var answer = await host.CreateAsync(Token(), "DENETIM", name: "Başka", codeReason: Reason);

        Assert.Equal((409, "RECORD_CODE_TAKEN"), (answer.Status, answer.Reason));
        Assert.Equal(1, await host.Host.CountAsync(PlatformCollections.TaskTypes));
    }

    // ── AC-79 ───────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC79_a_lost_type_insert_burns_no_typed_code()
    {
        using var host = await TypeHost.StartAsync(_mongo);
        host.Hooks.FailNextTypeInsert = true;

        var lost = await host.CreateAsync(Token(), "denetim", codeReason: Reason);

        Assert.Equal((503, "RECORD_CODE_UNAVAILABLE"), (lost.Status, lost.Reason));
        Assert.Equal(0, await host.Host.CountAsync(PlatformCollections.TaskTypes));
        Assert.Empty(await host.ClaimsAsync());
        Assert.DoesNotContain(await host.Host.DeliveredAuditEventsAsync(), e => Event(e) == "platform.record-code.claimed");

        var again = await host.CreateAsync(Token(), "denetim", codeReason: Reason);

        Assert.Equal((201, "DENETIM"), (again.Status, again.Code));
        Assert.Single(await host.ClaimsAsync());
    }

    [Fact]
    public async Task AC79_a_lost_type_insert_leaves_the_system_number_a_gap_and_the_retry_takes_the_next()
    {
        using var host = await TypeHost.StartAsync(_mongo);
        host.Hooks.FailNextTypeInsert = true;

        var lost = await host.CreateAsync(Token(), code: null);
        var again = await host.CreateAsync(Token(), code: null);

        Assert.Equal((503, "RECORD_CODE_UNAVAILABLE"), (lost.Status, lost.Reason));
        Assert.Equal((201, "GMG-TTY-000002"), (again.Status, again.Code));
        var ledger = await host.Host.Collection("record_code_allocations").Find(FilterDefinition<BsonDocument>.Empty).ToListAsync();
        Assert.Equal(new[] { "GMG-TTY-000001", "GMG-TTY-000002" }, ledger.Select(row => row["Code"].AsString).OrderBy(x => x, StringComparer.Ordinal));
        var claims = await host.ClaimsAsync();
        Assert.Equal("GMG-TTY-000002", Assert.Single(claims).Code);
        Assert.Equal(claims.Count, claims.Select(c => c.Code).Distinct().Count());
    }

    [Fact]
    public async Task AC79_the_in_transaction_door_answering_false_writes_nothing()
    {
        using var host = await TypeHost.StartAsync(_mongo);
        host.Hooks.DoorAnswersFalse = true;

        var refused = await host.CreateAsync(Token(), "denetim", codeReason: Reason);

        Assert.Equal((503, "RECORD_CODE_UNAVAILABLE"), (refused.Status, refused.Reason));
        Assert.Equal(0, await host.Host.CountAsync(PlatformCollections.TaskTypes));
        Assert.Empty(await host.ClaimsAsync());

        host.Hooks.DoorAnswersFalse = false;
        Assert.Equal(201, (await host.CreateAsync(Token(), "denetim", codeReason: Reason)).Status);
    }

    // ── AC-80 ───────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC80_the_ordinary_edit_still_refuses_another_code()
    {
        using var host = await TypeHost.StartAsync(_mongo);
        var created = await host.CreateAsync(Token(), code: null);

        var edit = await host.Host.SendAsync(HttpMethod.Put, $"{Types}/{created.Id}", Token(), TypeHost.UpdateBody("BASKA", "Denetim", expectedVersion: 1));

        Assert.Equal((400, "TASK_TYPE_CODE_IMMUTABLE"), Pair(await TypeHost.ReadAsync(edit)));
        Assert.Equal("GMG-TTY-000001", (await host.TypeAsync(created.Id))!.Code);
    }

    [Fact]
    public async Task AC80_a_reasoned_change_retires_the_old_code_and_writes_the_type_in_one_transaction()
    {
        using var host = await TypeHost.StartAsync(_mongo);
        var created = await host.CreateAsync(Token(), code: null);

        var changed = await host.ChangeCodeAsync(Token(), created.Id, "GMG-TTY-000001", "denetim", ChangeReason, expectedVersion: 1);

        Assert.Equal(200, changed.Status);
        var type = (await host.TypeAsync(created.Id))!;
        Assert.Equal(("DENETIM", 2), (type.Code, type.Version));
        var claims = (await host.ClaimsAsync()).OrderBy(c => c.ClaimedAtUtc).ToList();
        Assert.Equal(new[] { (RecordCodeClaimStatus.Retired, "GMG-TTY-000001"), (RecordCodeClaimStatus.Active, "DENETIM") },
            claims.Select(c => (c.Status, c.Code)));
        Assert.Equal((RecordCodeClaimOrigin.Manual, ChangeReason, "DENETIM"), (claims[1].Origin, claims[1].Reason, claims[0].ReplacedByCode));

        var changedEvent = Assert.Single(await host.Host.DeliveredAuditEventsAsync(), e => Event(e) == "platform.record-code.changed");
        Assert.Equal(("GMG-TTY-000001", "DENETIM", ChangeReason, UserA),
            ((string?)changedEvent.BeforeState!["Code"], (string?)changedEvent.AfterState!["Code"], (string?)changedEvent.Metadata["Reason"], changedEvent.ActorId));

        var history = await host.HistoryAsync(Token(), created.Id);
        Assert.Equal(200, history.Status);
        Assert.Equal(new[] { "GMG-TTY-000001", "DENETIM" }, history.Data!.Value.EnumerateArray().Select(row => row.GetProperty("code").GetString()));
    }

    [Fact]
    public async Task AC80_a_type_version_that_moved_on_aborts_the_retirement_too()
    {
        using var host = await TypeHost.StartAsync(_mongo);
        var created = await host.CreateAsync(Token(), code: null);
        // Another edit landed: the caller still holds version 1.
        var edit = await host.Host.SendAsync(HttpMethod.Put, $"{Types}/{created.Id}", Token(), TypeHost.UpdateBody(null, "Yeni ad", expectedVersion: 1));
        Assert.Equal(204, (int)edit.StatusCode);

        var stale = await host.ChangeCodeAsync(Token(), created.Id, "GMG-TTY-000001", "denetim", ChangeReason, expectedVersion: 1);

        Assert.Equal((409, "TASK_CONCURRENCY_CONFLICT"), Pair(stale));
        Assert.Equal("GMG-TTY-000001", (await host.TypeAsync(created.Id))!.Code);
        var claim = Assert.Single(await host.ClaimsAsync());
        Assert.Equal((RecordCodeClaimStatus.Active, "GMG-TTY-000001"), (claim.Status, claim.Code));
        Assert.DoesNotContain(await host.Host.DeliveredAuditEventsAsync(), e => Event(e) == "platform.record-code.changed");
    }

    [Fact]
    public async Task AC80_a_stale_expected_code_a_missing_reason_and_a_reserved_code_are_refused()
    {
        using var host = await TypeHost.StartAsync(_mongo);
        var created = await host.CreateAsync(Token(), code: null);

        var stale = await host.ChangeCodeAsync(Token(), created.Id, "GMG-TTY-000009", "denetim", ChangeReason, 1);
        var noReason = await host.ChangeCodeAsync(Token(), created.Id, "GMG-TTY-000001", "denetim", "", 1);
        var reserved = await host.ChangeCodeAsync(Token(), created.Id, "GMG-TTY-000001", "GMG-TTY-000077", ChangeReason, 1);

        Assert.Equal((409, "RECORD_CODE_CONFLICT"), Pair(stale));
        Assert.Equal((400, "RECORD_CODE_REASON_REQUIRED"), Pair(noReason));
        Assert.Equal((400, "RECORD_CODE_PATTERN_RESERVED"), Pair(reserved));
        Assert.Equal(("GMG-TTY-000001", 1), ((await host.TypeAsync(created.Id))!.Code, (await host.TypeAsync(created.Id))!.Version));
    }

    // ── AC-81 ───────────────────────────────────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AC81_a_type_a_task_was_opened_with_is_locked_and_its_code_stays(bool taskDeleted)
    {
        using var host = await TypeHost.StartAsync(_mongo);
        var used = await host.CreateAsync(Token(), code: null);
        await host.SeedTaskOfTypeAsync(used.Id, taskDeleted);

        var first = await host.ChangeCodeAsync(Token(), used.Id, "GMG-TTY-000001", "denetim", ChangeReason, 1);
        var second = await host.ChangeCodeAsync(Token(), used.Id, "GMG-TTY-000001", "denetim", ChangeReason, 1);

        Assert.Equal((409, "RECORD_CODE_LOCKED"), Pair(first));
        Assert.Equal((409, "RECORD_CODE_LOCKED"), Pair(second));
        Assert.Equal("GMG-TTY-000001", (await host.TypeAsync(used.Id))!.Code);
        var claim = Assert.Single(await host.ClaimsAsync());
        Assert.Equal((RecordCodeClaimStatus.Active, "GMG-TTY-000001"), (claim.Status, claim.Code));
        Assert.NotNull(claim.LockedAtUtc);
        // One Table G row: the second attempt finds the lock already written.
        Assert.Single(await host.Host.DeliveredAuditEventsAsync(), e => Event(e) == "platform.record-code.locked");
    }

    // ── AC-82 ───────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC82_a_code_given_before_the_engine_does_not_change_and_has_no_history()
    {
        using var host = await TypeHost.StartAsync(_mongo);
        var legacy = await host.SeedLegacyTypeAsync("CAPA");

        var change = await host.ChangeCodeAsync(Token(), legacy, "CAPA", "denetim", ChangeReason, 1);
        var history = await host.HistoryAsync(Token(), legacy);
        var edit = await host.Host.SendAsync(HttpMethod.Put, $"{Types}/{legacy}", Token(), TypeHost.UpdateBody("CAPA", "Capa yeni ad", expectedVersion: 1));

        Assert.Equal((409, "RECORD_CODE_IMMUTABLE"), Pair(change));
        Assert.Equal((404, "RECORD_CODE_NOT_ASSIGNED"), Pair(history));
        Assert.Equal(204, (int)edit.StatusCode);
        Assert.Equal("CAPA", (await host.TypeAsync(legacy))!.Code);
        Assert.Empty(await host.ClaimsAsync());
        var refusal = Assert.Single(await host.Host.DeliveredAuditEventsAsync());
        Assert.Equal(("platform.record-code.change-refused", AuditOutcome.Failed, "RECORD_CODE_IMMUTABLE", legacy),
            (Event(refusal), refusal.Outcome, (string?)refusal.Metadata["ReasonCode"], refusal.EntityId));
    }

    [Fact]
    public async Task AC82_a_system_code_an_older_type_holds_is_skipped_under_the_next_ledger_key()
    {
        using var host = await TypeHost.StartAsync(_mongo);
        await host.SeedLegacyTypeAsync("GMG-TTY-000001");

        var answer = await host.CreateAsync(Token(), code: null);

        Assert.Equal((201, "GMG-TTY-000002"), (answer.Status, answer.Code));
        var ledger = await host.Host.Collection("record_code_allocations").Find(FilterDefinition<BsonDocument>.Empty).ToListAsync();
        Assert.Equal(
            new[] { ($"tty:{answer.Id:N}", "GMG-TTY-000001"), ($"tty:{answer.Id:N}:2", "GMG-TTY-000002") },
            ledger.Select(row => (row["IdempotencyKey"].AsString, row["Code"].AsString)).OrderBy(x => x.Item2, StringComparer.Ordinal));
        Assert.Equal("GMG-TTY-000002", Assert.Single(await host.ClaimsAsync()).Code);
    }

    [Fact]
    public async Task AC82_after_three_numbers_older_types_hold_the_create_is_a_collision()
    {
        using var host = await TypeHost.StartAsync(_mongo);
        foreach (var code in new[] { "GMG-TTY-000001", "GMG-TTY-000002", "GMG-TTY-000003" })
        {
            await host.SeedLegacyTypeAsync(code);
        }

        var answer = await host.CreateAsync(Token(), code: null);

        Assert.Equal((409, "RECORD_CODE_COLLISION"), (answer.Status, answer.Reason));
        Assert.Equal(3, await host.Host.CountAsync(PlatformCollections.TaskTypes));
        Assert.Empty(await host.ClaimsAsync());
        Assert.Equal(3, await host.Host.CountAsync("record_code_allocations"));
    }

    // ── AC-83 ───────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC83_without_a_group_prefix_no_system_code_is_given_and_a_typed_code_still_works()
    {
        using var host = await TypeHost.StartAsync(_mongo, alignGroupPrefix: false);

        var codeless = await host.CreateAsync(Token(), code: null);
        var preview = await host.PreviewAsync(Token());

        Assert.Equal((409, "GROUP_PREFIX_MISSING"), (codeless.Status, codeless.Reason));
        Assert.Equal((409, "GROUP_PREFIX_MISSING"), Pair(preview));
        Assert.Equal(0, await host.Host.CountAsync(PlatformCollections.TaskTypes));

        Assert.Equal((400, "RECORD_CODE_REASON_REQUIRED"), Pair(await host.CreateAnswerAsync(Token(), "denetim", null)));
        Assert.Equal((400, "RECORD_CODE_MANUAL_FORMAT_INVALID"), Pair(await host.CreateAnswerAsync(Token(), "A_B", Reason)));
        Assert.Equal((400, "RECORD_CODE_PATTERN_RESERVED"), Pair(await host.CreateAnswerAsync(Token(), "GMG-TTY-000050", Reason)));

        var typed = await host.CreateAsync(Token(), "denetim", codeReason: Reason);

        Assert.Equal((201, "DENETIM"), (typed.Status, typed.Code));
        var claim = Assert.Single(await host.ClaimsAsync());
        Assert.Equal((RecordCodeClaimStatus.Active, RecordCodeClaimOrigin.Manual), (claim.Status, claim.Origin));
        Assert.Equal(0, await host.Host.CountAsync("record_code_counters"));
        Assert.Equal(0, await host.Host.CountAsync("record_code_allocations"));
        Assert.Single(await host.Host.DeliveredAuditEventsAsync(), e => Event(e) == "platform.record-code.claimed");
    }

    [Fact]
    public async Task AC83_a_setting_that_differs_from_the_effective_prefix_is_a_mismatch()
    {
        // The second host: its effective OrgPrefix is GMX while the tenant's setting says GMG.
        using var host = await TypeHost.StartAsync(_mongo, orgPrefix: "GMX", alignGroupPrefix: false, seedGroupPrefix: "GMG");

        var codeless = await host.CreateAsync(Token(), code: null);
        var preview = await host.PreviewAsync(Token());

        Assert.Equal((409, "GROUP_PREFIX_MISMATCH"), (codeless.Status, codeless.Reason));
        Assert.Equal((409, "GROUP_PREFIX_MISMATCH"), Pair(preview));
        Assert.Equal(0, await host.Host.CountAsync(PlatformCollections.TaskTypes));
    }

    [Fact]
    public async Task AC83_the_preview_suggests_the_next_code_and_writes_nothing()
    {
        using var host = await TypeHost.StartAsync(_mongo);

        var first = await host.PreviewAsync(Token());
        var second = await host.PreviewAsync(Token());

        foreach (var preview in new[] { first, second })
        {
            Assert.Equal(200, preview.Status);
            Assert.Equal(("GMG-TTY-000001", false),
                (preview.Data!.Value.GetProperty("suggestedCode").GetString(), preview.Data.Value.GetProperty("isReserved").GetBoolean()));
        }

        foreach (var collection in new[] { "record_code_counters", "record_code_allocations", "record_code_claims", AuditCollectionNames.AuditOutbox })
        {
            Assert.Equal(0, await host.Host.CountAsync(collection));
        }
    }

    // ── AC-85 ───────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC85_without_the_task_type_key_the_three_code_actions_are_denied_before_the_engine()
    {
        using var host = await TypeHost.StartAsync(_mongo);
        var created = await host.CreateAsync(Token(), code: null);
        var before = await host.Host.CountAsync(AuditCollectionNames.AuditOutbox);
        var without = Token(keys: "platform.tasks.read");

        var preview = await host.PreviewAsync(without);
        var history = await host.HistoryAsync(without, created.Id);
        var change = await host.ChangeCodeAsync(without, created.Id, "GMG-TTY-000001", "denetim", ChangeReason, 1);

        Assert.All(new[] { preview, history, change }, answer => Assert.Equal((403, "PERM_DENIED"), Pair(answer)));
        // The engine was never asked: no refusal row, the claim untouched.
        Assert.Equal(before, await host.Host.CountAsync(AuditCollectionNames.AuditOutbox));
        Assert.Equal("GMG-TTY-000001", Assert.Single(await host.ClaimsAsync()).Code);
    }

    [Fact]
    public async Task AC85_another_tenants_type_is_the_one_not_found_body_and_stays_as_it_is()
    {
        using var host = await TypeHost.StartAsync(_mongo);
        var ofB = await host.CreateAsync(Token(TenantB, UserB), code: null);
        var snapshot = await host.ClaimSnapshotAsync(TenantB);

        var change = await host.ChangeCodeAsync(Token(), ofB.Id, "GMG-TTY-000001", "denetim", ChangeReason, 1);
        var history = await host.HistoryAsync(Token(), ofB.Id);
        var absent = await host.ChangeCodeAsync(Token(), Guid.NewGuid(), "GMG-TTY-000001", "denetim", ChangeReason, 1);

        Assert.All(new[] { change, history, absent }, answer => Assert.Equal((404, "TASK_NOT_FOUND"), Pair(answer)));
        Assert.Equal(change.Raw.Replace(change.CorrelationId, string.Empty), absent.Raw.Replace(absent.CorrelationId, string.Empty));
        Assert.Equal("GMG-TTY-000001", (await host.TypeAsync(ofB.Id, TenantB))!.Code);
        Assert.Equal(snapshot, await host.ClaimSnapshotAsync(TenantB));
        Assert.Empty(await host.ClaimsAsync(TenantA));
    }

    // ── harness ─────────────────────────────────────────────────────────────────────────────────────────────

    private static string? Event(AuditEvent e) => e.Metadata.TryGetValue("EventName", out var name) ? name as string : null;

    private static (int, string?) Pair(TypeAnswer answer) => (answer.Status, answer.Reason);

    /// <summary>The test's knobs, shared by every request scope of one host; one-shot knobs reset themselves.</summary>
    internal sealed class TypeHooks : IPlatformTransactionFaultProbe
    {
        public bool FailNextTypeInsert { get; set; }
        public bool FailTypeCommit { get; set; }
        public bool DoorAnswersFalse { get; set; }

        /// <summary>The transaction the task type was last written in — the one <see cref="FailTypeCommit"/> refuses to commit.</summary>
        public Guid? TypeTransaction { get; set; }

        public Task BeforeCommitAsync(IPlatformTransactionSession session, int commitAttempt, CancellationToken ct) =>
            FailTypeCommit && session.TransactionId == TypeTransaction
                ? throw RecordCodeFaults.UnknownCommit()
                : Task.CompletedTask;

        public Task AfterCommitAsync(IPlatformTransactionSession session, int commitAttempt, CancellationToken ct) => Task.CompletedTask;
    }

    internal sealed record TypeAnswer(int Status, string? Reason, JsonElement? Data, string Raw, string CorrelationId);

    internal sealed record CreatedType(int Status, string? Reason, Guid Id, string? Code);

    /// <summary>One host per test: the record-code host plus the task-type endpoints' production wiring.</summary>
    internal sealed class TypeHost : IDisposable
    {
        private static int _databases;

        private TypeHost(RecordCodeHttpHost host, TypeHooks hooks)
        {
            Host = host;
            Hooks = hooks;
        }

        public RecordCodeHttpHost Host { get; }
        public TypeHooks Hooks { get; }

        public static async Task<TypeHost> StartAsync(
            DisposableMongoReplicaSet mongo, string orgPrefix = "GMG", bool alignGroupPrefix = true, string? seedGroupPrefix = null,
            Action<IServiceCollection>? configure = null)
        {
            var hooks = new TypeHooks();
            var options = new RecordCodeHostOptions
            {
                OrgPrefix = orgPrefix,
                FaultProbe = hooks,
                ConfigureServices = services =>
                {
                    services.AddScoped<IActorPermissionContext, ClaimsActorPermissionContext>();
                    services.AddScoped<IRecordCodeClaimRepository, RecordCodeClaimRepository>();
                    services.AddScoped<IRecordCodeCounterReader, RecordCodeCounterRepository>();
                    services.AddScoped<IRecordCodePlatformClaimRepository, RecordCodePlatformClaimRepository>();
                    services.AddScoped<IRecordCodePlatformCounterRepository, RecordCodePlatformCounterRepository>();
                    services.AddScoped<CanonicalTransactionalAuditOutboxWriter>();
                    services.AddScoped<ITransactionalAuditOutboxWriter>(provider =>
                        new ArmedDoor(provider.GetRequiredService<CanonicalTransactionalAuditOutboxWriter>(), hooks));
                    services.AddScoped<ITransactionalAuditRefusalWriter>(provider => provider.GetRequiredService<CanonicalTransactionalAuditOutboxWriter>());

                    services.AddScoped<TaskTypeRepository>();
                    services.AddScoped<ITaskTypeRepository>(provider => provider.GetRequiredService<TaskTypeRepository>());
                    services.AddScoped<ITaskTypeUsageReader>(provider => provider.GetRequiredService<TaskTypeRepository>());
                    services.AddScoped<ITaskTypeTransactionalWriter>(provider => new StagedTypeWriter(provider.GetRequiredService<TaskTypeRepository>(), hooks));
                    services.AddScoped<IControlledDocumentEffectivenessPort>(_ => new FakeControlledDocumentEffectivenessPort());
                    configure?.Invoke(services);
                }
            };

            var host = await RecordCodeHttpHost.StartAsync(mongo, $"diten_record_code_tty_{Interlocked.Increment(ref _databases)}", options, TenantA, TenantB);
            await PlatformSchemaManifest.ApplyAsync(host.Database, new[] { SchemaProfile.WorkflowWorkCenter });
            if (alignGroupPrefix)
            {
                await host.SeedGroupPrefixAsync(TenantA, orgPrefix);
                await host.SeedGroupPrefixAsync(TenantB, orgPrefix);
            }
            else if (seedGroupPrefix is not null)
            {
                await host.SeedGroupPrefixAsync(TenantA, seedGroupPrefix);
            }

            return new TypeHost(host, hooks);
        }

        public static string CreateBody(string? code, string name, string? codeReason) =>
            JsonSerializer.Serialize(new Dictionary<string, object?>
            {
                ["code"] = code, ["name"] = name, ["recordClass"] = "NOT_A_RECORD", ["isQualityEvent"] = false, ["codeReason"] = codeReason
            });

        public static string UpdateBody(string? code, string name, int expectedVersion) =>
            JsonSerializer.Serialize(new Dictionary<string, object?>
            {
                ["code"] = code, ["name"] = name, ["recordClass"] = "NOT_A_RECORD", ["isQualityEvent"] = false, ["expectedVersion"] = expectedVersion
            });

        public static async Task<TypeAnswer> ReadAsync(HttpResponseMessage response)
        {
            var text = await response.Content.ReadAsStringAsync();
            using var document = JsonDocument.Parse(string.IsNullOrEmpty(text) ? "{}" : text);
            var root = document.RootElement;
            var reason = root.TryGetProperty("reason_code", out var r) && r.ValueKind == JsonValueKind.String ? r.GetString() : null;
            var correlation = root.TryGetProperty("correlation_id", out var c) && c.ValueKind == JsonValueKind.String ? c.GetString()! : "\u0000";
            JsonElement? data = root.TryGetProperty("data", out var d) && d.ValueKind is JsonValueKind.Object or JsonValueKind.Array ? d.Clone() : null;
            return new TypeAnswer((int)response.StatusCode, reason, data, text, correlation);
        }

        public async Task<TypeAnswer> CreateAnswerAsync(string token, string? code, string? codeReason, string name = "Denetim") =>
            await ReadAsync(await Host.SendAsync(HttpMethod.Post, Types, token, CreateBody(code, name, codeReason)));

        public async Task<CreatedType> CreateAsync(string token, string? code, string name = "Denetim", string? codeReason = null)
        {
            var answer = await CreateAnswerAsync(token, code, codeReason, name);
            return answer.Data is { } data && data.TryGetProperty("id", out var id)
                ? new CreatedType(answer.Status, answer.Reason, id.GetGuid(), data.GetProperty("code").GetString())
                : new CreatedType(answer.Status, answer.Reason, Guid.Empty, null);
        }

        public async Task<TypeAnswer> ChangeCodeAsync(string token, Guid id, string expectedCurrentCode, string newCode, string reason, int expectedVersion) =>
            await ReadAsync(await Host.SendAsync(HttpMethod.Put, $"{Types}/{id}/code", token,
                JsonSerializer.Serialize(new { expectedCurrentCode, newCode, reason, expectedVersion })));

        public async Task<TypeAnswer> PreviewAsync(string token) =>
            await ReadAsync(await Host.SendAsync(HttpMethod.Get, $"{Types}/code-preview", token));

        public async Task<TypeAnswer> HistoryAsync(string token, Guid id) =>
            await ReadAsync(await Host.SendAsync(HttpMethod.Get, $"{Types}/{id}/code-history", token));

        public async Task<TaskType?> TypeAsync(Guid id, Guid? tenant = null) =>
            await Host.Database.GetCollection<TaskType>(PlatformCollections.TaskTypes)
                .Find(t => t.Id == id && t.TenantId == (tenant ?? TenantA)).FirstOrDefaultAsync();

        public async Task<List<RecordCodeClaim>> ClaimsAsync(Guid? tenant = null) =>
            await Host.Database.GetCollection<RecordCodeClaim>("record_code_claims").Find(c => c.TenantId == (tenant ?? TenantA)).ToListAsync();

        public async Task<string> ClaimSnapshotAsync(Guid tenant) =>
            string.Join("\n", (await Host.Collection("record_code_claims")
                    .Find(new BsonDocument("TenantId", new BsonBinaryData(tenant, GuidRepresentation.Standard))).ToListAsync())
                .Select(row => row.ToJson()).OrderBy(json => json, StringComparer.Ordinal));

        /// <summary>A type as the catalogue kept it before the engine: its code in the type alone, no ownership row.</summary>
        public async Task<Guid> SeedLegacyTypeAsync(string code, bool active = true)
        {
            var type = new TaskType { TenantId = TenantA, Code = code, Name = code, IsActive = active };
            await Host.Database.GetCollection<TaskType>(PlatformCollections.TaskTypes).InsertOneAsync(type);
            return type.Id;
        }

        /// <summary>
        /// A task opened with the type, as the usage reader sees it (tenant + type id; a deleted task counts). Written as a
        /// document: opening one through <c>POST /api/v1/tasks</c> needs the whole task module wired, which is not this
        /// test's subject — <c>CreateTaskItemHandler</c> is untouched by DL-4.
        /// </summary>
        public Task SeedTaskOfTypeAsync(Guid typeId, bool deleted) =>
            Host.Collection(PlatformCollections.TaskItems).InsertOneAsync(new BsonDocument
            {
                { "_id", new BsonBinaryData(Guid.NewGuid(), GuidRepresentation.Standard) },
                { "TenantId", new BsonBinaryData(TenantA, GuidRepresentation.Standard) },
                { "TaskTypeId", new BsonBinaryData(typeId, GuidRepresentation.Standard) },
                { "Title", "Tür kullanımı" },
                { "IsDeleted", deleted }
            });

        public void Dispose() => Host.Dispose();
    }

    /// <summary>The production task-type store's transactional writes, wrapped: the session is noted and one insert can be lost.</summary>
    private sealed class StagedTypeWriter(ITaskTypeTransactionalWriter inner, TypeHooks hooks) : ITaskTypeTransactionalWriter
    {
        public Task CreateAsync(IPlatformTransactionSession session, TaskType type, CancellationToken ct = default)
        {
            hooks.TypeTransaction = session.TransactionId;
            if (hooks.FailNextTypeInsert)
            {
                hooks.FailNextTypeInsert = false;
                throw new TypeInsertLostException();
            }

            return inner.CreateAsync(session, type, ct);
        }

        public Task<bool> UpdateCodeAsync(IPlatformTransactionSession session, Guid id, string code, int expectedVersion, CancellationToken ct = default)
        {
            hooks.TypeTransaction = session.TransactionId;
            return inner.UpdateCodeAsync(session, id, code, expectedVersion, ct);
        }
    }

    /// <summary>The production in-transaction door, armed to answer <c>false</c> (an invariant violation: nothing may commit).</summary>
    private sealed class ArmedDoor(CanonicalTransactionalAuditOutboxWriter inner, TypeHooks hooks) : ITransactionalAuditOutboxWriter
    {
        public Task<bool> TryEnqueueAsync(IPlatformTransactionSession session, AuditOutboxWriteRequest request, CancellationToken cancellationToken = default) =>
            hooks.DoorAnswersFalse && request.RequestType == "ClaimRecordCodeCommand"
                ? Task.FromResult(false)
                : inner.TryEnqueueAsync(session, request, cancellationToken);
    }

    private sealed class TypeInsertLostException() : MongoException("task type insert lost (test)");
}
