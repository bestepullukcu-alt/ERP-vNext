const fs = require("fs");
const path = require("path");
const { loadScript } = require("./load-script");

/* MOD-0251 DL-2 — the profile and the request summary with their real markup and scripts; only fetch is fake. */
const webRoot = path.resolve(__dirname, "..");
const read = (...p) => fs.readFileSync(path.join(webRoot, ...p), "utf8");
const razor = (name) => read("Views", "HCM", "Employees", name)
  .replace(/@\*[\s\S]*?\*@/g, "")
  .replace(/^@(using|inject|model)[^\n]*\n/gm, "")
  .replace(/@(?:Shared)?Localizer\["(\w+)"\]/g, "$1");
const until = async (predicate, ms = 5000) => {
  const end = Date.now() + ms;
  while (Date.now() < end) { if (predicate()) return; await new Promise((r) => setTimeout(r, 5)); }
  throw new Error("timed out");
};

const words = {};
for (const key of [...read("Views", "HCM", "Employees", "_DetailL10n.cshtml").matchAll(/^\s+(\w+) = /gm)].map((m) => m[1])) words[key] = `L:${key}`;

const named = (value) => ({ state: "ok", name: value });
const profile = {
  employeeNumber: "E-1", fullName: "<b>Yapay</b> Bir", firstName: "Yapay", middleName: null, lastName: "Bir", status: "Active",
  startDate: "2026-03-01", workerType: "permanent", legalEntity: named("Deneme A.Ş."), organizationUnit: named("Üretim"),
  position: { state: "forbidden" }, manager: { state: "none" }, workEmail: null, contractType: "fixed-term",
  contractEndDate: "2027-01-31", workMode: "part-time", probationEndDate: null, firstHireDate: "2020-02-29",
  sensitiveHidden: false, sensitive: { dateOfBirth: "1990-12-05", personalEmail: null, mobilePhone: "+90 555 000 00 00" }
};
const summary = {
  fullName: "Yapay İstek", requestStatus: "PendingApproval", owner: named("Taslak Sahibi"), legalEntity: named("Deneme A.Ş."),
  organizationUnit: named("Üretim"), position: named("Uzman"), manager: { state: "unavailable" }, startDate: null,
  workerType: "something-new", contractType: "indefinite", contractEndDate: null, workMode: "full-time", workEmail: "is@example.test",
  submittedAtUtc: "2026-05-01T10:30:00+00:00", eTag: "\"etag-7\"", sensitiveHidden: true
};
const historyPage = {
  total: 1,
  items: [{
    occurredAtUtc: "2026-05-01T10:30:00+00:00", event: "hcm.employee-draft.updated", actor: named("<i>Kişi</i>"), reason: null,
    changes: [
      { field: "DateOfBirth", hidden: true, reference: false },
      { field: "PositionId", hidden: false, reference: true },
      { field: "WorkMode", hidden: false, reference: false, oldValue: "full-time", newValue: "part-time" },
      { field: "PlannedStartDate", hidden: false, reference: false, newValue: "2026-06-01" }
    ]
  }]
};
const ok = (data) => ({ status: 200, body: { data, errors: [] } });
const failed = (status, errors, data = null) => ({ status, body: { data, errors, message: "HCM draft dependency unavailable." } });

