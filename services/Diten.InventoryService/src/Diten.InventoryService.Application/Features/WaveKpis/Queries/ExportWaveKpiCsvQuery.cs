using Diten.InventoryService.Application.Common.Models;
using MediatR;

namespace Diten.InventoryService.Application.Features.WaveKpis.Queries;

/// <summary>
/// Draft §4.2 <c>exportWaveKpis</c> (pack §8.16, §21): the same series with the same filter as CSV. <paramref name="Language"/> is the
/// request's <c>Accept-Language</c> as sent — it words the header row only. A read: no file is stored and no central record is written.
/// </summary>
public sealed record ExportWaveKpiCsvQuery(string? WarehouseId, string? From, string? To, string? WaveType, string? Language) : IRequest<Response<WaveKpiCsvDto>>;
