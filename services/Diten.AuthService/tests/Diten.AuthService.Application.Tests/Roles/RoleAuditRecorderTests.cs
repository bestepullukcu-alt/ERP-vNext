using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Application.Common.Services;
using Microsoft.Extensions.Logging;
using Diten.AuthService.Application.Features.Roles;
using Diten.AuthService.Application.Tests.Testing;

namespace Diten.AuthService.Application.Tests.Roles;

/// <summary>
/// WP-ROLES-CLOSE-01 (B) — the production <c>RoleAuditRecorder</c> on its own: the local row keeps its shape, the
/// forwarded event carries the role as its entity, and neither a failing forwarder nor a name outside the vocabulary
/// can break the role mutation that already happened.
/// </summary>
public sealed class RoleAuditRecorderTests
{
    private static readonly Guid Tenant = Guid.NewGuid();
    private static readonly Guid RoleId = Guid.NewGuid();

    public static IEnumerable<object[]> Events() =>
    [
        [RoleAuditEvents.Created, 1],
        [RoleAuditEvents.Updated, 2],
        [RoleAuditEvents.Deleted, 3],
        [RoleAuditEvents.PermissionGranted, 8],
        [RoleAuditEvents.PermissionRevoked, 9]
    ];

    [Theory]
    [MemberData(nameof(Events))]
    public async Task Each_role_event_is_written_locally_and_forwarded_with_the_role_as_its_entity(string eventName, int operation)
    {
        var local = new RecordingLocal();
        var forwarder = new RecordingPlatformAuditForwarder();
        var recorder = RoleAuditForTests.Over(local, forwarder);

        await recorder.RecordAsync(eventName, Tenant, RoleId, new Dictionary<string, object?> { ["roleName"] = "Auditors" });

        var row = Assert.Single(local.Rows);
        Assert.Equal(eventName, row.EventName);
        Assert.Equal(Tenant, row.TenantId);
        var metadata = Assert.IsAssignableFrom<IReadOnlyDictionary<string, object?>>(row.Metadata);
        Assert.Equal(RoleId, metadata["roleId"]);            // the local row still names the role first
        Assert.Equal("Auditors", metadata["roleName"]);

        var sent = Assert.Single(forwarder.Events);
        Assert.Equal(eventName, sent.RequestType);
        Assert.Equal(Tenant, sent.TenantId);
        Assert.Equal("Role", sent.EntityType);
        Assert.Equal(RoleId, sent.EntityId);
        Assert.Equal(operation, sent.Operation);
        Assert.Equal(1, sent.Outcome);
        Assert.Equal("Auditors", sent.Metadata["roleName"]);
    }

    [Fact]
    public async Task A_forwarder_that_throws_does_not_break_the_caller_the_local_row_stands_and_the_failure_is_logged()
    {
        var local = new RecordingLocal();
        var logs = new CapturingLoggerProvider();
        var recorder = RoleAuditForTests.Over(local, new ThrowingForwarder(), logs.CreateLogger<RoleAuditRecorder>());

        await recorder.RecordAsync(RoleAuditEvents.Deleted, Tenant, RoleId, new Dictionary<string, object?>());

        Assert.Single(local.Rows);
        // Not swallowed in silence: the log names the event that did not reach Platform.
        var entry = Assert.Single(logs.Entries, e => e.Level >= LogLevel.Warning);
        Assert.Contains(RoleAuditEvents.Deleted, entry.Message);
    }

    [Fact]
    public async Task A_name_outside_the_vocabulary_is_logged_as_an_error()
    {
        var logs = new CapturingLoggerProvider();

        await RoleAuditForTests.Over(new RecordingLocal(), new RecordingPlatformAuditForwarder(), logs.CreateLogger<RoleAuditRecorder>())
            .RecordAsync("role_something_new", Tenant, RoleId, new Dictionary<string, object?>());

        var entry = Assert.Single(logs.Entries, e => e.Level == LogLevel.Error);
        Assert.Contains("role_something_new", entry.Message);
    }

