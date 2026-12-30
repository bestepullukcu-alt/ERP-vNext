using Diten.HcmService.Application.Common;
using MongoDB.Driver;

namespace Diten.HcmService.Persistence;

public sealed class HcmStoreErrors : IHcmStoreErrors
{
    private static readonly string[] TransientLabels = ["TransientTransactionError", "RetryableWriteError"];

    public bool IsTransient(Exception exception)
        => exception switch
        {
            // The driver counts a refused password as a connection error; trying again does not help there.
            MongoAuthenticationException => false,
            TimeoutException
                or MongoConnectionException
                or MongoNotPrimaryException
                or MongoNodeIsRecoveringException
                or MongoExecutionTimeoutException
                or MongoWaitQueueFullException => true,
            MongoException error => TransientLabels.Any(error.HasErrorLabel),
            _ => false
        };
}
