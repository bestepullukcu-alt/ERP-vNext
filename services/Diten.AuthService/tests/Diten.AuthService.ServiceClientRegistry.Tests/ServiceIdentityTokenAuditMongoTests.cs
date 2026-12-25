using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Application.Features.ServiceIdentityTokens;
using Diten.AuthService.Application.Features.ServiceIdentityTokens.Commands;
using Diten.AuthService.Application.Features.ServiceIdentityTokens.Handlers.CommandHandlers;
using Diten.AuthService.Domain.Entities;
using Diten.AuthService.Infrastructure.Services;
using Diten.AuthService.Persistence.Repositories;
using Diten.AuthService.ServiceClientRegistry.Tests.Support;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.AuthService.ServiceClientRegistry.Tests;

/// <summary>
/// WP-GP-AUDIT-TRAIL-01 D3 — the token request's security event against the PRODUCTION writer and a real (test-owned)
/// mongod: one <c>authAuditLogs</c> row per (client, tenant, audience, UTC day), a coded row per refusal, nothing secret
/// in the stored document, and tenants kept apart.
/// </summary>
[Collection(OwnedMongoCollection.Name)]
public sealed class ServiceIdentityTokenAuditMongoTests(OwnedMongo mongo)
{
    private const string Audience = "TRUSTED_AUDIT_SOURCE_INGEST";
    private const string Secret = "token-audit-test-credential";

    private IMongoCollection<AuthAuditLog> Audits => mongo.Database.GetCollection<AuthAuditLog>("authAuditLogs");

    [Fact]
    public async Task Issued_tokens_leave_one_row_per_client_tenant_audience_and_day_with_nothing_secret()
    {
        var (code, identity) = await SeedIdentityAsync();
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();
        await SeedGrantAsync(identity, tenantA);
        await SeedGrantAsync(identity, tenantB);
        var clock = new FixedClock(new DateTimeOffset(2026, 10, 3, 8, 0, 0, TimeSpan.Zero));
        var issuer = new DistinctIssuer();
        var handler = Handler(issuer, clock);

        for (var i = 0; i < 5; i++)
            Assert.True((await handler.Handle(new IssueServiceIdentityTokenCommand(code, Secret, tenantA, Audience), CancellationToken.None)).IsSuccessful);
        Assert.True((await handler.Handle(new IssueServiceIdentityTokenCommand(code, Secret, tenantB, Audience), CancellationToken.None)).IsSuccessful);

        var rows = await RowsForAsync(code);
        Assert.Equal(2, rows.Count);
        Assert.All(rows, row => Assert.Equal(ServiceIdentityTokenAudit.IssuedEvent, row.EventName));
        Assert.Single(rows, row => row.TenantId == tenantA);
        Assert.Single(rows, row => row.TenantId == tenantB);

        // The stored document, every field: no credential, no hash of it, no issued token.
        var stored = (await Audits.Find(Builders<AuthAuditLog>.Filter.In(x => x.Id, rows.Select(r => r.Id))).ToListAsync())
            .Select(row => row.ToBsonDocument().ToJson()).ToList();
        var hash = new ServiceClientCredentialVerifier().Hash(Secret);
        foreach (var json in stored)
        {
            Assert.DoesNotContain(Secret, json, StringComparison.Ordinal);
            Assert.DoesNotContain(hash, json, StringComparison.Ordinal);
            Assert.All(issuer.Issued, token => Assert.DoesNotContain(token, json, StringComparison.Ordinal));
        }

        clock.Now = clock.Now.AddDays(1);
        Assert.True((await handler.Handle(new IssueServiceIdentityTokenCommand(code, Secret, tenantA, Audience), CancellationToken.None)).IsSuccessful);
        Assert.Equal(3, (await RowsForAsync(code)).Count);
    }

