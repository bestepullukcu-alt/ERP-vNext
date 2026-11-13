using Diten.MdmService.Application.Features.BusinessPartner;
using Diten.MdmService.Application.Features.BusinessPartner.Commands;
using Diten.MdmService.Application.Features.BusinessPartner.Queries;
using Diten.MdmService.Application.Features.BusinessPartner.Validators;
using FluentValidation;
using Xunit;
using static Diten.MdmService.Application.Tests.BusinessPartners.BusinessPartnerTestData;

namespace Diten.MdmService.Application.Tests.BusinessPartners;

/// <summary>
/// MOD-0049-FU01 §12 — every validation row, and WP F-1: each rule's message names its code, never the rejected value.
/// </summary>
public sealed class BusinessPartnerValidatorTests
{
    private static readonly CreateBusinessPartnerValidator Create = new();
    private static readonly UpdateBusinessPartnerValidator Update = new();
    private static readonly DeactivateBusinessPartnerValidator Deactivate = new();
    private static readonly ActivateBusinessPartnerValidator Activate = new();
    private static readonly GetBusinessPartnerListValidator List = new();

    private static string[] Codes<T>(IValidator<T> validator, T instance)
        => validator.Validate(instance).Errors
            .Select(x => BusinessPartnerRefusal.Read([x.ErrorMessage], 400).Codes.Single())
            .Distinct().ToArray();

    private static string[] CreateCodes(CreateBusinessPartnerRequest request) => Codes(Create, new CreateBusinessPartnerCommand(request));

    [Fact]
    public void A_complete_create_request_is_valid()
        => Assert.Empty(CreateCodes(CreateRequest()));

    [Fact]
    public void Optional_fields_may_be_absent()
        => Assert.Empty(CreateCodes(new CreateBusinessPartnerRequest
        {
            LegalName = "Ab",
            ShortName = "Ab",
            Address = new BusinessPartnerAddressDto("TR", "X", null, null, null),
            Roles = ["ThirdPartyLogistics"]
        }));

    public static TheoryData<string, CreateBusinessPartnerRequest> FieldRules => new()
    {
        { "LegalName missing", CreateRequest(legalName: null) },
        { "LegalName short", CreateRequest(legalName: " A ") },
        { "LegalName long", CreateRequest(legalName: new string('a', 201)) },
        { "ShortName missing", CreateRequest(shortName: " ") },
        { "ShortName short", CreateRequest(shortName: "A") },
        { "ShortName long", CreateRequest(shortName: new string('a', 61)) },
        { "TaxNumber long", CreateRequest(taxNumber: new string('1', 31)) },
        { "TaxNumber shape", CreateRequest(taxNumber: "12 34") },
        { "TaxNumber shape 2", CreateRequest(taxNumber: "12_34") },
        { "Address missing", CreateRequest() with { Address = null } },
        { "CountryCode missing", CreateRequest(countryCode: null) },
        { "CountryCode lower", CreateRequest(countryCode: "tr") },
        { "CountryCode long", CreateRequest(countryCode: "TUR") },
        { "City missing", CreateRequest() with { Address = new BusinessPartnerAddressDto("TR", " ", null, null, null) } },
        { "City long", CreateRequest() with { Address = new BusinessPartnerAddressDto("TR", new string('a', 101), null, null, null) } },
        { "District long", CreateRequest() with { Address = new BusinessPartnerAddressDto("TR", "X", new string('a', 101), null, null) } },
        { "AddressLine long", CreateRequest() with { Address = new BusinessPartnerAddressDto("TR", "X", null, new string('a', 301), null) } },
        { "PostalCode long", CreateRequest() with { Address = new BusinessPartnerAddressDto("TR", "X", null, null, new string('1', 21)) } },
        { "PostalCode shape", CreateRequest() with { Address = new BusinessPartnerAddressDto("TR", "X", null, null, "34_000") } }
    };

    [Theory]
    [MemberData(nameof(FieldRules))]
    public void F1_a_field_rule_without_its_own_code_is_validation_failed(string rule, CreateBusinessPartnerRequest request)
    {
        Assert.True(rule.Length > 0);
        Assert.Equal([BusinessPartnerErrorCodes.ValidationFailed], CreateCodes(request));
    }

