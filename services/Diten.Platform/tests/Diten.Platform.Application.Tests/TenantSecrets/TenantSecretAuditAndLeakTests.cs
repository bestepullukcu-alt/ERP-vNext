using System.Collections.Concurrent;
using System.Reflection;
using System.Text;
using System.Text.Json;
using Diten.Platform.Application.Contracts.Audit;
using Diten.Platform.Application.Features.TenantSecrets;
using Diten.Platform.Application.Features.TenantSecrets.Commands;
using Diten.Platform.Application.Features.TenantSecrets.Ports;
using Diten.Platform.Application.Tests.Persistence;
using Diten.Platform.Domain.Entities.TenantSecrets;
using Diten.Platform.Domain.Enums;
using Diten.Platform.Domain.Repositories;
using Diten.Platform.Infrastructure.Persistence.Schema;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using Host = Diten.Platform.Application.Tests.TenantSecrets.TenantSecretHttpHost;
using Http = Diten.Platform.Application.Tests.TenantSecrets.TenantSecretsInternalHttpMongoTests;

namespace Diten.Platform.Application.Tests.TenantSecrets;

/// <summary>Every log line of a host, with the exception text (the leak scan reads all of it).</summary>
internal sealed class TenantSecretLogs : ILoggerProvider
{
    public ConcurrentQueue<(string Category, LogLevel Level, string Text)> Entries { get; } = new();

    public ILogger CreateLogger(string categoryName) => new Logger(this, categoryName);

    public void Dispose() { }

    private sealed class Logger(TenantSecretLogs owner, string category) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) =>
            owner.Entries.Enqueue((category, logLevel, formatter(state, exception) + "\n" + exception + "\n" + state));
    }
}

/// <summary>MOD-0012-FU01 AC-2 — what is stored: no plaintext in the raw document, distinct nonces, an envelope the production cipher opens.</summary>
[Collection(DisposableMongoReplicaSetCollection.Name)]
[Trait("Category", "Mongo")]
public sealed class TenantSecretCipherMongoTests : IClassFixture<ReplicaSetClassFixture>
{
    private readonly DisposableMongoReplicaSet _mongo;

    public TenantSecretCipherMongoTests(ReplicaSetClassFixture replicaSet) => _mongo = replicaSet.Mongo;

    [Fact]
    public async Task StoredDocument_HasNoPlaintext_AndDistinctNonces()
    {
        await using var host = await Host.StartAsync(_mongo, "diten_tenant_secret_cipher");
        var value = Http.Sentinel();

        var first = await host.WriteAsync(Http.A, Http.UserA, Http.Body(scopeRef: "channel-01", value: value));
        var second = await host.WriteAsync(Http.A, Http.UserA, Http.Body(scopeRef: "channel-02", value: value));

        Assert.Equal((201, 201), (first.Status, second.Status));
        var raw = await host.Raw(PlatformCollections.TenantSecrets).Find(FilterDefinition<BsonDocument>.Empty).ToListAsync();
        Assert.Equal(2, raw.Count);
        foreach (var document in raw)
        {
            TenantSecretLeakScanTests.AssertAbsent(value, document.ToBson(), "platform_tenant_secrets document");
            Assert.Equal(BsonType.Binary, document["Cipher"]["Ciphertext"].BsonType);
        }

        var x = await host.Secrets.Find(s => s.Id == first.VaultRef).SingleAsync();
        var y = await host.Secrets.Find(s => s.Id == second.VaultRef).SingleAsync();
        Assert.NotEqual(x.Cipher!.ValueNonce, y.Cipher!.ValueNonce);
        Assert.NotEqual(x.Cipher.DekNonce, y.Cipher.DekNonce);
        Assert.NotEqual(x.Cipher.ValueNonce, x.Cipher.DekNonce);
        Assert.NotEqual(x.Cipher.Ciphertext, y.Cipher.Ciphertext);
        Assert.NotEqual(x.Cipher.WrappedDek, y.Cipher.WrappedDek);
        Assert.Equal((Host.KekIdA, "A256GCM-ENV-1"), (x.Cipher.KekId, x.Cipher.Alg));
        Assert.Equal(Encoding.UTF8.GetByteCount(value), x.Cipher.Ciphertext.Length);

        // What is stored is a real envelope: the production cipher opens it to the value that was written.
        var cipher = host.Services.GetRequiredService<ITenantSecretCipher>();
        using var opened = cipher.Open(
            new TenantSecretSealContext(x.Id, x.TenantId, x.LegalEntityId, x.OwnerModule, x.ScopeRef, x.Name, x.SecretVersion), x.Cipher);
        Assert.Equal(value, Encoding.UTF8.GetString(opened.Span));
    }
}

