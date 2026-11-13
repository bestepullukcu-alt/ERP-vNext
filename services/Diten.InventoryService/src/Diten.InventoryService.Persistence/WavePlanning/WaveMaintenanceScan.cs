using Diten.InventoryService.Domain.WavePlanning.Entities;
using Diten.InventoryService.Domain.WavePlanning.Enums;
using Diten.InventoryService.Domain.WavePlanning.Repositories;
using MongoDB.Driver;

namespace Diten.InventoryService.Persistence.WavePlanning;

/// <summary>
/// The maintenance service's cross-tenant scan (pack §8.6, §8.8, §4.6 <c>(TenantId, Status, ReleaseLeaseUntilUtc)</c>) — the one deliberate
/// wave read without a company predicate, used ONLY by <see cref="WaveMaintenanceHostedService"/>; each row is processed afterwards in its
/// own Tenant + company scope with the release request's user as actor. Read-only; the query names its index.
/// </summary>
public sealed class WaveMaintenanceScan : IWaveMaintenanceScan
{
    private readonly IMongoCollection<Wave> _waves;

    public WaveMaintenanceScan(IMongoDatabase database) => _waves = database.GetCollection<Wave>(WaveCollections.Waves);

    public async Task<IReadOnlyList<WaveMaintenanceRow>> ExpiredReleasesAsync(DateTimeOffset now, int limit, IReadOnlyCollection<Guid>? onlyTenants = null,
        CancellationToken cancellationToken = default)
    {
        var rows = await _waves.Find(ExpiredReleases(now, onlyTenants), new FindOptions { Hint = WaveIndexConfiguration.MaintenanceIndex })
            .Sort(Builders<Wave>.Sort.Ascending(x => x.TenantId).Ascending(x => x.Status).Ascending(x => x.ReleaseLeaseUntilUtc))
            .Limit(limit)
            .ToListAsync(cancellationToken);
        return rows.Where(w => w.TenantId is not null && w.LegalEntityId is not null)
            .Select(w => new WaveMaintenanceRow(w.Id, w.TenantId!.Value, w.LegalEntityId!.Value, w.ReleaseRequest?.ActorUserId ?? w.CreatedBy))
            .ToList();
    }

    /// <summary>The recovery scan's filter (also what the index evidence explains).</summary>
    public static FilterDefinition<Wave> ExpiredReleases(DateTimeOffset now, IReadOnlyCollection<Guid>? onlyTenants)
    {
        var f = Builders<Wave>.Filter;
        var filter = f.Eq(x => x.Status, WaveStatus.Releasing) & f.Lt(x => x.ReleaseLeaseUntilUtc, now);
        return onlyTenants is null ? filter : f.In(x => x.TenantId, onlyTenants.Select(t => (Guid?)t)) & filter;
    }
}
