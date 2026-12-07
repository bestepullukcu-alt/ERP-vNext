using Diten.Shared.Core;
using MediatR;

namespace Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers.Queries;

/// <summary>MOD-0290-FU07 DL-1 — the ledger list: out-of-scope Finished Good / LSKU rows are neither shown nor counted.</summary>
public sealed record GetProductIdentifierListQuery(
    int Page, int PageSize, string? PackagingLevel, string? Status, string? Origin, string? Search)
    : IRequest<Response<ProductIdentifierPage>>;

public sealed record GetProductIdentifierByIdQuery(Guid ProductIdentifierId) : IRequest<Response<ProductIdentifierView>>;

/// <summary>The contract read GET /product-master/identifiers/{gtin} (AK-7): GTIN → record and packaging level.</summary>
public sealed record ResolveGtinQuery(string? Gtin) : IRequest<Response<GtinResolutionView>>;
