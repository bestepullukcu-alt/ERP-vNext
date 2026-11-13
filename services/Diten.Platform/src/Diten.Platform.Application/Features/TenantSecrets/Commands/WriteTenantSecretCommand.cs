using System.Text;
using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts.Audit;
using MediatR;

namespace Diten.Platform.Application.Features.TenantSecrets.Commands;

/// <summary>
/// MOD-0012-FU01 §8.5 "Yaz" — a new secret for the key (tenant, owner module, legal entity, scope reference, name). The
/// tenant and the owner module are the caller's (service token + the list fixed in code), never the body's.
/// <see cref="ITransactionOwnedAuditCommand"/>: the handler writes the audit record in the secret's own transaction.
/// The value is a <see cref="SensitiveSecretValue"/> and the record does not print it.
/// </summary>
public sealed record WriteTenantSecretCommand(
    TenantSecretCaller Caller,
    string IdempotencyKey,
    Guid? LegalEntityId,
    string ScopeRef,
    string Name,
    SensitiveSecretValue Value,
    DateTime? ExpiresAt)
    : IRequest<Response<TenantSecretWriteResult>>, ITransactionOwnedAuditCommand
{
    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append("OwnerModule = ").Append(Caller.Consumer.ConsumerModule)
            .Append(", ScopeRef = ").Append(ScopeRef)
            .Append(", Name = ").Append(Name);
        return true;
    }
}
