using Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers.Queries;
using Diten.MdmService.Domain.Repositories;
using Diten.Shared.Core;
using MediatR;

namespace Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers.Handlers.QueryHandlers;

/// <summary>MOD-0290-FU07 DL-1 — one live row; another tenant's, or one outside the caller's scope (K-14), is a 404.</summary>
public sealed class GetProductIdentifierByIdHandler(
    ProductIdentifierTargets targets,
    IProductIdentifierRepository identifiers)
    : IRequestHandler<GetProductIdentifierByIdQuery, Response<ProductIdentifierView>>
{
    public async Task<Response<ProductIdentifierView>> Handle(
        GetProductIdentifierByIdQuery query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);
        if (!targets.Permitted(ProductIdentifierPermissions.Read))
            return Response<ProductIdentifierView>.Fail(ProductIdentifierCodes.Forbidden, 403);
        var row = query.ProductIdentifierId == Guid.Empty
            ? null
            : await identifiers.GetByIdAsync(query.ProductIdentifierId, cancellationToken);
        if (row is null) return Response<ProductIdentifierView>.Fail(ProductIdentifierCodes.NotFound, 404);
        var target = await targets.LoadAsync(row.TargetKind, row.TargetId, cancellationToken);
        var scope = target is null ? null : await targets.ScopeForAsync(ProductIdentifierPermissions.Read, target, cancellationToken);
        if (scope is { IsResolved: false })
            return Response<ProductIdentifierView>.Fail(scope.FailureCode ?? ProductIdentifierCodes.NotFound, scope.FailureStatus);
        if (target is null || !await targets.InScopeAsync(scope, target, cancellationToken))
            return Response<ProductIdentifierView>.Fail(ProductIdentifierCodes.NotFound, 404);
        return Response<ProductIdentifierView>.Success(ProductIdentifierView.Of(row, target.PublishedStatus), 200);
    }
}