let listeners = [];
const mount = async (screen, answers) => {
  listeners.forEach(([type, fn]) => document.removeEventListener(type, fn));
  listeners = [];
  const add = document.addEventListener.bind(document);
  document.addEventListener = (type, fn, opts) => { listeners.push([type, fn]); return add(type, fn, opts); };
  document.documentElement.setAttribute("lang", "tr");
  const history = razor("_DetailHistory.cshtml");
  if (screen === "details") {
    document.body.innerHTML = '<div id="hcm-employee-detail-page" data-employee-id="e-1"><div id="hcm-detail-error" class="d-none"></div>'
      + '<div id="hcm-detail-loading"></div><div id="hcm-detail-content" class="d-none">' + razor("_DetailHeader.cshtml")
      + razor("_DetailLegalProfile.cshtml") + razor("_DetailEmploymentRecords.cshtml") + razor("_DetailContact.cshtml")
      + `<section id="hcm-tab-history">${history}</section></div></div>`;
  } else {
    // The summary's own markup, without its Razor head and gate.
    const source = read("Views", "HCM", "Employees", "Request.cshtml");
    const body = source.slice(source.indexOf('<div id="hcm-employee-request-page"'), source.indexOf("@section Scripts"))
      .replace(/@\*[\s\S]*?\*@/g, "")
      .replace(/@if \(canViewHistory\)\s*\{([\s\S]*?<\/section>)\s*\}/, "$1")
      .replace(/<partial name="~\/Views\/HCM\/Employees\/_DetailHistory\.cshtml" \/>/, history)
      .replace("@draftSessionId", "d-1")
      .replace(/@Localizer\["(\w+)"\]/g, "$1");
    document.body.innerHTML = body;
  }
  window.L10n = words;
  const asked = [];
  window.fetch = global.fetch = async (url) => {
    asked.push(String(url));
    const answer = answers(String(url));
    return { ok: answer.status === 200, status: answer.status, text: async () => JSON.stringify(answer.body) };
  };
  loadScript("wwwroot/assets/js/HCM/Employees/employee-ui.js");
  loadScript(`wwwroot/assets/js/HCM/Employees/${screen}.js`);
  await (screen === "details" ? window.HcmEmployeeDetail : window.HcmEmployeeRequest).load();
  return asked;
};

const field = (name) => document.querySelector(`[data-field="${name}"]`).textContent;
const visible = (id) => !document.getElementById(id).classList.contains("d-none");

afterEach(() => {
  delete window.HcmEmployeeUi;
  delete window.HcmEmployeeDetail;
  delete window.HcmEmployeeRequest;
  delete window.L10n;
  delete global.fetch;
  document.body.innerHTML = "";
});