/// <summary>
/// MOD-0012-FU01 AC-10 — the audit record is in the business transaction (trail <c>platform-islem-ici</c>): one
/// <c>audit_outbox</c> row per write / rotation / revocation, delivered to <c>audit_events</c> by the production
/// <c>AuditOutboxProcessor</c>; and when the record cannot be written the command fails 503 and nothing changes.
/// </summary>
[Collection(DisposableMongoReplicaSetCollection.Name)]
[Trait("Category", "Mongo")]
public sealed class TenantSecretAuditDeliveryMongoTests : IClassFixture<ReplicaSetClassFixture>
{
    private readonly DisposableMongoReplicaSet _mongo;

    public TenantSecretAuditDeliveryMongoTests(ReplicaSetClassFixture replicaSet) => _mongo = replicaSet.Mongo;

    [Fact]
    public async Task WriteRotateRevoke_OneRowInTransaction_FailClosed()
    {
        await using var host = await Host.StartAsync(_mongo, "diten_tenant_secret_audit");
        var value = Http.Sentinel();

        var written = await host.WriteAsync(Http.A, Http.UserA, Http.Body(name: "InboundSigningSecret", value: value));
        Assert.Equal(1, await host.CountAsync("audit_outbox"));
        var rotated = await host.RotateAsync(Http.A, Http.UserA, written.VaultRef, Host.RotateBody(Http.Sentinel(), 1, 24));
        Assert.Equal(2, await host.CountAsync("audit_outbox"));
        var revoked = await host.RevokeAsync(Http.A, Http.UserA, written.VaultRef, 2);
        Assert.Equal((201, 200, 200), (written.Status, rotated.Status, revoked.Status));
        Assert.Equal(3, await host.CountAsync("audit_outbox"));

        var events = await host.DeliveredAuditEventsAsync();
        Assert.Equal(3, events.Count);
        foreach (var audit in events)
        {
            foreach (var state in new[] { audit.BeforeState, audit.AfterState })
            {
                if (state is not null)
                {
                    Assert.DoesNotContain(state.Values, v => v?.ToString() == "[REDACTED]");   // nothing the record needs is masked
                }
            }
        }

        Assert.All(events, audit =>
        {
            Assert.Equal((Http.A, (Guid?)Http.A), (audit.TenantId, audit.TargetTenantId));
            Assert.Equal(AuditActorType.TenantUser, audit.ActorType);          // the delegated user, not the service
            Assert.Equal(Http.UserA, audit.ActorId);
            Assert.Equal(AuditOutcome.Succeeded, audit.Outcome);
            Assert.Equal(AuditCategory.Security, audit.Category);
            Assert.Equal(TenantSecretAuditIntent.EntityType, audit.EntityType);
            Assert.Equal(Guid.Parse(written.VaultRef), audit.EntityId);
            Assert.Equal(TenantSecretAuditIntent.SourceModule, audit.SourceModule);
            Assert.Equal(Host.ConsumerService, audit.Metadata["CallerService"]?.ToString());
            Assert.Equal(Host.ConsumerModule, audit.Metadata["OwnerModule"]?.ToString());
            Assert.Equal(Host.Client.ToString("D"), audit.Metadata["ClientId"]?.ToString());
        });

        var write = Assert.Single(events, e => e.RequestType == TenantSecretAuditIntent.WriteRequestType);
        Assert.Equal(TenantSecretAuditIntent.WrittenEventName, write.Metadata["EventName"]?.ToString());
        Assert.Equal(AuditOperation.Create, write.Operation);
        Assert.Null(write.BeforeState);
        Assert.Equal(
            new[] { "ExpiresAt", "KekId", "LegalEntityId", "Name", "OwnerModule", "ScopeRef", "Version" },
            write.AfterState!.Keys.Order(StringComparer.Ordinal));
        Assert.Equal(("InboundSigningSecret", "channel-01", Host.KekIdA),
            (write.AfterState["Name"]?.ToString(), write.AfterState["ScopeRef"]?.ToString(), write.AfterState["KekId"]?.ToString()));
        Assert.Equal(1, Convert.ToInt32(write.AfterState["Version"]));

        var rotate = Assert.Single(events, e => e.RequestType == TenantSecretAuditIntent.RotateRequestType);
        Assert.Equal(TenantSecretAuditIntent.RotatedEventName, rotate.Metadata["EventName"]?.ToString());
        Assert.Equal(AuditOperation.Update, rotate.Operation);
        Assert.Equal(new[] { "ExpiresAt", "PreviousValidUntil", "SetAt", "Version" }, rotate.AfterState!.Keys.Order(StringComparer.Ordinal));
        Assert.Equal((1, 2), (Convert.ToInt32(rotate.BeforeState!["Version"]), Convert.ToInt32(rotate.AfterState["Version"])));
        Assert.Null(rotate.BeforeState["PreviousValidUntil"]);
        Assert.NotNull(rotate.AfterState["PreviousValidUntil"]);

        var revoke = Assert.Single(events, e => e.RequestType == TenantSecretAuditIntent.RevokeRequestType);
        Assert.Equal(TenantSecretAuditIntent.RevokedEventName, revoke.Metadata["EventName"]?.ToString());
        Assert.Equal(("Active", "Revoked"), (revoke.BeforeState!["State"]?.ToString(), revoke.AfterState!["State"]?.ToString()));
        Assert.Equal("revoked by the integration test", revoke.Metadata["RevokeReason"]?.ToString());

        // A second pass of the processor delivers nothing twice.
        Assert.Equal(3, (await host.DeliveredAuditEventsAsync()).Count);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task When_the_record_cannot_be_written_the_command_fails_503_and_nothing_changes(bool storeThrows)
    {
        await using var healthy = await Host.StartAsync(_mongo, "diten_tenant_secret_audit_closed");
        var existing = await healthy.WriteAsync(Http.A, Http.UserA, Http.Body(scopeRef: "existing"));
        var before = await healthy.Raw(PlatformCollections.TenantSecrets).Find(FilterDefinition<BsonDocument>.Empty).SingleAsync();
        await using var broken = await Host.StartOnAsync(_mongo.Client, healthy.Database, new TenantSecretHostOptions
        {
            ConfigureServices = services =>
            {
                services.RemoveAll<ITransactionalAuditOutboxStore>();
                services.AddScoped<ITransactionalAuditOutboxStore>(_ => new FailingStore(storeThrows));
            }
        });

        var write = await broken.WriteAsync(Http.A, Http.UserA, Http.Body(scopeRef: "never-written"));
        var rotate = await broken.RotateAsync(Http.A, Http.UserA, existing.VaultRef, Host.RotateBody(Http.Sentinel(), 1));
        var revoke = await broken.RevokeAsync(Http.A, Http.UserA, existing.VaultRef, 1);

        Assert.All(new[] { write, rotate, revoke }, answer =>
            Assert.Equal((503, TenantSecretErrorCodes.AuditUnavailable), (answer.Status, answer.Reason)));
        Assert.Equal(before, await healthy.Raw(PlatformCollections.TenantSecrets).Find(FilterDefinition<BsonDocument>.Empty).SingleAsync());
        Assert.Equal(1, await healthy.CountAsync(PlatformCollections.TenantSecretCommandRequests));   // only the healthy write's row
        Assert.Equal(1, await healthy.CountAsync("audit_outbox"));
    }

    private sealed class FailingStore(bool throws) : ITransactionalAuditOutboxStore
    {
        public Task<bool> TryInsertAsync(IPlatformTransactionSession session, AuditOutboxWriteRequest request, CancellationToken ct = default) =>
            throws ? throw new InvalidOperationException("audit outbox is down (test)") : Task.FromResult(false);
    }
}

/// <summary>
/// MOD-0012-FU01 AC-11 — the write path leaks the value nowhere. A random 48-character sentinel goes through a write, a
/// rotation, a revocation and the error paths (400 — also with the value pasted into a meta field —, 409, 422, an injected 500); afterwards it is searched — as UTF-8 and in
/// its base64 forms — in every HTTP answer, every log line of every level (with exception text), and the raw BSON of every
/// document of every collection (<c>audit_outbox</c>, <c>audit_events</c> and the idempotency store among them).
/// </summary>
[Collection(DisposableMongoReplicaSetCollection.Name)]
[Trait("Category", "Mongo")]
public sealed class TenantSecretLeakScanTests : IClassFixture<ReplicaSetClassFixture>
{
    private readonly DisposableMongoReplicaSet _mongo;

