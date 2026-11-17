using System.Text;
using Diten.Platform.API.Controllers.Internal;
using Diten.Platform.API.Security;
using Diten.Platform.Application.Features.TenantSecrets;
using Diten.Platform.Application.Tests.Persistence;
using Diten.Platform.Domain.Entities.TenantSecrets;
using Diten.Platform.Infrastructure.Persistence.Schema;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using Host = Diten.Platform.Application.Tests.TenantSecrets.TenantSecretHttpHost;
using Http = Diten.Platform.Application.Tests.TenantSecrets.TenantSecretsInternalHttpMongoTests;

namespace Diten.Platform.Application.Tests.TenantSecrets;

/// <summary>
/// MOD-0012-FU01 DL-2 over real HTTP and a real replica set — <c>POST …/{vaultRef}/resolve</c>: the shipped controller,
/// gate, MediatR pipeline, handler, repository and <c>AesGcmTenantSecretCipher</c> (AC-16, AC-17; the resolve legs of
/// AC-3 (b) / (d), AC-7, AC-9; the 401 body; the read side of the verification grace window; the counter). What the tests
/// do to Mongo directly (tampering a field, transplanting an envelope, seeding a foreign owner) is set-up only.
/// </summary>
[Collection(DisposableMongoReplicaSetCollection.Name)]
[Trait("Category", "Mongo")]
public sealed class TenantSecretsResolveHttpMongoTests : IClassFixture<ReplicaSetClassFixture>
{
    private static readonly Guid A = Http.A;
    private static readonly Guid B = Http.B;
    private static readonly Guid UserA = Http.UserA;

    private readonly DisposableMongoReplicaSet _mongo;

    public TenantSecretsResolveHttpMongoTests(ReplicaSetClassFixture replicaSet) => _mongo = replicaSet.Mongo;

    private Task<Host> HostAsync(TenantSecretHostOptions? options = null) => Host.StartAsync(_mongo, "diten_tenant_secret_resolve", options);

    private static string Sentinel() => Http.Sentinel();

    private static void AssertNoValue(TenantSecretAnswer answer, params string[] values)
    {
        Assert.True(answer.Data is null || answer.DataMembers.Length == 0, $"a {answer.Status} answer carries data: {answer.Raw}");
        foreach (var value in values)
        {
            TenantSecretLeakScanTests.AssertAbsent(value, Encoding.UTF8.GetBytes(answer.Printed), $"a {answer.Status} answer");
        }
    }

