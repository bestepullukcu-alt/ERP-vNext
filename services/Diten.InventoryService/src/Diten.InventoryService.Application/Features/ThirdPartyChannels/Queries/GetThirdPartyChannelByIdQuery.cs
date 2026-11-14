using Diten.InventoryService.Application.Common.Models;
using MediatR;

namespace Diten.InventoryService.Application.Features.ThirdPartyChannels.Queries;

/// <summary>3PL-BUNDLE §4.1 <c>getThirdPartyChannel</c> — one channel of the company (secret-free).</summary>
public sealed record GetThirdPartyChannelByIdQuery(Guid ChannelId) : IRequest<Response<ThirdPartyChannelDto>>;
