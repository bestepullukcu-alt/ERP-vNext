using System.Net;
using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Features.Knowledge.Content.Commands;
using Diten.CrmService.Domain.Entities;
using Xunit;

namespace Diten.CrmService.Application.Tests.KnowledgeFiles;

/// <summary>MOD-0162-FU06 §4.1 — which file version a save binds, and that nothing is written when it cannot be proved.</summary>
[Collection(KnowledgeFileApiCollection.Name)]
public sealed class KnowledgeContentPinTests(KnowledgeFileApiFactory host) : KnowledgeFileApiTest(host)
{
    [Fact]
    public async Task Create_update_and_variant_pin_the_current_version()
    {
        var document = Platform.Document(Tenant, versions: 2);
        var source = await ContentAsync(); // no document yet

        var created = await CreateAsync(document);
        await SavedAsync(source.Id, b => b["fileRef"] = document.Id.ToString("D"));
        var variant = await SendCommandAsync(Variant(source.Id, document));

        Assert.Equal(201, variant.StatusCode);
        foreach (var id in new[] { created, source.Id, variant.Data })
        {
            var pin = (await StoredAsync(id)).PinnedFile!;
            Assert.Equal(document.Id, pin.DocumentId);
            Assert.Equal(document.Current.Id, pin.VersionId);
            Assert.Equal(2, pin.VersionNumber);
            Assert.Equal(document.Current.FileName, pin.FileName);
            Assert.Equal(document.Current.MediaType, pin.MediaType);
            Assert.Equal(document.Current.Bytes.Length, pin.ByteSize);
            Assert.Equal(document.Current.Checksum, pin.Checksum);
            Assert.Equal(document.Current.UploadedAt, pin.UploadedAt);
            Assert.True(pin.PinnedAt > DateTimeOffset.UtcNow.AddMinutes(-5));
        }

        // The author's own token, never the service identity.
        Assert.All(Platform.Calls, c =>
        {
            Assert.False(c.IsInternal);
            Assert.False(c.HasInternalKey);
            Assert.Equal(Author, c.Bearer);
        });
    }

    [Fact]
    public async Task Author_without_document_access_cannot_bind()
    {
        var document = Platform.Document(Tenant);
        Platform.CannotView.Add(Author);

        await RefusedOnEveryWriteAsync(document, 400, "knowledge_file_document_not_found");
    }

    /// <summary>The same document: seeing it is not enough, the right to download it is.</summary>
    [Fact]
    public async Task Author_view_without_download_cannot_bind_download_holder_can()
    {
        var document = Platform.Document(Tenant);
        Platform.CannotDownload.Add(Author);
        var content = await RefusedOnEveryWriteAsync(document, 400, "knowledge_file_download_not_permitted");

        var holder = Host.Token(Tenant, Read, Manage);
        var saved = await UpdateAsync(content, b => b["fileRef"] = document.Id.ToString("D"), holder);

        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal(document.Current.Id, (await StoredAsync(content)).PinnedFile!.VersionId);
        Assert.All(Platform.ProbeBodies, b => Assert.Equal(0, b.BytesRead));
    }

    [Fact]
    public async Task Platform_down_writes_nothing()
    {
        var document = Platform.Document(Tenant);
        Platform.Down = true;

        await RefusedOnEveryWriteAsync(document, 503, "knowledge_file_dependency_unavailable");
    }

    [Theory]
    [InlineData(200, 200, null)]
    [InlineData(403, 400, "knowledge_file_download_not_permitted")]
    [InlineData(404, 400, "knowledge_file_document_not_found")]
    [InlineData(500, 503, "knowledge_file_dependency_unavailable")]
    [InlineData(503, 503, "knowledge_file_dependency_unavailable")]
    [InlineData(401, 503, "knowledge_file_dependency_unavailable")]
    [InlineData(206, 503, "knowledge_file_dependency_unavailable")]
    [InlineData(302, 503, "knowledge_file_dependency_unavailable")]
    [InlineData(0, 503, "knowledge_file_dependency_unavailable")] // no answer in time
    public async Task Download_probe_maps_each_status_and_never_reads_body(int probe, int expected, string? code)
    {
        var document = Platform.Document(Tenant);
        var content = await ContentAsync();
        Platform.ProbeStatus = probe;

        var response = await UpdateAsync(content.Id, b =>
        {
            b["fileRef"] = document.Id.ToString("D");
            b["contentTitle"] = "Changed";
        });

        Assert.Equal(expected, (int)response.StatusCode);
        var stored = await StoredAsync(content.Id);
        if (code is null)
        {
            Assert.Equal(document.Current.Id, stored.PinnedFile!.VersionId);
        }
        else
        {
            Assert.Equal(code, await CodeAsync(response));
            Assert.Equal(("Title", null, null), (stored.ContentTitle, stored.FileRef, stored.PinnedFile));
        }

        Assert.Equal(probe == 0 ? 0 : 1, Platform.ProbeBodies.Count);
        Assert.All(Platform.ProbeBodies, b =>
        {
            Assert.Equal(0, b.BytesRead);
            Assert.True(b.Closed);
        });
    }

