using Diten.SupplyChainService.Domain.Features.CapacityPlans;
using Xunit;
using Computed = Diten.SupplyChainService.Domain.Features.CapacityPlans.CapacityCalculationOutcome.Computed;
using NotOpened = Diten.SupplyChainService.Domain.Features.CapacityPlans.CapacityCalculationOutcome.NotOpened;

namespace Diten.SupplyChainService.Tests.CapacityPlans;

/// <summary>
/// MOD-0192 DL-4 Adım A (WP-0192-DL4A §4.2): pure calculation over the reader seam — E4 evidence, not live evidence (pack line 108).
/// AC-CL01, AC-CL02, AC-CL03, AC-CL07, AC-CL08 (calculation part), AC-CL09, AC-CL13, AC-CL14; TN-C1, TN-C2.
/// </summary>
public sealed class CapacityLoadCalculatorTests
{
    private static readonly DateOnly W0 = new(2027, 1, 11);
    private static readonly DateOnly W1 = new(2027, 1, 18);
    private static readonly DateOnly W2 = new(2027, 1, 25);
    private static readonly DateOnly W3 = new(2027, 2, 1);
    private const string Line = "line-4";
    private const string Press = "press-2";
    private const string SkuA = "6f0c6b1e-0000-4000-8000-00000000000a";
    private const string SkuB = "6f0c6b1e-0000-4000-8000-00000000000b";

    private sealed class Case
    {
        public string Mode = CapacityLoadCalculator.InfiniteMode;
        public DateOnly HorizonStart = W1;
        public DateOnly HorizonEnd = W2;
        public List<string> Requested = [Line];
        public List<DateOnly> Calendar = [W1, W2];
        public List<CapacityDemandRow> Rows = [];
        public List<CapacityResourceInput> Resources = [new(Line, "HOUR"), new(Press, "STROKE")];
        public List<CapacityLoadFactorInput> Factors = [];
        public List<CapacityPeriodCapacityInput> Capacities = [];
        public List<CapacityAdjustmentInput> Adjustments = [];
        public List<CapacityConstraintReference> ConstraintRefs = [];

        public Case Capacity(string resource, DateOnly week, string value) { Capacities.Add(new(resource, week, value)); return this; }
        public Case Factor(string sku, string resource, string value) { Factors.Add(new(sku, resource, value)); return this; }
        public Case Known(string sku, string warehouse, DateOnly week, string gross) { Rows.Add(new(sku, warehouse, week, CapacityDemandValueKind.Known, gross)); return this; }
        public Case NotKnown(string sku, DateOnly week, CapacityDemandValueKind kind) { Rows.Add(new(sku, "WH-1", week, kind, null)); return this; }
        public Case Adjust(string resource, DateOnly week, string delta, string uom) { Adjustments.Add(new(resource, week, delta, uom)); return this; }

        public CapacityCalculationRequest Request() => new(Mode, HorizonStart, HorizonEnd, Requested, ConstraintRefs, Adjustments);
        public CapacityCalculationData Data() => new(new CapacityDemandInput(Calendar, Rows), Resources, Factors, Capacities);
        public CapacityCalculationOutcome Run() => CapacityLoadCalculator.Calculate(Request(), Data());
    }

    /// <summary>Line capacity entered for both default weeks.</summary>
    private static Case LineCase(string w1Capacity = "100", string w2Capacity = "100") =>
        new Case().Capacity(Line, W1, w1Capacity).Capacity(Line, W2, w2Capacity);

    private static IReadOnlyList<CapacityLoadBottleneck> Bottlenecks(CapacityCalculationOutcome outcome) =>
        Assert.IsType<Computed>(outcome).Bottlenecks;

    private static void AssertNotOpened(CapacityCalculationOutcome outcome, CapacityNotOpenedReason reason) =>
        Assert.Equal(reason, Assert.IsType<NotOpened>(outcome).Reason);

    // ---- A-1 / AC-CL01 ----

