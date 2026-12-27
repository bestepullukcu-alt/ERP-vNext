using System.Net;
using System.Text;
using System.Text.Json;
using Diten.CrmService.Application.Features.Account.Visibility;
using Diten.CrmService.Application.Features.VisitEvidence;
using Diten.CrmService.Infrastructure.AccountVisibility;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Diten.CrmService.Application.Tests.RowVisibility;

/// <summary>
/// MOD-0149-FU02 §3.5 — the company part of the scope: the REAL <see cref="MdmCompanyCountryReader"/> over a fake Platform
/// seat reader and a fake MDM HTTP handler (both count their calls), feeding the REAL resolver and the production
/// handlers (S-12, S-20, S-21, S-23, S-24, S-26, S-27).
/// </summary>
public sealed class CompanyCountryScopeTests
{
    private const string AccountKey = AccountVisibilityPermissions.AccountReadAll;
    private const string ContactKey = AccountVisibilityPermissions.ContactReadAll;

    private static readonly Guid Root = Guid.Parse("10000000-0000-4000-8000-000000000001");
    private static readonly Guid Child = Guid.Parse("10000000-0000-4000-8000-000000000002");
    private static readonly Guid Grandchild = Guid.Parse("10000000-0000-4000-8000-000000000003");
    private static readonly Guid Sibling = Guid.Parse("10000000-0000-4000-8000-000000000004");
    private static readonly Guid Parent = Guid.Parse("10000000-0000-4000-8000-000000000005");

    // ───────────────────────────── S-12 ─────────────────────────────

    public static TheoryData<string> Failures => new() { "platform-unavailable", "mdm-500", "mdm-403", "mdm-timeout", "mdm-unparseable" };

    [Theory] // S-12 · AC-22 — five ways of "could not ask": 503, never tenant-wide, never the territory part alone.
    [MemberData(nameof(Failures))]
    public async Task Unavailable_is_503_never_tenant_wide(string failure)
    {
        var w = new VisibilityWorld();
        var mine = w.Account("A Şişli", w.Sisli, country: "TR");
        w.Account("B AZ", country: "AZ");
        w.AssignRep(w.Sisli);
        var seats = new FakeSeats { Available = failure != "platform-unavailable", LegalEntityId = Root };
        var mdm = failure switch
        {
            "mdm-500" => FakeMdm.Status(HttpStatusCode.InternalServerError),
            "mdm-403" => FakeMdm.Status(HttpStatusCode.Forbidden),
            "mdm-timeout" => FakeMdm.Throws(new TaskCanceledException("timeout")),
            "mdm-unparseable" => FakeMdm.Body("{\"data\": {\"not\": \"a list\"}}"),
            _ => FakeMdm.Tree((Root, null, "AZ")),
        };
        var reader = Reader(seats, mdm);

        Assert.Equal(CompanyCountryOutcome.Unavailable, (await reader.ReadAsync(Guid.Parse(VisibilityWorld.Rep), default)).Outcome);

        var v = w.VisibilityWith(reader, VisibilityWorld.Rep, AccountKey);
        var list = await w.AccountList(v);
        Assert.Equal(503, list.StatusCode);
        Assert.Null(list.Data);
        Assert.Equal(new[] { AccountVisibilityErrors.CompanyUnavailableMessage, AccountVisibilityErrors.CompanyUnavailable }, list.Errors);
        Assert.Equal(503, (await w.AccountDetail(w.VisibilityWith(reader, VisibilityWorld.Rep, AccountKey), mine.Id)).StatusCode);
    }

    public static TheoryData<string, string> SingleKeySurfaces => new()
    {
        { AccountKey, "account-list" }, { AccountKey, "account-detail" }, { AccountKey, "contact-list" }, { AccountKey, "contact-detail" },
        { ContactKey, "account-list" }, { ContactKey, "account-detail" }, { ContactKey, "contact-list" }, { ContactKey, "contact-detail" },
    };

