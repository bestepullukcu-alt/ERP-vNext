using System.Text.RegularExpressions;
using Diten.Web.Services.Navigation;
using Microsoft.AspNetCore.Html;

namespace Diten.Web.Services.Help;

/// <summary>
/// WP-UX-HELP-PANEL-02 — what the "?" help panel needs that is NOT language: which pages relate to which (and the icon
/// of each link), and the icon of each step. One place, keyed by the stable page code (<c>Nav.Page.{CODE}</c>); the
/// words stay in <c>PageHelpResource</c>.
/// </summary>
public static class PageHelpCatalog
{
    /// <summary>The icon a step gets when the catalog names none for it.</summary>
    public const string DefaultStepIcon = "bx-right-arrow-circle";

    private static readonly IReadOnlyDictionary<string, IReadOnlyList<RelatedPage>> Related =
        new Dictionary<string, IReadOnlyList<RelatedPage>>(StringComparer.Ordinal)
        {
            ["USERS"] = [new("USERROLES", "bx-shield-quarter"), new("ROLES", "bx-id-card")],
            ["ROLES"] = [new("ROLEPERMISSIONS", "bx-key"), new("USERROLES", "bx-shield-quarter")],
            ["ROLEPERMISSIONS"] = [new("ROLES", "bx-id-card"), new("USERROLES", "bx-shield-quarter")],
            ["USERROLES"] = [new("USERS", "bx-user"), new("ROLES", "bx-id-card")],
            // MOD-0178 DL-3 (pack §24): the two S1 warehouse screens point at each other; putaway also at the stock ledger it moves
            ["PUTAWAYTASKS"] = [new("WAREHOUSELOCATIONROLES", "bx-map-pin"), new("STOCKLEDGER", "bx-book-content")],
            ["WAREHOUSELOCATIONROLES"] = [new("PUTAWAYTASKS", "bx-package")],
            // MOD-0178 DL-6 (pack §24): the S2 screens — a link is drawn only once its page is in the reader's menu (WAREHOUSEEXCEPTIONS comes with
            // DL-7; PACKINGSTATION is not a menu page, it opens from a pick task or an outbound)
            ["OUTBOUNDSHIPMENTS"] = [new("PICKTASKS", "bx-cart-download"), new("WAREHOUSEEXCEPTIONS", "bx-error-alt")],
            ["PICKTASKS"] = [new("PACKINGSTATION", "bx-package")],
            // MOD-0181 DL-4 (pack §25): the dashboard and the variance trace point at each other (the count sheet opens from a count, not the menu)
            ["CYCLECOUNTS"] = [new("COUNTVARIANCES", "bx-git-compare")],
            ["COUNTVARIANCES"] = [new("CYCLECOUNTS", "bx-list-check")],
            // MOD-0180 DL-4 (pack §25): the wave dashboard points at the planner and at the exception queue (the detail page opens from a wave)
            ["WAVES"] = [new("WAVEPLANNER", "bx-grid-alt"), new("WAVEEXCEPTIONS", "bx-bell")],
            // MOD-0182 DL-2 (pack §25): the scan monitor points at the devices its scans came from (SCANTRACE joins with DL-7)
            ["SCANEVENTS"] = [new("SCANDEVICES", "bx-mobile-alt")],
            // MOD-0182 DL-4 (pack §25): the label templates and the label prints point at each other
            ["LABELTEMPLATES"] = [new("LABELPRINTS", "bx-printer")],
            ["LABELPRINTS"] = [new("LABELTEMPLATES", "bx-purchase-tag")],
        };