    [Fact]
    public void AC_CL01_two_warehouses_of_one_sku_are_summed_on_the_resource()
    {
        var c = LineCase("70").Factor(SkuA, Line, "1.5").Known(SkuA, "WH-1", W1, "30").Known(SkuA, "WH-2", W1, "20");
        var row = Assert.Single(Bottlenecks(c.Run()));
        Assert.Equal(new CapacityLoadBottleneck(Line, W1, "75", "70", "5", "HOUR"), row);
    }

    [Fact]
    public void AC_CL01_two_skus_load_one_resource()
    {
        var c = LineCase("20.000").Factor(SkuA, Line, "2").Factor(SkuB, Line, "0.25")
            .Known(SkuA, "WH-1", W1, "10").Known(SkuB, "WH-1", W1, "5");
        var row = Assert.Single(Bottlenecks(c.Run()));
        Assert.Equal(new CapacityLoadBottleneck(Line, W1, "21.25", "20", "1.25", "HOUR"), row);
    }

    [Fact]
    public void AC_CL01_a_row_of_another_week_does_not_enter_the_week()
    {
        var c = LineCase("5", "200").Factor(SkuA, Line, "1").Known(SkuA, "WH-1", W1, "10").Known(SkuA, "WH-1", W2, "100");
        var row = Assert.Single(Bottlenecks(c.Run()));
        Assert.Equal(new CapacityLoadBottleneck(Line, W1, "10", "5", "5", "HOUR"), row);
    }

    [Fact]
    public void AC_CL01_load_is_quantity_times_factor_byte_for_byte()
    {
        var c = LineCase("4.9").Factor(SkuA, Line, "0.400").Known(SkuA, "WH-1", W1, "12.50");
        var row = Assert.Single(Bottlenecks(c.Run()));
        Assert.Equal("5", row.RequiredCapacity);
        Assert.Equal("4.9", row.AvailableCapacity);
        Assert.Equal("0.1", row.Shortfall);
    }

    [Theory]
    [InlineData("80.000", "80")]
    [InlineData("80.50", "80.5")]
    [InlineData("-0.0", "0")]
    [InlineData("0.000", "0")]
    [InlineData("-12.340", "-12.34")]
    [InlineData("1200", "1200")]
    public void TN_C1_decimal_text_is_normalized_never_rounded(string value, string expected) =>
        Assert.Equal(expected, CapacityLoadCalculator.Text(decimal.Parse(value, System.Globalization.CultureInfo.InvariantCulture)));

    [Fact]
    public void TN_C1_overflow_or_precision_loss_is_an_explicit_error_not_a_rounding()
    {
        var overflow = LineCase().Factor(SkuA, Line, "79228162514264337593543950335").Known(SkuA, "WH-1", W1, "2");
        Assert.Throws<CapacityCalculationException>(() => overflow.Run());
        var precision = LineCase().Factor(SkuA, Line, "0.000000000000001").Known(SkuA, "WH-1", W1, "0.000000000000001");
        Assert.Throws<CapacityCalculationException>(() => precision.Run());
        var tooManyDigits = LineCase().Factor(SkuA, Line, "1.12345678901234567890123456789").Known(SkuA, "WH-1", W1, "1");
        Assert.Throws<CapacityCalculationException>(() => tooManyDigits.Run());
        var culture = LineCase().Factor(SkuA, Line, "1,5").Known(SkuA, "WH-1", W1, "1");
        Assert.Throws<CapacityCalculationException>(() => culture.Run());
    }

    // ---- A-2 / AC-CL02 ----

    [Fact]
    public void AC_CL02_load_above_capacity_gives_one_row_with_positive_shortfall()
    {
        var c = LineCase("100").Factor(SkuA, Line, "1").Known(SkuA, "WH-1", W1, "100.5");
        Assert.Equal(new CapacityLoadBottleneck(Line, W1, "100.5", "100", "0.5", "HOUR"), Assert.Single(Bottlenecks(c.Run())));
    }