    [Theory] // S-12 (tur 3 F-4) · AC-22 — one key, could not ask ⇒ 503 on BOTH lists (existing and missing ids alike).
    [MemberData(nameof(SingleKeySurfaces))]
    public async Task Single_read_all_key_unavailable_is_503_on_both_lists(string key, string surface)
    {
        var w = new VisibilityWorld();
        var mine = w.Account("A Şişli", w.Sisli);
        var seen = w.Contact("Dr Seen");
        w.Link(mine, seen);
        w.AssignRep(w.Sisli);
        w.Companies.Answer = CompanyCountries.Unavailable;

        IReadOnlyList<int> codes = surface switch
        {
            "account-list" => new[] { (await w.AccountList(w.Visibility(VisibilityWorld.Rep, key))).StatusCode },
            "account-detail" => new[]
            {
                (await w.AccountDetail(w.Visibility(VisibilityWorld.Rep, key), mine.Id)).StatusCode,
                (await w.AccountDetail(w.Visibility(VisibilityWorld.Rep, key), Guid.NewGuid())).StatusCode
            },
            "contact-list" => new[] { (await w.ContactList(w.Visibility(VisibilityWorld.Rep, key))).StatusCode },
            _ => new[]
            {
                (await w.ContactDetail(w.Visibility(VisibilityWorld.Rep, key), seen.Id)).StatusCode,
                (await w.ContactDetail(w.Visibility(VisibilityWorld.Rep, key), Guid.NewGuid())).StatusCode
            },
        };

        Assert.All(codes, c => Assert.Equal(503, c));
    }

    // ───────────────────────────── S-20 / S-21 / S-23 / S-26 ─────────────────────────────

    [Fact] // S-20 · AC-17, AC-24
    public async Task Read_all_is_company_countries_not_tenant()
    {
        var w = new VisibilityWorld();
        var upper = w.Account("AZ upper", country: "AZ");
        var lower = w.Account("AZ lower", country: "az");
        w.Account("TR", country: "TR");
        w.Account("UZ", country: "UZ");
        w.Companies.Resolve("AZ");

        var page = (await w.AccountList(w.Visibility(VisibilityWorld.Rep, AccountKey))).Data!;

        Assert.Equal(new[] { upper.Id, lower.Id }.OrderBy(x => x), page.Items.Select(i => i.Id).OrderBy(x => x));
        Assert.Equal(2, page.UnfilteredTotal);
        Assert.Equal(CompanyScopes.Resolved, page.Visibility!.CompanyScope);
        Assert.Equal(new[] { "AZ" }, page.Visibility.Countries);
        Assert.Equal(VisibilityTerritoryStatuses.Unassigned, page.Visibility.TerritoryStatus);
    }

    [Fact] // S-21 · AC-17, AC-18 — the seat's legal entity + EVERY descendant; never its parent or a sibling.
    public async Task Descendant_companies_add_their_countries()
    {
        var reader = Reader(new FakeSeats { LegalEntityId = Root }, FakeMdm.Tree(
            (Parent, null, "KZ"), (Root, Parent, "AZ"), (Child, Root, "tr"), (Grandchild, Child, " ge "), (Sibling, Parent, "UZ")));

        var answer = await reader.ReadAsync(Guid.Parse(VisibilityWorld.Rep), default);

        Assert.Equal(CompanyCountryOutcome.Resolved, answer.Outcome);
        Assert.Equal(new[] { "AZ", "GE", "TR" }, answer.Countries);

        var w = new VisibilityWorld();
        var ge = w.Account("Georgia", country: "GE");
        w.Account("Kazakhstan", country: "KZ");
        w.Account("Uzbekistan", country: "UZ");
        var page = (await w.AccountList(w.VisibilityWith(reader, VisibilityWorld.Rep, AccountKey))).Data!;
        Assert.Equal(new[] { ge.Id }, page.Items.Select(i => i.Id));
    }

    [Fact] // S-23 · AC-20
    public async Task Read_all_and_territory_union()
    {
        var w = new VisibilityWorld();
        var territoryUz = w.Account("Şişli UZ", w.Sisli, country: "UZ");
        var companyAz = w.Account("Baku", country: "AZ");
        w.Account("Tashkent", country: "UZ");
        w.AssignRep(w.Sisli);
        w.Companies.Resolve("AZ");

        var page = (await w.AccountList(w.Visibility(VisibilityWorld.Rep, AccountKey))).Data!;

        Assert.Equal(new[] { territoryUz.Id, companyAz.Id }.OrderBy(x => x), page.Items.Select(i => i.Id).OrderBy(x => x));
        Assert.Equal(VisibilityTerritoryStatuses.Assigned, page.Visibility!.TerritoryStatus);
        Assert.Equal(200, (await w.AccountDetail(w.Visibility(VisibilityWorld.Rep, AccountKey), territoryUz.Id)).StatusCode);
        Assert.Equal(200, (await w.AccountDetail(w.Visibility(VisibilityWorld.Rep, AccountKey), companyAz.Id)).StatusCode);
    }

