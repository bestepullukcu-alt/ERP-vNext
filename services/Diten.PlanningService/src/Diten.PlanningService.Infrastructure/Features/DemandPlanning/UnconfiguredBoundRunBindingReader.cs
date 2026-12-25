using Diten.PlanningService.Application.Features.DemandPlanning;

namespace Diten.PlanningService.Infrastructure.Features.DemandPlanning;

// CCC-26: until MOD-0189 DL-2 registers the durable binding reader, every run is
// "not bound". Superseded content therefore stays closed in production (A-8).
public sealed class UnconfiguredBoundRunBindingReader : IBoundRunBindingReader
{
    public Task<BoundRunBindingLookup> ReadAsync(Guid tenantId, Guid legalEntityId,
        Guid runId, Guid skuId, Guid warehouseId, CancellationToken cancellationToken) =>
        Task.FromResult(new BoundRunBindingLookup(BoundRunBindingLookupOutcome.NotBound));
}
