using Diten.MdmService.Domain.Enums;

namespace Diten.MdmService.Domain.Entities;

/// <summary>
/// MOD-0049-FU01 §4.2 — a business contact person, embedded in the partner. Data minimisation (§4.6): business contact
/// fields only — there is deliberately no identity number, birth date, private address or photo. Removing a contact
/// through an update removes it for good; neither the history nor the central audit keeps its values.
/// </summary>
public sealed class BusinessPartnerContact
{
    /// <summary>Given by the server; the key an edit matches a contact by.</summary>
    public Guid ContactId { get; set; }

    /// <summary>A <see cref="BusinessPartnerContactType"/> name.</summary>
    public string Type { get; set; } = nameof(BusinessPartnerContactType.Other);

    public string Name { get; set; } = string.Empty;

    /// <summary>Lower-cased. At least one of <see cref="Email"/> / <see cref="Phone"/> is set.</summary>
    public string? Email { get; set; }
    public string? Phone { get; set; }
}
