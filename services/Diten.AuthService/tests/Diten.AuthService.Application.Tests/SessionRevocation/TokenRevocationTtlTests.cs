using System.Diagnostics;
using System.Net;
using Diten.AuthService.Application.Common;
using Diten.AuthService.Application.Common.Interfaces;
using Diten.AuthService.Domain.Entities;
using Diten.AuthService.Persistence.Configurations;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Diten.AuthService.Application.Tests.SessionRevocation;

/// <summary>
/// MOD-0360-FU02 AC-50 — a record's <c>ExpiresAtUtc</c> is <c>NotBeforeUtc + 24 h 30 s</c>, with a TTL index
/// (<c>ExpireAfter = 0</c>) on it: a record written with a past <c>ExpiresAtUtc</c> is gone within 120 s of polling, an
/// unexpired one stays; the same event's <c>authAuditLogs</c> rows are still read through the access-history endpoint after the
/// record is gone; <c>authAuditLogs</c> has no TTL index. The indexes are built by the targeted member only
/// (<see cref="MongoDbIndexConfigurations.EnsureTokenRevocationIndexesAsync"/>).
/// </summary>
[Collection(SessionRevocationCollection.Name)]
public sealed class TokenRevocationTtlTests
{
    private readonly SessionRevocationTestHost _host;

    public TokenRevocationTtlTests(SessionRevocationTestHost host)
    {
        _host = host;
        _host.Calm();
    }

    [Fact]
    public async Task A_records_expiry_is_its_not_before_plus_24_hours_30_seconds()
    {
        var tenant = Guid.NewGuid();
        var target = await _host.SeedAsync(tenant);
        using var admin = await _host.AdminClientAsync(tenant, SessionRevocationTestHost.AllAdmin);
        using (var closed = await Doors.CloseAsync(admin, target.Id, Door.List))
        {
            Assert.Equal(HttpStatusCode.NoContent, closed.StatusCode);
        }

        var records = await _host.RecordsAsync(target.Id, tenant);

        Assert.Equal(2, records.Count);
        Assert.All(records, r => Assert.Equal(r.NotBeforeUtc + TimeSpan.FromHours(24) + TimeSpan.FromSeconds(30), r.ExpiresAtUtc));
    }

    [Fact]
    public async Task An_expired_record_is_removed_by_the_ttl_index_the_live_one_stays_and_the_history_is_still_read()
    {
        await MongoDbIndexConfigurations.EnsureTokenRevocationIndexesAsync(_host.Database);
        var indexes = await (await _host.Revocations.Indexes.ListAsync()).ToListAsync();
        var ttl = Assert.Single(indexes, i => i.Contains("expireAfterSeconds"));
        Assert.Equal(new BsonDocument("ExpiresAtUtc", 1), ttl["key"].AsBsonDocument);
        Assert.Equal(0, ttl["expireAfterSeconds"].ToInt64());

        // the owned test mongod's TTL monitor wakes every second (its default is 60 s)
        await _host.Database.Client.GetDatabase("admin").RunCommandAsync<BsonDocument>(
            new BsonDocument { { "setParameter", 1 }, { "ttlMonitorSleepSecs", 1 } });

        var tenant = Guid.NewGuid();
        var target = await _host.SeedAsync(tenant);
        using var admin = await _host.AdminClientAsync(tenant, SessionRevocationTestHost.AllAdmin);
        using (var closed = await Doors.CloseAsync(admin, target.Id, Door.List))
        {
            Assert.Equal(HttpStatusCode.NoContent, closed.StatusCode);
        }

        // the switch-off's own records, written with an expiry in the past (as 24 h 30 s later), and one that has not expired
        var expired = TokenRevocation.Create(tenant, target.Id, null, "deactivated", DateTime.UtcNow.AddDays(-2), "dl1-test", SessionRevocationReasons.Recorded);
        var live = TokenRevocation.Create(tenant, target.Id, null, "deactivated", DateTime.UtcNow, "dl1-test", SessionRevocationReasons.Recorded);
        using (var scope = _host.Factory.Services.CreateScope())
        {
            var store = scope.ServiceProvider.GetRequiredService<ITokenRevocationRepository>();
            await store.CreateAsync(expired, CancellationToken.None);
            await store.CreateAsync(live, CancellationToken.None);
        }

        var doorRecords = (await _host.RecordsAsync(target.Id, tenant)).Where(r => r.Id != expired.Id && r.Id != live.Id).Select(r => r.Id).ToArray();
        await _host.Revocations.UpdateManyAsync(
            Builders<TokenRevocation>.Filter.In(r => r.Id, doorRecords),
            Builders<TokenRevocation>.Update.Set(r => r.ExpiresAtUtc, DateTime.UtcNow.AddDays(-1)));

        var watch = Stopwatch.StartNew();
        while (watch.Elapsed < TimeSpan.FromSeconds(120)
               && await _host.Revocations.CountDocumentsAsync(Builders<TokenRevocation>.Filter.In(r => r.Id, doorRecords.Append(expired.Id))) > 0)
        {
            await Task.Delay(500);
        }

        Assert.Equal(0, await _host.Revocations.CountDocumentsAsync(Builders<TokenRevocation>.Filter.In(r => r.Id, doorRecords.Append(expired.Id))));
        Assert.Equal(1, await _host.Revocations.CountDocumentsAsync(r => r.Id == live.Id));

        using var history = await admin.GetAsync($"api/users/{target.Id}/access-history");
        var body = await SessionRevocationTestHost.JsonAsync(history);
        Assert.Equal(HttpStatusCode.OK, history.StatusCode);
        var entry = Assert.Single(body.GetProperty("data").EnumerateArray());
        Assert.Equal("Succeeded", entry.GetProperty("outcome").GetString());
    }

