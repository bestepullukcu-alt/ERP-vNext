using ClosedXML.Excel;
using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Features.Account.Visibility;
using Diten.CrmService.Application.Features.ImportExport;
using Diten.CrmService.Application.Features.ImportExport.Handlers;
using Diten.CrmService.Application.Features.ImportExport.Xlsx;
using Diten.CrmService.Application.Tests.Territory;
using Xunit;

namespace Diten.CrmService.Application.Tests.RowVisibility;

/// <summary>
/// MOD-0149-FU02 §3.2 / AC-29 (OD-10) — the five exports carry only the caller's visible rows, measured on the PRODUCTION
/// handlers with the REAL resolver: <c>contacts/export</c> (CSV and xlsx with links + accounts sheet),
/// <c>contacts/import-template?format=xlsx&amp;includeAccounts=true</c>, <c>accounts/contact-links/export</c>,
/// <c>accounts/relationships/export</c>. S-31, S-35 (export half), S-37 · AC-21, AC-29, AC-38.
/// </summary>
public sealed class AccountVisibilityExportTests
{
    public static readonly string[] Exports = { "contacts-csv", "contacts-xlsx", "template-xlsx", "links-csv", "relationships-csv" };

    [Fact] // S-31 · AC-29 — the rep: territory rows only, in every export.
    public async Task Rep_exports_only_visible_rows()
    {
        var b = new Bench();
        b.W.AssignRep(b.W.Sisli);
        var v = b.Visibility();

        var contacts = await b.ContactsCsv(v);
        Assert.Contains("Dr Visible", contacts);
        Assert.DoesNotContain("Dr Invisible", contacts);
        Assert.DoesNotContain("Dr Orphan", contacts);

        var workbook = await b.ContactsXlsx(v);
        Assert.Contains("Dr Visible", workbook);
        Assert.Contains(b.A.Id.ToString(), workbook);
        Assert.DoesNotContain("Dr Invisible", workbook);
        Assert.DoesNotContain(b.U.Id.ToString(), workbook);
        Assert.DoesNotContain("U Ankara", workbook);

        var template = await b.TemplateXlsx(v);
        Assert.Contains("A Şişli", template);
        Assert.DoesNotContain("U Ankara", template);

        var links = await b.LinksCsv(v);
        Assert.Contains(b.CA.Id.ToString(), links);
        Assert.Contains(b.Both.Id.ToString(), links); // its A link leaves, its U link does not (next line)
        Assert.DoesNotContain(b.CU.Id.ToString(), links);
        Assert.DoesNotContain(b.U.Id.ToString(), links);

        var relationships = await b.RelationshipsCsv(v);
        Assert.Contains(b.A2.Id.ToString(), relationships);
        Assert.DoesNotContain(b.U.Id.ToString(), relationships); // U → A: the source is invisible ⇒ no row
        Assert.DoesNotContain(b.U2.Id.ToString(), relationships); // A → U2: the target is invisible ⇒ no row
    }

    [Fact] // S-31 · AC-29 — the unassigned rep: header rows only.
    public async Task Unassigned_rep_exports_header_only()
    {
        var b = new Bench();
        var v = b.Visibility();

        Assert.Single(Lines(await b.ContactsCsv(v)));
        Assert.Single(Lines(await b.LinksCsv(v)));
        Assert.Single(Lines(await b.RelationshipsCsv(v)));
        var workbook = await b.ContactsXlsx(v);
        Assert.DoesNotContain("Dr ", workbook);
        Assert.DoesNotContain("Şişli", workbook);
        Assert.DoesNotContain("Şişli", await b.TemplateXlsx(v));
    }

