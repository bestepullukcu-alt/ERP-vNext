namespace Diten.CrmService.Application.Features.Account;

// UnfilteredTotal is the tenant-wide count ignoring the search term (DataTables recordsTotal); Total is the filtered
// count (recordsFiltered). UnfilteredTotal defaults to 0 for callers that do not populate it (server-side grids only).
// MOD-0149-FU02 (§3.6, §4.4) — Visibility (additive, last): the caller's row scope on the account / contact list; under it
// UnfilteredTotal is the SCOPED count (tenant + row visibility), never the tenant-wide one. Null for every other list.
public sealed record PagedResult<T>(IReadOnlyList<T> Items, long Total, int Page, int PageSize, long UnfilteredTotal = 0,
    ListVisibilityDto? Visibility = null);

/// <summary>MOD-0149-FU02 §4.4 — <c>territoryStatus</c> (assigned | unassigned), <c>companyScope</c> (none | resolved |
/// tenant_wide; per list) and <c>countries</c> (upper-case ISO-2, filled only when resolved).</summary>
public sealed record ListVisibilityDto(string TerritoryStatus, string CompanyScope, IReadOnlyList<string> Countries);

public sealed record AccountListItemDto(
    Guid Id,
    string AccountName,
    string AccountCode,
    string AccountType,
    string? AccountCategory,
    string Status,
    Guid? ParentAccountId,
    string? LogoDataUri = null,
    string? CountryRef = null,
    // Current (effective-now) territory coverage projected from MOD-0151 AccountTerritoryAssignment. Read-only;
    // MOD-0149 never persists territory on the Account master. Null when the account has no current assignment.
    // TerritoryNodeName carries every current node joined when an account is covered by more than one node.
    // TerritoryCountryScope is the primary current node's CountryCode (the grid's country-scope column/filter).
    Guid? TerritoryNodeId = null,
    string? TerritoryNodeCode = null,
    string? TerritoryNodeName = null,
    string? TerritoryCountryScope = null,
    // WP-VP-2B (mobile R1, additive) — the account's ACTIVE contacts: link not deleted, not ended / inactive
    // (case-insensitive), contact not soft-deleted — what /accounts/{id}/contacts lists as active. A count only.
    int ActiveContactCount = 0,
    // WP-CRM-MOBILE-REQ CRM-ACC-EDIT — the concurrency token an edit sends back as expectedVersion.
    int Version = 0);

public sealed record AccountExternalReferenceDto(
    Guid Id,
    string SourceSystem,
    string ExternalId,
    string? SourceEntity,
    string? DisplayName,
    string? Notes);

public sealed record AccountAttributeDto(string AttributeCode, string? Value);

/// <summary>Read-only coverage projection placeholder. MOD-0149 does NOT own/persist territory/zone.
/// When MOD-0151 is available it supplies Territory/Zone/MicroZone as a read-only projection (§3.1).</summary>
public sealed record CoverageSummaryDto(string Status, string Source)
{
    public static CoverageSummaryDto NotAvailable() => new("not-available", "MOD-0151");
}

public sealed record AccountDetailDto(
    Guid Id,
    string AccountName,
    string AccountCode,
    string AccountType,
    string? AccountCategory,
    Guid? ParentAccountId,
    string Status,
    string? CountryRef,
    string? CityRef,
    string? DistrictRef,
    string? AddressLine,
    double? Latitude,
    double? Longitude,
    string? ResponsiblePersonName,
    string? ResponsiblePersonPhone,
    string? ResponsiblePersonEmail,
    string? Notes,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt,
    IReadOnlyList<AccountExternalReferenceDto> ExternalReferences,
    IReadOnlyList<AccountAttributeDto> Attributes,
    string? LogoDataUri,
    // WP-CRM-MOBILE-REQ CRM-ACC-EDIT — the concurrency token an edit sends back as expectedVersion.
    int Version = 0);

public sealed record AccountOverviewDto(
    AccountDetailDto Account,
    Guid? ParentAccountId,
    IReadOnlyList<AccountListItemDto> Children,
    CoverageSummaryDto Coverage);

public sealed record AccountHierarchyNodeDto(
    Guid Id,
    string AccountName,
    string AccountCode,
    IReadOnlyList<AccountHierarchyNodeDto> Children);

/// <summary>External-reference quick-entry carried on create (§10.1b). Persisted into AccountExternalReference
/// with the supplied or default SourceSystem; never kept as an Account master string field.</summary>
public sealed record ExternalReferenceInput(string ExternalId, string? SourceSystem, string? SourceEntity, string? DisplayName);

/// <summary>MOD-0149-FU01 DL-1 (K-FC-14) — a successful <c>PUT api/crm/accounts/{id}</c>: the record's id and its version AFTER
/// the write (<c>expectedVersion + 1</c>), the caller's next <c>expectedVersion</c> — no re-read needed.</summary>
public sealed record AccountUpdateResult(Guid AccountId, int Version);

/// <summary>MOD-0149 §30 U-1 — CRM-ACCOUNT-LOOKUP 1.0 §2.2. The validation fields ONLY: no address, responsible person,
/// external reference, attribute or logo. Built by <see cref="AccountLookupContract.ToValidation"/>.</summary>
public sealed record AccountLookupValidationDto(
    Guid AccountId,
    string Code,
    string Name,
    string Status,
    bool IsBillable,
    string ContractVersion);

/// <summary>MOD-0149 §30 U-3 — one picker row (CRM-ACCOUNT-LOOKUP 1.0 §2a.2): the §2.2 fields without
/// <c>contractVersion</c>, which the page carries. Built by <see cref="AccountLookupContract.ToItem"/>.</summary>
public sealed record AccountLookupItemDto(
    Guid AccountId,
    string Code,
    string Name,
    string Status,
    bool IsBillable);

/// <summary>MOD-0149 §30 U-3 — the picker page (CRM-ACCOUNT-LOOKUP 1.0 §2a.2). <c>Total</c> is the filtered count.</summary>
public sealed record AccountLookupPageDto(
    IReadOnlyList<AccountLookupItemDto> Items,
    int Page,
    int PageSize,
    long Total,
    string ContractVersion);

/// <summary>MOD-0149 §32 U-4 — CRM-ACCOUNT-LOOKUP 1.1 §2.2. Identity, code, name, status and the delivery addresses ONLY:
/// no responsible person, note, parent, external reference, attribute, logo, location or <c>isBillable</c>. Built by
/// <see cref="AccountLookupContract.ToShipTo"/>.</summary>
public sealed record AccountShipToDto(
    Guid AccountId,
    string Code,
    string Name,
    string Status,
    string? DefaultAddressId,
    IReadOnlyList<AccountShipToAddressDto> Addresses,
    string ContractVersion);

/// <summary>MOD-0149 §32 U-4 — one delivery address (CRM-ACCOUNT-LOOKUP 1.1 §2.2). The reference fields are value CODES
/// (Reference Data <c>country</c> / <c>city</c> / <c>district</c>); display names are the consumer's to resolve (K-15).</summary>
public sealed record AccountShipToAddressDto(
    string AddressId,
    string Kind,
    string? Label,
    bool IsDefault,
    string? CountryRef,
    string? CityRef,
    string? DistrictRef,
    string? PostalCode,
    string? AddressLine);
