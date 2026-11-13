using Diten.MdmService.Domain.Entities;
using Diten.Shared.Core;

namespace Diten.MdmService.Application.Features.BusinessPartner;

// MOD-0049-FU01 — every Business Partner DTO / request / constant lives in this single file (Golden Reference convention).
//
// TenantId, Code, Status and Version are ABSENT from every request shape by design: the tenant comes from the tenant
// context, the code from the record-code service, the status from the lifecycle commands. A body that carries them is
// bound without them (unknown members are ignored), so a caller cannot influence any of the four.

/// <summary>
/// The fields create and update share. There is NO <c>Roles</c> here (C-5, F-7): an update cannot change a partner's
/// roles — a <c>roles</c> member in an update body is not bound. <c>ExpectedVersion</c> is required on update and
/// ignored on create.
/// </summary>
public record BusinessPartnerWriteRequest
{
    public string? LegalName { get; init; }
    public string? ShortName { get; init; }
    public string? TaxNumber { get; init; }
    public BusinessPartnerAddressDto? Address { get; init; }
    public IReadOnlyList<BusinessPartnerContactDto>? Contacts { get; init; }
    public int? ExpectedVersion { get; init; }
}

/// <summary>Create only: the shared fields plus the roles the partner is created with (v1: ThirdPartyLogistics).</summary>
public sealed record CreateBusinessPartnerRequest : BusinessPartnerWriteRequest
{
    public IReadOnlyList<string?>? Roles { get; init; }
}

/// <summary>Deactivate / activate: why, and on which read the decision was made.</summary>
public sealed record BusinessPartnerStatusChangeRequest(string? Reason, int? ExpectedVersion);

public sealed record BusinessPartnerAddressDto(
    string? CountryCode, string? City, string? District, string? AddressLine, string? PostalCode);

/// <summary><c>ContactId</c> is null for a contact the edit adds; the server gives it one.</summary>
public sealed record BusinessPartnerContactDto(Guid? ContactId, string? Type, string? Name, string? Email, string? Phone);

public sealed record BusinessPartnerRoleDto(string Role, DateTimeOffset AssignedAt);

/// <summary>
/// BUSINESS-PARTNER-READ §3 — a list row. No contact, address line, district, postal code or clear tax number, for
/// anyone (Q-4): the tax number is here only masked.
/// </summary>
public sealed record BusinessPartnerListItemDto(
    Guid Id,
    string Code,
    string LegalName,
    string ShortName,
    string DisplayName,
    string CountryCode,
    string City,
    string? TaxNumberMasked,
    string Status,
    IReadOnlyList<string> Roles,
    int Version,
    DateTimeOffset? UpdatedAt);

/// <summary>BUSINESS-PARTNER-READ §4 — the single read: the list fields plus address, contacts and the tax number.</summary>
public sealed record BusinessPartnerDetailDto(
    Guid Id,
    string Code,
    string LegalName,
    string ShortName,
    string DisplayName,
    string CountryCode,
    string City,
    string? TaxNumberMasked,
    string Status,
    IReadOnlyList<BusinessPartnerRoleDto> Roles,
    int Version,
    DateTimeOffset? UpdatedAt,
    string? TaxNumber,
    bool IsTaxNumberMasked,
    BusinessPartnerAddressDto Address,
    IReadOnlyList<BusinessPartnerContactDto> Contacts,
    string? StatusReason,
    DateTimeOffset? StatusChangedAt,
    DateTimeOffset CreatedAt);

public sealed record BusinessPartnerListResultDto(
    IReadOnlyList<BusinessPartnerListItemDto> Items, long TotalCount, int Page, int PageSize);

public sealed record BusinessPartnerHistoryItemDto(
    string EventType,
    string? Actor,
    DateTime OccurredAt,
    string CorrelationId,
    IReadOnlyList<string> ChangedFields,
    IReadOnlyDictionary<string, string?> ValuesBefore,
    IReadOnlyDictionary<string, string?> ValuesAfter,
    string? Reason,
    int ResultVersion);

/// <summary>The audit identity every business partner command reports under (§8.7, §21).</summary>
public static class BusinessPartnerAudit
{
    public const string EntityType = "BusinessPartner";
    public const string SourceModule = "business-partner-master";
    public const string ExportRequestType = "BusinessPartnerRegisterExport";
    public const string RecordType = "BPT";
}

