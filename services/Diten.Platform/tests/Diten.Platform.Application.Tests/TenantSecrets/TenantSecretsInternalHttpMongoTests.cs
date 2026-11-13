using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Diten.Platform.Application.Features.TenantSecrets;
using Diten.Platform.Application.Features.TenantSecrets.Ports;
using Diten.Platform.Application.Tests.Persistence;
using Diten.Platform.Domain.Entities.TenantSecrets;
using Diten.Platform.Domain.Enums;
using Diten.Platform.Infrastructure.Persistence.Schema;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using Host = Diten.Platform.Application.Tests.TenantSecrets.TenantSecretHttpHost;

namespace Diten.Platform.Application.Tests.TenantSecrets;

/// <summary>
/// MOD-0012-FU01 DL-1 over real HTTP and a real replica set: the shipped controller, gate, MediatR pipeline, repository,
/// transaction executor, in-transaction audit door and cipher (AC-5 … AC-9, AC-12, AC-15). Each test starts on an emptied
/// database of its own class.
/// </summary>
[Collection(DisposableMongoReplicaSetCollection.Name)]
[Trait("Category", "Mongo")]
public sealed class TenantSecretsInternalHttpMongoTests : IClassFixture<ReplicaSetClassFixture>
{
    internal static readonly Guid A = Guid.Parse("0012f001-0000-4000-8000-00000000a0a1");
    internal static readonly Guid B = Guid.Parse("0012f001-0000-4000-8000-00000000b0b2");
    internal static readonly Guid UserA = Guid.Parse("0012f001-0000-4000-8000-0000000000a7");
    internal static readonly Guid UserB = Guid.Parse("0012f001-0000-4000-8000-0000000000b7");
    internal static readonly Guid LegalEntity = Guid.Parse("0012f001-2222-4000-8000-000000000002");

    private readonly DisposableMongoReplicaSet _mongo;

    public TenantSecretsInternalHttpMongoTests(ReplicaSetClassFixture replicaSet) => _mongo = replicaSet.Mongo;

    private Task<Host> HostAsync(TenantSecretHostOptions? options = null) => Host.StartAsync(_mongo, "diten_tenant_secret_http", options);

    internal static string Sentinel() => "S3nt1nel" + Convert.ToHexString(RandomNumberGenerator.GetBytes(20));

    internal static string Body(string name = "ApiKey", string scopeRef = "channel-01", string? value = null, Guid? legalEntity = null) =>
        Host.WriteBody(legalEntity ?? LegalEntity, scopeRef, name, value ?? Sentinel());

    // ── AC-5 ────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Write_Returns201_WithoutValue_AndDuplicate409()
    {
        await using var host = await HostAsync();
        var value = Sentinel();

        var written = await host.WriteAsync(A, UserA, Body(value: value));
        var duplicate = await host.WriteAsync(A, UserA, Body(value: Sentinel()));

        Assert.Equal(201, written.Status);
        Assert.Equal(new[] { "expiresAt", "secretVersion", "setAt", "vaultRef" }, written.DataMembers.Order(StringComparer.Ordinal));
        Assert.Equal(1, written.SecretVersion);
        Assert.True(Guid.TryParseExact(written.VaultRef, "D", out _));
        Assert.Equal(written.VaultRef, written.VaultRef.ToLowerInvariant());
        Assert.DoesNotContain(value, written.Raw);
        Assert.DoesNotContain("cipher", written.Raw, StringComparison.OrdinalIgnoreCase);

        Assert.Equal((409, TenantSecretErrorCodes.AlreadyExists), (duplicate.Status, duplicate.Reason));
        Assert.Equal(1, await host.CountAsync(PlatformCollections.TenantSecrets));
        var stored = await host.Secrets.Find(FilterDefinition<TenantSecret>.Empty).SingleAsync();
        Assert.Equal((A, LegalEntity, Host.ConsumerModule, "channel-01", "ApiKey"),
            (stored.TenantId, stored.LegalEntityId!.Value, stored.OwnerModule, stored.ScopeRef, stored.Name));
        Assert.Equal((UserA.ToString("D"), Host.ConsumerService, TenantSecretState.Active, false),
            (stored.SetBy, stored.SetByService, stored.State, stored.IsDeleted));

        var refusal = Assert.Single(await host.DeliveredAuditEventsAsync(), e => e.Outcome == AuditOutcome.Failed);
        Assert.Equal(TenantSecretAuditIntent.WriteRefusedEventName, refusal.Metadata["EventName"]?.ToString());
        Assert.Equal(TenantSecretErrorCodes.AlreadyExists, refusal.Metadata["ReasonCode"]?.ToString());
    }

