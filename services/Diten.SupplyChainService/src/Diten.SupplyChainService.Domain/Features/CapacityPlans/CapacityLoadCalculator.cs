using System.Globalization;
using System.Text.RegularExpressions;

namespace Diten.SupplyChainService.Domain.Features.CapacityPlans;

/// <summary>
/// MOD-0192 DL-4 Adım A (WP-0192-DL4A): pure infinite-capacity calculation (pack §26.2; Z-2, AA-13, JJ-7…JJ-13, KK-5, KK-6).
/// load(r, w) = Σ grossQuantityBaseUom × factor(skuId, r) over Known rows of week w (warehouses summed, JJ-9);
/// available(r, w) = entered period capacity + Σ availableCapacityDelta of adjustments with the same resource, week and unit;
/// load &gt; available gives one bottleneck with shortfall = load − available. No load shifting, no clamping, no storage.
/// Horizon (TN-C2): weeks whose weekStart lies in [horizonStart, horizonEnd], both ends included.
/// </summary>
public sealed class CapacityLoadCalculator(ICapacityCalculationReader reader)
{
    public const string InfiniteMode = "Infinite";
    public const string FiniteMode = "Finite";

    private static readonly Regex UnsignedDecimal = new(@"\A[0-9]+(?:\.[0-9]+)?\z", RegexOptions.CultureInvariant);
    private static readonly Regex SignedDecimal = new(@"\A-?[0-9]+(?:\.[0-9]+)?\z", RegexOptions.CultureInvariant);

    /// <summary>A Finite request is not opened before any input is read (AC-CL08); otherwise reads the seam and calculates.</summary>
    public async Task<CapacityCalculationOutcome> CalculateAsync(CapacityCalculationRequest request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (IsFinite(request.EvaluationMode))
            return new CapacityCalculationOutcome.NotOpened(CapacityNotOpenedReason.FiniteModeNotSupported);
        var refs = request.ResourceRefs;
        var demand = await reader.ReadDemandAsync(ct);
        var resources = await reader.ReadResourcesAsync(refs, ct);
        var factors = await reader.ReadLoadFactorsAsync(refs, ct);
        var capacities = await reader.ReadPeriodCapacitiesAsync(refs, ct);
        return Calculate(request, new CapacityCalculationData(demand, resources, factors, capacities));
    }

    /// <summary>The pure calculation over already-read inputs.</summary>
    public static CapacityCalculationOutcome Calculate(CapacityCalculationRequest request, CapacityCalculationData data)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(data);
        if (IsFinite(request.EvaluationMode))
            return new CapacityCalculationOutcome.NotOpened(CapacityNotOpenedReason.FiniteModeNotSupported);
        if (request.HorizonEnd < request.HorizonStart)
            throw new CapacityCalculationException("Horizon end precedes horizon start.");

        var requested = request.ResourceRefs;
        if (requested.Count == 0) throw new CapacityCalculationException("No resource requested.");
        if (requested.Distinct(StringComparer.Ordinal).Count() != requested.Count)
            throw new CapacityCalculationException("A resource is requested twice.");

