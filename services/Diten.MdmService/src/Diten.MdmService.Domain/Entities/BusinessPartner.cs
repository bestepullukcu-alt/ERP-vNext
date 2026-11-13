using Diten.MdmService.Domain.Enums;

namespace Diten.MdmService.Domain.Entities;

// MOD-0049-FU01 — Business Partner (party) master, the first narrow slice. Tenant-wide: MDM EntityBase carries no
// LegalEntityId and the partner is not bound to a legal entity (§8.6). Consumers (MOD-0179) keep only Id + Code and read
// the rest; they never write here.
//
// There is NO delete: a partner is deactivated (§8.2). EntityBase.IsDeleted stays a technical field that no v1 command
// sets. Code is given once by the shared record-code service (BPT, group prefix) and never changes.
public sealed class BusinessPartner : EntityBase
{
    /// <summary>RCS-001 <c>{GROUP}-BPT-{000001}</c>; set once on create, immutable.</summary>
    public string Code { get; set; } = string.Empty;

    public string LegalName { get; set; } = string.Empty;
    public string ShortName { get; set; } = string.Empty;

    /// <summary>Search and uniqueness forms (see <see cref="Normalize"/>).</summary>
    public string LegalNameNormalized { get; set; } = string.Empty;
    public string ShortNameNormalized { get; set; } = string.Empty;

    /// <summary>
    /// May be personal data (a sole trader's tax number is their identity number). ABSENT from the stored document when
    /// the partner has none — never null, never empty — so partners without a tax number never meet in the unique index.
    /// </summary>
    public string? TaxNumber { get; set; }
    public string? TaxNumberNormalized { get; set; }

    public BusinessPartnerAddress Address { get; set; } = new();
    public List<BusinessPartnerContact> Contacts { get; set; } = [];

    /// <summary>Always at least one (Q-5). v1 writes it on create only (C-5).</summary>
    public List<BusinessPartnerRoleAssignment> Roles { get; set; } = [];

    /// <summary>A <see cref="BusinessPartnerStatus"/> name.</summary>
    public string Status { get; set; } = nameof(BusinessPartnerStatus.Active);
    public string? StatusReason { get; set; }
    public DateTimeOffset? StatusChangedAt { get; set; }
    public string? StatusChangedBy { get; set; }

    /// <summary>JWT subject — audit identity only, never an authorization input.</summary>
    public string? CreatedBy { get; set; }
    public string? UpdatedBy { get; set; }

    /// <summary>The last write as UTC ticks: a sortable twin of UpdatedAt (a DateTimeOffset is stored as an array).</summary>
    public long UpdatedAtTicks { get; set; }

    public bool IsActive => string.Equals(Status, nameof(BusinessPartnerStatus.Active), StringComparison.Ordinal);

    /// <summary>
    /// The uniqueness / search form of a name: trimmed, inner whitespace collapsed, Turkish letters folded to their ASCII
    /// twins, upper-cased invariantly — so "Kuzey  Lojistik", "KUZEY LOJİSTİK" and "kuzey lojistik" are one short name.
    /// </summary>
    public static string Normalize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return string.Empty;
        var buffer = new System.Text.StringBuilder(value.Length);
        var pendingSpace = false;
        foreach (var raw in value.Trim())
        {
            if (char.IsWhiteSpace(raw))
            {
                pendingSpace = true;
                continue;
            }

            if (pendingSpace && buffer.Length > 0) buffer.Append(' ');
            pendingSpace = false;
            buffer.Append(raw switch
            {
                'ı' or 'İ' or 'i' or 'I' => 'I',
                'ş' or 'Ş' => 'S',
                'ğ' or 'Ğ' => 'G',
                'ü' or 'Ü' => 'U',
                'ö' or 'Ö' => 'O',
                'ç' or 'Ç' => 'C',
                _ => char.ToUpperInvariant(raw)
            });
        }

        return buffer.ToString();
    }

    /// <summary>The uniqueness form of a tax number: spaces and hyphens removed, upper-cased. Null when there is none.</summary>
    public static string? NormalizeTaxNumber(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        var normalized = new string(value.Where(c => !char.IsWhiteSpace(c) && c != '-').ToArray()).ToUpperInvariant();
        return normalized.Length == 0 ? null : normalized;
    }
}

/// <summary>The partner's address. <c>CountryCode</c> and <c>City</c> are the only parts that leave the detail read.</summary>
public sealed class BusinessPartnerAddress
{
    /// <summary>ISO-3166 alpha-2, format-checked only (§8.1).</summary>
    public string CountryCode { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string? District { get; set; }
    public string? AddressLine { get; set; }
    public string? PostalCode { get; set; }
}
