using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Diten.Platform.Application.Features.TenantSecrets;
using Diten.Platform.Application.Features.TenantSecrets.Ports;
using Diten.Platform.Infrastructure.Services.TenantSecrets;
using Microsoft.Extensions.Options;
using Xunit;

namespace Diten.Platform.Application.Tests.TenantSecrets;

/// <summary>
/// MOD-0012-FU01 AC-3 (a) / AC-4 (a) — known-answer test. <c>TenantSecretCipherVectors.json</c> was produced by an
/// implementation independent of the production cipher (Node.js crypto); every expected byte string is compared with what
/// the PRODUCTION <see cref="AesGcmTenantSecretCipher"/> produces for the same inputs. All keys in the file are test-only.
/// </summary>
public sealed class TenantSecretCipherVectorTests
{
    private static readonly JsonElement Vectors = Load();

    private static JsonElement Load()
    {
        var path = Path.Combine(RepoPaths.Root(), "services", "Diten.Platform", "tests", "Diten.Platform.Application.Tests",
            "TenantSecrets", "TenantSecretCipherVectors.json");
        using var document = JsonDocument.Parse(File.ReadAllText(path));
        return document.RootElement.Clone();
    }

    private static byte[] Hex(string name) => Convert.FromHexString(Vectors.GetProperty(name).GetString()!);

    private static string Hex(byte[] bytes) => Convert.ToHexString(bytes).ToLowerInvariant();

    [Fact]
    public void The_tenant_salt_and_the_derived_keys_match_the_vectors()
    {
        var master = Hex("testOnlyMasterKekHex");
        var tenantA = Guid.Parse(Vectors.GetProperty("tenantA").GetString()!);
        var tenantB = Guid.Parse(Vectors.GetProperty("tenantB").GetString()!);

        Assert.Equal(Vectors.GetProperty("expectedTenantSaltAHex").GetString(), Hex(AesGcmTenantSecretCipher.TenantSalt(tenantA)));
        Assert.Equal(Vectors.GetProperty("expectedDerivedTenantKekAHex").GetString(), Hex(AesGcmTenantSecretCipher.DeriveTenantKek(master, tenantA)));
        Assert.Equal(Vectors.GetProperty("expectedDerivedTenantKekBHex").GetString(), Hex(AesGcmTenantSecretCipher.DeriveTenantKek(master, tenantB)));
        Assert.Equal(Vectors.GetProperty("expectedIdempotencyKeyAHex").GetString(), Hex(AesGcmTenantSecretCipher.DeriveIdempotencyKey(master, tenantA)));
    }

