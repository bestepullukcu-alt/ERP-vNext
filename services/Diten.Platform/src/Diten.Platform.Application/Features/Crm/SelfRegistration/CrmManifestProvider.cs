using Diten.BuildingBlocks.ModuleRegistration.Abstractions;
using Diten.Platform.Application.Contracts;
using Diten.Platform.Application.Features.DocumentRepository;

namespace Diten.Platform.Application.Features.Crm.SelfRegistration;

/// <summary>
/// MOD-0149 Customer 360 / Account Hierarchy — Commercial Suite CRM module self-registration manifest.
/// <para>Reconciles the code-owned identity of the CRM catalog entry (ModuleCode <c>CRM</c>) and its page/permission
/// descriptors. An operator had already created the <c>CRM</c> catalog item manually (Origin=Manual,
/// IsTenantAssignable=true); pushing this manifest flips it to Origin=SelfRegistered while PRESERVING every SOFT
/// operator field (Domain/Service/DisplayName/SortOrder/IsTenantAssignable) per the reconcile ownership rules — so
/// tenant-assignability and the operator's taxonomy choices are untouched.</para>
/// <para><b>Navigation (MOD-0285 data-driven, 2026-08-28):</b> the tenant shell no longer hand-writes CRM links —
/// origin/main adopted the <c>DynamicModuleMenu</c> and its <c>_LayoutTenantShell</c> carries NO static CRM
/// &lt;li&gt; entries. So every CRM page below is registered <c>IsNavigationVisible = true</c>: the descriptor is now
/// the ONLY source of the sidebar entry (double-render is impossible — there is nothing static left to double).
/// Each page's <c>Nav.Page.{code}</c> label is shipped in all seven tenant languages in SharedResource.*.resx
/// (NavManifestL10nGuardTests enforces the key exists), and its RequiredPermission is the verbatim key the CRM page
/// controller and CrmService <c>[HasPermission]</c> both enforce — the sidebar entry only renders for a tenant
/// entitled to CRM and granted that permission.</para>
/// <para>This provider lives in Platform.Application (like the Organization/Workflow cross-service providers); it does
/// NOT add a manifest push inside CrmService, and it declares no Account business capability.</para>
/// </summary>
public sealed class CrmManifestProvider : IModuleManifestProvider
{
    // Verbatim read-permission keys the Diten.Web CRM controllers and CrmService [HasPermission] both enforce.
    private const string AccountsRead = "crm.account.read";
    private const string ContactsRead = "crm.contact.read";
    private const string TerritoryRead = "crm.territory.read";
    private const string SegmentsRead = "crm.segment.read";
    private const string StrategyTemplatesRead = "crm.strategy-template.read";
    private const string CampaignsRead = "crm.campaign.read";
    private const string PlannedVisitsRead = "crm.planned-visit.read";
    private const string VisitPlanRead = "crm.visit-plan.read";
    // WP-VP-FIX-1 — the canonical key (not the crm.territory.read fallback the Web console also accepts): it is granted
    // to the 97c5 tenant Admin (manual-grant-mod0155, measured 2026-10-06), so the entry renders where the page opens.
    private const string VisitReportRead = "crm.visit-report.read";
    private const string CyclePeriodsRead = "crm.cycle-period.read";
    private const string CycleCapacityRead = "crm.cycle-capacity.read";
    private const string ConsentRead = "crm.consent.read";
    private const string KnowledgeRead = "crm.knowledge.read";
    private const string KnowledgeConceptRead = "crm.knowledge.concept.read";
    private const string KnowledgePathRead = "crm.knowledge.path.read";
    private const string ContentEngagementJourneyRead = "crm.knowledge.content-engagement-journey.read";
    private const string ClaimRead = "crm.claim.read";
    // WP-VW-W3 (W3-BE-b) — the objection library (approved answers to doctor objections; approve ≠ manage, SoD).
    private const string ObjectionResponseRead = "crm.objection-response.read";
    // WP-VW-W3 (W3-BE-c) — the visit evidence settings page (read without managing, K-C4).
    private const string VisitEvidencePolicyRead = "crm.visit-evidence-policy.read";
    private const string EligibilityRead = "crm.eligibility.read";
    private const string SafetyTextRead = "crm.safety-text.read";
    private const string CountryLegalProfileRead = "crm.country-legal-profile.read";

    // MOD-0165-FU03 (WP-FREQ-A). The canonical crm.visit-frequency-policy.* keys are not seeded yet, so — exactly like
    // the CrmService [HasPermission] guards and the Diten.Web console — the page's read gate runs on the documented
    // fallback (crm.territory.read). Using the fallback here means the sidebar entry actually renders for a CRM user
    // today; it flips to the canonical key when MOD-0165-FU-RBAC lands. The action descriptors below carry the
    // canonical write/resolve keys so an RBAC admin can grant them ahead of that follow-up.
    private const string VisitFrequencyPolicyReadFallback = TerritoryRead;

    // WP-0149-AR-DL1-FU01 (MOD-0149 §30, CRM-ACCOUNT-LOOKUP 1.0.0) — the key CrmService AccountController enforces on
    // the Treasury AR endpoints U-1 (lookup-validation) and U-3 (lookup). It has no page or button, so it is declared
    // only as an API permission (FU-RSV-01) — never on a page or action — so it reaches the Auth catalog and a tenant
    // admin can grant it.
    private const string AccountLookupValidation = "crm.account.lookup-validation";

    // WP-0149-SHIPTO-DL3b (MOD-0149 §32.3 K-13, CRM-ACCOUNT-LOOKUP 1.1) — the key CrmService AccountController enforces on
    // U-4 (ship-to). No page or button either: an API permission only.
    private const string AccountShipToRead = "crm.account-ship-to.read";

