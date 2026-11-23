using System.Reflection;
using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Contracts.Audit;
using Diten.Platform.Application.Contracts.RecordCodes;
using Diten.Platform.Application.Features.RecordCodes;
using Diten.Platform.Application.Features.RecordCodes.Commands;
using Diten.Platform.Application.Features.RecordCodes.Queries;
using Diten.Platform.Common.Authorization;
using Diten.Platform.Common.Observability;
using Diten.Platform.Common.Tenancy;
using FluentValidation;
using MediatR;
using Moq;
using Xunit;

namespace Diten.Platform.Application.Tests.RecordCodes;

/// <summary>
/// MOD-0040-FU02 DL-3 AC-73 / AC-75 — the İKİSİ DE port in isolation: the shipped <see cref="InProcessRecordCodeAssignments"/>
/// over a recording <see cref="ISender"/> and fake tenant / authorization / permission contexts — what it sends and what it
/// refuses before anything is sent — and the one-table parity of its guard with the DL-2 port (r15, F-4). The steps the
/// handlers take are measured over Mongo in <c>RecordCodeAssignmentMongoTests</c>.
/// </summary>
public sealed class InProcessRecordCodeAssignmentsTests
{
    private static readonly Guid Tenant = Guid.Parse("40fc0003-0000-4000-8000-00000000a0d1");
    private static readonly Guid OtherTenant = Guid.Parse("40fc0003-0000-4000-8000-00000000b0d1");
    private static readonly Guid User = Guid.Parse("40fc0003-0000-4000-8000-0000000000d1");
    private static readonly Guid Record = Guid.Parse("7a000003-0000-4000-8000-0000000000d1");
    private const string TaskTypesManage = "platform.tasks.task-types.manage";

    private readonly List<object> _sent = [];

    // ── AC-73 ───────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC73_the_port_builds_every_request_from_the_principal_with_the_platform_as_caller()
    {
        var port = Port();

        await port.PreviewAsync("TTY", default);
        await port.ClaimAsync(new InProcessRecordCodeClaimRequest("TTY", Record, "denetim", "Ekip kısaltması kullanılıyor"), default);
        await port.ChangeAsync(new InProcessRecordCodeChangeRequest("TTY", Record, "DENETIM", "DENETIM-2", "Ekip kısaltmasına geçildi"), default);
        await port.LockAsync("TTY", Record, default);
        await port.GetHistoryAsync("TTY", Record, default);

        Assert.Equal(5, _sent.Count);
        var preview = Assert.IsType<PreviewRecordCodeQuery>(_sent[0]);
        Assert.Equal(new PreviewRecordCodeQuery(Tenant, User, "Diten.Platform", preview.AllowedRecordTypes, "TTY", true, "corr-d3"), preview);
        var claim = Assert.IsType<ClaimRecordCodeCommand>(_sent[1]);
        Assert.Equal((Tenant, User, "Diten.Platform", "TTY", Record, "denetim", "Ekip kısaltması kullanılıyor", true, "corr-d3"),
            (claim.TenantId, claim.OnBehalfOfUserId, claim.CallerService, claim.RecordType, claim.RecordId, claim.ManualCode, claim.Reason,
                claim.HasRequiredPermission, claim.CorrelationId));
        var change = Assert.IsType<ChangeRecordCodeCommand>(_sent[2]);
        Assert.Equal(("DENETIM", "DENETIM-2", "Ekip kısaltmasına geçildi", true), (change.ExpectedCurrentCode, change.NewCode, change.Reason, change.HasRequiredPermission));
        var locked = Assert.IsType<LockRecordCodeCommand>(_sent[3]);
        Assert.Equal((Tenant, User, "Diten.Platform", "TTY", Record), (locked.TenantId, locked.OnBehalfOfUserId, locked.CallerService, locked.RecordType, locked.RecordId));
        Assert.IsType<GetRecordCodeHistoryQuery>(_sent[4]);
        foreach (var allowed in new[] { preview.AllowedRecordTypes, claim.AllowedRecordTypes, change.AllowedRecordTypes, locked.AllowedRecordTypes })
        {
            Assert.Equal(["TTY"], allowed);
        }
    }

