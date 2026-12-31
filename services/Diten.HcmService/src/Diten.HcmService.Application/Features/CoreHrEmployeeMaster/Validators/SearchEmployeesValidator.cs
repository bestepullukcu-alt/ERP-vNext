using Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Handlers.QueryHandlers;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Queries;
using Diten.HcmService.Domain.Repositories;
using FluentValidation;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Validators;

public sealed class SearchEmployeesValidator : AbstractValidator<SearchEmployeesQuery>
{
    public SearchEmployeesValidator()
    {
        RuleFor(query => query.Search).MaximumLength(100);
        RuleFor(query => query.Search).Must(FreeText.IsPlain).WithMessage(FreeText.Message);
        RuleFor(query => query.Start).GreaterThanOrEqualTo(0);
        RuleFor(query => query.Length).InclusiveBetween(1, 100);
        RuleFor(query => query.OrderBy)
            .Must(value => string.IsNullOrEmpty(value) || SearchEmployeesHandler.Orders.ContainsKey(value))
            .WithMessage("The list cannot be sorted by this value.");
        RuleFor(query => query.OrderDir)
            .Must(value => string.IsNullOrEmpty(value) || value is "asc" or "desc")
            .WithMessage("Sort direction must be asc or desc.");
        RuleForEach(query => query.Statuses)
            .Must(value => EmployeeRegistryStatuses.All.Contains(value, StringComparer.Ordinal))
            .WithMessage("The status is not one of the list's states.");
        RuleFor(query => query.View)
            .Must(value => string.IsNullOrEmpty(value) || SearchEmployeesHandler.Views.ContainsKey(value))
            .WithMessage("The list has no view of this name.");
    }
}
