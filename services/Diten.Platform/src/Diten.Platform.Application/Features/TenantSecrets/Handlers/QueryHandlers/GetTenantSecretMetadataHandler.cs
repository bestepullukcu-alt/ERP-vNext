using Diten.Platform.Application.Common;
using Diten.Platform.Application.Features.TenantSecrets.Queries;
using Diten.Platform.Domain.Entities.TenantSecrets;
using Diten.Platform.Domain.Repositories;
using MediatR;

namespace Diten.Platform.Application.Features.TenantSecrets.Handlers.QueryHandlers;

/// <summary>
/// MOD-0012-FU01 §15 — the meta of one secret. Another tenant's or another consumer module's row answers exactly as a row
/// that does not exist. <c>Expired</c> is computed here from <c>ExpiresAt</c> and the clock; it is never stored.
/// </summary>
public sealed class GetTenantSecretMetadataHandler : IRequestHandler<GetTenantSecretMetadataQuery, Response<TenantSecretMetadataDto>>
{
    public const string ExpiredState = "Expired";

    private readonly ITenantSecretRepository _secrets;
    private readonly TimeProvider _timeProvider;

    public GetTenantSecretMetadataHandler(ITenantSecretRepository secrets, TimeProvider timeProvider)
    {
        _secrets = secrets ?? throw new ArgumentNullException(nameof(secrets));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }

    public async Task<Response<TenantSecretMetadataDto>> Handle(GetTenantSecretMetadataQuery query, CancellationToken cancellationToken)
    {
        var caller = query.Caller;
        var secret = await _secrets.FindAsync(caller.TenantId, caller.Consumer.ConsumerModule, query.VaultRef, cancellationToken);
        if (secret is null)
        {
            return TenantSecretCommandSupport.NotFound<TenantSecretMetadataDto>();
        }

        var state = secret.State == TenantSecretState.Active
            && secret.ExpiresAt is { } expiresAt
            && expiresAt <= _timeProvider.GetUtcNow().UtcDateTime
                ? ExpiredState
                : secret.State.ToString();
        return Response<TenantSecretMetadataDto>.Success(new TenantSecretMetadataDto(
            secret.Id, secret.Name, state, secret.SecretVersion, secret.SetAt, secret.SetBy, secret.ExpiresAt));
    }
}