    [Fact]
    public void The_idempotency_mac_matches_the_vector()
    {
        var tenantA = Guid.Parse(Vectors.GetProperty("tenantA").GetString()!);
        var cipher = new AesGcmTenantSecretCipher(new FixedKeks(("vector-kek", Hex("testOnlyMasterKekHex"))));
        using var value = SensitiveSecretValue.FromUtf8(Vectors.GetProperty("plaintextUtf8").GetString()!);

        var mac = cipher.ComputeValueMac(tenantA, null, value);

        Assert.Equal("vector-kek", mac.KekId);
        Assert.Equal(Vectors.GetProperty("expectedValueMacAHex").GetString(), mac.MacHex);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void Aad_wrapped_dek_ciphertext_and_tags_match_the_vectors(int index)
    {
        var vector = Vectors.GetProperty("cases")[index];
        var master = Hex("testOnlyMasterKekHex");
        var dek = Hex("testOnlyDekHex");
        var tenant = Guid.Parse(vector.GetProperty("tenantId").GetString()!);
        var legalEntity = vector.GetProperty("legalEntityId").ValueKind == JsonValueKind.Null
            ? (Guid?)null
            : Guid.Parse(vector.GetProperty("legalEntityId").GetString()!);
        var valueContext = new ValueContext(
            vector.GetProperty("id").GetString()!, tenant, legalEntity, vector.GetProperty("ownerModule").GetString()!,
            vector.GetProperty("scopeRef").GetString()!, vector.GetProperty("name").GetString()!, vector.GetProperty("secretVersion").GetInt32());
        var wrapContext = new WrapContext(valueContext.Id, tenant, vector.GetProperty("kekId").GetString()!);
        var plaintext = Encoding.UTF8.GetBytes(Vectors.GetProperty("plaintextUtf8").GetString()!);
        var tenantKek = AesGcmTenantSecretCipher.DeriveTenantKek(master, tenant);

        var value = AesGcmTenantSecretCipher.EncryptValue(dek, plaintext, valueContext, Hex("valueNonceHex"));
        var wrapped = AesGcmTenantSecretCipher.WrapDek(tenantKek, dek, wrapContext, Hex("dekNonceHex"));

        Assert.Equal(vector.GetProperty("expectedValueAadHex").GetString(), Hex(AesGcmTenantSecretCipher.ValueAad(valueContext)));
        Assert.Equal(vector.GetProperty("expectedWrapAadHex").GetString(), Hex(AesGcmTenantSecretCipher.WrapAad(wrapContext)));
        Assert.Equal(vector.GetProperty("expectedCiphertextHex").GetString(), Hex(value.Ciphertext));
        Assert.Equal(vector.GetProperty("expectedValueTagHex").GetString(), Hex(value.Tag));
        Assert.Equal(vector.GetProperty("expectedWrappedDekHex").GetString(), Hex(wrapped.Ciphertext));
        Assert.Equal(vector.GetProperty("expectedDekTagHex").GetString(), Hex(wrapped.Tag));

        // …and the vector's bytes open again with the production decrypt side.
        Assert.Equal(dek, AesGcmTenantSecretCipher.UnwrapDek(tenantKek, wrapped, wrapContext));
        Assert.Equal(plaintext, AesGcmTenantSecretCipher.DecryptValue(dek, value, valueContext));
    }
}

/// <summary>
/// MOD-0012-FU01 AC-2, AC-3 (c), AC-4 — isolated unit cases on the PRODUCTION cipher's internal surfaces; each property is
/// measured so that no other property can mask it (F-3). Keys are random per test.
/// </summary>
public sealed class TenantSecretCipherTests
{
    private static readonly Guid TenantA = Guid.Parse("0012f001-0000-4000-8000-00000000a0a1");
    private static readonly Guid TenantB = Guid.Parse("0012f001-0000-4000-8000-00000000b0b2");

    private static ValueContext Value(string id = "0012f001-1111-4000-8000-000000000001", int version = 1) =>
        new(id, TenantA, Guid.Parse("0012f001-2222-4000-8000-000000000002"), "MOD-0179", "channel-01", "ApiKey", version);

    [Fact]
    public void SameDekSamePlaintext_DistinctNonceAndCiphertext()
    {
        var dek = RandomNumberGenerator.GetBytes(32);
        var plaintext = Encoding.UTF8.GetBytes("the same plaintext, twice");

        var first = AesGcmTenantSecretCipher.EncryptValue(dek, plaintext, Value());
        var second = AesGcmTenantSecretCipher.EncryptValue(dek, plaintext, Value());

        Assert.NotEqual(first.Nonce, second.Nonce);
        Assert.NotEqual(first.Ciphertext, second.Ciphertext);
        Assert.Equal(12, first.Nonce.Length);
        Assert.Equal(16, first.Tag.Length);
    }

    [Fact]
    public void SameKekSameDek_Wrapped_twice_has_distinct_nonces()
    {
        var kek = AesGcmTenantSecretCipher.DeriveTenantKek(RandomNumberGenerator.GetBytes(32), TenantA);
        var dek = RandomNumberGenerator.GetBytes(32);
        var context = new WrapContext("x", TenantA, "kek");

        Assert.NotEqual(
            AesGcmTenantSecretCipher.WrapDek(kek, dek, context).Nonce,
            AesGcmTenantSecretCipher.WrapDek(kek, dek, context).Nonce);
    }

    [Fact]
    public void EncryptValue_never_returns_the_plaintext()
    {
        var plaintext = Encoding.UTF8.GetBytes("sentinel-" + Guid.NewGuid().ToString("N"));

        var cipher = AesGcmTenantSecretCipher.EncryptValue(RandomNumberGenerator.GetBytes(32), plaintext, Value());

        Assert.NotEqual(plaintext, cipher.Ciphertext);
        Assert.Equal(-1, cipher.Ciphertext.AsSpan().IndexOf(plaintext.AsSpan(0, 8)));
    }

