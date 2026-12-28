using System.Net;
using Diten.AuthService.Application.Common;
using Diten.AuthService.Application.DTOs;
using Diten.AuthService.Application.Features.SessionRevocation;
using Microsoft.Extensions.DependencyInjection;

namespace Diten.AuthService.Application.Tests.SessionRevocation;

/// <summary>
/// MOD-0360-FU02 AC-34 — the race of a revocation with a token issuer, held at the test hooks with the shiftable clock:
/// (1) the issuer read the account before the opening record; the closing flow waits after its opening record until the call
///     ends; the guard runs after the opening record → 401;
/// (2) the opening record is 6 s older than the issuer's start; the issuer read before the account write; the account write
///     comes before the guard; the closing flow waits after the account write → 401;
/// (3) the opening record is 6 s older than the issuer's start; the issuer reads after it and its guard runs before the account
///     write; the clock moves ≥ 1 ms before the closing record → the call gets a token, but at the end no live refresh key is left
///     and the token is refused by the records (iat &lt; ceil(NotBeforeUtc));
/// (4) sign-in against a <c>user-revoked-all</c> record with no account write (DL-4's reason; the writer driven directly): the
///     opening record 6 s before the sign-in, the new key written after the key revocation and before the closing record → no
///     live key at the end (the second scan).
/// Vectors 1–3 for the four issuers that read an existing account (sign-in, MFA, refresh, forced change); 4 for sign-in.
/// </summary>
[Collection(SessionRevocationCollection.Name)]
public sealed class DeactivationLoginRaceTests
{
    private readonly SessionRevocationTestHost _host;

    public DeactivationLoginRaceTests(SessionRevocationTestHost host)
    {
        _host = host;
        _host.Calm();
    }

    public enum Issuer
    {
        Login,
        Mfa,
        Refresh,
        ForcedChange
    }

    private sealed record Setup(SessionRevocationTestHost.Account Account, Func<Task<Response<AuthResponse>>> Issue, HttpClient Admin);

    private async Task<Setup> SetupAsync(Issuer issuer)
    {
        var tenant = Guid.NewGuid();
        var account = await _host.SeedAsync(tenant, mustChange: issuer == Issuer.ForcedChange);
        var admin = await _host.AdminClientAsync(tenant, SessionRevocationTestHost.AllAdmin);
        Func<Task<Response<AuthResponse>>> issue;
        switch (issuer)
        {
            case Issuer.Login:
                issue = () => _host.LoginAsync(account);
                break;
            case Issuer.Mfa:
            {
                var challengeId = await TenantTokenCarriesIatSidTests.ChallengeAsync(_host, account);
                var code = _host.SentOtps.Last(o => string.Equals(o.Email, account.Email, StringComparison.OrdinalIgnoreCase)).Code;
                issue = () => _host.SendAsync(account.TenantId, new Features.Auth.Commands.VerifyMfaCommand(challengeId, code, "127.0.0.1", "dl1"));
                break;
            }
            case Issuer.Refresh:
            {
                var raw = await _host.AddRefreshKeyAsync(account);
                var accessToken = await _host.AccessTokenOfAsync(account);
                issue = () => _host.SendAsync(account.TenantId, new Features.Auth.Commands.RefreshTokenCommand(accessToken, raw, "127.0.0.1", "dl1"));
                break;
            }
            default:
                issue = () => TenantTokenCarriesIatSidTests.ForcedChangeAsync(_host, account);
                break;
        }

        return new Setup(account, issue, admin);
    }

    [Theory]
    [InlineData(Issuer.Login)]
    [InlineData(Issuer.Mfa)]
    [InlineData(Issuer.Refresh)]
    [InlineData(Issuer.ForcedChange)]
    public async Task Vector1_read_before_the_opening_record_guard_after_it_gets_401(Issuer issuer)
    {
        var setup = await SetupAsync(issuer);
        var user = setup.Account.Id;

        var read = _host.Probe.Arm(SessionRevocationProbePoint.IssuerAfterAccountRead, user);
        var call = Task.Run(setup.Issue);
        await read.Reached;
        var opened = _host.Probe.Arm(SessionRevocationProbePoint.AfterOpeningRecord, user);
        var close = Task.Run(() => Doors.CloseAsync(setup.Admin, user, Door.List));
        await opened.Reached;
        read.Release();
        var answer = await call;
        opened.Release();
        using var closed = await close;

        Assert.Equal(401, answer.StatusCode);
        Assert.Null(answer.Data?.AccessToken);
        Assert.Equal(HttpStatusCode.NoContent, closed.StatusCode);
        Assert.Equal(0, await _host.LiveKeysAsync(user, setup.Account.TenantId));
    }

