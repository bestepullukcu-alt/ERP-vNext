using Diten.InventoryService.Application.Common.Models;
using MediatR;

namespace Diten.InventoryService.Application.Features.Waves.Queries;

/// <summary>Draft §4.2 <c>getWaveDashboard</c> — the KPI counts of one warehouse, computed at read time (pack §8.15).</summary>
public sealed record GetWaveDashboardQuery(string? WarehouseId) : IRequest<Response<WaveDashboardDto>>;

/// <summary>Draft §4.2 <c>listWaveExceptions</c> — the raw query parameters (parsed by the handler; a bad one is 400).</summary>
public sealed record GetWaveExceptionListQuery(string? WarehouseId, IReadOnlyList<string> Status, IReadOnlyList<string> Kind, string? WaveId, string? Page,
    string? PageSize) : IRequest<Response<WaveExceptionPageDto>>;

/// <summary>Draft §4.2 <c>getWaveException</c>.</summary>
public sealed record GetWaveExceptionByIdQuery(Guid ExceptionId) : IRequest<Response<WaveExceptionDto>>;
