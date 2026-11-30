using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Diten.InventoryService.Application.Features.WaveKpis;
using Diten.InventoryService.Application.Features.WaveKpis.Validators;
using Diten.InventoryService.Application.Features.WavePlanning;
using Diten.InventoryService.Application.Features.WavePlanning.Services;
using Diten.InventoryService.Domain.Warehouse.Entities;
using Diten.InventoryService.Domain.Warehouse.Enums;
using Diten.InventoryService.Domain.WavePlanning.Entities;
using Diten.InventoryService.Domain.WavePlanning.Enums;
using Diten.InventoryService.Domain.WavePlanning.Rules;
using Diten.InventoryService.Persistence.Warehouse;
using Diten.InventoryService.Persistence.WavePlanning;
using Diten.InventoryService.Tests.TestInfrastructure;
using MongoDB.Driver;
using Xunit;
using static Diten.InventoryService.Tests.WavePlanning.WaveScenario;

namespace Diten.InventoryService.Tests.WavePlanning;

/// <summary>
/// The ONE fixture of pack AC-51, shared by the rule test and the endpoint test: 5 waves over 3 local days of a warehouse in
/// <c>Europe/Istanbul</c> (UTC+3, no daylight saving) and two pickers. Three facts sit on the LOCAL side of midnight while their UTC day is the
/// day before (wave 2's completion, wave 3's release, picker A's 00:20 confirmation) — bucketing by UTC moves each of them.
/// </summary>
public static class WaveKpiFixture
{
    public const string Zone = "Europe/Istanbul";
    public static readonly DateOnly Day1 = new(2026, 3, 10);
    public static readonly DateOnly Day2 = new(2026, 3, 11);
    public static readonly DateOnly Day3 = new(2026, 3, 12);
    public static readonly Guid PickerA = Guid.Parse("a0000000-0000-4000-8000-00000000000a");
    public static readonly Guid PickerB = Guid.Parse("b0000000-0000-4000-8000-00000000000b");

    /// <summary>A wall-clock time of the warehouse as an instant (Istanbul is UTC+3 all year).</summary>
    public static DateTimeOffset Local(DateOnly day, int hour, int minute) => new(day.Year, day.Month, day.Day, hour, minute, 0, TimeSpan.FromHours(3));

    public sealed record FixtureWave(int No, WaveType Type, WaveStatus Status, DateTimeOffset ReleasedAt, DateTimeOffset? CompletedAt, DateTimeOffset Cutoff);

    public sealed record FixtureConfirmation(int Wave, Guid Picker, DateTimeOffset At);

    public static readonly IReadOnlyList<FixtureWave> Waves =
    [
        new(1, WaveType.Cargo, WaveStatus.Completed, Local(Day1, 9, 0), Local(Day1, 11, 0), Local(Day1, 14, 30)),             // 120 min, cutoff met
        new(2, WaveType.Customer, WaveStatus.PartiallyCompleted, Local(Day1, 23, 30), Local(Day2, 0, 30), Local(Day2, 0, 15)), // 60 min, done on day 2 (UTC: day 1), cutoff missed
        new(3, WaveType.Customer, WaveStatus.Completed, Local(Day2, 1, 0), Local(Day2, 5, 0), Local(Day2, 6, 0)),             // released on day 2 (UTC: day 1), 240 min, cutoff met
        new(4, WaveType.Region, WaveStatus.Completed, Local(Day2, 10, 0), Local(Day3, 10, 0), Local(Day2, 18, 0)),            // 1440 min, done on day 3, cutoff (day 2) missed
        new(5, WaveType.Manual, WaveStatus.Picking, Local(Day3, 8, 0), null, Local(Day3, 17, 0))                             // not completed
    ];

    public static readonly IReadOnlyList<FixtureConfirmation> Confirmations =
    [
        new(1, PickerA, Local(Day1, 9, 10)), new(1, PickerA, Local(Day1, 9, 40)), new(1, PickerA, Local(Day1, 10, 10)),      // A, day 1: 3 lines in 1 h
        new(1, PickerB, Local(Day1, 10, 0)),                                                                                 // B, day 1: 1 line, counted as 0,25 h
        new(2, PickerA, Local(Day2, 0, 20)), new(3, PickerA, Local(Day2, 2, 20))                                              // A, day 2: 2 lines in 2 h (00:20 is UTC day 1)
    ];

