---
id: MOD-0280-FU01
name: Time Entry & Weekly Timesheet
parent: MOD-0280
parent_name: Time, Attendance & Leave Management
domain: human-capital-management
service: Diten.Platform
service_deviation: "HCM domain-config.md:58 names Diten.HcmService; ADR-004 places this slice in Diten.Platform with an extraction path (§2.4)"
adr: docs/records/decisions/2026-09/ADR-004-time-entry-mod-0280-fu01-lives-in-platform.md
shell: tenant
golden_reference: slim            # the one CRUD surface (work categories, 5 fields); the weekly grid is not a DataTable (§11)
screens:
  - module: Categories
    data_mode: client
    data_mode_max_rows: 50
  - module: Approvals
    data_mode: server
entity_base: TenantScopedEntity   # Platform's live tenant-owned base (TaskItem, Meeting); module-pack-standard's "BaseEntity" is the older name
status: ready-for-dev
status_changed: "draft -> ready-for-dev on 2026-09-29 (Control Tower resolved every §25 question and §26 conflict; none left blocking — see §26)"
decided_by: "Control Tower on the owner's delegation, 2026-09-29 (D1–D13 + resolutions R1–R11 + answers A1–A10); Time Entry SoR = MOD-0280 confirmed by the owner 2026-09-17 (DEC-002); T4a team totals: the owner's answers 2026-11-11 (§21.4, TT-1…TT-5); TT-6 decided by EES on the owner's delegation 2026-11-11; January 2027 scope: J-1…J-7 and the 8-hour day decided by the owner 2026-12-25 (§21.5); company time zone in the time settings: the owner 2026-12-25 (§21.6); no suggestion for a meeting longer than 16 hours: the owner 2026-12-26 (§21.7)"
owner: ali.tufanoglu
branch: feature/hr/mod-0280-fu01-time-entry-weekly-timesheet   # 'hr' short code: MOD-0251 precedent; not yet in AGENTS.md §9
started: 2026-09-29
target: TBD
form_field_count: 5
---

# MOD-0280-FU01 — Time Entry & Weekly Timesheet

> **Product name: "Zaman Çizelgem" / "My Timesheet".** `MOD-0280 Time, Attendance & Leave Management` is the
> Blueprint 8.1 canonical parent; this pack is its first child, `MOD-0280-FU01`. The runtime literals are the module
> code `time-entry`, the permission namespace `time-entry.*` and the collection prefix `time_entry_`. "Zaman Çizelgem"
> is a display name only and never appears in an identifier.

> **Authority.** `status: ready-for-dev` (2026-09-29). Code starts slice by slice (§23), each slice with its own WP;
> CT prerequisites listed per slice must be done first. The decisions (§21) were made by Control Tower on the owner's
> delegation; the placement is recorded in
> [ADR-004](../../../../docs/records/decisions/2026-09/ADR-004-time-entry-mod-0280-fu01-lives-in-platform.md).
> Every repo-rule conflict found while writing the pack is listed in §26 with the CT resolution next to it.
>
> **2026-11-11 addition — T4a team totals (DL-6, §5.4).** Written after the owner approved a one-page business
> process and answered its four questions (§21.4, TT-1…TT-4); TT-5 was answered by the owner later the same day and
> TT-6 decided by EES on the owner's delegation. DL-6 is a new slice of an approved pack: its code waits for this
> version's independent review and its own approval row (CT-APR-01/02). DL-1…DL-5 are unchanged.
>
> **2026-12-25 addition — January 2027 scope (DL-8, DL-9, DL-10; §5.5).** Ten small slices (K0–K9) that make the
> delivered timesheet safe to use from 2027-01-10. They bring no new collection, endpoint, permission key, gateway
> route or plan capability. Their code waits for this version's independent review and its own approval row
> (CT-APR-01/02). DL-1…DL-5 stay as delivered; the text of DL-6 is unchanged. Sentences that rest on an owner decision
> carry a mark **J-1…J-7**; the owner made these decisions on 2026-12-25 (§21.5). They are not the approval of this pack.
>
> **2026-12-26 addition — small corrections (DL-12, DL-13, DL-14; §5.7).** Three small slices found while DL-11 was built, one
> criterion for DL-8 (K0-11), two sentences for DL-10 (K5-3), the audited-events table (§14.2) and one written confirmation that is still
> open (§25, S-1). No new collection, endpoint, permission key, gateway route or `ocelot.json` line. Their code waits for this version's
> review and its own approval row.

> **Identity gate (DCP-002) — passed 2026-09-29, re-run after the registry rows were written:**
> `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0280 --name "Time, Attendance & Leave Management"` → `OK` (exit 0)
> `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0280-FU01 --name "Time Entry & Weekly Timesheet" --parent MOD-0280` → `OK` (exit 0)
>
> **Why an FU and not the parent ID.** MOD-0280's Blueprint scope is time entry **and** attendance, schedules/rosters,
> absence and leave balances (`Blueprint_Data` MOD-0280: SoR "Time Entry; Attendance; Schedule; Leave Balance"; soft
> pages "Time Entry; Attendance Calendar; Leave Request; Absence Record; Schedule / Roster"). This slice owns only
> the first of those. Taking the parent ID for a partial slice would make every later HR slice a rename; the
> MOD-0262 / MOD-0262-FU01 and MOD-0117 / MOD-0117-FU01 precedents reserve the parent and give the first slice an FU.

---

## 1. Module Summary

MOD-0280-FU01 is the system of record for **how a person's working time was spent**: per local day, how many
minutes went to which task or to which non-task work category, where the number came from (timer, typed, meeting,
calendar plan), and whether the person's line manager approved the week. It is the "Time Entry" object of the
Blueprint MOD-0280 row and the store DEC-002 names (confirmed by the owner 2026-09-17).

What it is **not**, stated on the screen and in this pack:

> **Effort allocation, not a statutory working-time record.** It does not replace a Swiss entity's ArGV 1 Art. 73
> working-time record, a Turkish entity's attendance record, a clock terminal, payroll time or leave. (§22)

Three things close today's gap (`docs/reference/modules/tenant/workcenter/workcenter-reporting-and-time-decisions.md`
§6, corrected 2026-09-29):

1. `TaskItem.SpentHours` has **no writer**: `CreateTaskItemHandler.cs:320` sets `0m`, the edit path skips it
   (`TaskItemWriteHandlers.cs:162`), the form field is `readonly disabled` (`Views/Tasks/_Form.cshtml:309`).
   After this slice a task's spent time is the **sum of approved entries**, read from this module (D7).
2. The Task Center timer is a **showcase**: `foldTimer` (`wwwroot/assets/js/WorkCenterNext/app.js:694`) adds browser
   time to an in-memory field and never reaches a server. The resx admits it (`WorkCenterNextIndex.en.resx:612`
   "timer started (mock)", `:941` "Elapsed time is not recorded"). This slice replaces it with a server-side timer
   whose output is a **draft** (D2, D3, Z-2).
3. There is no weekly sheet, no approval, no non-task time. This slice adds the weekly grid, MOD-0023 line-manager
   approval and a tenant category catalogue (D5, D6, D10).

Target user: every tenant user entitled to the module records time by hand; the **timer** exists only where a tenant
admin switched it on for the person's legal entity (default off everywhere — D12). The line manager approves. No one
else sees a person's time unless explicitly granted (D11).

---

## 2. Ownership and Boundaries

### 2.1 MOD-0280-FU01 owns

- Timer segments (raw working data; start/stop instants cleared at approval — D4), one running timer per person (D2).
- Time entries: local date + duration + task **or** category + source (D4).
- Timesheet weeks and their revisions: draft → submitted → approved, withdraw and reject back to draft, correction
  as a new revision, time-admin reopen of old weeks (D5).
- The approver resolution stored at submit (D6) and the link to the MOD-0023 workflow instance.
- Approved task totals, keyed by task id — the single source of a task's spent time (D7).
- Meeting time suggestions (D8); plan fill-in is computed, never stored (D9).
- The tenant work-category catalogue (D10) and module settings, including the per-legal-entity timer switch (D12).

### 2.2 Does NOT own (consume, never re-implement)

| Concern | Owner | How it is reached |
|---|---|---|
| Task lifecycle, holder, plan block | **MOD-0024** | `ITaskTransitionObserver` (one call at the choke point) + `ITimeEntryTaskGateway` (read port) — never a join on `task_items` |
| Approval decision | **MOD-0023** | `StartWorkflowInstanceCommand` with `CandidatePrincipalIds`; the decision is read back, never made locally. T1 adds one per-definition option to MOD-0023 (reason required on reject — R5) |
| Meeting, attendee response, minutes attendance | **MOD-0357** (Blueprint name: Management Review & Cadence; product name: Meetings / Toplantılar) | `ITimeEntryMeetingGateway` (read port over the meetings repositories); no file in `Features/Meetings` edited |
| Person, seat, position, reports-to, legal entity of a unit | **MOD-0288** | `ITimeEntryOrgGateway` over `ITaskSeatDirectory` / `IPositionRepository` / `IOrganizationUnitRepository` |
| Working days, holidays, working window, time zone | **MOD-0362 Working Calendar & Public Holidays** (former ids: §26 C-4) + `IWorkingHoursProvider` | read; T1 adds a daily target and the half-day fix to the provider (D13) |
| Audit, notifications, scheduler, permissions | FG-005 audit · MOD-0027 · Hangfire seam · MOD-0018 | existing seams, unchanged |
| Leave, absence, attendance, schedules/rosters, overtime, payroll time | later MOD-0280 FUs / MOD-0279 | **out of scope** (§20) |

### 2.3 Not to be confused with

- **DitenHumanCapitalService "Time, Attendance & Leave"** (`/HumanCapital/TimeAttendanceLeave`,
  `hcm.time-attendance-leave.*`, `TimeAttendanceLeaveGuard.cs:11-15`) is a **readiness-record** module
  (`TimeAttendanceLeaveReadinessState`), not a time store. It is untouched by this pack. Its page name is almost the
  Blueprint name of MOD-0280, so the T2 nav labels must be distinct ("My Timesheet", "Timesheet Approvals").
- **PPM "Project Effort Log"** (`portfolio-delivery/domain-config.md:53`, ASSUMPTION-1, DCP-003 B2) — see §24.

### 2.4 The placement deviation and its extraction path (D1, ADR-004)

This slice runs **inside `Diten.Platform`** although `human-capital-management/domain-config.md:58` names
`Diten.HcmService` as the HCM backend. The decision, its reasons and its revisit triggers are in ADR-004. The
deviation is only acceptable because the slice is built so that moving it later is a **data move, not a rewrite**:

- Its own collections, prefix `time_entry_` — never a shared collection.
- Its own permission namespace `time-entry.*` — not `platform.*` (so extraction needs no key rename, PKS-001 §2) and
  not HumanCapitalService's `hcm.time-attendance-leave.*`.
- Its own module code `time-entry` and its own `IModuleManifestProvider`.
- Every record carries **TenantId**. **Person records** (`TimerSegment`, `TimeEntry`, `TimesheetWeek`,
  `TimeSuggestion`) also carry **UserId**. **Tenant records** (`WorkCategory`, `TimeEntrySettings`,
  `LegalEntityTimeSetting`, `TaskTimeTotal`, `TimeEntryNotificationMark`) carry no `UserId` as owner. No Employee id (HcmService's `Employee` has `PersonId` but no
  `UserId` — `Employee.cs:7`).
- Tasks, meetings and the org chart are reached **only through the ports in §3.3**. A source-scanning guard (§17
  T-01) fails the build if anything under `Features/TimeEntry/` outside `Adapters/` references a MOD-0024/MOD-0357/
  MOD-0288 repository or collection.
- The two points where other modules call this one (`ITaskTransitionObserver`, `ITaskSpentTimeSource`) are
  interfaces in `Application/Contracts`; in a later service they become an outbox event and an HTTP read.
- Extraction unit = `time_entry_*` collections + `time-entry.*` keys + `Features/TimeEntry/**` + the two contract
  interfaces + the gateway prefix. Revisit triggers (ADR-004): MOD-0251 live and linked to users, or the MOD-0280
  leave/attendance slices start.

---

## 3. Owned Objects

### 3.1 Runtime entities (all `TenantScopedEntity`, Mongo, soft delete, tenant-first indexes)

| Entity | Collection | Purpose |
|---|---|---|
| `TimerSegment` | `time_entry_timer_segments` | One run of the timer: start/stop instant (cleared at approval), duration, task or category, why it started/stopped. Never crosses local midnight |
| `TimeEntry` | `time_entry_entries` | One row per (week revision, local date, task-or-category, source): minutes |
| `TimesheetWeek` | `time_entry_timesheet_weeks` | One row per (person, ISO week, revision): status, approver resolution, workflow link, correction chain, reopen |
| `TaskTimeTotal` | `time_entry_task_totals` | Approved minutes per task — single writer = the approval finalizer (D7) |
| `TimeSuggestion` | `time_entry_suggestions` | Meeting suggestion per (meeting, person) (D8). Plan fill-in is not stored (D9) |
| `WorkCategory` | `time_entry_work_categories` | Tenant catalogue of non-task work (D10) |
| `TimeEntrySettings` | `time_entry_settings` | One per tenant: time-admin pool position (D6 fallback) |
| `LegalEntityTimeSetting` | `time_entry_legal_entity_settings` | One per (tenant, legal entity): timer switch, default off, who changed it and why (D12); the company's time zone and who changed it (§5.6) |

### 3.2 CQRS (Golden Reference convention; one Feature folder, `Features/TimeEntry/`)

Commands (timer): `StartTimer`, `StopTimer`, `UndoTimerSwitch`, `CloseTimersAtLocalMidnight` (system),
`ReconcileOrphanTimer` (system).
Commands (sheet): `SaveTimeEntries` (bulk upsert of one week's draft rows), `AcceptTimeSuggestion`,
`DismissTimeSuggestion`, `SubmitTimesheetWeek`, `WithdrawTimesheetWeek`, `RequestTimesheetCorrection`,
`DiscardCorrectionDraft`, `ReopenTimesheetWeek` (time admin), `FinalizeTimesheetDecision` (system — the approval
finalizer, D7; also clears the approved week's segment instants, D4).
Commands (admin): `CreateWorkCategory`, `UpdateWorkCategory`, `ActivateWorkCategory`, `DeactivateWorkCategory`,
`InstallRecommendedWorkCategories`, `UpdateTimeEntrySettings`, `SetLegalEntityTimerSwitch`, `SetLegalEntityTimeZone` (§5.6).
Queries: `GetMyTimer`, `GetMyTimesheetWeek` (grid: days, targets, holidays, entries, suggestions, flags),
`GetPlanFillIn` (ghost values, writes nothing), `GetApprovalList`, `GetApprovalWeek` (read-only),
`GetWorkCategoryList`, `GetWorkCategoryById`, `GetTimeEntrySettings`, `GetTimeEntryTaskOptions` (the "+ Task row" picker, at most 50).
Query (T4a, §5.4): `GetTeamTotals` — read-only; it writes nothing of its own (the pull finalizer it calls first is the
existing D7 path).

Nothing in this module is hard-deleted: entries of a submitted/approved revision cannot be removed, categories are
deactivated, segments are minimised (D4, D10).

### 3.3 Ports, providers, services

| Object | Where | Purpose |
|---|---|---|
| `ITaskTransitionObserver` | `Application/Contracts` | Called once by `TaskRepositories.RecordIfMovedAsync` after the transition row is written; receives tenant, task id, **transition id**, kind, from/to lifecycle, actor, previous/current holder, occurred-at. Never throws into the caller |
| `ITaskSpentTimeSource` | `Application/Contracts` | Batch read of approved (and, separately, submitted) minutes per task id — what MOD-0024's read sites call instead of `TaskItem.SpentHours` (D7) |
| `ITimeEntryTaskGateway` | `Features/TimeEntry` (port) + `Adapters/` (v1 impl over MOD-0024 read repositories) | Task facts: lifecycle, holder, title, type, plan block, latest invalidating transition. **K3 (§5.5) adds one read:** tasks assigned to the person and completed inside the edit window, each passed through the same read rule. **T4a adds one method** (§5.4): `TaskTypesAsync(taskIds)` — task id → task type id, code and name only (never the title) |
| `ITimeEntryMeetingGateway` | same pattern | Accepted meetings of a person in a date range + current minutes attendance |
| `ITimeEntryOrgGateway` | same pattern | Primary seat → position → `ReportsToPositionId` chain → holders; legal entity of the primary seat. **T4a adds one method** (§5.4): `TeamMembersAsync(userId)` — the user ids whose primary seat is the caller's primary seat or any position below it |
| `TimesheetApprovalService` | `Features/TimeEntry/Services` | Ensures the timesheet approval definition (same `EnsureTemplateAsync` pattern as `TaskApprovalService`) **with "comment required on reject" on**; starts the instance, idempotency key `timesheet-week:{tenant}:{weekId}:{revision}:{submission}` (a revision can be submitted, withdrawn and submitted again; the submission number is claimed on the week first, any instance left from the previous attempt is retired, then the new one starts); cancels it on withdraw through MOD-0023's own cancel command |
| `TimesheetApprovalSourceResolver : IApprovalSourceResolver` | `Features/TimeEntry/Providers` | Gives MOD-0023's Task Center card a title ("Timesheet · 2026-W40 · {person}"), the flagged-day marker and a deep link; object type `timesheet-week` |
| `TimeEntryManifestProvider : IModuleManifestProvider` | `Features/TimeEntry/SelfRegistration` | Module code `time-entry` (catalog module, `IsBaseline: false`, entitlement-gated), pages, actions, permissions, notification events (§14) |
| Jobs | `Features/TimeEntry/BackgroundJobs` | `Diten.Platform.MOD-0280.TimerMidnightCloseJob`, `Diten.Platform.MOD-0280.TimesheetDecisionSweepJob` (T1); `Diten.Platform.MOD-0280.TimesheetReminderJob` (T3). Each behind `BackgroundJobs:RegisterStandardJobs` + its own `EnabledJobs[...]` flag; **correctness never depends on a job** (read-time paths, D3/D7) |

### 3.4 API (`api/v1/time-entry`)

`GET /timer` · `POST /timer/start` · `POST /timer/stop` · `POST /timer/undo-switch` ·
`GET /weeks/{weekKey}` · `PUT /weeks/{weekKey}/entries` · `GET /weeks/{weekKey}/plan-fill-in` ·
`POST /weeks/{weekKey}/suggestions/{id}/accept` · `POST /weeks/{weekKey}/suggestions/{id}/dismiss` ·
`POST /weeks/{weekKey}/submit` · `POST /weeks/{weekKey}/withdraw` · `POST /weeks/{weekKey}/corrections` ·
`DELETE /weeks/{weekKey}/corrections/draft` · `GET /task-options` (`time-entry.timesheets.update`) ·
`GET /approvals` · `GET /approvals/{weekId}` ·
`POST /admin/weeks/reopen` (body: `UserId`, `WeekKey`, `ExpectedVersion`, `Reason` — a week never saved has no id yet) ·
`GET /categories` (active only) · `GET /categories/manage` (active and retired, `time-entry.categories.manage`) · `GET /categories/{id}` · `POST /categories` · `PUT /categories/{id}` ·
`POST /categories/{id}/activate` · `POST /categories/{id}/deactivate` · `POST /categories/install-recommended` ·
`GET /settings` · `PUT /settings` · `GET /settings/legal-entities` · `PUT /settings/legal-entities/{legalEntityId}` · `PUT /settings/legal-entities/{legalEntityId}/time-zone` (§5.6) ·
`GET /team-totals` (T4a, §5.4).

`weekKey` = ISO 8601 week, e.g. `2026-W40`. Approve/reject are **MOD-0023's own** actions
(`platform.workflow.tasks.approve` / `.reject`), reachable from the Task Center approval card and from the T2
approvals page; this module never exposes its own approve endpoint. `api/v1/time-entry` did not exist in the repo when
this was written (2026-09-29), so there was no legacy collision; since T1 it is this module's
`API/Controllers/TimeEntryController.cs`, routed by the §15 gateway pair.

---

## 4. Entity Fields

Business revision fields are named `RevisionNumber`, never `Version` — `Version` is the concurrency field
(module-pack-standard §14, entity-base-template).

### 4.1 `TimerSegment`

| Field | Type | Req. | Rule |
|---|---|---|---|
| `UserId` | Guid | Yes | the person; server-set from the caller or from the transition's holder |
| `TaskItemId` | Guid? | XOR | exactly one of `TaskItemId` / `CategoryCode` |
| `CategoryCode` | string? | XOR | active `WorkCategory.Code` |
| `IsRunning` | bool | System | partial unique index `{TenantId, UserId}` where `IsRunning == true && IsDeleted == false` — one running timer per person (D2) |
| `StartedAtUtc` | DateTimeOffset? | Until approval | server clock only; **cleared** when the week is approved (D4) |
| `StoppedAtUtc` | DateTimeOffset? | Until approval | null while running; **cleared** when the week is approved (D4) |
| `DurationSeconds` | int | System | written at stop; kept after minimisation |
| `LocalDate` | DateOnly | Yes | `WorkingHoursResult.LocalDateOf(StartedAtUtc)` — the person's time zone: their company's, else the tenant's (R3) |
| `TimeZoneId` | string | Yes | the zone the provider returned at start; never rewritten, also when the company's zone or the person's company changes |
| `WeekKey` | string | Yes | ISO week of `LocalDate` |
| `StartSource` | enum | Yes | `TaskStarted \| TaskResumed \| TimerControl \| UndoSwitch` |
| `StartTransitionId` | Guid? | No | `TaskTransition.Id` when started by the hook — unique sparse index `{TenantId, StartTransitionId}` (idempotency, D2) |
| `StopReason` | enum? | No | `TimerControl \| Switch \| TaskTransition \| LocalMidnight \| Reconcile \| SwitchedOff` |
| `StopTransitionId` | Guid? | No | transition that stopped it (idempotency) |
| `OutsideWorkingMinutes` | int | System | minutes outside the day's working window(s), computed at stop (D3); kept after minimisation |
| `MinimisedAtUtc` | DateTimeOffset? | System | set by the finalizer when the instants are cleared (audited update, not a delete) |

### 4.2 `TimeEntry`

| Field | Type | Req. | Rule |
|---|---|---|---|
| `TimesheetWeekId` | Guid | Yes | the revision this row belongs to |
| `UserId` | Guid | Yes | = week's `UserId` |
| `LocalDate` | DateOnly | Yes | inside the week; not after the person's local today (D5) |
| `DurationMinutes` | int | Yes | multiple of 15, 15…960 (> 960 refused as implausible — A3) |
| `TaskItemId` / `CategoryCode` | Guid? / string? | XOR | exactly one |
| `Source` | enum | Yes | `Timer \| Manual \| Meeting \| Plan` (D4, D8, D9) |
| `SourceRef` | string? | No | meeting id for `Meeting`; null otherwise (timer rows relate to segments by user + date + target) |
| `EditedFromTimer` | bool | System | true when the person changed a timer-derived duration |
| `OutsideWorkingMinutes` | int | System | carried from the segments (D3) |
| `Note` | string? | No | trim, max 500 |
| `MinutesConflict` | bool | Read-time | minutes say Absent/Excused for an accepted meeting row — shown to the person only (D8) |

Unique index `{TenantId, TimesheetWeekId, LocalDate, TaskItemId, CategoryCode, Source}`.

### 4.3 `TimesheetWeek`

| Field | Type | Req. | Rule |
|---|---|---|---|
| `UserId` | Guid | Yes | |
| `WeekKey` | string | Yes | ISO week, Monday start |
| `WeekStartDate` | DateOnly | Yes | the Monday |
| `TimeZoneId` | string | Yes | captured at first write; never rewritten; a new correction revision takes the zone valid then |
| `RevisionNumber` | int | Yes | 1…n; unique `{TenantId, UserId, WeekKey, RevisionNumber}` |
| `Status` | enum | Yes | `Draft \| Submitted \| Approved \| Superseded` (withdraw and reject return to `Draft` — D5) |
| `InForce` | bool | System | exactly one approved revision in force per `{TenantId, UserId, WeekKey}` (partial unique index) |
| `CorrectionOfRevision` | int? | No | set on a correction revision |
| `CorrectionReason` | string? | Cond. | required when `CorrectionOfRevision` is set; trim, max 1000 |
| `LegalEntityId` | Guid? | System | snapshot of the primary seat's legal entity at submit — lets retention become per-entity later (§20) |
| `ApproverCandidateUserIds` | List\<Guid\> | System | resolved at submit (D6); never contains `UserId` |
| `ApproverResolution` | enum | System | `LineManager \| ManagerChain \| TimeAdminPool` |
| `WorkflowInstanceId` | Guid? | System | MOD-0023 instance (cleared reference kept in audit on withdraw) |
| `FlaggedDates` | List\<DateOnly\> | System | days whose total exceeds 660 minutes (A3) — shown to the approver |
| `SubmittedAtUtc` / `SubmittedByUserId` | | System | |
| `WithdrawnAtUtc` | DateTimeOffset? | System | last withdrawal (A6) |
| `ApprovedAtUtc` / `ApprovedByUserId` | | System | copied from MOD-0023's transition log by the finalizer |
| `LastRejectedAtUtc` / `LastRejectedByUserId` / `LastRejectionReason` | | System | from MOD-0023; the reason is mandatory there (R5) and shown to the person |
| `ReopenedAtUtc` / `ReopenedByUserId` / `ReopenReason` | | System | time-admin reopen of a week older than the edit window (A9); the week stays editable until submitted |
| `TotalMinutes` | int | System | cached at submit |

### 4.4 `TaskTimeTotal`

`TaskItemId` (unique per tenant), `ApprovedMinutes` (int), `RecomputedAtUtc`, `LastFinalizedWeekId`.
Recomputed from the in-force approved revisions' entries for that task — a recomputation, not an increment, so a
replayed finalization writes the same number.

### 4.5 `TimeSuggestion`

`UserId`, `MeetingId`, `LocalDate`, `ProposedMinutes` (scheduled duration, rounded to 15; none for a meeting longer than 16 hours, D8-L §5.7), `State`
(`Open \| Accepted \| Dismissed`), `AcceptedEntryId?`. Unique `{TenantId, MeetingId, UserId}`. Created lazily when the
person's week is read and an accepted meeting of theirs has ended. "Confirmed by minutes", "withdrawn" and
"conflict" are **derived at read time** from the current minutes attendance, never stored (D8).

### 4.6 `WorkCategory` (the Slim form — 5 user fields)

| Field | Type | Req. | Rule |
|---|---|---|---|
| `Code` | string | Yes | `^[A-Z][A-Z0-9_]{1,31}$`, tenant-unique, **immutable** after create |
| `LabelText` | string? | Cond. | tenant-typed label, shown as typed; required unless `LabelResourceKey` is set |
| `Description` | string? | No | max 500 |
| `CountsAsWork` | bool | Yes | default `true` (D10) |
| `SortOrder` | int | Yes | 0…999 |
| `LabelResourceKey` | string? | System | set only by `InstallRecommendedWorkCategories`; resolved from resx in 7 languages — the `TaskClosureOutcome` `LabelResourceKey \| LabelText` mechanism (R6) |
| `IsActive` | bool | System | changed only by activate/deactivate — never deleted (D10) |

### 4.7 `TimeEntrySettings`, `LegalEntityTimeSetting` and fixed v1 limits

`TimeEntrySettings`: `TimeAdminPoolPositionId` (Guid?, the fallback approver pool — D6).

`LegalEntityTimeSetting`: `LegalEntityId` (unique per tenant), `TimerEnabled` (bool), `ChangedAtUtc`,
`ChangedByUserId`, `Reason` (required when switching **on**). **No row = timer off**, for every legal entity; there
is no country lookup (R7). A person whose legal entity cannot be resolved has no timer. Manual entry works whatever
the switch says. `TimeZoneId` (string?, max 64, IANA), `TimeZoneChangedAtUtc`, `TimeZoneChangedByUserId`: the company's time zone (§5.6); empty or no row = the tenant's zone.

Fixed in v1 (constants; a tenant setting may come later):

| Limit | Value | Behaviour |
|---|---|---|
| Flag threshold per day | 660 min (11 h — Law 4857 Art. 63 daily maximum) | the day is saved and submitted, but flagged to the approver and the person (A3) |
| Implausible per day | 960 min (16 h) | a manual save that would exceed it is refused; timer drafts may exceed it but block submit until corrected (A3) |
| Edit window | current week + 4 previous weeks | older unsubmitted weeks need a time-admin reopen with reason (A9) |
| Timer draft rounding | per task-or-category per local day: sum → nearest 15 min (ties up); a sum under 8 min writes no row | the grid says "too short to count" (A2) |

---

## 5. Repo Scope

MOD-0357 precedent: a module of another domain inside `Diten.Platform`, authorised by its own pack and an ADR
(ADR-004). HCM `domain-config.md` lists this pack under In-Scope Modules with the deviation.

### 5.1 T1 — backend (Diten.Platform)

- `Domain/Entities/TimeEntry/**` (8 entities) + `Domain/Enums/TimeEntry/**`
- `Domain/Repositories/ITimeEntryRepositories.cs`
- `Application/Contracts/ITaskTransitionObserver.cs`, `Application/Contracts/ITaskSpentTimeSource.cs`
- `Application/Features/TimeEntry/**` — Commands / Queries / Handlers (CommandHandlers, QueryHandlers) / Validators /
  `TimeEntryModels.cs` / Services / Adapters / Providers / SelfRegistration / BackgroundJobs
- `Infrastructure/Persistence/Repositories/TimeEntryRepositories.cs`
- `Infrastructure/Persistence/Schema/PlatformCollections.cs` — **add** the eight `time_entry_*` constants
- `Infrastructure/Persistence/Configurations/MongoDbIndexConfigurations.cs` — **extend only** (as written 2026-09-29;
  measured 2026-11-11: the `time_entry_*` indexes live in `Infrastructure/Persistence/Schema/PlatformSchemaManifest.TimeEntry.cs`)
- `Application/DependencyInjection.cs` — one additive block
- `API/Controllers/TimeEntryController.cs`
- `tests/Diten.Platform.Application.Tests/TimeEntry/**` (+ HTTP tests in the existing TestHost project)
- **Enumerated edits outside the feature folder (each reviewed on its own):**
  1. `Infrastructure/Persistence/Repositories/TaskRepositories.cs` — **one** call to `ITaskTransitionObserver` after
     `RecordAsync` inside `RecordIfMovedAsync` (:219 when written; :285 re-measured 2026-11-11, §7), passing the new
     `TaskTransition.Id`. No other line changes.
  2. MOD-0024 read sites of `SpentHours` switch to `ITaskSpentTimeSource` (D7), measured 2026-09-29:
     `TaskItemMapper.cs:70`, `Providers/TaskWorkItemProvider.cs:1081,1231`, `Services/TaskLifecycleService.cs:146`,
     `Services/WorkReportTally.cs:357,406,568`, `Infrastructure/.../WorkReportRepository.cs:386,706,773`,
     `Services/WorkReportExportSerializer.cs:55`. `TaskItem.SpentHours` stays on the entity (always 0, never written);
     removing it is a MOD-0024 decision, not this pack's.
  3. `Providers/TaskWorkItemProvider.cs` — fills `TimerState` (`WorkAggregationModels.cs:339`) per reader and emits
     the `timeTracking` capability with the `timeEntries` data block the WC-1 contract already declares
     (`fixture-contract.js:200`) (R10). **Stop rule (no Web change in T1):** the existing detail card
     (`renderTimesheet`, `app.js:4556`) starts drawing once the capability is declared; T1 checks on a live page that
     it shows the real figures and offers no control that writes nowhere. If it would, T1 emits `TimerState` and
     `timeEntries` but holds the capability flag until T2, and says so in its report.
  4. `Application/Features/WorkingHours/IWorkingHoursProvider.cs` + `WorkingHoursProvider.cs` — additive
     `TargetMinutes` on `WorkingDay`; a half-day holiday gives half the target instead of a full working day
     (`WorkingCalendar.cs:129-132`) (D13, A8 — T1, CT's lane).
  5. `Domain/Entities/Tenant.cs` — additive `DefaultDailyTargetMinutes` (default 480), the tenant ring of D13.
  6. `Application/Features/Workflow/**` — additive per-definition option **"comment required on reject"**, enforced
     server-side in the reject path (today `RejectWorkflowTaskValidator.cs:14` only caps length); default off so no
     existing definition changes; the timesheet definition sets it on (R5).

### 5.2 T2 — frontend (Diten.Web) and Task Center actions

- `Controllers/TimeEntryController.cs` (proxy, `[Authorize]`, `/TimeEntry/api/*` → `{GatewayUrl}/api/v1/time-entry/*`)
- `Views/TimeEntry/Index.cshtml` (My Timesheet grid) + `_IndexL10n.cshtml` + `TimeEntryIndex.cs`
- `Views/TimeEntry/Approvals/**` (DataTable v2, read-only list + read-only week detail with flagged days)
- `Views/TimeEntry/Categories/**` (Golden Reference **Slim** set)
- `Views/TimeEntry/Settings/**` (form page: time-admin pool, per-legal-entity switch list with reason)
- `Views/Shared/_TimerChip.cshtml` + **one** include line in `Views/Shared/_LayoutTenantShell.cshtml`
- `wwwroot/assets/js/TimeEntry/**`, `wwwroot/assets/js/shared/timer-chip.js`
- `Resources/Views/TimeEntry/**.{en,tr,fr,es,zh,ar,ru}.resx`; `Resources/SharedResource.{7}.resx` — `Nav.Module.TIMEENTRY`,
  `Nav.Page.{MYTIMESHEET,TIMEAPPROVALS,TIMECATEGORIES,TIMESETTINGS}` (the runtime normalises page codes, §19.3 row 7)
- `wwwroot/assets/css/backbone-custom.css` — `.time-entry-*` classes only (FG-003, no inline style)
- Task Center: `wwwroot/assets/js/WorkCenterNext/app.js` (timer controls; **remove** `foldTimer` and the mock
  `item.timesheet` loop; the detail card reads the real `timeEntries` block), `fixture-contract.js` (action codes
  `startTimer` / `stopTimer`), the resx keys `ToastTimerStarted`, `TimerFollowsStatusHint` (+ any other mock-timer
  key) **removed in all 7** `WorkCenterNextIndex.*.resx`
- Platform, T2 side: `TaskWorkItemProvider` adds `startTimer` / `stopTimer` actions and declares
  `time-entry.timesheets.update` in `RequiredActionPermissions` (connect-module-to-workcenter Ö8)

### 5.3 T3

`TimesheetReminderJob`, notification templates (7 languages), person-only minutes-conflict notification.

### 5.4 T4a — team totals

A manager who was deliberately given `time-entry.team-totals.read` (through the dedicated team-totals viewer role — §5.4 rule 1, TT-6) sees the **approved** minutes of their whole team
for one ISO week or a run of weeks, totalled by task type and by work category. No person row, no ratio, ranking or
score. Source: the owner-approved one-page business process and the owner's answers of 2026-11-11 (§21.4, TT-1…TT-5) and TT-6 (EES, owner's delegation). The
per-person report is T4b (DL-7) and is **not** in this slice.

**Rules (the handler applies them in this order; rules 1–3 refuse before the pull, so a 403, 400 or 409 writes
nothing).**

1. **Caller.** Holds `time-entry.team-totals.read`. What "explicit grant" means today (measured 2026-11-11, TT-6):
   AuthService has **no per-user permission grant** — a user's permissions come only from their roles
   (`RolePermission` = `RoleId` + `PermissionId`, `services/Diten.AuthService/src/Diten.AuthService.Domain/Entities/RolePermission.cs:29`).
   Because the key is in `ExplicitGrantOnlyPermissions` (enrolled in T1, §7), no **automatic** path gives it: not the
   default role templates (`services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/DefaultRolePermissionTemplate.cs:182`),
   not the module-entitlement sync (`services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/EntitlementPermissionSyncService.cs:294`),
   not the SuperAdmin full-catalog path (`services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/FullCatalogPermissionGrantService.cs:39`).
   A tenant admin can still **deliberately** assign it to a role; then **every member of that role** holds it. That
   manual grant is audited (`services/Diten.AuthService/src/Diten.AuthService.Application/Features/Roles/Handlers/CommandHandlers/AssignPermissionCommandHandler.cs:94`
   `RoleAuditEvents.PermissionGranted`). The data scope limits the effect: every holder sees only **their own**
   primary-seat subtree (rule 3), so a role member without reports sees a team of one, which the floor hides (rule 6).
   **How the key is handed out (TT-6, decided 2026-11-11) — an operating convention, not a system guarantee:** tenants
   grant the key through one dedicated tenant role, "Ekip toplamı görüntüleyici" / team-totals viewer, and add to it the
   managers who should see team totals. Nothing in the system stops an admin from granting the key to another role;
   the convention relies on the audit trail of role grants. **Setup step:** the tenant admin creates that role through
   the existing role screens, assigns it `time-entry.team-totals.read`, and adds the chosen managers — no seed, no
   AuthService change. The guarantees that do hold: the key reaches nobody automatically (no default template,
   entitlement sync or full-catalog path), every holder sees only their own subtree, and every role grant is audited.
   A per-user grant in AuthService remains a possible future alternative (§20).
2. **Range — validated first.** `fromWeek` required, `toWeek` optional (= `fromWeek`); ISO week keys; `toWeek >= fromWeek`;
   at most 13 weeks; `toWeek` not after the **caller's** current ISO week, in the zone of the caller's company (R3); the members' weeks keep their own days. A refused range answers 400 before the
   team is resolved and before the pull in rule 4, so a 400 writes nothing (§17 T-34).
3. **Team (TT-1, TT-2, TT-5).** `ITimeEntryOrgGateway.TeamMembersAsync(callerUserId)` returns the user ids whose
   **active primary assignment** (`AssignmentType.Primary`) is on the caller's active primary seat or on any position
   below it through `ReportsToPositionId`, at any depth. Only primary assignments count (TT-5, owner 2026-11-11):
   a person attached to the subtree only by a secondary, acting or delegated seat is not counted, and a person with no
   active primary assignment counts in no team. This is stricter than D6's approver lookup (`PrimarySeatAsync` falls
   back to the first active seat, `seats[0]`); T4a does not use that fallback. No person is counted under two
   unrelated managers. The caller is a member (own time counted, TT-1). The walk keeps a visited set (a reporting cycle
   ends it), passes through vacant and archived positions, and reads today's assignments (historical membership is a
   §20 follow-up). Caller without an active primary assignment → 409 `TEAM_TOTALS_NO_PRIMARY_SEAT`, before the pull.
