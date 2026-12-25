namespace Diten.HcmService.Application.Common;

/// <summary>Runs the writes of one command in one database transaction: all of them are stored, or none.</summary>
public interface IHcmUnitOfWork
{
    /// <summary>
    /// Commits what <paramref name="work"/> wrote. When another request wrote the same thing at the same time, the work is
    /// run again from its first read in a new transaction, so it must not keep anything it read before.
    /// </summary>
    /// <exception cref="HcmWriteConflictException">The conflict is still there after the last attempt.</exception>
    /// <exception cref="HcmCommitResultUnknownException">The commit was sent as often as allowed and never answered.</exception>
    Task<T> ExecuteAsync<T>(Func<IHcmTransaction, CancellationToken, Task<T>> work, CancellationToken cancellationToken);
}
