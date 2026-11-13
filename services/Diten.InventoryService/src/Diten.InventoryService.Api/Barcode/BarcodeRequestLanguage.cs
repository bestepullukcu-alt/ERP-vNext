using Diten.InventoryService.Application.Features.Barcode;
using Diten.InventoryService.Application.Features.Barcode.Ports;

namespace Diten.InventoryService.Api.Barcode;

/// <summary>
/// <see cref="IBarcodeRequestLanguage"/> over the request in flight (pack §8.16, AC-28): the raw <c>Accept-Language</c> header. Outside a
/// request there is none (English).
/// </summary>
public sealed class BarcodeRequestLanguage(IHttpContextAccessor http) : IBarcodeRequestLanguage
{
    public string? Current => http.HttpContext?.Request.Headers[BarcodeContract.AcceptLanguageHeader].ToString() is { Length: > 0 } value ? value : null;
}
