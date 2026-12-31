namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster;

/// <summary>
/// The people of the organisation directory whose whole name equals the one asked for. It is asked with the service's own
/// identity, the name travels in the body only, and every page is read to the end or to a limit.
/// </summary>
public interface IPersonDirectorySearch
{
    Task<PersonSearchResult> SearchExactAsync(Guid tenantId, string name, CancellationToken cancellationToken);
}

public enum PersonSearchState
{
    Ok,

    /// <summary>A page could not be read, or the time ran out; asking again may help.</summary>
    Temporary,

    /// <summary>The search was refused; asking again does not help. The screen says the same as for a temporary failure.</summary>
    Refused,

    /// <summary>There are more people of this name than the service reads.</summary>
    LimitExceeded
}

/// <param name="People">What was read; with a state other than <see cref="PersonSearchState.Ok"/> it can be a part.</param>
public sealed record PersonSearchResult(PersonSearchState State, IReadOnlyList<DirectoryPerson> People);

public sealed record DirectoryPerson(Guid Id, string DisplayName, bool IsActive);

/// <summary>How far the search for similar people goes; from the settings.</summary>
/// <param name="MaximumPages">Pages of one search of the directory; a page is <see cref="PageSize"/> people.</param>
public sealed record PersonSearchLimits(int MaximumPages, TimeSpan PageTimeout, TimeSpan TotalTimeout)
{
    public const int PageSize = 100;

    /// <summary>Two forms of the name are searched at most.</summary>
    public const int SearchesPerCheck = 2;

    /// <summary>The most candidates the service itself holds (employees and open requests) before it says there are too many.</summary>
    public const int MaximumCandidates = 1000;

    public int MaximumPeople => MaximumPages * PageSize;

    /// <summary>The longest list of seen candidates a decision can carry.</summary>
    public int MaximumSeenKeys => (SearchesPerCheck * MaximumPeople) + MaximumCandidates;
}
