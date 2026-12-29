using Diten.HcmService.Application.Common.Audit;
using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Domain.Repositories;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster;

/// <summary>
/// The draft as its owner gets it, with what a "same person" decision locks. One exception to "the owner reads everything":
/// a date of birth that was copied from an employee record, and that the owner never wrote, is not returned to a caller
/// without the permission for sensitive values; the answer only says that the record has one.
/// </summary>
public sealed class DraftResponseReader(IEmployeeChangeHistoryRepository history, IEmployeeRepository employees)
{
    /// <param name="changesNow">What this request changes, when its history row is not committed yet.</param>
    public async Task<EmployeeDraftResponse> ReadAsync(
        EmployeeDraftSession draft,
        bool canViewSensitive,
        CancellationToken cancellationToken,
        IReadOnlyList<EmployeeFieldChange>? changesNow = null)
    {
        ArgumentNullException.ThrowIfNull(draft);
        var response = EmployeeDraftMapper.ToDraftResponse(draft) with { SimilarPersonDecision = draft.SimilarPersonDecision?.ToString() };
        var samePerson = draft.SimilarPersonDecision == SimilarPersonDecision.SamePerson;
        // A date is locked when it is the record's. A record without one leaves the owner's own date open.
        var locked = samePerson && draft.DateOfBirth is not null && draft.LinkedEmployeeId is { } linked
                     && await HasBirthDateAsync(draft.TenantId, linked, cancellationToken);
        // Hidden because it was copied, whatever the draft is linked to now.
        var hidden = !canViewSensitive && draft.DateOfBirth is not null
                     && (changesNow?.Any(IsBirthDate) == true || await IsCopiedAsync(draft, cancellationToken));
        return response with
        {
            NameLocked = samePerson,
            DateOfBirthLocked = locked,
            DateOfBirthOnRecord = hidden,
            DateOfBirth = hidden ? null : response.DateOfBirth
        };
    }

    /// <summary>Whether the date of birth was last written by a decision, not by the owner.</summary>
    public async Task<bool> IsCopiedAsync(EmployeeDraftSession draft, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(draft);
        var rows = await history.ListByDraftSessionAsync(draft.TenantId, draft.Id, cancellationToken);
        var last = rows.Where(row => row.Changes.Any(IsBirthDate)).MaxBy(row => row.Version);
        return last?.EventCode == HcmAuditEventNames.DraftSimilarPersonDecided;
    }

    /// <summary>A digest without its text means a date that was lost: it is still the record's, so the lock stays.</summary>
    private async Task<bool> HasBirthDateAsync(Guid tenantId, Guid employeeId, CancellationToken cancellationToken)
        => (await employees.GetDetailAsync(tenantId, employeeId, cancellationToken))?.Employee.Protected
            is { DateOfBirth: not null } or { DateOfBirthDigest: not null };

    private static bool IsBirthDate(EmployeeFieldChange change) => change.Field == EmployeeSensitiveFieldNames.DateOfBirth;
}
