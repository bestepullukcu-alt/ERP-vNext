using System.Net;
using Diten.AuthService.Application.Common;
using Diten.AuthService.Application.Features.SessionRevocation;
using Xunit.Abstractions;

namespace Diten.AuthService.Application.Tests.SessionRevocation;

/// <summary>
/// MOD-0360-FU02 AC-13 (with r6 F-1 and F-2) — RevokeRole (the target), RevokePermission (every visible holder of the role,
/// never a platform account) and AdminResetPassword write user-level records (<c>role-revoked</c> / <c>permission-revoked</c>
/// / <c>admin-reset</c>) and end the live keys with that reason; ResendUserInvitation writes none. The attempt row and the
/// opening records come before the business write: either unwritable → 503 and the assignment, the grant and the password are
/// as they were. A step after the business write failing: the permission revoke's retry answers 204 (F-1, early return) and
/// the holders' earlier access tokens stay refused by the opening records. A key from before the revoke, presented again,
/// gets 401 and does not end the user's other session; 6 s later a new sign-in carries the narrowed permissions.
/// </summary>
[Collection(SessionRevocationCollection.Name)]
public sealed class RoleAndPermissionRevokeTests
{
    private readonly SessionRevocationTestHost _host;
    private readonly ITestOutputHelper _output;

    public RoleAndPermissionRevokeTests(SessionRevocationTestHost host, ITestOutputHelper output)
    {
        _host = host;
        _output = output;
        _host.Calm();
    }

    private sealed record World(Guid Tenant, Guid RoleId, Guid PermissionId, string PermissionKey, SessionRevocationTestHost.Account[] Holders,
        SessionRevocationTestHost.Account Platform, Dictionary<Guid, string> Keys, HttpClient Admin);

    /// <summary>A role with one manual grant, held by three tenant users and one platform account, each with a live key.</summary>
    private async Task<World> WorldAsync()
    {
        var tenant = Guid.NewGuid();
        var roleId = await _host.RoleIdAsync(tenant, "dl1-role-" + Guid.NewGuid().ToString("N")[..6]);
        var permissionId = await _host.GrantAsync(roleId, tenant);
        var keys = new Dictionary<Guid, string>();
        var holders = new List<SessionRevocationTestHost.Account>();
        for (var i = 0; i < 3; i++)
        {
            var holder = await _host.SeedAsync(tenant);
            await _host.AssignRoleAsync(holder.Id, roleId, tenant);
            keys[holder.Id] = await _host.AddRefreshKeyAsync(holder);
            holders.Add(holder);
        }

        var platform = await _host.SeedAsync(tenant, platform: true);
        await _host.AssignRoleAsync(platform.Id, roleId, tenant);
        keys[platform.Id] = await _host.AddRefreshKeyAsync(platform);
        return new World(tenant, roleId, permissionId, await _host.PermissionKeyAsync(permissionId), holders.ToArray(), platform, keys,
            await _host.AdminClientAsync(tenant, SessionRevocationTestHost.AllAdmin));
    }

    private static Task<HttpResponseMessage> RevokePermissionAsync(World world) =>
        world.Admin.DeleteAsync($"api/roles/{world.RoleId}/permissions/{world.PermissionId}");

    [Fact]
    public async Task Role_revoke_records_role_revoked_ends_the_keys_and_the_old_key_does_not_end_the_new_session()
    {
        var world = await WorldAsync();
        var target = world.Holders[0];

        using (var revoked = await world.Admin.DeleteAsync($"api/users/{target.Id}/roles/{world.RoleId}"))
        {
            Assert.Equal(HttpStatusCode.NoContent, revoked.StatusCode);
        }

        Assert.Equal(["role-revoked", "role-revoked"], (await _host.RecordsAsync(target.Id, world.Tenant)).Select(r => r.Reason).ToArray());
        Assert.Equal("role-revoked", (await _host.KeyAsync(world.Keys[target.Id], world.Tenant))!.RevokedReason);
        Assert.Null((await _host.KeyAsync(world.Keys[world.Holders[1].Id], world.Tenant))!.RevokedAt);

        _host.Clock.Advance(TimeSpan.FromSeconds(6));
        var again = await _host.LoginAsync(target);
        Assert.True(again.IsSuccessful, string.Join(";", again.Errors ?? []));
        var stale = await _host.RefreshAsync(target, world.Keys[target.Id]);

        Assert.Equal(401, stale.StatusCode);
        Assert.Equal(AuthRefusalCodes.SessionEnded, SessionRevocationTestHost.ErrorCode(stale));
        Assert.Null((await _host.KeyAsync(again.Data!.RefreshToken!, world.Tenant))!.RevokedAt);
    }

