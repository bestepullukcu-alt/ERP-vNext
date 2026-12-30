using MongoDB.Bson;
using MongoDB.Driver;

namespace Diten.HcmService.Application.Tests.TestInfrastructure;

/// <summary>Makes the next commands of one name fail on a server that was started for it.</summary>
internal static class HcmMongoFaults
{
    private const string FailPoint = "failCommand";

    /// <summary>The server runs the command and then answers that it does not know whether the write will last.</summary>
    public static BsonDocument AnswerIsLost => new("writeConcernError", new BsonDocument { { "code", 64 }, { "errmsg", "made by a test" } });

    /// <summary>The connection breaks before the command runs.</summary>
    public static BsonDocument ConnectionBreaks => new("closeConnection", true);

    /// <summary>The command waits this long before it runs.</summary>
    public static BsonDocument Waits(int milliseconds) => new() { { "blockConnection", true }, { "blockTimeMS", milliseconds } };

    /// <summary>Returns how often the fault was hit before.</summary>
    public static async Task<int> FailNextAsync(this IMongoClient client, string command, int times, BsonDocument fault)
    {
        var data = new BsonDocument("failCommands", new BsonArray { command });
        data.AddRange(fault);
        var answer = await Admin(client).RunCommandAsync<BsonDocument>(new BsonDocument
        {
            { "configureFailPoint", FailPoint },
            { "mode", new BsonDocument("times", times) },
            { "data", data }
        });
        return answer["count"].ToInt32();
    }

    public static Task WaitUntilHitAsync(this IMongoClient client, int times)
        => Admin(client).RunCommandAsync<BsonDocument>(new BsonDocument
        {
            { "waitForFailPoint", FailPoint },
            { "timesEntered", times },
            { "maxTimeMS", 10_000 }
        });

    /// <summary>
    /// Ends the transactions nobody finished. The server does this by itself after a minute, and until then they keep their records
    /// from being written.
    /// </summary>
    public static Task EndOpenTransactionsAsync(this IMongoClient client)
        => Admin(client).RunCommandAsync<BsonDocument>(new BsonDocument("killAllSessions", new BsonArray()));

    private static IMongoDatabase Admin(IMongoClient client) => client.GetDatabase("admin");
}
