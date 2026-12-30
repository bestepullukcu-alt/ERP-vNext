using Diten.HcmService.Application.Common.Models;
using MediatR;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Queries;

public sealed record SearchEmployeesQuery(
    string? Search,
    IReadOnlyList<string> Statuses,
    IReadOnlyList<Guid> OrganizationUnitIds,
    IReadOnlyList<Guid> LegalEntityIds,
    string? View,
    int Start,
    int Length,
    string? OrderBy,
    string? OrderDir,
    bool CanReadLegalEntities) : IRequest<Response<EmployeeRegistrySearchResponse>>;