    [Fact] // S-31 · AC-29 — a resolved read-all holder: the company countries (and unrecognized ones), not the tenant.
    public async Task Read_all_exports_company_country_rows()
    {
        var b = new Bench();
        var baku = b.W.Account("Baku", country: "AZ");
        var drBaku = b.W.Contact("Dr Baku");
        b.W.Link(baku, drBaku);
        b.W.Companies.Resolve("AZ");
        var both = new[] { AccountVisibilityPermissions.AccountReadAll, AccountVisibilityPermissions.ContactReadAll };

        var contacts = await b.ContactsCsv(b.Visibility(both));
        Assert.Contains("Dr Baku", contacts);
        Assert.DoesNotContain("Dr Visible", contacts); // TR, outside the company and no territory

        var template = await b.TemplateXlsx(b.Visibility(both));
        Assert.Contains("Baku", template);
        Assert.DoesNotContain("A Şişli", template);

        var links = await b.LinksCsv(b.Visibility(both));
        Assert.Contains(drBaku.Id.ToString(), links);
        Assert.DoesNotContain(b.CA.Id.ToString(), links);
    }

    [Fact] // S-35 export half · AC-21 — a tenant-wide contact read-all exports orphans too.
    public async Task Tenant_wide_contact_export_includes_orphans()
    {
        var b = new Bench();
        b.W.Companies.Answer = CompanyCountries.NoCompany;

        var contacts = await b.ContactsCsv(b.Visibility(AccountVisibilityPermissions.ContactReadAll));

        Assert.Contains("Dr Orphan", contacts);
        Assert.Contains("Dr Invisible", contacts);
        Assert.Contains("Dr Visible", contacts);
    }

    public static TheoryData<string, string> UnavailableRows()
    {
        var data = new TheoryData<string, string>();
        foreach (var key in new[] { AccountVisibilityPermissions.AccountReadAll, AccountVisibilityPermissions.ContactReadAll })
        foreach (var export in Exports)
        {
            data.Add(key, export);
        }

        return data;
    }

    [Theory] // S-37 · AC-38 (+ single key) — could not ask ⇒ 503, no file body, no export audit.
    [MemberData(nameof(UnavailableRows))]
    public async Task Company_unavailable_export_is_503(string key, string export)
    {
        var b = new Bench();
        b.W.AssignRep(b.W.Sisli); // a territory the 503 must not fall back to
        b.W.Companies.Answer = CompanyCountries.Unavailable;

        var (status, errors, hasBody) = await b.Raw(export, b.Visibility(key));

        Assert.Equal(503, status);
        Assert.False(hasBody);
        Assert.Equal(new[] { AccountVisibilityErrors.CompanyUnavailableMessage, AccountVisibilityErrors.CompanyUnavailable }, errors);
        Assert.Equal(0, b.Audit.Count);
    }

    [Theory] // AC-38 last sentence — a rep's export never asks Platform / MDM.
    [MemberData(nameof(ExportRows))]
    public async Task Rep_export_never_asks_platform_or_mdm(string export)
    {
        var b = new Bench();
        b.W.AssignRep(b.W.Sisli);
        b.W.Companies.Answer = CompanyCountries.Unavailable;

        var (status, _, hasBody) = await b.Raw(export, b.Visibility());

        Assert.Equal(200, status);
        Assert.True(hasBody);
        Assert.Equal(0, b.W.Companies.Calls);
    }

    public static TheoryData<string> ExportRows()
    {
        var data = new TheoryData<string>();
        foreach (var e in Exports) data.Add(e);
        return data;
    }

