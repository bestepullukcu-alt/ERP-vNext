using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Application.Features.SessionRevocation;
using Diten.AuthService.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;

namespace Diten.AuthService.Application.Tests.SessionRevocation;

/// <summary>
/// MOD-0360-FU02 AC-46 — the guard ignores <c>password-reset</c> and <c>admin-reset</c> records (the password check covers
/// them): a sign-in with the new password 1 s after such a user-level record (the first sign-in after accepting the reset
/// link included) gets 200 and leaves a live key; a sign-in that raced the record and read the OLD password hash gets 401 and
/// its key is ended. A <c>user-revoked-all</c> / <c>admin-revoked</c> user-level record (DL-4's reasons: the store driven
/// directly): a sign-in 1 s after it gets 401 with <c>AUTH_SESSION_ENDED</c> in <c>errorCodes</c>; 6 s after it, 200.
/// </summary>
[Collection(SessionRevocationCollection.Name)]
public sealed class PasswordReasonGuardTests
{
    private readonly SessionRevocationTestHost _host;

    public PasswordReasonGuardTests(SessionRevocationTestHost host)
    {
        _host = host;
        _host.Calm();
    }

    private string NewPassword => _host.Password + "Z";

    private async Task SetPasswordAsync(SessionRevocationTestHost.Account account, string password)
    {
        using var scope = _host.Factory.Services.CreateScope();
        var hash = scope.ServiceProvider.GetRequiredService<IPasswordHasher>().Hash(password);
        await _host.Users.UpdateOneAsync(u => u.Id == account.Id, Builders<User>.Update.Set(u => u.PasswordHash, hash));
    }

    private async Task<(HttpStatusCode Status, string? Code, string? RefreshToken)> HttpLoginAsync(SessionRevocationTestHost.Account account, string password)
    {
        using var client = _host.Client(tenantHeader: account.TenantId);
        using var response = await client.PostAsJsonAsync("api/tenant-auth/login", new { email = account.Email, password, rememberMe = false });
        var body = await SessionRevocationTestHost.JsonAsync(response);
        var code = body.TryGetProperty("errorCodes", out var codes) && codes.ValueKind == JsonValueKind.Array && codes.GetArrayLength() > 0
            ? codes[0].GetProperty("code").GetString()
            : null;
        var refresh = body.TryGetProperty("data", out var data) && data.ValueKind == JsonValueKind.Object
                      && data.TryGetProperty("refreshToken", out var token) && token.ValueKind == JsonValueKind.String
            ? token.GetString()
            : null;
        return (response.StatusCode, code, refresh);
    }

    [Theory]
    [InlineData("password-reset")]
    [InlineData("admin-reset")]
    public async Task A_sign_in_with_the_new_password_one_second_after_a_password_record_gets_200_and_a_live_key(string reason)
    {
        var account = await _host.SeedAsync(Guid.NewGuid());
        await SetPasswordAsync(account, NewPassword); // the reset's write
        await _host.RecordAsync(account, reason);
        _host.Clock.Advance(TimeSpan.FromSeconds(1));

        var answer = await HttpLoginAsync(account, NewPassword);

        Assert.Equal(HttpStatusCode.OK, answer.Status);
        Assert.Null((await _host.KeyAsync(answer.RefreshToken!, account.TenantId))!.RevokedAt);
    }

    [Fact]
    public async Task The_first_sign_in_after_accepting_an_administrators_reset_link_gets_200()
    {
        var tenant = Guid.NewGuid();
        var account = await _host.SeedAsync(tenant);
        using var admin = await _host.AdminClientAsync(tenant, SessionRevocationTestHost.AllAdmin);
        using (var reset = await admin.PostAsync($"api/users/{account.Id}/reset-password", null))
        {
            Assert.Equal(HttpStatusCode.OK, reset.StatusCode);
        }

        Assert.Contains("admin-reset", (await _host.RecordsAsync(account.Id, tenant)).Select(r => r.Reason));
        using (var anonymous = _host.Client(tenantHeader: tenant))
        using (var accepted = await anonymous.PostAsJsonAsync("api/users/set-password",
                   new { email = account.Email, token = _host.Emails.TokenOf(account.Email), newPassword = NewPassword }))
        {
            Assert.True(accepted.IsSuccessStatusCode, $"set-password answered {(int)accepted.StatusCode}");
        }

        _host.Clock.Advance(TimeSpan.FromSeconds(1));

        var answer = await HttpLoginAsync(account, NewPassword);

        Assert.Equal(HttpStatusCode.OK, answer.Status);
        Assert.Null((await _host.KeyAsync(answer.RefreshToken!, tenant))!.RevokedAt);
    }

    [Fact]
    public async Task A_sign_in_that_read_the_old_password_hash_and_raced_the_reset_gets_401_and_its_key_is_ended()
    {
        var account = await _host.SeedAsync(Guid.NewGuid());
        var read = _host.Probe.Arm(SessionRevocationProbePoint.IssuerAfterAccountRead, account.Id);
        var call = Task.Run(() => _host.LoginAsync(account));
        await read.Reached; // the sign-in holds the old hash
        await SetPasswordAsync(account, NewPassword);
        await _host.RecordAsync(account, "password-reset");
        read.Release();

        var answer = await call;

        Assert.Equal(401, answer.StatusCode);
        Assert.Null(answer.Data?.AccessToken);
        Assert.Equal(0, await _host.LiveKeysAsync(account.Id, account.TenantId));
        Assert.Equal(1, await _host.KeyRowsAsync(account.Id, account.TenantId));
    }

    [Theory]
    [InlineData("user-revoked-all", 1, HttpStatusCode.Unauthorized)]
    [InlineData("admin-revoked", 1, HttpStatusCode.Unauthorized)]
    [InlineData("user-revoked-all", 6, HttpStatusCode.OK)]
    [InlineData("admin-revoked", 6, HttpStatusCode.OK)]
    public async Task A_sign_in_after_a_user_level_revocation_record(string reason, int secondsLater, HttpStatusCode expected)
    {
        var account = await _host.SeedAsync(Guid.NewGuid());
        await _host.RecordAsync(account, reason);
        _host.Clock.Advance(TimeSpan.FromSeconds(secondsLater));

        var answer = await HttpLoginAsync(account, _host.Password);

        Assert.Equal(expected, answer.Status);
        if (expected == HttpStatusCode.Unauthorized)
        {
            Assert.Equal("AUTH_SESSION_ENDED", answer.Code);
            Assert.Equal(0, await _host.LiveKeysAsync(account.Id, account.TenantId));
        }
        else
        {
            Assert.Null((await _host.KeyAsync(answer.RefreshToken!, account.TenantId))!.RevokedAt);
        }
    }
}
