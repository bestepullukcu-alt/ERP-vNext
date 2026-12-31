namespace Diten.HcmService.Application.Common;

/// <summary>
/// The open transaction of a command, as far as its audit record is concerned. A command that succeeds has called exactly one of
/// these two; without either its success is refused.
/// </summary>
public interface IHcmTransaction
{
    /// <summary>Stores the audit record of the command in this transaction. Called last, after every other write succeeded.</summary>
    Task RecordAuditAsync(Guid entityId, CancellationToken cancellationToken);

    /// <summary>The command found its work already done and wrote nothing.</summary>
    void DeclareNoChange();
}
