using Diten.HcmService.Application.Common;
using Diten.HcmService.Application.Common.Protection;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Diten.HcmService.Persistence.Startup;

/// <summary>
/// What has to hold before anything is written: a database that takes transactions, the collections and indexes, usable keys,
/// and no sensitive value in the clear. It can run any number of times, and every tool that writes records runs it first.
/// </summary>
public sealed class HcmDatabaseInitializer(
    IMongoDatabase database,
    IEmployeeProtectionKeyRing keyRing,
    ProtectedDataInspector inspector,
    ProtectionKeyChecker keyChecker)
{
    private const int NamespaceExistsCode = 48;

    /// <exception cref="HcmStartupException">Something does not hold; the reason holds no address and no value.</exception>
    public async Task InitializeAsync(CancellationToken cancellationToken)
    {
        await GuardAsync("MongoDB cannot be reached.", RequireTransactionsAsync, cancellationToken);
        foreach (var collection in HcmIndexes.All.Keys)
        {
            await GuardAsync($"The indexes of '{collection}' cannot be built.", token => PrepareAsync(collection, token), cancellationToken);
        }

        var keys = await keyRing.LoadAsync(cancellationToken);
        await GuardAsync("The stored records cannot be checked for unencrypted values.", inspector.RefuseClearValuesAsync, cancellationToken);
        await GuardAsync("The protection keys cannot be checked.", token => keyChecker.CheckAsync(keys, token), cancellationToken);
    }

    /// <summary>A driver error can hold the address or a stored value in its text, so only its type name goes on.</summary>
    private static async Task GuardAsync(string reason, Func<CancellationToken, Task> step, CancellationToken cancellationToken)
    {
        try
        {
            await step(cancellationToken);
        }
        catch (Exception exception) when (exception is MongoException or TimeoutException)
        {
            throw new HcmStartupException(reason, exception);
        }
    }

    private async Task RequireTransactionsAsync(CancellationToken cancellationToken)
    {
        var hello = await database.Client.GetDatabase("admin")
            .RunCommandAsync<BsonDocument>(new BsonDocument("hello", 1), cancellationToken: cancellationToken);

        if (!hello.Contains("setName") && hello.GetValue("msg", string.Empty) != "isdbgrid")
        {
            throw new HcmStartupException("MongoDB is not a replica set, so a record and its history cannot be written together.");
        }
    }

    private async Task PrepareAsync(string collection, CancellationToken cancellationToken)
    {
        try
        {
            await database.CreateCollectionAsync(collection, cancellationToken: cancellationToken);
        }
        catch (MongoCommandException exception) when (exception.Code == NamespaceExistsCode)
        {
            // Another start, or an older version of the service, created it.
        }

        await database.GetCollection<BsonDocument>(collection)
            .Indexes.CreateManyAsync(HcmIndexes.All[collection], cancellationToken);
    }
}
