using Diten.CrmService.Application.Features.Commercial.PreOrders;
using Microsoft.Extensions.Configuration;

namespace Diten.CrmService.Infrastructure.Commercial;

/// <summary>MOD-0168-FU02 §4.2 — <c>Commercial:PreOrders:SellerListSelectionEnabled</c>, read once at start. Only <c>true</c> opens the
/// gate: a missing or unreadable value keeps it closed (the safe side), so the service still starts.</summary>
public sealed class ConfigurationPreOrderPriceSourceSettings : IPreOrderPriceSourceSettings
{
    public const string Key = "Commercial:PreOrders:SellerListSelectionEnabled";

    public ConfigurationPreOrderPriceSourceSettings(IConfiguration configuration)
        => SellerListSelectionEnabled = bool.TryParse(configuration[Key], out var enabled) && enabled;

    public bool SellerListSelectionEnabled { get; }
}
