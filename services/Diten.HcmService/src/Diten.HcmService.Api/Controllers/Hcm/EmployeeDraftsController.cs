using Diten.HcmService.Application.Features.CoreHrEmployeeMaster;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Commands;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Queries;
using Diten.HcmService.Infrastructure.Authorization;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diten.HcmService.Api.Controllers.Hcm;

[Authorize]
[ApiController]
[Route("api/v1/hcm/employees/drafts")]
public sealed class EmployeeDraftsController : CustomBaseController
{
    private const string DraftPermission = "mod0251.employee.create_draft";
    private const string SubmitPermission = "mod0251.employee.submit";
    private const string ViewPermission = "mod0251.employee.view";
    private const string SensitivePermission = "mod0251.employee.view_sensitive";
    private const string HistoryPermission = "mod0251.employee.view_status_history";
    private readonly IMediator _mediator;

    public EmployeeDraftsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    [HasPermission(DraftPermission)]
    public async Task<IActionResult> Create([FromBody] EmployeeDraftCreateRequest request, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(new CreateEmployeeDraftCommand(request), cancellationToken);
        return CreateActionResultInstance(response);
    }

    [HttpPatch("{draftSessionId:guid}")]
    [HasPermission(DraftPermission)]
    public async Task<IActionResult> Patch(
        Guid draftSessionId,
        [FromHeader(Name = "If-Match")] string? ifMatch,
        [FromBody] EmployeeDraftPatchRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(new PatchEmployeeDraftCommand(draftSessionId, ifMatch, request), cancellationToken);
        return CreateActionResultInstance(response);
    }

    [HttpGet("{draftSessionId:guid}")]
    [HasPermission(DraftPermission)]
    public async Task<IActionResult> Get(Guid draftSessionId, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(new GetEmployeeDraftQuery(draftSessionId), cancellationToken);
        return CreateActionResultInstance(response);
    }

    [HttpPost("{draftSessionId:guid}/submit")]
    [HasPermission(SubmitPermission)]
    public async Task<IActionResult> Submit(
        Guid draftSessionId,
        [FromHeader(Name = "If-Match")] string? ifMatch,
        [FromBody] DraftSubmitRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(new SubmitEmployeeDraftCommand(draftSessionId, ifMatch, request), cancellationToken);
        return CreateActionResultInstance(response);
    }

    [HttpGet("{draftSessionId:guid}/summary")]
    [HasPermission(ViewPermission)]
    public async Task<IActionResult> Summary(Guid draftSessionId, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(
            new GetEmployeeDraftSummaryQuery(draftSessionId, PermissionClaims.Has(User, SensitivePermission)),
            cancellationToken);
        return CreateActionResultInstance(response);
    }

    [HttpGet("{draftSessionId:guid}/history")]
    [HasPermission(HistoryPermission)]
    public async Task<IActionResult> History(
        Guid draftSessionId,
        [FromQuery] int start = 0,
        [FromQuery] int length = 20,
        CancellationToken cancellationToken = default)
    {
        var response = await _mediator.Send(
            new GetEmployeeDraftHistoryQuery(draftSessionId, start, length, PermissionClaims.Has(User, SensitivePermission)),
            cancellationToken);
        return CreateActionResultInstance(response);
    }
}
