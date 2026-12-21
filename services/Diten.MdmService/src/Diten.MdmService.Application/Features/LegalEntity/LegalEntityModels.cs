using System.Text.Json;
using Diten.MdmService.Domain.Enums;

namespace Diten.MdmService.Application.Features.LegalEntity;

// MOD-0220 FULL — shared write payload for Create + Update (flat, bound directly from the request body).
// OperationalStatus is intentionally absent: it is owned by the lifecycle transitions (activate/suspend/archive),
// not free-form edits. CompletenessScore is computed server-side. Enum-valued fields arrive as strings
// (e.g. "Registered", "Active") and are parsed case-insensitively, so no JSON enum-converter config is required.
public sealed record LegalEntityWriteRequest(
    // Identity
    string Code,
    string LegalName,
    string? DisplayName,
    string LegalFormCode,
    // MOD-0220 finish — OrganizationRole (Structure) is deferred from the wizard, so it must be OPTIONAL. A
    // non-nullable string here makes ASP.NET's implicit-required (NRT) reject the request with a 400 BEFORE it
    // reaches FluentValidation, so the wizard (which omits it) can never create/update. Nullable → the mapping
    // defaults it to LEGALENTITY. The genuinely-required identity fields (Code/LegalName/LegalFormCode/CountryCode/
    // BaseCurrencyCode) stay non-nullable — the UI always sends them.
    string? OrganizationRoleCode,
    // Statutory & Tax
    string? RegistrationNumber,
    string? TaxId,
    string? VatNumber,
    string? PlaceOfIncorporation,
    DateTimeOffset? IncorporationDate,
    DateTimeOffset? DissolutionDate,
    string CountryCode,
    string? StatutoryStatus,
    // Structure
    Guid? ParentLegalEntityId,
    decimal? OwnershipPercent,
    string? ControlTypeCode,
    // Finance
    string? FiscalYearVariant,
    string? AccountingStandardCode,
    string? TaxRegimeCode,
    string BaseCurrencyCode,
    // Addresses & Contacts (registered-address sub-form DEFERRED → optional)
    string? RegisteredAddressJson,
    string? CorrespondenceAddressJson,
    string? OfficialEmail,
    string? OfficialPhone,
    string? Website,
    // Governance (subset — OperationalStatus excluded by design)
    string? ApprovalStatus,
    DateTimeOffset? ReviewDueUtc,
    string? SourceSystem,
    string? LegacyCode,
    // Evidence
    string? EvidenceStatus,
    // Concurrency (Update only). Create rejects a supplied version.
    int? ExpectedVersion = null);

public sealed record LegalEntityDetailDto(
    Guid LegalEntityId,
    string Code,
    string LegalName,
    string? DisplayName,
    string LegalFormCode,
    string OrganizationRoleCode,
    string? RegistrationNumber,
    string? TaxId,
    string? VatNumber,
    string? PlaceOfIncorporation,
    DateTimeOffset? IncorporationDate,
    DateTimeOffset? DissolutionDate,
    string CountryCode,
    string StatutoryStatus,
    Guid? ParentLegalEntityId,
    decimal? OwnershipPercent,
    string? ControlTypeCode,
    string? FiscalYearVariant,
    string? AccountingStandardCode,
    string? TaxRegimeCode,
    string BaseCurrencyCode,
    string RegisteredAddressJson,
    string? CorrespondenceAddressJson,
    string? OfficialEmail,
    string? OfficialPhone,
    string? Website,
    string OperationalStatus,
    string ApprovalStatus,
    DateTimeOffset? ReviewDueUtc,
    string? SourceSystem,
    string? LegacyCode,
    string EvidenceStatus,
    int? CompletenessScore,
    // Back-compat: the original slice exposed LifecycleState; kept = OperationalStatus so existing callers don't break.
    string LifecycleState,
    bool Referenceable,
    int Version,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);

