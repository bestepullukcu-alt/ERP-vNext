namespace Diten.BuildingBlocks.CentralAudit;

/// <summary>
/// Platform's audit enums by NAME → the number its JSON binder reads (<c>AuditAppendRequest</c> binds enums from numbers;
/// the Platform API registers no string-enum converter — the MDM and Auth forwarders send numbers for the same reason).
/// A mirror of <c>services/Diten.Platform/src/Diten.Platform.Domain/Enums/AuditEnums.cs</c>; the test
/// <c>CentralAuditDispatcherTests.The_platform_enum_mirror_matches_AuditEnums_cs</c> reads that file and fails when the two drift.
/// </summary>
public static class CentralAuditPlatformValues
{
    public static readonly IReadOnlyDictionary<string, int> Categories = new Dictionary<string, int>(StringComparer.Ordinal)
    {
        ["Security"] = 1,
        ["IdentityAccess"] = 2,
        ["TenantAdministration"] = 3,
        ["PlatformConfiguration"] = 4,
        ["ReferenceData"] = 5,
        ["ModuleCatalog"] = 6,
        ["SubscriptionBilling"] = 7,
        ["Quota"] = 8,
        ["DataExport"] = 9,
        ["DataPrivacy"] = 10,
        ["Integration"] = 11,
        ["System"] = 12,
        ["DocumentManagement"] = 13,
        ["MasterData"] = 14,
        ["PortfolioDelivery"] = 15,
        ["Tasks"] = 16,
        ["ESignature"] = 17,
        ["Finance"] = 18,
        // main-sync 2026-10-26 — Platform AuditEnums.AuditModule.Crm (WP-VW-W6 F8-a, CRM central forwarding); 19 since main-sync 2026-10-30 (Finance = 18).
        ["Crm"] = 19
    };

    public static readonly IReadOnlyDictionary<string, int> Operations = new Dictionary<string, int>(StringComparer.Ordinal)
    {
        ["Create"] = 1,
        ["Update"] = 2,
        ["Delete"] = 3,
        ["Activate"] = 4,
        ["Deactivate"] = 5,
        ["Suspend"] = 6,
        ["Reactivate"] = 7,
        ["Assign"] = 8,
        ["Revoke"] = 9,
        ["Export"] = 10,
        ["Redact"] = 11,
        ["Login"] = 12,
        ["Logout"] = 13,
        ["PermissionDenied"] = 14,
        ["Execute"] = 15,
        ["LifecycleTransition"] = 16,
        // MOD-0021-FU03 DL-4 — Platform AuditEnums.AuditOperation.Read (a single-entity read record).
        [ReadOperation] = 17
    };

    /// <summary>MOD-0021-FU03 DL-4 — the operation of every read row (<see cref="ICentralAuditReadRecorder"/>).</summary>
    public const string ReadOperation = "Read";

    public static readonly IReadOnlyDictionary<string, int> ActorTypes = new Dictionary<string, int>(StringComparer.Ordinal)
    {
        [CentralAuditActorTypes.PlatformAdministrator] = 1,
        [CentralAuditActorTypes.PartnerAdministrator] = 2,
        [CentralAuditActorTypes.TenantUser] = 3,
        [CentralAuditActorTypes.System] = 4,
        [CentralAuditActorTypes.Service] = 5
    };

    /// <summary>Platform <c>AuditOutcome.Succeeded</c>.</summary>
    public const int OutcomeSucceeded = 1;

    /// <summary>Platform <c>AuditOutcome.Unconfirmed</c>: an orphan row — committed, but its command never confirmed the end.</summary>
    public const int OutcomeUnconfirmed = 4;

    /// <summary>Platform <c>AuditOutcome.Failed</c> (MOD-0021-FU03 DL-2: a regulated command's refusal row).</summary>
    public const int OutcomeFailed = 2;

    /// <summary>Platform <c>AuditOutcome.Denied</c> (MOD-0021-FU03 DL-2: refused by the command's own code).</summary>
    public const int OutcomeDenied = 3;

    public static int OutcomeOf(CentralAuditOutboxRecord record) => record.Outcome switch
    {
        CentralAuditFailureClass.FailedOutcome => OutcomeFailed,
        CentralAuditFailureClass.DeniedOutcome => OutcomeDenied,
        _ => record.ConfirmedByCommand ? OutcomeSucceeded : OutcomeUnconfirmed
    };

    public static bool IsKnown(CentralAuditMetadata metadata) =>
        Categories.ContainsKey(metadata.Category) && Operations.ContainsKey(metadata.Operation);
}
