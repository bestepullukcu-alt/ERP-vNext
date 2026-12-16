using Diten.BuildingBlocks.CentralAudit;

namespace Diten.ProcurementService.Application.Features.Sourcing;

/// <summary>
/// MOD-0145 §21 "Audited Events" (BL-501, path b; DL-6, sahip kararı R-5): the central record each marked sourcing command
/// files. Category <c>MasterData</c> (CT kararı 2026-11-30, MOD-0140 emsali), source module <c>procurement-sourcing</c>. The
/// record never carries the score, the rationale text, bid prices or the <c>Idempotency-Key</c> (pack §21 "Kayda yazılmayan").
/// It is written in the RFx repository's Mongo transaction together with the business write — a refused command
/// (403 / 404 / 409 / 422) or a replay that writes nothing leaves no record. The entity id is handed to the transaction by
/// the repository (the bid's / the RFx's <c>Id</c>; the sourcing answers carry only public codes).
/// </summary>
internal static class SourcingCentralAudit
{
    public const string Category = "MasterData";
    public const string SourceModule = "procurement-sourcing";

    public static CentralAuditMetadata Of(string operation, string entity) => new(Category, operation, entity, SourceModule);
}
