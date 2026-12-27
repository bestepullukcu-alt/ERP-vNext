using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Application.Features.ServiceIdentityTokens;
using Diten.AuthService.Application.Features.ServiceIdentityTokens.Commands;
using Diten.AuthService.Application.Features.ServiceIdentityTokens.Handlers.CommandHandlers;
using Diten.AuthService.Domain.Entities;
using Diten.AuthService.Domain.Repositories;
using Diten.AuthService.Infrastructure.Services;
using Diten.AuthService.Infrastructure.Settings;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Xunit;

namespace Diten.AuthService.Application.Tests.ServiceIdentityTokens;

public sealed class ServiceIdentityTokenIssueTests
{
    [Fact]
    public void Issuer_emits_exact_300_second_rs256_service_token_with_kid()
    {
        using var rsa = RSA.Create(2048);
        var now = DateTimeOffset.UtcNow;
        var issuer = new ServiceIdentityTokenIssuer(Options.Create(new ServiceIdentityTokenIssuerOptions
        {
            Issuer = "https://auth.local",
            ActiveKeyId = "service-key-1",
            ActivePrivateKeyPem = rsa.ExportPkcs8PrivateKeyPem(),
            TokenLifetimeSeconds = 300
        }), new FrozenTimeProvider(now));
        var tenantId = Guid.NewGuid();
        var clientId = Guid.NewGuid();

        var issued = issuer.Issue(clientId, "Diten.MDM", tenantId, "TRUSTED_AUDIT_SOURCE_INGEST");
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(issued.AccessToken);

        Assert.Equal(SecurityAlgorithms.RsaSha256, jwt.Header.Alg);
        Assert.Equal("service-key-1", jwt.Header.Kid);
        Assert.Equal(300, issued.ExpiresInSeconds);
        Assert.Equal(now.AddSeconds(300), issued.ExpiresAtUtc);
        Assert.Equal(clientId.ToString("D"), jwt.Subject);
        Assert.Equal("service", jwt.Claims.Single(x => x.Type == "actor_type").Value);
        Assert.Equal("Diten.MDM", jwt.Claims.Single(x => x.Type == "service_name").Value);
        Assert.Equal(tenantId.ToString("D"), jwt.Claims.Single(x => x.Type == "tenant_id").Value);
        Assert.DoesNotContain(jwt.Claims, x => x.Type is "role" or "permission" or "email");
        Assert.Equal(
            new[] { "actor_type", "aud", "exp", "iat", "iss", "jti", "nbf", "service_name", "sub", "tenant_id" },
            jwt.Claims.Select(x => x.Type).OrderBy(x => x, StringComparer.Ordinal).ToArray());
        Assert.Single(jwt.Claims, x => x.Type == JwtRegisteredClaimNames.Jti);
        Assert.Single(jwt.Claims, x => x.Type == JwtRegisteredClaimNames.Iat);
        Assert.Single(jwt.Claims, x => x.Type == JwtRegisteredClaimNames.Nbf);
        Assert.Single(jwt.Claims, x => x.Type == JwtRegisteredClaimNames.Exp);
        Assert.Equal(
            long.Parse(jwt.Claims.Single(x => x.Type == JwtRegisteredClaimNames.Iat).Value),
            long.Parse(jwt.Claims.Single(x => x.Type == JwtRegisteredClaimNames.Nbf).Value));
        Assert.Equal(300,
            long.Parse(jwt.Claims.Single(x => x.Type == JwtRegisteredClaimNames.Exp).Value)
            - long.Parse(jwt.Claims.Single(x => x.Type == JwtRegisteredClaimNames.Nbf).Value));
        var replayIndependent = new JwtSecurityTokenHandler().ReadJwtToken(
            issuer.Issue(clientId, "Diten.MDM", tenantId, "TRUSTED_AUDIT_SOURCE_INGEST").AccessToken);
        Assert.NotEqual(
            jwt.Claims.Single(x => x.Type == JwtRegisteredClaimNames.Jti).Value,
            replayIndependent.Claims.Single(x => x.Type == JwtRegisteredClaimNames.Jti).Value);

        var validationKey = new RsaSecurityKey(rsa.ExportParameters(false)) { KeyId = "service-key-1" };
        _ = new JwtSecurityTokenHandler().ValidateToken(issued.AccessToken, new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = "https://auth.local",
            ValidateAudience = true,
            ValidAudience = "TRUSTED_AUDIT_SOURCE_INGEST",
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = validationKey,
            ValidAlgorithms = [SecurityAlgorithms.RsaSha256]
        }, out _);
    }

    [Fact]
    public void Issuer_emits_exact_workflow_audience_without_changing_claim_shape_or_lifetime()
    {
        using var rsa = RSA.Create(2048);
        var now = DateTimeOffset.UtcNow;
        var issuer = new ServiceIdentityTokenIssuer(Options.Create(new ServiceIdentityTokenIssuerOptions
        {
            Issuer = "https://auth.local",
            ActiveKeyId = "service-key-1",
            ActivePrivateKeyPem = rsa.ExportPkcs8PrivateKeyPem(),
            TokenLifetimeSeconds = 300
        }), new FrozenTimeProvider(now));

        var issued = issuer.Issue(
            Guid.NewGuid(), "Diten.MDM", Guid.NewGuid(), ServiceIdentityTokenAudiencePolicy.TrustedWorkflowConsumer);
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(issued.AccessToken);

        Assert.Equal(SecurityAlgorithms.RsaSha256, jwt.Header.Alg);
        Assert.Equal(ServiceIdentityTokenAudiencePolicy.TrustedWorkflowConsumer, Assert.Single(jwt.Audiences));
        Assert.Equal(300, issued.ExpiresInSeconds);
        Assert.Equal(now.AddSeconds(300), issued.ExpiresAtUtc);
        Assert.Equal(
            new[] { "actor_type", "aud", "exp", "iat", "iss", "jti", "nbf", "service_name", "sub", "tenant_id" },
            jwt.Claims.Select(x => x.Type).OrderBy(x => x, StringComparer.Ordinal).ToArray());
    }

    [Fact]
    public void Issuer_emits_exact_reference_data_audience_without_changing_claim_shape_or_lifetime()
    {
        using var rsa = RSA.Create(2048);
        var now = DateTimeOffset.UtcNow;
        var issuer = new ServiceIdentityTokenIssuer(Options.Create(new ServiceIdentityTokenIssuerOptions
        {
            Issuer = "https://auth.local",
            ActiveKeyId = "service-key-1",
            ActivePrivateKeyPem = rsa.ExportPkcs8PrivateKeyPem(),
            TokenLifetimeSeconds = 300
        }), new FrozenTimeProvider(now));

        var issued = issuer.Issue(
            Guid.NewGuid(), "Diten.MDM", Guid.NewGuid(), ServiceIdentityTokenAudiencePolicy.TrustedReferenceDataConsumer);
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(issued.AccessToken);

        Assert.Equal(SecurityAlgorithms.RsaSha256, jwt.Header.Alg);
        Assert.Equal(ServiceIdentityTokenAudiencePolicy.TrustedReferenceDataConsumer, Assert.Single(jwt.Audiences));
        Assert.Equal(300, issued.ExpiresInSeconds);
        Assert.Equal(now.AddSeconds(300), issued.ExpiresAtUtc);
        Assert.Equal(
            new[] { "actor_type", "aud", "exp", "iat", "iss", "jti", "nbf", "service_name", "sub", "tenant_id" },
            jwt.Claims.Select(x => x.Type).OrderBy(x => x, StringComparer.Ordinal).ToArray());
    }

    [Theory]
    [InlineData(1024, "key")]
    [InlineData(2048, "")]
    [InlineData(2048, " key")]
    public void Issuer_rejects_weak_key_or_invalid_kid(int keySize, string kid)
    {
        using var rsa = RSA.Create(keySize);
        var issuer = new ServiceIdentityTokenIssuer(Options.Create(new ServiceIdentityTokenIssuerOptions
        {
            Issuer = "issuer",
            ActiveKeyId = kid,
            ActivePrivateKeyPem = rsa.ExportPkcs8PrivateKeyPem(),
            TokenLifetimeSeconds = 300
        }), TimeProvider.System);

        Assert.Throws<InvalidOperationException>(() => issuer.Issue(
            Guid.NewGuid(), "Diten.MDM", Guid.NewGuid(), "TRUSTED_AUDIT_SOURCE_INGEST"));
    }

    [Theory]
    [InlineData("Other.Service", "TRUSTED_AUDIT_SOURCE_INGEST")]
    [InlineData("Other.Service", "TRUSTED_WORKFLOW_CONSUMER")]
    [InlineData("Other.Service", "TRUSTED_REFERENCE_DATA_CONSUMER")]
    [InlineData("Diten.MDM", "OTHER_AUDIENCE")]
    // MOD-0033-FU03 DL-1 AC-10: called directly, the issuer refuses every pair outside the closed table.
    [InlineData("Diten.MDM", "TRUSTED_MDM_REFERENCE_CONSUMER")]
    [InlineData("Diten.Manufacturing", "TRUSTED_AUDIT_SOURCE_INGEST")]
    [InlineData("Diten.SupplyChain", "TRUSTED_WORKFLOW_CONSUMER")]
    [InlineData("Diten.GOAL", "TRUSTED_REFERENCE_DATA_CONSUMER")]
    [InlineData("Diten.Procurement", "TRUSTED_MDM_REFERENCE_CONSUMER")]
    [InlineData("diten.manufacturing", "TRUSTED_MDM_REFERENCE_CONSUMER")]
    [InlineData("Diten.Manufacturing", "trusted_mdm_reference_consumer")]
    // MOD-0033-FU04 DL-1 AC-9: the receiver, the other clients and spellings of Diten.SupplyChain × the new audience.
    [InlineData("Diten.Procurement", "TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER")]
    [InlineData("Diten.MDM", "TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER")]
    [InlineData("Diten.Manufacturing", "TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER")]
    [InlineData("Diten.GOAL", "TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER")]
    [InlineData("Diten.SupplyChainService", "TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER")]
    [InlineData("diten.supplychain", "TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER")]
    [InlineData("Diten.SupplyChain", "trusted_supplier_eligibility_consumer")]
    // MOD-0033-FU05 DL-1 AC-8: Diten.Platform × an audience it receives itself, and a case variant of its name.
    [InlineData("Diten.Platform", "TRUSTED_WORKFLOW_CONSUMER")]
    [InlineData("diten.platform", "TRUSTED_MDM_REFERENCE_CONSUMER")]
    public void Issuer_defends_the_first_bounded_pair(string serviceName, string audience)
    {
        using var rsa = RSA.Create(2048);
        var issuer = new ServiceIdentityTokenIssuer(Options.Create(new ServiceIdentityTokenIssuerOptions
        {
            Issuer = "issuer",
            ActiveKeyId = "key",
            ActivePrivateKeyPem = rsa.ExportPkcs8PrivateKeyPem(),
            TokenLifetimeSeconds = 300
        }), TimeProvider.System);
        Assert.Throws<InvalidOperationException>(() => issuer.Issue(Guid.NewGuid(), serviceName, Guid.NewGuid(), audience));
    }

    [Fact]
    public void Issuer_wraps_malformed_pem_as_unavailable_configuration()
    {
        var issuer = new ServiceIdentityTokenIssuer(Options.Create(new ServiceIdentityTokenIssuerOptions
        {
            Issuer = "issuer",
            ActiveKeyId = "key",
            ActivePrivateKeyPem = "not-a-pem",
            TokenLifetimeSeconds = 300
        }), TimeProvider.System);
        Assert.Throws<InvalidOperationException>(() => issuer.Issue(
            Guid.NewGuid(), "Diten.MDM", Guid.NewGuid(), "TRUSTED_AUDIT_SOURCE_INGEST"));
    }

    // ── MOD-0033-FU03 DL-1 AC-2: registered new clients get one RS256 token for the new audience ───────────────────

    [Theory]
    [InlineData("svc-manufacturing", "Diten.Manufacturing")]
    [InlineData("svc-supplychain", "Diten.SupplyChain")]
    [InlineData("svc-goal", "Diten.GOAL")]
    public async Task Registered_reference_client_gets_one_rs256_token_naming_the_mdm_receiver(string clientCode, string serviceName)
    {
        using var rsa = RSA.Create(2048);
        var now = DateTimeOffset.UtcNow;
        var verifier = new ServiceClientCredentialVerifier();
        var identity = ReferenceClient(verifier, clientCode, serviceName);
        var tenantA = Guid.NewGuid();
        var handler = new IssueServiceIdentityTokenHandler(
            new SingleIdentity(identity), new SingleGrant(tenantA, identity.Id, MdmReference), verifier,
            RealIssuer(rsa, now), new AcceptingAudit(), new FrozenTimeProvider(now));

        var response = await handler.Handle(
            new IssueServiceIdentityTokenCommand(clientCode, "reference-secret", tenantA, MdmReference), CancellationToken.None);

        Assert.True(response.IsSuccessful);
        Assert.Equal(300, response.Data!.ExpiresIn);
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(response.Data.AccessToken);
        Assert.Equal(SecurityAlgorithms.RsaSha256, jwt.Header.Alg);
        Assert.Equal("service-key-1", jwt.Header.Kid);
        Assert.Equal(MdmReference, Assert.Single(jwt.Audiences));
        Assert.Equal(serviceName, jwt.Claims.Single(x => x.Type == "service_name").Value);
        Assert.Equal(tenantA.ToString("D"), jwt.Claims.Single(x => x.Type == "tenant_id").Value);
        Assert.Equal(ServiceClientIdentityIds.FromClientCode(clientCode).ToString("D"), jwt.Subject);
        Assert.Equal("service", jwt.Claims.Single(x => x.Type == "actor_type").Value);
        Assert.Equal(300,
            long.Parse(jwt.Claims.Single(x => x.Type == JwtRegisteredClaimNames.Exp).Value)
            - long.Parse(jwt.Claims.Single(x => x.Type == JwtRegisteredClaimNames.Nbf).Value));
        Assert.Equal(
            new[] { "actor_type", "aud", "exp", "iat", "iss", "jti", "nbf", "service_name", "sub", "tenant_id" },
            jwt.Claims.Select(x => x.Type).OrderBy(x => x, StringComparer.Ordinal).ToArray());
        Assert.DoesNotContain("reference-secret", response.Data.AccessToken, StringComparison.Ordinal);
    }

    // AC-10: the handler still maps an issuer refusal to 503 for a new-client pair (the issuer's own defense is above).
    [Fact]
    public async Task Issuer_refusal_for_a_reference_client_maps_to_503()
    {
        var verifier = new ServiceClientCredentialVerifier();
        var identity = ReferenceClient(verifier, "svc-manufacturing", "Diten.Manufacturing");
        var tenantA = Guid.NewGuid();
        var invalidIssuer = new ServiceIdentityTokenIssuer(Options.Create(new ServiceIdentityTokenIssuerOptions
        {
            Issuer = "issuer",
            ActiveKeyId = "key",
            ActivePrivateKeyPem = "not-a-pem",
            TokenLifetimeSeconds = 300
        }), TimeProvider.System);
        var handler = new IssueServiceIdentityTokenHandler(
            new SingleIdentity(identity), new SingleGrant(tenantA, identity.Id, MdmReference), verifier,
            invalidIssuer, new AcceptingAudit(), TimeProvider.System);

        var response = await handler.Handle(
            new IssueServiceIdentityTokenCommand("svc-manufacturing", "reference-secret", tenantA, MdmReference), CancellationToken.None);

        Assert.Equal(503, response.StatusCode);
        Assert.Null(response.Data);
    }

    [Theory]
    [InlineData("Diten.Manufacturing")]
    [InlineData("Diten.SupplyChain")]
    [InlineData("Diten.GOAL")]
    public void Issuer_emits_the_new_audience_for_each_reference_client_directly(string serviceName)
    {
        using var rsa = RSA.Create(2048);
        var issued = RealIssuer(rsa, DateTimeOffset.UtcNow).Issue(Guid.NewGuid(), serviceName, Guid.NewGuid(), MdmReference);
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(issued.AccessToken);

        Assert.Equal(MdmReference, Assert.Single(jwt.Audiences));
        Assert.Equal(serviceName, jwt.Claims.Single(x => x.Type == "service_name").Value);
    }

    // ── MOD-0033-FU04 DL-1 AC-2 / AC-9: the supplier eligibility client gets one RS256 token naming Procurement ─────

    private const string SupplierEligibility = "TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER";
    private const string EligibilityCode = "svc-supplychain-supplier-eligibility";

    [Fact]
    public async Task Registered_supplier_eligibility_client_gets_one_rs256_token_naming_the_procurement_receiver()
    {
        using var rsa = RSA.Create(2048);
        var now = DateTimeOffset.UtcNow;
        var verifier = new ServiceClientCredentialVerifier();
        var identity = ReferenceClient(verifier, EligibilityCode, "Diten.SupplyChain", SupplierEligibility);
        var tenantA = Guid.NewGuid();
        var handler = new IssueServiceIdentityTokenHandler(
            new SingleIdentity(identity), new SingleGrant(tenantA, identity.Id, SupplierEligibility), verifier,
            RealIssuer(rsa, now), new AcceptingAudit(), new FrozenTimeProvider(now));

        var response = await handler.Handle(
            new IssueServiceIdentityTokenCommand(EligibilityCode, "reference-secret", tenantA, SupplierEligibility), CancellationToken.None);

        Assert.True(response.IsSuccessful);
        Assert.Equal(300, response.Data!.ExpiresIn);
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(response.Data.AccessToken);
        Assert.Equal(SecurityAlgorithms.RsaSha256, jwt.Header.Alg);
        Assert.Equal("service-key-1", jwt.Header.Kid);
        Assert.Equal(SupplierEligibility, Assert.Single(jwt.Audiences));
        Assert.Equal("Diten.SupplyChain", jwt.Claims.Single(x => x.Type == "service_name").Value);
        Assert.Equal(tenantA.ToString("D"), jwt.Claims.Single(x => x.Type == "tenant_id").Value);
        Assert.Equal(ServiceClientIdentityIds.FromClientCode(EligibilityCode).ToString("D"), jwt.Subject);
        Assert.Equal("service", jwt.Claims.Single(x => x.Type == "actor_type").Value);
        var iat = long.Parse(jwt.Claims.Single(x => x.Type == JwtRegisteredClaimNames.Iat).Value);
        var nbf = long.Parse(jwt.Claims.Single(x => x.Type == JwtRegisteredClaimNames.Nbf).Value);
        var exp = long.Parse(jwt.Claims.Single(x => x.Type == JwtRegisteredClaimNames.Exp).Value);
        Assert.Equal(iat, nbf);
        Assert.Equal(300, exp - nbf);
        Assert.Equal(
            new[] { "actor_type", "aud", "exp", "iat", "iss", "jti", "nbf", "service_name", "sub", "tenant_id" },
            jwt.Claims.Select(x => x.Type).OrderBy(x => x, StringComparer.Ordinal).ToArray());
        Assert.DoesNotContain("reference-secret", response.Data.AccessToken, StringComparison.Ordinal);
    }

    // AC-9: the handler still maps an issuer refusal to 503 for the new pair (the issuer's own defense is above).
    [Fact]
    public async Task Issuer_refusal_for_the_supplier_eligibility_client_maps_to_503()
    {
        var verifier = new ServiceClientCredentialVerifier();
        var identity = ReferenceClient(verifier, EligibilityCode, "Diten.SupplyChain", SupplierEligibility);
        var tenantA = Guid.NewGuid();
        var invalidIssuer = new ServiceIdentityTokenIssuer(Options.Create(new ServiceIdentityTokenIssuerOptions
        {
            Issuer = "issuer",
            ActiveKeyId = "key",
            ActivePrivateKeyPem = "not-a-pem",
            TokenLifetimeSeconds = 300
        }), TimeProvider.System);
        var handler = new IssueServiceIdentityTokenHandler(
            new SingleIdentity(identity), new SingleGrant(tenantA, identity.Id, SupplierEligibility), verifier,
            invalidIssuer, new AcceptingAudit(), TimeProvider.System);

        var response = await handler.Handle(
            new IssueServiceIdentityTokenCommand(EligibilityCode, "reference-secret", tenantA, SupplierEligibility), CancellationToken.None);

        Assert.Equal(503, response.StatusCode);
        Assert.Null(response.Data);
    }

    [Fact]
    public void Issuer_emits_the_supplier_eligibility_audience_for_supply_chain_directly()
    {
        using var rsa = RSA.Create(2048);
        var issued = RealIssuer(rsa, DateTimeOffset.UtcNow).Issue(Guid.NewGuid(), "Diten.SupplyChain", Guid.NewGuid(), SupplierEligibility);
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(issued.AccessToken);

        Assert.Equal(SupplierEligibility, Assert.Single(jwt.Audiences));
        Assert.Equal("Diten.SupplyChain", jwt.Claims.Single(x => x.Type == "service_name").Value);
    }

    // ── MOD-0033-FU05 DL-1 AC-4 / AC-8: svc-platform gets one RS256 token naming MDM ────────────────────────────────

    [Fact]
    public async Task Registered_platform_client_gets_one_rs256_token_naming_the_mdm_receiver()
    {
        using var rsa = RSA.Create(2048);
        var now = DateTimeOffset.UtcNow;
        var verifier = new ServiceClientCredentialVerifier();
        var identity = ReferenceClient(verifier, "svc-platform", "Diten.Platform");
        var tenantA = Guid.NewGuid();
        var handler = new IssueServiceIdentityTokenHandler(
            new SingleIdentity(identity), new SingleGrant(tenantA, identity.Id, MdmReference), verifier,
            RealIssuer(rsa, now), new AcceptingAudit(), new FrozenTimeProvider(now));

        var response = await handler.Handle(
            new IssueServiceIdentityTokenCommand("svc-platform", "reference-secret", tenantA, MdmReference), CancellationToken.None);

        Assert.True(response.IsSuccessful);
        Assert.Equal(300, response.Data!.ExpiresIn);
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(response.Data.AccessToken);
        Assert.Equal(SecurityAlgorithms.RsaSha256, jwt.Header.Alg);
        Assert.Equal("service-key-1", jwt.Header.Kid);
        Assert.Equal(MdmReference, Assert.Single(jwt.Audiences));
        Assert.Equal("Diten.Platform", jwt.Claims.Single(x => x.Type == "service_name").Value);
        Assert.Equal(tenantA.ToString("D"), jwt.Claims.Single(x => x.Type == "tenant_id").Value);
        Assert.Equal(ServiceClientIdentityIds.FromClientCode("svc-platform").ToString("D"), jwt.Subject);
        Assert.Equal("service", jwt.Claims.Single(x => x.Type == "actor_type").Value);
        var iat = long.Parse(jwt.Claims.Single(x => x.Type == JwtRegisteredClaimNames.Iat).Value);
        var nbf = long.Parse(jwt.Claims.Single(x => x.Type == JwtRegisteredClaimNames.Nbf).Value);
        var exp = long.Parse(jwt.Claims.Single(x => x.Type == JwtRegisteredClaimNames.Exp).Value);
        Assert.Equal(iat, nbf);
        Assert.Equal(300, exp - nbf);
        Assert.Equal(
            new[] { "actor_type", "aud", "exp", "iat", "iss", "jti", "nbf", "service_name", "sub", "tenant_id" },
            jwt.Claims.Select(x => x.Type).OrderBy(x => x, StringComparer.Ordinal).ToArray());
        Assert.DoesNotContain("reference-secret", response.Data.AccessToken, StringComparison.Ordinal);
    }

    [Fact]
    public void Issuer_emits_the_mdm_reference_audience_for_platform_directly()
    {
        using var rsa = RSA.Create(2048);
        var issued = RealIssuer(rsa, DateTimeOffset.UtcNow).Issue(Guid.NewGuid(), "Diten.Platform", Guid.NewGuid(), MdmReference);
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(issued.AccessToken);

        Assert.Equal(MdmReference, Assert.Single(jwt.Audiences));
        Assert.Equal("Diten.Platform", jwt.Claims.Single(x => x.Type == "service_name").Value);
    }

    // AC-8: the handler still maps an issuer refusal to 503 for the new pair.
    [Fact]
    public async Task Issuer_refusal_for_the_platform_client_maps_to_503()
    {
        var verifier = new ServiceClientCredentialVerifier();
        var identity = ReferenceClient(verifier, "svc-platform", "Diten.Platform");
        var tenantA = Guid.NewGuid();
        var invalidIssuer = new ServiceIdentityTokenIssuer(Options.Create(new ServiceIdentityTokenIssuerOptions
        {
            Issuer = "issuer",
            ActiveKeyId = "key",
            ActivePrivateKeyPem = "not-a-pem",
            TokenLifetimeSeconds = 300
        }), TimeProvider.System);
        var handler = new IssueServiceIdentityTokenHandler(
            new SingleIdentity(identity), new SingleGrant(tenantA, identity.Id, MdmReference), verifier,
            invalidIssuer, new AcceptingAudit(), TimeProvider.System);

        var response = await handler.Handle(
            new IssueServiceIdentityTokenCommand("svc-platform", "reference-secret", tenantA, MdmReference), CancellationToken.None);

        Assert.Equal(503, response.StatusCode);
        Assert.Null(response.Data);
    }

    private const string MdmReference = "TRUSTED_MDM_REFERENCE_CONSUMER";

    private static ServiceIdentityTokenIssuer RealIssuer(RSA rsa, DateTimeOffset now) =>
        new(Options.Create(new ServiceIdentityTokenIssuerOptions
        {
            Issuer = "https://auth.local",
            ActiveKeyId = "service-key-1",
            ActivePrivateKeyPem = rsa.ExportPkcs8PrivateKeyPem(),
            TokenLifetimeSeconds = 300
        }), new FrozenTimeProvider(now));

    private static ServiceClientIdentity ReferenceClient(
        ServiceClientCredentialVerifier verifier, string clientCode, string serviceName, string audience = MdmReference) => new()
    {
        // The registry creates declared clients under the id derived from the code (FU02 §F); FU08 pins `sub` to it.
        Id = ServiceClientIdentityIds.FromClientCode(clientCode),
        ClientCode = clientCode,
        ServiceName = serviceName,
        AllowedAudience = audience,
        ActiveCredentialHash = verifier.Hash("reference-secret"),
        ActiveCredentialVersion = "v1"
    };

    private sealed class SingleIdentity(ServiceClientIdentity identity) : IServiceClientIdentityRepository
    {
        public Task<ServiceClientIdentity?> GetByClientCodeAsync(string clientCode, CancellationToken ct) =>
            Task.FromResult(string.Equals(clientCode, identity.ClientCode, StringComparison.Ordinal) ? identity : null);
    }

    private sealed class SingleGrant(Guid tenantId, Guid identityId, string audience) : IServiceClientTenantGrantRepository
    {
        public Task<bool> HasEnabledGrantAsync(Guid requestedTenant, Guid serviceClientIdentityId, string requestedAudience, CancellationToken ct) =>
            Task.FromResult(requestedTenant == tenantId && serviceClientIdentityId == identityId
                && string.Equals(requestedAudience, audience, StringComparison.Ordinal));
    }

    private sealed class AcceptingAudit : IAuthAuditService
    {
        public Task WriteEmptyRoleLoginAsync(Guid userId, Guid tenantId, string email, CancellationToken ct = default) => Task.CompletedTask;
        public Task WriteAsync(string eventName, Guid? userId, Guid tenantId, string metadata, CancellationToken ct = default) => Task.CompletedTask;
        public Task<bool> WriteOnceAsync(Guid auditId, string eventName, Guid? userId, Guid tenantId, string metadata, CancellationToken ct = default) =>
            Task.FromResult(true);
    }
}

internal sealed class FrozenTimeProvider(DateTimeOffset now) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => now;
}