4. **Counted data (D11).** Only `TimesheetWeek` rows with `Status == Approved` **and** `InForce == true` whose `WeekKey`
   is in the range, and their `TimeEntry` rows, join the totals. Draft, Superseded and correction-draft revisions,
   timer segments and suggestions are not read; `Submitted` weeks are read only as input to the pull below and never
   join the totals. The guard is the **pair**: `InForce` defaults to `false` and only the finalizer sets it `true`, at
   approval (`TimesheetFinalizer.cs:297`), turning the corrected revision `Superseded` / `InForce == false`; so on
   production data each condition alone already excludes Draft, Submitted and Superseded rows. Dropping one condition
   therefore changes nothing; the §17 sabotages (T-30, T-37(c)) drop **both** and name the red number. **Pull first:** the existing pull finalizer
   (`ITimesheetDecisionPuller.PullAsync`) runs for the members' weeks in the range that are `Submitted` **or**
   `Approved` with totals never written (`TimesheetFinalizer.NeedsTotals`: `Status == Approved` and
   `TotalsAppliedAtUtc == null`, F12). The second kind exists because the finalizer writes the approval first and the
   totals after it (`TaskTimeTotal`, minimisation, `TotalsAppliedAtUtc`); if that second step failed, a retry must pick
   the week up again. So a week MOD-0023 already decided is applied, and an interrupted application is completed, even
   with the sweep job off (D7, §8 item 4). That pull is the only write on this path and it is the existing, audited D7
   write; T4a adds no command. The T4a figures are computed from the entries of in-force approved revisions, never from
   `TaskTimeTotal`; so a 200 always carries correct figures, even while another request is still finishing a week's
   `TaskTimeTotal`. For the completeness check below (which runs only after a failure), `Submitted` weeks with a
   decision and `NeedsTotals` weeks both count as waiting (`PendingOutcomeWeekIdsAsync` counts both).
   - **Pull failure — no partial totals.** The puller never throws; it reports `Failed` for a week whose outcome could
     not be read or whose finalization was refused or threw (`TimesheetDecisionPuller`, F14 / BL-483). The completeness
     re-read runs **only when `Failed > 0`**; with `Failed == 0` the handler answers 200 straight away. When
     `Failed > 0`, the handler re-reads the members' weeks in the range and asks once more whether any of them still
     has a waiting outcome (`ITimesheetFinalizer.PendingOutcomeWeekIdsAsync`, a read). If none is waiting (for
     example a concurrent request applied it), the totals are complete and the answer is 200. If one is still waiting,
     or that check itself fails, the answer is **503 `TEAM_TOTALS_DECISIONS_PENDING`** with no totals in the body —
     a decided-but-unapplied week would otherwise be silently missing from a figure shown as complete.
   - **Retry rule.** No automatic retry loop, neither in the handler nor in the page. The page clears any earlier
     table, shows the bridged sentence for the code (7 languages) and a "Try again" button that repeats the same
     request; every retry runs the pull again, and the sweep job (where enabled) applies the week in the background.
     A week that keeps failing is in the log with the puller's reason code (`OUTCOME_READ_FAILED` / `FINALIZE_THREW`
     / the refusal code), the same trail the approvals page leaves.
   - **Concurrent requests.** Two requests may both send `FinalizeTimesheetDecisionCommand` for the same week. The week
     state and `TaskTimeTotal` end the same (the finalizer re-reads before writing and recomputes, idempotent per
     (workflow instance, outcome), §8 item 5). Each response is either correct totals (200) or 503
     `TEAM_TOTALS_DECISIONS_PENDING` — never partial totals. The finalizer writes the approval before the totals
     (`TimesheetFinalizer.cs:304`), so a second request overlapping the first can go three ways: (1) it holds the
     consumed-event claim and its own approval write conflicts with the first request's → `Failed > 0` → its re-read
     finds the week `NeedsTotals` → 503; (2) it read the week as `Submitted` **before** the approval was written and
     reaches the consumed-event store after the first request claimed it → the duplicate path re-reads the week
     `Approved` → no-op success, `Failed == 0` → 200 with correct figures (from the entries), while that week's
     `TaskTimeTotal` may for that instant still hold the old value until the first request finishes; (3) it starts
     **after** the approval was written → `FinalizeAsync` sees `NeedsTotals` and applies the totals itself
     (`TimesheetFinalizer.cs:174`) → 200 once they are written. 503 is returned
     only when, after a failure, a decided week is still unapplied or `NeedsTotals`. Every 200 carries the same figures. The audit trail is
     **not** identical: every command sent is audited by `AuditBehavior`, including a successful no-op, so the week can
     carry between 1 and N `finalize` entries for N concurrent requests. This is today's behaviour of the week read and
     the approvals page as well; T4a does not change it (no change outside §5.4's scope), and §17 T-37 pins it.
5. **Groups.** A task row counts under its task's type (`TaskItem.TaskTypeId`, read through
   `ITimeEntryTaskGateway.TaskTypesAsync` — type id, code and name only, never the task title); a task with no type or
   no longer in the tenant counts under one "no task type" group (`taskTypeId: null`). A category row counts under its
   `CategoryCode` (inactive categories included; label = `LabelResourceKey | LabelText`, R6). Order is fixed: task types
   by code, categories by `SortOrder` then code — never by minutes.
6. **Small-group floor (TT-3, §8 item 11).** The unit is one (group, ISO week) cell. `people` = distinct members with
   more than 0 approved minutes in that group that week. A cell with `people < 3` is dropped **before** any sum. A group
   with no kept cell in the range is not listed and adds 1 to `hiddenGroupCount`. `shownTotalMinutes` is the sum of the
   listed groups only — never the team's full total, because a full total minus the shown groups would reveal the
   hidden ones. Every number in the response is a sum of kept cells, so choosing another week range cannot isolate a
   dropped cell.
7. **No person data, no productivity numbers (§8 item 7).** The response carries no user, person, position or unit id or
   name, no headcount, no percentage, no rank and no score.

**API.** `GET /api/v1/time-entry/team-totals?fromWeek=2026-W40&toWeek=2026-W43` →
`[HasPermission(TimeEntryPermissions.TeamTotalsRead)]` → `Response<TeamTotalsDto>`:

```text
TeamTotalsDto {
  fromWeek: string, toWeek: string, weekCount: int,
  minimumGroupSize: int,                       // 3, a v1 constant (TT-3)
  taskTypes:  [ { taskTypeId: Guid?, taskTypeCode: string?, taskTypeName: string?, approvedMinutes: int } ],
  categories: [ { categoryCode: string, labelResourceKey: string?, labelText: string?, countsAsWork: bool, approvedMinutes: int } ],
  shownTotalMinutes: int,
  hiddenGroupCount: int
}
```

Error codes and statuses: §12 and §13. The route carries no record id; tenant isolation is a data rule here (§14).

**Repo Scope — DL-6 only** (paths under `services/Diten.Platform/src/Diten.Platform.*` and `frontend/Diten.Web/`, as in
§5.1 and §5.2):

- Platform: `Application/Features/TimeEntry/Queries/GetTeamTotalsQuery.cs`;
  `Handlers/QueryHandlers/GetTeamTotalsHandler.cs`; `Validators/GetTeamTotalsValidator.cs`;
  `Services/TeamTotalsCalculator.cs` (pure: grouping and floor, no I/O); additive in `TimeEntryModels.cs`
  (`TimeEntryPermissions.TeamTotalsRead`, the five `TimeEntryReasonCodes` constants of §12, `TeamTotalsDto`,
  `TeamTotalsTaskTypeDto`, `TeamTotalsCategoryDto`); additive
  in `TimeEntryPorts.cs` (`TeamMembersAsync`, `TaskTypesAsync`, record `TimeEntryTaskType`);
  `Adapters/OrgGatewayAdapter.cs` and `Adapters/TaskGatewayAdapter.cs` (the two methods);
  `SelfRegistration/TimeEntryManifestProvider.cs` (the key and the page `TIME_TEAM_TOTALS`).
- Platform persistence: additive `ITimesheetWeekRepository.ListForTeamTotalsAsync(userIds, weekKeys)` in
  `Domain/Repositories/ITimeEntryRepositories.cs` and `Infrastructure/Persistence/Repositories/TimeEntryRepositories.cs`
  (returns `Submitted` and in-force `Approved` rows only — the `Approved` ones include any still `NeedsTotals`, which go to the pull with the `Submitted` ones); entries through the existing `ListByWeekIdsAsync`. No new
  collection. No new index unless the HTTP test's explain shows a collection scan — then extend-only in
  `Infrastructure/Persistence/Schema/PlatformSchemaManifest.TimeEntry.cs` (where the `time_entry_*` indexes live).
- Platform API: one action in `API/Controllers/TimeEntryController.cs`.
- Platform tests: `tests/Diten.Platform.Application.Tests/TimeEntry/TeamTotalsHttpMongoTests.cs`,
  `TeamTotalsCalculatorTests.cs`; `TimeEntryManifestProviderTests.cs`, where exactly these assertions change:
  (a) `Every_declared_key_is_a_real_constant_and_all_six_T1a_keys_are_declared` — `Assert.Equal(6, RealKeys.Count)`
  becomes 7 (`RealKeys` is read from `TimeEntryPermissions` by reflection, so `TeamTotalsRead` joins it; the
  declared-set equality then needs the page to declare it) and the test name drops "six T1a";
  (b) `The_T4_keys_are_not_minted_in_T1a` — splits: team-totals key declared, person-reports key still not declared;
  (c) the nav-visible page list equality `[MY_TIMESHEET, TIME_APPROVALS, TIME_CATEGORIES, TIME_SETTINGS]` gains
  `TIME_TEAM_TOTALS` (5 pages). No other assertion in the file changes.
- Web: `Controllers/TimeEntryController.cs` — `GET /TimeEntry/TeamTotals` (page) and `GET /TimeEntry/TeamTotals/api`
  (GET-only proxy → `{GatewayUrl}/api/v1/time-entry/team-totals`); `Views/TimeEntry/TeamTotals/Index.cshtml`,
  `_IndexL10n.cshtml`, `TeamTotalsIndex.cs`; `wwwroot/assets/js/TimeEntry/TeamTotals/index.js`;
  `Resources/Views/TimeEntry/TeamTotals/TeamTotalsIndex.{en,tr,fr,es,zh,ar,ru}.resx`; the five new `Err*` keys in
  `Resources/Views/TimeEntry/TimeEntryIndex.{7}.resx` and their codes in `wwwroot/assets/js/TimeEntry/core.js`
  `REASON_CODE_MESSAGE_KEYS` (the one error bridge, `_ErrorL10n.cshtml`); `Nav.Page.TIMETEAMTOTALS` in
  `Resources/SharedResource.{7}.resx`; `.time-entry-team-totals-*` classes in `wwwroot/assets/css/backbone-custom.css`.
- Web tests: `frontend/Diten.Web.Tests/Controllers/TimeEntryTeamTotalsTests.cs` (new: page route, UAS-001 panel
  without the key, GET-only proxy target, view scan for `Layout` and `style=`), additions to
  `frontend/Diten.Web.Tests/Controllers/TimeEntryProxyTests.cs` if the proxy helper is shared;
  `frontend/Diten.Web/tests/time-entry-team-totals.test.js` (new: renders lists, the floor line, no person field
  read, the 503 sentence and "Try again" with no table) and the five new codes in `frontend/Diten.Web/tests/time-entry-reason-code-bridge.test.js`.
- Page help (UXH-001, module-pack-standard §12 checklist): `Help.TIMETEAMTOTALS.Purpose`, `.Audience`,
  `.Step1`…`.Step3` with `.Step1Title`…`.Step3Title`, and `.Immediate` (the floor rule in one sentence) in
  `Resources/PageHelpResource.{en,tr,fr,es,zh,ar,ru}.resx`; `Services/Help/PageHelpCatalog.cs` — related pages
  `MYTIMESHEET` and `TIMEAPPROVALS` with `Help.TIMETEAMTOTALS.Related.MYTIMESHEET` / `.Related.TIMEAPPROVALS` ×7. The
  page gets **no** row in `docs/roadmap/backlog/page-help-ledger.md` (its ceiling only goes down). Tour: none — team
  totals is not one of the five tour flows (UXH-001).
- **Not touched:** AuthService (enrolment already done), `ocelot.json` (the §15 pair already carries
  `/api/v1/time-entry/{everything}`), `Features/Tasks/**`, `Features/TenantOrganization/**`, `Features/Meetings/**`,
  `Features/Workflow/**`. No command, job, notification, export or chart.

**Preconditions (before DL-6 code).** (1) `time-entry.team-totals.read` in `ExplicitGrantOnlyPermissions` — **done**
(§7). (2) The §15 gateway pair live — **done** for T2. (3) This pack version reviewed and its DL-6 approval row in main
(CT-APR-01/02). (4) For the live check, a dev tenant with a three-level subtree of at least 3 people and approved weeks;
the owner enters shared dev data.

**Done condition.** Every §16 "T4a — team totals" criterion green through its §17 test (T-28…T-38). **Every sabotage
named in T-28…T-38 is actually executed in the code phase:** the production code (or, where §17 says so, the test-only
repository decorator) is changed exactly as named, the test is run, the change is reverted, and the red output — test
name and failing assertion line — is recorded in the acceptance evidence, followed by the green run. A sabotage that
stays green blocks acceptance until the test is fixed; Platform and Web build PASS; RESX parity ×7; `NavManifestL10nGuardTests`
green; the TT-6 setup step done on the dev tenant (a tenant admin creates "Ekip toplamı görüntüleyici" through the role
screens, gives it the key and adds the test manager; the role grant appears in the audit log); live check with a second
real user (granted manager sees totals; the same user without the grant sees the
UAS-001 panel and the API answers 403; a tenant admin whose roles do not carry the key also gets 403); §19.3 rows 3, 4,
7 and 10 re-measured and their T4a values appended (one more visible page, `time-entry.team-totals.read` minted, nav key
`Nav.Page.TIMETEAMTOTALS`, manifest test green with 5 visible pages); Control Tower acceptance commit recorded in the
§27 row.

### 5.5 January 2027 scope — K0–K9

Short paths: `TE` = `services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry`; `J` =
`frontend/Diten.Web/wwwroot/assets/js/TimeEntry`; `V` = `frontend/Diten.Web/Views/TimeEntry`; `R` =
`frontend/Diten.Web/Resources/Views/TimeEntry`; `ST` =
`services/Diten.Platform/tests/Diten.Platform.Application.Tests/TimeEntry`; `WT` = `frontend/Diten.Web/tests`.

| Slice | DL | What changes | Files (nothing else) | Tests |
|---|---|---|---|---|
| **K0** typed text is never deleted without asking | DL-8 | One rule for every path of the page that redraws the week or changes its state; rule and path table P1–P21 below | `J/index.js`, `J/core.js`, `V/_IndexL10n.cshtml`, `R/TimeEntryIndex.{7}.resx` | `WT/time-entry-page.test.js`, `WT/time-entry-harness.js`; `WT/time-entry-v3-acceptance.test.js` stays green unchanged |
| **K1** the approver sees what they approve | DL-8 | Category name, open note, day target, holiday name, correction reason, day-by-day view on a phone, dates next to the week key, days below target in the confirm box | `TE/TimeEntryModels.cs`, `TE/Handlers/QueryHandlers/GetApprovalWeekHandler.cs`, `V/Approvals/Details.cshtml`, `V/Approvals/_IndexL10n.cshtml`, `J/Approvals/details.js`, `J/Approvals/index.js`, `J/core.js`, `J/index.js` (the label rule moves out of it), `R/Approvals/ApprovalsIndex.{7}.resx`, `backbone-custom.css` (`.time-entry-*` only) | `ST/TimesheetApprovalHttpMongoTests.cs`, `WT/time-entry-t2b-admin.test.js` |
| **K2** missing days are named, an unreadable duration is kept (J-5) | DL-8 | Submit box lists empty, short and not-yet-reached working days; the week can still be submitted. An unreadable duration stays in the cell and stops every write | `J/core.js`, `J/index.js`, `V/_IndexL10n.cshtml`, `R/TimeEntryIndex.{7}.resx` | `WT/time-entry-core.test.js`, `WT/time-entry-page.test.js` |
| **K3** tasks finished in the last four weeks can be picked | DL-8 | Second group "Finished in the last 4 weeks" under the open tasks | `TE/TimeEntryPorts.cs`, `TE/Adapters/TaskGatewayAdapter.cs`, `TE/Handlers/QueryHandlers/GetTimeEntryTaskOptionsHandler.cs`, `TE/TimeEntryModels.cs`, `J/index.js`, `V/_IndexL10n.cshtml`, `R/TimeEntryIndex.{7}.resx` | `ST/TimeEntryT2aReadHttpMongoTests.cs`, `WT/time-entry-page.test.js`, `WT/time-entry-harness.js` (a select2 stand-in) |
| **K4** note and holiday name on the phone | DL-9 | Note and "Note" button under the row; holiday name or "Half day" in the day header; "Half day" also in the desktop grid | `J/index.js`, `backbone-custom.css` (`.time-entry-*` only), `V/_IndexL10n.cshtml`, `R/TimeEntryIndex.{7}.resx` | `WT/time-entry-page.test.js` |
| **K5** written page help | DL-10 | Help text for five pages: `MYTIMESHEET`, `TIMEAPPROVALS`, `TIMEAPPROVALDETAIL`, `TIMECATEGORIES`, `TIMESETTINGS`; the approval detail page declares its own help code | `frontend/Diten.Web/Resources/PageHelpResource.{7}.resx`, `frontend/Diten.Web/Services/Help/PageHelpCatalog.cs`, `V/Approvals/Details.cshtml`, `docs/roadmap/backlog/page-help-ledger.md` | `WT/page-help-ledger.test.js`, `WT/page-help-rule-contract.test.js` |
| **K6** plan row and manual row are one row | DL-9 | "Task row" goes to the existing plan row of the same task and says so; the server rule is unchanged | `J/index.js`, `V/_IndexL10n.cshtml`, `R/TimeEntryIndex.{7}.resx` | `WT/time-entry-page.test.js` |
| **K7** the right reason when the meeting category is not installed | DL-9 | New reason code `TIME_SUGGESTION_CATEGORY_MISSING` | `TE/TimeEntryModels.cs`, `TE/Handlers/CommandHandlers/AcceptTimeSuggestionHandler.cs`, `J/core.js`, `V/_IndexL10n.cshtml`, `R/TimeEntryIndex.{7}.resx` | `ST/TimeSuggestionHttpMongoTests.cs`, `WT/time-entry-reason-code-bridge.test.js` |
| **K8** "Save draft" works on the first click | DL-9 | The button opens while typing; the footer buttons are updated, not redrawn | `J/index.js` | `WT/time-entry-page.test.js` |
| **K9** `8.30` is not guessed | DL-9 | Two digits after a point or comma: only 00, 25, 50, 75 are read (U5) | `J/core.js`, `J/index.js`, `V/_IndexL10n.cshtml`, `R/TimeEntryIndex.{7}.resx` | `WT/time-entry-core.test.js`, `WT/time-entry-page.test.js` |

**Order.** K0 → K1 → K2 → K3 → K9 → K7 → K8 → K6 → K4 → K5. K0, K2, K3, K9, K8, K6 and K4 edit the same
`J/index.js`, so they are done one after the other, never in parallel.
If time runs out, slices are dropped in this order: K5, K4, K6, K8, K7, K9. K0–K3 are never dropped: without them the
timesheet is not shown on 10 January. A half-finished slice does not ship.

**K0 rule.** *Typed text is never deleted without asking. A late answer either finds the input locked or keeps the text; an
answer for another week is dropped.*

- **Typed text** is everything the person wrote that is not saved: a duration still being typed (no `change` event yet), an
  unreadable duration, a note or corrected duration not yet applied in the side panel, a correction reason, and applied
  values. Ticks in the review box and the search word of a picker are not typed text.
- **Lock** = durations, side-panel fields, correction reason and row adding are read-only and the page says why. During a
  write or a fill (P3–P11) a week change is refused as well; browser Back puts the address back. The lock ends with the last
  answer of the chain, also when a step fails.
- **Keep** = one shared redraw function carries typed text, focus and caret over, by row target and day, not by row key (a
  new row gets another key after a save). No path calls the bare redraw.
- **Pinned week** = a chain uses the week and version it started with; it never reads "the current week" again between steps.
- **Two stated exceptions.** (1) A duration that rounds to nothing (`5dk`): the cell goes back to its value and the message
  quotes what was typed, as today. (2) A 403 on a week load removes the page content (UAS-001).

**K0 paths.** Counted in `J/index.js` on `origin/main` b0b6c0e02: 15 server calls, 25 direct redraw calls, 6 `load` and 9
`reload` calls, and two functions that replace content without a redraw (`renderAccessDenied`, `renderLoadFailure`). Each
belongs to a row below. A new path needs a new row.

