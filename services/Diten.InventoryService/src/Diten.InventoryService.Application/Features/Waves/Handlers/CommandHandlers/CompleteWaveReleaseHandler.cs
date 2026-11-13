using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.WavePlanning;
using Diten.InventoryService.Application.Features.WavePlanning.Services;
using Diten.InventoryService.Application.Features.Waves.Commands;
using Diten.InventoryService.Domain.WavePlanning.Enums;
using Diten.InventoryService.Domain.WavePlanning.Repositories;
using MediatR;
using Microsoft.Extensions.Options;

namespace Diten.InventoryService.Application.Features.Waves.Handlers.CommandHandlers;

/// <summary>
/// The release recovery (pack §8.6 step 4, §13 "0178 portu zaman aşımı" / "Süreç R1'den sonra ölür"; AC-21 b, c). A wave that is not
/// Releasing, or whose lock has not passed (the request may still be running), is left alone — nothing written, no central record. Otherwise
/// the lock is taken again (compare-and-set: of two maintenance instances one goes on) and <see cref="WaveReleaseEngine"/> finishes the
/// release from the STORED plan: orders already opened are the port's replay, no second task, no new route.
/// </summary>
public sealed class CompleteWaveReleaseHandler : WaveCommandHandler, IRequestHandler<CompleteWaveReleaseCommand, Response<WaveReleaseResultDto>>
{
    private readonly WaveReleaseEngine _engine;
    private readonly WaveOptions _options;

    public CompleteWaveReleaseHandler(IWaveRepository repository, WaveSupport support, WaveReleaseEngine engine, IOptions<WaveOptions> options)
        : base(repository, support)
    {
        _engine = engine;
        _options = options.Value;
    }

    public async Task<Response<WaveReleaseResultDto>> Handle(CompleteWaveReleaseCommand request, CancellationToken ct)
    {
        var wave = await Repository.FindAsync(request.WaveId, ct);
        if (wave is null) return WaveSupport.NotFound<WaveReleaseResultDto>();
        if (wave.Status != WaveStatus.Releasing) return await _engine.StoredAnswerAsync(wave, ct);
        var now = Support.Now();
        if (wave.ReleaseLeaseUntilUtc is { } until && until > now) return WaveSupport.ReleaseInProgress<WaveReleaseResultDto>();

        var copy = Copy(wave);
        copy.ReleaseLeaseUntilUtc = now.AddSeconds(_options.ReleaseLeaseSeconds);
        copy.Version = wave.Version + 1;
        copy.UpdatedAt = now;
        var taken = await Repository.InTransactionAsync(async (session, tx)
            => new WaveWriteOutcome(await session.ReplaceWaveAsync(copy, wave.Version, tx) ? 1 : 0, wave.Id), ct);
        if (taken.Affected == 0)
        {
            var current = await Repository.FindAsync(request.WaveId, ct);
            return current is null ? WaveSupport.NotFound<WaveReleaseResultDto>() : await _engine.StoredAnswerAsync(current, ct);
        }

        return await _engine.CompleteAsync(wave.Id, ct);
    }
}
