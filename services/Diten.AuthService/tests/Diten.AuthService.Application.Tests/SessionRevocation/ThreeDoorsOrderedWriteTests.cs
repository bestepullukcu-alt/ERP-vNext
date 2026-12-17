using System.Net;
using Diten.AuthService.Application.Features.SessionRevocation;
using MongoDB.Driver;

namespace Diten.AuthService.Application.Tests.SessionRevocation;

/// <summary>
/// MOD-0360-FU02 AC-2 — the three doors (list key, edit form, delete) write in ONE order: attempt row → user-level record →
/// account write → live keys ended with the reason → closing record → second key scan → outcome row; the delete door ends
/// the keys too. Fault injection at three points: the record (503, nothing changes), the account write (503, the record
/// stays), the key revocation after the write (503, the account stays off and the record stays).
/// </summary>
[Collection(SessionRevocationCollection.Name)]
public sealed class ThreeDoorsOrderedWriteTests
{
    private readonly SessionRevocationTestHost _host;

    public ThreeDoorsOrderedWriteTests(SessionRevocationTestHost host)
    {
        _host = host;
        _host.Calm();
    }

    private sealed record Snapshot(string Point, long Records, bool Closed, long LiveKeys, int TrailRows);

    [Theory]
    [InlineData(Door.List)]
    [InlineData(Door.Form)]
    [InlineData(Door.Delete)]
    public async Task Each_door_writes_record_then_account_then_keys_then_closing_record_then_second_scan_then_outcome(Door door)
    {
        var tenant = Guid.NewGuid();
        var target = await _host.SeedAsync(tenant);
        await _host.AddRefreshKeyAsync(target);
        using var admin = await _host.AdminClientAsync(tenant, SessionRevocationTestHost.AllAdmin);

        var seen = new List<Snapshot>();
        Func<Task> Look(string point) => async () =>
        {
            var state = await Doors.StateAsync(_host, target.Id);
            seen.Add(new Snapshot(point, (await _host.RecordsAsync(target.Id, tenant)).Count, Doors.Closed(state, door),
                await _host.LiveKeysAsync(target.Id, tenant), (await _host.TrailAsync(tenant)).Count));
        };
        _host.Probe.Arm(SessionRevocationProbePoint.AfterOpeningRecord, target.Id, Look("opened"), block: false);
        _host.Probe.Arm(SessionRevocationProbePoint.BeforeKeyRevocation, target.Id, Look("written"), block: false);
        _host.Probe.Arm(SessionRevocationProbePoint.BeforeClosingRecord, target.Id, Look("keys-ended"), block: false);
        _host.Probe.Arm(SessionRevocationProbePoint.BeforeSecondScan, target.Id, Look("closed"), block: false);

        using var response = await Doors.CloseAsync(admin, target.Id, door);

        Assert.Equal(Doors.Success(door), response.StatusCode);
        Assert.Equal(
        [
            new Snapshot("opened", 1, false, 1, 1), // attempt row + opening record; account and key untouched
            new Snapshot("written", 1, true, 1, 1), // the account write; the key still live
            new Snapshot("keys-ended", 1, true, 0, 1), // the key ended
            new Snapshot("closed", 2, true, 0, 1) // the closing record, before the second scan
        ], seen);

        var records = await _host.RecordsAsync(target.Id, tenant);
        Assert.All(records, r => Assert.Equal(Doors.Reason(door), r.Reason));
        Assert.All(records, r => Assert.Null(r.SessionId));
        var key = Assert.Single(_host.RefreshRows.Find(r => r.UserId == target.Id).ToList());
        Assert.Equal(Doors.Reason(door), key.RevokedReason);

        var trail = await _host.TrailAsync(tenant);
        Assert.Equal(["attempt", "outcome"], trail.Select(r => r["Phase"].AsString).ToArray());
        Assert.Equal(trail[0]["AttemptId"], trail[1]["AttemptId"]);
    }

    [Theory]
    [InlineData(Door.List)]
    [InlineData(Door.Form)]
    [InlineData(Door.Delete)]
    public async Task An_unwritable_record_answers_503_and_leaves_the_account_and_its_keys_as_they_were(Door door)
    {
        var tenant = Guid.NewGuid();
        var target = await _host.SeedAsync(tenant);
        await _host.AddRefreshKeyAsync(target);
        using var admin = await _host.AdminClientAsync(tenant, SessionRevocationTestHost.AllAdmin);
        _host.Faults.Fail("ITokenRevocationRepository.CreateAsync", tenant);

        using var response = await Doors.CloseAsync(admin, target.Id, door);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal((true, false), await Doors.StateAsync(_host, target.Id));
        Assert.Equal(1, await _host.LiveKeysAsync(target.Id, tenant));
        Assert.Empty(await _host.RecordsAsync(target.Id, tenant));
    }

    [Theory]
    [InlineData(Door.List)]
    [InlineData(Door.Form)]
    [InlineData(Door.Delete)]
    public async Task A_failed_account_write_answers_503_and_the_opening_record_stays(Door door)
    {
        var tenant = Guid.NewGuid();
        var target = await _host.SeedAsync(tenant);
        await _host.AddRefreshKeyAsync(target);
        using var admin = await _host.AdminClientAsync(tenant, SessionRevocationTestHost.AllAdmin);
        _host.Faults.Fail(Doors.BusinessWrite(door), tenant);

        using var response = await Doors.CloseAsync(admin, target.Id, door);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal((true, false), await Doors.StateAsync(_host, target.Id));
        var record = Assert.Single(await _host.RecordsAsync(target.Id, tenant));
        Assert.Equal(Doors.Reason(door), record.Reason);
    }

    [Theory]
    [InlineData(Door.List)]
    [InlineData(Door.Form)]
    [InlineData(Door.Delete)]
    public async Task A_failed_key_revocation_after_the_write_answers_503_and_the_account_stays_closed(Door door)
    {
        var tenant = Guid.NewGuid();
        var target = await _host.SeedAsync(tenant);
        await _host.AddRefreshKeyAsync(target);
        using var admin = await _host.AdminClientAsync(tenant, SessionRevocationTestHost.AllAdmin);
        _host.Faults.Fail("IRefreshTokenRepository.RevokeLiveSessionsAsync", tenant);

        using var response = await Doors.CloseAsync(admin, target.Id, door);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.True(Doors.Closed(await Doors.StateAsync(_host, target.Id), door));
        Assert.Single(await _host.RecordsAsync(target.Id, tenant));
    }
}
