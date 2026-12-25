namespace Diten.HcmService.Application.Common.Models;

/// <summary>Fixed codes in the errors of an answer.</summary>
public static class HcmResponseCodes
{
    /// <summary>The record changed since the caller read it, or is being changed right now.</summary>
    public const string Conflict = "HCM_CONFLICT";

    /// <summary>Submitting a draft is not open in this version.</summary>
    public const string SubmitNotEnabled = "mod0251_lifecycle_activation_not_enabled";
}
