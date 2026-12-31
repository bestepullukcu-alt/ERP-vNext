using System.Net;
using System.Text.Json;
using Diten.CrmService.Domain.Entities;
using Xunit;

namespace Diten.CrmService.Application.Tests.KnowledgeFiles;

[Collection(KnowledgeFileApiCollection.Name)]
public sealed class KnowledgeCatalogRepTests(KnowledgeFileApiFactory host) : KnowledgeFileApiTest(host)
{
    [Fact]
    public async Task Rep_token_lists_200()
    {
        var content = await ContentAsync();

        Assert.Equal([content.Id], (await ListAsync(Rep)).Ids);

        var without = await GetAsync("/api/crm/knowledge/contents", Host.Token(Tenant, "crm.account.read"));
        Assert.Equal(HttpStatusCode.Forbidden, without.StatusCode);
    }
}

[Collection(KnowledgeFileApiCollection.Name)]
public sealed class KnowledgeCatalogFileTests(KnowledgeFileApiFactory host) : KnowledgeFileApiTest(host)
{
    [Fact]
    public async Task List_makes_zero_platform_calls()
    {
        for (var i = 0; i < 3; i++)
        {
            await FileContentAsync(Platform.Document(Tenant));
        }

        var (ids, _, data) = await ListAsync(Rep);

        Assert.Equal(3, ids.Count);
        Assert.All(data.GetProperty("items").EnumerateArray(),
            i => Assert.Equal(JsonValueKind.Object, i.GetProperty("file").ValueKind));
        Assert.Empty(Platform.Calls);
    }

    [Fact]
    public async Task File_comes_from_the_pin_and_is_null_without_one()
    {
        var document = Platform.Document(Tenant);
        var pinned = await FileContentAsync(document);
        var none = await ContentAsync();
        var text = await ContentAsync(c => c.FileRef = "free text");
        var legacy = await ContentAsync(c => c.FileRef = document.Id.ToString("D"));

        var file = (await ReadAsync(pinned.Id, Rep)).GetProperty("file");

        Assert.Equal(
            ["byteSize", "checksum", "checksumAlgorithm", "documentId", "fileName", "mediaType", "uploadedAt", "versionId",
                "versionNumber"],
            file.EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal));
        Assert.Equal(document.Id, file.GetProperty("documentId").GetGuid());
        Assert.Equal(document.Current.Id, file.GetProperty("versionId").GetGuid());
        Assert.Equal(1, file.GetProperty("versionNumber").GetInt32());
        Assert.Equal(document.Current.FileName, file.GetProperty("fileName").GetString());
        Assert.Equal(document.Current.MediaType, file.GetProperty("mediaType").GetString());
        Assert.Equal(5000, file.GetProperty("byteSize").GetInt64());
        Assert.Equal(document.Current.Checksum, file.GetProperty("checksum").GetString());
        Assert.Equal(document.Current.UploadedAt, file.GetProperty("uploadedAt").GetDateTimeOffset());
        foreach (var id in new[] { none.Id, text.Id, legacy.Id })
        {
            Assert.Equal(JsonValueKind.Null, (await ReadAsync(id, Rep)).GetProperty("file").ValueKind);
        }

        Assert.Empty(Platform.Calls);
    }
}

[Collection(KnowledgeFileApiCollection.Name)]
public sealed class KnowledgeCatalogFilterTests(KnowledgeFileApiFactory host) : KnowledgeFileApiTest(host)
{
    private static readonly DateTimeOffset Since = DateTimeOffset.UtcNow.AddDays(-1);