    [Fact]
    public void AC_CL02_load_equal_to_capacity_gives_no_row()
    {
        var c = LineCase("100.00").Factor(SkuA, Line, "1").Known(SkuA, "WH-1", W1, "100");
        Assert.Empty(Bottlenecks(c.Run()));
    }

    [Fact]
    public void AC_CL02_load_below_capacity_gives_no_row()
    {
        var c = LineCase("100").Factor(SkuA, Line, "1").Known(SkuA, "WH-1", W1, "99.99");
        Assert.Empty(Bottlenecks(c.Run()));
    }

    // ---- A-3 / AC-CL03 ----

    [Fact]
    public void AC_CL03_excess_is_not_shifted_to_the_next_week()
    {
        var c = LineCase("100", "100").Factor(SkuA, Line, "1").Known(SkuA, "WH-1", W1, "150").Known(SkuA, "WH-1", W2, "80");
        var row = Assert.Single(Bottlenecks(c.Run()));
        Assert.Equal(new CapacityLoadBottleneck(Line, W1, "150", "100", "50", "HOUR"), row);
    }

    // ---- A-4 / AC-CL07 ----

    [Theory]
    [InlineData(CapacityDemandValueKind.Unknown)]
    [InlineData(CapacityDemandValueKind.Missing)]
    public void AC_CL07_not_known_row_of_a_factored_sku_does_not_open(CapacityDemandValueKind kind)
    {
        var c = LineCase().Factor(SkuA, Line, "1").Known(SkuA, "WH-1", W1, "10").NotKnown(SkuA, W2, kind);
        AssertNotOpened(c.Run(), CapacityNotOpenedReason.DemandValueNotKnown);
    }

    [Fact]
    public void AC_CL07_not_known_row_of_a_sku_without_factor_on_requested_resources_is_not_a_reason()
    {
        // SkuB has a factor only on Press, which is not requested.
        var c = LineCase("5").Factor(SkuA, Line, "1").Factor(SkuB, Press, "3")
            .Known(SkuA, "WH-1", W1, "10").NotKnown(SkuB, W1, CapacityDemandValueKind.Missing).NotKnown(SkuB, W2, CapacityDemandValueKind.Unknown);
        Assert.Equal(new CapacityLoadBottleneck(Line, W1, "10", "5", "5", "HOUR"), Assert.Single(Bottlenecks(c.Run())));
    }

    [Fact]
    public void AC_CL07_pair_without_factor_contributes_zero_and_is_not_an_error()
    {
        var c = LineCase("10").Capacity(Press, W1, "10").Capacity(Press, W2, "10");
        c.Requested = [Line, Press];
        c.Factor(SkuA, Line, "1").Factor(SkuB, Press, "1").Known(SkuA, "WH-1", W1, "12").Known(SkuB, "WH-1", W1, "4");
        var row = Assert.Single(Bottlenecks(c.Run()));
        Assert.Equal(new CapacityLoadBottleneck(Line, W1, "12", "10", "2", "HOUR"), row);
    }

    // ---- A-5 / AC-CL08 ----

    [Fact]
    public async Task AC_CL08_finite_is_not_opened_before_any_input_is_read()
    {
        var reader = new CountingReader(LineCase("1").Factor(SkuA, Line, "1").Known(SkuA, "WH-1", W1, "10"));
        var request = LineCase().Request() with { EvaluationMode = CapacityLoadCalculator.FiniteMode };
        var outcome = await new CapacityLoadCalculator(reader).CalculateAsync(request, CancellationToken.None);
        AssertNotOpened(outcome, CapacityNotOpenedReason.FiniteModeNotSupported);
        Assert.Equal(0, reader.Reads);
    }

    [Fact]
    public void AC_CL08_finite_is_not_calculated_as_infinite()
    {
        var c = LineCase("1").Factor(SkuA, Line, "1").Known(SkuA, "WH-1", W1, "10");
        c.Mode = CapacityLoadCalculator.FiniteMode;
        AssertNotOpened(c.Run(), CapacityNotOpenedReason.FiniteModeNotSupported);
    }

