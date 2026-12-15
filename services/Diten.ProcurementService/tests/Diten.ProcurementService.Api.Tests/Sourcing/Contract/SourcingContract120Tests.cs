using Diten.ProcurementService.Api.Tests.TestInfrastructure;
using Xunit;

namespace Diten.ProcurementService.Api.Tests.Sourcing;

/// <summary>
/// WP-PROC-COMMON-01 DL-4 = MOD-0145 DL-5 (AC-C3, AC-C6, AC-C7): <c>sourcing.openapi.yaml</c> 1.1.0 → 1.2.0 is additive — nothing of 1.1.0 removed or changed,
/// the export operation(s) and the server-mode list parameters present.
/// </summary>
public sealed class SourcingContract120Tests : ContractAdditiveTestsBase
{
    // Since MOD-0145 DL-6 the live contract is 1.3.0 (measured by SourcingContract130Tests against this same file);
    // the DL-5 checks stay on what DL-5 froze.
    protected override string ContractRelativePath =>
        "services/Diten.ProcurementService/tests/Diten.ProcurementService.Api.Tests/Sourcing/Contract/Fixtures/sourcing-v1.2.0.openapi.yaml";
    protected override string FixtureRelativePath =>
        "services/Diten.ProcurementService/tests/Diten.ProcurementService.Api.Tests/Sourcing/Contract/Fixtures/sourcing-v1.1.0.openapi.yaml";
    protected override string FixtureSha256 => "f048a6b4317b5947881ae11f227a396fe437eb18b58d8a6b862b68a027a335eb";
    protected override string PreviousVersion => "1.1.0";
    protected override string NewVersion => "1.2.0";
    protected override (string Path, string OperationId)[] AddedGetOperations => [("/events/export", "exportRfxEvents")];
    protected override (string Path, string[] Parameters) ServerModeList => ("/events", ["start", "length", "search", "orderBy", "orderDir", "statuses", "types"]);
}
