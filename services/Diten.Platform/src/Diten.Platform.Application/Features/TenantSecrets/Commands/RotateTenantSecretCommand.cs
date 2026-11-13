using System.Text;
using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts.Audit;
using MediatR;

namespace Diten.Platform.Application.Features.TenantSecrets.Commands;

/// <summary>
/// MOD-0012-FU01 §8.5 "Döndür" — a new value for an existing secret: a new DEK and envelope, <c>SecretVersion + 1</c>. The
/// previous envelope leaves the live document in the same write, unless a verification grace window
/// (<see cref="PreviousValidForHours"/> &gt; 0, at most 72, only for a name in the consumer's grace set) keeps it.
/// The record does not print the value.
/// </summary>
public sealed record RotateTenantSecretCommand(
    TenantSecretCaller Caller,
    string IdempotencyKey,
    string VaultRef,
    SensitiveSecretValue Value,
    int ExpectedSecretVersion,
    DateTime? ExpiresAt,
    int PreviousValidForHours)
    : IRequest<Response<TenantSecretWriteResult>>, ITransactionOwnedAuditCommand
{
    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append("OwnerModule = ").Append(Caller.Consumer.ConsumerModule)
            .Append(", VaultRef = ").Append(VaultRef)
            .Append(", ExpectedSecretVersion = ").Append(ExpectedSecretVersion);
        return true;
    }
}
