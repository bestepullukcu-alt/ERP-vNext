using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using Diten.Platform.API.Configuration;
using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Contracts.Audit;
using Diten.Platform.Application.Features.Audit;
using Diten.Platform.Application.Features.TenantSecrets;
using Diten.Platform.Common.Tenancy;
using Diten.Platform.Domain.Enums;
using Diten.Platform.Domain.Repositories;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Diten.Platform.API.Security;

/// <summary>
/// MOD-0012-FU01 §8.3 / §14 — the gate of the internal tenant-secret endpoints, behind the
/// <c>TrustedSecretVaultConsumerService</c> scheme (an invalid or missing service token never gets here: 401).
/// <list type="number">
/// <item>The service token's <c>sub</c> (client), <c>service_name</c> and <c>tenant_id</c>: the client and service name must
/// be an entry of the consumer list fixed in code — otherwise 403 <c>SECRET_CONSUMER_NOT_ALLOWED</c>. The tenant is the
/// token's; nothing in the request can name another.</item>
/// <item>Writing endpoints only: the delegated user from <c>X-Delegated-Authorization</c> (the existing
/// <c>TrustedWorkflowDelegatedUser</c> scheme — no new scheme): not authenticated → 401; another tenant → 403
/// <c>SECRET_DELEGATED_TENANT_MISMATCH</c>; without the entry's permission → 403 <c>SECRET_DELEGATED_PERMISSION_MISSING</c>.</item>
/// <item>The body is read once, bounded, and zeroed after the request.</item>
/// </list>
/// Every 403 of a writing endpoint is recorded (<c>TenantSecretAuditIntent.EnqueueRefusalAsync</c>, <c>Denied</c>).
/// <para><b>The request's user.</b> On a writing endpoint <see cref="HttpContext.User"/> becomes the delegated user BEFORE
/// the handler is resolved: the in-transaction audit door names its actor from the request principal. The refusal writer is
/// therefore resolved from the request scope only when a refusal is written.</para>
/// </summary>
public sealed class TrustedSecretVaultConsumerRequestExecutor
{
    /// <summary>A 16384-byte value, JSON-escaped at worst six-fold, plus the meta fields.</summary>
    public const int MaximumRequestBodyBytes = 128 * 1024;

    public const string IdempotencyKeyHeader = "Idempotency-Key";

    private readonly IOptions<TrustedSecretVaultConsumerAuthorizationOptions> _options;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<TrustedSecretVaultConsumerRequestExecutor> _logger;

    public TrustedSecretVaultConsumerRequestExecutor(
        IOptions<TrustedSecretVaultConsumerAuthorizationOptions> options,
        ITenantContext tenantContext,
        ILogger<TrustedSecretVaultConsumerRequestExecutor> logger)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
        _tenantContext = tenantContext ?? throw new ArgumentNullException(nameof(tenantContext));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>A reading endpoint (metadata): service token only.</summary>
    public async Task<IActionResult> ExecuteReadAsync(
        HttpContext httpContext,
        CancellationToken cancellationToken,
        Func<TenantSecretCaller, CancellationToken, Task<IActionResult>> dispatch,
        Func<int, string, string, IActionResult> failure)
    {
        if (!TryResolveConsumer(httpContext.User, out var tenantId, out var consumer, out _))
        {
            _logger.LogWarning("Tenant secret read refused: the service token's client is not a listed consumer.");
            return failure(StatusCodes.Status403Forbidden, TenantSecretErrorCodes.ConsumerNotAllowed, "The calling service is not a listed consumer.");
        }

        using (TenantScope.Begin(_tenantContext, tenantId))
        {
            return await dispatch(new TenantSecretCaller(tenantId, consumer!.Consumer, null), cancellationToken);
        }
    }

