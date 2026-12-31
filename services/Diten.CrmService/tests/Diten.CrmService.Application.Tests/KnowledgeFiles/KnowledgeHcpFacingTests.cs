using System.Net;
using Diten.CrmService.Domain.Entities;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.CrmService.Application.Tests.KnowledgeFiles;

/// <summary>
/// MOD-0162-FU06 §4.3 — may the content be shown to a doctor. Read through the API: the stored setting, the MLR approval
/// of the material the content carries NOW, and what a save does to a stored "yes".
/// </summary>
[Collection(KnowledgeFileApiCollection.Name)]
public sealed class KnowledgeHcpFacingTests(KnowledgeFileApiFactory host) : KnowledgeFileApiTest(host)
{
    private static readonly (bool, string?) Mlr = (true, "mlr");
    private static readonly (bool, string?) None = (false, "none");
    private static readonly (bool, string?) ManualYes = (true, "manual");
    private static readonly (bool, string?) ManualNo = (false, "manual");

    /// <summary>The moment the revision was sent; the fake's first version is older than it.</summary>
    private static readonly DateTimeOffset Submitted = new(2026, 3, 1, 0, 0, 0, TimeSpan.Zero);

    // ---------- the rule ----------

    [Theory]
    [InlineData("yes", true, "manual")]
    [InlineData("no", false, "manual")]
    [InlineData("auto", false, "none")]
    public async Task Setting_without_an_approval(string setting, bool facing, string source)
    {
        var content = await ContentAsync(c => c.HcpFacingSetting = setting);

        Assert.Equal((facing, source), await HcpAsync(content.Id));
        Assert.Equal(setting, (await ReadAsync(content.Id)).GetProperty("hcpFacingSetting").GetString());
    }

    [Fact]
    public async Task Manual_no_wins_over_mlr()
    {
        var content = await ContentAsync(c => c.HcpFacingSetting = "no");
        await ApprovedAsync(content);

        Assert.Equal(ManualNo, await HcpAsync(content.Id));
    }

    [Fact]
    public async Task A_row_written_before_the_field_existed_reads_auto()
    {
        var content = await ContentAsync();
        await UnsetAsync(content.Id, "HcpFacingSetting", "PinnedFile", "FileRefChangedAt", "UrlChangedAt");

        Assert.Equal("auto", (await ReadAsync(content.Id)).GetProperty("hcpFacingSetting").GetString());
        Assert.Equal(None, await HcpAsync(content.Id));

        await ApprovedAsync(content, recorded: false);
        Assert.Equal(Mlr, await HcpAsync(content.Id));
    }

    [Theory]
    [InlineData(KnowledgePathRevisionStatuses.Approved, KnowledgePathReleaseStates.Released, true)]
    [InlineData(KnowledgePathRevisionStatuses.Approved, KnowledgePathReleaseStates.Withdrawn, false)]
    [InlineData(KnowledgePathRevisionStatuses.Approved, null, false)]
    [InlineData(KnowledgePathRevisionStatuses.InReview, null, false)]
    [InlineData(KnowledgePathRevisionStatuses.Rejected, null, false)]
    public async Task Only_a_released_approval_is_mlr(string status, string? state, bool match)
    {
        var content = await ContentAsync();
        await ApprovedAsync(content, status: status, state: state);

        Assert.Equal(match ? Mlr : None, await HcpAsync(content.Id));
        // The list says the same as the single read.
        var row = Assert.Single((await ListAsync(Author)).Data.GetProperty("items").EnumerateArray());
        Assert.Equal(match, row.GetProperty("hcpFacing").GetBoolean());
    }

    [Theory]
    [InlineData("inactive")]
    [InlineData("archived")]
    public async Task Inactive_or_archived_path_is_not_mlr(string change)
    {
        var content = await ContentAsync();
        await ApprovedAsync(content, path: p =>
        {
            if (change == "inactive")
            {
                p.PathStatus = KnowledgePathStatuses.Inactive;
            }
            else
            {
                p.ArchivedAt = Past;
            }
        });

        Assert.Equal(None, await HcpAsync(content.Id));
    }

