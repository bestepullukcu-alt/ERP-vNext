namespace Diten.Web.Models.HCM.Employees;

/// <summary>
/// The fields of the hiring form. Every value is empty on the server side: the script reads the draft through the proxy and
/// sends back what changed, so no value of a person is rendered into the page.
/// </summary>
public sealed class EmployeeFormViewModel
{
    public Guid? DraftSessionId { get; set; }

    /// <summary>Whether the fields that do not work yet are drawn, closed. The server decides; the browser is not told.</summary>
    public bool ShowPendingFields { get; set; }

    public Guid? LegalEntityId { get; set; }

    public DateOnly? PlannedStartDate { get; set; }

    public string? WorkerType { get; set; }

    public string? LegalFirstName { get; set; }

    public string? LegalMiddleName { get; set; }

    public string? LegalLastName { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public string? WorkEmail { get; set; }

    public Guid? OrganizationUnitId { get; set; }

    public Guid? PositionId { get; set; }

    public string? ContractType { get; set; }

    public DateOnly? ContractEndDate { get; set; }

    public string? WorkMode { get; set; }

    public DateOnly? ProbationEndDate { get; set; }

    public DateOnly? FirstHireDate { get; set; }

    public string? PersonalEmail { get; set; }

    public string? MobilePhone { get; set; }
}
