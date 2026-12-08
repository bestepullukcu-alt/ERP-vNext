using Diten.ProcurementService.Domain.Entities;
using Diten.Shared.Core;
using Diten.ProcurementService.Domain.Repositories;
using MediatR;

namespace Diten.ProcurementService.Application.Features.Sourcing.Queries;

/// <summary>listRfxEvents (contract GET /events). Tenant+LE filtreli; opsiyonel status filtresi + cursor sayfalama.</summary>
public sealed record GetRfxEventListQuery(
    RfxStatus? Status = null,
    string? Cursor = null) : IRequest<Response<RfxEventListResultDto>>;

/// <summary>
/// WP-PROC-COMMON-01 DL-4 (MOD-0145 DL-5, AC-C3 / AC-C7) — the list in server mode (<c>start</c> / <c>length</c> given) and,
/// with <paramref name="ExportCap"/>, the export's read of the same query (every matching row up to the cap; no page).
/// The single filter (unchanged) and its repeated twin (new) are exclusive.
/// </summary>
public sealed record GetRfxEventPageQuery(
    RfxStatus? Status,
    IReadOnlyList<string>? Statuses,
    IReadOnlyList<string>? Types,
    string? Search,
    string? OrderBy,
    string? OrderDir,
    int? Start,
    int? Length,
    long? ExportCap = null) : IRequest<Response<ServerListPage<RfxEventDto>>>;
