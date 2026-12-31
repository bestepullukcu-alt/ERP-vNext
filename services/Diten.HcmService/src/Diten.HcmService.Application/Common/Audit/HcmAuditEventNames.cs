namespace Diten.HcmService.Application.Common.Audit;

/// <summary>What happened, by the one name the change history and the central audit record share.</summary>
public static class HcmAuditEventNames
{
    public const string DraftCreated = "hcm.employee-draft.created";
    public const string DraftUpdated = "hcm.employee-draft.updated";
    public const string DraftSubmissionRequested = "hcm.employee-draft.submission-requested";
    public const string DraftSimilarPersonDecided = "hcm.employee-draft.similar-person-decided";
    public const string DraftCancelled = "hcm.employee-draft.cancelled";
    public const string ProtectionRenewed = "hcm.employee.protection-renewed";
}
