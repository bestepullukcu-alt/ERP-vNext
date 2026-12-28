using Diten.AuthService.Application.Features.ServiceIdentityTokens;
using Xunit;

namespace Diten.AuthService.Application.Tests.ServiceIdentityTokens;

/// <summary>
/// MOD-0033-FU03 DL-1 AC-1 — the closed (service_name, audience) pair table, measured as a full matrix of the known
/// service names and the allowed audiences, plus case, whitespace, prefix and list variants. MOD-0033-FU04 DL-1 AC-1
/// extends it: one audience and one pair added against the baseline, none removed. MOD-0033-FU05 DL-1 AC-1 adds one
/// pair (Diten.Platform reads MDM reference data) and no audience. The expected table is
/// written here as literals on purpose: a renamed constant in the policy must turn this red, not follow along.
/// </summary>
public sealed class ServiceIdentityTokenAudiencePolicyTests
{
    private static readonly string[] KnownServices =
        ["Diten.MDM", "Diten.Manufacturing", "Diten.SupplyChain", "Diten.GOAL", "Diten.Procurement", "Diten.SupplyChainService",
            "Diten.Platform"];

    private static readonly string[] Audiences =
    [
        "TRUSTED_AUDIT_SOURCE_INGEST",
        "TRUSTED_WORKFLOW_CONSUMER",
        "TRUSTED_REFERENCE_DATA_CONSUMER",
        "TRUSTED_MDM_REFERENCE_CONSUMER",
        "TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER"
    ];

    private static readonly (string Service, string Audience)[] AllowedPairs =
    [
        ("Diten.MDM", "TRUSTED_AUDIT_SOURCE_INGEST"),
        ("Diten.MDM", "TRUSTED_WORKFLOW_CONSUMER"),
        ("Diten.MDM", "TRUSTED_REFERENCE_DATA_CONSUMER"),
        ("Diten.Manufacturing", "TRUSTED_MDM_REFERENCE_CONSUMER"),
        ("Diten.SupplyChain", "TRUSTED_MDM_REFERENCE_CONSUMER"),
        ("Diten.SupplyChain", "TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER"),
        ("Diten.GOAL", "TRUSTED_MDM_REFERENCE_CONSUMER"),
        ("Diten.Platform", "TRUSTED_MDM_REFERENCE_CONSUMER")
    ];

    public static TheoryData<string, string, bool> FullMatrix()
    {
        var data = new TheoryData<string, string, bool>();
        foreach (var service in KnownServices)
            foreach (var audience in Audiences)
                data.Add(service, audience, AllowedPairs.Contains((service, audience)));
        return data;
    }

    [Theory]
    [MemberData(nameof(FullMatrix))]
    public void Pair_matrix_of_known_services_and_audiences_is_the_closed_table(string service, string audience, bool expected) =>
        Assert.Equal(expected, ServiceIdentityTokenAudiencePolicy.IsAllowedPair(service, audience));

    [Fact]
    public void Pair_table_allows_exactly_the_expected_pairs()
    {
        var allowed = KnownServices
            .SelectMany(service => Audiences.Select(audience => (service, audience)))
            .Where(pair => ServiceIdentityTokenAudiencePolicy.IsAllowedPair(pair.service, pair.audience))
            .ToArray();

        Assert.Equal(AllowedPairs, allowed);
    }

