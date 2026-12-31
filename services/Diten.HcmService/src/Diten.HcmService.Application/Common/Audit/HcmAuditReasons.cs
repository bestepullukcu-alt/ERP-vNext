namespace Diten.HcmService.Application.Common.Audit;

/// <summary>Why a command was refused, as the audit record says it.</summary>
public static class HcmAuditReasons
{
    /// <summary>Not allowed, or not there: the caller gets the same answer for both, so the record does not tell them apart either.</summary>
    public const string AccessRefused = "HCM_ACCESS_REFUSED";

    public const string Conflict = "HCM_CONFLICT";
    public const string DependencyUnavailable = "HCM_DEPENDENCY_UNAVAILABLE";
    public const string ProtectedFieldUnreadable = "HCM_PROTECTED_FIELD_UNREADABLE";
    public const string SubmitNotEnabled = "HCM_SUBMIT_NOT_ENABLED";
    public const string Unexpected = "HCM_UNEXPECTED";
}
