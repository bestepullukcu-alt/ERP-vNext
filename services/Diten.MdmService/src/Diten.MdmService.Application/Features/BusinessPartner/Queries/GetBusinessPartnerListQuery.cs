using Diten.Shared.Core;
using MediatR;

namespace Diten.MdmService.Application.Features.BusinessPartner.Queries;

// BUSINESS-PARTNER-READ §2.1. Every filter is server-applied; an unknown role / status / sort key is a 400, never a
// silent empty list or a silent default.
public sealed record GetBusinessPartnerListQuery : IRequest<Response<BusinessPartnerListResultDto>>
{
    public const int DefaultPageSize = 25;
    public const int MaxPageSize = 100;
    public const int MaxSearchLength = 100;

    /// <summary>A BusinessPartnerRole name (v1: ThirdPartyLogistics).</summary>
    public string? Role { get; init; }

    /// <summary><c>Active</c> or <c>Inactive</c>; absent = both.</summary>
    public string? Status { get; init; }

    /// <summary>Contains-match over code, short name and legal name (normalised).</summary>
    public string? Search { get; init; }

    public string? CountryCode { get; init; }

    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = DefaultPageSize;

    /// <summary>One of <see cref="BusinessPartnerListSort.Fields"/>.</summary>
    public string? OrderBy { get; init; }

    /// <summary><c>asc</c> or <c>desc</c>.</summary>
    public string? OrderDir { get; init; }
}
