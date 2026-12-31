using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using Diten.Platform.API.Configuration;
using Diten.Platform.API.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Moq;
using JsonWebToken = Microsoft.IdentityModel.JsonWebTokens.JsonWebToken;
using Xunit;

namespace Diten.Platform.Application.Tests.Security;

public sealed class TrustedServiceTokenValidationTests : IDisposable
{
    private const string Issuer = "https://auth.service.local";
    private readonly RSA _current = RSA.Create(2048);
    private readonly RSA _previous = RSA.Create(2048);
    private readonly TestTimeProvider _clock = new(DateTimeOffset.UtcNow);

    [Fact]
    public void Current_rs256_key_and_exact_claims_are_accepted()
    {
        var options = Options();
        var token = Token(_current, "current-key", SecurityAlgorithms.RsaSha256);

        var validation = Validate(token, options);

        Assert.True(TrustedServiceTokenValidationExtensions.HasExactServiceClaims(validation.Token, Issuer));
        Assert.True(TrustedServiceTokenValidationExtensions.HasExactServiceClaims(new JsonWebToken(token), Issuer));
        Assert.Equal("service", validation.Principal.Claims.Single(claim => claim.Type == "actor_type").Value);
        Assert.Equal("Diten.MDM", validation.Principal.Claims.Single(claim => claim.Type == "service_name").Value);
    }

