using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Infrastructure.Settings;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Xunit.Abstractions;

namespace Diten.AuthService.Application.Tests.SessionRevocation;

/// <summary>
/// MOD-0360-FU02 AC-35 — <c>GET /api/users/{id}/access-history</c> (<c>auth.users.read</c>): the target's rows of the new trail
/// in time order, an attempt with no outcome shown as unresolved; no permission → 403; another tenant's user → 404 with the
/// same body as a user that does not exist; the read leaves a meta-audit row in the central log, and when it cannot → 503.
/// </summary>
[Collection(SessionRevocationCollection.Name)]
public sealed class AccessHistoryHttpTests
{
    private readonly SessionRevocationTestHost _host;
    private readonly ITestOutputHelper _output;

    public AccessHistoryHttpTests(SessionRevocationTestHost host, ITestOutputHelper output)
    {
        _host = host;
        _output = output;
        _host.Calm();
    }

    private static string Url(Guid id) => $"api/users/{id}/access-history";

    /// <summary>One refused attempt (the record could not be written: attempt row only) and one completed switch-off.</summary>
    private async Task<(SessionRevocationTestHost.Account Target, HttpClient Admin)> HistoryAsync(Guid tenant)
    {
        var target = await _host.SeedAsync(tenant);
        await _host.AddRefreshKeyAsync(target);
        var admin = await _host.AdminClientAsync(tenant, SessionRevocationTestHost.AllAdmin);
        _host.Faults.Fail("ITokenRevocationRepository.CreateAsync", tenant);
        using (var refused = await Doors.CloseAsync(admin, target.Id, Door.List))
        {
            Assert.Equal(HttpStatusCode.ServiceUnavailable, refused.StatusCode);
        }

        _host.Faults.Clear();
        using (var closed = await Doors.CloseAsync(admin, target.Id, Door.List))
        {
            Assert.Equal(HttpStatusCode.NoContent, closed.StatusCode);
        }

        return (target, admin);
    }

