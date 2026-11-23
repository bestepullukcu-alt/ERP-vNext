using System.Collections.Concurrent;
using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Reflection;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Diten.BuildingBlocks.ListExport;
using Diten.MdmService.Api.Controllers;
using Diten.MdmService.Application.Common;
using Diten.MdmService.Application.Contracts.Audit;
using Diten.MdmService.Application.Contracts.RecordCodes;
using Diten.MdmService.Application.Features.BusinessPartner;
using Diten.MdmService.Domain.Entities;
using Diten.MdmService.Domain.Repositories;
using Diten.MdmService.Persistence.Repositories;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.MdmService.Api.Tests;

/// <summary>
/// MOD-0049-FU01 DL-1 — the Business Partner master measured on the PRODUCTION stack: the real controller, permission
/// policy, MediatR pipeline (validation and audit forwarding included), handlers, repositories, class maps and indexes,
/// over the throwaway replica-set mongod of MdmHttpHost. Only the record-code port is a fake (the test drives its
/// answers) — it is put in through a variant of the host, so MdmHttpHost itself is unchanged. Every test makes its own
/// tenants, so tests never see each other's rows.
/// </summary>
[Collection(MdmHttpCollection.Name)]
public sealed class BusinessPartnerHttpTests(MdmHttpHost host)
{
    private const string Read = "mdm.business-partners.read";
    private const string Create = "mdm.business-partners.create";
    private const string Update = "mdm.business-partners.update";
    private const string Deactivate = "mdm.business-partners.deactivate";
    private const string Activate = "mdm.business-partners.activate";
    private const string Export = "mdm.business-partners.export";
    private static readonly string[] All = [Read, Create, Update, Deactivate, Activate, Export];

    private const string Root = "/api/mdm/business-partners";
    private const string Reason = "Contract ended in November.";
    private const string LongTax = "61401234521";
    private const string ContactName = "Deniz Yilmaz-Test";
    private const string ContactEmail = "deniz.yilmaz@kuzey.example";
    private const string ContactPhone = "+90 212 555 01 01";
    private const string AddressLine = "Liman Caddesi No 14";
    private const string PostalCode = "ZQ34 9XK";
    private const string District = "Tuzla-Test";

    private readonly Guid _tenant = Guid.NewGuid();
    private readonly Guid _user = Guid.NewGuid();

    // ── the host variant with the fake record-code port (one per MdmHttpHost) ───────────────────────────────────

    private static readonly ConditionalWeakTable<MdmHttpHost, Stage> Stages = new();

    private sealed class Stage(WebApplicationFactory<GskusController> factory, FakeCodes codes)
    {
        public WebApplicationFactory<GskusController> Factory { get; } = factory;
        public FakeCodes Codes { get; } = codes;
    }

    private Stage Current => Stages.GetValue(host, h =>
    {
        var codes = new FakeCodes();
        return new Stage(h.Variant(services =>
        {
            services.RemoveAll<IRecordCodeAllocator>();
            services.AddSingleton<IRecordCodeAllocator>(codes);
        }), codes);
    });

    private FakeCodes Codes => Current.Codes;

    /// <summary>The record-code port as a test drives it. Codes are unique per process (the code index is per tenant).</summary>
    private sealed class FakeCodes : IRecordCodeAllocator
    {
        private int _sequence;

        public ConcurrentQueue<(RecordCodePrefixScope Scope, Guid? LegalEntityId, string RecordType, string Key)> Calls { get; } = new();
        public Func<RecordCodeAllocationResult>? Answer { get; set; }

        public Task<RecordCodeAllocationResult> AllocateAsync(
            RecordCodePrefixScope prefixScope, Guid? legalEntityId, string recordType, string idempotencyKey,
            CancellationToken cancellationToken = default)
        {
            Calls.Enqueue((prefixScope, legalEntityId, recordType, idempotencyKey));
            if (Answer is { } answer) return Task.FromResult(answer());
            var number = Interlocked.Increment(ref _sequence);
            return Task.FromResult(RecordCodeAllocationResult.Allocated($"GMG-BPT-{number:D6}", number));
        }
    }

    // ═══ AC-2 — create: tenant from the context, Active, version 0, history in the same transaction ═══════════════

    [Fact]
    public async Task AC02_create_takes_the_tenant_from_the_token_and_ignores_a_tenant_code_status_or_version_in_the_body()
    {
        var foreign = Guid.NewGuid();
        var body = Body("Kuzey Lojistik");
        body["tenantId"] = foreign;
        body["TenantId"] = foreign;
        body["code"] = "HCK-BPT-999999";
        body["status"] = "Inactive";
        body["version"] = 41;
        body["isDeleted"] = true;

        var id = await CreatedAsync(await PostAsync(Steward(), Root, body));

        var stored = await RawAsync(id);
        Assert.Equal(_tenant, stored["TenantId"].AsGuid);
        Assert.Equal("Active", stored["Status"].AsString);
        Assert.Equal(0, stored["Version"].AsInt32);
        Assert.False(stored["IsDeleted"].AsBoolean);
        Assert.Matches(@"^[A-Z]{2,5}-BPT-\d{6,}$", stored["Code"].AsString);
        Assert.NotEqual("HCK-BPT-999999", stored["Code"].AsString);
        Assert.Equal(_user.ToString("D"), stored["CreatedBy"].AsString);
        // The foreign tenant sees nothing of it.
        Assert.Equal(HttpStatusCode.NotFound, (await Steward(foreign).GetAsync($"{Root}/{id}")).StatusCode);

        var entry = Assert.Single(await HistoryAsync(id));
        Assert.Equal(BusinessPartnerHistoryEntry.EventCreated, entry.EventType);
        Assert.Equal(_tenant, entry.TenantId);
        Assert.Equal(0, entry.ResultVersion);
        Assert.Equal(_user.ToString("D"), entry.Actor);
    }

    [Fact]
    public async Task AC02_a_create_whose_transaction_fails_leaves_neither_the_partner_nor_its_history()
    {
        var failing = new BusinessPartnerRepository(host.Database, new FixedTenant(_tenant))
        {
            CommitForTests = (_, _) => throw new InvalidOperationException("the commit failed (test)")
        };
        var partner = NewPartner("Commit Fails");

        await Assert.ThrowsAsync<InvalidOperationException>(() => failing.CreateWithHistoryAsync(partner, Entry(BusinessPartnerHistoryEntry.EventCreated)));

        Assert.Null(await Repository().GetByIdAsync(partner.Id));
        Assert.Empty(await HistoryAsync(partner.Id));
        Assert.Equal(0, await Documents.CountDocumentsAsync(new BsonDocument("_id", new BsonBinaryData(partner.Id, GuidRepresentation.Standard))));
    }

    [Fact]
    public async Task AC02_an_update_or_status_change_whose_transaction_fails_changes_nothing_and_leaves_no_entry()
    {
        var partner = NewPartner("Commit Fails Later");
        Assert.Equal(BusinessPartnerWriteOutcome.Written, await Repository().CreateWithHistoryAsync(partner, Entry(BusinessPartnerHistoryEntry.EventCreated)));
        var failing = new BusinessPartnerRepository(host.Database, new FixedTenant(_tenant))
        {
            CommitForTests = (_, _) => throw new InvalidOperationException("the commit failed (test)")
        };
        var proposed = NewPartner("Commit Fails Renamed");
        proposed.Id = partner.Id;
        var added = new BusinessPartnerContact { ContactId = Guid.NewGuid(), Type = "Other", Name = ContactName, Email = ContactEmail };

        await Assert.ThrowsAsync<InvalidOperationException>(() => failing.UpdateWithHistoryAsync(
            proposed, 0, new BusinessPartnerContactChanges([], [], [added]), Entry(BusinessPartnerHistoryEntry.EventUpdated)));
        await Assert.ThrowsAsync<InvalidOperationException>(() => failing.ChangeStatusWithHistoryAsync(
            partner.Id, 0, "Active", "Inactive", Reason, "actor", Entry(BusinessPartnerHistoryEntry.EventDeactivated)));

        var stored = (await Repository().GetByIdAsync(partner.Id))!;
        Assert.Equal("Commit Fails Later", stored.ShortName);
        Assert.Equal("Active", stored.Status);
        Assert.Equal(0, stored.Version);
        Assert.Empty(stored.Contacts);
        Assert.Single(await HistoryAsync(partner.Id));
    }

    // ═══ AC-3 — the code: from the shared service, immutable, and no record without it ═══════════════════════════

