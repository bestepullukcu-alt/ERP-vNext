using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Common.ReferenceValidation;
using Diten.CrmService.Application.Features.Account;
using Diten.CrmService.Application.Features.Account.Commands;
using Diten.CrmService.Application.Features.Account.Handlers.CommandHandlers;
using Diten.CrmService.Application.Features.Account.Visibility;
using Diten.CrmService.Application.Features.AccountContact.Commands;
using Diten.CrmService.Application.Features.AccountContact.Handlers;
using Diten.CrmService.Application.Features.AccountRelationship.Commands;
using Diten.CrmService.Application.Features.AccountRelationship.Handlers;
using Diten.CrmService.Application.Features.Contact;
using Diten.CrmService.Application.Features.Contact.Commands;
using Diten.CrmService.Application.Features.Contact.Handlers.CommandHandlers;
using Diten.CrmService.Application.Tests.Territory;
using Diten.CrmService.Domain.Entities;
using Diten.CrmService.Domain.Repositories;
using Xunit;
using AccountEntity = Diten.CrmService.Domain.Entities.Account;

namespace Diten.CrmService.Application.Tests.RowVisibility;

/// <summary>
/// MOD-0149-FU02 §3.3 (K-VIS-6) — the 404 gate of the write commands, measured on the PRODUCTION handlers with the REAL
/// resolver: an invisible path record answers byte-for-byte like a missing one; nothing is written, no audit is published
/// (the central forwarder writes only a successful command); the scope is computed before the record (503 for an existing
/// and a missing id alike). S-28, S-29, S-30, S-37 · AC-26, AC-27, AC-28, AC-30, AC-38.
/// </summary>
public sealed class AccountVisibilityWriteTests
{
    public static readonly string[] Commands =
    {
        "update-account", "delete-account", "link-parent", "unlink-parent", "upsert-attribute", "bulk-delete",
        "link-contact", "update-link", "delete-link", "create-relationship", "update-relationship", "delete-relationship",
        "update-contact", "delete-contact",
    };

    public static TheoryData<string> CommandRows()
    {
        var data = new TheoryData<string>();
        foreach (var c in Commands) data.Add(c);
        return data;
    }

    [Theory] // S-28 · AC-26 — one row per command.
    [MemberData(nameof(CommandRows))]
    public async Task Invisible_path_record_answers_like_a_missing_one_and_changes_nothing(string command)
    {
        var b = new Bench();
        var before = b.Fingerprint();

        var invisible = await b.Run(command, b.Visibility(), invisible: true);
        var missing = await b.Run(command, b.Visibility(), invisible: false);

        Assert.Equal(missing.Status, invisible.Status);
        Assert.Equal(missing.Errors, invisible.Errors);
        Assert.Equal(missing.Data, invisible.Data);
        Assert.Contains(invisible.Status, new[] { 404, 200 }); // bulk delete is 200 / 0 for both
        Assert.Equal(before, b.Fingerprint());
        Assert.Equal(0, b.Writes);
        Assert.Equal(0, b.AccountAudit.Count + b.ContactAudit.Count);
    }

    [Fact] // S-28 (tur 4 F-2) · AC-26 — the visibility gate is BEFORE the version check: 404, never 409.
    public async Task Invisible_account_stale_version_is_404_not_409()
    {
        var b = new Bench();
        var stale = b.U.Version + 7;

        var invisible = await b.UpdateAccount(b.Visibility(), b.U.Id, stale);
        var missing = await b.UpdateAccount(b.Visibility(), Guid.NewGuid(), stale);

        Assert.Equal(404, invisible.StatusCode);
        Assert.Equal(missing.Errors, invisible.Errors);
        Assert.DoesNotContain(AccountErrors.VersionConflict, invisible.Errors ?? Array.Empty<string>());
        Assert.Equal(0, b.Writes);

        // and a VISIBLE account with the same stale version is still the 409 it is today
        Assert.Equal(409, (await b.UpdateAccount(b.Visibility(), b.A.Id, b.A.Version + 7)).StatusCode);
    }

    [Fact] // S-29 · AC-27
    public async Task Bulk_delete_skips_invisible()
    {
        var b = new Bench();

        var result = await b.BulkDelete(b.Visibility(), b.A.Id, b.A2.Id, b.U.Id, Guid.NewGuid());

        Assert.Equal(200, result.StatusCode);
        Assert.Equal(2, result.Data);
        Assert.True(b.A.IsDeleted);
        Assert.True(b.A2.IsDeleted);
        Assert.False(b.U.IsDeleted);
        Assert.Equal(2, b.AccountAudit.Count);
    }