| Path | Where in the code | Protection | Sabotage (one run each → red) |
|---|---|---|---|
| P1 week load: previous, next, this week, Back/forward, reload, first load that follows the server's day | `load`, `goToWeek`, `onPopState`, `reload`, `renderLoadFailure` | Lock; of two loads the last requested wins; a failed load unlocks the old week | drop the lock; lock only the buttons and forget Back/forward; let the last answer win; keep the lock after a failure |
| P2 save draft | `save` | Keep; no rebuild when something was typed meanwhile; answer of another week changes neither rows nor version | rebuild after every save; send the old version; accept another week's answer |
| P3 submit (save → submit → reload) | `submitWeek`, `saveIfDirty` | Lock, pinned week; text not applied in the side panel is named in the confirm box | drop the lock; read the current week in the second step; drop the sentence |
| P4 withdraw | `withdrawWeek` | Lock, pinned week | drop the lock; read the current week for the reload |
| P5 start a correction | `requestCorrection` | Lock, pinned week; a refusal keeps the reason | clear the reason on refusal; drop the lock; read the current week for the reload |
| P6 discard a correction | `discardCorrection` | Asks as today; lock, pinned week | drop the lock; read the current week for the reload |
| P7 attended | `acceptSuggestion` | Lock, pinned week; side-panel text comes back after the reload | drop the lock; read the current week in the second step; do not put the side-panel text back |
| P8 not attended | `dismissSuggestion` | as P7 | drop the lock; read the current week in the second step; do not put the side-panel text back |
| P9 add selected: save → reload → each meeting → reload | `addSelectedSuggestions` | **One** lock over the whole chain, pinned week; side-panel text comes back after **both** reloads | drop the lock; end it after the first reload; read the current week for the second meeting; do not put the side-panel text back, one run per reload |
| P10 copy previous week | `copyPreviousWeek` | Lock, pinned week; side-panel text is still there after the redraw | drop the lock; add the rows to the week now open; do not put the side-panel text back |
| P11 fill from plan | `fillFromPlan` | Lock, pinned week; side-panel text is still there after the redraw | drop the lock; show the values on the week now open; do not put the side-panel text back |
| P12 open the task picker | `openTaskPicker` | Keep | use the bare redraw |
| P13 open the category picker | `openCategoryPicker`, `ensureCategories` | Keep | use the bare redraw |
| P14 first open: categories or timer answer after the week | `init` | Keep | use the bare redraw |
| P15 redraw after a cell is left, an arrow key or Enter | `renderKeepingFocus`, `onGridKeydown`, `rerenderKeepingFocus` | Keep | use the bare redraw → text in the side panel is gone |
| P16 redraw by a click: take a plan value, open/close review, add a row, picker "Cancel", another day, open the correction form | `acceptGhost`, `openReview`, `renderReview`, `addTaskRow`, `addCategoryRow`, `renderRowAdd`, `renderDayView`, `renderFooterActions` | Keep | use the bare redraw, one run per click |
| P17 open another side panel; "Close" there; "Cancel" of the correction reason | `cellNode`, `renderDayView`, `rowHeader`, `correctionPanel`, `notePanel`, `renderFooterActions` | Asks when the text was changed | drop the question, one run per button |
| P18 "Apply" in the side panel | `correctionPanel`, `notePanel` | The text goes into the rows on screen; an unreadable value stays in its field | apply to the row object from before a reload; clear the unreadable value |
| P19 clear a duration that has a note (today the note is dropped on save) | `commitInput`, `core.buildSaveEntries` | Asks; "no" puts the duration back | drop the question |
| P20 leave the week or the page | `leaveQuestion`, `onPopState`, `onBeforeUnload` | Looks at typed text, not only at applied values | look at applied values only: one run for the week change, one for browser Back, one for closing the page |
| P21 task search answer in the picker | `enhanceTaskPicker` | No redraw; only adds options | redraw on the answer |

**Design rules.**

- K1 additive answer: `ApprovalWeekDto.Categories` = code, `LabelText`, `LabelResourceKey` of every category used in the
  week or in its changes, retired ones included. Label order on screen: `LabelText` → translation of the key → code.
  The rule moves from `J/index.js` to `J/core.js` and both pages use it. The browser does not call `GET /categories`
  there: that needs `timesheets.read`, which an approver may not have. Notes are printed with `textContent`.
- K1/K4 half day: the calendar sends no name for a half day, so the screen says "Half day" only.
- K2 day list is one plain-text sentence (no HTML body in the confirm box); only days with a target count. A duration
  that parses but is too small (`5dk`) keeps today's behaviour.
- K3 on the real page: the shell loads select2, and `enhanceTaskPicker` then shows the server's answer, not the option groups
  of the `<select>`. So the heading, the order and "type to search" are built by **one** function that feeds both the native
  list and `processResults`; an answer without the new field gives a flat list in both.
- K3 additive field on `TimeEntryTaskOptionDto` tells open from finished. The window starts on the Monday four weeks
  before the current week, in the person's zone (R3). Cancelled or handed-over tasks appear only if time was recorded on them
  in the window. The Task Center code is read, not changed.
- The pages accept an answer without the new K1/K3 fields (an older Platform): code instead of name, one task group.
- No new endpoint, port number, permission key, collection, index or `ocelot.json` line. New text in 7 languages.

**Not touched:** `Features/WorkingHours/**`, `Features/Tasks/**`, `Features/Meetings/**`, `Features/Workflow/**`,
AuthService, `_Layout.cshtml`, `WT/global-confirm-text-is-text.test.js`.

**Preconditions.** (1) This version reviewed and its approval row in main. (2) The owner's answers J-1…J-7 written into
§21.5 — **done 2026-12-25**. (3) For DL-10: turn taken on the shared help files (Meetings and Leave write to them too).

**Done condition.** Every criterion in §16 "January 2027" green through T-39…T-48; every sabotage named there executed,
its red output recorded, then reverted and green; Platform and Web build PASS; RESX parity ×7; a try-out in a real
browser **and** on a real phone for K0, K1, K3, K4 and K8 (these behaviours were read from the code, not yet seen).

### 5.6 Company time zone (DL-11)

Short paths as in §5.5. Source: owner's decision of 2026-12-25 (§21.6). Drafts:
`docs/roadmap/plans/four-modules-prereq-drafts/o11-company-time-zone.md` and `o11-mod-0024-addendum.md`.

**Whose "today".** The company of the person's primary seat (seat → position → unit → `LegalEntityId`); its time zone, else
the tenant's setting, else the tenant's default, else UTC. An approver sees the week in the **employee's** zone. In the team
totals (§5.4) the "current week" is the **viewing manager's**; each counted week keeps the days its own person recorded.

**The setting.** `LegalEntityTimeSetting.TimeZoneId`, `TimeZoneChangedAtUtc`, `TimeZoneChangedByUserId` (§4.7). No migration.

- `PUT /settings/legal-entities/{legalEntityId}/time-zone`, body `{ expectedVersion, timeZoneId }`; `null` removes it. It answers the saved row, not an empty body (C-18). The
  existing list answer gains the three fields. The page's "remove" sends `timeZoneId: null` explicitly: a body without the
  field is refused.
- Its **own command**, never the timer switch command: that one renews `ChangedAtUtc`, which the timer reads as "switched off
  at", and closes running timers. A row first created by the time zone has the timer off; `ChangedAtUtc` cannot be null in the
  store, so the answer returns `changedAtUtc` as `null` while the switch was never used, and the page shows its existing "never" text (`NeverChanged`).
- **Who:** `time-entry.settings.manage` (Time admin, §14.1; `Admin` holds it by the system). No new key. The company names on
  the page need `mdm.legal-entities.read`.
- **Audit:** every change, with person, company, old and new value.
- **Page:** a "Time zone" column in the existing company table: the zone and the date it was last changed; "Change", a
  searchable list from the browser; the server decides. When the zone was never changed no date is shown. The page shows
  neither a name nor an id of the person who changed it; the id stays in the row and in the audit (name display: §20).
  No suggestion from the country (Spain has two zones).

**"No value" is not "could not be read".** No seat, no row or an empty value → the tenant's zone. A failed read of seat,
position, unit, setting or tenant, or a stored value the server does not know → **unreadable**: the tenant's zone is not
used for any write.

- Save, submit, correction, accept, dismiss, reopen, timer start and timer undo: 503 `TIME_LOCAL_DAY_UNAVAILABLE`, nothing
  written. Dismiss is in the list because it stores the suggestion's local date.
- Timer start and undo read the zone **before** they close the running timer (today `TimerService.StartAsync` closes first and
  asks after), so a refused start leaves the old timer running.
  One exception: two starts meet, the first pass has already closed the old timer, and the seat or setting cannot be read in the
  second pass. "Nothing was changed" would be untrue there, so the answer is 409 `TIMER_CONCURRENCY_CONFLICT` ("reload and
  retry"): the old timer is closed with its duration, **this** request starts none, and the timer of the start that won the race keeps
  running. In these two commands a failed seat or setting read in
  `IsEnabledForAsync` gives the same 503, not "timer off". Everywhere else `IsEnabledForAsync` keeps failing on a failed read;
  it never answers `false` for it, so `GET /timer` does not answer 200 with `timerEnabled: false`.
- Withdraw, discard of a correction draft and the approver's week view **keep working**: they do not decide by "today".
  `TimesheetWeekReader.LoadAsync` therefore reports "unreadable" and does not throw; the writing handlers refuse.
- `GET /weeks/{weekKey}` answers the week with `Editable: false` and that code as the reason; the page's existing banner says it.
- Task start still succeeds without a timer. Timer stop works, in the segment's own zone. `StopTimerHandler` catches a
  failure of the timer read that follows a successful close (not a cancellation), logs a warning with the segment id only and
  answers success: `StoppedSegmentId` is the closed segment and the timer is "enabled, nothing running, no midnight notices".
  A failure before the close is not caught.
- **Known limit:** a timer stopped in this state gets its outside-hours minutes (`OutsideWorkingMinutes`) from the tenant's
  window; they are stored and not recomputed, so the mark can stay wrong. The duration is right. The timer is off on
  10 January (J-6); this is settled before it is switched on (§20).
- `TimerDraftWriter` must **throw** here, not answer "week not writable": that answer clears the segment instants.
- **Known limits while the zone cannot be read** (the timer is off on 10 January, J-6; both are settled before it is switched
  on, §20): the instants of a segment stopped for an already approved week are not cleared by that close and
  stay until a correction of that week is approved or this limit is settled; the week answer
  lists timer time not yet in the draft under "outside an open week" instead of "waiting".
- **Known limit, as today:** a timer read that fails right after a successful start or undo answers an error although the
  timer runs; the next page read shows it.
- **Known limits, two rare second reads** (a write reads the zone twice; the first read works, the second fails). (1) Save: the
  timer part of the draft may already be recomputed while the answer is 503 "nothing was changed"; the person's own rows are not
  written, and the next save may answer 409 "the week changed meanwhile". (2) Submit: the answer is 409 "timer time could not
  be moved into the draft" instead of 503; the week is not submitted and can be submitted again. No data is lost in either.
  What the page must do with the typed text: K0-11.

**Saved data.** Days, `TimesheetWeek.TimeZoneId` and segments are never rewritten. A running timer closes at midnight of the
zone it started in. After a move west, a row already in the draft with the same day, target, minutes and source (for a meeting also the same meeting) is exempt from the
future-day check; a new or changed row is not. Known limit, as today: day targets and holidays of past weeks are computed at
read time with today's seat.

| Files (nothing else) | Tests |
|---|---|
| `services/Diten.Platform/src/Diten.Platform.Domain/Entities/TimeEntry/TimeEntrySettings.cs`; `TE/TimeEntryModels.cs`; a new command, validator and handler under `TE/Commands`, `TE/Validators`, `TE/Handlers/CommandHandlers`; `TE/Services/WorkCategoryMapping.cs`, `TimesheetWeekReader.cs`, `TimerDraftWriter.cs`, `TimerService.cs`; the handlers of save, submit, correction, accept, dismiss, reopen, timer start, stop and undo; `API/Controllers/TimeEntryController.cs`; `J/Settings/index.js`, `J/core.js`; `V/Settings/Index.cshtml`, `V/Settings/_IndexL10n.cshtml`, `V/_IndexL10n.cshtml`; `R/Settings/SettingsIndex.{7}.resx`, `R/TimeEntryIndex.{7}.resx` | `ST/TimeEntryAdminHttpMongoTests.cs`, `ST/TimerHttpMongoTests.cs`, `ST/TimesheetHardeningHttpMongoTests.cs`, `WT/time-entry-t2b-admin.test.js`, `WT/time-entry-page.test.js`, `WT/time-entry-reason-code-bridge.test.js` |

**Not in it:** `Features/WorkingHours/**`, the calendar feed, the task plan and the time zone endpoint for HCM (all in the
MOD-0024 addendum); holiday country; the weekly reminder (stays in the tenant's zone); MDM; `ocelot.json`.

**Order.** Setting and command → MOD-0024 addendum (provider) → write rules → page. One lane. DL-11 and K0–K9 edit the same
`core.js`, `_IndexL10n.cshtml` and resx files, so DL-11 is finished first and K0 starts after it. Deploy Platform, then Web.

**Hours (agent hours, estimate, without review):** setting, command, audit and page 2–3; write rules 1–1,5; **DL-11 3–4,5**.
The MOD-0024 addendum adds 2,5–4.

**Preconditions.** This version reviewed and its approval row in main; the MOD-0024 addendum approved.
**Done condition.** CZ-1…CZ-11 green through T-50 and T-51; every sabotage executed, red output recorded, then reverted and
green; Platform and Web build PASS; RESX parity ×7; `HasIanaId` checked on Linux as well.


### 5.7 Small corrections after DL-11 (DL-12, DL-13, DL-14)

Short paths as in §5.5. Source: the build and the rule review of DL-11, 2026-12-26; owner's word on D8-L in §21.7.

**D8-L — a meeting longer than 16 hours gives no time suggestion (DL-12).**

- The scheduled length is `EndAt − StartAt` in elapsed time, **before** rounding. Over 16 hours: no suggestion, because one record
  cannot say how many hours were worked on which day. Exactly 16 hours still gives 960 minutes.
- 16 hours or less keeps today's rule: one suggestion on the local day the meeting started, also when it crosses midnight.
- A suggestion the person **already accepted** stays in the list whatever its length: its row stays, and the "minutes say
  absent" flag still works, because that flag is derived from the same list.
- A suggestion dropped by **this rule** is unknown to the server: 404 on accept and on dismiss, also when it was dismissed before. One
  withdrawn by the minutes answers as today: 409 on accept, 404 on dismiss.
- A meeting that was accepted while short and is made longer afterwards keeps its row and its minutes; a second accept answers 409 as today.
- The minutes-conflict e-mail reads the stored decision, not this list, and does not change.
- The person writes the time of such a meeting by hand, day by day. Splitting it by day is a later piece (§20).

**Company check (DL-13).** A new row made by the two settings commands (timer switch, time zone) must belong to an active company of the caller's tenant.

- When a **new** row would be made, the command asks first whether the company exists. No → 404 `TIME_COMPANY_NOT_FOUND`; the
  company service cannot be reached or refuses the call → 503 `TIME_COMPANY_CHECK_UNAVAILABLE`. In both, no row is written.
- "No" covers an unknown id, another tenant's company and a company that is not active; the three give the same answer, so the caller
  learns nothing about another tenant.
- **An existing row is changed without asking**, also when its company was closed or removed since. Reason: a timer must be
  switched off while the company service is down. Accepted limit: the row of a closed company **still works** for people who keep a
  seat there (the timer reads seat → company → row and does not ask whether the company is active). When a company closes, its people
  are moved to other seats, or its timer is switched off by hand.
- Order: validator → read the row → none and `expectedVersion` is not 0: 409 as today, without asking → none and 0: company check → write with the version. The check runs in the caller's own session and
  needs `mdm.legal-entities.read`, which the Time admin role already lists (§14.1).
- It uses the existing `IWorkingCalendarLegalEntityValidator` (MOD-0362), which tells "does not exist" from "cannot be reached";
  its files are read, not changed. It is called through this module's own port and adapter (`ITimeEntryOrgGateway`). The guard
  `Outside_Adapters_the_module_names_no_other_modules_repository_entity_or_collection` does not know this module today: `Features.WorkingCalendar` and
  `IWorkingCalendarLegalEntityValidator` are added to its list. The other existing one, `ILegalEntityReferenceValidator`, answers 404 for both and is not used here.
- **First step of the work order, before any code:** measure that a user with the Time admin role gets "exists" from this check for a
  real company, and "cannot be reached" without `mdm.legal-entities.read`. If the first fails, stop and report; no key is added.

**Conflict text (DL-13).** Two people change the same company row: the page says "The timer setting changed meanwhile" also for the
time zone. `ErrTimerSwitchConcurrencyConflict` becomes "This setting changed meanwhile. Reload the page and try again." in 7
languages. The reason code and the key stay.

**Refused reminder switch (DL-13).** On the settings page a refused save of the weekly reminder switch is said only in the notice line. Since DL-11 the page's
other refusals (time zone, pool, timer switch, first load) also open the pop-up message; this one was left as it was, because its test is not in DL-11's file
list. It gets the same: the text of the notice line as an `error`, and without a reason code the text `ReminderSaveFailed`. The existing test that expects no pop-up changes with it.

**Timer text (DL-14).** `TIME_LOCAL_DAY_UNAVAILABLE` on a timer action says "Your local date cannot be determined right now. Reload
the page and check the state of your timer." in My Timesheet and in the Task Center. The text of week actions stays. The Task Center part is a
MOD-0024 file: it is written only after the owner's word for that file.

| Slice | Files (nothing else) | Tests |
|---|---|---|
| DL-12 | `TE/Services/TimeSuggestionReader.cs`, `TE/Services/TimerRules.cs` | `ST/TimeSuggestionHttpMongoTests.cs`, `ST/TimerRulesTests.cs` |
| DL-13 | `TE/TimeEntryModels.cs`, `TE/TimeEntryPorts.cs`, `TE/Adapters/OrgGatewayAdapter.cs`, `TE/Handlers/CommandHandlers/SetLegalEntityTimerSwitchHandler.cs`, `TE/Handlers/CommandHandlers/SetLegalEntityTimeZoneHandler.cs`, `J/core.js`, `J/Settings/index.js`, `V/_IndexL10n.cshtml`, `R/TimeEntryIndex.{7}.resx` | `ST/TimeEntryAdminHttpMongoTests.cs`, `ST/TimeEntryTestHost.cs`, `ST/TimeEntryGuardTests.cs`, `WT/time-entry-t2b-admin.test.js`, `WT/time-entry-t3-reminder-settings.test.js`, `WT/time-entry-reason-code-bridge.test.js` |
| DL-14 | `J/core.js`, `J/index.js`, `V/_IndexL10n.cshtml`, `R/TimeEntryIndex.{7}.resx`; MOD-0024's `frontend/Diten.Web/wwwroot/assets/js/WorkCenterNext/app.js` and its resource files | `WT/time-entry-page.test.js`, the Task Center timer tests |

**Order and hours (agent hours, estimate, without review and without the full Platform run).** DL-12 1–1,5: **before 10 January**, it is
small and a multi-day meeting would offer 16 hours on its first day from day one. DL-13 2–2,5: **after 10 January**.
DL-14 1–1,5: after 10 January and **before the timer is switched on
anywhere**. The addition to DL-8 (K0-11) is 0,5 and goes with DL-8; the one to DL-10 is two sentences. DL-12 shares only
the test file `ST/TimeSuggestionHttpMongoTests.cs` with K7 (DL-9), so the two are not written at the same time. DL-13 and DL-14 edit `core.js`, `_IndexL10n.cshtml` and resx, so they start after DL-8…DL-10.

**Preconditions.** This version reviewed and its approval row in main; DL-11 in main; for DL-13 S-1 answered (§25); for DL-14 the owner's word for the MOD-0024 file.
**Done condition.** DL-12: D8L-1…D8L-5 through T-52. DL-13: CK-1…CK-7 through T-53. DL-14: ST-1 through T-54. Every sabotage executed, red
output recorded, then reverted and green; Platform and Web build PASS; RESX parity ×7; the rule files of AGENTS.md §6.1 that
apply were read before the code, shown from the session record, and the rule table is in the review.


---

## 6. Protected Paths

- `services/Diten.HcmService/**`, `services/Diten.HumanCapitalService/**` — untouched (ADR-004).
- `services/Diten.Platform/src/Diten.Platform.Domain/Entities/Tasks/TaskItem.cs` — **no field added**; `SpentHours`
  keeps its declaration.
- `Application/Features/Tasks/**` and `Infrastructure/.../TaskRepositories.cs` — only the enumerated edits in §5.1 (T1)
  and §5.2 (T2). Anything else is a new pack revision.
- `Application/Features/Meetings/**` — untouched; attendance is read through `ITimeEntryMeetingGateway`.
- `Application/Features/Workflow/**` — only the one additive option in §5.1 item 6.
- `Application/Features/WorkingHours/**` — only §5.1 item 4; `TaskCalendarGuardTests` must stay green.
- `services/Diten.AuthService/**` — the explicit-grant enrolment is a CT prerequisite (§23), not done by this pack.
- `gateway/Diten.ApiGateway/**/ocelot.json` — CT only (§15).
- `.antigravity/**` — including the PKS-001 namespace table (CT, §26 C-5).
- PPM: `services/Diten.PpmService/**`, `execution/domains/portfolio-delivery/**`, any `*ppm*` file, the MOD-0117
  registry row and registry identity rule :41 (§24).
- Blueprint `.xlsx`; other domains' `execution/domains/**`; `frontend/Diten.Web/Views/Shared/_Layout.cshtml`.

---

## 7. Dependencies

| Dependency | Use | Status (measured 2026-09-29) |
|---|---|---|
| MOD-0024 transition log | Timer start/stop hook | **Exists** — `TaskRepositories.cs:285` `RecordIfMovedAsync` (line re-measured 2026-11-11), the only place a lifecycle event is decided |
| MOD-0024 plan block (`PlannedDate`, `PlannedStartAt`, `PlannedDurationMinutes`) | D9 fill-in | **Exists** (MOD-0024 create-runtime pack §22) |
| MOD-0023 start / cancel / read | D6 approval, A6 withdraw | **Exists** — `StartWorkflowInstanceCommand`, `CandidatePrincipalIds`, `IApprovalSourceResolver`, cancel via MOD-0023's own command. No decision event → pull-based finalizer (R4). Reject reason → T1 option (R5) |
| MOD-0357 attendees + minutes | D8 | **Exists** — `MeetingAttendee.InvitationResponse`; `PublishMinutesHandler.SyncAsync` writes attendance (`MinutesCommandHandlers.cs`), `CorrectPublishedMinutesHandler` re-runs it |
| MOD-0288 seats / positions | D6, D12 | **Exists** — `ITaskSeatDirectory.ActiveForUserAsync` orders primary first (`TaskSeatDirectory.ActiveForUserAsync`); `Position.ReportsToPositionId` (`Position.cs:10`); `HoldersOfAsync` |
| `IWorkingHoursProvider` | local date, windows, holidays, target | **Exists**; time zone is the tenant's today (`WorkingHoursProvider.cs:62`); per person's company with the MOD-0024 addendum that DL-11 needs (R3, §5.6); target + half day added in T1 (D13) |
| MOD-0362 Working Calendar & Public Holidays | holidays read-only | **Exists** |
| `ConsumedEventStore.ExecuteOnceAsync` | D7 idempotency | **Exists**, typed on `EventEnvelope<T : IIntegrationEvent>` — the finalizer wraps each outcome in an envelope with a deterministic id `(workflowInstanceId, outcome)` |
| Audit (`AuditBehavior` + `IAuditableCommand`) | every state change incl. minimisation | **Exists** |
| `IDataExportAuditWriter` | access log for per-person reports (T4b) | **Exists** (BL-347) |
| `INotificationEventDispatchAdapter` | submitted / approved / rejected / auto-closed / reminder | **Exists** |
| Hangfire seam | midnight close, decision sweep, reminder | **Exists**; flags may be off on live → read-time paths carry correctness |
| `ExplicitGrantOnlyPermissions` (AuthService) | D11 | **Exists**; both keys enrolled (T1 CT prerequisite, §23) — measured 2026-11-11: `services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/ExplicitGrantOnlyPermissions.cs:51` `TimeEntryTeamTotalsRead`, `:57` `TimeEntryPersonReportsRead` |
| `TaskItem.TaskTypeId` + `TaskType` (MOD-0024) | T4a grouping by task type | **Exists** — `services/Diten.Platform/src/Diten.Platform.Domain/Entities/Tasks/TaskItem.cs:313` `TaskTypeId`; `TaskType` `Code` / `Name` in `services/Diten.Platform/src/Diten.Platform.Domain/Entities/Tasks/TaskSupportingEntities.cs:583`; read only through `ITimeEntryTaskGateway.TaskTypesAsync` (T4a) |
| `ITimeEntryOrgGateway` subtree read | T4a team | **Not yet** — the port has `PrimarySeatAsync`, `PositionAsync`, `HoldersOfAsync` only (`services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/TimeEntryPorts.cs:15` `ITimeEntryOrgGateway`); T4a adds `TeamMembersAsync`, implemented in `OrgGatewayAdapter` over `IPositionRepository.GetAllAsync` (tenant-scoped) and `ITaskSeatDirectory` — no MOD-0288 file changes |

**Blueprint HARD dependencies of MOD-0280** (`Dependencies_Normalized`) and why none blocks slice 1:

| Blueprint dependency | What it is | Slice 1 |
|---|---|---|
| MOD-0003 Data Contract Registry | the governance registry of cross-system data contracts (Blueprint SoR "Data contracts", Control-Plane) — registry row `planned / missing` | **Not required.** Slice 1 has no cross-service contract: every call is in-process through the §3.3 ports. `TIME-LEAVE-BUNDLE` becomes a registered contract when a second service reads it — the ADR-004 extraction or a PPM read of entries over HTTP. Becomes blocking at that point |
| MOD-0037 Integration Monitoring & Reconciliation | monitoring of external integrations | **Not required** — no external integration in this slice |
| MOD-0017 SSO / MFA | login | consumed as-is (tenant login) |
| MOD-0032 API Gateway | routing | consumed; routes are a CT prerequisite for T2 (§15) |
| Gate "Core HR / Employee Master" (MOD-0251) | employee master | **Not required** — slice 1 is keyed by UserId; linking to the employee master is an ADR-004 revisit trigger |

---

## 8. Runtime Constraints

1. Mongo, tenant-scoped, **soft delete everywhere — nothing in this module is hard-deleted**; tenant-first compound
   indexes on every `time_entry_*` collection; `TenantId` from the server context only (`TenantRepository<T>`).
2. **Server clock only.** The browser never sends a start or stop instant; the timer chip only renders elapsed time
   from the server's `StartedAtUtc`.
3. **Local date = `WorkingHoursResult.LocalDateOf`** in the **person's** zone: their company's time zone, else the tenant's
   (R3, §5.6). If the zone cannot be read, nothing that depends on the day is written. Until DL-11 and its MOD-0024
   addendum are delivered the code uses the tenant's zone. Weeks are ISO 8601 (Monday start, week-year rules — 2027-01-01
   belongs to `2026-W53`).
4. **Correctness never depends on a scheduler.** Midnight close and the approval finalizer run at read time as well
   as in their jobs (D3, D7).
5. **Idempotency:** timer start from a transition keyed by `TaskTransition.Id`; approval start keyed by
   `timesheet-week:{tenant}:{weekId}:{revision}:{submission}`; finalization keyed per (workflow instance, outcome); meeting
   suggestion keyed by (meeting, user).
6. **Minimisation, not deletion (D4, R8):** when a week is approved the finalizer clears `StartedAtUtc` /
   `StoppedAtUtc` on that week's segments and sets `MinimisedAtUtc`; durations, local date, task/category and
   outside-hours minutes stay. It is an audited update.
7. **No productivity numbers.** No API field, export or screen shows recorded ÷ estimate, recorded ÷ target, a
   ranking or a score (reporting decisions §3 ban carries over; Z-4). Target vs recorded is shown to the **person**
   as two durations, never a percentage. The 11-hour flag is a plausibility marker, not a score.
8. **No live "who is running a timer" view.** `TimerState` and timer data are projected **per reader**: another
   person's item always says `notApplicable` to you (D11).
9. Browser → `/TimeEntry/api/*` or a page's own proxy (`/TimeEntry/Approvals/api`, `/TimeEntry/Categories/api`,
   `/TimeEntry/TeamTotals/api`) → Gateway 5000 → Platform 5057. 7-language l10n (tenant). No inline CSS.
10. Every self-registered page/action/permission comes from the manifest; nothing hand-seeded.
11. **Small-group floor (T4a, TT-3).** No aggregate of other people's time is shown for a (group, ISO week) cell with
    fewer than 3 people; dropped cells are left out of every sum, including the shown total (§5.4 rule 6).

---

## 9. Layout & Shell Contract

- `shell: tenant` → `Layout = "_LayoutTenantShell";` written **explicitly** in every `.cshtml`.
- Routes: `/TimeEntry` (My Timesheet, current week) and `/TimeEntry?week=2026-W40`, `/TimeEntry/Approvals`,
  `/TimeEntry/Approvals/{weekId}`, `/TimeEntry/Categories`, `/TimeEntry/Settings`, `/TimeEntry/TeamTotals` (T4a).
- Nav (manifest `IsNavigationVisible`): `MY_TIMESHEET`, `TIME_APPROVALS`, `TIME_CATEGORIES` and `TIME_SETTINGS`
  visible, each behind its own key (T2b changed the original plan of hiding the last two — §19.3 rows 7 and 10);
  `TIME_APPROVAL_DETAIL` hidden, reached from its list; `TIME_TEAM_TOTALS` visible behind `time-entry.team-totals.read`
  (T4a; key `Nav.Page.TIMETEAMTOTALS`).
  Manifest domain `Human Capital` (→ existing `Nav.Domain.HUMANCAPITAL`). Catalog module, entitlement-gated.
- UAS-001: a user without the page permission gets the single explanation panel, no skeleton, no redirect.
- The timer chip renders in the tenant navbar only when the caller holds `time-entry.timesheets.update` **and** the
  timer is on for their legal entity; otherwise the partial renders nothing.

---

## 10. Backend File Convention

Golden Reference folder/naming, same as MOD-0357 §10:

