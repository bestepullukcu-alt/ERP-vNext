using Diten.HcmService.Application.Common;
using MongoDB.Driver;

namespace Diten.HcmService.Persistence;

public sealed class HcmUnitOfWork(IMongoClient client, HcmSessionContext context) : IHcmUnitOfWork
{
    private const int MaximumAttempts = 5;
    private const int MaximumCommitAttempts = 3;
    private const string UnknownCommitResult = "UnknownTransactionCommitResult";
    private const int WriteConflictCode = 112;
    private const int DuplicateKeyCode = 11000;

    private static readonly TimeSpan RetryDelay = TimeSpan.FromMilliseconds(40);
    private static readonly TransactionOptions Options = new(ReadConcern.Snapshot, ReadPreference.Primary, WriteConcern.WMajority);

    public async Task<T> ExecuteAsync<T>(Func<IHcmTransaction, CancellationToken, Task<T>> work, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(work);
        if (context.Session is not null)
        {
            throw new InvalidOperationException("A unit of work is already running in this scope.");
        }

        for (var attempt = 1; ; attempt++)
        {
            try
            {
                return await RunOnceAsync(work, cancellationToken);
            }
            catch (MongoException exception) when (IsConflict(exception))
            {
                if (attempt == MaximumAttempts)
                {
                    throw new HcmWriteConflictException();
                }
            }

            // The other request may still be between its write and its commit.
            await Task.Delay(RetryDelay * attempt, cancellationToken);
        }
    }

    private async Task<T> RunOnceAsync<T>(Func<IHcmTransaction, CancellationToken, Task<T>> work, CancellationToken cancellationToken)
    {
        // Disposing a session whose transaction is still open aborts it, so a thrown error leaves nothing behind.
        using var session = await client.StartSessionAsync(cancellationToken: cancellationToken);
        session.StartTransaction(Options);
        context.Session = session;
        try
        {
            var result = await work(new HcmTransaction(session), cancellationToken);
            await CommitAsync(session);
            return result;
        }
        finally
        {
            context.Session = null;
        }
    }

    /// <summary>
    /// Once the commit is sent the caller cannot take it back: a cancelled commit can still be stored, and the audit record would
    /// then say that it failed. When the answer is lost only the commit is sent again; the server stores it once.
    /// </summary>
    private static async Task CommitAsync(IClientSessionHandle session)
    {
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                await session.CommitTransactionAsync(CancellationToken.None);
                return;
            }
            catch (Exception exception) when (IsUnknownResult(exception))
            {
                if (attempt == MaximumCommitAttempts)
                {
                    throw new HcmCommitResultUnknownException(exception.GetType().Name);
                }

                await Task.Delay(RetryDelay * attempt, CancellationToken.None);
            }
        }
    }

    private static bool IsUnknownResult(Exception exception)
        => exception is TimeoutException || (exception is MongoException error && error.HasErrorLabel(UnknownCommitResult));

    private static bool IsConflict(MongoException exception)
        => exception switch
        {
            MongoCommandException command => command.Code is WriteConflictCode or DuplicateKeyCode,
            MongoWriteException write => write.WriteError?.Category == ServerErrorCategory.DuplicateKey || write.WriteError?.Code == WriteConflictCode,
            _ => false
        };
}