    /// <summary>A writing endpoint (write, rotate, revoke): service token + delegated user + the entry's permission.</summary>
    public async Task<IActionResult> ExecuteWriteAsync(
        HttpContext httpContext,
        string requestType,
        AuditOperation operation,
        CancellationToken cancellationToken,
        Func<TenantSecretCaller, string, ReadOnlyMemory<byte>, CancellationToken, Task<IActionResult>> dispatch,
        Func<int, string, string, IActionResult> failure)
    {
        if (!TryResolveConsumer(httpContext.User, out var tenantId, out var entry, out var clientId))
        {
            if (tenantId != Guid.Empty)
            {
                await RecordDeniedAsync(httpContext, new TenantSecretRefusal(
                    tenantId, requestType, operation, AuditOutcome.Denied, TenantSecretErrorCodes.ConsumerNotAllowed, 403,
                    null, null, ClaimValue(httpContext.User, "service_name"), clientId), cancellationToken);
            }

            return failure(StatusCodes.Status403Forbidden, TenantSecretErrorCodes.ConsumerNotAllowed, "The calling service is not a listed consumer.");
        }

        var consumer = entry!.Consumer;
        AuthenticateResult delegated;
        try
        {
            delegated = await httpContext.AuthenticateAsync(TrustedServiceTokenValidationExtensions.WorkflowDelegatedUserAuthenticationScheme);
        }
        catch (InvalidOperationException exception)
        {
            _logger.LogError(exception, "Tenant secret gate: the delegated-user scheme is not configured.");
            return new StatusCodeResult(StatusCodes.Status401Unauthorized);
        }

        if (!delegated.Succeeded
            || delegated.Principal is not { } delegatedPrincipal
            || !TryOneGuid(delegatedPrincipal, JwtRegisteredClaimNames.Sub, out var delegatedUserId)
            || httpContext.Request.Headers[TrustedServiceTokenValidationExtensions.DelegatedAuthorizationHeader].Count != 1)
        {
            _logger.LogWarning("Tenant secret {RequestType} refused: the delegated user is not authenticated.", requestType);
            return new StatusCodeResult(StatusCodes.Status401Unauthorized);
        }

        if (!TryOneGuid(delegatedPrincipal, "tenant_id", out var delegatedTenantId) || delegatedTenantId != tenantId)
        {
            await RecordDeniedAsync(httpContext, Denied(tenantId, requestType, operation, TenantSecretErrorCodes.DelegatedTenantMismatch, consumer), cancellationToken);
            return failure(StatusCodes.Status403Forbidden, TenantSecretErrorCodes.DelegatedTenantMismatch, "The delegated user belongs to another tenant.");
        }

        if (!PermissionClaimEvaluator.Evaluate(delegatedPrincipal.Claims, entry.DelegatedPermission).IsSatisfied)
        {
            await RecordDeniedAsync(httpContext, Denied(tenantId, requestType, operation, TenantSecretErrorCodes.DelegatedPermissionMissing, consumer), cancellationToken);
            return failure(StatusCodes.Status403Forbidden, TenantSecretErrorCodes.DelegatedPermissionMissing, "The delegated user does not hold the required permission.");
        }

        var idempotencyValues = httpContext.Request.Headers[IdempotencyKeyHeader];
        if (idempotencyValues.Count != 1)
        {
            return failure(StatusCodes.Status400BadRequest, TenantSecretErrorCodes.ValidationFailed, "Idempotency-Key is required exactly once.");
        }

        if (httpContext.Request.ContentLength is > MaximumRequestBodyBytes)
        {
            return failure(StatusCodes.Status400BadRequest, TenantSecretErrorCodes.ValidationFailed, "The request body is too large.");
        }

        var body = await ReadBoundedBodyAsync(httpContext.Request.Body, cancellationToken);
        if (body is null)
        {
            return failure(StatusCodes.Status400BadRequest, TenantSecretErrorCodes.ValidationFailed, "The request body is too large.");
        }

        var previousPrincipal = httpContext.User;
        try
        {
            httpContext.User = delegatedPrincipal;
            using (TenantScope.Begin(_tenantContext, tenantId))
            {
                return await dispatch(
                    new TenantSecretCaller(tenantId, consumer, delegatedUserId),
                    idempotencyValues[0] ?? string.Empty,
                    body,
                    cancellationToken);
            }
        }
        finally
        {
            httpContext.User = previousPrincipal;
            CryptographicOperations.ZeroMemory(body);
        }
    }

    /// <summary>
    /// The consumer entry of the service token's client: <c>sub</c> AND <c>service_name</c> must both match one entry of
    /// the (start-up validated) list. <paramref name="tenantId"/> is set whenever the token names one.
    /// </summary>
    private bool TryResolveConsumer(ClaimsPrincipal? principal, out Guid tenantId, out ResolvedConsumer? consumer, out Guid? clientId)
    {
        tenantId = Guid.Empty;
        consumer = null;
        clientId = null;
        if (principal?.Identity?.IsAuthenticated != true || !TryOneGuid(principal, "tenant_id", out tenantId))
        {
            tenantId = Guid.Empty;
            return false;
        }

        if (!TryOneGuid(principal, JwtRegisteredClaimNames.Sub, out var subject)
            || ClaimValue(principal, "actor_type") is not "service"
            || ClaimValue(principal, "service_name") is not { } serviceName)
        {
            return false;
        }

        clientId = subject;
        var entry = _options.Value.Entries.FirstOrDefault(candidate =>
            candidate.ClientId == subject && string.Equals(candidate.ServiceName, serviceName, StringComparison.Ordinal));
        if (entry is null
            || !Enum.TryParse<TenantSecretLegalEntityRule>(entry.LegalEntity, ignoreCase: false, out var legalEntityRule))
        {
            return false;
        }

        consumer = new ResolvedConsumer(
            new TenantSecretConsumer(
                entry.ConsumerModule,
                entry.ServiceName,
                entry.ClientId,
                new HashSet<string>(entry.AllowedNames, StringComparer.Ordinal),
                legalEntityRule,
                new HashSet<string>(entry.VerificationGraceNames, StringComparer.Ordinal)),
            entry.DelegatedPermission);
        return true;
    }

