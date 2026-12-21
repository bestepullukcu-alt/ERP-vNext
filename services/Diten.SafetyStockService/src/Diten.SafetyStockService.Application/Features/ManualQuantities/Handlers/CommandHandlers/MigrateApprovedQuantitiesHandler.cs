using Diten.SafetyStockService.Application.Features.ManualQuantities.Commands;
using MediatR;

namespace Diten.SafetyStockService.Application.Features.ManualQuantities.Handlers.CommandHandlers;

/// <summary>§23.3: the migration runs entirely behind <see cref="IManualQuantityStore"/> (series transactions, holds, marker).</summary>
public sealed class MigrateApprovedQuantitiesHandler : IRequestHandler<MigrateApprovedQuantitiesCommand, MigrationK1Result>
{
    private readonly IManualQuantityStore _store;

    public MigrateApprovedQuantitiesHandler(IManualQuantityStore store) => _store = store;

    public Task<MigrationK1Result> Handle(MigrateApprovedQuantitiesCommand command, CancellationToken ct)
        => _store.ExecuteAsync(command, ct);
}
