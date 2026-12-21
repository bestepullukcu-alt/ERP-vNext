using System.Net;
using System.Text.Json;
using Diten.CrmService.Application.Tests.CentralAudit;
using Diten.CrmService.Domain.Repositories;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Xunit;

namespace Diten.CrmService.Application.Tests.RowVisibility;

[CollectionDefinition(nameof(AccountVisibilityApiCollection), DisableParallelization = true)]
public sealed class AccountVisibilityApiCollection;

/// <summary>
/// MOD-0149-FU02 — the row visibility through THE REAL CRM HOST (Program.cs: JWT bearer, tenant middleware, permission
/// policies, the production DI of <c>IAccountVisibility</c>), signed tokens, real HTTP. Only the stores are the
/// <see cref="VisibilityWorld"/>'s in-memory ones (the <c>AccountLookupApiFactory</c> pattern, AccountLookupApiTests.cs:343).
/// The collection runs alone: Program.cs reads its settings from process variables while the host is built.
/// </summary>
[Collection(nameof(AccountVisibilityApiCollection))]
public sealed class AccountVisibilityApiTests : IClassFixture<AccountVisibilityApiFactory>
{
    private readonly AccountVisibilityApiFactory _factory;
    private readonly VisibilityWorld _w = new();

    public AccountVisibilityApiTests(AccountVisibilityApiFactory factory)
    {
        _factory = factory;
        _factory.World = _w;
    }

    [Fact] // S-3, S-6 · AC-2
    public async Task Out_of_scope_404_equals_missing_404()
    {
        var mine = _w.Account("A Şişli", _w.Sisli);
        var hidden = _w.Account("C Ankara", _w.Ankara);
        var seen = _w.Contact("Dr Seen");
        var hiddenContact = _w.Contact("Dr Hidden");
        _w.Link(mine, seen);
        _w.Link(hidden, hiddenContact);
        _w.AssignRep(_w.Sisli);
        var token = Token(VisibilityWorld.Rep, "crm.account.read", "crm.account.overview.read", "crm.contact.read",
            "crm.contact.overview.read", "crm.account-contact.read", "crm.account-relationship.read");

        foreach (var (visible, outOfScope, missing) in new[]
                 {
                     ($"/api/crm/accounts/{mine.Id}", $"/api/crm/accounts/{hidden.Id}", $"/api/crm/accounts/{Guid.NewGuid()}"),
                     ($"/api/crm/accounts/{mine.Id}/overview", $"/api/crm/accounts/{hidden.Id}/overview", $"/api/crm/accounts/{Guid.NewGuid()}/overview"),
                     ($"/api/crm/accounts/{mine.Id}/hierarchy", $"/api/crm/accounts/{hidden.Id}/hierarchy", $"/api/crm/accounts/{Guid.NewGuid()}/hierarchy"),
                     ($"/api/crm/contacts/{seen.Id}", $"/api/crm/contacts/{hiddenContact.Id}", $"/api/crm/contacts/{Guid.NewGuid()}"),
                     ($"/api/crm/contacts/{seen.Id}/overview", $"/api/crm/contacts/{hiddenContact.Id}/overview", $"/api/crm/contacts/{Guid.NewGuid()}/overview"),
                 })
        {
            Assert.Equal(HttpStatusCode.OK, (await Get(visible, token)).StatusCode);
            var a = await Get(outOfScope, token);
            var b = await Get(missing, token);
            Assert.Equal(HttpStatusCode.NotFound, a.StatusCode);
            Assert.Equal(b.StatusCode, a.StatusCode);
            Assert.Equal(await b.Content.ReadAsStringAsync(), await a.Content.ReadAsStringAsync());
        }
    }