    /// <summary>The Platform still shows an archived document to its author, but no reader would get the file (K-FU06-3).</summary>
    [Fact]
    public async Task Archived_document_cannot_be_bound_and_a_bound_one_stays_editable()
    {
        var document = Platform.Document(Tenant);
        document.Status = "ARCHIVED";
        await RefusedOnEveryWriteAsync(document, 400, "knowledge_file_document_not_found");

        var bound = await FileContentAsync(document);
        await RefusedAsync(
            await UpdateAsync(bound.Id, b => b["repinFileVersion"] = true), 400, "knowledge_file_document_not_found");
        await SavedAsync(bound.Id, b => b["contentTitle"] = "Title only");
        Assert.Equal(document.Current.Id, (await StoredAsync(bound.Id)).PinnedFile!.VersionId);
    }

    /// <summary>The 10 seconds cover the body: an answer that starts and never ends does not hold the author's save, and
    /// neither does a download that never starts.</summary>
    [Theory]
    [InlineData("body")]
    [InlineData("download")]
    public async Task Stalled_platform_is_503_in_time_and_writes_nothing(string where)
    {
        var document = Platform.Document(Tenant);
        var content = await ContentAsync();
        Platform.DownloadStalls = where == "download";
        Platform.Answer = where == "body"
            ? _ => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StreamContent(new StalledStream()) }
            : null;

        var response = await UpdateAsync(content.Id, b => b["fileRef"] = document.Id.ToString("D"))
            .WaitAsync(TimeSpan.FromSeconds(20));

