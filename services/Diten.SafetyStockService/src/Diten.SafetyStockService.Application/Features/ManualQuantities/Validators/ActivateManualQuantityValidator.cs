using Diten.SafetyStockService.Application.Features.ManualQuantities.Commands;

namespace Diten.SafetyStockService.Application.Features.ManualQuantities.Validators;

/// <summary>§12 r2 field rules for activation: identifiers present, <c>ExpectedVersion &gt; 0</c>, one key of at most 128 characters.</summary>
public static class ActivateManualQuantityValidator
{
    public static bool IsValid(ActivateManualQuantityCommand command) =>
        command.TenantId != Guid.Empty && command.LegalEntityId != Guid.Empty && command.ActorId != Guid.Empty &&
        command.PolicyId != Guid.Empty && command.QuantityId != Guid.Empty && command.PolicyRevisionId != Guid.Empty &&
        command.SkuId != Guid.Empty && command.WarehouseId != Guid.Empty && command.ExpectedVersion > 0 &&
        !string.IsNullOrWhiteSpace(command.IdempotencyKey) && command.IdempotencyKey.Length <= 128;
}
