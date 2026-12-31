using Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Commands;
using FluentValidation;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Validators;

public sealed class RenewEmployeeFieldProtectionValidator : AbstractValidator<RenewEmployeeFieldProtectionCommand>
{
    public RenewEmployeeFieldProtectionValidator()
    {
        RuleFor(x => x.Collection)
            .IsInEnum();
        RuleFor(x => x.TenantId)
            .NotEmpty();
        RuleFor(x => x.RecordIds)
            .NotEmpty()
            .Must(ids => ids is null || ids.Count <= RenewEmployeeFieldProtectionCommand.MaximumRecords)
            .WithMessage($"At most {RenewEmployeeFieldProtectionCommand.MaximumRecords} records are renewed at once.");
    }
}