    public ModuleManifestDocument GetManifest() =>
        new(
            ModuleCode: "CRM",
            ModuleName: "CRM",
            DisplayName: "CRM",
            Domain: "Sales", // SOFT: only seeds on first-register; the existing item's operator Domain is preserved.
            Service: "DitenCrmService", // SOFT: preserved for the existing item (operator may correct the legacy value).
            ModuleVersion: "1.0.0",
            IsTenantAssignable: true, // SOFT: preserved for the existing item (already true).
            SortOrder: 60,
            Icon: "bx-buildings",
            IsBaseline: false, // HARD: CRM is a licensed module — tenant entitlement required (never entitlement-free).
            // SYNC 2026-11-09 (S0) — ONE list: main's WP-0149-AR-DL1-FU01 key and the test branch's MOD-0156 key each arrived as
            // their own ApiPermissions argument (no textual conflict, CS1740 after the merge); both entries are kept as they were.
            ApiPermissions:
            [
                new ModuleManifestPermission(AccountLookupValidation, "Validate and look up accounts (Treasury AR, CRM-ACCOUNT-LOOKUP)", "Tenant"),
                // WP-0149-SHIPTO-DL3b — MOD-0149 §32.3 (K-13): the U-4 ship-to key. API-only like the lookup key: on no page
                // and no action; CrmService enforces it with [HasPermission] on GET /api/crm/accounts/{id}/ship-to.
                new ModuleManifestPermission(AccountShipToRead, "Read account ship-to addresses (CRM-ACCOUNT-LOOKUP 1.1)", "Tenant"),
                // WP-VW-W6 W6-BE-b + W6-WEB-b — the MOD-0156 key without a screen yet (the FX import endpoint; screen D enters and
                // corrects rates one by one). The other fifteen MOD-0156 keys are the COMMERCIALPRICING page and its actions below,
                // the MOD-0168 keys the PREORDERS / PREORDERSETTINGS pages. CrmService enforces each one with [HasPermission].
                new ModuleManifestPermission("commercial.fx-rates.import", "Import FX Rates")
            ],
            Pages:
            [
                // Each page's Actions declare the granular write operations (with the verbatim permission the CRM
                // controller + CrmService [HasPermission] enforce) so the module catalogue carries page-action
                // descriptors an RBAC admin can grant — not just the read gate on the page itself.
                new ModuleManifestPage("ACCOUNTS", "Accounts", "/CRM/Accounts", AccountsRead, null, true, "List", 10,
                [
                    new ModuleManifestAction("CREATE", "New Account", "crm.account.create", "Toolbar", 10, false, true, false),
                    new ModuleManifestAction("EDIT", "Edit Account", "crm.account.update", "RowAction", 20, false, false, true),
                    // MOD-0149-FU02 (§3.5, OD-11) — the explicit-grant-only company-country read (the crm.visit-plan.read-all
                    // precedent below): a declared AUTHORITY so an authorized person can grant it to a tenant role; the
                    // entitlement sync and the full-catalog path never grant it (ExplicitGrantOnly).
                    new ModuleManifestAction("READ_ALL", "Read All Accounts (Company Countries)", "crm.account.read-all", "Toolbar", 30, false, true, false)
                ]),
                new ModuleManifestPage("CONTACTS", "Contacts", "/CRM/Contacts", ContactsRead, null, true, "List", 20,
                [
                    new ModuleManifestAction("CREATE", "New Contact", "crm.contact.create", "Toolbar", 10, false, true, false),
                    new ModuleManifestAction("IMPORT", "Import Contacts", "crm.contact.import", "Toolbar", 20, false, true, false),
                    new ModuleManifestAction("EXPORT", "Export Contacts", "crm.contact.export", "Toolbar", 30, false, true, false),
                    new ModuleManifestAction("EDIT", "Edit Contact", "crm.contact.update", "RowAction", 40, false, false, true),
                    // MOD-0149-FU02 (§3.5, OD-11) — the contact twin of the account READ_ALL above.
                    new ModuleManifestAction("READ_ALL", "Read All Contacts (Company Countries)", "crm.contact.read-all", "Toolbar", 50, false, true, false)
                ]),
                new ModuleManifestPage("TERRITORY_MANAGEMENT", "Territory Management", "/CRM/TerritoryManagement", TerritoryRead, null, true, "List", 30,
                [
                    new ModuleManifestAction("MANAGE_MODEL", "Manage Model", "crm.territory.model.manage", "Toolbar", 10, false, true, false),
                    new ModuleManifestAction("MANAGE_NODE", "Manage Node", "crm.territory.node.manage", "RowAction", 20, false, false, true)
                ]),
                new ModuleManifestPage("SEGMENTS", "Segments", "/CRM/Segments", SegmentsRead, null, true, "List", 40,
                [
                    new ModuleManifestAction("MANAGE", "New Segment", "crm.segment.manage", "Toolbar", 10, false, true, false),
                    new ModuleManifestAction("ACTIVATE", "Activate", "crm.segment.activate", "RowAction", 20, false, false, true)
                ]),
                new ModuleManifestPage("STRATEGY_TEMPLATES", "Strategy Templates", "/CRM/StrategyTemplates", StrategyTemplatesRead, null, true, "List", 50,
                [
                    new ModuleManifestAction("MANAGE", "New Strategy Template", "crm.strategy-template.manage", "Toolbar", 10, false, true, false),
                    new ModuleManifestAction("ACTIVATE", "Activate", "crm.strategy-template.activate", "RowAction", 20, false, false, true)
                ]),
                new ModuleManifestPage("CAMPAIGNS", "Campaigns", "/CRM/Campaigns", CampaignsRead, null, true, "List", 60,
                [
                    new ModuleManifestAction("MANAGE", "New Campaign", "crm.campaign.manage", "Toolbar", 10, false, true, false),
                    new ModuleManifestAction("MANAGE_TARGETS", "Manage Targets", "crm.campaign.target.manage", "RowAction", 20, false, false, true),
                    new ModuleManifestAction("SNAPSHOT", "Take Snapshot", "crm.campaign.snapshot.create", "RowAction", 30, false, false, true)
                ]),
                // WP-VP-FIX-1 (D7) — MOD-0155 FU05 Visit Planning console (the rep's week plan → apply writes FU01 atoms)
                // and FU02 Visit Execution calendar (record / amend the immutable Visit Report). Both pages existed with
                // no sidebar entry. Planning sits right before Planned Visits (65), Execution right after it.
                // WP-VW-W2 (CT, WEB-a) — the Visit Workspace: one calendar to plan, run and report visits (MOD-0155 VW).
                // Above Visit Planning; the older pages stay until W9. The page itself also needs crm.visit-plan.read
                // (its own UAS-001 notice otherwise).
                // WP-VW-W3 (BE-a) — the visit execution keys (start / capture / finish / signature, the reads) and the tenant's
                // evidence policy (K-W2); declared here so a role can receive them from the role-permission screen (no seed).
                new ModuleManifestPage("VISIT_WORKSPACE", "Visit Workspace", "/CRM/VisitWorkspace", VisitReportRead, null, true, "List", 63,
                [
                    new ModuleManifestAction("EXECUTION_READ", "Read Visit Execution", "crm.visit-execution.read", "RowAction", 10, false, false, true),
                    new ModuleManifestAction("EXECUTION_RECORD", "Start and Record Visit", "crm.visit-execution.record", "RowAction", 20, false, false, true),
                    new ModuleManifestAction("EVIDENCE_POLICY", "Manage Visit Evidence Policy", "crm.visit-evidence-policy.manage", "Toolbar", 30, false, true, false),
                    // WP-VW-W3-AUTH — the document repository's scope-bound visit-evidence keys (W3-PLT), declared on this
                    // tenant route so the manifest sync carries Scope=Tenant for them. Without a page home they reach Auth
                    // only through the scopeless A1 auto-registration, which stamps every new platform.* key PlatformAdmin,
                    // and no tenant role can then be granted them. They open ONLY the CrmVisitEvidence scope:
                    //   write    — stores visit evidence (photo, signature); compensation-deletes only evidence the caller created.
                    //   read     — reads only visit evidence the caller created.
                    //   read-all — reads every visit evidence object in the tenant (manager / reviewer).
                    // The general platform.document-repository.read / .manage are deliberately NOT declared here.
                    new ModuleManifestAction("EVIDENCE_WRITE", "Store Own Visit Evidence (Photo, Signature)", DocumentRepositoryPermissions.VisitEvidenceWrite, "RowAction", 40, false, false, true),
                    new ModuleManifestAction("EVIDENCE_READ", "Read Own Visit Evidence", DocumentRepositoryPermissions.VisitEvidenceRead, "RowAction", 50, false, false, true),
                    new ModuleManifestAction("EVIDENCE_READ_ALL", "Read All Visit Evidence (Tenant-Wide)", DocumentRepositoryPermissions.VisitEvidenceReadAll, "Toolbar", 60, false, true, false)
                ]),
                // WP-VW-W3 (W3-BE-c) — the visit evidence settings (tenant rules, effective rules of a rep, change history,
                // time-boxed exceptions approved in the Work Center — template CRM-VISIT-EVIDENCE-EXC). Read without
                // managing; the exception keys are separate (the approval itself is the workflow task's).
                new ModuleManifestPage("VISIT_EVIDENCE_SETTINGS", "Visit Evidence Settings", "/CRM/VisitEvidenceSettings", VisitEvidencePolicyRead, null, true, "List", 67,
                [
                    new ModuleManifestAction("MANAGE_POLICY", "Manage Visit Evidence Policy", "crm.visit-evidence-policy.manage", "Toolbar", 10, false, true, false),
                    new ModuleManifestAction("EXCEPTION_READ", "Read Time-Boxed Exceptions", "crm.visit-evidence-exception.read", "RowAction", 20, false, false, true),
                    new ModuleManifestAction("EXCEPTION_MANAGE", "Manage Time-Boxed Exceptions", "crm.visit-evidence-exception.manage", "Toolbar", 30, false, true, false)
                ]),
                // WP-VW-W4 (W4-BE-c) — the per-product potential thresholds (Low / Medium / High, marketing). The doctor
                // insights keys live on this page so a role can receive them from the role-permission screen: the report
                // and the doctor card read with .read (own + team doctors), .read-all is the whole tenant, .read-aggregate
                // the marketing counts without a doctor's identity, .manage a hand edit of the doctor profile.
                new ModuleManifestPage("CRM_DOCTOR_INSIGHT_THRESHOLDS", "Potential Thresholds", "/CRM/PotentialThresholds", "crm.doctor-insights.thresholds.manage", null, true, "List", 68,
                [
                    new ModuleManifestAction("INSIGHTS_READ", "Read Doctor Insights", "crm.doctor-insights.read", "RowAction", 10, false, false, true),
                    new ModuleManifestAction("INSIGHTS_MANAGE", "Edit Doctor Profiles", "crm.doctor-insights.manage", "Toolbar", 20, false, true, false),
                    new ModuleManifestAction("INSIGHTS_READ_ALL", "Read All Doctors' Insights", "crm.doctor-insights.read-all", "RowAction", 30, false, false, true),
                    new ModuleManifestAction("INSIGHTS_READ_AGGREGATE", "Read Aggregated Doctor Insights", "crm.doctor-insights.read-aggregate", "RowAction", 40, false, false, true)
                ]),
                // WP-VW-W3E (W3E-BE-a, §2.7) — the institution QR codes (bulk page: state, issue, print). Read = the QR state
                // and history (never a payload); manage = issue / regenerate / revoke / print.
                new ModuleManifestPage("CRM_VISIT_QR_CODES", "Visit QR Codes", "/CRM/VisitQrCodes", "crm.visit-qr.read", null, true, "List", 69,
                [
                    new ModuleManifestAction("QR_MANAGE", "Issue, Revoke and Print Institution QR Codes", "crm.visit-qr.manage", "Toolbar", 10, false, true, false)
                ]),
                new ModuleManifestPage("VISIT_PLANNING", "Visit Planning", "/CRM/VisitPlanning", VisitPlanRead, null, true, "List", 64,
                [
                    new ModuleManifestAction("GENERATE", "Generate Plan", "crm.visit-plan.generate", "Toolbar", 10, false, true, false),
                    new ModuleManifestAction("APPLY", "Apply Plan", "crm.visit-plan.apply", "RowAction", 20, false, false, true),
                    // WP-VP-2 (B-1) — manifest home of the explicit-grant-only tenant-wide read (Tier-3), the
                    // platform.tasks.read-all precedent: a declared AUTHORITY so an authorized person can grant it to a
                    // tenant role; the entitlement sync and the full-catalog path never grant it (ExplicitGrantOnly).
                    new ModuleManifestAction("READ_ALL", "Read All Visit Plans (Tenant-Wide)", "crm.visit-plan.read-all", "Toolbar", 30, false, true, false)
                ]),
                new ModuleManifestPage("VISIT_EXECUTION", "Visit Execution", "/CRM/VisitExecution", VisitReportRead, null, true, "List", 66,
                [
                    new ModuleManifestAction("RECORD", "Record Visit", "crm.visit-report.record", "RowAction", 10, false, false, true),
                    new ModuleManifestAction("AMEND", "Amend Report", "crm.visit-report.amend", "RowAction", 20, false, false, true),
                    // WP-VW-W4 (W4-BE-a, G2) — competitor usage counts from the reports (no doctor identity, cells under 5
                    // hidden); the MDM competitor screens read it.
                    new ModuleManifestAction("READ_AGGREGATE", "Read Report Usage Counts", "crm.visit-report.read-aggregate", "RowAction", 30, false, false, true)
                ]),
                // MOD-0155-FU01 Visit Planning / Planned Visit — the field team's planning atom. confirm is a SEPARATE
                // key from manage (author-vs-confirmer SoD); there is no delete/bulk-delete surface (cancel/archive).
                new ModuleManifestPage("PLANNED_VISITS", "Planned Visits", "/CRM/PlannedVisits", PlannedVisitsRead, null, true, "List", 65,
                [
                    new ModuleManifestAction("MANAGE", "New Planned Visit", "crm.planned-visit.manage", "Toolbar", 10, false, true, false),
                    new ModuleManifestAction("CONFIRM", "Confirm", "crm.planned-visit.confirm", "RowAction", 20, false, false, true),
                    // WP-VP-2 (B-1) — explicit-grant-only tenant-wide read of planned visits + visit reports (see above).
                    new ModuleManifestAction("READ_ALL", "Read All Planned Visits (Tenant-Wide)", "crm.planned-visit.read-all", "Toolbar", 30, false, true, false)
                ]),
                new ModuleManifestPage("CYCLE_PERIODS", "Cycle Periods", "/CRM/CyclePeriods", CyclePeriodsRead, null, true, "List", 70,
                [
                    new ModuleManifestAction("MANAGE", "New Cycle Period", "crm.cycle-period.manage", "Toolbar", 10, false, true, false),
                    new ModuleManifestAction("ACTIVATE", "Activate", "crm.cycle-period.activate", "RowAction", 20, false, false, true)
                ]),
                new ModuleManifestPage("CYCLE_CAPACITIES", "Cycle Capacity", "/CRM/CycleCapacities", CycleCapacityRead, null, true, "List", 80,
                [
                    new ModuleManifestAction("MANAGE", "New Cycle Capacity", "crm.cycle-capacity.manage", "Toolbar", 10, false, true, false)
                ]),
                new ModuleManifestPage("CONSENT_PREFERENCES", "Consent & Preferences", "/CRM/ConsentPreferences", ConsentRead, null, true, "List", 90,
                [
                    new ModuleManifestAction("MANAGE_CONSENT", "Manage Consent", "crm.consent.manage", "Toolbar", 10, false, true, false),
                    new ModuleManifestAction("MANAGE_PREFERENCE", "Manage Preferences", "crm.preference.manage", "Toolbar", 20, false, true, false),
                    new ModuleManifestAction("EVALUATE", "Evaluate", "crm.consent.evaluate", "RowAction", 30, false, false, true)
                ]),
                new ModuleManifestPage("KNOWLEDGE", "Knowledge", "/CRM/Knowledge", KnowledgeRead, null, true, "List", 100,
                [
                    new ModuleManifestAction("MANAGE", "New Content", "crm.knowledge.manage", "Toolbar", 10, false, true, false),
                    new ModuleManifestAction("MANAGE_SUBJECT", "Manage Subjects", "crm.knowledge.subject.manage", "Toolbar", 20, false, true, false)
                ]),
                new ModuleManifestPage("KNOWLEDGE_CONCEPTS", "Concepts", "/CRM/KnowledgeConcepts", KnowledgeConceptRead, null, true, "List", 110,
                [
                    new ModuleManifestAction("MANAGE", "New Concept", "crm.knowledge.concept.manage", "Toolbar", 10, false, true, false)
                ]),
                new ModuleManifestPage("KNOWLEDGE_PATHS", "Knowledge Paths", "/CRM/KnowledgePaths", KnowledgePathRead, null, true, "List", 120,
                [
                    new ModuleManifestAction("MANAGE", "New Knowledge Path", "crm.knowledge.path.manage", "Toolbar", 10, false, true, false),
                    new ModuleManifestAction("PUBLISH", "Publish", "crm.knowledge.path.publish", "RowAction", 20, false, false, true)
                ]),
                new ModuleManifestPage("CONTENT_ENGAGEMENT_JOURNEYS", "Content Engagement Journeys", "/CRM/ContentEngagementJourneys", ContentEngagementJourneyRead, null, true, "List", 130,
                [
                    new ModuleManifestAction("MANAGE", "New Journey", "crm.knowledge.content-engagement-journey.manage", "Toolbar", 10, false, true, false),
                    new ModuleManifestAction("PUBLISH", "Publish", "crm.knowledge.content-engagement-journey.publish", "RowAction", 20, false, false, true)
                ]),
                // SCMM-12 (MOD-0363, formerly CAND-CAP-0011) Claim authoring console. approve is a SEPARATE key from manage (author-vs-
                // approver SoD); there is no delete surface (closing a claim is Archive).
                new ModuleManifestPage("CLAIMS", "Claims", "/CRM/Claims", ClaimRead, null, true, "List", 140,
                [
                    new ModuleManifestAction("MANAGE", "New Claim", "crm.claim.manage", "Toolbar", 10, false, true, false),
                    new ModuleManifestAction("APPROVE", "Approve", "crm.claim.approve", "RowAction", 20, false, false, true)
                ]),
                // WP-VW-W3 (W3-BE-b) — the objection library's keys.
                // WP-VW-W3 (W3-BE-c) — now IN the navigation (the W3-WEB-c screen, Content Studio group next to Claims).
                // The approval is the MOD-0023 task in the Work Center (template CRM-OBJ-RESP, MED-DIR): SUBMIT sends a
                // draft to it (and withdraws it); the direct approve key is no longer declared (its endpoint answers 409).
                new ModuleManifestPage("OBJECTION_RESPONSES", "Objection Responses", "/CRM/ObjectionResponses", ObjectionResponseRead, null, true, "List", 145,
                [
                    new ModuleManifestAction("MANAGE", "New Objection Response", "crm.objection-response.manage", "Toolbar", 10, false, true, false),
                    new ModuleManifestAction("SUBMIT", "Submit for Approval", "crm.objection-response.submit", "RowAction", 20, false, false, true)
                ]),
                // WP-KP-5a-UI — the Regulatory-approved master data the page designer's locked blocks will read
                // (DESIGN-KP-STUDIO §2.4): safety texts (product × country × language) and country legal profiles
                // (country × language). The approval itself is the MOD-0023 Regulatory task (K1); SUBMIT sends a draft
                // to it. No delete surface (Archive).
                new ModuleManifestPage("SAFETY_TEXTS", "Safety Texts", "/CRM/SafetyTexts", SafetyTextRead, null, true, "List", 150,
                [
                    new ModuleManifestAction("MANAGE", "New Safety Text", "crm.safety-text.manage", "Toolbar", 10, false, true, false),
                    new ModuleManifestAction("SUBMIT", "Submit for Approval", "crm.safety-text.submit", "RowAction", 20, false, false, true)
                ]),
                new ModuleManifestPage("LEGAL_PROFILES", "Legal Profiles", "/CRM/LegalProfiles", CountryLegalProfileRead, null, true, "List", 160,
                [
                    new ModuleManifestAction("MANAGE", "New Legal Profile", "crm.country-legal-profile.manage", "Toolbar", 10, false, true, false),
                    new ModuleManifestAction("SUBMIT", "Submit for Approval", "crm.country-legal-profile.submit", "RowAction", 20, false, false, true)
                ]),
                // WP-SB-1R retired the Content Scopes page (CONTENT_SCOPES) and WP-KP-4 the Content Sets page
                // (CONTENT_SETS): the Knowledge Path Studio (KNOWLEDGE_PATHS) took the content set's job. A re-registration
                // of this manifest prunes both pages from the live menu.
                // SCMM-11-UI (MOD-0363, formerly CAND-CAP-0011) eligibility policy authoring + evaluate. evaluate is a SEPARATE key from
                // manage (author-vs-evaluator SoD); no delete surface (Archive).
                new ModuleManifestPage("ELIGIBILITY_POLICIES", "Eligibility Policies", "/CRM/EligibilityPolicies", EligibilityRead, null, true, "List", 170,
                [
                    new ModuleManifestAction("MANAGE", "New Policy", "crm.eligibility.manage", "Toolbar", 10, false, true, false),
                    new ModuleManifestAction("EVALUATE", "Evaluate", "crm.eligibility.evaluate", "Toolbar", 20, false, true, false)
                ]),
                // MOD-0165-FU03 (WP-FREQ-A) Visit Frequency / Call-Cycle Policy console. Archive closes a policy as
                // readable history; Delete is the WP-FREQ-A soft-delete that removes it from the working set (both soft,
                // no hard delete). resolve is a SEPARATE read op from manage. Read gate = territory.read fallback until
                // MOD-0165-FU-RBAC seeds the canonical keys (see VisitFrequencyPolicyReadFallback).
                new ModuleManifestPage("VISIT_FREQUENCY_POLICIES", "Visit Frequency Policies", "/CRM/VisitFrequencyPolicies", VisitFrequencyPolicyReadFallback, null, true, "List", 180,
                [
                    new ModuleManifestAction("MANAGE", "New Policy", "crm.visit-frequency-policy.manage", "Toolbar", 10, false, true, false),
                    new ModuleManifestAction("RESOLVE", "Resolve", "crm.visit-frequency-policy.resolve", "Toolbar", 20, false, true, false),
                    new ModuleManifestAction("DELETE", "Delete", "crm.visit-frequency-policy.manage", "RowAction", 30, false, false, true)
                ]),
                // WP-VW-W3E (BE-b, §2.7, K-W3E-11) — the manager's visit evidence flags (read only): .read = the caller's
                // team (+ the caller), .read-all = the tenant.
                new ModuleManifestPage("CRM_VISIT_EVIDENCE_FLAGS", "Visit Evidence Flags", "/CRM/VisitEvidenceFlags", "crm.visit-evidence-flags.read", null, true, "List", 71,
                [
                    new ModuleManifestAction("FLAGS_READ_ALL", "Read All Visit Evidence Flags (Tenant-Wide)", "crm.visit-evidence-flags.read-all", "Toolbar", 10, false, true, false)
                ]),
                // WP-VW-W5 (W5-WEB, K-N9) — the sent visit e-mails (list + preview) and the notification settings card: .read =
                // the caller's own + team's visit e-mails; .settings.manage = the tenant's PV / MSL mailboxes and switches, and
                // every visit e-mail of the tenant (the settings tab is drawn only with it).
                new ModuleManifestPage("CRM_VISIT_NOTIFICATIONS", "Sent Visit E-mails", "/CRM/VisitNotifications", "crm.visit-notifications.read", null, true, "List", 72,
                [
                    new ModuleManifestAction("SETTINGS_MANAGE", "Manage Visit Notification Settings", "crm.visit-notifications.settings.manage", "Toolbar", 10, false, true, false)
                ]),
                // WP-VW-W6 (W6-WEB-a, MOD-0168 §9 / §14) — the pharmacy pre-orders (B list → A create / edit, Details, C approval,
                // C-link, E document) and the tenant's pre-order settings. .read = own + team (+ the resolved approver); every
                // other §14 key is an action of the page it is used on. DEFINITION ONLY — the role grant is W6-CFG.
                new ModuleManifestPage("PREORDERS", "Pre-Orders", "/Commercial/PreOrders", "commercial.pre-orders.read", null, true, "List", 73,
                [
                    new ModuleManifestAction("READ_ALL", "Read All Pre-Orders", "commercial.pre-orders.read-all", "Toolbar", 10, false, true, false),
                    new ModuleManifestAction("CREATE", "Create and Edit Pre-Order Drafts", "commercial.pre-orders.create", "Toolbar", 20, false, true, false),
                    new ModuleManifestAction("SUBMIT", "Submit Pre-Orders", "commercial.pre-orders.submit", "RowAction", 30, false, false, true),
                    new ModuleManifestAction("APPROVE", "Approve, Reject or Send Back Pre-Orders", "commercial.pre-orders.approve", "RowAction", 40, false, false, true),
                    new ModuleManifestAction("CANCEL", "Cancel Pre-Orders", "commercial.pre-orders.cancel", "RowAction", 50, true, false, true),
                    new ModuleManifestAction("RECORD_DEPOT_RESPONSE", "Record the Depot's Answer", "commercial.pre-orders.record-depot-response", "RowAction", 60, false, false, true),
                    new ModuleManifestAction("RETRY_TRANSMISSION", "Retry a Failed Transmission", "commercial.pre-orders.retry-transmission", "RowAction", 70, false, false, true),
                    new ModuleManifestAction("EXPORT", "Export Pre-Orders", "commercial.pre-orders.export", "Toolbar", 80, false, true, false)
                ]),
                new ModuleManifestPage("PREORDERSETTINGS", "Pre-Order Settings", "/Commercial/PreOrderSettings", "commercial.pre-order-settings.read", null, true, "Form", 74,
                [
                    new ModuleManifestAction("UPDATE", "Change Pre-Order Settings", "commercial.pre-order-settings.update", "Toolbar", 10, false, true, false)
                ]),
                // WP-VW-W6 (W6-WEB-b, MOD-0156 §9 / §14) — screen D, ONE menu item (Nav.Page.COMMERCIALPRICING) with five tabs:
                // price lists · MF / discount rules · rule trial · change history · FX rates. The page opens with the price
                // lists' read key; every other screen-D key is an action of it (the tabs a caller may open follow the keys).
                // fx-rates.import has no screen yet and stays API-only below. DEFINITION ONLY — the role grant is W6-CFG.
                new ModuleManifestPage("COMMERCIALPRICING", "Price Lists and Rules", "/Commercial/Pricing", "commercial.price-lists.read", null, true, "List", 75,
                [
                    new ModuleManifestAction("LISTS_CREATE", "Create Price List Drafts", "commercial.price-lists.create", "Toolbar", 10, false, true, false),
                    new ModuleManifestAction("LISTS_UPDATE", "Edit Price List Drafts", "commercial.price-lists.update", "RowAction", 20, false, false, true),
                    new ModuleManifestAction("LISTS_IMPORT", "Import Price Lists", "commercial.price-lists.import", "Toolbar", 30, false, true, false),
                    new ModuleManifestAction("LISTS_SUBMIT", "Submit Price Lists for Publication", "commercial.price-lists.submit", "RowAction", 40, false, false, true),
                    new ModuleManifestAction("LISTS_PUBLISH", "Publish or Return Price Lists (Four Eyes)", "commercial.price-lists.publish", "RowAction", 50, true, false, true),
                    new ModuleManifestAction("LISTS_EXPORT", "Export Price Lists", "commercial.price-lists.export", "Toolbar", 60, false, true, false),
                    new ModuleManifestAction("RULES_READ", "Read Pricing Rules and Try Them", "commercial.pricing-rules.read", "Toolbar", 70, false, true, false),
                    new ModuleManifestAction("RULES_CREATE", "Create Pricing Rule Drafts", "commercial.pricing-rules.create", "Toolbar", 80, false, true, false),
                    new ModuleManifestAction("RULES_UPDATE", "Revise or Retire Pricing Rules (Drafts)", "commercial.pricing-rules.update", "RowAction", 90, false, false, true),
                    new ModuleManifestAction("RULES_SUBMIT", "Submit Pricing Rules for Approval", "commercial.pricing-rules.submit", "RowAction", 100, false, false, true),
                    new ModuleManifestAction("RULES_PUBLISH", "Approve or Return Pricing Rules (Four Eyes)", "commercial.pricing-rules.publish", "RowAction", 110, true, false, true),
                    new ModuleManifestAction("FX_READ", "Read FX Rates", "commercial.fx-rates.read", "Toolbar", 120, false, true, false),
                    new ModuleManifestAction("FX_CREATE", "Enter FX Rates", "commercial.fx-rates.create", "Toolbar", 130, false, true, false),
                    new ModuleManifestAction("FX_UPDATE", "Correct FX Rates", "commercial.fx-rates.update", "RowAction", 140, false, false, true)
                ])
            ],
            // WP-VW-W5 PLT-NOTIFY (K-N3, K-N4) — the visit report e-mails, sent by MOD-0155 through the internal event dispatch
            // (POST api/internal/notifications/events/dispatch, sourceModule MOD-0155 — InternalEventDispatchService lists it as
            // speaking for this manifest). Email only; the templates are platform defaults in all seven tenant languages
            // (NotificationTemplateSeed, 06 mockup). The variables are the package's contract annex (W5-BE, 2026-10-19), named as
            // CRM sends them. No variable carries a patient's identity — there is none to carry.
            NotificationEvents:
            [
                VisitReportEvent(VisitReportSubmittedEvent, "NotificationEvent_CrmVisitReportSubmitted", "Visit report submitted",
                    "Sent to the representative's line manager when a visit report is submitted. An amendment sends nothing.",
                    "Info", ["products", "note", "adverseEvent", "offLabelRequest", "followUpDate"]),
                VisitReportEvent(VisitReportAdverseEventEvent, "NotificationEvent_CrmVisitReportAdverseEvent", "Adverse event reported in a visit",
                    "Sent to pharmacovigilance (line manager in copy) when a visit report records an adverse event: 24-hour rule.",
                    "Critical", ["products", "adverseEventNote"]),
                VisitReportEvent(VisitReportOffLabelRequestEvent, "NotificationEvent_CrmVisitReportOffLabelRequest", "Off-label information request",
                    "Sent to the medical science liaison (line manager in copy) when a doctor asked for off-label information.",
                    "Warning", ["products"]),
                VisitReportEvent(VisitReportOverdueEvent, "NotificationEvent_CrmVisitReportOverdue", "Visit report overdue",
                    "Sent to the representative's line manager when a visit's report was not entered within its deadline.",
                    "Warning", [], requiredExtra: ["deadline"]),
                // WP-VW-W6 W6-BE-c1 — the MOD-0168 pre-order e-mails (MOD-0168 §4.6), sent by CRM through the internal event
                // dispatch with sourceModule CRM. No target page and no page permission: the depot and the pharmacy are outside
                // recipients, and the internal links are CRM's own variables (the W6-WEB-a pages /Commercial/PreOrders/…).
                PreOrderEvent(PreOrderApprovalRequestedEvent, "NotificationEvent_CommercialPreOrderApprovalRequested", "Pre-order approval requested",
                    "Sent to the approver(s) when a submitted pre-order needs approval: the one-time, signed-in approval link.",
                    "Warning", ["approvalUrl"], ["expiresAt"]),
                PreOrderEvent(PreOrderAutoApprovedEvent, "NotificationEvent_CommercialPreOrderAutoApproved", "Pre-order approved automatically",
                    "Sent to the representative (line manager in copy) when a pre-order within every limit is approved by the tenant setting.",
                    "Info", [], []),
                PreOrderEvent(PreOrderChangesRequestedEvent, "NotificationEvent_CommercialPreOrderChangesRequested", "Pre-order changes requested",
                    "Sent to the representative when the approver sends the pre-order back to the draft.",
                    "Warning", ["reason"], []),
                PreOrderEvent(PreOrderRejectedEvent, "NotificationEvent_CommercialPreOrderRejected", "Pre-order rejected",
                    "Sent to the representative when the approver rejects the pre-order.",
                    "Warning", ["reason"], []),
                PreOrderEvent(PreOrderTransmittedDepotEvent, "NotificationEvent_CommercialPreOrderTransmittedDepot", "Pre-order sent to the depot",
                    "Sent to the depot when an approved pre-order is transmitted (the depot copy is attached).",
                    "Info", [], ["note"]),
                PreOrderEvent(PreOrderPharmacyCopyEvent, "NotificationEvent_CommercialPreOrderPharmacyCopy", "Pre-order copy to the pharmacy",
                    "Sent to the pharmacy when its pre-order is transmitted to the depot (the pharmacy copy is attached).",
                    "Info", [], []),
                PreOrderEvent(PreOrderCancelledEvent, "NotificationEvent_CommercialPreOrderCancelled", "Pre-order cancelled",
                    "Sent to the representative and the line manager when a pre-order is cancelled, and to the depot and the pharmacy only when it had been transmitted.",
                    "Warning", ["reason"], [])
            ]);

