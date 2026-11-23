using System.Text.Json;
using Diten.MdmService.Application.Contracts.Audit;
using Diten.MdmService.Application.Contracts.RecordCodes;
using Diten.MdmService.Application.Features.BusinessPartner;
using Diten.MdmService.Application.Features.BusinessPartner.Commands;
using Diten.MdmService.Application.Features.BusinessPartner.Handlers.CommandHandlers;
using Diten.MdmService.Application.Features.BusinessPartner.Handlers.QueryHandlers;
using Diten.MdmService.Application.Features.BusinessPartner.Queries;
using Diten.MdmService.Domain.Entities;
using Diten.MdmService.Domain.Repositories;
using Diten.Shared.Core;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;
using static Diten.MdmService.Application.Tests.BusinessPartners.BusinessPartnerTestData;

namespace Diten.MdmService.Application.Tests.BusinessPartners;

/// <summary>
/// MOD-0049-FU01 — the four command handlers and the single read, on an in-memory store that keeps whatever a handler
/// hands it and a record-code port the test drives. The production store, pipeline and HTTP surface are measured in
/// Diten.MdmService.Api.Tests/BusinessPartnerHttpTests.
/// </summary>
public sealed class BusinessPartnerCommandTests
{
    private const string Actor = "0b0d5b0e-0000-4000-8000-000000000001";
    private const string Reason = "Contract ended in November.";

    private readonly InMemoryBusinessPartnerRepository _store = new();
    private readonly FakeRecordCodeAllocator _codes = new();

    private Task<Response<Guid>> CreateAsync(CreateBusinessPartnerCommand command)
        => new CreateBusinessPartnerHandler(_store, _codes, NullLogger<CreateBusinessPartnerHandler>.Instance).Handle(command, default);

    private async Task<BusinessPartner> SeedAsync(string shortName = ShortName, string? taxNumber = TaxNumber)
    {
        var created = await CreateAsync(new CreateBusinessPartnerCommand(CreateRequest(shortName: shortName, taxNumber: taxNumber), Actor));
        Assert.True(created.IsSuccessful);
        return _store.Partners.Single(x => x.Id == created.Data);
    }

    private Task<Response<NoContent>> UpdateAsync(UpdateBusinessPartnerCommand command)
        => new UpdateBusinessPartnerHandler(_store).Handle(command, default);

    private Task<Response<NoContent>> DeactivateAsync(Guid id, int? version, DeactivateBusinessPartnerCommand? command = null)
        => new DeactivateBusinessPartnerHandler(_store).Handle(
            command ?? new DeactivateBusinessPartnerCommand(id, new BusinessPartnerStatusChangeRequest(Reason, version), Actor), default);

    private Task<Response<NoContent>> ActivateAsync(Guid id, int? version, ActivateBusinessPartnerCommand? command = null)
        => new ActivateBusinessPartnerHandler(_store).Handle(
            command ?? new ActivateBusinessPartnerCommand(id, new BusinessPartnerStatusChangeRequest(Reason, version), Actor), default);

    private static void Refused<T>(Response<T> response, string code)
    {
        Assert.False(response.IsSuccessful);
        Assert.Equal(code, response.Errors[0]);
        Assert.Equal(BusinessPartnerErrorCodes.StatusOf(code), response.StatusCode);
    }

    // ── AC-2 / AC-3 — create ────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC02_create_makes_an_active_partner_at_version_zero_with_one_created_entry()
    {
        var response = await CreateAsync(new CreateBusinessPartnerCommand(CreateRequest(), Actor, Guid.NewGuid().ToString("D")));

        Assert.Equal(201, response.StatusCode);
        var partner = Assert.Single(_store.Partners);
        Assert.Equal(response.Data, partner.Id);
        Assert.Equal("Active", partner.Status);
        Assert.Equal(0, partner.Version);
        Assert.Equal(Actor, partner.CreatedBy);
        Assert.Equal("KUZEY LOJISTIK", partner.ShortNameNormalized);
        Assert.Equal(TaxNumber, partner.TaxNumberNormalized);
        var role = Assert.Single(partner.Roles);
        Assert.Equal("ThirdPartyLogistics", role.Role);
        Assert.Equal(Actor, role.AssignedBy);
        var contact = Assert.Single(partner.Contacts);
        Assert.NotEqual(Guid.Empty, contact.ContactId);
        Assert.Equal(ContactEmail, contact.Email);
        var entry = Assert.Single(_store.History);
        Assert.Equal(BusinessPartnerHistoryEntry.EventCreated, entry.EventType);
        Assert.Equal(Actor, entry.Actor);
    }

