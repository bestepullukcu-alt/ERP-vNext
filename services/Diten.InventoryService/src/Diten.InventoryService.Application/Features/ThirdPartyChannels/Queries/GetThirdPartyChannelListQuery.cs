using Diten.InventoryService.Application.Common.Models;
using MediatR;

namespace Diten.InventoryService.Application.Features.ThirdPartyChannels.Queries;

/// <summary>3PL-BUNDLE §4.1 <c>listThirdPartyChannels</c> — the company's channels by name (secret-free).</summary>
public sealed record GetThirdPartyChannelListQuery(string? PartnerId, IReadOnlyList<string> Status, string? Page, string? PageSize)
    : IRequest<Response<ThirdPartyChannelPageDto>>;