/// <summary>
/// §8.5 — the codes a refusal carries in <c>errorCodes[{ code }]</c>. A code is language independent; the sentence a
/// user reads lives in the Web screen's resources under <c>Error.{CODE}</c> (seven languages). MdmService has no error
/// message resources: what it writes into <c>errors</c> is technical English, never shown and never holding a value.
/// </summary>
public static class BusinessPartnerErrorCodes
{
    public const string NotFound = "MDM_BP_NOT_FOUND";
    public const string ShortNameDuplicate = "MDM_BP_SHORT_NAME_DUPLICATE";
    public const string TaxNumberDuplicate = "MDM_BP_TAX_NUMBER_DUPLICATE";
    public const string ExpectedVersionRequired = "MDM_BP_EXPECTED_VERSION_REQUIRED";
    public const string VersionConflict = "MDM_BP_VERSION_CONFLICT";
    public const string Inactive = "MDM_BP_INACTIVE";
    public const string AlreadyActive = "MDM_BP_ALREADY_ACTIVE";
    public const string AlreadyInactive = "MDM_BP_ALREADY_INACTIVE";
    public const string ReasonRequired = "MDM_BP_REASON_REQUIRED";
    public const string RoleUnknown = "MDM_BP_ROLE_UNKNOWN";
    public const string StatusUnknown = "MDM_BP_STATUS_UNKNOWN";
    public const string RolesRequired = "MDM_BP_ROLES_REQUIRED";
    public const string ContactInvalid = "MDM_BP_CONTACT_INVALID";
    public const string RecordCodeUnavailable = "MDM_BP_RECORD_CODE_UNAVAILABLE";

    /// <summary>The record-code service's own code, passed on as it is (§8.3).</summary>
    public const string RecordCodePermissionMissing = "RECORD_CODE_PERMISSION_MISSING";

    /// <summary>WP F-1 (a) — every §12 rule that has no field-specific code (names, tax number shape, address, paging, sort…).</summary>
    public const string ValidationFailed = "MDM_BP_VALIDATION_FAILED";

    /// <summary>
    /// WP F-1 (b) — the list export contract's own code (Diten.BuildingBlocks.ListExport
    /// <c>ListExportContract.TooLargeCode</c>). Application does not reference that package, so the value is written here
    /// and a test holds the two equal.
    /// </summary>
    public const string ExportTooLarge = "EXPORT_TOO_LARGE";

    /// <summary>The store could not write atomically, its indexes are not in place, or a commit's result is unknown.</summary>
    public const string StoreUnavailable = "MDM_BP_STORE_UNAVAILABLE";

    /// <summary>A failure no rule names (the pipeline's 500) — so that no refusal leaves without a code.</summary>
    public const string Unexpected = "MDM_BP_UNEXPECTED_ERROR";

    private static readonly IReadOnlyDictionary<string, (int Status, string Text)> Catalog =
        new Dictionary<string, (int, string)>(StringComparer.Ordinal)
        {
            [NotFound] = (404, "Business partner not found."),
            [ShortNameDuplicate] = (409, "Another business partner of this tenant has this short name."),
            [TaxNumberDuplicate] = (409, "Another business partner of this tenant has this country and tax number."),
            [ExpectedVersionRequired] = (400, "expectedVersion must be a non-negative integer."),
            [VersionConflict] = (409, "The business partner has changed since it was loaded."),
            [Inactive] = (409, "An inactive business partner is read-only; activate it first."),
            [AlreadyActive] = (409, "The business partner is already active."),
            [AlreadyInactive] = (409, "The business partner is already inactive."),
            [ReasonRequired] = (400, "reason must be 10 to 500 characters."),
            [RoleUnknown] = (400, "role is not a defined business partner role."),
            [StatusUnknown] = (400, "status is not a defined business partner status."),
            [RolesRequired] = (400, "roles must hold at least one role and no role twice."),
            [ContactInvalid] = (400, "contacts must be at most 10, each with a type, a name and an email or a phone."),
            [RecordCodeUnavailable] = (503, "The record code service did not give a code; nothing was created."),
            [RecordCodePermissionMissing] = (403, "The record code service refused: the user may not create this record type."),
            [ValidationFailed] = (400, "The request is not valid."),
            [ExportTooLarge] = (413, "Too many records match for one export; narrow the filter."),
            [StoreUnavailable] = (503, "The business partner store could not complete the write; repeat the request."),
            [Unexpected] = (500, "An unexpected error occurred.")
        };

    /// <summary>Every code of this class.</summary>
    public static IReadOnlyCollection<string> All => (IReadOnlyCollection<string>)Catalog.Keys;

    public static bool IsKnown(string? code) => code is not null && Catalog.ContainsKey(code);