    public static TheoryData<string, BusinessPartnerContactDto[]> ContactRules => new()
    {
        { "type unknown", [new(null, "Sales", ContactName, ContactEmail, null)] },
        { "type missing", [new(null, null, ContactName, ContactEmail, null)] },
        { "name short", [new(null, "Other", "A", ContactEmail, null)] },
        { "name long", [new(null, "Other", new string('a', 121), ContactEmail, null)] },
        { "email shape", [new(null, "Other", ContactName, "not-an-email", null)] },
        { "email long", [new(null, "Other", ContactName, new string('a', 250) + "@x.example", null)] },
        { "phone shape", [new(null, "Other", ContactName, null, "abc")] },
        { "phone short", [new(null, "Other", ContactName, null, "1234")] },
        { "neither email nor phone", [new(null, "Other", ContactName, null, null)] },
        { "neither email nor phone (blank)", [new(null, "Other", ContactName, " ", " ")] },
        { "eleven contacts", Enumerable.Range(0, 11).Select(i => new BusinessPartnerContactDto(null, "Other", ContactName, ContactEmail, null)).ToArray() }
    };

    [Theory]
    [MemberData(nameof(ContactRules))]
    public void AC04_a_contact_rule_is_contact_invalid(string rule, BusinessPartnerContactDto[] contacts)
    {
        Assert.True(rule.Length > 0);
        Assert.Equal([BusinessPartnerErrorCodes.ContactInvalid], CreateCodes(CreateRequest(contacts: contacts)));
    }

    [Fact]
    public void AC04_a_contact_with_only_a_phone_or_only_an_email_is_valid_and_ten_contacts_fit()
    {
        Assert.Empty(CreateCodes(CreateRequest(contacts: [new(null, "Finance", ContactName, null, ContactPhone)])));
        Assert.Empty(CreateCodes(CreateRequest(contacts: [new(null, "Integration", ContactName, ContactEmail, null)])));
        Assert.Empty(CreateCodes(CreateRequest(contacts:
            Enumerable.Range(0, 10).Select(i => new BusinessPartnerContactDto(null, "Other", ContactName, ContactEmail, null)).ToArray())));
    }

    [Fact]
    public void AC07_create_needs_at_least_one_defined_role_and_none_twice()
    {
        Assert.Equal([BusinessPartnerErrorCodes.RolesRequired], CreateCodes(CreateRequest(withRoles: false)));
        Assert.Equal([BusinessPartnerErrorCodes.RolesRequired], CreateCodes(CreateRequest(roles: [])));
        Assert.Equal([BusinessPartnerErrorCodes.RolesRequired],
            CreateCodes(CreateRequest(roles: ["ThirdPartyLogistics", "ThirdPartyLogistics"])));
        Assert.Equal([BusinessPartnerErrorCodes.RoleUnknown], CreateCodes(CreateRequest(roles: ["Supplier"])));
    }

    [Fact]
    public void AC05_an_update_must_say_which_version_it_was_made_on()
    {
        var id = Guid.NewGuid();
        Assert.Empty(Codes(Update, new UpdateBusinessPartnerCommand(id, UpdateRequest(0))));
        Assert.Equal([BusinessPartnerErrorCodes.ExpectedVersionRequired], Codes(Update, new UpdateBusinessPartnerCommand(id, UpdateRequest(null))));
        Assert.Equal([BusinessPartnerErrorCodes.ExpectedVersionRequired], Codes(Update, new UpdateBusinessPartnerCommand(id, UpdateRequest(-1))));
        // The shared field rules hold for an update as well.
        Assert.Equal([BusinessPartnerErrorCodes.ValidationFailed], Codes(Update, new UpdateBusinessPartnerCommand(id, UpdateRequest(0, shortName: "A"))));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("too short")]
    [InlineData("         nine     ")]
    public void AC06_a_status_change_needs_a_reason_of_ten_to_five_hundred_characters(string? reason)
    {
        var id = Guid.NewGuid();
        Assert.Equal([BusinessPartnerErrorCodes.ReasonRequired],
            Codes(Deactivate, new DeactivateBusinessPartnerCommand(id, new BusinessPartnerStatusChangeRequest(reason, 0))));
        Assert.Equal([BusinessPartnerErrorCodes.ReasonRequired],
            Codes(Activate, new ActivateBusinessPartnerCommand(id, new BusinessPartnerStatusChangeRequest(reason, 0))));
    }

