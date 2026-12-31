using System.IdentityModel.Tokens.Jwt;
using System.Globalization;
using System.Security.Claims;
using System.Security.Cryptography;
using Diten.BuildingBlocks.Security.Secrets;
using Diten.Platform.API.Configuration;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using JsonWebToken = Microsoft.IdentityModel.JsonWebTokens.JsonWebToken;

namespace Diten.Platform.API.Security;

public static class TrustedServiceTokenValidationExtensions
{
    public const string AuthenticationScheme = "TrustedServiceToken";
    public const string RequiredAudience = "TRUSTED_AUDIT_SOURCE_INGEST";
    public const string RequiredServiceName = "Diten.MDM";
    public const string WorkflowAuthenticationScheme = "TrustedWorkflowConsumerService";
    public const string WorkflowDelegatedUserAuthenticationScheme = "TrustedWorkflowDelegatedUser";
    public const string WorkflowRequiredAudience = "TRUSTED_WORKFLOW_CONSUMER";
    public const string ReferenceDataAuthenticationScheme = "TrustedReferenceDataConsumerService";
    public const string ReferenceDataRequiredAudience = "TRUSTED_REFERENCE_DATA_CONSUMER";

    /// <summary>
    /// MOD-0262-FU01 DL-2 — the fifth JWT scheme / fourth service audience. Not bound to a controller by attribute: the
    /// trusted document repository executor calls it with <c>AuthenticateAsync</c> (r4, F-1).
    /// </summary>
    public const string DocumentRepositoryAuthenticationScheme = "TrustedDocumentRepositoryConsumerService";
    public const string DocumentRepositoryRequiredAudience = "TRUSTED_DOCUMENT_REPOSITORY_CONSUMER";
    public const string DelegatedAuthorizationHeader = "X-Delegated-Authorization";

    private static readonly HashSet<string> RequiredClaimTypes = new(StringComparer.Ordinal)
    {
        JwtRegisteredClaimNames.Iss,
        JwtRegisteredClaimNames.Aud,
        JwtRegisteredClaimNames.Sub,
        "actor_type",
        "service_name",
        "tenant_id",
        JwtRegisteredClaimNames.Jti,
        JwtRegisteredClaimNames.Iat,
        JwtRegisteredClaimNames.Nbf,
        JwtRegisteredClaimNames.Exp
    };

    public static AuthenticationBuilder AddTrustedServiceTokenValidation(
        this IServiceCollection services,
        IConfiguration configuration,
        TimeProvider? timeProvider = null)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.Configure<TrustedServiceTokenValidationOptions>(
            configuration.GetSection(TrustedServiceTokenValidationOptions.SectionName));