    [Fact]
    public async Task Two_writes_of_the_same_key_at_once_leave_one_secret()
    {
        await using var host = await HostAsync();

        var answers = await Task.WhenAll(Enumerable.Range(0, 6).Select(_ => host.WriteAsync(A, UserA, Body())));

        Assert.Equal(1, answers.Count(a => a.Status == 201));
        Assert.All(answers.Where(a => a.Status != 201), a => Assert.True(IsLostRace(a, TenantSecretErrorCodes.AlreadyExists), a.Raw));
        Assert.Equal(1, await host.CountAsync(PlatformCollections.TenantSecrets));
    }

    [Fact]
    public async Task The_legal_entity_rule_and_the_name_set_come_from_the_consumer_entry()
    {
        await using var host = await HostAsync();

        var noLegalEntity = await host.WriteAsync(A, UserA, Host.WriteBody(null, "channel-01", "ApiKey", Sentinel()));
        var unknownName = await host.WriteAsync(A, UserA, Body(name: "SftpPassword"));
        var otherCase = await host.WriteAsync(A, UserA, Body(name: "apikey"));

        Assert.Equal((422, TenantSecretErrorCodes.LegalEntityRequired), (noLegalEntity.Status, noLegalEntity.Reason));
        Assert.Equal((422, TenantSecretErrorCodes.NameNotAllowed), (unknownName.Status, unknownName.Reason));
        Assert.Equal((422, TenantSecretErrorCodes.NameNotAllowed), (otherCase.Status, otherCase.Reason));
        Assert.Equal(0, await host.CountAsync(PlatformCollections.TenantSecrets));
        Assert.Equal(0, await host.CountAsync(PlatformCollections.TenantSecretCommandRequests));
    }

    // ── §12 / §13 — field rules: 400 in the envelope, nothing written ──────────────────────────────────────

    [Fact]
    public async Task Field_rule_failures_answer_400_and_write_nothing()
    {
        await using var host = await HostAsync();
        var value = Sentinel();
        var token = Host.ServiceToken(A);
        var user = Host.ConfiguringUser(A, UserA);

        var answers = new[]
        {
            await host.WriteAsync(A, UserA, Host.WriteBody(LegalEntity, "channel-01", "ApiKey", string.Empty)),
            await host.WriteAsync(A, UserA, Host.WriteBody(LegalEntity, "bad scope ref!", "ApiKey", value)),
            await host.WriteAsync(A, UserA, Host.WriteBody(LegalEntity, "channel-01", string.Empty, value)),
            await host.WriteAsync(A, UserA, Host.WriteBody(LegalEntity, "channel-01", "ApiKey", new string('x', 16385))),
            await host.WriteAsync(A, UserA, Host.WriteBody(LegalEntity, "channel-01", "ApiKey", value, DateTime.UtcNow.AddSeconds(10))),
            await host.WriteAsync(A, UserA, Host.WriteBody(LegalEntity, "channel-01", "ApiKey", value, DateTime.UtcNow.AddYears(6))),
            await host.WriteAsync(A, UserA, Body(value: value), idempotencyKey: "short"),
            await host.WriteAsync(A, UserA, "{\"tenantId\":\"" + B + "\",\"scopeRef\":\"c\",\"name\":\"ApiKey\",\"value\":\"" + value + "\"}"),
            await host.WriteAsync(A, UserA, "{\"scopeRef\":\"c\",\"name\":\"ApiKey\",\"value\":\"" + value),
            await host.WriteAsync(A, UserA, "{\"scopeRef\":\"c\",\"name\":\"ApiKey\",\"value\":12345}"),
            await host.SendAsync(HttpMethod.Post, Host.BasePath, token, user, Body(value: value))
        };

        Assert.All(answers, answer =>
        {
            Assert.Equal((400, TenantSecretErrorCodes.ValidationFailed), (answer.Status, answer.Reason));
            Assert.DoesNotContain(value, answer.Raw);
        });
        Assert.Contains("value must be 1..16384 bytes", answers[0].Raw);
        Assert.Contains("scopeRef", answers[1].Raw);
        Assert.Equal(0, await host.CountAsync(PlatformCollections.TenantSecrets));
        Assert.Equal(0, await host.CountAsync(PlatformCollections.TenantSecretCommandRequests));

        // The largest accepted value is exactly 16384 bytes.
        var largest = await host.WriteAsync(A, UserA, Host.WriteBody(LegalEntity, "channel-max", "ApiKey", new string('x', 16384)));
        Assert.Equal(201, largest.Status);
    }

