namespace Diten.HcmService.Domain.Entities;

public enum EmployeeDraftRequestStatus
{
    Draft,
    Submitting,
    PendingApproval,
    Withdrawing,
    Approved,
    Cancelled
}
