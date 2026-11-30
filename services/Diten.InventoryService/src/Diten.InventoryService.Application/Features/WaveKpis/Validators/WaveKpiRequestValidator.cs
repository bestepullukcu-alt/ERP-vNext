using Diten.InventoryService.Application.Common;
using Diten.InventoryService.Application.Features.WavePlanning;
using Diten.InventoryService.Application.Features.WavePlanning.Services;
using Diten.InventoryService.Domain.WavePlanning.Enums;
using Diten.InventoryService.Domain.WavePlanning.Rules;

namespace Diten.InventoryService.Application.Features.WaveKpis.Validators;

/// <summary>The KPI filter, parsed (pack §8.16): the warehouse, the local day range and the optional wave type.</summary>
public sealed record WaveKpiFilter(Guid WarehouseId, DateOnly From, DateOnly To, WaveType? WaveType);

/// <summary>Why a KPI filter is refused — always a 400 (pack §8.17, §12).</summary>
public sealed record WaveKpiRefusal(string Code, string Message);

/// <summary>
/// Pack §12 "KPI aralığı" — the shape of the two KPI reads (they share one filter): the warehouse is required, <c>from</c> and <c>to</c> are
/// local days (<c>yyyy-MM-dd</c>) with <c>from ≤ to</c>, the range holds at most 92 days (else <c>WAVE_KPI_RANGE_TOO_LARGE</c>), and a wave
/// type — when given — is one of the contract's. No wave type = every type.
/// </summary>
public static class WaveKpiRequestValidator
{
    public static WaveKpiRefusal? Validate(string? warehouseId, string? from, string? to, string? waveType, out WaveKpiFilter filter)
    {
        filter = new WaveKpiFilter(Guid.Empty, default, default, null);
        if (!WaveSupport.TryParseId(warehouseId, out var warehouse)) return Invalid("warehouseId is required and must be a canonical UUID.");
        if (!WaveKpiRules.TryParseDate(from, out var first)) return Invalid("from is required and must be a date (yyyy-MM-dd).");
        if (!WaveKpiRules.TryParseDate(to, out var last)) return Invalid("to is required and must be a date (yyyy-MM-dd).");
        if (first > last) return Invalid("from must not be after to.");
        if (WaveKpiRules.IsRangeTooLarge(first, last))
            return new WaveKpiRefusal(WaveErrorCodes.KpiRangeTooLarge, $"The range holds at most {WaveKpiRules.MaxRangeDays} days.");

        WaveType? type = null;
        if (waveType is not null)
        {
            if (!Enum.TryParse<WaveType>(waveType, false, out var parsed) || !Enum.IsDefined(parsed) || waveType != parsed.ToString())
                return Invalid("waveType must be one of " + string.Join(", ", Enum.GetNames<WaveType>()) + ".");
            type = parsed;
        }

        filter = new WaveKpiFilter(warehouse, first, last, type);
        return null;
    }

    private static WaveKpiRefusal Invalid(string message) => new(InventoryErrorCodes.InvalidRequest, message);
}