    // ── AC-6 ────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Rotate_RemovesPreviousEnvelopeFromLiveDocument()
    {
        await using var host = await HostAsync();
        var written = await host.WriteAsync(A, UserA, Body());
        var before = await host.Secrets.Find(s => s.Id == written.VaultRef).SingleAsync();
        var newValue = Sentinel();

        var wrongVersion = await host.RotateAsync(A, UserA, written.VaultRef, Host.RotateBody(Sentinel(), 7));
        var rotated = await host.RotateAsync(A, UserA, written.VaultRef, Host.RotateBody(newValue, 1));

        Assert.Equal((409, TenantSecretErrorCodes.VersionConflict), (wrongVersion.Status, wrongVersion.Reason));
        Assert.Equal(200, rotated.Status);
        Assert.Equal(2, rotated.SecretVersion);
        Assert.DoesNotContain(newValue, rotated.Raw);

        var after = await host.Secrets.Find(s => s.Id == written.VaultRef).SingleAsync();
        Assert.Equal((2, TenantSecretState.Active), (after.SecretVersion, after.State));
        Assert.True(after.SetAt >= before.SetAt);
        Assert.Null(after.PreviousCipher);
        Assert.Null(after.PreviousSecretVersion);
        Assert.Null(after.PreviousValidUntil);
        Assert.NotEqual(before.Cipher!.Ciphertext, after.Cipher!.Ciphertext);
        Assert.NotEqual(before.Cipher.WrappedDek, after.Cipher.WrappedDek);

        // The previous envelope is gone from the LIVE document: none of its byte strings is in the raw BSON.
        var raw = (await host.Raw(PlatformCollections.TenantSecrets).Find(new BsonDocument("_id", written.VaultRef)).SingleAsync()).ToBson();
        Assert.Equal(-1, raw.AsSpan().IndexOf(before.Cipher.Ciphertext));
        Assert.Equal(-1, raw.AsSpan().IndexOf(before.Cipher.WrappedDek));
        Assert.Equal(-1, raw.AsSpan().IndexOf(before.Cipher.ValueTag));

        // The new envelope opens to the new value under version 2 (the production cipher), and only under version 2.
        var cipher = host.Services.GetRequiredService<ITenantSecretCipher>();
        var context = new TenantSecretSealContext(after.Id, A, LegalEntity, Host.ConsumerModule, "channel-01", "ApiKey", 2);
        using var opened = cipher.Open(context, after.Cipher);
        Assert.Equal(newValue, Encoding.UTF8.GetString(opened.Span));
        Assert.Throws<TenantSecretIntegrityException>(() => cipher.Open(context with { SecretVersion = 1 }, after.Cipher));
    }

    [Fact]
    public async Task Two_rotations_with_the_same_expected_version_at_once_one_wins()
    {
        await using var host = await HostAsync();
        var written = await host.WriteAsync(A, UserA, Body());

        var answers = await Task.WhenAll(Enumerable.Range(0, 4)
            .Select(_ => host.RotateAsync(A, UserA, written.VaultRef, Host.RotateBody(Sentinel(), 1))));

        Assert.Equal(1, answers.Count(a => a.Status == 200));
        Assert.All(answers.Where(a => a.Status != 200), a => Assert.True(IsLostRace(a, TenantSecretErrorCodes.VersionConflict), a.Raw));
        Assert.Equal(2, (await host.Secrets.Find(s => s.Id == written.VaultRef).SingleAsync()).SecretVersion);
    }

