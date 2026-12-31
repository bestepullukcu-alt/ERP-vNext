using System.Net;
using Diten.CrmService.Domain.Entities;
using Xunit;

namespace Diten.CrmService.Application.Tests.KnowledgeFiles;

/// <summary>MOD-0162-FU06 (FU06-K7, K-FU06-9 / 18 / 19) — who reads which content in the list and the single read.</summary>
[Collection(KnowledgeFileApiCollection.Name)]
public sealed class KnowledgeContentVisibilityTests(KnowledgeFileApiFactory host) : KnowledgeFileApiTest(host)
{
    [Fact]
    public async Task Reader_never_sees_draft()
    {
        var published = await ContentAsync();
        await ContentAsync(NonConsumable["draft"]);

        var (ids, total, _) = await ListAsync(Rep);

        Assert.Equal([published.Id], ids);
        Assert.Equal(1, total);
    }

    [Theory]
    [MemberData(nameof(NonConsumableStates))]
    public async Task Reader_list_excludes_each_non_consumable_state(string state)
    {
        var published = await ContentAsync();
        await ContentAsync(NonConsumable[state]);

        var (ids, total, _) = await ListAsync(Rep);

        Assert.Equal([published.Id], ids);
        Assert.Equal(1, total);
    }

    [Fact]
    public Task Reader_detail_of_draft_is_404_manage_is_200() => DetailAsync("draft");

    [Theory]
    [MemberData(nameof(NonConsumableStates))]
    public Task Reader_detail_of_each_non_consumable_state_is_404_manage_is_200(string state) => DetailAsync(state);

    private async Task DetailAsync(string state)
    {
        var hidden = await ContentAsync(NonConsumable[state]);
        var shown = await ContentAsync();

        var refused = await GetAsync(ContentUrl(hidden.Id), Rep);
        var missing = await GetAsync(ContentUrl(Guid.NewGuid()), Rep);

        Assert.Equal(HttpStatusCode.NotFound, refused.StatusCode);
        Assert.Equal(await missing.Content.ReadAsStringAsync(), await refused.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.OK, (await GetAsync(ContentUrl(hidden.Id), Author)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await GetAsync(ContentUrl(shown.Id), Rep)).StatusCode);
    }

    [Fact]
    public async Task Reader_filters_cannot_widen()
    {
        var published = await ContentAsync();
        foreach (var state in NonConsumable.Values)
        {
            await ContentAsync(state);
        }

        foreach (var status in new[] { "draft", "review", "approved", "inactive", "archived" })
        {
            var narrowed = await ListAsync(Rep, "?contentStatus=" + status);
            Assert.Empty(narrowed.Ids);
            Assert.Equal(0, narrowed.Total);
        }

        Assert.Equal([published.Id], (await ListAsync(Rep, "?includeArchived=true")).Ids);
        // The rule applies with now, then the filter: an expired row does not come back by asking for its own time.
        Assert.Equal([published.Id], (await ListAsync(Rep, "?effectiveAt=2026-02-01T00:00:00Z")).Ids);
        Assert.Equal([published.Id], (await ListAsync(Rep,
            "?effectiveAt=" + Uri.EscapeDataString(Later.AddDays(1).ToString("O")))).Ids);
    }

    [Fact]
    public async Task Manage_holder_sees_all_states()
    {
        var expected = new List<Guid> { (await ContentAsync()).Id };
        foreach (var state in NonConsumable.Values)
        {
            expected.Add((await ContentAsync(state)).Id);
        }

        var (ids, total, _) = await ListAsync(Author);

        Assert.Equal(expected.Order(), ids.Order());
        Assert.Equal(expected.Count, total);

        // An author opens and saves a draft as before.
        var draft = await ContentAsync(NonConsumable["draft"]);
        await SavedAsync(draft.Id, b => b["contentTitle"] = "Edited draft");
        Assert.Equal("Edited draft", (await ReadAsync(draft.Id)).GetProperty("contentTitle").GetString());
    }

    [Theory]
    [InlineData(PathManage, true)]
    [InlineData(PathPublish, true)]
    [InlineData("crm.claim.manage", false)]
    [InlineData("crm.knowledge.concept.manage", false)]
    public async Task Only_manage_key_is_exempt(string key, bool seesFuture)
    {
        var token = Host.Token(Tenant, Read, key);
        var published = await ContentAsync();
        var future = await ContentAsync(NonConsumable["not-yet-effective"]);
        var draft = await ContentAsync(NonConsumable["draft"]);

        var expected = seesFuture ? new[] { published.Id, future.Id } : [published.Id];
        Assert.Equal(expected.Order(), (await ListAsync(token)).Ids.Order());
        Assert.Equal(HttpStatusCode.NotFound, (await GetAsync(ContentUrl(draft.Id), token)).StatusCode);
        Assert.Equal(seesFuture ? HttpStatusCode.OK : HttpStatusCode.NotFound,
            (await GetAsync(ContentUrl(future.Id), token)).StatusCode);
    }