    [Fact]
    public async Task AC73_without_the_type_key_the_verdict_is_false_and_the_handler_decides()
    {
        await Port(permissions: new FakePermissions(key => key != TaskTypesManage)).ClaimAsync(
            new InProcessRecordCodeClaimRequest("TTY", Record, null, null), default);

        Assert.False(Assert.IsType<ClaimRecordCodeCommand>(Assert.Single(_sent)).HasRequiredPermission);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void AC73_a_blank_key_is_closed_even_when_the_evaluator_says_yes_to_everything(string? key) =>
        Assert.False(RecordCodeInProcessGuard.HoldsRequiredPermission(key, new FakePermissions(_ => true)));

    [Fact]
    public async Task AC73_a_type_without_the_platform_as_caller_is_sent_with_no_allowed_type()
    {
        await Port().PreviewAsync("PLN", default);
        await Port().PreviewAsync("PAY", default);
        await Port().PreviewAsync("XYZ", default);

        Assert.All(_sent, sent => Assert.Empty(Assert.IsType<PreviewRecordCodeQuery>(sent).AllowedRecordTypes));
    }

    [Theory]
    [InlineData("platform_admin", false, false)]
    [InlineData("partner_admin", false, false)]
    [InlineData("", false, false)]
    [InlineData(null, false, false)]
    [InlineData("tenant_user", true, false)]
    [InlineData("tenant_user", false, true)]
    public async Task AC73_the_defence_refuses_before_anything_is_sent(string? actorType, bool otherTenant, bool emptyUser)
    {
        var port = Port(tokenTenant: otherTenant ? OtherTenant : Tenant, user: emptyUser ? Guid.Empty : User, actorType: actorType);

        var answers = new (int Status, string? Reason)[]
        {
            Pair(await port.PreviewAsync("TTY", default)),
            Pair(await port.ClaimAsync(new InProcessRecordCodeClaimRequest("TTY", Record, null, null), default)),
            Pair(await port.ChangeAsync(new InProcessRecordCodeChangeRequest("TTY", Record, "A1", "B2", "Ekip kısaltmasına geçildi"), default)),
            Pair(await port.LockAsync("TTY", Record, default)),
            Pair(await port.GetHistoryAsync("TTY", Record, default))
        };

        Assert.All(answers, answer => Assert.Equal((403, RecordCodeReasonCodes.Forbidden), answer));
        Assert.Empty(_sent);
    }

    [Theory]
    [InlineData("Tenant_User")]
    [InlineData("TENANT_USER")]
    public async Task AC73_the_actor_type_is_compared_ignoring_case(string actorType)
    {
        await Port(actorType: actorType).PreviewAsync("TTY", default);

        Assert.Single(_sent);
    }

    [Fact]
    public async Task AC73_without_a_correlation_context_a_new_correlation_is_made()
    {
        var port = new InProcessRecordCodeAssignments(Sender(), TenantContext(Tenant), new FakeAuthorization(Tenant, User, "tenant_user"),
            new FakePermissions(_ => true));

        await port.LockAsync("TTY", Record, default);

        Assert.Matches("^[0-9a-f]{32}$", Assert.IsType<LockRecordCodeCommand>(Assert.Single(_sent)).CorrelationId);
    }

    /// <summary>
    /// r15 (F-4@8cc7dcb7) — one table, two verdicts: the DL-3 guard and the DL-2 port (its permission helper and the defence arm
    /// of <c>AllocateAsync</c>). Each row's verdict — allowed / refused, sent / not sent — is the same for both.
    /// </summary>
    [Fact]
    public async Task AC73_the_dl3_guard_and_the_dl2_port_give_the_same_verdict_over_one_table()
    {
        var actorTypes = new[] { "tenant_user", "Tenant_User", "platform_admin", "partner_admin", "" };
        var keys = new (string Name, string? Key, Func<string?, bool> Has)[]
        {
            ("filled and held", TaskTypesManage, _ => true),
            ("filled and not held", TaskTypesManage, key => key != TaskTypesManage),
            ("null", null, _ => true),
            ("empty", "", _ => true),
            ("blank", "  ", _ => true)
        };
        var rows = 0;
        foreach (var tokenTenant in new[] { Tenant, OtherTenant })
        foreach (var actorType in actorTypes)
        foreach (var user in new[] { User, Guid.Empty })
        foreach (var (name, key, has) in keys)
        {
            var permissions = new FakePermissions(has);
            var authorization = new FakeAuthorization(tokenTenant, user, actorType);

            var dl3Permission = RecordCodeInProcessGuard.HoldsRequiredPermission(key, permissions);
            var dl2Permission = InProcessRecordCodeAllocator.HoldsRequiredPermission(key, permissions);

            _sent.Clear();
            await new InProcessRecordCodeAssignments(Sender(), TenantContext(Tenant), authorization, permissions).PreviewAsync("TTY", default);
            var dl3Sent = _sent.Count;

            var dl2Sends = 0;
            var dl2Sender = new Mock<ISender>();
            dl2Sender.Setup(s => s.Send(It.IsAny<IRequest<Response<RecordCodeAllocationResult>>>(), It.IsAny<CancellationToken>()))
                .Callback(() => dl2Sends++)
                .ReturnsAsync(Response<RecordCodeAllocationResult>.Success(new RecordCodeAllocationResult("MYG-ORG-000001", 1), 200));
            await new InProcessRecordCodeAllocator(dl2Sender.Object, TenantContext(Tenant), authorization, permissions)
                .AllocateAsync(new InProcessRecordCodeRequest("ORG", Guid.NewGuid(), Record), default);

            var row = $"tenant {(tokenTenant == Tenant ? "equal" : "other")}, actor '{actorType}', user {(user == Guid.Empty ? "empty" : "set")}, key {name}";
            Assert.True(dl3Permission == dl2Permission, $"permission verdicts differ: {row}");
            Assert.True(dl3Sent == dl2Sends, $"sent / not sent differs: {row} (DL-3 {dl3Sent}, DL-2 {dl2Sends})");
            rows++;
        }

        Assert.Equal(2 * 5 * 2 * 5, rows);
    }

    // ── AC-75 ───────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public void AC75_the_assignment_requests_have_no_validator()
    {
        var requests = new[]
        {
            typeof(ClaimRecordCodeCommand), typeof(ChangeRecordCodeCommand), typeof(LockRecordCodeCommand),
            typeof(PreviewRecordCodeQuery), typeof(GetRecordCodeHistoryQuery)
        };
        var validated = typeof(InProcessRecordCodeAssignments).Assembly.GetTypes()
            .Where(type => type is { IsAbstract: false, IsInterface: false })
            .SelectMany(type => type.GetInterfaces())
            .Where(contract => contract.IsGenericType && contract.GetGenericTypeDefinition() == typeof(IValidator<>))
            .Select(contract => contract.GetGenericArguments()[0])
            .ToHashSet();

        Assert.All(requests, request => Assert.DoesNotContain(request, validated));
    }

    [Fact]
    public void AC75_the_dl3_production_code_does_not_name_the_dl2_port()
    {
        var dl3 = new[]
        {
            typeof(InProcessRecordCodeAssignments), typeof(RecordCodeInProcessGuard), typeof(IInProcessRecordCodeAssignments),
            typeof(Diten.Platform.Application.Features.RecordCodes.Handlers.CommandHandlers.ClaimRecordCodeHandler),
            typeof(Diten.Platform.Application.Features.RecordCodes.Handlers.CommandHandlers.ChangeRecordCodeHandler),
            typeof(Diten.Platform.Application.Features.RecordCodes.Handlers.CommandHandlers.LockRecordCodeHandler),
            typeof(Diten.Platform.Application.Features.RecordCodes.Handlers.QueryHandlers.PreviewRecordCodeHandler),
            typeof(Diten.Platform.Application.Features.RecordCodes.Handlers.QueryHandlers.GetRecordCodeHistoryHandler)
        };
        var forbidden = new[] { typeof(InProcessRecordCodeAllocator), typeof(IInProcessRecordCodeAllocator) };
        const BindingFlags all = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

        foreach (var type in dl3)
        {
            var named = type.GetFields(all).Select(f => f.FieldType)
                .Concat(type.GetConstructors(all).SelectMany(c => c.GetParameters()).Select(p => p.ParameterType))
                .Concat(type.GetMethods(all).SelectMany(m => m.GetParameters().Select(p => p.ParameterType).Append(m.ReturnType)));
            Assert.DoesNotContain(named, forbidden.Contains);
        }
    }

    // ── AC-89 (DL-4) — the Platform arm's defence ───────────────────────────────────────────────────────────

    private static readonly Guid Plan = Guid.Parse("7a000004-0000-4000-8000-0000000000d1");

    [Fact]
    public async Task AC89_a_platform_administrator_in_the_platform_context_is_sent_with_no_tenant_and_the_bound_type()
    {
        var port = PlatformPort();

        await port.PreviewAsync("PLN", default);
        await port.ClaimAsync(new InProcessRecordCodeClaimRequest("PLN", Plan, null, null), default);
        await port.GetHistoryAsync("PLN", Plan, default);

        Assert.Equal(3, _sent.Count);
        var preview = Assert.IsType<PreviewRecordCodeQuery>(_sent[0]);
        Assert.Equal((Guid.Empty, User, "Diten.Platform", true), (preview.TenantId, preview.OnBehalfOfUserId, preview.CallerService, preview.HasRequiredPermission));
        Assert.Equal(["PLN"], preview.AllowedRecordTypes);
        var claim = Assert.IsType<ClaimRecordCodeCommand>(_sent[1]);
        Assert.Equal((Guid.Empty, "PLN", Plan), (claim.TenantId, claim.RecordType, claim.RecordId));
        Assert.Equal(["PLN"], claim.AllowedRecordTypes);
        Assert.Equal(Guid.Empty, Assert.IsType<GetRecordCodeHistoryQuery>(_sent[2]).TenantId);
    }

    [Theory]
    [InlineData("Platform_Admin")]
    [InlineData("PLATFORM_ADMIN")]
    public async Task AC89_the_platform_actor_type_is_compared_ignoring_case(string actorType)
    {
        await PlatformPort(actorType: actorType).PreviewAsync("PLN", default);

        Assert.Equal(Guid.Empty, Assert.IsType<PreviewRecordCodeQuery>(Assert.Single(_sent)).TenantId);
    }

    [Theory]
    [InlineData(false, false)] // a platform administrator in a TENANT context
    [InlineData(true, true)]   // no subject
    public async Task AC89_the_platform_defence_refuses_before_anything_is_sent(bool platformContext, bool emptyUser)
    {
        var port = PlatformPort(platformContext: platformContext, user: emptyUser ? Guid.Empty : User);

        var answers = new[]
        {
            Pair(await port.PreviewAsync("PLN", default)),
            Pair(await port.ClaimAsync(new InProcessRecordCodeClaimRequest("PLN", Plan, null, null), default)),
            Pair(await port.ChangeAsync(new InProcessRecordCodeChangeRequest("PLN", Plan, "PLN-000001", "KURUMSAL", "Plan adı yeniden düzenlendi"), default)),
            Pair(await port.GetHistoryAsync("PLN", Plan, default)),
            Pair(await port.ClaimWithinAsync(Mock.Of<Diten.Platform.Domain.Repositories.IPlatformTransactionSession>(),
                new InProcessRecordCodeClaimRequest("PLN", Plan, null, null), default)),
            Pair(await port.ChangeWithinAsync(Mock.Of<Diten.Platform.Domain.Repositories.IPlatformTransactionSession>(),
                new InProcessRecordCodeChangeRequest("PLN", Plan, "PLN-000001", "KURUMSAL", "Plan adı yeniden düzenlendi"), default))
        };

        Assert.All(answers, answer => Assert.Equal((403, RecordCodeReasonCodes.Forbidden), answer));
        Assert.Empty(_sent);
    }

    [Fact]
    public async Task AC89_the_tenant_arm_never_allows_a_platform_type()
    {
        // A tenant user asking for PLN: sent with no allowed type — the handler refuses at step 3 (DL-3 AC-73, unchanged).
        await Port().ClaimAsync(new InProcessRecordCodeClaimRequest("PLN", Plan, null, null), default);

        var claim = Assert.IsType<ClaimRecordCodeCommand>(Assert.Single(_sent));
        Assert.Equal(Tenant, claim.TenantId);
        Assert.Empty(claim.AllowedRecordTypes);
        Assert.False(claim.HasRequiredPermission);
    }

    [Fact]
    public async Task AC89_the_platform_arm_never_allows_a_tenant_type()
    {
        // A platform administrator asking for TTY: sent with no tenant and no allowed type — refused at step 3.
        await PlatformPort().ClaimAsync(new InProcessRecordCodeClaimRequest("TTY", Record, null, null), default);

        var claim = Assert.IsType<ClaimRecordCodeCommand>(Assert.Single(_sent));
        Assert.Equal(Guid.Empty, claim.TenantId);
        Assert.Empty(claim.AllowedRecordTypes);
        Assert.Equal(
            (403, RecordCodeReasonCodes.Forbidden),
            RefusalOf(RecordCodePlatformSteps.Common("TTY", claim.AllowedRecordTypes, claim.HasRequiredPermission).Refusal));
        Assert.Equal(
            (403, RecordCodeReasonCodes.Forbidden),
            RefusalOf(RecordCodePlatformSteps.Common("TTY", new HashSet<string> { "TTY" }, true).Refusal));
        Assert.Null(RecordCodePlatformSteps.Common("PLN", new HashSet<string> { "PLN" }, true).Refusal);
    }

    [Fact]
    public async Task AC89_the_usage_lock_stays_a_tenant_matter()
    {
        var answer = await PlatformPort().LockAsync("PLN", Plan, default);

        Assert.Equal((403, RecordCodeReasonCodes.Forbidden), Pair(answer));
        Assert.Empty(_sent);
    }

    // ── AC-82 (DL-4, r18) — the tenant arm takes no code into the ledger ────────────────────────────────────

    [Fact]
    public async Task AC82_the_tenant_branch_refuses_a_legacy_adoption()
    {
        var claims = new Mock<Diten.Platform.Domain.Repositories.IRecordCodeClaimRepository>(MockBehavior.Strict);
        var refusals = new List<(AuditOutboxWriteRequest Request, Diten.Platform.Domain.Enums.AuditOutcome Outcome)>();
        var refusalWriter = new Mock<ITransactionalAuditRefusalWriter>();
        refusalWriter
            .Setup(w => w.TryEnqueueRefusalAsync(It.IsAny<Diten.Platform.Domain.Repositories.IPlatformTransactionSession>(), It.IsAny<AuditOutboxWriteRequest>(),
                It.IsAny<Diten.Platform.Domain.Enums.AuditOutcome>(), It.IsAny<CancellationToken>()))
            .Callback((Diten.Platform.Domain.Repositories.IPlatformTransactionSession _, AuditOutboxWriteRequest request, Diten.Platform.Domain.Enums.AuditOutcome outcome, CancellationToken _) =>
                refusals.Add((request, outcome)))
            .ReturnsAsync(true);
        var tenants = new Mock<Diten.Platform.Domain.Repositories.ITenantRegistryRepository>();
        tenants.Setup(t => t.GetByIdAsync(Tenant, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Diten.Platform.Domain.Entities.Tenant
            {
                Id = Tenant, Code = "T", Slug = "t", Name = "T", DisplayName = "T", Domain = "t.local",
                Status = Diten.Platform.Domain.Entities.TenantStatus.Active
            });
        var writer = new RecordCodeAssignmentWriter(
            Sender(), new Tasks.InlinePlatformTransactionExecutor(), refusalWriter.Object, tenants.Object, claims.Object);
        var auditCalls = 0;
        var door = new Mock<ITransactionalAuditOutboxWriter>();
        door.Setup(w => w.TryEnqueueAsync(It.IsAny<Diten.Platform.Domain.Repositories.IPlatformTransactionSession>(), It.IsAny<AuditOutboxWriteRequest>(), It.IsAny<CancellationToken>()))
            .Callback(() => auditCalls++)
            .ReturnsAsync(true);
        var port = new InProcessRecordCodeAssignments(
            Sender(), TenantContext(Tenant), new FakeAuthorization(Tenant, User, "tenant_user"), new FakePermissions(_ => true),
            writer: writer,
            auditWriter: door.Object);

        var answer = await port.ChangeWithinAsync(
            Mock.Of<Diten.Platform.Domain.Repositories.IPlatformTransactionSession>(),
            new InProcessRecordCodeChangeRequest("TTY", Record, "CAPA", "DENETIM", "Ekip kısaltmasına geçildi",
                LegacyAdoption: new RecordCodeLegacyAdoption(DateTime.UtcNow.AddDays(-1))),
            default);

        Assert.Equal((400, RecordCodeReasonCodes.RequestInvalid), Pair(answer));
        // The strict store was never asked: no read, no legacy row, no retirement. Table H names step 6.
        claims.VerifyNoOtherCalls();
        Assert.Equal(0, auditCalls);
        var refusal = Assert.Single(refusals);
        Assert.Equal((RecordCodeAuditIntent.ChangeRequestType, Diten.Platform.Domain.Enums.AuditOutcome.Failed, 6),
            (refusal.Request.RequestType, refusal.Outcome, Convert.ToInt32(refusal.Request.Intent!.Metadata!["EvaluationStep"])));
    }

    [Fact]
    public async Task AC82_the_sent_methods_never_drop_a_session_only_member_silently()
    {
        var port = Port();

        await Assert.ThrowsAsync<ArgumentException>(() => port.ClaimAsync(
            new InProcessRecordCodeClaimRequest("TTY", Record, null, null, ExternalCodeTaken: (_, _) => Task.FromResult(false)), default));
        await Assert.ThrowsAsync<ArgumentException>(() => port.ChangeAsync(
            new InProcessRecordCodeChangeRequest("TTY", Record, "A1", "B2", "Ekip kısaltmasına geçildi",
                LegacyAdoption: new RecordCodeLegacyAdoption(DateTime.UtcNow.AddDays(-1))), default));
        Assert.Empty(_sent);
    }

    // ── AC-91 (DL-4) ────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public void AC91_the_dl4_requests_have_no_validator()
    {
        var requests = new[]
        {
            typeof(Diten.Platform.Application.Features.Tasks.Commands.ChangeTaskTypeCodeCommand),
            typeof(Diten.Platform.Application.Features.Tasks.Queries.GetTaskTypeCodePreviewQuery),
            typeof(Diten.Platform.Application.Features.Tasks.Queries.GetTaskTypeCodeHistoryQuery),
            typeof(Diten.Platform.Application.Features.SubscriptionPlans.Queries.GetSubscriptionPlanCodePreviewQuery),
            typeof(Diten.Platform.Application.Features.SubscriptionPlans.Queries.GetSubscriptionPlanCodeHistoryQuery)
        };
        var validated = typeof(InProcessRecordCodeAssignments).Assembly.GetTypes()
            .Where(type => type is { IsAbstract: false, IsInterface: false })
            .SelectMany(type => type.GetInterfaces())
            .Where(contract => contract.IsGenericType && contract.GetGenericTypeDefinition() == typeof(IValidator<>))
            .Select(contract => contract.GetGenericArguments()[0])
            .ToHashSet();

        Assert.All(requests, request => Assert.DoesNotContain(request, validated));
    }

    private static (int, string?) RefusalOf(object? verdict)
    {
        Assert.NotNull(verdict);
        var type = verdict!.GetType();
        return ((int)type.GetProperty("StatusCode")!.GetValue(verdict)!, (string?)type.GetProperty("ReasonCode")!.GetValue(verdict));
    }

    private InProcessRecordCodeAssignments PlatformPort(bool platformContext = true, Guid? user = null, string actorType = "platform_admin")
    {
        var context = new TenantContext();
        if (platformContext)
        {
            context.SetPlatformContext(Guid.Empty);
        }
        else
        {
            context.SetTenant(Tenant);
        }

        return new InProcessRecordCodeAssignments(
            Sender(), context, new FakeAuthorization(Guid.Empty, user ?? User, actorType), new FakePermissions(_ => true),
            writer: new RecordCodeAssignmentWriter(
                Sender(), new Tasks.InlinePlatformTransactionExecutor(), Mock.Of<ITransactionalAuditRefusalWriter>(),
                Mock.Of<Diten.Platform.Domain.Repositories.ITenantRegistryRepository>(), Mock.Of<Diten.Platform.Domain.Repositories.IRecordCodeClaimRepository>()),
            auditWriter: Mock.Of<ITransactionalAuditOutboxWriter>());
    }

    // ── harness ─────────────────────────────────────────────────────────────────────────────────────────────

    private static (int, string?) Pair<T>(Response<T> response) => (response.StatusCode, response.ReasonCode);

    private InProcessRecordCodeAssignments Port(
        Guid? tokenTenant = null, Guid? user = null, string? actorType = "tenant_user", IActorPermissionContext? permissions = null)
    {
        var correlation = new Mock<ICorrelationContext>();
        correlation.SetupGet(c => c.CorrelationId).Returns("corr-d3");
        return new InProcessRecordCodeAssignments(
            Sender(),
            TenantContext(Tenant),
            new FakeAuthorization(tokenTenant ?? Tenant, user ?? User, actorType),
            permissions ?? new FakePermissions(_ => true),
            correlation.Object);
    }

    private ISender Sender()
    {
        var sender = new Mock<ISender>();
        Answer<RecordCodePreviewResult>(sender);
        Answer<RecordCodeClaimResult>(sender);
        Answer<RecordCodeChangeResult>(sender);
        Answer<RecordCodeLockResult>(sender);
        Answer<IReadOnlyList<RecordCodeHistoryEntry>>(sender);
        return sender.Object;
    }

    private void Answer<T>(Mock<ISender> sender) =>
        sender.Setup(s => s.Send(It.IsAny<IRequest<Response<T>>>(), It.IsAny<CancellationToken>()))
            .Callback((IRequest<Response<T>> request, CancellationToken _) => _sent.Add(request))
            .ReturnsAsync(Response<T>.Fail("recorded (test)", 418, "TEST_RECORDED"));

    private static TenantContext TenantContext(Guid tenant)
    {
        var context = new TenantContext();
        context.SetTenant(tenant);
        return context;
    }

    private sealed class FakePermissions(Func<string?, bool> has) : IActorPermissionContext
    {
        public bool IsPlatformActor => false;

        public bool Has(string? permissionKey) => has(permissionKey);
    }

    private sealed class FakeAuthorization(Guid tenant, Guid user, string? actorType) : ITenantAuthorizationContext
    {
        public Guid TenantId => tenant;
        public Guid UserId => user;
        public string? ActorType => actorType;
        public bool IsAuthenticated => true;
        public bool IsPlatformAdmin => false;
        public IReadOnlyList<string> PermissionKeys => [];
        public IReadOnlyList<Guid> RoleIds => [];
        public IReadOnlyList<string> RoleNames => [];
        public IReadOnlyList<Guid> OrgUnitIds => [];
        public IReadOnlyList<Guid> PositionIds => [];
        public Guid? LegalEntityId => null;
        public string? Country => null;
        public IReadOnlyList<Guid> ManagerChain => [];
        public Task InitializeAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
    }
}
