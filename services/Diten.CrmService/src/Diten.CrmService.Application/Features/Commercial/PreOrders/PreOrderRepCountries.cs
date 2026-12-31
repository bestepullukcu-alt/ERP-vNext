using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Features.Account.Visibility;
using Diten.CrmService.Application.Features.Territory.AccountAssignments;
using Diten.CrmService.Application.Features.VisitPlanning.MyAccounts;
using Diten.CrmService.Domain.Entities;
using Diten.CrmService.Domain.Repositories;

namespace Diten.CrmService.Application.Features.Commercial.PreOrders;

/// <summary>MOD-0168-FU02 §4.3 — where the caller sells now: the countries (upper case, never empty) and the current territory
/// assignments they came from (empty = no assignment).</summary>
public sealed record PreOrderRepScope(IReadOnlyList<string> Countries, IReadOnlyList<TerritoryResourceAssignment> Assignments)
{
    public bool HasTerritory => Assignments.Count > 0;
}

/// <summary>
/// MOD-0168-FU02 §4.3 — the ONE country rule of the pharmacy and the depot: the pickers use its row filters, the order its
/// accept checks. An account's country is measured by <see cref="CountryCodes.IsCanonicalStored"/> on both sides ("Az" is
/// unrecognized everywhere). An empty country set lets nothing through: its filter has no branch (zero rows, no query) and
/// its checks refuse.
/// </summary>
public static class PreOrderCountryRule
{
    /// <summary>The pharmacies of these countries; a pharmacy with no recognized country only inside the rep's territory
    /// (Y-8) — the caller then ANDs the covered account ids.</summary>
    public static AccountRowFilter PharmacyRows(IReadOnlyCollection<string> countries, bool insideTerritory)
        => new(Array.Empty<Guid>(), CountryCodes.StoredVariants(countries), insideTerritory && countries.Count > 0);

    /// <summary>The depots of these countries; a depot with no recognized country is never offered (Y-5).</summary>
    public static AccountRowFilter DepotRows(IReadOnlyCollection<string> countries)
        => new(Array.Empty<Guid>(), CountryCodes.StoredVariants(countries), false);

    public static bool IsOwnCountry(IReadOnlyCollection<string> countries, string? storedCountry)
        => CountryCodes.IsCanonicalStored(storedCountry) && countries.Contains(CountryCodes.Normalize(storedCountry)!, StringComparer.Ordinal);

    /// <summary>The pharmacy's country decides alone, except an unrecognized one: there the rep's territory decides.</summary>
    public static bool NeedsTerritory(IReadOnlyCollection<string> countries, string? storedCountry)
        => countries.Count > 0 && !CountryCodes.IsCanonicalStored(storedCountry);
}

/// <summary>
/// MOD-0168-FU02 §4.3 (K-DS-2, Y-4, Y-6, Y-8) — reads the caller's countries: the <c>CountryScope</c> of the models of their
/// current territory assignments (the "my accounts" rule); an assignment whose model has no recognized country counts as the
/// company's country, and so does having no assignment. Fail closed: an unreadable territory is 503 (never "unassigned"),
/// an unrecognized company country 422. No permission key widens it. Held by <c>PreOrderParts</c>.
/// THE ONE EXCEPTION is the submission (CT 2026-12-29: "Platform down never refuses the submission"): when the company's
/// country is needed and the seller context cannot be read (503), the country stored on the order at its creation is used.
/// An unreadable territory, or a stored country that is not recognized, stays 503; no seat stays 422.
/// </summary>
public sealed class PreOrderRepCountries
{
    private readonly PreOrderContext _c;
    private readonly ITerritoryResourceAssignmentRepository _resourceAssignments;
    private readonly ITerritoryModelRepository _models;
    private readonly ITerritoryNodeRepository _nodes;
    private readonly IAccountTerritoryAssignmentRepository _accountAssignments;

    public PreOrderRepCountries(PreOrderContext context, ITerritoryResourceAssignmentRepository resourceAssignments, ITerritoryModelRepository models,
        ITerritoryNodeRepository nodes, IAccountTerritoryAssignmentRepository accountAssignments)
    {
        _c = context;
        _resourceAssignments = resourceAssignments;
        _models = models;
        _nodes = nodes;
        _accountAssignments = accountAssignments;
    }

    /// <summary>The caller's scope. <paramref name="seller"/> = the caller's seller context when the handler already read it;
    /// otherwise it is asked only when the company's country is needed. <paramref name="submittedCountry"/> = the order's stored
    /// company country, given by the SUBMISSION only (the exception above); every other caller leaves it out and gets the 503.</summary>
    public async Task<(PreOrderRepScope? Scope, Response<T>? Error)> ScopeAsync<T>(Guid tenantId, PreOrderSellerContext? seller, CancellationToken ct,
        string? submittedCountry = null)
    {
        if (_c.Caller.CallerResourceId is not { Length: > 0 } rep)
        {
            return (null, PreOrderResults.ContextUnavailable<T>("The caller's territory (no user id)"));
        }

        IReadOnlyList<TerritoryResourceAssignment> current;
        List<string?> countries;
        try
        {
            current = await RepTerritoryCoverage.CurrentAssignmentsAsync(_resourceAssignments, _models, tenantId, rep, _c.Now, ct);
            var models = current.Count == 0
                ? new Dictionary<Guid, TerritoryModel>()
                : (await _models.ListByIdsAsync(tenantId, current.Select(a => a.ModelId).Distinct().ToList(), ct)).ToDictionary(m => m.Id);
            countries = current.Select(a => CountryCodes.Normalize(models.GetValueOrDefault(a.ModelId)?.CountryScope)).ToList();
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return (null, PreOrderResults.ContextUnavailable<T>("The caller's territory"));
        }

        if (countries.Count == 0 || countries.Contains(null))
        {
            var companyCountry = seller?.LegalEntity.CountryCode;
            if (seller is null)
            {
                var (own, error) = await _c.SellerAsync<T>(tenantId, ct);
                if (error is not null && (error.StatusCode != 503 || CountryCodes.Normalize(submittedCountry) is null))
                {
                    return (null, error);
                }

                companyCountry = error is null ? own!.LegalEntity.CountryCode : submittedCountry;
            }

            if (CountryCodes.Normalize(companyCountry) is not { } company)
            {
                return (null, PreOrderResults.Fail<T>(PreOrderErrors.NoSeat, "The seat's legal entity has no recognized country in MDM.", 422));
            }

            countries.Add(company);
        }

        return (new PreOrderRepScope(countries.OfType<string>().Distinct(StringComparer.Ordinal).OrderBy(c => c, StringComparer.Ordinal).ToList(), current), null);
    }

    /// <summary>The accounts of the scope's territory ("my accounts", WP-VP-2); null = no assignment. The caller answers a
    /// failed read with 503.</summary>
    public async Task<IReadOnlyCollection<Guid>?> CoveredAccountIdsAsync(Guid tenantId, PreOrderRepScope scope, CancellationToken ct)
    {
        if (!scope.HasTerritory)
        {
            return null;
        }

        var now = _c.Now;
        var nodes = await RepTerritoryCoverage.CoveredNodesAsync(_nodes, tenantId, scope.Assignments, now, ct);
        return await AccountCurrentCoverageResolver.ResolveCoveredAccountIdsByNodesAsync(_accountAssignments, _models, tenantId, nodes, now, ct);
    }
}
