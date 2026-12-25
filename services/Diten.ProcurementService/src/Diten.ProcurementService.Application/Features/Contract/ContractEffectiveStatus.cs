using System.Globalization;
using Diten.ProcurementService.Domain.Entities;

namespace Diten.ProcurementService.Application.Features.Contract;

/// <summary>
/// MOD-0144 DL-6 (pack §8 "Expired türetilir"; sahip kararı W-4) — the ONE place the contract's end-of-term rule lives.
/// <c>Expired</c> is never stored: a contract whose STORED status is <c>Active</c> and whose <c>EffectiveTo</c> lies before
/// today reads as <c>Expired</c>. The day boundary is UTC and the <c>EffectiveTo</c> day itself is still valid
/// (<c>today &gt; EffectiveTo</c>, not <c>&gt;=</c>). <c>Draft</c>, <c>InReview</c> and <c>Terminated</c> are never derived.
/// The response mapping (single and list), the list filter (<c>ContractingRepository</c> builds its Mongo filter from
/// <see cref="DayText"/>) and the activation date rule (sahip kararı X-2 — <see cref="IsPast"/>) use this comparison;
/// termination looks at the stored <c>Active</c> (W-5). No background job, no write, no audit event. The clock is the
/// injectable <see cref="TimeProvider"/>. Known limit: the company's time zone is not used (no source) — the day is UTC.
/// </summary>
public static class ContractEffectiveStatus
{
    /// <summary>The stored date format of <c>EffectiveFrom</c> / <c>EffectiveTo</c> (validated on every write).</summary>
    public const string DayFormat = "yyyy-MM-dd";

    /// <summary>Today, as a UTC calendar day (W-4: the boundary is UTC, never the server's or the caller's local day).</summary>
    public static DateOnly Today(TimeProvider clock) => DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);

    /// <summary>The day in the stored format — what the Mongo filter compares <c>EffectiveTo</c> with (ordinal = calendar order).</summary>
    public static string DayText(DateOnly day) => day.ToString(DayFormat, CultureInfo.InvariantCulture);

    /// <summary>
    /// True when <paramref name="effectiveTo"/> is a date and <paramref name="today"/> is AFTER it (the <c>EffectiveTo</c>
    /// day itself is valid). An empty or unreadable value is never past.
    /// </summary>
    public static bool IsPast(string? effectiveTo, DateOnly today)
        => DateOnly.TryParseExact((effectiveTo ?? string.Empty).Trim(), DayFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var to)
           && today > to;

    /// <summary>The status a reader sees: stored <c>Active</c> past its <c>EffectiveTo</c> → <c>Expired</c>; anything else as stored.</summary>
    public static ContractStatus Of(ContractStatus stored, string? effectiveTo, DateOnly today)
        => stored == ContractStatus.Active && IsPast(effectiveTo, today) ? ContractStatus.Expired : stored;
}
