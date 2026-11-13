namespace Diten.MdmService.Domain.Enums;

/// <summary>
/// MOD-0049-FU01 §4.5 — the roles a business partner can carry. v1 has exactly one. A new role is an additive enum value
/// plus an owner decision, a pack revision, seven language labels and the role-set test updated in the same commit; the
/// assign / remove role commands arrive with it (C-5). Stored and served by NAME (a string), never by number.
/// </summary>
public enum BusinessPartnerRole
{
    ThirdPartyLogistics
}
