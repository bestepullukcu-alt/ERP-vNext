namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster;

/// <summary>What a list of choices holds, or why it holds nothing.</summary>
/// <param name="State">
/// <c>ok</c>, <c>forbidden</c> (the caller lacks the permission named in <paramref name="Permission"/>), <c>unavailable</c>,
/// <c>needsCompany</c>, <c>needsUnit</c> or <c>needsStart</c>.
/// </param>
/// <param name="Selected">The saved choice by name, also when it is not among the items any more.</param>
public sealed record ChoiceList<T>(string State, IReadOnlyList<T> Items, string? Permission = null, T? Selected = default);

public sealed record UnitChoice(Guid Id, string Name);

/// <param name="AssignedToSameEmail">Held by a manual assignment to a user with the work e-mail of this draft.</param>
public sealed record PositionChoice(Guid Id, string Name, bool AssignedToSameEmail);

public sealed record EmployeeDraftOptionsResponse(
    ChoiceList<UnitChoice> Units,
    ChoiceList<PositionChoice> Positions,
    NamedValue Manager);

public static class ChoiceStates
{
    public const string Ok = "ok";
    public const string Forbidden = "forbidden";
    public const string Unavailable = "unavailable";
    public const string NeedsCompany = "needsCompany";
    public const string NeedsUnit = "needsUnit";
    public const string NeedsStart = "needsStart";
}

public static class FormPermissions
{
    public const string LegalEntities = "mdm.legal-entities.read";
    public const string Units = "platform.organization-units.read";
    public const string Positions = "platform.positions.read";
    public const string Assignments = "platform.position-assignments.read";
}

/// <summary>Whether a request could be sent as it is saved now, and what stands in the way. Codes only; the screen has the words.</summary>
/// <param name="Warnings">What is unusual but allowed; it does not change <paramref name="Ready"/>.</param>
/// <param name="BirthDateRulesHidden">
/// The date of birth is a record's and the caller may not see it: the rules that look at it are not judged for this caller.
/// It says nothing about whether they are kept.
/// </param>
public sealed record EmployeeDraftCheckResponse(
    bool Ready,
    IReadOnlyList<DraftMissingField> Missing,
    IReadOnlyList<DraftRuleError> Errors,
    IReadOnlyList<DraftRuleError> Warnings,
    bool BirthDateRulesHidden,
    IReadOnlyList<CandidateChoice> Candidates,
    DecisionView Decision,
    SearchView Search,
    IReadOnlyList<UnreadDependency> Dependencies);

/// <summary>
/// A person who may already be the one being hired. Name, employee number, unit, status and why: never a date of birth, an
/// e-mail address, a telephone number, a person id of an employee or of a request, or an account.
/// </summary>
/// <param name="Key">The employee id, the draft id of an open request, or the person id of the directory.</param>
/// <param name="Type"><c>employee</c>, <c>request</c> or <c>directory</c>.</param>
/// <param name="Selectable">
/// Whether the draft can be linked to the candidate. Another one can still be decided on as the same person: the draft is then
/// not linked, and the decision says that the person is employed or has an open request.
/// </param>
public sealed record CandidateChoice(
    Guid Key,
    string Type,
    string FullName,
    string? EmployeeNumber,
    NamedValue OrganizationUnit,
    string Status,
    IReadOnlyList<string> Reasons,
    bool Selectable);

/// <param name="State">
/// <c>none</c>, <c>required</c>, <c>samePerson</c>, <c>samePersonUnavailable</c>, <c>samePersonAlreadyEmployed</c>,
/// <c>samePersonOpenRequest</c> or <c>differentPerson</c>.
/// </param>
public sealed record DecisionView(string State, Guid? CandidateKey = null);

/// <param name="State"><c>ok</c>, <c>temporary</c> or <c>limitExceeded</c>.</param>
/// <param name="Scope">For a limit: <c>records</c> of this service, or the <c>directory</c>.</param>
public sealed record SearchView(string State, int? Limit = null, string? Scope = null);

public sealed record UnreadDependency(string Name, string State, string? Permission = null);

public static class DecisionStates
{
    public const string None = "none";
    public const string Required = "required";
    public const string SamePerson = "samePerson";
    public const string SamePersonUnavailable = "samePersonUnavailable";
    public const string SamePersonAlreadyEmployed = "samePersonAlreadyEmployed";
    public const string SamePersonOpenRequest = "samePersonOpenRequest";
    public const string DifferentPerson = "differentPerson";
}

public static class SearchStates
{
    public const string Ok = "ok";
    public const string Temporary = "temporary";
    public const string LimitExceeded = "limitExceeded";
}