    [Fact]
    public async Task A_refusal_leaves_one_coded_row_per_day()
    {
        var (code, _) = await SeedIdentityAsync();
        var tenant = Guid.NewGuid(); // no grant
        var handler = Handler(new DistinctIssuer(), new FixedClock(new DateTimeOffset(2026, 10, 3, 8, 0, 0, TimeSpan.Zero)));

        for (var i = 0; i < 3; i++)
            Assert.Equal(403, (await handler.Handle(new IssueServiceIdentityTokenCommand(code, Secret, tenant, Audience), CancellationToken.None)).StatusCode);

        var row = Assert.Single(await RowsForAsync(code));
        Assert.Equal(ServiceIdentityTokenAudit.DeniedEvent, row.EventName);
        Assert.Equal(tenant, row.TenantId);
        Assert.Contains($"\"result\":\"{ServiceIdentityTokenAudit.Results.TenantGrantMissing}\"", row.Metadata, StringComparison.Ordinal);
    }

    // MOD-0033-FU03 DL-1 AC-11: the new audience leaves the same kind of rows, with nothing secret in the stored
    // documents — issued rows per tenant and a coded refusal for a tenant without a grant.
    [Fact]
    public async Task Reference_client_issued_and_denied_rows_carry_its_code_and_audience_and_nothing_secret()
    {
        const string reference = "TRUSTED_MDM_REFERENCE_CONSUMER";
        var (code, identity) = await SeedIdentityAsync("svc-manufacturing-" + Guid.NewGuid().ToString("N")[..12], "Diten.Manufacturing", reference);
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();
        await SeedGrantAsync(identity, tenantA, reference);
        var issuer = new DistinctIssuer();
        var handler = Handler(issuer, new FixedClock(new DateTimeOffset(2026, 12, 4, 8, 0, 0, TimeSpan.Zero)));

        for (var i = 0; i < 3; i++)
            Assert.True((await handler.Handle(new IssueServiceIdentityTokenCommand(code, Secret, tenantA, reference), CancellationToken.None)).IsSuccessful);
        Assert.Equal(403, (await handler.Handle(new IssueServiceIdentityTokenCommand(code, Secret, tenantB, reference), CancellationToken.None)).StatusCode);
        Assert.Equal(403, (await handler.Handle(new IssueServiceIdentityTokenCommand(code, Secret, tenantA, Audience), CancellationToken.None)).StatusCode);

        var rows = await RowsForAsync(code);
        Assert.Equal(3, rows.Count);
        var issued = Assert.Single(rows, row => row.EventName == ServiceIdentityTokenAudit.IssuedEvent);
        Assert.Equal(tenantA, issued.TenantId);
        Assert.Contains($"\"audience\":\"{reference}\"", issued.Metadata, StringComparison.Ordinal);
        Assert.Single(rows, row => row.TenantId == tenantB
            && row.Metadata.Contains($"\"result\":\"{ServiceIdentityTokenAudit.Results.TenantGrantMissing}\"", StringComparison.Ordinal));
        Assert.Single(rows, row => row.TenantId == tenantA && row.EventName == ServiceIdentityTokenAudit.DeniedEvent
            && row.Metadata.Contains($"\"result\":\"{ServiceIdentityTokenAudit.Results.AudienceNotPermitted}\"", StringComparison.Ordinal));

        var stored = (await Audits.Find(Builders<AuthAuditLog>.Filter.In(x => x.Id, rows.Select(r => r.Id))).ToListAsync())
            .Select(row => row.ToBsonDocument().ToJson()).ToList();
        var hash = identity.ActiveCredentialHash;
        Assert.Equal(3, stored.Count);
        foreach (var json in stored)
        {
            Assert.DoesNotContain(Secret, json, StringComparison.Ordinal);
            Assert.DoesNotContain(hash, json, StringComparison.Ordinal);
            Assert.All(issuer.Issued, token => Assert.DoesNotContain(token, json, StringComparison.Ordinal));
        }
    }

