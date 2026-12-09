using Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers.Queries;
using Diten.MdmService.Domain.Entities;
using Diten.MdmService.Domain.Repositories;
using Diten.Shared.Core;
using MediatR;

namespace Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers.Handlers.QueryHandlers;

/// <summary>
/// MOD-0290-FU07 DL-1 — the ledger list (live rows, GTIN order). K-14: a Finished Good / LSKU row outside the caller's
/// legal-entity scope is neither shown nor counted; item rows are tenant-wide. Page size at most 100.
/// </summary>
public sealed class GetProductIdentifierListHandler(
    ProductIdentifierTargets targets,
    IProductIdentifierRepository identifiers)
    : IRequestHandler<GetProductIdentifierListQuery, Response<ProductIdentifierPage>>
{
    public const int MaximumPageSize = 100;

    public async Task<Response<ProductIdentifierPage>> Handle(
        GetProductIdentifierListQuery query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);
        if (!targets.Permitted(ProductIdentifierPermissions.Read))
            return Response<ProductIdentifierPage>.Fail(ProductIdentifierCodes.Forbidden, 403);
        ProductIdentifierPackagingLevel? level = null;
        ProductIdentifierStatus? status = null;
        ProductIdentifierOrigin? origin = null;
        if (query.Page < 1 || query.PageSize is < 1 or > MaximumPageSize
            || query.PackagingLevel is not null && !Parse(query.PackagingLevel, ref level)
            || query.Status is not null && !Parse(query.Status, ref status)
            || query.Origin is not null && !Parse(query.Origin, ref origin)
            || query.Search is { Length: > 64 })
            return Response<ProductIdentifierPage>.Fail(ProductIdentifierCodes.Invalid, 400);

        // K-14: the scope is asked only for Finished Good / LSKU rows; when it cannot be resolved those rows stay hidden (fail
        // closed) and the tenant-wide item rows are still listed.
        ProductIdentifierScope? scope = null;
        var rows = await identifiers.ListAsync(new(level, status, origin, query.Search), cancellationToken);
        var seen = new Dictionary<(ProductIdentifierTargetKind, Guid), ProductIdentifierTarget?>();
        var visible = new List<ProductIdentifierView>();
        foreach (var row in rows)
        {
            if (!seen.TryGetValue((row.TargetKind, row.TargetId), out var target))
            {
                target = await targets.LoadAsync(row.TargetKind, row.TargetId, cancellationToken);
                if (target is not null && target.Kind != ProductIdentifierTargetKind.Item)
                    scope ??= await targets.ScopeAsync(ProductIdentifierPermissions.Read, cancellationToken);
                if (target is not null && !await targets.InScopeAsync(scope, target, cancellationToken)) target = null;
                seen[(row.TargetKind, row.TargetId)] = target;
            }
            if (target is not null) visible.Add(ProductIdentifierView.Of(row, target.PublishedStatus));
        }
        var page = visible.Skip((query.Page - 1) * query.PageSize).Take(query.PageSize).ToList();
        return Response<ProductIdentifierPage>.Success(new(page, query.Page, query.PageSize, visible.Count), 200);
    }

    private static bool Parse<T>(string text, ref T? value) where T : struct, Enum
    {
        if (!ProductIdentifierParse.TryEnum<T>(text, out var parsed)) return false;
        value = parsed;
        return true;
    }
}
