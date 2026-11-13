namespace Diten.InventoryService.Application.Features.Warehouse.Ports;

/// <summary>When the pick tasks of an allocated outbound are opened (MOD-0180 pack §5.1 X-3 (b), §8.6).</summary>
public enum PickIssuanceMode
{
    /// <summary>At allocation, in transaction B — MOD-0178's behaviour without waves.</summary>
    Immediate,

    /// <summary>Later: the outbound becomes <c>Allocated</c> with <c>PickIssuance.State = Deferred</c>, no task number is taken, no task is opened.</summary>
    Deferred
}

/// <summary>
/// MOD-0178's port for the one decision MOD-0180 adds to the allocation (pack §5.1 X-4, §8.6): are this warehouse's pick tasks opened at
/// allocation or deferred to a wave? MOD-0178 owns the port and its default (<see cref="ImmediatePickIssuancePolicy"/>); MOD-0180 registers
/// its own implementation, which reads the warehouse's wave setting.
/// </summary>
public interface IPickIssuancePolicy
{
    Task<PickIssuanceMode> ForWarehouseAsync(Guid warehouseId, CancellationToken cancellationToken = default);
}

/// <summary>MOD-0178's default: every warehouse opens its pick tasks at allocation (the behaviour before MOD-0180).</summary>
public sealed class ImmediatePickIssuancePolicy : IPickIssuancePolicy
{
    public Task<PickIssuanceMode> ForWarehouseAsync(Guid warehouseId, CancellationToken cancellationToken = default)
        => Task.FromResult(PickIssuanceMode.Immediate);
}
