using Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Commands;
using Diten.HcmService.Domain.Entities;
using FluentValidation;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Validators;

/// <summary>
/// The seen candidates are ids and nothing else: none empty, none twice, and no more than a search can turn up. A longer
/// list is refused, never cut.
/// </summary>
public sealed class DecideSimilarPersonValidator : AbstractValidator<DecideSimilarPersonCommand>
{
    public DecideSimilarPersonValidator(PersonSearchLimits limits)
    {
        RuleFor(x => x.DraftSessionId).NotEmpty();
        RuleFor(x => x.IfMatch).NotEmpty().WithMessage("If-Match header is required.");
        RuleFor(x => x.Request).Must(FreeText.IsPlain).WithMessage(FreeText.Message);
        RuleFor(x => x.Request.IdempotencyKey).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Request.Decision)
            .Must(decision => decision is nameof(SimilarPersonDecision.SamePerson) or nameof(SimilarPersonDecision.DifferentPerson))
            .WithMessage("Decision is not an accepted value.");
        RuleFor(x => x.Request.SeenCandidateKeys)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("The seen candidates are required.")
            .Must(keys => keys!.Count <= limits.MaximumSeenKeys).WithMessage("The list of seen candidates is too long.")
            .Must(keys => keys!.All(key => key != Guid.Empty)).WithMessage("A seen candidate is empty.")
            .Must(keys => keys!.Distinct().Count() == keys!.Count).WithMessage("A seen candidate is listed twice.");
        RuleFor(x => x.Request.CandidateKey)
            .Must((command, key) => command.Request.Decision != nameof(SimilarPersonDecision.SamePerson)
                                    || (key is { } chosen && (command.Request.SeenCandidateKeys?.Contains(chosen) ?? false)))
            .WithMessage("The chosen candidate has to be one of the seen ones.");
    }
}
