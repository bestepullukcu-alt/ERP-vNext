using System.Globalization;
using Diten.Platform.API.AgentWorkItems;
using Diten.Platform.API.Controllers.Common;
using Diten.Platform.API.Observability;
using Diten.Platform.API.Security;
using Diten.Platform.Application.Common;
using Diten.Platform.Application.Features.Tasks;
using Diten.Platform.Application.Features.Tasks.Queries;
using Diten.Platform.Application.Features.Tasks.Services;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Diten.Platform.API.Controllers;

/// <summary>
/// MOD-0024-FU04 — what the MCP process (<c>Diten.Platform.McpServer</c>) asks. Read only, local only, closed unless
/// switched on for a synthetic tenant (<see cref="AgentWorkItemsGateAttribute"/>). No gateway route reaches it.
///
/// <para>The inputs are read as TEXT here instead of being bound: a route constraint or the automatic 400 would answer
/// without a reason code, and the caller could not tell what to change.</para>
/// </summary>
[ApiController]
[Route("api/v1/agent-work-items")]
[Authorize]
[AgentWorkItemsGate]
public sealed class AgentWorkItemsController(
    IMediator mediator, ICorrelationContext correlationContext, IHostEnvironment environment, TimeProvider clock)
    : CustomBaseController
{
    /// <summary>"May this token enter?" — the MCP process asks it before every request, the tool list included.</summary>
    [HttpGet("access")]
    [LoginOnly("Says whether the token may enter: contract version and environment name, no work data. The class gate already decided.")]
    public IActionResult Access()
        => RefuseUnknownNames() ?? CreateActionResultInstance(Response<AgentAccessDto>.Success(
            new AgentAccessDto(AgentAccessDto.CurrentContractVersion, environment.EnvironmentName)));

    /// <summary>The codes a connector needs: task types from the tenant, states and priorities from the resolver.</summary>
    [HttpGet("reference")]
    [HasPermission(TaskPermissions.Read)]
    [EnableRateLimiting(AgentWorkItemsRateLimit.PolicyName)]
    [AgentWorkItemsCallAudit("workcenter_get_reference")]
    public async Task<IActionResult> GetReference(CancellationToken ct)
    {
        if (RefuseUnknownNames() is { } refusal)
        {
            return refusal;
        }

        var types = await mediator.Send(new GetActiveTaskTypesQuery(correlationContext.CorrelationId), ct);
        if (types is not { IsSuccessful: true, Data: { } active })
        {
            return CreateActionResultInstance(types);
        }

        return CreateActionResultInstance(Response<AgentTaskReferenceDto>.Success(new AgentTaskReferenceDto(
            AgentAccessDto.CurrentContractVersion,
            [.. active.Select(type => new AgentTaskTypeDto(type.Code, type.Name))],
            AgentTaskStateResolver.States,
            AgentTaskStateResolver.Priorities,
            AgentTaskLimitsDto.Current,
            AgentTaskReferenceDto.NotAvailableInThisVersion)));
    }

    /// <summary>One page of the tasks the caller created.</summary>
    [HttpGet]
    [HasPermission(TaskPermissions.Read)]
    [EnableRateLimiting(AgentWorkItemsRateLimit.PolicyName)]
    [AgentWorkItemsCallAudit("workitem_search")]
    public async Task<IActionResult> Search(CancellationToken ct)
    {
        if (RefuseUnknownNames("page_size", "cursor", "states", "changed_since") is { } refusal)
        {
            return refusal;
        }

        var limits = AgentTaskLimitsDto.Current;
        var pageSize = limits.PageSizeDefault;
        if (Request.Query.TryGetValue("page_size", out var sizeText)
            && (!int.TryParse(sizeText, NumberStyles.None, CultureInfo.InvariantCulture, out pageSize)
                || pageSize < limits.PageSizeMin || pageSize > limits.PageSizeMax))
        {
            return Refuse(AgentTaskReasonCodes.ArgumentInvalid, "page_size",
                $"whole number from {limits.PageSizeMin} to {limits.PageSizeMax}");
        }

        IReadOnlySet<string>? states = null;
        if (Request.Query.TryGetValue("states", out var statesText))
        {
            states = statesText.ToString().Split(',').ToHashSet(StringComparer.Ordinal);
            if (!states.IsSubsetOf(AgentTaskStateResolver.States))
            {
                return Refuse(AgentTaskReasonCodes.ArgumentInvalid, "states",
                    "one or more of: " + string.Join(", ", AgentTaskStateResolver.States));
            }
        }

        DateTimeOffset? changedSince = null;
        if (Request.Query.TryGetValue("changed_since", out var sinceText))
        {
            if (!TryReadInstant(sinceText.ToString(), out var since) || since > clock.GetUtcNow())
            {
                return Refuse(AgentTaskReasonCodes.ArgumentInvalid, "changed_since",
                    "ISO 8601 time with its offset, not in the future");
            }

            changedSince = since;
        }

        var filter = new AgentTaskFilter(states, changedSince);
        Guid? afterId = null;
        if (Request.Query.TryGetValue("cursor", out var cursor))
        {
            if (!AgentTaskCursor.TryRead(cursor.ToString(), filter, out var lastId))
            {
                return Refuse(AgentTaskReasonCodes.CursorInvalid, "cursor", "next_cursor of the previous page, unchanged, with the same filter");
            }

            afterId = lastId;
        }

        return CreateActionResultInstance(await mediator.Send(new GetAgentTaskPageQuery(pageSize, afterId, filter), ct));
    }

    /// <summary>One task the caller created, with its description.</summary>
    [HttpGet("{id}")]
    [HasPermission(TaskPermissions.Read)]
    [EnableRateLimiting(AgentWorkItemsRateLimit.PolicyName)]
    [AgentWorkItemsCallAudit("workitem_get")]
    public async Task<IActionResult> Get(string id, CancellationToken ct)
    {
        if (RefuseUnknownNames() is { } refusal)
        {
            return refusal;
        }

        return Guid.TryParseExact(id, "D", out var taskId)
            ? CreateActionResultInstance(await mediator.Send(new GetAgentTaskQuery(taskId), ct))
            : Refuse(AgentTaskReasonCodes.ArgumentInvalid, "id", "GUID");
    }

    /// <summary>A time without an offset names no instant, so it is refused instead of being taken as local or UTC.</summary>
    private static bool TryReadInstant(string text, out DateTimeOffset instant)
    {
        instant = default;
        return (text.EndsWith('Z') || (text.Length > 6 && text[^6] is '+' or '-' && text[^3] == ':'))
            && DateTimeOffset.TryParseExact(
                text, "yyyy-MM-dd'T'HH:mm:ss.FFFFFFFK", CultureInfo.InvariantCulture, DateTimeStyles.None, out instant);
    }

    /// <summary>
    /// A name that would be ignored silently is a difference between the two processes: refused, case included. A name
    /// given twice has no single value.
    /// </summary>
    private IActionResult? RefuseUnknownNames(params string[] known)
    {
        foreach (var (name, values) in Request.Query)
        {
            if (!known.Contains(name, StringComparer.Ordinal))
            {
                return Refuse(AgentTaskReasonCodes.ArgumentInvalid, name, "not supported");
            }

            if (values.Count != 1)
            {
                return Refuse(AgentTaskReasonCodes.ArgumentInvalid, name, "given once");
            }
        }

        return null;
    }

    private IActionResult Refuse(string reasonCode, string field, string rule)
        => CreateActionResultInstance(Response<AgentTaskErrorDto>.FailWithData(
            "The request is not valid.", StatusCodes.Status400BadRequest, reasonCode, new AgentTaskErrorDto(field, rule)));
}
