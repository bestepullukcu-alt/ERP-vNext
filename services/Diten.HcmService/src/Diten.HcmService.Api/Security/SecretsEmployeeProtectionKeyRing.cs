using Diten.BuildingBlocks.Security.Secrets;
using Diten.HcmService.Application.Common.Protection;

namespace Diten.HcmService.Api.Security;

/// <summary>
/// The keys of the field protection from the secret store. In Production a key is read only from the process environment. There
/// is no default and no development key: without its keys the service does not start anywhere.
/// </summary>
public sealed class SecretsEmployeeProtectionKeyRing(ISecretsProvider secrets, IConfiguration configuration) : IEmployeeProtectionKeyRing
{
    private EmployeeProtectionKeys? _keys;

    public EmployeeProtectionKeys Keys
        => _keys ?? throw new InvalidOperationException("The employee protection keys are not loaded.");

    public async Task<EmployeeProtectionKeys> LoadAsync(CancellationToken cancellationToken)
    {
        _keys = EmployeeProtectionKeys.Create(
            await ReadAsync(EmployeeProtectionSettings.EncryptionKeys, cancellationToken),
            configuration[EmployeeProtectionSettings.CurrentEncryptionKeyVersion],
            await ReadAsync(EmployeeProtectionSettings.DigestKeys, cancellationToken),
            configuration[EmployeeProtectionSettings.CurrentDigestKeyVersion]);
        return _keys;
    }

    private async Task<Dictionary<string, string>> ReadAsync(string setting, CancellationToken cancellationToken)
        => (await secrets.GetSecretsAsync(setting, cancellationToken))
            .ToDictionary(secret => secret.Key[(setting.Length + 1)..], secret => secret.Value, StringComparer.Ordinal);
}