    /// <summary>What pack §8.16 gives for the fixture: (released, avg minutes, cutoff hit rate, lines per picker hour) per day.</summary>
    public static readonly IReadOnlyList<WaveKpiDay> Expected =
    [
        new(Day1, 2, 120.0m, 1m, 3.2m),          // waves 1 + 2 released; wave 1 done; cutoff: wave 1 met; 4 lines / (1 + 0,25) h
        new(Day2, 2, 150.0m, 0.3333m, 1m),       // waves 3 + 4 released; waves 2 (60) + 3 (240) done; cutoff: 2 missed, 3 met, 4 missed; 2 lines / 2 h
        new(Day3, 1, 1440.0m, null, null)        // wave 5 released; wave 4 done; no completed wave has its cutoff today; nobody picked
    ];
}

/// <summary>MOD-0180 DL-5 — the KPI formulas, the range rule, the CSV writer and the header words, measured on the production classes (no host).</summary>
public sealed class WaveKpiRulesTests
{
    private static readonly TimeZoneInfo Istanbul = TimeZoneInfo.FindSystemTimeZoneById(WaveKpiFixture.Zone);

    /// <summary>AC-51 (S-51: bucket the day by UTC → the three midnight facts move and this is red).</summary>
    [Fact]
    public void AC51_the_four_series_of_the_fixture_are_the_packs_values_on_the_warehouses_local_days()
    {
        var days = WaveKpiRules.Series(WaveKpiFixture.Day1, WaveKpiFixture.Day3, Istanbul,
            WaveKpiFixture.Waves.Select(w => new WaveKpiWave(w.Status, w.ReleasedAt, w.CompletedAt, w.Cutoff)).ToList(),
            WaveKpiFixture.Confirmations.Select(c => new WaveKpiConfirmation(c.Picker, c.At)).ToList());

        Assert.Equal(WaveKpiFixture.Expected, days);
    }

    [Fact]
    public void AC51_a_day_without_facts_is_zero_released_and_no_value_and_a_draft_or_an_unreleased_wave_counts_nowhere()
    {
        var draft = new WaveKpiWave(WaveStatus.Draft, null, null, WaveKpiFixture.Local(WaveKpiFixture.Day1, 12, 0));
        // a Completed record without its instants (never written by the service) is read as not completed — it cannot be averaged
        var broken = new WaveKpiWave(WaveStatus.Completed, null, WaveKpiFixture.Local(WaveKpiFixture.Day1, 12, 0), WaveKpiFixture.Local(WaveKpiFixture.Day1, 13, 0));

        var day = Assert.Single(WaveKpiRules.Series(WaveKpiFixture.Day1, WaveKpiFixture.Day1, Istanbul, [draft, broken], []));

        Assert.Equal(new WaveKpiDay(WaveKpiFixture.Day1, 0, null, null, null), day);
    }

    [Fact]
    public void AC51_a_local_day_starts_at_the_warehouses_midnight_and_a_missing_midnight_at_its_first_minute()
    {
        Assert.Equal(new DateTimeOffset(2026, 3, 9, 21, 0, 0, TimeSpan.Zero), WaveKpiRules.DayStartUtc(WaveKpiFixture.Day1, Istanbul));
        Assert.Equal(WaveKpiFixture.Day2, WaveKpiRules.LocalDay(new DateTimeOffset(2026, 3, 10, 21, 30, 0, TimeSpan.Zero), Istanbul));
        Assert.Equal(WaveKpiFixture.Day1, WaveKpiRules.LocalDay(new DateTimeOffset(2026, 3, 10, 20, 59, 0, TimeSpan.Zero), Istanbul));

        // São Paulo, 2018-11-04: 00:00 did not exist (the clock went from 23:59:59 to 01:00) — the day starts at 01:00 local = 03:00 UTC
        var saoPaulo = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");
        Assert.Equal(new DateTimeOffset(2018, 11, 4, 3, 0, 0, TimeSpan.Zero), WaveKpiRules.DayStartUtc(new DateOnly(2018, 11, 4), saoPaulo));
    }

