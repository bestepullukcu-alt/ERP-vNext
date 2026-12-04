using System.Net;
using System.Net.Http.Json;
using Diten.AuthService.Application.Common;
using Diten.AuthService.Application.Features.Users.Commands;
using Diten.AuthService.Application.Features.Users.Handlers.CommandHandlers;
using Diten.AuthService.Application.Features.Users.Services;
using Diten.AuthService.Application.Features.Users.Validators;
using Diten.AuthService.Application.Tests.Testing;
using Diten.AuthService.Domain.Authorization;
using Diten.AuthService.Domain.Entities;
using Diten.AuthService.Domain.Enums;
using Diten.AuthService.Persistence.Seed;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;

namespace Diten.AuthService.Application.Tests.SupplierBindings;

/// <summary>
/// MOD-0360-FU01 A-3 / owner decision S-2 (2026-11-14) — a SUPPLIER ACCOUNT IS OPENED BY THE BINDING COMMAND ONLY.
/// Measured before the fix (2026-11-14): with <c>auth.users.account-kind.manage</c>, create / set-account-kind /
/// update all accepted <c>Supplier</c> (201 / 200 / 200), and set-account-kind turned a supplier account into
/// <c>Human</c>. Now:
/// <list type="bullet">
/// <item>"Supplier" typed into any of the three doors is refused like an undefined word (400) and nothing is written;</item>
/// <item>behind the validator, the writer and the create handler have their own line (a caller that skips the
/// validator still cannot make a supplier account);</item>
/// <item>the other direction is closed too: a supplier account's kind is not changed by either door.</item>
/// </list>
/// Sabotage 1: let <c>IsDefinedKindName</c> read every enum name again → the three 400 cases go red.
/// Sabotage 2: remove the two Supplier lines of <c>AccountKindWriter</c> → the writer cases and the "stays a supplier
/// account" cases go red.
/// </summary>
[Collection(SupplierBindingCollection.Name)]
[Trait("Category", "Mongo")]
public sealed class SupplierKindOnlyThroughBindingTests(SupplierBindingTestHost host)
{
    private static readonly string[] UserAdministrator =
        ["auth.users.create", "auth.users.update", "auth.users.read", ExplicitGrantOnlyPermissions.UsersAccountKindManage];

    [Theory]
    [InlineData("Supplier")]
    [InlineData("supplier")]
    [InlineData(" SUPPLIER ")]
    public async Task Create_user_with_the_kind_Supplier_is_400_and_opens_no_account(string kind)
    {
        var tenantId = Guid.NewGuid();
        var (_, token) = await host.ActorAsync(tenantId, UserAdministrator);
        using var client = host.Client(token, tenantId);
        var email = SupplierBindingTestHost.NewEmail();

        var response = await client.PostAsJsonAsync("api/users", new { email, firstName = "Out", lastName = "Side", accountKind = kind });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(0, await host.Users.CountDocumentsAsync(u => u.TenantId == tenantId && u.Email == email));
        Assert.Equal(1, await host.AccountCountAsync(tenantId));
    }

