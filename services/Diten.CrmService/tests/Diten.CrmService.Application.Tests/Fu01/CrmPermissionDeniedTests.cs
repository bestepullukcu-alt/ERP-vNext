using System.Net;
using System.Text.Json;
using Xunit;

namespace Diten.CrmService.Application.Tests.Fu01;

/*
 * MOD-0149-FU01 DL-2 (K-FC-15) — CRM's [HasPermission] refusal through THE REAL CRM HOST: 403 with CRM's envelope
 * [message, "permission_denied"] on three feature areas (accounts, pre-orders, visit notifications); with the key the
 * endpoints behave as before; no token stays 401 ProblemDetails; an endpoint's own 403 keeps its own body.
 */
[Collection(nameof(Fu01ApiCollection))]
public sealed class CrmPermissionDeniedTests : IClassFixture<Fu01ApiFactory>
{
    private const string AccountUpdate = "crm.account.update";
    private const string PreOrderRead = "commercial.pre-orders.read";
    private const string NotificationSettings = "crm.visit-notifications.settings.manage";

    private readonly Fu01ApiFactory _factory;
    private readonly Guid _tenant = Guid.NewGuid();
    private readonly Fu01VersionedAccounts _accounts = new();

    public CrmPermissionDeniedTests(Fu01ApiFactory factory)
    {
        _factory = factory;
        _factory.Accounts = _accounts;
    }

    public static TheoryData<string> Endpoints() => new() { "account-put", "pre-order-list", "notification-settings-put" };

    [Theory]
    [MemberData(nameof(Endpoints))]
    public async Task Missing_key_is_403_with_the_crm_envelope(string endpoint)
    {
        var account = _accounts.Seed(_tenant, version: 2);
        var (method, url, body, key) = Endpoint(endpoint, account.Id);

        var response = await _factory.SendAsync(method, url, _factory.Token(_tenant), _tenant, body);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal(("application/json", "utf-8"), (response.Content.Headers.ContentType?.MediaType, response.Content.Headers.ContentType?.CharSet));
        Assert.Equal($$"""{"data":null,"errors":["This needs {{key}}.","permission_denied"],"statusCode":403,"isSuccessful":false}""",
            await response.Content.ReadAsStringAsync());
        Assert.Equal(2, _accounts.Peek(account.Id).Version);                                    // the action never ran
    }

    [Theory]
    [MemberData(nameof(Endpoints))]
    public async Task Message_names_the_missing_key_per_endpoint(string endpoint)
    {
        var account = _accounts.Seed(_tenant, version: 2);
        var (method, url, body, key) = Endpoint(endpoint, account.Id);
        var others = new[] { AccountUpdate, PreOrderRead, NotificationSettings }.Where(k => k != key).Append("crm.account.read").ToArray();

        var response = await _factory.SendAsync(method, url, _factory.Token(_tenant, others), _tenant, body);
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var root = doc.RootElement;

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal(new[] { $"This needs {key}.", "permission_denied" }, root.GetProperty("errors").EnumerateArray().Select(e => e.GetString()));
        Assert.All(others, held => Assert.DoesNotContain(held, root.GetProperty("errors")[0].GetString()!, StringComparison.Ordinal));
        Assert.All(new[] { "type", "title", "status" }, problem => Assert.False(root.TryGetProperty(problem, out _), problem));
    }

    [Theory]
    [MemberData(nameof(Endpoints))]
    public async Task With_the_key_the_endpoint_behaves_as_before(string endpoint)
    {
        var account = _accounts.Seed(_tenant, version: 2);
        var (method, url, body, key) = Endpoint(endpoint, account.Id);

        var response = await _factory.SendAsync(method, url, _factory.Token(_tenant, key), _tenant, body);
        var raw = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(raw);
        var root = doc.RootElement;

        Assert.NotEqual(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.True(response.IsSuccessStatusCode, $"{(int)response.StatusCode} {raw}");
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal((int)response.StatusCode, root.GetProperty("statusCode").GetInt32());
        Assert.True(root.GetProperty("isSuccessful").GetBoolean());
        Assert.All(new[] { "type", "title", "status" }, problem => Assert.False(root.TryGetProperty(problem, out _), problem));
    }

    [Fact]
    public async Task No_token_is_401_problem_details_without_envelope()
    {
        var account = _accounts.Seed(_tenant, version: 2);

        var response = await _factory.SendAsync(HttpMethod.Put, $"/api/crm/accounts/{account.Id}", token: null, _tenant,
            Fu01ApiFactory.AccountEdit(2));
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var root = doc.RootElement;

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(401, root.GetProperty("status").GetInt32());
        Assert.False(root.TryGetProperty("data", out _));
        Assert.False(root.TryGetProperty("errors", out _));
        Assert.Equal(2, _accounts.Peek(account.Id).Version);
    }

    [Fact]
    public async Task Endpoint_own_403_body_is_unchanged()
    {
        var response = await _factory.SendAsync(HttpMethod.Get, "/api/crm/visit-notifications", _factory.Token(_tenant, "crm.account.read"), _tenant);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal(
            """{"data":null,"errors":["Reading the visit notifications needs crm.visit-notifications.read or .settings.manage.","permission_denied"],"statusCode":403,"isSuccessful":false}""",
            await response.Content.ReadAsStringAsync());
    }

    private static (HttpMethod Method, string Url, object? Body, string Key) Endpoint(string endpoint, Guid accountId) => endpoint switch
    {
        "account-put" => (HttpMethod.Put, $"/api/crm/accounts/{accountId}", Fu01ApiFactory.AccountEdit(2), AccountUpdate),
        "pre-order-list" => (HttpMethod.Get, "/api/commercial/pre-orders", null, PreOrderRead),
        // every settings field is nullable (VisitNotifications.cs:577-578); a body-less PUT is [ApiController]'s 400
        _ => (HttpMethod.Put, "/api/crm/visit-notifications/settings", "{}", NotificationSettings)
    };
}
