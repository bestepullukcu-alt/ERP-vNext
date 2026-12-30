using Diten.HcmService.Application.Features.CoreHrEmployeeMaster;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Infrastructure.Platform;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Diten.HcmService.Application.Tests;

/// <summary>The real directory search and token clients, against a stand-in of the two servers.</summary>
public sealed class PersonDirectorySearchTests
{
    private static readonly Guid Tenant = Guid.NewGuid();

    private sealed class Clients(FakeDirectory directory) : IHttpClientFactory
    {
        public HttpClient CreateClient(string name) => new(directory, disposeHandler: false);
    }

    private static (PlatformPersonDirectorySearch Search, FakeDirectory Directory, PersonDirectoryTokenProvider Tokens) Make(
        int pages = 10,
        Action<FakeDirectory>? arrange = null)
    {
        var directory = new FakeDirectory();
        arrange?.Invoke(directory);
        var options = new PersonDirectoryOptions(
            "http://platform.invalid", FakeDirectory.SearchPath, FakeDirectory.Audience, FakeDirectory.ServiceName,
            "http://auth.invalid", FakeDirectory.Issuer, directory.ClientId, directory.Secret, null, null, 30);
        var tokens = new PersonDirectoryTokenProvider(new Clients(directory), options, TimeProvider.System, NullLogger<PersonDirectoryTokenProvider>.Instance);
        var limits = new PersonSearchLimits(pages, TimeSpan.FromSeconds(3), TimeSpan.FromSeconds(10));
        return (new PlatformPersonDirectorySearch(new HttpClient(directory), options, limits, tokens, NullLogger<PlatformPersonDirectorySearch>.Instance), directory, tokens);
    }

