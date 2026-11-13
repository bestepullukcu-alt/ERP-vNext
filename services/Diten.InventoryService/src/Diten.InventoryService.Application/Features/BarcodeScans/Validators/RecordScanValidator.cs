using System.Globalization;
using Diten.InventoryService.Domain.Barcode.Enums;
using Diten.InventoryService.Domain.Barcode.Rules;
using FluentValidation;

namespace Diten.InventoryService.Application.Features.BarcodeScans.Validators;

/// <summary>
/// Pack §12 — the scan body's shape (400 <c>INVALID_REQUEST</c>, nothing written): the warehouse, the source / context / step enums, a step
/// that belongs to the context, the raw value's characters, the work reference and the session outside a Query (and neither inside one), the
/// manual-entry reason (S-10) and the client time. It validates the BODY, not the command: the handler runs it after the device identity
/// gate (403 before 400), so it is not a pipeline validator of the command.
/// </summary>
public sealed class RecordScanValidator : AbstractValidator<RecordScanInput>
{
    public RecordScanValidator() => RuleFor(x => x).Custom((scan, context) =>
    {
        if (scan.WarehouseId is null || scan.WarehouseId == Guid.Empty) context.AddFailure("warehouseId is required.");
        if (!IsName<ScanSource>(scan.Source, out var source)) context.AddFailure("source must be one of " + string.Join(", ", Enum.GetNames<ScanSource>()) + ".");
        if (!ScanContextRules.IsRawValue(scan.RawValue))
            context.AddFailure($"rawValue is required: 1-{ScanContextRules.MaxRawValueLength} printable characters (the GS separator is allowed).");

        var hasKind = IsName<ScanContextKind>(scan.ContextKind, out var kind);
        var hasStep = IsName<ScanStep>(scan.Step, out var step);
        if (!hasKind) context.AddFailure("context.kind must be one of " + string.Join(", ", Enum.GetNames<ScanContextKind>()) + ".");
        if (!hasStep) context.AddFailure("context.step must be one of " + string.Join(", ", Enum.GetNames<ScanStep>()) + ".");
        if (hasKind && hasStep && !ScanContextRules.IsStepOf(kind, step)) context.AddFailure($"context.step {step} is not a step of {kind}.");

        if (hasKind && ScanContextRules.NeedsWork(kind))
        {
            if (scan.SessionId is null || scan.SessionId == Guid.Empty) context.AddFailure("sessionId is required outside a Query.");
            if (scan.RefId is null || scan.RefId == Guid.Empty) context.AddFailure("context.refId is required outside a Query.");
            if (scan.LineRef is { } line && (line.Trim().Length is < 1 or > ScanContextRules.MaxLineRefLength))
                context.AddFailure($"context.lineRef must be 1-{ScanContextRules.MaxLineRefLength} characters.");
        }
        else if (hasKind && (scan.SessionId is not null || scan.RefId is not null || scan.LineRef is not null))
        {
            context.AddFailure("sessionId, context.refId and context.lineRef are not members of a Query scan.");
        }

        var manualSource = source == ScanSource.Manual && scan.Source is not null;
        if (manualSource)
        {
            // S-10: a typed-in value needs its reason; Other needs an explanation
            if (!scan.HasManual || !IsName<ManualReasonCode>(scan.ManualReasonCode, out var reason))
                context.AddFailure("manual.reasonCode is required when source is Manual: one of " + string.Join(", ", Enum.GetNames<ManualReasonCode>()) + ".");
            else if (!ScanContextRules.IsManualNote(reason, scan.ManualNote))
                context.AddFailure($"manual.note is required for Other ({ScanContextRules.MinManualNoteLength}-{ScanContextRules.MaxManualNoteLength} characters) and is at most {ScanContextRules.MaxManualNoteLength}.");
        }
        else if (scan.HasManual)
        {
            context.AddFailure("manual is a member only when source is Manual.");
        }

        if (scan.CapturedAt is not null && CapturedAt(scan.CapturedAt) is null) context.AddFailure("capturedAt must be an ISO-8601 UTC date-time.");
    });

    private static bool IsName<TEnum>(string? value, out TEnum parsed) where TEnum : struct, Enum
        => Enum.TryParse(value, false, out parsed) && Enum.IsDefined(parsed) && value == parsed.ToString();

    /// <summary>The client time as a UTC instant, or null when it is not an ISO-8601 UTC value.</summary>
    public static DateTimeOffset? CapturedAt(string? value)
        => value is not null && value.EndsWith('Z') && DateTimeOffset.TryParse(value, CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var at)
            ? at
            : null;

    /// <summary>The first shape error of the body, or null.</summary>
    public static string? Error(RecordScanInput body) => new RecordScanValidator().Validate(body).Errors.FirstOrDefault()?.ErrorMessage;
}