    /// <summary>AC-52 (S-52: drop the ceiling → red).</summary>
    [Fact]
    public void AC52_ninety_two_days_pass_and_ninety_three_are_too_large()
    {
        var from = new DateOnly(2026, 1, 1);
        Assert.Equal(92, WaveKpiRules.RangeDays(from, new DateOnly(2026, 4, 2)));
        Assert.False(WaveKpiRules.IsRangeTooLarge(from, new DateOnly(2026, 4, 2)));
        Assert.True(WaveKpiRules.IsRangeTooLarge(from, new DateOnly(2026, 4, 3)));

        var warehouse = Guid.NewGuid().ToString("D");
        Assert.Null(WaveKpiRequestValidator.Validate(warehouse, "2026-01-01", "2026-04-02", null, out var filter));
        Assert.Equal((from, new DateOnly(2026, 4, 2), (WaveType?)null), (filter.From, filter.To, filter.WaveType));
        Assert.Equal(WaveErrorCodes.KpiRangeTooLarge, WaveKpiRequestValidator.Validate(warehouse, "2026-01-01", "2026-04-03", null, out _)!.Code);
        Assert.Equal("WAVE_KPI_RANGE_TOO_LARGE", WaveErrorCodes.KpiRangeTooLarge);
        (string? W, string? F, string? T, string? Type)[] refused =
        [
            (null, "2026-01-01", "2026-01-02", null), ("not-a-uuid", "2026-01-01", "2026-01-02", null), (warehouse, null, "2026-01-02", null),
            (warehouse, "2026-01-01", null, null), (warehouse, "01.01.2026", "2026-01-02", null), (warehouse, "2026-01-03", "2026-01-02", null),
            (warehouse, "2026-01-01", "2026-01-02", "cargo"), (warehouse, "2026-01-01", "2026-01-02", "0")
        ];
        foreach (var (w, f, t, type) in refused)
        {
            Assert.Equal("INVALID_REQUEST", WaveKpiRequestValidator.Validate(w, f, t, type, out _)?.Code);
        }

        Assert.Equal(WaveType.Region, Assert.IsType<WaveKpiFilter>(Filter(warehouse, "Region")).WaveType);
        static WaveKpiFilter Filter(string warehouse, string type)
        {
            Assert.Null(WaveKpiRequestValidator.Validate(warehouse, "2026-01-01", "2026-01-01", type, out var filter));
            return filter;
        }
    }

    /// <summary>AC-53 (S-53b: write the numbers in the request's culture → the Turkish file carries "3,2" and this is red).</summary>
    [Theory]
    [InlineData("en")]
    [InlineData("tr")]
    [InlineData("fr")]
    [InlineData("es")]
    [InlineData("zh")]
    [InlineData("ar")]
    [InlineData("ru")]
    public void AC53_the_csv_has_the_header_in_the_language_and_the_numbers_in_the_invariant_culture(string language)
    {
        var series = new WaveKpiSeriesDto
        {
            WarehouseId = Guid.NewGuid().ToString("D"), From = "2026-03-10", To = "2026-03-11",
            Days =
            [
                new WaveKpiDayDto { Date = "2026-03-10", ReleasedCount = 2, AvgCompletionMinutes = 120.5m, CutoffHitRate = 0.3333m, LinesPerPickerHour = 3.2m },
                new WaveKpiDayDto { Date = "2026-03-11", ReleasedCount = 0 }
            ]
        };

        var bytes = WaveKpiCsv.Render(series, language);

        Assert.Equal(Encoding.UTF8.GetPreamble(), bytes[..3]);
        var lines = Encoding.UTF8.GetString(bytes[3..]).Split("\r\n");
        Assert.Equal(4, lines.Length);                                              // header, two days, the empty tail after the last CRLF
        Assert.Equal(string.Join(',', WaveKpiText.Columns.Select(c => WaveKpiText.Find(language, c))), lines[0]);
        Assert.Equal("2026-03-10,2,120.5,0.3333,3.2", lines[1]);
        Assert.Equal("2026-03-11,0,,,", lines[2]);                                   // a value the series lacks is an empty cell — not 0
        Assert.Equal("wave-kpis-2026-03-10-2026-03-11.csv", WaveKpiCsv.FileName(series));
    }

