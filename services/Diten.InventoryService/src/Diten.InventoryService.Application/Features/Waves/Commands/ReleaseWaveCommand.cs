using Diten.BuildingBlocks.CentralAudit;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.WavePlanning;
using MediatR;

namespace Diten.InventoryService.Application.Features.Waves.Commands;

/// <summary>
/// <c>releaseWave</c> (pack §8.6, §21; key <c>warehouse.waves.release</c>): the Draft wave is released — the route is computed, the wave
/// becomes Releasing and MOD-0178's port opens the pick tasks of each member order. MOD-0178's writes enlist in this command's central record.
/// </summary>
public sealed record ReleaseWaveCommand(Guid WaveId, bool ConfirmLimitOverride, string IdempotencyKey, int ExpectedVersion)
    : IRequest<Response<WaveReleaseResultDto>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => WaveCentralAudit.For("LifecycleTransition", "Wave");

    public Guid? CentralAuditEntityId(object? response) => WaveId;
}