        var clock = timeProvider ?? TimeProvider.System;
        return new AuthenticationBuilder(services)
            .AddJwtBearer(AuthenticationScheme, options =>
            {
                options.MapInboundClaims = false;
                var validationOptions = configuration
                    .GetSection(TrustedServiceTokenValidationOptions.SectionName)
                    .Get<TrustedServiceTokenValidationOptions>() ?? new TrustedServiceTokenValidationOptions();
                options.TokenValidationParameters = CreateTokenValidationParameters(validationOptions, clock);
                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = context =>
                    {
                        if (context.Principal?.Identity?.IsAuthenticated != true
                            || !HasExactServiceClaims(context.SecurityToken, validationOptions.Issuer))
                        {
                            context.Fail("The service identity token claim contract is invalid.");
                        }

                        return Task.CompletedTask;
                    }
                };
            })
            .AddJwtBearer(WorkflowAuthenticationScheme, options =>
            {
                options.MapInboundClaims = false;
                var validationOptions = configuration
                    .GetSection(TrustedServiceTokenValidationOptions.SectionName)
                    .Get<TrustedServiceTokenValidationOptions>() ?? new TrustedServiceTokenValidationOptions();
                options.TokenValidationParameters = CreateTokenValidationParameters(
                    validationOptions,
                    clock,
                    WorkflowRequiredAudience);
                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = context =>
                    {
                        if (context.Principal?.Identity?.IsAuthenticated != true
                            || !HasExactWorkflowServiceClaims(
                                context.SecurityToken,
                                validationOptions.Issuer,
                                ReadWorkflowAllowedServiceNames(configuration)))
                        {
                            context.Fail("The trusted workflow service identity token claim contract is invalid.");
                        }

                        return Task.CompletedTask;
                    }
                };
            })
            .AddJwtBearer(ReferenceDataAuthenticationScheme, options =>
            {
                options.MapInboundClaims = false;
                var validationOptions = configuration
                    .GetSection(TrustedServiceTokenValidationOptions.SectionName)
                    .Get<TrustedServiceTokenValidationOptions>() ?? new TrustedServiceTokenValidationOptions();
                options.TokenValidationParameters = CreateTokenValidationParameters(
                    validationOptions,
                    clock,
                    ReferenceDataRequiredAudience);
                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = context =>
                    {
                        if (context.Principal?.Identity?.IsAuthenticated != true
                            || !HasExactReferenceDataServiceClaims(context.SecurityToken, validationOptions.Issuer))
                        {
                            context.Fail("The trusted reference-data service identity token claim contract is invalid.");
                        }

                        return Task.CompletedTask;
                    }
                };
            })
            .AddJwtBearer(DocumentRepositoryAuthenticationScheme, options =>
            {
                options.MapInboundClaims = false;
                var validationOptions = configuration
                    .GetSection(TrustedServiceTokenValidationOptions.SectionName)
                    .Get<TrustedServiceTokenValidationOptions>() ?? new TrustedServiceTokenValidationOptions();
                options.TokenValidationParameters = CreateTokenValidationParameters(
                    validationOptions,
                    clock,
                    DocumentRepositoryRequiredAudience);
                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = context =>
                    {
                        if (context.Principal?.Identity?.IsAuthenticated != true
                            || !HasExactDocumentRepositoryServiceClaims(context.SecurityToken, validationOptions.Issuer))
                        {
                            context.Fail("The trusted document repository service identity token claim contract is invalid.");
                        }

                        return Task.CompletedTask;
                    }
                };
            })
            .AddJwtBearer(WorkflowDelegatedUserAuthenticationScheme, options =>
            {
                options.MapInboundClaims = false;
                options.TokenValidationParameters = CreateDelegatedUserTokenValidationParameters(configuration);
                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var values = context.Request.Headers[DelegatedAuthorizationHeader];
                        if (values.Count == 1 && TryReadExactBearer(values[0], out var token))
                        {
                            context.Token = token;
                        }
                        else
                        {
                            context.NoResult();
                        }

                        return Task.CompletedTask;
                    }
                };
            });
    }

    public static TokenValidationParameters CreateTokenValidationParameters(
        TrustedServiceTokenValidationOptions options,
        TimeProvider timeProvider) =>
        CreateTokenValidationParameters(options, timeProvider, RequiredAudience);

    public static TokenValidationParameters CreateTokenValidationParameters(
        TrustedServiceTokenValidationOptions options,
        TimeProvider timeProvider,
        string requiredAudience)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(timeProvider);

        if (!IsExactIdentifier(requiredAudience))
        {
            throw new InvalidOperationException("Trusted service token audience is invalid.");
        }

        if (!IsExactIdentifier(options.Issuer, 256))
        {
            throw new InvalidOperationException("Trusted service token issuer configuration is invalid.");
        }

        var currentKey = CreatePublicKey(options.CurrentKeyId, options.CurrentPublicKeyPem);
        var hasAnyPreviousFact = options.PreviousKeyId is not null
            || options.PreviousPublicKeyPem is not null
            || options.PreviousValidUntilUtc is not null;
        RsaSecurityKey? previousKey = null;
        if (hasAnyPreviousFact)
        {
            if (options.PreviousValidUntilUtc is null
                || options.PreviousValidUntilUtc.Value.Offset != TimeSpan.Zero)
            {
                throw new InvalidOperationException("Trusted service token previous-key configuration is incomplete.");
            }

            previousKey = CreatePublicKey(options.PreviousKeyId, options.PreviousPublicKeyPem);
            if (string.Equals(currentKey.KeyId, previousKey.KeyId, StringComparison.Ordinal))
            {
                throw new InvalidOperationException("Trusted service token key identifiers must be distinct.");
            }
        }

        return new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = options.Issuer,
            ValidateAudience = true,
            ValidAudience = requiredAudience,
            ValidateLifetime = true,
            RequireExpirationTime = true,
            RequireSignedTokens = true,
            ValidateIssuerSigningKey = true,
            ClockSkew = JwtValidationDefaults.ClockSkew,
            ValidAlgorithms = [SecurityAlgorithms.RsaSha256],
            NameClaimType = JwtRegisteredClaimNames.Sub,
            RoleClaimType = "service_identity_role_forbidden",
            AlgorithmValidator = static (algorithm, _, _, _) =>
                string.Equals(algorithm, SecurityAlgorithms.RsaSha256, StringComparison.Ordinal),
            IssuerSigningKeyResolver = (_, _, keyId, _) =>
            {
                if (!IsExactIdentifier(keyId))
                {
                    return [];
                }

                if (string.Equals(keyId, currentKey.KeyId, StringComparison.Ordinal))
                {
                    return [currentKey];
                }

                if (previousKey is not null
                    && options.PreviousValidUntilUtc is { } previousValidUntilUtc
                    && timeProvider.GetUtcNow() < previousValidUntilUtc
                    && string.Equals(keyId, previousKey.KeyId, StringComparison.Ordinal))
                {
                    return [previousKey];
                }

                return [];
            }
        };
    }

    public static bool HasExactServiceClaims(SecurityToken? securityToken, string issuer)
        => HasExactServiceClaims(securityToken, issuer, RequiredAudience, IsRequiredServiceName);

    /// <summary>
    /// Shape-only check of a workflow-audience token: the exact claim contract with ONE well-formed <c>service_name</c>, whatever
    /// its value. It does NOT decide whether that service may call; the authentication scheme uses the allow-list overload
    /// below. Kept (MOD-0023-FU06 DL-1) so the Auth trust-chain test project, which only checks the claim contract, still compiles.
    /// </summary>
    public static bool HasExactWorkflowServiceClaims(SecurityToken? securityToken, string issuer)
        => HasExactServiceClaims(
            securityToken,
            issuer,
            WorkflowRequiredAudience,
            TrustedWorkflowStartAuthorizationOptionsValidator.IsValidServiceName);

    /// <summary>
    /// MOD-0023-FU06 DL-1 — the workflow audience no longer pins the service name to <see cref="RequiredServiceName"/>:
    /// the token's single <c>service_name</c> must equal the service name of an entry in the
    /// <c>TrustedWorkflowStartAuthorization</c> allow-list (<paramref name="allowedServiceNames"/>). An empty list accepts nothing.
    /// </summary>
    public static bool HasExactWorkflowServiceClaims(
        SecurityToken? securityToken,
        string issuer,
        IReadOnlyCollection<string> allowedServiceNames)
    {
        ArgumentNullException.ThrowIfNull(allowedServiceNames);
        return HasExactServiceClaims(
            securityToken,
            issuer,
            WorkflowRequiredAudience,
            name => allowedServiceNames.Contains(name, StringComparer.Ordinal));
    }

    /// <summary>
    /// Reads the allow-listed service names from configuration (the same section the start policy binds). Entries whose
    /// service name is not a valid exact name are ignored here; start-up validation refuses such a configuration anyway.
    /// </summary>
    internal static IReadOnlyCollection<string> ReadWorkflowAllowedServiceNames(IConfiguration configuration)
    {
        var options = configuration
            .GetSection(TrustedWorkflowStartAuthorizationOptions.SectionName)
            .Get<TrustedWorkflowStartAuthorizationOptions>();
        return (options?.Entries ?? [])
            .Select(entry => entry?.ServiceName)
            .Where(TrustedWorkflowStartAuthorizationOptionsValidator.IsValidServiceName)
            .Select(name => name!)
            .ToHashSet(StringComparer.Ordinal);
    }

    public static bool HasExactReferenceDataServiceClaims(SecurityToken? securityToken, string issuer)
        => HasExactServiceClaims(securityToken, issuer, ReferenceDataRequiredAudience, IsRequiredServiceName);

    public static bool HasExactDocumentRepositoryServiceClaims(SecurityToken? securityToken, string issuer)
        => HasExactServiceClaims(securityToken, issuer, DocumentRepositoryRequiredAudience, IsRequiredServiceName);

    private static bool IsRequiredServiceName(string name) =>
        string.Equals(name, RequiredServiceName, StringComparison.Ordinal);

    private static bool HasExactServiceClaims(
        SecurityToken? securityToken,
        string issuer,
        string requiredAudience,
        Func<string, bool> serviceNameAccepted)
    {
        if (!IsExactIdentifier(issuer, 256) || !IsExactIdentifier(requiredAudience))
        {
            return false;
        }

        var claims = securityToken switch
        {
            JwtSecurityToken jwt => jwt.Claims.ToArray(),
            JsonWebToken jwt => jwt.Claims.ToArray(),
            _ => []
        };
        if (claims.Length != RequiredClaimTypes.Count
            || claims.Any(claim => !RequiredClaimTypes.Contains(claim.Type)))
        {
            return false;
        }

        if (!HasOneInteger(claims, JwtRegisteredClaimNames.Iat, out var issuedAt)
            || !HasOneInteger(claims, JwtRegisteredClaimNames.Nbf, out var notBefore)
            || !HasOneInteger(claims, JwtRegisteredClaimNames.Exp, out var expires)
            || issuedAt != notBefore
            || notBefore > long.MaxValue - 300
            || expires != notBefore + 300)
        {
            return false;
        }

        return HasOneExact(claims, JwtRegisteredClaimNames.Iss, issuer)
            && HasOneExact(claims, JwtRegisteredClaimNames.Aud, requiredAudience)
            && HasOneGuid(claims, JwtRegisteredClaimNames.Sub)
            && HasOneExact(claims, "actor_type", "service")
            && HasOneAccepted(claims, "service_name", serviceNameAccepted)
            && HasOneGuid(claims, "tenant_id")
            && HasOneGuid(claims, JwtRegisteredClaimNames.Jti);
    }

    private static TokenValidationParameters CreateDelegatedUserTokenValidationParameters(
        IConfiguration configuration)
    {
        var issuer = configuration["JwtSettings:Issuer"];
        var audience = configuration["JwtSettings:Audience"];
        var keys = new JwtSecretRotationResolver(configuration).GetValidationKeys();
        if (!IsExactIdentifier(issuer, 256)
            || !IsExactIdentifier(audience, 256)
            || keys.Count == 0)
        {
            throw new InvalidOperationException("Delegated workflow user JWT configuration is invalid.");
        }

        return new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = issuer,
            ValidateAudience = true,
            ValidAudience = audience,
            ValidateLifetime = true,
            RequireExpirationTime = true,
            RequireSignedTokens = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKeys = keys,
            ClockSkew = JwtValidationDefaults.ClockSkew,
            NameClaimType = JwtRegisteredClaimNames.Sub
        };
    }

    internal static bool TryReadExactBearer(string? header, out string token)
    {
        token = string.Empty;
        const string prefix = "Bearer ";
        if (header is null
            || !header.StartsWith(prefix, StringComparison.Ordinal)
            || header.Length <= prefix.Length)
        {
            return false;
        }

        var candidate = header[prefix.Length..];
        if (!string.Equals(candidate, candidate.Trim(), StringComparison.Ordinal)
            || candidate.Any(char.IsWhiteSpace)
            || candidate.Any(char.IsControl))
        {
            return false;
        }

        token = candidate;
        return true;
    }

    private static RsaSecurityKey CreatePublicKey(string? keyId, string? publicKeyPem)
    {
        if (!IsExactIdentifier(keyId) || string.IsNullOrWhiteSpace(publicKeyPem))
        {
            throw new InvalidOperationException("Trusted service token public-key configuration is invalid.");
        }

        if (publicKeyPem.Contains("PRIVATE KEY", StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Trusted service token validation accepts public keys only.");
        }

        using var rsa = RSA.Create();
        try
        {
            rsa.ImportFromPem(publicKeyPem);
        }
        catch (Exception exception) when (exception is ArgumentException or CryptographicException)
        {
            throw new InvalidOperationException("Trusted service token public-key configuration is invalid.", exception);
        }

        if (rsa.KeySize < 2048)
        {
            throw new InvalidOperationException("Trusted service token public key must be at least 2048 bits.");
        }

        return new RsaSecurityKey(rsa.ExportParameters(false)) { KeyId = keyId };
    }

    private static bool HasOneExact(IReadOnlyCollection<Claim> claims, string type, string value) =>
        claims.Count(claim => string.Equals(claim.Type, type, StringComparison.Ordinal)
            && string.Equals(claim.Value, value, StringComparison.Ordinal)) == 1
        && claims.Count(claim => string.Equals(claim.Type, type, StringComparison.Ordinal)) == 1;

    private static bool HasOneAccepted(
        IReadOnlyCollection<Claim> claims,
        string type,
        Func<string, bool> accepted)
    {
        var values = claims.Where(claim => string.Equals(claim.Type, type, StringComparison.Ordinal)).ToArray();
        return values.Length == 1 && accepted(values[0].Value);
    }

    private static bool HasOneGuid(IReadOnlyCollection<Claim> claims, string type)
    {
        var values = claims.Where(claim => string.Equals(claim.Type, type, StringComparison.Ordinal)).ToArray();
        return values.Length == 1
            && Guid.TryParseExact(values[0].Value, "D", out var parsed)
            && parsed != Guid.Empty;
    }

    private static bool HasOneInteger(IReadOnlyCollection<System.Security.Claims.Claim> claims, string type, out long value)
    {
        var values = claims.Where(claim => string.Equals(claim.Type, type, StringComparison.Ordinal)).ToArray();
        value = default;
        return values.Length == 1
            && long.TryParse(values[0].Value, NumberStyles.None, CultureInfo.InvariantCulture, out value);
    }

    private static bool IsExactIdentifier(string? value, int maxLength = 128) =>
        value is { Length: > 0 } && value.Length <= maxLength
        && string.Equals(value, value.Trim(), StringComparison.Ordinal)
        && !value.Any(char.IsControl);
}
