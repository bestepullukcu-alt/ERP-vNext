using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Features.TimeEntry.Commands;
using Diten.Platform.Application.Features.TimeEntry.Services;
using Diten.Platform.Domain.Enums.TimeEntry;
using Diten.Platform.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Diten.Platform.Application.Features.TimeEntry.Handlers.CommandHandlers;

/// <summary>MOD-0280-FU01 D2 — stop the caller's running timer. The task stays exactly as it is.</summary>
public sealed class StopTimerHandler : IRequestHandler<StopTimerCommand, Response<TimerMutationDto>>
{
    private readonly ITimerService _timer;
    private readonly ITimerReadModel _read;
    private readonly ITimerSegmentRepository _segments;
    private readonly ICurrentUserContext _currentUser;
    private readonly TimeProvider _clock;
    private readonly ILogger<StopTimerHandler> _logger;

    public StopTimerHandler(
        ITimerService timer, ITimerReadModel read, ITimerSegmentRepository segments, ICurrentUserContext currentUser,
        TimeProvider clock, ILogger<StopTimerHandler> logger)
    {
        _logger = logger;
        _timer = timer;
        _read = read;
        _segments = segments;
        _currentUser = currentUser;
        _clock = clock;
    }

    public async Task<Response<TimerMutationDto>> Handle(StopTimerCommand request, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(request);
        var userId = _currentUser.UserId;

        var running = await _segments.GetRunningAsync(userId, ct);
        if (request.TaskItemId is { } onlyTask && running is not null && running.TaskItemId != onlyTask)
        {
            return Response<TimerMutationDto>.Fail(
                "The running timer is not on this task.", 409, TimeEntryReasonCodes.TimerNotRunning, request.CorrelationId);
        }

        if (running is null || !await _timer.CloseAsync(running, _clock.GetUtcNow(), TimerStopReason.TimerControl, null, ct))
        {
            return Response<TimerMutationDto>.Fail(
                "No timer is running.", 409, TimeEntryReasonCodes.TimerNotRunning, request.CorrelationId);
        }

        TimerDto timer;
        try
        {
            timer = await _read.ReadAsync(userId, ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // DL-11 — the segment IS closed; a read that fails after it must not answer as if it were not. "Enabled,
            // nothing running": never "switched off" for something that was not read. The segment id only — no user id.
            _logger.LogWarning("time-entry.timer.stop.read_failed SegmentId={SegmentId}", running.Id);
            timer = new TimerDto(true, null, null, []);
        }

        return Response<TimerMutationDto>.Success(new TimerMutationDto(timer, running.Id), correlationId: request.CorrelationId);
    }
}