    // WP-VW-W5 PLT-NOTIFY — the four visit report events (K-N4). Template key = event code. No hyphen in a code: the
    // notification catalogue accepts lowercase dotted segments of letters and digits only (NotificationParsing), so the
    // package's crm.visit-report.* names are written crm.visitreport.* (user decision 2026-10-19).
    public const string VisitReportSubmittedEvent = "crm.visitreport.submitted";
    public const string VisitReportAdverseEventEvent = "crm.visitreport.adverseevent";
    public const string VisitReportOffLabelRequestEvent = "crm.visitreport.offlabelrequest";
    public const string VisitReportOverdueEvent = "crm.visitreport.overdue";

    /// <summary>What every visit report e-mail must carry (contract annex): the representative, the visit date
    /// (yyyy-MM-dd) and the link to the report — CRM always has them. A required variable that arrives empty is refused by
    /// the dispatch adapter, so a value CRM may leave empty is never required.</summary>
    public static readonly IReadOnlyList<string> VisitReportRequiredVariables = ["repName", "visitDate", "reportUrl"];

    /// <summary>Shown when CRM has them (an empty one hides its row): the doctor and the institution — empty when the visit
    /// has no contact or account.</summary>
    public static readonly IReadOnlyList<string> VisitReportOptionalVariables = ["doctorName", "institutionName"];

