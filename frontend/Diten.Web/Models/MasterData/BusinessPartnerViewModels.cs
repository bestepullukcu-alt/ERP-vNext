namespace Diten.Web.Models.MasterData;

// MOD-0049-FU01 DL-2 — the Business Partner screen's models. Written against BUSINESS-PARTNER-READ 1.0.0
// (docs/analysis/contracts/business-partner-read.md). No model here carries a tenant id: the tenant is resolved on the
// server, in MDM, from the signed-in user.

/// <summary>BUSINESS-PARTNER-READ operation 2 — one partner as MDM returns it.</summary>
public sealed class BusinessPartnerDetailViewModel
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string LegalName { get; set; } = string.Empty;
    public string ShortName { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
    public string CountryCode { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string? TaxNumberMasked { get; set; }
    public string Status { get; set; } = string.Empty;
    public List<BusinessPartnerRoleViewModel> Roles { get; set; } = [];
    public int Version { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }

    /// <summary>Clear for a holder of mdm.business-partners.update, masked for everyone else (see <see cref="IsTaxNumberMasked"/>).</summary>
    public string? TaxNumber { get; set; }
    public bool IsTaxNumberMasked { get; set; }
    public BusinessPartnerAddressViewModel Address { get; set; } = new();
    public List<BusinessPartnerContactViewModel> Contacts { get; set; } = [];
    public string? StatusReason { get; set; }
    public DateTimeOffset? StatusChangedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }

    public bool IsActive => string.Equals(Status, BusinessPartnerVocabulary.StatusActive, StringComparison.Ordinal);
}

public sealed class BusinessPartnerAddressViewModel
{
    public string? CountryCode { get; set; }
    public string? City { get; set; }
    public string? District { get; set; }
    public string? AddressLine { get; set; }
    public string? PostalCode { get; set; }
}

public sealed class BusinessPartnerContactViewModel
{
    public Guid? ContactId { get; set; }
    public string? Type { get; set; }
    public string? Name { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
}

public sealed class BusinessPartnerRoleViewModel
{
    public string Role { get; set; } = string.Empty;
    public DateTimeOffset AssignedAt { get; set; }
}

/// <summary>The Details page: the partner and what the signed-in reader may do with it.</summary>
public sealed class BusinessPartnerPageViewModel
{
    public BusinessPartnerDetailViewModel Partner { get; set; } = new();
    public bool CanUpdate { get; set; }
    public bool CanDeactivate { get; set; }
    public bool CanActivate { get; set; }
}

/// <summary>
/// The Create / Edit page. The form itself is sent by form.js to the same-origin proxy as JSON; this model only fills the
/// page. There is no Code input (the code is given by the record-code service and never changes) and, on edit, no role
/// choice (roles are given on create — C-5).
/// </summary>
public sealed class BusinessPartnerFormViewModel
{
    public bool IsEdit { get; set; }

    /// <summary>True when the record could not be offered for editing: it is inactive (read-only, K-10).</summary>
    public bool IsInactive { get; set; }
    public BusinessPartnerDetailViewModel Partner { get; set; } = new();
}

/// <summary>The words MDM's contract uses for a partner's status, roles and contact types.</summary>
public static class BusinessPartnerVocabulary
{
    public const string StatusActive = "Active";
    public const string StatusInactive = "Inactive";

    public static readonly IReadOnlyList<string> Statuses = [StatusActive, StatusInactive];

    /// <summary>v1 has exactly one role (pack §4.5).</summary>
    public static readonly IReadOnlyList<string> Roles = ["ThirdPartyLogistics"];

    public static readonly IReadOnlyList<string> ContactTypes = ["Integration", "Operations", "Finance", "Other"];

    public const int MaxContacts = 10;
    public const int ReasonMinLength = 10;
    public const int ReasonMaxLength = 500;
}

/// <summary>
/// The refusal codes MDM answers with on the business partner endpoints (BusinessPartnerErrorCodes — 19). The screen's
/// sentence for a code is the resource <c>Error.{CODE}</c> in seven languages; a test holds this list equal to MDM's.
/// </summary>
public static class BusinessPartnerErrorKeys
{
    public const string Prefix = "Error.";

    public static readonly IReadOnlyList<string> Codes =
    [
        "MDM_BP_NOT_FOUND",
        "MDM_BP_SHORT_NAME_DUPLICATE",
        "MDM_BP_TAX_NUMBER_DUPLICATE",
        "MDM_BP_EXPECTED_VERSION_REQUIRED",
        "MDM_BP_VERSION_CONFLICT",
        "MDM_BP_INACTIVE",
        "MDM_BP_ALREADY_ACTIVE",
        "MDM_BP_ALREADY_INACTIVE",
        "MDM_BP_REASON_REQUIRED",
        "MDM_BP_ROLE_UNKNOWN",
        "MDM_BP_STATUS_UNKNOWN",
        "MDM_BP_ROLES_REQUIRED",
        "MDM_BP_CONTACT_INVALID",
        "MDM_BP_RECORD_CODE_UNAVAILABLE",
        "RECORD_CODE_PERMISSION_MISSING",
        "MDM_BP_VALIDATION_FAILED",
        "EXPORT_TOO_LARGE",
        "MDM_BP_STORE_UNAVAILABLE",
        "MDM_BP_UNEXPECTED_ERROR"
    ];

    public static string KeyOf(string code) => Prefix + code;
}
