using System.Net;

namespace Diten.AuthService.Application.Tests.SessionRevocation;

/// <summary>
/// MOD-0360-FU02 AC-9 — a switched-off or deleted user's refresh gets 401 and no new access token. F-4 (r6): in the "key
/// revocation failed" vector (the account is off, its key still live — the one case where the active check of the refresh
/// handler is the only guard, pack §13) the observable of that check is checked too: NO new refresh-key row is written.
/// </summary>
[Collection(SessionRevocationCollection.Name)]
public sealed class RefreshRefusedAfterDeactivationTests
{
    private readonly SessionRevocationTestHost _host;

    public RefreshRefusedAfterDeactivationTests(SessionRevocationTestHost host)
    {
        _host = host;
        _host.Calm();
    }

    [Theory]
    [InlineData(Door.List)]
    [InlineData(Door.Form)]
    [InlineData(Door.Delete)]
    public async Task A_closed_users_refresh_gets_401_and_no_token(Door door)
    {
        var tenant = Guid.NewGuid();
        var target = await _host.SeedAsync(tenant);
        var raw = await _host.AddRefreshKeyAsync(target);
        using var admin = await _host.AdminClientAsync(tenant, SessionRevocationTestHost.AllAdmin);
        using (var closed = await Doors.CloseAsync(admin, target.Id, door))
        {
            Assert.Equal(Doors.Success(door), closed.StatusCode);
        }

        var answer = await _host.RefreshAsync(target, raw);

        Assert.Equal(401, answer.StatusCode);
        Assert.Null(answer.Data?.AccessToken);
        Assert.Equal(1, await _host.KeyRowsAsync(target.Id, tenant));
    }

    [Fact]
    public async Task When_the_key_revocation_failed_the_switched_off_users_refresh_gets_401_and_writes_no_new_key_row()
    {
        var tenant = Guid.NewGuid();
        var target = await _host.SeedAsync(tenant);
        var raw = await _host.AddRefreshKeyAsync(target);
        using var admin = await _host.AdminClientAsync(tenant, SessionRevocationTestHost.AllAdmin);
        _host.Faults.Fail("IRefreshTokenRepository.RevokeLiveSessionsAsync", tenant);
        using (var closed = await Doors.CloseAsync(admin, target.Id, Door.List))
        {
            Assert.Equal(HttpStatusCode.ServiceUnavailable, closed.StatusCode);
        }

        _host.Faults.Clear();
        Assert.False((await _host.UserAsync(target.Id))!.IsActive);
        Assert.Equal(1, await _host.LiveKeysAsync(target.Id, tenant)); // the fault vector: account off, key live

        var answer = await _host.RefreshAsync(target, raw);

        Assert.Equal(401, answer.StatusCode);
        Assert.Null(answer.Data?.AccessToken);
        Assert.Equal(1, await _host.KeyRowsAsync(target.Id, tenant)); // F-4: no new refresh-key row
    }
}