    [Fact]
    public async Task AC03_the_code_is_asked_once_from_the_shared_service_group_scoped_BPT_keyed_by_the_new_id()
    {
        var response = await CreateAsync(new CreateBusinessPartnerCommand(CreateRequest(), Actor));

        var call = Assert.Single(_codes.Calls);
        Assert.Equal(RecordCodePrefixScope.Group, call.Scope);
        Assert.Null(call.LegalEntityId);
        Assert.Equal("BPT", call.RecordType);
        Assert.Equal(response.Data.ToString("D"), call.IdempotencyKey);
        var partner = Assert.Single(_store.Partners);
        Assert.Equal("GMG-BPT-000001", partner.Code);
        Assert.Matches(@"^[A-Z]{2,5}-BPT-\d{6,}$", partner.Code);
    }

    [Fact]
    public async Task AC03_a_permission_refusal_of_the_code_service_is_the_creates_403_and_nothing_is_written()
    {
        _codes.Answer = () => RecordCodeAllocationResult.PermissionMissing("RECORD_CODE_PERMISSION_MISSING");

        Refused(await CreateAsync(new CreateBusinessPartnerCommand(CreateRequest(), Actor)), BusinessPartnerErrorCodes.RecordCodePermissionMissing);

        Assert.Empty(_store.Partners);
        Assert.Empty(_store.History);
    }

    public static TheoryData<string, Func<RecordCodeAllocationResult>> NoCode => new()
    {
        { "409 GROUP_PREFIX_MISSING", () => RecordCodeAllocationResult.Unavailable("GROUP_PREFIX_MISSING") },
        { "403 RECORD_CODE_FORBIDDEN", () => RecordCodeAllocationResult.Unavailable("RECORD_CODE_FORBIDDEN") },
        // INT-MAIN-SYNC-01: the shared port classifies these two as PermissionMissing / LegalEntityUnknown (MOD-0289); for a
        // business partner they stay "no code" (503), as before the merge.
        { "403 LEGAL_ENTITY_READ_PERMISSION_MISSING", () => RecordCodeAllocationResult.PermissionMissing("LEGAL_ENTITY_READ_PERMISSION_MISSING") },
        { "404 LEGAL_ENTITY_NOT_FOUND", () => RecordCodeAllocationResult.LegalEntityUnknown() },
        { "422 RECORD_TYPE_UNKNOWN", () => RecordCodeAllocationResult.Unavailable("RECORD_TYPE_UNKNOWN") },
        { "401", () => RecordCodeAllocationResult.Unavailable("RECORD_CODE_UNAUTHENTICATED") },
        { "503", () => RecordCodeAllocationResult.Unavailable("RECORD_CODE_UNAVAILABLE") },
        { "500 without a reason", () => RecordCodeAllocationResult.Unavailable() },
        { "unreachable / not wired", () => RecordCodeAllocationResult.Unavailable("RECORD_CODE_PORT_NOT_BOUND") },
        { "successful without a code", () => new RecordCodeAllocationResult(RecordCodeAllocationOutcome.Allocated) },
        { "a code of another type", () => RecordCodeAllocationResult.Allocated("GMG-BNK-000001", 1) },
        { "a code without a prefix", () => RecordCodeAllocationResult.Allocated("BPT-000001", 1) },
        { "a short sequence", () => RecordCodeAllocationResult.Allocated("GMG-BPT-01", 1) },
        { "timeout", () => throw new TimeoutException("The record code service did not answer.") },
        { "broken connection", () => throw new HttpRequestException("connection refused") }
    };

    [Theory]
    [MemberData(nameof(NoCode))]
    public async Task AC03_any_other_answer_of_the_code_service_is_503_with_no_record_no_history_and_no_made_up_code(
        string answer, Func<RecordCodeAllocationResult> allocate)
    {
        Assert.True(answer.Length > 0);
        _codes.Answer = allocate;

        Refused(await CreateAsync(new CreateBusinessPartnerCommand(CreateRequest(), Actor)), BusinessPartnerErrorCodes.RecordCodeUnavailable);

        Assert.Empty(_store.Partners);
        Assert.Empty(_store.History);
    }