    [Fact] // S-30 · AC-28 (OD-5 / OD-7) — creating is not scoped; the contact in the body is not scoped.
    public async Task Create_and_link_body_are_not_scoped()
    {
        var b = new Bench();

        // an unassigned rep (no territory, no read-all) still creates an account
        var created = await new CreateAccountHandler(VisibilityWorld.Ctx(), b.W.Accounts, new NoAccountRefs(), new FixedCode(),
                new AllValid(), b.AccountAudit)
            .Handle(new CreateAccountCommand("New pharmacy", null, "pharmacy", null, null, "active", "TR", null, null, null, null, null,
                null, null, null, null, null), default);
        Assert.Equal(201, created.StatusCode);

        // linking an INVISIBLE contact to a VISIBLE account is 200 and the contact becomes visible
        Assert.False(await b.CanSeeContact(b.CU.Id));
        var link = await b.LinkContact(b.Visibility(), b.A.Id, b.CU.Id);
        Assert.InRange(link.StatusCode, 200, 201);
        Assert.True(await b.CanSeeContact(b.CU.Id));
    }

    [Fact] // S-28 · AC-30 — a read-all holder edits a company-country account outside the territory: 200, version advances.
    public async Task Read_all_holder_edits_a_company_country_account()
    {
        var b = new Bench();
        var baku = b.W.Account("Baku", country: "AZ");
        b.W.Companies.Resolve("AZ");
        var version = baku.Version;

        var rep = await b.UpdateAccount(b.Visibility(), baku.Id, version);
        Assert.Equal(404, rep.StatusCode);

        var holder = await b.UpdateAccount(b.Visibility(AccountVisibilityPermissions.AccountReadAll), baku.Id, version);
        Assert.Equal(200, holder.StatusCode);
        Assert.Equal(version + 1, baku.Version);
        Assert.Equal(1, b.AccountAudit.Count);
    }

    public static TheoryData<string, string, bool> UnavailableRows()
    {
        var data = new TheoryData<string, string, bool>();
        foreach (var key in new[] { AccountVisibilityPermissions.AccountReadAll, AccountVisibilityPermissions.ContactReadAll })
        foreach (var command in Commands)
        {
            data.Add(key, command, true);
            data.Add(key, command, false);
        }

        return data;
    }

    [Theory] // S-37 · AC-38 (+ tur 3 F-4 / tur 4 F-3 single key) — could not ask ⇒ 503 for an existing and a missing id alike;
             // nothing written, no audit, bulk delete deletes nothing.
    [MemberData(nameof(UnavailableRows))]
    public async Task Company_unavailable_write_is_503(string key, string command, bool existing)
    {
        var b = new Bench();
        b.W.Companies.Answer = CompanyCountries.Unavailable;
        var before = b.Fingerprint();

        // existing ⇒ the VISIBLE (territory) records: the 503 must not fall back to the territory part
        var result = await b.Run(command, b.Visibility(key), invisible: false, existing: existing);

        Assert.Equal(503, result.Status);
        // Response<T>.Fail: a reference payload is null; a value-typed one (bool / int / Guid) is its default — the same
        // "data" the endpoint's own 404 carries today
        Assert.Contains(result.Data, new object?[] { null, false, 0, Guid.Empty });
        Assert.Equal(new[] { AccountVisibilityErrors.CompanyUnavailableMessage, AccountVisibilityErrors.CompanyUnavailable }, result.Errors);
        Assert.Equal(before, b.Fingerprint());
        Assert.Equal(0, b.Writes);
        Assert.Equal(0, b.AccountAudit.Count + b.ContactAudit.Count);
    }

    [Theory] // AC-38 last sentence — a rep's write never asks Platform / MDM and is unchanged by their failure.
    [MemberData(nameof(CommandRows))]
    public async Task Rep_write_never_asks_platform_or_mdm(string command)
    {
        var b = new Bench();
        b.W.Companies.Answer = CompanyCountries.Unavailable;

        var result = await b.Run(command, b.Visibility(), invisible: false, existing: true);

        Assert.InRange(result.Status, 200, 201); // 201 for the two creating commands
        Assert.Equal(0, b.W.Companies.Calls);
    }

    // ───────────────────────────── bench ─────────────────────────────

