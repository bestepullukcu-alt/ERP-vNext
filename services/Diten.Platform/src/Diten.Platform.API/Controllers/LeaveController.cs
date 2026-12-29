using Diten.Platform.API.Controllers.Common;
using Diten.Platform.API.Observability;
using Diten.Platform.API.Security;
using Diten.Platform.Application.Features.Leave;
using Diten.Platform.Application.Features.Leave.Commands;
using Diten.Platform.Application.Features.Leave.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Diten.Platform.API.Controllers;

/// <summary>
/// MOD-0280-FU02 — the thin leave controller. Every action carries its own <see cref="HasPermissionAttribute"/>. There is no
/// delete: a type is deactivated.
/// </summary>
[ApiController]
[Route("api/v1/leave")]
[Authorize]
public sealed class LeaveController : CustomBaseController
{
    private readonly IMediator _mediator;
    private readonly ICorrelationContext _correlationContext;

    public LeaveController(IMediator mediator, ICorrelationContext correlationContext)
    {
        _mediator = mediator;
        _correlationContext = correlationContext;
    }

    private string CorrelationId =>
        string.IsNullOrWhiteSpace(_correlationContext.CorrelationId)
            ? HttpContext.TraceIdentifier
            : _correlationContext.CorrelationId!;

    /// <summary>Active types; a caller who also manages the catalogue gets the inactive ones too.</summary>
    [HttpGet("types")]
    [HasPermission(LeavePermissions.TypesRead)]
    public async Task<IActionResult> GetTypes(
        [FromQuery] int page = 1, [FromQuery] int pageSize = LeaveLimits.DefaultPageSize, CancellationToken ct = default)
        => CreateActionResultInstance(await _mediator.Send(new GetLeaveTypeListQuery(page, pageSize, CorrelationId), ct));

    [HttpGet("types/{id:guid}")]
    [HasPermission(LeavePermissions.TypesRead)]
    public async Task<IActionResult> GetTypeById(Guid id, CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new GetLeaveTypeByIdQuery(id, CorrelationId), ct));

    [HttpPost("types")]
    [HasPermission(LeavePermissions.TypesManage)]
    public async Task<IActionResult> CreateType([FromBody] CreateLeaveTypeRequest request, CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new CreateLeaveTypeCommand(request, CorrelationId), ct));

    [HttpPut("types/{id:guid}")]
    [HasPermission(LeavePermissions.TypesManage)]
    public async Task<IActionResult> UpdateType(Guid id, [FromBody] UpdateLeaveTypeRequest request, CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new UpdateLeaveTypeCommand(id, request, CorrelationId), ct));

    [HttpPost("types/{id:guid}/activate")]
    [HasPermission(LeavePermissions.TypesManage)]
    public async Task<IActionResult> ActivateType(Guid id, [FromBody] LeaveTypeStateRequest request, CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new ActivateLeaveTypeCommand(id, request, CorrelationId), ct));

    [HttpPost("types/{id:guid}/deactivate")]
    [HasPermission(LeavePermissions.TypesManage)]
    public async Task<IActionResult> DeactivateType(Guid id, [FromBody] LeaveTypeStateRequest request, CancellationToken ct)
        => CreateActionResultInstance(await _mediator.Send(new DeactivateLeaveTypeCommand(id, request, CorrelationId), ct));
}
