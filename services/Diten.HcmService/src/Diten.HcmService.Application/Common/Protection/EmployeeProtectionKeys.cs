using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Diten.HcmService.Domain.Entities;

namespace Diten.HcmService.Application.Common.Protection;

/// <summary>The checked keys: every configured version of the encryption and of the digest key, and which one new writes use.</summary>
public sealed partial class EmployeeProtectionKeys
{
    public const int KeyLength = 32;

    private readonly IReadOnlyDictionary<string, byte[]> _encryptionKeys;
    private readonly IReadOnlyDictionary<string, byte[]> _digestKeys;

    private EmployeeProtectionKeys(
        IReadOnlyDictionary<string, byte[]> encryptionKeys,
        string currentEncryptionKeyVersion,
        IReadOnlyDictionary<string, byte[]> digestKeys,
        string currentDigestKeyVersion)
    {
        _encryptionKeys = encryptionKeys;
        CurrentEncryptionKeyVersion = currentEncryptionKeyVersion;
        _digestKeys = digestKeys;
        CurrentDigestKeyVersion = currentDigestKeyVersion;
    }

    public string CurrentEncryptionKeyVersion { get; }

    public string CurrentDigestKeyVersion { get; }

    public IReadOnlyList<string> EncryptionKeyVersions => _encryptionKeys.Keys.Order(StringComparer.Ordinal).ToArray();

    public IReadOnlyList<string> DigestKeyVersions => _digestKeys.Keys.Order(StringComparer.Ordinal).ToArray();

    public byte[]? FindEncryptionKey(string? version) => version is null ? null : _encryptionKeys.GetValueOrDefault(version);

    public byte[]? FindDigestKey(string version) => _digestKeys.GetValueOrDefault(version);

    /// <summary>
    /// What is remembered of a key at its first use: a digest of a fixed text that also holds the kind of the key. The key cannot
    /// be found from it.
    /// </summary>
    public string CheckDigest(EmployeeProtectionKeyKind kind, string version)
    {
        var key = kind switch
        {
            EmployeeProtectionKeyKind.Encryption => FindEncryptionKey(version),
            EmployeeProtectionKeyKind.Digest => FindDigestKey(version),
            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };
        ArgumentNullException.ThrowIfNull(key, nameof(version));
        return Convert.ToBase64String(HMACSHA256.HashData(key, Encoding.UTF8.GetBytes($"hcm.employee.key-check|1|{kind}")));
    }

    /// <summary>Checks the settings and refuses with the name of the setting that is wrong; a value is never in the reason.</summary>
    public static EmployeeProtectionKeys Create(
        IReadOnlyDictionary<string, string> encryptionKeys,
        string? currentEncryptionKeyVersion,
        IReadOnlyDictionary<string, string> digestKeys,
        string? currentDigestKeyVersion)
    {
        ArgumentNullException.ThrowIfNull(encryptionKeys);
        ArgumentNullException.ThrowIfNull(digestKeys);

        var encryption = Decode(EmployeeProtectionSettings.EncryptionKeys, encryptionKeys);
        var digest = Decode(EmployeeProtectionSettings.DigestKeys, digestKeys);
        RefuseSharedBytes(encryption, digest);

        return new EmployeeProtectionKeys(
            encryption,
            RequireCurrent(EmployeeProtectionSettings.CurrentEncryptionKeyVersion, currentEncryptionKeyVersion, EmployeeProtectionSettings.EncryptionKeys, encryption),
            digest,
            RequireCurrent(EmployeeProtectionSettings.CurrentDigestKeyVersion, currentDigestKeyVersion, EmployeeProtectionSettings.DigestKeys, digest));
    }

    private static Dictionary<string, byte[]> Decode(string setting, IReadOnlyDictionary<string, string> values)
    {
        if (values.Count == 0)
        {
            throw new HcmStartupException($"The setting '{setting}' holds no key.");
        }

        var keys = new Dictionary<string, byte[]>(StringComparer.Ordinal);
        foreach (var (version, value) in values)
        {
            if (!VersionName().IsMatch(version))
            {
                // The name itself is not repeated: a key pasted in the wrong place would end up in the log.
                throw new HcmStartupException($"The setting '{setting}' holds a key version whose name is not lower-case letters and digits.");
            }

            var bytes = new byte[KeyLength + 1];
            if (!Convert.TryFromBase64String(value.Trim(), bytes, out var length) || length != KeyLength)
            {
                throw new HcmStartupException($"The setting '{setting}:{version}' is not {KeyLength} bytes in base64.");
            }

            keys[version] = bytes[..KeyLength];
        }

        return keys;
    }

    private static void RefuseSharedBytes(Dictionary<string, byte[]> encryptionKeys, Dictionary<string, byte[]> digestKeys)
    {
        var seen = new Dictionary<string, string>(StringComparer.Ordinal);
        var all = encryptionKeys.Select(key => (Setting: $"{EmployeeProtectionSettings.EncryptionKeys}:{key.Key}", key.Value))
            .Concat(digestKeys.Select(key => (Setting: $"{EmployeeProtectionSettings.DigestKeys}:{key.Key}", key.Value)));

        foreach (var (setting, bytes) in all)
        {
            if (!seen.TryAdd(Convert.ToBase64String(bytes), setting))
            {
                throw new HcmStartupException($"The settings '{seen[Convert.ToBase64String(bytes)]}' and '{setting}' hold the same key.");
            }
        }
    }

    private static string RequireCurrent(string setting, string? version, string keysSetting, Dictionary<string, byte[]> keys)
    {
        if (string.IsNullOrWhiteSpace(version))
        {
            throw new HcmStartupException($"The setting '{setting}' is missing.");
        }

        return keys.ContainsKey(version)
            ? version
            : throw new HcmStartupException($"The setting '{setting}' names a version that '{keysSetting}' does not hold.");
    }

    [GeneratedRegex("^[a-z0-9]+\\z", RegexOptions.CultureInvariant)]
    private static partial Regex VersionName();
}
