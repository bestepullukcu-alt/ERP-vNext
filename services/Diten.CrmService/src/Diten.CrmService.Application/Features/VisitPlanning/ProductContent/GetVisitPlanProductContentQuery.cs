using Diten.CrmService.Application.Common;
using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Features.Knowledge.ContentEngagementJourney;
using MediatR;

namespace Diten.CrmService.Application.Features.VisitPlanning.ProductContent;

/// <summary>
/// WP-VW-W3-FIX-2 (§NE 5) — <c>GET api/crm/visit-plan/product-content?productIds={id,…}</c>: how many PUBLISHED, effective
/// content journeys tell each product (<see cref="IContentEngagementJourneyReader.ResolvePublishedJourneysForProductsAsync"/>,
/// the resolver's own read). The "apply products" dialog marks a product with 0 ("no presentation content") or several
/// ("several journeys") — a SIGN, never a guarantee: the doctor's audience narrowing of the resolver is NOT applied
/// (decision 0.5), and the pick is never blocked.
/// </summary>
/// <param name="ProductIds">Comma-separated product ids; at most <see cref="VisitPlanProductContentLimits.MaxProducts"/>.</param>
public sealed record GetVisitPlanProductContentQuery(string? ProductIds) : IRequest<Response<IReadOnlyList<VisitPlanProductContentDto>>>;

/// <summary>One product: its published journey count (0 = planned without content; more than 1 = ambiguous).</summary>
public sealed record VisitPlanProductContentDto(Guid ProductId, int PublishedJourneyCount);

public static class VisitPlanProductContentLimits
{
    public const int MaxProducts = 50;
}

public static class VisitPlanProductContentErrors
{
    public const string Invalid = "product_content_ids_invalid";
    public const string TooMany = "product_content_too_many";
}

/// <summary>
/// Reads only — nothing written, nothing audited. The caller's tenant only (the reader reads the tenant context; no
/// tenant → 400, never a default). Each product once, in the asked order.
/// </summary>
public sealed class GetVisitPlanProductContentHandler
    : IRequestHandler<GetVisitPlanProductContentQuery, Response<IReadOnlyList<VisitPlanProductContentDto>>>
{
    private readonly ITenantContext _tenant;
    private readonly IContentEngagementJourneyReader _journeys;
    private readonly TimeProvider _clock;

    public GetVisitPlanProductContentHandler(
        ITenantContext tenant, IContentEngagementJourneyReader journeys, TimeProvider? clock = null)
    {
        _tenant = tenant;
        _journeys = journeys;
        _clock = clock ?? TimeProvider.System;
    }

    public async Task<Response<IReadOnlyList<VisitPlanProductContentDto>>> Handle(
        GetVisitPlanProductContentQuery request, CancellationToken cancellationToken)
    {
        if (_tenant.TenantId is null)
        {
            return Response<IReadOnlyList<VisitPlanProductContentDto>>.Fail("Tenant context is required.", 400);
        }

        var ids = new List<Guid>();
        foreach (var part in (request.ProductIds ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (!Guid.TryParse(part, out var id) || id == Guid.Empty)
            {
                return Response<IReadOnlyList<VisitPlanProductContentDto>>.Fail(
                    new[] { VisitPlanProductContentErrors.Invalid, "productIds: comma-separated product ids." }, 400);
            }

            if (!ids.Contains(id))
            {
                ids.Add(id);
            }
        }

        if (ids.Count > VisitPlanProductContentLimits.MaxProducts)
        {
            return Response<IReadOnlyList<VisitPlanProductContentDto>>.Fail(
                new[] { VisitPlanProductContentErrors.TooMany, $"productIds: at most {VisitPlanProductContentLimits.MaxProducts} products." }, 400);
        }

        if (ids.Count == 0)
        {
            return Response<IReadOnlyList<VisitPlanProductContentDto>>.Success(Array.Empty<VisitPlanProductContentDto>());
        }

        var byProduct = await _journeys.ResolvePublishedJourneysForProductsAsync(
            ids, new ContentEngagementJourneyCriteria(EffectiveAt: _clock.GetUtcNow()), cancellationToken);
        return Response<IReadOnlyList<VisitPlanProductContentDto>>.Success(ids
            .Select(id => new VisitPlanProductContentDto(id, byProduct.TryGetValue(id, out var rows) ? rows.Count : 0))
            .ToList());
    }
}
