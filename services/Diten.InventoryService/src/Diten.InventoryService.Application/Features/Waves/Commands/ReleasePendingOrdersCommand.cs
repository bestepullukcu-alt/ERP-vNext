using Diten.BuildingBlocks.CentralAudit;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.WavePlanning;
using Diten.InventoryService.Application.Features.WavePlanning.Services;
using MediatR;

namespace Diten.InventoryService.Application.Features.Waves.Commands;

/// <summary>
/// One batch of the pending-order round of a warehouse whose wave management is off (pack §8.19 step 4, §21): sent ONLY by the wave
/// maintenance service, once per batch. No HTTP endpoint. It files a central record only when the batch changed something (an order
/// opened, a membership closed, the stuck list changed); MOD-0178's port writes enlist in that record.
/// </summary>
public sealed record ReleasePendingOrdersCommand(Guid WarehouseId, WavePendingTour Tour) : IRequest<Response<WavePendingBatchDto>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => WaveCentralAudit.For("Execute", "WaveWarehouseSettings");

    public Guid? CentralAuditEntityId(object? response)
        => response is Response<WavePendingBatchDto> { Data: { } batch } && Guid.TryParse(batch.SettingsId, out var id) ? id : null;
}
