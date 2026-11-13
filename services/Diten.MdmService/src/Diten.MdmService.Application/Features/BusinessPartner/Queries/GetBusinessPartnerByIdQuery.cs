using Diten.Shared.Core;
using MediatR;

namespace Diten.MdmService.Application.Features.BusinessPartner.Queries;

/// <summary>BUSINESS-PARTNER-READ §2.2. Another tenant's partner is 404, the same body as one that does not exist.</summary>
public sealed record GetBusinessPartnerByIdQuery(Guid BusinessPartnerId) : IRequest<Response<BusinessPartnerDetailDto>>;
