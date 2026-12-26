using Diten.Platform.Application.Features.Leave.Commands;
using FluentValidation;

namespace Diten.Platform.Application.Features.Leave.Validators;

/// <summary>MOD-0280-FU02 — the shape of an edit. The code, the category, the unit and the version are compared with the
/// stored type, so the handler answers for them.</summary>
public sealed class UpdateLeaveTypeValidator : AbstractValidator<UpdateLeaveTypeCommand>
{
    public UpdateLeaveTypeValidator() => this.AddLeaveTypeFieldRules(x => x.Request);
}
