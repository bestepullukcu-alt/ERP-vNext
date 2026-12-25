using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Application.Features.SupplierActorBindings;
using Diten.AuthService.Domain.Enums;
using MongoDB.Driver;

namespace Diten.AuthService.Application.Tests.SupplierBindings;

/// <summary>
/// MOD-0360-FU01 AC-27 (owner decision F-5) — <c>eligibleForTransactions = true</c> is not enough. The supplier's
/// onboarding must be <c>Approved</c> (not <c>Draft</c>, <c>InReview</c>, <c>Rejected</c>, not null) and
/// <c>purchasingEnabled</c> must be true (not false, not null); otherwise 422 <c>SUPPLIER_NOT_ELIGIBLE</c> with the
/// reason of the FIRST failing condition, and nothing is written. Both commands are measured: create and code
/// correction. Bodies are the contract's 200 example with exactly the named member changed.
/// Sabotage: reduce the rule to <c>eligibleForTransactions</c> alone → the Rejected / purchasing-disabled cases go red.
/// </summary>
[Collection(SupplierBindingCollection.Name)]
[Trait("Category", "Mongo")]
public sealed class BindRequiresApprovedAndPurchasingTests(SupplierBindingTestHost host)
{
    private static readonly string[] Both = [SupplierBindingTestHost.Manage, SupplierBindingTestHost.Read];

    public static IEnumerable<object?[]> NotBindable() =>
    [
        ["onboardingStatus", "Draft", "ONBOARDING_NOT_APPROVED"],
        ["onboardingStatus", "InReview", "ONBOARDING_NOT_APPROVED"],
        ["onboardingStatus", "Rejected", "ONBOARDING_NOT_APPROVED"],
        ["onboardingStatus", null, "ONBOARDING_NOT_APPROVED"],
        ["purchasingEnabled", false, "PURCHASING_DISABLED"],
        ["purchasingEnabled", null, "PURCHASING_DISABLED"]
    ];

    [Theory]
    [MemberData(nameof(NotBindable))]
    public async Task Create_is_422_with_the_reason_and_writes_nothing(string member, object? value, string reason)
    {
        var tenantId = Guid.NewGuid();
        var (_, token) = await host.ActorAsync(tenantId, Both);
        var code = "F5-" + Guid.NewGuid().ToString("N")[..10];
        host.Twin.EligibleExcept(code, "SUP-50000001", body => Set(body, member, value));
        using var client = host.Client(token, tenantId);

        var response = await SupplierBindingTestHost.PostCreateAsync(client, SupplierBindingTestHost.NewEmail(), Guid.NewGuid(), code);
        var body = await SupplierBindingTestHost.JsonAsync(response);

        Assert.True(response.StatusCode == HttpStatusCode.UnprocessableEntity, $"got {(int)response.StatusCode}: {body}");
        Assert.Equal("SUPPLIER_NOT_ELIGIBLE", SupplierBindingTestHost.ErrorCode(body));
        Assert.Equal(reason, SupplierBindingTestHost.ErrorParam(body, "reason"));
        Assert.Equal(0, await host.BindingCountAsync(tenantId));
        Assert.Equal(1, await host.AccountCountAsync(tenantId));
    }