    [Fact]
    public async Task Permission_revoke_records_every_visible_holder_ends_their_keys_and_spares_the_platform_account()
    {
        var world = await WorldAsync();
        var before = await _host.LoginAsync(world.Holders[0]);
        Assert.Contains(SessionRevocationTestHost.Jwt(before.Data!.AccessToken!).Claims, c => c.Type == "permission" && c.Value == world.PermissionKey);
        var beforeIat = long.Parse(SessionRevocationTestHost.Jwt(before.Data.AccessToken!).Claims.Single(c => c.Type == "iat").Value);

        using (var revoked = await RevokePermissionAsync(world))
        {
            Assert.Equal(HttpStatusCode.NoContent, revoked.StatusCode);
        }

        Assert.False(await _host.RoleHasPermissionAsync(world.RoleId, world.PermissionId, world.Tenant));
        foreach (var holder in world.Holders)
        {
            var records = await _host.RecordsAsync(holder.Id, world.Tenant);
            Assert.Equal(["permission-revoked", "permission-revoked"], records.Select(r => r.Reason).ToArray());
            Assert.Equal("permission-revoked", (await _host.KeyAsync(world.Keys[holder.Id], world.Tenant))!.RevokedReason);
        }

        // the access token from before the revoke is refused by the records (the Gateway's rule: iat < ceil(NotBeforeUtc))
        var opening = (await _host.RecordsAsync(world.Holders[0].Id, world.Tenant))[0];
        Assert.True(beforeIat < Math.Ceiling(new DateTimeOffset(opening.NotBeforeUtc, TimeSpan.Zero).ToUnixTimeMilliseconds() / 1000d));

        Assert.Empty(await _host.RecordsAsync(world.Platform.Id, world.Tenant));
        Assert.Null((await _host.KeyAsync(world.Keys[world.Platform.Id], world.Tenant))!.RevokedAt);

        _host.Clock.Advance(TimeSpan.FromSeconds(6));
        var after = await _host.LoginAsync(world.Holders[0]);
        Assert.True(after.IsSuccessful, string.Join(";", after.Errors ?? []));
        Assert.DoesNotContain(SessionRevocationTestHost.Jwt(after.Data!.AccessToken!).Claims, c => c.Type == "permission" && c.Value == world.PermissionKey);
    }

    [Fact]
    public async Task F2_a_holder_who_gets_the_role_between_the_first_read_and_the_delete_has_its_keys_ended_too()
    {
        var world = await WorldAsync();
        SessionRevocationTestHost.Account? late = null;
        string? lateKey = null;
        _host.Probe.Arm(SessionRevocationProbePoint.PermissionRevokeBeforeDelete, world.RoleId, async () =>
        {
            late = await _host.SeedAsync(world.Tenant);
            await _host.AssignRoleAsync(late.Id, world.RoleId, world.Tenant);
            lateKey = await _host.AddRefreshKeyAsync(late);
        }, block: false);

        using (var revoked = await RevokePermissionAsync(world))
        {
            Assert.Equal(HttpStatusCode.NoContent, revoked.StatusCode);
        }

        Assert.NotNull(late);
        Assert.Contains("permission-revoked", (await _host.RecordsAsync(late!.Id, world.Tenant)).Select(r => r.Reason));
        Assert.Equal("permission-revoked", (await _host.KeyAsync(lateKey!, world.Tenant))!.RevokedReason);
    }