    [Fact]
    public async Task A_grace_window_keeps_the_previous_envelope_only_for_a_grace_name()
    {
        await using var host = await HostAsync();
        var apiKey = await host.WriteAsync(A, UserA, Body(name: "ApiKey"));
        var signing = await host.WriteAsync(A, UserA, Body(name: "InboundSigningSecret"));
        var before = await host.Secrets.Find(s => s.Id == signing.VaultRef).SingleAsync();

        var notAllowed = await host.RotateAsync(A, UserA, apiKey.VaultRef, Host.RotateBody(Sentinel(), 1, 1));
        var tooLong = await host.RotateAsync(A, UserA, signing.VaultRef, Host.RotateBody(Sentinel(), 1, 73));
        var kept = await host.RotateAsync(A, UserA, signing.VaultRef, Host.RotateBody(Sentinel(), 1, 72));

        Assert.Equal((422, TenantSecretErrorCodes.GraceNotAllowed), (notAllowed.Status, notAllowed.Reason));
        Assert.Equal((400, TenantSecretErrorCodes.ValidationFailed), (tooLong.Status, tooLong.Reason));
        Assert.Equal(200, kept.Status);
        Assert.Equal(1, (await host.Secrets.Find(s => s.Id == apiKey.VaultRef).SingleAsync()).SecretVersion);
        var after = await host.Secrets.Find(s => s.Id == signing.VaultRef).SingleAsync();
        Assert.Equal(before.Cipher!.Ciphertext, after.PreviousCipher!.Ciphertext);
        Assert.Equal(1, after.PreviousSecretVersion);
        Assert.InRange(after.PreviousValidUntil!.Value, after.SetAt.AddHours(72).AddSeconds(-1), after.SetAt.AddHours(72).AddSeconds(1));
    }

    // ── AC-7 (metadata leg; the resolve leg is DL-2) ────────────────────────────────────────────────────────

    [Fact]
    public async Task Revoke_IsSoft_MetadataRevoked()
    {
        await using var host = await HostAsync();
        var written = await host.WriteAsync(A, UserA, Body(name: "InboundSigningSecret"));
        await host.RotateAsync(A, UserA, written.VaultRef, Host.RotateBody(Sentinel(), 1, 24));

        var wrongVersion = await host.RevokeAsync(A, UserA, written.VaultRef, 1);
        var revoked = await host.RevokeAsync(A, UserA, written.VaultRef, 2);
        var again = await host.RevokeAsync(A, UserA, written.VaultRef, 2);
        var rotateAfter = await host.RotateAsync(A, UserA, written.VaultRef, Host.RotateBody(Sentinel(), 2));
        var metadata = await host.MetadataAsync(A, written.VaultRef);

        Assert.Equal((409, TenantSecretErrorCodes.VersionConflict), (wrongVersion.Status, wrongVersion.Reason));
        Assert.Equal(200, revoked.Status);
        Assert.Equal((409, TenantSecretErrorCodes.Revoked), (again.Status, again.Reason));
        Assert.Equal((409, TenantSecretErrorCodes.Revoked), (rotateAfter.Status, rotateAfter.Reason));

        // Soft: the document is still in the collection, marked, and both envelopes are gone from it.
        Assert.Equal(1, await host.CountAsync(PlatformCollections.TenantSecrets));
        var stored = await host.Secrets.Find(s => s.Id == written.VaultRef).SingleAsync();
        Assert.Equal((TenantSecretState.Revoked, true), (stored.State, stored.IsDeleted));
        Assert.NotNull(stored.DeletedAt);
        Assert.NotNull(stored.RevokedAt);
        Assert.Equal(UserA.ToString("D"), stored.RevokedBy);
        Assert.Equal("revoked by the integration test", stored.RevokeReason);
        Assert.Null(stored.Cipher);
        Assert.Null(stored.PreviousCipher);
        Assert.Null(stored.PreviousValidUntil);
        var raw = await host.Raw(PlatformCollections.TenantSecrets).Find(new BsonDocument("_id", written.VaultRef)).SingleAsync();
        Assert.True(raw["Cipher"].IsBsonNull);
        Assert.True(raw["PreviousCipher"].IsBsonNull);

        Assert.Equal(200, metadata.Status);
        Assert.Equal("Revoked", metadata.Data!.Value.GetProperty("state").GetString());

        // A revoked key can be written again: a NEW vaultRef; the old row stays revoked.
        var rewritten = await host.WriteAsync(A, UserA, Body(name: "InboundSigningSecret"));
        Assert.Equal(201, rewritten.Status);
        Assert.NotEqual(written.VaultRef, rewritten.VaultRef);
        Assert.Equal(2, await host.CountAsync(PlatformCollections.TenantSecrets));
    }

