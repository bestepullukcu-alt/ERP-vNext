using System.Net;
using System.Net.Http.Json;
using Diten.AuthService.Domain.Entities;
using Diten.AuthService.Domain.Enums;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Diten.AuthService.Application.Tests.SupplierBindings;

/// <summary>
/// MOD-0360-FU01 AC-26 (D2) — a supplier account never holds a tenant role: <c>POST api/users/{id}/roles</c> answers
/// 422 <c>SUPPLIER_ACCOUNT_ROLE_FORBIDDEN</c>, no <c>userRoles</c> row is written and the tenant's role-assignment
/// version does not move. A tenant account of the same tenant is still assigned as before. Over HTTP, through the real
/// AssignRole handler.
/// Sabotage: remove the supplier-account refusal from AssignRoleCommandHandler → the 422 case goes red (204, a row).
/// </summary>
[Collection(SupplierBindingCollection.Name)]
[Trait("Category", "Mongo")]
public sealed class AssignRoleRefusesSupplierAccountTests(SupplierBindingTestHost host)
{
    [Fact]
    public async Task Assigning_a_role_to_a_supplier_account_is_422_and_writes_nothing()
    {
        var tenantId = Guid.NewGuid();
        var (_, token) = await host.ActorAsync(tenantId, "auth.users.assign-role");
        var supplier = await host.SeedAccountAsync(tenantId, SupplierBindingTestHost.NewEmail(), AccountKind.Supplier);
        var roleId = await NewRoleAsync(tenantId);
        var versionBefore = await VersionAsync(tenantId);
        using var client = host.Client(token, tenantId);

        var response = await client.PostAsJsonAsync($"api/users/{supplier.Id}/roles", new { roleId });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("SUPPLIER_ACCOUNT_ROLE_FORBIDDEN", SupplierBindingTestHost.ErrorCode(await SupplierBindingTestHost.JsonAsync(response)));
        Assert.Equal(0, await UserRoles.CountDocumentsAsync(x => x.TenantId == tenantId && x.UserId == supplier.Id));
        Assert.Equal(versionBefore, await VersionAsync(tenantId));
    }

    [Theory]
    [InlineData(AccountKind.Unknown)]
    [InlineData(AccountKind.Human)]
    public async Task A_tenant_account_is_still_assigned_as_before(AccountKind kind)
    {
        var tenantId = Guid.NewGuid();
        var (_, token) = await host.ActorAsync(tenantId, "auth.users.assign-role");
        var tenantUser = await host.SeedAccountAsync(tenantId, SupplierBindingTestHost.NewEmail(), kind);
        var roleId = await NewRoleAsync(tenantId);
        using var client = host.Client(token, tenantId);

        var response = await client.PostAsJsonAsync($"api/users/{tenantUser.Id}/roles", new { roleId });

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(1, await UserRoles.CountDocumentsAsync(x => x.TenantId == tenantId && x.UserId == tenantUser.Id && x.RoleId == roleId));
    }

    [Fact]
    public async Task The_account_a_binding_opens_is_one_no_role_can_be_assigned_to()
    {
        var tenantId = Guid.NewGuid();
        var (_, token) = await host.ActorAsync(tenantId, SupplierBindingTestHost.Manage, "auth.users.assign-role");
        var (code, _) = host.EligibleSupplier();
        var roleId = await NewRoleAsync(tenantId);
        using var client = host.Client(token, tenantId);
        var accountId = (await host.CreateBindingAsync(client, SupplierBindingTestHost.NewEmail(), Guid.NewGuid(), code)).GetProperty("binding").GetProperty("userId").GetGuid();

        var response = await client.PostAsJsonAsync($"api/users/{accountId}/roles", new { roleId });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(0, await UserRoles.CountDocumentsAsync(x => x.TenantId == tenantId && x.UserId == accountId));
    }

    private IMongoCollection<UserRole> UserRoles => host.Database.GetCollection<UserRole>("userRoles");

    private async Task<Guid> NewRoleAsync(Guid tenantId)
    {
        var role = new Role("portal-" + Guid.NewGuid().ToString("N")[..6], "Portal role", "AC-26 fixture", tenantId);
        await host.Database.GetCollection<Role>("roles").InsertOneAsync(role);
        return role.Id;
    }

    private async Task<long> VersionAsync(Guid tenantId)
    {
        var row = await host.Database.GetCollection<BsonDocument>("auth_role_assignment_versions")
            .Find(new BsonDocument("_id", new BsonBinaryData(tenantId, GuidRepresentation.Standard))).FirstOrDefaultAsync();
        return row is null ? 0 : row["Version"].ToInt64();
    }
}
