using System.Diagnostics;
using System.Net.Http.Headers;
using Diten.InventoryService.Application.Features.Warehouse;
using Diten.InventoryService.Application.Features.Warehouse.Ports;
using Diten.InventoryService.Infrastructure.Warehouse;
using Diten.InventoryService.Tests.TestInfrastructure;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Diten.InventoryService.Tests.Warehouse;

/// <summary>
/// MOD-0178-FU01 DL-2 AC-16 / AC-17 (pack §8.5 item 4, r3 F-1 / F-2) — CRM-ACCOUNT-LOOKUP §9 fixtures by name against the PRODUCTION classifier
/// (<see cref="WarehouseCustomerDirectory.Classify"/>; "the fixtures are the consumer's test") and the PRODUCTION adapter's HTTP paths (400 / 401
/// / 403 / 404 / 500 / 503, timeout, unreachable) over <see cref="FakeCrmLookup"/>.
/// </summary>
public sealed class WarehouseCustomerDirectoryTests
{
    private static readonly Guid Account = Guid.Parse("3c9a1f2e-7b4d-4e61-9a2c-5d8e0f1a2b3c");

    public static TheoryData<string, string, CustomerCheck> Fixtures() => new()
    {
        { "F-OK", FakeCrmLookup.Body(Account, "active", true), CustomerCheck.Valid },
        { "F-NE-inactive", FakeCrmLookup.Body(Account, "inactive", false), CustomerCheck.NotActive },
        { "F-NE-draft", FakeCrmLookup.Body(Account, "draft", false), CustomerCheck.NotActive },
        { "F-NE-suspended", FakeCrmLookup.Body(Account, "suspended", false), CustomerCheck.NotActive },
        { "F-NE-archived", FakeCrmLookup.Body(Account, "archived", false), CustomerCheck.NotActive },
        { "F-UNK (closed, not in the set)", FakeCrmLookup.Body(Account, "closed", false), CustomerCheck.NotActive },
        { "F-C1 (isBillable true + suspended)", FakeCrmLookup.Body(Account, "suspended", true), CustomerCheck.Unavailable },
        { "F-C4 (isBillable false + active)", FakeCrmLookup.Body(Account, "active", false), CustomerCheck.Unavailable },
        { "F-C2 (another accountId)", FakeCrmLookup.Body(Account, "active", true, answeredId: Guid.NewGuid().ToString("D")), CustomerCheck.Unavailable },
        { "F-C3 (no isBillable)", FakeCrmLookup.Body(Account, "active", null), CustomerCheck.Unavailable },
        { "F-V (crm-account-lookup/2.0)", FakeCrmLookup.Body(Account, "active", true, version: "crm-account-lookup/2.0"), CustomerCheck.Unavailable },
        { "status case differs (Active)", FakeCrmLookup.Body(Account, "Active", true), CustomerCheck.Unavailable },
        { "empty code", FakeCrmLookup.Body(Account, "active", true, code: ""), CustomerCheck.Unavailable },
        { "empty name", FakeCrmLookup.Body(Account, "active", true, name: " "), CustomerCheck.Unavailable },
        { "upper-case accountId of the same account", FakeCrmLookup.Body(Account, "active", true, answeredId: Account.ToString("D").ToUpperInvariant()), CustomerCheck.Valid },
        { "isBillable null", """{"data":{"accountId":"3c9a1f2e-7b4d-4e61-9a2c-5d8e0f1a2b3c","code":"C","name":"N","status":"active","isBillable":null,"contractVersion":"crm-account-lookup/1.0"}}""", CustomerCheck.Unavailable },
        { "isBillable as text", """{"data":{"accountId":"3c9a1f2e-7b4d-4e61-9a2c-5d8e0f1a2b3c","code":"C","name":"N","status":"active","isBillable":"true","contractVersion":"crm-account-lookup/1.0"}}""", CustomerCheck.Unavailable },
        { "no contractVersion", """{"data":{"accountId":"3c9a1f2e-7b4d-4e61-9a2c-5d8e0f1a2b3c","code":"C","name":"N","status":"active","isBillable":true}}""", CustomerCheck.Unavailable },
        { "no data", """{"accountId":"3c9a1f2e-7b4d-4e61-9a2c-5d8e0f1a2b3c","code":"C","name":"N","status":"active","isBillable":true,"contractVersion":"crm-account-lookup/1.0"}""", CustomerCheck.Unavailable },
        { "unparsable body", "<html>gateway</html>", CustomerCheck.Unavailable }
    };

