using System.Collections.Concurrent;
using System.Diagnostics.Metrics;
using Diten.InventoryService.Application.Features.WavePlanning.Ports;

namespace Diten.InventoryService.Application.Features.WavePlanning.Services;

public readonly record struct WavePendingWarehouseKey(Guid TenantId, Guid LegalEntityId, Guid WarehouseId);

/// <summary>What the engine remembers about one pending order between rounds (process memory; a restart starts clean).</summary>
public sealed class WavePendingOrderState
{
    public int ConsecutiveFailures { get; set; }

    public DateTimeOffset? LastAttemptUtc { get; set; }

    /// <summary>Rounds this order stopped with a connection-class failure AFTER another call of the same round was answered.</summary>
    public int ConnectionStops { get; set; }

    /// <summary>It stopped a round with a connection-class failure: tried last from now on.</summary>
    public bool Suspect { get; set; }

    public bool AlertLogged { get; set; }
}

/// <summary>What the engine remembers about one closed warehouse between rounds.</summary>
public sealed class WavePendingWarehouseState
{
    public ConcurrentDictionary<Guid, WavePendingOrderState> Orders { get; } = new();

    /// <summary>The "list is full" state was entered (one Error line on entry, one Info line on exit).</summary>
    public bool ListFull { get; set; }

    /// <summary>While the list is full: the last not-stuck order tried — the next round goes on after it (circular).</summary>
    public WavePendingPosition? Cursor { get; set; }

    /// <summary>Gauge: consecutive rounds of this warehouse stopped by a connection-class failure.</summary>
    public int ConnectionStoppedTours { get; set; }

    /// <summary>Gauge: the length of the stored stuck list.</summary>
    public int StuckOrders { get; set; }
}

/// <summary>One warehouse inside one round.</summary>
public sealed class WavePendingTourWarehouse
{
    /// <summary>Every outbound this round tried in this warehouse: an outbound is tried at most once per round.</summary>
    public HashSet<Guid> Tried { get; } = [];

    public int Batches { get; set; }

    public int StuckRetries { get; set; }

    public int ListFullSkips { get; set; }

    /// <summary>A port call of this round returned an answer (Issued / Ineligible / replay) for this warehouse.</summary>
    public bool HadResult { get; set; }

    public bool Reconciled { get; set; }

    public bool ConnectionStopped { get; set; }

    /// <summary>The warehouse left this round for good (every stop but "nothing to do in this pass").</summary>
    public string? Stopped { get; set; }
}

/// <summary>One pending-order round (pack §8.19): the first round of a switch-off request, or one maintenance round over all closed warehouses.</summary>
public sealed class WavePendingTour(bool maintenance)
{
    public bool Maintenance { get; } = maintenance;

    public ConcurrentDictionary<WavePendingWarehouseKey, WavePendingTourWarehouse> Warehouses { get; } = new();

    public WavePendingTourWarehouse For(WavePendingWarehouseKey key) => Warehouses.GetOrAdd(key, _ => new WavePendingTourWarehouse());
}

/// <summary>
/// The pending-order engine's process memory (pack §8.19 "Art arda hata sayacı", "İmleç") and its two gauges. Nothing here is a record:
/// the durable view is the setting's stuck list. Metric names follow the service's pattern (<c>inventory_</c> prefix, <c>_total</c> counters).
/// </summary>
public sealed class WavePendingReleaseMemory
{
    public const string MeterName = "Diten.InventoryService.WavePlanning";
    public const string OrderErrorsCounter = "inventory_wave_pending_release_order_errors_total";
    public const string StuckOrdersGauge = "inventory_wave_pending_release_stuck_orders";
    public const string ConnectionStoppedToursGauge = "inventory_wave_pending_release_connection_stopped_tours";

    private readonly ConcurrentDictionary<WavePendingWarehouseKey, WavePendingWarehouseState> _warehouses = new();
    private readonly Counter<long> _orderErrors;

    public WavePendingReleaseMemory(IMeterFactory meters)
    {
        var meter = meters.Create(MeterName);
        _orderErrors = meter.CreateCounter<long>(OrderErrorsCounter);
        meter.CreateObservableGauge(StuckOrdersGauge, () => _warehouses.Select(w => new Measurement<int>(w.Value.StuckOrders, Tag(w.Key))));
        meter.CreateObservableGauge(ConnectionStoppedToursGauge, () => _warehouses.Select(w => new Measurement<int>(w.Value.ConnectionStoppedTours, Tag(w.Key))));
    }

    private static KeyValuePair<string, object?> Tag(WavePendingWarehouseKey key) => new("warehouse_id", key.WarehouseId.ToString("D"));

    public WavePendingWarehouseState Warehouse(WavePendingWarehouseKey key) => _warehouses.GetOrAdd(key, _ => new WavePendingWarehouseState());

    public void CountOrderError(string category) => _orderErrors.Add(1, new KeyValuePair<string, object?>("code", category));

    /// <summary>The warehouse became wave managed again: its list is empty and its memory starts clean.</summary>
    public void Reopened(WavePendingWarehouseKey key)
    {
        var state = Warehouse(key);
        state.Orders.Clear();
        state.ListFull = false;
        state.Cursor = null;
        state.StuckOrders = 0;
        state.ConnectionStoppedTours = 0;
    }

    /// <summary>A round ended: a warehouse it ran for without a connection stop is no longer "connection stopped".</summary>
    public void EndTour(WavePendingTour tour)
    {
        foreach (var (key, w) in tour.Warehouses)
        {
            if (!w.ConnectionStopped && w.Batches > 0) Warehouse(key).ConnectionStoppedTours = 0;
        }
    }
}