    [Fact]
    public void AC53_the_header_words_exist_in_all_seven_languages_and_an_unknown_language_reads_english()
    {
        Assert.Equal(["en", "tr", "fr", "es", "zh", "ar", "ru"], WaveKpiText.Languages);
        foreach (var language in WaveKpiText.Languages)
        {
            var words = WaveKpiText.Columns.Select(c => WaveKpiText.Find(language, c)).ToList();
            Assert.All(words, w => Assert.False(string.IsNullOrWhiteSpace(w), $"{language}: a header word is missing"));
            Assert.Equal(5, words.Distinct().Count());
            // every language but English words the four measures itself ("Date" is the same word in French)
            if (language != "en") Assert.All(WaveKpiText.Columns.Skip(1), c => Assert.NotEqual(WaveKpiText.Find("en", c), WaveKpiText.Find(language, c)));
        }

        Assert.Equal("Tarih", WaveKpiText.Of("tr", "Csv.Date"));
        Assert.Equal("التاريخ", WaveKpiText.Of("ar", "Csv.Date"));
        Assert.Equal("tr", WaveKpiText.Normal("tr-TR,tr;q=0.9,en;q=0.8"));
        Assert.Equal("ar", WaveKpiText.Normal("ar"));
        Assert.Equal("en", WaveKpiText.Normal("de-DE"));
        Assert.Equal("en", WaveKpiText.Normal(null));
        Assert.Equal("Date", WaveKpiText.Of("en", "Csv.Date"));
    }

    [Theory]
    [InlineData("=SUM(A1)", "'=SUM(A1)")]
    [InlineData("+1", "'+1")]
    [InlineData("-1", "'-1")]
    [InlineData("@cmd", "'@cmd")]
    [InlineData("Kesim, oran", "\"Kesim, oran\"")]
    [InlineData("a\"b", "\"a\"\"b\"")]
    [InlineData("Tarih", "Tarih")]
    [InlineData("", "")]
    public void A_text_cell_that_looks_like_a_formula_is_neutralised_and_a_separator_is_quoted(string value, string cell)
        => Assert.Equal(cell, WaveKpiCsv.Cell(value));

    [Fact]
    public void A_number_is_written_with_a_dot_whatever_the_threads_culture()
    {
        var before = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("tr-TR");
            Assert.Equal("3.2", WaveKpiCsv.Number(3.2m));
            Assert.Equal(string.Empty, WaveKpiCsv.Number(null));
        }
        finally
        {
            CultureInfo.CurrentCulture = before;
        }
    }
}

/// <summary>
/// MOD-0180 DL-5 — <c>GET /api/warehouse/waves/kpis</c> and <c>…/kpis/export</c> on the REAL host (draft §4.2; pack §8.16, AC-51…AC-53): the
/// fixture's waves are stored in MOD-0180's collection and its confirmations on MOD-0178 pick tasks (the production classes and mappings), then
/// read back through the two endpoints. Every JSON answer passes <see cref="WaveDraftContractHandler"/> (closed schema).
/// </summary>
public sealed class WaveKpiApiTests(WaveApiFactory factory) : IClassFixture<WaveApiFactory>
{
    private const string Range = "from=2026-03-10&to=2026-03-12";

    private IMongoCollection<Wave> Waves => factory.Database.GetCollection<Wave>(WaveCollections.Waves);

    private IMongoCollection<WarehouseTask> Tasks => factory.Database.GetCollection<WarehouseTask>(WarehouseCollections.Tasks);

    /// <summary>Stores the fixture for the scenario's company in <paramref name="warehouse"/> (default: its first warehouse).</summary>
    private Dictionary<int, Guid> Seed(WaveScenario s, Guid? warehouse = null, Guid? legalEntity = null)
    {
        var ids = new Dictionary<int, Guid>();
        foreach (var w in WaveKpiFixture.Waves)
        {
            var id = Guid.NewGuid();
            ids[w.No] = id;
            Waves.InsertOne(new Wave
            {
                Id = id, TenantId = s.Tenant, LegalEntityId = legalEntity ?? s.LegalEntity, CreatedAt = w.ReleasedAt.AddHours(-1), Version = 3,
                Number = $"GMG-WAV-9{id.ToString("N")[..8].ToUpperInvariant()}", CompanyCodePrefix = "GMG", WarehouseId = warehouse ?? s.Warehouse, WarehouseCode = "WH",
                WaveType = w.Type, CutoffLocal = "2026-03-10T14:30", CutoffAtUtc = w.Cutoff, TimeZoneId = WaveKpiFixture.Zone, Status = w.Status, CreatedBy = s.User,
                ReleasedBy = s.User, ReleasedAt = w.ReleasedAt, CompletedAt = w.CompletedAt, IdempotencyKey = "kpi-" + id.ToString("N"), RequestFingerprint = "kpi",
                CorrelationId = Guid.NewGuid()
            });
        }

        foreach (var group in WaveKpiFixture.Confirmations.GroupBy(c => c.Wave))
        {
            var confirmations = group.Select((c, i) => Confirmation(i + 1, ConfirmationStatus.Posted, c.Picker, c.At)).ToList();
            // E-3: a refused and an integrity-error confirmation are not picked lines — they must change nothing (another picker, another hour)
            confirmations.Add(Confirmation(90, ConfirmationStatus.Refused, Guid.NewGuid(), group.First().At.AddHours(3)));
            confirmations.Add(Confirmation(91, ConfirmationStatus.IntegrityError, WaveKpiFixture.PickerA, group.First().At.AddHours(5)));
            Tasks.InsertOne(Task(s, ids[group.Key], warehouse ?? s.Warehouse, legalEntity ?? s.LegalEntity, confirmations));
        }

        return ids;
    }

