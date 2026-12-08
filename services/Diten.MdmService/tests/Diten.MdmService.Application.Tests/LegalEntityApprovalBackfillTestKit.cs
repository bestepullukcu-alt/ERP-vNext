using System.Collections.Concurrent;
using Diten.MdmService.Api.Services.LegalEntities;
using Diten.MdmService.Application.Common;
using Diten.MdmService.Application.Contracts.Audit;
using Diten.MdmService.Domain.Entities;
using Diten.MdmService.Domain.Enums;
using Diten.MdmService.Persistence;
using Diten.MdmService.Persistence.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.MdmService.Application.Tests;

/// <summary>
/// MOD-0220 §22.3.1 (MDM-0220-DL1) — what the legacy approval backfill tests of this project share: the production
/// registration (AddApplication + AddPersistence + the runner as Program.cs registers it), the AC-T6 seed table and raw
/// BSON reads. Used only by the DL-1 test classes of this project.
/// </summary>
internal static class LegalEntityApprovalBackfillTestKit
{
    public const string LegalEntities = "mdm_legal_entities";
    public const string Receipts = "mdm_legal_entity_approval_backfill_receipts";
    public const string Markers = "mdm_maintenance_markers";
    public const string MarkerKey = "mdm-0220-dl1-legacy-approval-backfill";
    public const string NotApplicable = "LEGAL_ENTITY_APPROVAL_BACKFILL_NOT_APPLICABLE";
    public const string Failed = "LEGAL_ENTITY_APPROVAL_BACKFILL_FAILED";

    // A fixed past instant, so a transfer's UpdatedAt is visibly different.
    public static readonly DateTimeOffset SeededAt = new(2025, 3, 4, 5, 6, 7, TimeSpan.Zero);

