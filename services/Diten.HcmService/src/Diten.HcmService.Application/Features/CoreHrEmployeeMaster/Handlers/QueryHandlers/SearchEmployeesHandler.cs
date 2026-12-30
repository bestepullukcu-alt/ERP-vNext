using Diten.HcmService.Application.Common;
using Diten.HcmService.Application.Common.Models;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Queries;
using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Domain.Repositories;
using MediatR;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Handlers.QueryHandlers;

public sealed class SearchEmployeesHandler(
    ITenantContext tenantContext,
    IUserContext userContext,
    IEmployeeRepository repository,
    IDirectoryClient directory) : IRequestHandler<SearchEmployeesQuery, Response<EmployeeRegistrySearchResponse>>
{
    /// <summary>The sort names a request may carry; the units, positions and managers are not stored here and are not sorted.</summary>
    public static readonly IReadOnlyDictionary<string, EmployeeRegistryOrder> Orders =
        new Dictionary<string, EmployeeRegistryOrder>(StringComparer.Ordinal)
        {
            ["fullName"] = EmployeeRegistryOrder.FullName,
            ["employeeNumber"] = EmployeeRegistryOrder.EmployeeNumber,
            ["startDate"] = EmployeeRegistryOrder.StartDate,
            ["status"] = EmployeeRegistryOrder.Status
        };

    public static readonly IReadOnlyDictionary<string, EmployeeRegistryView> Views =
        new Dictionary<string, EmployeeRegistryView>(StringComparer.Ordinal)
        {
            ["all"] = EmployeeRegistryView.All,
            ["drafts"] = EmployeeRegistryView.MyDrafts,
            ["approval"] = EmployeeRegistryView.AwaitingMyApproval,
            ["startingSoon"] = EmployeeRegistryView.StartingSoon
        };

    public async Task<Response<EmployeeRegistrySearchResponse>> Handle(SearchEmployeesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (!EmployeeDraftHandlerHelpers.TryGetCaller(tenantContext, userContext, out var tenantId, out var userId))
        {
            return EmployeeDraftHandlerHelpers.MissingCaller<EmployeeRegistrySearchResponse>();
        }

        var page = await repository.SearchRegistryAsync(
            tenantId,
            new EmployeeRegistryCriteria(
                string.IsNullOrWhiteSpace(request.Search) ? null : request.Search.Trim(),
                request.Statuses,
                request.OrganizationUnitIds,
                string.IsNullOrEmpty(request.View) ? EmployeeRegistryView.All : Views[request.View],
                userId,
                request.Start,
                request.Length,
                string.IsNullOrEmpty(request.OrderBy) ? EmployeeRegistryOrder.FullName : Orders[request.OrderBy],
                request.OrderDir == "desc"),
            cancellationToken);

        // At most one read of each directory for the whole page, both at once: an outage is waited for once.
        var unitsRead = directory.ReadOrganizationUnitsAsync(cancellationToken);
        var positionsRead = directory.ReadPositionsAsync(cancellationToken);
        await Task.WhenAll(unitsRead, positionsRead);
        var units = await unitsRead;
        var positions = await positionsRead;
        var managers = await EmployeeManagerResolver.ResolveAsync(
            tenantId,
            page.Items.Select(row => new EmployeeManagerResolver.Subject(row.Id, row.PositionId, row.IsRequest ? null : row.Id)).ToArray(),
            positions,
            repository,
            cancellationToken);

        var rows = page.Items
            .Select(row => new EmployeeRegistryRowResponse(
                row.IsRequest ? EmployeeRegistryRowResponse.RequestKind : EmployeeRegistryRowResponse.EmployeeKind,
                row.Id,
                row.EmployeeNumber,
                row.FullName,
                EmployeeDirectoryNames.OfUnit(units, row.OrganizationUnitId),
                EmployeeDirectoryNames.OfPosition(positions, row.PositionId),
                managers[row.Id],
                row.StartDate,
                row.Status,
                EntityBase.CreateETag(row.Version),
                row.IsOwnDraft))
            .ToArray();

        return Response<EmployeeRegistrySearchResponse>.Success(new EmployeeRegistrySearchResponse(
            rows,
            page.Total,
            page.FilteredTotal,
            new DirectoryStates(units.State, positions.State)));
    }
}