    public TenantSecretLeakScanTests(ReplicaSetClassFixture replicaSet) => _mongo = replicaSet.Mongo;

    /// <summary>The sentinel as UTF-8 and as base64 at each of the three byte alignments (the stable inner part).</summary>
    internal static IEnumerable<(string Form, byte[] Needle)> Needles(string sentinel)
    {
        var utf8 = Encoding.UTF8.GetBytes(sentinel);
        yield return ("utf-8", utf8);
        for (var offset = 0; offset < 3; offset++)
        {
            var encoded = Convert.ToBase64String(new byte[offset].Concat(utf8).ToArray());
            var inner = encoded[(offset == 0 ? 0 : 4)..(encoded.Length - 4)];
            yield return ($"base64+{offset}", Encoding.ASCII.GetBytes(inner));
        }
    }

    internal static void AssertAbsent(string sentinel, byte[] haystack, string where)
    {
        foreach (var (form, needle) in Needles(sentinel))
        {
            Assert.True(haystack.AsSpan().IndexOf(needle) < 0, $"The sentinel ({form}) was found in {where}.");
        }
    }

    [Fact]
    public void The_scan_finds_a_planted_sentinel_in_each_form()
    {
        var sentinel = Http.Sentinel();
        var utf8 = Encoding.UTF8.GetBytes("…" + sentinel + "…");
        var base64 = Encoding.ASCII.GetBytes(Convert.ToBase64String(Encoding.UTF8.GetBytes("ab" + sentinel + "cd")));

        Assert.Throws<Xunit.Sdk.TrueException>(() => AssertAbsent(sentinel, utf8, "control"));
        Assert.Throws<Xunit.Sdk.TrueException>(() => AssertAbsent(sentinel, base64, "control"));
        AssertAbsent(sentinel, Encoding.UTF8.GetBytes(Http.Sentinel()), "control");
    }