    [Fact]
    public void WrapContextOfOtherRecord_CannotUnwrap()
    {
        // The same tenant and the same KEK; only the wrap context's record id differs (AC-3 (c)).
        var kek = AesGcmTenantSecretCipher.DeriveTenantKek(RandomNumberGenerator.GetBytes(32), TenantA);
        var dek = RandomNumberGenerator.GetBytes(32);
        var contextX = new WrapContext("0012f001-1111-4000-8000-00000000000a", TenantA, "kek-1");
        var contextY = contextX with { Id = "0012f001-1111-4000-8000-00000000000b" };
        var wrappedX = AesGcmTenantSecretCipher.WrapDek(kek, dek, contextX);

        Assert.Equal(dek, AesGcmTenantSecretCipher.UnwrapDek(kek, wrappedX, contextX));
        Assert.ThrowsAny<CryptographicException>(() => AesGcmTenantSecretCipher.UnwrapDek(kek, wrappedX, contextY));
        Assert.ThrowsAny<CryptographicException>(() =>
            AesGcmTenantSecretCipher.UnwrapDek(kek, wrappedX, contextX with { KekId = "kek-2" }));
    }

    [Fact]
    public void A_changed_value_context_field_cannot_decrypt()
    {
        var dek = RandomNumberGenerator.GetBytes(32);
        var cipher = AesGcmTenantSecretCipher.EncryptValue(dek, Encoding.UTF8.GetBytes("bound to its meta"), Value());

        Assert.ThrowsAny<CryptographicException>(() => AesGcmTenantSecretCipher.DecryptValue(dek, cipher, Value(version: 2)));
        Assert.ThrowsAny<CryptographicException>(() => AesGcmTenantSecretCipher.DecryptValue(dek, cipher, Value() with { Name = "OAuthClientSecret" }));
        Assert.ThrowsAny<CryptographicException>(() => AesGcmTenantSecretCipher.DecryptValue(dek, cipher, Value() with { ScopeRef = "channel-02" }));
        Assert.ThrowsAny<CryptographicException>(() => AesGcmTenantSecretCipher.DecryptValue(dek, cipher, Value() with { LegalEntityId = null }));
    }

    [Fact]
    public void DerivedKeks_DifferPerTenant_AndMatchVectors()
    {
        var master = RandomNumberGenerator.GetBytes(32);

        var kekA = AesGcmTenantSecretCipher.DeriveTenantKek(master, TenantA);
        var kekB = AesGcmTenantSecretCipher.DeriveTenantKek(master, TenantB);

        Assert.NotEqual(kekA, kekB);
        Assert.Equal(kekA, AesGcmTenantSecretCipher.DeriveTenantKek(master, TenantA));
        Assert.NotEqual(kekA, AesGcmTenantSecretCipher.DeriveIdempotencyKey(master, TenantA));
        Assert.Equal(32, kekA.Length);
        // The byte-exact expected value for a fixed master key is TenantSecretCipherVectorTests' first case.
    }

    [Fact]
    public void UnwrapDek_OtherTenantKek_SameWrapContext_Throws()
    {
        // The SAME wrap context (the same AAD); only the KEK differs (AC-4 (b)).
        var master = RandomNumberGenerator.GetBytes(32);
        var kekA = AesGcmTenantSecretCipher.DeriveTenantKek(master, TenantA);
        var kekB = AesGcmTenantSecretCipher.DeriveTenantKek(master, TenantB);
        var dek = RandomNumberGenerator.GetBytes(32);
        var contextA = new WrapContext("0012f001-1111-4000-8000-00000000000a", TenantA, "kek-1");
        var wrappedA = AesGcmTenantSecretCipher.WrapDek(kekA, dek, contextA);

        Assert.Equal(dek, AesGcmTenantSecretCipher.UnwrapDek(kekA, wrappedA, contextA));
        Assert.ThrowsAny<CryptographicException>(() => AesGcmTenantSecretCipher.UnwrapDek(kekB, wrappedA, contextA));
    }

