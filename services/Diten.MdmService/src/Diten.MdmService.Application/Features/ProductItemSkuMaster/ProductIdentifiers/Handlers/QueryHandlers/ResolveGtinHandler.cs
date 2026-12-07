using Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers.Queries;
using Diten.MdmService.Application.Features.ProductMaster;
using Diten.MdmService.Domain.Repositories;
using Diten.MdmService.Domain.ValueObjects;
using Diten.Shared.Core;
using MediatR;

namespace Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers.Handlers.QueryHandlers;

/// <summary>
/// MOD-0290-FU07 DL-1 (AK-7) — GET /product-master/identifiers/{gtin}: 8 / 12 / 13 / 14 digits padded to GTIN-14 (an
/// invalid one is 400 GTIN_INVALID); the live row that holds it and its target. Unknown, withdrawn, another tenant's or
/// outside the caller's legal-entity scope: 404 UNKNOWN_GTIN. <c>status</c> is the identifier's, <c>targetLifecycleStatus</c>
/// the target's — apart (pack §13: a target retired after P6 keeps its GTIN's status).
/// </summary>
public sealed class ResolveGtinHandler(
    ProductIdentifierTargets targets,
    IProductIdentifierRepository identifiers)
    : IRequestHandler<ResolveGtinQuery, Response<GtinResolutionView>>
{
    public async Task<Response<GtinResolutionView>> Handle(ResolveGtinQuery query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);
        if (Gs1Rules.ToGtin14(query.Gtin) is not { } gtin)
            return Response<GtinResolutionView>.Fail(ProductIdentifierCodes.GtinInvalid, 400);
        var row = await identifiers.GetByGtinAsync(gtin, cancellationToken);
        if (row is null) return Unknown();
        var target = await targets.LoadAsync(row.TargetKind, row.TargetId, cancellationToken);
        var scope = target is null ? null : await targets.ScopeForAsync(ProductMasterContract.ReadPermission, target, cancellationToken);
        if (scope is { IsResolved: false })
            return Response<GtinResolutionView>.Fail(scope.FailureCode ?? ProductIdentifierCodes.UnknownGtin, scope.FailureStatus);
        if (target is null || target.IsCancelledDraft || !await targets.InScopeAsync(scope, target, cancellationToken))
            return Unknown();
        return Response<GtinResolutionView>.Success(new(row.Gtin, row.PackagingLevel.ToString(), row.TargetKind.ToString(),
            row.TargetId, ProductIdentifierParse.SkuLevelOf(row.TargetKind), row.TargetCode, row.Status.ToString(),
            row.Origin.ToString(), target.PublishedStatus), 200);
    }

    private static Response<GtinResolutionView> Unknown() =>
        Response<GtinResolutionView>.Fail(ProductIdentifierCodes.UnknownGtin, 404);
}