    [Fact]
    public async Task WritePath_SentinelAbsentEverywhere()
    {
        var sentinel = Http.Sentinel();
        Assert.Equal(48, sentinel.Length);
        await using var host = await Host.StartAsync(_mongo, "diten_tenant_secret_leak");
        await using var failing = await Host.StartOnAsync(_mongo.Client, host.Database, new TenantSecretHostOptions
        {
            ConfigureServices = services =>
            {
                services.RemoveAll<ITenantSecretCipher>();
                services.AddSingleton<ITenantSecretCipher, ThrowingCipher>();
            }
        });

        var written = await host.WriteAsync(Http.A, Http.UserA, Http.Body(name: "InboundSigningSecret", value: sentinel));
        var statuses = new List<int>
        {
            written.Status,
            (await host.WriteAsync(Http.A, Http.UserA, Http.Body(name: "InboundSigningSecret", value: sentinel))).Status,               // 409
            (await host.WriteAsync(Http.A, Http.UserA, Host.WriteBody(Http.LegalEntity, "bad scope!", "ApiKey", sentinel))).Status,      // 400
            (await host.WriteAsync(Http.A, Http.UserA, Host.WriteBody(Http.LegalEntity, sentinel + "!", "ApiKey", sentinel))).Status,   // 400, the value pasted into scopeRef too
            (await host.WriteAsync(Http.A, Http.UserA, Http.Body(name: "SftpPassword", value: sentinel))).Status,                        // 422
            (await host.WriteAsync(Http.A, Http.UserA, "{\"scopeRef\":\"c\",\"name\":\"ApiKey\",\"value\":\"" + sentinel)).Status,          // 400, broken JSON
            (await host.WriteAsync(Http.B, Http.UserB, Http.Body(value: sentinel), serviceToken: Host.ServiceToken(Http.B, Guid.NewGuid()))).Status, // 403
            (await host.RotateAsync(Http.A, Http.UserA, written.VaultRef, Host.RotateBody(sentinel, 9))).Status,                          // 409
            (await host.RotateAsync(Http.A, Http.UserA, written.VaultRef, Host.RotateBody(sentinel, 1, 99))).Status,                      // 400
            (await host.RotateAsync(Http.A, Http.UserA, written.VaultRef, Host.RotateBody(sentinel, 1, 24))).Status,                      // 200 (previous kept)
            (await failing.WriteAsync(Http.A, Http.UserA, Http.Body(scopeRef: "boom", value: sentinel))).Status,                          // 500 injected
            (await failing.RotateAsync(Http.A, Http.UserA, written.VaultRef, Host.RotateBody(sentinel, 2))).Status,                        // 500 injected
            (await host.RevokeAsync(Http.A, Http.UserA, written.VaultRef, 2)).Status,                                                     // 200
            (await host.MetadataAsync(Http.A, written.VaultRef)).Status
        };
        Assert.Equal(new[] { 201, 409, 400, 400, 422, 400, 403, 409, 400, 200, 500, 500, 200, 200 }, statuses);
        await host.DeliveredAuditEventsAsync();   // audit_outbox → audit_events, so both are in the dump

        foreach (var response in host.Responses.Concat(failing.Responses))
        {
            AssertAbsent(sentinel, Encoding.UTF8.GetBytes(response), "an HTTP answer");
        }

        var logs = host.Logs.Entries.Concat(failing.Logs.Entries).ToArray();
        Assert.Contains(logs, entry => entry.Text.Contains("WriteTenantSecretCommand", StringComparison.Ordinal));   // the pipeline did log
        Assert.Contains(logs, entry => entry.Level >= LogLevel.Error);                                               // the injected failure was logged
        foreach (var entry in logs)
        {
            AssertAbsent(sentinel, Encoding.UTF8.GetBytes(entry.Text), $"a log line ({entry.Level}, {entry.Category})");
        }

        var collections = await (await host.Database.ListCollectionNamesAsync()).ToListAsync();
        Assert.Contains("audit_outbox", collections);
        Assert.Contains("audit_events", collections);
        Assert.Contains(PlatformCollections.TenantSecretCommandRequests, collections);
        AssertAbsent(sentinel, await host.DumpAsync(), "the raw dump of every collection");
    }