    private sealed class Bench
    {
        public VisibilityWorld W { get; } = new();
        public CountingAccountAudit AccountAudit { get; } = new();
        public CountingContactAudit ContactAudit { get; } = new();
        public AccountEntity A { get; }
        public AccountEntity A2 { get; }
        public AccountEntity U { get; }
        public AccountEntity UParent { get; }
        public Contact CA { get; }
        public Contact CU { get; }
        public Contact CNew { get; }
        public AccountContactLink LinkA { get; }
        public AccountContactLink LinkU { get; }
        public Domain.Entities.AccountRelationship RelA { get; }
        public Domain.Entities.AccountRelationship RelU { get; }

        public Bench()
        {
            UParent = W.Account("Ankara parent", W.Ankara);
            A = W.Account("A Şişli", W.Sisli);
            A2 = W.Account("A2 Şişli", W.Sisli, parent: A.Id);
            U = W.Account("U Ankara", W.Ankara, parent: UParent.Id);
            CA = W.Contact("Dr Visible");
            CU = W.Contact("Dr Invisible");
            CNew = W.Contact("Dr New");
            LinkA = W.Link(A, CA);
            LinkU = W.Link(U, CU);
            RelA = W.Relate(A, A2);
            RelU = W.Relate(U, A);
            W.AssignRep(W.Sisli);
        }

        public int Writes => W.Accounts.Writes + W.Contacts.Writes + W.Relationships.Writes + W.Links.Items.Count - 2;

        public AccountVisibility Visibility(params string[] permissions) => W.Visibility(VisibilityWorld.Rep, permissions);

        public async Task<bool> CanSeeContact(Guid id)
        {
            var v = Visibility();
            var scope = (await v.ScopeAsync(VisibilityWorld.Tenant, default)).Scope!;
            return await v.CanSeeContactAsync(VisibilityWorld.Tenant, scope, id, default);
        }

        /// <summary>The state the gate must leave untouched.</summary>
        public string Fingerprint()
            => string.Join("|", W.Accounts.Items.OrderBy(a => a.Id).Select(a => $"{a.Id}:{a.Version}:{a.AccountName}:{a.IsDeleted}:{a.ParentAccountId}"))
               + "#" + string.Join("|", W.Contacts.Items.OrderBy(c => c.Id).Select(c => $"{c.Id}:{c.FirstName}:{c.IsDeleted}"))
               + "#" + string.Join("|", W.Links.Items.OrderBy(l => l.Id).Select(l => $"{l.Id}:{l.RoleCode}:{l.Status}:{l.IsDeleted}:{l.Notes}"))
               + "#" + string.Join("|", W.Relationships.Items.OrderBy(r => r.Id).Select(r => $"{r.Id}:{r.RelationshipType}:{r.Status}:{r.IsDeleted}:{r.Notes}"));

        public Task<Response<AccountUpdateResult>> UpdateAccount(IAccountVisibility v, Guid id, int version)
            => new UpdateAccountHandler(VisibilityWorld.Ctx(), W.Accounts, new AllValid(), AccountAudit, v)
                .Handle(new UpdateAccountCommand(id, "Renamed", "pharmacy", null, "active", "TR", null, null, null, null, null, null, null,
                    null, null, ExpectedVersion: version), default);

        public Task<Response<int>> BulkDelete(IAccountVisibility v, params Guid[] ids)
            => new BulkDeleteAccountHandler(VisibilityWorld.Ctx(), W.Accounts, AccountAudit, v).Handle(new BulkDeleteAccountCommand(ids), default);

        public Task<Response<Guid>> LinkContact(IAccountVisibility v, Guid accountId, Guid contactId)
            => new LinkContactToAccountHandler(VisibilityWorld.Ctx(), W.Accounts, W.Contacts, W.Links, new AllValid(), ContactAudit, v)
                .Handle(new LinkContactToAccountCommand(accountId, contactId, "decision-maker", false, null, null, "renamed"), default);

