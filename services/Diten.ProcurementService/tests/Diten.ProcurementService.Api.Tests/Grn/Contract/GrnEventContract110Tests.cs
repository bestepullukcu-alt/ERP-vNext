using Diten.ProcurementService.Api.Tests.TestInfrastructure;
using Xunit;

namespace Diten.ProcurementService.Api.Tests.Grn;

/// <summary>
/// WP-PROC-COMMON-01 DL-4 = MOD-0142 DL-5 (AC-C3, AC-C6, AC-C7; sahip kararı W-3): <c>grn-event.openapi.yaml</c> 1.0.0 → 1.1.0 is additive — nothing of 1.0.0 removed or changed,
/// the export operation(s) and the server-mode list parameters present. The list operation itself is new in 1.1.0 (listGrns).
/// </summary>
public sealed class GrnEventContract110Tests : ContractAdditiveTestsBase
{
    protected override string ContractRelativePath => "docs/analysis/contracts/grn-event.openapi.yaml";
    protected override string FixtureRelativePath =>
        "services/Diten.ProcurementService/tests/Diten.ProcurementService.Api.Tests/Grn/Contract/Fixtures/grn-event-v1.0.0.openapi.yaml";
    protected override string FixtureSha256 => "3f3c2243fa2da637b20d5b51ea679b8b274282a77f500057dc1b50a9623bd390";
    protected override string PreviousVersion => "1.0.0";
    protected override string NewVersion => "1.1.0";
    protected override (string Path, string OperationId)[] AddedGetOperations => [("/export", "exportGrns")];
    protected override (string Path, string[] Parameters) ServerModeList => ("/", ["poId", "status", "cursor", "start", "length", "search", "orderBy", "orderDir", "statuses"]);
    protected override string RetypeTargetPath => "/{grnId}";
}
