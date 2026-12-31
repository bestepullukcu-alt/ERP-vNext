using Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Queries;
using FluentValidation;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Validators;

public sealed class GetEmployeeDraftValidator : AbstractValidator<GetEmployeeDraftQuery>
{
    public GetEmployeeDraftValidator()
    {
        RuleFor(x => x.DraftSessionId)
            .NotEmpty();
    }
}
