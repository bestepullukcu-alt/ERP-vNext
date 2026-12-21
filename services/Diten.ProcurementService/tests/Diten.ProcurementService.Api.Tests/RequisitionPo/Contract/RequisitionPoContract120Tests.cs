using Diten.ProcurementService.Api.Tests.TestInfrastructure;
using Xunit;

namespace Diten.ProcurementService.Api.Tests.RequisitionPo;

/// <summary>
/// WP-PROC-COMMON-01 DL-4 = MOD-0141 DL-5 (AC-C3, AC-C6, AC-C7): <c>requisition-po.openapi.yaml</c> 1.1.0 → 1.2.0 is additive — nothing of 1.1.0 removed or changed,
/// the export operation(s) and the server-mode list parameters present.
/// </summary>
public sealed class RequisitionPoContract120Tests : ContractAdditiveTestsBase
{
    // Since MOD-0141 DL-6 / DL-7 the live contract is 1.3.0 (measured by RequisitionPoContract130Tests against this same file);
    // the DL-5 checks stay on what DL-5 froze.
    protected override string ContractRelativePath =>
        "services/Diten.ProcurementService/tests/Diten.ProcurementService.Api.Tests/RequisitionPo/Contract/Fixtures/requisition-po-v1.2.0.openapi.yaml";
    protected override string FixtureRelativePath =>
        "services/Diten.ProcurementService/tests/Diten.ProcurementService.Api.Tests/RequisitionPo/Contract/Fixtures/requisition-po-v1.1.0.openapi.yaml";
    protected override string FixtureSha256 => "475af8f5d7a6ff027f7f8daf1187144aa5fba72e5cd3de5b7cc5c7eb3b7e8ece";
    protected override string PreviousVersion => "1.1.0";
    protected override string NewVersion => "1.2.0";
    protected override (string Path, string OperationId)[] AddedGetOperations => [("/requisitions/export", "exportRequisitions"), ("/purchase-orders/export", "exportPurchaseOrders")];
    protected override (string Path, string[] Parameters) ServerModeList => ("/requisitions", ["start", "length", "search", "orderBy", "orderDir", "statuses"]);
}
