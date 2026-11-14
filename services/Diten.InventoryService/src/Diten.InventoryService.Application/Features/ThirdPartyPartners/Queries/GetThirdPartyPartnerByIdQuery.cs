using Diten.InventoryService.Application.Common.Models;
using MediatR;

namespace Diten.InventoryService.Application.Features.ThirdPartyPartners.Queries;

/// <summary>3PL-BUNDLE §4.1 <c>getThirdPartyPartner</c> — one partner link, with the business partner's display name read from MDM.</summary>
public sealed record GetThirdPartyPartnerByIdQuery(Guid PartnerId) : IRequest<Response<ThirdPartyPartnerDto>>;