    [Fact]
    public async Task A_revocation_needs_a_reason_of_ten_characters()
    {
        await using var host = await HostAsync();
        var written = await host.WriteAsync(A, UserA, Body());

        var answer = await host.SendAsync(HttpMethod.Post, $"{Host.BasePath}/{written.VaultRef}/revoke", Host.ServiceToken(A),
            Host.ConfiguringUser(A, UserA), "{\"expectedSecretVersion\":1,\"reason\":\"  short  \"}", Host.NewKey());

        Assert.Equal((400, TenantSecretErrorCodes.ValidationFailed), (answer.Status, answer.Reason));
        Assert.Equal(TenantSecretState.Active, (await host.Secrets.Find(s => s.Id == written.VaultRef).SingleAsync()).State);
    }

    // ── AC-8 ────────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task UnauthorizedWriters_ZeroWrites()
    {
        await using var host = await HostAsync();
        var user = Host.ConfiguringUser(A, UserA);
        Task<TenantSecretAnswer> Write(string? service, string? delegated) =>
            host.SendAsync(HttpMethod.Post, Host.BasePath, service, delegated, Body(), Host.NewKey());

        // Not authenticated → 401, no envelope.
        var unauthenticated = new[]
        {
            await Write(null, user),
            await Write(Host.ServiceToken(A, audience: Diten.Platform.API.Security.TrustedServiceTokenValidationExtensions.WorkflowRequiredAudience), user),
            await Write(Host.UserToken(A, UserA, "platform_admin", Host.Permission), user),
            await Write(user, user),
            await Write(Host.ServiceToken(A), null),
            await Write(Host.ServiceToken(A), "not-a-token")
        };
        Assert.All(unauthenticated, answer =>
        {
            Assert.Equal(401, answer.Status);
            Assert.Null(answer.Reason);
        });

        // A valid service token whose client or service name is not on the list → 403.
        var otherClient = await Write(Host.ServiceToken(A, clientId: Guid.NewGuid()), user);
        var otherService = await Write(Host.ServiceToken(A, serviceName: "Diten.MDM"), user);
        Assert.Equal((403, TenantSecretErrorCodes.ConsumerNotAllowed), (otherClient.Status, otherClient.Reason));
        Assert.Equal((403, TenantSecretErrorCodes.ConsumerNotAllowed), (otherService.Status, otherService.Reason));

        // The delegated user: another tenant, no permission.
        var otherTenant = await Write(Host.ServiceToken(A), Host.ConfiguringUser(B, UserB));
        var noPermission = await Write(Host.ServiceToken(A), Host.UserToken(A, UserA, "tenant_user", "warehouse.third-party-logistics.channels.read"));
        Assert.Equal((403, TenantSecretErrorCodes.DelegatedTenantMismatch), (otherTenant.Status, otherTenant.Reason));
        Assert.Equal((403, TenantSecretErrorCodes.DelegatedPermissionMissing), (noPermission.Status, noPermission.Reason));

        // A name outside the entry.
        var unknownName = await host.WriteAsync(A, UserA, Body(name: "SftpPrivateKey"));
        Assert.Equal((422, TenantSecretErrorCodes.NameNotAllowed), (unknownName.Status, unknownName.Reason));

        // ZERO writes: no secret, no idempotency row.
        Assert.Equal(0, await host.CountAsync(PlatformCollections.TenantSecrets));
        Assert.Equal(0, await host.CountAsync(PlatformCollections.TenantSecretCommandRequests));

        // Every 403 and the 422 left one refusal record; the 401s left none.
        var refusals = await host.DeliveredAuditEventsAsync();
        Assert.All(refusals, e => Assert.Equal(TenantSecretAuditIntent.WriteRefusedEventName, e.Metadata["EventName"]?.ToString()));
        Assert.All(refusals, e => Assert.Equal(A, e.TenantId));
        Assert.Equal(
            new[]
            {
                TenantSecretErrorCodes.ConsumerNotAllowed, TenantSecretErrorCodes.ConsumerNotAllowed,
                TenantSecretErrorCodes.DelegatedPermissionMissing, TenantSecretErrorCodes.DelegatedTenantMismatch,
                TenantSecretErrorCodes.NameNotAllowed
            },
            refusals.Select(e => e.Metadata["ReasonCode"]?.ToString()).Order(StringComparer.Ordinal));
        Assert.Equal(4, refusals.Count(e => e.Outcome == AuditOutcome.Denied));
        Assert.Equal(1, refusals.Count(e => e.Outcome == AuditOutcome.Failed));
    }

