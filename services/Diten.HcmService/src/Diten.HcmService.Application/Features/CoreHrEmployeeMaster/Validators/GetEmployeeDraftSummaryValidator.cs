using Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Queries;
using FluentValidation;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Validators;

public sealed class GetEmployeeDraftSummaryValidator : AbstractValidator<GetEmployeeDraftSummaryQuery>
{
    public GetEmployeeDraftSummaryValidator()
    {
        RuleFor(query => query.DraftSessionId).NotEmpty();
    }
}
