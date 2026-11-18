namespace Diten.Platform.Application.Features.SubscriptionPlans;

public sealed record SubscriptionPlanDto(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    bool IsActive,
    bool IsDefault,
    int SortOrder,
    decimal? PriceMonthly,
    decimal? PriceYearly,
    string? Currency,
    bool IsTrialPlan,
    int? TrialDurationDays,
    IReadOnlyDictionary<string, decimal>? DefaultQuotas,
    IReadOnlyList<string> IncludedFeatures,
    IReadOnlyList<string> IncludedModuleKeys,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);

public sealed record SubscriptionPlanListItemDto(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    bool IsActive,
    bool IsDefault,
    int SortOrder,
    decimal? PriceMonthly,
    decimal? PriceYearly,
    string? Currency,
    bool IsTrialPlan,
    int? TrialDurationDays,
    IReadOnlyDictionary<string, decimal>? DefaultQuotas,
    IReadOnlyList<string> IncludedFeatures,
    IReadOnlyList<string> IncludedModuleKeys,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);

public sealed record SubscriptionPlanSummaryDto(
    long TotalPlans,
    long ActivePlans,
    long TrialPlans,
    long PaidPlans);

/// <param name="Code">MOD-0040-FU02 DL-4 — optional: blank takes the system code (<c>PLN-000001</c>) from the record-code
/// engine; a typed code is normalised as before and then is the engine's manual code, and needs <paramref name="CodeReason"/>.</param>
/// <param name="CodeReason">MOD-0040-FU02 DL-4 — why a code was typed (10–500 characters); refused when no code is typed.</param>
public sealed record CreateSubscriptionPlanRequest(
    string? Code,
    string Name,
    string? Description,
    bool IsActive,
    bool IsDefault,
    int? SortOrder,
    decimal? PriceMonthly,
    decimal? PriceYearly,
    string? Currency,
    bool IsTrialPlan,
    int? TrialDurationDays,
    IReadOnlyDictionary<string, decimal>? DefaultQuotas,
    IReadOnlyList<string>? IncludedFeatures,
    IReadOnlyList<string>? IncludedModuleKeys,
    string? CodeReason = null);

/// <param name="CodeReason">MOD-0040-FU02 DL-4 (Q-24 B) — why the code changes (10–500 characters): required when
/// <paramref name="Code"/> differs from the stored code after normalisation, refused when it does not.</param>
public sealed record UpdateSubscriptionPlanRequest(
    string Code,
    string Name,
    string? Description,
    bool IsActive,
    bool IsDefault,
    int? SortOrder,
    decimal? PriceMonthly,
    decimal? PriceYearly,
    string? Currency,
    bool IsTrialPlan,
    int? TrialDurationDays,
    IReadOnlyDictionary<string, decimal>? DefaultQuotas,
    IReadOnlyList<string>? IncludedFeatures,
    IReadOnlyList<string>? IncludedModuleKeys,
    string? CodeReason = null);

public sealed record SubscriptionPlanFilterRequest(
    string? Search,
    bool? IsActive,
    bool? IsTrialPlan,
    int Page = 1,
    int PageSize = 20,
    string Sort = "sortOrder");