    [Fact]
    public async Task The_history_shows_the_rows_in_time_order_and_an_unresolved_attempt_and_leaves_a_meta_audit_row()
    {
        var tenant = Guid.NewGuid();
        var (target, admin) = await HistoryAsync(tenant);

        using var response = await admin.GetAsync(Url(target.Id));

        var body = await SessionRevocationTestHost.JsonAsync(response);
        _output.WriteLine("E4 access-history rows of a switch-off: " + body.GetProperty("data"));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var entries = body.GetProperty("data").EnumerateArray().ToArray();
        Assert.Equal(["Unresolved", "Succeeded"], entries.Select(e => e.GetProperty("outcome").GetString()).ToArray());
        Assert.True(entries[0].GetProperty("attemptedAt").GetDateTimeOffset() < entries[1].GetProperty("attemptedAt").GetDateTimeOffset());
        Assert.All(entries, e => Assert.Equal("auth.user.sessions-revoked", e.GetProperty("eventName").GetString()));
        var outcome = Assert.Single(entries[1].GetProperty("results").EnumerateArray());
        Assert.Equal("deactivated", outcome.GetProperty("details").GetProperty("reason").GetString());
        Assert.Equal(1, outcome.GetProperty("details").GetProperty("endedSessions").GetInt64());
        Assert.Empty(entries[0].GetProperty("results").EnumerateArray());
        Assert.DoesNotContain(target.Email, body.ToString(), StringComparison.OrdinalIgnoreCase);

        Assert.Contains(_host.Platform.Calls, call =>
            call.Body.ToString().Contains("auth.user.access-history-read", StringComparison.Ordinal)
            && call.Body.ToString().Contains(target.Id.ToString(), StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task Without_the_permission_the_read_is_403()
    {
        var tenant = Guid.NewGuid();
        var (target, _) = await HistoryAsync(tenant);
        using var reader = await _host.AdminClientAsync(tenant, SessionRevocationTestHost.UsersUpdate);

        using var response = await reader.GetAsync(Url(target.Id));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.DoesNotContain("sessions-revoked", await response.Content.ReadAsStringAsync(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Another_tenants_user_is_404_with_the_same_body_as_a_user_that_does_not_exist()
    {
        var (stranger, _) = await HistoryAsync(Guid.NewGuid()); // a user WITH history, in another tenant
        var tenant = Guid.NewGuid();
        using var admin = await _host.AdminClientAsync(tenant, SessionRevocationTestHost.UsersRead);

        using var foreign = await admin.GetAsync(Url(stranger.Id));
        using var missing = await admin.GetAsync(Url(Guid.NewGuid()));

        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(Shape(await SessionRevocationTestHost.JsonAsync(missing)), Shape(await SessionRevocationTestHost.JsonAsync(foreign)));
    }

    [Fact]
    public async Task When_the_meta_audit_row_cannot_be_delivered_the_read_is_503_and_shows_nothing()
    {
        var tenant = Guid.NewGuid();
        var (target, admin) = await HistoryAsync(tenant);
        _host.Platform.Down = true;

        using var response = await admin.GetAsync(Url(target.Id));

        _host.Platform.Down = false;
        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.DoesNotContain("sessions-revoked", await response.Content.ReadAsStringAsync(), StringComparison.Ordinal);
    }

    /// <summary>The access-history meta-audit rows the fake Platform edge received for the user.</summary>
    private int MetaAudits(Guid userId) => _host.Platform.Calls.Count(call =>
        call.Body.ToString().Contains("auth.user.access-history-read", StringComparison.Ordinal)
        && call.Body.ToString().Contains(userId.ToString(), StringComparison.OrdinalIgnoreCase));

    /// <summary>
    /// Pack §14 — the read is a tenant user's: a platform administrator whose token carries <c>auth.users.read</c> (the
    /// production platform token, actor_type <c>platform_admin</c>, for the same tenant) is 403; no row is read and no
    /// meta-audit row is written.
    /// </summary>
    [Fact]
    public async Task A_platform_admin_with_the_read_permission_is_403_and_nothing_is_read_or_recorded()
    {
        var tenant = Guid.NewGuid();
        var (target, _) = await HistoryAsync(tenant);
        var platformAccount = await _host.SeedAsync(tenant, platform: true);
        string token;
        using (var scope = _host.Factory.Services.CreateScope())
        {
            token = scope.ServiceProvider.GetRequiredService<ITokenService>().GeneratePlatformAccessToken(
                platformAccount.Id, platformAccount.Email, "Dl", "One", tenant, "platform_admin", ["dl1-platform"],
                [SessionRevocationTestHost.UsersRead]);
        }

        var metaBefore = MetaAudits(target.Id);
        using var platform = _host.Client(token, tenant);

        using var response = await platform.GetAsync(Url(target.Id));

        var text = await response.Content.ReadAsStringAsync();
        _output.WriteLine($"platform_admin read: {(int)response.StatusCode}; meta-audit rows before/after {metaBefore}/{MetaAudits(target.Id)}");
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.DoesNotContain("sessions-revoked", text, StringComparison.Ordinal);
        Assert.Equal(metaBefore, MetaAudits(target.Id));
    }

    /// <summary>A token with <c>auth.users.read</c> and no <c>actor_type</c> claim at all (otherwise the production tenant
    /// token's claims, signed with the service's own key) is 403 too; nothing is read or recorded.</summary>
    [Fact]
    public async Task A_caller_without_an_actor_type_claim_is_403_and_nothing_is_read_or_recorded()
    {
        var tenant = Guid.NewGuid();
        var (target, _) = await HistoryAsync(tenant);
        var caller = await _host.SeedAsync(tenant);
        var settings = _host.Factory.Services.GetRequiredService<IOptions<JwtSettings>>().Value;
        var token = new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(
            issuer: settings.Issuer,
            audience: settings.Audience,
            claims:
            [
                new Claim(JwtRegisteredClaimNames.Sub, caller.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, caller.Email),
                new Claim("tenant_id", tenant.ToString()),
                new Claim("pwd_change_required", "false"),
                new Claim(ClaimTypes.Role, "dl1-admin"),
                new Claim("permission", SessionRevocationTestHost.UsersRead)
            ],
            expires: DateTime.UtcNow.AddMinutes(30),
            signingCredentials: new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Secret)), SecurityAlgorithms.HmacSha256)));
        var metaBefore = MetaAudits(target.Id);
        using var client = _host.Client(token, tenant);

        using var response = await client.GetAsync(Url(target.Id));

        var text = await response.Content.ReadAsStringAsync();
        _output.WriteLine($"no actor_type read: {(int)response.StatusCode}; meta-audit rows before/after {metaBefore}/{MetaAudits(target.Id)}");
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.DoesNotContain("sessions-revoked", text, StringComparison.Ordinal);
        Assert.Equal(metaBefore, MetaAudits(target.Id));
    }

    /// <summary>The body without what differs per request (correlation, trace).</summary>
    private static string Shape(JsonElement body) => string.Join("|", body.EnumerateObject()
        .Where(p => p.Name is not "correlationId" and not "traceId")
        .Select(p => $"{p.Name}={p.Value}"));
}
