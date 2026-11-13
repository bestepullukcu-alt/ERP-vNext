using Diten.InventoryService.Domain.Barcode.Rules;
using FluentValidation;

namespace Diten.InventoryService.Application.Features.BarcodeScans.Validators;

/// <summary>
/// Pack §12 — the override body's shape: the supervisor's id, a PIN of 4..8 digits (its VALUE is judged later, against the supervisor's
/// record) and a note of at most 500. It validates the BODY: the handler runs it after the device identity gate (403 before 400).
/// </summary>
public sealed class OverrideScanValidator : AbstractValidator<OverrideScanInput>
{
    public OverrideScanValidator() => RuleFor(x => x).Custom((body, context) =>
    {
        if (body.SupervisorUserId is null || body.SupervisorUserId == Guid.Empty) context.AddFailure("supervisorUserId is required.");
        if (!SupervisorPinRules.IsWellFormed(body.Pin)) context.AddFailure($"pin is required: {SupervisorPinRules.MinLength}-{SupervisorPinRules.MaxLength} digits.");
        if (body.Note?.Trim() is { Length: > ScanContextRules.MaxOverrideNoteLength }) context.AddFailure($"note must be at most {ScanContextRules.MaxOverrideNoteLength} characters.");
    });

    /// <summary>The first shape error of the body, or null.</summary>
    public static string? Error(OverrideScanInput body) => new OverrideScanValidator().Validate(body).Errors.FirstOrDefault()?.ErrorMessage;
}
