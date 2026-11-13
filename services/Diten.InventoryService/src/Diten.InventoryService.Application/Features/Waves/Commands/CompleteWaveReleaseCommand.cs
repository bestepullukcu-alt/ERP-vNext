using Diten.BuildingBlocks.CentralAudit;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.WavePlanning;
using MediatR;

namespace Diten.InventoryService.Application.Features.Waves.Commands;

/// <summary>
/// The release recovery (pack §8.6 step 4, §13, §21): sent ONLY by the wave maintenance service, for a wave that stayed Releasing after its
/// recovery lock passed — it finishes the SAME release from the stored pick plan (never a new route). No HTTP endpoint. It files a central
/// record only when it wrote something.
/// </summary>
public sealed record CompleteWaveReleaseCommand(Guid WaveId) : IRequest<Response<WaveReleaseResultDto>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => WaveCentralAudit.For("Execute", "Wave");

    public Guid? CentralAuditEntityId(object? response) => WaveId;
}
