using Diten.InventoryService.Application.Common.Models;
using MediatR;

namespace Diten.InventoryService.Application.Features.BarcodeSettings.Queries;

/// <summary>SCAN-BUNDLE §4.1 <c>getBarcodeSettings</c> — the company's setting, or the defaults with version 0.</summary>
public sealed record GetBarcodeSettingsQuery : IRequest<Response<BarcodeSettingsDto>>;
