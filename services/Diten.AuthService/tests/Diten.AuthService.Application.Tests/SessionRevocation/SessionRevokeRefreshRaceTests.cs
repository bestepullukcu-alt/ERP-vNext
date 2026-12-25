using Diten.AuthService.Application.Common;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Application.Features.SessionRevocation;
using MongoDB.Driver;
using Microsoft.Extensions.DependencyInjection;

namespace Diten.AuthService.Application.Tests.SessionRevocation;

/// <summary>
/// MOD-0360-FU02 AC-43 — a SESSION-level record and that session's key revocation placed by the test hook between the refresh's
/// <c>TryRotateAsync</c> and its <c>CreateAsync</c> (DL-1 writes no session-level record itself: the hook writes it through
/// <see cref="ITokenRevocationRepository"/> and ends the key with <c>RevokeIfLiveAsync</c>, which is a no-op here — the presented
/// key is already rotated and the new one not yet written; the case measures the guard's session-level record check). The new
/// key is ended by the end of the call; the refresh gets 401; the rotated key carries the record's reason (not <c>rotated</c>),
/// so presenting it again is 401 and does not end the user's other session; the user's other session refreshes as before.
/// Also with no tenant resolved (the refresh door's own case): 401 <c>AUTH_SESSION_ENDED</c>, not 500.
/// </summary>
[Collection(SessionRevocationCollection.Name)]
public sealed class SessionRevokeRefreshRaceTests
{
    private readonly SessionRevocationTestHost _host;

    public SessionRevokeRefreshRaceTests(SessionRevocationTestHost host)
    {
        _host = host;
        _host.Calm();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task A_session_record_between_rotation_and_create_ends_the_new_key_and_spares_the_other_session(bool tenantResolved)
    {
        var tenant = Guid.NewGuid();
        var account = await _host.SeedAsync(tenant);
        var session = Guid.NewGuid();
        var raw = await _host.AddRefreshKeyAsync(account, session);
        var other = await _host.AddRefreshKeyAsync(account);
        _host.Probe.Arm(SessionRevocationProbePoint.IssuerAfterRotation, account.Id, async () =>
        {
            await _host.RecordAsync(account, "user-revoked", session);
            using var scope = _host.Factory.Services.CreateScope();
            scope.ServiceProvider.GetRequiredService<TenantContext>().SetTenant(tenant);
            await scope.ServiceProvider.GetRequiredService<IRefreshTokenRepository>().RevokeIfLiveAsync(raw, "user-revoked", CancellationToken.None);
        }, block: false);

        var answer = await _host.RefreshAsync(account, raw, tenantResolved);

        Assert.Equal(401, answer.StatusCode);
        Assert.Equal(AuthRefusalCodes.SessionEnded, SessionRevocationTestHost.ErrorCode(answer));
        var rows = _host.RefreshRows.Find(r => r.UserId == account.Id && r.SessionId == session).ToList();
        Assert.Equal(2, rows.Count); // the rotated key and the one the refresh wrote
        Assert.All(rows, r => Assert.NotNull(r.RevokedAt));
        Assert.All(rows, r => Assert.Equal("user-revoked", r.RevokedReason));
        Assert.Null((await _host.KeyAsync(other, tenant))!.RevokedAt);

        var again = await _host.RefreshAsync(account, raw, tenantResolved);

        Assert.Equal(401, again.StatusCode);
        Assert.Equal(AuthRefusalCodes.SessionEnded, SessionRevocationTestHost.ErrorCode(again));
        Assert.Null((await _host.KeyAsync(other, tenant))!.RevokedAt);

        var otherSession = await _host.RefreshAsync(account, other, tenantResolved);
        Assert.True(otherSession.IsSuccessful, string.Join(";", otherSession.Errors ?? []));
    }
}