    // ── AC-16 ───────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Resolve_ReturnsExactBytes_NoStore()
    {
        await using var host = await HostAsync();
        var pem = "-----BEGIN PRIVATE KEY-----\r\n" + Sentinel() + "\n  " + Sentinel() + "\t\r\n-----END PRIVATE KEY-----\n\n";
        var multiByte = "  ş ğ İ € 😀 \"quoted\" <tag> & \\ / + =  " + Sentinel() + " ";
        var largest = new string('k', 16384 - 4) + "€k";                       // exactly 16384 bytes, the last ones multi-byte
        Assert.Equal(16384, Encoding.UTF8.GetByteCount(largest));
        var values = new[] { Sentinel(), pem, multiByte, largest };

        for (var i = 0; i < values.Length; i++)
        {
            var written = await host.WriteAsync(A, UserA, Http.Body(scopeRef: $"channel-{i}", value: values[i]));
            Assert.Equal(201, written.Status);

            var resolved = await host.ResolveAsync(A, written.VaultRef);

            Assert.Equal(200, resolved.Status);
            Assert.Equal(new[] { "expiresAt", "secretVersion", "value" }, resolved.DataMembers.Order(StringComparer.Ordinal));
            Assert.Equal(Encoding.UTF8.GetBytes(values[i]), Encoding.UTF8.GetBytes(resolved.Value));   // byte-equal: no trim, no normalisation
            Assert.Equal(1, resolved.SecretVersion);
            Assert.Equal(System.Text.Json.JsonValueKind.Null, resolved.Data!.Value.GetProperty("expiresAt").ValueKind);
            Assert.Equal("no-store", resolved.Headers["Cache-Control"]);
            Assert.DoesNotContain("cipher", resolved.Raw, StringComparison.OrdinalIgnoreCase);
        }

        // expiresAt and the version after a rotation are the stored ones.
        var expiresAt = DateTime.UtcNow.AddDays(30);
        var expiring = await host.WriteAsync(A, UserA, Host.WriteBody(Http.LegalEntity, "channel-exp", "OAuthClientSecret", Sentinel(), expiresAt));
        var newValue = Sentinel();
        Assert.Equal(200, (await host.RotateAsync(A, UserA, expiring.VaultRef, Host.RotateBody(newValue, 1))).Status);
        var stored = await host.Secrets.Find(s => s.Id == expiring.VaultRef).SingleAsync();
        var rotated = await host.ResolveAsync(A, expiring.VaultRef);
        Assert.Equal((200, newValue, 2), (rotated.Status, rotated.Value, rotated.SecretVersion));
        Assert.Equal(System.Text.Json.JsonValueKind.Null, rotated.Data!.Value.GetProperty("expiresAt").ValueKind);   // the rotation gave none
        Assert.Null(stored.ExpiresAt);

        var kept = await host.WriteAsync(A, UserA, Host.WriteBody(Http.LegalEntity, "channel-kept", "OAuthClientSecret", Sentinel(), expiresAt));
        var keptAnswer = await host.ResolveAsync(A, kept.VaultRef);
        var keptStored = await host.Secrets.Find(s => s.Id == kept.VaultRef).SingleAsync();
        Assert.Equal(keptStored.ExpiresAt!.Value, keptAnswer.Data!.Value.GetProperty("expiresAt").GetDateTime().ToUniversalTime());

        // Nothing was written by reading: no audit record beyond the writes' and rotation's own.
        Assert.Equal(values.Length + 3, await host.CountAsync("audit_outbox"));
    }

    [Fact]
    public async Task The_resolve_body_is_optional_and_takes_only_use()
    {
        await using var host = await HostAsync();
        var value = Sentinel();
        var written = await host.WriteAsync(A, UserA, Http.Body(value: value));

        foreach (var body in new string?[] { null, "{}", "{\"use\":\"Use\"}", "{\"use\":\"Verify\"}", "{\"use\":null}", " { \"use\" : \"Use\" } " })
        {
            var answer = await host.ResolveAsync(A, written.VaultRef, body);
            Assert.True(answer.Status == 200 && answer.Value == value, $"body {body ?? "(none)"} → {answer.Status}");
        }

        var refused = new[]
        {
            "{\"use\":\"verify\"}", "{\"use\":\"Other\"}", "{\"use\":1}", "{\"use\":true}", "{\"use\":\"Use\",\"use\":\"Verify\"}",
            "{\"tenantId\":\"" + B + "\"}", "{\"use\":\"Use\",\"vaultRef\":\"x\"}", "[]", "\"Use\"", "not json", " ",
            "{\"use\":\"Use\"}" + new string(' ', InternalTenantSecretsController.MaximumResolveBodyBytes)
        };
        foreach (var body in refused)
        {
            var answer = await host.ResolveAsync(A, written.VaultRef, body);
            Assert.True((answer.Status, answer.Reason) == (400, TenantSecretErrorCodes.ValidationFailed), $"body {body} → {answer.Status}");
            AssertNoValue(answer, value);
            Assert.Equal("no-store", answer.Headers["Cache-Control"]);
        }
    }

