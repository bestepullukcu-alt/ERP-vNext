using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Domain.Repositories;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster;

/// <summary>
/// Puts together what the check of a draft answers. The rules are <see cref="EmployeeDraftRules"/>, the candidates come from
/// <see cref="SimilarPersonMatcher"/> and the placement from <see cref="DraftPlacementReader"/>; nothing is written. A
/// dependency that cannot be read makes the draft not ready and is named; the rest is still judged.
/// </summary>
public sealed class DraftChecker(
    SimilarPersonMatcher matcher,
    DraftPlacementReader placement,
    IReferenceValidationClient references,
    ICompanyTimeZoneClient timeZones,
    IEmployeeRepository employees,
    IEmployeeDraftSessionRepository drafts,
    PersonSearchLimits limits,
    TimeProvider clock)
{
    private const string PermissionDenied = "permission_denied";
    private const string DependencyUnavailable = "dependency_unavailable";
    private const string ProviderRejected = "provider_rejected";

    /// <param name="draft">A draft whose sensitive values were read.</param>
    /// <param name="canViewSensitive">Whether the caller may see a date of birth that came from a record.</param>
    public async Task<EmployeeDraftCheckResponse> CheckAsync(EmployeeDraftSession draft, bool canViewSensitive, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(draft);
        var dependencies = new List<UnreadDependency>();
        var errors = new List<DraftRuleError>();

        DateOnly? today = null;
        if (draft.LegalEntityId is { } company && company != Guid.Empty)
        {
            var verdict = await references.ValidateLegalEntityAsync(company.ToString("D"), cancellationToken);
            if (!verdict.IsReferenceable)
            {
                switch (verdict.ReasonCode)
                {
                    case PermissionDenied:
                        dependencies.Add(new("legalEntity", NamedValue.Forbidden, FormPermissions.LegalEntities));
                        break;
                    case DependencyUnavailable:
                    case ProviderRejected:
                        dependencies.Add(new("legalEntity", NamedValue.Unavailable, FormPermissions.LegalEntities));
                        break;
                    default:
                        errors.Add(new("legalEntityId", 1, DraftRuleReasons.NotReferenceable));
                        break;
                }
            }

            // The day is the company's. Without its time zone no day is made up.
            if (await timeZones.ReadAsync(draft.TenantId, company, cancellationToken) is { } zone)
            {
                today = CompanyDay.Today(clock, zone);
            }
            else
            {
                dependencies.Add(new("timeZone", NamedValue.Unavailable));
            }
        }

        // What a hidden date breaks is told nowhere, not even by "not ready".
        var hidden = DraftResponseReader.HidesDateOfBirth(draft, canViewSensitive);
        errors.AddRange(EmployeeDraftRules.Errors(draft, today, withDateOfBirth: !hidden));

        var facts = await placement.ReadAsync(draft, cancellationToken);
        Note(dependencies, "units", facts.Units.State, FormPermissions.Units);
        Note(dependencies, "positions", facts.Positions.State, FormPermissions.Positions);
        Note(dependencies, "assignments", facts.Assignments.State, FormPermissions.Assignments);
        errors.AddRange(PlacementErrors(draft, facts));

        var missing = EmployeeDraftRules.Missing(draft);
        var match = await matcher.MatchAsync(draft, cancellationToken);
        var decision = await DecisionOfAsync(draft, match, cancellationToken);
        var search = SearchOf(match);
        var ready = missing.Count == 0 && errors.Count == 0 && dependencies.Count == 0 && search.State == SearchStates.Ok
                    && decision.State is DecisionStates.None or DecisionStates.SamePerson or DecisionStates.DifferentPerson;

        return new EmployeeDraftCheckResponse(
            ready,
            missing,
            errors.OrderBy(error => error.Step).ToArray(),
            EmployeeDraftRules.Warnings(draft, today),
            hidden,
            match.Candidates.Select(candidate => Choice(candidate, facts.Units)).ToArray(),
            decision,
            search,
            dependencies);
    }

    /// <summary>A candidate as it leaves the service.</summary>
    public static CandidateChoice Choice(SimilarCandidate candidate, DirectoryRead<OrganizationUnitEntry> units)
    {
        ArgumentNullException.ThrowIfNull(candidate);
        ArgumentNullException.ThrowIfNull(units);
        NamedValue unit;
        if (candidate.OrganizationUnitId is not { } unitId)
        {
            unit = new NamedValue(NamedValue.None);
        }
        else if (units.State != NamedValue.Ok)
        {
            unit = new NamedValue(units.State);
        }
        else
        {
            unit = units.Entries.TryGetValue(unitId, out var entry) ? NamedValue.Of(entry.Name) : new NamedValue(NamedValue.None);
        }

        return new CandidateChoice(
            candidate.Key,
            candidate.Kind.ToString().ToLowerInvariant(),
            candidate.FullName,
            candidate.EmployeeNumber,
            unit,
            candidate.Status,
            candidate.Reasons,
            candidate.Selectable);
    }

    private static void Note(List<UnreadDependency> dependencies, string name, string state, string permission)
    {
        if (state != NamedValue.Ok)
        {
            dependencies.Add(new(name, state, permission));
        }
    }

    /// <summary>A saved choice is never removed; the check says that it no longer holds.</summary>
    private static IEnumerable<DraftRuleError> PlacementErrors(EmployeeDraftSession draft, PlacementFacts facts)
    {
        var start = draft.PlannedStartDate;
        if (draft.OrganizationUnitId is { } unit && draft.LegalEntityId is { } company && facts.Units.State == NamedValue.Ok)
        {
            if (!facts.Units.Entries.TryGetValue(unit, out var entry))
            {
                yield return new("organizationUnitId", 2, DraftRuleReasons.NotReferenceable);
            }
            else if (!facts.IsOpenUnit(entry, company, start))
            {
                yield return new("organizationUnitId", 2, DraftRuleReasons.NotOpen);
            }
        }

        if (draft.PositionId is not { } position || facts.Positions.State != NamedValue.Ok)
        {
            yield break;
        }

        if (!facts.Positions.Entries.TryGetValue(position, out var chosen))
        {
            yield return new("positionId", 2, DraftRuleReasons.NotReferenceable);
        }
        else if (draft.OrganizationUnitId is { } own && !facts.IsOpenPosition(chosen, own, start))
        {
            yield return new("positionId", 2, DraftRuleReasons.NotOpen);
        }
        else if (start is { } first && !facts.Occupancy(position, first, draft.WorkEmail).Free)
        {
            yield return new("positionId", 2, DraftRuleReasons.Occupied);
        }
    }

    /// <summary>
    /// "A different person" holds while no candidate appears that the user has not seen. "The same person" stays, unless
    /// that person has since got a current employment or another open request. A decision for someone who is employed or has an
    /// open request falls when that ends, and is asked for again.
    /// </summary>
    private async Task<DecisionView> DecisionOfAsync(EmployeeDraftSession draft, SimilarPersonMatch match, CancellationToken cancellationToken)
    {
        switch (draft.SimilarPersonDecision)
        {
            case SimilarPersonDecision.SamePerson:
                var key = draft.LinkedEmployeeId ?? draft.LinkedPersonId;
                var chosen = match.Candidates.FirstOrDefault(candidate => draft.LinkedEmployeeId is { } employee
                    ? candidate.Key == employee
                    : candidate.Key == draft.LinkedPersonId || candidate.PersonId == draft.LinkedPersonId);
                var open = chosen?.Selectable ?? await IsFreeAsync(draft, cancellationToken);
                return new DecisionView(open ? DecisionStates.SamePerson : DecisionStates.SamePersonUnavailable, key);

            case SimilarPersonDecision.SamePersonAlreadyEmployed or SimilarPersonDecision.SamePersonOpenRequest:
                return draft.SimilarPersonCandidateKey is { } decided && await OpenWorkOfAsync(draft, decided, match, cancellationToken) is { } work
                    ? new DecisionView(work, decided)
                    : new DecisionView(DecisionStates.Required);

            case SimilarPersonDecision.DifferentPerson:
                var seen = draft.SeenCandidateKeys?.ToHashSet() ?? [];
                return new DecisionView(match.Candidates.All(candidate => seen.Contains(candidate.Key))
                    ? DecisionStates.DifferentPerson
                    : DecisionStates.Required);

            default:
                return new DecisionView(match.Candidates.Count == 0 ? DecisionStates.None : DecisionStates.Required);
        }
    }

    /// <summary>What holds the chosen person now; nothing when they are free. An employment comes before a request.</summary>
    private async Task<string?> OpenWorkOfAsync(EmployeeDraftSession draft, Guid key, SimilarPersonMatch match, CancellationToken cancellationToken)
    {
        if (match.Candidates.FirstOrDefault(candidate => candidate.Key == key) is { } found)
        {
            return found.Selectable ? null : found.HasOpenEmployment ? DecisionStates.SamePersonAlreadyEmployed : DecisionStates.SamePersonOpenRequest;
        }

        // Not a candidate any more, for example because the e-mail address was changed: looked up by what the key can be.
        var request = (await drafts.ListByIdsAsync(draft.TenantId, [key], cancellationToken)).SingleOrDefault();
        var people = (await employees.ListByIdsAsync(draft.TenantId, [key], cancellationToken))
            .Concat(await employees.ListByPersonIdsAsync(draft.TenantId, [key], cancellationToken))
            .ToArray();
        Guid[] employeeIds = [.. people.Select(person => person.Id).Append(request?.LinkedEmployeeId ?? Guid.Empty).Where(id => id != Guid.Empty).Distinct()];
        Guid[] personIds = [.. people.Select(person => person.PersonId).Append(request?.LinkedPersonId ?? key).Where(id => id != Guid.Empty).Distinct()];
        var employments = await employees.ListEmploymentsAsync(draft.TenantId, employeeIds, cancellationToken);
        if (employments.Any(record => EmploymentStatuses.IsCurrentlyOpen(record.IsOpen, record.EmploymentStatus)))
        {
            return DecisionStates.SamePersonAlreadyEmployed;
        }

        var open = request is { RequestStatus: not (EmployeeDraftRequestStatus.Approved or EmployeeDraftRequestStatus.Cancelled) }
                   || (await drafts.ListOpenLinkedAsync(draft.TenantId, draft.Id, employeeIds, personIds, cancellationToken)).Count > 0;
        return open ? DecisionStates.SamePersonOpenRequest : null;
    }

    /// <summary>For a linked person the search did not turn up this time.</summary>
    private async Task<bool> IsFreeAsync(EmployeeDraftSession draft, CancellationToken cancellationToken)
    {
        Guid[] employeeIds = draft.LinkedEmployeeId is { } employee ? [employee] : [];
        Guid[] personIds = draft.LinkedPersonId is { } person ? [person] : [];
        var employments = await employees.ListEmploymentsAsync(draft.TenantId, employeeIds, cancellationToken);
        if (employments.Any(record => EmploymentStatuses.IsCurrentlyOpen(record.IsOpen, record.EmploymentStatus)))
        {
            return false;
        }

        return (await drafts.ListOpenLinkedAsync(draft.TenantId, draft.Id, employeeIds, personIds, cancellationToken)).Count == 0;
    }

    private SearchView SearchOf(SimilarPersonMatch match)
        => match.Search switch
        {
            PersonSearchState.Ok => new SearchView(SearchStates.Ok),
            PersonSearchState.LimitExceeded => match.TooManyRecords
                ? new SearchView(SearchStates.LimitExceeded, PersonSearchLimits.MaximumCandidates, "records")
                : new SearchView(SearchStates.LimitExceeded, limits.MaximumPeople, "directory"),
            // A refusal reads like an outage on the screen; the operators were told in the log.
            _ => new SearchView(SearchStates.Temporary)
        };
}
