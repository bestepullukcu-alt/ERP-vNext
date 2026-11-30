using System.Net;
using System.Text.Json;
using Diten.AuthService.Domain.Entities;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Diten.AuthService.Application.Tests.Users;

/// <summary>
/// WP-0018-FIX-01 (F-2, AC-3) — the tenant administrator's invitation door does not say "processed" when the store refused
/// the Admin role. Measured on dev: a unique index the code does not define, (PrincipalType, PrincipalId, RoleId, TenantId),
/// lets only ONE row without those fields per (tenant, role); the second administrator's grant died with a duplicate key,
/// the repository took it for "already granted" and the door answered 200 — the account existed, with no role.
/// <para>The same index is built here, PARTIAL on this test's own tenant (no other test of the class can meet it), and
/// dropped afterwards. The door answers 409 <c>ROLE_GRANT_FAILED</c>; on the new-account path the account is not written
/// (it is written last — BL-454 stage D FIX2 (1)).</para>
/// </summary>
public sealed partial class AdminResetInvalidatesEndpointTests
{
    private const string ForeignUserRoleIndexName = "PrincipalType_1_PrincipalId_1_RoleId_1_TenantId_1";

    [Fact]
    public async Task A_new_administrator_whose_Admin_role_the_store_refuses_gets_409_ROLE_GRANT_FAILED_and_no_account()
    {
        var tenantId = Guid.NewGuid();
        var firstEmail = $"first.{Guid.NewGuid():N}@invite.test";
        var secondEmail = $"second.{Guid.NewGuid():N}@invite.test";
        Assert.Equal(HttpStatusCode.OK, (await OperatorInviteAsync(tenantId, firstEmail)).StatusCode);
        var first = await TenantUserByEmailAsync(firstEmail, tenantId);
        Assert.NotEmpty(await RolesOfAsync(first.Id));
        await CreateForeignUserRoleIndexAsync(tenantId);
        try
        {
            var refused = await OperatorInviteAsync(tenantId, secondEmail);

            Assert.Equal(HttpStatusCode.Conflict, refused.StatusCode);
            using var answer = JsonDocument.Parse(await refused.Content.ReadAsStringAsync());
            Assert.Equal("ROLE_GRANT_FAILED", answer.RootElement.GetProperty("code").GetString());
            Assert.Null(await _host.Database.GetCollection<User>("users").Find(u => u.Email == secondEmail).FirstOrDefaultAsync());
            Assert.DoesNotContain(secondEmail, await refused.Content.ReadAsStringAsync(), StringComparison.OrdinalIgnoreCase);
        }
        finally
        {
            await DropForeignUserRoleIndexAsync();
        }
    }

    [Fact]
    public async Task An_existing_account_whose_Admin_role_the_store_refuses_gets_409_ROLE_GRANT_FAILED_and_no_role()
    {
        var tenantId = Guid.NewGuid();
        Assert.Equal(HttpStatusCode.OK, (await OperatorInviteAsync(tenantId, $"first.{Guid.NewGuid():N}@invite.test")).StatusCode);
        var existing = await SeedTenantUserAsync(tenantId);
        await CreateForeignUserRoleIndexAsync(tenantId);
        try
        {
            var refused = await OperatorInviteAsync(tenantId, existing.Email);

            Assert.Equal(HttpStatusCode.Conflict, refused.StatusCode);
            using var answer = JsonDocument.Parse(await refused.Content.ReadAsStringAsync());
            Assert.Equal("ROLE_GRANT_FAILED", answer.RootElement.GetProperty("code").GetString());
            Assert.Empty(await RolesOfAsync(existing.Id));
        }
        finally
        {
            await DropForeignUserRoleIndexAsync();
        }
    }

    /// <summary>The dev shape: unique, keys (PrincipalType, PrincipalId, RoleId, TenantId); here partial on one tenant.</summary>
    private async Task CreateForeignUserRoleIndexAsync(Guid tenantId) =>
        await _host.Database.GetCollection<BsonDocument>("userRoles").Indexes.CreateOneAsync(new CreateIndexModel<BsonDocument>(
            new BsonDocument { ["PrincipalType"] = 1, ["PrincipalId"] = 1, ["RoleId"] = 1, ["TenantId"] = 1 },
            new CreateIndexOptions<BsonDocument>
            {
                Unique = true,
                Name = ForeignUserRoleIndexName,
                PartialFilterExpression = new BsonDocument("TenantId", new BsonBinaryData(tenantId, GuidRepresentation.Standard))
            }));

    private async Task DropForeignUserRoleIndexAsync() =>
        await _host.Database.GetCollection<BsonDocument>("userRoles").Indexes.DropOneAsync(ForeignUserRoleIndexName);
}
