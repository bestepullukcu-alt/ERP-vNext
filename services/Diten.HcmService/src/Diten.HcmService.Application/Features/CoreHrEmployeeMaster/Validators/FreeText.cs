using System.Globalization;
using System.Text;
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

    /// <summary>
    /// Letters of any script, spaces, full stops, hyphens and the two apostrophes, with at least one letter. A mark that belongs
    /// to a letter (an accent, a vowel sign) and the two joiners count with the letter they follow, never alone.
    /// </summary>
    public static bool HasNameForm(string text)
    {
        var (letters, afterLetter) = (0, false);
        foreach (var rune in text.EnumerateRunes())
        {
            if (Rune.IsLetter(rune))
            {
                letters++;
                afterLetter = true;
            }
            else if (rune.Value is ' ' or '.' or '-' or '\'' or '\u2019')
            {
                afterLetter = false;
            }
            else if (!afterLetter || !BelongsToALetter(rune))
            {
                return false;
            }
        }

        return letters > 0;
    }

    private static bool BelongsToALetter(Rune rune)
        => rune.Value is '\u200C' or '\u200D'
           || Rune.GetUnicodeCategory(rune) is UnicodeCategory.NonSpacingMark or UnicodeCategory.SpacingCombiningMark;

    private static bool IsDirectionControl(char character)
        => character is '\u061C' or '\u200E' or '\u200F' or (>= '\u202A' and <= '\u202E') or (>= '\u2066' and <= '\u2069');
}
