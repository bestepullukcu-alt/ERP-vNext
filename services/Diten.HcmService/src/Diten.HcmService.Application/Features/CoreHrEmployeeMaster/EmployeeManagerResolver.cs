using Diten.HcmService.Domain.Repositories;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster;

/// <summary>
/// The manager is the first employee up the chain of reporting positions whose employment is current and active. It is not
/// stored. All the rows of a page are answered with one query on the employments. When the directory does not hold a position
/// of the chain and nobody was found up to it, the manager could not be read; that is not the same as having none.
/// </summary>
internal static class EmployeeManagerResolver
{
    public sealed record Subject(Guid Key, Guid? PositionId, Guid? EmployeeId);

    public static async Task<IReadOnlyDictionary<Guid, NamedValue>> ResolveAsync(
        Guid tenantId,
        IReadOnlyList<Subject> subjects,
        DirectoryRead<PositionEntry> positions,
        IEmployeeRepository repository,
        CancellationToken cancellationToken)
    {
        if (positions.State != NamedValue.Ok)
        {
            return subjects.ToDictionary(subject => subject.Key, _ => new NamedValue(positions.State));
        }

        var chains = subjects.ToDictionary(subject => subject.Key, subject => Chain(subject.PositionId, positions));
        var asked = chains.Values.SelectMany(chain => chain.Above).Distinct().ToArray();
        var holders = asked.Length == 0
            ? []
            : await repository.ListActiveHoldersAsync(tenantId, asked, cancellationToken);
        var byPosition = holders.ToLookup(holder => holder.PositionId);

        return subjects.ToDictionary(
            subject => subject.Key,
            subject =>
            {
                var chain = chains[subject.Key];
                foreach (var positionId in chain.Above)
                {
                    var holder = byPosition[positionId]
                        .Where(candidate => candidate.EmployeeId != subject.EmployeeId)
                        .OrderByDescending(candidate => candidate.StartDate)
                        .ThenByDescending(candidate => candidate.EmployeeId)
                        .FirstOrDefault();
                    if (holder is not null)
                    {
                        return NamedValue.Of(holder.FullName);
                    }
                }

                return new NamedValue(chain.IsBroken ? NamedValue.Unavailable : NamedValue.None);
            });
    }

    /// <summary>
    /// The positions above one, nearest first. A loop ends the chain. One the directory does not hold breaks it: it is still
    /// asked for its holder, but what is above it is not known.
    /// </summary>
    private static (IReadOnlyList<Guid> Above, bool IsBroken) Chain(Guid? positionId, DirectoryRead<PositionEntry> positions)
    {
        var chain = new List<Guid>();
        if (positionId is not { } current || current == Guid.Empty)
        {
            return (chain, false);
        }

        if (!positions.Entries.TryGetValue(current, out var entry))
        {
            return (chain, true);
        }

        var visited = new HashSet<Guid> { current };
        while (entry.ReportsToPositionId is { } above && above != Guid.Empty && visited.Add(above))
        {
            chain.Add(above);
            if (!positions.Entries.TryGetValue(above, out entry))
            {
                return (chain, true);
            }
        }

        return (chain, false);
    }
}
