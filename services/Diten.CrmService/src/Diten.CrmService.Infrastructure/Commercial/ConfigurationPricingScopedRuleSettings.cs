using Diten.CrmService.Application.Features.Commercial.Pricing;
using Microsoft.Extensions.Configuration;

namespace Diten.CrmService.Infrastructure.Commercial;

/// <summary>MOD-0156-FU03 §12 — <c>Commercial:Pricing:ScopedRuleWritesEnabled</c>, read once at start. Only <c>true</c> opens the gate:
/// a missing or unreadable value keeps it closed (the safe side), so the service still starts.</summary>
public sealed class ConfigurationPricingScopedRuleSettings : IPricingScopedRuleSettings
{
    public const string Key = "Commercial:Pricing:ScopedRuleWritesEnabled";

    public ConfigurationPricingScopedRuleSettings(IConfiguration configuration)
        => ScopedRuleWritesEnabled = bool.TryParse(configuration[Key], out var enabled) && enabled;

    public bool ScopedRuleWritesEnabled { get; }
}