describe("HCM employee profile", () => {
  const answers = (url) => (url.includes("/history") ? ok(historyPage) : ok(profile));

  it("draws every field of the profile as text", async () => {
    const asked = await mount("details", answers);
    await until(() => document.querySelectorAll("[data-history-list] li").length === 1);

    expect(asked[0]).toBe("/HCM/Employees/api/e-1");
    expect(asked[1]).toBe("/HCM/Employees/api/e-1/history?start=0&length=20");
    expect(visible("hcm-detail-content")).toBe(true);
    expect(field("fullName")).toBe("<b>Yapay</b> Bir");
    expect(document.querySelector('[data-field="fullName"] b')).toBeNull();
    expect(field("status")).toBe("L:StatusActive");
    expect(field("startDate")).toBe("01.03.2026");
    expect(field("firstHireDate")).toBe("29.02.2020");
    expect(field("workerType")).toBe("L:WorkerPermanent");
    expect(field("contractType")).toBe("L:ContractFixedTerm");
    expect(field("workMode")).toBe("L:WorkPartTime");
    expect(field("middleName")).toBe("L:NotEntered");
    expect(field("position")).toBe("L:NameForbidden (platform.positions.read)");
    expect(field("manager")).toBe("L:NoManager");
    expect(field("dateOfBirth")).toBe("05.12.1990");
    expect(field("personalEmail")).toBe("L:NotEntered");
    expect(field("mobilePhone")).toBe("+90 555 000 00 00");
  });

  it("says hidden, not empty, when the reader may not see the sensitive values", async () => {
    const { sensitive, ...rest } = profile;
    await mount("details", (url) => (url.includes("/history") ? ok({ items: [], total: 0 }) : ok({ ...rest, sensitiveHidden: true })));

    for (const name of ["dateOfBirth", "personalEmail", "mobilePhone"]) expect(field(name)).toBe("L:HiddenByPermission");
  });

  it("writes the history without hidden or technical values", async () => {
    await mount("details", answers);
    await until(() => document.querySelectorAll("[data-history-list] li").length === 1);

    const text = document.querySelector("[data-history-list]").textContent;
    expect(text).toContain("L:EventUpdated");
    expect(text).toContain("<i>Kişi</i>");
    expect(text).toContain("L:DateOfBirth: L:ValueHidden");
    expect(text).toContain("L:Position: L:ValueChanged");
    expect(text).toContain("L:WorkMode: L:WorkFullTime → L:WorkPartTime");
    expect(text).toContain("L:StartDate: — → 01.06.2026");
    expect(document.querySelector("[data-history-list] i")).toBeNull();
  });

  it.each([
    [404, ["Employee not found."], "L:ErrorNotFound"],
    [500, ["HCM_PROTECTED_FIELD_UNREADABLE"], "L:ErrorProtectedUnreadable"],
    [401, undefined, "L:ErrorUnauthorized"],
    [403, undefined, "L:ErrorForbidden"],
    [503, undefined, "L:ErrorUnavailable"],
    [400, ["Employee id is required."], "L:ErrorBadRequest"]
  ])("shows its own sentence for %i %j and none of the server's", async (status, errors, sentence) => {
    await mount("details", () => failed(status, errors));

    expect(document.getElementById("hcm-detail-error").textContent).toBe(sentence);
    expect(visible("hcm-detail-content")).toBe(false);
    expect(document.body.textContent).not.toMatch(/dependency unavailable|not found\.|is required|HCM_/);
  });

  it("keeps the profile when only the history fails", async () => {
    await mount("details", (url) => (url.includes("/history") ? failed(500, ["HCM_PROTECTED_FIELD_UNREADABLE"]) : ok(profile)));
    await until(() => document.querySelector("[data-history-error]").textContent !== "");

    expect(document.querySelector("[data-history-error]").textContent).toBe("L:ErrorProtectedUnreadable");
    expect(visible("hcm-detail-content")).toBe(true);
  });

  it("leaves a code it does not know blank and says not entered for none", async () => {
    await mount("details", (url) => (url.includes("/history") ? ok({ items: [], total: 0 }) : ok({ ...profile, workerType: "old-word", contractType: null, workMode: "" })));

    expect(field("workerType")).toBe("");
    expect(field("contractType")).toBe("L:NotEntered");
    expect(field("workMode")).toBe("L:NotEntered");
  });

  it("ties every tab to its section", () => {
    const view = read("Views", "HCM", "Employees", "Details.cshtml");
    for (const tab of ["general", "employment", "contact", "history"]) {
      expect(view).toContain(`id="hcm-tab-${tab}-button" data-bs-target="#hcm-tab-${tab}" aria-controls="hcm-tab-${tab}"`);
      expect(view).toMatch(new RegExp(`id="hcm-tab-${tab}" role="tabpanel" aria-labelledby="hcm-tab-${tab}-button"`));
    }
  });

  it.each([
    [401, "L:ErrorUnauthorized"], [403, "L:ErrorForbidden"], [404, "L:ErrorNotFound"], [503, "L:ErrorUnavailable"]
  ])("writes its own sentence when only the history answers %i", async (status, sentence) => {
    await mount("details", (url) => (url.includes("/history") ? failed(status, ["Server sentence."]) : ok(profile)));
    await until(() => document.querySelector("[data-history-error]").textContent !== "");

    expect(document.querySelector("[data-history-error]").textContent).toBe(sentence);
    expect(document.body.textContent).not.toContain("Server sentence.");
  });

  it("holds four sections in the page itself and no technical value anywhere", () => {
    const view = read("Views", "HCM", "Employees", "Details.cshtml");
    expect(view.match(/<section /g)).toHaveLength(4);
    expect(view).toMatch(/@if \(canViewSensitive\)[\s\S]*?hcm-tab-contact/);
    expect(view).toMatch(/@if \(canViewHistory\)[\s\S]*?hcm-tab-history/);
    for (const file of ["_DetailHeader.cshtml", "_DetailLegalProfile.cshtml", "_DetailEmploymentRecords.cshtml", "_DetailContact.cshtml"]) {
      expect(read("Views", "HCM", "Employees", file)).not.toMatch(/personId|version|etag|sensitivityLevel|<section/i);
    }
    expect(read("wwwroot", "assets", "js", "HCM", "Employees", "details.js")).not.toMatch(/personId|version|etag/i);
  });
});

