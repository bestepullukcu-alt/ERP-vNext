using Diten.HcmService.Domain.Repositories;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster;

/// <summary>
/// The manager is the first employee up the chain of reporting positions whose employment is current and active. It is not
/// stored. All the rows of a page are answered with one query on the employments.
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
        var asked = chains.Values.SelectMany(chain => chain).Distinct().ToArray();
        var holders = asked.Length == 0
            ? []
            : await repository.ListActiveHoldersAsync(tenantId, asked, cancellationToken);
        var byPosition = holders.ToLookup(holder => holder.PositionId);

        return subjects.ToDictionary(
            subject => subject.Key,
            subject =>
            {
                foreach (var positionId in chains[subject.Key])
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

                return new NamedValue(NamedValue.None);
            });
    }

    /// <summary>The positions above one, nearest first. A loop or a missing link ends the chain.</summary>
    private static IReadOnlyList<Guid> Chain(Guid? positionId, DirectoryRead<PositionEntry> positions)
    {
        var chain = new List<Guid>();
        if (positionId is not { } current || !positions.Entries.TryGetValue(current, out var entry))
        {
            return chain;
        }

        var visited = new HashSet<Guid> { current };
        while (entry.ReportsToPositionId is { } above && visited.Add(above))
        {
            chain.Add(above);
            if (!positions.Entries.TryGetValue(above, out entry))
            {
                break;
            }
        }

        return chain;
    }
}
