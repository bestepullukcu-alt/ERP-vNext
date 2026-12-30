const fs = require("fs");
const path = require("path");
const { loadScript } = require("./load-script");
const { weekPayload, entry, installNetwork, ok, refused, flush, bootPage, readSource, TASK_A, TASK_B } = require("./time-entry-harness");

/*
 * MOD-0280-FU01 T2b — the approvals list and week, the category catalogue, the settings page, and the four live
 * findings on My Timesheet (E1–E4). The pages' real scripts; only the network is fake.
 */

const webRoot = path.resolve(__dirname, "..");
const ids = (view) => Array.from(readSource(view).matchAll(/id="([A-Za-z][\w-]*)"/g)).map(([, id]) => id);

function loadCore() {
  delete window.TimeEntryCore;
  loadScript("wwwroot/assets/js/TimeEntry/core.js");
}

// ── Approvals list ─────────────────────────────────────────────────────────────────────────────────────────────

describe("approvals list — bulk approve takes UNMARKED weeks only", () => {
  const clean = { weekId: "w-clean", approvalTaskId: "t-1", flaggedDates: [], autoClosedDates: [], holidayDates: [], outsideWorkingMinutes: 0 };
  const rows = [
    clean,
    Object.assign({}, clean, { weekId: "w-11h", approvalTaskId: "t-2", flaggedDates: ["2026-10-05"] }),
    Object.assign({}, clean, { weekId: "w-midnight", approvalTaskId: "t-3", autoClosedDates: ["2026-10-06"] }),
    Object.assign({}, clean, { weekId: "w-outside", approvalTaskId: "t-4", outsideWorkingMinutes: 30 }),
    Object.assign({}, clean, { weekId: "w-holiday", approvalTaskId: "t-5", holidayDates: ["2026-10-07"] }),
    Object.assign({}, clean, { weekId: "w-noTask", approvalTaskId: null })
  ];

  // The page script declares a top-level const (the Golden Reference shape), so it is loaded ONCE for the block.
  beforeAll(() => {
    loadCore();
    loadScript("wwwroot/assets/js/TimeEntry/Approvals/index.js");
  });

  beforeEach(() => {
    window.L10n = { BulkApproveConfirm: "Approve {0}?", BulkApproveDone: "{0} approved, {1} skipped.", BulkNothingSelected: "none" };
    window.showToast = vi.fn();
    window.showConfirm = vi.fn((_t, yes) => yes());
  });

  it("names every mark a bulk approval must not skip", () => {
    const list = window.TimeApprovalsList;
    expect(list.isMarked(rows[0])).toBe(false);
    rows.slice(1, 5).forEach((row) => expect(list.isMarked(row), row.weekId).toBe(true));
  });

  it("filters a selection down to unmarked, decidable weeks — even when select-all ticked the others", () => {
    const sendable = window.TimeApprovalsList.approvableIds(rows.map((r) => r.weekId), rows);
    expect(sendable).toEqual(["w-clean"]);
  });

  it("sends ONLY the unmarked weeks to the bulk endpoint", async () => {
    const calls = installNetwork([["POST", "/TimeEntry/Approvals/api/bulk", () => ok({ approved: ["w-clean"], skipped: [] })]]);
    window.TimeApprovalsList.bulkApprove({ ids: rows.map((r) => r.weekId), rows });
    await flush();
    const post = calls.find((c) => c.method === "POST");
    expect(post.body).toEqual({ weekIds: ["w-clean"] });
    expect(window.showToast).toHaveBeenCalledWith("1 approved, 0 skipped.", "success");
  });

  it("sends nothing when only marked weeks were selected", async () => {
    const calls = installNetwork([]);
    window.TimeApprovalsList.bulkApprove({ ids: ["w-11h", "w-holiday"], rows });
    await flush();
    expect(calls).toHaveLength(0);
    expect(window.showToast).toHaveBeenCalledWith("none", "warning");
  });
});

// ── Approval week ──────────────────────────────────────────────────────────────────────────────────────────────

