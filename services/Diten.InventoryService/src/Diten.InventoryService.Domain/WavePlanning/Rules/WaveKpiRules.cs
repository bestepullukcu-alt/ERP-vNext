using System.Globalization;
using Diten.InventoryService.Domain.WavePlanning.Enums;

namespace Diten.InventoryService.Domain.WavePlanning.Rules;

/// <summary>A wave as the KPI series reads it (pack §8.16): its state and the three instants the formulas use.</summary>
public sealed record WaveKpiWave(WaveStatus Status, DateTimeOffset? ReleasedAt, DateTimeOffset? CompletedAt, DateTimeOffset CutoffAtUtc);

/// <summary>One <c>Posted</c> confirmation of a wave's pick task: who confirmed it (the picker) and when.</summary>
public sealed record WaveKpiConfirmation(Guid ConfirmedBy, DateTimeOffset ConfirmedAtUtc);

/// <summary>One LOCAL day of the warehouse in the series; a value that has nothing to be computed from is null — never zero.</summary>
public sealed record WaveKpiDay(DateOnly Date, int ReleasedCount, decimal? AvgCompletionMinutes, decimal? CutoffHitRate, decimal? LinesPerPickerHour);

/// <summary>
/// MOD-0180 DL-5 — the performance series (pack §8.16, D-16), pure: nothing is stored, every value is computed at read time, and every day is
/// a day of the WAREHOUSE's time zone (pack §8.4 — never the server's, never UTC):
/// <list type="bullet">
/// <item><b>released</b> = the waves whose <c>ReleasedAt</c> falls on the day;</item>
/// <item><b>average completion minutes</b> = the mean of <c>CompletedAt − ReleasedAt</c> of the <c>Completed</c> / <c>PartiallyCompleted</c>
/// waves, on the day they completed;</item>
/// <item><b>cutoff hit rate</b> = of the completed waves whose CUTOFF falls on the day, the share with <c>CompletedAt ≤ CutoffAtUtc</c> (0..1);
/// no such wave → null;</item>
/// <item><b>lines per picker hour</b> = the day's <c>Posted</c> confirmations / the pickers' active hours — per picker the span from the first
/// to the last confirmation of the day, at least a quarter of an hour.</item>
/// </list>
/// </summary>
public static class WaveKpiRules
{
    /// <summary>Pack §8.16 / §12: a range holds at most 92 local days (both ends included).</summary>
    public const int MaxRangeDays = 92;

    /// <summary>Pack §8.16: a picker's active time on a day counts as at least 0,25 hour.</summary>
    public const decimal MinPickerHours = 0.25m;

    public const string DateFormat = "yyyy-MM-dd";

    public static bool TryParseDate(string? text, out DateOnly date)
        => DateOnly.TryParseExact(text, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out date);

    public static string Wire(DateOnly date) => date.ToString(DateFormat, CultureInfo.InvariantCulture);

    /// <summary>How many local days the range holds, both ends included (<paramref name="to"/> before <paramref name="from"/> → ≤ 0).</summary>
    public static int RangeDays(DateOnly from, DateOnly to) => to.DayNumber - from.DayNumber + 1;

    /// <summary>Pack §8.16: more than <see cref="MaxRangeDays"/> days is refused (400 <c>WAVE_KPI_RANGE_TOO_LARGE</c>).</summary>
    public static bool IsRangeTooLarge(DateOnly from, DateOnly to) => RangeDays(from, to) > MaxRangeDays;

    /// <summary>The local day of the warehouse an instant falls on.</summary>
    public static DateOnly LocalDay(DateTimeOffset instant, TimeZoneInfo zone) => DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(instant, zone).DateTime);

    /// <summary>
    /// The instant a local day of the warehouse starts. A midnight that does not exist (a daylight-saving gap at 00:00) starts at the first
    /// minute that does; a midnight lived twice starts at the earlier one.
    /// </summary>
    public static DateTimeOffset DayStartUtc(DateOnly day, TimeZoneInfo zone)
    {
        var local = day.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);
        for (var i = 0; i < 24 * 60 && zone.IsInvalidTime(local); i++) local = local.AddMinutes(1);
        var offset = zone.IsAmbiguousTime(local) ? zone.GetAmbiguousTimeOffsets(local).Max() : zone.GetUtcOffset(local);
        return new DateTimeOffset(local, offset).ToUniversalTime();
    }

    /// <summary>One row per local day of <paramref name="from"/>..<paramref name="to"/> (both included), in order.</summary>
    public static IReadOnlyList<WaveKpiDay> Series(DateOnly from, DateOnly to, TimeZoneInfo zone, IReadOnlyCollection<WaveKpiWave> waves,
        IReadOnlyCollection<WaveKpiConfirmation> confirmations)
    {
        var released = waves.Where(w => w.ReleasedAt is not null).GroupBy(w => LocalDay(w.ReleasedAt!.Value, zone)).ToDictionary(g => g.Key, g => g.Count());
        var done = waves.Where(w => w.Status is WaveStatus.Completed or WaveStatus.PartiallyCompleted && w is { CompletedAt: not null, ReleasedAt: not null }).ToList();
        var completed = done.GroupBy(w => LocalDay(w.CompletedAt!.Value, zone))
            .ToDictionary(g => g.Key, g => g.Average(w => (decimal)(w.CompletedAt!.Value - w.ReleasedAt!.Value).TotalMinutes));
        var cutoffs = done.GroupBy(w => LocalDay(w.CutoffAtUtc, zone))
            .ToDictionary(g => g.Key, g => (decimal)g.Count(w => w.CompletedAt!.Value <= w.CutoffAtUtc) / g.Count());
        var picks = confirmations.GroupBy(c => LocalDay(c.ConfirmedAtUtc, zone)).ToDictionary(g => g.Key, g =>
        {
            var hours = g.GroupBy(c => c.ConfirmedBy)
                .Sum(p => Math.Max(MinPickerHours, (decimal)(p.Max(c => c.ConfirmedAtUtc) - p.Min(c => c.ConfirmedAtUtc)).TotalHours));
            return g.Count() / hours;
        });

        var days = new List<WaveKpiDay>();
        for (var day = from; day <= to; day = day.AddDays(1))
        {
            days.Add(new WaveKpiDay(day, released.GetValueOrDefault(day),
                completed.TryGetValue(day, out var minutes) ? Round(minutes, 1) : null,
                cutoffs.TryGetValue(day, out var rate) ? Round(rate, 4) : null,
                picks.TryGetValue(day, out var perHour) ? Round(perHour, 2) : null));
        }

        return days;
    }

    private static decimal Round(decimal value, int decimals) => Math.Round(value, decimals, MidpointRounding.AwayFromZero);
}