    /// <summary>
    /// MOD-0012-FU01 AC-18 — the read path leaks the value nowhere but into the 200 body of resolve. Two sentinels (the
    /// current value and, through a verification grace window, the previous one) are resolved (200, <c>Use</c> and
    /// <c>Verify</c>) and run through resolve's error paths (400 — with the value pasted into the body —, 403, 404, 409, a real
    /// 500 / 503 from the cipher and an injected 500); afterwards they are searched — UTF-8 and base64 — in every error
    /// answer, every log line of every level, every <see cref="System.Diagnostics.Activity"/> of every source (tags, events,
    /// baggage, names) and the raw dump of every collection. A resolve writes NO audit record (owner decision Q-8).
    /// </summary>
    [Fact]
    public async Task ReadPath_SentinelAbsentFromLogsSpansAudit()
    {
        var previous = Http.Sentinel();
        var sentinel = Http.Sentinel();
        Assert.Equal(48, sentinel.Length);
        using var spans = new TenantSecretActivityCapture();
        await using var host = await Host.StartAsync(_mongo, "diten_tenant_secret_read_leak");
        await using var failing = await Host.StartOnAsync(_mongo.Client, host.Database, new TenantSecretHostOptions
        {
            ConfigureServices = services =>
            {
                services.RemoveAll<ITenantSecretCipher>();
                services.AddSingleton<ITenantSecretCipher, ThrowingCipher>();
            }
        });
        await using var otherKeyBytes = await Host.StartOnAsync(_mongo.Client, host.Database, new TenantSecretHostOptions
        {
            KekCurrentId = Host.KekIdA,
            KekCurrent = Host.TestOnlyKekB
        });
        await using var kekGone = await Host.StartOnAsync(_mongo.Client, host.Database, new TenantSecretHostOptions
        {
            KekCurrentId = Host.KekIdB,
            KekCurrent = Host.TestOnlyKekB
        });
        var hosts = new[] { host, failing, otherKeyBytes, kekGone };

        var written = await host.WriteAsync(Http.A, Http.UserA, Http.Body(name: "InboundSigningSecret", value: previous));
        Assert.Equal(200, (await host.RotateAsync(Http.A, Http.UserA, written.VaultRef, Host.RotateBody(sentinel, 1, 24))).Status);
        var recordsBefore = await host.CountAsync("audit_outbox");
        Assert.Equal(2, recordsBefore);

        var use = await host.ResolveAsync(Http.A, written.VaultRef);
        var verify = await host.ResolveAsync(Http.A, written.VaultRef, Host.UseBody("Verify"));
        var errors = new List<TenantSecretAnswer>
        {
            await host.ResolveAsync(Http.A, Guid.NewGuid().ToString("D")),                                                   // 404
            await host.ResolveAsync(Http.B, written.VaultRef),                                                               // 404
            await host.ResolveAsync(Http.A, written.VaultRef, "{\"use\":\"" + sentinel + "\"}"),                             // 400, the value pasted into the body
            await host.ResolveAsync(Http.A, written.VaultRef, "{\"" + previous + "\":1"),                                    // 400, broken JSON
            await host.ResolveAsync(Http.A, written.VaultRef, serviceToken: Host.ServiceToken(Http.A, Guid.NewGuid())),      // 403
            await host.SendAsync(HttpMethod.Post, $"{Host.BasePath}/{written.VaultRef}/resolve", null),                      // 401
            await otherKeyBytes.ResolveAsync(Http.A, written.VaultRef, Host.UseBody("Verify")),                              // 500, the tag does not verify
            await kekGone.ResolveAsync(Http.A, written.VaultRef),                                                            // 503
            await failing.ResolveAsync(Http.A, written.VaultRef, Host.UseBody("Verify"))                                     // 500 injected
        };
        Assert.Equal(recordsBefore, await host.CountAsync("audit_outbox"));                                                  // Q-8: reading records nothing
        Assert.Equal(200, (await host.RevokeAsync(Http.A, Http.UserA, written.VaultRef, 2)).Status);
        errors.Add(await host.ResolveAsync(Http.A, written.VaultRef, Host.UseBody("Verify")));                               // 409
        Assert.Equal(recordsBefore + 1, await host.CountAsync("audit_outbox"));                                              // only the revocation's own record

        // Control: the value DID travel — both sentinels were in the 200 answers, so the scans below are not vacuous.
        Assert.Equal((200, sentinel), (use.Status, use.Value));
        Assert.Equal((200, sentinel, previous), (verify.Status, verify.Value, verify.Data!.Value.GetProperty("previous").GetProperty("value").GetString()));
        Assert.Equal(new[] { 404, 404, 400, 400, 403, 401, 500, 503, 500, 409 }, errors.Select(answer => answer.Status));

        void Scan(byte[] haystack, string where)
        {
            AssertAbsent(sentinel, haystack, where);
            AssertAbsent(previous, haystack, where);
        }

        foreach (var answer in errors)
        {
            Scan(Encoding.UTF8.GetBytes(answer.Printed), $"a {answer.Status} answer");
        }

        var logs = hosts.SelectMany(h => h.Logs.Entries).ToArray();
        Assert.Contains(logs, entry => entry.Text.Contains("ResolveTenantSecretQuery", StringComparison.Ordinal));           // the pipeline did log
        Assert.Contains(logs, entry => entry.Level >= LogLevel.Error && entry.Text.Contains("the cipher failed (test)", StringComparison.Ordinal));
        Assert.Contains(logs, entry => entry.Level >= LogLevel.Error && entry.Text.Contains("failed its integrity check", StringComparison.Ordinal));
        foreach (var entry in logs)
        {
            Scan(Encoding.UTF8.GetBytes(entry.Text), $"a log line ({entry.Level}, {entry.Category})");
        }

        var activities = spans.Activities.ToArray();
        var requestSpans = activities.Count(activity => activity.OperationName == "Microsoft.AspNetCore.Hosting.HttpRequestIn");
        Assert.True(requestSpans >= 12, $"only {requestSpans} of {activities.Length} activities are HTTP requests");   // every resolve above made a span
        foreach (var activity in activities)
        {
            Scan(Encoding.UTF8.GetBytes(TenantSecretActivityCapture.Print(activity)), $"activity {activity.Source.Name} / {activity.OperationName}");
        }

        await host.DeliveredAuditEventsAsync();   // audit_outbox → audit_events, so both are in the dump
        var collections = await (await host.Database.ListCollectionNamesAsync()).ToListAsync();
        Assert.Contains("audit_outbox", collections);
        Assert.Contains("audit_events", collections);
        Scan(await host.DumpAsync(), "the raw dump of every collection");
        Assert.Equal(3, (await host.DeliveredAuditEventsAsync()).Count);                                                     // written, rotated, revoked
    }

