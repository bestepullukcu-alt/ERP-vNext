using Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Queries;
using FluentValidation;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Validators;

public sealed class GetEmployeeDraftOptionsValidator : AbstractValidator<GetEmployeeDraftOptionsQuery>
{
    public GetEmployeeDraftOptionsValidator()
    {
        RuleFor(query => query.DraftSessionId).NotEmpty();
    }
}