    [Fact]
    public async Task Approval_of_another_tenant_is_not_read()
    {
        var content = await ContentAsync();
        var (path, revision) = await ApprovedAsync(content);
        var other = Guid.NewGuid();
        await Host.Database.GetCollection<BsonDocument>("knowledge_path_revisions").UpdateOneAsync(
            Builders<BsonDocument>.Filter.Eq("_id", revision.Id.ToString()),
            Builders<BsonDocument>.Update.Set("TenantId", other.ToString()));

        Assert.Equal(path.TenantId, content.TenantId);
        Assert.Equal(None, await HcpAsync(content.Id));
    }

    // ---------- the material under the approval: revisions sent since FU06 ----------

    [Fact]
    public async Task Repin_after_mlr_drops_mlr_match()
    {
        var document = Platform.Document(Tenant);
        var content = await FileContentAsync(document);
        await ApprovedAsync(content);
        Assert.Equal(Mlr, await HcpAsync(content.Id));

        document.Upload();
        await SavedAsync(content.Id, b => b["contentTitle"] = "Title only");
        Assert.Equal(Mlr, await HcpAsync(content.Id));

        await SavedAsync(content.Id, b => b["repinFileVersion"] = true);
        Assert.Equal(None, await HcpAsync(content.Id));

        // A revision sent for the new version covers it.
        await ApprovedAsync(await StoredAsync(content.Id));
        Assert.Equal(Mlr, await HcpAsync(content.Id));
    }

    [Fact]
    public async Task Fileref_change_after_mlr_drops_match()
    {
        var content = await FileContentAsync(Platform.Document(Tenant));
        await ApprovedAsync(content);

        await SavedAsync(content.Id, b => b["fileRef"] = Platform.Document(Tenant).Id.ToString("D"));

        Assert.Equal(None, await HcpAsync(content.Id));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("free text")]
    public async Task Without_a_document_the_new_revision_matches(string? fileRef)
    {
        var content = await ContentAsync(c => c.FileRef = fileRef);
        await ApprovedAsync(content);

        Assert.Equal(Mlr, await HcpAsync(content.Id));
    }

    [Fact]
    public async Task Unpinned_document_does_not_match_new_revision()
    {
        var content = await ContentAsync(c => c.FileRef = Platform.Document(Tenant).Id.ToString("D"));
        await ApprovedAsync(content);

        Assert.Equal(None, await HcpAsync(content.Id));
    }

    [Theory]
    [InlineData("text", "other text")]
    [InlineData("text", null)]
    [InlineData("document", null)]
    [InlineData("document", "free text")]
    public async Task Free_text_fileref_change_after_mlr_drops_match(string from, string? to)
    {
        var content = await ContentAsync(c =>
            c.FileRef = from == "text" ? "free text" : Platform.Document(Tenant).Id.ToString("D"));
        await ApprovedAsync(content);

        await SavedAsync(content.Id, b => b["fileRef"] = to);
        Assert.Equal(None, await HcpAsync(content.Id));

        if (from == "text")
        {
            await SavedAsync(content.Id, b => b["fileRef"] = "free text");
            Assert.Equal(Mlr, await HcpAsync(content.Id));
        }
    }

    [Fact]
    public async Task Url_change_after_mlr_drops_match()
    {
        var content = await ContentAsync(c => c.Url = "https://video.example/1");
        await ApprovedAsync(content);
        Assert.Equal(Mlr, await HcpAsync(content.Id));

        await SavedAsync(content.Id, b => b["url"] = "https://video.example/2");
        Assert.Equal(None, await HcpAsync(content.Id));

        // The new revision knows the address itself: the old one back is the approved one again.
        await SavedAsync(content.Id, b => b["url"] = "https://video.example/1");
        Assert.Equal(Mlr, await HcpAsync(content.Id));
    }

