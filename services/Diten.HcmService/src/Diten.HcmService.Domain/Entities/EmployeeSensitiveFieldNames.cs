namespace Diten.HcmService.Domain.Entities;

/// <summary>The fields that are stored only encrypted, by the names the records and the change history use.</summary>
public static class EmployeeSensitiveFieldNames
{
    public const string DateOfBirth = "DateOfBirth";
    public const string PersonalEmail = "PersonalEmail";
    public const string MobilePhone = "MobilePhone";

    /// <summary>
    /// The date of birth the owner of a draft had entered before a record's date was put over it. It is only stored on the
    /// draft and never written to the history, so it is not one of <see cref="All"/>.
    /// </summary>
    public const string EnteredDateOfBirth = "entered-dob";

    /// <summary>The employee record's name for the mobile phone.</summary>
    public const string Phone = "Phone";

    public static readonly IReadOnlyList<string> All = [DateOfBirth, PersonalEmail, MobilePhone, Phone];

    public static bool Contains(string field) => All.Contains(field, StringComparer.Ordinal);
}
