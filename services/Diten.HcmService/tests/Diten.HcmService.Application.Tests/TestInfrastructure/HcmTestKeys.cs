using System.Security.Cryptography;
using Diten.HcmService.Application.Common.Protection;

namespace Diten.HcmService.Application.Tests.TestInfrastructure;

/// <summary>Keys that are random on every run; a fixed key in a test would be a key in the repository.</summary>
internal static class HcmTestKeys
{
    public static string Random() => Convert.ToBase64String(RandomNumberGenerator.GetBytes(EmployeeProtectionKeys.KeyLength));

    /// <summary>The keys every service of this test run starts with, so that it can start on a database of another test.</summary>
    public static IReadOnlyDictionary<string, string?> OfThisRun { get; } = Settings();

    /// <summary>New settings of one version, <c>k1</c>, of each key.</summary>
    public static Dictionary<string, string?> Settings()
        => new(StringComparer.Ordinal)
        {
            [$"{EmployeeProtectionSettings.EncryptionKeys}:k1"] = Random(),
            [$"{EmployeeProtectionSettings.DigestKeys}:k1"] = Random(),
            [EmployeeProtectionSettings.CurrentEncryptionKeyVersion] = "k1",
            [EmployeeProtectionSettings.CurrentDigestKeyVersion] = "k1"
        };

    /// <summary>The same keys and a new version <c>k2</c> of each, which new writes use.</summary>
    public static Dictionary<string, string?> WithNewVersion(IReadOnlyDictionary<string, string?> settings)
        => new(settings, StringComparer.Ordinal)
        {
            [$"{EmployeeProtectionSettings.EncryptionKeys}:k2"] = Random(),
            [$"{EmployeeProtectionSettings.DigestKeys}:k2"] = Random(),
            [EmployeeProtectionSettings.CurrentEncryptionKeyVersion] = "k2",
            [EmployeeProtectionSettings.CurrentDigestKeyVersion] = "k2"
        };

    /// <summary>The protector a service with these settings has, to write or read a record beside it.</summary>
    public static IEmployeeFieldProtector ProtectorOf(IReadOnlyDictionary<string, string?> settings)
    {
        Dictionary<string, string> Keys(string setting) => settings
            .Where(item => item.Key.StartsWith(setting + ":", StringComparison.Ordinal) && item.Value is not null)
            .ToDictionary(item => item.Key[(setting.Length + 1)..], item => item.Value!, StringComparer.Ordinal);

        return new EmployeeFieldProtector(new FixedKeyRing(EmployeeProtectionKeys.Create(
            Keys(EmployeeProtectionSettings.EncryptionKeys),
            settings[EmployeeProtectionSettings.CurrentEncryptionKeyVersion],
            Keys(EmployeeProtectionSettings.DigestKeys),
            settings[EmployeeProtectionSettings.CurrentDigestKeyVersion])));
    }

    public static IEmployeeFieldProtector Protector() => new EmployeeFieldProtector(Ring("k1", "k1"));

    public static FixedKeyRing Ring(string currentEncryption, string currentDigest)
        => new(EmployeeProtectionKeys.Create(
            new Dictionary<string, string> { [currentEncryption] = Random() },
            currentEncryption,
            new Dictionary<string, string> { [currentDigest] = Random() },
            currentDigest));

    internal sealed class FixedKeyRing(EmployeeProtectionKeys keys) : IEmployeeProtectionKeyRing
    {
        public EmployeeProtectionKeys Keys { get; } = keys;

        public Task<EmployeeProtectionKeys> LoadAsync(CancellationToken cancellationToken) => Task.FromResult(Keys);
    }
}