    [Theory]
    [MemberData(nameof(NotBindable))]
    public async Task Code_correction_is_422_with_the_reason_and_changes_nothing(string member, object? value, string reason)
    {
        var tenantId = Guid.NewGuid();
        var (_, token) = await host.ActorAsync(tenantId, Both);
        var (bound, canonical) = host.EligibleSupplier();
        using var client = host.Client(token, tenantId);
        var bindingId = (await host.CreateBindingAsync(client, SupplierBindingTestHost.NewEmail(), Guid.NewGuid(), bound)).GetProperty("binding").GetProperty("id").GetGuid();
        var code = "F5-" + Guid.NewGuid().ToString("N")[..10];
        host.Twin.EligibleExcept(code, "SUP-50000002", body => Set(body, member, value));

        var response = await client.PostAsJsonAsync($"api/users/supplier-bindings/{bindingId}/correct-code",
            new { expectedRevision = 1, supplierCode = code, reason = "F-5 case" });
        var body = await SupplierBindingTestHost.JsonAsync(response);

        Assert.True(response.StatusCode == HttpStatusCode.UnprocessableEntity, $"got {(int)response.StatusCode}: {body}");
        Assert.Equal("SUPPLIER_NOT_ELIGIBLE", SupplierBindingTestHost.ErrorCode(body));
        Assert.Equal(reason, SupplierBindingTestHost.ErrorParam(body, "reason"));
        var stored = await host.Bindings.Find(x => x.Id == bindingId).SingleAsync();
        Assert.Equal((canonical, 1, SupplierActorBindingStatus.Active), (stored.SupplierCode, stored.Revision, stored.Status));
    }

    [Fact]
    public async Task With_all_three_conditions_true_the_binding_is_made()
    {
        var tenantId = Guid.NewGuid();
        var (_, token) = await host.ActorAsync(tenantId, Both);
        var (code, canonical) = host.EligibleSupplier();
        using var client = host.Client(token, tenantId);

        var created = await host.CreateBindingAsync(client, SupplierBindingTestHost.NewEmail(), Guid.NewGuid(), code);

        Assert.Equal(canonical, created.GetProperty("binding").GetProperty("supplierCode").GetString());
        Assert.Equal(1, await host.BindingCountAsync(tenantId));
    }

    [Fact]
    public async Task The_first_failing_condition_names_the_reason()
    {
        // Not active AND not approved AND purchasing disabled: the reason is the first one in the pack's order.
        var tenantId = Guid.NewGuid();
        var (_, token) = await host.ActorAsync(tenantId, Both);
        var code = "F5-" + Guid.NewGuid().ToString("N")[..10];
        host.Twin.EligibleExcept(code, "SUP-50000003", body =>
        {
            body["eligibleForTransactions"] = false;
            body["onboardingStatus"] = "Rejected";
            body["purchasingEnabled"] = false;
        });
        using var client = host.Client(token, tenantId);

        var body = await SupplierBindingTestHost.JsonAsync(
            await SupplierBindingTestHost.PostCreateAsync(client, SupplierBindingTestHost.NewEmail(), Guid.NewGuid(), code));

        Assert.Equal("NOT_ACTIVE", SupplierBindingTestHost.ErrorParam(body, "reason"));
    }

    [Theory]
    [InlineData(true, "Approved", true, null)]
    [InlineData(false, "Approved", true, "NOT_ACTIVE")]
    [InlineData(true, "approved", true, "ONBOARDING_NOT_APPROVED")] // the contract's enum value is exact
    [InlineData(true, "Rejected", true, "ONBOARDING_NOT_APPROVED")]
    [InlineData(true, null, true, "ONBOARDING_NOT_APPROVED")]
    [InlineData(true, "Approved", false, "PURCHASING_DISABLED")]
    [InlineData(true, "Approved", null, "PURCHASING_DISABLED")]
    [InlineData(true, "Rejected", false, "ONBOARDING_NOT_APPROVED")]
    public void The_rule_itself(bool eligible, string? onboarding, bool? purchasing, string? expectedReason)
    {
        var facts = new SupplierEligibilityFacts("SUP-50000004", null, true, "Active", onboarding, purchasing, eligible);

        Assert.Equal(expectedReason, SupplierBindingEligibilityRule.FirstFailingReason(facts));
    }

    private static void Set(JsonObject body, string member, object? value) =>
        body[member] = value switch
        {
            null => null,
            bool flag => JsonValue.Create(flag),
            string text => JsonValue.Create(text),
            _ => throw new ArgumentOutOfRangeException(nameof(value))
        };
}
