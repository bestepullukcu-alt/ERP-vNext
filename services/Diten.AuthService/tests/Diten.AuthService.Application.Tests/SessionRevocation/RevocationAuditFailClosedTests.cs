using System.Net;
using System.Text.Json;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Diten.AuthService.Application.Tests.SessionRevocation;

/// <summary>
/// MOD-0360-FU02 AC-10 — K2 on the new trail (auth-oturum-erisim-gecmisi, path c): the attempt row is written before any
/// business write; unwritable → 503 and nothing changes (no record, account and keys as they were). The outcome row carries
/// <c>auth.user.sessions-revoked</c>, the reason and the number of ended keys; no row carries a token or a password.
/// </summary>
[Collection(SessionRevocationCollection.Name)]
public sealed class RevocationAuditFailClosedTests
{
    private readonly SessionRevocationTestHost _host;

    public RevocationAuditFailClosedTests(SessionRevocationTestHost host)
    {
        _host = host;
        _host.Calm();
    }

    [Theory]
    [InlineData(Door.List)]
    [InlineData(Door.Form)]
    [InlineData(Door.Delete)]
    public async Task An_unwritable_attempt_row_answers_503_and_changes_nothing(Door door)
    {
        var tenant = Guid.NewGuid();
        var target = await _host.SeedAsync(tenant);
        await _host.AddRefreshKeyAsync(target);
        using var admin = await _host.AdminClientAsync(tenant, SessionRevocationTestHost.AllAdmin);
        _host.Faults.Fail("ISessionAccessAuditWriter.WriteAttemptOnceAsync", tenant);

        using var response = await Doors.CloseAsync(admin, target.Id, door);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal((true, false), await Doors.StateAsync(_host, target.Id));
        Assert.Equal(1, await _host.LiveKeysAsync(target.Id, tenant));
        Assert.Empty(await _host.RecordsAsync(target.Id, tenant));
        Assert.Empty(await _host.TrailAsync(tenant));
    }

    [Theory]
    [InlineData(Door.List)]
    [InlineData(Door.Form)]
    [InlineData(Door.Delete)]
    public async Task The_outcome_row_carries_the_event_the_reason_and_the_ended_key_count_and_no_secret(Door door)
    {
        var tenant = Guid.NewGuid();
        var target = await _host.SeedAsync(tenant);
        var rawKey = await _host.AddRefreshKeyAsync(target);
        var storedKey = (await _host.KeyAsync(rawKey, tenant))!.Token;
        var passwordHash = (await _host.UserAsync(target.Id))!.PasswordHash;
        using var admin = await _host.AdminClientAsync(tenant, SessionRevocationTestHost.AllAdmin);

        using var response = await Doors.CloseAsync(admin, target.Id, door);

        Assert.Equal(Doors.Success(door), response.StatusCode);
        var trail = await _host.TrailAsync(tenant);
        Assert.Equal(2, trail.Count);
        Assert.All(trail, row => Assert.Equal("auth.user.sessions-revoked", row["EventName"].AsString));
        Assert.All(trail, row => Assert.Equal(target.Id, row["EntityId"].AsGuid));
        var outcome = trail.Single(r => r["Phase"].AsString == "outcome");
        using var details = JsonDocument.Parse(outcome["Metadata"].AsString);
        Assert.Equal(Doors.Reason(door), details.RootElement.GetProperty("reason").GetString());
        Assert.Equal(1, details.RootElement.GetProperty("endedSessions").GetInt64());

        foreach (var row in trail)
        {
            var text = row.ToJson();
            Assert.DoesNotContain(rawKey, text, StringComparison.Ordinal);
            Assert.DoesNotContain(storedKey, text, StringComparison.Ordinal);
            Assert.DoesNotContain(passwordHash, text, StringComparison.Ordinal);
            Assert.DoesNotContain(_host.Password, text, StringComparison.Ordinal);
        }
    }
}

/// <summary>
/// MOD-0360-FU02 AC-10 — the existing user events keep their names and their path b write (the local row in
/// <c>authAuditLogs</c> and the forward to Platform's central log) beside the new trail.
/// </summary>
[Collection(SessionRevocationCollection.Name)]
public sealed class ExistingUserEventsUnchangedTests
{
    private readonly SessionRevocationTestHost _host;

    public ExistingUserEventsUnchangedTests(SessionRevocationTestHost host)
    {
        _host = host;
        _host.Calm();
    }

    [Theory]
    [InlineData(Door.List)]
    [InlineData(Door.Form)]
    [InlineData(Door.Delete)]
    public async Task The_user_event_keeps_its_name_and_its_path_b_write(Door door)
    {
        var tenant = Guid.NewGuid();
        var target = await _host.SeedAsync(tenant);
        using var admin = await _host.AdminClientAsync(tenant, SessionRevocationTestHost.AllAdmin);

        using var response = await Doors.CloseAsync(admin, target.Id, door);

        Assert.Equal(Doors.Success(door), response.StatusCode);
        var expected = Doors.UserEvent(door);
        var local = await _host.Database.GetCollection<BsonDocument>("authAuditLogs")
            .Find(new BsonDocument("TenantId", new BsonBinaryData(tenant, GuidRepresentation.Standard)).Add("EventName", expected))
            .ToListAsync();
        Assert.Contains(local, row => row["Metadata"].AsString.Contains(target.Id.ToString(), StringComparison.OrdinalIgnoreCase));
        Assert.Contains(_host.Platform.Calls, call =>
            call.Body.ToString().Contains(expected, StringComparison.Ordinal)
            && call.Body.ToString().Contains(target.Id.ToString(), StringComparison.OrdinalIgnoreCase));
    }
}
