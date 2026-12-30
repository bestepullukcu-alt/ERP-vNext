using Diten.HcmService.Application.Common.Protection;
using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Domain.Repositories;
using Diten.HcmService.Persistence;

namespace Diten.HcmService.Api.BackgroundJobs;

/// <summary>
/// Says how many records still hold values of an older key, one number for each collection. The lines name no tenant, no record
/// and no key.
/// </summary>
public sealed class ProtectionRenewalStatus(
    IConfiguration configuration,
    IEmployeeProtectionKeyRing keyRing,
    IServiceScopeFactory scopeFactory,
    ILogger<ProtectionRenewalStatus> logger)
{
    /// <summary>Off unless the setting is exactly true.</summary>
    public bool IsRenewalEnabled => bool.TryParse(configuration[EmployeeProtectionSettings.RenewalEnabled], out var enabled) && enabled;

    /// <summary>At the start: records of an older key are there and nothing will renew them.</summary>
    public async Task WarnIfForgottenAsync(CancellationToken cancellationToken)
    {
        if (IsRenewalEnabled)
        {
            return;
        }

        var counts = await CountAsync(cancellationToken);
        if (counts.Any(count => count.Records > 0))
        {
            logger.LogWarning("Records hold values of an older key and the renewal is off. {Counts}", Text(counts));
        }
    }

    /// <summary>After the last batch: the older key may be taken out of the settings only when every number is zero.</summary>
    public async Task ReportFinishedAsync(CancellationToken cancellationToken)
        => logger.LogInformation("The renewal of the field protection is finished. Records of an older key: {Counts}", Text(await CountAsync(cancellationToken)));

    private async Task<IReadOnlyList<(EmployeeProtectedCollection Collection, long Records)>> CountAsync(CancellationToken cancellationToken)
    {
        using var scope = scopeFactory.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IEmployeeProtectionRenewalRepository>();
        var counts = new List<(EmployeeProtectedCollection, long)>();
        foreach (var collection in Enum.GetValues<EmployeeProtectedCollection>())
        {
            counts.Add((collection, await repository.CountOutdatedAsync(
                collection,
                keyRing.Keys.CurrentEncryptionKeyVersion,
                keyRing.Keys.CurrentDigestKeyVersion,
                cancellationToken)));
        }

        return counts;
    }

    private static string Text(IEnumerable<(EmployeeProtectedCollection Collection, long Records)> counts)
        => string.Join(", ", counts.Select(count => $"{HcmCollections.NameOf(count.Collection)}: {count.Records}"));
}
