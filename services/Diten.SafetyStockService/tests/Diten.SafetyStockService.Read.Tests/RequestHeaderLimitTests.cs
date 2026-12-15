using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace Diten.SafetyStockService.Read.Tests;

/// <summary>
/// MOD-0191 SMALL-01 (c), live tour 01 F-1 (CCC-62): real accounts carry 34–47 KB tokens, so the service must accept request
/// headers up to the fleet limit of 64 KB. Measured on the real Program host over Kestrel on a loopback port — TestServer
/// does not apply Kestrel's header limits.
/// </summary>
public sealed class RequestHeaderLimitTests : IClassFixture<RequestHeaderLimitTests.KestrelProgram>
{
    private readonly KestrelProgram _host;

    static RequestHeaderLimitTests() => Environment.SetEnvironmentVariable("JwtSettings__Secret", TestJwtSecret.Value);

    public RequestHeaderLimitTests(KestrelProgram host) => _host = host;

    [Theory]
    [InlineData(40, HttpStatusCode.OK)]
    [InlineData(48, HttpStatusCode.OK)]
    [InlineData(70, HttpStatusCode.RequestHeaderFieldsTooLarge)]
    public async Task Health_WithLargeAuthorizationHeader_FollowsThe64KbLimit(int kilobytes, HttpStatusCode expected)
    {
        using var client = new HttpClient { BaseAddress = _host.Address, Timeout = TimeSpan.FromSeconds(30) };
        using var request = new HttpRequestMessage(HttpMethod.Get, "/health");
        // /health is anonymous; the oversized bearer value only has to pass Kestrel's header parser.
        request.Headers.TryAddWithoutValidation("Authorization", "Bearer " + new string('a', kilobytes * 1024));

        using var response = await client.SendAsync(request);

        Assert.Equal(expected, response.StatusCode);
    }

    public sealed class KestrelProgram : WebApplicationFactory<Program>
    {
        private IHost? _kestrel;

        public Uri Address
        {
            get
            {
                _ = Server; // builds both hosts
                return new Uri(_kestrel!.Services.GetRequiredService<IServer>().Features
                    .Get<IServerAddressesFeature>()!.Addresses.Single());
            }
        }

        protected override IHost CreateHost(IHostBuilder builder)
        {
            var testHost = builder.Build();
            // Same Program, served by Kestrel on a free loopback port (not the 5069 of appsettings.json). Only the
            // listen address is set here: the header limit comes from Program.cs alone.
            builder.ConfigureWebHost(web => web.UseKestrel(options => options.Listen(IPAddress.Loopback, 0)));
            _kestrel = builder.Build();
            _kestrel.Start();
            testHost.Start();
            return testHost;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _kestrel?.StopAsync().GetAwaiter().GetResult();
                _kestrel?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