    private static readonly IReadOnlyDictionary<string, IReadOnlyList<string>> StepIcons =
        new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
        {
            ["USERS"] = ["bx-filter-alt", "bx-user-plus", "bx-envelope", "bx-power-off", "bx-shield-quarter"],
            ["ROLES"] = ["bx-filter-alt", "bx-plus-circle", "bx-key", "bx-lock-alt"],
            ["ROLEPERMISSIONS"] = ["bx-id-card", "bx-filter-alt", "bx-check-square", "bx-x-circle", "bx-bar-chart-alt-2"],
            ["USERROLES"] = ["bx-user", "bx-filter-alt", "bx-user-check", "bx-user-minus"],
            ["ITEMS"] = ["bx-filter-alt", "bx-plus-circle", "bx-send", "bx-transfer-alt", "bx-help-circle"],
            // WP-SYNC-144 W-UXH — the CRM tenant pages of W3 / W4 / W3E (BL-642 + the two W3E pages)
            ["VISITEVIDENCESETTINGS"] = ["bx-layer", "bx-slider-alt", "bx-history", "bx-time-five", "bx-task"],
            ["CRMVISITEVIDENCEFLAGS"] = ["bx-calendar", "bx-filter-alt", "bx-bar-chart-alt-2", "bx-show", "bx-group"],
            ["CRMVISITQRCODES"] = ["bx-filter-alt", "bx-qr", "bx-printer", "bx-block", "bx-slider-alt"],
            // WP-VW-W5 W5-WEB — the sent visit e-mails
            ["CRMVISITNOTIFICATIONS"] = ["bx-calendar", "bx-filter-alt", "bx-user-check", "bx-envelope-open", "bx-cog"],
            // WP-VW-W6 W6-WEB-a — the pharmacy pre-orders (COM-PREORDER-LIST / -FORM / -APPROVE / -SETTINGS)
            ["PREORDERS"] = ["bx-filter-alt", "bx-money", "bx-show", "bx-package"],
            ["COMPREORDERFORM"] = ["bx-capsule", "bx-error", "bx-pen", "bx-send"],
            ["COMPREORDERAPPROVE"] = ["bx-help-circle", "bx-bar-chart-alt-2", "bx-check-shield", "bx-link"],
            ["PREORDERSETTINGS"] = ["bx-user-check", "bx-time-five", "bx-purchase-tag-alt", "bx-hash"],
            // WP-VW-W6 W6-WEB-b — screen D (COMMERCIALPRICING = COM-PRICELIST-LIST and the pages of its tabs)
            ["COMMERCIALPRICING"] = ["bx-badge-check", "bx-plus-circle", "bx-tab", "bx-export"],
            ["COMPRICELISTFORM"] = ["bx-id-card", "bx-capsule", "bx-send", "bx-copy"],
            ["COMPRICELISTIMPORT"] = ["bx-spreadsheet", "bx-search-alt", "bx-transfer", "bx-send"],
            ["COMPRICINGRULELIST"] = ["bx-slider-alt", "bx-sort-up", "bx-revision", "bx-test-tube"],
            ["COMPRICINGRULEFORM"] = ["bx-key", "bx-edit-alt", "bx-calculator", "bx-send"],
            ["COMPRICINGTRIAL"] = ["bx-edit", "bx-play", "bx-badge-check", "bx-list-check"],
            ["COMPRICINGHISTORY"] = ["bx-filter-alt", "bx-transfer-alt", "bx-shield-quarter", "bx-show"],
            ["COMFXRATELIST"] = ["bx-plus-circle", "bx-edit-alt", "bx-lock-alt", "bx-calendar", "bx-detail"],
            ["CRMDOCTORINSIGHTTHRESHOLDS"] = ["bx-table", "bx-edit-alt", "bx-check-circle", "bx-plus-circle", "bx-history"],
            ["OBJECTIONRESPONSES"] = ["bx-filter-alt", "bx-plus-circle", "bx-send", "bx-check-shield", "bx-archive"],
            ["COMPETITORPRODUCTS"] = ["bx-filter-alt", "bx-plus-circle", "bx-user-voice", "bx-task", "bx-git-merge"],
            ["VISITWORKSPACE"] = ["bx-calendar-week", "bx-check-double", "bx-play-circle", "bx-send", "bx-calendar-x"],
            // WP-MVP1-FU-CLEAN2 (UXH-001): the MVP-1 pages — one icon per step, the same count as Help.{CODE}.Step{n}
            ["STOCKLEDGER"] = ["bx-filter-alt", "bx-bar-chart-alt-2", "bx-table", "bx-history", "bx-plus-circle"],
            ["STOCKLEDGERCREATE"] = ["bx-shuffle", "bx-cube", "bx-map-pin", "bx-calculator", "bx-check-circle"],
            ["STOCKMOVEMENTS"] = ["bx-filter-alt", "bx-table", "bx-undo", "bx-edit", "bx-plus-circle"],
            ["STOCKMOVEMENTCREATE"] = ["bx-shuffle", "bx-cube", "bx-map-alt", "bx-calculator", "bx-check-circle"],
            ["STOCKMOVEMENTEDIT"] = ["bx-history", "bx-edit", "bx-line-chart", "bx-undo", "bx-error"],
            ["STOCKMOVEMENTDETAILS"] = ["bx-check-circle", "bx-transfer-alt", "bx-user", "bx-package", "bx-arrow-back"],
            ["LOCATIONTREE"] = ["bx-sitemap", "bx-detail", "bx-plus-circle", "bx-grid", "bx-archive"],
            ["LOCATIONS"] = ["bx-search", "bx-table", "bx-plus-circle", "bx-edit", "bx-archive"],
            ["LOTS"] = ["bx-filter-alt", "bx-calendar-x", "bx-show", "bx-transfer", "bx-plus-circle"],
            ["LOTDETAILS"] = ["bx-info-circle", "bx-map-alt", "bx-history", "bx-transfer", "bx-git-branch"],
            ["LOTCREATE"] = ["bx-cube", "bx-hash", "bx-calendar", "bx-buildings", "bx-save"],
            ["LOTEDIT"] = ["bx-lock", "bx-message-square-edit", "bx-calendar", "bx-git-compare", "bx-save"],
            ["LOTMOVEMENTS"] = ["bx-search", "bx-filter-alt", "bx-list-ul", "bx-receipt", "bx-barcode"],
            ["SERIALS"] = ["bx-search", "bx-filter-alt", "bx-map-pin", "bx-show", "bx-history"],
            ["LOTTRACE"] = ["bx-search", "bx-target-lock", "bx-git-branch", "bx-show", "bx-error-circle"],
            ["LOTMIGRATION"] = ["bx-bar-chart-alt-2", "bx-check-double", "bx-link", "bx-plus-circle", "bx-transfer-alt"],
            ["QUARANTINEQUEUE"] = ["bx-buildings", "bx-filter-alt", "bx-shield-quarter", "bx-show", "bx-check-shield"],
            ["QUARANTINEDETAILS"] = ["bx-detail", "bx-search-alt", "bx-edit-alt", "bx-check-shield", "bx-git-branch"],
            ["QUARANTINEDECIDE"] = ["bx-check-shield", "bx-list-check", "bx-message-square-detail", "bx-pen", "bx-send"],
            ["DECISIONSUBMIT"] = ["bx-detail", "bx-send", "bx-x"],
            ["BLOCKEDSTOCK"] = ["bx-filter-alt", "bx-block", "bx-check-double", "bx-transfer", "bx-lock-open"],
            ["BLOCKEDDISPOSITION"] = ["bx-transfer", "bx-package", "bx-transfer-alt", "bx-send"],
            ["RETESTQUEUE"] = ["bx-time-five", "bx-search", "bx-shield-quarter", "bx-right-arrow-alt"],
            ["QUARANTINESETTINGS"] = ["bx-slider-alt", "bx-user-check", "bx-archive", "bx-save", "bx-purchase-tag"],
            ["EXPIRYDASHBOARD"] = ["bx-filter-alt", "bx-grid-alt", "bx-calendar-x", "bx-bar-chart", "bx-error-alt"],
            ["EXPIRYAPPROACHING"] = ["bx-filter-alt", "bx-calendar-exclamation", "bx-error-alt", "bx-download"],
            ["EXPIREDSTOCK"] = ["bx-filter-alt", "bx-calendar-x", "bx-error-alt", "bx-shield-quarter", "bx-download"],
            ["FEFOORDER"] = ["bx-package", "bx-calculator", "bx-sort-up", "bx-block"],
            ["EXPIRYEXCEPTIONS"] = ["bx-list-ul", "bx-filter-alt", "bx-time-five", "bx-chevron-right", "bx-plus"],
            ["EXPIRYEXCEPTIONDETAILS"] = ["bx-info-circle", "bx-message-dots", "bx-user-check", "bx-check-shield", "bx-lock-alt"],
            ["EXPIRYPOLICY"] = ["bx-calendar", "bx-slider-alt", "bx-save", "bx-package", "bx-history"],
            ["EXPIRYEVIDENCE"] = ["bx-calendar", "bx-show", "bx-download", "bx-check-shield"],
            ["RECALLDASHBOARD"] = ["bx-buildings", "bx-grid-alt", "bx-bar-chart-alt-2", "bx-time-five", "bx-list-ul"],
            ["RECALLTRACE"] = ["bx-search-alt", "bx-transfer-alt", "bx-sitemap", "bx-error-alt"],
            ["RECALLCASES"] = ["bx-check-circle", "bx-filter-alt", "bx-timer", "bx-link-external"],
            ["RECALLCASEDETAILS"] = ["bx-sitemap", "bx-check-double", "bx-buildings", "bx-store", "bx-check-shield"],
            ["RECALLDRILLS"] = ["bx-calendar-plus", "bx-user-check", "bx-play", "bx-list-check", "bx-pen"],
            ["RECALLEVIDENCE"] = ["bx-target-lock", "bx-show", "bx-download", "bx-history"],
            ["RECALLSETTINGS"] = ["bx-slider-alt", "bx-save", "bx-history"],
            ["ESIGNREQUESTS"] = ["bx-filter-alt", "bx-time-five", "bx-pen", "bx-x-circle", "bx-link-external"],
            ["ESIGNVERIFICATION"] = ["bx-search", "bx-check-shield", "bx-refresh", "bx-block"],
            ["ESIGNAUDITEXPORT"] = ["bx-filter-alt", "bxs-file-pdf", "bx-download", "bx-history"],
            ["ESIGNMYSIGNATURE"] = ["bx-id-card", "bx-pen", "bx-lock-alt", "bx-time-five", "bx-history"],
            ["ESIGNPOLICY"] = ["bx-buildings", "bx-git-branch", "bx-list-check", "bx-key", "bx-save"],
            ["ESIGNMEANINGS"] = ["bx-filter-alt", "bx-plus", "bx-edit", "bx-toggle-right"],
            ["ESIGNSAMPLEAPPROVALS"] = ["bx-filter-alt", "bx-zoom-in", "bx-check", "bx-x", "bx-lock-alt"],
            // MOD-0178 DL-3 (pack §24, UXH-001): no tour — the two S1 warehouse screens
            ["PUTAWAYTASKS"] = ["bx-package", "bx-barcode-reader", "bx-check-circle", "bx-refresh"],
            ["WAREHOUSELOCATIONROLES"] = ["bx-map-pin", "bx-purchase-tag-alt", "bx-check-shield"],
            // MOD-0178 DL-6 (pack §24, UXH-001): no tour — the S2 screens
            // MOD-0178-FU01 DL-1 (FU01 pack §25): 2 lines in the side panel, 3 preview / lot change, 4 the recipient by hand, 5 save
            ["OUTBOUNDSHIPMENTS"] = ["bx-buildings", "bx-list-plus", "bx-sort-up", "bx-user-pin", "bx-save"],
            ["PICKTASKS"] = ["bx-user-plus", "bx-transfer", "bx-package"],
            ["PACKINGSTATION"] = ["bx-box", "bx-ruler", "bx-lock-alt"],
            // MOD-0178 DL-7 (pack §24, UXH-001): no tour — the S3 monitoring screens
            ["WAREHOUSEEXCEPTIONS"] = ["bx-filter-alt", "bx-link-external"],
            ["WAREHOUSEACTIVITY"] = ["bx-calendar", "bx-link-external"],
            ["WAREHOUSEINTEGRATION"] = ["bx-grid-alt"],
            // MOD-0181 DL-4 (pack §25, UXH-001): no tour — cycle counting
            ["CYCLECOUNTS"] = ["bx-map-pin", "bx-camera", "bx-list-check", "bx-send"],
            ["COUNTSHEET"] = ["bx-grid-alt", "bx-plus-circle", "bx-send"],
            ["COUNTVARIANCES"] = ["bx-search-alt", "bx-check-shield", "bx-refresh", "bx-book-content"],
            // MOD-0181 DL-5 (pack §25, UXH-001): no tour — the Evidence Pack
            ["COUNTEVIDENCE"] = ["bx-export", "bx-download"],
            // MOD-0180 DL-4 (pack §25, UXH-001): no tour — wave planning
            ["WAVES"] = ["bx-buildings", "bx-plus-circle", "bx-bulb", "bx-play-circle"],
            ["WAVEDETAIL"] = ["bx-line-chart", "bx-task", "bx-history"],
            ["WAVEPLANNER"] = ["bx-pointer", "bx-plus", "bx-error"],
            ["WAVEEXCEPTIONS"] = ["bx-search-alt", "bx-check-shield", "bx-link-external"],
            ["WAVEKPIS"] = ["bx-calendar", "bx-download"],
            // MOD-0182 DL-2 (pack §25, UXH-001): no tour — barcode / RFID
            ["SCANEVENTS"] = ["bx-calendar", "bx-filter-alt", "bx-show"],
            ["SCANDEVICES"] = ["bx-check-shield", "bx-battery", "bx-block"],
            ["BARCODESETTINGS"] = ["bx-slider-alt", "bx-lock-alt"],
            ["SUPERVISORPIN"] = ["bx-key", "bx-refresh"],
            ["LABELTEMPLATES"] = ["bx-purchase-tag", "bx-list-check", "bx-show"],
            ["LABELPRINTS"] = ["bx-purchase-tag", "bx-map-pin", "bx-show", "bx-printer"],
        };

