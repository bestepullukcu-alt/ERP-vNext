using Diten.ProcurementService.Api.Tests.TestInfrastructure;
using Xunit;

namespace Diten.ProcurementService.Api.Tests.Contracting;

/// <summary>
/// WP-PROC-COMMON-01 DL-4 = MOD-0144 DL-5 (AC-C3, AC-C6, AC-C7): <c>contracting.openapi.yaml</c> 1.1.0 → 1.2.0 is additive — nothing of 1.1.0 removed or changed,
/// the export operation(s) and the server-mode list parameters present.
/// </summary>
public sealed class ContractingContract120Tests : ContractAdditiveTestsBase
{
    // Since MOD-0144 DL-6 the live contract is 1.3.0 (measured by ContractingContract130Tests against this same file);
    // the DL-5 checks stay on what DL-5 froze.
    protected override string ContractRelativePath =>
        "services/Diten.ProcurementService/tests/Diten.ProcurementService.Api.Tests/Contracting/Contract/Fixtures/contracting-v1.2.0.openapi.yaml";
    protected override string FixtureRelativePath =>
        "services/Diten.ProcurementService/tests/Diten.ProcurementService.Api.Tests/Contracting/Contract/Fixtures/contracting-v1.1.0.openapi.yaml";
    protected override string FixtureSha256 => "4d4a746fa6d876f17190d3fcde2a7ebc175865d65284dfb3d525ffa2935d5f05";
    protected override string PreviousVersion => "1.1.0";
    protected override string NewVersion => "1.2.0";
    protected override (string Path, string OperationId)[] AddedGetOperations => [("/export", "exportContracts")];
    protected override (string Path, string[] Parameters) ServerModeList => ("/", ["start", "length", "search", "orderBy", "orderDir", "statuses"]);
}
