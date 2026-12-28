using System.Reflection;
using Diten.Platform.Domain.Entities.Meetings;
using Diten.Platform.Domain.Repositories;

namespace Diten.Platform.Application.Tests.Meetings;

/// <summary>MOD-0357 S28 P5 — the two points of the real repositories where a race row holds its calls. A hook's first
/// argument is the repository instance of the request (one per DI scope), so a barrier counts requests, not reads.</summary>
internal sealed class MeetingRaceHooks
{
    /// <summary>Awaited on entry to <c>IMeetingRepository.FindOrCreateAsync</c>.</summary>
    public Func<object, Task>? BeforeFindOrCreate { get; init; }

    /// <summary>Awaited after <c>IAgendaItemRepository.ListByMeetingIdAsync</c> has read the lines of the given meeting.</summary>
    public Func<object, Guid, Task>? AfterAgendaListed { get; init; }
}

/// <summary>Releases once <c>parties</c> different callers have arrived. A caller that waits 30 seconds alone fails instead of
/// hanging the run, and the barrier then never counts as met: callers that arrive after that did not meet the one that gave
/// up. A caller's later arrivals pass straight through.</summary>
internal sealed class RaceBarrier(int parties)
{
    private readonly HashSet<object> _arrived = new(ReferenceEqualityComparer.Instance);
    private readonly TaskCompletionSource _all = new(TaskCreationOptions.RunContinuationsAsynchronously);

    private volatile bool _gaveUp;

    public bool Met => !_gaveUp && _all.Task.IsCompletedSuccessfully;

    public Task ArriveAsync(object caller)
    {
        lock (_arrived)
        {
            if (!_arrived.Add(caller))
            {
                return Task.CompletedTask;
            }

            if (_arrived.Count == parties)
            {
                _all.TrySetResult();
            }
        }

        return WaitForAllAsync();
    }

    private async Task WaitForAllAsync()
    {
        try
        {
            await _all.Task.WaitAsync(TimeSpan.FromSeconds(30));
        }
        catch (TimeoutException)
        {
            _gaveUp = true;
            throw;
        }
    }
}

/// <summary>The real meeting repository, except that <c>FindOrCreateAsync</c> waits on the hook first. Every other call is
/// forwarded unchanged.</summary>
public class MeetingRepositoryHold : DispatchProxy
{
    private IMeetingRepository _inner = null!;
    private MeetingRaceHooks _hooks = null!;

    internal static IMeetingRepository Over(IMeetingRepository inner, MeetingRaceHooks hooks)
    {
        var proxy = Create<IMeetingRepository, MeetingRepositoryHold>();
        var hold = (MeetingRepositoryHold)(object)proxy;
        hold._inner = inner;
        hold._hooks = hooks;
        return proxy;
    }

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        if (targetMethod!.Name == nameof(IMeetingRepository.FindOrCreateAsync) && _hooks.BeforeFindOrCreate is { } hold)
        {
            return HeldAsync(hold, (Meeting)args![0]!, (CancellationToken)args[1]!);
        }

        return targetMethod.Invoke(_inner, args);
    }

    private async Task<Meeting> HeldAsync(Func<object, Task> hold, Meeting candidate, CancellationToken ct)
    {
        await hold(this);
        return await _inner.FindOrCreateAsync(candidate, ct);
    }
}