describe("the approver's read-only week", () => {
  const WEEK_URL = "/TimeEntry/Approvals/api/w-1";
  const week = () => weekPayload({
    weekId: "w-1", displayName: "Ayşe Yılmaz", status: "Submitted", revisionNumber: 2, correctionOfRevision: 1,
    submittedAtUtc: "2026-10-09T09:00:00Z", approvalTaskId: "task-9", approvalTaskVersion: 4,
    flaggedDates: ["2026-10-05"], autoClosedDates: [], holidayDates: [], outsideWorkingMinutes: 0,
    inForceRevisionNumber: 1,
    entries: [
      entry("2026-10-05", 690, { taskItemId: TASK_A, source: "Timer", taskTitle: "Batch record", capturedMinutes: 720, editedFromTimer: true }),
      entry("2026-10-06", 60, { categoryCode: "ADMINISTRATION" })
    ],
    correctionChanges: [
      { localDate: "2026-10-05", taskItemId: TASK_A, categoryCode: null, source: "Timer", sourceRef: null, previousMinutes: 600, currentMinutes: 690, taskTitle: "Batch record" },
      { localDate: "2026-10-06", taskItemId: null, categoryCode: "ADMINISTRATION", source: "Manual", sourceRef: null, previousMinutes: null, currentMinutes: 60 },
      { localDate: "2026-10-07", taskItemId: TASK_B, categoryCode: null, source: "Manual", sourceRef: null, previousMinutes: 45, currentMinutes: null, taskTitle: null }
    ]
  });

  async function bootWeek({ canApprove = true, canReject = true, routes = [] } = {}) {
    loadCore();
    document.body.innerHTML = `
      <div id="timeApprovalWeek" data-week-id="w-1" data-can-approve="${canApprove}" data-can-reject="${canReject}">
        <h5 id="taTitle"></h5><p id="taMeta"></p><div id="taNotice"></div><p id="taLoading"></p>
        <div id="taContent" hidden><div id="taMarks"></div><p id="taInForce" hidden></p><div id="taGrid"></div>
          <section id="taChangesCard" hidden><div id="taChanges"></div></section><p id="taCannotEdit"></p><div id="taDecision"></div></div>
      </div>`;
    window.L10n = {};
    window.showToast = vi.fn();
    window.showConfirm = vi.fn((_t, yes) => yes());
    window.__timeApprovalNoAutoInit = true;
    const calls = installNetwork(routes.concat([["GET", WEEK_URL, () => ok(week())]]));
    delete window.TimeApprovalWeek;
    loadScript("wwwroot/assets/js/TimeEntry/Approvals/details.js");
    await window.TimeApprovalWeek.init();
    await flush();
    return calls;
  }

  it("every id the test draws is in Details.cshtml", () => {
    const view = ids("Views/TimeEntry/Approvals/Details.cshtml");
    ["timeApprovalWeek", "taTitle", "taMeta", "taNotice", "taLoading", "taContent", "taMarks", "taInForce", "taGrid",
      "taChangesCard", "taChanges", "taCannotEdit", "taDecision"].forEach((id) => expect(view, id).toContain(id));
  });

  it("shows the person's correction of captured time WITH the value first measured, and no edit control", async () => {
    await bootWeek();
    const mark = document.querySelector("#taGrid [data-captured]");
    expect(mark.getAttribute("data-captured")).toBe("720");
    expect(mark.textContent).toContain("CapturedValue");
    expect(document.querySelector("#taGrid input, #taGrid textarea")).toBeNull();
    expect(document.getElementById("taMarks").textContent).toContain("MarkFlagged");
  });

  it("shows what the correction changes against the revision in force: changed, added, removed", async () => {
    await bootWeek();
    expect(document.getElementById("taChangesCard").hidden).toBe(false);
    const rowsEls = Array.from(document.querySelectorAll("#taChanges tbody tr"));
    expect(rowsEls).toHaveLength(3);
    expect(rowsEls[0].querySelector(".time-entry-change-before").textContent).toBe("10:00");
    expect(rowsEls[0].querySelector(".time-entry-change-after").textContent).toBe("11:30");
    expect(rowsEls[1].classList.contains("time-entry-change-added")).toBe(true);
    expect(rowsEls[2].classList.contains("time-entry-change-removed")).toBe(true);
    expect(rowsEls[2].textContent).toContain("UnreadableTask");
    expect(document.getElementById("taInForce").hidden).toBe(false);
  });

  it("a return without a reason is stopped on the page — nothing is sent", async () => {
    const calls = await bootWeek();
    document.getElementById("taReject").click();
    document.getElementById("taRejectSend").click();
    await flush();
    expect(document.getElementById("taRejectError").hidden).toBe(false);
    expect(calls.some((c) => c.method === "POST")).toBe(false);
  });

  it("a return with its reason goes to the decisions route with the approval task (Task Center's path)", async () => {
    const calls = await bootWeek({ routes: [["POST", "/TimeEntry/Approvals/api/decisions/reject", () => ok({})]] });
    document.getElementById("taReject").click();
    document.getElementById("taRejectReason").value = "Tuesday is missing";
    document.getElementById("taRejectSend").click();
    await flush();
    const post = calls.find((c) => c.method === "POST");
    expect(post.body).toEqual({ approvalTaskId: "task-9", expectedVersion: 4, comment: "Tuesday is missing" });
    expect(document.getElementById("taDecision").children).toHaveLength(0);
  });

  it("approve asks first, then sends the approval task and its version, with no comment", async () => {
    const calls = await bootWeek({ routes: [["POST", "/TimeEntry/Approvals/api/decisions/approve", () => ok({})]] });
    document.getElementById("taApprove").click();
    await flush();
    expect(window.showConfirm).toHaveBeenCalled();
    expect(calls.find((c) => c.method === "POST").body).toEqual({ approvalTaskId: "task-9", expectedVersion: 4, comment: null });
  });

  it("MOD-0023's own refusal reads as its sentence", async () => {
    await bootWeek({ routes: [["POST", "/TimeEntry/Approvals/api/decisions/reject", () => refused(400, "WORKFLOW_REJECT_COMMENT_REQUIRED")]] });
    window.L10n = { ErrRejectCommentRequired: "A reason is required." };
    document.getElementById("taReject").click();
    document.getElementById("taRejectReason").value = " x ";
    document.getElementById("taRejectSend").click();
    await flush();
    expect(document.getElementById("taNotice").textContent).toBe("A reason is required.");
  });

  it("without the workflow keys no decision button is drawn", async () => {
    await bootWeek({ canApprove: false, canReject: false });
    expect(document.getElementById("taDecision").children).toHaveLength(0);
  });
});

// ── Categories ─────────────────────────────────────────────────────────────────────────────────────────────────

describe("work categories — the code never changes", () => {
  const stored = { id: "c-1", code: "QUALITY", labelText: "Quality", labelResourceKey: null, description: null, countsAsWork: true, sortOrder: 5, isActive: true, version: 3 };

  beforeAll(() => {
    loadCore();
    loadScript("wwwroot/assets/js/TimeEntry/Categories/index.js");
  });

  beforeEach(() => {
    document.body.innerHTML = `
      <input id="categoryId"><input id="categoryCode"><div id="categoryCodeHint"></div><input id="categoryLabel">
      <textarea id="categoryDescription"></textarea><input id="categorySortOrder"><input type="checkbox" id="categoryCountsAsWork">`;
    window.L10n = { CodeLocked: "locked", CodeHint: "hint", CategoryLabels: { "TimeEntry.Category.TRAINING": "Training" } };
    window.TimeCategoriesList.useRows([stored]);
  });

  it("every form id the test draws is in the offcanvas", () => {
    const view = ids("Views/TimeEntry/Categories/_CreateEditOffcanvas.cshtml");
    ["categoryId", "categoryCode", "categoryCodeHint", "categoryLabel", "categoryDescription", "categorySortOrder",
      "categoryCountsAsWork", "offcanvasCreateEdit", "formWorkCategory", "btnSaveCategory"].forEach((id) => expect(view, id).toContain(id));
  });

  it("on edit the code field is locked and the update sends the STORED code, whatever the field holds", async () => {
    await window.TimeCategoriesList.loadFormFields("c-1");
    expect(document.getElementById("categoryCode").readOnly).toBe(true);
    document.getElementById("categoryCode").value = "HACKED";
    document.getElementById("categoryLabel").value = "Quality review";
    const body = window.TimeCategoriesList.bodyOf(true);
    expect(body).toMatchObject({ code: "QUALITY", expectedVersion: 3, labelText: "Quality review" });
  });

  it("a new category sends the typed code, upper-cased", () => {
    window.TimeCategoriesList.resetFormFields();
    document.getElementById("categoryCode").value = "travel_abroad";
    document.getElementById("categoryLabel").value = "Travel abroad";
    expect(window.TimeCategoriesList.bodyOf(false)).toMatchObject({ code: "TRAVEL_ABROAD", labelText: "Travel abroad" });
    expect(document.getElementById("categoryCode").readOnly).toBe(false);
  });

  it("a recommended category reads its translation until someone types their own", () => {
    expect(window.TimeCategoriesList.labelOf({ code: "TRAINING", labelText: null, labelResourceKey: "TimeEntry.Category.TRAINING" })).toBe("Training");
  });

  it("deactivating never deletes: it posts deactivate with the row's version", async () => {
    window.showConfirm = vi.fn((_t, yes) => yes());
    window.showToast = vi.fn();
    const calls = installNetwork([["POST", "/TimeEntry/Categories/api/c-1/deactivate", () => ok(stored)]]);
    window.TimeCategoriesList.toggleActive({ row: stored });
    await flush();
    expect(calls).toHaveLength(1);
    expect(calls[0].body).toEqual({ expectedVersion: 3 });
    expect(readSource("wwwroot/assets/js/TimeEntry/Categories/index.js")).not.toMatch(/method:\s*'DELETE'|'DELETE'/);
  });
});