    [Fact] // S-9 routing half · AC-4 — the eight projection routes (aliases included) through the host.
    public async Task Projection_routes_hide_the_invisible_path()
    {
        var mine = _w.Account("A Şişli", _w.Sisli);
        var hidden = _w.Account("C Ankara", _w.Ankara);
        var hiddenContact = _w.Contact("Dr Hidden");
        var hiddenLink = _w.Link(hidden, hiddenContact);
        var hiddenRel = _w.Relate(hidden, mine);
        _w.AssignRep(_w.Sisli);
        var token = Token(VisibilityWorld.Rep, "crm.account-contact.read", "crm.account-relationship.read");

        foreach (var (outOfScope, missing) in new[]
                 {
                     ($"/api/crm/accounts/{hidden.Id}/contacts", $"/api/crm/accounts/{Guid.NewGuid()}/contacts"),
                     ($"/api/crm/accounts/{hidden.Id}/related-contacts", $"/api/crm/accounts/{Guid.NewGuid()}/related-contacts"),
                     ($"/api/crm/accounts/{hidden.Id}/contacts/{hiddenLink.Id}", $"/api/crm/accounts/{mine.Id}/contacts/{Guid.NewGuid()}"),
                     ($"/api/crm/contacts/{hiddenContact.Id}/accounts", $"/api/crm/contacts/{Guid.NewGuid()}/accounts"),
                     ($"/api/crm/contacts/{hiddenContact.Id}/linked-accounts", $"/api/crm/contacts/{Guid.NewGuid()}/linked-accounts"),
                     ($"/api/crm/accounts/{hidden.Id}/relationships", $"/api/crm/accounts/{Guid.NewGuid()}/relationships"),
                     ($"/api/crm/accounts/{hidden.Id}/related-accounts", $"/api/crm/accounts/{Guid.NewGuid()}/related-accounts"),
                     ($"/api/crm/accounts/{hidden.Id}/relationships/{hiddenRel.Id}", $"/api/crm/accounts/{mine.Id}/relationships/{Guid.NewGuid()}"),
                 })
        {
            var a = await Get(outOfScope, token);
            var b = await Get(missing, token);
            Assert.True(a.StatusCode == HttpStatusCode.NotFound, outOfScope);
            Assert.Equal(await b.Content.ReadAsStringAsync(), await a.Content.ReadAsStringAsync());
        }
    }

    [Fact] // S-15 · AC-12
    public async Task List_body_carries_visibility_additively()
    {
        var mine = _w.Account("A Şişli", _w.Sisli);
        _w.Account("C Ankara", _w.Ankara);
        _w.Link(mine, _w.Contact("Dr Seen"));
        _w.AssignRep(_w.Sisli);
        var token = Token(VisibilityWorld.Rep, "crm.account.read", "crm.contact.read");

        foreach (var url in new[] { "/api/crm/accounts?page=1&pageSize=25", "/api/crm/contacts?page=1&pageSize=25" })
        {
            var response = await Get(url, token);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            var data = doc.RootElement.GetProperty("data");
            Assert.Equal(
                new[] { "items", "total", "page", "pageSize", "unfilteredTotal", "visibility" },
                data.EnumerateObject().Select(p => p.Name));
            Assert.Equal(1, data.GetProperty("items").GetArrayLength());
            Assert.Equal(1, data.GetProperty("unfilteredTotal").GetInt64());
            var visibility = data.GetProperty("visibility");
            Assert.Equal(new[] { "territoryStatus", "companyScope", "countries" }, visibility.EnumerateObject().Select(p => p.Name));
            Assert.Equal("assigned", visibility.GetProperty("territoryStatus").GetString());
            Assert.Equal("none", visibility.GetProperty("companyScope").GetString());
            Assert.Equal(0, visibility.GetProperty("countries").GetArrayLength());
        }
    }

    [Fact] // S-16 handler half · AC-13 — the service-to-service routes are never row-scoped.
    public async Task Service_routes_ignore_row_visibility()
    {
        var hidden = _w.Account("Servis Hesabı Ankara", _w.Ankara);
        // the caller has NO territory at all: every CRM screen would hide this account from them.
        var lookupToken = Token("service-caller", "crm.account.lookup-validation");
        var shipToToken = Token("service-caller", "crm.account-ship-to.read");

        Assert.Equal(HttpStatusCode.OK, (await Get($"/api/crm/accounts/{hidden.Id}/lookup-validation", lookupToken)).StatusCode);
        var lookup = await Get($"/api/crm/accounts/lookup?search={Uri.EscapeDataString("Servis Hesabı")}", lookupToken);
        Assert.Equal(HttpStatusCode.OK, lookup.StatusCode);
        Assert.Contains(hidden.Id.ToString(), await lookup.Content.ReadAsStringAsync(), StringComparison.OrdinalIgnoreCase);
        Assert.Equal(HttpStatusCode.OK, (await Get($"/api/crm/accounts/{hidden.Id}/ship-to", shipToToken)).StatusCode);

        // ... while the screen route hides it for the same caller.
        Assert.Equal(HttpStatusCode.NotFound, (await Get($"/api/crm/accounts/{hidden.Id}", Token("service-caller", "crm.account.read"))).StatusCode);
    }

