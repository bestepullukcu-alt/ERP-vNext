using Diten.InventoryService.Application.Features.ThirdPartyLogistics;
using Diten.InventoryService.Application.Features.ThirdPartyLogistics.Ports;

namespace Diten.InventoryService.Api.ThirdPartyLogistics;

/// <summary>
/// <see cref="IThirdPartyRequestLanguage"/> over the request in flight (pack §3 "Dil", M-7): the raw <c>Accept-Language</c> header. Outside
/// a request there is none (English).
/// </summary>
public sealed class ThirdPartyRequestLanguage(IHttpContextAccessor http) : IThirdPartyRequestLanguage
{
    public string? Current => http.HttpContext?.Request.Headers[ThirdPartyContract.AcceptLanguageHeader].ToString() is { Length: > 0 } value ? value : null;
}