    /// <summary>An injected failure after the value has reached the handler.</summary>
    private sealed class ThrowingCipher : ITenantSecretCipher
    {
        public TenantSecretCipherEnvelope Seal(TenantSecretSealContext context, SensitiveSecretValue value) =>
            throw new TimeoutException("the cipher failed (test)");

        public SensitiveSecretValue Open(TenantSecretSealContext context, TenantSecretCipherEnvelope envelope) =>
            throw new TimeoutException("the cipher failed (test)");

        public TenantSecretValueMac ComputeValueMac(Guid tenantId, string? kekId, SensitiveSecretValue value) =>
            new(Host.KekIdA, "00");
    }
}

/// <summary>MOD-0012-FU01 AC-11 / AC-15 — the shapes: nothing that carries the value prints or serialises it; no DTO carries a value or an envelope.</summary>
public sealed class TenantSecretDtoShapeTests
{
    private static readonly TenantSecretCaller Caller = new(
        Http.A,
        new TenantSecretConsumer("MOD-0179", "Diten.Inventory", Host.Client, new HashSet<string> { "ApiKey" },
            TenantSecretLegalEntityRule.Required, new HashSet<string>()),
        Http.UserA);

    [Fact]
    public void NoDtoCarriesValueOrEnvelope()
    {
        var forbiddenTypes = new[] { typeof(byte[]), typeof(SensitiveSecretValue), typeof(TenantSecretCipherEnvelope), typeof(ReadOnlyMemory<byte>) };
        var forbiddenNames = new[] { "Value", "Cipher", "Ciphertext", "PreviousCipher", "WrappedDek", "Secret", "Plaintext" };
        var dtos = typeof(TenantSecretMetadataDto).Assembly.GetTypes()
            .Where(type => type.Namespace == typeof(TenantSecretMetadataDto).Namespace
                && (type.Name.EndsWith("Dto", StringComparison.Ordinal) || type.Name.EndsWith("Result", StringComparison.Ordinal)))
            .ToArray();

        Assert.Equal(
            new[]
            {
                nameof(TenantSecretMetadataDto), nameof(TenantSecretResolvePreviousResult), nameof(TenantSecretResolveResult),
                nameof(TenantSecretRevokeResult), nameof(TenantSecretWriteResult)
            },
            dtos.Select(type => type.Name).Order(StringComparer.Ordinal));

        // DL-2 — the resolve answer and its previous-value part are the ONE exception, BY NAME (pack AC-15 "resolve cevabı
        // dışında"). Every other DTO: no forbidden type, no forbidden name — exactly as before.
        var valueCarriers = new[] { typeof(TenantSecretResolveResult), typeof(TenantSecretResolvePreviousResult) };
        var others = dtos.Except(valueCarriers).ToArray();
        Assert.Equal(3, others.Length);
        foreach (var property in others.SelectMany(type => type.GetProperties(BindingFlags.Public | BindingFlags.Instance)))
        {
            Assert.DoesNotContain(property.PropertyType, forbiddenTypes);
            Assert.DoesNotContain(property.Name, forbiddenNames, StringComparer.OrdinalIgnoreCase);
            Assert.DoesNotContain(property.PropertyType, valueCarriers);          // nor a value carrier nested in another DTO
        }

        Assert.Equal(
            new[] { "ExpiresAt", "Name", "SecretVersion", "SetAt", "SetBy", "State", "VaultRef" },
            typeof(TenantSecretMetadataDto).GetProperties().Select(property => property.Name).Order(StringComparer.Ordinal));

        // The exception is pinned to its exact members and types: a value as text, never bytes or an envelope.
        Assert.Equal(
            new[] { "ExpiresAt:DateTime?", "Previous:TenantSecretResolvePreviousResult", "SecretVersion:Int32", "Value:String" },
            Shape(typeof(TenantSecretResolveResult)));
        Assert.Equal(
            new[] { "SecretVersion:Int32", "ValidUntil:DateTime", "Value:String" },
            Shape(typeof(TenantSecretResolvePreviousResult)));
        foreach (var property in valueCarriers.SelectMany(type => type.GetProperties(BindingFlags.Public | BindingFlags.Instance)))
        {
            Assert.DoesNotContain(property.PropertyType, forbiddenTypes);
        }
    }

