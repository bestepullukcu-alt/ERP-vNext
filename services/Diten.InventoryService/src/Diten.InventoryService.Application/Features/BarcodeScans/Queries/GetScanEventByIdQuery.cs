using Diten.InventoryService.Application.Common.Models;
using MediatR;

namespace Diten.InventoryService.Application.Features.BarcodeScans.Queries;

/// <summary>SCAN-BUNDLE §4.1 <c>getScanEvent</c> — one scan event with its override and its failed override attempts.</summary>
public sealed record GetScanEventByIdQuery(Guid ScanId) : IRequest<Response<ScanEventDto>>;