    [Fact]
    public void AC06_a_reason_longer_than_five_hundred_is_refused_and_ten_and_five_hundred_fit()
    {
        var id = Guid.NewGuid();
        Assert.Equal([BusinessPartnerErrorCodes.ReasonRequired],
            Codes(Deactivate, new DeactivateBusinessPartnerCommand(id, new BusinessPartnerStatusChangeRequest(new string('r', 501), 0))));
        Assert.Empty(Codes(Deactivate, new DeactivateBusinessPartnerCommand(id, new BusinessPartnerStatusChangeRequest(new string('r', 10), 0))));
        Assert.Empty(Codes(Activate, new ActivateBusinessPartnerCommand(id, new BusinessPartnerStatusChangeRequest(new string('r', 500), 3))));
    }

    [Fact]
    public void AC05_a_status_change_must_say_which_version_it_was_made_on()
    {
        var id = Guid.NewGuid();
        var reason = "Contract ended in November.";
        Assert.Equal([BusinessPartnerErrorCodes.ExpectedVersionRequired],
            Codes(Deactivate, new DeactivateBusinessPartnerCommand(id, new BusinessPartnerStatusChangeRequest(reason, null))));
        Assert.Equal([BusinessPartnerErrorCodes.ExpectedVersionRequired],
            Codes(Activate, new ActivateBusinessPartnerCommand(id, new BusinessPartnerStatusChangeRequest(reason, -1))));
    }

    [Fact]
    public void AC08_the_list_accepts_its_defaults_and_every_whitelisted_sort_key()
    {
        Assert.Empty(Codes(List, new GetBusinessPartnerListQuery()));
        Assert.Equal(["code", "legalName", "shortName", "status", "updatedAt"], BusinessPartnerListSort.Fields.Order(StringComparer.Ordinal));
        foreach (var key in BusinessPartnerListSort.Fields)
            Assert.Empty(Codes(List, new GetBusinessPartnerListQuery { OrderBy = key, OrderDir = "desc" }));
        Assert.Empty(Codes(List, new GetBusinessPartnerListQuery
        {
            Role = "ThirdPartyLogistics", Status = "Active", Search = new string('s', 100), CountryCode = "TR", Page = 3, PageSize = 100
        }));
    }

    [Fact]
    public void AC08_an_unknown_role_status_or_sort_key_is_refused_never_defaulted()
    {
        Assert.Equal([BusinessPartnerErrorCodes.RoleUnknown], Codes(List, new GetBusinessPartnerListQuery { Role = "Supplier" }));
        Assert.Equal([BusinessPartnerErrorCodes.StatusUnknown], Codes(List, new GetBusinessPartnerListQuery { Status = "Archived" }));
        Assert.Equal([BusinessPartnerErrorCodes.StatusUnknown], Codes(List, new GetBusinessPartnerListQuery { Status = "active" }));
        Assert.Equal([BusinessPartnerErrorCodes.ValidationFailed], Codes(List, new GetBusinessPartnerListQuery { OrderBy = "tenantId" }));
        Assert.Equal([BusinessPartnerErrorCodes.ValidationFailed], Codes(List, new GetBusinessPartnerListQuery { OrderBy = "taxNumber" }));
        Assert.Equal([BusinessPartnerErrorCodes.ValidationFailed], Codes(List, new GetBusinessPartnerListQuery { OrderDir = "up" }));
        Assert.Equal([BusinessPartnerErrorCodes.ValidationFailed], Codes(List, new GetBusinessPartnerListQuery { Page = 0 }));
        Assert.Equal([BusinessPartnerErrorCodes.ValidationFailed], Codes(List, new GetBusinessPartnerListQuery { PageSize = 0 }));
        Assert.Equal([BusinessPartnerErrorCodes.ValidationFailed], Codes(List, new GetBusinessPartnerListQuery { PageSize = 101 }));
        Assert.Equal([BusinessPartnerErrorCodes.ValidationFailed], Codes(List, new GetBusinessPartnerListQuery { Search = new string('s', 101) }));
        Assert.Equal([BusinessPartnerErrorCodes.ValidationFailed], Codes(List, new GetBusinessPartnerListQuery { CountryCode = "tr" }));
    }

