using Diten.HcmService.Application.Common.Serialization;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster;

public sealed record EmployeeDraftCreateRequest(
    string? SourceContext,
    string? ClientReference,
    string IdempotencyKey);

public sealed record EmployeeDraftCreateResponse(
    Guid DraftSessionId,
    string RequestStatus,
    int Version,
    string ETag,
    DateTimeOffset CreatedAt);

/// <summary>
/// A partial change of the draft. A field that is not sent stays as it is; <c>null</c>, or text that is blank, empties it.
/// Fields the server owns (owner, state, submission) are not here, so sending them has no effect.
/// </summary>
public sealed record EmployeeDraftPatchRequest(
    string IdempotencyKey,
    PatchField<Guid?> LegalEntityId = default,
    PatchField<DateOnly?> PlannedStartDate = default,
    PatchField<string> WorkerType = default,
    PatchField<string> LegalFirstName = default,
    PatchField<string> LegalMiddleName = default,
    PatchField<string> LegalLastName = default,
    PatchField<DateOnly?> DateOfBirth = default,
    PatchField<string> WorkEmail = default,
    PatchField<Guid?> OrganizationUnitId = default,
    PatchField<Guid?> PositionId = default,
    PatchField<string> ContractType = default,
    PatchField<DateOnly?> ContractEndDate = default,
    PatchField<string> WorkMode = default,
    PatchField<DateOnly?> ProbationEndDate = default,
    PatchField<DateOnly?> FirstHireDate = default,
    PatchField<string> PersonalEmail = default,
    PatchField<string> MobilePhone = default);

/// <summary>The whole draft; only its owner reads it, so nothing is masked.</summary>
public sealed record EmployeeDraftResponse(
    Guid DraftSessionId,
    string RequestStatus,
    Guid? LegalEntityId,
    DateOnly? PlannedStartDate,
    string? WorkerType,
    string? LegalFirstName,
    string? LegalMiddleName,
    string? LegalLastName,
    DateOnly? DateOfBirth,
    string? WorkEmail,
    Guid? OrganizationUnitId,
    Guid? PositionId,
    string? ContractType,
    DateOnly? ContractEndDate,
    string? WorkMode,
    DateOnly? ProbationEndDate,
    DateOnly? FirstHireDate,
    string? PersonalEmail,
    string? MobilePhone,
    int Version,
    string ETag,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    string? SimilarPersonDecision = null,
    bool NameLocked = false,
    bool DateOfBirthLocked = false,
    bool DateOfBirthOnRecord = false);

/// <param name="Decision">
/// <c>SamePerson</c> or <c>DifferentPerson</c>. Whether the same person is already employed or has an open request is found by
/// the service and is not accepted from the caller.
/// </param>
/// <param name="CandidateKey">The chosen candidate, for <c>SamePerson</c>.</param>
/// <param name="SeenCandidateKeys">The candidates that were on the screen.</param>
public sealed record EmployeeDraftDecisionRequest(
    string? IdempotencyKey,
    string? Decision,
    Guid? CandidateKey,
    IReadOnlyList<Guid>? SeenCandidateKeys);

/// <summary>The draft after the decision; or, when the list on the screen is no longer the list, the candidates there are now.</summary>
public sealed record EmployeeDraftDecisionResponse(EmployeeDraftResponse? Draft, IReadOnlyList<CandidateChoice>? Candidates);

public sealed record EmployeeDraftCancelRequest(string? IdempotencyKey, string? Reason);

public sealed record EmployeeDraftCancelResponse(Guid DraftSessionId, string RequestStatus, int Version, string ETag);

public sealed record ReferenceValidationItem(
    string ReferenceType,
    string ReferenceId,
    string Status,
    bool IsReferenceable,
    string Provider,
    string? ReasonCode,
    IReadOnlyDictionary<string, string> SafeDisplayMetadata);

public sealed record DraftSubmitRequest(
    string IdempotencyKey,
    string? ETag);

public sealed record DraftSubmitResponse(
    Guid DraftSessionId,
    string WorkflowStatus,
    Guid? WorkflowInstanceId,
    string WorkflowDefinitionKey,
    int? WorkflowDefinitionVersion,
    string WorkflowBusinessKey,
    bool WorkflowStartDeferred,
    IReadOnlyList<string> BlockingReasons,
    int Version,
    string ETag);
