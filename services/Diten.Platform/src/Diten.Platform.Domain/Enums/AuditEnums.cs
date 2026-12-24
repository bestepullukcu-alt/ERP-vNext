namespace Diten.Platform.Domain.Enums;

public enum AuditCategory
{
    Unknown = 0,
    Security = 1,
    IdentityAccess = 2,
    TenantAdministration = 3,
    PlatformConfiguration = 4,
    ReferenceData = 5,
    ModuleCatalog = 6,
    SubscriptionBilling = 7,
    Quota = 8,
    DataExport = 9,
    DataPrivacy = 10,
    Integration = 11,
    System = 12,
    DocumentManagement = 13,
    MasterData = 14,
    PortfolioDelivery = 15,

    /// <summary>MOD-0024 — first use is Slice ATT-1 (task attachments); additive, no prior Tasks category existed.</summary>
    Tasks = 16,

    /// <summary>MOD-0022 e-Signature Service — signatures, invalidations, requests, policy, meanings, exports. Additive.</summary>
    ESignature = 17,

    /// <summary>Finance &amp; Treasury (DCP-011: MOD-0119, MOD-0120, MOD-0124, MOD-0126) — owner decision. Additive.</summary>
    Finance = 18,
    /// <summary>
    /// WP-VW-W6 F8-a (AUD-001 K4) — the commercial-suite service (Diten.CrmService: CRM modules and the commercial.*
    /// modules it hosts) forwarding through the shared Building.Blocks forwarder. Additive. 19, not 18: main-sync 2026-10-30 — Finance took 18 on main first.
    /// </summary>
    Crm = 19
}

public enum AuditOperation
{
    Unknown = 0,
    Create = 1,
    Update = 2,
    /// <summary>
    /// Business entity lifecycle deletion. This never means audit event record deletion.
    /// </summary>
    Delete = 3,
    Activate = 4,
    Deactivate = 5,
    Suspend = 6,
    Reactivate = 7,
    Assign = 8,
    Revoke = 9,
    Export = 10,
    Redact = 11,
    Login = 12,
    Logout = 13,
    PermissionDenied = 14,
    Execute = 15,
    LifecycleTransition = 16,

    /// <summary>
    /// MOD-0021-FU03 DL-4 (G-b) — a single-entity read (AUD-001 §7). Additive; the library mirror
    /// (CentralAuditPlatformValues.Operations) carries the same number.
    /// </summary>
    Read = 17
}

public enum AuditOutcome
{
    Unknown = 0,
    Succeeded = 1,
    Failed = 2,
    Denied = 3,

    /// <summary>
    /// BL-501 (CT HOLD 2026-10-14) — additive. The forwarded command's data committed, but the command never confirmed its
    /// end (the sender's process stopped between the commit and the confirmation): the record is kept, not shown as
    /// succeeded. Senders that do not set it are unaffected (default <see cref="Succeeded"/>).
    /// </summary>
    Unconfirmed = 4
}

public enum AuditActorType
{
    Unknown = 0,
    PlatformAdministrator = 1,
    PartnerAdministrator = 2,
    TenantUser = 3,
    System = 4,
    Service = 5
}

public enum AuditRedactionStatus
{
    None = 0,
    ActorPiiRedacted = 1,
    SensitiveFieldsRedacted = 2
}
