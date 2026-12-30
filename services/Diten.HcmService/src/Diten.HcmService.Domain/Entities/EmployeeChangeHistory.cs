namespace Diten.HcmService.Domain.Entities;

/// <summary>
/// One applied change of a request or an employee, with the old and the new value. Only added, never changed and never
/// deleted. The values of the sensitive fields are encrypted here too, each bound to this row.
/// </summary>
public sealed class EmployeeChangeHistory : EntityBase
{
    public Guid? DraftSessionId { get; set; }
    public Guid? EmployeeId { get; set; }
    public string EventCode { get; set; } = string.Empty;
    public DateTimeOffset OccurredAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public Guid? ActorUserId { get; set; }
    public List<EmployeeFieldChange> Changes { get; set; } = [];
    public string? ReasonText { get; set; }
    public string? ReasonCode { get; set; }
    public Guid? WorkflowInstanceId { get; set; }

    /// <summary>The key version of the encrypted values; empty when the row holds none.</summary>
    public string? EncryptionKeyVersion { get; set; }
}
