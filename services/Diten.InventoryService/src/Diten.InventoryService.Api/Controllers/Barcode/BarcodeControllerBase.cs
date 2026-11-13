using Diten.InventoryService.Application.Common;
using Diten.InventoryService.Application.Features.Barcode.Services;
using Microsoft.AspNetCore.Mvc;

namespace Diten.InventoryService.Api.Controllers.Barcode;

/// <summary>
/// The plumbing the MOD-0182 controllers share (draft §1 rules 6–7): the idempotency key of header + body, the If-Match version and the
/// localized 400. No business rule and no route here — the routes are the three concrete controllers'.
/// </summary>
public abstract class BarcodeControllerBase : CustomBaseController
{
    protected BarcodeControllerBase(BarcodeSupport support) => Support = support;

    protected BarcodeSupport Support { get; }

    /// <summary>null = the key is fine; otherwise what is wrong with it.</summary>
    protected string? KeyError(string? body, out string key)
        => BarcodeSupport.KeyError(Request.Headers[InventoryContract.IdempotencyKeyHeader].ToString(), body, out key);

    /// <summary>The If-Match version (−1 = unreadable, never matches); null = the header is missing.</summary>
    protected int? IfMatch()
    {
        var header = Request.Headers[InventoryContract.IfMatchHeader].ToString();
        return string.IsNullOrWhiteSpace(header) ? null : BarcodeSupport.ExpectedVersion(header);
    }

    protected IActionResult Invalid(string? detail)
        => ContractFailure(StatusCodes.Status400BadRequest, InventoryErrorCodes.InvalidRequest,
            Support.Text(BarcodeText.ErrorKey(InventoryErrorCodes.InvalidRequest), detail ?? "The request is malformed."));
}
