const fs = require("fs");
const path = require("path");
const { loadScript } = require("./load-script");

/* MOD-0251 DL-2 and DL-10 — the profile and the request summary as the application draws them, run by their real scripts;
   only fetch is fake. */
const webRoot = path.resolve(__dirname, "..");
const read = (...p) => fs.readFileSync(path.join(webRoot, ...p), "utf8");
// The pages as the application draws them (kept in step by EmployeeReadMarkupTests); every text there is its key.
const drawn = (name) => fs.readFileSync(path.join(webRoot, "..", "Diten.Web.Tests", "HCM", "Fixtures", `${name}.html`), "utf8")
  .replace(/<partial [^>]*\/>/g, "");
const until = async (predicate, ms = 5000) => {
  // A clock that only goes forward, and one more look at the end: the wall clock can jump.
  const end = performance.now() + ms;
  while (performance.now() < end) { if (predicate()) return; await new Promise((r) => setTimeout(r, 5)); }
  if (predicate()) return;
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
const mount = async (screen, answers, { canCancel = false, pending = false, canViewSensitive = true } = {}) => {
  listeners.forEach(([type, fn]) => document.removeEventListener(type, fn));
  listeners = [];
  const add = document.addEventListener.bind(document);
  document.addEventListener = (type, fn, opts) => { listeners.push([type, fn]); return add(type, fn, opts); };
  document.documentElement.setAttribute("lang", "tr");
  if (screen === "details") {
    document.body.innerHTML = drawn(pending ? "employee-profile-open" : "employee-profile-closed")
      .replace(/data-employee-id="[^"]*"/, 'data-employee-id="e-1"');
    if (!canViewSensitive) document.getElementById("hcm-detail-personalEmail").closest(".card").remove();
  } else {
    document.body.innerHTML = drawn("employee-request").replace(/data-draft-id="[^"]*"/, 'data-draft-id="d-1"');
    if (!canCancel) document.getElementById("hcm-request-actions").remove();
  }
  window.L10n = words;
  window.showToast = vi.fn();
  const asked = [];
  window.fetch = global.fetch = async (url, init = {}) => {
    asked.push(String(url));
    const answer = answers(String(url), init);
    return { ok: answer.status === 200, status: answer.status, redirected: !!answer.redirected, url: answer.url || "", text: async () => answer.text ?? JSON.stringify(answer.body) };
  };
  loadScript("wwwroot/assets/js/diten-tabs.js");
  // The page was loaded before this test started, so the tab card is bound here.
  window.DitenTabs.init();
  loadScript("wwwroot/assets/js/HCM/Employees/employee-ui.js");
  loadScript(`wwwroot/assets/js/HCM/Employees/${screen}.js`);
  await (screen === "details" ? window.HcmEmployeeDetail : window.HcmEmployeeRequest).load();
  return asked;
};

// A value of the page: the head names it by data-field, a card by the id of its field.
const element = (name) => document.querySelector(`[data-field="${name}"]`)
  || document.getElementById(`hcm-detail-${name}`) || document.getElementById(`hcm-request-${name}`);
const field = (name) => element(name).textContent;
const people = () => [...document.querySelectorAll("[data-people] li")].map((li) => li.textContent);
const note = () => document.querySelector("[data-people-note]").textContent;
/* Every element that says just this word, by its id (none for one that has no id). */
const statusPlaces = (word) => [...document.querySelectorAll("span")].filter((node) => node.textContent === word).map((node) => node.id);
const rows = () => [...document.querySelectorAll("[data-history-list] li")];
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
    expect(field("startDate")).toBe("01.03.2026");
    expect(field("firstHireDate")).toBe("29.02.2020");
    expect(field("workerType")).toBe("L:WorkerPermanent");
    expect(field("contractType")).toBe("L:ContractFixedTerm");
    expect(field("workMode")).toBe("L:WorkPartTime");
    expect(field("middleName")).toBe("L:NotEntered");
    expect(field("position")).toBe("L:NameForbidden");
    expect(field("manager")).toBe("L:NoManager");
    expect(field("dateOfBirth")).toBe("05.12.1990");
    expect(field("personalEmail")).toBe("L:NotEntered");
    expect(field("mobilePhone")).toBe("+90 555 000 00 00");
    // The side of the page: the summary of the record and the people of it.
    expect(field("summaryNumber")).toBe("E-1");
    expect(field("summaryLegalEntity")).toBe("Deneme A.Ş.");
    expect(field("summaryStatus")).toBe("L:StatusActive");
    // The status is said once, by the card of the record.
    expect(statusPlaces("L:StatusActive")).toEqual(["hcm-detail-summaryStatus"]);
    expect(people()).toEqual([]);
    expect(note()).toBe("L:PeopleNoManager");
  });

  it("names the manager among the people, and keeps left to right what is read left to right", async () => {
    await mount("details", (url) => (url.includes("/history") ? ok(historyPage) : ok({ ...profile, manager: named("<b>Amir</b> Kişi"), workEmail: "is@example.test" })));

    expect(people()).toHaveLength(1);
    expect(people()[0]).toContain("<b>Amir</b> Kişi");
    expect(people()[0]).toContain("L:ManagerFromPosition");
    expect(document.querySelector("[data-people] b")).toBeNull();
    for (const name of ["workEmail", "mobilePhone", "summaryNumber"]) expect([name, element(name).getAttribute("dir")]).toEqual([name, "ltr"]);
  });

  it("shows a leaving, the leave and the things in hand for an employee at work only", async () => {
    const answered = (status) => (url) => (url.includes("/history") ? ok(historyPage) : ok({ ...profile, status }));
    await mount("details", answered("Active"), { pending: true });
    expect(document.querySelector("[data-active-only]")).not.toBeNull();
    expect(document.querySelector('[data-tab-key="leave"]')).not.toBeNull();

    await mount("details", answered("PendingStart"), { pending: true });
    expect(document.querySelector("[data-active-only]")).toBeNull();
    expect(document.querySelector('[data-tab-key="leave"]')).toBeNull();
    expect(document.getElementById("hcm-tab-leave")).toBeNull();
    for (const name of ["x-noticeDate", "x-leaveBalance", "x-item"]) expect(element(name)).toBeNull();
    expect(element("x-grade")).not.toBeNull();
  });

  it("writes above the cards the name of the tab that is opened, on a phone only and once", async () => {
    await mount("details", answers, { pending: true });
    const shown = () => [...document.querySelectorAll(".tab-pane.active [data-section-name]")];
    const tabs = [...document.querySelectorAll("[data-tab-key]")];
    expect(tabs.map((tab) => tab.getAttribute("data-tab-key"))).toEqual(["personal", "job", "background", "documents", "leave", "history"]);

    for (const tab of tabs) {
      tab.click();
      const pane = document.getElementById(tab.getAttribute("aria-controls"));
      expect([...document.querySelectorAll(".tab-pane.active")]).toEqual([pane]);
      if (tab.getAttribute("data-tab-key") === "history") {
        // The card of the history carries the name itself.
        expect(shown()).toEqual([]);
        expect([...pane.querySelectorAll(".card-section-title")].map((title) => title.textContent.trim())).toEqual(["TabHistory"]);
      } else {
        expect(shown().map((heading) => heading.textContent)).toEqual([tab.getAttribute("title")]);
        expect(shown()[0].classList.contains("d-md-none")).toBe(true);
      }
    }
  });

  // The page of a reader without that permission is drawn without the card of the personal contact details.
  it("says hidden, not empty, when the reader may not see the sensitive values, also without the contact card", async () => {
    const { sensitive, ...rest } = profile;
    await mount("details", (url) => (url.includes("/history") ? ok({ items: [], total: 0 }) : ok({ ...rest, sensitiveHidden: true })),
      { canViewSensitive: false });

    expect(field("dateOfBirth")).toBe("L:HiddenByPermission");
    for (const name of ["personalEmail", "mobilePhone"]) expect(document.getElementById(`hcm-detail-${name}`)).toBeNull();
    expect(field("workEmail")).toBe("L:NotEntered");
  });

  // The arrow goes from the old value to the new one as the line is read; right to left each value is isolated.
  it.each([["ltr", "L:WorkFullTime → L:WorkPartTime"], ["rtl", "\u2068L:WorkFullTime\u2069 ← \u2068L:WorkPartTime\u2069"]])(
    "draws a changed value's arrow the way the page is read (%s)", async (direction, line) => {
      document.documentElement.setAttribute("dir", direction);
      try {
        await mount("details", answers);
        await until(() => document.querySelectorAll("[data-history-list] li").length === 1);

        expect(document.querySelector("[data-history-list]").textContent).toContain(line);
      } finally {
        document.documentElement.removeAttribute("dir");
      }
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

  it("says in the history that a code is unknown, keeps a dash for none and never writes the code", async () => {
    const fields = ["WorkerType", "ContractType", "WorkMode", "RequestStatus"];
    const known = { WorkerType: "intern", ContractType: "indefinite", WorkMode: "full-time", RequestStatus: "Draft" };
    const words = { WorkerType: "L:WorkerIntern", ContractType: "L:ContractIndefinite", WorkMode: "L:WorkFullTime", RequestStatus: "L:StatusDraft" };
    const changes = fields.flatMap((name) => [
      { field: name, hidden: false, reference: false, oldValue: "old-word", newValue: null },
      { field: name, hidden: false, reference: false, oldValue: "", newValue: known[name] }
    ]);
    const item = { occurredAtUtc: "2026-05-01T10:30:00+00:00", event: "hcm.employee-draft.updated", actor: named("Kişi"), reason: null, changes };
    await mount("details", (url) => (url.includes("/history") ? ok({ items: [item], total: 1 }) : ok(profile)));
    await until(() => document.querySelectorAll("[data-history-list] li").length === 1);

    const lines = [...document.querySelectorAll("[data-history-list] li div.small.text-break")].map((line) => line.textContent);
    const label = { WorkerType: "L:WorkerType", ContractType: "L:ContractType", WorkMode: "L:WorkMode", RequestStatus: "L:RequestStatus" };
    expect(lines).toEqual(fields.flatMap((name) => [`${label[name]}: L:ValueUnknown → —`, `${label[name]}: — → ${words[name]}`]));
    expect(document.querySelector("[data-history-list]").textContent).not.toContain("old-word");
  });

  it.each([false, true])("ties every tab to its section (not yet working fields shown: %s)", async (pending) => {
    await mount("details", answers, { pending });
    const tabs = [...document.querySelectorAll('[role="tab"]')];
    expect(tabs.length).toBe(document.querySelectorAll('[role="tabpanel"]').length);
    for (const tab of tabs) {
      expect(document.getElementById(tab.getAttribute("aria-controls")).getAttribute("aria-labelledby")).toBe(tab.id);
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

  it("puts no technical value anywhere", () => {
    for (const page of ["employee-profile-open", "employee-profile-closed", "employee-request"]) {
      expect(drawn(page)).not.toMatch(/personId|rowversion|etag|sensitivityLevel/i);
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
    expect(field("fullName")).toBe("Yapay İstek");
    expect(field("legalEntity")).toBe("Deneme A.Ş.");
    expect(people()).toHaveLength(1);
    expect(people()[0]).toContain("Taslak Sahibi");
    expect(people()[0]).toContain("L:EnteredBy");
    expect(note()).toBe("L:NameUnavailable");
    expect(field("manager")).toBe("L:NameUnavailable");
    expect(field("summaryStatus")).toBe("L:StatusPendingApproval");
    expect(statusPlaces("L:StatusPendingApproval")).toEqual(["hcm-request-summaryStatus"]);
    expect(field("summaryNumber")).toBe("L:NumberAfterApproval");
    expect(field("summarySubmitted")).not.toBe("L:NotSubmitted");
    expect(field("summaryDecision")).toBe("L:NoDecision");
    // An end belongs to a fixed term only.
    expect(element("contractEndDate").closest(".backbone-preview-field").parentElement.classList.contains("d-none")).toBe(true);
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
    expect(note()).toBe("L:PeopleNoManager");
    expect(field("summarySubmitted")).not.toBe("");
  });

  it("says in the place of a value that it may not be seen, and names no permission", async () => {
    const forbidden = { state: "forbidden" };
    await mount("request", (url) => (url.includes("/history") ? ok(historyPage)
      : ok({ ...summary, legalEntity: forbidden, organizationUnit: forbidden, position: forbidden, manager: forbidden, owner: forbidden })));

    for (const name of ["legalEntity", "organizationUnit", "position", "manager"]) expect([name, field(name)]).toEqual([name, "L:NameForbidden"]);
    expect(people()).toEqual([]);
    expect(note()).toContain("L:NameForbidden");
    for (const file of ["details.js", "request.js", "index.js", "employee-ui.js"]) {
      expect(read("wwwroot", "assets", "js", "HCM", "Employees", file)).not.toMatch(/\b(mod0251|mdm|platform)\.[a-z]/);
    }
  });

  it.each([["SamePersonAlreadyEmployed", "L:DecisionSamePersonEmployed"], ["SamePersonOpenRequest", "L:DecisionSamePersonRequest"]])(
    "writes the decision %s by its name in the history", async (decision, word) => {
      const item = { ...historyPage.items[0], event: "hcm.employee-draft.similar-person-decided",
        changes: [{ field: "SimilarPersonDecision", hidden: false, reference: false, oldValue: "DifferentPerson", newValue: decision }] };
      await mount("request", (url) => (url.includes("/history") ? ok({ items: [item], total: 1 }) : ok(summary)));
      await until(() => rows().length === 1);

      expect(rows()[0].textContent).toContain(`L:SimilarPersonDecision: L:DecisionDifferentPerson → ${word}`);
      expect(rows()[0].textContent).not.toContain("L:ValueUnknown");
    });

  /* AC-109: the decision is written with the records that were looked at, and nothing about why they looked alike. */
  it.each([
    ["DifferentPerson", "L:DecisionDifferentPerson", "L:LookedRecords"],
    ["SamePerson", "L:DecisionSamePerson", "L:ChosenRecord"],
    ["SamePersonAlreadyEmployed", "L:DecisionSamePersonEmployed", "L:ChosenRecord"],
    ["SamePersonOpenRequest", "L:DecisionSamePersonRequest", "L:ChosenRecord"],
    ["SomethingElse", "L:ValueUnknown", "L:ChosenRecord"]
  ])("writes the decision %s and lists the records of it, one that cannot be read among them", async (decision, word, lead) => {
    const records = [
      { readable: true, fullName: "<i>Eski</i> Kayıt", employeeNumber: "E-9", status: "Active", matchReason: "SameIdentityNumber" },
      { readable: false, fullName: null, employeeNumber: null, status: null },
      { readable: true, fullName: "Açık İstek", employeeNumber: null, status: "Draft" }
    ];
    await mount("request", (url) => (url.includes("/history") ? ok(historyPage) : ok({ ...summary, similarPerson: { decision, records } })));

    const lines = [...element("summaryDecision").querySelectorAll("span")].map((span) => span.textContent);
    expect(element("summaryDecision").firstChild.textContent).toBe(word);
    expect(lines).toEqual([lead, "<i>Eski</i> Kayıt · E-9 · L:StatusActive", "L:NameUnavailable", "Açık İstek · L:StatusDraft"]);
    expect(element("summaryDecision").querySelector("i")).toBeNull();
    // Without the words of this screen, none of the service's own codes is left on it.
    expect(document.body.textContent.replace(/L:\w+/g, "")).not.toMatch(/SameIdentityNumber|SamePerson|DifferentPerson|SomethingElse/);
  });

  it("writes the reason of a cancellation above the record, only from the history", async () => {
    const reason = { ...historyPage.items[0], event: "hcm.employee-draft.cancelled", reason: "<b>Vazgeçildi</b>", changes: [] };
    const answers = (status) => (url) => (url.includes("/history") ? ok({ items: [reason], total: 1 }) : ok({ ...summary, requestStatus: status }));
    await mount("request", answers("Cancelled"));
    await until(() => visible("hcm-request-closed-note"));
    expect(document.querySelector("#hcm-request-closed-note [data-reason]").textContent).toBe("<b>Vazgeçildi</b>");
    expect(field("summaryNumber")).toBe("—");

    await mount("request", answers("PendingApproval"));
    await until(() => rows().length === 1);
    expect(visible("hcm-request-closed-note")).toBe(false);
  });

  it.each([
    [{ state: "none" }, "L:NotEntered"],
    [{ state: "ok", name: "Uzman" }, "L:NoManager"]
  ])("says in the manager field that there is none only where a position is chosen (position %j)", async (position, said) => {
    for (const screen of ["details", "request"]) {
      const answered = { ...(screen === "details" ? profile : summary), manager: { state: "none" }, position };
      await mount(screen, (url) => (url.includes("/history") ? ok(historyPage) : ok(answered)));
      expect([screen, field("manager")]).toEqual([screen, said]);
    }
  });

  it.each([
    [{ state: "none" }, "L:NotEntered"],
    [{ state: "forbidden" }, "L:NameForbidden"],
    [{ state: "removed" }, "L:NameRemoved"],
    [{ state: "unavailable" }, "L:NameUnavailable"]
  ])("writes a company, a unit and a position as not entered only when none was chosen (%j)", async (value, said) => {
    const places = {
      details: ["legalEntity", "organizationUnit", "position", "summaryLegalEntity", "summaryOrganizationUnit", "summaryPosition"],
      request: ["legalEntity", "organizationUnit", "position"]
    };
    for (const [screen, names] of Object.entries(places)) {
      const answered = { ...(screen === "details" ? profile : summary), legalEntity: value, organizationUnit: value, position: value };
      await mount(screen, (url) => (url.includes("/history") ? ok(historyPage) : ok(answered)));
      expect([screen, ...names.map(field)]).toEqual([screen, ...names.map(() => said)]);
    }
  });

  /* The people card says why there is no manager, and says "there is none" only when that is known. */
  it.each([
    [{ state: "none" }, { state: "ok", name: "Uzman" }, "L:PeopleNoManager"],
    [{ state: "none" }, { state: "none" }, "L:PeopleManagerLater"],
    [{ state: "unavailable" }, { state: "ok", name: "Uzman" }, "L:NameUnavailable"],
    [{ state: "forbidden" }, { state: "forbidden" }, "L:NameForbidden"],
    [{ state: "notFound" }, { state: "ok", name: "Uzman" }, "L:NameNotFound"]
  ])("never leaves the people card empty (manager %j, position %j)", async (manager, position, sentence) => {
    for (const screen of ["details", "request"]) {
      const answered = screen === "details" ? { ...profile, manager, position } : { ...summary, manager, position };
      await mount(screen, (url) => (url.includes("/history") ? ok(historyPage) : ok(answered)));
      expect([screen, note()]).toEqual([screen, sentence]);
      expect(visible(`hcm-${screen === "details" ? "detail" : "request"}-content`)).toBe(true);
    }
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

/* MOD-0251 DL-3 (Ek-15) — the cancellation and the similar-person decision under their own names, in all seven languages. */
describe("history of a similar-person decision and a cancellation", () => {
  const languages = ["en", "tr", "fr", "es", "zh", "ar", "ru"];
  // The bridge says for each word of the page whether it is the page's own or a shared one, and under which name.
  const bridge = Object.fromEntries([...read("Views", "HCM", "Employees", "_DetailL10n.cshtml")
    .matchAll(/^\s+(\w+) = (Shared)?Localizer\["([\w.]+)"\]/gm)].map(([, key, shared, name]) => [key, { shared: !!shared, name }]));
  const entries = (...file) => Object.fromEntries([...read(...file).matchAll(/<data name="([\w.]+)"[^>]*>\s*<value>([\s\S]*?)<\/value>/g)]
    .map(([, name, value]) => [name, value]));
  const wordsOf = (language) => {
    const own = entries("Resources", "Views", "HCM", "Employees", `EmployeeMasterDetail.${language}.resx`);
    const shared = entries("Resources", `SharedResource.${language}.resx`);
    return Object.fromEntries(Object.keys(words).map((key) => [key, (bridge[key]?.shared ? shared : own)[bridge[key]?.name]]));
  };
  const chosen = "3f1c2a9e-0000-4000-8000-000000000001";
  const row = (event, changes) => ({ occurredAtUtc: "2026-05-01T10:30:00+00:00", event, actor: named("Deneme"), reason: null, changes });
  const page = {
    total: 2,
    items: [
      row("hcm.employee-draft.cancelled", [{ field: "RequestStatus", hidden: false, reference: false, oldValue: "Draft", newValue: "Cancelled" }]),
      row("hcm.employee-draft.similar-person-decided", [
        { field: "SimilarPersonDecision", hidden: false, reference: false, oldValue: "DifferentPerson", newValue: "SamePerson" },
        { field: "LinkedEmployeeId", hidden: false, reference: true, newValue: chosen },
        { field: "LinkedPersonId", hidden: false, reference: true },
        { field: "SimilarPersonDecision", hidden: false, reference: false, newValue: "SomethingElse" }
      ])
    ]
  };

  for (const screen of ["details", "request"]) {
    for (const language of languages) {
      it(`${screen} (${language}) names both events, the fields and the decision`, async () => {
        const english = { ...words };
        const said = wordsOf(language);
        Object.assign(words, said);
        try {
          await mount(screen, (url) => ok(url.includes("history") ? page : url.includes("summary") ? summary : profile));
          await until(() => document.querySelectorAll("[data-history-list] li").length === 2);
          const [cancelled, decided] = [...document.querySelectorAll("[data-history-list] li")].map((li) => li.textContent);
          expect(Object.values(said).every(Boolean)).toBe(true);
          expect(cancelled).toContain(said.EventCancelled);
          expect(cancelled).toContain(`${said.RequestStatus}: ${said.StatusDraft} → ${said.StatusCancelled}`);
          expect(decided).toContain(said.EventSimilarPersonDecided);
          expect(decided).toContain(`${said.SimilarPersonDecision}: ${said.DecisionDifferentPerson} → ${said.DecisionSamePerson}`);
          expect(decided).toContain(`${said.LinkedEmployee}: ${said.ValueChanged}`);
          expect(decided).toContain(`${said.LinkedPerson}: ${said.ValueChanged}`);
          expect(decided).toContain(`${said.SimilarPersonDecision}: — → ${said.ValueUnknown}`);
          const shown = document.querySelector("[data-history-list]").textContent;
          expect(shown).not.toContain(said.EventOther);
          for (const raw of ["SamePerson", "DifferentPerson", "SomethingElse", "hcm.employee-draft", "SeenCandidateKeys", "IsOpen", chosen, "True", "False", "undefined"]) {
            expect(shown).not.toContain(raw);
          }
        } finally {
          Object.assign(words, english);
        }
      });
    }
  }
});

/* The product's confirmation component, run as it is written; only SweetAlert underneath it is fake. */
const loadSharedConfirm = () => {
  const source = read("Views", "Shared", "_GlobalConfirmation.cshtml");
  const script = source.slice(source.indexOf("window.DitenDialogAppearance = function"), source.lastIndexOf("</script>"))
    .replace(/@Json\.Serialize\(SharedLocalizer\["([^"]+)"\]\.Value\)/g, '"$1"');
  // eslint-disable-next-line no-new-func
  new Function("window", "Swal", script)(window, window.Swal);
};

describe("HCM request summary: cancelling by the process owner (AC-24, Ek-10)", () => {
  const summary = (requestStatus) => ({ fullName: "Yapay Aday", requestStatus, sensitiveHidden: true, sensitive: null, eTag: "\"7\"" });
  const button = () => document.getElementById("hcm-request-cancel");
  const offered = () => !!button() && visible("hcm-request-actions");
  const start = async (answers, options) => {
    const asked = await mount("request", answers, options);
    document.dispatchEvent(new Event("DOMContentLoaded"));
    await new Promise((r) => setTimeout(r, 30));
    return asked;
  };

  it("shows the button for a draft only, and only to a holder of the key", async () => {
    await start(() => ok(summary("Draft")), { canCancel: true });
    expect(offered()).toBe(true);
    await start(() => ok(summary("PendingApproval")), { canCancel: true });
    expect(offered()).toBe(false);
    await start(() => ok(summary("Draft")), { canCancel: false });
    expect(button()).toBeNull();

    const view = read("Views", "HCM", "Employees", "Request.cshtml");
    const rule = view.slice(view.indexOf("var canCancel ="), view.indexOf("}", view.indexOf("var canCancel =")));
    expect(rule).toContain('HasPermission(User, "mod0251.employee.cancel-any-draft")');
    expect(rule).toContain('HasPermission(User, "mod0251.employee.read-tenant-wide")');
  });

  it("cancels with the reason, the token and the version read from the summary", async () => {
    let status = "Draft";
    const sent = [];
    let options = null;
    window.Swal = global.Swal = { fire: vi.fn(async (given) => { options = given; return { isConfirmed: true, value: "  Vazgeçildi " }; }), showValidationMessage: vi.fn() };
    loadSharedConfirm();
    await start((url, init) => {
      if (url.endsWith("/cancel-any")) { sent.push({ url, init }); status = "Cancelled"; return ok({ requestStatus: "Cancelled" }); }
      return url.includes("/history") ? ok(historyPage) : ok(summary(status));
    }, { canCancel: true });
    button().click();
    await until(() => window.showToast.mock.calls.length > 0 && !offered());

    expect(options.preConfirm("ab")).toBe(false);
    expect(window.Swal.showValidationMessage).toHaveBeenLastCalledWith("L:CancelReasonInvalid");
    expect(options.preConfirm("abc")).toBe("abc");
    expect(sent[0].url).toBe("/HCM/Employees/drafts/api/d-1/cancel-any");
    expect(sent[0].init.headers["If-Match"]).toBe("\"7\"");
    expect(sent[0].init.headers.RequestVerificationToken).toBe("token-1");
    expect(JSON.parse(sent[0].init.body).reason).toBe("Vazgeçildi");
    expect(window.showToast).toHaveBeenCalledWith("L:DraftCancelled", "success");
  });

  // The earlier reading ends as a page of rows, as a refusal of the service, or with no answer at all.
  it.each(["a page", "a 503", "no answer"])("reads the history again from its first row after a cancellation, with one listener on its button (the earlier reading ends with %s)", async (ending) => {
    const row = (name) => ({ occurredAtUtc: "2026-05-01T10:30:00+00:00", event: "hcm.employee-draft.updated", actor: named(name), reason: null, changes: [] });
    const stored = [row("Birinci"), row("İkinci")];
    let status = "Draft";
    const pages = [];
    window.Swal = global.Swal = { fire: vi.fn(async () => ({ isConfirmed: true, value: "Vazgeçildi" })) };
    loadSharedConfirm();
    // The service of this test gives one row a page.
    await start((url) => {
      if (url.endsWith("/cancel-any")) { status = "Cancelled"; stored.unshift(row("İptal")); return ok({ requestStatus: "Cancelled" }); }
      if (!url.includes("/history")) return ok(summary(status));
      const from = Number(url.match(/start=(\d+)/)[1]);
      pages.push(from);
      return ok({ total: stored.length, items: stored.slice(from, from + 1) });
    }, { canCancel: true });
    const rows = () => [...document.querySelectorAll("#hcm-request-history [data-history-list] li")].map((li) => li.textContent);
    const more = () => document.querySelector("#hcm-request-history [data-history-more]").click();
    expect(rows()).toHaveLength(1);

    // The next page is asked for, and its answer is kept back until the list has been read again.
    const answered = window.fetch;
    let holding = true;
    let release = null;
    window.fetch = global.fetch = async (url, init) => {
      const response = await answered(url, init);
      if (!holding || !String(url).includes("/history")) return response;
      holding = false;
      await new Promise((resolve) => { release = resolve; });
      if (ending === "no answer") throw new TypeError("Failed to fetch");
      if (ending === "a 503") return { ok: false, status: 503, text: async () => JSON.stringify({ data: null, errors: [] }) };
      return response;
    };
    more();
    await until(() => release !== null);

    button().click();
    await until(() => rows().length === 1 && rows()[0].includes("İptal"));
    expect(pages.at(-1)).toBe(0);
    release();
    await new Promise((r) => setTimeout(r, 30));
    expect(rows()).toHaveLength(1);
    expect(document.querySelector("#hcm-request-history [data-history-error]").classList.contains("d-none")).toBe(true);

    const before = pages.length;
    more();
    await new Promise((r) => setTimeout(r, 30));
    expect(pages.slice(before)).toEqual([1]);
    expect(rows()).toHaveLength(2);
    expect(rows()[1]).toContain("Birinci");
  });

  it("says cancelled on the badge even when the summary cannot be read again", async () => {
    let cancelled = false;
    window.Swal = global.Swal = { fire: vi.fn(async () => ({ isConfirmed: true, value: "Vazgeçildi" })) };
    loadSharedConfirm();
    await start((url) => {
      if (url.endsWith("/cancel-any")) { cancelled = true; return ok({ requestStatus: "Cancelled" }); }
      if (url.includes("/history")) return ok(historyPage);
      return cancelled ? failed(503) : ok(summary("Draft"));
    }, { canCancel: true });
    const badge = document.getElementById("hcm-request-summaryStatus");
    expect(badge.textContent).toBe("L:StatusDraft");

    button().click();
    await until(() => cancelled && visible("hcm-request-error"));

    expect(badge.textContent).toBe("L:StatusCancelled");
    expect([...badge.classList].filter((name) => name.startsWith("bg-label-"))).toEqual(["bg-label-danger"]);
  });

  it("repeats a cancellation that was not answered with the same key, and a new reason with a new one", async () => {
    let reason = "Vazgeçildi";
    const keys = [];
    window.Swal = global.Swal = { fire: vi.fn(async () => ({ isConfirmed: true, value: reason })) };
    loadSharedConfirm();
    await start((url, init) => {
      if (url.endsWith("/cancel-any")) { keys.push(JSON.parse(init.body).idempotencyKey); return { status: 503, body: { data: null, errors: [] } }; }
      return ok(summary("Draft"));
    }, { canCancel: true });
    const attempt = async (count) => {
      button().click();
      await until(() => keys.length === count && !button().disabled);
    };
    await attempt(1);
    await attempt(2);
    reason = "Başka bir neden";
    await attempt(3);
    expect(keys[1]).toBe(keys[0]);
    expect(keys[2]).not.toBe(keys[0]);
  });

  // The request was sent on to the sign-in page, which answers 200 with a page of its own.
  const signIn = { status: 200, redirected: true, url: "http://localhost/account/login?ReturnUrl=%2F", text: "<!DOCTYPE html>" };

  it("never calls a draft cancelled when the session is over", async () => {
    window.Swal = global.Swal = { fire: vi.fn(async () => ({ isConfirmed: true, value: "Vazgeçildi" })) };
    loadSharedConfirm();
    await start((url) => (url.endsWith("/cancel-any") ? signIn : ok(summary("Draft"))), { canCancel: true });
    button().click();
    await until(() => document.getElementById("hcm-request-error").textContent === "L:ErrorUnauthorized");
    expect(window.showToast).not.toHaveBeenCalled();
    expect(button().disabled).toBe(false);
  });

  it("says that the session is over in the profile and in the history", async () => {
    await mount("details", () => ({ ...signIn, url: "http://admin.localhost/platform/login" }));
    expect(document.getElementById("hcm-detail-error").textContent).toBe("L:ErrorUnauthorized");
    await start((url) => (url.includes("/history") ? signIn : ok(summary("Draft"))), { canCancel: true });
    await until(() => document.querySelector("#hcm-request-history [data-history-error], #hcm-request-history [data-error]")?.textContent === "L:ErrorUnauthorized"
      || document.getElementById("hcm-request-history").textContent.includes("L:ErrorUnauthorized"));
  });

  it("says that the session is over where the summary cannot be read", async () => {
    await start(() => signIn, { canCancel: true });
    expect(document.getElementById("hcm-request-error").textContent).toBe("L:ErrorUnauthorized");
  });

  it.each([
    [[], "L:CancelForbidden"],
    [["HCM_ACCESS_REFUSED"], "L:ErrorAccessRefused"]
  ])("says that the cancellation was refused, not that the record cannot be seen: %j", async (errors, sentence) => {
    window.Swal = global.Swal = { fire: vi.fn(async () => ({ isConfirmed: true, value: "Vazgeçildi" })) };
    loadSharedConfirm();
    await start((url) => (url.endsWith("/cancel-any") ? { status: 403, body: { data: null, errors } } : ok(summary("Draft"))), { canCancel: true });
    button().click();
    await until(() => document.getElementById("hcm-request-error").textContent === sentence);
  });

  it("says that the request changed, on the page and not as a notification, when the version is old", async () => {
    window.Swal = global.Swal = { fire: vi.fn(async () => ({ isConfirmed: true, value: "Vazgeçildi" })) };
    loadSharedConfirm();
    await start((url) => (url.endsWith("/cancel-any")
      ? { status: 409, body: { data: null, errors: ["HCM_CONFLICT"], message: "Server sentence." } }
      : ok(summary("Draft"))), { canCancel: true });
    button().click();
    await until(() => document.getElementById("hcm-request-error").textContent === "L:CancelConflict");
    expect(window.showToast).not.toHaveBeenCalled();
    expect(document.body.textContent).not.toContain("Server sentence");
    expect(offered()).toBe(true);
    expect(button().disabled).toBe(false);
  });

  it.each([[503, [["L:DraftCancelFailed", "error"]]], [500, [["L:DraftCancelFailed", "error"]]], [403, []], [401, []], [400, []]])(
    "says a failed cancellation (%i) on the page, and as a notification only when the connection or the service failed", async (status, toasts) => {
      window.Swal = global.Swal = { fire: vi.fn(async () => ({ isConfirmed: true, value: "Vazgeçildi" })) };
      loadSharedConfirm();
      await start((url) => (url.endsWith("/cancel-any") ? failed(status, ["Server sentence."]) : ok(summary("Draft"))), { canCancel: true });
      button().click();
      await until(() => visible("hcm-request-error") && !button().disabled);
      expect(window.showToast.mock.calls).toEqual(toasts);
      expect(document.body.textContent).not.toContain("Server sentence");
    });

  it("says a cancellation that got no answer on the page and as a notification", async () => {
    window.Swal = global.Swal = { fire: vi.fn(async () => ({ isConfirmed: true, value: "Vazgeçildi" })) };
    loadSharedConfirm();
    await start(() => ok(summary("Draft")), { canCancel: true });
    window.fetch = global.fetch = async () => { throw new TypeError("Failed to fetch"); };
    button().click();
    await until(() => visible("hcm-request-error") && !button().disabled);
    expect(window.showToast.mock.calls).toEqual([["L:DraftCancelFailed", "error"]]);
  });

  it("has the reason that was not taken in the box again, and an empty box after it was taken", async () => {
    let answer = 503;
    const boxes = [];
    window.Swal = global.Swal = { fire: vi.fn(async (given) => {
      const popup = document.createElement("div");
      popup.appendChild(document.createElement("textarea"));
      given.didOpen?.(popup);
      boxes.push(popup.querySelector("textarea").value);
      return { isConfirmed: true, value: boxes.length === 1 ? "Vazgeçildi" : popup.querySelector("textarea").value };
    }) };
    loadSharedConfirm();
    await start((url) => {
      if (url.endsWith("/cancel-any")) return answer === 200 ? ok({ requestStatus: "Cancelled" }) : failed(answer);
      return url.includes("/history") ? ok(historyPage) : ok(summary("Draft"));
    }, { canCancel: true });
    button().click();
    // The first answer is awaited before the service is let succeed.
    await until(() => visible("hcm-request-error") && !button().disabled);
    answer = 200;
    button().click();
    await until(() => window.showToast.mock.calls.some(([, kind]) => kind === "success"));
    await until(() => offered());
    // The service of this test still calls the request a draft; the button is let be pressed once more.
    button().disabled = false;
    button().click();
    await until(() => boxes.length === 3);
    expect(boxes).toEqual(["", "Vazgeçildi", ""]);
  });

  it("still offers the cancellation of a record that cannot be read, with the version of the refusal", async () => {
    const unreadable = { status: 500, body: { data: { requestStatus: "Draft", eTag: "\"9\"" }, errors: ["HCM_PROTECTED_FIELD_UNREADABLE"] } };
    const sent = [];
    window.Swal = global.Swal = { fire: vi.fn(async () => ({ isConfirmed: true, value: "Okunamıyor" })) };
    loadSharedConfirm();
    await start((url, init) => {
      if (url.endsWith("/cancel-any")) { sent.push(init); return ok({ requestStatus: "Cancelled" }); }
      return unreadable;
    }, { canCancel: true });
    expect(document.getElementById("hcm-request-error").textContent).toBe("L:ErrorProtectedUnreadable");
    expect(visible("hcm-request-content")).toBe(false);
    expect(offered()).toBe(true);
    button().click();
    await until(() => sent.length === 1);
    expect(sent[0].headers["If-Match"]).toBe("\"9\"");

    await start(() => unreadable, { canCancel: false });
    expect(button()).toBeNull();
  });
});

describe("one colour for one status, and one word for the hiring request", () => {
  const languages = ["en", "tr", "fr", "es", "zh", "ar", "ru"];
  const colours = (element) => [...element.classList].filter((name) => name.startsWith("bg-label-"));
  const badge = (id) => document.getElementById(id);

  it("paints the status of the profile as the list paints it", async () => {
    const expected = { Draft: "secondary", PendingApproval: "warning", PendingStart: "info", Active: "success", Cancelled: "danger" };
    for (const [status, colour] of Object.entries(expected)) {
      await mount("details", (url) => (url.includes("/history") ? ok(historyPage) : ok({ ...profile, status })));
      expect([status, colours(badge("hcm-detail-summaryStatus"))]).toEqual([status, [`bg-label-${colour}`]]);
      expect([status, window.HcmEmployeeUi.statusClass(status)]).toEqual([status, `bg-label-${colour}`]);
    }
  });

  it("paints the status of the request summary with the same colours", async () => {
    const expected = { Draft: "secondary", Submitting: "warning", PendingApproval: "warning", Withdrawing: "warning", Approved: "success", Cancelled: "danger" };
    for (const [requestStatus, colour] of Object.entries(expected)) {
      await mount("request", (url) => (url.includes("/history") ? ok(historyPage) : ok({ ...summary, requestStatus })));
      expect([requestStatus, colours(badge("hcm-request-summaryStatus"))]).toEqual([requestStatus, [`bg-label-${colour}`]]);
    }
  });

  it("writes the tabs as the resource writes them, not with every word capitalised", () => {
    const tabs = drawn("employee-profile-open");
    expect(tabs).toContain("wcn-tabcard diten-tabcard");
    expect(read("wwwroot", "assets", "css", "backbone-custom.css")).toMatch(/\.diten-tabcard \.wcn-tabs \.nav-link \{ text-transform: none; \}/);
  });

  it("calls the hiring request by one word in every language", () => {
    const word = { en: /request/i, tr: /[iİ]ste[kğ]/, fr: /demande/i, es: /solicitud/i, zh: /申请/, ar: /طلب/, ru: /заявк/i };
    const keys = {
      EmployeeDraftCreate: ["CandidateRequest", "DraftNotEditable"],
      EmployeeMasterDetail: ["Owner", "RequestStatus", "RequestSummaryTitle", "CancelDraftText", "CancelConflict"],
      EmployeeMasterIndex: ["PageDescription", "ViewRequest"]
    };
    const wrong = [];
    for (const language of languages) {
      for (const [file, wanted] of Object.entries(keys)) {
        const xml = read("Resources", "Views", "HCM", "Employees", `${file}.${language}.resx`);
        for (const key of wanted) {
          const value = new RegExp(`<data name="${key}"[^>]*>\\s*<value>([\\s\\S]*?)</value>`).exec(xml)?.[1] || "";
          // Chinese names the owner of a request by the one who asks.
          if (!(language === "zh" && key === "Owner") && !word[language].test(value)) wrong.push(`${language} ${file}.${key}: ${value}`);
        }
      }
    }
    expect(wrong).toEqual([]);
  });
});

describe("the two read screens: title, surface and tabs", () => {
  const view = (name) => read("Views", "HCM", "Employees", name);

  it("has a title and a breadcrumb that do not wait for data and name no person", () => {
    for (const [file, key] of [["Details.cshtml", "EmployeeDetailTitle"], ["Request.cshtml", "RequestSummaryTitle"]]) {
      const source = view(file);
      const content = source.indexOf(file === "Details.cshtml" ? 'id="hcm-detail-content"' : 'id="hcm-request-content"');
      const crumbs = source.slice(source.indexOf('<nav aria-label="breadcrumb">'), source.indexOf("</nav>"));
      expect(source.indexOf('<nav aria-label="breadcrumb">')).toBeLessThan(content);
      expect(source).toContain(`<h5 class="mb-0">@Localizer["${key}"]</h5>`);
      expect(crumbs).toContain('<a asp-controller="Employees" asp-action="Index">@Localizer["EmployeesCrumb"]</a>');
      expect(crumbs).toContain(`<li class="breadcrumb-item active text-primary">@Localizer["${key}"]</li>`);
      expect(crumbs).not.toContain("data-field");
      expect(source).not.toContain('href="/HCM/Employees"');
    }
  });

  it("uses the surface of a details page and marks each page at its root", () => {
    expect(view("Details.cshtml")).toContain('class="hcm-employee-details"');
    expect(view("Request.cshtml")).toContain('class="hcm-employee-request"');
    expect(view("Details.cshtml")).toContain('<div class="card backbone-preview-section mb-4">');
    const sections = [...view("Request.cshtml").matchAll(/<section class="([^"]*)"/g)].map((m) => m[1]);
    // The actions and the history; every other card is a shared part.
    expect(sections).toHaveLength(2);
    for (const classes of sections) expect(classes).toContain("card backbone-preview-section");
    for (const file of fs.readdirSync(path.join(webRoot, "Views", "HCM", "Employees")).filter((name) => name.endsWith(".cshtml"))) {
      expect(view(file), file).not.toContain("<dl");
      expect(view(file), file).not.toContain("backbone-preview-field");
    }
  });

  it("draws the tabs as the shared tab card, each with its own glyph", () => {
    expect(view("Details.cshtml")).toContain('<partial name="~/Views/Shared/Components/Tabs/_TabCard.cshtml" model="tabs" />');
    expect(view("Details.cshtml")).not.toContain("nav-link");
    const glyphs = [...drawn("employee-profile-open").matchAll(/<i class="bx (bx-[a-z-]+) wc-tab-icon me-md-1" aria-hidden="true">/g)].map((m) => m[1]);
    expect(glyphs).toEqual(["bx-user", "bx-briefcase", "bx-book", "bx-file", "bx-calendar", "bx-history"]);
  });

  it("shows a skeleton, with its sentence kept for a screen reader, while it loads", () => {
    for (const [file, id] of [["Details.cshtml", "hcm-detail-loading"], ["Request.cshtml", "hcm-request-loading"]]) {
      expect(view(file)).toMatch(new RegExp(`id="${id}" class="card p-4 mb-4" role="status">\\s*<span class="visually-hidden">@SharedLocalizer\\["Loading"\\]</span>`));
    }
    expect(view("_DetailHistory.cshtml")).toMatch(/data-history-loading role="status">\s*<span class="visually-hidden">@SharedLocalizer\["Loading"\]<\/span>\s*<div class="shimmer skeleton-row/);
  });
});

describe("the read screens: the skeleton goes when the answer is a refusal", () => {
  const skeletons = { details: "hcm-detail-loading", request: "hcm-request-loading" };
  const cases = [["details", 503], ["details", 403], ["request", 503], ["request", 403]];

  it.each(cases)("takes the skeleton of the %s page away on %i", async (screen, status) => {
    let shownWhileAsked = null;
    await mount(screen, () => {
      shownWhileAsked = visible(skeletons[screen]);
      return failed(status);
    });

    expect(shownWhileAsked).toBe(true);
    expect(visible(skeletons[screen])).toBe(false);
  });

  it.each(cases)("takes the skeleton of the history on the %s page away on %i", async (screen, status) => {
    const hidden = (name) => document.querySelector(`[data-history-${name}]`).classList.contains("d-none");
    let shownWhileAsked = null;
    await mount(screen, (url) => {
      if (!url.includes("/history")) return ok(url.includes("summary") ? summary : profile);
      shownWhileAsked = !hidden("loading");
      return failed(status);
    });
    await until(() => shownWhileAsked !== null && !hidden("error"));

    expect(shownWhileAsked).toBe(true);
    expect(hidden("loading")).toBe(true);
  });
});
