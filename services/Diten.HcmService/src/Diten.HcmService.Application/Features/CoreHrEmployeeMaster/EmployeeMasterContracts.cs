using System.Text.Json.Serialization;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster;

/// <summary>A name that is read from another module, or why there is none. An empty name never stands for "none".</summary>
public sealed record NamedValue(string State, string? Name = null)
{
    public const string Ok = "ok";
    public const string None = "none";
    public const string Forbidden = "forbidden";
    public const string NotFound = "notFound";
    public const string Unavailable = "unavailable";
    public const string Removed = "removed";

    public static NamedValue Of(string name) => new(Ok, name);
}

public sealed record EmployeeRegistryRowResponse(
    string Kind,
    Guid Id,
    string EmployeeNumber,
    string FullName,
    NamedValue LegalEntity,
    NamedValue OrganizationUnit,
    NamedValue Position,
    NamedValue Manager,
    DateOnly? StartDate,
    string Status,
    string ETag,
    bool IsOwnDraft = false)
{
    public const string EmployeeKind = "employee";
    public const string RequestKind = "request";
}

/// <param name="LegalEntityOptions">
/// The choices of the company filter: the companies of every row the list can show, whatever is searched, filtered, viewed or
/// paged. Nothing when their names cannot be read, and then the filter is not drawn.
/// </param>
public sealed record EmployeeRegistrySearchResponse(
    IReadOnlyList<EmployeeRegistryRowResponse> Items,
    long Total,
    long FilteredTotal,
    DirectoryStates Directory,
    IReadOnlyList<LegalEntityChoice>? LegalEntityOptions = null);

public sealed record LegalEntityChoice(Guid Id, string Name);

/// <summary>Whether the two directories behind the names answered.</summary>
public sealed record DirectoryStates(string OrganizationUnits, string Positions);

/// <summary>
/// The sensitive values, only in an answer to someone who may see them; an empty one was never entered. An answer without
/// this object says that they are hidden.
/// </summary>
public sealed record EmployeeSensitiveResponse(DateOnly? DateOfBirth, string? PersonalEmail, string? MobilePhone);

public sealed record EmployeeDetailResponse(
    string EmployeeNumber,
    string FullName,
    string FirstName,
    string? MiddleName,
    string LastName,
    string Status,
    DateOnly? StartDate,
    string? WorkerType,
    NamedValue LegalEntity,
    NamedValue OrganizationUnit,
    NamedValue Position,
    NamedValue Manager,
    string? WorkEmail,
    string? ContractType,
    DateOnly? ContractEndDate,
    string? WorkMode,
    DateOnly? ProbationEndDate,
    DateOnly? FirstHireDate,
    bool SensitiveHidden,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] EmployeeSensitiveResponse? Sensitive);

public sealed record EmployeeDraftSummaryResponse(
    string FullName,
    string RequestStatus,
    NamedValue Owner,
    NamedValue LegalEntity,
    NamedValue OrganizationUnit,
    NamedValue Position,
    NamedValue Manager,
    DateOnly? StartDate,
    string? WorkerType,
    string? ContractType,
    DateOnly? ContractEndDate,
    string? WorkMode,
    string? WorkEmail,
    DateTimeOffset? SubmittedAtUtc,
    SimilarPersonSummaryResponse? SimilarPerson,
    string ETag,
    bool SensitiveHidden,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] EmployeeSensitiveResponse? Sensitive);

/// <summary>The decision about the similar people and the records that were looked at for it; nothing without a decision.</summary>
/// <param name="Decision">The same words as the decision of the draft.</param>
public sealed record SimilarPersonSummaryResponse(string Decision, IReadOnlyList<SeenRecordResponse> Records);

/// <summary>
/// A record that was looked at. Why it was a candidate is not said, nor any date or contact value. One that cannot be read
/// any more is still listed, with <paramref name="Readable"/> false and no other value.
/// </summary>
public sealed record SeenRecordResponse(bool Readable, string? FullName = null, string? EmployeeNumber = null, string? Status = null);

/// <summary>One changed field. A hidden or a technical value has no old and no new value in the answer at all.</summary>
public sealed record EmployeeHistoryChangeResponse(
    string Field,
    bool Hidden,
    bool Reference,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? OldValue,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? NewValue);

public sealed record EmployeeHistoryItemResponse(
    DateTimeOffset OccurredAtUtc,
    string Event,
    NamedValue Actor,
    string? Reason,
    IReadOnlyList<EmployeeHistoryChangeResponse> Changes);

public sealed record EmployeeHistoryResponse(IReadOnlyList<EmployeeHistoryItemResponse> Items, long Total);

public sealed record EmployeeProfilePatchRequest(
    [property: JsonPropertyName("etag")] string ETag,
    string? LegalFirstName,
    string? LegalMiddleName,
    string? LegalLastName,
    string? PreferredName,
    DateOnly? DateOfBirth,
    string? NationalityCode,
    string? WorkEmail,
    string? PersonalEmail,
    string? Phone,
    string? SensitivityLevel,
    string IdempotencyKey);

public sealed record EmploymentRecordPatchRequest(
    [property: JsonPropertyName("etag")] string ETag,
    Guid? LegalEntityId,
    Guid? OrganizationUnitId,
    Guid? PositionId,
    DateOnly? StartDate,
    DateOnly? EndDate,
    string? ContractType,
    string? ProbationStatus,
    DateOnly? ProbationEndDate,
    string? EmploymentStatus,
    string IdempotencyKey);

public sealed record EmployeeStatusCommandRequest(
    [property: JsonPropertyName("etag")] string ETag,
    string NewStatus,
    DateOnly EffectiveDate,
    string? ReasonCategory,
    string? ReasonNote,
    Guid? WorkflowReferenceId,
    Guid? EvidenceReferenceId,
    string IdempotencyKey);

public sealed record EmployeeDocumentLinkRequest(
    [property: JsonPropertyName("etag")] string ETag,
    Guid EvidenceId,
    string DocumentType,
    string VisibilityLevel,
    Guid RetentionPolicyId,
    string IdempotencyKey);

public sealed record DataQualityCasePatchRequest(
    [property: JsonPropertyName("etag")] string ETag,
    Guid? AssignedTo,
    string? Status,
    string? ResolutionNote,
    string IdempotencyKey);