```text
Features/TimeEntry/
├── Commands/            sealed records, one per file
├── Queries/
├── Handlers/
│   ├── CommandHandlers/ {Verb}{Object}Handler.cs   (no Command suffix)
│   └── QueryHandlers/   Get{Object}{List|ById|Week}Handler.cs
├── Validators/          {Verb}{Object}Validator.cs
├── Services/            TimerService, TimesheetApprovalService, ApproverResolver, TimesheetFinalizer, WeekCalendar, TeamTotalsCalculator (T4a)
├── Adapters/            TaskGatewayAdapter, MeetingGatewayAdapter, OrgGatewayAdapter   (the ONLY place MOD-0024/0357/0288 types appear)
├── Providers/           TimesheetApprovalSourceResolver
├── BackgroundJobs/      TimerMidnightCloseJob, TimesheetDecisionSweepJob (T1), TimesheetReminderJob (T3)
├── SelfRegistration/    TimeEntryManifestProvider.cs
└── TimeEntryModels.cs   ALL DTOs in one file
```

Repositories inherit `TenantRepository<T>`; collections snake_case plural with `time_entry_` prefix; controller thin,
`CustomBaseController`, `[Authorize]` + `[HasPermission]`, `Response<T>`. No new base entity, repository base,
tenant, audit, event or job infrastructure.

---

## 11. Frontend File Contract

- **Categories** — Golden Reference **Slim**, file-for-file from `Views/DevEnablement/GoldenReferenceSlim/`
  (`Index`, `_Filter`, `_DataTable`, `_IndexL10n`, `_CreateEditOffcanvas`, `_DetailsQuickView`, marker class, JS, 7 resx).
  `data_mode: client`, max 50 rows. No delete/bulk-delete action — activate/deactivate instead (D10).
- **Approvals** — DataTable v2 list (`data_mode: server`), read-only, flagged-day badge; row opens
  `/TimeEntry/Approvals/{weekId}` (read-only grid). No edit control anywhere on the approver side (D6).
- **My Timesheet** — **not a DataTable**: a week grid (rows = task/category, columns = Mon…Sun, footer = day totals,
  day target, holiday marker, "outside working hours" marker, 11-hour flag, "too short to count" hint, suggestion
  strip). Status banner (Draft / Submitted — withdraw / Approved / Returned with reason / Correction in progress /
  Outside edit window — ask a time admin). Deliberately outside the Slim/Compact contract; the verifier is not run on
  it (§17 declares the expected skip).
  *January 2027 (§5.5):* while a save, submit, suggestion answer, plan fill or week load runs, the page says what it
  waits for and never deletes typed text without asking (K0, §5.5 P1–P21). The submit box names the empty, short and not-yet-reached days with
  "Back to the week" and "Submit anyway" (K2, J-5). An unreadable duration stays marked in its cell across redraw, day
  change and phone/desktop view (K2). Phone day view: note and holiday name (K4). Task picker: open tasks first, then
  "Finished in the last 4 weeks" (K3).
- **Approval detail, January 2027 (K1)** — category name instead of code (also in the changes list), note as open text,
  day-target row, holiday name or "Half day", correction reason, and below 768 px a day-by-day view with the same facts.
  The confirm box counts the days below target and does not block. Known limit: the bulk approval and the Task Center
  card still show neither rows nor missing days (§20).
- **Settings** — plain form page.
- **Team totals (T4a)** — `Views/TimeEntry/TeamTotals/` (`Index`, `_IndexL10n`, marker class, JS, 7 resx). **Not a
  DataTable**: a week-range picker and two read-only summary tables (task types, categories) with the shown total and
  the line "groups with fewer than 3 people are not shown" when `hiddenGroupCount > 0`. No paging, sorting, filter,
  export, chart or row link; deliberately outside the Slim/Compact contract and not in the frontmatter `screens` list;
  the verifier is not run on it (§17 declares the expected skip). `Layout = "_LayoutTenantShell";` explicitly; a caller
  without the key gets the UAS-001 panel.
- **Timer chip** — navbar partial; shows the running task/category and elapsed time; stop and switch from the chip.

---

## 12. Validation Rules

