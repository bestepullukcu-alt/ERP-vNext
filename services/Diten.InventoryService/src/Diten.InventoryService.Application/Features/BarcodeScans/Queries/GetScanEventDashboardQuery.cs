using Diten.InventoryService.Application.Common.Models;
using MediatR;

namespace Diten.InventoryService.Application.Features.BarcodeScans.Queries;

/// <summary>SCAN-BUNDLE §4.1 <c>getScanEventDashboard</c> — the scan monitor's cards of one warehouse, computed at read time (last 24 hours).</summary>
public sealed record GetScanEventDashboardQuery(string? WarehouseId) : IRequest<Response<ScanEventDashboardDto>>;
