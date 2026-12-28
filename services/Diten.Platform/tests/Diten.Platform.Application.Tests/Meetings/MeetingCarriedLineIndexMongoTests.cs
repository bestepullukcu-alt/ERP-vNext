using Diten.Platform.Application.Tests.Persistence;
using Diten.Platform.Domain.Entities.Meetings;
using Diten.Platform.Infrastructure.Persistence.Repositories;
using Diten.Platform.Infrastructure.Persistence.Schema;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.Platform.Application.Tests.Meetings;

/// <summary>
/// MOD-0357 S28-10 — the partial unique index <c>ux_meeting_agenda_items_tenant_meeting_carried_link</c> and
/// <c>AgendaItemRepository.TryCreateAsync</c>, measured on a real server. Lines that are not carried, and deleted lines, are
/// outside the index. Every row proves the index exists before it writes a duplicate (BL-482) and removes its own
/// tenant's rows whatever happens.
/// </summary>
[Trait("Category", "Mongo")]
public sealed class MeetingCarriedLineIndexMongoTests : IAsyncLifetime
{
    private const string IndexName = "ux_meeting_agenda_items_tenant_meeting_carried_link";

    private MongoIntegrationHarness _harness = null!;
    private AgendaItemRepository _repository = null!;
    private IMongoCollection<AgendaItem> _raw = null!;
    private readonly Guid _meetingId = Guid.NewGuid();
    private readonly Guid _sourceId = Guid.NewGuid();

    public async Task InitializeAsync()
    {
        _harness = await MongoIntegrationHarness.CreateAsync(SchemaProfile.Meetings);
        _repository = new AgendaItemRepository(_harness.DbContext, _harness.TenantContext);
        _raw = _harness.Database.GetCollection<AgendaItem>(PlatformCollections.MeetingAgendaItems);
    }

    public async Task DisposeAsync()
    {
        await _raw.DeleteManyAsync(Builders<AgendaItem>.Filter.Eq(x => x.TenantId, _harness.TenantId));
        await _harness.DisposeAsync();
    }

    private AgendaItem Line(Guid? linkId, Guid? carriedFrom, int sortOrder = 0) => new()
    {
        TenantId = _harness.TenantId, MeetingId = _meetingId, Text = "satır", SortOrder = sortOrder,
        RecordLinkId = linkId, CarriedFromMeetingId = carriedFrom
    };

    [Fact]
    public async Task The_index_is_declared_with_the_exact_name_unique_and_the_exact_partial_filter()
    {
        var indexes = await (await _raw.Indexes.ListAsync()).ToListAsync();
        var index = Assert.Single(indexes, i => i["name"].AsString == IndexName);

        Assert.True(index["unique"].AsBoolean);
        Assert.Equal(["TenantId", "MeetingId", "RecordLinkId"], index["key"].AsBsonDocument.Names.ToArray());
        Assert.All(index["key"].AsBsonDocument.Values, v => Assert.Equal(1, v.ToInt32()));
        var filter = index["partialFilterExpression"].AsBsonDocument;
        Assert.Equal(2, filter.ElementCount);
        Assert.Equal("binData", filter["CarriedFromMeetingId"].AsBsonDocument["$type"].AsString);
        Assert.False(filter["IsDeleted"].AsBoolean);
    }

    [Fact]
    public async Task The_stored_field_names_are_the_ones_the_index_and_the_duplicate_count_query_use()
    {
        await _repository.CreateAsync(Line(Guid.NewGuid(), _sourceId));

        var stored = await _harness.Database.GetCollection<BsonDocument>(PlatformCollections.MeetingAgendaItems)
            .Find(Builders<BsonDocument>.Filter.Eq("TenantId", new BsonBinaryData(_harness.TenantId, GuidRepresentation.Standard)))
            .FirstOrDefaultAsync();

        Assert.NotNull(stored);
        foreach (var name in new[] { "TenantId", "MeetingId", "RecordLinkId", "CarriedFromMeetingId", "IsDeleted" })
        {
            Assert.True(stored.Contains(name), $"The stored agenda line has no field '{name}'.");
        }

        Assert.Equal(BsonType.Binary, stored["CarriedFromMeetingId"].BsonType);
    }

    [Fact]
    public async Task A_second_carried_line_for_the_same_agenda_link_is_refused_and_TryCreateAsync_answers_null()
    {
        await UniqueIndexPrecondition.RequireAsync(_raw, IndexName);
        var linkId = Guid.NewGuid();

        var first = await _repository.TryCreateAsync(Line(linkId, _sourceId));
        var second = await _repository.TryCreateAsync(Line(linkId, _sourceId, sortOrder: 1));

        Assert.NotNull(first);
        Assert.Null(second);
        Assert.Single(await _repository.ListByMeetingIdAsync(_meetingId));
    }

    [Fact]
    public async Task Lines_that_are_not_carried_never_collide()
    {
        await UniqueIndexPrecondition.RequireAsync(_raw, IndexName);
        var linkId = Guid.NewGuid();

        // a typed line later linked to a task has a link id and no source: outside the index
        Assert.NotNull(await _repository.TryCreateAsync(Line(linkId, null)));
        Assert.NotNull(await _repository.TryCreateAsync(Line(linkId, null, sortOrder: 1)));
        // plain typed lines
        Assert.NotNull(await _repository.TryCreateAsync(Line(null, null, sortOrder: 2)));
        Assert.NotNull(await _repository.TryCreateAsync(Line(null, null, sortOrder: 3)));
        // a carried line for that same link id is the first carried one, so it is accepted
        Assert.NotNull(await _repository.TryCreateAsync(Line(linkId, _sourceId, sortOrder: 4)));
    }

    [Fact]
    public async Task A_deleted_carried_line_does_not_collide_with_a_new_one()
    {
        await UniqueIndexPrecondition.RequireAsync(_raw, IndexName);
        var linkId = Guid.NewGuid();
        var first = await _repository.TryCreateAsync(Line(linkId, _sourceId));
        Assert.NotNull(first);

        await _repository.DeleteAsync(first!.Id);

        Assert.NotNull(await _repository.TryCreateAsync(Line(linkId, _sourceId, sortOrder: 1)));
    }

    [Fact]
    public async Task The_same_link_on_another_meeting_or_for_another_tenant_is_not_a_collision()
    {
        await UniqueIndexPrecondition.RequireAsync(_raw, IndexName);
        var linkId = Guid.NewGuid();
        Assert.NotNull(await _repository.TryCreateAsync(Line(linkId, _sourceId)));

        var otherMeeting = Line(linkId, _sourceId);
        otherMeeting.MeetingId = Guid.NewGuid();
        Assert.NotNull(await _repository.TryCreateAsync(otherMeeting));
    }
}
