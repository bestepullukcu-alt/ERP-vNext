using Diten.BuildingBlocks.CentralAudit;
using Diten.HcmService.Application.Common;
using MongoDB.Driver;

namespace Diten.HcmService.Persistence;

/// <summary>
/// Writes to the audit record of the running command. A tool that writes records without a command has none, and then both
/// members do nothing.
/// </summary>
internal sealed class HcmTransaction(IClientSessionHandle session) : IHcmTransaction
{
    public Task RecordAuditAsync(Guid entityId, CancellationToken cancellationToken)
        => CentralAuditTransaction.EnlistAsync(session, entityId, cancellationToken);

    public void DeclareNoChange() => CentralAuditTransaction.DeclareNoChange(session);
}
