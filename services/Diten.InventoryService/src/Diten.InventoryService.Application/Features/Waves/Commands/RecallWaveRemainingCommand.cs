using Diten.BuildingBlocks.CentralAudit;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.WavePlanning;
using MediatR;

namespace Diten.InventoryService.Application.Features.Waves.Commands;

/// <summary>
/// MOD-0180 DL-3 — "recall the remaining tasks" of a Released / Picking wave (pack §8.9, D-9; draft <c>recallWaveRemaining</c>): every Issued
/// order whose picking has not started is withdrawn through MOD-0178's port and leaves the wave; a started order stays. The reason
/// (10–500) is mandatory and is written to the wave's timeline. MOD-0178's writes join this command's central record.
/// </summary>
public sealed record RecallWaveRemainingCommand(Guid WaveId, string? Reason, string IdempotencyKey, int ExpectedVersion)
    : IRequest<Response<WaveRecallResultDto>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => WaveCentralAudit.For("LifecycleTransition", "Wave");

    public Guid? CentralAuditEntityId(object? response) => WaveId;
}