    // ── AC-17 ───────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task UnauthorizedReaders_Refused()
    {
        var clock = new MutableClock(DateTimeOffset.UtcNow);
        await using var host = await HostAsync(new TenantSecretHostOptions { TimeProvider = clock });
        var value = Sentinel();
        var written = await host.WriteAsync(A, UserA, Http.Body(value: value));
        var path = $"{Host.BasePath}/{written.VaultRef}/resolve";
        Task<TenantSecretAnswer> Resolve(string? token, string? delegated = null) => host.SendAsync(HttpMethod.Post, path, token, delegated);

        // A person — platform_admin included, also one holding the consumer's permission —, another audience, no token: 401, no body.
        var unauthenticated = new[]
        {
            await Resolve(Host.UserToken(A, UserA, "platform_admin", Host.Permission)),
            await Resolve(Host.UserToken(A, UserA, "platform_admin")),
            await Resolve(Host.ConfiguringUser(A, UserA)),
            await Resolve(Host.ConfiguringUser(A, UserA), Host.ConfiguringUser(A, UserA)),
            await Resolve(Host.ServiceToken(A, audience: TrustedServiceTokenValidationExtensions.WorkflowRequiredAudience)),
            await Resolve(Host.ServiceToken(A, audience: TrustedServiceTokenValidationExtensions.DocumentRepositoryRequiredAudience)),
            await Resolve(null),
            await Resolve(null, Host.ConfiguringUser(A, UserA)),
            await Resolve("not-a-token")
        };
        Assert.All(unauthenticated, answer =>
        {
            Assert.Equal(401, answer.Status);
            Assert.Empty(answer.Body);
            AssertNoValue(answer, value);
        });

        // A valid service token that is not a listed consumer: 403.
        var otherClient = await Resolve(Host.ServiceToken(A, clientId: Guid.NewGuid()));
        var otherService = await Resolve(Host.ServiceToken(A, serviceName: "Diten.MDM"));
        Assert.Equal((403, TenantSecretErrorCodes.ConsumerNotAllowed), (otherClient.Status, otherClient.Reason));
        Assert.Equal((403, TenantSecretErrorCodes.ConsumerNotAllowed), (otherService.Status, otherService.Reason));

        // Another tenant; another consumer module's row in the same tenant (seeded — v1 has one consumer): 404.
        var foreign = await SeedForeignOwnerAsync(host, written.VaultRef);
        var otherTenant = await host.ResolveAsync(B, written.VaultRef);
        var otherModule = await host.ResolveAsync(A, foreign.Id);
        Assert.Equal((404, TenantSecretErrorCodes.NotFound), (otherTenant.Status, otherTenant.Reason));
        Assert.Equal((404, TenantSecretErrorCodes.NotFound), (otherModule.Status, otherModule.Reason));

        // Revoked: 409.
        var toRevoke = await host.WriteAsync(A, UserA, Http.Body(scopeRef: "channel-revoked", value: value));
        Assert.Equal(200, (await host.RevokeAsync(A, UserA, toRevoke.VaultRef, 1)).Status);
        var revoked = await host.ResolveAsync(A, toRevoke.VaultRef);
        Assert.Equal((409, TenantSecretErrorCodes.Revoked), (revoked.Status, revoked.Reason));

        // Expired (the clock is the host's TimeProvider): readable before, 409 after — and nothing was stored about it.
        var expiresAt = clock.Now.UtcDateTime.AddMinutes(10);
        var expiring = await host.WriteAsync(A, UserA, Host.WriteBody(Http.LegalEntity, "channel-expiring", "ApiKey", value, expiresAt));
        var beforeExpiry = await host.ResolveAsync(A, expiring.VaultRef);
        clock.Now = clock.Now.AddMinutes(11);
        var expired = await host.ResolveAsync(A, expiring.VaultRef);
        Assert.Equal((200, value), (beforeExpiry.Status, beforeExpiry.Value));
        Assert.Equal((409, TenantSecretErrorCodes.Expired), (expired.Status, expired.Reason));
        Assert.Equal(TenantSecretState.Active, (await host.Secrets.Find(s => s.Id == expiring.VaultRef).SingleAsync()).State);

        Assert.All(new[] { otherClient, otherService, otherTenant, otherModule, revoked, expired }, answer => AssertNoValue(answer, value));

        // The listed consumer still reads its own row; a refused read left no audit record (Q-8) and changed nothing.
        var own = await host.ResolveAsync(A, written.VaultRef);
        Assert.Equal((200, value), (own.Status, own.Value));
        Assert.Equal(4, await host.CountAsync("audit_outbox"));   // three writes and the revocation
    }