    [Fact]
    public async Task Auth_audit_logs_has_no_ttl_index_after_the_revocation_indexes_and_a_trail_row()
    {
        await MongoDbIndexConfigurations.EnsureTokenRevocationIndexesAsync(_host.Database);
        using (var scope = _host.Factory.Services.CreateScope())
        {
            var attemptId = Guid.NewGuid();
            await scope.ServiceProvider.GetRequiredService<ISessionAccessAuditWriter>().WriteAttemptOnceAsync(
                Features.SessionRevocation.SessionRevocationAuditEvents.UserAttempt(
                    attemptId, Guid.NewGuid(), null, Guid.NewGuid(), "deactivated", "SetUserActiveStatusCommand"),
                CancellationToken.None);
        }

        var indexes = await (await _host.AuditRows.Indexes.ListAsync()).ToListAsync();

        Assert.NotEmpty(indexes);
        Assert.DoesNotContain(indexes, i => i.Contains("expireAfterSeconds"));
    }
}

/// <summary>
/// MOD-0360-FU02 AC-50 (source half) — the <c>authAuditLogs</c> index block of MongoDbIndexConfigurations (the <c>auditCol</c>
/// block) declares no <c>ExpireAfter</c>. The only guard of "a TTL is added to authAuditLogs": the real-Mongo test cannot build
/// the full platform schema (the test-side schema build is forbidden), so it never runs that block.
/// </summary>
public sealed class AuthAuditLogsHasNoTtlTests
{
    [Fact]
    public void The_auth_audit_logs_index_block_declares_no_expiry()
    {
        var source = File.ReadAllText(Path.Combine(RepoRoot(),
            "services/Diten.AuthService/src/Diten.AuthService.Persistence/Configurations/MongoDbIndexConfigurations.cs")).Replace("\r\n", "\n");
        var start = source.IndexOf("var auditCol = database.GetCollection<AuthAuditLog>(\"authAuditLogs\");", StringComparison.Ordinal);
        Assert.True(start >= 0, "the authAuditLogs index block was not found");
        var end = source.IndexOf("\n        });\n", start, StringComparison.Ordinal);
        Assert.True(end > start, "the end of the authAuditLogs index block was not found");

        var block = source[start..end];

        Assert.Contains("CreateManyAsync", block, StringComparison.Ordinal);
        Assert.DoesNotContain("ExpireAfter", block, StringComparison.Ordinal);
    }

    private static string RepoRoot()
    {
        for (var current = new DirectoryInfo(AppContext.BaseDirectory); current is not null; current = current.Parent)
        {
            if (File.Exists(Path.Combine(current.FullName, "AGENTS.md"))) return current.FullName;
        }

        throw new InvalidOperationException("Repo root not found.");
    }
}
