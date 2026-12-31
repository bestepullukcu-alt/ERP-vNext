using Diten.HcmService.Application.Common;
using Diten.HcmService.Application.Common.Models;
using Diten.HcmService.Application.Common.Protection;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Queries;
using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Domain.Repositories;
using MediatR;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Handlers.QueryHandlers;

public sealed class GetEmployeeHandler(
    ITenantContext tenantContext,
    IEmployeeRepository repository,
    IDirectoryClient directory,
    IEmployeeFieldProtector protector) : IRequestHandler<GetEmployeeQuery, Response<EmployeeDetailResponse>>
{
    public async Task<Response<EmployeeDetailResponse>> Handle(GetEmployeeQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (!EmployeeDraftHandlerHelpers.TryGetTenantId(tenantContext, out var tenantId))
        {
            return EmployeeDraftHandlerHelpers.MissingTenant<EmployeeDetailResponse>();
        }

        var detail = await repository.GetDetailAsync(tenantId, request.EmployeeId, cancellationToken);
        if (detail is null)
        {
            return Response<EmployeeDetailResponse>.Fail(EmployeeNotFound, 404);
        }

        var employee = detail.Employee;

        // The values are opened before anything else is read, so that a value that does not open ends the request; and
        // they are opened only for someone who may see them.
        EmployeeSensitiveResponse? sensitive = null;
        if (request.CanViewSensitive)
        {
            var values = protector.Open(EmployeeProtectedRecord.Employee(tenantId, employee.Id), employee.Protected);
            sensitive = new EmployeeSensitiveResponse(values.DateOfBirth, values.PersonalEmail, values.MobilePhone);
        }

        var employment = CurrentOrLatest(detail.EmploymentRecords);
        // All at once: an outage is waited for once.
        var unitsRead = directory.ReadOrganizationUnitsAsync(cancellationToken);
        var positionsRead = directory.ReadPositionsAsync(cancellationToken);
        var legalEntityRead = employment is null || employment.LegalEntityId == Guid.Empty
            ? Task.FromResult(new NamedValue(NamedValue.None))
            : directory.ReadLegalEntityNameAsync(employment.LegalEntityId, cancellationToken);
        await Task.WhenAll(unitsRead, positionsRead, legalEntityRead);
        var units = await unitsRead;
        var positions = await positionsRead;
        var legalEntity = await legalEntityRead;
        var managers = await EmployeeManagerResolver.ResolveAsync(
            tenantId,
            [new EmployeeManagerResolver.Subject(employee.Id, employment?.PositionId, employee.Id)],
            positions,
            repository,
            cancellationToken);

        return Response<EmployeeDetailResponse>.Success(new EmployeeDetailResponse(
            employee.EmployeeNumber,
            FullName(employee),
            employee.LegalFirstName,
            employee.LegalMiddleName,
            employee.LegalLastName,
            EmployeeStates.OfEmployment(employment?.EmploymentStatus),
            employment?.StartDate,
            Text(employment?.WorkerType),
            legalEntity,
            EmployeeDirectoryNames.OfUnit(units, employment?.OrganizationUnitId),
            EmployeeDirectoryNames.OfPosition(positions, employment?.PositionId),
            managers[employee.Id],
            employee.WorkEmail,
            Text(employment?.ContractType),
            employment?.ContractEndDate,
            Text(employment?.WorkMode),
            employment?.ProbationEndDate,
            employment?.FirstHireDate,
            SensitiveHidden: !request.CanViewSensitive,
            sensitive));
    }

    internal const string EmployeeNotFound = "Employee not found.";

    /// <summary>The current employment; without one, the one that started last.</summary>
    internal static EmploymentRecord? CurrentOrLatest(IReadOnlyList<EmploymentRecord> records)
        => records
            .OrderByDescending(record => EmploymentStatuses.IsCurrentlyOpen(record.IsOpen, record.EmploymentStatus))
            .ThenByDescending(record => record.StartDate)
            .ThenByDescending(record => record.Id)
            .FirstOrDefault();

    private static string FullName(Employee employee)
        => string.Join(
            ' ',
            new[] { employee.LegalFirstName, employee.LegalMiddleName, employee.LegalLastName }
                .Where(value => !string.IsNullOrWhiteSpace(value))
                .Select(value => value!.Trim()));

    private static string? Text(string? value) => string.IsNullOrWhiteSpace(value) ? null : value;
}
