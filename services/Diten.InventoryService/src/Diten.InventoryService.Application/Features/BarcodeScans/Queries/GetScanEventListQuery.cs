using Diten.InventoryService.Application.Common.Models;
using MediatR;

namespace Diten.InventoryService.Application.Features.BarcodeScans.Queries;

/// <summary>SCAN-BUNDLE §4.1 <c>listScanEvents</c> — one warehouse's scan events, newest first, at most 31 days.</summary>
public sealed record GetScanEventListQuery(string? WarehouseId, string? From, string? To, string? UserId, string? DeviceId, IReadOnlyList<string> Outcome,
    IReadOnlyList<string> ContextKind, string? Overridden, string? Manual, string? Page, string? PageSize) : IRequest<Response<ScanEventPageDto>>;
