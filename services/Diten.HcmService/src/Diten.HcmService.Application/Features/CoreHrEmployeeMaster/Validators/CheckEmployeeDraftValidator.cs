using Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Queries;
using FluentValidation;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Validators;

public sealed class CheckEmployeeDraftValidator : AbstractValidator<CheckEmployeeDraftQuery>
{
    public CheckEmployeeDraftValidator()
    {
        RuleFor(query => query.DraftSessionId).NotEmpty();
    }
}