// ── Settings ───────────────────────────────────────────────────────────────────────────────────────────────────

describe("settings — the timer switch needs its reason to go ON", () => {
  const LE_CH = "11111111-0000-0000-0000-00000000c0c0";
  const LE_TR = "22222222-0000-0000-0000-00000000f00d";

  async function bootSettings(extra = [], words = {}) {
    loadCore();
    document.body.innerHTML = `<div id="timeEntrySettings"><div id="tsNotice"></div>
      <div class="diten-field"><i class="bx bx-group diten-field-icon" aria-hidden="true"></i>
        <select id="tsPoolPosition"><option value="">none</option></select></div><button id="tsSavePool"></button>
      <p id="tsLoading"></p><div id="tsSwitches"></div></div>
      <script id="timesettings-l10n" type="application/json">${JSON.stringify(words)}</script>`;
    window.showToast = vi.fn();
    window.showConfirm = vi.fn((_t, yes) => yes());
    window.__timeSettingsNoAutoInit = true;
    const calls = installNetwork(extra.concat([
      ["GET", "/TimeEntry/api/settings/legal-entities", () => ok([{ legalEntityId: LE_TR, timerEnabled: true, changedAtUtc: "2026-09-01T10:00:00Z", reason: "KVKK basis", version: 2 }])],
      ["GET", "/TimeEntry/api/settings", () => ok({ timeAdminPoolPositionId: null, version: 1 })],
      ["GET", "/TimeEntry/Settings/lookup/positions", () => ok([{ id: "p-1", code: "HR-ADM", name: "Time admin" }])],
      ["GET", "/TimeEntry/Settings/lookup/legal-entities", () => ok([{ legalEntityId: LE_CH, code: "CH01", displayName: "Diten AG" }, { legalEntityId: LE_TR, code: "TR01", displayName: "Diten A.Ş." }])]
    ]));
    delete window.TimeEntrySettings;
    loadScript("wwwroot/assets/js/TimeEntry/Settings/index.js");
    await window.TimeEntrySettings.init();
    await flush();
    return calls;
  }

  it("lists every legal entity; one without a row is OFF", async () => {
    await bootSettings();
    const rows = window.TimeEntrySettings.rows();
    expect(rows.map((r) => [r.name, !!(r.setting && r.setting.timerEnabled)])).toEqual([["Diten AG", false], ["Diten A.Ş.", true]]);
    expect(document.querySelectorAll("#tsSwitches tbody tr.time-entry-switch-row")).toHaveLength(2);
  });

  it("switching ON without a reason is stopped on the page — nothing is sent", async () => {
    const calls = await bootSettings();
    const row = window.TimeEntrySettings.rows()[0];
    await window.TimeEntrySettings.switchOn(row, "   ");
    expect(calls.some((c) => c.method === "PUT")).toBe(false);
  });

  it("switching ON with its reason sends version 0 for an entity that has no row", async () => {
    const calls = await bootSettings([["PUT", `/TimeEntry/api/settings/legal-entities/${LE_CH}`, (body) => ok({ legalEntityId: LE_CH, timerEnabled: true, changedAtUtc: "2026-10-01T00:00:00Z", reason: body.reason, version: 1 })]]);
    await window.TimeEntrySettings.switchOn(window.TimeEntrySettings.rows()[0], "Counsel answered §22 (letter 2026-09-30)");
    const put = calls.find((c) => c.method === "PUT");
    expect(put.body).toEqual({ expectedVersion: 0, timerEnabled: true, reason: "Counsel answered §22 (letter 2026-09-30)" });
  });

  it("switching OFF asks first and sends the row's version with no reason", async () => {
    const calls = await bootSettings([["PUT", `/TimeEntry/api/settings/legal-entities/${LE_TR}`, () => ok({ legalEntityId: LE_TR, timerEnabled: false, version: 3 })]]);
    window.TimeEntrySettings.switchOff(window.TimeEntrySettings.rows()[1]);
    await flush();
    expect(window.showConfirm).toHaveBeenCalled();
    expect(calls.find((c) => c.method === "PUT").body).toEqual({ expectedVersion: 2, timerEnabled: false, reason: null });
  });

  // CT (BL-486 #2): an unreadable read is not an empty one — nothing is saved on top of a version the page never saw,
  // and a switched-on entity is never shown as OFF because its row could not be read.
  it("settings that could not be read lock the pool and the reminder — nothing is sent", async () => {
    const calls = await bootSettings([["GET", /\/TimeEntry\/api\/settings$/, () => refused(503)]]);
    expect(document.getElementById("tsPoolPosition").disabled).toBe(true);
    expect(document.getElementById("tsSavePool").disabled).toBe(true);
    expect(document.getElementById("tsNotice").textContent).toContain("SettingsUnavailable");
    await window.TimeEntrySettings.savePool();
    await window.TimeEntrySettings.saveReminder(true);
    expect(calls.some((c) => c.method === "PUT")).toBe(false);
  });

  it.each([
    ["the pool", () => window.TimeEntrySettings.savePool(), "/TimeEntry/api/settings", "ErrGeneric"],
    ["the timer switch", () => window.TimeEntrySettings.switchOn(
      window.TimeEntrySettings.rows().find((row) => row.legalEntityId === LE_CH), "basis"),
      `/TimeEntry/api/settings/legal-entities/${LE_CH}`, "ErrGeneric"]
  ])("a refused save of %s is said on the notice line and as a toast", async (_name, save, url, words) => {
    await bootSettings([["PUT", url, () => refused(500, null)]]);
    await save();
    await flush();
    expect(document.getElementById("tsNotice").textContent).toBe(words);
    expect(window.showToast).toHaveBeenCalledWith(words, "error");
  });

  const DOWN = () => refused(503, null);
  // Anchored: the harness matches a path by its start, and the switch list starts with this one.
  const SETTINGS = ["GET", /\/TimeEntry\/api\/settings$/, DOWN];
  const SWITCHES = ["GET", "/TimeEntry/api/settings/legal-entities", DOWN];
  const POSITIONS = ["GET", "/TimeEntry/Settings/lookup/positions", DOWN];
  const ENTITIES = ["GET", "/TimeEntry/Settings/lookup/legal-entities", DOWN];

  it.each([
    ["the settings", [SETTINGS], "SettingsUnavailable", "SettingsUnavailable"],
    ["the positions", [POSITIONS], "PositionsUnavailable", "PositionsUnavailable"],
    ["the company list", [ENTITIES], "LegalEntitiesUnavailable", "LegalEntitiesUnavailable"],
    ["the positions and the company list", [POSITIONS, ENTITIES], "PositionsUnavailable", "LegalEntitiesUnavailable"],
    ["everything", [SETTINGS, SWITCHES, POSITIONS, ENTITIES], "SettingsUnavailable", "SettingsUnavailable"]
  ])("when %s cannot be read there is one toast and the notice line says so", async (_name, routes, toast, line) => {
    await bootSettings(routes);
    expect(window.showToast.mock.calls).toEqual([[toast, "error"]]);
    expect(document.getElementById("tsNotice").textContent).toBe(line);
  });

  it("a page that reads everything raises no toast", async () => {
    await bootSettings();
    expect(window.showToast).not.toHaveBeenCalled();
  });

  it("switch rows that could not be read show no OFF badge and no switch button", async () => {
    await bootSettings([["GET", "/TimeEntry/api/settings/legal-entities", () => refused(503)]]);
    expect(document.querySelectorAll("#tsSwitches tr.time-entry-switch-row")).toHaveLength(0);
    expect(document.querySelectorAll("#tsSwitches button[data-switch]")).toHaveLength(0);
    expect(document.getElementById("tsSwitches").textContent).toContain("SettingsUnavailable");
  });

  it("the Swiss warning is on the page", () => {
    expect(readSource("Views/TimeEntry/Settings/Index.cshtml")).toContain('id="tsSwissWarning">@Localizer["SwissWarning"]');
  });

  // DL-11 — the company's time zone (CZ-6, and the page part of CZ-3).
  describe("each company's time zone", () => {
    const CHANGER = "99999999-0000-0000-0000-00000000cafe";
    const WORDS = { TimeZoneChangedOn: "Changed on {0}", TimeZoneTenant: "Organisation time" };
    const LIST = "/TimeEntry/api/settings/legal-entities";
    const zoneUrl = (legalEntity) => `${LIST}/${legalEntity}/time-zone`;
    // A row the time zone created: the timer switch was never used (changedAtUtc is null).
    const stored = (extra = {}) => Object.assign({
      legalEntityId: LE_TR, timerEnabled: false, changedAtUtc: null, changedByUserId: CHANGER, reason: null, version: 4,
      timeZoneId: "Europe/Istanbul", timeZoneChangedAtUtc: "2026-09-15T08:30:00Z", timeZoneChangedByUserId: CHANGER
    }, extra);
    const list = (row = stored()) => ["GET", LIST, () => ok([row])];
    // The server's version rule: a write on an older version is refused.
    const serverRow = (legalEntity, version) => {
      let current = version;
      return ["PUT", zoneUrl(legalEntity), (body) => {
        if (body.expectedVersion !== current) { return refused(409, "TIMER_SWITCH_CONCURRENCY_CONFLICT"); }
        current += 1;
        return ok(stored({
          legalEntityId: legalEntity, version: current, timeZoneId: body.timeZoneId, timeZoneChangedAtUtc: "2027-03-20T12:00:00Z"
        }));
      }];
    };
    const tr = (legalEntity) => document.querySelector(`#tsSwitches tr.time-entry-switch-row[data-legal-entity="${legalEntity}"]`);
    const zoneName = (legalEntity) => tr(legalEntity).querySelector(".time-entry-zone-name").textContent;
    const zoneDate = (legalEntity) => tr(legalEntity).querySelector(".time-entry-zone-changed");
    const openZone = (legalEntity) => tr(legalEntity).querySelector('button[data-zone="change"]').click();
    const picker = () => document.querySelector("#tsSwitches .time-entry-zone-form select");
    const choose = async (zone) => {
      picker().value = zone;
      document.getElementById("tsZoneSave").click();
      await flush();
    };
    const puts = (calls) => calls.filter((c) => c.method === "PUT");

    it("shows the stored zone with the date it last changed, else the organisation's time and no date", async () => {
      await bootSettings([list()], WORDS);
      expect(zoneName(LE_TR)).toBe("Europe/Istanbul");
      expect(zoneDate(LE_TR).textContent.startsWith("Changed on ")).toBe(true);
      expect(zoneDate(LE_TR).textContent).toContain("2026");
      expect(zoneName(LE_CH)).toBe("Organisation time");
      expect(zoneDate(LE_CH)).toBeNull();
      const heads = Array.from(document.querySelectorAll("#tsSwitches thead th")).map((th) => th.textContent);
      expect(heads).toEqual(["ColLegalEntity", "ColTimer", "ColChanged", "ColReason", "ColTimeZone", ""]);
    });

    it("a row the time zone created says 'never' for the timer switch, not a date", async () => {
      await bootSettings([list()], WORDS);
      expect(tr(LE_TR).children[2].textContent).toBe("NeverChanged");
    });

    it("who changed it is nowhere on the page: not as text, not in an attribute, before or after a save", async () => {
      await bootSettings([list(), serverRow(LE_TR, 4)], WORDS);
      const drawn = () => document.getElementById("tsSwitches").outerHTML;
      expect(drawn()).not.toContain(CHANGER);
      openZone(LE_TR);
      expect(drawn()).not.toContain(CHANGER);
      await choose("Europe/Madrid");
      expect(zoneName(LE_TR)).toBe("Europe/Madrid");
      expect(drawn()).not.toContain(CHANGER);
    });

    it("a save replaces the row from the answer, so the next one carries the new version and nothing is read again", async () => {
      const calls = await bootSettings([list(), serverRow(LE_TR, 4)], WORDS);
      openZone(LE_TR);
      expect(picker().value).toBe("Europe/Istanbul");
      expect(picker().options.length).toBeGreaterThan(300); // the browser's own list of zones
      await choose("Europe/Madrid");

      expect(puts(calls)[0].url).toBe(zoneUrl(LE_TR));
      expect(puts(calls)[0].body).toStrictEqual({ expectedVersion: 4, timeZoneId: "Europe/Madrid" });
      expect(zoneName(LE_TR)).toBe("Europe/Madrid");
      expect(zoneDate(LE_TR).textContent).toContain("2027");
      expect(picker()).toBeNull();

      openZone(LE_TR);
      await choose("Europe/London");
      expect(puts(calls)[1].body).toStrictEqual({ expectedVersion: 5, timeZoneId: "Europe/London" });
      expect(zoneName(LE_TR)).toBe("Europe/London");
      expect(document.getElementById("tsNotice").textContent).toBe("TimeZoneSaved");
      expect(calls.filter((c) => c.method === "GET" && c.url === LIST)).toHaveLength(1);
    });

    it("'use organisation time' names timeZoneId in the body, as null", async () => {
      const calls = await bootSettings([list(), serverRow(LE_TR, 4)], WORDS);
      openZone(LE_TR);
      document.getElementById("tsZoneRemove").click();
      await flush();
      expect(puts(calls)).toHaveLength(1);
      expect(puts(calls)[0].url).toBe(zoneUrl(LE_TR));
      expect(puts(calls)[0].body).toStrictEqual({ expectedVersion: 4, timeZoneId: null });
      expect(zoneName(LE_TR)).toBe("Organisation time");
    });

    it("a company with no row writes version 0; saving without a choice sends nothing", async () => {
      const calls = await bootSettings([list(), serverRow(LE_CH, 0)], WORDS);
      openZone(LE_CH);
      expect(picker().value).toBe("");
      expect(document.getElementById("tsZoneRemove")).toBeNull();
      expect(document.querySelector("#tsSwitches .time-entry-zone-form td").colSpan).toBe(6);
      await choose("");
      expect(puts(calls)).toHaveLength(0);
      expect(document.getElementById("tsZoneError").hidden).toBe(false);
      await choose("Europe/Zurich");
      expect(puts(calls)[0].body).toStrictEqual({ expectedVersion: 0, timeZoneId: "Europe/Zurich" });

      tr(LE_CH).querySelector('button[data-switch="on"]').click();
      expect(document.querySelector("#tsSwitches .time-entry-switch-form td").colSpan).toBe(6);
    });

    it.each([
      [400, "TIME_ZONE_INVALID", "ErrTimeZoneInvalid"],
      [409, "TIMER_SWITCH_CONCURRENCY_CONFLICT", "ErrTimerSwitchConcurrencyConflict"]
    ])("a %i %s is said and the row stays as it was", async (status, code, key) => {
      await bootSettings([list(), ["PUT", zoneUrl(LE_TR), () => refused(status, code)]], WORDS);
      openZone(LE_TR);
      await choose("Europe/Madrid");
      expect(document.getElementById("tsNotice").textContent).toBe(key);
      expect(zoneName(LE_TR)).toBe("Europe/Istanbul");
    });

    const formButtons = () => Array.from(document.querySelectorAll("#tsSwitches .time-entry-zone-form button"));
    const PAIRS = [["Asia/Kolkata", "Asia/Calcutta"], ["Asia/Ho_Chi_Minh", "Asia/Saigon"], ["Asia/Kathmandu", "Asia/Katmandu"],
      ["Asia/Yangon", "Asia/Rangoon"], ["Europe/Kyiv", "Europe/Kiev"]];
    const offered = () => Array.from(picker().options).slice(1);
    const values = () => offered().map((option) => option.value);
    const texts = () => offered().map((option) => option.textContent);
    const selected = () => picker().options[picker().selectedIndex].textContent;
    const saveUnchanged = async () => {
      document.getElementById("tsZoneSave").click();
      await flush();
    };

    it("offers UTC and each renamed zone once, under both names, with the newer one as its value, in order", async () => {
      await bootSettings([list()], WORDS);
      openZone(LE_TR);
      expect(values()).toContain("UTC");
      const said = (name) => name.replace(/_/g, " "); // the words; the values keep the stored name
      PAIRS.forEach(([newer, older]) => {
        expect(values(), newer).toContain(newer);
        expect(values(), older).not.toContain(older);
        expect(texts().filter((text) => text.includes(said(newer)) || text.includes(said(older))), newer)
          .toEqual([`${said(newer)} (${said(older)})`]);
      });
      expect(new Set(values()).size).toBe(values().length);
      expect(texts()).toEqual(texts().slice().sort());
    });

    it("without the browser's list the picker still offers UTC, the renamed zones and the stored one", async () => {
      const own = Intl.supportedValuesOf;
      Intl.supportedValuesOf = undefined;
      try {
        await bootSettings([list()], WORDS);
        openZone(LE_TR);
        expect(values().slice().sort()).toEqual(["UTC", "Europe/Istanbul"].concat(PAIRS.map((pair) => pair[0])).sort());
        expect(picker().value).toBe("Europe/Istanbul");
      } finally {
        Intl.supportedValuesOf = own;
      }
    });

    it("a stored older name stays selected under both names and is sent back as it is", async () => {
      const calls = await bootSettings([list(stored({ timeZoneId: "Europe/Kiev" })), serverRow(LE_TR, 4)], WORDS);
      openZone(LE_TR);
      expect(picker().value).toBe("Europe/Kiev");
      expect(selected()).toBe("Europe/Kyiv (Europe/Kiev)");
      expect(values()).not.toContain("Europe/Kyiv");
      await saveUnchanged();
      expect(puts(calls)[0].body).toStrictEqual({ expectedVersion: 4, timeZoneId: "Europe/Kiev" });
    });

    it("a stored name the list does not have is shown, selected and sent back as it is", async () => {
      const calls = await bootSettings([list(stored({ timeZoneId: "US/Pacific" })), serverRow(LE_TR, 4)], WORDS);
      openZone(LE_TR);
      expect(picker().value).toBe("US/Pacific");
      expect(selected()).toBe("US/Pacific");
      await saveUnchanged();
      expect(puts(calls)[0].body).toStrictEqual({ expectedVersion: 4, timeZoneId: "US/Pacific" });
    });

    it("the form's buttons are off while a save is on its way, and on again when it is refused", async () => {
      let answer;
      const waiting = new Promise((resolve) => { answer = resolve; });
      const calls = await bootSettings([list(), ["PUT", zoneUrl(LE_TR), () => waiting]], WORDS);
      openZone(LE_TR);
      await choose("Europe/Madrid");
      expect(formButtons().map((button) => button.disabled)).toEqual([true, true, true]);
      document.getElementById("tsZoneSave").click();
      expect(puts(calls)).toHaveLength(1);
      openZone(LE_TR); // drawn again while the answer is still out
      expect(formButtons().map((button) => button.disabled)).toEqual([true, true, true]);

      answer(refused(409, "TIMER_SWITCH_CONCURRENCY_CONFLICT"));
      await flush();
      expect(formButtons().map((button) => button.disabled)).toEqual([false, false, false]);
    });

    it("focus goes to the picker when the form opens, and back to that row's Change button when it closes or saves", async () => {
      await bootSettings([list(), serverRow(LE_TR, 4)], WORDS);
      const change = () => tr(LE_TR).querySelector('button[data-zone="change"]');
      openZone(LE_TR);
      expect(document.activeElement).toBe(picker());
      formButtons().find((button) => button.textContent === "Cancel").click();
      expect(document.activeElement).toBe(change());
      openZone(LE_TR);
      await choose("Europe/Madrid");
      expect(document.activeElement).toBe(change());
    });

    // Company A's save is still out while the form of company B is open.
    const openSecondWhileFirstIsSaved = async () => {
      let answer;
      const waiting = new Promise((resolve) => { answer = resolve; });
      const calls = await bootSettings([list(), ["PUT", zoneUrl(LE_CH), () => waiting], serverRow(LE_TR, 4)], WORDS);
      openZone(LE_CH);
      await choose("Europe/Zurich");
      openZone(LE_TR);
      const arrive = async () => {
        answer(ok(stored({ legalEntityId: LE_CH, version: 1, timeZoneId: "Europe/Zurich" })));
        await flush();
      };
      return { calls, arrive };
    };

    it("an answer that draws the table again keeps the zone being chosen in the open form, and the keyboard in it", async () => {
      const { calls, arrive } = await openSecondWhileFirstIsSaved();
      picker().value = "Europe/Madrid";
      picker().focus();
      await arrive();
      expect(zoneName(LE_CH)).toBe("Europe/Zurich");
      expect(picker().value).toBe("Europe/Madrid");
      expect(document.activeElement).toBe(picker());
      await saveUnchanged();
      expect(puts(calls)[1].body).toStrictEqual({ expectedVersion: 4, timeZoneId: "Europe/Madrid" });
    });

    it("a redraw closes an open search list and gives the keyboard back to the form", async () => {
      const asked = [];
      window.jQuery = Object.assign(vi.fn((node) => ({ select2: (what) => asked.push([node, what]) })), { fn: { select2: () => {} } });
      try {
        const { arrive } = await openSecondWhileFirstIsSaved();
        const before = picker();
        before.insertAdjacentHTML("afterend", '<span class="select2-container select2-container--open"></span>');
        before.blur();
        await arrive();
        expect(asked.filter(([node, what]) => node === before && what === "close")).toHaveLength(1);
        expect(document.activeElement).toBe(picker());
      } finally {
        delete window.jQuery;
      }
    });

    it("an answer that breaks off half way turns the buttons back on and says the general error", async () => {
      const broken = { status: 200, body: { toJSON() { throw new TypeError("the connection broke off"); } } };
      await bootSettings([list(), ["PUT", zoneUrl(LE_TR), () => broken]], WORDS);
      openZone(LE_TR);
      await choose("Europe/Madrid");
      expect(formButtons().map((button) => button.disabled)).toEqual([false, false, false]);
      expect(document.getElementById("tsNotice").textContent).toBe("ErrGeneric");
      expect(window.showToast).toHaveBeenCalledWith("ErrGeneric", "error");
      expect(zoneName(LE_TR)).toBe("Europe/Istanbul");
    });

    it("a refused zone save is said on the notice line, as a toast and on the form's own alert line", async () => {
      await bootSettings([list(), ["PUT", zoneUrl(LE_TR), () => refused(409, "TIMER_SWITCH_CONCURRENCY_CONFLICT")]], WORDS);
      openZone(LE_TR);
      const line = document.getElementById("tsZoneError");
      expect(line.getAttribute("role")).toBe("alert");
      expect(line.hidden).toBe(true);
      await choose("Europe/Madrid");
      expect(window.showToast).toHaveBeenCalledWith("ErrTimerSwitchConcurrencyConflict", "error");
      expect(document.getElementById("tsNotice").textContent).toBe("ErrTimerSwitchConcurrencyConflict");
      expect(line.textContent).toBe("ErrTimerSwitchConcurrencyConflict");
      expect(line.hidden).toBe(false);
    });

    // A stand-in for select2: it draws the box select2 draws, after the control, and remembers what it was asked.
    function fakeSelect2() {
      const asked = [];
      const draw = (node, what) => {
        asked.push([node, what]);
        if (typeof what === "string") { return; }
        const next = node.nextElementSibling;
        if (next && next.classList.contains("select2-container")) { next.remove(); }
        node.insertAdjacentHTML("afterend", `<span class="select2-container"><span class="select2-selection"
          aria-labelledby="select2-${node.id}-container"></span></span>`);
      };
      window.jQuery = Object.assign(vi.fn((node) => ({ select2: (what) => draw(node, what) })), { fn: { select2: draw } });
      return {
        options: (node) => asked.filter(([asker, what]) => asker === node && typeof what !== "string").pop()[1],
        opened: (node) => asked.filter(([asker, what]) => asker === node && what === "open").length
      };
    }

    it("both pickers say 'nothing found' with the shared words", async () => {
      const select2 = fakeSelect2();
      try {
        await bootSettings([list()], Object.assign({ DtZeroRecords: "Kayıt bulunamadı" }, WORDS));
        openZone(LE_TR);
        [document.getElementById("tsPoolPosition"), picker()].forEach((node) => {
          expect(select2.options(node).language.noResults(), node.id).toBe("Kayıt bulunamadı");
        });
        expect(readSource("Views/TimeEntry/Settings/_IndexL10n.cshtml"))
          .toContain('["DtZeroRecords"] = SharedLocalizer["DtZeroRecords"].Value');
      } finally {
        delete window.jQuery;
      }
    });

    it("a choice reads without underscores, keeps its IANA value and is found either way", async () => {
      const select2 = fakeSelect2();
      try {
        await bootSettings([list()], WORDS);
        openZone(LE_TR);
        const texts = new Map(Array.from(picker().options, (option) => [option.value, option.textContent]));
        expect(texts.get("America/New_York")).toBe("America/New York");
        expect(texts.get("Asia/Ho_Chi_Minh")).toBe("Asia/Ho Chi Minh (Asia/Saigon)");
        const match = select2.options(picker()).matcher;
        const found = (term, text) => Boolean(match({ term }, { text }));
        expect(["new york", "New_York", "NEW_Y", " ", ""].map((term) => found(term, "America/New York")))
          .toEqual([true, true, true, true, true]);
        expect(["istanbul", "Istanbul", "\u0130stanbul", "\u0131stanbul", "\u0130STANBUL"]
          .map((term) => found(term, "Europe/Istanbul"))).toEqual([true, true, true, true, true]);
        expect(found("Madrid", "America/New York")).toBe(false);
        expect(picker().querySelector('option[value="America/New_York"]')).not.toBeNull();
      } finally {
        delete window.jQuery;
      }
    });

    it("each Change button and each picker is named for what it changes", async () => {
      fakeSelect2();
      try {
        await bootSettings([list()], Object.assign({ TimeZoneChange: "Change", ColTimeZone: "Time zone" }, WORDS));
        expect(tr(LE_TR).querySelector('button[data-zone="change"]').getAttribute("aria-label"))
          .toBe("Change, Time zone, Diten A.Ş.");
        expect(tr(LE_CH).querySelector('button[data-zone="change"]').getAttribute("aria-label"))
          .toBe("Change, Time zone, Diten AG");
        openZone(LE_TR);
        const id = picker().id;
        expect(document.getElementById(`${id}Label`).getAttribute("for")).toBe(id);
        expect(picker().nextElementSibling.querySelector(".select2-selection").getAttribute("aria-labelledby"))
          .toBe(`${id}Label select2-${id}-container`);
        expect(document.getElementById("tsPoolPosition").nextElementSibling.querySelector(".select2-selection")
          .getAttribute("aria-labelledby")).toBe("tsPoolPositionLabel select2-tsPoolPosition-container");
        const view = readSource("Views/TimeEntry/Settings/Index.cshtml");
        expect(view).toMatch(/<label for="tsPoolPosition" class="form-label" id="tsPoolPositionLabel">/);
      } finally {
        delete window.jQuery;
      }
    });

    it("both pickers sit in the shared field with an icon that opens them", async () => {
      const select2 = fakeSelect2();
      try {
        await bootSettings([list()], WORDS);
        openZone(LE_TR);
        const icon = picker().previousElementSibling;
        expect(picker().parentElement.className).toBe("diten-field");
        expect(icon.className).toBe("bx bx-time-five diten-field-icon");
        expect(icon.getAttribute("aria-hidden")).toBe("true");
        icon.click();
        expect(select2.opened(picker())).toBe(1);
        const pool = document.getElementById("tsPoolPosition");
        pool.previousElementSibling.click();
        expect(select2.opened(pool)).toBe(1);
        expect(readSource("Views/TimeEntry/Settings/Index.cshtml")).toMatch(
          /<div class="diten-field">\s*<i class="bx bx-group diten-field-icon" aria-hidden="true"><\/i>\s*<select id="tsPoolPosition"/);
      } finally {
        delete window.jQuery;
      }
    });

    it("the picker is made searchable", async () => {
      const searchable = vi.fn();
      window.jQuery = Object.assign(vi.fn((node) => ({ select2: (options) => searchable(node, options) })), { fn: { select2: searchable } });
      try {
        await bootSettings([list()], WORDS);
        openZone(LE_TR);
        expect(searchable).toHaveBeenCalledWith(picker(), expect.objectContaining({ width: "100%" }));
      } finally {
        delete window.jQuery;
      }
    });
  });
});