        var units = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var resource in data.Resources)
        {
            if (!requested.Contains(resource.ResourceRef, StringComparer.Ordinal)) continue;
            if (!units.TryAdd(resource.ResourceRef, resource.UomId))
                throw new CapacityCalculationException("A resource is supplied twice.");
        }
        if (requested.Any(r => !units.ContainsKey(r)))
            throw new CapacityCalculationException("A requested resource is not supplied.");

        bool InHorizon(DateOnly week) => week >= request.HorizonStart && week <= request.HorizonEnd;

        // Factor per (skuId, requested resource); a missing pair contributes 0 and is not an error (JJ-10).
        var factors = new Dictionary<(string Sku, string Resource), decimal>();
        foreach (var factor in data.LoadFactors)
        {
            if (!units.ContainsKey(factor.ResourceRef)) continue;
            if (!factors.TryAdd((factor.SkuId, factor.ResourceRef), Parse(factor.Factor, false, "load factor")))
                throw new CapacityCalculationException("A load factor is supplied twice.");
        }
        var loadingSkus = factors.Keys.Select(k => k.Sku).ToHashSet(StringComparer.Ordinal);

        // Horizon weeks: calendar weeks in the horizon plus any in-horizon row week (never silently dropped).
        var weeks = new SortedSet<DateOnly>(data.Demand.CalendarWeekStarts.Where(InHorizon));
        var horizonRows = data.Demand.Rows.Where(row => InHorizon(row.WeekStart)).ToList();
        foreach (var row in horizonRows) weeks.Add(row.WeekStart);

        // AC-CL07: a not-Known in-horizon row of a SKU that loads a requested resource does not open the evaluation.
        foreach (var row in horizonRows)
        {
            var known = row.ValueKind == CapacityDemandValueKind.Known;
            if (known != (row.GrossQuantityBaseUom is not null))
                throw new CapacityCalculationException("grossQuantityBaseUom must be present exactly for Known rows.");
            if (!known && loadingSkus.Contains(row.SkuId))
                return new CapacityCalculationOutcome.NotOpened(CapacityNotOpenedReason.DemandValueNotKnown);
        }

        // Load per (resource, week); only the week's own rows (no shifting, JJ-7, Z-2).
        var load = new Dictionary<(string Resource, DateOnly Week), decimal>();
        foreach (var row in horizonRows)
        {
            if (row.ValueKind != CapacityDemandValueKind.Known) continue;
            var gross = Parse(row.GrossQuantityBaseUom, false, "grossQuantityBaseUom");
            foreach (var resourceRef in requested)
            {
                if (!factors.TryGetValue((row.SkuId, resourceRef), out var factor)) continue;
                var key = (resourceRef, row.WeekStart);
                load[key] = Add(load.GetValueOrDefault(key), Multiply(gross, factor));
            }
        }

        // Entered period capacity per (resource, week); an entered "0" is entered capacity.
        var capacity = new Dictionary<(string Resource, DateOnly Week), decimal>();
        foreach (var entry in data.PeriodCapacities)
        {
            if (!units.ContainsKey(entry.ResourceRef) || !InHorizon(entry.WeekStart)) continue;
            var entered = Parse(entry.Capacity, false, "period capacity");
            if (!capacity.TryAdd((entry.ResourceRef, entry.WeekStart), entered))
                throw new CapacityCalculationException("A period capacity is supplied twice.");
        }

        // Scenario adjustments with the same resource, week and unit are summed (JJ-13); constraintRefs are not read.
        var delta = new Dictionary<(string Resource, DateOnly Week), decimal>();
        foreach (var adjustment in request.Adjustments)
        {
            if (!units.TryGetValue(adjustment.ResourceRef, out var unit)) continue;
            if (!string.Equals(adjustment.UomId, unit, StringComparison.Ordinal)) continue;
            var key = (adjustment.ResourceRef, adjustment.WeekStart);
            delta[key] = Add(delta.GetValueOrDefault(key), Parse(adjustment.AvailableCapacityDelta, true, "availableCapacityDelta"));
        }

        // AC-CL14: every horizon week of every requested resource needs entered capacity, load or not; an adjustment does not replace it.
        foreach (var resourceRef in requested)
            foreach (var week in weeks)
                if (!capacity.ContainsKey((resourceRef, week)))
                    return new CapacityCalculationOutcome.NotOpened(CapacityNotOpenedReason.PeriodCapacityNotEntered);

        var bottlenecks = new List<CapacityLoadBottleneck>();
        foreach (var resourceRef in requested)
        {
            foreach (var week in weeks)
            {
                if (!capacity.TryGetValue((resourceRef, week), out var entered)) continue;
                var available = Add(entered, delta.GetValueOrDefault((resourceRef, week)));
                var required = load.GetValueOrDefault((resourceRef, week));
                if (required > available)
                    bottlenecks.Add(new CapacityLoadBottleneck(resourceRef, week, Text(required), Text(available),
                        Text(Subtract(required, available)), units[resourceRef]));
            }
        }
        return new CapacityCalculationOutcome.Computed(bottlenecks);
    }

    /// <summary>Normalized published Decimal text (WP §2 S-1): no trailing zeros, no lone point, zero is "0". Never rounds.</summary>
    public static string Text(decimal value)
    {
        if (value == 0m) return "0";
        var text = value.ToString(CultureInfo.InvariantCulture);
        return text.Contains('.') ? text.TrimEnd('0').TrimEnd('.') : text;
    }

    private static bool IsFinite(string mode)
    {
        if (string.Equals(mode, FiniteMode, StringComparison.Ordinal)) return true;
        if (string.Equals(mode, InfiniteMode, StringComparison.Ordinal)) return false;
        throw new CapacityCalculationException("Unknown evaluation mode.");
    }

    private static decimal Parse(string? text, bool allowNegative, string what)
    {
        if (text is null || !(allowNegative ? SignedDecimal : UnsignedDecimal).IsMatch(text))
            throw new CapacityCalculationException($"Invalid {what} decimal text.");
        decimal value;
        try
        {
            value = decimal.Parse(text, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture);
        }
        catch (OverflowException e)
        {
            throw new CapacityCalculationException($"{what} exceeds the decimal range.", e);
        }
        var point = text.IndexOf('.');
        if (value.Scale != (point < 0 ? 0 : text.Length - point - 1))
            throw new CapacityCalculationException($"{what} cannot be held without rounding.");
        return value;
    }

    private static decimal Multiply(decimal a, decimal b)
    {
        decimal product;
        try { product = a * b; }
        catch (OverflowException e) { throw new CapacityCalculationException("Load exceeds the decimal range.", e); }
        if (a != 0m && b != 0m && product.Scale != a.Scale + b.Scale)
            throw new CapacityCalculationException("Load cannot be held without rounding.");
        return product;
    }

    private static decimal Add(decimal a, decimal b)
    {
        decimal sum;
        try { sum = a + b; }
        catch (OverflowException e) { throw new CapacityCalculationException("Sum exceeds the decimal range.", e); }
        if (sum.Scale != Math.Max(a.Scale, b.Scale))
            throw new CapacityCalculationException("Sum cannot be held without rounding.");
        return sum;
    }

    private static decimal Subtract(decimal a, decimal b) => Add(a, -b);
}
