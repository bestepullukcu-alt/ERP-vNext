using Diten.InventoryService.Application.Common.Models;
using MediatR;

namespace Diten.InventoryService.Application.Features.Waves.Queries;

/// <summary><c>listWaveTasks</c> (draft §4.2; key <c>warehouse.waves.read</c>): the wave's pick tasks in route order.</summary>
public sealed record GetWaveTaskListQuery(Guid WaveId, string? Page, string? PageSize) : IRequest<Response<WaveTaskPageDto>>;
