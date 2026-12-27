namespace Diten.CrmService.Application.Features.Account.Visibility;

/// <summary>MOD-0149-FU02 §3.5 — the answer about the caller's company tree.</summary>
public enum CompanyCountryOutcome
{
    /// <summary>The seat's legal entity and its descendants carry at least one valid country.</summary>
    Resolved,

    /// <summary>The question was answered and there is no record (no seat, no legal entity on the seat, the legal entity
    /// is not in MDM's list, no valid country in the tree) ⇒ OD-1: that read-all key's list is tenant-wide.</summary>
    NoCompany,

    /// <summary>The question could not be answered (Platform <c>Available = false</c>; MDM non-2xx incl. 403, timeout,
    /// unparseable body) ⇒ 503, never tenant-wide (AC-22).</summary>
    Unavailable
}

/// <summary>MOD-0149-FU02 §3.5 — the outcome and, when <see cref="CompanyCountryOutcome.Resolved"/>, the normalised
/// (upper-case ISO-2, distinct, sorted) countries of the company tree.</summary>
public sealed record CompanyCountries(CompanyCountryOutcome Outcome, IReadOnlyList<string> Countries)
{
    public static readonly CompanyCountries NoCompany = new(CompanyCountryOutcome.NoCompany, Array.Empty<string>());

    public static readonly CompanyCountries Unavailable = new(CompanyCountryOutcome.Unavailable, Array.Empty<string>());

    /// <summary>One MDM legal entity as the tree walk needs it.</summary>
    public sealed record LegalEntityNode(Guid Id, Guid? ParentId, string? CountryCode);

    /// <summary>
    /// §3.5 steps 3–4: the seat's legal entity plus every descendant linked to it through <c>parentLegalEntityId</c> (any
    /// depth; a visited set ends a parent cycle — AC-25); no status filter (OD-8). Each node's country goes through
    /// <see cref="CountryCodes.Normalize"/>; an invalid one is skipped. The seat's legal entity missing from the list, or an
    /// empty country set ⇒ <see cref="NoCompany"/> (OD-1).
    /// </summary>
    public static CompanyCountries FromTree(Guid seatLegalEntityId, IReadOnlyCollection<LegalEntityNode> legalEntities)
    {
        var byId = new Dictionary<Guid, LegalEntityNode>();
        foreach (var node in legalEntities)
        {
            byId.TryAdd(node.Id, node);
        }

        if (!byId.ContainsKey(seatLegalEntityId))
        {
            return NoCompany;
        }

        var children = byId.Values
            .Where(n => n.ParentId is { } p && p != Guid.Empty)
            .GroupBy(n => n.ParentId!.Value)
            .ToDictionary(g => g.Key, g => g.Select(n => n.Id).ToList());

        var visited = new HashSet<Guid>();
        var queue = new Queue<Guid>();
        queue.Enqueue(seatLegalEntityId);
        var countries = new SortedSet<string>(StringComparer.Ordinal);
        while (queue.Count > 0)
        {
            var id = queue.Dequeue();
            if (!visited.Add(id))
            {
                continue; // a parent cycle (or a diamond) is walked once
            }

            if (CountryCodes.Normalize(byId[id].CountryCode) is { } country)
            {
                countries.Add(country);
            }

            foreach (var child in children.GetValueOrDefault(id) ?? new List<Guid>())
            {
                queue.Enqueue(child);
            }
        }

        return countries.Count == 0
            ? NoCompany
            : new CompanyCountries(CompanyCountryOutcome.Resolved, countries.ToList());
    }
}

/// <summary>
/// MOD-0149-FU02 §3.5 — the port the resolver asks ONLY for a caller holding a read-all key (once per request, both keys
/// together): the Platform seat → MDM legal-entity tree → the countries. The rep path never calls it (AC-5, S-14).
/// </summary>
public interface ICompanyCountryReader
{
    Task<CompanyCountries> ReadAsync(Guid callerId, CancellationToken ct);
}
