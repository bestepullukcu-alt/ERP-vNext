namespace Diten.InventoryService.Application.Features.ThirdPartyLogistics.Ports;

/// <summary>The raw <c>Accept-Language</c> of the request in flight (pack §3 "Dil": error messages in the seven tenant languages); null outside a request.</summary>
public interface IThirdPartyRequestLanguage
{
    string? Current { get; }
}
