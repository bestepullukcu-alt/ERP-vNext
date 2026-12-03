namespace Diten.Platform.Infrastructure.Persistence.Schema;

/// <summary>
/// A named slice of the platform schema. A test asks for the slice it actually uses; production asks for
/// every slice. Both read the SAME manifest, so a slice can never drift away from what production builds.
/// </summary>
public enum SchemaProfile
{
    /// <summary>Tenants, module catalog, subscriptions, quotas, interface registry, job logs, saved views.</summary>
    Core = 1,

    /// <summary>The audit trail: events, retention policies, tenant preferences, outbox.</summary>
    AccessGovernance = 2,

    /// <summary>MOD-0290 business reference data: sets, versions, assignments, publish operations.</summary>
    BusinessReferenceData = 3,

    /// <summary>Transport bookkeeping: outbox_events, consumed_events.</summary>
    Eventing = 4,

    /// <summary>Messaging settings, templates, dispatches.</summary>
    Notification = 5,

    /// <summary>MOD-0288 organization units, positions, position assignments, person references.</summary>
    Organization = 6,

    /// <summary>MOD-0023 workflow engine and MOD-0024 task engine.</summary>
    WorkflowWorkCenter = 7,

    /// <summary>MOD-0029 controlled documents, templates, shares, access policies.</summary>
    DocumentManagement = 8,

    /// <summary>MOD-0362 (formerly CAND-CAP-0010) Working Calendar &amp; Public Holidays: working_calendars + import batches.</summary>
    WorkingCalendar = 9,

    /// <summary>MOD-0357 Management Review &amp; Cadence: the meeting↔task bridge (S1). Meeting/minutes/attendee
    /// collections join this profile in later slices (S2+).</summary>
    Meetings = 10,

    /// <summary>MOD-0031 Evidence Linking (slice 1): evidence_links.</summary>
    EvidenceLinking = 11,

    /// <summary>MOD-0280-FU01 Time Entry &amp; Weekly Timesheet (ADR-004): weeks, entries, task totals, categories,
    /// settings. T1b adds timer segments and meeting suggestions to this profile.</summary>
    TimeEntry = 12,

    /// <summary>MOD-0022 e-Signature Service (E2): records, invalidations, requests, policies, policy history, meanings,
    /// signable actions, exports, number counters. (WP-MVP1-SYNC1: 12 → 13 — main's TimeEntry took 12; the value is a
    /// code-only selector, never stored.)</summary>
    ESignature = 13,

    /// <summary>MOD-0040-FU02 Record Code Service (RCS-001): counters, the allocation ledger, group-prefix settings.</summary>
    RecordCodes = 14,

    /// <summary>MOD-0012-FU01 Tenant Runtime Secret Vault: tenant secrets (envelope-encrypted) and their idempotency rows.</summary>
    TenantSecrets = 15
}
