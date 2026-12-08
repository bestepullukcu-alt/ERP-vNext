using System.Text;
using System.Text.Json.Nodes;
using Diten.MdmService.Application.Contracts.Audit;
using Diten.MdmService.Application.Features.Gs1CompanyPrefixes.Queries;
using Diten.MdmService.Application.Features.ProductItemSkuMaster.ProductIdentifiers.Queries;
using Diten.MdmService.Application.Features.ProductMaster;
using Diten.MdmService.Application.Features.ProductMaster.Queries;
using Diten.MdmService.Domain.Entities;
using Diten.MdmService.Domain.Repositories;
using Diten.MdmService.Infrastructure.Authorization;
using Diten.Shared.Core;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Diten.MdmService.Api.Controllers;

/// <summary>
/// MOD-0290-FU04 S4 — product-master-bundle v1.1 (server URL <c>/api/product-master</c>): the five v1.0 reads, which
/// now answer the material item too, and the three v1.1 additions. The answer is the contract's bare JSON (not the MDM
/// envelope); an error is the contract's <c>Error</c> shape. A tenant user's token with
/// <c>mdm.product-master.read</c> (O-13); no service identity reads here (S4 measurement: Auth issues no such token).
/// </summary>
[Authorize]
[ApiController]
[Route("api/product-master")]
[HasPermission(ProductMasterContract.ReadPermission)]
public sealed class ProductMasterController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IRequestCorrelation _correlation;
    private readonly IProductIdentifierRepository _identifiers;

    public ProductMasterController(IMediator mediator, IRequestCorrelation correlation, IProductIdentifierRepository identifiers)
    {
        _mediator = mediator;
        _correlation = correlation;
        _identifiers = identifiers;
    }

    [HttpGet("products/{itemId}")]
    public async Task<IActionResult> GetProduct(string itemId, CancellationToken cancellationToken) =>
        Answer(await _mediator.Send(new GetProductMasterProductQuery(itemId), cancellationToken));

    [HttpGet("skus/{skuId}")]
    public async Task<IActionResult> GetSku(string skuId, [FromQuery] string? level, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(new GetProductMasterSkuQuery(skuId, level), cancellationToken);
        // MOD-0290-FU07 DL-1 (pack §16): the answered SKU's ledger GTINs as identifiers[] — read only for a SKU the query
        // already found in this tenant and scope; with none, the field is not written.
        if (response.IsSuccessful && response.Data is { } body
            && Guid.TryParseExact((string?)body["skuId"], "D", out var id)
            && ((string?)body["skuLevel"]) switch
            {
                ProductMasterContract.LevelItem => ProductIdentifierTargetKind.Item,
                ProductMasterContract.LevelLsku => ProductIdentifierTargetKind.Lsku,
                ProductMasterContract.LevelFinishedGood => ProductIdentifierTargetKind.FinishedGood,
                _ => (ProductIdentifierTargetKind?)null
            } is { } kind)
            ProductMasterContract.WithIdentifiers(body, await _identifiers.GetOfTargetAsync(kind, id, cancellationToken));
        return Answer(response);
    }

    /// <summary>MOD-0290-FU07 DL-1 (AK-7, contract draft.17 <c>resolveGtin</c>): GTIN → record and packaging level.</summary>
    [HttpGet("identifiers/{gtin}")]
    public async Task<IActionResult> ResolveGtin(string gtin, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(new ResolveGtinQuery(gtin), cancellationToken);
        return Answer(response.IsSuccessful && response.Data is { } view
            ? Response<JsonObject>.Success(ProductMasterContract.GtinResolution(view), 200)
            : Response<JsonObject>.Fail(response.Errors?.FirstOrDefault() ?? ProductMasterContract.Unavailable, response.StatusCode));
    }

    /// <summary>MOD-0290-FU07 DL-1 (contract draft.17 <c>listGs1CompanyPrefixes</c>): the active GS1 company prefixes.</summary>
    [HttpGet("gs1-company-prefixes")]
    public async Task<IActionResult> ListGs1CompanyPrefixes(CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(new GetGs1CompanyPrefixListQuery(), cancellationToken);
        return Answer(response.IsSuccessful && response.Data is { } prefixes
            ? Response<JsonObject>.Success(ProductMasterContract.Gs1CompanyPrefixList(prefixes), 200)
            : Response<JsonObject>.Fail(response.Errors?.FirstOrDefault() ?? ProductMasterContract.Unavailable, response.StatusCode));
    }

    [HttpGet("skus/{skuId}/product")]
    public async Task<IActionResult> ResolveSkuProduct(
        string skuId, [FromQuery] string? level, CancellationToken cancellationToken) =>
        Answer(await _mediator.Send(new GetProductMasterSkuProductQuery(skuId, level), cancellationToken));

    [HttpGet("skus/{skuId}/uom")]
    public async Task<IActionResult> GetSkuUom(string skuId, [FromQuery] string? level, CancellationToken cancellationToken) =>
        Answer(await _mediator.Send(new GetProductMasterSkuUomQuery(skuId, level), cancellationToken));

    [HttpGet("items/{itemId}")]
    public async Task<IActionResult> GetMaterialItem(string itemId, CancellationToken cancellationToken) =>
        Answer(await _mediator.Send(new GetProductMasterItemQuery(itemId), cancellationToken));

    [HttpGet("stockable-items")]
    public async Task<IActionResult> SearchStockableItems(
        [FromQuery] string? q,
        [FromQuery] string? skuLevel,
        [FromQuery] string? materialType,
        [FromQuery] string? status,
        [FromQuery] string? page,
        [FromQuery] string? pageSize,
        CancellationToken cancellationToken) =>
        Answer(await _mediator.Send(
            new SearchProductMasterStockableItemsQuery(q, skuLevel, materialType, status, page, pageSize),
            cancellationToken));

    [HttpPost("skus/bulk-read")]
    public async Task<IActionResult> BulkReadSkus(CancellationToken cancellationToken) =>
        await BodyAsync(cancellationToken) is { } body
            ? Answer(await _mediator.Send(new BulkReadProductMasterSkusQuery(body), cancellationToken))
            : TooLarge();

    [HttpPost("validate")]
    public async Task<IActionResult> ValidateRefs(CancellationToken cancellationToken) =>
        await BodyAsync(cancellationToken) is { } body
            ? Answer(await _mediator.Send(new ValidateProductMasterRefsQuery(body), cancellationToken))
            : TooLarge();

    /// <summary>
    /// The body as text (a malformed one answers the contract's 400, not a framework binding error), read up to
    /// <see cref="ProductMasterContract.MaximumBodyBytes"/> — S4 FIX1 (R5): a declared or a streamed body past it is null
    /// (413), never read to the end into memory. Kestrel's own default (30 MB) is not the limit here.
    /// </summary>
    private async Task<string?> BodyAsync(CancellationToken cancellationToken)
    {
        if (Request.ContentLength > ProductMasterContract.MaximumBodyBytes) return null;
        // S4 FIX2 (M8): the 64 KB (+1) window is rented, not allocated per request; S4 FIX3: returned cleared, so a
        // request body never stays readable in the shared pool.
        var limit = ProductMasterContract.MaximumBodyBytes + 1;
        var buffer = System.Buffers.ArrayPool<byte>.Shared.Rent(limit);
        try
        {
            var length = 0;
            int read;
            while (length < limit
                   && (read = await Request.Body.ReadAsync(buffer.AsMemory(length, limit - length), cancellationToken)) > 0)
                length += read;
            return length > ProductMasterContract.MaximumBodyBytes ? null : Encoding.UTF8.GetString(buffer, 0, length);
        }
        finally
        {
            System.Buffers.ArrayPool<byte>.Shared.Return(buffer, clearArray: true);
        }
    }

    private IActionResult TooLarge() => Json(StatusCodes.Status413PayloadTooLarge, ProductMasterContract.Error(
        ProductMasterContract.RequestTooLarge, ProductMasterContract.Message(ProductMasterContract.RequestTooLarge),
        _correlation.CorrelationId));

    private IActionResult Answer(Response<JsonObject> response)
    {
        if (response.IsSuccessful && response.Data is { } body)
            return Json(response.StatusCode, body);
        var code = response.Errors?.FirstOrDefault() ?? ProductMasterContract.Unavailable;
        var status = response.StatusCode is >= 400 and < 600 ? response.StatusCode : 500;
        return Json(status, ProductMasterContract.Error(code, ProductMasterContract.Message(code), _correlation.CorrelationId));
    }

    private static ContentResult Json(int status, JsonObject body) => new()
    {
        StatusCode = status,
        ContentType = "application/json; charset=utf-8",
        Content = body.ToJsonString()
    };
}
