using Diten.HcmService.Application.Common;
using Diten.HcmService.Application.Common.Audit;
using Diten.HcmService.Application.Common.Models;
using Diten.HcmService.Application.Common.Protection;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Commands;
using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Domain.Repositories;
using MediatR;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Handlers.CommandHandlers;

/// <summary>
/// Records whether the person being hired is one of the candidates. The candidates are found again here: the answer of the
/// caller counts only for the list the service finds now. Checked in this order: the owner, the status, whether this key was
/// already applied, the version. The directory is asked before the unit of work, never inside it.
/// </summary>
public sealed class DecideSimilarPersonHandler(
    ITenantContext tenantContext,
    IUserContext userContext,
    IHcmUnitOfWork unitOfWork,
    IEmployeeDraftSessionRepository repository,
    IEmployeeChangeHistoryRepository historyRepository,
    IEmployeeRepository employees,
    IEmployeeFieldProtector protector,
    SimilarPersonMatcher matcher,
    IDirectoryClient directory,
    DraftResponseReader responses)
    : IRequestHandler<DecideSimilarPersonCommand, Response<EmployeeDraftDecisionResponse>>
{
    public async Task<Response<EmployeeDraftDecisionResponse>> Handle(DecideSimilarPersonCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (!EmployeeDraftHandlerHelpers.TryGetCaller(tenantContext, userContext, out var tenantId, out var userId))
        {
            return EmployeeDraftHandlerHelpers.MissingCaller<EmployeeDraftDecisionResponse>();
        }

        var keyHash = IdempotencyKeyHash.Compute(request.Request.IdempotencyKey!);

        // A request that will be refused or repeated asks nothing outside the service.
        SimilarPersonMatch? match = null;
        DirectoryRead<OrganizationUnitEntry>? units = null;
        var read = await repository.GetByIdAsync(tenantId, request.DraftSessionId, cancellationToken);
        if (read is not null && read.OwnerUserId == userId && read.RequestStatus == EmployeeDraftRequestStatus.Draft
            && !read.OperationIdempotencyKeyHashes.Contains(keyHash, StringComparer.Ordinal)
            && !EmployeeDraftHandlerHelpers.IsStale(request.IfMatch, read))
        {
            EmployeeDraftHandlerHelpers.Reveal(read, protector);
            match = await matcher.MatchAsync(read, cancellationToken);
            units = await directory.ReadOrganizationUnitsAsync(cancellationToken);
        }

        try
        {
            return await unitOfWork.ExecuteAsync(
                (transaction, token) => DecideOnceAsync(transaction, request, tenantId, userId, keyHash, match, units, token),
                cancellationToken);
        }
        catch (HcmWriteConflictException)
        {
            // Also a person that another open request was linked to in the meantime.
            return EmployeeDraftHandlerHelpers.Conflict<EmployeeDraftDecisionResponse>();
        }
    }

    private async Task<Response<EmployeeDraftDecisionResponse>> DecideOnceAsync(
        IHcmTransaction transaction,
        DecideSimilarPersonCommand request,
        Guid tenantId,
        Guid userId,
        string keyHash,
        SimilarPersonMatch? match,
        DirectoryRead<OrganizationUnitEntry>? units,
        CancellationToken cancellationToken)
    {
        var draft = await repository.GetByIdAsync(tenantId, request.DraftSessionId, cancellationToken);
        if (draft is null || draft.OwnerUserId != userId)
        {
            return EmployeeDraftHandlerHelpers.DraftNotFound<EmployeeDraftDecisionResponse>();
        }

        if (draft.RequestStatus != EmployeeDraftRequestStatus.Draft)
        {
            return EmployeeDraftHandlerHelpers.Conflict<EmployeeDraftDecisionResponse>();
        }

        if (draft.OperationIdempotencyKeyHashes.Contains(keyHash, StringComparer.Ordinal))
        {
            EmployeeDraftHandlerHelpers.Reveal(draft, protector);
            transaction.DeclareNoChange();
            return Done(await responses.ReadAsync(draft, request.CanViewSensitive, cancellationToken));
        }

        // Without a search of the version that is there now nothing can be decided.
        if (EmployeeDraftHandlerHelpers.IsStale(request.IfMatch, draft) || match is null)
        {
            return EmployeeDraftHandlerHelpers.Conflict<EmployeeDraftDecisionResponse>();
        }

        if (match.Search == PersonSearchState.LimitExceeded)
        {
            return Response<EmployeeDraftDecisionResponse>.Fail(HcmResponseCodes.PersonSearchLimitExceeded, 409);
        }

        if (match.Search != PersonSearchState.Ok)
        {
            return Response<EmployeeDraftDecisionResponse>.Fail("The person search is unavailable.", 503);
        }

        var seen = request.Request.SeenCandidateKeys!.ToHashSet();
        if (!seen.SetEquals(match.Candidates.Select(candidate => candidate.Key)))
        {
            return new Response<EmployeeDraftDecisionResponse>
            {
                Data = new EmployeeDraftDecisionResponse(null, match.Candidates.Select(candidate => DraftChecker.Choice(candidate, units!)).ToArray()),
                Errors = [HcmResponseCodes.Conflict],
                StatusCode = 409,
                IsSuccessful = false
            };
        }

        EmployeeDraftHandlerHelpers.Reveal(draft, protector);
        var expectedVersion = draft.Version;
        var before = Snapshot.Of(draft);
        var chosen = request.Request.Decision == nameof(SimilarPersonDecision.SamePerson)
            ? match.Candidates.First(candidate => candidate.Key == request.Request.CandidateKey)
            : null;

        // Every decision starts from what the owner entered: a date taken from a record belongs to the decision that took it.
        DraftEnteredValues.GiveBackDateOfBirth(draft, protector);
        if (chosen is { Selectable: true })
        {
            DraftEnteredValues.KeepName(draft);
            if (!await LinkAsync(draft, chosen, cancellationToken))
            {
                return EmployeeDraftHandlerHelpers.Conflict<EmployeeDraftDecisionResponse>();
            }
        }
        else
        {
            DraftEnteredValues.GiveBackName(draft);
            draft.LinkedEmployeeId = null;
            draft.LinkedPersonId = null;
            draft.SimilarPersonDecision = chosen switch
            {
                null => SimilarPersonDecision.DifferentPerson,
                { HasOpenEmployment: true } => SimilarPersonDecision.SamePersonAlreadyEmployed,
                _ => SimilarPersonDecision.SamePersonOpenRequest
            };
        }

        draft.SimilarPersonCandidateKey = chosen is { Selectable: false } ? chosen.Key : null;
        draft.SeenCandidateKeys = chosen is null ? [.. seen] : null;
        draft.SeenDirectoryCandidates = OnlyInTheDirectory(chosen is null ? match.Candidates : [chosen]);

        var changes = before.ChangesTo(draft);
        draft.Touch(keyHash, userId);
        if (!await repository.ReplaceAsync(draft, expectedVersion, cancellationToken))
        {
            return EmployeeDraftHandlerHelpers.Conflict<EmployeeDraftDecisionResponse>();
        }

        await historyRepository.AppendAsync(
            EmployeeDraftHistory.Row(draft, HcmAuditEventNames.DraftSimilarPersonDecided, changes, userId, protector),
            cancellationToken);
        await transaction.RecordAuditAsync(draft.Id, cancellationToken);

        return Done(await responses.ReadAsync(draft, request.CanViewSensitive, cancellationToken));
    }

    /// <summary>
    /// What the record says is taken over: from an employee the name and the date of birth, from the directory only the
    /// link. The kind is that of the candidate the service found, never of the request.
    /// </summary>
    private async Task<bool> LinkAsync(EmployeeDraftSession draft, SimilarCandidate chosen, CancellationToken cancellationToken)
    {
        draft.SimilarPersonDecision = SimilarPersonDecision.SamePerson;
        if (chosen.Kind == CandidateKind.Directory)
        {
            draft.LinkedEmployeeId = null;
            draft.LinkedPersonId = chosen.Key;
            return true;
        }

        if (await employees.GetDetailAsync(draft.TenantId, chosen.Key, cancellationToken) is not { } detail)
        {
            return false;
        }

        var employee = detail.Employee;
        // Opened as the employee's and sealed again as the draft's: a ciphertext is bound to its own record.
        var values = protector.Open(EmployeeProtectedRecord.Employee(draft.TenantId, employee.Id), employee.Protected);
        draft.LinkedEmployeeId = employee.Id;
        draft.LinkedPersonId = chosen.PersonId;
        draft.LegalFirstName = employee.LegalFirstName;
        draft.LegalMiddleName = employee.LegalMiddleName;
        draft.LegalLastName = employee.LegalLastName;
        if (values.DateOfBirth is { } born)
        {
            DraftEnteredValues.TakeDateOfBirth(draft, born, protector);
        }

        return true;
    }

    /// <summary>An employee and a request are read again when they are asked for; these cannot be.</summary>
    private static List<SeenDirectoryCandidate>? OnlyInTheDirectory(IReadOnlyList<SimilarCandidate> candidates)
        => candidates
            .Where(candidate => candidate.Kind == CandidateKind.Directory)
            .Select(candidate => new SeenDirectoryCandidate
            {
                PersonId = candidate.Key,
                FullName = candidate.FullName,
                EmployeeNumber = candidate.EmployeeNumber,
                Status = candidate.Status
            })
            .ToList() is { Count: > 0 } kept
            ? kept
            : null;

    private static Response<EmployeeDraftDecisionResponse> Done(EmployeeDraftResponse draft)
        => Response<EmployeeDraftDecisionResponse>.Success(new EmployeeDraftDecisionResponse(draft, null));

    /// <summary>The fields a decision may change, as the history writes them. The seen candidates are not among them.</summary>
    private sealed record Snapshot(IReadOnlyList<(string Field, string? Value)> Fields)
    {
        public static Snapshot Of(EmployeeDraftSession draft)
            => new(
            [
                (nameof(draft.SimilarPersonDecision), draft.SimilarPersonDecision?.ToString()),
                (nameof(draft.LinkedEmployeeId), draft.LinkedEmployeeId?.ToString("D")),
                (nameof(draft.LinkedPersonId), draft.LinkedPersonId?.ToString("D")),
                (nameof(draft.LegalFirstName), draft.LegalFirstName),
                (nameof(draft.LegalMiddleName), draft.LegalMiddleName),
                (nameof(draft.LegalLastName), draft.LegalLastName),
                (EmployeeSensitiveFieldNames.DateOfBirth, draft.DateOfBirth?.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture))
            ]);

        /// <summary>The decision is always written, also when it is the same answer to a new list.</summary>
        public IReadOnlyList<EmployeeFieldChange> ChangesTo(EmployeeDraftSession draft)
            => Fields.Zip(Of(draft).Fields)
                .Where(pair => pair.First.Field == nameof(draft.SimilarPersonDecision)
                               || !string.Equals(pair.First.Value, pair.Second.Value, StringComparison.Ordinal))
                .Select(pair => new EmployeeFieldChange { Field = pair.First.Field, OldValue = pair.First.Value, NewValue = pair.Second.Value })
                .ToArray();
    }
}
