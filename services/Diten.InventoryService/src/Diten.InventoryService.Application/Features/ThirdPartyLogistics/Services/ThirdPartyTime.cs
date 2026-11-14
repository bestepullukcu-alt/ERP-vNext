namespace Diten.InventoryService.Application.Features.ThirdPartyLogistics.Services;

/// <summary>
/// MOD-0179's OWN clock (the MOD-0181 <c>CycleCountTime</c> / MOD-0182 <c>BarcodeTime</c> pattern): production wraps
/// <see cref="TimeProvider.System"/>; a test may move only this clock (held messages, the 90-day rule and the health thresholds arrive with
/// DL-2) without moving another module's.
/// </summary>
public sealed class ThirdPartyTime(TimeProvider provider)
{
    public DateTimeOffset Now() => provider.GetUtcNow();
}
