---
id: MOD-0357
name: Management Review & Cadence
domain: management-governance
service: Diten.Platform
shell: tenant
golden_reference: compact
entity_base: TenantScopedEntity
status: ready-for-dev
status_changed: draft -> ready-for-dev on 2026-09-11 (owner answered the five open questions; see §22)
owner: ali.tufanoglu
branch: feature/mg/mod-0357-management-review-cadence
started: 2026-09-11
target: TBD
form_field_count: 11
---

# MOD-0357 — Management Review & Cadence

> **Product name: "Toplantılar" ("Meetings").** `MOD-0357 Management Review & Cadence` is the Blueprint 8.1
> canonical identity (`execution/registries/module-id-registry.md:160`) and the name this pack's frontmatter
> and every runtime literal use. "Toplantılar" is the tenant-facing product name only — it never appears as
> a `MOD-` identifier, a permission namespace segment, or a collection prefix.

> **Authority.** This pack is `status: draft` and grants **no** code-start authority. `verify_module_id.py
> --check-id MOD-0357 --name "Management Review & Cadence"` returned `OK` on 2026-09-11 (Blueprint W-5,
> pulled forward by owner decision — see ADR-003 §2). No new identity or `CAND-CAP` is opened by this pack.
> Everything this pack decides is bound by, and must not contradict,
> [`docs/records/decisions/2026-09/ADR-003-meetings-are-mod-0357-now-and-live-in-platform.md`](../../../../docs/records/decisions/2026-09/ADR-003-meetings-are-mod-0357-now-and-live-in-platform.md).
> Where this pack is more specific than the ADR (field lists, entity shapes, failure codes), the ADR's
> *decisions* still govern; this pack only fills in the implementation detail the ADR deliberately left open.

> **Revision R1 (2026-10-27): draft, not approved.** §24 to §26 add a revision: two-level meeting types,
> create-form auto-fill, the manager's five "before the list loads" items, a one-off type-catalogue importer, the
> deferred record codes, page help with the Meetings tour, and (owner "ekle-uc") three create-flow additions: agenda at
> create, preparation tasks, and required / optional attendees with agenda presenter and time box. After independent
> review 01 it also adds a meeting access security slice, placed first. They are new slices **S13 to S28**.
> **Approval state of this revision: draft. It needs independent review (SOP §20.4) and owner approval before any
> code.** The frontmatter `status: ready-for-dev` and the S1 to S12 rows in §19 are unchanged.
> `execution/approvals/approvals.tsv` held **no** approval row for MOD-0357 when R1 was written (see the R2 note below). `reviews.tsv` holds the review rows 01 to
> 06 and 09 of this draft (01 to 05 by Claude subagents, 06 and 09 by Codex; requests 07 and 08 were never sent, so
> they have no row); pre-reviews (S-93) are never written there (corrected in R1 fix round 7, pre-review 2 F-50, and
> in R1 fix round 8 for review 09). The S1 to S12 status therefore rests on the owner decisions recorded in §19 and
> §22, not on an approval row. Nothing in R1 authorizes code, a WP or a queue row. **The binding approval state is the
> approval row in `approvals.tsv` for this file's SHA-256, not this sentence.** If the owner approves this version,
> the words "draft / not approved" stay as they are, because changing them would need a new review (SOP §20.4
> item 1). Known record inconsistencies are listed in §24.23 for the CT to reconcile; this revision does not fix them.
>
> **Revision R2 (2026-12-25): draft, not approved.** R2 adds the scope for 10 January 2027: slices **S29 to S37**
> (§24.32 to §24.40), their order and evidence levels (§24.7, §26), their shared rules (§24.6), and §24.41 to §24.45
> (owner decisions, permissions in other modules, pre-live list, points not decided, texts). It also changes stated rules
> in §2, §5, §6, §13, §14, §16, §24 and §25 (listed in the R2 row of §24.0). `execution/approvals/approvals.tsv` holds an
> approval row for the text **before** R2 (SHA-256 `ee542bf9…`, 2026-10-29); it does not cover this text. **This text
> needs its own independent review and owner approval before any code of S29 to S37.** Nothing in R2 authorizes code, a
> WP or a queue row. The review of `dfa344a1…` (`docs/records/reviews/MOD-0357/2026-12-25-dfa344a1.md`, KOŞULLU, F-68 to
> F-82) is worked into this text. So is the review of `b9ebe137…` (`2026-12-25-b9ebe137.md`, KOŞULLU, F-83 to F-89); the
> text after those fixes has not been reviewed.
>
> **Revision R3 (2026-12-28): draft, not approved.** R3 merges the first part of addendum B (**B1 v0.12**,
> `execution/domains/management-governance/work-packs/meetings/MOD-0357-PACK-ADDENDUM-2027-01-B1.md@15695413a`, sha256
> `d6c8f904…`) into this pack and nothing else: slices **S52, S38, S53, S39, S43, S50** and part 1 of the shared agenda
> row (§24.46 to §24.53), their rules (§24.6), order and hours (§24.7), decisions (§24.41), permissions (§24.42) and the
> sentences they change (§24.54). One condition of B1 is changed: the
> 7-language texts are not in §24.45; they are written and reviewed in the work texts (§24.44), and the approval of this
> text covers that change. The notes that reconcile R3 with older sentences are in §24.54.8. The approval row for the text **before** R3 (SHA-256 `60a07e60…`) does not cover this
> text. **This text needs its own independent review and owner approval before any code of these slices**; the rows of
> §24.46.2 also wait for the second approver. Nothing in R3 authorizes code, a WP or a queue row.
>
> **Revision R4 (2026-12-31): draft, not approved.** R4 adds slice **S51**, the five work texts of **S37**, the screen changes the owner
> decided on the drawing, and the closing of the file export (§24.56 to §24.59), with their order, hours, permissions and
> delivery rows. Where R4 and an older sentence disagree, R4 applies. The decision-approval flow, tasks and meetings waiting for a
> decider's approval, and time per agenda item are **not** in this pack. **Bu sürüm Liste (takvimiyle), Oluştur, Düzenle, Ayrıntı ve Tutanak ekranlarını ve onların sunucu, posta ve ortak parça işlerini kapsar;** Tür, Seri ve
> Rapor ekranlarının kuralları ikinci sürümdedir, satır satır listesi §24.60'tadır. It needs its own independent review and both approvals before any code.

---

## 1. Module Summary

MOD-0357 is the system of record for **meetings**: the meeting record itself (type, time, place/link,
organizer, attendees, agenda), invitations and responses, the minutes that close a meeting, and the
recurring/continuation relationship between one meeting and its follow-up. It is **not** a second task
engine and **not** a second approval engine — decisions live with MOD-0007 (not yet built; recorded as a
plain line inside the minutes until it exists), tasks live with MOD-0024, governance bodies live with
MOD-0359 (not yet built; a meeting *type* setting stands in for a governing body until it exists).

The reason this module exists at all, in the owner's own words, is a two-way bridge between meetings and
tasks that nothing in the repo builds today:

- **Meeting → task**, three moments: *before* a meeting (preparation work), *during* a meeting (an
  action item captured on the spot), and *while writing the minutes* (a decision produces an action). All
  three are **ordinary MOD-0024 tasks** — same creation path, same assignment-scope rule
  (`01bc0915`/`ITaskAssignmentGuard`), same permissions. MOD-0357 never opens a second task type or a second
  assignment rule for these; the pack that would try to is the thing ADR-003 §"Neden" calls out by name
  ("Görevi toplantının içine koyan yok").
- **Task → meeting**: a task type may declare it needs a review meeting before it can be signed off
  (`reviewMeetingPolicy.required`, already modeled at the WC-1 contract level — see §7). MOD-0357 is what
  answers that requirement: `scheduleReviewMeeting` opens a MOD-0357 meeting linked back to the task.

Target user: any tenant user who organizes or attends recurring or ad-hoc review meetings — management
review, quality review, project/portfolio cadence, or a plain team meeting — and needs the outcome of one
meeting to become traceable work before the next one.

---

## 2. Ownership and Boundaries

### MOD-0357 owns

- The meeting record: type, schedule, place/link, organizer, attendee list, agenda items.
- Invitation and response state for each attendee (accept / decline / open on the calendar).
- The **minutes** — the meeting's own closure record (attendance actually taken, decisions as their own
  rows, action references) — draft → published, with corrections as a new dated version.
- The **link record** between a meeting and a MOD-0024 task (see §3 `RecordLink`) — its own collection,
  many-to-many, bidirectional by query.
- The meeting-type **setting** (agenda template, default task type for actions raised in this type of
  meeting, whether minutes are a quality record, whether attendance is mandatory).
- Its own `IWorkItemProvider` binding into the Task Center (the fourth provider, alongside MOD-0023,
  MOD-0024 and — per ADR-001 §3 — whichever else follows), surfacing "response pending" invitations only
  (see §3 `MeetingAttendee`, §16 AC-K5).

### MOD-0357 does NOT own (consume, never re-implement)

| Concern | Owner | Until then |
|---|---|---|
| Task lifecycle, assignment scope, closure record of a task | **MOD-0024** | N/A — MOD-0024 exists today; consumed as-is via the ordinary create path |
| Decision record as a first-class object | **MOD-0007** (not built) | A decision is a plain row inside the minutes (§3 `Decision`); no separate entity, no forward reference to an ID that does not exist |
| Governance body / charter / membership | **MOD-0359** (not built) | The meeting-type setting's "governing body" field is a free-text/lookup label, not a foreign key |
| Approval workflow for publishing minutes | **MOD-0023** | Not used in this slice — publish/lock is MOD-0357's own state transition, no workflow instance opened (ADR-003 §2, "ilk aşamada tutanak onayı iş akışsız") |
| Calendar scheduling, attendee availability, agenda authoring UX beyond this module's own agenda list | **Calendar / CAND-CAP-0010** | Consumed for the working-time seam only; MOD-0357 does not build a calendar |
| Evidence linking, e-signature | **MOD-0031 / Document Management** | Deferred (§20) — DM's e-signature signs a field summary, not a minutes *document*; the minutes text itself is out of that seam's reach today |
| File/attachment storage | *(no provider exists)* | Deferred (§20) |
| Google Calendar/Meet | *(not built)* | Deferred to Phase 2 (§20) |
| Work aggregation / personal overlay / effective-action rendering | **CAND-CAP-0006 / WC-1** (`Features/WorkAggregation`) | Consumed, never modified beyond one DI registration line; one exception from S31: the pending-invite counter in `Features/WorkAggregation/Calendar/GetMyWorkCalendarHandler.cs` uses the same "not ended" rule as the invite card |

### Ownership boundary this pack states because ADR-003 §3 requires it

MOD-0357 lives in `Diten.Platform` as a **documented deviation** (no `Diten.ManagementGovernanceService`
exists; DCP-006 OD-04 integration gaps are open). Portability is this pack's own contract:

- Its own Mongo collections, prefixed `meeting_*` — never shares a collection with MOD-0024 or any other module.
- Its own permission family, `platform.meetings.*` — never reuses `platform.tasks.*` or any task permission.
- **`TaskItem` gains no field.** The meeting↔task relationship is the `RecordLink` collection only (§3), read
  by MOD-0024 for `relatedRecords` and by MOD-0357 for its own "linked tasks" list — it is never a foreign key
  embedded on either aggregate.
- If MOD-0357 is ever extracted into its own service, the extraction unit is: `meeting_*` collections +
  `platform.meetings.*` permissions + `RecordLink` + this pack's own Features folder. Nothing else in
  `Diten.Platform` needs to change for that extraction to be possible — this is the ADR-003 §3 promise, made
  concrete.

---

## 3. Owned Objects

### Runtime entities (all `TenantScopedEntity`, Mongo, soft delete, tenant-first indexes)

| Entity | Collection | Purpose |
|---|---|---|
| `Meeting` | `meeting_meetings` | The meeting aggregate: type, schedule, place/link, organizer, description, `FollowUpOfMeetingId` |
| `MeetingAttendee` | `meeting_attendees` | One row per invited person: response state (invited/accepted/declined), attended/absent/excused (written only at minutes time) |
| `AgendaItem` | `meeting_agenda_items` | One ordered agenda line; may carry a `RecordLink` (see below) when it is "prepared by a task" or "raised from a carried-over action" |
| ~~`MeetingMinutes`~~ | ~~`meeting_minutes`~~ | **DROPPED (CT, 2026-09-12, S6 delivery):** no parent row is written. The current minutes ARE the latest `MeetingMinutesVersion` for the meeting; a parent carrying nothing but a meeting id would be a second collection with no owner. Everything §"Minutes as a versioned document" describes lives on the version rows. |
| `MeetingMinutesVersion` | `meeting_minutes_versions` | Append-only: draft, published, and every dated correction — never overwritten in place |
| `Decision` | *(embedded in `MeetingMinutesVersion`)* | A decision row inside a minutes version — **not** a standalone collection; see §"Decisions are not MOD-0007" |
| `MeetingType` | `meeting_types` | Tenant setting: agenda template, default action task type, `IsQualityRecord`, `RequiresESignature` (QA-set, default false), `AttendanceMandatory` |
| `RecordLink` | `meeting_record_links` | The bridge — see next subsection |

#### `RecordLink` — the one bridge, in one collection

```
RecordLink
  Id, TenantId
  SourceModuleCode: "meetings" | "tasks" | ...      (open string, not an enum — MOD-0007 joins later without a schema change)
  SourceRecordId:  Guid                              (the Meeting.Id or TaskItem.Id on the "from" side)
  TargetModuleCode: string
  TargetRecordId:  Guid
  LinkType: "preparation" | "agenda" | "bornFromMeeting" | "reviewMeeting"
  CreatedAtUtc, CreatedByUserId
```

- **Many-to-many, bidirectional by query** (query by either `SourceRecordId` or `TargetRecordId`, not a
  single-direction embedded list) — ADR-003 §"Sonuçlar".
- **MOD-0357 is the first owner and the only writer in this slice.** MOD-0024 reads it (batched, the same
  discipline every other `relatedRecords` read in the Work-Item contract already follows —
  `MOD-0024-task-checklist-engine.md` §"Effective action shape" — `relatedRecords` is read-only,
  never an implicit blocker) but never writes a row. If a second consumer needs to write links later, this
  collection is promoted to a shared contract — not duplicated (ADR-003 §"Sonuçlar", last line).
- **Never an implicit blocker.** A task linked to a meeting is not gated by the meeting's state and vice
  versa; the one documented exception is the task TYPE's own `reviewMeetingPolicy.required` flag (§7, K3),
  which is a MOD-0024 rule reading this link, not a rule MOD-0357 enforces.

#### Minutes as a versioned document

`MeetingMinutes` holds the STABLE identity (`MeetingId`, `TenantId`, `CurrentVersionNumber`,
`Status: Draft|Published`). `MeetingMinutesVersion` is append-only: a draft is edited in place (same version
row) until published; publishing freezes it (`ExpectedVersion`-conditional, same optimistic-concurrency
discipline every other MOD-0024-adjacent write uses); a correction after publish creates a **new** version
row with a mandatory `CorrectionReason`, and the **prior published version is never deleted or overwritten**
(K4). A minutes version carries:

```
MeetingMinutesVersion
  Id, TenantId, MeetingId, VersionNumber, Status: Draft|Published
  Attendance: [{ AttendeeUserId, Status: Present|Absent|Excused }]
  Decisions: [{ Code (server-minted, e.g. "D-3"), Text, DecidedByUserId? }]   (see next subsection)
  ActionReferences: [RecordLink.Id]              (decisions/agenda items that produced a task — read via RecordLink, not duplicated)
  PublishedAtUtc?, PublishedByUserId?
  CorrectionOfVersionNumber?, CorrectionReason?
  CreatedAtUtc, CreatedByUserId, UpdatedAtUtc?, UpdatedByUserId?
```

#### Decisions are not MOD-0007

A `Decision` is a **plain embedded row** inside a `MeetingMinutesVersion` — server-minted `Code` (`D-1`,
`D-2`, …, scoped to that minutes version), free text, optional decider. It is explicitly **not** a task
(K4 — "kararlar, görev DEĞİL, ayrı satır") and explicitly **not** yet a MOD-0007 aggregate: no
`DecisionId`, no forward reference to an entity that does not exist. When MOD-0007 ships, promoting this
embedded row to a real cross-reference is an additive migration this pack records as a known future
step (§20) — not something this pack builds a placeholder for today.

### CQRS (per Golden Reference Compact convention, one Feature folder per aggregate root)

Commands (Meeting): `CreateMeeting`, `UpdateMeeting`, `DeleteMeeting`, `BulkDeleteMeeting`, `CancelMeeting`,
`RescheduleMeeting`, `RespondToInvitation` (accept/decline), `ScheduleFollowUpMeeting`.
Commands (Minutes): `SaveMinutesDraft`, `PublishMinutes`, `CorrectPublishedMinutes`.
Commands (bridge): `CreateTaskFromMeeting` (delegates to `CreateTaskItemCommand` — see §7), `LinkExistingTask`,
`ScheduleReviewMeetingForTask` (the receiving side of MOD-0024's `scheduleReviewMeeting` action — see §7).
Commands (MeetingType): `CreateMeetingType`, `UpdateMeetingType`, `DeleteMeetingType`.
Queries: `GetMeetingList` (server-paged: search, filters, sort and counts over the meetings the caller may see — see §9
DataTable; R3, S53), `GetMeetingById`,
`GetMeetingMinutes`, `GetLinkedTasks`, `GetMeetingTypeList`, `GetMeetingTypeById`.

### Providers / services

| Object | Purpose |
|---|---|
| `MeetingWorkItemProvider : IWorkItemProvider` | Projects a pending invitation into a Task Center row (§16 AC-K5) — never the meeting's full content |
| `IRecordLinkService` | The one place that reads/writes `RecordLink`; MOD-0024's `relatedRecords` read and MOD-0357's own "linked tasks" list both call it, so the query shape cannot drift between the two consumers |
| `IMeetingIdempotencyKeyResolver` | `ResolveIdempotencyKey` pattern (already used by BRD reference-data ingestion) applied to meeting creation and meeting→task creation — K11 |
| `MeetingManifestProvider : IModuleManifestProvider` | Pages, permissions, `Nav.*` l10n keys — see §8 |
| `IMeetingInviteMailer` | Wraps `INotificationEventDispatchAdapter` for invite/change/cancel emails; the `.ics` attachment is a **known gap**, not built in this slice — see §7 dependency line and §20 |

### API (`api/v1/meetings`)

`POST /` · `GET /` · `GET /{id}` · `PUT /{id}` · `DELETE /{id}` · `POST /bulk-delete` ·
`POST /{id}/cancel` · `POST /{id}/reschedule` · `POST /{id}/respond` ·
`POST /{id}/follow-up` (schedule a continuation meeting) ·
`GET /{id}/minutes` · `PUT /{id}/minutes/draft` · `POST /{id}/minutes/publish` ·
`POST /{id}/minutes/correct` ·
`POST /{id}/tasks` (create-and-link, delegates to MOD-0024) · `POST /{id}/tasks/{taskId}/link` (link existing) ·
`GET /{id}/tasks` (linked tasks, via `RecordLink`) ·
`POST /tasks/{taskId}/schedule-review-meeting` (the receiving side of `scheduleReviewMeeting`) ·
`GET/POST/PUT/DELETE /types` (meeting type settings).

`api/meetings` does not exist anywhere in the repo today — no legacy collision to avoid, unlike MOD-0024's
`api/tasks` situation.

---

## 4. Entity Fields

### `Meeting` (core)

| Field | Type | Required | Rule |
|---|---|---|---|
| `Title` | string | Yes | trim, max 200 |
| `MeetingTypeId` | Guid | Yes | FK → `MeetingType`, tenant-scoped |
| `StartAt` | DateTimeOffset | Yes | |
| `EndAt` | DateTimeOffset | Yes | must be `> StartAt` |
| `Location` | string? | No | free text — physical place or a link; no format enforced (Calendar's job to structure it, not this slice's — §2) |
| `OrganizerUserId` | Guid | Yes | defaults to the creating user; may be reassigned before the meeting starts (mirrors MOD-0024's requester/holder split — the organizer is this record's "requester") |
| `Description` | string? | No | max 4000 |
| `FollowUpOfMeetingId` | Guid? | No | FK → another `Meeting` in the same tenant; null for a first-of-its-kind meeting (K6) |
| `Lifecycle` | enum | System | `Scheduled \| Cancelled \| Completed` — `Completed` is set when minutes publish, never chosen by the user directly |
| `IdempotencyKey` | string | System | server-computed on create, per `IMeetingIdempotencyKeyResolver` — K11 |

### `MeetingAttendee`

| Field | Type | Required | Rule |
|---|---|---|---|
| `MeetingId` | Guid | Yes | FK → `Meeting` |
| `UserId` | Guid | Yes | tenant-scoped user reference (same directory seam MOD-0024's assignee lookup already uses — no second user-resolution path) |
| `InvitationResponse` | enum | Yes | `Pending \| Accepted \| Declined` |
| `AttendanceStatus` | enum? | Conditional | `Present \| Absent \| Excused` — **null until minutes are drafted**; not set at invitation time |

### `AgendaItem`

| Field | Type | Required | Rule |
|---|---|---|---|
| `MeetingId` | Guid | Yes | |
| `Text` | string | Yes | max 500 |
| `SortOrder` | int | Yes | server-assigned; a continuation meeting's carried-over open actions are inserted at the FRONT (K6) |
| `RecordLinkId` | Guid? | No | set when this agenda line IS a prepared-in-advance task or a carried-over open action, never for a plain typed line |

### `MeetingType`

| Field | Type | Required | Rule |
|---|---|---|---|
| `Name` | string | Yes | trim, max 200, tenant-unique |
| `AgendaTemplate` | List\<string\> | No | ≤ 20 lines, each ≤ 200 chars — pre-fills a new meeting's agenda, editable per instance |
| `DefaultActionTaskTypeId` | Guid? | No | FK → MOD-0024 `TaskType` — the type a meeting-born action defaults to |
| `IsQualityRecord` | bool | No | default `false`; **QA sets this explicitly** — this pack never defaults a type to `true` on the QA's behalf (open question, §21) |
| `RequiresESignature` | bool | No | default `false`; recorded as a field only in this slice — the signing mechanism itself is deferred (§20) |
| `AttendanceMandatory` | bool | No | default `false` |

`TaskFieldValue`-style embedded classification fields are **not** carried on `Meeting` — MOD-0024's own
`Classification`/`AccessState`/`Redacted` triple exists because field-level authorization (BL-024) already
applies to configurable task fields; nothing in this pack's scope asks MOD-0357 to open that same surface,
so it is not pre-built here.

### MOD-0024 consumption (read-only; verified against the actual code)

- A meeting-born task is created through `CreateTaskItemCommand`, exactly the path any other create uses
  (`CreateTaskItemHandler.cs:26`). It goes through `TaskAssignmentIntentRules.Validate` and
  `ITaskAssignmentGuard.CheckTargetAsync` unchanged (`CreateTaskItemHandler.cs:125-178`, fixed by `01bc0915`) —
  MOD-0357 supplies `Title`/`Description`/`AssigneeUserId`/`DueAt` from the agenda line or the decision row and
  nothing else; it never bypasses the guard and never opens a second create path (K2).
- The closure record of that task is **MOD-0024's own** (`TaskItem.ClosureReasonCode` etc.) — MOD-0357 never
  pre-fills it from the meeting and never reads it back into the minutes (`MOD-0024-task-closure-and-reporting.md`
  §"The meeting case" — the two closure records are linked, never merged).
- `TaskType.ReviewMeetingPolicy` (verified in the WC-1 contract shape, `MOD-0024-task-checklist-engine.md`
  §"Review meeting policy": `{ requirement: notAllowed|optional|required, meetingId?, scheduledAt? }`) is
  **read**, never redefined, by `ScheduleReviewMeetingForTask` — MOD-0357 is the module that FULFILLS a
  `required` policy by creating the meeting and writing the `RecordLink` (`LinkType: "reviewMeeting"`) back;
  it never decides what the policy value should be for a given task type (K3).

---

## 5. Repo Scope

This is the ADR-003 §3 documented deviation exercised concretely: MOD-0357 is NOT under
`execution/domains/management-governance/**` for its runtime scope (that domain's own `Repo scope` line
explicitly protects `services/**` and `frontend/**` until a real MG service exists — see
`domain-config.md` §"Repo scope"/"Protected paths"). This pack is the explicit authorization this domain's
own config says is required before that boundary may be crossed.

### Backend (Diten.Platform)

- `services/Diten.Platform/src/Diten.Platform.Domain/Entities/Meetings/**` — the 8 entities + enums under
  `Domain/Enums/Meetings/**`
- `services/Diten.Platform/src/Diten.Platform.Domain/Repositories/IMeetingRepositories.cs`
- `services/Diten.Platform/src/Diten.Platform.Application/Features/Meetings/**` — Commands / Queries /
  Handlers / Validators / `MeetingModels.cs` / `Services/**` (incl. `IRecordLinkService`,
  `IMeetingIdempotencyKeyResolver`) / `Providers/MeetingWorkItemProvider.cs` /
  `SelfRegistration/MeetingManifestProvider.cs`
- `services/Diten.Platform/src/Diten.Platform.Infrastructure/Persistence/Repositories/MeetingRepositories.cs`
- `services/Diten.Platform/src/Diten.Platform.Infrastructure/Persistence/Configurations/MongoDbIndexConfigurations.cs`
  — **extend only**
- `services/Diten.Platform/src/Diten.Platform.Application/DependencyInjection.cs` — register services,
  provider, manifest (one block, additive)
- `services/Diten.Platform/src/Diten.Platform.API/Controllers/MeetingsController.cs`
- `services/Diten.Platform/tests/Diten.Platform.Application.Tests/Meetings/**`
- **One additive line into `CreateTaskItemFromTemplateHandler`'s sibling space, or a new
  `CreateTaskItemCommand` construction site inside `Features/Meetings`** — never a modification to
  `CreateTaskItemHandler.cs` itself (protected, §6).
- **One additive field on `IMessagingProvider`/`MessagingProviderEmailRequest`** (an attachment list) IS
  in scope for slice S5b (Stage 1, ADR-003 §5) — recorded here because it is the one place this pack's own repo scope
  touches a file it does not otherwise own; see §7 dependency table and §20. Not built in this pack (draft
  stage authorizes no code at all).

### Frontend (Diten.Web) — Compact set

- `frontend/Diten.Web/Controllers/MeetingsController.cs` (proxy, `[Authorize]`, `/Meetings/api/*` →
  `{GatewayUrl}/api/v1/meetings/*`)
- `frontend/Diten.Web/Views/Meetings/{Index,Create,Edit,Details}.cshtml` + `_DataTable`, `_Filter`, `_Form`,
  `_IndexL10n` + `MeetingsIndex.cs`
- `frontend/Diten.Web/Views/Meetings/{MeetingTypes,MinutesEditor}/**` — the two Compact-shaped satellite
  screens (meeting-type settings list; the minutes editor, its own page, not a tab per §"2a. TAB ≠ PAGE")
- `wwwroot/assets/js/Meetings/{index.js,index.l10n.js,form.js,meeting-form.js,minutes-editor.js,types/*.js}`
  (`meeting-form.js`: R3, S52)
- `Resources/Views/Meetings/MeetingsIndex.{en,tr,fr,es,zh,ar,ru}.resx` (+ one resx set per satellite screen)
- `wwwroot/assets/css/backbone-custom.css` — only if needed, `.meeting-*`-scoped classes (FG-003)
- Task Center (`WorkCenterNext`) — **no file changes**: MOD-0357 enters through the fourth
  `IWorkItemProvider`, which the existing WC-1 aggregation handler already iterates additively
  (`Features/WorkAggregation` untouched apart from the DI line above;
  one exception from S31: the pending-invite counter in `Features/WorkAggregation/Calendar/GetMyWorkCalendarHandler.cs`
  uses the same "not ended" rule as the invite card).

---

## 6. Protected Paths

- `services/Diten.Platform/src/Diten.Platform.Domain/Entities/Tasks/TaskItem.cs` — **no field added, ever**
  (ADR-003 §3, the deviation's own condition). A pack revision that proposes a `TaskItem` field is not this
  pack; it is a new ADR.
- `services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/**` — MOD-0024 is consumed through
  its public commands (`CreateTaskItemCommand`) and its manifest-declared permissions only; no file inside
  this tree is edited by MOD-0357.
- `services/Diten.Platform/src/Diten.Platform.Application/Features/WorkAggregation/**` — WC-1 is consumed;
  only the one DI registration line adds the fourth provider — plus ONE contract completion in S1: the
  `relatedRecords` field that `fixture-contract.js` and MOD-0024's checklist-engine pack already declare
  (capability `relatedRecords`, max 20, shape `id · type · title · link`) but no backend emits today
  (measured 2026-09-11: zero `RelatedRecord` symbols in `WorkAggregationModels.cs`/`TaskWorkItemProvider.cs`).
  Adding that declared field is not a new contract; anything beyond it is.
  One exception from S31: the pending-invite counter in `Features/WorkAggregation/Calendar/GetMyWorkCalendarHandler.cs`
  uses the same "not ended" rule as the invite card (§24.42, permission 3).
- `services/Diten.AuthService/**` — permission seed/grant is a separate MOD-0018 task; this module's
  permissions arrive through self-registration only (§8).
- `gateway/Diten.ApiGateway/**/ocelot.json` — integration-agent only (§15).
- `execution/domains/management-governance/**` other than this pack file — DWS/BPM's own scope; MOD-0357
  does not touch `Dws`/`ProcessModeling` code, collections, or permission families
  (`domain-config.md` §"Planned service isolation contract" applies by analogy, even though MOD-0357 is not
  one of the two planned internal modules that section names).
- `.antigravity/**`; Blueprint `.xlsx`; `execution/registries/**`; `execution/portfolio/**`; other domain
  services; Office documents.
- Files of other modules that S30, S31 and S36 may write are only those listed in §24.42.

---

## 7. Dependencies

| Dependency | Use | Boundary | Status |
|---|---|---|---|
| MOD-0024 task engine | Every meeting-born task, and the `reviewMeetingPolicy` read | Consumed via `CreateTaskItemCommand` and the WC-1 contract's `reviewMeetingPolicy` shape; no file inside `Features/Tasks` edited | **Exists** |
| WC-1 `IWorkItemProvider` (`ProviderCode`, `ProviderContractVersion`, `GetWorkItemsAsync(WorkItemActor, ct)`) | Pending-invitation surface in the Task Center | Fourth provider; WC-1 code unchanged except one DI line (and, from S31, the pending-invite counter in `GetMyWorkCalendarHandler.cs`, §24.42 permission 3) | **Exists** |
| `INotificationEventDispatchAdapter` / `IMessagingProvider` | Invite / change / cancel email | Never throws; returns `Response<T>`; **`.ics` attachment needs an additive field on `MessagingProviderEmailRequest`** — verified today it carries `Subject`/`To`/`Cc`/`Bcc`/`BodyHtml`/`BodyText` and no attachment field at all | **Exists, gap recorded** — this pack's S5 slice is blocked on that one additive field |
| Working Calendar / CAND-CAP-0010 | Working-time context only (not scheduling logic) | Read-only consumption, same seam MOD-0024 already uses for SLA | **Exists** |
| Hangfire seam (`IRecurringJobRegistrar` + `IBackgroundJobHandler<T>`) | None required in Phase 1 — no recurring-series generation is in scope (§20 defers "tekrarlayan seri") | N/A this slice | **Exists**, unused for now |
| Audit (FG-005) | Every write command is auditable | `IAuditableCommand` + metadata provider, same pattern every Platform write command follows | **Exists** |
| MOD-0018 | Effective permission, tenant isolation | Consumed; browser never authority | **Exists** |
| MOD-0007 (decisions) | *(future)* promote embedded `Decision` rows to a real cross-module reference | Not built — no forward reference minted now | **Does not exist — deferred, not simulated** |
| MOD-0359 (governance bodies) | *(future)* meeting-type "governing body" becomes a real FK | Not built — free-text/lookup label stands in | **Does not exist — deferred, not simulated** |
| Document Management e-signature | *(future)* sign the minutes | Only a field-summary signer exists today; the minutes text itself is out of reach | **Exists but insufficient — deferred (§20)** |
| File/blob storage | Attachments on a meeting or its minutes | No storage provider exists anywhere in the repo | **Does not exist — deferred (§20)** |
| Google Calendar/Meet | External invite/join link generation | Not built | **Does not exist — Phase 2 (§20)** |

---

## 8. Runtime Constraints

1. Mongo, tenant-scoped, soft delete, **tenant-first compound indexes** on every `meeting_*` collection.
2. `TenantId` resolved server-side (`TenantRepository<T>` overwrites it); never accepted from the client.
3. **Multi-company tenant boundary (K10, BL-057 principle):** a meeting's visibility follows the
   organizer's company (legal entity), the same three-leg rule (`ITaskAssignmentScopeResolver`) MOD-0024's
   assignment scope already enforces — same company OR reporting-chain descent OR an explicitly granted
   scope. MOD-0357 does not build a second scope engine; it asks the existing resolver.
4. Every self-registered page/action satisfies the module-self-registration contract (§"Module
   Self-Registration Standard"); the manifest, not a hand-edited catalog row, is the source of truth.
5. Idempotency (K11): both meeting creation and meeting→task creation compute a key via
   `IMeetingIdempotencyKeyResolver`, the same `ResolveIdempotencyKey` pattern the BRD reference-data
   ingestion already uses — a resubmitted create (double-click, retried request) is answered with the
   FIRST result, not a duplicate row. *(R3, S43 [K10], once in force: only while the first record is still valid; otherwise
   the next key, 21 with the first, opens a new record. Paths that do not turn the option on keep this sentence. The
   second approver answered yes on 29 December (§24.46.2); until R4 is approved and its slice is merged the sentence before this note stays in force.)*
6. Partial success is visible, never a silent all-or-nothing (K12): creating a meeting, opening a linked
   task, and sending an invite are three separate outcomes on the wire — a failed invite email must not roll
   back a created meeting, and the response tells the caller which of the three happened.
7. Browser never calls a service port: browser → `/Meetings/api/*` → Gateway 5000 → Platform.
8. 7-language l10n for every user-facing string (tenant shell) — no new hard-coded text.
9. No inline CSS (FG-003).
10. Attachments are **out of scope** this slice (§20) — no storage provider exists to receive them.

---

## 9. Layout & Shell Contract

- `shell: tenant` → `Layout = "_LayoutTenantShell";` stated **explicitly** in every `.cshtml` file.
- Routes: `/Meetings`, `/Meetings/Create`, `/Meetings/{id}`, `/Meetings/{id}/Edit`,
  `/Meetings/{id}/Minutes` (its own route — a minutes editor is not a tab of the detail page, per
  self-registration §2a: it is reached from the detail page but is a distinct route/page), `/Meetings/Types`,
  `/Meetings/Types/Create`, `/Meetings/Types/{id}/Edit` (in code: `/Meetings/MeetingTypes…`, `/Meetings/Series…` and
  `/Meetings/Report`; §24.23 item 6).
- Manifest pages declare **`IsNavigationVisible: true`** for the top-level `/Meetings` list (the
  module's own nav entry — unlike MOD-0024, which is deliberately hidden behind the Task Center; MOD-0357
  is a first-class tenant screen, not a personal-work aggregator) and, since R3 [K29a], for `/Meetings/MeetingTypes`
  (today's address), `/Meetings/Series` and the report. When it is measured that the two pages are reached from the
  menu, the two buttons on the list page go (S38-20).
- DataTable list (`/Meetings`): no upcoming/past segment (R3); filters for status, meeting type, organizer, "I am an
  attendee", linked-task presence, date range and "waiting for my response" [K21].

---

## 10. Backend File Convention

Live Platform CQRS (mirrors GoldenReferenceCompact + MOD-0024 §10):

```text
Features/Meetings/
├── Commands/            (sealed records, one per file, no Command suffix on handlers)
├── Queries/
├── Handlers/
│   ├── CommandHandlers/ {Verb}MeetingHandler.cs, {Verb}MeetingMinutesHandler.cs, {Verb}MeetingTypeHandler.cs
│   └── QueryHandlers/   Get{Meeting|MeetingMinutes|MeetingType}{List,ById}Handler.cs
├── Validators/          {Verb}MeetingValidator.cs
├── Services/            IRecordLinkService, IMeetingIdempotencyKeyResolver, IMeetingInviteMailer
├── Providers/            MeetingWorkItemProvider.cs
├── SelfRegistration/    MeetingManifestProvider.cs
└── MeetingModels.cs     (ALL DTOs in one file)
```

- Repositories inherit **`TenantRepository<T>`** (as Tasks/Organization do) — auto tenant + `IsDeleted` filter.
- Collections: snake_case **plural**, `meeting_` prefixed (Platform convention).
- Controller: thin, `CustomBaseController`, `[Authorize]` + `[HasPermission]`, `Response<T>`,
  `ICorrelationContext`.
- **Do not** create new base entity / repository base / tenant / correlation / audit / event / job
  infrastructure — `TenantScopedEntity` and the existing seams are reused verbatim.
- BSON element names PascalCase; API JSON camelCase — same as every live Platform module.

---

## 11. Frontend File Contract

Golden Reference **Compact**, mirrored file-for-file from `Views/DevEnablement/GoldenReferenceCompact/`:
`Index/Create/Edit/Details.cshtml` + `_DataTable/_Filter/_Form/_IndexL10n.cshtml` + `MeetingsIndex.cs`
marker; `index.js`, `index.l10n.js`, `form.js`; 7 resx files — for the **Meeting** list/create/edit/details
surface. Two satellite Compact-shaped screens repeat the same file set under their own module folder:
`MeetingTypes/` (settings CRUD) and the minutes editor under `Meetings/{id}/Minutes` (its own
`Details`-shaped page with a save/publish/correct action bar, not a form in the create/edit sense).

`_CreateEditOffcanvas.cshtml` and `_DetailsQuickView.cshtml` are **forbidden** under `golden_reference:
compact` (module-pack-standard.md §5) — no deviation is requested here, unlike MOD-0024's DEV-1.

---

## 12. Validation Rules

| Field | Required | Format/Rule | DB-level | Pre-check |
|---|---|---|---|---|
| `Meeting.Title` | Yes | trim, max 200 | — | — |
| `Meeting.MeetingTypeId` | Yes | must resolve, tenant-scoped, active | FK-style existence | `ExistsAndActiveAsync` |
| `Meeting.StartAt`/`EndAt` | Yes | `EndAt > StartAt` | — | — |
| `Meeting.OrganizerUserId` | Yes | must be a tenant user | — | same directory seam as MOD-0024 assignee resolution |
| `Meeting.FollowUpOfMeetingId` | No | if set, must resolve in-tenant and must not point at itself | — | `ExistsAsync` + self-reference check |
| `MeetingAttendee.UserId` | Yes | must be a tenant user; no duplicate attendee row per meeting | Unique compound index `(MeetingId, UserId)` | `ExistsByMeetingAndUserAsync` |
| `AgendaItem.Text` | Yes | trim, max 500 | — | — |
| `MeetingType.Name` | Yes | trim, max 200, tenant-unique | Unique index | `ExistsByNameAsync` |
| `MeetingType.AgendaTemplate` | No | ≤ 20 lines, each ≤ 200 chars | — | — |
| `MinutesVersion.CorrectionReason` | Conditional | required when `CorrectionOfVersionNumber` is set | — | — |
| Meeting creation, meeting→task creation | — | idempotency key computed server-side | — | `IMeetingIdempotencyKeyResolver` |

---

## 13. Failure Path to Verify

- **Duplicate meeting create (retried request)**
  - Expected: 200/201 with the SAME meeting id as the first attempt — no second row (K11). *(R3, S43 [K10], once in
    force: only while the first record is still valid; a stale record gives a new id. The second approver answered yes on 29 December (§24.46.2); until R4 is approved and its slice is merged the sentence before this note stays in force.)*
- **Duplicate meeting→task create (retried request)**
  - Expected: same task id returned, no second `RecordLink` row (K11)
- **Invite could not be sent (SMTP/adapter failure)**
  - Expected: meeting is still created (201); invite failure is reported as its own outcome, never rolls back
    the meeting (K12) — same posture MOD-0024's `NotifyAssignedAsync` already takes for assignment email
- **Linked task not found (deleted/cross-tenant) when reading a meeting's linked-task list**
  - Expected: the dangling `RecordLink` row is DROPPED from the response, never rendered as "a task" with no
    name behind it (same rule `MOD-0024-task-checklist-engine.md` already states for `relatedRecords` whose
    far end cannot be read)
- **Publishing minutes twice / editing a published version directly**
  - Expected: 409 — a published `MeetingMinutesVersion` is immutable; the only path forward is
    `CorrectPublishedMinutes`, which creates a new version row
- **Publishing before the meeting starts** (S36)
  - Expected: 409 `MEETING_MINUTES_NOT_STARTED`; the draft stays.
- **Publishing or correcting to empty minutes** (S36)
  - Expected: 400 `MEETING_MINUTES_EMPTY`; nothing is written.
- **Changing the time when the Platform transaction fails** (S35)
  - Expected: when the executor throws `PlatformTransactionUnavailableException`, 503 `MEETING_WRITE_NOT_CONFIRMED`, no
    mail, and the text does not say "not saved" (§24.6 rule 12). A failure to open the session, a commit error without
    the `UnknownTransactionCommitResult` label and a failing abort stay 500 (known limit, §24.38).
- **Correcting minutes without a reason**
  - Expected: 400, validator message, no version written
- **Responding to an invitation for a meeting the caller is not invited to**
  - Expected: 404 (no `MeetingAttendee` row for this caller — never leaks that the meeting exists to someone
    with no attendee row, mirroring the cross-tenant "404, not 403" posture used elsewhere)
- **Reassigning organizer / editing a Cancelled or Completed meeting**
  - Expected: 409 invalid-state
  - (S30) A caller who cannot manage gets 403 `MEETING_MANAGE_NOT_ALLOWED` before the state is judged.
- **Concurrency conflict** (two edits to the same meeting/minutes/type)
  - Expected: 409 + "the record changed meanwhile; reload and retry" — same wording pattern every
    MOD-0024-adjacent handler uses
- **Unauthorized actor** (missing `platform.meetings.*` key)
  - Expected: 403; UI never renders a control it cannot use (same rule MOD-0024's projection follows since
    the BL-361/BL-362 fix — a withheld control, not merely a disabled one, where the actor has no
    relationship to the record at all)
- **Cross-tenant read/update/delete**
  - Expected: 404 / empty, no metadata leak

---

## 14. Authorization Convention

```text
Policy:     [Authorize]                       (tenant user)
Permissions (PKS-001 lowercase-dotted):
  platform.meetings.read          platform.meetings.create      platform.meetings.update
  platform.meetings.delete        platform.meetings.bulk-delete
  platform.meetings.minutes-write platform.meetings.minutes-publish
  platform.meetings.types-manage   platform.meetings.read-all        (§22 D3: every meeting in the tenant, for QA/management)
  platform.meetings.series-manage  (S11: the recurring-series screens)
  platform.meetings.manage-all     (S30: change or cancel a meeting one does not organize; it grants no visibility,
                                    which still needs organizer, attendee or read-all)
```

- Constants are defined **locally** in `Diten.Platform`; the seed/grant is a separate MOD-0018 task.
- `Module=meetings` / `Scope=Tenant` is derived from the manifest's own page routes (none are `/Platform/…`)
  — the same self-registration mechanism that already prevents the B2-class scope-lock defect MOD-0024's
  own pack recorded; no permission is hand-seeded.
- **Meetings are not a permission back-door for tasks (K9).** Opening a task from a meeting requires the
  ORDINARY `platform.tasks.create`/`.assign` keys — `platform.meetings.*` grants nothing over `TaskItem`.
  Conversely, an assignee named on a meeting-born task does not need to BE an attendee of that meeting; a
  non-attending task owner sees only the meeting's title and date through the `RecordLink`'s minimal
  projection, never its agenda or minutes content (K9).
- Watchers/observers are not modeled in this slice — attendee response state (K5) is the only
  "who is following this" concept MOD-0357 carries.
- `GET lookups/attendees` answers a holder of `platform.meetings.create` or `platform.meetings.update` (S33), with
  the same rate limit.

### Notification events (manifest-declared)

`platform.meetings.invited` · `platform.meetings.rescheduled` · `platform.meetings.cancelled` ·
`platform.meetings.minutespublished`.

---

## 15. Gateway / API Routing Decision

```text
Karar: Gateway değişikliği GEREKLİ → ayrı integration-agent task'i.
```

`api/v1/meetings/**` does not exist in `ocelot.json` and no catch-all covers it. Required pair (authored by
integration-agent, **not** here): `/api/v1/meetings/{everything}` → `localhost:5057`, methods
`GET, POST, PUT, DELETE, OPTIONS`. Until it exists the proxy returns 503 — a release blocker, exactly as
MOD-0024's own equivalent gap was.

---

## 16. Acceptance Criteria (phase-tagged, K1–K12 made measurable)

### Governance
- [x] `MOD-0357` identity unchanged from this pack's frontmatter; no new ID; `verify_module_id.py` exit 0 *(S1, 5f7dd687)*
      (already measured 2026-09-11 — reproduce before `ready-for-dev`).
- [ ] `Features/Tasks`, `Features/WorkAggregation` (except one DI line and, from S31, the pending-invite counter),
      AuthService, `ocelot.json`, `TaskItem.cs`, other domains' `execution/domains/**` untouched.
- [ ] No `api/tasks`/`api/meetings` route collision; backend is `api/v1/meetings`, proxy is
      `/Meetings/api/*`.

### K1 — meeting/task are two records, link is many-to-many, bidirectional
- [ ] A meeting and a task it produced are two independently readable/deletable records; deleting one never
      cascades to the other.
- [ ] `GET /meetings/{id}/tasks` and (on MOD-0024's side) a task's `relatedRecords` both resolve through the
      same `RecordLink` rows — verified by a shared-fixture test that creates one link and reads it from
      both directions.
- [x] MOD-0024 never writes a `RecordLink` row (integration test: MOD-0024's own task handlers touch no
      `meeting_record_links` collection).

### K2 — meeting-born task is a normal task
- [ ] Creating a task from an agenda line / a decision goes through `CreateTaskItemCommand` and is refused
      exactly when an ordinary create would be (out-of-scope assignee, missing title) — same reason codes,
      no new ones invented for this path. **R4:** a decision adds its own refusals before the create, among them
      `MEETING_DECISION_ALREADY_HAS_TASK` (§24.56); the create itself still answers with its ordinary codes.
- [ ] The task carries no meeting-specific field; its closure record is authored solely by whoever completes
      the task, never pre-filled from the meeting.
- [ ] Quick entry (title + person + date) produces a task identical in shape to one made through the full
      form with those three fields filled and the rest defaulted the same way MOD-0024's own create already
      defaults them.

### K3 — task → meeting via `scheduleReviewMeeting`
- [ ] A task type with `ReviewMeetingPolicy.Requirement == required` keeps `approve`/`signoff` visible but
      disabled with `REVIEW_MEETING_REQUIRED` until the linked meeting's minutes are **published** — not
      merely scheduled (measured against `MOD-0024-task-checklist-engine.md`'s own contract text: "before a
      meeting is scheduled, approve/signoff remains visible but disabled").
- [ ] `ScheduleReviewMeetingForTask` writes exactly one `RecordLink` (`LinkType: reviewMeeting`) and never
      itself flips the task's approval state — MOD-0357 reports, MOD-0024 (or its future MOD-0007 decision
      layer) decides.

### K4 — minutes
- [ ] A draft minutes version is freely editable; publishing requires `ExpectedVersion`, a meeting that has started, and at
      least one decision, attendance mark or note (R4, §24.57 P2), and locks the row (S36).
- [ ] Editing a published version directly is refused (409); the only path is `CorrectPublishedMinutes`,
      which requires `CorrectionReason` and produces a NEW version row, leaving the prior one intact and
      readable.
- [ ] A decision row never gains a `TaskId`-shaped field — it is text plus an optional `RecordLinkId`
      pointing at the task it produced, if any.
- [ ] A task opened after minutes publish is flagged distinctly (e.g. `CreatedAfterMinutesPublished: true`
      on the `RecordLink`) so the UI can label it "added later" — per ADR-003 §5. **R4:** the flag stays; the label is not drawn on a task opened from a
      decision, because every such task is opened after publish. It stays on tasks tied to no decision.

### K5 — invitation
- [ ] `RespondToInvitation` accepts exactly `Accept | Decline`; there is no third "maybe" state in this
      slice (not requested by the owner's four asks).
- [ ] (S31) A response can be given or changed until the meeting ends; from `EndAt` on the endpoint answers 409
      `MEETING_RESPONSE_CLOSED` and the row is unchanged.
- [ ] (S35) Changing `StartAt` or `EndAt` resets every response to `Pending`, except the organizer's and the acting
      user's; changing only `Location` keeps them. When the new `EndAt` is already past, nothing is reset (owner, ledger
      item 138: an exception to decision 2, §24.41).
- [ ] (S35) The change `.ics` is built per reader, and only the reader's own line carries their row: `PARTSTAT` of their
      answer with `RSVP=FALSE` when they answered, else `NEEDS-ACTION;RSVP=TRUE` (so a reset row reads `NEEDS-ACTION`).
      Every other line, and the whole invite, is as today; cancel keeps `RSVP=TRUE` and no `PARTSTAT`.
- [ ] An accepted invitation does **not** turn into an İşlerim/My Work item (BL-026, explicitly named by the
      owner) — verified by a projection test that accepts an invite and asserts the meeting still projects
      only through `MeetingWorkItemProvider`'s pending-response surface, never through MOD-0024's own
      "mine" list.
- [ ] The `.ics` invite / change / cancel email is **Stage 1** (ADR-003 §5) and lands in slice S5b: it depends on
      ONE additive `Attachments` field on `MessagingProviderEmailRequest` (Notifications; `SmtpMessagingProvider`
      already builds MailKit bodies) — CT infra delivers that field as S5b's first step. S5 (ERP-internal
      accept/decline + calendar-open deep link) must work without it. S5b's own AC: invite, update and cancel
      each carry a valid `.ics` (METHOD:REQUEST / METHOD:CANCEL, the SAME UID across updates), verified by a
      real Gmail inbox adding and removing the event.

### K6 — continuation meeting
- [ ] Scheduling a follow-up copies `FollowUpOfMeetingId` and prepends the previous meeting's still-open
      linked-task agenda lines to the new meeting's agenda, in original order, before any newly typed lines.
- [ ] A closed (Done/Cancelled) linked task from the previous meeting is NOT carried forward.

### K7 — reschedule/cancel
- [ ] Rescheduling or cancelling a meeting notifies every linked task's owner (email + Task Center note, if
      such a note channel exists at build time) but writes nothing onto the task itself — the task's own
      lifecycle is untouched by a meeting-side change.

### K8 — meeting type setting
- [ ] A meeting type's `AgendaTemplate` pre-fills a new meeting of that type; the instance's agenda remains
      independently editable afterward (no live binding back to the template).
- [ ] `IsQualityRecord` and `RequiresESignature` default to `false` and are changed only through an explicit
      QA-authorized update — never inferred from the type's name or domain.

### K9 — permission boundary
- [ ] All eleven `platform.meetings.*` keys are attributed `Module=meetings`/`Scope=Tenant` after first
      startup (evidence required, same gate MOD-0024 measured for its own permissions).
- [ ] A user holding `platform.tasks.create` but no `platform.meetings.*` key cannot read a meeting's agenda
      or minutes, only the linked task's own fields — verified by a cross-permission test.

### K10 — tenant/company boundary
- [ ] In a multi-legal-entity tenant, a meeting organized in company A is invisible to a user in company B
      with no reporting-chain or granted-scope relationship to the organizer — same three-leg test matrix
      `TaskAssignmentScopeTests` already runs for MOD-0024, reapplied here against `Meeting.OrganizerUserId`.

### K11 — idempotency
- [ ] A meeting create retried with the same idempotency key **by a caller who can view the meeting** returns the
      SAME meeting id, no duplicate row. *(Narrowed by R1 fix round 3, review 03 F-19; binding once R1 is approved:
      from S28 on, the replay answers 200, a caller who cannot view the existing meeting gets 409
      `MEETING_CREATE_CONFLICT`, and a creator who would not be able to view the meeting they ask for is refused up
      front with 400 `MEETING_CREATOR_CANNOT_VIEW`, so their own retry never reaches the 409; S28-10. The up-front
      rule is defensive (R1 fix round 4, review 04 F-25): the create form and the Task Center always make the caller
      the organizer, so on `POST /` only a direct API caller who names another organizer and is not an attendee
      reaches it. From S15 it also guards the follow-up path (R1 fix round 7, pre-review 2 F-50): a `read-all` holder
      who is not a party of the source and names a confidential subtype gets the same 400 (S15-10, S28-10); the
      follow-up dialog does not offer confidential subtypes to such a caller, so from a screen only a type made
      confidential while the dialog was open reaches it.)* *(From S25 on, binding once R1 is approved; review 09 F-55,
      pre-review 3 F-58: a retry sent after the first call has answered returns the same meeting as above. Two
      identical creates that run at the same moment, before either has answered (a double click), give one 201 and
      one 409 `MEETING_CONCURRENCY_CONFLICT` ("reload and retry"); the retry of the second answers 200 with the first
      one's meeting, so there is still one meeting. Today both answer success with the same id. S25-7.)* *(R3, S43
      [K10], once in force: the row holds while the first record is still valid; the task row below does not change. The
      second approver answered yes on 29 December (§24.46.2); until R4 is approved and its slice is merged the sentence before this note stays in force.)*
- [ ] A meeting→task create retried the same way returns the same task id and the same `RecordLink` id.

### K12 — partial success is visible
- [ ] Creating a meeting whose invite email fails still returns 201 for the meeting, with the invite
      failure surfaced as its own field/log — never a single opaque "something went wrong."

### 7-language l10n
- [ ] All Meetings resx sets (Index + MeetingTypes + minutes editor) share one key set across all 7
      languages; no raw key ever renders.

---

## 17. Test Expectations

- Unit: entity validation, `IRecordLinkService` read/write shape, `IMeetingIdempotencyKeyResolver`
  determinism, minutes version state machine (draft → published → corrected), the K1–K12 acceptance
  criteria above as executable tests.
- Integration/HTTP (TestHost, same pattern as `TaskAssignmentWriteGuardHttpTests`/
  `TaskLifecycleAuthorityHttpTests`): create → read-back round trip; cross-tenant isolation (404/empty);
  permission boundary (403 for missing key, 404 for a non-attendee's `respond`); concurrency 409;
  meeting→task creation exercising the REAL `ITaskAssignmentGuard` (not a double) so a regression in either
  module is caught by this suite, not assumed away.
- Sabotage proof (per this repo's own testing discipline, `TaskAssignmentWriteGuardSourceTests`-style): a
  source-scanning guard test asserting every class that writes `RecordLink` either goes through
  `IRecordLinkService` or is on an explicit, reasoned exception list — proven by temporarily removing the
  call and observing red, then green again.
- Frontend smoke: create/edit/details round trip on the Meetings DataTable; minutes editor draft→publish→
  correct flow; `verify_datatable_page.py --area Meetings --module Meetings --reference compact`.
- Build PASS: `Diten.Platform` (API+Application+Domain+Infrastructure), `Diten.Web`, gateway (once routed).
- RESX parity PASS across all 7 languages for every Meetings resx set.
- `NavManifestL10nGuardTests`-equivalent: `Nav.Module.meetings` + `Nav.Page.{PageCode}` present in all 7
  `SharedResource.{lang}.resx` files.

---

## 18. Ready-for-dev Checklist

- [ ] Golden Reference Compact (backend + frontend) read as template; no folder/naming deviation planned.
- [ ] Frontmatter complete (`service: Diten.Platform`, `shell: tenant`, `golden_reference: compact`,
      `entity_base: TenantScopedEntity`).
- [ ] Layout & Shell Contract: `Layout = "_LayoutTenantShell"` stated explicitly, per file, in the AC.
- [ ] Backend File Convention: `Handlers/CommandHandlers/` + `Handlers/QueryHandlers/` split named.
- [ ] Frontend File Contract: Compact set complete for Meetings + MeetingTypes + minutes editor; no
      offcanvas files listed.
- [ ] Validation Rules written for every field.
- [ ] Failure Path to Verify: ≥ 4 scenarios present (duplicate, missing, unauthorized, concurrency) — this
      pack lists 10.
- [ ] Authorization Convention: full permission list + policy + actor type.
- [ ] Gateway routing decision explicit (required + integration-agent task named).
- [ ] Acceptance criteria are testable, phase-tagged, and map 1:1 to K1–K12.
- [ ] Test expectations cover build/verifier/RESX/HTTP smoke/sabotage proof.
- [ ] Owner has answered the open questions in §21, or explicitly deferred each with a reason.
- [ ] Owner has approved the S1–S10 slicing in §19, or reordered it.

---

## 19. Implementation Notes

**Slicing (each slice is its own WP; this pack authorizes none of them yet):**

| Slice | Scope |
|---|---|
| S1 ✅ `5f7dd687` (2026-09-11; CT doğruladı, canlı değil) | `RecordLink` collection + `IRecordLinkService` + MOD-0024's `relatedRecords` read wired to it (the one point of contact with `Features/Tasks` this pack allows) |
| S2 ✅ (2026-09-11; CT doğruladı, canlı değil) | `Meeting`/`MeetingAttendee`/`AgendaItem`/`MeetingType` backend CRUD + manifest (9 izin) + meetings resolver; UI yok. Not: manifest `Nav.Module.MEETINGS` ve `Nav.Domain.MANAGEMENTGOVERNANCE` anahtarlarını 7 dilde ister (Web nav muhafızı) — ayrı l10n işi |
| S3 ✅ (2026-09-11; CT doğruladı; canlı: ajan + CT sahibin oturumuyla — menü, liste boş durumu, oluştur formu (tür/katılımcı seçicileri boş: dev kiracısında tür ve pozisyon yok), 404 sayfası, Görev Merkezi regresyonsuz, konsol hatasız) | Screens: list (DataTable), create, edit, detail + Web proxy + gateway + 2 lookup; gündem detay sayfasında (create isteğinde alan yok); `Nav.Page.MEETINGS` 7 dil ayrı l10n işi; verifier 58/84 (boş-area yol birleştirme ve proxy mimarisi — araç sınırı); dev kiracısında pozisyon yok → seçiciler boş (BL-356) |
| S3b | Ortak takvim bileşeni (ay/hafta/gün), Görev Merkezi sürükle-planla, toplantılar salt okunur; Toplantılar sayfası ve davet kartları 2c. — Görev Merkezi dilimi (2b) WP-UI-CALENDAR-VIEW-01 ile yapıldı (commit CT'de): `shared/diten-calendar.js` + `shared/diten-zoned-time.js` + `Views/Shared/_CalendarAssets.cshtml` (yerel FullCalendar 6.1.15, CDN yok, yalnız takvim çizen sayfada), eski elle yazılmış `renderCalendar` kaldırıldı; BL-365 #4 bu işle kapanır. Toplantılar sayfasının aynı bileşeni kullanması ve davet kartları → 2c. **2c yapıldı** (WP-UI-MEETINGS-CALENDAR-01, P-2026-09-29-04, commit CT'de): Toplantılar liste ↔ takvim anahtarı (`?view=calendar`, varsayılan liste), takvim = ortak bileşen salt okunur ay/hafta/gün; kayıtlar listeyle aynı küme (liste API'si görünen aralık FromUtc/ToUtc + sayfanın tek süzgeç kuralı `MeetingsList.matchesFilters`, bütün sayfalar okunur, eksik aralık söylenir); kabul/düzenlediğim dolu, yanıt bekleyen kesik, reddedilen ve iptal çizilmez, saat kiracı diliminde, gün gölgesi akışın `days`'inden; tıklama → ayrıntı. Davet kartı tek modül `shared/diten-invite-card.js` — Görev Merkezi Davetler paneli ve Toplantılar "Yanıt bekleyen davetlerim" paneli (sayı ile) onu kullanır; kabulde kendi planlı bloğumla çakışma (akışın `overlapsPlan`, yarı açık) `showConfirm` ile uyarır, engellemez; ret sessiz; davetler sürüklenmez. Akışa okuma anında hesaplanan ek alanlar: toplantıda `overlapsPlan` + `planOverlap`, görevde `warnings[]` (BL-471). `calendarUnresolved` uyarısı iki takvimde tek uygulamadan (`DitenCalendar.unresolvedNotice`). Önceki satır: "Read-only month calendar view on the meetings list … BL-365 #4". Sahip kararı 2026-09-11: takvim evet, kanban hayır (üç durum, akış yok); tasarım 2026-09-17, BL-451 2026-09-29 |
| S4 | Meeting → task (three moments) and task → meeting (`scheduleReviewMeeting` receiving side) — ✅ delivered 2026-09-11, commit `680cb888` (WP-MG-MOD0357-S4-TASK-BRIDGE-01): preparation + on-the-spot moments (minutes-born moment → S6), link existing (agenda), receiving side of scheduleReviewMeeting with RecordLink reviewMeeting; K9 dual permissions, K11 idempotency (app-level), reviewMeetingPolicy projection fixed at optional (no TaskType field invented). Live proof waits for BL-358. |
| S5 | Invitation: ERP-internal accept/decline + Task Center trigger — ✅ PARTIAL 2026-09-11, commit (see git log "invitations — accept or decline") (WP-MG-MOD0357-S5-INVITATION-01): respond endpoint (K5), invite/change/cancel mail via IMeetingInviteMailer (K12, never rolls back), organizer = Accepted attendee, 3 templates × 7 languages. Task Center inbox card NOT done — stop rule hit: WC-1 contract has no `meetingInvite` type / accept-decline actions (app.js glyphs are a trigger-only fixture). → S5c |
| S5c | Task Center invite card — ✅ delivered 2026-09-12, commit `d3fa0058` (WP-MG-MOD0357-S5C-INVITE-CARD-01): WC-1 contract gains the `meetingInvite` intent + `acceptInvite`/`declineInvite` with five shape rules and eight self-tests; `MeetingWorkItemProvider` (3rd provider) + dispatcher onto S5's respond command; inbox card with a visible Decline; showcase fixture retired; CT added the real-Mongo pending-query test. Original scope:  extend the WC-1 contract (`fixture-contract.js`) with item type `meetingInvite` and action codes `acceptInvite` / `declineInvite`; add `MeetingWorkItemProvider` (4th IWorkItemProvider: my Pending invitations → inbox; accepted never becomes an İşlerim item, BL-026) and the inbox card with Accept/Decline calling `/respond`; retire the trigger-only showcase fixture. Open from S5: organizer cannot yet remove own attendee row (no backend constraint); a real invite email needs a second eligible user in dev. |
| S5b | `.ics` invite / change / cancel email — first step: additive `Attachments` field on `MessagingProviderEmailRequest` (CT infra, Notifications); then `IMeetingInviteMailer` attaches the `.ics` (same UID across updates; METHOD:CANCEL on cancel). Stage 1 per ADR-003 §5 — ✅ delivered 2026-09-13, commit `af7e03cc` (WP-MG-MOD0357-S5B-ICS-INVITE-01): additive `Attachments` carried through the synchronous notification chain (nothing persisted), `invite.ics` on invite/change/cancel, UID = meeting id on all three, SEQUENCE = Version, METHOD REQUEST/CANCEL, octet folding. CT correction: display names are DQUOTEd parameter values (RFC 5545 §3.2, RFC 6868), not TEXT-escaped. Both closed by WP-MG-MOD0357-BL374-RETRY-FIDELITY-01 (2026-09-13): a retry replays the stored .ics; an unresolved organizer gets no .ics. Live proof via Mailpit not yet run. |
| S6 | Minutes: draft, publish, correct, decisions-as-rows — ✅ delivered 2026-09-12, commit `23af2e58` (WP-MG-MOD0357-S6-MINUTES-01): append-only `MeetingMinutesVersion`, publish locks and sets the meeting Completed, correction demands a reason and writes v+1 while v stays byte-identical, decisions are server-numbered rows holding a RecordLinkId (never a TaskId), a task opened after publication is labelled "added later" and listed separately, own page not a tab, 7 languages. Real-Mongo test pins the unique version index. |
| S7 | Continuation meeting (K6 carry-forward) — ✅ delivered 2026-09-12, commit `4e1be23d` (WP-MG-MOD0357-S7-FOLLOWUP-01): schedule a follow-up from a closed meeting, `followUp` RecordLink back to the source, `FollowUpOfMeetingId` on the new meeting, idempotency key (resubmit returns the same meeting), a meeting cannot be its own follow-up, 7 languages. **CT correction in the same commit:** carry-forward first counted only the agenda-ANCHORED links, so an open action the meeting itself PRODUCED (on the spot, S4, or born from a published decision, S6) had no agenda line and did not carry — the one carry-forward a management review exists for. Now anchored lines first in the source meeting's own order, then `bornFromMeeting` links by creation time, no task twice; `preparation` stays out on purpose (that work fed INTO the meeting). |
| S8 | Meeting type setting screen — ✅ delivered 2026-09-11, commit `6bab238c` (WP-MG-MOD0357-S8-MEETING-TYPES-01): list/create/edit under `platform.meetings.types-manage`, nav-visible page MEETING_TYPES (7 languages), agenda-template pre-fill on the meeting form (K8 box 1 — code + tests; live proof waits for dev organisation data, BL-358), K8 box 2 flags default off. Also closed the Task Center dialog-helper duplication (BL-365/BL-367). |
| S9 | `reviewMeetingPolicy.required` gate wired end-to-end against a real MOD-0024 task type. **Owner decision 2026-09-13:** the decision action unlocks when the linked review meeting's minutes are PUBLISHED, not when the meeting is merely scheduled (K3 already says so; MOD-0024's checklist-engine pack said "scheduled" and is corrected on the PSS branch). Field delivered on MOD-0024's side: `TaskType.ReviewMeetingRequirement`, commit `b5eac362` (PSS branch). Remaining: the projection reads it and gates approve/signoff. **2026-09-15:** no longer waits for main — the meetings lane contains the task-engine lane (merge chain Auth ⊂ PSS ⊂ meetings), so the field and the minutes are in one tree; implementation WP-MG-MOD0357-S9-REVIEW-GATE-01. **Code 2026-09-15 `a9c40ee0` — live check pending:** `start` is never gated; `complete` and `submitReview` are disabled in the projection and refused by the server (409 REVIEW_MEETING_REQUIRED) until a linked non-cancelled review meeting has PUBLISHED minutes; one reader (`ReviewMeetingGateReader`) and one rule (`ReviewMeetingDecisionGate`). CT sabotage: submit gate skipped → 7 red. |
| S11 | Recurring meeting SERIES (weekly quality review, monthly management review): a light rule generating instances on the task engine's recurrence/Hangfire pattern, each instance chained to the previous as a follow-up (K6). Owner decision 2026-09-11 — moved INTO Stage 1 because the Blueprint scopes MOD-0357 as *cadence*; exceptions and attendee-calendar writes stay with Google (Phase 2) — ✅ delivered 2026-09-12, commit `3587b368` (WP-MG-MOD0357-S11-MEETING-SERIES-01): `MeetingSeries` rule (type, frequency Weekly/Monthly/Quarterly/Yearly, interval, window, duration, organizer, attendees, `LeadTimeDays`, `ChainAsFollowUp`) + CRUD screen under `platform.meetings.series-manage` (7 languages, nav page MEETING_SERIES) + `MeetingSeriesSweepJob` on the existing Hangfire seam. **No third creation path:** the first instance goes through `CreateMeetingCommand`, every later one through S7's `ScheduleFollowUpMeetingCommand`, so the carry-forward and the cross-link are the same code a hand-scheduled continuation uses. The claim (`LastProcessInstanceId` under an expected-version write) happens BEFORE the create, so the failure mode is a missed occurrence, never a duplicate meeting. The organizer comes from the rule and never from `ICurrentUserContext` — a sweep has no "self" (the bug `TaskRecurrenceRule`'s own comment records). **Two switches hold the job off:** `BackgroundJobs:RegisterStandardJobs` and `EnabledJobs["Diten.Platform.MOD-0357.MeetingSeriesSweepJob"]`; production has a third, `BackgroundJobs:Enabled=false`. "The series is not generating" is a configuration question before it is a defect. **Measured by CT, not in the agent's report:** a generated instance DOES send the S5 invite mail, and because the acting user is `Guid.Empty` the mailer excludes nobody — the organizer receives an invitation to their own series meeting (BL-373). |
| S10 | Live-session verification pass (this repo's own "green tests ≠ working" discipline — HTTP-level round
        trips against a running Platform, not only in-memory doubles) — **run 2026-09-13** (WP-MG-MOD0357-S10-LIVE-PASS-01): PASS S3, S8, S4 meeting→task, review-meeting action disabled once scheduled, S6, S7, BL-379. FAIL, fixed by CT the same day: the Task Center "schedule review meeting" click (`bea716aa`, BL-381); the S11 sweep could not run — handler missing from DI, and a disabled job stayed in Hangfire (`87f660ac`, BL-382). NOT RUN: S5/S5c invite accept-decline, S5b `.ics` in Mailpit, BL-374 retry — the dev tenant has one real user; S11 generate + no-duplicate — blocked by BL-382. Rerun those four once a second tenant user exists. **S10B rerun 2026-09-13:** S11 PASS end to end (one instance, no duplicate on a second trigger, the job gone from Hangfire after its flag was switched off). S4b FAIL on a second layer — the Task Center views did not load Meetings/api.js (fixed by CT, BL-381). BL-374 FAIL — a first-send failure was never scheduled for retry (fixed by CT). S5b partial: the generated invite .ics is correct (UID, SEQUENCE, METHOD, quoted CN). NOT RUN again: S5/S5c and the change/cancel mails — still no second position-assigned user. |
| S12 | **Toplantı raporu ve aksiyon kaydı** (BL-396, owner decision 2026-09-14) — spec written 2026-09-14 (WP-MG-MOD0357-S12-MEETING-REPORT-PACK-01), **ready-for-dev — owner decisions 2026-09-15 (§23.13)**, full spec at §23. Content: period/type/organizer-filtered meeting list, attendance rate, decisions, open+overdue actions born from a meeting (Blueprint "Follow-up Register"). Visibility = the meeting's own rule (D3), no new hole. Export needs a real audit trail — **shares its prerequisite with MOD-0024's own Dilim 1e/BL-347 gap** (§23 "Audit trail — shared prerequisite, not a private one"); not authorized for code until that shared writer exists AND the owner approves this row's status. **2026-09-15: both hold** — `IDataExportAuditWriter` landed (`5681eaac`, BL-347) and the owner approved (§23.13); implementation WP-MG-MOD0357-S12-MEETING-REPORT-01. |

Each slice needs its own go-ahead once this pack reaches `ready-for-dev`; `@orchestrator` does not run S2
before S1's acceptance criteria are demonstrated, per the standard Phase-by-Phase discipline MOD-0024's own
pack already models.

**Naming note:** `MeetingMinutes`/`MeetingMinutesVersion`, not `MeetingReport` — "report" was ADR-003's own
working phrase for the general closure-record vocabulary (`MOD-0024-task-closure-and-reporting.md`'s
"meeting report"), but "minutes" is the term ISO 9001 §9.3.2 and the company's own `GMG-QMS-SOP-0013`
("Management Review" SOP; `task_type_code: MGMT-REVIEW`, `GMG_ERP_Task_Type_Seed_2026-08-24.csv`) use for
this exact record — matching the vocabulary the SOP already uses.

---

## 20. Follow-up Items

Verbatim from ADR-003 §6, plus the two items ADR-003 names elsewhere in the same document:

- Google Calendar/Meet integration (Phase 2).
- E-signature on the minutes text (DM's e-signature today signs a field summary only; QA must decide
  whether/how a minutes document is signed).
- File attachments on a meeting or its minutes (no storage provider exists in the product yet).
- Tasks assigned to an external (non-tenant-user) attendee.
- Room/resource booking.
- ~~Recurring meeting series~~ — moved into Stage 1 as slice S11 (owner, 2026-09-11); only Google-side exceptions/attendee-calendar sync stay deferred. Original note: today every meeting,
  including a "continuation", is created one at a time.
- AI-suggested actions from a transcript or agenda.
- Connecting Enterprise Strategy's "Strategic Reviews" screens to this engine.
- `.ics` invite email is **not** a follow-up — it is Stage 1, slice S5b (§19); only the additive attachment
  field it needs is recorded in §7 as a dependency (CT infra).
- Promoting an embedded `Decision` row to a real MOD-0007 cross-reference, once MOD-0007 exists.
- A real `MeetingType.GoverningBody` foreign key, once MOD-0359 exists.

---

## 21. Open Questions to Owner

- **Minutes as a quality record, by default or per type?** K4/K8 currently leave `IsQualityRecord` a
  per-`MeetingType` setting QA fills in, defaulting to `false`. Is that the right default, or should the
  `MGMT-REVIEW` task type's own governing SOP (`GMG-QMS-SOP-0013`) make quality-record status the DEFAULT
  for any meeting of that type specifically, with QA opting OUT rather than in?
- **External attendee email privacy.** An attendee row today assumes a tenant user (`UserId`). If a
  non-tenant participant (a customer, auditor, external consultant) needs to appear on the attendee list,
  what may be stored about them (name/email only? nothing persisted beyond the invite send?) and who may
  see it?
- **Multi-company tenant visibility.** §16 K10 applies the existing three-leg assignment-scope rule to
  `Meeting.OrganizerUserId`. Is that the right analogy for meeting VISIBILITY specifically (as opposed to
  who may be *assigned* a task), or should a meeting be visible more broadly within its own legal entity
  regardless of reporting-chain distance from the viewer?
- **Organizer departure.** If the organizer leaves the tenant (deactivated user), does the meeting need an
  explicit reassignment step (mirroring MOD-0024's reassign/return model), or does it simply keep its
  historical organizer field and become read-only for editing purposes?
- **Retention.** How long do published minutes and their correction history need to be retained? Is this
  governed by the same policy as controlled documents (`GMG-QMS-SOP-0013` review cycle: 24 months) or does
  a meeting record need its own retention rule?

---

## 22. Owner Decisions (2026-09-11) — answers to §21, binding for every slice

- **D1 · Minutes as quality record:** default `IsQualityRecord = false` per meeting type; the *Management review*
  type (`MGMT-REVIEW`, GMG-QMS-SOP-0013) defaults to `true`. QA may change either through the meeting-type setting;
  never per meeting instance. SAP/Oracle do the same at TYPE level (a controlled document's type decides its record
  status), which is why this is a setting, not a checkbox on the meeting.
- **D2 · Attendees from another company:** allowed — any ACTIVE tenant user may be invited, whatever their legal
  entity or unit; the people picker groups by company/unit only for findability. Tasks raised in the meeting still
  obey the task assignment scope (K9); inviting is not assigning. External (non-tenant) attendees stay deferred (§20).
- **D3 · Visibility (owner undecided → Control Tower default, revisable by ADR):** a meeting is visible to its
  organizer, its attendees and whoever holds `platform.meetings.read-all` (QA/management, tenant-wide). No
  company-boundary rule in Stage 1; `read` alone shows only meetings you are part of. Unauthorised readers get 404.
- **D4 · Organizer leaves:** an explicit *reassign organizer* command (mirrors MOD-0024 reassign); the historical
  organizer stays in the record and in every published minutes version.
- **D5 · Retention:** minutes of quality-record types follow the controlled-document retention rule; all other
  meetings and minutes are never hard-deleted (soft delete only), no separate retention rule in Stage 1.

---

## 23. Slice S12 — Meeting Report & Action Register (BL-396)

> **Status of this section: PROPOSED.** Written per WP-MG-MOD0357-S12-MEETING-REPORT-PACK-01 (Prompt P1 v1,
> "yalnız paket dilimi — kod YOK"). It authorizes no code. Owner approval turns this row's status from
> proposed to `ready-for-dev`, the same gate every other slice in §19 passed through — see §23.9.

### 23.1 Scope (owner decision, BL-396, 2026-09-14)

Content, verbatim from the owner's decision:

- A **meeting list**, filterable by period, meeting type, and organizer.
- **Attendance rate** per meeting (and rolled up over the filtered set).
- **Decisions** — the `Decision` rows already embedded in each meeting's latest `MeetingMinutesVersion`
  (§3 "Decisions are not MOD-0007"; no new entity).
- **Open and overdue actions born from a meeting** — the Blueprint's "Follow-up Register": tasks reached via
  `RecordLink` with `LinkType: bornFromMeeting` or `LinkType: preparation` (§23.3), task status/due date read
  from MOD-0024, never duplicated.

This is a **read/reporting slice**. It adds no new `Meeting`/`MeetingAttendee`/`AgendaItem`/`MeetingType`/
`MeetingMinutesVersion`/`RecordLink` field and writes nothing to any of them — same posture MOD-0024's own
work-report pack takes toward `TaskItem` (`MOD-0024-task-closure-and-reporting.md` §3: "No new persisted
runtime object is authorized"). It is **not** a second reporting engine: §23.2–§23.5 name, by file and
section, the exact MOD-0024 pieces this slice reuses as a pattern rather than reinvents.

### 23.2 Screens

One new page under the existing `/Meetings` list, mirroring `/Meetings/Types` and `/Meetings/Series`'
own shape (§9: nav-visible children of the top-level list, each its own route, not a tab):

| Route | Purpose | Nav |
|---|---|---|
| `/Meetings/Report` | The report screen: filter bar (period, type, organizer — same three the owner named), a summary tile row (meeting count, attendance rate, decision count, open/overdue action count — same "tile row" shape as `/Tasks/WorkReport`'s four tiles, `MOD-0024-task-closure-and-reporting.md` §11 Faz 5b), the filtered meeting list, a Decisions section, and the Action Register (open + overdue, sortable by meeting/due date/assignee) | `IsNavigationVisible: true`, `ParentPageCode: MEETINGS`, `PageType: "List"` — same manifest shape as `PageMeetingTypes`/`PageMeetingSeries` in `MeetingManifestProvider.cs` *(R3, S38 Ö6: from S38 on the Types, Series and Report pages have no parent page, once the measurement in S38 allows it)* |

No offcanvas, no create/edit form — this is `golden_reference: compact`'s reporting exception the same way
MOD-0024's own work-report pack sets `golden_reference: none` (frontmatter, this pack's own line 7 stays
`compact` for the Meeting/MeetingType/Series CRUD surfaces; S12 is a read-only page under the SAME shell,
not a CRUD surface, so it carries no create/edit/details file trio — `_Filter.cshtml` + `_IndexL10n.cshtml`
only, no `_DataTable.cshtml` DataTables-v2 contract since the meeting list here is filter-and-render, not a
sortable/paginated grid the golden-reference DataTable template governs; the Action Register sub-list MAY use
`_DataTable.cshtml` v2 on its own, since it IS a paginated grid — decided at implementation time, not here).

### 23.3 Data sources and query bounds

| Data | Source | Read pattern |
|---|---|---|
| Meeting list (period/type/organizer) | `Meeting` collection, same shape `GetMeetingList` already reads (§3 CQRS) | New query, same repository, REQUIRED period (mirrors `IWorkReportRepository`'s own required-period rule, `MOD-0024-task-closure-and-reporting.md` §12 item 19 — "no filtered read exists; a full-collection scan at scale is refused by requiring a period") |
| Attendance rate | `MeetingAttendee.InvitationResponse`/`AttendanceStatus` per meeting in the filtered set, aggregated in the database (`Aggregate().Match().Group()`, same pattern as `WorkReportRepository`) | Derived, never authored — same "B · analytics, not a record" posture `MOD-0024-task-closure-and-reporting.md` §1 draws between closure record and work report |
| Decisions | `MeetingMinutesVersion.Decisions[]` (embedded), latest **published** version per meeting in the filtered set — a draft's decisions are not yet real (K4: "editing a published version directly is refused"; a draft can still be corrected/abandoned) | Read-only projection; no `Decision` entity is minted (§3 already forbids it) |
| Open + overdue actions (Follow-up Register) | `RecordLink` rows where `SourceModuleCode: "meetings"`, `SourceRecordId` ∈ {meeting ids in the filtered set}, `LinkType` ∈ `{bornFromMeeting, preparation}` — **not** `agenda` (an agenda anchor is where the line SITS, not where the task was BORN) and **not** `reviewMeeting` (that link points the other direction: a task requiring a meeting, not a meeting producing a task) | `IRecordLinkService`'s existing batched read (§3: "the SAME query shape cannot drift between the two consumers" — this makes a THIRD consumer, still through the one service, never a raw collection query) |
| Task status/due date for each action | MOD-0024's `TaskItem` (`Lifecycle`, `DueAt`, `AssigneeUserId`), read **only** — batched by id, same discipline `RecordLinkRepositoryMongoTests.ListBySourceAsync_and_ListByTargetAsync_batch_N_ids_into_ONE_call` already pins for the S1 `relatedRecords` read | No write, ever — `Features/Tasks/**` stays protected (§6) |

**Query bounds:**
- The meeting-list, attendance and decisions reads are bounded the same way `IWorkReportRepository`'s own
  criteria are: a **required** `From`/`To` period, no unbounded "all time" query. Meeting type and organizer
  filters are additive `$match` clauses on an already tenant-scoped, already period-scoped pipeline.
- The Action Register is **not** period-bound by the ACTION's own due date (an overdue action from six months
  ago must still show as overdue) — it is bound by the filtered set of MEETINGS the action was born from
  falling inside the period, mirroring how MOD-0024's own ageing report is anchored to the report's own edge,
  never to "everything that ever existed" (`MOD-0024-task-closure-and-reporting.md` §12 items 28–29).
- On-screen the meeting list and the Action Register are **paginated**; the summary tiles are the aggregated
  totals, not a client-side sum of a page.
- **Index:** no new collection, so no new base index family — but `meeting_record_links` needs a compound
  index `(TenantId, SourceModuleCode, LinkType, SourceRecordId)` if `IRecordLinkService`'s existing
  `ListBySourceAsync` does not already carry one shaped for a MULTI-id batched lookup filtered by `LinkType`
  (S1 built it for the single-record `relatedRecords` read; S12 is the first caller that asks "every
  `bornFromMeeting`/`preparation` link for THIS SET of meetings" — verify against the live index list before
  `ready-for-dev`, add if missing, never query un-indexed at tenant scale).

### 23.4 Action register vocabulary — tied to task lifecycle, consistent with S7 carry-forward

- **Open:** the linked `TaskItem.Lifecycle` is not `Done` or `Cancelled` (the same two terminal states every
  other MOD-0357↔MOD-0024 read already treats as closed — §16 K1 "deleting one never cascades", §7 dependency
  table).
- **Overdue ("geciken"):** open **and** `TaskItem.DueAt` is set and in the past (relative to "now" at query
  time, not frozen to the filter period's own end — an action does not stop being late because the report
  window moved past it).
- **Closed ("kapanan"):** `Lifecycle` is `Done` or `Cancelled` — shown in the register for context/history
  (so a reader can see "this WAS overdue and got closed", not just the currently-open set) but excluded from
  the open/overdue tiles.
- **Attribution — which meeting an action counts against:** the action's **origin** meeting, i.e. the
  `SourceRecordId` of its `bornFromMeeting`/`preparation` `RecordLink` row (§23.3) — **never** the latest
  continuation meeting it was carried into. This is the only answer consistent with S7's own design (§19 S7):
  carry-forward writes a **new, additional** `agenda`-type link anchoring the open line onto the continuation
  meeting's agenda; it does **not** rewrite or move the original `bornFromMeeting`/`preparation` link. An
  action can therefore have one birth link and several later agenda-anchor links across a chain of
  continuations — the register counts it once, against its birth, and MAY show "last carried to: {meeting}"
  as a secondary, non-attributing column derived from the newest `agenda` link in the chain, if the owner
  wants that detail (§23.9, open question).

### 23.5 Permission model — two options, owner's call

Both options land at `Scope: Tenant` regardless of which is chosen: the new page's route is `/Meetings/Report`,
not `/Platform/…`, so `ModulePageDescriptorNormalizer.ScopeFromRoute` (`.antigravity/rules/module-self-registration-standard.md`
§2c) derives `Tenant` automatically — no hand-classification either way.

**Option A — reuse `platform.meetings.read` / `platform.meetings.read-all` (no new key).**
- The report's own visibility rule (§23.6) is already exactly what these two keys already mean (§14 D3:
  organizer + attendee visible with `read`, everything with `read-all`) — the report shows nothing a `read`
  holder could not already piece together by opening each meeting one at a time; it is a faster read of the
  same data, not a wider one.
- Unlike MOD-0024's `platform.tasks.read`, `platform.meetings.read` carries **no** `PersonalWorkSurfaceScoped`
  collision — Meetings is deliberately **not** a personal-work aggregator (§9: "a first-class tenant screen,
  not a personal-work aggregator", the opposite of MOD-0024's own reason for minting
  `platform.tasks.work-report.read` separately from `platform.tasks.read`, `MOD-0024-task-closure-and-reporting.md`
  §12 item 20). The reason MOD-0024 split its key does not reproduce here.
- **Trade-off, stated plainly:** `read`/`read-all` ALSO grant opening an individual meeting's own detail and
  published minutes. Someone the owner wants to see ONLY the aggregate report/export (a QA auditor who should
  not browse arbitrary meeting content) cannot be given that narrower grant under Option A.

**Option B — mint `platform.meetings.report.read` / `platform.meetings.report.read-tenant-wide` (new keys,
mirrors MOD-0024's own precedent exactly: `platform.tasks.work-report.read` / `.read-tenant-wide`).**
- Gives the trade-off in Option A a real answer: a role can hold the report key without the per-meeting
  `read` key, or vice versa.
- Costs two more keys in a permission family that already has nine (§14) — more surface to seed, grant, and
  keep attributed `Module=meetings`/`Scope=Tenant` (§16 K9's own evidence gate would grow by two rows).
- Symmetric with the ONE other reporting slice in the product (MOD-0024's), which is a real argument for
  consistency even though the collision that forced MOD-0024's hand does not itself apply here.

**This pack does not choose.** Recommendation, not a decision: **Option A**, because the trade-off it accepts
(no report-only, meeting-content-blind role) has not been asked for by anyone, and Option B's two new keys are
a cost paid against a need not yet stated. **If the owner picks Option B, that is a new permission key and
requires explicit owner approval before it is seeded** (module-pack-standard.md §10 "Yeni anahtar önerilirse
sahip onayı gerektiğini açıkça yaz" — this line satisfies that instruction; the approval itself is not given
here).

### 23.6 Visibility — the meeting's own rule, no new hole

The report list, the decisions, and the action register are **filtered by the same D3 rule** every other
Meetings read already applies (§14, `MeetingEligibility.CanView`, `MeetingCommandHandlers.cs`):
`hasReadAll || meeting.OrganizerUserId == callerUserId || attendeeUserIds.Contains(callerUserId)`. A `read`
holder's report contains only meetings they organized or attended; a `read-all` holder's contains every
meeting in the tenant for the filtered period. **The report never widens what a `read` holder could already
see one meeting at a time** — it is the SAME predicate, applied as a `$match` stage instead of a per-request
check, which is the only way a report can exist without becoming its own, second visibility system (the exact
trap `MOD-0024-task-closure-and-reporting.md` §12 items 16–17 name for its own report: "a second scope engine
was NOT written").

The Action Register inherits this transitively: an action is listed only if its origin meeting passes the
same `$match`. A task's OWN assignee-scope visibility (K9: "a non-attending task owner sees only the
meeting's title and date") is irrelevant here — the register is read through the MEETING's visibility, not
the task's; a `read-all` holder sees every open action born from every meeting, including ones whose assignee
they could not otherwise see as a task-holder, exactly as `read-all` already means for the meeting itself.

### 23.7 Export and audit trail contract

**Same query, not a second one** — same discipline BL-346 states for its own export ("the file is the
report's own rows": `ExportAsync` calls the same `ReadAsync` the numbers use). Proposed shape, mirroring
`GET /api/v1/tasks/work-report/export?format=csv|json` file-for-file:

```text
GET /api/v1/meetings/report/export?format=csv|json&dataset=meetings|decisions|actions&{same filters as the screen}
```

`dataset` is required and picks ONE of the three grains (meetings, decisions, actions) rather than blending
them into one file — MOD-0024's own export never mixes grains either, and a "toplantı satırı + karar satırı +
aksiyon satırı" CSV would need three different column sets fighting for one header row.

Decisions carried over from BL-346, applied identically here: same permission as the screen (no separate
`.export` key — Option A/B above already covers read; **R4:** this no longer holds for export, which waits for its own key `platform.meetings.export`, §24.59), 50 000-row refusal
(`MEETING_REPORT_EXPORT_TOO_LARGE`, same posture as `WORK_REPORT_EXPORT_TOO_LARGE` — refuse, never silently
truncate), UTF-8 BOM, invariant-culture numbers, English column headers, a localized filename prefix
(`toplanti-raporu_…` / `meeting-report_…`), the `Content-Disposition`/row-count header pair proxied through
Web and Gateway unchanged, and the object-URL revoke happening in a `finally` block.

**Audit trail — GxP-required (owner decision, BL-396), and it is a SHARED prerequisite, not a private one.**

The root cause is BL-347, read directly: `AuditMetaAuditWriter.WriteAsync`
(`Features/Audit/Services/AuditMetaAuditWriter.cs:54-56,72`) hardcodes every call to
`ActorType = AuditActorType.PlatformAdministrator` and `IsPlatformGlobal = true` — it was built for genuinely
platform-admin-triggered meta-audit events and was never meant to receive a tenant user's own action. A tenant
user's report download recorded through it today would read "a platform administrator did this", which is a
wrong record, not a missing one (BL-347's own framing). Separately, the GENERAL auditable-command pipeline
(`AuditBehavior<TRequest,TResponse>.BuildAuditPlan`, `Contracts/Behaviors/AuditBehavior.cs:123-133`) resolves
the actor correctly for a tenant vs. platform caller — but **skips every query by design** ("a query is not
audited by default"), and an export is a `GET`. Neither existing path, as it stands today, can correctly
record a tenant user's export.

BL-347 itself names the two shapes a fix could take: (a) give `AuditMetaAuditWriter` an explicit actor-type
input instead of hardcoding one — the caller resolves it from `ICurrentUserContext` the same way the command
pipeline already does correctly for writes; or (b) build the query-side equivalent of `IAuditableCommand` so
`AuditBehavior`'s currently-query-skipping branch can opt a read/export request in. This pack does not decide
between (a)/(b) either — that choice belongs to whoever picks up BL-347, and picking one is out of S12's own
scope (BL-396's own wording: "dışa aktarmada denetim izi ŞART → BL-347 ile aynı kiracı tarafı denetim yazıcısı
kararına bağlı").

**What this pack DOES decide: S12's export is blocked on the SAME fix BL-346/BL-347 need, and that fix should
be built ONCE, upstream of both.** Reasoning:
- Building a Meetings-only tenant-actor audit writer while MOD-0024's own export still has none would produce
  TWO tenant-side audit gaps solved once and left open once, in the same product, for the same class of
  action — the opposite of "a kiracı tarafı denetim yazıcısı" (singular, as BL-396 itself phrases it).
- The fix is small and general (a parameter or a query-audit path on ALREADY-shared infrastructure,
  `Features/Audit/**`) — it does not belong to either module's own repo scope, and neither MOD-0024's nor
  MOD-0357's Protected Paths currently authorize either pack to edit `Features/Audit/**`.
- **Therefore: the fixed tenant-side audit writer is a shared pre-slice — its own small WP, owned by whoever
  BL-347 gets assigned to, landed BEFORE S12's export endpoint is built — not S12's own private prerequisite
  and not something S12 builds a second, module-local copy of.** S12's non-export screens (list, tiles,
  decisions, action register) do **not** depend on this fix and may be built and shipped independently; only
  `GET /api/v1/meetings/report/export` is gated on it.

### 23.8 7-language localization

Same resx set shape as every other Meetings screen (§11, §16 "7-language l10n"): a new
`Resources/Views/Meetings/Report/MeetingReportIndex.{en,tr,fr,es,zh,ar,ru}.resx` (or, if the report ships as a
tab-free extension of the existing Meetings list rather than its own folder — an implementation-time call, not
a pack-level one — the SAME shared `MeetingsIndex.*.resx` set already in place, per §5 Frontend/Repo Scope).
Either way: one key set, seven files, `Nav.Page.MEETINGS_REPORT` (or the chosen page code) added to
`SharedResource.*.resx` the same way every other nav-visible Meetings page already was (§19 S3/S8/S11's own
implementation notes each record this same step), and the export's column headers stay **English**
(BL-346's own decision, reused verbatim — §23.7).

### 23.9 Acceptance criteria (testable, phase-tagged for when this becomes ready-for-dev)

- [ ] The report's meeting list, attendance rate, and decisions are all derived from a REQUIRED period; no
      unbounded query path exists (verified: the repository method signature has no default/optional period).
- [ ] The report list for a `read`-only holder contains ONLY meetings where they are organizer or attendee;
      a `read-all` holder's contains every tenant meeting in the period — verified by the SAME three-case test
      shape `MeetingTwoUserFlowMongoTests`-style fixtures already use for D3 (organizer sees it, attendee sees
      it, an unrelated third party's report has zero rows for that meeting).
- [ ] The Action Register lists an action against its origin (`bornFromMeeting`/`preparation` link) meeting,
      never a later continuation it was carried into — verified with a fixture that carries one open action
      through two S7 continuations and asserts it appears exactly once, attributed to the FIRST meeting.
- [ ] "Overdue" is computed against the query-time clock, not the filter period's own end — verified the same
      way `MOD-0024-task-closure-and-reporting.md` §12 item 29 pins ageing-anchor behavior (two different
      "now"s for the same data must not agree).
- [ ] Export refuses (`MEETING_REPORT_EXPORT_TOO_LARGE`) above 50 000 rows rather than truncating; each of the
      three `dataset` values produces a file whose columns match that grain only (no blended file).
- [ ] Export is NOT wired until the shared tenant-side audit writer (§23.7) exists; the non-export screens ARE
      independently testable/shippable without it.
- [ ] `verify_datatable_page.py --area Meetings --module Report --reference compact` PASS, if the Action
      Register sub-list is built as its own DataTables-v2 grid (§23.2's own open implementation-time call).
- [ ] RESX parity PASS across all 7 languages; `Nav.Page.{chosen code}` present in all 7
      `SharedResource.*.resx` files (same guard every prior nav-visible Meetings page already passed).
- [ ] `verify_module_id.py --check-id MOD-0357 --name "Management Review & Cadence"` still exits 0 — S12 opens
      no new identity.

### 23.10 Test gate (same shape as §17, scoped to S12)

- Unit: attendance-rate arithmetic, the open/overdue/closed classification, the origin-attribution rule
  (§23.4) against an S7 fixture with two continuations.
- Integration/HTTP: the D3 visibility three-case matrix (§23.9); cross-tenant isolation (404/empty, same as
  §13); permission boundary for whichever of §23.5's options the owner picks; the batched `RecordLink` →
  `TaskItem` read exercising the REAL `IRecordLinkService` (not a double), same posture §17 already commits
  the rest of this pack to.
- Sabotage proof (this repo's own testing discipline — §17 already commits the pack to this): a
  source-scanning guard proving the Action Register query goes through `IRecordLinkService`, never a raw
  `meeting_record_links` collection read, by temporarily bypassing the service and observing red, then green.
- Frontend smoke: filter → report renders → export (once the audit prerequisite lands) round trip; RESX
  parity; nav-guard.
- Build PASS: `Diten.Platform`, `Diten.Web`, gateway (once routed, §23.11).

### 23.11 Gateway / API routing (decision recorded, not executed)

New routes, same pattern as every other MOD-0357 slice (§15): `GET /api/v1/meetings/report`,
`GET /api/v1/meetings/report/export`. Neither exists in `ocelot.json` today and no catch-all covers them —
required pair, authored by integration-agent, **not** here, once this slice is `ready-for-dev`.

### 23.12 Out of scope

- Scheduled/emailed report delivery (BL-346 excluded the same thing for Work Report; same reasoning: no
  scheduling infrastructure exists for either report today).
- Charts/graphics beyond the summary tiles — BL-346's own Faz 5b shipped charts because MOD-0024 already had
  ApexCharts wired into a tenant page; whether S12 gets charts is an implementation-time UI call, not gated by
  anything this pack decides, and is explicitly NOT required by BL-396's own content list.
- A `Nav.Page`-level "report only" role bundle/preset — a permission-grant UX question, not this slice's.
- Rolling the action register up into a cross-module register (MOD-0024's own Task Center, ESBP's Strategic
  Reviews) — §20 already defers "Connecting Enterprise Strategy's 'Strategic Reviews' screens to this engine"
  as a separate, unbuilt integration; S12 does not open that door.
- Retention/archival of report SNAPSHOTS (as opposed to the underlying meetings/minutes, whose retention is
  already §22 D5) — no snapshot concept exists in this slice; the report is always computed live.

### 23.13 Open questions (owner / Quality decision, numbered)

**Decisions recorded 2026-09-15 (owner accepted all CT recommendations):**
1. Permission model: **Option A** — reuse `platform.meetings.read` / `platform.meetings.read-all`; no new key. *(R4: for reading only; the file export waits for `platform.meetings.export`, §24.59.)* Option B stays available as an additive change if a report-only role is ever needed.
2. "Last carried to" column: **yes** — the Action Register shows origin meeting AND the continuation the open action currently sits on (secondary, non-attributing column).
3. Draft-minutes decisions: **no** — only published minutes versions feed the report.
4. Action Register grid: **DataTable v2** (same standard as the work report).
5. Export file retention: CT recommendation "point-in-time, not a controlled copy" — the file carries its generation timestamp and that statement; the export itself is retained as an audit record. **Awaiting Quality confirmation**; implementation follows the recommendation unless Quality answers otherwise.
6. Tenant-side audit writer (BL-347): **built by Infra CT as the shared prerequisite**, consumed by both MOD-0024's work report export and S12's export (WP-PSS-MOD0024-BL347-TENANT-AUDIT-WRITER-01, 2026-09-15).


1. **Permission model (§23.5):** Option A (reuse `read`/`read-all`) or Option B (mint
   `platform.meetings.report.*`)? Recommendation given is A; **owner decides**.
2. **"Last carried to" column (§23.4):** does the Action Register show the current continuation an open
   action's agenda line lives on (a secondary, non-attributing column), or does it stay silent on that and
   show only the origin meeting? **Owner decides** — a UX/scope call, not a data-availability one; the data
   (the newest `agenda`-type `RecordLink` in the chain) is already available either way.
3. **Draft-minutes decisions:** §23.3 excludes a draft's decisions from the report (only published versions
   count). Is that right, or should a QA reader be able to see draft decisions too, clearly marked as
   unpublished? **Owner/Quality decides** — ISO 9001 §9.3.3 expects management-review outputs to be
   *documented*, which a published minutes version already satisfies; a draft is not yet that record.
4. **DataTable v2 for the Action Register (§23.2/§23.9):** built as its own `_DataTable.cshtml` v2 grid
   (paginate/sort/filter via DataTables) or a simpler server-rendered list? **Implementation-time call**,
   flagged here only so the AC checklist item is not silently skipped either way.
5. **Retention of the export file itself** (not the underlying data, already §22 D5): does a downloaded report
   file fall under the same GxP retention discipline as the minutes it summarizes, or is it explicitly
   "point-in-time, not a controlled copy"? **Owner/Quality decides** — GMG-QMS-SOP-0013's own controlled-copy
   language may already answer this; not re-derived here.

**Nothing in §23.1–§23.12 was found to contradict ISO 9001 §9.3.3 (management review inputs/outputs,
including decisions and actions, must be retained as documented information) or GMG-QMS-SOP-0013** — the
slice's own content list (§23.1) is, if anything, a direct implementation of §9.3.3's "documented information"
requirement for the meetings this module already governs; where GMG-QMS-SOP-0013 is silent (draft-decision
visibility, export retention), §23.13 raises the question rather than assuming an answer.

---

## 24. Revision R1 (2026-10-27) — two-level meeting types and the pre-load items (DRAFT)

> **Approval state of this revision: draft. It needs independent review (SOP §20.4) and owner approval before any
> code.** Every slice in §24 (S13 to S37) is **draft / not approved**. No WP may cite one of them, `@orchestrator` may
> not run one of them, and no queue row may be opened for one of them until the owner approves this revision. The
> existing `ready-for-dev` status of S1 to S12 (§19, §23) does not change. There was no approval row for MOD-0357 when R1 was written (see the header notes).
> Each review row in `reviews.tsv` names the SHA it was given (the latest, review 09, `0e730d97…`); every fix round
> changes the SHA, so the version the owner approves needs a review row for that SHA and its own approval row
> (`scripts/pack_approval.py`, CT-APR-01 and CT-APR-02). As stated in the header note, the binding state is the
> approval row, not the word "draft" in this text.

### 24.0 Revision log

| Rev | Date | Change | Author · model · effort | Owner instruction |
|---|---|---|---|---|
| R1 | 2026-10-27 | Draft revision. Adds a header note under "Authority", §24 (slices S13 to S24, model decisions, record codes, record inconsistencies, open questions), §25 Audited Events (required by AUD-001 because R1 adds write commands and changes existing ones) and §26 Teslim dilimleri (CT-APR-02). §1 to §23 are not edited. | `module-pack-author` subagent working for CT · Toplantılar. **Model · effort requested (SOP §17.1 r5): Opus · high.** Used: `claude-opus-5-5`. The effort level is set by the dispatcher and cannot be measured from inside the session. | "paket-rev" (owner, 2026-10-27): draft the revision only. Do not commit, approve or write code. |
| R1 (addition) | 2026-10-27 | Three create-flow additions on top of the CT's commit `53dc6a97f`. **S25** takes agenda at create out of S22 and uses today's `AgendaTemplate`. **S26** adds preparation tasks on the create form, which never block anything. **S27** adds required / optional attendees and an agenda presenter and time box. Also updated: §24.2, §24.3 (R1-D13, R1-D14), §24.4, §24.5, §24.6, §24.7 (order and total), S22 (agenda criteria moved to S25), §24.25 (new questions Q19 to Q22 only; the owner-answers block is unchanged), §24.26, §24.27, §25 and §26 (DL-25 to DL-27). | Same subagent and model as R1. | "ekle-uc" (owner, 2026-10-27), sent through CT · Toplantılar: draft only, this pack file only. |
| R1 fix round 1 (review 01) | 2026-10-27 | Fixes all ten findings of independent review 01 (`docs/records/reviews/MOD-0357/2026-10-27-bd7b82ce.md`, KOŞULLU, 1 ENGEL). The CT accepted every finding. See the disposition table below. Adds slice **S28** (meeting access security for writes, and the meetings side of BL-541), placed **first**. Refines R1-D12. Adds R1-D15. Adds Q23 and Q24. The owner-answers block in §24.25 is unchanged. | Same subagent and model as R1 (requested Opus · high; used `claude-opus-5-5`). | "duzelt" (owner, 2026-10-27), sent through CT · Toplantılar: fix all ten findings; draft only, this pack file only. |
| R1 fix round 2 (review 02) | 2026-10-29 | Fixes all seven findings of independent review 02 (`docs/records/reviews/MOD-0357/2026-10-27-ab321ce2.md`, KOŞULLU, 0 ENGEL). The CT accepted every finding. See the "Review 02 disposition" table below. S28 gains S28-10 (the create replay and the follow-up "not new" refusal) and S28-11 (series), and S28-1, S28-2, S28-4, S28-6 and S28-8 are tightened. S23 gains S23-8. S26 gains S26-10. Q24 is answered ("drop"), and Q23 has one wording everywhere. The owner-answers block in §24.25 is unchanged except for the new Q24 row. | `module-pack-author` subagent working for CT · Toplantılar. **Model · effort requested (SOP §17.1 r5): Opus · high.** Used: `claude-opus-5-5`. The effort level is set by the dispatcher and cannot be measured from inside the session. | "duzelt-2" (owner, 2026-10-27/28), sent through CT · Toplantılar: fix all seven findings, and take the default for Q24 ("drop"); draft only, this pack file only. |
| R1 fix round 3 (review 03) | 2026-10-29 | Fixes all seven findings of independent review 03 (`docs/records/reviews/MOD-0357/2026-10-29-289f88b3.md`, KOŞULLU, 0 ENGEL). The CT accepted every finding. See the "Review 03 disposition" table below. S28-11 gains the unchained fallback (a series whose organizer cannot view the chain source keeps generating). S28-10 gains the general up-front creator rule (400 `MEETING_CREATOR_CANNOT_VIEW`, which replaces S26-10's own code) and the follow-up completion exception. S28-1, S28-2, S28-6, S28-8, the S28 tests and the estimate are tightened. S23-8 gains an HTTP test and its own adoption code. R1-D15, §24.5, §24.7, §24.27, S26-10, §25 and §26 DL-28 follow. One wording change outside §24 to §26: the §16 K11 box (F-19). New open question Q25. The owner-answers block in §24.25 is unchanged. | `module-pack-author` subagent working for CT · Toplantılar. **Model · effort requested (SOP §17.1 r5): Opus · high.** Used: `claude-opus-5-5`. The effort level is set by the dispatcher and cannot be measured from inside the session. | "Evet, düzelt" ("duzelt-3", owner GMG-ERP, K3, 2026-10-29), sent through CT · Toplantılar: fix all seven findings; draft only, this pack file only. |
| R1 fix round 4 (review 04 + Q25) | 2026-10-29 | Fixes all four findings of independent review 04 (`docs/records/reviews/MOD-0357/2026-10-29-6207d58c.md`, KOŞULLU, 0 ENGEL, four DÜŞÜK) and writes in the owner's answer to Q25 ("devam-katilimci", 2026-10-29, work list §6 item 6b). The CT accepted every finding, and also the eight corrections of the CT's interim check of the first draft of this round. See the "Review 04 disposition" table below. S28-10 gains the binding Q25 rule (a follow-up scheduler who is a party of the source but not the new organizer is added as an `Accepted` attendee, through a command-only `PreAcceptedUserId` parameter on `CreateMeetingCommand`) and the completion's lifecycle rule (scheduled meetings only). The creator rule is marked defensive (direct API callers only), and S26-10's form hint is dropped. S28 names the sweep unit test that changes, with two new unit rows. S21-6 lists the four sweep outcomes of §25, and S21 now depends on S28. R1-D12 states the deferral that keeps S28's write changes off path `a` until S21 and S25, and S25-7 tests the deferred field. S28-11 narrows "no case stops a series" to visibility and names the recovery. §24.5, §24.7, §24.10 (S15-10), §24.27, §24.28 (S25-7), §24.29 (S26-10), §24.31 and §25 follow. One wording change outside §24 to §26: the §16 K11 box (F-25). In §24.25 only Q25 changes (the question is marked answered, and the owner-answers block gains a Q25 row). | `module-pack-author` subagent working for CT · Toplantılar. **Model · effort requested (SOP §17.1 r5): Opus · high.** Used: `claude-opus-5-5`. The effort level is set by the dispatcher and cannot be measured from inside the session. | "duzelt-4" (owner, 2026-10-29), sent through CT · Toplantılar: fix all four findings; draft only, this pack file only. Q25: "devam-katilimci" (owner, 2026-10-29). |
| R1 fix round 5 (reviews 05 + 06) | 2026-10-29 | Fixes the four findings of independent review 05 (`docs/records/reviews/MOD-0357/2026-10-29-5383fd43.md`, KOŞULLU, 0 ENGEL, four DÜŞÜK: F-29 to F-32) and the five findings of independent review 06 (`docs/records/reviews/MOD-0357/2026-10-29-5383fd43-codex.md`, Codex, KOŞULLU, 0 ENGEL, five ORTA: F-33 to F-37), and writes in the owner's two decisions for F-34 and F-37. The CT accepted every finding. See the "Review 05 disposition" and "Review 06 disposition" tables below. S23's adoption index becomes a **partial** unique index on a real id (F-33). R1-D5 gains the type stamp: a type made confidential stamps its existing meetings, in one Platform transaction (S15-11, F-34). The follow-up's own idempotency link checks the target (S28-10, F-35). S27 keeps one required organizer row through a reassignment, and `ReassignMeetingOrganizerCommand` moves to path `a` in S27 (S27-8, F-36). A confidential meeting is an HR-confidential record, and its single opens write a central read-audit record, fail-closed (S15-12, §25 read rows, F-37). The follow-up path applies the creator rule to a non-party scheduler (F-29). S25 builds a post-handler audit carrier and measures it (F-30). S28-10 gains the `PreAcceptedUserId` body and reflection tests and a written scan rule (F-31), and S28-8 gains the missing rows (F-32). §24.3 (R1-D5, R1-D12, R1-D14, R1-D15), §24.4, §24.5, §24.7 (estimates and total), §24.10, §24.16 (S21-6), §24.18, §24.27, §24.28, §24.30, §24.31, §25 and §26 follow. In §24.25, the owner-answers block gains two owner-decision rows (F-34, F-37), and new open question Q26 (shared read-audit writer, XMC-001) is added. Nothing outside §24 to §26 changes. | `module-pack-author` subagent working for CT · Toplantılar. **Model · effort requested (SOP §17.1 r5): Opus · high.** Used: `claude-opus-5-5`. The effort level is set by the dispatcher and cannot be measured from inside the session. | "Evet, düzelt" ("duzelt-5", owner, 2026-10-29), sent through CT · Toplantılar, accepting this button text verbatim: "duzelt-5: F-29…F-37 tek turda düzeltilsin; F-34 için tür gizli yapılınca eski toplantılar kalıcı gizli işaretlensin, F-37 için gizli toplantı İK-gizli sayılsın ve tekil açılışı denetlensin." Two owner decisions: (1) F-34, a type made confidential marks its existing meetings confidential for good; (2) F-37, a confidential meeting counts as HR-confidential and its single open is audited. Draft only, this pack file only. |
| R1 fix round 6 (pre-review 1) | 2026-10-29 | Handles the eight findings of pre-review 1 (S-93), F-38 to F-45: six (F-38, F-39, F-40, F-42, F-43 and F-45) are written in, F-41 becomes the open question **Q27** (not decided here), and F-44 is disputed by the CT and not applied. A pre-review is not a formal review and has no `reviews.tsv` row. See the "Pre-review 1 disposition" table below. A write response of a confidential meeting never returns stored content the request did not carry, and the report masks the decision text of confidential meetings (S15-12, F-38). The importer calls the type stamp in its own transaction (S24-6, S24-9, F-39). Rows that touch a confidential meeting carry field names only, and a content value is never written when the carrier is red (S15-7, S25-7, §25, F-40). The stamp also runs when a type stops being confidential, which closes the race with a concurrent create or type change (S15-11, R1-D5, F-43). A create event's `EntityId` comes from an id generated on the command, and S25-7 measures it (F-42). The follow-up dialog does not offer confidential subtypes to a scheduler who is not a party of the source (S15-10, S28-10, F-45). §24.3 (R1-D5, R1-D12), §24.4, §24.5 (creator row), §24.7 (S15 estimate, Q27 dependency, total), §24.10, §24.13 (S18 audit), §24.19, §24.25 (Q27), §24.27, §24.28, §24.30 (S27-7), §24.31 (S28-10, failure paths), §25 and §26 (DL-15, DL-24) follow. Nothing outside §24 to §26 changes. | `module-pack-author` subagent working for CT · Toplantılar. **Model · effort requested (SOP §17.1 r5): Opus · high.** Used: `claude-opus-5-5`. The effort level is set by the dispatcher and cannot be measured from inside the session. | "Önce düzelt (Önerilen)" (owner, 2026-10-29), sent through CT · Toplantılar, with this button text: "Yazar alt ajanı F-38…F-45'i pakete yazar (F-44 hariç; F-41 için size soru getirir), commit edilir, ipucusuz ön inceleme 2 yapılır." Draft only, this pack file only. |
| R1 fix round 7 (pre-review 2) | 2026-10-29 | Handles the eight findings of pre-review 2 (S-93), F-46 to F-53: seven (F-46, F-48, F-49, F-50, F-51, F-52 and F-53) are written in, and F-47 becomes the open question **Q28** (not decided here). Every claim was checked against the code first; none is disputed. A pre-review is not a formal review and has no `reviews.tsv` row. See the "Pre-review 2 disposition" table below. A series of a confidential subtype is visible only to its organizer and attendees, and follows the type's current flag; the sweep is not affected (new S15-13, F-46, CT instruction: protect, not out of scope). `UpdateMeeting` keeps a meeting confidential when it moves it out of a type that made it confidential (S15-2, R1-D5, F-48). S19 adds the two category handlers to S28-2's exception list (S19-10, F-49). The Task Center's review meeting gets the type template and the mandatory lines, and S16 and S18 gain a task-gate row (S25-5, S16-7, S18-5, F-51). Two code claims are corrected (S15-11, S15-12, F-52), and the follow-up dialog sends the localized title it shows (S15-10, F-53). **Outside §24 to §26** (allowed this round because F-50 requires it, as round 4 did for K11): the header note (what `reviews.tsv` holds) and the §16 K11 box (the follow-up path from S15). §24.3 (R1-D5, R1-D6), §24.5, §24.7 (S15 estimate, S19 and S25 dependencies, total), §24.10, §24.11, §24.13, §24.14, §24.22, §24.24, §24.25 (Q27 totals, Q28), §24.28, §24.31 (S28-1, S28-2, S28-11), §25 and §26 (DL-15, DL-16, DL-18, DL-25) follow. | `module-pack-author` subagent working for CT · Toplantılar. **Model · effort requested (SOP §17.1 r5): Opus · high.** Used: `claude-opus-5-5`. The effort level is set by the dispatcher and cannot be measured from inside the session. | "Düzelt, sonra Codex (Önerilen)" (owner, 2026-10-29), sent through CT · Toplantılar, with this button text: "Yazar alt ajanı F-46…F-53'ü pakete yazar (F-47 için size soru getirir), commit edilir, yeni ZIP ve istek üretilir; ön inceleme 3 yapılmaz." Draft only, this pack file only. |
| R1 fix round 8 (review 09) | 2026-10-29 | Fixes the four findings of independent review 09 (`docs/records/reviews/MOD-0357/2026-10-29-0e730d97-codex.md`, Codex, KOŞULLU, 0 ENGEL, four ORTA: F-54 to F-57). Every claim was checked against the code first; none is disputed. See the "Review 09 disposition" table below. A meeting create and a type-changing update write the type's document in one Platform transaction with the meeting, so they serialise with a flag change, and the closing stamp becomes a backstop (S15-11, R1-D5, F-54). A replay is resolved before the command runs, by a new command factory, so its audit record names the real meeting under its own replay event, and a lost race answers 409 (S25-7, S26-4, §25, F-55). The follow-up carries its lines first and writes its link last, the carry skips lines already carried, and a partial unique index on carried lines guards it (S28-10, §24.4, F-56). Attendee add, remove, role change and the reassignment's organizer row move the meeting's `Version` in one transaction, and the attendance check runs inside the publish and correct transactions (S16-8, S27-9, F-57); `AddMeetingAttendeesCommand` therefore moves to path `a` in S16. §24.3 (R1-D5), §24.4, §24.5, §24.7 (S28, S25, S15 and S16 estimates, S16 and S27 dependencies, total 29 to 36), §24.10, §24.11, §24.22 (findings list and four new approval items), §24.27, §24.28, §24.29, §24.30, §24.31, §25 and §26 (DL-15, DL-16, DL-25, DL-27, DL-28) follow. **Outside §24 to §26:** the header note (`reviews.tsv` now holds review rows 01 to 06 and 09). Two stale texts are fixed: the §24 band no longer says that review 01's SHA needs "its own review row" (each review row names its SHA; the latest is review 09's), and the duplicated "If Q27 is answered B, one more slice…" sentence in §24.7 is now stated once, with the current total (32 to 40). | `module-pack-author` subagent working for CT · Toplantılar. **Model · effort requested (SOP §17.1 r5): Opus · high.** Used: `claude-opus-5-5`. The effort level is set by the dispatcher and cannot be measured from inside the session. | "Kaydet ve düzelt (Önerilen)" (owner, 2026-10-29), sent through CT · Toplantılar, with this button text: "Özeti doğrulanmış metin bulgu dosyası olarak commit edilir …, onay satırı eklenir; yazar alt ajanı F-54…F-57'yi pakete yazar, commit edilir. Push/PR yok." Draft only, this pack file only. |
| R1 fix round 9 (pre-review 3) | 2026-10-29 | Handles the seven findings of pre-review 3 (S-93), F-58 to F-64, at SHA `8f6d3937…`. Every claim was checked against the code first; none is disputed (F-60's second half is answered by measurement, not by a new mechanism). A pre-review is not a formal review and has no `reviews.tsv` row. See the "Pre-review 3 disposition" table below. The round takes the smallest fix for each finding and adds no new mechanism. The handler gets no fallback for a command built without the factory; the 19 hand-built test constructions are rewritten through it, three of them named because they would go red otherwise, and the §16 K11 box states the double-click answer (S25-7, F-58). The follow-up re-sequences before it writes its link, with two cut rows (S25-8, S28-10, F-59). The type write guard gains a rule that every attempt starts from its own reads and two race rows in which the first attempt loses and the rerun stores the current flag (S15-11, F-60). The attendee add and the role change name their meeting in the audit record (§25, S16-8, F-61). `MeetingWriteToken` joins the reflection test and the claim gets a cross-tenant row (§24.4, S15-11, S28-10, F-62). A transactional MongoDB in every environment is a measured prerequisite before S15 and S16 (§24.26 (c), F-63). The two-completions answer is one 200 and one 409 everywhere (F-64). The S15 files list names the executor, its interface and the fault probe by path. **Outside §24 to §26** (allowed because F-58 requires it, as rounds 4 and 7 did for K11): the §16 K11 box. §24.4, §24.7 (S15 and S16 dependencies; estimates and total unchanged, 29 to 36), §24.10, §24.11, §24.22 (findings list; no new approval item), §24.26, §24.27, §24.28, §24.31, §25 and §26 (DL-15, DL-16, DL-25) follow. | `module-pack-author` subagent working for CT · Toplantılar. **Model · effort requested (SOP §17.1 r5): Opus · high.** Used: `claude-opus-5-5`. The effort level is set by the dispatcher and cannot be measured from inside the session. | "Düzelt, sonra Codex (Önerilen)" (owner, 2026-10-29), sent through CT · Toplantılar, with this button text: "Yazar alt ajanı F-58…F-64'ü pakete yazar, commit edilir, yeni ZIP ve istek üretilir, ön inceleme 4 yapılmaz." Draft only, this pack file only. |
| R2 (addendum merge) | 2026-12-25 | Scope for 10 January 2027: new slices **S29 to S37** (§24.32 to §24.40) with their order, hours and cut order (§24.7), shared rules and the invitation result rule (§24.6), DL-29 to DL-37 (§26), and §24.41 to §24.45. **Changed earlier rules:** R1-D11 (one new key from S30), R1-D12 (S35 deferral), R1-D15 (managing is narrower than writing), the §24.6 permissions table, the §24.7 order (S29 to S37 run directly after S28; S13 and later move nine places down), §24.1 (hand entry of four to six types), §24.2 (Google Meet link), one §24.30 line (`.ics` `RSVP` before S35), §25 (`UpdateMeetingCommand` row and one note), §2, §5, §6, §13, §14 and §16 (K4, K5, K9, governance box). One moved test path in §24.25 is corrected. No other text of S13 to S28 changes. S15 and S16 are not in the 10 January release. Source: the addendum (§24.41). | Subagent working for CT · Toplantılar. Model: `claude-sonnet-5-6`. The effort level is set by the dispatcher and cannot be measured from inside the session. | Instruction of CT · Toplantılar: work addendum version 5 into this pack after S28 closed. The owner decisions behind the content are in §24.41. No owner approval of this text exists. |
| R3 (addendum B1 merge) | 2026-12-28 | First part of addendum B (B1 v0.12): new slices **S52, S38, S53, S39, S43, S50** and part 1 of the shared agenda row (§24.46 to §24.53) with their shared rules (§24.6), order and hours (§24.7), decisions (§24.41), permissions (§24.42), open measurements (§24.44), changed sentences (§24.54), the visibility evidence test (§24.55) and delivery slices DL-38, DL-39, DL-43, DL-50, DL-52, DL-53 (§26). Sentences changed in place: §3, §5, §8, §9, §13, §16, §24.7, §24.23, §24.24, §24.25, §24.28, §24.31, §24.36, §24.43 (listed in §24.54 and in the changed-rows table of §24.7; reconciling notes also in §23.2, §24.3, §24.6, §24.26, §24.44, §25 and §26, §24.54.8). The B1 text is in Turkish; its section references were renumbered, one condition changed (the 7-language texts, §24.44), and the reconciling notes are listed in §24.54.8. | CT · Toplantılar, under the rules of `module-pack-author`; merged by script. Used: `claude-opus-5-6`. | Relayed by CT · 4Modul (28 December 2026): work B1 v0.12 into a draft of the pack, no other change, no approval row. |
| R4 (drawing decisions) | 2026-12-31 | New: S51 (§24.56, DL-51), S37 P1 to P5 (§24.57), screen changes (§24.58), S53 P2 closes the file export and the permitted export becomes S53 P3 (§24.59); the first version is limited to the list, create, edit, detail and minutes screens, and the type, series and report rules move to the second version (§24.60). Changed in place: §23.13/1, §24.7, §24.39, §24.40, §24.42, §24.46.2, §24.48, §24.49, §26. | CT · Toplantılar; merged by script from the reviewed work texts. Used: `claude-opus-5-6`. | Relayed by CT · 4Modul (30 and 31 December 2026): the drawings are accepted for now, the pack is split and the first version covers the list, create, edit, details and minutes screens (§24.60). Draft only; no approval row. |
| R4.1 (file export closed first) | 2026-12-31 | Only S53 P2 (§24.59) moves from the second version into its own small step that waits for no other slice. Changed: §24.7 (its order sentence), §24.48 (the first-version limit sentence), §24.49 (S53-12 and the P1 files sentence), §24.59, §24.60 (rule a, IS-6, IS-20), DL-38 and DL-53 (§26). No other rule changes. | CT · Toplantılar. Used: `claude-opus-5-6`. | Asked by CT · 4Modul (31 December 2026) after the second approver's condition. Draft only; no approval row. |
| R2 fix round 1 (review of `dfa344a1…`) | 2026-12-25 | F-68 to F-82 of `docs/records/reviews/MOD-0357/2026-12-25-dfa344a1.md`, each checked against the code at `cd77542f7` first; none is disputed. A sweep of S29 to S37 for the same classes added more: the wording of `meetingAlreadyExists` and `followUpAttendeesCarried`, the sentence of a failed read on the detail and minutes screens, the confirmation of a warning in the follow-up dialog, and S36's stated limit for a publish or correct without a transaction. New rules 11 and 12 (§24.6), one new reason code (`MEETING_WRITE_NOT_CONFIRMED`) and one new key, four reworded texts, new acceptance lines in S31, S33, S35 and S36. In S28 (§24.31) and §24.25 only "before S34" notes are added; §24.23 item 4 gets a closing note. | Subagent working for CT · Toplantılar. Model: `claude-sonnet-5-6`. The effort level is set by the dispatcher and cannot be measured from inside the session. | Instruction of CT · Toplantılar after the review. No owner approval of this text exists. |
| R2 fix round 2 (review of `b9ebe137…`) | 2026-12-25 | F-83 to F-89 of `docs/records/reviews/MOD-0357/2026-12-25-b9ebe137.md`: measured rows S35-1 (extended), S35-11 and S35-12; one note in S15-11; the executor's failures that stay 500 (§13, §24.38); one sentence per failed read on the three pages (§24.34, §24.39); S36's known limit with its two conditions; the reviewer's hour estimate (§24.7). No new code, key or text. | Subagent working for CT · Toplantılar. Model: `claude-sonnet-5-6`. The effort level is set by the dispatcher and cannot be measured from inside the session. | Instruction of CT · Toplantılar after the review. No owner approval of this text exists. |

**Review 01 disposition** (findings at SHA `bd7b82ce…`; all accepted by the CT, none disputed):

| Finding | Severity | What changed | Where |
|---|---|---|---|
| F-1 | ENGEL | New slice **S28**, first in the order. Every write handler on an existing meeting applies the same visibility rule as reads (`CanView`) through one helper and answers 404 to a caller who cannot view the meeting. This is stated as a hole for **all** meetings today, not only confidential ones. A follow-up needs a viewable source. The confidentiality-inheritance rule is bound here and built in S15 (S15-10). S15 now depends on S28, and its matrix covers writes. | §24.31 (S28); §24.10 (S15-3, S15-10, depends); §24.7; §26 DL-28 |
| F-2 | ORTA | `GenerateDueMeetingSeriesCommand` moves to path `a` in S21. `ScheduleFollowUpMeetingCommand` moves to path `a` in S25, because S25 changes how its agenda is ordered. S25 now names `MeetingFollowUpCommandHandlers.cs` and fixes the `SortOrder` collision: carried lines first, then mandatory, then template. S18-2 refers to that order. R1-D12 now states that an **access-check-only** change (S28) does not trigger the move. | §24.3 R1-D12; §24.16 (S21); §24.28 (S25-5, S25-8); §24.13 (S18-2); §25 |
| F-3 | ORTA | Q13 and S25 now name the shared mirror `services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit/CentralAuditPlatformValues.cs` and its drift test `CentralAuditDispatcherTests.cs:155` (`The_platform_enum_mirror_matches_AuditEnums_cs`). Editing the shared library is outside the module and needs separate owner approval (XMC-001, AGENTS §4) before S25 starts. | §24.25 Q23; §24.28 (S25 files, S25-7); §24.6 |
| F-4 | ORTA | The meetings side of BL-541 is closed inside S28. Report and export mask the title, assignee and due date of tasks the reader may not read, through `ITaskReadAccessPolicy.ReadableTaskIdsAsync`, an existing MOD-0024 service already used by Meetings. `MeetingRelatedRecordResolver` drops meetings the reader cannot view. No `Features/Tasks/**` edit. | §24.31 (S28-6, S28-7); §24.2 H; §24.24 |
| F-5 | DÜŞÜK | The hidden dependencies are now explicit: S15 → S25 and S28; S19 → S15; S27 → S18. Q13 says "the first slice that writes a meeting audit row" (S25 in the §24.7 order). | §24.7; slice "Depends on" lines; §24.25 Q13 note |
| F-6 | DÜŞÜK | `WorkAggregation/Calendar/GetMyWorkCalendarHandler.cs` is added to the S15-9 allow list. S15-6 now also covers the attendee-removed and organizer-changed mails. | §24.10 |
| F-7 | DÜŞÜK | The main-type unique index is **partial** (non-deleted rows only), with a test that creates, deletes, re-creates and deletes again. Today's subtype index has the same defect; this is recorded as a follow-up and a DL-1 candidate. | §24.4; §24.5; §24.14 (S19-1, S19-9); §24.24; §26 DL-1 |
| F-8 | DÜŞÜK | §26 now has one evidence level per row. DL-1 is E4, and a correction that crosses a module seam needs its own WP row at E5. DL-13 and DL-14 are E3. DL-16, 17 and 18 add persistence `L3` (quality-record minutes; SOP §23.1 on `origin/main`). | §26 |
| F-9 | DÜŞÜK | S26 retries: the preparation lines are sent on **every** create call, including a retry that finds the meeting already written (`isNew = false`). Each line uses the `ResolveForTaskBridge` key, so nothing is created twice and an interrupted first call is completed. | §24.29 (S26-2, S26-4) |
| F-10 | DÜŞÜK | All seven stale texts are fixed: (1) the Q19–Q22 header and S27-3; (2) S18-5 and S21-2 (owner answers Q6 and Q8); (3) Q7 now refers to S25-5; (4) S13-6 now says S25; (5) 6a is committed in `53dc6a97f`; (6) the header and band no longer claim approvals that do not exist, and they state that the binding state is the approval row; (7) the §24.6 MOD-0024 consumption list now includes the bridge command and `ITaskReadAccessPolicy`, and §24.2 now separates S26's reminder template from the deferred agenda-in-mail change. | header note; §24 band; §24.1; §24.2; §24.6; §24.8; §24.13; §24.16; §24.25; §24.27; §24.30 |

**Review 02 disposition** (findings at SHA `ab321ce2…`; all accepted by the CT, none disputed; owner "duzelt-2"):

| Finding | Severity | What changed | Where |
|---|---|---|---|
| F-11 | ORTA | **S28-10.** The create path's replay branch (`isNew = false`; the key is organizer, type, start, end and title, with no caller, `MeetingIdempotencyKeyResolver.cs:9-22`) returns the existing meeting only to a caller who passes `CanView` on it. Any other caller gets one fixed 409 `MEETING_CREATE_CONFLICT` body that carries no id and no field, and nothing is written. A replay to a viewer answers 200, and a new row answers 201. `ScheduleFollowUpMeetingHandler` refuses every meeting that was not newly written, with the same 409 body, before it writes a link or a carried line. Both cases are in the S28-8 matrix with sabotage proofs. S25-6, S26-2 and S26-4 now rely on this rule. | §24.31 (S28-10, S28-8, tests); §24.28 (S25-6); §24.29 (S26-2, S26-4); §24.5; §25 |
| F-12 | ORTA | **S28-6.** The report's "current meeting" title (`titleById` is built from all meetings, `MeetingReportQueryHandlers.cs:63, 122-133`) is shown only when `CanView` passes for the reader. Otherwise it becomes the placeholder code `MEETING_NOT_ACCESSIBLE` and the id is not rendered as a link. The section has a test and a sabotage proof. S15-4 refers to it. | §24.31 (S28-6, tests); §24.10 (S15-4) |
| F-13 | ORTA | **S28-11.** The sweep no longer bypasses the check. Its system-origin marker now names an acting identity, the **series organizer**, and `CanView` is applied with that identity (organizer or attendee only, no `read-all`). `UpdateMeetingSeriesHandler` (`MeetingSeriesCommandHandlers.cs:167-181`) keeps its key. The rule S28 applies is that nothing a series edit writes is trusted for access to a meeting. `CreatedFromMeetingId` is server-only: it is a command parameter that is never on an HTTP request model, and adoption applies `CanView` (S23-8). The S28-1 exception text and the S28-2 field list (now including `CreatedFromMeetingId` and `FollowUpOfMeetingId`) are updated, and the single-file marker guard is kept (S28-4). | §24.3 R1-D15; §24.31 (S28-1, S28-2, S28-4, S28-11); §24.18 (S23-8, depends); §24.27; §25 |
| F-14 | DÜŞÜK | **S28-1.** The access check runs immediately after the load and before any other check (409 state, the attendee-revealing 400). A refused caller gets **that handler's own** not-found body, and a test measures it byte for byte for each handler. The `RespondToInvitation` exception is justified, and its attendee lookup moves ahead of its 409. `CreateMeeting`'s `FollowUpOfMeetingId` check uses `CanView` (S28-10). The S28-2 scan is **class level**, and the matrix gains rows for cancelled and completed meetings. | §24.31 (S28-1, S28-2, S28-8, S28-10, tests); §25 |
| F-15 | DÜŞÜK | **S28-6.** In the export, both masked values (`TASK_NOT_ACCESSIBLE` and `MEETING_NOT_ACCESSIBLE`) are written as localized text in 7 languages, through one new `Services/MeetingReportExportPlaceholders.cs` that follows the `MeetingReportExportDisclaimer.cs:21-30` locale pattern. There is a test for each locale and a sabotage proof. | §24.31 (files, S28-6, tests, L10n) |
| F-16 | DÜŞÜK | The §24.7 cells now name S28 for S16, S17, S26 and S27 (and S23, from F-13), and the slice "Depends on" lines match. **S26-10:** when the creator could not view the meeting about to be created, a request with preparation lines is refused up front (400 `MEETING_PREPARATION_CREATOR_CANNOT_VIEW`) before anything is written. | §24.7; §24.11; §24.12; §24.18; §24.29 (S26-10, failure paths, depends); §24.30; §24.5 |
| F-17 | DÜŞÜK | Q24 is answered "drop" (owner, "duzelt-2") in the owner-answers block, and no text calls it open any more. Q23 has one wording everywhere it appears: "S25 does not start until Q23 is answered; yes → the shared mirror gets `["Meetings"] = 18` (written by this CT after the owner's explicit XMC-001 answer, reviewed by the library owner, per card S-90 §7c); no → `PlatformConfiguration` is used and Q13 is reopened." | §24.25 (Q13 note, Q23, Q24, answers table); §24.6; §24.7; §24.22; §24.24; §24.28 (files, S25-7, depends); §24.31 (S28-7); §25 |

**Review 03 disposition** (findings at SHA `289f88b3…`; all accepted by the CT, none disputed; owner "Evet, düzelt" = "duzelt-3"):

| Finding | Severity | What changed | Where |
|---|---|---|---|
| F-18 | ORTA | **S28-11, binding rule: the unchained fallback.** The sweep checks the chain source with the series organizer (marker). When the organizer cannot view it, the occurrence is still created, as a plain unchained meeting through the first-instance `CreateMeetingCommand` (`FollowUpOfMeetingId` null, no follow-up link, no carried line, no task link), `LastGeneratedMeetingId` moves to it, and a `meetings.series.chain_broken` warning is logged. A failed fallback create only misses that occurrence, so no case stops a series for good. The matrix has an attack row and a legitimate hand-over row (handler level, real Mongo), with sabotage proofs (round 2's "failed" rule turns the hand-over row red; a fallback that chains turns the attack row red). R1-D15 states the rule; §25 adds the outcome `created-unchained`. | §24.3 R1-D15; §24.31 (measured, files, S28-4, S28-8, S28-11, failure paths, tests); §25 |
| F-19 | DÜŞÜK | **Chosen: the general up-front rule**, not acceptance of the 409. `CreateMeetingHandler` refuses a creator who would not be able to view the meeting they ask for with 400 `MEETING_CREATOR_CANNOT_VIEW` before anything is written. This is S26-10's rule made general, and S26-10's own code is dropped. Why: without it, an assistant's own retry gets 409 for a meeting their call wrote, and the form sends them to a page they cannot open; with it, the refusal is clear and comes first, and a creator's retry answers 200. Not applied on the follow-up path (the dialog sends no attendees), which is guarded by a source-scan test and raised as Q25. The K11 box (§16) is narrowed to "a caller who can view the meeting". Tests: the creator-rule row (400, nothing written; with the creator as attendee 201, then 200 on retry). | §16 K11; §24.31 (S28-10, S28-8, files, tests); §24.29 (S26-10, failure paths, tests, depends); §24.5; §24.25 Q25; §25 |
| F-20 | DÜŞÜK | S28-1 and S28-8 name the two tests that change, `MeetingInvitationTests.cs:119-120` and `MeetingTwoUserFlowMongoTests.cs:119-120`, and their new expected code (404 `MEETING_NOT_FOUND`), and the Meetings page message change (`errorMeetingNotFound`). The "201 retry test" sentence is corrected: no such test exists, and the 201 assertions on first calls stay. The hand-built handler constructions that change are named (14 files, about 40 constructions). S28 is re-estimated at 3 prompts; §24.7 and the total are updated (25 to 30, now the exact sum of the cells). | §24.31 (measured, files, S28-1, S28-8, S28-10, estimate); §24.7 |
| F-21 | DÜŞÜK | **S28-6.** When `CanView` fails for the current meeting, `CurrentMeetingId` is null (the field becomes `Guid?`) in the response and in the export, next to the placeholder title. The test checks the CSV cell and the JSON value; sabotage "keep the id" turns it red. | §24.31 (files, S28-6, tests) |
| F-22 | DÜŞÜK | (a) `MeetingCommandHandlers.cs` holds seven handler classes and the static `MeetingEligibility`. (b) S28-1 lists every handler by class name, and the exception list is exactly five classes: `RespondToInvitationHandler`, `UpdateMeetingSeriesHandler`, `DeleteMeetingSeriesHandler`, `UpdateMeetingTypeHandler`, `DeleteMeetingTypeHandler`, each with its reason. (c) The S28-2 scan uses reflection for scope and the Roslyn syntax tree per class for the call, so a call in another class of the same file does not count (new test-only package `Microsoft.CodeAnalysis.CSharp`). (d) The series rows of S28-8 run at handler level with real Mongo, not over HTTP (DL-28 says so too). (e) R1-D15 no longer says "everyone gets 404"; the review-meeting replay sentence and the `form.js` sentence are corrected. | §24.3 R1-D15; §24.31 (measured, S28-1, S28-2, S28-8, S28-10); §26 DL-28 |
| F-23 | DÜŞÜK | **S23-8.** An HTTP test posts extra body fields (`createdFromMeetingId` and other names) to the series create endpoint and asserts that nothing is adopted; sabotage binds the field. A refused adoption is normally impossible after S28-10's up-front rule; the remaining concurrent case reports its own code `MEETING_SERIES_ADOPTION_REFUSED`, never `MEETING_NOT_FOUND`. | §24.18 (S23-8, tests); §24.5 |
| F-24 | DÜŞÜK | **S28-10, follow-up.** A caller who can view the existing meeting gets the narrow completion when its `FollowUpOfMeetingId` is the source and the follow-up link is missing (the link and the open lines are written idempotently, 200), 200 with nothing written when the link exists, and 409 `MEETING_FOLLOW_UP_CONFLICT` with only that meeting's id otherwise. The fixed body stays only for a caller who cannot view it. Behaviour change written down: the sweep no longer chains onto a manually created meeting with the same five values; that occurrence fails, and the next one chains again. | §24.31 (S28-10, S28-8, failure paths, tests); §24.5; §25 |

**Review 04 disposition** (findings at SHA `6207d58c…`; all accepted by the CT, none disputed; owner "duzelt-4"; and the owner's Q25 answer "devam-katilimci"):

| Finding | Severity | What changed | Where |
|---|---|---|---|
| F-25 | DÜŞÜK | The creator rule (400 `MEETING_CREATOR_CANNOT_VIEW`) is marked **defensive**. The create form always sends `organizerUserId: null` (`form.js:174`; `Views/Meetings/_Form.cshtml` has no organizer field), so the organizer is the caller (`MeetingCommandHandlers.cs:115`), and the Task Center's review meeting also names the caller as organizer (`MeetingTaskBridgeCommandHandlers.cs:457-468`). Only a direct API caller who names another organizer reaches the rule. The behaviour-change sentence now says "direct API caller". S26-10's form hint is dropped, so there is no dead text in 7 languages. The reason-code bridge text stays, because the bridge guard requires every `MeetingReasonCodes` value. The K11 box says the rule is defensive. The review 03 F-19 row above is kept as history, and this row replaces its "assistant … form" reasoning. | §16 K11; §24.5; §24.29 (S26-10, failure paths); §24.31 (S28-10, S28-8, failure paths) |
| F-26 | DÜŞÜK | The follow-up completion runs only on a **scheduled** meeting. A cancelled or completed follow-up of the source that has no link gets the existing lifecycle 409 (`MEETING_CANCELLED` / `MEETING_COMPLETED`, `UpdateMeetingHandler.CheckEditable`, the answer every agenda write gives), and nothing is written. There are matrix rows for both cases and a sabotage proof. | §24.5; §24.31 (S28-10, S28-8, failure paths, tests); §25 |
| F-27 | DÜŞÜK | `GenerateDueMeetingSeriesHandlerTests.cs` is named among the tests that change (the hand-built constructor at `:47`; the chain test at `:71-88` seeds its source). There are two new unit rows: when the source is visible, `ScheduleFollowUpMeetingCommand` is sent; when it is not, `CreateMeetingCommand` is sent and the pointer moves on. S28 stays at 3 prompts. | §24.31 (files, S28-8, tests, estimate); §24.7 |
| F-28 | DÜŞÜK | (a) S21-6 lists the four outcomes of §25 (created, created-unchained, skipped, failed). (b) R1-D12 states why S28's three write changes (the unchained fallback, the follow-up completion and the scheduler attendee) do not move their commands in S28: no event exists in S28, S21 and S25 move the commands, and none of the changes writes a new kind of data. The S28 audit paragraph and §25 follow. (c) S28-11 now says that no **visibility** rule stops a series. An organizer who is no longer an active tenant user still fails every occurrence, as today (`MeetingCommandHandlers.cs:116-121`), and the recovery is to change the organizer, to an active tenant user, through `UpdateMeetingSeries`. The review 03 F-18 row above ("so no case stops a series for good") is kept as history and is superseded by this row. Because S21-6 now tests `created-unchained`, S21 depends on S28 (no cycle: S28 depends on nothing). | §24.3 R1-D12; §24.7; §24.16 (S21-6, depends); §24.28 (S25-7); §24.31 (S28-11, audit); §25 |
| Q25 | owner answer | **S28-10, binding:** when the scheduler of a follow-up is a **party of the source** (its organizer, or a user with an attendee row on it) and not the new meeting's organizer, `ScheduleFollowUpMeetingHandler` adds the scheduler to the attendees of the create it sends, as **`Accepted`** through a command-only `PreAcceptedUserId` parameter on `CreateMeetingCommand` (never on the HTTP request model). `Accepted` is the CT's default, because the owner said "added as attendee" without a response status: a `Pending` row would put an invite card for their own follow-up on the scheduler's Task Center (`MeetingWorkItemProvider.cs:61, 78-82, 123-127, 161`), count it as pending in their work calendar (`GetMyWorkCalendarHandler.cs:132, 138`) and leave it out of time planning (`MeetingGatewayAdapter.cs:27-28`), which is why the organizer's own row is `Accepted` (`MeetingCommandHandlers.cs:157-167`). A `read-all` holder or platform operator who is not a party is **not** added, so the report's invited count (`MeetingReportQueryHandlers.cs:73-77`) and S16's mandatory attendance are not skewed. User calls only, never the sweep. `CreateMeetingHandler`'s eligibility filter and its new-meeting-only rule apply unchanged. The scheduler gets no invite mail and no `.ics` ATTENDEE line (actor exclusion). A confidential follow-up keeps the scheduler (S15-10). `RequireCreatorCanView: false` stays. Tests and sabotage proofs are added, and S25-7 tests the deferred event field. | §24.25 (Q25, answers table); §24.31 (files, S28-10, S28-8, tests, audit); §24.10 (S15-10); §24.28 (S25-7); §24.3 R1-D12; §24.27; §25 |

**Review 05 disposition** (findings at SHA `5383fd43…`; all accepted by the CT, none disputed; owner "duzelt-5"):

| Finding | Severity | What changed | Where |
|---|---|---|---|
| F-29 | DÜŞÜK | **The narrow fix.** On the follow-up path, `ScheduleFollowUpMeetingHandler` passes `RequireCreatorCanView: true` when the caller is **not a party** of the source (a `read-all` holder or platform operator), and `false` for a party and under the system-origin marker. For a non-confidential new meeting the creator rule then passes through `read-all`, as today; when the new meeting would be confidential (from S15, a confidential subtype chosen in the request), `read-all` does not count, so such a caller who is neither the requested organizer nor a requested eligible attendee gets 400 `MEETING_CREATOR_CANNOT_VIEW` before anything is written. The sentences that said a `read-all` scheduler "can always open" the new meeting are corrected. Rows: a handler-level row in S28-8 (the parameter value per caller kind) and an HTTP row in S15 (the 400), each with a sabotage. | §24.5; §24.10 (S15-10, tests); §24.31 (S28-10, S28-8, failure paths, tests) |
| F-30 | DÜŞÜK | **Chosen: a post-handler result carrier, measured in S25-7.** `AuditBehavior` builds its plan before the handler (`AuditBehavior.cs:47, 143`) but reads the request's metadata dictionaries only when it builds the append, after the handler (`:74-80`, `:179-180`, `MergeMetadata` at `:268-290`). S25 adds one Meetings type, `MeetingAuditFacts`, which a command hands to `GetAuditMetadata()` and its handler fills. S25-7 measures, through the real `AuditBehavior`, that a field the handler set is in the stored record; if it is not, the slice stops and reports, and §25 says what then leaves the events. The same carrier holds the other handler facts §25 lists (the new `MeetingId`, the carried line count, `created-unchained`, a stored before-value, the stamp count of F-34), so no row needs a hidden read. R1-D12's deferral now names the carrier. Dropping the fields was rejected: it would also drop `created-unchained` (S21-6, review 04 F-28 a), which is what makes the deferral of the fallback meaningful. | §24.3 R1-D12; §24.16 (S21-6); §24.28 (files, S25-7, tests); §25 |
| F-31 | DÜŞÜK | **S28-10.** Two tests and a written scan rule: (a) an HTTP test sends an extra `preAcceptedUserId` naming an invited user to `POST /` and to `POST /{id}/follow-up`, and that user's row stays `Pending`; (b) a reflection test asserts that no HTTP request model of the module has a member named `PreAcceptedUserId` (case-insensitive). The source scan is a Roslyn syntax scan whose counted forms are written down; sabotage: add the member to `CreateMeetingRequest` and pass it through. | §24.31 (S28-10, tests) |
| F-32 | DÜŞÜK | **S28-8, four rows with sabotages.** (a) The organizer branch of the party rule: a source organizer without an attendee row schedules a follow-up naming another organizer and is added `Accepted`. (b) A non-party who lists themself in `attendeeUserIds` gets a `Pending` row; **accepted as stated** (the same answer a creator who lists themself gets on `POST /` today; no screen sends it). (c) "Link exists" answers 200 for a cancelled and a completed follow-up, and a cancelled meeting that is not a follow-up of the source gets `MEETING_FOLLOW_UP_CONFLICT`, not a lifecycle code. (d) A party outside the eligibility filter gets no row, and the follow-up is still created. | §24.31 (S28-8, tests) |

**Review 06 disposition** (findings at SHA `5383fd43…`, Codex; all accepted by the CT, none disputed; owner "duzelt-5" with two decisions):

| Finding | Severity | What changed | Where |
|---|---|---|---|
| F-33 | ORTA | The adoption index is a **partial** unique index `(TenantId, CreatedFromMeetingId)` whose filter matches only a real id, `{ CreatedFromMeetingId: { $type: "binData" } }`. Platform writes a `Guid` as BSON binary (`GuidRepresentation.Standard`, `PlatformBsonSerializers.cs:29`; `DependencyInjection.cs:291`) and a null `Guid?` as BSON null (only the ignore-extra-elements convention is registered, `PlatformBsonConventions.cs:46-49`), so a sparse index or a `$exists: true` filter would still index the nulls (the same Mongo rule the `RecordLink.IdempotencyKey` comment records, `PlatformSchemaManifest.Meetings.cs:33-37`). Real-Mongo test with two legacy and two new unadopted series in one tenant, a double adoption that fails, and a sabotage. | §24.4; §24.18 (files, S23-4, tests); §26 DL-23 |
| F-34 | ORTA | **Owner decision (duzelt-5): the type stamp.** When `UpdateMeetingType` turns `IsConfidential` from false to true, the same call sets `Meeting.IsConfidential = true` on every meeting of that type (every lifecycle state, soft-deleted rows included) and bumps each row's `Version`, in **one Platform transaction** with the type update (`IPlatformTransactionExecutor`, the BL-533 path `PublishMinutesHandler` uses), so no half state can exist. Turning the type off later exposes none of them. The audit row carries the stamp count through S25's carrier. Matrix test false → true → false, a stale-edit row and a sabotage. The S28-1 exception reason for `UpdateMeetingTypeHandler` is corrected (it now writes meeting rows, and why `CanView` still does not apply). | §24.3 R1-D5; §24.4; §24.10 (files, S15-11, failure paths, tests, estimate); §24.25 (owner-decision row); §24.31 (S28-1); §25 |
| F-35 | ORTA | **S28-10.** The follow-up's own idempotency link (`MeetingFollowUpCommandHandlers.cs:68-77`) loads its **target** through `MeetingWriteAccess` before it reads the target's agenda. A caller who cannot view the target gets the fixed 409 `MEETING_CREATE_CONFLICT` body, the answer the follow-up path already gives when its create replay lands on a meeting the caller cannot view, so the caller cannot tell which replay path answered. HTTP test (source still visible, target access removed) and a sabotage. | §24.3 R1-D15; §24.5; §24.31 (S28-1, S28-10, S28-8, failure paths, tests) |
| F-36 | ORTA | **S27-8.** `ReassignMeetingOrganizerHandler` makes sure the new organizer has exactly one attendee row, required and `Accepted`, creating it when they were not an attendee, in one Platform transaction with the organizer change. The previous organizer's row stays an ordinary required attendee row. `ReassignMeetingOrganizerCommand` therefore moves to path `a` in S27 (R1-D12), and its ledger line L128 is removed there. Tests for an optional attendee, a non-attendee and the attendance-mandatory publish, with a sabotage. | §24.3 R1-D14; §24.30 (files, S27-7, S27-8, failure paths, tests, estimate); §24.7; §25; §26 DL-27 |
| F-37 | ORTA | **Owner decision (duzelt-5): a confidential meeting counts as an HR-confidential record** (AUD-001 §7, third class). Every single open of its content (`GET /{id}`, `GET /{id}/minutes`, `GET /{id}/tasks`; there is no single-meeting export or print in the code) writes a central read-audit record before the content is returned, and refuses with 503 `MEETING_CONFIDENTIAL_READ_NOT_RECORDED` when it cannot (fail-closed, the `IDataExportAuditWriter` posture). The shared writer is another owner's area, so its shape is recommended in new question **Q26** (XMC-001), with a module-local fallback. Read rows in §25, a real audit-record test and a sabotage. | §24.10 (files, S15-12, failure paths, tests, L10n, depends, estimate); §24.25 (Q26, owner-decision row); §24.7; §25; §26 DL-15 |

**Pre-review 1 disposition** (pre-review 1 (S-93) F-38 to F-45, at SHA `f561c04e…`; not a formal review and not in
`reviews.tsv`; owner "Önce düzelt (Önerilen)"; every claim was checked against the code before it was written in):

| Finding | Severity | What changed | Where |
|---|---|---|---|
| F-38 | ORTA | **Accepted, all three paths measured.** (a) `PublishMinutesRequest` carries only `ExpectedVersion` (`MeetingModels.cs:409`), and `PublishMinutesHandler` returns the stored draft (`MinutesCommandHandlers.cs:245-307`). (b) The report screen puts the decision text `d.Text` of published minutes into its rows (`MeetingReportQueryHandlers.cs:93-97`). (c) The create replay returns the existing meeting's description and location (`MeetingCommandHandlers.cs:151-152, 194-203`). **Chosen: exclusion by withholding, not a read record.** On a confidential meeting, the three minutes write responses and the create replay carry `ContentWithheld = true` and no stored content the request did not carry, and the report and export show the placeholder `MEETING_CONFIDENTIAL_CONTENT` in place of the decision text. Why: the screens do not use these bodies (the minutes editor reloads after save, publish and correct, `minutes-editor.js:294-300, 307-313, 339-346`; the create form reads only `data.id`, `form.js:194`), so the content is opened only through the audited `GET` calls; a fail-closed record on a write response would answer 503 after the write committed; and a record per confidential meeting on every report load would fail the whole report when one record fails. The "Not covered" reasoning of S15-12 is corrected. Each path has a test on the real outbox (no read record from that call, no content in the body) and a sabotage. **Needs owner approval with this revision.** | §24.10 (files, S15-12, tests, L10n) |
| F-39 | ORTA | **Accepted.** S24-6 lets a file change an existing subtype's `isConfidential`, and the stamp was bound only to `UpdateMeetingTypeHandler` (`MeetingTypeCommandHandlers.cs:57-93`). **Chosen: the importer calls the same stamp in its S24-9 transaction**, for every subtype whose flag changes (in either direction, F-43), not a refusal: the catalogue is the bulk path for the HR one-to-one flag. One shared stamp method serves both handlers. Test: three imports false → true → false, and a sabotage. The §25 import row carries the stamp count. | §24.3 R1-D5; §24.4; §24.10 (S15-11); §24.19 (files, S24-6, S24-9, tests); §25 |
| F-40 | ORTA | **Accepted.** On every §25 row that touches a meeting whose effective flag is true, changed content fields are written **by name only**; no value of `Title`, `Description`, `Location` or agenda `Text` is written, before or after. A content value reaches a record only through the carrier, filled by a handler that read the effective flag as false; a command never puts one in its own metadata. So when the S25-7 carrier measurement is red, no content value is written for any meeting. Real-record tests and sabotages in S15 (meeting rows), S18 and S27 (agenda rows). | §24.10 (S15-7, tests); §24.28 (S25-7); §25 (header, rows 3807-3815 at `f561c04e`) |
| F-41 | ORTA | **Not decided here (CT instruction).** New open question **Q27**: the K2 class of writes on a confidential meeting, with three options and a recommendation. S15 does not start until Q27 is answered. The §25 K2 note no longer asserts an answer. | §24.25 (Q27); §24.7; §24.10 (depends); §25 (notes) |
| F-42 | DÜŞÜK | **Accepted.** `AuditRequestMetadata.EntityId` is a `Guid?` fixed when the plan is built (`AuditRequestMetadata.cs:9`; `AuditBehavior.cs:47, 143, 168-187`), so the carrier cannot fill it. A command that creates a record carries a server-only id generated when the command is built (`NewMeetingId` on `CreateMeetingCommand` and `ScheduleFollowUpMeetingCommand`, which passes its own to the create), and the handler writes the new row with it. The sweep is one command over up to 200 series (`GenerateDueMeetingSeriesHandler.cs:30, 48, 59`), so its record is a batch record with `EntityId` null, as Platform's bulk commands write today; each occurrence has its own create record. S25-7 measures `EntityId` too. | §24.28 (S25-7, tests); §24.31 (S28-10 reflection test); §25 (header, rows) |
| F-43 | DÜŞÜK | **Accepted, with a different fix than the two named.** A re-read of the type before the insert leaves a window, and under MongoDB snapshot isolation the stamp's `UpdateMany` does not see an insert that commits after its transaction started, so no create-side check alone closes it. **Chosen: the closing stamp.** The same `UpdateMany` also runs when a type's flag goes true → false, before the flag is lowered, in the same transaction. While the type is confidential, a meeting written `false` by the race is still hidden by the effective flag (R1-D5), and the lowering write is the only way the type can stop protecting it. This also covers `UpdateMeeting` moving a meeting into a type that was just made confidential. Race test with a forced interleaving and a sabotage. | §24.3 R1-D5; §24.4; §24.10 (S15-11, tests); §25 |
| F-44 | DÜŞÜK | **Disputed by the CT, not applied:** the test exists at `services/Diten.Building.Blocks/Diten.BuildingBlocks.CentralAudit.Tests/CentralAuditDispatcherTests.cs:155` (`The_platform_enum_mirror_matches_AuditEnums_cs`); the pre-reviewer's ZIP lacked the test file. The author checked the line at `a846b746a`: the method is at line 155, with `[Fact]` at line 154. | — |
| F-45 | DÜŞÜK | **Accepted.** From S15, a `read-all` scheduler who is not a party of the source can reach 400 `MEETING_CREATOR_CANNOT_VIEW` from the follow-up dialog, which lists every type (`follow-up-dialog.js:55-59`) and has no attendee field (`:91-93`). **Chosen:** the detail response gains a server-computed `CallerIsParty`, and the dialog does not offer confidential subtypes when it is false; the code's message no longer says only "add yourself as an attendee". The S28-10 sentence "No screen can trigger it today" is corrected. JS test and a sabotage. | §24.10 (files, S15-10, tests, L10n); §24.31 (S28-10) |

**Pre-review 2 disposition** (pre-review 2 (S-93) F-46 to F-53, at SHA `2270abba…`; not a formal review and not in
`reviews.tsv`; owner "Düzelt, sonra Codex (Önerilen)"; every claim was checked against the code before it was written
in, and none is disputed):

| Finding | Severity | What changed | Where |
|---|---|---|---|
| F-46 | ORTA | **Accepted; protected, not recorded as out of scope (CT instruction).** Measured: the four series endpoints need only `series-manage` (`MeetingSeriesController.cs:35-67`), the list returns organizer and attendee ids and `LastGeneratedMeetingId`, and the single read adds names (`MeetingQueryHandlers.cs:409-464`; `MeetingModels.cs:504-526`). **New S15-13:** a series is confidential while its subtype's current flag is true, and then only its organizer and the users in its attendee list see it in the list, open it, update it or delete it; a `series-manage` holder who is neither gets the handler's own 404 `MEETING_SERIES_NOT_FOUND` or no list row, and nothing is written. **Chosen: the type's current flag, no series stamp:** it is the effective-flag rule of R1-D5 for a record that holds no meeting content; the meetings keep their own stamped flag. Stated consequence (owner approval, §24.22): after a type is lowered, its series are visible again. **The sweep is unaffected:** it reads `ListActiveAsync` (`GenerateDueMeetingSeriesHandler.cs:53`), not the four handlers, and acts as the series organizer, a party; the predicate never goes into the repository. Create stays open (an HR administrator may set up a plan for two other people). No read record for a series open (it holds no meeting content). HTTP matrix, type rows, a sweep row and two sabotages. | §24.3 R1-D5; §24.5; §24.7 (S15 estimate); §24.10 (what the user gets, files, S15-13, failure paths, tests, L10n, estimate); §24.22; §24.31 (S28-1, S28-11); §25 (series rows); §26 DL-15 |
| F-47 | DÜŞÜK | **Not decided here (CT instruction).** AUD-001 §3 read at `audit-trail-standard.md:95-117`: row 10 allows before/after values **or** changed field names (`:110`), and "adı yazılır, değeri değil" (`:112-114`) covers what a record must not carry. S15-7 no longer quotes that sentence as a general rule, and says that the form on a non-confidential meeting waits on new open question **Q28** (values / names only everywhere / names only for `Description`; recommended: the third). S15-7's test asserts the answer's form field by field. The §25 header did not cite §3 (measured), but its value sentence now names Q28; the `UpdateMeetingCommand` row lists `Title`, which it had left out. S25 does not start until Q28 is answered. | §24.7 (S25); §24.10 (S15-7, tests); §24.25 (Q28); §24.28 (depends); §25 (header, `UpdateMeetingCommand` row) |
| F-48 | DÜŞÜK | **Accepted.** `UpdateMeetingHandler` reads only the new type and writes only `MeetingTypeId` (`MeetingCommandHandlers.cs:250, 263-268`). S15-2 and R1-D5 now say: the new value is the stored flag OR the **old** type's current flag OR the new type's flag. Moved-out race row (a meeting stored `false` by the F-43 race, moved to a non-confidential type, stays `true` and hidden) and a sabotage. | §24.3 R1-D5; §24.10 (S15-2, S15-11, tests); §26 DL-15 |
| F-49 | DÜŞÜK | **Accepted; the category classes are listed, the scope is not narrowed.** Narrowing the scope to meeting-id names would drop `UpdateMeetingHandler` and `CancelMeetingHandler`, whose commands carry the meeting id as `Id` (`MeetingCommands.cs:9, 12`). S28-2's guard refuses a list entry for a class that does not exist (step 3), so S28 keeps exactly five, and **S19-10** adds `UpdateMeetingCategoryHandler` and `DeleteMeetingCategoryHandler` with their reason, a test and a sabotage. S19 now names S28 as a dependency (no cycle: S28 depends on nothing). | §24.7 (S19); §24.14 (S19-10, depends); §24.31 (S28-1, S28-2) |
| F-50 | DÜŞÜK | **Accepted, all three.** (a) The §16 K11 box now says the creator rule also guards the follow-up path from S15 (a `read-all` non-party with a confidential subtype; from a screen only a type made confidential while the dialog was open). (b) The header note says `reviews.tsv` holds review rows 01 to 06 (01 to 05 Claude subagents, 06 Codex) and never a pre-review (measured: `execution/approvals/reviews.tsv:140-145`). (c) §24.22 lists F-1 to F-53 (F-44 disputed), the open questions Q17, Q23, Q26, Q27 and Q28, and one approval item per behaviour change no owner answer covers: F-38's withheld content, the round-6 closing stamp, the series rule, the review-meeting agenda and the follow-up title. (a) and (b) are outside §24 to §26, changed because the finding requires it. | header note; §16 K11; §24.22 |
| F-51 | DÜŞÜK | **Accepted.** `ScheduleReviewMeetingForTaskHandler` builds its `CreateMeetingRequest` with no agenda (`MeetingTaskBridgeCommandHandlers.cs:457-468`), and the template is applied today only by the create form (`form.js:198, 417-457`). **S25-5:** the review meeting gets the type template (R1-D6; a Q7-like behaviour change, owner approval in §24.22), with an HTTP row and a sabotage; **S18-2:** it gets the mandatory lines; **S16-7** and **S18-5:** the gate rows (publish refused → `IReviewMeetingGateReader` stays `false`; complete → `true`), with sabotages; `ReviewMeetingGateReader.cs` is not changed. The §25 row no longer says "unchanged": the handler's own write is unchanged, the meeting it creates is not. DL-16, DL-18 and DL-25 move to E5 (the rows cross MOD-0024's task gate or write gate, SOP §23.1). | §24.3 R1-D6; §24.11 (S16-7, tests); §24.13 (S18-2, S18-5, tests); §24.28 (S25-5, tests, evidence); §24.22; §25; §26 DL-16, DL-18, DL-25 |
| F-52 | DÜŞÜK | **Accepted, both.** (a) The replay passes an empty agenda list (`MeetingCommandHandlers.cs:202`); S15-12 now says the replay returns the stored description, location and attendees, and that the agenda list stays empty. (b) Minutes publish and correct read the meeting again inside their transaction and write it under that version (`MinutesCommandHandlers.cs:325, 341-349`), so they neither write the old value nor get 409 from the stamp; the writers of the old document are `UpdateMeetingHandler`, `CancelMeetingHandler`, `ReassignMeetingOrganizerHandler` and `RemoveMeetingAttendeeHandler` (`MeetingCommandHandlers.cs:270, 344, 410, 559`). S15-11's reason is rewritten, and the stale-edit test has one row per handler plus a publish row. | §24.10 (S15-11, S15-12, failure paths, tests) |
| F-53 | DÜŞÜK | **Accepted.** The placeholder is "{source title} ({localized suffix})" (`follow-up-dialog.js:40`), an empty field sends `title: null` (`:80`), and the server saves the fixed Turkish "(devam)" (`MeetingFollowUpCommandHandlers.cs:79`). **Chosen:** for a confidential source the dialog shows "{subtype name} ({localized suffix})", and for every source it sends the placeholder text when the field is empty, so the saved title is the one shown, in 7 languages through the existing `FollowUpTitleSuffix`. The server fallback, now reached only by a direct API call, stays " (devam)" as a **recorded known deviation** (Platform has no localizer; §24.24). JS test and a sabotage. | §24.10 (files, S15-10, tests, L10n); §24.22; §24.24 |

**Review 09 disposition** (findings at SHA `0e730d97…`, Codex, formal review recorded in `reviews.tsv`; owner "Kaydet ve
düzelt (Önerilen)"; every claim was checked against the code before it was written in, and none is disputed):

| Finding | Severity | What changed | Where |
|---|---|---|---|
| F-54 | ORTA | **Accepted, measured.** `CreateMeetingHandler` reads the type at `MeetingCommandHandlers.cs:108` and inserts outside any transaction at `:136-151` (`FindOrCreateAsync`, `MeetingRepositories.cs:158-178`); the closing stamp's `UpdateMany` reads its transaction's snapshot and the insert writes no document the lowering writes, so an insert committed after that snapshot was neither stamped nor conflicting. **Chosen: the type write guard.** The create, and an update that changes the type, run one Platform transaction that first sets the type's new server-only `MeetingWriteToken` (`$set`, no `Version` change), reads the flag in the session and writes the meeting; every flag change already writes the type's document in its transaction. Two transactions that write the same document cannot both commit over the same state (immediate write conflict, code 112 / `TransientTransactionError`, `PlatformTransactionExecutor.cs:109-114`), so the loser reruns from a fresh read; after three conflicts it answers the existing 503 with nothing written. The old type of an update is covered by the meeting document itself. The closing stamp stays as a backstop for rows outside the guard, and its reasoning is rewritten; its test seeds the row. The pre-review 1 F-43 row above ("Chosen: the closing stamp") is kept as history and superseded by this row. Four race rows (a) to (d) use a pausing type-repository wrapper and the existing `IPlatformTransactionFaultProbe.BeforeCommitAsync`, including the reviewer's order, with two sabotages. Needs owner approval (§24.22). | §24.3 R1-D5; §24.4; §24.5; §24.7; §24.10 (files, S15-2, S15-11, failure paths, tests, estimate); §24.22; §24.27; §25; §26 DL-15 |
| F-55 | ORTA | **Accepted, measured.** `AuditBehavior` fixes `EntityId` and `Operation` in the plan before the handler (`AuditBehavior.cs:47, 143`) and writes them unchanged (`:69-80, 168-180`; `AuditRequestMetadata.cs:9`), so a replay was recorded `Succeeded` as the creation of an id no meeting has. **Chosen: resolve the replay before the command runs**, without changing the shared behaviour: a new `MeetingCommandFactory` builds every `CreateMeetingCommand` and `ScheduleFollowUpMeetingCommand` (six constructions in four files today) and sets the server-only `ReplayOfMeetingId` (and, for a follow-up, `ReplayKind`: own link or create key). The plan then names the real meeting under `meetings.meeting.create-replayed` or `meetings.meeting.follow-up-replayed` (`Operation = Execute`, `Result` through the carrier), and a new follow-up or create keeps `NewMeetingId`. A handler that finds another state than the resolved one answers 409 `MEETING_CONCURRENCY_CONFLICT`, recorded `Failed`. S26's preparation lines on a replay go to the resolved meeting, with a test and a sabotage. A source scan keeps the constructions in the factory, and S28-10's parameter scans count the factory apart. Six measurement rows through the real `AuditBehavior` and four sabotages. The 409 on a lost race needs owner approval (§24.22). Changing `AuditBehavior` to take a post-handler `EntityId` was not chosen: it is a shared Platform behaviour outside the module (XMC-001). | §24.5; §24.7; §24.28 (files, S25-7, tests, estimate); §24.29 (S26-4); §24.22; §24.27; §25 (header, two rows); §26 DL-25 |
| F-56 | ORTA | **Accepted, measured.** The handler writes its follow-up link at `MeetingFollowUpCommandHandlers.cs:115-120` before it carries at `:122`, and a call that finds the link returns at `:68-77` without reaching the carry loop (`:230-248`); agenda lines have no unique key (`PlatformSchemaManifest.Meetings.cs:109-121`). **Chosen: carry first, link last; the link is the completion marker.** A cut-off carry leaves no link, so the retry reaches S28-10's completion and finishes it; the early return stays and never re-runs the carry (it would carry tasks opened since). The carry skips tasks already carried, and a partial unique index on `(TenantId, MeetingId, RecordLinkId)` for carried, non-deleted lines guards it; a duplicate line answers 409 and writes no link. The index is added only after a read-only duplicate count of zero. Rows: carry cut off in the middle (fault on the second insert; the skip is reached), two completions at once; sabotages that now reach the skip, the order and the index. A follow-up written before S28 with an incomplete carry is not repaired (stated). The order the completion had since review 03 F-24 (link first, then the lines) is superseded by this row. | §24.4; §24.5; §24.7; §24.31 (files, S28-8, S28-10, failure paths, sabotage, estimate); §24.22; §24.27; §25; §26 DL-28 |
| F-57 | ORTA | **Accepted, measured.** `AddMeetingAttendeesHandler` writes only attendee rows (`MeetingCommandHandlers.cs:453-495`); the remove bumps the meeting and deletes in two writes (`:559-565`); the publish re-reads the meeting in its transaction and writes it only on the move to `Completed` (`MinutesCommandHandlers.cs:286-295, 325-349`). **Chosen: one shared version on the meeting document.** The add, the remove, S27's role change and the reassignment's organizer row read the meeting in a Platform transaction, check its lifecycle there and write it (`Version` + 1) with the rows; the S16 check runs inside the publish and correct transactions on the rows read there. A change committed after the publish's snapshot makes the publish's meeting write conflict, and the rerun refuses with 409; a change after the publish finds the meeting completed (409). A correction runs on a completed meeting, which every attendee writer refuses inside its transaction. `AddMeetingAttendeesCommand` now writes the meeting, so it moves to path `a` in S16 (R1-D12), and S16 depends on S25. Race rows for add, remove, add-after, role change and reassignment, and the S16-7 task-gate row, with sabotages. Needs owner approval (§24.22). | §24.5; §24.7; §24.11 (files, S16-7, S16-8, failure paths, tests, audit, depends, estimate); §24.30 (files, S27-7, S27-9, failure paths, tests, depends); §24.22; §24.27; §25; §26 DL-16, DL-27 |

**Pre-review 3 disposition** (pre-review 3 (S-93) F-58 to F-64, at SHA `8f6d3937…`; not a formal review and not in
`reviews.tsv`; owner "Düzelt, sonra Codex (Önerilen)"; every claim was checked against the code before it was written
in, and none is disputed):

| Finding | Severity | What changed | Where |
|---|---|---|---|
| F-58 | ORTA | **Accepted, measured.** `MeetingCommandHandlerTests.cs:68-83` sends two hand-built creates and expects the same id; `MeetingFollowUpCommandHandlerTests.cs:242-261` expects the handler to derive the " (devam)" title, the type and the organizer; 19 hand-built constructions in four test files (text search). **Chosen: rewrite the tests through the factory, no fallback in the handler.** The CT's hint (a fallback) was weighed and not taken: it would keep a production path only test commands reach (the factory scan allows no other construction under `src`), so the old tests would measure a path production never takes; that path would record a replay as the creation of `NewMeetingId` (the F-55 defect); it needs a second marker and a second copy of the follow-up derivation; and it would not fix the K11 wording, because the double click comes over HTTP through the factory. The three tests that would go red are named (two change their assertions, one only how it builds the command), the others only change how they build the command, and the §16 K11 box states the double-click answer. | §16 K11; §24.22; §24.28 (S25-7, tests, estimate) |
| F-59 | ORTA | **Accepted, measured.** The early return at `MeetingFollowUpCommandHandlers.cs:68-77` never reaches anything after it, so a re-sequencing written after the link would never run again. **Order: carry, re-sequence, link.** Two cut rows (a fault on the re-sequencing's first write; a fault on the link write) with three sabotages: link before re-sequencing, no re-sequencing on a completion, no link when nothing was carried. | §24.28 (S25-8, tests); §24.31 (S28-10); §26 DL-25 |
| F-60 | ORTA | **Accepted; the snapshot part is answered by measurement.** Rows (a) to (d) do pause only after the claim and read. New rule: every attempt sets `IsConfidential` from its own in-session reads. New rows (e) (create) and (f) (type-changing update): the first claim conflicts with an in-flight raise, the wrapper lets the raise commit, the rerun stores `true`; sabotages: the flag from the pre-transaction read (`MeetingCommandHandlers.cs:108, 250`), and, for (f), the replace before the claim. Measured, so no `ReadVersionSnapshot` is added for the meeting: the update body's replace is its last write, a failed replace puts the version back itself (`ReadVersionWrites.cs:89-98`), and the executor never reruns a body that has returned (`PlatformTransactionExecutor.cs:70-91`). The snapshot at the old S15-11 text belongs to the flag change's body, not to the update; row (f) proves the update keeps its read version through a rerun (200, not 409). | §24.10 (S15-11 items and race rows, tests, estimate); §24.7; §26 DL-15 |
| F-61 | DÜŞÜK | **Accepted.** `AddMeetingAttendeesCommand(Guid MeetingId, …)` (`MeetingCommands.cs:19-21`) knows its meeting when the plan is built; AUD-001 §3 row 5 is `EntityType` + `EntityId` (`audit-trail-standard.md:105`), and the cited precedent `BulkDeleteDocumentAccessPolicyCommand` deletes many objects. The §25 header limits batch records to commands over several objects; the attendee add, and for the same reason the S27 role change, name the meeting. | §25 (header, two rows); §24.11 (S16-8 audit, tests) |
| F-62 | DÜŞÜK | **Accepted.** No guard named the token. S28-10's reflection test gains `MeetingWriteToken` over every `Request` and `Dto` type (sabotage: add it to `MeetingTypeDto`); the claim returns only a bool, so no caller holds the value to log; a repository-level cross-tenant claim row with a sabotage; S15's tenant-isolation sentence names the claim. | §24.4; §24.10 (S15-11, tests, tenant isolation); §24.31 (S28-10) |
| F-63 | DÜŞÜK | **Accepted.** Only S24-9 had a transaction item in §24.27. New §24.26 (c): every environment's Platform MongoDB accepts transactions, measured by the CT (`hello` with `setName`, one minutes publish answering 200) before S15 or S16 starts (S27 depends on S16); S15 and S16 name it as a dependency. Measured in code only: the Platform test suites start their own replica set (`DisposableMongoReplicaSet.cs`). | §24.7; §24.10; §24.11; §24.22; §24.26; §24.27; §26 DL-16 |
| F-64 | DÜŞÜK | **Accepted.** Both completions read the same source rows and order them the same way (`MeetingFollowUpCommandHandlers.cs:177-204`), so both try the same first missing task: exactly one 409 and one 200. §24.22 and the S28-8 row now say only that. | §24.22; §24.31 (S28-8) |

### 24.1 Sources of the decisions (read; cited as path@commit)

| Source | What it decides for R1 |
|---|---|
| `docs/roadmap/plans/post-closure-program-2026-10-12.md@826150ef4` §5.1, §5.2, §5.5, §5.6 | The manager's catalogue (23 main types, 46 subtypes, per-subtype default fields), the measured gaps (three type flags that "do nothing today"), and the create-form complaint (no agenda or repeat on create; `form.js` applies the agenda after creation). |
| same file §5.7 (**binding**, manager and owner, 2026-10-12 evening) | "Ana tür + alt tür". One default recurrence. Parent rule is None / previous meeting in the series / user selects. Attendance mandatory means no publish until every invitee is marked present, absent or excused. "Owner / Due date / Action items" are not agenda lines. Invitations are by position. The **five software items before the list loads**: confidentiality, mandatory attendance, per-agenda-item note and outcome, honest display of the flags, mandatory agenda items. No 32 new action task types. |
| Owner decision, 2026-12-25 (§24.41, decision 4) | **Hand entry for 10 January 2027.** Four to six meeting types, one of them "Genel toplantı" ("General meeting"), are typed in by hand before go-live. This is not the catalogue load (S24), so it does not wait for the five software items; the catalogue load still does. |
| `docs/roadmap/plans/meetings-mod0357-work-list-2026-10-27.md@2904f4029` (Kısa liste A4 and A7, the "Toplantı türleri" block, §5 Dalga 3/4/5) | Slice content and estimates; A7 (page help and tour before use). The **§6 item 6a** (expected manager document; meeting type is RCS-001 İKİSİ DE with prefix `MTY`; no code field until BL-565) is **not in `2904f4029`**. It was committed later, in `53dc6a97f`. |
| `docs/records/decisions/2026-09/ADR-003-meetings-are-mod-0357-now-and-live-in-platform.md@826150ef4` | Identity, hosting in `Diten.Platform`, `meeting_*` collections, `platform.meetings.*`, no `TaskItem` field, e-signature deferred. |
| `.antigravity/rules/record-coding-standard.md@826150ef4` (RCS-001 §2, §3, §5.3, §5.5, §5.12, §6) | Record-code classes, prefix uniqueness, group prefix, and the rule that no module may keep its own counter. |
| `.antigravity/rules/page-help-and-keyboard.md@826150ef4` (UXH-001 §2, §5, §6) | Help keys, the ledger that only shrinks, "Toplantı" as one of the five tour flows, and `data-tour` targets. |
| `docs/roadmap/backlog/page-help-ledger.md@826150ef4` lines 134 to 140 | The seven meeting pages that have no help text today. |
| Code @826150ef4 (`2904f4029` is a docs-only commit on top of it) | `Domain/Entities/Meetings/*.cs`, `Domain/Enums/Meetings/MeetingEnums.cs`, `Application/Features/Meetings/**`, `Infrastructure/Services/MeetingInviteMailer.cs`, `Infrastructure/Persistence/Schema/PlatformSchemaManifest.Meetings.cs`, `frontend/Diten.Web/Controllers/MeetingsController.cs`, `wwwroot/assets/js/Meetings/**`, `wwwroot/assets/js/shared/diten-tour-catalog.js`, `tests/architecture/audit-ledger/Diten.Platform.md`, `gateway/Diten.ApiGateway/ocelot.json`. |
| DCP-002 preflight, run 2026-10-27 | `verify_module_id.py . --check-id MOD-0357 --name "Management Review & Cadence"` → `OK MOD-0357: proven against Blueprint/registry.` R1 opens no new identity. |

### 24.2 Scope of R1

**In scope (one revision, slices S13 to S28):**

- **A. Two-level meeting type.** A new tenant-scoped **main type** (`MeetingCategory`, collection
  `meeting_categories`). Today's `MeetingType` row becomes the **subtype** and gets a reference to its main type, plus
  new default fields. `Daily` is added to the series frequency. The type screen is grouped by main type, and so is the
  type picker on the create form.
- **B. Create-form auto-fill.** Choosing a subtype fills title, type, place, end time, description, participants,
  the follow-up-of field and the agenda. The agenda is written **at create time** (`CreateMeetingRequest` gains
  agenda items); since "ekle-uc" this part is its own early slice, S25. A "Repeat" option creates the meeting through the existing path and then a series that takes that
  meeting as its first instance. This adds no third creation path (§19 S11).
- **C. The manager's five pre-load items:** confidential meeting type, mandatory attendance, per-agenda-item note
  and outcome, honest display of the flags, and mandatory agenda items for quality-record types.
- **D. A one-off catalogue importer** for main types and subtypes. It is idempotent, has a dry-run preview and is
  audited.
- **E. Record codes (RCS-001).** These are recorded and deferred. No slice builds them (§24.20).
- **F. Page help** for the seven meeting pages, and the Meetings tour.
- **G. Create-flow additions (owner "ekle-uc", 2026-10-27):**
  - **Agenda at create, early (S25).** It uses today's `MeetingType.AgendaTemplate`, so it does not wait for the
    type model. The invitation then goes out with the agenda already saved.
  - **Preparation tasks on the create form (S26).** Ordinary MOD-0024 tasks raised through the existing
    meeting→task bridge, a "Preparation: x / y done" line on the detail page, and a reminder to the organizer.
    They **never block** the meeting (R1-D13).
  - **Required / optional attendees, agenda presenter and time box (S27).**
- **H. Meeting access security (S28, from review 01 F-1 and F-4; first in the order).**
  - **Write handlers get the read rule.** Every write handler on an existing meeting applies the same visibility rule
    reads use (`CanView`) and answers 404 to a caller who cannot view the meeting. Today **no** write handler checks
    it. This is a hole for every meeting, not only confidential ones.
  - **BL-541, meetings side, is closed.** Report and export mask task details the reader may not read, and the task
    side's related-record row for a meeting the reader cannot view is dropped.

**Out of scope of R1 (named so that no slice takes them in):**

- A review meeting that covers several tasks, and a per-task outcome gate. These touch MOD-0024's gate
  (`ReviewMeetingDecisionGate`, `Features/Tasks/**`), which is plan §5.5 item 2 and work list Dalga 6.
- Task↔meeting links on the calendars (Dalga 7).
- Availability warnings and "the person's time" (Dalga 8). §24.11 only records the binding "busy only" rule for
  confidential meetings.
- Minutes PDF and distributing the minutes by e-mail (Dalga 9.1, 9.2).
- Attachments and the pre-read pack (Dalga 9.5).
- Binding the minutes to e-signature (MOD-0022, Dalga 9.6).
- Google Meet, Google Calendar and Teams integration (Dalga 10.1, 10.2). A link pasted into Location already reaches
  the `.ics` `LOCATION` line (`MeetingIcsBuilder.cs`).
  A fixed "Open Google Meet" link on the create and edit form and a clickable allow-listed address on the detail page
  (S32) are not an integration: nothing is requested from a provider and nothing is generated.
- External attendees and room booking.
- Loading the task-type catalogue (MOD-0024 data, Dalga 2). R1 never writes task-type data.
- **The meeting catalogue data itself.** It is prepared separately and is not part of any slice. S24 builds the tool
  only.
- The visible record-code field and the meeting-instance identity number (§24.20).
- Agenda text inside the invite e-mail body or the `.ics` `DESCRIPTION`. This would **change the existing** invite,
  change and cancel templates in the shared seed (`Infrastructure/Persistence/Configurations/NotificationTemplateSeed.cs`)
  for every meeting mail, so it goes to follow-up §24.24. S26 differs: it **adds** one new template key there for its
  own reminder and changes no existing template.
- The task side of BL-541 (what the Task Center shows about meetings beyond the related-record row), and any change to
  `Features/Tasks/**`. S28 closes the meetings side only, through existing MOD-0024 services.

### 24.3 Model decisions proposed by R1 (each needs owner approval with the revision)

| # | Decision | Reason |
|---|---|---|
| R1-D1 | **Main type = `MeetingCategory`** (new entity, `TenantScopedEntity`, collection `meeting_categories`, soft delete). **Subtype = today's `MeetingType`** (same entity, same collection `meeting_types`, same ids). UI terms: en "Main type" / "Subtype", tr "Ana tür" / "Alt tür" (all 7 languages in resx). | §5.7 "Model: ana tür + alt tür" and §5.6 "Alt tür = bugünkü `MeetingType` satırı". Keeping the subtype as the existing entity means no id changes for any existing `Meeting.MeetingTypeId`, `MeetingSeries.MeetingTypeId` or report filter. |
| R1-D2 | **Migration and backfill: none.** `MeetingType.MeetingCategoryId` is stored as nullable. Existing rows keep `null` and are **never rewritten or deleted at deploy**. Wherever a row with `null` is listed (type screen, type picker, report filter), it appears under an **"Unassigned"** group (localized, sorted last). From R1 on, every create and every update of a subtype **requires** a main type. An admin assigns one to a legacy row by editing it, or in bulk through the importer (S24-5). Existing meetings of an unassigned subtype keep working unchanged. | Two alternatives were rejected. (a) A seeded "General" main type with a backfill invents tenant data and writes to every existing row, and a wrong group would then look intentional. (b) Refusing to create meetings with unassigned subtypes would break the module for every tenant on the day of deploy. "Unassigned" is honest, it is visible, and it disappears on its own once the catalogue is loaded. |
| R1-D3 | **Subtype names stay tenant-unique.** The existing unique index `ux_meeting_types_tenant_name` `(TenantId, Name, IsDeleted)` (`PlatformSchemaManifest.Meetings.cs`) is **not changed**, so the same subtype name cannot exist under two main types. | No index migration is needed. Picker, report and export show the subtype name alone without ambiguity. The importer reports a name clash as a conflict and never moves a row (S24-5). |
| R1-D4 | The catalogue **does not store start or end times**. It stores a default duration. End = Start + default duration. | §5.6 "Ekranda doldurma" and the work list "Toplantı türleri" block. |
| R1-D5 | **Confidentiality ratchet.** A meeting copies `IsConfidential` from its subtype when it is created. The **effective** value is `Meeting.IsConfidential OR (current subtype).IsConfidential`. No R1 command ever lowers `Meeting.IsConfidential`: when the type changes on update, the new value is the old **effective** value (the stored flag OR the old type's current flag) OR the new type's flag (pre-review 2 F-48), so a meeting that is confidential only through its type stays confidential when it is moved out of that type. **Series (pre-review 2 F-46):** a meeting series stores no flag; it is confidential while its subtype's current flag is true, and then only its organizer and attendees see it (S15-13). **Type stamp (owner decision "duzelt-5", review 06 F-34):** when `UpdateMeetingType` turns a type's `IsConfidential` from false to true, the same call sets `Meeting.IsConfidential = true` on every existing meeting of that type, in one Platform transaction with the type update (S15-11). **Type write guard (review 09 F-54):** every write that stores a meeting under a type (the create, and an update that changes the type) first writes that type's document (the server-only `MeetingType.MeetingWriteToken`), in one Platform transaction with the meeting write, and reads the type's flag inside that transaction; a flag change writes the same document, so the two cannot interleave (S15-11). **Closing stamp (pre-review 1 F-43; a backstop since review 09 F-54):** the same stamp also runs when the flag goes from true to false, before the flag is lowered, in the same transaction. **Importer (pre-review 1 F-39):** the catalogue importer calls the same stamp, in its own transaction, for every subtype whose flag it changes (S24-9). | Switching a type to confidential protects that type's past meetings at once, through the effective value and, permanently, through the stamp. Switching it off later does not expose them, because their stored value is already true. Without the stamp, a meeting created under a non-confidential type would be hidden only while the type stays confidential (review 06 F-34). A create or a type change that read the type just before it was made confidential could write `false` after the stamp ran (F-43). The closing stamp did not close that window: under MongoDB snapshot isolation its `UpdateMany` does not see an insert that commits after its transaction's snapshot, and the insert wrote no document the closing stamp writes, so nothing conflicted (review 09 F-54). Since F-54 the meeting write and the flag change both write the type's document, so one of them gets a write conflict and runs again from a fresh read, and no guarded path can store `false` under a confidential type. The closing stamp and the effective old value (F-48) stay as cheap backstops for a row stored `false` by a path outside the guard (a data repair); in normal operation they change no row. |
| R1-D6 | **Agenda at create.** `CreateMeetingRequest.AgendaItems`: `null` means the server applies the subtype's agenda template; `[]` means no template lines; a list means exactly those lines. Mandatory lines (S18) are always added by the server. | The UI sends the edited list. Callers without a UI (series sweep, follow-up) send `null` and get the standard agenda (Q7). So does the Task Center's review meeting, whose request carries no agenda (`MeetingTaskBridgeCommandHandlers.cs:457-468`; S25-5, pre-review 2 F-51). |
| R1-D7 | **Repeat without a third creation path.** The meeting is created by `CreateMeetingCommand`. The same handler then sends the existing `CreateMeetingSeriesCommand` with `CreatedFromMeetingId`. The series **adopts** that meeting as occurrence 0, so the sweep never generates it again. | §19 S11: "No third creation path". The adopted meeting is a normal meeting, and later instances go through S7 or S11 exactly as today. |
| R1-D8 | **Title placeholders.** The automatic ones are `{Period}`, `{Week}`, `{Month}`, `{Quarter}`, `{Year}` and `{Date}`. They are rendered in **invariant ASCII** formats in the **tenant time zone**: `{Date}` = `2026-10-27`, `{Week}` = `W44` (ISO 8601), `{Month}` = `2026-10`, `{Quarter}` = `Q4`, `{Year}` = `2026`. `{Period}` follows the recurrence: weekly → `2026-W44`, monthly → `2026-10`, quarterly → `2026-Q4`, yearly → `2026`, daily or none → the date. Any other `{Name}` (such as `{Manager}` or `{Initiative}`) is filled by the user before saving. | The text does not depend on language for a 7-language tenant. Each series instance gets its own value (§5.6 item 6). |
| R1-D9 | **Participants by position.** The subtype stores position ids. The create form resolves them to the **current holders** through the attendee eligibility the module already uses (`MeetingEligibility.EligibleUserIdsAsync` → `GetTaskAssignmentPersonLookupQuery(Decision)`, whose rows carry `PositionId`). No new directory seam is added. Person-dependent roles ("Line Manager / Employee") are not stored as rules. The subtype carries a free-text `ParticipantSelectionHint` that is shown next to the picker. A series created by Repeat stores the resolved people (a snapshot, as `MeetingSeries.AttendeeUserIds` does today). | §5.6 item 2 and §5.7 "Davet pozisyon bazlı". Re-resolving positions for each series instance is follow-up Q10. |
| R1-D10 | **Honest flags through one server switch.** A single constant set (`MeetingCapabilities`) says which flag effects are active. The UI renders "not yet active" from it, and the slice that makes an effect active changes the constant. | The display cannot drift from the code. Pre-load item 4 can ship first (A4 in the work list). |
| R1-D11 | **No new permission key in S13–S28.** Main-type CRUD, the importer and the positions lookup use `platform.meetings.types-manage`. One exception from S30 (owner decision, 25 December 2026): `platform.meetings.manage-all`, a module-owned domain action (PKS-001 §5). The auto-fill lookups use `platform.meetings.create` / `.read`. Repeat uses `platform.meetings.series-manage` (Q9). | The brief says no new permission family. Every endpoint is mapped in §24.6. |
| R1-D12 | **Audit.** New commands use path `a`. An existing **non-minutes** command that an R1 slice changes **in what it writes or records** moves to path `a` in that same slice, and its line leaves the known-debt list, which only shrinks. **Access-check-only rule (review 01, F-2):** a change that only adds a refusal (S28's visibility check) and changes neither the data the command writes nor what its event would carry does **not** trigger the move. Such a command stays where it is, and §25 names the slice that adds the check. **Stated deferral (review 04 F-28 b; R1 fix round 4).** S28 also makes three changes that are **not** access-check-only, because they write differently: the sweep's unchained fallback in `GenerateDueMeetingSeriesCommand` (S28-11: a different write in the same call; the pointer moves to a meeting made by the first-instance create); the follow-up completion in `ScheduleFollowUpMeetingCommand` (S28-10, review 03 F-24); and the scheduler added as an `Accepted` attendee (S28-10, owner answer Q25), which `ScheduleFollowUpMeetingCommand` asks for and `CreateMeetingCommand` writes through its command-only `PreAcceptedUserId` parameter. None of the three commands moves in S28, because all three of these conditions hold. (1) The command has no event in S28, because no meeting audit row can be written before S25 (category Q13, shared mirror Q23). (2) A named later R1 slice moves it to path `a`, and its event then records the change: `GenerateDueMeetingSeriesCommand` in S21 with the outcome `created-unchained`; `ScheduleFollowUpMeetingCommand` in S25 with `SchedulerAddedAsAttendee`, and `CreateMeetingCommand` in S25 with `PreAcceptedUserId` (§25; tested in S25-7). **How the event gets these values (review 05 F-30).** `AuditBehavior` asks the command for its metadata before the handler runs (`AuditBehavior.cs:47, 143`), so a fact only the handler knows (the outcome, `SchedulerAddedAsAttendee`, the id of the meeting that answered) cannot come from the command's own fields. The new meeting's id is the exception: it is generated on the command, because the record's `EntityId` is fixed with the plan (S25-7, pre-review 1 F-42). It comes from S25's post-handler carrier `MeetingAuditFacts`, which the handler fills and `AuditBehavior` reads when it builds the record after the handler (`:74-80`, `:179-180`, `:268-290`). S25-7 measures this through the real `AuditBehavior` before any command relies on it. `PreAcceptedUserId` needs no carrier: it is a field of the `CreateMeetingCommand` the follow-up handler sends. If the S25-7 measurement fails, the slice stops and reports. The carried facts then leave the events (§25 says which), and this deferral rests on conditions (1) and (3) alone: the commands are still moved and audited, but the event no longer says which branch ran. (3) By today's code, the change writes no new kind of data. The fallback writes the claim and the pointer that the sweep writes today, and it creates the meeting through `CreateMeetingCommand` as a first instance does, with no link and no carried line. The completion writes the follow-up link and the carried lines that a follow-up writes today. The scheduler's row is an attendee row, which `CreateMeetingCommand` writes today for any attendee a follow-up request names (`MeetingFollowUpCommandHandlers.cs:90`), with the `Accepted` response it already writes for the organizer's row (`MeetingCommandHandlers.cs:157-167`). A change that fails any of the three conditions moves its command in its own slice. **S35 deferral (owner decision, 25 December 2026).** S35 makes `UpdateMeetingCommand` also reset attendee response rows to `Pending` on a time change. It does not move to path `a` in S35: no meeting audit row can be written before S25. It moves in S15, as §25 names, and from then its record carries the number of reset responses. Condition (3) is met only in part: the response value is one that another command writes. The publish and correct minutes commands are K2 class and stay in known debt (Q14). Details in §25. **S43 (R3).** S43 changes what `CreateMeetingCommand` writes (a stale record gives a new meeting) before S25. **Stated deferral (R4):** S43 writes no new event and does not move the command; `CreateMeetingCommand` moves to path `a` in S25 (§25). A version that carries S43 goes live only with the audit record of meeting creation in place (second approver's condition, 29 December 2026). | AUD-001 §10.1 transition rule and §4.4. AUD-001 only requires the debt list not to grow. This rule keeps the security slice S28 small and still moves every command whose recorded content changes, at the latest in the slice that §25 names for it. The stated deferral adds no debt line: the three commands are already on the list (L118, L156, L76), and they leave it in S21 and S25. |
| R1-D13 | **Preparation never blocks (binding once this revision is approved).** Preparation tasks and their status **never block** creating, holding, rescheduling, cancelling or publishing a meeting, and never block anything on the task side. A failed preparation line never undoes the meeting (K12). Rescheduling a meeting **does not move** a preparation task's due date. The task owners are notified as K7 states (§16), and the task itself is not changed. | ADR-003 §4 "Bağ asla örtük engel değildir" (the one exception is the task type's `reviewMeetingPolicy`, which is not touched here). ADR-003 §5 "erteleme/iptal: bağlı görev sahiplerine bildirim, görev değişmez". |
| R1-D14 | **Required is the default.** `MeetingAttendee.IsOptional = false` means required. Every row written before R1 is required. The organizer is always required, also after a reassignment: the new organizer then has exactly one required, `Accepted` row (S27-8, review 06 F-36). Optional only changes the label on screens and the `.ics` `ROLE`, plus the attendance-mandatory rule in Q19. It never changes who may see the meeting (D3). | RFC 5545 `ROLE=REQ-PARTICIPANT` / `OPT-PARTICIPANT` (the `.ics` default is REQ). An additive field leaves the existing rows unchanged. |
| R1-D15 | **Writes follow reads (S28).** A caller may change an existing meeting only if `MeetingEligibility.CanView` admits them: organizer, attendee or `read-all` holder, and from S15, never a non-participant of a confidential meeting. On an existing meeting named by id, everyone else gets **that handler's own not-found answer (404)**, the same answer it gives for a missing meeting, with no metadata (S28-1). On the create path, where no existing meeting is named, a caller the create replay or a follow-up collision must not reach gets **409 `MEETING_CREATE_CONFLICT`** with one fixed body instead (S28-10; review 03 F-22). One helper does the check for every write handler. The same rule covers a meeting reached **indirectly**: the create path's idempotent replay, a follow-up that lands on an existing meeting, the target of a follow-up's own idempotency link (review 06 F-35), the `FollowUpOfMeetingId` of a new meeting, and the meeting a series adopts (S28-10, S28-11). There is **no bypass** (review 02 F-13). The series sweep, which has no user, carries an explicit system-origin marker that names an **acting identity**, the series organizer. `CanView` is applied with that identity (organizer or attendee only, no `read-all`). The marker is never inferred from an empty user id, and a source-scan test lists the one file that creates it. When the series organizer cannot view the chain source, the sweep still makes the occurrence, as a plain **unchained** meeting that carries nothing from the source, and moves its chain pointer on, so a legitimate organizer hand-over never stops a series (S28-11; review 03 F-18). The existing permission keys still apply on top. **Managing is narrower than writing (S30).** `UpdateMeeting`, `CancelMeeting`, `ReassignMeetingOrganizer`, `AddMeetingAttendees`, `RemoveMeetingAttendee`, `AddAgendaItem`, `UpdateAgendaItem`, `DeleteAgendaItem` and `ReorderAgenda` also require the caller to be the organizer or to hold `platform.meetings.manage-all`. A caller who can view but cannot manage gets 403 `MEETING_MANAGE_NOT_ALLOWED` and nothing is written. Order: view (404), manage (403), state (409), field (400). The other write handlers keep the view rule only. S27's role change (`PUT {id}/attendees/{userId}/role`) joins the managed commands when it is built. The series sweep is unchanged. | Review 01 F-1, measured: `CanView` is defined at `MeetingCommandHandlers.cs:63-64` and called only by query handlers. `AddMeetingAttendeesHandler` (`:429-503`) and `ReassignMeetingOrganizerHandler` (`:359-426`) check only existence and editability, so a non-participant with `update` can add themselves to any meeting by id and then read it. Review 02 F-11 and F-13, measured: the create key has no caller (`MeetingIdempotencyKeyResolver.cs:9-22`), and a series edit rewrites its organizer and attendees with no relation check (`MeetingSeriesCommandHandlers.cs:167-181`). |

### 24.4 Entity and field additions (R1)

All new entities are `TenantScopedEntity`, live in Mongo, use soft delete, inherit `TenantRepository<T>` and have
tenant-first indexes declared in `Infrastructure/Persistence/Schema/PlatformSchemaManifest.Meetings.cs`. Every new
field on an existing entity is **additive**: rows written before R1 deserialize with the default shown.

**`MeetingCategory` (new, collection `meeting_categories`, S19)**

| Field | Type | Required | Rule |
|---|---|---|---|
| `Name` | string | Yes | trim, max 200, unique among **non-deleted** rows of the tenant. Index `ux_meeting_categories_tenant_name` on `(TenantId, Name)` is **partial**, with `IsDeleted == false` as its filter (the partial-filter pattern already used in `PlatformSchemaManifest.WorkflowWorkCenter.cs:130`), plus a pre-check. A name can then be deleted, re-created and deleted again, which the `(TenantId, Name, IsDeleted)` shape of today's subtype index refuses on the second delete (review 01 F-7; soft delete only sets `IsDeleted`). |
| `Description` | string? | No | max 1000 |
| `SortOrder` | int | Yes | 0..9999, default 0 |

**`MeetingType` (the subtype) — additions**

| Field | Type | Default for old rows | Slice | Rule |
|---|---|---|---|---|
| `MeetingCategoryId` | Guid? | null ("Unassigned") | S19 | Required on create and update from R1 on. Must resolve to a non-deleted category in the tenant. |
| `TitleTemplate` | string? | null | S19 | max 200. Placeholders per §24.5 (letters, spaces, `/`). Unbalanced or nested braces are refused. |
| `DefaultDurationMinutes` | int? | null | S19 | 5..1440 |
| `DefaultRecurrenceFrequency` | `MeetingSeriesFrequency?` | null | S19 | null = one-off or event-based ("As needed", "Per release", "Before launch"…). `Daily` is accepted only after S21. |
| `DefaultRecurrenceInterval` | int? | null | S19 | 1..52 when a frequency is set, otherwise null |
| `DefaultLocation` | string? | null | S19 | max 500, free text (a pasted Teams or Meet link goes into `.ics` `LOCATION`) |
| `DefaultParticipantPositionIds` | List\<Guid\> | [] | S19 | ≤ 20. Each must be a tenant position at write time (`GetPositionsQuery`). |
| `ParticipantSelectionHint` | string? | null | S19 | max 500, shown on the create form |
| `DescriptionTemplate` | string? | null | S19 | max 4000 |
| `ParentMeetingRule` | `MeetingParentRule` | `None` | S19 | new enum `None = 0`, `PreviousInSeries = 1`, `UserSelects = 2` |
| `SortOrder` | int | 0 | S19 | 0..9999 |
| `IsConfidential` | bool | false | S15 | set by `types-manage` |
| `MeetingWriteToken` | Guid? | null | S15 | Server-only concurrency token, never in a DTO, a request or a log. Every meeting create of this type, and every `UpdateMeeting` that moves a meeting to this type, sets it to a fresh id (`$set`, not a replace) inside its Platform transaction, so that a concurrent flag change of the type conflicts with it (S15-11, review 09 F-54). It never changes `Version`, so an open type edit form gets no 409 from it. Its value is never read. Guards (pre-review 3 F-62): S28-10's reflection test keeps the name off every `Request` and `Dto` type of the module; `ClaimForMeetingWriteAsync` generates the value inside its `UpdateOne` and returns only a bool, so no caller holds it to log; the claim filters by the tenant (S15-11 cross-tenant claim row). |
| `MandatoryAgendaItems` | List\<string\> | [] | S18 | ≤ 20 lines, each ≤ 200. Allowed only when `IsQualityRecord`. A line may not also be in `AgendaTemplate`. |

The existing fields (`Name`, `AgendaTemplate`, `DefaultActionTaskTypeId`, `IsQualityRecord`, `RequiresESignature`,
`AttendanceMandatory`) are unchanged. As before, the catalogue's single default action task type goes into
`DefaultActionTaskTypeId`.

**Other additions**

| Entity · field | Type | Default for old rows | Slice | Rule |
|---|---|---|---|---|
| `Meeting.IsConfidential` | bool | false | S15 | Set from the subtype on create. Never lowered (R1-D5). Set to true on every meeting of a type when that type is made confidential (S15-11, review 06 F-34), and on every meeting of the type still stored `false` when the type stops being confidential (closing stamp, pre-review 1 F-43; a backstop since review 09 F-54, S15-11), whether through the type screen or the importer (F-39). |
| `AgendaItem.IsMandatory` | bool | false | S18 | Set only by the server from `MandatoryAgendaItems`. |
| `AgendaItem` carried lines (index only, no field) | — | — | S28 | **Partial** unique index `ux_meeting_agenda_items_tenant_meeting_carried_link` on `(TenantId, MeetingId, RecordLinkId)` with the filter `{ CarriedFromMeetingId: { $type: "binData" }, IsDeleted: false }`, so one task is carried onto one meeting at most once while the line exists; lines that are not carried (null `CarriedFromMeetingId`) and deleted lines are not in the index. The agenda link it points to is already unique per meeting and task (`ux_meeting_record_links_tenant_source_target_type`, `PlatformSchemaManifest.Meetings.cs:46-59`). Today the collection has no unique index (`:109-121`). Added only after a read-only count finds no duplicate group (S28-10, review 09 F-56). |
| `MeetingMinutesVersion.AgendaNotes` | List\<`MinutesAgendaNote`\> (embedded) | [] | S17 | `{ AgendaItemId, AgendaTextSnapshot, Note ≤ 4000, Outcome ≤ 1000 }`, ≤ 100 rows |
| `MeetingSeries.TitleTemplate` | string? | null | S21 | max 200, automatic placeholders only |
| `MeetingSeries.CreatedFromMeetingId` | Guid? | null | S23 | **Partial** unique index `ux_meeting_series_tenant_created_from_meeting` on `(TenantId, CreatedFromMeetingId)` with the filter `{ CreatedFromMeetingId: { $type: "binData" } }`, so one meeting can be adopted by at most one series and unadopted series (null or missing) are not in the index. Not sparse: a sparse compound index still holds every series, because `TenantId` is always present (review 06 F-33; S23-4). |
| `MeetingSeriesFrequency.Daily` | enum value `= 4` | — | S21 | **Appended. Existing values are never renumbered** (stored as int). This supersedes the enum's own comment "No `Daily` value" by owner decision §5.7. |
| `Meeting.PreparationReminderSentForStartAt` | DateTimeOffset? | null | S26 | Claim marker written under an expected-version write **before** the reminder is sent. It holds the start time it was sent for, so a rescheduled meeting gets one new reminder. It is never shown to users. |
| `MeetingAttendee.IsOptional` | bool | false (required) | S27 | Set on create, add and the new role change. Always `false` for the organizer's own row. |
| `AgendaItem.PresenterUserId` | Guid? | null | S27 | Must be an attendee of the same meeting when it is set. |
| `AgendaItem.DurationMinutes` | int? | null | S27 | 1..480 |

**Request-only additions (not stored on the meeting):** `CreateMeetingRequest.AgendaItems` (S25, R1-D6; with S27
each line may carry a presenter and a duration). `CreateMeetingRequest.PreparationTasks` (S26): a list of
`{ ClientLineKey, Title, AssigneeUserId?, DueAt?, Description? }`, at most 20. Each line becomes an ordinary MOD-0024
task through the existing bridge (`CreateTaskFromMeetingCommand`); only the `RecordLink` (type `preparation`) is
stored on the meeting side. `CreateMeetingRequest.OptionalAttendeeUserIds` (S27).

### 24.5 Validation rules for the R1 fields (§12 shape)

| Field | Required | Format/Rule | DB-level | Pre-check / reason code |
|---|---|---|---|---|
| `MeetingCategory.Name` | Yes | trim, max 200, tenant-unique | unique index | `ExistsByNameAsync` → 409 `MEETING_CATEGORY_NAME_DUPLICATE` |
| `MeetingCategory` delete / bulk delete | — | refused while any non-deleted subtype references it | — | 409 `MEETING_CATEGORY_IN_USE` (per row in bulk) |
| `MeetingType.MeetingCategoryId` | Yes (write) | resolves in-tenant, not deleted | — | 400 `MEETING_CATEGORY_REQUIRED` / 400 `MEETING_CATEGORY_NOT_FOUND` |
| `MeetingType.TitleTemplate` | No | max 200, balanced braces, no nested braces; placeholder pattern `\{[A-Za-z][A-Za-z /]{0,39}\}` (letters, spaces and `/`, so the catalogue's `{Team/Period}` and `{Budget Item}` are valid user placeholders; the six automatic ones are matched exactly). CT measured 2026-10-27: the narrower `\{[A-Za-z]+\}` refused 8 of the 46 catalogue titles. | — | 400 `MEETING_TYPE_TITLE_TEMPLATE_INVALID` |
| `MeetingType.DefaultDurationMinutes` | No | 5..1440 | — | validator |
| `MeetingType.DefaultRecurrence*` | No | interval 1..52 if frequency is set, null otherwise | — | validator |
| `MeetingType.DefaultParticipantPositionIds` | No | ≤ 20, distinct, each a tenant position | — | 400 `MEETING_TYPE_POSITION_NOT_FOUND` |
| `MeetingType.MandatoryAgendaItems` | No | ≤ 20 × ≤ 200; only if `IsQualityRecord`; not repeated in `AgendaTemplate` (trimmed, case-insensitive) | — | 400 `MEETING_TYPE_MANDATORY_AGENDA_REQUIRES_QUALITY_RECORD` / 400 `MEETING_TYPE_AGENDA_LINE_DUPLICATED` |
| `CreateMeetingRequest.AgendaItems` | No | ≤ 50 lines, each trim and ≤ 500 | — | validator |
| `Meeting.Title` (create/update) | Yes | no unfilled `{Name}` placeholder left | — | 400 `MEETING_TITLE_PLACEHOLDER_UNFILLED` |
| `SaveMinutesDraftRequest.AgendaNotes[]` | No | `AgendaItemId` belongs to the meeting; no duplicate ids; Note ≤ 4000; Outcome ≤ 1000; a row with both empty is dropped | — | 400 `MEETING_AGENDA_ITEM_NOT_FOUND` / 400 `MEETING_MINUTES_AGENDA_NOTE_DUPLICATE` |
| Publish / correct (attendance-mandatory type) | — | every `MeetingAttendee` row is marked exactly once; checked inside the publish or correct transaction on the rows read there (S16-8, review 09 F-57) | — | 409 `MEETING_MINUTES_ATTENDANCE_INCOMPLETE` |
| Meeting write that lost a race the server resolved before the command ran (S25-7, review 09 F-55) | — | a create, or a follow-up, whose replay state (none, an existing meeting, or a follow-up link) is no longer the one resolved when the command was built | — | 409 `MEETING_CONCURRENCY_CONFLICT` (existing code, "reload and retry"); nothing is written; a retry is answered as a replay |
| Meeting create or type change while the type's flag change is being written (S15-11, review 09 F-54) | — | three write conflicts in a row on the type's document | — | the existing 503 of `PlatformTransactionUnavailableException`; nothing is written |
| Carried agenda line already on the meeting (S28-10, review 09 F-56) | — | a concurrent carry wrote the same task's line first (unique index) | — | 409 `MEETING_CONCURRENCY_CONFLICT`; the follow-up link is not written, so a retry completes the carry |
| Publish / correct (meeting with mandatory lines) | — | every mandatory line has a non-empty Outcome (Q6) | — | 409 `MEETING_MINUTES_MANDATORY_OUTCOME_MISSING` |
| Agenda line edit/delete (mandatory) | — | text change or delete is refused; reorder is allowed | — | 409 `MEETING_AGENDA_ITEM_MANDATORY` |
| `MeetingSeries.TitleTemplate` | No | max 200, automatic placeholders only | — | 400 `MEETING_SERIES_TITLE_PLACEHOLDER_NOT_AUTO` |
| Importer file | Yes | UTF-8 JSON, ≤ 1 MB, ≤ 200 rows, schema in S24 | — | 400 `MEETING_TYPE_IMPORT_FILE_INVALID` (row + field named) |
| Importer commit | — | plan hash equals the preview's | — | 409 `MEETING_TYPE_IMPORT_PLAN_CHANGED` |
| `CreateMeetingRequest.PreparationTasks[]` | No | ≤ 20 lines; Title trim, 1..200 (same limit as a task title); `ClientLineKey` non-empty and unique within the request; offered only when Start is in the future | — | validator. Assignment and scope refusals come from MOD-0024 **per line** (S26-3) and never fail the whole create. |
| Preparation line, caller without `platform.tasks.create` | — | that line is refused; the meeting is still created | — | per-line `MEETING_PREPARATION_TASK_FORBIDDEN` |
| Preparation line, Start already passed | — | that line is refused (the bridge would link it as `bornFromMeeting`) | — | per-line `MEETING_PREPARATION_START_PASSED` |
| Preparation `DueAt` | No | default = meeting Start; a due date after Start is **allowed with a warning** | — | warning `MEETING_PREPARATION_DUE_AFTER_START` (UI and response, never 4xx) |
| `MeetingAttendee.IsOptional` (organizer) | — | the organizer's row cannot be made optional | — | 409 `MEETING_ATTENDEE_ORGANIZER_REQUIRED` |
| `AgendaItem.PresenterUserId` | No | must be an attendee of the meeting | — | 400 `MEETING_AGENDA_PRESENTER_NOT_ATTENDEE` |
| `AgendaItem.DurationMinutes` | No | 1..480 | — | validator |
| Sum of agenda durations | — | larger than the meeting duration is **allowed with a warning** | — | UI warning only (no reason code, no refusal) |
| Create replay or follow-up collision (S28-10) | — | the five key values match an existing meeting the caller cannot view (on a create, or on the create a follow-up sends); or the follow-up's own idempotency link points to a meeting the caller cannot view (review 06 F-35) | — | 409 `MEETING_CREATE_CONFLICT` (one fixed body, no id and no field) |
| Follow-up collision, caller can view the existing meeting (S28-10; review 03 F-24, review 04 F-26) | — | the existing meeting's `FollowUpOfMeetingId` is not the source; or it is the source, the follow-up link is missing and the meeting is cancelled or completed | — | 409 `MEETING_FOLLOW_UP_CONFLICT` (its `data` carries only the existing meeting's id) when it is not a follow-up of the source; 409 `MEETING_CANCELLED` / 409 `MEETING_COMPLETED` (existing codes, `UpdateMeetingHandler.CheckEditable`) when it is a cancelled or completed follow-up of the source. Nothing is written. When `FollowUpOfMeetingId` is the source and the meeting is scheduled, the follow-up is completed instead (200) |
| Create by a creator who would not be able to view the meeting (S28-10; replaces S26-10's own code, review 03 F-19; defensive, review 04 F-25) | — | the creator is neither the requested organizer nor a requested (eligible) attendee and does not hold `read-all` (from S15, the request is also refused for a confidential subtype unless the creator is a participant). Only a direct API caller who names another organizer can reach it, because the create form and the Task Center make the caller the organizer. On the create a follow-up sends, it is applied only to a scheduler who is **not a party** of the source (review 05 F-29): such a caller passed the source check through `read-all`, which still passes the rule for a non-confidential new meeting, so in practice the refusal comes only when the new meeting would be confidential (from S15). The follow-up dialog does not offer confidential subtypes to such a caller (S15-10, pre-review 1 F-45), so on that path only a direct API call, or a type made confidential while the dialog was open, reaches it. A party of the source is added as an `Accepted` attendee instead (S28-10, Q25) | — | 400 `MEETING_CREATOR_CANNOT_VIEW`; nothing is written |
| Single open of a confidential meeting whose read-audit record cannot be written (S15-12; review 06 F-37) | — | `GET /{id}`, `/{id}/minutes` or `/{id}/tasks` by a caller who may view the meeting, when the central record is not queued | — | 503 `MEETING_CONFIDENTIAL_READ_NOT_RECORDED`; no meeting data in the body |
| Series of a confidential subtype, caller not its organizer or attendee (S15-13; pre-review 2 F-46) | — | `GET series/{id}`, `PUT series/{id}` or `DELETE series/{id}` by a `series-manage` holder who is neither the series organizer nor in its attendee list, while the series' subtype is confidential | — | 404 `MEETING_SERIES_NOT_FOUND` (the handler's own missing-series body); `GET series` leaves the series out; nothing is written |
| Repeat adoption refused (S23-8; review 03 F-23) | — | the creator can no longer view the meeting just written when the series adopts it (only possible through a concurrent change) | — | partial success `series: { created: false, reasonCode: "MEETING_SERIES_ADOPTION_REFUSED" }`; the meeting stays, no series |

Every new reason code is added to `MeetingReasonCodes` and to the frontend reason-code bridge, with text in all 7
languages (`tests/meetings-reason-code-bridge.test.js` must stay green).

### 24.6 Rules every R1 slice follows

- **Golden Reference.** The pack is `golden_reference: compact`. The new main-type screen has 3 form fields, so it is
  **Slim** (module-pack-standard §3: 8 or fewer fields → slim). New backend types follow the GR naming and use **one
  public type per file** (`Commands/`, `Queries/`, `Handlers/CommandHandlers/`, `Handlers/QueryHandlers/`,
  `Validators/`). Handlers are `{Verb}{Module}Handler` with no Command or Query suffix. The existing bundled files
  (`MeetingCommands.cs`, `MeetingCommandHandlers.cs`, …) are a recorded deviation (§24.23 item 10). R1 does not
  refactor them and does not add new types into them.
- **Layout.** Every new or edited `.cshtml` states `Layout = "_LayoutTenantShell";` explicitly.
- **Permissions (existing keys only, PKS-001; S30 adds `platform.meetings.manage-all`, see §14):**

  | Endpoint (backend `api/v1/meetings/…`) | Key |
  |---|---|
  | `GET/POST categories`, `GET/PUT/DELETE categories/{id}`, `POST categories/bulk-delete` | `platform.meetings.types-manage` |
  | `GET lookups/positions` | `platform.meetings.types-manage` |
  | `POST types/import/preview`, `POST types/import` | `platform.meetings.types-manage` |
  | `GET lookups/types` (now grouped, more fields) | `platform.meetings.read` (unchanged) |
  | `GET lookups/type-default-attendees` | `platform.meetings.create` |
  | `GET lookups/previous-meeting` | `platform.meetings.read` |
  | `POST /` with `repeat` | `platform.meetings.create`; the series part also needs `platform.meetings.series-manage` (Q9) |
  | `POST /` with `agendaItems` (S25) | `platform.meetings.create` (unchanged) |
  | `POST /` with `preparationTasks` (S26) | `platform.meetings.create` + **`platform.tasks.create`** for the task lines (K9, the same two-key rule the bridge endpoint `POST /{id}/tasks` already has). Without `tasks.create`, the section is not rendered and the server refuses each line (the meeting is still created). |
  | `PUT {id}/attendees/{userId}/role` (S27) | `platform.meetings.update` and, from S30, the manage rule (organizer or `manage-all`) |

- **Tenant isolation.** `TenantId` is resolved on the server and never accepted from the client. A category,
  position, task type, meeting or series id from another tenant behaves as not found (404 / 400 `…_NOT_FOUND`). The
  importer reads and writes only the caller's tenant. Every new collection has tenant-first indexes.
- **Localization.** Every user-facing string is in all 7 languages (en, tr, fr, es, zh, ar, ru) in the screen's resx
  set, `PageHelpResource` and `SharedResource` (`Nav.Page.*`). RESX parity must pass and no raw key may render.
- **Help text upkeep (UXH-001 §2).** A slice that changes what a page does updates that page's `Help.{KOD}.*` text in
  all 7 languages in the same slice. A slice that adds a page brings that page's text, so the ledger never grows. A
  slice that redraws a page keeps its `data-tour` marks (`tests/diten-tour-targets.test.js`).
- **UAS-001.** A control the reader cannot use is not rendered. A page without permission draws no skeleton, no help
  and no tour.
- **UXH-001 §3.** Every new offcanvas primary button carries `data-dt-primary`: `enter` for create and edit, `chord`
  for delete.
- **MOD-0024 boundary (§6).** `TaskItem` gets no field, and `Features/Tasks/**` is not edited. MOD-0024 is consumed
  only through its **existing** public surface, which Meetings already uses today:
  - the mediator queries `GetTaskAssignmentPersonLookupQuery` and `GetActiveTaskTypesQuery`, plus
    `GetPositionsQuery` from TenantOrganization;
  - the read-rule service `ITaskReadAccessPolicy` (`CanReadAsync` and `ReadableTaskIdsAsync`, already used by
    `TaskRelatedRecordResolver` and `LinkExistingTaskHandler`), which S28 also uses in the report;
  - **task creation** through Meetings' own bridge command `CreateTaskFromMeetingCommand` (S4), which sends
    MOD-0024's public `CreateTaskItemCommand` through the unchanged assignment guard (K2). S26 calls this bridge
    in-process. It is not a query, and it is the only write path into MOD-0024 that R1 uses.
- **Shared libraries.** `services/Diten.Building.Blocks/**`, `Diten.Platform.Common` and `Diten.Platform.Contracts`
  are outside this module (AGENTS §4). The one R1 need there is the `AuditCategory` mirror for Q13. S25 does not start
  until Q23 is answered; yes → the shared mirror gets `["Meetings"] = 18` (written by this CT after the owner's
  explicit XMC-001 answer, reviewed by the library owner, per card S-90 §7c); no → `PlatformConfiguration` is used
  and Q13 is reopened.
- **Web proxy.** Measured: `frontend/Diten.Web/Controllers/MeetingsController.cs` has one explicit action per
  endpoint and no catch-all, so every new backend endpoint needs a proxy action in the same slice.
- **Sabotage proof.** Every slice names one guard and shows it red with the rule removed, then green again.
- **No commit to `main`.** Stage files by explicit path only (GIT-002).

**S29 to S37 (R2) follow every rule above**, and these:

1. No new endpoint (so no new proxy action), no change to `Features/Tasks/**`, no `ocelot.json` change.
2. **Permissions.** Every endpoint keeps today's `[HasPermission]` key, except `GET lookups/attendees`, which from S33
   takes `create` **or** `update`. The only new key is `platform.meetings.manage-all` (S30). A button that cannot be used is not drawn; no page skeleton is drawn for the
   unauthorized and there is no redirect (UAS-001).
3. **Tenant.** `TenantId` is resolved on the server. Another tenant's meeting is 404 on every endpoint. A person who
   cannot view also gets that endpoint's own 404 (S28).
4. **Reason codes.** A new code goes, in the same slice, into the `MeetingReasonCodes` class (`MeetingModels.cs:56`), the
   map in `Meetings/api.js:45`, the `MeetingsIndex.*.resx` files and the `Views/Meetings/_IndexL10n.cshtml` payload
   (`tests/meetings-reason-code-bridge.test.js` measures it).
5. **Language.** Every new text is in en, tr, fr, es, zh, ar and ru. Text that JavaScript reads is written in the resx
   **and** in the `_IndexL10n.cshtml` payload of its screen; the resx name is the key with its first letter in upper case.
   If one is missing the slice is not done (§24.45).
6. **Proof.** One sabotage per guard: the guard is removed from production code, the named test goes red, it is put back.
   An acceptance line with no sabotage is marked **(behaviour)** or **(by hand)**.
7. **Data.** No new stored field; no backfill.
8. **Help.** The help text of the seven meeting pages comes with S13
   (`docs/roadmap/backlog/page-help-ledger.md:134-140`). In these slices help is only the sentence under a field; a slice that changes a screen after S13 also updates the
   help text.
9. **Audit.** A change that only adds a refusal or only sends mail does not move a command (R1-D12). S35's deferral is in
   R1-D12.
10. **Response records.** New fields are added at the end with default values, so tests that build them by hand keep
    compiling (`MeetingTaskBridgeHttpTests.cs:240`, `GenerateDueMeetingSeriesHandlerTests.cs:111`,
    `GenerateDueMeetingSeriesHandlerTests.cs:135`, `MeetingInvitationTests.cs:342@cd77542f7`).
11. **Ended.** A meeting has ended when `EndAt <= now`: the server clock, and the browser clock for what a screen shows
    before saving. S31, S33 and S35 use this one line; "the new end is in the past" means the same.
12. **The Platform transaction's failure (corrects S15-11, S16-8 and S27-9).** Where a slice of this pack says 503 for
    this case (those texts, their rows in this section and §24.26 (c) call it "the existing 503"), that slice's own
    command handler catches `PlatformTransactionUnavailableException` (`IPlatformTransactionSession.cs:19-22`) around
    `ExecuteAsync` and answers **503 `MEETING_WRITE_NOT_CONFIRMED`**; no mail goes. The answer is not left to
    `Middleware/GlobalExceptionHandler.cs`, which is not changed: it is not one of this module's files. "Nothing is
    written" holds when the transaction did not commit; when the commit result cannot be established, the outcome is
    unknown. The first of S35, S15, S16 and S27 to be built adds the code and its texts (§24.45). This rule binds over
    those slice texts; they are not rewritten. **R4:** S50 P1 also uses a Platform transaction and comes before them, but
    does not add this answer: when the transaction is not available the request ends with the general error, nothing is written and no mail goes (§24.53).

**Invitation result rule (S33 and S34).**

- "Created" or "scheduled" is said only when the response is **201**. On 200 no new meeting was created and no invitation
  went: the form or the dialog stays filled, and a warning and "Open the existing meeting" appear. Adding people creates
  no new meeting, so this condition does not apply to it.
- "Invitation sent" is said only when all four hold: `Sent` is true; `Failed` is false; nobody was skipped; there is nobody
  whose address was not found.
- A warning is not lost: when the response calls for any message of the table below, the screen leaves the form or closes
  the dialog only after the user has confirmed the message; with no such message it moves on as today.

| Case | Screen |
|---|---|
| Someone's address was not found | `inviteNoAddress` with their names; if the others were mailed, that is said too |
| Someone was skipped | `attendeesSkipped` with their names |
| `Failed` | `inviteMailFailed` |
| `Reason = "PAST_MEETING"` | `pastDateSavedNoInvite` |
| `Sent` and `Failed` both false, with no other reason (there is nobody to mail, `MeetingInviteMailer.cs:140`) | only "saved"; on the create form, when the meeting has no attendees, also once the notice that no invitation went (R3 [K30], S39-26) |

The rule lives in one file, `Meetings/invite-outcome.js` (new). A double click sends no second request. Accepted limit:
the absence of `Failed` shows that the mail was queued; a mail that does not arrive later shows with the badge on the
detail page. This rule does not cover, in this release: the review meeting from the Task Center
(`MeetingTaskBridgeCommandHandlers.cs:470-489`), the organizer-change mail (`MeetingCommandHandlers.cs:469`) and the
series generation.

**R3 kuralları** (S52, S38, S53, S39, S43, S50 ve ortak gündem satırı için; B1 §3, kısaltmalar §24.46.3).

1. §24.6 her dilimde geçerlidir: Golden Reference Compact, `_LayoutTenantShell`, dosya başına bir açık tip, `TenantId`
   sunucuda, yetkisize sayfa iskeleti yok ve yönlendirme yok (UAS-001), her yeni uç için ayrı web vekil eylemi, açık yolla stage.
2. **Dil:** her yeni metin en, tr, fr, es, zh, ar, ru. JavaScript'in okuduğu metin resx'e **ve** ilgili `_IndexL10n.cshtml`
   yüküne yazılır. Yeni neden kodu aynı dilimde `PA/MeetingModels.cs`, `J/api.js`, resx ve `_IndexL10n` içine girer.
3. **İki şeridin ortak dosyaları:** `J/api.js`, neden kodu sabitleri, `V/_IndexL10n.cshtml` ve 7 `MeetingsIndex` resx'inde
   yeni satır **sona eklenmez**; ilgili anahtarların yanına yazılır. S44 ve S46'nın kodları `J/api.js`'te kendi bölümündedir;
   `:78-82` tutanak bölümü S36 ve S37'nindir.
4. **Kanıt:** her koruma için bir sabotaj: üretim kodundan kaldırılır, adı yazılan test kırmızı olur, geri konur. Sabotajı
   olmayan kabul satırı **(davranış)** ya da **(elle)** diye işaretlidir.
5. **Teslim ölçütü (her dilimde, "TÖ"):** (a) plandan ve bilinen hatalardan habersiz **yeni** bir denetçi, sahibe göstermeden
   önce ekranı gezer (yalnız okur); **telefon ve Arapça (sağdan sola) zorunlu maddelerdir**; listeleri açar, düğmelerin
   üzerine gelir ve aslıyla ölçer; bulgu sayısı kaydedilir, her bulgu
   gerekçeyle kabul ya da ret alır; (b) altın referans sayfasıyla ve onaylanan ekran taslağıyla **yan yana görüntü**: açık ve
   koyu tema, 1440 ve 390, Türkçe ve Arapça.
6. **Ekran taslağı:** sahip taslağı onaylamadan S39'un [K2] kodu yazılmaz (kabul edilen çizim: Liste için taslak `0ef7a1d3b`, Oluştur ve Düzenle için gezi
   kaydındaki kabuller; çizim kabulüdür, paket onayı değildir; iki tür çizimi [K2]'nin dışındadır). S42 ekran taslağının 1. tasarımıyla yazılır [K26].
7. **Yardım (UXH-001):** yeni sayfa ya da panel ekleyen dilim "?" yardımını **aynı dilimde** yazar; ekranı değiştiren dilim var
   olan yardımı günceller. Bugünkü yedi sayfanın yardımı (`Paket` S13) 10 Ocak'tan sonra, "Sonra" listesinin başındadır.
8. **Başka modül:** §24.42'de izin verilmemiş satıra dokunulmaz.
9. **Yerleşim ve sınıflar:** sayfaya özel CSS ve satır içi stil yoktur. Taslak HTML ürün kodu değildir; satır içi stili ve stil
   bloğu koda taşınmaz. Kullanılacak sistem sınıfları ve ortak parçalar:
   - form yerleşimi `row g-4`, `col-12 col-lg-8` ve `col-12 col-lg-4`; telefonda sıra DOM sırasıdır; kartlar arası 16 piksel;
   - kart açıklaması `card-section-title mb-1` + `card-section-desc mb-4`; form kartlarında başlık–içerik boşluğu eşittir (elle
     ölçülür); başlık altı `mb-3`;
   - gündemde ekleme çizgisi `border-top mt-4 pt-2`; kalem düğmesi `.diten-checkitem-btn`; "Daha fazla" oku
     `.task-collapse-chevron` (`--open`); açıklama metni `.backbone-preview-description`; ayrıntı kartı
     `.backbone-preview-section`; seçim düğmeleri `.diten-view-toggle`; alan ve simge `.diten-field`;
   - tarih `DitenDateField`; kişi araması `DitenPeopleSearch.options`;
   - pencere `showConfirm` (birden çok alanlıda `subtextHtml` + `didOpen`). **Yeni doğrudan `Swal.fire` çağrısı yazılmaz.**
     Bilinen borç üç çok alanlı doğrudan penceredir; 10 Ocak'a kadar `Swal.fire` yapıları kalır, yalnız
     `J/task-from-meeting-dialog.js` penceresi S45'te kalkar. `J/follow-up-dialog.js`'in içeriğini S34, S44 ve S49 da değiştirir
     (yapı aynı kalır); üçüncüsü `J/minutes-editor.js`'tedir.

   Sistemde karşılığı olmayan görünüm ortak dosya işidir ve §24.42'de ayrı satırdır.
10. **Kural teslim ölçütü (KÖ)** — her dilimde kabul ölçütüdür; §24.7'deki onaylı dilimlerin iş metnine de yazılır:
    - KÖ-1 — Giriş `@orchestrator`'dır. İş metni `AGENTS.md` §6.1'in **Daima**, **Backend / handler**, **Ekran / sayfa**,
      **Kullanıcıya görünen metin** ve **Yetki, izin, lookup** satırlarındaki dosyaları tek tek okutur; ekran işinde ayrıca
      `.antigravity/agents/frontend-ui-ux.md` ve ilgili şablon. Okumalar **kod başlamadan** oturum kaydından ölçülür.
    - KÖ-2 — Kod denetçisi kural tablosu verir: `kural | dosya:satır | uyuyor / uymuyor / ilgisiz`. Ekran satırları: satır içi
      stil, ortak sınıf ve parçalar, Select2 ve tarih seçici, zorunlu işareti, 7 dil, yetkisiz görünüm, koyu tema, kontrast,
      klavye, yardım metni. Sunucu satırları: kiracı ayrımı ve 404, yetki, silme, handler ve repository, yanıt biçimi, Mongo
      dizinleri, denetim kaydı, veri kapsamı, rota ve portlar.
    - KÖ-3 — PR'dan önce `ui-compliance` ve bütün web vitest koşar.

### 24.7 Slice order and estimates

Prompt counts are **estimates** (one prompt ≈ one development session). They are not commitments.

| Order | Slice | Title | Estimate (prompts) | Depends on | DL (evidence level in §26) |
|---|---|---|---|---|---|
| 1 | S28 | Meeting access security (writes and BL-541) | 4 (estimate; the history follows. 3 after review 03 F-20: 14 existing test files build a guarded handler by hand, about 40 constructions, and the series fallback, the creator rule and the follow-up completion are added; review 04 F-27, F-26 and Q25 add the sweep unit test file with two rows, the completion's two lifecycle rows and the scheduler-attendee rows, which fit in the same 3); 3–4 after fix round 5 (review 05 F-29, F-31, F-32 and review 06 F-35 add about eight HTTP rows, a reflection test and the idempotency-link target check); 4 after fix round 8 (review 09 F-56 adds the link-last carry, the carried-line unique index with its duplicate count, and two handler-level real-Mongo rows) | — | DL-28 |
| 2 | S29 | Meeting mail time and calendar file | 3–5 / 4–6 hours | S28 (MOD-0024 DL-2 is not awaited) | DL-29 |
| 3 | S30 | Manage rule and `manage-all` | 5–7 / 5–8 hours | S28; §24.42 permissions 1 and 4 | DL-30 |
| 4 | S31 | Buttons by right and the response bar | 4–7 / 4–7 hours | S30; §24.42 permission 3; CT · 4Modul told | DL-31 |
| 5 | S32 | Open Google Meet and clickable Location | 2–3 / 2–4 hours | S31 | DL-32 |
| 6 | S33 | Invitations to the right people | 5.5–9 / 7–9.5 hours | S29, S31; S28-10. **R3:** the screen half also follows S52 and S39, and waits for the S43 decision under the delay rule of "R3 sırası" (§24.7). | DL-33 |
| 7 | S34 | Follow-up keeps the people | 2–3 / 2–3 \* hours | S33; S28 | DL-34 |
| 8 | S35 | Ask again when the time changes | 3–5 / 4–6 hours | S29, S31, S33; the environment prerequisite of §24.26 (c), measured by the CT | DL-35 |
| 9 | S36 | Publish saves first; no early or empty minutes | 3–5 / 3–5 hours | S30 (`Meetings/api.js`); §24.42 permission 2 | DL-36 |
| 10 | S37 | Correct published minutes (small form) | 2–4 / 2–4 \* hours | S36 | DL-37 |
| 11 | S13 | Page help and Meetings tour | 2 (estimate) | — | DL-13 |
| 12 | S14 | Honest display of the type flags | 1 (estimate) | — | DL-14 |
| 13 | S25 | Agenda at create (today's type template) | 1–2 (estimate; 1 before fix round 8, which adds the command factory that resolves the replay before the command runs, its six construction sites and the replay audit rows, review 09 F-55) | S25 does not start until Q23 is answered; yes → the shared mirror gets `["Meetings"] = 18` (written by this CT after the owner's explicit XMC-001 answer, reviewed by the library owner, per card S-90 §7c); no → `PlatformConfiguration` is used and Q13 is reopened. S25 also does not start until Q28 is answered (whether a meeting audit row writes content values on a non-confidential meeting; §24.25 Q28; pre-review 2 F-47). S28 (S25-6's retry rule is S28-10). S18's mandatory lines join whenever S18 lands (not a hard dependency). **R3:** S25 also waits for S52, S39 and part 1 of the shared agenda row (§24.51), and for S43 under the delay rule of "R3 sırası" (§24.7). Q23 and Q28 are answered (§24.54.3). | DL-25 |
| 14 | S15 | Confidential meeting type | 4–5 (estimate; 4 before fix round 8, which puts the create and the type-changing update into a Platform transaction with the type write guard and replaces the race rows, review 09 F-54; 2 before fix round 5, which adds the type stamp in a Platform transaction, review 06 F-34, and the confidential read audit, F-37; fix round 6 adds the closing stamp and its race test, the withheld write responses and the report placeholder, the names-only audit rows and the dialog filter, pre-review 1 F-38, F-40, F-43 and F-45, 3–4; fix round 7 adds the series visibility rule on four series handlers with its matrix and sweep rows, the moved-out race variant and the four stale-edit rows, and the dialog title, pre-review 2 F-46, F-48, F-52 and F-53; fix round 9's two race rows, the cross-tenant claim row and the reflection name fit in the 4–5, pre-review 3 F-60 and F-62) | The environment prerequisite of §24.26 (c), measured by the CT (pre-review 3 F-63); S28 (the write guard it extends); S25 (`CreateMeetingCommand` already on path `a`; the audit carrier); S15 does not start until Q27 is answered (the K2 class of writes on a confidential meeting; A → as written; B → a slice that moves the meeting content commands to the in-transaction path comes first; C → S15 waits for that path, §24.25 Q27); S15-12 does not start until Q26 is answered (yes → the shared read-audit writer; no → the module-local writer, §24.25 Q26) | DL-15 |
| 15 | S16 | Mandatory attendance before publishing | 1–2 (estimate; 1 before fix round 8, which moves the check into the publish and correct transactions, puts the attendee add and remove into a transaction that writes the meeting, and adds the race rows, review 09 F-57) | S14 (switch flip only); S28 (its failure path's 404 for a caller who cannot view the meeting); S25 (`AddMeetingAttendeesCommand` moves to path `a` in S16 and records the added ids through the audit carrier; review 09 F-57); the environment prerequisite of §24.26 (c), measured by the CT (pre-review 3 F-63) | DL-16 |
| 16 | S17 | Note and outcome per agenda item | 2 (estimate) | S28 (its failure path's 404 for a caller who cannot view the meeting) | DL-17 |
| 17 | S18 | Mandatory agenda items for quality-record types | 1–2 (estimate) | S17 (for S18-5), S15 (type commands audited), S14 (switch flip), S25 (agenda ordering on create and follow-up) | DL-18 |
| 18 | S26 | Preparation tasks on the create form (never a block) | 2 (estimate) | S25 (same create block and form); S28 (each line goes through the guarded `CreateTaskFromMeetingCommand`, and retries rely on S28-10) | DL-26 |
| 19 | S27 | Required and optional attendees with agenda presenter and time box | 2 (estimate; 1–2 before fix round 5, which adds the organizer row on reassignment and its audit move, review 06 F-36; the role change's transaction that writes the meeting and its race row, review 09 F-57, fit in the 2) | S25 (agenda lines on the form; the audit carrier for `ReassignMeetingOrganizerCommand`); S16 (S27-3, Q19; S27-9 uses S16-8's transactions); S18 (`UpdateAgendaItemCommand` already on path `a`); S28 (write guard for the new role change) | DL-27 |
| 20 | S19 | Main type and subtype default fields (backend) | 2 (estimate) | S15 (type create/update already on path `a`); S28 (S19-10 adds two classes to S28-2's exception list; pre-review 2 F-49) | DL-19 |
| 21 | S20 | Type screens and grouped type picker | 2 (estimate) | S19; S15 and S18 if their fields are to be shown | DL-20 |
| 22 | S21 | Daily frequency and series title template | 1–2 (estimate) | S25 (follow-up command on path `a`; the sweep calls it); S28 (S21-6's `created-unchained` outcome comes from S28-11's fallback) | DL-21 |
| 23 | S22 | Create-form auto-fill of the other fields | 1–2 (estimate) | S25, S18, S19, S20, S21 (shared title renderer) | DL-22 |
| 24 | S23 | Repeat on create | 2 (estimate) | S21, S22; S28 (adoption applies `MeetingWriteAccess`, S23-8) | DL-23 |
| 25 | S24 | One-off type catalogue importer | 1–2 (estimate) | S19, S20 (S15 and S18 for the flags it imports). The real import run also waits on the task-type catalogue load (MOD-0024, Dalga 2) and on the QA process owner's name (§5.7). | DL-24 |

**Total: about 29 to 36 prompts (estimate)**, unchanged by fix round 9 (pre-review 3): its test rewrites and rows
fit in S25's 1–2 and S15's 4–5, and its other changes are text; it was 28 to 33 before fix round 8, 27 to 33 before fix round 7, 27 to
32 before fix round 6, 25 to 30 before fix round 5, and 23 to 27 after "ekle-uc". **After fix round 8** the total is
the exact sum of the cells: S28 goes from 3–4 to 4 (+1 at the low end, review 09 F-56), S25 from 1 to 1–2, S15 from 4
to 4–5 and S16 from 1 to 1–2 (+1 at the high end each, review 09 F-55, F-54 and F-57). S27's part of F-57 fits in
its 2. If Q27 is answered B, one more slice of about 3 to 4 prompts is added (32 to 40). **After fix round 7** the total
was the exact sum of the cells: S15 went from 3–4 to 4 (+1 at the low end, pre-review 2 F-46, F-48, F-52 and F-53).
S19-10 (F-49) fits in S19's 2, the review-meeting rows of S16, S18 and S25 (F-51) fit in their slices, and the Q28 test
variants fit in the slices that own the rows. **After fix round 6** the total was again the exact sum of the cells:
S15 went from 3 to 3–4 (+1 at the high end, pre-review 1 F-38, F-40, F-43 and F-45). The importer's stamp call (F-39)
fits in S24's 1–2 and the command-generated id (F-42) in S25's 1. S28 adds about 3 prompts. After review 03 the total was the sum of the cells above, 25 at the low end and 30 at the high end: S28 is now 3 rather than
2–3, and the earlier low end of 25 was one more than its cells added up to. **After fix round 5 the total is about
27 to 32 prompts (estimate)**, again the exact sum of the cells: S15 goes from 2 to 3 (+1 at both ends), S27 from 1–2
to 2 (+1 at the low end) and S28 from 3 to 3–4 (+1 at the high end). Why
this order differs from §5.7's order:
- S28 comes first because it closes a security hole that exists today for every meeting (review 01 F-1), and the
  meetings side of BL-541, which the work list puts **before use** (A3).
- S13 and S14 follow because the short list puts them **before use** (A7, A4), and S14's switch lets the honest
  text ship before the effects it describes.
- S25 comes third (owner "ekle-uc"). Invitations already go out at create, and today they carry no agenda; S25 needs
  nothing from the type model.
- S15 to S18 are the five pre-load items in the manager's order.
- S26 and S27 follow the pre-load items, so the manager's binding five are not delayed. The owner may move them
  earlier.
- S19 to S24 follow "type model → auto-fill → catalogue load" from §5.7 rows 3 and 4.

For the 10 January 2027 release, S29 to S37 run directly after S28. S13 and every slice after it keep their relative
order and follow; positions named in the list above ("S25 comes third") are those of the R1 order. Inside that order, any slice whose "Depends on" cell is empty may be pulled forward. After review 01 F-5 and review
02 F-16, the cells name every dependency that a slice's audit, ordering or failure-path rule relies on, so an empty
cell really is empty. The slice
texts are §24.8 to §24.19 (S13 to S24), §24.28 to §24.30 (S25 to S27) and §24.31 (S28).

**S29 to S37 (R2): lanes, hours and what is cut if time runs out.** The estimates of these slices are in **hours**
("author / reviewer"; \* = the reviewer gave no number and the author's is written). The prompt total above covers S13 to
S28 only. S29 can run beside the others and finishes before S33 starts. All slices except S29 write the same files
(`MeetingCommandHandlers.cs`, `Meetings/form.js`, `MeetingModels.cs`, the language files): they run in **one lane** (R3: the work of R3, S33's screen half and S25 included,
runs in the two lanes of "R3 sırası" below). Every
slice with a web test also needs permission 4 of §24.42 (first in S30).

| Work | Author | Reviewer |
|---|---|---|
| S28 (four steps) | 14–22 | 14–22 |
| S29 | 3–5 | 4–6 |
| S30 | 5–7 | 5–8 |
| S31 | 4–7 | 4–7 |
| S32 | 2–3 | 2–4 |
| S33 | 5.5–9 | 7–9.5 |
| S34 | 2–3 | 2–3 \* |
| S35 | 3–5 | 4–6 |
| S36 | 3–5 | 3–5 |
| S37 | 2–4 | 2–4 \* |
| **Nine new slices** | **29.5–48** | **33–52.5** |
| **S28 and the nine** | **43.5–70** | **47–74.5** |
| Pack work (this revision included) | 6–12 | no number given; 6–12 written |
| **Total** | **49.5–82** | **53–86.5** |

These numbers were made before S28 closed and still include S28's full estimate; what was left of S28 was not measured.
A second review (of version 2 of the slice texts), counting the added tests (+5–9 hours), put the nine slices at
**38–61.5** and the total at **58–95.5**; it gave no per-slice numbers, and neither the table above nor the cut table
below was recalculated to it. The extra test adaptations, the calendar counter and the acceptance lines S35-7 to S35-9,
S37-5 and the repository path of S33-6 are not in the table. S29-6 to S29-8 are in no estimate. Waiting for the order of
the calendar file in S31 is calendar time, not agent time; it was not measured. Manual mail trials are not in any total.
**The middle of every total estimate is above 60 hours:** some work will very probably move past 10 January.
The fixes of the review of `dfa344a1…` add work that no number above holds (the transaction's failure and the per-reader
calendar file in S35, the failed-read states in S31 and S36, the added-row delete in S37, the warnings in S33 and S34):
the author's estimate is 2 to 4 hours more, not reviewed.
**The reviewer's estimate** (review of `b9ebe137…`, made before the rows that round added): 3 to 6 hours more (S35
1.5–2.5; S31 and S36 0.5–1.5; S33 and S34 0.5–1; S37 0.5–1), a total of about 61–101.5 instead of 58–95.5. An estimate,
not a measurement; the numbers above are left as they are.

**If time runs out** (each line is added to the one before):

| Cut order | What is cut | Gain, high end (author / reviewer) | Remaining A | Remaining with pack work | What the user lives with | Owner yes needed |
|---|---|---|---|---|---|---|
| — | nothing | — | 70 / 74.5 | 82 / 86.5 | — | — |
| 1 | S35 (gain without what the two reviews added to it) | 5 / 6 | 65 / 68.5 | 77 / 80.5 | S35 is not delivered: no reset on a time change and no file per reader | **yes** (decision 2) |
| 2 | the response bar of S31 | 3 / 3 | 62 / 65.5 | 74 / 77.5 | no response bar on the detail page; closing at the end stays | no |
| 3 | S34's carrying of the people | 2 / 2 | 60 / 63.5 | 72 / 75.5 | a follow-up does not carry the people (the invitation result rule stays) | no |
| 4 | the "Publish saves first" part of S36 | 2 / 2 | 58 / 61.5 | 70 / 73.5 | no "Publish saves first": the user saves the draft by hand before publishing | no |
| 5 | S36's "not started" check | 1 / 1 | 57 / 60.5 | 69 / 72.5 | no "not started" refusal on publish | **yes** (decision 13) |
| 6, last | S32 | 3 / 4 | 54 / 56.5 | 66 / 68.5 | no clickable link on the detail page | **yes** (decision 9) |

A cut item joins the later scope of the January draft, after its work that re-opens a cancelled record. **Not cut:** S28,
S30, the button part of S31, S33 and the invitation result rule, S37, S29, and S36's empty-minutes and textless-decision
rules. **R3 [K4]:** the owner agreed on 28 December that S35 is done only if time remains; S34 and S37 are looked at again
on 31 December.

**R3 sırası ve onaylı dilimlerin değişen satırları** (B1 §4). R3'ün işlerinde sıra budur; yukarıdaki R1 ve R2 sırası öteki dilimler için kalır.

| Şerit | Sıra | Bağlılık |
|---|---|---|
| A Liste ve Form | S52 → S38 (önce form, rapor, menü, Türler ve Seriler; sonra Toplantılar listesi) → S39 → S33 ekran → S25 | Toplantılar listesi S53 P1'i bekler |
| B Sunucu ve ortak | S53 P1 → S43 → S50 P1 → S53 P2 → ortak gündem satırı 1 → S39'un açılış listesinin sunucu yarısı | S43 ve S50 P1 aynı dosyaya yazar, sırayla gider; açılış listesinin sunucu yarısı S53'ün `QH/MeetingQueryHandlers.cs` değişikliğinden sonradır |

- Ortak dosyada aynı anda tek yazar vardır. `CH/MeetingCommandHandlers.cs`, S25 başlayana kadar B şeridinindir; `V/Details.cshtml`
  A şeridinindir. `J/index.js` ve `J/calendar.js` hep A şeridinindir (P2'nin düğme satırı da).
- `PA/MeetingModels.cs` ve `QH/MeetingQueryHandlers.cs` tek yazar sırasıyla yazılır: S53 P1 → S38'in yanıt alanı [K21] → S53 P2 →
  S39'un açılış listesi.
- **Birleşme noktaları.** A şeridi Toplantılar listesine başlamadan S53 P1'in denetlenmiş commit'ini alır; S53 P2'den önce B şeridi S38'in
  commit'ini alır. A şeridi B'nin denetlenmiş commit'ini şu işlerden önce yeniden alır: P2'nin düğme satırı (S53 P2), S39'un açılış listesi
  ekranı, S33'ün ekranı (S43) ve S25 (S43, ortak gündem satırı). P2 kesilirse sıra P2'siz sürer. Kule yapar, yalnız yerelde, ilgili testler yeşilken; ikinci şerit sözüyle birlikte istenir.
- **Taban `256547923`'tür** (S33 P1'in ucu; S31 ve S32 içindedir). S36 beklenmez: dört ekran dosyası iki dalda aynıdır ve bu parça
  tutanağa yazmaz. Bu yüzden iki yerel dalın birleştirilmesi (Ek B [K20]) **bu parçanın başlama koşulu değildir**; S36 ile sonraki
  birleşme `PA/MeetingModels.cs`, `J/api.js`, `V/_IndexL10n.cshtml`, resx dosyaları ve
  `MeetingReadVersionRaceMongoTests.cs`'te çakışabilir.
- **S25, S43 ile ortak satırın 1. parçasını bekler;** S33'ün ekran yarısı S43'ün kararını bekler (S33-8'in durum sayısı değişir).
  Sahip [K10]'a evet dedi (28 Aralık); ikinci onaylayanın yanıtı gecikirse ya da "hayır" olursa beklenmez: S33'ün ekranı dört durumla öne geçer, S25 bugünkü tekrar kuralını kullanır ve sırası ölçülür. (R4: yanıt geldi, evet; §24.46.2. Bu yedek yol kullanılmaz.)
- B şeridi S53 P1 ile başlar ([K18] "evet"). S43 ve S50 P1'in beklediği ikinci onaylayan yanıtı geldi: evet (§24.46.2).
- Şerit sayısı ve sohbet açma bu ekin konusu değildir; ayrı sahip sözüdür.

| Dilim (`Paket`) | Değişen satır | Kaynağı |
|---|---|---|
| S25 (§24.28) | Komut fabrikası S43'ün "geçerli kayıt" kuralını kullanır [K10]. Gündem kartı oluşturma formunda sol sütunda "Ne zaman" ile "Açıklama" arasındadır. **Tür değişince yalnız eski türden gelen ve dokunulmamış maddeler değişir**; elle yazılan ya da düzeltilen kalır, soru sorulmaz (paketteki S25-1'in "the form asks before replacing it" cümlesinin yerine geçer). Satırlar ortak satırın 1. parçasıyla çizilir. Ekleme kutusunda yazılı kalan madde Kaydet'te eklenir (S25-E5). Kart açıklaması: "Tür seçince o türün gündemi buraya gelir. Kendi yazdığınız maddeler silinmez." (S25-E7, yedi dil). **Düzenle sayfasında gündem bu parçada yoktur** (Ek B [K13], süre kalırsa); paketteki "On Edit, the list is not shown" cümlesi o zamana kadar geçerlidir | S39, ortak satır 1, S43 |
| S33 ekran (§24.36) | S43 onaylıysa S33-8 iki durumdur (§24.54.1) [K10]. Katılımcısız kayıttan sonra bir kez "davet gitmedi" bildirimi çıkar; S33-10'un "A meeting with no attendees mentions no invitation" cümlesi buna göre değişir [K30]. **S33 P1 (sunucu yarısı) yerelde yazıldı ve denetlendi** (`256547923`; ana dalda değil); ekran yarısı [K10]'dan sonra yazılır. P1'in pakete eklenecek metni: (1) postadan önceki "hâlâ katılımcı mı" karşılaştırması katılımcı satırının kimliğiyle yapılır; (2) ekleme yarıda kalırsa hata yolunda tek uyarı satırı yazılır (yalnız sayı ve kod; kişi, başlık ve hata metni yok); (3) bilinen sınırlar (§24.54.5). Ekran yarısı Oluştur'da `J/meeting-form.js`'e, Ayrıntı'da `J/form.js`'e yazar; davet sonucunu yazan ortak betik ikisinden önce yüklenir. Kişi aramasının yetkisi (S33-7, Ek B [K16]) bu ekte değişmez | S39, S43, S52 |

- S25-E5 sabotajı: kutu okunmaz → kırmızı. S25-E7 sabotajı: açıklama kaldırılır → kırmızı.

**R3 saatleri** (B1 §9). Saatler tahmindir: iş metni, inceleme, kod ve denetim içindedir; test sırası ve karar beklemesi değildir.

| İş | Alt | Orta | Üst |
|---|---|---|---|
| S52 form betiğini ayırma | 1,5 | 2 | 3 |
| S38 Liste, süzgeç, durum | 17,5 | 22,8 | 28 |
| S53 P1 sayfalı listenin sunucu yarısı | 8 | 10,75 | 13,5 |
| S53 P2 Excel, CSV, Yazdır ve PDF | 2,5 | 3,2 | 4 |
| S39 Form sırası ve süre (açılış listesi ve "zaten yapıldı" anahtarı [K31] +2–3,5 ile) | 13,75 | 17,85 | 22 |
| S50 P1 kişiyi yeniden çıkarma | 3,5 | 4,5 | 5,5 |
| S43 iptal edilenin yerine yenisi | 3,75 | 4,6 | 5,5 |
| Ortak gündem satırı 1 | 1,75 | 2,4 | 3 |
| S25 oluştururken gündem | 3,25 | 4 | 4,75 |
| S33 davetin ekranı | 2 | 3 | 4 |
| **Toplam** | **57,5** | **75,1** | **93,25** |

Dört küçük form parçası [K4] "süre kalırsa"dır (sahip evet dedi, 28 Aralık); onlarsız S39 1,5–3 saat (orta 2,25) düşer ve orta toplam 72,85 olur. S43 yapılmazsa orta toplam 70,5'tir. S53'ün saatleri kaba tahmindir. [K30]'un 0,25–0,5 saati toplamda yoktur. Gönderme,
dal birleştirme, tam koşu sırası ve inceleme ret turları toplamda yoktur. S52, S33'ün ekranı ve ortak paylar kaba tahmindir.

**R4 sırası ve saatleri.** B şeridi: S53 P1 → S43 → S50 P1 → S39'un açılış listesinin sunucu yarısı; S53 P2 (R4.1) hiçbir dilimi
beklemez: güncel ana daldan ayrı dalda yazılır ve kendi PR'ıyla girer; aynı dosyalara yazan işler onun denetlenmiş commit'ini aldıktan sonra o dosyalara dokunur, onlar önce commit'lendiyse birleştirmeyi kule yapar. R3 sırasında "S53 P2" geçen cümleler S53 P3 içindir; bu adımı bağlamaz, `J/index.js`'teki `exportPermitted` satırını S53 P2 yazar. Ortak gündem satırı A şeridindedir (aşağıda) ve kendi PR'ıyla ana dala girer; R3 sırasının onu B şeridinde sayan cümleleri bu sürümde geçerli değildir.
S36 → S51 → S37 P1 → P2 → P3 → P4 → P5. S51 başlamadan S36 dalı, Liste/Form şeridinin son denetlenmiş commit'iyle (S33 P1 dahil) yerelde birleşir (ayrı söz).
Ayrıntı sayfasının ve Tutanak'ın dosyalarında aynı anda tek yazar vardır. **İlk sürümde sıra (§24.60; şerit adı değil, bağımlılık bağlar):** S52 → S38'in Oluştur,
Düzenle ve Ayrıntı yarısı → (S53 P1 de bitince) S38'in Toplantılar listesi → tablodan yanıt → S39 → S33 ekran → S25. Ortak gündem satırı hiçbirini beklemez,
S25'ten önce biter. S43, S53 P1 ile aynı anda yürüyebilir; `API/Controllers/MeetingsController.cs`'e yalnız S53 P1'in denetlenmiş commit'ini aldıktan sonra yazar.
**Ortak yazılan dosyalar:** `CH/MeetingTaskBridgeCommandHandlers.cs` için sıra S43 → S51 → S37 P3'tür. `J/task-from-meeting-dialog.js`, `PA/MeetingModels.cs` ve
`QH/MeetingQueryHandlers.cs` dosyalarına S38, S39, S25, S51 ve S37 tek tek yazar; son ikisinde ilk yazan S53 P1'dir. S50 P1, S53 P1'in denetlenmiş commit'ini
almadan depo dosyalarına yazmaz. R3 sırasının "S53 P1 → S38 → S53 P2 → S39" cümlesi bu sürümde geçerli değildir. Sıradaki iş, önceki işin denetlenmiş commit'ini almadan bu dosyalara dokunmaz. Yukarıdaki R3 sırasının "önce form, rapor, menü,
Türler ve Seriler" cümlesi bu sürümde geçerli değildir. S38'in ve bildirimlerin saatleri iki sürümün toplamıdır, ayrıca bölünmedi.

| İş | Saat (kaba tahmin) |
|---|---|
| S51 | 6–10,25 |
| S37 P1 ekleri (sürüm denetimi, fark, eski sürüm, pencere cümleleri) | 4,5–7,25 |
| S37 P2 Notlar | 3–5,5 |
| S37 P3 Kararlar ve karardan görev; görev satırı ayrıca 1–2 | 2,75–4,75 |
| S37 P4 Katılım | 3,5–4,75 |
| S37 P5 Toplantı Bilgileri kartı | 0,5–1 |
| S38 ve S39 ekran ekleri (§24.58) | 3,75–7 |
| Bildirimler (S38 P2); geçmiş çizgisi (ortak parça ve S37 P1); telefonda ikinci düğme çifti (S37 P3, S38 P2) | 7–10,75 |
| S53 P2 kapatma | 1,5–3 |
| **Toplam** (görev satırı dahil) | **33,5–56,25** |

Saatler R3 tablosuna eklenir; R3'ün "S53 P2" satırı (2,5 / 3,2 / 4) düşer. Gönderme, birleştirme, test sırası ve ret turları yoktur.

### 24.8 S13 — Page help and Meetings tour

**Status: draft / not approved.** UXH-001 §2, §5, §6; work list A7.

**What the user gets.** The "?" panel on the seven meeting pages explains what the page is for, who uses it and how
(steps), with links to related pages. A guided tour runs on the Meetings list and on the meeting detail page.

**Files / areas.** `frontend/Diten.Web/Resources/PageHelpResource.{en,tr,fr,es,zh,ar,ru}.resx` ·
`frontend/Diten.Web/Services/Help/PageHelpCatalog.cs` (related pages, step icons) ·
`docs/roadmap/backlog/page-help-ledger.md` (remove the rows `MEETINGS`, `MEETINGCREATE`, `MEETINGDETAIL`,
`MEETINGEDIT`, `MEETINGTYPES`, `MEETINGSERIES` and `MEETINGREPORT`, which are lines 134 to 140 at `826150ef4`, and
lower the header "kiracı" ceiling by 7) · `wwwroot/assets/js/shared/diten-tour-catalog.js` ·
`Views/Meetings/Index.cshtml`, `_Filter.cshtml`, `Details.cshtml` (`data-tour` marks), and
`wwwroot/assets/js/Meetings/index.js` only if a target is drawn by script.

**Help content outline (English step titles; the implementer writes the full text in 7 languages):**

| Page code | Purpose (gist) | Steps (titles) | Related (only if the reader can open it) |
|---|---|---|---|
| `MEETINGS` | Meetings you organize or attend; every meeting with "View All Meetings" | Find a meeting · Switch to the calendar · Answer invitations · Create a meeting · Open a meeting | `MEETINGTYPES`, `MEETINGSERIES`, `MEETINGREPORT`, Task Center |
| `MEETINGCREATE` | Schedule a meeting and invite people | Choose the type · Set the time · Invite people · Place or link (a Teams or Meet link goes into the calendar invite) · Save | `MEETINGS`, `MEETINGTYPES` |
| `MEETINGDETAIL` | Run one meeting: agenda, attendees, tasks, minutes, follow-up | Agenda · Attendees and answers · Open a task from the meeting · Write the minutes · Schedule the follow-up | `MEETINGS`, `MEETINGREPORT` |
| `MEETINGEDIT` | Change time, place or people (attendees get a change e-mail) | Change the time · Change place or description · Cancel instead of delete | `MEETINGDETAIL` |
| `MEETINGTYPES` | What a meeting type sets (agenda template, default action task type, flags) | Create a type · Agenda template · Default action task type · Flags (with S14's honest note) | `MEETINGS` |
| `MEETINGSERIES` | Recurring meetings generated ahead of time | Create a series · Frequency and lead time · Follow-up chaining · Background generation (needs the background job, BL-536) | `MEETINGS`, `MEETINGTYPES` |
| `MEETINGREPORT` | Attendance, decisions and open or overdue actions for a period | Choose the period · Read the tiles · Decisions · Action register · Export (a snapshot, not a controlled copy) | `MEETINGS` |

**Tours (UXH-001 §5; "Toplantı" is one of the five flows):**

| Tour key | Version | `data-tour` targets (in order) |
|---|---|---|
| `MEETINGS` | 1 | `mt-create`, `mt-view-switch`, `mt-filter`, `mt-invites`, `mt-list` |
| `MEETINGDETAIL` | 1 | `mtd-agenda`, `mtd-attendees`, `mtd-add-task`, `mtd-minutes`, `mtd-follow-up` |

This uses two page tours for one flow. That is the same pattern as Time (`MYTIMESHEET` + `TIMEAPPROVALS`).

**Acceptance criteria**
- [ ] S13-1 — `Help.{KOD}.Purpose`, `.Audience`, `.Step{n}` and `.Step{n}Title` (1 ≤ n ≤ 5, no gaps) exist for the
      seven codes in all 7 `PageHelpResource` files, and the key sets are equal across languages.
- [ ] S13-2 — The seven ledger rows are removed and the header ceiling is lowered by exactly 7 (246 → 239 at
      `2904f4029`; recompute against the slice's own base). `tests/page-help-ledger.test.js` is green.
- [ ] S13-3 — For every related page written in `PageHelpCatalog`, `Help.{KOD}.Related.{REL}` exists in 7 languages.
      A related page the reader cannot open is not shown (menu permission rule).
- [ ] S13-4 — `diten-tour-catalog.js` registers `MEETINGS` and `MEETINGDETAIL`. Every target exists in the page
      markup (`tests/diten-tour-targets.test.js` green), and `Tour.{CODE}.Step{n}.Title|Text` exist in 7 languages.
- [ ] S13-5 — For a reader without `platform.meetings.create`, the tour skips the `mt-create` step without an error.
      Measured in the browser with a read-only user.
- [ ] S13-6 — No help sentence describes behavior that is not in the code at the slice's base commit. For example,
      `MEETINGCREATE` does not say the agenda is set on the form until S25 lands. The reviewer checks each step against
      the page.
- [ ] S13-7 — The help code that the minutes editor page (`/Meetings/{id}/Minutes`, which has no manifest page code
      today) resolves to is measured and written in the slice report. If it is `MEETINGDETAIL`, that text contains a
      minutes step.
- [ ] S13-8 — The module tour's owner checklist has three lines: Enter saves, the "?" text is right, and the tour
      runs end to end (UXH-001 §6).

**Failure paths.** A language missing → the RESX parity test is red. A target removed from the markup → the tour
target test is red. A denied page → no help and no tour (`CurrentPage.MarkAccessDenied`).

**Tests.** The existing guards (`page-help-ledger`, `diten-tour-targets`, `help-panel-v2`, RESX parity). Sabotage:
delete one `data-tour` mark, then the tour target test goes red. Delete one `Help.MEETINGS.Step3Title` in `ar`, then
parity goes red. Restore both and they go green.

**L10n.** 7 languages: `PageHelpResource` only. **Permissions:** none new. **Tenant isolation:** not applicable
(static text). **Depends on:** nothing. **Estimate:** 2 prompts (text and catalog; tour, marks and l10n review).

### 24.9 S14 — Honest display of the type flags

**Status: draft / not approved.** Pre-load item 4 (§5.7). Work list A4.

**What the user gets.** The type screen, the meeting detail page and the minutes editor say plainly which flags
work today. "Attendance mandatory: not yet enforced" (until S16). "Quality record: recorded only — mandatory agenda
items not yet enforced; the retention rule (§22 D5) is not active" (the first half until S18, the second half stays).
"E-signature required: not yet active — these minutes are not electronically signed; the e-signature service
(MOD-0022) is not connected to minutes." The module claims no regulatory compliance anywhere.

**Files / areas.** New `Features/Meetings/Services/MeetingCapabilities.cs`, which holds one static set of four
booleans: `AttendanceMandatoryEnforced`, `MandatoryAgendaEnforced`, `RetentionRuleActive` and `ESignatureConnected`,
all `false`. `MeetingModels.cs` adds a `Capabilities` object to `MeetingTypeDto`, `MeetingTypeLookupItemDto` and the
meeting detail DTO. Also `Views/Meetings/MeetingTypes/_Form.cshtml`, `_DataTable.cshtml`, `types/*.js`,
`Views/Meetings/Details.cshtml`, `MinutesEditor/Index.cshtml`, and the resx sets (MeetingTypes, MeetingsIndex,
MinutesEditor) in 7 languages.

**Acceptance criteria**
- [ ] S14-1 — The type endpoints and the type lookup return a `capabilities` object read from `MeetingCapabilities`.
      No JS or Razor file hard-codes an effect state (source scan).
- [ ] S14-2 — With all four switches `false`: the type form shows a "not yet active" note next to each of the three
      checkboxes, and the type list shows a "not active" badge on each flag that is ticked but not enforced.
- [ ] S14-3 — The detail page and the minutes editor of a meeting whose type has `RequiresESignature = true` show
      "E-signature: not yet active — these minutes are not signed", and no "signed" or "verified" badge exists in any
      Meetings view.
- [ ] S14-4 — No Meetings resx string in any of the 7 languages contains `Part 11`, `21 CFR`, `Annex 11` or a
      "compliant" claim about signatures (source scan test with a word list per language).
- [ ] S14-5 — Setting one switch to `true` in a test changes the rendered text without any other edit (one C#
      mapping test and one JS test, each fed both states).
- [ ] S14-6 — The three checkboxes stay editable by `types-manage`, so QA may pre-set flags. Saving them changes no
      behavior beyond what the switches state.

**Failure paths.** A response without `capabilities` (an older API) → the UI shows "not yet active". It never falls
back to "active". Without `types-manage` → no type pages (403, UAS-001). The note on the detail page is shown to
anyone who may view the meeting.

**Tests.** C# mapping test; JS state test; resx word scan. Sabotage: render the e-signature note from a hard-coded
`false` in JS, then the switch test is red. Add "Part 11" to one resx, then the scan is red.

**L10n.** 7 languages: about 8 new keys. **Permissions:** no change. **Tenant isolation:** the capabilities are
global constants with no tenant data. **Depends on:** nothing. S16 and S18 each set their own switch to `true` in
their own slice. **Estimate:** 1 prompt.

### 24.10 S15 — Confidential meeting type

**Status: draft / not approved.** Pre-load item 1 (§5.7). Plan §5.4 ("yalnız meşgul"). Needed before the HR
one-to-one subtype is used (work list B5: "İK birebiri kullanılacaksa A'ya çıkar").

**What the user gets.** A type can be marked **confidential** (for example HR One-to-One). Its meetings are visible
only to the organizer and the attendees. A "View All Meetings" (`read-all`) holder who is neither does not see them
in the list, detail, minutes, report or export, and not as a task's related record. Stored invite e-mails carry the
subtype name, not the meeting title. A recurring series of a confidential type is visible on the Series page only to
its organizer and attendees, not to every `series-manage` holder (S15-13, pre-review 2 F-46).

**Files / areas.**
- `Domain/Entities/Meetings/MeetingType.cs` (`IsConfidential`) and `Meeting.cs` (`IsConfidential`).
- `MeetingModels.cs`.
- `MeetingCommandHandlers.cs`: `MeetingEligibility.CanView` gains the effective-confidential input, and
  create/update apply the snapshot rule (R1-D5).
- `MeetingQueryHandlers.cs`, `MeetingReportQueryHandlers.cs` (report and export).
- `RecordLinks/MeetingRelatedRecordResolver.cs`. S28 already gives it the caller and the `CanView` check; S15 only adds
  the confidential input.
- `Handlers/CommandHandlers/MeetingFollowUpCommandHandlers.cs` (S15-10).
- `Infrastructure/Services/MeetingInviteMailer.cs` and `Services/MeetingIcsBuilder.cs` (title input for every mail
  that `BuildVariables` feeds).
- Type create/update validators; type and meeting views and JS (checkbox; lock badge); resx in 7 languages.
- **Type stamp (S15-11, review 06 F-34):** `MeetingTypeCommandHandlers.cs` (`UpdateMeetingTypeHandler` gains
  `IPlatformTransactionExecutor` and `IMeetingRepository`); `Domain/Repositories/IMeetingRepositories.cs` and
  `Infrastructure/Persistence/Repositories/MeetingRepositories.cs`: a session overload of
  `IMeetingTypeRepository.UpdateAsync` and a new `IMeetingRepository.MarkConfidentialByMeetingTypeIdAsync(session,
  meetingTypeId)` (one `UpdateMany`, see S15-11). The stamp is one new shared method,
  `Features/Meetings/Services/MeetingTypeConfidentialityStamp.cs` (to be written), which `UpdateMeetingTypeHandler`
  and the S24 importer both call inside their transaction (pre-review 1 F-39).
- **Type write guard (S15-11, review 09 F-54):** `MeetingType.cs` (`MeetingWriteToken`); a new
  `IMeetingTypeRepository.ClaimForMeetingWriteAsync(session, meetingTypeId)` (one `UpdateOne` with `$set` of a fresh
  token, returns false for a missing or deleted type) and a session overload of `GetByIdAsync`; a session overload of
  `IMeetingRepository.FindByIdempotencyKeyAsync` and of `CreateAsync`; `CreateMeetingHandler` and
  `UpdateMeetingHandler` gain `IPlatformTransactionExecutor` (all to be written; none exists today: the only
  meeting-side session methods are `IMeetingRepository.GetByIdAsync` and `UpdateAsync`,
  `MeetingRepositories.cs:142-148, 183-185`). Existing and unchanged, named so they can be found (pre-review 3): the
  executor `services/Diten.Platform/src/Diten.Platform.Infrastructure/Persistence/PlatformTransactionExecutor.cs`, its
  interface `IPlatformTransactionExecutor` and `PlatformTransactionUnavailableException` in
  `services/Diten.Platform/src/Diten.Platform.Domain/Repositories/IPlatformTransactionSession.cs`, and the test probe
  `services/Diten.Platform/src/Diten.Platform.Infrastructure/Persistence/IPlatformTransactionFaultProbe.cs` (the race
  rows use its `BeforeCommitAsync`; S16-8 and S27-9 run their transactions through the same executor).
- **Confidential read audit (S15-12, review 06 F-37):** `MeetingQueryHandlers.cs` (`GetMeetingByIdHandler`,
  `GetMeetingMinutesHandler`, `GetLinkedTasksHandler`), the read-audit writer that Q26 decides, `MeetingModels.cs`
  (reason code `MEETING_CONFIDENTIAL_READ_NOT_RECORDED`), the reason-code bridge in 7 languages.
- **Withheld content (S15-12, pre-review 1 F-38):** `MinutesCommandHandlers.cs` (`SaveMinutesDraftHandler`,
  `PublishMinutesHandler`, `CorrectPublishedMinutesHandler`), the replay branch of `CreateMeetingHandler`,
  `MeetingModels.cs` (`ContentWithheld` on `MeetingDto` and `MeetingMinutesVersionDto`), `MeetingReportQueryHandlers.cs`
  and S28-6's `Services/MeetingReportExportPlaceholders.cs` (the new placeholder `MEETING_CONFIDENTIAL_CONTENT` in 7
  languages).
- **Follow-up dialog (S15-10, pre-review 1 F-45):** `MeetingModels.cs` (`MeetingDto.CallerIsParty`, set by
  `GetMeetingByIdHandler`; `MeetingTypeLookupItemDto` gains `IsConfidential`, today it carries only `Id`, `Name` and
  `AgendaTemplate`, `MeetingModels.cs:325`), `wwwroot/assets/js/Meetings/follow-up-dialog.js` (the type filter, and
  the title it sends when the field is left empty, pre-review 2 F-53) and `frontend/Diten.Web/tests/meetings-follow-up.test.js`.
- **Series visibility (S15-13, pre-review 2 F-46):** `MeetingQueryHandlers.cs` (`GetMeetingSeriesListHandler`,
  `GetMeetingSeriesByIdHandler`), `MeetingSeriesCommandHandlers.cs` (`UpdateMeetingSeriesHandler`,
  `DeleteMeetingSeriesHandler`; they gain `ICurrentUserContext`, and the delete handler gains `IMeetingTypeRepository`),
  and one new `Features/Meetings/Services/MeetingSeriesVisibility.cs` (to be written; one public static type) that
  all four call. `IMeetingSeriesRepository` and `GenerateDueMeetingSeriesHandler` do not change.
- Audit: `CreateMeetingTypeCommand`, `UpdateMeetingTypeCommand` and `UpdateMeetingCommand` move to path `a`.
  `CreateMeetingCommand` is already on path `a` from S25, and S15 adds the names-only rule for confidential meetings
  (S15-7, pre-review 1 F-40). Each command becomes its own file under `Commands/` if moving it out of the bundled file is needed to add the
  interfaces. Their lines are removed from `tests/architecture/audit-ledger/Diten.Platform.md` (§25).

**Acceptance criteria**
- [ ] S15-1 — `MeetingType.IsConfidential` (default `false`) can be set through type create/update under
      `types-manage`. Rows written before R1 read `false`.
- [ ] S15-2 — `Meeting.IsConfidential` = the subtype's flag at create. On `UpdateMeeting`, it becomes
      `effectiveOld OR newType`, where `effectiveOld` = the stored flag OR the **old** type's current flag (pre-review
      2 F-48). Today `UpdateMeetingHandler` reads only the new type and writes only `MeetingTypeId`
      (`MeetingCommandHandlers.cs:250, 263-268`), so S15 adds a read of the old type when the type changes. When the
      type changes, the update runs in one Platform transaction that writes the **new** type's document first (the
      type write guard of S15-11, review 09 F-54), reads both types' flags there and replaces the meeting under the
      request's `ExpectedVersion`. Why the old type's flag: a meeting stored `false` under a confidential type is
      confidential only through its type; with the stored value as the old value, moving it to a non-confidential
      type would write `false` and expose it to `read-all`, and the closing stamp would not reach it, because it only
      stamps meetings still of the type (S15-11). Since F-54 no guarded path stores such a row (the F-43 race is
      closed), so this rule is a backstop for a row a data repair left. No command in R1 lowers the flag (unit test
      over all meeting write handlers).
- [ ] S15-3 — The effective flag (`Meeting.IsConfidential || currentType.IsConfidential`) is an input of the single
      predicate `MeetingEligibility.CanView`. When it is true, view is granted only to the organizer or an attendee.
      `read-all` and the `IsPlatformActor` shortcut do **not** grant it (Q3). A non-participant gets **404** on
      `GET /{id}`, `/{id}/minutes` and `/{id}/tasks`, the meeting is absent from `GET /` and the calendar view, and
      the follow-up title comes back as `null`. Because S28's write guard calls the same predicate, the same
      non-participant also gets **404 on every write** S28 lists (update, cancel, reassign organizer, add and remove
      attendees, agenda add, update, delete and reorder, minutes draft, publish and correct, follow-up, task from
      meeting, link existing task, and S27's role change once it exists), even when holding `read-all` and the write
      key.
- [ ] S15-4 — The report and export (§23) apply the same predicate. For that caller, tiles, attendance rate,
      decisions and the action register exclude those meetings, and export rows equal screen rows (the BL-346 rule).
      An action row of a meeting the caller can view whose **current** meeting is such a confidential meeting shows
      the placeholder, not its title (S28-6; review 02 F-12).
- [ ] S15-5 — Task side: S28 already drops a related meeting the caller cannot view. With S15, a confidential meeting
      is dropped for every caller who is not its organizer or attendee, `read-all` included, so neither title nor
      route is shown (same rule as a dangling link, §13). This is
      verified by reading the Task Center projection as a non-participant assignee of a meeting-born task. No file in
      `Features/Tasks/**` changes.
- [ ] S15-6 — For **every** mail of a confidential meeting that `MeetingInviteMailer.BuildVariables` feeds
      (`MeetingInviteMailer.cs:300-303`), the stored `NotificationDispatch.Subject`, `VariablesJson` and any
      `invite.ics` `SUMMARY` carry the **subtype name** in place of the meeting title. That covers invite, change and
      cancel, and also the **attendee-removed** (`:86-87`) and **organizer-changed** (`:100-102`) mails (review 01
      F-6). Each of the five is tested.
      Description and agenda are not sent today and stay unsent. `LOCATION` is kept (Q3). This is measured on the
      stored dispatch row, not on the template.
- [ ] S15-7 — **Names only on a confidential meeting (review 05 F-30; pre-review 1 F-40; wording corrected by
      pre-review 2 F-47).** AUD-001 §3 row 10 lets a change record carry **either** the before and after values **or**
      the changed field names (`audit-trail-standard.md:110`); its sentence "Bir alan değiştiyse adı yazılır, değeri
      değil" (`:112-114`) belongs to what a record must not carry (secrets, and personal data not needed to understand
      the event). R1 chooses names only for a confidential meeting; what a row of a **non-confidential** meeting
      writes is open question **Q28** (§24.25), and the non-confidential test row below follows its answer. On every
      §25 row that touches a meeting whose effective flag (S15-3) is true when the handler runs, a changed content
      field is written by **name only**: the record holds no value,
      before or after, of the meeting's `Title`, `Description` or `Location`, or of an agenda line's `Text`. It keeps
      the ids (`EntityId`, `MeetingId`, `AgendaItemId`, the user ids the command names), the counts, the
      `IsConfidential` value and the list of changed field names. This covers `CreateMeetingCommand`,
      `UpdateMeetingCommand` and `ScheduleFollowUpMeetingCommand` (S15), `UpdateAgendaItemCommand` and
      `DeleteAgendaItemCommand` (S18), and `AddAgendaItemCommand` (S27); each of those slices applies the rule to its
      own row. **How.** Confidentiality is a stored fact the command does not carry, so a content value reaches a
      record **only** through S25's carrier `MeetingAuditFacts`, written by a handler that has read the effective flag
      as false. A command never puts a content value into its own `GetAuditMetadata()`. A refused command (404, 409) and
      a command whose handler throws before it reads the flag therefore write no content value either. **Carrier
      fallback.** If the S25-7 measurement is red, no meeting row writes a content value for any meeting, confidential
      or not; the rows keep the ids and the changed field names (§25).
      Tests (through the real `AuditBehavior` and a recording `IAuditService`): `UpdateMeeting` on a confidential
      meeting changes `Description` and `Location`, and the serialized record contains `Description` and `Location`
      as names and neither the old nor the new text; `CreateMeeting` of a confidential subtype writes no `Title`
      value; the same update with `Title` changed as well, on a non-confidential meeting, writes what the Q28 answer
      says, field by field (A: the before and after values of all three; B: the three names only; C: `Description` by
      name, `Title` and `Location` as values), and the test asserts each of the three fields in that form. Sabotage: put `Description` into the
      command's own metadata, then the confidential row is red.
- [ ] S15-8 — Participants see everything as today, plus a localized "Confidential" lock badge on the list, detail
      page and calendar event. The personal calendar feed (`CalendarMeetingReader`, own meetings only) is unchanged.
- [ ] S15-9 — Binding rule for later surfaces (availability, another person's calendar; Dalga 8): a confidential
      meeting shows to a non-participant only as "busy" with start and end. R1 adds a **source-scan guard**: every
      reader of `IMeetingRepository` or `IMeetingAttendeeRepository` outside `Features/Meetings/**` must be on a
      reasoned allow-list. Today that list is `CalendarMeetingReader` (own), `GetMyWorkCalendarHandler`
      (`WorkAggregation/Calendar/GetMyWorkCalendarHandler.cs:27-28, 168`; the caller's own calendar, added after
      review 01 F-6), `MeetingGatewayAdapter` (own), `ReviewMeetingGateReader` (status only), `TaskWorkItemProvider`,
      and the notification handlers (attendee rows). The guard must be green on its first run, and a new reader cannot
      appear without review.
- [ ] S15-10 — Follow-up (binding rule from S28-3). When the source meeting is confidential (effective flag), the
      follow-up becomes confidential too (`Meeting.IsConfidential = true`), whatever type the request names. Its title
      is **not** copied from the source: the default is the source's subtype name plus " (devam)" instead of
      "{source title} (devam)" (`MeetingFollowUpCommandHandlers.cs:79`). The series sweep follows the same rule.
      The scheduler that S28-10 adds as an `Accepted` attendee (owner answer Q25) stays on a confidential follow-up.
      S28-10 adds only a scheduler who is a party of the source (its organizer or a user with an attendee row on it),
      so this gives nobody new access: that scheduler already took part in the meeting the follow-up continues. A
      `read-all` holder is never added, and from S15 cannot schedule a follow-up of a confidential source anyway
      (S28-1, S15-3). Test: a source attendee who is not the organizer schedules a follow-up of a confidential source;
      the follow-up is confidential, the scheduler opens it (200), and a `read-all` non-participant gets 404.
      **Non-party scheduler and a confidential subtype (review 05 F-29).** A `read-all` holder who is not a party of a
      non-confidential source can still name a confidential subtype in the follow-up request
      (`MeetingFollowUpCommandHandlers.cs:83`; the dialog lists every type, `follow-up-dialog.js:55-59, 87`). S28-10
      sends that caller's create with `RequireCreatorCanView: true`, and from S15 the creator rule does not count
      `read-all` for a confidential subtype, so the request is refused with 400 `MEETING_CREATOR_CANNOT_VIEW` before
      anything is written, unless the caller names themself as organizer or attendee. HTTP test: such a request gets
      400, and no meeting, attendee row, link or carried line exists; the same request naming a non-confidential
      subtype gets 201 and the caller opens the new meeting through `read-all` (200).
      **The dialog does not offer what it cannot do (pre-review 1 F-45).** The follow-up dialog has no attendee or
      organizer field (`follow-up-dialog.js:91-93`), so the 400's advice cannot be followed there. `GET /{id}` returns
      a server-computed `CallerIsParty` (the caller is the meeting's organizer or has an attendee row on it), and
      `lookups/types` returns each type's `IsConfidential`. When `CallerIsParty` is false, the dialog leaves
      confidential types out of its type list (`follow-up-dialog.js:55-59`). If the source's own type is confidential,
      the caller is a participant (S15-3), so `CallerIsParty` is true and the list is complete. The text of
      `MEETING_CREATOR_CANNOT_VIEW` says what works on every path: "You would not be able to see this meeting, so it
      was not created. Name yourself as organizer or attendee, or choose a type that is not confidential." (7
      languages), so a type made confidential while the dialog was open still gets usable advice. JS test
      (`meetings-follow-up.test.js`): with `CallerIsParty` false the confidential type is not an option and the others
      are; with `CallerIsParty` true every type is an option. Sabotage: drop the filter, then the first row is red.
      **The title the dialog shows is the title saved (pre-review 2 F-53).** Today the dialog's placeholder is
      "{source title} ({localized suffix})" (`follow-up-dialog.js:40`; `FollowUpTitleSuffix` exists in all 7
      `MeetingsIndex` resx files), but an empty field sends `title: null` (`:80`), and the server then saves the fixed
      Turkish "{source title} (devam)" (`MeetingFollowUpCommandHandlers.cs:79`). From S15 the dialog shows, for a
      source whose effective flag is true (the effective `IsConfidential` that S15 adds to `MeetingDto`, which the
      S15-8 badge needs; `GET /{id}` returns it), the placeholder "{source subtype name} ({localized suffix})"
      (`MeetingDto.MeetingTypeName`), and for any other
      source the placeholder it shows today. When the field is left empty, the dialog sends that placeholder text as
      `title`, so the saved title is the one the user saw, in the user's language. The server default (subtype name +
      " (devam)" for a confidential source, S15-10 above) is then reached only by a direct API call with no title.
      Platform has no localizer (`MeetingReportExportDisclaimer.cs:11-14`), so that server suffix stays the fixed
      Turkish word as a **recorded known deviation** (§24.24), never the source title for a confidential source. JS
      test (`meetings-follow-up.test.js`): a confidential source shows and sends "{subtype name} ({suffix})" and never
      its title; a non-confidential source shows and sends "{title} ({suffix})"; a typed title is sent as typed.
      Sabotage: send `title: null` for an empty field again, then the "sends" rows are red.
- [ ] S15-11 — **Type stamp (owner decision "duzelt-5"; review 06 F-34; R1-D5).** When `UpdateMeetingTypeHandler`
      changes a type's stored `IsConfidential` from `false` to `true` (and, through the closing stamp below, from
      `true` to `false`; pre-review 1 F-43), the same call writes, in **one Platform
      transaction** (`IPlatformTransactionExecutor.ExecuteAsync`, the BL-533 path `PublishMinutesHandler` uses,
      `MinutesCommandHandlers.cs:286`):
      1. the type itself, under the request's `ExpectedVersion` (a new session overload of
         `IMeetingTypeRepository.UpdateAsync`);
      2. one `UpdateMany` on `meeting_meetings`, filtered by the tenant, `MeetingTypeId` = that type and
         `IsConfidential != true`, that sets `IsConfidential = true` and increments `Version`
         (`IMeetingRepository.MarkConfidentialByMeetingTypeIdAsync`). There is no per-meeting loop.

      Rules:
      - **Every lifecycle state** is stamped: scheduled, cancelled and completed. The minutes of a completed meeting
        are what most needs the protection.
      - **Soft-deleted meetings are stamped too.** The filter does not use the repository's not-deleted scope. A
        soft-deleted meeting and its minutes stay in the database (soft delete only), the module has no meeting
        delete command today (such rows come only from a data repair), and a later restore must not bring back an
        exposed meeting. Stamping them costs nothing.
      - **Why the version moves.** Every meeting write is an optimistic whole-document replace
        (`ReadVersionWrites.ReplaceAsync`, `MeetingRepositories.cs:180-185`). Without the bump, a handler that loaded
        the meeting before the stamp and replaces it afterwards would write `IsConfidential = false` back. Measured
        (corrected by pre-review 2 F-52): those handlers are `UpdateMeetingHandler` (`MeetingCommandHandlers.cs:270`),
        `CancelMeetingHandler` (`:344`) and `ReassignMeetingOrganizerHandler` (`:410`), which write under the
        request's `ExpectedVersion`, and `RemoveMeetingAttendeeHandler` (`:559`), which writes under the version it
        loaded itself. With the bump, each of them gets the existing 409 `MEETING_CONCURRENCY_CONFLICT` and nothing is
        written. Minutes publish and correct are **not** such writers: they read the meeting again inside their own
        transaction (`MinutesCommandHandlers.cs:325`) and write it under the version they read there (`:341-349`), so
        they neither write the old value back nor get a 409 from the stamp; a stamp that commits between that read and
        their write is a transaction write conflict, and the executor runs the publish again from a fresh read. S26's
        reminder claim (§24.4) writes under the version it loaded, like `RemoveMeetingAttendeeHandler`. Stated
        consequence: an edit form of such a meeting that was open during the stamp gets one 409.
      - **No half state.** The type update and the stamp commit together or not at all. A stale type `ExpectedVersion`
        → the existing 409 and nothing is stamped. A failed `UpdateMany` aborts the transaction, so the type stays
        non-confidential and no meeting changes. No transaction available → the existing 503 of
        `PlatformTransactionUnavailableException` (`IPlatformTransactionSession.cs:19-22`), and nothing is written.
        The body is retry-safe when the executor runs it again: the `UpdateMany` filter skips stamped rows, and the
        type's read version is put back first (`ReadVersionSnapshot`, as `PublishMinutesHandler` does).
      - **Type write guard: the meeting write and the flag change serialise on the type's document (review 09
        F-54).** Measured: `CreateMeetingHandler` reads the type at the start (`MeetingCommandHandlers.cs:108`) and
        inserts later, outside any transaction (`:136-151`; `FindOrCreateAsync`, `MeetingRepositories.cs:158-178`),
        and `UpdateMeeting` reads the new type before it writes. If a raise commits in between, the write stores
        `false` for a meeting of the now confidential type (pre-review 1 F-43). The round-6 closing stamp did not
        close this: its `UpdateMany` reads from its transaction's snapshot, so an insert that commits after that
        snapshot is not in its filter, and the insert wrote no document the lowering writes, so nothing conflicted
        and the lowering could expose the meeting (review 09 F-54). **Chosen: both sides write the type's
        document.**
        1. `CreateMeetingHandler` (after its 400 checks, S28-10's creator rule and the replay resolution of S25-7)
           runs one Platform transaction (`IPlatformTransactionExecutor.ExecuteAsync`) whose body, in this order:
           sets the type's `MeetingWriteToken` to a fresh id (`ClaimForMeetingWriteAsync`; a missing or deleted type
           → 400 `MEETING_TYPE_NOT_FOUND`, the existing answer), reads the type in the session, finds no meeting with
           the request's idempotency key in the session, and inserts the meeting with `IsConfidential` from the
           type read there. An existing key or a duplicate-key error on the insert is thrown out of the body as a
           Meetings exception (not a `MongoException`, so the executor aborts and does not wrap it) and answered
           409 `MEETING_CONCURRENCY_CONFLICT` (S25-7). The attendee rows, agenda lines, preparation lines and the
           invite are written after the commit, as today.
        2. `UpdateMeetingHandler`, only when the request changes the type, runs the same kind of transaction: it
           claims the **new** type, reads both types' flags and replaces the meeting under `ExpectedVersion`
           (S15-2). An update that keeps the type is unchanged (no transaction).
        3. Every flag change already writes the type's document inside its transaction (the type write, item 1 of
           the transaction at the top of S15-11, in `UpdateMeetingTypeHandler` and in the S24 importer). That replace
           may write back an older `MeetingWriteToken`; the token's value has no meaning, only the write counts.
        4. **Every attempt starts from its own reads (pre-review 3 F-60).** The body of items 1 and 2 sets the
           meeting's `IsConfidential` from the types it read in its session in that attempt, never from a read made
           before the transaction (`MeetingCommandHandlers.cs:108, 250`) or in an earlier attempt. The update body
           reuses the meeting loaded before the transaction (`:231-268`) and needs no `ReadVersionSnapshot` for it,
           measured: its replace is the body's last write; a replace that fails puts the meeting's version back itself
           (`ReadVersionWrites.cs:89-98`); and the executor never runs a body again after it has returned (only the
           commit is retried, `PlatformTransactionExecutor.cs:70-91`). So a rerun always meets the meeting at the
           version it was read. Race rows (e) and (f) below measure both. (Until S35: from S35 a reset is written after the
           meeting, so the replace is no longer the body's last write and the body puts the read version back, §24.38.)

        **Why this closes the window under MongoDB transaction semantics.** In a multi-document transaction, a
        write to a document that another transaction has written and not yet committed, or that was changed after
        this transaction's snapshot, fails at once with a write conflict (code 112, label `TransientTransactionError`).
        Both the create and the flag change write the type's document, so they cannot both commit over the same
        state: a flag change that writes T while the create has claimed it and not committed conflicts, and the
        executor reruns it, so it commits only after the create and its `UpdateMany` then sees the new meeting; a
        flag change that committed after the create's snapshot makes the create's claim conflict, and the create
        runs again and reads the new flag; a flag change in flight (written, not committed) makes the create's claim
        conflict as well. This does not depend on the order of the claim and the read inside the body. So every
        meeting a guarded path writes carries the flag that was committed when it committed, and a raise stamps every
        meeting written before it. The same holds for an update that moves a meeting into the type. The **old** type of an update needs no claim: a
        raise of the old type stamps this meeting's own document, which the update replaces under its version, so
        one of the two gets the existing version 409 or a write conflict.
        **What the losing caller gets.** The executor reruns the whole body from a fresh read, up to three attempts
        (`PlatformTransactionExecutor.cs:8, 50-57, 109-114`), so a create that loses to a flag change normally answers
        201 with the flag as it is now, and the caller sees nothing. Only after three conflicts in a row (for
        example, while a type with many meetings is being stamped) does it answer the existing 503 of
        `PlatformTransactionUnavailableException`, with nothing written, and the caller can retry. The same holds for
        a flag change that loses to creates. Two creates of the same type at the same moment also serialise on the
        token: the second reruns once, invisibly. **Stated consequences (owner approval, §24.22):** creating a
        meeting and moving a meeting to another type need a MongoDB deployment with transactions, as publishing
        minutes does today (BL-533); without one, they answer 503.
      - **Closing stamp: kept as a backstop (pre-review 1 F-43; reasoning rewritten by review 09 F-54).** False →
        true stamps the type's meetings as above. **True → false runs the same `UpdateMany` first (the closing stamp)
        and lowers the type's flag after it, in the same transaction.** Since the type write guard, no guarded path
        can store `false` under a confidential type, so the closing stamp is no longer what closes the race; in
        normal operation it modifies no row (every meeting of a confidential type is stored `true`: stamped on the
        raise, copied on create, or raised on a type change, S15-2). It stays because it costs one `UpdateMany` on a
        rare admin action and protects a row stored `false` by a path outside the guard (a data repair, or a future
        write path that forgets the claim). A type created confidential has no meetings. True → true and false →
        false write no meeting row. True → false lowers nothing that was stamped, and does not lower any meeting.
      - **One stamp, two callers (pre-review 1 F-39).** The stamp is one shared method,
        `MeetingTypeConfidentialityStamp.ApplyAsync(session, meetingTypeId, storedFlag, newFlag)`, which runs the
        `UpdateMany` when the two flags differ and returns the modified count. `UpdateMeetingTypeHandler` and the S24
        importer (S24-9) call it inside their own transaction. No other code writes `Meeting.IsConfidential` for a
        type change.
      - The stamp reads no meeting content, returns none and sends no mail.
      - **Audit.** `UpdateMeetingTypeCommand` is on path `a` from this slice (§25). Its record carries the stored
        and the requested `IsConfidential` and `ConfidentialStampedMeetingCount` (the `UpdateMany` modified count, on
        a raise or a lowering), through S25's carrier `MeetingAuditFacts`. The record is written after the
        transaction commits (path `a`, best effort, configuration; Q14 (c); the K2 class of the meeting rows the stamp
        writes is part of Q27).

      Tests (real Mongo, matrix false → true → false): type T is non-confidential and has a scheduled, a cancelled, a
      completed (with published minutes) and a soft-deleted meeting; another type has one meeting. T is made
      confidential: the four meetings of T store `true` with `Version` + 1, and the other meeting is untouched. T is
      made non-confidential again: the three live meetings still store `true`, and the S15 read and write matrix
      rows for a `read-all` non-participant (detail, list, minutes, tasks, report, export, and every S28 write) still
      give 404 or exclusion. Stale edit, one row per handler that replaces the loaded document (pre-review 2 F-52):
      `UpdateMeeting`, `CancelMeeting` and `ReassignMeetingOrganizer` with the version read before the stamp, and
      `RemoveMeetingAttendee` with the stamp forced between its load and its write, each get 409 and write nothing,
      and the stored flag stays `true`. Publish row: a minutes publish whose transaction meets the stamp completes
      (200), and the stored flag stays `true`. Fault row: the `UpdateMany` fails inside the transaction, and afterwards the type is
      still non-confidential and no meeting is stamped. The audit row carries `ConfidentialStampedMeetingCount` = 4.
      **Race rows (review 09 F-54, replacing the pre-review 1 F-43 rows; handler level, real Mongo replica set,
      forced interleaving).** Two hooks force the order: a type repository wrapper that pauses `CreateMeetingHandler`'s
      (or `UpdateMeetingHandler`'s) transaction body right after it has claimed and read T in its session, and the
      executor's existing `IPlatformTransactionFaultProbe.BeforeCommitAsync` (`IPlatformTransactionFaultProbe.cs:6-10`),
      which pauses a flag change's transaction after its `UpdateMany` and its type write, before its commit. A paused
      body holds an uncommitted write on T, so the other side's writes to T conflict at every attempt while it is
      paused. Every row ends with the invariant: **no meeting of T that existed while T was confidential is stored
      `false`**, and a `read-all` non-participant gets 404 on every such meeting after T is lowered.
      - **(a) Raise during a create.** The create of T pauses after its read (T `false`). T is raised: all three
        attempts conflict on T, so the raise answers the existing 503 and nothing is written (T stays `false`). The
        create resumes and commits its meeting `false` (correct: T is not confidential). The raise is sent again: 200,
        the meeting is stored `true` with `Version` + 1, and the audit row carries `ConfidentialStampedMeetingCount`
        = 1.
      - **(b) The reviewer's order: create reads `false`, raise, lowering, late insert.** The create of T pauses after
        its read (T `false`); T is raised; T is lowered with its body paused before the commit; the create resumes
        and inserts; the lowering commits. With the guard the order cannot complete: the raise answers 503 at its
        step (as in (a)), so there is no confidential period for the late insert to fall into, and the invariant
        holds. Without the guard (sabotage below) every step succeeds: the create's insert commits after the
        lowering's snapshot, the closing `UpdateMany` does not see it, and nothing conflicts, so a meeting that was
        written while T was confidential is stored `false` after the lowering.
      - **(c) Create during a lowering.** T is confidential and has no meeting; the lowering pauses before its
        commit. A create of T conflicts on its claim at every attempt and answers 503, with nothing written. After the
        lowering commits, the same create answers 201 with `false`, and the lowering's audit row carries
        `ConfidentialStampedMeetingCount` = 0.
      - **(d) The same three rows with `UpdateMeetingHandler`** moving a meeting from another type into T.
      - **(e) The losing create reruns and stores the current flag (pre-review 3 F-60).** T is `false` and has no
        meeting. A raise of T pauses before its commit. A create of T starts; the type repository wrapper lets its
        first `ClaimForMeetingWriteAsync` conflict, then releases the raise, waits for its commit and rethrows. The
        executor reruns the body: the second claim succeeds, the body reads T `true` and inserts. The create answers
        201, the claim was called twice, the meeting is stored `true`, and the raise's audit row carries
        `ConfidentialStampedMeetingCount` = 0. After T is lowered, the `read-all` non-participant gets 404.
      - **(f) The same with `UpdateMeetingHandler`** moving a meeting from type U (`false`) into T under the version
        read before: 200 (not 409, so the pre-loaded meeting kept its read version through the rerun), and the meeting
        is stored `true`.

      Sabotage: drop the `ClaimForMeetingWriteAsync` call from `CreateMeetingHandler`, then rows (a) and (b) are red
      (in (a) the raise commits during the pause and the create then commits `false` under a confidential T; in (b)
      the `read-all` non-participant gets 200 on the late meeting after the lowering). Drop the claim from
      `UpdateMeetingHandler` only, then the (d) rows are red. Take `IsConfidential` from the type read before the
      transaction (`MeetingCommandHandlers.cs:108`, or `:250` for the update), then rows (e) and (f) are red (stored
      `false`). Replace the meeting before the claim in the update body, then row (f) is red (the rerun refuses its
      own write with 409). The order inside the body (claim, then read) is not
      what makes it safe: a flag change committed after the body's snapshot makes the claim conflict in either order,
      and claiming first only makes a concurrent flag change the side that reruns; the rows assert stored flags and
      answers, never the order of calls.
      **Closing-stamp backstop row (pre-review 1 F-43, kept).** A meeting of T stored `false` while T is
      confidential is **seeded directly** (the shape a data repair could leave; no guarded path can produce it since
      F-54). T is lowered: in the same transaction the meeting is stored `true` with `Version` + 1, the audit row
      carries `ConfidentialStampedMeetingCount` = 1, and the `read-all` non-participant still gets 404. Sabotage: run
      the `UpdateMany` only on false → true, then this row is red (200 after the lowering).
      **Moved-out row (pre-review 2 F-48; the same seeded row).** A participant moves the seeded meeting with
      `UpdateMeeting` to a non-confidential type U: it is stored `true` (`effectiveOld` = true, S15-2), and the
      `read-all` non-participant still gets 404 on it, before and after T is lowered. Sabotage: compute the new value
      from the stored flag alone, then this row is red (stored `false`, 200 for the `read-all` non-participant).
      **Cross-tenant claim row (pre-review 3 F-62; repository level, real Mongo).** `ClaimForMeetingWriteAsync`
      called in tenant A's context with the id of tenant B's type returns false, and B's type is unchanged
      (`MeetingWriteToken` still null, `Version` unchanged). Sabotage: drop the tenant from the claim's `UpdateOne`
      filter, then B's token is set and the row is red.
- [ ] S15-12 — **Read audit of a confidential meeting (owner decision "duzelt-5": a confidential meeting counts as an
      HR-confidential record, AUD-001 §7 third class; review 06 F-37).** A meeting is in this class when its effective
      flag (S15-3) is true. Every **single open** of its content writes one central read-audit record:
      - **Covered (enumerated from the code):** `GET /{id}` (`GetMeetingByIdHandler`, `MeetingQueryHandlers.cs:14`;
        `MeetingsController.cs:54-55`), `GET /{id}/tasks` (`GetLinkedTasksHandler`, `:210`; controller `:137-138`)
        and `GET /{id}/minutes` (`GetMeetingMinutesHandler`, `:336`; controller `:160-161`). Measured: there is no
        single-meeting export, print or download (the Meetings views and JS have none); the only export is the
        report's, which is a bulk export already recorded by `IDataExportAuditWriter`.
      - **Not covered, with the reason (corrected by pre-review 1 F-38):** the list and the calendar views (lists,
        not a single open; they carry titles and times, and no description, location, agenda or minutes); the Task
        Center invitation card and related-record row (title only, participants only, S15-5); and the paths below,
        which are **made content-free** for a confidential meeting instead of recorded, so that the only way to read
        its stored content is one of the three recorded opens. The earlier reason, "content the caller wrote", was
        wrong for three paths, and the report did carry minutes text:
        - **Minutes write responses.** `PublishMinutesRequest` carries only `ExpectedVersion` (`MeetingModels.cs:409`),
          and `PublishMinutesHandler` returns the stored draft, which someone else may have written
          (`MinutesCommandHandlers.cs:245-307`). For a confidential meeting, the responses of save draft, publish and
          correct carry the version's id, number, status, `Version` and publish or correction stamp, with
          `ContentWithheld = true` and empty `Attendance`, `Decisions` and `ActionReferences` lists
          (`MeetingMinutesVersionDto`, `MeetingModels.cs:428-440`; from S17 also `AgendaNotes`). Save draft and correct are
          included because their responses also hold stored values the request did not carry (display names and, from
          S17, the agenda text snapshot). The minutes editor already reloads through the recorded
          `GET /{id}/minutes` after each of the three (`minutes-editor.js:294-300, 307-313, 339-346`).
        - **Create replay.** The 200 replay returns the existing meeting's stored description and location (the
          stored document, `MeetingCommandHandlers.cs:151-152`) and its stored attendee list (`:194`); the agenda list
          is passed empty today (`:202`; corrected by pre-review 2 F-52). For a confidential meeting, the replay answer
          carries the id, the five key values the request carried, `Lifecycle`, `FollowUpOfMeetingId`, `Version` and
          this call's own results (preparation lines, series), with `ContentWithheld = true` and no description,
          location or attendee list, and its agenda list stays empty. The create form reads only `data.id` (`form.js:194`), and the follow-up
          and repeat paths read only the id, the lifecycle and `FollowUpOfMeetingId` (S28-10, S23-8). A new meeting
          (201) is unchanged: its content is what the request carried or the type template.
        - **Report and export decision text.** The report puts the decision text of published minutes into its rows
          (`MeetingReportQueryHandlers.cs:93-97`). For a decision row of a confidential meeting the reader can view,
          the text is the placeholder `MEETING_CONFIDENTIAL_CONTENT` (rendered in 7 languages in the export through
          S28-6's `MeetingReportExportPlaceholders.cs`, and through the reason-code bridge on screen); the code and the
          meeting link stay, so the reader opens the meeting to read it (a recorded open). Screen rows still equal
          export rows (BL-346). A read record per confidential meeting on every report load was rejected: one failed
          record would fail the whole report, and a cadence report is not where an HR one-to-one is read.
        These three are a behaviour change for participants of a confidential meeting and **need owner approval with
        this revision**. Write responses of a non-confidential meeting and the report rows of non-confidential
        meetings are unchanged.
      - **When.** After the access check passes and before the response is built. A caller who cannot view the
        meeting gets the existing 404, and no read record is written: they opened nothing.
      - **Where and what.** The central log (`IAuditService` → `audit_outbox` → `audit_events`), never an equivalent
        trail (AUD-001 §7), through the writer that Q26 decides. The record carries the actor from the token, the
        tenant from the request, `EntityType` `Meeting`, `EntityId` = the meeting id, `SourceModule` `MOD-0357`, the
        surface (`detail`, `tasks` or `minutes`) and the request correlation id, with a fresh correlation id per open.
        It carries no title, description, location, agenda, task or minutes text. Category and operation as Q26
        recommends (`DataPrivacy`; `Execute` with `access = read`, the single-read precedent
        `GetAuditEventByIdHandler` uses), so no shared enum changes. The detail page calls all three endpoints, so
        one page open writes up to three records, one per surface.
      - **Failure: fail-closed.** If the writer reports the record as not queued (or the principal has no recognised
        actor type), the call answers **503 `MEETING_CONFIDENTIAL_READ_NOT_RECORDED`**, and the body carries no
        meeting data. The detail page shows the localized text through the reason-code bridge. **Why closed, not best
        effort:** AUD-001 §7 audits this class because "the access itself is protected information", and a best-effort
        record would hand out an HR-confidential meeting with no trace exactly when the trace fails. The read writes
        no business data, so writing the record first and returning content only afterwards leaves no half state and
        needs no in-transaction path (the K1 gap that blocks K2 writes, AUD-001 §4.4, does not apply). It is the
        posture the module already takes for its export (`MeetingReportQueryHandlers.cs:354-358`, 503). **Stated
        consequence:** while the audit store is down, participants cannot open confidential meetings; other meetings
        are not affected. A record for an open whose response then fails to reach the client is accepted
        (over-recording, never under-recording).
      - **Non-confidential meetings** write no read record and behave as today.

      Tests (HTTP, real Mongo, with the real `IAuditService`): a participant opens the detail, tasks and minutes of a
      confidential meeting, and the central outbox holds one record per call with the actor, tenant, `EntityId`,
      surface and `SourceModule`, and no title. A meeting confidential only through its current type (stored flag
      `false`) is recorded too. The same three calls on a non-confidential meeting write no record. A `read-all`
      non-participant gets 404 and no record. With an `IAuditService` that answers "not queued", each of the three
      calls gives 503 `MEETING_CONFIDENTIAL_READ_NOT_RECORDED` and the body has no meeting field.
      **Content-free paths (pre-review 1 F-38; HTTP, real Mongo, real `IAuditService`).** On a confidential meeting
      whose draft another participant wrote: publish answers 200 with `ContentWithheld = true`, and the body holds none
      of the draft's decision texts or attendee names; save draft and correct answer the same way. A create replay by a
      participant answers 200 with `ContentWithheld = true` and without the stored description and location. A
      participant's report and export show `MEETING_CONFIDENTIAL_CONTENT` for that meeting's decision row and the real
      text for a non-confidential meeting's row. For each of these calls the outbox holds no read record from it, and a
      following `GET /{id}/minutes` writes one. Sabotages: return the stored DTO from `PublishMinutesHandler`; return the
      stored meeting on the replay branch; put `d.Text` back into the report row. Each turns its row red.
- [ ] S15-13 — **Series of a confidential subtype (pre-review 2 F-46; CT instruction: protect, not out of scope).**
      Measured: the four series endpoints require only `series-manage` (`MeetingSeriesController.cs:35-67`); the list
      returns every series of the tenant with its name, type, organizer id, attendee ids and `LastGeneratedMeetingId`
      (`MeetingQueryHandlers.cs:409-435`), and the single read adds the organizer's and attendees' names
      (`:437-464`; `MeetingSeriesDto`, `MeetingModels.cs:504-526`). So a `series-manage` holder who gets 404 on an HR
      one-to-one meeting could read on the Series page with whom and how often it happens, which the owner decision
      on F-37 does not allow. S23 (Repeat) creates such a series from a confidential meeting, and the sweep makes
      meetings of its type.
      - **The rule.** A series is confidential while its subtype's **current** `IsConfidential` is true. A
        confidential series is visible only to its organizer (`MeetingSeries.OrganizerUserId`) and the users in its
        attendee list (`MeetingSeries.AttendeeUserIds`). `series-manage` alone does not grant it, and neither do
        `read-all` and the `IsPlatformActor` shortcut (Q3). One static predicate,
        `MeetingSeriesVisibility.CanView(series, typeIsConfidential, userId)`, decides it for all four handlers.
      - **Where.** `GetMeetingSeriesListHandler` leaves out every confidential series the caller is not a party of
        (it already reads the types, `:425`). `GetMeetingSeriesByIdHandler`, `UpdateMeetingSeriesHandler` and
        `DeleteMeetingSeriesHandler` apply the predicate right after the load and before any other check (the name
        clash, the type, the validation), and a non-party gets **that handler's own missing-series body**, 404
        `MEETING_SERIES_NOT_FOUND` "The meeting series does not exist." (`MeetingQueryHandlers.cs:455`;
        `MeetingSeriesCommandHandlers.cs:143, 207`), so no body tells "hidden" from "missing", and nothing is written.
      - **A type that turns confidential after a series exists.** The series follows the type's current flag, as the
        effective flag does for a meeting (R1-D5): the moment the type is raised, its series are hidden from
        non-parties, with no write. When the type is lowered, its series are visible again to `series-manage`
        holders. **No stamp for series, why:** a series stores no meeting content (no description, agenda or
        minutes; its rows show the plan: name, type, cadence, location and people), every meeting it made keeps its
        own stored flag (S15-11), and a stored series flag would need a second stamp on `meeting_series` in the same
        transaction for no protection of meeting content. **Stated consequence, needs owner approval with this
        revision:** after a type is lowered, a `series-manage` holder sees again who meets and how often under that
        type, while the meetings themselves stay hidden.
      - **The sweep is not affected.** `GenerateDueMeetingSeriesHandler` reads series through
        `IMeetingSeriesRepository.ListActiveAsync` (`GenerateDueMeetingSeriesHandler.cs:53`), not through the four
        handlers, and its acting identity is the series organizer (S28-4, S28-11), who is a party of the series by
        definition. The predicate lives in the handlers and never in the repository, so a confidential series keeps
        generating its occurrences, which take their flag from the type (S15-2) and from a confidential chain source
        (S15-10).
      - **Create and edit stay open, stated.** `CreateMeetingSeriesHandler` does not refuse a series of a
        confidential subtype whose organizer and attendees do not include the caller: an HR administrator may set up
        a one-to-one plan for two other people. Its 201 returns only what the request carried plus the id and
        version; afterwards the series is hidden from that caller. The same holds for a party's or a non-party's
        update into a confidential subtype or out of the series' people. A series whose organizer is no longer an
        active tenant user can then be recovered (S28-11) only by a party who holds `series-manage`; if no party
        does, it keeps failing its occurrences as today. The name check (`MEETING_SERIES_NAME_DUPLICATE`, tenant-unique
        names) still answers 409 when a new name equals a hidden series' name; it tells that the exact name is taken
        and nothing else.
      - **No read record.** A series open is not a single open of a confidential meeting (S15-12): it holds no
        meeting content, and only its parties can open it. The owner decision on F-37 names the meeting, so S15-13
        adds no read row; if the owner wants series opens recorded, that is a change to S15-12's scope.

      Tests (HTTP, real Mongo; matrix {series organizer, series attendee, `series-manage` non-party, platform actor,
      other tenant} × {`GET series`, `GET series/{id}`, `PUT series/{id}`, `DELETE series/{id}`}) on a series of a
      confidential subtype: the organizer and the attendee get 200 and see it in the list; the non-party and the
      platform actor get 404 `MEETING_SERIES_NOT_FOUND` with the missing-series body, do not see it in the list, and
      their `PUT` and `DELETE` write nothing; the other tenant gets 404. A series of a non-confidential subtype is
      visible to the non-party as today. Type rows: raising the type hides its series from the non-party at once, and
      lowering it shows them again. Sweep row (handler level, real Mongo): a due confidential series whose organizer
      is the only party, with no `read-all` anywhere, generates its occurrence. Sabotages: remove the predicate from
      `GetMeetingSeriesByIdHandler`, then the detail row is red (200 with the attendees' names); move the filter
      into `ListActiveAsync`, then the sweep row is red.

**Failure paths.**
- A `read-all` non-participant → 404 with no metadata (not 403).
- Cross-tenant → 404.
- Updating the type without `types-manage` → 403.
- Concurrent type update → 409 (existing).
- An organizer reassigned away loses access unless they are an attendee (existing D4 rule, stated because it now
  matters more).
- A `read-all` non-party who schedules a follow-up with a confidential subtype → 400 `MEETING_CREATOR_CANNOT_VIEW`,
  nothing written (S15-10; review 05 F-29).
- Making a type confidential, or no longer confidential (the closing stamp, pre-review 1 F-43), with a stale version
  or with no Platform transaction available → 409 or 503, and neither the type nor any meeting changes (S15-11).
- An edit, cancel, organizer change or attendee removal of a meeting loaded before its type was made confidential →
  409 `MEETING_CONCURRENCY_CONFLICT` (S15-11; pre-review 2 F-52).
- A meeting create of a type, or a move of a meeting to that type, while a change of that type's flag is being
  written (or the flag change while such a create runs) → the loser reruns from a fresh read; after three conflicts
  in a row, the existing 503 and nothing written (the type write guard, S15-11; review 09 F-54). A create or a move
  to another type with no Platform transaction available → 503, nothing written.
- A single open of a confidential meeting whose read-audit record cannot be written → 503
  `MEETING_CONFIDENTIAL_READ_NOT_RECORDED`, no meeting data (S15-12).
- A `series-manage` holder who is not a party of a series of a confidential subtype → 404 `MEETING_SERIES_NOT_FOUND`
  on its detail, update and delete, nothing written, and the series is absent from the list (S15-13; pre-review 2
  F-46).

**Tests.** An HTTP matrix of {organizer, attendee, `read-all` non-participant, platform actor, other tenant} ×
{detail, list, minutes, tasks, report, export, related record, **and every write S28 lists**}, run on a confidential
meeting. It reuses S28's write matrix fixture. Also: a real-Mongo test for the five stored dispatch rows; a follow-up
test (S15-10, including the non-party row of review 05 F-29); the type-stamp matrix (S15-11); the read-audit tests
(S15-12); and the source-scan allow-list. Sabotage: remove the confidential branch from `CanView`, then the read
and write matrix rows are red. Make the resolver ignore the flag, then the related-record test is red. Copy the
source title into a confidential follow-up, then S15-10 is red. Pass `RequireCreatorCanView: false` for a non-party
scheduler as well, then the S15-10 non-party row is red (a confidential meeting is written that its scheduler cannot
open). Drop the stamp from `UpdateMeetingTypeHandler`, then the false → true → false rows are red (a `read-all`
non-participant gets 200 after the type is turned off). Drop the `Version` increment from the stamp, then the
stale-edit rows are red (the write puts `false` back). Remove the read-audit call from `GetMeetingByIdHandler`, then
the detail record row is red. Ignore the writer's "not queued" answer, then the 503 rows are red (200 with data).
Fix round 6 adds (pre-review 1): the names-only rows and their sabotage (S15-7, F-40); the race rows and the
closing-stamp sabotage (S15-11, F-43; the race rows are replaced in fix round 8, and the closing-stamp row now seeds
its meeting); the content-free rows and their three sabotages (S15-12, F-38); and the
dialog JS test and its sabotage (S15-10, F-45). Fix round 7 adds (pre-review 2): the series matrix, type and sweep
rows and their two sabotages (S15-13, F-46); the moved-out race row and its sabotage (S15-11, F-48); the stale-edit
rows of the four document writers and the publish row (S15-11, F-52); the Q28 form of the non-confidential row
(S15-7, F-47); and the dialog title rows and their sabotage (S15-10, F-53). Fix round 8 adds (review 09 F-54): the
four type-write-guard race rows (a) to (d) with their two sabotages (drop the claim from the create, or from the
type-changing update). Fix round 9 adds (pre-review 3 F-60, F-62): race rows (e) and (f) with their two
sabotages; the cross-tenant claim row and its sabotage; and the name `MeetingWriteToken` in S28-10's reflection test,
now also over the `Dto` types. Restore each one and it goes green.

**L10n.** 7 languages: checkbox, help text and badge, `MEETING_CONFIDENTIAL_READ_NOT_RECORDED` in the reason-code
bridge, the placeholder `MEETING_CONFIDENTIAL_CONTENT` (export placeholders and reason-code bridge, F-38), and the
reworded text of `MEETING_CREATOR_CANNOT_VIEW` (F-45). The follow-up title uses the existing `FollowUpTitleSuffix`
in 7 languages (F-53); S15-13 adds no text (`MEETING_SERIES_NOT_FOUND` exists). **Permissions:** `types-manage` sets
the flag; no new key; `series-manage` no longer grants a confidential series on its own (S15-13).
**Tenant isolation:** unchanged predicates, tenant-scoped repositories; the stamp's `UpdateMany` and the claim's
`UpdateOne` filter by the tenant (the claim has its own row, pre-review 3 F-62).
**Depends on:** the environment prerequisite of §24.26 (c), measured by the CT (pre-review 3 F-63); S28 (the write
guard and resolver caller context it extends) and S25 (`CreateMeetingCommand` already
on path `a`; review 01 F-5; the audit carrier the stamp count uses). S15 does not start until Q27 is answered (A → as
written; B → the slice that moves the meeting content commands to the in-transaction path comes first; C → S15 waits
for that path; §24.25 Q27). S15-12 does not start until Q26 is answered (yes → the shared read-audit writer; no → the
module-local writer). **Estimate:** 4–5 prompts (backend and matrix; type stamp, closing stamp and read audit; the
content-free paths, the names-only rows and the series visibility rule; UI, dialog, mail and l10n; fix round 8 adds
the type write guard, with the create and the type-changing update in a Platform transaction, and its four race
rows, review 09 F-54, which may need a fifth; fix round 9's rows (e) and (f), the cross-tenant claim row and the
reflection name fit in the same 4–5, pre-review 3 F-60 and F-62).

### 24.11 S16 — Mandatory attendance before publishing

**Status: draft / not approved.** Pre-load item 2 (§5.7: "Her davetli için katıldı / katılmadı / mazeretli
seçilmeden tutanak yayımlanmaz").

**What the user gets.** For a type with "Attendance mandatory", the minutes cannot be published until every invitee
is marked present, absent or excused. The editor lists who is still unmarked.

**Files / areas.** `Handlers/CommandHandlers/MinutesCommandHandlers.cs` (`PublishMinutesHandler`,
`CorrectPublishedMinutesHandler`), `MeetingModels.cs` (reason code), `minutes-editor.js` with its l10n,
`MinutesEditor/_Attendance.cshtml`, `MeetingCapabilities.AttendanceMandatoryEnforced = true`, and the
`MEETINGDETAIL` help step in 7 languages. **For S16-8 (review 09 F-57):** `MeetingCommandHandlers.cs`
(`AddMeetingAttendeesHandler` and `RemoveMeetingAttendeeHandler` gain `IPlatformTransactionExecutor`);
`Commands/AddMeetingAttendeesCommand.cs` (moved out of the bundled file to add the audit interfaces); session
overloads of `IMeetingAttendeeRepository.ListByMeetingIdAsync`, `CreateAsync` and `DeleteAsync` and of
`IMeetingTypeRepository.GetByIdAsync` (to be written; S27-8 needs the attendee create and update overloads too, and
whichever slice lands first writes them); the audit ledger (`AddMeetingAttendeesCommand` L57).

**Acceptance criteria**
- [ ] S16-1 — Publishing a meeting whose **current** type has `AttendanceMandatory = true` is refused with 409
      `MEETING_MINUTES_ATTENDANCE_INCOMPLETE`, unless the draft's `Attendance` names every `MeetingAttendee` row
      exactly once with Present, Absent or Excused. Every row counts: the organizer's own row, and declined invitees
      too (Q5).
- [ ] S16-2 — The same rule applies to `CorrectPublishedMinutes` (a correction is written Published directly).
- [ ] S16-3 — `SaveMinutesDraft` stays permissive: an incomplete draft saves.
- [ ] S16-4 — A type with the flag off publishes exactly as before (regression test).
- [ ] S16-5 — The editor shows the unmarked names before publish. The publish button is not hidden (the server is
      the authority), and the server refusal shows as localized text.
- [ ] S16-6 — `AttendanceMandatoryEnforced` is `true`, and S14's note for this flag disappears without any other edit.
- [ ] S16-7 — **The task's review-meeting gate (pre-review 2 F-51).** A review meeting scheduled from the Task Center
      (`ScheduleReviewMeetingForTaskHandler`) is an ordinary meeting, and the task's gate unlocks only when one of its
      linked, non-cancelled meetings has published minutes (`ReviewMeetingGateReader.cs`, MOD-0024, unchanged). So
      for a review meeting of an attendance-mandatory type, S16-1 also keeps the task's `submitReview` and `complete`
      actions disabled until the attendance is complete and the minutes are published. This is the existing
      `reviewMeetingPolicy` gate of the task type (the one exception R1-D13 names), not a new block, and no file in
      `Features/Tasks/**` changes. Test (HTTP, real Mongo): a task of a type that requires a review meeting schedules
      one on an attendance-mandatory type; a publish with an unmarked attendee gets 409, and
      `IReviewMeetingGateReader.HasUnlockedReviewMeetingAsync` stays `false` for the task; after the attendee is
      marked, the publish answers 200 and the gate is `true`. Sabotage: skip the S16 check, then the gate row is red
      (the gate opens with an unmarked attendee). Because S16-8 makes the check hold against a concurrent attendee
      add, the gate cannot open through that race either (S16-8's gate row).
- [ ] S16-8 — **The check holds against a concurrent attendee change (review 09 F-57).** Measured: the add writes
      only attendee rows and never the meeting (`MeetingCommandHandlers.cs:453-495`); the remove bumps the meeting's
      `Version` and then deletes the row in two separate writes (`:559-565`); the publish reads the meeting again in
      its transaction and writes it only when it moves it to `Completed` (`MinutesCommandHandlers.cs:286-295,
      325-349`). A required attendee added after the publish checked the rows, and before it committed, therefore
      left a `Published` version with an unmarked required attendee, and with it an open task gate (S16-7).
      **Chosen: one shared version on the meeting document, written by both sides inside a transaction.**
      1. **Attendee writers write the meeting.** `AddMeetingAttendeesHandler` and `RemoveMeetingAttendeeHandler`
         (and, from S27, `SetMeetingAttendeeRoleHandler` and the organizer row of `ReassignMeetingOrganizerHandler`;
         S27-9) run one Platform transaction whose body reads the meeting in the session, checks its lifecycle there
         (`UpdateMeetingHandler.CheckEditable`: a cancelled or completed meeting gets the existing 409
         `MEETING_CANCELLED` or `MEETING_COMPLETED`), writes the attendee rows, and writes the meeting under the
         version read there (`Version` + 1, `ReadVersionWrites.ReplaceAsync`). The remove's two writes become this
         one transaction. The checks before the transaction stay (S28's access check first, then the existing
         order); the in-transaction lifecycle check is the one that decides.
      2. **The S16 check runs inside the publish or correct transaction**, on the attendee rows and the meeting read
         in the session, where `SyncAsync` re-reads the meeting (`MinutesCommandHandlers.cs:325`) and before it
         writes the attendance and the meeting. A refusal is thrown out of the body as `MinutesPublicationRefused`
         with 409 `MEETING_MINUTES_ATTENDANCE_INCOMPLETE`, the existing pattern (`:357-360`), so the whole body is
         aborted, including the minutes write that comes before it (`:289`), and nothing of the publish is written. The type's `AttendanceMandatory` is read in the same session.
      3. **Publish.** A first publish writes the meeting (`Completed`, `:341-349`) in its transaction, as today.
         **Why this closes the window under MongoDB transaction semantics:** if the attendee change committed before
         the publish's snapshot, the in-transaction check sees it; if it committed after that snapshot, the
         publish's write of the meeting conflicts (the document changed after its snapshot), and the executor reruns
         the publish from a fresh read, whose check then sees the row and answers 409; if the attendee change is
         still open, one of the two meeting writes conflicts and that side reruns. An attendee change that reruns
         after the publish committed finds the meeting `Completed`, answers 409 `MEETING_COMPLETED` and writes
         nothing.
      4. **Correct.** A correction runs on a `Completed` meeting, and every attendee writer refuses a completed
         meeting inside its own transaction (step 1), so no attendee change can commit while the meeting is
         completed, and the correction needs no meeting write. A second publish of a later draft of a completed
         meeting is covered the same way.

      `RespondToInvitation` changes only the response, not the set of rows S16 counts (Q5: declined invitees are
      counted), so it does not take part. **Stated consequences (owner approval, §24.22):** adding or removing an
      attendee needs a MongoDB deployment with transactions, as publishing minutes does today (BL-533); it moves the
      meeting's `Version`, so an edit form of the meeting open in another tab gets one 409 (the detail page itself
      reloads the meeting after an add or a remove, `form.js:345-348, 464-467`); and an add or a remove that meets a
      publish in flight reruns or, after three conflicts in a row, answers the existing 503 with nothing written.
      **Audit:** the add now writes the meeting too, so `AddMeetingAttendeesCommand` moves to path `a` in this slice
      (R1-D12), its ledger line L57 is removed here, and S27 extends its record with `IsOptional`. Its record names
      the meeting (`EntityType` Meeting, `EntityId` = the command's `MeetingId`, pre-review 3 F-61) and carries the
      added and skipped user ids (handler facts, through S25's carrier). The
      remove writes the same two documents as today, now in one transaction, so `RemoveMeetingAttendeeCommand` stays
      in known debt (L135).
      Tests (handler level, real Mongo replica set, forced interleaving): a wrapper of the session overload of
      `IMeetingAttendeeRepository.ListByMeetingIdAsync` runs a second command to completion right after the publish
      has read the rows inside its transaction.
      - **add between the check and the commit:** an attendance-mandatory meeting, every row marked in the draft; the
        hook adds a required attendee (200). The publish reruns and answers 409
        `MEETING_MINUTES_ATTENDANCE_INCOMPLETE`; the minutes stay a draft at their version, and the meeting stays
        `Scheduled`. After the new attendee is marked, the publish answers 200;
      - **remove between the check and the commit:** the hook removes an attendee the draft marks; the publish
        reruns and answers 200 (a removed attendee is no longer required);
      - **add after the commit:** a wrapper on the add's side lets its checks before the transaction pass, then the
        publish commits, then the add's transaction runs: 409 `MEETING_COMPLETED`, and no row is written;
      - **gate row (S16-7):** the review-meeting task of S16-7, with the hook adding a required attendee: the publish
        answers 409, and `HasUnlockedReviewMeetingAsync` stays `false`.

      Sabotage: drop the meeting write from `AddMeetingAttendeesHandler`, then the add-between row and the gate row
      are red (the publish commits 200 with an unmarked required attendee, and the gate opens). Run the S16 check on
      rows read without the session, before the transaction, then the add-between row is red (the publish's
      transaction starts after the add committed, and nothing conflicts). Keep only the lifecycle check before the
      transaction in the add, then the add-after row is red (a row is written onto the completed meeting).

**Failure paths.** An attendee added after the draft was saved → 409 until marked, also when the add commits while
the publish runs (S16-8). A stale `ExpectedVersion` → 409 (existing). No `minutes-publish` → 403. A caller who cannot
view the meeting → 404 (S28's write guard; S15 for confidential meetings). An attendee add or remove on a meeting
that was published meanwhile → 409 `MEETING_COMPLETED`, nothing written (S16-8). An attendee add or remove, or a
publish, that meets the other side three times in a row → the existing 503, nothing written. No Platform transaction
available → 503 for the add and the remove (S16-8).

**Tests.** Unit test of the rule; HTTP publish 409 then 200; the S16-7 gate row; the S16-8 race rows; the attendee
add's audit record names the meeting (`EntityId` = its id, pre-review 3 F-61). Sabotage: skip the check, then the 409
test and the S16-7 gate row are red; and the three S16-8 sabotages.
**L10n:** 7 languages. **Permissions:** unchanged. **Tenant isolation:** unchanged. **Audit:** `PublishMinutesCommand`
and `CorrectPublishedMinutesCommand` stay in known debt (Q14, §25). `AddMeetingAttendeesCommand` moves to path `a`
(S16-8); `RemoveMeetingAttendeeCommand` stays in known debt. **Depends on:** S14 (switch only); S28 (the 404 failure
path; review 02 F-16); S25 (the audit category and the carrier for the `AddMeetingAttendeesCommand` record; review 09
F-57); the environment prerequisite of §24.26 (c), measured by the CT (pre-review 3 F-63). **Estimate:** 1–2 prompts (1 before fix round 8; S16-8 adds the two attendee transactions, the in-transaction
check and four race rows).

### 24.12 S17 — Note and outcome per agenda item

**Status: draft / not approved.** Pre-load item 3 (§5.7). Plan §5.2 first row. This is the base that a later
multi-task review needs; that review stays out of scope (§24.2).

**What the user gets.** In the minutes, each agenda line has a discussion note and an outcome. They are frozen with
the published version and carried into corrections.

**Files / areas.**
- `Domain/Entities/Meetings/MeetingMinutesVersion.cs` (`AgendaNotes`, new embedded `MinutesAgendaNote` type in its
  own file).
- `MeetingModels.cs`: `SaveMinutesDraftRequest.AgendaNotes` and `CorrectPublishedMinutesRequest.AgendaNotes`
  (nullable), and DTOs.
- `MinutesCommandHandlers.cs` and `MeetingQueryHandlers.cs`.
- `MinutesEditor/` (new partial `_AgendaNotes.cshtml`), `minutes-editor.js` and its l10n.
- resx in 7 languages; `MEETINGDETAIL` help.

**Acceptance criteria**
- [ ] S17-1 — A minutes version stores `AgendaNotes[]`. Versions written before R1 read as an empty list.
- [ ] S17-2 — `SaveMinutesDraft`: `AgendaNotes = null` keeps the draft's current notes and `[]` clears them. Each
      `AgendaItemId` must be an agenda item of this meeting (400 `MEETING_AGENDA_ITEM_NOT_FOUND`), with no duplicates
      (400 `MEETING_MINUTES_AGENDA_NOTE_DUPLICATE`). Note ≤ 4000 and Outcome ≤ 1000. A row with both empty is dropped.
      At most 100 rows.
- [ ] S17-3 — `AgendaTextSnapshot` is taken **on the server** from `MeetingAgendaCodes.TextFor(item)` at save time
      and never from the client. A carried-forward line keeps its code.
- [ ] S17-4 — Publish freezes the notes with the version (K4). `CorrectPublishedMinutes` with
      `AgendaNotes = null` copies them from the corrected version, and the corrected version stays byte-identical.
- [ ] S17-5 — `GET /{id}/minutes` returns `AgendaNotes` for each version. In the editor, each line shows Note and
      Outcome text areas (Enter adds a new line; Ctrl/⌘+Enter saves, UXH-001 §3). Published versions are read-only.
- [ ] S17-6 — An agenda line deleted after a note was saved: the note is kept with its snapshot and labelled "line
      removed", and publishing is allowed.
- [ ] S17-7 — The report and export (§23) are unchanged in R1 (regression test). Adding outcomes to the report is
      follow-up §24.24.

**Failure paths.** An agenda id from another meeting → 400. A published version → 409 (existing). Stale version →
409. No `minutes-write` → 403. A caller who cannot view the meeting → 404 (S28; S15 for confidential meetings).

**Tests.** Unit and HTTP tests; a real-Mongo round trip of a published version. Sabotage: accept the client's snapshot
text, then the snapshot test is red. **L10n:** 7 languages. **Permissions:** unchanged (`minutes-write`,
`minutes-publish`). **Tenant isolation:** unchanged. **Audit:** the minutes commands stay in known debt (Q14).
**Depends on:** S28 (the 404 failure path; review 02 F-16). **Estimate:** 2 prompts.

### 24.13 S18 — Mandatory agenda items for quality-record types

**Status: draft / not approved.** Pre-load item 5 (§5.7). ISO 9001:2015 §9.3.2.

**What the user gets.** QA can list agenda lines that a quality-record type must always discuss. Every new meeting of
that type gets them. They cannot be removed or reworded, and the minutes cannot be published without an outcome for
each one (Q6).

**Files / areas.** `MeetingType.cs` (`MandatoryAgendaItems`), `AgendaItem.cs` (`IsMandatory`), the type validators,
`MeetingCommandHandlers.cs` (create and type-change insertion), `AgendaItemCommandHandlers.cs` (refusals),
`MinutesCommandHandlers.cs` (S18-5), the type form (list editor shown only when "Quality record" is ticked), the
detail agenda (lock), resx in 7 languages, `MeetingCapabilities.MandatoryAgendaEnforced = true`, and the
`MEETINGTYPES` / `MEETINGDETAIL` help. Audit: `UpdateAgendaItemCommand` and `DeleteAgendaItemCommand` move to path
`a` (§25), and their rows follow S15-7's names-only rule on a confidential meeting (pre-review 1 F-40): test through
the real `AuditBehavior` that an update and a delete of a line on a confidential meeting record `Text` as a name and
not its text, with the sabotage of S15-7.

**Acceptance criteria**
- [ ] S18-1 — `MandatoryAgendaItems` (≤ 20 × ≤ 200) is accepted only when `IsQualityRecord = true` (400
      `MEETING_TYPE_MANDATORY_AGENDA_REQUIRES_QUALITY_RECORD`). A line may not repeat an `AgendaTemplate` line (400
      `MEETING_TYPE_AGENDA_LINE_DUPLICATED`).
- [ ] S18-2 — Every meeting of such a type created after this slice gets the mandatory lines from the **server**,
      with `IsMandatory = true`, whatever the client sends. This holds for the Create page, follow-ups (S7), series
      instances (S11) and the Task Center's review meeting (S4, `ScheduleReviewMeetingForTaskHandler`, which sends
      `CreateMeetingCommand` with no agenda, `MeetingTaskBridgeCommandHandlers.cs:457-468`; pre-review 2 F-51). Order: carried-forward lines first (K6), then mandatory lines in the type's order, then all
      other lines. For follow-ups, this order relies on S25's re-sequencing step in the follow-up handler (S25-8),
      because the carried lines are written after `CreateMeetingCommand` returns.
- [ ] S18-3 — `DeleteAgendaItem` on a mandatory line → 409 `MEETING_AGENDA_ITEM_MANDATORY`. Changing its text through
      `UpdateAgendaItem` → the same 409. `ReorderAgenda` is allowed.
- [ ] S18-4 — When `UpdateMeeting` changes the type to one with mandatory lines, the missing lines are added and none
      are removed. Lines already flagged keep the flag if the type changes away.
- [ ] S18-5 — (Owner answer Q6 = yes, 2026-10-27.) Publish or correct of a meeting that has mandatory lines is
      refused with 409 `MEETING_MINUTES_MANDATORY_OUTCOME_MISSING` unless each mandatory line has a non-empty Outcome
      in `AgendaNotes` (S17). **Review-meeting gate (pre-review 2 F-51):** as in S16-7, this keeps the task's
      `submitReview` and `complete` actions disabled until every mandatory line of the review meeting has an outcome
      and the minutes are published (the existing `reviewMeetingPolicy` gate, `ReviewMeetingGateReader.cs`, unchanged).
      Test (HTTP, real Mongo): a review meeting scheduled from the Task Center on a quality-record type with two
      mandatory lines has both lines (S18-2); a publish with one outcome missing gets 409 and the task's gate stays
      `false`; with both outcomes, 200 and `true`. Sabotage: skip the S18-5 check, then the gate row is red.
- [ ] S18-6 — Meetings created before this slice are not backfilled and not blocked.
- [ ] S18-7 — In the UI, a mandatory line shows a lock and the text "required for quality records (ISO 9001 §9.3.2)",
      and no edit or delete control is rendered for it.
- [ ] S18-8 — `MandatoryAgendaEnforced` is `true`, and S14's note changes to the retention-only text.
- [ ] S18-9 — The list content is **QA data**. No code seeds it. The §9.3.2 a–f inputs (status of actions from
      earlier reviews; changes in issues; QMS performance; adequacy of resources; risk actions; improvement
      opportunities) are named in the help text only as an example.

**Failure paths.** A non-quality type with a list → 400. Deleting a mandatory line → 409. No `types-manage` → 403. An
unknown agenda id → 404 (existing).

**Tests.** Create through all four paths (page, follow-up, series sweep, Task Center review meeting) and assert the
lines and the flag. Refusal tests. The S18-5 review-meeting gate row. Sabotage: let the client agenda replace the server insertion, then S18-2 is red. **L10n:** 7 languages.
**Permissions:** `types-manage` to set the list; `update` to edit the agenda (unchanged). **Tenant isolation:**
unchanged. **Depends on:** S17 (for S18-5), S15 (type commands already audited), S14, S25 (the agenda ordering on
create and follow-up). **Estimate:** 1–2 prompts.

### 24.14 S19 — Main type and subtype default fields (backend)

**Status: draft / not approved.** Scope A. Work list Dalga 4.1.

**What the user gets.** Nothing visible yet (S20 draws the screens). The backend can store main types, link each
subtype to one, and hold all of the manager's per-subtype defaults.

**Files / areas.**
- New `Domain/Entities/Meetings/MeetingCategory.cs`, and `Enums/Meetings/MeetingEnums.cs` (`MeetingParentRule`).
- `MeetingType.cs` (§24.4 fields).
- `Domain/Repositories/IMeetingRepositories.cs` and `Infrastructure/Persistence/Repositories/MeetingRepositories.cs`
  (`MeetingCategoryRepository : TenantRepository<MeetingCategory>`).
- `Infrastructure/Persistence/Schema/PlatformCollections.cs` (`MeetingCategories = "meeting_categories"`) and
  `PlatformSchemaManifest.Meetings.cs` (partial unique index on non-deleted rows).
- New GR-named files `Commands/{Create,Update,Delete,BulkDelete}MeetingCategoryCommand.cs`,
  `Queries/GetMeetingCategory{List,ById}Query.cs`, `Handlers/CommandHandlers/{…}MeetingCategoryHandler.cs`,
  `Handlers/QueryHandlers/GetMeetingCategory{List,ById}Handler.cs` and `Validators/{Create,Update}MeetingCategoryValidator.cs`.
- `MeetingModels.cs`, the type validators and handlers, `API/Controllers/MeetingCategoriesController.cs`
  (`api/v1/meetings/categories`), `MeetingsController.cs` (`lookups/positions`, grouped `lookups/types`), the
  `DependencyInjection.cs` lines, and the audit ledger.

**Acceptance criteria**
- [ ] S19-1 — Collection `meeting_categories` with the **partial** unique index `ux_meeting_categories_tenant_name`
      on `(TenantId, Name)` filtered to `IsDeleted == false` (§24.4), verified against the live index list. Endpoints `GET/POST categories`,
      `GET/PUT/DELETE categories/{id}` and `POST categories/bulk-delete` exist under `types-manage`.
- [ ] S19-2 — Delete and bulk delete are soft deletes. Each row still referenced by a non-deleted subtype is refused
      with 409 `MEETING_CATEGORY_IN_USE`. Bulk delete reports deleted and refused ids separately (K12).
- [ ] S19-3 — Subtype create/update require `MeetingCategoryId` (400 `MEETING_CATEGORY_REQUIRED` /
      `MEETING_CATEGORY_NOT_FOUND`) and accept every §24.4 field with the §24.5 rules.
- [ ] S19-4 — Deploy writes **nothing** to existing `meeting_types` rows. A real-Mongo test inserts a pre-R1 shaped
      row and reads it with category `null`, empty lists and the defaults.
- [ ] S19-5 — `GET lookups/types` returns each subtype with category id, name and sort order plus its default
      fields. Order: category sort order, category name, subtype sort order, subtype name. Rows with `null` category
      come last in the "Unassigned" group (its name is localized in the UI, not sent by the API).
- [ ] S19-6 — `GET lookups/positions` (`types-manage`) lists tenant positions through `GetPositionsQuery`. Position
      ids written on a subtype are checked the same way.
- [ ] S19-7 — `ux_meeting_types_tenant_name` is unchanged (R1-D3), shown by an index test.
- [ ] S19-8 — Audit: the four category commands use path `a`, and `DeleteMeetingTypeCommand` moves to path `a`
      (§25). `AuditTrailStandardTests` is green.
- [ ] S19-9 — Re-create and delete again (review 01 F-7): a real-Mongo test creates main type "X", deletes it,
      creates "X" again and deletes it again. Both deletes succeed, and a second **live** "X" is still refused (409
      `MEETING_CATEGORY_NAME_DUPLICATE`). Today's subtype index has the same defect; R1 does not change it (R1-D3,
      S19-7), and it is recorded in §24.24.
- [ ] S19-10 — **S28-2's write-guard scan and the category commands (pre-review 2 F-49).** S28-2 puts in scope every
      handler under `Features/Meetings/Handlers/CommandHandlers/` whose command (or carried request model) has a
      member named `Id`, and the existing command pattern gives update and delete an `Id`
      (`MeetingTypeCommands.cs:9-12`). So `UpdateMeetingCategoryHandler` and `DeleteMeetingCategoryHandler` are in
      scan scope from S19 on (`BulkDeleteMeetingCategoryCommand` carries `Ids` and is not). S19 adds both classes to
      the S28-1 exception list, with this reason: the `Id` is a main-type id, a main type is tenant configuration
      under `types-manage` with no organizer or attendees, and neither handler reads or writes a meeting row, so
      `CanView` has nothing to decide. Test: the S28-2 guard is green with the two names added. Sabotage: remove one
      name from the list, then the guard is red and names that class.

**Failure paths.** Duplicate category name → 409 `MEETING_CATEGORY_NAME_DUPLICATE`. Stale version → 409. A category
or position id from another tenant → 400 not-found. No `types-manage` → 403. Deleting a category in use → 409.

**Tests.** Real-Mongo index and deserialization tests; HTTP CRUD with tenant isolation. Sabotage: remove the in-use
check, then the delete test is red. Change the type index, then the S19-7 test is red. **L10n:** reason codes in 7
languages (bridge). **Permissions:** `types-manage`. **Tenant isolation:** `TenantRepository`, tenant-first index.
**Depends on:** S15, because S19 changes the type create and update commands that S15 moves to path `a` (R1-D12;
review 01 F-5); S28, because S19-10 extends S28-2's exception list (pre-review 2 F-49). **Estimate:** 2 prompts.

### 24.15 S20 — Type screens and grouped type picker

**Status: draft / not approved.** Scope A (screens).

**What the user gets.** A "Main types" screen. A subtype list grouped by main type, with an "Unassigned" group. A
subtype form with every default field. A type picker on the meeting form that is grouped by main type.

**Files / areas.**
- New Slim screen `Views/Meetings/MeetingTypeCategories/` (`Index.cshtml`, `_Filter.cshtml`, `_DataTable.cshtml`
  `data-dt-standard="v2"` `data-dt-data-mode="client"`, `_IndexL10n.cshtml`, `_CreateEditOffcanvas.cshtml`,
  `_DetailsQuickView.cshtml`, `MeetingTypeCategoriesIndex.cs`), `wwwroot/assets/js/Meetings/categories/{index.js,index.l10n.js}`,
  and `Resources/Views/Meetings/MeetingTypeCategories/MeetingTypeCategoriesIndex.{en,tr,fr,es,zh,ar,ru}.resx`.
- The Web `MeetingsController.cs` page and proxy actions.
- A manifest page `MEETING_TYPE_CATEGORIES` (route `/Meetings/MeetingTypes/Categories`, parent `MEETING_TYPES`,
  nav-hidden, `types-manage`).
- `Nav.Page.MEETINGTYPECATEGORIES` and `Help.MEETINGTYPECATEGORIES.*` in 7 languages.
- `Views/Meetings/MeetingTypes/*` and `types/*.js`.
- `Views/Meetings/_Form.cshtml` and `form.js` (grouped picker).

**Acceptance criteria**
- [ ] S20-1 — The main-type screen follows the GR Slim file set and states `Layout = "_LayoutTenantShell"`.
      `verify_datatable_page.py --area Meetings --module MeetingTypeCategories --reference slim --data-mode client`
      PASS, with `data_mode: client` and `data_mode_max_rows: 100` (the catalogue has 23 main types). The create/edit
      offcanvas is `data-dt-primary="enter"` and the delete confirm is `chord`.
- [ ] S20-2 — The subtype list has a "Main type" column and filter, is ordered by main type, and shows the
      "Unassigned" group with its count. `verify_datatable_page.py --area Meetings --module MeetingTypes` passes, or
      every gap is reported under the touch protocol (BL-440).
- [ ] S20-3 — The subtype form requires a main type (an unassigned row cannot be saved without one) and shows every
      §24.4 field with inline help: the list of automatic placeholders next to the title template, a position search,
      a recurrence frequency with interval, and the parent rule.
- [ ] S20-4 — The type picker on the meeting create and edit forms is grouped (`optgroup`) by main type, with
      "Unassigned" last.
- [ ] S20-5 — The new page ships with its help text in 7 languages, so the ledger does not grow. The `MEETINGTYPES`
      help is updated.
- [ ] S20-6 — Without `types-manage`: no page, no skeleton, no help (UAS-001).

**Failure paths.** Server refusals (duplicate, in use, required) show as localized field or toast messages. A stale
version → reload prompt.

**Tests.** JS screen tests, `verify_datatable_page`, RESX parity, `NavManifestL10nGuardTests` for the new page code,
and a browser smoke test. Sabotage: drop the `optgroup` mapping, then the grouped-picker JS test is red. **L10n:** 7
languages. **Permissions:** `types-manage` (screens), `read` (picker). **Tenant isolation:** server side, unchanged.
**Depends on:** S19 (and S15 and S18 if their fields are shown). **Estimate:** 2 prompts.

### 24.16 S21 — Daily frequency and series title template

**Status: draft / not approved.** §5.6 items 5 and 6, and §5.7 "Tekrar". Work list Dalga 4.3.

**What the user gets.** A series can repeat daily. A series can carry a title template whose date placeholders are
filled in separately for each meeting.

**Files / areas.** `MeetingEnums.cs` (`Daily = 4`), `Services/MeetingSeriesSchedule.cs`, `MeetingSeries.cs`
(`TitleTemplate`), `GenerateDueMeetingSeriesHandler.cs`, a new `Services/MeetingTitleTemplate.cs` and its JS twin
`wwwroot/assets/js/Meetings/title-template.js` with **one shared fixture table**, the series views and JS, resx in 7
languages, and the `MEETINGSERIES` help. Audit: `CreateMeetingSeriesCommand`, `UpdateMeetingSeriesCommand` and
`GenerateDueMeetingSeriesCommand` move to path `a`, and their ledger lines (L77, L172, L118) are removed from
`tests/architecture/audit-ledger/Diten.Platform.md`. S21 changes what the sweep writes: the title from the template,
and the claim advanced on skipped days (review 01 F-2).

**Acceptance criteria**
- [ ] S21-1 — `MeetingSeriesFrequency.Daily = 4` is appended, and both the stepping and the occurrence-index switch
      in `MeetingSeriesSchedule` handle it (unit tests across a month and a year boundary).
- [ ] S21-2 — (Owner answer Q8 = yes, 2026-10-27.) A daily occurrence that falls on a non-working day of the
      tenant's working calendar is **skipped**: the claim advances, no meeting is created, and the sweep response
      counts it as skipped.
- [ ] S21-3 — If `MeetingSeries.TitleTemplate` is set, each generated title is the template rendered for that
      occurrence's start in the tenant time zone. A template with a non-automatic placeholder → 400
      `MEETING_SERIES_TITLE_PLACEHOLDER_NOT_AUTO`. If it is null, the title is `Name` as today.
- [ ] S21-4 — The C# and JS renderers pass the **same** fixture table (ISO week across 31 Dec / 1 Jan, quarter
      edges, a tenant zone different from UTC).
- [ ] S21-5 — The series form offers Daily and the title template. 7 languages. The help is updated.
- [ ] S21-6 — `GenerateDueMeetingSeriesCommand` writes an audit row on path `a`: series id, occurrence, outcome
      (created, created-unchained, skipped or failed: the four values of §25; `created-unchained` comes from S28-11's
      unchained fallback), the created meeting id, the previous meeting id for `created-unchained`, and no titles of
      confidential meetings. A test asserts each of the four outcome values (review 04 F-28 a). These are facts only
      the handler knows (the command carries `NowUtc`, `MaxSeries` and the correlation id), so they go through S25's
      post-handler carrier `MeetingAuditFacts`, whose recording S25-7 measures (review 05 F-30). Before this, the
      slice measures that `AuditBehavior` accepts a command sent with no user (§24.27). If it does not, the slice
      stops and reports.

**Failure paths.** Interval < 1 → 400 (existing). A user placeholder in a series template → 400. A sweep with the job
disabled → nothing generated, as today (BL-536, a configuration question).

**Tests.** Schedule unit tests; the fixture parity test. Sabotage: change `{Week}` in JS only, then the parity test is
red. Remove the skip rule, then the working-day test is red. **L10n:** 7 languages. **Permissions:** `series-manage`.
**Tenant isolation:** unchanged (the sweep already runs inside each tenant's `TenantScope`). **Depends on:** S25 (the
follow-up command the sweep calls is already on path `a`) and S28 (S21-6's `created-unchained` outcome comes from
S28-11's unchained fallback; review 04 F-28 a). **Estimate:** 1–2 prompts (2 with the working-calendar skip,
which the owner approved).

### 24.17 S22 — Create-form auto-fill of the other fields

**Status: draft / not approved.** Scope B. §5.5 question 1. §5.6 "Ekranda doldurma". Work list Dalga 4.2. **Revised
by the owner's "ekle-uc" (2026-10-27):** agenda at create moved to its own early slice **S25** (§24.28). S22 keeps the
auto-fill of every other field and builds on S25's agenda list.

**What the user gets.** Choosing a subtype fills the form, following the manager's text:
- Title = the title template.
- Type = main type / subtype.
- Place = the default place.
- Start = chosen by the user. End = Start + the default duration.
- Description = the description template.
- Participants = the holders of the default positions.
- Follow-up-of = according to the parent rule.
- Agenda = the template lines. These are already on the form since S25. S22 adds S18's mandatory lines as locked rows.

**Files / areas.**
- `MeetingCommandHandlers.cs` (create), `Validators/MeetingValidators.cs` (placeholder rule on create and update).
- New GR-named query files `GetMeetingTypeDefaultAttendeesQuery`, `GetPreviousMeetingSuggestionQuery` and their
  handlers.
- `API/Controllers/MeetingsController.cs` and the Web proxy.
- `Views/Meetings/_Form.cshtml`, `Create.cshtml`, `form.js`.
- resx in 7 languages; the `MEETINGCREATE` help.

**Acceptance criteria**
- [ ] S22-1 — Choosing a subtype fills Title, Location, End (Start + `DefaultDurationMinutes`, recomputed when Start
      changes unless End was edited by hand), Description, Attendees and Follow-up-of, and refreshes S25's agenda
      list. Automatic placeholders re-render when Start changes. User placeholders are highlighted. If the user changes
      the subtype after editing a field, the form asks before overwriting it (`showConfirm`).
- [ ] S22-2 — *Moved to S25 (S25-2).*
- [ ] S22-3 — *Moved to S25 (S25-4).*
- [ ] S22-4 — *Moved to S25 (S25-5).*
- [ ] S22-5 — `GET lookups/type-default-attendees?meetingTypeId=` (`create`) returns the **eligible current holders**
      of the subtype's positions, plus the positions nobody holds (shown as a warning, never a block; BL-356). It
      returns holders only for positions named on that subtype, so it cannot be used to enumerate arbitrary positions.
- [ ] S22-6 — `GET lookups/previous-meeting?meetingTypeId=&before=` (`read`) returns the latest meeting of that
      subtype before Start that the caller **can view** (`CanView`, including the S15 rule). It is used as the
      pre-selection for `PreviousInSeries`. The picker is shown for `UserSelects` and hidden for `None`.
- [ ] S22-7 — A title with an unfilled `{Name}` → 400 `MEETING_TITLE_PLACEHOLDER_UNFILLED` on create and update.
- [ ] S22-8 — *Moved to S25 (S25-6).*
- [ ] S22-9 — `ParticipantSelectionHint` is shown next to the attendee picker. The `MEETINGCREATE` help describes the
      auto-filled fields.
- [ ] S22-10 — S18's mandatory lines appear on the create form's agenda list as locked rows as soon as the subtype is
      chosen. The server still adds them on its own (S18-2), so the form only previews them and is not the authority.

**Failure paths.** A subtype without templates → nothing is filled and the form works as today. A position with no
holder → a warning. No visible previous meeting → empty. No `create` → 403 on the lookups and no Create button.

**Tests.** Lookup HTTP tests (tenant, permission, confidential); placeholder validator tests; JS form tests (the
overwrite confirm, End recompute). Sabotage: let the previous-meeting lookup skip `CanView`, then the confidential
lookup test is red. **L10n:** 7 languages. **Permissions:** `create` and `read` (no new key). **Tenant isolation:**
the lookups use tenant-scoped repositories and the existing eligibility query. **Depends on:** S25, S18, S19, S20,
S21. **Estimate:** 1–2 prompts (it was 2 before the agenda part moved to S25).

### 24.18 S23 — Repeat on create

**Status: draft / not approved.** Scope B. §5.5 question 1 ("Tekrarla"). R1-D7.

**What the user gets.** A "Repeat" option on the create form. When it is ticked, the meeting is created and a series
starts from it. Later instances are generated as for any series, and the Series page remains the place to manage
them.

**Files / areas.** `MeetingModels.cs` (`CreateMeetingRequest.Repeat`: frequency, interval, end, lead time, series
name, title template), `MeetingCommandHandlers.cs` (create sends `CreateMeetingSeriesCommand`),
`MeetingSeriesCommandHandlers.cs` (adopt `CreatedFromMeetingId`), `MeetingSeries.cs`, the schema manifest
`PlatformSchemaManifest.Meetings.cs` (a **partial** unique index, S23-4; review 06 F-33), `_Form.cshtml`, `form.js`,
resx in 7 languages, and the `MEETINGCREATE` / `MEETINGSERIES` help.

**Acceptance criteria**
- [ ] S23-1 — The Repeat panel is rendered only for holders of `series-manage` (Q9). Its frequency and interval
      default from the subtype's default recurrence. An event-based or empty default means Repeat is off. The series
      name is pre-filled with the subtype name and can be edited.
- [ ] S23-2 — After the meeting is created (`isNew`), the server sends `CreateMeetingSeriesCommand` with:
      `CreatedFromMeetingId` = the meeting; `StartsAt` = the meeting's start; `DurationMinutes` = End − Start;
      type, organizer, attendees and location from the meeting; `TitleTemplate` = the title with user placeholders
      filled and automatic ones kept; `ChainAsFollowUp` = `true` unless the parent rule is `None`.
- [ ] S23-3 — The adopted meeting is occurrence 0. `LastGeneratedMeetingId`, `LastGeneratedAt` and
      `LastProcessInstanceId` are set, so a sweep run right afterwards generates **no** duplicate first meeting
      (test).
- [ ] S23-4 — A meeting is adopted by at most one series. A retried create does not create a second series.
      **The index (review 06 F-33).** `ux_meeting_series_tenant_created_from_meeting` on `(TenantId,
      CreatedFromMeetingId)`, `Unique = true`, with `PartialFilterExpression` = `{ CreatedFromMeetingId: { $type:
      "binData" } }`. It is **not** sparse: a compound sparse index holds every document that has any of its fields,
      and `TenantId` is always present, so every unadopted series of a tenant would share the key `(TenantId, null)`.
      A `$exists: true` filter is not enough either: Platform writes a `Guid` as BSON binary
      (`GuidRepresentation.Standard`, `PlatformBsonSerializers.cs:29`; `DependencyInjection.cs:291`) and a null
      `Guid?` as BSON null, because the only registered convention pack is ignore-extra-elements
      (`PlatformBsonConventions.cs:46-49`). The module already records this Mongo rule for
      `RecordLink.IdempotencyKey` (`PlatformSchemaManifest.Meetings.cs:33-37`). Series written before S23 have no
      such field, and today's series create writes none (`MeetingSeriesCommandHandlers.cs:103-120`); both stay outside
      the index. Real-Mongo test: in one tenant, two series stored without the field (the legacy shape) and two new
      series created without adoption are written and the index is built over them, with no error; a second series
      with the same `CreatedFromMeetingId` in that tenant is refused with a duplicate key; the same id in another
      tenant is accepted. Sabotage: drop the partial filter (or use `$exists: true` instead), then the four-series row
      is red (duplicate key on the second null).
- [ ] S23-5 — Partial success is visible (K12). If the series fails (duplicate name, no permission), the meeting is
      still returned with 201 together with `series: { created: false, reasonCode }`, and the UI says "Meeting created;
      repeat was not set" with the reason and a link to the Series page.
- [ ] S23-6 — No third creation path: a source-scan guard asserts that a `Meeting` is constructed only inside
      `CreateMeetingHandler`. Sabotage: add a construction elsewhere, then the guard is red.
- [ ] S23-7 — The form says honestly that later meetings are made by the background job (BL-536).
- [ ] S23-8 — **`CreatedFromMeetingId` is server-only (S28-11; review 02 F-13).** It is a parameter of
      `CreateMeetingSeriesCommand` itself, never a property of `CreateMeetingSeriesRequest` or of any other HTTP
      request model, so no HTTP body can bind it (today the command carries the request model,
      `MeetingCommands.cs:80-81`; `MeetingModels.cs:473-486`). Only `CreateMeetingHandler`'s Repeat step sets it, and
      only for a meeting it has just written (`isNew`). Adoption in `CreateMeetingSeriesHandler` loads that meeting
      through `MeetingWriteAccess` and applies `CanView` for the caller. **Review 03 F-23:** a creator who would not be
      able to view the meeting is already refused before anything is written (S28-10's up-front rule, 400
      `MEETING_CREATOR_CANNOT_VIEW`), so a refused adoption can only follow a concurrent change between the write and
      the adoption (for example, someone removes the creator from the attendees). That case gets no series, reported
      as partial success (S23-5) with its own reason code `MEETING_SERIES_ADOPTION_REFUSED` (7 languages, reason-code
      bridge), never `MEETING_NOT_FOUND`, because the 201 has just told the caller that the meeting exists. The
      meeting is not adopted.
      Source-scan test: no request model in `MeetingModels.cs` has a `CreatedFromMeetingId` property, and exactly one
      file sets the command's value. **HTTP test (review 03 F-23), which states the real invariant: no HTTP body can
      trigger adoption, whatever a field is called.** A `series-manage` holder who can view an existing meeting posts
      to the series create endpoint (`POST api/v1/meetings/series`) with that meeting's id in extra body fields
      (`createdFromMeetingId`, and the same id under other names, for example `adoptMeetingId` and `meetingId`). The
      series is created **without** adoption: its `CreatedFromMeetingId`, `LastGeneratedMeetingId`, `LastGeneratedAt`
      and `LastProcessInstanceId` are empty, and a sweep run when its first occurrence is due generates that first
      instance as for any new series.
      This holds
      because the controller builds the command from the request model (`MeetingSeriesController.cs:54`), so a
      trailing command parameter cannot be bound from the body. Sabotage: add the property to
      `CreateMeetingSeriesRequest` and pass it through in the controller, then both the source scan and the HTTP test
      are red. A test with a concurrent attendee removal gives `MEETING_SERIES_ADOPTION_REFUSED`.

**Failure paths.** Series name duplicate → partial success (S23-5). No `series-manage` → no panel, and the server
refuses only the series part. Interval < 1 → 400 before anything is written. Concurrent sweep → the existing claim
guarantees one instance per occurrence.

**Tests.** Handler and HTTP tests, a sweep-after-create test, the source-scan guard, the S23-4 real-Mongo index test
(review 06 F-33), and the S23-8 HTTP test (extra body fields never adopt). **L10n:** 7 languages (including `MEETING_SERIES_ADOPTION_REFUSED`).
**Permissions:** `create` + `series-manage`. **Tenant isolation:** unchanged. **Audit:** `CreateMeetingCommand` is
already path `a` (S25) and `CreateMeetingSeriesCommand` is path `a` (S21). **Depends on:** S21, S22; S28
(`MeetingWriteAccess` for the adoption, S23-8). **Estimate:** 2 prompts.

### 24.19 S24 — One-off type catalogue importer

**Status: draft / not approved.** Scope D. Work list Dalga 5.1 (this slice is the tool; the data is separate).

**What the user gets.** A `types-manage` holder uploads the meeting catalogue (main types and subtypes) as one file.
They first see a preview that lists what will be created, updated, left unchanged or reported, and then confirm.
Running the same file again changes nothing.

**File format (UTF-8 JSON, ≤ 1 MB, ≤ 200 rows; one object per subtype).** The keys are `mainType`,
`mainTypeSortOrder`, `subtype`, `sortOrder`, `titleTemplate`, `defaultDurationMinutes`, `defaultRecurrence`
(`Daily|Weekly|Monthly|Quarterly|Yearly|null`), `defaultRecurrenceInterval`, `defaultLocation`,
`defaultParticipantPositionCodes[]`, `participantSelectionHint`, `descriptionTemplate`, `parentMeetingRule`,
`defaultActionTaskTypeCode`, `agendaTemplate[]`, `mandatoryAgendaItems[]`, `isQualityRecord`, `requiresESignature`,
`attendanceMandatory` and `isConfidential`. On update, a `null` or absent key means **unchanged**. On create, it means
the default.

**Files / areas.** A new page `/Meetings/MeetingTypes/Import` (manifest `MEETING_TYPE_IMPORT`, parent
`MEETING_TYPES`, nav-hidden, `types-manage`; `Views/Meetings/MeetingTypeImport/Index.cshtml`; JS; resx in 7
languages; `Nav.Page.MEETINGTYPEIMPORT` and `Help.MEETINGTYPEIMPORT.*` in 7 languages). New GR-named
`Queries/PreviewMeetingTypeCatalogueImportQuery.cs` (writes nothing) and `Commands/ImportMeetingTypeCatalogueCommand.cs`
with their handlers and validators. Controller and proxy actions.

**Acceptance criteria**
- [ ] S24-1 — The page states `Layout = "_LayoutTenantShell"`, is reachable from the types list toolbar for
      `types-manage` only, and ships with its help text.
- [ ] S24-2 — A malformed file → 400 `MEETING_TYPE_IMPORT_FILE_INVALID`, naming the row and field. Nothing is written.
- [ ] S24-3 — `POST types/import/preview` **writes nothing** (a real-Mongo test counts documents before and after).
      For each row it returns `create` / `update` (with the changed field names) / `unchanged` / `conflict` /
      `error`, plus the unresolved task-type codes, the unresolved position codes and a plan hash.
- [ ] S24-4 — The idempotency key is (main type name, subtype name), trimmed and compared ordinal-ignore-case. An
      existing match is **updated**, never duplicated. Importing the same file a second time gives all `unchanged`
      and zero writes.
- [ ] S24-5 — A subtype name that exists under a **different** main type → `conflict`: skipped, reported, never
      moved. A subtype that exists with **no** main type ("Unassigned") → `update`, which assigns the main type. This
      is the bulk path for legacy rows (R1-D2).
- [ ] S24-6 — The QA flags (`isQualityRecord`, `requiresESignature`, `attendanceMandatory`, `isConfidential`,
      `mandatoryAgendaItems`) change only when the file states them explicitly, and the preview lists them in a
      separate "flag changes" block. **A change of an existing subtype's `isConfidential` runs the type stamp
      (pre-review 1 F-39; R1-D5; S15-11):** the commit calls `MeetingTypeConfidentialityStamp.ApplyAsync` for that
      subtype inside the S24-9 transaction, so false → true stamps its meetings and true → false runs the closing
      stamp before the flag is lowered, exactly as `UpdateMeetingTypeHandler` does. The importer has no other path to
      `Meeting.IsConfidential`.
- [ ] S24-7 — `defaultActionTaskTypeCode` is resolved against the tenant's active task types through
      `GetActiveTaskTypesQuery` (read-only). An unknown code, or a dual value such as `A / B`, leaves the field
      **empty** on create or **unchanged** on update, and is reported. No task-type data (MOD-0024) is ever written.
- [ ] S24-8 — Position codes are resolved through `GetPositionsQuery`. An unknown code is dropped from that row and
      reported.
- [ ] S24-9 — `POST types/import` recomputes the plan and refuses with 409 `MEETING_TYPE_IMPORT_PLAN_CHANGED` if its
      hash differs from the preview's. It writes main types first and then subtypes, in **one transaction** using the
      same Mongo session mechanism as `PublishMinutesHandler`. If that is not available for these repositories, the
      slice stops and reports to the CT instead of writing row by row. The S24-6 stamp writes are part of that one
      transaction: a failed stamp aborts the whole import, and no subtype flag and no meeting changes.
- [ ] S24-10 — Audited path `a`: one event `meetings.type-catalogue.imported` with the file SHA-256, the counts, the
      created ids and the updated ids with their changed field names, and for each subtype whose `isConfidential`
      changed, its id and `ConfidentialStampedMeetingCount` (§25).
- [ ] S24-11 — No catalogue data file is added to the repository by this slice.

**Failure paths.** File too large or too many rows → 400. Plan changed between preview and commit → 409. No
`types-manage` → 403 and no page. Cross-tenant: impossible by construction, because only the caller's tenant is read
and written.

**Tests.** Preview has no side effects; second-run idempotency; the conflict and legacy-assignment cases; code
resolution; the plan-hash 409. **Stamp through the importer (pre-review 1 F-39; real Mongo):** subtype T is
non-confidential and has a scheduled, a completed and a soft-deleted meeting. A file sets `isConfidential: true` for
T: the three meetings store `true` with `Version` + 1, the audit record names T with a stamp count of 3, and a
`read-all` non-participant gets 404 on each live one. A second file sets it `false`: the meetings still store `true`,
and the non-participant still gets 404. A third file sets it `true` again: nothing is stamped (count 0). A fault in
the stamp aborts the import, and T and its meetings are unchanged. Sabotage: skip the stamp call in the importer,
then the second file's rows are red (200 after the lowering). Remove the hash check, then the 409 test is red.
Sabotage: match on subtype name only (ignoring the main type), then the conflict test is red. **L10n:** 7 languages. **Permissions:** `types-manage`.
**Tenant isolation:** as stated. **Depends on:** S19 and S20 (S15 and S18 for their flags). **Data dependencies for
the real run:** the task-type catalogue load including `COM-ACTION`, `FIN-ACTION` and `ITG-ACTION` (MOD-0024,
§5.7), the position mapping (HR), the agenda texts (business owners), the flags (QA), and the QA process owner's name
(§5.7, still open). **Estimate:** 1–2 prompts.

### 24.20 Record codes (RCS-001) — recorded and deferred, no slice

**1. Meeting subtype and main type: class İKİSİ DE.** Like Görev Türü (RCS-001 §3), these are few, long-lived
records that people refer to by a meaningful code. The system proposes a code, and a change needs a reason that goes
to the audit trail (§2, AUD-001).
- Proposed prefixes: **`MTY`** for the meeting subtype (`MeetingType`) and **`MTC`** for the main type
  (`MeetingCategory`). RCS-001 §5.5 forbids one prefix for two record types, so the main type cannot share `MTY`.
- Measured at `826150ef4`: neither prefix is in the RCS-001 §3 table, and neither appears anywhere in the repository
  as a code prefix. (`MTY` appears only in the work list's uncommitted item 6a.)
- Both records are tenant-wide and belong to the group, not to one company, so the company part of the code is the
  **group prefix** (RCS-001 §5.3, the tenant setting, same value as `OrgPrefix`). Example: `GMG-MTY-000001`.

**2. Meeting instance (an identity number, for example for quality-record minutes): class OTOMATİK.** This is
separate from the meeting type. Meetings are a high-volume record, so the system issues the number and nobody may
change it (RCS-001 §2).
- Proposed prefix: **`MTG`**. It is not in the RCS-001 §3 table at `826150ef4`.
- ⚠ The string `MTG-` is already used in code. `WorkCenterNext/app.js:9626` builds a client-side calendar event id
  `MTG-${item.id}`. Test fixtures use `MTG-TEST-01` (`workcenter-next-fixture-contract.test.js:112`,
  `workcenter-next-resolvers.test.js:52`). `wcn-review-meeting-flow.test.js:53` is a guard that asserts **no**
  `MTG-` id appears in a source file. A real code such as `GMG-MTG-000042` contains `MTG-`. Before `MTG` is accepted,
  the owner or CT checks whether that guard or the app.js event id would clash. If it would, a different prefix is
  chosen.
- The company part is the company of the organizer's legal entity (RCS-001 §5.2: the company that first opened the
  record), or the group prefix if the owner decides that meetings are group-wide (open question Q12).

**Why none of these is built in R1.** The shared code-issuing service (BL-565, RCS-001 §5.12) does not exist, and
RCS-001 §5.12 and §6 forbid a module-local counter. **No R1 slice adds a `Code` field** to `MeetingType`,
`MeetingCategory` or `Meeting`. When BL-565 lands, the field goes into a later revision of this pack, using the RCS-001
§6 checklist: a reason field for İKİSİ DE, audit of the old and new code, an API that refuses edits for OTOMATİK, ASCII
only, and archived codes never reused. Existing records keep having no code (RCS-001 §2: the standard applies to new
records).

**Separate owner approval needed.** Adding the `MTY`, `MTC` and `MTG` rows to the RCS-001 §3 table means editing
`.antigravity/rules/record-coding-standard.md`. That is a **protected path** (AGENTS.md §4) and needs its own owner
approval. R1 does not do it.

### 24.21 Gateway / API routing decision for R1

```text
Decision: no gateway change needed.
```

Measured in `gateway/Diten.ApiGateway/ocelot.json` (worktree at `2904f4029`): `/api/v1/meetings` (GET, POST,
OPTIONS) and the catch-all `/api/v1/meetings/{everything}` (GET, POST, PUT, DELETE, OPTIONS) → `localhost:5057`
already exist. Every R1 endpoint (`categories`, `categories/{id}`, `categories/bulk-delete`, `lookups/*`,
`types/import/preview`, `types/import`, and from "ekle-uc" `{id}/attendees/{userId}/role`) falls under the catch-all.
S25 and S26 add no route: they extend `POST /`. The Web proxy has **no** catch-all, so every slice
adds explicit actions to `frontend/Diten.Web/Controllers/MeetingsController.cs` (§24.6). `ocelot.json` stays
integration-agent owned; R1 does not touch it.

### 24.22 R1 ready-for-dev checklist (to be ticked by the reviewer and the owner, not by the author)

- [ ] Independent review of this version (SOP §20.4) recorded, with no `UYGUN DEĞİL` and no open ENGEL.
- [ ] The owner answered or explicitly deferred each question in §24.25.
- [ ] The owner approved the slice order and estimates in §24.7, or reordered them.
- [ ] Golden Reference: Compact for the meeting and subtype screens and Slim for the main-type screen; backend GR
      naming, one type per file for new code (§24.6).
- [ ] Layout stated explicitly for every new view; data mode for the new screen (`client`, max 100 rows).
- [ ] Validation rules (§24.5) and failure paths (each slice) cover duplicate, missing, unauthorized, concurrency and
      cross-tenant cases.
- [ ] Permissions: existing keys only (§24.6). Q9 answered for Repeat.
- [ ] Audited Events (§25): every existing and new write command appears exactly once. The CT has decided Q13
      (audit category) and Q14 (K2 for the minutes commands).
- [ ] Page help: every new page code ships with `Help.{KOD}.Purpose/Audience/Step{n}/Step{n}Title` in 7 languages.
      Tour: `MEETINGS` and `MEETINGDETAIL` with their `data-tour` targets (S13).
- [ ] Teslim dilimleri (§26) covers every R1 slice and states its **required evidence level** (E1 to E5, SOP §23.1;
      card S-85). Each WP prompt names `Kapsanan dilim: DL-n` and carries that level.
- [ ] Live-use readiness (§24.26) has been reviewed with the owner. Data part (a) is entered before part (b).
- [ ] The findings of reviews 01 to 06 (F-1 to F-37), of pre-reviews 1 and 2 (F-38 to F-53; F-44 disputed and not
      applied), of review 09 (F-54 to F-57) and of pre-review 3 (F-58 to F-64) are closed in a new independent review
      of this version (list updated in R1 fix round 7, pre-review 2 F-50, and in R1 fix rounds 8 and 9). Open questions still to be answered or explicitly deferred by the owner: Q17, Q23, Q26, Q27 and Q28
      (§24.25). S25 does not start until Q23 is answered; yes → the shared mirror gets `["Meetings"] = 18` (written
      by this CT after the owner's explicit XMC-001 answer, reviewed by the library owner, per card S-90 §7c); no →
      `PlatformConfiguration` is used and Q13 is reopened. S28 is the first slice dispatched.
- [ ] The owner approved, one by one, the behaviour changes this revision carries that no owner answer covers yet
      (pre-review 2 F-50):
      - [ ] **Withheld content (pre-review 1 F-38, S15-12):** on a confidential meeting, the minutes write responses
            and the create replay carry `ContentWithheld = true` and no stored content, and the report and export show
            `MEETING_CONFIDENTIAL_CONTENT` in place of its decision text.
      - [ ] **Closing stamp (R1 fix round 6, pre-review 1 F-43, S15-11, R1-D5):** lowering a type's confidential flag
            first stamps every meeting of the type still stored `false`, in the same transaction. Since R1 fix round 8
            it is a backstop for rows written outside the type write guard; in normal operation it changes no row.
      - [ ] **Type write guard (R1 fix round 8, review 09 F-54, S15-11):** creating a meeting, and moving a meeting
            to another type, run in a Platform transaction that writes the type's document, so they need a MongoDB
            deployment with transactions (as minutes publishing does today; every environment is measured first,
            §24.26 (c), pre-review 3 F-63) and answer 503 without one; while a
            type's confidential flag is being changed, a create of that type, or the flag change, may answer 503
            after three conflicts in a row and can be retried.
      - [ ] **Lost create race (R1 fix round 8, review 09 F-55, S25-7):** of two identical creates at the same moment,
            the second answers 409 `MEETING_CONCURRENCY_CONFLICT` (today both answer success) and its retry answers
            200 with the first one's meeting (the §16 K11 box states it, pre-review 3 F-58); the audit record of a
            replay names the real meeting under its own replay event.
      - [ ] **Follow-up carry (R1 fix round 8, review 09 F-56, S28-10):** the follow-up link is written after the
            carried lines, a cut-off carry is completed by the retry, two completions at once give one 200 and one 409
            (without the index both would answer 200 and carry twice; pre-review 3 F-64), and the carried-line unique index is added only after a
            duplicate count of zero.
      - [ ] **Attendee changes and publishing (R1 fix round 8, review 09 F-57, S16-8, S27-9):** adding or removing an
            attendee, and changing a role, run in a Platform transaction that moves the meeting's `Version`, so they
            need transactions, an edit form of the meeting open in another tab gets one 409, and a change that meets
            a publish in flight may answer 503 after three conflicts in a row; a change on a meeting published
            meanwhile answers 409 `MEETING_COMPLETED`.
      - [ ] **Series of a confidential subtype (pre-review 2 F-46, S15-13):** visible only to its organizer and
            attendees; it follows the type's current flag, so it is visible again after the type is lowered; creating
            one for other people stays open.
      - [ ] **Review meeting agenda (pre-review 2 F-51, S25-5):** the Task Center's review meeting gets the type's
            template lines (and from S18 the mandatory lines), as Q7 does for follow-ups and series.
      - [ ] **Follow-up title (pre-review 2 F-53, S15-10):** an empty title field sends the placeholder text in the
            user's language; the server's fallback suffix stays " (devam)" as a recorded known deviation.
- [ ] The record inconsistencies in §24.23 have been reconciled by the CT, or explicitly accepted as known.

### 24.23 Record inconsistencies for the CT to reconcile (not fixed by R1)

1. **Header vs frontmatter.** The "Authority" paragraph (line 25) still says "This pack is `status: draft` and grants
   no code-start authority". The frontmatter says `status: ready-for-dev` (line 9, changed on 2026-09-11).
2. **Registry row.** `execution/registries/module-id-registry.md` row MOD-0357 says `planned` (line 185 at
   `2904f4029`). The pack cites `:160` in two places (lines 21 and in ADR-003), and that line number has drifted.
   ADR-003 "Sonuçlar" says the registry status is updated when the pack is approved.
3. **S12 not marked delivered.** §19 S12 and §23 still read as spec/ready-for-dev. S12 is in code: `340be2e7a`
   ("merge: S12 meeting report and action register (BL-396) into the meetings lane") and `bc0efda86` (report/export
   "snapshot, not a controlled copy" fix). The work list (§1) also says "15 slices, 14 on main; S10 half done; no
   slice has an acceptance record".
4. **Permission count.** §14 lists 9 keys, and §16 K9 says "All eight". The code has **10**:
   `MeetingPermissions.SeriesManage` (`platform.meetings.series-manage`, S11) is missing from §14. *(Closed by R2: §14 now
   lists `series-manage` and S30's `manage-all`, eleven keys, and §16 K9 says "All eleven".)*
5. **Commands that do not exist.** §3 and §14 list `DeleteMeeting`, `BulkDeleteMeeting` and `RescheduleMeeting`
   (and the routes `DELETE /{id}`, `POST /bulk-delete`, `POST /{id}/reschedule`). No such command exists in
   `services/Diten.Platform/src` (grep). The manifest still declares the `DELETE` and `BULK_DELETE` actions.
6. **Routes.** §9 says `/Meetings/Types`, `/Meetings/Types/Create` and `/Meetings/Types/{id}/Edit`. The code uses
   `/Meetings/MeetingTypes…`, `/Meetings/Series…` and `/Meetings/Report`, which §9 does not list.
7. **Missing `data_mode`.** Module-pack-standard §2 requires it for DataTable modules ("if missing, the pack cannot be
   ready-for-dev"), but the frontmatter has none. No Meetings `_DataTable.cshtml` declares `data-dt-data-mode`. R1
   does not edit the frontmatter (unmeasured screens are not written, §3). It proposes that the CT adds a
   `screens:` block after measuring: `Meetings` (server), `MeetingTypes` (client, measured maximum),
   `MeetingSeries` (client or server, measured), and from S20 `MeetingTypeCategories` (client, 100). **R3 [K18]:**
   `Meetings` is `data_mode: server`; `MeetingTypes` and `MeetingSeries` are `data_mode: client` with
   `data_mode_max_rows: 200` (proposal).
8. **Repo-scope paths.** §5 names `Configurations/MongoDbIndexConfigurations.cs`. The meeting indexes are actually in
   `Persistence/Schema/PlatformSchemaManifest.Meetings.cs`. The mailer `Infrastructure/Services/MeetingInviteMailer.cs`
   is not listed in §5.
9. **Missing sections.** Before R1 the pack had no `Audited Events` (AUD-001) and no `Teslim dilimleri` (CT-APR-02).
   R1 adds both (§25, §26).
10. **Golden Reference deviation in code.** Several public types share a file (`MeetingCommands.cs`,
    `MeetingTypeCommands.cs`, `MeetingCommandHandlers.cs`, `MeetingValidators.cs`), and the MeetingTypes and Series
    screens have no `Details.cshtml`. These are existing deviations. R1 does not refactor them.
11. **§18** still says "Owner has approved the S1–S10 slicing".
12. **§12** says `Meeting.MeetingTypeId` "must resolve … active", but `MeetingType` has no active flag. Deletion is
    refused while the type is in use (`MEETING_TYPE_IN_USE`).
13. **Minutes editor page code.** The manifest has no page code for `/Meetings/{id}/Minutes`. Which help code it
    shows is unmeasured (S13-7).
14. **Audit ledger.** All 25 existing Meetings write commands are in "Bilinen borç" (§25). The pack never stated this.

### 24.24 Follow-up items added by R1 (not in any R1 slice)

- Re-resolving default positions to people for each series instance (Q10).
- Agenda lines in the invite e-mail body and the `.ics` `DESCRIPTION` (the shared Notifications template seed).
  Confidential meetings never carry them.
- Per-agenda-item outcomes in the report and export (§23).
- A structured per-task outcome and gate for multi-task review meetings (Dalga 6; MOD-0024 gate, XMC-001).
- Visible record codes for `MeetingType` / `MeetingCategory` and the meeting identity number, after BL-565 (§24.20).
- "Busy only" display of confidential meetings in any future availability or other-person calendar view (Dalga 8),
  bound by S15-9.
- Retention and immutability of quality-record minutes (§22 D5; work list 9.3). `MeetingCapabilities.RetentionRuleActive`
  stays `false` until then.
- Fail-closed audit of publishing and correcting quality-record minutes (Q14 (d), AUD-001 §4.3 K2): today these two
  commands are in known debt; they move to the in-transaction audit path once K1 is closed. Owner to schedule.
- **Subtype index defect (review 01 F-7).** `ux_meeting_types_tenant_name` on `(TenantId, Name, IsDeleted)`
  (`PlatformSchemaManifest.Meetings.cs:131-136`) refuses the **second** soft delete of a name that was deleted,
  re-created and deleted again. The `meeting_series` index has the same shape (`:180-185`). The fix is the partial
  index S19 uses for main types. It is a schema change on an existing collection, so it is a **DL-1 correction** with
  its own WP row: drop and create the index, plus a re-create-and-delete test. R1 does not change it. **R3 [K17]:** this
  item is handled in DL-50 (S50). P1 changes only the attendee index; the type and series indexes stay as they are until
  P2. The second approver answered yes on 29 December (§24.46.2); until R4 is approved and its slice is merged the sentence before this note stays in force.
- **Server fallback suffix of a follow-up title (known deviation, pre-review 2 F-53).** `ScheduleFollowUpMeetingHandler`
  names a follow-up with no title "{source title} (devam)" (`MeetingFollowUpCommandHandlers.cs:79`; for a confidential
  source "{subtype name} (devam)", S15-10), a fixed Turkish word. From S15 the dialog always sends a localized title,
  so only a direct API call with no title gets it. Platform has no localizer; a 7-language fallback needs the request's
  locale on the command, the `MeetingReportExportDisclaimer` pattern. Owner to schedule.
- **Task side of BL-541.** Anything the Task Center itself shows about meetings beyond the related-record row S28
  handles is MOD-0024's (XMC-001). The masked-row alternative in Q24 was not chosen (owner answer Q24 = drop); it
  would be such a MOD-0024 change if it were ever wanted.

### 24.25 Open questions to the owner (R1)

1. **Q1 — Names and the "Unassigned" rule.** Are "Main type" / "Ana tür" and "Subtype" / "Alt tür" the right
   terms? Is R1-D2 (no backfill; legacy rows shown under "Unassigned" until assigned) accepted?
2. **Q2 — Unique subtype names.** Is R1-D3 accepted (no two subtypes with the same name, even under different main
   types)?
3. **Q3 — Confidential details.**
   (a) Should a platform operator (`IsPlatformActor`) also be excluded? Recommended: yes.
   (b) Invite e-mail and `.ics` show the subtype name instead of the title, and keep Location. Recommended: yes.
   (c) Should the report show a `read-all` holder a count of hidden confidential meetings? Recommended: no.
4. **Q4 — Confidentiality ratchet.** A meeting never becomes non-confidential through an edit (R1-D5). A mistaken
   flag needs a new meeting. Is that accepted?
5. **Q5 — Declined invitees.** Must they also be marked (absent or excused) before publishing an attendance-mandatory
   meeting? Recommended: yes.
6. **Q6 — Outcome for mandatory lines.** Must every mandatory agenda line have an outcome before publishing (S18-5)?
   Recommended: yes (ISO 9001 §9.3.3 evidence).
7. **Q7 — Template on follow-ups and series.** Should hand-scheduled follow-ups and series instances now get the
   subtype's agenda template from the server (S25-5, formerly S22-4)? This changes today's behavior. Recommended: yes.
8. **Q8 — Daily on non-working days.** Should Daily skip days the tenant's working calendar marks as non-working
   (S21-2)? Recommended: yes.
9. **Q9 — Who may Repeat.** Repeat on create is offered only to `series-manage` holders (recommended; no change to
   what each key means). The alternative is that every creator may repeat, which would change what
   `platform.meetings.create` grants.
10. **Q10 — Series attendees.** Recommended: a snapshot of people at series creation (as today). The alternative is
    re-resolving positions for each instance, which is follow-up work.
11. **Q11 — Importer file format.** Recommended: JSON. The CT converts the manager's Excel, and no new parser
    dependency is added. Is CSV or XLSX required instead?
12. **Q12 — Record-code prefixes.** `MTY` for the subtype, `MTC` for the main type, `MTG` for the meeting instance
    (OTOMATİK). Should a meeting's company prefix be the organizer's legal entity or the group? Adding the rows to
    RCS-001 §3 needs separate approval (protected path).
13. **Q13 — Audit category (CT).** Should a new `AuditCategory.Meetings` value be added (a shared enum,
    `Domain/Enums/AuditEnums.cs`; `Tasks = 16` is the precedent), or should the configuration events use
    `PlatformConfiguration`?
14. **Q14 — K2 for minutes (CT, AUD-001 §10 K10).** Are `SaveMinutesDraft`, `PublishMinutes` and
    `CorrectPublishedMinutes` K2 ("GxP record") for quality-record types? R1 leaves them in known debt either way. If
    they are K2, they cannot move to path `a` (it would create new K2 debt) and must wait for the in-transaction path.
    The CT also confirms that main-type, subtype and import commands are not K2 (this draft reads them as
    configuration).
15. **Q15 — S13 first.** Is putting page help and the tour first (before use, A7) accepted? Each later slice then
    updates the help text of the pages it changes.
16. **Q16 — Template language.** Templates (title, description, agenda) are tenant data in **one** language per
    subtype, not translated for each reader. Is that accepted?
17. **Q17 (carried from §5.7, still open).** The QA process owner's name. It blocks the real catalogue import (data),
    not the code.
18. **Q18 — the expected manager document (work list §6 item 6a).** When it arrives, R1 is compared with it, and the
    owner is asked about anything that conflicts before approval.

**Owner answers (2026-10-27, owner's word "hepsi-evet" in the CT · Toplantılar conversation, given to 14 plain-language
items the CT put to the owner).** These answers are part of the draft; they become binding only when this revision is
approved.

| Question | Answer |
|---|---|
| Q1 | Yes — "Ana tür / Alt tür" (en "Main type / Subtype"); R1-D2 accepted (no backfill, legacy rows under "Unassigned"). |
| Q2 | Yes — R1-D3 accepted (subtype names tenant-unique). |
| Q3 | Yes to all recommendations: (a) platform operators excluded; (b) invite mail and `.ics` show the subtype name, Location kept; (c) no hidden-meeting count in the report. |
| Q4 | Yes — the confidentiality ratchet (R1-D5) is accepted. |
| Q5 | Yes — declined invitees are also marked before publishing an attendance-mandatory meeting. |
| Q6 | Yes — every mandatory agenda line needs an outcome before publishing. |
| Q7 | Yes — follow-ups and series instances get the subtype's agenda template from the server (a behavior change). |
| Q8 | Yes — Daily skips non-working days (DL-21 therefore needs E5). |
| Q9 | Yes — Repeat on create only for `platform.meetings.series-manage` holders. |
| Q10 | Yes — series attendees are a snapshot at series creation. |
| Q11 | Yes — JSON; the CT converts the manager's Excel. |
| Q12 | Yes — `MTY` (subtype) and `MTC` (main type), class İKİSİ DE. **The meeting-instance prefix is NOT `MTG`:** `MTG-` is already used in code (`frontend/Diten.Web/wwwroot/assets/js/WorkCenterNext/app.js:9626`, guard `frontend/Diten.Web/tests/wcn-review-meeting-flow.test.js:53`, CT-measured 2026-10-27); a different prefix is chosen when the meeting number is built. Adding rows to RCS-001 §3 still needs separate owner approval (protected path). |
| Q13 | **CT decision (2026-10-27): append `AuditCategory.Meetings = 18`** to `services/Diten.Platform/src/Diten.Platform.Domain/Enums/AuditEnums.cs` (never renumber; stored values stay). Reason: every module that writes audit rows in Platform has its own category (`PortfolioDelivery = 15`, `Tasks = 16`, `ESignature = 17`); putting meeting events under `PlatformConfiguration = 4` would hide them among platform settings in any per-category filter or export. The slice that first writes a meeting audit row (S25) adds the value and any category label it needs, in 7 languages if the label is user-facing. |
| Q14 | **CT decision (2026-10-27), within AUD-001 §4.3–§4.4 and open item K10:** (a) `PublishMinutesCommand` and `CorrectPublishedMinutesCommand` are treated as **K2 class**, because for quality-record types the published minutes are a GxP record (AUD-001 §4.3 "GxP kaydı"; the command, not the row, carries the class). They stay in the ledger's known debt; **no R1 slice moves them to path `a`** (that would create new K2 debt, §4.4), even where S16, S17, S18 or S27 change their rules; they move only when the in-transaction path (K1) exists. (b) `SaveMinutesDraftCommand` is a working copy, **not K2**; it also stays in known debt in R1 (its change in S17 is a field addition) — moving it to path `a` is allowed and left to the slice. (c) Main-type, subtype and importer commands are **configuration, not K2** (path `a`, best effort, not silent). A change of a type's `IsQualityRecord` / `RequiresESignature` flag is configuration too, but it is QA-controlled; its audit row must carry the old and new value. (d) That GxP minutes publishing has no fail-closed audit today is recorded as a follow-up for the owner (§24.24); it is a real ISO 9001 / Annex 11 gap that R1 does not close. The K10 boundary itself remains an owner decision. |
| Q15 | Yes — S13 (page help and tour) first. |
| Q16 | Yes — templates are tenant data in one language per subtype. |
| Q17 | Open — the QA process owner's name (blocks only the real catalogue import). |
| Q18 | Answered by the CT: the manager's document arrived on 2026-10-27 as a hand-over note on central record coding (RCS-001 / BL-565). It is consistent with R1 (no module-local counter; code field deferred to the shared service). No conflict. |
| Q19 | Yes (owner, "dort-evet", 2026-10-27) — with "attendance mandatory", only REQUIRED attendees must be marked before publishing; the organizer is always required. |
| Q20 | Yes — "Preparation: x / y done" counts only tasks the reader may see, plus a neutral "k more you cannot open" line (a number, no titles). |
| Q21 | Yes — the preparation reminder goes to the organizer only, about 24 hours before the start, once per start time. |
| Q22 | Yes — adding preparation lines on the create form needs `platform.tasks.create` as well as `platform.meetings.create` (the existing two-key rule of "task from meeting"). |
| Q24 | Drop (owner, "duzelt-2", 2026-10-27/28; the default was taken) — a task reader who cannot view the linked meeting does not see that meeting row at all (S28-7). No MOD-0024 change. |
| Q25 | Yes — add the scheduler as attendee (owner, "devam-katilimci", 2026-10-29): when an attendee who is not the organizer schedules a follow-up, the scheduler is added automatically as an attendee of the new meeting. This is alternative (a) of Q25, not the recommendation the question carried ("leave the path as it is today"). It is built in S28 (S28-10, "Scheduler as attendee"). **Two CT readings, not said by the owner:** (1) `Accepted` is taken as the default response, because the owner said "added as attendee" without a response status, and a `Pending` row would show the scheduler an invite for their own follow-up (S28-10); (2) only a party of the source (its organizer or an attendee) is added, not a `read-all` holder or platform operator who schedules a follow-up. A confidential follow-up keeps the scheduler (S15-10). |
| F-34 (owner decision) | **Owner decision, not a CT reading** ("duzelt-5", 2026-10-29, given through the button text the owner accepted verbatim: "F-34 için tür gizli yapılınca eski toplantılar kalıcı gizli işaretlensin"): when a type is made confidential, its existing meetings are marked confidential for good. Built in S15 (S15-11) and stated in R1-D5. **CT readings of the details, not said by the owner:** every lifecycle state and soft-deleted rows are stamped; the stamp and the type update are one Platform transaction; each stamped row's version moves. |
| F-37 (owner decision) | **Owner decision, not a CT reading** ("duzelt-5", 2026-10-29, given through the button text the owner accepted verbatim: "F-37 için gizli toplantı İK-gizli sayılsın ve tekil açılışı denetlensin"): a confidential meeting counts as an HR-confidential record (AUD-001 §7, third class), and its single open is audited. Built in S15 (S15-12) with read rows in §25. **CT readings, not said by the owner:** the record is fail-closed (503 when it cannot be written); the covered opens are detail, tasks and minutes; the writer follows Q26. |

**Questions from "ekle-uc" (2026-10-27). All four were answered yes by the owner ("dort-evet", 2026-10-27); see
the Q19 to Q22 rows of the table above. The text below is kept as asked:**

19. **Q19 — Optional attendees and mandatory attendance (S27, S16).** When a type has "Attendance mandatory", must
    **only required** attendees be marked before publishing? Optional attendees could still be marked if someone
    wants to. Recommended: yes, required only. The organizer is always required. Q5 (declined invitees are marked)
    then applies to required attendees.
20. **Q20 — What "Preparation: x / y done" counts (S26, BL-541).** Recommended: count only the preparation tasks the
    reader may read under the task read rule. When there are others, add a neutral line "k more preparation
    task(s) you cannot open", which shows a number but no title, assignee or date. The alternative is counting only
    visible tasks and showing nothing about the rest. Which one?
21. **Q21 — Who gets the preparation reminder (S26).** Recommended: the organizer only, about 24 hours before Start,
    once per start time. Should the owners of the open preparation tasks also get it? They would be reminded by the
    task's own due-date notices, if MOD-0024 sends those.
22. **Q22 — Who may add preparation lines on the create form (S26).** Recommended: a creator who also holds
    `platform.tasks.create`. This is the same two-key rule (K9) the existing "task from meeting" action uses, and no
    key changes meaning. Is that accepted?

**Note on Q13 (review 01 F-3 and F-5).** The CT decision row above names "S25". Read it as **the first slice that
writes a meeting audit row**, which is S25 in the §24.7 order (S28 writes none, R1-D12). The decision also needs one
file the row did not name. `AuditCategory` has a **mirror** in the shared library:
- the mirror itself, `services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit/CentralAuditPlatformValues.cs`
  (the `Categories` map, which today ends with `["ESignature"] = 17`);
- its drift test, `services/Diten.Building.Blocks/tests/Diten.BuildingBlocks.CentralAudit.Tests/CentralAuditDispatcherTests.cs:155`
  (`The_platform_enum_mirror_matches_AuditEnums_cs`), which reads `AuditEnums.cs` and fails when the two lists
  differ.

Appending `Meetings = 18` without the mirror turns that test red. The mirror is outside this module (AGENTS §4:
`Diten.Building.Blocks` is a shared library), so editing it is an XMC-001 question: Q23. S25 does not start until Q23
is answered; yes → the shared mirror gets `["Meetings"] = 18` (written by this CT after the owner's explicit XMC-001
answer, reviewed by the library owner, per card S-90 §7c); no → `PlatformConfiguration` is used and Q13 is reopened.

**Questions from review 01 (2026-10-27). Q24 is answered (owner, "duzelt-2"; see the Q24 row of the table above).
Q23 is still open. The text below is kept as asked:**
**R3: answered (owner, 29 October 2026; `docs/roadmap/plans/meetings-mod0357-work-list-2026-10-27.md:336-348`): Q23 yes; the library owner's review stays a condition.** Every sentence of this
pack that says Q23 or Q28 is open, or that S25 waits for them, is read with these answers.

23. **Q23 — Shared audit mirror (XMC-001, AGENTS §4).** May the first slice that writes a meeting audit row (S25)
    add `["Meetings"] = 18` to `CentralAuditPlatformValues.cs` in `Diten.Building.Blocks`, together with
    `AuditEnums.cs`, so the drift test stays green? The change is one line in a shared library outside this module.
    S25 does not start until Q23 is answered; yes → the shared mirror gets `["Meetings"] = 18` (written by this CT
    after the owner's explicit XMC-001 answer, reviewed by the library owner, per card S-90 §7c); no →
    `PlatformConfiguration` is used and Q13 is reopened.
24. **Q24 — A task reader who cannot view the linked meeting (S28-7).** *(Answered: drop.)* The recommended answer,
    and what S28 builds, is to **drop** the meeting from the task's related-record list. This needs no MOD-0024
    change. The alternative keeps the row and masks the title with a code, the way the meeting side already masks
    unreadable tasks. That needs the Task Center renderer (`WorkCenterNext/app.js`, MOD-0024 frontend) to show the
    new code in 7 languages, which is an XMC-001 change in another module. Is dropping accepted?

**Question from review 03 (2026-10-29, fix round 3). Answered by the owner ("devam-katilimci", 2026-10-29; see the
Q25 row of the table above): alternative (a), built in S28 (S28-10). The text below is kept as asked:**

25. **Q25 — A follow-up scheduled by someone who is not on it (S28-10).** *(Answered: (a), the follow-up adds its
    scheduler as an attendee; S28-10.)* S28-10 refuses a create up front when the
    creator would not be able to view the new meeting (400 `MEETING_CREATOR_CANNOT_VIEW`), but not on the follow-up
    path. The follow-up dialog sends no attendees and no organizer (`follow-up-dialog.js:91-93`; before S34, see §24.37), so when an attendee
    of a meeting who is not its organizer schedules a follow-up, the new meeting has only the source organizer on it.
    The scheduler cannot open it, and the dialog then sends them to its page. Recommended for S28: leave this path as
    it is today (no refusal), so no follow-up that works today is refused. The two alternatives change today's
    behaviour: (a) the follow-up adds its scheduler as an attendee, or (b) the follow-up path is refused like a
    create. Which one, and in which slice?

**Question from review 06 (2026-10-29, fix round 5). Open:**

26. **Q26 — Shared read-audit writer for HR-confidential single opens (XMC-001, AUD-001 §7; S15-12).** MOD-0357 is
    the first module that audits single opens of an HR-confidential record ("today: no module does read audit in this
    class", AUD-001 §7). The two central writers that exist are `IAuditMetaAuditWriter` (the audit module watching
    itself: platform-global meta-audit, failures swallowed) and `IDataExportAuditWriter` (bulk export: tenant-owned,
    fail-closed), both in `services/Diten.Platform/src/Diten.Platform.Application/Features/Audit/Services/`, which is
    the Audit feature's area, not this module's. Neither fits: the first is the wrong kind of record, and the second
    records `AuditOperation.Export` with export fields. **Recommended: yes**, a shared writer next to them, built by the
    Audit feature's owner or by this CT after the owner's explicit XMC-001 answer and reviewed by that owner (card S-90
    §7c). Recommended shape, copied from `IDataExportAuditWriter`: `ISensitiveRecordReadAuditWriter.RecordAsync(entry)`
    with the entry `{ SourceModule, RequestType, EntityType, EntityId, Surface, RequestCorrelationId }`; the actor
    taken only from the token (`AuditActorTypeResolver`, an unattributable principal refused), the tenant only from
    the request, a fresh correlation id per open, category fixed by the writer to `DataPrivacy` (an existing value)
    and operation `Execute` with metadata `access = read` (the single-read precedent of `GetAuditEventByIdHandler`), so
    no shared enum or mirror changes; it never throws for an audit failure and returns `IsRecorded`. Later modules
    in this class (HR, pharmacovigilance) then reuse one rule. **If no:** MOD-0357 adds its own
    `Features/Meetings/Services/MeetingConfidentialReadAuditWriter.cs` with the same contract, over the existing
    public `IAuditService.AppendAsync` (the call `DataExportAuditWriter` itself makes), and a later shared writer
    replaces it. S15-12 does not start until Q26 is answered; the rest of S15 does not wait.

**Question from pre-review 1 (S-93) F-41 (2026-10-29, fix round 6). Open; the author does not decide it (CT
instruction):**

27. **Q27 — Are writes on a confidential meeting K2 class? (owner, with the CT: AUD-001 §10 K10 is the K2 boundary in
    Platform; §4.3, §4.4, §7.)** The owner decision on F-37 made a confidential meeting an HR-confidential record.
    AUD-001 puts HR-confidential records in **§7** (single opens are read-audited, which S15-12 does fail-closed). Its
    **§4.3** K2 class (fail-closed writes: "kayıt ile iş verisi BİRLİKTE yazılır") names identity, role/permission,
    tenant state, GxP records and **KVKK special-category data**, not HR-confidential records as such. A confidential
    meeting may still hold special-category data in its free text (an HR one-to-one about health). The commands that
    write such a meeting's content or people are `CreateMeeting`, `UpdateMeeting`, `ReassignMeetingOrganizer`,
    `AddMeetingAttendees`, `RemoveMeetingAttendee`, the four agenda commands, `ScheduleFollowUpMeeting`,
    `SaveMinutesDraft`, `PublishMinutes`, `CorrectPublishedMinutes`, and the stamp rows of `UpdateMeetingType` and the
    importer. Path `a` writes their record after the handler, best effort (`AuditBehavior.cs:233-249`; AUD-001 §4.2).
    AUD-001 §4.4: "K1 kapanana kadar yeni K2 sınıfı Platform komutu = engelli", and the ledger accepts no new K2 debt.
    **Measured record inconsistency for the CT:** AUD-001 §4.4 and §10 K1 still call the in-transaction path `aday`,
    but the Platform ledger lists it as accepted path-`a` traces (`platform-islem-ici`, evidence 2026-10-02,
    WP-PLATFORM-AUDIT-INTX-01; `esign-islem-ici-denetim`, CT decision 2026-10-14), through
    `ITransactionalAuditOutboxWriter.TryEnqueueAsync(session, …)` and the 25-name list
    `TransactionOwnedAuditCommands.Authorized` (adding a name is a CT decision).
    - **(A) Not K2. Recommended.** Writes on a confidential meeting are "other business records" (AUD-001 §4.3 third
      row): path `a`, best effort with a warning log, and from pre-review 1 F-40 their rows carry field names only.
      Single opens stay fail-closed (S15-12). **S15, S18, S25, S27:** as written. **S28:** unaffected (it writes no
      audit row, and no meeting is confidential before S15). **Estimate:** no change (28 to 33 after fix round 7).
    - **(B) K2, delivered in R1 through the in-transaction path.** Every command listed above writes its record in the
      same Platform transaction as its business write (`ITransactionalAuditOutboxWriter`, the `platform-islem-ici`
      pattern) and fails with 503 when the record is not queued. A command's path is fixed by its type, not by the
      meeting it touches (a per-meeting switch would write two records or none), so this applies to **every**
      meeting. Needs: the CT's decision to add the command names to `TransactionOwnedAuditCommands.Authorized`, the
      CT reconciling the K1 text above, and a transaction in handlers that have none today. **S25:** its path-`a` move
      of `CreateMeeting` and `ScheduleFollowUpMeeting` is replaced by the in-transaction move (the carrier stays for
      the handler facts). **S15, S18, S27:** their moves become in-transaction moves, and `PublishMinutes` and
      `CorrectPublishedMinutes` leave the K2 debt (Q14 (a)). **S28:** unaffected. **Estimate:** one more slice before
      S15, about 3 to 4 prompts (31 to 37 after fix round 7). **Stated consequence:** while the audit store is down,
      no meeting can be changed.
    - **(C) K2, not delivered in R1.** The commands are K2 when they touch a confidential meeting, and §4.4 blocks them.
      S15 does not start until the CT accepts the in-transaction path for these commands (then (B) is built), and the
      slices that depend on S15 directly or through another slice (S18, S19, S20, S22, S23, S24 and S27; §24.7) wait
      with it. The block is then
      recorded in §24.24 and with the CT. **S25, S28:** unaffected. **Estimate:** no change in prompts; HR one-to-one meetings, the reason S15
      exists, cannot be used until then.

    **Recommendation: (A).** (1) AUD-001 maps the owner's "HR-confidential" to §7, whose fail-closed read S15-12
    already delivers; the §4.3 K2 write class names special-category data, for which the module has no field.
    (2) The K2 boundary in Platform is the open decision K10, and the ledger says that widening K2 adds lines to
    `## K2 borcu` and raises its fixed count; (A) adds none. (3) After F-40, a confidential write's record carries no
    content, so a lost record loses "who changed which field when", and path `a` logs every lost record as a warning
    (§4.3 "best effort, not silent"). (4) (B) puts every meeting write handler, most of them delivered in S1 to S12,
    into a transaction during a revision, and stops every meeting edit when the audit store is down. (C) blocks the
    HR one-to-one use S15 exists for. **Residual risk of (A), stated:** special-category text in a confidential
    meeting is written best effort, as it is in any free-text field of a non-K2 module, and the published minutes stay
    in K2 debt (Q14 (a)) under (A) and (C). If the owner wants that closed, (B) is the way, as its own slice.
    **S15 does not start until Q27 is answered** (A → as written; B → the in-transaction slice comes first; C → S15
    waits for that path). S18 and S27 follow the answer through S15. S25 and S28 do not wait.

**Question from pre-review 2 (S-93) F-47 (2026-10-29, fix round 7). Open; the author does not decide it (CT
instruction):**

28. **Q28 — Content values in the audit rows of a non-confidential meeting (owner, with the CT; AUD-001 §3).** What
    AUD-001 says, read at `audit-trail-standard.md:95-117`: row 10 of the §3 table lets a change record carry "önce/sonra
    **ya da** değişen alan adları" (`:110`), so both forms are allowed. The sentence "Bir alan değiştiyse **adı**
    yazılır, değeri değil" (`:112-114`) follows the list of what a record must not carry: secrets (password, hash,
    token, API key, MFA secret, recovery code) and "olayı anlamak için gerekmeyen kişisel veri" (identity number,
    health data, full address, bank details). So the rule is that such data is written by name; it does not forbid
    values in general. Earlier rounds quoted that sentence as if it covered every field; S15-7 is corrected. Today
    §25 writes, on a non-confidential meeting, the before and after values of `Title`, `Description` and `Location`
    (and agenda `Text`) through the S25 carrier. `Description` is free text up to 4000 characters
    (`MeetingFieldLimits.MaxDescriptionLength`, `MeetingModels.cs:134`), the field where personal data not needed to understand the event can land. Which form
    should the rows of a non-confidential meeting use?
    - **(A) Values on non-confidential meetings (as written today).** Before and after values of `Title`,
      `Description`, `Location` and agenda `Text`; names only on a confidential meeting (S15-7). Allowed by row 10.
      Risk: personal data typed into a description lands in the central log.
    - **(B) Names only everywhere.** No content value is written for any meeting; every row keeps the ids, counts,
      `IsConfidential` and the changed field names. The same form as the carrier fallback (S25-7). Loss: an auditor
      cannot see what a title or a place was changed from or to.
    - **(C) Names only for the free-text `Description`; values for `Title` and `Location`.** Agenda `Text`, a short
      line like a title (≤ 500), follows `Title`. Names only on a confidential meeting, as in (A).

    **Recommendation: (C).** (1) It follows §3 as written: the field where data "not needed to understand the event"
    lands is the free-text description, and "the description changed" is understood from its name; a title, a place
    and an agenda line are what an auditor needs to see a meeting renamed, moved or re-planned. (2) `Title` and
    `Location` are already shown on every list, mail and calendar to everyone who can view the meeting, so their
    values add no new exposure; a description is shown only on the detail page. (3) It needs no new mechanism: the
    names-only path exists (S15-7), and (C) is one more field on it. **Residual risk of (C), stated:** personal data
    typed into a title, a location or an agenda line is written as a value, as it is shown on screens and in mails
    today. **Affected rows:** `CreateMeetingCommand` and `ScheduleFollowUpMeetingCommand` (S25), `UpdateMeetingCommand`
    (S15), `UpdateAgendaItemCommand` and `DeleteAgendaItemCommand` (S18), `AddAgendaItemCommand` (S27); the S15-7
    test and the slices' audit tests assert the chosen form. **R3: answered (owner, 29 October 2026; `docs/roadmap/plans/meetings-mod0357-work-list-2026-10-27.md:336-348`): Q28 (C): on a non-confidential meeting `Description` by field name only; `Title`, `Location` and agenda `Text` with the value before and after.** S25 writes the first such row; the later slices
    follow the answer. **Estimate:** no change under any answer.

### 24.26 Live-use readiness (operating card §6.1, S-89)

The data the R1 slices need in the live tenant. **The owner enters the data (shared data). The CT measures it after
entry**, and asks the business questions one at a time (card §6.1 item 2). Part (a) is entered **before** part (b).

**(a) Data from other modules that R1 reads (entered first, on the owning module's screen):**

| Data | Owning module · screen | Owner of the data | Used by |
|---|---|---|---|
| Organization root and organization units | MOD-0288 · `Views/Organization/OrganizationUnits` | HR / organization manager | Organizer and attendee eligibility (no root means no meeting can be created, BL-366) |
| Positions (with codes) | MOD-0288 · `Views/Organization/Positions` | HR / organization manager | Default participants (S19, S22), importer position codes (S24) |
| Position assignments (who holds which position) | MOD-0299 · `Views/Organization/PositionAssignments` (a second screen, `HumanCapital/PositionAssignments`, also exists; plan §3 says a decision is pending on which one stays) | HR | Resolving positions to people (S22); eligibility |
| Users, roles, and the `platform.meetings.*` grants (including `types-manage`, `series-manage`, `read-all`) | MOD-0018 · `Views/Governance/Users`, `Roles`, `Permissions`, `UserRoleAssignments` | Tenant administrator | Every slice (permissions), confidentiality (S15) |
| Task-type catalogue with the codes the meeting catalogue names (including `COM-ACTION`, `FIN-ACTION`, `ITG-ACTION`) | MOD-0024 · `/Tasks/TaskTypes` (and the catalogue load, work list Dalga 2) | Task-type catalogue owner (who loads it is still open, work list §6 Q3) | Default action task type in the importer (S24-7) |
| Working calendar, holidays and the tenant time zone | MOD-0362 · `Views/WorkingCalendar` / `Platform/WorkingCalendars` | Tenant administrator | Title placeholders (S21, S22); Daily skip rule (S21-2, if Q8 is yes) |
| E-mail (SMTP) settings and the background jobs switched on in live | Notifications (platform) · live environment settings (BL-536) | Owner (live configuration) | Invite mail (S15-6, S25); series generation after Repeat (S23); the preparation reminder (S26-6 sends nothing while jobs are off) |
| `platform.tasks.create` for organizers, and positions for the people they assign preparation tasks to (assignment scope, BL-356) | MOD-0018 · `Views/Governance/Roles` · MOD-0299 · `Views/Organization/PositionAssignments` | Tenant administrator / HR | Preparation lines on the create form (S26) |

**(b) This module's own data (entered after (a)):**

| Data | Screen | Who prepares it |
|---|---|---|
| Main types | `/Meetings/MeetingTypes/Categories` (S20), or in bulk through the importer (S24) | Manager (catalogue) |
| Subtypes with their defaults (title template, duration, recurrence, place, description template, parent rule, sort order) | `/Meetings/MeetingTypes` (S20) or the importer (S24) | Manager / business owner |
| Agenda templates | same | Business owner of each meeting (§5.7 "Kim doldurur") |
| Quality-record, e-signature and attendance-mandatory flags, and the mandatory agenda lines | same | QA process owner (name still open, Q17) |
| Confidential flag (for example HR One-to-One) | same | HR with QA |
| Default participant positions for each subtype | same | HR / organization manager (role → position mapping) |
| Optional recurring series | `/Meetings/Series` or Repeat on create (S23) | Organizers |

**(c) Environment prerequisite (pre-review 3 F-63; measured by the CT before S35, S15, S16 or, since R3, S50 P1 starts).** From S35 a time
change of a meeting (when it resets responses, §24.38), from S15 a meeting
create and a type-changing update, from S16 an attendee add or remove, and from S27 a role change run in a Platform
transaction and answer 503 without one (S35-10, S15-11, S16-8, S27-9; §24.6 rule 12). So the Platform MongoDB of **every** environment the
slices deploy to (developer machines, CI, staging, live) must be a replica set that accepts transactions, as
publishing minutes needs today (BL-533). Measurement step: for each environment, the CT records that the Platform
database answers `hello` with a `setName`, and that one minutes publish there answers 200. An
environment that fails is reported to the owner before the slice starts; the slice does not start for it. The
measurement is made before go-live even if S35 leaves the release (S36, known limits). Measured
in code only: the Platform test suites start their own single-node replica set
(`services/Diten.Platform/tests/Diten.Platform.Application.Tests/Persistence/DisposableMongoReplicaSet.cs`); whether
the CI gate runs those suites, and the developer, staging and live databases, were not measured (§24.27).

Help and tour on these screens are measured by the CT (S13; S20 and S24 for the new pages).

### 24.27 Not verified while drafting

- **Nothing was run** except `verify_module_id.py` (OK). No build, no test and no browser. Every "today" statement
  comes from reading the code at `826150ef4` / `2904f4029`.
- Work list **§6 item 6a** was not in `2904f4029` when R1 was drafted. It is now committed, in `53dc6a97f`
  (corrected after review 01 F-10).
- Whether `AuditBehavior` (path `a`) accepts a command sent with **no user** (the series sweep and the follow-up path
  send `CreateMeetingCommand` with `Guid.Empty`). **S25** (the first slice that changes `CreateMeetingCommand`) must
  measure this before moving it to path `a`. The same question applies to S26's reminder job. If `AuditBehavior` does
  not accept such a command, the slice stops and reports to the CT.
- Whether K7 ("rescheduling or cancelling notifies every linked task's owner", §16) is implemented today. Its §16 box
  is unticked, and S26-7 depends on the answer.
- Whether the in-process call of `CreateTaskFromMeetingCommand` from the create handler gets the bridge's
  idempotency (`ResolveForTaskBridge`) and refusal codes unchanged. This was read in the code, not run.
- How mail clients (Outlook, Gmail) show `ROLE=OPT-PARTICIPANT` in the `.ics` (S27).
- The server-side source of the tenant time zone for S21 and S22. `TimesheetWeekReader` reads it from working hours
  (`hours.TimeZone`); S21 confirms the same seam.
- The working-calendar read that Daily's skip rule (S21-2) would use.
- Whether a Mongo session or transaction is available to the category and type repositories (S24-9).
- Which administrators can read stored `NotificationDispatch` rows (subject, variables, attachments). This is the
  reason for S15-6, but the reader surface was not opened.
- Whether the shared DataTable v2 standard supports row grouping (S20-2 falls back to a column, a filter and a sort
  order).
- ~~That `TaskTypeDto` carries `Code`~~: measured by review 01 (it does).
- The help code of the minutes editor page (S13-7).
- The prompt estimates are estimates, not measurements.
- **Added in fix round 1 (review 01); wording updated in fix round 2 (review 02 F-13).** Every write path that
  reaches an existing meeting from outside an HTTP request still has to be listed, so that S28's system-origin marker
  (an acting identity, the series organizer, never a bypass) is set by exactly the series sweep and nothing else.
  Read so far: `GenerateDueMeetingSeriesHandler` → `CreateMeetingCommand` and `ScheduleFollowUpMeetingCommand`
  (`GenerateDueMeetingSeriesHandler.cs:160`, `:181-182`). S28-1 measures the rest.
- That nothing outside `Features/Meetings/**` sends a meeting write command in-process. The Task Center's
  `MeetingWorkItemActionDispatcher` sends `RespondToInvitationCommand`, which is attendee-only already. S28 measures
  this.
- **Added in fix round 3 (review 03).** Not checked: whether a test package already brings `Microsoft.CodeAnalysis`
  in transitively (only direct references were searched; S28-2), and how the S28-8 completion test injects its fault
  after `CreateMeetingCommand` (a failing link service or a hand-built dispatcher; the slice chooses).
- **Added in fix round 4 (review 04 and Q25).** Not checked: whether any real caller of the follow-up endpoint
  falls outside the eligibility filter. This is the reason `RequireCreatorCanView: false` stays (S28-10); S28
  measures it. **Known wording gap, no new code:** when a follow-up retry meets a cancelled or completed follow-up
  of the source (S28-10, review 04 F-26), the dialog shows the existing lifecycle text through the reason-code
  bridge (`follow-up-dialog.js:85-97`), "This meeting is cancelled." / "This meeting is completed."
  (`MeetingsIndex.en.resx:86-87`). The dialog is opened from the source meeting's page, so the text may read as
  if the **source** were cancelled or completed. R1 accepts this, because the case needs a cut-off first call and
  a later cancel or completion; a distinct code would add 7-language text for it.
- **Added in fix round 5 (reviews 05 and 06).** Not run, read only: that `AuditBehavior` records a value the handler
  writes into the carrier after the plan is built (read at `AuditBehavior.cs:74-80, 179-180, 268-290`; S25-7 measures
  it); that the deployed MongoDB accepts `$type` in a partial index filter (supported by the server since 3.2; S23-4's
  real-Mongo test proves it); that the Platform transaction executor accepts an `UpdateMany` in its session for the
  number of meetings one type can have (S15-11; one statement, no loop); how the detail page shows a 503 on one of
  its three calls (S15-12; the reason-code bridge text is required, the layout is the slice's choice). The
  attendance-mandatory gap between S16 and S27 for a reassigned organizer without a row is stated in S27-8.
- **Added in fix round 6 (pre-review 1).** Not run, read or reasoned only: that the raise's `UpdateMany` inside a
  Platform transaction does not see a meeting inserted after the transaction began (MongoDB snapshot isolation; review
  09 F-54 showed that this premise defeats the closing stamp, and the S15-11 race row (b) and its sabotage now show it
  on the real replica set); that no client other than the Meetings screens reads
  the stored content of a minutes write response or a create replay (the Meetings JS was read, `minutes-editor.js`,
  `form.js`, `follow-up-dialog.js`; other callers of the API were not searched); and which AUD-001 text governs the in-transaction path, §4.4 / §10 K1
  (`aday`) or the Platform ledger (accepted, 2026-10-02 and 2026-10-14) (Q27).
- **Added in fix round 8 (review 09).** Not run, read or reasoned only: that the deployed MongoDB answers a write to a
  document changed after the transaction's snapshot, or held by another open transaction, with an immediate write
  conflict rather than a wait (the executor's own comment and its code-112 rule, `PlatformTransactionExecutor.cs:109-114`,
  say so; the S15-11, S16-8 and S27-9 race rows prove it on the real replica set); that a unique-index insert that
  collides with a row committed by another transaction after this one's snapshot surfaces as a write conflict or as a
  duplicate key (S15-11 and S25-7 treat both as the lost race); that no environment holds duplicate carried agenda
  lines today (S28-10 counts them before the index is added and stops if any exist); how long a type's `UpdateMany`
  takes for the largest type in a tenant, which is how long creates of that type may answer 503 (S15-11); and whether
  any caller other than the Meetings screens, the sweep and the Task Center builds `CreateMeetingCommand` or
  `ScheduleFollowUpMeetingCommand` (searched in `services/Diten.Platform/src`: six constructions in four files,
  S25-7).
- **Added in fix round 9 (pre-review 3).** Not measured: whether the developer, CI, staging and live Platform
  databases accept transactions (§24.26 (c) is the CT's step before S15 or S16; only S24-9's repositories had an item
  before); whether the CI gate runs the Platform suites that start their own replica set. Read only: that every
  response model of the module is named `…Dto` and every request model `…Request` (the reflection test of S28-10
  relies on the names; `MeetingModels.cs` was read, not enumerated by a script). The 19 hand-built test constructions
  (S25-7) were counted with a text search in `services/Diten.Platform/tests`.

### 24.28 S25 — Agenda at create (today's type template)

**Status: draft / not approved.** Owner "ekle-uc" (2026-10-27). Plan §5.5 question 1 ("davet e-postası
gündemsiz gidiyor"). R1-D6. **Changed by R3:** the S25 row of "R3 sırası" (§24.7), with S25-E5 and S25-E7.

**Measured today (@826150ef4).**
- `CreateMeetingRequest` has no agenda field (`MeetingModels.cs:143-152`).
- `form.js:196-198` redirects a new meeting to `/Meetings/{id}?prefillAgenda=1`. The detail page then posts the
  type's `AgendaTemplate` lines one by one (`form.js:417-457`).
- `CreateMeetingHandler` sends the invite mail **inside** the create call (`MeetingCommandHandlers.cs:199`, after the
  attendee rows). So every invitation today goes out **before** any agenda line exists.
- `ScheduleFollowUpMeetingHandler` calls `CreateMeetingCommand` first (`MeetingFollowUpCommandHandlers.cs:92`). It
  then writes the carried-forward lines with `SortOrder` starting at 0 (`:230-248`). Once create writes template
  lines from 0 as well, the two sets would collide (review 01 F-2).

**What the user gets.** The create form shows an **editable agenda list**, pre-filled from the selected type's
current `AgendaTemplate`. The user can add, remove, edit and reorder lines before saving. The lines are saved together
with the meeting, so the invitation is sent for a meeting that already has its agenda.

**Files / areas.**
- `MeetingModels.cs`: `CreateMeetingRequest.AgendaItems`, an additive and nullable list of strings. S27 later turns
  each line into `{ Text, PresenterUserId?, DurationMinutes? }`.
- `Commands/CreateMeetingCommand.cs`, moved to its own file if that is needed to add the audit interfaces.
- `MeetingCommandHandlers.cs` (create), `Validators/MeetingValidators.cs`.
- `Handlers/CommandHandlers/MeetingFollowUpCommandHandlers.cs` (S25-8 re-sequencing) and
  `Commands/ScheduleFollowUpMeetingCommand.cs` (path `a`).
- New `Features/Meetings/Services/MeetingAuditFacts.cs` (one public type): the post-handler audit carrier of S25-7
  (review 05 F-30), used by every meeting command that moves to path `a` and needs a fact only its handler knows.
- New `Features/Meetings/Services/MeetingCommandFactory.cs` (one public type): resolves the replay before the command
  runs and builds every `CreateMeetingCommand` and `ScheduleFollowUpMeetingCommand` (S25-7, review 09 F-55). Its
  callers change: `API/Controllers/MeetingsController.cs` (`:42`, `:201`), `GenerateDueMeetingSeriesHandler.cs`
  (`:160`, `:182`), `MeetingFollowUpCommandHandlers.cs` (`:92`) and `MeetingTaskBridgeCommandHandlers.cs` (`:468`).
- `Views/Meetings/_Form.cshtml`, `Create.cshtml`, `meeting-form.js` (agenda list; remove the `?prefillAgenda=1` redirect; R3, S52),
  `form.js` (remove its reader).
- resx in 7 languages; the `MEETINGCREATE` and `MEETINGDETAIL` help.
- `tests/architecture/audit-ledger/Diten.Platform.md`: remove `CreateMeetingCommand` (L76) and
  `ScheduleFollowUpMeetingCommand` (L156).
- **Audit category (Q13, Q23).** S25 is the first slice that writes a meeting audit row. It appends `Meetings = 18`
  to `services/Diten.Platform/src/Diten.Platform.Domain/Enums/AuditEnums.cs` **and** the shared mirror
  `services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit/CentralAuditPlatformValues.cs`, keeping the
  drift test `CentralAuditDispatcherTests.cs:155` green. S25 does not start until Q23 is answered; yes → the shared
  mirror gets `["Meetings"] = 18` (written by this CT after the owner's explicit XMC-001 answer, reviewed by the
  library owner, per card S-90 §7c); no → `PlatformConfiguration` is used and Q13 is reopened.

**Acceptance criteria**
- [ ] S25-1 — On Create, choosing a type fills an editable agenda list from that type's `AgendaTemplate` (the
      existing `lookups/types` already returns it). When the user changes the type, only the untouched lines of the old
      type change; lines written or corrected by hand stay and nothing is asked (R3). On Edit, the list is not shown; the agenda keeps being edited on the detail page as today.
- [ ] S25-2 — `CreateMeetingRequest.AgendaItems` (≤ 50 lines, each trimmed and ≤ 500) follows R1-D6: `null` means
      the server applies the type's template, `[]` means none, a list means exactly those lines. Lines are written in
      the same `isNew` block as the attendee rows and **before** `SendInviteAsync`. A test asserts the order of the
      writes.
- [ ] S25-3 — When S18 is present, its mandatory lines are added by the server on top of the client's list (S18-2).
      Until S18 lands, S25 behaves without them. This is not a hard dependency.
- [ ] S25-4 — The post-create `?prefillAgenda=1` path is removed, so the agenda is never applied twice. An old URL
      that still carries the parameter changes nothing (JS test).
- [ ] S25-5 — Follow-ups (S7) and series instances (S11) send `AgendaItems = null` and get the type template after the
      carried-forward lines (owner answer Q7 = yes). The carried lines stay first (K6). Real-Mongo test through the
      sweep and through `ScheduleFollowUpMeetingCommand`.
      **The Task Center's review meeting (pre-review 2 F-51).** `ScheduleReviewMeetingForTaskHandler` builds its
      `CreateMeetingRequest` with no agenda (`MeetingTaskBridgeCommandHandlers.cs:457-468`), so from S25 it sends
      `AgendaItems = null` and the server writes the type's template lines (R1-D6), and from S18 also the mandatory
      lines (S18-2). Today such a meeting gets no agenda at all: the template is applied only by the create form's
      `?prefillAgenda=1` step (`form.js:196-198, 417-457`), which the Task Center does not run. This is the same
      behaviour change Q7 accepted for the follow-up and the series, applied to the third caller without an agenda
      UI; it **needs owner approval with this revision** (the owner answered Q7 for follow-ups and series instances
      only). The handler's own write (the `reviewMeeting` link) does not change, so its §25 row stays in known debt
      (R1-D12); the template lines are written by `CreateMeetingCommand`, whose S25 row records the agenda count.
      Test (HTTP, real Mongo): `POST tasks/{taskId}/schedule-review-meeting` on a type with a three-line template
      gives a meeting with those three lines in template order, written before the invite. Sabotage: send
      `AgendaItems = []` from the review path, then the row is red.
- [ ] S25-6 — A retried create (same server idempotency key) returns the same meeting **only to a caller who can
      view it** (S28-10, 200), and its agenda is **not** duplicated. A caller who cannot view the existing meeting
      gets S28-10's fixed 409 body, and no agenda line is written (review 02 F-11).
- [ ] S25-7 — `CreateMeetingCommand` and `ScheduleFollowUpMeetingCommand` move to audit path `a`. Before that, the
      slice measures that `AuditBehavior` accepts them when sent with no user (sweep and follow-up, §24.27). If it
      does not, the slice stops and reports. The audit category follows Q23. S25 does not start until Q23 is
      answered; yes → the shared mirror gets `["Meetings"] = 18` (written by this CT after the owner's explicit
      XMC-001 answer, reviewed by the library owner, per card S-90 §7c); no → `PlatformConfiguration` is used and Q13
      is reopened. `AuditTrailStandardTests` and the Building.Blocks drift test are both green.
      **Deferred S28 changes are recorded (R1-D12 stated deferral; review 04 F-28 b, Q25).** The
      `ScheduleFollowUpMeetingCommand` event carries `SchedulerAddedAsAttendee`, and the `CreateMeetingCommand` event
      carries `PreAcceptedUserId` when it is set. Test: a follow-up scheduled by a source attendee who is not the
      organizer gives `SchedulerAddedAsAttendee = true` and a `CreateMeetingCommand` event naming that scheduler as
      `PreAcceptedUserId`; a follow-up scheduled by the source organizer gives `false` and no `PreAcceptedUserId`.
      **Post-handler carrier (review 05 F-30).** `AuditBehavior` takes the command's `AuditRequestMetadata` before the
      handler runs (`AuditBehavior.cs:47, 143`), so a command's own fields cannot hold `SchedulerAddedAsAttendee`, the
      id of an existing meeting that answered a replay, the carried line count, the effective confidentiality (the
      names-only rule, S15-7) or, later, a stored before-value. (The new meeting's own id is generated on the command
      instead; see `EntityId` below.) It does read the metadata's dictionaries only when it builds the record, after the handler
      (`:74-80`; `AfterState` and `Metadata` at `:179-180`; `MergeMetadata` enumerates at `:268-290`). S25 therefore
      adds `MeetingAuditFacts`: a command that needs handler facts holds one instance (created with the command,
      never bound from HTTP, the same rule as the S28-4 marker), hands its `Before` and `After` dictionaries to
      `GetAuditMetadata()`, and its handler fills them before it returns. Command fields (for example
      `PreAcceptedUserId`) go in directly. **Measurement first:** a test sends a carrier command through the real
      MediatR pipeline with the real `AuditBehavior` and a recording `IAuditService`, and asserts that a value the
      handler wrote after the plan was built is in the appended record. Sabotage: make `GetAuditMetadata()` copy the
      dictionaries (a snapshot), then the measurement is red. If the measurement is red on the real code, the slice
      stops and reports to the CT; then every carried field leaves §25 and R1-D12's deferral rests on its conditions
      (1) and (3), and no meeting row writes a content value (`Title`, `Description`, `Location`, agenda `Text`) for
      any meeting, because such a value is written only through the carrier (S15-7, pre-review 1 F-40). The carrier
      depends on how a shared behaviour reads its input, so this test is what keeps a later change of `AuditBehavior`
      from dropping the fields silently.
      **`EntityId` of a create comes from the command (pre-review 1 F-42).** `AuditRequestMetadata.EntityId` is a
      `Guid?` value fixed when the plan is built (`AuditRequestMetadata.cs:9`; `AuditBehavior.cs:143, 168-187`), so the
      carrier cannot set it. `CreateMeetingCommand` and `ScheduleFollowUpMeetingCommand` therefore carry a server-only
      `NewMeetingId`, generated when the command is built (never on an HTTP request model, held by the S28-10
      reflection test). `CreateMeetingHandler` writes a new meeting with that id. `ScheduleFollowUpMeetingHandler`
      passes its own `NewMeetingId` to the `CreateMeetingCommand` it sends, so both records name the same meeting.
      Every other §25 row that creates a record follows the same rule in its own slice (§25 header).
      **A replay names the real meeting, under its own event (review 09 F-55).** Measured: `AuditBehavior` builds the
      plan, with `EntityId` and `Operation`, before the handler (`AuditBehavior.cs:47, 143`) and writes the record
      after it with those values (`:69-80, 168-180`); the request type is the command's name (`:171`). So a create that
      only replays an existing meeting (`MeetingRepositories.cs:158-165`) would be recorded `Succeeded` as the
      creation of `NewMeetingId`, an id no meeting has, and a follow-up answered by its own idempotency link or by a
      completion likewise; a `ReplayOfMeetingId` in the metadata does not correct the record's object. **Chosen:
      resolve the replay before the command runs, so the plan already names the real meeting.** One new
      `Features/Meetings/Services/MeetingCommandFactory.cs` (one public type, to be written) builds every
      `CreateMeetingCommand` and `ScheduleFollowUpMeetingCommand`, and every caller sends what it builds: the
      controller (`MeetingsController.cs:42, 201`), the sweep (`GenerateDueMeetingSeriesHandler.cs:160, 182`), the
      follow-up handler (`MeetingFollowUpCommandHandlers.cs:92`) and the Task Center's review meeting
      (`MeetingTaskBridgeCommandHandlers.cs:468`), the six constructions in four files that exist today.
      - **Create.** The factory computes the idempotency key the handler would compute (the organizer is
        `OrganizerUserId ?? the caller`, or the marker's acting identity; `IMeetingIdempotencyKeyResolver.Resolve`)
        and reads `FindByIdempotencyKeyAsync`. It sets the server-only `ReplayOfMeetingId` to the meeting found, or
        leaves it null. `GetAuditMetadata()` then returns, for null: `EntityId = NewMeetingId`, `Operation = Create`,
        event `meetings.meeting.created`; for a replay: `EntityId = ReplayOfMeetingId`, `Operation = Execute`, event
        `meetings.meeting.create-replayed`. The event name is written as the metadata value `Event`.
      - **Follow-up.** The factory reads the source and derives the five key values of the create the handler will
        send (title default, type, organizer, start and end; the handler sends exactly those and no longer derives
        them). It resolves, in this order: the follow-up's own idempotency link (`ResolveForFollowUp`; `ReplayKind =
        FollowUpLink`, `ReplayOfMeetingId` = the link's target), else a meeting with the create's key (`ReplayKind =
        CreateKey`), else nothing. `GetAuditMetadata()` returns `EntityId = NewMeetingId`, `Operation = Create`, event
        `meetings.meeting.follow-up-scheduled` for nothing, and otherwise `EntityId = ReplayOfMeetingId`, `Operation =
        Execute`, event `meetings.meeting.follow-up-replayed`; the carrier adds `Result` (`linked` when the link
        answered, `completed` with the carried count when S28-10's completion ran, `already-linked` when another
        call's link exists). The follow-up passes its `NewMeetingId` and its resolved `ReplayOfMeetingId` to the
        create it sends, so both records name the same meeting.
      - **The handler acts only on the resolved state.** S28-10's rules (the access check, the fixed 409, the
        completion, the lifecycle 409) apply to the meeting the factory resolved. When the handler finds another
        state (an unresolved create meets a meeting with its key inside its transaction or as a duplicate key,
        S15-11; a resolved meeting no longer has the key; a link appeared or disappeared), it writes nothing and
        answers 409 `MEETING_CONCURRENCY_CONFLICT` ("reload and retry"); the record is `Failed` and names the id the
        call resolved (for an unresolved create, the `NewMeetingId` it tried to write, which no meeting has: a failed
        attempt, not a creation). The caller's retry is resolved as a replay. **Behaviour change, stated (owner
        approval, §24.22):** of two identical creates that run at the same moment, today both answer success; from
        S25 the second answers 409 and its retry answers 200 with the first one's meeting (K11 still gives one
        meeting; the §16 K11 box states it, pre-review 3 F-58).
      - **Commands built without the factory (pre-review 3 F-58).** The handler has no resolution of its own: a
        `CreateMeetingCommand` built by hand reads as "resolved to nothing", and a hand-built
        `ScheduleFollowUpMeetingCommand` carries neither its resolution nor the derived create values. So the tests
        that build the two commands by hand are rewritten in this slice to build them through the factory: all 19
        constructions, in `MeetingCommandHandlerTests.cs` (5), `MeetingFollowUpCommandHandlerTests.cs` (12),
        `MeetingInvitationTests.cs:305` and `MeetingTwoUserFlowMongoTests.cs:451`. Three of them would go red without
        the rewrite: the K11 replay test (`MeetingCommandHandlerTests.cs:68-83`) builds the second call after the first has
        answered and still expects one meeting and the same id (it also asserts 200 now); the same-key follow-up test
        (`MeetingFollowUpCommandHandlerTests.cs:215-240`) gets its second call resolved as `FollowUpLink`, with its
        assertions unchanged; the default-title test (`:242-261`) becomes a factory test (the " (devam)" title, the
        type and the organizer are derived by the factory), and the handler test asserts that the create it sends
        carries the command's values unchanged. Tests that construct the controller, the sweep, the follow-up handler
        or the Task Center handler only gain the factory as a constructor argument. **Why no fallback in the
        handler:** a handler that resolved a hand-built command itself would keep a production path that only test
        commands reach (the factory scan allows no other construction under `src`), so those tests would measure a
        path production never takes; that path would record a replay as the creation of `NewMeetingId` (the F-55
        defect); and it would need a second marker ("never resolved" against "resolved to nothing") and a second copy
        of the follow-up derivation.
      - **Preparation lines on a replay (S26-2, S26-4).** They are sent to `ReplayOfMeetingId`, the meeting the record
        names, never to `NewMeetingId`; the bridge key is built with that meeting's id, so a second replay creates no
        task, and the replay record carries each line's result (task id or reason code) through the carrier.
      - **Guards.** A Roslyn source scan (the S28-2 package) asserts that `new CreateMeetingCommand(` and `new
        ScheduleFollowUpMeetingCommand(` occur in exactly one file under `services/Diten.Platform/src/`,
        `MeetingCommandFactory.cs`; S28-10's `PreAcceptedUserId` and `RequireCreatorCanView` scans then count the
        factory, which only forwards the two parameters, apart, and still allow exactly one caller that passes them,
        `MeetingFollowUpCommandHandlers.cs`. The S28-10 reflection test also holds `ReplayOfMeetingId` and
        `ReplayKind` off every HTTP request model.

      **Measurement** (through the real `AuditBehavior` and a recording `IAuditService`, real Mongo): (1) a create
      over HTTP: the record's `EntityId` is the stored new meeting's id, event `created`; (2) the same five values
      sent again by a viewer: 200, one record with `EntityId` = the stored meeting, event `create-replayed`, and no
      record of this call names an id that no meeting has; with two preparation lines, the tasks are linked to that
      meeting, the record lists both results, and a third call creates no task; (3) a follow-up: both records name the
      new meeting; (4) the same follow-up with the same key: one follow-up record, event `follow-up-replayed`,
      `Result = linked`, `EntityId` = the link's target, and no create record (the handler answers before it sends
      one); (5) the S28-8 "carry cut off in the middle" retry: the follow-up record names the existing meeting with
      `Result = completed` and count 3, and its create record is `create-replayed` naming the same meeting; (6) two
      identical creates held by a barrier after the factory's read: one 201 whose record names its meeting, one 409
      `MEETING_CONCURRENCY_CONFLICT` whose record is `Failed` and names its own `NewMeetingId`, with no meeting under
      that id; its retry is (2). Sabotage: build the plan from `NewMeetingId` whatever the factory resolved, then rows
      (2), (4) and (5) are red (a `Succeeded` record names an id no meeting has); let the handler replay a meeting the
      factory did not resolve (today's `FindOrCreateAsync` behaviour), then row (6) is red (a `Succeeded` create record
      without a meeting); let the handler keep the candidate's own new id instead of `NewMeetingId`, then row (1) is
      red; construct `CreateMeetingCommand` in the controller again, then the factory scan is red.
- [ ] S25-8 — **Follow-up ordering (review 01 F-2).** After `ScheduleFollowUpMeetingHandler` writes the carried
      lines, it re-sequences the whole agenda of the new meeting in one pass: carried lines first (K6, in their
      carry order), then mandatory lines (S18, once present), then template lines, numbered 0..n−1 with no duplicate
      `SortOrder`. Real-Mongo test: a follow-up of a meeting with two open actions, of a type with three template
      lines, gives the order carry, carry, template, template, template, with distinct `SortOrder` values. The same
      test runs through the series sweep (`ChainAsFollowUp = true`).
      **Order with the link (pre-review 3 F-59).** On a new follow-up and on a completion the order is: carry,
      re-sequence, then the follow-up link (S28-10's link last). A call that finds the link returns early
      (`MeetingFollowUpCommandHandlers.cs:68-77`) and never re-sequences, so a written link must mean the agenda is
      already in order. Cut rows (handler level, real Mongo, the S28-8 wrappers): (i) the agenda repository wrapper
      throws on the re-sequencing pass's first write, so the first call fails with every carried line written and
      no link; the retry with the same key completes it (S28-10), and the agenda is carry, carry, template,
      template, template with distinct `SortOrder` and one link; (ii) a link-service wrapper throws on the follow-up
      link write, after the re-sequencing; the retry writes no line, writes the link once and answers 200 with
      count 2. Sabotage: write the link before the re-sequencing, then row (i) is red (the cut call already wrote the
      link, its retry is answered by the early return, and duplicate `SortOrder` stays); re-sequence only on a new
      follow-up and not on a completion, then row (i) is red; write the link only when the completion carried a
      line, then row (ii) is red (no link after the retry).

**Failure paths.** More than 50 lines or a line over 500 characters → 400, and nothing is written. A type with an
empty template → an empty list, and the form works as today. If the invite mail fails, the meeting and its agenda
stay (K12, existing). No `create` → no Create button (UAS-001).

**Tests.** Handler tests for `null`, `[]` and a list; write-order test (agenda before the invite); retry test;
follow-up, series and Task Center review-meeting template tests (S25-5); the six S25-7 replay audit rows and the
factory scan (review 09 F-55); the 19 hand-built test constructions rewritten through the factory and the S25-8
cut rows (pre-review 3 F-58, F-59); JS tests (list editing, a type change replaces only the untouched lines (R3), no prefill parameter). Sabotage:
move the agenda write after `SendInviteAsync`, then the order test is red. Re-add the client prefill after create,
then the double-application test is red. Skip the re-sequencing pass, then the S25-8 test is red (duplicate
`SortOrder`). Snapshot the carrier in `GetAuditMetadata()`, then the S25-7 carrier measurement is red. **L10n:** 7 languages (list labels, card description (R3), help). **Permissions:**
`platform.meetings.create` (unchanged). **Tenant isolation:** agenda rows take the meeting's tenant on the server
(`TenantRepository`). **Depends on:** S25 does not start until Q23 is answered; yes → the shared mirror gets
`["Meetings"] = 18` (written by this CT after the owner's explicit XMC-001 answer, reviewed by the library owner, per
card S-90 §7c); no → `PlatformConfiguration` is used and Q13 is reopened. S25 also does not start until Q28 is answered (pre-review 2 F-47). **R3: both are answered (Q23 yes, Q28 C; §24.54.3), so this condition is met; the library owner's review is written into S25's work text.** S28 (S25-6 relies on S28-10). No other
R1 slice: it uses today's `AgendaTemplate`, and S18 joins when it lands. **R3:** S25 also waits for S52, S39 and part 1 of the shared agenda row (§24.51), and for S43 under the delay rule of "R3 sırası" (§24.7). **Estimate:** 1–2 prompts (with the follow-up re-sequencing it may need a second;
fix round 8 adds the command factory, its six construction sites and the replay audit rows, review 09 F-55; the
test rewrites and the two cut rows of fix round 9, pre-review 3 F-58 and F-59, fit in the 2). **Evidence:** E5 (E4 before fix round 7; the S25-5 review-meeting row crosses MOD-0024's task write gate, §26 DL-25).

### 24.29 S26 — Preparation tasks on the create form (never a block)

**Status: draft / not approved.** Owner "ekle-uc" (2026-10-27). ADR-003 §1 ("toplantıdan **önce** … görev açmak"),
§4, §5. R1-D13.

**Measured today (@826150ef4).**
- A preparation task can be raised only from the meeting detail page, after the meeting is saved, through
  `POST /{id}/tasks` (`MeetingsController.cs:213-215`: `platform.meetings.update` + `platform.tasks.create`).
- The bridge sets link type `preparation` when the task is created before `StartAt`, and `bornFromMeeting` otherwise
  (`MeetingTaskBridgeCommandHandlers.cs:242-244`, `RecordLinkTypes.Preparation` in `RecordLink.cs:100`).
- The due date is optional with no default (`task-from-meeting-dialog.js:44-79`).
- No meeting page shows preparation readiness.

**What the user gets.**
- On the create form, a "Preparation tasks" section with lines (title, assignee, due date). Each line becomes an
  ordinary MOD-0024 task, created right after the meeting and linked to it as preparation.
- The due date defaults to the meeting start. A later due date gets a warning, not a refusal.
- The meeting detail page shows "Preparation: x / y done".
- About 24 hours before the start, the organizer gets a reminder if preparation is still open.
- **Nothing about preparation ever blocks the meeting.**

**Files / areas.**
- `MeetingModels.cs`: `CreateMeetingRequest.PreparationTasks`, `MeetingDto.Preparation` (`Done`, `Total`,
  `NotVisible` per Q20), and a per-line result list on the create response.
- `MeetingCommandHandlers.cs` (create: one internal `CreateTaskFromMeetingCommand` per line, after the meeting rows
  and before the invite).
- `MeetingQueryHandlers.cs` (`GetMeetingById`: preparation counts through `IRecordLinkService` and the same
  `TaskRelatedRecordResolver` read rule as the linked-task list).
- New `BackgroundJobs/MeetingPreparationReminderJob.cs` and its args, on the existing Hangfire seam (with its own
  `EnabledJobs` key, the S11 pattern).
- New GR-named `Commands/SendDueMeetingPreparationRemindersCommand.cs` and its handler.
- `Infrastructure/Services/MeetingInviteMailer.cs` (a reminder send). One additive template key in
  `Infrastructure/Persistence/Configurations/NotificationTemplateSeed.cs`, in 7 languages.
- `Meeting.cs` (`PreparationReminderSentForStartAt`).
- `Views/Meetings/_Form.cshtml`, `form.js`, `Details.cshtml`; resx in 7 languages; the `MEETINGCREATE` and
  `MEETINGDETAIL` help.
- **No file in `Features/Tasks/**` changes, and `TaskItem` gets no field.**

**Acceptance criteria**
- [ ] S26-1 — The "Preparation tasks" section is rendered only for a creator who also holds `platform.tasks.create`
      (Q22), and only while Start is in the future. Each line has a title (required), an assignee (from the task
      assignment picker the detail dialog already uses), an optional description and a due date.
- [ ] S26-2 — After the meeting row exists, on **every** create call that returns the meeting (`isNew` true, **or**
      false when S28-10 returns the existing meeting to a caller who can view it; review 01 F-9, review 02 F-11), each
      line is sent **in-process** as the existing
      `CreateTaskFromMeetingCommand`. It goes through `CreateTaskItemCommand`, `TaskAssignmentIntentRules` and
      `ITaskAssignmentGuard` unchanged (K2), and is linked with `RecordLinkTypes.Preparation`. No second
      task-creation path and no new link type. The server checks `platform.tasks.create` itself, because an
      in-process send does not pass the controller's attributes (K9).
- [ ] S26-3 — **Per-line result, never all-or-nothing (K12).** The create response is still 201 for the meeting and
      lists each line as `created` (task id) or `failed` (reason code, for example the assignment-scope refusal or a
      missing permission). The form names the failed lines and offers to retry them from the detail page. A test
      with one in-scope and one out-of-scope assignee gives 1 created and 1 failed, and the meeting exists.
- [ ] S26-4 — **Idempotent on retry.** Each line carries a `ClientLineKey`. The bridge key is
      `ResolveForTaskBridge(meetingId, actor, ClientLineKey)`. Retrying the same create returns the same meeting and
      the same task ids, with no second task and no second link. Because the lines are sent even when `isNew` is false
      (`MeetingCommandHandlers.cs:151-155` and `:198-200` skip only the attendee rows and the invite), a request cut
      off after the meeting was written still gets its preparation tasks on the retry. This holds only for a caller
      S28-10 lets through: a retry by a caller who cannot view the existing meeting gets S28-10's fixed 409, and **no
      line is sent**. Test: the first call fails after the meeting insert, and the retry creates every task exactly
      once. A second test sends the same five key values as a non-viewer, and no task and no link are written.
      **Which meeting gets the lines on a replay (review 09 F-55).** From S25 the replay is resolved before the
      command runs (S25-7), so the lines go to `ReplayOfMeetingId`, the meeting the `create-replayed` audit record
      names, and never to the command's unused `NewMeetingId`; the bridge key uses that meeting's id. A call that
      loses the race to an identical create gets 409 `MEETING_CONCURRENCY_CONFLICT` and sends no line; its retry is a
      replay and sends them. Test (with S25-7's row 2): the retry's tasks are linked to the meeting the replay record
      names, its record lists each line's result, and a further retry creates no task and no link. Sabotage: send the
      lines with `NewMeetingId` on a replay, then the row is red (the bridge refuses a meeting that does not exist, or
      the record and the links name different meetings).
- [ ] S26-5 — Due date: if it is left empty, it is the meeting **start**. A due date after the start is accepted and
      returns the warning `MEETING_PREPARATION_DUE_AFTER_START`, shown next to the line. This is never a 4xx.
- [ ] S26-6 — The detail page shows "Preparation: x / y done". It counts `preparation` links whose task is `Done` out
      of all `preparation` links, under the task read rule (Q20; BL-541). A task the reader may not read never shows
      its title, assignee or due date. With no preparation links, the line is not shown.
- [ ] S26-7 — **Binding rule R1-D13:** creating, holding, rescheduling, cancelling and publishing minutes are never
      refused or delayed because of preparation status. Tests try each one with open preparation tasks and assert
      success. Rescheduling does **not** change any preparation task's `DueAt` (test reads the task after a
      reschedule). Task owners are notified only through K7. If K7 is not implemented today (§24.27), the slice
      records the gap and does not build it.
- [ ] S26-8 — Reminder: `SendDueMeetingPreparationRemindersCommand` is run by `MeetingPreparationReminderJob`
      (hourly, tenant by tenant, like `MeetingSeriesSweepJob`). For each `Scheduled` meeting starting in the next 24
      hours that has at least one open preparation task, it claims
      `Meeting.PreparationReminderSentForStartAt = StartAt` under an expected-version write, **then** e-mails the
      organizer (Q21) once. A second run sends nothing, and a rescheduled meeting gets one new reminder. Confidential
      meetings follow S15-6: the subtype name, no title. The mail lists counts only, never task titles. **It does not
      run while background jobs are off (BL-536).** The detail page says so next to the preparation line.
- [ ] S26-9 — Help text in 7 languages explains preparation tasks, the never-a-block rule, and that the reminder
      needs background jobs.
- [ ] S26-10 — **A creator who could not view the meeting (review 02 F-16).** Each line goes through
      `CreateTaskFromMeetingCommand`, which S28-1 guards with the **creator** as the actor. If the creator is neither
      the organizer nor an attendee, every line would be refused with 404. No screen sends such a request. The create
      form always sends `organizerUserId: null` (`form.js:174`; `Views/Meetings/_Form.cshtml` has no organizer
      field), so the organizer is the creator (`MeetingCommandHandlers.cs:115`), and no R1 slice adds an organizer
      field. Only a direct API caller who names another organizer can send it. **Since review 03 (F-19) this is
      covered by S28-10's general up-front rule**, which S28 builds for every create from the create endpoint, with
      or without preparation lines. The handler applies the same `CanView` predicate to the meeting **about to be
      created**: the requested organizer, the requested attendees that pass the eligibility filter (`:178-181`), the
      creator's `read-all`, and, from S15, the chosen subtype's confidential flag. A creator who would not be able to
      view it is refused **before anything is written** with 400 `MEETING_CREATOR_CANNOT_VIEW`. The earlier
      S26-only code `MEETING_PREPARATION_CREATOR_CANNOT_VIEW` is dropped; it was never built. **S26 adds no form
      text for this rule** (review 04 F-25). The form cannot trigger the rule, so a hint there would be dead text in
      7 languages. The rule is defensive, and S26 tests it with preparation lines through the API.
      **Why this choice.** Creating the meeting and failing every line (K12 partial success) was rejected: the
      failure is certain before anything is written, and S26-3's recovery ("retry from the detail page") is not
      available to a creator who cannot open the meeting. "The organizer must be the creator" was rejected because
      the API accepts another organizer today (`:115`), and S28 narrows what the API accepts only by visibility.
      This refusal is input validation on the request, not preparation status, so R1-D13 ("never a block") is not
      affected. Test (a direct API request): an organizer-other, creator-not-attendee request with one line gives
      400, and no meeting, attendee, task or mail exists. The same request with the creator added as an attendee
      gives 201 and the task.

**Failure paths.**
- No `tasks.create` → no section, and a request that still carries lines gets each line refused with
  `MEETING_PREPARATION_TASK_FORBIDDEN`. The meeting is still created.
- Assignee out of scope → that line fails with MOD-0024's own reason code.
- Start in the past → the section is hidden. A request that still carries lines gets them refused with
  `MEETING_PREPARATION_START_PASSED`, because the bridge would otherwise link them as `bornFromMeeting`.
- Mail failure in the reminder → logged, and the claim stays, so no retry storm. Same posture as K12.
- Cross-tenant assignee → refused by the task guard (existing).
- A creator who could not view the meeting → 400 `MEETING_CREATOR_CANNOT_VIEW` before anything is written
  (S28-10's general rule; S26-10). Only a direct API request can reach it; the create form cannot.
- A retry by a caller who cannot view the existing meeting → S28-10's fixed 409, and no line is sent (S26-4).

**Tests.** The handler and HTTP per-line matrix with the **real** `ITaskAssignmentGuard`; the idempotency test; the
never-a-block tests (S26-7); the reminder claim test (two runs, one mail; reschedule, one more); the read-rule count
test. Sabotage: make one failed line abort the create, then S26-3 is red. Gate publish on open preparation, then
S26-7 is red. Drop the claim, then the double-reminder test is red. Skip S28-10's up-front creator check, then the
S26-10 test is red (a meeting is written and every line fails with 404). **L10n:** 7 languages (section, warnings,
reasons, reminder template, help). **Permissions:** `platform.meetings.create` + `platform.tasks.create` (no new
key). **Tenant isolation:** tasks and links are created in the caller's tenant through the existing commands; the
reminder job runs inside each tenant's `TenantScope`. **Audit:** `CreateTaskFromMeetingCommand` is called unchanged
(known debt L85). The reminder command uses path `a` (§25). **Depends on:** S25 (same create block and form section
order); S28 (the guarded bridge command, and S28-10's up-front creator rule and retry rule, which S26-10 and S26-4
rely on; review 02 F-16, review 03 F-19). **Estimate:** 2 prompts. **Evidence:** E5 (crosses into MOD-0024 task creation and runs a background job).

### 24.30 S27 — Required and optional attendees with agenda presenter and time box

**Status: draft / not approved.** Owner "ekle-uc" (2026-10-27). R1-D14.

**Measured today (@826150ef4).**
- `MeetingAttendee` has `MeetingId`, `UserId`, `InvitationResponse`, `AttendanceStatus` and `MailUndeliveredAt`. It
  has no role.
- `AgendaItem` has `MeetingId`, `Text`, `SortOrder`, `RecordLinkId` and `CarriedFromMeetingId`. It has no presenter
  and no duration.
- The `.ics` `ATTENDEE` line carries `CN`, `RSVP=TRUE` and `PARTSTAT` but no `ROLE` (`MeetingIcsBuilder.cs:98-102`). (before S35; from S35 see §16 K5)

**What the user gets.** Each invitee is marked required or optional on the create and edit forms and on the detail
page. Calendar invites say which one applies. Each agenda line can name a presenter (an attendee) and a time box in
minutes. The form warns when the time boxes add up to more than the meeting length.

**Files / areas.**
- `MeetingAttendee.cs` (`IsOptional`), `AgendaItem.cs` (`PresenterUserId`, `DurationMinutes`).
- `MeetingModels.cs`: `CreateMeetingRequest.OptionalAttendeeUserIds`, `AddMeetingAttendeesRequest` per-user
  `IsOptional`, agenda line shape with presenter and duration, the new `SetMeetingAttendeeRoleRequest`, and DTOs.
- The create and add-attendee handlers, `AgendaItemCommandHandlers.cs` (add and update).
- New GR-named `Commands/SetMeetingAttendeeRoleCommand.cs` with its handler and validator.
- `Services/MeetingIcsBuilder.cs` (`ROLE`).
- `MinutesCommandHandlers.cs`: the S16 rule per Q19.
- **Organizer reassignment (S27-8, review 06 F-36):** `MeetingCommandHandlers.cs` (`ReassignMeetingOrganizerHandler`
  gains `IMeetingAttendeeRepository` and `IPlatformTransactionExecutor`), `Commands/ReassignMeetingOrganizerCommand.cs`
  (moved out of the bundled file to add the audit interfaces), and session overloads of the attendee create and
  update in `Domain/Repositories/IMeetingRepositories.cs` and `Infrastructure/Persistence/Repositories/MeetingRepositories.cs`.
- API and proxy actions; `_Form.cshtml`, `form.js`, `Details.cshtml`; resx in 7 languages; help.
- The audit ledger (`AddAgendaItemCommand` L55, `ReassignMeetingOrganizerCommand` L128). `AddMeetingAttendeesCommand`
  L57 leaves the ledger in S16 (S16-8, review 09 F-57); S27 extends its record.

**Acceptance criteria**
- [ ] S27-1 — `MeetingAttendee.IsOptional` (default `false`) is set from `OptionalAttendeeUserIds` on create, from
      the per-user flag on add, and through `PUT {id}/attendees/{userId}/role` (`platform.meetings.update`).
      Attendee rows written before S27 read as required. The organizer's row can never be optional (409
      `MEETING_ATTENDEE_ORGANIZER_REQUIRED`).
- [ ] S27-2 — Invite, change and cancel `.ics` carry `ROLE=REQ-PARTICIPANT` or `ROLE=OPT-PARTICIPANT` on every
      `ATTENDEE` line. The UID and SEQUENCE rules are unchanged (S5b). Golden-string test on the builder.
- [ ] S27-3 — (Owner answer Q19 = yes, 2026-10-27.) When S16's attendance-mandatory rule is active, publish and
      correct require a mark for every **required** attendee only, the organizer included. An optional attendee may
      be marked but does not have to be. Q5 (declined invitees are marked) applies to required attendees.
- [ ] S27-4 — `AgendaItem.PresenterUserId` must be an attendee of the same meeting (400
      `MEETING_AGENDA_PRESENTER_NOT_ATTENDEE`) when it is set on create, add or update. If the presenter is later
      removed as an attendee, the line keeps the value and the detail page labels it "no longer invited". It is not
      cleared silently, and `RemoveMeetingAttendeeCommand` is not changed.
- [ ] S27-5 — `AgendaItem.DurationMinutes` is 1..480 or null. On the create form and the detail agenda, when the sum
      of durations is larger than End − Start, a warning is shown with both numbers. The meeting is never refused.
- [ ] S27-6 — The list, detail page and minutes editor show "optional" next to optional attendees, and the presenter
      and minutes next to each agenda line. The calendar feed is unchanged. Visibility (D3, S15) does not depend on
      `IsOptional`.
- [ ] S27-7 — Audit: `AddAgendaItemCommand` and `ReassignMeetingOrganizerCommand` (S27-8) move to path `a`, and
      `SetMeetingAttendeeRoleCommand` is new on path `a` (§25). `AddMeetingAttendeesCommand` is already on path `a`
      from S16 (S16-8, review 09 F-57), and S27 adds `IsOptional` per added user to its record.
      `UpdateAgendaItemCommand` is already on path `a` from S18. The `AddAgendaItemCommand` row follows S15-7's names-only rule on a confidential
      meeting (pre-review 1 F-40): test through the real `AuditBehavior` that adding a line to a confidential meeting
      records `Text` as a name and not its text, with the sabotage of S15-7.
- [ ] S27-8 — **The organizer stays required after a reassignment (review 06 F-36).** Today
      `ReassignMeetingOrganizerHandler` changes only `Meeting.OrganizerUserId` and `PreviousOrganizerUserId`
      (`MeetingCommandHandlers.cs:407-408`) and touches no attendee row. From S27, after its existing checks, it writes
      in **one Platform transaction** (`IPlatformTransactionExecutor`, as `PublishMinutesHandler` does):
      - the meeting, under the request's `ExpectedVersion`, as today;
      - the new organizer's attendee row: if they have a non-deleted row, it becomes `IsOptional = false` and
        `InvitationResponse = Accepted`; if they have none, one row is created with `IsOptional = false` and
        `Accepted`. The unique index `(TenantId, MeetingId, UserId, IsDeleted)`
        (`PlatformSchemaManifest.Meetings.cs:95-101`) keeps it to one row.

      **Why `Accepted`, also over an earlier `Pending` or `Declined`:** the module counts an organizer `Accepted` in
      their own meeting (`MeetingCommandHandlers.cs:157-167`). A `Pending` row would put an invitation card for a
      meeting they organize on their Task Center and leave it out of their time planning, which counts only
      `Accepted` rows (`MeetingGatewayAdapter.cs:27-28`), the reason Q25's scheduler row is `Accepted` too; and the
      "added to your calendar" mail the reassignment already sends them (`:416-423`, BL-387) says the same.
      **The previous organizer's row** is not changed: it stays an ordinary required attendee row with its response
      (`Accepted` from the create), so they keep seeing the meeting as an attendee, and the next change or cancel
      mails them like any attendee (the comment at `:416-420`). Removing them is an ordinary
      `RemoveMeetingAttendee`.
      **No half state:** a stale `ExpectedVersion` gives the existing 409 and no row is written; no transaction
      available gives the existing 503 and nothing is written; the mail is sent only after the commit, as today.
      **Audit:** this changes what the command writes, so `ReassignMeetingOrganizerCommand` moves to path `a` here
      (R1-D12) and its ledger line L128 is removed in this slice. Its record carries `MeetingId` and
      `NewOrganizerUserId` (command fields) and, through S25's carrier, the previous organizer and the row action
      (`created`, `made-required-and-accepted` or `unchanged`).
      **Interim gap, stated:** S16 lands before S27 (§24.7). Until S27, a meeting reassigned to someone without an
      attendee row has no organizer row, so S16's attendance-mandatory rule (every row, S16-1) does not ask for the
      new organizer's mark. The owner may pull S27 forward to close it earlier.

      Tests (HTTP, real Mongo): reassign to an optional `Pending` attendee → that row is required and `Accepted`, and
      there is still one row for that user; reassign to a non-attendee → one new row, required and `Accepted`; the
      previous organizer's row is unchanged in both; a stale version → 409 and no attendee row change; on an
      attendance-mandatory type, publishing with the new organizer unmarked → 409
      `MEETING_MINUTES_ATTENDANCE_INCOMPLETE`, and with the mark → 200.
- [ ] S27-9 — **Role changes and the reassignment take part in S16-8's shared version (review 09 F-57).** The new
      `SetMeetingAttendeeRoleHandler` and the S27-8 transaction of `ReassignMeetingOrganizerHandler` follow S16-8
      step 1: inside one Platform transaction they read the meeting in the session, check its lifecycle there
      (`UpdateMeetingHandler.CheckEditable`; a role change on a cancelled or completed meeting gets the existing 409
      `MEETING_CANCELLED` or `MEETING_COMPLETED`, as the add and the remove do), write the attendee row and write the
      meeting under the version read there (`Version` + 1). The reassignment already writes the meeting in its
      transaction (S27-8); it moves its lifecycle check (today before any write, `MeetingCommandHandlers.cs:389-398`)
      into the transaction as well. The add's per-user `IsOptional` (S27-1) is written by S16-8's add transaction.
      So an **optional → required** change, or a reassignment that creates or upgrades the new organizer's required
      row, between the publish's check and its commit makes the publish rerun, and its check then counts the
      required row (S27-3).
      Tests (handler level, real Mongo replica set, S16-8's hook): an attendance-mandatory meeting whose draft marks
      every required attendee and leaves optional attendee O unmarked; the hook makes O required (200); the publish
      reruns and answers 409 `MEETING_MINUTES_ATTENDANCE_INCOMPLETE`; after O is marked it answers 200. The same row
      with the hook reassigning the organizer to a non-attendee (a new required row) answers 409 as well. A role
      change on the published meeting answers 409 `MEETING_COMPLETED`, and the row is unchanged. Sabotage: drop the
      meeting write from `SetMeetingAttendeeRoleHandler`, then the optional → required row is red (the publish
      commits 200 with O required and unmarked).

**Failure paths.** Making the organizer optional → 409. A presenter who is not an attendee → 400. A duration out of
range → 400. Without `update`, the role toggle is not rendered and the API answers 403. Changing the role of an
attendee not on the meeting → 404 `MEETING_ATTENDEE_NOT_FOUND` (existing code). Cross-tenant → 404. Concurrent edit
→ 409 (existing). A reassignment with a stale version or no Platform transaction → 409 or 503, and neither the
organizer nor any attendee row changes (S27-8). A role change on a cancelled or completed meeting → the existing 409
`MEETING_CANCELLED` / `MEETING_COMPLETED`; a role change that meets a publish in flight reruns, or after three
conflicts in a row answers the existing 503, with nothing written; no Platform transaction → 503 (S27-9).

**Tests.** Real-Mongo test that a pre-S27 attendee row reads as required; HTTP role change; the `.ics` golden
strings; the Q19 publish test (one optional attendee left unmarked, then publish succeeds); presenter validation; JS
sum-warning test; the S27-8 reassignment tests; the S27-9 race rows. Sabotage: drop `ROLE` from the builder, then the
golden test is red. Drop the meeting write from the role change, then the S27-9 optional → required row is red.
Count optional attendees in the S16 check, then the Q19 test is red. Drop the organizer-row step from
`ReassignMeetingOrganizerHandler`, then the S27-8 rows are red (the optional row stays optional, no row is created,
and the publish with the new organizer unmarked succeeds). **L10n:** 7 languages. **Permissions:** `create` (on the form), `update`
(role change, agenda edits); no new key. **Tenant isolation:** unchanged (tenant-scoped repositories; attendee and
presenter checks are within the meeting). The new role write is covered by S28's guard (non-viewers get 404).
**Depends on:** S25 (agenda lines on the create form; the audit carrier S27-8 uses); S16 for S27-3 and S27-9 (S16-8's transactions and session overloads); S18 (`UpdateAgendaItemCommand` already on path
`a`; review 01 F-5); S28 (write guard).
**Estimate:** 2 prompts (1–2 before fix round 5; S27-8 adds the reassignment rule and its audit move). **Evidence:**
E4.

### 24.31 S28 — Meeting access security (writes and BL-541)

**Status: draft / not approved.** From independent review 01, F-1 (ENGEL) and F-4. **First in the order.** R1-D15.

**Why first.** This is a security hole for **every** meeting today, not only confidential ones. A user who holds a
write key (for example `platform.meetings.update`) and knows a meeting's id can change a meeting they are not part
of, and can make themselves part of it. They can add themselves as an attendee or reassign the organizer to
themselves, and then read the whole meeting. The meetings side of BL-541 (work list A3, Dalga 1.1) is closed here as
well.

**Measured today (@826150ef4; confirmed by the CT in review 01).**
- `MeetingEligibility.CanView` is defined at `MeetingCommandHandlers.cs:63-64`. It is called **only** by query
  handlers (`MeetingQueryHandlers.cs:51-52, 245-246, 371-372`; `MeetingReportQueryHandlers.cs:39-53`). No command
  handler calls it.
- Write endpoints carry only `[HasPermission]` (`API/Controllers/MeetingsController.cs`).
- `AddMeetingAttendeesHandler` (`MeetingCommandHandlers.cs:429-503`) and `ReassignMeetingOrganizerHandler`
  (`:359-426`) check existence and editability only.
- `PublishMinutesHandler` returns the published content in its response (`MinutesCommandHandlers.cs:245-262, 306`).
- `ScheduleFollowUpMeetingHandler` reads the source without a visibility check
  (`MeetingFollowUpCommandHandlers.cs:57-62`), and copies its title by default (`:79`).
- BL-541 (`docs/roadmap/backlog/product-backlog.md:9857`):
  - the report's action rows carry the task title, assignee and due date without the task read rule
    (`MeetingReportQueryHandlers.cs:148-151`);
  - `MeetingRelatedRecordResolver.cs:28-31` gives a task reader the meeting title without the meeting's visibility
    rule.
- **Added in fix round 2 (review 02; read again at `274e417c4`, where the Meetings code is unchanged).**
  - The create key is organizer, type, start, end and title, with **no caller** (`MeetingIdempotencyKeyResolver.cs:9-22`).
    `CreateMeetingHandler` returns an existing meeting on a key match (`MeetingCommandHandlers.cs:151-152`), with its
    attendees, as a full `MeetingDto` and status 201 (`:194`, `:202-203`), whoever the caller is.
  - `CreateMeetingHandler` checks `FollowUpOfMeetingId` for existence only (`:123-131`): 404 or a write.
  - `ScheduleFollowUpMeetingHandler` takes whatever meeting `CreateMeetingCommand` returns (`MeetingFollowUpCommandHandlers.cs:92-100`),
    and then writes the follow-up link and carried agenda lines onto it (`:115-122`, `:233-248`). Its comment at
    `:102-108` names the key collision.
  - `ScheduleReviewMeetingForTaskHandler` sends `CreateMeetingCommand` with the caller as organizer
    (`MeetingTaskBridgeCommandHandlers.cs:457-468`).
  - Handlers check state right after the load: 409 in `UpdateMeetingHandler` (`MeetingCommandHandlers.cs:237-241`)
    and `AddMeetingAttendeesHandler` (`:460-465`); `SaveMinutesDraftHandler` answers a 400 that reveals the attendee
    list (`MinutesCommandHandlers.cs:139-144`); `RespondToInvitationHandler` answers 409 (`MeetingCommandHandlers.cs:603-607`)
    before it looks up the caller's attendee row (`:623-628`).
  - Not-found bodies differ by handler: `MEETING_NOT_FOUND` "The meeting does not exist." in most handlers
    (for example `MeetingCommandHandlers.cs:234`); `MEETING_FOLLOW_UP_NOT_FOUND` "This meeting could not be found."
    in the follow-up handler (`MeetingFollowUpCommandHandlers.cs:58-61`); `MEETING_NOT_FOUND` "This meeting could not
    be found." in the bridge (`MeetingTaskBridgeCommandHandlers.cs:137-141, 312-316`). `MeetingCommandHandlers.cs`
    holds seven handler classes and the static class `MeetingEligibility` (`:19, 67, 207, 295, 359, 429, 506, 579`;
    corrected in fix round 3, review 03 F-22).
  - The report builds `titleById` from **all** meetings (`MeetingReportQueryHandlers.cs:63`), adds continuation
    meetings the caller cannot see (`:122-133`), and prints the current-meeting title from it (`:148-151`). The
    export writes `CurrentMeetingTitle` and the task `Title` as they are (`MeetingReportExportSerializer.cs:45-53`).
    `TaskLinks.InaccessibleTitleCode` is `"TASK_NOT_ACCESSIBLE"` (`Features/Tasks/TaskLinks.cs:36`).
    `MeetingReportExportDisclaimer.cs:21-30` chooses text by locale from a 7-language map.
  - `UpdateMeetingSeriesHandler` rewrites the series organizer and attendees with no relation or visibility check
    (`MeetingSeriesCommandHandlers.cs:167-181`). The sweep chains from `LastGeneratedMeetingId`
    (`GenerateDueMeetingSeriesHandler.cs:147`, `:166-182`). `CreateMeetingSeriesCommand` carries the HTTP request
    model (`MeetingCommands.cs:80-81`; `MeetingModels.cs:473-486`).
- **Added in fix round 3 (review 03; the Meetings code is unchanged since `826150ef4`).**
  - A failed occurrence never moves `LastGeneratedMeetingId` (`GenerateDueMeetingSeriesHandler.cs:93-103`; the
    pointer is written only on success, `:107`), and every later occurrence chains from that pointer (`:147`). A
    source the series organizer cannot view would therefore stop the series for good, and there is no manual way
    out: attendees cannot be added to a cancelled or completed meeting (`MeetingCommandHandlers.cs:460-465`), and
    the organizer changes only on a scheduled one (`:389-398`).
  - `RespondToInvitationHandler` answers a caller without a row with 404 `MEETING_ATTENDEE_NOT_FOUND` "This meeting
    has no invitation for you." (`MeetingCommandHandlers.cs:623-628`). Two existing tests assert that code:
    `MeetingInvitationTests.cs:119-120` and `MeetingTwoUserFlowMongoTests.cs:119-120`. No existing test asserts 201
    on a create retry; the 201 assertions are on first calls (`MeetingInvitationTests.cs:308`,
    `MeetingTwoUserFlowMongoTests.cs:459`).
  - 14 test files under `tests/Diten.Platform.Application.Tests/Meetings/` build a handler that S28 guards by hand
    (about 40 `new …Handler(` constructions), for example `MeetingInvitationTests.cs:299`,
    `MeetingTwoUserFlowMongoTests.cs:447`, `MeetingHttpTests.cs:222` and `MeetingSeriesSweepEndToEndMongoTests.cs:208`
    for `CreateMeetingHandler` (review 03 cites the same constructions one to three lines further down).
  - The report's `CurrentMeetingId` is a non-nullable `Guid` (`MeetingReportModels.cs:112`), filled at
    `MeetingReportQueryHandlers.cs:151`, and the export writes it as a column (`MeetingReportExportSerializer.cs:52`).
    The report screen shows only the current-meeting title (`Report/index.js:124`).
  - The follow-up dialog sends `organizerUserId: null` and `attendeeUserIds: null` (`follow-up-dialog.js:91-93`; before S34, see §24.37), so
    a follow-up scheduled by a source attendee who is not the organizer has only the source organizer as attendee.
  - The create form reads `ok`, `reasonCode` and, on success, `data.id` from the create call (`form.js:179-194`);
    `form.js:103` is the edit page's load call, not the create call.
  - No project in the repository references `Microsoft.CodeAnalysis` today (searched in every `*.csproj`).

**What the user gets.** Nobody can change, take over or read a meeting through a write action unless they could
already see it. The report and its export stop showing details of tasks the reader may not read. The Task Center
stops showing the titles of meetings the reader may not see.

**Files / areas.**
- New `Features/Meetings/Services/MeetingWriteAccess.cs`: one helper with one public type. It loads the meeting and
  its attendee ids and applies `CanView` with the caller and `read-all` (or, under the system-origin marker, with
  the marker's acting identity and no `read-all`, S28-4), and with the confidential input once S15 lands. It answers
  "visible" with the loaded meeting, or "not visible"; it never builds a response itself, so each handler answers
  with its own not-found body (S28-1).
- New system-origin marker type (one public type in its own file under `Features/Meetings/Services/`), carried as a
  **command** parameter, never on a request model (S28-4).
- Every write handler listed in S28-1 and S28-10: `MeetingCommandHandlers.cs`, `AgendaItemCommandHandlers.cs`,
  `MinutesCommandHandlers.cs`, `MeetingFollowUpCommandHandlers.cs`, `MeetingTaskBridgeCommandHandlers.cs`.
- `Commands/MeetingCommands.cs`: the marker parameter on `CreateMeetingCommand` and `ScheduleFollowUpMeetingCommand`,
  and the `RequireCreatorCanView` and `PreAcceptedUserId` parameters on `CreateMeetingCommand` (S28-10; the second
  from owner answer Q25). All are optional trailing **command** parameters, never on an HTTP request model, so no
  existing caller changes and no client can set them.
- `GenerateDueMeetingSeriesHandler.cs`: creates the system-origin marker with the series organizer, checks the chain
  source through `MeetingWriteAccess` and falls back to an unchained create (S28-4, S28-11).
- `Handlers/QueryHandlers/MeetingReportQueryHandlers.cs`, `MeetingReportModels.cs` (the `MEETING_NOT_ACCESSIBLE`
  constant, and `CurrentMeetingId` becomes `Guid?`), `Services/MeetingReportExportSerializer.cs`, and a new
  `Services/MeetingReportExportPlaceholders.cs` (S28-6).
- `MeetingModels.cs`: the reason codes `MEETING_CREATE_CONFLICT`, `MEETING_CREATOR_CANNOT_VIEW` and
  `MEETING_FOLLOW_UP_CONFLICT` (S28-10).
- **Carry first, link last (S28-10, review 09 F-56):** `MeetingFollowUpCommandHandlers.cs` (the order of the link and
  the carry, the line-level skip, the 409 on a duplicate carried line) and
  `Infrastructure/Persistence/Schema/PlatformSchemaManifest.Meetings.cs` (the partial unique index on carried agenda
  lines, §24.4), with the read-only duplicate count run before it is added.
- `Diten.Platform.Application.Tests.csproj`: one test-only package reference, `Microsoft.CodeAnalysis.CSharp`, for
  the S28-2 scan (new in the repository; the version is pinned in the slice like the other references).
- Existing tests that change (review 03 F-20): `MeetingInvitationTests.cs:119-120` and
  `MeetingTwoUserFlowMongoTests.cs:119-120` now expect 404 `MEETING_NOT_FOUND` (S28-1), and every hand-built
  construction of a guarded handler changes with that handler's constructor, which gains `MeetingWriteAccess` (the
  14 files measured above, including the hand-built dispatchers in `MeetingHttpTests.cs:222-236` and
  `MeetingSeriesSweepEndToEndMongoTests.cs:206-218`).
- **The sweep unit test also changes (review 04 F-27):** `GenerateDueMeetingSeriesHandlerTests.cs`. Its `Build`
  helper constructs `GenerateDueMeetingSeriesHandler` by hand with three arguments (`:47`). The handler gains
  `MeetingWriteAccess` (S28-11), so `Build` also creates one over the existing `FakeMeetingRepository` and
  `FakeMeetingAttendeeRepository` (`MeetingS2TestDoubles.cs:20, 91`). Its chain test (`:71-88`, assertions at
  `:85-87`) passes a random source id that is in no repository. Under S28-11 that source is "not visible", so the
  sweep would send `CreateMeetingCommand`, and the test's expectations (`CreateMeetingWasSent` false,
  `ScheduleFollowUpWasSent` true) would fail; its `RecordingMediator` answers only those two commands
  (`:230-264`). The slice seeds that source with the series organizer as its organizer, so the test keeps its
  meaning, and adds two unit rows:
  - **source visible** → `ScheduleFollowUpMeetingCommand` is sent with that source, and `CreateMeetingCommand` is
    not;
  - **source not visible** (another organizer, and no attendee row for the series organizer) →
    `CreateMeetingCommand` is sent with `FollowUpOfMeetingId` null and the series' own values,
    `ScheduleFollowUpMeetingCommand` is not sent, `MeetingsGenerated` is 1, `Failed` is 0, and
    `LastGeneratedMeetingId` is the new meeting.

  The plain-create test with `ChainAsFollowUp` false (`:90-102`) does not change: nothing is chained, so no source
  is checked.
- `RecordLinks/MeetingRelatedRecordResolver.cs` (S28-7).
- `wwwroot/assets/js/Meetings/Report/index.js` and its l10n; the Report resx set in 7 languages (the masked task
  title and the masked current-meeting title).
- The frontend reason-code bridge and its 7-language text for `MEETING_CREATE_CONFLICT`,
  `MEETING_CREATOR_CANNOT_VIEW` and `MEETING_FOLLOW_UP_CONFLICT` (`tests/meetings-reason-code-bridge.test.js` stays
  green).
- Tests under `services/Diten.Platform/tests/Diten.Platform.Application.Tests/Meetings/**`.
- **No file in `Features/Tasks/**` changes.** MOD-0024 is used only through `ITaskReadAccessPolicy`, which is already
  consumed by `TaskRelatedRecordResolver` and `LinkExistingTaskHandler` (§24.6).

**Acceptance criteria**
- [ ] S28-1 — These write handlers call `MeetingWriteAccess` **immediately after they load the meeting and before any
      other check** (review 02 F-14): before the 409 state checks (`CheckEditable`, for example
      `MeetingCommandHandlers.cs:237-241` and `:460-465`), before any 400 that reads the meeting's data (the attendee
      check at `MinutesCommandHandlers.cs:139-144`), and before any write or outward call (mail, task creation).
      Pipeline validators that read only the request are not affected. A caller who cannot view the meeting gets
      **that handler's own not-found response**, exactly as for an id that does not exist: the same status, reason
      code and message. For example, `ScheduleFollowUpMeeting` answers 404 `MEETING_FOLLOW_UP_NOT_FOUND` "This meeting
      could not be found." (`MeetingFollowUpCommandHandlers.cs:58-61`), the bridge answers 404 `MEETING_NOT_FOUND`
      "This meeting could not be found." (`MeetingTaskBridgeCommandHandlers.cs:137-141, 312-316`), and the others
      answer 404 `MEETING_NOT_FOUND` "The meeting does not exist.". No handler switches to a shared body, so no body
      tells "hidden" from "missing" (measured per handler in S28-8). The handler classes are (named by class, as the
      S28-2 scan reads them; review 03 F-22):
      - `UpdateMeetingHandler`, `CancelMeetingHandler`, `ReassignMeetingOrganizerHandler`;
      - `AddMeetingAttendeesHandler`, `RemoveMeetingAttendeeHandler`;
      - `AddAgendaItemHandler`, `UpdateAgendaItemHandler`, `DeleteAgendaItemHandler`, `ReorderAgendaHandler`;
      - `SaveMinutesDraftHandler`, `PublishMinutesHandler`, `CorrectPublishedMinutesHandler`;
      - `ScheduleFollowUpMeetingHandler` (on the source meeting);
      - `CreateTaskFromMeetingHandler`, `LinkExistingTaskHandler`;
      - later, S27's `SetMeetingAttendeeRoleHandler`.

      Covered by a special rule, not by the list above (each class still calls `MeetingWriteAccess` in its own body):
      - `CreateMeetingHandler`: its `FollowUpOfMeetingId` and its replay branch (S28-10);
      - `ScheduleFollowUpMeetingHandler`: also the meeting that `CreateMeetingCommand` returns to it, and the target
        of its own idempotency link (S28-10; review 06 F-35);
      - `CreateMeetingSeriesHandler`: the meeting it adopts, from S23 (S23-8, S28-11);
      - `GenerateDueMeetingSeriesHandler`: the chain source, checked with the acting identity of its system-origin
        marker (S28-4, S28-11).

      Not covered, each named by class with its reason. In S28 the S28-2 exception list is exactly the five classes
      marked "in scan scope" below; S19 adds two more, `UpdateMeetingCategoryHandler` and
      `DeleteMeetingCategoryHandler`, with their reason and test (S19-10; pre-review 2 F-49), so from S19 it is seven:
      - `RespondToInvitationHandler` (in scan scope, `MeetingId`) has a rule **narrower** than `CanView`: only a
        caller with their own attendee row may answer. The organizer has an Accepted row, and a `read-all`
        non-attendee has no invitation to answer, so `MeetingWriteAccess` would admit callers this handler must
        refuse anyway. It keeps its own check, but S28 moves the attendee-row lookup
        (`MeetingCommandHandlers.cs:623-628`) to **immediately after the load**, before the 409 state check
        (`:603-607`) and the 400 response check (`:616-620`). A caller without a row gets the handler's
        missing-meeting body (404 `MEETING_NOT_FOUND` "The meeting does not exist.", `:598`) instead of today's 404
        `MEETING_ATTENDEE_NOT_FOUND` "This meeting has no invitation for you.", so they never learn that the meeting
        exists, or that it is cancelled or completed. **Consequences (review 03 F-20):** the two existing tests that
        assert the old code, `MeetingInvitationTests.cs:119-120` and `MeetingTwoUserFlowMongoTests.cs:119-120`, are
        changed in this slice to expect 404 `MEETING_NOT_FOUND`; the Meetings page then shows `errorMeetingNotFound`
        instead of `errorAttendeeNotFound` for such a caller (`api.js:46, 57`); the Task Center does not read either
        code (measured by review 03), so its invitation action is not affected.
      - `UpdateMeetingSeriesHandler` and `DeleteMeetingSeriesHandler` (in scan scope, `Id`): the `Id` is a series
        id, and the rule acts on a series, not on a meeting record. The sweep's writes onto meetings go through
        `CreateMeetingCommand` and `ScheduleFollowUpMeetingCommand`, which apply `CanView` with the series
        organizer (S28-11). The rule S28 applies to `UpdateMeetingSeriesHandler` is stated in S28-11. From S15, both
        handlers (and the two series queries) also apply the series visibility rule of S15-13 to a series of a
        confidential subtype; that rule is not `MeetingWriteAccess`, so the classes stay on this list (pre-review 2
        F-46).
      - `UpdateMeetingTypeHandler` and `DeleteMeetingTypeHandler` (in scan scope, `Id`; `MeetingTypeCommands.cs:9,
        12`): the `Id` is a meeting type id. A type is tenant configuration under `types-manage` and has no
        organizer or attendees, so `CanView` has nothing to decide. `DeleteMeetingTypeHandler` only asks whether any
        meeting uses the type (`MeetingTypeCommandHandlers.cs:115`) and answers 409 without naming one. **From S15,
        `UpdateMeetingTypeHandler` does write meeting rows (review 06 F-34):** the type stamp sets
        `IsConfidential = true` and moves `Version` on every meeting of the type (S15-11). It stays on the exception
        list because the stamp only raises protection, reads and returns no meeting content, and must reach **every**
        meeting of the type: a per-meeting `CanView` would leave the meetings the administrator cannot see exposed,
        which is the opposite of the rule's purpose. The `types-manage` key remains its gate.
      - Outside the scan scope (no member with one of the S28-2 names), listed for the reader:
        `ScheduleReviewMeetingForTaskHandler` and `CreateMeetingTypeHandler`. `ScheduleReviewMeetingForTaskHandler`
        creates a meeting with the caller as organizer (`MeetingTaskBridgeCommandHandlers.cs:457-468`) through
        `CreateMeetingCommand`, so S28-10 applies inside that call: the up-front creator rule always passes (the
        caller is the requested organizer), and the replay branch returns the existing meeting only if the caller
        can view it **now**. The key holds the organizer of the create and is not recomputed when the organizer is
        reassigned (`MeetingCommandHandlers.cs:133-134`, `:407-408`), so a replay can land on a meeting the caller
        no longer organizes; that caller gets the fixed 409 unless they can still view it (sentence corrected in fix
        round 3, review 03 F-22). Its own access rule is the task write gate (`:404-428`).
- [ ] S28-2 — Source-scan guard, **class level** (review 02 F-14): one file can hold several handlers
      (`MeetingCommandHandlers.cs` holds seven handler classes and the static `MeetingEligibility`), so the scan works
      per handler class, each class that implements `IRequestHandler<TCommand, …>` under
      `Features/Meetings/Handlers/CommandHandlers/`, not per file. A class is in scope when its command, or the
      request model the command carries, has a member named `Id`, `MeetingId`, `SourceMeetingId`,
      `CreatedFromMeetingId` or `FollowUpOfMeetingId`. Each class in scope calls `MeetingWriteAccess` inside its own
      body, or is named by class on the reasoned exception list in S28-1 (in S28 exactly `RespondToInvitationHandler`,
      `UpdateMeetingSeriesHandler`, `DeleteMeetingSeriesHandler`, `UpdateMeetingTypeHandler` and
      `DeleteMeetingTypeHandler`; from S19 also `UpdateMeetingCategoryHandler` and `DeleteMeetingCategoryHandler`,
      S19-10). A new handler cannot skip the check unseen. **Why the scope keeps `Id` (pre-review 2 F-49):** narrowing
      it to meeting-id names would drop `UpdateMeetingHandler` and `CancelMeetingHandler`, whose commands carry the
      meeting id as `Id` (`MeetingCommands.cs:9, 12`), and a rule on the command's type name would let a future
      meeting command named differently slip out of scope. A wide scope with a reasoned list fails loudly instead.
      **How the scan works (review 03 F-22).** Text matching is not used, because one file holds several classes
      and a base list can span lines (`GenerateDueMeetingSeriesHandler.cs:27-28`). The guard:
      1. finds the handler classes and their command types by **reflection** on the Application assembly (every
         non-abstract type in the `…Features.Meetings.Handlers.CommandHandlers` namespace that implements
         `IRequestHandler<,>`), and decides scope from the command type's members and the members of every
         parameter type of its primary constructor (the carried request model);
      2. parses every `.cs` file in that folder with the **Roslyn syntax tree** (`CSharpSyntaxTree.ParseText`), takes
         the `ClassDeclarationSyntax` with the handler's name, and passes only if that class's own members contain an
         invocation whose target is a field, parameter or property of type `MeetingWriteAccess` (an identifier or
         member access, resolved by the declared type of that field or constructor parameter in the same class).
         A call in another class of the same file does not count;
      3. fails when a class in scope neither passes step 2 nor is on the exception list, and also when an exception
         list entry names a class that does not exist or is not in scope, so the list cannot go stale.
      This needs the test-only package `Microsoft.CodeAnalysis.CSharp` (Files). Sabotage (Tests): removing the call
      from `AddMeetingAttendeesHandler` only turns the guard red even though `UpdateMeetingHandler`, in the same file,
      still calls it.
- [ ] S28-3 — Follow-up: the source must be viewable (S28-1). **Binding rule, built in S15-10 once the field exists:**
      a confidential source passes its effective confidentiality to the follow-up, and its title is not copied.
- [ ] S28-4 — **No bypass** (review 02 F-13). The sweep has no user, so `GenerateDueMeetingSeriesHandler` creates an
      explicit system-origin marker that names an **acting identity**: the series organizer
      (`MeetingSeries.OrganizerUserId` at the time of the run). It passes the marker on its in-process
      `CreateMeetingCommand` and `ScheduleFollowUpMeetingCommand`, and `ScheduleFollowUpMeetingHandler` forwards the
      same marker unchanged to the `CreateMeetingCommand` it sends. The sweep also uses the marker for its own check
      of the chain source (S28-11). Under the marker, `MeetingWriteAccess` applies
      `CanView` with the acting identity as organizer or attendee only; `read-all` is not looked up for a job. The
      marker is a command parameter, never on an HTTP request model, and never inferred from an empty user id. A
      source-scan test asserts that exactly one file creates the marker (forwarding a received marker is not creating
      one).
- [ ] S28-5 — The existing permission keys still apply first. A caller without the key gets 403 from the attribute,
      as today, which says nothing about the meeting. `IsPlatformActor` keeps counting as `read-all` (unchanged; S15
      narrows it for confidential meetings, Q3).
- [ ] S28-6 — **BL-541, report and export.**
      - **Tasks.** For action-register rows whose task the caller may not read, decided in one batched
        `ITaskReadAccessPolicy.ReadableTaskIdsAsync` call: the title becomes `TaskLinks.InaccessibleTitleCode`;
        `AssigneeUserId` and `DueAt` become null; lifecycle and the overdue flag stay, so the tiles stay true.
      - **Current meeting (review 02 F-12).** An action row's current-meeting title is shown only when `CanView` passes
        for the reader on that meeting. This is decided with the same predicate and the meetings and attendees the
        report already loads (`MeetingReportQueryHandlers.cs:44-53`), and the extra batched read at `:122-133` goes
        through it too. Otherwise `CurrentMeetingTitle` becomes the placeholder code `MEETING_NOT_ACCESSIBLE` (a
        constant in `MeetingReportModels.cs`), and **`CurrentMeetingId` becomes null** in the response and in the
        export (review 03 F-21; the field becomes `Guid?`, `MeetingReportModels.cs:112`), by the same rule that
        empties a masked task's assignee and due date: the reader learns that some current meeting exists, never
        which one. The screen shows only the title today (`Report/index.js:124`) and renders no link from a null id.
        A placeholder is used rather than an empty string, because an empty cell would read as "no current meeting",
        which is false. The row itself belongs to a meeting the reader can view. The origin title already comes from
        the visible set and is unchanged.
      - **Export (review 02 F-15).** Export rows equal screen rows (BL-346 rule): the same rows and the same masked
        cells. The screen renders both codes in 7 languages from the Report resx. The export writes them as text
        through one new `Services/MeetingReportExportPlaceholders.cs`, which follows the
        `MeetingReportExportDisclaimer.cs:21-30` pattern: a 7-language map chosen by the export's `Locale`, with an
        English fallback, in one place. A raw code never reaches a CSV or JSON file.

      Tests: a `read-all` holder who cannot read the task sees the row masked on screen and in the export. A reader
      who cannot view an action's current meeting sees the placeholder, not its title, and a null `CurrentMeetingId`,
      in the response and in the export: the CSV `CurrentMeetingId` cell is empty and the JSON value is `null` (review
      03 F-21). A reader who can view it still gets the id (the existing `MeetingReportMongoTests.cs:227` stays green).
      The export in each of the 7 locales carries that locale's text for both placeholders and no raw code.
- [ ] S28-7 — **BL-541, the task side's related record.** `MeetingRelatedRecordResolver` gets the caller context and
      **drops** every meeting the caller cannot view (`CanView`), so neither title nor route is shown (owner answer
      Q24 = drop, "duzelt-2"). The test reads the Task Center projection as a task assignee who is not part of the
      linked meeting.
- [ ] S28-8 — The write matrix: {organizer, attendee, `read-all` non-participant, non-participant holding the write
      key, platform actor, other tenant} × every S28-1 handler. Expected answers: the allowed callers succeed as their
      keys allow; the non-participant without `read-all` gets that handler's 404, and the data is **unchanged**
      (asserted in the database: no attendee row added, no organizer change, no minutes version, no task, no mail
      dispatch); the other tenant gets 404. **Where the rows run (review 03 F-22):** every handler row runs over HTTP
      (TestHost) with real Mongo. The **series rows** run at **handler level with real Mongo**, in the shape of
      `MeetingSeriesSweepEndToEndMongoTests`, because the sweep has no HTTP endpoint: it runs from the job
      (`MeetingSeriesSweepJob.cs:81`) through `GenerateDueMeetingSeriesHandler`. **Existing tests that change (review
      03 F-20):** `MeetingInvitationTests.cs:119-120` and `MeetingTwoUserFlowMongoTests.cs:119-120` now expect 404
      `MEETING_NOT_FOUND` for a caller without an attendee row (S28-1); every hand-built construction of a guarded
      handler follows its new constructor, and the sweep unit test `GenerateDueMeetingSeriesHandlerTests.cs` changes
      and gains two rows as Files states (review 04 F-27). **Rows added in fix round 2 (review 02):**
      - every S28-1 handler on a **cancelled** and on a **completed** meeting: a non-viewer gets 404, never the 409
        state answer;
      - `SaveMinutesDraft` naming a non-attendee in `Attendance`: a non-viewer gets 404, never the 400 that reveals
        the attendee list;
      - **body equality**, for every handler: the body for an existing meeting the caller cannot view is
        byte-identical to that handler's body for an id that does not exist. Both requests carry the same correlation
        id, and the test pins and names any other per-request value in the envelope;
      - `RespondToInvitation`: a caller without an attendee row, on a cancelled meeting, gets the missing-meeting
        body, never 409;
      - **create replay** (S28-10): a non-viewer holding `create` sends the five key values of an existing meeting
        and gets 409 with the fixed body. The body is compared with the fixed bytes, so it carries no id, title,
        description, location, attendee, status or cancellation reason. No attendee row, agenda line, task, link or
        mail dispatch is written. The organizer sending the same gets 200 and the meeting;
      - **`FollowUpOfMeetingId`** (S28-10): a create that names a meeting the caller cannot view gets 404,
        byte-identical to an id that does not exist, and nothing is written.

      **Rows added or changed in fix round 3 (review 03):**
      - **creator rule** (S28-10, F-19), over HTTP, sent directly to the API (no screen sends this request; review
        04 F-25): a creator who names another organizer and is not among the attendees (no `read-all`) gets 400
        `MEETING_CREATOR_CANNOT_VIEW`, and no meeting, attendee row or mail dispatch exists. The same request with
        the creator added as an attendee gives 201, and its retry gives 200 with the same id (K11). A `read-all`
        creator who is not on the meeting gets 201. A create with `organizerUserId: null`, as the create form sends
        it (`form.js:174`), always passes. A source attendee who is not the organizer schedules a follow-up through
        the follow-up endpoint with no attendees and gets 201 (the rule is not applied there; the Q25 rows below
        check the scheduler's attendee row);
      - **follow-up collision** (S28-10, F-24), over HTTP, a caller who can view the source, a follow-up whose five
        values match an existing meeting:
        - the caller **cannot view** the existing meeting: 409 with the fixed `MEETING_CREATE_CONFLICT` body. On the
          existing meeting, no follow-up link, no carried agenda line and no agenda link is written, and the source's
          links are unchanged;
        - the caller **can view** it and its `FollowUpOfMeetingId` is **not** the source: 409
          `MEETING_FOLLOW_UP_CONFLICT`, whose `data` carries only the existing meeting's id. Nothing is written;
        - the caller **can view** it, its `FollowUpOfMeetingId` **is** the source and no follow-up link exists yet
          (a first call cut off after the meeting insert; the test injects the fault after `CreateMeetingCommand`):
          the retry answers 200 with that id, carries each open line once and then writes the follow-up link once. A
          second retry writes nothing more and answers 200 with the same id and count;
        - **carry cut off in the middle** (review 09 F-56; handler level, real Mongo): the source has three open
          actions; an `IAgendaItemRepository` wrapper throws on the second carried-line insert of the first call,
          so the first call fails after the meeting and one carried line exist, with **no** follow-up link (the link
          is written last). The retry with the same idempotency key finds no link, reaches the completion through the
          create replay, skips the line already carried (the skip condition is reached: one task already has its
          line), writes the other two and then the link, and answers 200 with the meeting id and count 3; each task
          has exactly one carried line. A third call is answered by the link (200, count 3) and writes nothing;
        - **two completions at once** (review 09 F-56; handler level, real Mongo): the same cut-off first call; two
          retries are held by a barrier in the wrapper until both have read the existing carried lines, then
          released. Exactly one of them meets the unique index and answers 409 `MEETING_CONCURRENCY_CONFLICT`,
          writing no link, and the other answers 200 with count 3 and writes the link (pre-review 3 F-64): both read
          the same source rows and order them the same way (agenda lines by `SortOrder`, then produced tasks by
          `CreatedAt`, `MeetingFollowUpCommandHandlers.cs:177-204`; the test seeds distinct `SortOrder` values), so
          both try the same first missing task, the loser stops at that insert, and the winner meets no line of the
          loser's. No task has two carried lines; a further retry answers 200 with count 3 from the link;
      - **series** (S28-11, F-18), handler level with real Mongo:
        - **attack:** a `series-manage` holder who cannot view the series' last generated meeting rewrites the series
          organizer to themself and runs the sweep. The occurrence is created as a plain **unchained** meeting: its
          `FollowUpOfMeetingId` is null, there is no follow-up link from the source, no agenda line with
          `CarriedFromMeetingId` = the source and no agenda link to any task of the source. The source's agenda and
          links are unchanged. `LastGeneratedMeetingId` is the new meeting, and one `meetings.series.chain_broken`
          warning is logged (asserted through a test logger);
        - **legitimate hand-over:** the series organizer is changed to a colleague who is neither organizer nor
          attendee of the last generated meeting. The first sweep creates an unchained meeting and logs the warning;
          the sweep for the next occurrence chains from that new meeting (`FollowUpOfMeetingId` = it, follow-up link
          written). Both occurrences count `generated`, none `failed`;
        - **true organizer:** the same sweep with the organizer of the last meeting chains as today;
        - **collision** (behaviour change, F-24): a manually created meeting has the occurrence's five values and
          `FollowUpOfMeetingId` null. The occurrence counts `failed`, nothing is written onto the manual meeting, the
          pointer stays, and the sweep for the next occurrence chains from the same source again.

      **Rows added in fix round 4 (review 04 and Q25):**
      - **completion on a cancelled or completed meeting** (S28-10, F-26), over HTTP. The setup is the completion
        row above, but the existing follow-up of the source is cancelled (and, in a second row, completed) before
        the retry. The answer is 409 `MEETING_CANCELLED` (in the second row, 409 `MEETING_COMPLETED`). No follow-up
        link, no carried agenda line and no agenda link is written onto that meeting, and the source's links are
        unchanged;
      - **scheduler as attendee** (S28-10, Q25), over HTTP with real Mongo:
        - a source attendee who is not the organizer schedules a follow-up through the follow-up endpoint with no
          attendees: 201. The new meeting has exactly two attendee rows, the source organizer's and the
          scheduler's, both `Accepted`. The scheduler's `GET /{id}` of it answers 200. No invite dispatch is
          addressed to the scheduler, and the scheduler gets **no Task Center invite item** for it (the
          `MeetingWorkItemProviderTests.cs` shape: the provider returns nothing for that meeting);
        - the source organizer schedules the same: one attendee row (the organizer's), as today;
        - a `read-all` holder who is **not a party** of the source (neither its organizer nor an attendee) schedules
          a follow-up: 201, and **no** row is added for them; the new meeting has only the source organizer's row;
        - a request that already names the scheduler in `attendeeUserIds`: exactly one scheduler row, `Accepted`;
        - a retry with the same idempotency key: 200 with the same id from the follow-up's own link (`:68-77`), and
          no second scheduler row;
      - **scheduler under the marker** (S28-10, Q25), handler level with a recording mediator: a
        `ScheduleFollowUpMeetingCommand` sent with the system-origin marker forwards exactly the request's
        `AttendeeUserIds`, with no caller id and no empty id, and no `PreAcceptedUserId`. The series "true
        organizer" row above also asserts that the chained occurrence has no attendee row beyond the organizer and
        the series attendees;
      - **pre-accepted only for that user** (S28-10, Q25), handler level: a `CreateMeetingCommand` with
        `PreAcceptedUserId` = U and attendees U and V writes U `Accepted` and V `Pending`; with `PreAcceptedUserId`
        null, every non-organizer row is `Pending`, as today.

      **Rows added in fix round 5 (reviews 05 and 06):**
      - **non-party creator rule on the follow-up path** (S28-10, review 05 F-29), handler level with a recording
        mediator: a scheduler who is not a party of the source (passed through `read-all`) makes the handler send
        `CreateMeetingCommand` with `RequireCreatorCanView: true`; a party (the source organizer, and a source
        attendee) makes it send `false`; under the system-origin marker it sends `false`. The HTTP refusal for a
        confidential subtype runs in S15 (S15-10), because S28 has no confidential type yet;
      - **idempotency-link target** (S28-10, review 06 F-35), over HTTP: a source attendee schedules a follow-up
        (201; added `Accepted`, Q25), and the new meeting's organizer then removes them from it. They stay an attendee
        of the source, so the source check passes. Their retry with the same idempotency key gets 409 with the fixed
        `MEETING_CREATE_CONFLICT` bytes, with no meeting id and no carried line count, and nothing is written. The same
        retry while they are still an attendee of the target answers 200 with the id and count, as today;
      - **party rule, organizer branch** (S28-10, review 05 F-32 a), over HTTP: the source's organizer has no
        attendee row on it (the test removes that row in the database: before S27-8 a reassigned organizer can have
        none) and schedules a follow-up that names another organizer. The new meeting has the named organizer's row
        and an `Accepted` row for the scheduler;
      - **non-party who lists themself** (S28-10, review 05 F-32 b), over HTTP: a `read-all` holder who is not a party
        of the source schedules a follow-up whose `attendeeUserIds` names themself. Their row is written `Pending`
        (no `PreAcceptedUserId`), and they get a Task Center invitation item for it. **Accepted as stated:** it is the
        answer a creator who lists themself on `POST /` gets today, no screen sends this request (the dialog sends no
        attendees, `follow-up-dialog.js:91-93`; before S34, see §24.37), and making it `Accepted` would widen the Q25 rule beyond a party of
        the source;
      - **"link exists" answers 200 whatever the lifecycle** (S28-10, review 05 F-32 c), over HTTP: a follow-up of the
        source whose follow-up link was written by another call is cancelled (in a second row, completed); a request
        with another idempotency key and the same five values lands on it through the create replay and answers 200
        with its id and count, and nothing is written;
      - **a cancelled meeting that is not a follow-up of the source** (review 05 F-32 c), over HTTP: the replay lands
        on a viewable cancelled meeting whose `FollowUpOfMeetingId` is null; the answer is 409
        `MEETING_FOLLOW_UP_CONFLICT` with only its id, never `MEETING_CANCELLED`;
      - **party outside the eligibility filter** (S28-10, review 05 F-32 d), over HTTP with the eligibility query
        answering without the scheduler: a source attendee schedules a follow-up; 201, the follow-up exists with its
        link and carried lines, and no attendee row is written for the scheduler.
- [ ] S28-9 — The work list rows A3 and Dalga 1.1 (BL-541) are closed **for the meetings side**. Updating the BL-541
      backlog row is the CT's record step and is not part of this pack.
- [ ] S28-10 — **Meetings reached through the create path (review 02 F-11; F-14 item 4; review 03 F-19, F-24).**
      - **Creator rule (review 03 F-19).** After the organizer eligibility check and the `FollowUpOfMeetingId` check,
        and **before** `FindOrCreateAsync`, `CreateMeetingHandler` applies the `CanView` predicate to the meeting
        **about to be created**, with the creator as caller: the requested organizer, the requested attendees that
        pass the eligibility filter (`MeetingCommandHandlers.cs:178-181`), the creator's `read-all` (a platform actor
        counts, S28-5), and from S15 the chosen subtype's confidential flag. A creator who would not be able to view
        it is refused with **400 `MEETING_CREATOR_CANNOT_VIEW`** and a localized message ("You would not be able to
        see this meeting, so it was not created. Name yourself as organizer or attendee." in S28; from S15, which adds
        confidential types, it ends "…, or choose a type that is not confidential.", S15-10, pre-review 1 F-45), and
        nothing is written. This replaces S26-10's own code.
        - **Where it applies.** Every `CreateMeetingCommand` sent for a user: the create endpoint (with or without
          Repeat or preparation lines) and `ScheduleReviewMeetingForTaskHandler` (where it always passes, because
          the caller is the requested organizer). Under the system-origin marker the acting identity is the series
          organizer, who is the requested organizer, so the sweep always passes. On the `CreateMeetingCommand` that
          `ScheduleFollowUpMeetingHandler` sends, the handler sets the optional trailing parameter
          `RequireCreatorCanView` (default `true`) itself: **`false`** when the caller is a **party** of the source
          (its organizer or a user with an attendee row on it) and under the system-origin marker, and **`true`**
          when the caller is not a party (they passed the source check only through `read-all`; review 05 F-29). The
          follow-up dialog sends no attendees (`follow-up-dialog.js:91-93`; before S34, see §24.37). A party is instead added as an
          `Accepted` attendee (owner answer Q25, the "Scheduler as attendee" bullet below), so they can open the new
          meeting when eligible, and the rule stays off for them so that no follow-up that works today is refused.
          For a non-party the rule passes through `read-all` whenever the new meeting is not confidential, so
          nothing changes for them today; from S15, when the request names a confidential subtype, `read-all` does
          not count, and the request is refused with 400 `MEETING_CREATOR_CANNOT_VIEW` before anything is written
          unless the caller names themself as organizer or attendee (S15-10). Without this, such a caller would get a
          confidential meeting written that they cannot open, a dialog that sends them to its page
          (`follow-up-dialog.js:106`), and a fixed 409 on retry: the case Q25 closes for a party. That path's retries
          are answered by its own idempotency link (`MeetingFollowUpCommandHandlers.cs:68-77`) before
          `CreateMeetingCommand` is reached. A source-scan test asserts that exactly one file,
          `MeetingFollowUpCommandHandlers.cs`, passes `RequireCreatorCanView` at all.
        - **Why this choice, rather than accepting the 409.** The rule is **defensive** (review 04 F-25). No screen
          can trigger it today, and from S15 the follow-up dialog does not offer a confidential subtype to a
          scheduler who is not a party of the source (S15-10, pre-review 1 F-45), so the only screen path left is a
          type made confidential while that dialog was open, which gets the S15 text above. The create form always
          sends `organizerUserId: null` (`form.js:174`;
          `Views/Meetings/_Form.cshtml` has no organizer field), so the organizer is the caller
          (`MeetingCommandHandlers.cs:115`), and the Task Center's review meeting also names the caller as organizer
          (`MeetingTaskBridgeCommandHandlers.cs:457-468`). No R1 slice adds an organizer field to the form. Only a
          direct API caller who names another organizer and is not among the attendees reaches the rule. Without
          it, that caller would get 201 with the whole meeting, and their own retry would then get 409 for a meeting
          their own call wrote. With it, the refusal comes before anything is written, and a creator's retry reaches
          the replay branch only for a meeting they could view, so it answers 200 unless the meeting's people
          changed between the calls (then 409 is right). The rule only adds a refusal (R1-D12). The reason-code
          bridge carries its text in 7 languages, because the bridge guard requires every `MeetingReasonCodes`
          value (`tests/meetings-reason-code-bridge.test.js`); no form shows a hint for it (S26-10). **Behaviour
          change, stated:** a **direct API caller** who names another organizer, is not an attendee and has no
          `read-all` can no longer create that meeting; they add themselves as an attendee. The create form, the
          Task Center and the follow-up dialog are not affected.
      - **Replay branch.** When `FindOrCreateAsync` returns an existing meeting (`isNew = false`,
        `MeetingCommandHandlers.cs:151-152`), `CreateMeetingHandler` applies `MeetingWriteAccess` to that meeting
        before it reads its attendees or builds any response. A caller who passes gets the meeting with **200** (a
        replay is not a creation), and a new row still answers **201**. Any other caller gets **409
        `MEETING_CREATE_CONFLICT`** with one fixed message ("A meeting with these details could not be created.") and
        nothing else: no id and no field. Nothing is written on that branch (no attendee row, agenda line,
        preparation line, series or mail). (From S25 the replay is resolved before the command runs, so that its
        audit record names the real meeting, and from S15 the insert runs in a Platform transaction; S25-7 and
        S15-11, review 09 F-55 and F-54. The rules of this bullet apply unchanged to the meeting so resolved.) *(R3, S43
        [K10], once in force: this bullet holds only for a **valid** record; a stale one gives everyone a new meeting,
        201. The second approver answered yes on 29 December (§24.46.2); until R4 is approved and its slice is merged the sentence before this note stays in force.)*
      - **Why 409 with a fixed body.** A refusal cannot hide that some meeting matches the five values: the caller
        chose all five, and any answer other than 201 tells them so. The fixed body makes sure it tells them nothing
        more, and it is the same body whether the existing meeting is confidential or not, and cancelled or not *(R3, S43
        [K10], once in force: a cancelled record no longer gives 409, except when all 21 keys are stale; the
        confidentiality sentence stays)*. A
        404 was rejected: a create request names no existing resource, so 404 would be a new and confusing meaning
        for this endpoint. A 409 is the answer the module already gives for "conflicts with existing data" (for example
        `MEETING_TYPE_NAME_DUPLICATE`). Putting the caller into the key was rejected too. It would change K11 for two
        people who submit the same meeting (one meeting today, two afterwards), and it would change how every future
        key is computed. That is more than an access-check slice (R1-D12) should change.
      - The create form reads `ok`, `reasonCode` and, on success, `data.id` from the create call (`form.js:179-194`;
        `form.js:103` is the edit page's load call, not the create call). `data.id` is present on 200 as on 201, so
        200 versus 201 changes nothing on screen. No existing test asserts 201 on a retry: the 201 assertions are on
        first calls (`MeetingInvitationTests.cs:308`, `MeetingTwoUserFlowMongoTests.cs:459`) and stay. The retry
        test is new (S28-8, creator rule row). *(Sentences corrected in fix round 3, review 03 F-20 and F-22.)*
      - **Follow-up (review 03 F-24).** `ScheduleFollowUpMeetingHandler` takes a meeting that `CreateMeetingCommand`
        has **newly written** (201) as today. For anything else it decides **before** it writes the follow-up link
        or any carried line:
        - a **409** from `CreateMeetingCommand` (the caller cannot view the existing meeting) is passed on as the same
          fixed `MEETING_CREATE_CONFLICT` body, and nothing is written;
        - a **200** replay (which `CreateMeetingCommand` returns only to a caller who can view the existing meeting):
          - its `FollowUpOfMeetingId` is the source, no follow-up link from the source to it exists yet, and it is
            **Scheduled** → **completion**: the handler carries the source's open lines with the same method as a new
            follow-up, skipping every task that already has a line with `CarriedFromMeetingId` = the source on that
            meeting, and **then** writes the follow-up link with this call's idempotency key (link last, review 09
            F-56; see "Carry first, link last" below). It answers 200 with the meeting id and the number of lines
            carried from the source on that meeting;
          - its `FollowUpOfMeetingId` is the source, no follow-up link exists yet, and it is **Cancelled** or
            **Completed** (review 04 F-26) → the existing lifecycle conflict that every agenda write gives on such a
            meeting (`UpdateMeetingHandler.CheckEditable`, `MeetingCommandHandlers.cs:285-292`, used by the agenda
            handlers at `AgendaItemCommandHandlers.cs:38, 83, 126, 162`): 409 `MEETING_CANCELLED` or 409
            `MEETING_COMPLETED`. No follow-up link and no carried line is written. The replay itself does not look
            at the lifecycle (`FindByIdempotencyKeyAsync` and `FindOrCreateAsync`, `MeetingRepositories.cs:150-165`),
            so this check is the completion's own, made before its first write;
          - its `FollowUpOfMeetingId` is the source and the follow-up link already exists (written by another call)
            → 200 with the same id and count, and nothing is written, whatever the meeting's lifecycle;
          - its `FollowUpOfMeetingId` is not the source (null, or another meeting) → **409
            `MEETING_FOLLOW_UP_CONFLICT`** ("A meeting with these details already exists and is not a follow-up of
            this meeting."), whose `data` carries only that meeting's id. Nothing is written.
        - **Why this is safe.** The completion and the informative 409 are given only to a caller who can view both
          the source (checked at the load) and the existing meeting (checked by the replay branch), so neither
          reveals anything that caller cannot already open. `FollowUpOfMeetingId` is set only at create
          (`MeetingFollowUpCommandHandlers.cs:102-108`), so a meeting whose value is the source already declares
          itself that source's follow-up, and carrying writes no task title (a carried line holds a code,
          `:223-229`). The fixed body stays only for a caller who cannot view the existing meeting.
          The completion also writes only onto a **scheduled** meeting, the same lifecycle rule the agenda handlers
          apply, so it never writes a line that agenda editing would refuse (review 04 F-26).
        - The cycle check (`MeetingFollowUpCommandHandlers.cs:109-113`) stays as defence in depth. A first follow-up
          call cut off after the meeting was written and before its link is now completed by a retry from a caller who
          can view that meeting, while the meeting is scheduled. A retry by a scheduler who cannot view it still gets
          the fixed 409. Since Q25, a scheduler who is a party of the source is an attendee of the meeting their
          first call wrote, and a non-party scheduler can view it through `read-all` (a confidential one is refused
          before it is written, review 05 F-29), so this happens only when that
          call was cut off between the meeting insert and the scheduler's attendee row, or when the scheduler is
          outside the eligibility filter (the creator rule is not applied on this path). The
          meeting then stays a normal meeting that shows its source through `FollowUpOfMeetingId`, and anyone who can
          view both meetings completes it by scheduling the same follow-up again while it is scheduled. A retry that
          comes after the link was written is still answered by the follow-up's own idempotency link (`:68-77`), and
          since the link is written last, a written link means the carry is complete. Two truly simultaneous
          completions no longer duplicate lines: the unique index refuses the second line for a task, and the call
          whose insert is refused answers 409 and writes no link (review 09 F-56). From S25 on, S25-8's re-sequencing
          runs between the carry and the link (carry, re-sequence, link last), on a new follow-up and on a completion
          alike, so a written link also means the agenda is in order (pre-review 3 F-59).
        - **Carry first, link last (review 09 F-56).** Measured: today the handler writes its follow-up link
          (`MeetingFollowUpCommandHandlers.cs:115-120`) **before** it carries (`:122`), and a call that finds the link
          returns early (`:68-77`) without reaching the carry loop (`:230-248`). A carry cut off after the link was
          written therefore stayed incomplete for good, and a line-level skip inside the loop could not be reached
          by a second retry, so its sabotage could not break a test. Agenda lines have no unique key
          (`PlatformSchemaManifest.Meetings.cs:109-121`); the agenda link per task is already unique and
          find-or-create (`ux_meeting_record_links_tenant_source_target_type`, `:46-59`; `RecordLinkService.AddLinkAsync`).
          **Chosen recovery: the link is the completion marker.**
          1. On a new follow-up (201) and on a completion (200), the handler carries first and writes the follow-up
             link **last**. A call cut off anywhere before the link leaves no link, so its retry reaches the
             completion through the create replay (the meeting's `FollowUpOfMeetingId` is the source) and finishes
             the carry; a call that finds the link knows the carry is complete, and the early return stays as it is
             (it never re-runs the carry: re-running it on every replay would also carry tasks opened after the first
             call, so a replay would change the agenda).
          2. The carry is idempotent per task: before it writes, it reads the lines of the target with
             `CarriedFromMeetingId` = the source and skips every task whose agenda link already has such a line (the
             line-level skip, now reachable).
          3. Storage guarantee: the partial unique index `ux_meeting_agenda_items_tenant_meeting_carried_link` on
             `(TenantId, MeetingId, RecordLinkId)`, filter `{ CarriedFromMeetingId: { $type: "binData" }, IsDeleted:
             false }` (§24.4). A duplicate-key error on a carried line is answered 409 `MEETING_CONCURRENCY_CONFLICT`,
             and the link is not written, so a later retry completes the carry. **Before the index is added**, the
             slice runs a read-only count of duplicate groups of carried lines in every environment it deploys to; a
             count above zero stops the slice and is reported to the CT (no automatic clean-up; a repair is a separate
             owner decision). The unique index on links already keeps one agenda link per task and meeting, so the
             index key is the task.

          **Not covered, stated:** a follow-up written before S28, whose carry was cut off after its link, stays
          incomplete; the early return does not repair it (the reason in step 1), and its missing lines can be added
          from the detail page as today. The one-transaction alternative (link and lines in one Platform transaction)
          was not chosen: it needs session overloads of the link service and the agenda repository, and the
          link-last order gives the same guarantee with the unique index.
        - **Behaviour change, stated (sweep).** Today the sweep chains onto any existing meeting with the same five
          values, a manually created one included, and writes the link and the carried lines onto it. From S28 on,
          it chains onto such a meeting only when that meeting's `FollowUpOfMeetingId` is the source. Otherwise the
          occurrence counts `failed` (409 `MEETING_FOLLOW_UP_CONFLICT`), the pointer stays, and the next occurrence
          chains from the same source again: one occurrence is missed, and the series does not stop.
          The same holds for a colliding follow-up of the source that is cancelled or completed and has no link:
          its lifecycle 409 counts `failed` (review 04 F-26).
      - **Scheduler as attendee (owner answer Q25, "devam-katilimci", 2026-10-29; binding once R1 is approved).**
        When an attendee who is not the organizer schedules a follow-up, the scheduler is added automatically as an
        attendee of the new meeting. `ScheduleFollowUpMeetingHandler` builds the `AttendeeUserIds` of the
        `CreateMeetingRequest` it sends (`MeetingFollowUpCommandHandlers.cs:81-90`) as the request's own list plus
        the caller, when both of these hold:
        - the caller is a **party of the source**: its organizer, or a user with an attendee row on it (any
          response). The attendee ids come from the same load `MeetingWriteAccess` makes for the source check
          (S28-1). A caller who passed the source check only through `read-all` (a `read-all` holder or a platform
          operator) is **not** added: they can open a non-confidential new meeting through `read-all`, and a
          confidential one is refused before anything is written unless they name themself as organizer or
          attendee (the non-party creator rule above; review 05 F-29, which corrects the earlier "anyway"). An extra row
          would inflate the report's invited count (`MeetingReportQueryHandlers.cs:73-77`) and, from S16, add a row
          that mandatory attendance requires to be marked;
        - the caller is not the new meeting's organizer (`request.OrganizerUserId ?? source.OrganizerUserId`,
          `:87`).

        Further rules:
        - **`Accepted`, not `Pending`.** The handler also passes the caller as `PreAcceptedUserId`, an optional
          trailing **command** parameter on `CreateMeetingCommand` (default null; never on `CreateMeetingRequest`
          or any HTTP request model, like the S28-4 marker). `CreateMeetingHandler` writes the row of that one user
          with `InvitationResponse.Accepted`, and every other non-organizer row as today (`Pending`). The reason is
          the same one that makes the organizer's own row `Accepted` (`MeetingCommandHandlers.cs:157-167`). A
          `Pending` row would put an accept/decline card for their own follow-up on the scheduler's Task Center
          (`MeetingWorkItemProvider.cs:61, 78-82, 123-127, 161`), show it as pending in their work calendar
          (`GetMyWorkCalendarHandler.cs:132, 138`), and leave it out of their time planning, which counts only
          `Accepted` rows (`MeetingGatewayAdapter.cs:27-28`). The owner said "added as attendee" without a response
          status; `Accepted` is the CT's default (Q25 row in §24.25). A source-scan test asserts that exactly one
          file, `MeetingFollowUpCommandHandlers.cs`, sets `PreAcceptedUserId`.
          **The body cannot set it (review 05 F-31).** Today this holds by construction: the controller builds the
          command from the request model (`MeetingsController.cs:42` for `POST /`, `:201` for the follow-up), and a
          trailing command parameter is not bound from the body. Because the field makes a user `Accepted` without
          their answer (no invitation card, counted in time planning), three guards keep it so:
          1. **HTTP test**, both endpoints: `POST /` and `POST /{id}/follow-up` with an extra body field
             `preAcceptedUserId` naming an invited user V (a second request spells it `PreAcceptedUserId`). V's row is
             `Pending`, and V gets a Task Center invitation item. On the follow-up, only the scheduler's own row
             (when Q25 adds it) is `Accepted`.
          2. **Reflection test**: no public property or constructor parameter named `PreAcceptedUserId`, compared
             case-insensitively as ASP.NET Core binds, exists on any type in `Features.Meetings` whose name ends with
             `Request` (the HTTP request models, `MeetingModels.cs`). S25 adds the name `NewMeetingId` to the same
             test, when it puts that command-generated id on `CreateMeetingCommand` and
             `ScheduleFollowUpMeetingCommand` (S25-7, pre-review 1 F-42). S15 adds the name `MeetingWriteToken`,
             checked on every type whose name ends with `Request` **or** `Dto` (pre-review 3 F-62); sabotage: add it
             to `MeetingTypeDto` (`MeetingModels.cs:308`), then the test is red.
          3. **What the source scan counts** (Roslyn syntax tree, the S28-2 package, over every `.cs` file under
             `services/Diten.Platform/src/`): a file counts when it contains (a) an argument named
             `PreAcceptedUserId:`, (b) an assignment to a member named `PreAcceptedUserId` in an object initializer or
             a `with` expression, or (c) an explicit `new CreateMeetingCommand(…)` with more than two positional
             arguments, so the trailing optional parameters can be passed only by name. Exactly one file may count.
             Measured today: the four constructions in `src` are explicit and positional with two arguments
             (`MeetingsController.cs:42`, `GenerateDueMeetingSeriesHandler.cs:160`,
             `MeetingFollowUpCommandHandlers.cs:92`, `MeetingTaskBridgeCommandHandlers.cs:468`), and there is no
             target-typed `new(…)` of the command; a target-typed construction is not found by a syntax scan, so the
             slice keeps the explicit form. The `RequireCreatorCanView` scan counts the same three forms.

          Sabotage: add `PreAcceptedUserId` to `CreateMeetingRequest` and pass it through to the command in
          `CreateMeetingHandler`'s caller, then the HTTP test (V is `Accepted`) and the reflection test are red.
        - **User calls only.** Under the system-origin marker (the series sweep), nothing is added and no
          `PreAcceptedUserId` is set: the acting identity is the series organizer, who is already the organizer,
          and an empty user id is never put on the list.
        - **`CreateMeetingHandler`'s other rules apply unchanged**, because the id only joins the request's list.
          It is written only for a new meeting (`isNew`, `MeetingCommandHandlers.cs:155`), only once (`Distinct()`
          and the organizer skip, `:171-176`), and only if it passes the eligibility filter (`:178-181`). A
          scheduler outside the filter is skipped like any attendee today (K12), and the follow-up is still created.
        - **No mail and no `.ics` line for the scheduler** (accepted behaviour). The mailer leaves out the acting
          user before it resolves recipients (`MeetingInviteMailer.cs:131-134`) and builds the `.ics` from those
          resolved recipients only (`:166`; ATTENDEE lines at `MeetingIcsBuilder.cs:77`), so the scheduler gets
          neither an invite e-mail nor an ATTENDEE line in the `.ics` others receive. The source organizer still
          gets the organizer's "added to your calendar" mail, as today.
        - **Replays write no attendee row.** The follow-up's own idempotency link (`:68-77`), the "link already
          exists" answer and the completion write no attendee row: the row belongs to the first call, which wrote
          the meeting.
        - **`RequireCreatorCanView: false` stays for a party** of the source. With the scheduler on the list, the
          creator rule would pass for every eligible scheduler anyway. It stays off so that a party outside the
          filter is not refused where the follow-up works today. For a non-party it is `true` (review 05 F-29, the
          "Where it applies" bullet above), and the S28-10 source-scan guard still names this one file.
        - **Confidential source (S15-10).** The follow-up inherits confidentiality, and the scheduler stays on it.
          This gives nobody new access: only a party of the source is added, so the scheduler already took part in
          the meeting the follow-up continues.
        - **Why.** Today the dialog sends the scheduler to the new meeting's page (`follow-up-dialog.js:106`), which
          they cannot open when they are only an attendee of the source and hold no `read-all` (measured above). The
          owner chose to add them (Q25 (a)) rather than leave the path as it is or refuse it. **Audit:** the
          `Accepted` attendee row is written by `CreateMeetingCommand`, which writes attendee rows today for any
          attendee a follow-up request names, and an `Accepted` row for the organizer. Neither
          `ScheduleFollowUpMeetingCommand` nor `CreateMeetingCommand` moves in S28 (R1-D12, stated deferral). S25's
          events record `SchedulerAddedAsAttendee` and `PreAcceptedUserId` (§25), and S25-7 tests them.
      - **The follow-up's own idempotency link checks its target (review 06 F-35).** Today, when the link exists,
        the handler reads the target's agenda and returns its id and carried line count without loading the target
        (`MeetingFollowUpCommandHandlers.cs:68-77`). From S28 it first loads the link's target through
        `MeetingWriteAccess` with the caller (the same helper and acting identity as the source check). A caller who
        can view it gets 200 with the id and count, as today, whatever its lifecycle. A caller who cannot, including a
        target that no longer exists, gets the fixed **409 `MEETING_CREATE_CONFLICT`** body (no id, no field), and
        nothing is read from the target's agenda or written. **Why this body and not a 404:** it is the answer the
        follow-up path already gives when its create replay lands on a meeting the caller cannot view (the
        "Follow-up (review 03 F-24)" bullet above), so a caller cannot tell which replay mechanism caught the request, and a 404 on
        `POST /{id}/follow-up` would say "this meeting could not be found" about a source the caller is looking at.
        Neither answer names the target.
      - **`FollowUpOfMeetingId`.** `CreateMeetingHandler` loads that meeting and applies `MeetingWriteAccess` right
        after the load. A caller who cannot view it gets the handler's own not-found body for it (404
        `MEETING_FOLLOW_UP_NOT_FOUND`, "The meeting this follows up on does not exist.", `:128-129`), and nothing is
        written.
- [ ] S28-11 — **Series (review 02 F-13; review 03 F-18).**
      - **Binding rule: the unchained fallback (review 03 F-18).** Before it chains, the sweep loads the chain
        source (`LastGeneratedMeetingId`) through `MeetingWriteAccess` under its system-origin marker, so `CanView`
        is applied with the series organizer as organizer or attendee only (S28-4). Series attendees never count for
        this check.
        - The source is visible → the chained follow-up runs as today, under S28-10's follow-up rules.
        - The source is **not** visible (the organizer is neither its organizer nor an attendee; the helper gives the
          same answer for a source that no longer exists) → the sweep still creates the occurrence, as a plain,
          **unchained** meeting: it sends the same `CreateMeetingCommand` it sends for a first instance
          (`GenerateDueMeetingSeriesHandler.cs:149-161`), with `FollowUpOfMeetingId` null. There is no follow-up
          link, no carried agenda line and no agenda link to a task of the source; nothing is read from the source
          beyond the visibility answer, and nothing is written onto it. On success `LastGeneratedMeetingId` moves to
          the new meeting, so the next occurrence chains from it, and the occurrence counts `generated`. The sweep
          logs one warning per such occurrence, `meetings.series.chain_broken SeriesId={SeriesId}
          ProcessInstanceId={ProcessInstanceId} PreviousMeetingId={PreviousMeetingId} MeetingId={MeetingId}
          CorrelationId={CorrelationId}` (no title), so an operator can see that a chain was broken.
        - If that plain create fails (for example S28-10's 409 for a colliding meeting the organizer cannot view),
          the occurrence counts `failed` on the existing path (`GenerateDueMeetingSeriesHandler.cs:93-103`), the
          pointer stays, and the next occurrence, with a different start, tries again. **No visibility rule stops
          the series for good** (narrowed in fix round 4, review 04 F-28 c). One case outside visibility still does,
          as today: when the series organizer is no longer an active tenant user, `CreateMeetingHandler` refuses
          every occurrence with 400 `MEETING_ORGANIZER_INVALID` (`MeetingCommandHandlers.cs:116-121`), on the
          chained and the unchained path alike. **Recovery:** a `series-manage` holder (from S15, for a series of a
          confidential subtype, one who is a party of it; S15-13) changes the series organizer
          through `UpdateMeetingSeries` (`MeetingSeriesCommandHandlers.cs:175`) to an **active tenant user**.
          `UpdateMeetingSeriesHandler` does not check eligibility (it refuses only an empty id,
          `MeetingSeriesCommandHandlers.cs:38-40`), so a recovery to another inactive user keeps failing. The next
          occurrence is then created, unchained if the new organizer cannot view the last generated meeting. S28 adds
          no automatic recovery.
        - **Why.** A failed occurrence never moves the pointer (`:93-103`, `:107`), and every later occurrence
          chains from it (`:147`), so refusing the source would stop the series for good after a legitimate
          organizer hand-over, with no manual way out (measured above). The fallback leaks nothing: the new meeting
          takes nothing from the source. An attacker who rewrites the series organizer only gets a new meeting they
          organize, which the `series-manage` key already let them shape (see below). **Stated consequence:** a
          series whose last meeting was deleted also continues, unchained; today it fails at every occurrence.
      - **`UpdateMeetingSeriesHandler`** (`MeetingSeriesCommandHandlers.cs:167-181`) keeps its rule: any
        `series-manage` holder may edit a series, including its organizer and attendees. `series-manage` stays an
        administrative key (R1-D11 adds no key), and S28 adds no check to this handler. (From S15, a series of a
        confidential subtype only by its organizer or attendees, S15-13; pre-review 2 F-46.) The rule S28 applies instead
        is that **nothing a series edit writes is trusted for access to a meeting.** The sweep checks the stored
        organizer against the meeting itself at run time, and the stored attendee list is never a reason to admit
        anyone. A rewritten organizer or attendee list therefore reaches no meeting the new organizer could not
        already view. What the key still grants, stated: a holder may add people to **future** occurrences. They see
        carried lines only through the task read rule (a carried line never stores the task title,
        `MeetingFollowUpCommandHandlers.cs:223-229`), and the source meeting stays closed to them.
      - **`CreatedFromMeetingId`** (S23) is server-only, and adoption applies `CanView` (S23-8).

**Failure paths.**
- Non-viewer with the key → that handler's own 404 body, with no metadata (S28-1).
- Missing key → 403 (existing).
- Cross-tenant → 404.
- A meeting deleted while the request runs → 404.
- A creator who would not be able to view the meeting they ask for → 400 `MEETING_CREATOR_CANNOT_VIEW`, nothing
  written (S28-10). This is defensive: only a direct API caller who names another organizer reaches it (review 04
  F-25). From S15 a follow-up scheduler who is not a party of the source also reaches it with a confidential
  subtype, through the API or a type made confidential while the dialog was open (S15-10, pre-review 1 F-45).
- Create replay or follow-up collision by a caller who cannot view the existing meeting → 409
  `MEETING_CREATE_CONFLICT`, fixed body (S28-10).
- Follow-up collision with a meeting the caller can view that is not a follow-up of the source → 409
  `MEETING_FOLLOW_UP_CONFLICT` with only that meeting's id (S28-10).
- Follow-up completion onto a cancelled or completed follow-up of the source → 409 `MEETING_CANCELLED` / 409
  `MEETING_COMPLETED`, nothing written (S28-10; review 04 F-26).
- A follow-up whose carry is cut off → no follow-up link; the retry completes the carry and writes the link (200).
  Two completions at once → at least one answers 409 `MEETING_CONCURRENCY_CONFLICT` and writes no link; each task is
  carried once, and a retry finishes (S28-10; review 09 F-56).
- A follow-up scheduler outside the eligibility filter, or not a party of the source (a `read-all` holder or
  platform operator) → no scheduler row; the follow-up is still created, as today (S28-10, Q25). A non-party whose
  new meeting would be confidential (from S15) is refused with 400 `MEETING_CREATOR_CANNOT_VIEW` instead, and nothing
  is written (review 05 F-29).
- A follow-up retry whose idempotency link points to a meeting the caller can no longer view → 409
  `MEETING_CREATE_CONFLICT`, fixed body, nothing read or written (S28-10; review 06 F-35).
- A sweep without the marker → 404 for the follow-up. This is a defect, and the S28-4 test catches it.
- A sweep whose series organizer cannot view the source meeting → an unchained occurrence, the pointer moves on, and
  a `meetings.series.chain_broken` warning is logged; nothing is written onto the source (S28-11).

**Tests.** The S28-8 matrix, the source-scan guards (S28-2, S28-4, and the S28-10 `RequireCreatorCanView` and
`PreAcceptedUserId` guards), the report and export masking tests, the resolver drop test, the two sweep unit rows in
`GenerateDueMeetingSeriesHandlerTests.cs` (review 04 F-27), the Q25 marker and pre-accepted unit rows, the fix round
5 rows of S28-8, and the S28-10 `PreAcceptedUserId` body and reflection tests (review 05 F-31). Sabotage:
- remove the helper call from `AddMeetingAttendeesHandler` only (`UpdateMeetingHandler` in the same file still calls
  it) → the matrix row and the class-level S28-2 guard go red;
- move the access check after `CheckEditable` in `UpdateMeetingHandler` → the cancelled-meeting row goes red;
- make the follow-up handler's access refusal answer `MEETING_NOT_FOUND` → its body-equality row goes red;
- return the existing meeting to every caller on a replay → the create-replay row goes red;
- skip the creator rule → the creator-rule row goes red (a meeting is written);
- pass `RequireCreatorCanView: false` from the create endpoint as well → the `RequireCreatorCanView` source-scan
  guard and the creator-rule row go red;
- drop the `FollowUpOfMeetingId` = source condition from the completion → the "can view, not a follow-up" row goes
  red (a link and lines are written onto that meeting);
- drop the line-level skip in the carry → the "carry cut off in the middle" row goes red (the retry's first insert
  meets the unique index and answers 409, not 200; review 09 F-56);
- write the follow-up link before the carry again → the "carry cut off in the middle" row goes red (the retry is
  answered by the link with count 1, and two tasks are never carried; review 09 F-56);
- drop the carried-line unique index → the "two completions at once" row goes red (two lines for one task);
- drop the lifecycle check from the completion → the cancelled and completed completion rows go red (a link and
  lines are written onto a cancelled or completed meeting);
- drop the scheduler from the attendee list the follow-up sends → the Q25 row goes red (the scheduler gets 404 on
  the new meeting);
- drop `PreAcceptedUserId` (the scheduler's row is written `Pending`) → the Q25 row goes red (a Task Center invite
  item for their own follow-up, and a `Pending` row);
- add every caller who passed the source check, not only a party of the source → the `read-all` non-party row goes
  red (a row is added for them);
- add the caller to that list under the system-origin marker as well → the Q25 marker unit row goes red (the
  forwarded list differs from the request's);
- set `PreAcceptedUserId` in a second file → the `PreAcceptedUserId` source-scan guard goes red;
- skip `CanView` on `FollowUpOfMeetingId` → its row goes red;
- create the marker in a second file → the S28-4 guard goes red;
- give the marker an unconditional pass again → the series attack row goes red (lines carried onto the new
  meeting);
- count a source the organizer cannot view as `failed` again (the fix round 2 rule) → the hand-over row goes red
  (no meeting, the pointer stuck);
- skip the chain-source check in the sweep → the "source not visible" sweep unit row goes red
  (`ScheduleFollowUpMeetingCommand` is sent);
- let the unchained fallback set `FollowUpOfMeetingId` or carry lines → the series attack row goes red;
- remove the report task mask → S28-6 goes red;
- build the current-meeting title from all meetings again → the S28-6 current-meeting test goes red;
- keep `CurrentMeetingId` on a masked row → the S28-6 export test goes red;
- write the raw code into the export → the S28-6 export locale test goes red;
- make the resolver skip `CanView` → S28-7 goes red;
- pass `RequireCreatorCanView: false` for every follow-up caller again → the non-party creator-rule unit row goes red
  (`false` is sent for a non-party), and S15's HTTP row goes red once S15 exists (review 05 F-29);
- remove the target check from the follow-up's idempotency-link early return → the idempotency-link target row goes
  red (200 with the id and count; review 06 F-35);
- count only attendee rows as a party (drop the organizer branch) → the organizer-branch row goes red (no row for
  the scheduler; review 05 F-32 a);
- give a non-party who lists themself `PreAcceptedUserId` as well → the non-party self-listed row goes red (an
  `Accepted` row; review 05 F-32 b);
- move the completion's lifecycle check ahead of its link check, or ahead of the `FollowUpOfMeetingId` check → the
  "link exists" rows (409 instead of 200) or the cancelled non-follow-up row (`MEETING_CANCELLED` instead of
  `MEETING_FOLLOW_UP_CONFLICT`) go red (review 05 F-32 c);
- write the scheduler's row even when the eligibility filter leaves them out → the eligibility row goes red (a row is
  written; review 05 F-32 d);
- add `PreAcceptedUserId` to `CreateMeetingRequest` and pass it through → the S28-10 HTTP body test and the
  reflection test go red (review 05 F-31).

Restore each one and it goes green.

**L10n.** 7 languages: the masked task title and the masked current-meeting title on the report screen (Report resx)
and in the export (`MeetingReportExportPlaceholders`), and the `MEETING_CREATE_CONFLICT`,
`MEETING_CREATOR_CANNOT_VIEW` and `MEETING_FOLLOW_UP_CONFLICT` texts in the reason-code bridge (the task code is
already rendered on the meeting detail page). **Permissions:** unchanged keys; this slice
only adds the visibility rule (R1-D15). **Tenant isolation:** unchanged and re-tested (S28-8). **Audit:** the
access checks are access-check-only (R1-D12), so no command moves because of them. The replay's 200 and 409, the
creator rule's 400, the completion's lifecycle 409 and the reordered `RespondToInvitation` checks change answers,
not what any command writes. Three changes do write differently and are **not** access-check-only (review 04 F-28
b): the sweep's unchained fallback (S28-11), the follow-up completion and the scheduler's `Accepted` attendee row
(S28-10, Q25). They fall under R1-D12's stated deferral. None of `GenerateDueMeetingSeriesCommand`,
`ScheduleFollowUpMeetingCommand` and `CreateMeetingCommand` has an event in S28 (no meeting audit row can be written
before S25, Q13 and Q23). S21 and S25 move them to path `a`, and their events record the change through S25's
post-handler carrier (§25; S25-7 measures the carrier and tests `SchedulerAddedAsAttendee` and `PreAcceptedUserId`;
review 05 F-30). The idempotency-link target check (review 06 F-35) and the non-party creator rule (review 05 F-29)
are refusals only. None of the three changes writes a new kind of data. §25 names
S28 on each affected row.
**Depends on:** nothing. **Estimate:** 4 prompts (3–4 before fix round 8; review 03 F-20: the test load measured
above; review 04 F-27, F-26 and Q25 add one unit test file and about nine rows, which fit in 3; fix round 5 adds the
idempotency-link target check, the non-party creator rule, about eight HTTP rows and a reflection test, review 05
F-29, F-31, F-32 and review 06 F-35, which may need a fourth; fix round 8 adds the link-last carry, the carried-line
unique index with its duplicate count and two handler-level real-Mongo rows, review 09 F-56, which make the fourth
certain). **Evidence:** E5.
It crosses the MOD-0024 read rule and the Task Center projection.

### 24.32 S29 — Meeting mail time and calendar file

**Status: draft / not approved.** Owner decision 7 (§24.41; the 15-minute reminder only). The time zone, sending with
the tenant's time when a zone cannot be read, and turning off "propose new time" are proposals of this revision,
settled by its approval.

**What the user gets.** The times in the mail are written as local time, the time-zone name and that day's offset; the
calendar reminds 15 minutes before.

**Behaviour.** After S29,
`StartAt` and `EndAt` (`MeetingInviteMailer.cs:304-305`) **both** carry the zone name and that instant's offset, for example
`2027-01-12 14:00 (Europe/Istanbul, UTC+03:00)`. No mail (invite, change, cancel, removal, new organizer) writes a time
without a zone: all five paths set the same two variables, and the templates write `{{StartAt}} – {{EndAt}}`
(`NotificationTemplateSeed.cs:883`). The shared mail template does not change. The zone is the **organizer's** (not
that of the person who made the change, and not the recipient's). The `.ics` file stays in UTC on invite, change, cancel
and removal, as today (`MeetingIcsBuilder.cs:65-66`): the zone read does not affect it, and the recipient's calendar
shows its own local time. The invite and change files get a `VALARM` (`ACTION:DISPLAY`, `DESCRIPTION` with the meeting
title escaped as in `SUMMARY`, `TRIGGER:-PT15M`) and `X-MICROSOFT-DISALLOW-COUNTER:TRUE`; a cancel has neither.

**Where the time zone comes from (MOD-0024 §23 at `fc1e55e2c`; ledger items 108, 111, 126 and 137, §24.41).** S29
**writes no resolver of its own** and reads no setting. The only interface it uses is
`IWorkingHoursProvider.GetWorkingWindowsAsync(organizer, day, day)` (`IWorkingHoursProvider.cs:24`); from the answer
it reads only `WorkingHoursResult.TimeZone` and the `ZoneSource` that MOD-0024 §23 will add. §23's "single shared
resolver class" sits behind the provider (the pack gives it no name); S29 does not call it directly. Files that are
only read: `Features/WorkingHours/IWorkingHoursProvider.cs`, `Features/WorkingHours/WorkingHoursProvider.cs` and the
file of the shared class.

| The provider's answer | Time in the mail | S29's warning line |
|---|---|---|
| A zone is present (company, tenant setting, tenant default) | that zone, with its name and offset | none |
| No zone value written anywhere (§23 `UtcFallback`) | `(UTC, UTC+00:00)` | none |
| "Could not be read" (§23 `Unreadable`: a read failed, or a written value is not a zone the server knows) | **the zone the answer carries (the tenant's), with its name and offset** (not converted to UTC); when the tenant's own zone cannot be read either, that zone is UTC and `(UTC, UTC+00:00)` is written | one line |
| The provider throws (no answer) | `(UTC, UTC+00:00)` | one line |

**When the zone cannot be read (decided by the two towers; a proposal to the owner).** The mail is sent, written in the
tenant's time, with its name and offset. §23 does not let any caller that writes a day use the tenant zone on "could not
be read" (MOD-0280-FU01 §5.6: on write). **Our reading**, as agreed with the tower that owns MOD-0024 and MOD-0280:
the ban binds a caller that writes a day or a record; a mail text only shows a time. A time that carries its name and
offset does not show a wrong instant. Not sending was not chosen (this release has no resend button, and a cancel is
done once), and holding the mail was not chosen either (it needs a queue and a new state). There is no separate
warning on screen.

**Log.** When the zone cannot be read, one mail operation writes exactly one warning line to the mailer's log, however
many recipients it has: event code, meeting id, tenant id and, when there is one, the exception's type name. No name,
address, title, place or exception message is written.

**Since when this can be measured.** The `ZoneSource` of MOD-0024 §23 comes with MOD-0024 DL-2 (read:
`IWorkingHoursProvider.cs:92`, `WorkingHoursProvider.cs:163-167`, `WorkingHoursProvider.cs:349-359`). Until then S29
writes the zone of the provider's answer with its name, and writes its own warning line only when the provider throws;
the line for an `Unreadable` answer can be measured only **after MOD-0024 DL-2**. If DL-2 lands before S29, the
`ZoneSource` check is part of S29; if it lands later, only this line and the `Unreadable` run of its test are added to the next Meetings work. The mail text does not change; it is not a
go-live condition.

**Order (our proposal).** The MOD-0024 deliveries are still at the work-text stage (stated by the coordinator, 25
December 2026). S29 **does not wait**: until DL-2 the zone of the provider's answer is the tenant's. When
MOD-0024 DL-2 lands, the same call returns the organizer's company time; the code that writes the time does not change. Waiting
would tie S29, S33 and S35 that depend on it, and the single lane, to other lanes' work: MOD-0280-FU01 DL-11 (3–4.5
hours) and MOD-0024 (2.5–4 hours), by those packs' own estimates.

**Hours and the other slices.** S29's 3–5 / 4–6 hours do not change; S33 and S35 are not affected. Of the nine slices,
**only S29** reads the provider: S31, S33, S35 and S36 compare a start or end instant with the server clock, the S34
dialog uses the browser clock, and S30, S32 and S37 read no time. The only overlap is one file: MOD-0024 §23 also changes
`GetMyWorkCalendarHandler.cs` (503 on "could not be read"); S31's counter condition reads no zone. CT · 4Modul keeps the
order; today's plan is company time first (MOD-0024 DL-2). **S31 does not start before that tower is told.**

**Files / areas.** `MeetingInviteMailer.cs`, `MeetingIcsBuilder.cs`,
`Features/Meetings/Services/MeetingMailTimeFormatter.cs` (new), `Meetings/MeetingMailTimeTests.cs` in the Platform test
project (new) and the set-up files listed under "Existing tests that break". The provider is only read.

**Contract.** Endpoint, request, response and codes do not change. Only the template variable value and the attached
file change.

**Permissions.** Unchanged. **Tenant isolation.** The zone is resolved only in the request's tenant; another tenant's
setting is not read. **L10n.** No new key.

**Acceptance criteria**
- [ ] S29-1 — In a tenant on `Europe/Istanbul`, the invite, change and cancel mails of an 11:00Z meeting contain `14:00`
      and `UTC+03:00`, and do not contain `11:00`. The provider is asked with the organizer's id (a fake provider that
      returns a zone per id; the person who makes the change is someone else).
- [ ] S29-2 — In a zone with daylight saving, a January and a July meeting write different offsets; a meeting that
      crosses midnight carries the next day's date on its end.
- [ ] S29-3 — When no zone value is written, or the provider throws, the time is written with
      `(UTC, UTC+00:00)`; the mail still goes and the create answers 201.
- [ ] S29-4 — The invite and change files hold one `VALARM`, with `ACTION:DISPLAY`, a `DESCRIPTION` and
      `TRIGGER:-PT15M`, and one disallow-counter line; a cancel holds neither; the `DTSTART` value keeps today's UTC format.
- [ ] S29-5 — (by hand) classic and new Outlook do not show "propose new time". If they do, the line is removed and it is
      written under known limits.
- [ ] S29-6 — The `.ics` carries the exact instant: with a fake provider giving Istanbul, Madrid and an exception,
      `DTSTART:20270112T110000Z` and the same `DTEND` are written (invite, change, cancel, removal, new organizer).
- [ ] S29-7 — In each of the invite, change, cancel, removal and new-organizer mails, `StartAt` and `EndAt` have the form
      `yyyy-MM-dd HH:mm (zone, UTC±hh:mm)`; on a meeting that crosses a daylight-saving change the two values have
      different offsets.
- [ ] S29-8 — When the provider throws, one mail operation that goes to two recipient groups writes exactly one warning
      line to the mailer's log; neither the line nor its attached data holds a name, address, title or place; for a zone
      that can be read there is no line. After DL-2 the same measurement is also run with an `Unreadable` answer that
      carries `Europe/Istanbul`: the mail writes Istanbul time, not UTC.

**Failure paths.** A provider error fails neither the mail nor the meeting (K12).

**Tests.** `MeetingMailTimeTests` (the real mailer; a test adapter that captures the sent variables and attachment, a
fake provider that fails) and the `.ics` tests. Sabotage: (a) the conversion is removed → S29-1 red; (b) the error
handling of the zone read is removed → S29-3 red; (c) the `VALARM` line is removed → S29-4 red; (d) the disallow line is
removed → S29-4 red; (e) the cancel distinction is removed (both lines are written on a cancel too) → S29-4 red; (f) the
offset is taken from today instead of the meeting's day → S29-2 red; (g) the provider is asked with the acting user's id
→ S29-1 red; (h) the `.ics` builder is given the converted wall-clock time with a zero offset → S29-6; (i) the zone
suffix is removed from the `StartAt` value → S29-7; (j) the cancel path writes the raw time → S29-7; (k) the warning
line is removed → S29-8; (l) the exception object is added to the line (the fake exception's message holds a title and
an address) → S29-8; (m) the warning is moved into the recipient loop → S29-8; (n, after DL-2) on an `Unreadable` answer
the time is converted to UTC → S29-8; (o) the `ACTION` or the `DESCRIPTION` line is left out of the `VALARM` → S29-4.

**Existing tests that break.** If the mailer's constructor changes, seven places in six hand-built files are adapted:
`MeetingInviteMailerNeverThrowsTests.cs:59`, `MeetingInviteMailerNeverThrowsTests.cs:141`,
`MeetingInviteMailerIcsAttachmentTests.cs:62`, `MeetingInviteMailerOrganizerVariantTests.cs:55`,
`MeetingSeriesAccessSweepMongoTests.cs:475`, `MeetingSeriesSweepEndToEndMongoTests.cs:240`,
`MeetingTwoUserFlowMongoTests.cs:440`. The expected behaviour does not change.

**Depends on:** S28. **Evidence:** E5. **Estimate:** 3–5 / 4–6 hours.

**Known limits.** There is no per-person zone; everyone sees the organizer's zone. Google Calendar's propose button is
not turned off. A zone that cannot be read is not said on screen; the mail carries the zone name on itself. After 28
March 2027 a recurring meeting shifts by one hour in Spain and Poland (ledger item 104; not part of the 10 January work,
item 108; not measured); the mail writes the shifted hour as it is.

### 24.33 S30 — Manage rule and `manage-all`

**Status: draft / not approved.** Owner decision 1 and ledger item 138 (§24.41).

**What the user gets.** Only the organizer and an authorized person change or cancel a meeting.

**Behaviour.** **`CanManage` = (organizer or a holder of `platform.meetings.manage-all`) and `platform.meetings.update`.**
It does not include the meeting's state; the screen checks the state separately. On the server, `update` is required by
today's `[HasPermission]` and the other half is checked in the handler. Nine commands: update, cancel, reassign the
organizer, add and remove attendees, add, update, delete and reorder agenda lines. Minutes, opening and linking tasks and
the follow-up stay under the view rule. The rule lives in `Features/Meetings/Services/MeetingWriteAccess.cs`; a platform
actor is counted as managing, as it is counted as a `read-all` holder (a proposal, not an owner decision; it cannot reach
the tenant endpoint over HTTP anyway). From S30 the attendee row and the `read-all` non-participant row of the S28-8
matrix expect 403 `MEETING_MANAGE_NOT_ALLOWED` for the nine managed commands.

**Files / areas.** `Features/Meetings/Services/MeetingWriteAccess.cs`, `MeetingModels.cs`,
`SelfRegistration/MeetingManifestProvider.cs`, `MeetingCommandHandlers.cs`, `AgendaItemCommandHandlers.cs`,
`MeetingQueryHandlers.cs`, `Meetings/api.js`, `Views/Meetings/_IndexL10n.cshtml`, `MeetingsIndex.*.resx`,
`Meetings/MeetingManageRuleTests.cs` in the Platform test project (new) and the tests listed below.
**Another module (§24.42 permission 1, given):** one line next to
`frontend/Diten.Web/Views/Governance/RoleAssignments/_IndexL10n.cshtml:286`, and
`frontend/Diten.Web/Resources/Views/Governance/RoleAssignments/RoleAssignmentsIndex.*.resx`.

**Contract.** Request bodies do not change. `MeetingDto` gets a field: `CanManage` (bool); it is filled in the
`GET /{id}` response, stays `false` in the other `MeetingDto` responses, and the screen does not read it from those. New
answer: 403 `MEETING_MANAGE_NOT_ALLOWED`, nothing is written and no mail goes. Order: view 404, manage 403, state 409,
field 400.

**Permissions.** New: `platform.meetings.manage-all` (a manifest line next to `MeetingManifestProvider.cs:86`). It grants
no visibility; the administrator role receives it together with `read-all` because it takes all of the module's keys,
and Viewer does not (`EntitlementPermissionSyncService.cs:662-673`). In a role granted by hand it must be given together
with `read-all`.
**Tenant isolation.** 404 in another tenant; the key comes from the tenant role.
**L10n.** `errorManageNotAllowed`, `ActionVerb_ManageAll`.

**Acceptance criteria**
- [ ] S30-1 — In each of the nine commands, an attendee holding `update` and a holder of `read-all` + `update` get 403;
      the database and the mail count do not change (HTTP, real Mongo).
- [ ] S30-2 — An organizer who does **not** hold `manage-all` succeeds in all nine; so does a non-organizer holding
      `manage-all` + `read-all` + `update`.
- [ ] S30-3 — A `manage-all` holder who cannot view gets 404; an `update` holder who cannot view and does **not** hold
      `manage-all` gets 404 (not 403); a holder of `manage-all` + `read-all` without the `update` key gets 403 on the nine
      endpoints.
- [ ] S30-4 — On a scheduled meeting, `CanManage` equals the result of the same person's update attempt: organizer,
      organizer without the `update` key, attendee, `read-all` holder, `manage-all` holder (with and without `update`).
- [ ] S30-5 — (behaviour) The series generation stays green in today's tests.
- [ ] S30-6 — The new permission's name shows in all 7 languages on the role screen
      (`frontend/Diten.Web/tests/role-assignments-label-ledger.test.js`).

**Failure paths.** On a cancelled meeting, a caller who cannot manage gets 403, not 409; one who cannot view gets 404.

**Tests.** A matrix of 9 commands × roles. Each command's request is valid in every other respect; the expectation is 403
together with the `MEETING_MANAGE_NOT_ALLOWED` code (so that a 409 or 400 cannot hide the result). Sabotage: (a) one
command's manage check is removed → S30-1 red (separately for the nine commands); (b) `CanManage` looks only at the
organizer → S30-4; (c) the `update` condition is taken out of `CanManage` → S30-4; (d) the organizer branch is removed
from the rule → S30-2; (e) the `manage-all` branch is removed → S30-2; (f) the manage check is put before the view check
→ S30-3 (a person who can neither view nor manage gets 403 instead of 404); (g) the `update` key condition is removed
from one endpoint → S30-3; (h) the role-screen line is removed → S30-6. The tenant boundary is measured by the S28 matrix
rows.

**Existing tests that break** (read at `cd77542f7`, not run). In the first three entries the actor of the test does not
manage the meeting under the new rule:
- `MeetingCommandHandlerTests.cs:622@cd77542f7`.
- `MeetingTwoUserFlowMongoTests.cs:243` — the new answer is 403.
- `MeetingTwoUserFlowMongoTests.cs:276`, `MeetingTwoUserFlowMongoTests.cs:316`, `MeetingTwoUserFlowMongoTests.cs:345`,
  `MeetingTwoUserFlowMongoTests.cs:362`, `MeetingTwoUserFlowMongoTests.cs:381`, `MeetingTwoUserFlowMongoTests.cs:396`.
- `MeetingWriteMatrixHttpMongoTests.cs:278` — the attendee and `read-all` rows of the nine commands (18 rows) expect 403.
- `MeetingManifestProviderTests.cs:32` — ten keys become eleven.
- `MeetingWriteMatrixHandlerMongoTests.cs:34` — if a platform actor were not counted as managing, 9 rows would break;
  with the choice above they do not.

The purpose of the tests is kept: the actor is turned into the organizer or a `manage-all` holder; the mail-variant tests
(a change made by someone other than the organizer) are written with a `manage-all` holder.

**Depends on:** S28; §24.42 permissions 1 and 4 (given). **Evidence:** E5. **Estimate:** 5–7 / 5–8 hours.

**Known limits.** An attendee cannot remove themself from a meeting (owner decision, ledger item 138); they answer "I
cannot attend". The new permission takes effect after the person signs in again.

### 24.34 S31 — Buttons by right and the response bar

**Status: draft / not approved.** The screen side of owner decision 1 (§24.41); the response bar is a proposal of this
revision, settled by its approval. There is no button to remove oneself (ledger item 138).

**What the user gets.** The user does not see a button they cannot use; an invitee answers from the detail page.

**Behaviour.** The manage buttons (Edit, Cancel, Reassign organizer, add and remove attendee, add and delete agenda line)
are put on the page only when the meeting is **not** cancelled or completed **and** `CanManage` is true
(`Meetings/form.js:267-278`); otherwise they are not merely hidden, they are never put into the DOM. The
task-link field and the "create task" button on an agenda line are **not** tied to the manage rule: they stay under the
view rule and, as today, look only at the state (`Meetings/form.js:278`, `Meetings/form.js:325-331`). In the list, "Edit" is drawn only
when `CanManage` is true (`Meetings/index.js:273`), without a query per row. A person who cannot manage and opens the edit address
sees an access-denied notice **from the server**: the web action of the edit page (`Views/Meetings/Edit.cshtml`,
`frontend/Diten.Web/Controllers/MeetingsController.cs:55-59`) reads `CanManage` on
the server and returns `_AccessDenied`.

**A failed read draws no form and redirects nobody (UAS-001 §1 and §2).** The web action reads the meeting before it
draws anything. 200 with `CanManage` true: the form. 200 with `CanManage` false, or 403: `_AccessDenied`. 404 (no such
meeting, or one the person may not view): the message `errorMeetingNotFound`. Any other failure (gateway error, 5xx, no
answer): the message `errorUnavailable`. In the last four cases no form HTML is sent and the address stays. A missing
session is handled as today. From S31 the script (`Meetings/form.js:101-107`) does not redirect; when its own read fails
it takes the form away and shows the sentence of that failure.

**One sentence per failed read on the edit, detail and minutes pages.** 404: `errorMeetingNotFound`. 403:
`errorNoAccess` (the edit page's server read: `_AccessDenied`). Every other failure without a reason code of its own:
`errorUnavailable`. That includes a 503 with no code (the web proxy's answer,
`frontend/Diten.Web/Controllers/MeetingsController.cs:327-329`): the screen gives it this sentence itself;
`MeetingsApi.failureMessage` (`Meetings/api.js:115-117`) is not enough for it. The detail page's panel for a failed read
(`Meetings/form.js:397-404`) follows this too, so "not found" is said only for a 404.

The response bar ("I will attend / I cannot attend") shows when `MyInvitationResponse` is filled and the meeting is not
cancelled, completed or ended; the server leaves this field empty **for the organizer** and for a caller with no response
row. The Task Center invite card of an ended meeting does not show, and the pending-invite counter on the calendar uses
the same rule (**another module**, §24.42 permission 3). In both places
(`MeetingWorkItemProvider.cs:77-81`; `Features/WorkAggregation/Calendar/GetMyWorkCalendarHandler.cs:159-172`) the
condition is
`EndAt > DateTimeOffset.UtcNow`, the line of §24.6 rule 11; they read the clock directly as today, **their
constructors do not change**, and no test file of another module is written. The response endpoint uses the same line
with its `TimeProvider`: at the exact end instant the meeting has ended.

**Files / areas.** `Meetings/form.js`, `Meetings/index.js`, `Views/Meetings/Details.cshtml`, `Views/Meetings/Edit.cshtml`,
`Views/Meetings/_IndexL10n.cshtml`, `frontend/Diten.Web/Controllers/MeetingsController.cs`, `MeetingCommandHandlers.cs`,
`MeetingQueryHandlers.cs`, `MeetingModels.cs`, `MeetingWorkItemProvider.cs`, `Meetings/api.js`, `MeetingsIndex.*.resx`,
`frontend/Diten.Web/tests/meetings-response-bar.test.js` (new), `Meetings/MeetingPendingInviteCountMongoTests.cs` in the
Platform test project (new), `MeetingWorkItemProviderTests.cs`,
`frontend/Diten.Web.Tests/Meetings/MeetingEditAccessTests.cs` (new) and the tests listed below; with §24.42 permission 3
(given: only the pending-invite counter) `GetMyWorkCalendarHandler.cs`.

**Contract.** `MeetingListItemDto` gets a field: `CanManage`. `MeetingDto` gets a field: `MyInvitationResponse` (null for
the organizer and for a caller with no response row); like `CanManage` it is filled only in the `GET /{id}` response, and
the screen does not read it from the other responses. The `POST /{id}/respond` request does not change; order: no
response row 404 `MEETING_NOT_FOUND`, cancelled or completed 409, ended 409 `MEETING_RESPONSE_CLOSED`, invalid value 400.
The clock is the server's (`TimeProvider`).

**Permissions.** Unchanged: the respond endpoint takes `platform.meetings.read`
(`Diten.Platform.API/Controllers/MeetingsController.cs:148-149`).
**Tenant isolation.** A response to another tenant's meeting is 404.
**L10n.** `responseQuestion`, `responseAccept`, `responseDecline`, `responsePending`, `responseSaved`,
`errorResponseClosed`.

**Acceptance criteria**
- [ ] S31-1 — For a person who is only an attendee the manage buttons are not in the DOM and the task buttons stay; the
      organizer has all of them; on a cancelled meeting nobody has the manage buttons.
- [ ] S31-2 — When the response has no `CanManage`, there is no manage button.
- [ ] S31-3 — In the list an attendee's row has no "Edit"; the list's `CanManage` value equals the detail's (also for a
      non-organizer `manage-all` holder).
- [ ] S31-4 — When a person who cannot manage opens the edit address, and when the server's read of the meeting answers
      404 or fails, no form HTML arrives at all, the address does not change and there is no redirect; the page shows the
      access-denied notice, `errorMeetingNotFound` or `errorUnavailable`.
- [ ] S31-5 — (behaviour) The response shows without a page reload; the same response a second time answers 200.
- [ ] S31-6 — At the end instant and after it (fixed clock) the screen has no bar, the endpoint answers 409 and the row does not change. A meeting
      that started yesterday and has not ended yet **is** on the invite card and in the calendar counter; a meeting that
      ended one minute ago is in neither.
- [ ] S31-7 — There is no bar for the organizer (even with a response row), for an authorized person with no response row,
      or on a cancelled or completed meeting. `MyInvitationResponse` is null for the organizer (detail query test).
- [ ] S31-8 — A failed second read on the edit page, and a failed read on the detail page, show the sentence of that
      failure with no redirect: `errorMeetingNotFound` for a 404, `errorUnavailable` for a 503 without a reason code (the
      same sentence as the edit page's server read).

**Failure paths.** A failed read of the meeting: see "A failed read draws no form" above.

**Tests.** JS screen tests, C# response tests with a fixed clock, list and detail query tests, a web action test, a card
test and a counter test (seeds are written against the real clock). Sabotage: (a) the screen's `CanManage` condition is
removed → S31-1 and S31-3 red; (b) the condition is written `canManage !== false` → S31-2; (c) the task buttons are also
tied to the manage condition → S31-1; (d) the list's `CanManage` looks only at the organizer → S31-3; (e) the check in
the web action is removed → S31-4; (f) the server's end check is removed → S31-6 (endpoint); (g) the screen's end check is
removed → S31-6 (bar); (h) in the card filter `EndAt > now` is removed → S31-6;
(i) in the counter condition `EndAt > now` is removed → S31-6; (j) the server fills the
field for the organizer too → S31-7; (k) the screen draws the bar when the field is empty → S31-7; (l) the screen's state
check is removed → S31-7; (m) the web action sends the form when its read answers 404 or fails → S31-4; (n) the redirect
is put back in the script → S31-8; (o) the panel says "not found" for every failed read → S31-8; (p) the endpoint treats
the end instant itself as not ended → S31-6; (q) a panel shows `errorOccurred` for a 503 without a code → S31-8.

**Existing tests that break.** `RespondToInvitationHandler` takes a clock, so four hand-built places are adapted:
`MeetingInvitationTests.cs:32`, `MeetingHttpTests.cs:236`, `MeetingTwoUserFlowMongoTests.cs:469`,
`MeetingWorkItemProviderTests.cs:150`. The constructors of the card provider and of the calendar counter do not change,
so their hand-built places (including `TaskPlanCalendarHttpMongoTests.cs:1195`) are not adapted. No C# test was seen to
break by behaviour (the card tests' seeds are in the future, and the counter's checks are `>= 0` and 0). Once the
buttons leave the DOM, three JS tests whose fake response has no `canManage` break: `tests/meetings-att-fix1.test.js:306`
and `tests/meetings-attendee-search.test.js:299` (they press a button that is not there),
`tests/meetings-follow-up.test.js:256-267` (it reads a button's class on a cancelled meeting). `canManage: true` is added
to the fake responses; in the cancel test the expectation becomes "no button".

**Depends on:** S30; §24.42 permission 3, and permission 4 for the web tests (both given); CT · 4Modul told (the order of
the calendar file; today's plan is MOD-0024 DL-2 first). **Evidence:** E5.
**Estimate:** 4–7 / 4–7 hours (2–3 of them the response bar).

**Known limits.** No new list column or filter. The end check on screen uses the browser clock; the endpoint has the last
word. Because `Meetings/index.js` changes, the list inspector's differences (BL-440) are put to the owner by number and not fixed
without permission.

### 24.35 S32 — Open Google Meet and clickable Location

**Status: draft / not approved.** Owner decision 9 (§24.41).

**What the user gets.** "Open Google Meet" on the form; on the detail page the link inside Location can be clicked.

**Behaviour.** On the create and edit form (`Views/Meetings/_Form.cshtml`), under Location, a link that opens the fixed
`https://meet.google.com/` in a new tab, and one help sentence. On the detail page the **first** allow-listed address
inside Location is clickable and the rest of the text stays plain (`Meetings/form.js:230`). Address
rule: the browser's `URL` parser; `https` only; no user name, password or explicit port; the host name matches the list
(Google Meet, Teams, Zoom) exactly or as a true subdomain; for Meet a meeting code, for Teams and Zoom a meeting path is
required (the paths are verified from the official pages before coding). An allow-listed address pasted without
`https://` is made clickable by adding `https://` in front. `textContent` is used; `target="_blank"`,
`rel="noopener noreferrer"`. On a cancelled or completed meeting it is plain text. A value that does not match stays
plain text; saving is not blocked.

**Files / areas.** `Views/Meetings/_Form.cshtml`, `Views/Meetings/Details.cshtml`, `Views/Meetings/Create.cshtml`,
`Views/Meetings/Edit.cshtml`, `Meetings/form.js`, `Meetings/online-link.js` (new; loaded before `Meetings/form.js`),
`MeetingsIndex.*.resx`, `frontend/Diten.Web/tests/meetings-online-link.test.js` (new). The server does not change.

**Contract.** No endpoint and no field. **Permissions.** Unchanged. **Tenant isolation.** No server work.
**L10n.** `openMeet`, `openMeetHelp`.

**Acceptance criteria**
- [ ] S32-1 — (behaviour) The button opens a new tab; what was typed in the form stays.
- [ ] S32-2 — In the value `Room 3, https://meet.google.com/abc-defg-hij` only the address is clickable; the link carries
      `target="_blank"` and `rel="noopener noreferrer"`.
- [ ] S32-3 — The following stay plain text (in each of the first five, a single guard rejects the example):
      `http://meet.google.com/abc-defg-hij`; `https://meet.google.com.other.example/abc-defg-hij`;
      `https://a:b@meet.google.com/abc-defg-hij`; `https://meet.google.com:8443/abc-defg-hij`;
      `https://meet.google.com/` and `https://meet.google.com/new`; also `javascript:alert(1)`. In the value
      `<img src=x onerror=alert(1)> https://meet.google.com/abc-defg-hij` no image element is created on the page.
- [ ] S32-4 — On a cancelled or completed meeting the address is plain text.
- [ ] S32-5 — (behaviour) On the Arabic screen the address reads left to right; the two texts are in all 7 languages.
- [ ] S32-6 — (behaviour) `meet.google.com/abc-defg-hij` (no leading `https://`) opens with `https://`; Meet's "copy"
      format is tried by hand.

**Failure paths.** When the address cannot be parsed, plain text.

**Tests.** A unit test of the address rule and a detail-screen test. Sabotage: (a) the host match is made "contains" →
S32-3 red; (b) the protocol check is removed → S32-3; (c) the user-name and password check is removed → S32-3; (d) the
port check is removed → S32-3; (e) the meeting-code / meeting-path condition is removed → S32-3; (f) the plain-text part
is written with `innerHTML` → S32-3 (the image example); (g) `rel` is removed → S32-2; (h) the state check is removed →
S32-4.

**Existing tests that break.** None seen: the fake meetings of the `Meetings/form.js` tests have no Location. If the screen calls
the new script also when Location is empty, the tests that draw the detail page must load the new file too. The script
order check in `tests/meetings-attendee-search.test.js` must stay green with the new file.

**Depends on:** S31. **Evidence:** E3. **Estimate:** 2–3 / 2–4 hours.

**Known limits.** The address rule applies on the detail page only; elsewhere, the mail included, Location stays free
text. If Q28 is answered "the value is written", a link put
into Location is written to the audit record too.

### 24.36 S33 — Invitations to the right people

**Status: draft / not approved.** Owner decision 3 (§24.41); inviting the added person and the search permission are
proposals of this revision, settled by its approval. **Changed by R3:** the S33 row of "R3 sırası" (§24.7) and §24.54.5.

**What the user gets.** A person added later receives an invitation; an invitation that does not go is said; no mail goes
for an ended meeting.

**Behaviour.** The places are the add handler (`MeetingCommandHandlers.cs:476`), the eligibility step of create
(`MeetingCommandHandlers.cs:211`) and the address resolution of the mailer
(`MeetingInviteMailer.cs:143-149`). Only **newly** added people are invited; when the meeting has ended (§24.6 rule 11: `EndAt <= now`), no invite, add or
change mail goes; on a change, no mail when **both** the old and the new end are in the past, mail when one is in the
future. These three paths are checked separately. The cancel, "you were removed" and organizer-change mails
(`MeetingCommandHandlers.cs:469`) go as today also for an ended meeting (owner decision 3 is about entering the meeting;
a proposal, not an owner decision). The names of the skipped people are written with `attendeesSkipped`, each with its
reason in the existing `errorAttendeeNotEligible` / `errorAttendeeDuplicate` text. On a concurrent add the repository uses
a new `TryCreateAsync` path: when the unique index refuses, it returns `false`, the person counts as "already an
attendee" and is not mailed (the exception is caught only in the repository; the rule of the agenda repository in the
same file, `MeetingRepositories.cs:374-388`). The screens follow the invitation result rule (§24.6). The clock is the
server's. `pastDateWarning` shows on the create form only: a move of an existing meeting into the past can still send a
change mail, so "no invitation is sent" would not tell the whole of it there. **R3 [K31]:** the warning shows only for a
meeting that ended today and is entered without the switch; an earlier day is entered with the switch "Bu toplantı zaten
yapıldı" (S39).

**Added by R3 for the server half (P1).** Before the mail, "still an attendee" is compared by the id of the attendee row.
When an add is cut off half way, the error path writes one warning line (a count and a code only; no person, title or
error text). The known limits are in §24.54.5.

**Files / areas.** `MeetingCommandHandlers.cs`, `MeetingModels.cs`, `MeetingInviteMailer.cs`, `IMeetingInviteMailer.cs`,
`Diten.Platform.API/Controllers/MeetingsController.cs`, `Views/Meetings/_Form.cshtml`, `Views/Meetings/Create.cshtml`,
`Views/Meetings/Edit.cshtml`, `Views/Meetings/Details.cshtml`, `Views/Meetings/_IndexL10n.cshtml`, `Meetings/form.js`
(detail page) and `Meetings/meeting-form.js` (create; R3, S52),
`Meetings/invite-outcome.js` (new; loaded before `Meetings/form.js` and `follow-up-dialog.js`), `MeetingsIndex.*.resx`,
`IMeetingRepositories.cs`, `MeetingRepositories.cs`, `MeetingS2TestDoubles.cs` and tests. The existing
`[HasAnyPermission]` is only used (`Diten.Platform.API/Security/HasAnyPermissionAttribute.cs:16`).

**Contract.**
- The create response (`MeetingDto`) gets a field: `SkippedAttendees` (a list of id and reason code; the reason codes are
  the same as on add).
- `MeetingInviteDeliveryResult` and `MeetingInviteDeliveryDto` (`MeetingModels.cs:213`) get a field:
  `UnresolvedRecipientUserIds`; it is also filled when nobody's address is found (`NO_RECIPIENTS`,
  `MeetingInviteMailer.cs:149`).
- On an ended meeting `InviteDelivery` = `Sent: false, Failed: false, Reason: "PAST_MEETING"`.
- The add-attendee response (`MeetingModels.cs:272`) gets `InviteDelivery`; status codes do not change. A mail error does
  not undo the add.
- 201 a new meeting; 200 an existing one (for a caller who can view it); 409 `MEETING_CREATE_CONFLICT`, as today, for a
  caller who cannot. No new code.

**Permissions.** `GET lookups/attendees`: `create` **or** `update` (§14). The others are unchanged.
**Tenant isolation.** The search and the mail are only about the tenant's own people; another tenant's id is not added
and is not turned into a name.
**L10n.** `attendeesAddedInvited`, `attendeesSkipped`, `inviteMailFailed`, `inviteNoAddress`, `pastDateWarning`,
`pastDateSavedNoInvite`, `meetingAlreadyExists`, `openExistingMeeting`.

**Acceptance criteria**
- [ ] S33-1 — With the old attendees also in the request, adding two new people gives exactly two invitations; no mail to
      the old ones; repeating the same request adds no mail.
- [ ] S33-2 — An ineligible person is skipped; the screen says the name and the reason (on add and on create) and does not
      say "invitation sent".
- [ ] S33-3 — When the mail gateway errors, an add stays 200 and a create 201 and the screen says `inviteMailFailed` ("some
      or all invitation e-mails were not sent"); when only one recipient errors (`Sent` and `Failed` both true), the same
      text shows and "invitation sent" is not said.
- [ ] S33-4 — A 14:00–15:00 meeting opened at 14:05 sends the invitation; at exactly 15:00 and at 15:01 a create answers
      201 and an add 200, and no invitation goes (fixed clock).
- [ ] S33-5 — A move from the future to the past and from the past to the future notifies; a move from the past to the
      past does not.
- [ ] S33-6 — Two concurrent adds of the same person (real Mongo; both requests write after reading the existing ones)
      leave one row and one invitation; the loser gets "already an attendee", not 500 (unique index
      `PlatformSchemaManifest.Meetings.cs:95-102`).
- [ ] S33-7 — A holder of only `create` or only `update` can search; one with neither gets 403.
- [ ] S33-8 — In these four cases the response is 200, a warning shows, "saved" does not show, the page does not change,
      the form stays filled and a button opens the old record: an old record that was cancelled; an old record whose time
      changed; the same data with one more person; the same data with a different place. *(R3, S43 [K10], once in force: the
      first two cases give 201, a new meeting and an invitation; the last two stay. The second approver has not answered yet; until the answer is yes the sentence before this note stays in force and no code is written.)*
- [ ] S33-9 — When one of two people has no address, the other is mailed; the screen (on create and on add) says the
      missing person's name and does not say "invitation sent"; when the only person has no address, the name is said too;
      on an ended meeting it says `pastDateSavedNoInvite`.
- [ ] S33-10 — Pressing Save twice sends one request. After a meeting with no attendees is saved, the notice that no
      invitation went shows once (R3 [K30], S39-26).
- [ ] S33-11 — (behaviour) The edit and detail pages open with the new script and save.
- [ ] S33-12 — A create with one skipped person shows the name, and the browser moves to the detail page only after the
      message is confirmed.

**Failure paths.** A mail error undoes no write. A person who is already an attendee is skipped. A person who adds
themself gets no mail.

**Tests.** Handler tests with the real mailer, HTTP tests, a real-Mongo concurrency test (the order is forced with
`CallHook.cs`), `frontend/Diten.Web/tests/meetings-invite-outcome.test.js` (new). Sabotage: (a) the mail call on add is
removed → S33-1; (b) the invitation goes to all requested people instead of the newly added → S33-1; (c) the skipped ones
are not put in the response → S33-2; (d) the screen's "nobody skipped" condition is removed → S33-2; (e) the screen's
`Failed` branch is removed → S33-3 (full error); (f) "`Failed` is false" is taken out of the "invitation sent" condition →
S33-3 (partial error); (g) the end check on create is removed → S33-4; (h) the end check on add is removed → S33-4;
(i) the end check on change is removed → S33-5 (past to past); (j) the condition looks only at the new end → S33-5 (future
to past); (k) the condition looks only at the old end → S33-5 (past to future); (l) the duplicate-key catch in the
repository is removed → S33-6; (m) the permission of the search endpoint is removed → S33-7 (403); (n) the permission is
again only `create` → S33-7 (only `update`); (o) the 201 condition is removed → S33-8; (p) the server does not work out
the people whose address is not found → S33-9; (q) the screen's "no unresolved address" condition is removed → S33-9;
(r) the double-click lock is removed → S33-10; (s) `Sent` is taken out of the "invitation sent" condition → S33-10 (no
attendees); (t) the create or add check treats the end instant as not ended → S33-4; (u) the page moves on without waiting
for the confirmation → S33-12.

**Existing tests that break.** `AddMeetingAttendeesHandler` takes the mailer, the type repository and a clock:
`MeetingCommandHandlerTests.cs:527@cd77542f7`. `CreateMeetingHandler` takes a clock (eight places):
`MeetingCommandHandlerTests.cs:39`, `MeetingCommandHandlerTests.cs:48`, `MeetingFollowUpCarryMongoTests.cs:190`,
`MeetingHttpTests.cs:222`, `MeetingInvitationTests.cs:348@cd77542f7`, `MeetingSeriesAccessSweepMongoTests.cs:472`,
`MeetingSeriesSweepEndToEndMongoTests.cs:237`, `MeetingTwoUserFlowMongoTests.cs:452`. `UpdateMeetingHandler` takes a clock
(seven places): `MeetingCommandHandlerTests.cs:50`, `MeetingHttpTests.cs:230`, `MeetingInvitationTests.cs:35`,
`MeetingReadVersionRaceMongoTests.cs:133`, `MeetingTwoUserFlowMongoTests.cs:163`, `MeetingTwoUserFlowMongoTests.cs:322`,
`MeetingTwoUserFlowMongoTests.cs:406`. The test double of the attendee repository implements the new path:
`MeetingS2TestDoubles.cs:91`. As long as the mail sender's contract does not change, `MeetingS2TestDoubles.cs:432` does not
change. No test was seen to break by behaviour.

**Depends on:** S29, S31; S28-10. **R3:** the screen half also follows S52 and S39, and waits for the S43 decision under the delay rule of "R3 sırası" (§24.7). **Evidence:** E5. **Estimate:** 5.5–9 / 7–9.5 hours.

**Known limits.** The cancel mail also goes for a past meeting. An update of time or place, a cancel, a removal and a
change of organizer answer with no body, so the screen cannot say that their mail did not go; the badge on the detail page
shows only a mail that was queued and failed for good. There is no resend button. A cancelled meeting cannot be
opened again with the same data; it is only said *(R3, S43 [K10]: this limit goes once S43 is in force)*. In a late series generation no invitation goes for an occurrence that
has already ended. §3's condition that the organizer is reassigned before the meeting starts is not part of this slice.

### 24.37 S34 — Follow-up keeps the people

**Status: draft / not approved.** A proposal of this revision, settled by its approval.

**What the user gets.** A follow-up meeting is created with the people of the previous one.

**Behaviour.** The dialog (its request at `follow-up-dialog.js:90-93`, its message at
`follow-up-dialog.js:103-106`) sends **all** of the source's attendees in `attendeeUserIds`
(including those who declined) and says so in one sentence; it follows the invitation result rule (§24.6). The person who
opens it is written as `Accepted` by the S28 rule. The request goes while the dialog is open (inside `preConfirm`); the
dialog closes only on 201 (with a warning, the page moves only after the warning is confirmed, §24.6), stays filled on 200
and on an error, and the warning of a 200 or an error shows inside the dialog
(`follow-up-dialog.js:62`, `follow-up-dialog.js:83`). From S34 the dialog sends the source's
attendees. It still never sends the request S28-8 describes: a scheduler who is not a party of the source is not on the
list it sends.

**Files / areas.** `Meetings/follow-up-dialog.js`, `Meetings/form.js`, `Meetings/invite-outcome.js` (S33),
`MeetingModels.cs`, `MeetingFollowUpCommandHandlers.cs`, `Views/Meetings/_IndexL10n.cshtml`, `MeetingsIndex.*.resx`,
`frontend/Diten.Web/tests/meetings-follow-up.test.js`.

**Contract.** The request fields are today's. `ScheduleFollowUpMeetingResultDto` (`MeetingModels.cs:484`) gets fields:
`InviteDelivery`, `SkippedAttendees` (passed on from the create response; empty when the link already exists). Status
codes do not change: new 201, existing 200. When the two new fields are empty (null) they are **not written** to the JSON
(`JsonIgnore(WhenWritingNull)`, like `CarriedAgendaItemCount`; Platform has no general setting that skips empty fields, so
a field without the attribute is written as `null`): the 409 `MEETING_FOLLOW_UP_CONFLICT` body still carries only
`meetingId` (S28-10). The other new response fields of the nine slices do not have this problem: this is the only error
response that carries data. In the responses that get a new field, the only test that counts fields is the one below.

**Permissions.** Unchanged (`platform.meetings.create`). **Tenant isolation.** 404 when the source cannot be viewed (S28);
the carried ids pass the tenant's eligibility filter.
**L10n.** `followUpAttendeesCarried`, `meetingAlreadyExists`, `openExistingMeeting`.

**Acceptance criteria**
- [ ] S34-1 — The dialog sends all five attendees of the source (including those who declined) in `attendeeUserIds`.
- [ ] S34-2 — An inactive person is skipped and the meeting is created; the response carries the skipped one, the screen
      says the name, and the browser moves on only after the message is confirmed.
- [ ] S34-3 — When a cancelled follow-up is opened again with the same title and time, a warning shows, "scheduled" does
      not show, the page does not change and the dialog stays filled; the same for a follow-up whose time changed.
- [ ] S34-4 — A mail error or a missing address is carried in the response and said with the name.
- [ ] S34-5 — (behaviour) An attendee opens the follow-up of a meeting whose five people are eligible: five rows; the
      opener's and the organizer's are `Accepted`, three are pending; the four people other than the opener are mailed.

**Failure paths.** When the source is cancelled or cannot be viewed, today's S28 answers.

**Tests.** A JS dialog test and a real-Mongo handler test. Sabotage: (a) the dialog sends an empty list → S34-1 red;
(b) the dialog filters out those who declined → S34-1; (c) the 201 condition is removed → S34-3; (d) the request is sent
after the dialog has closed → S34-3; (e) the handler does not pass on the skipped ones and the delivery result → S34-2 and
S34-4 (server); (f) the dialog does not show these two fields → S34-2 and S34-4 (screen); (g) the rule that an empty field
is not written is removed → `MeetingFollowUpHttpMongoTests.cs:123` red; (h) the dialog moves on without the confirmation →
S34-2. That test stays green **unchanged**.

**Existing tests that break.** `tests/meetings-follow-up.test.js`: the fake response has no `status`
(`meetings-follow-up.test.js:34-36`); the fake dialog does not await the `preConfirm` result
(`meetings-follow-up.test.js:56`), an `await` is added; the two tests at `meetings-follow-up.test.js:85` and `meetings-follow-up.test.js:109` expect the success message, so
`status: 201` is added to the fake response and the expected texts do not change; the test also loads
`Meetings/invite-outcome.js`. The other tests that load this dialog do not run `preConfirm` (read).

**Depends on:** S33; S28. **Evidence:** E5. **Estimate:** 2–3 / 2–3 * hours (\* the reviewer gave no number; the author's
is written).

**Known limits.** People cannot be picked or removed in the dialog; location, description and title suffix are not carried.
An opener who is not the organizer cannot add people afterwards.

### 24.38 S35 — Ask again when the time changes

**Status: draft / not approved.** Owner decision 2, ledger item 138 (a past end) and the audit deferral (§24.41).

**What the user gets.** When the time changes, responses are asked for again; when only the place changes, they stay.

**Behaviour.** By the kind of change (the update path is `MeetingCommandHandlers.cs:298-318`, the attendee line of the
calendar file `MeetingIcsBuilder.cs:100-101`):

| What changed | Response in the system | The reader's own line in the calendar file | Mail |
|---|---|---|---|
| Start or end | pending, for everyone except the organizer and the person who made the change | by the row after the reset: `NEEDS-ACTION`, `RSVP=TRUE` for a reset row; the organizer's row is not reset, so their recorded response and `RSVP=FALSE` | goes (by the S33 rule) |
| Location only | stays | for a person who answered, the recorded response and `RSVP=FALSE`; for one who did not, `NEEDS-ACTION` and `RSVP=TRUE` | goes |
| Title, description or type only | stays | — | does not go |

**One file per reader; no one's answer travels to another person.** From S35 the mailer builds the change file for each
recipient (one call per recipient; `MeetingInviteMailer.cs:163-166`, `MeetingIcsBuilder.cs:98-102`) with one timestamp
for the whole operation: **only the reader's own line follows the
table above; every other line is written as today.** The person who makes the change gets no mail and, as today, has no line
(`MeetingInviteMailer.cs:131-135`). Invite and cancel files do not change. This is a proposal of this revision.
The files are built from what was written: the attendee rows are read again after the commit
(`MeetingCommandHandlers.cs:317-318`), and the meeting carries the new times and version.

**No reset when the new end is in the past (§24.6 rule 11; owner, ledger item 138; an exception to decision 2).** The
responses stay; the mail goes or not by the S33 rule, and if it goes, the reader's own line is written as on a
location-only change.

When there is a reset (start or end changed and the new end is not in the past), the meeting and the responses are
written in one Platform transaction and the mail goes afterwards. Any other edit writes as today, without a transaction, so
a change of place or title does not depend on it (a proposal). The body puts the read version back before each attempt, as
publish does (`ReadVersionSnapshot`). The form says how many people will
be asked again: the organizer and (when `MyInvitationResponse` is filled) the person who has the form open are not counted
among the attendees; when the number is 0 the sentence does not show. The past-end check on the form uses the browser
clock; the server has the last word.

**Files / areas.** `MeetingCommandHandlers.cs`, `IMeetingRepositories.cs`, `MeetingRepositories.cs`,
`MeetingIcsBuilder.cs`, `MeetingInviteMailer.cs`, `MeetingModels.cs` (the reason code), `Meetings/api.js`,
`Meetings/form.js`, `Views/Meetings/_IndexL10n.cshtml`, `MeetingsIndex.*.resx`, `MeetingS2TestDoubles.cs`,
`frontend/Diten.Web/tests/meetings-reset-notice.test.js` (new) and tests.

**Contract.** Request and response do not change. One new answer of `PUT meetings/{id}`: **503
`MEETING_WRITE_NOT_CONFIRMED`**, only for a change that resets responses (§24.6 rules 4 and 12). **Permissions.** The S30 rule. **Tenant isolation.** The bulk reset
query is scoped by `TenantId` and the meeting id.
**L10n.** `responsesWillReset`, `errorWriteNotConfirmed`.

**Acceptance criteria**
- [ ] S35-1 — When the time changes, two `Accepted` rows and one `Declined` row become pending and the invite card comes
      back; the organizer's row does not change. In the file sent to a person who had accepted, their own line is
      `PARTSTAT=NEEDS-ACTION` and `RSVP=TRUE`, and the file carries the new start, end and `SEQUENCE`.
- [ ] S35-2 — When only the location changes, the responses stay; in the file sent to a person who accepted, their own
      line carries `PARTSTAT=ACCEPTED` and `RSVP=FALSE` and every other line `PARTSTAT=NEEDS-ACTION`.
- [ ] S35-3 — On a version conflict (409) no response is reset and no mail goes.
- [ ] S35-4 — When a `manage-all` holder makes the change, their own response is not reset either; the organizer's is kept
      too. In the file the organizer receives, their own line is `PARTSTAT=ACCEPTED`, `RSVP=FALSE`; no mail goes to the
      person who made the change.
- [ ] S35-5 — (by hand) the report says whether Outlook and Gmail ask again on a location change.
- [ ] S35-6 — A reset changes no response row of another tenant (a row is seeded in the other tenant **with the same meeting
      id**).
- [ ] S35-7 — When an error is forced during the reset, the meeting and the responses stay as before and no mail goes
      (`CallHook.cs`; example use `MeetingReadVersionRaceMongoTests.cs:250-251`).
- [ ] S35-8 — When the time is corrected so that the new end is in the past, the responses stay (fixed clock).
- [ ] S35-9 — When the time is changed on the form, the number of people to be asked again is written; it is not written
      when only the location changes, when the new end is in the past or when the number is 0. The number includes neither
      the organizer nor the person who has the form open (measured while that person is an attendee who is not the
      organizer).
- [ ] S35-10 — With a transaction executor that throws `PlatformTransactionUnavailableException`, a time change answers
      503 `MEETING_WRITE_NOT_CONFIRMED`, no mail goes and the screen shows `errorWriteNotConfirmed`; a location-only change
      with the same executor answers 200.
- [ ] S35-11 — When the reset fails with a write conflict on the first attempt (forced with `CallHook.cs`), the second
      attempt answers 200, the responses are reset and the mail goes once.
- [ ] S35-12 — With a person who has a recorded response among the recipients, the invite file and the cancel file are as
      today, and all change files of one operation carry the same `DTSTAMP` (a test clock that advances at least one
      second at every read; the mailer takes an optional `TimeProvider`).

**Failure paths.** The transaction throws `PlatformTransactionUnavailableException` in three cases: the deployment has no
transactions (`PlatformTransactionExecutor.cs:30-39`, or the first write inside the body fails, `:58-63`); the body still
meets a write conflict or another database error on its last of three attempts (`:50-63`); the commit result cannot be
established after three tries (`:79-91`). `UpdateMeetingHandler` catches it around `ExecuteAsync` and answers 503
`MEETING_WRITE_NOT_CONFIRMED`; no mail goes. In the first two cases the meeting and the responses stay as before; in the
third the change may have been saved, so the text does not say "not saved". **Known limit:** three failures of the
executor do not become that exception and stay 500, with no mail (the executor is not changed): opening the session
(`PlatformTransactionExecutor.cs:28`), a commit error without the `UnknownTransactionCommitResult` label (`:75-91`) and a
failing abort (`:99-107`). Any other exception stays a 500 too.

**Tests.** A real-Mongo transaction test, `.ics` tests and a form test. Sabotage: (a) the reset is removed → S35-1 red;
(b) carrying the response into the file is removed → S35-2; (c) the reset is done outside the transaction, **before** the
meeting write → S35-3; (d) the reset is done outside the transaction, **after** the write → S35-7; (e) the exception for
the person who makes the change is removed → S35-4; (f) the organizer's exception is removed → S35-4; (g) a location change
is added to the reset condition → S35-2; (h) the tenant filter is removed from the bulk query → S35-6; (i) the past-end
condition is removed → S35-8; (j) the form's "location only" or past condition is removed → S35-9; (k) the organizer or
the person who has the form open is not subtracted from the number → S35-9; (l) the catch of the transaction exception is
removed → S35-10 (500); (m) the transaction is used for every edit → S35-10 (the location-only change); (n) the recorded
responses are written on every line, not only on the reader's → S35-2; (o) the organizer's own line is written as
`NEEDS-ACTION` whatever their row → S35-4; (p) the sentence is written when the number is 0 → S35-9; (q) the files are
built from the rows or the meeting read before the write → S35-1; (r) the read version is not put back before an attempt
→ S35-11 (409); (s) a recorded response is written into the invite or cancel file → S35-12; (t) each recipient's file
takes its own timestamp → S35-12.

**Existing tests that break.** The test double of the attendee repository implements the bulk reset path
(`MeetingS2TestDoubles.cs:91`). `UpdateMeetingHandler` takes a transaction executor, so hand-built places are adapted:
`MeetingCommandHandlerTests.cs:50`, `MeetingHttpTests.cs:230`, `MeetingInvitationTests.cs:35`,
`MeetingReadVersionRaceMongoTests.cs:133`, `MeetingTwoUserFlowMongoTests.cs:163`, `MeetingTwoUserFlowMongoTests.cs:322`,
`MeetingTwoUserFlowMongoTests.cs:406`. `MeetingIcsBuilderTests.cs:78-115` expects `TRUE` on invite and cancel; both stay
`TRUE`. The test that expects the same file for the organizer and for another invitee
(`MeetingInviteMailerOrganizerVariantTests.cs:101`) stays green: its rows are pending, so both files are equal.

**Depends on:** S29, S31, S33; the environment prerequisite of §24.26 (c). **Evidence:** E4. **Estimate:** 3–5 / 4–6 hours
(without what the two reviews added, §24.7).

**Known limits.** A response given from an old mail to the new time is not told apart. A person who is asked again does not
see the meeting in the timesheet suggestion until they answer: the suggestion reads only `Accepted` rows
(`MeetingGatewayAdapter.cs:25-29`). A time change is not written to the audit record (until S15). The past-end exception is
the owner's decision (ledger item 138). In this version the file also carries the other recipients' lines (name and address),
and each of them reads `NEEDS-ACTION` whatever that person answered. If a commit result cannot be established, the change may be
saved while no mail went; saving the same time again sends nothing. A change mail that does not go is not said on screen
(§24.36).

### 24.39 S36 — Publish saves first; no early or empty minutes

**Status: draft / not approved.** Owner decision 13 (§24.41); the empty-minutes rule is a proposal of this revision,
settled by its approval.

**What the user gets.** "Publish" publishes what is on the screen; minutes of a meeting that has not started and empty
minutes are not published.

**Behaviour.** The places are `minutes-editor.js:303-315` (publish), `minutes-editor.js:287` (the decision rows of the
request) and `MinutesCommandHandlers.cs:252-282` (the publish handler). The screen saves first and publishes the version the save returned; a publisher without the
write right publishes the saved draft. The server refuses a publish before the meeting has started, and when decisions and
attendance marks are **both** empty; a correction cannot be empty either. The screen sends no request when it is empty;
with no draft at all, "Save draft" does not create an empty record; emptying an existing draft and saving it is allowed. A
row with a decider selected and empty text stops the save and is shown; a completely empty row is dropped as today.

**Files / areas.** `MinutesCommandHandlers.cs`, `MeetingModels.cs`, `Meetings/minutes-editor.js`, `Meetings/api.js`,
`Views/Meetings/_IndexL10n.cshtml`, `Views/Meetings/MinutesEditor/_IndexL10n.cshtml`, `MeetingsIndex.*.resx`,
`MinutesEditorIndex.*.resx`, tests; with permission `TimeEntry/TimesheetNotificationHttpMongoTests.cs`.

**Contract.** Request and response do not change *(R4: the decision row carries its link, §24.56; empty minutes also count the note, §24.57 P2)*. Order of `POST /{id}/minutes/publish`: view 404, cancelled 409, not
started 409 `MEETING_MINUTES_NOT_STARTED`, no draft 400
`MEETING_MINUTES_EMPTY`, published 409, empty 400 `MEETING_MINUTES_EMPTY`, version 409. The correction endpoint: reason
400, foreign person 400, decision without text 400, not published 409, then empty 400. The clock comes from `TimeProvider`
(`Diten.Platform.API/Program.cs:208`).

**Permissions.** Unchanged (`minutes-write`, `minutes-publish`). **Tenant isolation.** Unchanged; the S28 view rule.
**L10n.** `errorMinutesNotStarted`, `errorMinutesEmpty`, `errorDecisionTextMissing`.

**Acceptance criteria**
- [ ] S36-1 — A decision typed without saving is in the published version; also when there was no draft at all.
- [ ] S36-2 — When the save succeeds and the publish gets 409, the draft stays and the reason shows; when the save gets
      409, no publish request goes. "Draft saved" is written only if the save happened.
- [ ] S36-3 — One minute before the start 409, at the start instant 200; a refused meeting stays `Scheduled`.
- [ ] S36-4 — A publisher without the write right publishes the saved draft; no save request goes.
- [ ] S36-5 — No request goes from an empty screen; an empty publish sent directly to the endpoint gets 400, the meeting
      stays `Scheduled`, and edit and cancel work. An empty correction gets 400 and no new version is created. Minutes with
      attendance marks only are published.
- [ ] S36-6 — A decision row without text stops the save; an existing draft can be emptied and saved.
- [ ] S36-7 — When the minutes screen cannot read the meeting or the minutes, it shows `errorMeetingNotFound` for a 404
      and `errorUnavailable` for a 503 without a reason code.

**Failure paths.** The order above; a refused request writes nothing. The minutes screen's panel for a failed read
(`Meetings/minutes-editor.js:256-260`) follows the sentence rule of S31 (§24.34), so "not found" is said
only for a 404. **Not changed here:** publish and correct do not get the catch of §24.6 rule 12; in this version, when
their Platform transaction cannot run, they answer 500 and the screen shows the general error; a publish
whose commit could not be confirmed may have gone through.

**Tests.** Handler, real-Mongo and JS tests. Sabotage: (a) the start check is removed → S36-3 red; (b) the server's
publish-emptiness check is removed → S36-5 (empty publish); (c) the correction-emptiness check is removed → S36-5 (empty
correction); (d) the save step is removed → S36-1; (e) the textless-decision check is removed → S36-6; (f) the screen's
empty-request guard is removed → S36-5 (no request goes); (g) the save step is not skipped for a caller without the write
right → S36-4; (h) the publish request is still sent after a refused save → S36-2; (i) the empty guard is applied to every
save (an existing draft cannot be emptied) → S36-6; (j) the panel says "not found" for every failed read → S36-7; (k) the panel shows `errorOccurred` for a 503
without a code → S36-7.

**Existing tests that break** (read, not run):
- `MinutesCommandHandlerTests.cs:174`, `MinutesCommandHandlerTests.cs:226`, `MinutesCommandHandlerTests.cs:243`,
  `MinutesCommandHandlerTests.cs:285`, `MinutesCommandHandlerTests.cs:316` — their draft is empty (in the last one
  the empty 400 comes before the version 409).
- `MeetingReadVersionRaceMongoTests.cs:147`, `MeetingReadVersionRaceMongoTests.cs:168`,
  `MeetingReadVersionRaceMongoTests.cs:218`, `MeetingReadVersionRaceMongoTests.cs:243`,
  `MeetingReadVersionRaceMongoTests.cs:270`, `MeetingReadVersionRaceMongoTests.cs:302` — the meeting is three days ahead;
  four of them are also empty.
- `MeetingWriteMatrixHttpMongoTests.cs:182` — **new (an S28 test):** in the `PublishMinutes` rows the meeting is in 2031;
  the organizer, attendee and `read-all` rows get 409. So does the platform-actor row that uses the same meeting
  (`MeetingWriteMatrixHandlerMongoTests.cs:34`).
- `TimesheetNotificationHttpMongoTests.cs:311` — the meeting it publishes starts after the test's clock
  (`TimesheetNotificationHttpMongoTests.cs:454-457`, `TimesheetNotificationHttpMongoTests.cs:467`).
  **Another module's test** (§24.42 permission 2, given: only this file).

The fix is in the set-up only (a decision is added, the meeting time is put in the past); the expected codes do not change.
The two places that build the publish handler by hand take a clock: `MinutesCommandHandlerTests.cs:85`,
`MeetingReadVersionRaceMongoTests.cs:126`.

**Depends on:** S30; §24.42 permission 2 (given). **Evidence:** E5 + persistence L3. **Estimate:** 3–5 / 3–5 hours.

**Known limits.** No mandatory attendance (S16). No unsaved-change warning. A task that requires a review meeting cannot be
opened before the meeting starts. In this version a publish or correct whose transaction fails answers 500 (Failure paths), on two
conditions: the environment measurement of §24.26 (c) is made before go-live even if S35 leaves the release, and a later
slice adds the same catch (§24.6 rule 12) to `PublishMinutesHandler` and `CorrectPublishedMinutesHandler`.

### 24.40 S37 — Correct published minutes (small form)

**R4:** §24.56 ve §24.57 bu bölümü tamamlar; çelişkide onlar geçerlidir.

**Status: draft / not approved.** A proposal of this revision, settled by its approval.

**What the user gets.** "Correct" changes the published content, as a new version.

**Behaviour.** "Correct" opens the fields (`minutes-editor.js:317-350`); decision text, decider and attendance change;
decisions are
added **at the end**; an existing decision is not deleted and the order does not change (the task link is matched by order,
`MinutesCommandHandlers.cs:28`). A row added in this correction and not yet sent is different: it has its delete button,
and one that is completely empty is dropped when the correction is sent; one with a decider and no text stops the send
(S36). The reason is required. Cancelling returns to the published version. **Correction mode
needs only `minutes-publish`:** even without `minutes-write`, attendance, decision text, decider and "add decision" open
(the write right does not close them here: `minutes-editor.js:93`, `minutes-editor.js:102`, `minutes-editor.js:138`). In
this mode there are no "Save draft" and "Publish" buttons; the correction is sent with the existing `publishCorrection`
dialog.

**Files / areas.** `Meetings/minutes-editor.js`, `Views/Meetings/MinutesEditor/Index.cshtml`,
`Views/Meetings/MinutesEditor/_Decisions.cshtml`, `Views/Meetings/MinutesEditor/_IndexL10n.cshtml`,
`MinutesEditorIndex.*.resx`, `frontend/Diten.Web/tests/minutes-editor-correct.test.js` (new).

**Contract.** `POST /{id}/minutes/correct` 201, a new version. *(R4: the request gains fields and the server gains refusals, §24.56 and §24.57.)* **Permissions.** Unchanged
(`minutes-publish`). **Tenant isolation.** Unchanged.
**L10n.** `correctMode`, `correctCancel`, `correctDecisionRequired`, `correctNothingChanged`.

**Acceptance criteria**
- [ ] S37-1 — (behaviour) A decision whose text changed has the new text in version 2; version 1 stays the same; the task
      linked to the decision is on the same decision.
- [ ] S37-2 — In correction mode a decision of the published version has no delete button; a row added in this correction
      has one and can be removed.
- [ ] S37-3 — No request goes when a published decision is emptied, when an added row has a decider and no text, without
      a reason, or when nothing changed; a completely empty added row is dropped from the request.
- [ ] S37-4 — After cancelling, the screen returns to the published version; a caller without the publish right has no
      button.
- [ ] S37-5 — A person who holds only `minutes-publish` can change the fields in correction mode and send the correction;
      "Save draft" and "Publish" do not show in this mode.

**Failure paths.** A server refusal shows on screen with its reason; the typed values stay.

**Tests.** A JS screen test. Sabotage: (a) the empty-text check is removed → S37-3 red; (b) the change check is removed →
S37-3; (c) hiding the delete button is removed → S37-2; (d) the reason condition is removed → S37-3; (e) restoring on
cancel is removed → S37-4; (f) the publish-right condition is removed → S37-4; (g) the field lock in this mode still looks
at the write right → S37-5; (h) the save and publish buttons are left in this mode → S37-5; (i) added rows get no delete button → S37-2; (j) a
completely empty added row is treated as an emptied decision → S37-3.

**Existing tests that break.** None seen: `tests/minutes-editor-lock.test.js` does not press the correct button.

**Depends on:** S36. **Evidence:** E4 + persistence L3. **Estimate:** 2–4 / 2–4 * hours (\* the reviewer gave no number; the
author's is written).

**Known limits.** No deleting or reordering of published decisions. *(R4: the version check and the merge of two corrections are in §24.57 P1.)*

### 24.41 Owner decisions and sources for the 10 January 2027 release (S29 to S37)

**Sources** (read; cited as path@commit).

| Source | What it gives |
|---|---|
| `docs/roadmap/plans/four-modules-2027-01-10-work-ledger.md:413-415@3c854ca08` (item 103; branch `chore/ct/mg-ct-02`) | The owner accepted the recommendations of decisions 2 to 14, among them the seven meeting decisions and the audit deferral («Hepsini kabul ediyorum», "I accept all of them", 25 December 2026). |
| `docs/roadmap/plans/four-modules-2027-01-10-work-ledger.md:454@e27214579` (item 138; same branch) | The later answers a to d («önerilerine katılıyorum», "I agree with your recommendations", 25 December 2026). |
| `docs/records/audits/2026-12/mod-0357-owner-permissions-2026-12-25.md@2c8c6187b` | The four permissions (answers c and d), written by the owner directly in the CT · Toplantılar conversation. |
| `execution/domains/management-governance/work-packs/meetings/JANUARY-2027-SCOPE-DRAFT.md@7e8eb6b63` (version 6, sha256 `d54101c5…`; branch `chore/ct/mg-ct-02`) | The scope draft. Version 6 was not reviewed by itself; the review records looked at are KOŞULLU. |
| `execution/domains/platform-shared-services/module-packs/MOD-0024-task-engine-create-runtime.md@fc1e55e2c` §23 and §24, and `execution/domains/human-capital-management/module-packs/MOD-0280-FU01-time-entry-weekly-timesheet.md@fc1e55e2c` §5.6 | The time-zone contract S29 reads (sha256 `a8cbf441…` and `a5180089…`). |
| `execution/domains/management-governance/work-packs/meetings/MOD-0357-PACK-ADDENDUM-2027-01.md@c9ee0ad01` (version 5, sha256 `ba33214d…`) | The text merged into this pack. The rules stand here; the addendum is kept as a record only. |
| Code | Product code read at `923e3ec7b`, test lines at `cd77542f7` (product code identical), both on `feature/mg/mod-0357-s28-completion`. |

**Owner decisions.** Only what items 103 and 138 of the work ledger say is decided.

| No | Decision | Source | What it changes |
|---|---|---|---|
| 1 | The organizer and a holder of "manage all meetings" change and cancel; the permission goes to the company administrator, and to others by hand. | item 103, decision (1) | S30, S31; R1-D11, R1-D15, §14 |
| 2 | When the time changes, the responses are reset; when only the place changes, they are not. | item 103, decision (2) | S35; §16 K5 |
| 3 | A meeting that has ended is entered with a warning; no invitation goes. | item 103, decision (3) | S33 |
| 4 | Four to six meeting types are typed in by hand, one of them "Genel toplantı" ("General meeting"). | item 103, decision (4) | no code; pre-live work (§24.43); §24.1 |
| 7 | A 15-minute reminder in the calendar; a daily digest later. | item 103, decision (7) | S29 (the reminder only) |
| 9 | The Meet link goes into the Location field now, with an "Open Meet" button; a separate field and link generation later. | item 103, decision (9) | S32 |
| 13 | Minutes of a meeting that has not started cannot be published; a draft is written. | item 103, decision (13) | S36 |
| — | The audit record of a time change is left for later. | item 103 | S35; R1-D12 |
| a | An invitee cannot remove themself from a meeting; they answer "I cannot attend". | item 138 | S30, S31 |
| b | When the corrected time lies in the past, the responses are not reset (an exception to decision 2). | item 138 | S35; §16 K5 |
| c | Three file permissions, for this work only: the MOD-0018 role screen dictionary (S30), one MOD-0280 test file (S36), the pending-invite counter in the work calendar (S31). **Given.** | item 138; permissions record | §24.42 rows 1 to 3 |
| d | `npm ci --ignore-scripts` once in each Meetings code folder, only from registry.npmjs.org and only the lock-file packages. **Given.** | item 138; permissions record | §24.42 row 4 |

These are **not** pack approval, and not permission to push, open a pull request, merge or go live. The approval of this
text, the push and the pull request are each asked for separately; code of S29 to S37 starts after this text has both
approvals. Putting off the reset (decision 2), the not-started check (decision 13) or the Meet button (decision 9) for
lack of time needs a separate owner approval (§24.7).

**Proposals of this revision** (not in the words of an owner decision; settled by the approval of this text and not asked
separately): the manage rule covers the attendee and agenda commands too, and **a platform actor can manage as it can
read with `read-all`** (S30); a response closes when the meeting ends (S31); the clickable link on the detail page (S32);
inviting an added person, widening the people search, and the organizer-change mail of an ended meeting going as today
(S33); the follow-up carrying the people (S34); the calendar file not asking again on a location change and the person who
changes the time keeping their own response (S35); the empty-minutes and textless-decision rules (S36); correction mode
(S37); **the organizer's time zone in the mail**, the mail going with the tenant's time when that zone cannot be read, and
turning off "propose new time" (S29); the name of the new permission key (S30). Added by the fixes of the review of
`dfa344a1…`: one end line for response, mail and reset (§24.6 rule 11); the new code `MEETING_WRITE_NOT_CONFIRMED` and
its text (rule 12, S35); the transaction only when responses are reset, and one calendar file per reader that carries no
other person's answer (S35); a warning is confirmed before the screen moves on (§24.6); the past-end warning on the create
form only (S33); added rows of a correction can be removed (S37); one sentence per failed read
(S31, S36).

**Labels of the January scope draft** (for tracing only; the slice numbers are the identifiers):

| Slice | Draft label |
|---|---|
| S29 | OC-03 |
| S30 | OC-01 |
| S31 | OC-02 |
| S32 | OC-10a |
| S33 | OC-04 |
| S34 | OC-11a |
| S35 | OC-06 |
| S36 | OC-13 |
| S37 | OC-14a |

**R3 karar soruları** (B1 §8). Buradaki "verildi" sözleri tek tek soruların yanıtıdır; paket onayı, kod, yeni sohbet, kuyruk, push, PR,
birleştirme ya da canlı izni değildir.

Yalnız bu parçanın soruları. Son sütundaki "Ek B §…" ve kalan Ek B satırları o belgededir.

**Bu parça için yanıtlanmış sayılanlar:** 2 (Oluştur ve Düzenle çizimi; sahip kabul etti, gezi kaydı) · 3 (sıra; S33'ün sunucu
yarısı yazıldığı için sorunun konusu kalmadı) · 5 (paralel kod; 28 Aralık, CT · 4Modul aktardı: «Gerekiyorsa 3-5 sohbet açsın.»).

| No | Soru | Sahip | İkinci onaylayan | Kule önerisi | Saat | Geçtiği yerler | "Hayır" gelirse |
|---|---|---|---|---|---|---|---|
| 4 | “Süre kalırsa” grubu şu olsun mu: "Tam ekran" düğmesi, tablodan iptal, bağlı kararı silerken sorma, "Daha fazla"nın açılıp kapanması (alanlar açık durur), S40, S47, S25 eki, S38 eki, çakışma sorusu, S46, S35 (onaylı pakettedir, ertelenmesi sizin sözünüzü ister), S49, S48, S50 P2, S44, S41 P2 ve S39'un kalan üç küçük parçası? S34 ve S37 şimdi kesilmeyip 31 Aralık'ta gerçek sürelerle bakılsın mı? (Son iki cümle CT · 4Modul'ün önerisidir; saat kaydı §17.) (S26 sizin açık sözünüz olmadan çıkmaz. S42 ve açılış listesi 27 Aralık'ta "mutlaka"ya geçti; S34 listede kalır. "Mutlaka" grubunun orta değeri, tahmin edilmeyen satırlar hariç, üç küçük parça "süre kalırsa"ya alınınca yaklaşık 108,8, alınmazsa 110,5 saattir; 90 saatlik sınırın 18,8–20,5 saat üstündedir; kesme kararı sizindir.) | verildi: evet (28 Aralık, CT · 4Modul aktardı; S35 dahil). Soru o günkü saatlerle soruldu; güncel saatler §24.7'dedir | — | Evet | 0 (yalnız sıra); çıkabilecek: 1,1–2,25 · 2–3 · 4,75–9 | §24.46.1; §24.7; §24.50 S39 dört parça (S39-5, S39-9, S39-15, S39-17, S39-19); S40, S42, S44, S46–S49 durum satırları; §24.7 | Yalnız sıra ve kesme cümleleri yeniden yazılır |
| 6a | Kişi kutusu açılınca, siz yazmadan, kendi şirketinizden en çok 20 kişi görünsün mü? | verildi (27 Aralık): evet, "mutlaka" | verildi (26 Aralık, aktarma; sözü Ek B §11 satır 15'te) | Yanıtlandı: evet | 2–3,5 (kaba) | §24.46.1; §24.7 sıra; §24.50 S39 kişi kutusu ve metin listesi, S39-27, S39-28, S39-29, S39-30; S41 arama, S41-9; §24.42 izin 14 ve 17; Ek B §8 (yorum 24 ve 30); §24.7; Ek B §10.6 A; Ek B §11 satır 15; "Sonra" 9 | — (yanıt "evet"). `.antigravity` izni gelmezse açılış listesinin kodu yazılmaz |
| 10 | İptal ettiğiniz ya da saatini değiştirdiğiniz toplantının yerine aynı bilgilerle yenisi açılabilsin mi? | verildi: evet (28 Aralık, CT · 4Modul aktardı: «Tamam, okey») | gerekli | Evet | 3,5–5 (+0,25–0,5) | §24.46.1; §24.7 S25 ve S33 satırları ile sıra; §24.52 S43; S46 "S43'e bağlılık" ve S46-8; S49 bağımlılığı; §24.54.1; §24.7 | S43 düşer; §24.54.1'in sağ sütunu yürürlüğe girmez; S33 dört durumuyla kalır; S25 bugünkü tekrar kuralını kullanır; S46'da köprü iptal edilmiş toplantı sonucunu 409 ile reddeder ve eski bağı kaldırmaz |
| 17 | Kişi, tür ve seri her seferinde aynı biçimde çıkarılıp yeniden eklenebilsin mi? (İlk yarı mutlaka, ikinci yarı süre kalırsa; geçiş ve geri dönüş koşulları iş metnindedir ve onaydan önce ikinci onaylayana yazılır.) | verildi: evet (28 Aralık, CT · 4Modul aktardı: «Tabii düzelsin bu.») | gerekli, bekliyor | Evet | P1 3,25–5 (+0,25–0,5); P2 2–3 (+0,25–0,5) | §24.7; §24.53 S50 (S50-1–S50-8); §24.54.4; §24.42 izin 13; Ek B §11 satır 10 | S50 düşer; bu satırlar yürürlüğe girmez |
| 18 | Liste sunucudan sayfa sayfa gelsin; bitiş yaklaşık bir gün kaysın mı? (Türler ve Seriler kısa listedir, bugünkü gibi kalır.) | verildi: evet (28 Aralık, CT · 4Modul aktardı: «Okey»; bitişin bir gün kayması dahil) | sayıların kapsamı için bilgi; P2'nin denetim kaydı için yanıt gerekli | Evet | +11–18,5 (orta 14,75) | §24.46.1; §26 DL-53; §24.7; §24.49 S53, S38; §24.54.6; §24.7 | S38'in liste kısmı yazılamaz; liste kuralı için başka yol sorulur |
| 21 | Tablodan davete "Kabul Et / Reddet" ile yanıt verilsin, "yanıtımı bekleyenler" süzülsün ve çakışma (tabloda, listede, ayrıntıda) sorulsun mu? | verildi: evet (28 Aralık, CT · 4Modul aktardı); "Yanıtımı bekleyenler" süzgeci liste açılışında kapalı gelir | — | Evet (tablo ve süzgeç mutlaka; çakışma sorusu süre kalırsa) | 3,5–5; çakışma sorusu 1–1,5 | §24.46.1; §24.7 sıra; §24.48 S38 tablodan yanıt, S38-17, S38-18, S38-23, S38-28–S38-31; S48-7, S48-11; S42 çakışma sorusu, S42-13; §24.7 | Bu satırlar ve düğmeler düşer |
| 23 | Süzgeçte seçilen son gün takvimde de dahil olsun mu? | verildi: evet (28 Aralık, CT · 4Modul aktardı) | — | Evet | ayrıca ölçülmedi (S38'in içinde) | §24.48 S38-16 | Takvim bugünkü kuralında kalır; aynı süzgeç iki görünümde farklı sonuç verebilir |
| 30 | Katılımcı eklemeden kaydedince bir kez "davet gitmedi" bildirimi çıksın mı? | verildi: evet (28 Aralık, CT · 4Modul aktardı) | — | Evet | 0,25–0,5 (kaba) | §24.50 S39, S39-26; §24.54.5 S33-10 | Bu satırlar düşer |
| 31 | Geçmiş günler takvimde kapalı olsun, yapılmış toplantı "Bu toplantı zaten yapıldı" anahtarıyla mı yazılsın? | verildi, **koşullu** (28 Aralık, CT · 4Modul aktardı): geçmiş toplantı katılımcısı, notu ve tutanağıyla girilebilirse evet. Koşul B1 S39-33–S39-39'dadır | — | Evet | +2–3,5 (kaba; §24.7 toplamındadır) | §24.50 S39 "Geçmiş gün" | Onaylı paketteki uyarı kalır; geçmiş gün sorusuz seçilir |
| 32 | İki görünüm için yazılı istisna verilsin mi: simgesiz açıklama kutusu ve telefonda altta ikinci Vazgeç/Kaydet? | verildi: evet (28 Aralık, CT · 4Modul aktardı) | — | Evet | 0 | §24.50 S39 istisna, S39-7 | İkisi de standart kalıpla yapılır |
| 34 | Tutanak bekleyen eski toplantılar en üstte dursun mu? | verildi: evet (28 Aralık, CT · 4Modul aktardı) | — | Evet (yapılacak iş öne çıkar; taslakta böyle çizili) | 0 (yalnız sıra) | §24.48 S38 açılış görünümü, S38-2, Known limits | Sıra yeniden konuşulur; S38-2 ve sıra satırları yeniden yazılır |
| 35 | Takvim, listenin açılış Durum süzgecini uygulamasın mı? (Uygularsa geçmiş günlerde tamamlanmış toplantılar görünmez.) | verildi: evet (28 Aralık, CT · 4Modul aktardı) | — | Evet | ayrıca ölçülmedi (S38'in liste eklerinin içinde) | §24.48 S38 takvim satırı, S38-16, S38-43 | Takvim de açılış süzgecini uygular (taslaktaki gibi); S38-43 ve sabotaj zz düşer, S38-16'nın Durum ayrımı kalkar |
| 36 | Üç önerimiz uygun mu: "Katılımcıyım" sütunu kapalı başlasın; Düzenleyen baş harf dairesiyle yazılsın; Türler ve Seriler listelerinde de "Görünümü Kaydet" olsun? | verildi: evet (28 Aralık, CT · 4Modul aktardı): «Golden'da zaten böyle olmalı.» | — | Evet | ayrıca ölçülmedi (S38'in liste eklerinin içinde) | §24.48 S38 sütunlar, S38-36, S38-39, S38-42 | Reddedilen parça düşer: "Katılımcıyım" açık başlar; yalnız ad yazılır; Türler ve Seriler için ortak listenin zorunlu düğme kuralıyla birlikte yeniden konuşulur |
| 37a | "Ne" kartında açıklama, Açıklama kutusunda yeni örnek yazı olsun mu? (37'nin Düzenle'deki Gündem kartı yarısı kalan Ek B'dedir.) | verildi: evet (28 Aralık, CT · 4Modul aktardı) | — | Evet | S39'un içinde (ayrıca ölçülmedi) | §24.50 S39 kart açıklamaları, S39-32 | İki metin yazılmaz; S39-32 ve sabotaj (nn) düşer |
| 29a | Bu parçayı (B1) onaylıyor musunuz? (Bağımsız incelemeden sonra sorulur.) | gerekli | — | Evet | §24.7 | bütün belge | Hiçbir yeni iş yazılmaz; onaylı paket sürer |

21'in çakışma sorusu yarısı ve 4'ün saydığı işler (S39'un dört küçük parçası dışında) yalnız söz için buradadır; kodları bu
parçada değildir. [K6a] yanıtlandı, kural metninin izni (14) ayrıdır.

**İkinci onaylayana giden üç konu:** [K10] (S43), [K17] (S50 P1; geçiş ve geri dönüş koşulları onaydan önce ona yazılır) ve [K18]'in
P2'si (dışa aktarma denetim kaydına girsin mi).
[K6a]'nın sözü 26 Aralık'ta geldi (CT · 4Modul aktardı).

**R3 önerileri** (B1 §8.1; bu sürüm onaylanırsa geçerlidir).

| No | Öneri |
|---|---|
| Ö3 | Rapor CSV'sinde saat şirket saatidir, kişi adı yazılmaz |
| Ö4 | Gündem maddesi silinmeden önce onay sorulur |
| Ö5 | Tutanağı hiç yazılmamış eski toplantılar "Tutanak bekliyor" görünür; listenin açılış süzgecine girerler, bildirim gitmez |
| Ö6 | Menüde Toplantılar tek giriş olur |

### 24.42 Permissions in other modules (XMC-001) for S29 to S37

| No | Place | Why | Slice | State |
|---|---|---|---|---|
| 1 | Authorization (MOD-0018) role screen: `frontend/Diten.Web/Views/Governance/RoleAssignments/_IndexL10n.cshtml` and the `RoleAssignmentsIndex` resx (7 languages) | the name of the new permission | S30 | **permission given** (owner, CT · Toplantılar conversation, 25 December 2026) |
| 2 | Time Entry (MOD-0280): `TimeEntry/TimesheetNotificationHttpMongoTests.cs` (test only) | the "not started" rule breaks one of its tests | S36 | **permission given** (owner, CT · Toplantılar conversation, 25 December 2026) |
| 3 | Work aggregation (CAND-CAP-0006 / WC-1): `services/Diten.Platform/src/Diten.Platform.Application/Features/WorkAggregation/Calendar/GetMyWorkCalendarHandler.cs` (this file only; no test file is written, the constructor does not change) | the pending-invite counter must use the same rule as the card | S31 | **permission given** (owner, CT · Toplantılar conversation, 25 December 2026): the pending-invite counter only. Five places of this pack change with it (§2, §5, §6, §7, §16). MOD-0024 §23 also changes this file: CT · 4Modul keeps the order (today's plan is company time first, DL-2); S31 does not start before that tower is told |
| 4 | Downloading the web test packages (`npm ci --ignore-scripts`), once in each Meetings code folder, only from registry.npmjs.org and only the lock-file packages (a download permission, not a module permission) | the web tests do not run without the packages | from S30 | **permission given** (owner, CT · Toplantılar conversation, 25 December 2026) |
| — | Working-hours provider | time zone | S29 | read only; no change |
| — | Auth service (role template, synchronisation) | the administrator receives the permission by itself | S30 | no change |
| — | Shared mail templates, shared libraries, `ocelot.json` | — | — | not touched |

Source: `docs/records/audits/2026-12/mod-0357-owner-permissions-2026-12-25.md@2c8c6187b`. The permissions are only for
the Meetings work and the places written. They are not pack approval, push, pull request, merge or go-live, and they do
not cover other files of the same modules.

**R3 izinleri** (B1 §7). 1 ve 20'deki "Ek B onayı" burada bu sürümün (R3) onayıdır.

Numaralar Ek B §7 ile aynıdır. **1 ve 20 verildi** (27 Aralık 2026); kodları bu ekin onayından sonra başlar. Ötekiler verilmiş
değildir. İzin 13 kalan Ek B'nin üç adını da kapsayacak biçimde bir kez istenebilir; bu parça yalnız katılımcı dizininin adını kullanır.

| No | Dosya | Satır | Neden | Dilim | Söz gelmezse |
|---|---|---|---|---|---|
| 1 | `frontend/Diten.Web/wwwroot/assets/js/shared/diten-checkitem.js` (`origin/main` ile aynı) ve testi | `row` son ekleme `:250-272`; `addRow` `:390` | Ortak satırın 1. parçası: düzey ve kanıtı gizleme, yerinde metin düzeltme, düzeltilemez satır, ekleme etiketi; seçenek verilmezse çıktı aynı. **İzin verildi** (27 Aralık, CT · 4Modul aktardı; Ek B onayından önce kod yok) | Ortak satır 1, S25, S40 | — |
| 13 | Platform açılış bakımı (`PlatformSchemaMigrations.cs`) [K17] | iki parçada toplam dört ad (P1 bir, P2 üç) | Dört toplantı dizini yeni tanımıyla kurulur | S50 | S50 yapılmaz |
| 14 | `SEC-002` kuralı (`.antigravity`) [K6][K6a] | yeri iş metninde ölçülür | Kişi aramasının kapsamı ve açılış listesi kuralla uyumlu olur; biçimi ikinci onaylayanla kararlaştırılır; **sahibin ayrı izni** | S39, S41 | Şirketler arası arama [K6] ve açılış listesinin kodu [K6a] yazılmaz |
| 17 | `WJ/shared/diten-people-search.js` ve testi [K6a] | `options` `:75-113` | **Yalnız** sayfanın kendi kutu ayarı yetmezse: açılış listesi için `options`'a seçenek; verilmezse davranış aynı. **Sahipten ayrıca istenecek** | S39, S41 | Dosya değişmez; açılış listesi sayfanın kendi ayarıyla kurulur |
| 18 (**R4: gerekmez**, §24.58) | `WJ/diten-datatable.js` (ortak) ve `JT/list-factory-state.test.js` | `baseline()` `:426-428`; `:1017`, `:1158`, `:1173` | Toplantılar listesinin açılış süzgeci için `savedView.baseFilters` seçeneği; verilmezse davranış aynı. **Sahipten ayrıca istenecek** | S38 | Açılış süzgeci yazılmaz (liste süzgeçsiz açılır); Görünümü Kaydet ve sıra yazılır. Düşer ya da değişir: S38-12'nin açılış yarısı, S38-14'ün açılış ve "Sıfırla" rozeti, S38-16'nın Durum ayrımı, S38-43, sabotaj qq, rr, uu, zz. S38-38 kalır |
| 20 | `frontend/Diten.Web/Views/Shared/` altında yeni dosya (adı iş metninde) | yeni | Ortak görünüm düğmesi: Tablo, Liste, Takvim. **Verildi; kod Ek B onayından sonra** (sahip, 27 Aralık, CT · 4Modul aktardı; gezi kaydı "Toplantılarım / Ekibim"). Organizasyon Birimleri ve CRM Dönemler'in geçişi ayrı iştir (BL-691) | S38, S48 | Düğme bugünkü yerinde ve biçiminde kalır |
| 21 (**R4: gerekmez**; MOD-0286-FU04 DL-2 yapar) | `WJ/diten-datatable.js` (ortak) `renderActions` ve testi | `:73` | Kırmızı satırın üstüne çizgi. CT · 4Modul bu değişikliği Destek'in toplu işinde planlıyor. **Sahipten ayrıca istenecek** | S38 | Çizgi çizilmez; sıra ve simgeler yazılır |
| 22 | `WJ/shared/diten-history.js` ve `JT/shared-history-line.test.js` (R4) | yeni | Ortak geçmiş çizgisi; Çalışan da kullanır. **Sahipten ayrıca istenecek** | S37 P1 | Sürüm Geçmişi bugünkü biçimiyle kalır |
| 23 | Time Entry (MOD-0280): `TimeEntry/TimesheetNotificationHttpMongoTests.cs`, yalnız `CorrectMinutesAsync` (R4) | `:236`, `:239`, yardımcı `:485-490` | Aynı tutanağı iki kez düzeltir; ikinci düzeltme artık sürüm numarası ister. İddia ve senaryo değişmez. **Verildi** (sahip, 29 Aralık, CT · 4Modul aktardı) | S37 P1 | S37 P1 gönderilmez |

S25'in ortak denetim aynası satırı önceki izin kayıtlarındadır; iş metninde yeniden doğrulanır.

### 24.43 Before go-live on 10 January 2027 (outside the code), and the limits of that release

**Before go-live:**

1. Four to six meeting types are typed in by hand, one of them "Genel toplantı" ("General meeting"). How many types the
   live system holds was not measured.
2. On the types, the "attendance mandatory", "quality record" and "e-signature" boxes are **not** ticked (their effect
   comes with S14 and S16).
3. For the unique index on carried agenda lines that S28 adds: if duplicate rows exist in live, the service does not
   start; a count is needed first, and the owner's permission is asked for the count
   (`docs/roadmap/plans/four-modules-2027-01-10-work-ledger.md:322@e27214579`, item 22).
4. The roles that receive `manage-all` are decided (together with `read-all`); other than the administrator, by hand.
5. The person who will run the Outlook and Gmail trials is named.
6. Users without a position are completed (such a person cannot be picked).
7. The time zone of the tenant and of every company is filled (ledger item 130).
8. The mail settings are tried in live.
9. The live data load path (including type and role records, ledger item 109) is not settled yet.
10. It is tried that the new permission reaches the administrator role of existing tenants by itself.
11. The live Platform database accepts transactions (the measurement of §24.26 (c)). Without them a time change that
    resets responses answers 503 (S35) and, in this version, a publish or correct (S36) and the removal of a person (S50 P1) answer 500. This is measured before go-live even if
    S35 leaves the release.
12. S53 P2 (§24.59) is merged. No version of this pack goes live without it.
13. A version that carries S43 goes live only after the audit record of meeting creation (S25) is merged (§24.3 R1-D12).

**Limits of the 10 January 2027 release** (S15 to S18 and S26 are not in it, §24.7):

- There is no confidential meeting (HR one-to-ones should not be entered; the Q27 decision is still to come). There is no
  mandatory attendance, no agenda note and no preparation task.
- An invitee cannot remove themself; they answer "I cannot attend". The responses of a meeting whose time
  is corrected into the past are not reset. Both are owner decisions (§24.41).
- A person who is asked again does not see that meeting in the timesheet suggestion until they answer.
- A cancelled meeting cannot be opened again with the same title and time *(R3, S43 [K10]: this limit goes once S43 is in
  force)*; the cancel mail gives no reason; a time change
  is not written to the audit record for now (the owner accepted the deferral).
- Manual mail trials are not in any hour estimate (§24.7).

### 24.44 Not decided and not measured (outside S29 to S37)

**Not decided. None of these is a precondition of S29 to S37.**

1. The other decisions of the January scope draft (its items 5, 6, 8, 10, 11, 12, 14, 15 and 16) and Q23 and Q28 of
   §24.25 belong to later scope. (R3: Q23 and Q28 are answered, §24.54.3.) The questions on removing oneself and on a time moved into the past are answered
   (§24.41).
2. Whether the pack work counts inside the 60 hours. The draft assumed it does; this revision writes the same.
3. S21 and S22 say "tenant time zone" (§24.27); they are later scope and this revision does not change them. Whether
   company time applies to them too needs a decision when those slices are opened.
4. MOD-0024 §23 gives the shared resolver class no name. The `Unreadable` run of S29's warning line is measured with
   the `ZoneSource` code that MOD-0024 DL-2 lands (§24.32).

**Not measured.**

- No test, build, screen or mail was **run** for S29 to S37. "Existing tests that break" is code reading and may be
  incomplete. That each sabotage turns the named test red is also established by reading, not tried.
- MOD-0024 §23 was read in the pack only; it has no code. The provider's two files are the same at `923e3ec7b` and
  `fc1e55e2c`.
- Outlook and Gmail behaviour (propose new time, asking again, the link being clickable); the Teams and Zoom address paths.
- The fr, es, zh, ar and ru texts of §24.45 were not checked by a native reader.
- That the new key reaches the administrator role of existing tenants by itself (the synchronisation running again) was
  not tried.
- Whether the tests of the Auth service and of other services are affected by the new key.
- The number of types, of duplicate agenda rows and of people without an address in live.
- The hours are estimates; there is no measured speed.

**R3'te ölçülmeyenler** (B1 §10).

- Ekran, servis ve test davranışlarının tamamı (kod okundu, koşulmadı).
- S52'nin kıracağı testler; menü değişikliğinin var olan şirketlerin sayfa kayıtlarına etkisi.
- Yeni metinlerin yedi dildeki karşılıkları; B1 bunların pakete işlenmeden önce §24.45 biçiminde eklenmesini istiyordu;
  bu sürümde yoktur. S38, S39, S25 ve S33 ekranının iş metnine o biçimde yazılır, orada bağımsız incelenir; yedi dil tamamlanmadan o iş
  bitmez.
- S53: bugünkü yavaşlama noktası; saat diliminin adreste taşınması.
- S38'in P1, P2 ve P3 iş metinleri bu parçaya göre yenilenmedi.

### 24.45 User-visible texts of S30 to S37 (7 languages)

Every key below is written in the resx set of its screen and, where JavaScript reads it, in that screen's
`_IndexL10n.cshtml` payload; the resx name is the key with its first letter in upper case. † marks seven keys that are not
in the January scope draft; they are proposals of this revision. S29 adds no key. Four texts were reworded after the
review of `dfa344a1…` and are proposals too: `inviteMailFailed`, `meetingAlreadyExists`, `followUpAttendeesCarried`,
`correctDecisionRequired`.

| Key | Slice | tr | en |
|---|---|---|---|
| errorManageNotAllowed | S30 | Bu toplantıyı yalnız düzenleyen ya da yetkili yönetici değiştirebilir. | Only the organizer or an authorized manager can change this meeting. |
| ActionVerb_ManageAll | S30 | Tümünü yönet | Manage all |
| responseQuestion † | S31 | Bu toplantıya katılacak mısınız? | Will you attend this meeting? |
| responseAccept | S31 | Katılacağım | I will attend |
| responseDecline | S31 | Katılamayacağım | I cannot attend |
| responsePending † | S31 | Yanıtınız bekleniyor | Your response is pending |
| responseSaved † | S31 | Yanıtınız kaydedildi. | Your response is saved. |
| errorResponseClosed | S31 | Toplantı bitti; yanıt değiştirilemez. | The meeting has ended; responses are closed. |
| openMeet | S32 | Google Meet'i aç | Open Google Meet |
| openMeetHelp | S32 | Meet'te ileri bir tarih için toplantı oluşturun, bağlantıyı kopyalayıp Yer kutusuna yapıştırın. | In Meet, create a meeting for later, then copy the link and paste it into Location. |
| attendeesAddedInvited † | S33 | Kişiler eklendi, davet gönderildi. | People were added and invited. |
| attendeesSkipped | S33 | Eklenemeyenler: {0} | Not added: {0} |
| inviteMailFailed | S33 | Kaydedildi ama davet postalarının bazıları ya da tamamı gönderilemedi. | Saved, but some or all invitation e-mails were not sent. |
| inviteNoAddress | S33 | E-posta adresi bulunamadı, davet gitmedi: {0} | No e-mail address found, invitation not sent: {0} |
| pastDateWarning | S33 | Bu toplantı bitmiş görünüyor. Kaydedilir ama kimseye davet gitmez. | This meeting has already ended. It is saved but no invitation is sent. |
| pastDateSavedNoInvite | S33 | Kaydedildi. Davet gönderilmedi (toplantı bitmiş). | Saved. No invitation was sent (the meeting has ended). |
| meetingAlreadyExists | S33, S34 | Aynı başlık ve saatle bir toplantı zaten var. Yeni toplantı açılmadı, yeni davet gitmedi. Var olan toplantıyı açın ya da yenisi için başlığı ya da saati değiştirin. | A meeting with the same title and time already exists. No new meeting was created and no new invitation was sent. Open it, or change the title or time to create a new one. |
| openExistingMeeting | S33, S34 | Var olan toplantıyı aç | Open the existing meeting |
| followUpAttendeesCarried | S34 | Bu toplantının katılımcıları devam toplantısına da eklenir. | This meeting's attendees are also added to the follow-up. |
| responsesWillReset | S35 | Saat değişti: {0} kişiye yeniden sorulacak. | Time changed: {0} people will be asked again. |
| errorWriteNotConfirmed † | S35 | Değişikliğin kaydedildiği doğrulanamadı; bu değişiklik için e-posta gönderilmedi. Sayfayı yenileyip toplantıyı kontrol edin. | The change could not be confirmed as saved, and no e-mail was sent for it. Reload the page and check the meeting. |
| errorMinutesNotStarted | S36 | Toplantı başlamadan tutanak yayımlanamaz. | Minutes cannot be published before the meeting starts. |
| errorMinutesEmpty | S36 | Tutanak boş: en az bir karar ya da yoklama girin. | The minutes are empty: enter at least one decision or attendance mark. |
| errorDecisionTextMissing | S36 | Karar vereni seçili ama metni boş bir karar var. Metni yazın ya da satırı silin. | A decision has a decider but no text. Write the text or remove the row. |
| correctMode † | S37 | Düzeltme kipi: yayımlı tutanağı düzeltiyorsunuz. | Correction mode: you are correcting published minutes. |
| correctCancel † | S37 | Düzeltmeden vazgeç | Cancel correction |
| correctDecisionRequired | S37 | Yayımlanmış bir karar boş bırakılamaz ve düzeltmede silinemez. | A published decision cannot be left empty or removed in a correction. |
| correctNothingChanged | S37 | Hiçbir şey değişmedi; yeni sürüm oluşturulmadı. | Nothing changed; no new version was created. |

| Key | fr | es |
|---|---|---|
| errorManageNotAllowed | Seul l'organisateur ou un responsable autorisé peut modifier cette réunion. | Solo el organizador o un responsable autorizado puede cambiar esta reunión. |
| ActionVerb_ManageAll | Tout gérer | Gestionar todo |
| responseQuestion † | Participerez-vous à cette réunion ? | ¿Asistirá a esta reunión? |
| responseAccept | Je participerai | Asistiré |
| responseDecline | Je ne peux pas participer | No podré asistir |
| responsePending † | Votre réponse est attendue | Su respuesta está pendiente |
| responseSaved † | Votre réponse est enregistrée. | Su respuesta se ha guardado. |
| errorResponseClosed | La réunion est terminée ; les réponses sont closes. | La reunión ha terminado; las respuestas están cerradas. |
| openMeet | Ouvrir Google Meet | Abrir Google Meet |
| openMeetHelp | Dans Meet, créez une réunion pour plus tard, puis copiez le lien et collez-le dans Lieu. | En Meet, cree una reunión para más tarde, copie el enlace y péguelo en Ubicación. |
| attendeesAddedInvited † | Personnes ajoutées et invitées. | Personas añadidas e invitadas. |
| attendeesSkipped | Non ajoutés : {0} | No añadidos: {0} |
| inviteMailFailed | Enregistré, mais tout ou partie des invitations n'ont pas été envoyées. | Guardado, pero algunas o todas las invitaciones no se enviaron. |
| inviteNoAddress | Adresse e-mail introuvable, invitation non envoyée : {0} | No se encontró la dirección de correo; invitación no enviada: {0} |
| pastDateWarning | Cette réunion est déjà terminée. Elle est enregistrée sans invitation. | Esta reunión ya terminó. Se guarda sin enviar invitación. |
| pastDateSavedNoInvite | Enregistré. Aucune invitation envoyée (la réunion est terminée). | Guardado. No se envió invitación (la reunión ha terminado). |
| meetingAlreadyExists | Une réunion avec le même titre et le même horaire existe déjà. Aucune nouvelle réunion ni invitation. Ouvrez-la, ou modifiez le titre ou l'horaire pour en créer une nouvelle. | Ya existe una reunión con el mismo título y hora. No se creó otra ni se envió una nueva invitación. Ábrala, o cambie el título o la hora para crear una nueva. |
| openExistingMeeting | Ouvrir la réunion existante | Abrir la reunión existente |
| followUpAttendeesCarried | Les participants de cette réunion sont aussi ajoutés à la réunion de suivi. | Los asistentes de esta reunión también se añaden a la de seguimiento. |
| responsesWillReset | Horaire modifié : {0} personnes seront à nouveau sollicitées. | Horario cambiado: se volverá a preguntar a {0} personas. |
| errorWriteNotConfirmed † | L'enregistrement de la modification n'a pas pu être confirmé et aucun e-mail n'a été envoyé. Rechargez la page et vérifiez la réunion. | No se pudo confirmar que el cambio se haya guardado y no se envió ningún correo. Vuelva a cargar la página y revise la reunión. |
| errorMinutesNotStarted | Le compte rendu ne peut pas être publié avant le début. | El acta no puede publicarse antes del inicio. |
| errorMinutesEmpty | Le compte rendu est vide : saisissez au moins une décision ou une présence. | El acta está vacía: indique al menos una decisión o una asistencia. |
| errorDecisionTextMissing | Une décision a un décideur mais pas de texte. Saisissez le texte ou supprimez la ligne. | Una decisión tiene responsable pero no texto. Escriba el texto o elimine la fila. |
| correctMode † | Mode correction : vous corrigez un compte rendu publié. | Modo corrección: está corrigiendo un acta publicada. |
| correctCancel † | Annuler la correction | Cancelar la corrección |
| correctDecisionRequired | Une décision publiée ne peut être ni vide ni supprimée lors d'une correction. | Una decisión publicada no puede quedar vacía ni eliminarse en una corrección. |
| correctNothingChanged | Aucun changement ; aucune nouvelle version créée. | No hubo cambios; no se creó una nueva versión. |

| Key | zh | ar | ru |
|---|---|---|---|
| errorManageNotAllowed | 只有组织者或获授权的管理者可以更改此会议。 | لا يمكن تغيير هذا الاجتماع إلا للمنظم أو لمدير مخوّل. | Изменить совещание может только организатор или уполномоченный руководитель. |
| ActionVerb_ManageAll | 管理全部 | إدارة الكل | Управлять всеми |
| responseQuestion † | 您会参加此会议吗？ | هل ستحضر هذا الاجتماع؟ | Вы будете участвовать в этом совещании? |
| responseAccept | 我会参加 | سأحضر | Я буду участвовать |
| responseDecline | 我无法参加 | لا أستطيع الحضور | Я не смогу участвовать |
| responsePending † | 等待您的回复 | ردك قيد الانتظار | Ожидается ваш ответ |
| responseSaved † | 您的回复已保存。 | تم حفظ ردك. | Ваш ответ сохранён. |
| errorResponseClosed | 会议已结束，无法再更改回复。 | انتهى الاجتماع؛ لم يعد بالإمكان تغيير الرد. | Совещание завершено; ответ изменить нельзя. |
| openMeet | 打开 Google Meet | فتح Google Meet | Открыть Google Meet |
| openMeetHelp | 在 Meet 中创建稍后使用的会议，然后复制链接并粘贴到“地点”。 | أنشئ في Meet اجتماعًا لوقت لاحق، ثم انسخ الرابط والصقه في خانة الموقع. | Создайте в Meet встречу на будущее, скопируйте ссылку и вставьте её в поле «Место». |
| attendeesAddedInvited † | 已添加人员并发送邀请。 | تمت إضافة الأشخاص ودعوتهم. | Люди добавлены и приглашены. |
| attendeesSkipped | 未添加：{0} | لم تتم إضافتهم: {0} | Не добавлены: {0} |
| inviteMailFailed | 已保存，但部分或全部邀请邮件未发送。 | تم الحفظ، لكن لم تُرسل بعض رسائل الدعوة أو كلها. | Сохранено, но часть приглашений или все приглашения не отправлены. |
| inviteNoAddress | 未找到电子邮件地址，未发送邀请：{0} | لم يُعثر على عنوان بريد إلكتروني ولم تُرسل الدعوة: {0} | Адрес эл. почты не найден, приглашение не отправлено: {0} |
| pastDateWarning | 该会议已结束。会保存，但不发送邀请。 | انتهى هذا الاجتماع بالفعل. سيُحفظ دون إرسال دعوة. | Это совещание уже завершилось. Оно сохранится без приглашений. |
| pastDateSavedNoInvite | 已保存。未发送邀请（会议已结束）。 | تم الحفظ. لم تُرسل دعوة (انتهى الاجتماع). | Сохранено. Приглашение не отправлено (совещание завершилось). |
| meetingAlreadyExists | 已存在标题和时间相同的会议。未创建新会议，也未发送新邀请。请打开该会议，或更改标题或时间以新建会议。 | يوجد بالفعل اجتماع بالعنوان والوقت نفسيهما. لم يُنشأ اجتماع جديد ولم تُرسل دعوة جديدة. افتحه، أو غيّر العنوان أو الوقت لإنشاء اجتماع جديد. | Совещание с таким же названием и временем уже есть. Новое не создано, новые приглашения не отправлены. Откройте его или измените название либо время, чтобы создать новое. |
| openExistingMeeting | 打开已有会议 | فتح الاجتماع الموجود | Открыть существующее совещание |
| followUpAttendeesCarried | 本次会议的参与者也会加入后续会议。 | يُضاف المشاركون في هذا الاجتماع إلى اجتماع المتابعة أيضًا. | Участники этого совещания также добавляются в следующее. |
| responsesWillReset | 时间已更改：将重新询问 {0} 人。 | تغيّر الوقت: سيُطلب الرد مجددًا من {0}. | Время изменено: повторный запрос получат {0} чел. |
| errorWriteNotConfirmed † | 无法确认更改是否已保存，且未为此发送任何邮件。请刷新页面并检查会议。 | تعذر تأكيد حفظ التغيير، ولم تُرسل أي رسالة بريد بشأنه. أعد تحميل الصفحة وتحقق من الاجتماع. | Не удалось подтвердить сохранение изменения; письма о нём не отправлены. Обновите страницу и проверьте совещание. |
| errorMinutesNotStarted | 会议开始前不能发布纪要。 | لا يمكن نشر المحضر قبل بدء الاجتماع. | Протокол нельзя опубликовать до начала совещания. |
| errorMinutesEmpty | 纪要为空：请至少填写一项决定或出席情况。 | المحضر فارغ: أدخل قرارًا واحدًا أو حضورًا واحدًا على الأقل. | Протокол пуст: укажите хотя бы одно решение или отметку о присутствии. |
| errorDecisionTextMissing | 有一项决定已选择决策人但没有内容。请填写内容或删除该行。 | يوجد قرار له متخذ قرار دون نص. اكتب النص أو احذف السطر. | У решения указан ответственный, но нет текста. Введите текст или удалите строку. |
| correctMode † | 更正模式：您正在更正已发布的纪要。 | وضع التصحيح: أنت تصحح محضرًا منشورًا. | Режим исправления: вы исправляете опубликованный протокол. |
| correctCancel † | 取消更正 | إلغاء التصحيح | Отменить исправление |
| correctDecisionRequired | 更正时已发布的决定不能留空或删除。 | لا يمكن ترك قرار منشور فارغًا أو حذفه عند التصحيح. | При исправлении опубликованное решение нельзя оставить пустым или удалить. |
| correctNothingChanged | 没有任何更改；未创建新版本。 | لم يتغير شيء؛ لم يُنشأ إصدار جديد. | Ничего не изменено; новая версия не создана. |

---

### 24.46 R3 — nasıl okunur, ne verir, neyi bekler

**Status: draft / not approved.** B1 v0.12'nin metni taşındı; bölüm numaraları bu paketinkilere çevrildi. Bir koşul değişti
(yedi dil, §24.44); eski metinle uyum için eklenen notlar §24.54.8'dedir. **Ek B ile çelişirse bu dilimlerde bu paket geçerlidir.** Okunan kod:
`256547923` ve `21d4121b2`; satır numaraları iş metninde yeniden ölçülür. R3 metninde "bu parça", "bu ek" ve "B1" bu revizyondur. "Ek B" ve "kalan Ek B",
`execution/domains/management-governance/work-packs/meetings/MOD-0357-PACK-ADDENDUM-2027-01-B.md` belgesidir: onaylı değildir ve
bu paketin parçası değildir; ona gönderme "bu revizyonun dışında" demektir. "Saat kaydı" ve "gezi kaydı" sırasıyla
`docs/records/audits/2026-12/mod-0357-saat-hesabi-2026-12-26.md` ve
`docs/records/audits/2026-12/mod-0357-sahip-gezisi-2026-12-26.md` kayıtlarıdır. `[K<n>]`, §24.41'in R3 tablosundaki ya da
üstündeki "yanıtlanmış" listesindeki sorudur; orada olmayan numara (K6, K12, K13, K16, K20, K22, K26, K27, K33) Ek B'nin sorusudur.
İşaret kararın verildiğini göstermez.

#### 24.46.1 Sahip için bir sayfa

**R4:** bu sayfa R3 parçasını anlatır. Bu sürümde ayrıca tutanağı düzeltme, Notlar, karar–görev bağı ve kararların ekranı vardır (S51, S37 P1–P5; §24.56, §24.57). Tür, Seri ve
Rapor ekranlarının değişiklikleri ikinci sürümdedir (§24.60). Aşağıdaki "olmayanlar" ve saat bu notla okunur; saatler §24.7'dedir.

**Bu parça önerildiği gibi onaylanırsa kullanıcı ne görür**

- Toplantılar listesi açılışta planlanan, süren ve tutanak bekleyen toplantıları gösterir; tarih tek sütundadır; listenin görünümü
  kaydedilebilir.
- Liste sayfa sayfa gelir; toplantı çoğalınca açılışı yavaşlamaz [K18]. Arama ad ve türe bakar; düzenleyen süzgeçten seçilir.
- Süren toplantı "Sürüyor", bitmiş ve tutanağı olmayan "Tutanak bekliyor" görünür.
- Davetli, listeden "Kabul Et" ya da "Reddet" ile yanıt verir ve yanıtını bekleyenleri süzer [K21].
- Oluşturma formu "ne, ne zaman, kim, nerede" sırasıyla gelir; süre seçilir, bitiş hesaplanır.
- Kişi kutusu, yazmadan, kendi şirketinizden en çok 20 kişi gösterir [K6a].
- Toplantı oluştururken gündem yazılır; davet gündemi hazır toplantı için gider (S25, onaylı pakette).
- Kaydettikten sonra davetin kime gittiği görünür (S33'ün ekran yarısı, onaylı pakette).
- İptal edilen ya da saati değişen toplantı aynı bilgilerle yeniden açılır [K10].
- Toplantıdan çıkarılan kişi yeniden eklenip yeniden çıkarılabilir [K17].

**Bu parçada olmayanlar** (kalan Ek B): Açıklama'nın biçimli yazısı (28 Aralık; bu parçada düz metin kalır), Ayrıntı sayfasının yeni düzeni, katılımcı satırları, ortak görev formu, hazırlık görevleri,
tutanak düzeltme, karar ve görev bağı, devam toplantısı, rapor, şirketler arası kişi araması [K6], "süre kalırsa" işleri [K4].

**Saat:** bu parçada orta tahmin yaklaşık **75 saat** (alt 57,5, üst 93,25; §24.7). Koşuyla ölçülmedi.

#### 24.46.2 Yanıt gelmeden kod yok

**R4:** ikinci onaylayanın [K10], [K16], [K17] ve [K18] yanıtları 29 Aralık'ta geldi: evet (kaydı depo dışındadır). Aşağıdaki tablo, [K6a] satırı
dışında geçmiş kaydıdır. Aynı yanıtla kesinleşecek denen üç konunun sonucu: S43'ün denetim kaydı §24.3 R1-D12'de, S50 P1'in işlem yanıtı ile geçiş ve geri dönüş koşulları §24.53'tedir. [K6a] için: o satır `.antigravity` kural metni için sahibin ayrı iznini bekler.
Yanıtlar paket onayı değildir. R4'ün kendisi iki onay da gelmeden yazılmaz.
§24.36'daki S33-8 notunun ve §24.41'in [K10], [K17], [K18] satırlarının "yanıt bekleniyor" sözleri de geçmiş kaydıdır; o iki bölümün metni bilerek değiştirilmedi,
geçerli olan bu paragraftır.

| Karar | Bekleyen satırlar | Yanıt gelene kadar geçerli olan |
|---|---|---|
| [K10] | S43'ün tamamı (§24.52, DL-43); §24.54.1'in sağ sütunu; §24.7'deki S25 ve S33 satırlarının [K10] cümleleri. Aynı yanıtla birlikte kesinleşir: S43'ün denetim kaydı yolu (§24.3 R1-D12) | S28-10 ve S33-8'in bugünkü cümleleri; §24.7'nin gecikme kuralı |
| [K17] | S50 P1'in tamamı (§24.53, DL-50); §24.54.4. Aynı yanıtla birlikte kesinleşir: geçiş ve geri dönüş koşulları ile işlem kullanılamadığında verilecek yanıt (§24.6 kural 12) | Katılımcı dizini bugünkü gibi kalır |
| 14'ün kural metni ([K6a]) | S39'un açılış listesi (S39-27 – S39-30). [K6a]'nın kendisi yanıtlandı; bekleyen, `.antigravity` kural metninin biçimi (ikinci onaylayan) ve sahibin ayrı iznidir (§24.42 izin 14) | Kişi kutusu iki harften sonra arar, açılış listesi yoktur |
| [K18]'in P2'si | S53 P2 (S53-10, S53-11; S38-23 ve S38-1 ile S38-41'in dosya yarıları): dışa aktarmanın denetim kaydı | S53'ün P2 yokken geçerli hâli (S53-12) |
| [K16] | S33-7: kişi aramasının yetkisi (Ek B). Bu revizyon S33-7'yi değiştirmez | Bugünkü kod: arama yalnız `create` yetkisiyle yapılır. S33-7'nin "`create` or `update`" yarısı yanıttan önce yazılmaz; cümlesi değişmez |

Yanıt, karar kaydına ve iş metnine yazılır. Yanıt bu paketin bir cümlesini ya da kabul satırını değiştiriyorsa o satırın kodu, paketin
yeni sürümü incelenip onaylanmadan başlamaz.

#### 24.46.3 Kısaltmalar

**Kısaltmalar** (yollar depo kökünden):

| Kısaltma | Yol |
|---|---|
| `Paket` | `execution/domains/management-governance/module-packs/MOD-0357-management-review-cadence.md` |
| `PA/` | `services/Diten.Platform/src/Diten.Platform.Application/Features/Meetings/` |
| `CH/` / `QH/` | `PA/Handlers/CommandHandlers/` / `PA/Handlers/QueryHandlers/` |
| `TF/` / `TE/` | `services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/` (MOD-0024) / `…/Features/TimeEntry/` |
| `API/` / `INF/` / `DOM/` | `services/Diten.Platform/src/Diten.Platform.API/` / `…Infrastructure/` / `…Domain/` |
| `J/` / `V/` / `R/` | `frontend/Diten.Web/wwwroot/assets/js/Meetings/` / `frontend/Diten.Web/Views/Meetings/` / `frontend/Diten.Web/Resources/Views/Meetings/` |
| `WJ/` | `frontend/Diten.Web/wwwroot/assets/js/` |
| `T/` / `JT/` | `services/Diten.Platform/tests/Diten.Platform.Application.Tests/` / `frontend/Diten.Web/tests/` |

Kısaltma `J/meeting-form.js`: `frontend/Diten.Web/wwwroot/assets/js/Meetings/meeting-form.js` (S52 ile gelir).

**Plan hizalaması** (module-pack-standard §16). R3'ün altı dilimi için plan yetenek kimliği: `plan kimliği yok`; plan MVP: `plan
satırı yok` (yazana plan satırı verilmedi). §26'nın sütunları eski satırlar için geriye dönük değişmez.

### 24.47 S52 — Split the meeting form script

**Status: draft / not approved.** İç düzen işidir; kullanıcı fark görmez.

**What the user gets.** Yeni bir şey yok. Form ve Ayrıntı işleri aynı anda, aynı dosyaya yazmadan yürüyebilir.

**Behaviour.** `J/form.js` (750 satır, `256547923`) bugün üç sayfanın kodudur. Oluştur ve Düzenle'nin yaklaşık 160 satırı yeni
`J/meeting-form.js`'e **aynen** taşınır; Ayrıntı `J/form.js`'te kalır. Ortak üç yardımcı (`peopleSearchSettings`, `initSelect2`,
`readFailureMessage`) `J/form.js`'te kalır ve tek bir ad altında verilir; kopyalanmaz. Oluştur ve Düzenle önce `J/form.js`'i, sonra
yeni betiği yükler; Ayrıntı yalnız `J/form.js`'i.

**Files / areas.** `J/form.js`, `J/meeting-form.js` (yeni), `V/Create.cshtml`, `V/Edit.cshtml`, `JT/meetings-form-split.test.js`
(yeni) ve dosya yolunu okuyan beş Toplantılar testi. `V/Details.cshtml` değişmez. Başka modülün testi değişmek zorundaysa iş durur ve
izin ayrıca sorulur.

**Contract / Permissions / Tenant isolation / L10n.** Hiçbiri değişmez; yeni metin yoktur.

**Acceptance criteria**
- [ ] S52-1 — Kaydet, ret ve yönlendirme ile Düzenle'nin dolu açılışını ölçen testler **taşımadan önce** yazılır ve eski kodda
      yeşildir; taşımadan sonra değişmeden yeniden yeşildir. Bugün bu yolları ölçen test yoktur.
- [ ] S52-2 — Taşınan kod harfi harfine aynıdır (karşılaştırma komutu iş metnindedir); tek istisna, artık başka dosyada olan işlevi
      gösteren bir yorum satırıdır. Var olan testte yalnız dosya yolu değişir; "yazılmaz" diyen denetimler iki dosyada da koşar;
      beklenti gevşetilmez, test silinmez.
- [ ] S52-3 — Oluştur ve Düzenle iki betiği doğru sırayla yükler; konsol hatası yoktur. Ayrıntı yeni betiği yüklemez.
- [ ] S52-4 — Üç ortak yardımcının her biri `J/form.js` ile `J/meeting-form.js`'in toplamında bir kez, `J/form.js`'te tanımlıdır
      (Türler ve Seriler formlarının kendi yardımcıları bu işin konusu değildir).

**Tests.** Sabotaj: (a) yeni betiğin satırı kaldırılır → S52-3; (b) taşınan bir olay bağlaması silinir → S52-1; (c) bir yardımcı ikinci
dosyaya kopyalanır → S52-4. Öteki sabotajlar iş metnindedir.

**Existing tests that break.** `meetings-attendee-search`, `meetings-response-bar`, `meetings-calendar-view`, `meetings-att-fix1` ve
`MeetingEditAccessTests.cs` (yalnız yol). Okundu, koşulmadı.

**Teslim ölçütü:** KÖ; ekran değişmediği için TÖ yerine üç sayfanın önce ve sonra yan yana görüntüsü. **Depends on:** S33 P1'in
ucu (`256547923`). **Evidence:** E3. **Estimate:** 1,5–3 saat (kaba).

**Known limits.** Dosyanın içindeki kod iyileştirilmez; bulunan kusur ayrı satır olur.

### 24.48 S38 — List and form fixes with computed status

**Status: draft / not approved.** [K29a][K3]; Ö3–Ö6.

**What the user gets.** Üç liste, dışa aktarma, süzgeç, form ve rapor düzelir; süren ve tutanak bekleyen toplantı ayırt edilir.
Tablodan davete yanıt verir ve yanıtını bekleyenleri süzer [K21].

**Behaviour.**
- **İlk sürümün sınırı (§24.60):** bu dilimde Türler, Seriler ve Rapor için yazılan her şey ikinci sürümdedir; ilk sürüm o üç ekranın
  dosyalarına (`J/types/`, `J/series/`, `J/Report/` ve görünümleri) ve menü kaydına dokunmaz; tek istisna S53 P2'nin satırlarıdır (§24.59).
- Toplantılar, Türler ve Seriler listeleri `createCrudTable` yerine ortak `createList` ile kurulur
  (örnek `WJ/DevEnablement/GoldenReferenceCompact/index.js`). `exportColumns` ve `colvisColumns` açıkça verilir. İlk sıralama
  liste liste verilir, ortak kurulumun varsayılanına bırakılmaz (`WJ/dt-defaults.js:587`): **Toplantılar**
  başlangıca göre artan; **Türler** Ad, A→Z; **Seriler** Ad, A→Z.
- **Toplantılar listesi sunucudan sayfa sayfa gelir** [K18]: sayfalama, arama, süzgeç, sıra, sayılar ve dışa aktarma S53'tedir. S38
  listeyi baştan sunucu modunda kurar; tarayıcı süzgeci yazılmaz. Aşağıda süzgeç için söylenenler ekranın gösterdiği ve gönderdiğidir.
  **Türler ve Seriler "sınırlı liste" sayılır** (`data_mode: client`; üst sınır pakete yazılır, öneri 200 satır).
- **Tablodan davete yanıt** [K21]. Davetli, satırda kendi yanıtını görür; "Kabul Et" (yeşil) ve "Reddet" (kırmızı) ile
  yanıtlar. Düğmeler ayrıntı sayfasındaki yanıt çubuğuyla aynı koşulda çizilir (davetli; toplantı planlanmış ve bitmemiş) ve
  aynı uca gider: **bitiş anında ve sonrasında yanıt yoktur**, sunucu da reddeder. Yanıtlanmış satırda bitişe kadar yanıt
  değiştirilebilir. İstek sürerken satırın düğmeleri kapalıdır; yanıttan sonra satır ve süzgeç yenilenir; düğmenin erişilebilir
  adı toplantıyı söyler; ret gelirse neden söylenir. Çakışma sorusu burada ayrı iş değildir: S42'deki ortak sorudur ve [K21]'in
  "süre kalırsa" yarısıdır; o gelene kadar tabloda, liste görünümünde ve ayrıntıda bugünkü davranış kalır.
- **"Yanıtımı bekleyenler" süzgeci** [K21]: yalnız kendi yanıtı beklenen **ve yanıtı hâlâ verilebilen** toplantılar.
- **Toplantı Türleri ve Toplantı Serileri düğmeleri kalkar** (26 Aralık gezisi, yorum 2; ek onayına bağlı [K29a]): iki sayfa
  menüden açılır. İki sayfaya menüden ulaşıldığı iş metninde ölçülür; ulaşılamıyorsa düğmeler kalkmaz ve bildirilir.
- **Gezinin küçük satırları:** süzgeçte olmayan gün başka güne çevrilmez, silinirken yazıyla
  söylenir ve süzgeç kapanmaz; dışa aktarmada durum ile kişinin yanıtı ayrı okunur [K21]; telefonda satırın "Detaylar"
  penceresinden açılan işlem önce o pencereyi kapatır; "Geri" bakılan görünüme, süzgece ve sayfaya döner.
- **Durum süzgeci eklenir:** `V/_Filter.cshtml`'e bir alan (Planlandı, Sürüyor, Tutanak bekliyor, Tamamlandı,
  İptal edildi) ve isteğe yazılan süzgeç değeri (sıfırlama dahil). Süzgeçte çoklu kutunun yer tutucusu görünür, tarih alanları ortak tarih
  seçicidir.
- **Görünüm düğmesi** (sahip Liste'yi kabul etti: «Tamam, harika oldu. Liste bitti.»; gezi kaydı "Liste üst satırı" ve
  "Görünüm düğmesinin rengi"): Tablo, Liste ve Takvim yeni ortak parçadır (sahip: «Evet, parça yap»; dosya izni §24.42 izin 20).
  Başlık satırının sağında durur. 992 piksel ve üstünde yalnız simge vardır: düğme 38 × 38, simge 16 piksel (temanın
  `icon-xs` sınıfı); her düğmenin erişilebilir adı ve ipucu vardır. Seçili olan mavi, ötekiler gridir. Tablette simge ve yazı
  birliktedir. Telefonda yazı, yanında "Ekibim" menüsü yoksa görünür; o menü 10 Ocak'tan sonradır (BL-689) ve canlıda
  çizilmez, bu yüzden bu sürümde telefonda yazı vardır. Dar ekranda başlık iki satırdır, düğmeler ikinci satırda sağdadır.
  Liste görünümü S48 ile gelir; o gelene kadar iki düğme çizilir.
- **Dönem süzgeci kalkar** (sahip, 27 Aralık akşamı: «Anlamadım ama kaldır. Senin önerilerine göre yapalım.»; gezi kaydı
  "Liste, ikinci bakış", `1c60dcb13`): Durum ve tarih kutuları aynı işi görür. `V/_Filter.cshtml`'den "Yaklaşan / geçmiş"
  alanı (`#filterSegment`), `J/index.js`'ten `segment` (başlangıç değeri, uygula, sıfırla,
  kutu kurulumu), `V/_IndexL10n.cshtml`'den ve yedi `MeetingsIndex` resx'inden `Segment`, `SegmentUpcoming`, `SegmentPast`
  kalkar. Sıfırlama öteki iki çoklu kutunun boş değerini bugün bu alandan alır (`J/index.js:149`); o satır da değişir.
  Takvimin kendi dönem kuralı yoktur; aynı süzgeci okur, alan orada da kalkar.
  Paketin satır 212 ve 445 cümleleri §24.54.6'dadır. **Raporun dönemi ayrı şeydir, değişmez.** Main'de (`1a4a09d44`; anılan satırlar `21d4121b2` ile aynı) bu süzgeci anlatan
  yardım metni ve ona bağlı Toplantılar testi aramada bulunmadı (koşulmadı).
  - **Eski değer** (koddan okundu, çalıştırılmadı): bugünkü liste görünüm kaydetmez (`J/index.js:4-5`, `stateSave: false`),
    yani main'in kodundan kalmış kayıtlı değer beklenmez; sayfa adresten yalnız `view` okur (`J/calendar.js:59`),
    `?segment=past` yok sayılır. `createList`'in kayıtlı görünümü yalnız sayfanın bildirdiği süzgeç alanlarını alır
    (`WJ/diten-datatable.js` `normalizeFilters` `:359`, `fromSavedRecord` `:435`): `segment` bildirilmezse kayıttaki eski
    değer düşer, rozete ve "değişti mi" karşılaştırmasına girmez, liste hata vermez.
- **Süzgeç taslaktaki gibidir** (27 Aralık liste gezisi; taslak `0ef7a1d3b`): "Katılımcıyım" ve "Bağlı Görev" anahtar yerine
  öteki süzgeçler gibi tekli seçim kutusudur (boş, Evet, Hayır). "Hayır" da süzer ve takvimde de uygulanır
  (S53-9; bugün takvim sunucuya yalnız "Evet"i yollar, `J/calendar.js:95-96`).
  Tarih kutuları ortak takvim ikonuyla (`.diten-field`) gelir; yazı boyu, kalınlığı ve yüksekliği öteki kutularla aynıdır.
- **Liste sayfası onaylandı** (gezi kaydı "Liste, ikinci bakış"): sahip Toplantılar tablo görünümünü onayladı («Eğer
  kalmadıysa o zaman liste sayfasını onaylıyorum»). Takvim, Liste görünümü ve Kanban tasarımı sonraya kaldı. Paket ya da kod
  onayı değildir.
- **Açılış görünümü** (sahip, 27 Aralık: «Evet, bitmemişler. Önerine katılıyorum»; gezi kaydı "Liste, sahibin yanıtları",
  `2bbd4c2a7`): Toplantılar listesi **planlanan, süren ve tutanak bekleyen** toplantıları gösterir, başlangıca göre artan
  açılır. Artan sırada tutanağı yazılmamış eski toplantılar listenin en üstüne gelir [K34]. Süzgeç rozeti bunu sayar. **R4 (§24.58):** açılışta Durum kutusu boş görünür ve bu üç durumu gösterir; hepsi için "Hepsi" seçilir. "Sıfırla" bu açılış hâline döner: süzgeç, arama,
  sütunlar (görünürlük ve yer) ve sıra.
  - **Takvim** (sahip evet dedi, 28 Aralık): takvim bu varsayılanı uygulamaz, geçmiş günler boş görünmesin diye. Durum kutusu
    açılış değerindeyken takvim durum süzmez; kullanıcı başka bir seçim yaparsa takvim de onu uygular [K35]. Takvim iptal
    edilmiş toplantıyı çizmez (`J/calendar.js:18, 36, 120`). Taslak bunu göstermiyor; taslakta takvim açılış süzgecini
    uygular.
- **Tek "Tarih" sütunu** (sahip: «tek sütun yapalım bunu»): aynı günse "10.01.2027 11:30 – 12:00", günler farklıysa iki tarih
  iki satırda. Sıralama başlangıca göredir. Tarih süzgeci iki kutu kalır (başlangıç, bitiş). Dosyada (CSV, Excel) Başlangıç ve
  Bitiş **iki sütun** kalır. Yazdır ve PDF satırlarını sunucunun dosyasından alır (`WJ/diten-datatable.js:1315-1323`), bu yüzden onlarda da iki
  sütundur; ortak dosya değişmez.
- **Sütunlar** [K36]: "Bağlı Görev" (sahip: «Tamam, okey»; akşam kapalı hâlini gördü, beğendi) ve "Katılımcıyım" (sahip evet
  dedi, 28 Aralık) kapalı başlar, sütun menüsünden açılır. **Düzenleyen**, ortak baş harf dairesi ve adla çizilir (`WJ/shared/diten-person-picker.js`,
  `DitenPersonPicker`, değişmez); fotoğraf yok (öneri; onaylanan taslakta baş harf dairesi çizili, ayrı söz yok).
- **Görünümü Kaydet** (sahip Toplantılar listesinde düğmeyi gördü, beğendi; `dt-save-filter-btn`; ortak liste kuralında zorunlu: `.antigravity/agents/frontend-ui-ux.md:88`,
  `.antigravity/rules/frontend-datatable-template.md:24`): Toplantılar listesi `createList`'e `savedView` ile kurulur (örnek
  `WJ/DevEnablement/GoldenReferenceCompact/index.js:100-118`). Süzgeç, sütun, sıra ya da arama kayıtlı görünümden (yoksa
  açılış hâlinden) ayrılınca düğme çıkar; kaydedince kaybolur; sayfa yeniden açılınca kayıtlı görünüm gelir. "Sıfırla"
  kayıtlı görünüme değil **açılış hâline** döner. "Geri" ile dönünce bakılan durum kayıtlı görünümden önce gelir;
  kayıtlıdan (yoksa açılış hâlinden) farklıysa düğme görünür. Takvim süzgeçleri ortak kurulumdan okur (`appliedFilters`).
  - **Kodda ölçüldü** (`WJ/diten-datatable.js`): ortak kurulum açılış hâlinde bütün süzgeçleri boş sayar
    (`createViewState` içindeki `baseline()`, `:426-428`); "değişti mi" karşılaştırması, "Sıfırla" ve ilk uygulama
    (`:1017`, `:1158`, `:1173`) buna dayanır. Dolu bir açılış süzgeci sayfadan verilemez: sayfa sonradan seçtirirse düğme açılışta
    görünür ve "Sıfırla" süzgeci boşaltır. **Ortak dosya değişmeden yapılamaz;** verilmezse davranışı aynı kalan bir seçenek
    (`savedView.baseFilters`) gerekirdi. **R4:** gerekmez; açılış süzgeci §24.58'deki gibi, Durum kutusu boşken sunucudan istenir ve izin 18
    düşer. Önceki metin: (§24.42 izin 18, sahipten ayrıca istenecek). İzin gelmezse açılış süzgeci yazılmaz (liste
    süzgeçsiz açılır); Görünümü Kaydet ve sıra yazılır. O zaman düşen ve değişen satırlar: S38-12'nin açılış yarısı;
    S38-14'ün açılış ve "Sıfırla" rozeti; S38-16'nın Durum ayrımı; S38-43'ün tamamı; qq, rr, uu ve zz sabotajları. S38-38
    kalır.
  - **(ikinci sürüm, §24.60)** **Türler ve Seriler listeleri kapsamdadır** [K36] (sahip evet dedi, 28 Aralık): aynı `createList` kurulumu düğmeyi çizer ve kural onu
    zorunlu kılar. Her biri kendi `pageKey`'iyle kaydeder; açılış hâli süzgeçsiz ve Ad artandır; ortak dosya seçeneği
    istemez.
- **Satır menüsündeki "Düzenle"** yalnız düzenleyebilene çizilir: güncelleme izni ve toplantının düzenleyeni ya da
  `manage-all` sahibi; platform aktörü de kabul edilir (satırın `canManage` değeri, `PA/Services/MeetingWriteAccess.cs`,
  `CanManage`). `createList`'e geçişte bu koşul korunur. İptal edilmiş ve tamamlanmış toplantının satırında "Düzenle" yoktur
  (S31'in kuralıyla aynı).
- **Satır menüsünün sırası** (sahip: «Reddet en altta olması gerekmez mi?»; taslağı görüp kabul etti): Düzenle, Kabul Et,
  çizgi, Reddet. "Başka saat öner" geldiğinde Kabul Et'in altına girer. Menüde yalnız kırmızı satır varsa çizgi yoktur. Simgeler `bx-check-circle` ve `bx-x-circle`'dır. Ortak satır menüsü
  (`WJ/diten-datatable.js:73`, `renderActions`) çizgi çizmez; çizgi §24.42 izin 21'e bağlıdır, gelmezse yalnız sıra ve simgeler
  yazılır.
- 401'de oturum yenileme korunur; Türler ve Seriler'de kesilen küme söylenir.
- Türkçe ekranda sütun menüsünün adı Toplantılar sayfasının verdiği metindir. Rapor tabloyu ortak kurulumla açar; "entries per
  page" ve ikinci arama kutusu çıkmaz (`J/Report/index.js:145`).
- **KALAN:** "Copy to clipboard" İngilizce kalır. Metni ortak dosyadadır (`WJ/dt-defaults.js`, dil eşlemesi `:842-862`);
  bu dilim o dosyaya dokunmaz.
- Formda yer tutucular; boş "Devamı olduğu toplantı" seçim çağrısı yazar (S39'da yerini "Devam toplantısı değil" seçeneği
  alır); tarih biçimi listeyle aynıdır; boş zorunlu alan
  işaretlenir, iletisi altında durur, odak ilk boş alana gider. Tarihsiz görevde alanın adını söyleyen ileti çıkar ve istek
  gitmez (S45 bu pencereyi sonra değiştirir). "Ekle" kişi seçilince görünür kalır; ayrıntı 390'da, rapor 1440'ta yana taşmaz.
- Gündem silme düğmesinin erişilebilir adı vardır; silmeden önce ortak onay penceresi (`showConfirm`) açılır (Ö4).
- **(S53 P3 ile, ikinci sürümden sonra; §24.60)** Rapor CSV'sinde saat şirket saatidir; kişi adı yazılmaz, kimlik numarası kalır (Ö3). **JSON dışa aktarma değişmez:** aynı
  satırlardan yazılır (`PA/Services/MeetingReportExportSerializer.cs`, `ToJson`), saat ofsetli kalır, kişi adı taşımaz; dönüşüm
  yalnız CSV sütununda yapılır. Saat dilimi dışa aktaran kullanıcı için `Features/WorkingHours/IWorkingHoursProvider`'dan **bir
  kez** okunur (örnek okuma `INF/Services/MeetingInviteMailer.cs:310-316`); okunamazsa CSV UTC yazar.
- **(ikinci sürüm, §24.60)** Menü: Toplantılar manifesti tek giriş olur; Türler, Seriler ve Rapor sayfaları üst sayfasızdır (Ö6). **Önce ölçülür:**
  var olan şirketlerin sayfa kayıtları yeniden kayıtta güncelleniyor mu, yetki anahtarları ve yardım bağları aynı kalıyor mu;
  güncellenmiyorsa menü parçası durur ve bildirilir.
- **Hesaplanan durum:** Planlandı ve `StartAt <= şimdi < EndAt` → "Sürüyor"; Planlandı ve `EndAt <= şimdi` →
  "Tutanak bekliyor". Ekranda kural tek dosyadadır (`J/meeting-status.js`, yeni; takvim ve ayrıntı). Listenin süzgeci
  ve satırı aynı kuralı sunucuda hesaplar (S53-3); iki taraf aynı örnek tablosuyla ölçülür. Saklanan `MeetingLifecycle` değişmez. Tutanağı hiç yazılmamış eski toplantılar da "Tutanak bekliyor" görünür (Ö5);
  listenin açılış süzgecine girerler, bildirim gitmez.
- **Hesaplanan durumdan etkilenmeyen okuyucular** saklanan durumu okumaya devam eder: iş takvimi
  (`CalendarMeetingReader.cs:57`), Görev Merkezi davet kartı ve sayacı (`MeetingWorkItemProvider.cs:79`,
  `GetMyWorkCalendarHandler.cs:170`), gözden geçirme kapısı (`ReviewMeetingGateReader.cs:105`), zaman önerileri
  (`MeetingGatewayAdapter.cs:43`, `TimeSuggestionReader.cs:80`).

**Files / areas.** **(İlk sürüm `J/types/`, `J/series/`, `J/Report/`, onların görünümleri ve metinleri, `MeetingManifestProvider.cs`,
`MeetingReportQueryHandlers.cs` ve `MeetingReportExportSerializer.cs` dosyalarına yazmaz; ikinci sürüm, §24.60.)** `J/index.js`, `J/types/index.js`, `J/series/index.js`, `J/Report/index.js`, `J/form.js`, `J/calendar.js`,
`J/task-from-meeting-dialog.js`, `J/meeting-status.js` (yeni), `J/meeting-date.js` (yeni; tek, dile göre yerel, saniyesiz tarih biçimi), `J/series/form.js`, `V/` altında ilgili sayfalar, `R/` resx dosyaları,
`V/_Filter.cshtml`, `V/Index.cshtml`, `V/_DataTable.cshtml`,
`PA/MeetingModels.cs`, `QH/MeetingQueryHandlers.cs` (liste satırının yanıt alanı [K21]; S53 P1'den sonra),
`PA/SelfRegistration/MeetingManifestProvider.cs`, `QH/MeetingReportQueryHandlers.cs` (dışa aktarma işleyicisi),
`PA/Services/MeetingReportExportSerializer.cs` ve testleri, `T/Meetings/MeetingVisibilityScopeHttpMongoTests.cs` (yeni, §24.55).
Yalnız izinle: `WJ/diten-datatable.js` ve `JT/list-factory-state.test.js` (§24.42 izin 18);
`renderActions` (§24.42 izin 21). Yeni ortak görünüm düğmesi (§24.42 izin 20).

**Contract.** Bu dilimde yeni uç yok (sayfalı okuma S53'tedir). `MeetingListItemDto`'nun sonuna varsayılanlı bir alan: çağıranın kendi yanıtı [K21]. `CanManage`
satırda zaten vardır. CSV'nin sütun adları aynı kalır, saat değeri şirket saatine döner. Liste görünümü var olan kişiselleştirme
yoluyla, kullanıcıya özel saklanır (`WJ/personalization-client.js`); yeni uç yok.
**Permissions.** Yeni anahtar yok. Yanıt, yanıt ucunun kuralıdır.
**Tenant isolation.** Değişmez; yeni alan yalnız çağıranın görebildiği satırlarda döner; dışa aktarma ekrandakiyle aynı
görünürlüğü kullanır.
**L10n.** `statusInProgress`, `statusAwaitingMinutes`, `statusFilter`, `errorDueDateRequired`, `deleteAgendaConfirm`, yer tutucu metinleri,
`ColumnVisibility`, `SaveView`, "Tarih" sütunu; satır düğmelerinin toplantı adını taşıyan erişilebilir adları, yanıt düğmeleri, kendi yanıtı, "Yanıtımı bekleyenler" ve okunamayan süzgeç günü
metinleri (adları iş metninde). Kalkan anahtarlar: `Segment`, `SegmentUpcoming`, `SegmentPast` (rapor anahtarları kalır).

**Acceptance criteria**
- [ ] S38-1 — **(İlk sürümde yalnız Toplantılar listesi ve sütun menüsü; kalanı ikinci sürüm, §24.60)** (Dosya yarısı S53 P3'tedir, R4.) Dışa aktarılan dosyada boş ilk sütun ve İşlemler yoktur, Başlık vardır; sütun menüsü sütunları listeler; gizlenen
      sütun dosyaya yazılmaz. Üç listede.
- [ ] S38-2 — **(İlk sürümde yalnız Toplantılar; kalanı ikinci sürüm, §24.60)** [K34] İlk sıralama: Toplantılar başlangıca göre artan; Türler Ad artan; Seriler Ad artan.
- [ ] S38-3 — (elle) Süzgeç, tarih seçici, Arapça görünüm ve Liste/Takvim düğmesi.
- [ ] S38-4 — **(İlk sürümde yalnız Toplantılar listesi; kalanı ikinci sürüm, §24.60)** Türkçe ekranda "Search", "entries per page" ve "Column Visibility" yoktur. **Kalan:** "Copy to clipboard".
- [ ] S38-5 — **(İlk sürümde yalnız 401 yarısı, Toplantılar listesinde; kalanı ikinci sürüm, §24.60)** 401'de oturum yenilenir; Türler ve Seriler'de küme kesilirse söylenir (Toplantılar'ın sayfalaması S53-1'dedir).
- [ ] S38-6 — Boş zorunlu alan işaretlenir ve odak oraya gider; tarihsiz görevde istek gitmez ve alan adı söylenir.
- [ ] S38-7 — **(İlk sürümde yalnız 390'daki ayrıntı ve "Ekle"; kalanı ikinci sürüm, §24.60)** (elle) 390'da ayrıntı ve 1440'ta rapor yana taşmaz; "Ekle" görünür kalır.
- [ ] S38-8 — Gündem silme onaysız istek göndermez; düğmenin adı vardır.
- [ ] S38-9 — **(S53 P3 ile, ikinci sürümden sonra; §24.60)** (R4) Rapor CSV'sinde saat şirket saatidir ve kişi adı yoktur; JSON dışa aktarma bugünküyle aynıdır.
- [ ] S38-10 — **(ikinci sürüm, §24.60)** Menüde Toplantılar bir kez görünür; yetki anahtarları ve yardım bağları aynı kalır.
- [ ] S38-11 — Sabit saatle: başlamadan bir saniye önce "Planlandı", başlangıç anında "Sürüyor", bitiş anında "Tutanak
      bekliyor"; iptal ve tamamlanmış değişmez; liste, takvim, ayrıntı ve süzgeç aynı sonucu verir.
- [ ] S38-12 — Durum süzgeci beş değeri ayırır ve öteki süzgeçlerle birlikte çalışır; Durum kutusu boşken (açılışta da) planlanan,
      süren ve tutanak bekleyen görünür, tamamlanmış ve iptal edilmiş görünmez; "Hepsi" seçilince hepsi görünür, 401'den sonra
      yinelenen istekte de `status` yoktur (R4).
- [ ] S38-13 — Görünürlük kanıt testi (§24.55) yeşildir: aynı yetkili iki kullanıcıdan biri ötekinin toplantısını listede,
      ayrıntıda ve raporda görmez.
- [ ] S38-14 — Süzgeç uygulanınca süzgeç düğmesi ortak kalıptaki sayı rozetini taşır; açılışta ve "Sıfırla"dan sonra rozet
      1'dir (açılıştaki Durum daraltması). "Hepsi" seçiliyken de 1'dir (Durum kutusu doludur); tür de seçilince 2 olur. Sütun gizlenince ve taşınınca sayı
      değişmez.
- [ ] S38-15 — Tarih süzgecinde seçilen ilk ve son gün dahildir. Gün sınırı, listedeki saatlerin gösterildiği saat dilimidir
      (kullanıcının tarayıcısı): ilk gün 00:00 dahil, son günün ertesi günü 00:00 hariç. Bu satır tablonundur; rapor bu satırda
      değildir. Saat dilimi sabit testte: son gün 23:59 görünür, ertesi gün 00:00 görünmez, ilk gün 00:00 görünür.
- [ ] S38-16 — [K23] Takvimde de seçilen son gün dahildir; liste ile takvim aynı süzgeçte aynı toplantıları gösterir
      (S53-5). Ayrımlar: Durum'un açılış değeri (S38-43) [K35] ve takvimin çizmediği iptal edilmiş
      (`J/calendar.js:18, 36, 120`) ve kişinin reddettiği toplantı (`J/calendar.js:18, 124`). Takvimin görünümü değişmez.
- [ ] S38-17 — [K21] Davetli, planlanmış ve bitmemiş toplantının satırında yanıtını görür ve "Kabul Et" ya da "Reddet" ile
      yanıtlar; düzenleyene, davetli olmayana, iptal edilmiş ve tamamlanmış toplantıda ve **bitiş anında ve sonrasında** düğme
      çizilmez, yanıt gitmez.
- [ ] S38-18 — [K21] "Yanıtımı bekleyenler" süzgeci yalnız kendi yanıtı beklenen ve yanıtı hâlâ verilebilen toplantıları
      gösterir; öteki süzgeçlerle birlikte çalışır, sıfırlanınca boşalır ve açık gelmez.
- [ ] S38-20 — Toplantılar sayfasında "Toplantı Türleri" ve "Toplantı Serileri" düğmeleri yoktur; yetkili kullanıcı iki sayfayı
      menüden açar.
- [ ] S38-23 — [K21] (S53 P3 ile, R4) Dışa aktarılan dosyada durum ile kişinin yanıtı ayrı okunur, bitişik çıkmaz.
- [ ] S38-24 — Toplantılar süzgecinde "Yaklaşan / geçmiş" (Dönem) alanı yoktur; adreste ya da kayıtlı görünümde kalan eski
      dönem değeri yok sayılır: liste hata vermez, satır gizlemez, süzgeç rozeti onu saymaz ve "Görünümü Kaydet" bu yüzden
      çıkmaz.
- [ ] S38-25 — Süzgeçte olmayan bir gün başka güne çevrilmez; alan silinirken yazıyla söylenir ve süzgeç kapanmaz.
- [ ] S38-26 — (elle) Telefonda satırın "Detaylar" penceresinden açılan işlem önce o pencereyi kapatır.
- [ ] S38-27 — "Geri" bakılan görünüme, süzgece ve sayfaya döner.
- [ ] S38-28 — [K21] Yanıt isteği yoldayken aynı satırda ikinci basış istek üretmez.
- [ ] S38-29 — [K21] Yanıttan sonra satır ve süzgeç yenilenir; yanıtlanan toplantı "Yanıtımı
      bekleyenler"den çıkar.
- [ ] S38-30 — [K21] Satır düğmesinin erişilebilir adı toplantının başlığını taşır.
- [ ] S38-31 — [K21] Yanıtlanmış satırda bitişe kadar öteki yanıt verilebilir.
- [ ] S38-33 — Satır menüsünde "Düzenle" yalnız güncelleme izni olan düzenleyene, `manage-all` sahibine ya da platform
      aktörüne (`CanManage`) çizilir; güncelleme izni olmayan düzenleyende, izni olup toplantıyı yönetmeyen kişide ve iptal
      edilmiş ya da tamamlanmış toplantının satırında yoktur.
- [ ] S38-34 — "Katılımcıyım" ve "Bağlı Görev" süzgeçleri boş, Evet, Hayır seçenekli tekli seçim kutusudur; Evet ve Hayır iki
      kümeyi ayırır, sıfırlanınca boşalır; liste ve takvim aynı sonucu verir (S38-16'daki ayrımlarla: iptal edilen ve kişinin
      reddettiği toplantı takvimde çizilmez, `J/calendar.js:18, 124`).
- [ ] S38-35 — Tarih süzgeci kutuları `.diten-field` içinde takvim ikonu taşır. (elle) Yazı boyu, kalınlığı ve yüksekliği
      öteki kutularla aynıdır.
- [ ] S38-36 — [K36] "Bağlı Görev" ve "Katılımcıyım" sütunları açılışta gizlidir, sütun menüsünden açılır.
- [ ] S38-37 — "Sıfırla" süzgeci, aramayı, sütunların görünürlüğünü ve yerini ve sırayı açılış hâline döndürür; kayıtlı görünüm
      varken de kayıtlı görünüme dönmez.
- [ ] S38-38 — Toplantılar listesinde açılışta "Görünümü Kaydet" görünmez; süzgeç, sütun, sıra ya da arama değişince çıkar,
      kaydedince kaybolur; sayfa yeniden açılınca kayıtlı görünüm gelir. "Geri" ile dönünce bakılan durum gelir; kayıtlıdan
      farklıysa düğme görünür.
- [ ] S38-39 — **(ikinci sürüm, §24.60)** [K36] Türler ve Seriler listelerinde sütun, sıra ya da arama değişince "Görünümü Kaydet" çıkar, kaydedince kaybolur;
      sayfa yeniden açılınca kayıtlı görünüm gelir.
- [ ] S38-40 — Tablo tek "Tarih" sütunu gösterir: aynı günse gün, başlangıç ve bitiş saati; günler farklıysa iki tarih;
      sıralama başlangıca göredir.
- [ ] S38-41 — Tarih süzgeci iki kutudur; CSV ve Excel dosyasında Başlangıç ve Bitiş iki ayrı sütundur (S53 P3 ile, R4); Yazdır ve PDF'te
      de iki sütundur; "Tarih" sütunu gizlenince dosyada da yoktur.
- [ ] S38-42 — [K36] Düzenleyen sütunu baş harf dairesi ve adı gösterir; fotoğraf için istek gitmez.
- [ ] S38-44 — Görünüm düğmesinde seçili görünüm ekran okuyucuya da bildirilir (`aria-pressed`); yalnız simge görünen genişlikte
      her düğmenin erişilebilir adı vardır. (elle) 1440, 768 ve 375 pikselde ölçüler yukarıdaki gibidir, yana taşma yoktur.
- [ ] S38-45 — Satır menüsünde kırmızı satır (Reddet) en alttadır. İzin 21 gelirse üstünde çizgi
      vardır, menüde yalnız kırmızı satır varsa yoktur; izin gelmezse çizgi yarısı ve sabotajı düşer.
- [ ] S38-43 — [K35] Açılışta takvim geçmiş günlerin tamamlanmış toplantılarını da gösterir; kullanıcı Durum'u değiştirince
      takvim listeyle aynı süzer (S38-16'daki ayrımlarla: iptal edilen ve kişinin reddettiği toplantı takvimde çizilmez,
      `J/calendar.js:18, 124`).

**Failure paths.** Saat dilimi okunamazsa CSV UTC yazar ve sütun değeri bunu belli eder. Liste okunamazsa bugünkü
panel çıkar.

**Tests.** JS liste, form ve durum testleri; manifest, CSV ve görünürlük HTTP testleri. Sabotaj: (a) `exportColumns`'a İşlemler eklenir → S38-1
kırmızı; (b) `colvisColumns`'tan Başlık çıkarılır → S38-1 (liste hiç verilmezse ortak kod `exportColumns`'a düşer ve menü aynı kalır); (c) her listenin (ilk sürümde yalnız Toplantılar'ın) sıralama seçeneği ayrı ayrı kaldırılır → S38-2; (d) `ColumnVisibility` metni
verilmez → S38-4; (e) **(ikinci sürüm, §24.60)** kesilme uyarısı kaldırılır → S38-5; (e2) Toplantılar listesinde 401'de oturum yenileme kaldırılır → S38-5; (f) zorunlu alan işaretlemesi kaldırılır → S38-6;
(g) tarih denetimi kaldırılır → S38-6; (h) onay adımı atlanır → S38-8; (i) (S53 P3 ile) şirket saati dönüşümü kaldırılır → S38-9;
(j) **(ikinci sürüm, §24.60)** manifestteki üst sayfa geri konur → S38-10; (k) sınır `<=` yerine `<` yapılır → S38-11; (l) süzgeç kendi durum kuralını
kullanır → S38-11; (m) Durum isteğe yazılmaz → S38-12; (n) (S53 P3 ile) saat dönüşümü satır nesnesine uygulanır
(JSON da değişir) → S38-9; (o) `CanView`'deki düzenleyen ya da katılımcı koşulu kaldırılıp herkese açılır → S38-13;
(p) rozet güncellemesi kaldırılır → S38-14; (r) saat dilimi isteğe yazılmaz → S38-15 (sınırın hesabı S53-14'tedir); (u) takvim kendi tarih
kuralını kullanır → S38-16; (v) düğme davetli olmayan satıra çizilir → S38-17; (w) "Yanıtımı bekleyenler"
isteğe yazılmaz → S38-18; (z) iki
düğme geri konur → S38-20; (bb) yanıt durum sütunuyla birleştirilir → S38-23; (cc) dönem
alanı geri konur → S38-24; (dd) olmayan gün sonraki güne çevrilir → S38-25; (ee) "Geri" süzgeci
sıfırlar → S38-27;
(ff) bitiş koşulu bitiş anını da açık sayar → S38-17; (gg) süzgeç bitmiş toplantıyı da alır → S38-18; (hh) istek sürerken
düğme açık kalır → S38-28; (ii) yanıttan sonra liste yenilenmez → S38-29; (jj) düğme adı sabit yazılır → S38-30; (kk)
yanıtlanmış satırda düğmeler gizlenir → S38-31; (mm)
"Düzenle" `canManage` koşulu olmadan çizilir → S38-33; (nn) "Hayır" seçimi boş sayılır → S38-34; (oo) tarih kutusundan ikon
kaldırılır → S38-35; (pp) "Bağlı Görev" ya da "Katılımcıyım" sütunu açık başlatılır → S38-36; (qq) açılış süzgeci verilmez →
S38-12; (rr) rozet açılışta gizlenir → S38-14; (ss) "Sıfırla" süzgeci boşaltır ya da kayıtlı görünüme döner → S38-37; (tt)
`savedView` verilmez → S38-38; (uu) "değişti mi" karşılaştırması boş süzgece göre yapılır → S38-38; (vv) **(ikinci sürüm, §24.60)** Türler ya da Seriler
`savedView`'siz kurulur → S38-39; (ww) farklı günlü toplantıda bitiş günü yazılmaz → S38-40; (xx) dosyaya tek "Tarih" sütunu
yazılır → S38-41; (yy) dairenin yerine yalnız ad yazılır → S38-42; (zz) takvim Durum'un açılış değerini uygular → S38-43; (aaa) Yazdır ve
PDF'te Bitiş yazılmaz → S38-41; (bbb) "Geri"de kayıtlı görünüm bakılan duruma üstün gelir → S38-38; (ccc) baş harf
yerine fotoğraf istenir → S38-42; (ddd) "Sıfırla" aramayı geri almaz → S38-37; (eee) "Sıfırla" sütunların yerini geri almaz →
S38-37; (fff) "Sıfırla" sırayı geri almaz → S38-37; (ggg) takvim "Hayır" seçimini uygulamaz → S38-34; (hhh) iptal edilmiş ya
da tamamlanmış satırda "Düzenle" çizilir → S38-33; (iii) `createList`
süzgeç alanlarında `segment` bırakılır (kayıtlı eski değer uygulanır) → S38-24; (jjj) simge düğmesinin adı ya da `aria-pressed` kaldırılır → S38-44;
(kkk) "Reddet" ortaya alınır ya da tek kırmızı satırın üstüne çizgi konur → S38-45.

**Existing tests that break** (okundu, koşulmadı): `createCrudTable` taklidiyle kurulu `meetings-att-fix1`, `meetings-att-fix2`,
`meetings-response-bar`, `meetings-calendar-view`, `meeting-report-screen` JS testleri uyarlanır; `T/Meetings/MeetingManifestProviderTests.cs` beklentisi değişir. CSV değer
testlerine etkisi ölçülmedi.

**Teslim ölçütü:** TÖ ve KÖ. Referans: GoldenReferenceCompact liste ve oluşturma sayfaları.
**Depends on:** S32; S52; Toplantılar listesi için S53 P1; açılış süzgeci için ortak dosya izni gerekmez (R4, §24.58). **Evidence:** E4. **Estimate:** **17,5–28 saat** (orta 22,8); dosya işi düşüldü, liste ve takvimin sunucu moduna geçişi eklendi, çıkarılan [K12] ve [K22] sayılmadı.
Önceki dağılım (18,25–29) yalnız kaynağı gösterir: üç iş metni (saat kaydı
§12) 14,75–22,75: P1 listeler, süzgeç ve durum 6,75–11; P2 form, ayrıntı, rapor ve menü 3,25–4,75; P3 tablodan yanıt ve
"Yanıtımı bekleyenler" [K21] 3,5–5. Liste ekleri 3,5–6,25 (kaba, bu ekin tahmini): S38-33–S38-36 0,75–1,25; açılış görünümü,
takvim ayrımı ve ortak seçenek 1–1,75; tek "Tarih" sütunu ve iki dosya sütunu 0,75–1,5; Görünümü Kaydet (üç liste) 0,75–1,25;
baş harf dairesi ve kapalı sütun 0,25–0,5. Ekler P1'in konusudur; P1'in metni yenilenir ve yeniden incelenir.
Üç metin aynı dalda, sıra
P1 → P2 → P3; her biri ayrı denetlenir ve ayrı commit'lenir.

**Known limits.** Artan sırada, tutanağı yazılmamış eski toplantılar listenin başına gelir [K34]. Raporun gün sınırı ve dosya adındaki gün bu dilimde değişmez (`J/Report/index.js:65-68`; "Sonra" 14).
Süzgecin saat dilimi tarayıcınınkidir; şirket saat dilimiyle farkı bu dilimin konusu değildir. Tutanak ekranındaki tarih
biçimi S36 ve S37'nindir, bu dilimde değişmez. Takvimin tasarımı dışarıdadır; takvimin dil ve hafta başlangıcı ayarı üründe
**ölçülmedi** (denetim 14). Elle yazılan bozuk tarih, Excel dosyası ve okuma yetkisi hiç olmayan hesap sonraki denemeye kalır.

**B1'in sırası.** Yukarıdaki [K21] çakışma sorusu ve S48 göndermeleri kalan Ek B'dedir. Bu dilimde `J/form.js` satırlarının
Oluştur ve Düzenle yarısı S52'den sonra `J/meeting-form.js`'tedir.

### 24.49 S53 — Server-paged meeting list

**Status: draft / not approved.** [K18]: sahip evet dedi (28 Aralık); paket onayı değildir. P3 (yetkili aktarma) sonraki sürümdedir; P2 §24.59'dadır.

**What the user gets.** Toplantı sayısı arttıkça liste yavaşlamaz: ekrana yalnız bakılan sayfa gelir. Arama, süzgeç, sıralama ve
sayılar bütün görülebilir toplantılara bakar. Excel ve CSV dosyası süzülen bütün satırları taşır.

**R4:** aşağıda "P2" denen yetkili dosya aktarımı **P3** oldu ve sonraki sürümdedir; yeni P2, aktarmanın kapatılmasıdır (§24.59).

**İki iş metni.** **P1** sayfalı liste (mutlaka). **P2** Excel ve CSV'nin sunucudan gelmesi (P1'den sonra). 31 Aralık'taki gerçek
sürelerle pay yetmezse ilk kesilecek iş P2'dir. P2 gelene kadar ya da kesilirse
Toplantılar listesinde Yazdır, CSV, Excel, PDF ve Kopyala düğmelerinin **beşi de çizilmez** (`toolbar.exportPermitted: false`,
`WJ/dt-defaults.js:1399-1421`): sunucu modunda beşi de yalnız ekrandaki sayfayı "liste" diye yazar. Bu, liste kuralından sapmadır;
beşini sayan süreli yazılı istisna ister ve sahibe böyle söylenir. **Bu yalnız P2 gecikirse ya da kesilirse olur:** P1 ile P2 aynı yayında
çıkarsa beş düğme hiç kaybolmaz; hedef budur. Kullanıcı yalnız Kopyala'da fark görür: bugün bütün satırları alır, artık ekrandaki sayfayı.

**Behaviour.**
- Liste `createList({ dataMode: 'server' })` ile kurulur (`frontend-datatable-template.md`, "Sunucu modu sözleşmesi"): istek
  `start`, `length`, `search`, `orderBy`, `orderDir`, `draw` ve uygulanmış süzgeçler; cevap `items`, `total`, `filteredTotal`.
- **Bugün** (okundu, `256547923`): işleyici her istekte kiracının bütün toplantılarını, katılımcılarını ve kayıt bağlarını okur
  (`QH/MeetingQueryHandlers.cs`, `GetMeetingListHandler`); ekran bütün sayfaları sırayla ister (`J/index.js`, `listAll`).
- **Sonra:** görünürlük, süzgeç, sıra ve sayfa veritabanı sorgusundadır; sayfalı istekte bağ ve kişi adı yalnız gelen
  sayfanın satırları için, katılımcı satırı ise yalnız **çağıranın kendisi** için okunur. İki ayrım: "Bağlı Görev" süzgeci doluyken eşleşme veritabanında yapılır; tür listesi kısadır, bütünü
  okunur (arama ve sıralama ister). Katılımcı olunan toplantılar kişinin kendi katılımcı satırlarından bulunur.
- **Sayılar yalnız görülebilir kümeyi sayar.** Kural metnindeki "kiracının tüm listesi" burada "çağıranın görebildiği toplantılar"
  diye okunur. "Kim görür" kuralı değişmez; tek yerde kalır ve sorgu ile tek kayıt okuması aynı sonucu verir.
- **Süzgeçler sunucudadır:** Durum (beş değer), tür ve düzenleyen (çoklu), tarih aralığı, "Katılımcıyım" ve "Bağlı Görev" (Evet,
  Hayır), "Yanıtımı bekleyenler" [K21]. Durum sunucu saatine göre hesaplanır; satır hesaplanmış durumu taşır, liste onu yazar,
  böylece süzgeç ile satır ayrışmaz. Kural S38-11'deki kuraldır.
- **Gün sınırı** tarayıcının saat dilimidir (S38-15). Ortak kurulum süzgeç kutusunun değerini olduğu gibi gönderir
  (`WJ/diten-datatable.js:794-804`), bu yüzden ekran günü ve saat diliminin adını yollar, sınırı sunucu hesaplar: ilk gün 00:00 dahil, son
  günün ertesi günü 00:00 hariç. Saat dilimi liste ve dışa aktarma adresinde sabit parametredir (iş metninde denenir). Tanınmayan
  saat dilimi 400 alır.
- **Düzenleyen süzgecinin seçenekleri** sunucudan gelir: yalnız çağıranın görebildiği toplantıların düzenleyenleri. Bugün yüklü
  satırlardan toplanıyor (`J/index.js:112-123`); sayfalı listede bu eksik kalırdı.
- **"Devamı olduğu" toplantının adı** yalnız çağıran o toplantıyı görebiliyorsa satıra yazılır; bugünkü kural korunur (kimlik satırda kalır, ad boş döner).
- **Arama** toplantı adına ve tür adına bakar, düz metindir, büyük küçük harf ayırmaz; aramada i, ı, İ ve I aynı harf sayılır
  ("iş", "İŞ"i; "it", "IT"yi bulur). **Düzenleyen adına bakmaz** (ad başka
  serviste durur); düzenleyen süzgeçten seçilir.
- **Sıralama:** toplantı adı, başlangıç, tür adı ve durum; eşitlikte `Id`. Düzenleyen, "Bağlı Görev" ve "Katılımcıyım" sütunları
  sıralanmaz.
- **Takvim** aynı süzgeçleri aynı sunucu kuralıyla, görünen tarih aralığı için ister; tarayıcıdaki `matchesFilters` kalkar. Kullanıcının tarih süzgeci
  ile görünen aralığın **kesişimi** istenir. Aralık
  kesilirse bugünkü gibi söylenir. Açılış Durum süzgecini takvim uygulamaz [K35].
- Sayfa başına satır sayısı ortak ayardan gelir; bu dilim kendi sayısını yazmaz.
- **P2:** dışa aktarma listenin kendi sorgusudur (aynı süzgeç, arama, sıra ve görünürlük). Görünen sütunlar yazılır; "Tarih" görünürse
  dosyada Başlangıç ve Bitiş iki sütundur (S38-41) ve saatler istekle gelen saat dilimiyle, ekrandaki gibi yazılır. Durum ile kişinin yanıtı ayrı sütundur (S38-23). 50.000 satırdan fazlası kesilmez, reddedilir.

**Files / areas.** P1 yalnız sunucu, web vekili ve istemci çağrısıdır; listeyi ve takvimi sunucu moduna geçirmek S38'dedir (S53-1'in "ikinci sayfa ikinci istek" yarısı, S53-5, S53-9'un ekran yarısı ve sabotaj (h), (l) S38 ile; S53-12 ve sabotaj (r) S53 P2 ile kapanır). P1: `QH/MeetingQueryHandlers.cs`, `PA/MeetingModels.cs`, `PA/Queries/MeetingQueries.cs`, toplantı ve katılımcı depoları
(`IMeetingRepositories.cs`, `MeetingRepositories.cs`), Platform'un ve web'in `MeetingsController.cs` dosyaları,
`J/api.js` ve testleri. P2: dışa aktarma uçları (Platform ve web vekili), sütun listesi, yedi dilde sütun adları ve testleri. Ortak kod
`Diten.BuildingBlocks.ListExport` değişmez.

**Contract.** Sayfalı istek yeni bir okuma biçimidir; adresi iş metninde kesinleşir. Bugünkü `page`/`pageSize` biçimi kalır: Oluştur'un
"Devamı olduğu toplantı" kutusu onu okur (`titlesOnly`). Sayfalı istek saat diliminin adını da taşır. Düzenleyen
seçenekleri ayrı bir okuma ucudur (web vekiliyle); yalnız kimlik ve ad döner. P2: `GET {liste}/export?format=csv|xlsx&columns=…`.
**Permissions.** Yeni anahtar yok; sayfalı liste ve düzenleyen seçenekleri listenin okuma anahtarını ister. **R4:** dosyaya aktarma okuma
anahtarıyla açılmaz; `platform.meetings.export` ister ve her aktarma denetim kaydına yazılır (§24.59, S53 P3).
**Tenant isolation.** Her sorgu ve her sayı `TenantId` ile sınırlıdır.
**L10n.** P1: yeni metin beklenmez. P2: sütun adları ekrandakiyle aynı sözcüklerdir (yedi dil).

**Acceptance criteria**
- [ ] S53-1 — Liste bir istekte yalnız istenen sayfayı alır; ikinci sayfa ikinci istektir; aynı anda başlayan toplantılar sayfalar
      arasında yinelenmez ve kaybolmaz.
- [ ] S53-2 — Çağıranın göremediği toplantının varlığı hiçbir yanıttan anlaşılmaz: `items`, `total`, `filteredTotal`, arama, süzgeç,
      düzenleyen seçenekleri, kaynak toplantının adı, dışa aktarma ve hata yanıtları, o toplantı hiç yokken verilenle aynıdır. Tek ayrım bugünkü
      gibidir: devam toplantısının satırı kaynağın kimliğini taşır, adını taşımaz. `read-all` sahibi hepsini görür.
- [ ] S53-3 — Sabit saatle beş durum süzgeci S38-11'in sınırlarını verir; satırın durumu süzgeçle aynıdır.
- [ ] S53-4 — Arama ad ve türde bulur, büyük küçük harf ayırmaz ("iş" → "İŞ", "it" → "IT"); `.*` gibi yazı düz metin sayılır.
- [ ] S53-5 — Liste ve takvim aynı süzgeçte aynı toplantıları verir (S38-16'daki ayrımlarla).
- [ ] S53-6 — Tanınmayan sıra alanı, sıra yönü ya da 1–500 dışındaki `length` 400 alır.
- [ ] S53-7 — Başka kiracının toplantısı ne satırda ne sayıda vardır.
- [ ] S53-8 — Sayfalı liste ve takvim isteğinde kişi adı yalnız gelen satırların düzenleyenleri için okunur; bağ da yalnız gelen satırların
      kimlikleriyle okunur ("Bağlı Görev" süzgeci doluyken eşleşme veritabanında yapılır, yalnız bağ okuması genişler). Süzgeç ne olursa olsun
      katılımcı olarak yalnız çağıranın **kendi**, silinmemiş satırları okunur; başka kişinin katılımcı satırı bu isteklerde, düzenleyen
      seçeneklerinde ve dışa aktarmada okunmaz. Dışa aktarmada bağ ve ad, süzülen satırlar için okunur. Sayfa doluyken çağıranın katılmadığı
      toplantılar artınca okunan bağ, ad ve katılımcı kaydı artmaz; kendi satırları katıldığı toplantı sayısıyla büyür (bilinen sınır).
      Toplantıdan çıkarılan kişi, düzenleyen ya da `read-all` sahibi değilse o toplantıyı listede, sayıda ve dosyada görmez. Eski
      `page`/`pageSize` biçimi bu satırın dışındadır.
- [ ] S53-13 — Düzenleyen süzgeci yalnız çağıranın görebildiği toplantıların düzenleyenlerini verir.
- [ ] S53-14 — S38-15'in gün örnekleri (23:59 dahil, 00:00 hariç, yaz saati geçişi) sunucuda tutar; tanınmayan saat dilimi 400 alır.
- [ ] S53-9 — [K21] "Yanıtımı bekleyenler", "Katılımcıyım" ve "Bağlı Görev"in Evet ve Hayır değerleri sunucuda ayırır.
- [ ] S53-10 — (P3, R4) Dosyada süzülen bütün satırlar, görünen sütunlar ve ekranın sırası vardır; "Tarih" iki sütundur; saatler ekrandakiyle aynıdır.
- [ ] S53-11 — (P3, R4) Tanınmayan sütun 400, 50.000'den fazla satır 413 alır; formül gibi başlayan hücre etkisiz yazılır.
- [ ] S53-12 — **(Üç liste de S53 P2 ile kapanır; ölçümü R-5'tir, §24.59)** S53 P3 ve `platform.meetings.export` yokken Toplantılar, Türler ve Seriler listelerinde Yazdır, CSV, Excel, PDF ve Kopyala düğmesi yoktur (R4); süzgeç ve Görünümü Kaydet durur.

**Tests.** Gerçek Mongo'lu HTTP testleri ve JS testleri. Sabotaj: (a) sayfa sınırı kaldırılır → S53-1; (b) sıranın sonundaki `Id` kaldırılır
→ S53-1 (test kayıtları `Id` sırasının tersine ekler ve tam sırayı karşılaştırır); (c) `total` görünürlük koşulu olmadan sayılır → S53-2; (d) `filteredTotal` aynı biçimde → S53-2; (e) dışa aktarma görünürlük
koşulu olmadan okur → S53-2; (f) bitiş anı "Sürüyor" sayılır → S53-3; (g) arama kalıp olarak yorumlanır → S53-4; (h) takvim Durum'u göndermez →
S53-5; (i) sıra alanı denetimi kaldırılır → S53-6; (j) `TenantId` koşulu kaldırılır → S53-7; (k) bağlar bütün toplantılar için okunur →
S53-8; (l) "Hayır" gönderilmez → S53-9; (m) dosya yalnız sayfayı yazar → S53-10; (n) sütun denetimi kaldırılır → S53-11; (o) üst sınır
denetimi kaldırılır → S53-11; (p) etkisizleştirme atlanır → S53-11; (r) beş düğmeden biri açık bırakılır → S53-12; (s) düzenleyen
seçenekleri görünürlük koşulu olmadan okunur → S53-13; (t) kaynak toplantının adı görünürlüğe bakılmadan yazılır → S53-2; (u) sınır UTC
gece yarısından ya da 24 saat eklenerek hesaplanır → S53-14; (v) `orderDir` ya da `length` denetimi kaldırılır → S53-6; (w) "Yanıtımı
bekleyenler" bitmiş toplantıyı da alır → S53-9; (x) arama görünürlük koşulu olmadan sayar → S53-2; (y) `read-all` yok sayılır → S53-2;
(z) kişi adı bütün toplantılar için okunur → S53-8; (aa) Türkçe harf eşleşmesi kaldırılır → S53-4;
(bb) takvim kullanıcının tarih süzgecini göndermez → S53-5; (cc) tanınmayan saat dilimi UTC sayılır → S53-14; (dd) dosya saati UTC yazar →
S53-10; (ee) çağıranın kendi satırları yerine bütün katılımcılar okunur; (ff) sayfadaki toplantıların bütün katılımcıları okunur; (gg) silinmiş
katılımcı satırı da sayılır → S53-8. Test, veritabanından dönen katılımcı satırlarının kişisine bakar: çağırandan başka kişi varsa kırmızıdır;
yalnız cevaba ya da sayıya bakmak yetmez.

**Existing tests that break** (okundu, koşulmadı): `MeetingQueryHandlerTests.cs` (bellekteki depo taklitleri), `meetings-calendar-view`,
`meetings-att-fix1` ve `meetings-att-fix2` uyarlanır; görünürlük ve sayfalama beklentileri gevşetilmez.

**Teslim ölçütü:** TÖ (liste ve takvim, S38 ile birlikte) ve KÖ. **Depends on:** S33 P1'in ucu. **Evidence:** E5 (gerçek Mongo).
**Estimate:** P1 8–13,5 saat (orta 10,75; düzenleyen seçenekleri içinde); P2 2,5–4 saat (orta 3,2).

**Known limits.** "Devamı olduğu toplantı" kutusu bugünkü gibi bütün başlıkları ister ve eski okuma yolunu kullanır; toplantı
çoğalınca o kutu yavaşlar. Bugün kaç toplantıda yavaşladığı ölçülmedi. "Bağlı Görev" süzgeci doluyken okuma daha pahalıdır. P2'den sonra Kopyala yalnız ekrandaki sayfayı alır. Sayılar istekler arasında değişebilir.

### 24.50 S39 — Form order and duration

**Status: draft / not approved.** [K2][K3] (ekran taslağı).

**What the user gets.** Formu "ne, ne zaman, kim, nerede" diye doldurur; süreyi seçer, bitişi görür.

**Behaviour.**
- Yerleşim (`row g-4`): sol sütun `col-12 col-lg-8` **Ne, Ne zaman, Gündem, Hazırlık görevleri, Açıklama**; sağ sütun
  `col-12 col-lg-4` **Kim, Nerede, Daha fazla**. Telefonda sıra DOM sırasıdır (Kim ve Nerede, Açıklama'dan sonra). Gündem kartı
  S25 ile, Hazırlık görevleri kartı S26 ile görünür; boş bölüm konmaz. Kart açıklamaları ve sınıflar §24.6 R3 kuralı 9'dadır (yorum 26, 27).
- **Kart açıklamaları** (sahip, 27 Aralık akşamı: «Ne zaman, kime de ve nerede de bir description ekleyelim. Açıklamaya
  description eklenebiliyorsa ekle.»; gezi kaydı "Gezi baştan: 2. sayfa, Oluştur", taslak `d29b443a7`). Başlık `mb-1`, altında
  `card-section-desc mb-4` (`.antigravity/rules/frontend-form-template.md:120-122`; sınıf `backbone-custom.css:3618`'de var).
  Hangi kartta açıklama olacağı sahibin sözüdür; metinler taslaktandır; yedi dil:

  | Kart | Açıklama | Kaynak |
  |---|---|---|
  | Ne zaman | "Toplantının günü, saati ve süresi." | sahibin sözü |
  | Kim | "Toplantıya davet edilecek kişiler." | sahibin sözü |
  | Nerede | "Toplantının yeri ve çevrim içi bağlantısı." | sahibin sözü |
  | Açıklama | "Katılımcıların toplantıdan önce bilmesi gerekenler." | sahibin sözü |
  | Ne | "Toplantının adı ve türü." | sahip evet dedi (28 Aralık) [K37a] |

  "Daha fazla" açıklamasızdır (sahibin sözü). Gündem ve Hazırlık görevleri kartları açıklamalarını kendi dilimleriyle (S25,
  S26) getirir. Açıklama kutusunun örnek yazısı "Örneğin: Gelmeden önce okunacak belgeler" olur (sahip evet dedi, 28 Aralık [K37a]).
  "Nerede" metni S44 olmadan da doğrudur: bugünkü "Yer" alanı görüntülü görüşme bağlantısı da alır (`LocationPlaceholder`).
  - **`V/_Form.cshtml`:** saat kaydı §14'teki dokunmama kararı yalnız **sayfa başlığı bloğu** içindir (netleştirme: saat kaydı
    §17): dosyanın başındaki başlık, yol izi, Vazgeç ve Kaydet. Formun kartlarını S39 ve sonraki form dilimleri değiştirir;
    kart açıklamaları o bloğa dokunmaz. **Çakışma yok.**
- Süre: 15, 30, 45, 60, 90, 120 dakika ve "Bitişi ben seçeyim". Seçenek bitiş saatini içinde yazar ("1 saat · bitiş 11:00";
  yorum 13). Bitiş başlangıç + süreyle dolar; elle seçilen bitiş başlangıç değişince **korunur**; aynı günde bitiş ≤ başlangıçsa
  alanın altında hata durur ve istek gitmez.
- "Bitişi ben seçeyim" seçilince Gün, Başlangıç, Süre, Bitiş **tek sırada** durur; süre kendiliğinden hesaplanır
  ("2 saat 15 dk"). Telefonda ikişerli (yorum 14).
- **"Başka gün bitiyor"** anahtarı (`form-check form-switch`) alanların altındadır. Açıkken Süre yerine **Bitiş günü** ve
  **Bitiş** gelir; dört alan tek sıradadır (yorum 15, 21). Birden çok güne yayılan kayıtlı toplantı düzenlemede anahtar açık gelir.
- **Çok gün uyarısı:** yalnız bitiş günü anahtarla **elle** seçilmiş ve toplantı **16 saatten uzunsa** (Zaman Çizelgesi ile aynı
  sınır) küçük uyarı: "Toplantı birden çok güne yayılıyor. Her günün saati ayrıysa her gün için ayrı toplantı açın." Kaydetmeyi
  engellemez. Gece yarısını aşan kısa toplantıda uyarı yerine bitişin yanında "(ertesi gün)" yazar.
- Saat: 15 dakikalık listeden seçilir, 14:10 gibi bir saat yazılabilir; arama kutusunda ipucu vardır, yazılan saat sırasına
  girer. Gün ortak tarih seçicisiyle (`DitenDateField`) seçilir ve elle de yazılabilir.
- Tür, süre ve devam listeleri ürünün select2 bileşenidir (yorum 1, 3); açılan liste alandan geniş ve kesik değildir (yorum 2);
  sekizden az seçenekli listede arama kutusu yoktur. Bütün süre seçenekleri kaydırmadan görünür (ortak sınıf ister, §24.42).
- **Kişi kutusu:** ortak `diten-people-search.js` ile kurulur (açılış listesiyle [K6a] `options` yerine `transport`;
  aşağıda). İki harften sonraki aramanın kapsamı ve satırın dört alanı **değişmez**. Aramanın şirketler arası kapsamı ve satırda şirket adı bu
  parçada yoktur; ayrı karardır (kalan Ek B, [K6]).
- **Açılış listesi** [K6a] ("mutlaka", sahip 27 Aralık 2026): kutu, yazmadan, çağıranın **kendi şirketinden** en çok 20 kişiyi
  "Şirketinizdekiler" başlığıyla gösterir; kaydırınca devam etmez. **Bugün iki harfle görülenden fazla kişi ya da alan
  göstermez.** Yalnız **boş** istek istisnadır ve yalnız Toplantılar'ın kişi ucundadır; bir harflik istek eskisi gibi
  reddedilir (400 `PEOPLE_SEARCH_TOO_SHORT`); Görevler'in araması değişmez (`API/Controllers/MeetingsController.cs:255-262`;
  `TF/DecisionMakerLookup.cs:30, 132-134`).
  - **Sunucu yolu:** `GetMeetingAttendeeLookupHandler` (`QH/MeetingQueryHandlers.cs:328-338`) boş istekte (`ids` yok;
    `search` boş, boşluk ya da hiç yok) Görevler'in kişi sorgusunu `GetTaskAssignmentPersonLookupQuery` (`Purpose: Decision`)
    çağırır, `AssignablePersonDto.LegalEntityId` ile çağıranın şirketine süzer, ada göre en çok 20 satır alır ve bugünkü dört
    alana indirir. Öteki istekler Görevler'in işleyicisine gitmeyi sürdürür. **MOD-0024 dosyası değişmez.**
  - **Kodda okundu:** iki harfli arama da aynı sorgudan okur (`TF/DecisionMakerLookup.cs:151`); sorgu, çağıranın
    kiracısındaki etkin pozisyon atamalarını kişi başına bir satırla döner. Şirkete süzülen 20 satır bunun alt kümesidir;
    kişi arama sınırı genişlemez.
  - **Çağıranın şirketi:** aynı cevapta çağıranın kendi satırının (`ICurrentUserContext.UserId`) `LegalEntityId` değeri,
    yani asıl atamasının bağlı olduğu birimin şirketidir
    (`TF/Handlers/QueryHandlers/GetTaskAssignmentPersonLookupHandler.cs:112, 158`). Çağıranın satırı (pozisyonu) ya da
    şirketi yoksa **liste boştur**; hata değildir.
  - **Rehber ve önbellek:** adlar Görevler'in aramasındaki kuralla çözülür (`BoundedDisplayNames`) ve aynı dizin önbelleği
    kullanılır (`TF/DecisionMakerDirectoryCache.cs`: kiracıya anahtarlı, 60 saniye; "rehbere ulaşılamadı" bilgisi 10 saniye;
    yalnız adları eksiksiz çözülen liste saklanır). Adlar eksik çözülmüş ve hiç kimse adlandırılamamışsa 503
    `PEOPLE_DIRECTORY_UNAVAILABLE` döner ve kutu arama hatasını söyler. Görevler'in işleyicisi değişmediği için bu adımlar
    Toplantılar'ın işleyicisinde ayrıca yazılır; iki yolun aynı davrandığı testle gösterilir.
  - **Ekran:** ortak `DitenPeopleSearch.options` iki harften kısa aramayı göndermez
    (`WJ/shared/diten-people-search.js:75, 88, 91`). Aynı dosya `transport`'u ayrıca dışa verir ve onda uzunluk koşulu yoktur
    (`:47-73, 115`). Bu yüzden sayfa kendi select2 ayarını `J/meeting-form.js`'te verir: asgari uzunluk 0; boş yazıda açılış listesi
    ve başlığı; bir harfte istek gitmez ve "en az iki harf" yazar; iki harften sonra arama. Ortak dosya **değişmez**. Bu yol
    yetmezse ortak dosyaya, varsayılanı aynı kalan bir seçenek için dosya izni **ayrıca sorulur** (§24.42 izin 17).
  - İkinci onaylayanın sözü, 26 Aralık 2026 (CT · 4Modul'ün aktardığı biçimiyle): «Kişi arama: evet. … açılışta kendi şirketi
    en çok 20 satır» (gezi kaydı, "Ek B incelemesinin istediği kaynak satırları", `2bbd4c2a7`).
  - "Yalnız Toplantılar ucu" ve "bugünkü dört alan" **bizim daraltmamızdır**, ikinci onaylayanın sözü değildir. Başka uca ya da
    alana genişlerse ikinci onaylayana yeniden sorulur.
  - `.antigravity` kural metni sahibin ayrı iznini ister (§24.42 izin 14); **o izin gelmeden [K6a]'nın kodu başlamaz.**
- "Devamı olduğu toplantı" "Daha fazla" bölümündedir (açılıp kapanması süre kalırsa [K4]; o gelene kadar bölüm açık durur) ve
  yalnız oluşturmadadır; satır **ad ve tarih** yazar, yalnız
  görülebilen toplantılar listelenir (yorum 8). Temizleme çarpısı yerine "Devam toplantısı değil" seçeneği vardır. "Daha fazla"
  oku açılınca döner (`.task-collapse-chevron`). Düzenlemede yalnız bu bölüm gizlenir (`createOnlySection`; satırı S52'den sonra yeniden ölçülür).
- **Düzenlemede "Kim" kutusu kilitlidir:** kişilerin adları okunur, kişi araması yapılmaz. Altındaki yazı toplantının ayrıntı
  sayfasına giden bir bağlantıdır; kaydedilmemiş değişiklik varsa gitmeden önce ortak onay penceresi sorar, yoksa sormaz.
  Kilidin açılması kalan Ek B'dedir (S41 P2); o yapılmazsa bu hâl kalır.
- **Davet sayısı yazısı yoktur** (yorum 10): ne formun üstünde ne Kaydet'in yanında, oluşturmada da düzenlemede de.
- **Zorunlu sayacı** ortak sayaçtır (`WJ/custom/required-fields-tracker.js`, `_LayoutTenantShell` yüklüyor): ad, tür, gün,
  başlangıç ve süre sayılır (5); "Bitişi ben seçeyim" seçilince Bitiş de sayılır (6); "Başka gün bitiyor" açıkken Süre yerine
  Bitiş günü ve Bitiş sayılır (6). "Nerede", yer ve bağlantı zorunlu değildir ve sayılmaz (yorum 7).
- Boş ya da hatalı alanda üstte özet, alanın altında ileti, odak ilk hatalı alanda; ileti alana `aria-describedby` ile bağlıdır.
  Sayaç "Hata: 1" yazar; özet alan düzeldikçe güncellenir, hata kalmayınca kapanır.
- Uyarı kutuları ürünün küçük uyarısıdır (`alert … dt-inline-alert`) (yorum 11).
- Açıklama düz metin kutusudur (4000) ve kendi kartındadır (yorum 9).
- "Nerede" kartında "Yer" alanı ve S32'nin "Google Meet'i aç" bağlantısı durur; seçim düğmeleri ve bağlantı alanı S44'ündür.
- **İki görünüm için yazılı istisna** [K32]: simgesiz Açıklama kutusu (yorum 9) ve telefonda altta ikinci Vazgeç/Kaydet.
- **Katılımcısız kayıt** [K30]: kayıttan sonra bir kez "Toplantı kaydedildi. Katılımcı yok, davet gitmedi." bildirimi çıkar.
  Formdaki davet yazısı değildir; o yazı yorum 10 ile kalkmıştır. Onaylı `Paket`'in S33-10 satırındaki "davetten söz edilmez"
  cümlesi buna göre değişir (§24.54.5).
- **Geçmiş gün** [K31] (sahip koşullu evet dedi, 28 Aralık: «Ben geçmişte yaptığım bir toplantıyı da girebileceğim. Katılımcılarını da
  seçebileceğim. Gerekirse notlarımı da alacağım. Ve tutanağını da tutacağım … Eğer oysa evet.»). Oluştur'da geçmiş günler takvimde
  kapalıdır. "Ne zaman" kartındaki "Bu toplantı zaten yapıldı" anahtarı kapalı başlar; açılınca yalnız bitmiş toplantı yazılır,
  "Kimseye davet gitmez. Kaydettikten sonra tutanağını yazabilirsiniz." görünür ve Hazırlık görevleri kartı çizilmez; S26 ile ilk cümle "Kimseye davet gitmez, hazırlık görevi açılmaz." olur (yedi dil). Notlar bugün Açıklama'ya
  ya da gündeme yazılır; Tutanak sayfasındaki Notlar alanı S37 P2 ile gelir (§24.57). Bugün başlamış ama bitmemiş toplantı anahtarsız yazılır; bugün bitmiş toplantı anahtarsız
  da yazılabilir ve onaylı paketteki `pastDateWarning` uyarısını gösterir. Düzenle'de anahtar yoktur, geçmiş gün kapatılmaz ve eski toplantının günü yerinde kalır. Sunucu kuralı değişmez (S33: bitmiş
  toplantıya davet gitmez). Kaba +2–3,5 saat (§24.7 toplamındadır).
  - **Kayıttan sonra** (sahip, 28 Aralık: «geriye doğru bir tarih toplantıyı create ettiğim zaman toplantıyı bitirme adımlarının hepsi karşıma direkt … gelmesi
    lazım»). Yalnız anahtarla yazılan toplantıda, tutanak yazma
    yetkisi olana kayıttan sonra var olan Tutanak sayfası, ötekine Ayrıntı açılır (CT · 4Modul uygun buldu, 28 Aralık); katılanlar, kararlar, karardan görev ve yayımlama oradadır.
    S25'ten önce, Ayrıntı'da doldurulan tür gündeminin kaybolmadığı ölçülür. Kaba +0,5–1 saat (yönlendirme ve testi; §24.7 toplamında yoktur).
  - **Katılımcı nereden görür:** posta ya da bildirim gitmez; toplantıyı kendi listesinde ve takviminde, yayımlanan tutanağı toplantının Ayrıntı sayfasında görür.
    Yayımdan sonra toplantı listenin açılış hâlinden düşer; Durum süzgeci "Tamamlandı" ya da "Hepsi" seçilince görünür. Takvimde açılışta görünür.
  - **Zaman çizelgesi:** bugün öneri yalnız daveti kabul edene çıkar. Düzenleyen kendi toplantısında kabul etmiş sayılır, öneri alır; davet
    gitmeyen katılımcı yanıt veremez ve tutanakta "Katıldı" işaretlense de öneri almaz. Bunu değiştirecek iş MOD-0280'in D8-M önerisidir (henüz pakette yok); bu parçanın işi değildir.
- **Dört küçük parça "süre kalırsa"dır** [K4]; satırları bu parçadadır, işin sonunda ve yalnız süre kalırsa yazılır:
  açılıp kapanan "Daha fazla" (S39-19'un ok yarısı; alanlar açık durur), hesaplanan süre yazısı (S39-15'in süre yarısı), çok gün
  uyarısı (S39-5), elle saat yazma (S39-9 ve S39-17'nin saat yarıları; 15 dakikalık liste kalır). [K4] "hayır" ise dördü de
  işin içindedir.

**Files / areas.** `V/_Form.cshtml`, `V/Create.cshtml`, `V/Edit.cshtml`, `V/_IndexL10n.cshtml`, `J/meeting-form.js` (S52), `R/` resx,
`JT/meetings-form-order.test.js` (yeni). `WJ/shared/diten-datefield.js`, `WJ/shared/diten-people-search.js` kullanılır,
değişmez. [K6a] için `QH/MeetingQueryHandlers.cs`, gerçek sunucu testi (`T/Meetings/`, yeni; adı iş metninde) ve kişi
kutusunun JS testi (`JT/meetings-attendee-search.test.js`); `API/Controllers/MeetingsController.cs` yalnız gerekirse (uç,
yetki ve hız sınırı aynı kalır). [K6a] MOD-0024 dosyasına dokunmaz. Kişi ucu dışında sunucu değişmez;
ortak dosya işi yalnız §24.42'de izin verilirse.

**Contract.** Toplantı istek alanları aynıdır; kişi ucu yalnız açılış listesi için boş isteği kabul eder [K6a]. **Permissions.**
Değişmez. **Tenant isolation.** Kişi listesi çağıranın kiracısıyla sınırlıdır.
**L10n.** `sectionWhat`, `sectionWhen`, `sectionWho`, `sectionWhere`, `sectionMore`, `duration*`, `endByHand`, `endsAnotherDay`,
`endDay`, `nextDay`, `multiDayWarning`, `noFollowUp`, `timeSearchHint`, `personSearchHint`, `ownCompanyPeople` [K6a],
`savedNoAttendees` [K30], `errorSummaryFields`, `sectionWhenDesc`, `sectionWhoDesc`, `sectionWhereDesc`,
`sectionDescriptionDesc`, `sectionWhatDesc` ve `descriptionPlaceholder` [K37a]; kilitli
kişi kutusunun bağlantı yazısı ve çıkış sorusunun metinleri (adları iş metninde). [K31]: `alreadyHeld`, `alreadyHeldHint`,
`pastDayNeedsSwitch`, `alreadyHeldNotEnded` (kesin adları iş metninde), yedi dil.

**Acceptance criteria**
- [ ] S39-1 — Masaüstü sütunları ve telefon sırası yukarıdaki gibidir; boş gündem ve görev kartı yoktur. Sıra testle ölçülür.
- [ ] S39-2 — 10:00 + 45 dakika 10:45 yazar; elle seçilen bitiş başlangıç değişince kalır; aynı günde bitiş ≤ başlangıçta hata
      durur, istek gitmez.
- [ ] S39-3 — İki güne yayılan toplantı anahtar açık olarak açılır; dokunulmadan kaydedilince başlangıç ve bitiş aynı kalır.
- [ ] S39-4 — Kaydet isteğinin alanları bugünküyle aynıdır.
- [ ] S39-5 — [K4] Uyarı, elle seçilmiş bitiş gününde 16 saatte görünmez, 16 saat 1 dakikada görünür; süre listesinden seçilen
      toplantıda görünmez; uyarı varken kaydetme çalışır.
- [ ] S39-6 — Düzenlemede yalnız "Daha fazla" bölümü (devam alanı) gizlidir; kişiler ve öteki kartlar görünür.
- [ ] S39-7 — (davranış) Boş alanda odak ve ekran okuyucu bağı çalışır; telefonda altta Kaydet vardır [K32].
- [ ] S39-8 — Tür, süre ve devam alanlarının üçü select2 ile kurulur; üçü de açılır.
- [ ] S39-9 — [K4] Saat listesinin adımı 15 dakikadır ve 14:10 yazılıp kaydedilir. (elle) Açılan liste alanın genişliğini aşmaz,
      kesilmez.
- [ ] S39-10 — Sayaç: boş formda x/5; iki alan dolu 2/5, hepsi 5/5; "Bitişi ben seçeyim" 6/6; anahtar açıkken 6 alan; tür
      silinince bir eksilir; "Nerede", yer ya da bağlantı değişince sayı değişmez.
- [ ] S39-11 — Devam listesinin satırı ad ve tarih taşır; görülemeyen toplantı listede yoktur.
- [ ] S39-12 — Formda davet sayısı yazısı yoktur.
- [ ] S39-13 — Formdaki her uyarı `dt-inline-alert` taşır; (elle) uyarı yüksekliği tek satırda küçük uyarınınkidir (36 piksel).
- [ ] S39-14 — Anahtar açıkken Süre görünmez, Bitiş günü ve Bitiş görünür; dört alan masaüstünde tek sıradadır.
- [ ] S39-15 — [K4] Süre seçeneği bitiş saatini yazar; "Bitişi ben seçeyim"de Bitiş aynı sırada açılır ve süre hesaplanır.
- [ ] S39-16 — Gece yarısını aşan kısa toplantıda "(ertesi gün)" yazar.
- [ ] S39-17 — [K4] Gün elle yazılabilir; yazılan saat listede sırasında durur.
- [ ] S39-18 — Bir harfle arama yapılmaz ve kutu bunu söyler; iki harften sonra bugünkü kapsamda aranır. Sekizden az
      seçenekli listede arama kutusu yoktur.
- [ ] S39-19 — [K4] Devam alanında temizleme çarpısı yoktur, "Devam toplantısı değil" seçilebilir; "Daha fazla" oku döner.
- [ ] S39-21 — Bir hatada sayaç "Hata: 1" yazar; son hata düzelince özet kapanır.
- [ ] S39-22 — Form sayfalarında satır içi stil ve sayfaya özel CSS yoktur; yerleşim ve kart açıklaması §24.6 R3 kuralı 9 sınıflarını taşır.
- [ ] S39-23 — Okunamayan gün başka güne çevrilmez: alan boşalır, "Gün okunamadı. 05.01.2027 gibi yazın." yazar; takvim simgesi
      takvimi açar, Esc yalnız takvimi kapatır.
- [ ] S39-24 — "Bitişi ben seçeyim"e geçerken seçili süre gece yarısını aşıyorsa "Başka gün bitiyor" kendiliğinden açılır.
- [ ] S39-25 — Düzenlemede kişi kutusu kilitlidir, adlar görünür ve kişi isteği gitmez. Altındaki bağlantı o toplantının
      ayrıntısını açar: değişiklik yokken sorusuz, varken bir kez sorarak; vazgeçilince yazılanlar yerinde kalır. Oluşturmada
      bağlantı yoktur. 
- [ ] S39-26 — [K30] Katılımcısız kaydedilen toplantıda kayıttan sonra bir kez "Katılımcı yok, davet gitmedi" bildirimi çıkar;
      katılımcılı toplantıda çıkmaz.
- [ ] S39-27 — [K6a] Kutu yazmadan açılınca yalnız çağıranın kendi şirketinden en çok 20 kişi gelir; gelen her kişi ve her alan,
      aynı çağıranın iki harfle aramada görebildiklerinin içindedir (gerçek sunucu testi).
- [ ] S39-28 — [K6a] Boş istek yalnız Toplantılar'ın kişi ucunda, açılış listesi için cevaplanır; bir harflik istek aynı
      uçta reddedilir ve ekrandan gitmez; Görevler'in kişi araması boş ve bir harflik istekte reddeder.
- [ ] S39-29 — [K6a] Pozisyonu ya da şirketi olmayan çağıranda açılış listesi boş gelir, hata gösterilmez.
- [ ] S39-33 — [K31] Anahtar kapalıyken geçmiş gün takvimden seçilemez, yazılınca reddedilir ve ileti anahtarı söyler; bugün seçilir.
- [ ] S39-34 — [K31] Anahtar açıkken ileri gün seçilemez; bitişi henüz gelmemiş toplantıda istek gitmez, ileti çıkar. Uygun olmayan gün,
      anahtar değişince boşalır.
- [ ] S39-35 — [K31] Anahtar açıkken katılımcı, gündem ve Açıklama yazılıp kaydedilir; kayıt sonrası üçü de Ayrıntı'dadır, kimseye posta
      gitmez (gerçek sunucu testi) ve durum "Tutanak bekliyor"dur. Gündem yarısı S25 ile ölçülür, S39'un tesliminde aranmaz.
      Katılımcılar `Pending` yazılır, `Accepted` yazılmaz (düzenleyen bugünkü gibi `Accepted`); tutanak bugünkü yayımlama yolundan geçer; başlangıç ve
      bitiş kişinin yazdığı gerçek saatlerdir (D8-M önerisinin zaman çizelgesi için istediği üç koşul).
- [ ] S39-36 — [K31] Bu toplantının tutanağı yazılır, seçilen kişiler "Katıldı" işaretlenir ve yayımlanır; katılımcı toplantıyı ve tutanağı açar,
      aynı kiracıda katılımcı olmayan 404 alır.
- [ ] S39-37 — [K31] Anahtar açıkken Hazırlık görevleri kartı yoktur ve o karta yazılmış satır istekle gitmez; anahtar kapanınca satırlar geri gelir. S26 ile birlikte anahtarın altındaki yazı "hazırlık görevi açılmaz" der (yedi dil). S26 ile
      ölçülür (kart o dilimle gelir), S39'un tesliminde aranmaz.
- [ ] S39-38 — [K31] Bugün süren toplantı anahtarsız ve uyarısız, bugün bitmiş toplantı anahtarsız ve `pastDateWarning` ile kaydedilir (uyarı
      yarısı S33'ün ekranıyla ölçülür). Düzenle'de anahtar yoktur, geçmiş gün kapatılmaz ve eski toplantının günü değişmeden kaydedilir.
- [ ] S39-39 — [K31] Anahtarla yazılan toplantı kaydedilince tutanak yazma yetkisi olana Tutanak sayfası, ötekine Ayrıntı açılır; anahtarsız toplantıda
      bugünkü gibi Ayrıntı açılır. Türün gündemi iki yolda da kayıttadır. Tutanak adresi `?held=1` işaretini taşır (A-10 bunu okur).
- [ ] S39-30 — [K6a] Rehbere ulaşılamaz ve hiç kimse adlandırılamazsa açılış isteği 503 `PEOPLE_DIRECTORY_UNAVAILABLE` alır;
      kutu arama hatasını söyler, formun öteki alanları kullanılır.
- [ ] S39-31 — Ne zaman, Kim, Nerede ve Açıklama kartlarının başlığı altında yukarıdaki açıklama vardır (yedi dil): başlık
      `mb-1`, açıklama `card-section-desc mb-4`. "Daha fazla" kartında açıklama yoktur.
- [ ] S39-32 — [K37a] "Ne" kartında açıklama vardır ve Açıklama kutusu yukarıdaki örnek yazıyı gösterir (yedi dil).

**Failure paths.** Sunucu reddinde yazılanlar kalır ve ileti alanın altında ya da üstte durur.

**Tests.** JS form testi; S39-35 ve S39-36 için gerçek sunucu testi (`T/Meetings/`, yeni; adı iş metninde). Sabotaj: (a) iki kartın sırası değiştirilir → S39-1 kırmızı; (g1) geçmiş gün anahtarsız seçilebilir → S39-33;
(g2) bitiş denetimi kaldırılır → S39-34; (g3) bitmiş toplantıya davet gönderilir ya da katılımcı yazılmaz → S39-35; (g4) görme kuralından
katılımcı koşulu çıkarılır, sonra kural tümden kaldırılır → S39-36; (g5) gizli kartın satırları gönderilir, sonra yazıdan "hazırlık görevi açılmaz" çıkarılır → S39-37 (S26 ile); (g6) anahtar
değişince gün boşaltılmaz ya da ileri gün açık kalır → S39-34; (g8) süren toplantı bitmiş sayılır → S39-38; (g9) katılımcı `Accepted` yazılır → S39-35; (g10) başlangıç ya da bitiş kayıt anına çekilir → S39-35 (yayımlama yolu S39-36 ile
ölçülür); (g11) yetki koşulu kaldırılır ya da her toplantıda Tutanak açılır → S39-39; (g7) gün sınırı Düzenle'ye de uygulanır → S39-38; (b) süre hesabı elle seçileni ezer →
S39-2; (c) sıra denetimi kaldırılır → S39-2; (d) bitiş günü başlangıç gününden kurulur → S39-3; (e) isteğe alan eklenir ya da
çıkarılır → S39-4; (f) uyarı eşiği kaldırılır ya da uyarı kaydetmeyi durdurur → S39-5; (g) gizleme bütün sütuna verilir →
S39-6; (h) bir listede select2 kurulmaz → S39-8; (i) yazılan saat reddedilir → S39-9; (j) bir zorunlu alandan `required`
kaldırılır ya da "Yer"e eklenir → S39-10; (k) satırdan tarih çıkarılır → S39-11; (l) sayı yazısı geri konur → S39-12; (m)
uyarının sınıfı çıkarılır → S39-13; (n) anahtar açıkken Süre gizlenmez → S39-14; (o) bitiş yazısı seçenekten çıkarılır →
S39-15; (p) "(ertesi gün)" kaldırılır → S39-16; (q) tarih alanı yazmaya kapatılır → S39-17; (r) arama eşiği kaldırılır →
S39-18; (s) temizleme çarpısı geri konur → S39-19; (u) özet bir kez yazılıp
güncellenmez → S39-21; (v) bir karta satır içi stil eklenir → S39-22; (y) okunamayan gün denetimi
kaldırılır → S39-23; (z) gece yarısı denetimi kaldırılır → S39-24; (aa) bağlantının değişiklik denetimi
kaldırılır, sonra her basışta sorulur → S39-25; (bb) kutunun kilidi kaldırılır → S39-25; (cc) bildirim her kayıtta çıkar ya
da hiç çıkmaz → S39-26; (dd) açılış listesine başka şirketten kişi ya da fazladan alan katılır → S39-27; (ee) kısa istek
istisnası Görevler'in aramasına da verilir → S39-28; (ff) bir
harflik istek de boş istek gibi cevaplanır → S39-28; (gg) kutu bir harfte istek gönderir → S39-28; (hh) şirketi olmayan
çağırana süzülmemiş liste döner → S39-29; (ii) adlar çözülemediğinde adsız liste 200 döner → S39-30; (jj) pozisyonu olmayan
çağırana süzülmemiş liste döner → S39-29; (kk) bir kartın açıklaması kaldırılır ya da başlığı `mb-4` kalır → S39-31; (ll)
"Daha fazla"ya açıklama eklenir → S39-31; (mm) bir dilde açıklama anahtarı boş bırakılır → S39-31; (nn) "Ne" kartının
açıklaması ya da örnek yazı kaldırılır → S39-32.

**Existing tests that break.** `createOnlySection` ve alan sırasına dayanan `meetings-attendee-search` ve `meetings-online-link`
(S32) testleri uyarlanabilir; S52'nin FJ-9 testi ("`meeting-form.js` kendi kişi aramasını yazmaz") [K6a] ile adlı biçimde değişir; `meetings-attendee-search`'ün katılımcı kutusunda asgari uzunluk beklentisi [K6a] ile değişir.
Koşulmadı.

**Teslim ölçütü:** TÖ ve KÖ. Referans: GoldenReferenceCompact Create ve Edit; ekran taslağı (ürün kodu değildir). Denetçiden listeleri
açması, düğmelerin üzerine gelmesi ve aslıyla ölçmesi de istenir.
**Depends on:** S38; S32'nin son commit'inde yeniden ölçüm; [K2]; açılış listesi [K6a] parçası için `.antigravity` kural
metninin sahip izni (§24.42 izin 14). **Evidence:** E3. **Estimate:** **13,75–22 saat** ([K31] +2–3,5 dahil): 9,5–14,5 (iş metninin ölçümü; bağlantı
ve çıkış sorusu 0,5 bunun içindedir; ilk tahmin 6,5–12 idi) + açılış listesi [K6a] 2–3,5 (kaba: saat kaydı §15'in 1,25–2,25'i ve sunucu yolu ile sayfanın kendi kutu ayarı için
0,75–1,25) + kart açıklamaları 0,25–0,5 (bu ekin tahmini; iş metni ölçümü değil). S39-26 [K30]
0,25–0,5 saat ektir (kaba; toplamda yoktur).

**Known limits.** Telefonda Kim ve Nerede, Açıklama'dan sonra gelir (sayfaya özel sıralama yazılmaz). Hatalı tekli select2'de
simgenin yazıyla aralığı ortak stil işidir (§24.42). Küçük uyarının simge hizası (yorum 12) Destek'in işidir.

### 24.51 Ortak gündem satırı — 1. parça (S25'ten hemen önce)

**Status: draft / not approved.** Sahip dosya iznini verdi (27 Aralık 2026, CT · 4Modul aktardı): yalnız `WJ/shared/diten-checkitem.js` ve testi
(§24.42 izin 1). **Bu ek onaylanmadan kod yazılmaz.**

**What the user gets.** Tek başına görünen bir değişiklik yoktur; S25'in gündem satırları bunun üstüne kurulur.

**Behaviour.** Ortak satıra ve ekleme satırına seçenekler eklenir: düzey ve kanıt gizlenir; madde metni yerinde düzeltilir; bir
satır "düzeltilemez" işaretlenir; ekleme alanının görünür etiketi verilir. **Seçenek verilmezse çıktı bugünküyle birebir
aynıdır.**

**Files / areas.** `WJ/shared/diten-checkitem.js` ve testi. `backbone-custom.css` ve `WJ/shared/diten-related-records.js` için
izin yoktur.

**Acceptance criteria**
- [ ] S25-O1 — Seçenek verilmeyen `row` ve `addRow` çağrılarının çıktısı bugünküyle birebir aynıdır.
- [ ] S25-O2 — Gizleme seçeneğiyle satırda ve ekleme satırında düzey ve kanıt düğmesi DOM'da yoktur.
- [ ] S25-O3 — Yerinde düzeltmede Enter yeni metni bildirir; Esc ve boş metin eski metni geri getirir, bildirim gitmez.
- [ ] S25-O4 — Düzeltilemez satır düzeltmeye açılmaz; taşıma ve silme çalışır.
- [ ] S25-O5 — Ekleme alanı verilen görünür etiketi taşır.

**Tests.** JS satır testi. Sabotaj: (a) bir seçeneğin varsayılanı değiştirilir → S25-O1 kırmızı; (b) gizleme ekleme satırında
uygulanmaz → S25-O2; (c) Esc yeni metni bildirir → S25-O3; (d) "düzeltilemez" işareti yok sayılır → S25-O4; (e) etiket
yazılmaz → S25-O5.

**Depends on:** bu ekin onayı. S39'u beklemez: dosyaları ayrıdır. **Evidence:** E3. **Estimate:** 1,75–3 saat (saat kaydı §13); S25'ten 0,75–1,25 saat düşer.
2. parça S40 ile gelir (2–3,25 saat; Ek B §5 S40).

### 24.52 S43 — A cancelled or moved meeting does not block a new one

**Status: draft / not approved.** [K10]. `Paket`'in S28-10 ve S33-8 satırlarını değiştirir (§24.54.1).

**What the user gets.** İptal ettiği ya da saatini değiştirdiği toplantının yerine aynı bilgilerle yenisini açar; davet gider.

**Behaviour.** Oluşturma anahtarıyla bulunan kayıt **artık geçerli değilse** — iptal edilmiş, ya da anahtarın beş değerinden
(düzenleyen, tür, başlangıç, bitiş, başlık) biri kayıtta artık farklı — aynı değerlerden sıradaki anahtar üretilir (sıra
1–20; ilkiyle birlikte **21 anahtar**) ve onunla bulunur ya da oluşturulur. Eski kayda yazılmaz; tekil dizin
(`INF/Persistence/Schema/PlatformSchemaManifest.Meetings.cs:81-85`) ve veri değişmez. **Yer ve katılımcılar anahtarda
yoktur**: yalnız onlar farklıysa bugünkü cevap (200 ya da 409) kalır. Tamamlanmış ve değerleri aynı kayıt geçerlidir.
21 anahtarın hepsi geçersiz kayda çıkarsa 409 `MEETING_CREATE_CONFLICT`. Yeni kural yalnız komuttaki bir seçenekle (`CreateSuccessorWhenStale`) açılır ve **varsayılan kapalıdır**:
yalnız normal oluşturma ucu ve görevin gözden geçirme köprüsü açar; devam, seri ve başka her çağıran kapalı kalır.
Aynı anda iki istekte tek toplantı açılır; kaybeden 200 ya da 409 alır. Başarısız olan istek hiçbir şey yazmaz.

**Files / areas.** `PA/Services/MeetingIdempotencyKeyResolver.cs` ve arayüzü, `CH/MeetingCommandHandlers.cs` (oluştur),
`CreateMeetingCommand` (yalnız komutta, istekte olmayan, varsayılanı kapalı seçenek), `API/Controllers/MeetingsController.cs`
(normal oluşturma açar), `CH/MeetingTaskBridgeCommandHandlers.cs` (köprü açar),
`T/Meetings/MeetingCreateCommandGuardTests.cs` (yeni seçenek muhafızın listesine girer) ve öteki testler. Ekran değişmez.

**Contract.** İstek ve cevap alanları aynı; geçersiz kayıtta 200/409 yerine 201. **Permissions.** Değişmez.
**Tenant isolation.** Arama kiracı içindedir. **L10n.** Yeni metin yok.

**Acceptance criteria**
- [ ] S43-1 — İptal edilen toplantı aynı değerlerle açılınca yeni kimlik, 201 ve davet; eski kayıt iptal kalır. Görebilen ve
      göremeyen çağıran için aynı.
- [ ] S43-2 — Saati ya da başlığı değiştirilen ya da düzenleyeni devredilen toplantının eski değerleriyle yenisi açılır.
- [ ] S43-3 — Yalnız yeri ya da kişileri farklı istek yeni kayıt açmaz (bugünkü cevap).
- [ ] S43-4 — Değişmemiş kayıt, saklanıp geri okunduktan sonra da geçerli sayılır (zaman değerleri aynı).
- [ ] S43-5 — İki eşzamanlı istek tek toplantı ve tek davet takımı bırakır; hem ilk açılışta hem iptal sonrası (gerçek Mongo).
- [ ] S43-6 — İkinci kez iptal edilip üçüncü kez açılabilir; 21 anahtarın hepsi geçersizse 409.
- [ ] S43-7 — Seçeneği açmayan çağıran bugünkü gibi davranır: seri üretimi iptal edilmiş tekrarı yeniden açmaz; S28-8'in ve
      S34-3'ün devam satırları değişmeden yeşildir.
- [ ] S43-8 — Normal oluşturma ucu ve gözden geçirme köprüsü yeni kuralı uygular.

**Failure paths.** Yazma başarısızsa bugünkü cevap; eski kayda dokunulmaz.

**Tests.** İşleyici, HTTP ve gerçek Mongo testleri. Sabotaj: (a) geçerlilik denetimi kaldırılır → S43-1 kırmızı; (b) yalnız
iptal denetlenir → S43-2; (c) yer de karşılaştırılır → S43-3; (d) zaman karşılaştırması ham metinle yapılır → S43-4 (testte
saklanan biçimi farklı olan bir değer kullanılır); (e) sıra anahtarı rastgele üretilir → S43-5; (f) sıra 1'de durdurulur →
S43-6; (g) seçeneğin varsayılanı açık yapılır → S43-7; (h) köprü ya da uç seçeneği açmaz → S43-8.

**Existing tests that break.** İptal edilmiş kaydı tekrar gönderen test görülmedi (`MeetingCreatePathHttpMongoTests.cs`,
`MeetingCommandHandlerTests.cs` okundu; koşulmadı).

**Teslim ölçütü:** TÖ ve KÖ (denetçi iptal edip yeniden açma yolunu gezer). Referans: GoldenReferenceCompact Create; yeni ekran yok,
yan yana görüntü kayıt sonrası sayfadır.
**Depends on:** S33 sunucu parçası; S28-10; denetim kaydı §24.3 R1-D12'deki gibidir. **Evidence:** E5. **Estimate:** 3,5–5 saat;
kulenin denemesi +0,25–0,5.

**Known limits.** İptalden ya da değişiklikten sonra gelen istek yeni bir oluşturma sayılır. Silinmiş kayıtların anahtarı bu
dilimin konusu değildir. Yeni kural yalnız seçeneği açan yollarda geçerlidir (S34-3 aynen kalır). Görevde gözden geçirme bağı varken köprü bugünkü 200 ya da 409
cevabını verir; yeniden açma S46'dadır. S43-8'in köprü yarısı, göreve bağı olmayan iptal edilmiş kayıtla ölçülür.

### 24.53 S50 — Consistent removal of people / types / series

**Status: draft / not approved.** [K17]. Sahip sözü ve ikinci onay gelmeden kod yazılmaz (silme davranışı ve veritabanı dizini).
**Bu ekte yalnız P1 vardır:** katılımcı
dizini ve tek işlemde çıkarma. Tür, seri ve görev bağı dizinleri (P2; S50-5, S50-6) kalan Ek B'dedir. DL-50 ancak P2 ile kapanır.

**What the user gets.** Toplantıdan çıkarılan kişi her seferinde aynı biçimde çıkarılır ve yeniden eklenebilir.

**Uygulama notları (kod okundu, koşulmadı).**
- Uygulama açılışta önce eski dizinleri düşürür, sonra bildirilenleri kurar (`PlatformSchemaMigrations.RunAsync`;
  `SchemaCollection.ApplyAsync`). Aynı adla farklı tanım açılışı **durdurur**. Açılış bakımı kapalı çalışan kipte dizinler
  değişmez.
- Yeni kuralın var olan veriyle uyumu iş metninde ölçülür.

**Behaviour.**
- Katılımcı dizini yeni adla kurulur; tekillik yalnız silinmemiş kayıtlarda aranır. Eski ad açılışta düşürülür.
- Kişi çıkarma ve toplantının sürümü tek işlemde yazılır; posta işlemden sonra gider.
- Aynı kişi aynı anda iki kez çıkarılırsa yalnız biri 200 olur; öteki istek hiçbir şey yazmaz.
- Silinmiş kayıtların hiçbiri değişmez ve kalıcı silinmez.
- Tutanak sürümlerinin dizini bu işin dışındadır.

**Files / areas.** `PlatformSchemaManifest.Meetings.cs`, `PlatformSchemaMigrations.cs` (ortak dosya, §24.42 izin 13),
`DOM/Repositories/IMeetingRepositories.cs`, `INF/Persistence/Repositories/MeetingRepositories.cs`,
`CH/MeetingCommandHandlers.cs`, `T/Meetings/` ve `T/Schema/` testleri.

**Contract.** İstek ve cevap alanları aynı. **Permissions.** Değişmez. **Tenant isolation.** `TenantId` anahtarın başında
kalır. **L10n.** Yeni metin yok.

**Acceptance criteria**
- [ ] S50-1 — Ekle, çıkar, ekle, çıkar, ekle, çıkar: üç çıkarma da 200 verir, kişi listede yoktur, üç silinmiş kayıt durur
      (gerçek Mongo).
- [ ] S50-2 — Aynı kişi aynı toplantıda iki canlı kayıt olamaz; eş zamanlı iki eklemeden biri yazılır.
- [ ] S50-3 — Silme yazımı başarısızsa toplantının sürümü ve kaydı önceki hâlindedir, posta gitmez.
- [ ] S50-4 — Eski sürüm çakışmasında 409 döner ve kişi toplantıda kalır.
- [ ] S50-7 — Eski katılımcı dizini ve silinmiş katılımcı kayıtları olan veritabanında açılış durmaz, eskisi yoktur, yenisi vardır;
      ikinci açılış da sorunsuzdur.
- [ ] S50-8 — İki kiracıda aynı kişi birbirini etkilemez.

**Failure paths.** Silme yazılamazsa istek başarısız olur; yarım kayıt kalmaz. İşlem kullanılamıyorsa istek genel hatayla biter: hiçbir şey yazılmaz, posta gitmez;
yeni neden kodu ve metin eklenmez. Sonucu öğrenilemeyen bir kopmada çıkarma yazılmış olabilir; ekran yeniden okununca doğru hâli görünür.

**Tests.** Gerçek Mongo ve işleyici testleri. Sabotaj: (a) katılımcı dizini eski hâline döner → S50-1 kırmızı; (b) tekillik
kaldırılır → S50-2; (c) silme işlemin dışına alınır → S50-3; (d) sürüm koşulu kaldırılır → S50-4; (g) eski dizin düşürülmez → S50-7; (h) `TenantId` anahtardan
çıkar → S50-8.

**Existing tests that break.** Dizin adını bekleyen testler: `T/Meetings/MeetingRepositoryMongoTests.cs`,
`MeetingSeriesMongoTests.cs`, `RecordLinkRepositoryMongoTests.cs`, `T/Persistence/MongoSchemaResidueHealer*Tests.cs`,
`LockProofChild.cs` (arama sonucu; hangisinin kırılacağı iş metninde ölçülür).

**Canlı adımı (ayrı satır, ayrı izin).** Geçişte eski sunucu önce durur, sonra tek sunucu açılır; dizin açılışta kendiliğinden değişir.
Eski sürüme dönüş, aynı kişinin aynı toplantıda en çok bir silinmiş kaydı varken yapılabilir; dönmeden önce ölçülür, geri dönmek için kayıt silinmez. Canlı koşulu (ayrı sahip izni ve
CK-2), S50'yi taşıyan sürümün bütününün koşuludur.

**Teslim ölçütü:** KÖ (ekran değişmez). **Depends on:** S43 (aynı dosya, yalnız sıra); sahip sözü; ikinci onay; §24.42 izin 13.
**Evidence:** E5. **Estimate:** 3,25–5 saat (iş metninin ölçümü); kulenin iki açılış denemesi +0,25–0,5.

**Known limits.** `DeletedAt` yazımı S49'dadır.

### 24.54 R3'ün değiştirdiği cümleler

Satır numaraları R3'ten önceki metnindir (`60a07e60…`). Değişiklikler yerlerinde de yazılıdır ("R3" notları). 24.54.2 yoktur (B1'de de yok).

#### 24.54.1 S43 ile S28-10 ve S33-8 (satır satır)

| `Paket` satırı | Paketteki cümle (öz) | [K10] "evet" ise geçerli olan |
|---|---|---|
| 4534-4542 (S28-10, "Replay branch") | Bulunan kayıt için görebilen 200, göremeyen sabit 409 alır | Yalnız **geçerli** kayıt için. Geçersiz kayıtta herkes için yeni toplantı (201) |
| 4543-4545 ("Why 409 with a fixed body") | Gövde, kayıt "cancelled or not" aynıdır | İptal edilmiş kayıt artık 409 doğurmaz (21 anahtarın hepsi geçersizse dışında); gizlilik cümlesi aynen kalır |
| 5335 (S33-8, 1. durum) | İptal edilmiş eski kayıt: 200 ve uyarı | **S43:** 201, yeni toplantı ve davet |
| 5335 (S33-8, 2. durum) | Saati değişmiş eski kayıt: 200 ve uyarı | **S43:** 201, yeni toplantı ve davet |
| 5335 (S33-8, 3. ve 4. durum) | Bir kişi fazla / farklı yerle aynı veri: 200 ve uyarı | **S33 kalır** (yer ve kişiler anahtarda yok) |
| 5380 (S33, Known limits) | İptal edilmiş toplantı aynı veriyle açılamaz | Düşer |
| 5806 (§24.43) | Aynı başlık ve saatle yeniden açılamaz | Düşer |
| 5419 (S34-3) | İptal edilmiş devam aynı bilgiyle: uyarı | **S34 kalır** (devam yolu seçeneği açmaz) |
| 420-423 (`Paket` K11 ilkesi) | Yeniden gönderilen oluşturma **ilk** sonuçla cevaplanır | Yalnız ilk kayıt **geçerliyken**; değilse sıradaki anahtarla (ilkiyle 21 anahtar) yeni kayıt. Seçeneği açmayan yollarda bugünkü cümle kalır |
| 512-513 (§13, yeniden gönderilen oluşturma) | Aynı toplantı kimliği, ikinci satır yok | Aynı sınırla; geçersiz kayıtta yeni kimlik |
| 700 ve devamı (§16 `Paket` K11 kabul satırları) | Görebilen çağıran aynı kimliği alır | Aynı sınırla; göreve ait satır (`Paket` K11 görev açma) **değişmez** |

[K10] "hayır" ise sağ sütun yürürlüğe girmez. S33-8'in (o) sabotajı iki kalan durumla yine kırmızı yapar.

#### 24.54.3 S25'in başlama koşulu

| `Paket` | Paketteki cümle (öz) | Yeni cümle |
|---|---|---|
| 3306, 3308-3311, 3440, 3788-3790 (Q23, Q28) | Soru açık; S25 cevapsız başlamaz | Cevaplandı (sahip, 29 Ekim 2026; kaynak `docs/roadmap/plans/meetings-mod0357-work-list-2026-10-27.md:336-348`): **Q23 evet**, kütüphane sahibinin incelemesi koşulu sürer; **Q28 C**: gizli olmayan toplantıda `Description` için yalnız alan adı, `Title`, `Location` ve gündem `Text` için önceki ve sonraki değer |

Koşul yerine gelmiştir; kütüphane sahibinin incelemesi S25 iş metninin başlama koşulunda ayrıca yazılır.

#### 24.54.4 S50 P1 ile değişen

| `Paket` | Paketteki cümle (öz) | Yeni cümle [K17] |
|---|---|---|
| 3179–3184 ("Subtype index defect") | Tür ve seri dizininin düzeltmesi ayrı satırla bir DL-1 düzeltmesidir | Bu madde DL-50'de (S50) ele alınır. P1 yalnız katılımcı dizinini değiştirir; tür ve seri dizinleri P2'ye kadar bugünkü gibi kalır. |

1407 ve 2688'inci satırlar bu parçada değişmez; onları P2 değiştirir.

#### 24.54.5 S33 ile değişen

| `Paket` | Paketteki cümle | Bu ekle değişen |
|---|---|---|
| satır 5291 (S33) | `pastDateWarning`, Oluştur formunda geçmiş zamanlı toplantının uyarısıdır | Uyarı yalnız bugün bitmiş ve anahtarsız yazılan toplantıda çıkar; geçmiş gün "Bu toplantı zaten yapıldı" anahtarıyla girilir [K31] |
| S33-10, satır 5341 | "A meeting with no attendees mentions no invitation." | Katılımcısız kayıttan sonra bir kez "davet gitmedi" bildirimi çıkar [K30] |

**S33 P1'in bilinen sınırları** (§24.7 S33 satırı, madde 3):
- Güncelleme, iptal, çıkarılma ve düzenleyen değişikliğinin cevabı davet sonucunu taşımaz.
- Sonradan eklenen kişinin takvim dosyası yalnız o gönderimin alıcılarını listeler.
- İptal postasının ve seri davetinin bitmiş oturumlardaki kapsamı bu parçanın konusu değildir.
- Ekran yarısı, adresi okunamayan kişi için kesin "adresi yok" demez.
- Gerçek posta ve kişi diziniyle deneme ayrı bir adımdır.

#### 24.54.6 S38 ve S53 ile değişenler

| `Paket` | Paketteki cümle | Yeni cümle |
|---|---|---|
| satır 445 (§9, liste) | "DataTable list (`/Meetings`): upcoming/past segment, filters for meeting type, organizer, "I am an attendee", date range, and linked-task presence" | Dönem (upcoming/past) segmenti yoktur. Süzgeçler: Durum, tür, düzenleyen, "Katılımcıyım", "Bağlı Görev", tarih aralığı ve "Yanıtımı bekleyenler" [K21] |
| satır 212 (CQRS, Queries) | "`GetMeetingList` (upcoming/past + filters — see §9 DataTable)" | "`GetMeetingList` (server-paged: search, filters, sort and counts over the meetings the caller may see — see §9 DataTable)" [K18]. Dönem ayrımı yalnız tarayıcıdaydı ve kalkar |
| satır 3145 (§24.23 madde 7) | `data_mode` yazılı değil; paket `Meetings` için `server`, `MeetingTypes` için `client` öneriyor | Toplantılar `data_mode: server`; Türler ve Seriler `data_mode: client`, `data_mode_max_rows: 200` (öneri) [K18] |
| satır 441–444 (§9, manifest) | "`IsNavigationVisible: true` for the top-level `/Meetings` list only"; "`/Meetings/Types` is `IsNavigationVisible: false` (reached from the list's settings entry, per §2a)" | `/Meetings/MeetingTypes` (bugünkü adres) ve `/Meetings/Series` yan menüdedir (`IsNavigationVisible: true`, `MeetingManifestProvider.cs:131-155`, main `1a4a09d44`); yalnız liste değil, Türler, Seriler ve Rapor da menüde görünür. İki sayfaya menüden ulaşıldığı ölçülünce liste sayfasındaki iki düğme kalkar (S38-20) [K29a] |
| §23.2 (Rapor sayfası) | "`ParentPageCode: MEETINGS`" | **(ikinci sürüm, §24.60)** S38'den sonra Türler, Seriler ve Rapor sayfaları üst sayfasızdır; S38'deki ölçüm izin verirse (Ö6). B1 §6'da yoktu, inceleme ekledi |

#### 24.54.7 S52 ile değişenler

| `Paket` | Paketteki yer | Yeni |
|---|---|---|
| 351 (dosya listesi) | `form.js` | `form.js` ve `meeting-form.js` |
| 3597 (S25) | `form.js` (agenda list) | Oluştur'daki gündem `meeting-form.js`'tedir |
| 5296 (S33) | `Meetings/form.js` | Oluştur `meeting-form.js`, Ayrıntı `form.js` |

#### 24.54.8 Eski metinle uyum (B1 §6'da yoktu; bağımsız incelemenin bulguları)

- Aynı tekrar kuralını yineleyen satırlar (§24.5 "Create replay…", S25-6, S25-7, S28-8 "create replay" ve S28 hata yolları), S43
  yürürlüğe girince **yalnız normal oluşturma ucu ve görevin gözden geçirme köprüsü için** geçerli kayıtla sınırlı okunur. Devam toplantısı,
  seri ve seçeneği açmayan her yol için bu satırlar değişmez (S43-7).
- S52'den sonra öteki dilimlerin (S20, S22, S23, S26, S27) Oluştur ve Düzenle için andığı `form.js`, `meeting-form.js` diye okunur.
- Şu yerlere R3 notu konuldu: §9 (yollar), §23.2, §24.3 R1-D12, §24.6 (kural 12 ve davet sonucu tablosu), §24.7 (S25 ve S33 satırları, şerit,
  kesme sırası), §24.26 (c), §24.28 ve §24.36 (bağlılıklar, testler, dosyalar), §24.44, §25 (üç yer), §26 (DL-1, DL-25).

### 24.55 Görünürlük kanıt testi (S38-13)

`T/Meetings/MeetingVisibilityScopeHttpMongoTests.cs` ›
`Same_permission_two_units_each_sees_only_own_meetings_and_read_all_sees_all`: iki ayrı birimde aynı yetkili iki kullanıcı
birbirinin toplantısını listede ve raporda görmez, ayrıntıda 404 alır; hiçbir toplantının parçası olmayan üçüncü kişi kayıt görmez;
`read-all` sahibi hepsini görür. Test var olan davranışı ölçer; kapsam kuralını değiştirmez. Kapsam cümlesi ve kural istisnası
kalan Ek B'dedir ([K33]).

---

### 24.56 S51 — A decision keeps its task link

**Status: draft / not approved.** Sahip 28 Aralık'ta kabul etti. Karardan görev yalnız yayımlanmış tutanaktan açılır (sahip,
29 Aralık). Onay, gelen kutusu ve karardan toplantı açma sonraki sürümdedir. Bu dilim ikinci onaylayanın bu metne vereceği
onaydan önce yazılmaz.

**What the user gets.** Karardan açılan görev, tutanak düzeltilse, kararlar eklense, silinse ya da yer değiştirse de kendi kararının
altında kalır. Bir karar tek görev taşır.

S36 ana dala S51'siz gitmez. S51'den önce bir sürüm canlıya çıkacaksa taslakta görevi olan karar ve ondan öncekiler
kaldırılamaz; ekran nedenini yazar. S51 ile S36 birlikte giderse bu ara koruma yazılmaz.
- [ ] S51-K0 — (J; yalnız ara koruma yazılırsa) D-2'nin görevi varken D-1 ve D-2'de çöp kutusu yoktur, neden yazar; D-3'te vardır. D-1'in metni silinip kaydedilirse istek 0'dır. Sabotaj: denetim yalnız görevi olan satıra bakar; boş satır düşer.

**Behaviour.**

- Her karar satırı, sunucudan geldiği bağ değerini (`RecordLinkId`) kayıtta ve düzeltmede geri gönderir; bağ o satırda kalır.
- Bağlı bir kararı silen istek bunu **açıkça** söyler (`RemovedRecordLinkIds`).
- Sunucu son sürümdeki bağlarla karşılaştırır: satırlardaki ve silinenlerdeki bağlar son sürümün bağlarıdır, yinelenmez,
  kesişmez ve birlikte son sürümün bütün bağlarını örter. Değilse 409 `MEETING_MINUTES_CONCURRENCY_CONFLICT`; hiçbir şey
  yazılmaz.
- **Karardan görev yalnız yayımlanmış tutanaktan açılır.** Taslaktaki karardan gelen istek 409 `MEETING_MINUTES_NOT_PUBLISHED` alır; görev, bağ ve posta oluşmaz.
- **Bağ nerede durur.** Görev açılırken toplantı–görev bağı, kararın hangi sürümden ve hangi koddan geldiğini de taşır (`DecisionVersionNumber`, `DecisionCode`; ikisi birlikte dolu ya da ikisi birlikte boş).
  Görev ile bağın yazılması bugünkü sırayla yapılır; tutanak sürümüne hiçbir şey yazılmaz. Yayımlanmış sürüm değişmediği için bu ikili hep aynı kararı gösterir.
- **Kararın bağı** tek yerde hesaplanır: satırda saklı `RecordLinkId` varsa odur; yoksa sürüm numarası ve kodu o satırı gösteren bağdır. Tutanağın okunması, düzeltmenin örtme denetimi ve görev açma aynı
  hesabı çağırır. Aynı kararı iki bağ gösterirse en eskisi (eşitlikte kimliği küçük olan) geçerlidir.
- **Düzeltmede taşınma.** Ekran satırın bağını geri gönderir, sunucu onu yeni sürümün satırında `RecordLinkId` olarak saklar. Sonraki düzeltmelerde de aynı yol çalışır; karar yer değiştirse, metni ya da kodu değişse bağ kendi kararındadır.
- **İstek, sürümün numarasını taşır** (`MinutesVersionNumber`; `DecisionCode` varsa zorunlu). Satırın `Version` değeri kullanılmaz: her düzeltme yeni satırdır ve `Version` baştan başlar, iki sürümde aynı olabilir.
- **Görev açma sırası:** görünmeyen toplantı 404 → aynı tekrar anahtarıyla açılmış görev varsa 200 (bağın numarası ya da kodu istekten farklıysa 409 `MEETING_MINUTES_CONCURRENCY_CONFLICT`) → hiç tutanak yoksa 404 → son sürüm taslaksa 409 `MEETING_MINUTES_NOT_PUBLISHED` → numara son sürümünki değilse ya da
  yoksa 409 `MEETING_MINUTES_CONCURRENCY_CONFLICT` → karar yoksa 404 `MeetingReasonCodes.DecisionNotFound` → kararın bağı doluysa 409 `MEETING_DECISION_ALREADY_HAS_TASK` → görev açılır. Bu retlerin hiçbirinde görev açılmaz.
- **Araya düzeltme girerse.** Görev açıldıktan sonra son sürüm yeniden okunur. Görevin bağı orada hiçbir kararda değilse cevap 201 ve `DecisionLinked = false`'tur: görev durur, toplantının bağlı görevlerindedir.
  Aynı anahtarla dönen 200'de de alan, bağın son sürümde bir kararda olup olmadığını söyler. `DecisionCode` göndermeyen istekte alan her zaman doğrudur.
- **Kopan bağlantı işi yarıda bırakmaz.** Bütün retler geçildikten sonra görev komutu, toplantı–görev bağının yazılması ve gündem maddesine `RecordLinkId` yazılması isteğin iptal belirtecini kullanmaz (`CancellationToken.None`): sekme kapansa ya da ağ kopsa da üçü tamamlanır. Aynı anahtarla yeniden deneme o görevi bulur ve 200 alır. Gündem maddesinden açılan görevde de böyledir; 200 yolu, maddenin bağı boşsa onu da tamamlar (madde silinmişse, `MeetingId`si bu toplantı değilse ya da başka bağı varsa hiçbir şey yazılmaz, cevap yine 200'dür; çakışmada her yeniden denemeden önce bağın boş olduğuna yeniden bakılır).
- **Cevap beklenirken ikinci gönderim yoktur.** İstek sürerken pencere kapanmaz (Esc, dış tıklama ve "Vazgeç" çalışmaz), gönder düğmesi kilitlidir; bugün pencere istekten önce kapanıyor. Ayrıntı'dan açılan pencerede de böyledir.
- **Aynı ana düşen iki istek** ikisi de görev açabilir; ikincisi geri alınmaz, çünkü görev sorumlusuna gitmiştir. Karar ilk bağı gösterir, ikinci cevap `DecisionLinked = false` taşır.
- Taslakta açılmış **eski** görevlerin bağı satırda durur ve aynı kurallarla taşınır; yayımda ve düzeltmede kaybolmaz.
- Cevabı belirsiz kalan istekte (cevap yok ya da sunucu hatası) pencere tekrar anahtarını saklar; aynı karar ya da madde için
  yeniden gönderim aynı anahtarı kullanır. Kesin cevap gelince anahtar yenilenir. Anahtar, sürüm numarası ve karar koduyla (gündemde maddenin kimliğiyle) birlikte saklanır; yeniden gönderim aynı üçünü taşır, biri değişince yeni anahtar üretilir. Sayfa yenilenirse kaybolur.
  Sunucu da bakar: anahtarla bulunan bağın iki alanı istekteki numara ve koddan farklıysa 200 değil 409 `MEETING_MINUTES_CONCURRENCY_CONFLICT` döner. Gündem maddesinin görev açıldıktan sonra dönen 409'unda (`MEETING_CONCURRENCY_CONFLICT`) anahtar saklanır; yoksa yeniden deneme ikinci görev açar.
- Karar silinince **görev yaşar:** silinmez, kapanmaz, atanan kişi değişmez; toplantı–görev bağı durur, görev toplantının
  bağlı görevlerinde görünür. Yayımlanmış eski sürüm olduğu gibi kalır.
- Alanları göndermeyen eski istemci: son sürümde bağ yoksa kaydeder; en az bir bağ varsa 409 alır ve sayfayı yenilemesi
  istenir. Tahmin yapılmaz.

**Uygulama notları (29 Aralık incelemesi):**
- `MinutesVersionNumber`, okunan son sürümün `VersionNumber` değeridir. Taslak kaydının `expectedVersion` alanı bugünkü gibi `Version`'dır; ikisi karıştırılmaz.
- Düzeltmenin sürüm denetimi (`expectedVersionNumber`) bu işte değil, S37 P1'dedir. Bu işte düzeltmeyi örtme kuralı korur: ekran açıkken karardan görev açıldıysa eksik bağ 409 üretir ve yazılanlar ekranda durur.
- `ActionReferences` okunurken kararların hesaplanan bağlarından türetilir; saklı liste değişmez.
- **Metni boş bağlı karar:** görevi olan satırın metni boşsa kayıt, yayım ve düzeltme istek göndermez; var olan `errorDecisionTextMissing` akışı satırı işaretler. O anahtarın cümlesi iki durumu da anlatacak
  biçimde değişir (7 dil): "Metni boş bir karar var. Metni yazın ya da satırı silin."
- Boş bağ ve boş silinen listesi gövdeye **yazılmaz**; sunucu yokluğu "bağ yok" sayar. `minutes-editor-publish.test.js`te yalnız `ErrorDecisionTextMissing` cümlesini 7 dilde sabitleyen iddia (S36_K2, üçüncü cümle) yeni cümleyi alır; başka iddiası kırılırsa DUR.

Kayıt, düzeltme ve görev açma sırasındaki **okuma:** görev açıldıktan sonra ekranın yeniden okuma kuralı S37 P3'tedir; bu iş bugünkü `reload()`'u değiştirmez.

**Files / areas.**

- `services/Diten.Platform/src/Diten.Platform.Domain/Entities/Meetings/RecordLink.cs`: iki boş bırakılabilir alan. Eski bağlar boş okunur; taşıma yoktur.
- `services/Diten.Platform/src/Diten.Platform.Application/Features/Meetings/`: `MeetingModels.cs` (istek alanları, `DecisionLinked`, neden kodu; sona ve varsayılanlı), `RecordLinks/IRecordLinkService.cs` ve `RecordLinkService.cs`
  (`AddLinkAsync`'e sona iki varsayılanlı değer; öteki çağıranlar değişmez), `Handlers/CommandHandlers/MinutesCommandHandlers.cs` (`MergeDecisions` ve iki çağıranı), `Handlers/CommandHandlers/MeetingTaskBridgeCommandHandlers.cs`
  (`CreateTaskFromMeetingHandler`; `AttachToDecisionAsync` çağıransız kalır ve kaldırılır, gündem maddesinin yolunda yalnız iptal belirteci ve 200'de eksik bağın tamamlanması değişir), `Handlers/QueryHandlers/MeetingQueryHandlers.cs` (`GetMeetingMinutesHandler`), kararın bağını hesaplayan bir yeni küçük dosya.
- `frontend/Diten.Web/wwwroot/assets/js/Meetings/`: `minutes-editor.js`, `task-from-meeting-dialog.js`, `api.js` (yalnız yeni neden kodunun eşlemesi).
- `Views/Meetings/_IndexL10n.cshtml` ve 7 `MeetingsIndex.*.resx`: `ErrorDecisionAlreadyHasTask` ve değişen `ErrorMinutesNotPublished`. Bu iki dosya Liste/Form şeridiyle ortaktır: kod sohbeti başlamadan kule, o şeridin son denetlenmiş commit'ini Expected HEAD'e alır.
- 7 `MinutesEditorIndex.*.resx` ve `Views/Meetings/MinutesEditor/_IndexL10n.cshtml`: "Görev açıldı, karara bağlanamadı. Toplantı ayrıntısındaki görevlerde görebilirsiniz." ve değişen `ErrorDecisionTextMissing`.
- Testler: yeni `MinutesDecisionLinkHttpMongoTests.cs` (HM) ve `minutes-editor-decision-link.test.js` (W); aşağıda sayılan eski testler.
- `Controllers/**` ve web vekili değişmez. `J/form.js` değişmez.

**Contract.** Karar satırında `RecordLinkId`; kayıt ve düzeltme isteğinde `RemovedRecordLinkIds`; görev açma isteğinde
`MinutesVersionNumber`. Görev açma cevabının sonuna varsayılanlı (`true`) `DecisionLinked` eklenir; kayıt ve düzeltme cevabı
değişmez. Toplantı–görev bağında iki yeni saklanan alan, bir yeni neden kodu (`MEETING_DECISION_ALREADY_HAS_TASK`) vardır. Yeni uç, dizin ve kimlik yoktur; paketteki `DecisionId` yasağı durur.
Kayıt sırası: görünmeyen 404, yabancı kişi 400, metinsiz karar 400, yayımlanmış 409, sürüm 409; bağ kuralı yayım durumundan sonra ve
yazımdan önce gelir (düzeltmede "boş" denetiminden sonra). Görev açma sırası yukarıdadır. Reddedilen istek hiçbir şey
değiştirmez. **Permissions.** Değişmez. **Tenant isolation.** Bağlar yalnız çağıranın kiracısındaki toplantının bağlarından ve son sürümünden
okunur. Başka kiracının toplantısı 404'tür; kendi toplantısında başka kiracının bağı, uydurma bağla aynı 409 ve aynı gövdedir.
**L10n.** Yeni metinler (7 dil): "Görev açıldı, karara bağlanamadı. Toplantı ayrıntısındaki görevlerde görebilirsiniz." ve "Bu karardan zaten görev açılmış. Sayfayı yenileyin."
Ekran taslakta "Görev Oluştur"u çizmediği için `MEETING_MINUTES_NOT_PUBLISHED` ancak eski açık sekmede görülür; bugünkü cümlesi "Düzeltilecek yayımlanmış bir sürüm yok." burada yanlış anlatır, "Tutanak henüz yayımlanmadı. Sayfayı yenileyin." olur (7 dil, iki durumda da doğru).

**Acceptance criteria**

(HM = HTTP ve gerçek Mongo; W = ekran testi. Örnek: yayımlanmış sürüm 1'de D-1 görev T1'e, D-3 görev T3'e bağlı; D-2 bağsız. S51-1–4, S51-6'nın kayıt yolu ve K-1 **taslakta** koşar: bağ veriye doğrudan ekilir, çünkü HTTP artık taslakta görev açmaz. S51-5, S51-6'nın düzeltme yolu, S51-10 ve S51-14 yayımlanmış tutanakta koşar.) S51-11 girmez; yerini S37 P3'ün "her karar kaldırılırken sorar" kuralı alır.

- [ ] S51-1 — (HM, W) D-1 silinip kaydedilir: T1 hiçbir kararda yoktur, T3 kendi metnindedir. D-2 silinirse T1 ve T3 kendi
      metinlerindedir.
- [ ] S51-2 — (HM) Satırlar ters sırayla gelir: her bağ kendi metninde kalır, kodlar yeniden numaralanır.
- [ ] S51-3 — (HM) Başa ve ortaya bağsız satır eklenir: yeni satırlar bağsız, eskiler kendi bağındadır.
- [ ] S51-4 — (HM, W) Silip doğrudan "Yayımla": yayımlanan sürümde bağlar doğrudur; ekran satırın bağını ve silinen bağı
      gönderir.
- [ ] S51-5 — (HM) Yayımlanmış tutanağın düzeltilmesinde de ilk üç satır geçerlidir; önceki sürüm bayt bayt aynı kalır. (W) Düzeltme gövdesi her satırın bağını taşır; silme, sıralama ve ekleme ekranı S37 P1 ve P3'te denenir.
- [ ] S51-6 — (HM) Alanlar yokken: bağ yoksa bugünkü başarı kodu (ilk kayıt 201, var olan taslak 200, düzeltme 201); bağ varsa 409, kayıt ve sürüm aynı. Kayıt ve düzeltme yolu ayrı ayrı.
- [ ] S51-7 — (HM) Yinelenen, başka toplantıya ait, uydurma ya da hem satırda hem silinenlerde olan bağ: 409, kayıt aynı. Her istekte son sürümün bütün bağları ayrıca eksiksiz gönderilir; yoksa eksik bağın 409'u bu denetimlerin yokluğunu gizler.
- [ ] S51-8 — (HM) Karar silindikten sonra görev açıktır, ataması aynıdır ve toplantının bağlı görevlerindedir.
- [ ] S51-9 — (HM, W) Taslaktaki karardan istek 409 `MEETING_MINUTES_NOT_PUBLISHED`; eski numara ya da numarasız istek 409
      `MEETING_MINUTES_CONCURRENCY_CONFLICT`; tutanak hiç yoksa 404. Üçünde de görev, bağ ve posta sayısı artmaz. Eski sürümle son sürümün `Version` değeri aynı olsa da eski numara reddedilir. Taslakta
      "Görev Oluştur" hiç çizilmez; yayımdan sonra bağsız kararlarda çizilir.
- [ ] S51-10 — (HM) **Bağ doğru kararda kalır:** sürüm 1'in D-2'sinden görev açılır, tutanak düzeltilir: öne karar eklenir, D-2'nin metni ve karar vereni değişir. Bu satırın örneğinde D-1 de bağsızdır. Sürüm 2'de görev **yalnız** artık D-3 olan o karardadır, yeni D-1 ve D-2 bağsızdır; sürüm 1 bayt bayt aynıdır
      ve D-2'sinde yine o görev okunur. İkinci düzeltmede de kendi kararındadır. Düzeltme reddedilirse hiçbir şey değişmez.
- [ ] S51-14 — (HM) Bağı dolu yayımlanmış karardan başka anahtarla görev istemek 409 `MEETING_DECISION_ALREADY_HAS_TASK` alır; görev ve bağ sayısı aynı kalır. Düzeltilmiş sürümde de böyledir.
- [ ] S51-12 — (HM, W) Cevabı kaybolan istek aynı anahtarla yeniden gönderilir (görev ve bağ yazıldıktan sonra kopan cevap): araya düzeltme girmiş olsa da 200 döner, görev
      sayısı 1'dir; pencere anahtarı saklar. Bağ son sürümde hiçbir kararda değilse 200 `DecisionLinked = false` taşır.
      Aynı anahtar başka numara ya da kodla gelirse 409'dur; ekran, düzeltmeden sonra aynı kodu taşıyan başka karar için yeni anahtar üretir.
- [ ] S51-15 — (HM) Görev yazıldığı anda istek iptal edilir (iptal, görev yazımını saran test vekilinden tetiklenir): bağ yine yazılır; aynı anahtarla ikinci istek 200 ve aynı görevi döner, görev sayısı 1'dir. Vekil depo düzeyindedir; görevin atama kaydı da yazılmıştır. Karar ve gündem maddesi için ayrı ayrı; maddede `AgendaItem.RecordLinkId` **ikinci istekten önce** doludur. Aynı anahtar başka toplantının maddesiyle gönderilirse 200 döner, o madde bayt bayt aynıdır; başka bağı olan madde de değişmez. Maddenin bağı elle boşaltılıp aynı anahtarla yeniden istenirse 200 döner ve bağ tamamlanır.
- [ ] S51-16 — (W) İstek sürerken Esc, dış tıklama ve "Vazgeç" pencereyi kapatmaz, ikinci basış istek göndermez; cevap gelince (başarı ya da ret) kilit kalkar. Tutanak ve Ayrıntı'da ayrı ayrı.
- [ ] S51-13 — (HM, W) Görev açılırken araya, bu bağı bilmeyen bir düzeltme girer: 201 ve `DecisionLinked = false`; görev
      durur, yeni sürümde hiçbir karara bağlı değildir, Ayrıntı'nın bağlı görevlerindedir; ekran uyarı cümlesini söyler (yedi dil). Yarış işleyici düzeyinde kurulur. Aynı kararı gösteren iki bağ varsa karar ilk bağı gösterir.
- [ ] S51-K1 — (HM) Başka kiracının toplantısı 404'tür. Kendi toplantısında başka kiracının bağını gönderen istek, uydurma bağ
      gönderenle aynı 409 ve aynı gövdeyi alır.
- [ ] K-1 — (W) Görevi olan kararın metni silinip kaydedilir, ya da yayımlanırsa istek 0'dır (düzeltme yarısı S37 P3'te, D-2), satır işaretlenir. Sabotaj: boş bağlı satır sessizce düşer → K-1 kırmızı.

**Tests.** İşleyici, HTTP, gerçek Mongo ve ekran testleri. Sabotaj: (a) bağ, satırın gönderdiği değerden değil konumdan alınır → S51-1, S51-2,
S51-3, S51-10; (b) tam örtme denetimi kaldırılır → S51-6; (c) yineleme denetimi kaldırılır → S51-7; (d) yabancı bağ denetimi
kaldırılır → S51-7; (e) kesişim denetimi kaldırılır → S51-7; (f) düzeltme yolunda denetim çağrılmaz → S51-6; (g) ekran
silinen bağı göndermez → S51-4; (h) ekran satır bağını göndermez (kayıt ve düzeltme yolu ayrı ayrı) → S51-4, S51-5; (i) numara denetimi kaldırılır →
S51-9; (i2) numara yerine `Version` karşılaştırılır → S51-9; (j) taslak reddi kaldırılır → S51-9; (k) görev bağına sürüm numarası ya da kod yazılmaz → S51-10; (k2) kararın bağı yalnız koda bakar, sürüme bakmaz → S51-10; (l) karar silinince
toplantı–görev bağı da silinir → S51-8; (n) kiracı süzgeci kaldırılır → S51-K1; (o) dolu karar reddi kaldırılır → S51-14; (p) sürüm denetimi anahtardan
önce yapılır → S51-12; (q) pencere her gönderimde yeni anahtar üretir → S51-12; (q2) anahtar yalnız koda göre saklanır, (q3) sunucu anahtarın kararını karşılaştırmaz → S51-12; (r) son okuma yapılmaz, `DecisionLinked`
hep doğru döner → S51-12, S51-13; (s) iki bağdan sonuncusu seçilir → S51-13; (v) bağ yazımına, (v2) görev komutuna, (v3) gündem maddesi yazımına isteğin iptal belirteci verilir, (v4) 200 yolu maddenin eksik bağını tamamlamaz, (v5) maddenin toplantısına bakmaz, (v6) dolu bağı ezer → S51-15; (y) pencere istekten önce kapanır → S51-16; (t) görev yayımlanmış sürüme de yazılır → S51-10 (bayt bayt aynı); (u) başka kiracının bağına ayrı cevap verilir → S51-K1.

**Existing tests that break.** `T/Meetings/MinutesDecisionTaskBridgeTests.cs`: taslaktaki karara görev bağlayan beklentiler kuralla birlikte değişir (409); yayımlanmış karar beklentileri güncel numarayı taşır; `An_unknown_decision_code_is_404` testinin verisi yayımlanmış olur ve istek güncel numarayı taşır (yoksa önce 409 alır), 404 iddiası kalır.
Yalnız derleme için uyarlanacaklar (kurucu ya da arayüz değişir, iddia değişmez): `MeetingReportExportCapTests.cs:119-124`, `MinutesCommandHandlerTests.cs:81-88`, `MinutesPublishRuleTests.cs:122`, `MeetingReadVersionRaceMongoTests.cs:127`.
`MeetingReadVersionRaceMongoTests.cs:451` çevresi: karara yazma yarışı kalkar, yerini S51-13 alır. Değişecek her iddia dağıtımdan önce adıyla ve nedeni ile yazılır; başka iddia değişmez. Ekran: `minutes-editor-publish.test.js` (yalnız S36_K2'nin üçüncü cümlesi) değişir; `minutes-editor-lock.test.js`,
`task-request-fix5-sentences.test.js` okunur. Koşulmadı.

**Teslim ölçütü:** TÖ ve KÖ. Referans: bugünkü tutanak sayfası; yeni ekran yoktur.
**Depends on:** S36 (ikisi birlikte gönderilir); S37 bundan sonradır. **Evidence:** E5 + persistence L3.
**Estimate:** 6–10,25 saat (pencerenin istek sürerken açık kalması ve maddenin eksik bağı 0,5–1; kopan bağlantıda işin tamamlanması 0,25–0,5; satır bağının taşınması 2,5–4; bağın iki alanı, tek hesap, yayımlanmış karardan açma ve retler 1,25–2; denetim, sabotaj ve
koşular 1,5–2,75).

**Known limits.** Aynı ana düşen iki istekte ikinci görev, bağı yazılma sırasına göre uyarısız da kalabilir (iki cevap da `DecisionLinked = true` okur); görev toplantının bağlı görevlerindedir. Dilim ileriye dönüktür; veri taşıması yoktur. Bağın iki alanı boş olan eski, yayımdan sonra açılmış görevler bir karara yerleştirilmez, toplantının bağlı görevlerinde kalır.
Görevin bağı yazılırken aynı anda düzeltme de yazılıyorsa cevap `DecisionLinked = true` dönüp görev yeni sürümde hiçbir kararda görünmeyebilir; görev kaybolmaz ve yanlış karara yerleşmez.
Bağlanamayan görevden sonra karar yeni sürümde bağsız görünür, o karardan yeniden görev açılabilir; uyarı bildirimi ilk görevin nerede olduğunu söyler.

### 24.57 S37 — Beş iş metni (P1–P5)

**Status: draft / not approved.** §24.40'ın davranışını tamamlar. Çelişkide bu bölüm geçerlidir. Sıra S36 → S51 → P1 → P2 → P3 → P4;
P5 ile P3'ün görev satırı S38 ve S39 birleştikten sonra gelir. Hepsi aynı ekran betiğine yazar, aynı anda tek yazar vardır. (M) gerçek
Mongo ile sunucu testi, (J) ekran testidir. Ekranlar sahibin gördüğü çizimdeki düzendedir. İş metni `execution/domains/management-governance/work-packs/meetings/prompts/` altındadır; kesin sürümü ve özeti kuyruk satırında ve kapı başlığında yazar, dosya listesi oradadır. Bu bölümle çelişirse bu bölüm geçerlidir.

#### P1 — Düzeltme

- Düzeltme isteği başlanan sürümün numarasını taşır (`expectedVersionNumber`). Son sürüm o değilse sunucu 409 `MEETING_MINUTES_CONCURRENCY_CONFLICT` döner ve hiçbir şey
  yazmaz; S51'in aynı kodlu bağ reddi de aynı birleştirme akışına girer. Alan yalnız sürüm 1'in düzeltmesinde boş olabilir. Bu denetim "yayımlanmış mı"dan sonra, "boş mu"dan öncedir; göremeyen kişi
  yine önce 404 alır. Kararın metni ile karar sahibi ayrı alan sayılır.
- 409'da yazılan kaybolmaz. Kişinin dokunmadığı alanda ötekinin değeri korunur ve ekrana alınır. Uyarı yalnız ikisinin de
  değiştirdiği alanda çıkar, "X yerine Y olur" diye yazar; o zaman yeni sürüm açılmadan yayımlanamaz, bilerek yayımlayanın değeri
  geçerli olur. İki kişi de karar eklediyse önce ötekinin, sonra bu kişinin kararı gelir; numaralar yeniden verilir, hiçbiri silinmez.
- Bir şey yazılmışken "Vazgeç" sorar; yazılmamışsa sormaz.
- Eski sürüm salt okunur açılır; üstte hangi sürümün geçerli olduğu yazar.
- **(Pencerenin görünüşü ve sözleri: sahip bakacak; kodu §24.60 b'deki söze bağlıdır.)** Bitişi gelmemiş toplantıda Yayımla penceresi uyarır, engellemez; başlamamış toplantı §24.39'daki gibi reddedilir. Pencere
  tutanağın posta ile gitmediğini söyler.
- §24.40'ın "last one wins" sınırı ve "The server does not change" cümlesi bu bölümle kalkar.

- [ ] S37-P1-1 — (M) Sürüm 1'den başlayan düzeltme, sürüm 2 varken 409 alır; satır sayısı ve sürüm 2 değişmez. Sabotaj: w1: karşılaştırma kaldırılır.
- [ ] S37-P1-2 — (M) Alan yokken sürüm 1'in düzeltmesi 201 alır; sürüm 2'nin düzeltmesi 409 alır ve yazma yok. Sabotaj: w2: boş değer her zaman son sürüm sayılır; w2b: boş değer hep reddedilir.
- [ ] S37-P1-3 — (M) Toplantıyı göremeyen kişi yanlış sürümle de 404 alır, 409 almaz. Sabotaj: w3: sürüm denetimi erişimden öne alınır.
- [ ] S37-P1-4 — (J) 409'dan sonra kip açık, yazılan metin, katılım ve gerekçe ekranda (not yarısı P2'de ölçülür). Sabotaj: w4: ret sonrası `reload` alanları kurar.
- [ ] S37-P1-5 — (J) Çakışma varken yeni sürüm açılmadan ikinci istek gitmez; çakışma yokken gider; açılınca gider ve yeni numarayı taşır. Sabotaj: w5: "görüldü" denetimi kaldırılır; w5b: ikinci istek eski numarayı gönderir.
- [ ] S37-P1-6 — (J) **Örnek:** A kişisi, C'yi Katılmadı yapar; bu kişi yalnız gerekçe ve bir karar metni değiştirir. Gövdede C Katılmadı'dır, bu kişinin metni de vardır, çakışma uyarısı yoktur. Sabotaj: w6: birleştirme kapatılır.
- [ ] S37-P1-7 — (J) İki kişi de karar ekleyince gövdede önce ötekinin, sonra bu kişinin kararı vardır; ikisi de ekrandadır; var olan kararların sırası değişmez. Sabotaj: w7: yalnız ekrandaki kararlar gönderilir; w7b: bu kişinin kararı öne konur.
- [ ] S37-P1-7b — (M) Görevi olan karar D-1 iken iki kişi de karar ekler: son sürümde D-1'in görev bağı aynıdır, eklenen iki kararda bağ yoktur, üç karar vardır. Sabotaj: w7c: `MergeDecisions` bağı satırdan almaz.
- [ ] S37-P1-7d — (J) 409 birleştirmesinden sonra gövdede D-1'in `recordLinkId` değeri aynıdır, eklenen iki kararda bağ yoktur. Sabotaj: w7e: gövde bağı göndermez.
- [ ] S37-P1-7e — (J) Biri kararın metnini, öteki karar vereni değiştirdiyse ikisi de korunur, uyarı yoktur. Sabotaj: w7f: ikisi tek alan sayılır.
- [ ] S37-P1-7c — (J) İki kişi aynı kararı değiştirdiyse uyarı o kararı yazar; ayrı satırlarda ayrı satır çıkar. Sabotaj: w7d: uyarı yalnız ilk farkı yazar.
- [ ] S37-P1-8 — (J) Eski sürüm açıkken hiçbir alan ve gönderme düğmesi yok; dönünce geçerli sürüm gelir, istek 0. Sabotaj: w8: salt okunur kipi kaldırılır.
- [ ] S37-P1-9 — (J) Değişiklik varken Vazgeç sorar, "Düzeltmeye Dön" yazılanı korur; değişiklik yokken sormaz. Sabotaj: w9: soru kaldırılır; w10: hep sorulur.
- [ ] S37-P1-10 — **(Görünüşü sahip bakacak; kodu §24.60 b)** (J) Bitmemiş toplantıda uyarı satırı var, yayım yapılabilir; bitmişte bitiş saati cümlesi yok. Sabotaj: w11: saat karşılaştırması ters çevrilir.
- [ ] S37-P1-11 — (J) İkisi de C'nin katılımını değiştirirse uyarı yalnız onu "X yerine Y olur" diye yazar; onaydan sonra gövdede bu kişinin değeri vardır. Sabotaj: w12: çakışmada onunki sessizce alınır; w12b: dokunulmayan alan da uyarıda yazar.
- [ ] S37-P1-12 — (J) Başka neden kodlu 409'da ve 400'de sürümler yeniden okunmaz. Sabotaj: w13: her redde yeniden okunur.

#### P2 — Notlar

- Tutanakta düz yazı "Notlar" alanı vardır: en çok 10.000 karakter, boş olabilir. Taslakta gönderilmezse değişmez, boş gönderilirse
  silinir. Yayımda donar; düzeltmede gönderilmezse son sürümden kopyalanır.
- Boş tutanak kuralı "karar yok, katılım yok, not da yok" olur (§24.39).
- Not rapora, dosyaya, postaya, takvim dosyasına, göreve ve günlüğe yazılmaz.
- Yayımlanmamış tutanağın içeriğini yalnız tutanak yazma ya da yayımlama yetkisi olan okur; yayımlanınca toplantıyı görebilen okur
  (ikinci onaylayan evet dedi, 29 Aralık; metnin onayı bu paketin onayıyla alınır). Toplantıyı göremeyen 404 alır. Görebilen ama iki
  yetkisi de olmayan kişiye taslak sürüm yalnız numarası ve durumuyla döner: karar, katılım, not, karar sahibi ve bağlı görev listesi boştur,
  `contentWithheld = true`'dur. `read-all` ve `manage-all` tek başına içeriği açmaz; yetki yalnız iki tutanak anahtarından okunur. Ekran
  "Tutanak henüz yayımlanmadı." yazar (7 dil); karar, katılım ve not kartı çizmez. Toplantı Bilgileri kartı ve Sürüm Geçmişi'nin numara ve
  durum satırı kalır.
- Boş tutanak cümlesi (`ErrorMinutesEmpty`, 7 dil) "Tutanak boş: karar, not ya da katılım girin." olur; değeri P4 değiştirir.

- [ ] N-1 — (M) 10.000 karakter kaydolur; 10.001 karakter 400 alır ve kayıt değişmez. Sabotaj: n1: sınır kaldırılır.
- [ ] N-2 — (M) Alan gönderilmeyen taslak kaydı notu korur; boş gönderilen siler. Sabotaj: n2: `null` da siler; n2b: boş metin yok sayılır.
- [ ] N-3 — (M) Yalnız notu olan tutanak yayımlanır; üçü de boşsa 400 `MEETING_MINUTES_EMPTY`. Sabotaj: n3: `IsEmpty` notu saymaz.
- [ ] N-4 — (M) Düzeltmede alan yoksa not yeni sürüme kopyalanır; değişirse sürüm 1'in notu aynı kalır. Sabotaj: n4: kopyalama kaldırılır; n4b: eski satır güncellenir.
- [ ] N-5 — (M) Toplantıyı göremeyen kişi uzun notla da 404 alır; yazma yetkisi olmayan 403 alır; başka kiracı 404 alır. Sabotaj: n5: sınır denetimi erişimden öne alınır.
- [ ] N-6 — (M) Nota konan benzersiz sözcük rapor yanıtında, üç dışa aktarmada, gönderilen postada, takvim dosyasında, karardan açılan görevde ve yakalanan günlükte yoktur. Her yüzeyde önce orada bulunması gereken bir metnin (başlık, karar) bulunduğu ölçülür. Dosya, HTTP ile değil `ExportMeetingReportQuery` gönderilerek ölçülür; aktarma ucu kapalıyken de geçerlidir. Sabotaj: n6a: rapor satırına, n6b: postaya, n6c: takvim dosyasına, n6d: görevin açıklamasına not eklenir.
- [ ] N-7 — (J) Yazılan not "Taslağı Kaydet", "Yayımla" ve "Düzeltme Yayımla" isteğindedir; silinen not boş metin gider; kayıt sonrası ekranda aynı satır sonlarıyla durur. Sabotaj: n7: gövdeden alan çıkarılır; n7b: yalnız düzeltme gövdesinden çıkarılır.
- [ ] N-8 — (J) `<img onerror>` gibi metin kilitli hâlde yazı olarak görünür, öğe oluşmaz. Sabotaj: n8: kaçış kaldırılır.
- [ ] N-9 — (J) Yayımlanmış ve yalnız okunan hâlde kutu yoktur; not yoksa kart da yoktur. Sabotaj: n9: kart her zaman çizilir.
- [ ] N-10 — (J) Yeni anahtarlar 7 dil dosyasında da vardır. Sabotaj: n10: bir dilden anahtar silinir.
- [ ] N-11 — (M) Taslağın içeriği, toplantıyı görebilen ama tutanak yazma ve yayımlama yetkisi olmayan kişiye verilmez; yayımlanınca
  verilir. Yanıtta sürüm numarası, durum ve `contentWithheld = true` vardır; taslaktaki benzersiz karar, not ve kişi adı gövdede geçmez.
  `read-all` ve `manage-all` sahipleri de aynı yanıtı alır; yalnız yazma ve yalnız yayımlama yetkisi olan iki kişi içeriği okur. Sabotaj: n11: yetki denetimi
  kaldırılır; n11b: `read-all` ya da `manage-all` yeterli sayılır (iki koşu).
- [ ] N-12 — (J) `contentWithheld` gelince karar, katılım ve not kartlarının yerinde "Tutanak henüz yayımlanmadı." yazar; Toplantı Bilgileri kartı durur. Sabotaj: n12: kartlar boş çizilir.

#### P3 — Kararlar ve karardan görev

- Karar düz yazı okunur; kalem yalnız o satırı açar; "Tamam" boş metni kabul etmez. Yeni karar "Karar Ekle" ile açılan alandan
  eklenir. Taslakta, kaydedilmiş ya da edilmemiş her karar kaldırılırken sorulur; bu,
  §24.41'deki sorunun yerini alır.
- Düzeltme kipinde yayımlanmış kararda çöp kutusu yoktur; yalnız o düzeltmede eklenen kararda vardır. Sunucu, açıkça bildirilen
  silmeyi kabul eder (S51-5); ekran bu sürümde göndermez. Düzeltmede eklenen karar kaldırılırken de sorulur.
- Görev, yayımlanmış tutanaktaki karardan açılır ve doğrudan sorumlusuna gider. Taslakta "Karardan görev, tutanak yayımlanınca
  açılabilir." yazar. "Görev Oluştur", kişide toplantı düzenleme ve görev açma yetkisi birlikte
  varsa çizilir (sunucunun bugün istediği iki yetki; yenisi yoktur); eski sürüm açıkken çizilmez. Görevi olan karar "Göreve dönüştü" rozetiyle ayrılır; görev satırı kararın altındadır.
- Pencerede kararın metni durur, görev adı onunla dolu gelir. Bağ kurulamadıysa ekran uyarı bildirimiyle görevin toplantı ayrıntısında
  olduğunu söyler.
- Görev satırı Ayrıntı'daki satırla aynı parçadır. Görme izni olmayan "Erişiminiz olmayan bir görev" okur; ad, kişi ve gün
  yanıtta da yoktur.
- Telefonda sayfanın altında ikinci düğme çifti vardır; [K32] istisnası Tutanak ve Seri formuna da uygulanır (Seri formu ikinci sürüm, §24.60).

- [ ] D-1 — (J) Taslakta karar düz yazıdır; kaleme basınca yalnız o satır açılır. Sabotaj: d1: bütün satırlar açılır.
- [ ] D-2 — (J) "Tamam" boş metinde satırı kapatmaz ve hatayı altında yazar; "Vazgeç" ve Esc eski metni ve karar vereni getirir. Açık satırın metni boşken "Taslağı Kaydet" istek göndermez. Sabotaj: d2: boş denetimi kaldırılır; d2b: Vazgeç yazılanı tutar; d2c: boş satır sessizce düşer.
- [ ] D-3 — (J) Alttaki alana yazılıp "Ekle"ye basılmayan karar kayıt isteğindedir ve sondadır. Sabotaj: d3: alan okunmaz.
- [ ] D-4 — (J) Yayımlanmış tutanakta karar kartında metin kutusu, kalem ve çöp kutusu 0'dır; 2.000 karakterlik karar tam okunur. Sabotaj: d4: kapalı kutu geri gelir.
- [ ] D-5 — (J) Kaldırma sorar; "Vazgeç"te liste ve istek değişmez. Sabotaj: d5: soru kaldırılır.
- [ ] D-6 — (J) Taslakta ve düzeltme kipinde "Görev Oluştur" 0'dır; yayımlanınca yalnız görevi olmayan kararlarda vardır. Sabotaj: d6: düğme taslakta da çizilir; d6b: kipte de çizilir; d6c: görevi olan kararda da çizilir.
- [ ] D-24 — (J) İki yetkiden biri eksikse ve eski sürüm açıkken "Görev Oluştur" 0'dır; ikisi de varsa ve güncel sürüm açıksa çizilir. Sabotaj: d24: yalnız biri aranır; d24b: eski sürümde de çizilir.
- [ ] D-7 — (M) Görevi okuyabilen kişi ad, sorumlu, son gün, durum ve gecikti bilgisini alır. Sabotaj: d7: alanlar doldurulmaz.
- [ ] D-8 — (M) Okuyamayan kişinin yanıtında bu dört alan boştur ve yanıt metninde sorumlunun adı geçmez. Sabotaj: d8: alanlar maskeden önce doldurulur.
- [ ] D-9 — (M) Toplantıyı göremeyen ve başka kiracıdaki kişi 404 alır. Sabotaj: d9: görünürlük denetimi kaldırılır.
- [ ] D-10 — (J) Aynı görev Ayrıntı'da ve Tutanak'ta aynı HTML parçasıyla çizilir. Sabotaj: d10: Tutanak kendi satırını kurar.
- [ ] D-14 — (J) Yayımlanmış tutanakta görevi olmayan karar varken kart açıklamasında "Karar kendiliğinden göreve dönüşmez; yapılacak bir iş varsa Görev Oluştur'a basın." vardır; taslakta, hepsinin görevi varken, düzeltmede ve görev açma hakkı yokken yoktur. Sabotaj: d14: cümle her zaman yazılır.
- [ ] D-11 — (J) Bütün yeni düğmelerin erişilebilir adı karar numarasını taşır; satır kapanınca odak kalemdedir. Sabotaj: d11: ad kaldırılır; d11b: odak taşınmaz.
- [ ] D-15 — (J) Telefonda sayfanın altında ikinci düğme çifti vardır ([K32]); üsttekiyle aynı işlevi çağırır, aynı anda soluklaşır, çift basış tek istek gönderir; geniş ekranda görünmez. Sabotaj: d15: alttaki düğme kilidi okumaz.
- [ ] D-16 — (J) Sayfa açılınca ekleme alanı kapalıdır; "Karar Ekle" açar, Enter ekler ve alan açık kalır, Esc yazılanı silip kapatır ve odağı "Karar Ekle"ye verir. Sabotaj: d16: alan açık başlar; d16b: Esc yazılanı tutar.
- [ ] D-17 — (J) Düzeltmede satır açıkken kararın rozeti ve görev kutusu görünür. Sabotaj: d17: açık satırda görev kutusu çizilmez.
- [ ] D-18 — (J) Görevi olan kararda "Göreve dönüştü" rozeti ve göreve bağlantı vardır, olmayanda rozet yoktur; görevi okuyamayanda rozet durur, bağlantı yoktur. Bağı dolu, görevi silinmiş kararda rozet ve "Görev bulunamadı" vardır, "Görev Oluştur" yoktur. Liste okunamadıysa "Görev bulunamadı" 0'dır, "Görevler yüklenemedi." vardır. Sabotaj: d18: rozet her kararda çizilir; d18b: okuyamayana da bağlantı çizilir; d18c: düğme görev satırının yokluğuna bakar; d18d: liste hatası boş liste sayılır.
- [ ] D-19 — (J) Taslakta en az bir karar varken "Karardan görev, tutanak yayımlanınca açılabilir." bir kez yazar; karar yokken, yalnız okuyanda ve yayımdan sonra yoktur. Sabotaj: d19: cümle her satırda yazılır; d19b: yayımdan sonra da kalır.
- [ ] D-20 — (J) Pencerede kararın metni vardır, görev adı onunla dolu ve seçilidir; 2.000 karakterlik kararda ad 200'ü aşmaz ve sözcük ortasında bitmez. Ayrıntı'dan açılan pencerede karar metni yoktur, ad boştur. Sabotaj: d20: ad boş gelir; d20b: 200'de kesilmez; d20c: Ayrıntı'da da karar satırı çizilir.
- [ ] D-21 — (J) İstek kararın kodunu ve sürüm numarasını taşır; çift basış tek istektir; istek sürerken Esc ve "Vazgeç" pencereyi kapatmaz. Sabotaj: d21: numara gönderilmez; d21b: kilit kaldırılır; d21c: pencere istek sürerken kapanır.
- [ ] D-22 — (J) Düzeltmeden sonra görev kendi kararının altında çizilir: öne karar eklenmiş sürümde görev kaydığı karardadır, başka kararda ve "Yayımlandıktan sonra eklenen görevler"de yoktur. Sabotaj: d22: ekran görevi satırın bağıyla değil sıra numarasıyla eşler.
- [ ] D-23 — (J) 409'da ve atanamayan sorumlunun 400'ünde pencere açık kalır, yazılanlar durur; 409'da kendi cümlesi, 400'de ortak genel hata cümlesi görünür. `DecisionLinked=false` yanıtında başarı bildirimi yoktur; S51'in cümlesiyle `warning` bildirimi vardır. Sunucu hatasında pencere açık kalır, yeniden basış aynı anahtarı gönderir. Sabotaj: d23: pencere kapanır; d23c: hatada anahtar yenilenir; d23b: başarı bildirimi çıkar.
- [ ] D-12 — (elle, CT) 375 pikselde yatay taşma yoktur (gerçek tarayıcı ölçümü).

#### P4 — Katılım

- Toplantı başlamış ve hiç sürüm yokken: düzenleyen ve daveti kabul eden "Katıldı", reddeden "Katılmadı", yanıt vermeyen "Seçilmedi"
  gelir. "Zaten yapıldı" ile yazılan toplantıda seçilen kişi "Katıldı"dır. Başlamamış toplantıda, kayıtlı taslakta ve düzeltmede
  hiçbir değer kendiliğinden dolmaz.
- Yalnız kendiliğinden dolan ve dokunulmayan işaretle tutanak kaydedilmez ve yayımlanmaz; Yayımla soluk durur, nedeni yanında yazar.
- Yayımla penceresi seçilmeyeni sayısıyla ve adıyla yazar, yayımı engellemez (görünüşü sahip bakacak, §24.60 b).

- [ ] A-1 — (J) Sürüm yokken düzenleyen ve kabul eden Katıldı, reddeden Katılmadı, yanıt vermeyen Seçilmedi gelir. Sabotaj: a1: yanıt vermeyen de Katıldı sayılır.
- [ ] A-2 — (J) Kayıtlı taslakta kaydı olmayan, daveti kabul etmiş kişi Seçilmedi kalır. Sabotaj: a2: varsayılan her açılışta uygulanır.
- [ ] A-3 — (J) Düzeltmede boş kalan kişi dolmaz; değişiklik yapılmadan gönderme "Hiçbir şey değişmedi" der. Sabotaj: a3: varsayılan düzeltmede uygulanır.
- [ ] A-4 — (J) Sayfa açılınca yazma isteği 0'dır; bir karar yazılıp "Yayımla"ya basılınca istek dolu gelen değerleri taşır, Seçilmedi'yi taşımaz. Sabotaj: a4: Seçilmedi, Katılmadı diye gider.
- [ ] A-5 — (J) Yazma hakkı olmayan, sürümü olmayan tutanakta hiç kimseyi "Katıldı" görmez. Sabotaj: a5: varsayılan hakka bakmaz.
- [ ] A-6 — **(Görünüşü sahip bakacak; kodu §24.60 b)** (J) Pencere seçilmeyenlerin sayısını ve adını yazar ve yayım yapılabilir; herkes seçiliyse seçilmeyen kişi cümlesi yoktur; bitiş saati gelmemişse uyarı yalnız onu yazar. Sabotaj: a6: uyarı kaldırılır; a6b: yayım engellenir.
- [ ] A-7 — **(Görünüşü sahip bakacak; kodu §24.60 b)** (J) Pencere katılan kişi sayısını ekrandaki, henüz kaydedilmemiş işaretlerden yazar; kimse katılmadıysa "Katılan seçilmedi." yazar. Sabotaj: a7: sayı kayıtlı taslaktan okunur.
- [ ] A-8 — (J) Anahtar kapanınca Katılmadı, "Mazeretli" seçilince istekte Mazeretli gider. Sabotaj: a8: iki düğme aynı değeri yazar.
- [ ] A-9 — (J) Anahtar ve düğmelerin adı kişinin adını taşır; klavyeyle değişir, odak aynı kişide kalır. Sabotaj: a9: çizimden sonra odak düşer.
- [ ] A-10 — (J) "Zaten yapıldı" ile yazılan toplantının ilk tutanağında seçilen kişiler Katıldı gelir. İşaret kayda yazılmaz ve yetki vermez; S39 kayıttan sonra Tutanak'ı adres işaretiyle (`?held=1`) açar. S39 birleşince ölçülür. Sabotaj: a10: işaret okunmaz.
- [ ] A-11 — (J) Kabul eden kişi varken hiçbir şeye dokunmadan "Yayımla" istek göndermez; bir işareti değiştirince gönderir. Sabotaj: a11: dolu gelen değer içerik sayılır.
- [ ] A-13 — (J) Yalnız katılımı olan kayıtlı taslak, hiçbir şeye dokunmadan yayımlanır; boşaltılıp kaydedilebilir. Sabotaj: a13: kayıtlı işaret de içerik sayılmaz.
- [ ] A-14 — (J) Boşken Yayımla'nın yanında neden yazar ve düğme ona bağlıdır; karar, not ya da işaret girilince kalkar; geri silinince döner. Sabotaj: a14: durum yalnız sayfa açılırken hesaplanır.
- [ ] A-15 — **(Görünüşü sahip bakacak; kodu §24.60 b)** (J) Pencere karar sayısını yazar; karar yokken "Karar yazılmadı." der. Alttaki alanda yazılı kalan karar da sayılır. Altta "E-posta gönderilmez." vardır. Sabotaj: a15: sayı kayıtlı taslaktan okunur; a15b: e-posta cümlesi kaldırılır.
- [ ] A-16 — (J) Kartın açıklaması ilk taslakta, "zaten yapıldı"da, düzeltmede ve başlamamış toplantıda kendi cümlesini yazar: ilk taslakta "Daveti kabul edenler katıldı olarak işaretlidir. Gelmeyeni kapatın, sonradan geleni açın."; "zaten yapıldı"da "Seçtiğiniz kişiler katıldı olarak işaretlidir. Gelmeyeni kapatın."; ötekilerde "Toplantıya kimler katıldı?". Sabotaj: a16: ilk cümle sabit bırakılır.
- [ ] A-12 — (J) Başlamamış toplantıda kabul eden ve reddeden kişi Seçilmedi gelir. Sabotaj: a12: başlangıç saatine bakılmaz.

#### P5 — Toplantı Bilgileri kartı

- Tutanak sayfasının üstünde ad, tarih, saat ve saat dilimi, yer, düzenleyen ve tür yazar. Yalnız okunur, yeni istek yoktur. S32'nin görüşme
  adresi kuralını kullanır (I-7); S32, S38 ve S39 birleşmeden başlamaz.

- [ ] I-1 — (J) Altı alan doğru değerle yazılır; ad, Ayrıntı'ya bağlantıdır. Sabotaj: i1: tür alanı boş bırakılır.
- [ ] I-2 — (J) Aynı an için tarih ve saat metni Ayrıntı'dakiyle aynıdır; altında saat diliminin adı vardır. Sabotaj: i2: `toLocaleString` kullanılır.
- [ ] I-3 — (J) Adında `<img onerror>` olan toplantıda öğe oluşmaz; yer ve düzenleyen adı da kaçışlanır. Sabotaj: i3: kaçış kaldırılır.
- [ ] I-4 — (J) Rozet taslak, yayımlandı ve sürüm numarasını bugünkü kuralla yazar; durum değişince kartta yenilenir. Sabotaj: i4: rozet yalnız ilk okumada yazılır.
- [ ] I-5 — (J) Toplantı bulunamayınca kart çizilmez, bugünkü uyarı kalır; sayfa için ek istek 0'dır. Sabotaj: i5: kart her zaman çizilir.
- [ ] I-7 — (J) Tutanağı yayımlanmamış toplantıda izinli görüşme adresi bağlantıdır; yayımlanmış ya da iptal edilmişte ve tanınmayan adreste düz metindir. Sabotaj: i7: durum denetimi kaldırılır.
- [ ] I-6 — (J) Dört yeni metin (kart açıklaması "Bu tutanağın toplantısı.", Tarih, Saat, süre kalıbı) 7 dilde de vardır. Sabotaj: i6: bir dilden silinir.

**Permissions.** Yeni yetki anahtarı yoktur. **Tenant isolation.** Başka kiracının kaydı 404'tür. **L10n.** Yeni metinler yedi dilde iş
metninde yazılır. **Evidence:** E4 + persistence L3; P3'ün görev satırı E5. **Estimate:** §24.7 "R4 saatleri".

### 24.58 Çizim turunun ekran değişiklikleri

**Status: draft / not approved.** İş metni `execution/domains/management-governance/work-packs/meetings/prompts/` altındadır; kesin sürümü ve özeti kuyruk satırında ve kapı başlığında yazar, dosya listesi oradadır. Bu bölümle çelişirse bu bölüm geçerlidir.

- **Açılış süzgeci (S38 P1).** Durum kutusu boşken liste bitmemiş toplantıları gösterir; "Hepsi" seçilince tamamlanmış ve iptal edilmiş de
  görünür. Boş kutuda üç durumu ekran, fabrikanın kurduğu isteğin adresine `beforeSend`'de ekler (`ajax.data` yazılmaz); "Hepsi" seçiliyken
  onun değeri adresten çıkarılır, `status` hiç gönderilmez ve sunucu bütün durumları verir. `status` yinelenebilir. Oturum yenilendikten sonra yeniden denenen
  istekte (`_retried`) adrese yeniden dokunulmaz. Sunucu boş değeri yorumlamaz. Süzgeç rozetine, kutu boşken 1'i ekran ekler
  (`DtDefaults.updateVisualState`; S38-14) ve sütun olaylarından sonra da yeniden yazar; takvim, kutu boşken durum göndermez
  [K35]. Ortak dosyada seçenek gerekmez. "Sıfırla" açılış hâline döner.
- **Saat dilimi (S38 P1, S39, S38 P2, S37 P5).** (Seri formu ikinci sürüm, §24.60.) Form, Ayrıntı, Seri formu ve Tutanak, saatin yanında tarayıcının saat diliminin adını yazar.
  Saat hesabı değişmez.
- **Tür formu (S38 P2).** **(ikinci sürüm, §24.60)** E-İmza ve Kalite Kaydı anahtarları şimdilik yalnız kayıttır; açıklama bunu söyler. İmza işi (S14) gelince cümle
  onunla birlikte değişir.
- **Seri formu ve listesi (S38 P2).** **(ikinci sürüm, §24.60)** Sütun ve alan "Son açılan toplantı"dır. Başlangıç günü ve saati ayrı kutulardadır; son gün yalnız
  gündür ve o gün dahildir. Dokunulmayan değer değişmez. Düzenlemede "değişiklik yalnız bundan sonra açılacak toplantıları
  etkiler" yazar. Eksik alan altında, sayısı üstte yazar.
- **Rapor (S38 P2).** **(ikinci sürüm, §24.60)** Kapsam cümlesi kişinin görme hakkına göre yazar.
- **Bildirimler.** Kaydı değiştiren işlemin sonucu ürünün ortak bildirimiyle söylenir. Düzeltilecek hata pencerede kalır, genel hata ortak
  bildirimdir; yazılan kaybolmaz. Silme sorusu kalır.
- **"Karar sahibi" (S37 P3, S38 P2).** **(Rapor yarısı ikinci sürüm, §24.60)** Kararın kişisi her ekranda "Karar sahibi" diye yazar: Tutanak ve Toplantı Raporu. Bugünkü
  `DecidedByLabel` (`MinutesEditorIndex`) ve `ColDecisionBy` (`MeetingReportIndex`) değerleri 7 dilde değişir; anahtar, alan ve kural değişmez.
- **Geçmiş çizgisi.** Sürüm Geçmişi, simgeli ortak geçmiş çizgisinden çizilir (yeni ortak dosya; §24.42 izin 22).
- **Ortak gündem satırı (2. parça, S40 ile; bu sürümde değil).** Yerinde düzeltmede kayıt başarısız olursa yazılan kaybolmaz ve hata görünür; Esc kaydetmeden eski
  metne döner.

**Sade yazılar (F-10).** **(ikinci sürüm, §24.60)** Yalnız değerler değişir, anahtarlar aynı kalır:

| Anahtar | Yeni değer |
|---|---|
| Types `PageDescription` | Toplantı oluştururken seçilen türler ve hazır gündemleri. |
| Types `DefaultActionTaskType` | Toplantıdan Açılan Görevin Türü |
| Types `DefaultActionTaskTypeHint` | Bu türün toplantılarından açılan görevler bu türle gelir. |
| Types `DeleteConfirmText` | Bu işlem geri alınamaz. Bir toplantının kullandığı tür silinemez. |
| Series `PageDescription` | Düzenli aralıkla tekrarlanan toplantılar. Günü yaklaşan toplantı kendiliğinden açılır. |
| Series `IntervalHint` | Kaç dönemde bir. Haftalıkta 2 yazarsanız iki haftada bir olur. |
| Series `LeadTimeDaysHint` | Toplantı, gününden bu kadar önce kendiliğinden açılır. |
| Series `ChainAsFollowUpHint` | Her yeni toplantı bir öncekinin devamı olur ve açık kalan işlerini taşır. |
| Series `DeleteConfirmText` | Yalnız seri silinir. Serinin açtığı toplantılar kalır. |

Seri formunun kart açıklamaları: "Serinin adı, türü ve yeri.", "Toplantının ne sıklıkta ve hangi saatte tekrarlanacağı.", "Her toplantıya davet
edilecek kişiler.", "Serinin nasıl çalışacağı."

**Acceptance criteria** (S38 P2 eki; S38 ve S39'un öteki satırları §24.48 ve §24.50'dedir)
- [ ] F-1 — **(ikinci sürüm, §24.60)** Tür formunda iki açıklama yeni metni 7 dilde gösterir; eski "sonraki bir dilimdedir" cümlesi hiçbir dilde yoktur. Sabotaj: f1: bir dilin değeri eski hâline çevrilir.
- [ ] F-2 — **(ikinci sürüm, §24.60)** Seriler listesinin başlığı ve formdaki alan aynı yeni adı yazar. Sabotaj: f2: formda sabit yazı kullanılır.
- [ ] F-3 — **(ikinci sürüm, §24.60)** Gün ve saat kutusundan kurulan `startsAt`, aynı gün ve saatin eski tek kutudan kurulan değeriyle aynıdır (yaz saati uygulayan bir dilimde, geçiş haftasında da). Sabotaj: f3: saat UTC sayılır.
- [ ] F-4 — **(ikinci sürüm, §24.60)** 08:10'da başlayan kayıtlı seri açılıp hiçbir şey değiştirilmeden kaydedilince `startsAt` ve `endsAt` okunan ham değerle aynı gider (dokunulmayan kutu yeniden çevrilmez). Sabotaj: f4: saat 15 dakikaya yuvarlanır; f4b: son gün 23:59'a çevrilir.
- [ ] F-5 — **(ikinci sürüm, §24.60)** Son gün seçilince `endsAt` o günün 23:59'udur; başlangıçtan önceki gün reddedilir, aynı gün geçer. Sabotaj: f5: gün başı gönderilir.
- [ ] F-8 — **(ikinci sürüm, §24.60)** Kayıtta 09:00 olan son günün aynı günü yeniden seçilince 23:59 gider. Sabotaj: f8: aynı gün değişiklik sayılmaz.
- [ ] F-9 — **(ikinci sürüm, §24.60)** Başlangıç 10:00'a alınır, dokunulmayan son gün aynı günün 09:00'ıysa hata alanın altındadır ve istek gitmez. Sabotaj: f9: yalnız günler karşılaştırılır.
- [ ] F-10 — **(ikinci sürüm, §24.60)** Yukarıdaki dokuz değer ve Seri formunun dört kart açıklaması 7 dilde vardır; İngilizceyle aynı bırakılmış değer yoktur. Sabotaj: f10: bir dilde eski değer kalır.
- [ ] F-11 — **(ikinci sürüm, §24.60)** Üç hatalı alanla Kaydet: istek 0, üstte 3 yazar, odak ilk hatalı alandadır; biri düzelince 2 yazar. Sabotaj: f11: sayı yalnız Kaydet'te hesaplanır.
- [ ] F-12 — **(ikinci sürüm, §24.60)** Rapor'da cümle kişinin kapsamına göre değişir; eski "Tüm kiracı" ve "Kendi toplantılarım" değerleri hiçbir dilde kalmaz. Sabotaj: f12: cümle sabit yazılır.
- [ ] F-13 — **(ikinci sürüm, §24.60)** Seri formunda telefonda altta ikinci Vazgeç/Kaydet vardır ([K32]); üsttekiyle aynı işlevi çağırır, çift basış tek kayıt açar; geniş ekranda görünmez. Sabotaj: f13: alttaki düğme kilidi okumaz.
- [ ] F-6 — **(ikinci sürüm, §24.60)** "Değişiklik yalnız bundan sonra…" cümlesi düzenlemede vardır, yeni seride yoktur. Sabotaj: f6: her zaman çizilir.
- [ ] F-7 — **(İlk sürümde yalnız Ayrıntı; kalanı ikinci sürüm, §24.60)** Ayrıntı'da ve Seri formunda dilimin adı, sahte tarayıcı dilimiyle doğru yazar. Sabotaj: f7: ad sabit yazılır.
- [ ] O-7 — **(İlk sürümde yalnız Tutanak; kalanı ikinci sürüm, §24.60)** Tutanak ve Rapor'da kararın kişisi 7 dilde yeni adla yazar; eski "Karar veren" değeri iki sayfada hiçbir dilde kalmaz. Sabotaj: bir dilin değeri eski hâline çevrilir.
- [ ] O-6 — **(S40 ile gelen 2. parçada ölçülür; bu sürümde ortak satırla tek tek sunucuya kaydeden ekran yoktur; DL-38'in kapanmasını bekletmez)** Ortak gündem satırında kayıt reddedilince yazılan metin ve hata satırda durur. Sabotaj: ret sonrası satır eski metinle çizilir.

**Bildirimler** (S38 P2 ile; `minutes-editor.js`'in beş çağrısı, yani taslak, yayım ve düzeltmenin başarı pencereleri, düzeltmenin hata
penceresi ve taslak ile yayımın ortak hata penceresi (`showFailure`), S37 P1 ile; BLD-12'nin yayım yarısı da orada ölçülür)
**İlk sürümde bütün BLD satırları `types/`, `series/` ve `Report/` dışında ölçülür; o üç klasörün yarıları ikinci sürümdedir (§24.60, IS-18).**
- [ ] BLD-1 — **(İlk sürümde yalnız 14 yer; tür ve seri silme sayılmaz; kalanı ikinci sürüm, §24.60)** Bildirim iş metninin tablosundaki, aynı sayfada kalan 16 yer (9 pencere, 7 sessiz) başarıda bir kez `showToast(…, 'success')` çağırır. Sabotaj: bir çağrı kaldırılır.
- [ ] BLD-2 — Nedensiz sunucu hatasında başarı çıkmaz, `error` bildirimi bir kez çıkar, ekrandaki veri aynı kalır. Sabotaj: bildirim yanıttan önceye alınır.
- [ ] BLD-3 — **(İlk sürümde yalnız toplantı kaydı ve `follow-up-dialog.js`; toplantı kaydı S52'den sonra `J/meeting-form.js`'tedir; kalanı ikinci sürüm, §24.60)** Sayfa değiştiren dört kayıt (`form.js:210`, `types/form.js:190`, `series/form.js:182`, `follow-up-dialog.js:105`) `handOverToast`'ı yönlendirmeden önce bir kez çağırır, kendi sayfasında bildirim açmaz; `Meetings/` altında kendi bildirim anahtarı yok. Gidilen sayfada bir kez çıkması ortak testte ölçülü. Sabotaj: çağrı `showToast`'a çevrilir.
- [ ] BLD-4 — Alan hatasında ve nedeni bilinen sunucu reddinde bildirim çıkmaz; neden özet kutusunda kalır, yazılanlar durur. Sabotaj: alan denetiminden önce `fail` çağrılır; özet kutusu doldurulmaz (iki koşu).
- [ ] BLD-5 — **(İlk sürümde yalnız `types/`, `series/` ve `Report/` dışındaki betikler; kalanı ikinci sürüm, §24.60)** `Meetings/` altında `DitenModal.success` kalmaz; `DitenModal.error` yalnız nedeni olan yanıtta açılır, nedensiz yanıtta bildirim çıkar. S37 P1 birleşmemişse `minutes-editor.js` sayılmaz; iki dilimden son birleşen sıfırı ölçer. Sabotaj: başarı penceresi geri konur; neden ayrımı kaldırılır (iki koşu).
- [ ] BLD-6 — Cümlelere kişi adı, başlık ve gerekçe girmez. Sabotaj: cümleye ad eklenir.
- [ ] BLD-7 — Yedi dilde bütün anahtarlar dolu, İngilizceyle aynı kalan yok. Sabotaj: bir dilden anahtar silinir.
- [ ] BLD-13 — Kendi hata cümlesi olan işlem o `Fail…` anahtarını, olmayan ortak `ErrorOccurred` anahtarını kullanır; testler cümleyi değil anahtarı ölçer; modülde `ErrorOccurred` kopyası yok. Sabotaj: bir işlemin anahtarı `ErrorOccurred` yapılır; modüle kopya eklenir (iki koşu).
- [ ] BLD-8 — Sunucunun nedeni HTML içerirse düz yazı kalır (ortak kapıdan geçer). Sabotaj: `innerHTML` ile yazılır.
- [ ] BLD-9 — Kayıt reddedilince pencere açık kalır, yazılan metin aynıdır, ikinci basışta aynı metin gider. Sabotaj: istek pencere kapandıktan sonra gönderilir.
- [ ] BLD-10 — 401'de ek bildirim çıkmaz. Sabotaj: ayrım kaldırılır.
- [ ] BLD-11 — **(İlk sürümde yalnız Ayrıntı sayfasındaki silmeler; kalanı ikinci sürüm, §24.60)** Silmede bildirim liste yenilendikten sonra çıkar. Sabotaj: sıra değiştirilir.
- [ ] BLD-12 — Yayım reddedilince taslağın kaydedildiği söylenir; boş gündemli devam toplantısı kendi cümlesini söyler. Sabotaj: cümle genel cümleye çevrilir.

**Geçmiş çizgisi** (parça kendi küçük PR'ıyla önce ana dala girer; Tutanak'a S37 P1 ile bağlanır)
- [ ] G1 — verilen sırayla çizer, sıralamaz. Sabotaj: sıra ters çevrilir.
- [ ] G2 — boş dizide yalnız `emptyText` görünür. Sabotaj: boş hâl çizilmez.
- [ ] G3 — yazı alanlarının hepsinde (`title`, `actor`, `when`, `detail`, `reason`, `badge`, `note`, `action.label`, `emptyText`) HTML düz yazı kalır. Sabotaj: bir alan `innerHTML` ile yazılır (her alan için bir koşu).
- [ ] G4 — verilmeyen alanın boş öğesi çizilmez. Sabotaj: koşul kaldırılır.
- [ ] G5 — bilinmeyen `tone` `secondary`, geçersiz `icon` `bx-circle` olur; ikisi de sınıf adı dışında bir şey yazamaz. Sabotaj: iki denetim ayrı ayrı kaldırılır (iki koşu).
- [ ] G6 — simge `aria-hidden`, liste `ul/li`. Sabotaj: öznitelik kaldırılır.
- [ ] G7 — Tutanak: taslak, yayım ve düzeltme satırları bugünkü bilgiyi eksiksiz taşır (sürüm no, kim, ne zaman, hangi sürüm, neden). Sabotaj: düzeltme nedeni verilmez.
- [ ] G9 — `action` verilen satırda bir düğme vardır, adı satırın başlığını da taşır ve basınca yalnız o satırın işlevi çağrılır; verilmeyen satırda düğme yoktur. Sabotaj: bütün satırlar aynı işlevi çağırır.
- [ ] G8 — parça listeye `h-auto` verir. Sabotaj: sınıf kaldırılır.

**Saat diliminin adı** (ortak işlev `MeetingDate.zoneLabel`; Z-1, Z-2 ve Z-3 S38 P1'de, Z-4 S39'da ölçülür; Form S39, Ayrıntı ve Seri formu
S38 P2, Tutanak S37 P5 ile)
- [ ] Z-1 — Tarayıcı dilimi `Europe/Istanbul`, dil `tr` iken "Türkiye Standart Saati (GMT+3)" yazar; dil `ar` iken ad yalnız fark değildir. Sabotaj: z1: `'long'` kullanılır.
- [ ] Z-2 — Dil `en` iken `Europe/Berlin` için 5 Ocak'ta GMT+1, 5 Temmuz'da GMT+2 yazar. Sabotaj: z2: bugünün farkı kullanılır.
- [ ] Z-3 — `'longGeneric'` tanınmayınca dilimin kimliği yazılır, sayfa çalışır. Sabotaj: z3: hata yakalanmaz.
- [ ] Z-4 — Gün değişince yazı yenilenir; gönderilen `startAt` yazı eklenmeden öncekiyle aynıdır. Sabotaj: z4: yazı ilk açılışta donar.
- [ ] Z-5 — **(İlk sürümde yalnız `types/`, `series/` ve `Report/` dışındaki betikler, Form ve Ayrıntı; kalanı ikinci sürüm, §24.60)** `Meetings/` altında `meeting-date.js` dışında `Intl` yoktur; Form, Ayrıntı ve Seri aynı işlevi çağırır (Ayrıntı ve Seri S38 P2 birleşmişse; Tutanak S37 P5'te ölçülür). Sabotaj: z5: bir ekran kendi adını kurar.

### 24.59 S53 P2 — Dosyaya aktarma kapalı

**Status: draft / not approved; ilk sürümde, kendi küçük adımı (R4.1).** Sahip 29 Aralık'ta kabul etti. Onaylanana kadar yazılmaz. Ayrı dilimdir; Rapor ekranının
görünüş işini beklemez.

- Toplantı raporu ekranda okunur. Dosyaya aktarma, `platform.meetings.export` yetkisiyle birlikte açılır; o yetki yayımlanana kadar hiçbir
  kullanıcı ve hiçbir rol, düğmeyle ya da adresle, dosya alamaz.
- Üç listede (Toplantılar, Türler, Seriler) Yazdır, CSV, Excel, PDF ve Kopyala düğmeleri çizilmez. `exportPermitted: false` üçünde de bu parçayla
  yazılır; S38 P1 Toplantılar listesini yeniden kurarken bu ayarı korur.
- Yetkili aktarma **S53 P3**'tür ve sonraki sürümdedir: yetki kimseye kendiliğinden verilmez, her aktarma denetim kaydına yazılır
  (kim, ne zaman, hangi süzgeçle, kaç satır; toplantı ve kişi adı yazılmaz).
- §24.49'un S53-10, S53-11 satırları ile S38-9, S38-23, S38-1 ve S38-41'in dosya yarıları; S53-2 ve S53-8'in "dışa aktarma" yarıları ve
  bunların sabotajları S53 P3'ün konusudur.

**Acceptance criteria**
- [ ] R-1 — Gerçek HTTP ile, üç veri kümesi ve iki biçimde: yalnız okuma yetkisi olan, `read-all` sahibi, `manage-all` sahibi, bütün toplantı yetkileri olan şirket yöneticisi 404 alır. Platform kullanıcısı bugünkü gibi 403 alır (denetleyiciden önce reddedilir). Hiçbirinde gövdede satır, yanıtta dosya başlığı (`Content-Disposition`, satır sayısı) yoktur. Sabotaj: r1: eylem geri konur (şirket kullanıcıları kızarır; başlık iddiası, durum kodu iddiası olmadan tek başına da kızarır; platform kullanıcısının 403'ü bu sabotajın kanıtı değildir). S30 ana dalda değilse `manage-all` sahibi, test jetonuna düz `platform.meetings.manage-all` metni konarak kurulur; S30 beklenmez.
- [ ] R-2 — Aynı testte R-1'in şirket kullanıcıları raporu okur ve bugünkü satırları görür (olumlu denetim). Sabotaj: r2: rapor ucu da kaldırılır.
- [ ] R-3 — Sunucu: `ExportMeetingReportQuery`, tanımı (`MeetingReportModels.cs`) ve işleyicisi dışında üretim kodunda geçmez (olumlu denetim: tarama `GetMeetingReportQuery`'yi gönderen eylemi bulur). Web: `meetings/report/export` adresi web projesinin C# ve betik dosyalarında geçmez (olumlu denetim: tarama `meetings/report` adresini çağıran vekili bulur; tam `api/v1/meetings/report` metni, büyük-küçük harf ayrılarak aranır). Tarama `tests/`, `node_modules/`, `bin/` ve `obj/` klasörlerini atlar. Sabotaj: r3: başka bir API eylemi sorguyu gönderir; r3b: web'e bu adrese giden bir çağrı eklenir.
- [ ] R-4 — Web adresi `/Meetings/api/report/export`, gerçek yönlendirmeyle ve oturumu olan kullanıcıyla 404 verir; aynı testte `/Meetings/api/report` vekile ulaşır (kalıp `frontend/Diten.Web.Tests/Controllers/` altındaki HTTP testleri). Rapor ekranında aktarma düğmesi ve menüsü yoktur; sayılar, üç bölüm, kapsam cümlesi ve yetkisiz görünüm aynı çalışır. Sabotaj: r4: vekil eylemi geri konur; r4b: menü geri konur.
- [ ] R-5 — Gerçek `dt-defaults.js` ile kurulan üç listede Yazdır, CSV, Excel, PDF, Kopyala ve onları taşıyan menü düğmesi yoktur; Ekle üç listede durur; sütun menüsü bugün hangi listede varsa orada durur; Görünümü Kaydet yalnız o listede bugün varsa aranır; süzgeç Toplantılar ve Türler'de durur, Seriler'de zaten yoktur. Sabotaj: r5: bir listede `exportPermitted` kaldırılır (üçünde ayrı ayrı; yalnız sabotaj, geri alınır).

**Files.** `services/Diten.Platform/src/Diten.Platform.API/Controllers/MeetingsController.cs` (yalnız `ExportReport` ve satır sayısı başlığı);
`frontend/Diten.Web/Controllers/MeetingsController.cs` (yalnız `ApiReportExport` ve yalnız onun kullandığı `ProxyFileAsync`); `Views/Meetings/Report/_Filter.cshtml`,
`Report/Index.cshtml`, `wwwroot/assets/js/Meetings/Report/index.js`, `Meetings/index.js`, `Meetings/types/index.js` ve `Meetings/series/index.js` (yalnız `exportPermitted`); `docs/guides/operations/meetings-user-guide-tr.md` ve
`go-live-2026-09-meetings-task-engine.md` (yalnız indirmeyi anlatan cümleler). **Ortak dosyalar (`dt-defaults.js`, `diten-datatable.js`) değişmez; değişmesi gerekirse iş durur.** Sayfa altındaki dosya notu sayfadan kalkar. İşleyici, dosya yazıcıları,
sözlük satırları ve denetim kaydı kodu S53 P3 için kalır. Yeni testler: `meetings-no-export.test.js`, `MeetingReportExportClosedTests.cs`,
`MeetingReportExportSenderTests.cs`.
**Changed tests.** `MeetingReportAccessHttpMongoTests.cs` ve `MeetingAccessHttpMongoHost.cs`: gizleme, günlükte sızıntı olmaması ve kiracı ayrımı iddiaları
dosya için de sürer; HTTP yerine `IMediator` ile `ExportMeetingReportQuery` gönderilerek ölçülür. `meeting-report-screen.test.js`'in üç aktarma testinin yerine R-4
gelir. **İddia sayısı azalırsa iş durur.**

**Depends on:** hiçbir dilim. Taban güncel ana daldır. Aynı dosyalara yazan dilimlerle (S53 P1, S43, S38) sıra §24.7'nin R4 cümlesindedir. R-5'teki "Görünümü Kaydet"
yalnız o listede bugün varsa aranır. **Evidence:** E5. **Estimate:** 1,5–3 saat.

### 24.60 İlk sürümün sınırı — Tür, Seri ve Rapor ikinci sürümdedir

**Status: draft / not approved.** Sahip 31 Aralık 2026'da çizimleri "şimdilik" onayladı; Yayımla penceresi, Tür, Seri ve Rapor'u açık bıraktı
(CT · 4Modul aktardı; gezi kaydı "31 Aralık"). O söz görünüş içindir; paket onayı ya da kod izni değildir.

**a) Kural.**
- Bu sürüm Liste (takvimiyle), Oluştur, Düzenle, Ayrıntı ve Tutanak ekranlarını ve onların sunucu, posta ve ortak parça işlerini kapsar.
  Aşağıdaki listedeki satırların kodu yazılmaz, bitiş ölçütü sayılmaz.
  Metinleri yerlerinde durur ki numaralar değişmesin; ikinci sürümün incelemesinde ve onayında geçerli olurlar.
- Bu bölümle başka bir cümle çelişirse bu sürümde bu bölüm geçerlidir; §24.57 ve §24.58'in "bu bölüm geçerlidir" cümlelerinin de üstündedir. §24.32–§24.41'deki S29–S37 metinleri değişmedi.
- **Bağlılıklarda "S38".** Başka bir işin bağlılığında (S39, S37 P3 ve P5 gibi) geçen "S38", bu sürümde S38'in ilk sürüm yarısıdır: Toplantılar listesi,
  Oluştur, Düzenle, Ayrıntı ve tablodan yanıt. DL-38'in kapanması beklenmez.
- **S53 P2 birleşmeden bu paketin hiçbir sürümü canlıya çıkmaz** (§24.43 madde 12). S43'ü taşıyan sürüm, toplantı oluşturmanın denetim kaydı (S25) birleşmeden de çıkmaz (madde 13).
- S53 P2'nin (§24.59) yazdığı satırlar dışında ilk sürüm `J/types/`, `J/series/`, `J/Report/`, onların görünümleri ve metinleri, `MeetingManifestProvider.cs`, `MeetingReportQueryHandlers.cs` ve
  `MeetingReportExportSerializer.cs` dosyalarına yazmaz. O ekranlar bugünkü gibi çalışır; ortak yazılan parça (`J/meeting-date.js`,
  `J/meeting-status.js`) onlara bağlanmaz.
- "Meetings/ altında" diye bütün klasörü tarayan ölçütler (BLD-5, Z-5) bu sürümde o üç klasörü ve S37 P1 birleşene kadar `minutes-editor.js`'i
  dışarıda bırakır; ikinci sürümün son işi taramayı bütün klasörde yeniden koşar.
- Tür ve Seri ekranlarının okuduğu `MeetingsIndex` anahtarları bu sürümde silinmez ve değerleri değişmez. Kalkan üç `Segment` anahtarını o ekranlar okumaz
  (kod okundu; iş metninde yeniden ölçülür).
- Tür, Seri ve Rapor 10 Ocak kapsamından çıkmadı; sıranın sonundadır.

**b) Yayımla penceresi: sahip bakacak.** Pencerenin yeni görünüşünü sahip görmedi. Önerilen: tek sütun; başlığın altında "3 kişi katıldı. 2 karar
yazıldı."; eksik varsa tek uyarı (seçilmeyen kişinin sayısı ve adı, bitiş saatinin gelmediği); altta "Tutanağı, toplantıyı görebilen herkes okur. E-posta
gönderilmez."; yalnız Vazgeç ve Yayımla. S37-P1-10, A-6, A-7, A-15 ve pencerenin öteki satırları **sahibin sözü gelmeden yazılmaz**. S37 P1 ve P4'ün
kalanı bunu beklemez: o söze kadar S36'nın bugünkü penceresi kalır, P1 ve P4 bu dört ölçüt olmadan teslim edilir, DL-37 açık kalır. Söz bu dört
ölçütü değiştirirse paketin yeni sürümü gerekir. Kimse "Katıldı" değilse "Katılan seçilmedi." yazar. "Düzeltme Yayımla"nın kendi penceresinin görünüşü bu
sürümde bugünkü gibi kalır; ret gelince ne olacağı S37-P1-4, S37-P1-5 ve BLD-9'daki gibidir. Pencere gelmeyenleri adıyla ve kararları metniyle yazmaz; bu fark sahibe pencereyle birlikte söylenir. Testler kaydedilmemiş bir
değişiklikle kurulur (sayılar ekrandan okunur). **Açık soru (sahip):** söz gelmeden bu pencereyle canlıya çıkılır mı?

**c) İkinci sürüm listesi.**

| No | Kural (yeri) | İlk sürümde kalan |
|---|---|---|
| IS-1 | Türler ve Seriler listeleri `createList` ile kurulur, sınırlı liste sayılır (§24.48, §24.54.6) | Toplantılar listesi |
| IS-2 | Türler ve Seriler ilk sırası Ad, A→Z (S38-2; sabotaj c'nin iki yarısı) | Toplantılar: başlangıca göre artan |
| IS-3 | Türler ve Seriler'de kesilen küme söylenir; `createList`'e geçişte 401'de oturum yenileme korunur (S38-5; sabotaj e) | 401'de oturum yenilenir (Toplantılar) |
| IS-4 | Türler ve Seriler'de Görünümü Kaydet (S38-39; sabotaj vv) | Toplantılar'da Görünümü Kaydet (S38-38) |
| IS-5 | Türler ve Seriler'de sütun menüsü ve sütun listeleri (S38-1, S38-4'ün iki yarısı) | Toplantılar |
| IS-7 | Menü: Türler, Seriler ve Rapor üst sayfasızdır (S38-10; sabotaj j; §24.54.6'nın §23.2 satırı; Ö6) | Menü kaydı değişmez. S38-20'nin iki düğmesi, iki sayfaya bugünkü menüden ulaşıldığı ölçülünce kalkar |
| IS-8 | Rapor tablosu ortak kurulumla açılır, yazıları Türkçedir (S38-4'ün Rapor yarısı) | — |
| IS-9 | Rapor 1440'ta yana taşmaz (S38-7'nin yarısı) | Ayrıntı 390'da taşmaz |
| IS-10 | Rapor'un kapsam cümlesi (F-12) | — |
| IS-11 | Rapor'da "Karar sahibi" adı (O-7'nin yarısı) | Tutanak'ta "Karar sahibi" |
| IS-12 | Rapor CSV'sinde şirket saati (S38-9; Ö3; sabotaj i, n): **S53 P3 ile, ikinci sürümden sonra**; DL-38'in kapanması bunu beklemez | — |
| IS-13 | Tür formunun E-İmza ve Kalite Kaydı açıklaması (F-1) | — |
| IS-14 | Seri formu: ad, gün ve saat kutuları, son gün, hata sayısı, düzenleme cümlesi (F-2, F-3, F-4, F-5, F-6, F-8, F-9, F-11) | — |
| IS-15 | Tür ve Seri sade yazıları ve kart açıklamaları (F-10) | — |
| IS-16 | Seri formunda telefonda ikinci düğme çifti (F-13; [K32]) | Tutanak'ta ikinci düğme çifti (D-15) |
| IS-17 | Seri formunda saat diliminin adı (F-7 ve Z-5'in Seri yarısı) | Form, Ayrıntı ve Tutanak |
| IS-18 | Tür ve Seri kaydetme, silme bildirimleri (BLD-1'in iki yeri, BLD-3'ün iki kaydı; BLD-2, 4, 5, 6, 7, 8, 9, 10, 11 ve 13'ün o yarıları) | Kalan 14 yer ve iki kayıt |
| IS-19 | Tür ve Seri formlarında yer tutucu, zorunlu alan ve tarih biçimi (§24.48'in form cümleleri) | Oluştur, Düzenle ve Ayrıntı (S38-6, S38-7, S38-8) |

**d) Yanlış geçiş olmasın diye.** S38-13 (görünürlük kanıt testi) ile N-6, Rapor'un bugünkü sunucu yanıtını yalnız okur; Rapor ekranını değiştirmez, ilk
sürümde kalır. S25, S39 ve S33 türleri bugünkü uçtan okur; Tür formunun değişmesini beklemez. S50 P1 yalnız katılımcıdır.

## 25. Audited Events

> Added by R1 (AUD-001 §10.1 transition rule: the first job that adds or changes a write command writes this section
> for **all** of the module's write commands). The ledger line numbers refer to
> `tests/architecture/audit-ledger/Diten.Platform.md@2904f4029`, section "Bilinen borç". That list **only shrinks**.
> A slice that moves a command to path `a` removes its line in the same commit. **No R1 command may be added to the
> debt list.** "Known debt" below is the measured status today. It is **not** an exception class. Yol `a` = Platform
> `IAuditableCommand` + `IAuditMetadataProvider` (the `platform-merkezi` trace, best effort with a warning log, AUD-001
> §4.2). The audit category is Q13 (with Q23 for the shared mirror). **Confidential meetings: names only (S15-7,
> pre-review 1 F-40).** On every row below that touches a meeting whose effective flag is true, a changed content
> field is written by name only: no value, before or after, of `Title`, `Description`, `Location` or agenda `Text`.
> The ids, counts, `IsConfidential` and the changed field names stay. Where a row below lists one of those four
> fields, it is a value only for a non-confidential meeting, and only through the carrier; **whether a
> non-confidential meeting's row writes those values at all is open question Q28** (R3: answered, (C); §24.54.3) (pre-review 2 F-47: AUD-001 §3
> allows values or names, and its "name, not value" sentence covers the data a record must not carry), and the rows
> below follow its answer. **`EntityId` (pre-review 1
> F-42).** A row whose command creates a record takes its `EntityId` from a server-only id generated on the command
> (`NewMeetingId` for `CreateMeetingCommand` and `ScheduleFollowUpMeetingCommand`, S25-7; the same rule for the series,
> type, category and agenda-line creates in their slices), because `AuditBehavior` fixes `EntityId` when it builds the
> plan. **Replays (review 09 F-55).** A create or a follow-up that only answers with an existing meeting is not
> recorded as a creation of the generated id: `MeetingCommandFactory` resolves the replay before the command runs, and
> the record then names the real meeting under its own replay event (`meetings.meeting.create-replayed`,
> `meetings.meeting.follow-up-replayed`, `Operation = Execute`; S25-7). A call that loses a race it could not resolve
> answers 409 and is recorded `Failed`. A row whose one command writes several records of **several** objects (the
> sweep, a bulk delete, the import, the reminder job) is a batch record with `EntityId` null, as Platform's bulk
> commands write today (`BulkDeleteDocumentAccessPolicyCommand.cs:11-17`), and names its ids in the record. A command
> that writes several rows of **one** meeting names that meeting: `EntityType` Meeting, `EntityId` = the command's
> `MeetingId`, known when the plan is built (AUD-001 §3 row 5; pre-review 3 F-61). **S28 adds only an access
> check to many rows** (R1-D12 access-check-only rule),
> **except the three stated deferred write changes** of R1-D12 (the sweep's unchained fallback, the follow-up
> completion, and the scheduler's `Accepted` attendee row; review 04 F-28 b, Q25), which the
> `GenerateDueMeetingSeriesCommand`, `ScheduleFollowUpMeetingCommand` and `CreateMeetingCommand` rows name. The
> access-check rows say "S28: access check" and stay where they are unless another slice changes what they write.
> **Handler facts (review 05 F-30).** `AuditBehavior` takes a command's metadata before its handler runs, so every
> field below that only the handler knows (a written count, an outcome, a stored before-value, the effective
> confidentiality that decides the names-only rule, a content value, the stamp count) is written through S25's
> post-handler carrier `MeetingAuditFacts`, whose recording S25-7 measures first. If that measurement fails, those
> fields leave the rows and only command fields stay (R1-D12), and no content value is written for any meeting
> (S15-7). **Read rows (review 06 F-37).** The last three rows are **reads**:
> single opens of a confidential meeting, an HR-confidential record by owner decision (AUD-001 §7). They go to the
> central log through the writer Q26 decides, never to an equivalent trail.

| Komut | Olay adi | Nesne (tur) | Yol | Onceki/sonraki ya da degisen alanlar | Istisna sinifi + gerekce |
|---|---|---|---|---|---|
| CreateMeetingCommand | meetings.meeting.created; on a resolved replay meetings.meeting.create-replayed (`Operation = Execute`; review 09 F-55) | Meeting | today known debt (L76) → **a in S25** (S15, S26 and S27 then extend it). S28 (before S25): `CanView` on `FollowUpOfMeetingId` and on the replay branch, 200 or 409 on a replay, the up-front creator rule (400 `MEETING_CREATOR_CANNOT_VIEW`, review 03 F-19) and the system-origin marker (S28-4, S28-10); those are refusals and access checks only. S28 also adds the command-only `PreAcceptedUserId` parameter (owner answer Q25), set only by `ScheduleFollowUpMeetingHandler`: the row of that one user is written `Accepted`. This is a write change, which does not move the command in S28 under R1-D12's stated deferral (no event in S28; S25 moves it and S25-7 tests the field; an `Accepted` attendee row is written today for the organizer). S43 (R3, once in force, before S25): a stale record gives a new meeting; the command still moves in S25 (R1-D12, stated deferral of S43) | EntityId = the command's `NewMeetingId` for a creation (pre-review 1 F-42), and the resolved `ReplayOfMeetingId` for a replay (review 09 F-55; resolved before the plan by `MeetingCommandFactory`, S25-7); a lost race is `Failed` and names the id it tried to write. After: MeetingTypeId, StartAt, EndAt, OrganizerUserId, IsConfidential, attendee and agenda counts, PreAcceptedUserId when set; a `Title` value only when not confidential, otherwise the name only (S15-7, F-40); on a replay the preparation line results (S26-4). `NewMeetingId`, `ReplayOfMeetingId`, `PreAcceptedUserId`, `MeetingTypeId`, `StartAt`, `EndAt` are command fields; the effective organizer, `IsConfidential`, the written counts, the line results and the `Title` value go through the S25 carrier (review 05 F-30) | — |
| UpdateMeetingCommand | meetings.meeting.updated | Meeting | today known debt (L171) → **a in S15** (S28: access check first; S15 also runs a type change in a Platform transaction that claims the new type, the type write guard, review 09 F-54; that writes the type's `MeetingWriteToken`, a concurrency token with no meaning, and is not recorded) S35 adds the response reset (R1-D12, S35 deferral); recorded from S15. | Before/after of the changed fields: MeetingTypeId, StartAt, EndAt, Title, Location, Description, IsConfidential (the stored value and the new value, S15-2); on a confidential meeting `Title`, `Location` and `Description` by name only (S15-7, pre-review 1 F-40); on a non-confidential meeting `Title`, `Location` and `Description` in the form Q28 decides (pre-review 2 F-47) | — |
| CancelMeetingCommand | — | Meeting | known debt (L69). S28: access check only (R1-D12), so it stays | — | not an exception; what it writes does not change in R1 |
| ReassignMeetingOrganizerCommand | meetings.meeting.organizer-reassigned | Meeting (+ MeetingAttendee) | today known debt (L128) → **a in S27**, which changes what it writes: the new organizer's attendee row is made or created required and `Accepted` in the same Platform transaction (S27-8; review 06 F-36). S28: access check before that | After: MeetingId, NewOrganizerUserId (command fields); through the carrier, the previous OrganizerUserId and the organizer-row action (created, made-required-and-accepted or unchanged) | — |
| AddMeetingAttendeesCommand | meetings.attendee.added | Meeting (`EntityId` = the command's `MeetingId`, pre-review 3 F-61; writes MeetingAttendee rows and the meeting's `Version`) | today known debt (L57) → **a in S16**, which changes what it writes: the rows and the meeting's `Version` in one Platform transaction, with the lifecycle check inside it (S16-8; review 09 F-57). S27 extends it (`IsOptional`). S28: access check before that | After: MeetingId (command field); the added user ids and the skipped ones with their reason, and from S27 IsOptional each (handler facts, through the S25 carrier) | — |
| RemoveMeetingAttendeeCommand | — | MeetingAttendee | known debt (L135). S28: access check only. S16 puts its two existing writes (the meeting's `Version`, then the row's delete) into one Platform transaction with the lifecycle check inside it (S16-8; review 09 F-57); the documents and values it writes do not change, so it stays. R3, S50 P1 (once in force) puts these two writes into one transaction before S16; S16 then adds the lifecycle check inside it. The documents and values do not change, so the command stays (R1-D12) | — | not an exception; what it writes does not change in R1 |
| AddAgendaItemCommand | meetings.agenda-item.added | AgendaItem | today known debt (L55) → **a in S27** (gains presenter and duration). S28: access check before that | After: MeetingId, Text, PresenterUserId, DurationMinutes; on a confidential meeting `Text` by name only (S15-7, pre-review 1 F-40); EntityId = a command-generated id (F-42) | — |
| UpdateAgendaItemCommand | meetings.agenda-item.updated | AgendaItem | today known debt (L168) → **a in S18** (S27 extends it). S28: access check before that | Before/after: Text, PresenterUserId, DurationMinutes; MeetingId; IsMandatory; on a confidential meeting `Text` by name only (S15-7, pre-review 1 F-40) | — |
| DeleteAgendaItemCommand | meetings.agenda-item.deleted | AgendaItem | today known debt (L95) → **a in S18**. S28: access check before that | Before: Text, IsMandatory; MeetingId; on a confidential meeting `Text` by name only (S15-7, pre-review 1 F-40) | — |
| ReorderAgendaCommand | — | AgendaItem | known debt (L137). S28: access check only, so it stays | — | not an exception; what it writes does not change in R1 |
| CreateTaskFromMeetingCommand | — | RecordLink (+ MOD-0024 task) | known debt (L85). S28: access check only. S26 **calls** it in-process for each preparation line and does not change what it writes. If S26 has to change it, it moves to **a in S26**. | — | not an exception (the task itself has its own trace, `gorev-etkinlik-akisi`) |
| LinkExistingTaskCommand | — | RecordLink | known debt (L124). S28: access check only, so it stays | — | not an exception; what it writes does not change in R1 |
| ScheduleReviewMeetingForTaskCommand | — | Meeting + RecordLink | known debt (L157). Its own write (the `reviewMeeting` link) does not change in R1, so it stays (R1-D12). Corrected by pre-review 2 F-51: the meeting it creates through `CreateMeetingCommand` does change. From S25 it gets the type's template lines (it sends no agenda, R1-D6, S25-5), from S18 the mandatory lines (S18-2), and from S16 and S18 its minutes publish follows the attendance and outcome rules that keep the task's review gate closed until then (S16-7, S18-5). The lines are recorded on the `CreateMeetingCommand` row (its agenda count); the publish is `PublishMinutesCommand`, which stays in K2 debt (Q14 (a)) | — | not an exception; what it writes itself does not change in R1 |
| RespondToInvitationCommand | — | MeetingAttendee | known debt (L141). S28: its attendee-row check moves ahead of its 409 and 400 checks (S28-1; access check only), so it stays | — | not an exception; what it writes does not change in R1 |
| SaveMinutesDraftCommand | — | MeetingMinutesVersion | known debt (L155); S28 access check; S17 adds a field. It **stays in debt** under CT decision Q14 (b) (not K2; moving it to path `a` is allowed and left to S17) | — | not an exception; Q14 (b) |
| PublishMinutesCommand | — | MeetingMinutesVersion | known debt (L126); S28 access check; changed by S16, S18 and S27. **Stays in debt**: K2 class (CT decision Q14 (a)), no path `a` until the in-transaction path (K1) exists | — | not an exception; K2 debt rule, AUD-001 §4.4 |
| CorrectPublishedMinutesCommand | — | MeetingMinutesVersion | known debt (L72); S28 access check; changed by S16, S17, S18 and S27. **Stays in debt**: K2 class (Q14 (a)) | — | as above |
| ScheduleFollowUpMeetingCommand | meetings.meeting.follow-up-scheduled; on a resolved replay meetings.meeting.follow-up-replayed (`Operation = Execute`; review 09 F-55) | Meeting (+ AgendaItem, RecordLink) | today known debt (L156) → **a in S25**, which changes how its agenda is ordered (S25-8; review 01 F-2). S28: source access check, the system-origin marker forwarded, `RequireCreatorCanView: false` on the create it sends, and the rule for a meeting that was not newly written: the fixed 409 for a caller who cannot view it, 409 `MEETING_FOLLOW_UP_CONFLICT` when it is not a follow-up of the source, and the idempotent completion when it is and the meeting is scheduled; a cancelled or completed one gets its lifecycle 409 (S28-10; review 03 F-24, review 04 F-26). S28 also adds the scheduler as an `Accepted` attendee of the create it sends (`PreAcceptedUserId`) when the scheduler is a party of the source and not the new organizer (owner answer Q25). The completion and the scheduler row are write changes, not access checks. They do not move the command in S28, under R1-D12's stated deferral (review 04 F-28 b): there is no event in S28, S25 moves the command (S25-7 tests the new field), and both changes write only kinds of rows a follow-up writes today (a link and carried lines; an attendee row through `CreateMeetingCommand`). S15: inherited confidentiality (S15-10) | EntityId = the command's `NewMeetingId` for a new follow-up, which it passes to the create it sends (pre-review 1 F-42), and the resolved `ReplayOfMeetingId` for a replay, the target of its own idempotency link or the meeting with the create's key (review 09 F-55; S25-7). After: SourceMeetingId, ReplayKind, carried line count, `Result` on a replay (`linked`, `completed` or `already-linked`; S28-10's completion carries first and writes the link last, review 09 F-56), SchedulerAddedAsAttendee (true when S28-10's Q25 rule added the caller), IsConfidential; a `Title` value only when not confidential, otherwise the name only (S15-7, F-40). `NewMeetingId`, `ReplayOfMeetingId`, `ReplayKind` and `SourceMeetingId` are command fields; the rest are handler facts and go through the S25 carrier (review 05 F-30) | — |
| CreateMeetingSeriesCommand | meetings.series.created | MeetingSeries | today known debt (L77) → **a in S21**. S23 adds the server-only `CreatedFromMeetingId` and the adoption's `CanView` (S23-8) | After: Name, MeetingTypeId, Frequency, Interval, StartsAt, EndsAt, OrganizerUserId, TitleTemplate, CreatedFromMeetingId | — |
| UpdateMeetingSeriesCommand | meetings.series.updated | MeetingSeries | today known debt (L172) → **a in S21**. S15: the series visibility check for a confidential subtype (S15-13; access check only, pre-review 2 F-46) | Before/after of the changed fields | — |
| DeleteMeetingSeriesCommand | — | MeetingSeries | known debt (L97). S15: the series visibility check for a confidential subtype (S15-13; access check only, R1-D12, pre-review 2 F-46), so it stays | — | not an exception; what it writes does not change in R1 |
| GenerateDueMeetingSeriesCommand | meetings.series.occurrence-processed | MeetingSeries | today known debt (L118) → **a in S21**, which changes what the sweep writes (titles from the template, the claim advanced on skipped days; review 01 F-2). S28 (before S21): creates the system-origin marker with the series organizer, checks the chain source with it, and falls back to an unchained create with a `meetings.series.chain_broken` warning log when the organizer cannot view the source (S28-4, S28-11; review 03 F-18). The fallback is not an access-check-only change: it is a different write in the same call. It does not move the command in S28, under R1-D12's stated deferral (review 04 F-28 b). The command has no event in S28 (no meeting audit row before S25, Q13 and Q23). S21 moves it, and its event records `created-unchained`. The fallback writes no new kind of data: it writes the claim and the pointer as today, and it creates the meeting through `CreateMeetingCommand` as a first instance does, with no link and no carried line | One batch record per sweep run, `EntityId` null: the command processes up to 200 series (`GenerateDueMeetingSeriesHandler.cs:30, 48, 59`), and each occurrence's meeting has its own create or follow-up record with its own `EntityId` (pre-review 1 F-42). After, per processed series: SeriesId, occurrence id, outcome (created, created-unchained, skipped or failed), created MeetingId, and for created-unchained the previous MeetingId. All are handler facts (the command carries `NowUtc`, `MaxSeries` and the correlation id) and go through the S25 carrier (review 05 F-30) | — (not İ2: it writes the claim `LastProcessInstanceId` on `MeetingSeries`) |
| CreateMeetingTypeCommand | meetings.type.created | MeetingType | today known debt (L78) → **a in S15** | After: every type field including the QA flags and MeetingCategoryId | — |
| UpdateMeetingTypeCommand | meetings.type.updated | MeetingType (+ Meeting, the type stamp) | today known debt (L173) → **a in S15**, which also adds the type stamp: a false → true change of `IsConfidential` sets `Meeting.IsConfidential = true` on every meeting of the type in the same Platform transaction (S15-11; owner decision, review 06 F-34), and a true → false change runs the same stamp before the flag is lowered (the closing stamp, pre-review 1 F-43; a backstop since the type write guard of review 09 F-54) | Before/after of the changed fields; QA flags named separately; `IsConfidential` before and after and `ConfidentialStampedMeetingCount` on a raise or a lowering (the stored values and the count are handler facts, through the S25 carrier) | — |
| DeleteMeetingTypeCommand | meetings.type.deleted | MeetingType | today known debt (L98) → **a in S19** | Before: Name, MeetingCategoryId | — |
| CreateMeetingCategoryCommand | meetings.category.created | MeetingCategory | **a** (new, S19) | After: Name, Description, SortOrder | — |
| UpdateMeetingCategoryCommand | meetings.category.updated | MeetingCategory | **a** (new, S19) | Before/after: Name, Description, SortOrder | — |
| DeleteMeetingCategoryCommand | meetings.category.deleted | MeetingCategory | **a** (new, S19) | Before: Name | — |
| BulkDeleteMeetingCategoryCommand | meetings.category.bulk-deleted | MeetingCategory | **a** (new, S19) | Deleted ids; refused ids with reason | — |
| ImportMeetingTypeCatalogueCommand | meetings.type-catalogue.imported | MeetingCategory + MeetingType (+ Meeting, the type stamp) | **a** (new, S24) | Batch record, `EntityId` null (F-42). File SHA-256; created, updated and unchanged counts; created ids; updated ids with changed field names; for each subtype whose `isConfidential` changed, its id and `ConfidentialStampedMeetingCount` (the type stamp in the import's transaction, S24-6, pre-review 1 F-39) | — |
| SetMeetingAttendeeRoleCommand | meetings.attendee.role-changed | Meeting (`EntityId` = the command's `MeetingId`, the same rule as the attendee add, pre-review 3 F-61; writes the MeetingAttendee row and the meeting's `Version`) | **a** (new, S27); the row and the meeting's `Version` in one Platform transaction (S27-9; review 09 F-57) | Before/after: IsOptional; MeetingId, UserId | — |
| SendDueMeetingPreparationRemindersCommand | meetings.preparation-reminder.sent | Meeting | **a** (new, S26) | After: MeetingId, PreparationReminderSentForStartAt, open count. No titles. It is job-triggered with no user, so the same no-user question as §24.27 applies. | — (not İ2: it writes the claim marker on `Meeting`) |
| GetMeetingByIdQuery (**read**; confidential meeting only) | meetings.meeting.confidential-opened (surface `detail`) | Meeting | **read audit, new in S15** (S15-12): central log through the Q26 writer, written after the access check and before the response; **fail-closed** (503 `MEETING_CONFIDENTIAL_READ_NOT_RECORDED`). Owner decision: a confidential meeting is an HR-confidential record (AUD-001 §7; review 06 F-37) | Actor (from the token), tenant, EntityId = MeetingId, SourceModule `MOD-0357`, surface, request correlation id. No title, description, location, agenda or minutes text | — (a read row, AUD-001 §7; not a write command) |
| GetLinkedTasksQuery (**read**; confidential meeting only) | meetings.meeting.confidential-opened (surface `tasks`) | Meeting | **read audit, new in S15** (S15-12), as above | As above | — (a read row, AUD-001 §7) |
| GetMeetingMinutesQuery (**read**; confidential meeting only) | meetings.meeting.confidential-opened (surface `minutes`) | Meeting | **read audit, new in S15** (S15-12), as above | As above | — (a read row, AUD-001 §7) |

Notes:
- `PreviewMeetingTypeCatalogueImportQuery` is a **query** that writes nothing, so it is not a command row. If it is
  ever implemented as a command, its class is İ5 ("hiçbir kalıcı kaydı değiştirmez — önizleme").
- **K2.** This draft reads the seven new commands as configuration or operational records, not K2 (S26's reminder
  and S27's role change included). The CT confirmed this for the type, main-type and import commands under Q14 (c).
  **Writes on a confidential meeting are not classified yet: Q27 (pre-review 1 F-41), open.** The F-37 owner decision
  made a confidential meeting an HR-confidential record (AUD-001 §7), and whether its writes are also K2 (§4.3, §4.4)
  is Q27's question; this table does not answer it. Until Q27 is answered, the rows above that touch a meeting are
  written as path `a` for the meetings that exist before S15 (none is confidential), and S15 does not start. If the
  answer is (B) or (C), the rows of the commands Q27 lists change in the slice the answer names.
- **The first audit row and the shared mirror.** S25 is the first slice that writes a meeting audit row. Its category
  follows Q13 and Q23. S25 does not start until Q23 is answered; yes → the shared mirror gets `["Meetings"] = 18`
  (written by this CT after the owner's explicit XMC-001 answer, reviewed by the library owner, per card S-90 §7c), and
  its drift test (`CentralAuditDispatcherTests.cs:155`) stays green in the same slice; no → `PlatformConfiguration` is
  used and Q13 is reopened.
- **Read audit (review 06 F-37).** Only the three single opens above are read-audited. The list, calendar and
  report screen are not single opens; the report's bulk export is already recorded by `IDataExportAuditWriter`; no
  single-meeting export or print exists. **Content-free instead of recorded (pre-review 1 F-38):** for a confidential
  meeting, the minutes write responses and the create replay withhold stored content (`ContentWithheld`), and the
  report and export show `MEETING_CONFIDENTIAL_CONTENT` in place of its decision text (S15-12), so these paths write
  no read row. A non-confidential meeting writes no read record. A refused open (404) writes
  none either, because nothing was opened. `AuditBehavior` skips queries (`AuditBehavior.cs:109-118`), so the read rows
  never use path `a`'s pipeline; they use the central writer that Q26 decides.
- **No-user commands.** `CreateMeetingCommand`, `ScheduleFollowUpMeetingCommand`, `GenerateDueMeetingSeriesCommand`
  and `SendDueMeetingPreparationRemindersCommand` run from the sweep or the reminder job with no user. The first
  slice that moves each one measures that `AuditBehavior` accepts it (§24.27).
- `tests/architecture/audit-ledger/Diten.Platform.md` is in `tests/**`. Each slice that moves a command edits it
  (removing lines only), and `AuditTrailStandardTests` must be green in that slice.
- **S29 to S37 (R2).** No meeting command moves to path `a` in these slices: a change that only adds a refusal or only
  sends mail does not move a command (R1-D12). The one exception in what is written is S35's stated deferral (R1-D12;
  the `UpdateMeetingCommand` row).

---

## 26. Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi (SOP §23.1) |
|---|---|---|---|
| DL-1 | Corrections inside the delivered S1 to S12 that stay within this module (for example the subtype index fix in §24.24; R3 [K17]: once in force, that example moves to DL-50). A correction that crosses a module seam is not DL-1: it needs its own WP row at E5. | Implementation Notes | E4 |
| DL-13 | S13 page help and tour | S13 — Page help and Meetings tour | E3 |
| DL-14 | S14 honest flags | S14 — Honest display of the type flags | E3 |
| DL-15 | S15 confidential type | S15 — Confidential meeting type, Audited Events | E5 (crosses the Task Center projection, notifications, the report and the central audit log; the type stamp with its type-write-guard race rows (review 09 F-54; rows (e) and (f) and the cross-tenant claim row, pre-review 3 F-60 and F-62), the closing-stamp backstop and moved-out rows, the confidential read audit and the series visibility matrix with its sweep row run on real Mongo; pre-review 2 F-46, F-48) |
| DL-16 | S16 mandatory attendance | S16 — Mandatory attendance before publishing | E5 + persistence L3 (quality-record minutes; SOP §23.1 "Compliance/financial persistent record: L3"; E5 because the S16-7 row crosses MOD-0024's review-meeting gate, SOP §23.1 "Cross-module capability seam: E5", pre-review 2 F-51; the S16-8 race rows between an attendee change and the publish run on a real Mongo replica set, review 09 F-57; the environment prerequisite of §24.26 (c) is measured before the slice, pre-review 3 F-63) |
| DL-17 | S17 agenda note and outcome | S17 — Note and outcome per agenda item | E4 + persistence L3 (quality-record minutes) |
| DL-18 | S18 mandatory agenda items | S18 — Mandatory agenda items for quality-record types, Audited Events | E5 + persistence L3 (quality-record minutes; E5 because the S18-5 review-meeting gate row crosses MOD-0024's task gate, pre-review 2 F-51) |
| DL-19 | S19 main type backend | S19 — Main type and subtype default fields (backend), Audited Events | E4 |
| DL-20 | S20 type screens | S20 — Type screens and grouped type picker | E4 |
| DL-21 | S21 daily and series title | S21 — Daily frequency and series title template, Audited Events | E5 (Q8 answered yes: reads the working calendar) |
| DL-22 | S22 create auto-fill | S22 — Create-form auto-fill of the other fields | E5 (positions and people from the organization and task modules) |
| DL-23 | S23 repeat on create | S23 — Repeat on create | E4 (including a sweep run after create and the real-Mongo partial index test) |
| DL-24 | S24 catalogue importer | S24 — One-off type catalogue importer, Audited Events | E5 (reads the MOD-0024 task-type catalogue and organization positions; the type stamp it calls runs on real Mongo, pre-review 1 F-39) |
| DL-25 | S25 agenda at create | S25 — Agenda at create (today's type template), Ortak gündem satırı — 1. parça (S25'ten hemen önce), Audited Events | E5 (create, persistence, invite mail, follow-up, series and Task Center review-meeting paths; E5 because the S25-5 review-meeting row runs through MOD-0024's task write gate on `POST tasks/{taskId}/schedule-review-meeting`, SOP §23.1 "Cross-module capability seam: E5", pre-review 2 F-51; E4 before fix round 7; the S25-7 replay audit rows, review 09 F-55, run through the real `AuditBehavior` on real Mongo; the S25-8 cut rows, pre-review 3 F-59, run at handler level on real Mongo) |
| DL-26 | S26 preparation tasks | S26 — Preparation tasks on the create form (never a block), Audited Events | E5 (creates MOD-0024 tasks through the bridge under the real assignment guard; background reminder) |
| DL-27 | S27 attendee roles and agenda time box | S27 — Required and optional attendees with agenda presenter and time box, Audited Events | E4 (persistence, RBAC and tenant, `.ics` content, the organizer row on reassignment, the S27-9 role-change race row on a real Mongo replica set, review 09 F-57) |
| DL-28 | S28 meeting access security | S28 — Meeting access security (writes and BL-541), Audited Events | E5 (the write matrix over HTTP with real Mongo, its series rows at handler level with real Mongo, the carry cut-off and double-completion rows at handler level with real Mongo, review 09 F-56; crosses the MOD-0024 read rule and the Task Center projection) |
| DL-29 | S29 meeting mail time | S29 — Meeting mail time and calendar file | E5 (reads the working-hours provider; DL-21 is the precedent) |
| DL-30 | S30 manage rule | S30 — Manage rule and `manage-all` | E5 (new key, role screen, permission synchronisation) |
| DL-31 | S31 buttons and response bar | S31 — Buttons by right and the response bar | E5 (Task Center card and calendar counter) |
| DL-32 | S32 Meet link | S32 — Open Google Meet and clickable Location | E3 (screen only; writes no state) |
| DL-33 | S33 invitations | S33 — Invitations to the right people | E5 (mail, people directory) |
| DL-34 | S34 follow-up people | S34 — Follow-up keeps the people | E5 (follow-up path and mail) |
| DL-35 | S35 ask again | S35 — Ask again when the time changes | E4 (transaction, `.ics`, one-transaction write) |
| DL-36 | S36 publish rules | S36 — Publish saves first; no early or empty minutes | E5 + persistence L3 (quality-record minutes; a test of another module) |
| DL-37 | S37 correct minutes | S37 — Correct published minutes (small form), S37 — Beş iş metni (P1–P5) | E4 + persistence L3; P3'ün görev satırı E5 (MOD-0024'ün okuma kuralı); "Çizim turunun ekran değişiklikleri"nin S37'ye düşen satırları (G7, O-7'nin Tutanak yarısı) burada kapanır |
| DL-38 | S38 list and form | S38 — List and form fixes with computed status, Çizim turunun ekran değişiklikleri | E4. İlk sürümde Liste, Oluştur, Düzenle ve Ayrıntı yarısı vardır; **DL-38, §24.60'ın Tür, Seri ve Rapor satırları bitmeden kapanmaz** (IS-12 ve O-6 dışında) |
| DL-39 | S39 form order | S39 — Form order and duration, Çizim turunun ekran değişiklikleri | E3 |
| DL-43 | S43 new meeting after a cancel or move | S43 — A cancelled or moved meeting does not block a new one | E5 (create, a real-Mongo race, mail) |
| DL-50 | S50 consistent removal | S50 — Consistent removal of people / types / series | E5 (delete behaviour, database index). P1 (attendee) is in R3; P2 is in the rest of addendum B, and **DL-50 does not close before P2** |
| DL-51 | S51 decision keeps its task link | S51 — A decision keeps its task link | E5 + persistence L3 (real Mongo, a race at handler level; görev MOD-0024'ün komutundan açılır; gönderimi S36 ile birlikte) |
| DL-52 | S52 form script split | S52 — Split the meeting form script | E3 (behaviour does not change) |
| DL-53 | S53 server-paged list | S53 — Server-paged meeting list, S53 P2 — Dosyaya aktarma kapalı | E5 (real Mongo). P1 ve P2 ilk sürümdedir; P2 hiçbir dilimi beklemez (§24.59). P3 (yetkili aktarma) daha sonradır; **DL-53 P2 bitmeden kapanmaz, P3'ü beklemez** |
