using Diten.Platform.Application.Features.TenantSecrets.Ports;
using Microsoft.Extensions.Options;

namespace Diten.Platform.Infrastructure.Services.TenantSecrets;

/// <summary>
/// MOD-0012-FU01 §8.2 (v1, Q-1) — the master KEKs from the Platform host's environment, read through the MOD-0012
/// <c>ISecretsProvider</c> into <see cref="TenantSecretVaultOptions"/> and validated at start-up. Decoded once, on first
/// use. A KMS / HSM adapter replaces this class behind <see cref="IKeyEncryptionKeyProvider"/>.
/// </summary>
public sealed class EnvironmentKeyEncryptionKeyProvider : IKeyEncryptionKeyProvider
{
    private readonly Lazy<(TenantSecretMasterKek? Current, IReadOnlyDictionary<string, TenantSecretMasterKek> ById)> _keys;

    public EnvironmentKeyEncryptionKeyProvider(IOptions<TenantSecretVaultOptions> options)
    {
        ArgumentNullException.ThrowIfNull(options);
        _keys = new(() => Load(options.Value));
    }

    public bool TryGetCurrent(out TenantSecretMasterKek kek)
    {
        kek = _keys.Value.Current!;
        return kek is not null;
    }

    public bool TryGet(string kekId, out TenantSecretMasterKek kek)
    {
        kek = null!;
        return kekId is not null && _keys.Value.ById.TryGetValue(kekId, out kek!);
    }

    private static (TenantSecretMasterKek?, IReadOnlyDictionary<string, TenantSecretMasterKek>) Load(TenantSecretVaultOptions options)
    {
        var byId = new Dictionary<string, TenantSecretMasterKek>(StringComparer.Ordinal);
        TenantSecretMasterKek? current = null;
        if (!string.IsNullOrEmpty(options.CurrentId) && !string.IsNullOrEmpty(options.Current)
            && TenantSecretVaultOptionsValidator.KeyRule(options.Current, out var bytes) is null)
        {
            current = new TenantSecretMasterKek(options.CurrentId, bytes);
            byId[current.KekId] = current;
        }

        foreach (var entry in options.Previous ?? [])
        {
            if (!string.IsNullOrEmpty(entry.Id) && !string.IsNullOrEmpty(entry.Value) && !byId.ContainsKey(entry.Id)
                && TenantSecretVaultOptionsValidator.KeyRule(entry.Value, out var previous) is null)
            {
                byId[entry.Id] = new TenantSecretMasterKek(entry.Id, previous);
            }
        }

        return (current, byId);
    }
}
