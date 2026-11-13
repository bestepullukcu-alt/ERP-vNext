using Diten.Shared.Core;
using MediatR;

namespace Diten.MdmService.Application.Features.BusinessPartner.Queries;

/// <summary>
/// The register's export (BL-452): the SAME filters, search and order as <see cref="GetBusinessPartnerListQuery"/> (and
/// the same 400 for a bad one), every matching row up to <paramref name="RowCap"/> + 1 — one more than the cap, so the
/// caller can tell "more than allowed" and refuse instead of writing a partial file. Never bound from a list request:
/// the list endpoint cannot be turned into an unpaged read by adding a parameter.
/// </summary>
public sealed record GetBusinessPartnerExportQuery(GetBusinessPartnerListQuery Filter, int RowCap)
    : IRequest<Response<BusinessPartnerListResultDto>>;