    [Theory]
    // Mdm cannot obtain the audience whose receiver it is; the new clients cannot obtain any existing audience.
    [InlineData("Diten.MDM", "TRUSTED_MDM_REFERENCE_CONSUMER")]
    [InlineData("Diten.Manufacturing", "TRUSTED_AUDIT_SOURCE_INGEST")]
    [InlineData("Diten.SupplyChain", "TRUSTED_WORKFLOW_CONSUMER")]
    [InlineData("Diten.GOAL", "TRUSTED_REFERENCE_DATA_CONSUMER")]
    [InlineData("Diten.Procurement", "TRUSTED_MDM_REFERENCE_CONSUMER")]
    // Case variants of the service name.
    [InlineData("diten.manufacturing", "TRUSTED_MDM_REFERENCE_CONSUMER")]
    [InlineData("DITEN.SUPPLYCHAIN", "TRUSTED_MDM_REFERENCE_CONSUMER")]
    [InlineData("Diten.Goal", "TRUSTED_MDM_REFERENCE_CONSUMER")]
    [InlineData("diten.mdm", "TRUSTED_AUDIT_SOURCE_INGEST")]
    // Whitespace variants of the service name.
    [InlineData(" Diten.Manufacturing", "TRUSTED_MDM_REFERENCE_CONSUMER")]
    [InlineData("Diten.SupplyChain ", "TRUSTED_MDM_REFERENCE_CONSUMER")]
    [InlineData("Diten.GOAL\t", "TRUSTED_MDM_REFERENCE_CONSUMER")]
    // Prefix / suffix / other spellings of a service name.
    [InlineData("Diten.ManufacturingService", "TRUSTED_MDM_REFERENCE_CONSUMER")]
    [InlineData("Diten.Manufacturing.Other", "TRUSTED_MDM_REFERENCE_CONSUMER")]
    [InlineData("Diten.Supply", "TRUSTED_MDM_REFERENCE_CONSUMER")]
    [InlineData("Diten.", "TRUSTED_MDM_REFERENCE_CONSUMER")]
    [InlineData("*", "TRUSTED_MDM_REFERENCE_CONSUMER")]
    [InlineData("", "TRUSTED_MDM_REFERENCE_CONSUMER")]
    // Case, whitespace, prefix and list variants of the audience.
    [InlineData("Diten.Manufacturing", "trusted_mdm_reference_consumer")]
    [InlineData("Diten.Manufacturing", "Trusted_Mdm_Reference_Consumer")]
    [InlineData("Diten.Manufacturing", "TRUSTED_MDM_REFERENCE_CONSUMER ")]
    [InlineData("Diten.SupplyChain", " TRUSTED_MDM_REFERENCE_CONSUMER")]
    [InlineData("Diten.GOAL", "TRUSTED_MDM_REFERENCE")]
    [InlineData("Diten.GOAL", "MDM_REFERENCE_READ")]
    [InlineData("Diten.Manufacturing", "TRUSTED_MDM_REFERENCE_CONSUMER,TRUSTED_AUDIT_SOURCE_INGEST")]
    [InlineData("Diten.Manufacturing", "*")]
    [InlineData("Diten.Manufacturing", "")]
    [InlineData("Diten.MDM", "trusted_audit_source_ingest")]
    [InlineData("Diten.MDM", "TRUSTED_WORKFLOW_CONSUMER ")]
    public void Pair_outside_the_table_is_refused(string service, string audience) =>
        Assert.False(ServiceIdentityTokenAudiencePolicy.IsAllowedPair(service, audience));

    [Theory]
    [InlineData("TRUSTED_AUDIT_SOURCE_INGEST")]
    [InlineData("TRUSTED_WORKFLOW_CONSUMER")]
    [InlineData("TRUSTED_REFERENCE_DATA_CONSUMER")]
    [InlineData("TRUSTED_MDM_REFERENCE_CONSUMER")]
    [InlineData("TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER")]
    public void Audience_list_holds_each_expected_literal(string audience) =>
        Assert.True(ServiceIdentityTokenAudiencePolicy.IsAllowedAudience(audience));

    [Theory]
    [InlineData("MDM_REFERENCE_READ")]
    [InlineData("trusted_mdm_reference_consumer")]
    [InlineData("TRUSTED_MDM_REFERENCE_CONSUMER ")]
    [InlineData("TRUSTED_MDM_REFERENCE")]
    [InlineData("TRUSTED_DOCUMENT_REPOSITORY_CONSUMER")]
    [InlineData("TRUSTED_MDM_REFERENCE_CONSUMER,TRUSTED_AUDIT_SOURCE_INGEST")]
    [InlineData("")]
    [InlineData("trusted_supplier_eligibility_consumer")]
    [InlineData("TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER ")]
    [InlineData("TRUSTED_SUPPLIER_ELIGIBILITY")]
    [InlineData("SUPPLIER_ELIGIBILITY_READ")]
    [InlineData("TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER,TRUSTED_MDM_REFERENCE_CONSUMER")]
    public void Audience_outside_the_list_is_refused(string audience) =>
        Assert.False(ServiceIdentityTokenAudiencePolicy.IsAllowedAudience(audience));

