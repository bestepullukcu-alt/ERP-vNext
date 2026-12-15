using System.Text.Json;
using Diten.MdmService.Domain.Entities;
using Diten.MdmService.Domain.Enums;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.MdmService.Api.Tests;

/// <summary>
/// MOD-0220 §22 (MDM-0220-DL1) — what this project's DL-1 tests share: Legal Entity rows written through the production
/// class map (and shaped raw where a row needs it), and the AC-T6 seed. Bodies are read by name (JsonElement): no DL-1
/// test of this project refers to the lookup DTO type.
/// </summary>
internal static class LegalEntityApprovalBackfillHttpKit
{
    public const string LegalEntities = "mdm_legal_entities";
    public const string Read = "mdm.legal-entities.read";
    public const string Create = "mdm.legal-entities.create";
    public const string Update = "mdm.legal-entities.update";

    public static readonly string[] SevenProperties =
        ["legalEntityId", "code", "legalName", "displayName", "lifecycleState", "referenceable", "approvalStatus"];

    public static readonly string[] FourApprovalValues = ["DRAFT", "SUBMITTED", "APPROVED", "REJECTED"];

    public sealed record Row(Guid Id, Guid TenantId, string Code, string LegalName, int Operational, int? Approval,
        bool Deleted = false, string? DisplayName = null);

    public static Row NewRow(Guid tenantId, int operational, int? approval, bool deleted = false, string? displayName = null)
    {
        var id = Guid.NewGuid();
        var code = "DL1-" + id.ToString("N")[..10].ToUpperInvariant();
        return new Row(id, tenantId, code, "Company " + code, operational, approval, deleted, displayName);
    }

    /// <summary>Typed insert (the host's class map, Guid representation and DateTimeOffset shape), then raw shaping:
    /// <c>Approval == null</c> leaves no ApprovalStatus element; a number is stored as that Int32.</summary>
    public static async Task InsertAsync(IMongoDatabase database, Row row)
    {
        await database.GetCollection<LegalEntity>(LegalEntities).InsertOneAsync(new LegalEntity
        {
            Id = row.Id,
            TenantId = row.TenantId,
            Code = row.Code,
            LegalName = row.LegalName,
            DisplayName = row.DisplayName,
            LegalFormCode = "CORPORATION",
            OrganizationRoleCode = "LEGALENTITY",
            CountryCode = "TR",
            BaseCurrencyCode = "TRY",
            OperationalStatus = (LegalEntityOperationalStatus)row.Operational,
            IsDeleted = row.Deleted,
            Version = 1
        });
        var update = row.Approval is { } value
            ? Builders<BsonDocument>.Update.Set("ApprovalStatus", new BsonInt32(value))
            : Builders<BsonDocument>.Update.Unset("ApprovalStatus");
        await Raw(database).UpdateOneAsync(ById(row.Id), update);
    }

    public static IMongoCollection<BsonDocument> Raw(IMongoDatabase database) =>
        database.GetCollection<BsonDocument>(LegalEntities);

    public static FilterDefinition<BsonDocument> ById(Guid id) =>
        Builders<BsonDocument>.Filter.Eq("_id", new BsonBinaryData(id, GuidRepresentation.Standard));

    public static Task<BsonDocument> RawRowAsync(IMongoDatabase database, Guid id) => Raw(database).Find(ById(id)).SingleAsync();

    /// <summary>The AC-T6 table (pack §22.4) for two tenants of the caller: 14 documents, 9 of them eligible.</summary>
    public static async Task<IReadOnlyList<Row>> SeedAc6Async(IMongoDatabase database, Guid tenantA, Guid tenantB)
    {
        var rows = new List<Row>
        {
            NewRow(tenantA, 4, null), NewRow(tenantA, 5, null), NewRow(tenantA, 6, null),
            NewRow(tenantA, 1, null), NewRow(tenantA, 2, null), NewRow(tenantA, 3, null),
            NewRow(tenantA, 4, 1), NewRow(tenantA, 1, 1),
            NewRow(tenantA, 4, 2), NewRow(tenantA, 4, 4), NewRow(tenantA, 4, 7),
            NewRow(tenantA, 4, null, deleted: true), NewRow(tenantA, 4, 1, deleted: true),
            NewRow(tenantB, 4, null)
        };
        foreach (var row in rows) await InsertAsync(database, row);
        return rows;
    }

    public static bool Eligible(Row row) => !row.Deleted && row.Approval is null or 1;

    public static string ApprovalName(int value) => value switch
    {
        1 => "DRAFT",
        2 => "SUBMITTED",
        3 => "APPROVED",
        4 => "REJECTED",
        _ => throw new ArgumentOutOfRangeException(nameof(value))
    };

    /// <summary>The seven properties by name and JSON kind (order not asserted).</summary>
    public static void AssertSevenProperties(JsonElement data)
    {
        Assert.Equal(JsonValueKind.Object, data.ValueKind);
        var names = data.EnumerateObject().Select(x => x.Name).OrderBy(x => x, StringComparer.Ordinal).ToArray();
        Assert.Equal(SevenProperties.OrderBy(x => x, StringComparer.Ordinal).ToArray(), names);
        Assert.Equal(JsonValueKind.String, data.GetProperty("legalEntityId").ValueKind);
        Assert.Equal(JsonValueKind.String, data.GetProperty("code").ValueKind);
        Assert.Equal(JsonValueKind.String, data.GetProperty("legalName").ValueKind);
        Assert.Contains(data.GetProperty("displayName").ValueKind, new[] { JsonValueKind.String, JsonValueKind.Null });
        Assert.Equal(JsonValueKind.String, data.GetProperty("lifecycleState").ValueKind);
        Assert.Contains(data.GetProperty("referenceable").ValueKind, new[] { JsonValueKind.True, JsonValueKind.False });
        Assert.Equal(JsonValueKind.String, data.GetProperty("approvalStatus").ValueKind);
        Assert.Contains(data.GetProperty("approvalStatus").GetString(), FourApprovalValues);
    }
}
