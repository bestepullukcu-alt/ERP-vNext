using Diten.HcmService.Application.Common.Serialization;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Validators;

/// <summary>No text of a request may hold a control character. Every text field of the request is looked at, so that a new one is covered.</summary>
internal static class FreeText
{
    public const string Message = "Text cannot hold control characters.";

    public static bool IsPlain(object request)
        => request.GetType().GetProperties().All(property => property.GetValue(request) switch
        {
            string text => IsPlain(text),
            PatchField<string> sent => IsPlain(sent.Value),
            _ => true
        });

    public static bool IsPlain(string? text) => text is null || !text.Any(char.IsControl);

    public const string NameMessage = "A name cannot hold characters that change the writing direction.";

    /// <summary>
    /// A name shown next to other text must not turn that text around. The zero width joiner and non-joiner (U+200C, U+200D)
    /// are part of how some names are written and stay allowed, so the format category as a whole is not refused.
    /// </summary>
    public static bool IsName(string? text) => text is null || !text.Any(IsDirectionControl);

    private static bool IsDirectionControl(char character)
        => character is '\u061C' or '\u200E' or '\u200F' or (>= '\u202A' and <= '\u202E') or (>= '\u2066' and <= '\u2069');
}
