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
}
