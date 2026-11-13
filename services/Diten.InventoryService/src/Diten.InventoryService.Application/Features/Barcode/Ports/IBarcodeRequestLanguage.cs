namespace Diten.InventoryService.Application.Features.Barcode.Ports;

/// <summary>
/// The language of the request in flight (pack §8.3, §8.16, AC-28): the raw <c>Accept-Language</c> value, or null. The text service maps it
/// to one of the seven languages; anything else is English.
/// </summary>
public interface IBarcodeRequestLanguage
{
    string? Current { get; }
}
