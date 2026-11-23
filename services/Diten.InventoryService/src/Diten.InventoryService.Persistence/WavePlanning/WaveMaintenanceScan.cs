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
    private readonly IMongoCollection<WaveWarehouseSettings> _settings;
    private readonly IMongoCollection<WaveEvent> _events;

    public WaveMaintenanceScan(IMongoDatabase database)
    {
        _waves = database.GetCollection<Wave>(WaveCollections.Waves);
        _settings = database.GetCollection<WaveWarehouseSettings>(WaveCollections.Settings);
        _events = database.GetCollection<WaveEvent>(WaveCollections.Events);
    }

    public async Task<IReadOnlyList<WaveClosedWarehouseRow>> ClosedWarehousesAsync(IReadOnlyCollection<Guid>? onlyTenants = null,
        CancellationToken cancellationToken = default)
    {
        var f = Builders<WaveWarehouseSettings>.Filter;
        var filter = f.Eq(x => x.WaveManaged, false);
        if (onlyTenants is not null) filter = f.In(x => x.TenantId, onlyTenants.Select(t => (Guid?)t)) & filter;
        var closed = await _settings.Find(filter)
            .Sort(Builders<WaveWarehouseSettings>.Sort.Ascending(x => x.TenantId).Ascending(x => x.LegalEntityId).Ascending(x => x.WarehouseId))
            .ToListAsync(cancellationToken);
        var rows = new List<WaveClosedWarehouseRow>(closed.Count);
        foreach (var s in closed.Where(s => s.TenantId is not null && s.LegalEntityId is not null))
        {
            // the round acts for the user who switched wave management off: the actor of the setting's last SettingsUpdated row
            var e = Builders<WaveEvent>.Filter;
            var last = await _events.Find(e.Eq(x => x.TenantId, s.TenantId) & e.Eq(x => x.WaveId, s.Id) & e.Eq(x => x.Stream, WaveEventStream.Settings)
                                          & e.Eq(x => x.Kind, WaveEventKind.SettingsUpdated)).SortByDescending(x => x.Seq).FirstOrDefaultAsync(cancellationToken);
            if (last?.ActorUserId is { } actor) rows.Add(new WaveClosedWarehouseRow(s.WarehouseId, s.TenantId!.Value, s.LegalEntityId!.Value, s.Id, actor));
        }

        return rows;
    }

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

    public async Task<IReadOnlyList<WaveMaintenanceRow>> OpenWavesAsync(IReadOnlyCollection<Guid>? onlyTenants = null, CancellationToken cancellationToken = default)
    {
        var f = Builders<Wave>.Filter;
        var filter = f.In(x => x.Status, new[] { WaveStatus.Released, WaveStatus.Picking });
        if (onlyTenants is not null) filter = f.In(x => x.TenantId, onlyTenants.Select(t => (Guid?)t)) & filter;
        var rows = await _waves.Find(filter).Sort(Builders<Wave>.Sort.Ascending(x => x.TenantId).Ascending(x => x.CutoffAtUtc).Ascending(x => x.Id))
            .ToListAsync(cancellationToken);
        // the round acts in the scope of the wave and for the user who released it (system rows carry no actor)
        return rows.Where(w => w.TenantId is not null && w.LegalEntityId is not null)
            .Select(w => new WaveMaintenanceRow(w.Id, w.TenantId!.Value, w.LegalEntityId!.Value, w.ReleasedBy ?? w.CreatedBy))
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
