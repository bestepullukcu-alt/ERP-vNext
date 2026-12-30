using Diten.AuthService.Application.Features.SessionRevocation;
using System.Text.Json;
using Diten.AuthService.Application.Common;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Application.Features.Users.Commands;
using Diten.AuthService.Application.Features.Users.Handlers.CommandHandlers;
using Diten.AuthService.Application.Features.Users.Services;
using Diten.AuthService.Application.Features.Users.Validators;
using Diten.AuthService.Domain.Authorization;
using Diten.AuthService.Domain.Entities;
using Diten.AuthService.Domain.Enums;
using Microsoft.Extensions.Logging.Abstractions;
using Diten.AuthService.Application.Tests.Testing;

namespace Diten.AuthService.Application.Tests.Users;

/// <summary>
/// WP-INFRA-AUTH-ACCOUNT-KIND-01 — the entity, the two commands and the classification right, at handler level.
/// Hand-written fakes (codebase convention). The HTTP-level behaviour is AccountKindEndpointTests.
/// </summary>
public sealed class AccountKindTests
{
    private static readonly Guid TenantA = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    private static readonly Guid TenantB = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");

    // ── the entity ──

    [Fact]
    public void A_new_user_is_Unknown_by_construction()
    {
        var user = new User("u@acme.test", "hash:x", "U", "Ser", TenantA);

        Assert.Equal(AccountKind.Unknown, user.AccountKind);
        Assert.Equal(0, (int)AccountKind.Unknown); // legacy documents without the field read as Unknown
    }

    [Fact]
    public void SetAccountKind_changes_the_kind_and_stamps_UpdatedAt()
    {
        var user = new User("u@acme.test", "hash:x", "U", "Ser", TenantA);
        var before = user.UpdatedAt;

        user.SetAccountKind(AccountKind.Service);

        Assert.Equal(AccountKind.Service, user.AccountKind);
        Assert.NotNull(user.UpdatedAt);
        Assert.NotEqual(before, user.UpdatedAt);
    }

    // MOD0024-TASK-READ-ACCESS-01 (BL-349, owner decision 2026-09-13) added platform.tasks.read-all as the
    // set's third owner-decided key — count and membership below updated to match; the two original assertions
    // are unchanged otherwise.
    // WP-PSS-MOD0024-BL392-WORK-REPORT-READ-EXPLICIT-01 (BL-392, owner decision 2026-09-14) added
    // platform.tasks.work-report.read-tenant-wide as the fourth — same treatment.
    // MOD-0280-FU01 D11 (T1a CT prerequisite, 79547b4e3, owner's delegation 2026-09-29) added the two time-entry report keys
    // as the fifth and sixth; this test was left at four until the T3 stop report's full Auth run (2026-09-30).
    // WP-VP-2 (B-1, 2026-10-06) added crm.planned-visit.read-all and crm.visit-plan.read-all as the seventh and eighth.
    // WP-VW-W4 (BE-c, owner decision 2026-10-13) added crm.doctor-insights.read-all — with the lane's task-request key, the tenth.
    // MOD-0280-FU02 DL-0 (owner decision 2026-10-31) added the three HR leave read keys as the eleventh to thirteenth.
    // MOD-0360-FU01 DL-2.0 (AC-28, Auth owner decision 2026-11-24) added the two supplier-portal keys as the fourteenth and fifteenth.
    // MOD-0149-FU02 (K-VIS-4, OD-11, 2026-12-15) added crm.account.read-all and crm.contact.read-all as the sixteenth and seventeenth.
    // MOD-0018-FU36 DL-1 (MOD-0251 Ö-6; owner decision A-4, 2026-12-24) added the three mod0251.employee keys as the eighteenth to twentieth.
    [Fact]
    public void The_explicit_grant_only_set_is_exactly_the_twenty_owner_decided_keys()
    {
        Assert.True(ExplicitGrantOnlyPermissions.Keys.Contains("auth.users.account-kind.manage"));
        Assert.True(ExplicitGrantOnlyPermissions.Keys.Contains("AUTH.USERS.ACCOUNT-KIND.MANAGE")); // case-insensitive, like the catalog
        Assert.True(ExplicitGrantOnlyPermissions.Keys.Contains("ppm.portfolios.assign-owner"));
        Assert.True(ExplicitGrantOnlyPermissions.Keys.Contains("platform.tasks.read-all"));
        Assert.True(ExplicitGrantOnlyPermissions.Keys.Contains("platform.tasks.work-report.read-tenant-wide"));
        Assert.True(ExplicitGrantOnlyPermissions.Keys.Contains("time-entry.team-totals.read"));
        Assert.True(ExplicitGrantOnlyPermissions.Keys.Contains("time-entry.person-reports.read"));
        Assert.True(ExplicitGrantOnlyPermissions.Keys.Contains("platform.tasks.requests.create"));
        Assert.True(ExplicitGrantOnlyPermissions.Keys.Contains("crm.planned-visit.read-all"));
        Assert.True(ExplicitGrantOnlyPermissions.Keys.Contains("crm.visit-plan.read-all"));
        Assert.True(ExplicitGrantOnlyPermissions.Keys.Contains("crm.doctor-insights.read-all"));
        Assert.True(ExplicitGrantOnlyPermissions.Keys.Contains("leave.admin-requests.read"));
        Assert.True(ExplicitGrantOnlyPermissions.Keys.Contains("leave.entitlements.read"));
        Assert.True(ExplicitGrantOnlyPermissions.Keys.Contains("leave.sync-runs.read"));
        Assert.True(ExplicitGrantOnlyPermissions.Keys.Contains("supplychain.supplier-portal.read"));
        Assert.True(ExplicitGrantOnlyPermissions.Keys.Contains("supplychain.supplier-portal.submit"));
        Assert.True(ExplicitGrantOnlyPermissions.Keys.Contains("crm.account.read-all"));
        Assert.True(ExplicitGrantOnlyPermissions.Keys.Contains("crm.contact.read-all"));
        Assert.True(ExplicitGrantOnlyPermissions.Keys.Contains("mod0251.employee.read-tenant-wide"));
        Assert.True(ExplicitGrantOnlyPermissions.Keys.Contains("mod0251.employee.cancel-any-draft"));
        Assert.True(ExplicitGrantOnlyPermissions.Keys.Contains("mod0251.employee.link-account"));
        // Main sync (2026-10-11): the CT line's task-request key and main's two CRM read-all keys (VP-2). Main sync
        // 2026-10-14 (WP-LANE-MAIN-SYNC-03): main's crm.doctor-insights.read-all (cf3eab450) joins them — 10, each by name.
        Assert.Equal(20, ExplicitGrantOnlyPermissions.Keys.Count);
        Assert.False(ExplicitGrantOnlyPermissions.Keys.Contains("auth.users.lookup")); // lookup is an ORDINARY tenant key
    }

