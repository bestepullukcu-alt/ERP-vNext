using Diten.InventoryService.Persistence.Quarantine;
using Diten.InventoryService.Tests.TestInfrastructure;
using MongoDB.Driver;
using Xunit;

namespace Diten.InventoryService.Tests.Quarantine;

/// <summary>
/// WP-0175-Q5-03 K-9 — the <c>listHoldsBySource</c> index on the holds collection: tenant-first (DB-001), then the company and the
/// source document's module + id (the driver stores the nested <c>Id</c> member as <c>_id</c>, the element the repository's filter
/// reads, so the index covers it); NOT unique (a source document has many holds), so it is not in the unique-index list.
/// </summary>
public sealed class HoldSourceDocumentIndexTests : IClassFixture<QuarantineApiFactory>
{
    private readonly QuarantineApiFactory _factory;

    public HoldSourceDocumentIndexTests(QuarantineApiFactory factory) => _factory = factory;

    [Fact]
    public void The_holds_collection_has_the_non_unique_tenant_first_source_document_index()
    {
        _ = _factory.Services; // the host first: the index gate has run
        var indexes = _factory.Collection(QuarantineCollections.Holds).Indexes.List().ToList();

        var index = Assert.Single(indexes, i => i["name"].AsString == QuarantineIndexConfiguration.HoldSourceDocumentIndex);
        Assert.Equal("ix_quarantine_hold_source_document", QuarantineIndexConfiguration.HoldSourceDocumentIndex);
        Assert.False(index.Contains("unique") && index["unique"].ToBoolean());
        Assert.Equal(["TenantId", "LegalEntityId", "SourceDocument.Module", "SourceDocument._id"], index["key"].AsBsonDocument.Names);
        Assert.DoesNotContain(QuarantineIndexConfiguration.HoldSourceDocumentIndex, QuarantineIndexConfiguration.UniqueIndexes);
    }
}
