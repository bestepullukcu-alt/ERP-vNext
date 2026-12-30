using Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Queries;
using FluentValidation;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Validators;

public sealed class GetEmployeeHistoryValidator : AbstractValidator<GetEmployeeHistoryQuery>
{
    public GetEmployeeHistoryValidator()
    {
        RuleFor(query => query.EmployeeId).NotEmpty();
        RuleFor(query => query.Start).GreaterThanOrEqualTo(0);
        RuleFor(query => query.Length).InclusiveBetween(1, 100);
    }
}
