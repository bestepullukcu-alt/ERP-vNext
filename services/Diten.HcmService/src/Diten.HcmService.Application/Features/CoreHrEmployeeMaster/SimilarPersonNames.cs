using System.Text;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster;

/// <summary>
/// The one comparison of two names: trimmed, inner spaces as one, and neither letter case nor the Turkish letters count
/// (ı, İ, I and i are one letter, so are ş and s, ğ and g, ü and u, ö and o, ç and c).
/// </summary>
internal static class SimilarPersonNames
{
    public static string Key(params string?[] parts)
    {
        var text = string.Join(' ', parts.Where(part => !string.IsNullOrWhiteSpace(part)).Select(part => part!)).Normalize(NormalizationForm.FormC);
        var key = new StringBuilder(text.Length);
        var space = false;
        foreach (var character in text)
        {
            if (char.IsWhiteSpace(character))
            {
                space = key.Length > 0;
                continue;
            }

            if (space)
            {
                key.Append(' ');
                space = false;
            }

            key.Append(Fold(character));
        }

        return key.ToString();
    }

    private static char Fold(char character)
        => character switch
        {
            'ı' or 'İ' or 'I' or 'i' => 'i',
            'ş' or 'Ş' => 's',
            'ğ' or 'Ğ' => 'g',
            'ü' or 'Ü' => 'u',
            'ö' or 'Ö' => 'o',
            'ç' or 'Ç' => 'c',
            _ => char.ToLowerInvariant(character)
        };
}
