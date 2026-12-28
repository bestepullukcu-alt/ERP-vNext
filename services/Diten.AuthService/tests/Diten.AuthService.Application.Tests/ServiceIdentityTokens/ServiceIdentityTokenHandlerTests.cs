using Diten.AuthService.Application.Common;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Application.Features.ServiceIdentityTokens.Commands;
using Diten.AuthService.Application.Features.ServiceIdentityTokens.Handlers.CommandHandlers;
using Diten.AuthService.Domain.Entities;
using Diten.AuthService.Domain.Repositories;
using Diten.AuthService.Infrastructure.Services;
using Diten.AuthService.Application.Features.ServiceIdentityTokens;
using Xunit;

namespace Diten.AuthService.Application.Tests.ServiceIdentityTokens;

public sealed class ServiceIdentityTokenHandlerTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public async Task Legacy_missing_or_empty_purpose_remains_audit_only(string? legacyPurpose)
    {
        var verifier = new ServiceClientCredentialVerifier();
        var identity = Identity(verifier, "Diten.MDM", legacyPurpose);
        var grants = new GrantRepository(true);
        var handler = Handler(identity, grants, verifier);
        var tenantId = Guid.NewGuid();

        var response = await handler.Handle(new IssueServiceIdentityTokenCommand(
            "mdm", "secret", tenantId, "TRUSTED_AUDIT_SOURCE_INGEST"), CancellationToken.None);

        Assert.True(response.IsSuccessful);
        Assert.Equal(tenantId, grants.TenantId);
        Assert.Equal(identity.Id, grants.ClientId);
        Assert.Equal("TRUSTED_AUDIT_SOURCE_INGEST", grants.Audience);
    }

    [Fact]
    public async Task Same_identity_cannot_issue_both_audiences_even_when_grant_exists()
    {
        var verifier = new ServiceClientCredentialVerifier();
        var auditIdentity = Identity(verifier, "Diten.MDM");
        var workflowIdentity = Identity(verifier, "Diten.MDM", ServiceIdentityTokenAudiencePolicy.TrustedWorkflowConsumer);

        var workflowFromAudit = await Handler(auditIdentity, new GrantRepository(true), verifier).Handle(
            new IssueServiceIdentityTokenCommand("mdm", "secret", Guid.NewGuid(), ServiceIdentityTokenAudiencePolicy.TrustedWorkflowConsumer),
            CancellationToken.None);
        var auditFromWorkflow = await Handler(workflowIdentity, new GrantRepository(true), verifier).Handle(
            new IssueServiceIdentityTokenCommand("mdm", "secret", Guid.NewGuid(), ServiceIdentityTokenAudiencePolicy.TrustedAuditSourceIngest),
            CancellationToken.None);

        Assert.Equal(403, workflowFromAudit.StatusCode);
        Assert.Equal(403, auditFromWorkflow.StatusCode);
    }

    [Theory]
    [InlineData(" ")]
    [InlineData("OTHER_AUDIENCE")]
    [InlineData("trusted_workflow_consumer")]
    public async Task Malformed_persisted_identity_purpose_is_state_conflict(string purpose)
    {
        var verifier = new ServiceClientCredentialVerifier();
        var response = await Handler(Identity(verifier, "Diten.MDM", purpose), new GrantRepository(true), verifier).Handle(
            new IssueServiceIdentityTokenCommand("mdm", "secret", Guid.NewGuid(), ServiceIdentityTokenAudiencePolicy.TrustedAuditSourceIngest),
            CancellationToken.None);

        Assert.Equal(409, response.StatusCode);
    }

    [Fact]
    public async Task Dedicated_workflow_client_with_enabled_exact_grant_succeeds()
    {
        var verifier = new ServiceClientCredentialVerifier();
        var identity = Identity(verifier, "Diten.MDM", ServiceIdentityTokenAudiencePolicy.TrustedWorkflowConsumer);
        var grants = new GrantRepository(true);
        var handler = Handler(identity, grants, verifier);
        var tenantId = Guid.NewGuid();

        var response = await handler.Handle(new IssueServiceIdentityTokenCommand(
            "mdm", "secret", tenantId, ServiceIdentityTokenAudiencePolicy.TrustedWorkflowConsumer), CancellationToken.None);

        Assert.True(response.IsSuccessful);
        Assert.Equal(tenantId, grants.TenantId);
        Assert.Equal(identity.Id, grants.ClientId);
        Assert.Equal(ServiceIdentityTokenAudiencePolicy.TrustedWorkflowConsumer, grants.Audience);
    }

    [Fact]
    public async Task Dedicated_reference_data_client_with_enabled_exact_grant_succeeds()
    {
        var verifier = new ServiceClientCredentialVerifier();
        var identity = Identity(verifier, "Diten.MDM", ServiceIdentityTokenAudiencePolicy.TrustedReferenceDataConsumer);
        var grants = new GrantRepository(true);
        var tenantId = Guid.NewGuid();

        var response = await Handler(identity, grants, verifier).Handle(new IssueServiceIdentityTokenCommand(
            "mdm", "secret", tenantId, ServiceIdentityTokenAudiencePolicy.TrustedReferenceDataConsumer), CancellationToken.None);

        Assert.True(response.IsSuccessful);
        Assert.Equal(tenantId, grants.TenantId);
        Assert.Equal(identity.Id, grants.ClientId);
        Assert.Equal(ServiceIdentityTokenAudiencePolicy.TrustedReferenceDataConsumer, grants.Audience);
    }

    [Theory]
    [InlineData("TRUSTED_AUDIT_SOURCE_INGEST")]
    [InlineData("TRUSTED_WORKFLOW_CONSUMER")]
    public async Task Dedicated_reference_data_identity_cannot_issue_other_purposes(string audience)
    {
        var verifier = new ServiceClientCredentialVerifier();
        var identity = Identity(verifier, "Diten.MDM", ServiceIdentityTokenAudiencePolicy.TrustedReferenceDataConsumer);

        var response = await Handler(identity, new GrantRepository(true), verifier).Handle(
            new IssueServiceIdentityTokenCommand("mdm", "secret", Guid.NewGuid(), audience), CancellationToken.None);

        Assert.Equal(403, response.StatusCode);
    }

    [Fact]
    public async Task Dedicated_reference_data_identity_with_wrong_credential_is_unauthorized()
    {
        var verifier = new ServiceClientCredentialVerifier();
        var identity = Identity(verifier, "Diten.MDM", ServiceIdentityTokenAudiencePolicy.TrustedReferenceDataConsumer);

        var response = await Handler(identity, new GrantRepository(true), verifier).Handle(
            new IssueServiceIdentityTokenCommand(
                "mdm", "wrong", Guid.NewGuid(), ServiceIdentityTokenAudiencePolicy.TrustedReferenceDataConsumer),
            CancellationToken.None);

        Assert.Equal(401, response.StatusCode);
    }

    [Fact]
    public async Task Dedicated_reference_data_identity_without_enabled_grant_is_forbidden()
    {
        var verifier = new ServiceClientCredentialVerifier();
        var identity = Identity(verifier, "Diten.MDM", ServiceIdentityTokenAudiencePolicy.TrustedReferenceDataConsumer);

        var response = await Handler(identity, new GrantRepository(false), verifier).Handle(
            new IssueServiceIdentityTokenCommand(
                "mdm", "secret", Guid.NewGuid(), ServiceIdentityTokenAudiencePolicy.TrustedReferenceDataConsumer),
            CancellationToken.None);

        Assert.Equal(403, response.StatusCode);
    }

    [Theory]
    [InlineData("Other.Service", "TRUSTED_AUDIT_SOURCE_INGEST")]
    [InlineData("Other.Service", "TRUSTED_WORKFLOW_CONSUMER")]
    [InlineData("Other.Service", "TRUSTED_REFERENCE_DATA_CONSUMER")]
    [InlineData("Diten.MDM", "OTHER_AUDIENCE")]
    // MOD-0033-FU03 DL-1 AC-4: the new clients never get an existing audience; Diten.MDM never gets the new one.
    [InlineData("Diten.Manufacturing", "TRUSTED_AUDIT_SOURCE_INGEST")]
    [InlineData("Diten.Manufacturing", "TRUSTED_WORKFLOW_CONSUMER")]
    [InlineData("Diten.Manufacturing", "TRUSTED_REFERENCE_DATA_CONSUMER")]
    [InlineData("Diten.SupplyChain", "TRUSTED_AUDIT_SOURCE_INGEST")]
    [InlineData("Diten.SupplyChain", "TRUSTED_WORKFLOW_CONSUMER")]
    [InlineData("Diten.SupplyChain", "TRUSTED_REFERENCE_DATA_CONSUMER")]
    [InlineData("Diten.GOAL", "TRUSTED_AUDIT_SOURCE_INGEST")]
    [InlineData("Diten.GOAL", "TRUSTED_WORKFLOW_CONSUMER")]
    [InlineData("Diten.GOAL", "TRUSTED_REFERENCE_DATA_CONSUMER")]
    [InlineData("Diten.MDM", "TRUSTED_MDM_REFERENCE_CONSUMER")]
    [InlineData("Diten.Procurement", "TRUSTED_MDM_REFERENCE_CONSUMER")]
    [InlineData("Other.Service", "TRUSTED_MDM_REFERENCE_CONSUMER")]
    public async Task Wrong_service_or_audience_is_forbidden_even_if_grant_exists(string service, string audience)
    {
        var verifier = new ServiceClientCredentialVerifier();
        var response = await Handler(Identity(verifier, service), new GrantRepository(true), verifier).Handle(
            new IssueServiceIdentityTokenCommand("mdm", "secret", Guid.NewGuid(), audience), CancellationToken.None);
        Assert.Equal(403, response.StatusCode);
    }

    [Fact]
    public async Task Unknown_client_performs_dummy_work_and_returns_401()
    {
        var verifier = new SpyVerifier();
        var response = await Handler(null, new GrantRepository(true), verifier).Handle(
            new IssueServiceIdentityTokenCommand("missing", "secret", Guid.NewGuid(), "TRUSTED_AUDIT_SOURCE_INGEST"),
            CancellationToken.None);
        Assert.Equal(401, response.StatusCode);
        Assert.Equal(1, verifier.UnknownCalls);
    }

    [Fact]
    public async Task Disabled_grant_is_forbidden()
    {
        var verifier = new ServiceClientCredentialVerifier();
        var response = await Handler(Identity(verifier, "Diten.MDM"), new GrantRepository(false), verifier).Handle(
            new IssueServiceIdentityTokenCommand("mdm", "secret", Guid.NewGuid(), "TRUSTED_AUDIT_SOURCE_INGEST"),
            CancellationToken.None);
        Assert.Equal(403, response.StatusCode);
    }

    [Fact]
    public async Task Missing_credential_version_is_state_conflict()
    {
        var verifier = new ServiceClientCredentialVerifier();
        var identity = Identity(verifier, "Diten.MDM");
        identity.ActiveCredentialVersion = string.Empty;
        var response = await Handler(identity, new GrantRepository(true), verifier).Handle(
            new IssueServiceIdentityTokenCommand("mdm", "secret", Guid.NewGuid(), "TRUSTED_AUDIT_SOURCE_INGEST"),
            CancellationToken.None);
        Assert.Equal(409, response.StatusCode);
    }

    [Fact]
    public async Task Partial_previous_state_is_409_only_after_valid_active_authentication()
    {
        var verifier = new ServiceClientCredentialVerifier();
        var identity = Identity(verifier, "Diten.MDM");
        identity.PreviousCredentialHash = verifier.Hash("previous");
        var handler = Handler(identity, new GrantRepository(true), verifier);

        var authenticated = await handler.Handle(new IssueServiceIdentityTokenCommand(
            "mdm", "secret", Guid.NewGuid(), "TRUSTED_AUDIT_SOURCE_INGEST"), CancellationToken.None);
        var unauthenticated = await handler.Handle(new IssueServiceIdentityTokenCommand(
            "mdm", "wrong", Guid.NewGuid(), "TRUSTED_AUDIT_SOURCE_INGEST"), CancellationToken.None);

        Assert.Equal(409, authenticated.StatusCode);
        Assert.Equal(401, unauthenticated.StatusCode);
    }

    [Fact]
    public async Task Wrong_credential_is_unauthorized()
    {
        var verifier = new ServiceClientCredentialVerifier();
        var response = await Handler(Identity(verifier, "Diten.MDM"), new GrantRepository(true), verifier).Handle(
            new IssueServiceIdentityTokenCommand("mdm", "wrong", Guid.NewGuid(), "TRUSTED_AUDIT_SOURCE_INGEST"),
            CancellationToken.None);
        Assert.Equal(401, response.StatusCode);
    }

    [Fact]
    public async Task Issuer_configuration_failure_maps_to_503()
    {
        var verifier = new ServiceClientCredentialVerifier();
        var handler = Handler(Identity(verifier, "Diten.MDM"), new GrantRepository(true), verifier, new ThrowingIssuer());
        var response = await handler.Handle(new IssueServiceIdentityTokenCommand(
            "mdm", "secret", Guid.NewGuid(), "TRUSTED_AUDIT_SOURCE_INGEST"), CancellationToken.None);
        Assert.Equal(503, response.StatusCode);
    }

    [Fact]
    public async Task Internal_two_second_budget_maps_to_504()
    {
        var handler = new IssueServiceIdentityTokenHandler(
            new BlockingIdentityRepository(), new GrantRepository(true), new SpyVerifier(), new StubIssuer(), new RecordingAudit(), TimeProvider.System);
        var response = await handler.Handle(new IssueServiceIdentityTokenCommand(
            "mdm", "secret", Guid.NewGuid(), "TRUSTED_AUDIT_SOURCE_INGEST"), CancellationToken.None);
        Assert.Equal(504, response.StatusCode);
    }

    [Fact]
    public async Task Caller_cancellation_propagates_from_handler()
    {
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        var handler = new IssueServiceIdentityTokenHandler(
            new BlockingIdentityRepository(), new GrantRepository(true), new SpyVerifier(), new StubIssuer(), new RecordingAudit(), TimeProvider.System);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => handler.Handle(new IssueServiceIdentityTokenCommand(
            "mdm", "secret", Guid.NewGuid(), "TRUSTED_AUDIT_SOURCE_INGEST"), cancellation.Token));
    }

    [Fact]
    public async Task Repository_unavailable_maps_narrowly_to_503()
    {
        var handler = new IssueServiceIdentityTokenHandler(
            new UnavailableIdentityRepository(), new GrantRepository(true), new SpyVerifier(), new StubIssuer(), new RecordingAudit(), TimeProvider.System);
        var response = await handler.Handle(new IssueServiceIdentityTokenCommand(
            "mdm", "secret", Guid.NewGuid(), "TRUSTED_AUDIT_SOURCE_INGEST"), CancellationToken.None);
        Assert.Equal(503, response.StatusCode);
    }

    private static IssueServiceIdentityTokenHandler Handler(
        ServiceClientIdentity? identity,
        IServiceClientTenantGrantRepository grants,
        IServiceClientCredentialVerifier verifier,
        IServiceIdentityTokenIssuer? issuer = null,
        IAuthAuditService? audit = null,
        TimeProvider? clock = null) =>
        new(new IdentityRepository(identity), grants, verifier, issuer ?? new StubIssuer(), audit ?? new RecordingAudit(),
            clock ?? TimeProvider.System);

    private static ServiceClientIdentity Identity(
        ServiceClientCredentialVerifier verifier,
        string service,
        string? allowedAudience = null) => new()
    {
        ClientCode = "mdm",
        ServiceName = service,
        AllowedAudience = allowedAudience,
        ActiveCredentialHash = verifier.Hash("secret"),
        ActiveCredentialVersion = "v1"
    };

    private sealed class IdentityRepository(ServiceClientIdentity? value) : IServiceClientIdentityRepository
    {
        public Task<ServiceClientIdentity?> GetByClientCodeAsync(string clientCode, CancellationToken ct) => Task.FromResult(value);
    }

    private sealed class GrantRepository(bool granted) : IServiceClientTenantGrantRepository
    {
        public Guid TenantId { get; private set; }
        public Guid ClientId { get; private set; }
        public string? Audience { get; private set; }
        public Task<bool> HasEnabledGrantAsync(Guid tenantId, Guid serviceClientIdentityId, string audience, CancellationToken ct)
        {
            TenantId = tenantId; ClientId = serviceClientIdentityId; Audience = audience;
            return Task.FromResult(granted);
        }
    }

    private sealed class StubIssuer : IServiceIdentityTokenIssuer
    {
        public ServiceIdentityTokenIssue Issue(Guid clientId, string serviceName, Guid tenantId, string audience) =>
            new("token", DateTimeOffset.UtcNow.AddMinutes(5), 300);
    }

    private sealed class ThrowingIssuer : IServiceIdentityTokenIssuer
    {
        public ServiceIdentityTokenIssue Issue(Guid clientId, string serviceName, Guid tenantId, string audience) =>
            throw new InvalidOperationException("invalid test configuration");
    }

    private sealed class BlockingIdentityRepository : IServiceClientIdentityRepository
    {
        public async Task<ServiceClientIdentity?> GetByClientCodeAsync(string clientCode, CancellationToken ct)
        {
            await Task.Delay(Timeout.InfiniteTimeSpan, ct);
            return null;
        }
    }

    private sealed class UnavailableIdentityRepository : IServiceClientIdentityRepository
    {
        public Task<ServiceClientIdentity?> GetByClientCodeAsync(string clientCode, CancellationToken ct) =>
            throw new ServiceIdentityPersistenceUnavailableException(new IOException("unavailable"));
    }

    private sealed class SpyVerifier : IServiceClientCredentialVerifier
    {
        public int UnknownCalls { get; private set; }
        public bool Verify(ServiceClientIdentity identity, string presentedSecret, DateTimeOffset nowUtc) => false;
        public bool IsStateCoherent(ServiceClientIdentity identity) => true;
        public void PerformUnknownClientWork(string presentedSecret) => UnknownCalls++;
        public string Hash(string secret) => string.Empty;
    }

    // WP-GP-AUDIT-TRAIL-01 D3 — the security event of a token request (ServiceIdentityTokenAudit).

    [Fact]
    public async Task An_issued_token_writes_one_security_row_with_the_key_and_no_secret_or_token()
    {
        var verifier = new ServiceClientCredentialVerifier();
        var audit = new RecordingAudit();
        var tenantId = Guid.NewGuid();
        var clock = new FixedClock(new DateTimeOffset(2026, 10, 3, 9, 0, 0, TimeSpan.Zero));

        var response = await Handler(Identity(verifier, "Diten.MDM"), new GrantRepository(true), verifier, new DistinctIssuer(), audit, clock)
            .Handle(new IssueServiceIdentityTokenCommand("mdm", "secret", tenantId, "TRUSTED_AUDIT_SOURCE_INGEST"), CancellationToken.None);

        Assert.True(response.IsSuccessful);
        var row = Assert.Single(audit.Rows.Values);
        // First: whatever else is wrong with the row, a secret or a token in it is the failure to report.
        AssertCarriesNoSecret(row, "secret", response.Data!.AccessToken, verifier.Hash("secret"));
        Assert.Equal(ServiceIdentityTokenAudit.IssuedEvent, row.EventName);
        Assert.Null(row.UserId);
        Assert.Equal(tenantId, row.TenantId);
        Assert.Equal(ServiceIdentityTokenAudit.IssuedAuditId("mdm", tenantId, "TRUSTED_AUDIT_SOURCE_INGEST", new DateOnly(2026, 10, 3)), row.Id);
        Assert.Contains("\"clientCode\":\"mdm\"", row.Metadata, StringComparison.Ordinal);
        Assert.Contains("\"dayUtc\":\"2026-10-03\"", row.Metadata, StringComparison.Ordinal);
        Assert.Contains("\"audience\":\"TRUSTED_AUDIT_SOURCE_INGEST\"", row.Metadata, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_second_token_the_same_day_adds_no_row_but_the_next_day_and_another_tenant_do()
    {
        var verifier = new ServiceClientCredentialVerifier();
        var audit = new RecordingAudit();
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();
        var clock = new FixedClock(new DateTimeOffset(2026, 10, 3, 0, 0, 1, TimeSpan.Zero));
        var handler = Handler(Identity(verifier, "Diten.MDM"), new GrantRepository(true), verifier, audit: audit, clock: clock);
        Task<Response<ServiceIdentityTokenResponse>> Issue(Guid tenant) => handler.Handle(
            new IssueServiceIdentityTokenCommand("mdm", "secret", tenant, "TRUSTED_AUDIT_SOURCE_INGEST"), CancellationToken.None);

        Assert.True((await Issue(tenantA)).IsSuccessful);
        clock.Now = clock.Now.AddHours(23).AddMinutes(59);
        Assert.True((await Issue(tenantA)).IsSuccessful);
        Assert.Single(audit.Rows);
        Assert.Equal(2, audit.Attempts);

        Assert.True((await Issue(tenantB)).IsSuccessful);
        Assert.Equal(2, audit.Rows.Count);
        Assert.Contains(audit.Rows.Values, row => row.TenantId == tenantB);

        clock.Now = clock.Now.AddMinutes(1);
        Assert.True((await Issue(tenantA)).IsSuccessful);
        Assert.Equal(3, audit.Rows.Count);
    }

    [Fact]
    public async Task A_refusal_writes_a_coded_row_once_a_day_and_its_answer_is_unchanged()
    {
        var verifier = new ServiceClientCredentialVerifier();
        var audit = new RecordingAudit();
        var tenantId = Guid.NewGuid();
        var handler = Handler(Identity(verifier, "Diten.MDM"), new GrantRepository(false), verifier, audit: audit);

        var first = await handler.Handle(new IssueServiceIdentityTokenCommand("mdm", "secret", tenantId, "TRUSTED_AUDIT_SOURCE_INGEST"), CancellationToken.None);
        var second = await handler.Handle(new IssueServiceIdentityTokenCommand("mdm", "secret", tenantId, "TRUSTED_AUDIT_SOURCE_INGEST"), CancellationToken.None);
        var wrong = await handler.Handle(new IssueServiceIdentityTokenCommand("mdm", "wrong-secret", tenantId, "TRUSTED_AUDIT_SOURCE_INGEST"), CancellationToken.None);

        Assert.Equal(403, first.StatusCode);
        Assert.Equal(403, second.StatusCode);
        Assert.Equal(401, wrong.StatusCode);
        Assert.Equal(2, audit.Rows.Count);
        Assert.All(audit.Rows.Values, row => Assert.Equal(ServiceIdentityTokenAudit.DeniedEvent, row.EventName));
        Assert.Contains(audit.Rows.Values, row => row.Metadata.Contains($"\"result\":\"{ServiceIdentityTokenAudit.Results.TenantGrantMissing}\"", StringComparison.Ordinal));
        Assert.Contains(audit.Rows.Values, row => row.Metadata.Contains($"\"result\":\"{ServiceIdentityTokenAudit.Results.InvalidCredential}\"", StringComparison.Ordinal));
        Assert.All(audit.Rows.Values, row => AssertCarriesNoSecret(row, "secret", "wrong-secret", verifier.Hash("secret")));
    }

    [Fact]
    public async Task An_unknown_client_is_recorded_as_such()
    {
        var audit = new RecordingAudit();
        var response = await Handler(null, new GrantRepository(true), new SpyVerifier(), audit: audit).Handle(
            new IssueServiceIdentityTokenCommand("missing", "secret", Guid.NewGuid(), "TRUSTED_AUDIT_SOURCE_INGEST"), CancellationToken.None);

        Assert.Equal(401, response.StatusCode);
        var row = Assert.Single(audit.Rows.Values);
        Assert.Contains($"\"result\":\"{ServiceIdentityTokenAudit.Results.UnknownClient}\"", row.Metadata, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Fifty_invented_client_codes_in_a_day_leave_one_row_and_none_of_the_codes()
    {
        var audit = new RecordingAudit();
        var tenantId = Guid.NewGuid();
        var handler = Handler(null, new GrantRepository(true), new SpyVerifier(), audit: audit);
        var codes = Enumerable.Range(0, 50).Select(_ => "invented-" + Guid.NewGuid().ToString("N")).ToList();

        foreach (var code in codes)
            Assert.Equal(401, (await handler.Handle(
                new IssueServiceIdentityTokenCommand(code, "secret", tenantId, "TRUSTED_AUDIT_SOURCE_INGEST"), CancellationToken.None)).StatusCode);

        var row = Assert.Single(audit.Rows.Values);
        Assert.Equal(50, audit.Attempts);
        Assert.Contains($"\"clientCode\":\"{ServiceIdentityTokenAudit.UnknownClientCode}\"",
            System.Text.RegularExpressions.Regex.Unescape(row.Metadata), StringComparison.Ordinal);
        Assert.All(codes, code => Assert.DoesNotContain(code, row.Metadata, StringComparison.Ordinal));
    }

    [Fact]
    public async Task When_the_log_cannot_be_written_no_token_is_handed_out()
    {
        var verifier = new ServiceClientCredentialVerifier();
        var response = await Handler(Identity(verifier, "Diten.MDM"), new GrantRepository(true), verifier, audit: new FailingAudit())
            .Handle(new IssueServiceIdentityTokenCommand("mdm", "secret", Guid.NewGuid(), "TRUSTED_AUDIT_SOURCE_INGEST"), CancellationToken.None);

        Assert.False(response.IsSuccessful);
        Assert.Null(response.Data);
        Assert.Equal(503, response.StatusCode);
        Assert.Contains(response.ErrorCodes, error => error.Code == IssueServiceIdentityTokenHandler.AuditUnavailableCode);
    }

    [Fact]
    public async Task When_the_log_cannot_be_written_a_refusal_keeps_its_answer()
    {
        var verifier = new ServiceClientCredentialVerifier();
        var response = await Handler(Identity(verifier, "Diten.MDM"), new GrantRepository(false), verifier, audit: new FailingAudit())
            .Handle(new IssueServiceIdentityTokenCommand("mdm", "secret", Guid.NewGuid(), "TRUSTED_AUDIT_SOURCE_INGEST"), CancellationToken.None);

        Assert.Equal(403, response.StatusCode);
    }

    private static void AssertCarriesNoSecret(AuditRow row, params string[] secrets)
    {
        var all = string.Join("|", row.EventName, row.Metadata, row.TenantId, row.UserId, row.Id);
        foreach (var secret in secrets.Where(value => !string.IsNullOrEmpty(value)))
            Assert.DoesNotContain(secret, all, StringComparison.Ordinal);
    }

    private sealed record AuditRow(Guid Id, string EventName, Guid? UserId, Guid TenantId, string Metadata);

    /// <summary>The create-if-absent contract of <see cref="IAuthAuditService.WriteOnceAsync"/>, in memory; the real
    /// writer's honouring of it is proven against an owned mongod in the registry test project.</summary>
    private sealed class RecordingAudit : IAuthAuditService
    {
        public Dictionary<Guid, AuditRow> Rows { get; } = [];
        public int Attempts { get; private set; }
        public Task WriteEmptyRoleLoginAsync(Guid userId, Guid tenantId, string email, CancellationToken ct = default) => throw new NotSupportedException();
        public Task WriteAsync(string eventName, Guid? userId, Guid tenantId, string metadata, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<bool> WriteOnceAsync(Guid auditId, string eventName, Guid? userId, Guid tenantId, string metadata, CancellationToken ct = default)
        {
            Attempts++;
            return Task.FromResult(Rows.TryAdd(auditId, new AuditRow(auditId, eventName, userId, tenantId, metadata)));
        }
    }

    private sealed class FailingAudit : IAuthAuditService
    {
        public Task WriteEmptyRoleLoginAsync(Guid userId, Guid tenantId, string email, CancellationToken ct = default) => throw new IOException("log down");
        public Task WriteAsync(string eventName, Guid? userId, Guid tenantId, string metadata, CancellationToken ct = default) => throw new IOException("log down");
        public Task<bool> WriteOnceAsync(Guid auditId, string eventName, Guid? userId, Guid tenantId, string metadata, CancellationToken ct = default) =>
            throw new IOException("log down");
    }

    /// <summary>A token no row could contain by accident ("token" itself is in the event name).</summary>
    private sealed class DistinctIssuer : IServiceIdentityTokenIssuer
    {
        public ServiceIdentityTokenIssue Issue(Guid clientId, string serviceName, Guid tenantId, string audience) =>
            new("eyJ" + Guid.NewGuid().ToString("N"), DateTimeOffset.UtcNow.AddMinutes(5), 300);
    }

    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public DateTimeOffset Now { get; set; } = now;
        public override DateTimeOffset GetUtcNow() => Now;
    }

    // ── MOD-0033-FU03 DL-1 — TRUSTED_MDM_REFERENCE_CONSUMER for svc-manufacturing, svc-supplychain, svc-goal ─────────

    private const string MdmReference = "TRUSTED_MDM_REFERENCE_CONSUMER";

    [Theory]
    [InlineData("svc-manufacturing", "Diten.Manufacturing")]
    [InlineData("svc-supplychain", "Diten.SupplyChain")]
    [InlineData("svc-goal", "Diten.GOAL")]
    public async Task New_reference_client_with_enabled_exact_grant_succeeds_and_is_audited_under_its_code(
        string clientCode, string service)
    {
        var verifier = new ServiceClientCredentialVerifier();
        var identity = NewClient(verifier, clientCode, service, MdmReference);
        var grants = new GrantRepository(true);
        var audit = new RecordingAudit();
        var tenantId = Guid.NewGuid();

        var response = await Handler(identity, grants, verifier, new DistinctIssuer(), audit).Handle(
            new IssueServiceIdentityTokenCommand(clientCode, "secret", tenantId, MdmReference), CancellationToken.None);

        Assert.True(response.IsSuccessful);
        Assert.Equal((tenantId, identity.Id, MdmReference), (grants.TenantId, grants.ClientId, grants.Audience!));
        var row = Assert.Single(audit.Rows.Values);
        AssertCarriesNoSecret(row, "secret", response.Data!.AccessToken, verifier.Hash("secret"));
        Assert.Equal(ServiceIdentityTokenAudit.IssuedEvent, row.EventName);
        Assert.Contains($"\"clientCode\":\"{clientCode}\"", row.Metadata, StringComparison.Ordinal);
        Assert.Contains($"\"audience\":\"{MdmReference}\"", row.Metadata, StringComparison.Ordinal);
    }

    // AC-4: a new-client identity that somehow carries an existing audience (wrong purpose) is refused at the pair table,
    // and Diten.MDM holding the new audience is refused likewise — each with a matching grant row present.
    [Theory]
    [InlineData("svc-manufacturing", "Diten.Manufacturing", "TRUSTED_AUDIT_SOURCE_INGEST")]
    [InlineData("svc-manufacturing", "Diten.Manufacturing", "TRUSTED_WORKFLOW_CONSUMER")]
    [InlineData("svc-supplychain", "Diten.SupplyChain", "TRUSTED_REFERENCE_DATA_CONSUMER")]
    [InlineData("svc-goal", "Diten.GOAL", "TRUSTED_WORKFLOW_CONSUMER")]
    [InlineData("mdm", "Diten.MDM", "TRUSTED_MDM_REFERENCE_CONSUMER")]
    public async Task Wrong_purpose_identity_asking_its_own_audience_is_audience_not_permitted(
        string clientCode, string service, string audience)
    {
        var verifier = new ServiceClientCredentialVerifier();
        var audit = new RecordingAudit();

        var response = await Handler(NewClient(verifier, clientCode, service, audience), new GrantRepository(true), verifier, audit: audit)
            .Handle(new IssueServiceIdentityTokenCommand(clientCode, "secret", Guid.NewGuid(), audience), CancellationToken.None);

        AssertAudienceNotPermitted(response, audit);
    }

    // AC-4: the identity's own audience differs from the request although the requested pair is in the table.
    [Theory]
    [InlineData("TRUSTED_AUDIT_SOURCE_INGEST")]
    [InlineData("TRUSTED_WORKFLOW_CONSUMER")]
    [InlineData("TRUSTED_REFERENCE_DATA_CONSUMER")]
    public async Task New_client_identity_whose_audience_differs_from_the_request_is_audience_not_permitted(string persisted)
    {
        var verifier = new ServiceClientCredentialVerifier();
        var audit = new RecordingAudit();
        var identity = NewClient(verifier, "svc-manufacturing", "Diten.Manufacturing", persisted);

        var response = await Handler(identity, new GrantRepository(true), verifier, audit: audit).Handle(
            new IssueServiceIdentityTokenCommand("svc-manufacturing", "secret", Guid.NewGuid(), MdmReference), CancellationToken.None);

        AssertAudienceNotPermitted(response, audit);
    }

    // AC-5: a persisted new-client identity with no audience value resolves to the audit audience, not to the new one.
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public async Task New_client_identity_with_empty_audience_cannot_get_the_new_audience(string? persisted)
    {
        var verifier = new ServiceClientCredentialVerifier();
        var audit = new RecordingAudit();
        var identity = NewClient(verifier, "svc-manufacturing", "Diten.Manufacturing", persisted);

        var response = await Handler(identity, new GrantRepository(true), verifier, audit: audit).Handle(
            new IssueServiceIdentityTokenCommand("svc-manufacturing", "secret", Guid.NewGuid(), MdmReference), CancellationToken.None);

        AssertAudienceNotPermitted(response, audit);
    }

    // AC-5: neither the empty-audience identity nor svc-manufacturing with its explicit audience gets the audit audience,
    // even with an enabled audit grant: the pair is not in the table.
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("TRUSTED_MDM_REFERENCE_CONSUMER")]
    public async Task Manufacturing_identity_cannot_get_the_audit_audience_even_with_an_audit_grant(string? persisted)
    {
        var verifier = new ServiceClientCredentialVerifier();
        var audit = new RecordingAudit();
        var identity = NewClient(verifier, "svc-manufacturing", "Diten.Manufacturing", persisted);

        var response = await Handler(identity, new GrantRepository(true), verifier, audit: audit).Handle(
            new IssueServiceIdentityTokenCommand("svc-manufacturing", "secret", Guid.NewGuid(), "TRUSTED_AUDIT_SOURCE_INGEST"),
            CancellationToken.None);

        AssertAudienceNotPermitted(response, audit);
    }

    // AC-3: a grant for tenant A does not issue for tenant B; no token, a coded denial row under tenant B.
    [Fact]
    public async Task New_client_granted_for_tenant_A_is_refused_for_tenant_B_with_a_denial_row()
    {
        var verifier = new ServiceClientCredentialVerifier();
        var audit = new RecordingAudit();
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();
        var identity = NewClient(verifier, "svc-supplychain", "Diten.SupplyChain", MdmReference);
        var grants = new ExactGrantRepository(tenantA, identity.Id, MdmReference);
        var handler = Handler(identity, grants, verifier, new DistinctIssuer(), audit);

        var forA = await handler.Handle(new IssueServiceIdentityTokenCommand("svc-supplychain", "secret", tenantA, MdmReference), CancellationToken.None);
        var forB = await handler.Handle(new IssueServiceIdentityTokenCommand("svc-supplychain", "secret", tenantB, MdmReference), CancellationToken.None);

        Assert.True(forA.IsSuccessful);
        Assert.Equal(403, forB.StatusCode);
        Assert.Null(forB.Data);
        Assert.Equal(["Service client is not granted for the requested tenant and audience."], forB.Errors);
        var denial = Assert.Single(audit.Rows.Values, row => row.EventName == ServiceIdentityTokenAudit.DeniedEvent);
        Assert.Equal(tenantB, denial.TenantId);
        Assert.Contains($"\"result\":\"{ServiceIdentityTokenAudit.Results.TenantGrantMissing}\"", denial.Metadata, StringComparison.Ordinal);
        Assert.Contains("\"clientCode\":\"svc-supplychain\"", denial.Metadata, StringComparison.Ordinal);
        Assert.Contains($"\"audience\":\"{MdmReference}\"", denial.Metadata, StringComparison.Ordinal);
    }

    // AC-7: unknown client, wrong secret, expired previous credential and revoked identity for a new client: 401 with
    // today's body; the unknown client is recorded under the fixed code, never the caller's text.
    [Fact]
    public async Task Unknown_new_client_code_is_401_and_audited_under_the_fixed_unknown_code()
    {
        var audit = new RecordingAudit();
        var response = await Handler(null, new GrantRepository(true), new SpyVerifier(), audit: audit).Handle(
            new IssueServiceIdentityTokenCommand("svc-manufacturing", "secret", Guid.NewGuid(), MdmReference), CancellationToken.None);

        AssertAuthenticationFailed(response);
        var row = Assert.Single(audit.Rows.Values);
        Assert.Contains($"\"result\":\"{ServiceIdentityTokenAudit.Results.UnknownClient}\"", row.Metadata, StringComparison.Ordinal);
        Assert.Contains($"\"clientCode\":\"{ServiceIdentityTokenAudit.UnknownClientCode}\"",
            System.Text.RegularExpressions.Regex.Unescape(row.Metadata), StringComparison.Ordinal);
        Assert.DoesNotContain("svc-manufacturing", row.Metadata, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("wrong-secret")]
    [InlineData("expired-previous")]
    [InlineData("revoked")]
    public async Task New_client_with_bad_credential_or_revoked_identity_is_401_with_todays_body(string fault)
    {
        var verifier = new ServiceClientCredentialVerifier();
        var audit = new RecordingAudit();
        var now = new DateTimeOffset(2026, 12, 4, 9, 0, 0, TimeSpan.Zero);
        var identity = NewClient(verifier, "svc-goal", "Diten.GOAL", MdmReference);
        var presented = "secret";
        switch (fault)
        {
            case "wrong-secret":
                presented = "wrong-secret";
                break;
            case "expired-previous":
                identity.PreviousCredentialHash = verifier.Hash("previous-secret");
                identity.PreviousCredentialVersion = "v0";
                identity.PreviousValidUntilUtc = now.AddSeconds(-1);
                presented = "previous-secret";
                break;
            case "revoked":
                identity.IsRevoked = true;
                break;
        }

        var response = await Handler(identity, new GrantRepository(true), verifier, audit: audit, clock: new FixedClock(now)).Handle(
            new IssueServiceIdentityTokenCommand("svc-goal", presented, Guid.NewGuid(), MdmReference), CancellationToken.None);

        AssertAuthenticationFailed(response);
        var row = Assert.Single(audit.Rows.Values);
        Assert.Equal(ServiceIdentityTokenAudit.DeniedEvent, row.EventName);
        Assert.Contains(fault == "revoked"
            ? $"\"result\":\"{ServiceIdentityTokenAudit.Results.ClientRevoked}\""
            : $"\"result\":\"{ServiceIdentityTokenAudit.Results.InvalidCredential}\"", row.Metadata, StringComparison.Ordinal);
        AssertCarriesNoSecret(row, presented, "secret", "previous-secret", verifier.Hash("secret"));
    }

    // AC-11: the leak path of a refusal is its audit row (the handler has no logger).
    [Fact]
    public async Task Denied_audit_row_carries_no_secret()
    {
        var verifier = new ServiceClientCredentialVerifier();
        var audit = new RecordingAudit();
        var secret = "fu03-denied-" + Guid.NewGuid().ToString("N");
        var identity = NewClient(verifier, "svc-manufacturing", "Diten.Manufacturing", MdmReference, secret);

        var response = await Handler(identity, new GrantRepository(false), verifier, audit: audit).Handle(
            new IssueServiceIdentityTokenCommand("svc-manufacturing", secret, Guid.NewGuid(), MdmReference), CancellationToken.None);

        Assert.Equal(403, response.StatusCode);
        var row = Assert.Single(audit.Rows.Values);
        AssertCarriesNoSecret(row, secret, identity.ActiveCredentialHash);
        Assert.All(response.Errors, error => Assert.DoesNotContain(secret, error, StringComparison.Ordinal));
        Assert.Contains("\"clientCode\":\"svc-manufacturing\"", row.Metadata, StringComparison.Ordinal);
    }

    // ── MOD-0033-FU04 DL-1 — TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER for svc-supplychain-supplier-eligibility only ────────

    private const string SupplierEligibility = "TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER";
    private const string EligibilityCode = "svc-supplychain-supplier-eligibility";

    // AC-2 (handler half): the one registered client of the new pair is issued and audited under its code, nothing secret.
    [Fact]
    public async Task Supplier_eligibility_client_with_enabled_exact_grant_succeeds_and_is_audited_under_its_code()
    {
        var verifier = new ServiceClientCredentialVerifier();
        var identity = NewClient(verifier, EligibilityCode, "Diten.SupplyChain", SupplierEligibility);
        var tenantA = Guid.NewGuid();
        var audit = new RecordingAudit();

        var response = await Handler(identity, new ExactGrantRepository(tenantA, identity.Id, SupplierEligibility), verifier,
            new DistinctIssuer(), audit).Handle(
            new IssueServiceIdentityTokenCommand(EligibilityCode, "secret", tenantA, SupplierEligibility), CancellationToken.None);

        Assert.True(response.IsSuccessful);
        Assert.Equal(ServiceClientIdentityIds.FromClientCode(EligibilityCode), identity.Id);
        var row = Assert.Single(audit.Rows.Values);
        AssertCarriesNoSecret(row, "secret", response.Data!.AccessToken, verifier.Hash("secret"));
        Assert.Equal(ServiceIdentityTokenAudit.IssuedEvent, row.EventName);
        Assert.Equal(tenantA, row.TenantId);
        Assert.Contains($"\"clientCode\":\"{EligibilityCode}\"", row.Metadata, StringComparison.Ordinal);
        Assert.Contains($"\"audience\":\"{SupplierEligibility}\"", row.Metadata, StringComparison.Ordinal);
    }

    // AC-4: the new identity asking any baseline audience — TRUSTED_MDM_REFERENCE_CONSUMER is an allowed pair for
    // Diten.SupplyChain — is refused, although a matching wrong-purpose grant row exists for exactly that request.
    [Theory]
    [InlineData("TRUSTED_MDM_REFERENCE_CONSUMER")]
    [InlineData("TRUSTED_AUDIT_SOURCE_INGEST")]
    [InlineData("TRUSTED_WORKFLOW_CONSUMER")]
    [InlineData("TRUSTED_REFERENCE_DATA_CONSUMER")]
    public async Task Supplier_eligibility_identity_asking_another_audience_is_audience_not_permitted_despite_a_matching_grant(
        string requested)
    {
        var verifier = new ServiceClientCredentialVerifier();
        var audit = new RecordingAudit();
        var tenantId = Guid.NewGuid();
        var identity = NewClient(verifier, EligibilityCode, "Diten.SupplyChain", SupplierEligibility);

        var response = await Handler(identity, new ExactGrantRepository(tenantId, identity.Id, requested), verifier, audit: audit)
            .Handle(new IssueServiceIdentityTokenCommand(EligibilityCode, "secret", tenantId, requested), CancellationToken.None);

        AssertAudienceNotPermitted(response, audit);
    }

    // AC-4: FU03's svc-supplychain (one service name, the other identity) asking the new audience is refused, although
    // (Diten.SupplyChain, new audience) is in the table and a new-audience grant row exists for it.
    [Fact]
    public async Task Mdm_reference_supply_chain_identity_asking_the_supplier_eligibility_audience_is_audience_not_permitted()
    {
        var verifier = new ServiceClientCredentialVerifier();
        var audit = new RecordingAudit();
        var tenantId = Guid.NewGuid();
        var identity = NewClient(verifier, "svc-supplychain", "Diten.SupplyChain", MdmReference);

        var response = await Handler(identity, new ExactGrantRepository(tenantId, identity.Id, SupplierEligibility), verifier, audit: audit)
            .Handle(new IssueServiceIdentityTokenCommand("svc-supplychain", "secret", tenantId, SupplierEligibility), CancellationToken.None);

        AssertAudienceNotPermitted(response, audit);
    }

    // AC-4: both identities of Diten.SupplyChain side by side, each with a grant for its own purpose AND one for the
    // other's: each gets only its own audience.
    [Fact]
    public async Task Two_supply_chain_identities_each_get_only_their_own_audience_when_crossed()
    {
        var verifier = new ServiceClientCredentialVerifier();
        var tenantId = Guid.NewGuid();
        var eligibility = NewClient(verifier, EligibilityCode, "Diten.SupplyChain", SupplierEligibility);
        var reference = NewClient(verifier, "svc-supplychain", "Diten.SupplyChain", MdmReference);
        var eligibilityHandler = Handler(eligibility, new GrantRepository(true), verifier);
        var referenceHandler = Handler(reference, new GrantRepository(true), verifier);

        var eligibilityOwn = await eligibilityHandler.Handle(
            new IssueServiceIdentityTokenCommand(EligibilityCode, "secret", tenantId, SupplierEligibility), CancellationToken.None);
        var eligibilityCrossed = await eligibilityHandler.Handle(
            new IssueServiceIdentityTokenCommand(EligibilityCode, "secret", tenantId, MdmReference), CancellationToken.None);
        var referenceOwn = await referenceHandler.Handle(
            new IssueServiceIdentityTokenCommand("svc-supplychain", "secret", tenantId, MdmReference), CancellationToken.None);
        var referenceCrossed = await referenceHandler.Handle(
            new IssueServiceIdentityTokenCommand("svc-supplychain", "secret", tenantId, SupplierEligibility), CancellationToken.None);

        Assert.True(eligibilityOwn.IsSuccessful);
        Assert.True(referenceOwn.IsSuccessful);
        Assert.Equal(403, eligibilityCrossed.StatusCode);
        Assert.Null(eligibilityCrossed.Data);
        Assert.Equal(403, referenceCrossed.StatusCode);
        Assert.Null(referenceCrossed.Data);
    }

    // AC-5: one direction. The receiver (Diten.Procurement), Diten.MDM, Diten.Manufacturing, Diten.GOAL and spelling
    // variants of Diten.SupplyChain, each holding the new audience with an active credential and an enabled grant: 403.
    [Theory]
    [InlineData("svc-procurement", "Diten.Procurement")]
    [InlineData("mdm", "Diten.MDM")]
    [InlineData("svc-manufacturing", "Diten.Manufacturing")]
    [InlineData("svc-goal", "Diten.GOAL")]
    [InlineData("svc-supplychain-service", "Diten.SupplyChainService")]
    [InlineData("svc-supplychain-lower", "diten.supplychain")]
    [InlineData("svc-supplychain-space", "Diten.SupplyChain ")]
    public async Task Other_service_identity_holding_the_supplier_eligibility_audience_is_audience_not_permitted(
        string clientCode, string service)
    {
        var verifier = new ServiceClientCredentialVerifier();
        var audit = new RecordingAudit();
        var tenantId = Guid.NewGuid();
        var identity = NewClient(verifier, clientCode, service, SupplierEligibility);

        var response = await Handler(identity, new ExactGrantRepository(tenantId, identity.Id, SupplierEligibility), verifier, audit: audit)
            .Handle(new IssueServiceIdentityTokenCommand(clientCode, "secret", tenantId, SupplierEligibility), CancellationToken.None);

        AssertAudienceNotPermitted(response, audit);
    }

    // AC-6: a persisted Diten.SupplyChain identity with no audience value resolves to the audit audience, never to the
    // new one, even with an enabled new-audience grant.
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public async Task Supply_chain_identity_with_empty_audience_cannot_get_the_supplier_eligibility_audience(string? persisted)
    {
        var verifier = new ServiceClientCredentialVerifier();
        var audit = new RecordingAudit();
        var tenantId = Guid.NewGuid();
        var identity = NewClient(verifier, EligibilityCode, "Diten.SupplyChain", persisted);

        var response = await Handler(identity, new ExactGrantRepository(tenantId, identity.Id, SupplierEligibility), verifier, audit: audit)
            .Handle(new IssueServiceIdentityTokenCommand(EligibilityCode, "secret", tenantId, SupplierEligibility), CancellationToken.None);

        AssertAudienceNotPermitted(response, audit);
    }

    // AC-10: a legacy MDM identity with an empty purpose stays audit-only — it cannot reach the new audience.
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public async Task Legacy_mdm_identity_with_empty_purpose_cannot_get_the_supplier_eligibility_audience(string? legacyPurpose)
    {
        var verifier = new ServiceClientCredentialVerifier();
        var audit = new RecordingAudit();

        var response = await Handler(Identity(verifier, "Diten.MDM", legacyPurpose), new GrantRepository(true), verifier, audit: audit)
            .Handle(new IssueServiceIdentityTokenCommand("mdm", "secret", Guid.NewGuid(), SupplierEligibility), CancellationToken.None);

        AssertAudienceNotPermitted(response, audit);
    }

    // AC-3: a grant for tenant A does not issue for tenant B; 403 (recorded exception), no token, a coded denial row.
    [Fact]
    public async Task Supplier_eligibility_client_granted_for_tenant_A_is_refused_for_tenant_B_with_a_denial_row()
    {
        var verifier = new ServiceClientCredentialVerifier();
        var audit = new RecordingAudit();
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();
        var identity = NewClient(verifier, EligibilityCode, "Diten.SupplyChain", SupplierEligibility);
        var handler = Handler(identity, new ExactGrantRepository(tenantA, identity.Id, SupplierEligibility), verifier,
            new DistinctIssuer(), audit);

        var forA = await handler.Handle(new IssueServiceIdentityTokenCommand(EligibilityCode, "secret", tenantA, SupplierEligibility), CancellationToken.None);
        var forB = await handler.Handle(new IssueServiceIdentityTokenCommand(EligibilityCode, "secret", tenantB, SupplierEligibility), CancellationToken.None);

        Assert.True(forA.IsSuccessful);
        Assert.Equal(403, forB.StatusCode);
        Assert.Null(forB.Data);
        Assert.Equal(["Service client is not granted for the requested tenant and audience."], forB.Errors);
        var denial = Assert.Single(audit.Rows.Values, row => row.EventName == ServiceIdentityTokenAudit.DeniedEvent);
        Assert.Equal(tenantB, denial.TenantId);
        Assert.Contains($"\"result\":\"{ServiceIdentityTokenAudit.Results.TenantGrantMissing}\"", denial.Metadata, StringComparison.Ordinal);
        Assert.Contains($"\"clientCode\":\"{EligibilityCode}\"", denial.Metadata, StringComparison.Ordinal);
        Assert.Contains($"\"audience\":\"{SupplierEligibility}\"", denial.Metadata, StringComparison.Ordinal);
    }

    // Failure path row 2: wrong secret for the new client is 401 with today's body; the secret is not in the row.
    [Fact]
    public async Task Supplier_eligibility_client_with_a_wrong_secret_is_401_with_todays_body()
    {
        var verifier = new ServiceClientCredentialVerifier();
        var audit = new RecordingAudit();
        var identity = NewClient(verifier, EligibilityCode, "Diten.SupplyChain", SupplierEligibility);

        var response = await Handler(identity, new GrantRepository(true), verifier, audit: audit).Handle(
            new IssueServiceIdentityTokenCommand(EligibilityCode, "wrong-secret", Guid.NewGuid(), SupplierEligibility), CancellationToken.None);

        AssertAuthenticationFailed(response);
        var row = Assert.Single(audit.Rows.Values);
        Assert.Contains($"\"result\":\"{ServiceIdentityTokenAudit.Results.InvalidCredential}\"", row.Metadata, StringComparison.Ordinal);
        AssertCarriesNoSecret(row, "wrong-secret", "secret", verifier.Hash("secret"));
    }

    // AC-10: the leak path of a refusal for the new audience is its audit row (the handler has no logger).
    [Fact]
    public async Task Supplier_eligibility_denied_audit_row_carries_no_secret()
    {
        var verifier = new ServiceClientCredentialVerifier();
        var audit = new RecordingAudit();
        var secret = "fu04-denied-" + Guid.NewGuid().ToString("N");
        var identity = NewClient(verifier, EligibilityCode, "Diten.SupplyChain", SupplierEligibility, secret);

        var response = await Handler(identity, new GrantRepository(false), verifier, audit: audit).Handle(
            new IssueServiceIdentityTokenCommand(EligibilityCode, secret, Guid.NewGuid(), SupplierEligibility), CancellationToken.None);

        Assert.Equal(403, response.StatusCode);
        var row = Assert.Single(audit.Rows.Values);
        AssertCarriesNoSecret(row, secret, identity.ActiveCredentialHash);
        Assert.All(response.Errors, error => Assert.DoesNotContain(secret, error, StringComparison.Ordinal));
        Assert.Contains($"\"clientCode\":\"{EligibilityCode}\"", row.Metadata, StringComparison.Ordinal);
    }

    // ── MOD-0033-FU05 DL-1 — svc-platform (Diten.Platform) gets TRUSTED_MDM_REFERENCE_CONSUMER and nothing else ──────

    private const string PlatformCode = "svc-platform";
    private const string PlatformService = "Diten.Platform";

    // AC-4 / AC-9 (handler half): issued under the code-derived id, one audit row under its code, nothing secret in it.
    [Fact]
    public async Task Platform_client_with_enabled_exact_grant_succeeds_and_is_audited_under_its_code()
    {
        var verifier = new ServiceClientCredentialVerifier();
        var identity = NewClient(verifier, PlatformCode, PlatformService, MdmReference);
        var tenantA = Guid.NewGuid();
        var audit = new RecordingAudit();

        var response = await Handler(identity, new ExactGrantRepository(tenantA, identity.Id, MdmReference), verifier,
            new DistinctIssuer(), audit).Handle(
            new IssueServiceIdentityTokenCommand(PlatformCode, "secret", tenantA, MdmReference), CancellationToken.None);

        Assert.True(response.IsSuccessful);
        var row = Assert.Single(audit.Rows.Values);
        AssertCarriesNoSecret(row, "secret", response.Data!.AccessToken, identity.ActiveCredentialHash);
        Assert.Equal(ServiceIdentityTokenAudit.IssuedEvent, row.EventName);
        Assert.Equal(tenantA, row.TenantId);
        Assert.Contains($"\"clientCode\":\"{PlatformCode}\"", row.Metadata, StringComparison.Ordinal);
        Assert.Contains($"\"audience\":\"{MdmReference}\"", row.Metadata, StringComparison.Ordinal);
    }

    // AC-2 (a): svc-platform asks another audience although an enabled wrong-purpose grant exists for exactly that
    // request. Two layers refuse it (the pair table and identity audience = request), so only breaking both turns it red.
    [Theory]
    [MemberData(nameof(ServiceIdentityTokenAudiencePolicyTests.EveryOtherAudienceForPlatform),
        MemberType = typeof(ServiceIdentityTokenAudiencePolicyTests))]
    public async Task Platform_identity_asking_another_audience_is_audience_not_permitted_despite_a_matching_grant(string requested)
    {
        var verifier = new ServiceClientCredentialVerifier();
        var audit = new RecordingAudit();
        var tenantId = Guid.NewGuid();
        var identity = NewClient(verifier, PlatformCode, PlatformService, MdmReference);

        var response = await Handler(identity, new ExactGrantRepository(tenantId, identity.Id, requested), verifier, audit: audit)
            .Handle(new IssueServiceIdentityTokenCommand(PlatformCode, "secret", tenantId, requested), CancellationToken.None);

        AssertAudienceNotPermitted(response, audit);
    }

    // AC-2 (b): the requested pair is in the table and granted, but the persisted identity has another purpose.
    [Fact]
    public async Task Platform_identity_with_the_workflow_purpose_cannot_get_the_mdm_reference_audience()
    {
        var verifier = new ServiceClientCredentialVerifier();
        var audit = new RecordingAudit();
        var tenantId = Guid.NewGuid();
        var identity = NewClient(verifier, PlatformCode, PlatformService, "TRUSTED_WORKFLOW_CONSUMER");

        var response = await Handler(identity, new ExactGrantRepository(tenantId, identity.Id, MdmReference), verifier, audit: audit)
            .Handle(new IssueServiceIdentityTokenCommand(PlatformCode, "secret", tenantId, MdmReference), CancellationToken.None);

        AssertAudienceNotPermitted(response, audit);
    }

    // AC-2 (c): one direction. The receiver still cannot obtain a token for itself.
    [Fact]
    public async Task Mdm_identity_still_cannot_get_the_mdm_reference_audience()
    {
        var verifier = new ServiceClientCredentialVerifier();
        var audit = new RecordingAudit();
        var tenantId = Guid.NewGuid();
        var identity = NewClient(verifier, "mdm", "Diten.MDM", MdmReference);

        var response = await Handler(identity, new ExactGrantRepository(tenantId, identity.Id, MdmReference), verifier, audit: audit)
            .Handle(new IssueServiceIdentityTokenCommand("mdm", "secret", tenantId, MdmReference), CancellationToken.None);

        AssertAudienceNotPermitted(response, audit);
    }

    // AC-2 (d): a persisted Diten.Platform identity whose own purpose IS the other audience, granted for it. Identity
    // audience = request, so the pair table alone refuses it.
    [Theory]
    [MemberData(nameof(ServiceIdentityTokenAudiencePolicyTests.EveryOtherAudienceForPlatform),
        MemberType = typeof(ServiceIdentityTokenAudiencePolicyTests))]
    public async Task Platform_identity_persisted_with_another_audience_cannot_get_that_audience(string audience)
    {
        var verifier = new ServiceClientCredentialVerifier();
        var audit = new RecordingAudit();
        var tenantId = Guid.NewGuid();
        var identity = NewClient(verifier, PlatformCode, PlatformService, audience);

        var response = await Handler(identity, new ExactGrantRepository(tenantId, identity.Id, audience), verifier, audit: audit)
            .Handle(new IssueServiceIdentityTokenCommand(PlatformCode, "secret", tenantId, audience), CancellationToken.None);

        AssertAudienceNotPermitted(response, audit);
    }

    // AC-3: a persisted identity under a spelling variant of the service name, with an enabled grant.
    [Theory]
    [InlineData("diten.platform")]
    [InlineData("DITEN.PLATFORM")]
    [InlineData("Diten.Platform ")]
    [InlineData(" Diten.Platform")]
    [InlineData("Diten.Platform\t")]
    [InlineData("Diten.PlatformService")]
    [InlineData("Diten.Platform.API")]
    [InlineData("Diten.Plat")]
    public async Task Platform_name_variant_identity_is_audience_not_permitted_despite_a_grant(string service)
    {
        var verifier = new ServiceClientCredentialVerifier();
        var audit = new RecordingAudit();
        var tenantId = Guid.NewGuid();
        var identity = NewClient(verifier, PlatformCode, service, MdmReference);

        var response = await Handler(identity, new ExactGrantRepository(tenantId, identity.Id, MdmReference), verifier, audit: audit)
            .Handle(new IssueServiceIdentityTokenCommand(PlatformCode, "secret", tenantId, MdmReference), CancellationToken.None);

        AssertAudienceNotPermitted(response, audit);
    }

    // AC-6: no audience value resolves to the audit audience, never to the MDM one, even with an enabled MDM grant.
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public async Task Platform_identity_with_empty_audience_cannot_get_the_mdm_reference_audience(string? persisted)
    {
        var verifier = new ServiceClientCredentialVerifier();
        var audit = new RecordingAudit();
        var tenantId = Guid.NewGuid();
        var identity = NewClient(verifier, PlatformCode, PlatformService, persisted);

        var response = await Handler(identity, new ExactGrantRepository(tenantId, identity.Id, MdmReference), verifier, audit: audit)
            .Handle(new IssueServiceIdentityTokenCommand(PlatformCode, "secret", tenantId, MdmReference), CancellationToken.None);

        AssertAudienceNotPermitted(response, audit);
    }

    // AC-5: a grant for tenant A does not issue for tenant B: 403 (recorded exception), no token, a coded denial row.
    [Fact]
    public async Task Platform_client_granted_for_tenant_A_is_refused_for_tenant_B_with_a_denial_row()
    {
        var verifier = new ServiceClientCredentialVerifier();
        var audit = new RecordingAudit();
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();
        var identity = NewClient(verifier, PlatformCode, PlatformService, MdmReference);
        var handler = Handler(identity, new ExactGrantRepository(tenantA, identity.Id, MdmReference), verifier, new DistinctIssuer(), audit);

        var forA = await handler.Handle(new IssueServiceIdentityTokenCommand(PlatformCode, "secret", tenantA, MdmReference), CancellationToken.None);
        var forB = await handler.Handle(new IssueServiceIdentityTokenCommand(PlatformCode, "secret", tenantB, MdmReference), CancellationToken.None);

        Assert.True(forA.IsSuccessful);
        Assert.Equal(403, forB.StatusCode);
        Assert.Null(forB.Data);
        Assert.Equal(["Service client is not granted for the requested tenant and audience."], forB.Errors);
        var denial = Assert.Single(audit.Rows.Values, row => row.EventName == ServiceIdentityTokenAudit.DeniedEvent);
        Assert.Equal(tenantB, denial.TenantId);
        Assert.Contains($"\"result\":\"{ServiceIdentityTokenAudit.Results.TenantGrantMissing}\"", denial.Metadata, StringComparison.Ordinal);
        Assert.Contains($"\"clientCode\":\"{PlatformCode}\"", denial.Metadata, StringComparison.Ordinal);
    }

    // Failure path: wrong, expired or revoked credential is 401 with today's body, and no credential is in the row.
    [Theory]
    [InlineData("wrong-secret")]
    [InlineData("expired-previous")]
    [InlineData("revoked")]
    public async Task Platform_client_with_a_bad_credential_or_revoked_identity_is_401_with_todays_body(string fault)
    {
        var verifier = new ServiceClientCredentialVerifier();
        var audit = new RecordingAudit();
        var now = new DateTimeOffset(2026, 12, 25, 9, 0, 0, TimeSpan.Zero);
        var identity = NewClient(verifier, PlatformCode, PlatformService, MdmReference);
        var presented = fault == "revoked" ? "secret" : fault;
        if (fault == "revoked") identity.IsRevoked = true;
        if (fault == "expired-previous")
        {
            identity.PreviousCredentialHash = verifier.Hash(presented);
            identity.PreviousCredentialVersion = "v0";
            identity.PreviousValidUntilUtc = now.AddSeconds(-1);
        }

        var response = await Handler(identity, new GrantRepository(true), verifier, audit: audit, clock: new FixedClock(now)).Handle(
            new IssueServiceIdentityTokenCommand(PlatformCode, presented, Guid.NewGuid(), MdmReference), CancellationToken.None);

        AssertAuthenticationFailed(response);
        AssertCarriesNoSecret(Assert.Single(audit.Rows.Values), presented, "secret", identity.ActiveCredentialHash);
    }

    // AC-9: the leak path of a refusal is its audit row and its error text (the handler has no logger).
    [Fact]
    public async Task Platform_denied_audit_row_carries_no_secret()
    {
        var verifier = new ServiceClientCredentialVerifier();
        var audit = new RecordingAudit();
        var secret = "fu05-denied-" + Guid.NewGuid().ToString("N");
        var identity = NewClient(verifier, PlatformCode, PlatformService, MdmReference, secret);

        var response = await Handler(identity, new GrantRepository(false), verifier, audit: audit).Handle(
            new IssueServiceIdentityTokenCommand(PlatformCode, secret, Guid.NewGuid(), MdmReference), CancellationToken.None);

        Assert.Equal(403, response.StatusCode);
        AssertCarriesNoSecret(Assert.Single(audit.Rows.Values), secret, identity.ActiveCredentialHash);
        Assert.All(response.Errors, error => Assert.DoesNotContain(secret, error, StringComparison.Ordinal));
    }

    // AC-10: the token is signed but its event cannot be recorded — no token leaves, 503 with the audit code.
    [Fact]
    public async Task Platform_client_gets_no_token_when_the_audit_log_cannot_be_written()
    {
        var verifier = new ServiceClientCredentialVerifier();
        var tenantId = Guid.NewGuid();
        var identity = NewClient(verifier, PlatformCode, PlatformService, MdmReference);

        var response = await Handler(identity, new ExactGrantRepository(tenantId, identity.Id, MdmReference), verifier,
            new DistinctIssuer(), new FailingAudit()).Handle(
            new IssueServiceIdentityTokenCommand(PlatformCode, "secret", tenantId, MdmReference), CancellationToken.None);

        Assert.Equal(503, response.StatusCode);
        Assert.Null(response.Data);
        Assert.Contains(response.ErrorCodes, error => error.Code == IssueServiceIdentityTokenHandler.AuditUnavailableCode);
    }

    private static void AssertAudienceNotPermitted(Response<ServiceIdentityTokenResponse> response, RecordingAudit audit)
    {
        Assert.Equal(403, response.StatusCode);
        Assert.Null(response.Data);
        Assert.Equal(["Service client is not permitted for the requested audience."], response.Errors);
        var row = Assert.Single(audit.Rows.Values);
        Assert.Contains($"\"result\":\"{ServiceIdentityTokenAudit.Results.AudienceNotPermitted}\"", row.Metadata, StringComparison.Ordinal);
    }

    private static void AssertAuthenticationFailed(Response<ServiceIdentityTokenResponse> response)
    {
        Assert.Equal(401, response.StatusCode);
        Assert.Null(response.Data);
        Assert.Equal(["Service client authentication failed."], response.Errors);
    }

    private static ServiceClientIdentity NewClient(
        ServiceClientCredentialVerifier verifier, string clientCode, string service, string? allowedAudience,
        string secret = "secret") => new()
    {
        Id = ServiceClientIdentityIds.FromClientCode(clientCode),
        ClientCode = clientCode,
        ServiceName = service,
        AllowedAudience = allowedAudience,
        ActiveCredentialHash = verifier.Hash(secret),
        ActiveCredentialVersion = "v1"
    };

    /// <summary>Exactly one enabled (tenant, identity, audience) grant, as the persisted grant model holds it.</summary>
    private sealed class ExactGrantRepository(Guid tenantId, Guid identityId, string audience) : IServiceClientTenantGrantRepository
    {
        public Task<bool> HasEnabledGrantAsync(Guid requestedTenant, Guid serviceClientIdentityId, string requestedAudience, CancellationToken ct) =>
            Task.FromResult(requestedTenant == tenantId && serviceClientIdentityId == identityId
                && string.Equals(requestedAudience, audience, StringComparison.Ordinal));
    }
}
