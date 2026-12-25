---
id: MOD-0280-FU02
name: Leave & Absence Management
parent: MOD-0280
parent_name: Time, Attendance & Leave Management
domain: human-capital-management
service: Diten.Platform
service_deviation: "HCM domain-config.md names Diten.HcmService; ADR-005 places this module in Diten.Platform next to MOD-0280-FU01, with a data-move extraction path"
adr: docs/records/decisions/2026-10/ADR-005-leave-absence-mod-0280-fu02-lives-in-platform.md
shell: tenant
golden_reference: slim
screens:
  - module: LeaveTypes
    data_mode: client
    data_mode_max_rows: 50
  - module: LeaveEntitlements
    data_mode: server
  - module: Leave
    data_mode: server
entity_base: TenantScopedEntity   # Platform's live tenant-owned base, as MOD-0280-FU01
status: ready-for-dev
owner: ali.tufanoglu
branch: feature/hcm/mod-0280-fu02-leave-absence-management
started: 2026-10-27
target: 2027-01-10
form_field_count: 8               # largest form: Leave Type (§Entity Fields)
---

# MOD-0280-FU02 — Leave & Absence Management

> **Revision 16 (2026-12-25).** `ready-for-dev` means ready for review. **It is not an approval:** no code is written without the owner's
> word "onayla" for this exact version and its approval row. The approval of revision 10 does not cover this text (CT-APR-01).
>
> **Why this revision.** The owner accepted 28 leave decisions on 2026-12-24
> (`docs/roadmap/plans/four-modules-2027-01-10-work-ledger.md`, "İzin kararları"; cited below as **K-İ1…K-İ28**; later ones of the same list with their number and own date). They are a
> scope decision, not approval of this pack. Two benchmarks and a prototype supplied the rest (§Implementation Notes).
>
> **Revisions 13, 14 and 15 answer the three independent reviews** in `docs/records/reviews/MOD-0280-FU02/`: `2026-12-24-25765d0f.md` (F-84…F-99),
> `2026-12-24-2ac5dc1e.md` (F-100…F-104) and `2026-12-25-d26ba58d.md` (F-105, F-106); what each finding changed is in §Implementation Notes. What waits
> for the owner is in §Open Questions.
>
> **Older revisions** (01–12) and the review findings they answered are in git and in `docs/records/reviews/MOD-0280-FU02/`;
> their rules are kept here, their story is not. What was left behind on purpose is in §Not Carried Over.

## Module Summary

- **Purpose.** The internal system of record for leave requests and leave balances. This child owns the leave part of
  MOD-0280; MOD-0280-FU01 owns time entry.
- **Users.** Employee (asks for leave, sees the own balance), line manager (decides), HR (defines types, enters entitlements,
  sees and corrects every request of the tenant).
- **Example.** HR defines "Annual leave" (reduces the balance, needs approval, carry-over limit 5) and enters 14 days for
  2027. An employee asks for 1–5 February 2027. The form shows 5 working days and "14 → 9 if approved". The 5 days are held at
  once. The line manager approves; the balance is 9. The employee cancels before 1 February; the balance is 14 again.

**In scope for 10 January 2027**

- Leave types with a unit (`day` only), a longest-request limit and a carry-over limit; the approver settings: one position per company
  and a fallback position for the group.
- Entitlements one by one and in bulk, the opening carry-over, the list of employees with no entitlement.
- Full-day and half-day requests, back-dated up to 30 days, counted with MOD-0362's calendar.
- Approval by the line manager, the next filled seat above, the company's position or the group's fallback; a reject reason from a
  closed list; leave that needs no approval, with a notice to the manager; cancellation by the employee and by HR.
- Leaves affected by a later calendar change, and the day return (last in the order, §Slice Notes).

**Right after 10 January — not in this pack's slices, only in §Follow-up Items:** hourly leave, collective leave, HR entry
on behalf of an employee, early return, approval hand-over, company calendar, balance movement list.

**Out of scope:** sickness and medical reports, documents, free text, attendance, schedules, MOD-0315 views.

## Ownership and Boundaries

### Owns

The entities of §Owned Objects; module code `leave`; permission namespace `leave.*`; API prefix `api/v1/leave`.

### Does NOT own (consume through ports, never re-implement)

| Concern | Owner | How this pack uses it |
|---|---|---|
| Employee, hire date, status, company | **MOD-0251** | its employment summary (its slice DL-9) through `ILeaveEmployeeGateway`; never writes |
| Account ↔ person link | **MOD-0360** (MOD-0251 A-1, its prerequisite Ö-7) | only inside HcmService's `/me` read |
| Person's display name | **MOD-0288** person reference | read when shown, never stored |
| Company (legal entity) names and existence | **MDM** | `IWorkingCalendarLegalEntityValidator` on a settings write, because it tells "not valid" from "could not be checked"; the company list is read by the settings screen |
| Seat, reporting line, position holders | **MOD-0288** position assignments | `ILeaveOrgGateway` and the shared `ILineManagerResolver` |
| Approval workflow and decisions | **MOD-0023** | started, cancelled and read in process; this module has no approve endpoint |
| Task Center card | **MOD-0024** | leave's own `IApprovalSourceResolver` in its own folder |
| Working days, holidays, closures, make-up days | **MOD-0362** (with FU02, FU03) | `IWorkingCalendarProvider` and `GetWorkingCalendarByIdQuery`, both in process, read only; nothing there changes |
| Audit, notifications, jobs, permissions | platform services | existing seams, unchanged |
| Role "Employee" and account linking at hire | identity side | expected contract in §Dependencies; not built here |

### Not to be confused with

- **DitenHumanCapitalService "Time, Attendance & Leave"** (`hcm.time-attendance-leave.*`, route `/api/time-attendance-leave`,
  port 5063). Measured 2026-12-24: it stores readiness records only and its `TimeAttendanceLeaveGuard` refuses to mark leave
  requests or balances ready. Its page is visible in the menu (`HumanCapitalManifestProvider.cs`, page
  `TIME_ATTENDANCE_LEAVE`). This pack reuses nothing of it. Its menu entry is hidden, not deleted (K-İ26):
  slice DL-11, §Repo Scope.
- **MOD-0280-FU01** — same parent and service; separate collections, keys and module code.

### Placement deviation (ADR-005)

The module runs in `Diten.Platform`, not in `Diten.HcmService`. Reason, trigger and extraction path are in ADR-005. Code there
needs XMC-001 consent (§Dependencies P-1).

## Owned Objects

### Runtime entities (`TenantScopedEntity`, Mongo, tenant-first indexes)

| Entity | Collection | Purpose |
|---|---|---|
| `LeaveType` | `leave_types` | Tenant catalogue of leave types |
| `LeaveSettings` | `leave_settings` | One per tenant: the group's fallback approver position |
| `LeaveCompanyApprover` | `leave_company_approvers` | One per (tenant, company): the company's approver position; unique index (`TenantId`, `LegalEntityId`) |
| `LeaveEntitlement` | `leave_entitlements` | One per (employee, year, type): entitled days, opening carry-over, carried-over days |
| `LeaveBalance` | `leave_balances` | Ledger per (employee, year, type); the only place a balance is written |
| `LeaveRequest` | `leave_requests` | One request with its day count per year, type snapshot, status and approval link |
| `LeaveEmployeeLock` | `leave_employee_locks` | One per employee; its `Version` is raised in every submit and release, so two writes for one person never interleave, also for types that do not reduce the balance |
| `LeaveEmployeeSnapshot` | `leave_employee_snapshots` | Cached employment summary for HR lists only; never opens a request |
| `LeaveSyncRun`, `LeaveSyncUnmatched` | `leave_sync_runs`, `leave_sync_unmatched` | Sync monitoring: counts, and one row per employee that could not be matched (id and reason code only) |
| `LeaveCarryOverRun`, `LeaveCarryOverMark` | `leave_carry_over_runs`, `leave_carry_over_marks` | Year-end run (monitoring) and the unique mark per (employee, closing year, type) that makes each row apply once |

**No record of this module is ever deleted, neither hard nor soft:** types are deactivated, requests cancelled, entitlements set to a new value. `IsDeleted`
from the base class stays false and every read filters on it; the repository interfaces offer no delete. So no entity declares `DeletedAt`. The base class
does not have it, and FU01's nine TimeEntry entities do not declare it either. The repository rule asks for the field (R-5) and knows one type for it,
`DateTimeOffset?` (`entity-base-template.md`; every entity of Platform and HcmService that has it). If a later revision brings a delete, the field comes with that
type and with its own entry in the shared date inventory; it is never a `DateTime`.

### CQRS (one feature folder `Features/Leave/`)

- **Types:** `CreateLeaveType`, `UpdateLeaveType`, `ActivateLeaveType`, `DeactivateLeaveType`; `GetLeaveTypeList`, `GetLeaveTypeById`.
- **Settings:** `SetLeaveGroupApprover`, `SetLeaveCompanyApprover`; `GetLeaveSettings`, `GetLeaveApproverPositionOptions`.
- **Entitlements:** `SetLeaveEntitlement`, `BulkSetLeaveEntitlements`, `RunLeaveYearEndCarryOver`, `ApplyLeaveCarryOverRow`
  (system, one per row), `AdjustLeaveCarryOver`; `GetLeaveEntitlementList`, `GetMissingLeaveEntitlements`, `GetLeaveEmployeeOptions`.
- **Requests:** `SubmitLeaveRequest`, `ResubmitLeaveRequest`, `CancelLeaveRequest` (own), `CancelLeaveRequestByHr`,
  `ReturnLeaveDays` (HR), `FinalizeLeaveDecision`, `RecheckLeaveSettlement`; `PreviewLeaveRequest`, `GetMyLeaveRequests`,
  `GetMyLeaveBalance`, `GetLeaveRequestById`, `GetLeaveApprovals`, `GetLeaveRequestList` (HR), `GetAffectedLeaveRequests` (HR).
- **System:** `SyncLeaveEmployeeSnapshots`; `GetLeaveSyncRunList`, `GetLeaveSyncUnmatchedList`.

### Ports, providers, services

| Object | Purpose |
|---|---|
| `ILeaveEmployeeGateway` | The three employment-summary reads (§External Calls). Production registers the closed `UnavailableLeaveEmployeeGateway` until DL-4. `FakeEmployeeGateway` comes only from a test host or, in the `Development` environment only, from the setting `Leave:EmployeeGateway = Fake` |
| `ILeaveOrgGateway` | Primary seat and position holders. Read **before** the calendar; a failed read stops the submit (§Runtime Constraints 3) |
| `LeaveApproverResolver` | The four steps of §Runtime Constraints 12; never the person; none → refused |
| `LeaveApprovalService` | Installs the approval definition, start, settle, decision read (§Approval Protocol). Shape of FU01 `TimesheetApprovalService`; FU01's `CancelAsync` and `RetireSubmissionAsync` are **not** reused, because they continue past an unsettled start |
| `LeaveRequestWriter` | The one place a request changes state together with balances and the lock, in one `IPlatformTransactionExecutor` transaction |
| `LeaveBalanceLedger` | The single writer of `LeaveBalance`; conditional on `Version` |
| `ILeaveCalendarGateway` | One answer per day: counts 0, 0.5 or 1, with the calendar's reason code, or "not known". The only place that reads MOD-0362 and the tenant's country and time zone (§Runtime Constraints 2, 3); remembers its answers inside one request only |
| `LeaveDayCounter` | Day count over `ILeaveCalendarGateway`, per calendar year |
| `LeaveDecisionFinalizer` | Applies one MOD-0023 outcome once per (instance, outcome) |
| `LeaveOwnRecordGuard` | Refuses an HR action on the caller's own record (K-İ12) |
| `LeaveNotifier` | Event-code e-mails in FU01's `TimeEntryNotifier` shape: marked before the send, never throws |
| `LeaveApprovalSourceResolver` | Task Center card (object type `leave-request`); app-relative deep link |
| `LeaveManifestProvider` | Pages, actions, permissions, notification events |
| `LeaveDecisionSweepJob`, `LeaveEmployeeSyncJob` | Hangfire jobs, each behind its own `EnabledJobs` id. **Correctness never depends on a job** |

### API (`api/v1/leave`)

`GET /me/requests?year&status` · `GET /me/balance?year` · `POST /requests/preview` · `POST /requests` · `GET /requests/{id}` ·
`POST /requests/{id}/resubmit` · `POST /requests/{id}/cancel` · `GET /approvals?view=waiting|decided` · `GET /admin/requests` ·
`GET /admin/requests/affected` · `POST /admin/requests/{id}/cancel` · `POST /admin/requests/{id}/recheck` ·
`POST /admin/requests/{id}/return-days` · `GET /types` · `GET /types/{id}` · `POST /types` · `PUT /types/{id}` ·
`POST /types/{id}/activate` · `POST /types/{id}/deactivate` · `GET /settings` · `GET /settings/positions?legalEntityId&search` ·
`PUT /settings/group-approver` · `PUT /settings/company-approvers/{legalEntityId}` · `GET /entitlements` ·
`GET /entitlements/missing` · `GET /entitlements/employees?search` · `PUT /entitlements` · `POST /entitlements/bulk` ·
`POST /entitlements/year-end` · `POST /entitlements/{id}/carry-over` · `GET /admin/sync-runs` · `GET /admin/sync-runs/{id}/unmatched`.

Approve and reject are MOD-0023's own endpoints. Lists take `page` and `pageSize` (at most 100). There is no export and no import
endpoint. Measured 2026-12-24: no `api/v1/leave` route and no `Features/Leave` code exists; only DL-0's three AuthService keys do.

## Entity Fields

### `LeaveType` (Slim form — 8 user fields)

| Field | Type | Required | Rule |
|---|---|---|---|
| `Code` | string | yes | `^[A-Z][A-Z0-9_]{1,31}$`, tenant-unique, never changes; class under RCS-001 below |
| `LabelText` | string | yes | at most 200 characters; one text shown in every language |
| `Category` | enum | yes | `annual` · `excuse` · `unpaid` · `other`; `health` exists but is **locked** (no API, seed or screen can set it); fixed at creation |
| `Unit` | enum | yes | `day` only; `hour` is reserved and refused (K-İ11). Fixed at creation |
| `ReducesBalance` | bool | yes | false for `unpaid`; locked once any entitlement exists for the type (K-İ15) |
| `RequiresApproval` | bool | yes | default true |
| `MaxDaysPerRequest` | decimal(4,1) | no | 0.5–365, step 0.5; empty = no limit (K-İ9). Compared with the counted days |
| `CarryOverLimitDays` | decimal(4,1) | no | 0–365, step 0.5, only when `ReducesBalance`; empty = everything carries over (K-İ10) |
| `IsActive` | bool | system | changed by activate / deactivate, not in the form |
| `HasEntitlements` | bool | system | set once by the first entitlement of the type (below) |

No description, no "document required". Road leave (K-İ16) is an ordinary type HR creates: category `unpaid`, does not reduce the
balance, `MaxDaysPerRequest = 4`. The system enforces the 4 per request; the yearly cap is a legal question (L-6).

- **Record code class (RCS-001 §2, §5.6): İKİSİ DE.** Reason: few, permanent records whose code HR reads and chooses with a meaning, the same
  case as the rule's own "Görev Türü" row. What the class asks and this version does not do is R-10: the shared code service issues only
  automatic types today (`RecordCodeTypeCatalog`), so the system proposes no code. No reason is asked, because the code can never be changed. The
  pattern has no hyphen, so a typed code can never equal an automatic one (§5.9).
- **The lock of `ReducesBalance` holds against a race.** The first entitlement of a type writes `HasEntitlements = true` on the type in its own
  transaction and raises its `Version`, on the condition that the type still is active and reduces the balance; a type update is conditional on the type's `Version`.
  Both write the same document, so one of two simultaneous calls loses with 409 `LEAVE_CONCURRENCY_CONFLICT`.

### `LeaveSettings` and `LeaveCompanyApprover` (K-İ2, K-İ19)

| Field | Type | Required | Rule |
|---|---|---|---|
| `LeaveSettings.GroupApproverPositionId` | uuid | no | a usable MOD-0288 position of the tenant (not archived, not `Closed`); the group's fallback |
| `LeaveCompanyApprover.LegalEntityId` | uuid | yes | a referenceable company of the tenant (MDM); one row per company |
| `LeaveCompanyApprover.PositionId` | uuid | no | a usable MOD-0288 position of the tenant; it may belong to **another** company (shared HR). Empty = not chosen |

A position has no company field and none is added: its company is `Position.OrganizationUnitId` → `OrganizationUnit.LegalEntityId`. Each row has its
own `Version`. `GET /settings` answers the fallback and every stored company row, each with the position's name, unit and company, the people who
hold it **today**, and its state: `ok` · `vacant` · `archived`. A change affects new submissions only.

### `LeaveEntitlement`

