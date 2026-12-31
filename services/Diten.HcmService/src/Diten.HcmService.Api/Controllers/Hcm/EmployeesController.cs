using Diten.HcmService.Api.Security;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Queries;
using Diten.HcmService.Infrastructure.Authorization;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diten.HcmService.Api.Controllers.Hcm;

[Authorize]
[ApiController]
[Route("api/v1/hcm/employees")]
public sealed class EmployeesController : CustomBaseController
{
    private const string SearchPermission = "mod0251.employee.search";
    private const string ViewPermission = "mod0251.employee.view";
    private const string SensitivePermission = "mod0251.employee.view_sensitive";
    private const string HistoryPermission = "mod0251.employee.view_status_history";
    private const string LegalEntityPermission = "mdm.legal-entities.read";
    private readonly IMediator _mediator;

    public EmployeesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [HasPermission(SearchPermission)]
    [EmptyListWithoutTenantWide]
    public async Task<IActionResult> Search(
        [FromQuery] string? search,
        [FromQuery] string[]? status,
        [FromQuery] Guid[]? organizationUnitId,
        [FromQuery] Guid[]? legalEntityId,
        [FromQuery] string? view,
        [FromQuery] int start = 0,
        [FromQuery] int length = 10,
        [FromQuery] string? orderBy = null,
        [FromQuery] string? orderDir = null,
        CancellationToken cancellationToken = default)
    {
        var response = await _mediator.Send(
            new SearchEmployeesQuery(
                search,
                status ?? [],
                organizationUnitId ?? [],
                legalEntityId ?? [],
                view,
                start,
                length,
                orderBy,
                orderDir,
                PermissionClaims.Has(User, LegalEntityPermission)),
            cancellationToken);

        return CreateActionResultInstance(response);
    }

    [HttpGet("{employeeId:guid}")]
    [HasPermission(ViewPermission)]
    public async Task<IActionResult> Get(Guid employeeId, CancellationToken cancellationToken = default)
    {
        var response = await _mediator.Send(
            new GetEmployeeQuery(employeeId, PermissionClaims.Has(User, SensitivePermission)),
            cancellationToken);
        return CreateActionResultInstance(response);
    }

    [HttpGet("{employeeId:guid}/history")]
    [HasPermission(HistoryPermission)]
    public async Task<IActionResult> History(
        Guid employeeId,
        [FromQuery] int start = 0,
        [FromQuery] int length = 20,
        CancellationToken cancellationToken = default)
    {
        var response = await _mediator.Send(
            new GetEmployeeHistoryQuery(employeeId, start, length, PermissionClaims.Has(User, SensitivePermission)),
            cancellationToken);
        return CreateActionResultInstance(response);
    }
}