    // ───────────────────────────── S-39 ─────────────────────────────

    private const string AccountKey = "crm.account.read-all";
    private const string ContactKey = "crm.contact.read-all";

    private static readonly string[] Projections =
    {
        "accounts/{id}/contacts", "accounts/{id}/related-contacts", "accounts/{id}/contacts/{linkId}", "contacts/{id}/accounts",
        "contacts/{id}/linked-accounts", "accounts/{id}/relationships", "accounts/{id}/related-accounts",
        "accounts/{id}/relationships/{relationshipId}",
    };

    public static TheoryData<string, bool> AllRoutes()
    {
        var data = new TheoryData<string, bool>();
        foreach (var route in Projections.Append("accounts/related").Append("contacts/search"))
        {
            data.Add(route, true);
            data.Add(route, false);
        }

        return data;
    }

    [Theory] // S-39 · AC-22 — both keys, could not ask: every projection, accounts/related and contacts/search are 503 for
             // an existing and a missing path id alike (the scope comes before the path record).
    [MemberData(nameof(AllRoutes))]
    public async Task Company_unavailable_projection_and_search_is_503(string route, bool existing)
        => await Assert503(route, existing, AccountKey, ContactKey);

    public static TheoryData<string, string, bool> SingleKeyRoutes()
    {
        var data = new TheoryData<string, string, bool>();
        // only the contact key: the projections and accounts/related (tur 4 F-3)
        foreach (var route in Projections.Append("accounts/related"))
        {
            data.Add(ContactKey, route, true);
            data.Add(ContactKey, route, false);
        }

        // only the account key: contacts/search (tur 4 F-3) and the five contact-side projections (CT's mandatory addition)
        data.Add(AccountKey, "contacts/search", true);
        data.Add(AccountKey, "contacts/search", false);
        foreach (var route in new[]
                 {
                     "contacts/{id}/accounts", "contacts/{id}/linked-accounts", "accounts/{id}/contacts",
                     "accounts/{id}/related-contacts", "accounts/{id}/contacts/{linkId}"
                 })
        {
            data.Add(AccountKey, route, true);
            data.Add(AccountKey, route, false);
        }

        return data;
    }

    [Theory] // S-39 (tur 4 F-3) + mandatory addition · AC-22 — ONE read-all key, could not ask ⇒ 503 on the other list's
             // routes too, never 200 / 404 / the territory part alone.
    [MemberData(nameof(SingleKeyRoutes))]
    public async Task Single_read_all_key_unavailable_projection_and_search_is_503(string key, string route, bool existing)
        => await Assert503(route, existing, key);

    private async Task Assert503(string route, bool existing, params string[] keys)
    {
        var mine = _w.Account("A Şişli", _w.Sisli);
        var other = _w.Account("A2 Şişli", _w.Sisli);
        var seen = _w.Contact("Dr Seen");
        var link = _w.Link(mine, seen);
        var rel = _w.Relate(mine, other);
        _w.AssignRep(_w.Sisli); // a territory the 503 must NOT fall back to
        _w.Companies.Answer = Features.Account.Visibility.CompanyCountries.Unavailable;
        var token = Token(VisibilityWorld.Rep, keys.Concat(new[]
        {
            "crm.account.read", "crm.contact.read", "crm.account-contact.read", "crm.account-relationship.read"
        }).ToArray());

        var account = existing ? mine.Id : Guid.NewGuid();
        var contact = existing ? seen.Id : Guid.NewGuid();
        var url = "/api/crm/" + route
            .Replace("accounts/{id}", "accounts/" + account)
            .Replace("contacts/{id}", "contacts/" + contact)
            .Replace("{linkId}", (existing ? link.Id : Guid.NewGuid()).ToString())
            .Replace("{relationshipId}", (existing ? rel.Id : Guid.NewGuid()).ToString())
            .Replace("accounts/related", "accounts/related?accountIds=" + account)
            .Replace("contacts/search", "contacts/search?search=Dr&limit=10");

        var response = await Get(url, token);

        Assert.True(response.StatusCode == HttpStatusCode.ServiceUnavailable, $"{url} → {(int)response.StatusCode}");
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(JsonValueKind.Null, doc.RootElement.GetProperty("data").ValueKind);
        Assert.Contains(doc.RootElement.GetProperty("errors").EnumerateArray().Select(e => e.GetString()),
            e => e == Features.Account.Visibility.AccountVisibilityErrors.CompanyUnavailable);
    }

