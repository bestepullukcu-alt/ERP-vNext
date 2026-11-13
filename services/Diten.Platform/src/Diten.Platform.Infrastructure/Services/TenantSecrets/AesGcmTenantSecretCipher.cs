using System.Buffers.Binary;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Diten.Platform.Application.Features.TenantSecrets;
using Diten.Platform.Application.Features.TenantSecrets.Ports;
using Diten.Platform.Domain.Entities.TenantSecrets;

namespace Diten.Platform.Infrastructure.Services.TenantSecrets;

/// <summary>What the DEK wrap's additional authenticated data binds: <c>Alg | Id | TenantId | KekId</c>.</summary>
internal sealed record WrapContext(string Id, Guid TenantId, string KekId);

/// <summary>What the value's additional authenticated data binds: <c>Alg | Id | TenantId | LegalEntityId | OwnerModule | ScopeRef | Name | SecretVersion</c>.</summary>
internal sealed record ValueContext(
    string Id, Guid TenantId, Guid? LegalEntityId, string OwnerModule, string ScopeRef, string Name, int SecretVersion);

internal sealed record WrappedDek(byte[] Nonce, byte[] Ciphertext, byte[] Tag);

internal sealed record ValueCipher(byte[] Nonce, byte[] Ciphertext, byte[] Tag);

/// <summary>
/// MOD-0012-FU01 §8.2 — envelope encryption <c>A256GCM-ENV-1</c>, on .NET's own <see cref="AesGcm"/> and <see cref="HKDF"/>
/// (no new package). Per write: a random 256-bit DEK; the value under the DEK (AES-256-GCM, random 96-bit nonce, 128-bit
/// tag); the DEK under the tenant KEK (AES-256-GCM, its own random 96-bit nonce).
/// <code>
/// KEK_tenant = HKDF-SHA256(IKM = master KEK, salt = TenantId (16 bytes, RFC 4122 network order), info = "diten:tenant-secret-vault:kek:1", L = 32)
/// K_idem     = HKDF-SHA256(IKM = master KEK, salt = TenantId,                                    info = "diten:tenant-secret-vault:idem:1", L = 32)
/// AAD        = for each field: 4-byte big-endian length + UTF-8 bytes; first field the algorithm label; Guids "D" lower
///              case; SecretVersion decimal; a null LegalEntityId has length 0.
/// </code>
/// The internal surfaces take the KEK as an EXPLICIT parameter — it is never derived from a context inside them (r3, F-2);
/// the tests call exactly these production members (<c>TenantSecretCipherVectors.json</c> pins the bytes).
/// </summary>
public sealed class AesGcmTenantSecretCipher : ITenantSecretCipher
{
    public const int KeyBytes = 32;
    public const int NonceBytes = 12;
    public const int TagBytes = 16;

    private static readonly byte[] KekInfo = Encoding.UTF8.GetBytes("diten:tenant-secret-vault:kek:1");
    private static readonly byte[] IdempotencyInfo = Encoding.UTF8.GetBytes("diten:tenant-secret-vault:idem:1");

    private readonly IKeyEncryptionKeyProvider _keks;

    public AesGcmTenantSecretCipher(IKeyEncryptionKeyProvider keks)
    {
        _keks = keks ?? throw new ArgumentNullException(nameof(keks));
    }

    public TenantSecretCipherEnvelope Seal(TenantSecretSealContext context, SensitiveSecretValue value)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(value);
        if (!_keks.TryGetCurrent(out var master))
        {
            throw new TenantSecretKeyUnavailableException(null);
        }

