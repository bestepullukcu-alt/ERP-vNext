using Diten.ProcurementService.Domain.Entities;
using Diten.Shared.Core;
using Diten.ProcurementService.Domain.Repositories;
using MediatR;

namespace Diten.ProcurementService.Application.Features.Requisition.Queries;

/// <summary>listRequisitions (contract GET /requisitions). Tenant+LE filtreli; opsiyonel status + cursor sayfalama.</summary>
public sealed record GetRequisitionListQuery(
    RequisitionStatus? Status = null,
    string? Cursor = null) : IRequest<Response<RequisitionListResultDto>>;

/// <summary>
/// WP-PROC-COMMON-01 DL-4 (MOD-0141 DL-5, AC-C3 / AC-C7) — listRequisitions in server mode (<c>start</c> / <c>length</c> given)
/// and, with <paramref name="ExportCap"/>, the export's read of the same query (every matching row up to the cap; no
/// page). <c>status</c> (single, unchanged) and <c>statuses</c> (repeated, new) are exclusive.
/// </summary>
public sealed record GetRequisitionPageQuery(
    RequisitionStatus? Status,
    IReadOnlyList<string>? Statuses,
    string? Search,
    string? OrderBy,
    string? OrderDir,
    int? Start,
    int? Length,
    long? ExportCap = null) : IRequest<Response<ServerListPage<RequisitionDto>>>;