    [Fact]
    public async Task Url_change_on_a_content_with_a_file_drops_match()
    {
        var content = await FileContentAsync(Platform.Document(Tenant), set: c => c.Url = "https://video.example/1");
        await ApprovedAsync(content);

        await SavedAsync(content.Id, b => b["url"] = "https://video.example/2");

        Assert.Equal(None, await HcpAsync(content.Id));
    }

    [Fact]
    public async Task A_revision_sent_after_the_url_change_matches()
    {
        var content = await ContentAsync(c => c.Url = "https://video.example/1");
        await SavedAsync(content.Id, b => b["url"] = "https://video.example/2");
        await ApprovedAsync(await StoredAsync(content.Id));

        Assert.Equal(Mlr, await HcpAsync(content.Id));
    }

    // ---------- revisions sent before FU06 ----------

    [Theory]
    [InlineData("uploaded-before", true)]
    [InlineData("uploaded-at-submission", true)]
    [InlineData("uploaded-between-submission-and-release", false)]
    [InlineData("uploaded-after-release", false)]
    [InlineData("unpinned-document", false)]
    [InlineData("free-text", true)]
    [InlineData("no-file", true)]
    public async Task Legacy_revision_matches_only_file_uploaded_by_submission(string file, bool match)
    {
        var released = Submitted.AddDays(10);
        var document = Platform.Document(Tenant);
        document.Current.UploadedAt = file switch
        {
            "uploaded-at-submission" => Submitted,
            "uploaded-between-submission-and-release" => Submitted.AddDays(5),
            "uploaded-after-release" => released.AddDays(1),
            _ => Submitted.AddDays(-1)
        };
        var content = file switch
        {
            "unpinned-document" => await ContentAsync(c => c.FileRef = document.Id.ToString("D")),
            "free-text" => await ContentAsync(c => c.FileRef = "free text"),
            "no-file" => await ContentAsync(),
            _ => await FileContentAsync(document)
        };
        await ApprovedAsync(content, recorded: false, submittedAt: Submitted, stateAt: released);

        Assert.Equal(match ? Mlr : None, await HcpAsync(content.Id));

        if (file == "unpinned-document")
        {
            // The first save pins it: from then on the upload moment decides.
            await SavedAsync(content.Id);
            Assert.Equal(Mlr, await HcpAsync(content.Id));
        }
    }

    [Fact]
    public async Task Legacy_revision_drops_after_fileref_change_to_older_document()
    {
        var first = Platform.Document(Tenant);
        var older = Platform.Document(Tenant); // uploaded before the submission as well
        var content = await FileContentAsync(first);
        await ApprovedAsync(content, recorded: false, submittedAt: Submitted);
        Assert.Equal(Mlr, await HcpAsync(content.Id));

        await SavedAsync(content.Id, b => b["fileRef"] = older.Id.ToString("D"));
        Assert.Equal(None, await HcpAsync(content.Id));

        await SavedAsync(content.Id, b => b["repinFileVersion"] = true);
        Assert.Equal(None, await HcpAsync(content.Id));
        await SavedAsync(content.Id, b => b["contentTitle"] = "Title only");
        Assert.Equal(None, await HcpAsync(content.Id));
        await SavedAsync(content.Id, b => b["fileRef"] = first.Id.ToString("D"));
        Assert.Equal(None, await HcpAsync(content.Id));

        await ApprovedAsync(await StoredAsync(content.Id));
        Assert.Equal(Mlr, await HcpAsync(content.Id));
    }

