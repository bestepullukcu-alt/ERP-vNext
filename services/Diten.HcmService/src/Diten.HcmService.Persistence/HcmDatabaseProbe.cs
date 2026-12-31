using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Diten.HcmService.Persistence;

/// <summary>Whether the database of the service answers now. Nothing is read or written.</summary>
public sealed class HcmDatabaseProbe(IMongoDatabase database, ILogger<HcmDatabaseProbe> logger)
{
    private static readonly TimeSpan Limit = TimeSpan.FromSeconds(5);

    public async Task<bool> AnswersAsync(CancellationToken cancellationToken)
    {
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        limit.CancelAfter(Limit);
        try
        {
            // The primary is asked: without it the service cannot write.
            await database.RunCommandAsync<BsonDocument>(new BsonDocument("ping", 1), ReadPreference.Primary, limit.Token);
            return true;
        }
        catch (Exception exception) when (exception is MongoException or TimeoutException or OperationCanceledException
                                          && !cancellationToken.IsCancellationRequested)
        {
            // Only the type name: the text of the error can hold an address.
            logger.LogWarning("The database did not answer the health check. ErrorType={ErrorType}", exception.GetType().FullName);
            return false;
        }
    }
}
