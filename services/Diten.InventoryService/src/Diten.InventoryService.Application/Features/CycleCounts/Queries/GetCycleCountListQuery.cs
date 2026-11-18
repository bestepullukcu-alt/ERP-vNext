using Diten.InventoryService.Application.Common.Models;
using MediatR;

namespace Diten.InventoryService.Application.Features.CycleCounts.Queries;

/// <summary>
/// §4.1 <c>listCycleCounts</c> — the raw query parameters (parsed by the handler; a bad one is 400). MOD-0181-FU01 (contract 1.2.0):
/// <see cref="AssignedTo"/> and <see cref="Unassigned"/>.
/// </summary>
public sealed record GetCycleCountListQuery(IReadOnlyList<string> Status, string? WarehouseId, string? Q, string? Page, string? PageSize,
    string? AssignedTo = null, string? Unassigned = null)
    : IRequest<Response<CycleCountPageDto>>;