    [Fact]
    public async Task Named_jwt_bearer_scheme_executes_signature_and_exact_claim_event_validation()
    {
        var options = Options();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                [$"{TrustedServiceTokenValidationOptions.SectionName}:Issuer"] = options.Issuer,
                [$"{TrustedServiceTokenValidationOptions.SectionName}:CurrentKeyId"] = options.CurrentKeyId,
                [$"{TrustedServiceTokenValidationOptions.SectionName}:CurrentPublicKeyPem"] = options.CurrentPublicKeyPem
            })
            .Build();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddAuthentication("HumanBearer");
        services.AddTrustedServiceTokenValidation(configuration, _clock);
        await using var provider = services.BuildServiceProvider();

        var accepted = await AuthenticateAsync(provider, Token(_current, "current-key", SecurityAlgorithms.RsaSha256));
        var rejected = await AuthenticateAsync(provider, Token(
            new SigningCredentials(
                new RsaSecurityKey(_current.ExportParameters(true)) { KeyId = "current-key" },
                SecurityAlgorithms.RsaSha256),
            lifetimeSeconds: 299));

        Assert.True(accepted.Succeeded);
        var acceptedClaims = Assert.IsAssignableFrom<ClaimsPrincipal>(accepted.Principal).Claims.ToArray();
        Assert.Equal(10, acceptedClaims.Length);
        Assert.Equal(
            new[] { "actor_type", "aud", "exp", "iat", "iss", "jti", "nbf", "service_name", "sub", "tenant_id" },
            acceptedClaims.Select(claim => claim.Type).Order(StringComparer.Ordinal));
        Assert.All(acceptedClaims.GroupBy(claim => claim.Type, StringComparer.Ordinal), group => Assert.Single(group));
        Assert.False(rejected.Succeeded);
    }

    [Fact]
    public async Task Workflow_scheme_accepts_only_workflow_audience_without_weakening_audit_scheme()
    {
        var options = Options();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                [$"{TrustedServiceTokenValidationOptions.SectionName}:Issuer"] = options.Issuer,
                [$"{TrustedServiceTokenValidationOptions.SectionName}:CurrentKeyId"] = options.CurrentKeyId,
                [$"{TrustedServiceTokenValidationOptions.SectionName}:CurrentPublicKeyPem"] = options.CurrentPublicKeyPem,
                ["JwtSettings:Issuer"] = "human-issuer",
                ["JwtSettings:Audience"] = "human-audience",
                ["JwtSettings:Secret"] = new string('s', 64),
                [$"{TrustedWorkflowStartAuthorizationOptions.SectionName}:Entries:0:ServiceName"] = "Diten.MDM"
            })
            .Build();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddAuthentication("HumanBearer");
        services.AddTrustedServiceTokenValidation(configuration, _clock);
        await using var provider = services.BuildServiceProvider();
        var token = Token(
            _current,
            "current-key",
            SecurityAlgorithms.RsaSha256,
            audience: TrustedServiceTokenValidationExtensions.WorkflowRequiredAudience);

        var workflow = await AuthenticateAsync(
            provider,
            token,
            TrustedServiceTokenValidationExtensions.WorkflowAuthenticationScheme);
        var audit = await AuthenticateAsync(
            provider,
            token,
            TrustedServiceTokenValidationExtensions.AuthenticationScheme);

        Assert.True(workflow.Succeeded);
        Assert.True(TrustedServiceTokenValidationExtensions.HasExactWorkflowServiceClaims(
            new JsonWebToken(token),
            Issuer,
            ["Diten.MDM"]));
        Assert.False(audit.Succeeded);
    }

    [Fact]
    public async Task Reference_data_scheme_accepts_only_reference_audience_without_weakening_other_schemes()
    {
        var options = Options();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                [$"{TrustedServiceTokenValidationOptions.SectionName}:Issuer"] = options.Issuer,
                [$"{TrustedServiceTokenValidationOptions.SectionName}:CurrentKeyId"] = options.CurrentKeyId,
                [$"{TrustedServiceTokenValidationOptions.SectionName}:CurrentPublicKeyPem"] = options.CurrentPublicKeyPem,
                ["JwtSettings:Issuer"] = "human-issuer",
                ["JwtSettings:Audience"] = "human-audience",
                ["JwtSettings:Secret"] = new string('s', 64)
            })
            .Build();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddAuthentication("HumanBearer");
        services.AddTrustedServiceTokenValidation(configuration, _clock);
        await using var provider = services.BuildServiceProvider();
        var token = Token(
            _current,
            "current-key",
            SecurityAlgorithms.RsaSha256,
            audience: TrustedServiceTokenValidationExtensions.ReferenceDataRequiredAudience);

        var reference = await AuthenticateAsync(
            provider,
            token,
            TrustedServiceTokenValidationExtensions.ReferenceDataAuthenticationScheme);
        var workflow = await AuthenticateAsync(
            provider,
            token,
            TrustedServiceTokenValidationExtensions.WorkflowAuthenticationScheme);
        var audit = await AuthenticateAsync(
            provider,
            token,
            TrustedServiceTokenValidationExtensions.AuthenticationScheme);

        Assert.True(reference.Succeeded);
        Assert.True(TrustedServiceTokenValidationExtensions.HasExactReferenceDataServiceClaims(
            new JsonWebToken(token),
            Issuer));
        Assert.False(workflow.Succeeded);
        Assert.False(audit.Succeeded);
    }

    private const string HrService = "Diten.Hr";

    private ServiceProvider ProviderWithWorkflowAllowList(params string[] serviceNames)
    {
        var options = Options();
        var values = new Dictionary<string, string?>
        {
            [$"{TrustedServiceTokenValidationOptions.SectionName}:Issuer"] = options.Issuer,
            [$"{TrustedServiceTokenValidationOptions.SectionName}:CurrentKeyId"] = options.CurrentKeyId,
            [$"{TrustedServiceTokenValidationOptions.SectionName}:CurrentPublicKeyPem"] = options.CurrentPublicKeyPem,
            ["JwtSettings:Issuer"] = "human-issuer",
            ["JwtSettings:Audience"] = "human-audience",
            ["JwtSettings:Secret"] = new string('s', 64)
        };
        for (var i = 0; i < serviceNames.Length; i++)
        {
            values[$"{TrustedWorkflowStartAuthorizationOptions.SectionName}:Entries:{i}:ServiceName"] = serviceNames[i];
        }

        var configuration = new ConfigurationBuilder().AddInMemoryCollection(values).Build();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddAuthentication("HumanBearer");
        services.AddTrustedServiceTokenValidation(configuration, _clock);
        return services.BuildServiceProvider();
    }

    private string WorkflowToken(string serviceName) => Token(
        _current,
        "current-key",
        SecurityAlgorithms.RsaSha256,
        replacedClaimType: "service_name",
        replacedClaimValue: serviceName,
        audience: TrustedServiceTokenValidationExtensions.WorkflowRequiredAudience);

    // MOD-0023-FU06 DL-1 AC-1 — the workflow scheme's service name comes from the allow-list, not from a constant.
    [Theory(DisplayName = "[MOD-0023-FU06:AC-1] workflow scheme accepts only a service name in the allow list")]
    [InlineData("Diten.MDM", true)]
    [InlineData(HrService, true)]
    [InlineData("Diten.Crm", false)]
    [InlineData("diten.hr", false)]
    [InlineData("Diten.Hr ", false)]
    public async Task AC1_workflow_scheme_accepts_only_a_service_name_in_the_allow_list(string tokenService, bool accepted)
    {
        await using var provider = ProviderWithWorkflowAllowList("Diten.MDM", HrService);

        var result = await AuthenticateAsync(
            provider,
            WorkflowToken(tokenService),
            TrustedServiceTokenValidationExtensions.WorkflowAuthenticationScheme);

        Assert.Equal(accepted, result.Succeeded);
    }

    [Fact(DisplayName = "[MOD-0023-FU06:AC-1] Diten MDM is no longer special for the workflow scheme")]
    public async Task AC1_Diten_MDM_is_no_longer_special_for_the_workflow_scheme()
    {
        await using var onlyHr = ProviderWithWorkflowAllowList(HrService);
        await using var empty = ProviderWithWorkflowAllowList();
        var mdmToken = WorkflowToken("Diten.MDM");
        const string scheme = TrustedServiceTokenValidationExtensions.WorkflowAuthenticationScheme;

        Assert.False((await AuthenticateAsync(onlyHr, mdmToken, scheme)).Succeeded);
        Assert.False((await AuthenticateAsync(empty, mdmToken, scheme)).Succeeded);
        Assert.True((await AuthenticateAsync(onlyHr, WorkflowToken(HrService), scheme)).Succeeded);
        Assert.False((await AuthenticateAsync(empty, WorkflowToken(HrService), scheme)).Succeeded);
    }

    [Fact(DisplayName = "[MOD-0023-FU06:AC-1] claim contract helper takes the allow list and still demands the exact claims")]
    public void AC1_claim_contract_helper_takes_the_allow_list_and_still_demands_the_exact_claims()
    {
        var token = new JsonWebToken(WorkflowToken(HrService));
        var withExtraClaim = new JsonWebToken(Token(
            _current, "current-key", SecurityAlgorithms.RsaSha256,
            replacedClaimType: "service_name", replacedClaimValue: HrService,
            additionalClaims: [new Claim("role", "Admin")],
            audience: TrustedServiceTokenValidationExtensions.WorkflowRequiredAudience));

        Assert.True(TrustedServiceTokenValidationExtensions.HasExactWorkflowServiceClaims(token, Issuer, [HrService]));
        Assert.False(TrustedServiceTokenValidationExtensions.HasExactWorkflowServiceClaims(token, Issuer, ["Diten.MDM"]));
        Assert.False(TrustedServiceTokenValidationExtensions.HasExactWorkflowServiceClaims(token, Issuer, []));
        Assert.False(TrustedServiceTokenValidationExtensions.HasExactWorkflowServiceClaims(withExtraClaim, Issuer, [HrService]));
    }

    // MOD-0023-FU06 DL-1 AC-2 (scheme part) — HR's name in the list is enough for the scheme; MDM's entries keep working.
    [Fact(DisplayName = "[MOD-0023-FU06:AC-2] hr service token is accepted beside the unchanged mdm entries")]
    public async Task AC2_hr_service_token_is_accepted_beside_the_unchanged_mdm_entries()
    {
        await using var provider = ProviderWithWorkflowAllowList("Diten.MDM", HrService);
        const string scheme = TrustedServiceTokenValidationExtensions.WorkflowAuthenticationScheme;

        var hr = await AuthenticateAsync(provider, WorkflowToken(HrService), scheme);
        var mdm = await AuthenticateAsync(provider, WorkflowToken("Diten.MDM"), scheme);

        Assert.True(hr.Succeeded);
        Assert.Equal(HrService, hr.Principal!.Claims.Single(c => c.Type == "service_name").Value);
        Assert.True(mdm.Succeeded);
    }

    // MOD-0023-FU06 DL-1 AC-3 — the other three audiences keep the "Diten.MDM" lock even when the workflow list names HR.
    [Theory(DisplayName = "[MOD-0023-FU06:AC-3] other three audiences refuse a non mdm service name even if it is in the workflow list")]
    [InlineData(HrService)]
    [InlineData("Diten.Crm")]
    public async Task AC3_other_three_audiences_refuse_a_non_mdm_service_name_even_if_it_is_in_the_workflow_list(string serviceName)
    {
        await using var provider = ProviderWithWorkflowAllowList("Diten.MDM", HrService);
        var schemes = new Dictionary<string, string>
        {
            [TrustedServiceTokenValidationExtensions.AuthenticationScheme] = TrustedServiceTokenValidationExtensions.RequiredAudience,
            [TrustedServiceTokenValidationExtensions.ReferenceDataAuthenticationScheme] = TrustedServiceTokenValidationExtensions.ReferenceDataRequiredAudience,
            [TrustedServiceTokenValidationExtensions.DocumentRepositoryAuthenticationScheme] = TrustedServiceTokenValidationExtensions.DocumentRepositoryRequiredAudience
        };

        foreach (var (scheme, audience) in schemes)
        {
            var other = Token(_current, "current-key", SecurityAlgorithms.RsaSha256,
                replacedClaimType: "service_name", replacedClaimValue: serviceName, audience: audience);
            var mdm = Token(_current, "current-key", SecurityAlgorithms.RsaSha256, audience: audience);

            Assert.False((await AuthenticateAsync(provider, other, scheme)).Succeeded, $"{serviceName} on {scheme}");
            Assert.True((await AuthenticateAsync(provider, mdm, scheme)).Succeeded, $"Diten.MDM on {scheme}");
        }
    }

    // MOD-0262-FU01 DL-2 (AC-15) — the fifth scheme: four-way audience separation, then each rejection as its own case.
    [Fact]
    public async Task Document_repository_scheme_and_the_three_other_service_schemes_refuse_each_others_tokens()
    {
        await using var provider = await DocumentRepositoryProviderAsync();
        var audiences = new Dictionary<string, string>
        {
            [TrustedServiceTokenValidationExtensions.DocumentRepositoryAuthenticationScheme] = TrustedServiceTokenValidationExtensions.DocumentRepositoryRequiredAudience,
            [TrustedServiceTokenValidationExtensions.WorkflowAuthenticationScheme] = TrustedServiceTokenValidationExtensions.WorkflowRequiredAudience,
            [TrustedServiceTokenValidationExtensions.AuthenticationScheme] = TrustedServiceTokenValidationExtensions.RequiredAudience,
            [TrustedServiceTokenValidationExtensions.ReferenceDataAuthenticationScheme] = TrustedServiceTokenValidationExtensions.ReferenceDataRequiredAudience
        };

        foreach (var (scheme, audience) in audiences)
        {
            var token = Token(_current, "current-key", SecurityAlgorithms.RsaSha256, audience: audience);
            foreach (var other in audiences.Keys)
            {
                var result = await AuthenticateAsync(provider, token, other);
                Assert.True(result.Succeeded == (other == scheme), $"{audience} token on {other}");
            }
        }

        Assert.True(TrustedServiceTokenValidationExtensions.HasExactDocumentRepositoryServiceClaims(
            new JsonWebToken(Token(_current, "current-key", SecurityAlgorithms.RsaSha256,
                audience: TrustedServiceTokenValidationExtensions.DocumentRepositoryRequiredAudience)), Issuer));
    }

    [Theory]
    [InlineData("hs256")]
    [InlineData("none")]
    [InlineData("expired")]
    [InlineData("extra-claim")]
    [InlineData("service-name")]
    public async Task Document_repository_scheme_refuses_each_broken_token(string kind)
    {
        await using var provider = await DocumentRepositoryProviderAsync();
        const string audience = TrustedServiceTokenValidationExtensions.DocumentRepositoryRequiredAudience;
        var token = kind switch
        {
            "hs256" => Token(new SigningCredentials(new SymmetricSecurityKey(new byte[64]) { KeyId = "current-key" }, SecurityAlgorithms.HmacSha256), audience: audience),
            "none" => Token((SigningCredentials?)null, audience: audience),
            "expired" => Token(_current, "current-key", SecurityAlgorithms.RsaSha256, audience: audience, issuedAtOffsetSeconds: -900),
            "extra-claim" => Token(_current, "current-key", SecurityAlgorithms.RsaSha256, audience: audience, additionalClaims: [new Claim("permission", "platform.document-repository.manage")]),
            _ => Token(_current, "current-key", SecurityAlgorithms.RsaSha256, audience: audience, replacedClaimType: "service_name", replacedClaimValue: "Diten.Crm")
        };

        var result = await AuthenticateAsync(provider, token, TrustedServiceTokenValidationExtensions.DocumentRepositoryAuthenticationScheme);

        Assert.False(result.Succeeded);
    }

    private async Task<ServiceProvider> DocumentRepositoryProviderAsync()
    {
        var options = Options();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                [$"{TrustedServiceTokenValidationOptions.SectionName}:Issuer"] = options.Issuer,
                [$"{TrustedServiceTokenValidationOptions.SectionName}:CurrentKeyId"] = options.CurrentKeyId,
                [$"{TrustedServiceTokenValidationOptions.SectionName}:CurrentPublicKeyPem"] = options.CurrentPublicKeyPem,
                [$"{TrustedWorkflowStartAuthorizationOptions.SectionName}:Entries:0:ServiceName"] = "Diten.MDM"
            })
            .Build();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddAuthentication("HumanBearer");
        services.AddTrustedServiceTokenValidation(configuration, _clock);
        await Task.CompletedTask;
        return services.BuildServiceProvider();
    }

    [Fact]
    public async Task Delegated_user_scheme_reads_only_exact_delegated_header_and_validates_human_jwt()
    {
        const string secret = "delegated-user-secret-with-at-least-thirty-two-bytes";
        const string humanIssuer = "https://auth.human.local";
        const string humanAudience = "diten-platform";
        var options = Options();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                [$"{TrustedServiceTokenValidationOptions.SectionName}:Issuer"] = options.Issuer,
                [$"{TrustedServiceTokenValidationOptions.SectionName}:CurrentKeyId"] = options.CurrentKeyId,
                [$"{TrustedServiceTokenValidationOptions.SectionName}:CurrentPublicKeyPem"] = options.CurrentPublicKeyPem,
                ["JwtSettings:Issuer"] = humanIssuer,
                ["JwtSettings:Audience"] = humanAudience,
                ["JwtSettings:Secret"] = secret
            })
            .Build();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddAuthentication("HumanBearer");
        services.AddTrustedServiceTokenValidation(configuration, _clock);
        await using var provider = services.BuildServiceProvider();
        var now = DateTime.UtcNow;
        var jwt = new JwtSecurityToken(
            humanIssuer,
            humanAudience,
            [
                new Claim(JwtRegisteredClaimNames.Sub, Guid.NewGuid().ToString("D")),
                new Claim("tenant_id", Guid.NewGuid().ToString("D")),
                new Claim("actor_type", "tenant_user")
            ],
            now,
            now.AddMinutes(5),
            new SigningCredentials(
                new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(secret)),
                SecurityAlgorithms.HmacSha256));
        var token = new JwtSecurityTokenHandler().WriteToken(jwt);

        var accepted = await AuthenticateDelegatedAsync(provider, token, useDelegatedHeader: true);
        var authorizationFallback = await AuthenticateDelegatedAsync(provider, token, useDelegatedHeader: false);

        Assert.True(accepted.Succeeded);
        Assert.False(authorizationFallback.Succeeded);
    }

    [Fact]
    public void Previous_key_is_accepted_only_strictly_before_overlap_expiry()
    {
        var options = Options(previousValidUntilUtc: _clock.GetUtcNow().AddMinutes(1));
        var token = Token(_previous, "previous-key", SecurityAlgorithms.RsaSha256);

        Assert.True(TrustedServiceTokenValidationExtensions.HasExactServiceClaims(Validate(token, options).Token, Issuer));

        _clock.Advance(TimeSpan.FromMinutes(1));
        Assert.Throws<SecurityTokenSignatureKeyNotFoundException>(() => Validate(token, options));
    }

    [Fact]
    public void Unknown_kid_is_rejected()
    {
        var token = Token(_current, "unknown-key", SecurityAlgorithms.RsaSha256);

        Assert.Throws<SecurityTokenSignatureKeyNotFoundException>(() => Validate(token, Options()));
    }

    [Fact]
    public void Missing_kid_is_rejected()
    {
        var token = Token(new SigningCredentials(
            new RsaSecurityKey(_current.ExportParameters(true)),
            SecurityAlgorithms.RsaSha256));

        Assert.Throws<SecurityTokenSignatureKeyNotFoundException>(() => Validate(token, Options()));
    }

    [Fact]
    public void Hs256_algorithm_confusion_is_rejected()
    {
        var signingKey = new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(64)) { KeyId = "current-key" };
        var token = Token(new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256));

        Assert.ThrowsAny<SecurityTokenException>(() => Validate(token, Options()));
    }

    [Fact]
    public void Unsigned_none_token_is_rejected()
    {
        var token = Token(signingCredentials: null);

        Assert.Throws<SecurityTokenInvalidSignatureException>(() => Validate(token, Options()));
    }

    [Theory]
    [InlineData("actor_type", "human")]
    [InlineData("service_name", "Other.Service")]
    [InlineData("tenant_id", "00000000-0000-0000-0000-000000000000")]
    [InlineData("sub", "not-a-guid")]
    public void Wrong_exact_service_claim_is_rejected(string claimType, string claimValue)
    {
        var token = Token(_current, "current-key", SecurityAlgorithms.RsaSha256, claimType, claimValue);
        var validation = Validate(token, Options());

        Assert.False(TrustedServiceTokenValidationExtensions.HasExactServiceClaims(validation.Token, Issuer));
    }

    [Fact]
    public void Duplicate_tenant_or_user_authorization_claim_is_rejected()
    {
        var duplicateTenant = Token(
            _current,
            "current-key",
            SecurityAlgorithms.RsaSha256,
            additionalClaims: [new Claim("tenant_id", Guid.NewGuid().ToString("D"))]);
        var role = Token(
            _current,
            "current-key",
            SecurityAlgorithms.RsaSha256,
            additionalClaims: [new Claim("role", "Admin")]);

        Assert.False(TrustedServiceTokenValidationExtensions.HasExactServiceClaims(
            Validate(duplicateTenant, Options()).Token, Issuer));
        Assert.False(TrustedServiceTokenValidationExtensions.HasExactServiceClaims(
            Validate(role, Options()).Token, Issuer));
    }

    [Theory]
    [InlineData(299, 0)]
    [InlineData(301, 0)]
    [InlineData(300, -1)]
    public void Signed_token_with_non_exact_ttl_or_iat_nbf_pair_is_rejected(int lifetimeSeconds, int issuedAtOffsetSeconds)
    {
        var token = Token(
            new SigningCredentials(
                new RsaSecurityKey(_current.ExportParameters(true)) { KeyId = "current-key" },
                SecurityAlgorithms.RsaSha256),
            lifetimeSeconds: lifetimeSeconds,
            issuedAtOffsetSeconds: issuedAtOffsetSeconds);

        var validation = Validate(token, Options());

        Assert.False(TrustedServiceTokenValidationExtensions.HasExactServiceClaims(validation.Token, Issuer));
    }

    [Fact]
    public void Wrong_issuer_or_audience_is_rejected_by_cryptographic_validation_contract()
    {
        var wrongIssuer = Token(_current, "current-key", SecurityAlgorithms.RsaSha256, issuer: "https://other.local");
        var wrongAudience = Token(_current, "current-key", SecurityAlgorithms.RsaSha256, audience: "OTHER_AUDIENCE");

        Assert.Throws<SecurityTokenInvalidIssuerException>(() => Validate(wrongIssuer, Options()));
        Assert.Throws<SecurityTokenInvalidAudienceException>(() => Validate(wrongAudience, Options()));
    }

    [Fact]
    public void Malformed_or_private_key_configuration_fails_closed()
    {
        var duplicateKids = Options();
        duplicateKids.PreviousKeyId = duplicateKids.CurrentKeyId;
        duplicateKids.PreviousPublicKeyPem = _previous.ExportSubjectPublicKeyInfoPem();
        duplicateKids.PreviousValidUntilUtc = _clock.GetUtcNow().AddMinutes(1);

        var privateKey = Options();
        privateKey.CurrentPublicKeyPem = _current.ExportPkcs8PrivateKeyPem();

        var incompletePrevious = Options();
        incompletePrevious.PreviousKeyId = "previous-key";

        Assert.Throws<InvalidOperationException>(() => Parameters(duplicateKids));
        Assert.Throws<InvalidOperationException>(() => Parameters(privateKey));
        Assert.Throws<InvalidOperationException>(() => Parameters(incompletePrevious));
    }

    [Fact]
    public void Missing_validator_configuration_fails_closed()
    {
        Assert.Throws<InvalidOperationException>(() => Parameters(new TrustedServiceTokenValidationOptions()));
    }

    [Fact]
    public void Rsa_key_smaller_than_2048_bits_fails_closed()
    {
        using var weakKey = RSA.Create(1024);
        var options = Options();
        options.CurrentPublicKeyPem = weakKey.ExportSubjectPublicKeyInfoPem();

        Assert.Throws<InvalidOperationException>(() => Parameters(options));
    }

    [Fact]
    public void Previous_key_overlap_boundary_must_be_utc()
    {
        var options = Options();
        options.PreviousKeyId = "previous-key";
        options.PreviousPublicKeyPem = _previous.ExportSubjectPublicKeyInfoPem();
        options.PreviousValidUntilUtc = new DateTimeOffset(2026, 8, 28, 12, 0, 0, TimeSpan.FromHours(3));

        Assert.Throws<InvalidOperationException>(() => Parameters(options));
    }

    public void Dispose()
    {
        _current.Dispose();
        _previous.Dispose();
    }

    private TrustedServiceTokenValidationOptions Options(DateTimeOffset? previousValidUntilUtc = null) => new()
    {
        Issuer = Issuer,
        CurrentKeyId = "current-key",
        CurrentPublicKeyPem = _current.ExportSubjectPublicKeyInfoPem(),
        PreviousKeyId = previousValidUntilUtc is null ? null : "previous-key",
        PreviousPublicKeyPem = previousValidUntilUtc is null ? null : _previous.ExportSubjectPublicKeyInfoPem(),
        PreviousValidUntilUtc = previousValidUntilUtc
    };

    private TokenValidationParameters Parameters(TrustedServiceTokenValidationOptions options) =>
        TrustedServiceTokenValidationExtensions.CreateTokenValidationParameters(options, _clock);

    private (ClaimsPrincipal Principal, SecurityToken Token) Validate(
        string token,
        TrustedServiceTokenValidationOptions options)
    {
        var principal = new JwtSecurityTokenHandler().ValidateToken(token, Parameters(options), out var validatedToken);
        return (principal, validatedToken);
    }

    // MOD-0290-FU04 S2 FIX1 item 1 (MDM's approval worker): the item-universal endpoint with Platform's REAL reference-data
    // validator — MDM's service token for a tenant (actor_type service, Diten.MDM, TRUSTED_REFERENCE_DATA_CONSUMER) resolves
    // under that tenant; the same call without a token is 401. Only the resolver credential and the human-token path are
    // stand-ins (neither is under test here).
    [Theory]
    [InlineData(true, 200)]
    [InlineData(false, 401)]
    public async Task Mdm_service_token_reaches_the_item_lists_under_its_tenant_and_no_token_is_401(bool withToken, int status)
    {
        var options = Options();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                [$"{TrustedServiceTokenValidationOptions.SectionName}:Issuer"] = options.Issuer,
                [$"{TrustedServiceTokenValidationOptions.SectionName}:CurrentKeyId"] = options.CurrentKeyId,
                [$"{TrustedServiceTokenValidationOptions.SectionName}:CurrentPublicKeyPem"] = options.CurrentPublicKeyPem
            })
            .Build();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddAuthentication("HumanBearer");
        services.AddTrustedServiceTokenValidation(configuration, _clock);
        await using var provider = services.BuildServiceProvider();
        await using var scope = provider.CreateAsyncScope();
        var tenant = Guid.NewGuid();
        var http = new DefaultHttpContext { RequestServices = scope.ServiceProvider };
        http.Request.Headers[Diten.Platform.API.Controllers.Internal.InternalBusinessReferenceDataController.CredentialIdHeader] = "resolver-id";
        http.Request.Headers[Diten.Platform.API.Controllers.Internal.InternalBusinessReferenceDataController.CredentialSecretHeader] = "resolver-secret";
        http.Request.Headers[Diten.Platform.API.Controllers.Internal.InternalBusinessReferenceDataController.AudienceHeader] = "VERIFIED_GSKU_RESOLVE";
        if (withToken)
            http.Request.Headers.Authorization = "Bearer " + Token(_current, "current-key", SecurityAlgorithms.RsaSha256,
                replacedClaimType: "tenant_id", replacedClaimValue: tenant.ToString("D"),
                audience: TrustedServiceTokenValidationExtensions.ReferenceDataRequiredAudience);

        var tenants = new Diten.Platform.Common.Tenancy.TenantContext();
        Guid? resolvedUnder = null;
        var mediator = new Moq.Mock<MediatR.IMediator>(Moq.MockBehavior.Strict);
        mediator.Setup(x => x.Send(Moq.It.IsAny<Diten.Platform.Application.Features.BusinessReferenceData.Queries.ResolveItemUniversalReferenceDataQuery>(),
                Moq.It.IsAny<CancellationToken>()))
            .Callback(() => resolvedUnder = tenants.TenantId)
            .ReturnsAsync(Diten.Platform.Application.Common.Response<Diten.Platform.Application.Features.BusinessReferenceData.Models.ItemUniversalResolveResult>
                .Success(new Diten.Platform.Application.Features.BusinessReferenceData.Models.ItemUniversalResolveResult([], [])));
        var credential = new Moq.Mock<IVerifiedGskuResolverCredentialAuthenticator>(Moq.MockBehavior.Strict);
        credential.Setup(x => x.Authenticate("resolver-id", "resolver-secret", "VERIFIED_GSKU_RESOLVE"))
            .Returns(new VerifiedGskuResolverCredentialAuthenticationResult(true, false, "DITENMDMSERVICE", "VERIFIED_GSKU_RESOLVE"));
        var human = new Moq.Mock<IVerifiedGskuResolverJwtTenantContext>(Moq.MockBehavior.Strict);
        human.Setup(x => x.ResolveAsync(Moq.It.IsAny<HttpContext>())).ReturnsAsync(VerifiedGskuResolverJwtTenantResult.Unauthenticated);
        var controller = new Diten.Platform.API.Controllers.Internal.InternalItemUniversalReferenceDataController(
            mediator.Object, credential.Object, human.Object, tenants, new VerifiedReferenceDataServiceTenantContext())
        {
            ControllerContext = new Microsoft.AspNetCore.Mvc.ControllerContext { HttpContext = http }
        };

        var result = await controller.Resolve(new Diten.Platform.API.Models.BusinessReferenceData.ItemUniversalResolveRequest
        {
            Selections = [new() { SetCode = "item-uom", ValueCode = "KGM", ResolutionMode = "LATEST" }]
        }, CancellationToken.None);

        Assert.Equal(status, result is Microsoft.AspNetCore.Mvc.ObjectResult objectResult ? objectResult.StatusCode ?? 200 : 200);
        Assert.Equal(withToken ? tenant : null, resolvedUnder);
    }

    private static async Task<AuthenticateResult> AuthenticateAsync(
        IServiceProvider provider,
        string token,
        string scheme = TrustedServiceTokenValidationExtensions.AuthenticationScheme)
    {
        await using var scope = provider.CreateAsyncScope();
        var context = new DefaultHttpContext { RequestServices = scope.ServiceProvider };
        context.Request.Headers.Authorization = $"Bearer {token}";
        return await context.AuthenticateAsync(scheme);
    }

    private static async Task<AuthenticateResult> AuthenticateDelegatedAsync(
        IServiceProvider provider,
        string token,
        bool useDelegatedHeader)
    {
        await using var scope = provider.CreateAsyncScope();
        var context = new DefaultHttpContext { RequestServices = scope.ServiceProvider };
        if (useDelegatedHeader)
        {
            context.Request.Headers[TrustedServiceTokenValidationExtensions.DelegatedAuthorizationHeader] =
                $"Bearer {token}";
        }
        else
        {
            context.Request.Headers.Authorization = $"Bearer {token}";
        }

        return await context.AuthenticateAsync(
            TrustedServiceTokenValidationExtensions.WorkflowDelegatedUserAuthenticationScheme);
    }

    private string Token(
        RSA key,
        string keyId,
        string algorithm,
        string? replacedClaimType = null,
        string? replacedClaimValue = null,
        IEnumerable<Claim>? additionalClaims = null,
        string issuer = Issuer,
        string audience = TrustedServiceTokenValidationExtensions.RequiredAudience,
        int lifetimeSeconds = 300,
        int issuedAtOffsetSeconds = 0) =>
        Token(
            new SigningCredentials(
                new RsaSecurityKey(key.ExportParameters(true)) { KeyId = keyId },
                algorithm),
            replacedClaimType,
            replacedClaimValue,
            additionalClaims,
            issuer,
            audience,
            lifetimeSeconds,
            issuedAtOffsetSeconds);

    private string Token(
        SigningCredentials? signingCredentials,
        string? replacedClaimType = null,
        string? replacedClaimValue = null,
        IEnumerable<Claim>? additionalClaims = null,
        string issuer = Issuer,
        string audience = TrustedServiceTokenValidationExtensions.RequiredAudience,
        int lifetimeSeconds = 300,
        int issuedAtOffsetSeconds = 0)
    {
        var now = DateTimeOffset.UtcNow;
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, Guid.NewGuid().ToString("D")),
            new("actor_type", "service"),
            new("service_name", TrustedServiceTokenValidationExtensions.RequiredServiceName),
            new("tenant_id", Guid.NewGuid().ToString("D")),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("D")),
            new(JwtRegisteredClaimNames.Iat, now.AddSeconds(issuedAtOffsetSeconds).ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64)
        };

        if (replacedClaimType is not null)
        {
            var index = claims.FindIndex(claim => string.Equals(claim.Type, replacedClaimType, StringComparison.Ordinal));
            Assert.True(index >= 0);
            claims[index] = new Claim(replacedClaimType, replacedClaimValue!);
        }

        if (additionalClaims is not null)
        {
            claims.AddRange(additionalClaims);
        }

        var jwt = new JwtSecurityToken(
            issuer,
            audience,
            claims,
            now.UtcDateTime,
            now.AddSeconds(lifetimeSeconds).UtcDateTime,
            signingCredentials);
        return new JwtSecurityTokenHandler().WriteToken(jwt);
    }

    private sealed class TestTimeProvider(DateTimeOffset now) : TimeProvider
    {
        private DateTimeOffset _now = now;
        public override DateTimeOffset GetUtcNow() => _now;
        public void Advance(TimeSpan amount) => _now = _now.Add(amount);
    }
}
