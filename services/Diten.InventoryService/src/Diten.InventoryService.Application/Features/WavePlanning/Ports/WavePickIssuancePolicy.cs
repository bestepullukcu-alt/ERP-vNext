using Diten.InventoryService.Application.Features.Warehouse.Ports;
using Diten.InventoryService.Domain.WavePlanning.Repositories;

namespace Diten.InventoryService.Application.Features.WavePlanning.Ports;

/// <summary>
/// MOD-0180's implementation of MOD-0178's port (pack §5.1 X-4, §8.6; one name — F-12): a warehouse whose wave setting says
/// <c>WaveManaged = true</c> defers its pick tasks to a wave; no setting, or <c>false</c>, is <see cref="PickIssuanceMode.Immediate"/> —
/// MOD-0178 then opens the tasks at allocation exactly as it did before MOD-0180 (AC-18). Read at the moment MOD-0178 asks, in the caller's
/// tenant + company.
/// </summary>
public sealed class WavePickIssuancePolicy : IPickIssuancePolicy
{
    private readonly IWaveRepository _waves;

    public WavePickIssuancePolicy(IWaveRepository waves) => _waves = waves;

    public async Task<PickIssuanceMode> ForWarehouseAsync(Guid warehouseId, CancellationToken cancellationToken = default)
        => await _waves.FindSettingsAsync(warehouseId, cancellationToken) is { WaveManaged: true } ? PickIssuanceMode.Deferred : PickIssuanceMode.Immediate;
}