    // WP-VW-W6 W6-BE-c1 — the seven pre-order events (MOD-0168 §4.6). The package wrote them commercial.pre-order.*; the
    // catalogue accepts no hyphen, so they are written without one (the W5 lesson). CRM pins the same seven strings.
    public const string PreOrderApprovalRequestedEvent = "commercial.preorder.approvalrequested";
    public const string PreOrderAutoApprovedEvent = "commercial.preorder.autoapproved";
    public const string PreOrderChangesRequestedEvent = "commercial.preorder.changesrequested";
    public const string PreOrderRejectedEvent = "commercial.preorder.rejected";
    public const string PreOrderTransmittedDepotEvent = "commercial.preorder.transmitteddepot";
    public const string PreOrderPharmacyCopyEvent = "commercial.preorder.pharmacycopy";
    public const string PreOrderCancelledEvent = "commercial.preorder.cancelled";

    public static readonly IReadOnlyList<string> PreOrderEvents =
    [
        PreOrderApprovalRequestedEvent, PreOrderAutoApprovedEvent, PreOrderChangesRequestedEvent, PreOrderRejectedEvent,
        PreOrderTransmittedDepotEvent, PreOrderPharmacyCopyEvent, PreOrderCancelledEvent
    ];

    /// <summary>What every pre-order e-mail carries (CRM always has them): the order number and the pharmacy.</summary>
    public static readonly IReadOnlyList<string> PreOrderRequiredVariables = ["orderCode", "pharmacyName"];

