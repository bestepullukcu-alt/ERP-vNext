using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Domain.Repositories;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster;

/// <summary>The units, positions and assignments as they are now, and what the service itself holds of them.</summary>
public sealed class PlacementFacts
{
    public required DirectoryRead<OrganizationUnitEntry> Units { get; init; }

    public required DirectoryRead<PositionEntry> Positions { get; init; }

    public required DirectoryRead<PositionAssignmentEntry> Assignments { get; init; }

    public required IReadOnlySet<Guid> HeldByEmployment { get; init; }

    public required IReadOnlyDictionary<Guid, string> Emails { get; init; }

    /// <summary>A unit of the company that is open at the start and has no end written.</summary>
    public bool IsOpenUnit(OrganizationUnitEntry unit, Guid company, DateOnly? start)
        => unit.LegalEntityId == company && !unit.IsArchived && IsOpen(unit.Status, unit.EffectiveFrom, unit.EffectiveTo, start);

    public bool IsOpenPosition(PositionEntry position, Guid unit, DateOnly? start)
        => position.OrganizationUnitId == unit && !position.IsArchived && IsOpen(position.Status, position.EffectiveFrom, position.EffectiveTo, start);

    /// <summary>
    /// Whether nobody holds the position: no current employment of the service, and no primary assignment of the directory
    /// that runs at the start or after it. An assignment to a user with the work e-mail of the request does not count.
    /// </summary>
    public (bool Free, bool SameEmail) Occupancy(Guid positionId, DateOnly start, string? workEmail)
    {
        if (HeldByEmployment.Contains(positionId))
        {
            return (false, false);
        }

        var sameEmail = false;
        foreach (var assignment in Assignments.Entries.Values)
        {
            if (assignment.PositionId != positionId || assignment.IsCancelled
                || !string.Equals(assignment.AssignmentType, "Primary", StringComparison.OrdinalIgnoreCase)
                || (assignment.EffectiveTo is { } end && end < start))
            {
                continue;
            }

            if (!string.IsNullOrWhiteSpace(workEmail) && Emails.TryGetValue(assignment.UserId, out var email)
                && string.Equals(email.Trim(), workEmail, StringComparison.OrdinalIgnoreCase))
            {
                sameEmail = true;
                continue;
            }

            return (false, false);
        }

        return (true, sameEmail);
    }

    private static bool IsOpen(string? status, DateOnly? from, DateOnly? to, DateOnly? start)
        => string.Equals(status, "Active", StringComparison.OrdinalIgnoreCase)
           && to is null
           && (start is null || from is null || from <= start);
}

