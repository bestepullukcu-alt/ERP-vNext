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

        // Refused, not left out: a list that ignores the filter would look like its answer.
        if (request.LegalEntityIds.Count > 0 && !request.CanReadLegalEntities)
        {
            return LegalEntitiesForbidden();
        }

        var page = await repository.SearchRegistryAsync(
            tenantId,
            new EmployeeRegistryCriteria(
                string.IsNullOrWhiteSpace(request.Search) ? null : request.Search.Trim(),
                request.Statuses,
                request.OrganizationUnitIds,
                request.LegalEntityIds,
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
        var companiesRead = request.CanReadLegalEntities
            ? directory.ReadLegalEntitiesAsync(cancellationToken)
            : Task.FromResult(DirectoryRead<LegalEntityEntry>.Failed(NamedValue.Forbidden));
        await Task.WhenAll(unitsRead, positionsRead, companiesRead);
        var units = await unitsRead;
        var positions = await positionsRead;
        var companies = await companiesRead;
        if (request.LegalEntityIds.Count > 0 && companies.State == NamedValue.Forbidden)
        {
            return LegalEntitiesForbidden();
        }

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
                EmployeeDirectoryNames.OfLegalEntity(companies, row.LegalEntityId),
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
            new DirectoryStates(units.State, positions.State),
            companies.State == NamedValue.Ok ? Choices(page.LegalEntityIds, companies) : null));
    }

    /// <summary>A company whose name is not there any more cannot be offered as a choice.</summary>
    private static LegalEntityChoice[] Choices(IReadOnlyList<Guid> ids, DirectoryRead<LegalEntityEntry> companies)
        => ids
            .Select(id => (Id: id, Company: EmployeeDirectoryNames.OfLegalEntity(companies, id)))
            .Where(item => item.Company.State == NamedValue.Ok)
            .Select(item => new LegalEntityChoice(item.Id, item.Company.Name!))
            .OrderBy(choice => choice.Name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(choice => choice.Id)
            .ToArray();

    private static Response<EmployeeRegistrySearchResponse> LegalEntitiesForbidden()
        => Response<EmployeeRegistrySearchResponse>.Fail("The company filter is not allowed.", 403);
}