    public static int StatusOf(string code) => Catalog[code].Status;

    /// <summary>The technical English sentence of a code (no value in it).</summary>
    public static string Describe(string code) => Catalog[code].Text;
}

/// <summary>
/// How this feature says "no", inside the unchanged MDM pipeline (WP F-1 c). A handler's failure is
/// <c>errors = [CODE, detail]</c>; a validator rule's message is <c>"CODE: detail"</c> (ValidationBehavior passes rule
/// messages through as they are). <see cref="Read"/> turns either into the wire shape's two lists; the controller writes
/// them as <c>errors</c> and <c>errorCodes[{ code }]</c>.
/// </summary>
public static class BusinessPartnerRefusal
{
    private const string Separator = ": ";

    public static Response<T> Fail<T>(string code, string? detail = null)
        => Response<T>.Fail([code, detail ?? BusinessPartnerErrorCodes.Describe(code)], BusinessPartnerErrorCodes.StatusOf(code));

    /// <summary>A validator rule message: the code, then what the rule is — never the rejected value.</summary>
    public static string Rule(string code, string detail) => code + Separator + detail;

    /// <summary>
    /// The codes (distinct, in order) and the sentences of a failed response. A failure that names no code gets the
    /// status's general one, so every refusal carries at least one.
    /// </summary>
    public static (IReadOnlyList<string> Codes, IReadOnlyList<string> Messages) Read(IReadOnlyList<string> errors, int statusCode)
    {
        var codes = new List<string>();
        var messages = new List<string>();
        foreach (var error in errors)
        {
            if (BusinessPartnerErrorCodes.IsKnown(error))
            {
                Add(codes, error);
                continue;
            }

            var cut = error.IndexOf(Separator, StringComparison.Ordinal);
            if (cut > 0 && BusinessPartnerErrorCodes.IsKnown(error[..cut]))
            {
                Add(codes, error[..cut]);
                Add(messages, error[(cut + Separator.Length)..]);
                continue;
            }

            Add(messages, error);
        }

        if (codes.Count == 0)
        {
            codes.Add(statusCode switch
            {
                400 => BusinessPartnerErrorCodes.ValidationFailed,
                404 => BusinessPartnerErrorCodes.NotFound,
                503 => BusinessPartnerErrorCodes.StoreUnavailable,
                _ => BusinessPartnerErrorCodes.Unexpected
            });
        }

        if (messages.Count == 0) messages.AddRange(codes.Select(BusinessPartnerErrorCodes.Describe));
        return (codes, messages);

        static void Add(List<string> list, string value)
        {
            if (!list.Contains(value, StringComparer.Ordinal)) list.Add(value);
        }
    }
}

public static class BusinessPartnerMappings
{
    public const string FullMask = "••••••";
    private const char MaskChar = '•';

    /// <summary>
    /// §4.6 (5), F-6 — longer than 6: the first 4, dots, the last 2 (<c>6140•••••21</c>); 6 or shorter: the fixed
    /// <see cref="FullMask"/> (the length is not given away either). Null when there is no tax number.
    /// </summary>
    public static string? MaskTaxNumber(string? taxNumber)
    {
        if (string.IsNullOrEmpty(taxNumber)) return null;
        if (taxNumber.Length <= 6) return FullMask;
        return string.Concat(taxNumber.AsSpan(0, 4), new string(MaskChar, taxNumber.Length - 6), taxNumber.AsSpan(taxNumber.Length - 2));
    }

    public static BusinessPartnerListItemDto ToListItem(Domain.Entities.BusinessPartner entity)
        => new(
            entity.Id,
            entity.Code,
            entity.LegalName,
            entity.ShortName,
            entity.ShortName,
            entity.Address.CountryCode,
            entity.Address.City,
            MaskTaxNumber(entity.TaxNumber),
            entity.Status,
            entity.Roles.Select(x => x.Role).ToList(),
            entity.Version,
            entity.UpdatedAt);

