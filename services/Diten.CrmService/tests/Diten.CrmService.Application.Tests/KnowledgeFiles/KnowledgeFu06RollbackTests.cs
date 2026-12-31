using Diten.CrmService.Application.Tests.Commercial.Pricing;
using Diten.CrmService.Domain.Entities;
using Diten.CrmService.Persistence.Repositories;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.CrmService.Application.Tests.KnowledgeFiles;

/// <summary>MOD-0162-FU06 — <c>scripts/golive/mod0162-fu06-rollback.js</c> AS IT IS, on documents the production repositories
/// and class maps wrote. The script counts and writes the whole database, so these tests have one of their own on the
/// collection's mongod and leave it empty.</summary>
[Collection(KnowledgeFileApiCollection.Name)]
public sealed class KnowledgeFu06RollbackTests : IDisposable
{
    private const string Script = "mod0162-fu06-rollback.js";
    private static readonly string[] ContentFields = ["PinnedFile", "HcpFacingSetting", "FileRefChangedAt", "UrlChangedAt"];
    private static readonly string[] StepFields = ["FileVersionId", "FileVersionRecorded", "FileRef", "Url"];
    private static readonly DateTimeOffset At = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

    private readonly IMongoDatabase _db;

    public KnowledgeFu06RollbackTests(KnowledgeFileApiFactory host)
        => _db = host.Database.Client.GetDatabase("crm_fu06_rollback_tests");

    public void Dispose() => _db.Client.DropDatabase(_db.DatabaseNamespace.DatabaseName);

    [Fact]
    public async Task After_the_script_no_document_of_any_tenant_has_a_new_field_and_the_rest_is_untouched()
    {
        await ContentAsync();
        await ContentAsync(c => c.ArchivedAt = At);
        await ContentAsync(c => c.IsDeleted = true);
        await ContentAsync(c => (c.PinnedFile, c.FileRefChangedAt, c.UrlChangedAt) = (null, null, null)); // only the setting
        await RevisionAsync();
        await RevisionAsync(steps: 0);
        var (contents, revisions) = (await AllAsync("knowledge_contents"), await AllAsync("knowledge_path_revisions"));
        Assert.All(ContentFields, f => Assert.True(contents[0].Contains(f), f));
        var filled = revisions.Single(r => Steps(r).Count > 0);
        Assert.All(StepFields, f => Assert.All(Steps(filled), s => Assert.True(s.AsBsonDocument.Contains(f), f)));

        var dry = Run("");
        Assert.Contains("KURU", dry);
        Assert.Contains($"veritabanı: {_db.DatabaseNamespace.DatabaseName} · toplam içerik: 4", dry);
        Assert.Contains("knowledge_contents = 4", dry);
        Assert.Contains("knowledge_path_revisions = 1", dry);
        foreach (var wrong in new[] { "yes", "1", "YES " })
        {
            var (exit, _, error) = MongoScript.Run(_db, Script, ("FU06_APPLY", wrong));
            Assert.True(exit != 0, wrong);
            Assert.Contains("FU06_APPLY", error);
        }

        Assert.Equal(contents, await AllAsync("knowledge_contents"));
        Assert.Equal(revisions, await AllAsync("knowledge_path_revisions"));

        Assert.Contains("kalan yeni alan: 0", Run("YES"));

        contents.ForEach(c => Array.ForEach(ContentFields, c.Remove));
        foreach (var step in revisions.SelectMany(Steps))
        {
            Array.ForEach(StepFields, step.AsBsonDocument.Remove);
        }

        Assert.Equal(contents, await AllAsync("knowledge_contents"));
        Assert.Equal(revisions, await AllAsync("knowledge_path_revisions"));
        Assert.All(contents, c => Assert.Equal(("https://a.example", true), (c["Url"].AsString, c.Contains("FileRef"))));
        Assert.Contains("kalan yeni alan: 0", Run("YES")); // a second run changes nothing
    }

    [Theory]
    [InlineData("")]
    [InlineData("YES")]
    public void Stops_in_a_database_without_contents_and_names_it(string apply)
    {
        var (exit, output, error) = MongoScript.Run(_db, Script, ("FU06_APPLY", apply));

        Assert.True(exit != 0, output);
        Assert.Contains($"veritabanı: {_db.DatabaseNamespace.DatabaseName} · toplam içerik: 0", output);
        Assert.Contains("DUR", error);
        Assert.DoesNotContain("kalan yeni alan", output);
    }

    private string Run(string apply)
    {
        var (exit, output, error) = MongoScript.Run(_db, Script, ("FU06_APPLY", apply));
        Assert.True(exit == 0, output + error);
        return output;
    }

    private Task<List<BsonDocument>> AllAsync(string collection)
        => _db.GetCollection<BsonDocument>(collection).Find(new BsonDocument()).Sort("{_id:1}").ToListAsync();

    private static BsonArray Steps(BsonDocument revision) => revision["Snapshot"]["Steps"].AsBsonArray;

    /// <summary>A content of a tenant of its own with every FU06 field filled.</summary>
    private Task ContentAsync(Action<KnowledgeContent>? set = null)
    {
        var document = Guid.NewGuid();
        var content = new KnowledgeContent
        {
            TenantId = Guid.NewGuid(), ContentCode = "KC-1", ContentTitle = "Title", ContentType = KnowledgeContentTypes.Presentation,
            ContentStatus = KnowledgeContentStatuses.Published, SubjectId = Guid.NewGuid(), LanguageCode = "tr",
            ContentVersion = "1.0", EffectiveFrom = At, FileRef = document.ToString("D"), Url = "https://a.example",
            HcpFacingSetting = KnowledgeHcpFacingSettings.No, FileRefChangedAt = At, UrlChangedAt = At,
            PinnedFile = new KnowledgeContentFilePin
            {
                DocumentId = document, VersionId = Guid.NewGuid(), VersionNumber = 1, FileName = "a.pdf",
                MediaType = "application/pdf", ByteSize = 1, Checksum = "aa", UploadedAt = At, PinnedAt = At, PinnedBy = "author"
            }
        };
        set?.Invoke(content);
        return new KnowledgeContentRepository(_db).InsertAsync(content, default);
    }

    private Task RevisionAsync(int steps = 2)
        => new KnowledgePathRevisionRepository(_db).InsertAsync(new KnowledgePathRevision
        {
            TenantId = Guid.NewGuid(), PathId = Guid.NewGuid(), PathCode = "KP-1", PathVersion = "1.0", RevisionNumber = 1,
            Status = KnowledgePathRevisionStatuses.Approved,
            Snapshot = new KnowledgePathRevisionSnapshot
            {
                Steps = Enumerable.Range(1, steps).Select(i => new KnowledgePathRevisionStep
                {
                    StepId = Guid.NewGuid(), StepCode = "S" + i, ContentId = Guid.NewGuid(), FileVersionRecorded = true,
                    FileVersionId = Guid.NewGuid(), FileRef = Guid.NewGuid().ToString("D"), Url = "https://a.example"
                }).ToList()
            },
            ReviewRound = new ClaimReviewRound { SubmittedAt = At }
        }, default);
}