    /// <summary>
    /// The production composition of the backfill: AddApplication (MediatR, its behaviours, the handler), AddPersistence
    /// (the store, the Guid serializer, the class maps) and the runner singleton (as Program.cs registers it). The audit
    /// forwarder is the test's recorder (Platform is another service).
    /// </summary>
    public static ServiceProvider Provider(
        string connectionString, string db, IPlatformAuditForwarder forwarder, bool allowNonTransactionalWrites = false)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Mongo:ConnectionString"] = connectionString,
                ["Mongo:DatabaseName"] = db
            })
            .Build();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddApplication();
        services.AddPersistence(configuration, runStartupMaintenance: false);
        services.AddSingleton(new BrandProductStoreOptions { AllowNonTransactionalWrites = allowNonTransactionalWrites });
        services.AddSingleton(forwarder);
        services.AddSingleton<LegalEntityApprovalStatusBackfillRunner>();
        return services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
    }

    public static IMongoDatabase Database(ServiceProvider provider, string db) =>
        provider.GetRequiredService<IMongoClient>().GetDatabase(db);

    public static async Task ResetAsync(ServiceProvider provider, string db)
    {
        var client = provider.GetRequiredService<IMongoClient>();
        await client.DropDatabaseAsync(db);
    }

    public static Task RunAsync(ServiceProvider provider) =>
        provider.GetRequiredService<LegalEntityApprovalStatusBackfillRunner>().RunAsync(CancellationToken.None);

    /// <summary>One document of the AC-T6 seed table (pack §22.4 AC-T6): row key R01…R10.</summary>
    public sealed record SeedDocument(string Row, Guid Id, Guid TenantId, int? Approval, int Operational, bool Deleted,
        bool Transferred);

    /// <summary>
    /// The AC-T6 table, written through the production class map and then shaped raw: "absent" rows lose the
    /// ApprovalStatus element ($unset), row 8 gets the undefined number 7. Tenant A unless the row names B.
    /// </summary>
    public static async Task<IReadOnlyList<SeedDocument>> SeedAc6Async(IMongoDatabase database, Guid tenantA, Guid tenantB)
    {
        var rows = new List<SeedDocument>
        {
            new("R01", Guid.NewGuid(), tenantA, null, 4, false, true),
            new("R02", Guid.NewGuid(), tenantA, null, 5, false, true),
            new("R03", Guid.NewGuid(), tenantA, null, 6, false, true),
            new("R04", Guid.NewGuid(), tenantA, null, 1, false, true),
            new("R04", Guid.NewGuid(), tenantA, null, 2, false, true),
            new("R04", Guid.NewGuid(), tenantA, null, 3, false, true),
            new("R05", Guid.NewGuid(), tenantA, 1, 4, false, true),
            new("R06", Guid.NewGuid(), tenantA, 1, 1, false, true),
            new("R07", Guid.NewGuid(), tenantA, 2, 4, false, false),
            new("R07", Guid.NewGuid(), tenantA, 4, 4, false, false),
            new("R08", Guid.NewGuid(), tenantA, 7, 4, false, false),
            new("R09", Guid.NewGuid(), tenantA, null, 4, true, false),
            new("R09", Guid.NewGuid(), tenantA, 1, 4, true, false),
            new("R10", Guid.NewGuid(), tenantB, null, 4, false, true)
        };
        var number = 0;
        foreach (var row in rows)
        {
            number++;
            await InsertAsync(database, row, $"{row.Row}-{number:00}");
        }

        return rows;
    }

    public static async Task InsertAsync(IMongoDatabase database, SeedDocument row, string code)
    {
        var typed = database.GetCollection<LegalEntity>(LegalEntities);
        await typed.InsertOneAsync(new LegalEntity
        {
            Id = row.Id,
            TenantId = row.TenantId,
            Code = code,
            LegalName = "Legacy company " + code,
            LegalFormCode = "CORPORATION",
            OrganizationRoleCode = "LEGALENTITY",
            CountryCode = "TR",
            BaseCurrencyCode = "TRY",
            RegisteredAddressJson = string.Empty,
            OperationalStatus = (LegalEntityOperationalStatus)row.Operational,
            IsDeleted = row.Deleted,
            Version = 2,
            CreatedAt = SeededAt,
            UpdatedAt = SeededAt
        });
        var raw = Raw(database);
        var update = row.Approval is { } value
            ? Builders<BsonDocument>.Update.Set("ApprovalStatus", new BsonInt32(value))
            : Builders<BsonDocument>.Update.Unset("ApprovalStatus");
        await raw.UpdateOneAsync(ById(row.Id), update);
    }

    public static IMongoCollection<BsonDocument> Raw(IMongoDatabase database) =>
        database.GetCollection<BsonDocument>(LegalEntities);

    public static FilterDefinition<BsonDocument> ById(Guid id) =>
        Builders<BsonDocument>.Filter.Eq("_id", new BsonBinaryData(id, GuidRepresentation.Standard));

    public static BsonBinaryData Uuid(Guid id) => new(id, GuidRepresentation.Standard);

    public static Task<BsonDocument> RawRowAsync(IMongoDatabase database, Guid id) =>
        Raw(database).Find(ById(id)).SingleAsync();

    public static async Task<Dictionary<Guid, BsonDocument>> SnapshotAsync(IMongoDatabase database, IEnumerable<SeedDocument> rows)
    {
        var result = new Dictionary<Guid, BsonDocument>();
        foreach (var row in rows)
            result[row.Id] = await RawRowAsync(database, row.Id);
        return result;
    }

    public static Task<List<BsonDocument>> ReceiptsAsync(IMongoDatabase database) =>
        database.GetCollection<BsonDocument>(Receipts).Find(Builders<BsonDocument>.Filter.Empty).ToListAsync();

    public static Task<List<BsonDocument>> ReceiptsOfAsync(IMongoDatabase database, Guid legalEntityId) =>
        database.GetCollection<BsonDocument>(Receipts)
            .Find(Builders<BsonDocument>.Filter.Eq("LegalEntityId", Uuid(legalEntityId))).ToListAsync();

    public static Task<List<BsonDocument>> MarkersOfAsync(IMongoDatabase database, Guid tenantId) =>
        database.GetCollection<BsonDocument>(Markers)
            .Find(Builders<BsonDocument>.Filter.Eq("_id", $"{MarkerKey}:{tenantId:D}")).ToListAsync();

    public static Task DeleteMarkerAsync(IMongoDatabase database, Guid tenantId) =>
        database.GetCollection<BsonDocument>(Markers)
            .DeleteOneAsync(Builders<BsonDocument>.Filter.Eq("_id", $"{MarkerKey}:{tenantId:D}"));

    /// <summary>
    /// Failure injection at the database (no hook in production code): the receipts collection is created with a
    /// validator, so every receipt insert it rejects fails on the server, inside the store's own write.
    /// </summary>
    public static Task RejectReceiptsAsync(IMongoDatabase database, FilterDefinition<BsonDocument> accepted) =>
        database.CreateCollectionAsync(Receipts, new CreateCollectionOptions<BsonDocument>
        {
            Validator = accepted,
            ValidationAction = DocumentValidationAction.Error,
            ValidationLevel = DocumentValidationLevel.Strict
        });

    /// <summary>A validator no receipt can meet: every insert is refused.</summary>
    public static FilterDefinition<BsonDocument> NoReceiptAccepted =>
        Builders<BsonDocument>.Filter.Exists("MDM0220DL1TestRejectsEveryReceipt", true);

    public static Task LiftReceiptValidatorAsync(IMongoDatabase database) =>
        database.RunCommandAsync<BsonDocument>(new BsonDocument
        {
            { "collMod", Receipts },
            { "validator", new BsonDocument() },
            { "validationLevel", "off" }
        });

    /// <summary>The changed row: only ApprovalStatus (3), UpdatedAt and Version (+1) differ; every other element is equal.</summary>
    public static void AssertTransferredOnly(BsonDocument before, BsonDocument after)
    {
        Assert.Equal(BsonType.Int32, after["ApprovalStatus"].BsonType);
        Assert.Equal(3, after["ApprovalStatus"].AsInt32);
        Assert.Equal(before["Version"].AsInt32 + 1, after["Version"].AsInt32);
        Assert.NotEqual(before["UpdatedAt"], after["UpdatedAt"]);
        Assert.Equal(before["UpdatedAt"].BsonType, after["UpdatedAt"].BsonType);
        Assert.Equal(Without(before), Without(after));
    }

    private static BsonDocument Without(BsonDocument document)
    {
        var copy = document.DeepClone().AsBsonDocument;
        copy.Remove("ApprovalStatus");
        copy.Remove("UpdatedAt");
        copy.Remove("Version");
        return copy;
    }

    /// <summary>The production repository of the tenant (strict class map, tenant + soft-delete filter).</summary>
    public static LegalEntityRepository RepositoryOf(IMongoDatabase database, Guid tenantId)
    {
        var tenant = new TenantContext();
        tenant.SetTenant(tenantId);
        return new LegalEntityRepository(database, tenant);
    }

    public static bool StillEligible(BsonDocument row) =>
        !row["IsDeleted"].AsBoolean && (!row.Contains("ApprovalStatus") || row["ApprovalStatus"] == 1);
}

/// <summary>The central audit forwarder of the DL-1 tests: Platform is another service, its hand-over is recorded.</summary>
internal sealed class BackfillRecordingForwarder : IPlatformAuditForwarder
{
    public ConcurrentQueue<AuditForwardRequest> Forwarded { get; } = new();

    public Task ForwardAsync(AuditForwardRequest request, CancellationToken ct = default)
    {
        Forwarded.Enqueue(request);
        return Task.CompletedTask;
    }

    public IReadOnlyList<AuditForwardRequest> Backfills() =>
        Forwarded.Where(x => x.RequestType == "BackfillLegacyLegalEntityApprovalStatusCommand").ToList();
}
