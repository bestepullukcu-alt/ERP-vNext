using Diten.InventoryService.Application.Common;
using Diten.InventoryService.Application.Features.Barcode.Services;
using Diten.InventoryService.Application.Features.LabelPrints.Commands;
using Diten.InventoryService.Application.Features.LabelPrints.Queries;
using Diten.InventoryService.Domain.Barcode.Enums;
using Diten.InventoryService.Domain.Barcode.Rules;
using FluentValidation;

namespace Diten.InventoryService.Application.Features.LabelPrints.Validators;

/// <summary>Shape failures of the preview and print forms are 400 <c>INVALID_REQUEST</c> with nothing written (pack §12).</summary>
internal static class LabelPrintShape
{
    public static void Fail<T>(ValidationContext<T> context, string message)
        => context.AddFailure(new FluentValidation.Results.ValidationFailure("request", message) { ErrorCode = InventoryErrorCodes.InvalidRequest });

    public static bool IsName<TEnum>(string? value) where TEnum : struct, Enum
        => Enum.TryParse<TEnum>(value, false, out var parsed) && Enum.IsDefined(parsed) && value == parsed.ToString();

    /// <summary>The members the preview and the print share: the kind, the template, 1..500 sources, the copies, the language.</summary>
    public static void Common<T>(string? labelType, Guid? templateId, IReadOnlyList<LabelSourceInput>? sources, int? copies, string? language,
        ValidationContext<T> context)
    {
        if (!IsName<LabelType>(labelType)) Fail(context, "labelType must be one of " + string.Join(", ", Enum.GetNames<LabelType>()) + ".");
        if (templateId is null || templateId == Guid.Empty) Fail(context, "templateId is required.");
        if (sources is null || sources.Count is 0 or > LabelRules.MaxSources)
            Fail(context, $"sources must hold 1-{LabelRules.MaxSources} rows.");
        else
        {
            if (sources.Any(s => s is null || s.LocationId is null || s.LocationId == Guid.Empty)) Fail(context, "every source needs a locationId.");
            if (sources.Any(s => s is not null && s.Scope is not null && !IsName<LabelSourceScope>(s.Scope)))
                Fail(context, "scope must be one of " + string.Join(", ", Enum.GetNames<LabelSourceScope>()) + ".");
        }

        if (copies is { } c && !LabelRules.IsCopies(c)) Fail(context, $"copies must be {LabelRules.MinCopies}-{LabelRules.MaxCopies}.");
        if (language is not null && !BarcodeText.Languages.Contains(language, StringComparer.Ordinal))
            Fail(context, "language must be one of " + string.Join(", ", BarcodeText.Languages) + ".");
    }
}

/// <summary>Pack §12 — the preview form's shape.</summary>
public sealed class PreviewLabelValidator : AbstractValidator<PreviewLabelQuery>
{
    public PreviewLabelValidator() => RuleFor(x => x.Preview).Custom((p, context) =>
        LabelPrintShape.Common(p.LabelType, p.TemplateId, p.Sources, p.Copies, p.Language, context));
}

/// <summary>
/// Pack §8.9, §12 — the print form's shape. A reprint names the earlier job (400 without it); <c>Other</c> needs a note of 10..500 (400); a
/// reason that is not on the list is 400. A reprint WITHOUT a reason is not a shape failure: it is 422 <c>LABEL_REPRINT_REASON_REQUIRED</c>
/// (AC-50), answered by the handler after the idempotency lookup. A first print carries no reprint member.
/// </summary>
public sealed class CreateLabelPrintJobValidator : AbstractValidator<CreateLabelPrintJobCommand>
{
    public CreateLabelPrintJobValidator() => RuleFor(x => x.Print).Custom((p, context) =>
    {
        LabelPrintShape.Common(p.LabelType, p.TemplateId, p.Sources, p.Copies, p.Language, context);
        if (p.IsReprint == true)
        {
            if (p.ReprintOfJobId is null || p.ReprintOfJobId == Guid.Empty) LabelPrintShape.Fail(context, "a reprint needs reprintOfJobId.");
            if (p.ReprintReasonCode is null) return;
            if (!LabelPrintShape.IsName<LabelReprintReason>(p.ReprintReasonCode))
                LabelPrintShape.Fail(context, "reprintReasonCode must be one of " + string.Join(", ", Enum.GetNames<LabelReprintReason>()) + ".");
            else if (!LabelRules.ReprintNote(Enum.Parse<LabelReprintReason>(p.ReprintReasonCode), p.ReprintNote, out _))
                LabelPrintShape.Fail(context, $"reprintNote must be {LabelRules.MinReprintNoteLength}-{LabelRules.MaxReprintNoteLength} characters for Other and at most {LabelRules.MaxReprintNoteLength} otherwise.");
        }
        else if (p.ReprintOfJobId is not null || p.ReprintReasonCode is not null || p.ReprintNote is not null)
        {
            LabelPrintShape.Fail(context, "reprintOfJobId, reprintReasonCode and reprintNote belong to a reprint (isReprint = true).");
        }
    });
}
