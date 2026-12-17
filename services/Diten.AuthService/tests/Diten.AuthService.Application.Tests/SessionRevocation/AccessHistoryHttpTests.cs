using System.Net;
using System.Text.Json;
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

    /// <summary>The body without what differs per request (correlation, trace).</summary>
    private static string Shape(JsonElement body) => string.Join("|", body.EnumerateObject()
        .Where(p => p.Name is not "correlationId" and not "traceId")
        .Select(p => $"{p.Name}={p.Value}"));
}
