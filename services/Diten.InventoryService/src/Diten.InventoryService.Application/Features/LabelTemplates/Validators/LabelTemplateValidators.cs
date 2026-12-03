using Diten.InventoryService.Application.Common;
using Diten.InventoryService.Application.Features.LabelTemplates.Commands;
using Diten.InventoryService.Domain.Barcode.Enums;
using Diten.InventoryService.Domain.Barcode.Rules;
using FluentValidation;

namespace Diten.InventoryService.Application.Features.LabelTemplates.Validators;

/// <summary>Shape failures of the template forms are 400 <c>INVALID_REQUEST</c> with nothing written (pack §12).</summary>
internal static class LabelTemplateShape
{
    public static void Fail<T>(ValidationContext<T> context, string message)
        => context.AddFailure(new FluentValidation.Results.ValidationFailure("request", message) { ErrorCode = InventoryErrorCodes.InvalidRequest });

    /// <summary>An exact enum name (no number, no other casing).</summary>
    public static bool IsName<TEnum>(string? value) where TEnum : struct, Enum
        => Enum.TryParse<TEnum>(value, false, out var parsed) && Enum.IsDefined(parsed) && value == parsed.ToString();

    public static void Members<T>(string? name, string? size, string? note, ValidationContext<T> context)
    {
        if (LabelRules.Name(name) is null) Fail(context, $"name must be {LabelRules.MinNameLength}-{LabelRules.MaxNameLength} characters.");
        if (LabelRules.Size(size) is null) Fail(context, "size must be one of " + string.Join(", ", LabelRules.Sizes.Select(s => s.Name)) + ".");
        if (!LabelRules.Note(note, out _)) Fail(context, $"note must be at most {LabelRules.MaxNoteLength} characters.");
    }
}

/// <summary>Pack §12 — the creation form: name 2..80, the kind, a fixed size, 1..8 distinct fields of the kind, the note.</summary>
public sealed class CreateLabelTemplateValidator : AbstractValidator<CreateLabelTemplateCommand>
{
    public CreateLabelTemplateValidator() => RuleFor(x => x.Template).Custom((template, context) =>
    {
        LabelTemplateShape.Members(template.Name, template.Size, template.Note, context);
        if (!LabelTemplateShape.IsName<LabelType>(template.LabelType))
        {
            LabelTemplateShape.Fail(context, "labelType must be one of " + string.Join(", ", Enum.GetNames<LabelType>()) + ".");
            return;
        }

        if (LabelRules.FieldsProblem(Enum.Parse<LabelType>(template.LabelType!), template.HumanReadableFields) is { } problem)
            LabelTemplateShape.Fail(context, problem);
    });
}

/// <summary>
/// Pack §12 — the editable members' shape: name, size, note. The fields are checked against the STORED kind in the handler (the kind is
/// not in the body), so a field of another kind is also a 400 there.
/// </summary>
public sealed class UpdateLabelTemplateValidator : AbstractValidator<UpdateLabelTemplateCommand>
{
    public UpdateLabelTemplateValidator() => RuleFor(x => x.Template).Custom((template, context) =>
    {
        LabelTemplateShape.Members(template.Name, template.Size, template.Note, context);
        if (template.HumanReadableFields is null || template.HumanReadableFields.Count is < LabelRules.MinFields or > LabelRules.MaxFields)
            LabelTemplateShape.Fail(context, $"humanReadableFields must hold {LabelRules.MinFields}-{LabelRules.MaxFields} fields.");
    });
}
