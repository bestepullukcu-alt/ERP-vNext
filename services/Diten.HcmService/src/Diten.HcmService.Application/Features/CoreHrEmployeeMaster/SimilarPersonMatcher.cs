using Diten.HcmService.Application.Common.Protection;
using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Domain.Repositories;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster;

/// <summary>Who a candidate is.</summary>
public enum CandidateKind
{
    Employee,
    Request,
    Directory
}

public static class SimilarPersonReasons
{
    public const string SameEmail = "sameEmail";
    public const string SameNameAndBirthDate = "sameNameAndBirthDate";
    public const string SameNameInDirectory = "sameNameInDirectory";
}

/// <param name="Key">The employee id, the draft id of an open request, or the person id of the directory.</param>
/// <param name="Selectable">False when the person already has a current employment or an open request.</param>
/// <param name="HasOpenEmployment">The person has a pending or an active employment; otherwise it is an open request that holds them.</param>
/// <param name="EmployeeId">Set for an employee candidate.</param>
/// <param name="PersonId">The person of the directory, when the candidate has one. It never leaves the service.</param>
public sealed record SimilarCandidate(
    Guid Key,
    CandidateKind Kind,
    string FullName,
    string? EmployeeNumber,
    Guid? OrganizationUnitId,
    string Status,
    IReadOnlyList<string> Reasons,
    bool Selectable,
    bool HasOpenEmployment,
    Guid? EmployeeId,
    Guid? PersonId);

/// <param name="TooManyRecords">The limit that was passed is that of the service's own records, not of the directory.</param>
public sealed record SimilarPersonMatch(PersonSearchState Search, IReadOnlyList<SimilarCandidate> Candidates, bool TooManyRecords = false);