    [Fact]
    public void Seal_and_Open_round_trip_and_the_port_reports_integrity_and_key_failures()
    {
        var keyA = RandomNumberGenerator.GetBytes(32);
        var cipher = new AesGcmTenantSecretCipher(new FixedKeks(("kek-a", keyA)));
        var context = new TenantSecretSealContext("0012f001-1111-4000-8000-00000000000a", TenantA, null, "MOD-0179", "s", "ApiKey", 1);
        using var value = SensitiveSecretValue.FromUtf8("line one\nline two — ğ");

        var envelope = cipher.Seal(context, value);
        using var opened = cipher.Open(context, envelope);

        Assert.Equal("A256GCM-ENV-1", envelope.Alg);
        Assert.Equal("kek-a", envelope.KekId);
        Assert.Equal((32, 12, 16, 12, 16), (envelope.WrappedDek.Length, envelope.DekNonce.Length, envelope.DekTag.Length, envelope.ValueNonce.Length, envelope.ValueTag.Length));
        Assert.True(value.Span.SequenceEqual(opened.Span));

        // Another tenant, another version, another KEK under the same id: integrity. An unknown id: key unavailable.
        Assert.Throws<TenantSecretIntegrityException>(() => cipher.Open(context with { TenantId = TenantB }, envelope));
        Assert.Throws<TenantSecretIntegrityException>(() => cipher.Open(context with { SecretVersion = 2 }, envelope));
        var otherKeySameId = new AesGcmTenantSecretCipher(new FixedKeks(("kek-a", RandomNumberGenerator.GetBytes(32))));
        Assert.Throws<TenantSecretIntegrityException>(() => otherKeySameId.Open(context, envelope));
        var unknownId = new AesGcmTenantSecretCipher(new FixedKeks(("kek-z", keyA)));
        Assert.Equal("kek-a", Assert.Throws<TenantSecretKeyUnavailableException>(() => unknownId.Open(context, envelope)).KekId);
        Assert.Throws<TenantSecretKeyUnavailableException>(() => new AesGcmTenantSecretCipher(new FixedKeks()).Seal(context, value));
    }

    [Fact]
    public void The_environment_provider_serves_the_current_and_previous_keys_by_id()
    {
        var provider = new EnvironmentKeyEncryptionKeyProvider(Options.Create(new TenantSecretVaultOptions
        {
            CurrentId = "kek-2",
            Current = TenantSecretHttpHost.TestOnlyKekB,
            Previous = [new TenantSecretVaultPreviousKek { Id = "kek-1", Value = TenantSecretHttpHost.TestOnlyKekA }]
        }));

        Assert.True(provider.TryGetCurrent(out var current));
        Assert.Equal("kek-2", current.KekId);
        Assert.True(provider.TryGet("kek-1", out var previous));
        Assert.True(previous.Material.SequenceEqual(Convert.FromBase64String(TenantSecretHttpHost.TestOnlyKekA)));
        Assert.False(provider.TryGet("kek-0", out _));
        Assert.DoesNotContain(TenantSecretHttpHost.TestOnlyKekB, current.ToString());

        Assert.False(new EnvironmentKeyEncryptionKeyProvider(Options.Create(new TenantSecretVaultOptions())).TryGetCurrent(out _));
    }
}

/// <summary>A KEK provider over given keys; the first is the current one.</summary>
internal sealed class FixedKeks(params (string Id, byte[] Key)[] keys) : IKeyEncryptionKeyProvider
{
    public bool TryGetCurrent(out TenantSecretMasterKek kek)
    {
        kek = keys.Length == 0 ? null! : new TenantSecretMasterKek(keys[0].Id, keys[0].Key);
        return keys.Length != 0;
    }

    public bool TryGet(string kekId, out TenantSecretMasterKek kek)
    {
        var match = keys.Where(key => key.Id == kekId).ToArray();
        kek = match.Length == 0 ? null! : new TenantSecretMasterKek(match[0].Id, match[0].Key);
        return match.Length != 0;
    }
}