    // MOD-0033-FU04 DL-1 AC-3 / AC-10: the new audience leaves the same kind of rows in the real audit collection —
    // issued rows per tenant, a coded refusal for a tenant without a grant and for a wrong audience — and nothing secret.
    [Fact]
    public async Task Supplier_eligibility_client_issued_and_denied_rows_carry_its_code_and_audience_and_nothing_secret()
    {
        const string eligibility = "TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER";
        const string reference = "TRUSTED_MDM_REFERENCE_CONSUMER";
        var (code, identity) = await SeedIdentityAsync(
            "svc-supplychain-supplier-eligibility-" + Guid.NewGuid().ToString("N")[..12], "Diten.SupplyChain", eligibility);
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();
        await SeedGrantAsync(identity, tenantA, eligibility);
        // Wrong-purpose row: an MDM-reference grant does not let the new identity obtain that audience.
        await SeedGrantAsync(identity, tenantA, reference);
        var issuer = new DistinctIssuer();
        var handler = Handler(issuer, new FixedClock(new DateTimeOffset(2026, 12, 14, 8, 0, 0, TimeSpan.Zero)));

        for (var i = 0; i < 3; i++)
            Assert.True((await handler.Handle(new IssueServiceIdentityTokenCommand(code, Secret, tenantA, eligibility), CancellationToken.None)).IsSuccessful);
        Assert.Equal(403, (await handler.Handle(new IssueServiceIdentityTokenCommand(code, Secret, tenantB, eligibility), CancellationToken.None)).StatusCode);
        Assert.Equal(403, (await handler.Handle(new IssueServiceIdentityTokenCommand(code, Secret, tenantA, reference), CancellationToken.None)).StatusCode);

        var rows = await RowsForAsync(code);
        Assert.Equal(3, rows.Count);
        var issued = Assert.Single(rows, row => row.EventName == ServiceIdentityTokenAudit.IssuedEvent);
        Assert.Equal(tenantA, issued.TenantId);
        Assert.Contains($"\"audience\":\"{eligibility}\"", issued.Metadata, StringComparison.Ordinal);
        Assert.Single(rows, row => row.TenantId == tenantB
            && row.Metadata.Contains($"\"result\":\"{ServiceIdentityTokenAudit.Results.TenantGrantMissing}\"", StringComparison.Ordinal));
        Assert.Single(rows, row => row.TenantId == tenantA && row.EventName == ServiceIdentityTokenAudit.DeniedEvent
            && row.Metadata.Contains($"\"result\":\"{ServiceIdentityTokenAudit.Results.AudienceNotPermitted}\"", StringComparison.Ordinal));

        var stored = (await Audits.Find(Builders<AuthAuditLog>.Filter.In(x => x.Id, rows.Select(r => r.Id))).ToListAsync())
            .Select(row => row.ToBsonDocument().ToJson()).ToList();
        var hash = identity.ActiveCredentialHash;
        Assert.Equal(3, stored.Count);
        foreach (var json in stored)
        {
            Assert.DoesNotContain(Secret, json, StringComparison.Ordinal);
            Assert.DoesNotContain(hash, json, StringComparison.Ordinal);
            Assert.All(issuer.Issued, token => Assert.DoesNotContain(token, json, StringComparison.Ordinal));
        }
    }

