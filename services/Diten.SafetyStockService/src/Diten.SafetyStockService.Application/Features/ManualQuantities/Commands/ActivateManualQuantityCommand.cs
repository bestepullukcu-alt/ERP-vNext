using MediatR;

namespace Diten.SafetyStockService.Application.Features.ManualQuantities.Commands;

/// <summary>
/// MOD-0191 §23.2 (K1): <c>Approved → Active</c>. <see cref="PolicyRevisionId"/> must be the record's own revision
/// (O-R5-1); <see cref="ExpectedVersion"/> is the record's technical version.
/// </summary>
public sealed record ActivateManualQuantityCommand(Guid TenantId, Guid LegalEntityId, Guid ActorId,
    Guid PolicyId, Guid QuantityId, Guid PolicyRevisionId, Guid SkuId, Guid WarehouseId,
    long ExpectedVersion, string IdempotencyKey) : IRequest<ManualQuantityResult>;
