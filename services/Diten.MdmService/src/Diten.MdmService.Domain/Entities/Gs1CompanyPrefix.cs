namespace Diten.MdmService.Domain.Entities;

/*
 * MOD-0290-FU07 DL-1 — a GS1 company prefix of the tenant (mdm_gs1_company_prefixes, pack §4; AK-4 / AK-5: tenant-wide,
 * a list). An Own GTIN must start (after its indicator digit) with an ACTIVE prefix; the warehouse reads the active
 * prefixes to build SSCCs (S-3). Retiring a prefix keeps the Own GTINs already issued under it valid.
 */
public sealed class Gs1CompanyPrefix : EntityBase
{
    /// <summary>4–12 ASCII digits.</summary>
    public string Prefix { get; set; } = string.Empty;

    public Gs1CompanyPrefixStatus Status { get; set; } = Gs1CompanyPrefixStatus.Active;

    public DateTimeOffset ValidFrom { get; set; }

    public DateTimeOffset? RetiredAt { get; set; }

    /// <summary>The add that created the prefix — kept for good (its replay).</summary>
    public ProductIdentifierCommandMark? AddCommand { get; set; }

    public ProductIdentifierCommandMark? LastCommand { get; set; }
}

public enum Gs1CompanyPrefixStatus
{
    Active = 1,
    Retired = 2
}
