using Diten.InventoryService.Application.Common;
using Diten.InventoryService.Application.Features.BarcodeScans.Commands;
using Diten.InventoryService.Domain.Barcode.Rules;
using FluentValidation;

namespace Diten.InventoryService.Application.Features.BarcodeScans.Validators;

/// <summary>
/// Pack §12 — a new PIN's shape: 4..8 digits; one digit repeated (1111) and a run of consecutive digits (1234, 4321) are refused. The message
/// never repeats the PIN.
/// </summary>
public sealed class SetSupervisorPinValidator : AbstractValidator<SetSupervisorPinCommand>
{
    public SetSupervisorPinValidator() => RuleFor(x => x.Pin).Custom((pin, context) =>
    {
        var message = !SupervisorPinRules.IsWellFormed(pin)
            ? $"pin is required: {SupervisorPinRules.MinLength}-{SupervisorPinRules.MaxLength} digits."
            : SupervisorPinRules.IsWeak(pin!)
                ? "pin is too weak: a repeated digit or a run of consecutive digits is not accepted."
                : null;
        if (message is not null)
            context.AddFailure(new FluentValidation.Results.ValidationFailure("request", message) { ErrorCode = InventoryErrorCodes.InvalidRequest });
    });
}
