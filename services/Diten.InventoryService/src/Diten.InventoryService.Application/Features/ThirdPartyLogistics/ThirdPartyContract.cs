namespace Diten.InventoryService.Application.Features.ThirdPartyLogistics;

/// <summary>
/// 3PL-BUNDLE v1 (draft <c>docs/analysis/contracts/drafts/3pl-bundle-v1-proposal.md</c>, owner MOD-0179) — the constants DL-1 serves: the
/// module id, idempotency-key bounds, paging, the business-partner role and the <c>operationId</c>s stored as <c>RequestOp</c> on the
/// command idempotency records (pack §4.8).
/// </summary>
public static class ThirdPartyContract
{
    public const string ModuleId = "MOD-0179";

    public const string ContractVersion = "v1";

    public const string AcceptLanguageHeader = "Accept-Language";

    public const int MinIdempotencyKeyLength = 8;
    public const int MaxIdempotencyKeyLength = 100;

    public const int DefaultPageSize = 25;
    public const int MaxPageSize = 200;
    public const int MaxSearchLength = 100;

    /// <summary>The MOD-0049-FU01 role a business partner needs to be linked as a 3PL partner (pack §4.1, §4.10).</summary>
    public const string BusinessPartnerRole = "ThirdPartyLogistics";

    /// <summary>The MOD-0049-FU01 status a business partner needs to be linked.</summary>
    public const string BusinessPartnerActive = "Active";

    /// <summary>Draft §3.1 <c>masterData</c>.</summary>
    public const string MasterDataAvailable = "Available";
    public const string MasterDataUnavailable = "Unavailable";

    // 3PL-BUNDLE operationIds of the DL-1 writes (draft §4.1)
    public const string OpCreatePartner = "createThirdPartyPartner";
    public const string OpUpdatePartner = "updateThirdPartyPartner";
    public const string OpSuspendPartner = "suspendThirdPartyPartner";
    public const string OpActivatePartner = "activateThirdPartyPartner";
    public const string OpUpdateThresholds = "updateThirdPartyThresholds";
    public const string OpCreateChannel = "createThirdPartyChannel";
    public const string OpUpdateChannel = "updateThirdPartyChannel";
    public const string OpCloseChannel = "closeThirdPartyChannel";
    public const string OpOpenChannel = "openThirdPartyChannel";
    public const string OpCreateMapping = "createThirdPartyMapping";
    public const string OpUpdateMapping = "updateThirdPartyMapping";
    public const string OpDeactivateMapping = "deactivateThirdPartyMapping";
}
