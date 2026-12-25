using System.Net;
using System.Text.Json;
using Diten.AuthService.Application.Common;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Domain.Entities;
using Diten.AuthService.Persistence.Repositories;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;

namespace Diten.AuthService.Application.Tests.SessionRevocation;

/// <summary>
/// MOD-0360-FU02 AC-44 — read page by page with the <c>after</c> cursor, for <c>since</c> and for <c>all=true</c>, over at
/// least three times <c>limit</c> records that share one <c>CreatedAtUtc</c>: every record exactly once, in ascending
/// <c>(CreatedAtUtc, Id)</c> order (Id as MongoDB orders a standard Guid: its bytes, i.e. its "N" text); the last page has
/// no <c>nextAfter</c>; a broken cursor is 400.
/// </summary>
[Collection(SessionRevocationCollection.Name)]
public sealed class InternalRevocationFeedPagingTests
{
    private const int Limit = 4;
    private const int Count = 3 * Limit + 1;
    private readonly SessionRevocationTestHost _host;

    public InternalRevocationFeedPagingTests(SessionRevocationTestHost host)
    {
        _host = host;
        _host.Calm();
    }

    private sealed record Item(Guid Id, Guid UserId, DateTime CreatedAtUtc);

    /// <summary>Records of one account sharing one creation moment, far in this test's own future (no other test's).</summary>
    private async Task<(SessionRevocationTestHost.Account Account, DateTime At, Guid[] Ids)> SeedEqualTimesAsync(int futureDays)
    {
        var account = await _host.SeedAsync(Guid.NewGuid());
        var at = DateTime.UtcNow.AddDays(futureDays).AddMinutes(Random.Shared.Next(0, 10_000));
        using var scope = _host.Factory.Services.CreateScope();
        var store = scope.ServiceProvider.GetRequiredService<ITokenRevocationRepository>();
        var ids = new List<Guid>();
        var createdAt = DateTime.MinValue;
        for (var i = 0; i < Count; i++)
        {
            var record = TokenRevocation.Create(account.TenantId, account.Id, null, "admin-revoked", at, "dl1-test", SessionRevocationReasons.Recorded);
            await store.CreateAsync(record, CancellationToken.None);
            ids.Add(record.Id);
            createdAt = record.CreatedAtUtc;
        }

        return (account, createdAt, ids.ToArray());
    }

    private async Task<(List<Item> Items, int Pages)> ReadAllAsync(string query)
    {
        using var client = InternalRevocationFeedHttpTests.FeedClient(_host, _host.FeedKey);
        var items = new List<Item>();
        string? after = null;
        var pages = 0;
        do
        {
            var url = $"internal/token-revocations?{query}&limit={Limit}" + (after is null ? "" : $"&after={Uri.EscapeDataString(after)}");
            using var response = await client.GetAsync(url);
            var body = await SessionRevocationTestHost.JsonAsync(response);
            Assert.True(response.StatusCode == HttpStatusCode.OK, $"{(int)response.StatusCode}: {body}");
            var page = body.GetProperty("items").EnumerateArray()
                .Select(i => new Item(i.GetProperty("id").GetGuid(), i.GetProperty("userId").GetGuid(), i.GetProperty("createdAtUtc").GetDateTime().ToUniversalTime()))
                .ToList();
            Assert.InRange(page.Count, 0, Limit);
            items.AddRange(page);
            after = body.GetProperty("nextAfter").ValueKind == JsonValueKind.String ? body.GetProperty("nextAfter").GetString() : null;
            pages++;
            // a cursor that is ignored repeats the first page for ever: stop and let the uniqueness check say so
            Assert.True(pages < 500, "the feed never reached its last page");
            if (after is not null) Assert.Equal(Limit, page.Count);
        }
        while (!string.IsNullOrEmpty(after));

        return (items, pages);
    }