    [Fact]
    public async Task The_name_goes_in_the_body_only_and_the_request_asks_for_the_whole_name_and_the_inactive()
    {
        var (search, directory, _) = Make(arrange: d => d.Add("Yapay Ünlü"));

        var result = await search.SearchExactAsync(Tenant, "Yapay Ünlü", CancellationToken.None);

        Assert.Equal(PersonSearchState.Ok, result.State);
        Assert.Single(result.People);
        var asked = Assert.Single(directory.Searches);
        Assert.Equal("POST", asked.Method);
        Assert.Equal("http://platform.invalid" + FakeDirectory.SearchPath, asked.Url);
        Assert.DoesNotContain("Yapay", asked.Url + asked.Headers, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("\"match\":\"exact\"", asked.Body, StringComparison.Ordinal);
        Assert.Contains("\"includeInactive\":true", asked.Body, StringComparison.Ordinal);
        Assert.Contains("\"take\":100", asked.Body, StringComparison.Ordinal);
        var issued = Assert.Single(directory.Tokens);
        Assert.Equal("POST", issued.Method);
        Assert.Contains($"X-Service-Client-Id: {directory.ClientId}", issued.Headers, StringComparison.Ordinal);
        Assert.Contains($"X-Service-Client-Secret: {directory.Secret}", issued.Headers, StringComparison.Ordinal);
        Assert.Contains($"\"tenantId\":\"{Tenant:D}\"", issued.Body, StringComparison.Ordinal);
        Assert.Contains($"\"audience\":\"{FakeDirectory.Audience}\"", issued.Body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_token_is_kept_for_its_tenant_only()
    {
        var (search, directory, _) = Make();
        var other = Guid.NewGuid();

        await search.SearchExactAsync(Tenant, "Ali Veli", CancellationToken.None);
        await search.SearchExactAsync(Tenant, "Ali Veli", CancellationToken.None);
        await search.SearchExactAsync(other, "Ali Veli", CancellationToken.None);

        Assert.Equal(2, directory.Tokens.Count);
        var bearer = directory.Searches.Select(s => s.Headers.Split('\n').Single(h => h.StartsWith("Authorization", StringComparison.Ordinal))).ToArray();
        Assert.Equal(bearer[0], bearer[1]);
        Assert.NotEqual(bearer[0], bearer[2]);
    }

    [Fact]
    public async Task A_token_issued_for_another_tenant_is_not_used()
    {
        var (search, directory, _) = Make(arrange: d =>
        {
            d.Add("Ali Veli");
            d.TokenTenant = Guid.NewGuid();
        });

        var result = await search.SearchExactAsync(Tenant, "Ali Veli", CancellationToken.None);

        Assert.NotEqual(PersonSearchState.Ok, result.State);
        Assert.Empty(result.People);
        Assert.Empty(directory.Searches);
    }

    [Fact]
    public async Task A_thousand_people_are_read_and_one_more_is_too_many()
    {
        var (search, directory, _) = Make(arrange: d =>
        {
            for (var i = 0; i < 1000; i++)
            {
                d.Add("Ali Veli");
            }
        });
        var all = await search.SearchExactAsync(Tenant, "Ali Veli", CancellationToken.None);
        Assert.Equal(PersonSearchState.Ok, all.State);
        Assert.Equal(1000, all.People.Count);
        Assert.Equal(10, directory.Searches.Count);

        directory.Add("Ali Veli");
        var more = await search.SearchExactAsync(Tenant, "Ali Veli", CancellationToken.None);
        Assert.Equal(PersonSearchState.LimitExceeded, more.State);
        // Not repeated: ten pages again, no eleventh.
        Assert.Equal(20, directory.Searches.Count);
    }

    [Theory]
    [InlineData(503, 2)]
    [InlineData(0, 2)]
    [InlineData(-1, 2)]
    public async Task A_failure_that_may_pass_is_tried_once_more(int status, int calls)
    {
        var (search, directory, _) = Make(arrange: d => d.SearchStatus = status);

        var result = await search.SearchExactAsync(Tenant, "Ali Veli", CancellationToken.None);

        Assert.Equal(PersonSearchState.Temporary, result.State);
        Assert.Equal(calls, directory.Searches.Count);
    }

    [Theory]
    [InlineData(400)]
    [InlineData(401)]
    [InlineData(403)]
    public async Task A_refusal_is_not_repeated(int status)
    {
        var (search, directory, _) = Make(arrange: d => d.SearchStatus = status);

        var result = await search.SearchExactAsync(Tenant, "Ali Veli", CancellationToken.None);

        Assert.Equal(PersonSearchState.Refused, result.State);
        Assert.Single(directory.Searches);
    }

    [Theory]
    [InlineData("not json")]
    [InlineData("{\"isSuccessful\":true,\"data\":{\"items\":{}}}")]
    [InlineData("{\"isSuccessful\":true,\"data\":{\"items\":[],\"hasMore\":true,\"nextAfter\":null}}")]
    public async Task A_broken_page_is_an_outage_never_an_empty_answer(string body)
    {
        var (search, _, _) = Make(arrange: d => d.SearchBody = body);

        Assert.Equal(PersonSearchState.Temporary, (await search.SearchExactAsync(Tenant, "Ali Veli", CancellationToken.None)).State);
    }

    [Fact]
    public async Task A_failing_second_page_keeps_what_was_read_and_is_not_an_answer()
    {
        var (search, directory, _) = Make(arrange: d =>
        {
            for (var i = 0; i < 150; i++)
            {
                d.Add("Ali Veli");
            }

            d.SearchStatus = 503;
            d.FailingPage = 2;
        });

        var result = await search.SearchExactAsync(Tenant, "Ali Veli", CancellationToken.None);

        Assert.Equal(PersonSearchState.Temporary, result.State);
        Assert.Equal(100, result.People.Count);
        Assert.Equal(3, directory.Searches.Count);
    }

    [Theory]
    [InlineData(503, PersonSearchState.Temporary, 2)]
    [InlineData(403, PersonSearchState.Refused, 1)]
    public async Task A_token_that_is_not_given_stops_the_search(int status, PersonSearchState state, int asked)
    {
        var (search, directory, _) = Make(arrange: d => d.TokenStatus = status);

        var result = await search.SearchExactAsync(Tenant, "Ali Veli", CancellationToken.None);

        Assert.Equal(state, result.State);
        Assert.Equal(asked, directory.Tokens.Count);
        Assert.Empty(directory.Searches);
    }
}