    [Fact]
    public void New_names_are_the_owner_confirmed_literals()
    {
        // Decisions 02 #5 (D-1, D-3): the audience and the three service names are a cross-service contract.
        Assert.Equal("TRUSTED_MDM_REFERENCE_CONSUMER", ServiceIdentityTokenAudiencePolicy.TrustedMdmReferenceConsumer);
        Assert.Equal("Diten.Manufacturing", ServiceIdentityTokenAudiencePolicy.ManufacturingServiceName);
        Assert.Equal("Diten.SupplyChain", ServiceIdentityTokenAudiencePolicy.SupplyChainServiceName);
        Assert.Equal("Diten.GOAL", ServiceIdentityTokenAudiencePolicy.GoalServiceName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Empty_persisted_audience_still_resolves_to_the_audit_audience(string? persisted)
    {
        // AC-5 / AC-11: the legacy default is unchanged; it never resolves to the new audience.
        Assert.True(ServiceIdentityTokenAudiencePolicy.TryResolveIdentityAudience(persisted, out var audience));
        Assert.Equal("TRUSTED_AUDIT_SOURCE_INGEST", audience);
    }

    [Fact]
    public void New_persisted_audience_resolves_to_itself()
    {
        Assert.True(ServiceIdentityTokenAudiencePolicy.TryResolveIdentityAudience("TRUSTED_MDM_REFERENCE_CONSUMER", out var audience));
        Assert.Equal("TRUSTED_MDM_REFERENCE_CONSUMER", audience);
    }

    [Theory]
    [InlineData(" ")]
    [InlineData("trusted_mdm_reference_consumer")]
    [InlineData("MDM_REFERENCE_READ")]
    public void Persisted_audience_outside_the_list_does_not_resolve(string persisted) =>
        Assert.False(ServiceIdentityTokenAudiencePolicy.TryResolveIdentityAudience(persisted, out _));

    // ── MOD-0033-FU04 DL-1 — TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER, Diten.SupplyChain only ──────────────────────────

    // AC-1 / acceptance condition 2: the audience list, measured over the expected literals plus drift candidates,
    // is exactly the expected list (+1 literal against the baseline, none removed).
    [Fact]
    public void Audience_list_is_exactly_the_expected_literals()
    {
        string[] candidates =
        [
            .. Audiences,
            "trusted_supplier_eligibility_consumer", "TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER ", " TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER",
            "TRUSTED_SUPPLIER_ELIGIBILITY", "SUPPLIER_ELIGIBILITY_READ", "TRUSTED_DOCUMENT_REPOSITORY_CONSUMER",
            "TRUSTED_SUPPLIER_BINDING_CONSUMER", "TRUSTED_SECRET_VAULT_CONSUMER", "*", ""
        ];

        Assert.Equal(Audiences, candidates.Where(ServiceIdentityTokenAudiencePolicy.IsAllowedAudience).ToArray());
    }

    // AC-1: wrong service_name rejected — the receiver, the other clients and spellings of Diten.SupplyChain.
    [Theory]
    [InlineData("Diten.Procurement")]
    [InlineData("Diten.MDM")]
    [InlineData("Diten.Manufacturing")]
    [InlineData("Diten.GOAL")]
    [InlineData("Diten.SupplyChainService")]
    [InlineData("diten.supplychain")]
    [InlineData("DITEN.SUPPLYCHAIN")]
    [InlineData("Diten.Supplychain")]
    [InlineData(" Diten.SupplyChain")]
    [InlineData("Diten.SupplyChain ")]
    [InlineData("Diten.SupplyChain\t")]
    [InlineData("Diten.Supply")]
    [InlineData("Diten.SupplyChain.Other")]
    [InlineData("Diten.Treasury")]
    [InlineData("*")]
    [InlineData("")]
    public void Supplier_eligibility_audience_is_refused_to_every_other_service_name(string service) =>
        Assert.False(ServiceIdentityTokenAudiencePolicy.IsAllowedPair(service, "TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER"));

    // AC-1: Diten.SupplyChain with case, whitespace, prefix and list variants of the new literal.
    [Theory]
    [InlineData("trusted_supplier_eligibility_consumer")]
    [InlineData("Trusted_Supplier_Eligibility_Consumer")]
    [InlineData("TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER ")]
    [InlineData(" TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER")]
    [InlineData("TRUSTED_SUPPLIER_ELIGIBILITY")]
    [InlineData("TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER_X")]
    [InlineData("SUPPLIER_ELIGIBILITY_READ")]
    [InlineData("TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER,TRUSTED_MDM_REFERENCE_CONSUMER")]
    [InlineData("*")]
    public void Supply_chain_with_a_variant_of_the_supplier_eligibility_literal_is_refused(string audience) =>
        Assert.False(ServiceIdentityTokenAudiencePolicy.IsAllowedPair("Diten.SupplyChain", audience));

    [Fact]
    public void Supplier_eligibility_audience_is_the_owner_confirmed_literal()
    {
        // Decisions 02 K-1 (literal) and 03 K-2 (Diten.SupplyChain only): a cross-service contract with Procurement.
        Assert.Equal("TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER", ServiceIdentityTokenAudiencePolicy.TrustedSupplierEligibilityConsumer);
        Assert.Equal("Diten.SupplyChain", ServiceIdentityTokenAudiencePolicy.SupplyChainServiceName);
    }

    [Fact]
    public void Supplier_eligibility_persisted_audience_resolves_to_itself()
    {
        Assert.True(ServiceIdentityTokenAudiencePolicy.TryResolveIdentityAudience("TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER", out var audience));
        Assert.Equal("TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER", audience);
    }

    [Theory]
    [InlineData("trusted_supplier_eligibility_consumer")]
    [InlineData("TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER ")]
    [InlineData("SUPPLIER_ELIGIBILITY_READ")]
    public void Supplier_eligibility_persisted_variant_does_not_resolve(string persisted) =>
        Assert.False(ServiceIdentityTokenAudiencePolicy.TryResolveIdentityAudience(persisted, out _));

    // ── MOD-0033-FU05 DL-1 — (Diten.Platform, TRUSTED_MDM_REFERENCE_CONSUMER), and nothing else for Diten.Platform ──

    /// <summary>
    /// AC-2 "every other audience": each audience the policy itself accepts, except Platform's one. Read from the
    /// policy's own constants, not written here: an audience another pack adds later is covered without an edit.
    /// </summary>
    public static TheoryData<string> EveryOtherAudienceForPlatform()
    {
        var data = new TheoryData<string>();
        foreach (var audience in AcceptedAudienceConstants().Where(value => value != "TRUSTED_MDM_REFERENCE_CONSUMER"))
            data.Add(audience);
        return data;
    }

    private static string[] AcceptedAudienceConstants() =>
        typeof(ServiceIdentityTokenAudiencePolicy)
            .GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)
            .Where(field => field.IsLiteral && field.FieldType == typeof(string))
            .Select(field => (string)field.GetRawConstantValue()!)
            .Where(ServiceIdentityTokenAudiencePolicy.IsAllowedAudience)
            .ToArray();

    // The derived list is the whole accepted list; otherwise the "every other audience" rows would pass by being absent.
    [Fact]
    public void Derived_audience_list_is_the_whole_accepted_list() =>
        Assert.Equal(Audiences, AcceptedAudienceConstants());

    [Theory]
    [MemberData(nameof(EveryOtherAudienceForPlatform))]
    public void Platform_is_refused_every_other_audience(string audience) =>
        Assert.False(ServiceIdentityTokenAudiencePolicy.IsAllowedPair("Diten.Platform", audience));

    [Fact]
    public void Platform_is_allowed_the_mdm_reference_audience() =>
        Assert.True(ServiceIdentityTokenAudiencePolicy.IsAllowedPair("Diten.Platform", "TRUSTED_MDM_REFERENCE_CONSUMER"));

    // AC-1: the service name is a cross-service contract — MDM's allow list names it.
    [Fact]
    public void Platform_service_name_is_the_exact_literal() =>
        Assert.Equal("Diten.Platform", ServiceIdentityTokenAudiencePolicy.PlatformServiceName);

    // AC-3: case, whitespace, longer and shorter spellings of the service name.
    [Theory]
    [InlineData("diten.platform")]
    [InlineData("DITEN.PLATFORM")]
    [InlineData("Diten.platform")]
    [InlineData("Diten.Platform ")]
    [InlineData(" Diten.Platform")]
    [InlineData("Diten.Platform\t")]
    [InlineData("Diten.PlatformService")]
    [InlineData("Diten.Platform.API")]
    [InlineData("Diten.Plat")]
    [InlineData("Diten.")]
    public void Platform_name_variant_is_refused_the_mdm_reference_audience(string service) =>
        Assert.False(ServiceIdentityTokenAudiencePolicy.IsAllowedPair(service, "TRUSTED_MDM_REFERENCE_CONSUMER"));

    // AC-3: case, whitespace and list variants of the audience.
    [Theory]
    [InlineData("trusted_mdm_reference_consumer")]
    [InlineData("Trusted_Mdm_Reference_Consumer")]
    [InlineData("TRUSTED_MDM_REFERENCE_CONSUMER ")]
    [InlineData(" TRUSTED_MDM_REFERENCE_CONSUMER")]
    [InlineData("TRUSTED_MDM_REFERENCE_CONSUMER,TRUSTED_WORKFLOW_CONSUMER")]
    public void Platform_with_a_variant_of_the_mdm_reference_literal_is_refused(string audience) =>
        Assert.False(ServiceIdentityTokenAudiencePolicy.IsAllowedPair("Diten.Platform", audience));
}
