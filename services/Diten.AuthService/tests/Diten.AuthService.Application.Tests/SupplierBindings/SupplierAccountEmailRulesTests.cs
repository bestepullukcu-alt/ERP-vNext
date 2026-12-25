using System.Net;
using Diten.AuthService.Domain.Enums;
using MongoDB.Driver;

namespace Diten.AuthService.Application.Tests.SupplierBindings;

/// <summary>
/// MOD-0360-FU01 AC-6 (SQ-1, SQ-13) — the supplier account.
/// <list type="bullet">
/// <item>A new address opens an account of the caller's tenant classified <see cref="AccountKind.Supplier"/>, invited
/// (inactive, must set a password) — and the invitation goes out through TODAY's tenant invitation service.</item>
/// <item>The account takes NO seat of the tenant's user quota: Platform's quota endpoint is never called.</item>
/// <item>An address that belongs to an account of the tenant that is not a supplier account is 409
/// <c>SUPPLIER_BINDING_EMAIL_IS_TENANT_ACCOUNT</c>; nothing is written and the eligibility is not even read.</item>
/// <item>The same address in another tenant is a separate account.</item>
/// <item>The set-password link and its token appear in no answer and no audit row.</item>
/// </list>
/// Sabotage: let a non-supplier account be bound (drop the handler's account-kind refusal) → the 409 cases go red.
/// </summary>
[Collection(SupplierBindingCollection.Name)]
[Trait("Category", "Mongo")]
public sealed class SupplierAccountEmailRulesTests(SupplierBindingTestHost host)
{
    private const string QuotaConsumePath = "/api/internal/quotas/consume";

