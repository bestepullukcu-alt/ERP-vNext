namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster;

/// <summary>
/// The names another module keeps, read through the Gateway as the caller. A refusal and an outage are told apart, and
/// neither is an empty list.
/// </summary>
public interface IDirectoryClient
{
    Task<DirectoryRead<OrganizationUnitEntry>> ReadOrganizationUnitsAsync(CancellationToken cancellationToken);

    Task<DirectoryRead<PositionEntry>> ReadPositionsAsync(CancellationToken cancellationToken);

    /// <summary>The name of one legal entity; nothing else of the record is taken.</summary>
    Task<NamedValue> ReadLegalEntityNameAsync(Guid legalEntityId, CancellationToken cancellationToken);
}

/// <param name="State"><see cref="NamedValue.Ok"/>, <see cref="NamedValue.Forbidden"/> or <see cref="NamedValue.Unavailable"/>.</param>
public sealed record DirectoryRead<T>(string State, IReadOnlyDictionary<Guid, T> Entries)
{
    public static DirectoryRead<T> Failed(string state) => new(state, new Dictionary<Guid, T>());

    public static DirectoryRead<T> Read(IReadOnlyDictionary<Guid, T> entries) => new(NamedValue.Ok, entries);
}

public sealed record OrganizationUnitEntry(string Name);

public sealed record PositionEntry(string Name, Guid? ReportsToPositionId, bool IsArchived);

/// <summary>Display names of users; the ids nobody can name are left out.</summary>
public interface IUserNameClient
{
    Task<IReadOnlyDictionary<Guid, string>> ResolveAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken);
}