    /// <summary>The icon of step <paramref name="step"/> (1-based) of a page, or <see cref="DefaultStepIcon"/>.</summary>
    public static string StepIcon(string? pageCode, int step) =>
        pageCode is not null && StepIcons.TryGetValue(pageCode, out var icons) && step >= 1 && step <= icons.Count
            ? icons[step - 1]
            : DefaultStepIcon;

    /// <summary>
    /// The related pages the reader can open: listed for this page, in the menu (so the address is the menu's), and
    /// either free or held (<paramref name="holds"/> — the same rule as the menu). Catalog order.
    /// </summary>
    public static IReadOnlyList<RelatedLink> RelatedFor(
        string? pageCode, IReadOnlyDictionary<string, MenuPage> menu, Func<string, bool> holds)
    {
        if (pageCode is null || !Related.TryGetValue(pageCode, out var related))
        {
            return [];
        }

        return related
            .Where(r => menu.TryGetValue(r.Code, out var page)
                && (string.IsNullOrWhiteSpace(page.RequiredPermission) || holds(page.RequiredPermission!)))
            .Select(r => new RelatedLink(r.Code, menu[r.Code].RoutePath, r.Icon))
            .ToList();
    }

    /// <summary>The codes a page relates to, whether or not the reader can open them (for the resx guard).</summary>
    public static IReadOnlyDictionary<string, IReadOnlyList<string>> RelatedCodes =>
        Related.ToDictionary(p => p.Key, p => (IReadOnlyList<string>)p.Value.Select(r => r.Code).ToList(), StringComparer.Ordinal);