    private static TaskConfirmation Confirmation(int seq, ConfirmationStatus status, Guid by, DateTimeOffset at) => new()
    {
        Seq = seq, Quantity = 1m, ToLocationId = Guid.NewGuid(), Status = status, PostingKey = "kpi-" + Guid.NewGuid().ToString("N"), ConfirmedBy = by,
        ConfirmedAtUtc = at.ToUniversalTime(), TransactionDate = at.ToUniversalTime(), PostingDate = at.ToUniversalTime()
    };

    private static WarehouseTask Task(WaveScenario s, Guid? waveId, Guid warehouse, Guid legalEntity, List<TaskConfirmation> confirmations)
    {
        var id = Guid.NewGuid();
        return new WarehouseTask
        {
            Id = id, TenantId = s.Tenant, LegalEntityId = legalEntity, CreatedAt = DateTimeOffset.UtcNow, Version = 1, Number = $"GMG-PCK-9{id.ToString("N")[..8].ToUpperInvariant()}",
            CompanyCodePrefix = "GMG", Kind = WarehouseTaskKind.Pick, Status = WarehouseTaskStatus.Completed, WarehouseId = warehouse, ItemId = Guid.NewGuid(),
            SkuId = Guid.NewGuid(), FromLocationId = Guid.Parse(s.Inventory.LocationA), PlannedQuantity = confirmations.Count, ConfirmedQuantity = confirmations.Count,
            BaseUomId = "EA", Confirmations = confirmations, CreatedBy = s.User, CorrelationId = Guid.NewGuid(), IdempotencyKey = "kpi-" + id.ToString("N"),
            WaveRef = waveId is { } wave ? new WarehouseTaskWaveRef { WaveId = wave, WaveNumber = "GMG-WAV-000001", Sequence = 1 } : null
        };
    }

