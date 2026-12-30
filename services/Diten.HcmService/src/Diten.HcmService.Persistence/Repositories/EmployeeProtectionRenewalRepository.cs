using Diten.HcmService.Application.Common.Protection;
using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Domain.Repositories;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Diten.HcmService.Persistence.Repositories;

/// <summary>
/// Reads the stored documents as they are: a value that is not a text must stop only its own record, not the whole batch.
/// </summary>
public sealed class EmployeeProtectionRenewalRepository(IMongoDatabase database, HcmSessionContext sessionContext)
    : IEmployeeProtectionRenewalRepository
{
    private const string ProtectedField = "Protected";
    private const string EncryptionVersion = "Protected.EncryptionKeyVersion";
    private const string DigestVersion = "Protected.DigestKeyVersion";
    private const string HistoryVersion = "EncryptionKeyVersion";
    private const string HistoryChanges = "Changes";

    /// <summary>An id as the class maps write it.</summary>
    private const string IdForm = "^[0-9a-f]{8}(-[0-9a-f]{4}){3}-[0-9a-f]{12}$";

    public async Task<IReadOnlyList<EmployeeProtectedRecordReference>> FindOutdatedAsync(
        EmployeeProtectedCollection collection,
        string encryptionKeyVersion,
        string digestKeyVersion,
        EmployeeProtectedRecordReference? after,
        int limit,
        CancellationToken cancellationToken)
    {
        var conditions = new BsonArray { Outdated(collection, encryptionKeyVersion, digestKeyVersion), HasTenantAndId() };
        if (after is not null)
        {
            var (tenant, record) = (Text(after.TenantId), Text(after.RecordId));
            conditions.Add(new BsonDocument("$or", new BsonArray
            {
                new BsonDocument("TenantId", new BsonDocument("$gt", tenant)),
                new BsonDocument { { "TenantId", tenant }, { "_id", new BsonDocument("$gt", record) } }
            }));
        }

        var found = await Collection(collection).Find(new BsonDocument("$and", conditions))
            .Sort(new BsonDocument { { "TenantId", 1 }, { "_id", 1 } })
            .Limit(limit)
            .Project(new BsonDocument("TenantId", 1))
            .ToListAsync(cancellationToken);
        return found.Select(document => new EmployeeProtectedRecordReference(
            Guid.Parse(document["TenantId"].AsString),
            Guid.Parse(document["_id"].AsString))).ToArray();
    }

    public async Task<IReadOnlyList<string>> FindWithoutTenantAsync(
        EmployeeProtectedCollection collection,
        string encryptionKeyVersion,
        string digestKeyVersion,
        CancellationToken cancellationToken)
    {
        var filter = new BsonDocument
        {
            { "$and", new BsonArray { Outdated(collection, encryptionKeyVersion, digestKeyVersion) } },
            { "$nor", new BsonArray { HasTenantAndId() } }
        };
        var found = await Collection(collection).Find(filter).Project(new BsonDocument("_id", 1)).ToListAsync(cancellationToken);
        return found.Select(document => document["_id"].ToString()!).ToArray();
    }

    public Task<long> CountOutdatedAsync(
        EmployeeProtectedCollection collection,
        string encryptionKeyVersion,
        string digestKeyVersion,
        CancellationToken cancellationToken)
        => Collection(collection).CountDocumentsAsync(
            Outdated(collection, encryptionKeyVersion, digestKeyVersion),
            cancellationToken: cancellationToken);

    public async Task<EmployeeProtectedFields?> ReadFieldsAsync(
        EmployeeProtectedCollection collection,
        EmployeeProtectedRecordReference record,
        CancellationToken cancellationToken)
    {
        var document = await Collection(collection).Find(ById(record))
            .Project(new BsonDocument(ProtectedField, 1))
            .FirstOrDefaultAsync(cancellationToken);
        if (document is null || !document.TryGetValue(ProtectedField, out var fields) || fields is not BsonDocument stored)
        {
            return null;
        }

        var place = collection == EmployeeProtectedCollection.Employees
            ? EmployeeProtectedRecord.Employee(record.TenantId, record.RecordId)
            : EmployeeProtectedRecord.Draft(record.TenantId, record.RecordId);
        var version = VersionIn(stored);
        // The renewal makes the digests again from the values. They are read because a digest without its text is a lost value.
        return new EmployeeProtectedFields
        {
            DateOfBirth = TextIn(stored, nameof(EmployeeProtectedFields.DateOfBirth), place, version),
            PersonalEmail = TextIn(stored, nameof(EmployeeProtectedFields.PersonalEmail), place, version),
            MobilePhone = TextIn(stored, nameof(EmployeeProtectedFields.MobilePhone), place, version),
            EnteredDateOfBirth = TextIn(stored, nameof(EmployeeProtectedFields.EnteredDateOfBirth), place, version, EmployeeSensitiveFieldNames.EnteredDateOfBirth),
            DateOfBirthDigest = TextIn(stored, nameof(EmployeeProtectedFields.DateOfBirthDigest), place, version, nameof(EmployeeProtectedFields.DateOfBirth)),
            PersonalEmailDigest = TextIn(stored, nameof(EmployeeProtectedFields.PersonalEmailDigest), place, version, nameof(EmployeeProtectedFields.PersonalEmail)),
            EncryptionKeyVersion = version,
            DigestKeyVersion = VersionIn(stored, nameof(EmployeeProtectedFields.DigestKeyVersion))
        };
    }

    public async Task<bool> ReplaceFieldsAsync(
        EmployeeProtectedCollection collection,
        EmployeeProtectedRecordReference record,
        EmployeeProtectedFields read,
        EmployeeProtectedFields renewed,
        CancellationToken cancellationToken)
    {
        // Every write encrypts with a new nonce, so equal texts mean that nobody wrote these values since they were read.
        var filter = ById(record);
        foreach (var (field, value) in Values(read))
        {
            filter[$"{ProtectedField}.{field}"] = value is null ? BsonNull.Value : value;
        }

        var result = await Collection(collection).UpdateOneAsync(
            sessionContext.RequireSession(),
            filter,
            new BsonDocument("$set", new BsonDocument(ProtectedField, renewed.ToBsonDocument())),
            cancellationToken: cancellationToken);
        return result.ModifiedCount == 1;
    }

    public async Task<EmployeeChangeHistory?> ReadHistoryAsync(EmployeeProtectedRecordReference record, CancellationToken cancellationToken)
    {
        var document = await Collection(EmployeeProtectedCollection.ChangeHistory).Find(ById(record))
            .Project(new BsonDocument { { HistoryChanges, 1 }, { HistoryVersion, 1 } })
            .FirstOrDefaultAsync(cancellationToken);
        if (document is null)
        {
            return null;
        }

        var place = EmployeeProtectedRecord.History(record.TenantId, record.RecordId);
        var version = VersionIn(document);
        if (!document.TryGetValue(HistoryChanges, out var stored) || stored is not BsonArray changes || changes.Any(change => change is not BsonDocument))
        {
            throw Malformed(place, HistoryChanges, version);
        }

        return new EmployeeChangeHistory
        {
            Id = record.RecordId,
            TenantId = record.TenantId,
            EncryptionKeyVersion = version,
            Changes = changes.Select(change => ChangeOf(change.AsBsonDocument, place, version)).ToList()
        };
    }

    public async Task<bool> ReplaceHistoryValuesAsync(
        EmployeeChangeHistory read,
        IReadOnlyList<EmployeeFieldChange> renewed,
        string encryptionKeyVersion,
        CancellationToken cancellationToken)
    {
        var filter = ById(new EmployeeProtectedRecordReference(read.TenantId, read.Id));
        filter[HistoryVersion] = read.EncryptionKeyVersion is { } version ? version : BsonNull.Value;

        var result = await Collection(EmployeeProtectedCollection.ChangeHistory).UpdateOneAsync(
            sessionContext.RequireSession(),
            filter,
            new BsonDocument("$set", new BsonDocument
            {
                { HistoryChanges, new BsonArray(renewed.Select(change => change.ToBsonDocument())) },
                { HistoryVersion, encryptionKeyVersion }
            }),
            cancellationToken: cancellationToken);
        return result.ModifiedCount == 1;
    }

    public async Task<Guid?> FindKeyCheckIdAsync(EmployeeProtectionKeyKind kind, string keyVersion, CancellationToken cancellationToken)
        => (await database.GetCollection<EmployeeProtectionKeyCheck>(HcmCollections.ProtectionKeys)
            .Find(check => check.KeyKind == kind && check.KeyVersion == keyVersion)
            .FirstOrDefaultAsync(cancellationToken))?.Id;

    private static IEnumerable<(string Field, string? Value)> Values(EmployeeProtectedFields fields)
    {
        yield return (nameof(fields.DateOfBirth), fields.DateOfBirth);
        yield return (nameof(fields.PersonalEmail), fields.PersonalEmail);
        yield return (nameof(fields.MobilePhone), fields.MobilePhone);
        yield return (nameof(fields.EnteredDateOfBirth), fields.EnteredDateOfBirth);
    }

    private static BsonDocument Outdated(EmployeeProtectedCollection collection, string encryptionKeyVersion, string digestKeyVersion)
        => collection == EmployeeProtectedCollection.ChangeHistory
            ? new BsonDocument("$or", new BsonArray
            {
                new BsonDocument(HistoryVersion, new BsonDocument { { "$type", "string" }, { "$ne", encryptionKeyVersion } }),
                // Most rows hold no sensitive value and rightly name no version.
                new BsonDocument
                {
                    { HistoryVersion, new BsonDocument("$not", new BsonDocument("$type", "string")) },
                    { HistoryChanges, new BsonDocument("$elemMatch", HoldsSensitiveValue()) }
                }
            })
            : new BsonDocument
            {
                { ProtectedField, new BsonDocument("$type", "object") },
                {
                    "$or", new BsonArray
                    {
                        new BsonDocument(EncryptionVersion, new BsonDocument("$ne", encryptionKeyVersion)),
                        new BsonDocument(DigestVersion, new BsonDocument("$ne", digestKeyVersion))
                    }
                }
            };

    private static BsonDocument HoldsSensitiveValue()
    {
        var value = new BsonDocument("$nin", new BsonArray { BsonNull.Value, string.Empty });
        return new BsonDocument
        {
            { "Field", new BsonDocument("$in", new BsonArray(EmployeeSensitiveFieldNames.All)) },
            { "$or", new BsonArray { new BsonDocument("OldValue", value), new BsonDocument("NewValue", value) } }
        };
    }

    /// <summary>The renewal files its audit row under the tenant of the record, and writes the record by both ids.</summary>
    private static BsonDocument HasTenantAndId()
        => new()
        {
            { "TenantId", new BsonDocument { { "$regex", IdForm }, { "$ne", Text(Guid.Empty) } } },
            { "_id", new BsonDocument("$regex", IdForm) }
        };

    private static EmployeeFieldChange ChangeOf(BsonDocument change, EmployeeProtectedRecord row, string? version)
    {
        var field = TextIn(change, nameof(EmployeeFieldChange.Field), row, version) ?? throw Malformed(row, HistoryChanges, version);
        return new EmployeeFieldChange
        {
            Field = field,
            OldValue = TextIn(change, nameof(EmployeeFieldChange.OldValue), row, version, field),
            NewValue = TextIn(change, nameof(EmployeeFieldChange.NewValue), row, version, field)
        };
    }

    private static string? VersionIn(BsonDocument document, string name = HistoryVersion)
        => document.TryGetValue(name, out var version) && version is BsonString text ? text.Value : null;

    private static string? TextIn(BsonDocument document, string name, EmployeeProtectedRecord place, string? version, string? field = null)
        => document.GetValue(name, BsonNull.Value) switch
        {
            BsonNull => null,
            BsonString text => text.Value,
            _ => throw Malformed(place, field ?? name, version)
        };

    private static EmployeeProtectedFieldUnreadableException Malformed(EmployeeProtectedRecord place, string field, string? version)
        => new(place, field, version, EmployeeProtectedFieldUnreadableException.MalformedValue);

    private static BsonDocument ById(EmployeeProtectedRecordReference record)
        => new() { { "_id", Text(record.RecordId) }, { "TenantId", Text(record.TenantId) } };

    private static string Text(Guid id) => id.ToString("D");

    private IMongoCollection<BsonDocument> Collection(EmployeeProtectedCollection collection)
        => database.GetCollection<BsonDocument>(HcmCollections.NameOf(collection));
}
