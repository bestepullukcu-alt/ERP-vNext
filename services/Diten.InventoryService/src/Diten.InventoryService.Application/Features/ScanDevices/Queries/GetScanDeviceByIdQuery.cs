using Diten.InventoryService.Application.Common.Models;
using MediatR;

namespace Diten.InventoryService.Application.Features.ScanDevices.Queries;

/// <summary>SCAN-BUNDLE §4.1 <c>getScanDevice</c> — one device, its health and its latest override attempts.</summary>
public sealed record GetScanDeviceByIdQuery(Guid DeviceId) : IRequest<Response<ScanDeviceDto>>;