    public enum Command
    {
        RevokeRole,
        RevokePermission,
        AdminReset
    }

    private async Task<HttpResponseMessage> RunAsync(World world, Command command) => command switch
    {
        Command.RevokeRole => await world.Admin.DeleteAsync($"api/users/{world.Holders[0].Id}/roles/{world.RoleId}"),
        Command.RevokePermission => await RevokePermissionAsync(world),
        _ => await world.Admin.PostAsync($"api/users/{world.Holders[0].Id}/reset-password", null)
    };

    private async Task AssertNothingChangedAsync(World world, Command command, string passwordHashBefore)
    {
        Assert.Contains(world.RoleId, await RoleIdsOfAsync(world.Holders[0], world));
        Assert.True(await _host.RoleHasPermissionAsync(world.RoleId, world.PermissionId, world.Tenant));
        var user = (await _host.UserAsync(world.Holders[0].Id))!;
        Assert.Equal(passwordHashBefore, user.PasswordHash);
        Assert.False(user.MustChangePassword);
        foreach (var holder in world.Holders)
        {
            Assert.Empty(await _host.RecordsAsync(holder.Id, world.Tenant));
            Assert.Null((await _host.KeyAsync(world.Keys[holder.Id], world.Tenant))!.RevokedAt);
        }
    }

    private async Task<Guid[]> RoleIdsOfAsync(SessionRevocationTestHost.Account account, World world)
    {
        var names = await _host.RolesOfAsync(account.Id, world.Tenant);
        var ids = new List<Guid>();
        foreach (var name in names) ids.Add(await _host.RoleIdAsync(world.Tenant, name));
        return ids.ToArray();
    }

    [Theory]
    [InlineData(Command.RevokeRole)]
    [InlineData(Command.RevokePermission)]
    [InlineData(Command.AdminReset)]
    public async Task An_unwritable_opening_record_answers_503_and_the_assignment_the_grant_and_the_password_stay(Command command)
    {
        var world = await WorldAsync();
        var hash = (await _host.UserAsync(world.Holders[0].Id))!.PasswordHash;
        _host.Faults.Fail("ITokenRevocationRepository.CreateAsync", world.Tenant);

        using var response = await RunAsync(world, command);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        _host.Faults.Clear();
        await AssertNothingChangedAsync(world, command, hash);
    }

    [Theory]
    [InlineData(Command.RevokeRole)]
    [InlineData(Command.RevokePermission)]
    [InlineData(Command.AdminReset)]
    public async Task An_unwritable_attempt_row_answers_503_and_nothing_changes(Command command)
    {
        var world = await WorldAsync();
        var hash = (await _host.UserAsync(world.Holders[0].Id))!.PasswordHash;
        _host.Faults.Fail("ISessionAccessAuditWriter.WriteAttemptOnceAsync", world.Tenant);

        using var response = await RunAsync(world, command);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        _host.Faults.Clear();
        await AssertNothingChangedAsync(world, command, hash);
        Assert.Empty(await _host.TrailAsync(world.Tenant));
    }

    [Fact]
    public async Task Admin_reset_records_admin_reset_and_ends_the_keys_and_resending_an_invitation_records_nothing()
    {
        var world = await WorldAsync();
        var invited = await _host.SeedAsync(world.Tenant, invited: true);
        var invitedKey = await _host.AddRefreshKeyAsync(invited);

        using (var reset = await RunAsync(world, Command.AdminReset))
        {
            Assert.Equal(HttpStatusCode.OK, reset.StatusCode);
        }

        using (var resent = await world.Admin.PostAsync($"api/users/resend-invite/{invited.Id}", null))
        {
            Assert.Equal(HttpStatusCode.OK, resent.StatusCode);
        }

        var target = world.Holders[0];
        Assert.Equal(["admin-reset", "admin-reset"], (await _host.RecordsAsync(target.Id, world.Tenant)).Select(r => r.Reason).ToArray());
        Assert.Equal("admin-reset", (await _host.KeyAsync(world.Keys[target.Id], world.Tenant))!.RevokedReason);
        Assert.Empty(await _host.RecordsAsync(invited.Id, world.Tenant));
        Assert.True(_host.Emails.Sent(invited.Email));
        Assert.NotNull(invitedKey);
    }

