using Diten.InventoryService.Application.Common.Models;
using MediatR;

namespace Diten.InventoryService.Application.Features.ThirdPartyPartners.Queries;

/// <summary>3PL-BUNDLE §4.1 <c>listThirdPartyPartners</c> — the company's partner links by code, each with its warehouses' location rule.</summary>
public sealed record GetThirdPartyPartnerListQuery(IReadOnlyList<string> Status, string? Search, string? Page, string? PageSize)
    : IRequest<Response<ThirdPartyPartnerPageDto>>;
