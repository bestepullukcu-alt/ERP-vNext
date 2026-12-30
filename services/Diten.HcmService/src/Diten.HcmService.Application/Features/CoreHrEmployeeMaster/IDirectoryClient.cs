namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster;

/// <summary>
/// The names another module keeps, read through the Gateway as the caller. A refusal and an outage are told apart, and
/// neither is an empty list.
/// </summary>
public interface IDirectoryClient
{
    Task<DirectoryRead<OrganizationUnitEntry>> ReadOrganizationUnitsAsync(CancellationToken cancellationToken);

    Task<DirectoryRead<PositionEntry>> ReadPositionsAsync(CancellationToken cancellationToken);

    /// <summary>Who sits on which position, as the caller may read it.</summary>
    Task<DirectoryRead<PositionAssignmentEntry>> ReadPositionAssignmentsAsync(CancellationToken cancellationToken);

    /// <summary>The names of all legal entities of the tenant, whatever their state; nothing else of the records is taken.</summary>
    Task<DirectoryRead<LegalEntityEntry>> ReadLegalEntitiesAsync(CancellationToken cancellationToken);

    /// <summary>The name of one legal entity; nothing else of the record is taken.</summary>
    Task<NamedValue> ReadLegalEntityNameAsync(Guid legalEntityId, CancellationToken cancellationToken);
}

/// <param name="State"><see cref="NamedValue.Ok"/>, <see cref="NamedValue.Forbidden"/> or <see cref="NamedValue.Unavailable"/>.</param>
public sealed record DirectoryRead<T>(string State, IReadOnlyDictionary<Guid, T> Entries)
{
    public static DirectoryRead<T> Failed(string state) => new(state, new Dictionary<Guid, T>());

    public static DirectoryRead<T> Read(IReadOnlyDictionary<Guid, T> entries) => new(NamedValue.Ok, entries);
}

public sealed record LegalEntityEntry(string Name);

public sealed record OrganizationUnitEntry(
    string Name,
    Guid LegalEntityId = default,
    bool IsArchived = false,
    string? Status = null,
    DateOnly? EffectiveFrom = null,
    DateOnly? EffectiveTo = null);

public sealed record PositionEntry(
    string Name,
    Guid? ReportsToPositionId,
    bool IsArchived,
    Guid OrganizationUnitId = default,
    string? Status = null,
    DateOnly? EffectiveFrom = null,
    DateOnly? EffectiveTo = null);

public sealed record PositionAssignmentEntry(
    Guid PositionId,
    Guid UserId,
    string? AssignmentType,
    bool IsCancelled,
    DateOnly? EffectiveFrom,
    DateOnly? EffectiveTo);

/// <summary>Display names of users; the ids nobody can name are left out.</summary>
public interface IUserNameClient
{
    Task<IReadOnlyDictionary<Guid, string>> ResolveAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken);
}

/// <summary>The e-mail addresses of users; a user nobody can name is left out, and nothing is assumed about them.</summary>
public interface IUserContactClient
{
    Task<IReadOnlyDictionary<Guid, string>> ResolveEmailsAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken);
}