    [Fact]
    public async Task AC04_a_short_name_or_tax_number_another_partner_has_is_refused_before_a_code_is_asked()
    {
        await SeedAsync();
        Refused(await CreateAsync(new CreateBusinessPartnerCommand(CreateRequest(shortName: " kuzey  LOJİSTİK ", taxNumber: null), Actor)),
            BusinessPartnerErrorCodes.ShortNameDuplicate);
        Refused(await CreateAsync(new CreateBusinessPartnerCommand(CreateRequest(shortName: "Other", taxNumber: "614-012 345 21"), Actor)),
            BusinessPartnerErrorCodes.TaxNumberDuplicate);
        // The same tax number in another country is another partner.
        Assert.True((await CreateAsync(new CreateBusinessPartnerCommand(CreateRequest(shortName: "Other", countryCode: "DE"), Actor))).IsSuccessful);
        Assert.Equal(2, _codes.Calls.Count);
    }

    [Theory]
    [InlineData(BusinessPartnerWriteOutcome.DuplicateShortName, BusinessPartnerErrorCodes.ShortNameDuplicate)]
    [InlineData(BusinessPartnerWriteOutcome.DuplicateTaxNumber, BusinessPartnerErrorCodes.TaxNumberDuplicate)]
    [InlineData(BusinessPartnerWriteOutcome.DuplicateCode, BusinessPartnerErrorCodes.RecordCodeUnavailable)]
    [InlineData(BusinessPartnerWriteOutcome.Unavailable, BusinessPartnerErrorCodes.StoreUnavailable)]
    [InlineData(BusinessPartnerWriteOutcome.Ambiguous, BusinessPartnerErrorCodes.StoreUnavailable)]
    public async Task AC04_the_stores_own_refusal_of_a_create_is_a_named_answer(BusinessPartnerWriteOutcome outcome, string code)
    {
        _store.ForcedOutcome = outcome;
        Refused(await CreateAsync(new CreateBusinessPartnerCommand(CreateRequest(), Actor)), code);
    }

    // ── AC-3 / AC-5 / AC-6 / AC-7 — update ─────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC03_AC07_an_update_never_changes_the_code_the_roles_the_status_or_the_creator()
    {
        var before = await SeedAsync();
        var (code, role, createdBy) = (before.Code, before.Roles.Single().Role, before.CreatedBy);

        var response = await UpdateAsync(new UpdateBusinessPartnerCommand(
            before.Id, UpdateRequest(0, shortName: "Kuzey Lojistik Yeni", legalName: "Yeni Unvan A.Ş."), "another-user"));

        Assert.Equal(204, response.StatusCode);
        // The in-memory store keeps the handler's proposed partner whole: what is asserted here is what the HANDLER built.
        var after = _store.Partners.Single();
        Assert.Equal(code, after.Code);
        Assert.Equal(role, Assert.Single(after.Roles).Role);
        Assert.Equal("Active", after.Status);
        Assert.Equal(createdBy, after.CreatedBy);
        Assert.Equal("another-user", after.UpdatedBy);
        Assert.Equal("Kuzey Lojistik Yeni", after.ShortName);
        Assert.Equal(1, after.Version);
        Assert.Equal([BusinessPartnerHistoryEntry.EventCreated, BusinessPartnerHistoryEntry.EventUpdated], _store.History.Select(x => x.EventType));
    }

    [Fact]
    public async Task AC05_an_update_on_an_older_version_is_a_conflict_and_writes_nothing()
    {
        var partner = await SeedAsync();
        Assert.Equal(204, (await UpdateAsync(new UpdateBusinessPartnerCommand(partner.Id, UpdateRequest(0, legalName: "First Edit")))).StatusCode);

        Refused(await UpdateAsync(new UpdateBusinessPartnerCommand(partner.Id, UpdateRequest(0, legalName: "Second Edit"))),
            BusinessPartnerErrorCodes.VersionConflict);

        Assert.Equal("First Edit", _store.Partners.Single().LegalName);
        Assert.Equal(1, _store.Partners.Single().Version);
        Assert.Equal(2, _store.History.Count);
    }