    [Fact]
    public async Task A_new_address_opens_an_invited_supplier_account_without_a_quota_seat_and_sends_the_invitation()
    {
        var tenantId = Guid.NewGuid();
        var (_, token) = await host.ActorAsync(tenantId, SupplierBindingTestHost.Manage);
        var (code, _) = host.EligibleSupplier();
        var email = "  New.Person." + Guid.NewGuid().ToString("N") + "@Supplier.Test ";
        var normalized = email.Trim().ToLowerInvariant();
        var quotaCallsBefore = host.Platform.CallsTo(QuotaConsumePath).Count;
        using var client = host.Client(token, tenantId);

        var response = await SupplierBindingTestHost.PostCreateAsync(client, email, Guid.NewGuid(), code, "Ada", "Tedarik");
        var raw = await response.Content.ReadAsStringAsync();
        var data = (await SupplierBindingTestHost.JsonAsync(response)).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.True(data.GetProperty("accountCreated").GetBoolean());
        Assert.True(data.GetProperty("invitationSent").GetBoolean());
        Assert.Equal(normalized, data.GetProperty("binding").GetProperty("email").GetString());

        var account = await host.Users.Find(u => u.TenantId == tenantId && u.Email == normalized).SingleAsync();
        Assert.Equal(AccountKind.Supplier, account.AccountKind);
        Assert.True(account.IsSupplierAccount);
        Assert.False(account.IsActive);
        Assert.True(account.IsInvitationPending());
        Assert.Equal(("Ada", "Tedarik"), (account.FirstName, account.LastName));
        Assert.NotNull(account.PasswordResetTokenHash);
        Assert.InRange(account.PasswordResetTokenExpiresAt!.Value, DateTime.UtcNow.AddDays(6.9), DateTime.UtcNow.AddDays(7.1));
        Assert.Equal(data.GetProperty("binding").GetProperty("userId").GetGuid(), account.Id);

        // SQ-13 (2): today's invitation service, to the normalized address.
        Assert.Contains(normalized, host.Emails.SentTo);
        // SQ-13 (1): no seat of the tenant's user quota is asked for.
        Assert.Equal(quotaCallsBefore, host.Platform.CallsTo(QuotaConsumePath).Count);

        // The link and its token are nowhere in the answer or the audit rows.
        Assert.DoesNotContain("set-password", raw, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("setupUrl", raw, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("token", raw, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(account.PasswordResetTokenHash!, raw, StringComparison.Ordinal);
        foreach (var row in await host.AuditRowsOfAsync(tenantId))
        {
            var metadata = row["Metadata"].AsString;
            Assert.DoesNotContain(account.PasswordResetTokenHash!, metadata, StringComparison.Ordinal);
            Assert.DoesNotContain("token", metadata, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("password", metadata, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("http", metadata, StringComparison.OrdinalIgnoreCase);
        }
    }

    [Theory]
    [InlineData(AccountKind.Unknown)]
    [InlineData(AccountKind.Human)]
    [InlineData(AccountKind.Service)]
    public async Task An_address_of_a_tenant_account_is_409_and_nothing_is_written_or_read(AccountKind kind)
    {
        var tenantId = Guid.NewGuid();
        var (_, token) = await host.ActorAsync(tenantId, SupplierBindingTestHost.Manage);
        var (code, _) = host.EligibleSupplier();
        var email = SupplierBindingTestHost.NewEmail();
        var tenantAccount = await host.SeedAccountAsync(tenantId, email, kind);
        using var client = host.Client(token, tenantId);

        // A different letter case is the same address.
        var response = await SupplierBindingTestHost.PostCreateAsync(client, email.ToUpperInvariant(), Guid.NewGuid(), code);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("SUPPLIER_BINDING_EMAIL_IS_TENANT_ACCOUNT", SupplierBindingTestHost.ErrorCode(await SupplierBindingTestHost.JsonAsync(response)));
        Assert.Equal(0, await host.BindingCountAsync(tenantId));
        Assert.Equal(2, await host.AccountCountAsync(tenantId)); // the administrator + the untouched tenant account
        var after = await host.Users.Find(u => u.Id == tenantAccount.Id).SingleAsync();
        Assert.Equal(kind, after.AccountKind);
        Assert.Empty(host.Twin.RequestsFor(code));
        Assert.Empty(await host.AuditRowsOfAsync(tenantId));
        Assert.DoesNotContain(email, host.Emails.SentTo);
    }

    [Fact]
    public async Task The_same_address_in_another_tenant_is_a_separate_account()
    {
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();
        var (_, tokenA) = await host.ActorAsync(tenantA, SupplierBindingTestHost.Manage);
        var (_, tokenB) = await host.ActorAsync(tenantB, SupplierBindingTestHost.Manage);
        var (code, _) = host.EligibleSupplier();
        var email = SupplierBindingTestHost.NewEmail();

        using var clientA = host.Client(tokenA, tenantA);
        using var clientB = host.Client(tokenB, tenantB);
        var inA = await host.CreateBindingAsync(clientA, email, Guid.NewGuid(), code);
        var inB = await host.CreateBindingAsync(clientB, email, Guid.NewGuid(), code);

        Assert.True(inA.GetProperty("accountCreated").GetBoolean());
        Assert.True(inB.GetProperty("accountCreated").GetBoolean());
        var accountA = inA.GetProperty("binding").GetProperty("userId").GetGuid();
        var accountB = inB.GetProperty("binding").GetProperty("userId").GetGuid();
        Assert.NotEqual(accountA, accountB);
        Assert.Equal(tenantA, (await host.Users.Find(u => u.Id == accountA).SingleAsync()).TenantId);
        Assert.Equal(tenantB, (await host.Users.Find(u => u.Id == accountB).SingleAsync()).TenantId);
    }

    [Fact]
    public async Task A_new_account_needs_a_first_and_a_last_name()
    {
        var tenantId = Guid.NewGuid();
        var (_, token) = await host.ActorAsync(tenantId, SupplierBindingTestHost.Manage);
        var (code, _) = host.EligibleSupplier();
        using var client = host.Client(token, tenantId);

        var response = await SupplierBindingTestHost.PostCreateAsync(client, SupplierBindingTestHost.NewEmail(), Guid.NewGuid(), code, firstName: " ", lastName: null);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("SUPPLIER_BINDING_ACCOUNT_NAME_REQUIRED", SupplierBindingTestHost.ErrorCode(await SupplierBindingTestHost.JsonAsync(response)));
        Assert.Equal(0, await host.BindingCountAsync(tenantId));
        Assert.Equal(1, await host.AccountCountAsync(tenantId));
    }

    [Fact]
    public async Task When_the_invitation_mail_fails_the_binding_stands_and_the_answer_says_so()
    {
        var tenantId = Guid.NewGuid();
        var (_, token) = await host.ActorAsync(tenantId, SupplierBindingTestHost.Manage);
        var (code, _) = host.EligibleSupplier();
        using var client = host.Client(token, tenantId);

        host.Emails.Fail = true;
        HttpResponseMessage response;
        try
        {
            response = await SupplierBindingTestHost.PostCreateAsync(client, SupplierBindingTestHost.NewEmail(), Guid.NewGuid(), code);
        }
        finally
        {
            host.Emails.Fail = false;
        }

        var data = (await SupplierBindingTestHost.JsonAsync(response)).GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.True(data.GetProperty("accountCreated").GetBoolean());
        Assert.False(data.GetProperty("invitationSent").GetBoolean());
        Assert.Equal(1, await host.BindingCountAsync(tenantId));
    }
}