    private static string[] Shape(Type type) =>
        type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Select(property => property.Name + ":" + (Nullable.GetUnderlyingType(property.PropertyType) is { } inner
                ? inner.Name + "?"
                : property.PropertyType.Name))
            .Order(StringComparer.Ordinal)
            .ToArray();

    [Fact]
    public void The_resolve_answer_prints_REDACTED_and_writes_previous_only_when_it_is_there()
    {
        var sentinel = Http.Sentinel();
        var previousSentinel = Http.Sentinel();
        var plain = new TenantSecretResolveResult(sentinel, 2, null);
        var withPrevious = plain with { Previous = new TenantSecretResolvePreviousResult(previousSentinel, 1, DateTime.UtcNow) };

        foreach (var printed in new[] { plain.ToString(), withPrevious.ToString(), $"{withPrevious}", withPrevious.Previous!.ToString() })
        {
            Assert.DoesNotContain(sentinel, printed);
            Assert.DoesNotContain(previousSentinel, printed);
            Assert.Contains("Value = " + SensitiveSecretValue.Redacted, printed);
        }

        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        using var plainJson = JsonDocument.Parse(JsonSerializer.Serialize(plain, options));
        using var previousJson = JsonDocument.Parse(JsonSerializer.Serialize(withPrevious, options));
        Assert.Equal(new[] { "expiresAt", "secretVersion", "value" }, plainJson.RootElement.EnumerateObject().Select(m => m.Name).Order(StringComparer.Ordinal));
        Assert.Equal(
            new[] { "expiresAt", "previous", "secretVersion", "value" },
            previousJson.RootElement.EnumerateObject().Select(m => m.Name).Order(StringComparer.Ordinal));
        Assert.Equal(sentinel, plainJson.RootElement.GetProperty("value").GetString());
    }