    [Fact]
    public async Task AC06_an_inactive_partner_is_read_only_until_it_is_activated()
    {
        var partner = await SeedAsync();
        Assert.Equal(204, (await DeactivateAsync(partner.Id, 0)).StatusCode);

        Refused(await UpdateAsync(new UpdateBusinessPartnerCommand(partner.Id, UpdateRequest(1, legalName: "Edited While Inactive"))),
            BusinessPartnerErrorCodes.Inactive);
        Assert.Equal(LegalName, _store.Partners.Single().LegalName);

        Assert.Equal(204, (await ActivateAsync(partner.Id, 1)).StatusCode);
        Assert.Equal(204, (await UpdateAsync(new UpdateBusinessPartnerCommand(partner.Id, UpdateRequest(2, legalName: "Edited After")))).StatusCode);
    }

    [Fact]
    public async Task AC09_a_partner_that_is_not_there_is_404_for_every_command()
    {
        var id = Guid.NewGuid();
        Refused(await UpdateAsync(new UpdateBusinessPartnerCommand(id, UpdateRequest(0))), BusinessPartnerErrorCodes.NotFound);
        Refused(await DeactivateAsync(id, 0), BusinessPartnerErrorCodes.NotFound);
        Refused(await ActivateAsync(id, 0), BusinessPartnerErrorCodes.NotFound);
    }

    [Fact]
    public async Task AC04_an_update_to_a_name_or_tax_number_another_partner_has_is_refused()
    {
        var first = await SeedAsync();
        var second = await SeedAsync("Güney Depo", "9990001112");

        Refused(await UpdateAsync(new UpdateBusinessPartnerCommand(second.Id, UpdateRequest(0, shortName: "KUZEY lojistik", taxNumber: "9990001112"))),
            BusinessPartnerErrorCodes.ShortNameDuplicate);
        Refused(await UpdateAsync(new UpdateBusinessPartnerCommand(second.Id, UpdateRequest(0, shortName: "Güney Depo", taxNumber: TaxNumber))),
            BusinessPartnerErrorCodes.TaxNumberDuplicate);
        // Its own name and number are not "another partner's".
        Assert.Equal(204, (await UpdateAsync(new UpdateBusinessPartnerCommand(first.Id, UpdateRequest(0)))).StatusCode);
    }

    [Fact]
    public async Task An_update_writes_contacts_contact_by_contact()
    {
        var partner = await SeedAsync();
        var kept = partner.Contacts.Single();
        var second = (await UpdateThenReadAsync(partner.Id, 0,
            [new(kept.ContactId, kept.Type, kept.Name, kept.Email, kept.Phone), new(null, "Finance", "Ece Kaya", "ECE@Kuzey.Example", null)])).Contacts;
        var changes = _store.LastContactChanges!;
        Assert.Empty(changes.Removed);
        Assert.Empty(changes.Changed);
        Assert.Equal("ece@kuzey.example", Assert.Single(changes.Added).Email);
        Assert.Equal(2, second.Count);

        // Edit the first, drop the second, and a contact whose id the partner does not have is a new one.
        var afterEdit = await UpdateThenReadAsync(partner.Id, 1,
            [new(kept.ContactId, kept.Type, "Deniz Y. Demir", kept.Email, kept.Phone), new(Guid.NewGuid(), "Other", "Yeni Kişi", null, "+90 555 000 00 00")]);
        changes = _store.LastContactChanges!;
        Assert.Equal([second[1].ContactId], changes.Removed);
        Assert.Equal(kept.ContactId, Assert.Single(changes.Changed).ContactId);
        Assert.Single(changes.Added);
        Assert.Equal(2, afterEdit.Contacts.Count);
        Assert.Contains("Contacts", _store.History.Last().ChangedFields);

        async Task<BusinessPartner> UpdateThenReadAsync(Guid id, int version, BusinessPartnerContactDto[] contacts)
        {
            Assert.Equal(204, (await UpdateAsync(new UpdateBusinessPartnerCommand(id, UpdateRequest(version, contacts: contacts)))).StatusCode);
            return _store.Partners.Single(x => x.Id == id);
        }
    }

