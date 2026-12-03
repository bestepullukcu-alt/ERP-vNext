namespace Diten.AuthService.Domain.Authorization;

/// <summary>
/// MOD-0018-FU31 DL-2 — q10a (decision docs/records/decisions/2026-11/mod-0018-fu31-decisions-02.md, K-17; MOD-0178 AC-76
/// Q-10a): the warehouse outbound-shipment read must not stay on the tenant <c>Viewer</c> role. The template's System row
/// (K-4) and, in a tenant no depot event reached, the old Module row of <c>putaway-picking-packing</c> (K-5 (c)) are taken
/// back by <see cref="BaselineGrantRetraction"/> under <see cref="BaselineGrantRetraction.Policy.AlwaysRevoke"/> (the
/// entitlement is never read: the key goes to the Viewer by hand only) with the depot path's lifetime audit ids
/// (<see cref="BaselineGrantRetraction.AuditScheme.RowLifetime"/>; design record 02, D-2, D-3). Manual rows and rows of any
/// other module are never candidates. Off unless <c>Q10aViewerRetraction:Mode</c> says DryRun / Apply.
/// </summary>
public static class Q10aViewerOutboundReadRetraction
{
    public const string ViewerRoleName = "Viewer";

    /// <summary>The normalized module code of MOD-0178's putaway-picking-packing (the depot grant profile's code).</summary>
    public const string ModuleCode = "putaway-picking-packing";

    public const string OutboundReadKey = "warehouse.outbound-shipments.read";

    public static readonly BaselineGrantRetraction.Definition Definition = new(
        "q10a", "Q10aViewerRetraction:Mode", "q10a-viewer-outbound-read-retraction",
        "docs/records/decisions/2026-11/mod-0018-fu31-decisions-02.md",
        [new(ModuleCode, [OutboundReadKey])],
        TargetRoleName: ViewerRoleName,
        RetractionPolicy: BaselineGrantRetraction.Policy.AlwaysRevoke,
        CandidateModuleCode: ModuleCode,
        Audit: BaselineGrantRetraction.AuditScheme.RowLifetime);
}