describe("HCM request summary", () => {
  it("draws the request without its version tag", async () => {
    const asked = await mount("request", (url) => (url.includes("/history") ? ok(historyPage) : ok(summary)));
    await until(() => document.querySelectorAll("[data-history-list] li").length === 1);

    expect(asked[0]).toBe("/HCM/Employees/requests/api/d-1/summary");
    expect(asked[1]).toBe("/HCM/Employees/requests/api/d-1/history?start=0&length=20");
    expect(field("requestStatus")).toBe("L:StatusPendingApproval");
    expect(field("owner")).toBe("Taslak Sahibi");
    expect(field("manager")).toBe("L:NameUnavailable");
    expect(field("startDate")).toBe("L:NotEntered");
    // An old word this screen does not know is blank; it is not "not entered", and it is not shown as it is stored.
    expect(field("workerType")).toBe("");
    for (const name of ["dateOfBirth", "personalEmail", "mobilePhone"]) expect(field(name)).toBe("L:HiddenByPermission");
    expect(document.body.innerHTML).not.toContain("etag-7");
    for (const absent of ["probationEndDate", "firstHireDate"]) expect(document.querySelector(`[data-field="${absent}"]`)).toBeNull();
  });

  it("names a draft that has no name yet and says when there is no manager", async () => {
    await mount("request", (url) => (url.includes("/history") ? ok({ items: [], total: 0 }) : ok({ ...summary, fullName: "", manager: { state: "none" } })));

    expect(field("fullName")).toBe("L:UnnamedDraft");
    expect(field("manager")).toBe("L:NoManager");
  });

  it.each([
    [401, "L:ErrorUnauthorized"], [403, "L:ErrorForbidden"], [404, "L:ErrorNotFound"], [503, "L:ErrorUnavailable"]
  ])("shows its own sentence when the summary answers %i", async (status, sentence) => {
    await mount("request", () => failed(status, ["Server sentence."]));

    expect(document.getElementById("hcm-request-error").textContent).toBe(sentence);
    expect(document.body.textContent).not.toContain("Server sentence.");
  });

  it.each([
    [401, "L:ErrorUnauthorized"], [403, "L:ErrorForbidden"], [404, "L:ErrorNotFound"], [503, "L:ErrorUnavailable"]
  ])("writes its own sentence when the request's history answers %i", async (status, sentence) => {
    await mount("request", (url) => (url.includes("/history") ? failed(status, ["Server sentence."]) : ok(summary)));
    await until(() => document.querySelector("[data-history-error]").textContent !== "");

    expect(document.querySelector("[data-history-error]").textContent).toBe(sentence);
    expect(document.body.textContent).not.toContain("Server sentence.");
  });

  it("shows the message of a record that cannot be read", async () => {
    await mount("request", () => failed(500, ["HCM_PROTECTED_FIELD_UNREADABLE"], { eTag: "\"etag-7\"", requestStatus: "Draft" }));

    expect(document.getElementById("hcm-request-error").textContent).toBe("L:ErrorProtectedUnreadable");
    expect(visible("hcm-request-content")).toBe(false);
    expect(document.body.innerHTML).not.toContain("etag-7");
  });
});