    [Fact]
    public async Task Reader_delta_omits_withdrawn_and_has_no_removed_ids()
    {
        var now = DateTimeOffset.UtcNow;
        var changed = await ContentAsync(c => c.UpdatedAt = now);
        var withdrawn = await ContentAsync(c =>
        {
            c.ContentStatus = KnowledgeContentStatuses.Inactive;
            c.UpdatedAt = now;
        });
        var archived = await ContentAsync(c =>
        {
            c.ContentStatus = KnowledgeContentStatuses.Archived;
            c.ArchivedAt = now;
        });

        var response = await GetAsync(
            "/api/crm/knowledge/contents?updatedSince=" + Uri.EscapeDataString(now.AddHours(-1).ToString("O")), Rep);

        var text = await response.Content.ReadAsStringAsync();
        var data = (await JsonAsync(response)).GetProperty("data");
        Assert.Equal(changed.Id, Assert.Single(data.GetProperty("items").EnumerateArray()).GetProperty("contentId").GetGuid());
        Assert.Equal(["items", "page", "pageSize", "total"],
            data.EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal));
        Assert.DoesNotContain(withdrawn.Id.ToString(), text, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(archived.Id.ToString(), text, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData(PathRead)]
    [InlineData(PathManage)]
    [InlineData(PathPublish)]
    public Task Path_author_sees_future_effective_published(string key) => SeesFutureAsync(key);

    /// <summary>An MLR reviewer carries nothing but the path read key.</summary>
    [Fact]
    public Task Path_read_reviewer_sees_future_effective_published() => SeesFutureAsync(PathRead);

    private async Task SeesFutureAsync(string key)
    {
        var token = Host.Token(Tenant, Read, key);
        var published = await ContentAsync();
        var future = await ContentAsync(NonConsumable["not-yet-effective"]);

        var (ids, total, _) = await ListAsync(token);

        Assert.Equal(new[] { published.Id, future.Id }.Order(), ids.Order());
        Assert.Equal(2, total);
        Assert.Equal(future.Id, (await ReadAsync(future.Id, token)).GetProperty("contentId").GetGuid());
        Assert.Empty((await ListAsync(token, "?contentStatus=draft")).Ids);
    }

    public static TheoryData<string, string> KeysAndStates()
    {
        var data = new TheoryData<string, string>();
        foreach (var key in new[] { PathRead, PathManage, PathPublish })
        {
            foreach (var state in NonConsumable.Keys.Where(k => k != "not-yet-effective"))
            {
                data.Add(key, state);
            }
        }

        return data;
    }

    [Theory]
    [MemberData(nameof(KeysAndStates))]
    public Task Path_author_still_sees_no_draft_or_expired_each_state(string key, string state) => HiddenAsync(key, state);

    [Theory]
    [MemberData(nameof(NeverPublishedOrExpiredStates))]
    public Task Path_read_reviewer_sees_no_draft_or_expired_each_state(string state) => HiddenAsync(PathRead, state);

    private async Task HiddenAsync(string key, string state)
    {
        var token = Host.Token(Tenant, Read, key);
        var published = await ContentAsync();
        var hidden = await ContentAsync(NonConsumable[state]);

        var (ids, total, _) = await ListAsync(token);

        Assert.Equal([published.Id], ids);
        Assert.Equal(1, total);
        Assert.Equal(HttpStatusCode.NotFound, (await GetAsync(ContentUrl(hidden.Id), token)).StatusCode);
    }

    /// <summary>The same rows; the only difference between the two tokens is the path read key.</summary>
    [Fact]
    public async Task Rep_without_path_keys_sees_only_effective()
    {
        var published = await ContentAsync();
        var future = await ContentAsync(NonConsumable["not-yet-effective"]);

        Assert.Equal([published.Id], (await ListAsync(Rep)).Ids);
        Assert.Equal(HttpStatusCode.NotFound, (await GetAsync(ContentUrl(future.Id), Rep)).StatusCode);

        var reviewer = Host.Token(Tenant, Read, PathRead);
        Assert.Equal(2, (await ListAsync(reviewer)).Total);
        Assert.Equal(HttpStatusCode.OK, (await GetAsync(ContentUrl(future.Id), reviewer)).StatusCode);
    }
}
