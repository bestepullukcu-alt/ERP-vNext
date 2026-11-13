using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts.Audit;
using MediatR;

namespace Diten.Platform.Application.Features.TenantSecrets.Commands;

/// <summary>
/// MOD-0012-FU01 §8.5 "İptal" — soft: <c>State = Revoked</c>, <c>IsDeleted</c>, <c>DeletedAt</c>; both envelopes leave the
/// live document; the row stays as meta. Carries no value.
/// </summary>
public sealed record RevokeTenantSecretCommand(
    TenantSecretCaller Caller,
    string IdempotencyKey,
    string VaultRef,
    int ExpectedSecretVersion,
    string Reason)
    : IRequest<Response<TenantSecretRevokeResult>>, ITransactionOwnedAuditCommand;
