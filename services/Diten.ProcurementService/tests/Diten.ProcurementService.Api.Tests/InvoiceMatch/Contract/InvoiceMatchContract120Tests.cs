using Diten.ProcurementService.Api.Tests.TestInfrastructure;
using Xunit;

namespace Diten.ProcurementService.Api.Tests.InvoiceMatch;

/// <summary>
/// WP-PROC-COMMON-01 DL-4 = MOD-0143 DL-5 (AC-C3, AC-C6, AC-C7; sahip kararları V-1, V-2): <c>invoice-match.openapi.yaml</c> 1.1.1 → 1.2.0 is additive — nothing of 1.1.1 removed or changed,
/// the export operation(s) and the server-mode list parameters present. The single <c>reasonCode</c> keeps its schema (SC-18).
/// </summary>
public sealed class InvoiceMatchContract120Tests : ContractAdditiveTestsBase
{
    protected override string ContractRelativePath => "docs/analysis/contracts/invoice-match.openapi.yaml";
    protected override string FixtureRelativePath =>
        "services/Diten.ProcurementService/tests/Diten.ProcurementService.Api.Tests/InvoiceMatch/Contract/Fixtures/invoice-match-v1.1.1.openapi.yaml";
    protected override string FixtureSha256 => "aa88132c85b87e59c3f033c190f55bd3adb17b2ce74c0caa5c1984d4eaea7370";
    protected override string PreviousVersion => "1.1.1";
    protected override string NewVersion => "1.2.0";
    protected override (string Path, string OperationId)[] AddedGetOperations => [("/exceptions/export", "exportMatchExceptions")];
    protected override (string Path, string[] Parameters) ServerModeList => ("/exceptions", ["start", "length", "search", "orderBy", "orderDir", "reasonCodes", "status"]);
}
