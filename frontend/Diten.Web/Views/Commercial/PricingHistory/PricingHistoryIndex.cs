namespace Diten.Web.Views.Commercial.PricingHistory;

/// <summary>
/// Localization marker for the page's OWN words on screen D's change history tab (MOD-0156 §5: a page resource per list
/// module; tenant module: 7 languages). Today it holds the sentence under the page title (PageDescription — UIC CI-3); every
/// other word of the screen stays in the shared <see cref="Diten.Web.Views.Commercial.Pricing.PricingIndex"/>.
/// </summary>
public sealed class PricingHistoryIndex
{
    public static readonly string[] ViewKeys = ["PageDescription"];
}