    /// <summary>
    /// Sabotages: S-FU01-16b (no isBillable ↔ status check) → F-C1 / F-C4 red; S-FU01-16c (no accountId equality) → F-C2 red; S-FU01-16d (no
    /// contractVersion prefix) → F-V red; S-FU01-17 (no eligibility: isBillable false → Valid) → F-NE red; S-FU01-17b (the four known passive codes
    /// decide) → F-UNK red.
    /// </summary>
    [Theory]
    [MemberData(nameof(Fixtures))]
    public void AC16_AC17_the_contract_fixtures_classify_with_the_production_classifier(string fixture, string body, CustomerCheck expected)
        => Assert.True(expected == WarehouseCustomerDirectory.Classify(Account, body).Check, fixture);

    private static (WarehouseCustomerDirectory Directory, FakeCrmLookup Crm, Guid Tenant) Directory()
    {
        var crm = new FakeCrmLookup();
        var tenant = Guid.NewGuid();
        var http = new HttpClient(crm) { BaseAddress = new Uri("http://gateway.test/") };
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TestTokens.Mint(tenant, Guid.NewGuid(), Guid.NewGuid(), []));
        return (new WarehouseCustomerDirectory(http, NullLogger<WarehouseCustomerDirectory>.Instance), crm, tenant);
    }

    /// <summary>
    /// The non-200 answers (F-404, F-403, F-503 and 400 / 401 / 500) and no answer. Sabotages: S-FU01-16 (Unavailable mapped to Valid) → the
    /// 400 / 5xx rows red; S-FU01-16e (401 / 403 mapped to anything but Unavailable — r2's Forbidden) → F-403 / 401 red; S-FU01-15 (404 taken as
    /// valid) → F-404 red.
    /// </summary>
    [Theory]
    [InlineData("F-404", 404, CustomerCheck.NotFound)]
    [InlineData("F-403 (key not assigned)", 403, CustomerCheck.Unavailable)]
    [InlineData("401", 401, CustomerCheck.Unavailable)]
    [InlineData("400", 400, CustomerCheck.Unavailable)]
    [InlineData("500", 500, CustomerCheck.Unavailable)]
    [InlineData("F-503", 503, CustomerCheck.Unavailable)]
    public async Task AC15_AC16_every_non_200_answer_has_its_class(string fixture, int status, CustomerCheck expected)
    {
        var (directory, crm, tenant) = Directory();
        var account = crm.Account(tenant, _ => new CrmAnswer(status, """{"data":null,"errors":["x"]}"""));
        if (status == 404) account = Guid.NewGuid(); // CRM's own 404: an account it does not know
        Assert.True(expected == await directory.ValidateAsync(account), fixture);
    }

    [Fact]
    public async Task AC16_a_hanging_or_unreachable_CRM_is_unavailable_within_the_bound()
    {
        var (directory, crm, tenant) = Directory();
        var hanging = crm.Account(tenant, _ => new CrmAnswer(200, Hang: true));
        var gone = crm.Account(tenant, _ => new CrmAnswer(200, Unreachable: true));
        var clock = Stopwatch.StartNew();
        Assert.Equal(CustomerCheck.Unavailable, await directory.ValidateAsync(hanging));
        Assert.True(clock.Elapsed < TimeSpan.FromSeconds(10), $"the 2 s bound did not hold: {clock.Elapsed}");
        Assert.Equal(CustomerCheck.Unavailable, await directory.ValidateAsync(gone));
    }

    /// <summary>
    /// AC-16 / AC-23 (r3 F-2): no FORBIDDEN code — a 401 / 403 of CRM is "unavailable" (contract §5 / §6); the three codes are the catalogue's.
    /// </summary>
    [Fact]
    public void AC16_AC23_the_catalogue_has_the_three_customer_codes_and_no_forbidden_one()
    {
        Assert.Contains("WMS_CUSTOMER_NOT_FOUND", WarehouseErrorCodes.All);
        Assert.Contains("WMS_CUSTOMER_NOT_ACTIVE", WarehouseErrorCodes.All);
        Assert.Contains("WMS_CUSTOMER_DIRECTORY_UNAVAILABLE", WarehouseErrorCodes.All);
        Assert.DoesNotContain(WarehouseErrorCodes.All, c => c.StartsWith("WMS_CUSTOMER", StringComparison.Ordinal) && c.Contains("FORBIDDEN", StringComparison.Ordinal));
    }
}