    [Fact]
    public async Task AC_CL08_infinite_reads_the_seam_and_calculates()
    {
        var c = LineCase("1").Factor(SkuA, Line, "1").Known(SkuA, "WH-1", W1, "10");
        var reader = new CountingReader(c);
        var outcome = await new CapacityLoadCalculator(reader).CalculateAsync(c.Request(), CancellationToken.None);
        Assert.Equal(new CapacityLoadBottleneck(Line, W1, "10", "1", "9", "HOUR"), Assert.Single(Bottlenecks(outcome)));
        Assert.Equal(4, reader.Reads);
    }

    // ---- A-6 / AC-CL09 ----

    [Fact]
    public void AC_CL09_positive_adjustment_closes_a_bottleneck()
    {
        var c = LineCase("100").Factor(SkuA, Line, "1").Known(SkuA, "WH-1", W1, "110").Adjust(Line, W1, "10", "HOUR");
        Assert.Empty(Bottlenecks(c.Run()));
    }

    [Fact]
    public void AC_CL09_negative_adjustment_opens_a_bottleneck_and_same_triple_is_summed()
    {
        var c = LineCase("100").Factor(SkuA, Line, "1").Known(SkuA, "WH-1", W1, "90")
            .Adjust(Line, W1, "-15", "HOUR").Adjust(Line, W1, "-5.0", "HOUR");
        Assert.Equal(new CapacityLoadBottleneck(Line, W1, "90", "80", "10", "HOUR"), Assert.Single(Bottlenecks(c.Run())));
    }

    [Fact]
    public void AC_CL09_adjustment_of_another_resource_week_or_unit_has_no_effect()
    {
        var c = LineCase("100", "100").Capacity(Press, W1, "100").Capacity(Press, W2, "100");
        c.Requested = [Line, Press];
        c.Factor(SkuA, Line, "1").Known(SkuA, "WH-1", W1, "110")
            .Adjust(Press, W1, "50", "STROKE")      // another resource
            .Adjust(Line, W2, "50", "HOUR")         // another week
            .Adjust(Line, W1, "50", "MINUTE");      // another unit
        Assert.Equal(new CapacityLoadBottleneck(Line, W1, "110", "100", "10", "HOUR"), Assert.Single(Bottlenecks(c.Run())));
    }

    [Fact]
    public void AC_CL09_constraint_refs_are_not_read()
    {
        static Case Scenario() => LineCase("100", "100").Factor(SkuA, Line, "1").Known(SkuA, "WH-1", W1, "120").Known(SkuA, "WH-1", W2, "90");
        var plain = Scenario();
        var withRefs = Scenario();
        withRefs.ConstraintRefs = [new("line-4-hours", "SUPPLY-CONSTRAINTS", "8"), new("line-4-crew", "SUPPLY-CONSTRAINTS", "9")];
        var a = Bottlenecks(plain.Run());
        var b = Bottlenecks(withRefs.Run());
        Assert.Single(a);
        Assert.Equal(a, b);
    }

    // ---- A-7 / AC-CL13 ----

    [Fact]
    public void AC_CL13_negative_available_capacity_is_not_clamped()
    {
        var c = LineCase("10").Factor(SkuA, Line, "1").Known(SkuA, "WH-1", W1, "5").Adjust(Line, W1, "-30", "HOUR");
        var row = Assert.Single(Bottlenecks(c.Run()));
        Assert.Equal(new CapacityLoadBottleneck(Line, W1, "5", "-20", "25", "HOUR"), row);
    }

    [Fact]
    public void AC_CL13_zero_load_with_negative_capacity_is_a_bottleneck()
    {
        var c = LineCase("0").Adjust(Line, W1, "-7.50", "HOUR");
        var row = Assert.Single(Bottlenecks(c.Run()));
        Assert.Equal(new CapacityLoadBottleneck(Line, W1, "0", "-7.5", "7.5", "HOUR"), row);
    }

    // ---- A-8 / AC-CL14 ----