    // A button or field name in the text: “…” (en, tr, zh) or «…» / « … » (fr, es, ar, ru).
    private static readonly Regex Quoted = new("“([^”]{1,80})”|«\\u00A0?\\s?([^»]{1,80}?)\\s?\\u00A0?»", RegexOptions.CultureInvariant);

    /// <summary>
    /// A step's text with every quoted button / field name drawn as a small label. Every piece of the resx text is
    /// HTML-encoded on write (it is never markup, a "&lt;script&gt;" stays text); only the label span is this method's.
    /// </summary>
    public static IHtmlContent Labelled(string? text)
    {
        var builder = new HtmlContentBuilder();
        if (string.IsNullOrEmpty(text))
        {
            return builder;
        }

        var at = 0;
        foreach (Match match in Quoted.Matches(text))
        {
            builder.Append(text[at..match.Index]);
            builder.AppendHtml("<span class=\"diten-help-ui\">");
            builder.Append(match.Groups[1].Success ? match.Groups[1].Value : match.Groups[2].Value);
            builder.AppendHtml("</span>");
            at = match.Index + match.Length;
        }

        builder.Append(text[at..]);
        return builder;
    }
}

/// <summary>A page another page's help points to, and the icon of that link.</summary>
public sealed record RelatedPage(string Code, string Icon);

/// <summary>A related page the reader can open: its code (the name is <c>Nav.Page.{Code}</c>), its address, its icon.</summary>
public sealed record RelatedLink(string Code, string RoutePath, string Icon);
