using Diten.InventoryService.Application.Common.Models;
using MediatR;

namespace Diten.InventoryService.Application.Features.ScanDevices.Queries;

/// <summary>SCAN-BUNDLE §4.1 <c>listScanDevices</c> — the company's devices with their read-time health.</summary>
public sealed record GetScanDeviceListQuery(IReadOnlyList<string> Status, IReadOnlyList<string> DeviceType, string? WarehouseId, string? Search, string? Page,
    string? PageSize) : IRequest<Response<ScanDevicePageDto>>;
