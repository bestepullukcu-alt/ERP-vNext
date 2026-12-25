using Diten.AuthService.Api.Services.ServiceIdentityTokens;
using Diten.AuthService.Application.Features.ServiceIdentityTokens.Registry;
using Diten.AuthService.ServiceClientRegistry.Tests.Support;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Diten.AuthService.ServiceClientRegistry.Tests;

/// <summary>
/// MOD-0033-FU02 §F.1 — validation is fail-closed and happens at service REGISTRATION, i.e. before Auth's
/// persistence layer has seeded anything and before any registry write. Every test goes through the production
/// entry point (<see cref="ServiceClientRegistryStartup.AddServiceClientRegistry"/>). No database is involved.
/// </summary>
public sealed class ServiceClientRegistryValidationTests
{
    private const string SentinelValue = "SENTINEL-VALUE-THAT-MUST-NOT-BE-ECHOED";

    [Fact]
    public void Startup_WhenSectionIsAbsent_IsValidAndDeclaresNothing()
    {
        var services = Register(new Dictionary<string, string?>());

        using var provider = services.BuildServiceProvider();
        Assert.Empty(provider.GetRequiredService<ServiceClientRegistryDeclarations>().Clients);
    }

    [Fact]
    public async Task Startup_WhenSectionIsEmpty_StartsWithoutResolvingAnyPersistence()
    {
        // No IMongoDatabase, no repository is registered: an empty section must not reach for one.
        var services = Register(new Dictionary<string, string?> { ["ServiceClientRegistry:Clients"] = "" });

        await using var provider = services.BuildServiceProvider();
        foreach (var hosted in provider.GetServices<IHostedService>()) await hosted.StartAsync(CancellationToken.None);
    }

    [Fact]
    public void Startup_WhenEntryIsValid_AcceptsIt()
    {
        var tenant = Guid.NewGuid();
        var services = Register(Entry(0, tenants: [tenant.ToString("D")]));

        using var provider = services.BuildServiceProvider();
        var declared = Assert.Single(provider.GetRequiredService<ServiceClientRegistryDeclarations>().Clients);
        Assert.Equal("registry-validation-client", declared.ClientCode);
        Assert.Equal([tenant], declared.Tenants);
    }

    [Theory]
    [InlineData("ClientCode", "", "ClientCode is required")]
    [InlineData("ClientCode", " padded ", "ClientCode is malformed")]
    [InlineData("ServiceName", "   ", "ServiceName is required")]
    [InlineData("ServiceName", "Diten.Other", "ServiceName is not a service the issuer accepts")]
    [InlineData("AllowedAudience", "", "AllowedAudience is required")]
    [InlineData("AllowedAudience", "SOME_OTHER_AUDIENCE", "AllowedAudience is not an audience the issuer accepts")]
    [InlineData("CredentialHash", "", "CredentialHash is required")]
    [InlineData("CredentialHash", "not-a-hash", "CredentialHash is malformed")]
    [InlineData("CredentialHash", "pbkdf2-sha256$1000$AAAAAAAAAAAAAAAAAAAAAA==$AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=", "CredentialHash is malformed")]
    [InlineData("CredentialVersion", "", "CredentialVersion is required")]
    [InlineData("CredentialVersion", " v1", "CredentialVersion is malformed")]
    public void Startup_WhenAFieldIsBlankOrMalformed_StopsBeforeAnyWrite_NamingIndexAndFieldOnly(
        string field, string value, string expected)
    {
        // The valid entry sits at index 0; the broken one at index 1 — the message must name index 1.
        var settings = Entry(0, clientCode: "registry-validation-first");
        foreach (var pair in Entry(1)) settings[pair.Key] = pair.Value;
        settings[$"ServiceClientRegistry:Clients:1:{field}"] = value;

        var exception = Assert.Throws<ServiceClientRegistryConfigurationException>(() => Register(settings));

        Assert.Equal($"Configuration error: ServiceClientRegistry:Clients[1] {expected}.", exception.Message);
    }

