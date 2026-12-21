using Diten.SafetyStockService.Application.Features.ManualQuantities.Commands;
using Diten.SafetyStockService.Application.Features.ManualQuantities.Validators;
using Diten.SafetyStockService.Domain;
using MediatR;

namespace Diten.SafetyStockService.Application.Features.ManualQuantities.Handlers.CommandHandlers;

/// <summary>
/// §23.2: MDM company check, series scope and the current base unit are resolved here; every record rule and the single
/// Mongo transaction live behind <see cref="IManualQuantityStore"/> (no Mongo or HTTP code in the handler).
/// </summary>
public sealed class ActivateManualQuantityHandler : IRequestHandler<ActivateManualQuantityCommand, ManualQuantityResult>
{
    private readonly ILegalEntityReferenceValidator _companies;
    private readonly IActorSeriesScopeReader _scopes;
    private readonly ISkuBaseUomReader _uom;
    private readonly IManualQuantityStore _store;

    public ActivateManualQuantityHandler(ILegalEntityReferenceValidator companies, IActorSeriesScopeReader scopes,
        ISkuBaseUomReader uom, IManualQuantityStore store)
    {
        _companies = companies;
        _scopes = scopes;
        _uom = uom;
        _store = store;
    }

    public async Task<ManualQuantityResult> Handle(ActivateManualQuantityCommand command, CancellationToken ct)
    {
        if (!ActivateManualQuantityValidator.IsValid(command))
            return new(ManualQuantityStatus.Invalid);
        try
        {
            var reference = await _companies.ValidateAsync(command.LegalEntityId, ct);
            if (reference == ReferenceCheck.NotFound) return new(ManualQuantityStatus.NotFound);
            if (reference != ReferenceCheck.Valid) return new(ManualQuantityStatus.Unavailable);
            var scope = await _scopes.ResolveAsync(command.TenantId, command.ActorId, command.LegalEntityId, ct);
            if (scope is null) return new(ManualQuantityStatus.Unavailable);
            if (!scope.Contains(new SeriesKey(command.SkuId, command.WarehouseId)))
                return new(ManualQuantityStatus.NotFound);
            var baseUom = await _uom.ReadAsync(command.SkuId, ct);
            if (string.IsNullOrWhiteSpace(baseUom)) return new(ManualQuantityStatus.Unavailable);
            return await _store.ExecuteAsync(command, scope, baseUom, ct);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch (Exception) { return new(ManualQuantityStatus.Unavailable); }
    }
}
