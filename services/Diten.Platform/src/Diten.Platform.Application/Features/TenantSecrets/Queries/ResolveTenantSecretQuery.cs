using Diten.Platform.Application.Common;
using MediatR;

namespace Diten.Platform.Application.Features.TenantSecrets.Queries;

/// <summary>
/// MOD-0012-FU01 DL-2 (§2.3 item 2, §8.4) — the value of one secret of the caller's own tenant and module. The ONLY request
/// whose answer carries a value; reached with a service identity token only. Not audited (owner decision Q-8): a counter
/// without the value, the reference or the tenant is all it leaves.
/// </summary>
public sealed record ResolveTenantSecretQuery(TenantSecretCaller Caller, string VaultRef, TenantSecretUse Use)
    : IRequest<Response<TenantSecretResolveResult>>;