    [Fact]
    public async Task Set_account_kind_Supplier_is_400_and_the_kind_stays()
    {
        var tenantId = Guid.NewGuid();
        var (_, token) = await host.ActorAsync(tenantId, UserAdministrator);
        var account = await host.SeedAccountAsync(tenantId, SupplierBindingTestHost.NewEmail(), AccountKind.Unknown);
        using var client = host.Client(token, tenantId);

        var response = await client.PostAsJsonAsync($"api/users/{account.Id}/account-kind", new { kind = "Supplier" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(AccountKind.Unknown, (await host.Users.Find(u => u.Id == account.Id).SingleAsync()).AccountKind);
    }

    [Fact]
    public async Task Update_user_with_the_kind_Supplier_is_400_and_the_kind_stays()
    {
        var tenantId = Guid.NewGuid();
        var (_, token) = await host.ActorAsync(tenantId, UserAdministrator);
        var account = await host.SeedAccountAsync(tenantId, SupplierBindingTestHost.NewEmail(), AccountKind.Human);
        using var client = host.Client(token, tenantId);

        var response = await client.PutAsJsonAsync($"api/users/{account.Id}",
            new { firstName = "Seeded", lastName = "Account", isActive = true, accountKind = "Supplier" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(AccountKind.Human, (await host.Users.Find(u => u.Id == account.Id).SingleAsync()).AccountKind);
    }

    [Theory]
    [InlineData("Human")]
    [InlineData("Unknown")]
    [InlineData("Service")]
    public async Task A_supplier_account_stays_a_supplier_account_through_both_doors(string kind)
    {
        var tenantId = Guid.NewGuid();
        var (_, token) = await host.ActorAsync(tenantId, UserAdministrator);
        var supplier = await host.SeedAccountAsync(tenantId, SupplierBindingTestHost.NewEmail(), AccountKind.Supplier);
        using var client = host.Client(token, tenantId);

        var set = await client.PostAsJsonAsync($"api/users/{supplier.Id}/account-kind", new { kind });
        var update = await client.PutAsJsonAsync($"api/users/{supplier.Id}",
            new { firstName = "Seeded", lastName = "Account", isActive = true, accountKind = kind });

        // Neither door changes it (no change is not an error here, exactly like naming the kind an account already has).
        Assert.Equal(HttpStatusCode.OK, set.StatusCode);
        Assert.Equal(HttpStatusCode.OK, update.StatusCode);
        var stored = await host.Users.Find(u => u.Id == supplier.Id).SingleAsync();
        Assert.Equal(AccountKind.Supplier, stored.AccountKind);
        Assert.True(stored.IsSupplierAccount);
        // The assertion the door answers states the kind the account really has.
        Assert.Equal("Supplier", (await SupplierBindingTestHost.JsonAsync(set)).GetProperty("data").GetProperty("accountKind").GetString());
    }

    [Fact]
    public void The_validators_name_Supplier_as_no_kind()
    {
        Assert.Equal(new[] { "Unknown", "Human", "Service" }, SetAccountKindCommandValidator.AssignableKindNames);
        Assert.False(SetAccountKindCommandValidator.IsDefinedKindName("Supplier"));
        Assert.False(SetAccountKindCommandValidator.IsDefinedKindName(" supplier "));
        Assert.False(SetAccountKindCommandValidator.IsDefinedKindName("3"));
        Assert.True(SetAccountKindCommandValidator.IsDefinedKindName("Human"));
        Assert.True(SetAccountKindCommandValidator.IsDefinedKindName("service"));
        Assert.True(SetAccountKindCommandValidator.IsDefinedKindName("Unknown"));
        Assert.Equal(3, (int)AccountKind.Supplier);
    }

    [Fact]
    public void The_writer_neither_makes_nor_unmakes_a_supplier_account()
    {
        Assert.False(AccountKindWriter.TryParse("Supplier", out var parsed));
        Assert.Equal(AccountKind.Unknown, parsed);
        Assert.True(AccountKindWriter.TryParse("Human", out _));

        var writer = new AccountKindWriter(UserAuditForTests.None());

        var plain = new User("plain@kind.test", "hash:x", "Pla", "In", Guid.NewGuid());
        Assert.Null(writer.Apply(plain, AccountKind.Supplier));
        Assert.Equal(AccountKind.Unknown, plain.AccountKind);

        var supplier = new User("supplier@kind.test", "hash:x", "Sup", "Plier", Guid.NewGuid());
        supplier.SetAccountKind(AccountKind.Supplier);
        foreach (var other in new[] { AccountKind.Human, AccountKind.Unknown, AccountKind.Service })
        {
            Assert.Null(writer.Apply(supplier, other));
            Assert.Equal(AccountKind.Supplier, supplier.AccountKind);
        }

        // Every other change still happens.
        Assert.Equal(new AccountKindChange(AccountKind.Unknown, AccountKind.Human), writer.Apply(plain, AccountKind.Human));
    }

    [Fact]
    public async Task The_create_handler_itself_never_opens_a_supplier_account_even_past_the_validator()
    {
        // Straight into the production handler (the validator sits in the pipeline, not here): the handler's own line.
        var tenantId = Guid.NewGuid();
        using var scope = host.Factory.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<TenantContext>().SetTenant(tenantId);
        var handler = ActivatorUtilities.CreateInstance<CreateUserCommandHandler>(scope.ServiceProvider);
        var email = SupplierBindingTestHost.NewEmail();

        var result = await handler.Handle(
            new CreateUserCommand(email, null, "Past", "Validator", AccountKind: "Supplier", CallerCanManageAccountKind: true),
            CancellationToken.None);

        Assert.Equal(201, result.StatusCode);
        var stored = await host.Users.Find(u => u.TenantId == tenantId && u.Email == email).SingleAsync();
        Assert.Equal(AccountKind.Unknown, stored.AccountKind);
        Assert.False(stored.IsSupplierAccount);
    }

    [Fact]
    public async Task The_two_keys_are_in_the_seeded_catalog_as_ordinary_tenant_keys()
    {
        var catalog = DataSeeder.BuildCanonicalPermissions();
        foreach (var key in new[] { SupplierBindingTestHost.Manage, SupplierBindingTestHost.Read })
        {
            var seeded = Assert.Single(catalog, permission => permission.Key == key);
            Assert.Equal("access-governance", seeded.Module);
            Assert.Equal(PermissionScope.Tenant, seeded.Scope);
            Assert.DoesNotContain(key, ExplicitGrantOnlyPermissions.Keys);

            // And the host's start-up seed really wrote them.
            Assert.Equal(1, await host.Database.GetCollection<Permission>("permissions").CountDocumentsAsync(p => p.Key == key));
        }
    }
}