/// <summary>Reads what the choice of a unit and a position stands on, as the calling user.</summary>
public sealed class DraftPlacementReader(
    IDirectoryClient directory,
    IUserContactClient contacts,
    IEmployeeRepository employees)
{
    public async Task<PlacementFacts> ReadAsync(EmployeeDraftSession draft, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(draft);
        var units = await directory.ReadOrganizationUnitsAsync(cancellationToken);
        var positions = await directory.ReadPositionsAsync(cancellationToken);
        var assignments = await directory.ReadPositionAssignmentsAsync(cancellationToken);

        var inUnit = positions.Entries.Where(entry => entry.Value.OrganizationUnitId == draft.OrganizationUnitId).Select(entry => entry.Key).ToList();
        if (draft.PositionId is { } chosen && !inUnit.Contains(chosen))
        {
            inUnit.Add(chosen);
        }

        var held = await employees.ListHeldPositionsAsync(draft.TenantId, inUnit, cancellationToken);
        var users = assignments.Entries.Values
            .Where(assignment => inUnit.Contains(assignment.PositionId) && !assignment.IsCancelled)
            .Select(assignment => assignment.UserId)
            .Distinct()
            .ToArray();
        // The e-mail only decides the one exception, so it is asked for only when there is a work e-mail to compare with.
        var emails = users.Length == 0 || string.IsNullOrWhiteSpace(draft.WorkEmail)
            ? new Dictionary<Guid, string>()
            : await contacts.ResolveEmailsAsync(users, cancellationToken);

        return new PlacementFacts { Units = units, Positions = positions, Assignments = assignments, HeldByEmployment = held, Emails = emails };
    }

    /// <summary>The choices the form offers for the draft as it is saved.</summary>
    public async Task<EmployeeDraftOptionsResponse> OptionsAsync(EmployeeDraftSession draft, CancellationToken cancellationToken)
    {
        var facts = await ReadAsync(draft, cancellationToken);
        var manager = draft.PositionId is null
            ? new NamedValue(NamedValue.None)
            : (await EmployeeManagerResolver.ResolveAsync(
                draft.TenantId,
                [new EmployeeManagerResolver.Subject(draft.Id, draft.PositionId, null)],
                facts.Positions,
                employees,
                cancellationToken))[draft.Id];
        var positions = PositionsOf(facts, draft) with { Selected = SavedPositionOf(facts, draft) };
        return new EmployeeDraftOptionsResponse(UnitsOf(facts, draft), positions, manager);
    }

    /// <summary>
    /// The name of the saved position, offered or not. It is what the caller's own reading of the directory holds, and only
    /// for a position in a unit of the draft's company. A list that could not be read holds nothing, so names nothing.
    /// </summary>
    private static PositionChoice? SavedPositionOf(PlacementFacts facts, EmployeeDraftSession draft)
        => draft.PositionId is { } id
           && facts.Positions.Entries.TryGetValue(id, out var position)
           && position.OrganizationUnitId is { } unit
           && facts.Units.Entries.TryGetValue(unit, out var held)
           && held.LegalEntityId == draft.LegalEntityId
            ? new PositionChoice(id, position.Name, false)
            : null;

    private static ChoiceList<UnitChoice> UnitsOf(PlacementFacts facts, EmployeeDraftSession draft)
    {
        if (facts.Units.State != NamedValue.Ok)
        {
            return new(facts.Units.State, [], FormPermissions.Units);
        }

        if (draft.LegalEntityId is not { } company)
        {
            return new(ChoiceStates.NeedsCompany, []);
        }

        return new(ChoiceStates.Ok, facts.Units.Entries
            .Where(entry => facts.IsOpenUnit(entry.Value, company, draft.PlannedStartDate))
            .Select(entry => new UnitChoice(entry.Key, entry.Value.Name))
            .OrderBy(unit => unit.Name, StringComparer.Ordinal)
            .ToArray());
    }

    private static ChoiceList<PositionChoice> PositionsOf(PlacementFacts facts, EmployeeDraftSession draft)
    {
        if (facts.Positions.State != NamedValue.Ok)
        {
            return new(facts.Positions.State, [], FormPermissions.Positions);
        }

        // Without the assignments a taken position would be offered as free.
        if (facts.Assignments.State != NamedValue.Ok)
        {
            return new(facts.Assignments.State, [], FormPermissions.Assignments);
        }

        if (draft.OrganizationUnitId is not { } unit)
        {
            return new(ChoiceStates.NeedsUnit, []);
        }

        if (draft.PlannedStartDate is not { } start)
        {
            return new(ChoiceStates.NeedsStart, []);
        }

        var free = new List<PositionChoice>();
        foreach (var (id, position) in facts.Positions.Entries)
        {
            if (!facts.IsOpenPosition(position, unit, start))
            {
                continue;
            }

            var (isFree, sameEmail) = facts.Occupancy(id, start, draft.WorkEmail);
            if (isFree)
            {
                free.Add(new PositionChoice(id, position.Name, sameEmail));
            }
        }

        return new(ChoiceStates.Ok, free.OrderBy(position => position.Name, StringComparer.Ordinal).ToArray());
    }
}