    [Theory]
    [InlineData("ClientCode")]
    [InlineData("ServiceName")]
    [InlineData("AllowedAudience")]
    [InlineData("CredentialHash")]
    [InlineData("CredentialVersion")]
    public void Startup_WhenAFieldIsRejected_NeverEchoesItsValue(string field)
    {
        var settings = Entry(0);
        // Malformed for every field: surrounding whitespace is never an exact value, and it is no accepted name.
        settings[$"ServiceClientRegistry:Clients:0:{field}"] = " " + SentinelValue + " ";

        var exception = Assert.Throws<ServiceClientRegistryConfigurationException>(() => Register(settings));

        Assert.DoesNotContain(SentinelValue, exception.ToString(), StringComparison.Ordinal);
        Assert.Contains("Clients[0] " + field, exception.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("", "Tenants[1] is required")]
    [InlineData("not-a-guid", "Tenants[1] is malformed")]
    [InlineData("00000000-0000-0000-0000-000000000000", "Tenants[1] is malformed")]
    [InlineData("11111111-1111-4111-8111-111111111111", "Tenants[1] is a duplicate")]
    public void Startup_WhenATenantIsBlankMalformedOrRepeated_Stops(string second, string expected)
    {
        var settings = Entry(0, tenants: ["11111111-1111-4111-8111-111111111111", second]);

        var exception = Assert.Throws<ServiceClientRegistryConfigurationException>(() => Register(settings));

        Assert.Equal($"Configuration error: ServiceClientRegistry:Clients[0] {expected}.", exception.Message);
    }

    [Fact]
    public void Startup_WhenClientCodeIsRepeated_Stops_NamingTheSecondEntry()
    {
        var settings = Entry(0);
        foreach (var pair in Entry(1)) settings[pair.Key] = pair.Value;

        var exception = Assert.Throws<ServiceClientRegistryConfigurationException>(() => Register(settings));

        Assert.Equal("Configuration error: ServiceClientRegistry:Clients[1] ClientCode is a duplicate.", exception.Message);
    }

    [Theory]
    [InlineData("ServiceClientRegistry:Clients:0:Tenant:0")] // a misspelled Tenants would otherwise mean "no grants", silently
    [InlineData("ServiceClientRegistry:Clients:0:CredentialSecret")]
    public void Startup_WhenAnEntryCarriesAnUnknownField_Stops_WithoutNamingIt(string key)
    {
        var settings = Entry(0);
        settings[key] = SentinelValue;

        var exception = Assert.Throws<ServiceClientRegistryConfigurationException>(() => Register(settings));

        Assert.Equal(
            "Configuration error: ServiceClientRegistry:Clients[0] an unknown field is not part of the contract.",
            exception.Message);
    }

    [Fact]
    public void Startup_WhenTenantsIsASingleValueInsteadOfAList_Stops_RatherThanReadingItAsNoTenants()
    {
        var settings = Entry(0);
        settings["ServiceClientRegistry:Clients:0:Tenants"] = "11111111-1111-4111-8111-111111111111";

        var exception = Assert.Throws<ServiceClientRegistryConfigurationException>(() => Register(settings));

        Assert.Equal("Configuration error: ServiceClientRegistry:Clients[0] Tenants must be a list.", exception.Message);
    }

    [Theory]
    [InlineData("ServiceClientRegistry:Clients", "Configuration error: ServiceClientRegistry Clients must be a list.")]
    [InlineData("ServiceClientRegistry", "Configuration error: ServiceClientRegistry must be a section.")]
    public void Startup_WhenTheSectionOrItsListIsASingleValue_Stops_RatherThanReadingItAsEmpty(string key, string expected)
    {
        var exception = Assert.Throws<ServiceClientRegistryConfigurationException>(
            () => Register(new Dictionary<string, string?> { [key] = SentinelValue }));

        Assert.Equal(expected, exception.Message);
    }

    [Fact]
    public void Startup_WhenKeysDifferOnlyInCase_ReadsThemAsConfigurationDoes()
    {
        // Configuration keys are case-insensitive (an environment variable may spell them in upper case).
        var tenant = Guid.NewGuid();
        var services = Register(new Dictionary<string, string?>
        {
            ["SERVICECLIENTREGISTRY:CLIENTS:0:CLIENTCODE"] = "registry-validation-upper",
            ["serviceclientregistry:clients:0:servicename"] = "Diten.MDM",
            ["ServiceClientRegistry:clients:0:allowedAudience"] = "TRUSTED_WORKFLOW_CONSUMER",
            ["ServiceClientRegistry:Clients:0:CREDENTIALHASH"] = RegistryStartup.NewHash(),
            ["ServiceClientRegistry:Clients:0:credentialversion"] = "v1",
            ["ServiceClientRegistry:Clients:0:TENANTS:0"] = tenant.ToString("D")
        });

        using var provider = services.BuildServiceProvider();
        var declared = Assert.Single(provider.GetRequiredService<ServiceClientRegistryDeclarations>().Clients);
        Assert.Equal("registry-validation-upper", declared.ClientCode);
        Assert.Equal([tenant], declared.Tenants);
    }

    [Fact]
    public void Startup_WhenTheSectionCarriesAnUnknownField_Stops()
    {
        var settings = Entry(0);
        settings["ServiceClientRegistry:Client:0:ClientCode"] = SentinelValue;

        var exception = Assert.Throws<ServiceClientRegistryConfigurationException>(() => Register(settings));

        Assert.DoesNotContain(SentinelValue, exception.ToString(), StringComparison.Ordinal);
    }

    // ── MOD-0033-FU03 DL-1 — TRUSTED_MDM_REFERENCE_CONSUMER declarations ────────────────────────────────────────────

    [Theory]
    [InlineData("svc-manufacturing", "Diten.Manufacturing")]
    [InlineData("svc-supplychain", "Diten.SupplyChain")]
    [InlineData("svc-goal", "Diten.GOAL")]
    public void Startup_WhenAReferenceClientIsDeclaredForTheMdmAudience_AcceptsIt(string clientCode, string serviceName)
    {
        // AC-8: the three owner-confirmed declarations validate.
        var tenant = Guid.NewGuid();
        var settings = Entry(0, clientCode: clientCode, tenants: [tenant.ToString("D")]);
        settings["ServiceClientRegistry:Clients:0:ServiceName"] = serviceName;
        settings["ServiceClientRegistry:Clients:0:AllowedAudience"] = "TRUSTED_MDM_REFERENCE_CONSUMER";

        using var provider = Register(settings).BuildServiceProvider();

        var declared = Assert.Single(provider.GetRequiredService<ServiceClientRegistryDeclarations>().Clients);
        Assert.Equal((clientCode, serviceName, "TRUSTED_MDM_REFERENCE_CONSUMER"),
            (declared.ClientCode, declared.ServiceName, declared.AllowedAudience));
        Assert.Equal([tenant], declared.Tenants);
    }

    [Theory]
    [InlineData("Diten.SupplyChain", "TRUSTED_WORKFLOW_CONSUMER")]
    [InlineData("Diten.MDM", "TRUSTED_MDM_REFERENCE_CONSUMER")]
    [InlineData("Diten.Manufacturing", "TRUSTED_AUDIT_SOURCE_INGEST")]
    [InlineData("Diten.GOAL", "TRUSTED_REFERENCE_DATA_CONSUMER")]
    [InlineData("Diten.Procurement", "TRUSTED_MDM_REFERENCE_CONSUMER")]
    public void Startup_WhenADeclaredPairIsOutsideTheTable_Stops_NamingIndexAndFieldWithoutAValue(string serviceName, string audience)
    {
        // AC-8: the pair check stops startup; the message names the entry index and the field, and no value.
        var settings = Entry(0, clientCode: "registry-validation-first");
        foreach (var pair in Entry(1, clientCode: "svc-supplychain")) settings[pair.Key] = pair.Value;
        settings["ServiceClientRegistry:Clients:1:ServiceName"] = serviceName;
        settings["ServiceClientRegistry:Clients:1:AllowedAudience"] = audience;

        var exception = Assert.Throws<ServiceClientRegistryConfigurationException>(() => Register(settings));

        Assert.Equal("Configuration error: ServiceClientRegistry:Clients[1] ServiceName is not a service the issuer accepts.", exception.Message);
        Assert.DoesNotContain(serviceName, exception.ToString(), StringComparison.Ordinal);
        Assert.DoesNotContain(audience, exception.ToString(), StringComparison.Ordinal);
        Assert.DoesNotContain("svc-supplychain", exception.ToString(), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Startup_WhenAReferenceClientDeclarationHasNoAudience_Stops(bool keyPresent)
    {
        // AC-5: a new client without AllowedAudience never reaches the legacy audit default — startup stops.
        var settings = Entry(0, clientCode: "svc-manufacturing");
        settings["ServiceClientRegistry:Clients:0:ServiceName"] = "Diten.Manufacturing";
        if (keyPresent) settings["ServiceClientRegistry:Clients:0:AllowedAudience"] = "";
        else settings.Remove("ServiceClientRegistry:Clients:0:AllowedAudience");

        var exception = Assert.Throws<ServiceClientRegistryConfigurationException>(() => Register(settings));

        Assert.Equal("Configuration error: ServiceClientRegistry:Clients[0] AllowedAudience is required.", exception.Message);
    }

    // ── MOD-0033-FU04 DL-1 — TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER declarations ────────────────────────────────────────

    [Fact]
    public void Startup_WhenTheSupplierEligibilityClientIsDeclaredBesideTheMdmReferenceClient_AcceptsBoth()
    {
        // AC-8: one service name, two identities — svc-supplychain (MDM audience) and the new client.
        var tenant = Guid.NewGuid();
        var settings = Entry(0, clientCode: "svc-supplychain", tenants: [tenant.ToString("D")]);
        settings["ServiceClientRegistry:Clients:0:ServiceName"] = "Diten.SupplyChain";
        settings["ServiceClientRegistry:Clients:0:AllowedAudience"] = "TRUSTED_MDM_REFERENCE_CONSUMER";
        foreach (var pair in Entry(1, clientCode: "svc-supplychain-supplier-eligibility", tenants: [tenant.ToString("D")]))
            settings[pair.Key] = pair.Value;
        settings["ServiceClientRegistry:Clients:1:ServiceName"] = "Diten.SupplyChain";
        settings["ServiceClientRegistry:Clients:1:AllowedAudience"] = "TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER";

        using var provider = Register(settings).BuildServiceProvider();

        var declared = provider.GetRequiredService<ServiceClientRegistryDeclarations>().Clients;
        Assert.Equal(
            [
                ("svc-supplychain", "Diten.SupplyChain", "TRUSTED_MDM_REFERENCE_CONSUMER"),
                ("svc-supplychain-supplier-eligibility", "Diten.SupplyChain", "TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER")
            ],
            declared.Select(client => (client.ClientCode, client.ServiceName, client.AllowedAudience)).ToArray());
        Assert.All(declared, client => Assert.Equal([tenant], client.Tenants));
    }

    [Theory]
    [InlineData("Diten.SupplyChain", "TRUSTED_WORKFLOW_CONSUMER")]
    [InlineData("Diten.MDM", "TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER")]
    [InlineData("Diten.Procurement", "TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER")]
    [InlineData("Diten.Manufacturing", "TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER")]
    [InlineData("Diten.GOAL", "TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER")]
    [InlineData("Diten.SupplyChainService", "TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER")]
    public void Startup_WhenASupplierEligibilityDeclarationIsOutsideTheTable_Stops_NamingIndexAndFieldWithoutAValue(
        string serviceName, string audience)
    {
        // AC-5 / AC-8: the pair check stops startup; the message names the entry index and the field, and no value.
        var settings = Entry(0, clientCode: "registry-validation-first");
        foreach (var pair in Entry(1, clientCode: "svc-supplychain-supplier-eligibility")) settings[pair.Key] = pair.Value;
        settings["ServiceClientRegistry:Clients:1:ServiceName"] = serviceName;
        settings["ServiceClientRegistry:Clients:1:AllowedAudience"] = audience;

        var exception = Assert.Throws<ServiceClientRegistryConfigurationException>(() => Register(settings));

        Assert.Equal("Configuration error: ServiceClientRegistry:Clients[1] ServiceName is not a service the issuer accepts.", exception.Message);
        Assert.DoesNotContain(serviceName, exception.ToString(), StringComparison.Ordinal);
        Assert.DoesNotContain(audience, exception.ToString(), StringComparison.Ordinal);
        Assert.DoesNotContain("svc-supplychain-supplier-eligibility", exception.ToString(), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Startup_WhenTheSupplierEligibilityDeclarationHasNoAudience_Stops(bool keyPresent)
    {
        // AC-6: the new client without AllowedAudience never reaches the legacy audit default — startup stops.
        var settings = Entry(0, clientCode: "svc-supplychain-supplier-eligibility");
        settings["ServiceClientRegistry:Clients:0:ServiceName"] = "Diten.SupplyChain";
        if (keyPresent) settings["ServiceClientRegistry:Clients:0:AllowedAudience"] = "";
        else settings.Remove("ServiceClientRegistry:Clients:0:AllowedAudience");

        var exception = Assert.Throws<ServiceClientRegistryConfigurationException>(() => Register(settings));

        Assert.Equal("Configuration error: ServiceClientRegistry:Clients[0] AllowedAudience is required.", exception.Message);
    }

    // ── MOD-0033-FU05 DL-1 — svc-platform declarations ──────────────────────────────────────────────────────────────

    [Fact]
    public void Startup_WhenThePlatformClientIsDeclaredForTheMdmAudience_AcceptsItWithBothTenants()
    {
        // AC-7: the declaration IA-1 will make, with two tenants.
        Guid[] tenants = [Guid.NewGuid(), Guid.NewGuid()];
        var settings = Entry(0, clientCode: "svc-platform", tenants: tenants.Select(tenant => tenant.ToString("D")).ToArray());
        settings["ServiceClientRegistry:Clients:0:ServiceName"] = "Diten.Platform";
        settings["ServiceClientRegistry:Clients:0:AllowedAudience"] = "TRUSTED_MDM_REFERENCE_CONSUMER";

        using var provider = Register(settings).BuildServiceProvider();

        var declared = Assert.Single(provider.GetRequiredService<ServiceClientRegistryDeclarations>().Clients);
        Assert.Equal(("svc-platform", "Diten.Platform", "TRUSTED_MDM_REFERENCE_CONSUMER"),
            (declared.ClientCode, declared.ServiceName, declared.AllowedAudience));
        Assert.Equal(tenants, declared.Tenants);
    }

    [Theory]
    // AC-7: the audiences Platform receives itself, Procurement's, and the receiver asking for itself.
    [InlineData("Diten.Platform", "TRUSTED_AUDIT_SOURCE_INGEST")]
    [InlineData("Diten.Platform", "TRUSTED_WORKFLOW_CONSUMER")]
    [InlineData("Diten.Platform", "TRUSTED_REFERENCE_DATA_CONSUMER")]
    [InlineData("Diten.Platform", "TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER")]
    [InlineData("Diten.MDM", "TRUSTED_MDM_REFERENCE_CONSUMER")]
    // AC-3 / Failure Path: spelling variants of the service name.
    [InlineData("diten.platform", "TRUSTED_MDM_REFERENCE_CONSUMER")]
    [InlineData("DITEN.PLATFORM", "TRUSTED_MDM_REFERENCE_CONSUMER")]
    [InlineData("Diten.Platform ", "TRUSTED_MDM_REFERENCE_CONSUMER")]
    [InlineData(" Diten.Platform", "TRUSTED_MDM_REFERENCE_CONSUMER")]
    [InlineData("Diten.Platform\t", "TRUSTED_MDM_REFERENCE_CONSUMER")]
    [InlineData("Diten.PlatformService", "TRUSTED_MDM_REFERENCE_CONSUMER")]
    [InlineData("Diten.Platform.API", "TRUSTED_MDM_REFERENCE_CONSUMER")]
    [InlineData("Diten.Plat", "TRUSTED_MDM_REFERENCE_CONSUMER")]
    public void Startup_WhenAPlatformDeclarationIsOutsideTheTable_Stops_NamingIndexAndFieldWithoutAValue(string serviceName, string audience)
    {
        var settings = Entry(0, clientCode: "registry-validation-first");
        foreach (var pair in Entry(1, clientCode: "svc-platform")) settings[pair.Key] = pair.Value;
        settings["ServiceClientRegistry:Clients:1:ServiceName"] = serviceName;
        settings["ServiceClientRegistry:Clients:1:AllowedAudience"] = audience;

        var exception = Assert.Throws<ServiceClientRegistryConfigurationException>(() => Register(settings));

        Assert.Equal("Configuration error: ServiceClientRegistry:Clients[1] ServiceName is not a service the issuer accepts.", exception.Message);
        Assert.DoesNotContain(serviceName, exception.Message, StringComparison.Ordinal);
        Assert.DoesNotContain(audience, exception.ToString(), StringComparison.Ordinal);
        Assert.DoesNotContain("svc-platform", exception.ToString(), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Startup_WhenThePlatformDeclarationHasNoAudience_Stops(bool keyPresent)
    {
        // AC-6: svc-platform without AllowedAudience never reaches the legacy audit default — startup stops.
        var settings = Entry(0, clientCode: "svc-platform");
        settings["ServiceClientRegistry:Clients:0:ServiceName"] = "Diten.Platform";
        if (keyPresent) settings["ServiceClientRegistry:Clients:0:AllowedAudience"] = "";
        else settings.Remove("ServiceClientRegistry:Clients:0:AllowedAudience");

        var exception = Assert.Throws<ServiceClientRegistryConfigurationException>(() => Register(settings));

        Assert.Equal("Configuration error: ServiceClientRegistry:Clients[0] AllowedAudience is required.", exception.Message);
    }

    private static IServiceCollection Register(Dictionary<string, string?> settings)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddServiceClientRegistry(new ConfigurationBuilder().AddInMemoryCollection(settings).Build());
        return services;
    }

    private static Dictionary<string, string?> Entry(
        int index, string clientCode = "registry-validation-client", string[]? tenants = null)
    {
        var prefix = $"ServiceClientRegistry:Clients:{index}:";
        var settings = new Dictionary<string, string?>
        {
            [prefix + "ClientCode"] = clientCode,
            [prefix + "ServiceName"] = "Diten.MDM",
            [prefix + "AllowedAudience"] = "TRUSTED_WORKFLOW_CONSUMER",
            [prefix + "CredentialHash"] = RegistryStartup.NewHash(),
            [prefix + "CredentialVersion"] = "v1"
        };
        for (var tenant = 0; tenant < (tenants?.Length ?? 0); tenant++)
            settings[prefix + $"Tenants:{tenant}"] = tenants![tenant];
        return settings;
    }
}