    // MOD-0033-FU05 DL-1 AC-10: svc-platform leaves one issued row per (client, tenant, audience, UTC day) and one denied
    // row per the same key plus the result code. This is NOT one row per request: a second token the same day adds none.
    [Fact]
    public async Task Platform_client_leaves_one_row_per_key_and_day_and_one_denied_row_per_result_with_nothing_else_in_them()
    {
        const string reference = "TRUSTED_MDM_REFERENCE_CONSUMER";
        var (code, identity) = await SeedIdentityAsync("svc-platform-" + Guid.NewGuid().ToString("N")[..12], "Diten.Platform", reference);
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();
        await SeedGrantAsync(identity, tenantA, reference);
        // Wrong-purpose row: an audit grant does not let Platform obtain the audit audience.
        await SeedGrantAsync(identity, tenantA, Audience);
        var issuer = new DistinctIssuer();
        var clock = new FixedClock(new DateTimeOffset(2026, 12, 25, 8, 0, 0, TimeSpan.Zero));
        var handler = Handler(issuer, clock);
        async Task AskAsync(Guid tenant, string audience, int status, int times)
        {
            for (var i = 0; i < times; i++)
                Assert.Equal(status, (await handler.Handle(
                    new IssueServiceIdentityTokenCommand(code, Secret, tenant, audience), CancellationToken.None)).StatusCode);
        }

        await AskAsync(tenantA, reference, 200, 3);
        await AskAsync(tenantB, reference, 403, 2);
        await AskAsync(tenantA, Audience, 403, 2);

        var day = ServiceIdentityTokenAudit.Day(clock.Now);
        Guid[] expected =
        [
            ServiceIdentityTokenAudit.IssuedAuditId(code, tenantA, reference, day),
            ServiceIdentityTokenAudit.DeniedAuditId(code, tenantB, reference, day, ServiceIdentityTokenAudit.Results.TenantGrantMissing),
            ServiceIdentityTokenAudit.DeniedAuditId(code, tenantA, Audience, day, ServiceIdentityTokenAudit.Results.AudienceNotPermitted)
        ];
        var rows = await RowsForAsync(code);
        Assert.Equal(expected.Order(), rows.Select(row => row.Id).Order());

        // The next UTC day is a new key.
        clock.Now = clock.Now.AddDays(1);
        await AskAsync(tenantA, reference, 200, 2);
        rows = await RowsForAsync(code);
        Assert.Equal(4, rows.Count);

        Assert.All(rows, row => Assert.Equal(["audience", "clientCode", "dayUtc", "result"],
            BsonDocument.Parse(row.Metadata).Names.Order(StringComparer.Ordinal)));
        foreach (var json in rows.Select(row => row.ToBsonDocument().ToJson()))
        {
            Assert.DoesNotContain(Secret, json, StringComparison.Ordinal);
            Assert.DoesNotContain(identity.ActiveCredentialHash, json, StringComparison.Ordinal);
            Assert.All(issuer.Issued, token => Assert.DoesNotContain(token, json, StringComparison.Ordinal));
        }
    }

    private IssueServiceIdentityTokenHandler Handler(IServiceIdentityTokenIssuer issuer, TimeProvider clock) => new(
        new ServiceClientIdentityRepository(mongo.Database),
        new ServiceClientTenantGrantRepository(mongo.Database),
        new ServiceClientCredentialVerifier(),
        issuer,
        new AuthAuditService(mongo.Database),
        clock);

    private async Task<(string Code, ServiceClientIdentity Identity)> SeedIdentityAsync(
        string? clientCode = null, string serviceName = "Diten.MDM", string? allowedAudience = null)
    {
        var code = clientCode ?? "token-audit-" + Guid.NewGuid().ToString("N")[..12];
        var identity = new ServiceClientIdentity
        {
            ClientCode = code,
            ServiceName = serviceName,
            AllowedAudience = allowedAudience,
            ActiveCredentialHash = new ServiceClientCredentialVerifier().Hash(Secret),
            ActiveCredentialVersion = "v1"
        };
        await mongo.Database.GetCollection<ServiceClientIdentity>("serviceClientIdentities").InsertOneAsync(identity);
        return (code, identity);
    }

    private Task SeedGrantAsync(ServiceClientIdentity identity, Guid tenantId, string audience = Audience) =>
        mongo.Database.GetCollection<ServiceClientTenantGrant>("serviceClientTenantGrants").InsertOneAsync(new ServiceClientTenantGrant
        {
            TenantId = tenantId,
            ServiceClientIdentityId = identity.Id,
            Audience = audience,
            IsEnabled = true
        });

    private async Task<List<AuthAuditLog>> RowsForAsync(string code) =>
        (await Audits.Find(x => x.EventName == ServiceIdentityTokenAudit.IssuedEvent || x.EventName == ServiceIdentityTokenAudit.DeniedEvent)
            .ToListAsync())
        .Where(x => x.Metadata.Contains("\"clientCode\":\"" + code + "\"", StringComparison.Ordinal))
        .ToList();

    private sealed class DistinctIssuer : IServiceIdentityTokenIssuer
    {
        public List<string> Issued { get; } = [];

        public ServiceIdentityTokenIssue Issue(Guid clientId, string serviceName, Guid tenantId, string audience)
        {
            var token = "eyJ" + Guid.NewGuid().ToString("N");
            Issued.Add(token);
            return new ServiceIdentityTokenIssue(token, DateTimeOffset.UtcNow.AddMinutes(5), 300);
        }
    }

    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public DateTimeOffset Now { get; set; } = now;
        public override DateTimeOffset GetUtcNow() => Now;
    }
}
