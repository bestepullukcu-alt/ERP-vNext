using Diten.AuthService.Application.Features.Auth.Commands;
using MongoDB.Driver;

namespace Diten.AuthService.Application.Tests.SessionRevocation;

/// <summary>
/// MOD-0360-FU02 DL-1 — the refresh handler's "Request tenant mismatch" branch. The handler sets the tenant context to the
/// key's own tenant ONLY when no tenant is resolved (AC-33 / AC-43); a request resolved to ANOTHER tenant must still be
/// refused before anything is written. Production pieces: the host's scoped <c>TenantContext</c> (resolved to the other
/// tenant), the production <c>RefreshTokenRepository</c> on the owned Mongo, the production handler through MediatR.
/// </summary>
[Collection(SessionRevocationCollection.Name)]
public sealed class RefreshRequestTenantMismatchTests
{
    private readonly SessionRevocationTestHost _host;

    public RefreshRequestTenantMismatchTests(SessionRevocationTestHost host)
    {
        _host = host;
        _host.Calm();
    }

    [Fact]
    public async Task A_refresh_resolved_to_another_tenant_is_401_and_the_key_row_is_untouched()
    {
        var tenant = Guid.NewGuid();
        var account = await _host.SeedAsync(tenant);
        var raw = await _host.AddRefreshKeyAsync(account);
        var command = new RefreshTokenCommand(await _host.AccessTokenOfAsync(account), raw, "127.0.0.1", "dl1");

        var answer = await _host.SendAsync(Guid.NewGuid(), command);

        Assert.Equal(401, answer.StatusCode);
        Assert.Null(answer.Data?.AccessToken);
        // no new key row, anywhere (neither in the key's tenant nor in the tenant the request was resolved to)
        Assert.Equal(1, await _host.RefreshRows.CountDocumentsAsync(r => r.UserId == account.Id));
        // the old row is as it was: live, no reason written
        var key = await _host.KeyAsync(raw, tenant);
        Assert.NotNull(key);
        Assert.Null(key!.RevokedAt);
        Assert.Null(key.RevokedReason);
        Assert.Null(key.ReplacedByTokenHash);
        Assert.Equal(1, await _host.LiveKeysAsync(account.Id, tenant));
    }
}
