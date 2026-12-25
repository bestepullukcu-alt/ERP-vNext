namespace Diten.ProcurementService.Api.Tests.Contracting;

/// <summary>
/// MOD-0144 DL-6 — a settable test clock for the contract date rules (W-4 derivation, X-2 activation). <see cref="LocalTimeZone"/>
/// can be pinned (e.g. UTC+3) so that a test can stand on an instant whose LOCAL date differs from its UTC date: the rules
/// must read the UTC day (S30).
/// </summary>
public sealed class FixedClock(DateTimeOffset utcNow, TimeZoneInfo? localZone = null) : TimeProvider
{
    public static readonly TimeZoneInfo UtcPlus3 = TimeZoneInfo.CreateCustomTimeZone("UTC+3 (test)", TimeSpan.FromHours(3), "UTC+3 (test)", "UTC+3 (test)");

    public DateTimeOffset UtcNow { get; set; } = utcNow;

    public override DateTimeOffset GetUtcNow() => UtcNow;

    public override TimeZoneInfo LocalTimeZone => localZone ?? TimeZoneInfo.Utc;
}