    // ── SetAccountKindCommand: validator ──

    [Theory]
    [InlineData("Human")]
    [InlineData("human")]
    [InlineData("SERVICE")]
    [InlineData(" Unknown ")]
    public void Set_validator_accepts_any_casing_of_an_enum_name(string kind)
    {
        var result = new SetAccountKindCommandValidator().Validate(new SetAccountKindCommand(Guid.NewGuid(), kind));

        Assert.True(result.IsValid, string.Join("; ", result.Errors.Select(e => e.ErrorMessage)));
    }

    [Theory]
    [InlineData("Robot")]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("1")] // a number parses with Enum.TryParse but is not a NAME — refused
    [InlineData("Human,Service")]
    public void Set_validator_refuses_anything_that_is_not_an_enum_name(string kind)
    {
        var result = new SetAccountKindCommandValidator().Validate(new SetAccountKindCommand(Guid.NewGuid(), kind));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.ErrorMessage == SetAccountKindCommandValidator.KindMessage);
    }

    [Fact]
    public void Set_validator_requires_a_user_id()
    {
        var result = new SetAccountKindCommandValidator().Validate(new SetAccountKindCommand(Guid.Empty, "Human"));

        Assert.False(result.IsValid);
    }

    // ── SetAccountKindCommand: handler ──

    [Fact]
    public async Task Set_missing_and_cross_tenant_targets_get_the_identical_404()
    {
        var foreign = new User("f@acme.test", "hash:x", "F", "Oreign", TenantB);
        foreign.SetAccountKind(AccountKind.Human);
        var audit = new CapturingAudit();
        var handler = SetHandler(new InMemoryUserRepository([foreign]), audit);

        var missing = await handler.Handle(new SetAccountKindCommand(Guid.NewGuid(), "Human"), CancellationToken.None);
        var crossTenant = await handler.Handle(new SetAccountKindCommand(foreign.Id, "Human"), CancellationToken.None);

        Assert.Equal(404, missing.StatusCode);
        Assert.Equal(404, crossTenant.StatusCode);
        Assert.Equal(missing.Errors, crossTenant.Errors);
        Assert.Equal(missing.ErrorCodes, crossTenant.ErrorCodes);
        Assert.Null(missing.Data);
        Assert.Null(crossTenant.Data);
        Assert.Equal(AccountKind.Human, foreign.AccountKind); // untouched
        Assert.Empty(audit.Records);
    }

    [Fact]
    public async Task Set_changes_the_kind_persists_tenant_scoped_and_audits_old_to_new_with_correlation()
    {
        var user = new User("u@acme.test", "hash:x", "Umut", "Kaya", TenantA);
        var repo = new TrackingUserRepository([user]);
        var audit = new CapturingAudit();
        var handler = SetHandler(repo, audit);

        var result = await handler.Handle(new SetAccountKindCommand(user.Id, "human", "corr-123"), CancellationToken.None);

        Assert.True(result.IsSuccessful);
        Assert.Equal(200, result.StatusCode);
        Assert.Equal("Human", result.Data!.AccountKind);
        Assert.Equal(user.Id, result.Data.UserId);
        Assert.True(result.Data.Active);
        Assert.Equal(AccountKind.Human, user.AccountKind);
        Assert.Equal((user.Id, TenantA), repo.UpdatedForTenant); // tenant-scoped write, not the unscoped one

        var record = Assert.Single(audit.Records);
        Assert.Equal(SetAccountKindCommandHandler.AuditEventName, record.EventName);
        Assert.Equal(TenantA, record.TenantId);
        using var doc = JsonDocument.Parse(JsonSerializer.Serialize(record.Metadata));
        var m = doc.RootElement;
        Assert.Equal(user.Id.ToString(), m.GetProperty("targetUserId").GetString());
        Assert.Equal(TenantA.ToString(), m.GetProperty("tenantId").GetString());
        Assert.Equal("Unknown", m.GetProperty("previousKind").GetString());
        Assert.Equal("Human", m.GetProperty("newKind").GetString());
        Assert.Equal("corr-123", m.GetProperty("correlationId").GetString());
    }

    [Fact]
    public async Task Set_to_the_same_kind_is_idempotent_and_writes_no_audit()
    {
        var user = new User("u@acme.test", "hash:x", "U", "Ser", TenantA);
        user.SetAccountKind(AccountKind.Service);
        var repo = new TrackingUserRepository([user]);
        var audit = new CapturingAudit();
        var handler = SetHandler(repo, audit);

        var result = await handler.Handle(new SetAccountKindCommand(user.Id, "Service"), CancellationToken.None);

        Assert.True(result.IsSuccessful);
        Assert.Equal("Service", result.Data!.AccountKind);
        Assert.Null(repo.UpdatedForTenant);
        Assert.Empty(audit.Records);
    }

    [Fact]
    public async Task Set_handler_refuses_an_undefined_kind_even_if_the_validator_were_bypassed()
    {
        var user = new User("u@acme.test", "hash:x", "U", "Ser", TenantA);
        var handler = SetHandler(new InMemoryUserRepository([user]), new CapturingAudit());

        var result = await handler.Handle(new SetAccountKindCommand(user.Id, "Robot"), CancellationToken.None);

        Assert.Equal(400, result.StatusCode);
        Assert.Equal(AccountKind.Unknown, user.AccountKind);
    }

    // ── CreateUserCommand: the separate classification right ──

    [Fact]
    public async Task Create_with_a_kind_but_without_the_manage_right_is_403_PERM_DENIED_and_creates_nothing()
    {
        var repo = new InMemoryUserRepository([]);
        var email = new FakeInvitationEmailService();
        var handler = CreateHandler(repo, email);

        var result = await handler.Handle(
            new CreateUserCommand("x@acme.test", null, "X", "Y", AccountKind: "Human", CallerCanManageAccountKind: false),
            CancellationToken.None);

        Assert.False(result.IsSuccessful);
        Assert.Equal(403, result.StatusCode);
        Assert.Equal(CreateUserCommandHandler.PermissionDeniedCode, Assert.Single(result.ErrorCodes).Code);
        Assert.Empty(await repo.GetAllByTenantAsync(TenantA, 1, 50, CancellationToken.None));
        Assert.Empty(email.Sends);
    }

    [Fact]
    public async Task Create_with_a_kind_and_the_manage_right_classifies_the_new_account()
    {
        var repo = new InMemoryUserRepository([]);
        var handler = CreateHandler(repo, new FakeInvitationEmailService());

        var result = await handler.Handle(
            new CreateUserCommand("s@acme.test", null, "S", "V", AccountKind: "service", CallerCanManageAccountKind: true),
            CancellationToken.None);

        Assert.True(result.IsSuccessful);
        Assert.Equal("Service", result.Data!.AccountKind);
        var created = Assert.Single(await repo.GetAllByTenantAsync(TenantA, 1, 50, CancellationToken.None));
        Assert.Equal(AccountKind.Service, created.AccountKind);
    }

    [Theory]
    [InlineData(null, false)]
    [InlineData("", true)]
    [InlineData("   ", false)]
    public async Task Create_without_a_kind_is_Unknown_whatever_the_callers_rights(string? kind, bool canManage)
    {
        var repo = new InMemoryUserRepository([]);
        var handler = CreateHandler(repo, new FakeInvitationEmailService());

        var result = await handler.Handle(
            new CreateUserCommand("u@acme.test", "Sup3rSecret!", "U", "K", AccountKind: kind, CallerCanManageAccountKind: canManage),
            CancellationToken.None);

        Assert.True(result.IsSuccessful);
        Assert.Equal("Unknown", result.Data!.AccountKind);
        Assert.Equal(AccountKind.Unknown, Assert.Single(await repo.GetAllByTenantAsync(TenantA, 1, 50, CancellationToken.None)).AccountKind);
    }

    [Theory]
    [InlineData(null, true)]
    [InlineData("", true)]
    [InlineData("Human", true)]
    [InlineData("service", true)]
    [InlineData("Robot", false)]
    [InlineData("2", false)]
    public void Create_validator_vets_the_kind_only_when_one_is_supplied(string? kind, bool expectedValid)
    {
        var result = new CreateUserCommandValidator().Validate(new CreateUserCommand("u@acme.test", null, "U", "K", kind));

        Assert.Equal(expectedValid, result.IsValid);
    }

    // ── UpdateUserCommand: the edit form's "Update" carries the kind (WP-AUTH-USER-KIND-UPDATE-01) ──

    [Fact]
    public async Task Update_changing_the_kind_without_the_manage_right_is_403_PERM_DENIED_and_writes_nothing()
    {
        var user = new User("u@acme.test", "hash:x", "Umut", "Kaya", TenantA);
        var repo = new TrackingUserRepository([user]);
        var audit = new CapturingAudit();

        var result = await UpdateHandler(repo, audit).Handle(
            new UpdateUserCommand(user.Id, "Changed", "Name", true, AccountKind: "Human", CallerCanManageAccountKind: false),
            CancellationToken.None);

        Assert.False(result.IsSuccessful);
        Assert.Equal(403, result.StatusCode);
        Assert.Equal(CreateUserCommandHandler.PermissionDeniedCode, Assert.Single(result.ErrorCodes).Code);
        // Refused as a WHOLE: not the kind, not the profile, no write, no row.
        Assert.Equal(AccountKind.Unknown, user.AccountKind);
        Assert.Equal("Umut", user.FirstName);
        Assert.Equal(0, repo.UpdatesForTenant);
        Assert.Empty(audit.Records);
    }

    /// <summary>
    /// ⚠ ORDER, NOT JUST PRESENCE — the gap CT's own sabotage found (2026-09-23).
    ///
    /// <para>Both handlers say in their comments that the audit row follows the persisted change, and both do it —
    /// but nothing held them to it. Moving `RecordAsync` above `UpdateForTenantAsync` left every test green,
    /// including the one that asserts the row's shape: an audit row is written whether or not the write that
    /// follows it succeeds. A failed persist would then leave a record claiming a change that never happened, and
    /// the record is exactly what a later reader trusts over their memory.</para>
    ///
    /// <para>So the tape below pins the sequence for BOTH doors, and it is the only assertion here: the shape of
    /// the row is already covered by the test underneath.</para>
    /// </summary>
    [Theory]
    [InlineData(true)]   // PUT api/users/{id}
    [InlineData(false)]  // POST api/users/{id}/account-kind
    public async Task The_kind_is_persisted_before_it_is_audited(bool viaUpdate)
    {
        var tape = new List<string>();
        var user = new User("order@acme.test", "hash:x", "Sıra", "Kontrol", TenantA);
        var repo = new TrackingUserRepository([user], tape);
        var audit = new CapturingAudit(tape);

        var result = viaUpdate
            ? await UpdateHandler(repo, audit).Handle(
                new UpdateUserCommand(user.Id, "Sıra", "Kontrol", true, AccountKind: "Human", CallerCanManageAccountKind: true),
                CancellationToken.None)
            : (dynamic)await SetHandler(repo, audit).Handle(
                new SetAccountKindCommand(user.Id, "Human", "corr-order"), CancellationToken.None);

        Assert.True((bool)result.IsSuccessful);
        Assert.Equal(new[] { "persist", "audit" }, tape);
    }

    [Fact]
    public async Task Update_with_the_manage_right_changes_the_kind_in_one_tenant_scoped_write_and_the_SAME_audit_row_as_the_endpoint()
    {
        var viaUpdate = new User("u@acme.test", "hash:x", "Umut", "Kaya", TenantA);
        var viaEndpoint = new User("e@acme.test", "hash:x", "Ece", "Kaya", TenantA);
        var updateRepo = new TrackingUserRepository([viaUpdate]);
        var endpointRepo = new TrackingUserRepository([viaEndpoint]);
        var updateAudit = new CapturingAudit();
        var endpointAudit = new CapturingAudit();

        var updated = await UpdateHandler(updateRepo, updateAudit).Handle(
            new UpdateUserCommand(viaUpdate.Id, "Umut", "Kaya", true, AccountKind: "service", CallerCanManageAccountKind: true, CorrelationId: "corr-u"),
            CancellationToken.None);
        await SetHandler(endpointRepo, endpointAudit).Handle(
            new SetAccountKindCommand(viaEndpoint.Id, "service", "corr-e"), CancellationToken.None);

        Assert.True(updated.IsSuccessful);
        Assert.Equal("Service", updated.Data!.AccountKind);
        Assert.Equal(AccountKind.Service, viaUpdate.AccountKind);
        Assert.Equal(1, updateRepo.UpdatesForTenant);            // profile + kind in ONE replace
        Assert.Equal((viaUpdate.Id, TenantA), updateRepo.UpdatedForTenant);

        // Two doors, one row shape: same event name, same metadata keys, same old→new.
        var u = Assert.Single(updateAudit.Records);
        var e = Assert.Single(endpointAudit.Records);
        Assert.Equal(e.EventName, u.EventName);
        Assert.Equal(AccountKindWriter.AuditEventName, u.EventName);
        using var ud = JsonDocument.Parse(JsonSerializer.Serialize(u.Metadata));
        using var ed = JsonDocument.Parse(JsonSerializer.Serialize(e.Metadata));
        Assert.Equal(
            ed.RootElement.EnumerateObject().Select(p => p.Name).ToArray(),
            ud.RootElement.EnumerateObject().Select(p => p.Name).ToArray());
        Assert.Equal(viaUpdate.Id.ToString(), ud.RootElement.GetProperty("targetUserId").GetString());
        Assert.Equal("Unknown", ud.RootElement.GetProperty("previousKind").GetString());
        Assert.Equal("Service", ud.RootElement.GetProperty("newKind").GetString());
        Assert.Equal("corr-u", ud.RootElement.GetProperty("correlationId").GetString());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Update_resending_the_current_kind_needs_no_right_and_produces_no_kind_write(bool canManage)
    {
        var user = new User("u@acme.test", "hash:x", "Umut", "Kaya", TenantA);
        user.SetAccountKind(AccountKind.Human);
        var stampedBefore = user.UpdatedAt;
        var repo = new TrackingUserRepository([user]);
        var audit = new CapturingAudit();

        var result = await UpdateHandler(repo, audit).Handle(
            new UpdateUserCommand(user.Id, "Umut", "Kaya", true, AccountKind: "HUMAN", CallerCanManageAccountKind: canManage),
            CancellationToken.None);

        Assert.True(result.IsSuccessful);
        Assert.Equal(AccountKind.Human, user.AccountKind);
        Assert.Empty(audit.Records);                              // no kind change ⇒ no row
        Assert.Equal(1, repo.UpdatesForTenant);                   // the profile save itself still happens
        Assert.True(stampedBefore <= user.UpdatedAt);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public async Task Update_without_a_kind_leaves_the_kind_alone_whatever_the_callers_rights(string? kind)
    {
        var user = new User("u@acme.test", "hash:x", "Umut", "Kaya", TenantA);
        user.SetAccountKind(AccountKind.Service);
        var audit = new CapturingAudit();

        var result = await UpdateHandler(new TrackingUserRepository([user]), audit).Handle(
            new UpdateUserCommand(user.Id, "New", "Name", false, AccountKind: kind, CallerCanManageAccountKind: false),
            CancellationToken.None);

        Assert.True(result.IsSuccessful);
        Assert.Equal(AccountKind.Service, user.AccountKind);
        Assert.Equal("New", user.FirstName);
        Assert.False(user.IsActive);
        Assert.Empty(audit.Records);
    }

    [Fact]
    public async Task Update_cross_tenant_target_is_404_before_any_kind_decision()
    {
        var foreign = new User("f@acme.test", "hash:x", "F", "Oreign", TenantB);
        var audit = new CapturingAudit();

        var result = await UpdateHandler(new TrackingUserRepository([foreign]), audit).Handle(
            new UpdateUserCommand(foreign.Id, "X", "Y", true, AccountKind: "Human", CallerCanManageAccountKind: true),
            CancellationToken.None);

        Assert.Equal(404, result.StatusCode);
        Assert.Equal(AccountKind.Unknown, foreign.AccountKind);
        Assert.Empty(audit.Records);
    }

    [Fact]
    public async Task Update_handler_refuses_an_undefined_kind_even_if_the_validator_were_bypassed()
    {
        var user = new User("u@acme.test", "hash:x", "U", "Ser", TenantA);
        var repo = new TrackingUserRepository([user]);

        var result = await UpdateHandler(repo, new CapturingAudit()).Handle(
            new UpdateUserCommand(user.Id, "U", "Ser", true, AccountKind: "1", CallerCanManageAccountKind: true),
            CancellationToken.None);

        Assert.Equal(400, result.StatusCode);
        Assert.Equal(AccountKind.Unknown, user.AccountKind);
        Assert.Equal(0, repo.UpdatesForTenant);
    }

    [Theory]
    [InlineData(null, true)]
    [InlineData("", true)]
    [InlineData("Human", true)]
    [InlineData("unknown", true)]
    [InlineData("Robot", false)]
    [InlineData("2", false)]
    public void Update_validator_vets_the_kind_only_when_one_is_supplied(string? kind, bool expectedValid)
    {
        var result = new UpdateUserCommandValidator().Validate(new UpdateUserCommand(Guid.NewGuid(), "U", "K", true, kind));

        Assert.Equal(expectedValid, result.IsValid);
    }

    // ── wiring ──

    private static SetAccountKindCommandHandler SetHandler(IUserRepository repo, CapturingAudit audit)
        => new(repo, TenantContextFor(TenantA), new AccountKindWriter(UserAuditForTests.Over(audit)), NullLogger<SetAccountKindCommandHandler>.Instance);

    private static UpdateUserCommandHandler UpdateHandler(IUserRepository repo, CapturingAudit audit)
        => new(repo, new NoRolesRepository(), TenantContextFor(TenantA), new AccountKindWriter(UserAuditForTests.Over(audit)), UserAuditForTests.None(), new RecordingUserQuotaClient(), new AnotherActor(), new NoRevokes(), RecoveryGuardForTests.Permits(), NullLogger<UpdateUserCommandHandler>.Instance,
            new RecordingSessionAccessAudit(), SessionRevocationForTests.Writer(new EndedSessionsForTests()));

    private sealed class AnotherActor : ICurrentUserAccessor { public Guid? UserId { get; } = Guid.NewGuid(); }

    private sealed class NoRevokes : IRefreshTokenRepository
    {
        public Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken ct) => throw new NotSupportedException();
        public Task CreateAsync(RefreshToken refreshToken, CancellationToken ct) => throw new NotSupportedException();
        public Task UpdateAsync(RefreshToken refreshToken, CancellationToken ct) => throw new NotSupportedException();
        public Task RevokeAsync(string token, CancellationToken ct) => throw new NotSupportedException();
        public Task<long> RevokeLiveSessionsAsync(Guid userId, Guid tenantId, string reason, CancellationToken ct) => RevokeAllByUserAsync(userId, tenantId, ct);
        public Task<bool> TryRotateAsync(Guid tokenId, string replacedByTokenHash, string? revokedByIp, CancellationToken ct) => Task.FromResult(true);
        public Task<bool> RevokeIfLiveAsync(string token, string reason, CancellationToken ct) => Task.FromResult(true);
        public Task<long> RevokeAllByUserAsync(Guid userId, Guid tenantId, CancellationToken ct) => Task.FromResult(0L);
    }

    private static CreateUserCommandHandler CreateHandler(InMemoryUserRepository repo, FakeInvitationEmailService email)
        => new(
            repo,
            new FakePasswordHasher(),
            new FakePasswordPolicyService(),
            TenantContextFor(TenantA),
            new FakeTokenService(),
            new FakeRefreshTokenHasher(),
            new FakeHostEnvironment(),
            email,
            UserAuditForTests.None(),
            new RecordingUserQuotaClient(),
            NullLogger<CreateUserCommandHandler>.Instance);

    private static ITenantContext TenantContextFor(Guid tenantId)
    {
        var ctx = new TestTenantContext();
        ctx.SetTenant(tenantId);
        return ctx;
    }

    // ── fakes ──

    private sealed class CapturingAudit(List<string>? tape = null) : IRbacAuditRecorder
    {
        public List<(string EventName, Guid TenantId, object Metadata)> Records { get; } = [];

        public Task RecordAsync(string eventName, Guid tenantId, object metadata, CancellationToken ct = default)
        {
            Records.Add((eventName, tenantId, metadata));
            tape?.Add("audit");
            return Task.CompletedTask;
        }
    }

    /// <summary>InMemoryUserRepository plus a record of the TENANT-SCOPED update the handler must use.</summary>
    private sealed class TrackingUserRepository(IEnumerable<User> users, List<string>? tape = null) : IUserRepository
    {
        private readonly InMemoryUserRepository _inner = new(users);
        public (Guid UserId, Guid TenantId)? UpdatedForTenant { get; private set; }
        public int UpdatesForTenant { get; private set; }

        public Task<User?> GetByEmailAndTenantAsync(string email, Guid tenantId, CancellationToken ct) => _inner.GetByEmailAndTenantAsync(email, tenantId, ct);
        public Task<User?> GetByUserNameAndTenantAsync(string normalizedUserName, Guid tenantId, CancellationToken ct) => _inner.GetByUserNameAndTenantAsync(normalizedUserName, tenantId, ct);
        public Task<User?> GetByIdAndTenantAsync(Guid id, Guid tenantId, CancellationToken ct) => _inner.GetByIdAndTenantAsync(id, tenantId, ct);
        public Task<User?> GetByPasswordResetTokenHashAsync(string tokenHash, CancellationToken ct) => _inner.GetByPasswordResetTokenHashAsync(tokenHash, ct);
        public Task<IEnumerable<User>> GetAllByTenantAsync(Guid tenantId, int page, int pageSize, CancellationToken ct) => _inner.GetAllByTenantAsync(tenantId, page, pageSize, ct);
        public Task<IReadOnlyList<User>> SearchActiveAsync(Guid tenantId, string? term, int limit, CancellationToken ct) => _inner.SearchActiveAsync(tenantId, term, limit, ct);
        public Task<long> GetCountByTenantAsync(Guid tenantId, CancellationToken ct) => _inner.GetCountByTenantAsync(tenantId, ct);
        public Task<User> CreateAsync(User user, CancellationToken ct) => _inner.CreateAsync(user, ct);
        public Task SoftDeleteAsync(Guid id, Guid tenantId, CancellationToken ct) => _inner.SoftDeleteAsync(id, tenantId, ct);
        public Task RecordLoginOutcomeAsync(User user, Guid tenantId, CancellationToken ct) => _inner.RecordLoginOutcomeAsync(user, tenantId, ct);
        public Task<bool> TryClaimSignInAsync(Guid userId, Guid tenantId, CancellationToken ct) => _inner.TryClaimSignInAsync(userId, tenantId, ct);
        public object CaptureState(User user) => _inner.CaptureState(user);
        // BL-529 FIX3 — the tenant-scoped write is now the targeted one; it is recorded exactly as the replace was.
        public Task<bool> TryWriteChangesAsync(User user, object capturedState, Guid tenantId, UserWriteCondition condition, CancellationToken ct)
        {
            UpdatedForTenant = (user.Id, tenantId);
            UpdatesForTenant++;
            tape?.Add("persist");
            return Task.FromResult(true);
        }
        public Task<bool> SetPasswordResetTokenAsync(Guid userId, Guid tenantId, string tokenHash, DateTime expiresAtUtc, CancellationToken ct) => _inner.SetPasswordResetTokenAsync(userId, tenantId, tokenHash, expiresAtUtc, ct);
        public Task<LoginFailureOutcome> RecordLoginFailureAsync(Guid userId, Guid tenantId, int maxFailedAttempts, int lockoutDurationMinutes, CancellationToken ct) => _inner.RecordLoginFailureAsync(userId, tenantId, maxFailedAttempts, lockoutDurationMinutes, ct);
        public Task<bool> SetPlatformActorTypeAsync(Guid userId, Guid tenantId, string actorType, CancellationToken ct) => _inner.SetPlatformActorTypeAsync(userId, tenantId, actorType, ct);
        public Task<IReadOnlyCollection<Guid>> VisibleUserIdsAsync(Guid tenantId, IReadOnlyCollection<Guid> userIds, CancellationToken ct) => _inner.VisibleUserIdsAsync(tenantId, userIds, ct);
    }

    private sealed class NoRolesRepository : IUserRoleRepository
    {
        public Task<IEnumerable<string>> GetRolesByUserAsync(Guid userId, Guid tenantId, CancellationToken ct) => Task.FromResult<IEnumerable<string>>([]);
        public Task AssignAsync(UserRole userRole, CancellationToken ct) => Task.CompletedTask;
        public Task RevokeAsync(Guid userId, Guid roleId, Guid tenantId, CancellationToken ct) => Task.CompletedTask;
        public Task<bool> ExistsAsync(Guid userId, Guid roleId, Guid tenantId, CancellationToken ct) => Task.FromResult(false);
        public Task<IReadOnlyCollection<Guid>> GetUserIdsByRoleAsync(Guid roleId, Guid tenantId, CancellationToken ct) => Task.FromResult<IReadOnlyCollection<Guid>>([]);
    }

    private sealed class FakePasswordHasher : IPasswordHasher
    {
        public string Hash(string password) => "hash:" + password;
        public bool Verify(string password, string hash) => hash == "hash:" + password;
    }

    private sealed class FakeRefreshTokenHasher : IRefreshTokenHasher
    {
        public string Hash(string refreshToken) => "rh:" + refreshToken;
    }

    private sealed class FakeTokenService : ITokenService
    {
        private int _counter;
        public string GenerateRefreshToken() => "rt-" + Interlocked.Increment(ref _counter);
        public string GenerateAccessToken(User user, IEnumerable<string> roles, IEnumerable<string> permissions) => throw new NotSupportedException();
        public string GenerateAccessToken(User user, IEnumerable<string> roles, IEnumerable<string> permissions, int expiresInMinutes) => throw new NotSupportedException();
        public string GeneratePlatformAccessToken(Guid userId, string email, string? firstName, string? lastName, Guid tenantId, string actorType, IEnumerable<string> roles, IEnumerable<string> permissions) => throw new NotSupportedException();
        public string GeneratePlatformAccessToken(Guid userId, string email, string? firstName, string? lastName, Guid tenantId, string actorType, IEnumerable<string> roles, IEnumerable<string> permissions, int expiresInMinutes) => throw new NotSupportedException();
        public string GeneratePlatformAccessToken(Guid userId, string email, string? firstName, string? lastName, Guid tenantId, string actorType, IEnumerable<string> roles, IEnumerable<string> permissions, int expiresInMinutes, bool requiresPasswordChange) => throw new NotSupportedException();
        public System.Security.Claims.ClaimsPrincipal GetPrincipalFromExpiredToken(string token) => throw new NotSupportedException();
    }

    private sealed class FakePasswordPolicyService : IPasswordPolicyService
    {
        public Task ValidateTenantPasswordAsync(Guid tenantId, Guid? userId, string password, string context, CancellationToken ct) => Task.CompletedTask;
        public string GenerateTemporaryPassword(TenantLoginSettingsSnapshot settings) => throw new NotSupportedException();
    }

    private sealed class FakeInvitationEmailService : ITenantUserInvitationEmailService
    {
        public List<(string email, string token)> Sends { get; } = [];
        public string BuildTenantSetPasswordUrl(string email, string setupToken) => $"http://localhost:5001/account/set-password?email={email}&token={setupToken}";
        // BL-454 — no default on the interface any more: this double records a reset exactly like an invitation.
        public Task SendTenantUserPasswordResetAsync(string email, string setupToken, CancellationToken ct) =>
            SendTenantUserInvitationAsync(email, setupToken, ct);
        public Task SendTenantUserInvitationAsync(string email, string setupToken, CancellationToken ct)
        {
            Sends.Add((email, setupToken));
            return Task.CompletedTask;
        }
    }

    private sealed class FakeHostEnvironment : Microsoft.Extensions.Hosting.IHostEnvironment
    {
        public string EnvironmentName { get; set; } = "Development";
        public string ApplicationName { get; set; } = "Tests";
        public string ContentRootPath { get; set; } = "";
        public Microsoft.Extensions.FileProviders.IFileProvider ContentRootFileProvider { get; set; } = null!;
    }

    private sealed class TestTenantContext : ITenantContext
    {
        private Guid _tenantId;
        public Guid TenantId => IsResolved ? _tenantId : throw new InvalidOperationException("Tenant not resolved.");
        public bool IsResolved { get; private set; }
        public bool IsPlatformContext { get; private set; }
        public Guid? TargetTenantId { get; private set; }
        public void SetTenant(Guid tenantId) { _tenantId = tenantId; IsResolved = true; IsPlatformContext = false; TargetTenantId = null; }
        public void SetPlatformContext(Guid targetTenantId) { _tenantId = targetTenantId; IsResolved = true; IsPlatformContext = true; TargetTenantId = targetTenantId; }
    }
}
