using System.Net;
using System.Text;
using System.Text.Json;
using Diten.HcmService.Application.Common;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster;
using Diten.HcmService.Infrastructure.ReferenceValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Diten.HcmService.Application.Tests.ReferenceValidation;

/// <summary>
/// AC-10 — HTTP 200 alone does not make a reference valid. Every negative case below is HTTP 200 and has to be blocked; the
/// positive case of each type is the control, which a client that blocks everything would fail.
/// </summary>
public sealed class GatewayReferenceEnvelopeTests
{
    private const string Blocked = "blocked";
    private static readonly string Past = DateTimeOffset.UtcNow.AddYears(-1).ToString("O");
    private static readonly string Future = DateTimeOffset.UtcNow.AddYears(1).ToString("O");

    // ---- person (referenceable is read)

    [Fact]
    public async Task Person_referenceable_true_for_the_requested_id_is_valid()
    {
        var item = await ValidatePerson(Ok(PersonEnvelope(Ids.Person, referenceable: true)));

        Assert.Equal("valid", item.Status);
        Assert.True(item.IsReferenceable);
        Assert.Equal("Example Person", item.SafeDisplayMetadata["displayName"]);
    }

    [Theory]
    [MemberData(nameof(NegativePersonBodies))]
    public async Task Person_http_200_with_a_negative_missing_or_malformed_body_is_blocked(string name, string body)
    {
        var item = await ValidatePerson(Ok(body));

        Assert.False(item.IsReferenceable, name);
        Assert.Equal(Blocked, item.Status);
        Assert.NotNull(item.ReasonCode);
    }

    public static IEnumerable<object[]> NegativePersonBodies()
    {
        yield return ["referenceable false", PersonEnvelope(Ids.Person, referenceable: false)];
        yield return ["answer about another person", PersonEnvelope(Ids.OtherPerson, referenceable: true)];
        yield return ["empty results", Envelope(new { results = Array.Empty<object>() })];
        yield return ["no results property", Envelope(new { other = 1 })];
        yield return ["results is not an array", Envelope(new { results = "x" })];
        yield return ["referenceable is the string true", Envelope(new { results = new[] { new { personId = Ids.Person, referenceable = "true" } } })];
        yield return ["referenceable missing", Envelope(new { results = new[] { new { personId = Ids.Person } } })];
        yield return ["envelope says not successful", Envelope(new { results = new[] { new { personId = Ids.Person, referenceable = true } } }, successful: false)];
        yield return ["envelope has no isSuccessful", JsonSerializer.Serialize(new { data = new { results = new[] { new { personId = Ids.Person, referenceable = true } } } })];
        yield return ["data is null", JsonSerializer.Serialize(new { data = (object?)null, isSuccessful = true })];
        yield return ["body is html", "<html>gateway</html>"];
        yield return ["body is empty", ""];
        yield return ["body is a json array", "[]"];
        yield return ["body is truncated json", "{\"data\":{\"results\":["];
    }

    // ---- organization unit (no referenceable field: id match, not archived, Active, EffectiveTo not past)

    [Fact]
    public async Task OrganizationUnit_active_matching_unit_is_valid()
    {
        var item = await ValidateOrganizationUnit(Ok(OrganizationUnitEnvelope(Ids.OrganizationUnit)));

        Assert.Equal("valid", item.Status);
        Assert.True(item.IsReferenceable);
    }

    [Fact]
    public async Task OrganizationUnit_with_an_effectiveFrom_in_the_future_is_not_refused_by_this_work()
    {
        var item = await ValidateOrganizationUnit(Ok(OrganizationUnitEnvelope(Ids.OrganizationUnit, effectiveFrom: Future)));

        Assert.True(item.IsReferenceable);
    }

    [Fact]
    public async Task OrganizationUnit_with_an_effectiveTo_in_the_future_is_valid()
    {
        var item = await ValidateOrganizationUnit(Ok(OrganizationUnitEnvelope(Ids.OrganizationUnit, effectiveTo: Future)));

        Assert.True(item.IsReferenceable);
    }

    [Theory]
    [MemberData(nameof(NegativeOrganizationUnitBodies))]
    public async Task OrganizationUnit_http_200_with_a_negative_missing_or_malformed_body_is_blocked(string name, string body)
    {
        var item = await ValidateOrganizationUnit(Ok(body));

        Assert.False(item.IsReferenceable, name);
        Assert.Equal(Blocked, item.Status);
        Assert.NotNull(item.ReasonCode);
    }