        var tenantKek = DeriveTenantKek(master.Material, context.TenantId);
        var dek = RandomNumberGenerator.GetBytes(KeyBytes);
        try
        {
            var sealedValue = EncryptValue(dek, value.Span, ToValueContext(context));
            var wrapped = WrapDek(tenantKek, dek, new WrapContext(context.Id, context.TenantId, master.KekId));
            return new TenantSecretCipherEnvelope
            {
                Alg = TenantSecretCipherEnvelope.AlgorithmV1,
                KekId = master.KekId,
                WrappedDek = wrapped.Ciphertext,
                DekNonce = wrapped.Nonce,
                DekTag = wrapped.Tag,
                ValueNonce = sealedValue.Nonce,
                Ciphertext = sealedValue.Ciphertext,
                ValueTag = sealedValue.Tag
            };
        }
        finally
        {
            CryptographicOperations.ZeroMemory(dek);
            CryptographicOperations.ZeroMemory(tenantKek);
        }
    }

    public SensitiveSecretValue Open(TenantSecretSealContext context, TenantSecretCipherEnvelope envelope)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(envelope);
        if (!_keks.TryGet(envelope.KekId, out var master))
        {
            throw new TenantSecretKeyUnavailableException(envelope.KekId);
        }

        var tenantKek = DeriveTenantKek(master.Material, context.TenantId);
        byte[]? dek = null;
        byte[]? plaintext = null;
        try
        {
            if (!string.Equals(envelope.Alg, TenantSecretCipherEnvelope.AlgorithmV1, StringComparison.Ordinal))
            {
                throw new CryptographicException("The envelope algorithm is not supported.");
            }

            dek = UnwrapDek(
                tenantKek,
                new WrappedDek(envelope.DekNonce, envelope.WrappedDek, envelope.DekTag),
                new WrapContext(context.Id, context.TenantId, envelope.KekId));
            plaintext = DecryptValue(
                dek, new ValueCipher(envelope.ValueNonce, envelope.Ciphertext, envelope.ValueTag), ToValueContext(context));
            return new SensitiveSecretValue(plaintext);
        }
        catch (CryptographicException exception)
        {
            throw new TenantSecretIntegrityException(exception);
        }
        finally
        {
            CryptographicOperations.ZeroMemory(tenantKek);
            if (dek is not null)
            {
                CryptographicOperations.ZeroMemory(dek);
            }

            if (plaintext is not null)
            {
                CryptographicOperations.ZeroMemory(plaintext);
            }
        }
    }

    public TenantSecretValueMac ComputeValueMac(Guid tenantId, string? kekId, SensitiveSecretValue value)
    {
        ArgumentNullException.ThrowIfNull(value);
        TenantSecretMasterKek master;
        if (kekId is null)
        {
            if (!_keks.TryGetCurrent(out master))
            {
                throw new TenantSecretKeyUnavailableException(null);
            }
        }
        else if (!_keks.TryGet(kekId, out master))
        {
            throw new TenantSecretKeyUnavailableException(kekId);
        }

        var key = DeriveIdempotencyKey(master.Material, tenantId);
        try
        {
            return new TenantSecretValueMac(master.KekId, Convert.ToHexString(HMACSHA256.HashData(key, value.Span)).ToLowerInvariant());
        }
        finally
        {
            CryptographicOperations.ZeroMemory(key);
        }
    }

    // ── Internal surfaces (§10). The KEK / DEK is always an explicit parameter. ─────────────────────────────

    internal static byte[] DeriveTenantKek(ReadOnlySpan<byte> masterKek, Guid tenantId) =>
        Derive(masterKek, tenantId, KekInfo);

    internal static byte[] DeriveIdempotencyKey(ReadOnlySpan<byte> masterKek, Guid tenantId) =>
        Derive(masterKek, tenantId, IdempotencyInfo);

    internal static WrappedDek WrapDek(ReadOnlySpan<byte> tenantKek, ReadOnlySpan<byte> dek, WrapContext wrapContext) =>
        WrapDek(tenantKek, dek, wrapContext, NewNonce());

    /// <summary>The same with a given nonce — only the known-answer test passes one.</summary>
    internal static WrappedDek WrapDek(
        ReadOnlySpan<byte> tenantKek, ReadOnlySpan<byte> dek, WrapContext wrapContext, ReadOnlySpan<byte> nonce)
    {
        var (ciphertext, tag) = Encrypt(tenantKek, nonce, dek, WrapAad(wrapContext));
        return new WrappedDek(nonce.ToArray(), ciphertext, tag);
    }

    /// <exception cref="CryptographicException">The tag does not verify: another KEK, another record's wrap context, tampering.</exception>
    internal static byte[] UnwrapDek(ReadOnlySpan<byte> tenantKek, WrappedDek wrapped, WrapContext wrapContext) =>
        Decrypt(tenantKek, wrapped.Nonce, wrapped.Ciphertext, wrapped.Tag, WrapAad(wrapContext));

    internal static ValueCipher EncryptValue(ReadOnlySpan<byte> dek, ReadOnlySpan<byte> plaintext, ValueContext valueContext) =>
        EncryptValue(dek, plaintext, valueContext, NewNonce());

    /// <summary>The same with a given nonce — only the known-answer test passes one.</summary>
    internal static ValueCipher EncryptValue(
        ReadOnlySpan<byte> dek, ReadOnlySpan<byte> plaintext, ValueContext valueContext, ReadOnlySpan<byte> nonce)
    {
        var (ciphertext, tag) = Encrypt(dek, nonce, plaintext, ValueAad(valueContext));
        return new ValueCipher(nonce.ToArray(), ciphertext, tag);
    }

    /// <exception cref="CryptographicException">The tag does not verify.</exception>
    internal static byte[] DecryptValue(ReadOnlySpan<byte> dek, ValueCipher cipher, ValueContext valueContext) =>
        Decrypt(dek, cipher.Nonce, cipher.Ciphertext, cipher.Tag, ValueAad(valueContext));

    /// <summary>The HKDF salt: the tenant id as 16 bytes in RFC 4122 network order (not <c>Guid.ToByteArray()</c>'s mixed order).</summary>
    internal static byte[] TenantSalt(Guid tenantId)
    {
        var salt = new byte[16];
        if (!tenantId.TryWriteBytes(salt, bigEndian: true, out _))
        {
            throw new CryptographicException("The tenant id could not be encoded.");
        }

        return salt;
    }

    internal static byte[] WrapAad(WrapContext context) =>
        Aad(TenantSecretCipherEnvelope.AlgorithmV1, context.Id, context.TenantId.ToString("D"), context.KekId);

    internal static byte[] ValueAad(ValueContext context) =>
        Aad(
            TenantSecretCipherEnvelope.AlgorithmV1,
            context.Id,
            context.TenantId.ToString("D"),
            context.LegalEntityId?.ToString("D") ?? string.Empty,
            context.OwnerModule,
            context.ScopeRef,
            context.Name,
            context.SecretVersion.ToString(CultureInfo.InvariantCulture));

    /// <summary>A fresh random 96-bit nonce for every encryption.</summary>
    internal static byte[] NewNonce() => RandomNumberGenerator.GetBytes(NonceBytes);

    private static ValueContext ToValueContext(TenantSecretSealContext context) =>
        new(context.Id, context.TenantId, context.LegalEntityId, context.OwnerModule, context.ScopeRef, context.Name, context.SecretVersion);

    private static byte[] Derive(ReadOnlySpan<byte> masterKek, Guid tenantId, byte[] info)
    {
        if (masterKek.Length != KeyBytes)
        {
            throw new CryptographicException("The master key-encryption key must be 32 bytes.");
        }

        var output = new byte[KeyBytes];
        HKDF.DeriveKey(HashAlgorithmName.SHA256, masterKek, output, TenantSalt(tenantId), info);
        return output;
    }

    private static byte[] Aad(params string[] fields)
    {
        using var buffer = new MemoryStream();
        Span<byte> length = stackalloc byte[4];
        foreach (var field in fields)
        {
            var bytes = Encoding.UTF8.GetBytes(field);
            BinaryPrimitives.WriteInt32BigEndian(length, bytes.Length);
            buffer.Write(length);
            buffer.Write(bytes);
        }

        return buffer.ToArray();
    }

    private static (byte[] Ciphertext, byte[] Tag) Encrypt(
        ReadOnlySpan<byte> key, ReadOnlySpan<byte> nonce, ReadOnlySpan<byte> plaintext, byte[] aad)
    {
        if (key.Length != KeyBytes || nonce.Length != NonceBytes)
        {
            throw new CryptographicException("The key or nonce length is invalid.");
        }

        var ciphertext = new byte[plaintext.Length];
        var tag = new byte[TagBytes];
        using var aes = new AesGcm(key, TagBytes);
        aes.Encrypt(nonce, plaintext, ciphertext, tag, aad);
        return (ciphertext, tag);
    }

    private static byte[] Decrypt(ReadOnlySpan<byte> key, byte[] nonce, byte[] ciphertext, byte[] tag, byte[] aad)
    {
        if (key.Length != KeyBytes || nonce is not { Length: NonceBytes } || tag is not { Length: TagBytes } || ciphertext is null)
        {
            throw new CryptographicException("The envelope is malformed.");
        }

        var plaintext = new byte[ciphertext.Length];
        using var aes = new AesGcm(key, TagBytes);
        aes.Decrypt(nonce, ciphertext, tag, plaintext, aad);
        return plaintext;
    }
}
