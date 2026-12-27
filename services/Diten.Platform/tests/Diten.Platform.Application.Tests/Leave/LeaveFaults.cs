using System.Net;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Driver.Core.Clusters;
using MongoDB.Driver.Core.Connections;
using MongoDB.Driver.Core.Servers;

namespace Diten.Platform.Application.Tests.Leave;

/// <summary>The driver errors the MOD-0280-FU02 tests throw at the store.</summary>
internal static class LeaveFaults
{
    public const string Transient = "TransientTransactionError";
    public const string UnknownCommit = "UnknownTransactionCommitResult";

    /// <summary>What the server answers when another transaction holds the document.</summary>
    public static MongoCommandException WriteConflict(params string[] labels)
        => Labelled(new MongoCommandException(
            new ConnectionId(new ServerId(new ClusterId(), new DnsEndPoint("localhost", 1))),
            "Command findAndModify failed: WriteConflict.",
            new BsonDocument("findAndModify", "any"),
            new BsonDocument { { "ok", 0 }, { "errmsg", "WriteConflict" }, { "code", 112 } }), labels);

    public static MongoException Error(params string[] labels) => Labelled(new MongoException("Injected fault."), labels);

    private static T Labelled<T>(T exception, string[] labels) where T : MongoException
    {
        foreach (var label in labels)
        {
            exception.AddErrorLabel(label);
        }

        return exception;
    }
}