    public static IEnumerable<object[]> NegativeOrganizationUnitBodies()
    {
        yield return ["archived", OrganizationUnitEnvelope(Ids.OrganizationUnit, isArchived: true)];
        yield return ["Inactive", OrganizationUnitEnvelope(Ids.OrganizationUnit, status: "Inactive")];
        yield return ["effectiveTo in the past", OrganizationUnitEnvelope(Ids.OrganizationUnit, effectiveTo: Past)];
        yield return ["another unit's id", OrganizationUnitEnvelope(Ids.OtherOrganizationUnit)];
        yield return ["isArchived missing", Envelope(new { id = Ids.OrganizationUnit, status = "Active" })];
        yield return ["status missing", Envelope(new { id = Ids.OrganizationUnit, isArchived = false })];
        yield return ["id missing", Envelope(new { isArchived = false, status = "Active" })];
        yield return ["effectiveTo is not a date", Envelope(new { id = Ids.OrganizationUnit, isArchived = false, status = "Active", effectiveTo = "tomorrow-ish" })];
        yield return ["envelope says not successful", OrganizationUnitEnvelope(Ids.OrganizationUnit, successful: false)];
        yield return ["data is null", JsonSerializer.Serialize(new { data = (object?)null, isSuccessful = true })];
        yield return ["body is html", "<html>gateway</html>"];
        yield return ["body is empty", ""];
    }

    // ---- position (no referenceable field; Draft, Frozen and Closed are not valid)

    [Fact]
    public async Task Position_active_matching_position_is_valid()
    {
        var item = await ValidatePosition(Ok(PositionEnvelope(Ids.Position)));

        Assert.Equal("valid", item.Status);
        Assert.True(item.IsReferenceable);
    }

    [Theory]
    [InlineData("Draft")]
    [InlineData("Frozen")]
    [InlineData("Closed")]
    public async Task Position_that_is_not_Active_is_blocked(string status)
    {
        var item = await ValidatePosition(Ok(PositionEnvelope(Ids.Position, status: status)));

        Assert.False(item.IsReferenceable);
        Assert.Equal(Blocked, item.Status);
    }

    [Theory]
    [MemberData(nameof(NegativePositionBodies))]
    public async Task Position_http_200_with_a_negative_missing_or_malformed_body_is_blocked(string name, string body)
    {
        var item = await ValidatePosition(Ok(body));

        Assert.False(item.IsReferenceable, name);
        Assert.Equal(Blocked, item.Status);
        Assert.NotNull(item.ReasonCode);
    }

    public static IEnumerable<object[]> NegativePositionBodies()
    {
        yield return ["archived", PositionEnvelope(Ids.Position, isArchived: true)];
        yield return ["effectiveTo in the past", PositionEnvelope(Ids.Position, effectiveTo: Past)];
        yield return ["another position's id", PositionEnvelope(Ids.OtherPosition)];
        yield return ["isArchived missing", Envelope(new { id = Ids.Position, status = "Active" })];
        yield return ["envelope says not successful", PositionEnvelope(Ids.Position, successful: false)];
        yield return ["body is not json", "not json"];
    }

    // ---- legal entity (referenceable is read)

    [Fact]
    public async Task LegalEntity_referenceable_true_for_the_requested_id_is_valid()
    {
        var item = await ValidateLegalEntity(Ok(LegalEntityEnvelope(Ids.LegalEntity, referenceable: true)));

        Assert.Equal("valid", item.Status);
        Assert.True(item.IsReferenceable);
    }

    [Theory]
    [MemberData(nameof(NegativeLegalEntityBodies))]
    public async Task LegalEntity_http_200_with_a_negative_missing_or_malformed_body_is_blocked(string name, string body)
    {
        var item = await ValidateLegalEntity(Ok(body));

        Assert.False(item.IsReferenceable, name);
        Assert.Equal(Blocked, item.Status);
        Assert.NotNull(item.ReasonCode);
    }

    public static IEnumerable<object[]> NegativeLegalEntityBodies()
    {
        yield return ["referenceable false", LegalEntityEnvelope(Ids.LegalEntity, referenceable: false)];
        yield return ["another entity's id", LegalEntityEnvelope(Ids.OtherLegalEntity, referenceable: true)];
        yield return ["referenceable missing", Envelope(new { legalEntityId = Ids.LegalEntity, lifecycleState = "ACTIVE" })];
        yield return ["envelope says not successful", LegalEntityEnvelope(Ids.LegalEntity, referenceable: true, successful: false)];
        yield return ["data is a string", Envelope("x")];
        yield return ["body is not json", "{{{"];
    }

    // ---- the id is the one asked for, and is never put into a path unchecked

    [Theory]
    [InlineData("person-1")]
    [InlineData("../../admin")]
    [InlineData("00000000-0000-0000-0000-000000000000/extra")]
    public async Task An_id_that_is_not_a_guid_is_blocked_without_a_provider_call(string badId)
    {
        var handler = new FixedHandler(Ok(OrganizationUnitEnvelope(Ids.OrganizationUnit)));
        var client = CreateClient(handler);

        var results = new[]
        {
            await client.ValidatePersonAsync(badId, CancellationToken.None),
            await client.ValidateOrganizationUnitAsync(badId, CancellationToken.None),
            await client.ValidatePositionAsync(badId, CancellationToken.None),
            await client.ValidateLegalEntityAsync(badId, CancellationToken.None)
        };

        Assert.All(results, item =>
        {
            Assert.False(item.IsReferenceable);
            Assert.Equal(Blocked, item.Status);
        });
        Assert.Equal(0, handler.SendCount);
    }

