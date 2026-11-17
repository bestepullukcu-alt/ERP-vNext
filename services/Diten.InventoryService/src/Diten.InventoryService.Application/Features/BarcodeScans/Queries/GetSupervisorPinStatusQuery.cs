using Diten.InventoryService.Application.Common.Models;
using MediatR;

namespace Diten.InventoryService.Application.Features.BarcodeScans.Queries;

/// <summary>
/// SCAN-BUNDLE §4.3 <c>getSupervisorPinStatus</c> — the caller's OWN supervisor PIN dates. No member: there is no way to name another user
/// (pack §8.5).
/// </summary>
public sealed record GetSupervisorPinStatusQuery : IRequest<Response<SupervisorPinStatusDto>>;
