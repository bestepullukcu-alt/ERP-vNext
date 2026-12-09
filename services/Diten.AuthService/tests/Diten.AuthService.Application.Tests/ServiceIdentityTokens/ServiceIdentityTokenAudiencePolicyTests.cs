using Diten.AuthService.Application.Features.ServiceIdentityTokens;
using Xunit;

namespace Diten.AuthService.Application.Tests.ServiceIdentityTokens;

/// <summary>
/// MOD-0033-FU03 DL-1 AC-1 — the closed (service_name, audience) pair table, measured as a full matrix of the known
/// service names and the four audiences, plus case, whitespace, prefix and list variants. The expected table is
/// written here as literals on purpose: a renamed constant in the policy must turn this red, not follow along.
/// </summary>
public sealed class ServiceIdentityTokenAudiencePolicyTests
{
    private static readonly string[] KnownServices =
        ["Diten.MDM", "Diten.Manufacturing", "Diten.SupplyChain", "Diten.GOAL", "Diten.Procurement"];

    private static readonly string[] Audiences =
    [
        "TRUSTED_AUDIT_SOURCE_INGEST",
        "TRUSTED_WORKFLOW_CONSUMER",
        "TRUSTED_REFERENCE_DATA_CONSUMER",
        "TRUSTED_MDM_REFERENCE_CONSUMER"
    ];

    private static readonly (string Service, string Audience)[] AllowedPairs =
    [
        ("Diten.MDM", "TRUSTED_AUDIT_SOURCE_INGEST"),
        ("Diten.MDM", "TRUSTED_WORKFLOW_CONSUMER"),
        ("Diten.MDM", "TRUSTED_REFERENCE_DATA_CONSUMER"),
        ("Diten.Manufacturing", "TRUSTED_MDM_REFERENCE_CONSUMER"),
        ("Diten.SupplyChain", "TRUSTED_MDM_REFERENCE_CONSUMER"),
        ("Diten.GOAL", "TRUSTED_MDM_REFERENCE_CONSUMER")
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
    public void Pair_table_allows_exactly_the_six_pairs()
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
    public void Audience_list_holds_exactly_the_four_literals(string audience) =>
        Assert.True(ServiceIdentityTokenAudiencePolicy.IsAllowedAudience(audience));

    [Theory]
    [InlineData("MDM_REFERENCE_READ")]
    [InlineData("trusted_mdm_reference_consumer")]
    [InlineData("TRUSTED_MDM_REFERENCE_CONSUMER ")]
    [InlineData("TRUSTED_MDM_REFERENCE")]
    [InlineData("TRUSTED_DOCUMENT_REPOSITORY_CONSUMER")]
    [InlineData("TRUSTED_MDM_REFERENCE_CONSUMER,TRUSTED_AUDIT_SOURCE_INGEST")]
    [InlineData("")]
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
}