// Minimal cross-service shape consumed by Platform's MdmLegalEntityReferenceValidator (OrgUnit FK) and by the
// Organization module's LegalEntityId select (renders Code + Name, hides the GUID). Code is additive.
// LifecycleState MUST stay "ACTIVE" for referenceable entities — do not change without updating Platform.
// MOD-0220 §22.3 item 1 (MDM-0220-DL1): ApprovalStatus is appended as the LAST positional member (additive; DRAFT |
// SUBMITTED | APPROVED | REJECTED). It never takes part in the 404 decision, Referenceable or LifecycleState.
public sealed record LegalEntityLookupDto(
    Guid LegalEntityId,
    string Code,
    string LegalName,
    string? DisplayName,
    string LifecycleState,
    bool Referenceable,
    string ApprovalStatus);

public static class LegalEntityRules
{
    // Org roles whose entity must declare an owning parent (plan rule). Matches OrganizationRole seed codes.
    private static readonly HashSet<string> ParentRequiredRoleCodes =
        new(StringComparer.OrdinalIgnoreCase) { "BRANCH", "REPOFFICE" };

    public static bool RequiresParent(string? organizationRoleCode)
        => !string.IsNullOrWhiteSpace(organizationRoleCode)
           && ParentRequiredRoleCodes.Contains(organizationRoleCode.Trim());

    // Hard-required fields that drive CompletenessScore (Faz 1). Parent counts only when the role requires it.
    public static int ComputeCompleteness(Domain.Entities.LegalEntity e)
    {
        var required = new List<bool>
        {
            !string.IsNullOrWhiteSpace(e.Code),
            !string.IsNullOrWhiteSpace(e.LegalName),
            !string.IsNullOrWhiteSpace(e.LegalFormCode),
            !string.IsNullOrWhiteSpace(e.OrganizationRoleCode),
            !string.IsNullOrWhiteSpace(e.CountryCode),
            !string.IsNullOrWhiteSpace(e.BaseCurrencyCode),
            !string.IsNullOrWhiteSpace(e.RegisteredAddressJson)
        };

        if (RequiresParent(e.OrganizationRoleCode))
        {
            required.Add(e.ParentLegalEntityId.HasValue && e.ParentLegalEntityId.Value != Guid.Empty);
        }

        var filled = required.Count(x => x);
        return (int)Math.Round(100.0 * filled / required.Count);
    }
}

public static class LegalEntityMappings
{
    // Applies the full create payload. OperationalStatus and technical identity/deletion/audit fields remain
    // server-owned; the four other owner-governance fields retain their existing create semantics.
    // MOD-0220 §22.3 item 4 (MDM-0220-DL1; approval-path decision Karar 1): create ALWAYS writes APPROVED. The request's
    // ApprovalStatus member stays and is silently ignored (no 400), so no undefined number can be written either.
    public static void Apply(Domain.Entities.LegalEntity entity, LegalEntityWriteRequest r)
    {
        ApplyEditableFields(entity, r);

        entity.ApprovalStatus = LegalEntityApprovalStatus.Approved;
        entity.ReviewDueUtc = r.ReviewDueUtc;
        entity.SourceSystem = Clean(r.SourceSystem);
        entity.LegacyCode = Clean(r.LegacyCode);

        entity.EvidenceStatus = ParseEnum(r.EvidenceStatus, LegalEntityEvidenceStatus.NotStarted);
    }