    private static TenantSecretRefusal Denied(
        Guid tenantId, string requestType, AuditOperation operation, string reasonCode, TenantSecretConsumer consumer) =>
        new(tenantId, requestType, operation, AuditOutcome.Denied, reasonCode, 403, null,
            consumer.ConsumerModule, consumer.ServiceName, consumer.ClientId);

    /// <summary>
    /// The 403's record, in its own short transaction, under the service token's tenant. Resolved from the request scope
    /// NOW (the request's user is the service principal here). Best effort: a record that cannot be written is logged and
    /// the answer stays 403.
    /// </summary>
    private async Task RecordDeniedAsync(HttpContext httpContext, TenantSecretRefusal refusal, CancellationToken cancellationToken)
    {
        _logger.LogWarning(
            "Tenant secret {RequestType} denied at the gate: {ReasonCode}; tenant {TenantId}.",
            refusal.RequestType, refusal.ReasonCode, refusal.TenantId);
        try
        {
            using (TenantScope.Begin(_tenantContext, refusal.TenantId))
            {
                var written = await TenantSecretAuditIntent.EnqueueRefusalAsync(
                    httpContext.RequestServices.GetRequiredService<ITransactionalAuditRefusalWriter>(),
                    httpContext.RequestServices.GetRequiredService<IPlatformTransactionExecutor>(),
                    refusal,
                    cancellationToken);
                if (!written)
                {
                    _logger.LogWarning("Tenant secret gate refusal record was not inserted.");
                }
            }
        }
        catch (Exception exception) when (exception is TransactionOwnedAuditRefusedException or PlatformTransactionUnavailableException)
        {
            _logger.LogWarning(exception, "Tenant secret gate refusal record could not be written; the answer stays 403.");
        }
    }

    private static bool TryOneGuid(ClaimsPrincipal principal, string type, out Guid value)
    {
        value = Guid.Empty;
        var values = principal.Claims.Where(claim => string.Equals(claim.Type, type, StringComparison.Ordinal)).ToArray();
        return values.Length == 1 && Guid.TryParse(values[0].Value, out value) && value != Guid.Empty;
    }

    private static string? ClaimValue(ClaimsPrincipal? principal, string type)
    {
        var values = principal?.Claims.Where(claim => string.Equals(claim.Type, type, StringComparison.Ordinal)).ToArray();
        return values is { Length: 1 } ? values[0].Value : null;
    }

    private static async Task<byte[]?> ReadBoundedBodyAsync(Stream body, CancellationToken cancellationToken)
    {
        using var buffer = new MemoryStream();
        var chunk = new byte[8192];
        try
        {
            while (true)
            {
                var read = await body.ReadAsync(chunk.AsMemory(), cancellationToken);
                if (read == 0)
                {
                    return buffer.ToArray();
                }

                if (buffer.Length + read > MaximumRequestBodyBytes)
                {
                    return null;
                }

                await buffer.WriteAsync(chunk.AsMemory(0, read), cancellationToken);
            }
        }
        finally
        {
            CryptographicOperations.ZeroMemory(chunk);
            if (buffer.TryGetBuffer(out var segment) && segment.Array is not null)
            {
                CryptographicOperations.ZeroMemory(segment.Array);
            }
        }
    }

    private sealed record ResolvedConsumer(TenantSecretConsumer Consumer, string DelegatedPermission);
}

public static class TrustedSecretVaultConsumerServiceCollectionExtensions
{
    /// <summary>MOD-0012-FU01 — the closed consumer list (validated at start-up) and the gate of the internal tenant-secret endpoints.</summary>
    public static IServiceCollection AddTrustedSecretVaultConsumer(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<TrustedSecretVaultConsumerAuthorizationOptions>()
            .Bind(configuration.GetSection(TrustedSecretVaultConsumerAuthorizationOptions.SectionName))
            .ValidateOnStart();
        services.AddSingleton<IValidateOptions<TrustedSecretVaultConsumerAuthorizationOptions>,
            TrustedSecretVaultConsumerAuthorizationOptionsValidator>();
        services.AddScoped<TrustedSecretVaultConsumerRequestExecutor>();
        return services;
    }
}
