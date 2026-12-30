
namespace Diten.CrmService.Application.Features.Commercial.Pricing;

/// <summary>WP-VW-W6 W6-BE-b — MOD-0156 §4.6.3: the evaluation's reason codes (closed set; the client words them in seven
/// languages — the server never returns a sentence).</summary>
public static class PricingReasonCodes
{
    public const string DiscountSoftExceeded = "discount.soft-exceeded";
    public const string DiscountHardExceeded = "discount.hard-exceeded";
    public const string MfSoftExceeded = "mf.soft-exceeded";
    public const string MfHardExceeded = "mf.hard-exceeded";
    public const string CombinedSoftExceeded = "combined.soft-exceeded";
    public const string CombinedHardExceeded = "combined.hard-exceeded";
    public const string QuantityBelowMin = "quantity.below-min";
    public const string QuantitySoftExceeded = "quantity.soft-exceeded";
    public const string QuantityHardExceeded = "quantity.hard-exceeded";
    public const string SkuRetired = "sku.retired";
    public const string PriceSkuNotInList = "price.sku-not-in-list";
    public const string DiscountNotAllowedQuantityMode = "discount.not-allowed-quantity-mode";

    /// <summary>MOD-0156-FU03 §4.3 — the pharmacy's country is not known and a rule of some country would have been chosen over the
    /// applied one. The prefix is not a limit's (<c>discount</c>, <c>mf</c>, …): the approval screen puts those in the limit cells.</summary>
    public const string DestinationUnknown = "destination.unknown";

    public static readonly IReadOnlyList<string> All = new[]
    {
        DiscountSoftExceeded, DiscountHardExceeded, MfSoftExceeded, MfHardExceeded, CombinedSoftExceeded, CombinedHardExceeded,
        QuantityBelowMin, QuantitySoftExceeded, QuantityHardExceeded, SkuRetired, PriceSkuNotInList, DiscountNotAllowedQuantityMode,
        DestinationUnknown
    };
}

/// <summary>WP-VW-W6 W6-BE-b — MOD-0156 §13: the refusal codes (first element of a failed response's errors).</summary>
public static class PricingErrors
{
    public const string Invalid = "pricing_request_invalid";
    public const string NotFound = "pricing_not_found";
    public const string LegalEntityInvalid = "pricing_legal_entity_invalid";
    public const string MdmUnavailable = "pricing_mdm_unavailable";
    /// <summary>PL-CUR — the currency reference set (BRD <c>currency-minor-units</c>) cannot be read: 503, nothing written.</summary>
    public const string ReferenceUnavailable = "pricing_reference_data_unavailable";
    public const string SkuInvalid = "pricing_sku_invalid";
    public const string SkuRetired = "pricing_sku_retired";

    public const string PriceListOverlap = "price_list_overlap";
    public const string PriceListNotEditable = "price_list_not_editable";
    public const string PriceListItemInvalid = "price_list_item_invalid";
    public const string PriceListItemDuplicate = "price_list_item_duplicate";
    public const string PriceListEmpty = "price_list_empty";
    public const string PriceListNotPublished = "price_list_not_published";
    public const string PriceListSod = "price_list_sod";

    /// <summary>MOD-0156-FU04 — the list owner: not a live distributor / wholesaler account of the tenant, or its distributor cannot
    /// be found (400 on a write; 409 when the list is sent or approved, §4.6.2).</summary>
    public const string PriceListSellerInvalid = "price_list_seller_invalid";
    public const string PriceListSellerCountryMissing = "price_list_seller_country_missing";

    /// <summary>The owner's distributor is no longer the one stored on the list (§4.6.2).</summary>
    public const string PriceListSellerChanged = "price_list_seller_changed";

    /// <summary>An item was added, changed or removed after the list was sent for approval (§4.6.2).</summary>
    public const string PriceListItemsChanged = "price_list_items_changed";

    /// <summary>The accounts or their relationships cannot be read: 503, nothing written.</summary>
    public const string AccountDataUnavailable = "pricing_account_data_unavailable";

    /// <summary>The workflow took the approval, but the list is not published yet: its round stays open and the next read applies it.</summary>
    public const string PriceListApprovalPending = "price_list_approval_pending";

    public const string ImportInvalid = "price_list_import_invalid";
    public const string ImportNotOpen = "price_list_import_not_open";
    public const string ImportNothingMatched = "price_list_import_nothing_matched";

    public const string RuleLimitsInvalid = "pricing_rule_limits_invalid";
    public const string RuleOverlap = "pricing_rule_overlap";
    public const string RuleNotEditable = "pricing_rule_not_editable";
    public const string RuleNotActive = "pricing_rule_not_active";
    public const string RuleOpenDraftExists = "pricing_rule_open_draft_exists";
    public const string RuleSod = "pricing_rule_sod";
    public const string SegmentNotEnabled = "pricing_segment_not_enabled";

    /// <summary>MOD-0156-FU03 §12 — the destination country is not a published code of the BRD set <c>country</c>.</summary>
    public const string DestinationInvalid = "pricing_destination_invalid";

    /// <summary>MOD-0156-FU03 §12 — not a live distributor / wholesaler account of the tenant that sells in its own name.</summary>
    public const string DistributorInvalid = "pricing_distributor_invalid";
    public const string CostBearerInvalid = "pricing_cost_bearer_invalid";

    /// <summary>MOD-0156-FU03 §12 — the request is valid, but the write gate (<see cref="IPricingScopedRuleSettings"/>) is closed.</summary>
    public const string DestinationNotEnabled = "pricing_destination_not_enabled";
    public const string DistributorNotEnabled = "pricing_distributor_not_enabled";
    public const string CostBearerNotEnabled = "pricing_cost_bearer_not_enabled";

    public const string FxRateDuplicate = "fx_rate_duplicate";
    public const string FxRateInvalid = "fx_rate_invalid";

    public const string Stale = "pricing_stale_version";
}

/// <summary>WP-VW-W6 W6-BE-b — every write command of MOD-0156 is audited (F8-b: <c>CrmCentralAudit</c>; category Crm, approval-task
/// module MOD-0156; §20.3 AÇIK-2 "denetim kayıtlarını yapalım").</summary>
public static class PricingAudit
{
    public const string SourceModule = "MOD-0156";
    public const string PriceListEntity = "PriceList";
    public const string PriceListImportEntity = "PriceListImport";
    public const string PricingRuleEntity = "PricingRule";
    public const string FxRateEntity = "FxRate";
}