    // Applies only the owner-approved editable set. Governance, lifecycle, identity, deletion and provenance state
    // remain persistence-owned and are deliberately absent from this mapping.
    public static void ApplyEditableFields(Domain.Entities.LegalEntity entity, LegalEntityWriteRequest r)
    {
        entity.Code = r.Code.Trim();
        entity.LegalName = r.LegalName.Trim();
        entity.DisplayName = Clean(r.DisplayName);
        entity.LegalFormCode = r.LegalFormCode.Trim();
        entity.OrganizationRoleCode = string.IsNullOrWhiteSpace(r.OrganizationRoleCode)
            ? "LEGALENTITY"
            : r.OrganizationRoleCode.Trim();

        entity.RegistrationNumber = Clean(r.RegistrationNumber);
        entity.TaxId = Clean(r.TaxId);
        entity.VatNumber = Clean(r.VatNumber);
        entity.PlaceOfIncorporation = Clean(r.PlaceOfIncorporation);
        entity.IncorporationDate = r.IncorporationDate;
        entity.DissolutionDate = r.DissolutionDate;
        entity.CountryCode = r.CountryCode.Trim();
        entity.StatutoryStatus = ParseEnum(r.StatutoryStatus, LegalEntityStatutoryStatus.Registered);

        entity.ParentLegalEntityId = r.ParentLegalEntityId == Guid.Empty ? null : r.ParentLegalEntityId;
        entity.OwnershipPercent = r.OwnershipPercent;
        entity.ControlTypeCode = Clean(r.ControlTypeCode);

        entity.FiscalYearVariant = Clean(r.FiscalYearVariant);
        entity.AccountingStandardCode = Clean(r.AccountingStandardCode);
        entity.TaxRegimeCode = Clean(r.TaxRegimeCode);
        entity.BaseCurrencyCode = r.BaseCurrencyCode.Trim();

        entity.RegisteredAddressJson = r.RegisteredAddressJson?.Trim() ?? string.Empty;
        entity.CorrespondenceAddressJson = Clean(r.CorrespondenceAddressJson);
        entity.OfficialEmail = Clean(r.OfficialEmail);
        entity.OfficialPhone = Clean(r.OfficialPhone);
        entity.Website = Clean(r.Website);

        entity.CompletenessScore = LegalEntityRules.ComputeCompleteness(entity);
    }

    public static LegalEntityDetailDto ToDetailDto(Domain.Entities.LegalEntity e)
        => new(
            e.Id,
            e.Code,
            e.LegalName,
            e.DisplayName,
            e.LegalFormCode,
            e.OrganizationRoleCode,
            e.RegistrationNumber,
            e.TaxId,
            e.VatNumber,
            e.PlaceOfIncorporation,
            e.IncorporationDate,
            e.DissolutionDate,
            e.CountryCode,
            e.StatutoryStatus.ToString().ToUpperInvariant(),
            e.ParentLegalEntityId,
            e.OwnershipPercent,
            e.ControlTypeCode,
            e.FiscalYearVariant,
            e.AccountingStandardCode,
            e.TaxRegimeCode,
            e.BaseCurrencyCode,
            e.RegisteredAddressJson,
            e.CorrespondenceAddressJson,
            e.OfficialEmail,
            e.OfficialPhone,
            e.Website,
            e.OperationalStatus.ToString().ToUpperInvariant(),
            e.ApprovalStatus.ToString().ToUpperInvariant(),
            e.ReviewDueUtc,
            e.SourceSystem,
            e.LegacyCode,
            e.EvidenceStatus.ToString().ToUpperInvariant(),
            e.CompletenessScore,
            e.OperationalStatus.ToString().ToUpperInvariant(),
            e.IsReferenceable,
            e.Version,
            e.CreatedAt,
            e.UpdatedAt);

    public static LegalEntityLookupDto ToLookupDto(Domain.Entities.LegalEntity e)
        => new(
            e.Id,
            e.Code,
            e.LegalName,
            e.DisplayName,
            e.OperationalStatus.ToString().ToUpperInvariant(),
            e.IsReferenceable,
            e.ApprovalStatus.ToString().ToUpperInvariant());

    private static string? Clean(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static TEnum ParseEnum<TEnum>(string? value, TEnum fallback) where TEnum : struct, Enum
        => !string.IsNullOrWhiteSpace(value) && Enum.TryParse<TEnum>(value.Trim(), ignoreCase: true, out var parsed)
            ? parsed
            : fallback;
}
