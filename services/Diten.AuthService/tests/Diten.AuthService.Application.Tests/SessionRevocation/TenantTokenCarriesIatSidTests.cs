using Diten.AuthService.Application.Common;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Application.DTOs;
using Diten.AuthService.Application.Features.Auth.Commands;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;

namespace Diten.AuthService.Application.Tests.SessionRevocation;

/// <summary>
/// MOD-0360-FU02 AC-3 — the access token of each of the five tenant issuers (sign-in, MFA, refresh, forced password change,
/// register) carries <c>iat</c> (whole UNIX seconds, the issuer's clock) and <c>sid</c> = the session's
/// <c>RefreshToken.SessionId</c>; the existing claims are unchanged; the platform token is unchanged.
/// </summary>
[Collection(SessionRevocationCollection.Name)]
public sealed class TenantTokenCarriesIatSidTests
{
    private readonly SessionRevocationTestHost _host;

    public TenantTokenCarriesIatSidTests(SessionRevocationTestHost host)
    {
        _host = host;
        _host.Calm();
    }

    public enum Issuer
    {
        Login,
        Mfa,
        Refresh,
        ForcedChange,
        Register
    }

    [Theory]
    [InlineData(Issuer.Login)]
    [InlineData(Issuer.Mfa)]
    [InlineData(Issuer.Refresh)]
    [InlineData(Issuer.ForcedChange)]
    [InlineData(Issuer.Register)]
    public async Task The_issued_access_token_carries_iat_and_the_sessions_sid(Issuer issuer)
    {
        var tenant = Guid.NewGuid();
        // the issuer's clock, not the machine's: a shifted clock shows which one the iat comes from
        _host.Clock.Offset = TimeSpan.FromMinutes(7);
        var before = _host.Clock.GetUtcNow().ToUnixTimeSeconds();

        var (answer, userId) = await IssueAsync(issuer, tenant);

        var after = _host.Clock.GetUtcNow().ToUnixTimeSeconds();
        Assert.True(answer.IsSuccessful, string.Join(";", answer.Errors ?? []));
        var jwt = SessionRevocationTestHost.Jwt(answer.Data!.AccessToken!);

        var iat = Assert.Single(jwt.Claims, c => c.Type == "iat");
        Assert.InRange(long.Parse(iat.Value, System.Globalization.CultureInfo.InvariantCulture), before, after);

        var sid = Guid.Parse(Assert.Single(jwt.Claims, c => c.Type == "sid").Value);
        var key = await _host.KeyAsync(answer.Data.RefreshToken!, tenant);
        Assert.NotNull(key);
        Assert.Equal(key!.SessionId, sid);
        Assert.NotEqual(Guid.Empty, sid);

        // the existing claims: exactly those of the token the same account gets without a session, plus iat and sid
        var user = (await _host.UserAsync(userId))!;
        using var scope = _host.Factory.Services.CreateScope();
        var plain = SessionRevocationTestHost.Jwt(scope.ServiceProvider.GetRequiredService<ITokenService>()
            .GenerateAccessToken(user, jwt.Claims.Where(c => c.Type.EndsWith("role", StringComparison.Ordinal)).Select(c => c.Value), [], 60));
        Assert.DoesNotContain(plain.Claims, c => c.Type is "iat" or "sid");
        string[] Types(System.IdentityModel.Tokens.Jwt.JwtSecurityToken token) => token.Claims.Select(c => c.Type)
            .Where(t => t is not "jti" and not "exp" and not "nbf" and not "permission" and not "iat" and not "sid")
            .Distinct().Order(StringComparer.Ordinal).ToArray();
        Assert.Equal(Types(plain), Types(jwt));
    }

    [Fact]
    public async Task The_platform_token_is_unchanged()
    {
        using var scope = _host.Factory.Services.CreateScope();
        var token = scope.ServiceProvider.GetRequiredService<ITokenService>().GeneratePlatformAccessToken(
            Guid.NewGuid(), "platform@dl1.test", "Plat", "Form", Guid.NewGuid(), "platform_admin", ["SuperAdmin"], [], 60, false);

        var jwt = SessionRevocationTestHost.Jwt(token);

        Assert.DoesNotContain(jwt.Claims, c => c.Type is "sid" or "iat");
    }

    private async Task<(Response<AuthResponse> Answer, Guid UserId)> IssueAsync(Issuer issuer, Guid tenant)
    {
        switch (issuer)
        {
            case Issuer.Login:
            {
                var account = await _host.SeedAsync(tenant);
                return (await _host.LoginAsync(account), account.Id);
            }
            case Issuer.Mfa:
            {
                var account = await _host.SeedAsync(tenant);
                return (await VerifyMfaAsync(account), account.Id);
            }
            case Issuer.Refresh:
            {
                var account = await _host.SeedAsync(tenant);
                var raw = await _host.AddRefreshKeyAsync(account);
                return (await _host.RefreshAsync(account, raw), account.Id);
            }
            case Issuer.ForcedChange:
            {
                var account = await _host.SeedAsync(tenant, mustChange: true);
                return (await ForcedChangeAsync(account), account.Id);
            }
            default:
            {
                await _host.RoleIdAsync(tenant, "Viewer");
                var email = $"reg.{Guid.NewGuid():N}@dl1.test";
                var answer = await _host.SendAsync(tenant, new RegisterCommand(email, _host.Password + "R", "Reg", "Ister", "127.0.0.1", "dl1"));
                var created = await _host.Users.Find(u => u.Email == email && u.TenantId == tenant).FirstOrDefaultAsync();
                return (answer, created?.Id ?? Guid.Empty);
            }
        }
    }

    /// <summary>The MFA door: a challenge for the account and the code the (recording) delivery was asked to send.</summary>
    internal static async Task<Response<AuthResponse>> VerifyMfaAsync(SessionRevocationTestHost host, SessionRevocationTestHost.Account account)
    {
        var challengeId = await ChallengeAsync(host, account);
        var code = host.SentOtps.Last(o => string.Equals(o.Email, account.Email, StringComparison.OrdinalIgnoreCase)).Code;
        return await host.SendAsync(account.TenantId, new VerifyMfaCommand(challengeId, code, "127.0.0.1", "dl1"));
    }

    internal static async Task<string> ChallengeAsync(SessionRevocationTestHost host, SessionRevocationTestHost.Account account)
    {
        var user = (await host.UserAsync(account.Id))!;
        using var scope = host.Factory.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<TenantContext>().SetTenant(account.TenantId);
        var created = await scope.ServiceProvider.GetRequiredService<IMfaChallengeService>()
            .CreateEmailChallengeAsync(user, "127.0.0.1", "dl1", CancellationToken.None);
        return created.ChallengeId;
    }

    internal static Task<Response<AuthResponse>> ForcedChangeAsync(SessionRevocationTestHost host, SessionRevocationTestHost.Account account) =>
        host.SendAsync(account.TenantId, new ForcedChangeTenantPasswordCommand(
            account.Id, account.TenantId, host.Password, host.Password + "N", "127.0.0.1", "dl1"));

    private Task<Response<AuthResponse>> VerifyMfaAsync(SessionRevocationTestHost.Account account) => VerifyMfaAsync(_host, account);

    private Task<Response<AuthResponse>> ForcedChangeAsync(SessionRevocationTestHost.Account account) => ForcedChangeAsync(_host, account);
}
