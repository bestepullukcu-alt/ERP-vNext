namespace Diten.HcmService.Domain.Entities;

public sealed class Employee : EntityBase
{
    public Guid PersonId { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string LegalFirstName { get; set; } = string.Empty;
    public string? LegalMiddleName { get; set; }
    public string LegalLastName { get; set; } = string.Empty;
    public string? PreferredName { get; set; }
    public string? NationalityCode { get; set; }
    public string? WorkEmail { get; set; }
    public string SensitivityLevel { get; set; } = "standard";

    // Sensitive: in memory only, set together with their protected form.
    public DateOnly? DateOfBirth { get; private set; }
    public string? PersonalEmail { get; private set; }
    public string? Phone { get; private set; }

    public EmployeeProtectedFields? Protected { get; private set; }

    // Read from older records only. The state and the dates of a new employee are on the employment record.
    public string? EmployeeStatus { get; set; }
    public string? WorkerType { get; set; }
    public string? EmploymentType { get; set; }
    public DateOnly? HireDate { get; set; }
    public DateOnly? TerminationDate { get; set; }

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
        Phone = values.MobilePhone;
    }
}
