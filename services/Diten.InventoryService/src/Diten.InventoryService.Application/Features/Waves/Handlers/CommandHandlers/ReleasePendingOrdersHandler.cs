using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.WavePlanning.Services;
using Diten.InventoryService.Application.Features.Waves.Commands;
using MediatR;

namespace Diten.InventoryService.Application.Features.Waves.Handlers.CommandHandlers;

/// <summary>One batch of the maintenance round for one closed warehouse — the rules are <see cref="PendingOrderReleaseEngine"/>'s (pack §8.19).</summary>
public sealed class ReleasePendingOrdersHandler : IRequestHandler<ReleasePendingOrdersCommand, Response<WavePendingBatchDto>>
{
    private readonly PendingOrderReleaseEngine _engine;

    public ReleasePendingOrdersHandler(PendingOrderReleaseEngine engine) => _engine = engine;

    public async Task<Response<WavePendingBatchDto>> Handle(ReleasePendingOrdersCommand request, CancellationToken ct)
        => Response<WavePendingBatchDto>.Success(await _engine.RunBatchAsync(request.WarehouseId, request.Tour, ct));
}