    /// <summary>The single read. <paramref name="revealTaxNumber"/> — the caller holds mdm.business-partners.update (Q-4).</summary>
    public static BusinessPartnerDetailDto ToDetail(Domain.Entities.BusinessPartner entity, bool revealTaxNumber)
    {
        var masked = MaskTaxNumber(entity.TaxNumber);
        var reveal = revealTaxNumber && entity.TaxNumber is not null;
        return new(
            entity.Id,
            entity.Code,
            entity.LegalName,
            entity.ShortName,
            entity.ShortName,
            entity.Address.CountryCode,
            entity.Address.City,
            masked,
            entity.Status,
            entity.Roles.Select(x => new BusinessPartnerRoleDto(x.Role, x.AssignedAt)).ToList(),
            entity.Version,
            entity.UpdatedAt,
            reveal ? entity.TaxNumber : masked,
            entity.TaxNumber is not null && !reveal,
            new BusinessPartnerAddressDto(
                entity.Address.CountryCode, entity.Address.City, entity.Address.District, entity.Address.AddressLine, entity.Address.PostalCode),
            entity.Contacts.Select(x => new BusinessPartnerContactDto(x.ContactId, x.Type, x.Name, x.Email, x.Phone)).ToList(),
            entity.StatusReason,
            entity.StatusChangedAt,
            entity.CreatedAt);
    }

    public static BusinessPartnerHistoryItemDto ToHistoryItem(BusinessPartnerHistoryEntry entry)
        => new(entry.EventType, entry.Actor, entry.OccurredAt, entry.CorrelationId, entry.ChangedFields,
            entry.ValuesBefore, entry.ValuesAfter, entry.Reason, entry.ResultVersion);

    /// <summary>Applies the shared write fields. Never touches Code, Roles, Status, the tenant or audit identity.</summary>
    public static void Apply(Domain.Entities.BusinessPartner entity, BusinessPartnerWriteRequest request)
    {
        entity.LegalName = request.LegalName!.Trim();
        entity.ShortName = request.ShortName!.Trim();
        entity.LegalNameNormalized = Domain.Entities.BusinessPartner.Normalize(entity.LegalName);
        entity.ShortNameNormalized = Domain.Entities.BusinessPartner.Normalize(entity.ShortName);
        entity.TaxNumber = Clean(request.TaxNumber);
        entity.TaxNumberNormalized = Domain.Entities.BusinessPartner.NormalizeTaxNumber(entity.TaxNumber);
        if (entity.TaxNumberNormalized is null) entity.TaxNumber = null;
        entity.Address = new BusinessPartnerAddress
        {
            CountryCode = request.Address!.CountryCode!.Trim(),
            City = request.Address.City!.Trim(),
            District = Clean(request.Address.District),
            AddressLine = Clean(request.Address.AddressLine),
            PostalCode = Clean(request.Address.PostalCode)
        };
    }

    public static BusinessPartnerContact ToContact(BusinessPartnerContactDto dto, Guid contactId) => new()
    {
        ContactId = contactId,
        Type = dto.Type!.Trim(),
        Name = dto.Name!.Trim(),
        Email = Clean(dto.Email)?.ToLowerInvariant(),
        Phone = Clean(dto.Phone)
    };

    public static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}

/// <summary>Builds the one append-only entry each partner write leaves, and the central audit's details (§4.4, §21).</summary>
public static class BusinessPartnerHistory
{
    /// <summary>The fields whose values never enter the central audit or the history — only their names do.</summary>
    public static readonly IReadOnlyList<string> NameOnlyFields =
        ["TaxNumber", "Contacts", "Address.AddressLine", "Address.PostalCode", "Address.District"];

    public static BusinessPartnerHistoryEntry Entry(string eventType, string? actor, string? correlationId) => new()
    {
        EventType = eventType,
        Actor = actor,
        // A request without X-Correlation-Id still gets a value; always Guid "D", the form the central audit event carries.
        CorrelationId = Contracts.Audit.RequestCorrelation.Normalize(correlationId),
        OccurredAt = DateTime.UtcNow
    };

    /// <summary>The names of the fields an edit changed (contacts compared as a whole; values never leave this method).</summary>
    public static List<string> ChangedFields(
        Domain.Entities.BusinessPartner before, Domain.Entities.BusinessPartner after, bool contactsChanged)
    {
        var changed = new List<string>();
        void Compare(string field, string? left, string? right)
        {
            if (!string.Equals(left, right, StringComparison.Ordinal)) changed.Add(field);
        }

        Compare("LegalName", before.LegalName, after.LegalName);
        Compare("ShortName", before.ShortName, after.ShortName);
        Compare("TaxNumber", before.TaxNumber, after.TaxNumber);
        Compare("Address.CountryCode", before.Address.CountryCode, after.Address.CountryCode);
        Compare("Address.City", before.Address.City, after.Address.City);
        Compare("Address.District", before.Address.District, after.Address.District);
        Compare("Address.AddressLine", before.Address.AddressLine, after.Address.AddressLine);
        Compare("Address.PostalCode", before.Address.PostalCode, after.Address.PostalCode);
        if (contactsChanged) changed.Add("Contacts");
        return changed;
    }
}