    [Fact]
    public async Task Legacy_query_is_unchanged_for_manage_holder()
    {
        // Newest first and every state, as the list answered before FU06.
        var expected = new List<Guid>();
        var day = 1;
        foreach (var state in NonConsumable.Values.Append(_ => { }))
        {
            var row = await ContentAsync(c =>
            {
                state(c);
                c.CreatedAt = Past.AddDays(day);
            });
            day++;
            expected.Insert(0, row.Id);
        }

        var (ids, total, data) = await ListAsync(Author);

        Assert.Equal(expected, ids);
        Assert.Equal(expected.Count, total);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("page").ValueKind);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("pageSize").ValueKind);
    }

    [Fact]
    public async Task Product_ids_join_the_single_product_id()
    {
        var (a, b, c) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var rowA = await ContentAsync(x => x.ProductId = a);
        var rowB = await ContentAsync(x => x.ProductId = b);
        var rowC = await ContentAsync(x => x.ProductId = c);
        await ContentAsync();

        Assert.Equal([rowA.Id], (await ListAsync(Rep, $"?productId={a}")).Ids);
        Assert.Equal(new[] { rowA.Id, rowB.Id }.Order(), (await ListAsync(Rep, $"?productIds={a},{b}")).Ids.Order());
        Assert.Equal(new[] { rowB.Id, rowC.Id }.Order(), (await ListAsync(Rep, $"?productIds={b}&productId={c}")).Ids.Order());
        Assert.Equal(1, (await ListAsync(Rep, $"?productIds={b}")).Total);
    }

    [Theory]
    [InlineData("productIds=not-a-guid")]
    [InlineData("productIds=00000000-0000-0000-0000-000000000000")]
    [InlineData("page=1")]
    [InlineData("pageSize=10")]
    [InlineData("page=0&pageSize=10")]
    [InlineData("page=1&pageSize=0")]
    [InlineData("page=1&pageSize=201")]
    [InlineData("updatedSince=yesterday")]
    [InlineData("filePinned=maybe")]
    public async Task Invalid_value_is_400(string query)
        => Assert.Equal(HttpStatusCode.BadRequest, (await GetAsync("/api/crm/knowledge/contents?" + query, Author)).StatusCode);

    [Fact]
    public async Task More_than_50_product_ids_is_400()
    {
        var ids = Enumerable.Range(0, 51).Select(_ => Guid.NewGuid()).ToList();
        Assert.Equal(HttpStatusCode.BadRequest,
            (await GetAsync("/api/crm/knowledge/contents?productIds=" + string.Join(',', ids), Author)).StatusCode);
        Assert.Empty((await ListAsync(Author, "?productIds=" + string.Join(',', ids.Take(50)))).Ids);
    }

    [Fact]
    public async Task File_pinned_filter_each_value()
    {
        var document = Platform.Document(Tenant);
        var pinned = await FileContentAsync(document);
        var unpinned = await ContentAsync(c => c.FileRef = document.Id.ToString("D"));
        var unpinnedDraft = await ContentAsync(c =>
        {
            c.FileRef = document.Id.ToString("D");
            c.ContentStatus = KnowledgeContentStatuses.Draft;
        });
        var unpinnedArchived = await ContentAsync(c =>
        {
            c.FileRef = document.Id.ToString("D");
            c.ArchivedAt = Past;
        });
        await ContentAsync(c => c.FileRef = "free text");
        await ContentAsync();

        Assert.Equal([pinned.Id], (await ListAsync(Author, "?filePinned=true")).Ids);
        Assert.Equal(new[] { unpinned.Id, unpinnedDraft.Id, unpinnedArchived.Id }.Order(),
            (await ListAsync(Author, "?filePinned=false")).Ids.Order());
        Assert.Equal([unpinned.Id],
            (await ListAsync(Author, "?contentStatus=published&includeArchived=false&filePinned=false")).Ids);
        Assert.Equal([unpinned.Id], (await ListAsync(Rep, "?filePinned=false")).Ids);
    }

    [Fact]
    public async Task Paging_order_is_stable_under_update()
    {
        var rows = new List<KnowledgeContent>();
        for (var i = 0; i < 6; i++)
        {
            // Two rows share a moment: Id decides between them.
            rows.Add(await ContentAsync(c => c.CreatedAt = Past.AddDays(i / 2)));
        }

        // Id as the Guid compares, the way the server sorts in memory.
        var expected = rows.OrderBy(r => r.CreatedAt).ThenBy(r => r.Id).Select(r => r.Id).ToList();

        var first = await ListAsync(Rep, "?page=1&pageSize=2");
        var second = await ListAsync(Rep, "?page=2&pageSize=2");
        await SavedAsync(first.Ids[0], b => b["contentTitle"] = "Changed between two pages");
        var secondAgain = await ListAsync(Rep, "?page=2&pageSize=2");
        var third = await ListAsync(Rep, "?page=3&pageSize=2");

        Assert.Equal(second.Ids, secondAgain.Ids);
        Assert.Equal(expected, first.Ids.Concat(secondAgain.Ids).Concat(third.Ids));
        Assert.All(new[] { first, second, third }, p => Assert.Equal(6, p.Total));
        Assert.Equal(1, first.Data.GetProperty("page").GetInt32());
        Assert.Equal(2, first.Data.GetProperty("pageSize").GetInt32());
        Assert.Empty((await ListAsync(Rep, "?page=2147483647&pageSize=200")).Ids);
    }

    /// <summary>Documented server behaviour, not a defect (K-FU06-17, K-FU06-20): one row leaves page 1 and an older one
    /// appears behind the boundary; the total does not change and the boundary row is on neither page. The client confirms
    /// every deletion candidate with the single read.</summary>
    [Fact]
    public async Task Balanced_change_can_skip_the_boundary_row()
    {
        var a = await ContentAsync(c => c.CreatedAt = Past.AddDays(1));
        var b = await ContentAsync(c => c.CreatedAt = Past.AddDays(2));
        var boundary = await ContentAsync(c => c.CreatedAt = Past.AddDays(3));
        var draft = await ContentAsync(c =>
        {
            c.CreatedAt = Past.AddDays(4);
            c.ContentStatus = KnowledgeContentStatuses.Draft;
        });
        var last = await ContentAsync(c => c.CreatedAt = Past.AddDays(5));

        var first = await ListAsync(Rep, "?page=1&pageSize=2");
        await SavedAsync(a.Id, x => x["contentStatus"] = KnowledgeContentStatuses.Inactive);
        await SavedAsync(draft.Id, x => x["contentStatus"] = KnowledgeContentStatuses.Published);
        var second = await ListAsync(Rep, "?page=2&pageSize=2");

        Assert.Equal([a.Id, b.Id], first.Ids);
        Assert.Equal([draft.Id, last.Id], second.Ids);
        Assert.Equal(first.Total, second.Total);
        Assert.Equal(HttpStatusCode.OK, (await GetAsync(ContentUrl(boundary.Id), Rep)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await GetAsync(ContentUrl(a.Id), Rep)).StatusCode);
    }

    [Fact]
    public async Task Delta_includes_created_updated_and_archived_rows_only()
    {
        await ContentAsync();
        var created = await ContentAsync(c => c.CreatedAt = Since);
        var updated = await ContentAsync(c => c.UpdatedAt = Since.AddHours(1));
        var archived = await ContentAsync(c => c.ArchivedAt = Since.AddHours(1));

        Assert.Equal(new[] { created.Id, updated.Id, archived.Id }.Order(), (await DeltaAsync(Author)).Ids.Order());
    }

    /// <summary>The content itself does not change; its MLR state does.</summary>
    [Theory]
    [InlineData("release", true, "mlr")]
    [InlineData("withdrawal", false, "none")]
    [InlineData("path-inactive", false, "none")]
    [InlineData("path-archived", false, "none")]
    public async Task Delta_includes_each_mlr_event(string change, bool facing, string source)
    {
        var content = await ContentAsync();
        var untouched = await ContentAsync();
        await ApprovedAsync(untouched);
        var moment = Since.AddHours(1);
        switch (change)
        {
            case "release":
                await ApprovedAsync(content, stateAt: moment);
                break;
            case "withdrawal":
                await ApprovedAsync(content, state: KnowledgePathReleaseStates.Withdrawn, stateAt: moment);
                break;
            case "path-inactive":
                await ApprovedAsync(content, path: p =>
                {
                    p.PathStatus = KnowledgePathStatuses.Inactive;
                    p.UpdatedAt = moment;
                });
                break;
            default:
                await ApprovedAsync(content, path: p => p.ArchivedAt = moment);
                break;
        }

        var (ids, _, data) = await DeltaAsync(Rep);

        Assert.Equal([content.Id], ids);
        var row = data.GetProperty("items")[0];
        Assert.Equal((facing, source), (row.GetProperty("hcpFacing").GetBoolean(), row.GetProperty("hcpFacingSource").GetString()));
    }

    [Fact]
    public async Task Delta_includes_in_session_withdrawal()
    {
        var content = await ContentAsync();
        var (_, revision) = await ApprovedAsync(content);
        Assert.Equal((true, "mlr"), await HcpAsync(content.Id));
        Assert.Empty((await DeltaAsync(Rep)).Ids);

        revision.ReleaseState = new KnowledgePathReleaseState
        {
            State = KnowledgePathReleaseStates.Withdrawn, At = DateTimeOffset.UtcNow
        };
        Assert.True(await Revisions.ReplaceAsync(revision, revision.Version, default));

        var (ids, _, data) = await DeltaAsync(Rep);
        Assert.Equal([content.Id], ids);
        Assert.False(data.GetProperty("items")[0].GetProperty("hcpFacing").GetBoolean());
        Assert.Equal("none", data.GetProperty("items")[0].GetProperty("hcpFacingSource").GetString());
    }

    private Task<(List<Guid> Ids, int Total, JsonElement Data)> DeltaAsync(string token)
        => ListAsync(token, "?updatedSince=" + Uri.EscapeDataString(Since.ToString("O")));
}
