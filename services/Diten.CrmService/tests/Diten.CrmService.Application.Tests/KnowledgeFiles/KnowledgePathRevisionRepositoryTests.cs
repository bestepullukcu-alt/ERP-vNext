using Diten.CrmService.Domain.Entities;
using Diten.CrmService.Domain.Repositories;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.CrmService.Application.Tests.KnowledgeFiles;

/// <summary>MOD-0162-FU06 §3.2 — what <c>ListReleaseStateStepFilesAsync</c> brings back from a real mongod.</summary>
[Collection(KnowledgeFileApiCollection.Name)]
public sealed class KnowledgePathRevisionRepositoryTests(KnowledgeFileApiFactory host) : KnowledgeFileApiTest(host)
{
    private static readonly DateTimeOffset Submitted = new(2026, 3, 1, 9, 30, 0, TimeSpan.Zero);

    [Fact]
    public async Task Release_state_step_files_include_withdrawn_with_state()
    {
        var content = await ContentAsync();
        var at = Submitted.AddDays(2);
        var (released, _) = await ApprovedAsync(content, stateAt: at);
        var (withdrawn, _) = await ApprovedAsync(content, state: KnowledgePathReleaseStates.Withdrawn, stateAt: at.AddDays(1));
        await ApprovedAsync(content, state: null);
        await ApprovedAsync(content, status: KnowledgePathRevisionStatuses.InReview, state: null);

        var rows = await Revisions.ListReleaseStateStepFilesAsync(Tenant, default);

        Assert.Equal(2, rows.Count);
        Assert.Contains(rows, r => (r.PathId, r.State, r.StateAt) == (released.Id, "released", at));
        Assert.Contains(rows, r => (r.PathId, r.State, r.StateAt) == (withdrawn.Id, "withdrawn", at.AddDays(1)));
        Assert.Empty(await Revisions.ListReleaseStateStepFilesAsync(Guid.NewGuid(), default));
    }

    [Fact]
    public async Task Release_state_step_files_carry_submitted_at()
    {
        await ApprovedAsync(await ContentAsync(), submittedAt: Submitted);

        Assert.Equal(Submitted, Assert.Single(await Revisions.ListReleaseStateStepFilesAsync(Tenant, default)).SubmittedAt);
    }

    [Fact]
    public async Task Release_state_step_files_carry_file_ref()
    {
        var content = await FileContentAsync(Platform.Document(Tenant), set: c => c.Url = "https://video.example/1");
        await ApprovedAsync(content);

        var step = Assert.Single(Assert.Single(await Revisions.ListReleaseStateStepFilesAsync(Tenant, default)).Steps);

        Assert.Equal(
            new KnowledgePathReleaseStepFile(
                content.Id, content.PinnedFile!.VersionId, true, "https://video.example/1", content.FileRef),
            step);
    }

    /// <summary>A step written before FU06 has none of the four fields.</summary>
    [Fact]
    public async Task A_step_without_the_fields_reads_as_not_recorded()
    {
        var content = await ContentAsync();
        var (_, revision) = await ApprovedAsync(content, recorded: false);
        var unset = Builders<BsonDocument>.Update.Combine(
            new[] { "FileVersionId", "FileVersionRecorded", "Url", "FileRef" }
                .Select(f => Builders<BsonDocument>.Update.Unset("Snapshot.Steps.0." + f)));
        await Host.Database.GetCollection<BsonDocument>("knowledge_path_revisions")
            .UpdateOneAsync(Builders<BsonDocument>.Filter.Eq("_id", revision.Id.ToString()), unset);

        var step = Assert.Single(Assert.Single(await Revisions.ListReleaseStateStepFilesAsync(Tenant, default)).Steps);

        Assert.Equal(new KnowledgePathReleaseStepFile(content.Id, null, false, null, null), step);
    }

    /// <summary>The embedded pin keeps the string-Guid convention of the class maps.</summary>
    [Fact]
    public async Task Pin_ids_are_stored_as_strings_and_come_back()
    {
        var content = await FileContentAsync(Platform.Document(Tenant));

        var raw = await Host.Database.GetCollection<BsonDocument>("knowledge_contents")
            .Find(Builders<BsonDocument>.Filter.Eq("_id", content.Id.ToString())).SingleAsync();

        Assert.Equal(content.PinnedFile!.VersionId.ToString(), raw["PinnedFile"]["VersionId"].AsString);
        Assert.Equal(content.PinnedFile.DocumentId.ToString(), raw["PinnedFile"]["DocumentId"].AsString);
        Assert.Equal(content.PinnedFile.VersionId, (await StoredAsync(content.Id)).PinnedFile!.VersionId);
    }
}
