using Diten.ProcurementService.Domain.Entities;
using Diten.Shared.Core;
using Diten.ProcurementService.Domain.Repositories;
using MediatR;

namespace Diten.ProcurementService.Application.Features.Contract.Queries;

/// <summary>listContracts (contract GET /api/contracts). Tenant+LE filtreli; opsiyonel supplierId + status + cursor.</summary>
public sealed record ListContractsQuery(
    string? SupplierId = null,
    ContractStatus? Status = null,
    string? Cursor = null) : IRequest<Response<ContractListResultDto>>;

/// <summary>
/// WP-PROC-COMMON-01 DL-4 (MOD-0144 DL-5, AC-C3 / AC-C7) — the list in server mode (<c>start</c> / <c>length</c> given) and,
/// with <paramref name="ExportCap"/>, the export's read of the same query (every matching row up to the cap; no page).
/// The single filter (unchanged) and its repeated twin (new) are exclusive.
/// </summary>
public sealed record ListContractPageQuery(
    string? SupplierId,
    ContractStatus? Status,
    IReadOnlyList<string>? Statuses,
    string? Search,
    string? OrderBy,
    string? OrderDir,
    int? Start,
    int? Length,
    long? ExportCap = null) : IRequest<Response<ServerListPage<ContractDto>>>;
