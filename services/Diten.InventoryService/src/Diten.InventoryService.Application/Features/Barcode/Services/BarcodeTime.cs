namespace Diten.InventoryService.Application.Features.Barcode.Services;

/// <summary>
/// MOD-0182's OWN clock (the MOD-0181 <c>CycleCountTime</c> / MOD-0180 <c>WaveTime</c> pattern): production wraps
/// <see cref="TimeProvider.System"/>; a test may move only this clock (pairing-code expiry, PIN lock and validity, device silence) without
/// moving MOD-0178's.
/// </summary>
public sealed class BarcodeTime(TimeProvider provider)
{
    public DateTimeOffset Now() => provider.GetUtcNow();
}
