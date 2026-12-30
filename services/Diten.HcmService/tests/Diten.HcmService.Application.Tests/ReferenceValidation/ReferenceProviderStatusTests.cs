using System.Net;
using System.Text;
using Diten.HcmService.Application.Common;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster;
using Diten.HcmService.Infrastructure.ReferenceValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Diten.HcmService.Application.Tests.ReferenceValidation;

/// <summary>
/// AC-10 — a provider that answers 502, 503 or 504 cannot be reached; that is not a "no". 400, 500 and a body that is not JSON are.
/// </summary>
public sealed class ReferenceProviderStatusTests
{
    public static IEnumerable<object[]> EveryReferenceType()
    {
        yield return ["person"];
        yield return ["organization_unit"];
        yield return ["position"];
        yield return ["legal_entity"];
    }

    public static IEnumerable<object[]> TypeAndUnavailableStatus()
        => EveryReferenceType().SelectMany(type => new[] { 502, 503, 504 }.Select(status => new[] { type[0], status }));

    public static IEnumerable<object[]> TypeAndRejectedStatus()
        => EveryReferenceType().SelectMany(type => new[] { 400, 500 }.Select(status => new[] { type[0], status }));

    [Theory]
    [MemberData(nameof(TypeAndUnavailableStatus))]
    public async Task A_provider_answering_502_503_or_504_is_dependency_unavailable(string referenceType, int status)
    {
        var item = await Ask(referenceType, new HttpResponseMessage((HttpStatusCode)status));

        Assert.Equal("blocked", item.Status);
        Assert.False(item.IsReferenceable);
        Assert.Equal("dependency_unavailable", item.ReasonCode);
    }

    [Theory]
    [MemberData(nameof(TypeAndRejectedStatus))]
    public async Task A_provider_answering_400_or_500_stays_provider_rejected(string referenceType, int status)
    {
        var item = await Ask(referenceType, new HttpResponseMessage((HttpStatusCode)status));

        Assert.Equal("blocked", item.Status);
        Assert.False(item.IsReferenceable);
        Assert.Equal("provider_rejected", item.ReasonCode);
    }

    [Theory]
    [MemberData(nameof(EveryReferenceType))]
    public async Task A_malformed_body_inside_http_200_stays_provider_rejected(string referenceType)
    {
        var item = await Ask(referenceType, new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("<html>gateway</html>", Encoding.UTF8, "text/html") });

        Assert.Equal("blocked", item.Status);
        Assert.False(item.IsReferenceable);
        Assert.Equal("provider_rejected", item.ReasonCode);
    }

    [Theory]
    [MemberData(nameof(EveryReferenceType))]
    public async Task The_other_status_mappings_are_unchanged(string referenceType)
    {
        Assert.Equal("not_found_or_tenant_mismatch", (await Ask(referenceType, new HttpResponseMessage(HttpStatusCode.NotFound))).ReasonCode);
        Assert.Equal("permission_denied", (await Ask(referenceType, new HttpResponseMessage(HttpStatusCode.Forbidden))).ReasonCode);
        Assert.Equal("permission_denied", (await Ask(referenceType, new HttpResponseMessage(HttpStatusCode.Unauthorized))).ReasonCode);
        Assert.Equal("stale_or_deprecated", (await Ask(referenceType, new HttpResponseMessage(HttpStatusCode.Gone))).ReasonCode);
    }

    [Theory]
    [MemberData(nameof(EveryReferenceType))]
    public async Task A_provider_that_cannot_be_reached_at_all_is_still_dependency_unavailable(string referenceType)
    {
        var client = CreateClient(new ThrowingHandler());

        var item = await Ask(client, referenceType);

        Assert.Equal("blocked", item.Status);
        Assert.Equal("dependency_unavailable", item.ReasonCode);
    }

    private static Task<ReferenceValidationItem> Ask(string referenceType, HttpResponseMessage response)
        => Ask(CreateClient(new StatusHandler(response)), referenceType);

    private static Task<ReferenceValidationItem> Ask(GatewayReferenceValidationClient client, string referenceType)
        => referenceType switch
        {
            "person" => client.ValidatePersonAsync(Ids.Person, CancellationToken.None),
            "organization_unit" => client.ValidateOrganizationUnitAsync(Ids.OrganizationUnit, CancellationToken.None),
            "position" => client.ValidatePositionAsync(Ids.Position, CancellationToken.None),
            "legal_entity" => client.ValidateLegalEntityAsync(Ids.LegalEntity, CancellationToken.None),
            _ => throw new ArgumentOutOfRangeException(nameof(referenceType), referenceType, null)
        };

    private static GatewayReferenceValidationClient CreateClient(HttpMessageHandler handler)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Gateway:BaseUrl"] = "http://localhost:5000" })
            .Build();

        var httpContext = new DefaultHttpContext();
        httpContext.Request.Headers["Authorization"] = "Bearer redacted";

        return new GatewayReferenceValidationClient(
            new HttpClient(handler),
            configuration,
            new HttpContextAccessor { HttpContext = httpContext },
            new TenantContext(),
            NullLogger<GatewayReferenceValidationClient>.Instance);
    }

    private sealed class StatusHandler : HttpMessageHandler
    {
        private readonly HttpResponseMessage _response;

        public StatusHandler(HttpResponseMessage response)
        {
            _response = response;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var body = _response.Content is null ? null : await _response.Content.ReadAsStringAsync(cancellationToken);
            var fresh = new HttpResponseMessage(_response.StatusCode);
            if (body is not null)
            {
                fresh.Content = new StringContent(body, Encoding.UTF8, _response.Content!.Headers.ContentType?.MediaType ?? "text/plain");
            }

            return fresh;
        }
    }

    private sealed class ThrowingHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            => throw new HttpRequestException("stub: connection refused");
    }
}
