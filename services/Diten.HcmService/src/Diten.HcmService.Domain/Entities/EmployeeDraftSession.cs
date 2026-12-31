namespace Diten.HcmService.Domain.Entities;

/// <summary>A hiring request, from the first save to its final decision. Only its owner reads and edits it in full.</summary>
public sealed class EmployeeDraftSession : EntityBase
{
    /// <summary>Who opened the draft; taken from the signed token and never changed. Records written before this field have none.</summary>
    public Guid OwnerUserId { get; set; }

    public EmployeeDraftRequestStatus RequestStatus { get; set; } = EmployeeDraftRequestStatus.Draft;
    public int SubmissionNo { get; set; }

    /// <summary>True until the request is approved or cancelled; one person can have one open request.</summary>
    public bool IsOpen { get; set; } = true;

    // Step 1
    public Guid? LegalEntityId { get; set; }
    public DateOnly? PlannedStartDate { get; set; }
    public string? WorkerType { get; set; }
    public string? LegalFirstName { get; set; }
    public string? LegalMiddleName { get; set; }
    public string? LegalLastName { get; set; }
    public string? WorkEmail { get; set; }

    // Step 2
    public Guid? OrganizationUnitId { get; set; }
    public Guid? PositionId { get; set; }
    public string? ContractType { get; set; }
    public DateOnly? ContractEndDate { get; set; }
    public string? WorkMode { get; set; }
    public DateOnly? ProbationEndDate { get; set; }
    public DateOnly? FirstHireDate { get; set; }

    // Steps 1 and 3, sensitive: in memory only, set together with their protected form.
    public DateOnly? DateOfBirth { get; private set; }
    public string? PersonalEmail { get; private set; }
    public string? MobilePhone { get; private set; }

    /// <summary>
    /// The date of birth the owner had entered before the record's date was put over it. In memory only, like the others.
    /// </summary>
    public DateOnly? EnteredDateOfBirth { get; private set; }

    public EmployeeProtectedFields? Protected { get; private set; }

    /// <summary>
    /// Who gave the date of birth. Nothing means that it is not known, as in a draft older than this mark: the date is then
    /// treated as if it came from a record.
    /// </summary>
    public DraftValueSource? DateOfBirthSource { get; set; }

    public Guid? LinkedPersonId { get; set; }
    public Guid? LinkedEmployeeId { get; set; }
    public SimilarPersonDecision? SimilarPersonDecision { get; set; }

    /// <summary>The chosen candidate of the two decisions that do not link the draft. It is not a link.</summary>
    public Guid? SimilarPersonCandidateKey { get; set; }

    /// <summary>The candidates the owner saw when the decision was taken; only their ids.</summary>
    public List<Guid>? SeenCandidateKeys { get; set; }

    /// <summary>Those of the candidates behind the decision that only the directory knew.</summary>
    public List<SeenDirectoryCandidate>? SeenDirectoryCandidates { get; set; }

    // What the owner had entered before "the same person" locked it. "Was kept" is not the same as "was empty when it was
    // kept", and a draft that was linked before this existed kept nothing.
    public bool HasEnteredName { get; set; }
    public string? EnteredFirstName { get; set; }
    public string? EnteredMiddleName { get; set; }
    public string? EnteredLastName { get; set; }
    public bool HasEnteredDateOfBirth { get; set; }
    public DraftValueSource? EnteredDateOfBirthSource { get; set; }

    // Set when the request is sent for approval; a draft that was never sent has neither.
    public DateTimeOffset? SubmittedAtUtc { get; set; }
    public List<Guid>? CandidateUserIds { get; set; }

    public string? SourceContext { get; set; }
    public string? ClientReference { get; set; }
    public string CreateIdempotencyKeyHash { get; set; } = string.Empty;
    public List<string> OperationIdempotencyKeyHashes { get; set; } = [];

    public EmployeeSensitiveValues SensitiveValues
        => new(DateOfBirth, PersonalEmail, MobilePhone) { EnteredDateOfBirth = EnteredDateOfBirth };

    /// <summary>Changes the sensitive values: the clear values and what the store will hold always change together.</summary>
    public void ReplaceSensitiveValues(EmployeeSensitiveValues values, EmployeeProtectedFields? protectedFields)
    {
        ArgumentNullException.ThrowIfNull(values);
        RevealSensitiveValues(values);
        Protected = protectedFields;
    }

    /// <summary>Fills the clear values that were read from <see cref="Protected"/>; what the store holds does not change.</summary>
    public void RevealSensitiveValues(EmployeeSensitiveValues values)
    {
        ArgumentNullException.ThrowIfNull(values);
        DateOfBirth = values.DateOfBirth;
        PersonalEmail = values.PersonalEmail;
        MobilePhone = values.MobilePhone;
        EnteredDateOfBirth = values.EnteredDateOfBirth;
    }

    /// <summary>Marks one applied change: the next version, who made it, and the key that must not apply it twice.</summary>
    public void Touch(string idempotencyKeyHash, Guid? changedBy)
    {
        Version += 1;
        UpdatedAt = DateTimeOffset.UtcNow;
        UpdatedBy = changedBy;
        OperationIdempotencyKeyHashes.Add(idempotencyKeyHash);
    }
}