    [Theory]
    [InlineData("emptied-then-another-document")]
    [InlineData("document-added")]
    [InlineData("free-text-changed")]
    public async Task Legacy_revision_drops_after_other_fileref_changes(string change)
    {
        var document = Platform.Document(Tenant);
        var content = change switch
        {
            "emptied-then-another-document" => await FileContentAsync(Platform.Document(Tenant)),
            "document-added" => await ContentAsync(),
            _ => await ContentAsync(c => c.FileRef = "free text")
        };
        await ApprovedAsync(content, recorded: false, submittedAt: Submitted);
        Assert.Equal(Mlr, await HcpAsync(content.Id));

        if (change == "emptied-then-another-document")
        {
            await SavedAsync(content.Id, b => b["fileRef"] = null);
        }

        await SavedAsync(content.Id,
            b => b["fileRef"] = change == "free-text-changed" ? "other text" : document.Id.ToString("D"));

        Assert.Equal(None, await HcpAsync(content.Id));
    }

    [Fact]
    public async Task Legacy_revision_drops_after_url_change()
    {
        var content = await ContentAsync(c => c.Url = "https://video.example/1");
        await ApprovedAsync(content, recorded: false, submittedAt: Submitted);
        await SavedAsync(content.Id, b => b["contentTitle"] = "Title only");
        Assert.Equal(Mlr, await HcpAsync(content.Id));

        await SavedAsync(content.Id, b => b["url"] = "https://video.example/2");
        Assert.Equal(None, await HcpAsync(content.Id));

        // The old revision kept no address: going back cannot be told from another change.
        await SavedAsync(content.Id, b => b["url"] = "https://video.example/1");
        Assert.Equal(None, await HcpAsync(content.Id));
    }

    // ---------- what a save does to the stored setting ----------

    [Theory]
    [InlineData("yes", null)]
    [InlineData("yes", "")]
    [InlineData("no", null)]
    [InlineData("no", "")]
    public async Task Update_without_setting_keeps_stored_value(string stored, string? sent)
    {
        var content = await ContentAsync(c => c.HcpFacingSetting = stored);

        await SavedAsync(content.Id, b =>
        {
            b["contentTitle"] = "Title only";
            b["contentBodyRef"] = "body-2";
            b["contentAssetRef"] = "asset-2";
            if (sent is not null)
            {
                b["hcpFacingSetting"] = sent;
            }
        });

        Assert.Equal(stored, (await StoredAsync(content.Id)).HcpFacingSetting);
    }

    [Theory]
    [InlineData("yes")]
    [InlineData("no")]
    public async Task Explicit_auto_replaces_the_stored_value(string stored)
    {
        var content = await ContentAsync(c => c.HcpFacingSetting = stored);
        await SavedAsync(content.Id, b => b["hcpFacingSetting"] = "auto");
        Assert.Equal("auto", (await StoredAsync(content.Id)).HcpFacingSetting);
    }

    public static TheoryData<string> MaterialChanges() => new() { "file-ref", "file-ref-emptied", "url", "version" };

    [Theory]
    [MemberData(nameof(MaterialChanges))]
    public async Task Stored_yes_drops_when_material_changes(string change)
    {
        var content = await WithMaterialAsync("yes");
        var before = await StoredAsync(content.Id);

        await ChangeMaterialAsync(content.Id, change);

        Assert.Equal("auto", (await StoredAsync(content.Id)).HcpFacingSetting);
        Assert.Equal(None, await HcpAsync(content.Id));

        // Going back does not bring the confirmation back.
        await SavedAsync(content.Id, b =>
        {
            b["fileRef"] = before.FileRef;
            b["url"] = before.Url;
        });
        Assert.Equal(None, await HcpAsync(content.Id));
    }

    [Theory]
    [MemberData(nameof(MaterialChanges))]
    public async Task Explicit_yes_survives_material_change(string change)
    {
        var content = await WithMaterialAsync("yes");
        await ChangeMaterialAsync(content.Id, change, "yes");
        Assert.Equal(ManualYes, await HcpAsync(content.Id));
    }

