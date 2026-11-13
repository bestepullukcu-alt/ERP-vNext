using Diten.Shared.Core;
using MediatR;

namespace Diten.MdmService.Application.Features.BusinessPartner.Queries;

/// <summary>The partner's own trail, newest first (field names and non-personal values only — §4.4).</summary>
public sealed record GetBusinessPartnerHistoryQuery(Guid BusinessPartnerId)
    : IRequest<Response<IReadOnlyList<BusinessPartnerHistoryItemDto>>>;