    // ── The 401 has no body (WP §2) ─────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Unauthenticated_401_HasNoBody_OnEveryEndpoint()
    {
        await using var host = await HostAsync();
        var written = await host.WriteAsync(A, UserA, Http.Body());
        var user = Host.ConfiguringUser(A, UserA);
        var endpoints = new (HttpMethod Method, string Path, string? Json)[]
        {
            (HttpMethod.Post, Host.BasePath, Http.Body(scopeRef: "channel-401")),
            (HttpMethod.Post, $"{Host.BasePath}/{written.VaultRef}/rotate", Host.RotateBody(Sentinel(), 1)),
            (HttpMethod.Post, $"{Host.BasePath}/{written.VaultRef}/revoke", "{\"expectedSecretVersion\":1,\"reason\":\"revoked by the integration test\"}"),
            (HttpMethod.Get, $"{Host.BasePath}/{written.VaultRef}/metadata", null),
            (HttpMethod.Post, $"{Host.BasePath}/{written.VaultRef}/resolve", null)
        };
        var callers = new (string Name, string? Token)[]
        {
            ("no token", null),
            ("another audience", Host.ServiceToken(A, audience: TrustedServiceTokenValidationExtensions.WorkflowRequiredAudience)),
            ("a person (platform_admin)", Host.UserToken(A, UserA, "platform_admin", Host.Permission))
        };

        foreach (var (method, path, json) in endpoints)
        {
            foreach (var (name, token) in callers)
            {
                // The delegated user and the idempotency key are valid: only the service identity is missing.
                var answer = await host.SendAsync(method, path, token, json is null ? null : user, json, json is null ? null : Host.NewKey());

                Assert.True(answer.Status == 401, $"{method} {path} as {name} → {answer.Status}");
                Assert.True(answer.Body.Length == 0, $"{method} {path} as {name}: the 401 has a body of {answer.Body.Length} bytes: {answer.Raw}");
                Assert.True(answer.Headers.TryGetValue("WWW-Authenticate", out var challenge), $"{method} {path} as {name}: no WWW-Authenticate");
                Assert.StartsWith("Bearer", challenge);
            }
        }

        // Nothing happened: the secret is as it was written, no second secret, no refusal record.
        var stored = await host.Secrets.Find(FilterDefinition<TenantSecret>.Empty).SingleAsync();
        Assert.Equal((1, TenantSecretState.Active), (stored.SecretVersion, stored.State));
        Assert.Equal(1, await host.CountAsync("audit_outbox"));
    }

    // ── AC-7 (the resolve leg) ──────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Revoked_Resolve409()
    {
        await using var host = await HostAsync();
        var value = Sentinel();
        var written = await host.WriteAsync(A, UserA, Http.Body(value: value));

        var before = await host.ResolveAsync(A, written.VaultRef);
        var revoke = await host.RevokeAsync(A, UserA, written.VaultRef, 1);
        var after = await host.ResolveAsync(A, written.VaultRef);
        var afterVerify = await host.ResolveAsync(A, written.VaultRef, Host.UseBody("Verify"));

        Assert.Equal((200, value), (before.Status, before.Value));
        Assert.Equal(200, revoke.Status);
        Assert.Equal((409, TenantSecretErrorCodes.Revoked), (after.Status, after.Reason));       // the row is still there: 409, not 404
        Assert.Equal((409, TenantSecretErrorCodes.Revoked), (afterVerify.Status, afterVerify.Reason));
        AssertNoValue(after, value);
        AssertNoValue(afterVerify, value);
        Assert.Equal(1, await host.CountAsync(PlatformCollections.TenantSecrets));
    }

    // ── AC-9 (the resolve leg) ──────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task CrossTenant_And_SeededForeignOwner_Resolve404_ByteEqual()
    {
        await using var host = await HostAsync();
        var value = Sentinel();
        var ownedByA = await host.WriteAsync(A, UserA, Http.Body(value: value));
        var foreign = await SeedForeignOwnerAsync(host, ownedByA.VaultRef);
        var missing = Guid.NewGuid().ToString("D");

        foreach (var body in new string?[] { null, Host.UseBody("Verify") })
        {
            var notThere = await host.ResolveAsync(B, missing, body);
            var crossTenant = await host.ResolveAsync(B, ownedByA.VaultRef, body);       // B's token, A's vaultRef
            var foreignOwner = await host.ResolveAsync(A, foreign.Id, body);             // MOD-0179's token, MOD-9999-TEST's row
            var malformed = await host.ResolveAsync(A, "not-a-vault-ref", body);

            Assert.Equal((404, TenantSecretErrorCodes.NotFound), (notThere.Status, notThere.Reason));
            foreach (var answer in new[] { crossTenant, foreignOwner, malformed })
            {
                Assert.Equal(404, answer.Status);
                Assert.Equal(notThere.Body, answer.Body);                                // byte-equal to a vaultRef that does not exist
                AssertNoValue(answer, value);
            }
        }

        // The owner reads its own row; tenant B owns nothing.
        var own = await host.ResolveAsync(A, ownedByA.VaultRef);
        Assert.Equal((200, value), (own.Status, own.Value));
        Assert.Equal(0, await host.Secrets.CountDocumentsAsync(s => s.TenantId == B));
    }

