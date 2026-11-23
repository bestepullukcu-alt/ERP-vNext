using Diten.InventoryService.Application.Common.Models;
using MediatR;

namespace Diten.InventoryService.Application.Features.Waves.Queries;

/// <summary>
/// §4.1 <c>listWaves</c> — the raw query parameters (parsed by the handler; a bad one is 400). DL-4 (owner decision K-6, Beste 2026-11-18):
/// <c>atRisk=true</c> — only the Released / Picking waves that are at risk NOW; the risk is computed first, the page is cut after.
/// </summary>
public sealed record GetWaveListQuery(string? WarehouseId, IReadOnlyList<string> Status, string? WaveType, string? Q, string? CutoffFrom, string? CutoffTo,
    string? Page, string? PageSize, string? AtRisk = null) : IRequest<Response<WavePageDto>>;
