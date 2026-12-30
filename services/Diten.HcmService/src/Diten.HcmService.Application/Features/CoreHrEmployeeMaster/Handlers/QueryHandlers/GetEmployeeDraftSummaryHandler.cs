using Diten.HcmService.Application.Common;
using Diten.HcmService.Application.Common.Models;
using Diten.HcmService.Application.Common.Protection;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Queries;
using Diten.HcmService.Domain.Repositories;
using MediatR;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Handlers.QueryHandlers;

/// <summary>What someone who is not the owner may read of a request. It is the same for a draft, a pending and a cancelled one.</summary>
public sealed class GetEmployeeDraftSummaryHandler(
    ITenantContext tenantContext,
    IEmployeeDraftSessionRepository drafts,
    IEmployeeRepository employees,
    IDirectoryClient directory,
    IUserNameClient userNames,
    IEmployeeFieldProtector protector) : IRequestHandler<GetEmployeeDraftSummaryQuery, Response<EmployeeDraftSummaryResponse>>
{
    public async Task<Response<EmployeeDraftSummaryResponse>> Handle(GetEmployeeDraftSummaryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (!EmployeeDraftHandlerHelpers.TryGetTenantId(tenantContext, out var tenantId))
        {
            return EmployeeDraftHandlerHelpers.MissingTenant<EmployeeDraftSummaryResponse>();
        }

        // A request written before requests had an owner is nobody's.
        var draft = await drafts.GetByIdAsync(tenantId, request.DraftSessionId, cancellationToken);
        if (draft is null || draft.OwnerUserId == Guid.Empty)
        {
            return EmployeeDraftHandlerHelpers.DraftNotFound<EmployeeDraftSummaryResponse>();
        }

        EmployeeSensitiveResponse? sensitive = null;
        if (request.CanViewSensitive)
        {
            EmployeeDraftHandlerHelpers.Reveal(draft, protector);
            sensitive = new EmployeeSensitiveResponse(draft.DateOfBirth, draft.PersonalEmail, draft.MobilePhone);
        }

        var similarPerson = await SeenRecordReader.ReadAsync(draft, employees, drafts, cancellationToken);

        // All at once: an outage is waited for once.
        var unitsRead = directory.ReadOrganizationUnitsAsync(cancellationToken);
        var positionsRead = directory.ReadPositionsAsync(cancellationToken);
        var legalEntityRead = draft.LegalEntityId is { } legalEntityId && legalEntityId != Guid.Empty
            ? directory.ReadLegalEntityNameAsync(legalEntityId, cancellationToken)
            : Task.FromResult(new NamedValue(NamedValue.None));
        var namesRead = userNames.ResolveAsync([draft.OwnerUserId], cancellationToken);
        await Task.WhenAll(unitsRead, positionsRead, legalEntityRead, namesRead);
        var units = await unitsRead;
        var positions = await positionsRead;
        var legalEntity = await legalEntityRead;
        var managers = await EmployeeManagerResolver.ResolveAsync(
            tenantId,
            [new EmployeeManagerResolver.Subject(draft.Id, draft.PositionId, null)],
            positions,
            employees,
            cancellationToken);
        var names = await namesRead;

        return Response<EmployeeDraftSummaryResponse>.Success(new EmployeeDraftSummaryResponse(
            string.Join(
                ' ',
                new[] { draft.LegalFirstName, draft.LegalMiddleName, draft.LegalLastName }
                    .Where(value => !string.IsNullOrWhiteSpace(value))
                    .Select(value => value!.Trim())),
            draft.RequestStatus.ToString(),
            names.TryGetValue(draft.OwnerUserId, out var owner) ? NamedValue.Of(owner) : new NamedValue(NamedValue.Unavailable),
            legalEntity,
            EmployeeDirectoryNames.OfUnit(units, draft.OrganizationUnitId),
            EmployeeDirectoryNames.OfPosition(positions, draft.PositionId),
            managers[draft.Id],
            draft.PlannedStartDate,
            draft.WorkerType,
            draft.ContractType,
            draft.ContractEndDate,
            draft.WorkMode,
            draft.WorkEmail,
            draft.SubmittedAtUtc,
            similarPerson,
            draft.ETag,
            SensitiveHidden: !request.CanViewSensitive,
            sensitive));
    }
}
