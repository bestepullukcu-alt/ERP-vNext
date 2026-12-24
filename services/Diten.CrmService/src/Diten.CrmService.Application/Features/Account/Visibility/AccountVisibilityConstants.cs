using Diten.CrmService.Application.Common.Models;

namespace Diten.CrmService.Application.Features.Account.Visibility;

/// <summary>MOD-0149-FU02 (K-VIS-4) — the two explicit-grant-only row-scope keys. They open no endpoint: the gates stay
/// <c>crm.account.read</c> / <c>crm.contact.read</c> (and the other endpoint keys); a read-all key only widens the rows.</summary>
public static class AccountVisibilityPermissions
{
    public const string AccountReadAll = "crm.account.read-all";
    public const string ContactReadAll = "crm.contact.read-all";
}

/// <summary>MOD-0149-FU02 §8 — the one visibility error: the company scope of a read-all holder could not be asked
/// (Platform seat / MDM legal entities). <c>errors = [message, code]</c>, 503, <c>data = null</c>.</summary>
public static class AccountVisibilityErrors
{
    public const string CompanyUnavailable = "crm_visibility_company_unavailable";

    public const string CompanyUnavailableMessage =
        "The company scope (Platform seat / MDM legal entities) could not be asked; try again.";

    public static Response<T> Unavailable<T>()
        => Response<T>.Fail(new[] { CompanyUnavailableMessage, CompanyUnavailable }, 503);
}

/// <summary>MOD-0149-FU02 §4.4 — the per-list company scope values.</summary>
public static class CompanyScopes
{
    /// <summary>The list's read-all key is not held.</summary>
    public const string None = "none";

    /// <summary>The company tree's countries (+ accounts of an unrecognized country, OD-2) were applied.</summary>
    public const string Resolved = "resolved";

    /// <summary>The key is held but there is no seat / legal entity / country record: the whole tenant (OD-1).</summary>
    public const string TenantWide = "tenant_wide";
}

/// <summary>MOD-0149-FU02 §4.4 — the caller's territory status (the same values as my-accounts).</summary>
public static class VisibilityTerritoryStatuses
{
    public const string Assigned = "assigned";
    public const string Unassigned = "unassigned";
}