/// <summary>
/// Looks for people who may already be the one being hired: the employees and the open requests of the tenant by e-mail, or
/// by the same date of birth and name; and the directory by name. The form, the submission and the decision use this and
/// nothing else. No value is decrypted to find a candidate.
/// </summary>
public sealed class SimilarPersonMatcher(
    IEmployeeRepository employees,
    IEmployeeDraftSessionRepository drafts,
    IEmployeeFieldProtector protector,
    IPersonDirectorySearch directory,
    PersonSearchLimits limits)
{
    /// <param name="draft">A draft whose sensitive values were read.</param>
    public async Task<SimilarPersonMatch> MatchAsync(EmployeeDraftSession draft, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(draft);
        var tenantId = draft.TenantId;
        var born = draft.DateOfBirth?.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        var written = new[] { draft.WorkEmail, draft.PersonalEmail }
            .Where(email => !string.IsNullOrWhiteSpace(email))
            .Select(email => email!.Trim().ToLowerInvariant())
            .Distinct(StringComparer.Ordinal)
            .ToArray();
        var emailDigests = written.SelectMany(email => protector.MatchDigests(tenantId, EmployeeMatchKind.Email, email)).ToArray();
        var birthDigests = born is null ? [] : protector.MatchDigests(tenantId, EmployeeMatchKind.DateOfBirth, born);
        var name = SimilarPersonNames.Key(draft.LegalFirstName, draft.LegalLastName);
        var named = !string.IsNullOrWhiteSpace(draft.LegalFirstName) && !string.IsNullOrWhiteSpace(draft.LegalLastName);
        var criteria = new SimilarPersonCriteria(written, emailDigests, birthDigests);
        // The limit is on the matches, after the names are compared: each reading stops at the first match past it. A request
        // is linked to one employee at most, so what was read by then is past the limit as candidates too.

        var found = new Dictionary<Guid, Employee>();
        var requests = new Dictionary<Guid, EmployeeDraftSession>();
        var reasons = new Dictionary<Guid, HashSet<string>>();

        void Because(Guid key, string reason)
        {
            if (!reasons.TryGetValue(key, out var set))
            {
                reasons[key] = set = new HashSet<string>(StringComparer.Ordinal);
            }

            set.Add(reason);
        }

        // Employees and open requests: the same e-mail, or the same day of birth and the same name.
        await foreach (var employee in employees.FindSimilarAsync(tenantId, criteria, cancellationToken))
        {
            var byEmail = Matches(written, emailDigests, employee.WorkEmail, employee.Protected?.PersonalEmailDigest);
            var byBirth = named && employee.Protected?.DateOfBirthDigest is { } digest && birthDigests.Contains(digest, StringComparer.Ordinal)
                          && SimilarPersonNames.Key(employee.LegalFirstName, employee.LegalLastName) == name;
            if (!byEmail && !byBirth)
            {
                continue;
            }

            found[employee.Id] = employee;
            if (byEmail)
            {
                Because(employee.Id, SimilarPersonReasons.SameEmail);
            }

            if (byBirth)
            {
                Because(employee.Id, SimilarPersonReasons.SameNameAndBirthDate);
            }

            if (found.Count > PersonSearchLimits.MaximumCandidates)
            {
                break;
            }
        }

        await foreach (var request in drafts.FindOpenSimilarAsync(tenantId, draft.Id, criteria, cancellationToken))
        {
            var byEmail = Matches(written, emailDigests, request.WorkEmail, request.Protected?.PersonalEmailDigest);
            var byBirth = named && request.Protected?.DateOfBirthDigest is { } digest && birthDigests.Contains(digest, StringComparer.Ordinal)
                          && SimilarPersonNames.Key(request.LegalFirstName, request.LegalLastName) == name;
            if (!byEmail && !byBirth)
            {
                continue;
            }

            requests[request.Id] = request;
            if (byEmail)
            {
                Because(request.Id, SimilarPersonReasons.SameEmail);
            }

            if (byBirth)
            {
                Because(request.Id, SimilarPersonReasons.SameNameAndBirthDate);
            }

            if (requests.Count > PersonSearchLimits.MaximumCandidates)
            {
                break;
            }
        }

        // The directory, by name only.
        var (state, people) = named ? await SearchDirectoryAsync(tenantId, draft, cancellationToken) : (PersonSearchState.Ok, []);
        if (people.Count > 0)
        {
            foreach (var employee in await employees.ListByPersonIdsAsync(tenantId, people.Select(person => person.Id).ToArray(), cancellationToken))
            {
                found.TryAdd(employee.Id, employee);
                Because(employee.Id, SimilarPersonReasons.SameNameInDirectory);
            }
        }

        // A request can be linked to an employee or a person that is a candidate: that person then has an open request.
        var linked = await drafts.ListOpenLinkedAsync(
            tenantId,
            draft.Id,
            found.Keys.ToArray(),
            found.Values.Select(employee => employee.PersonId).Concat(people.Select(person => person.Id)).Where(id => id != Guid.Empty).Distinct().ToArray(),
            cancellationToken);
        // Also of the employees that only a request here points to: who has both counts as employed.
        var employments = await employees.ListEmploymentsAsync(
            tenantId,
            found.Keys.Concat(requests.Values.Select(request => request.LinkedEmployeeId).OfType<Guid>()).Distinct().ToArray(),
            cancellationToken);
        var employed = employments
            .Where(record => EmploymentStatuses.IsCurrentlyOpen(record.IsOpen, record.EmploymentStatus))
            .Select(record => record.EmployeeId)
            .ToHashSet();

        var candidates = new List<SimilarCandidate>();
        foreach (var employee in found.Values)
        {
            var own = linked.Where(request => request.LinkedEmployeeId == employee.Id
                                              || (employee.PersonId != Guid.Empty && request.LinkedPersonId == employee.PersonId)).ToArray();
            var history = employments.Where(record => record.EmployeeId == employee.Id).OrderByDescending(record => record.StartDate).ToArray();
            var current = history.FirstOrDefault(record => EmploymentStatuses.IsCurrentlyOpen(record.IsOpen, record.EmploymentStatus));
            var latest = current ?? history.FirstOrDefault();

            // An open request that was matched itself is the same person: one row, under the employee.
            foreach (var request in own.Where(request => requests.ContainsKey(request.Id)))
            {
                foreach (var reason in reasons[request.Id])
                {
                    Because(employee.Id, reason);
                }

                requests.Remove(request.Id);
            }

            candidates.Add(new SimilarCandidate(
                employee.Id,
                CandidateKind.Employee,
                FullName(employee.LegalFirstName, employee.LegalMiddleName, employee.LegalLastName),
                employee.EmployeeNumber,
                latest?.OrganizationUnitId,
                EmployeeStates.OfEmployment(latest?.EmploymentStatus),
                Ordered(reasons[employee.Id]),
                current is null && own.Length == 0,
                current is not null,
                employee.Id,
                employee.PersonId == Guid.Empty ? null : employee.PersonId));
        }

        candidates.AddRange(requests.Values.Select(request => new SimilarCandidate(
            request.Id,
            CandidateKind.Request,
            FullName(request.LegalFirstName, request.LegalMiddleName, request.LegalLastName),
            null,
            request.OrganizationUnitId,
            request.RequestStatus.ToString(),
            Ordered(reasons[request.Id]),
            false,
            request.LinkedEmployeeId is { } employee && employed.Contains(employee),
            null,
            request.LinkedPersonId)));

        var overLimit = candidates.Count > PersonSearchLimits.MaximumCandidates;

        var employedPersons = found.Values.Select(employee => employee.PersonId).ToHashSet();
        foreach (var person in people.Where(person => !employedPersons.Contains(person.Id)))
        {
            candidates.Add(new SimilarCandidate(
                person.Id,
                CandidateKind.Directory,
                person.DisplayName,
                null,
                null,
                person.IsActive ? "Active" : "Inactive",
                [SimilarPersonReasons.SameNameInDirectory],
                linked.All(request => request.LinkedPersonId != person.Id),
                false,
                null,
                person.Id));
        }

        // Too many of the service's own records: said as it is, never a shortened list taken for the whole.
        return new SimilarPersonMatch(
            overLimit ? PersonSearchState.LimitExceeded : state,
            candidates.OrderBy(candidate => candidate.Kind).ThenBy(candidate => candidate.FullName, StringComparer.Ordinal).ThenBy(candidate => candidate.Key).ToArray(),
            overLimit);
    }

    private async Task<(PersonSearchState State, IReadOnlyList<DirectoryPerson> People)> SearchDirectoryAsync(
        Guid tenantId,
        EmployeeDraftSession draft,
        CancellationToken cancellationToken)
    {
        var names = new List<(string Text, string Key)>
        {
            (Join(draft.LegalFirstName, draft.LegalLastName), SimilarPersonNames.Key(draft.LegalFirstName, draft.LegalLastName))
        };
        if (!string.IsNullOrWhiteSpace(draft.LegalMiddleName))
        {
            names.Add((Join(draft.LegalFirstName, draft.LegalMiddleName, draft.LegalLastName),
                SimilarPersonNames.Key(draft.LegalFirstName, draft.LegalMiddleName, draft.LegalLastName)));
        }

        using var budget = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        budget.CancelAfter(limits.TotalTimeout);
        var people = new Dictionary<Guid, DirectoryPerson>();
        var state = PersonSearchState.Ok;
        foreach (var (text, key) in names)
        {
            var result = await directory.SearchExactAsync(tenantId, text, budget.Token);
            cancellationToken.ThrowIfCancellationRequested();
            // The directory passes over the letter differences; the rows are compared again by our own rule.
            foreach (var person in result.People.Where(person => SimilarPersonNames.Key(person.DisplayName) == key))
            {
                people[person.Id] = person;
            }

            if (result.State != PersonSearchState.Ok && state != PersonSearchState.LimitExceeded)
            {
                state = result.State;
            }
        }

        return (state, people.Values.ToArray());
    }

    private static bool Matches(IReadOnlyList<string> written, IReadOnlyList<string> digests, string? workEmail, string? personalDigest)
        => (workEmail is not null && written.Contains(workEmail, StringComparer.Ordinal))
           || (personalDigest is not null && digests.Contains(personalDigest, StringComparer.Ordinal));

    private static IReadOnlyList<string> Ordered(HashSet<string> reasons) => reasons.Order(StringComparer.Ordinal).ToArray();

    private static string Join(params string?[] parts)
        => string.Join(' ', parts.Where(part => !string.IsNullOrWhiteSpace(part)).Select(part => part!.Trim()));

    private static string FullName(string? first, string? middle, string? last) => Join(first, middle, last);
}