    // CT 4b — Platform's audit log keeps a change in BeforeState / AfterState; left inside Metadata they are two more keys.
    [Fact]
    public async Task An_updates_before_and_after_travel_as_BeforeState_and_AfterState_and_the_local_row_keeps_its_shape()
    {
        var local = new RecordingLocal();
        var forwarder = new RecordingPlatformAuditForwarder();
        var before = new Dictionary<string, object?> { ["displayName"] = "Old", ["description"] = null };
        var after = new Dictionary<string, object?> { ["displayName"] = "New", ["description"] = "now" };

        await RoleAuditForTests.Over(local, forwarder).RecordAsync(RoleAuditEvents.Updated, Tenant, RoleId,
            new Dictionary<string, object?> { ["roleName"] = "Auditors", ["before"] = before, ["after"] = after });

        var sent = Assert.Single(forwarder.Events);
        Assert.Equal("Old", sent.BeforeState!["displayName"]);
        Assert.Equal("New", sent.AfterState!["displayName"]);
        Assert.Equal(["roleName"], sent.Metadata.Keys); // not repeated inside Metadata
        var localMetadata = Assert.IsAssignableFrom<IReadOnlyDictionary<string, object?>>(Assert.Single(local.Rows).Metadata);
        Assert.Same(before, localMetadata["before"]); // authAuditLogs is written exactly as before
        Assert.Same(after, localMetadata["after"]);
    }

    [Fact]
    public async Task An_event_without_before_and_after_sends_neither()
    {
        var forwarder = new RecordingPlatformAuditForwarder();

        await RoleAuditForTests.Over(new RecordingLocal(), forwarder).RecordAsync(RoleAuditEvents.Deleted, Tenant, RoleId,
            new Dictionary<string, object?> { ["roleName"] = "Auditors" });

        var sent = Assert.Single(forwarder.Events);
        Assert.Null(sent.BeforeState);
        Assert.Null(sent.AfterState);
    }

    [Fact]
    public async Task A_name_outside_the_vocabulary_is_written_locally_and_never_forwarded()
    {
        var local = new RecordingLocal();
        var forwarder = new RecordingPlatformAuditForwarder();

        await RoleAuditForTests.Over(local, forwarder).RecordAsync("role_something_new", Tenant, RoleId, new Dictionary<string, object?>());

        Assert.Single(local.Rows);
        Assert.Empty(forwarder.Events);
    }

    // ── MOD-0018-FU31 — RecordOnceAsync: local row certain and once, Platform forward best effort and once ────────────

    [Fact]
    public async Task RecordOnce_the_first_call_writes_and_forwards_the_second_call_neither()
    {
        var local = new RecordingLocal();
        var forwarder = new RecordingPlatformAuditForwarder();
        var recorder = RoleAuditForTests.Over(local, forwarder);
        var auditId = Guid.NewGuid();
        var metadata = new Dictionary<string, object?> { ["roleName"] = "WarehouseOperator", ["recordedLate"] = true, ["occurredAt"] = null };

        Assert.True(await recorder.RecordOnceAsync(auditId, RoleAuditEvents.PermissionGranted, Tenant, RoleId, metadata));
        Assert.False(await recorder.RecordOnceAsync(auditId, RoleAuditEvents.PermissionGranted, Tenant, RoleId, metadata));

        var row = Assert.Single(local.Rows);
        Assert.Equal(auditId, row.AuditId);
        Assert.Equal(RoleId, Assert.IsAssignableFrom<IReadOnlyDictionary<string, object?>>(row.Metadata)["roleId"]);
        var sent = Assert.Single(forwarder.Events);
        Assert.Equal((RoleAuditEvents.PermissionGranted, 8, RoleId), (sent.RequestType, sent.Operation, sent.EntityId));
        Assert.Same(metadata, sent.Metadata);                            // F-4: the body travels as given (recordedLate, occurredAt)
    }