    [Fact]
    public void A_secret_value_prints_REDACTED_and_cannot_be_serialised()
    {
        var sentinel = Http.Sentinel();
        using var value = SensitiveSecretValue.FromUtf8(sentinel);

        Assert.Equal("[REDACTED]", value.ToString());
        Assert.Equal("[REDACTED]", $"{value}");
        Assert.Throws<NotSupportedException>(() => JsonSerializer.Serialize(value));
        Assert.Throws<NotSupportedException>(() => JsonSerializer.Serialize(new { nested = value }));
        Assert.Equal(Encoding.UTF8.GetByteCount(sentinel), value.Length);
    }

    [Fact]
    public void The_command_records_do_not_print_the_value_member_at_all()
    {
        var sentinel = Http.Sentinel();
        using var value = SensitiveSecretValue.FromUtf8(sentinel);
        var write = new WriteTenantSecretCommand(Caller, "idem-12345678", Http.LegalEntity, "channel-01", "ApiKey", value, null);
        var rotate = new RotateTenantSecretCommand(Caller, "idem-12345678", Guid.NewGuid().ToString("D"), value, 1, null, 0);

        foreach (var printed in new[] { write.ToString(), rotate.ToString(), $"{write}", $"{rotate}" })
        {
            Assert.DoesNotContain(sentinel, printed);
            Assert.DoesNotContain("Value", printed);                // the member is masked out of PrintMembers…
            Assert.DoesNotContain(SensitiveSecretValue.Redacted, printed);   // …so not even its redaction is printed
        }

        Assert.Contains("ScopeRef = channel-01", write.ToString());
        Assert.Throws<NotSupportedException>(() => JsonSerializer.Serialize(write));
        Assert.Throws<NotSupportedException>(() => JsonSerializer.Serialize(rotate));
    }

    [Fact]
    public void The_field_rule_messages_never_use_the_value_placeholder()
    {
        var validators = Path.Combine(RepoPaths.Root(), "services", "Diten.Platform", "src", "Diten.Platform.Application",
            "Features", "TenantSecrets", "Validators");
        var files = Directory.GetFiles(validators, "*.cs");

        Assert.Equal(3, files.Length);
        Assert.All(files, file => Assert.DoesNotContain("{PropertyValue}", File.ReadAllText(file)));
    }
}
