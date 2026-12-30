using Diten.HcmService.Application.Features.CoreHrEmployeeMaster;
using Diten.HcmService.Application.Tests.TestInfrastructure;
using Diten.HcmService.Infrastructure.Platform;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Diten.HcmService.Application.Tests;

/// <summary>The real client of the company time zone, against a stand-in of the Platform.</summary>
public sealed class CompanyTimeZoneClientTests
{
    private static readonly Guid Tenant = Guid.NewGuid();
    private static readonly Guid Company = Guid.NewGuid();

    private static string Path => $"/api/internal/tenants/{Tenant:D}/time-zone";

    private static (PlatformCompanyTimeZoneClient Client, FakeUpstream Upstream) Make(bool configured = true)
    {
        var upstream = new FakeUpstream();
        var settings = new Dictionary<string, string?>();
        if (configured)
        {
            settings["PlatformService:BaseUrl"] = "http://platform.invalid";
            settings["PlatformService:InternalApiKey"] = "key-of-this-run-" + Guid.NewGuid().ToString("N");
        }

        var configuration = new ConfigurationBuilder().AddInMemoryCollection(settings).Build();
        return (new PlatformCompanyTimeZoneClient(new HttpClient(upstream), configuration, NullLogger<PlatformCompanyTimeZoneClient>.Instance), upstream);
    }

    private static object Answer(string? zone) => new { tenantId = Tenant, legalEntityId = Company, timeZoneId = zone, source = "legal-entity" };

    [Fact]
    public async Task It_asks_for_the_company_and_reads_the_zone_from_the_envelope()
    {
        var (client, upstream) = Make();
        upstream.Returns(Path, Answer("Europe/Istanbul"));

        var zone = await client.ReadAsync(Tenant, Company, CancellationToken.None);

        Assert.Equal("Europe/Istanbul", zone?.Id);
        var request = Assert.Single(upstream.Requests);
        Assert.Equal($"?legalEntityId={Company:D}", request.Query);
    }

    [Theory]
    [InlineData(401)]
    [InlineData(404)]
    [InlineData(503)]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task A_refusal_or_an_outage_is_not_read(int status)
    {
        var (client, upstream) = Make();
        upstream.Answers[Path] = (status, "{}");

        Assert.Null(await client.ReadAsync(Tenant, Company, CancellationToken.None));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("Mars/Olympus")]
    public async Task A_missing_or_unknown_zone_is_not_read(string? zone)
    {
        var (client, upstream) = Make();
        upstream.Returns(Path, Answer(zone));

        Assert.Null(await client.ReadAsync(Tenant, Company, CancellationToken.None));
    }

    [Fact]
    public async Task Without_the_address_or_the_key_nothing_is_called()
    {
        var (client, upstream) = Make(configured: false);

        Assert.Null(await client.ReadAsync(Tenant, Company, CancellationToken.None));
        Assert.Empty(upstream.Requests);
    }

    [Fact]
    public void Today_is_the_day_in_the_zone_not_on_the_server()
    {
        var clock = new FixedClock(new DateTimeOffset(2026, 1, 31, 21, 30, 0, TimeSpan.Zero));

        Assert.Equal(new DateOnly(2026, 2, 1), CompanyDay.Today(clock, TimeZoneInfo.FindSystemTimeZoneById("Europe/Istanbul")));
        Assert.Equal(new DateOnly(2026, 1, 31), CompanyDay.Today(clock, TimeZoneInfo.FindSystemTimeZoneById("Europe/Madrid")));
    }
}
