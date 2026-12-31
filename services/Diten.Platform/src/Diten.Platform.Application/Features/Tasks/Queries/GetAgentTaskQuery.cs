using Diten.Platform.Application.Common;
using MediatR;

namespace Diten.Platform.Application.Features.Tasks.Queries;

/// <summary>MOD-0024-FU04 — one task the caller created. Every other task is "not found", whatever the reason.</summary>
public sealed record GetAgentTaskQuery(Guid Id) : IRequest<Response<AgentTaskAnswerDto>>;
