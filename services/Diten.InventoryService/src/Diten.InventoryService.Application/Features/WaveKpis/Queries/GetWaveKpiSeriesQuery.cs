using Diten.InventoryService.Application.Common.Models;
using MediatR;

namespace Diten.InventoryService.Application.Features.WaveKpis.Queries;

/// <summary>Draft §4.2 <c>getWaveKpis</c> (pack §3, §8.16) — the raw query parameters; the handler parses them (a bad one is 400).</summary>
public sealed record GetWaveKpiSeriesQuery(string? WarehouseId, string? From, string? To, string? WaveType) : IRequest<Response<WaveKpiSeriesDto>>;