| Field / action | Rule | Server-side check | Reason code |
|---|---|---|---|
| `TimeEntry.DurationMinutes` | multiple of 15, 15…960 | validator | `TIME_ENTRY_STEP_INVALID` |
| `TimeEntry.LocalDate` | inside the week; ≤ local today (the person's zone, R3); a row already in the draft and unchanged is exempt (§5.6) | handler (provider date) | `TIME_ENTRY_FUTURE_DATE` |
| `TimeEntry` target | exactly one of task/category; task readable by the person; category active | handler via gateway | `TIME_ENTRY_TARGET_INVALID` / `TIME_ENTRY_CATEGORY_INACTIVE` |
| accept a meeting suggestion (K7) | the tenant has the recommended "internal meeting" category; if it exists but is retired → `TIME_ENTRY_CATEGORY_INACTIVE` as today; an unreadable task keeps `TIME_ENTRY_TARGET_INVALID` | handler; the suggestion stays open. Only for the default category (request without a `CategoryCode`, or with the default one); any other unknown code keeps `TIME_ENTRY_TARGET_INVALID` | `TIME_SUGGESTION_CATEGORY_MISSING` |
| day total (manual save) | > 960 refused; > 660 saved and flagged | handler | `TIME_ENTRY_DAY_IMPLAUSIBLE` |
| any write to a week | revision `Status == Draft` **and** (inside the edit window **or** reopened) | handler | `TIMESHEET_WEEK_NOT_OPEN` / `TIMESHEET_WEEK_OUTSIDE_EDIT_WINDOW` |
| submit | ≥ 1 entry; no day > 960; approver resolvable | handler | `TIMESHEET_EMPTY_WEEK` / `TIME_ENTRY_DAY_IMPLAUSIBLE` / `TIMESHEET_NO_APPROVER` |
| submit, missing days (K2, **J-5**) | working days that are empty, below target or still to come are named; **a warning only**, the person may submit | none (page) | — |
| duration text (K2, K9) | unreadable text, or two digits after a point or comma other than 00/25/50/75, is kept in the cell; save, submit, attended, not attended, add selected and plan fill do not start | none (page; the server still checks `DurationMinutes`) | — |
| any page action while another is in flight (K0) | no second request; typed text is kept or input is locked, path by path (§5.5 P1–P21) | none (page; `expectedVersion` still guards the server) | — |
| withdraw | own week, `Submitted`, no decision recorded in MOD-0023 | handler + MOD-0023 read | `TIMESHEET_WITHDRAW_TOO_LATE` |
| correction | reason required; only from an in-force approved revision; one open correction per week | validator + unique index | `TIMESHEET_CORRECTION_REASON_REQUIRED` / `TIMESHEET_CORRECTION_ALREADY_OPEN` |
| reopen (time admin) | reason required; only a `Draft` week older than the edit window | validator + handler | `TIMESHEET_REOPEN_REASON_REQUIRED` / `TIMESHEET_REOPEN_NOT_NEEDED` |
| timer start (control) | task `InProgress` and held by caller, or active category; timer on for caller's legal entity | handler via gateways | `TIMER_TASK_NOT_HELD` / `TIMER_TASK_NOT_IN_PROGRESS` / `TIMER_DISABLED_FOR_LEGAL_ENTITY` |
| legal-entity switch on | reason required | validator | `TIMER_SWITCH_REASON_REQUIRED` |
| company time zone (DL-11) | null or max 64; known to the server **and** IANA | validator → 400 | `TIME_ZONE_INVALID` |
| company time zone, stale version (DL-11) | `expectedVersion` of the row, 0 when there is none | conditional write → 409 | `TIMER_SWITCH_CONCURRENCY_CONFLICT` (same row) |
| a **new** row of a company setting (DL-13) | the company exists, is this tenant's and is active; an existing row is changed without the check | handler via `ITimeEntryOrgGateway` → 404 / 503 | `TIME_COMPANY_NOT_FOUND` / `TIME_COMPANY_CHECK_UNAVAILABLE` |
| meeting suggestion (D8-L, DL-12) | scheduled length ≤ 16 hours, or already accepted | `TimeSuggestionReader`; otherwise not offered, its id → 404 as today | as today for an unknown suggestion |
| any write that needs "today" (DL-11) | the person's zone was read; "no value" uses the tenant's, "could not be read" refuses | handler → 503 | `TIME_LOCAL_DAY_UNAVAILABLE` |
| `WorkCategory.Code` | pattern, tenant-unique, immutable | unique index + validator | `WORK_CATEGORY_CODE_DUPLICATE` / `WORK_CATEGORY_CODE_IMMUTABLE` |
| `WorkCategory` label | `LabelText` or `LabelResourceKey` | validator | `WORK_CATEGORY_LABEL_REQUIRED` |
| MOD-0023 reject of a timesheet | comment non-empty (definition option) | MOD-0023 reject path | MOD-0023's own validation code |
| every write | `expectedVersion` | conditional write | `TIMESHEET_CONCURRENCY_CONFLICT` |
| team totals `fromWeek` / `toWeek` (T4a) | `fromWeek` required; both ISO 8601 week keys (`2026-W40`) | validator → 400 | `TEAM_TOTALS_WEEK_INVALID` |
| team totals range (T4a) | `toWeek >= fromWeek`; 1…13 weeks | validator → 400 | `TEAM_TOTALS_RANGE_INVALID` |
| team totals `toWeek` (T4a) | not after the caller's current ISO week, in the zone of the caller's company (R3) | handler (provider date) → 400 | `TEAM_TOTALS_FUTURE_WEEK` |
| team totals caller (T4a) | caller has a primary seat (the team root) | handler via `ITimeEntryOrgGateway` → 409 | `TEAM_TOTALS_NO_PRIMARY_SEAT` |
| team totals completeness (T4a) | only when the pull reports `Failed > 0`: after a re-read, no member week in the range is still waiting (`Submitted` with a decision, or `NeedsTotals`) | handler via `ITimesheetFinalizer` → 503 | `TEAM_TOTALS_DECISIONS_PENDING` |

Timer → draft: segments are summed per task-or-category per local day; the sum is rounded to the nearest 15 minutes
(ties up); a sum under 8 minutes writes no row and the grid shows "too short to count" (A2).

---

## 13. Failure Path to Verify

- **Two timer starts for one person at the same instant** (two tabs, two tasks) → exactly one running segment in
  Mongo; the second request completes as a switch or returns 409, never a second running row (partial unique index).
- **Transition replayed** (same `TaskTransition.Id` observed twice) → one segment, not two.
- **Hook failed** (timer write threw after the task committed) → task transition stands; the next read reconciles:
  a running segment on a task that is no longer `InProgress` or no longer held by the person is closed at the
  invalidating transition's time, `StopReason = Reconcile`.
- **Task deleted / became unreadable while its timer runs** → closed at read time, `Reconcile`.
- **Timer left running overnight, jobs disabled** → any read after local midnight returns the segment closed at
  local midnight with `LocalMidnight`; the next morning's first page load shows the one-time banner.
- **Page read after midnight, then the midnight job** → the read closes the segment, the job finds nothing running and
  sends no e-mail (D3; T-49).
- **Legal entity switch turned off with timers running** → those segments close at switch time, `SwitchedOff`;
  manual entry still works. **No switch row** → timer refused; task Start still succeeds.
- **Timer minutes land on a day of a submitted/approved week** → segment kept, no draft row written, the person
  sees "time outside an open week — request a correction"; never silently dropped, never auto-added.
- **Write to a submitted week / a week older than the edit window** → 409 with the reason code, nothing written.
- **Future date / 20-minute step / 17 hours in a day** → 400 with the reason code, nothing written.
- **Day of 12 hours** → saved, submitted, flagged to the approver; not refused.
- **Empty week submitted** → 409 `TIMESHEET_EMPTY_WEEK`.
- **Withdraw after the approver decided** (approved but not yet finalized, or rejected) → 409
  `TIMESHEET_WITHDRAW_TOO_LATE`; the finalizer applies the decision.
- **No approver resolvable** (no primary seat, chain vacant to the top, pool empty) → 409 `TIMESHEET_NO_APPROVER`;
  the week stays Draft; **never auto-approved**.
- **Resolved approver is the person** (self-reporting seat, delegated back to them) → walked past on resolution;
  if MOD-0023 still records the person as the approver, the finalizer refuses to finalize and flags the week.
- **Reject without a comment** (Task Center card or approvals page) → refused by MOD-0023 (definition option).
- **Correction rejected** → the correction returns to Draft; the original stays approved and in force; totals
  unchanged.
- **Finalizer runs twice for the same approval** → same `TaskTimeTotal` values (recomputation), segments already
  minimised stay minimised, one audit entry per effective change.
- **Concurrency** (two saves of one week) → 409, "the record changed meanwhile; reload and retry".
- **Unauthorized** — missing key → 403; approver opens a week not routed to them → 404; another tenant → 404, no
  metadata; approver reads a draft → 404 (D11).
- **Typing while a save is in flight (K0)** → the typed value stays, the page says it is not saved yet, the next save
  writes it with the new version; never "Saved" alone.
- **Typing while a week loads (K0)**, also after the browser's back/forward → input is locked and says why; a failed
  load opens the input again on the old week.
- **Browser Back while a submit or "add selected" is half-way (K0)** → the week does not change; the next step goes to the week
  the chain started in.
- **Note typed but not applied, then another cell is changed (K0)** → the note is still in its field.
- **Unreadable duration in one cell, another cell changed, save or submit pressed (K2)** → no request; text, mark and
  the other value stay.
- **`8.30` typed (K9)** → not read as 8:15; the cell stays invalid and the page proposes `8:30` or `8,5`.
- **"Attended" pressed before the categories are installed (K7)** → `TIME_SUGGESTION_CATEGORY_MISSING`, nothing
  written, the suggestion stays and can be accepted after the install.
- **Company, seat or settings unreadable (DL-11)** → no silent fall-back to the tenant's zone: 503, nothing written, the
  week is shown locked with the reason; a timer already running keeps running (§5.6).
- **Timer read fails after a stop (DL-11)** → the segment is closed, the answer is success, a warning is logged (§5.6).
- **Two starts meet and the setting cannot be read in the second pass (DL-11)** → 409 `TIMER_CONCURRENCY_CONFLICT`, not "nothing was
  changed": the old timer is already closed, the timer of the other start runs (§5.6).
- **Setting for a company that does not exist (DL-13)** → 404, no row. **Company service down (DL-13)** → a new row: 503, no row; an
  existing row is still changed.
- **Three-day meeting accepted in the calendar (D8-L)** → no suggestion on any day; nothing is written.
- **Company time zone changed while a timer runs (DL-11)** → the segment keeps its day and zone and closes at that zone's
  midnight.
- **Tenant country empty** → the working calendar is not asked, weekends and holidays count as working days and the
  missing-day list is wrong; prevented by setup step 2 (§19.5), not by code.
- **Team totals (T4a)** — the refusals (403, 400, 409) write nothing because they come before the pull; the other
  cases may let the pull finalize a decided week, which is the existing D7 write:
  - no `time-entry.team-totals.read` (including a tenant admin or SuperAdmin whose roles do not carry it) → 403 from
    the API, UAS-001 panel on `/TimeEntry/TeamTotals`, no skeleton, no redirect;
  - `fromWeek=2026-40` or missing → 400 `TEAM_TOTALS_WEEK_INVALID`; `toWeek` before `fromWeek` or 14 weeks → 400
    `TEAM_TOTALS_RANGE_INVALID`; `toWeek` after the current week → 400 `TEAM_TOTALS_FUTURE_WEEK`;
  - caller without a primary seat → 409 `TEAM_TOTALS_NO_PRIMARY_SEAT` (no team can be resolved; no empty "zero" report);
  - a group with 2 people in a week → that cell is absent from the group, the shown total and every range that
    includes the week; `hiddenGroupCount` counts a group with no kept cell;
  - a team of fewer than 3 people → 200 with empty lists, never a single person's figure; `hiddenGroupCount` counts the
    groups they had approved minutes in (0 when they had none);
  - a reporting cycle in the position data → the walk ends (visited set), 200, no timeout;
  - a member's week approved in MOD-0023 but not yet finalized, jobs off → finalized by the pull, then counted; a week
    still undecided → not counted;
  - the pull reports `Failed > 0` and a decided week is still waiting afterwards (MOD-0023 read fails, the finalizer
    refuses or throws) → 503 `TEAM_TOTALS_DECISIONS_PENDING`, no totals, page shows the sentence and "Try again"; if
    nothing is waiting any more after the re-read → 200 with complete totals;
  - a role carrying the key has several members → each member sees only their own subtree; a member without reports
    gets empty lists (team of one, floor);
  - tenant B holds the same user ids and week keys (its own position and document ids) → none of tenant B's positions,
    assignments or minutes enter tenant A's totals.

---

## 14. Authorization Convention

```text
Policy:     [Authorize]   (tenant user)
Permissions (PKS-001, 3 segments, namespace time-entry owned by MOD-0280):
  time-entry.timesheets.read        own timer, weeks, suggestions
  time-entry.timesheets.update      own drafts, timer, submit, withdraw, correction request
  time-entry.approvals.read         approvals page: submitted weeks routed to the caller
  time-entry.weeks.reopen           time admin: reopen a week older than the edit window, with reason
  time-entry.categories.manage      category catalogue
  time-entry.settings.manage        time-admin pool, legal-entity timer switch and time zone, weekly reminder switch
  time-entry.team-totals.read       T4a — ExplicitGrantOnly (D11); team totals of the caller's subtree (§5.4)
  time-entry.person-reports.read    T4b — ExplicitGrantOnly (A7); every access logged via IDataExportAuditWriter
Decisions:  MOD-0023's own platform.workflow.tasks.approve / .reject (unchanged)
```

- `manage` and `reopen` are Tier-3 actions registered by this pack (PKS-001 §5).
- Module attribution: non-service namespace → module `time-entry` (`PermissionModuleAttribution.cs`); the manifest
  `ModuleCode: "time-entry"` says the same. Scope Tenant (no `/Platform/…` route).
- The two report keys are minted **with** their endpoints, not before: `time-entry.team-totals.read` in T4a (DL-6),
  `time-entry.person-reports.read` in T4b (DL-7). Their enrolment in `ExplicitGrantOnlyPermissions.cs` was a **CT
  prerequisite listed in T1** (§23) and is done (§7), so no manifest can publish them into the entitlement sync first
  (the BL-392 lesson).
- T4a (§5.4): actor = a user whose role carries the key, by convention the dedicated tenant role "Ekip toplamı
  görüntüleyici" (TT-6, not enforced), through a deliberate, audited role grant — never by a
  default template, the entitlement sync or the full-catalog path (AuthService has no per-user grant; §5.4 rule 1,
  TT-6); scope = the caller's own primary-seat
  subtree, resolved server-side — the request names no person, position or unit, so the caller cannot widen it. The
  route has no record id, so the "another tenant → 404" form does not arise; tenant isolation is the data rule that
  only the caller's tenant's positions, seats and weeks are read (`TenantRepository<T>`), proven by §17 T-33.
- Visibility (D11): the person sees all of their own; the approver sees **submitted** weeks routed to them, never
  drafts, never another team's; nobody sees who is running a timer; a team-totals holder sees floor-protected
  aggregates of approved weeks only, never a person (T4a).

Notification events (manifest-declared, codes renamed in T3 — the platform's event/template key rule
`^[a-z0-9]+(\.[a-z0-9]+)*$` refuses a hyphen; permission keys stay `time-entry.*`): `timeentry.week.submitted`,
`timeentry.week.approved`, `timeentry.week.rejected`, `timeentry.week.withdrawn`, `timeentry.timer.autoclosed`,
`timeentry.week.reminder`, `timeentry.meeting.minutesconflict`.

### 14.1 Roles to set up (F-8; measured in the code 2026-12-25, live roles not read)

Roles add up; one person may hold several.

| Role | Own keys | Extra keys for the lists on its pages |
|---|---|---|
| Employee | `time-entry.timesheets.read`, `time-entry.timesheets.update` | none |
| Approver (managers and pool members) | Employee + `time-entry.approvals.read` + `platform.workflow.tasks.approve`, `platform.workflow.tasks.reject` | none |
| Time admin (at least two people) | `time-entry.settings.manage`, `time-entry.weeks.reopen` | `platform.positions.read` (pool position), `mdm.legal-entities.read` (company list) |
| Category admin | `time-entry.categories.manage` | none |

- Without the two list keys the Settings page opens with a warning: no position can be picked, companies have no names.
- An approver without the two `platform.workflow.tasks.*` keys sees the week but cannot decide; submit does not check
  this. The two keys also apply to other workflow approvals, so they go only to people who really decide.
- A pool member needs the Approver role, not Time admin. Nobody approves or reopens their own week.
- **Granted by the system:** when the module is opened for a tenant, `Admin` gets all six `time-entry.*` keys of T1–T3
  and `Viewer` gets `timesheets.read` and `approvals.read`. They cannot be revoked by hand (409): take the person out of
  the role instead. The workflow keys and the two list keys do not come with the module.

### 14.2 Audited Events (AUD-001)

Every command below is path **a**: `IAuditableCommand` + `IAuditMetadataProvider`, written by the shared audit behaviour with the outcome.
The table covers what the handler decides: success and the handler's own refusals. What ends earlier (validator, permission check)
belongs to the shared pipeline, not to this module, and is not part of this table. The names were read in the code on 2026-12-26. **Measured:** the tests see the entry at a fake
audit receiver. **Not measured:** that it reaches the real store (`audit_events`); AUD-001 §8-(3) asks for three records shown on `dev`.

The event name is the command name; the object and the changed fields come from each command's `IAuditMetadataProvider`.

| Area (object) | Commands |
|---|---|
| Weeks and entries (`TimesheetWeek`, `TimesheetWeekRevision`) | `SaveTimeEntries`, `CorrectCapturedTimeEntry`, `SubmitTimesheetWeek`, `WithdrawTimesheetWeek`, `RequestTimesheetCorrection`, `DiscardCorrectionDraft`, `ReopenTimesheetWeek`, `FinalizeTimesheetDecision` |
| Timer (`TimerSegment`) | `StartTimer`, `StopTimer`, `UndoTimerSwitch`, `ApplyTaskTransitionToTimer`, `CloseTimersAtLocalMidnight`, `ReconcileOrphanTimer`, `MinimiseTimerSegments` |
| Meeting suggestions (`TimeSuggestion`) | `AcceptTimeSuggestion`, `DismissTimeSuggestion` |
| Categories (`WorkCategory`) | `CreateWorkCategory`, `UpdateWorkCategory`, `ActivateWorkCategory`, `DeactivateWorkCategory`, `InstallRecommendedWorkCategories` |
| Settings (`TimeEntrySettings`, `LegalEntityTimeSetting`) | `UpdateTimeEntrySettings`, `SetLegalEntityTimerSwitch`, `SetLegalEntityTimeZone` (person, company, old and new value) |
| Reads (T4b, DL-7) | every read is logged (D11) |

DL-12…DL-14 add no command.


---

## 15. Gateway / API Routing Decision

```text
Decision: gateway change REQUIRED → Control Tower (protected path). Needed before T2 goes live; T1 does not need it.
```

Routes needed in `gateway/Diten.ApiGateway/ocelot.json`, placed before any catch-all, next to the `/api/v1/meetings`
pair (:1678-1703):

| Upstream | Downstream | Host | Methods |
|---|---|---|---|
| `/api/v1/time-entry` | `/api/v1/time-entry` | `localhost:5057` | GET, POST, PUT, PATCH, DELETE, OPTIONS |
| `/api/v1/time-entry/{everything}` | `/api/v1/time-entry/{everything}` | `localhost:5057` | GET, POST, PUT, PATCH, DELETE, OPTIONS |

One prefix on purpose: on extraction the pair is re-pointed to the new service and nothing else changes.

---

## 16. Acceptance Criteria (per decision; each maps to a test in §17)

The boxes below are not an acceptance record. What is proven for each criterion, and what is not, is in §19.7; the
acceptance commit of each slice is in §27.

### Governance
- [ ] Identity `MOD-0280-FU01`, parent `MOD-0280`; both preflights exit 0 (reproduce at T1 start).
- [ ] No file in `services/Diten.HcmService/**`, `services/Diten.HumanCapitalService/**`, `Features/Meetings/**`,
      AuthService, `ocelot.json` or PPM paths changes in T1.
- [ ] Outside `Features/TimeEntry/**`, T1 changes exactly the enumerated edits of §5.1.

### D1 — placement (ADR-004)
- [ ] All nine collections carry the `time_entry_` prefix; every document has `TenantId`; every person record also has
      `UserId` (the two lists are in §2.4); no document carries an Employee id.
- [ ] Source guard: no type from `Features/Tasks`, `Features/Meetings` or `Features/TenantOrganization` is referenced
      under `Features/TimeEntry/` outside `Adapters/`.

### D2 — timer
- [ ] Task `Start`/`Resume` by the holder starts the holder's timer on that task; the same transition id twice → one
      segment.
- [ ] Start/stop timer controls on an `InProgress` task never create a `TaskTransition` and never change `Lifecycle`.
- [ ] Starting a timer on task B while A runs stops A (`Switch`) and returns an undo token; undo stops B and starts a
      new segment on A from now (no backdating).
- [ ] `Waiting`, `SubmittedForReview`, `Completed`, `Cancelled`, `Released`, `Returned`, `Reassigned`, or any write
      that leaves `InProgress` / changes the holder, stops the timer.
- [ ] Mongo holds at most one `IsRunning` segment per (tenant, user) under concurrent starts.
- [ ] T1 projection: `TimerState` is `running` only for the reader's own running item, `inactive` for the reader's
      own other `InProgress` items, `notApplicable` otherwise; `paused` is never emitted (BL-237); the `timeEntries`
      block is present exactly when `timeTracking` is declared.

### D3 — forgotten timer
- [ ] A segment never spans local midnight (the zone the segment started in): the job **or** the first read after midnight closes it at
      00:00 local.
- [ ] Minutes outside the day's working window are counted in `OutsideWorkingMinutes` and flagged on the grid.
- [ ] When the **midnight job** closes the timer, **at most one** notification goes out for that person-day, normally
      shortly after local midnight (the job runs every 15 minutes). The segment is marked **before** the send, so a crash
      in between loses the e-mail and never sends two (N6). When a **page read** closes it first, no e-mail is sent, also not by a later job run: the person is
      looking at the page and the banner tells them. None when jobs are off.
- [ ] Timer output is written only as draft rows, with the A2 rounding and the 8-minute floor.

### D4 — record shape and minimisation
- [ ] An entry has date + minutes + task-or-category + source; the screen and the pack state "effort allocation, not
      a statutory working-time record".
- [ ] After approval every segment of that week has `StartedAtUtc == null`, `StoppedAtUtc == null`,
      `MinimisedAtUtc != null`, its duration intact, **no document deleted**, one audit entry for the minimisation.

### D5 — period and lifecycle
- [ ] Week = ISO week of the person's local date (R3); 15-minute steps; future dates refused; > 960 min/day refused on save
      and blocks submit; > 660 min/day flagged to the approver; writes only in Draft and inside the edit window
      (current + 4 previous weeks) unless reopened with a reason (server-checked).
- [ ] Empty week cannot be submitted; submit locks; the person can withdraw until the approver's decision is
      recorded; approve locks; reject needs a comment (MOD-0023) and returns to Draft with the reason visible.
- [ ] Correction = new revision with mandatory reason, through approval again; the original stays approved and in
      force until the correction is approved, then becomes `Superseded`.
- [ ] Every state change writes an audit entry via `AuditBehavior` / `IAuditableCommand`.

### D6 — approver
- [ ] Candidates = holders of the primary seat's `ReportsToPositionId`, resolved and stored at submit; vacant →
      next level up; the person is never a candidate; none found → time-admin pool; pool empty → submit refused.
- [ ] The approval runs as a MOD-0023 instance with those `CandidatePrincipalIds` on a definition with "comment
      required on reject"; no local approve path exists.
- [ ] The approver can reject but has no edit endpoint or control.

### D7 — SpentHours
- [ ] After approval, `TaskTimeTotal.ApprovedMinutes` equals the sum of in-force approved entries for the task;
      MOD-0024's projection, work report, export and remaining-estimate read that value via `ITaskSpentTimeSource`.
- [ ] Submitted-not-approved minutes are returned separately and never added to the approved figure.
- [ ] Only the finalizer writes `time_entry_task_totals`; replaying it writes the same values; it runs on week read,
      on the approvals page and in the sweep job.
- [ ] Preflight query (read-only) run and its result recorded before T1 merges:
      `db.task_items.countDocuments({ SpentHours: { $exists: true, $ne: 0 } })` — expected 0.

### D8 — meetings
- [ ] No entry is created from a meeting without the person's action.
- [ ] After an accepted meeting ends, the person's week shows one suggestion at scheduled duration (at most 16 hours, D8-L) with
      "attended / did not attend"; declined or pending invitations produce nothing.
- [ ] Minutes `Present` → "confirmed by minutes" badge; `Absent`/`Excused` → an unaccepted suggestion disappears, an
      accepted row is flagged to the person only; a minutes correction changes the result on the next read.
- [ ] D8L-1 (DL-12) A meeting of exactly 16 elapsed hours gives a suggestion of 960 minutes, also on the night the clocks change.
- [ ] D8L-2 (DL-12) A meeting of 16 hours and 1 minute, and one over three days, give none; accept and dismiss with their id answer
      404 and write nothing.
- [ ] D8L-3 (DL-12) A meeting from Sunday 22:00 to Monday 02:00 gives 240 minutes on Sunday, in the old week only.
- [ ] D8L-4 (DL-12) A longer meeting accepted before this rule keeps its row and its suggestion, also with the flag when the
      minutes say absent.
- [ ] D8L-5 (DL-12) A 2-hour meeting is accepted, then made 20 hours long: the row keeps its 120 minutes, a second accept answers 409.

### D9 — calendar plan
- [ ] "Fill from plan" returns ghost values only; nothing is written until the person accepts a row; ghost values
      appear only for (date, task) cells with no timer segment and only for dates ≤ local today; accepted rows carry
      `Source = Plan`.

### D10 — categories
- [ ] Categories are tenant-scoped, deactivated not deleted, carry `CountsAsWork`; labels come from
      `LabelResourceKey` (7 languages) or `LabelText`; there is no free-text "Other"; leave/absence cannot be created
      as a category; holidays show read-only on the grid from the working calendar.

### D11 — visibility
- [ ] No endpoint returns another person's draft, running timer or segments; the approver sees submitted weeks
      routed to them only; both report keys are explicit-grant only (T4a, T4b) and per-person report reads are
      access-logged (T4b).

### D12 — switch
- [ ] With no setting row (any country) or the switch off, timer endpoints refuse with
      `TIMER_DISABLED_FOR_LEGAL_ENTITY`, the task Start still succeeds without a timer, the chip is absent, manual
      entry works; switching on requires a reason and is audited.

### D13 — working hours
- [ ] The grid's day target comes from `IWorkingHoursProvider` (`TargetMinutes`), not from the 09:00–18:00 window; a
      half-day holiday shows half the target; `TaskCalendarGuardTests` stays green.

### T4a — team totals (§5.4, DL-6)
- [ ] Without `time-entry.team-totals.read` `GET /api/v1/time-entry/team-totals` answers 403 and
      `/TimeEntry/TeamTotals` draws the UAS-001 panel (no skeleton, no redirect); no default template, entitlement sync
      or full-catalog path gives the key (enrolment guarded by `AccountKindTests`); when a role carries it, each member
      sees only their own subtree (T-28).
- [ ] The team is the caller plus every user whose active primary assignment is on the caller's primary seat or any
      position below it, at any depth; a sibling unit, a holder attached only by a secondary seat, a person whose
      primary assignment ended (only a secondary seat left) and a member of another subtree are not counted; a
      reporting cycle reachable from the caller's seat ends the walk (T-29; TT-5, owner 2026-11-11).
- [ ] Only in-force `Approved` revisions count; Draft, Submitted (undecided), Superseded and correction-draft
      revisions, timer segments and suggestions add nothing; a week MOD-0023 approved but not yet finalized counts
      after the request with jobs off; a refused range writes nothing, because the range is checked before the pull
      (T-30, T-34).
- [ ] A (group, ISO week) cell with fewer than 3 people is absent from its group, from `shownTotalMinutes` and from
      every range that includes that week; a group with no kept cell is not listed and is counted in
      `hiddenGroupCount`; a cell with 3 people is shown; a team of fewer than 3 people never yields a figure (T-31).
- [ ] No response field carries a user, person, position or unit id or name, a headcount, a percentage, a rank or a
      score; the serialized response contains none of the seeded user ids or display names; groups come in fixed
      order (task type code, category `SortOrder`), not by minutes (T-32, with T-22).
- [ ] Tenant B with the same user ids and week keys (own position and document ids) adds no position, assignment, week
      or entry to tenant A's totals; each of the four tenant filters on that path is proven on its own (T-33).
- [ ] If a member week in the range is decided in MOD-0023 but still not applied after the pull and its re-read, the
      answer is 503 `TEAM_TOTALS_DECISIONS_PENDING` with no totals and the page offers "Try again"; partial totals are
      never shown as complete; an application interrupted after the approval write is completed by the next request
      (T-38).
- [ ] One request finalizes a waiting week with one `finalize` audit entry; concurrent requests each answer either
      correct totals (200, computed from entries) or 503 `TEAM_TOTALS_DECISIONS_PENDING`, never partial totals, and leave one week state and one
      `TaskTimeTotal` value; an approved correction replaces the original in the totals (T-37).
- [ ] Bad week key, reversed range, 14 weeks and a future `toWeek` → 400 with `TEAM_TOTALS_WEEK_INVALID` /
      `TEAM_TOTALS_RANGE_INVALID` / `TEAM_TOTALS_FUTURE_WEEK`; caller without a primary seat → 409
      `TEAM_TOTALS_NO_PRIMARY_SEAT`; none of these refusals (nor a 403) runs the pull or writes anything (T-34).
- [ ] The manifest declares `time-entry.team-totals.read` and the nav-visible page `TIME_TEAM_TOTALS` behind it; it
      still does not declare `time-entry.person-reports.read`; the controller gains exactly one `team-totals` route,
      `GET`, and no `export` route (T-35).
- [ ] `Views/TimeEntry/TeamTotals/Index.cshtml` writes `Layout = "_LayoutTenantShell";`; the TeamTotals resx and the
      new `Err*` keys share one key set across 7 languages; `Nav.Page.TIMETEAMTOTALS` is in all 7 `SharedResource`
      files; no `style=` attribute in the new views (FG-003); `Help.TIMETEAMTOTALS.*` exists in all 7
      `PageHelpResource` files and the help ledger gains no row (T-36).

### January 2027 — K0–K9 (§5.5; DL-8, DL-9, DL-10)

**K0 — typed text is never deleted without asking (T-39; paths P1–P21 of §5.5)**
- [ ] K0-1 Text typed into another cell while a save is in flight stays, **also when the person has not left that cell**;
      "Saved" does not stand alone; the second save writes it. The same for a note and a corrected duration not yet applied.
- [ ] K0-2 The same cell typed again keeps the last text, without leaving the cell; focus and caret do not move.
- [ ] K0-3 Two quick clicks on "Save draft" send one request.
- [ ] K0-4 While a submit, withdraw, correction, discard, attended, not attended, **add selected**, **copy previous week** or
      plan fill runs, nothing can be typed until the last answer of the chain; the submitted week holds exactly the values
      on screen.
- [ ] K0-5 The second save goes with the new version and is not refused as a conflict.
- [ ] K0-6 While a week loads (previous, this week, next, back/forward, reload) durations, notes, corrected durations and
      row adding are locked and the reason is visible; the new week opens the input. Of two overlapping loads the last
      requested wins.
- [ ] K0-7 A failed save keeps everything typed; a failed load opens the input again with the old week's rows.
- [ ] K0-8 Every other redraw (P12–P16) keeps text still being typed, side-panel text and the correction reason. This
      includes the categories or the timer arriving after the week on first open. After P7–P11 the side-panel text is there again.
- [ ] K0-9 An answer or a next step never touches another week: copied rows, plan values, save, submit and suggestion
      answers stay with the week they were started in.
- [ ] K0-10 The page asks before typed text goes: another side panel, "Close", "Cancel" of the reason, clearing a duration
      that has a note, changing the week, browser Back; closing the page raises the browser's own warning. "No" keeps all.
- [ ] K0-11 After a refused save or submit (409 "the week changed meanwhile", 409 "timer time could not be moved into the draft", 503) the typed text stays, the
      buttons open again, and the message says what to do: for the changed week "copy what you typed, then reload"; for the other two
      "try again". Reloading with unsaved text asks first.

**K1 — the approver sees what they approve (T-40)**
- [ ] K1-1 The category name shows for a typed name, a recommended category (translation key only) and a retired one; a
      recommended name follows the language.
- [ ] K1-2 A person with only `time-entry.approvals.read` sees the category name.
- [ ] K1-3 The note is readable without hovering; HTML in it does not run.
- [ ] K1-4 The target row is empty on a holiday and half on a half day; 1 January shows its name, a half day shows "Half
      day" only.
- [ ] K1-5 A correction shows its reason and the changed rows together.
- [ ] K1-6 At 375 px rows, notes and targets are visible and the page does not scroll sideways (seen on a real phone).
- [ ] K1-7 Another tenant's week answers 404 (unchanged). A category name comes from the caller's tenant only, also when
      another tenant uses the same code.
- [ ] K1-8 The confirm box counts the days below target, in plain text, and does not block the approval.

**K2 — missing days and unreadable durations (T-41; J-5)**
- [ ] K2-1 On Friday 2027-01-08 with Thursday and Friday empty, both are named and the week can still be submitted.
- [ ] K2-2 Submitted on Wednesday 2027-01-06, the two remaining days are named as "not here yet".
- [ ] K2-3 Weekends and full holidays are not named; a half day counts with half the target.
- [ ] K2-4 The count includes values on screen that are not saved yet.
- [ ] K2-5 With "abc" in one cell and another cell changed, "Save draft" sends nothing; "abc", its mark and the other
      value stay. The same for submit, attended, not attended, **add selected** and plan fill.
- [ ] K2-6 A redraw, day change or phone/desktop change keeps the text and the mark; after the fix the save goes through. An
      unreadable duration counts as unsaved: changing the week asks, closing the page raises the browser's warning.

**K3 — finished tasks (T-42)**
- [ ] K3-1 A task finished on 2027-01-05 is in the list on 2027-01-08 and can be saved.
- [ ] K3-2 Finished on the first Monday of the window: in the list; one day earlier: not (the person's local day, R3: for a person of a Madrid company the Madrid day, also when the tenant is on Istanbul). A task
      finished before the window but with time recorded in it stays, as today.
- [ ] K3-3 A task the person can no longer read is not in the list.
- [ ] K3-4 At the limit of 50 open tasks come first; a finished task left out is found by search. Each task appears once.
- [ ] K3-5 On the page the finished tasks stand under their own heading, below the open ones; an answer with 50 rows shows
      "type to search"; an answer without the new field (older Platform) shows one group and no heading. The
      same in the select2 list the person really sees, on opening and after a search.
- [ ] K3-6 Neither another tenant's finished task nor one assigned to somebody else is offered, also when the caller may
      read it.

**K4 — phone (T-43)**
- [ ] K4-1 At 375 px a note can be written, saved and seen again after a reload; focus returns to its button.
- [ ] K4-2 1 January shows its name, a half day shows "Half day" (also in the desktop grid); the Arabic layout holds (seen on a real phone).

**K5 — written help (T-44)**
- [ ] K5-1 "?" opens **its own** help on all five pages (the approval detail does not open the list's help).
- [ ] K5-2 All 7 languages are filled; no button that does not exist is described.
- [ ] K5-3 The text says: how to type a duration (`8:30` or `8,5`, not `8.30`); "Withdraw" for a forgotten day and
      "Request correction" after approval; an approved week stays valid until its correction is approved; a wrong
      "attended" keeps at least 15 minutes; a week fully on leave need not be submitted; if the approver left, withdraw
      and submit again; hours on a holiday are not an overtime calculation; the pool needs someone besides the top manager;
      the company's time zone decides "today" and where the week begins; the time of a meeting longer than 16 hours is typed by hand.

**K6 — one row per task (T-45)**
- [ ] K6-1 Adding a task that already has a plan row goes to that row, says so and the save succeeds; timer and meeting
      rows stay separate.

**K7 — right reason (T-46)**
- [ ] K7-1 Without the category "attended" answers `TIME_SUGGESTION_CATEGORY_MISSING`; the suggestion stays and is accepted
      after the install. A retired category keeps today's answer; another unknown code keeps `TIME_ENTRY_TARGET_INVALID`.

**K8 — first click (T-47)**
- [ ] K8-1 Typing a duration and pressing "Save draft" straight away sends one request on one click; the same for submit.

**K9 — no guessing (T-48)**
- [ ] K9-1 `8.30`, `1.30`, `2.30`, `8.45` (also with a comma) and `8.30sa` are refused; `8.80` is refused with the
      general text, without proposing "8:80". `1,25`, `8.50`, `8.75`, `8.00`, `8.3`, `1,5`, `8:30`, `90dk` are read.
- [ ] K9-2 The refused text stays as an unreadable duration (K2); the meeting-duration correction field follows the same rule.

### Company time zone (§5.6; DL-11)

**Settings (T-50)**
- [ ] CZ-1 `Europe/Madrid` is saved for a company and read back; `null` removes it. A value the server does not know, and
      one that is not IANA (`Turkey Standard Time`, `UTC+3`), answer 400.
- [ ] CZ-2 A row written before DL-11 is read; its timer switch is unchanged.
- [ ] CZ-3 Changing the time zone leaves `TimerEnabled`, `ChangedAtUtc`, `ChangedByUserId` and `Reason` as they are and
      closes no running timer; changing the switch leaves the time zone as it is. A row first created by the time zone answers
      `changedAtUtc: null` and the page shows its "never" text, not a date.
- [ ] CZ-4 Without `time-entry.settings.manage` 403; another tenant's row is neither shown nor changed; a stale version 409.
- [ ] CZ-5 The audit entry names the person, the company, the old and the new value.
- [ ] CZ-6 The settings page shows the zone and when it was last changed, never a name or an id; an empty one says the
      tenant's time applies; 7 languages, same placeholders in each. For a zone that was never changed no date is shown.

**Writes (T-51)**
- [ ] CZ-7 When the zone cannot be read, save, submit, correction, accept, dismiss, reopen, timer start and timer undo answer 503
      `TIME_LOCAL_DAY_UNAVAILABLE` and write nothing; a timer running before a refused start or undo is still running after
      it. When a lost race had already closed it, the answer is 409 `TIMER_CONCURRENCY_CONFLICT`: the old one is closed, this request starts none, and the winner's timer runs. Withdraw, discard of a correction draft and the approver's week view still answer. The page
      shows a week loaded in that state locked and says why; after a refused save the week is not reloaded and the typed text stays.
- [ ] CZ-8 In that state a timer can be stopped; its instants are **not** cleared and its draft row is written by the next save.
      With a failed seat or setting read the stop still answers success and a warning is logged, and `GET /timer` does not
      answer 200 with `timerEnabled: false`.
- [ ] CZ-9 After the zone moved west, a week whose rows are unchanged is saved although a row now lies in the future; a new
      or changed row on that day is refused with `TIME_ENTRY_FUTURE_DATE`, also when a timer row with the same day, target and
      minutes is in the draft.
- [ ] CZ-10 At the same instant (Sunday 22:30 UTC) the Istanbul person's current week is the new one and the Madrid person's
      the old one; each edit window moves with its own person.
- [ ] CZ-11 A running timer closes at midnight of the zone it started in; after a change of the company's zone or of the
      person's primary seat its day and zone are unchanged.

**Company check and conflict text (§5.7; DL-13, T-53)**
- [ ] CK-1 A new row for an unknown company, another tenant's company or an inactive one answers 404 with one and the same body, in both
      commands; no row is in the store.
- [ ] CK-2 The company service cannot be reached, or refuses the caller: 503, no row.
- [ ] CK-3 An existing row is changed while the company service is down and when its company is no longer active; the check
      is not called.
- [ ] CK-4 A real company of the caller's tenant is saved as before; a stale version stays 409, also when there is no row yet, and then the
      company service is not asked.
- [ ] CK-5 A conflict on the time zone or on the switch shows the neutral text in 7 languages; the two new codes have their own text; the
      old "timer setting" sentence is in none of them. The text for "cannot be checked" says: try again, and if it stays, ask the administrator.
- [ ] CK-6 Two first writes for the same company at once: one row is saved, the other request answers 409.
- [ ] CK-7 A refused save of the reminder switch puts the switch back and shows the same text in the notice line and as an `error` pop-up.

**Timer text (§5.7; DL-14, T-54)**
- [ ] ST-1 A timer action refused because the zone cannot be read tells the person to reload and check the timer, on both pages and in 7
      languages; "nothing was changed" is not said there. Week actions keep their text.

### l10n / platform links
- [ ] All TimeEntry resx sets share one key set across 7 languages; `Nav.*` keys present in 7 `SharedResource` files;
      mock-timer keys gone from all 7 `WorkCenterNextIndex` files.
- [ ] The 10-row platform-links table (§19.3) is filled with measured values at the end of T2.

---

## 17. Test Expectations

HTTP-level (TestHost, as `TaskAssignmentWriteGuardHttpTests`) against **real Mongo** for every index-dependent rule;
every guard gets a sabotage run (remove the rule, see red, restore, see green) recorded in the WP report. For DL-6
(T-28…T-38) and for DL-8…DL-10 (T-39…T-48) this is a done condition: each named sabotage is executed as written, its red output (test name + failing
assertion line) goes into the acceptance evidence, and a sabotage that stays green blocks acceptance (§5.4).

| # | Decision | Test | Sabotage |
|---|---|---|---|
| T-01 | D1 | Source-scan guard: `Features/TimeEntry` outside `Adapters/` references no MOD-0024/0357/0288 repository or collection | add one reference → red |
| T-02 | D2 | Start task (holder) → one running segment; replay the same transition → still one | drop the `StartTransitionId` unique index → red |
| T-03 | D2 | **Race:** 20 parallel `POST /timer/start` for one user, alternating two tasks → Mongo `count(IsRunning == true) == 1` | drop the partial unique index → red |
| T-04 | D2 | Each stop transition kind (7) closes the timer; timer controls create no `task_transitions` row | skip one kind in the observer → red |
| T-05 | D2/D11 | Team-scope projection of a subordinate's running task says `notApplicable` to the manager | project the holder's state → red |
| T-06 | D3 | Segment started 23:30 local, read at 00:10 with jobs **off** → closed at 00:00 local, `LocalMidnight` | remove the read-time close → red |
| T-07 | D3/D5 | **DST week boundary:** the person's zone `Europe/Zurich` (no company zone set, so the tenant's); timer 2026-10-25 00:30 → 03:30 local (25-hour Sunday) = 240 min on 2026-10-25 in `2026-W43`; a segment started Sunday 23:30 closes at Monday 00:00 local and stays in `2026-W43` | compute the date in UTC → red |
| T-08 | D5 | ISO week-year: an entry on 2027-01-01 lands in `2026-W53` | use calendar-year week → red |
| T-09 | D5 | Submitted week → 409; future date → 400; 20-minute step → 400; day > 960 → 400; day of 700 → saved + in `FlaggedDates`; empty week submit → 409 | remove each server check → red |
| T-10 | D5 | Correction: original stays `Approved`/in force while the correction is Draft/Submitted; on approval original → `Superseded`, totals recomputed | flip the original on submit → red |
| T-11 | D5 | Every command in §3.2 produces one audit entry | remove `IAuditableCommand` from one → red |
| T-12 | D6 | Resolver matrix: direct manager · vacant manager seat → next level · self-reporting seat → skip self · no chain → pool · empty pool → 409 | return the person as candidate → red |
| T-13 | D6 | MOD-0023 instance started with the stored candidates; idempotent on re-submit | — |
| T-14 | D7 | Approve → `ApprovedMinutes` = sum; run the finalizer twice → same values; submitted minutes returned separately | increment instead of recompute → red on replay |
| T-15 | D7 | Work report `SpentHours` and projection `effort.spent` equal the approved total | read `TaskItem.SpentHours` → red |
| T-16 | D8 | Accepted + ended → one suggestion; minutes Absent → gone; accept then correct minutes to Absent → row flagged, only for the person | store the badge instead of deriving → red after correction |
| T-17 | D9 | Fill-in writes nothing; skips cells with segments; skips future dates; accepted row `Source = Plan` | write on GET → red |
| T-18 | D10 | Deactivate keeps history readable; no delete endpoint; duplicate code 409; recommended set resolves labels in 7 languages | — |
| T-19 | D11 | Approver GET on a Draft → 404; other tenant → 404; no endpoint lists other users' timers (route inventory test) | expose drafts → red |
| T-20 | D12 | Legal entity with no setting row → timer refused, task Start OK, manual entry OK; switch on without reason → 400 | default on → red |
| T-21 | D13 | Half-day holiday → half target; window unchanged | treat half day as full → red |
| T-22 | Z-4 | No response DTO field named or computed as a ratio of recorded to estimate/target (reflection scan) | add a `%` field → red |
| T-23 | D4 | Approve → segments of that week minimised (instants null, durations kept), document count unchanged, audit entry written | delete instead of clear → red on count |
| T-24 | A6 | Withdraw while pending → Draft, MOD-0023 instance cancelled; withdraw after approve (before finalization) → 409 | allow withdraw regardless → red |
| T-25 | A9 | Week 5 back → 409 outside window; time-admin reopen with reason → editable until submitted; reopen without reason → 400 | skip the window check → red |
| T-26 | R5 | Reject a timesheet approval with an empty comment → refused by MOD-0023; a task approval (option off) still rejects without a comment | enforce globally → task test red; skip enforcement → timesheet test red |
| T-27 | A2 | Segments 3 + 4 min same task/day → no row, "too short"; 7 + 8 min → 15; 22.5 min → 30 | truncate instead of round → red |
| T-28 | T4a | (a) Platform HTTP: caller without the key → 403; with the key → 200. (b) Explicit-grant path (AuthService, existing guards, no AuthService change): `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Users/AccountKindTests.cs:67` asserts the key is in `ExplicitGrantOnlyPermissions.Keys`, and `DefaultRolePermissionTemplateTests` proves the mechanism on sibling keys (a key in that list reaches no default role, SuperAdmin included); the time-entry key rides the same list. The DL-6 WP re-runs both. (c) Live (E3, done condition): a tenant admin with the module entitlement whose roles do not carry the key → 403. (d) Web: page without the key renders the UAS-001 panel only. (e) Multi-member role: role R carries the key and holds manager M (team of 4 with approved weeks) and member P (no reports) → M gets M's subtree totals; P gets 200 with empty lists (team of one, floor); neither sees the other's team | (a) drop `[HasPermission]` from the action → red; (b) remove `TimeEntryTeamTotalsRead` from `ExplicitGrantOnlyPermissions.Keys` → `AccountKindTests` red (sabotage run in the DL-6 WP's own worktree, reverted); (d) render the skeleton for a caller without the key → red; (e) take the subtree root from the first holder of the key in the role instead of the caller's own seat → P's request returns M's team totals → red |
| T-29 | T4a / TT-1, TT-2, TT-5 | Adapter-level Mongo test on `TeamMembersAsync` (its output, the member set, is asserted directly). Org fixture: caller M → A, B; A → A1 (three levels); sibling S outside; X holds a secondary seat under M with primary seat elsewhere; Y's primary assignment has ended and Y holds only a secondary seat under M. Members = {M, A, B, A1}. Cycle case: M's own position is written straight to the repository with `ReportsToPositionId = A1` (M → A → A1 → M, reachable from M by the downward walk; MOD-0288 refuses this on its own write path — `PositionReferenceGuard` — so the case stands for legacy or imported data) → same members, 200 within the test timeout | walk direct reports only → A1 missing → red; drop the caller → red; count secondary seats → X present → red; use the D6 `seats[0]` fallback → Y present → red; remove the visited set → the cycle case does not finish within its timeout → red |
| T-30 | T4a / D11, D7 | Fixture built only through production commands (save → submit → MOD-0023 approve → finalizer), range W…W+1, all on category C unless named. **W (3 people):** P1, P2, P3 in-force approved 120 min each; P1 also has revision 1 with 300 min, `Superseded` by an approved correction. **W+1 (3 people, none in force):** P1 Draft 60, P2 Submitted-undecided 60, P3 approved 90 with an open correction draft of 30 (P3's 90 is the only in-force minute in W+1, so that cell has 1 person and is dropped). **Category D in W (3 people):** P4, P5, P6 Submitted, approved in MOD-0023 and waiting, 60 each, jobs off. Expected: C = 360, D = 180 | drop **both** `Status == Approved` and `InForce` from the week read → C = 360 + 300 (P1 revision 1) + 240 (W+1 cell now 3 people) = 900 → red; skip the pull → D absent instead of 180 → red |
| T-31 | T4a / TT-3 | Group with 2 people in W40 → not listed, `hiddenGroupCount == 1`, not in `shownTotalMinutes`; 3 people → listed; group with 3 people in W40 and 1 in W41: total for W40–W41 equals the total for W40; a team of 2 people with approved minutes → empty lists, `hiddenGroupCount` = their group count; a team with no approved minutes → empty lists, `hiddenGroupCount == 0` | apply the floor to the range sum instead of per week → the W40–W41 assertion red; floor `< 2` → red; show a group whose only cells were dropped → the 2-person-team assertion red |
| T-32 | T4a / §8 item 7 | Reflection scan of the `TeamTotalsDto` tree: no property whose name contains `UserId`, `Person`, `Position`, `Unit`, `Email`, `DisplayName`, `Count` (except `weekCount`, `hiddenGroupCount`, `countsAsWork`), `Percent`, `Ratio`, `Rank`, `Score`, `Share`; serialized response contains no seeded user id or display name. Order fixture (every cell 3 people): task type `A_TYPE` 3 × 20 = 60 min, `B_TYPE` 3 × 200 = 600 min; categories with `SortOrder` 1 = 60 min, `SortOrder` 2 = 600 min → order `A_TYPE`, `B_TYPE` and `SortOrder` 1, 2 | add a `PersonCount` property → red; sort by minutes descending → `B_TYPE` first → red |
| T-33 | T4a / tenant | (a) End to end: tenant A and tenant B share user ids and week keys, each with its own position, assignment, week and entry document ids (a shared collection refuses a duplicate `_id`) → A's totals equal A's seed exactly. (b) Four filter-isolation fixtures, each built so that **only one** tenant filter separates the tenants (cross-tenant references that production writes never create, written straight to Mongo). Each puts its foreign 50 minutes on category C in week W, where three tenant-A members already hold 100 min each (C = 300, 3 people, so the floor never hides the change): **positions** — a tenant-B position reporting to A's root, with a **tenant-A** primary assignment of user W on it (W has tenant-A approved weeks); **assignments** — a **tenant-B** primary assignment of user Z on A's position A1 (Z has tenant-A approved weeks, no tenant-A assignment); **weeks** — a tenant-B approved in-force week of an A member with `TotalsAppliedAtUtc` set (so it is never pulled as `NeedsTotals`), plus **tenant-A** entries whose `TimesheetWeekId` is that tenant-B week; **entries** — tenant-B entries whose `TimesheetWeekId` is an A member's tenant-A approved week. With all filters on, none of these adds minutes | each sabotage removes exactly one filter, turns its own fixture red (C = 350 instead of 300) and leaves the others green. Where it is applied: positions and assignments are read through the shared `TenantRepository<T>.GetAllAsync`, which is **not** edited — the test registers, for that run only, a decorator of `IPositionRepository` (resp. `IPositionAssignmentRepository`) whose `GetAllAsync` reads the collection without the tenant filter, and removes it afterwards → W (resp. Z) counted; `ListForTeamTotalsAsync` (new T4a method) — its tenant filter removed in that method only, reverted → the tenant-A entries of the tenant-B week counted; `ListByWeekIdsAsync` — a test-only decorator of the entry repository dropping the tenant filter for that run → the tenant-B entries counted |
| T-34 | T4a | Setup: a member's `Submitted` week whose MOD-0023 decision is **approved and waiting** for finalization; a spy around `ITimesheetDecisionPuller` counts calls. Requests: `fromWeek=2026-40` → 400 `TEAM_TOTALS_WEEK_INVALID`; reversed range and 14 weeks → 400 `TEAM_TOTALS_RANGE_INVALID`; next week → 400 `TEAM_TOTALS_FUTURE_WEEK`; with the tenant on UTC and the clock at Sunday 22:30 UTC, the week that starts that Monday is accepted for a caller of an Istanbul company and refused for a caller of a Madrid company; caller without a primary seat → 409 `TEAM_TOTALS_NO_PRIMARY_SEAT`; caller without the key → 403. After each: pull calls = 0; the waiting week still `Submitted` with its `Version` unchanged; no `TaskTimeTotal` written; no new `finalize` audit entry. A valid request afterwards → pull calls = 1 and the week is `Approved` | move the pull before the range check → pull call count and week status red; remove each check → its case red; find the week in the tenant's zone → the Istanbul caller is refused, red |
| T-35 | T4a | `TimeEntryManifestProviderTests` (the three assertions listed in §5.4): key and page `TIME_TEAM_TOTALS` (nav visible, `RequiredPermission` = the key) declared; `time-entry.person-reports.read` not declared. New reflection test in `TeamTotalsHttpMongoTests` (the pattern of `TimerHttpMongoTests` "Every_timer_route_is_the_callers_own…"): controller routes whose template starts with `team-totals` = exactly one, `GET`, with no parameter named like user, person, position or unit; no route template on the controller contains `export` | declare the person-reports key → red; add a `team-totals/export` route → red |
| T-36 | T4a / l10n / help | RESX parity ×7 for `TeamTotalsIndex` and the new `Err*` keys; `NavManifestL10nGuardTests` (`Nav.Page.TIMETEAMTOTALS`); view scan: `Layout = "_LayoutTenantShell"` present, no `style=`; page help: `frontend/Diten.Web/tests/page-help-ledger.test.js` and `page-help-rule-contract.test.js` green with `TIMETEAMTOTALS` carrying `Help.TIMETEAMTOTALS.Purpose` in all 7 `PageHelpResource` files and no ledger row | delete the `ar` copy of one TeamTotals key → parity red; delete the `Layout` line → view scan red; delete `Help.TIMETEAMTOTALS.Purpose` from the `ar` file → the ledger test finds a manifest page without 7-language help and without a ledger row → red |
| T-37 | T4a / D7 concurrency | Fixture (every asserted cell ≥ 3 people), week W: **category C** — P2, P3, P4 in-force approved 60 min each; **task K** (`TaskItemId` set, task type `A_TYPE`) — P2, P3, P4 30 min each in the same approved weeks, totals already applied (`TaskTimeTotal(K).ApprovedMinutes = 90` before the test); **P1's week** — 60 min on C and 90 min on task K, approved in MOD-0023 and waiting. Finalizing P1's week makes `TaskTimeTotal(K) = 180` (the finalizer writes task totals only for rows with a `TaskItemId`, `TimesheetFinalizer.cs:337`). Expected response: C = 240, `A_TYPE` = 180. (a) One request → C = 240, `A_TYPE` = 180, `TaskTimeTotal(K) = 180`, exactly 1 `finalize` audit entry for P1's week. (b) Deterministic interleaving with two test barriers (a week-repository decorator and a task-total-repository decorator): request 2 reads the waiting set and its finalizer re-reads P1's week (still `Submitted`), then is held before its approval write; request 1 writes the approval and is held before the `TaskTimeTotal` write; request 2 is released → its approval write conflicts (`FINALIZE_THREW`), its re-read finds P1's week `NeedsTotals` → **503 `TEAM_TOTALS_DECISIONS_PENDING`, no totals in the body**; request 1 is released → 200 with C = 240, `A_TYPE` = 180; a third request → 200 with C = 240, `A_TYPE` = 180; `TaskTimeTotal(K) = 180`; P1's week `Approved` / `InForce` once, `ApprovedAtUtc` / `ApprovedByUserId` equal to MOD-0023's decision; 2 `finalize` audit entries (request 1 succeeded, request 2 failed); both barriers' counters assert they were reached exactly once. (In this case request 2 holds the consumed-event claim; request 1 takes the duplicate path, re-reads the week still `Submitted` and applies it.) **Third case (consumed-event duplicate), a separate run:** request 4 starts **before** the approval: its finalizer reads P1's week `Submitted` and the decision, then a test decorator of `IConsumedEventRepository` holds it at `TryStartAsync` (`ConsumedEventStore` is sealed; this is the same stopping point, before the claim); request 1 claims the store, writes the approval and is held before the `TaskTimeTotal` write; request 4 is released → `Duplicate` → its fresh read finds the week `Approved` → no-op, `Failed == 0` → **200 with C = 240, `A_TYPE` = 180** while `TaskTimeTotal(K)` is still 90 at that instant; request 1 is released → `TaskTimeTotal(K) = 180`; each barrier counter = exactly 1. (c) Correction (category rows only): P1 revision 1 approved with 600 min, correction revision 2 with 480 min approved in MOD-0023 and waiting; P2, P3 in-force approved 100 min each in the same cell → after the GET revision 1 is `Superseded`, revision 2 `Approved` / `InForce`, C = 680 | (a) read the totals before the pull → C = 180 and `A_TYPE` = 90 → red; send `FinalizeTimesheetDecisionCommand` twice per waiting week → 2 audit entries → red; (b) return 200 with the totals read so far when `Failed > 0` → request 2 answers 200 instead of 503 → red; read the totals before the pull → request 1's body C = 180 / `A_TYPE` = 90 → red; (c) drop **both** `Status == Approved` and `InForce` → revision 1 counted, C = 1280 → red |
| T-38 | T4a / pull failure | Fixture (every asserted cell ≥ 3 people), week W: **category C** — P2, P3, P4 in-force approved 60 min each; **task K** (`TaskItemId` set, task type `A_TYPE`) — P2, P3, P4 30 min each in the same approved weeks, totals already applied (`TaskTimeTotal(K).ApprovedMinutes = 90` before the test); **P1's week** — 60 min on C and 90 min on task K, approved in MOD-0023 and waiting. Finalizing P1's week makes `TaskTimeTotal(K) = 180` (the finalizer writes task totals only for rows with a `TaskItemId`, `TimesheetFinalizer.cs:337`). Expected response: C = 240, `A_TYPE` = 180. Each fault is a test decorator with a call counter. (a) A fake MOD-0023 decision reader that fails for one request (its failure counter > 0 in that request, no further failures after clearing), and separately a finalizer that throws on the approval write (counter = exactly 1) → 503 `TEAM_TOTALS_DECISIONS_PENDING`, body without totals, `TaskTimeTotal(K)` still 90; puller log carries `OUTCOME_READ_FAILED` / `FINALIZE_THREW`; fault cleared → 200 with C = 240, `A_TYPE` = 180, `TaskTimeTotal(K) = 180`. (b) Interrupted after the approval write — P1 also has one closed timer segment on task K in W (`StartedAtUtc` / `StoppedAtUtc` set): the `TaskTimeTotal` write for K throws once (counter = exactly 1) → P1's week `Approved` with `TotalsAppliedAtUtc == null` (`NeedsTotals`), `TaskTimeTotal(K)` still 90 → 503; fault cleared → next request → `TaskTimeTotal(K) = 180`, `TotalsAppliedAtUtc` set, P1's segment minimised (`StartedAtUtc` / `StoppedAtUtc` null, `MinimisedAtUtc` set), 200 with C = 240, `A_TYPE` = 180. (c) A puller decorator reports `Failed = 1` although P1's week was applied (as a concurrent request would) → nothing waiting at the re-read → 200, C = 240. Web: the 503 shows the bridged sentence and "Try again", no table | (a) return 200 with the totals read so far when `Failed > 0` → 200 with C = 180 / `A_TYPE` = 90 instead of 503 → red; (b) pass only `Submitted` weeks to the pull → on the retry P1's week is not pulled, `Failed = 0`, no re-read, the answer is 200 (C = 240 from the entries), but `TaskTimeTotal(K)` stays 90 instead of 180 and `TotalsAppliedAtUtc` stays null → red; (c) answer 503 on every `Failed > 0` without the re-read → 503 instead of 200 → red |
| T-39 | K0 | `time-entry-page.test.js`, answers held back by a hand-released promise: K0-1…K0-11, at least one case per path P1–P21. K0-11 has its own sabotages: keep the buttons locked after a refusal; show "reload" without "copy what you typed"; drop the question before the reload. **Typing is measured in two ways:** with `change`, and with text set in the focused field plus `input` only, **no `change`**; then text, focus and caret are read. Side-panel fields and the correction reason are typed the second way. P9 is held at the save, at the first reload, at each meeting and at the last reload. P14 releases the week first, then categories, then timer. **The pinned week of P3–P11 has its own fixture:** the lock refuses a week change, so through the page these runs would stay green. While an answer is held, the test puts another week (key, version, rows) straight into the page state through the existing test seam `TimeEntryPage.state()`, past the lock. Then every later request of the chain, the last reload included, must name the week it started in, a write also that week's version; copied rows and plan values must not appear on the other week. **P3, P7 and P8:** these chains reload the week after the save, and `load` writes key, version and rows of the page state anew; so in these runs the held reload answer of the starting week must **not** replace the week the test put there (K0 rule: an answer for another week is dropped). Only then does "read the current week in the second step" turn red. **The lock is measured apart from it:** during each chain P3–P11 the week buttons and browser Back load no other week | every run of the sabotage column P1–P21 in §5.5, each alone → red; besides: drop the double-click check; allow the week change while a chain P3–P11 runs, one run for the buttons and one for browser Back; clear the typed values after a failed save; **read only values that sent `change`** → the no-`change` cases turn red while the others stay green |
| T-40 | K1 | HTTP + Mongo: three category kinds, caller with only `approvals.read`, correction reason. **Tenant, 404 — three separate fixtures** (the handler asks three tenant-bound reads in a row, so one shared fixture stays 404 when a single bound is gone; same pattern as T-33, cross-tenant links written straight to Mongo): **week** — a tenant-B week whose instance id has an open approval task and an assignment snapshot in tenant A naming the caller; **approval task** — a tenant-A week and a tenant-A snapshot, but the approval task is tenant B's; **snapshot** — a tenant-A week and a tenant-A task, but the snapshot is tenant B's. All three → 404. **Tenant, category** — two rows of the week, so the result does not depend on insert order: code `X` exists in both tenants with different names and **tenant B's record is inserted first** → only tenant A's name is in the answer; code `Y` exists **only in tenant B** and is used on a tenant-A row → no name in the answer, the page shows the code. Web: name order, note as text, target row, the day view is drawn with the same facts, confirm sentence. **Not measurable in the page test** (no CSS layout there): K1-6 is looked at on a real phone, the screenshot goes into the evidence | ignore the translation key; drop retired categories; put the note back into `title`; drop the correction reason; do not draw the day view; remove the target row; print the code in the changes list; make the confirm box block. Tenant: a test-only decorator drops exactly **one** bound per run — `ITimesheetWeekRepository.GetByIdAsync`, the approval-task `ListByInstanceIdsAsync`, the snapshot `ListByIdsAsync`, the category read — and turns only its own fixture red |
| T-41 | K2 | Pure day calculation in `time-entry-core.test.js`; invalid cell across save, submit, suggestion, plan fill, redraw, day change in `time-entry-page.test.js` | count the weekend; skip days still to come; count only saved values (K2-4); drop the invalid text from the state; remove the check from one action at a time: save, submit, "attended", "not attended", "add selected", plan fill (six runs); do not count the unreadable text as unsaved: one run for the week change, one for closing the page |
| T-42 | K3 | HTTP + Mongo. **Existing assertion changes on purpose:** `TimeEntryT2aReadHttpMongoTests.cs:267` `Assert.DoesNotContain(ownDone, ids)` splits into "inside the window: listed" and "outside: not listed". Added to the fixture, all finished inside the window: a **tenant-B** task assigned to the same user id; a task assigned to **somebody else** that the caller created (so may read) and has no time on. Neither is offered. A task of the caller finished inside the window whose read is refused by a test-only decorator of `ITaskReadAccessPolicy` (the real rule always lets the assignee read) is not offered either. Page (`time-entry-page.test.js`): heading, order below the open tasks, "type to search" at 50 rows, one group without a heading for an answer lacking the new field. **The same four are measured on what select2 gets:** a stand-in for `jQuery.fn.select2` catches the settings, and the test feeds server answers through `transport` and `processResults`. The look of the real list is checked in the browser try-out | drop the date bound; drop the read check in the new finished-task read → the refused task appears; drop it in the existing recorded-time read → `recentHidden` appears; drop the tenant bound of the finished-task read (test-only decorator) → the tenant-B task appears; drop its assignee bound → the other person's task appears; put finished before open; stop removing duplicates; page: do not draw the heading; do not print "type to search"; draw the heading when the field is missing; **remove the grouping from `processResults` only** → the native-list cases stay green, the select2 case turns red |
| T-43 | K4 | Page test of the drawn day view: note written, saved, re-read, focus back on the button; holiday name and "Half day", also in the desktop grid. **Not measurable there:** the 375 px and Arabic layout is looked at on a real phone, the screenshots go into the evidence | remove the note from the day view; print "Holiday" instead of the name |
| T-44 | K5 | Help ledger and rule-contract tests; the detail page renders help code `TIMEAPPROVALDETAIL` | delete one step in one language; add text without removing the ledger row; drop the detail page's help code |
| T-45 | K6 | Plan row + "Task row" for the same task → one row, save succeeds | look at manual rows only |
| T-46 | K7 | HTTP + Mongo: no category → new code, suggestion open; install → accepted; another unknown code → `TIME_ENTRY_TARGET_INVALID`. Existing expectations for an **unreadable task** stay | put the old code back; answer the new code for every unknown category; delete the `core.js` mapping |
| T-47 | K8 | Type and click in one go → one request; the button is the same element before and after. Plus a try-out in a real browser | open the button only on leaving the cell; redraw the footer buttons |
| T-48 | K9 | Table of spellings in `time-entry-core.test.js` (existing cases unchanged), cell behaviour in `time-entry-page.test.js` | remove the rule → 8:15 comes back; refuse every two-digit spelling |
| T-49 | D3 (F-1) | **Before the timer is switched on anywhere; not part of DL-8…DL-10; own slice and approval, §20:** timer left running, page read at 00:10, then the midnight job → segment closed once at 00:00, no e-mail, banner shown | let the read send the e-mail → red; let the job send for a segment a read closed → red |
| T-50 | R3 / DL-11 | HTTP + Mongo and `time-entry-t2b-admin.test.js`: CZ-1…CZ-6. The company has its timer **on** and one timer is running | bind the new endpoint to the switch command → the timer closes, red; let the switch command rebuild the row → the zone is gone, red; drop the IANA check; require the field on old rows; drop the permission, the tenant filter and the version condition, one run each; drop the old value from the audit; return the stored `ChangedAtUtc` for a row created by the time zone → year 0001, red; delete one language key; remove one placeholder in one language; show a date for a zone that was never changed; print `timeZoneChangedByUserId` in the cell |
| T-51 | R3 / DL-11 | HTTP + Mongo, `time-entry-page.test.js`, reason-code bridge test: CZ-7…CZ-11. Tenant on **UTC**, one person in an Istanbul company and one in a Madrid company; for the zone the test provider answers `ZoneSource = Unreadable`; a test-only decorator that throws is put on the seat and setting reads of `IsEnabledForAsync` and on the seat read of reopen, never on the provider. In the start and undo runs **another timer is running** and is still running after the 503. One run: withdraw, discard and the approver's view succeed | take the check out of one handler at a time: save, submit, correction, accept, dismiss, reopen, timer start, timer undo (eight runs); remove the catch around the seat read of reopen; move the zone read behind the close of the running timer → the old timer is stopped, red; turn a failed seat or setting read into "timer off" → no 503, red; let `LoadAsync` throw → withdraw, discard and the approver's view fail, red; treat "cannot be read" as "week not writable" → the segment instants are cleared, red; drop the exemption → the unchanged week is 400, red; drop the source from the exemption match → a new manual row beside a timer row is saved, red; exempt every row → the new row is saved, red; use the tenant's zone for the edit window; close the running timer in today's zone; delete the `core.js` mapping; remove the catch in `StopTimerHandler` (seat and setting, two runs); let `IsEnabledForAsync` answer `false` on a failed read; answer 503 after a lost race that already closed the old timer → red (the run also asserts that exactly one timer, the winner's, is running) |
| T-52 | D8-L / DL-12 | HTTP + Mongo: D8L-1…D8L-5; the 16-hour bound also as a pure rule in `TimerRulesTests` | drop the bound → 960 minutes are offered, red; use `>=` → exactly 16 hours is gone, red; compare after rounding → 16 h 1 min is offered, red; apply the bound to accepted ones too → the flag is gone, red; split at midnight → D8L-3 red; measure by the wall clock → on the night the clocks change the bound is wrong, red; hide it in the list only → accept still works, red |
| T-53 | DL-13 | HTTP + Mongo with a stand-in company service that answers yes, no, inactive, another tenant's and "down", and counts calls: CK-1…CK-4 and CK-6 for both commands. Page and bridge tests: CK-5, CK-7 | drop the check, one run per command; call the validator from the handler, past the port → the guard is red; ask before the version is looked at → a stale first write is 404, red; leave the old sentence in one language → red; answer the loser of CK-6 with success; write before the check; treat "down" as "yes" and as "no", two runs; ask for existing rows too → the switch cannot be turned off while the service is down, red; delete a `core.js` mapping; delete one language key; drop the pop-up of CK-7 |
| T-54 | DL-14 | Page tests of both pages: ST-1 | My Timesheet: give the timer the week text again; Task Center (it has no mapping for this code today and shows its general text): delete the new mapping → the general text is back, red; delete one language key |

Plus: build PASS (Platform, Web, gateway once routed); `verify_datatable_page.py --area TimeEntry --module Categories
--reference slim` and `--module Approvals` (the grid page and the T4a Team totals page are expected to be skipped by
the verifier — declared here, before the run); RESX parity PASS ×7; `NavL10nContractTests` green; browser smoke of the whole loop (start task →
timer → stop → draft → submit → approve in Task Center → task effort shows the approved figure) with a **second real
user** as approver.

---

## 18. Ready-for-dev Checklist

- [x] Every §25 question answered by CT (2026-09-29).
- [x] Every §26 conflict resolved or accepted by CT; placement recorded in ADR-004.
- [x] HCM `domain-config.md` In-Scope Modules lists this pack with the deviation; HCM `README.md` lists it.
- [x] Golden Reference Slim read for Categories; frontmatter complete; `Layout = "_LayoutTenantShell"` per file (§9).
- [x] Validation rules per field (§12); ≥ 4 failure paths (§13 lists 22 for T1–T3, plus the T4a and January 2027 groups); permission list + policy + actor type (§14).
- [x] Gateway routing decision explicit (§15, CT prerequisite for T2).
- [x] Acceptance criteria testable and mapped to tests (§16 ↔ §17).
- [x] Slicing approved by CT (§23).
- [ ] **DL-6 acceptance:** every sabotage in §17 T-28…T-38 executed, red output (test name + failing assertion line)
      recorded in the acceptance evidence; none stayed green (§5.4 done condition).
- [ ] **DL-8…DL-10 acceptance:** every sabotage in §17 T-39…T-48 executed, red output recorded, none stayed green (§5.5
      done condition).
- [ ] **DL-11 acceptance:** every sabotage in §17 T-50 and T-51 executed, red output recorded, none stayed green (§5.6
      done condition); S-1 answered or a dated deviation recorded (§25).
- [ ] **DL-12 acceptance:** every sabotage of T-52 executed, red output recorded, none stayed green (§5.7 done condition).
- [ ] **DL-13 acceptance:** the same for T-53; S-1 answered or a dated deviation recorded (§25); three audit records shown on `dev` (§14.2).
- [ ] **DL-14 acceptance:** the same for T-54; before the timer is switched on anywhere.
- [ ] **Go-live:** the ten setup steps and the trial of §19.5 passed; the legal answers of §22 written down.
- [ ] **Per slice, before its code:** the CT prerequisites in §23 done; for T2 the connect-module-to-workcenter
      deliverables (field mapping §19.2, capability list, action list, permission keys vs `RequiredActionPermissions`,
      one real item end-to-end).

---

## 19. Implementation Notes

### 19.1 Timer mechanics (D2, D3)

- **Start** — two doors, one service: (a) the observer sees `Started`/`Resumed` with `ActorUserId == current holder`
  and the timer is on for the holder's legal entity → start on that task (switching any other running segment);
  (b) `POST /timer/start` on a task the caller holds in `InProgress`, or on an active category.
- **Stop** — state-based, not kind-based: after any observed write, if the holder's running segment points at this
  task and the task is no longer `InProgress` or no longer held by that person, stop it. This also covers
  `TaskTransitionKind.Unknown` writes.
- **Switch** — stop the running segment (`Switch`), start the new one, return `{switchToken}` valid for 60 s.
- **Midnight** — segments are cut at local midnight (the zone the segment started in); after midnight, at most one notification ("your timer ran
  until midnight — check yesterday"; N6) if the job closed it, or the banner if a page read closed it first (D3). No automatic continuation after midnight (shift work is out of scope).
- **Reconcile** — on every timer or week read, the running segment is checked against the task gateway.
- **Draft rows** — per task-or-category per local day: sum segment durations, round to nearest 15 (ties up), skip
  under 8 minutes (A2).

### 19.2 Task Center field mapping (connect-module-to-workcenter §2)

| Value in MOD-0280 | What the Task Center shows | When absent |
|---|---|---|
| reader's running segment on this task | `timerState: running` (T1), chip + card stop control (T2) | `inactive` (own, InProgress) / `notApplicable` (anything else, other people's items) |
| `timeTracking` capability (T1) | timesheet card on the task detail | not declared — card not drawn (no "0 h" card) |
| `timeEntries` block (T1): reader's draft minutes, approved total, submitted total | card figures | block omitted with the capability |
| `effort.spent` (existing `taskContext` block) | approved total ÷ 60 | 0 until a week with this task is approved — shown as "no approved time yet", not "0 h" |
| actions `startTimer` / `stopTimer` (T2) | card buttons | withheld when the switch is off, the task is not the reader's, or not `InProgress` |

`timeEntries` is already declared by the WC-1 contract (`fixture-contract.js:200`) and only not emitted by the
backend — the same situation MOD-0357 S1 met with `relatedRecords`; emitting a declared block is not a new contract
field (R10).

### 19.3 Platform links table (filled with measured values at the end of T2)

| # | Link | Planned value | Measured at the end of T2 (2026-09-30, WP-UI-TIME-ENTRY-ADMIN-01) |
|---|---|---|---|
| 1 | Module catalog | `time-entry`, self-registered catalog module, `IsTenantAssignable: true`, `IsBaseline: false` (entitlement-gated, A4) | Manifest: `ModuleCode: "time-entry"`, `IsTenantAssignable: true`, `IsBaseline: false`. Dev catalog: `platform_module_catalog` row `ModuleCode: "TIME-ENTRY"`, `Domain: "HUMANCAPITAL"`, `Status: 1`, `IsTenantAssignable: true` |
| 2 | Domain | `Human Capital` → `Nav.Domain.HUMANCAPITAL` (exists) | `Domain: "Human Capital"` → `Nav.Domain.HUMANCAPITAL` present in all 7 `SharedResource` files (`NavManifestL10nGuardTests` green) |
| 3 | Page actions | Categories: create/update/activate/deactivate; Settings: update; My Timesheet: submit/withdraw/correct; Approvals: reopen (time admin) | Manifest: MY_TIMESHEET 11 · TIME_APPROVALS 1 (REOPEN) · TIME_APPROVAL_DETAIL 0 · TIME_CATEGORIES 5 · TIME_SETTINGS 2 = **19**; dev `platform_module_page_action_descriptors` = 19 |
| 4 | Permission keys | §14 (6 in T1, 1 in T4a, 1 in T4b) | 6 `time-entry.*` keys in `diten_auth_v3.permissions`; T4 keys not minted. Task Center timer actions carry `time-entry.timesheets.update` (`TaskWorkItemProvider.RequiredActionPermissions`); decisions carry MOD-0023's own `platform.workflow.tasks.approve/.reject` |
| 5 | Audit | every §3.2 command incl. minimisation; T4b report reads via `IDataExportAuditWriter` (T4a adds no command) | 24 / 24 commands under `Features/TimeEntry/Commands` are `IAuditableCommand`; T2b adds no command. **T3 (2026-09-30, WP-TIME-ENTRY-REMINDERS-01):** still 24 / 24 — T3 adds no command; the reminder switch rides `UpdateTimeEntrySettingsCommand`, whose audit metadata now carries `weeklyReminderEnabled` (T3-08). E-mails are system events, not commands: their trail is `time_entry_notification_marks` + `notification_dispatches` |
| 6 | Notifications | §14 events, templates ×7 | **T3 (2026-09-30):** 7 events in the manifest, all `Active`, codes `timeentry.week.submitted/approved/rejected/withdrawn/reminder`, `timeentry.timer.autoclosed`, `timeentry.meeting.minutesconflict` (hyphen removed: the platform key rule `^[a-z0-9]+(\.[a-z0-9]+)*$` kept the `time-entry.*` codes Draft and refused them at dispatch); **49** templates (7 × 7) in `NotificationTemplateSeed.cs`; measured in a disposable mongod (T3-07): the production sync makes the 7 `Active`, and the real line sends 7 e-mails, `Status: Sent`, locale `tr`, no `{{` left. Dev before deploy (read-only): 5 `time-entry.*` definitions, all `Status: 0` (Draft), 0 `timeentry.*` templates, 0 dispatches — the 5 old rows stay as orphaned Draft after deploy (never dispatched) |
| 7 | Nav | `Nav.Module.TIMEENTRY`, `Nav.Page.MY_TIMESHEET/TIME_APPROVALS/TIME_CATEGORIES/TIME_SETTINGS` ×7 | Keys (the bridge normalises codes): `Nav.Module.TIMEENTRY`, `Nav.Page.MYTIMESHEET`, `.TIMEAPPROVALS`, `.TIMECATEGORIES`, `.TIMESETTINGS` ×7. Visible: MY_TIMESHEET, TIME_APPROVALS, TIME_CATEGORIES, TIME_SETTINGS, each behind its own key; TIME_APPROVAL_DETAIL hidden. CT re-measured after the lane redeploy (2026-09-30, `0df2c057c`): `platform_module_page_descriptors` `IsNavigationVisible` true for MY_TIMESHEET, TIME_APPROVALS, TIME_CATEGORIES, TIME_SETTINGS, false for TIME_APPROVAL_DETAIL; the sidebar shows the four under Human Capital › Zaman Çizelgesi |
| 8 | KVKK / DSG | §22; privacy notice text is the tenant's, the product shows the "not a statutory record" line | My Timesheet shows the "effort allocation, not a statutory working-time record" line; Settings shows the Swiss §22 warning above the switch list; no per-person export (approvals list declares none — T4b with `IDataExportAuditWriter`) |
| 9 | Onboarding | recommended category install; time-admin pool position; per-entity switch review (all off by default) | Categories: "Install recommended" (5 codes, labels ×7); Settings: pool position picker + every legal entity listed OFF until switched on with a reason. **T3:** Settings shows the weekly reminder switch, OFF by default (no row or no field = off), saved with the versioned settings command; the job additionally needs `EnabledJobs["Diten.Platform.MOD-0280.TimesheetReminderJob"]`. Dev data (read-only, before deploy): 0 settings rows, 0 with `WeeklyReminderEnabled: true`, no `time_entry_notification_marks` collection yet |
| 10 | Self-registration | manifest + completeness test green | `TimeEntryManifestProviderTests` green (nav set asserted: 4 visible pages, each with a `time-entry.*` key) |

Read-only Mongo queries used (dev, 2026-09-30):
`db.platform_module_catalog.find({ModuleCode:/time/i})` (→ `TIME-ENTRY`), `db.platform_module_page_descriptors.find({ModuleCode:"TIME-ENTRY"})`,
`db.platform_module_page_action_descriptors.countDocuments({ModuleCode:"TIME-ENTRY"})` (→ 19) on `diten_personalization_dev`;
`db.permissions.countDocuments({Key:/^time-entry\./})` (→ 6) on `diten_auth_v3`;
`db.time_entry_timer_segments.countDocuments({IsRunning:true})`, `db.time_entry_timesheet_weeks.countDocuments({})`,
`db.time_entry_work_categories.countDocuments({})`, `db.time_entry_legal_entity_settings.countDocuments({TimerEnabled:true})` (→ 0 each).

Read-only Mongo queries for rows 5, 6, 9 (T3, dev `diten_personalization_dev`, 2026-09-30, before deploy):
`db.notification_event_definitions.find({EventCode:/^time-?entry\./},{EventCode:1,Status:1})` (→ 5 × `time-entry.*`, `Status: 0`),
`db.notification_templates.countDocuments({TemplateKey:/^time-?entry\./})` (→ 0), `db.notification_dispatches.countDocuments({TemplateKey:/^time-?entry\./})` (→ 0),
`db.time_entry_settings.countDocuments({WeeklyReminderEnabled:true})` (→ 0), `db.getCollectionNames().includes("time_entry_notification_marks")` (→ false).
After deploy CT re-measures: `db.notification_event_definitions.countDocuments({EventCode:/^timeentry\./, Status:1})` (expected 7),
`db.notification_templates.countDocuments({TemplateKey:/^timeentry\./, IsPlatformDefault:true})` (expected 49),
`db.time_entry_notification_marks.getIndexes()` (expected `ux_time_entry_notification_marks_tenant_kind_key`, unique).

### 19.4 Plan alignment of the slice table (module-pack-standard §16, 2026-11-01)

The §27 table gained the columns `gerekli kanıt seviyesi`, `plan yetenek kimliği` and `plan MVP` on 2026-11-11, when
DL-6 / DL-7 were added. No plan row for MOD-0280-FU01 was given to the pack author (the plan is not in the repository),
so every row says `plan kimliği yok` / `plan satırı yok`; nothing is invented. DL-1…DL-5 were delivered before the
column rule, so their required evidence level is written as not defined rather than back-filled. DL-6 and DL-7 stay
inside this pack: T4 (team totals and per-person report) was already in its scope (§20, §23, D11), so neither brings a
new plan capability and no follow-up pack is opened.

DL-8…DL-10 (added 2026-12-25) are small corrections of delivered screens. They bring no new plan MVP and no new plan
capability, so they stay in this pack (module-pack-standard §16); their rows say `plan kimliği yok` / `plan satırı yok`.

### 19.5 Go-live setup (F-8; no code)

Done by hand, in this order. Each live change needs the owner's own permission; this pack does not give it. Live roles,
settings and data were not read. Estimate: 6 hours if organisation and calendar data are ready.

| # | Who | What | How to see it is right |
|---|---|---|---|
| 1 | System operator | Deploy **Platform first, then Web** (BL-484); open the module for the tenant | My Timesheet, Timesheet Approvals, Work Categories and Time Entry Settings are in the menu of those with the key |
| 2 | Platform admin | On the tenant's edit page set **country** and **time zone** (empty zone = UTC) | at 00:30 "today" is the right day. This zone applies to every company without its own; then step 8 (§5.6) |
| 3 | Platform admin (`platform.working-calendar.manage` and the activate key; a tenant role cannot hold them) | Load and activate the country's **2026 and 2027** working calendars | 1 January shows its name; weekends have no target. A weekend with 8:00 means country or calendar is missing |
| 4 | Organisation admin | Set every position's parent position and everyone's **primary** assignment | the manager-link check below |
| 5 | Organisation admin | Create the pool position; assign at least one person **other than the top manager** | the top manager can submit |
| 6 | Tenant admin | Give the roles of §14.1; look at who is in `Admin` and `Viewer` | an employee sees only their own page |
| 7 | Category admin | Work Categories → "Install recommended"; keep "Internal meeting" active | the category list is filled |
| 8 | Time admin | Settings → pick the pool position; set each company's **time zone** (§5.6) between 08:00 and 21:00 Istanbul time, when all five countries have the same date. The timer of every company stays **off** (J-6). The weekly reminder stays off too (owner, 2026-12-25; §21.5) | the choice is still there after a reload |
| 9 | System operator | Turn on the decision sweep job (§21.3); e-mail sending on (`Smtp:Enabled` is off in the base file) | trial step 7 |
| 10 | One employee, one manager | The trial below, on a computer and on a real phone | every row passes |

The daily target is 8 hours for every tenant and no screen changes it. The owner confirmed the 8-hour day on 2026-12-25
(§21.5). A company with another day would get a wrong target row and missing-day warning; that would be separate work.

**Manager-link check.** (1) Every first user has exactly one primary assignment. (2) Their position's parent is filled and
right. (3) List people without a parent (the top manager): their week goes to the pool. (4) Every approver found has the
Approver role; submit does not check it. (5) If the manager changes after a submit, the week stays with the former one:
withdraw and submit again.

**Jobs.** Before `BackgroundJobs:Enabled` is turned on, read the live `EnabledJobs` list: names already there start too.
Retrying a failed e-mail is `Diten.Platform.MOD-0027.EmailDispatchJob`; without it a failed e-mail is not tried again.

**Trial.** In a separate tenant with made-up data. If that is not possible, write down which week is the trial: an
approved week cannot be deleted.

| # | Done | Expected |
|---|---|---|
| 1 | Employee adds a task row and a category row, durations and notes, saves | same values after a reload |
| 2 | Leaves one day empty and submits | the day is named; "Submit anyway" works |
| 3 | Reads the approver's name in the banner | the person found in the manager-link check |
| 4 | Manager looks at e-mail and list | both arrive; not in anyone else's list |
| 5 | Employee withdraws, corrects, submits again | back in the list; **no** second "submitted" e-mail the same day (N4) |
| 6 | Manager opens it on a phone and returns it with a reason | rows, notes, targets visible; the employee reads the reason in the banner and the e-mail |
| 7 | Employee submits again; manager approves **in the Task Center**; nobody opens a timesheet page | within 15 minutes the approval e-mail arrives and the task shows the time |
| 8 | Employee requests a correction, changes, submits; manager approves | reason and changed rows visible; the new revision is in force |
| 9 | Top manager submits | it goes to the pool member |
| 10 | Someone without the key opens the address | "no permission", no page skeleton |

E-mails come in the person's language, then the tenant's, then English (N7).

**Legal.** §22 stays a go-live condition. Without the answers only made-up data may be used.

### 19.6 Rollback (January 2027)

Written from the code and the design; not rehearsed.

- **Order.** Deploy Platform first, then Web. Roll back **Web first, then Platform**.
- **One slice.** Each slice is its own commit set and is reverted alone, latest first (K0, K2, K3, K4, K6,
  K8 and K9 share `index.js`; K9 stands on K2, so K2 is not reverted while K9 stays). No slice has a data migration, new collection, index, endpoint or permission key.
- **K0, K2, K4, K6, K8, K9** — page only. Reverting brings the old behaviour back; reverting K0 also brings back the silent
  loss, so if K0 cannot stay the timesheet is taken out of use, not run without it.
- **K1, K3** — additive answer fields. An old Web ignores them (K3 without the heading: finished tasks appear among the
  others); a new Web on an old Platform shows the category code and one group (§5.5). Time saved on a finished task stays
  valid: the save accepted it before K3 too. The K3 test change is reverted with it.
- **K7** — an old Web shows its general error text for the new code.
- **K5** — texts, help codes, ledger rows and the ledger ceiling go back together.
- **DL-11** — Web first, then Platform. The older Platform ignores the time zone field and uses the tenant's zone again.
  Before that, note the companies' values: an older version that saves the timer switch writes the row without them.
  Saved days, weeks and segments keep their own zone.
- **Setup.** Sweep job off → decisions are applied when someone opens the week or the approvals page. Categories are
  deactivated, not deleted. Roles are taken back except the keys `Admin` and `Viewer` get from the system. **Submitted and
  approved weeks are never deleted**; a wrong one is corrected through "Request correction".

**DL-12…DL-14:** no stored data and no contract field changes, so each is rolled back by reverting its commit. After a revert of DL-13 the
rows already there stay valid.

### 19.7 Evidence map (F-9; written 2026-12-25)

What each §16 group rests on. The named tests were found in the repository; **they were not run for this revision**.
"Not measured" means no evidence was found for that part. The boxes of §16 stay empty until CT runs the tests on the
release commit. Slice acceptance commits: §27.

| Group | Evidence found | Not measured |
|---|---|---|
| Governance | both identity preflights exit 0, 2026-09-29 (top of this pack); HcmService / HumanCapitalService untouched by time-entry commits (October comparison, F-9) | "exactly the enumerated edits" of §5.1; the other untouched paths |
| D1 | `Outside_Adapters_the_module_names_no_other_modules_repository_entity_or_collection`; nine `time_entry_*` collection names and the `UserId` fields read in the code 2026-12-25 | no test for the prefix or for "no Employee id" |
| D2 | `Starting_a_task_on_the_wire_starts_the_holders_timer_on_it`, `The_same_transition_observed_twice_starts_one_segment`, `Timer_controls_never_write_a_task_transition_and_never_change_the_lifecycle`, `Starting_another_target_switches_and_the_switch_can_be_undone_from_now`, `Every_write_that_ends_the_holders_run_stops_the_timer`, `Twenty_parallel_starts_leave_exactly_one_running_segment`, `With_time_tracking_on_the_timer_state_is_the_readers_own` | — |
| D3 | `A_timer_left_running_is_closed_at_local_midnight_by_the_first_read_with_the_jobs_off`, `The_midnight_job_closes_at_midnight_and_sends_exactly_one_notification`, `Minutes_outside_the_working_window_are_counted`, `Timer_time_is_summed_per_day_and_target_and_rounded_to_15_with_an_8_minute_floor` | page read first, then the job (T-49) |
| D4 | `Approval_clears_the_weeks_segment_instants_keeps_every_row_and_duration_and_audits_it_once`; the "not a statutory record" line, §19.3 row 8 | — |
| D5 | `A_20_minute_row_is_400_TIME_ENTRY_STEP_INVALID`, `A_future_day_is_400_TIME_ENTRY_FUTURE_DATE`, `A_day_above_960_minutes_is_400_TIME_ENTRY_DAY_IMPLAUSIBLE_and_nothing_is_written`, `Four_weeks_back_is_editable_five_weeks_back_is_409_until_a_time_admin_reopens_it_with_a_reason`, `An_empty_week_cannot_be_submitted`, `Withdraw_after_the_approver_decided_is_409_and_the_decision_is_taken_on_board`, `A_correction_needs_a_reason_keeps_the_original_in_force_until_approved_then_supersedes_it`, `Every_state_change_is_audited_through_the_pipeline_and_a_quiet_read_audits_nothing` | — |
| D6 | `Submit_starts_a_MOD_0023_instance_keyed_by_week_revision_and_submission_routed_to_the_line_manager`, `A_vacant_manager_seat_walks_up_to_the_next_level`, `No_chain_falls_back_to_the_time_admin_pool_and_an_empty_pool_refuses_the_submit`, `Rejecting_a_timesheet_without_a_comment_is_refused_by_MOD_0023_and_with_one_returns_the_week` | no test named for "no edit endpoint for the approver" |
| D7 | `Approval_locks_the_week_and_the_next_read_sets_the_task_total_to_the_approved_sum`, `A_replayed_finalization_writes_the_same_total_not_a_doubled_one`, `The_source_returns_approved_and_submitted_minutes_separately`, `The_work_report_effort_and_its_export_read_the_approved_total` | result of the `SpentHours` preflight query; no test for "only the finalizer writes" |
| D8 | `Only_accepted_ended_uncancelled_meetings_are_suggested_and_reading_writes_nothing`, `Minutes_saying_absent_withdraw_an_unaccepted_suggestion`, `An_accepted_row_the_minutes_contradict_is_flagged_to_the_person_and_a_correction_is_picked_up` | the "confirmed by minutes" badge on screen |
| D9 | `Fill_in_returns_ghost_values_and_writes_nothing`, `A_cell_the_timer_already_covers_gets_no_ghost_value`, `An_accepted_ghost_row_is_saved_with_source_plan` | — |
| D10 | `Categories_are_created_deactivated_not_deleted_and_a_duplicate_code_is_409`, `Leave_and_absence_cannot_be_categories`, `The_recommended_set_installs_by_resource_key_and_a_second_install_changes_nothing` | recommended labels on screen in 7 languages |
| D11 | `Nobody_reads_anyone_elses_timer_and_another_tenant_sees_nothing`, `A_draft_never_reaches_the_approver_not_even_a_withdrawn_one_that_still_names_them`, `A_week_routed_to_someone_else_is_404_for_another_approver` | the two report keys: DL-6 and DL-7 are not delivered |
| D12 | `With_no_switch_row_the_timer_is_off_task_start_still_works_and_manual_entry_still_works`, `No_switch_row_means_off_and_switching_on_requires_a_reason` | the chip when the switch is off |
| D13 | `The_day_target_is_the_tenant_target_a_half_day_holiday_is_half_of_it_and_a_weekend_is_zero` | `TaskCalendarGuardTests` not run |
| T4a | none: DL-6 is not delivered (J-7) | all eleven criteria |
| January 2027 | none: not coded | all of K0–K9 |
| Company time zone | none written here: the build of DL-11 is not accepted yet; its evidence goes into the acceptance record | all of CZ-1…CZ-11 |
| Small corrections (§5.7) | none: not coded | D8L-1…D8L-5, CK-1…CK-7, ST-1, K0-11 |
| l10n | counted 2026-12-25: the four TimeEntry resource sets have one key set each in 7 languages (185, 57, 35, 39 keys); the five `Nav.*` keys are in all 7 `SharedResource` files; the two named mock-timer keys are not found under `Resources` or the scripts | — |
| §19.3 | ten rows measured 2026-09-30 | the three after-deploy counts of §19.3 (7 events, 49 templates, one index) have no recorded result |
| §18 | the eight ticked lines date from 2026-09-29 | the line "per slice, before its code" has no record; DL-6, DL-8…DL-10 and go-live are open |

---

## 20. Follow-up Items / Out of Scope

Deferred, each needs its own FU / pack / backlog line:

- Leave balances, absence records, attendance, schedules/rosters (the rest of MOD-0280).
- Overtime calculation; payroll export (MOD-0279); clock terminals.
- Cost / billable rates (Z-4 "cost" use).
- Entry on someone's behalf (delegate / assistant).
- Project-manager line approval (belongs with PPM once MOD-0117 exists).
- Outlook / Google calendar import.
- Per-meeting-series rules (e.g. "always attend, auto-accept").
- Idle detection.
- Splitting a meeting longer than 16 hours into one suggestion per day. Waits for a per-day time in the meeting record (Meetings);
  on the list after 10 January at the owner's word (§21.7).
- Retention automation — the model already carries `LegalEntityId` on the week so per-entity retention can be added
  without migration.
- The name of the person who last changed a company's time zone, on the settings page. It shows personal data in a new place, so
  it needs its own pack version and the second approver's word before code (§21.6).
- The company's time zone on the company record itself (MDM, BL-628). Since DL-11 it is held in this module's settings (§5.6).
- Tenant settings for the fixed v1 limits (660 / 960 minutes, 4-week edit window).
- Whether corrections of approved weeks should also be bound by the edit window (v1: not bound).
- **T4b — per-person weekly report** under `time-entry.person-reports.read` (DL-7): not scheduled; waits for counsel
  on §22 items 2 and 5. Team totals moved into scope as T4a (§5.4, DL-6) on 2026-11-11.
- A per-user permission grant in AuthService (TT-6 future alternative; AuthService owner's lane, own pack).
- T4a extensions, each a new decision: export, charts, comparison between periods or teams, notifications, a
  tenant-configurable floor (v1 constant 3), membership by historical assignment instead of today's (§5.4 rule 3).

**Open backlog lines of this module (F-7; ledger read 2026-12-25):**

| Line | State | What is left |
|---|---|---|
| BL-479 | partly closed | the ledger still asks for an index for approved weeks without totals. The code already has `ix_time_entry_weeks_tenant_totals_outstanding` and a test for it; CT checks and closes the line |
| BL-483 | partly closed | items (3)–(6), T1a leftovers |
| BL-484 | partly closed | per-row reads; **deploy order Platform first, then Web** (§19.5 step 1) |
| BL-486 | open | items (3)–(4), T2b leftovers |
| BL-488 | partly closed | items (2)–(3): shortened text of a retried e-mail; e-mails sent inside the request |
| BL-489 | open | event names have no translation in any module |

**Right after January (each needs a revision of this pack before its code):**

- **Before the timer is switched on for any company:** T-49 (timer left running, page read before the midnight job), as its
  own slice with its own approval. No slice of this version carries it; the timer stays off until it is green (§21.3).
  Also the outside-hours minutes of a timer stopped while the zone cannot be read (§5.6, known limit): mark the segment and
  compute them later, or the owner accepts the limit. Also the two limits of §5.6 "while the zone cannot be read": clear
  the instants of a segment stopped for an approved week once the zone can be read again, and show timer time not yet in the
  draft as waiting. The timer is not switched on for any company before both are done.
  Also DL-14 (§5.7), the text of a refused timer action.
- **Before 2027-02-08** (the week 4–10 January locks that day): a returned week stays open until approved, and a "Reopen
  week" screen for the time admin (J-4).
- Leave on the timesheet (J-1) and the mark for hours on a leave day (J-2). Needs Leave live and an addition to both packs.
- Setting a wrong meeting or timer row to zero with a reason (J-3).
- Approval list and Task Center card: target and "missing day" mark. Until then a bulk or card approval can pass a short
  week unnoticed.
- "Goes to" line in the submit box; two-tab conflict merges the typed values (until then they stay on the page and leaving asks, K0); a
  change of the note alone in the changes list; time on a handed-over or cancelled task (owner question).
- Meeting accept interrupted half-way leaves an accepted suggestion without a row (3 h); a withdraw can leave the approval
  open (4 h). Both rare; found in the December report (B8, B11).
- A daily target other than 8 hours: there is no screen for it. Not needed now: the owner confirmed 8 hours (§21.5).

---

## 21. Decision Record (Control Tower, owner's delegation, 2026-09-29)

Blueprint anchor for all: `Blueprint_Data` MOD-0280 — W-3, Placement "Domain App (HCM Time & Leave)", SoR "Time
Entry; Attendance; Schedule; Leave Balance", gate "Core HR / Employee Master; Organization, Person & Position
Directory; RBAC / ABAC Authorization; Audit Trail Service; Workflow Designer", contract `TIME-LEAVE-BUNDLE`.

**D1 · Placement — inside `Diten.Platform`, own module, extraction path (ADR-004).**
*Why:* every v1 dependency lives in Platform — task lifecycle, meetings/minutes attendance, working calendar +
`IWorkingHoursProvider`, positions/reports-to, MOD-0023, audit, outbox, Hangfire. `Diten.HcmService` has no
outbox/eventing (0 files), its `Employee` has `PersonId` but no `UserId` (`Employee.cs:7`), and its workflow-decision
endpoint is a 409 stub (`EmployeeDraftsController.cs:92-98`). Precedent: MOD-0357 (ADR-003). *Deviation:* HCM
`domain-config.md:58`; extraction path §2.4. *SAP/Oracle/Workday:* SAP CATS is a cross-application component, not
part of HR or PS — it records once and hands time to HR, PS, CO and PM; Oracle Time and Labor is its own product
feeding payroll and project costing; Workday Time Tracking sits beside the worker record. All three keep time next
to the **worker identity** and the **work objects**; here both live in Platform today.

**D2 · Timer — server-side, one per person, draft output.**
*Why:* a browser clock is lost on reload and cannot be audited; one running timer per person is the only rule that
makes "what am I doing now" unambiguous. Task Start/Resume by the holder starts it; timer-only controls exist
because there is no pause state (BL-237); leaving `InProgress` stops it; the hook sits at the single transition choke
point with the transition id as idempotency key, plus read-time reconcile. T1 fills `TimerState`
(`WorkAggregationModels.cs:339`) and emits the declared `timeEntries` block (R10). *SAP/Oracle/Workday:* all three
are duration-first; clock events (SAP time events, Oracle time devices, Workday Time Clock) are inputs that become
reviewed time, never the record by themselves — same as Z-2.

**D3 · Forgotten timer — cut at local midnight, flagged, draft.**
*Why:* "a timer left on overnight is not 14 hours of work" (Z-2). Stopping at the end of the working window would
lose real overtime; minutes after the window are therefore kept but flagged; midnight (R3) closes it in a
job **and** at read time because scheduler flags may be off on live. *Comparison:* clock-based systems treat an
unmatched in-punch as an exception for the worker/manager to resolve, not as worked time.

**D4 · Record shape — date + duration (+ task or category, source); minimise, never delete.**
*Why:* start/stop instants per person are exactly the behaviour data ArGV 3 Art. 26 is about; durations are what
every consumer (task effort, capacity, cost) needs. At approval the instants are cleared by an audited update; the
segment rows and durations stay (R8). *Comparison:* a CATS record is date + hours + receiver + activity/attendance
type; an Oracle time card entry is date + hours + attributes (project, task, time type); a Workday time block is
date + hours + time type. Start/end times are optional in all three.

**D5 · Period — ISO week, 15-minute steps, draft → submit (withdrawable) → approve, correction as new revision.**
*Why:* weekly is the natural review unit for a manager; server-side open-week checks make the lock real; the
correction model keeps the approved figure in force until the correction itself is approved (the
MeetingMinutesVersion pattern: append-only, reason required). v1 limits: 660 min/day flagged (Law 4857 Art. 63),
960 min/day refused, edit window current + 4 weeks with time-admin reopen, no empty weeks (A3, A6, A9).
*Comparison:* SAP CATS statuses in process → released → approved / rejected, and a change after approval keeps the
approved original (status "changed after approval") while the new record goes through approval; Oracle and Workday
re-route a changed approved time card for approval and restrict entry periods through entry profiles.

**D6 · Approver — line manager via primary seat, through MOD-0023.**
*Why:* the manager is the person who knows whether the week is plausible; MOD-0023 owns decisions (HCM
domain-config :53). Vacant seat walks up; never self; never auto; fallback pool; approver may reject (with a
comment — R5), not edit (an edited sheet would no longer be the person's statement). *Comparison:* SAP derives the
approver from the org structure (chief position), Oracle's default approval rule is the supervisor hierarchy,
Workday's Enter Time business process routes to the manager; project-manager approval is an optional extra step in
all three — deferred.

**D7 · SpentHours — approved totals in a separate collection, joined at read; pull-based finalizer.**
*Why:* `TaskItem` is written by whole-document replace (`FindOneAndReplaceAsync`, `TaskRepositories.cs:182`); a
second writer would either be overwritten or turn every edit into a 409. Measured: `SpentHours` is always 0 — no
migration. MOD-0023 emits no decision event, so the finalizer pulls the outcome (R4). *Comparison:* SAP PS actual
work on an activity comes from transferred CATS confirmations; Oracle Project Costing and Workday Projects receive
approved time. The task never stores a typed actual.

**D8 · Meetings — suggestions only.**
*Why:* acceptance is not attendance, and minutes are the evidence. Keyed by (meeting, user); corrections are
picked up because the badge is derived from current attendance. *Comparison:* timesheet tools that read calendars
present events as suggestions to accept, not as logged time; SAP/Oracle/Workday core do not create time from
meetings.

**D9 · Calendar plan — user-triggered ghost values, `Source = Plan`.**
*Why:* a plan is an intention; letting it fill the sheet silently would make Z-5 learn from plans. *Comparison:*
Workday "auto-fill from schedule / prior week", Oracle time card templates and CATS copy-from-previous all fill
values the worker then edits; we additionally keep the source.

**D10 · Non-task work — tenant category catalogue.**
*Why:* people spend time that is not a task; a free-text "Other" becomes the biggest bucket and says nothing.
Labels use the closure-outcome resource-key-or-text mechanism (R6). *Comparison:* SAP activity/attendance types,
Oracle time types, Workday time types — tenant-configured, retired not deleted; leave/absence is a separate module in
all three.

**D11 · Visibility — own everything; approver submitted only; no live view; explicit grants for aggregates.**
*Why:* the Swiss entity makes monitoring-capable features a legal question first (reporting decisions §5).
*Comparison:* managers see team time cards in Oracle ("team time cards") and Workday ("my team's time"); we are
stricter (no drafts, no live timers, per-person reports explicit-grant only).

**D12 · Timer switch per legal entity — default off for every entity.**
*Why:* the legal risk is per jurisdiction, and a default that needs no country lookup cannot be wrong by data. A
tenant admin turns it on per entity, with a reason (R7); the Swiss instruction lives in §22. *Comparison:* SAP
time-recording profiles by personnel area, Oracle time entry profiles by legal employer, Workday time entry templates
by location — enabling per legal employer is normal.

**D13 · Working hours — target distinct from window, holidays from the working calendar, no new module.**
*Why:* 09:00–18:00 includes lunch; a target of 9 h would make everyone look short. Half days must not count as full.
*Comparison:* SAP work schedule rules carry planned hours separately from time frames; Oracle schedules carry breaks;
half-day holidays reduce planned time.

### 21.1 Control Tower resolutions and answers (2026-09-29, second round)

| # | Subject | Resolution |
|---|---|---|
| R1 | Placement | ADR-004 written; pack references it |
| R2 | Calendar id | `MOD-0362` is the canonical id; `CAND-CAP-0010` and the earlier `CAND-CAP-0008` are history (§26 C-4) |
| R3 | Time zone | **changed 2026-12-25 (§21.6):** every "local date" uses the zone of the person's company (primary seat), else the tenant's; until DL-11 and its MOD-0024 addendum are delivered the code uses the tenant's zone. The weekly reminder's Monday 09:00 (N2) stays in the tenant's zone; the once-a-day rule of N4 uses the week's own `TimeZoneId` |
| R4 | MOD-0023 outcome | pull-based finalizer (read, approvals page, sweep) |
| R5 | Reject reason | T1 adds a per-definition "comment required on reject" option to MOD-0023; the timesheet definition uses it |
| R6 | Category labels | `LabelResourceKey \| LabelText` (closure-outcome mechanism) |
| R7 | Timer switch | per legal entity, default off for all, admin turns on; no country lookup |
| R8 | D4 vs soft delete | nothing deleted; instants cleared at approval (audited minimisation) |
| R9 | Explicit-grant keys | CT does the AuthService change; exact keys in §23 T1 prerequisites |
| R10 | `timeTracking` | T1 emits the declared `timeEntries` block and fills `TimerState` |
| R11 | Minor | `time-entry.*` into PKS-001 (CT, `.antigravity`); `TenantScopedEntity`; MOD-0003 not required for slice 1 (§7) |
| A1 | Status | `ready-for-dev` — nothing in §26 left blocking |
| A2 | Rounding | per task per local day, nearest 15; under 8 min → no draft, "too short to count" |
| A3 | Daily limits | > 660 min flagged to approver (4857 Art. 63); > 960 min refused as implausible |
| A4 | Licensing | catalog module, self-registered, entitlement-gated |
| A5 | Legal-entity country | moot (default off) |
| A6 | Withdraw / empty | withdraw until the approver's decision is recorded; empty week cannot be submitted |
| A7 | Per-person report key | explicit-grant only |
| A8 | D13 provider change | T1 (Platform, CT's lane) |
| A9 | Backdating | current + 4 previous weeks editable (tenant setting later); older needs time-admin reopen with reason |
| A10 | ADR | yes — ADR-004 (R1) |

---

### 21.2 T2 screen decisions (Control Tower, owner's delegation, 2026-09-30)

Made after the clickable mock (https://claude.ai/artifact/VNbc7VR884XZ7jV8PXmbQr) and an independent benchmark (SAP CAT2 / My
Timesheet V2–V4, SuccessFactors clock, Oracle Redwood time card + Web Clock + Team Time Cards, Workday, Tempo, ClickUp, Harvest).

| # | Decision | Evidence |
|---|---|---|
| U1 | Start/stop the timer on the Task Center card (Start/Accept/Resume already start it). The top-bar chip appears **only while a timer runs**, links to the task, and has Stop. | ClickUp/Tempo pattern; SAP/Oracle offer a home-page quick action, not a permanent clock. Our people also work outside the Task Center (QMS, documents). |
| U2 | Desktop: rows × Mon–Sun grid with a daily target row and totals. Phone (< 768 px): one-day list with a day switcher. | SAP CAT2 and Oracle time card are grids; SAP My Timesheet V4 and Workday use a day list on mobile. |
| U3 | Suggestions (meeting, plan fill-in) sit **inside their day** as grey values; "Review suggestions" accepts several at once; copy previous week and fill from plan live in an Actions menu; the side panel is secondary (timer notices, "too short to count"). | Tempo inline suggestions + bulk log; Oracle "Copy Previous Time Card" / "Generate Entries Using Schedule"; Workday Auto-fill with review. |
| U4 | Both approval surfaces: the Task Center approval card (one by one) and a team page (overview + multi-select **approve** for unflagged weeks only). Reject is one at a time with its reason. | Oracle worklist + Team Time Cards multi-approve; Workday inbox + Review Time mass approve. |
| U5 | v1 must-haves: copy previous week (rows only, never overwrites), week navigation + Today + missing-days indicator, per-row note, keyboard entry (`1:30`, `1,5`, `1.5`, `90dk`, snap to 15; after a point or comma **two** digits are read only as 00, 25, 50 or 75 — `8.30` is refused with "write 8:30 or 8,5", never read as 8:15; K9), mobile day view, rejected state with reason → edit → resubmit, approval history strip, **approver sees what a correction revision changed** vs the in-force revision (T2b adds the backend field). | Benchmark §Q5. Reminders → T3; automatic substitution → BL-475. |

Slices: T2a = My Timesheet page, top-bar chip, error-code bridge, nav entry. T2b = Task Center timer actions (DeclareTimeTracking on,
mock timer removed), approvals page, categories, settings, correction diff field, 10-row platform-links table.

### 21.3 T3 decisions — notifications and reminders (Control Tower, owner's delegation, 2026-09-30)

Measured before deciding (lane `6648e7dcd`): the five manifest events are all `Status: "Draft"` with `RequiredVariables:
[WeekKey]` for every event; **only `time-entry.timer.auto-closed` is dispatched** (`TimerAutoCloseNotifier`, and it sends
`localDate`/`durationMinutes`, not `WeekKey`); `week.submitted/approved/rejected/withdrawn` are declared and **sent nowhere**;
MOD-0023 sends no e-mail of its own; templates live in `NotificationTemplateSeed.cs` (`{{Variable}}` placeholders, one factory
per key, seven languages for tenant events — MOD-0024 and MOD-0357 precedent).

| # | Subject | Decision | SAP / Oracle |
|---|---|---|---|
| N1 | Who is reminded | A **participant**: a person with any `TimesheetWeek` (any status) or `TimerSegment` in the 4 ISO weeks before the target week. A person who never used the module gets nothing; a deactivated user never gets anything. | SAP CATS reminds employees with a CATS profile; Oracle OTL reminds workers with a time entry profile. We have no profile object — participation is the honest proxy; a profile is a follow-up. |
| N2 | When and for what | **One reminder per person-week**, for the previous ISO week, on **Monday at or after 09:00 tenant local** (stays the tenant's zone, R3) (the job runs hourly; the mark makes it once). Reminded when the week is absent, `Draft`, `Rejected` or `Withdrawn`; not when `Submitted`, `Approved` or `Superseded`. A week whose days all resolve to weekend/holiday for the person is skipped; an unresolved calendar day counts as a working day (the grid's rule). No manager escalation in v1. | Both send a "missing / not submitted" notice after period end; Oracle can escalate to the manager — follow-up. |
| N3 | Tenant switch | `TimeEntrySettings.WeeklyReminderEnabled`, **default off**, saved with the existing versioned settings command (audited) and shown on the Settings page. Nothing reaches employees until the time admin turns it on — same stance as the timer switch (D12). | Both configure reminders per profile / per admin setup, never on by default. |
| N4 | Week events | `submitted` → the week's stored approver candidates (pool members included); `approved` / `rejected` → the person, **only when the pull finalizer actually changes the week's state**; `rejected` carries the approver's reason; `withdrawn` → the approver candidates. Best-effort: a failed send never fails the command (logged). **CT acceptance round 1 (M3):** `submitted` and `withdrawn` reach an approver at most once per (week, revision, recipient, local day in the week's own `TimeZoneId`) — a submit/withdraw loop on one day sends one of each; the next day's resubmission sends again; the approval item stays visible in the Task Center regardless. `approved` once per revision, `rejected` once per submission (the approver triggers those). | Standard approval notifications in both. |
| N5 | Minutes conflict (D8) | New contracts seam **`IMeetingAttendanceObserver`**, called by MOD-0357 after `SyncAsync` on minutes publish **and** correction (the `ITaskTransitionObserver` pattern: failures logged, never thrown into the meeting write). TimeEntry's implementation: for each attendee now `Absent`/`Excused` who has an **accepted `Meeting`-source row** for that meeting (any week state), notify **that person only**, once per (meeting, person, status). `Present` sends nothing. Never the approver or the manager (D11). The read-time flag stays the source of truth. | Neither links meeting minutes to timesheets natively; this is ours. |
| N6 | At most once | `TimeEntryNotificationMark` (`time_entry_notification_marks`: `TenantId`, `Kind`, `Key`, `CreatedAtUtc`), unique `(TenantId, Kind, Key)`, claimed **before** the send: a crash after the claim loses one e-mail, never duplicates one. `timer.auto-closed` keeps its segment mark. | — |
| N7 | Templates | 7 events × 7 languages = **49** templates, key = event code; manifest events go `Active`. Each event's `RequiredVariables` equals exactly what its dispatch supplies and what its template renders (auto-closed: `LocalDate`, `DurationMinutes`, `TimesheetUrl`). Content is minimal: week and link; approver e-mails name the person; no per-day minutes, nothing about another person. Locale = the person's preferred language → the tenant's → English. | — |

**T3 acceptance — CT answers to the agent's readings (2026-09-30):**
- Event codes `timeentry.*` (no hyphen) — accepted; the key rule is the platform's and is not loosened. The five
  `time-entry.*` Draft definitions left in the dev database were never dispatched; they are harmless and are archived
  from the notification admin screen when someone is next there (no data write by CT).
- Participation window = the target week **and** the 4 before it — accepted (a person with only a Draft in the target
  week is exactly who N2 reminds).
- **Not Monday-only (CT change):** the previous week is reminded on the first run from Monday 09:00 until the week ends;
  a run missed on Monday or a switch turned on mid-week still reminds once — the person-week mark keeps it to one.
- ~~Submission key = (event, week, revision, submission number)~~ — **replaced in round 2 (M3):** submitted / withdrawn go
  at most once per (week, revision, recipient, local day in the week's own `TimeZoneId`, as the code does). A submit/withdraw loop can no longer flood the approvers;
  a week returned and submitted again on the SAME day produces no second e-mail (the Task Center item is there), the next
  day it does. approved / rejected are unchanged (the approver triggers them).
- `TimesheetUrl` on auto-closed — accepted (N7 "week and link"); no link on withdrawn — accepted (the week no longer
  opens for the approver).
- Locale: the person's preferred language, then the tenant's, then English (`TimeEntryNotifier` passes it per recipient).
  Corrected 2026-12-25; the earlier sentence "the tenant's" was behind the code.

**Go-live: which job must be on, and when (changed 2026-12-25; the timer part follows from J-6, decided by the owner that day; the reminder part is a setup
recommendation that the owner accepted the same day, §21.5).** Turning a job
on in a live environment still needs the owner's separate permission (§19.5). A job runs only
with `BackgroundJobs:Enabled`, `RegisterStandardJobs` and its own name in `BackgroundJobs:EnabledJobs`.
`Diten.Platform.MOD-0280.TimesheetDecisionSweepJob`: **always on**; without it a decision made in the Task Center is
applied, and its e-mail sent, only when someone opens the week or the approvals page.
`Diten.Platform.MOD-0280.TimerMidnightCloseJob`: on **before** the timer is switched on for any legal entity, and after
T-49 is green; with every switch off it has nothing to do. `Diten.Platform.MOD-0280.TimesheetReminderJob`: on **before**
the tenant's weekly reminder switch; with the switch off it sends nothing. Development has
them on (`appsettings.Development.json`); the base `appsettings.json` keeps them off. `GET settings` reports
`reminderJobEnabled`, and the Settings page warns when the tenant's reminder switch is on but this server does not run
the job (`docs/guides/operations/dev-environment.md`, job table).

### 21.4 T4a decisions — team totals (owner 2026-11-11)

The owner approved the one-page business process "Zaman girişi T4a: ekip toplamları" and answered its four questions
with "ok" on 2026-11-11 (TT-1…TT-4). TT-5 was raised by the pack author while writing the slice and answered by the
owner the same day: "Hayır, yalnız ana görev". TT-6 was then decided by EES under the owner's delegation the same day
and may be revisited when the module goes live.

| # | Subject | Decision | Where |
|---|---|---|---|
| TT-1 | Manager's own time | Included in the team totals — it is the manager's own data | §5.4 rule 3, §17 T-29 |
| TT-2 | Subtree depth | The whole subtree below the manager's primary seat, not only direct reports | §5.4 rule 3, §17 T-29 |
| TT-3 | Small-group floor | A group with fewer than 3 people is not shown (KVKK proportionality: no total may point to one person); applied per (group, ISO week) cell so a range choice cannot isolate a hidden cell; added to the acceptance criteria | §5.4 rule 6, §8 item 11, §17 T-31 |
| TT-4 | Slice table | The CT-APR-02 table from the hcm-time Control Tower branch is measured against current main and taken into this pack (§27) | §23, §27 |
| TT-5 | Membership basis — primary seat only | Owner decision 2026-11-11 ("Hayır, yalnız ana görev"): only an active primary assignment places a person in a team; a person attached to the team only by a secondary (or acting / delegated) seat is not counted, so nobody is counted under two unrelated managers. Pack v1 rule alongside it: membership is read from today's assignments; historical membership is a follow-up (§20) | §5.4 rule 3, §17 T-29 |
| TT-6 | How the key is handed out — decided by EES under the owner's delegation, 2026-11-11 (may be revisited when the module goes live) | Measured first: AuthService has no per-user permission grant; a key reaches people only through a role, and a manual role grant reaches every member (audited). Decision (operating convention, not enforced by the system): the key is granted through one dedicated tenant role, "Ekip toplamı görüntüleyici" / team-totals viewer, which the tenant admin creates through the existing role screens (no seed); tenant admins add the managers who should see team totals; every member still sees only their own subtree (rule 3) and the floor applies (rule 6); the grant is audited; no AuthService change. Future alternative, not scheduled: a per-user grant in AuthService (AuthService owner's lane, its own pack and approval), after which this key could be refused on role assignment (§20) | §5.4 rule 1, §14, §17 T-28 |

Kept unchanged by these answers: D11 (approved only, explicit grant), §8 item 7 (no ratios, rankings or scores), A7
and §22 (the per-person report, T4b, waits for counsel on items 2 and 5). *SAP/Oracle/Workday:* SAP CATS analyses,
Oracle OTL team views and Workday time reports all offer manager totals by time type; none applies a small-group floor by
default — the floor is ours, from the Swiss/KVKK stance of D11.

### 21.5 January 2027 decisions

The owner decided all seven on **2026-12-25**, each in the recommended direction, and confirmed the 8-hour day (record:
`docs/roadmap/plans/four-modules-2027-01-10-work-ledger.md`, item 83). **Not given with them:** the approval of this pack
version (also for DL-6), turning a background job on, the setup steps and any live permission.

| # | Question | Decision (owner, 2026-12-25) | Reaches the January code? |
|---|---|---|---|
| J-1 | When does a leave day show on the timesheet? | Right after January, once Leave is live | No |
| J-2 | May time be written on a leave day? | Yes; the person is warned and the approver sees a mark | No (goes with J-1) |
| J-3 | May a wrong meeting or timer row be set to zero? | Yes, with a mandatory reason, the old value stays as a trace. Right after January; until then the 15-minute minimum of §4.2 applies | No |
| J-4 | How is a week past its window opened? | A returned week stays open until it is approved; any other is reopened by the time admin with a reason. In use **before 2027-02-08** | No |
| J-5 | May a week with missing days be submitted? | Yes; empty, short and not-yet-reached days are named one by one | **Yes, K2** |
| J-6 | Is the timer off on 10 January? | Yes, for every company | No, a setting |
| J-7 | Do all ten slices go into January while team totals wait? | Yes: DL-8, DL-9, DL-10 now, DL-6 after 10 January | **Yes, the slice list** |
| — | How long is the working day? | 8 hours; the fixed daily target stays as it is | No |

**Weekly reminder: not part of J-6.** That it stays off on 10 January is a setup choice recommended by Control Tower (§19.5 step 8),
because it would also reach people on leave. **The owner accepted it on 2026-12-25** (four-modules ledger, item 103).

J-3 and J-4 change rules of §4.2, §4.7 and §12. Those rules stay as written until the revision that brings the code (§20).

### 21.6 Company time zone decision (owner 2026-12-25)

Companies in Türkiye, Spain, Poland, Belarus and Uzbekistan use the module from 10 January. The owner decided on 2026-12-25
(`docs/roadmap/plans/four-modules-2027-01-10-work-ledger.md`, items 108 and 111):

- "Today" follows the person's company; a company without a time zone uses the tenant's.
- The time zone is held in **Time Entry Settings**, per company, not on the company record. BL-628's company-record part
  stays open.
- The holiday country is separate work, before the beginning of March 2027.

**Approval state.** The owner's approval of 2026-12-25 (ledger item 103) was for version `ef626ee5…` and does not carry over.
The review of `38d4125f…` was conditional (`docs/records/reviews/MOD-0280-FU01/2026-12-25-38d4125f.md`); F-21…F-25 are worked in here.
Version `a5180089…` was approved on 2026-12-25; the first stage of DL-11 (setting, command, endpoint, audit) was written on it.
Version `39b66381…` was approved on 2026-12-25; that approval does not carry over to this version.

**Correction for the second stage (owner 2026-12-25).** The page shows the date of the last change, not the person (CZ-6);
the name moves to §20. Added: the answer of a timer stop whose follow-up read fails (CZ-8), dismissing a suggestion among the refused writes (CZ-7),
and `StopTimerHandler.cs` and `DismissTimeSuggestionHandler.cs` in the DL-11 list. Personal data, encryption, permission, tenant separation and deletion rules do not change.
**This version waits for its review, the owner's approval and the approval row.**

### 21.7 Small corrections (2026-12-26)

- **D8-L, scope accepted by the owner on 2026-12-26** in the coordinating chat: no suggestion for a meeting longer than 16 hours now; splitting
  by day stays on the list after 10 January and is done earlier if time allows. This is not the approval of this pack version.
- **Company check:** Control Tower chose on 2026-12-26 "ask only when a new row is made" over "ask on every write", because the second would keep a timer from being switched
  off while the company service is down.
- **S-1** is open until the second approver's written word (§25). No slice changes the scope of the right before it.
- **DL-11's 409 after a lost race (§5.6) differs from the approved version `d0be6754…`**, which knew only 503. It corrects an untrue
  sentence found in the rule review, with an existing code and text. It goes to main only with the approval of this version, or of the owner for this one line.

**This version waits for its review, the owner's approval and the approval row.** Approval is bound to a version, so DL-6 and DL-8…DL-10 need it again
here; their scope changes only by K0-11 and by two sentences of K5-3.


## 22. Legal — must confirm before go-live (not a start blocker)

> **Operating instruction (R7):** the timer ships **off** for every legal entity. A tenant admin must **not** switch
> it on for a Swiss entity until items 1–3 and 6 below are answered by counsel. For other entities the admin records
> the legal basis as the switch reason.

1. **CH:** each Swiss entity's existing ArGV 1 Art. 73 working-time record and any Art. 73a / 73b arrangement — this
   sheet is **not** that record and must not be presented as one.
2. **CH:** ArGV 3 Art. 26 applied to a person-controlled timer and to per-person reports.
3. **CH:** staff consultation, ArG Art. 48.
4. **TR:** any duty to record start/end times; evidential weight of unsigned records.
5. **KVKK:** legal basis (not consent), employee notice (Art. 10), VERBİS update; cross-border transfer TR↔CH under
   KVKK Art. 9 and DSG Art. 16.
6. **DPIA** under DSG Art. 22.
7. **Retention** per entity (CH 5/10 years, TR 10 years).
8. Whether any tenant use makes the sheet a **GxP record** (then 21 CFR Part 11 / EU GMP Annex 11 controls apply).
9. Status of the **revised Annex 11**.

These are questions for counsel, not answers.

**Reports (2026-11-11).** T4a team totals (DL-6) may start: they show approved aggregates only, behind an explicit
grant, with the 3-person floor (TT-3). T4b, the per-person report (DL-7), does not start until counsel answers items 2
and 5.

---

## 23. Delivery Slices (each its own WP)

> T1 was split by Control Tower on 2026-09-29 into **T1a (the record)** and **T1b (capture)**, run one after the other in
> the same lane. Elsewhere in this pack "T1" means both halves together.

| Slice | Scope | CT prerequisites (done before the slice's code) | Not in it |
|---|---|---|---|
| **T1a — the record** (Platform only) | §5.1 without the capture half: `TimesheetWeek`, `TimeEntry`, `WorkCategory`, `TimeEntrySettings`, `LegalEntityTimeSetting`, `TaskTimeTotal` + indexes; weeks/entries API (save, submit, withdraw, corrections, reopen, edit window, limits A3), approver resolution (`ITimeEntryOrgGateway`) + MOD-0023 start/cancel + source resolver + pull finalizer (writes `TaskTimeTotal`), MOD-0023 "comment required on reject" option (§5.1 item 6), categories + settings API (switch stored, default off), D13 target + half-day fix (§5.1 items 4–5), manifest, audit, `TimesheetDecisionSweepJob` | (1) enrol in `ExplicitGrantOnlyPermissions.cs` the keys **`time-entry.team-totals.read`** and **`time-entry.person-reports.read`**; (2) the `time-entry.*` row in PKS-001 §4 — **done 2026-09-29** | no timer, no task hook, no SpentHours read switch, no suggestions; no Web, no `app.js`, no resx, no gateway |
| **T1b — capture** (Platform only, after T1a is accepted) | `TimerSegment` + timer API (start/stop/undo-switch, one per person, switch honoured), `ITaskTransitionObserver` hook (§5.1 item 1) + reconcile + midnight close (`TimerMidnightCloseJob`) + minimisation at approval (D4), `ITaskSpentTimeSource` + the SpentHours read-site switch (§5.1 item 2), `TimerState` + `timeEntries` projection with the stop rule (§5.1 item 3), meeting suggestions (`TimeSuggestion`, D8) + plan fill-in (D9), timer-draft rounding (A2) | — | no Web, no `app.js`, no resx, no gateway |
| **T2 — UI** | §5.2: My Timesheet grid, Approvals page, Categories (Slim), Settings, navbar timer chip, Task Center timer actions, removal of the mock timer (`foldTimer`, `WorkCenterNextIndex.*.resx:612/941` keys ×7), 7 languages, 10-row platform-links table | the §15 gateway pair live | — |
| **T3 — reminders** | unsubmitted-week reminder job, notification templates ×7, person-only minutes-conflict notification | — | the read-time minutes sync is already T1 |
| **T4a — team totals** (Platform + Web; §5.4) | `GET team-totals`: approved in-force minutes of the caller's whole primary-seat subtree (caller included), grouped by task type and category, 3-person floor per (group, week), no person fields; manifest key + page `TIME_TEAM_TOTALS`; one tenant page, 7 languages | T1 prerequisite (1) — done; this pack version's DL-6 review + approval row | per-person rows, export, charts, comparison, notifications; AuthService, `ocelot.json` |
| T4b — per-person report (not scheduled) | per-person weekly report under `time-entry.person-reports.read`, every read logged via `IDataExportAuditWriter` | T1 prerequisite (1) — done; counsel's answers to §22 items 2 and 5 | — |
| **K0–K3 — January core** (Platform + Web; §5.5) | no typed time lost; approver sees names, notes, targets, reason, also on a phone; missing days named; finished tasks in the picker | this version's review + approval row; J-1…J-7 answered — **done 2026-12-25** | leave on the grid, reopen screen, marks on the approval list, server-side block for missing days |
| **K9, K7, K8, K6, K4 — January additions** (Platform + Web; §5.5) | `8.30` refused; right category reason; first click; one row per task; note and holiday name on the phone | DL-8 accepted (same files) | — |
| **K5 — written help** (Web; §5.5) | help for five pages in 7 languages | the screens of DL-8 and of the shipped DL-9 slices finished; turn on the shared help files | page tour |
| **DL-11 — company time zone** (Platform + Web; §5.6) | time zone per company in the settings, its audit, the write rules that depend on "today" | this version's review + approval row; the MOD-0024 addendum approved; written **before** K0, same files | holiday country, reminder per company, the company record in MDM |
| **DL-12 — long meeting** (Platform; §5.7) | D8-L: no suggestion for a meeting longer than 16 hours | this version's review + approval row; DL-11 in main | splitting by day |
| **DL-13 — company check and conflict text** (Platform + Web; §5.7) | a setting row only for a real company; neutral conflict text; pop-up for a refused reminder switch | S-1 answered (§25); as DL-12; DL-8…DL-10 finished (same files) | the company service itself; S-1 |
| **DL-14 — timer text** (Web; §5.7) | an honest sentence when a timer action is refused | as DL-12; DL-8…DL-10 finished (same files); the owner's word for the MOD-0024 file | the timer's behaviour |

DL kimlikleri (CT-APR-02): §27 Teslim dilimleri. T1a = DL-1, T1b = DL-2, T2a = DL-3, T2b = DL-4, T3 = DL-5, T4a = DL-6, T4b = DL-7, K0–K3 = DL-8, K9 + K7 + K8 + K6 + K4 = DL-9, K5 = DL-10, company time zone = DL-11, long meeting = DL-12, company check = DL-13, timer text = DL-14. Her WP prompt'u `Kapsanan dilim:` satırında bu kimlikleri yazar.

---

## 24. PPM "Project Effort Log" — not a second time store

`portfolio-delivery/domain-config.md:53` and `README.md:32` let PPM own a temporary "Project Effort Log" (ASSUMPTION-1,
DCP-003 B2) until MOD-0280 exists. With DEC-002 confirmed and this pack ready, that log **must not grow into a second
store of worked time**: project effort should become a read of MOD-0280 entries whose task belongs to a project.
Control Tower informs the PPM lane; this pack edits no PPM file. The MOD-0117 registry row and registry identity rule
:41 still say "EA-TBD" for the SoR boundary — listed for CT, not edited here.

---

## 25. Open Questions for Control Tower

All answered on 2026-09-29 — see §21.1 (A1–A10). Remaining non-blocking follow-ups are in §20.

TT-5 (team membership, raised 2026-11-11 while writing T4a) was answered by the owner the same day — §21.4.

TT-6 (how `time-entry.team-totals.read` is handed out) was decided on 2026-11-11 by EES under the owner's delegation —
one dedicated tenant role, "Ekip toplamı görüntüleyici" (§21.4). No question is open for DL-6.

**J-1…J-7 (January 2027)** were answered by the owner on 2026-12-25 (§21.5). Still open: S-1 below; the review and approval row of
this version, for DL-8…DL-10, DL-12…DL-14, for the one changed answer of DL-11 (§21.7) and again for DL-6; the live steps of §19.5; the legal answers of
§22.

**S-1 — written confirmation for `time-entry.settings.manage` (open; raised 2026-12-26).** The second approver gives it in writing; Control
Tower holds the details. Until then these rules bind:

- **DL-11 and DL-13 are not accepted** before the second approver answers S-1 or records a dated deviation.
- **DL-13 does not start** before the answer; a dated deviation is not enough to start it.
- DL-8 and DL-12 wait for DL-11, so the answer is needed **before 10 January**. DL-12 and DL-14 do not touch this right.
- **No slice changes the scope of this right before the answer.** Another tenant's rows are never shown or changed (CZ-4).

**DL-6, not January work:** the two LOW findings of the review of version `120caffe`
(`docs/records/reviews/MOD-0280-FU01/2026-11-11-120caffe.md`, F-1: red and green output of every sabotage; F-2: the approval
row is checked before code starts) are still open; their date 2026-11-25 has passed. They are closed when DL-6 is built.

**Plan row (2026-11-11):** the upstream business process for T4a was written as a one-page pilot process on
2026-11-11; no MVP plan row exists for this module yet, so §27 says `plan satırı yok` (§19.4).

---

## 26. Recorded Deviations and Rule Conflicts — with CT resolutions

| # | Rule / source | Conflict | Resolution (CT 2026-09-29) | Blocking? |
|---|---|---|---|---|
| C-1 | HCM `domain-config.md:58` — backend `Diten.HcmService` | D1 places the slice in Platform | ADR-004 + domain-config In-Scope entry; extraction path §2.4 | No |
| C-2 | AGENTS.md §4 — a pack touches only its own domain's service; HCM `domain-config.md:44-46` | Platform is PSS's service | pack authority + ADR-004; MOD-0357/ADR-003 precedent | No |
| C-3 | HCM `domain-config.md:25` — time/attendance out of scope unless a separate pack approves | this is that pack | satisfied (`ready-for-dev`) | No |
| C-4 | Registry: working calendar = `MOD-0362`; `CAND-CAP-0010` = its deprecated alias; `CAND-CAP-0008` = deprecated alias of MOD-0354, although the calendar pack once carried that id too | the calendar pack file/frontmatter still say `CAND-CAP-0008` | this pack uses `MOD-0362` (until 2026-12-25 it said `CAND-CAP-0010`). **Note for CT (closed):** `execution/domains/platform-shared-services/module-packs/MOD-0362-working-calendar-public-holidays.md` (file name + frontmatter `id`) is stale; not renamed here — renamed to this path and `id: MOD-0362` in CRM-BP87-04 (2026-10-19) | No |
| C-5 | PKS-001 §4 namespace table | `time-entry.*` is a new first-segment namespace | owner = MOD-0280; the table lives in `.antigravity/rules/permission-key-standard.md` (protected) → CT prerequisite (§23) | No |
| C-6 | module-pack-standard §2 — Platform tenant entity base `BaseEntity` | live Platform base is `TenantScopedEntity` | use `TenantScopedEntity` | No |
| C-7 | D3/D5 "person's local date / midnight" | `IWorkingHoursProvider` resolves the **tenant** time zone (`WorkingHoursProvider.cs:62`) | v1 = tenant zone everywhere; **changed 2026-12-25:** the person's company, else the tenant (R3, §5.6), delivered by DL-11 and the MOD-0024 addendum | No |
| C-8 | D7 "approval consumer … `ConsumedEventStore.ExecuteOnceAsync`" | MOD-0023 publishes no decision event; `ExecuteOnceAsync` takes an integration-event envelope | pull-based finalizer with a deterministic synthetic envelope | No |
| C-9 | D5/D6 "reject needs a reason" | `RejectWorkflowTaskValidator.cs:14` only caps length | T1 adds a per-definition option to MOD-0023 (§5.1 item 6) | No |
| C-10 | D10 "labels in 7 languages following TaskType/MeetingType" | those carry one tenant-typed `Name` | `LabelResourceKey \| LabelText` | No |
| C-11 | D12 "default off for Swiss legal entities" | Platform has no legal-entity country | moot: default off for every entity | No |
| C-12 | AGENTS.md §6 soft delete vs D4 "only durations remain" | — | minimisation (instants cleared, audited update); nothing deleted; no exception needed | No |
| C-13 | Blueprint MOD-0280 gate/deps: MOD-0251, HARD MOD-0003 / MOD-0037 / MOD-0017 / MOD-0032, `TIME-LEAVE-BUNDLE` | MOD-0003 missing, bundle undefined | not required for slice 1 (§7 table: no cross-service contract, no external integration, UserId keying); MOD-0003 becomes blocking at extraction | No |
| C-14 | D2 "no new field" | WC-1 needs `timeEntries` with `timeTracking` (`fixture-contract.js:200,318`) | T1 emits the already-declared block (§5.1 item 3, with stop rule) | No |
| C-15 | §5.2 file list; UXH-001 | K5 writes `PageHelpResource.{7}.resx`, `PageHelpCatalog.cs` and the help ledger, shared with other modules | added in §5.5; five ledger rows leave and the tenant ceiling goes down by five from its value on that day (246 on 2026-12-25); turn taken with Meetings and Leave | DL-10 only |
| C-16 | §21.3 M4 "three job flags must be on" | in January one job is on if both stay off: the timer (J-6) and the reminder (setup choice accepted by the owner, §21.5) | the rule is now conditional (§21.3); J-6 decided 2026-12-25; turning the job on needs a separate permission | go-live only |
| C-17 | `TimeEntryT2aReadHttpMongoTests.cs:267` protects "finished tasks are not offered" | K3 offers those finished inside the edit window | rule and test change together, split in two (T-42) | No |
| C-18 | response rule: an update answers without a body | the setting commands of this module answer the saved row | kept: the page needs the new version for the next write, and all setting commands of the module do the same | No |
| C-19 | §25 S-1 | written confirmation for one settings right | open until the second approver's word; no change of scope before it | acceptance of DL-11 and DL-13 |
| C-20 | AUD-001 §8-(1) | the pack had no audited-events table | added, §14.2 | No |

Nothing in this table blocks `ready-for-dev`. The CT prerequisites in §23 gate the start of their slice, not the
pack status.

---

## 27. Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP | durum |
|---|---|---|---|---|---|---|
| DL-1 | T1a — the record (Platform only; §23) | T1 — backend (Diten.Platform) | kural öncesi teslim, tanımlanmadı (§19.4) | plan kimliği yok | plan satırı yok | teslim edildi (kabul commit'i ölçülemedi; son kod commit'i fd33870c6 WP-TIME-ENTRY-RECORD-01 v3, kabul 721ea84ae mesajında anılır) |
| DL-2 | T1b — capture (Platform only; §23) | T1 — backend (Diten.Platform) | kural öncesi teslim, tanımlanmadı (§19.4) | plan kimliği yok | plan satırı yok | teslim edildi, CT kabulü 5e773aa24 |
| DL-3 | T2a — My Timesheet page, top-bar timer chip, error-code bridge, nav entry (Web; §21.2) | T2 — frontend (Diten.Web) and Task Center actions | kural öncesi teslim, tanımlanmadı (§19.4) | plan kimliği yok | plan satırı yok | teslim edildi, CT kabulü 0deba3fd1 |
| DL-4 | T2b — Task Center timer actions, approvals page, categories, settings, correction diff field, platform-links table (Web + Platform T2 side; §21.2) | T2 — frontend (Diten.Web) and Task Center actions | kural öncesi teslim, tanımlanmadı (§19.4) | plan kimliği yok | plan satırı yok | teslim edildi, CT kabulü f49788f9e |
| DL-5 | T3 — reminders and notifications (§21.3) | T3 | kural öncesi teslim, tanımlanmadı (§19.4) | plan kimliği yok | plan satırı yok | teslim edildi, CT kabulü b1c970b10 (1. tur) ve 3d4c986ca (2. tur) |
| DL-6 | T4a — team totals: approved minutes of the caller's whole subtree by task type and category, 3-person floor, no person rows (Platform + Web; DL-1'e dayanır; sahip olunan yollar, ön koşullar ve bitti tanımı §5.4; bitti için T-28…T-38'deki her bozma testi gerçekten koşulur ve kırmızı çıktısı kabul kanıtına yazılır, yeşil kalan bozma kabulü durdurur) | T4a — team totals, Dependencies, Runtime Constraints, Layout & Shell Contract, Frontend File Contract, Validation Rules, Failure Path to Verify, Authorization Convention, Acceptance Criteria (per decision; each maps to a test in §17), Test Expectations, T4a decisions — team totals (owner 2026-11-11) | E4 | plan kimliği yok | plan satırı yok | yazıldı 2026-11-11; önceki sürüm (`120caffe…`) incelendi (UYGUN) ve onay satırı aldı; onay sürüme bağlı olduğu için bu sürümde yeniden inceleme ve onay gerekir; 10 Ocak'tan sonraya bırakıldı (J-7, sahip kararı 2026-12-25) |
| DL-7 | T4b — per-person weekly report (`time-entry.person-reports.read`, access-logged; DL-1'e dayanır) | Follow-up Items / Out of Scope, Delivery Slices (each its own WP), Legal — must confirm before go-live (not a start blocker) | E4 | plan kimliği yok | plan satırı yok | planlanmadı — §22 madde 2 ve 5 hukuk cevabını bekler |
| DL-8 | K0–K3 — January core: typed time never lost, approver sees names/notes/targets/reason also on a phone, missing days named, finished tasks in the picker (Platform + Web; DL-1, DL-3 ve DL-4'e dayanır; dosyalar, sıra ve bitti tanımı §5.5; T-39…T-42'deki her bozma testi koşulur ve kırmızı çıktısı kanıta yazılır) | January 2027 scope — K0–K9, Frontend File Contract, Validation Rules, Failure Path to Verify, Acceptance Criteria (per decision; each maps to a test in §17), Test Expectations, January 2027 decisions | E4 | plan kimliği yok | plan satırı yok | yazıldı 2026-12-25; J-1…J-7 kararları verildi (2026-12-25); inceleme ve onay satırı bekliyor |
| DL-9 | K9, K7, K8, K6, K4 — January additions: `8.30` refused, right category reason, first click, one row per task, note and holiday name on the phone (Platform + Web; DL-8'e dayanır; her iş ayrı commit; süre yetmezse K4, K6, K8, K7, K9 sırasıyla iner; T-43, T-45…T-48 bozma testleri koşulur) | January 2027 scope — K0–K9, Frontend File Contract, Validation Rules, Failure Path to Verify, Acceptance Criteria (per decision; each maps to a test in §17), Test Expectations | E4 | plan kimliği yok | plan satırı yok | yazıldı 2026-12-25; J-1…J-7 kararları verildi (2026-12-25); inceleme ve onay satırı bekliyor |
| DL-10 | K5 — written help for five pages in 7 languages (Web; DL-8'e dayanır, ekranlar bitince yazılır; süre yetmezse ilk inen iştir; T-44 bozma testi koşulur) | January 2027 scope — K0–K9, Acceptance Criteria (per decision; each maps to a test in §17), Test Expectations | E4 | plan kimliği yok | plan satırı yok | yazıldı 2026-12-25; J-1…J-7 kararları verildi (2026-12-25); ortak yardım dosyalarında sıra, inceleme ve onay satırı bekliyor |
| DL-11 | Company time zone — a time zone per company in Time Entry Settings; "today", week and edit window of the person's company; no write when the zone cannot be read (Platform + Web; DL-1, DL-2 ve DL-4'e dayanır, MOD-0024 ekini ister; dosyalar, sıra ve bitti tanımı §5.6; T-50 ve T-51'deki her bozma testi koşulur ve kırmızı çıktısı kanıta yazılır; tahmin 3–4,5 saat, MOD-0024 eki ayrıca 2,5–4) | Company time zone (DL-11), Validation Rules, Failure Path to Verify, Acceptance Criteria (per decision; each maps to a test in §17), Test Expectations, Company time zone decision (owner 2026-12-25) | E4 | plan kimliği yok | plan satırı yok | yazıldı 2026-12-25; önceki sürümle (`d0be6754…`) onaylandı, kodu o sürüme göre yazıldı; bu sürüm §5.6'daki 409 cümlesini ve iki sınırı ekler; 409 düzeltmesi ana dala girmek için bu sürümün onayını, kabul ise §25 S-1'i bekler |
| DL-12 | D8-L — no suggestion for a meeting longer than 16 hours (Platform; DL-2'ye dayanır, DL-11 ana dalda olmalı; dosyalar ve bitti tanımı §5.7; T-52 bozma testleri koşulur; tahmin 1–1,5 saat, 10 Ocak'tan önce) | Small corrections after DL-11 (DL-12, DL-13, DL-14), Validation Rules, Failure Path to Verify, Acceptance Criteria (per decision; each maps to a test in §17), Test Expectations, Small corrections (2026-12-26) | E4 | plan kimliği yok | plan satırı yok | yazıldı 2026-12-26; inceleme ve onay satırı bekliyor |
| DL-13 | Company check for a new setting row, neutral conflict text, pop-up for a refused reminder switch (Platform + Web; DL-11'e dayanır, §25 S-1 cevabı olmadan başlamaz, DL-8…DL-10'dan sonra; dosyalar, ilk ölçüm adımı ve bitti tanımı §5.7; T-53 bozma testleri koşulur; tahmin 2–2,5 saat, 10 Ocak'tan sonra) | Small corrections after DL-11 (DL-12, DL-13, DL-14), Validation Rules, Failure Path to Verify, Acceptance Criteria (per decision; each maps to a test in §17), Test Expectations, Small corrections (2026-12-26) | E4 | plan kimliği yok | plan satırı yok | yazıldı 2026-12-26; inceleme ve onay satırı bekliyor |
| DL-14 | Honest text for a refused timer action on My Timesheet and in the Task Center (Web; DL-11'e dayanır; MOD-0024 dosyası için sahibin sözü gerekir; dosyalar ve bitti tanımı §5.7; T-54 bozma testleri koşulur; tahmin 1–1,5 saat, sayaç açılmadan önce) | Small corrections after DL-11 (DL-12, DL-13, DL-14), Acceptance Criteria (per decision; each maps to a test in §17), Test Expectations, Small corrections (2026-12-26) | E4 | plan kimliği yok | plan satırı yok | yazıldı 2026-12-26; inceleme, onay satırı ve MOD-0024 dosya izni bekliyor |
