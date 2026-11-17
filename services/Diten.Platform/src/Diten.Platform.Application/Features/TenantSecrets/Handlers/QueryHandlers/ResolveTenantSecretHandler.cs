using System.Text;
using Diten.Platform.Application.Common;
using Diten.Platform.Application.Features.TenantSecrets.Handlers.CommandHandlers;
using Diten.Platform.Application.Features.TenantSecrets.Ports;
using Diten.Platform.Application.Features.TenantSecrets.Queries;
using Diten.Platform.Domain.Entities.TenantSecrets;
using Diten.Platform.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Diten.Platform.Application.Features.TenantSecrets.Handlers.QueryHandlers;

/// <summary>
/// MOD-0012-FU01 DL-2 — resolve. In this order: the caller's own row (another tenant's or module's answers exactly as a row
/// that does not exist) → not revoked → not expired (the clock is <see cref="TimeProvider"/>) → the envelope opens
/// (<see cref="ITenantSecretCipher.Open"/>: an unknown <c>KekId</c> is 503, a tag that does not verify is 500). The value's
/// additional authenticated data is built from the STORED fields of the row, so a tampered field or a transplanted envelope
/// cannot be read. With <see cref="TenantSecretUse.Verify"/> and inside the verification grace window the value before the
/// last rotation is returned too; the window's end is checked HERE, at read time (§8.5).
/// <para>No error answer and no log line carries a value. Nothing is written: no audit record (Q-8), only the counter.</para>
/// </summary>
public sealed class ResolveTenantSecretHandler : IRequestHandler<ResolveTenantSecretQuery, Response<TenantSecretResolveResult>>
{
    private readonly ITenantSecretRepository _secrets;
    private readonly ITenantSecretCipher _cipher;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<ResolveTenantSecretHandler> _logger;

    public ResolveTenantSecretHandler(
        ITenantSecretRepository secrets,
        ITenantSecretCipher cipher,
        TimeProvider timeProvider,
        ILogger<ResolveTenantSecretHandler> logger)
    {
        _secrets = secrets ?? throw new ArgumentNullException(nameof(secrets));
        _cipher = cipher ?? throw new ArgumentNullException(nameof(cipher));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Response<TenantSecretResolveResult>> Handle(ResolveTenantSecretQuery query, CancellationToken cancellationToken)
    {
        var caller = query.Caller;
        var ownerModule = caller.Consumer.ConsumerModule;
        var secret = await _secrets.FindAsync(caller.TenantId, ownerModule, query.VaultRef, cancellationToken);
        if (secret is null)
        {
            return Refuse(ownerModule, TenantSecretResolveMetrics.NotFound, TenantSecretCommandSupport.NotFound<TenantSecretResolveResult>());
        }

        if (secret.State == TenantSecretState.Revoked || secret.IsDeleted)
        {
            return Refuse(ownerModule, TenantSecretResolveMetrics.Revoked, Fail(409, TenantSecretErrorCodes.Revoked, "The secret is revoked."));
        }

        var now = _timeProvider.GetUtcNow().UtcDateTime;
        if (secret.ExpiresAt is { } expiresAt && expiresAt <= now)
        {
            return Refuse(ownerModule, TenantSecretResolveMetrics.Expired, Fail(409, TenantSecretErrorCodes.Expired, "The secret has expired."));
        }

        var context = WriteTenantSecretHandler.SealContext(secret);
        try
        {
            var current = Open(context, secret.Cipher);
            TenantSecretResolvePreviousResult? previous = null;
            if (query.Use == TenantSecretUse.Verify
                && secret.PreviousCipher is { } previousCipher
                && secret.PreviousSecretVersion is { } previousVersion
                && secret.PreviousValidUntil is { } validUntil
                && validUntil > now)
            {
                // The previous envelope was sealed under the same row with the version it had then.
                previous = new TenantSecretResolvePreviousResult(
                    Open(context with { SecretVersion = previousVersion }, previousCipher), previousVersion, validUntil);
            }

            TenantSecretResolveMetrics.Record(ownerModule, TenantSecretResolveMetrics.Ok);
            return Response<TenantSecretResolveResult>.Success(
                new TenantSecretResolveResult(current, secret.SecretVersion, secret.ExpiresAt) { Previous = previous });
        }
        catch (TenantSecretKeyUnavailableException exception)
        {
            _logger.LogError(
                "Tenant secret resolve: the key-encryption key {KekId} of secret {VaultRef} is not configured.", exception.KekId, secret.Id);
            return Refuse(ownerModule, TenantSecretResolveMetrics.KeyUnavailable,
                Fail(503, TenantSecretErrorCodes.KeyUnavailable, "The key-encryption key is not configured."));
        }
        catch (TenantSecretIntegrityException)
        {
            _logger.LogError(
                "Tenant secret resolve: the envelope of secret {VaultRef} (key-encryption key {KekId}) failed its integrity check.",
                secret.Id, secret.Cipher?.KekId);
            return Refuse(ownerModule, TenantSecretResolveMetrics.IntegrityFailed,
                Fail(500, TenantSecretErrorCodes.IntegrityFailed, "The secret could not be read."));
        }
    }

    /// <summary>
    /// Opens one envelope to the text that was written. The bytes are zeroed as soon as the text exists (§8.2 — best
    /// effort: the .NET string the answer is written from is not covered). A live row without an envelope is a broken row.
    /// </summary>
    private string Open(TenantSecretSealContext context, TenantSecretCipherEnvelope? envelope)
    {
        if (envelope is null)
        {
            throw new TenantSecretIntegrityException(new InvalidOperationException("The live secret has no envelope."));
        }

        using var value = _cipher.Open(context, envelope);
        return Encoding.UTF8.GetString(value.Span);
    }

    private static Response<TenantSecretResolveResult> Refuse(string ownerModule, string outcome, Response<TenantSecretResolveResult> answer)
    {
        TenantSecretResolveMetrics.Record(ownerModule, outcome);
        return answer;
    }

    private static Response<TenantSecretResolveResult> Fail(int statusCode, string reasonCode, string message) =>
        TenantSecretCommandSupport.Fail<TenantSecretResolveResult>(statusCode, reasonCode, message);
}
