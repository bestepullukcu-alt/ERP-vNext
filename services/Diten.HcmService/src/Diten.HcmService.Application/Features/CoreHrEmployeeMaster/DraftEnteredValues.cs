using Diten.HcmService.Application.Common.Protection;
using Diten.HcmService.Domain.Entities;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster;

/// <summary>
/// The name and the date of birth the owner of a draft had entered, while "the same person" puts a record's values over them.
/// They are kept once, before the first of these decisions, and given back when the decision goes. The sensitive values of the
/// draft have to be read before.
/// </summary>
internal static class DraftEnteredValues
{
    /// <summary>
    /// Kept only when the name is still the owner's. A draft that is linked already holds a record's name, or was linked before
    /// names were kept, and then nobody knows what the owner had entered.
    /// </summary>
    public static void KeepName(EmployeeDraftSession draft)
    {
        if (draft.SimilarPersonDecision == SimilarPersonDecision.SamePerson)
        {
            return;
        }

        draft.HasEnteredName = true;
        draft.EnteredFirstName = draft.LegalFirstName;
        draft.EnteredMiddleName = draft.LegalMiddleName;
        draft.EnteredLastName = draft.LegalLastName;
    }

    public static void GiveBackName(EmployeeDraftSession draft)
    {
        if (!draft.HasEnteredName)
        {
            return;
        }

        draft.LegalFirstName = draft.EnteredFirstName;
        draft.LegalMiddleName = draft.EnteredMiddleName;
        draft.LegalLastName = draft.EnteredLastName;
        draft.HasEnteredName = false;
        draft.EnteredFirstName = null;
        draft.EnteredMiddleName = null;
        draft.EnteredLastName = null;
    }

    /// <summary>Puts the record's date over the entered one and keeps that, with where it came from. An equal date stays whose it was.</summary>
    public static void TakeDateOfBirth(EmployeeDraftSession draft, DateOnly recorded, IEmployeeFieldProtector protector)
    {
        if (draft.DateOfBirth == recorded)
        {
            return;
        }

        if (draft.HasEnteredName || draft.DateOfBirthSource == DraftValueSource.User)
        {
            draft.HasEnteredDateOfBirth = true;
            draft.EnteredDateOfBirthSource = draft.DateOfBirthSource;
            Write(draft, recorded, entered: draft.DateOfBirth, protector);
        }
        else
        {
            Write(draft, recorded, entered: null, protector);
        }

        draft.DateOfBirthSource = DraftValueSource.Record;
    }

    /// <summary>
    /// Takes a record's date away: the entered one comes back with where it came from. Without a kept one, in a draft that was
    /// linked before dates were kept, a date that is not known to be the owner's is emptied.
    /// </summary>
    public static void GiveBackDateOfBirth(EmployeeDraftSession draft, IEmployeeFieldProtector protector)
    {
        if (draft.HasEnteredDateOfBirth)
        {
            var source = draft.EnteredDateOfBirthSource;
            Write(draft, draft.EnteredDateOfBirth, entered: null, protector);
            draft.DateOfBirthSource = source;
            draft.HasEnteredDateOfBirth = false;
            draft.EnteredDateOfBirthSource = null;
        }
        else if (draft.SimilarPersonDecision == SimilarPersonDecision.SamePerson
                 && !draft.HasEnteredName
                 && draft.DateOfBirth is not null
                 && draft.DateOfBirthSource != DraftValueSource.User)
        {
            Write(draft, null, entered: null, protector);
            draft.DateOfBirthSource = null;
        }
    }

    private static void Write(EmployeeDraftSession draft, DateOnly? born, DateOnly? entered, IEmployeeFieldProtector protector)
    {
        var values = draft.SensitiveValues with { DateOfBirth = born, EnteredDateOfBirth = entered };
        draft.ReplaceSensitiveValues(values, protector.Seal(EmployeeProtectedRecord.Draft(draft.TenantId, draft.Id), values));
    }
}