    [Theory]
    [MemberData(nameof(MaterialChanges))]
    public async Task Explicit_no_is_written_when_material_changes(string change)
    {
        var content = await WithMaterialAsync("yes");
        await ChangeMaterialAsync(content.Id, change, "no");
        Assert.Equal("no", (await StoredAsync(content.Id)).HcpFacingSetting);

        await ApprovedAsync(await StoredAsync(content.Id));
        Assert.Equal(ManualNo, await HcpAsync(content.Id));
    }

    [Theory]
    [MemberData(nameof(MaterialChanges))]
    public async Task Stored_no_survives_material_change(string change)
    {
        var content = await WithMaterialAsync("no");
        await ChangeMaterialAsync(content.Id, change);
        Assert.Equal(ManualNo, await HcpAsync(content.Id));

        await ChangeMaterialAsync(content.Id, "url", "auto");
        Assert.Equal(None, await HcpAsync(content.Id));
    }

    [Fact]
    public async Task First_pin_keeps_stored_yes()
    {
        var content = await ContentAsync(c =>
        {
            c.FileRef = Platform.Document(Tenant).Id.ToString("D");
            c.HcpFacingSetting = "yes";
        });

        await SavedAsync(content.Id);

        var stored = await StoredAsync(content.Id);
        Assert.NotNull(stored.PinnedFile);
        Assert.Equal("yes", stored.HcpFacingSetting);
    }

    [Fact]
    public async Task Same_version_repin_keeps_stored_yes()
    {
        var content = await WithMaterialAsync("yes");

        await SavedAsync(content.Id, b => b["repinFileVersion"] = true);

        Assert.Equal("yes", (await StoredAsync(content.Id)).HcpFacingSetting);
    }

    [Fact]
    public async Task A_value_outside_the_set_is_400_on_create_and_update()
    {
        var content = await ContentAsync();
        await RefusedAsync(await UpdateAsync(content.Id, b => b["hcpFacingSetting"] = "maybe"), 400, "knowledge_hcp_facing_invalid");

        var body = Body(content);
        body["contentCode"] = "KC-NEW";
        body["hcpFacingSetting"] = "maybe";
        await RefusedAsync(await SendAsync(HttpMethod.Post, "/api/crm/knowledge/contents", Author, body), 400, "knowledge_hcp_facing_invalid");

        body["hcpFacingSetting"] = "yes";
        var created = await SendAsync(HttpMethod.Post, "/api/crm/knowledge/contents", Author, body);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(ManualYes, await HcpAsync((await JsonAsync(created)).GetProperty("data").GetGuid()));
    }

    // ---------- helpers ----------

    private FakeDocument? _document;

    private Task<KnowledgeContent> WithMaterialAsync(string setting)
        => FileContentAsync(_document = Platform.Document(Tenant), set: c =>
        {
            c.Url = "https://video.example/1";
            c.HcpFacingSetting = setting;
        });

    private async Task ChangeMaterialAsync(Guid id, string change, string? setting = null)
    {
        if (change == "version")
        {
            _document!.Upload();
        }

        var other = Platform.Document(Tenant).Id.ToString("D");
        await SavedAsync(id, b =>
        {
            switch (change)
            {
                case "file-ref":
                    b["fileRef"] = other;
                    break;
                case "file-ref-emptied":
                    b["fileRef"] = null;
                    break;
                case "url":
                    b["url"] = "https://video.example/" + Guid.NewGuid().ToString("N");
                    break;
                default:
                    b["repinFileVersion"] = true;
                    break;
            }

            if (setting is not null)
            {
                b["hcpFacingSetting"] = setting;
            }
        });
    }

    private async Task UnsetAsync(Guid id, params string[] fields)
    {
        var result = await Host.Database.GetCollection<BsonDocument>("knowledge_contents").UpdateOneAsync(
            Builders<BsonDocument>.Filter.Eq("_id", id.ToString()),
            Builders<BsonDocument>.Update.Combine(fields.Select(f => Builders<BsonDocument>.Update.Unset(f))));
        Assert.Equal(1, result.ModifiedCount);
    }
}