    /// <summary>Shown when CRM has them (an empty one hides its row; an empty orderUrl hides the button — external mails).</summary>
    public static readonly IReadOnlyList<string> PreOrderOptionalVariables =
        ["repName", "depotName", "deliveryDate", "lineCount", "totalText", "orderUrl", "sellerName"];

    private static ModuleManifestNotificationEvent PreOrderEvent(
        string eventCode, string displayNameKey, string fallbackDisplayName, string description, string severity,
        IReadOnlyList<string> requiredExtra, IReadOnlyList<string> optionalExtra) =>
        new(
            EventCode: eventCode,
            Channel: "Email",
            DefaultTemplateKey: eventCode,
            DisplayNameKey: displayNameKey,
            FallbackDisplayName: fallbackDisplayName,
            Description: description,
            RequiredVariables: PreOrderRequiredVariables.Concat(requiredExtra)
                .Select(name => new ModuleManifestNotificationVariable(name))
                .ToList(),
            OptionalVariables: PreOrderOptionalVariables.Concat(optionalExtra)
                .Select(name => new ModuleManifestNotificationVariable(name, IsRequired: false))
                .ToList(),
            TargetPageCode: null,
            CanTenantOverride: true,
            UsageType: "SystemEvent",
            SeverityDefault: severity,
            LinkPolicy: "None",
            Status: "Active");

    private static ModuleManifestNotificationEvent VisitReportEvent(
        string eventCode, string displayNameKey, string fallbackDisplayName, string description, string severity,
        IReadOnlyList<string> optionalExtra, IReadOnlyList<string>? requiredExtra = null) =>
        new(
            EventCode: eventCode,
            Channel: "Email",
            DefaultTemplateKey: eventCode,
            DisplayNameKey: displayNameKey,
            FallbackDisplayName: fallbackDisplayName,
            Description: description,
            RequiredVariables: VisitReportRequiredVariables.Concat(requiredExtra ?? [])
                .Select(name => new ModuleManifestNotificationVariable(name))
                .ToList(),
            OptionalVariables: VisitReportOptionalVariables.Concat(optionalExtra)
                .Select(name => new ModuleManifestNotificationVariable(name, IsRequired: false))
                .ToList(),
            TargetPageCode: "VISIT_WORKSPACE",
            RequiredPermissionKey: VisitReportRead,
            CanTenantOverride: true,
            UsageType: "SystemEvent",
            SeverityDefault: severity,
            LinkPolicy: "TargetPage",
            Status: "Active");
}
