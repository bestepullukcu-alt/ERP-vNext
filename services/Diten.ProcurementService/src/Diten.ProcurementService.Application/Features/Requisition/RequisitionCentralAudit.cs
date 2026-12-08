using Diten.BuildingBlocks.CentralAudit;

namespace Diten.ProcurementService.Application.Features.Requisition;

/// <summary>
/// MOD-0141 §21 "Audited Events" (BL-501, path b; DL-6 / DL-7, sahip kararı R-5): the central record each marked requisition
/// command files. Category <c>MasterData</c> (Platform's <c>AuditCategory</c> has no purchasing value — CT kararı 2026-11-30,
/// MOD-0140 emsali), source module <c>procurement-requisition-po</c>, entity <c>Requisition</c>. The record never carries the
/// request body, the lines, the decision reason or the <c>Idempotency-Key</c> (pack §21 "Kayda yazılmayan"). It is written in
/// the requisition repository's Mongo transaction together with the business write — a refused command (403 / 404 / 409 /
/// 422) or a replay that writes nothing leaves no record.
/// </summary>
internal static class RequisitionCentralAudit
{
    public const string Category = "MasterData";
    public const string SourceModule = "procurement-requisition-po";
    public const string Entity = "Requisition";

    public static CentralAuditMetadata Of(string operation) => new(Category, operation, Entity, SourceModule);

    public static Guid? EntityId(object? response) => (response as Diten.Shared.Core.Response<RequisitionDto>)?.Data?.Id;
}
