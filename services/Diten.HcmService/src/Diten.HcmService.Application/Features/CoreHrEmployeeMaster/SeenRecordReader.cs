using Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Handlers.QueryHandlers;
using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Domain.Repositories;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster;

/// <summary>
/// The records behind the decision of a draft: the chosen one, or every one that was seen for "a different person". Looked for
/// among the employees, then the requests, then what was kept of the directory. One that is in none of them is not left out:
/// the reader is told that it cannot be read.
/// </summary>
internal static class SeenRecordReader
{
    public static async Task<SimilarPersonSummaryResponse?> ReadAsync(
        EmployeeDraftSession draft,
        IEmployeeRepository employees,
        IEmployeeDraftSessionRepository drafts,
        CancellationToken cancellationToken)
    {
        if (draft.SimilarPersonDecision is not { } decision)
        {
            return null;
        }

        Guid[] keys = decision switch
        {
            SimilarPersonDecision.SamePerson => [draft.LinkedEmployeeId ?? draft.LinkedPersonId ?? Guid.Empty],
            SimilarPersonDecision.DifferentPerson => [.. draft.SeenCandidateKeys ?? []],
            _ => [draft.SimilarPersonCandidateKey ?? Guid.Empty]
        };

        var records = new Dictionary<Guid, SeenRecordResponse>();
        foreach (var kept in draft.SeenDirectoryCandidates ?? [])
        {
            records[kept.PersonId] = new SeenRecordResponse(true, kept.FullName, kept.EmployeeNumber, kept.Status);
        }

        foreach (var request in await drafts.ListByIdsAsync(draft.TenantId, keys, cancellationToken))
        {
            records[request.Id] = new SeenRecordResponse(
                true, FullName(request.LegalFirstName, request.LegalMiddleName, request.LegalLastName), null, request.RequestStatus.ToString());
        }

        var found = await employees.ListByIdsAsync(draft.TenantId, keys, cancellationToken);
        var employments = (await employees.ListEmploymentsAsync(draft.TenantId, found.Select(employee => employee.Id).ToArray(), cancellationToken))
            .ToLookup(record => record.EmployeeId);
        foreach (var employee in found)
        {
            records[employee.Id] = new SeenRecordResponse(
                true,
                FullName(employee.LegalFirstName, employee.LegalMiddleName, employee.LegalLastName),
                employee.EmployeeNumber,
                EmployeeStates.OfEmployment(GetEmployeeHandler.CurrentOrLatest([.. employments[employee.Id]])?.EmploymentStatus));
        }

        return new SimilarPersonSummaryResponse(
            decision.ToString(),
            keys.Select(key => records.GetValueOrDefault(key) ?? new SeenRecordResponse(false))
                .OrderByDescending(record => record.Readable)
                .ThenBy(record => record.FullName, StringComparer.Ordinal)
                .ToArray());
    }

    private static string FullName(params string?[] parts)
        => string.Join(' ', parts.Where(part => !string.IsNullOrWhiteSpace(part)).Select(part => part!.Trim()));
}