describe("settings — the time zone words are in all seven languages", () => {
  const LANGUAGES = ["en", "tr", "fr", "es", "zh", "ar", "ru"];
  const KEYS = ["ColTimeZone", "TimeZoneChange", "TimeZoneTenant", "TimeZonePick", "TimeZoneRemove", "TimeZoneSave",
    "TimeZoneSaved", "TimeZoneChangedOn"];
  const value = (language, key) => {
    const xml = readSource(`Resources/Views/TimeEntry/Settings/SettingsIndex.${language}.resx`);
    const match = new RegExp(`<data name="${key}"[^>]*>\\s*<value>([\\s\\S]*?)</value>`).exec(xml);
    return match ? match[1].trim() : "";
  };
  const placeholders = (text) => (text.match(/\{\d+\}/g) || []).sort().join();

  it.each(KEYS)("%s is filled, translated, bridged to the page and keeps its placeholders", (key) => {
    const english = value("en", key);
    expect(english, "en").not.toBe("");
    LANGUAGES.slice(1).forEach((language) => {
      const text = value(language, key);
      expect(text, language).not.toBe("");
      expect(text, language).not.toBe(english);
      expect(placeholders(text), language).toBe(placeholders(english));
    });
    expect(readSource("Views/TimeEntry/Settings/_IndexL10n.cshtml")).toContain(`["${key}"] = Localizer["${key}"].Value`);
  });
});