    private async Task<HttpResponseMessage> CsvAsync(WaveScenario s, string query, string? language, string? token = null)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/warehouse/waves/kpis/export?" + query);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token ?? s.Token);
        if (language is not null) request.Headers.TryAddWithoutValidation("Accept-Language", language);
        return await factory.CreateDefaultClient(new WaveDraftContractHandler()).SendAsync(request);
    }

    private static List<(string Date, int Released, decimal? Avg, decimal? Rate, decimal? PerHour)> Rows(JsonElement series)
        => series.GetProperty("days").EnumerateArray().Select(d => (d.GetProperty("date").GetString()!, d.GetProperty("releasedCount").GetInt32(),
            Number(d, "avgCompletionMinutes"), Number(d, "cutoffHitRate"), Number(d, "linesPerPickerHour"))).ToList();

    private static decimal? Number(JsonElement day, string name) => day.TryGetProperty(name, out var value) ? value.GetDecimal() : null;

    private static List<(string, int, decimal?, decimal?, decimal?)> ExpectedRows()
        => WaveKpiFixture.Expected.Select(d => (WaveKpiRules.Wire(d.Date), d.ReleasedCount, d.AvgCompletionMinutes, d.CutoffHitRate, d.LinesPerPickerHour)).ToList();

    // ── AC-51 ────────────────────────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// AC-51 on the wire (S-51 turns this red too): the stored fixture read through the endpoint gives the pack's four series on the
    /// warehouse's local days — with the facts that must NOT count stored next to it: refused / integrity-error confirmations (E-3), a pick
    /// task no wave opened, the same waves in the company's OTHER warehouse, in ANOTHER company and in ANOTHER tenant (AC-53).
    /// </summary>
    [Fact]
    public async Task AC51_the_endpoint_answers_the_packs_series_and_nothing_of_another_warehouse_company_or_tenant_enters_it()
    {
        var s = await WaveScenario.ManagedAsync(factory);
        Seed(s);
        Seed(s, warehouse: s.Warehouse2);                                           // the same company's other warehouse
        Seed(s, legalEntity: Guid.NewGuid());                                       // another company of the tenant, same warehouse id
        var other = await WaveScenario.ManagedAsync(factory);                       // another tenant
        Seed(other);
        // a pick task without a wave, confirmed inside the range: not a wave line
        Tasks.InsertOne(Task(s, null, s.Warehouse, s.LegalEntity, [Confirmation(1, ConfirmationStatus.Posted, WaveKpiFixture.PickerB, WaveKpiFixture.Local(WaveKpiFixture.Day3, 9, 0))]));
        var auditBefore = s.Stored("central_audit_outbox").Count;

        var series = await Expect(s.GetAsync($"/api/warehouse/waves/kpis?warehouseId={s.Warehouse:D}&{Range}"), 200);

        Assert.Equal(s.Warehouse.ToString("D"), series.GetProperty("warehouseId").GetString());
        Assert.Equal(("2026-03-10", "2026-03-12"), (series.GetProperty("from").GetString(), series.GetProperty("to").GetString()));
        Assert.False(series.TryGetProperty("waveType", out _));                     // E-4: no type = every type, and the answer names none
        Assert.Equal(ExpectedRows(), Rows(series));
        var day3 = series.GetProperty("days")[2];
        Assert.False(day3.TryGetProperty("cutoffHitRate", out _));                  // E-2: nothing to compute it from → absent, never 0
        Assert.False(day3.TryGetProperty("linesPerPickerHour", out _));
        Assert.True(WaveDraftContract.Validated.ContainsKey("getWaveKpis 200"));
        Assert.Equal(auditBefore, s.Stored("central_audit_outbox").Count);          // a read: no central record (pack §21)
    }

    [Fact]
    public async Task The_wave_type_filter_narrows_the_waves_and_their_picked_lines()
    {
        var s = await WaveScenario.ManagedAsync(factory);
        Seed(s);

        var cargo = await Expect(s.GetAsync($"/api/warehouse/waves/kpis?warehouseId={s.Warehouse:D}&{Range}&waveType=Cargo"), 200);
        var customer = await Expect(s.GetAsync($"/api/warehouse/waves/kpis?warehouseId={s.Warehouse:D}&{Range}&waveType=Customer"), 200);

        Assert.Equal("Cargo", cargo.GetProperty("waveType").GetString());
        // wave 1 alone: released and done on day 1 (120 min), its cutoff met, its 4 lines in 1,25 h
        Assert.Equal([("2026-03-10", 1, 120.0m, 1m, 3.2m), ("2026-03-11", 0, null, null, null), ("2026-03-12", 0, null, null, null)], Rows(cargo));
        // waves 2 + 3: 1 released per day; both done on day 2 (150 min), one of two cutoffs met; picker A's two lines of day 2
        Assert.Equal([("2026-03-10", 1, null, null, null), ("2026-03-11", 1, 150.0m, 0.5m, 1m), ("2026-03-12", 0, null, null, null)], Rows(customer));
    }

    // ── AC-52 ────────────────────────────────────────────────────────────────────────────────────────────

    /// <summary>AC-52 (S-52): 92 days answer, 93 are refused; the warehouse and both days are required; the scope is never read from the query.</summary>
    [Fact]
    public async Task AC52_ninety_two_days_answer_and_ninety_three_are_refused_and_the_filter_is_checked()
    {
        var s = await WaveScenario.ManagedAsync(factory);
        var path = $"/api/warehouse/waves/kpis?warehouseId={s.Warehouse:D}";

        var widest = await Expect(s.GetAsync(path + "&from=2026-01-01&to=2026-04-02"), 200);
        Assert.Equal(92, widest.GetProperty("days").GetArrayLength());
        Assert.All(widest.GetProperty("days").EnumerateArray(), d => Assert.Equal(0, d.GetProperty("releasedCount").GetInt32()));

        Assert.Equal("WAVE_KPI_RANGE_TOO_LARGE", await ErrorCode(s.GetAsync(path + "&from=2026-01-01&to=2026-04-03"), 400));
        Assert.Equal("WAVE_KPI_RANGE_TOO_LARGE", await ErrorCode(s.GetAsync("/api/warehouse/waves/kpis/export?warehouseId=" + s.Warehouse.ToString("D") + "&from=2026-01-01&to=2026-04-03"), 400));
        foreach (var bad in new[]
                 {
                     "/api/warehouse/waves/kpis?" + Range, "/api/warehouse/waves/kpis?warehouseId=x&" + Range, path, path + "&from=2026-03-10", path + "&to=2026-03-10",
                     path + "&from=2026-03-12&to=2026-03-10", path + "&from=10.03.2026&to=2026-03-12", path + "&" + Range + "&waveType=Express",
                     path + "&" + Range + "&tenantId=" + s.Tenant.ToString("D"), path + "&" + Range + "&legalEntityId=" + s.LegalEntity.ToString("D"),
                     "/api/warehouse/waves/kpis/export?" + Range, "/api/warehouse/waves/kpis/export?warehouseId=" + s.Warehouse.ToString("D") + "&" + Range + "&tenantId=" + s.Tenant.ToString("D")
                 })
        {
            Assert.Equal("INVALID_REQUEST", await ErrorCode(s.GetAsync(bad), 400));
        }
    }

    /// <summary>E-1: the days are cut in the warehouse's zone — a warehouse without a wave setting has none, and the series never falls back to the server's.</summary>
    [Fact]
    public async Task A_warehouse_without_a_wave_setting_is_refused_and_another_companys_or_tenants_warehouse_does_not_exist()
    {
        var s = await WaveScenario.ManagedAsync(factory);
        Seed(s, warehouse: s.Warehouse2);

        Assert.Equal("WAVE_SETTINGS_REQUIRED", await ErrorCode(s.GetAsync($"/api/warehouse/waves/kpis?warehouseId={s.Warehouse2:D}&{Range}"), 422));
        Assert.Equal("WAVE_SETTINGS_REQUIRED", await ErrorCode(s.GetAsync($"/api/warehouse/waves/kpis/export?warehouseId={s.Warehouse2:D}&{Range}"), 422));

        var otherCompany = Guid.NewGuid();
        factory.LegalEntities.RegisterName(otherCompany, "OTH", "Other company");
        foreach (var token in new[] { TestTokens.Mint(Guid.NewGuid(), s.LegalEntity, s.User, [KpisRead, KpisExport]), TestTokens.Mint(s.Tenant, otherCompany, s.User, [KpisRead, KpisExport]) })
        {
            Assert.Equal("UNKNOWN_LOCATION", await ErrorCode(s.GetAsync($"/api/warehouse/waves/kpis?warehouseId={s.Warehouse:D}&{Range}", token), 404));
            Assert.Equal("UNKNOWN_LOCATION", await ErrorCode(s.GetAsync($"/api/warehouse/waves/kpis/export?warehouseId={s.Warehouse:D}&{Range}", token), 404));
        }

        Assert.Equal("UNKNOWN_LOCATION", await ErrorCode(s.GetAsync($"/api/warehouse/waves/kpis?warehouseId={Guid.NewGuid():D}&{Range}"), 404));
    }

    [Fact]
    public async Task An_outage_of_the_warehouse_data_is_answered_503_by_both_reads()
    {
        var s = await WaveScenario.ManagedAsync(factory);
        factory.InventoryDown[s.Tenant] = true;
        try
        {
            Assert.Equal("WAVE_INVENTORY_UNAVAILABLE", await ErrorCode(s.GetAsync($"/api/warehouse/waves/kpis?warehouseId={s.Warehouse:D}&{Range}"), 503));
            Assert.Equal("WAVE_INVENTORY_UNAVAILABLE", await ErrorCode(s.GetAsync($"/api/warehouse/waves/kpis/export?warehouseId={s.Warehouse:D}&{Range}"), 503));
        }
        finally
        {
            factory.InventoryDown.TryRemove(s.Tenant, out _);
        }
    }

    // ── AC-53 ────────────────────────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// AC-53: each read needs ITS OWN key — the page's reader does not get the file (403), the file's key alone does, and every other wave key
    /// together opens neither.
    /// </summary>
    [Fact]
    public async Task AC53_the_series_needs_kpis_read_and_the_csv_needs_kpis_export_each_alone()
    {
        var s = await WaveScenario.ManagedAsync(factory);
        var query = $"warehouseId={s.Warehouse:D}&{Range}";
        var reader = s.TokenFor(s.User, KpisRead);
        var exporter = s.TokenFor(s.User, KpisExport);
        var everythingElse = s.TokenFor(s.User, Read, Create, Update, Configure, Cancel, Release, WaveScenario.Recall, ExceptionsRead, ExceptionsResolve);

        await Expect(s.GetAsync("/api/warehouse/waves/kpis?" + query, reader), 200);
        await Expect(s.GetAsync("/api/warehouse/waves/kpis?" + query, exporter), 403);
        await Expect(s.GetAsync("/api/warehouse/waves/kpis?" + query, everythingElse), 403);
        await Expect(s.GetAsync("/api/warehouse/waves/kpis/export?" + query, reader), 403);
        await Expect(s.GetAsync("/api/warehouse/waves/kpis/export?" + query, everythingElse), 403);
        using var file = await CsvAsync(s, query, "en", exporter);
        Assert.Equal(200, (int)file.StatusCode);
        await Expect(s.GetAsync("/api/warehouse/waves/kpis?" + query, string.Empty), 401);
        await Expect(s.GetAsync("/api/warehouse/waves/kpis/export?" + query, string.Empty), 401);
    }

    /// <summary>
    /// AC-53 (S-53b): the file is the JSON series row for row; its header is in the request's language (Turkish, Arabic, English for a language
    /// the product does not speak); its numbers are invariant ('.' decimal) in every language; UTF-8; nothing of another tenant.
    /// </summary>
    [Theory]
    [InlineData("tr", "Tarih,Serbest Bırakılan Dalga,Ortalama Tamamlanma (dk),Kesime Yetişme Oranı,Toplayıcı Başına Satır / Saat")]
    [InlineData("ar", "التاريخ,الموجات المُطلقة,متوسط الإنجاز (دقيقة),معدل الالتزام بموعد الإغلاق,الأسطر لكل ساعة عمل للمُلتقِط")]
    [InlineData("tr-TR,tr;q=0.9,en;q=0.5", "Tarih,Serbest Bırakılan Dalga,Ortalama Tamamlanma (dk),Kesime Yetişme Oranı,Toplayıcı Başına Satır / Saat")]
    [InlineData("de", "Date,Released Waves,Average Completion (min),Cutoff Hit Rate,Lines per Picker Hour")]
    [InlineData(null, "Date,Released Waves,Average Completion (min),Cutoff Hit Rate,Lines per Picker Hour")]
    public async Task AC53_the_csv_is_the_json_series_row_for_row_with_the_header_in_the_requests_language(string? language, string header)
    {
        var s = await WaveScenario.ManagedAsync(factory);
        Seed(s);
        Seed(await WaveScenario.ManagedAsync(factory));                              // another tenant's waves on the same days
        var query = $"warehouseId={s.Warehouse:D}&{Range}";
        var series = await Expect(s.GetAsync("/api/warehouse/waves/kpis?" + query), 200);

        using var response = await CsvAsync(s, query, language);

        Assert.Equal(200, (int)response.StatusCode);
        Assert.Equal("text/csv; charset=utf-8", response.Content.Headers.ContentType!.ToString());
        Assert.Equal("wave-kpis-2026-03-10-2026-03-12.csv", response.Content.Headers.ContentDisposition!.FileNameStar ?? response.Content.Headers.ContentDisposition.FileName);
        var bytes = await response.Content.ReadAsByteArrayAsync();
        Assert.Equal(Encoding.UTF8.GetPreamble(), bytes[..3]);
        var lines = Encoding.UTF8.GetString(bytes[3..]).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(header, lines[0]);
        string N(decimal? value) => value?.ToString("0.####", CultureInfo.InvariantCulture) ?? string.Empty;
        Assert.Equal(Rows(series).Select(r => $"{r.Date},{r.Released},{N(r.Avg)},{N(r.Rate)},{N(r.PerHour)}"), lines[1..]);
        Assert.Equal(["2026-03-10,2,120,1,3.2", "2026-03-11,2,150,0.3333,1", "2026-03-12,1,1440,,"], lines[1..]);
        Assert.True(WaveDraftContract.Validated.ContainsKey("exportWaveKpis 200"));
    }
}