| Field | Type | Required | Rule |
|---|---|---|---|
| `EmployeeId` | uuid | yes | MOD-0251 employee id |
| `Year` | int | yes | 2000–2100, calendar year |
| `LeaveTypeId` | uuid | yes | active, `ReducesBalance = true` |
| `EntitledDays` | decimal(5,1) | yes | 0–365, step 0.5 |
| `OpeningCarryOverDays` | decimal(5,1) | no | days brought from before this system (K-İ1); 0–365, step 0.5, not above the type's carry-over limit. Accepted only while the employee has **no** entitlement row of the previous year for the same type, so it can never meet a system carry-over |
| `CarriedOverDays` | decimal(5,1) | system | written only by the year-end run and the adjust |

Unique index (`TenantId`, `EmployeeId`, `Year`, `LeaveTypeId`). As in FU01, every unique index of this module covers live rows only (`IsDeleted = false`).

**Reduction floor.** After any change, `EntitledDays + OpeningCarryOverDays + CarriedOverDays` must stay at or above
`TakenDays + ReservedDays + CarriedOutDays`; otherwise 409 `LEAVE_ENTITLEMENT_BELOW_USED`. The version check runs first and the
answer carries only the code. Example: entitled 14, taken 5, reserved 3 → the total may not go below 8, before and after the 3
days are approved. Entitled 5 + carried 5 with taken 8: entitled may go down to 3, not to 2.

### `LeaveBalance`

`EntitledDays`, `OpeningCarryOverDays`, `CarriedOverDays`, `ReservedDays` (pending), `TakenDays` (approved), `CarriedOutDays`
(moved to next year), `CarryOverCorrectionNeeded` (days came back to a year already carried over).
**Remaining = entitled + opening + carried over − reserved − taken − carried out.** Unique as the entitlement.

### `LeaveRequest`

| Field | Rule |
|---|---|
| `EmployeeId`, `PersonId`, `RequesterUserId` | resolved on the server from `/me`, never from the body. `PersonId` is only the id with which the name is read when shown |
| `LeaveTypeId`, `TypeSnapshot` | the type, and its code, category, unit, reduces-balance and requires-approval at submit; later type changes do not touch the request |
| `StartDate`, `EndDate`, `HalfDayPart` | start ≤ end, at most 366 days; half day `morning` · `afternoon` only when start = end, otherwise `none` |
| `DayCount`, `YearAllocations` | computed by `LeaveDayCounter`; a request over 31 December is split into both years |
| `IsBackDated` | true when `StartDate` is before the local today of the submit |
| `Status` | `Pending` · `Approved` · `Rejected` · `Cancelled` · `Withdrawn` (closed by the approval system without a decision) |
| `SubmissionKey`, `SubmissionNumber` | key sent once per "Send" click; number is 1 at submit and +1 at each resubmit |
| `WorkflowStartState` | `NotNeeded` · `Unconfirmed` · `Started` · `NeedsReconciliation` · `Closed`. Every step out of `Pending` sets `Closed` in the same transaction |
| `PendingIntent` | `none` · `cancel` · `resubmit` · `cancel-by-hr`; stored before any MOD-0023 call (§Approval Protocol) |
| `StartLeaseId`, `StartLeaseUntilUtc` | courtesy guard only; correctness does not depend on it |
| `StartFacts` | every input of MOD-0023's start fingerprint: definition id (§Approval Protocol 1), object type / id / ref, candidate approvers, reason code (none), comment-required (false), evidence-required (false), due-at (none) |
| `SeatLegalEntityId`, `EmploymentLegalEntityId` | the company of the primary seat's unit, and the company in the employee record; both stored at submit and again at resubmit (§Runtime Constraints 12) |
| `WorkflowInstanceId`, `ApproverResolution` | `line-manager` · `chain` · `company-position` · `group-fallback` |
| `RejectReasonCode` | closed list below; `UNSPECIFIED` when MOD-0023 holds another code |
| `DecidedByUserId`, `DecisionAppliedAtUtc` | who decided and when it was applied |
| `CancelledByUserId`, `CancelReason` | reason only for an HR cancel |
| `ReturnedDays` | sum given back by HR after a calendar change |
| `InformedUserIds` | managers told about a leave that needs no approval; also their read right |
| `NotificationMarks` | one mark per (event, submission) |

Every time field this module declares is a UTC `DateTime`, as in `ApprovalTask.EscalationNextLookAtUtc`; no `DateTimeOffset` property is declared in the Domain or
Infrastructure project, and no `DeletedAt` (§Owned Objects). `CreatedAt` and `UpdatedAt` come from the shared base class. A `DateTime` can be
compared in the database, and the shared list of `AuditDateTimeOffsetRegressionInventoryTests` stays untouched.

### Closed code lists

| List | Values |
|---|---|
| `RejectReasonCode` (K-İ6, K-İ17) | `LEAVE_REJECT_TOO_LONG` (too long, ask for less) · `LEAVE_REJECT_TEAM_COVERAGE` (not enough people in the team) · `LEAVE_REJECT_BUSY_PERIOD` · `LEAVE_REJECT_OTHER_DATE` (date not suitable) · `LEAVE_REJECT_TALK_FIRST` (talk to your manager first) |
| `CancelReason` (HR) | `ENTERED_IN_ERROR` · `NOT_TAKEN` · `HR_DECISION` |
| Carry-over adjust reason | `RELEASE_AFTER_CARRY_OVER` · `ENTRY_ERROR` · `HR_DECISION` |
| Unmatched reason | `NOT_FOUND` (MOD-0288 has no person with the row's `personId`) · `NOT_ACTIVE` (that person record is not active, the employment is) · `OVERLAP` (two active employees name the same person) · `INVALID_ROW` (a required field is empty or `status` is unknown) |
| Bulk row result | `entered` · `skipped-already-entered` · `skipped-own-record` · `skipped-not-active` · `failed` |

### `LeaveEmployeeSnapshot`

The summary fields of MOD-0251 DL-9 (`employeeId`, `personId`, `employeeNumber`, `status`, `asOf`, `activeAsOf`, `hireDate`, `firstHireDate`,
`terminationDate`, `legalEntityId`, `employmentType`, `version`, `updatedAtUtc`) and `SyncedAtUtc`. No name, birth date, national id
or contact data. "Active" always means `activeAsOf`, never `status`: a hired person who has not started yet is not active. A start day passes without the
record changing, so the sync reads the whole list once a day and uses `updatedSince` only in between.

## Repo Scope

Only after approval and consent. `src/` is `services/Diten.Platform/src/`.

- **Leave's own files:** `src/Diten.Platform.Domain/Entities/Leave/**`, `src/Diten.Platform.Domain/Enums/Leave/**`,
  `src/Diten.Platform.Domain/Repositories/ILeaveRepositories.cs`, `src/Diten.Platform.Application/Features/Leave/**`,
  `src/Diten.Platform.Infrastructure/Persistence/Repositories/LeaveRepositories.cs`,
  `src/Diten.Platform.Infrastructure/Persistence/Schema/PlatformSchemaManifest.Leave.cs`,
  `src/Diten.Platform.Infrastructure/Services/LeaveLinks.cs`, `src/Diten.Platform.API/Controllers/LeaveController.cs`,
  `services/Diten.Platform/tests/Diten.Platform.Application.Tests/Leave/**`.
- **One shared test, lines added only (DL-5, DL-16):** `services/Diten.Platform/tests/Diten.Platform.BackgroundJobs.Tests/BackgroundJobContractsTests.cs` compares the
  whole list of scheduled jobs; each new job id is one new line. `AuditDateTimeOffsetRegressionInventoryTests.cs` is **not** in scope: a new entry there
  would also change its fixed count and fingerprint, and the time-field rule of §LeaveRequest makes it unnecessary.
- **New path:** `src/Diten.Platform.Infrastructure/Services/Leave/**` — the HTTP client of the employment summary and its
  service-token source (DL-4, DL-16).
- **One changed line in another module's file (DL-11, K-İ26):** `src/Diten.Platform.Application/Features/HumanCapital/SelfRegistration/HumanCapitalManifestProvider.cs`,
  page `TIME_ATTENDANCE_LEAVE`: the "visible in navigation" value `true` → `false`. Nothing else in that file. The manifest handler writes this
  value again at every Platform start (`RegisterModuleManifestCommandHandler`), so the entry disappears for every tenant with the next
  deployment; page, address, keys and data stay. No protected file is needed.
- **What the approval word asks for (XMC-001).** The consent of 2026-10-30 names the old slices DL-1, DL-2, DL-3, DL-4, DL-6 and DL-7. The
  owner's "onayla" for this version also asks consent in `Diten.Platform` for: every slice DL-1…DL-9 and DL-16…DL-19 with the paths above, the
  new path, the added lines in the shared test, and the one changed line. The approval text must name each; what it does not name stays open.
  No calendar or Working Hours file changes. The change in MOD-0024 (§Task Center card, five files) is **not** part of this consent: that consent is not given yet and is asked separately.
  Closing "Delegate" on the leave card (§Task Center card, K-İ30) changes MOD-0024 too and belongs to that separate consent.
- **Shared registration files, lines added only** (a trailing comma on the last item and a `using` line count as additions):
  `PlatformCollections.cs`, `SchemaProfile.cs`, `PlatformSchemaManifest.cs`, both `DependencyInjection.cs`,
  `PlatformRecurringJobRegistrar.cs`, `NotificationTemplateSeed.cs`.
- **Web:** `frontend/Diten.Web/Controllers/LeaveController.cs`, `Views/Leave/**`, `wwwroot/assets/js/Leave/**`,
  `Resources/Views/Leave/**` (7 languages), `frontend/Diten.Web/tests/leave-*.test.js`,
  `frontend/Diten.Web.Tests/Controllers/Leave*Tests.cs`; and, keys added only, `Services/Help/PageHelpCatalog.cs`,
  `Resources/PageHelpResource.{7 languages}.resx`, `Resources/SharedResource.{7 languages}.resx` (`Nav.Module.LEAVE`,
  `Nav.Page.*` and `Help.*` of §Layout & Shell Contract's page codes, the row names of the role screen under `Perm.Entity.`, and the notification
  event names).
- **Records:** this pack, the FU02 line of the HCM domain-config, this module's row in
  `execution/registries/module-implementation-status.md`.
- **Gateway pair:** a separate integration-agent task.

## Protected Paths

- `.antigravity/**`; `frontend/Diten.Web/Views/Shared/_Layout.cshtml`; Archive folders; other domains' `execution/domains/**`
- `gateway/Diten.ApiGateway/**/ocelot.json` (integration-agent only)
- `services/Diten.HcmService/**` and every MOD-0251 file; `services/Diten.HumanCapitalService/**`; `services/Diten.AuthService/**`
- In `Diten.Platform`: `Features/HumanCapital/**` except the one line of §Repo Scope; `Features/TimeEntry/**`, `Features/Workflow/**`, `Features/WorkAggregation/**`, `Features/Tasks/**`,
  `Features/WorkingHours/**`, `Features/WorkingCalendar/**`, `Features/TenantOrganization/**` — patterns are copied, files are not edited

## Dependencies

### Prerequisites in other places

| # | What is missing (measured 2026-12-24 in this branch) | Who | Size | Slices that wait |
|---|---|---|---|---|
| P-1 | XMC-001 consent for everything §Repo Scope names under "What the approval word asks for"; the 2026-10-30 consent names the old slices only | owner | asked with the approval word, not separately | every slice that writes in `Diten.Platform` |
| P-2 | Employment summary: no endpoint exists. `/me`, by id, and the **list** read. The list is optional in MOD-0251 DL-9 but required here: bulk entry, the missing list, the employee picker and HR's name search need it. **To be settled before that contract is frozen:** the list is required, it can be read without `updatedSince`, and each row carries `activeAsOf` | MOD-0251 DL-9 | its pack says 3–5 h, but DL-9 is the last link of a chain: it waits for that pack's DL-6 and DL-8 (and through them its earlier slices), Ö-7 and the Ö-3 addition | DL-4 (first two), DL-16 (list) |
| P-3 | Account ↔ person link: no person field on a user | MOD-0360 (MOD-0251 Ö-7) | its pack says 3.5–5.5 h; the identity side accepted the work. **HR's accounts are linked first** (K-İ25) | DL-4 acceptance; without it every `/me` is 404 and no HR user can act |
| P-4 | Service token Platform → HcmService: the pair is not in `ServiceIdentityTokenAudiencePolicy`; HcmService has no service-token reader for it. A separate audience for this read | MOD-0018 (Ö-3 addition), MOD-0251 DL-9 | 0.5–1 h | DL-4, DL-16 |
| P-5 | The Task Center card of a leave approval. Measured: every open approval offers reject and "request info" with required free text, and an optional note on approve and delegate (`WorkItemProjectionService.BuildActionableActions`). The text can hold health information and stays in MOD-0023. Leave cannot close this from its own files: the resolver has no answer about actions, and the dispatcher knows only the task id | MOD-0024; **not** the same change as MOD-0251's Ö-8, which covers only `restrictedContent` types and brings no reason list; leave does not use that kind of definition | 1–2 h | **DL-4**, because DL-4 opens real use |
| P-7 | Gateway pair (§Gateway / API Routing Decision). P-6 was dropped in revision 14; its number is not used again | integration-agent | 0.5 h | DL-10 and every screen's end-to-end proof |

### Data and rights that must be ready before the first real use

1. The tenant has the module `leave` assigned; HR users hold the HR keys, at least **two** of them (K-İ12), with accounts linked to
   their person records (K-İ25), and MDM's `mdm.legal-entities.read`: without it neither the company list nor a company setting works. An HR user sees every company
   only because the tenant-wide HR key was given explicitly (K-İ20, as MOD-0251 A-4).
2. Position assignments with reporting lines are entered in MOD-0288 (BL-071). Each company's approver position
   and the group's fallback are chosen and have a holder; best a fallback with two holders, because nobody approves the own leave.
3. MOD-0362 has the calendars of the years people ask for (2027; also 2028 for a leave over 31 December 2027).
4. Approvers hold `platform.workflow.tasks.approve` and `.reject` and `leave.approvals.read`. Nothing checks this at submit.
5. HR has created the leave types and entered the entitlements.
6. Operations have switched on the two jobs under `EnabledJobs` (every job is off by default) and set the service identity of P-4. Without the sync
   job HR's lists stay empty; without the sweep a decision is applied only when somebody opens the request.

### Expected contract with the identity side (not built here)

The identity side accepted this work (owner, 2026-12-24). It is not built here; this is what leave expects.

- An active employee whose account is linked holds the role "Employee"; it is withdrawn when the employment ends, and manually
  given roles are not touched.
- The role opens only: `leave.requests.read`, `leave.requests.create`, `leave.requests.cancel`, `leave.types.read` and
  `leave.approvals.read`. It never carries an HR key.
- Without a link, `/me` answers 404: this module shows its "account not linked" panel and offers no request.
- External contractors do not get the role at first.

### Task Center card (P-5)

K-İ23 stands: in the end the card offers the closed list. Until then the owner's decision K-İ29 (2026-12-25) holds. It matters from **DL-4** on: DL-4 opens the real
employee adapter, so from there a real manager sees the card. Before DL-4 no real request can exist. **DL-4 does not start its acceptance, and the adapter is not
switched on, before everything under "DL-4 waits for" below is there.**

**The card is closed for free text (K-İ29).**

- *Card:* "Approve" and the link to the detail page stay. No reject, no "request info", and no note on anything the card still offers. Reject is done on the detail page.
- *Server:* for object type `leave-request`, read from the task's own instance, the dispatcher refuses `reject` and `requestInfo`. It refuses every other action when
  `Comment`, `Reason`, `Note` or `EvidenceRef` holds text, or when `ReasonCode` is neither empty nor `LEAVE_APPROVED`. It does not drop the text silently; a refused call sends
  nothing to MOD-0023. The idempotency key stays a technical value and is not checked.
- *Who:* MOD-0024, recorded first in its pack `MOD-0024-WC1-work-item-provider-projection.md` (card, resolver) and in
  `execution/portfolio/delivery-capability-packs/DCP-004-provider-action-dispatch.md` (the dispatcher); consent XMC-001 is not given yet and is asked separately; 1–2 h. Files:
  `Features/WorkAggregation/Services/IApprovalSourceResolver.cs` (which actions an object type allows, default "all"), `WorkItemProjectionService.cs`,
  `Providers/WorkflowApprovalWorkItemActionDispatcher.cs`, `WorkItemProjectionServiceTests.cs`, `WorkItemActionDispatchTests.cs`. The answer goes by object type, not by the
  resolver's data: a failing resolver would otherwise bring all buttons back.
- *DL-4 waits for:* this change on main **and DL-12**, because the detail page is then the only place to reject. Between the two the order is free: until DL-4
  nobody real needs to reject.
- *Shown in DL-4 (AC-120):* the leave card has no reject, no "request info" and no note, also when leave's resolver fails; a direct call of the two actions, and any
  other action with text in one of the four fields or with an unknown reason code, is refused and MOD-0023's log has no new row; a timesheet card keeps its four actions and its
  note; sabotage evidence: without the object-type rule the buttons are back.

**"Delegate" is closed on the leave card (K-İ30, 2026-12-25).**

- *Why:* MOD-0023 checks only that the new person is a user, and is neither the one who delegates nor the employee (`WorkflowTaskTransitionSupport.DelegateAsync`). So the
  approval could go to somebody outside the order of §Runtime Constraints 12, who would see the dates and the remaining days and could approve.
- *Card and server:* the leave card has no "Delegate"; for object type `leave-request` the dispatcher refuses `delegate` and sends nothing to MOD-0023.
- *Who:* MOD-0024, recorded first in `MOD-0024-WC1-work-item-provider-projection.md` and `DCP-004-provider-action-dispatch.md`; consent XMC-001 as above, asked separately. Files:
  `IApprovalSourceResolver.cs`, `WorkItemProjectionService.cs`, `WorkflowApprovalWorkItemActionDispatcher.cs` and their two test files. Alone 1–2 h; one change when these files
  change for K-İ29 as well.
- *DL-4 waits for:* this change on main.
- *Shown in DL-4 (AC-120):* no "Delegate" on the leave card, also when leave's resolver fails; a direct call is refused and the approvers stay the same; a timesheet card keeps
  "Delegate"; sabotage evidence: without the object-type rule the button is back.
- *Known limit:* MOD-0023's own endpoint (`POST …/workflow/tasks/{id}/delegate`) and its task page still delegate for a user with `platform.workflow.tasks.delegate`. Closing
  that is a change of MOD-0023 and is not asked here.

**Later: the closed list in the card (K-İ23).** MOD-0024, 2.5–4 h, no slice of this pack waits: `WorkAggregationModels.cs`, the projection and the
dispatcher, `WorkCenterNext/app.js` and `fixture-contract.js`, the seven `WorkCenterNextIndex` resx files, tests.

MOD-0023's own endpoints and its task page still take a comment. Leave never sends, copies or shows one.

### Existing pieces this pack relies on (read in code 2026-12-24)

`IPlatformTransactionExecutor`; `ILineManagerResolver`; `ITaskSeatDirectory`; `IPersonReferenceRepository`; `IWorkingCalendarProvider`; `GetWorkingCalendarByIdQuery`; `ITenantRegistryRepository.GetByIdAsync` (read only);
MOD-0023's start, cancel and `SupersedeWorkflowHalfStartCommand`; `IApprovalSourceResolver`; the notification dispatch FU01 uses; the
AuthService explicit-grant set with leave's three keys (commit `5bdf42fa4`, on origin/main). MOD-0003 and MOD-0037 are not built;
the interim is in ADR-005 addendum 1.

## External Calls

Every call this module makes or receives, with who is asking and what happens when it fails.

| Call | Caller identity and right | Fails or times out | Stops halfway | Exists |
|---|---|---|---|---|
| `GET /api/v1/hcm/employees/me/employment-summary?asOf=` (HcmService, via Gateway) | the user's own JWT, forwarded; no permission key on that endpoint | 404 → `LEAVE_EMPLOYEE_NOT_LINKED`; anything else or 3 s → 503 `LEAVE_EMPLOYEE_SERVICE_UNAVAILABLE`; one retry on a transient answer | read only | no (P-2, P-3) |
| `GET /api/internal/hcm/employees/{id}/employment-summary?asOf=` (direct, not in the Gateway) | service token of `Diten.Platform`; **this module** has already checked the HR key and the caller's own `/me` | 404 → `LEAVE_EMPLOYEE_NOT_FOUND`; else 503 as above | read only | no (P-2, P-4) |
| `GET /api/internal/hcm/employment-summaries?updatedSince=` | service token; runs without a user | run ends with an error code; the old snapshot stays | page by page, each row idempotent on (`employeeId`, `version`) | no (P-2, P-4) |
| `IWorkingCalendarProvider.IsWorkingDayAsync` (MOD-0362, in process), one call per day and scope in a request | system read, tenant from the server context; the query is sent in process, so no calendar key is asked of the user | never throws; an answer that is not `resolved` has no value → 409 `LEAVE_CALENDAR_UNRESOLVED` (§Runtime Constraints 3) | read only | yes |
| `GetWorkingCalendarByIdQuery` (MOD-0362, in process), only for a half-holiday day, at most two calendars a year | the same | not found or an exception → 409 `LEAVE_CALENDAR_UNRESOLVED` | read only | yes |
| The tenant's own record: country and time zone (`ITenantRegistryRepository.GetByIdAsync`, in process), once per request | system read; the id comes from the server context | not found or an exception → 503 `LEAVE_ORGANISATION_UNAVAILABLE`, nothing written | read only | yes |
| Positions with unit and company, seats, line manager, holders (MOD-0288, in process; HR needs no `platform.positions.read`) | system read | exception → 503 `LEAVE_ORGANISATION_UNAVAILABLE`, nothing written | read only | yes |
| Company check on a settings write (`IWorkingCalendarLegalEntityValidator` → Gateway → MDM `lookup-validation`; used as it is). `ILegalEntityReferenceValidator` is not used: it answers the same 404 for every failure | the HR user's JWT, forwarded; MDM asks `mdm.legal-entities.read` | not found or not active → `LEAVE_COMPANY_INVALID`; right missing (403), outage or 3 s → 503 `LEAVE_COMPANY_CHECK_UNAVAILABLE`, nothing written | read only | yes |
| `GET /api/legal-entities/lookup` (settings screen and company filters, browser → Gateway) | the HR user's JWT; `mdm.legal-entities.read` | the screen says the companies could not be read; stored rows stay | read only | yes (FU01's settings use it) |
| Person names (MOD-0288, in process) | system read | the list shows the employee number | read only | yes |
| Approval definition: find, create, publish (MOD-0023, in process, before the submit transaction) | the employee's request; the commands check no key; pattern FU01 `EnsureTemplateAsync` | 503 `LEAVE_APPROVAL_DEFINITION_UNAVAILABLE`, nothing written | created but not published → the next submit publishes it; two at once → one definition | yes |
| Approval start (MOD-0023, in process) | the **employee** as starter; the command itself checks no permission key, this module checks `leave.requests.create` | request stays `Unconfirmed`, days held | §Approval Protocol | yes |
| Approval cancel, half-start close (MOD-0023, in process) | the employee, or the HR officer who cancels. Measured: `CancelAsync` has no starter condition; a repeat of the same key by **another** actor is refused | re-read decides | §Approval Protocol | yes |
| Approve / reject (`POST …/workflow/tasks/{id}/approve` and `/reject`, browser → Gateway) | the approver's JWT with MOD-0023's keys and being a candidate; the starter is refused | the page shows MOD-0023's answer and reads again | decision is read later (finalize) | yes |
| Task Center asks leave for the card | the reader's request | card falls back to the text stored at the start | read only | yes (seam) |
| Names of approvers and position holders (`IUserDisplayNameResolver` → AuthService) | the platform's internal key; tenant from the server context | 5 s; the screen says "name not available"; nothing is refused | read only | yes |
| E-mail dispatch (in process) | system | logged; the leave action has already succeeded | marked before the send: at most once | yes |
| Audit pipeline (in process) | actor from the server context | as the platform pipeline does today | §Audited Events | yes |