// ── My Timesheet — CT live findings ────────────────────────────────────────────────────────────────────────────

describe("My Timesheet — T2a live findings E1–E4", () => {
  const WEEK = /\/TimeEntry\/api\/weeks\/2026-W41$/;
  const base = (payload) => [
    ["GET", WEEK, () => ok(payload)],
    ["GET", "/TimeEntry/api/categories", () => ok([])],
    ["GET", "/TimeEntry/api/timer", () => ok({ timerEnabled: false, running: null, closedAtMidnightYesterday: [] })]
  ];

  it("E1 — a day the calendar cannot resolve shows the calendar screens' own notice", async () => {
    const payload = weekPayload();
    payload.days[2].calendarUnresolved = true;
    installNetwork(base(payload));
    await bootPage({ week: "2026-W41" });
    const note = document.getElementById("teCalendarUnresolved");
    expect(note).not.toBeNull();
    expect(note.classList.contains("dc-unresolved-note")).toBe(true);
    expect(note.textContent).toBe("CalendarUnresolved");
  });

  it("E1 — a resolved week shows no notice", async () => {
    installNetwork(base(weekPayload()));
    await bootPage({ week: "2026-W41" });
    expect(document.getElementById("teCalendarUnresolved")).toBeNull();
  });

  it("E2 — an empty week cannot be submitted; one with time can", async () => {
    installNetwork(base(weekPayload()));
    await bootPage({ week: "2026-W41" });
    expect(document.getElementById("teSubmit").disabled).toBe(true);

    installNetwork(base(weekPayload({ entries: [entry("2026-10-05", 60, { taskItemId: TASK_A, taskTitle: "A" })] })));
    await bootPage({ week: "2026-W41" });
    expect(document.getElementById("teSubmit").disabled).toBe(false);
  });

  it("E3 — below 992 px the notices panel goes under the table", () => {
    const css = readSource("wwwroot/assets/css/backbone-custom.css");
    expect(css).toMatch(/\.time-entry-layout > \.time-entry-side \{ order: 2; \}/);
    expect(css).toMatch(/@media \(min-width: 992px\) \{\s*\.time-entry-layout \{ grid-template-columns: minmax\(0, 1fr\) 18rem; \}/);
    expect(css).not.toMatch(/@media \(min-width: 1200px\) \{\s*\.time-entry-layout/);
  });

  it("E4 — the correction panel lists the person's own timer runs behind the captured row", async () => {
    installNetwork(base(weekPayload({
      entries: [entry("2026-10-05", 120, { taskItemId: TASK_A, source: "Timer", taskTitle: "A" })],
      timerSegments: [
        { segmentId: "s1", localDate: "2026-10-05", taskItemId: TASK_A, categoryCode: null, startedAtUtc: "2026-10-05T06:00:00Z", stoppedAtUtc: "2026-10-05T07:00:00Z", durationSeconds: 3600, outsideWorkingMinutes: 0, startSource: "TaskStarted", stopReason: "TimerControl" },
        { segmentId: "s2", localDate: "2026-10-05", taskItemId: TASK_A, categoryCode: null, startedAtUtc: "2026-10-05T20:00:00Z", stoppedAtUtc: "2026-10-05T21:00:00Z", durationSeconds: 3600, outsideWorkingMinutes: 60, startSource: "TimerControl", stopReason: "LocalMidnight" },
        { segmentId: "s3", localDate: "2026-10-06", taskItemId: TASK_A, categoryCode: null, startedAtUtc: "2026-10-06T06:00:00Z", stoppedAtUtc: "2026-10-06T07:00:00Z", durationSeconds: 3600, outsideWorkingMinutes: 0, startSource: "TimerControl", stopReason: "TimerControl" }
      ]
    })));
    await bootPage({ week: "2026-W41" });
    document.querySelector('#teGrid button.time-entry-cell-captured[data-date="2026-10-05"]').click();
    const items = Array.from(document.querySelectorAll("#teSegments li"));
    expect(items).toHaveLength(2);                              // only that day's runs of that task
    expect(items[1].textContent).toContain("SegmentCutAtMidnight");
  });
});

// ── Cross-cutting: no inline style, logical sides ──────────────────────────────────────────────────────────────

describe("no inline style and right-to-left safe CSS", () => {
  const files = [
    "wwwroot/assets/js/TimeEntry/Approvals/index.js", "wwwroot/assets/js/TimeEntry/Approvals/details.js",
    "wwwroot/assets/js/TimeEntry/Categories/index.js", "wwwroot/assets/js/TimeEntry/Settings/index.js",
    "Views/TimeEntry/Approvals/Index.cshtml", "Views/TimeEntry/Approvals/Details.cshtml", "Views/TimeEntry/Categories/Index.cshtml",
    "Views/TimeEntry/Categories/_CreateEditOffcanvas.cshtml", "Views/TimeEntry/Settings/Index.cshtml"
  ];

  it.each(files)("%s writes no style", (file) => {
    expect(readSource(file)).not.toMatch(/\.style\.|\sstyle=|setAttribute\(\s*['"]style/);
  });

  it("the T2b CSS uses logical sides only", () => {
    const css = readSource("wwwroot/assets/css/backbone-custom.css");
    const block = css.slice(css.indexOf("MOD-0280-FU01 T2b — Task Center time card"));
    expect(block.length).toBeGreaterThan(200);
    expect(block).not.toMatch(/(margin|padding)-(left|right)\s*:|(^|[^-])(left|right)\s*:\s*\d|text-align:\s*(left|right)/m);
    expect(block).toContain('[dir="rtl"] .wcn-timer-undo');
  });
});