    // ── AC-6 — the status machine ───────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task AC06_deactivate_and_activate_move_the_status_once_and_refuse_the_status_it_already_has()
    {
        var partner = await SeedAsync();

        Refused(await ActivateAsync(partner.Id, 0), BusinessPartnerErrorCodes.AlreadyActive);
        Assert.Equal(204, (await DeactivateAsync(partner.Id, 0)).StatusCode);
        Assert.Equal("Inactive", partner.Status);
        Assert.Equal(Reason, partner.StatusReason);
        Assert.Equal(Actor, partner.StatusChangedBy);
        Assert.Equal(1, partner.Version);
        Refused(await DeactivateAsync(partner.Id, 1), BusinessPartnerErrorCodes.AlreadyInactive);
        Assert.Equal(204, (await ActivateAsync(partner.Id, 1)).StatusCode);
        Assert.Equal("Active", partner.Status);
        Assert.Equal(2, partner.Version);

        Assert.Equal(
            [BusinessPartnerHistoryEntry.EventCreated, BusinessPartnerHistoryEntry.EventDeactivated, BusinessPartnerHistoryEntry.EventActivated],
            _store.History.Select(x => x.EventType));
        var deactivated = _store.History[1];
        Assert.Equal(["Status"], deactivated.ChangedFields);
        Assert.Equal("Active", deactivated.ValuesBefore["Status"]);
        Assert.Equal("Inactive", deactivated.ValuesAfter["Status"]);
        Assert.Equal(Reason, deactivated.Reason);
    }

    [Fact]
    public async Task AC05_a_status_change_on_an_older_version_is_a_conflict_and_the_status_stays()
    {
        var partner = await SeedAsync();
        Assert.Equal(204, (await UpdateAsync(new UpdateBusinessPartnerCommand(partner.Id, UpdateRequest(0, legalName: "Edited")))).StatusCode);

        Refused(await DeactivateAsync(partner.Id, 0), BusinessPartnerErrorCodes.VersionConflict);

        Assert.Equal("Active", _store.Partners.Single().Status);
        Assert.Equal(1, _store.Partners.Single().Version);
    }

    // ── AC-11 — what each trail holds (AUD-001 §3, F-11) ────────────────────────────────────────────────────────

    [Fact]
    public void AC11_every_command_is_auditable_and_reports_under_the_business_partner_identity()
    {
        var id = Guid.NewGuid();
        var status = new BusinessPartnerStatusChangeRequest(Reason, 0);
        (object Command, AuditOperation Operation)[] commands =
        [
            (new CreateBusinessPartnerCommand(CreateRequest()), AuditOperation.Create),
            (new UpdateBusinessPartnerCommand(id, UpdateRequest(0)), AuditOperation.Update),
            (new DeactivateBusinessPartnerCommand(id, status), AuditOperation.Deactivate),
            (new ActivateBusinessPartnerCommand(id, status), AuditOperation.Activate)
        ];
        foreach (var (command, operation) in commands)
        {
            Assert.IsAssignableFrom<IAuditableCommand>(command);
            Assert.IsAssignableFrom<IAuditDetailsProvider>(command);
            var metadata = Assert.IsAssignableFrom<IAuditMetadataProvider>(command).GetAuditMetadata();
            Assert.Equal(AuditCategory.MasterData, metadata.Category);
            Assert.Equal(operation, metadata.Operation);
            Assert.Equal("BusinessPartner", metadata.EntityType);
            Assert.Equal("business-partner-master", metadata.SourceModule);
        }
    }

    [Fact]
    public async Task AC11_the_central_detail_of_a_create_names_personal_fields_and_the_two_names_but_never_carries_their_values()
    {
        var command = new CreateBusinessPartnerCommand(CreateRequest(), Actor);
        Assert.True((await CreateAsync(command)).IsSuccessful);

        var details = command.AuditDetails;
        Assert.Null(details.BeforeState);
        Assert.Equal("GMG-BPT-000001", details.AfterState!["Code"]);
        Assert.Equal("TR", details.AfterState["CountryCode"]);
        Assert.Equal("İstanbul", details.AfterState["City"]);
        Assert.Equal("Active", details.AfterState["Status"]);
        Assert.Equal(["ThirdPartyLogistics"], Assert.IsType<string[]>(details.AfterState["Roles"]));
        Assert.Equal(
            ["Address.AddressLine", "Address.District", "Address.PostalCode", "Contacts", "LegalName", "ShortName", "TaxNumber"],
            Assert.IsType<string[]>(details.Metadata["FilledFields"]).Order(StringComparer.Ordinal));
        AssertCarriesNoValueOf(Json(details), [.. PersonalValues, LegalName, ShortName]);
    }