    // ── AC-3 (b): the value's AAD binds the stored meta fields ──────────────────────────────────────────────

    [Fact]
    public async Task ValueAadFieldTampered_FailsIntegrity()
    {
        await using var host = await HostAsync();
        var value = Sentinel();
        var tampers = new (string Field, BsonValue NewValue)[]
        {
            (nameof(TenantSecret.Name), "OAuthClientSecret"),
            (nameof(TenantSecret.ScopeRef), "channel-tampered"),
            (nameof(TenantSecret.SecretVersion), 2)
        };

        var control = await host.WriteAsync(A, UserA, Http.Body(scopeRef: "channel-control", value: value));
        for (var i = 0; i < tampers.Length; i++)
        {
            var (field, newValue) = tampers[i];
            var written = await host.WriteAsync(A, UserA, Http.Body(scopeRef: $"channel-{i}", value: value));
            var intact = await host.ResolveAsync(A, written.VaultRef);
            Assert.Equal((200, value), (intact.Status, intact.Value));

            // ONLY a field of the value's AAD changes; the DEK wrap (Alg | Id | TenantId | KekId) is untouched, so the DEK
            // still unwraps and it is the value's tag that refuses.
            var update = await host.Raw(PlatformCollections.TenantSecrets).UpdateOneAsync(
                new BsonDocument("_id", written.VaultRef), new BsonDocument("$set", new BsonDocument(field, newValue)));
            Assert.Equal(1, update.ModifiedCount);

            var answer = await host.ResolveAsync(A, written.VaultRef);

            Assert.True((answer.Status, answer.Reason) == (500, TenantSecretErrorCodes.IntegrityFailed), $"{field} tampered → {answer.Status} {answer.Raw}");
            AssertNoValue(answer, value);
            Assert.Contains(host.Logs.Entries, entry =>
                entry.Level == LogLevel.Error
                && entry.Text.Contains(written.VaultRef, StringComparison.Ordinal)
                && entry.Text.Contains(Host.KekIdA, StringComparison.Ordinal));
        }

        var untouched = await host.ResolveAsync(A, control.VaultRef);
        Assert.Equal((200, value), (untouched.Status, untouched.Value));
        Assert.All(host.Logs.Entries, entry => Assert.DoesNotContain(value, entry.Text));
    }

    // ── AC-3 (d): an envelope cannot be moved to another record ─────────────────────────────────────────────

    [Fact]
    public async Task TransplantedEnvelope_FailsIntegrity()
    {
        await using var host = await HostAsync();
        var valueX = Sentinel();
        var valueY = Sentinel();
        var x = await host.WriteAsync(A, UserA, Http.Body(scopeRef: "channel-x", value: valueX));
        var y = await host.WriteAsync(A, UserA, Http.Body(scopeRef: "channel-y", value: valueY));
        var cipherX = (await host.Raw(PlatformCollections.TenantSecrets).Find(new BsonDocument("_id", x.VaultRef)).SingleAsync())["Cipher"];

        // X's whole envelope into Y, same tenant, same name, same version.
        await host.Raw(PlatformCollections.TenantSecrets).UpdateOneAsync(
            new BsonDocument("_id", y.VaultRef), new BsonDocument("$set", new BsonDocument("Cipher", cipherX)));

        var transplanted = await host.ResolveAsync(A, y.VaultRef);
        var original = await host.ResolveAsync(A, x.VaultRef);

        Assert.True((transplanted.Status, transplanted.Reason) == (500, TenantSecretErrorCodes.IntegrityFailed), $"→ {transplanted.Status} {transplanted.Raw}");
        AssertNoValue(transplanted, valueX, valueY);
        Assert.Equal((200, valueX), (original.Status, original.Value));
        Assert.Contains(host.Logs.Entries, entry => entry.Level == LogLevel.Error && entry.Text.Contains(y.VaultRef, StringComparison.Ordinal));
    }

