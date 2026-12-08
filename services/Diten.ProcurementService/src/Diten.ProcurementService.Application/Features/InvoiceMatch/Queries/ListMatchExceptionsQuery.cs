using Diten.ProcurementService.Domain.Entities;
using Diten.Shared.Core;
using Diten.ProcurementService.Domain.Repositories;
using MediatR;

namespace Diten.ProcurementService.Application.Features.InvoiceMatch.Queries;

/// <summary>listMatchExceptions (contract GET /api/invoice-match/exceptions). Tenant+LE filtreli; opsiyonel reasonCode
/// + cursor sayfalama.</summary>
public sealed record ListMatchExceptionsQuery(
    MatchExceptionReason? ReasonCode = null,
    string? Cursor = null) : IRequest<Response<MatchExceptionListResultDto>>;

/// <summary>
/// WP-PROC-COMMON-01 DL-4 (MOD-0143 DL-5, AC-C3 / AC-C7) — the list in server mode (<c>start</c> / <c>length</c> given) and,
/// with <paramref name="ExportCap"/>, the export's read of the same query (every matching row up to the cap; no page).
/// The single filter (unchanged) and its repeated twin (new) are exclusive.
/// </summary>
public sealed record ListMatchExceptionPageQuery(
    MatchExceptionReason? ReasonCode,
    IReadOnlyList<string>? ReasonCodes,
    IReadOnlyList<string>? Statuses,
    string? Search,
    string? OrderBy,
    string? OrderDir,
    int? Start,
    int? Length,
    long? ExportCap = null) : IRequest<Response<ServerListPage<MatchExceptionDto>>>;