    [Fact] // S-26 · AC-24
    public async Task Read_all_detail_outside_company_is_404()
    {
        var w = new VisibilityWorld();
        var az = w.Account("Baku", country: "AZ");
        var tr = w.Account("İstanbul", country: "TR");
        w.Companies.Resolve("AZ");
        var v = w.Visibility(VisibilityWorld.Rep, AccountKey);

        Assert.Equal(200, (await w.AccountDetail(v, az.Id)).StatusCode);
        var outside = await w.AccountDetail(v, tr.Id);
        var missing = await w.AccountDetail(v, Guid.NewGuid());
        Assert.Equal(404, outside.StatusCode);
        Assert.Equal(missing.Errors, outside.Errors);
    }

    // ───────────────────────────── S-24 ─────────────────────────────

    public static TheoryData<string> NoRecords => new() { "no-seat", "seat-without-legal-entity", "legal-entity-not-in-mdm", "no-valid-country" };

    [Theory] // S-24 · AC-21 (OD-1) — "no record" ⇒ tenant-wide for the held key's list only; never for the other list, never
             // for a caller without read-all.
    [MemberData(nameof(NoRecords))]
    public async Task No_company_is_tenant_wide_per_key(string row)
    {
        var seats = row switch
        {
            "no-seat" => new FakeSeats { HasSeat = false },
            "seat-without-legal-entity" => new FakeSeats { LegalEntityId = null },
            _ => new FakeSeats { LegalEntityId = Root },
        };
        var mdm = row switch
        {
            "legal-entity-not-in-mdm" => FakeMdm.Tree((Sibling, null, "AZ")),
            "no-valid-country" => FakeMdm.Tree((Root, null, "other"), (Child, Root, "AZE")),
            _ => FakeMdm.Tree((Root, null, "AZ")),
        };
        var reader = Reader(seats, mdm);
        Assert.Equal(CompanyCountryOutcome.NoCompany, (await reader.ReadAsync(Guid.Parse(VisibilityWorld.Rep), default)).Outcome);

        var w = new VisibilityWorld();
        var territory = w.Account("Şişli", w.Sisli, country: "TR");
        var tr = w.Account("Ankara", country: "TR");
        var uz = w.Account("Tashkent", country: "UZ");
        var orphanCountry = w.Account("Nowhere", country: null);
        var linked = w.Contact("Dr Territory");
        var elsewhere = w.Contact("Dr Elsewhere");
        w.Link(territory, linked);
        w.Link(uz, elsewhere);
        w.AssignRep(w.Sisli);

        // the account key holder: the WHOLE tenant on the account list (pre-FU02 rows) ...
        var accounts = (await w.AccountList(w.VisibilityWith(reader, VisibilityWorld.Rep, AccountKey))).Data!;
        Assert.Equal(new[] { territory.Id, tr.Id, uz.Id, orphanCountry.Id }.OrderBy(x => x), accounts.Items.Select(i => i.Id).OrderBy(x => x));
        Assert.Equal(4, accounts.UnfilteredTotal);
        Assert.Equal(CompanyScopes.TenantWide, accounts.Visibility!.CompanyScope);

        // ... but NOT on the contact list (no contact key): territory only, company scope none.
        var contacts = (await w.ContactList(w.VisibilityWith(reader, VisibilityWorld.Rep, AccountKey))).Data!;
        Assert.Equal(new[] { linked.Id }, contacts.Items.Select(i => i.Id));
        Assert.Equal(CompanyScopes.None, contacts.Visibility!.CompanyScope);

        // and a caller without read-all keeps the territory only (the port is not even asked).
        var rep = (await w.AccountList(w.VisibilityWith(reader, VisibilityWorld.Rep))).Data!;
        Assert.Equal(new[] { territory.Id }, rep.Items.Select(i => i.Id));
    }

    // ───────────────────────────── S-27 ─────────────────────────────