    // ── §8.6 / §8.7: the envelope's KEK ─────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task An_unknown_KekId_is_503_and_other_key_bytes_under_the_same_id_are_500()
    {
        await using var host = await HostAsync();
        var value = Sentinel();
        var written = await host.WriteAsync(A, UserA, Http.Body(value: value));

        await using (var rotatedKek = await Host.StartOnAsync(_mongo.Client, host.Database, new TenantSecretHostOptions
        {
            KekCurrentId = Host.KekIdB,
            KekCurrent = Host.TestOnlyKekB,
            KekPrevious = new Dictionary<string, string> { [Host.KekIdA] = Host.TestOnlyKekA }
        }))
        {
            var withPrevious = await rotatedKek.ResolveAsync(A, written.VaultRef);
            Assert.Equal((200, value), (withPrevious.Status, withPrevious.Value));       // the old KEK is Previous: still readable
        }

        await using (var kekGone = await Host.StartOnAsync(_mongo.Client, host.Database, new TenantSecretHostOptions
        {
            KekCurrentId = Host.KekIdB,
            KekCurrent = Host.TestOnlyKekB
        }))
        {
            var unavailable = await kekGone.ResolveAsync(A, written.VaultRef);

            Assert.Equal((503, TenantSecretErrorCodes.KeyUnavailable), (unavailable.Status, unavailable.Reason));
            AssertNoValue(unavailable, value);
            Assert.Contains(kekGone.Logs.Entries, entry =>
                entry.Level == LogLevel.Error
                && entry.Text.Contains(written.VaultRef, StringComparison.Ordinal)
                && entry.Text.Contains(Host.KekIdA, StringComparison.Ordinal));
        }

        await using (var otherBytes = await Host.StartOnAsync(_mongo.Client, host.Database, new TenantSecretHostOptions
        {
            KekCurrentId = Host.KekIdA,
            KekCurrent = Host.TestOnlyKekB
        }))
        {
            var broken = await otherBytes.ResolveAsync(A, written.VaultRef);

            Assert.Equal((500, TenantSecretErrorCodes.IntegrityFailed), (broken.Status, broken.Reason));
            AssertNoValue(broken, value);
        }
    }

    // ── The verification grace window, read side (WP §2; AC-22 is accepted in DL-3) ─────────────────────────────

