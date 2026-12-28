using System.Net;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Application.Common;
using Microsoft.Extensions.DependencyInjection;

namespace Diten.AuthService.Application.Tests.SessionRevocation;

/// <summary>
/// MOD-0360-FU02 AC-33 — a refresh key ended for one of the ten non-theft reasons, presented again: 401
/// <c>AUTH_SESSION_ENDED</c> and no other session is touched (RevokeAllByUserAsync is not called). A switched-off, switched
/// back on and signed-in-again user keeps the new session when the old key is presented. A <c>rotated</c> key presented again
/// still ends every session (theft). The same answer when the refresh arrives with no tenant resolved.
/// </summary>
[Collection(SessionRevocationCollection.Name)]
public sealed class NonTheftReasonsRefreshTests
{
    private readonly SessionRevocationTestHost _host;

    public NonTheftReasonsRefreshTests(SessionRevocationTestHost host)
    {
        _host = host;
        _host.Calm();
    }

    private async Task EndKeyAsync(SessionRevocationTestHost.Account account, string raw, string reason)
    {
        using var scope = _host.Factory.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<TenantContext>().SetTenant(account.TenantId);
        Assert.True(await scope.ServiceProvider.GetRequiredService<IRefreshTokenRepository>().RevokeIfLiveAsync(raw, reason, CancellationToken.None));
    }

    [Theory]
    [InlineData("deactivated")]
    [InlineData("deleted")]
    [InlineData("password-reset")]
    [InlineData("admin-reset")]
    [InlineData("role-revoked")]
    [InlineData("permission-revoked")]
    [InlineData("user-revoked")]
    [InlineData("user-revoked-all")]
    [InlineData("admin-revoked")]
    [InlineData("logout")]
    public async Task A_key_ended_for_the_reason_is_refused_with_session_ended_and_the_other_session_lives(string reason)
    {
        var account = await _host.SeedAsync(Guid.NewGuid());
        var ended = await _host.AddRefreshKeyAsync(account);
        var other = await _host.AddRefreshKeyAsync(account);
        await EndKeyAsync(account, ended, reason);

        var answer = await _host.RefreshAsync(account, ended);

        Assert.Equal(401, answer.StatusCode);
        Assert.Equal(AuthRefusalCodes.SessionEnded, SessionRevocationTestHost.ErrorCode(answer));
        Assert.Null((await _host.KeyAsync(other, account.TenantId))!.RevokedAt);
    }

    [Fact]
    public async Task A_switched_off_then_on_user_keeps_the_new_session_when_the_old_key_is_presented()
    {
        var tenant = Guid.NewGuid();
        var account = await _host.SeedAsync(tenant);
        var old = await _host.AddRefreshKeyAsync(account);
        using var admin = await _host.AdminClientAsync(tenant, SessionRevocationTestHost.AllAdmin);
        using (var off = await admin.PostAsync($"api/users/{account.Id}/disable", null)) Assert.Equal(HttpStatusCode.NoContent, off.StatusCode);
        using (var on = await admin.PostAsync($"api/users/{account.Id}/enable", null)) Assert.Equal(HttpStatusCode.NoContent, on.StatusCode);
        _host.Clock.Advance(TimeSpan.FromSeconds(6));
        var signedIn = await _host.LoginAsync(account);
        Assert.True(signedIn.IsSuccessful, string.Join(";", signedIn.Errors ?? []));

        var answer = await _host.RefreshAsync(account, old);

        Assert.Equal(401, answer.StatusCode);
        Assert.Equal(AuthRefusalCodes.SessionEnded, SessionRevocationTestHost.ErrorCode(answer));
        Assert.Null((await _host.KeyAsync(signedIn.Data!.RefreshToken!, tenant))!.RevokedAt);
    }

    [Fact]
    public async Task A_rotated_key_presented_again_still_ends_every_session()
    {
        var account = await _host.SeedAsync(Guid.NewGuid());
        var first = await _host.AddRefreshKeyAsync(account);
        var rotated = await _host.RefreshAsync(account, first);
        Assert.True(rotated.IsSuccessful, string.Join(";", rotated.Errors ?? []));

        var answer = await _host.RefreshAsync(account, first);

        Assert.Equal(401, answer.StatusCode);
        Assert.NotEqual(AuthRefusalCodes.SessionEnded, SessionRevocationTestHost.ErrorCode(answer));
        Assert.Equal(0, await _host.LiveKeysAsync(account.Id, account.TenantId));
    }

    [Fact]
    public async Task With_no_tenant_resolved_a_reason_ended_key_is_refused_with_session_ended_not_an_error()
    {
        var account = await _host.SeedAsync(Guid.NewGuid());
        var ended = await _host.AddRefreshKeyAsync(account);
        var other = await _host.AddRefreshKeyAsync(account);
        await EndKeyAsync(account, ended, "deactivated");

        var answer = await _host.RefreshAsync(account, ended, tenantResolved: false);

        Assert.Equal(401, answer.StatusCode);
        Assert.Equal(AuthRefusalCodes.SessionEnded, SessionRevocationTestHost.ErrorCode(answer));
        Assert.Null((await _host.KeyAsync(other, account.TenantId))!.RevokedAt);
    }
}