    [Fact]
    public void F1_no_rule_message_carries_the_rejected_value()
    {
        const string marker = "ZZ-REJECTED-VALUE-ZZ";
        var request = CreateRequest(
            legalName: marker[..1], shortName: marker[..1], taxNumber: marker + "_", countryCode: marker,
            contacts: [new(null, marker, marker[..1], marker, marker)], roles: [marker]) with
        {
            Address = new BusinessPartnerAddressDto(marker, new string('c', 101) + marker, new string('d', 101) + marker,
                new string('a', 301) + marker, marker + "_")
        };
        var messages = Create.Validate(new CreateBusinessPartnerCommand(request)).Errors.Select(x => x.ErrorMessage).ToList();
        Assert.True(messages.Count >= 10, "the request should break most rules");
        Assert.All(messages, message => Assert.DoesNotContain(marker, message, StringComparison.Ordinal));
        var list = List.Validate(new GetBusinessPartnerListQuery { Role = marker, Status = marker, OrderBy = marker, OrderDir = marker, CountryCode = marker })
            .Errors.Select(x => x.ErrorMessage).ToList();
        Assert.Equal(5, list.Count);
        Assert.All(list, message => Assert.DoesNotContain(marker, message, StringComparison.Ordinal));
    }

    [Fact]
    public void F1_a_refusal_always_reads_to_at_least_one_code()
    {
        // A handler's failure: [CODE, detail].
        var handler = BusinessPartnerRefusal.Read([BusinessPartnerErrorCodes.Inactive, "detail"], 409);
        Assert.Equal([BusinessPartnerErrorCodes.Inactive], handler.Codes);
        Assert.Equal(["detail"], handler.Messages);
        // Validator messages: "CODE: detail", several, the same code twice.
        var validators = BusinessPartnerRefusal.Read(
            ["MDM_BP_VALIDATION_FAILED: a", "MDM_BP_CONTACT_INVALID: b", "MDM_BP_VALIDATION_FAILED: c"], 400);
        Assert.Equal([BusinessPartnerErrorCodes.ValidationFailed, BusinessPartnerErrorCodes.ContactInvalid], validators.Codes);
        Assert.Equal(["a", "b", "c"], validators.Messages);
        // A failure that names no code gets the status's general one.
        Assert.Equal([BusinessPartnerErrorCodes.ValidationFailed], BusinessPartnerRefusal.Read(["'Business Partner Id' must not be empty."], 400).Codes);
        Assert.Equal([BusinessPartnerErrorCodes.Unexpected], BusinessPartnerRefusal.Read(["An unexpected error occurred."], 500).Codes);
        Assert.Equal([BusinessPartnerErrorCodes.StoreUnavailable], BusinessPartnerRefusal.Read([], 503).Codes);
    }

    [Fact]
    public void Every_error_code_has_a_status_and_a_technical_sentence()
    {
        Assert.Equal(19, BusinessPartnerErrorCodes.All.Count);
        Assert.All(BusinessPartnerErrorCodes.All, code =>
        {
            Assert.InRange(BusinessPartnerErrorCodes.StatusOf(code), 400, 503);
            Assert.False(string.IsNullOrWhiteSpace(BusinessPartnerErrorCodes.Describe(code)));
            Assert.Matches("^[A-Z][A-Z0-9_]+$", code);
        });
        // The constants and the catalogue are the same set.
        var constants = typeof(BusinessPartnerErrorCodes).GetFields()
            .Where(x => x.IsLiteral && x.FieldType == typeof(string)).Select(x => (string)x.GetRawConstantValue()!).Order().ToArray();
        Assert.Equal(constants, BusinessPartnerErrorCodes.All.Order().ToArray());
        Assert.Equal(404, BusinessPartnerErrorCodes.StatusOf(BusinessPartnerErrorCodes.NotFound));
        Assert.Equal(503, BusinessPartnerErrorCodes.StatusOf(BusinessPartnerErrorCodes.RecordCodeUnavailable));
        Assert.Equal(403, BusinessPartnerErrorCodes.StatusOf(BusinessPartnerErrorCodes.RecordCodePermissionMissing));
        Assert.Equal(413, BusinessPartnerErrorCodes.StatusOf(BusinessPartnerErrorCodes.ExportTooLarge));
        Assert.Equal(400, BusinessPartnerErrorCodes.StatusOf(BusinessPartnerErrorCodes.ValidationFailed));
    }
}
