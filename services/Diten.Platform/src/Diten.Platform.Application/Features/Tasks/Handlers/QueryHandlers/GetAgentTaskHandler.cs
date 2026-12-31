using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Features.Tasks.Queries;
using Diten.Platform.Application.Features.Tasks.Services;
using Diten.Platform.Domain.Repositories;
using MediatR;

namespace Diten.Platform.Application.Features.Tasks.Handlers.QueryHandlers;

/// <summary>
/// MOD-0024-FU04 — reads one task the caller created. Missing, deleted, a subtask, somebody else's and another tenant's
/// all get the same answer: which of them it is, is not the caller's to know.
/// </summary>
public sealed class GetAgentTaskHandler(
    IAgentTaskReader reader,
    ITaskItemRepository tasks,
    ITaskTypeRepository taskTypes,
    ITaskTransitionRepository transitions,
    IChecklistRunRepository checklistRuns,
    ITaskAssignmentResolver assignments,
    ICurrentUserContext currentUser)
    : IRequestHandler<GetAgentTaskQuery, Response<AgentTaskAnswerDto>>
{
    public async Task<Response<AgentTaskAnswerDto>> Handle(GetAgentTaskQuery query, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(query);
        if (currentUser.UserId == Guid.Empty)
        {
            return Response<AgentTaskAnswerDto>.Fail("The token does not name a user.", 401);
        }

        if (await reader.GetAsync(currentUser.UserId, query.Id, ct) is not { } task)
        {
            return Response<AgentTaskAnswerDto>.Fail("Task not found.", 404, TaskReasonCodes.NotFound);
        }

        var facts = await AgentTaskFacts.LoadAsync([task], tasks, taskTypes, transitions, checklistRuns, ct);
        return Response<AgentTaskAnswerDto>.Success(
            new AgentTaskAnswerDto(AgentAccessDto.CurrentContractVersion, facts.ToDetail(task, assignments)));
    }
}