    [Fact] // S-27 · AC-25 — a parent cycle in MDM ends (time-boxed).
    public async Task Parent_cycle_terminates()
    {
        var nodes = new[]
        {
            new CompanyCountries.LegalEntityNode(Root, Grandchild, "AZ"),
            new CompanyCountries.LegalEntityNode(Child, Root, "TR"),
            new CompanyCountries.LegalEntityNode(Grandchild, Child, "GE"),
        };

        // a dedicated thread (not the pool: a busy full run must not starve the time box)
        CompanyCountries? walked = null;
        var walk = new Thread(() => walked = CompanyCountries.FromTree(Root, nodes)) { IsBackground = true };
        walk.Start();
        Assert.True(walk.Join(TimeSpan.FromSeconds(5)), "the tree walk did not end on a parent cycle");
        Assert.Equal(new[] { "AZ", "GE", "TR" }, walked!.Countries);

        var reader = Reader(new FakeSeats { LegalEntityId = Root }, FakeMdm.Tree((Root, Grandchild, "AZ"), (Child, Root, "TR"), (Grandchild, Child, "GE")));
        // the fake MDM answers synchronously, so the whole read runs on this thread; a cycle would hang the walk above first
        Assert.Equal(CompanyCountryOutcome.Resolved, (await reader.ReadAsync(Guid.Parse(VisibilityWorld.Rep), default)).Outcome);
    }

    [Fact] // §3.5 — the reader asks Platform and MDM once each, with the caller's own id.
    public async Task Reader_asks_the_callers_own_seat_then_mdm_once()
    {
        var seats = new FakeSeats { LegalEntityId = Root };
        var mdm = FakeMdm.Tree((Root, null, "AZ"));
        var caller = Guid.Parse(VisibilityWorld.Rep);

        await Reader(seats, mdm).ReadAsync(caller, default);

        Assert.Equal(new[] { caller.ToString("D") }, seats.Asked);
        Assert.Equal(1, mdm.Calls);
        Assert.Equal("/api/legal-entities", mdm.LastPath);
    }

    // ───────────────────────────── doubles ─────────────────────────────

    private static MdmCompanyCountryReader Reader(FakeSeats seats, FakeMdm mdm)
        => new(new HttpClient(mdm) { BaseAddress = new Uri("http://gateway.test/") }, new ConfigurationBuilder().Build(),
            new HttpContextAccessor(), VisibilityWorld.Ctx(), seats, NullLogger<MdmCompanyCountryReader>.Instance);

    private sealed class FakeSeats : IOrganizationSeatReader
    {
        public bool Available { get; init; } = true;
        public bool HasSeat { get; init; } = true;
        public Guid? LegalEntityId { get; init; }
        public List<string> Asked { get; } = new();

        public Task<OrganizationSeatResult> GetAsync(string userId, CancellationToken cancellationToken)
        {
            Asked.Add(userId);
            if (!Available) return Task.FromResult(new OrganizationSeatResult(false, null));
            return Task.FromResult(new OrganizationSeatResult(true, HasSeat
                ? new OrganizationSeat(Guid.NewGuid(), "POS", Guid.NewGuid(), "OU", LegalEntityId, DateTimeOffset.UtcNow.AddYears(-1))
                : null));
        }

        public Task<OrganizationSeatBulkResult> LookupAsync(IReadOnlyCollection<string> userIds, CancellationToken cancellationToken)
            => throw new NotSupportedException();
    }

    private sealed class FakeMdm : HttpMessageHandler
    {
        private readonly Func<HttpResponseMessage> _answer;

        private FakeMdm(Func<HttpResponseMessage> answer) => _answer = answer;

        public int Calls { get; private set; }
        public string? LastPath { get; private set; }

        public static FakeMdm Status(HttpStatusCode status) => new(() => new HttpResponseMessage(status) { Content = new StringContent("{}") });

        public static FakeMdm Throws(Exception ex) => new(() => throw ex);

        public static FakeMdm Body(string json)
            => new(() => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(json, Encoding.UTF8, "application/json") });

        public static FakeMdm Tree(params (Guid Id, Guid? Parent, string? Country)[] rows)
            => Body(JsonSerializer.Serialize(new
            {
                data = rows.Select(r => new { legalEntityId = r.Id, parentLegalEntityId = r.Parent, countryCode = r.Country, operationalStatus = "Active" }),
                statusCode = 200,
                isSuccessful = true
            }));

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Calls++;
            LastPath = request.RequestUri!.AbsolutePath;
            return Task.FromResult(_answer());
        }
    }
}