    [Fact]
    public async Task AC11_the_central_detail_of_an_update_is_field_names_with_values_only_for_country_and_city()
    {
        var partner = await SeedAsync();
        var kept = partner.Contacts.Single();
        var command = new UpdateBusinessPartnerCommand(partner.Id, new BusinessPartnerWriteRequest
        {
            LegalName = "Yeni Unvan Anonim Şirketi",
            ShortName = "Yeni Kısa Ad",
            TaxNumber = "5550009998877",
            Address = new BusinessPartnerAddressDto("TR", "Ankara", "Çankaya", "Yeni Sokak No 2", "ZQ06 7XK"),
            Contacts = [new(kept.ContactId, kept.Type, "Selin Aksoy", "selin.aksoy@kuzey.example", "+90 312 555 02 02")],
            ExpectedVersion = 0
        }, Actor);
        Assert.Equal(204, (await UpdateAsync(command)).StatusCode);

        var details = command.AuditDetails;
        Assert.Equal(
            ["Address.AddressLine", "Address.City", "Address.District", "Address.PostalCode", "Contacts", "LegalName", "ShortName", "TaxNumber"],
            Assert.IsType<string[]>(details.Metadata["ChangedFields"]).Order(StringComparer.Ordinal));
        Assert.Equal(["City"], details.BeforeState!.Keys);
        Assert.Equal("İstanbul", details.BeforeState["City"]);
        Assert.Equal("Ankara", details.AfterState!["City"]);
        AssertCarriesNoValueOf(Json(details),
        [
            .. PersonalValues, LegalName, ShortName, "Yeni Unvan Anonim Şirketi", "Yeni Kısa Ad", "5550009998877", "Çankaya",
            "Yeni Sokak No 2", "ZQ06 7XK", "Selin Aksoy", "selin.aksoy@kuzey.example", "+90 312 555 02 02"
        ]);
    }

    [Fact]
    public async Task AC11_the_central_detail_of_a_status_change_is_the_two_statuses_and_the_reason()
    {
        var partner = await SeedAsync();
        var command = new DeactivateBusinessPartnerCommand(partner.Id, new BusinessPartnerStatusChangeRequest($"  {Reason} ", 0), Actor);
        Assert.Equal(204, (await DeactivateAsync(partner.Id, 0, command)).StatusCode);

        Assert.Equal("Active", command.AuditDetails.BeforeState!["Status"]);
        Assert.Equal("Inactive", command.AuditDetails.AfterState!["Status"]);
        Assert.Equal(Reason, command.AuditDetails.Metadata["Reason"]);
    }

    [Fact]
    public async Task AC11_the_local_history_holds_the_two_names_as_values_and_no_personal_value()
    {
        var partner = await SeedAsync();
        var kept = partner.Contacts.Single();
        Assert.Equal(204, (await UpdateAsync(new UpdateBusinessPartnerCommand(partner.Id, new BusinessPartnerWriteRequest
        {
            LegalName = "Yeni Unvan Anonim Şirketi",
            ShortName = "Yeni Kısa Ad",
            TaxNumber = "5550009998877",
            Address = new BusinessPartnerAddressDto("DE", "Berlin", "Mitte", "Neue Strasse 2", "ZQ10 5XK"),
            Contacts = [new(kept.ContactId, kept.Type, "Selin Aksoy", "selin.aksoy@kuzey.example", null)],
            ExpectedVersion = 0
        }, Actor))).StatusCode);

        var created = _store.History[0];
        Assert.Equal(LegalName, created.ValuesAfter["LegalName"]);
        Assert.Equal(ShortName, created.ValuesAfter["ShortName"]);
        Assert.Equal("ThirdPartyLogistics", created.ValuesAfter["Role"]);
        Assert.Contains("TaxNumber", created.ChangedFields);
        Assert.Contains("Contacts", created.ChangedFields);
        var updated = _store.History[1];
        Assert.Equal(LegalName, updated.ValuesBefore["LegalName"]);
        Assert.Equal("Yeni Unvan Anonim Şirketi", updated.ValuesAfter["LegalName"]);
        Assert.Equal(ShortName, updated.ValuesBefore["ShortName"]);
        Assert.Equal("Yeni Kısa Ad", updated.ValuesAfter["ShortName"]);
        Assert.Equal("TR", updated.ValuesBefore["CountryCode"]);
        Assert.Equal("DE", updated.ValuesAfter["CountryCode"]);
        Assert.Equal("Berlin", updated.ValuesAfter["City"]);
        // Only the fields the trail may hold a value of.
        Assert.All(_store.History, entry =>
        {
            Assert.All(entry.ValuesBefore.Keys.Concat(entry.ValuesAfter.Keys),
                key => Assert.Contains(key, BusinessPartnerHistoryEntry.ValueFields));
            AssertCarriesNoValueOf(JsonSerializer.Serialize(entry),
            [
                .. PersonalValues, "5550009998877", "Mitte", "Neue Strasse 2", "ZQ10 5XK", "Selin Aksoy", "selin.aksoy@kuzey.example"
            ]);
        });
    }

