using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Domain.Repositories;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster;

/// <summary>
/// The draft as its owner gets it, with what a "same person" decision locks. One exception to "the owner reads everything":
/// a date of birth that is not known to be the owner's own is not returned to a caller without the permission for sensitive
/// values; the answer only says that the record has one. Where the date came from is itself never told.
/// </summary>
public sealed class DraftResponseReader(IEmployeeRepository employees)
{
    public async Task<EmployeeDraftResponse> ReadAsync(EmployeeDraftSession draft, bool canViewSensitive, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(draft);
        var response = EmployeeDraftMapper.ToDraftResponse(draft) with { SimilarPersonDecision = draft.SimilarPersonDecision?.ToString() };
        var samePerson = draft.SimilarPersonDecision == SimilarPersonDecision.SamePerson;
        // A date is locked when it is the record's. A record without one leaves the owner's own date open.
        var locked = samePerson && draft.DateOfBirth is not null && draft.LinkedEmployeeId is { } linked
                     && await HasBirthDateAsync(draft.TenantId, linked, cancellationToken);
        var hidden = HidesDateOfBirth(draft, canViewSensitive);
        return response with
        {
            NameLocked = samePerson,
            DateOfBirthLocked = locked,
            DateOfBirthOnRecord = hidden,
            DateOfBirth = hidden ? null : response.DateOfBirth
        };
    }

    /// <summary>Whatever the draft is linked to now: only a date its owner wrote is shown without the permission.</summary>
    public static bool HidesDateOfBirth(EmployeeDraftSession draft, bool canViewSensitive)
    {
        ArgumentNullException.ThrowIfNull(draft);
        return !canViewSensitive && draft.DateOfBirth is not null && draft.DateOfBirthSource != DraftValueSource.User;
    }

    /// <summary>A digest without its text means a date that was lost: it is still the record's, so the lock stays.</summary>
    private async Task<bool> HasBirthDateAsync(Guid tenantId, Guid employeeId, CancellationToken cancellationToken)
        => (await employees.GetDetailAsync(tenantId, employeeId, cancellationToken))?.Employee.Protected
            is { DateOfBirth: not null } or { DateOfBirthDigest: not null };
}
