namespace Diten.SupplyChainService.Domain.Features.CapacityPlans;

// MOD-0192 DL-4 Adım A (WP-0192-DL4A): input and outcome types of the pure capacity calculation (pack §26.2).
// Reader seam only (pack line 108: E4): no real reader, nothing is stored. Field names avoid the r1 §16 forbidden list
// (DemandQuantity, ForecastSeries, Confidence, DemandConfidence, Quantity, Series); the demand row carries the Demand v2 name.
// The period key is the Demand v2 week's weekStart (WP §2 S-2); no period text is produced in this step.
// Decimal values are the published Decimal text (invariant culture); no floating point (TN-C1).

/// <summary>Demand v2 <c>RevisionRow.valueKind</c>.</summary>
public enum CapacityDemandValueKind { Known, Missing, Unknown }

/// <summary>One Demand v2 revision row (skuId + warehouseId + week). <see cref="GrossQuantityBaseUom"/> is present only when Known.</summary>
public sealed record CapacityDemandRow(string SkuId, string WarehouseId, DateOnly WeekStart, CapacityDemandValueKind ValueKind, string? GrossQuantityBaseUom);

/// <summary>Demand side of the calculation: the revision's calendar week starts (CalendarSnapshot.weeks) and its rows.</summary>
public sealed record CapacityDemandInput(IReadOnlyList<DateOnly> CalendarWeekStarts, IReadOnlyList<CapacityDemandRow> Rows);

/// <summary>A requested resource and its capacity unit (AA-13, MOD-0192 own data).</summary>
public sealed record CapacityResourceInput(string ResourceRef, string UomId);

/// <summary>Load factor per (skuId, resource): resource capacity units per one base unit of the SKU (JJ-8; zero or positive).</summary>
public sealed record CapacityLoadFactorInput(string SkuId, string ResourceRef, string Factor);

/// <summary>Entered period capacity of a resource for one week (AA-13; zero or positive). An entered "0" is entered capacity.</summary>
public sealed record CapacityPeriodCapacityInput(string ResourceRef, DateOnly WeekStart, string Capacity);

/// <summary>Scenario adjustment keyed by week (JJ-13); may be negative.</summary>
public sealed record CapacityAdjustmentInput(string ResourceRef, DateOnly WeekStart, string AvailableCapacityDelta, string UomId);

/// <summary>
/// One evaluation request. <see cref="EvaluationMode"/> is the published value (<c>Infinite</c> / <c>Finite</c>).
/// <see cref="ConstraintRefs"/> is carried but never read by the calculation (JJ-13, AC-CL09).
/// </summary>
public sealed record CapacityCalculationRequest(
    string EvaluationMode,
    DateOnly HorizonStart,
    DateOnly HorizonEnd,
    IReadOnlyList<string> ResourceRefs,
    IReadOnlyList<CapacityConstraintReference> ConstraintRefs,
    IReadOnlyList<CapacityAdjustmentInput> Adjustments);

/// <summary>Reader seam (TN-C3: asynchronous). Real readers arrive in steps B/C; tests use in-memory sources.</summary>
public interface ICapacityCalculationReader
{
    Task<CapacityDemandInput> ReadDemandAsync(CancellationToken ct);
    Task<IReadOnlyList<CapacityResourceInput>> ReadResourcesAsync(IReadOnlyList<string> resourceRefs, CancellationToken ct);
    Task<IReadOnlyList<CapacityLoadFactorInput>> ReadLoadFactorsAsync(IReadOnlyList<string> resourceRefs, CancellationToken ct);
    Task<IReadOnlyList<CapacityPeriodCapacityInput>> ReadPeriodCapacitiesAsync(IReadOnlyList<string> resourceRefs, CancellationToken ct);
}

/// <summary>All inputs the pure calculation needs, already read.</summary>
public sealed record CapacityCalculationData(
    CapacityDemandInput Demand,
    IReadOnlyList<CapacityResourceInput> Resources,
    IReadOnlyList<CapacityLoadFactorInput> LoadFactors,
    IReadOnlyList<CapacityPeriodCapacityInput> PeriodCapacities);

/// <summary>Bottleneck of one (resource, week): requiredCapacity &gt; availableCapacity (Z-2). Decimal fields are normalized text.</summary>
public sealed record CapacityLoadBottleneck(string ResourceRef, DateOnly WeekStart, string RequiredCapacity, string AvailableCapacity, string Shortfall, string UomId);

/// <summary>Internal reasons the evaluation is not opened. Internal names only: no HTTP code, never written to a response (codes: C-1).</summary>
public enum CapacityNotOpenedReason { FiniteModeNotSupported, DemandValueNotKnown, PeriodCapacityNotEntered }

/// <summary>Either the bottleneck list or an explicit "not opened".</summary>
public abstract record CapacityCalculationOutcome
{
    private CapacityCalculationOutcome() { }
    public sealed record Computed(IReadOnlyList<CapacityLoadBottleneck> Bottlenecks) : CapacityCalculationOutcome;
    public sealed record NotOpened(CapacityNotOpenedReason Reason) : CapacityCalculationOutcome;
}

/// <summary>Explicit internal error (invalid input text, inconsistent input, or decimal overflow / precision loss). Never silent rounding.</summary>
public sealed class CapacityCalculationException(string message, Exception? inner = null) : Exception(message, inner);