    // ── AC-12 — the single read masks the tax number unless the caller may edit ──────────────────────────────────

    [Fact]
    public async Task AC12_the_single_read_shows_the_tax_number_only_to_a_caller_who_may_update()
    {
        var partner = await SeedAsync();
        var readOnly = await new GetBusinessPartnerByIdHandler(_store, new FixedPermissions("mdm.business-partners.read"))
            .Handle(new GetBusinessPartnerByIdQuery(partner.Id), default);
        Assert.Equal("6140•••••21", readOnly.Data!.TaxNumber);
        Assert.True(readOnly.Data.IsTaxNumberMasked);
        Assert.Equal("6140•••••21", readOnly.Data.TaxNumberMasked);

        var editor = await new GetBusinessPartnerByIdHandler(_store, new FixedPermissions("mdm.business-partners.update"))
            .Handle(new GetBusinessPartnerByIdQuery(partner.Id), default);
        Assert.Equal(TaxNumber, editor.Data!.TaxNumber);
        Assert.False(editor.Data.IsTaxNumberMasked);
        // The masked twin stays masked for everyone.
        Assert.Equal("6140•••••21", editor.Data.TaxNumberMasked);
        Assert.Equal(AddressLine, editor.Data.Address.AddressLine);
        Assert.Equal(ContactEmail, Assert.Single(editor.Data.Contacts).Email);
        Assert.Equal("ThirdPartyLogistics", Assert.Single(editor.Data.Roles).Role);

        Refused(await new GetBusinessPartnerByIdHandler(_store, new FixedPermissions())
            .Handle(new GetBusinessPartnerByIdQuery(Guid.NewGuid()), default), BusinessPartnerErrorCodes.NotFound);
    }

    [Fact]
    public async Task AC12_a_partner_without_a_tax_number_reads_as_null_and_not_masked()
    {
        var partner = await SeedAsync(taxNumber: null);
        Assert.Null(partner.TaxNumber);
        Assert.Null(partner.TaxNumberNormalized);
        var read = await new GetBusinessPartnerByIdHandler(_store, new FixedPermissions())
            .Handle(new GetBusinessPartnerByIdQuery(partner.Id), default);
        Assert.Null(read.Data!.TaxNumber);
        Assert.Null(read.Data.TaxNumberMasked);
        Assert.False(read.Data.IsTaxNumberMasked);
        Assert.Null(BusinessPartnerMappings.ToListItem(partner).TaxNumberMasked);
    }

    private static string Json(AuditDetails details)
        => JsonSerializer.Serialize(new { details.BeforeState, details.AfterState, details.Metadata });

    private static void AssertCarriesNoValueOf(string json, IEnumerable<string> values)
    {
        // The serializer escapes non-ASCII: compare against the escaped form too.
        foreach (var value in values)
        {
            Assert.DoesNotContain(value, json, StringComparison.Ordinal);
            Assert.DoesNotContain(JsonSerializer.Serialize(value).Trim('"'), json, StringComparison.Ordinal);
        }
    }
}