    [Theory]
    [InlineData(Issuer.Login)]
    [InlineData(Issuer.Mfa)]
    [InlineData(Issuer.Refresh)]
    [InlineData(Issuer.ForcedChange)]
    public async Task Vector2_old_record_read_before_the_account_write_guard_after_it_gets_401(Issuer issuer)
    {
        var setup = await SetupAsync(issuer);
        var user = setup.Account.Id;

        var opened = _host.Probe.Arm(SessionRevocationProbePoint.AfterOpeningRecord, user);
        var close = Task.Run(() => Doors.CloseAsync(setup.Admin, user, Door.List));
        await opened.Reached;
        _host.Clock.Advance(TimeSpan.FromSeconds(6)); // the record is 6 s older than the issuer's start: outside its window
        var read = _host.Probe.Arm(SessionRevocationProbePoint.IssuerAfterAccountRead, user);
        var call = Task.Run(setup.Issue);
        await read.Reached;
        var written = _host.Probe.Arm(SessionRevocationProbePoint.BeforeKeyRevocation, user);
        opened.Release();
        await written.Reached; // the account is off now; the issuer read it on
        read.Release();
        var answer = await call;
        written.Release();
        using var closed = await close;

        Assert.Equal(401, answer.StatusCode);
        Assert.Null(answer.Data?.AccessToken);
        Assert.Equal(HttpStatusCode.NoContent, closed.StatusCode);
        Assert.Equal(0, await _host.LiveKeysAsync(user, setup.Account.TenantId));
    }

    [Theory]
    [InlineData(Issuer.Login)]
    [InlineData(Issuer.Mfa)]
    [InlineData(Issuer.Refresh)]
    [InlineData(Issuer.ForcedChange)]
    public async Task Vector3_guard_before_the_account_write_gets_a_token_that_the_records_refuse_and_no_live_key(Issuer issuer)
    {
        var setup = await SetupAsync(issuer);
        var user = setup.Account.Id;

        var opened = _host.Probe.Arm(SessionRevocationProbePoint.AfterOpeningRecord, user);
        var close = Task.Run(() => Doors.CloseAsync(setup.Admin, user, Door.List));
        await opened.Reached;
        _host.Clock.Advance(TimeSpan.FromSeconds(6));
        var answer = await setup.Issue();
        _host.Probe.Arm(SessionRevocationProbePoint.BeforeClosingRecord, user, () =>
        {
            _host.Clock.Advance(TimeSpan.FromMilliseconds(1));
            return Task.CompletedTask;
        }, block: false);
        opened.Release();
        using var closed = await close;

        Assert.True(answer.IsSuccessful, string.Join(";", answer.Errors ?? []));
        Assert.Equal(HttpStatusCode.NoContent, closed.StatusCode);
        Assert.Equal(0, await _host.LiveKeysAsync(user, setup.Account.TenantId));
        var iat = long.Parse(SessionRevocationTestHost.Jwt(answer.Data!.AccessToken!).Claims.Single(c => c.Type == "iat").Value);
        var records = await _host.RecordsAsync(user, setup.Account.TenantId);
        Assert.Contains(records, r => iat < Math.Ceiling(new DateTimeOffset(r.NotBeforeUtc, TimeSpan.Zero).ToUnixTimeMilliseconds() / 1000d));
    }

    [Fact]
    public async Task Vector4_sign_in_racing_a_user_revoked_all_record_leaves_no_live_key()
    {
        var tenant = Guid.NewGuid();
        var account = await _host.SeedAsync(tenant);
        await _host.AddRefreshKeyAsync(account);

        using var scope = _host.Factory.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<TenantContext>().SetTenant(tenant);
        var writer = scope.ServiceProvider.GetRequiredService<ISessionRevocationWriter>();
        var run = await writer.OpenAsync(new SessionRevocationStart(Guid.NewGuid(), tenant, null, "user-revoked-all", "Dl4ByTest", [account.Id]),
            CancellationToken.None);
        _host.Clock.Advance(TimeSpan.FromSeconds(6));
        var closing = _host.Probe.Arm(SessionRevocationProbePoint.BeforeClosingRecord, account.Id);
        var end = Task.Run(() => writer.EndSessionsAndCloseAsync(run, CancellationToken.None));
        await closing.Reached; // the keys are ended; the closing record is not written yet

        var signedIn = await _host.LoginAsync(account);
        Assert.True(signedIn.IsSuccessful, string.Join(";", signedIn.Errors ?? []));
        Assert.Equal(1, await _host.LiveKeysAsync(account.Id, tenant));
        closing.Release();
        await end;

        Assert.Equal(0, await _host.LiveKeysAsync(account.Id, tenant));
        Assert.Equal("user-revoked-all", (await _host.KeyAsync(signedIn.Data!.RefreshToken!, tenant))!.RevokedReason);
    }
}
