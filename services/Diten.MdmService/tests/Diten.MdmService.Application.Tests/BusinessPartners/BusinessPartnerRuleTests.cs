using Diten.MdmService.Application.Features.BusinessPartner;
using Diten.MdmService.Domain.Entities;
using Diten.MdmService.Domain.Enums;
using Diten.MdmService.Domain.Rules;
using Xunit;

namespace Diten.MdmService.Application.Tests.BusinessPartners;

/// <summary>MOD-0049-FU01 — the pure rules: the role set (AC-7, AC-26), the tax number mask (AC-12) and normalisation.</summary>
public sealed class BusinessPartnerRuleTests
{
    // ── AC-7 — the v1 role set is exactly { ThirdPartyLogistics } ─────────────────────────────────────────────────

    [Fact]
    public void AC07_the_role_set_is_exactly_third_party_logistics()
    {
        // A new role is an owner decision + a pack revision: this test and the pack change in the same commit (§4.5).
        Assert.Equal(["ThirdPartyLogistics"], Enum.GetNames<BusinessPartnerRole>());
        Assert.Equal(["ThirdPartyLogistics"], BusinessPartnerRoleRules.DefinedRoles);
        Assert.Equal(["Active", "Inactive"], Enum.GetNames<BusinessPartnerStatus>());
        Assert.Equal(["Integration", "Operations", "Finance", "Other"], Enum.GetNames<BusinessPartnerContactType>());
    }

    // ── AC-26 — the last role cannot be removed (count based, F-9 / WP F-5) ───────────────────────────────────────

    [Theory]
    [InlineData(1, true, RoleRemoval.LastRole)]
    [InlineData(2, true, RoleRemoval.Allowed)]
    [InlineData(3, true, RoleRemoval.Allowed)]
    [InlineData(2, false, RoleRemoval.NotAssigned)]
    [InlineData(1, false, RoleRemoval.NotAssigned)]
    public void AC26_can_remove_is_last_role_for_the_only_role_and_allowed_beyond_it(int count, bool assigned, RoleRemoval expected)
        => Assert.Equal(expected, BusinessPartnerRoleRules.CanRemove(count, assigned));

    [Fact]
    public void AC26_a_role_set_must_hold_at_least_one_defined_role_and_none_twice()
    {
        Assert.Equal(RoleSetValidation.Empty, BusinessPartnerRoleRules.ValidateRoleSet(null));
        Assert.Equal(RoleSetValidation.Empty, BusinessPartnerRoleRules.ValidateRoleSet([]));
        Assert.Equal(RoleSetValidation.Valid, BusinessPartnerRoleRules.ValidateRoleSet(["ThirdPartyLogistics"]));
        Assert.Equal(RoleSetValidation.DuplicateRole,
            BusinessPartnerRoleRules.ValidateRoleSet(["ThirdPartyLogistics", "ThirdPartyLogistics"]));
        Assert.Equal(RoleSetValidation.UnknownRole, BusinessPartnerRoleRules.ValidateRoleSet(["Supplier"]));
        Assert.Equal(RoleSetValidation.UnknownRole, BusinessPartnerRoleRules.ValidateRoleSet(["thirdpartylogistics"]));
        Assert.Equal(RoleSetValidation.UnknownRole, BusinessPartnerRoleRules.ValidateRoleSet([null]));
    }

    [Fact]
    public void AC26_the_rule_lives_in_the_domain_not_in_a_handler()
        => Assert.Equal(typeof(BusinessPartner).Assembly, typeof(BusinessPartnerRoleRules).Assembly);

    // ── AC-12 — the mask (§4.6 item 5, F-6) ──────────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData("61401234521", "6140•••••21")]
    [InlineData("1234567", "1234•67")]
    [InlineData("123456", "••••••")]
    [InlineData("123", "••••••")]
    [InlineData("1", "••••••")]
    public void AC12_a_long_tax_number_keeps_four_and_two_and_a_short_one_is_fully_masked(string taxNumber, string expected)
        => Assert.Equal(expected, BusinessPartnerMappings.MaskTaxNumber(taxNumber));

    [Fact]
    public void AC12_no_tax_number_masks_to_null()
    {
        Assert.Null(BusinessPartnerMappings.MaskTaxNumber(null));
        Assert.Null(BusinessPartnerMappings.MaskTaxNumber(string.Empty));
    }

    // ── normalisation (uniqueness is case, whitespace and Turkish-letter insensitive) ─────────────────────────────

    [Theory]
    [InlineData("Kuzey Lojistik", "KUZEY LOJISTIK")]
    [InlineData("  kuzey   lojistik ", "KUZEY LOJISTIK")]
    [InlineData("KUZEY LOJİSTİK", "KUZEY LOJISTIK")]
    [InlineData("Çağrı Şöför Güneş", "CAGRI SOFOR GUNES")]
    public void A_name_is_normalised_to_one_form(string value, string expected)
        => Assert.Equal(expected, BusinessPartner.Normalize(value));

    [Theory]
    [InlineData("614-012 345 21", "61401234521")]
    [InlineData("ab-12", "AB12")]
    public void A_tax_number_is_normalised_without_spaces_and_hyphens(string value, string expected)
        => Assert.Equal(expected, BusinessPartner.NormalizeTaxNumber(value));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(" - ")]
    public void No_tax_number_normalises_to_null_never_to_an_empty_string(string? value)
        => Assert.Null(BusinessPartner.NormalizeTaxNumber(value));
}
