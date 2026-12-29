namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster;

/// <summary>Turns the ids of a record into the names of the directories.</summary>
internal static class EmployeeDirectoryNames
{
    public static NamedValue OfLegalEntity(DirectoryRead<LegalEntityEntry> companies, Guid? id)
    {
        if (companies.State != NamedValue.Ok)
        {
            return new NamedValue(companies.State);
        }

        if (id is not { } companyId || companyId == Guid.Empty)
        {
            return new NamedValue(NamedValue.None);
        }

        return companies.Entries.TryGetValue(companyId, out var company) && company.Name.Length > 0
            ? NamedValue.Of(company.Name)
            : new NamedValue(NamedValue.Removed);
    }

    public static NamedValue OfUnit(DirectoryRead<OrganizationUnitEntry> units, Guid? id)
    {
        if (units.State != NamedValue.Ok)
        {
            return new NamedValue(units.State);
        }

        if (id is not { } unitId || unitId == Guid.Empty)
        {
            return new NamedValue(NamedValue.None);
        }

        return units.Entries.TryGetValue(unitId, out var unit) ? NamedValue.Of(unit.Name) : new NamedValue(NamedValue.Removed);
    }

    public static NamedValue OfPosition(DirectoryRead<PositionEntry> positions, Guid? id)
    {
        if (positions.State != NamedValue.Ok)
        {
            return new NamedValue(positions.State);
        }

        if (id is not { } positionId || positionId == Guid.Empty)
        {
            return new NamedValue(NamedValue.None);
        }

        return positions.Entries.TryGetValue(positionId, out var position) && !position.IsArchived
            ? NamedValue.Of(position.Name)
            : new NamedValue(NamedValue.Removed);
    }
}