    [Fact]
    public async Task AC03_the_code_comes_from_the_port_group_scoped_and_no_endpoint_can_change_it()
    {
        var client = Steward();
        var calls = Codes.Calls.Count;
        var id = await CreatedAsync(await PostAsync(client, Root, Body("Kod Sabit")));

        var call = Codes.Calls.Last();
        Assert.Equal(calls + 1, Codes.Calls.Count);
        Assert.Equal((RecordCodePrefixScope.Group, (Guid?)null, "BPT", id.ToString("D")), call);
        var code = (await DetailAsync(client, id)).GetProperty("code").GetString()!;
        Assert.Matches(@"^[A-Z]{2,5}-BPT-\d{6,}$", code);

        var update = Body("Kod Sabit", expectedVersion: 0);
        update["code"] = "HCK-BPT-000001";
        update["Code"] = "HCK-BPT-000001";
        Assert.Equal(HttpStatusCode.NoContent, (await PutAsync(client, $"{Root}/{id}", update)).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await PostAsync(client, $"{Root}/{id}/deactivate", Status(1))).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await PostAsync(client, $"{Root}/{id}/activate", Status(2))).StatusCode);

        Assert.Equal(code, (await RawAsync(id))["Code"].AsString);
        Assert.Equal(calls + 1, Codes.Calls.Count);
    }

    [Fact]
    public async Task AC03_without_a_code_there_is_no_record_503_and_a_permission_refusal_is_403()
    {
        var client = Steward();
        try
        {
            Codes.Answer = () => RecordCodeAllocationResult.Unavailable("GROUP_PREFIX_MISSING");
            await RefusedAsync(await PostAsync(client, Root, Body("Kodsuz Bir")), HttpStatusCode.ServiceUnavailable, BusinessPartnerErrorCodes.RecordCodeUnavailable);
            Codes.Answer = () => RecordCodeAllocationResult.Unavailable("RECORD_CODE_UNREACHABLE");
            await RefusedAsync(await PostAsync(client, Root, Body("Kodsuz Iki")), HttpStatusCode.ServiceUnavailable, BusinessPartnerErrorCodes.RecordCodeUnavailable);
            Codes.Answer = () => throw new TimeoutException("no answer (test)");
            await RefusedAsync(await PostAsync(client, Root, Body("Kodsuz Uc")), HttpStatusCode.ServiceUnavailable, BusinessPartnerErrorCodes.RecordCodeUnavailable);
            Codes.Answer = () => RecordCodeAllocationResult.PermissionMissing("RECORD_CODE_PERMISSION_MISSING");
            await RefusedAsync(await PostAsync(client, Root, Body("Kodsuz Dort")), HttpStatusCode.Forbidden, BusinessPartnerErrorCodes.RecordCodePermissionMissing);
        }
        finally
        {
            Codes.Answer = null;
        }

        Assert.Equal(0, await Documents.CountDocumentsAsync(TenantDocuments(_tenant)));
        Assert.Equal(0, await host.Database.GetCollection<BsonDocument>(BusinessPartnerHistoryRepository.CollectionName)
            .CountDocumentsAsync(TenantDocuments(_tenant)));
        // The failed creates are handed to the central trail as failures with their code (path b).
        Assert.Contains(host.Audit.Forwarded, x => x.RequestType == "CreateBusinessPartnerCommand" && x.Outcome == 2
            && x.Metadata is not null && x.Metadata.TryGetValue(AuditDetails.RefusalCodeKey, out var refusal)
            && Equals(refusal, BusinessPartnerErrorCodes.RecordCodeUnavailable));
    }

    // ═══ AC-4 — uniqueness: pre-check and index; partners without a tax number never collide ═══════════════════

    [Fact]
    public async Task AC04_a_short_name_is_unique_in_the_tenant_whatever_its_case_spacing_or_turkish_letters()
    {
        var client = Steward();
        await CreatedAsync(await PostAsync(client, Root, Body("Kuzey Lojistik")));

        await RefusedAsync(await PostAsync(client, Root, Body("  KUZEY   LOJİSTİK ")), HttpStatusCode.Conflict, BusinessPartnerErrorCodes.ShortNameDuplicate);
        Assert.Equal(1, await Documents.CountDocumentsAsync(TenantDocuments(_tenant)));
        // Another tenant may use the same short name.
        await CreatedAsync(await PostAsync(Steward(Guid.NewGuid()), Root, Body("Kuzey Lojistik")));
    }

    [Fact]
    public async Task AC04_two_concurrent_creates_of_one_short_name_make_exactly_one_partner()
    {
        var client = Steward();
        for (var round = 0; round < 5; round++)
        {
            var name = $"Yarış {round}";
            var responses = await Task.WhenAll(
                Enumerable.Range(0, 4).Select(_ => Task.Run(() => PostAsync(client, Root, Body(name)))));

            Assert.Equal(1, responses.Count(x => x.StatusCode == HttpStatusCode.Created));
            foreach (var lost in responses.Where(x => x.StatusCode != HttpStatusCode.Created))
                await RefusedAsync(lost, HttpStatusCode.Conflict, BusinessPartnerErrorCodes.ShortNameDuplicate);
            Assert.Equal(1, await Documents.CountDocumentsAsync(
                TenantDocuments(_tenant) & Builders<BsonDocument>.Filter.Eq("ShortName", name)));
        }
    }

    [Fact]
    public async Task AC04_the_unique_indexes_refuse_what_the_pre_checks_did_not_see()
    {
        var repository = Repository();
        var first = NewPartner("Index Bir", taxNumber: "1112223334", code: "GMG-BPT-900001");
        Assert.Equal(BusinessPartnerWriteOutcome.Written, await repository.CreateWithHistoryAsync(first, Entry(BusinessPartnerHistoryEntry.EventCreated)));

        Assert.Equal(BusinessPartnerWriteOutcome.DuplicateShortName, await repository.CreateWithHistoryAsync(
            NewPartner("index  BİR", code: "GMG-BPT-900002"), Entry(BusinessPartnerHistoryEntry.EventCreated)));
        Assert.Equal(BusinessPartnerWriteOutcome.DuplicateTaxNumber, await repository.CreateWithHistoryAsync(
            NewPartner("Index Iki", taxNumber: "111-222 3334", code: "GMG-BPT-900003"), Entry(BusinessPartnerHistoryEntry.EventCreated)));
        Assert.Equal(BusinessPartnerWriteOutcome.DuplicateCode, await repository.CreateWithHistoryAsync(
            NewPartner("Index Uc", code: "GMG-BPT-900001"), Entry(BusinessPartnerHistoryEntry.EventCreated)));
        // The same tax number in another country is another partner.
        Assert.Equal(BusinessPartnerWriteOutcome.Written, await repository.CreateWithHistoryAsync(
            NewPartner("Index Dort", taxNumber: "1112223334", code: "GMG-BPT-900004", country: "DE"), Entry(BusinessPartnerHistoryEntry.EventCreated)));

        Assert.Equal(2, await Documents.CountDocumentsAsync(TenantDocuments(_tenant)));
        // An edit INTO another partner's name or number is refused by the same indexes.
        var second = NewPartner("Index Bes", taxNumber: "5556667778", code: "GMG-BPT-900005");
        Assert.Equal(BusinessPartnerWriteOutcome.Written, await repository.CreateWithHistoryAsync(second, Entry(BusinessPartnerHistoryEntry.EventCreated)));
        var renamed = NewPartner("Index Bir", taxNumber: "5556667778");
        renamed.Id = second.Id;
        Assert.Equal(BusinessPartnerWriteOutcome.DuplicateShortName, await repository.UpdateWithHistoryAsync(
            renamed, 0, BusinessPartnerContactChanges.None, Entry(BusinessPartnerHistoryEntry.EventUpdated)));
        var renumbered = NewPartner("Index Bes", taxNumber: "1112223334");
        renumbered.Id = second.Id;
        Assert.Equal(BusinessPartnerWriteOutcome.DuplicateTaxNumber, await repository.UpdateWithHistoryAsync(
            renumbered, 0, BusinessPartnerContactChanges.None, Entry(BusinessPartnerHistoryEntry.EventUpdated)));
        Assert.Equal(0, (await repository.GetByIdAsync(second.Id))!.Version);
    }

    [Fact]
    public async Task AC04_the_collections_have_the_indexes_of_the_pack()
    {
        await Repository().WhenIndexesReadyAsync();
        var indexes = (await (await host.Database.GetCollection<BsonDocument>(BusinessPartnerRepository.CollectionName).Indexes.ListAsync()).ToListAsync())
            .ToDictionary(x => x["name"].AsString);

        Assert.True(indexes[BusinessPartnerRepository.CodeIndexName]["unique"].AsBoolean);
        Assert.False(indexes[BusinessPartnerRepository.CodeIndexName].Contains("partialFilterExpression"));
        Assert.True(indexes[BusinessPartnerRepository.ShortNameIndexName]["unique"].AsBoolean);
        Assert.Equal(new BsonDocument("IsDeleted", false), indexes[BusinessPartnerRepository.ShortNameIndexName]["partialFilterExpression"]);
        var tax = indexes[BusinessPartnerRepository.TaxNumberIndexName];
        Assert.True(tax["unique"].AsBoolean);
        Assert.Equal(new BsonDocument { { "TenantId", 1 }, { "Address.CountryCode", 1 }, { "TaxNumberNormalized", 1 } }, tax["key"]);
        // "string" and 2 are the same BSON type; the server keeps whichever spelling the driver sent.
        var taxType = tax["partialFilterExpression"]["TaxNumberNormalized"]["$type"];
        Assert.True(taxType == "string" || taxType == 2, taxType.ToString());
        Assert.Equal(BsonBoolean.False, tax["partialFilterExpression"]["IsDeleted"]);
        Assert.Equal(new BsonDocument { { "TenantId", 1 }, { "Status", 1 }, { "Roles.Role", 1 }, { "ShortNameNormalized", 1 } },
            indexes[BusinessPartnerRepository.PickerIndexName]["key"]);
        Assert.Contains(BusinessPartnerRepository.LegalNameIndexName, indexes.Keys);
        var trail = (await (await host.Database.GetCollection<BsonDocument>(BusinessPartnerHistoryRepository.CollectionName).Indexes.ListAsync()).ToListAsync())
            .Single(x => x["name"].AsString == BusinessPartnerHistoryRepository.TrailIndexName);
        Assert.Equal(new BsonDocument { { "TenantId", 1 }, { "BusinessPartnerId", 1 }, { "OccurredAt", -1 } }, trail["key"]);
    }

    [Fact]
    public async Task AC04_a_country_and_tax_number_is_unique_in_the_tenant()
    {
        var client = Steward();
        await CreatedAsync(await PostAsync(client, Root, Body("Vergi Bir", taxNumber: LongTax)));

        await RefusedAsync(await PostAsync(client, Root, Body("Vergi Iki", taxNumber: "614-0123-4521")), HttpStatusCode.Conflict, BusinessPartnerErrorCodes.TaxNumberDuplicate);
        await CreatedAsync(await PostAsync(client, Root, Body("Vergi Uc", taxNumber: LongTax, country: "DE")));
    }

    [Fact]
    public async Task AC04_two_partners_without_a_tax_number_in_one_country_are_both_created_and_store_no_tax_field()
    {
        var client = Steward();
        var first = await CreatedAsync(await PostAsync(client, Root, Body("Vergisiz Bir", taxNumber: null)));
        var second = await CreatedAsync(await PostAsync(client, Root, Body("Vergisiz Iki", taxNumber: "  ")));
        var third = await CreatedAsync(await PostAsync(client, Root, Body("Vergisiz Uc", taxNumber: "")));

        foreach (var id in new[] { first, second, third })
        {
            var stored = await RawAsync(id);
            // Absent — not null, not an empty string (the unique index must never see these documents).
            Assert.False(stored.Contains("TaxNumber"));
            Assert.False(stored.Contains("TaxNumberNormalized"));
            Assert.Equal("TR", stored["Address"]["CountryCode"].AsString);
        }
    }

    [Fact]
    public async Task F2_clearing_the_tax_number_on_update_removes_the_fields_and_frees_the_country_for_others()
    {
        var client = Steward();
        var cleared = await CreatedAsync(await PostAsync(client, Root, Body("Temizlenen", taxNumber: LongTax)));
        Assert.Equal(LongTax, (await RawAsync(cleared))["TaxNumberNormalized"].AsString);

        Assert.Equal(HttpStatusCode.NoContent, (await PutAsync(client, $"{Root}/{cleared}", Body("Temizlenen", taxNumber: null, expectedVersion: 0))).StatusCode);

        var stored = await RawAsync(cleared);
        Assert.False(stored.Contains("TaxNumber"));
        Assert.False(stored.Contains("TaxNumberNormalized"));
        // A second partner without a tax number in the same country: created, and editable.
        var other = await CreatedAsync(await PostAsync(client, Root, Body("Vergisiz Diger", taxNumber: null)));
        Assert.Equal(HttpStatusCode.NoContent, (await PutAsync(client, $"{Root}/{other}", Body("Vergisiz Diger", taxNumber: "", expectedVersion: 0))).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await PutAsync(client, $"{Root}/{cleared}", Body("Temizlenen", taxNumber: " ", expectedVersion: 1))).StatusCode);
        Assert.False((await RawAsync(other)).Contains("TaxNumberNormalized"));
        Assert.False((await RawAsync(cleared)).Contains("TaxNumber"));
        // The number it gave up can be taken by another partner; putting one back works too.
        await CreatedAsync(await PostAsync(client, Root, Body("Numarayi Alan", taxNumber: LongTax)));
        Assert.Equal(HttpStatusCode.NoContent, (await PutAsync(client, $"{Root}/{other}", Body("Vergisiz Diger", taxNumber: "9998887776", expectedVersion: 1))).StatusCode);
        Assert.Equal("9998887776", (await RawAsync(other))["TaxNumberNormalized"].AsString);
    }

    [Fact]
    public async Task AC04_a_contact_needs_an_email_or_a_phone_and_at_most_ten_fit()
    {
        var client = Steward();
        await RefusedAsync(await PostAsync(client, Root, Body("Kisi Kurali", contacts: [Contact(email: null, phone: null)])),
            HttpStatusCode.BadRequest, BusinessPartnerErrorCodes.ContactInvalid);
        await RefusedAsync(await PostAsync(client, Root, Body("Kisi Kurali", contacts: Enumerable.Range(0, 11).Select(_ => Contact()).ToArray())),
            HttpStatusCode.BadRequest, BusinessPartnerErrorCodes.ContactInvalid);
        Assert.Equal(0, await Documents.CountDocumentsAsync(TenantDocuments(_tenant)));

        var id = await CreatedAsync(await PostAsync(client, Root, Body("Kisi Kurali", contacts: [Contact(email: "A.B@Kuzey.Example", phone: null), Contact(email: null)])));
        var contacts = (await DetailAsync(client, id)).GetProperty("contacts").EnumerateArray().ToList();
        Assert.Equal(2, contacts.Count);
        Assert.Equal("a.b@kuzey.example", contacts[0].GetProperty("email").GetString());
        Assert.All(contacts, x => Assert.NotEqual(Guid.Empty, x.GetProperty("contactId").GetGuid()));
    }

    [Fact]
    public async Task An_update_edits_adds_and_removes_contacts_one_by_one()
    {
        var client = Steward();
        var id = await CreatedAsync(await PostAsync(client, Root, Body("Kisiler", contacts: [Contact(name: "Bir Kisi"), Contact(name: "Iki Kisi")])));
        var before = (await DetailAsync(client, id)).GetProperty("contacts").EnumerateArray().ToList();
        var keptId = before[0].GetProperty("contactId").GetGuid();
        // A field a later version added to a stored contact must survive this version's edit of that contact.
        await Documents.UpdateOneAsync(
            new BsonDocument("_id", new BsonBinaryData(id, GuidRepresentation.Standard)),
            new BsonDocument("$set", new BsonDocument("Contacts.0.AddedByALaterVersion", "kept")));

        var edited = Contact(name: "Bir Kisi Yeni", email: "yeni@kuzey.example");
        edited["contactId"] = keptId;
        Assert.Equal(HttpStatusCode.NoContent, (await PutAsync(client, $"{Root}/{id}",
            Body("Kisiler", expectedVersion: 0, contacts: [edited, Contact(name: "Uc Kisi")]))).StatusCode);

        var after = (await DetailAsync(client, id)).GetProperty("contacts").EnumerateArray().ToList();
        Assert.Equal(["Bir Kisi Yeni", "Uc Kisi"], after.Select(x => x.GetProperty("name").GetString()));
        Assert.Equal(keptId, after[0].GetProperty("contactId").GetGuid());
        Assert.Equal("yeni@kuzey.example", after[0].GetProperty("email").GetString());
        var stored = (await RawAsync(id))["Contacts"].AsBsonArray;
        Assert.Equal("kept", stored[0]["AddedByALaterVersion"].AsString);
        // The removed contact is gone for good: not in the document, not in the trail.
        Assert.DoesNotContain("Iki Kisi", (await RawAsync(id)).ToJson(), StringComparison.Ordinal);
        Assert.All(await HistoryAsync(id), entry => Assert.DoesNotContain("Iki Kisi", JsonSerializer.Serialize(entry), StringComparison.Ordinal));
        // No contacts in the body = no contacts.
        Assert.Equal(HttpStatusCode.NoContent, (await PutAsync(client, $"{Root}/{id}", Body("Kisiler", expectedVersion: 1, contacts: []))).StatusCode);
        Assert.Empty((await RawAsync(id))["Contacts"].AsBsonArray);
    }

    // ═══ AC-5 — every write after create says its version; a stale one writes nothing ════════════════════════════

    [Fact]
    public async Task AC05_a_write_without_its_version_is_400_and_a_stale_one_is_409_with_nothing_written()
    {
        var client = Steward();
        var id = await CreatedAsync(await PostAsync(client, Root, Body("Surum")));

        await RefusedAsync(await PutAsync(client, $"{Root}/{id}", Body("Surum")), HttpStatusCode.BadRequest, BusinessPartnerErrorCodes.ExpectedVersionRequired);
        await RefusedAsync(await PutAsync(client, $"{Root}/{id}", Body("Surum", expectedVersion: -1)), HttpStatusCode.BadRequest, BusinessPartnerErrorCodes.ExpectedVersionRequired);
        await RefusedAsync(await PostAsync(client, $"{Root}/{id}/deactivate", new Dictionary<string, object?> { ["reason"] = Reason }),
            HttpStatusCode.BadRequest, BusinessPartnerErrorCodes.ExpectedVersionRequired);
        await RefusedAsync(await PostAsync(client, $"{Root}/{id}/activate", new Dictionary<string, object?> { ["reason"] = Reason }),
            HttpStatusCode.BadRequest, BusinessPartnerErrorCodes.ExpectedVersionRequired);

        Assert.Equal(HttpStatusCode.NoContent, (await PutAsync(client, $"{Root}/{id}", Body("Surum", legalName: "Ilk Duzenleme A.S.", expectedVersion: 0))).StatusCode);
        await RefusedAsync(await PutAsync(client, $"{Root}/{id}", Body("Surum", legalName: "Ikinci Duzenleme A.S.", expectedVersion: 0)),
            HttpStatusCode.Conflict, BusinessPartnerErrorCodes.VersionConflict);
        await RefusedAsync(await PostAsync(client, $"{Root}/{id}/deactivate", Status(0)), HttpStatusCode.Conflict, BusinessPartnerErrorCodes.VersionConflict);

        var detail = await DetailAsync(client, id);
        Assert.Equal("Ilk Duzenleme A.S.", detail.GetProperty("legalName").GetString());
        Assert.Equal("Active", detail.GetProperty("status").GetString());
        Assert.Equal(1, detail.GetProperty("version").GetInt32());
        Assert.Equal(2, (await HistoryAsync(id)).Count);
        // Each successful write is exactly one version.
        Assert.Equal(HttpStatusCode.NoContent, (await PostAsync(client, $"{Root}/{id}/deactivate", Status(1))).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await PostAsync(client, $"{Root}/{id}/activate", Status(2))).StatusCode);
        Assert.Equal(3, (await DetailAsync(client, id)).GetProperty("version").GetInt32());
        Assert.Equal([3, 2, 1, 0], (await HistoryAsync(id)).Select(x => x.ResultVersion));
    }

    [Fact]
    public async Task AC05_the_store_itself_refuses_a_write_made_on_an_older_version()
    {
        // The handler compares versions first; this is the store's own conditional write, which is what holds when two
        // writes pass that check at the same moment.
        var repository = Repository();
        var partner = NewPartner("Kosullu Yazim");
        Assert.Equal(BusinessPartnerWriteOutcome.Written, await repository.CreateWithHistoryAsync(partner, Entry(BusinessPartnerHistoryEntry.EventCreated)));
        var first = NewPartner("Kosullu Bir");
        first.Id = partner.Id;
        var second = NewPartner("Kosullu Iki");
        second.Id = partner.Id;

        Assert.Equal(BusinessPartnerWriteOutcome.Written, await repository.UpdateWithHistoryAsync(first, 0, BusinessPartnerContactChanges.None, Entry(BusinessPartnerHistoryEntry.EventUpdated)));
        Assert.Equal(BusinessPartnerWriteOutcome.Stale, await repository.UpdateWithHistoryAsync(second, 0, BusinessPartnerContactChanges.None, Entry(BusinessPartnerHistoryEntry.EventUpdated)));
        Assert.Equal(BusinessPartnerWriteOutcome.Stale, await repository.ChangeStatusWithHistoryAsync(
            partner.Id, 0, "Active", "Inactive", Reason, null, Entry(BusinessPartnerHistoryEntry.EventDeactivated)));

        var stored = (await repository.GetByIdAsync(partner.Id))!;
        Assert.Equal("Kosullu Bir", stored.ShortName);
        Assert.Equal("Active", stored.Status);
        Assert.Equal(1, stored.Version);
        Assert.Equal(2, (await HistoryAsync(partner.Id)).Count);
        // The store never writes Code, Roles or the creator on an edit, whatever the proposed partner carries.
        Assert.Equal(partner.Code, stored.Code);
        Assert.Equal("ThirdPartyLogistics", Assert.Single(stored.Roles).Role);
    }

    // ═══ AC-6 — the status machine; an inactive partner is read-only; there is no delete ══════════════════════

    [Fact]
    public async Task AC06_a_status_change_needs_a_reason_and_moves_the_status_only_once()
    {
        var client = Steward();
        var id = await CreatedAsync(await PostAsync(client, Root, Body("Durum")));

        foreach (var reason in new[] { null, "", "short", new string('r', 501) })
        {
            await RefusedAsync(await PostAsync(client, $"{Root}/{id}/deactivate", Status(0, reason)), HttpStatusCode.BadRequest, BusinessPartnerErrorCodes.ReasonRequired);
        }

        Assert.Equal("Active", (await RawAsync(id))["Status"].AsString);
        await RefusedAsync(await PostAsync(client, $"{Root}/{id}/activate", Status(0)), HttpStatusCode.Conflict, BusinessPartnerErrorCodes.AlreadyActive);

        Assert.Equal(HttpStatusCode.NoContent, (await PostAsync(client, $"{Root}/{id}/deactivate", Status(0))).StatusCode);
        var detail = await DetailAsync(client, id);
        Assert.Equal("Inactive", detail.GetProperty("status").GetString());
        Assert.Equal(Reason, detail.GetProperty("statusReason").GetString());
        Assert.NotEqual(JsonValueKind.Null, detail.GetProperty("statusChangedAt").ValueKind);
        await RefusedAsync(await PostAsync(client, $"{Root}/{id}/deactivate", Status(1)), HttpStatusCode.Conflict, BusinessPartnerErrorCodes.AlreadyInactive);
        await RefusedAsync(await PostAsync(client, $"{Root}/{id}/activate", Status(1, "too short")), HttpStatusCode.BadRequest, BusinessPartnerErrorCodes.ReasonRequired);
    }

    [Fact]
    public async Task AC06_an_inactive_partner_refuses_an_update_until_it_is_activated()
    {
        var client = Steward();
        var id = await CreatedAsync(await PostAsync(client, Root, Body("Pasif")));
        Assert.Equal(HttpStatusCode.NoContent, (await PostAsync(client, $"{Root}/{id}/deactivate", Status(0))).StatusCode);

        await RefusedAsync(await PutAsync(client, $"{Root}/{id}", Body("Pasif", legalName: "Pasifken Duzenleme A.S.", expectedVersion: 1)),
            HttpStatusCode.Conflict, BusinessPartnerErrorCodes.Inactive);
        Assert.Equal(1, (await RawAsync(id))["Version"].AsInt32);
        Assert.DoesNotContain("Pasifken", (await RawAsync(id))["LegalName"].AsString, StringComparison.Ordinal);
        // The store's own filter holds as well (an edit racing a deactivate).
        var proposed = NewPartner("Pasif Yarisi");
        proposed.Id = id;
        Assert.Equal(BusinessPartnerWriteOutcome.Stale, await Repository().UpdateWithHistoryAsync(
            proposed, 1, BusinessPartnerContactChanges.None, Entry(BusinessPartnerHistoryEntry.EventUpdated)));

        Assert.Equal(HttpStatusCode.NoContent, (await PostAsync(client, $"{Root}/{id}/activate", Status(1))).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await PutAsync(client, $"{Root}/{id}", Body("Pasif", legalName: "Aktifken Duzenleme A.S.", expectedVersion: 2))).StatusCode);
    }

    [Fact]
    public async Task AC06_AC07_there_is_no_delete_and_no_role_endpoint()
    {
        var client = Steward();
        var id = await CreatedAsync(await PostAsync(client, Root, Body("Silinemez")));

        var delete = await client.DeleteAsync($"{Root}/{id}");
        Assert.Contains(delete.StatusCode, new[] { HttpStatusCode.MethodNotAllowed, HttpStatusCode.NotFound });
        Assert.Contains((await client.DeleteAsync(Root)).StatusCode, new[] { HttpStatusCode.MethodNotAllowed, HttpStatusCode.NotFound });
        Assert.Equal(HttpStatusCode.NotFound, (await PostAsync(client, $"{Root}/{id}/roles", new Dictionary<string, object?> { ["role"] = "ThirdPartyLogistics" })).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await PostAsync(client, $"{Root}/{id}/roles/ThirdPartyLogistics/remove", new Dictionary<string, object?>())).StatusCode);

        var stored = await RawAsync(id);
        Assert.False(stored["IsDeleted"].AsBoolean);
        Assert.Equal(0, stored["Version"].AsInt32);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync($"{Root}/{id}")).StatusCode);
    }

    // ═══ AC-7 — roles: given on create, never changed by an update ═════════════════════════════════════════════

    [Fact]
    public async Task AC07_create_needs_a_valid_role_set_and_an_update_cannot_change_the_roles()
    {
        var client = Steward();
        await RefusedAsync(await PostAsync(client, Root, Body("Rol", roles: [])), HttpStatusCode.BadRequest, BusinessPartnerErrorCodes.RolesRequired);
        await RefusedAsync(await PostAsync(client, Root, Body("Rol", withRoles: false)), HttpStatusCode.BadRequest, BusinessPartnerErrorCodes.RolesRequired);
        await RefusedAsync(await PostAsync(client, Root, Body("Rol", roles: ["ThirdPartyLogistics", "ThirdPartyLogistics"])),
            HttpStatusCode.BadRequest, BusinessPartnerErrorCodes.RolesRequired);
        await RefusedAsync(await PostAsync(client, Root, Body("Rol", roles: ["Supplier"])), HttpStatusCode.BadRequest, BusinessPartnerErrorCodes.RoleUnknown);
        Assert.Equal(0, await Documents.CountDocumentsAsync(TenantDocuments(_tenant)));

        var id = await CreatedAsync(await PostAsync(client, Root, Body("Rol")));
        var assigned = (await RawAsync(id))["Roles"].AsBsonArray;
        var update = Body("Rol", expectedVersion: 0);
        update["roles"] = Array.Empty<string>();
        update["Roles"] = new[] { "Supplier" };
        Assert.Equal(HttpStatusCode.NoContent, (await PutAsync(client, $"{Root}/{id}", update)).StatusCode);

        Assert.Equal(assigned, (await RawAsync(id))["Roles"].AsBsonArray);
        var role = Assert.Single((await DetailAsync(client, id)).GetProperty("roles").EnumerateArray());
        Assert.Equal("ThirdPartyLogistics", role.GetProperty("role").GetString());
        Assert.NotEqual(JsonValueKind.Null, role.GetProperty("assignedAt").ValueKind);
    }

    // ═══ AC-8 — the list: role + status + search + country, paged, whitelisted order; single read; history ═════

    [Fact]
    public async Task AC08_the_picker_list_returns_only_active_partners_with_the_role()
    {
        var client = Steward();
        var f1 = await CreatedAsync(await PostAsync(client, Root, Body("F1 Etkin 3PL")));
        var f2 = await CreatedAsync(await PostAsync(client, Root, Body("F2 Pasif 3PL")));
        Assert.Equal(HttpStatusCode.NoContent, (await PostAsync(client, $"{Root}/{f2}/deactivate", Status(0))).StatusCode);
        // F-3: a partner with another role cannot be made through the v1 API — the test document is written to Mongo.
        var f3 = await CreatedAsync(await PostAsync(client, Root, Body("F3 Baska Rol")));
        await Documents.UpdateOneAsync(
            new BsonDocument("_id", new BsonBinaryData(f3, GuidRepresentation.Standard)),
            new BsonDocument("$set", new BsonDocument("Roles.0.Role", "Carrier")));

        Assert.Equal([f1], await IdsAsync(client, "?role=ThirdPartyLogistics&status=Active"));
        Assert.Equal([f1, f2], await IdsAsync(client, "?role=ThirdPartyLogistics"));
        Assert.Equal([f1, f3], await IdsAsync(client, "?status=Active"));
        Assert.Equal([f2], await IdsAsync(client, "?status=Inactive"));
        Assert.Equal([f1, f2, f3], await IdsAsync(client, ""));
        // A role name this version does not know is served as it is stored (the consumer ignores it).
        var other = (await ListAsync(client, "?search=F3")).GetProperty("items")[0];
        Assert.Equal("Carrier", other.GetProperty("roles")[0].GetString());
        Assert.Equal("F3 Baska Rol", other.GetProperty("displayName").GetString());
    }

    [Fact]
    public async Task AC08_an_unknown_role_status_sort_key_or_page_is_400_never_a_silent_empty_or_default_list()
    {
        var client = Steward();
        await CreatedAsync(await PostAsync(client, Root, Body("Liste Kurali")));

        await RefusedAsync(await client.GetAsync($"{Root}?role=Supplier"), HttpStatusCode.BadRequest, BusinessPartnerErrorCodes.RoleUnknown);
        await RefusedAsync(await client.GetAsync($"{Root}?status=Archived"), HttpStatusCode.BadRequest, BusinessPartnerErrorCodes.StatusUnknown);
        foreach (var query in new[]
                 {
                     "?orderBy=tenantId", "?orderBy=taxNumber", "?orderDir=up", "?pageSize=101", "?pageSize=0", "?page=0",
                     "?countryCode=tr", "?search=" + new string('s', 101), "?page=abc", "?pageSize=x"
                 })
        {
            await RefusedAsync(await client.GetAsync(Root + query), HttpStatusCode.BadRequest, BusinessPartnerErrorCodes.ValidationFailed);
        }
    }

    [Fact]
    public async Task AC08_the_list_searches_filters_orders_and_pages_on_the_server()
    {
        var client = Steward();
        var kuzey = await CreatedAsync(await PostAsync(client, Root, Body("Kuzey Lojistik", legalName: "Kuzey Lojistik Anonim Şirketi")));
        var guney = await CreatedAsync(await PostAsync(client, Root, Body("Güney Depo", legalName: "Güney Depoculuk Limited", country: "DE")));
        var bati = await CreatedAsync(await PostAsync(client, Root, Body("Batı Taşıma", legalName: "Batı Taşımacılık A.Ş.")));

        // Search: short name, legal name and code; case and Turkish letters do not matter; it is text, not a pattern.
        Assert.Equal([kuzey], await IdsAsync(client, "?search=KUZEY"));
        Assert.Equal([guney], await IdsAsync(client, "?search=" + Uri.EscapeDataString("depoculuk lımıted")));
        Assert.Equal([bati], await IdsAsync(client, "?search=" + Uri.EscapeDataString("  taşıma ")));
        Assert.Equal([kuzey], await IdsAsync(client, "?search=" + (await DetailAsync(client, kuzey)).GetProperty("code").GetString()));
        Assert.Empty(await IdsAsync(client, "?search=" + Uri.EscapeDataString(".*")));
        Assert.Equal([guney], await IdsAsync(client, "?countryCode=DE"));
        Assert.Equal([bati, kuzey], await IdsAsync(client, "?countryCode=TR"));

        // Order (whitelist) and paging.
        Assert.Equal([bati, guney, kuzey], await IdsAsync(client, "?orderBy=shortName"));
        Assert.Equal([kuzey, guney, bati], await IdsAsync(client, "?orderBy=legalName&orderDir=desc"));
        Assert.Equal([kuzey, guney, bati], await IdsAsync(client, "?orderBy=code"));
        var second = await ListAsync(client, "?orderBy=shortName&page=2&pageSize=2");
        Assert.Equal(3, second.GetProperty("totalCount").GetInt32());
        Assert.Equal(2, second.GetProperty("page").GetInt32());
        Assert.Equal(2, second.GetProperty("pageSize").GetInt32());
        Assert.Equal(kuzey, Assert.Single(second.GetProperty("items").EnumerateArray()).GetProperty("id").GetGuid());
        Assert.Equal(25, (await ListAsync(client, "")).GetProperty("pageSize").GetInt32());

        Assert.Equal(HttpStatusCode.NoContent, (await PutAsync(client, $"{Root}/{guney}", Body("Güney Depo", country: "DE", expectedVersion: 0))).StatusCode);
        Assert.Equal(guney, (await IdsAsync(client, "?orderBy=updatedAt&orderDir=desc"))[0]);
        Assert.Equal(guney, (await IdsAsync(client, "?orderBy=updatedAt&orderDir=asc"))[2]);
        Assert.Equal(HttpStatusCode.NoContent, (await PostAsync(client, $"{Root}/{bati}/deactivate", Status(0))).StatusCode);
        Assert.Equal(bati, (await IdsAsync(client, "?orderBy=status&orderDir=desc"))[0]);
    }

    [Fact]
    public async Task AC08_the_history_endpoint_serves_the_trail_newest_first_with_names_and_non_personal_values_only()
    {
        var client = Steward();
        var id = await CreatedAsync(await PostAsync(client, Root, Body("Gecmis", taxNumber: LongTax, contacts: [Contact()])));
        Assert.Equal(HttpStatusCode.NoContent, (await PutAsync(client, $"{Root}/{id}",
            Body("Gecmis Yeni", legalName: "Gecmis Yeni Unvan A.S.", taxNumber: null, expectedVersion: 0, city: "Ankara", contacts: []))).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await PostAsync(client, $"{Root}/{id}/deactivate", Status(1))).StatusCode);

        var response = await client.GetAsync($"{Root}/{id}/history");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var text = await response.Content.ReadAsStringAsync();
        var entries = JsonDocument.Parse(text).RootElement.GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(["deactivated", "updated", "created"], entries.Select(x => x.GetProperty("eventType").GetString()));
        Assert.Equal(Reason, entries[0].GetProperty("reason").GetString());
        var updated = entries[1];
        Assert.Equal(
            ["Address.City", "Contacts", "LegalName", "ShortName", "TaxNumber"],
            updated.GetProperty("changedFields").EnumerateArray().Select(x => x.GetString()!).Order(StringComparer.Ordinal));
        Assert.Equal("Gecmis", updated.GetProperty("valuesBefore").GetProperty("ShortName").GetString());
        Assert.Equal("Gecmis Yeni", updated.GetProperty("valuesAfter").GetProperty("ShortName").GetString());
        Assert.Equal("Ankara", updated.GetProperty("valuesAfter").GetProperty("City").GetString());
        Assert.All(entries, x => Assert.Equal(_user.ToString("D"), x.GetProperty("actor").GetString()));
        AssertNone(text, LongTax, ContactName, ContactEmail, ContactPhone, AddressLine, PostalCode, District);
        Assert.DoesNotContain("tenantId", text, StringComparison.OrdinalIgnoreCase);
    }

    // ═══ AC-9 — another tenant's partner is not there: 404 everywhere, the same body as a missing id ═══════════

    [Fact]
    public async Task AC09_another_tenants_partner_is_404_for_every_endpoint_and_nothing_is_written()
    {
        var mine = Steward();
        var id = await CreatedAsync(await PostAsync(mine, Root, Body("Kiraci A", taxNumber: LongTax)));
        var before = await RawAsync(id);
        var other = Steward(Guid.NewGuid());
        var missing = Guid.NewGuid();

        foreach (var target in new[] { id, missing })
        {
            await RefusedAsync(await other.GetAsync($"{Root}/{target}"), HttpStatusCode.NotFound, BusinessPartnerErrorCodes.NotFound);
            await RefusedAsync(await other.GetAsync($"{Root}/{target}/history"), HttpStatusCode.NotFound, BusinessPartnerErrorCodes.NotFound);
            await RefusedAsync(await PutAsync(other, $"{Root}/{target}", Body("Ele Gecirildi", expectedVersion: 0)), HttpStatusCode.NotFound, BusinessPartnerErrorCodes.NotFound);
            await RefusedAsync(await PostAsync(other, $"{Root}/{target}/deactivate", Status(0)), HttpStatusCode.NotFound, BusinessPartnerErrorCodes.NotFound);
            await RefusedAsync(await PostAsync(other, $"{Root}/{target}/activate", Status(0)), HttpStatusCode.NotFound, BusinessPartnerErrorCodes.NotFound);
        }

        // The body for "another tenant's" and for "does not exist" is the same, byte for byte.
        Assert.Equal(
            await (await other.GetAsync($"{Root}/{missing}")).Content.ReadAsStringAsync(),
            await (await other.GetAsync($"{Root}/{id}")).Content.ReadAsStringAsync());
        Assert.Equal(before, await RawAsync(id));
        Assert.Single(await HistoryAsync(id));
    }

    [Fact]
    public async Task AC09_the_list_and_the_export_never_carry_another_tenants_row()
    {
        var mine = Steward();
        var id = await CreatedAsync(await PostAsync(mine, Root, Body("Yalniz Benim")));
        var otherTenant = Guid.NewGuid();
        var other = Steward(otherTenant);

        Assert.Empty(await IdsAsync(other, ""));
        Assert.Equal(0, (await ListAsync(other, "?search=Yalniz")).GetProperty("totalCount").GetInt32());
        Assert.Equal([id], await IdsAsync(mine, ""));
        var theirs = Lines(await (await other.GetAsync($"{Root}/export?format=csv")).Content.ReadAsByteArrayAsync());
        Assert.Single(theirs);
        Assert.Equal(2, Lines(await (await mine.GetAsync($"{Root}/export?format=csv")).Content.ReadAsByteArrayAsync()).Length);

        // The store's own reads and writes are tenant-scoped too.
        var foreign = new BusinessPartnerRepository(host.Database, new FixedTenant(otherTenant));
        Assert.Null(await foreign.GetByIdAsync(id));
        Assert.False(await foreign.ExistsByShortNameAsync("YALNIZ BENIM"));
        Assert.Equal(0, (await foreign.ListAsync(new BusinessPartnerListCriteria(null, null, null, null, BusinessPartnerSortField.ShortName, false), 0, 100)).TotalCount);
        var proposed = NewPartner("Ele Gecirildi");
        proposed.Id = id;
        Assert.Equal(BusinessPartnerWriteOutcome.Stale, await foreign.UpdateWithHistoryAsync(proposed, 0, BusinessPartnerContactChanges.None, Entry(BusinessPartnerHistoryEntry.EventUpdated)));
        Assert.Equal(BusinessPartnerWriteOutcome.Stale, await foreign.ChangeStatusWithHistoryAsync(id, 0, "Active", "Inactive", Reason, null, Entry(BusinessPartnerHistoryEntry.EventDeactivated)));
        Assert.Empty(await new BusinessPartnerHistoryRepository(host.Database, new FixedTenant(otherTenant)).GetByBusinessPartnerAsync(id));
        Assert.Equal("Yalniz Benim", (await RawAsync(id))["ShortName"].AsString);
    }

    // ═══ AC-10 — every endpoint needs its own permission ══════════════════════════════════════════════════════

    public static TheoryData<string, string, string> Guarded => new()
    {
        { "GET", "", Read },
        { "GET", "/{id}", Read },
        { "GET", "/{id}/history", Read },
        { "GET", "/export?format=csv", Export },
        { "POST", "", Create },
        { "PUT", "/{id}", Update },
        { "POST", "/{id}/deactivate", Deactivate },
        { "POST", "/{id}/activate", Activate }
    };

    [Theory]
    [MemberData(nameof(Guarded))]
    public async Task AC10_an_endpoint_without_its_own_permission_is_403_and_without_a_token_refused(string method, string path, string permission)
    {
        var steward = Steward();
        var id = await CreatedAsync(await PostAsync(steward, Root, Body("Izin")));
        var activate = path.EndsWith("/activate", StringComparison.Ordinal);
        if (activate) Assert.Equal(HttpStatusCode.NoContent, (await PostAsync(steward, $"{Root}/{id}/deactivate", Status(0))).StatusCode);
        var url = Root + path.Replace("{id}", id.ToString("D"), StringComparison.Ordinal);
        object? body = method == "GET" ? null
            : activate ? Status(1)
            : path.EndsWith("/deactivate", StringComparison.Ordinal) ? Status(0)
            : Body("Izin Iki", expectedVersion: 0);
        var before = await RawAsync(id);

        // Every OTHER key of the module is held — only this endpoint's own is missing.
        var without = Client(host.Token(_tenant, _user, All.Where(x => x != permission).ToArray()));
        Assert.Equal(HttpStatusCode.Forbidden, (await SendAsync(without, new HttpMethod(method), url, body)).StatusCode);
        // Without a token the request does not even reach authorization: the tenant cannot be resolved (400) or it is 401.
        Assert.Contains((await SendAsync(Client(null), new HttpMethod(method), url, body)).StatusCode,
            new[] { HttpStatusCode.Unauthorized, HttpStatusCode.BadRequest });
        Assert.Equal(before, await RawAsync(id));
        Assert.Equal(1, await Documents.CountDocumentsAsync(TenantDocuments(_tenant)));

        // With its key alone the endpoint answers.
        var with = await SendAsync(Client(host.Token(_tenant, _user, permission)), new HttpMethod(method), url, body);
        Assert.True((int)with.StatusCode < 300, $"{method} {path} with {permission}: {(int)with.StatusCode}");
    }

    // ═══ AC-11 — both trails; the central one carries names only for personal fields and the two names ════════

    [Fact]
    public async Task AC11_every_write_is_handed_to_the_central_trail_with_names_only_and_leaves_its_own_history()
    {
        var client = Steward();
        const string legalName = "Merkezi Iz Anonim Sirketi";
        var id = await CreatedAsync(await PostAsync(client, Root, Body("Merkezi Iz", legalName: legalName, taxNumber: LongTax, contacts: [Contact()])));
        Assert.Equal(HttpStatusCode.NoContent, (await PutAsync(client, $"{Root}/{id}",
            Body("Merkezi Iz Yeni", legalName: "Merkezi Iz Yeni Unvan", taxNumber: "5550009998877", expectedVersion: 0, city: "Ankara",
                contacts: [Contact(name: "Selin Aksoy-Test", email: "selin.aksoy@kuzey.example")]))).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await PostAsync(client, $"{Root}/{id}/deactivate", Status(1))).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await PostAsync(client, $"{Root}/{id}/activate", Status(2))).StatusCode);

        var forwarded = host.Audit.Forwarded.Where(x => x.EntityId == id).ToList();
        Assert.Equal(
            [("CreateBusinessPartnerCommand", 1), ("UpdateBusinessPartnerCommand", 2), ("DeactivateBusinessPartnerCommand", 5), ("ActivateBusinessPartnerCommand", 4)],
            forwarded.Select(x => (x.RequestType, x.Operation)));
        Assert.All(forwarded, x =>
        {
            Assert.Equal((int)AuditCategory.MasterData, x.Category);
            Assert.Equal("BusinessPartner", x.EntityType);
            Assert.Equal("business-partner-master", x.SourceModule);
            Assert.Equal(1, x.Outcome);
        });
        var central = JsonSerializer.Serialize(forwarded);
        AssertNone(central, LongTax, "5550009998877", ContactName, ContactEmail, ContactPhone, AddressLine, PostalCode, District,
            "Selin Aksoy-Test", "selin.aksoy@kuzey.example", legalName, "Merkezi Iz Yeni Unvan", "Merkezi Iz");
        Assert.Contains("\"FilledFields\"", central, StringComparison.Ordinal);
        Assert.Contains("\"ChangedFields\"", central, StringComparison.Ordinal);
        Assert.Equal("Ankara", forwarded[1].AfterState!["City"]);
        Assert.Equal("Inactive", forwarded[2].AfterState!["Status"]);
        Assert.Equal(Reason, forwarded[2].Metadata!["Reason"]);

        // The partner's own trail: the two names as values; no personal value.
        var history = await HistoryAsync(id);
        Assert.Equal(["activated", "deactivated", "updated", "created"], history.Select(x => x.EventType));
        Assert.Equal(legalName, history[3].ValuesAfter["LegalName"]);
        Assert.Equal("Merkezi Iz Yeni", history[2].ValuesAfter["ShortName"]);
        AssertNone(JsonSerializer.Serialize(history), LongTax, "5550009998877", ContactName, ContactEmail, ContactPhone, AddressLine,
            PostalCode, District, "Selin Aksoy-Test", "selin.aksoy@kuzey.example");
        // One correlation id per request joins the two trails.
        Assert.Equal(forwarded.Select(x => x.CorrelationId!.Value.ToString("D")), history.Reverse().Select(x => x.CorrelationId));
    }

    [Fact]
    public async Task AC11_a_failed_hand_over_to_the_central_trail_loses_no_history_and_does_not_fail_the_write()
    {
        host.Audit.ThrowOnForward = true;
        try
        {
            var client = Steward();
            var id = await CreatedAsync(await PostAsync(client, Root, Body("Iletim Dustu")));
            Assert.Equal(HttpStatusCode.NoContent, (await PostAsync(client, $"{Root}/{id}/deactivate", Status(0))).StatusCode);
            Assert.Equal(2, (await HistoryAsync(id)).Count);
            Assert.Equal(HttpStatusCode.OK, (await client.GetAsync($"{Root}/export?format=csv")).StatusCode);
        }
        finally
        {
            host.Audit.ThrowOnForward = false;
        }
    }

    // ═══ AC-12 — the tax number: masked in the list for everyone; clear in the single read for an editor only ═══

    [Fact]
    public async Task AC12_the_list_masks_the_tax_number_for_everyone_and_carries_no_personal_field()
    {
        var steward = Steward();
        await CreatedAsync(await PostAsync(steward, Root, Body("Maske Uzun", taxNumber: LongTax, contacts: [Contact()])));
        await CreatedAsync(await PostAsync(steward, Root, Body("Maske Kisa", taxNumber: "QWXRTZ")));
        await CreatedAsync(await PostAsync(steward, Root, Body("Maske Cok Kisa", taxNumber: "QXZ")));
        await CreatedAsync(await PostAsync(steward, Root, Body("Maske Yok", taxNumber: null)));

        // The steward holds `update`: the list is masked for them too.
        foreach (var client in new[] { steward, Client(host.Token(_tenant, _user, Read)) })
        {
            var response = await client.GetAsync($"{Root}?orderBy=shortName&orderDir=desc");
            var text = await response.Content.ReadAsStringAsync();
            var items = JsonDocument.Parse(text).RootElement.GetProperty("data").GetProperty("items").EnumerateArray().ToList();
            Assert.Equal(["Maske Yok", "Maske Uzun", "Maske Kisa", "Maske Cok Kisa"], items.Select(x => x.GetProperty("shortName").GetString()));
            Assert.Equal(JsonValueKind.Null, items[0].GetProperty("taxNumberMasked").ValueKind);
            Assert.Equal("6140•••••21", items[1].GetProperty("taxNumberMasked").GetString());
            Assert.Equal("••••••", items[2].GetProperty("taxNumberMasked").GetString());
            Assert.Equal("••••••", items[3].GetProperty("taxNumberMasked").GetString());
            Assert.All(items, item =>
            {
                Assert.Equal(
                    ["city", "code", "countryCode", "displayName", "id", "legalName", "roles", "shortName", "status", "taxNumberMasked", "updatedAt", "version"],
                    item.EnumerateObject().Select(x => x.Name).Order(StringComparer.Ordinal));
            });
            AssertNone(text, LongTax, "QWXRTZ", "QXZ", ContactName, ContactEmail, ContactPhone, AddressLine, PostalCode, District);
        }
    }

    [Fact]
    public async Task AC12_the_single_read_shows_the_tax_number_only_to_a_caller_who_may_update()
    {
        var id = await CreatedAsync(await PostAsync(Steward(), Root, Body("Tekil Maske", taxNumber: LongTax, contacts: [Contact()])));
        var shortId = await CreatedAsync(await PostAsync(Steward(), Root, Body("Tekil Kisa", taxNumber: "12345")));

        var reader = Client(host.Token(_tenant, _user, Read));
        var masked = await DetailAsync(reader, id);
        Assert.Equal("6140•••••21", masked.GetProperty("taxNumber").GetString());
        Assert.True(masked.GetProperty("isTaxNumberMasked").GetBoolean());
        Assert.DoesNotContain(LongTax, masked.GetRawText(), StringComparison.Ordinal);
        Assert.Equal("••••••", (await DetailAsync(reader, shortId)).GetProperty("taxNumber").GetString());
        // Deactivate / activate / create / export do not open it either — only `update` does.
        var others = await DetailAsync(Client(host.Token(_tenant, _user, Read, Create, Deactivate, Activate, Export)), id);
        Assert.True(others.GetProperty("isTaxNumberMasked").GetBoolean());

        var editor = await DetailAsync(Client(host.Token(_tenant, _user, Read, Update)), id);
        Assert.Equal(LongTax, editor.GetProperty("taxNumber").GetString());
        Assert.False(editor.GetProperty("isTaxNumberMasked").GetBoolean());
        Assert.Equal("6140•••••21", editor.GetProperty("taxNumberMasked").GetString());
        // The single read is where the address and the contacts are.
        Assert.Equal(AddressLine, editor.GetProperty("address").GetProperty("addressLine").GetString());
        Assert.Equal(PostalCode, editor.GetProperty("address").GetProperty("postalCode").GetString());
        Assert.Equal(ContactEmail, editor.GetProperty("contacts")[0].GetProperty("email").GetString());
        Assert.Equal("Tekil Maske", editor.GetProperty("displayName").GetString());
    }

    // ═══ AC-16 — the export ═══════════════════════════════════════════════════════════════════════════════════

    private static readonly string[] ExportKeys = ["code", "legalName", "shortName", "countryCode", "city", "roles", "status", "updatedAt"];

    [Fact]
    public void AC16_the_export_column_set_is_exactly_the_eight_columns_over_the_list_item()
    {
        var columns = typeof(BusinessPartnersController).Assembly.GetType("Diten.MdmService.Api.Export.BusinessPartnerExportColumns", throwOnError: true)!;
        var set = columns.GetField("Set", BindingFlags.Public | BindingFlags.Static)!;
        // WP F-3: the set is over the LIST item — a column cannot read a field the list item does not have.
        Assert.Equal(typeof(ListExportColumnSet<BusinessPartnerListItemDto>), set.FieldType);
        var keys = ((ListExportColumnSet<BusinessPartnerListItemDto>)set.GetValue(null)!).Keys;

        Assert.Equal(ExportKeys, keys);
        foreach (var forbidden in new[] { "taxNumber", "taxNumberMasked", "contacts", "addressLine", "postalCode", "district" })
            Assert.DoesNotContain(forbidden, keys, StringComparer.OrdinalIgnoreCase);
        Assert.Equal(ListExportContract.TooLargeCode, BusinessPartnerErrorCodes.ExportTooLarge);
    }

    [Theory]
    [InlineData("en")]
    [InlineData("tr")]
    public async Task AC16_the_csv_header_is_the_eight_resource_headers_and_the_file_is_never_cached(string language)
    {
        var client = Steward();
        await CreatedAsync(await PostAsync(client, Root, Body("Dosya Bir", taxNumber: LongTax, contacts: [Contact()])));
        var inactive = await CreatedAsync(await PostAsync(client, Root, Body("Dosya Iki", taxNumber: "QWXRTZ")));
        Assert.Equal(HttpStatusCode.NoContent, (await PostAsync(client, $"{Root}/{inactive}/deactivate", Status(0))).StatusCode);

        var request = new HttpRequestMessage(HttpMethod.Get, $"{Root}/export?format=csv&orderBy=shortName");
        request.Headers.AcceptLanguage.Add(new StringWithQualityHeaderValue(language));
        var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(response.Headers.CacheControl!.NoStore);
        Assert.StartsWith("text/csv", response.Content.Headers.ContentType!.ToString(), StringComparison.Ordinal);
        Assert.StartsWith("business-partners-", response.Content.Headers.ContentDisposition!.FileNameStar ?? response.Content.Headers.ContentDisposition.FileName!.Trim('"'), StringComparison.Ordinal);
        var bytes = await response.Content.ReadAsByteArrayAsync();
        var lines = Lines(bytes);
        var culture = CultureInfo.GetCultureInfo(language);
        var resources = new ResourceManager("Diten.MdmService.Api.Resources.BusinessPartnerExport", typeof(BusinessPartnersController).Assembly);
        string Word(string key) => resources.GetString(key, culture) ?? throw new InvalidOperationException($"{key} is missing in {language}");

        Assert.Equal(
            new[] { "Code", "LegalName", "ShortName", "CountryCode", "City", "Roles", "Status", "UpdatedAt" }.Select(Word),
            lines[0].Split(','));
        Assert.Equal(3, lines.Length);
        var first = lines[1].Split(',');
        Assert.Matches(@"^[A-Z]{2,5}-BPT-\d{6,}$", first[0]);
        Assert.Equal("Dosya Bir", first[2]);
        Assert.Equal(Word("Role_ThirdPartyLogistics"), first[5]);
        Assert.Equal(Word("Status_Active"), first[6]);
        Assert.Equal(Word("Status_Inactive"), lines[2].Split(',')[6]);
        // WP F-3 / AC-12 — the body carries no tax number, clear or masked, and no contact or address line.
        var text = Encoding.UTF8.GetString(bytes);
        AssertNone(text, LongTax, "QWXRTZ", "•", ContactName, ContactEmail, ContactPhone, AddressLine, PostalCode, District);
    }

    [Fact]
    public async Task AC16_every_language_has_every_export_word_and_only_the_eight_headers()
    {
        var resources = new ResourceManager("Diten.MdmService.Api.Resources.BusinessPartnerExport", typeof(BusinessPartnersController).Assembly);
        string[] words = ["Title", "Code", "LegalName", "ShortName", "CountryCode", "City", "Roles", "Status", "UpdatedAt",
            "Status_Active", "Status_Inactive", "Role_ThirdPartyLogistics"];
        var english = words.ToDictionary(x => x, x => resources.GetString(x, CultureInfo.GetCultureInfo("en"))!);
        foreach (var language in new[] { "en", "tr", "fr", "es", "zh", "ar", "ru" })
        {
            // The neutral resources ARE the English ones (BusinessPartnerExport.resx).
            var set = resources.GetResourceSet(
                language == "en" ? CultureInfo.InvariantCulture : CultureInfo.GetCultureInfo(language), createIfNotExists: true, tryParents: false);
            Assert.True(set is not null, $"BusinessPartnerExport has no resources for {language}");
            var keys = set!.Cast<System.Collections.DictionaryEntry>().ToDictionary(x => (string)x.Key, x => (string?)x.Value);
            Assert.Equal(words.Order(StringComparer.Ordinal), keys.Keys.Order(StringComparer.Ordinal));
            Assert.All(keys.Values, value => Assert.False(string.IsNullOrWhiteSpace(value)));
            if (language != "en") Assert.NotEqual(english["Title"], keys["Title"]);
        }

        // No header for the tax number exists in any language.
        Assert.Null(resources.GetString("TaxNumber", CultureInfo.GetCultureInfo("tr")));
        Assert.Equal(HttpStatusCode.OK, (await Steward().GetAsync($"{Root}/export?format=xlsx")).StatusCode);
    }

    [Fact]
    public async Task AC16_the_export_takes_the_lists_filters_and_refuses_what_the_list_refuses()
    {
        var client = Steward();
        await CreatedAsync(await PostAsync(client, Root, Body("Suzgec TR")));
        await CreatedAsync(await PostAsync(client, Root, Body("Suzgec DE", country: "DE")));

        Assert.Equal(2, Lines(await (await client.GetAsync($"{Root}/export?format=csv&countryCode=DE")).Content.ReadAsByteArrayAsync()).Length);
        Assert.Equal(3, Lines(await (await client.GetAsync($"{Root}/export?format=csv&role=ThirdPartyLogistics&status=Active")).Content.ReadAsByteArrayAsync()).Length);
        var chosen = Lines(await (await client.GetAsync($"{Root}/export?format=csv&columns=shortName&columns=code&search=Suzgec%20DE")).Content.ReadAsByteArrayAsync());
        Assert.Equal(2, chosen[0].Split(',').Length);
        Assert.StartsWith("Suzgec DE,", chosen[1], StringComparison.Ordinal);
        var xlsx = await client.GetAsync($"{Root}/export?format=xlsx");
        Assert.Equal("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", xlsx.Content.Headers.ContentType!.MediaType);

        await RefusedAsync(await client.GetAsync($"{Root}/export?format=csv&role=Supplier"), HttpStatusCode.BadRequest, BusinessPartnerErrorCodes.RoleUnknown);
        await RefusedAsync(await client.GetAsync($"{Root}/export?format=csv&status=Gone"), HttpStatusCode.BadRequest, BusinessPartnerErrorCodes.StatusUnknown);
        await RefusedAsync(await client.GetAsync($"{Root}/export?format=csv&orderBy=tenantId"), HttpStatusCode.BadRequest, BusinessPartnerErrorCodes.ValidationFailed);
        await RefusedAsync(await client.GetAsync($"{Root}/export?format=pdf"), HttpStatusCode.BadRequest, ListExportContract.FormatInvalidCode);
        // No format = csv (the list export contract's default).
        Assert.StartsWith("text/csv", (await client.GetAsync($"{Root}/export")).Content.Headers.ContentType!.ToString(), StringComparison.Ordinal);
        foreach (var column in new[] { "taxNumber", "taxNumberMasked", "contacts", "addressLine", "tenantId" })
            await RefusedAsync(await client.GetAsync($"{Root}/export?format=csv&columns={column}"), HttpStatusCode.BadRequest, ListExportContract.ColumnsInvalidCode);
    }

    [Fact]
    public async Task AC16_the_export_is_handed_to_the_central_trail_as_a_data_export_without_a_row_count()
    {
        var correlation = Guid.NewGuid();
        var request = new HttpRequestMessage(HttpMethod.Get, $"{Root}/export?format=csv");
        request.Headers.Add("X-Correlation-Id", correlation.ToString("D"));
        Assert.Equal(HttpStatusCode.OK, (await Steward().SendAsync(request)).StatusCode);

        var forwarded = Assert.Single(host.Audit.Forwarded, x => x.CorrelationId == correlation);
        Assert.Equal("BusinessPartnerRegisterExport", forwarded.RequestType);
        Assert.Equal((int)AuditCategory.DataExport, forwarded.Category);
        Assert.Equal((int)AuditOperation.Export, forwarded.Operation);
        Assert.Equal("BusinessPartner", forwarded.EntityType);
        Assert.Equal("business-partner-master", forwarded.SourceModule);
        Assert.Null(forwarded.EntityId);
        Assert.Null(forwarded.Metadata);
    }

    [Fact]
    public async Task AC16_more_rows_than_the_cap_is_413_export_too_large_and_no_partial_file()
    {
        // 50 001 partners of one tenant, written straight to Mongo (the API would take minutes).
        var tenant = Guid.NewGuid();
        var template = NewPartner("Cok Buyuk");
        template.TenantId = tenant;
        template.Code = "GMG-BPT-000000";
        var documents = Enumerable.Range(0, ListExportContract.MaxRows + 1).Select(i =>
        {
            var document = template.ToBsonDocument();
            document["_id"] = new BsonBinaryData(Guid.NewGuid(), GuidRepresentation.Standard);
            document["Code"] = $"GMG-BPT-{800000 + i:D6}";
            document["ShortName"] = $"Cok Buyuk {i}";
            document["ShortNameNormalized"] = $"COK BUYUK {i}";
            document.Remove("TaxNumber");
            document.Remove("TaxNumberNormalized");
            return document;
        }).ToList();
        await Repository().WhenIndexesReadyAsync();
        await Documents.InsertManyAsync(documents, new InsertManyOptions { IsOrdered = false });

        var client = Steward(tenant);
        var response = await client.GetAsync($"{Root}/export?format=csv");

        await RefusedAsync(response, HttpStatusCode.RequestEntityTooLarge, BusinessPartnerErrorCodes.ExportTooLarge);
        Assert.Equal("application/json", response.Content.Headers.ContentType!.MediaType);
        // One row fewer fits.
        await Documents.DeleteOneAsync(TenantDocuments(tenant));
        var whole = await client.GetAsync($"{Root}/export?format=csv");
        Assert.Equal(HttpStatusCode.OK, whole.StatusCode);
        Assert.Equal(ListExportContract.MaxRows + 1, Lines(await whole.Content.ReadAsByteArrayAsync()).Length);
        await Documents.DeleteManyAsync(TenantDocuments(tenant));
    }

    // ═══ WP F-1 — every refusal of the eight endpoints is one body with at least one code ══════════════════════

    [Fact]
    public async Task F1_a_validator_refusal_carries_its_code_and_no_value()
    {
        var client = Steward();
        const string marker = "ZZ-REJECTED-VALUE-ZZ";
        var body = Body("K", legalName: "L", taxNumber: marker + "_", country: marker);

        var response = await PostAsync(client, Root, body);

        await RefusedAsync(response, HttpStatusCode.BadRequest, BusinessPartnerErrorCodes.ValidationFailed);
        var envelope = await Envelope.ReadAsync(response);
        Assert.Equal(["data", "errorCodes", "errors", "isSuccessful", "statusCode"], envelope.EnumerateObject().Select(x => x.Name).Order(StringComparer.Ordinal));
        Assert.Equal([BusinessPartnerErrorCodes.ValidationFailed], envelope.GetProperty("errorCodes").EnumerateArray().Select(x => x.GetProperty("code").GetString()));
        Assert.True(envelope.GetProperty("errors").GetArrayLength() >= 4);
        Assert.DoesNotContain(marker, envelope.GetRawText(), StringComparison.Ordinal);
        Assert.DoesNotContain("MDM_BP_", string.Join("|", envelope.GetProperty("errors").EnumerateArray().Select(x => x.GetString())), StringComparison.Ordinal);
        // Two different codes in one refusal: both are named.
        var two = await Envelope.ReadAsync(await PostAsync(client, Root, Body("K", contacts: [Contact(email: null, phone: null)])));
        Assert.Equal(
            [BusinessPartnerErrorCodes.ContactInvalid, BusinessPartnerErrorCodes.ValidationFailed],
            two.GetProperty("errorCodes").EnumerateArray().Select(x => x.GetProperty("code").GetString()!).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task F1_a_request_the_framework_cannot_read_is_refused_in_the_same_body_without_the_value()
    {
        var client = Steward();
        var id = await CreatedAsync(await PostAsync(client, Root, Body("Okunamayan")));
        const string marker = "ZZ-REJECTED-VALUE-ZZ";

        foreach (var (method, url) in new[] { ("POST", Root), ("PUT", $"{Root}/{id}"), ("POST", $"{Root}/{id}/deactivate"), ("POST", $"{Root}/{id}/activate") })
        {
            foreach (var content in new[] { $"{{ \"expectedVersion\": \"{marker}\"", $"{{ \"expectedVersion\": \"{marker}\" }}", "", "null" })
            {
                var request = new HttpRequestMessage(new HttpMethod(method), url) { Content = new StringContent(content, Encoding.UTF8, "application/json") };
                var response = await client.SendAsync(request);
                await RefusedAsync(response, HttpStatusCode.BadRequest, BusinessPartnerErrorCodes.ValidationFailed);
                Assert.DoesNotContain(marker, await response.Content.ReadAsStringAsync(), StringComparison.Ordinal);
            }
        }

        var query = await client.GetAsync($"{Root}?page={marker}");
        await RefusedAsync(query, HttpStatusCode.BadRequest, BusinessPartnerErrorCodes.ValidationFailed);
        Assert.DoesNotContain(marker, await query.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal(0, (await RawAsync(id))["Version"].AsInt32);
    }

    // ── helpers ────────────────────────────────────────────────────────────────────────────────────────────────

    private IMongoCollection<BsonDocument> Documents => host.Database.GetCollection<BsonDocument>(BusinessPartnerRepository.CollectionName);

    private static FilterDefinition<BsonDocument> TenantDocuments(Guid tenant)
        => Builders<BsonDocument>.Filter.Eq("TenantId", new BsonBinaryData(tenant, GuidRepresentation.Standard));

    private HttpClient Client(string? token)
    {
        var client = Current.Factory.CreateClient();
        if (token is not null) client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    /// <summary>A user of the tenant who holds all six keys.</summary>
    private HttpClient Steward(Guid? tenant = null) => Client(host.Token(tenant ?? _tenant, _user, All));

    private static Dictionary<string, object?> Body(
        string shortName, string? legalName = null, string? taxNumber = null, int? expectedVersion = null,
        object?[]? contacts = null, string?[]? roles = null, bool withRoles = true, string country = "TR", string city = "İstanbul")
    {
        var body = new Dictionary<string, object?>
        {
            ["legalName"] = legalName ?? shortName + " Anonim Şirketi",
            ["shortName"] = shortName,
            ["taxNumber"] = taxNumber,
            ["address"] = new Dictionary<string, object?>
            {
                ["countryCode"] = country, ["city"] = city, ["district"] = District, ["addressLine"] = AddressLine, ["postalCode"] = PostalCode
            },
            ["contacts"] = contacts,
            ["roles"] = withRoles ? roles ?? ["ThirdPartyLogistics"] : null
        };
        if (expectedVersion is { } version) body["expectedVersion"] = version;
        return body;
    }

    private static Dictionary<string, object?> Contact(
        string name = ContactName, string? email = ContactEmail, string? phone = ContactPhone, string type = "Operations") => new()
    {
        ["type"] = type, ["name"] = name, ["email"] = email, ["phone"] = phone
    };

    private static Dictionary<string, object?> Status(int expectedVersion, string? reason = Reason) => new()
    {
        ["reason"] = reason, ["expectedVersion"] = expectedVersion
    };

    private static Task<HttpResponseMessage> PostAsync(HttpClient client, string url, object body) => SendAsync(client, HttpMethod.Post, url, body);

    private static Task<HttpResponseMessage> PutAsync(HttpClient client, string url, object body) => SendAsync(client, HttpMethod.Put, url, body);

    private static Task<HttpResponseMessage> SendAsync(HttpClient client, HttpMethod method, string url, object? body)
        => client.SendAsync(new HttpRequestMessage(method, url) { Content = body is null ? null : Envelope.Json(body) });

    private static async Task<Guid> CreatedAsync(HttpResponseMessage response)
    {
        Assert.True(response.StatusCode == HttpStatusCode.Created, $"{(int)response.StatusCode}: {await response.Content.ReadAsStringAsync()}");
        return (await Envelope.ReadAsync(response)).GetProperty("data").GetGuid();
    }

    /// <summary>WP F-1 (c): the one refusal body — no data, the status, at least one sentence, and the code.</summary>
    private static async Task RefusedAsync(HttpResponseMessage response, HttpStatusCode status, string code)
    {
        var text = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == status, $"expected {(int)status} {code}, got {(int)response.StatusCode}: {text}");
        var body = JsonDocument.Parse(text).RootElement;
        Assert.Equal(JsonValueKind.Null, body.GetProperty("data").ValueKind);
        Assert.Equal((int)status, body.GetProperty("statusCode").GetInt32());
        Assert.False(body.GetProperty("isSuccessful").GetBoolean());
        Assert.True(body.GetProperty("errors").GetArrayLength() >= 1);
        Assert.Contains(code, body.GetProperty("errorCodes").EnumerateArray().Select(x => x.GetProperty("code").GetString()));
    }

    private static async Task<JsonElement> DetailAsync(HttpClient client, Guid id)
    {
        var response = await client.GetAsync($"{Root}/{id}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await Envelope.ReadAsync(response)).GetProperty("data");
    }

    private static async Task<JsonElement> ListAsync(HttpClient client, string query)
    {
        var response = await client.GetAsync(Root + query);
        Assert.True(response.StatusCode == HttpStatusCode.OK, $"{(int)response.StatusCode}: {await response.Content.ReadAsStringAsync()}");
        return (await Envelope.ReadAsync(response)).GetProperty("data");
    }

    /// <summary>The ids of the list, in the list's order (the default order is the short name).</summary>
    private static async Task<List<Guid>> IdsAsync(HttpClient client, string query)
        => (await ListAsync(client, query)).GetProperty("items").EnumerateArray().Select(x => x.GetProperty("id").GetGuid()).ToList();

    private static string[] Lines(byte[] csv)
        => Encoding.UTF8.GetString(csv).TrimStart('﻿').Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

    private static void AssertNone(string text, params string[] values)
    {
        foreach (var value in values)
        {
            Assert.DoesNotContain(value, text, StringComparison.Ordinal);
            Assert.DoesNotContain(JsonSerializer.Serialize(value).Trim('"'), text, StringComparison.Ordinal);
        }
    }

    private async Task<BsonDocument> RawAsync(Guid id)
        => await Documents.Find(new BsonDocument("_id", new BsonBinaryData(id, GuidRepresentation.Standard))).SingleAsync();

    private BusinessPartnerRepository Repository() => new(host.Database, new FixedTenant(_tenant));

    private Task<IReadOnlyList<BusinessPartnerHistoryEntry>> HistoryAsync(Guid id)
        => new BusinessPartnerHistoryRepository(host.Database, new FixedTenant(_tenant)).GetByBusinessPartnerAsync(id);

    private static int _storeCodes = 700000;

    private static BusinessPartner NewPartner(string shortName, string? taxNumber = null, string? code = null, string country = "TR") => new()
    {
        Code = code ?? $"GMG-BPT-{Interlocked.Increment(ref _storeCodes):D6}",
        LegalName = shortName + " A.S.",
        ShortName = shortName,
        LegalNameNormalized = BusinessPartner.Normalize(shortName + " A.S."),
        ShortNameNormalized = BusinessPartner.Normalize(shortName),
        TaxNumber = taxNumber,
        TaxNumberNormalized = BusinessPartner.NormalizeTaxNumber(taxNumber),
        Address = new BusinessPartnerAddress { CountryCode = country, City = "Izmir" },
        Roles = [new BusinessPartnerRoleAssignment { Role = "ThirdPartyLogistics", AssignedAt = DateTimeOffset.UtcNow }]
    };

    private static BusinessPartnerHistoryEntry Entry(string eventType) => new()
    {
        EventType = eventType,
        CorrelationId = "store-test",
        OccurredAt = DateTime.UtcNow
    };

    private sealed class FixedTenant(Guid tenantId) : ITenantContext
    {
        public Guid TenantId { get; private set; } = tenantId;
        public bool IsResolved => true;
        public void SetTenant(Guid tenantId) => TenantId = tenantId;
    }
}