    private static string[] Lines(string csv) => csv.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    private sealed class Bench
    {
        public VisibilityWorld W { get; } = new();
        public AccountVisibilityWriteTests.CountingContactAudit Audit { get; } = new();
        public Domain.Entities.Account A { get; }
        public Domain.Entities.Account A2 { get; }
        public Domain.Entities.Account U { get; }

        /// <summary>Invisible, and only ever the TARGET of a relationship (S-31 relationships half, the other direction).</summary>
        public Domain.Entities.Account U2 { get; }
        public Domain.Entities.Contact CA { get; }
        public Domain.Entities.Contact CU { get; }

        /// <summary>Visible through A, also linked to the invisible U: the U link must never leave (S-31 links half).</summary>
        public Domain.Entities.Contact Both { get; }
        public Domain.Entities.AccountRelationship RelA { get; }

        public Bench()
        {
            A = W.Account("A Şişli", W.Sisli);
            A2 = W.Account("A2 Şişli", W.Sisli);
            U = W.Account("U Ankara", W.Ankara);
            U2 = W.Account("U2 Ankara", W.Ankara);
            CA = W.Contact("Dr Visible");
            CU = W.Contact("Dr Invisible");
            W.Contact("Dr Orphan");
            W.Link(A, CA);
            W.Link(U, CU);
            Both = W.Contact("Dr Both");
            W.Link(A, Both);
            W.Link(U, Both);
            RelA = W.Relate(A, A2);
            W.Relate(U, A);
            W.Relate(A, U2);
        }

        public AccountVisibility Visibility(params string[] permissions) => W.Visibility(VisibilityWorld.Rep, permissions);

        public async Task<string> ContactsCsv(IAccountVisibility v) => (await ContactsCsvRaw(v)).Data!;

        public async Task<string> LinksCsv(IAccountVisibility v) => (await LinksCsvRaw(v)).Data!;

        public async Task<string> RelationshipsCsv(IAccountVisibility v) => (await RelationshipsCsvRaw(v)).Data!;

        public async Task<string> ContactsXlsx(IAccountVisibility v) => Text((await ContactsXlsxRaw(v)).Data!);

        public async Task<string> TemplateXlsx(IAccountVisibility v) => Text((await TemplateXlsxRaw(v)).Data!);

        public async Task<(int Status, IReadOnlyList<string>? Errors, bool HasBody)> Raw(string export, IAccountVisibility v)
        {
            static (int, IReadOnlyList<string>?, bool) Of<T>(Response<T> r, Func<T, bool> body)
                => (r.StatusCode, r.Errors, r.Data is { } d && body(d));

            return export switch
            {
                "contacts-csv" => Of(await ContactsCsvRaw(v), s => s.Length > 0),
                "contacts-xlsx" => Of(await ContactsXlsxRaw(v), f => f.Content.Length > 0),
                "template-xlsx" => Of(await TemplateXlsxRaw(v), f => f.Content.Length > 0),
                "links-csv" => Of(await LinksCsvRaw(v), s => s.Length > 0),
                "relationships-csv" => Of(await RelationshipsCsvRaw(v), s => s.Length > 0),
                _ => throw new ArgumentOutOfRangeException(nameof(export), export, null),
            };
        }

        private Task<Response<string>> ContactsCsvRaw(IAccountVisibility v)
            => new ExportContactsHandler(VisibilityWorld.Ctx(), W.Contacts, Audit, v).Handle(new ExportContactsQuery(), default);

        private Task<Response<string>> LinksCsvRaw(IAccountVisibility v)
            => new ExportAccountContactsHandler(VisibilityWorld.Ctx(), W.Links, Audit, v).Handle(new ExportAccountContactsQuery(), default);

        private Task<Response<string>> RelationshipsCsvRaw(IAccountVisibility v)
            => new ExportAccountRelationshipsHandler(VisibilityWorld.Ctx(), W.Relationships, Audit, v)
                .Handle(new ExportAccountRelationshipsQuery(), default);

        private Task<Response<ExportFileDto>> ContactsXlsxRaw(IAccountVisibility v)
            => new ExportContactsWorkbookHandler(VisibilityWorld.Ctx(), W.Contacts, new NoContactRefs(), W.Links, W.Accounts,
                    new FakeCatalogReader(), Audit, v)
                .Handle(new ExportContactsWorkbookQuery(new ContactWorkbookOptions(IncludeLinks: true, IncludeAccountsSheet: true)), default);

        private Task<Response<ExportFileDto>> TemplateXlsxRaw(IAccountVisibility v)
            => new BuildContactTemplateWorkbookHandler(VisibilityWorld.Ctx(), new FakeCatalogReader(), W.Accounts, Audit, v)
                .Handle(new BuildContactTemplateWorkbookQuery(IncludeAccountsSheet: true), default);

        /// <summary>Every cell of every sheet except the instructions, as one text.</summary>
        private static string Text(ExportFileDto file)
        {
            using var wb = new XLWorkbook(new MemoryStream(file.Content));
            return string.Join("\n", wb.Worksheets
                .Where(s => !s.Name.Contains("Instruction", StringComparison.OrdinalIgnoreCase))
                .SelectMany(s => s.CellsUsed())
                .Select(c => c.GetString()));
        }
    }
}