    [Fact]
    public async Task The_metadata_endpoint_refuses_a_person_and_an_unlisted_service()
    {
        await using var host = await HostAsync();
        var written = await host.WriteAsync(A, UserA, Body());
        var path = $"{Host.BasePath}/{written.VaultRef}/metadata";

        var person = await host.SendAsync(HttpMethod.Get, path, Host.UserToken(A, UserA, "platform_admin", Host.Permission));
        var none = await host.SendAsync(HttpMethod.Get, path, null);
        var unlisted = await host.SendAsync(HttpMethod.Get, path, Host.ServiceToken(A, clientId: Guid.NewGuid()));

        Assert.Equal(401, person.Status);
        Assert.Equal(401, none.Status);
        Assert.Equal((403, TenantSecretErrorCodes.ConsumerNotAllowed), (unlisted.Status, unlisted.Reason));
    }

    // ── AC-9 (resolve is DL-2) ─────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task CrossTenant_And_SeededForeignOwner_404_ByteEqual()
    {
        await using var host = await HostAsync();
        var ownedByA = await host.WriteAsync(A, UserA, Body());
        var missing = Guid.NewGuid().ToString("D");

        // Another consumer module's document in tenant A — v1 has one consumer, so it is seeded straight into Mongo.
        var foreign = new TenantSecret
        {
            TenantId = A, LegalEntityId = LegalEntity, OwnerModule = "MOD-9999-TEST", ScopeRef = "channel-01", Name = "ApiKey",
            State = TenantSecretState.Active, SecretVersion = 1, SetAt = DateTime.UtcNow, SetBy = "seed", SetByService = "seed",
            Cipher = (await host.Secrets.Find(s => s.Id == ownedByA.VaultRef).SingleAsync()).Cipher
        };
        await host.Secrets.InsertOneAsync(foreign);
        var before = await host.Raw(PlatformCollections.TenantSecrets).Find(FilterDefinition<BsonDocument>.Empty).Sort("{_id:1}").ToListAsync();

        async Task<TenantSecretAnswer[]> AllAsync(Guid tenant, Guid user, string vaultRef) =>
        [
            await host.MetadataAsync(tenant, vaultRef),
            await host.RotateAsync(tenant, user, vaultRef, Host.RotateBody(Sentinel(), 1)),
            await host.RevokeAsync(tenant, user, vaultRef, 1)
        ];

        var notThere = await AllAsync(B, UserB, missing);
        var crossTenant = await AllAsync(B, UserB, ownedByA.VaultRef);
        var foreignOwner = await AllAsync(A, UserA, foreign.Id);
        var malformed = await AllAsync(A, UserA, "not-a-vault-ref");

        for (var i = 0; i < notThere.Length; i++)
        {
            Assert.Equal((404, TenantSecretErrorCodes.NotFound), (notThere[i].Status, notThere[i].Reason));
            Assert.Equal(notThere[i].Status, crossTenant[i].Status);
            Assert.Equal(notThere[i].Raw, crossTenant[i].Raw);          // byte-equal to a vaultRef that does not exist
            Assert.Equal(notThere[i].Status, foreignOwner[i].Status);
            Assert.Equal(notThere[i].Raw, foreignOwner[i].Raw);
            Assert.Equal(notThere[i].Raw, malformed[i].Raw);
        }

        // Neither row changed; tenant B owns nothing.
        Assert.Equal(1, (await host.Secrets.Find(s => s.Id == ownedByA.VaultRef).SingleAsync()).SecretVersion);
        Assert.Equal(TenantSecretState.Active, (await host.Secrets.Find(s => s.Id == foreign.Id).SingleAsync()).State);
        Assert.Equal(0, await host.Secrets.CountDocumentsAsync(s => s.TenantId == B));
        Assert.Equal(
            before,
            await host.Raw(PlatformCollections.TenantSecrets).Find(FilterDefinition<BsonDocument>.Empty).Sort("{_id:1}").ToListAsync());

        // The owner still reads its own row.
        Assert.Equal(200, (await host.MetadataAsync(A, ownedByA.VaultRef)).Status);
    }