    /// <summary>
    /// F-1 (r6 residue, measured): the closing record of the permission revoke fails after the grant is deleted → 503. The retry
    /// falls on the early 204 (the grant is gone; pack §13 keeps it): no closing record is written by it, so each holder keeps
    /// only its opening record — which still refuses the holders' earlier access tokens.
    /// </summary>
    [Fact]
    public async Task F1_after_a_failed_closing_record_the_permission_revoke_retry_answers_204_and_writes_no_closing_record()
    {
        var world = await WorldAsync();
        var before = await _host.LoginAsync(world.Holders[0]);
        var beforeIat = long.Parse(SessionRevocationTestHost.Jwt(before.Data!.AccessToken!).Claims.Single(c => c.Type == "iat").Value);
        _host.Faults.Fail("ITokenRevocationRepository.CreateAsync", world.Tenant, afterCalls: world.Holders.Length); // the openings pass

        using (var failed = await RevokePermissionAsync(world))
        {
            Assert.Equal(HttpStatusCode.ServiceUnavailable, failed.StatusCode);
        }

        _host.Faults.Clear();
        using (var retry = await RevokePermissionAsync(world))
        {
            Assert.Equal(HttpStatusCode.NoContent, retry.StatusCode);
        }

        foreach (var holder in world.Holders)
        {
            var records = await _host.RecordsAsync(holder.Id, world.Tenant);
            _output.WriteLine($"F-1 holder records after retry: {records.Count} ({string.Join(",", records.Select(r => r.Reason))})");
            Assert.Equal(["permission-revoked"], records.Select(r => r.Reason).ToArray());
        }

        var opening = (await _host.RecordsAsync(world.Holders[0].Id, world.Tenant))[0];
        Assert.True(beforeIat < Math.Ceiling(new DateTimeOffset(opening.NotBeforeUtc, TimeSpan.Zero).ToUnixTimeMilliseconds() / 1000d));
    }

    /// <summary>
    /// F-1 (r6, measured): the role revoke has no early return. After a failed closing record (503; the assignment is gone),
    /// the retry runs the whole flow again for the target: attempt row, opening record, the (already absent) assignment,
    /// keys, closing record, second scan, outcome — 204 and a closing record now exists.
    /// </summary>
    [Fact]
    public async Task F1_after_a_failed_closing_record_the_role_revoke_retry_runs_the_flow_again()
    {
        var world = await WorldAsync();
        var target = world.Holders[0];
        _host.Faults.Fail("ITokenRevocationRepository.CreateAsync", world.Tenant, afterCalls: 1); // the opening passes

        using (var failed = await world.Admin.DeleteAsync($"api/users/{target.Id}/roles/{world.RoleId}"))
        {
            Assert.Equal(HttpStatusCode.ServiceUnavailable, failed.StatusCode);
        }

        _host.Faults.Clear();
        using var retry = await world.Admin.DeleteAsync($"api/users/{target.Id}/roles/{world.RoleId}");

        var records = await _host.RecordsAsync(target.Id, world.Tenant);
        var trail = await _host.TrailAsync(world.Tenant);
        _output.WriteLine($"F-1 role retry: {(int)retry.StatusCode}; records {records.Count}; trail rows {trail.Count}");
        Assert.Equal(HttpStatusCode.NoContent, retry.StatusCode);
        Assert.Equal(3, records.Count); // the failed run's opening + the retry's opening and closing
        Assert.DoesNotContain(world.RoleId, await RoleIdsOfAsync(target, world));
    }
}