        await RefusedAsync(response, 503, "knowledge_file_dependency_unavailable");
        Assert.Null((await StoredAsync(content.Id)).FileRef);
    }

    [Fact]
    public async Task Unchanged_fileref_makes_no_platform_call()
    {
        var document = Platform.Document(Tenant);
        var content = await FileContentAsync(document);
        document.Upload();
        Platform.Down = true; // an edit of the title works while the Platform is away

        await SavedAsync(content.Id, b => b["contentTitle"] = "Title only");

        Assert.Empty(Platform.Calls);
        Assert.Equal(document.Versions[0].Id, (await StoredAsync(content.Id)).PinnedFile!.VersionId);
    }

    [Fact]
    public async Task Repin_moves_to_the_current_version()
    {
        var document = Platform.Document(Tenant);
        var content = await FileContentAsync(document);
        document.Upload();

        await SavedAsync(content.Id, b => b["repinFileVersion"] = true);

        Assert.Equal(document.Current.Id, (await StoredAsync(content.Id)).PinnedFile!.VersionId);
        Assert.Equal(document.Current.Checksum, await KnowledgeContentFileTests.HashAsync(await DownloadAsync(content.Id)));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("free text")]
    public async Task Leaving_the_document_clears_the_pin_without_a_platform_call(string? fileRef)
    {
        var content = await FileContentAsync(Platform.Document(Tenant));

        await SavedAsync(content.Id, b => b["fileRef"] = fileRef);

        Assert.Null((await StoredAsync(content.Id)).PinnedFile);
        Assert.Empty(Platform.Calls);
    }

    /// <summary>The known price of the fail-closed choice (F-8): an unpinned row asks the Platform on every save.</summary>
    [Theory]
    [InlineData("cannot-view", 400, "knowledge_file_document_not_found")]
    [InlineData("cannot-download", 400, "knowledge_file_download_not_permitted")]
    [InlineData("down", 503, "knowledge_file_dependency_unavailable")]
    public async Task Title_save_of_an_unpinned_row_is_refused_and_writes_nothing(string why, int status, string code)
    {
        var content = await ContentAsync(c => c.FileRef = Platform.Document(Tenant).Id.ToString("D"));
        Platform.Down = why == "down";
        if (why == "cannot-view")
        {
            Platform.CannotView.Add(Author);
        }
        else if (why == "cannot-download")
        {
            Platform.CannotDownload.Add(Author);
        }

        await RefusedAsync(await UpdateAsync(content.Id, b => b["contentTitle"] = "Changed"), status, code);

        var stored = await StoredAsync(content.Id);
        Assert.Equal(("Title", null, content.Version), (stored.ContentTitle, stored.PinnedFile, stored.Version));
    }

    // ---------- translations (K-FU06-23) ----------

    [Fact]
    public async Task Repin_opens_translation_assessment()
    {
        var document = Platform.Document(Tenant);
        var source = await FileContentAsync(document);
        var live = await TranslationAsync(source, "en");
        var archived = await TranslationAsync(source, "fr", c => c.ArchivedAt = Past);
        document.Upload();

        await SavedAsync(source.Id, b => b["repinFileVersion"] = true);

        Assert.Equal(ContentTranslationStatuses.NeedsAssessment, (await StoredAsync(live.Id)).TranslationStatus);
        Assert.Equal(ContentTranslationStatuses.Current, (await StoredAsync(archived.Id)).TranslationStatus);
    }

    [Fact]
    public async Task First_pin_does_not_open_translation_assessment()
    {
        var source = await ContentAsync(c => c.FileRef = Platform.Document(Tenant).Id.ToString("D"));
        var live = await TranslationAsync(source, "en");

        await SavedAsync(source.Id);

        Assert.NotNull((await StoredAsync(source.Id)).PinnedFile);
        Assert.Equal(ContentTranslationStatuses.Current, (await StoredAsync(live.Id)).TranslationStatus);
    }

    [Fact]
    public async Task Same_version_title_and_a_translations_own_repin_open_no_assessment()
    {
        var document = Platform.Document(Tenant);
        var source = await FileContentAsync(document);
        var own = Platform.Document(Tenant);
        var live = await TranslationAsync(source, "en", c =>
        {
            c.FileRef = own.Id.ToString("D");
            c.PinnedFile = Pin(own);
        });
        var other = await TranslationAsync(source, "fr");

        await SavedAsync(source.Id, b => b["repinFileVersion"] = true);
        await SavedAsync(source.Id, b => b["contentTitle"] = "Title only");
        own.Upload();
        await SavedAsync(live.Id, b => b["repinFileVersion"] = true);

        foreach (var id in new[] { source.Id, live.Id, other.Id })
        {
            Assert.Equal(ContentTranslationStatuses.Current, (await StoredAsync(id)).TranslationStatus);
        }
    }

    // ---------- change marks (K-FU06-22, K-FU06-24) ----------

    [Fact]
    public async Task Fileref_change_mark_is_written_and_never_cleared()
    {
        var first = Platform.Document(Tenant);
        var content = await ContentAsync(c => c.FileRef = first.Id.ToString("D"));

        await SavedAsync(content.Id);                                       // first pin
        await SavedAsync(content.Id, b => b["url"] = "https://a.example"); // another field
        await SavedAsync(content.Id, b => b["repinFileVersion"] = true);
        Assert.Null((await StoredAsync(content.Id)).FileRefChangedAt);

        await SavedAsync(content.Id, b => b["fileRef"] = Platform.Document(Tenant).Id.ToString("D"));
        var mark = (await StoredAsync(content.Id)).FileRefChangedAt;
        Assert.NotNull(mark);

        await SavedAsync(content.Id, b => b["contentTitle"] = "Title only");
        Assert.Equal(mark, (await StoredAsync(content.Id)).FileRefChangedAt);
        await SavedAsync(content.Id, b => b["repinFileVersion"] = true);
        Assert.Equal(mark, (await StoredAsync(content.Id)).FileRefChangedAt);
        await SavedAsync(content.Id, b => b["fileRef"] = null);
        Assert.True((await StoredAsync(content.Id)).FileRefChangedAt >= mark);
        await SavedAsync(content.Id, b => b["fileRef"] = first.Id.ToString("D"));
        Assert.True((await StoredAsync(content.Id)).FileRefChangedAt >= mark);
    }

    [Fact]
    public async Task Url_change_mark_is_written_and_never_cleared()
    {
        var content = await FileContentAsync(Platform.Document(Tenant), set: c => c.Url = "https://a.example");

        await SavedAsync(content.Id, b => b["contentTitle"] = "Title only");
        await SavedAsync(content.Id, b => b["fileRef"] = null);
        Assert.Null((await StoredAsync(content.Id)).UrlChangedAt);

        await SavedAsync(content.Id, b => b["url"] = "https://b.example");
        var mark = (await StoredAsync(content.Id)).UrlChangedAt;
        Assert.NotNull(mark);

        await SavedAsync(content.Id, b => b["contentTitle"] = "Title again");
        Assert.Equal(mark, (await StoredAsync(content.Id)).UrlChangedAt);
        await SavedAsync(content.Id, b => b["url"] = "https://a.example");
        Assert.True((await StoredAsync(content.Id)).UrlChangedAt >= mark);
        await SavedAsync(content.Id, b => b["url"] = null);
        Assert.True((await StoredAsync(content.Id)).UrlChangedAt >= mark);
    }

    // ---------- central audit (AC-20) ----------

    [Fact]
    public async Task Each_content_command_leaves_one_central_audit_record_and_a_refused_one_none()
    {
        var document = Platform.Document(Tenant);
        var id = await CreateAsync(document);
        AssertLast("CreateKnowledgeContentCommand", "Create", id, 1);

        await SavedAsync(id, b => b["contentTitle"] = "Changed");
        AssertLast("UpdateKnowledgeContentCommand", "Update", id, 2);

        var variant = await SendCommandAsync(Variant(id, document));
        Assert.Equal(201, variant.StatusCode);
        AssertLast("CreateContentVariantCommand", "Create", variant.Data, 3);

        Assert.True((await SendCommandAsync(new MarkTranslationAssessedCommand(variant.Data))).IsSuccessful);
        AssertLast("MarkTranslationAssessedCommand", "Update", variant.Data, 4);

        Assert.Equal(HttpStatusCode.OK, (await SendAsync(HttpMethod.Post, ContentUrl(id) + "/archive", Author)).StatusCode);
        AssertLast("ArchiveKnowledgeContentCommand", "LifecycleTransition", id, 5);

        Assert.Equal(HttpStatusCode.Conflict, (await UpdateAsync(id)).StatusCode); // archived: refused
        Assert.Equal(404, (await SendCommandAsync(new MarkTranslationAssessedCommand(Guid.NewGuid()))).StatusCode);
        Assert.Equal(5, Rows().Count);
    }

    private List<BuildingBlocks.CentralAudit.CentralAuditOutboxRecord> Rows()
        => Host.Audit.Rows.Where(r => r.TenantId == Tenant).ToList();

    private void AssertLast(string request, string operation, Guid entity, int count)
    {
        var rows = Rows();
        Assert.Equal(count, rows.Count);
        var row = rows[^1];
        Assert.Equal((request, operation, "KnowledgeContent", "Crm", "CRM", (Guid?)entity),
            (row.RequestType, row.Operation, row.EntityType, row.Category, row.SourceModule, row.EntityId));
    }

    // ---------- helpers ----------

    private async Task<Guid> CreateAsync(FakeDocument document)
    {
        var response = await SendAsync(HttpMethod.Post, "/api/crm/knowledge/contents", Author, await NewBodyAsync(document));
        Assert.True(response.StatusCode == HttpStatusCode.Created, await response.Content.ReadAsStringAsync());
        return (await JsonAsync(response)).GetProperty("data").GetGuid();
    }

    private async Task<Dictionary<string, object?>> NewBodyAsync(FakeDocument document) => new()
    {
        ["contentCode"] = "KC-" + Guid.NewGuid().ToString("N")[..10], ["contentTitle"] = "New", ["contentType"] = "presentation",
        ["contentStatus"] = "published", ["subjectId"] = await SubjectAsync(), ["languageCode"] = "tr",
        ["contentVersion"] = "1.0", ["effectiveFrom"] = Past, ["fileRef"] = document.Id.ToString("D")
    };

    private static CreateContentVariantCommand Variant(Guid source, FakeDocument document)
        => new(SourceContentId: source, ContentCode: "KC-" + Guid.NewGuid().ToString("N")[..10], ContentTitle: "Variant",
            LanguageCode: "en", ContentVersion: "1.0", EffectiveFrom: Past, FileRef: document.Id.ToString("D"));

    private Task<KnowledgeContent> TranslationAsync(
        KnowledgeContent source, string language, Action<KnowledgeContent>? set = null)
        => ContentAsync(c =>
        {
            c.ContentSetId = source.ContentSetId;
            c.IsSourceLanguage = false;
            c.LanguageCode = language;
            set?.Invoke(c);
        });

    /// <summary>Create, Update and CreateContentVariant are refused alike and leave the store as it was.</summary>
    private async Task<Guid> RefusedOnEveryWriteAsync(FakeDocument document, int status, string code)
    {
        var content = await ContentAsync();

        await RefusedAsync(
            await SendAsync(HttpMethod.Post, "/api/crm/knowledge/contents", Author, await NewBodyAsync(document)), status, code);
        await RefusedAsync(await UpdateAsync(content.Id, b =>
        {
            b["fileRef"] = document.Id.ToString("D");
            b["contentTitle"] = "Changed";
        }), status, code);
        Response<Guid> variant = await SendCommandAsync(Variant(content.Id, document));
        Assert.Equal((status, code), (variant.StatusCode, variant.Errors![0]));

        var only = Assert.Single(await Contents.ListAsync(Tenant, default));
        Assert.Equal((content.Id, "Title", null, null, content.Version),
            (only.Id, only.ContentTitle, only.FileRef, only.PinnedFile, only.Version));
        Assert.Empty(Rows());
        return content.Id;
    }
}
