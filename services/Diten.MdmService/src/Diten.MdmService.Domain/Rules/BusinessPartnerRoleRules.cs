using Diten.MdmService.Domain.Enums;

namespace Diten.MdmService.Domain.Rules;

/// <summary>
/// MOD-0049-FU01 §4.3 / AC-26 (owner decision Q-5) — the role rules of a business partner, pure: a partner carries at
/// least one role at every moment. v1 gives roles on create only (C-5), so <see cref="ValidateRoleSet"/> is what create
/// uses; <see cref="CanRemove"/> has no caller yet — the remove-role command that arrives with the second role uses it and
/// maps its result to an endpoint code then. The way to stop using a partner is to deactivate it.
/// </summary>
public static class BusinessPartnerRoleRules
{
    /// <summary>The role names v1 accepts (the enum's names, case-sensitive).</summary>
    public static IReadOnlyList<string> DefinedRoles { get; } = Enum.GetNames<BusinessPartnerRole>();

    public static bool IsDefined(string? role) => role is not null && DefinedRoles.Contains(role, StringComparer.Ordinal);

    /// <summary>A role set is valid when it has at least one role, no role twice, and only defined roles.</summary>
    public static RoleSetValidation ValidateRoleSet(IReadOnlyCollection<string?>? roles)
    {
        if (roles is null || roles.Count == 0) return RoleSetValidation.Empty;
        if (roles.Any(role => !IsDefined(role))) return RoleSetValidation.UnknownRole;
        return roles.Distinct(StringComparer.Ordinal).Count() == roles.Count
            ? RoleSetValidation.Valid
            : RoleSetValidation.DuplicateRole;
    }

    /// <summary>
    /// May a role be removed from a partner that carries <paramref name="assignedRoleCount"/> roles? Count based (F-9), so
    /// the rule needs no second enum value to be measured: a role the partner does not carry is
    /// <see cref="RoleRemoval.NotAssigned"/>, its only role is <see cref="RoleRemoval.LastRole"/>, otherwise
    /// <see cref="RoleRemoval.Allowed"/>.
    /// </summary>
    public static RoleRemoval CanRemove(int assignedRoleCount, bool roleIsAssigned)
    {
        if (!roleIsAssigned) return RoleRemoval.NotAssigned;
        return assignedRoleCount > 1 ? RoleRemoval.Allowed : RoleRemoval.LastRole;
    }
}

public enum RoleSetValidation
{
    Valid,
    Empty,
    DuplicateRole,
    UnknownRole
}

public enum RoleRemoval
{
    Allowed,
    NotAssigned,
    LastRole
}