    private async Task<HttpResponseMessage> Get(string url, string token)
    {
        using var client = _factory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        request.Headers.Add("X-Tenant-Id", VisibilityWorld.Tenant.ToString());
        return await client.SendAsync(request);
    }

    internal string Token(string? sub, params string[] permissions)
    {
        var claims = new Dictionary<string, object> { ["tenant_id"] = VisibilityWorld.Tenant.ToString() };
        if (sub is not null)
        {
            claims["sub"] = sub;
        }

        if (permissions.Length > 0)
        {
            claims["permission"] = permissions;
        }

        return new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = AccountVisibilityApiFactory.Issuer,
            Audience = AccountVisibilityApiFactory.Audience,
            Claims = claims,
            Expires = DateTime.UtcNow.AddMinutes(10),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(_factory.Secret)), SecurityAlgorithms.HmacSha256)
        });
    }
}

/// <summary>Hosts the real CRM Api with the current test's <see cref="VisibilityWorld"/> stores (settings as process
/// variables while the host is built; a test-owned mongod because the host creates its indexes at registration).</summary>
public sealed class AccountVisibilityApiFactory : WebApplicationFactory<Program>
{
    public const string Issuer = "diten-auth-service";
    public const string Audience = "diten-erp";

    private static readonly object EnvironmentGate = new();
    private readonly DisposableCrmMongod _mongod = new();

    public string Secret { get; } = "crm-account-visibility-tests-only-signing-key-" + Guid.NewGuid().ToString("N");

    internal VisibilityWorld World { get; set; } = new();

    private Dictionary<string, string?> Settings => new(StringComparer.Ordinal)
    {
        ["ASPNETCORE_ENVIRONMENT"] = "Testing",
        ["Mongo__ConnectionString"] = _mongod.ConnectionString,
        ["Mongo__DatabaseName"] = "crm_account_visibility_api_tests",
        ["JwtSettings__Secret"] = Secret,
        ["JwtSettings__Issuer"] = Issuer,
        ["JwtSettings__Audience"] = Audience,
        ["CentralAudit__DispatcherEnabled"] = "false",
        ["PlatformRegistration__BaseUrl"] = string.Empty,
        ["PlatformRegistration__InternalApiKey"] = string.Empty
    };

    protected override IHost CreateHost(IHostBuilder builder)
    {
        lock (EnvironmentGate)
        {
            var settings = Settings;
            var previous = settings.Keys.ToDictionary(k => k, Environment.GetEnvironmentVariable);
            foreach (var (key, value) in settings)
            {
                Environment.SetEnvironmentVariable(key, value);
            }

            try
            {
                return base.CreateHost(builder);
            }
            finally
            {
                foreach (var (key, value) in previous)
                {
                    Environment.SetEnvironmentVariable(key, value);
                }
            }
        }
    }

    protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            services.AddScoped<IAccountRepository>(_ => World.Accounts);
            services.AddScoped<IContactRepository>(_ => World.Contacts);
            services.AddScoped<IAccountContactLinkRepository>(_ => World.Links);
            services.AddScoped<IAccountRelationshipRepository>(_ => World.Relationships);
            services.AddScoped<IAccountTerritoryAssignmentRepository>(_ => World.AccountAssignments);
            services.AddScoped<ITerritoryModelRepository>(_ => World.Models);
            services.AddScoped<ITerritoryNodeRepository>(_ => World.Nodes);
            services.AddScoped<ITerritoryResourceAssignmentRepository>(_ => World.ResourceAssignments);
            services.AddScoped<IAccountExternalReferenceRepository>(_ => new NoAccountRefs());
            services.AddScoped<IAccountAttributeValueRepository>(_ => new NoAttributes());
            services.AddScoped<IContactExternalReferenceRepository>(_ => new NoContactRefs());
            services.AddScoped<Features.Account.Visibility.ICompanyCountryReader>(_ => World.Companies);
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            _mongod.Dispose();
        }
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        _mongod.Dispose();
    }
}
