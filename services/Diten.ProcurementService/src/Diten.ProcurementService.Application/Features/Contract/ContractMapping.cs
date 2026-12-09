using ContractEntity = Diten.ProcurementService.Domain.Entities.Contract;

namespace Diten.ProcurementService.Application.Features.Contract;

/// <summary>Entity → DTO eşlemeleri (command + query handler'ları paylaşır). Tek kaynak; şekil sapması önlenir.
/// MOD-0144 DL-6 (W-4): <c>status</c> görünen durumdur — <see cref="ContractEffectiveStatus.Of"/> ile türetilir
/// (saklanan <c>Active</c> + geçmiş <c>EffectiveTo</c> → <c>Expired</c>); <paramref name="today"/> UTC günüdür.</summary>
internal static class ContractMapping
{
    public static ContractDto ToDto(ContractEntity e, DateOnly today) => new(
        e.Id,
        e.ContractId,
        e.SupplierId,
        e.RfxId,
        e.Title,
        ContractEffectiveStatus.Of(e.Status, e.EffectiveTo, today),
        e.EffectiveFrom,
        e.EffectiveTo,
        e.Currency,
        e.Clauses.Select(c => new ClauseRefDto(c.ClauseId, c.Deviation, c.DeviationText)).ToList(),
        e.WorkflowInstanceId,
        e.EvidenceRefs.ToList(),
        e.Version,
        ContractingContract.Version);
}