    // ── AC-12 ───────────────────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Idempotency_SameKeyDifferentValue_409_AndAfterKekRotation()
    {
        await using var host = await HostAsync();
        var key = Host.NewKey();
        var value = Sentinel();

        var first = await host.WriteAsync(A, UserA, Body(value: value), key);
        var repeated = await host.WriteAsync(A, UserA, Body(value: value), key);
        var otherValue = await host.WriteAsync(A, UserA, Body(value: Sentinel()), key);
        var otherMeta = await host.WriteAsync(A, UserA, Body(value: value, scopeRef: "channel-02"), key);

        Assert.Equal(201, first.Status);
        Assert.Equal(201, repeated.Status);
        Assert.Equal(first.Data!.Value.GetRawText(), repeated.Data!.Value.GetRawText());   // the same answer
        Assert.Equal((409, TenantSecretErrorCodes.IdempotencyKeyReused), (otherValue.Status, otherValue.Reason));
        Assert.Equal((409, TenantSecretErrorCodes.IdempotencyKeyReused), (otherMeta.Status, otherMeta.Reason));
        Assert.Equal(1, await host.CountAsync(PlatformCollections.TenantSecrets));
        Assert.Equal(1, await host.CountAsync(PlatformCollections.TenantSecretCommandRequests));
        Assert.Equal(1, await host.CountAsync("audit_outbox"));                                // no second audit record

        // The fingerprint row: the KEK id, no value, no plain digest of the value.
        var row = await host.Raw(PlatformCollections.TenantSecretCommandRequests).Find(FilterDefinition<BsonDocument>.Empty).SingleAsync();
        Assert.Equal(Host.KekIdA, row["FingerprintKekId"].AsString);
        var rowBytes = row.ToBson();
        var digest = SHA256.HashData(Encoding.UTF8.GetBytes(value));
        Assert.Equal(-1, rowBytes.AsSpan().IndexOf(Encoding.UTF8.GetBytes(value)));
        Assert.Equal(-1, rowBytes.AsSpan().IndexOf(digest));
        Assert.DoesNotContain(Convert.ToHexString(digest), row.ToJson(), StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(Convert.ToBase64String(digest), row.ToJson());
        Assert.DoesNotContain(value, row["ResponseBody"].AsString);

        // After a KEK rotation (the old KEK is Previous) the same key + the same value is still the first answer.
        await using (var rotatedKek = await Host.StartOnAsync(_mongo.Client, host.Database, new TenantSecretHostOptions
        {
            KekCurrentId = Host.KekIdB,
            KekCurrent = Host.TestOnlyKekB,
            KekPrevious = new Dictionary<string, string> { [Host.KekIdA] = Host.TestOnlyKekA }
        }))
        {
            var afterRotation = await rotatedKek.WriteAsync(A, UserA, Body(value: value), key);
            var afterRotationOtherValue = await rotatedKek.WriteAsync(A, UserA, Body(value: Sentinel()), key);

            Assert.Equal(201, afterRotation.Status);
            Assert.Equal(first.Data!.Value.GetRawText(), afterRotation.Data!.Value.GetRawText());
            Assert.Equal((409, TenantSecretErrorCodes.IdempotencyKeyReused), (afterRotationOtherValue.Status, afterRotationOtherValue.Reason));
        }

        // The fingerprint's KEK is no longer configured: 503, not a false 409.
        await using (var kekGone = await Host.StartOnAsync(_mongo.Client, host.Database, new TenantSecretHostOptions
        {
            KekCurrentId = Host.KekIdB,
            KekCurrent = Host.TestOnlyKekB
        }))
        {
            var unavailable = await kekGone.WriteAsync(A, UserA, Body(value: value), key);

            Assert.Equal((503, TenantSecretErrorCodes.KeyUnavailable), (unavailable.Status, unavailable.Reason));
        }

        Assert.Equal(1, await host.CountAsync(PlatformCollections.TenantSecrets));
    }

    /// <summary>
    /// A request that lost a race is refused 409 — or, when the transaction's own retries ran out under the write conflict,
    /// answered 503 (retriable; nothing was written).
    /// </summary>
    private static bool IsLostRace(TenantSecretAnswer answer, string conflictCode) =>
        (answer.Status, answer.Reason) == (409, conflictCode) || answer.Status == 503;

    [Fact]
    public async Task The_same_request_sent_at_once_with_one_key_gets_one_answer_and_writes_once()
    {
        await using var host = await HostAsync();
        var key = Host.NewKey();
        var body = Body();

        var answers = await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => host.WriteAsync(A, UserA, body, key)));
        var later = await host.WriteAsync(A, UserA, body, key);