    [Fact]
    public async Task RecordOnce_the_skip_event_is_forwarded_as_Execute()
    {
        var forwarder = new RecordingPlatformAuditForwarder();
        Assert.True(await RoleAuditForTests.Over(new RecordingLocal(), forwarder)
            .RecordOnceAsync(Guid.NewGuid(), RoleAuditEvents.ProvisioningSkipped, Tenant, RoleId, new Dictionary<string, object?>()));
        Assert.Equal(15, Assert.Single(forwarder.Events).Operation);
    }

    // Sabotage (AC-31 (3)): the local failure swallowed → this is red.
    [Fact]
    public async Task RecordOnce_a_local_failure_reaches_the_caller_and_nothing_is_forwarded()
    {
        var forwarder = new RecordingPlatformAuditForwarder();
        var recorder = RoleAuditForTests.Over(new RecordingLocal { Fail = true }, forwarder);

        await Assert.ThrowsAsync<TimeoutException>(() =>
            recorder.RecordOnceAsync(Guid.NewGuid(), RoleAuditEvents.PermissionRevoked, Tenant, RoleId, new Dictionary<string, object?>()));
        Assert.Empty(forwarder.Events);
    }

    // F-2 — AC-31 (1) and (2) where the behaviour lives: rethrow → red; no Warning → red.
    [Fact]
    public async Task RecordOnce_a_throwing_forwarder_is_swallowed_and_logged_as_a_warning_the_local_row_stands()
    {
        var local = new RecordingLocal();
        var logs = new CapturingLoggerProvider();
        var recorder = RoleAuditForTests.Over(local, new ThrowingForwarder(), logs.CreateLogger<RoleAuditRecorder>());

        Assert.True(await recorder.RecordOnceAsync(Guid.NewGuid(), RoleAuditEvents.Created, Tenant, RoleId, new Dictionary<string, object?>()));

        Assert.Single(local.Rows);
        var entry = Assert.Single(logs.Entries, e => e.Level == LogLevel.Warning);
        Assert.Contains(RoleAuditEvents.Created, entry.Message);
    }

    [Fact]
    public async Task The_production_rbac_recorder_writes_once_through_WriteOnceAsync_and_lets_a_failure_through()
    {
        var audit = new WarehouseWorld.MemAudit();
        var rbac = new RbacAuditRecorder(audit, new WarehouseWorld.NoUser(), Microsoft.Extensions.Logging.Abstractions.NullLogger<RbacAuditRecorder>.Instance);
        var id = Guid.NewGuid();
        Assert.True(await rbac.RecordOnceAsync(id, "role_created", Tenant, new Dictionary<string, object?> { ["roleName"] = "x" }));
        Assert.False(await rbac.RecordOnceAsync(id, "role_created", Tenant, new Dictionary<string, object?> { ["roleName"] = "x" }));
        Assert.Equal(id, Assert.Single(audit.Rows).Id);

        audit.FailWrite = (_, _) => true;
        await Assert.ThrowsAsync<TimeoutException>(() => rbac.RecordOnceAsync(Guid.NewGuid(), "role_created", Tenant, new { }));
    }

    private sealed class RecordingLocal : IRbacAuditRecorder
    {
        public List<(string EventName, Guid TenantId, object Metadata, Guid AuditId)> Rows { get; } = [];
        public bool Fail { get; init; }

        public Task RecordAsync(string eventName, Guid tenantId, object metadata, CancellationToken ct = default)
        {
            Rows.Add((eventName, tenantId, metadata, Guid.Empty));
            return Task.CompletedTask;
        }

        public Task<bool> RecordOnceAsync(Guid auditId, string eventName, Guid tenantId, object metadata, CancellationToken ct = default)
        {
            if (Fail) throw new TimeoutException("authAuditLogs is away.");
            if (Rows.Any(r => r.AuditId == auditId)) return Task.FromResult(false);
            Rows.Add((eventName, tenantId, metadata, auditId));
            return Task.FromResult(true);
        }
    }

    private sealed class ThrowingForwarder : IPlatformAuditForwarder
    {
        public Task ForwardAsync(PlatformAuditEvent auditEvent, CancellationToken ct = default)
            => throw new HttpRequestException("Platform is away.");
    }
}
