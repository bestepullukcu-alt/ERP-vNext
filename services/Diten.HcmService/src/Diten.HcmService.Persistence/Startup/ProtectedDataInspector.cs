using Diten.HcmService.Application.Common;
using Diten.HcmService.Domain.Entities;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Diten.HcmService.Persistence.Startup;

/// <summary>
/// Looks at the stored records of every tenant, deleted ones and the history included, and answers only with counts and key
/// version names. It reads from the primary whatever the settings say: a record another copy just wrote counts.
/// </summary>
public sealed class ProtectedDataInspector(IMongoDatabase database)
{
    private const string EncryptionVersion = "Protected.EncryptionKeyVersion";
    private const string DigestVersion = "Protected.DigestKeyVersion";
    private const string HistoryVersion = "EncryptionKeyVersion";

    /// <summary>How every encrypted value starts: base64 of the format byte 0x01 and the first bits of the nonce.</summary>
    private const string EncryptedForm = "^A[Q-Za-f][A-Za-z0-9+/]{38,}={0,2}$";

    /// <exception cref="HcmStartupException">A sensitive value is stored in the clear.</exception>
    public async Task RefuseClearValuesAsync(CancellationToken cancellationToken)
    {
        var found = new List<string>();
        foreach (var (collection, filter) in new[]
                 {
                     (HcmCollections.DraftSessions, ClearRecordValue()),
                     (HcmCollections.Employees, ClearRecordValue()),
                     (HcmCollections.ChangeHistory, ClearHistoryValue())
                 })
        {
            var count = await Collection(collection).CountDocumentsAsync(filter, cancellationToken: cancellationToken);
            if (count > 0)
            {
                found.Add($"{collection}: {count}");
            }
        }

        if (found.Count > 0)
        {
            throw new HcmStartupException($"Records hold sensitive values that are not encrypted ({string.Join(", ", found)}).");
        }
    }

    public async Task<IReadOnlySet<string>> EncryptionKeyVersionsInUseAsync(CancellationToken cancellationToken)
        => await VersionsAsync(cancellationToken,
            (HcmCollections.DraftSessions, EncryptionVersion),
            (HcmCollections.Employees, EncryptionVersion),
            (HcmCollections.ChangeHistory, HistoryVersion));

    public async Task<IReadOnlySet<string>> DigestKeyVersionsInUseAsync(CancellationToken cancellationToken)
        => await VersionsAsync(cancellationToken,
            (HcmCollections.DraftSessions, DigestVersion),
            (HcmCollections.Employees, DigestVersion));

    private async Task<IReadOnlySet<string>> VersionsAsync(CancellationToken cancellationToken, params (string Collection, string Field)[] places)
    {
        var versions = new HashSet<string>(StringComparer.Ordinal);
        foreach (var (collection, field) in places)
        {
            var cursor = await Collection(collection).DistinctAsync<string>(
                field, new BsonDocument(field, new BsonDocument("$type", "string")), cancellationToken: cancellationToken);
            versions.UnionWith(await cursor.ToListAsync(cancellationToken));
        }

        return versions;
    }

    private static BsonDocument ClearRecordValue()
        => new("$or", new BsonArray(EmployeeSensitiveFieldNames.All.Select(field => new BsonDocument(field, HasValue()))));

    private static BsonDocument ClearHistoryValue()
        => new("Changes", new BsonDocument("$elemMatch", new BsonDocument
        {
            { "Field", new BsonDocument("$in", new BsonArray(EmployeeSensitiveFieldNames.All)) },
            { "$or", new BsonArray { new BsonDocument("OldValue", IsClear()), new BsonDocument("NewValue", IsClear()) } }
        }));

    private static BsonDocument HasValue() => new("$nin", new BsonArray { BsonNull.Value, string.Empty });

    private static BsonDocument IsClear()
        => new("$nin", new BsonArray { BsonNull.Value, string.Empty, new BsonRegularExpression(EncryptedForm) });

    private IMongoCollection<BsonDocument> Collection(string name)
        => database.GetCollection<BsonDocument>(name).WithReadPreference(ReadPreference.Primary);
}
