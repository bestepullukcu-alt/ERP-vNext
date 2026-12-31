namespace Diten.CrmService.Application.Features.Commercial.Pricing;

/// <summary>
/// MOD-0156-FU03 §12 — the ONE write gate of the rules' new choices: a destination country, a distributor and "the distributor
/// bears the cost". Closed until the order and the screens know them; it stops only NEW choices — a rule that already has them is
/// evaluated, revised, approved and retired as usual. Checked after every other check, right before the write.
/// </summary>
public interface IPricingScopedRuleSettings
{
    bool ScopedRuleWritesEnabled { get; }
}