    private static void AssertOrderedOnce(List<Item> items, Guid[] mine, Guid userId)
    {
        Assert.Equal(items.Count, items.Select(i => i.Id).Distinct().Count());
        for (var i = 1; i < items.Count; i++)
        {
            var a = items[i - 1];
            var b = items[i];
            var ascending = a.CreatedAtUtc < b.CreatedAtUtc
                            || (a.CreatedAtUtc == b.CreatedAtUtc && string.CompareOrdinal(a.Id.ToString("N"), b.Id.ToString("N")) < 0);
            Assert.True(ascending, $"not in (CreatedAtUtc, Id) order at {i}");
        }

        var seen = items.Where(i => i.UserId == userId).Select(i => i.Id).ToArray();
        Assert.Equal(mine.OrderBy(id => id.ToString("N"), StringComparer.Ordinal).ToArray(), seen);
    }

    [Fact]
    public async Task Since_paged_with_the_cursor_returns_every_equal_time_record_once_in_order()
    {
        var (account, at, ids) = await SeedEqualTimesAsync(3650);

        var (items, pages) = await ReadAllAsync($"since={Uri.EscapeDataString(InternalRevocationFeedHttpTests.Iso(at))}");

        AssertOrderedOnce(items, ids, account.Id);
        Assert.True(pages >= 4, $"{pages} pages");
    }

    [Fact]
    public async Task All_paged_with_the_cursor_returns_every_unexpired_record_once_in_order()
    {
        var (account, _, ids) = await SeedEqualTimesAsync(3660);
        // the feed's "unexpired" is the service clock: moved next to the records, only records of that future are live
        _host.Clock.Offset = TimeSpan.FromDays(3659);

        var (items, _) = await ReadAllAsync("all=true");

        AssertOrderedOnce(items, ids, account.Id);
    }

    /// <summary>
    /// The page order must carry <c>Id</c> itself, not borrow it from an index: the production store over a scratch
    /// database with NO index on <c>tokenRevocations</c>, equal-time records inserted in DESCENDING Id order (so the
    /// natural order disagrees with the Id order). Paged with the cursor, every record comes once, in ascending Id order.
    /// (With the (CreatedAtUtc, Id) index in place a sort without Id still comes back in Id order; this is where it does not.)
    /// </summary>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task The_store_pages_equal_time_records_in_id_order_even_without_the_index(bool since)
    {
        var scratchName = "dl1-feed-order-" + Guid.NewGuid().ToString("N")[..12];
        var scratch = _host.Database.Client.GetDatabase(scratchName);
        try
        {
            var store = new TokenRevocationRepository(scratch);
            var at = DateTime.UtcNow.AddDays(3000);
            var records = Enumerable.Range(0, Count)
                .Select(_ => TokenRevocation.Create(Guid.NewGuid(), Guid.NewGuid(), null, "admin-revoked", at, "dl1-test", SessionRevocationReasons.Recorded))
                .OrderByDescending(r => r.Id.ToString("N"), StringComparer.Ordinal)
                .ToArray();
            foreach (var record in records)
            {
                await store.CreateAsync(record, CancellationToken.None);
            }

            var createdAt = records[0].CreatedAtUtc;
            Assert.All(records, r => Assert.Equal(createdAt, r.CreatedAtUtc));

            var read = new List<Guid>();
            TokenRevocationCursor? after = null;
            for (var pages = 0; ; pages++)
            {
                Assert.True(pages < 500, "the store never reached its last page");
                var page = await store.ReadFeedPageAsync(since ? createdAt : null, at.AddDays(-1), after, Limit, CancellationToken.None);
                read.AddRange(page.Select(r => r.Id));
                if (page.Count < Limit) break;
                after = new TokenRevocationCursor(page[^1].CreatedAtUtc, page[^1].Id);
            }

            Assert.Equal(records.Select(r => r.Id).OrderBy(id => id.ToString("N"), StringComparer.Ordinal).ToArray(), read.ToArray());
        }
        finally
        {
            await _host.Database.Client.DropDatabaseAsync(scratchName);
        }
    }

    [Theory]
    [InlineData("not-a-cursor")]
    [InlineData("AAAA")]
    [InlineData("%%%")]
    public async Task A_broken_cursor_is_400(string cursor)
    {
        using var client = InternalRevocationFeedHttpTests.FeedClient(_host, _host.FeedKey);

        using var response = await client.GetAsync($"internal/token-revocations?all=true&after={Uri.EscapeDataString(cursor)}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