    [Fact]
    public async Task The_four_requests_carry_the_requested_id_in_the_expected_provider_shape()
    {
        var handler = new FixedHandler(Ok(OrganizationUnitEnvelope(Ids.OrganizationUnit)));
        var client = CreateClient(handler);

        await client.ValidateOrganizationUnitAsync(Ids.OrganizationUnit, CancellationToken.None);
        await client.ValidatePositionAsync(Ids.Position, CancellationToken.None);
        await client.ValidateLegalEntityAsync(Ids.LegalEntity, CancellationToken.None);
        await client.ValidatePersonAsync(Ids.Person, CancellationToken.None);

        Assert.Equal($"/api/platform/organization-units/{Ids.OrganizationUnit}", handler.Requests[0].Path);
        Assert.Equal($"/api/platform/positions/{Ids.Position}", handler.Requests[1].Path);
        Assert.Equal($"/api/legal-entities/{Ids.LegalEntity}/lookup-validation", handler.Requests[2].Path);
        Assert.Equal("/api/v1/platform/persons/lookup-validation", handler.Requests[3].Path);
        using var body = JsonDocument.Parse(handler.Requests[3].Body!);
        Assert.Equal(Ids.Person, body.RootElement.GetProperty("personIds")[0].GetString());
    }

    // ---- helpers

    private static Task<ReferenceValidationItem> ValidatePerson(HttpResponseMessage response)
        => CreateClient(new FixedHandler(response)).ValidatePersonAsync(Ids.Person, CancellationToken.None);

    private static Task<ReferenceValidationItem> ValidateOrganizationUnit(HttpResponseMessage response)
        => CreateClient(new FixedHandler(response)).ValidateOrganizationUnitAsync(Ids.OrganizationUnit, CancellationToken.None);

    private static Task<ReferenceValidationItem> ValidatePosition(HttpResponseMessage response)
        => CreateClient(new FixedHandler(response)).ValidatePositionAsync(Ids.Position, CancellationToken.None);

    private static Task<ReferenceValidationItem> ValidateLegalEntity(HttpResponseMessage response)
        => CreateClient(new FixedHandler(response)).ValidateLegalEntityAsync(Ids.LegalEntity, CancellationToken.None);

    private static HttpResponseMessage Ok(string body)
        => new(HttpStatusCode.OK) { Content = new StringContent(body, Encoding.UTF8, "application/json") };

    private static string Envelope(object? data, bool successful = true)
        => JsonSerializer.Serialize(new { data, errors = Array.Empty<string>(), statusCode = 200, isSuccessful = successful });

    private static string PersonEnvelope(string personId, bool referenceable)
        => Envelope(new { results = new[] { new { personId, referenceable, displayName = "Example Person", status = "Active" } } });

    private static string LegalEntityEnvelope(string legalEntityId, bool referenceable, bool successful = true)
        => Envelope(new { legalEntityId, code = "LE-1", legalName = "Example Ltd", displayName = "Example", lifecycleState = "ACTIVE", referenceable }, successful);

    private static string OrganizationUnitEnvelope(
        string id,
        bool isArchived = false,
        string status = "Active",
        string? effectiveFrom = null,
        string? effectiveTo = null,
        bool successful = true)
        => Envelope(new { id, code = "OU-1", name = "Example Unit", isArchived, status, effectiveFrom, effectiveTo }, successful);

    private static string PositionEnvelope(
        string id,
        bool isArchived = false,
        string status = "Active",
        string? effectiveFrom = null,
        string? effectiveTo = null,
        bool successful = true)
        => Envelope(new { id, code = "POS-1", name = "Example Position", isArchived, status, effectiveFrom, effectiveTo }, successful);

    private static GatewayReferenceValidationClient CreateClient(FixedHandler handler)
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

    private sealed class FixedHandler : HttpMessageHandler
    {
        private readonly HttpResponseMessage _response;
        private readonly List<(string Path, string? Body)> _requests = [];

        public FixedHandler(HttpResponseMessage response)
        {
            _response = response;
        }

        public int SendCount => _requests.Count;
        public IReadOnlyList<(string Path, string? Body)> Requests => _requests;

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var body = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);
            _requests.Add((request.RequestUri!.PathAndQuery, body));

            // A fresh message per call, so one handler can answer several requests.
            return new HttpResponseMessage(_response.StatusCode)
            {
                Content = new StringContent(await _response.Content.ReadAsStringAsync(cancellationToken), Encoding.UTF8, "application/json")
            };
        }
    }
}
