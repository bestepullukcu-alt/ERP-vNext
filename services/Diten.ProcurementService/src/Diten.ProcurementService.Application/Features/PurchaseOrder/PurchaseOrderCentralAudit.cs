using Diten.BuildingBlocks.CentralAudit;

namespace Diten.ProcurementService.Application.Features.PurchaseOrder;

/// <summary>
/// MOD-0141 §21 "Audited Events" (BL-501, path b; DL-6 / DL-7, sahip kararı R-5): the central record each marked purchase-order
/// command files. Category <c>MasterData</c>, source module <c>procurement-requisition-po</c>, entity <c>PurchaseOrder</c>. The
/// record never carries the body, the lines, amounts or prices. Written in the purchase-order repository's Mongo transaction
/// together with the business write; a refused command or a replay that writes nothing leaves no record.
/// </summary>
internal static class PurchaseOrderCentralAudit
{
    public const string Category = "MasterData";
    public const string SourceModule = "procurement-requisition-po";
    public const string Entity = "PurchaseOrder";

    public static CentralAuditMetadata Of(string operation) => new(Category, operation, Entity, SourceModule);

    public static Guid? EntityId(object? response) => (response as Diten.Shared.Core.Response<PurchaseOrderDto>)?.Data?.Id;
}