## Runtime Constraints

1. Mongo, tenant-scoped, nothing deleted (§Owned Objects); `TenantId` only from the server context; another tenant's id answers 404.
2. "Today" and every day boundary are in the tenant's time zone. **Country and time zone come from one read of the tenant record per request**
   (`ITenantRegistryRepository.GetByIdAsync` with the tenant of the server context): the country is `Tenant.Country`; the zone is `Settings.Timezone`, else
   `DefaultTimezone`, else UTC, the order `WorkingHoursProvider` uses. If the record cannot be read, whatever needs "today" or a day count answers 503
   `LEAVE_ORGANISATION_UNAVAILABLE` and writes nothing. UTC never stands in for a tenant that was not read. `IWorkingHoursProvider` is not used: it does not
   give the country, and it answers UTC after a failed read without saying so.
3. **Day count (MOD-0362).**
   - Weekends, public holidays and company closures do not count; a make-up working day counts; a half holiday counts 0.5.
   - **A half holiday on a day that does not count anyway counts 0** — a weekend day, or a day another entry closes fully. Example: a half holiday on
     Saturday 15 May 2027. The provider looks at entries before weekends and answers "working" with the reason `half_day_treated_as_working`. For such a day, and
     only then, the gateway opens the calendars that the same answer names (`ResolvedOverrideCalendarId`, `ResolvedCalendarId`) with
     `GetWorkingCalendarByIdQuery` (`CountryLayer: false`; a tenant may read its own override and the active country calendar). The day counts 0 when its weekday
     is in `EffectiveWeekendDays` of the override (without an override: of the country calendar), or when one of the two has another `active` entry with this
     `EffectiveDate` that is neither a half day nor a make-up day. The inheritance of the weekend is worked out by MOD-0362; this module does not repeat it.
   - **Which calendar.** Country of the tenant, and unit and company of the first seat of `ActiveForUserAsync` (the primary one when there is one): the same
     choice as `WorkingHoursProvider`, so leave and timesheet follow the same calendar.
   - **Inside one request each question is asked once:** one answer per (day, country, unit, company) and one per opened calendar, as `WorkingHoursProvider` does for
     many people (`dayKinds`). Nothing is remembered between requests, so a calendar change is seen by the next one.
   - **Exceptions are never merged.** The calendar picks one override: the organisation unit's, else the company's, else the
     tenant's. If a unit has its own override, the company's closure does not apply to it. This module only reads the answer.
   - A half-day request counts 0.5. On a half holiday the working half is the morning: a morning request counts 0.5, an
     afternoon request 0, a full day 0.5.
   - **Fail closed:** if one day of the range is not `resolved`, the tenant has no country, or the second read of a half holiday finds nothing, preview and
     submit answer 409 `LEAVE_CALENDAR_UNRESOLVED` and nothing is written. The seat is read first, through `ILeaveOrgGateway`; a failed read,
     or a seat whose position or unit is not found, answers 503 `LEAVE_ORGANISATION_UNAVAILABLE`.
   - A person without a seat is counted with the tenant's calendar; a closure of one company or unit cannot reach them.
   - **No event arrives when a calendar changes.** This module counts again when HR opens the affected list (item 8).
4. **Employee service down:** submit, preview, entitlement writes and HR actions with the own-record check answer 503 and write nothing.
   Reads go on: own requests by `RequesterUserId`, own balance by the `EmployeeId` of the caller's latest request. A caller with no
   stored request gets an empty list and 503 on `GET /me/balance`.
5. **Balance.** A pending request holds its days. A request above the remaining days of any of its years is refused. An approved request
   is never evaluated again. Nobody — manager or HR — can change the days of a request (K-İ17); HR only returns days (item 8).
6. **Data minimisation.** The card's own texts, the e-mail, the notification payload and the business part of an audit record carry
   only: type code and label, dates, half-day part, day count, status, reject reason code and request id. No person name, no free
   text, no document, no health data. Two authorised places show more: the **card and detail of an approver** show the remaining days
   of this type after approval, and the detail shows the person's name (the card's requester field is the Task Center's).
   Known risk, accepted: HR can give an `other` type a label that hints at health. The types page warns about it.
7. **Own record and linked account (K-İ12, K-İ25).** Every HR act on people's leave — set, bulk entry, year-end run, adjust, HR cancel, re-check,
   day return — first reads the caller's own `/me`. Not linked → 409 `LEAVE_OWN_RECORD_UNVERIFIED`; service down → 503; nothing
   written. Then the own record is refused: `LEAVE_OWN_RECORD_FORBIDDEN`. The year-end run is not a personal act: it treats every row by the same
   rule, the officer's own included. Reading lists, leave types and the approver settings need no link, so HR can prepare them earlier.
8. **Later calendar change (K-İ8, K-İ14).** `GET /admin/requests/affected` counts each pending or approved request of the asked
   period again (at most 500 per call; the answer says when it was cut). Fewer days → "return N days": HR presses, the **server** counts
   once more, in a new request, and gives back the difference. The list reads seats, positions and units once for all its rows (`ActiveAsync`, `GetByIdsAsync`) and
   asks the calendar as item 3 says, so its cost follows the different days and calendars, not the number of requests. More days → information only, never deducted. Not countable → shown as such. A person who
   moved to another company since may appear too; HR decides.
9. Correctness never depends on a job: a decided or closed approval is applied on every read of the request as well as by the sweep.
10. Browser → `/Leave/api/*` → Gateway 5000 → Platform 5057. No token or tenant id in scripts. No inline CSS.
11. Every page, action, key and event comes from `LeaveManifestProvider`, and a key is added there in the same change as its endpoint. Without the
    manifest a key still reaches AuthService through Platform's permission worker as a tenant key (`leave` is not a platform-admin
    module, `DefaultRolePermissionTemplate.ClassifyScope`), but it belongs to no page, and the module can be neither assigned nor shown.
12. **Who approves (K-İ2, K-İ19).** In this order, until a step has at least one person who is not the employee:
    1. the line manager(s); 2. the next **filled** seat above; 3. the holders of the position chosen for the employee's **company**;
    4. the holders of the group's fallback position.
    - **Steps 1 and 2** are the shared `ILineManagerResolver`. The chain follows `Position.ReportsToPositionId`, also into another company; a company
      border does not end it. The company setting is asked only when the chain has ended.
    - **Step 3, which company:** the company of the unit of the **primary** seat. Several seats → the primary one counts. No active primary seat →
      step 3 is passed. Measured difference: FU01's adapter and `ILineManagerResolver` take the **first** active seat, which is a non-primary one
      when no primary exists. This module therefore reads the company with `ITaskSeatDirectory.PrimarySeatsAsync` and does not copy FU01's
      read. Steps 1 and 2 keep the shared rule, so a person with only a secondary seat may still get that seat's manager.
    - **The employee record may name another company** (BL-071 keeps the two apart). The approver and the calendar follow the seat; HR's company
      column and filter follow the employee record. When both exist and differ the request is not stopped; HR sees "company differs
      between employee record and position" and corrects the source.
    - The employee is taken out at every step. A position that is not chosen, vacant, archived or `Closed` is passed. The last two are checked
      here, because `HoldersOfAsync` does not look at them.
    - Nobody at the end → 409 `LEAVE_NO_APPROVER`, nothing written. The employee reads "Nobody can approve this. Contact HR."; the settings
      screen warns HR. Never approved automatically.
    - The candidates are fixed when a submission starts. A later change of a setting, a seat or a company does not move a pending request: its
      approvers stay, HR can cancel it, the employee can cancel and ask again. A resubmit finds the approvers again.
    - **Nobody hands an approval over from the leave card (K-İ30).** Several approvers: any of the others decides. One approver who is away for some days: the request waits;
      asking again finds the same person, because the seat is still filled. One approver who has left: as soon as the seat assignment has ended in MOD-0288, a **new** request
      goes to the next step of this order; a pending one does not move, so the employee cancels and asks again (back-dated up to 30 days), or HR cancels. HR never approves.
      Until the hand-over of §Follow-up Items 5 exists, the only help for a longer absence is a second holder of that position in
      MOD-0288 with a non-primary assignment (a position has one primary at a time), and then asking again.
    - FU01 has one pool for the whole tenant (`TimeEntrySettings.TimeAdminPoolPositionId`) and is not touched (K-İ28).

### Approval Protocol

The link between a request and its MOD-0023 approval. File names refer to `Features/Workflow` and `Features/TimeEntry`.

