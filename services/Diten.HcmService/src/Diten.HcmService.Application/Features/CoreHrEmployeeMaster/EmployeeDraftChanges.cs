using System.Globalization;
using Diten.HcmService.Application.Common.Protection;
using Diten.HcmService.Application.Common.Serialization;
using Diten.HcmService.Domain.Entities;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster;

/// <summary>Applies a partial change to a draft and says which fields really changed, with the old and the new value.</summary>
internal static class EmployeeDraftChanges
{
    /// <summary>
    /// Compares the clear values: an encrypted value is different on every write and would make every request a change. When one
    /// sensitive value changes, all of them are encrypted again, because the record carries one key version.
    /// </summary>
    public static IReadOnlyList<EmployeeFieldChange> Apply(
        EmployeeDraftSession draft,
        EmployeeDraftPatchRequest request,
        IEmployeeFieldProtector protector)
    {
        var changes = new List<EmployeeFieldChange>();

        draft.LegalEntityId = Next(changes, nameof(draft.LegalEntityId), draft.LegalEntityId, request.LegalEntityId);
        draft.PlannedStartDate = Next(changes, nameof(draft.PlannedStartDate), draft.PlannedStartDate, request.PlannedStartDate);
        draft.WorkerType = Next(changes, nameof(draft.WorkerType), draft.WorkerType, Trimmed(request.WorkerType));
        draft.LegalFirstName = Next(changes, nameof(draft.LegalFirstName), draft.LegalFirstName, Trimmed(request.LegalFirstName));
        draft.LegalMiddleName = Next(changes, nameof(draft.LegalMiddleName), draft.LegalMiddleName, Trimmed(request.LegalMiddleName));
        draft.LegalLastName = Next(changes, nameof(draft.LegalLastName), draft.LegalLastName, Trimmed(request.LegalLastName));
        draft.WorkEmail = Next(changes, nameof(draft.WorkEmail), draft.WorkEmail, LowerCase(Trimmed(request.WorkEmail)));
        draft.OrganizationUnitId = Next(changes, nameof(draft.OrganizationUnitId), draft.OrganizationUnitId, request.OrganizationUnitId);
        draft.PositionId = Next(changes, nameof(draft.PositionId), draft.PositionId, request.PositionId);
        draft.ContractType = Next(changes, nameof(draft.ContractType), draft.ContractType, Trimmed(request.ContractType));
        draft.ContractEndDate = Next(changes, nameof(draft.ContractEndDate), draft.ContractEndDate, request.ContractEndDate);
        draft.WorkMode = Next(changes, nameof(draft.WorkMode), draft.WorkMode, Trimmed(request.WorkMode));
        draft.ProbationEndDate = Next(changes, nameof(draft.ProbationEndDate), draft.ProbationEndDate, request.ProbationEndDate);
        draft.FirstHireDate = Next(changes, nameof(draft.FirstHireDate), draft.FirstHireDate, request.FirstHireDate);

        var openChanges = changes.Count;
        var sensitive = new EmployeeSensitiveValues(
            Next(changes, EmployeeSensitiveFieldNames.DateOfBirth, draft.DateOfBirth, request.DateOfBirth),
            // Kept as it was written; only its digest is made from the normalized form.
            Next(changes, EmployeeSensitiveFieldNames.PersonalEmail, draft.PersonalEmail, EmptyIfBlank(request.PersonalEmail)),
            Next(changes, EmployeeSensitiveFieldNames.MobilePhone, draft.MobilePhone, Trimmed(request.MobilePhone)))
        {
            // Not of this request, but sealed with the others: left out here it would be lost.
            EnteredDateOfBirth = draft.EnteredDateOfBirth
        };
        if (changes.Any(change => change.Field == EmployeeSensitiveFieldNames.DateOfBirth))
        {
            // The new date is what the owner entered now, so an older one that was kept is not given back over it.
            draft.DateOfBirthSource = DraftValueSource.User;
            draft.HasEnteredDateOfBirth = false;
            draft.EnteredDateOfBirthSource = null;
            sensitive = sensitive with { EnteredDateOfBirth = null };
        }

        if (changes.Count > openChanges)
        {
            draft.ReplaceSensitiveValues(sensitive, protector.Seal(EmployeeProtectedRecord.Draft(draft.TenantId, draft.Id), sensitive));
        }

        return changes;
    }

    private static T? Next<T>(List<EmployeeFieldChange> changes, string field, T? current, PatchField<T> sent)
    {
        if (!sent.IsSet || EqualityComparer<T?>.Default.Equals(current, sent.Value))
        {
            return current;
        }

        changes.Add(new EmployeeFieldChange { Field = field, OldValue = ToText(current), NewValue = ToText(sent.Value) });
        return sent.Value;
    }

    private static PatchField<string> Trimmed(PatchField<string> sent)
        => sent.IsSet ? PatchField<string>.Of(string.IsNullOrWhiteSpace(sent.Value) ? null : sent.Value.Trim()) : sent;

    private static PatchField<string> EmptyIfBlank(PatchField<string> sent)
        => sent.IsSet && string.IsNullOrWhiteSpace(sent.Value) ? PatchField<string>.Of(null) : sent;

    private static PatchField<string> LowerCase(PatchField<string> sent)
        => sent.IsSet ? PatchField<string>.Of(sent.Value?.ToLowerInvariant()) : sent;

    private static string? ToText<T>(T? value)
        => value switch
        {
            null => null,
            Guid id => id.ToString("D"),
            DateOnly day => day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            _ => value.ToString()
        };
}
