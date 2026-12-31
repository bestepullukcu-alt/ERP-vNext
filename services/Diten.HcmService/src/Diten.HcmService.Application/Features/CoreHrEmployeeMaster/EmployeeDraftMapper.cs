using Diten.HcmService.Domain.Entities;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster;

internal static class EmployeeDraftMapper
{
    public static EmployeeDraftCreateResponse ToCreateResponse(EmployeeDraftSession draftSession)
        => new(
            draftSession.Id,
            draftSession.RequestStatus.ToString(),
            draftSession.Version,
            draftSession.ETag,
            draftSession.CreatedAt);

    public static EmployeeDraftResponse ToDraftResponse(EmployeeDraftSession draftSession)
        => new(
            draftSession.Id,
            draftSession.RequestStatus.ToString(),
            draftSession.LegalEntityId,
            draftSession.PlannedStartDate,
            draftSession.WorkerType,
            draftSession.LegalFirstName,
            draftSession.LegalMiddleName,
            draftSession.LegalLastName,
            draftSession.DateOfBirth,
            draftSession.WorkEmail,
            draftSession.OrganizationUnitId,
            draftSession.PositionId,
            draftSession.ContractType,
            draftSession.ContractEndDate,
            draftSession.WorkMode,
            draftSession.ProbationEndDate,
            draftSession.FirstHireDate,
            draftSession.PersonalEmail,
            draftSession.MobilePhone,
            draftSession.Version,
            draftSession.ETag,
            draftSession.CreatedAt,
            draftSession.UpdatedAt);
}
