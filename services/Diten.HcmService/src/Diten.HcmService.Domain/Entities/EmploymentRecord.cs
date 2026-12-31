namespace Diten.HcmService.Domain.Entities;

public sealed class EmploymentRecord : EntityBase
{
    public Guid EmployeeId { get; set; }
    public Guid? DraftSessionId { get; set; }
    public Guid LegalEntityId { get; set; }
    public Guid OrganizationUnitId { get; set; }
    public Guid PositionId { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public DateOnly? FirstHireDate { get; set; }
    public string? WorkerType { get; set; }
    public string ContractType { get; set; } = string.Empty;
    public DateOnly? ContractEndDate { get; set; }
    public string? WorkMode { get; set; }
    public string? ProbationStatus { get; set; }
    public DateOnly? ProbationEndDate { get; set; }
    public string EmploymentStatus { get; set; } = string.Empty;
    public DateTimeOffset? ActivatedAtUtc { get; set; }

    /// <summary>True while the employment is pending or active; the one-per-employee and one-per-position rules stand on it.</summary>
    public bool IsOpen { get; set; }

    public string? TerminationReasonCategory { get; set; }
    public string? RehireEligibility { get; set; }
    public string SourceCreationMethod { get; set; } = "manual_entry";
    public string ApprovalStatus { get; set; } = "draft";

    /// <summary>Sets the state and the open mark together.</summary>
    public void ChangeStatus(string status)
    {
        EmploymentStatus = status;
        IsOpen = EmploymentStatuses.IsOpen(status);
    }
}
