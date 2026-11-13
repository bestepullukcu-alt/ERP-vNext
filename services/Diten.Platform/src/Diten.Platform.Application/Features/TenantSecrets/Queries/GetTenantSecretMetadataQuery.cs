using Diten.Platform.Application.Common;
using MediatR;

namespace Diten.Platform.Application.Features.TenantSecrets.Queries;

/// <summary>MOD-0012-FU01 §15 (Q-9) — the meta of one secret of the caller's own tenant and module; never a value or an envelope.</summary>
public sealed record GetTenantSecretMetadataQuery(TenantSecretCaller Caller, string VaultRef)
    : IRequest<Response<TenantSecretMetadataDto>>;
