using Diten.MdmService.Domain.Enums;

namespace Diten.MdmService.Domain.Entities;

/// <summary>MOD-0049-FU01 §4.3 — one role of a partner, embedded. Written on create only in v1 (C-5).</summary>
public sealed class BusinessPartnerRoleAssignment
{
    /// <summary>A <see cref="BusinessPartnerRole"/> name (stored as a string; a consumer ignores a name it does not know).</summary>
    public string Role { get; set; } = string.Empty;

    public DateTimeOffset AssignedAt { get; set; }
    public string? AssignedBy { get; set; }
}
