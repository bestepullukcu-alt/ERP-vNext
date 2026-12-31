using Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Commands;
using FluentValidation;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Validators;

public sealed class CancelEmployeeDraftValidator : AbstractValidator<CancelEmployeeDraftCommand>
{
    private const int ShortestReason = 3;
    private const int LongestReason = 500;

    public CancelEmployeeDraftValidator()
    {
        RuleFor(x => x.DraftSessionId).NotEmpty();
        RuleFor(x => x.IfMatch).NotEmpty().WithMessage("If-Match header is required.");
        RuleFor(x => x.Request).Must(FreeText.IsPlain).WithMessage(FreeText.Message);
        RuleFor(x => x.Request.IdempotencyKey).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Request.Reason)
            .Must(reason => reason?.Trim() is { Length: >= ShortestReason and <= LongestReason })
            .WithMessage("The reason must be 3 to 500 characters.");
    }
}
