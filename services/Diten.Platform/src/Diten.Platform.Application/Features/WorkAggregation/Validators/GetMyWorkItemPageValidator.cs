using Diten.Platform.Application.Features.WorkAggregation.Queries;
using Diten.Platform.Application.Features.WorkAggregation.Services;
using FluentValidation;

namespace Diten.Platform.Application.Features.WorkAggregation.Validators;

/// <summary>
/// MOD-0024-FU01 §12 — refuses a page request before any provider is called. Each rule names its own reason code; the
/// values are read by <see cref="WorkItemPageFilter"/>, the same reading the handler applies.
/// </summary>
public sealed class GetMyWorkItemPageValidator : AbstractValidator<GetMyWorkItemPageQuery>
{
    public GetMyWorkItemPageValidator()
    {
        RuleFor(x => x.Tab)
            .Must(raw => WorkItemPageFilter.TryReadCode(raw, WorkItemContract.Tabs, out _))
            .WithErrorCode(WorkAggregationReasonCodes.FilterInvalid)
            .WithMessage($"tab must be one of: {string.Join(", ", WorkItemContract.Tabs)}.");

        RuleFor(x => x.Status)
            .Must(raw => WorkItemPageFilter.TryReadCode(raw, WorkItemContract.NormalizedStatuses, out _))
            .WithErrorCode(WorkAggregationReasonCodes.FilterInvalid)
            .WithMessage($"status must be one of: {string.Join(", ", WorkItemContract.NormalizedStatuses)}.");

        // Only islerim has segments, so a segment without that tab is a question with no answer — refused rather than
        // answered with an empty page the caller would read as "nothing to do".
        RuleFor(x => x.Segment)
            .Must((query, raw) => raw is null
                                  || (WorkItemPageFilter.TryReadCode(raw, WorkItemContract.Segments, out _)
                                      && string.Equals(
                                          query.Tab, WorkItemContract.TabMine, StringComparison.OrdinalIgnoreCase)))
            .WithErrorCode(WorkAggregationReasonCodes.FilterInvalid)
            .WithMessage(
                $"segment must be one of: {string.Join(", ", WorkItemContract.Segments)}, "
                + $"with tab={WorkItemContract.TabMine}.");

        RuleFor(x => x.SlaRiskOnly)
            .Must(raw => WorkItemPageFilter.TryReadFlag(raw, out _))
            .WithErrorCode(WorkAggregationReasonCodes.FilterInvalid)
            .WithMessage("slaRiskOnly must be true or false.");

        RuleFor(x => x.DueBefore)
            .Must(raw => WorkItemPageFilter.TryReadInstant(raw, out _))
            .WithErrorCode(WorkAggregationReasonCodes.FilterInvalid)
            .WithMessage("dueBefore must be an ISO 8601 date and time with an offset.");

        RuleFor(x => x.PageSize)
            .Must(raw => WorkItemPageFilter.TryReadPageSize(raw, out _))
            .WithErrorCode(WorkAggregationReasonCodes.PageSizeInvalid)
            .WithMessage($"pageSize must be between 1 and {WorkItemPageFilter.MaxPageSize}.");

        // A cursor is checked against the question it is sent with, so it is only checked once that question is readable;
        // an unreadable filter is already refused above, with its own code.
        RuleFor(x => x.Cursor)
            .Must((query, raw) => raw is null
                                  || !WorkItemPageFilter.TryRead(query, out var filter)
                                  || WorkItemPageCursor.TryRead(raw, filter, out _))
            .WithErrorCode(WorkAggregationReasonCodes.CursorInvalid)
            .WithMessage("cursor is not one this list returned for the same filters.");
    }
}
