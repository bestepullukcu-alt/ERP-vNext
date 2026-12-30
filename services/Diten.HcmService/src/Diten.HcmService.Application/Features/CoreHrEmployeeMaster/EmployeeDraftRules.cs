using Diten.HcmService.Domain.Entities;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster;

/// <summary>A required field that is empty, with the step of the form it is entered in.</summary>
public sealed record DraftMissingField(string Field, int Step);

/// <summary>A rule a field does not keep. The reason is a code; the screen has the sentence.</summary>
public sealed record DraftRuleError(string Field, int Step, string Reason);

public static class DraftRuleReasons
{
    public const string NotBeforeToday = "notBeforeToday";
    public const string BeforeStart = "beforeStart";
    public const string BeforeToday = "beforeToday";
    public const string AfterStart = "afterStart";
    public const string MustBeEmpty = "mustBeEmpty";
    public const string NotReferenceable = "notReferenceable";
    public const string NotOpen = "notOpen";
    public const string Occupied = "occupied";
}

/// <summary>
/// The one place that says which fields a hiring request needs and how its values relate. Saving a draft only checks form and
/// length; the check of the form, the submission and the decision all ask here.
/// </summary>
public static class EmployeeDraftRules
{
    /// <summary>The fields every request needs, in the order of the form, with their step.</summary>
    public static readonly IReadOnlyList<DraftMissingField> Required =
    [
        new("legalEntityId", 1),
        new("plannedStartDate", 1),
        new("workerType", 1),
        new("legalFirstName", 1),
        new("legalLastName", 1),
        new("dateOfBirth", 1),
        new("workEmail", 1),
        new("organizationUnitId", 2),
        new("positionId", 2),
        new("contractType", 2)
    ];

    /// <summary>The field that is required for a fixed-term contract only.</summary>
    public static readonly DraftMissingField ContractEndDate = new("contractEndDate", 2);

    public const string FixedTerm = "fixed-term";

    public static IReadOnlyList<DraftMissingField> Missing(EmployeeDraftSession draft)
    {
        ArgumentNullException.ThrowIfNull(draft);
        var missing = Required.Where(field => IsEmpty(draft, field.Field)).ToList();
        if (string.Equals(draft.ContractType, FixedTerm, StringComparison.Ordinal) && draft.ContractEndDate is null)
        {
            missing.Add(ContractEndDate);
        }

        return missing;
    }

    /// <summary>
    /// The relations between the values. <paramref name="today"/> is the day in the time zone of the chosen company; without
    /// it the two rules that look at today are not judged, and the caller must not call the request ready.
    /// </summary>
    public static IReadOnlyList<DraftRuleError> Errors(EmployeeDraftSession draft, DateOnly? today)
    {
        ArgumentNullException.ThrowIfNull(draft);
        var errors = new List<DraftRuleError>();
        var start = draft.PlannedStartDate;

        if (today is { } now && draft.DateOfBirth is { } born && born >= now)
        {
            errors.Add(new("dateOfBirth", 1, DraftRuleReasons.NotBeforeToday));
        }

        if (string.Equals(draft.ContractType, FixedTerm, StringComparison.Ordinal))
        {
            if (draft.ContractEndDate is { } end)
            {
                if (start is { } first && end < first)
                {
                    errors.Add(new("contractEndDate", 2, DraftRuleReasons.BeforeStart));
                }
                else if (today is { } current && end < current)
                {
                    errors.Add(new("contractEndDate", 2, DraftRuleReasons.BeforeToday));
                }
            }
        }
        else if (draft.ContractEndDate is not null)
        {
            errors.Add(new("contractEndDate", 2, DraftRuleReasons.MustBeEmpty));
        }

        if (start is { } begin && draft.ProbationEndDate is { } probation && probation < begin)
        {
            errors.Add(new("probationEndDate", 2, DraftRuleReasons.BeforeStart));
        }

        if (start is { } beginning && draft.FirstHireDate is { } firstHire && firstHire > beginning)
        {
            errors.Add(new("firstHireDate", 2, DraftRuleReasons.AfterStart));
        }

        return errors;
    }

    private static bool IsEmpty(EmployeeDraftSession draft, string field)
        => field switch
        {
            "legalEntityId" => draft.LegalEntityId is not { } company || company == Guid.Empty,
            "plannedStartDate" => draft.PlannedStartDate is null,
            "workerType" => string.IsNullOrWhiteSpace(draft.WorkerType),
            "legalFirstName" => string.IsNullOrWhiteSpace(draft.LegalFirstName),
            "legalLastName" => string.IsNullOrWhiteSpace(draft.LegalLastName),
            "dateOfBirth" => draft.DateOfBirth is null,
            "workEmail" => string.IsNullOrWhiteSpace(draft.WorkEmail),
            "organizationUnitId" => draft.OrganizationUnitId is not { } unit || unit == Guid.Empty,
            "positionId" => draft.PositionId is not { } position || position == Guid.Empty,
            "contractType" => string.IsNullOrWhiteSpace(draft.ContractType),
            _ => throw new ArgumentOutOfRangeException(nameof(field))
        };
}