        /// <summary>Runs one §3.3 command. <paramref name="invisible"/>: the invisible (Ankara) path records; otherwise
        /// <paramref name="existing"/> picks the visible (Şişli) records or random ids.</summary>
        public async Task<(int Status, IReadOnlyList<string>? Errors, object? Data)> Run(
            string command, IAccountVisibility v, bool invisible, bool existing = false)
        {
            Guid Pick(Guid invisibleId, Guid visibleId) => invisible ? invisibleId : existing ? visibleId : Guid.NewGuid();
            var account = Pick(U.Id, A.Id);
            var contact = Pick(CU.Id, CA.Id);
            var link = Pick(LinkU.Id, LinkA.Id);
            var relationship = Pick(RelU.Id, RelA.Id);
            var ctx = VisibilityWorld.Ctx();

            static (int, IReadOnlyList<string>?, object?) Of<T>(Response<T> r) => (r.StatusCode, r.Errors, r.Data);

            return command switch
            {
                "update-account" => Of(await UpdateAccount(v, account, invisible ? U.Version : existing ? A.Version : 0)),
                "delete-account" => Of(await new DeleteAccountHandler(ctx, W.Accounts, AccountAudit, v)
                    .Handle(new DeleteAccountCommand(account), default)),
                "link-parent" => Of(await new LinkParentAccountHandler(ctx, W.Accounts, AccountAudit, v)
                    .Handle(new LinkParentAccountCommand(invisible || !existing ? account : A2.Id, invisible || !existing ? A2.Id : UParent.Id), default)),
                "unlink-parent" => Of(await new UnlinkParentAccountHandler(ctx, W.Accounts, AccountAudit, v)
                    .Handle(new UnlinkParentAccountCommand(invisible || !existing ? account : A2.Id), default)),
                "upsert-attribute" => Of(await new UpsertAccountAttributeHandler(ctx, W.Accounts, new NoAttributes(), AccountAudit, v)
                    .Handle(new UpsertAccountAttributeCommand(account, "segment", "A"), default)),
                "bulk-delete" => Of(await BulkDelete(v, account)),
                "link-contact" => Of(await LinkContact(v, account, CA.Id == contact ? CNew.Id : CA.Id)),
                "update-link" => Of(await new UpdateAccountContactLinkHandler(ctx, W.Links, new AllValid(), ContactAudit, v)
                    .Handle(new UpdateAccountContactLinkCommand(account, link, "influencer", false, null, null, "renamed"), default)),
                "delete-link" => Of(await new DeleteAccountContactLinkHandler(ctx, W.Links, ContactAudit, v)
                    .Handle(new DeleteAccountContactLinkCommand(account, link), default)),
                "create-relationship" => Of(await new CreateAccountRelationshipHandler(ctx, W.Accounts, W.Relationships, new AllValid(),
                        new FakeMetadataReader(), ContactAudit, v)
                    .Handle(new CreateAccountRelationshipCommand(account, A2.Id, "associated-with", "active", null, null, null), default)),
                "update-relationship" => Of(await new UpdateAccountRelationshipHandler(ctx, W.Relationships, new AllValid(), new FakeMetadataReader(),
                        ContactAudit, v)
                    .Handle(new UpdateAccountRelationshipCommand(account, relationship, "associated-with", "active", null, null, "renamed"), default)),
                "delete-relationship" => Of(await new DeleteAccountRelationshipHandler(ctx, W.Relationships, ContactAudit, v)
                    .Handle(new DeleteAccountRelationshipCommand(account, relationship), default)),
                "update-contact" => Of(await new UpdateContactHandler(ctx, W.Contacts, new AllValid(), ContactAudit, v)
                    .Handle(new UpdateContactCommand(contact, "Renamed", null, null, "doctor", "active", null, null, null, null, null, null), default)),
                "delete-contact" => Of(await new DeleteContactHandler(ctx, W.Contacts, ContactAudit, v)
                    .Handle(new DeleteContactCommand(contact), default)),
                _ => throw new ArgumentOutOfRangeException(nameof(command), command, null),
            };
        }
    }

    internal sealed class AllValid : IReferenceDataValidator
    {
        public Task<ReferenceValidationResult> ValidateAsync(string setCode, string value, CancellationToken cancellationToken)
            => Task.FromResult(new ReferenceValidationResult(ReferenceValidationStatus.Valid, setCode, value));
    }

    private sealed class FixedCode : IAccountCodeGenerator
    {
        public Task<string> GenerateAsync(Guid tenantId, CancellationToken cancellationToken) => Task.FromResult("ACC-2026-000001");
    }

    internal sealed class CountingAccountAudit : IAccountAuditPublisher
    {
        public int Count { get; private set; }

        public Task PublishAsync(string eventName, Guid tenantId, Guid accountId, string? detail, CancellationToken cancellationToken)
        {
            Count++;
            return Task.CompletedTask;
        }
    }

    internal sealed class CountingContactAudit : IContactAuditPublisher
    {
        public int Count { get; private set; }

        public Task PublishAsync(string eventName, Guid tenantId, Guid contactId, string? detail, CancellationToken cancellationToken)
        {
            Count++;
            return Task.CompletedTask;
        }
    }
}