    [Fact]
    public async Task VerificationGrace_ReadSide()
    {
        var clock = new MutableClock(DateTimeOffset.UtcNow);
        await using var host = await HostAsync(new TenantSecretHostOptions { TimeProvider = clock });
        var first = Sentinel();
        var second = Sentinel();
        var written = await host.WriteAsync(A, UserA, Http.Body(name: "InboundSigningSecret", value: first));
        var beforeRotation = await host.ResolveAsync(A, written.VaultRef, Host.UseBody("Verify"));
        Assert.Equal(200, (await host.RotateAsync(A, UserA, written.VaultRef, Host.RotateBody(second, 1, 2))).Status);
        var stored = await host.Secrets.Find(s => s.Id == written.VaultRef).SingleAsync();

        // Inside the window: Verify gets the previous value, byte-equal; Use (also the default, no body) does not.
        var verify = await host.ResolveAsync(A, written.VaultRef, Host.UseBody("Verify"));
        var use = await host.ResolveAsync(A, written.VaultRef, Host.UseBody("Use"));
        var noBody = await host.ResolveAsync(A, written.VaultRef);

        Assert.Equal(new[] { "expiresAt", "secretVersion", "value" }, beforeRotation.DataMembers.Order(StringComparer.Ordinal));
        Assert.Equal((200, second, 2), (verify.Status, verify.Value, verify.SecretVersion));
        Assert.Equal(new[] { "expiresAt", "previous", "secretVersion", "value" }, verify.DataMembers.Order(StringComparer.Ordinal));
        var previous = verify.Data!.Value.GetProperty("previous");
        Assert.Equal(new[] { "secretVersion", "validUntil", "value" }, previous.EnumerateObject().Select(m => m.Name).Order(StringComparer.Ordinal));
        Assert.Equal(Encoding.UTF8.GetBytes(first), Encoding.UTF8.GetBytes(previous.GetProperty("value").GetString()!));
        Assert.Equal(1, previous.GetProperty("secretVersion").GetInt32());
        Assert.Equal(stored.PreviousValidUntil!.Value, previous.GetProperty("validUntil").GetDateTime().ToUniversalTime());
        Assert.Equal(stored.SetAt.AddHours(2), stored.PreviousValidUntil.Value);
        foreach (var answer in new[] { use, noBody })
        {
            Assert.Equal((200, second, 2), (answer.Status, answer.Value, answer.SecretVersion));
            Assert.Equal(new[] { "expiresAt", "secretVersion", "value" }, answer.DataMembers.Order(StringComparer.Ordinal));   // the member is absent, not null
            Assert.DoesNotContain(first, answer.Raw);
        }

        // One second before the end it is still there; AT the end, and after, it is not — checked at read time: the
        // previous envelope is still in the live document (its purge is DL-3's job).
        clock.Now = new DateTimeOffset(stored.PreviousValidUntil.Value, TimeSpan.Zero).AddSeconds(-1);
        var lastSecond = await host.ResolveAsync(A, written.VaultRef, Host.UseBody("Verify"));
        clock.Now = new DateTimeOffset(stored.PreviousValidUntil.Value, TimeSpan.Zero);
        var atEnd = await host.ResolveAsync(A, written.VaultRef, Host.UseBody("Verify"));
        clock.Now = clock.Now.AddHours(1);
        var after = await host.ResolveAsync(A, written.VaultRef, Host.UseBody("Verify"));

        Assert.Contains("previous", lastSecond.DataMembers);
        foreach (var answer in new[] { atEnd, after })
        {
            Assert.Equal((200, second, 2), (answer.Status, answer.Value, answer.SecretVersion));
            Assert.Equal(new[] { "expiresAt", "secretVersion", "value" }, answer.DataMembers.Order(StringComparer.Ordinal));
            Assert.DoesNotContain(first, answer.Raw);
        }

        Assert.NotNull((await host.Secrets.Find(s => s.Id == written.VaultRef).SingleAsync()).PreviousCipher);

        // A rotation without a window: Verify has nothing previous to return.
        var third = Sentinel();
        Assert.Equal(200, (await host.RotateAsync(A, UserA, written.VaultRef, Host.RotateBody(third, 2))).Status);
        var noWindow = await host.ResolveAsync(A, written.VaultRef, Host.UseBody("Verify"));
        Assert.Equal((200, third, 3), (noWindow.Status, noWindow.Value, noWindow.SecretVersion));
        Assert.DoesNotContain("previous", noWindow.DataMembers);
    }

