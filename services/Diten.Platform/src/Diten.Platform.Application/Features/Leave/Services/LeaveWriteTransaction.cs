using Diten.Platform.Application.Common;
using Diten.Platform.Common.Persistence;
using Diten.Platform.Domain.Repositories;

namespace Diten.Platform.Application.Features.Leave.Services;

public enum LeaveWriteOutcome
{
    /// <summary>Committed.</summary>
    Written,

    /// <summary>The repository refused the write (a used code, a moved version); aborted, nothing written.</summary>
    Refused,

    /// <summary>Another writer won; nothing written.</summary>
    LostRace,

    /// <summary>The store did not confirm the write. It may or may not have happened: the caller reads again.</summary>
    Unknown
}

/// <summary>
/// MOD-0280-FU02 — the one way the module writes: inside a Platform transaction, with every way it can end named. An error
/// that is none of them leaves unchanged and gets the platform's common answer.
/// </summary>
public sealed class LeaveWriteTransaction
{
    private readonly IPlatformTransactionExecutor _transactions;
    private readonly ILeaveWriteConflictDetector _conflicts;

    public LeaveWriteTransaction(IPlatformTransactionExecutor transactions, ILeaveWriteConflictDetector conflicts)
    {
        _transactions = transactions;
        _conflicts = conflicts;
    }

    /// <param name="entity">The entity <paramref name="write"/> stores. The executor may run the body again; each attempt
    /// starts from the version the entity was read at.</param>
    /// <param name="write">False aborts the transaction; no commit is tried.</param>
    public async Task<LeaveWriteOutcome> RunAsync(
        BaseEntity entity, Func<IPlatformTransactionSession, CancellationToken, Task<bool>> write, CancellationToken ct)
    {
        var read = new ReadVersionSnapshot();
        read.Remember(entity);
        try
        {
            return await _transactions.ExecuteAsync(async (session, token) =>
            {
                read.Restore();
                return await write(session, token) ? LeaveWriteOutcome.Written : throw new WriteRefusedException();
            }, ct);
        }
        catch (WriteRefusedException)
        {
            return LeaveWriteOutcome.Refused;
        }
        catch (Exception exception) when (_conflicts.IsLostRace(exception, ct))
        {
            // Before the catch below: a lost race can arrive wrapped in the same exception type.
            return LeaveWriteOutcome.LostRace;
        }
        catch (PlatformTransactionUnavailableException)
        {
            return LeaveWriteOutcome.Unknown;
        }
    }

    private sealed class WriteRefusedException : Exception;
}
