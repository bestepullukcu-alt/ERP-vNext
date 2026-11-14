using Diten.InventoryService.Application.Common.Models;
using MediatR;

namespace Diten.InventoryService.Application.Features.ThirdPartyMappings.Queries;

/// <summary>3PL-BUNDLE §4.1 <c>listThirdPartyMappings</c> — the company's mappings by kind and partner value.</summary>
public sealed record GetThirdPartyMappingListQuery(string? PartnerId, IReadOnlyList<string> Kind, IReadOnlyList<string> Status, string? Page, string? PageSize)
    : IRequest<Response<ThirdPartyMappingPageDto>>;