    // ── The counter (pack §21, Q-8) ─────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task ResolveCounter_CarriesOnlyOwnerModuleAndOutcome()
    {
        var clock = new MutableClock(DateTimeOffset.UtcNow);
        await using var host = await HostAsync(new TenantSecretHostOptions { TimeProvider = clock });
        var value = Sentinel();
        var ok = await host.WriteAsync(A, UserA, Http.Body(scopeRef: "channel-ok", value: value));
        var revoked = await host.WriteAsync(A, UserA, Http.Body(scopeRef: "channel-revoked", value: value));
        var expiring = await host.WriteAsync(A, UserA, Host.WriteBody(Http.LegalEntity, "channel-expiring", "ApiKey", value, clock.Now.UtcDateTime.AddMinutes(10)));
        var tampered = await host.WriteAsync(A, UserA, Http.Body(scopeRef: "channel-tampered", value: value));
        await host.RevokeAsync(A, UserA, revoked.VaultRef, 1);
        await host.Raw(PlatformCollections.TenantSecrets).UpdateOneAsync(
            new BsonDocument("_id", tampered.VaultRef), new BsonDocument("$set", new BsonDocument("ScopeRef", "channel-moved")));
        await using var kekGone = await Host.StartOnAsync(_mongo.Client, host.Database, new TenantSecretHostOptions
        {
            KekCurrentId = Host.KekIdB,
            KekCurrent = Host.TestOnlyKekB
        });
        var vaultRefs = new[] { ok.VaultRef, revoked.VaultRef, expiring.VaultRef, tampered.VaultRef };

        using var counter = new TenantSecretResolveCounterCapture();
        var statuses = new List<int>
        {
            (await host.ResolveAsync(A, ok.VaultRef)).Status,
            (await host.ResolveAsync(A, Guid.NewGuid().ToString("D"))).Status,
            (await host.ResolveAsync(B, ok.VaultRef)).Status,
            (await host.ResolveAsync(A, revoked.VaultRef)).Status
        };
        clock.Now = clock.Now.AddMinutes(11);
        statuses.Add((await host.ResolveAsync(A, expiring.VaultRef)).Status);
        statuses.Add((await kekGone.ResolveAsync(A, ok.VaultRef)).Status);
        statuses.Add((await host.ResolveAsync(A, tampered.VaultRef)).Status);
        statuses.Add((await host.ResolveAsync(A, ok.VaultRef, serviceToken: Host.ServiceToken(A, clientId: Guid.NewGuid()))).Status);
        statuses.Add((await host.ResolveAsync(A, ok.VaultRef, "{\"use\":\"" + value + "\"}")).Status);
        statuses.Add((await host.SendAsync(HttpMethod.Post, $"{Host.BasePath}/{ok.VaultRef}/resolve", null)).Status);          // 401: not counted
        statuses.Add((await host.MetadataAsync(A, ok.VaultRef)).Status);                                                       // not a resolve
        Assert.Equal(new[] { 200, 404, 404, 409, 409, 503, 500, 403, 400, 401, 200 }, statuses);

        var measurements = counter.Measurements.ToArray();
        Assert.All(measurements, m =>
        {
            Assert.Equal((TenantSecretResolveMetrics.CounterName, 1L), (m.Instrument, m.Value));
            // EXACTLY the two tags — no reference, no tenant, no name, no value.
            Assert.Equal(
                new[] { TenantSecretResolveMetrics.OutcomeTag, TenantSecretResolveMetrics.OwnerModuleTag },
                m.Tags.Select(tag => tag.Key).Order(StringComparer.Ordinal));
            var printed = string.Join("|", m.Tags.Select(tag => tag.Value));
            Assert.DoesNotContain(value, printed);
            Assert.DoesNotContain(A.ToString("D"), printed);
            Assert.All(vaultRefs, vaultRef => Assert.DoesNotContain(vaultRef, printed));
        });
        Assert.Equal(
            new[]
            {
                (Host.ConsumerModule, "ok"), (Host.ConsumerModule, "not_found"), (Host.ConsumerModule, "not_found"),
                (Host.ConsumerModule, "revoked"), (Host.ConsumerModule, "expired"), (Host.ConsumerModule, "key_unavailable"),
                (Host.ConsumerModule, "integrity_failed"), ("unlisted", "consumer_not_allowed"), (Host.ConsumerModule, "validation_failed")
            },
            measurements.Select(m => (
                m.Tags.Single(tag => tag.Key == TenantSecretResolveMetrics.OwnerModuleTag).Value!,
                m.Tags.Single(tag => tag.Key == TenantSecretResolveMetrics.OutcomeTag).Value!)));
    }

    /// <summary>Another consumer module's live row in tenant A, with a real envelope (copied) — straight into Mongo.</summary>
    internal static async Task<TenantSecret> SeedForeignOwnerAsync(Host host, string envelopeOf)
    {
        var foreign = new TenantSecret
        {
            TenantId = Http.A, LegalEntityId = Http.LegalEntity, OwnerModule = "MOD-9999-TEST", ScopeRef = "channel-foreign", Name = "ApiKey",
            State = TenantSecretState.Active, SecretVersion = 1, SetAt = DateTime.UtcNow, SetBy = "seed", SetByService = "seed",
            Cipher = (await host.Secrets.Find(s => s.Id == envelopeOf).SingleAsync()).Cipher
        };
        await host.Secrets.InsertOneAsync(foreign);
        return foreign;
    }
}