**0. The approval definition.** Leave installs its own, as FU01 does: template code `leave-approval`, object type `leave-request`, one stage with one
approval step and `assignment.mode = candidates`; no evidence, no due time, no escalation rule. **It never requires a comment:** no
`options.rejectCommentRequired` (FU01's definition sets it to true, so its JSON is not copied) and no `requirements.commentRequired` on the step. The submit
finds or creates and publishes it after every check has passed and **before** its transaction opens, because `StartFacts` needs the definition id.
If it cannot be created or published: 503 `LEAVE_APPROVAL_DEFINITION_UNAVAILABLE`, nothing written. The preview installs nothing; a type that needs no
approval never asks for it.

An existing published definition is used as it is, after one check of its active version: does it require a comment, on reject or on the step
(`WorkflowDefinitionRuntimePlan`, same assembly)? An administrator can publish such a version. Then MOD-0023 would refuse every reject, because leave sends no comment;
the submit therefore answers the same 503 `LEAVE_APPROVAL_DEFINITION_UNAVAILABLE`, nothing is written, and the log names the reason. Leave never overwrites a version
an administrator published. A running approval keeps the version it started with.

**1. Submit.** One transaction writes the request (`SubmissionKey` unique) with its `StartFacts`, every affected balance row and the
employee lock. If the commit answer is lost: 503 `LEAVE_SUBMIT_OUTCOME_UNKNOWN`; the browser repeats with the same key and gets one request
and one reservation. The key is looked up inside the caller's own requests after the same access checks; the same key with other
facts (type, dates, half-day part, compared field by field) is 409 `LEAVE_SUBMISSION_KEY_REUSED`.

**2. Start.** After the commit, in the same request of the employee, `StartAsync(StartFacts)` with the key
`leave-request:{tenant}:{requestId}:{submissionNumber}`. Success writes the instance id and `Started`; a failure or lost answer
leaves `Unconfirmed`. The result write is conditional on the request `Version` the submit wrote, so a call that was overtaken
writes nothing. **No job ever starts, repeats or cancels an approval.**

**3. Settle** — runs before any release of a pending request's days and before any new submission.

| Step | Employee's cancel or resubmit | HR's cancel |
|---|---|---|
| a | one conditional write stores the lease and `PendingIntent`; its `Version` is the one the final write needs | the same, with intent `cancel-by-hr`, the HR user and the reason |
| b | replay `StartAsync` with the stored `StartFacts` and the current key (MOD-0023 completes a half start with exactly one task, or answers a whole one as it is) | **no replay**: MOD-0023 accepts only the starter |
| c | read the instance's open task (`WaitingApproval`, `WaitingEvidence`, `Escalated`, any step) with `ListByInstanceIdAsync`; if one is open, `CancelWorkflowTaskCommand` with `AllowEscalated: true` and the fixed key `leave-settle-cancel:{tenant}:{requestId}:{submissionNumber}:{taskId}` | the same with its own fixed key `leave-hr-cancel:{tenant}:{requestId}:{submissionNumber}:{taskId}` |
| d | re-read the instance by the start key; if `Active` with no task at all, send `SupersedeWorkflowHalfStartCommand` and re-read | the same |
| e | decide **only** by the re-read status (table below) | the same |

| Re-read status | Result |
|---|---|
| `Cancelled`, `TimedOut` | **closed** |
| `Completed`, `Approved` | **decided: approved** |
| `Rejected` | **decided: rejected** |
| `Active`, `Escalated`, `Pending`, or no instance | **unsettled** → `NeedsReconciliation`, nothing released |

The answer of the replay, the cancel or a shared 409 is never evidence; a 403 or 409 on a repeated cancel also means "re-read"
(MOD-0023 tower, `docs/records/decisions/2026-10/hcm-leave-mod0023-s90-answer-01.md`). After *closed*, no later write can open a task under that
key: a closed instance is never reopened and a late task write needs an `Active` one. A newer version of the leave definition does not
block a replay. `GetActiveByInstanceIdAsync` must not be used in step c, because it leaves out escalated tasks.

**4. Results of a settle**

| Asked | closed | decided | unsettled |
|---|---|---|---|
| employee's cancel | `Cancelled`, days released | decision applied, cancel refused 409 `LEAVE_ALREADY_DECIDED` | nothing released, 409 `LEAVE_APPROVAL_NEEDS_RECONCILIATION` |
| employee's resubmit | number + 1, new `StartFacts`, new start; days stay held | decision applied, 409 `LEAVE_ALREADY_DECIDED` | the same 409; nothing new starts |
| HR's cancel | `Cancelled` with the reason, days released | decision applied, 409 `LEAVE_ALREADY_DECIDED`; HR may cancel the approved leave as a new act | the same 409; the intent waits |

**5. Finalize** (`Pending` + `Started`; sweep job and every read of the request — employee, approver, HR): `Completed`/`Approved` →
`Approved`; `Rejected` → `Rejected`, reject code stored, days released; `Cancelled`/`TimedOut` → the stored intent decides:
`cancel` or `cancel-by-hr` → `Cancelled`, otherwise `Withdrawn`; days released once. Only the instance of the current key is read.

**5a. Information requested.** Leave offers no "request info". It can still arrive, from MOD-0023's own page or from a card that offers it; the task is then
`WaitingEvidence`. The request stays `Pending` and `Started` with its days held. Reads add `approvalInfoRequested = true` from the open task (one read
for the whole list, `ListByInstanceIdsAsync`); nothing is stored and MOD-0023's comment is not shown. The employee talks to the approver, or
cancels, or cancels and asks again. The approver can still approve or reject **on the detail page**: MOD-0023 accepts a decision in this state
(`WorkflowTaskTransitionSupport.IsDecidable`), only the card shows "Approve" disabled.

**5b. Deciding on the detail page.** `GET /requests/{id}` gives the id of the open approval task only to a person who may decide it. The page calls
MOD-0023's endpoint with that id, a key made once per click, and the reason code: `LEAVE_APPROVED`, or one of the reject list. It never sends a comment.
If MOD-0023 still answers `WORKFLOW_REJECT_COMMENT_REQUIRED` (a version published between the check and the start), the page says that this approval cannot be rejected here and
that HR can cancel the request; nothing changes.

**6. Re-check** (`Pending` + `Unconfirmed` or `NeedsReconciliation`; same places, and HR's `POST …/recheck`). It only reads MOD-0023.

| State | Re-read | Result |
|---|---|---|
| `Unconfirmed` | open task | **adopted**: instance id stored, `Started`; the intent stays |
| `Unconfirmed` | closed | no intent → `Withdrawn`; `cancel`, `cancel-by-hr` → `Cancelled`; `resubmit` → `Withdrawn` |
| `NeedsReconciliation` | closed | `cancel`, `cancel-by-hr` → `Cancelled`; `resubmit` → `Withdrawn` |
| both | decided | the decision is applied |
| both | anything else | no change; the employee may repeat, the settle is safe to repeat |

A later action of the employee replaces an intent of the employee. It never replaces `cancel-by-hr`: then a resubmit is refused, and an employee's
cancel settles and completes HR's intent. An intent is cleared when it completes or a decision is applied.

**7. Concurrency.** Every final write (start result, settle, finalize, re-check) is conditional on the request `Version` read before the
MOD-0023 call, and every release raises the employee lock in the same transaction. The loser writes nothing and answers 409
`LEAVE_CONCURRENCY_CONFLICT` with the current state. The start lease only gives a friendly 409 `LEAVE_APPROVAL_STARTING`.

**8. Cancelling an approved leave** does not touch MOD-0023: the approval stands. One transaction sets `Cancelled`, returns the taken days
and raises the lock. The employee may do it before the start day, HR at any time with a reason (K-İ4).

**9. What can stay held.** Days stay held (the safe side) and HR sees the request with its state and age when: (a) no approval instance was ever
created and the employee does not or cannot act — HR's cancel intent waits too, because HR may not start an approval in the employee's name;
(b) MOD-0023 does not answer. A half start without a task is now closed by either party (step d).

**10. Closed years.** After the carry-over of year Y a new request cannot take days of Y (`LEAVE_YEAR_CARRIED_OVER`). Days that come back to Y
are written to Y and set `CarryOverCorrectionNeeded`; HR moves them with the adjust. The adjust names the closing year's entitlement and
changes that year's `CarriedOutDays` and next year's `CarriedOverDays` by the same amount in one transaction, within the carry-over limit, the
closing year's remaining and next year's floor. The run is allowed only after 31 December of Y; reserved days count as used. A row
whose next year already has an opening carry-over is skipped and counted in the result.

### State × command

| Request is | own cancel | resubmit | HR cancel | HR re-check | on read | return days |
|---|---|---|---|---|---|---|
| `Pending`, `Started` | settle | 409 `LEAVE_RESUBMIT_NOT_APPLICABLE` | settle (HR) | 409 `LEAVE_RECHECK_NOT_APPLICABLE` | finalize | held days, if the count fell |
| `Pending`, `Unconfirmed` or `NeedsReconciliation` | settle | settle, then a new start | settle (HR) | re-check | re-check | 409 `LEAVE_RETURN_NOT_APPLICABLE` |
| `Pending`, start call running | 409 `LEAVE_APPROVAL_STARTING` | the same | the same | re-check | re-check | 409 `LEAVE_RETURN_NOT_APPLICABLE` |
| `Approved`, not started | days returned | not applicable | days returned, reason | not applicable | nothing | taken days, if the count fell |
| `Approved`, started | 409 `LEAVE_CANCEL_TOO_LATE` | not applicable | days returned, reason | not applicable | nothing | taken days, if the count fell |
| `Rejected`, `Cancelled`, `Withdrawn` | 409 `LEAVE_CANCEL_TOO_LATE` | not applicable | 409 `LEAVE_CANCEL_TOO_LATE` | not applicable | nothing | 409 `LEAVE_RETURN_NOT_APPLICABLE` |

"Not applicable" answers the 409 code named in the same column. A count that did not fall answers `LEAVE_RETURN_NOT_APPLICABLE`. A leave
that needs no approval is `Approved` at submit with `WorkflowStartState = NotNeeded` and follows the `Approved` rows.

## Layout & Shell Contract

- `shell: tenant`; every `.cshtml` writes `Layout = "_LayoutTenantShell";`.
- UAS-001: a user without the page's key who types the address sees the single explanation panel; no skeleton, no redirect.

| Page code | Route | Where it is reached | Page key |
|---|---|---|---|
| `MYLEAVE` | `/Leave` — tabs "My leave", "Approvals", "All requests" | menu | `leave.requests.read` |
| `LEAVEENTITLEMENTS` | `/Leave/Entitlements` — "Leave entitlements and balances" | menu, **and the same tab row** as "My leave" and "All requests" (K-İ21) | `leave.entitlements.read` |
| `LEAVEDETAIL` | `/Leave/Requests/{id}` | link of the card, the e-mails and the lists | `leave.requests.read` (rows: §Authorization Convention) |
| `LEAVETYPES` | `/Leave/Types` | menu, management group with its own tab row | `leave.types.manage` |
| `LEAVESETTINGS` | `/Leave/Settings` | menu, management group | `leave.settings.manage` |

- **Tab row (K-İ21).** Order: "My leave", "Approvals", "All requests", "Leave entitlements and balances". One shared partial draws it on
  `/Leave` and `/Leave/Entitlements`. A tab is drawn only when the caller holds its key (`leave.approvals.read`,
  `leave.admin-requests.read`, `leave.entitlements.read`); with one tab left the row is not drawn. Types and Settings are not in this row. Each screen
  slice adds its own tab, so no tab leads to a page that does not exist yet.
- **When a page enters the manifest.** With the slice that brings its first key, hidden from the menu (`IsNavigationVisible: false`, FU01's way), and
  its own screen slice makes it visible: `LEAVETYPES` DL-1 → DL-14, `LEAVEENTITLEMENTS` DL-2 → DL-15, `MYLEAVE` DL-3 → DL-11, `LEAVESETTINGS` DL-19 → DL-14.
  `LEAVEDETAIL` comes with DL-3 and stays hidden for good. A key without a page (`leave.types.read`, `leave.sync-runs.read`) is declared under
  `ApiPermissions`.
- **Texts that arrive in the same change, in 7 languages,** because shared tests ask for them at once: `Nav.Module.LEAVE` (DL-1); the page's
  `Help.{code}.Purpose` (`page-help-ledger.test.js` reads hidden pages too; its ledger takes no new row); and the role screen's row name of each new key,
  `Perm.Entity.` + `TYPES` (DL-1), `ENTITLEMENTS` (DL-2), `REQUESTS` (DL-3), `ADMINREQUESTS` (the first slice with such a key, DL-7), `SYNCRUNS` (DL-16)
  (`role-assignments-label-ledger.test.js`; `APPROVALS`, `SETTINGS` and every verb are there already). `Nav.Page.{PageCode}` and the other help texts come with
  the screen. Keys are constants the manifest names directly, because these tests read the source text.
- Menu names come from `Nav.Module.LEAVE` and `Nav.Page.{PageCode}` in 7 languages, under the existing `Nav.Domain.HUMANCAPITAL`.
- An approver or HR user also holds `leave.requests.read`, which by itself opens only the own rows.

### Page Help (UXH-001)

Keys `Help.{code}.Purpose`, `.Audience`, `.Step{n}`, `.Step{n}Title`, `.Immediate`, `.Related.{code}`; 7 languages; no tour. The guard is
`frontend/Diten.Web/tests/page-help-ledger.test.js`.

| Page | Purpose | Audience | Steps | Immediate | Related |
|---|---|---|---|---|---|
| `MYLEAVE` | ask for leave, see the balance, follow and decide requests | every employee; approvers; HR | 1 See your balance · 2 Send a request · 3 Follow the approval · 4 Cancel or send again · 5 Decide a request · 6 HR: find and cancel a request, return days | yes — leave without approval and cancelling an approved leave take effect at once | none |
| `LEAVEDETAIL` | read one request and decide it | employee, approver, HR | 1 Read the request · 2 Approve, or reject with a reason | yes — a decision is final | `MYLEAVE` |
| `LEAVEENTITLEMENTS` | see everybody's remaining days and enter the yearly days | HR | 1 See the remaining days · 2 See who has none entered · 3 Enter in bulk · 4 Correct one person · 5 Close the year | yes | `LEAVETYPES` |
| `LEAVETYPES` | define leave types and their rules | HR | 1 Create a type · 2 Set balance, approval and limits · 3 Deactivate instead of delete | yes | `LEAVEENTITLEMENTS`, `LEAVESETTINGS` |
| `LEAVESETTINGS` | choose who approves for people with nobody above them | HR | 1 Choose a position for each company · 2 Choose the group's fallback · 3 Check who holds them today | yes — for new requests only | `LEAVETYPES` |

The carry-over view and step 5 of `LEAVEENTITLEMENTS` are added with DL-18, "return days" in step 6 of `MYLEAVE` with DL-17.

## Backend File Convention

```text
Features/Leave/
├── Commands/            sealed records, one per file
├── Queries/
├── Handlers/
│   ├── CommandHandlers/ {Verb}{Object}Handler.cs
│   └── QueryHandlers/   Get{Object}Handler.cs
├── Validators/          {Verb}{Object}Validator.cs
├── Services/  Adapters/  Providers/  BackgroundJobs/  SelfRegistration/
└── LeaveModels.cs       all DTOs in one file
```

Thin controller on `CustomBaseController`, `[Authorize]` + `[HasPermission]`, `Response<T>`; repositories inherit `TenantRepository<T>`.
Types of MOD-0023, MOD-0288 and MOD-0362 appear only in `Adapters/`, `Providers/` and `LeaveApprovalService`. No new shared infrastructure.

## Frontend File Contract

The prototype `docs/roadmap/plans/leave-prototype-v2/izin.govde.html` is the source of content and behaviour only; structure, buttons and
components come from the project's own standards (Golden Reference Slim, DataTable standard, page kit).

- **Every DataTable** passes `exportPermitted: false` explicitly. The default is "permitted": `dt-defaults.js` hides the file buttons
  only for an explicit `false`.
- **LeaveTypes** — Slim file set (`Index`, `_Filter`, `_DataTable`, `_IndexL10n`, `_CreateEditOffcanvas`, `_DetailsQuickView`, marker class,
  JS, 7 resx), client mode. The category select never offers `health`; choosing `unpaid` switches "reduces balance" off and locks it; unit
  shows "day" read-only; a note says that managers see the label and that it must hold no health information.
- **LeaveSettings** — one row per company of the tenant (company lookup merged with the stored rows) and one for the group's fallback; each row saves
  by itself. A position is always shown as "position · unit · company", because two companies can use the same name. The select lists
  that company's positions first; the rest come under "positions of other companies", and a chosen one carries a visible label
  with its company. Beside it: who holds it today, and a warning "not chosen — goes to the group's fallback", "nobody holds this
  position" or "this position is archived". A missing or vacant fallback has its own warning.
- **LeaveEntitlements** ("Leave entitlements and balances") — Slim, server mode. Columns in this order: employee number, employee, year, leave
  type, **remaining**, entitled, opening carry-over, carried over, held, taken, moved to next year, company. Filters year (current year at
  first), type, company, name or number; views "entered", "not entered", "carry-over correction needed"; a banner "N employees have no
  entitlement this year". Single entry with hire date and years of service read-only from the snapshot; bulk entry (year, type, days, company,
  chosen people, at most 200 per send) that ends with a result list per person. The caller's own row shows no action.
- **Leave**, tab "My leave" — server mode, year select; a card per type: entitled, carried in (opening + carried over), held, taken, moved to next year,
  remaining. "New request" offcanvas: type, start, end, "full day / morning / afternoon" visible from the start (a half day locks the end to
  the start); a live summary from `POST /requests/preview` — counted days, days that do not count with their reason, "before → after"
  per year, the approver and which step found them (manager, manager above, company position, group fallback), "back-dated" label, and the
  reason why sending is not possible; the number of required fields still empty next to the send button. Row actions: cancel, send
  again. State labels "approval not confirmed", "being checked" and "your approver asked for information — talk to them" (DL-12).
- **Leave**, tab "Approvals" — "waiting for me" and "decided by me"; a row opens the detail.
- **LEAVEDETAIL** — dates, days, status, sent and decided on, approver, reject reason, cancellation, returned days. An approver also sees the
  person and the remaining days, and has approve and reject with a required reason from the closed list and **no free text**.
- **Leave**, tab "All requests" — server mode; search by name or number, filters company, type, status, "already started", "approval not
  confirmed", dates; a label when the company of the record and of the position differ. Actions: cancel with a reason, re-check. Second view
  "affected by a calendar change" with "return N days".

All text from resx in 7 languages (en, tr, fr, es, zh, ar, ru). The Task Center card takes finished text from the server, so its few words come from a
small 7-language table in the leave module, chosen by the reader's `Accept-Language` (as the e-signature module does); dates and numbers need none.
`LeaveController` in Web builds every Gateway path with `ProxyPath.TryBuild` (guard `ProxyPathArchitectureGuardTests`).

## Validation Rules

| Field / action | Rule | Reason code |
|---|---|---|
| type `Code` | pattern; unique; never changes | `LEAVE_TYPE_CODE_INVALID` / `LEAVE_TYPE_CODE_DUPLICATE` / `LEAVE_TYPE_CODE_IMMUTABLE` |
| type label | required, at most 200 | `LEAVE_TYPE_LABEL_REQUIRED` / `LEAVE_TYPE_LABEL_TOO_LONG` |
| type `Category` | one of the four; `health`, empty, unknown or a changed value refused | `LEAVE_TYPE_CATEGORY_LOCKED` |
| type `Unit` | `day`; anything else or a change refused | `LEAVE_TYPE_UNIT_UNSUPPORTED` |
| type `ReducesBalance` | false for `unpaid`; no change once an entitlement exists | `LEAVE_TYPE_UNPAID_REDUCES_BALANCE` / `LEAVE_TYPE_REDUCES_BALANCE_LOCKED` |
| type `MaxDaysPerRequest` | empty, or 0.5–365 step 0.5 | `LEAVE_TYPE_MAX_DAYS_INVALID` |
| type `CarryOverLimitDays` | empty, or 0–365 step 0.5 and only when it reduces the balance | `LEAVE_TYPE_CARRY_OVER_LIMIT_INVALID` |
| any type id | a type of the caller's tenant; else 404, same answer for unknown and other tenant | `LEAVE_TYPE_NOT_FOUND` |
| settings — position | empty, or a usable position of the tenant | `LEAVE_APPROVER_POSITION_INVALID` |
| settings — company | a referenceable company of the tenant; same answer for unknown and other tenant | `LEAVE_COMPANY_INVALID` / `LEAVE_COMPANY_CHECK_UNAVAILABLE` |
| entitlement | active, balance-reducing type; days; year; employee known | `LEAVE_ENTITLEMENT_TYPE_INVALID` / `LEAVE_ENTITLEMENT_DAYS_INVALID` / `LEAVE_ENTITLEMENT_YEAR_INVALID` / `LEAVE_EMPLOYEE_NOT_FOUND` |
| opening carry-over | 0–365 step 0.5; within the type's limit; no row of the previous year | `LEAVE_OPENING_INVALID` / `LEAVE_OPENING_OVER_LIMIT` / `LEAVE_OPENING_NOT_ALLOWED` |
| entitlement lowered | reduction floor | `LEAVE_ENTITLEMENT_BELOW_USED` |
| bulk entry | 1–200 employees; per row the results of §Closed code lists | `LEAVE_BULK_SIZE_INVALID` |
| HR action on the own record | refused; every HR act by a user whose account is not linked too | `LEAVE_OWN_RECORD_FORBIDDEN` / `LEAVE_OWN_RECORD_UNVERIFIED` |
| submit — type | active | `LEAVE_TYPE_NOT_ACTIVE` |
| submit — employee | `/me` answers, and is active on the start and on the end day | `LEAVE_EMPLOYEE_NOT_LINKED` / `LEAVE_EMPLOYEE_NOT_ACTIVE` |
| submit — dates | start ≤ end, at most 366 days; at least 0.5 counted day; half day only on one day | `LEAVE_DATES_INVALID` / `LEAVE_NO_WORKING_DAY` / `LEAVE_HALF_DAY_INVALID` |
| submit — back-dated | start not earlier than local today − 30 days (K-İ5) | `LEAVE_TOO_FAR_BACK` |
| submit — calendar | every day resolved | `LEAVE_CALENDAR_UNRESOLVED` |
| submit — longest request | counted days ≤ `MaxDaysPerRequest` | `LEAVE_MAX_DAYS_EXCEEDED` |
| submit — overlap | no pending or approved request of the same person overlaps, checked inside the transaction that raises the lock | `LEAVE_REQUEST_OVERLAP` |
| submit — balance | an entitlement row exists for each year touched; remaining ≥ days per year | `LEAVE_ENTITLEMENT_NOT_ENTERED` / `LEAVE_BALANCE_INSUFFICIENT` |
| submit — closed year | no year with a carry-over mark | `LEAVE_YEAR_CARRIED_OVER` |
| submit and resubmit — approver | found by §Runtime Constraints 12 when approval is needed | `LEAVE_NO_APPROVER` |
| submit — repeated key | same facts → the stored request; other facts refused | `LEAVE_SUBMISSION_KEY_REUSED` |
| cancel, resubmit, re-check, return | §State × command | `LEAVE_CANCEL_TOO_LATE` / `LEAVE_RESUBMIT_NOT_APPLICABLE` / `LEAVE_RECHECK_NOT_APPLICABLE` / `LEAVE_RETURN_NOT_APPLICABLE` / `LEAVE_APPROVAL_STARTING` / `LEAVE_APPROVAL_NEEDS_RECONCILIATION` / `LEAVE_ALREADY_DECIDED` |
| HR cancel reason | required, from the list | `LEAVE_CANCEL_REASON_REQUIRED` / `LEAVE_CANCEL_REASON_INVALID` |
| carry-over run | once per year, after 31 December | `LEAVE_CARRY_OVER_ALREADY_RUN` / `LEAVE_CARRY_OVER_TOO_EARLY` |
| carry-over adjust | reason from the list; limit; remaining; floor | `LEAVE_CARRY_OVER_REASON_REQUIRED` / `LEAVE_CARRY_OVER_REASON_INVALID` / `LEAVE_CARRY_OVER_LIMIT_EXCEEDED` / `LEAVE_CARRY_OVER_BELOW_REMAINING` |
| every write | `expectedVersion` | `LEAVE_CONCURRENCY_CONFLICT` |
| service not reachable, or the approval definition cannot be installed or requires a comment | nothing written | `LEAVE_EMPLOYEE_SERVICE_UNAVAILABLE` / `LEAVE_ORGANISATION_UNAVAILABLE` / `LEAVE_APPROVAL_DEFINITION_UNAVAILABLE` |
| commit answer unknown | submit: repeat with the same key; other writes: read again | `LEAVE_SUBMIT_OUTCOME_UNKNOWN` / `LEAVE_WRITE_OUTCOME_UNKNOWN` |

A malformed field answers 400, an unknown id 404, a rule or state conflict 409, a dependency 503. Each code of this table is a constant that appears
with the slice that first produces it, and is measured there (AC-119).

## Failure Path to Verify

- **Two submits at once** for overlapping dates or the last days → one stored, the other 409; the balance is never negative; also for a type that does
  not reduce the balance.
- **A write fails inside the transaction** → no request, no reservation. **Commit answer lost** → one request and one reservation after the repeat.
- **Duplicate code**, **missing field**, **code outside a closed list** → the named code, nothing written.
- **Calendar missing for one day**, **seat read fails**, **range over 366 days** → refused, nothing written. Never counted as working days.
- **Start fails or its answer is lost** → days held, "approval not confirmed"; the next re-check adopts a start that did work.
- **An older start wakes after a cancel** (before its instance, or before its task) → it finds a closed instance and writes no task.
- **Approver decides while the employee or HR cancels** → what MOD-0023 recorded first wins; exactly one outcome reaches the balance.
- **Cancel stops after MOD-0023 closed the instance** → the stored intent completes on the next read; days released once.
- **HR cancels a request with no approval instance** → nothing released, the intent waits, HR sees it as "being checked".
- **Two HR officers cancel the same request** → one writes; the other gets the current state. MOD-0023's 403 for the second actor means "re-read".
- **Escalated task, second step of a two-step definition** → the open task is cancelled, days released once.
- **HR acts on the own record** → 409, nothing written; in bulk the own row is skipped and named.
- **Bulk entry stops halfway** → entered rows stay, the repeat skips them.
- **Return pressed twice**, or the calendar changed back meanwhile → the server counts again; the second press finds nothing to return.
- **Employee service down** → writes 503, lists still load. **Employment starts after the first day** → `LEAVE_EMPLOYEE_NOT_ACTIVE`.
  Known limit: MOD-0251 DL-9 always sends an empty `terminationDate`, so a leave after a planned last day is **not** refused in this version; HR cancels it.
- **HR changes "reduces balance" while the first entitlement of the type is entered** → one of the two is refused.
- **The approver asks for information** → days stay held, the employee sees it, the approver can still decide.
- **HR has no right to read companies, or MDM is down** → the setting is not saved and the answer says that it could not be checked.
- **Nobody above the person** → the company's position; not chosen, vacant, archived, or held only by the person → the group's fallback; that
  too without another person → `LEAVE_NO_APPROVER`. Never approved automatically.
- **The approver setting changes, or the employee changes company, while a request is pending** → its approvers stay.
- **E-mail fails** → the leave action stands.
- **Year-end run stops halfway** → each row applied once when it runs again.
- **Unauthorized** → missing key 403; a request outside the caller's rows, or of another tenant, 404 without details.

## Authorization Convention

```text
Policy:      [Authorize]   (tenant user)
Permissions (PKS-001, namespace leave):
  leave.requests.read             own requests and balance; page right of /Leave
  leave.requests.create           preview, submit, send again
  leave.requests.cancel           cancel the own request
  leave.approvals.read            requests the caller may decide or decided, and leaves they were informed about
  leave.admin-requests.read       HR: every request of the tenant            explicit grant only
  leave.admin-requests.cancel     HR: cancel, return days
  leave.admin-requests.reconcile  HR: re-check
  leave.types.read                active types (request form)
  leave.types.manage              HR: type catalogue
  leave.settings.manage           HR: read and change the approver settings  (new)
  leave.entitlements.read         HR: entitlements and balances of everybody explicit grant only
  leave.entitlements.manage       HR: set, bulk, year-end, adjust
  leave.sync-runs.read            HR / support: sync monitoring              explicit grant only
Decisions:   MOD-0023's own platform.workflow.tasks.approve / .reject
```

| Endpoint | Key | Rows |
|---|---|---|
| `GET /me/requests`, `GET /me/balance` | `leave.requests.read` | the caller's own |
| `POST /requests/preview`, `POST /requests`, `POST /requests/{id}/resubmit` | `leave.requests.create` | the caller's own |
| `POST /requests/{id}/cancel` | `leave.requests.cancel` | the caller's own |
| `GET /requests/{id}` | own: `leave.requests.read` · approver or informed manager: `leave.approvals.read` · HR: `leave.admin-requests.read` | each branch checked by itself; none implies another; outside all → 404 |
| `GET /approvals` | `leave.approvals.read` | open task the caller may decide, or newest task the caller decided (MOD-0023's own rule, FU01 `DecidableInstanceIdsAsync`) |
| `GET /admin/requests`, `GET /admin/requests/affected` | `leave.admin-requests.read` | the tenant, filter `legalEntityId` |
| `POST /admin/requests/{id}/cancel`, `POST /admin/requests/{id}/return-days` | `leave.admin-requests.cancel` | the tenant, not the own record |
| `POST /admin/requests/{id}/recheck` | `leave.admin-requests.reconcile` | the tenant, not the own record |
| `GET /types`, `GET /types/{id}` | `leave.types.read` | active types; inactive ones only with `leave.types.manage` |
| `POST /types`, `PUT /types/{id}`, `POST /types/{id}/activate`, `POST /types/{id}/deactivate` | `leave.types.manage` | the tenant |
| `GET /settings`, `GET /settings/positions`, `PUT /settings/group-approver`, `PUT /settings/company-approvers/{legalEntityId}` | `leave.settings.manage` | the tenant, every company |
| `GET /entitlements`, `GET /entitlements/missing`, `GET /entitlements/employees` | `leave.entitlements.read` | the tenant, filter `legalEntityId` |
| `PUT /entitlements`, `POST /entitlements/bulk`, `POST /entitlements/year-end`, `POST /entitlements/{id}/carry-over` | `leave.entitlements.manage` | the tenant, not the own record (except the run) |
| `GET /admin/sync-runs`, `GET /admin/sync-runs/{id}/unmatched` | `leave.sync-runs.read` | the tenant |

- **All companies (K-İ20).** An HR key covers every company of the tenant and is given explicitly, as in MOD-0251 A-4. `legalEntityId` is a
  filter, not a right. A right narrowed to one company is a follow-up.
- **Remaining days of another person** are returned only in the approver branch (this type, the years of the request) and by `GET /entitlements`.
- **Default roles.** AuthService's `Viewer` template takes every tenant `read` key except the explicit-grant ones and a named list of other modules' keys. The three HR read keys are in
  that set already (DL-0), so no template, full-catalogue grant or entitlement sync gives them. `leave.requests.read`,
  `leave.types.read` and `leave.approvals.read` may reach a new `Viewer`; their row rules make that harmless. No new key of this revision ends in
  `read`, so AuthService needs no further change. All other keys are given by the tenant's administrator or the module entitlement.

### Notifications

Keys match `^[a-z0-9]+(\.[a-z0-9]+)*$`. Content: §Runtime Constraints 6; a link to the detail; 7 languages; in-app and e-mail say the same.

| Event | Sent to | When |
|---|---|---|
| `leave.request.submitted` | the approvers of the current submission | the approval start is confirmed |
| `leave.request.approved`, `leave.request.rejected` | the employee; rejected with the reason | decision applied |
| `leave.request.cancelled` | the approvers (only if the start was confirmed) and the informed managers | employee or HR cancelled |
| `leave.request.cancelledbyhr` | the employee, with the reason | HR cancelled |
| `leave.request.recorded` | the line manager(s) | a leave that needs no approval was recorded (K-İ13). The message says "an employee of your team"; the **detail** shows the name |
| `leave.request.daysreturned` | the employee | HR returned days |

Nobody gets a message about the own act. No line manager → `recorded` has no recipient and the leave still stands.

## Audited Events

| Komut | Olay adı | Nesne (tür) | Yol | Önceki/sonraki ya da değişen alanlar | İstisna sınıfı + gerekçe |
|---|---|---|---|---|---|
| CreateLeaveTypeCommand | leave.type.created | LeaveType | a | After: Code, label, Category, Unit, ReducesBalance, RequiresApproval, MaxDaysPerRequest, CarryOverLimitDays | — |
| UpdateLeaveTypeCommand | leave.type.updated | LeaveType | a | Before/After: label, ReducesBalance, RequiresApproval, MaxDaysPerRequest, CarryOverLimitDays | — |
| ActivateLeaveTypeCommand | leave.type.activated | LeaveType | a | Before/After: IsActive | — |
| DeactivateLeaveTypeCommand | leave.type.deactivated | LeaveType | a | Before/After: IsActive | — |
| SetLeaveGroupApproverCommand | leave.settings.group-approver-set | LeaveSettings | a | Before/After: GroupApproverPositionId | — |
| SetLeaveCompanyApproverCommand | leave.settings.company-approver-set | LeaveCompanyApprover | a | LegalEntityId; Before/After: PositionId | — |
| SetLeaveEntitlementCommand | leave.entitlement.set | LeaveEntitlement | a | Before/After: EntitledDays, OpeningCarryOverDays (EmployeeId, Year, LeaveTypeId) | — |
| BulkSetLeaveEntitlementsCommand | leave.entitlement.bulk-entered | LeaveEntitlement | a | Year, LeaveTypeId, days, counts per result; each entered row also writes `leave.entitlement.set` through a nested SetLeaveEntitlementCommand | — |
| RunLeaveYearEndCarryOverCommand | leave.entitlement.carry-over-run | LeaveCarryOverRun | a | After: closing year, totals, rows with pending requests, skipped rows | — |
| ApplyLeaveCarryOverRowCommand | leave.entitlement.carried-over | LeaveEntitlement | a | Before/After: next year's CarriedOverDays, closing year's CarriedOutDays | — |
| AdjustLeaveCarryOverCommand | leave.entitlement.carry-over-adjusted | LeaveEntitlement | a | Before/After: the same two, CarryOverCorrectionNeeded; reason code | — |
| SubmitLeaveRequestCommand | leave.request.submitted | LeaveRequest | a | type, dates, half-day part, DayCount, Status, IsBackDated · envelope: SubmissionNumber, WorkflowStartState, ApproverResolution, SeatLegalEntityId | — |
| ResubmitLeaveRequestCommand | leave.request.resubmitted | LeaveRequest | a | Status · envelope: SubmissionNumber before/after, settle result, re-read status, WorkflowStartState, ApproverResolution, SeatLegalEntityId | — |
| CancelLeaveRequestCommand | leave.request.cancelled | LeaveRequest | a | Status before/after, released days · envelope: cancel path, settle result, re-read status, WorkflowStartState, PendingIntent | — |
| CancelLeaveRequestByHrCommand | leave.request.cancelled-by-hr | LeaveRequest | a | as above and the reason code | — |
| CancelLeaveRequestCommand / ResubmitLeaveRequestCommand / CancelLeaveRequestByHrCommand (unsettled) | leave.request.reconciliation-needed | LeaveRequest | a | Status · envelope: SubmissionNumber, WorkflowStartState, PendingIntent, settle result, re-read status | — |
| FinalizeLeaveDecisionCommand | leave.request.decided | LeaveRequest | a | Status before/after, reject reason code · envelope: workflow outcome | — |
| RecheckLeaveSettlementCommand | leave.request.rechecked | LeaveRequest | a | Status before/after, released days · envelope: WorkflowStartState, re-read status, PendingIntent, result (`adopted` · `withdrawn` · `intent-completed`) | — |
| ReturnLeaveDaysCommand | leave.request.days-returned | LeaveRequest | a | DayCount before/after, returned days, Status | — |
| SyncLeaveEmployeeSnapshotsCommand | leave.employee-sync.completed | LeaveSyncRun | a | counts only | — |

- **Seam.** `IAuditableCommand` + `IAuditMetadataProvider` through `AuditBehavior`, trail "platform-merkezi" of
  `tests/architecture/audit-ledger/Diten.Platform.md`; source module `leave`; category `AuditCategory.Tasks` as FU01 (no HCM category exists).
- **Business event.** The handler sets `Metadata["event"]` only on the path that applied the change. A refused command still leaves the
  pipeline's own `Failed` record without an event name. `leave.request.reconciliation-needed` is the one event written on a refused answer, and
  only when `WorkflowStartState` or `PendingIntent` changed.
- **One event per path.** A decision found by a cancel or resubmit is applied by a nested `FinalizeLeaveDecisionCommand` (`Started`) or
  `RecheckLeaveSettlementCommand` (otherwise) and writes `leave.request.decided` once per (instance, outcome). A re-check with no change
  writes no event. Reads and the sweep send a command only when there is something to apply; HR's re-check always sends one.
- **Values** are string, bool, int, decimal or Guid; dates and enums as text. The envelope holds only identifiers and closed codes beside
  AUD-001's actor fields. No name, no free text. `EntityId` is fixed before the handler runs, so a create generates its id in the command.
- No K2 class here: no health data. Validator refusals write no record (R-8). An unknown commit may leave a `Failed` record although the
  write happened; the row's own `Version` and `UpdatedBy` show the truth.

## Gateway / API Routing Decision

A gateway change is **required**: `ocelot.json` has no `api/v1/leave` route today (measured 2026-12-24).

| Upstream = downstream | Host | Methods |
|---|---|---|
| `/api/v1/leave` | `localhost:5057` | GET, POST, PUT, OPTIONS |
| `/api/v1/leave/{everything}` | `localhost:5057` | GET, POST, PUT, OPTIONS |

The integration-agent writes it (pattern: the `/api/v1/time-entry` pair). The employment-summary service paths are **not** added to the Gateway.

## Acceptance Criteria

Each criterion belongs to one slice, named in brackets; it is accepted there. Where a rule touches several slices, the criterion sits in the slice where
it becomes complete, and earlier slices show their own part. AC-1…AC-60 keep their numbers; their texts follow this revision.

- [ ] AC-1 (zorunlu) — [DL-1] `verify_module_id.py . --check-id MOD-0280-FU02 --name "Leave & Absence Management" --parent MOD-0280` exits 0 at the start.
- [ ] AC-2 (zorunlu) — [DL-3] Every `leave_*` collection of DL-1…DL-3 is tenant-scoped with tenant-first indexes, and a test makes the same true for each later one; a type, entitlement or request of another tenant answers 404 without details.
- [ ] AC-3 (zorunlu) — [DL-8] An employee sees only own requests and balance; an approver only requests they may decide or decided; HR with `leave.admin-requests.read` every request of the tenant.
- [ ] AC-4 (zorunlu) — [DL-1] `health` cannot be set through the API or a seed: 400 `LEAVE_TYPE_CATEGORY_LOCKED`.
- [ ] AC-5 (zorunlu) — [DL-9] The request API accepts no free text and no document; card title, subtitle and labels, e-mail, notification payload and the business part of audit events carry only the fields of §Runtime Constraints 6 and never a person's name.
- [ ] AC-6 (zorunlu) — [DL-3] Weekends and public holidays do not count, a half holiday on a working day counts 0.5; a half-day request is accepted only for one day.
- [ ] AC-7 (zorunlu) — [DL-3] A pending request holds its days; remaining = entitled + opening + carried over − reserved − taken − carried out; more than remaining → 409 `LEAVE_BALANCE_INSUFFICIENT`; two submits at once never make it negative.
- [ ] AC-8 (zorunlu) — [DL-3] An overlapping pending or approved request of the same person → 409 `LEAVE_REQUEST_OVERLAP`.
- [ ] AC-9 (zorunlu) — [DL-5] Approval runs through MOD-0023; the approver is found in the order of §Runtime Constraints 12, never the person; nobody → 409 `LEAVE_NO_APPROVER` and nothing written; a type that needs approval is never approved automatically.
- [ ] AC-10 (zorunlu) — [DL-5] A decision is applied exactly once, by the sweep or at read time.
- [ ] AC-11 (zorunlu) — [DL-8] The employee cancels a pending or approved, not-started leave and gets the days back; HR cancels a pending, not-started or started leave with a `CancelReason`; missing → 400 `LEAVE_CANCEL_REASON_REQUIRED`, outside the list → 400 `LEAVE_CANCEL_REASON_INVALID`, nothing written.
- [ ] AC-12 (zorunlu) — [DL-3] A request keeps its type snapshot; later changes of the type or the entitlement do not change an approved or past request.
- [ ] AC-13 (zorunlu) — [DL-18] Remaining days up to the type's limit move to the next year once per year, all of them when the limit is empty; an adjust needs a reason from the list (`LEAVE_CARRY_OVER_REASON_REQUIRED` / `LEAVE_CARRY_OVER_REASON_INVALID`).
- [ ] AC-14 (zorunlu) — [DL-3] Employee service unreachable → submit and entitlement writes 503 `LEAVE_EMPLOYEE_SERVICE_UNAVAILABLE`, nothing written; reads work as §Runtime Constraints 4 says.
- [ ] AC-15 (zorunlu) — [DL-4] The adapter is tested against a stored example of MOD-0251 DL-9's answer with exactly its fields; an answer without `employeeId`, `personId`, `status`, `activeAsOf` or `legalEntityId`, or with an unknown `status`, → 503 `LEAVE_EMPLOYEE_SERVICE_UNAVAILABLE`, nothing written. The producer's test is MOD-0251's.
- [ ] AC-16 (zorunlu) — [DL-16] Every sync run writes a `LeaveSyncRun` with its counts, visible to `leave.sync-runs.read`.
- [ ] AC-17 (zorunlu) — [DL-1] A test reads this pack's command list from the module's code and fails when a write command has no business event of §Audited Events; it runs in every later slice; each slice shows its own events written exactly once with the listed fields.
- [ ] AC-18 (zorunlu) — [DL-15] `verify_datatable_page.py` passes for `LeaveTypes`, `LeaveEntitlements` and `Leave` with the pack's `data_mode`; every `.cshtml` writes the layout explicitly.
- [ ] AC-19 (zorunlu) — [DL-15] Every text exists in 7 languages (`resx-check` reports nothing); the help keys of §Page Help exist for all five page codes and `page-help-ledger.test.js` passes.
- [ ] AC-20 (zorunlu) — [DL-15] Each page opened without its key shows the single explanation panel: no skeleton, no redirect.
- [ ] AC-21 (zorunlu) — [DL-1] Pages, actions, keys and notification events come from `LeaveManifestProvider`; nothing is seeded by hand.
- [ ] AC-22 (zorunlu) — [DL-10] The Gateway pair to 5057 exists before any screen is accepted.
- [ ] AC-23 (zorunlu) — [DL-3] A failure injected after the first balance write leaves no request and no reservation (sabotage evidence).
- [ ] AC-24 (zorunlu) — [DL-6] A start that fails or whose answer is lost leaves `Pending` / `Unconfirmed` with the days held; nothing repeats by itself; days are released and a new submission starts only after the re-read status is *closed*.
- [ ] AC-25 (zorunlu) — [DL-3] Two overlapping submits at once for a type that does not reduce the balance store exactly one request.
- [ ] AC-26 (zorunlu) — [DL-18] A run stopped halfway and run again applies every row exactly once; mark, both balances and the entitlement are one transaction per row.
- [ ] AC-27 (zorunlu) — [DL-2] The reduction floor holds: entitled 14, taken 5, reserved 3 → 8 accepted, 7.5 refused with `LEAVE_ENTITLEMENT_BELOW_USED`; entitled 5 + carried 5, taken 8 → 3 accepted, 2 refused; the answer carries only the code.
- [ ] AC-28 (zorunlu) — [DL-1] A user with only `leave.types.read` and `leave.requests.create` lists active types and gets 403 on every `leave.types.manage` endpoint.
- [ ] AC-29 (zorunlu) — [DL-8] Every endpoint built so far keeps the rows of §Authorization Convention; a test reads the endpoint list from the code and fails for one without a row rule, so later slices are measured too; the branches of `GET /requests/{id}` are checked independently, otherwise 404.
- [ ] AC-30 (zorunlu) — [DL-16] Unmatched employees are one row each with a reason code and no other personal field, readable only with `leave.sync-runs.read`.
- [ ] AC-31 (zorunlu) — [DL-15] Every DataTable screen passes the `quality-gate-datatable` workflow.
- [ ] AC-32 (zorunlu) — [DL-10] A request through Gateway 5000 reaches `api/v1/leave` on 5057 with the caller's tenant and rights; Platform, Web and Gateway build.
- [ ] AC-33 (zorunlu) — [DL-3] Commit answer lost → 503 `LEAVE_SUBMIT_OUTCOME_UNKNOWN`; the repeat with the same `SubmissionKey` gives one request and one reservation whether or not the first commit happened; the same key with another date → 409 `LEAVE_SUBMISSION_KEY_REUSED`.
- [ ] AC-34 (zorunlu) — [DL-6] No cancelled request has an open approval task: an older start paused (a) before the instance and (b) before its task, resumed after the cancel, writes no task; days released once.
- [ ] AC-35 (zorunlu) — [DL-8] Every start runs as the employee; a cancel is sent only by the employee's settle or by HR's cancel of that request, each under its own actor; no job starts, repeats or cancels.
- [ ] AC-36 (zorunlu) — [DL-8] Cancelling an approved leave leaves the MOD-0023 instance untouched and returns the taken days in one transaction.
- [ ] AC-37 (zorunlu) — [DL-6] A resubmit starts only after *closed*; *decided* applies the decision and starts nothing; *unsettled* → 409 `LEAVE_APPROVAL_NEEDS_RECONCILIATION`, nothing released.
- [ ] AC-38 (zorunlu) — [DL-8] Every leave audit record carries the AUD-001 actor fields and only the closed technical fields of §Audited Events; no free text.
- [ ] AC-39 (zorunlu) — [DL-6] The settle replays the stored `StartFacts` as the employee before any cancel and decides only by the re-read status; sabotage evidence: a task-less `Active` instance not closed, a shared 409 alone and a failed cancel each keep the days held.
- [ ] AC-40 (zorunlu) — [DL-6] With the start lease expired during a paused start, the settle still prevents a second task and an early release.
- [ ] AC-41 (zorunlu) — [DL-5] `StartFacts` holds every fingerprint input of MOD-0023 and a replay with them is accepted; no due-at is sent.
- [ ] AC-42 (zorunlu) — [DL-6] The settle cancel uses `AllowEscalated: true` and its fixed key; an escalated task is cancelled; a repeat after a lost answer releases nothing twice.
- [ ] AC-43 (zorunlu) — [DL-6] A newer published version of the leave definition does not block a settle.
- [ ] AC-44 (zorunlu) — [DL-6] A settle that loses to an approver's decision ends *decided*: decision applied, cancel refused, no second submission.
- [ ] AC-45 (zorunlu) — [DL-7] A request leaves `NeedsReconciliation` through the read-only re-check (sweep, every read, HR's endpoint) once MOD-0023 has a final status; the re-check never writes to MOD-0023.
- [ ] AC-46 (zorunlu) — [DL-7] The status map of finalize holds for every status with the intents `none`, `cancel` and `resubmit`, days released once.
- [ ] AC-47 (zorunlu) — [DL-7] Re-check of `Unconfirmed`: open task → `Started`; decided → applied; closed → by the intent; nothing or a half start → no change (evidence: the start answer dropped after MOD-0023 wrote the task; one instance and one task exist).
- [ ] AC-48 (zorunlu) — [DL-6] On a two-step definition with step 1 approved, a cancel closes the instance and releases the days once.
- [ ] AC-49 (zorunlu) — [DL-7] The intent is stored before any MOD-0023 call; the employee's latest action replaces the employee's earlier intent; a closed re-read completes exactly that intent once.
- [ ] AC-50 (zorunlu) — [DL-7] Each pair of the employee's command (or a finalize or re-check) and its result writes exactly the business event of §Audited Events and the answer of §Approval Protocol 4 and 6; a decision found by two paths writes `leave.request.decided` once.
- [ ] AC-51 (zorunlu) — [DL-7] A sweep re-check and the employee's settle at the same time: one final write succeeds, the other writes nothing; days released once; also when the re-check adopts while the settle cancels.
- [ ] AC-52 (zorunlu) — [DL-7] A cancel that stopped after MOD-0023 closed the instance ends `Cancelled` on the next re-check, days released once, event `leave.request.rechecked` with `intent-completed`; a later cancel → 409 `LEAVE_CANCEL_TOO_LATE`. The evidence uses a second pending reservation at least as large, so a double release would show.
- [ ] AC-53 (zorunlu) — [DL-7] Every step out of `Pending` sets `Closed` in the same transaction and the request is never re-checked again; sabotage evidence for both guards (the `Closed` write and the `Status = Pending` condition), each shown alone.
- [ ] AC-54 (zorunlu) — [DL-6] A start result overtaken by a resubmit writes nothing; the request keeps the new submission's instance.
- [ ] AC-55 (zorunlu) — [DL-18] Days returned to a carried-over year set `CarryOverCorrectionNeeded` in the same transaction; the adjust moves them, keeps `CarriedOutDays` and next year's `CarriedOverDays` equal, clears the flag and refuses with `LEAVE_CARRY_OVER_LIMIT_EXCEEDED`, `LEAVE_CARRY_OVER_BELOW_REMAINING` or `LEAVE_ENTITLEMENT_BELOW_USED`.
- [ ] AC-56 (zorunlu) — [DL-6] A half start without a task is closed by `SupersedeWorkflowHalfStartCommand`, days released once; an instance with a task is not; a paused first call that resumes writes nothing.
- [ ] AC-57 (zorunlu) — [DL-18] A run before the year's end → 409 `LEAVE_CARRY_OVER_TOO_EARLY`; a new request for a closed year → 409 `LEAVE_YEAR_CARRIED_OVER`; a resubmit of a request that already holds days of that year is allowed; no day is usable in both years.
- [ ] AC-58 (zorunlu) — [DL-0] `leave.admin-requests.read`, `leave.entitlements.read` and `leave.sync-runs.read` are in AuthService's explicit-grant set and enter no default role; removing one turns the test red.
- [ ] AC-59 (zorunlu) — [DL-2] Until DL-4 production registers the closed employee adapter and `PUT /entitlements` answers 503; the fake comes only from a test host or from the setting in `Development`; sabotage evidence for both.
- [ ] AC-60 (zorunlu) — [DL-1] A type's category cannot be changed (400 `LEAVE_TYPE_CATEGORY_LOCKED`); an unknown commit on another write → 503 `LEAVE_WRITE_OUTCOME_UNKNOWN`; another tenant's type id → 404 `LEAVE_TYPE_NOT_FOUND`.
- [ ] AC-61 (zorunlu) — [DL-1] A type stores `Unit = day`; `hour` or a changed unit → 400 `LEAVE_TYPE_UNIT_UNSUPPORTED`.
- [ ] AC-62 (zorunlu) — [DL-1] `MaxDaysPerRequest` accepts empty, 0.5 and 365 and refuses 0, 0.3 and 365.5 with `LEAVE_TYPE_MAX_DAYS_INVALID`; an unpaid type cannot reduce the balance.
- [ ] AC-63 (zorunlu) — [DL-1] Every key a leave endpoint names declared in the leave manifest with a page, an action or under `ApiPermissions`, in the same change; a test compares both lists and goes red when one is missing.
- [ ] AC-64 (zorunlu) — [DL-2] `ReducesBalance` of a type with an entitlement cannot change: 409 `LEAVE_TYPE_REDUCES_BALANCE_LOCKED`; without one it can.
- [ ] AC-65 (zorunlu) — [DL-2] The opening carry-over adds to the remaining days; above the type's limit → `LEAVE_OPENING_OVER_LIMIT`; with a row of the previous year → `LEAVE_OPENING_NOT_ALLOWED`.
- [ ] AC-66 (zorunlu) — [DL-2] Bulk entry for a list with a new, an already entered, an inactive and the caller's own employee enters only the first and names the reason of each other; existing values stay; a repeat enters nothing twice; 201 people → `LEAVE_BULK_SIZE_INVALID`.
- [ ] AC-67 (zorunlu) — [DL-2] The missing list returns active employees without a row for the chosen year and type, and not those with one.
- [ ] AC-68 (zorunlu) — [DL-2] An HR user cannot set or bulk-enter the own entitlement (`LEAVE_OWN_RECORD_FORBIDDEN`); an unlinked HR user is refused (`LEAVE_OWN_RECORD_UNVERIFIED`); another HR user can.
- [ ] AC-69 (zorunlu) — [DL-3] Local today is 10 March 2027: a leave from 8 February (30 days back) is accepted with `IsBackDated`, from 7 February → `LEAVE_TOO_FAR_BACK`.
- [ ] AC-70 (zorunlu) — [DL-3] One day the calendar does not resolve (no calendar for its year, no country), a failed seat read and a seat whose unit is not found each stop preview and submit with the named code; a tenant record that cannot be read → 503 `LEAVE_ORGANISATION_UNAVAILABLE` and never a "today" in UTC; the zone equals the one `IWorkingHoursProvider` gives for the same tenant; sabotage evidence: without the check the day would be counted.
- [ ] AC-71 (zorunlu) — [DL-3] A company closure does not count, a make-up Saturday counts; an employee whose unit has its own calendar override follows only that one and the company's closure does not apply to them.
- [ ] AC-72 (zorunlu) — [DL-3] A type with limit 4: 4 counted days accepted, 5 → `LEAVE_MAX_DAYS_EXCEEDED`; empty limit → no check.
- [ ] AC-73 (zorunlu) — [DL-3] No entitlement row → `LEAVE_ENTITLEMENT_NOT_ENTERED`; a row with too few days → `LEAVE_BALANCE_INSUFFICIENT`; a leave over 31 December needs both years.
- [ ] AC-74 (zorunlu) — [DL-3] A type that needs no approval is approved at submit, takes its days at once and starts no approval; until DL-5 a type that needs approval answers `LEAVE_NO_APPROVER`.
- [ ] AC-75 (zorunlu) — [DL-3] Preview writes nothing and returns counted days, days not counted, before → after per year, back-dated and every reason that blocks sending; the submit counts again on the server.
- [ ] AC-76 (zorunlu) — [DL-19] One row per company and one fallback are stored with their own version (two saves at once → one 409); a second row for the same company cannot exist; a position of another tenant, archived or `Closed` → `LEAVE_APPROVER_POSITION_INVALID`; a company of another tenant → `LEAVE_COMPANY_INVALID`; each change has its audit event with before and after.
- [ ] AC-77 (zorunlu) — [DL-19] `GET /settings` names the position, its unit and company, today's holders and `ok`, `vacant` or `archived` for each row; `GET /settings/positions` returns the asked company's positions first and marks the others with their company.
- [ ] AC-78 (zorunlu) — [DL-5] Nobody above the employee and the company's position chosen and filled → its holders decide (`company-position`); not chosen, vacant or archived later → the fallback's holders (`group-fallback`); no fallback → 409 `LEAVE_NO_APPROVER`, nothing written. The preview names the same approver and step as the submit.
- [ ] AC-79 (zorunlu) — [DL-5] The employee holds the company's position alone → the fallback decides; holds it with a colleague → only the colleague; holds the fallback alone too → `LEAVE_NO_APPROVER`.
- [ ] AC-80 (zorunlu) — [DL-5] A manager in another company of the tenant decides and the company setting is not asked; a filled seat two levels up in another company is found before the company setting.
- [ ] AC-81 (zorunlu) — [DL-5] An employee without an active primary seat skips the company step and goes to the fallback, also when a secondary seat exists in a company with a chosen position (after steps 1 and 2 found nobody); with seats in two companies the primary seat's company is used.
- [ ] AC-82 (zorunlu) — [DL-5] A chosen position of another company works; its holders see only the requests they may decide.
- [ ] AC-83 (zorunlu) — [DL-5] A pending request keeps its approvers after the setting changes or the employee moves to another company; the next request follows the new setting and company.
- [ ] AC-84 (zorunlu) — [DL-5] Employee record and seat name different companies → approver and calendar follow the seat, both companies are stored, the request is not stopped.
- [ ] AC-85 (zorunlu) — [DL-5] The approver's card shows type, dates, days and the remaining days after this request, and no name in title, subtitle or labels, in the reader's language; a reader who may not decide gets no remaining days.
- [ ] AC-86 (zorunlu) — [DL-5] A reject with a listed code stores it and shows it to the employee; any other code is stored as `UNSPECIFIED`; MOD-0023's comment is never copied.
- [ ] AC-87 (zorunlu) — [DL-8] HR's cancel of a pending request sends no start; an open task is cancelled under HR's own key, a half start is closed; with no instance nothing is released, the intent `cancel-by-hr` waits, is not replaced by the employee's later action and completes on a later closed re-read.
- [ ] AC-88 (zorunlu) — [DL-8] HR cannot cancel or re-check the own request (`LEAVE_OWN_RECORD_FORBIDDEN`); two HR users at once → one change, one current-state answer.
- [ ] AC-89 (zorunlu) — [DL-9] Each event except `leave.request.daysreturned` (AC-105) reaches exactly the recipients of §Notifications, once per submission; a request whose start was never confirmed sends nobody a cancellation; a failing mail service does not change the leave.
- [ ] AC-90 (zorunlu) — [DL-9] A leave without approval tells the line manager without a name; the manager opens the detail and sees the name; another manager gets 404; without a manager nothing is sent and the leave stands.
- [ ] AC-91 (zorunlu) — [DL-11] "My leave" shows a card per type for the chosen year and the list; the new-request form shows the half-day choice at once, the live summary, the approver with the step that found them and the number of empty required fields; each blocking rule has its own sentence, "Nobody can approve this. Contact HR." for `LEAVE_NO_APPROVER`.
- [ ] AC-92 (zorunlu) — [DL-11] A user whose account is not linked sees that in words and no form; a second click on "Send" while sending does nothing.
- [ ] AC-93 (zorunlu) — [DL-12] The approver decides from the detail page; reject is possible only with a reason from the list; the page has no text field; `WORKFLOW_REJECT_COMMENT_REQUIRED` is shown as a readable sentence and the request stays as it was; after a decision made elsewhere the page shows the current state.
- [ ] AC-94 (zorunlu) — [DL-12] The "Approvals" tab lists what waits for the caller and what the caller decided, and is not drawn without `leave.approvals.read`.
- [ ] AC-95 (zorunlu) — [DL-13] "All requests" finds by name or number and filters company, type, status, started, not confirmed and dates; it shows every company of the tenant; the own request has no HR action; no table offers a file download.
- [ ] AC-96 (zorunlu) — [DL-14] The types page offers no `health`, locks "reduces balance" for unpaid and for a type with entitlements, and shows the unit as "day".
- [ ] AC-97 (zorunlu) — [DL-14] The settings page has one row per company and the fallback, shows each position with unit and company, lists the company's own positions first, marks a position of another company, names today's holders and warns for not chosen, vacant and archived.
- [ ] AC-98 (zorunlu) — [DL-15] An HR user opens "Leave entitlements and balances" with **one click** from "My leave" and sees every employee's remaining days; "Remaining" stands directly after employee, year and leave type.
- [ ] AC-99 (zorunlu) — [DL-15] Without `leave.entitlements.read` the tab is not drawn, the typed address shows the explanation panel and the endpoint answers 403.
- [ ] AC-100 (zorunlu) — [DL-15] The page shows the number of employees without an entitlement, opens them in one click, enters them in bulk with a result per person, and shows hire date and years of service read-only.
- [ ] AC-101 (zorunlu) — [DL-4] With the real adapter a linked, active employee submits and gets an approval; an unlinked user gets `LEAVE_EMPLOYEE_NOT_LINKED`; an employment that starts after the first day → `LEAVE_EMPLOYEE_NOT_ACTIVE`; a sent employee id is ignored.
- [ ] AC-102 (zorunlu) — [DL-4] The read by id uses the service token, never the user's token; it is not reachable through the Gateway; a missing token → 503, nothing written.
- [ ] AC-103 (zorunlu) — [DL-16] Lists show names read from MOD-0288 and store none; without the person record the employee number is shown; a failed run leaves the old rows.
- [ ] AC-104 (zorunlu) — [DL-16] A user with only the row-scoped read keys gets 403 on `GET /entitlements`, `GET /admin/requests` and `GET /admin/sync-runs`.
- [ ] AC-105 (zorunlu) — [DL-17] A holiday declared later on one day of an approved 5-day leave: the list says "return 1 day", HR confirms, the server counts, the balance rises by 1, the employee is told; a second press → 409 `LEAVE_RETURN_NOT_APPLICABLE`; the number cannot be typed.
- [ ] AC-106 (zorunlu) — [DL-17] A calendar change that raises the count is shown and changes no balance; a day without a calendar is shown as not countable; the own request and an unlinked HR user get no return; without `leave.admin-requests.read` the affected list answers 403; for 500 requests over the same five days, of people in two calendar scopes, the calendar is asked 10 times and seats, positions, units and tenant are read once each (counted by the test; without the memory 2,500 calendar questions).
- [ ] AC-107 (zorunlu) — [DL-18] A row whose next year already has an opening carry-over is skipped and counted in the run's result.
- [ ] AC-108 (zorunlu) — [DL-8] An HR user with every HR key but no linked account is refused with 409 `LEAVE_OWN_RECORD_UNVERIFIED` on HR cancel and re-check, and nothing changes; after the link the same act works; lists, types and settings work without a link.
- [ ] AC-109 (zorunlu) — [DL-11] After a Platform start the old page "Time, Attendance & Leave" is in no tenant's menu, while its address, keys and data are unchanged; "Leave" is in the menu for a user with `leave.requests.read`.
- [ ] AC-110 (zorunlu) — [DL-3] A half holiday counts 0 on a Saturday, on a day of the person's own weekend and on a day another entry closes fully, and 0.5 on a working day; a half-day request on such a Saturday → `LEAVE_NO_WORKING_DAY`; an override that declares its own weekend decides, not the country's; if the calendar cannot be opened → `LEAVE_CALENDAR_UNRESOLVED`; sabotage evidence: without the second read the Saturday counts 0.5. No file of MOD-0362 or Working Hours is in the change.
- [ ] AC-111 (zorunlu) — [DL-5] The first submit of a tenant installs and publishes one definition as §Approval Protocol 0 says and the next ones reuse it; two first submits at once leave one definition; the installed definition requires no comment, and a reject with a reason code and no comment is accepted; a published version that requires one (`options.rejectCommentRequired` or the step's `commentRequired`), and a definition that cannot be installed → 503 `LEAVE_APPROVAL_DEFINITION_UNAVAILABLE`, no request and no held day; the administrator's version is unchanged; the preview installs nothing.
- [ ] AC-112 (zorunlu) — [DL-5] After "request info" the request stays `Pending` with its days held, the answers to the employee and the approver say `approvalInfoRequested` without MOD-0023's comment, and an approve or a reject by the approver through MOD-0023's endpoint is accepted and applied once.
- [ ] AC-113 (zorunlu) — [DL-12] In that state the employee reads in the list and on the detail page that the approver asked for information, and can cancel; the approver decides on the detail page.
- [ ] AC-114 (zorunlu) — [DL-19] An HR user without `mdm.legal-entities.read`, and an unreachable MDM, both → 503 `LEAVE_COMPANY_CHECK_UNAVAILABLE`, nothing written; an unknown or inactive company → `LEAVE_COMPANY_INVALID`.
- [ ] AC-115 (zorunlu) — [DL-1] The module name, the purpose text of every page in the manifest and the role screen's row name of every key exist in 7 languages in the change that adds them; a page without its screen is not in the menu; `page-help-ledger.test.js`, `role-assignments-label-ledger.test.js` and `NavManifestL10nGuardTests` stay green without a new row in a ledger or an exception list. It runs in every later slice.
- [ ] AC-116 (zorunlu) — [DL-5] What DL-3 shows with a pending request written by the test is shown again through the API with a type that needs approval: the days are held, an overlap is refused, too many days are refused.
- [ ] AC-117 (zorunlu) — [DL-2] The first entitlement of a type and a change of its `ReducesBalance` at the same time: exactly one succeeds, the other → 409 `LEAVE_CONCURRENCY_CONFLICT` or `LEAVE_TYPE_REDUCES_BALANCE_LOCKED` / `LEAVE_ENTITLEMENT_TYPE_INVALID`; no entitlement of a type that does not reduce the balance exists.
- [ ] AC-118 (zorunlu) — [DL-16] AC-67, AC-90, AC-95, AC-98 and AC-100 are shown again with the synchronised employees instead of test data; a hired person who has not started is not in the missing list before the start day and is in it on that day without a change of the record.
- [ ] AC-119 (zorunlu) — [DL-1] A test reads the reason codes of refused answers from the module's code and fails for one that is not in its copy of §Validation Rules or that no other leave test names; it runs in every later slice, and each slice shows its own codes with the HTTP status of §Validation Rules.
- [ ] AC-120 (zorunlu) — [DL-4] The card leads to the detail page with one click, and everything §Task Center card names under "Shown in DL-4" is shown.

## Test Expectations

- **Unit:** validators; day counter (weekend, holiday, half holiday, half holiday on a weekend, closure, make-up day, unresolved, 31 December); ledger; approver order with every branch of
  AC-78…AC-84; own-record guard; status × command table.
- **Integration (Mongo):** tenant isolation, unique indexes, two submits at once, injected failures after the first balance write and at the commit, settle and
  re-check races of §Approval Protocol, bulk and run stopped halfway.
- **Contract:** consumer test against the frozen employment-summary fixture; the producer test is MOD-0251's.
- **Cross-module:** MOD-0023 start, approve, reject, cancel with the card; MOD-0362 closure and override.
- **Frontend:** `verify_datatable_page.py`, `quality-gate-datatable`, `page-help-ledger.test.js`, `resx-check`, UAS-001 panel, a browser run of each screen
  in Turkish and in Arabic (right to left).
- **Sabotage evidence** for the guards named in the criteria: each red with the guard removed, green with it.
- **Build** of Platform, Web and Gateway; `scripts/known_failures.py` on the closing run.
- Until DL-4 every evidence runs on the fake employee data and says so; it is not evidence of real use. The **lists** (names, search by name or number, missing
  list, hire date) run on it until DL-16, which shows them again (AC-118).
- **Balances in DL-2 and pending requests in DL-3** cannot be made through the API yet (AC-7, AC-8, AC-27): the tests write them with the module's own
  `LeaveBalanceLedger` and `LeaveRequestWriter`, never straight into the database. DL-5 repeats the pending ones through the API (AC-116).

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-0 | HR read keys as explicit grants (AuthService; DL-1'den bağımsız; code is on main) | Authorization Convention | E2 | plan kimliği yok | plan satırı yok |
| DL-1 | core: leave types, module registration, keys and audit (back end) | Owned Objects, Entity Fields, Validation Rules, Authorization Convention, Audited Events | E4 | plan kimliği yok | plan satırı yok |
| DL-2 | entitlements and balance: single, bulk, opening carry-over, missing list (back end) | Entity Fields, Validation Rules, Runtime Constraints | E4 | plan kimliği yok | plan satırı yok |
| DL-3 | leave request, day count, holding days, leave without approval (back end) | Runtime Constraints, Validation Rules, Failure Path to Verify | E4 | plan kimliği yok | plan satırı yok |
| DL-19 | approver settings per company and group fallback (back end) | Entity Fields, Validation Rules, Audited Events | E4 | plan kimliği yok | plan satırı yok |
| DL-5 | finding the approver, start, decision and Task Center card | Runtime Constraints, Approval Protocol, External Calls | E5 | plan kimliği yok | plan satırı yok |
| DL-6 | employee's cancel and send again while pending | Approval Protocol, State × command | E5 | plan kimliği yok | plan satırı yok |
| DL-7 | re-check and completing what stopped halfway | Approval Protocol, State × command | E5 | plan kimliği yok | plan satırı yok |
| DL-8 | HR's cancel and row rights | Approval Protocol, Authorization Convention | E5 | plan kimliği yok | plan satırı yok |
| DL-9 | notifications | Notifications | E4 | plan kimliği yok | plan satırı yok |
| DL-10 | Gateway pair and end-to-end connection | Gateway / API Routing Decision | E5 | plan kimliği yok | plan satırı yok |
| DL-11 | screen: My leave and new request | Layout & Shell Contract, Frontend File Contract | E4 | plan kimliği yok | plan satırı yok |
| DL-12 | screen: approvals tab and request detail | Layout & Shell Contract, Frontend File Contract | E4 | plan kimliği yok | plan satırı yok |
| DL-13 | screen: all requests (HR) | Layout & Shell Contract, Frontend File Contract | E4 | plan kimliği yok | plan satırı yok |
| DL-14 | screens: leave types and approver settings | Layout & Shell Contract, Frontend File Contract | E4 | plan kimliği yok | plan satırı yok |
| DL-15 | screen: leave entitlements and balances | Layout & Shell Contract, Frontend File Contract | E4 | plan kimliği yok | plan satırı yok |
| DL-4 | employee contract: own summary and read by id | External Calls, Dependencies | E5 | plan kimliği yok | plan satırı yok |
| DL-16 | employee list sync, names and monitoring | External Calls, Dependencies | E5 | plan kimliği yok | plan satırı yok |
| DL-17 | leaves affected by a calendar change and day return | Runtime Constraints, Frontend File Contract | E4 | plan kimliği yok | plan satırı yok |
| DL-18 | year-end carry-over and adjust | Approval Protocol, Entity Fields | E4 | plan kimliği yok | plan satırı yok |

The rows are in working order; the numbers are names. DL-4 keeps its number because MOD-0251 refers to it. Every slice needs this version's valid approval
row in the Control Tower's branch, with the owner's word "onayla" in its note (S-115, `execution/approvals/POLICY-BRANCH-START.md`), and, in `Diten.Platform`, P-1.
The row does not have to be on main before code starts; it reaches main with the module's pull request, where the second person is measured.

## Slice Notes

| Slice | Waits for | Agent hours | Why that much | Criteria |
|---|---|---|---|---|
| DL-0 | nothing; code `5bdf42fa4` and a green run (`docs/records/audits/2026-10/hcm-leave-dl0-green-01`) exist. An acceptance record was not found | 0 | done | AC-58 |
| DL-1 | P-1 | 2.5–3.5 | about 25 files; first use of schema, manifest, audit and tests; the first texts in 7 languages | AC-1, AC-4, AC-17, AC-21, AC-28, AC-60, AC-61, AC-62, AC-63, AC-115, AC-119 |
| DL-2 | DL-1 | 2–4 | about 25 files; ledger, floor, bulk result, one race test. The employee list comes from the fake until DL-16; in production it is empty until then | AC-27, AC-59, AC-64, AC-65, AC-66, AC-67, AC-68, AC-117 |
| DL-3 | DL-2 | 2.5–4.5 | about 26 files; transaction and race tests cost the time; the calendar gateway reads the half holidays itself | AC-2, AC-6, AC-7, AC-8, AC-12, AC-14, AC-23, AC-25, AC-33, AC-69, AC-70, AC-71, AC-72, AC-73, AC-74, AC-75, AC-110 |
| DL-19 | DL-1 | 1–2 | about 16 files; two small records, one read with names | AC-76, AC-77, AC-114 |
| DL-5 | DL-3, DL-19 | 3–4.5 | about 20 files; FU01 pattern, but the company step is new and the definition is installed first | AC-9, AC-10, AC-41, AC-78, AC-79, AC-80, AC-81, AC-82, AC-83, AC-84, AC-85, AC-86, AC-111, AC-112, AC-116 |
| DL-6 | DL-5 | 2.5–4 | about 12 files; ten race and interruption tests | AC-24, AC-34, AC-37, AC-39, AC-40, AC-42, AC-43, AC-44, AC-48, AC-54, AC-56 |
| DL-7 | DL-6 | 2–3 | about 10 files; job and race tests | AC-45, AC-46, AC-47, AC-49, AC-50, AC-51, AC-52, AC-53 |
| DL-8 | DL-7 | 1.5–2.5 | about 12 files; reuses DL-6 | AC-3, AC-11, AC-29, AC-35, AC-36, AC-38, AC-87, AC-88, AC-108 |
| DL-9 | DL-8 | 1.5–2.5 | about 12 files and 49 templates; names from test persons until DL-4 | AC-5, AC-89, AC-90 |
| DL-10 | DL-1, P-7 | 0.5–1 | one route pair and a real call | AC-22, AC-32 |
| DL-11 | DL-6, DL-10 | 2–3.5 | about 20 files with 7 languages; the form is the largest screen part. Also hides the old menu entry (one line) | AC-91, AC-92, AC-109 |
| DL-12 | DL-7, DL-11 | 1.5–2.5 | about 14 files | AC-93, AC-94, AC-113 |
| DL-13 | DL-8, DL-11 | 1.5–2.5 | about 12 files; names and search on test data until DL-16 | AC-95 |
| DL-14 | DL-10, DL-19 | 2–3.5 | two pages, about 28 files with 7 languages | AC-96, AC-97 |
| DL-15 | DL-2, DL-12, DL-13, DL-14 | 2–3.5 | about 18 files; closes the checks of all five pages, so every other screen comes first; names and lists on test data until DL-16 | AC-18, AC-19, AC-20, AC-31, AC-98, AC-99, AC-100 |
| DL-4 | P-2 (first two reads), P-3, P-4; DL-5, **DL-12**; **P-5** on main | 1.5–2.5 | about 12 files; first outgoing service token of Platform | AC-15, AC-101, AC-102, AC-120 |
| DL-16 | P-2 (list), P-4; DL-4, DL-9, DL-13, DL-15 | 2–3 | about 14 files; repeats five results with real data | AC-16, AC-30, AC-103, AC-104, AC-118 |
| DL-17 | DL-9, DL-13 | 1.5–2.5 | about 14 files with the screen part | AC-105, AC-106 |
| DL-18 | DL-15 | 2–3 | about 16 files; interruption tests | AC-13, AC-26, AC-55, AC-57, AC-107 |

- **Total: 35–58 agent hours; without DL-17 and DL-18 31.5–52.5.** Not in it, because another module writes it: a change in MOD-0024 (§Task Center card). What waits
  for nothing but this pack's approval, P-1 and the slices before it: DL-1, DL-2, DL-3, DL-19, DL-5, DL-6, DL-7, DL-8, DL-9.
- Closing "Delegate" (K-İ30) is MOD-0024's work and not in the total either.
- **Basis.** Not measured for leave. In git, FU01's four main deliveries (44–102 files, 2,400–7,500 lines each, 2026-09-29/30) landed 2–4 hours after
  the previous commit, and their correction rounds took 0.5–3 hours more. Leave slices are about a quarter to a half of that size. Included: writing,
  build, own tests, one correction round. Not included: independent review, owner answers, merge, waiting for another module.
- **Real use on 10 January** needs DL-4 and DL-16, so P-2, P-3, P-4 and P-5 decide the date. P-2 is not 3–5 hours away: MOD-0251 DL-9 comes last in that pack, after
  its DL-1…DL-8 and their own prerequisites. Until then the module can be shown only on made-up employee data.
- **Order of the last two.** DL-17 is the last slice of the 10 January work; if time is short it comes right after (K-İ24). DL-18 is first needed in
  January 2028 and is not part of the 10 January work.
- The two old work-package drafts for DL-1 and DL-2 (`work-packs/hcm-leave/`) follow revision 10 and must be rewritten before use.

## Ready-for-dev Checklist

- [x] Entities, fields, closed lists, endpoints, keys, rows, codes, audit events and notification recipients are written
- [x] Every external call has its caller, its right, its failure and its halfway behaviour (§External Calls)
- [x] Every criterion belongs to exactly one slice; every slice has an evidence level
- [x] Lookup decision (§13.1): no `/api/lookups/{key}`; closed lists are module enums; types from this module; companies from MDM; positions from MOD-0288
- [x] Page help per page code (UXH-001); data mode per DataTable
- [ ] Independent review of this version and a new approval row (CT-APR-01, CT-APR-02)
- [ ] P-1: XMC-001 consent, given with the approval word (§Repo Scope)
- [x] The owner's decisions for all slices are in (K-İ1…K-İ28 and the later ones of the same ledger list); a row of §Open Questions that stops a slice names it
- [ ] Registry, domain-config and queue rows of the new slices

## Implementation Notes

- **Revision 16 (2026-12-25).** The owner chose route A for O-12 (K-İ29): the leave card is closed for reject, "request info" and notes. Route B is deleted.
  F-108 → the ranges of decision numbers, P-1, DCP-004. F-109 → `ReasonCode` and `EvidenceRef` in §Task Center card.
- **Revision 16, also:** the owner closed "Delegate" on the leave card (K-İ30). F-107 → §Task Center card, §Runtime Constraints 12.
- **Revision 15 (2026-12-25), third review (suitable, two low findings).** Checked in code first; both hold. F-105 → §Runtime Constraints 3 and 8, AC-106. The same
  measurement showed one seat, position and unit read per request in the list; they are now read together. F-106 → §Runtime Constraints 2, §External Calls, AC-70.
- **Revision 14 (2026-12-24), second review.** Each was checked in code first; all five hold. F-100 the card decision stops DL-4, not DL-16 → P-5, O-12, §Slice Notes,
  AC-120. F-101 P-6 is dropped: the calendar's answer already carries the ids of the calendars it used, and an existing read gives their weekend and entries, so leave
  finds the half holiday on a free day itself → §Runtime Constraints 3, AC-70, AC-110; DL-3 waits for nobody else. F-102 no delete, no `DeletedAt` → §Owned Objects,
  R-5. F-103 a definition that requires a comment → §Approval Protocol 0 and 5b, AC-93, AC-111. F-104 both routes complete, one can be deleted → §Task Center card.
- **Revision 13 (2026-12-24), review findings.** Each was checked in code first; all sixteen hold.
  F-84 half holiday on a weekend → DL-3, AC-110 (its P-6 was dropped in revision 14). F-85 approval definition → §Approval Protocol 0, AC-111. F-86 company check → the calendar's
  three-way validator, AC-114. F-87 card → P-5 rewritten in two steps, O-12. F-88 information requested → §Approval Protocol 5a, AC-112, AC-113. F-89 texts and
  hidden pages → §Layout & Shell Contract, AC-115. F-90 shared tests → one is in scope; the other needs more than added lines, so the module avoids
  touching it. F-91, F-94 test data → §Test Expectations, AC-116, AC-118. F-92 → DL-15 waits for the other screens. F-93 → `CONTRACT_VERSION` removed, AC-15,
  P-2. F-95 → `HasEntitlements`, AC-117. F-96 → `activeAsOf`, known limit in §Failure Path to Verify. F-97 → P-2, §Slice Notes. F-98 → RCS-001 class, R-10. F-99 → AC-119.
- **Found by the author in the same pass:** the role screen's row names (`role-assignments-label-ledger.test.js`); the optional note on approve and delegate;
  a failing resolver that would bring closed buttons back; `TENANT_MISMATCH`, which no answer can produce; a start day that passes without a record change; the
  language of the card; switching on the jobs; the approval task id for the detail page; DL-17 waiting for DL-9.
- **Revision 12 (2026-12-24)** works in K-İ22…K-İ28 and checks the "today" claims of DL-1, DL-2, DL-3 and DL-19 in code again. Corrected: revision 11 said a
  `leave.*` key sent before the manifest becomes a platform-admin key; the code gives that scope only to `platform.*` and `reference-data`.
- **The group's fallback (K-İ19)** is our own design. A comparison made after the acceptance found companies as a condition in other products, but no exact
  counterpart of the fallback (ledger, decision 19).
- **Revision 11 (2026-12-24).** Sources: ledger decisions K-İ1…K-İ28; benchmarks `docs/records/audits/2026-12/mod-0280-fu02-benchmark-01/REPORT.md`
  and `-02/REPORT.md`; the prototype; MOD-0251 revision 6 (DL-9); code read on this branch. Nothing was executed.
- **Changed against revision 10:** unit, longest request, opening carry-over, bulk entry, missing list, own-record rule, back-dating limit, calendar refusal,
  approver per company with a group fallback, reject reasons, HR's cancel of a pending request, notice for leave without approval, day return,
  entitlements page beside the requests, manifest in the first slice, smaller slices.
- **HR's cancel of a pending request** was refused until revision 10, because a settle needs the starter. Measured now: MOD-0023's `CancelAsync` has no starter
  condition and `SupersedeWorkflowHalfStartCommand` neither, so only the replay stays with the employee.
- **Plan columns:** the plan is not in the repository; no value was given to the author, so both columns say so.

## Not Carried Over

| Left out | Why |
|---|---|
| Revision stories 01–10, findings and their line-by-line proofs | in git and in the review records; every rule that still holds is above |
| Old slice numbers DL-1…DL-3, DL-5…DL-7 | split into smaller ones; the manifest moved from old DL-6 into DL-1, so each key arrives with its page |
| `LabelResourceKey` for "installed default" types | there is no installer; HR creates the types and one label serves every language |
| "HR cancels only a started leave" | replaced by K-İ4 |
| One approval pool for the whole tenant | replaced by K-İ19 |
| Pages reached from "an HR settings entry" | replaced by the tab row and the management group (K-İ21) |
| Open questions on the account link, the service identity, the day boundary | answered: MOD-0360; service token; tenant time zone |
| `Escalated` start recovery through MOD-0023's own sweep job | not needed for correctness; off by default there |
| Prototype: person switcher, "try this" notes, holiday list on the settings page | test aids; the calendar has its own pages in MOD-0362 |
| Prototype: buttons in the Task Center with a reason list | comes with the closed list in the card (K-İ23, §Task Center card); until then the detail page has it |

## Follow-up Items

**Right after 10 January (accepted or proposed, not in any slice; each needs a pack revision):**

1. Hourly leave (K-İ11). 2. Collective leave that reduces the balance (K-İ27, after L-7). 3. HR enters a leave for an employee, visible as such (K-İ3).
4. Early return: remaining days given back (K-İ18). 5. Hand-over of approvals while the approver is away. 6. Company calendar: who is on leave.
7. Balance movement list.

**Later:**

- A HR right narrowed to one company (K-İ20); one shared approver setting for leave and time entry (K-İ28).
- Half day inside a longer leave; two half days on one day; types that count weekends; yearly cap per type; waiting period; bulk approval; a leave certificate.
- Notice to the employee when a request closes without a decision (`Withdrawn`); today the list shows it.
- Seniority and hire-date based entitlement (after L-1); expiry of carried days only after legal approval (L-3).
- Sickness, reports and documents (MOD-0314 rule and legal approval). Approved leave days in MOD-0280-FU01's week (XMC-001). MOD-0315 views.
- Default role templates for the leave keys; an HCM audit category for FU01 and FU02; the `leave.*` row in PKS-001; moving to `Diten.HcmService` (ADR-005).

## Open Questions

### For the owner

A row stops the slice named in its last column. Answered on 2026-12-24 and worked in: K-İ22…K-İ28 (revision 11's O-1…O-8 and O-10). Answered on 2026-12-25: O-12 → K-İ29, route A.

| # | Question | Recommendation | Needed before |
|---|---|---|---|
| O-9 | Monitoring of the employee sync has no screen | support reads it through the endpoint; a screen only if it is missed | — |
| O-11 | Send the Blueprint change request? The draft `hcm-leave-mcr-draft-01.md` must first get the Settings page, the new name "Leave entitlements and balances" and the tab order (CT's work, not a slice) | send it when corrected | — |

Also answered on 2026-12-25: "Delegate" on the leave card is closed (K-İ30).

### For Legal and HR

| # | Question |
|---|---|
| L-1 | Minimum yearly leave by seniority (14 / 20 / 26 days): only shown to HR, or refused below it? |
| L-2 | Must one part of a split yearly leave be at least 10 days? Today not checked. |
| L-3 | May days above the carry-over limit be lost? Until answered, HR should leave the limit empty. |
| L-4 | Unused days at the end of employment: who pays them, and which list is needed? |
| L-5 | Does Saturday count as a leave day for a five-day week? The system counts by the working calendar. |
| L-6 | Road leave: is 4 the limit per year, per leave or per request, and working or calendar days? |
| L-7 | Collective leave: allowed months, announcement, and people without enough days. |
| L-8 | Excused leave (marriage, birth, death): number of days, and is a document needed? |
| L-9 | How long must leave records be kept, and must there be a signed leave book? |

## Recorded Deviations

| # | Rule | Deviation | Record |
|---|---|---|---|
| R-1 | HCM domain-config: backend `Diten.HcmService` | runs in `Diten.Platform` | ADR-005 |
| R-2 | Blueprint hard dependencies MOD-0003, MOD-0037 | contract in the repository and monitoring in this module | ADR-005 addendum 1 |
| R-3 | Blueprint placement "Domain App (HCM Time & Leave)" | Platform module | ADR-005 |
| R-4 | Blueprint pages of MOD-0280 | pages of this pack: Types, Entitlements and balances, Settings are built by the owner's written exception (2026-12-24) | K-İ22 |
| R-5 | `entity_base` list of the pack standard; `IsDeleted` with `DeletedAt` on every entity (AGENTS.md, `entity-base-template.md`) | `TenantScopedEntity`, as MOD-0280-FU01; it has `IsDeleted` but no `DeletedAt`, and leave does not add it because no record is deleted | precedent FU01; §Owned Objects |
| R-6 | no extra sub-folders under `Features/{Module}/` | `Services/`, `Adapters/`, `Providers/`, `BackgroundJobs/`, `SelfRegistration/` | precedent FU01 |
| R-7 | a change goes to the owning module's pack first | DL-0's enrolment was proposed here | `hcm-leave-xmc001-authservice-consent-01.md` |
| R-8 | AUD-001: a refused command is recorded | a validator refusal is not, because validation runs before audit | Platform's pipeline order |
| R-9 | PKS-001 §4: one owner row per namespace | `leave.*` has none yet | requested 2026-10-31 |
| R-10 | RCS-001 §2 and §6: an İKİSİ DE code is proposed by the shared service, and the rule's §3 table has a row for it | `LeaveType.Code` is typed by HR without a proposal; no row in §3 yet (a protected file) | §Entity Fields; the owner accepts it with the approval word, the row is a separate change |
