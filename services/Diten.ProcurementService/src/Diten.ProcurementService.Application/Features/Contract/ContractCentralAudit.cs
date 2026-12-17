using Diten.BuildingBlocks.CentralAudit;

namespace Diten.ProcurementService.Application.Features.Contract;

/// <summary>
/// MOD-0144 §21 "Audited Events" (BL-501, path b; DL-6, sahip kararları R-5 ve W-5): the central record each marked contract
/// command files. Category <c>MasterData</c> (Platform's <c>AuditCategory</c> has no purchasing value — CT kararı 2026-11-30,
/// MOD-0140 emsali), source module <c>procurement-contracts</c>, entity <c>Contract</c>. The record never carries the
/// contract title, clause or deviation texts, evidence references, the currency value or the <c>Idempotency-Key</c> (pack
/// §21 "Kayda yazılmayan"). It is written in the contract repository's Mongo transaction together with the business write —
/// a refused command (403 / 404 / 409 / 422) or a replay that writes nothing leaves no record.
/// </summary>
internal static class ContractCentralAudit
{
    public const string Category = "MasterData";
    public const string SourceModule = "procurement-contracts";
    public const string Entity = "Contract";

    public static CentralAuditMetadata Of(string operation) => new(Category, operation, Entity, SourceModule);

    public static Guid? EntityId(object? response) => (response as Diten.Shared.Core.Response<ContractDto>)?.Data?.Id;
}
