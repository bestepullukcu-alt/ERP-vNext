namespace Diten.InventoryService.Application.Features.WaveKpis;

/// <summary>
/// Draft §3.9 <c>WaveKpiSeries</c> (pack §8.16): the performance series of one warehouse — one row per LOCAL day of the range, both ends
/// included. Nothing here is stored; every value is computed at read time.
/// </summary>
public sealed record WaveKpiSeriesDto
{
    public required string WarehouseId { get; init; }

    /// <summary>The first local day (<c>yyyy-MM-dd</c>).</summary>
    public required string From { get; init; }

    /// <summary>The last local day (<c>yyyy-MM-dd</c>).</summary>
    public required string To { get; init; }

    /// <summary>The wave type the series was filtered by; absent = every type.</summary>
    public string? WaveType { get; init; }

    public required IReadOnlyList<WaveKpiDayDto> Days { get; init; }
}

/// <summary>One local day. A value with nothing to compute it from is ABSENT (never zero, never JSON null).</summary>
public sealed record WaveKpiDayDto
{
    public required string Date { get; init; }

    public required int ReleasedCount { get; init; }

    public decimal? AvgCompletionMinutes { get; init; }

    /// <summary>0..1 — of the completed waves whose cutoff is on this day, the share completed by the cutoff.</summary>
    public decimal? CutoffHitRate { get; init; }

    public decimal? LinesPerPickerHour { get; init; }
}

/// <summary>The CSV of a series (pack §8.16): UTF-8 bytes and the download name. The file is never stored.</summary>
public sealed record WaveKpiCsvDto(byte[] Content, string FileName);