        Assert.Equal(201, later.Status);
        Assert.Contains(answers, a => a.Status == 201);
        Assert.All(answers, a => Assert.True(a.Status is 201 or 503, a.Raw));                 // never a 409 for the same request
        Assert.All(answers.Where(a => a.Status == 201), a => Assert.Equal(later.VaultRef, a.VaultRef));
        Assert.Equal(1, await host.CountAsync(PlatformCollections.TenantSecrets));
        Assert.Equal(1, await host.CountAsync(PlatformCollections.TenantSecretCommandRequests));
        Assert.Equal(1, await host.CountAsync("audit_outbox"));                                 // one record; no refusal record for the twins
    }

    [Fact]
    public async Task Rotation_and_revocation_are_idempotent_too()
    {
        await using var host = await HostAsync();
        var written = await host.WriteAsync(A, UserA, Body());
        var rotateKey = Host.NewKey();
        var revokeKey = Host.NewKey();
        var value = Sentinel();

        var rotated = await host.RotateAsync(A, UserA, written.VaultRef, Host.RotateBody(value, 1), rotateKey);
        var rotatedAgain = await host.RotateAsync(A, UserA, written.VaultRef, Host.RotateBody(value, 1), rotateKey);
        var rotateKeyOtherValue = await host.RotateAsync(A, UserA, written.VaultRef, Host.RotateBody(Sentinel(), 1), rotateKey);
        var revoked = await host.RevokeAsync(A, UserA, written.VaultRef, 2, revokeKey);
        var revokedAgain = await host.RevokeAsync(A, UserA, written.VaultRef, 2, revokeKey);
        var writeKeyReusedForRevoke = await host.RevokeAsync(A, UserA, written.VaultRef, 2, rotateKey);

        Assert.Equal((200, 200), (rotated.Status, rotatedAgain.Status));
        Assert.Equal(rotated.Data!.Value.GetRawText(), rotatedAgain.Data!.Value.GetRawText());
        Assert.Equal((409, TenantSecretErrorCodes.IdempotencyKeyReused), (rotateKeyOtherValue.Status, rotateKeyOtherValue.Reason));
        Assert.Equal((200, 200), (revoked.Status, revokedAgain.Status));
        Assert.Equal(revoked.Data!.Value.GetRawText(), revokedAgain.Data!.Value.GetRawText());
        Assert.Equal((409, TenantSecretErrorCodes.IdempotencyKeyReused), (writeKeyReusedForRevoke.Status, writeKeyReusedForRevoke.Reason));
        Assert.Equal(2, (await host.Secrets.Find(s => s.Id == written.VaultRef).SingleAsync()).SecretVersion);
        Assert.Equal(3, await host.CountAsync("audit_outbox"));   // written, rotated, revoked — a replay records nothing
    }

    // ── AC-15 (the endpoint; the DTO shape is TenantSecretDtoShapeTests) ───────────────────────────────────

    [Fact]
    public async Task Metadata_returns_the_seven_meta_fields_and_computes_Expired()
    {
        var clock = new MutableClock(DateTimeOffset.UtcNow);
        await using var host = await HostAsync(new TenantSecretHostOptions { TimeProvider = clock });
        var expiresAt = clock.Now.UtcDateTime.AddMinutes(10);
        var written = await host.WriteAsync(A, UserA, Host.WriteBody(LegalEntity, "channel-01", "OAuthClientSecret", Sentinel(), expiresAt));

        var active = await host.MetadataAsync(A, written.VaultRef);
        clock.Now = clock.Now.AddMinutes(11);
        var expired = await host.MetadataAsync(A, written.VaultRef);

        Assert.Equal(200, active.Status);
        Assert.Equal(
            new[] { "expiresAt", "name", "secretVersion", "setAt", "setBy", "state", "vaultRef" },
            active.DataMembers.Order(StringComparer.Ordinal));
        var data = active.Data!.Value;
        Assert.Equal(
            (written.VaultRef, "OAuthClientSecret", "Active", 1, UserA.ToString("D")),
            (data.GetProperty("vaultRef").GetString(), data.GetProperty("name").GetString(), data.GetProperty("state").GetString(),
                data.GetProperty("secretVersion").GetInt32(), data.GetProperty("setBy").GetString()));
        Assert.Equal("Expired", expired.Data!.Value.GetProperty("state").GetString());
        Assert.Equal(TenantSecretState.Active, (await host.Secrets.Find(s => s.Id == written.VaultRef).SingleAsync()).State); // never stored
    }
}

/// <summary>A clock a test moves.</summary>
internal sealed class MutableClock(DateTimeOffset now) : TimeProvider
{
    public DateTimeOffset Now { get; set; } = now;

    public override DateTimeOffset GetUtcNow() => Now;
}