    [Fact]
    public void AC_CL14_week_without_entered_capacity_does_not_open_even_without_load()
    {
        var c = new Case().Capacity(Line, W1, "100").Factor(SkuA, Line, "1").Known(SkuA, "WH-1", W1, "10");
        AssertNotOpened(c.Run(), CapacityNotOpenedReason.PeriodCapacityNotEntered);
    }

    [Fact]
    public void AC_CL14_week_without_entered_capacity_with_load_does_not_open()
    {
        var c = new Case().Capacity(Line, W1, "100").Factor(SkuA, Line, "1").Known(SkuA, "WH-1", W2, "10");
        AssertNotOpened(c.Run(), CapacityNotOpenedReason.PeriodCapacityNotEntered);
    }

    [Fact]
    public void AC_CL14_entered_zero_is_entered_capacity()
    {
        Assert.Empty(Bottlenecks(LineCase("0", "0").Run()));
        var loaded = LineCase("0", "0").Factor(SkuA, Line, "1").Known(SkuA, "WH-1", W2, "3");
        Assert.Equal(new CapacityLoadBottleneck(Line, W2, "3", "0", "3", "HOUR"), Assert.Single(Bottlenecks(loaded.Run())));
    }

    [Fact]
    public void AC_CL14_adjustment_does_not_replace_missing_period_capacity()
    {
        var c = new Case().Capacity(Line, W1, "100").Adjust(Line, W2, "100", "HOUR");
        AssertNotOpened(c.Run(), CapacityNotOpenedReason.PeriodCapacityNotEntered);
    }

    [Fact]
    public void AC_CL14_every_requested_resource_needs_capacity()
    {
        var c = LineCase();
        c.Requested = [Line, Press];
        c.Capacity(Press, W1, "10");
        AssertNotOpened(c.Run(), CapacityNotOpenedReason.PeriodCapacityNotEntered);
    }

    // ---- A-9 / TN-C2 ----

    [Fact]
    public void TN_C2_rows_outside_the_horizon_do_not_load_and_both_ends_are_included()
    {
        var c = LineCase("5", "5").Factor(SkuA, Line, "1")
            .Known(SkuA, "WH-1", W0, "1000").Known(SkuA, "WH-1", W3, "1000")   // outside: no load, no capacity needed
            .NotKnown(SkuA, W3, CapacityDemandValueKind.Unknown)               // outside: not a reason
            .Known(SkuA, "WH-1", W1, "6").Known(SkuA, "WH-1", W2, "7");        // horizonStart and horizonEnd weeks
        c.Calendar = [W0, W1, W2, W3];
        Assert.Equal(
            new[] { new CapacityLoadBottleneck(Line, W1, "6", "5", "1", "HOUR"), new CapacityLoadBottleneck(Line, W2, "7", "5", "2", "HOUR") },
            Bottlenecks(c.Run()));
    }

    /// <summary>In-memory reader seam that counts reads (AC-CL08: Finite reads nothing).</summary>
    private sealed class CountingReader(Case source) : ICapacityCalculationReader
    {
        public int Reads { get; private set; }
        public Task<CapacityDemandInput> ReadDemandAsync(CancellationToken ct) { Reads++; return Task.FromResult(source.Data().Demand); }
        public Task<IReadOnlyList<CapacityResourceInput>> ReadResourcesAsync(IReadOnlyList<string> resourceRefs, CancellationToken ct) { Reads++; return Task.FromResult<IReadOnlyList<CapacityResourceInput>>(source.Resources); }
        public Task<IReadOnlyList<CapacityLoadFactorInput>> ReadLoadFactorsAsync(IReadOnlyList<string> resourceRefs, CancellationToken ct) { Reads++; return Task.FromResult<IReadOnlyList<CapacityLoadFactorInput>>(source.Factors); }
        public Task<IReadOnlyList<CapacityPeriodCapacityInput>> ReadPeriodCapacitiesAsync(IReadOnlyList<string> resourceRefs, CancellationToken ct) { Reads++; return Task.FromResult<IReadOnlyList<CapacityPeriodCapacityInput>>(source.Capacities); }
    }
}
