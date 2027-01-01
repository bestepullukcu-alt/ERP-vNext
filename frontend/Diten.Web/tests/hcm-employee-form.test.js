const fs = require("fs");
const path = require("path");
const { loadScript } = require("./load-script");

/* MOD-0251 DL-3 — the hiring form with its real markup, its real script and the real shared counter, date field, select
   and stepper. Only fetch and the confirmation dialog are fake. */
const webRoot = path.resolve(__dirname, "..");
const read = (...p) => fs.readFileSync(path.join(webRoot, ...p), "utf8");
const view = (name) => read("Views", "HCM", "Employees", name)
  .replace(/@\*[\s\S]*?\*@/g, "")
  .replace(/^@(using|inject|model)[^\n]*\n/gm, "");
/* The form as the application draws it, with the fields that do not work yet shown ("open") or hidden ("closed"). Every
   text of these pages is its key. A web test draws them again and fails where they differ from what is committed. */
const fixture = (open) => fs.readFileSync(
  path.join(webRoot, "..", "Diten.Web.Tests", "HCM", "Fixtures", `employee-form-${open ? "open" : "closed"}.html`), "utf8");
const markup = (draftId, open = false) => fixture(open).replace('data-draft-id=""', `data-draft-id="${draftId || ""}"`);

/* The product's confirmation component, run as it is written; only SweetAlert underneath it is fake. */
const loadSharedConfirm = () => {
  const source = read("Views", "Shared", "_GlobalConfirmation.cshtml");
  const script = source.slice(source.indexOf("window.DitenDialogAppearance = function"), source.lastIndexOf("</script>"))
    .replace(/@Json\.Serialize\(SharedLocalizer\["([^"]+)"\]\.Value\)/g, '"$1"');
  // eslint-disable-next-line no-new-func
  new Function("window", "Swal", script)(window, window.Swal);
};

const languages = ["en", "tr", "fr", "es", "zh", "ar", "ru"];
const resx = (language) => {
  const xml = read("Resources", "Views", "HCM", "Employees", `EmployeeDraftCreate.${language}.resx`);
  return Object.fromEntries([...xml.matchAll(/<data name="(\w+)"[^>]*>\s*<value>([\s\S]*?)<\/value>/g)]
    .map(([, key, text]) => [key, text]));
};
const words = resx("tr");
/* The words the page takes from the shared resource. */
const sharedWords = Object.fromEntries([...read("Resources", "SharedResource.tr.resx")
  .matchAll(/<data name="(BackToList|Loading|SelectPlaceholder|NoViewPermission|AskManagerForPermission|ErrorOccurred)"[^>]*>\s*<value>([\s\S]*?)<\/value>/g)]
  .map(([, key, text]) => [key, text]));

// The page's own short timers that have not run yet: while one is waiting, the page has not finished what it was told
// to do. The waits of this file use the real timer, so they are not counted themselves.
const realTimeout = window.setTimeout.bind(window);
const realClearTimeout = window.clearTimeout.bind(window);
const pageTimers = new Set();
window.setTimeout = (fn, ms, ...args) => {
  const id = realTimeout(() => { pageTimers.delete(id); fn(...args); }, ms);
  if (!(ms > 1000)) pageTimers.add(id);
  return id;
};
window.clearTimeout = (id) => { pageTimers.delete(id); realClearTimeout(id); };

// The wait is measured on a clock that only goes forward (the wall clock of a machine can jump), and the condition is
// looked at once more before giving up.
const until = async (predicate, ms = 4000) => {
  const end = performance.now() + ms;
  while (performance.now() < end) { if (predicate()) return; await new Promise((r) => realTimeout(r, 5)); }
  if (predicate()) return;
  throw new Error("timed out");
};
// At least 40 ms, and then as long as the page still has a timer of its own to run: on a busy machine a fixed wait ends
// before the page does.
const settle = async () => {
  await new Promise((r) => realTimeout(r, 40));
  await until(() => pageTimers.size === 0);
};
// A test ends only when its page has finished, so that nothing it left behind is sent to the next test's server.
afterEach(settle);

const ID = "6f9619ff-8b86-d011-b42d-00c04fc964ff";
const COMPANY = "11111111-0000-4000-8000-000000000001";
const UNIT = "22222222-0000-4000-8000-000000000002";
const POSITION = "33333333-0000-4000-8000-000000000003";
const EMPTY = {
  draftSessionId: ID, requestStatus: "Draft", legalEntityId: null, plannedStartDate: null, workerType: null,
  legalFirstName: null, legalMiddleName: null, legalLastName: null, dateOfBirth: null, workEmail: null,
  organizationUnitId: null, positionId: null, contractType: null, contractEndDate: null, workMode: null,
  probationEndDate: null, firstHireDate: null, personalEmail: null, mobilePhone: null, version: 1, eTag: "\"1\"",
  similarPersonDecision: null, nameLocked: false, dateOfBirthLocked: false, dateOfBirthOnRecord: false
};
const FULL = {
  ...EMPTY, legalEntityId: COMPANY, plannedStartDate: "2027-03-01", workerType: "permanent", legalFirstName: "Yapay",
  legalMiddleName: "Orta", legalLastName: "Aday", dateOfBirth: "1990-12-05", workEmail: "is@example.test",
  organizationUnitId: UNIT, positionId: POSITION, contractType: "fixed-term", contractEndDate: "2027-12-31",
  workMode: "part-time", probationEndDate: "2027-05-01", firstHireDate: "2020-02-29", personalEmail: "kisisel@example.test",
  mobilePhone: "+90 555 000 00 00"
};
const ready = { ready: true, missing: [], errors: [], candidates: [], decision: { state: "none" }, search: { state: "ok" }, dependencies: [] };
const ok = (data) => ({ status: 200, body: { data, errors: [] } });
const failed = (status, code, data = null) => ({ status, body: { data, errors: code ? [code] : [], message: "Server sentence that must never show." } });

/* A small stand-in of the service behind the proxy: it stores what is sent, as the service would. */
const service = (overrides = {}) => {
  const asked = [];
  const stored = { draft: { ...(overrides.draft || EMPTY) }, created: 0 };
  const answer = async (method, url, body, headers) => {
    asked.push({ method, url, body, headers });
    const special = overrides.answers?.(method, url, body, stored);
    if (special) return special;
    if (url.includes("/reference-api/") && url.endsWith("lookup-validation")) return ok({ legalEntityId: COMPANY, displayName: "Deneme A.Ş.", lifecycleState: "ACTIVE" });
    if (url.includes("/reference-api/")) {
      return ok([
        { legalEntityId: COMPANY, legalName: "Deneme A.Ş.", code: "DNM", lifecycleState: "ACTIVE", referenceable: true },
        { legalEntityId: "99999999-0000-4000-8000-000000000009", legalName: "Başka Ltd", code: "BSK", lifecycleState: "DRAFT", referenceable: true }
      ]);
    }
    if (method === "POST" && url.endsWith("/drafts/api")) { stored.created += 1; return ok({ draftSessionId: ID, eTag: "\"1\"" }); }
    if (url.endsWith("/options")) {
      return ok({
        units: { state: "ok", items: [{ id: UNIT, name: "Üretim" }] },
        positions: stored.draft.organizationUnitId
          ? { state: "ok", items: [{ id: POSITION, name: "Uzman", assignedToSameEmail: false }] } : { state: "needsUnit", items: [] },
        manager: { state: "ok", name: "Deneme Yönetici" }
      });
    }
    if (url.endsWith("/check")) return ok(ready);
    if (method === "PATCH") {
      const { idempotencyKey, ...changed } = body;
      const version = stored.draft.version + 1;
      stored.draft = { ...stored.draft, ...changed, version, eTag: `"${version}"` };
      return ok(stored.draft);
    }
    if (method === "GET") return ok(stored.draft);
    return failed(500, "HCM_UNEXPECTED");
  };
  return { asked, stored, answer };
};

let listeners = [];
let windowAdd;
let navigated = [];
const mount = async (server, { draftId = "", canReadCompanies = true, swal, language = "tr", open = false } = {}) => {
  listeners.forEach(([target, type, fn]) => target.removeEventListener(type, fn));
  listeners = [];
  const add = document.addEventListener.bind(document);
  document.addEventListener = (type, fn, opts) => { listeners.push([document, type, fn]); return add(type, fn, opts); };
  windowAdd = windowAdd || window.addEventListener.bind(window);
  window.addEventListener = (type, fn, opts) => { listeners.push([window, type, fn]); return windowAdd(type, fn, opts); };
  document.documentElement.setAttribute("lang", language);
  document.body.innerHTML = markup(draftId, open);
  if (!canReadCompanies) document.getElementById("hcm-employee-form-page").dataset.canReadCompanies = "false";
  window.history.replaceState(null, "", "/HCM/Employees/Create");
  window.L10n = {
    ...words, BackToList: sharedWords.BackToList, Loading: sharedWords.Loading,
    RequiredProgressText: "{0} / {1}", ValidationErrorsText: "{0}",
    NoViewPermission: sharedWords.NoViewPermission, AskManagerForPermission: sharedWords.AskManagerForPermission,
    ErrorOccurred: sharedWords.ErrorOccurred
  };
  window.showToast = vi.fn();
  window.BackboneShell = { handOverToast: vi.fn() };
  window.Swal = global.Swal = { fire: vi.fn(swal || (async () => ({ isConfirmed: false }))), showValidationMessage: vi.fn() };
  loadSharedConfirm();
  window.fetch = global.fetch = async (url, init = {}) => {
    const body = init.body ? JSON.parse(init.body) : undefined;
    const response = await server.answer(init.method || "GET", String(url), body, init.headers || {});
    return { ok: response.status === 200, status: response.status, redirected: !!response.redirected, url: response.url || "", text: async () => response.text ?? JSON.stringify(response.body) };
  };
  loadScript("wwwroot/assets/vendor/libs/jquery/jquery.js");
  loadScript("wwwroot/assets/vendor/libs/select2/select2.js");
  loadScript("wwwroot/assets/vendor/libs/flatpickr/flatpickr.js");
  loadScript("wwwroot/assets/vendor/libs/bs-stepper/bs-stepper.js");
  loadScript("wwwroot/assets/js/shared/diten-datefield.js");
  loadScript("wwwroot/assets/js/custom/required-fields-tracker.js");
  loadScript("wwwroot/assets/js/HCM/Employees/employee-ui.js");
  loadScript("wwwroot/assets/js/HCM/Employees/form.js");
  // The browser fires this after the page scripts ran; the shared counter waits for it.
  document.dispatchEvent(new Event("DOMContentLoaded"));
  navigated = [];
  window.HcmEmployeeForm.navigate = (url) => navigated.push(url);
  await window.HcmEmployeeForm.ready;
  await settle();
  return window.HcmEmployeeForm;
};

const control = (name) => document.getElementById(`hcm-${name}`);
// A date field keeps what it sends out of sight and shows the reader a box of its own.
const shownBox = (name) => control(name)._flatpickr?.altInput || control(name);
const type = async (name, text) => {
  const node = control(name);
  if (node.tagName === "SELECT" && text && ![...node.options].some((o) => o.value === text)) {
    node.appendChild(new Option(text, text));
  }
  if (node._flatpickr && text) node._flatpickr.setDate(text, false);
  node.value = text;
  window.jQuery(node).trigger("change");
  node.dispatchEvent(new Event("input", { bubbles: true }));
  await settle();
};
const click = async (selector) => { document.querySelector(selector).click(); await settle(); };
const stepTo = (key) => click(`#hcm-step-${key}-trigger`);
const atStep = () => window.HcmEmployeeForm.step();
const reviewValue = (name) => document.getElementById(`hcm-review-${name}`).textContent;
const noPermission = () => [sharedWords.NoViewPermission, sharedWords.AskManagerForPermission];
// The lines the reader sees one under the other.
const lines = (node) => [...node.querySelectorAll(":scope > .d-block")].map((line) => line.textContent);
const checks = (server) => server.asked.filter((r) => r.url.endsWith("/check")).length;
const mistype = async (name, text) => {
  const node = shownBox(name);
  node.focus();
  node.value = text;
  node.dispatchEvent(new Event("input", { bubbles: true }));
  node.blur();
  await settle();
};
const counter = () => document.querySelector("[data-required-tracker] .required-text").textContent;
const shown = (selector) => !document.querySelector(selector).classList.contains("d-none");
const messageKey = () => (shown("#hcm-form-message") ? document.getElementById("hcm-form-message").dataset.key : "");
// What the decision button was answered with is said under it, not at the top of the page.
const decisionBox = () => document.getElementById("hcm-decision-result");
const decisionKey = () => (decisionBox()?.querySelector(".alert") ? decisionBox().dataset.key : "");
const writes = (server) => server.asked.filter((r) => r.method !== "GET");

describe("hiring form", () => {
  /* The send button comes with a later delivery: until then no step says it sends. */
  it("calls the last step a review only, in seven languages", () => {
    const send = { tr: /gönder/i, en: /send|submit/i, fr: /envoy/i, es: /env[ií]/i, zh: /发送|提交/, ar: /رسل/, ru: /отправ/i };
    for (const [language, word] of Object.entries(send)) {
      const value = new RegExp('<data name="StepReviewText"[^>]*>\\s*<value>([^<]*)</value>')
        .exec(fs.readFileSync(path.join(webRoot, "Resources", "Views", "HCM", "Employees", `EmployeeDraftCreate.${language}.resx`), "utf8"))[1];
      expect(value.trim(), language).not.toBe("");
      expect(value, language).not.toMatch(word);
    }
  });

  it.each([
    [{ state: "ok", items: [] }, true],
    [{ state: "ok", items: [{ id: UNIT, name: "Üretim" }] }, false],
    [{ state: "unavailable", items: [] }, false],
    [{ state: "forbidden", items: [] }, false]
  ])("says that the company has no unit only when the list arrived and is empty (%j)", async (units, said) => {
    const server = service({ draft: { ...FULL, organizationUnitId: null, positionId: null }, answers: (method, url) => (url.endsWith("/options")
      ? ok({ units, positions: { state: "needsUnit", items: [] }, manager: { state: "none" } }) : null) });
    await mount(server, { draftId: ID });
    await stepTo("job");

    const box = document.querySelector("[data-manager-box]");
    expect(box.textContent.includes(words.NoUnitsYet)).toBe(said);
    expect(box.classList.contains("alert-warning")).toBe(said);
  });

  it("opens the last step of an empty form, lists ten missing fields as links and opens no draft (AC-18)", async () => {
    const server = service();
    const form = await mount(server);
    await click("#hcm-step-review-trigger");
    await until(() => document.querySelectorAll('[data-review="missing"] [data-goto-field]').length > 0);

    expect(document.querySelectorAll('[data-review="missing"] [data-goto-field]')).toHaveLength(10);
    expect(document.getElementById("hcm-check-result").textContent).toBe(words.ReviewNotReady);
    expect(writes(server)).toHaveLength(0);
    expect(document.getElementById("hcm-form-save").disabled).toBe(false);
    await click("#hcm-form-save");
    expect(messageKey()).toBe("NothingToSave");
    expect(writes(server)).toHaveLength(0);
    expect(form.draftId()).toBe("");
    await click('[data-goto-field="workEmail"]');
    expect(document.getElementById("hcm-step-person").classList.contains("active")).toBe(true);
  });

  it("counts 3 of 10, then 4 of 11 for a fixed term and 4 of 10 with the end date emptied (AC-19)", async () => {
    const server = service();
    const form = await mount(server);
    await type("legalFirstName", "Yapay");
    await type("legalLastName", "Aday");
    await type("workEmail", "is@example.test");
    expect(counter()).toBe("3 / 10");

    await type("contractType", "fixed-term");
    await settle();
    expect(counter()).toBe("4 / 11");
    await type("contractEndDate", "2027-12-31");
    expect(counter()).toBe("5 / 11");
    await form.save();
    expect(server.stored.draft.contractEndDate).toBe("2027-12-31");

    await type("contractType", "indefinite");
    expect(counter()).toBe("4 / 10");
    expect(control("contractEndDate").value).toBe("");
    expect(shown('[data-field="contractEndDate"]')).toBe(false);
    await form.save();
    expect(server.stored.draft.contractEndDate).toBeNull();
    // Going to another step changes nothing of the count: the other steps stay counted.
    await click("#hcm-step-job-trigger");
    await type("workMode", "full-time");
    expect(counter()).toBe("4 / 10");
    // The steps that are not on the screen stay counted: none of them is hidden with the class the counter skips.
    expect(document.querySelectorAll(".bs-stepper-content > .content.d-none")).toHaveLength(0);
  });

  it("brings back all seventeen fields of a saved draft, and an emptied field stays empty (AC-20)", async () => {
    const server = service({ draft: { ...FULL } });
    const form = await mount(server, { draftId: ID });
    await until(() => control("positionId").value === POSITION);
    const expected = { ...FULL };
    for (const name of ["legalEntityId", "plannedStartDate", "workerType", "legalFirstName", "legalMiddleName", "legalLastName",
      "dateOfBirth", "workEmail", "organizationUnitId", "positionId", "contractType", "contractEndDate", "workMode",
      "probationEndDate", "firstHireDate", "personalEmail", "mobilePhone"]) {
      expect([name, control(name).value]).toEqual([name, expected[name]]);
    }
    expect(Object.keys(form.changes())).toHaveLength(0);
    expect(writes(server)).toHaveLength(0);
    expect(control("legalEntityId").selectedOptions[0].textContent).toBe("Deneme A.Ş.");
    expect(document.getElementById("hcm-manager").textContent).toBe(words.ManagerFound.replace("{0}", "Deneme Yönetici"));

    await type("legalMiddleName", "");
    await click("#hcm-form-save");
    const patch = server.asked.filter((r) => r.method === "PATCH").pop();
    expect(Object.keys(patch.body).sort()).toEqual(["idempotencyKey", "legalMiddleName"]);
    expect(patch.body.legalMiddleName).toBeNull();
    expect(patch.headers["If-Match"]).toBe("\"1\"");
    expect(patch.headers.RequestVerificationToken).toBe("token-1");

    const again = await mount(server, { draftId: ID });
    expect(control("legalMiddleName").value).toBe("");
    expect(again.draftId()).toBe(ID);
  });

  it("creates one draft for two quick clicks, then edits it, and puts its address in the bar", async () => {
    const server = service();
    await mount(server);
    await type("legalFirstName", "Yapay");
    document.getElementById("hcm-form-save").click();
    document.getElementById("hcm-form-save").click();
    await until(() => window.showToast.mock.calls.length > 0);
    await settle();

    expect(server.stored.created).toBe(1);
    expect(server.asked.filter((r) => r.method === "PATCH")).toHaveLength(1);
    expect(window.location.pathname).toBe(`/HCM/Employees/Edit/${ID}`);
    expect(window.location.search).toBe("");
    expect(window.localStorage.length).toBe(0);
    expect(shown('#hcm-form-actions [data-action="cancel-draft"]')).toBe(true);
  });

  it.each([[true, "ReviewReady"], [false, "ReviewNotReady"]])(
    "says under the result (ready: %s) that the draft can be saved and sending for approval is closed", async (isReady, result) => {
      await mount(service({ draft: { ...FULL }, answers: (method, url) => (url.endsWith("/check") ? ok({ ...ready, ready: isReady }) : null) }),
        { draftId: ID });
      await click("#hcm-step-review-trigger");
      await until(() => document.getElementById("hcm-check-result").textContent === words[result]);

      const line = document.querySelector('[data-review="status"] #hcm-check-result + [data-review="send-closed"]');
      expect(line.textContent.trim()).toBe("SendForApprovalClosed");
      for (let at = line; at && at.id !== "hcm-employee-form-page"; at = at.parentElement) {
        expect([at.classList.contains("d-none"), at.hidden]).toEqual([false, false]);
      }
      // The screen says what is so now and promises nothing: no word for "later" or "soon".
      const promise = { tr: /sonra|yakında/i, en: /later|soon/i, fr: /plus tard|bientôt/i, es: /más adelante|más tarde|pronto|luego/i,
        zh: /以后|稍后|即将/, ar: /لاحق|قريب/, ru: /позже|скоро/i };
      for (const language of languages) {
        expect(resx(language).SendForApprovalClosed, language).toMatch(/\S/);
        expect(resx(language).SendForApprovalClosed, language).not.toMatch(promise[language]);
      }
    });

  it("saves before the last step only when something changed, and keeps the check result apart from the save message", async () => {
    const server = service({ draft: { ...FULL } });
    await mount(server, { draftId: ID });
    await click("#hcm-step-review-trigger");
    await until(() => document.getElementById("hcm-check-result").textContent === words.ReviewReady);
    expect(writes(server)).toHaveLength(0);

    await click("#hcm-step-person-trigger");
    await type("legalLastName", "Yeni");
    await click("#hcm-step-review-trigger");
    await until(() => messageKey() === "DraftSaved" && checks(server) === 3);
    await settle();
    expect(document.getElementById("hcm-check-result").textContent).toBe(words.ReviewReady);
    expect(document.getElementById("hcm-review-legalLastName").textContent).toBe("Yeni");

    // A save on the last step says so in the message of the form and leaves the result of the check alone.
    await type("legalLastName", "Son");
    await click("#hcm-form-save");
    await until(() => server.asked.filter((r) => r.method === "PATCH").length === 2);
    await settle();
    expect(window.showToast).toHaveBeenLastCalledWith(words.DraftSaved, "success");
    expect(messageKey()).toBe("");
    expect(document.getElementById("hcm-check-result").textContent).toBe(words.ReviewReady);
  });

  it("shows the company found by name from a list answer, without lifecycle codes (Ek-8, Ek-9)", async () => {
    const server = service();
    const form = await mount(server);
    const found = await form.searchCompanies("dene");
    expect(found).toEqual([{ id: COMPANY, text: "Deneme A.Ş." }]);
    window.jQuery(control("legalEntityId")).select2("open");
    await until(() => [...document.querySelectorAll(".select2-results__option")].some((o) => o.textContent === "Deneme A.Ş."), 6000);
    const choice = [...document.querySelectorAll(".select2-results__option")].find((o) => o.textContent === "Deneme A.Ş.");
    window.jQuery(choice).trigger("mouseup");
    await settle();
    expect(control("legalEntityId").value).toBe(COMPANY);
    expect(document.body.textContent).not.toMatch(/ACTIVE|DRAFT\b/);
    expect(JSON.stringify(words)).not.toMatch(/tenant/i);
  });

  it("names the missing permission in place of each list, and stops waiting (AC-57)", async () => {
    const cases = [
      ["organizationUnitId", { units: { state: "forbidden", items: [], permission: "platform.organization-units.read" }, positions: { state: "needsUnit", items: [] } }, "platform.organization-units.read"],
      ["positionId", { units: { state: "ok", items: [{ id: UNIT, name: "Üretim" }] }, positions: { state: "forbidden", items: [], permission: "platform.positions.read" } }, "platform.positions.read"],
      ["positionId", { units: { state: "ok", items: [{ id: UNIT, name: "Üretim" }] }, positions: { state: "forbidden", items: [], permission: "platform.position-assignments.read" } }, "platform.position-assignments.read"]
    ];
    for (const [field, lists, permission] of cases) {
      const server = service({
        draft: { ...FULL },
        answers: (method, url) => (url.endsWith("/options") ? ok({ ...lists, manager: { state: "none" } }) : null)
      });
      await mount(server, { draftId: ID });
      const wrapper = document.querySelector(`[data-field="${field}"]`);
      await until(() => wrapper.querySelector("[data-note]").textContent !== "");
      expect(lines(wrapper.querySelector("[data-note]"))).toEqual(noPermission());
      expect(document.body.textContent).not.toContain(permission);
      expect(wrapper.querySelector("[data-control]").classList.contains("d-none")).toBe(true);
    }

    for (const server of [service(), service({ draft: { ...FULL }, answers: (m, url) => (url.includes("/reference-api/") ? failed(403) : null) })]) {
      const held = server.stored.draft.legalEntityId !== null;
      await mount(server, held ? { draftId: ID } : { canReadCompanies: false });
      const wrapper = document.querySelector('[data-field="legalEntityId"]');
      await until(() => wrapper.querySelector("[data-note]").textContent !== "");
      expect(lines(wrapper.querySelector("[data-note]"))).toEqual(noPermission());
      expect(document.body.textContent).not.toContain("mdm.legal-entities.read");
      expect(wrapper.querySelector("[data-control]").classList.contains("d-none")).toBe(true);
    }
  });

  it("does not go on asking for a company that is chosen when the first save is refused", async () => {
    const server = service({ answers: (method) => (method === "PATCH" ? failed(400, "HCM_VALIDATION", { fields: ["legalFirstName"] }) : null) });
    await mount(server);
    const note = () => document.querySelector('[data-field="organizationUnitId"] [data-note]').textContent;
    expect(note()).toBe(words.NeedsCompany);

    await type("legalEntityId", COMPANY);
    await type("legalFirstName", "1");
    await click("#hcm-step-job-trigger");

    await until(() => writes(server).some((request) => request.method === "PATCH"));
    await settle();
    expect(note()).toBe("");
  });

  it("removes a choice that no longer fits, says so, and does not let a late answer bring it back", async () => {
    let slow;
    let calls = 0;
    const server = service({
      draft: { ...FULL },
      answers: (method, url) => {
        if (!url.endsWith("/options")) return null;
        calls += 1;
        if (calls === 1) return new Promise((resolve) => { slow = resolve; });
        return ok({ units: { state: "ok", items: [] }, positions: { state: "needsUnit", items: [] }, manager: { state: "none" } });
      }
    });
    const mounting = mount(server, { draftId: ID });
    await until(() => calls === 1);
    await type("plannedStartDate", "2027-04-01");
    await until(() => calls === 2);
    await settle();
    slow(ok({ units: { state: "ok", items: [{ id: UNIT, name: "Üretim" }] }, positions: { state: "ok", items: [{ id: POSITION, name: "Uzman" }] }, manager: { state: "ok", name: "Geç Gelen" } }));
    await mounting;
    await settle();

    expect(control("organizationUnitId").value).toBe("");
    expect(control("positionId").value).toBe("");
    expect(document.querySelector('[data-field="organizationUnitId"] [data-note]').textContent).toContain(words.SelectionRemoved.split("{0}")[0]);
    expect(document.getElementById("hcm-manager").textContent).not.toContain("Geç Gelen");
  });

  // The review card of the form says the same two things: nothing entered without a position, no manager with one.
  it.each([[null, "NotEntered"], [POSITION, "ManagerNone"]])(
    "says on the review card that there is no manager only where a position is chosen (position %s)", async (positionId, word) => {
      await mount(service({ draft: { ...FULL, positionId },
        answers: (method, url) => (url.endsWith("/options") ? ok({ units: { state: "ok", items: [{ id: UNIT, name: "Üretim" }] },
          positions: { state: "ok", items: [{ id: POSITION, name: "Uzman" }] }, manager: { state: "none" } }) : null) }), { draftId: ID });
      await click("#hcm-step-review-trigger");
      await until(() => document.getElementById("hcm-check-result").textContent !== "");
      expect(document.getElementById("hcm-review-manager").textContent).toBe(words[word]);
    });

  it("shows the manager of the position in the summary of the last step", async () => {
    await mount(service({ draft: { ...FULL } }), { draftId: ID });
    await click("#hcm-step-review-trigger");
    await until(() => reviewValue("manager") !== "NotEntered");
    expect(reviewValue("manager")).toBe("Deneme Yönetici");
    const field = document.getElementById("hcm-review-manager").closest(".backbone-preview-field");
    expect(field.querySelector(".backbone-preview-label").textContent).toBe("Manager");
  });

  it("locks what a same-person decision locks and says the birth date is on record (AC-22)", async () => {
    const server = service({ draft: { ...FULL, dateOfBirth: null, nameLocked: true, dateOfBirthLocked: true, dateOfBirthOnRecord: true } });
    const form = await mount(server, { draftId: ID });
    expect(control("legalFirstName").readOnly).toBe(true);
    expect(control("legalMiddleName").readOnly).toBe(true);
    expect(control("legalLastName").readOnly).toBe(true);
    expect(control("dateOfBirth").disabled).toBe(true);
    expect(shown('[data-field="dateOfBirth"]')).toBe(false);
    expect(shown("[data-birth-date-on-record]")).toBe(true);
    control("legalLastName").value = "Elle";
    expect(form.changes()).toEqual({});
    await click("#hcm-step-review-trigger");
    await until(() => reviewValue("dateOfBirth") !== "NotEntered");
    expect(document.getElementById("hcm-review-dateOfBirth").textContent).toBe(words.DateOfBirthOnRecord);
  });

  it("does not send a date of birth it was not given, also when nothing locks it", async () => {
    const server = service({ draft: { ...FULL, dateOfBirth: null, dateOfBirthOnRecord: true } });
    const form = await mount(server, { draftId: ID });
    control("dateOfBirth").value = "1999-01-01";
    expect(form.changes()).toEqual({});
  });

  // The service offers only what is free: a saved choice can be missing from the list without having been given up.
  const offering = (units, positions) => (method, url) => (url.endsWith("/options")
    ? ok({ units: { state: "ok", items: units }, positions: { state: "ok", items: positions }, manager: { state: "none" } }) : null);

  it("keeps a saved position that is no longer offered and sends nothing about it", async () => {
    const server = service({ draft: { ...FULL }, answers: offering([{ id: UNIT, name: "Üretim" }], []) });
    const form = await mount(server, { draftId: ID });
    expect(control("positionId").value).toBe(POSITION);
    expect(control("positionId").selectedOptions[0].textContent).toBe(words.NameUnavailable);
    await click("#hcm-step-review-trigger");
    await settle();
    expect(form.changes()).toEqual({});
    expect(writes(server)).toHaveLength(0);
    expect(server.stored.draft.positionId).toBe(POSITION);
  });

  it("shows the name of a saved position that is no longer offered, when the service gives it", async () => {
    for (const [selected, text] of [
      [{ id: POSITION, name: "Kayıtlı uzman" }, "Kayıtlı uzman"],
      [{ id: "77777777-0000-4000-8000-000000000007", name: "Başka kayıt" }, words.NameUnavailable]
    ]) {
      const server = service({
        draft: { ...FULL },
        answers: (method, url) => (url.endsWith("/options")
          ? ok({ units: { state: "ok", items: [{ id: UNIT, name: "Üretim" }] }, positions: { state: "ok", items: [], selected }, manager: { state: "none" } })
          : null)
      });
      await mount(server, { draftId: ID });
      expect(control("positionId").value).toBe(POSITION);
      expect(control("positionId").selectedOptions[0].textContent).toBe(text);
      await click("#hcm-step-review-trigger");
      await until(() => reviewValue("positionId") !== "NotEntered");
      expect(document.getElementById("hcm-review-positionId").textContent).toBe(text);
      expect(writes(server)).toHaveLength(0);
    }
  });

  it("keeps a saved unit that is no longer offered, and drops the position when the unit is changed", async () => {
    const other = "55555555-0000-4000-8000-000000000005";
    const server = service({ draft: { ...FULL }, answers: offering([{ id: other, name: "Depo" }], []) });
    const form = await mount(server, { draftId: ID });
    expect(control("organizationUnitId").value).toBe(UNIT);
    expect(control("positionId").value).toBe(POSITION);
    await type("organizationUnitId", other);
    await until(() => control("positionId").value === "");
    expect(form.changes()).toEqual({ positionId: null });
  });


  it("does not send a date that was typed wrong, keeps the mark and does not call the draft saved", async () => {
    const server = service({ draft: { ...FULL } });
    const form = await mount(server, { draftId: ID });
    await mistype("dateOfBirth", "31.02.abc");
    expect(shownBox("dateOfBirth").classList.contains("is-invalid")).toBe(true);
    await click("#hcm-form-save");
    expect(writes(server)).toHaveLength(0);
    expect(messageKey()).toBe("ValidationFailed");
    await type("mobilePhone", "+90 555 111 11 11");
    await click("#hcm-form-save");
    const patch = writes(server).pop();
    expect(patch.body).not.toHaveProperty("dateOfBirth");
    expect(server.stored.draft.dateOfBirth).toBe(FULL.dateOfBirth);
    expect(shownBox("dateOfBirth").classList.contains("is-invalid")).toBe(true);
    expect(messageKey()).toBe("ValidationFailed");
    expect(form.changes()).toEqual({});
  });

  it("does not call a draft saved by a step change while a date stands refused", async () => {
    const server = service({ draft: { ...FULL } });
    const form = await mount(server, { draftId: ID });
    await mistype("dateOfBirth", "abc");
    await type("mobilePhone", "+90 555 222 22 22");
    await form.save();
    expect(server.stored.draft.mobilePhone).toBe("+90 555 222 22 22");
    expect(messageKey()).toBe("ValidationFailed");
  });

  it("keeps the mark of a wrong date when there was no date to begin with", async () => {
    const server = service({ draft: { ...FULL, dateOfBirth: null } });
    await mount(server, { draftId: ID });
    await mistype("dateOfBirth", "abc");
    await type("mobilePhone", "+90 555 111 11 11");
    await click("#hcm-form-save");
    expect(shownBox("dateOfBirth").classList.contains("is-invalid")).toBe(true);
  });

  it("still sends a date that the user emptied on purpose", async () => {
    const server = service({ draft: { ...FULL } });
    await mount(server, { draftId: ID });
    await mistype("dateOfBirth", "");
    await click("#hcm-form-save");
    expect(writes(server).pop().body.dateOfBirth).toBe(null);
  });

  const candidates = [
    { key: "c1", type: "employee", fullName: "<b>Eski</b> Çalışan", employeeNumber: "E-1", organizationUnit: { state: "ok", name: "Üretim" }, status: "Cancelled", reasons: ["sameEmail"], selectable: true },
    { key: "c2", type: "request", fullName: "Açık İstek", employeeNumber: null, organizationUnit: { state: "none" }, status: "Draft", reasons: ["sameNameAndBirthDate"], selectable: false },
    { key: "c3", type: "directory", fullName: "Dizin Kişisi", employeeNumber: null, organizationUnit: { state: "forbidden" }, status: "Inactive", reasons: ["sameNameInDirectory"], selectable: true }
  ];
  const required = { ...ready, ready: false, candidates, decision: { state: "required" } };

  it("shows the candidates with words and sends the decision with what was on the screen", async () => {
    let decided = null;
    const server = service({
      draft: { ...FULL },
      answers: (method, url, body, stored) => {
        if (url.endsWith("/check")) return ok(decided ? { ...ready, candidates, decision: { state: "samePerson", candidateKey: "c1" } } : required);
        if (url.endsWith("/similar-person-decision")) {
          decided = body;
          stored.draft = { ...stored.draft, legalFirstName: "Eski", nameLocked: true, eTag: "\"2\"", version: 2 };
          return ok({ draft: stored.draft, candidates: null });
        }
        return null;
      }
    });
    await mount(server, { draftId: ID });
    await click("#hcm-step-review-trigger");
    await until(() => document.querySelectorAll('input[name="hcm-candidate"]').length === 4);

    const block = document.querySelector('[data-review="candidates"]');
    expect(block.textContent).toContain("<b>Eski</b> Çalışan");
    expect(block.querySelector("b")).toBeNull();
    for (const text of [words.CandidateEmployee, words.StatusCancelled, words.MatchSameEmail, words.BadgeOpenRequest, words.StatusInactive, words.CandidateDifferent]) {
      expect(block.textContent).toContain(text);
    }
    expect(block.textContent).not.toMatch(/sameEmail|sameNameAndBirthDate|employee|directory|Cancelled|Inactive/);
    expect(document.querySelector('input[value="c2"]').disabled).toBe(false);
    const region = decisionBox();
    expect(region.getAttribute("role")).toBe("status");
    expect(region.getAttribute("aria-live")).toBe("polite");
    // The live region is in the page and empty before anything is said in it, so a screen reader hears the answer.
    expect(region.textContent.trim()).toBe("");
    expect(document.querySelector('[data-action="decide"]').compareDocumentPosition(region) & Node.DOCUMENT_POSITION_FOLLOWING).toBeTruthy();
    await click('[data-action="decide"]');
    expect(decisionKey()).toBe("ChooseCandidate");
    expect(messageKey()).toBe("");
    const choice = document.querySelector('input[value="c1"]');
    choice.checked = true;
    choice.dispatchEvent(new Event("change", { bubbles: true }));
    expect(decisionKey()).toBe("");
    await click('[data-action="decide"]');
    await until(() => decisionKey() === "DecisionSaved");
    expect(decisionBox()).toBe(region);
    expect(region.textContent.trim()).toBe(words.DecisionSaved);
    expect(messageKey()).toBe("");
    await click("#hcm-step-person-trigger");
    await click("#hcm-step-review-trigger");
    await until(() => decisionKey() === "");

    // The decision is made on the version that was read.
    expect(server.asked.find((r) => r.url.endsWith("/similar-person-decision")).headers["If-Match"]).toBe("\"1\"");
    expect(decided.decision).toBe("SamePerson");
    expect(decided.candidateKey).toBe("c1");
    expect(decided.seenCandidateKeys).toEqual(["c1", "c2", "c3"]);
    expect(control("legalFirstName").value).toBe("Eski");
    expect(control("legalFirstName").readOnly).toBe(true);
    expect(block.querySelector("[data-decision-state]").textContent).toBe(words.DecisionSamePersonState);
  });

  it("shows a temporary and a permanent search limit, and offers no decision over the limit (AC-21)", async () => {
    for (const [search, text] of [
      [{ state: "temporary" }, words.SearchTemporary],
      [{ state: "limitExceeded", limit: 1000, scope: "directory" }, words.SearchLimitExceeded.replace("{0}", "1000")],
      [{ state: "limitExceeded", limit: 1000, scope: "records" }, words.SearchLimitRecords?.replace("{0}", "1000")]
    ]) {
      const server = service({ draft: { ...FULL }, answers: (m, url) => (url.endsWith("/check") ? ok({ ...required, search }) : null) });
      await mount(server, { draftId: ID });
      await click("#hcm-step-review-trigger");
      await until(() => shown('[data-review="search"]'));
      expect(document.querySelector('[data-review="search"]').textContent).toBe(text);
      expect(shown('[data-action="decide"]')).toBe(search.state !== "limitExceeded");
    }
  });

  it("says the directory's limit and the records' limit apart, with the sentences of the rule", () => {
    expect(words.SearchLimitExceeded).toBe("Rehberde bu adla {0}'den çok kayıt var, denetim tamamlanamadı. Taslağınız kayıtlı. Destek ekibine bildirildi; sınır yükseltilince yeniden denetleyin.");
    expect(words.SearchTemporary).toBe("Benzer kişi denetimi şu an yapılamadı. Taslağınız kayıtlı, biraz sonra yeniden deneyin.");
    expect(words.SearchLimitRecords).toBeTruthy();
    expect(words.SearchLimitRecords).not.toContain("Rehber");
    expect(words.PersonSearchLimit).not.toContain("Yöneticinize");
  });

  it("locks the decision button while the answer is on its way and keeps what is typed meanwhile", async () => {
    let answer;
    let posts = 0;
    const server = service({
      draft: { ...FULL },
      answers: (method, url, body, stored) => {
        if (url.endsWith("/check")) return ok(required);
        if (!url.endsWith("/similar-person-decision")) return null;
        posts += 1;
        return new Promise((resolve) => {
          answer = () => {
            stored.draft = { ...stored.draft, similarPersonDecision: "DifferentPerson", version: 2, eTag: "\"2\"" };
            resolve(ok({ draft: stored.draft, candidates: null }));
          };
        });
      }
    });
    await mount(server, { draftId: ID });
    await click("#hcm-step-review-trigger");
    await until(() => document.querySelector('input[value=""]') !== null);
    document.querySelector('input[value=""]').checked = true;
    const button = document.querySelector('[data-action="decide"]');
    button.click();
    await until(() => posts === 1);
    expect(button.disabled).toBe(true);
    button.click();
    await type("legalLastName", "Beklerken yazılan");
    answer();
    await until(() => !button.disabled);
    await settle();
    expect(posts).toBe(1);
    expect(control("legalLastName").value).toBe("Beklerken yazılan");
    expect(server.stored.draft.legalLastName).toBe("Beklerken yazılan");
  });

  it("sends a save that is asked for during a decision only after it, on the version the decision made", async () => {
    let answer;
    const server = service({
      draft: { ...FULL },
      answers: (method, url, body, stored) => {
        if (url.endsWith("/check")) return ok(required);
        if (!url.endsWith("/similar-person-decision")) return null;
        return new Promise((resolve) => {
          answer = () => {
            stored.draft = { ...stored.draft, similarPersonDecision: "DifferentPerson", version: 2, eTag: "\"2\"" };
            resolve(ok({ draft: stored.draft, candidates: null }));
          };
        });
      }
    });
    await mount(server, { draftId: ID });
    await click("#hcm-step-review-trigger");
    await until(() => document.querySelector('input[value=""]') !== null);
    document.querySelector('input[value=""]').checked = true;
    document.querySelector('[data-action="decide"]').click();
    await until(() => !!answer);
    await type("legalLastName", "Sırada bekleyen");
    await click("#hcm-form-save");
    const patches = () => server.asked.filter((r) => r.method === "PATCH");
    expect(patches()).toHaveLength(0);
    answer();
    await until(() => patches().length === 1);
    await settle();
    expect(patches()[0].headers["If-Match"]).toBe("\"2\"");
    expect(server.stored.draft.legalLastName).toBe("Sırada bekleyen");
  });

  it("says at the decision button that the save before it failed, and offers the reload there", async () => {
    let gets = 0;
    const server = service({
      draft: { ...FULL },
      answers: (method, url) => {
        if (url.endsWith("/check")) return ok(required);
        if (method === "GET" && url.includes("/drafts/api/") && !url.endsWith("/options")) gets += 1;
        return method === "PATCH" ? failed(409, "HCM_CONFLICT") : null;
      }
    });
    await mount(server, { draftId: ID });
    await click("#hcm-step-review-trigger");
    await until(() => document.querySelector('input[value="c1"]') !== null);
    control("legalLastName").value = "Yazılan";
    document.querySelector('input[value="c1"]').checked = true;
    await click('[data-action="decide"]');
    await until(() => decisionKey() === "DraftChangedReload");
    expect(messageKey()).toBe("");
    expect(writes(server).some((r) => r.url.endsWith("/similar-person-decision"))).toBe(false);
    const reload = decisionBox().querySelector('[data-action="reload"]');
    expect(reload.textContent).toBe(document.querySelector('#hcm-form-message [data-action="reload"]').textContent);
    window.Swal.fire.mockImplementation(async () => ({ isConfirmed: true }));
    const before = gets;
    reload.click();
    await until(() => gets > before);
    expect(decisionKey()).toBe("");
  });

  it("shows a date in the field and in the review as the profile writes it, and sends year-month-day", async () => {
    const server = service({ draft: { ...FULL } });
    await mount(server, { draftId: ID });
    expect(shownBox("dateOfBirth").value).toBe("05.12.1990");
    expect(control("dateOfBirth").value).toBe("1990-12-05");
    await click("#hcm-step-review-trigger");
    await until(() => reviewValue("dateOfBirth") !== "NotEntered");
    expect(document.getElementById("hcm-review-dateOfBirth").textContent).toBe(window.HcmEmployeeUi.formatDate("1990-12-05"));

    await mistype("dateOfBirth", "07.03.1991");
    expect(shownBox("dateOfBirth").classList.contains("is-invalid")).toBe(false);
    expect(control("dateOfBirth").value).toBe("1991-03-07");
    await click("#hcm-form-save");
    expect(writes(server).filter((r) => r.method === "PATCH").pop().body.dateOfBirth).toBe("1991-03-07");
  });

  it.each(languages)("writes and reads a date in the page's language (%s)", async (language) => {
    const server = service({ draft: { ...FULL } });
    await mount(server, { draftId: ID, language });
    const written = window.HcmEmployeeUi.formatDate("1990-12-05");
    expect([language, shownBox("dateOfBirth").value]).toEqual([language, written]);
    // A person does not type the marks a right-to-left date carries.
    const typed = window.HcmEmployeeUi.formatDate("1991-03-07").replace(/[\u200E\u200F\u061C]/g, "");
    await mistype("dateOfBirth", typed);
    expect([language, control("dateOfBirth").value]).toEqual([language, "1991-03-07"]);
    expect([language, shownBox("dateOfBirth").value]).toEqual([language, window.HcmEmployeeUi.formatDate("1991-03-07")]);
    await mistype("dateOfBirth", "31.02.1991");
    expect([language, control("dateOfBirth").value]).toEqual([language, ""]);
  });

  // Every month and day length, with and without leading zeros, as a person types them: without the unseen marks.
  it.each(languages)("reads every typed date of the year's last months and dates without leading zeros (%s)", async (language) => {
    await mount(service({ draft: { ...FULL } }), { draftId: ID, language });
    const box = control("dateOfBirth")._flatpickr;
    const dates = ["1990-10-01", "1990-10-31", "1990-11-07", "1990-11-30", "1990-12-05", "1990-12-25", "1991-03-07", "1991-07-10"];
    for (const date of dates) {
      const typed = window.HcmEmployeeUi.formatDate(date).replace(/[\u200E\u200F\u061C]/g, "");
      for (const text of [typed, typed.replace(/\b0(\d)\b/g, "$1")]) {
        box.clear();
        await mistype("dateOfBirth", text);
        expect([language, text, control("dateOfBirth").value]).toEqual([language, text, date]);
        expect(shownBox("dateOfBirth").value).toBe(window.HcmEmployeeUi.formatDate(date));
        expect(shownBox("dateOfBirth").classList.contains("is-invalid")).toBe(false);
      }
    }
    // A day that does not exist is still no date, also in those months.
    const wrong = window.HcmEmployeeUi.formatDate("1990-11-30").replace(/[\u200E\u200F\u061C]/g, "").replace("30", "31");
    await mistype("dateOfBirth", wrong);
    expect([language, control("dateOfBirth").value]).toEqual([language, ""]);
  });

  it("gives the box the reader types in the label, the lock and the focus", async () => {
    const server = service({ draft: { ...FULL, nameLocked: true, dateOfBirthLocked: true } });
    await mount(server, { draftId: ID });
    for (const name of ["plannedStartDate", "dateOfBirth", "contractEndDate"]) {
      const box = shownBox(name);
      expect(box).not.toBe(control(name));
      expect(document.querySelector(`label[for="${box.id}"]`)).not.toBeNull();
      expect(document.querySelectorAll(`[id="${box.id}"]`)).toHaveLength(1);
    }
    expect(shownBox("dateOfBirth").disabled).toBe(true);
    expect(shownBox("plannedStartDate").disabled).toBe(false);
    // A phone would otherwise put its own date input in the field's place, with its own writing.
    expect(control("dateOfBirth")._flatpickr.config.disableMobile).toBe(true);
  });

  /* A failed reading is not a request the reader made: the shared sentence says it. */
  it.each([[`/drafts/api/${ID}`], [`/drafts/api/${ID}/check`]])("says the shared sentence when reading %s fails", async (address) => {
    const server = service({ draft: { ...FULL }, answers: (method, url) => (url.endsWith(address) ? failed(500, "HCM_UNEXPECTED") : null) });
    await mount(server, { draftId: ID });
    if (address.endsWith("/check")) await stepTo("review");

    await until(() => messageKey() === "ErrorOccurred");
    expect(document.querySelector("#hcm-form-message [data-message]").textContent).toBe(sharedWords.ErrorOccurred);
    expect(read("Views", "HCM", "Employees", "_FormL10n.cshtml")).toContain('ErrorOccurred = SharedLocalizer["ErrorOccurred"].Value');
  });

  it("answers a reply that cannot be read with a message and nothing else", async () => {
    const targets = {
      PATCH: (method) => method === "PATCH",
      decision: (method, url) => url.endsWith("/similar-person-decision"),
      cancel: (method, url) => url.endsWith("/cancel")
    };
    for (const text of ["<html>proxy page</html>", "{}"]) {
      for (const [failing, matches] of Object.entries(targets)) {
        // A cancellation has nothing to read back, so only an unreadable reply stops it.
        if (failing === "cancel" && text === "{}") continue;
        const server = service({ draft: { ...FULL }, answers: (method, url) => (url.endsWith("/check") ? ok(required) : null) });
        const real = server.answer;
        server.answer = async (method, url, body, headers) => (matches(method, url)
          ? { status: 200, text }
          : real(method, url, body, headers));
        const form = await mount(server, { draftId: ID, swal: async () => ({ isConfirmed: true, value: "Yanlış kişi" }) });
        if (failing === "PATCH") {
          await type("legalLastName", "Yeni");
          await expect(form.save()).resolves.toBe("stayed");
        } else if (failing === "decision") {
          await click("#hcm-step-review-trigger");
          await until(() => document.querySelector('input[value=""]') !== null);
          document.querySelector('input[value=""]').checked = true;
          await click('[data-action="decide"]');
        } else {
          await click('#hcm-form-actions [data-action="cancel-draft"]');
          await settle();
          expect(navigated).toEqual([]);
        }
        expect(failing === "decision" ? decisionKey() : messageKey(), `${failing} ${text}`).toBe("RequestFailed");
      }
    }
  });

  it("offers to leave the rest for later and go to the review, on each step before it", async () => {
    await mount(service());
    const buttons = [...document.querySelectorAll('#hcmEmployeeForm [data-step-move="review"][data-skip]')];
    expect(buttons.map((button) => button.textContent.trim())).toEqual(["SkipToReview"]);
    expect(buttons[0].closest(".bs-stepper-content > .content")).toBeNull();
    await click("#hcm-step-job-trigger");
    expect(shown("[data-skip]")).toBe(true);
    await click("[data-skip]");
    await until(() => document.getElementById("hcm-check-result").textContent === words.ReviewNotReady);
    expect(shown("[data-skip]")).toBe(false);
    await click("#hcm-step-person-trigger");
    expect(shown("[data-skip]")).toBe(true);
  });

  it("calls the review step by one name on the French button and on the step", () => {
    const french = resx("fr");
    expect(french.SkipToReview.toLowerCase()).toContain(french.StepReview.toLowerCase());
  });

  /* A test cannot lay a page out. The theme asks 18rem of the list of a `vertical` stepper, which is more than
     its column has: the list is a column by utility classes instead. The widths are for a browser to measure. */
  it("keeps the step list inside its card: numbers at one edge, long names on a second line", () => {
    for (const open of [false, true]) {
      const holder = document.createElement("div");
      holder.innerHTML = markup("", open);
      const stepper = holder.querySelector("#hcm-form-stepper");
      expect(stepper.classList.contains("bs-stepper")).toBe(true);
      expect(stepper.classList.contains("vertical")).toBe(false);
      expect([...holder.querySelector(".bs-stepper-header").classList]).toEqual(expect.arrayContaining(["flex-lg-column", "m-0", "w-100"]));
      for (const trigger of holder.querySelectorAll(".step-trigger")) {
        expect([...trigger.classList]).toEqual(expect.arrayContaining(["justify-content-start", "text-start", "text-wrap"]));
      }
      for (const label of holder.querySelectorAll(".bs-stepper-label")) expect(label.classList.contains("text-wrap")).toBe(true);
    }
    for (const page of ["Create.cshtml", "Edit.cshtml"]) expect(view(page)).not.toContain("assets/css/HCM/");
  });

  it("keeps a made decision in sight when no candidate is left, so that it can be taken back", async () => {
    let decided = null;
    const server = service({
      draft: { ...FULL, nameLocked: true },
      answers: (method, url, body, stored) => {
        if (url.endsWith("/check")) return ok(decided ? ready : { ...ready, decision: { state: "samePerson", candidateKey: "c1" } });
        if (!url.endsWith("/similar-person-decision")) return null;
        decided = body;
        stored.draft = { ...stored.draft, nameLocked: false, version: 2, eTag: "\"2\"" };
        return ok({ draft: stored.draft, candidates: null });
      }
    });
    await mount(server, { draftId: ID });
    await click("#hcm-step-review-trigger");
    await until(() => shown('[data-review="candidates"]'));
    const block = document.querySelector('[data-review="candidates"]');
    expect(block.querySelector("[data-decision-state]").textContent).toBe(words.DecisionSamePersonState);
    document.querySelector('input[value=""]').checked = true;
    await click('[data-action="decide"]');
    await until(() => decisionKey() === "DecisionSaved");
    expect(decided).toMatchObject({ decision: "DifferentPerson", candidateKey: null, seenCandidateKeys: [] });
    expect(control("legalFirstName").readOnly).toBe(false);
  });

  it("marks the fields the service refused until they are changed", async () => {
    const server = service({
      draft: { ...FULL },
      answers: (method) => (method === "PATCH" ? failed(400, "First name may not hold this.", { fields: ["legalFirstName", "workEmail"] }) : null)
    });
    await mount(server, { draftId: ID });
    await type("legalFirstName", "Yapay 2");
    await click("#hcm-form-save");
    expect(messageKey()).toBe("ValidationFailed");
    for (const name of ["legalFirstName", "workEmail"]) {
      expect(control(name).classList.contains("is-invalid")).toBe(true);
      expect(control(name).getAttribute("aria-invalid")).toBe("true");
    }
    expect(control("legalLastName").classList.contains("is-invalid")).toBe(false);
    await type("legalFirstName", "Yapay");
    expect(control("legalFirstName").classList.contains("is-invalid")).toBe(false);
    expect(control("legalFirstName").hasAttribute("aria-invalid")).toBe(false);
    expect(control("workEmail").classList.contains("is-invalid")).toBe(true);
  });

  it("announces the count of the required fields and names the group of the candidates", async () => {
    const server = service({ draft: { ...FULL }, answers: (m, url) => (url.endsWith("/check") ? ok(required) : null) });
    await mount(server, { draftId: ID });
    expect(document.querySelector("[data-required-tracker]").closest("[aria-live]")?.getAttribute("aria-live")).toBe("polite");
    await click("#hcm-step-review-trigger");
    await until(() => document.querySelector('input[name="hcm-candidate"]') !== null);
    const group = document.querySelector('input[name="hcm-candidate"]').closest('[role="radiogroup"]');
    expect(document.getElementById(group?.getAttribute("aria-labelledby"))?.textContent.trim()).toBe("CandidatesTitle");
  });

  it("says why it is not ready: missing, wrong and unread", async () => {
    const answer = {
      ...ready, ready: false,
      missing: [{ field: "workEmail", step: 1 }],
      errors: [{ field: "contractEndDate", step: 2, reason: "beforeStart" }],
      dependencies: [{ name: "timeZone", state: "unavailable" }, { name: "positions", state: "forbidden", permission: "platform.positions.read" }]
    };
    const server = service({ draft: { ...FULL }, answers: (m, url) => (url.endsWith("/check") ? ok(answer) : null) });
    await mount(server, { draftId: ID });
    await click("#hcm-step-review-trigger");
    await until(() => shown('[data-review="errors"]'));
    expect(document.querySelector('[data-review="errors"]').textContent).toContain(`${words.ContractEndDate}: ${words.Reason_beforeStart}`);
    expect(document.querySelector('[data-review="dependencies"]').textContent).toContain(`${words.Dependency_timeZone}: ${words.CheckUnreachable}`);
    // An unread check is not the reader's own mistake, and it is said so: not as an error answer is.
    expect(document.querySelector('[data-review="dependencies"]').textContent).not.toContain(words.DependencyUnavailable);
    expect(lines(document.querySelector('[data-review="dependencies"] li:last-child'))).toEqual(
      [`${words.Dependency_positions}: ${sharedWords.NoViewPermission}`, sharedWords.AskManagerForPermission]);
    expect(document.body.textContent).not.toContain("platform.positions.read");
  });

  it("says that the session is over and keeps what was typed when a save ends on the sign-in page", async () => {
    await mount(service({
      draft: { ...FULL },
      answers: (method) => (method === "PATCH"
        ? { status: 200, redirected: true, url: "http://localhost/account/login?ReturnUrl=%2F", text: "<!DOCTYPE html>" } : null)
    }), { draftId: ID });
    await type("legalFirstName", "Yazılan");
    await click("#hcm-form-save");
    await until(() => document.getElementById("hcm-form-message").textContent.includes(words.AuthenticationRequired));
    expect(document.getElementById("hcm-legalFirstName").value).toBe("Yazılan");
  });

  it("says that the session is over where companies, units and the company name are read", async () => {
    let over = "";
    const form = await mount(service({
      draft: { ...FULL },
      answers: (method, url) => (method === "GET" && over && url.includes(over) ? { status: 200, redirected: true, url: "http://localhost/account/login?ReturnUrl=%2F", text: "<!DOCTYPE html>" } : null)
    }), { draftId: ID });
    const above = () => document.getElementById("hcm-form-message").textContent;
    over = "/legal-entities";
    expect(await form.searchCompanies("dene")).toEqual([]);
    expect(document.querySelector('[data-field="legalEntityId"] [data-note]').textContent).toBe(words.AuthenticationRequired);
    expect(above()).not.toContain(words.AuthenticationRequired);
    over = "/options";
    await form.refreshOptions();
    expect(above()).toContain(words.AuthenticationRequired);
  });

  it("says that the session is over when the name of the saved company cannot be read", async () => {
    await mount(service({
      draft: { ...FULL }, answers: (method, url) => (url.includes("/lookup-validation") ? { status: 200, redirected: true, url: "http://localhost/account/login?ReturnUrl=%2F", text: "<!DOCTYPE html>" } : null)
    }), { draftId: ID });
    await until(() => document.getElementById("hcm-form-message").textContent.includes(words.AuthenticationRequired));
  });

  describe("error text (Ek-7)", () => {
    const answers = [
      [503, "", "DependencyUnavailable"], [0, "", "DependencyUnavailable"], [400, "", "ValidationFailed"], [401, "", "AuthenticationRequired"],
      [403, "", "PermissionDenied"], [404, "Draft not found.", "DraftNotFound"], [409, "HCM_CONFLICT", null], [409, "", null],
      [409, "mod0251_lifecycle_activation_not_enabled", "RequestFailed"], [409, "HCM_NO_APPROVER", "RequestFailed"],
      [500, "HCM_PROTECTED_FIELD_UNREADABLE", "ProtectedFieldUnreadable"], [500, "HCM_UNEXPECTED", "RequestFailed"], [500, "", "RequestFailed"]
    ];
    for (const context of ["save", "decision", "cancel"]) {
      for (const [status, code, key] of answers) {
        const expected = key || (context === "save" ? "DraftChangedReload" : "ConflictReload");
        it(`${context}: ${status} ${code || "without a code"} is said as ${expected}`, async () => {
          const server = service({
            draft: { ...FULL },
            answers: (method, url) => {
              if (url.endsWith("/check")) return ok(required);
              const target = context === "save" ? method === "PATCH"
                : url.endsWith(context === "decision" ? "/similar-person-decision" : "/cancel");
              return target ? failed(status, code) : null;
            }
          });
          await mount(server, { draftId: ID, swal: async () => ({ isConfirmed: true, value: "Yanlış kişi" }) });
          if (context === "save") {
            await type("legalLastName", "Yazılan");
            await click("#hcm-form-save");
          } else if (context === "decision") {
            await click("#hcm-step-review-trigger");
            await until(() => document.querySelector('input[value="c1"]') !== null);
            document.querySelector('input[value="c1"]').checked = true;
            await click('[data-action="decide"]');
          } else {
            await type("legalLastName", "Yazılan");
            await click('#hcm-form-actions [data-action="cancel-draft"]');
          }
          if (context === "decision") {
            await until(() => decisionKey() === expected);
            expect(decisionBox().querySelector("[data-message]").textContent).toBe(words[expected]);
            expect(messageKey()).toBe("");
          } else {
            await until(() => messageKey() === expected);
            expect(document.querySelector("#hcm-form-message [data-message]").textContent).toBe(words[expected]);
          }
          expect(document.body.textContent).not.toContain("Server sentence");
          if (code) expect(document.body.textContent).not.toContain(code);
          if (context !== "decision") expect(control("legalLastName").value).toBe("Yazılan");
        });
      }
    }

    it("says the list changed when the decision answers with the new one", async () => {
      const server = service({
        draft: { ...FULL },
        answers: (method, url) => {
          if (url.endsWith("/check")) return ok(required);
          return url.endsWith("/similar-person-decision") ? failed(409, "HCM_CONFLICT", { draft: null, candidates: [candidates[0]] }) : null;
        }
      });
      await mount(server, { draftId: ID });
      await click("#hcm-step-review-trigger");
      await until(() => document.querySelector('input[value="c3"]') !== null);
      document.querySelector('input[value="c1"]').checked = true;
      await click('[data-action="decide"]');
      await until(() => decisionKey() === "SimilarPersonListChanged");
      expect(messageKey()).toBe("");
      expect(document.querySelector('input[value="c3"]')).toBeNull();
      expect(document.querySelector('input[value="c1"]')).not.toBeNull();
    });

    it("has every text of the table in all seven languages", () => {
      const keys = Object.keys(resx("en"));
      for (const language of languages) {
        const values = resx(language);
        expect(Object.keys(values).sort()).toEqual([...keys].sort());
        expect(Object.values(values).every((text) => text.trim() !== "")).toBe(true);
      }
    });

    // A text the page is not given shows as nothing on the screen.
    it("gives the page every text the script asks for by name", () => {
      const bridge = read("Views", "HCM", "Employees", "_FormL10n.cshtml");
      const script = read("wwwroot", "assets", "js", "HCM", "Employees", "form.js");
      const asked = [...new Set([...script.matchAll(/\bt\('([A-Za-z0-9_]+)'\)/g)].map((match) => match[1]))];
      expect(asked).toContain("CheckUnreachable");
      expect(asked.filter((key) => !new RegExp(`\\b${key} = (Shared)?Localizer\\["`).test(bridge))).toEqual([]);
      // The reasons are asked for by a name that is put together: every reason the service can give has its sentence.
      const rules = fs.readFileSync(path.join(webRoot, "..", "..", "services", "Diten.HcmService", "src", "Diten.HcmService.Application",
        "Features", "CoreHrEmployeeMaster", "EmployeeDraftRules.cs"), "utf8");
      const block = rules.slice(rules.indexOf("const string NotBeforeToday"));
      const reasons = [...block.slice(0, block.indexOf("\n}")).matchAll(/const string \w+ = "([A-Za-z]+)"/g)].map((match) => match[1]);
      expect(reasons).toContain("belowMinimumAge");
      expect(reasons.filter((reason) => !(`Reason_${reason}` in resx("en")) || !bridge.includes(`Reason_${reason} = Localizer["Reason_${reason}"]`))).toEqual([]);
    });
  });

  it("does not call a draft ready while its changes could not be saved", async () => {
    const server = service({ draft: { ...FULL }, answers: (method) => (method === "PATCH" ? failed(400, "HCM_VALIDATION") : null) });
    await mount(server, { draftId: ID });
    await type("legalLastName", "Yeni");
    await stepTo("review");
    await until(() => checks(server) === 2);
    await settle();
    expect(atStep()).toBe("review");
    expect(document.getElementById("hcm-check-result").textContent).toBe(words.ReviewNotReady);
  });

  it("does not let the answer of an older check replace the newer one", async () => {
    let late;
    let readings = 0;
    const server = service({
      draft: { ...FULL },
      answers: (method, url) => {
        if (!url.endsWith("/check")) return null;
        readings += 1;
        if (readings === 1) return ok(ready);
        return readings === 2 ? new Promise((resolve) => { late = resolve; }) : ok({ ...ready, ready: false });
      }
    });
    await mount(server, { draftId: ID });
    await click("#hcm-step-review-trigger");
    await until(() => readings === 2);
    await click("#hcm-step-person-trigger");
    await click("#hcm-step-review-trigger");
    await until(() => readings === 3);
    await settle();
    late(ok(ready));
    await settle();
    expect(document.getElementById("hcm-check-result").textContent).toBe(words.ReviewNotReady);
  });

  it("asks before a reload throws away what was typed", async () => {
    const server = service({ draft: { ...FULL }, answers: (method) => (method === "PATCH" ? failed(409, "HCM_CONFLICT") : null) });
    await mount(server, { draftId: ID, swal: async () => ({ isConfirmed: false }) });
    await type("legalLastName", "Benim");
    await click("#hcm-form-save");
    expect(messageKey()).toBe("DraftChangedReload");
    const reads = () => server.asked.filter((r) => r.method === "GET" && r.url.endsWith(`/drafts/api/${ID}`)).length;
    const before = reads();
    await click('#hcm-form-message [data-action="reload"]');
    expect(window.Swal.fire).toHaveBeenCalledTimes(1);
    expect(reads()).toBe(before);
    expect(control("legalLastName").value).toBe("Benim");
  });

  it("empties the position and the manager when the unit is taken away by another change", async () => {
    let gone = false;
    const server = service({
      draft: { ...FULL },
      answers: (method, url) => (url.endsWith("/options") && gone
        ? ok({ units: { state: "ok", items: [] }, positions: { state: "ok", items: [{ id: POSITION, name: "Uzman" }] }, manager: { state: "ok", name: "Deneme Yönetici" } })
        : null)
    });
    await mount(server, { draftId: ID });
    gone = true;
    await type("plannedStartDate", "2027-04-01");
    await until(() => control("organizationUnitId").value === "");
    await settle();
    expect(control("positionId").value).toBe("");
    expect(document.getElementById("hcm-manager").textContent).not.toContain("Deneme Yönetici");
  });

  it("keeps what is typed while a save is on its way", async () => {
    let answer;
    const server = service({
      draft: { ...FULL },
      answers: (method, url, body, stored) => (method === "PATCH" && !answer
        ? new Promise((resolve) => { answer = () => resolve(ok({ ...stored.draft, legalLastName: body.legalLastName, version: 2, eTag: "\"2\"" })); })
        : null)
    });
    await mount(server, { draftId: ID });
    await type("legalLastName", "Bir");
    document.getElementById("hcm-form-save").click();
    await until(() => !!answer);
    await type("legalLastName", "Bir iki");
    answer();
    await settle();
    expect(control("legalLastName").value).toBe("Bir iki");
  });

  it("repeats a save that was not answered with the same key, and a new change with a new one", async () => {
    let fail = true;
    const server = service({ draft: { ...FULL }, answers: (method) => (method === "PATCH" && fail ? failed(503) : null) });
    await mount(server, { draftId: ID });
    await type("legalLastName", "Bir");
    await click("#hcm-form-save");
    await click("#hcm-form-save");
    await type("legalLastName", "İki");
    await click("#hcm-form-save");
    fail = false;
    await click("#hcm-form-save");
    const keys = server.asked.filter((r) => r.method === "PATCH").map((r) => r.body.idempotencyKey);
    // Until the first one is answered it is that one which is repeated; the new change then goes with a key of its own.
    expect(keys).toHaveLength(5);
    expect(new Set(keys.slice(0, 4)).size).toBe(1);
    expect(keys[4]).not.toBe(keys[0]);
    expect(server.stored.draft.legalLastName).toBe("İki");
  });

  it("asks for a reason before cancelling and then returns to the list", async () => {
    let options = null;
    let body = null;
    const server = service({
      draft: { ...FULL },
      answers: (method, url, sent) => {
        if (!url.endsWith("/cancel")) return null;
        body = sent;
        return ok({ requestStatus: "Cancelled" });
      }
    });
    await mount(server, { draftId: ID, swal: async (given) => { options = given; return { isConfirmed: true, value: "  Yanlış kişi  " }; } });
    await click('#hcm-form-actions [data-action="cancel-draft"]');
    await until(() => navigated.length === 1);

    expect(options.input).toBe("textarea");
    for (const wrong of ["ab", "x".repeat(501)]) {
      expect(options.preConfirm(wrong)).toBe(false);
      expect(window.Swal.showValidationMessage).toHaveBeenLastCalledWith(words.CancelReasonInvalid);
    }
    expect(options.preConfirm("abc")).toBe("abc");
    expect(body.reason).toBe("Yanlış kişi");
    expect(navigated).toEqual(["/HCM/Employees"]);
    expect(server.asked.filter((r) => r.url.endsWith("/cancel"))[0].headers["If-Match"]).toBe("\"1\"");
  });

  it("holds the step sections and their headings in the form view itself, as the profile does (compact form)", () => {
    // The page rule reads each view's own text: a heading that moves into a part is not seen.
    const headings = (file) => [...read("Views", "HCM", "Employees", file).matchAll(/<section\b[\s\S]*?<\/section>/g)]
      .map(([block]) => /<h[1-6][^>]*>\s*(?:<i [^>]*><\/i>)?\s*@Localizer\["(\w+)"\]\s*<\/h[1-6]>/.exec(block)?.[1]);
    expect(headings("_Form.cshtml")).toEqual(["StepIdentity", "StepPlacement", "StepContactAddress", "StepPersonal",
      "StepBackground", "StepDocuments", "StepReview"]);
    expect(headings("Details.cshtml")).toEqual(["TabPersonal", "TabEmployment", "TabBackground", "TabDocuments", "TabLeave", "TabHistory"]);
    for (const [open, expected] of [
      [false, ["StepIdentity", "StepPlacement", "StepContact", "StepReview"]],
      [true, ["StepIdentity", "StepPlacement", "StepContactAddress", "StepPersonal", "StepBackground", "StepDocuments", "StepReview"]]
    ]) {
      const holder = document.createElement("div");
      holder.innerHTML = markup("", open);
      const panes = [...holder.querySelectorAll(".bs-stepper-content > .content")];
      // A step's heading is for the screen reader: the step list shows the name, the cards show their own titles.
      expect(panes.map((pane) => pane.querySelector("section > h5.card-section-title.visually-hidden").textContent)).toEqual(expected);
    }
  });

  it("asks before leaving only when something would be lost", async () => {
    const server = service({ draft: { ...FULL } });
    await mount(server, { draftId: ID, swal: async () => ({ isConfirmed: false }) });
    await click("#hcm-form-leave");
    expect(navigated).toEqual(["/HCM/Employees"]);
    expect(window.Swal.fire).not.toHaveBeenCalled();
    navigated.length = 0;
    await type("legalLastName", "Başka");
    await click("#hcm-form-leave");
    expect(window.Swal.fire).toHaveBeenCalledTimes(1);
    expect(navigated).toEqual([]);
  });

  /* The way up in the page's path leaves the same as the button does; the menu and the back button are the browser's. */
  it("asks at the page path and lets the browser ask only while work is unsaved", async () => {
    const server = service({ draft: { ...FULL } });
    await mount(server, { draftId: ID, swal: async () => ({ isConfirmed: false }) });
    const crumb = ".breadcrumb [data-form-leave]";
    const held = () => !window.dispatchEvent(new Event("beforeunload", { cancelable: true }));

    expect(held()).toBe(false);
    await click(crumb);
    expect(navigated).toEqual(["/HCM/Employees"]);
    expect(window.Swal.fire).not.toHaveBeenCalled();

    await mount(server, { draftId: ID, swal: async () => ({ isConfirmed: false }) });
    await type("legalLastName", "Başka");
    expect(held()).toBe(true);
    await click(crumb);
    expect(window.Swal.fire).toHaveBeenCalledTimes(1);
    expect(navigated).toEqual([]);

    window.Swal.fire = vi.fn(async () => ({ isConfirmed: true }));
    await click(crumb);
    expect(navigated).toEqual(["/HCM/Employees"]);
    // The reader has said yes: the browser does not ask a second time.
    expect(held()).toBe(false);
  });

  it("draws one explanation for a draft that is not there", async () => {
    const server = service({ answers: (method, url) => (url.endsWith(ID) ? failed(404, "Draft not found.") : null) });
    await mount(server, { draftId: ID });
    expect(shown("#hcm-form-notfound")).toBe(true);
    expect(shown("#hcmEmployeeForm")).toBe(false);
    expect(shown("#hcm-form-actions")).toBe(false);
  });

  it("draws no field of an unreadable draft, only the message and the cancellation with its version (AC-90)", async () => {
    let sent = null;
    const server = service({
      answers: (method, url) => {
        if (url.endsWith(`/drafts/api/${ID}`)) return failed(500, "HCM_PROTECTED_FIELD_UNREADABLE", { requestStatus: "Draft", eTag: "\"7\"" });
        if (url.endsWith("/cancel")) { sent = server.asked[server.asked.length - 1]; return ok({ requestStatus: "Cancelled" }); }
        return null;
      }
    });
    await mount(server, { draftId: ID, swal: async () => ({ isConfirmed: true, value: "Okunamıyor" }) });
    expect(shown("#hcm-form-unreadable")).toBe(true);
    expect(shown("#hcmEmployeeForm")).toBe(false);
    // Nothing of the review is offered either: the line about saving stands only inside the form that is put away.
    const sendLater = [...document.querySelectorAll('[data-review="send-closed"]')];
    expect(sendLater).toHaveLength(1);
    expect(sendLater[0].closest("#hcmEmployeeForm")).not.toBeNull();
    await click('#hcm-form-unreadable [data-action="cancel-draft"]');
    await until(() => navigated.length === 1);
    expect(sent.headers["If-Match"]).toBe("\"7\"");
  });

  it("reads the choices once a save that was refused before them succeeds", async () => {
    let refusing = true;
    const server = service({
      draft: { ...FULL, positionId: null },
      answers: (method) => (method === "PATCH" && refusing ? failed(400, "HCM_VALIDATION", { fields: ["workEmail"] }) : null)
    });
    await mount(server, { draftId: ID });
    const readings = () => server.asked.filter((r) => r.url.endsWith("/options")).length;
    const before = readings();
    await type("workEmail", "yanlis");
    await stepTo("job");
    expect(readings()).toBe(before);
    refusing = false;
    await type("workEmail", "dogru@example.com");
    await click("#hcm-form-save");
    await until(() => readings() === before + 1);
    // Read once: a later save does not ask for them again.
    await type("legalLastName", "Yeni");
    await click("#hcm-form-save");
    await settle();
    expect(readings()).toBe(before + 1);
  });

  // The first save is stored, but its answer is lost or cannot be read. The second one is the same save again.
  it.each([
    ["the session ended before it was repeated", () => failed(503, ""), () => failed(401, "")],
    ["the answer could not be read", () => ({ status: 200, text: "kesik" }), null]
  ])("loses no change after an unanswered save: %s", async (_, first, second) => {
    const replies = [first, second].filter(Boolean);
    const keys = new Set();
    const server = service({
      draft: { ...FULL },
      answers: (method, url, body, stored) => {
        if (method !== "PATCH") return null;
        const reply = replies.shift();
        if (keys.size > 0 && reply) return reply();
        if (keys.has(body.idempotencyKey)) return ok(stored.draft);
        if (server.asked[server.asked.length - 1].headers["If-Match"] !== stored.draft.eTag) return failed(409, "HCM_CONFLICT");
        keys.add(body.idempotencyKey);
        if (!reply) return null;
        const { idempotencyKey, ...changed } = body;
        const version = stored.draft.version + 1;
        stored.draft = { ...stored.draft, ...changed, version, eTag: `"${version}"` };
        return reply();
      }
    });
    await mount(server, { draftId: ID });
    await type("legalLastName", "Birinci");
    await click("#hcm-form-save");
    await type("legalFirstName", "İkinci");
    if (second) {
      await click("#hcm-form-save");
      expect(messageKey()).toBe("AuthenticationRequired");
    }
    await click("#hcm-form-save");
    expect(server.stored.draft).toMatchObject({ legalFirstName: "İkinci", legalLastName: "Birinci" });
    expect(messageKey()).not.toBe("DraftChangedReload");
  });

  it("asks before leaving while a save has no answer, also when the field was put back", async () => {
    let lose = true;
    const server = service({ draft: { ...FULL }, answers: (method) => (method === "PATCH" && lose ? failed(503, "") : null) });
    await mount(server, { draftId: ID });
    const leaving = () => { const event = new Event("beforeunload", { cancelable: true }); window.dispatchEvent(event); return event.defaultPrevented; };
    await type("legalLastName", "Başka");
    await click("#hcm-form-save");
    await type("legalLastName", FULL.legalLastName);
    expect(leaving()).toBe(true);
    lose = false;
    await click("#hcm-form-save");
    expect(server.stored.draft.legalLastName).toBe(FULL.legalLastName);
    expect(leaving()).toBe(false);
  });

  it.each(languages)("takes the day that is picked in the calendar (%s)", async (language) => {
    await mount(service({ draft: { ...FULL } }), { draftId: ID, language });
    const calendar = control("dateOfBirth")._flatpickr;
    calendar.setDate("1990-11-15", false);
    calendar.open();
    const day = [...calendar.daysContainer.querySelectorAll(".flatpickr-day:not(.prevMonthDay):not(.nextMonthDay)")].find((cell) => cell.textContent === "9");
    day.dispatchEvent(new MouseEvent("mousedown", { bubbles: true }));
    day.click();
    await settle();
    expect(control("dateOfBirth").value).toBe("1990-11-09");
    expect(shownBox("dateOfBirth").value).toBe(window.HcmEmployeeUi.formatDate("1990-11-09"));
  });

  // The company was changed in a save that was refused. Its units are read once, after the save that succeeds.
  it.each(["job", "review"])("takes the unit of the earlier company away once, on the way to the step %s", async (step) => {
    let refusing = true;
    const other = "99999999-0000-4000-8000-000000000009";
    const server = service({
      draft: { ...FULL },
      answers: (method, url, body, stored) => {
        if (method === "PATCH" && refusing) return failed(400, "HCM_VALIDATION", { fields: ["workEmail"] });
        if (!url.endsWith("/options") || stored.draft.legalEntityId !== other) return null;
        return ok({
          units: { state: "ok", items: [{ id: "22222222-0000-4000-8000-000000000009", name: "Başka Birim" }] },
          positions: { state: "ok", items: [{ id: POSITION, name: "Uzman", assignedToSameEmail: false }] },
          manager: { state: "ok", name: "Deneme Yönetici" }
        });
      }
    });
    await mount(server, { draftId: ID });
    const reply = server.answer;
    // The choices come late: nothing that is written before them counts.
    server.answer = async (method, url, ...rest) => {
      if (url.endsWith("/options")) await new Promise((resolve) => realTimeout(resolve, 150));
      return reply(method, url, ...rest);
    };
    await type("workEmail", "yanlis");
    await type("legalEntityId", other);
    await until(() => shownBox("workEmail").classList.contains("is-invalid"));
    refusing = false;
    await type("workEmail", "dogru@example.com");
    const readings = () => server.asked.filter((r) => r.url.endsWith("/options")).length;
    const before = readings();
    const turn = stepTo(step);
    await until(() => readings() > before);
    await turn;
    await until(() => atStep() === step && control("organizationUnitId").value === "");
    await settle();
    await new Promise((resolve) => realTimeout(resolve, 400));
    await settle();
    expect(readings()).toBe(before + 1);
    expect(control("positionId").value).toBe("");
    expect([...control("positionId").options].filter((option) => option.value)).toHaveLength(0);
    expect(document.getElementById("hcm-manager").textContent).not.toContain("Deneme Yönetici");
    expect(document.querySelector('[data-field="organizationUnitId"] [data-note]').textContent)
      .toBe(words.SelectionRemoved.replace("{0}", "Üretim"));
    if (step === "review") expect(reviewValue("organizationUnitId")).not.toContain("Üretim");
  });

  // The choices of the saved draft arrive after the form has let go of its unit or its position.
  const OTHER = "99999999-0000-4000-8000-000000000009";
  const earlier = (stored) => ok({
    units: { state: "ok", items: stored.draft.legalEntityId === OTHER
      ? [{ id: "22222222-0000-4000-8000-000000000009", name: "Başka Birim" }] : [{ id: UNIT, name: "Üretim" }] },
    positions: stored.draft.organizationUnitId
      ? { state: "ok", items: stored.draft.plannedStartDate === FULL.plannedStartDate
        ? [{ id: POSITION, name: "Uzman", assignedToSameEmail: false }] : [] }
      : { state: "needsUnit", items: [] },
    manager: stored.draft.positionId ? { state: "ok", name: "Deneme Yönetici" } : { state: "none" }
  });
  it.each([
    ["the save button, then the work step", ["save", "job"]], ["the contact step, then the work step", ["contact", "job"]],
    ["the work step, back, then again", ["job", "person", "job"]], ["the review, then the work step", ["review", "job"]],
    ["a save that is on its way", ["save", "typed", "job"]]
  ])("offers nothing of the earlier company after a refused save: %s", async (_, route) => {
    let refusing = true;
    const server = service({
      draft: { ...FULL },
      answers: (method, url, body, stored) => {
        if (method === "PATCH" && refusing) return failed(400, "HCM_VALIDATION", { fields: ["workEmail"] });
        return url.endsWith("/options") ? earlier(stored) : null;
      }
    });
    await mount(server, { draftId: ID });
    await type("workEmail", "yanlis");
    await type("legalEntityId", OTHER);
    await until(() => shownBox("workEmail").classList.contains("is-invalid"));
    refusing = false;
    await type("workEmail", "dogru@example.com");
    const reply = server.answer;
    let choices;
    for (const way of route) {
      if (way === "save") {
        if (route.includes("typed")) {
          server.answer = async (method, url, ...rest) => {
            if (url.endsWith("/options") && !choices) await new Promise((resolve) => { choices = resolve; });
            // The answer about the choices comes in while the next save is on its way.
            if (method === "PATCH" && choices) {
              const answer = await reply(method, url, ...rest);
              choices();
              await new Promise((resolve) => realTimeout(resolve, 60));
              return answer;
            }
            return reply(method, url, ...rest);
          };
        }
        await click("#hcm-form-save");
        if (route.includes("typed")) await until(() => choices);
      } else if (way === "typed") await type("legalLastName", "Yeni");
      else {
        await stepTo(way);
        await until(() => atStep() === way);
      }
      await settle();
    }
    await new Promise((resolve) => realTimeout(resolve, 150));
    await settle();
    expect(control("legalEntityId").value).toBe(OTHER);
    expect(control("organizationUnitId").value).toBe("");
    expect([...control("organizationUnitId").options].filter((option) => option.value).map((option) => option.textContent)).toEqual(["Başka Birim"]);
    expect([...control("positionId").options].filter((option) => option.value)).toHaveLength(0);
    expect(document.getElementById("hcm-manager").textContent).not.toContain("Deneme Yönetici");
  });

  it("names no manager for a position that was taken away with its start date", async () => {
    const server = service({
      draft: { ...FULL },
      answers: (method, url, body, stored) => (url.endsWith("/options") ? earlier(stored) : null)
    });
    await mount(server, { draftId: ID });
    expect(document.getElementById("hcm-manager").textContent).toContain("Deneme Yönetici");
    await type("plannedStartDate", "2027-04-01");
    await until(() => control("positionId").value === "");
    await settle();
    expect(control("organizationUnitId").value).toBe(UNIT);
    expect(document.getElementById("hcm-manager").textContent).not.toContain("Deneme Yönetici");
  });

  it("drops the mark of a date that could not be read once the record gives the date", async () => {
    const server = service({
      draft: { ...FULL, dateOfBirth: null },
      answers: (method, url, body, stored) => {
        if (method === "PATCH") stored.draft = { ...stored.draft, dateOfBirthOnRecord: true };
        return null;
      }
    });
    await mount(server, { draftId: ID });
    await mistype("dateOfBirth", "abc");
    expect(shownBox("dateOfBirth").classList.contains("is-invalid")).toBe(true);
    await type("legalLastName", "Yeni");
    await click("#hcm-form-save");
    expect(server.stored.draft.legalLastName).toBe("Yeni");
    expect(shownBox("dateOfBirth").classList.contains("is-invalid")).toBe(false);
    expect(messageKey()).not.toBe("ValidationFailed");
  });

  // What stands in a box while an earlier save is on its way. The reader has not left the box yet: a date is only in the shown
  // box then, and a name may end in the space before its next word.
  it.each([
    ["legalEntityId", "99999999-0000-4000-8000-000000000009"], ["plannedStartDate", "09.02.2027", "2027-02-09"],
    ["workerType", "temporary"], ["legalFirstName", "Yapay ", "Yapay"], ["legalMiddleName", "Yeni Or", "Yeni Or"],
    ["legalLastName", "Yeni", "Yeni"], ["dateOfBirth", "15.11.1991", "1991-11-15"], ["workEmail", "yeni@example.test", "yeni@example.test"],
    ["organizationUnitId", UNIT], ["positionId", POSITION], ["contractType", "permanent"], ["contractEndDate", "30.11.2027", "2027-11-30"],
    ["workMode", "full-time"], ["probationEndDate", "10.06.2027", "2027-06-10"], ["firstHireDate", "07.03.2019", "2019-03-07"],
    ["personalEmail", "baska@example.test", "baska@example.test"], ["mobilePhone", "+90 555 111 11 11", "+90 555 111 11 11"]
  ])("keeps what is being entered in %s while the answer of an earlier save comes in", async (name, entered, stored = entered) => {
    let answer;
    const empty = { organizationUnitId: { organizationUnitId: null, positionId: null }, positionId: { positionId: null } }[name];
    const server = service({ draft: { ...FULL, ...empty } });
    await mount(server, { draftId: ID });
    const reply = server.answer;
    server.answer = async (method, ...rest) => {
      if (method === "PATCH" && !answer) await new Promise((resolve) => { answer = resolve; });
      return reply(method, ...rest);
    };
    await type("mobilePhone", "+90 555 222 22 22");
    await type("workMode", "remote");
    await click("#hcm-form-save");
    await until(() => answer);
    const box = shownBox(name);
    if (box.tagName === "SELECT") await type(name, entered);
    else {
      box.focus();
      box.value = entered;
      box.dispatchEvent(new Event("input", { bubbles: true }));
    }
    answer();
    await until(() => server.stored.draft.workMode === "remote");
    await settle();
    expect(box.value).toBe(entered);
    box.blur();
    await settle();
    await click("#hcm-form-save");
    await until(() => server.stored.draft[name] === stored);
    expect(control(name).value.trim()).toBe(stored);
  });

  it("repeats a save that got no answer before it sends what was typed since", async () => {
    let lose = true;
    const keys = new Set();
    const server = service({
      draft: { ...FULL },
      answers: (method, url, body, stored) => {
        if (method !== "PATCH") return null;
        const sent = server.asked[server.asked.length - 1];
        if (keys.has(body.idempotencyKey)) return ok(stored.draft);
        if (sent.headers["If-Match"] !== stored.draft.eTag) return failed(409, "HCM_CONFLICT");
        keys.add(body.idempotencyKey);
        if (!lose) return null;
        lose = false;
        const { idempotencyKey, ...changed } = body;
        const version = stored.draft.version + 1;
        stored.draft = { ...stored.draft, ...changed, version, eTag: `"${version}"` };
        return failed(503, "");
      }
    });
    await mount(server, { draftId: ID });
    await type("legalLastName", "Birinci");
    await click("#hcm-form-save");
    expect(messageKey()).toBe("DependencyUnavailable");
    await type("legalFirstName", "İkinci");
    await type("legalLastName", "Üçüncü");
    await click("#hcm-form-save");
    const patches = writes(server).filter((r) => r.method === "PATCH");
    expect(patches).toHaveLength(3);
    expect(patches[1].body).toEqual(patches[0].body);
    expect(patches[2].body).toMatchObject({ legalFirstName: "İkinci", legalLastName: "Üçüncü" });
    expect(patches[2].body.idempotencyKey).not.toBe(patches[0].body.idempotencyKey);
    expect(server.stored.draft).toMatchObject({ legalFirstName: "İkinci", legalLastName: "Üçüncü" });
    expect(messageKey()).not.toBe("DraftChangedReload");
  });

  it("sends what stands in the form when the repeated save is refused", async () => {
    let turn = 0;
    const server = service({
      draft: { ...FULL },
      answers: (method) => {
        if (method !== "PATCH") return null;
        turn += 1;
        return turn === 1 ? failed(503, "") : turn === 2 ? failed(400, "HCM_VALIDATION", { fields: ["workEmail"] }) : null;
      }
    });
    await mount(server, { draftId: ID });
    await type("workEmail", "yanlis");
    await click("#hcm-form-save");
    await type("workEmail", "dogru@example.com");
    await click("#hcm-form-save");
    const patches = writes(server).filter((r) => r.method === "PATCH");
    expect(patches.map((r) => r.body.workEmail)).toEqual(["yanlis", "yanlis", "dogru@example.com"]);
    expect(server.stored.draft.workEmail).toBe("dogru@example.com");
    expect(control("workEmail").classList.contains("is-invalid")).toBe(false);
  });

  it("names the company, the unit and the position of a request that is no longer a draft, and opens no field", async () => {
    const server = service({ draft: { ...FULL, requestStatus: "PendingApproval" } });
    await mount(server, { draftId: ID });
    const chosen = (name) => control(name).selectedOptions[0].textContent;
    await until(() => chosen("positionId") === "Uzman");
    await settle();
    expect(chosen("legalEntityId")).toBe("Deneme A.Ş.");
    expect(chosen("organizationUnitId")).toBe("Üretim");
    expect([...document.querySelectorAll("#hcmEmployeeForm input, #hcmEmployeeForm select")].filter((node) => !node.disabled && node.type !== "hidden")
      .map((node) => node.id || node.name)).toEqual([]);
    expect(messageKey()).toBe("DraftNotEditable");
    expect(writes(server)).toHaveLength(0);
  });

  it("changes nothing of a request that is no longer a draft", async () => {
    const server = service({ draft: { ...FULL, requestStatus: "Cancelled" } });
    await mount(server, { draftId: ID });
    expect(messageKey()).toBe("DraftNotEditable");
    expect(control("legalLastName").disabled).toBe(true);
    expect(shown("#hcm-form-save")).toBe(false);
    // The review still reads the check of the request, and says nothing about saving a draft there.
    await click("#hcm-step-review-trigger");
    await until(() => document.getElementById("hcm-check-result").textContent !== "");
    expect(shown('[data-review="status"]')).toBe(true);
    expect(shown('[data-review="send-closed"]')).toBe(false);
    expect(writes(server)).toHaveLength(0);
  });

  it("asks the forgery token of every change the screens send through the Web application (Ek-5)", () => {
    const controller = read("Controllers", "HCM", "EmployeesController.cs");
    const changes = [...controller.matchAll(/\[(HttpPost|HttpPut|HttpPatch|HttpDelete)\([^\]]*\)\]\s*((?:\[[^\]]*\]\s*)*)/g)];
    expect(changes.length).toBeGreaterThanOrEqual(5);
    expect(changes.filter((match) => !match[2].includes("[ValidateAntiForgeryToken]")).map((match) => match[0])).toEqual([]);
  });

  it("writes no sentence of its own into the views or the script (AC-25)", () => {
    // The pages are drawn with every text replaced by its key, so anything that is not a key was written by hand.
    // The review cards say their line with the words of the same cards on the request summary.
    const summaryLines = ["SummaryPersonText", "SummaryJobText", "SummaryContactText"];
    const summary = read("Resources", "Views", "HCM", "Employees", "EmployeeMasterDetail.tr.resx");
    for (const key of summaryLines) expect(summary).toContain(`<data name="${key}"`);
    const known = new Set([...Object.keys(words), ...Object.keys(sharedWords), ...summaryLines, "—", "*"]);
    for (const open of [false, true]) {
      const holder = document.createElement("div");
      holder.innerHTML = markup("", open);
      const walker = document.createTreeWalker(holder, NodeFilter.SHOW_TEXT);
      const written = [];
      while (walker.nextNode()) {
        const text = walker.currentNode.textContent.trim().replace(/^\d+ \/ \d+ · /, "");
        if (text && !/^\d+$/.test(text) && !known.has(text)) written.push(text);
      }
      expect(written).toEqual([]);
    }
    expect(read("wwwroot", "assets", "js", "HCM", "Employees", "form.js")).not.toMatch(/textContent = '[A-Za-zÇĞİÖŞÜçğıöşü]{3,}/);
  });
});

/* Screen rules of the form. */
describe("hiring form: what is said, and where", () => {
  const feedbackOf = (name) => document.querySelector(`[data-field="${name}"] [data-feedback]`);
  const said = (name) => (feedbackOf(name).classList.contains("d-block") ? feedbackOf(name).textContent : "");

  it("has a place under each of the seventeen fields, after the control's wrapper", async () => {
    await mount(service());
    const boxes = [...document.querySelectorAll("#hcmEmployeeForm [data-field] [data-feedback]")];
    expect(boxes).toHaveLength(17);
    for (const box of boxes) {
      expect(box.previousElementSibling.classList.contains("diten-field"), box.id).toBe(true);
      expect(box.classList.contains("invalid-feedback"), box.id).toBe(true);
    }
  });

  // AC-106: the sentence says how to put the value right; a field with no sentence of its own gets the general one.
  it("says under each field why the service did not accept its value, never in the service's words", async () => {
    const byWord = {
      RefusedName: ["legalFirstName", "legalMiddleName", "legalLastName"],
      RefusedEmail: ["workEmail", "personalEmail"],
      RefusedPhone: ["mobilePhone"],
      RefusedDate: ["plannedStartDate", "dateOfBirth", "contractEndDate", "probationEndDate", "firstHireDate"],
      FieldRefused: ["legalEntityId", "workerType", "organizationUnitId", "positionId", "contractType", "workMode"]
    };
    const fields = Object.values(byWord).flat();
    expect(fields).toHaveLength(17);
    // The name rule of the service wants a letter too, and the sentence says it in every language.
    const oneLetter = { en: "At least one letter", tr: "En az bir harf", fr: "Au moins une lettre", es: "al menos una letra",
      zh: "至少要有一个字母", ar: "حرف واحد على الأقل", ru: "хотя бы одна буква" };
    for (const language of languages) {
      expect(resx(language).RefusedName, language).toContain(oneLetter[language]);
      expect(resx(language).RefusedName, language).toContain("100");
    }
    const server = service({
      draft: { ...FULL },
      answers: (method) => (method === "PATCH" ? failed(400, "HCM_VALIDATION", { fields }) : null)
    });
    await mount(server, { draftId: ID });
    await type("legalLastName", "Yeni");
    await click("#hcm-form-save");
    for (const [word, names] of Object.entries(byWord)) {
      expect(words[word], word).toBeTruthy();
      expect(names.map(said), word).toEqual(names.map(() => words[word]));
    }
    expect(document.body.textContent).not.toContain("Server sentence that must never show.");
  });

  it("says under the field what the service did not accept, until the field is changed", async () => {
    const server = service({
      draft: { ...FULL },
      answers: (method) => (method === "PATCH" ? failed(400, "HCM_VALIDATION", { fields: ["workEmail"] }) : null)
    });
    await mount(server, { draftId: ID });
    await type("workEmail", "bozuk");
    await click("#hcm-form-save");
    expect(said("workEmail")).toBe(words.RefusedEmail);
    expect(control("workEmail").getAttribute("aria-describedby")).toBe(feedbackOf("workEmail").id);
    expect(said("legalLastName")).toBe("");

    await type("workEmail", "is@example.test");
    expect(said("workEmail")).toBe("");
    expect(control("workEmail").hasAttribute("aria-describedby")).toBe(false);
  });

  it("says under the field why the check did not accept it, and takes it back with the next check", async () => {
    let errors = [{ field: "contractEndDate", reason: "afterStart" }];
    const server = service({
      draft: { ...FULL },
      answers: (method, url) => (url.endsWith("/check") ? ok({ ...ready, ready: errors.length === 0, errors }) : null)
    });
    await mount(server, { draftId: ID });
    await click("#hcm-step-review-trigger");
    await until(() => said("contractEndDate") === words.Reason_afterStart);
    expect(shownBox("contractEndDate").classList.contains("is-invalid")).toBe(true);

    // Going to the field from the list keeps what was said.
    await click('[data-goto-field="contractEndDate"]');
    expect(said("contractEndDate")).toBe(words.Reason_afterStart);

    errors = [];
    await click("#hcm-step-review-trigger");
    await until(() => said("contractEndDate") === "");
    expect(shownBox("contractEndDate").classList.contains("is-invalid")).toBe(false);
  });

  it("says under a date field that the typed text could not be read", async () => {
    await mount(service({ draft: { ...FULL } }), { draftId: ID });
    await mistype("dateOfBirth", "31.02.abc");
    expect(said("dateOfBirth")).toBe(words.FieldDateUnreadable);
    await type("dateOfBirth", "1990-01-02");
    expect(said("dateOfBirth")).toBe("");
  });

  it("gives a notification for a save that failed, and none for a missing permission", async () => {
    let status = 503;
    const server = service({ draft: { ...FULL }, answers: (method) => (method === "PATCH" ? failed(status) : null) });
    await mount(server, { draftId: ID });
    await type("legalLastName", "Yeni");
    await click("#hcm-form-save");
    expect(window.showToast).toHaveBeenLastCalledWith(words.DraftSaveFailed, "error");

    window.showToast.mockClear();
    status = 403;
    await click("#hcm-form-save");
    expect(messageKey()).toBe("PermissionDenied");
    expect(window.showToast).not.toHaveBeenCalled();

    // What the reader can put right, or has to read again, is said on the page only.
    for (const [refusal, key] of [[409, "DraftChangedReload"], [400, "ValidationFailed"]]) {
      status = refusal;
      await click("#hcm-form-save");
      expect([refusal, messageKey()]).toEqual([refusal, key]);
      expect(window.showToast).not.toHaveBeenCalled();
    }
  });

  it("hands the word of a cancellation to the list page", async () => {
    const server = service({ draft: { ...FULL }, answers: (method, url) => (url.endsWith("/cancel") ? ok({ requestStatus: "Cancelled" }) : null) });
    await mount(server, { draftId: ID, swal: async () => ({ isConfirmed: true, value: "Yanlış kişi" }) });
    await click('#hcm-form-actions [data-action="cancel-draft"]');
    await until(() => navigated.length === 1);
    expect(window.BackboneShell.handOverToast).toHaveBeenCalledWith(words.DraftCancelled, "success");
  });

  it("takes a reason of several lines and sends it as one", async () => {
    let body = null;
    const server = service({
      draft: { ...FULL },
      answers: (method, url, sent) => {
        if (!url.endsWith("/cancel")) return null;
        body = sent;
        return ok({ requestStatus: "Cancelled" });
      }
    });
    await mount(server, { draftId: ID, swal: async () => ({ isConfirmed: true, value: "Yanlış\r\n\tkişi\n" }) });
    await click('#hcm-form-actions [data-action="cancel-draft"]');
    await until(() => navigated.length === 1);
    expect(body.reason).toBe("Yanlış kişi");
  });

  it("keeps of a telephone number only what the service accepts", async () => {
    await mount(service());
    await type("mobilePhone", "+90 (212)\u00a0555-00-00 dahili");
    expect(control("mobilePhone").value).toBe("+90 (212) 555-00-00 ");
    expect(control("mobilePhone").classList.contains("phone-mask")).toBe(true);
    // The number is always written from left to right, so its icon has to stand on the left in Arabic too.
    expect(control("mobilePhone").closest(".diten-field").getAttribute("dir")).toBe("ltr");
  });

  it("keeps the dots of a telephone number and saves it as written (AC-106)", async () => {
    const server = service();
    await mount(server, { draftId: ID });
    await type("mobilePhone", "+1 555.123.4567");
    expect(control("mobilePhone").value).toBe("+1 555.123.4567");
    await click("#hcm-form-save");
    expect(writes(server).map((request) => request.body.mobilePhone)).toEqual(["+1 555.123.4567"]);
  });

  it("shows in an empty date box the order in which a date is written", async () => {
    await mount(service());
    for (const name of ["plannedStartDate", "dateOfBirth", "contractEndDate"]) {
      expect(shownBox(name).placeholder).toBe(`${words.DateLetterDay}.${words.DateLetterMonth}.${words.DateLetterYear}`);
    }
  });

  it("says in its own words that no unit or position matches", async () => {
    await mount(service());
    for (const [name, key] of [["organizationUnitId", "UnitNoMatches"], ["positionId", "PositionNoMatches"]]) {
      const translations = window.jQuery(control(name)).data("select2").options.get("translations");
      expect(translations.get("noResults")()).toBe(words[key]);
    }
  });

  it("warns for each text that is not there, one by one", () => {
    const warned = vi.spyOn(console, "warn").mockImplementation(() => {});
    document.body.innerHTML = '<script id="employeeform-l10n" type="application/json">'
      + JSON.stringify({ saveDraft: "Kaydet", contractEndDate: "ContractEndDate", reload: "" }) + "</script>";
    window.L10n = {};
    loadScript("wwwroot/assets/js/HCM/Employees/form.l10n.js");
    expect(warned.mock.calls.map(([line]) => line)).toEqual([
      "[L10N WARNING] Missing localization key: ContractEndDate",
      "[L10N WARNING] Missing localization key: Reload"
    ]);
    warned.mockRestore();
  });

  it("builds its links from the controller, titles its sections alike and shows a skeleton while it loads", () => {
    const form = read("Views", "HCM", "Employees", "_Form.cshtml");
    expect(form).not.toContain('href="/HCM/Employees"');
    expect([...form.matchAll(/<a asp-controller="Employees" asp-action="Index"/g)]).toHaveLength(4);
    const parts = ["_FormStepPerson", "_FormStepJob", "_FormStepContact", "_FormStepReview", "_FormClosedGroup"]
      .map((part) => read("Views", "HCM", "Employees", `${part}.cshtml`)).join("");
    const titles = [...parts.matchAll(/<h6\b[^>]*>/g)].map((m) => m[0]);
    expect(titles).toHaveLength(11);
    for (const title of titles) expect(title).toContain("card-section-title");
    expect(form).toMatch(/id="hcm-form-loading" class="card p-4 mb-4 d-none" role="status">\s*<span class="visually-hidden">/);
    expect(form).toContain("shimmer skeleton-row");
  });
});

describe("hiring form: a refused date, a list that could not be read and a save with nothing to send", () => {
  const feedbackOf = (name) => document.querySelector(`[data-field="${name}"] [data-feedback]`);
  const said = (name) => (feedbackOf(name).classList.contains("d-block") ? feedbackOf(name).textContent : "");
  const marked = (name) => shownBox(name).classList.contains("is-invalid");
  const selectionOf = (name) => document.querySelector(`[data-field="${name}"] .select2-selection`);

  // What the page said about an empty date box ends with the first letter typed there, not only when the box is left.
  it("takes the page's remark off an empty date box as soon as it is typed in, then says the text could not be read", async () => {
    let refuse = true;
    const server = service({
      draft: { ...FULL, contractEndDate: null },
      answers: (method) => {
        if (method !== "PATCH" || !refuse) return null;
        refuse = false;
        return failed(400, "HCM_VALIDATION", { fields: ["contractEndDate"] });
      }
    });
    await mount(server, { draftId: ID });
    await type("legalLastName", "Yeni");
    await click("#hcm-form-save");
    expect(said("contractEndDate")).toBe(words.RefusedDate);
    expect(marked("contractEndDate")).toBe(true);

    const node = shownBox("contractEndDate");
    node.focus();
    node.value = "abc";
    node.dispatchEvent(new Event("input", { bubbles: true }));
    expect(said("contractEndDate")).toBe("");
    expect(marked("contractEndDate")).toBe(false);

    node.blur();
    await settle();
    expect(said("contractEndDate")).toBe(words.FieldDateUnreadable);
    expect(marked("contractEndDate")).toBe(true);
  });

  it("takes the sentence back when the box is emptied and left after a date that could not be read", async () => {
    await mount(service({ draft: { ...FULL } }), { draftId: ID });
    await mistype("dateOfBirth", "31.02.abc");
    expect(said("dateOfBirth")).toBe(words.FieldDateUnreadable);

    await mistype("dateOfBirth", "");

    expect(said("dateOfBirth")).toBe("");
    expect(marked("dateOfBirth")).toBe(false);
    expect(shownBox("dateOfBirth").hasAttribute("aria-invalid")).toBe(false);
    expect(shownBox("dateOfBirth").hasAttribute("aria-describedby")).toBe(false);
  });

  it("drops a refused contract end date with the field when the contract gets no end date", async () => {
    const server = service({ draft: { ...FULL } });
    const form = await mount(server, { draftId: ID });
    await mistype("contractEndDate", "abc");
    expect(said("contractEndDate")).toBe(words.FieldDateUnreadable);

    await type("contractType", "indefinite");

    expect(shown('[data-field="contractEndDate"]')).toBe(false);
    expect(said("contractEndDate")).toBe("");
    expect(marked("contractEndDate")).toBe(false);
    expect(shownBox("contractEndDate").hasAttribute("aria-invalid")).toBe(false);
    expect(form.changes()).toEqual({ contractType: "indefinite", contractEndDate: null });
    await click("#hcm-form-save");
    expect(writes(server).pop().body.contractEndDate).toBeNull();
    expect(window.showToast).toHaveBeenLastCalledWith(words.DraftSaved, "success");
  });

  it("says where the focus stands that a date could not be read, until a date is chosen", async () => {
    await mount(service({ draft: { ...FULL } }), { draftId: ID });
    await mistype("plannedStartDate", "abc");

    expect(shownBox("plannedStartDate").getAttribute("aria-invalid")).toBe("true");
    expect(shownBox("plannedStartDate").getAttribute("aria-describedby")).toBe(feedbackOf("plannedStartDate").id);

    await type("plannedStartDate", "2027-04-01");
    expect(shownBox("plannedStartDate").hasAttribute("aria-invalid")).toBe(false);
    expect(shownBox("plannedStartDate").hasAttribute("aria-describedby")).toBe(false);
  });

  it("puts the state and the sentence of a select widget on the element the focus stands on", async () => {
    const names = ["legalEntityId", "organizationUnitId", "positionId"];
    let refuse = true;
    const server = service({
      draft: { ...FULL },
      answers: (method) => {
        if (method !== "PATCH" || !refuse) return null;
        refuse = false;
        return failed(400, "HCM_VALIDATION", { fields: names });
      }
    });
    await mount(server, { draftId: ID });
    await type("legalLastName", "Yeni");
    await click("#hcm-form-save");

    for (const name of names) {
      expect(selectionOf(name).getAttribute("aria-invalid"), name).toBe("true");
      expect(selectionOf(name).getAttribute("aria-describedby"), name).toBe(feedbackOf(name).id);
      expect(control(name).classList.contains("is-invalid"), name).toBe(true);
      expect(control(name).hasAttribute("aria-invalid"), name).toBe(false);
    }

    window.jQuery(control("positionId")).trigger("change");
    await settle();
    expect(selectionOf("positionId").hasAttribute("aria-invalid")).toBe(false);
    expect(selectionOf("positionId").hasAttribute("aria-describedby")).toBe(false);
  });

  it("keeps a saved date when text that cannot be read is typed into a field the check had marked", async () => {
    const server = service({
      draft: { ...FULL },
      answers: (method, url) => (url.endsWith("/check")
        ? ok({ ...ready, ready: false, errors: [{ field: "contractEndDate", reason: "afterStart" }] }) : null)
    });
    const form = await mount(server, { draftId: ID });
    await click("#hcm-step-review-trigger");
    await until(() => said("contractEndDate") === words.Reason_afterStart);

    await mistype("contractEndDate", "abc");

    expect(said("contractEndDate")).toBe(words.FieldDateUnreadable);
    expect(marked("contractEndDate")).toBe(true);
    expect(form.changes()).toEqual({});
  });

  it.each([[503, "DependencyUnavailable"], [403, "PermissionDenied"]])(
    "takes the skeleton away when the draft cannot be read (%i), and calls nothing saved", async (status, key) => {
      let skeletonWhileAsked = null;
      const server = service({
        answers: (method, url) => {
          if (!url.endsWith(`/drafts/api/${ID}`)) return null;
          skeletonWhileAsked = shown("#hcm-form-loading");
          return failed(status);
        }
      });
      await mount(server, { draftId: ID });

      expect(skeletonWhileAsked).toBe(true);
      expect(shown("#hcm-form-loading")).toBe(false);
      expect(messageKey()).toBe(key);
      await click("#hcm-form-save");
      expect(window.showToast).not.toHaveBeenCalled();
      expect(writes(server)).toHaveLength(0);
    });

  it("says that the draft is saved when the save button is pressed with nothing to send", async () => {
    const server = service({ draft: { ...FULL } });
    await mount(server, { draftId: ID });

    await click("#hcm-form-save");

    expect(writes(server)).toHaveLength(0);
    expect(window.showToast.mock.calls).toEqual([[words.DraftSaved, "success"]]);
    expect(messageKey()).toBe("");
  });

  it("says it once for two quick clicks on the save button", async () => {
    const server = service({ draft: { ...FULL } });
    await mount(server, { draftId: ID });
    await type("legalLastName", "Yeni");

    document.getElementById("hcm-form-save").click();
    document.getElementById("hcm-form-save").click();
    await until(() => window.showToast.mock.calls.length > 0);
    await settle();

    expect(writes(server)).toHaveLength(1);
    expect(window.showToast.mock.calls).toEqual([[words.DraftSaved, "success"]]);
  });

  it("takes an old red message away when there is nothing left to send", async () => {
    const server = service({ draft: { ...FULL } });
    await mount(server, { draftId: ID });
    await mistype("dateOfBirth", "31.02.abc");
    await click("#hcm-form-save");
    expect(messageKey()).toBe("ValidationFailed");

    await type("dateOfBirth", FULL.dateOfBirth);
    await click("#hcm-form-save");

    expect(writes(server)).toHaveLength(0);
    expect(window.showToast).toHaveBeenLastCalledWith(words.DraftSaved, "success");
    expect(messageKey()).toBe("");
  });

  it.each(["#hcm-step-review-trigger", "#hcm-step-job-trigger"])("takes the old red message away when the date is put back and a step is opened (%s)", async (step) => {
    const server = service({ draft: { ...FULL } });
    await mount(server, { draftId: ID });
    await mistype("dateOfBirth", "31.02.abc");
    await click("#hcm-form-save");
    await type("dateOfBirth", FULL.dateOfBirth);
    expect(messageKey()).toBe("ValidationFailed");

    await click(step);

    expect(messageKey()).toBe("");
    expect(writes(server)).toHaveLength(0);
  });

  it("keeps the red message while the date still cannot be read", async () => {
    const server = service({ draft: { ...FULL } });
    await mount(server, { draftId: ID });
    await mistype("dateOfBirth", "31.02.abc");
    await click("#hcm-form-save");

    await click("#hcm-step-review-trigger");

    expect(messageKey()).toBe("ValidationFailed");
  });

  it("keeps the message of a save that could not be made when a step is opened with nothing to send", async () => {
    const server = service({ draft: { ...FULL }, answers: (method) => (method === "PATCH" ? failed(503) : null) });
    await mount(server, { draftId: ID });
    await type("legalLastName", "Yeni");
    await click("#hcm-form-save");
    expect(messageKey()).toBe("DependencyUnavailable");

    await type("legalLastName", FULL.legalLastName);
    await click("#hcm-step-review-trigger");

    expect(messageKey()).toBe("DependencyUnavailable");
  });

  it("takes the red message of an empty form away when the date is deleted and the last step is opened", async () => {
    const server = service();
    await mount(server);
    await mistype("dateOfBirth", "31.02.abc");
    await click("#hcm-form-save");
    expect(messageKey()).toBe("ValidationFailed");

    await mistype("dateOfBirth", "");
    expect(messageKey()).toBe("ValidationFailed");
    await click("#hcm-step-review-trigger");

    expect(messageKey()).toBe("");
    expect(writes(server)).toHaveLength(0);
  });

  it("leaves the message of a draft that could not be read, and its reload button, when save is pressed", async () => {
    const server = service({ answers: (method, url) => (method === "GET" && url.endsWith(`/drafts/api/${ID}`) ? failed(400) : null) });
    await mount(server, { draftId: ID });
    expect(messageKey()).toBe("ValidationFailed");

    await click("#hcm-form-save");

    expect(messageKey()).toBe("ValidationFailed");
    expect(shown('#hcm-form-message [data-action="reload"]')).toBe(true);
    expect(writes(server)).toHaveLength(0);
  });

  // A date box is left while its calendar is open, or after the calendar was shut.
  const leaveWith = async (name, text, calendar) => {
    const node = shownBox(name);
    node.focus();
    if (calendar === "shut") control(name)._flatpickr.close();
    expect(control(name)._flatpickr.isOpen).toBe(calendar === "open");
    node.value = text;
    node.dispatchEvent(new Event("input", { bubbles: true }));
    node.blur();
    await settle();
  };
  const sentFor = (server, name) => writes(server).filter((r) => r.method === "PATCH" && name in r.body).map((r) => r.body[name]);

  it.each([["open", "abc"], ["open", "31.02.2027"], ["shut", "abc"], ["shut", "31.02.2027"]])(
    "never sends a start date that could not be read (calendar %s, %s)", async (calendar, text) => {
      const server = service({ draft: { ...FULL } });
      await mount(server, { draftId: ID });

      await leaveWith("plannedStartDate", text, calendar);
      await click("#hcm-form-save");

      expect(sentFor(server, "plannedStartDate")).toEqual([]);
      expect(server.stored.draft.plannedStartDate).toBe(FULL.plannedStartDate);
      expect(shownBox("plannedStartDate").getAttribute("aria-invalid")).toBe("true");
      expect(messageKey()).toBe("ValidationFailed");
    });

  it.each(["open", "shut"])("saves a typed start date and reads the lists again after it (calendar %s)", async (calendar) => {
    const server = service({ draft: { ...FULL } });
    await mount(server, { draftId: ID });
    const before = server.asked.length;

    await leaveWith("plannedStartDate", "01.04.2027", calendar);

    expect(sentFor(server, "plannedStartDate")).toEqual(["2027-04-01"]);
    const later = server.asked.slice(before);
    const saved = later.findIndex((r) => r.method === "PATCH");
    expect(later.slice(saved + 1).some((r) => r.url.endsWith("/options"))).toBe(true);
  });

  it.each(["open", "shut"])("sends an empty start date that the reader deleted (calendar %s)", async (calendar) => {
    const server = service({ draft: { ...FULL } });
    await mount(server, { draftId: ID });

    await leaveWith("plannedStartDate", "", calendar);

    expect(sentFor(server, "plannedStartDate")).toEqual([null]);
  });

  // A save asked for in the same moment as the box is left: the date has not been judged yet.
  it.each(["contractEndDate", "dateOfBirth"])("waits for %s to be judged before it saves", async (name) => {
    const server = service({ draft: { ...FULL } });
    const form = await mount(server, { draftId: ID });
    const node = shownBox(name);
    node.focus();
    node.value = "31.02.abc";
    node.dispatchEvent(new Event("input", { bubbles: true }));
    node.blur();

    await form.save();
    await settle();

    expect(sentFor(server, name)).toEqual([]);
    expect(node.getAttribute("aria-invalid")).toBe("true");
  });

  // The answer that opens the draft arrives just after the box is left, before the date has been judged.
  it("waits for a date left while the draft was being opened before it sends the first values", async () => {
    let release = null;
    const server = service({
      answers: (method, url) => (method === "POST" && url.endsWith("/drafts/api")
        ? new Promise((resolve) => { release = () => resolve(ok({ draftSessionId: ID, eTag: "\"1\"" })); }) : null)
    });
    await mount(server);
    await type("legalFirstName", "Yapay");
    await click("#hcm-form-save");
    await until(() => release !== null);

    const node = shownBox("plannedStartDate");
    node.focus();
    expect(control("plannedStartDate")._flatpickr.isOpen).toBe(true);
    node.value = "31.02.2027";
    node.dispatchEvent(new Event("input", { bubbles: true }));
    node.blur();
    release();
    await until(() => writes(server).some((r) => r.method === "PATCH"));
    await settle();

    expect(sentFor(server, "legalFirstName")).toEqual(["Yapay"]);
    expect(sentFor(server, "plannedStartDate")).toEqual([]);
    expect(node.getAttribute("aria-invalid")).toBe("true");
    expect(messageKey()).toBe("ValidationFailed");
  });

  // What the reader sees in a select box is what the widget drew, not the text of the option behind it.
  const drawnIn = (name) => document.querySelector(`[data-field="${name}"] .select2-selection__rendered`).textContent;

  it("draws the names in the select boxes when a draft is opened again", async () => {
    await mount(service({ draft: { ...FULL } }), { draftId: ID });

    expect(drawnIn("legalEntityId")).toContain("Deneme A.Ş.");
    expect(drawnIn("organizationUnitId")).toContain("Üretim");
    expect(drawnIn("positionId")).toContain("Uzman");
    for (const name of ["legalEntityId", "organizationUnitId", "positionId"]) expect(drawnIn(name), name).not.toContain("…");
  });

  it("draws in the company box that the name could not be read", async () => {
    const answers = (method, url) => (url.endsWith("lookup-validation") ? failed(503) : null);
    await mount(service({ draft: { ...FULL }, answers }), { draftId: ID });

    expect(drawnIn("legalEntityId")).toContain(words.NameUnavailable);
    expect(control("legalEntityId").value).toBe(COMPANY);
  });

  it("leaves the manager unsaid until a position is chosen, and says there is none only after that", async () => {
    const lists = { units: { state: "ok", items: [{ id: UNIT, name: "Üretim" }] }, positions: { state: "ok", items: [{ id: POSITION, name: "Uzman" }] } };
    const answers = (method, url) => (url.endsWith("/options") ? ok({ ...lists, manager: { state: "none" } }) : null);
    await mount(service({ draft: { ...FULL, positionId: null }, answers }), { draftId: ID });
    expect(document.getElementById("hcm-manager").textContent).toBe(words.ManagerAfterPosition);

    await type("positionId", POSITION);

    expect(document.getElementById("hcm-manager").textContent).toBe(words.ManagerNone);
  });
});

/* MOD-0251 DL-10, the form: the steps and their counts, saving on a step change, what is said where, the similar-person
   warning, the closed fields and the cancellation window. */
describe("hiring form: its steps, its warnings and its cancellation (DL-10)", () => {
  const badgeOf = (key) => document.querySelector(`[data-required-section-badge="${key}"]`).textContent;
  const marks = () => [...document.querySelectorAll('[data-step-status="review"]')];
  const warning = () => document.querySelector("[data-similar-warning]");
  const next = () => click('[data-step-move="next"]');
  const previous = () => click('[data-step-move="previous"]');
  // Seen by the reader: nothing around it is put away.
  const inSight = (node) => {
    for (let at = node; at && at.id !== "hcm-employee-form-page"; at = at.parentElement) {
      if (at.classList.contains("d-none") || at.hidden) return false;
    }
    return !!node;
  };

  it("says under the numbers, below the large width, the step that is chosen and only that one", async () => {
    await mount(service());
    const summaries = () => [...document.querySelectorAll("[data-step-summary]")];
    const seen = () => summaries().filter((summary) => !summary.classList.contains("d-none")).map((summary) => summary.dataset.stepSummary);
    expect(summaries().map((summary) => summary.dataset.stepSummary)).toEqual(["person", "job", "contact", "review"]);
    expect(seen()).toEqual(["person"]);
    await next();
    expect(seen()).toEqual(["job"]);
    expect(document.querySelector('[data-step-summary="job"]').textContent).toContain("2 / 4 · StepPlacement");
    await previous();
    expect(seen()).toEqual(["person"]);
  });

  it("counts each step's required fields, adds the end date of a fixed term and counts a refused field (AC-26)", async () => {
    await mount(service());
    expect([badgeOf("person"), badgeOf("job"), badgeOf("contact")]).toEqual(["0 / 7", "0 / 3", ""]);
    for (const [name, text] of [["legalEntityId", COMPANY], ["plannedStartDate", "2027-03-01"], ["workerType", "permanent"],
      ["legalFirstName", "Yapay"], ["legalLastName", "Aday"], ["dateOfBirth", "1990-12-05"], ["workEmail", "is@example.test"]]) {
      await type(name, text);
    }
    expect([badgeOf("person"), badgeOf("job")]).toEqual(["7 / 7", "0 / 3"]);
    await type("contractType", "fixed-term");
    expect(badgeOf("job")).toBe("1 / 4");
    await type("contractEndDate", "2027-12-31");
    expect(badgeOf("job")).toBe("2 / 4");

    const errorMark = () => document.querySelector('.bs-stepper-circle [data-required-section-error="person"]');
    expect(errorMark().classList.contains("d-none")).toBe(true);
    await type("workEmail", "bozuk");
    expect(badgeOf("person")).toBe("1");
    expect(errorMark().classList.contains("d-none")).toBe(false);
  });

  it("saves what changed at every step change, and asks nothing where nothing changed (AC-103)", async () => {
    const server = service({ draft: { ...FULL } });
    await mount(server, { draftId: ID });
    for (const key of ["job", "contact", "review", "person"]) {
      await stepTo(key);
      expect(atStep()).toBe(key);
    }
    expect(writes(server)).toHaveLength(0);

    await type("legalLastName", "Bir");
    await next();
    expect([atStep(), server.stored.draft.legalLastName]).toEqual(["job", "Bir"]);
    await type("workMode", "full-time");
    await next();
    expect([atStep(), server.stored.draft.workMode]).toEqual(["contact", "full-time"]);
    await type("personalEmail", "yeni@example.test");
    await next();
    expect([atStep(), server.stored.draft.personalEmail]).toEqual(["review", "yeni@example.test"]);
    await previous();
    expect(atStep()).toBe("contact");
    await type("mobilePhone", "+1 555.123.4567");
    await previous();
    expect([atStep(), server.stored.draft.mobilePhone]).toEqual(["job", "+1 555.123.4567"]);
    expect(control("mobilePhone").value).toBe("+1 555.123.4567");
    expect(writes(server)).toHaveLength(4);
    // A step change says the sentence on the page and gives no notification.
    expect(window.showToast).not.toHaveBeenCalled();
  });

  it("opens no draft on a form nobody typed into, whatever steps are opened (AC-103)", async () => {
    const server = service();
    await mount(server);
    for (const key of ["job", "contact", "review", "person"]) await stepTo(key);
    await next();
    expect(atStep()).toBe("job");
    expect(writes(server)).toHaveLength(0);
  });

  it.each([400, 409, 422])("opens the next step over a refusal the reader can put right (%i), and keeps what was typed", async (status) => {
    const server = service({ draft: { ...FULL }, answers: (method) => (method === "PATCH" ? failed(status, "HCM_VALIDATION") : null) });
    await mount(server, { draftId: ID });
    await type("legalLastName", "Yazılan");
    await next();
    expect(atStep()).toBe("job");
    expect(control("legalLastName").value).toBe("Yazılan");
    expect(messageKey()).not.toBe("");
    expect(window.showToast).not.toHaveBeenCalled();
  });

  it.each([[500, true], [0, true], [503, true], [401, false], [403, false], [404, false]])(
    "keeps the reader on the step after %i, with what was typed (notification: %s)", async (status, told) => {
      const server = service({
        draft: { ...FULL },
        answers: (method) => {
          if (method !== "PATCH") return null;
          return status === 0 ? Promise.reject(new TypeError("offline")) : failed(status);
        }
      });
      await mount(server, { draftId: ID });
      await type("legalLastName", "Yazılan");
      await next();
      expect(atStep()).toBe("person");
      expect(document.getElementById("hcm-step-person").classList.contains("active")).toBe(true);
      expect(control("legalLastName").value).toBe("Yazılan");
      expect(messageKey()).not.toBe("");
      expect(window.showToast.mock.calls).toEqual(told ? [[words.DraftSaveFailed, "error"]] : []);
    });

  it("takes quick step changes one after another, each saved once", async () => {
    let release;
    const server = service({
      draft: { ...FULL },
      answers: (method, url, body, stored) => (method === "PATCH" && !release
        ? new Promise((resolve) => { release = () => resolve(ok({ ...stored.draft, ...body, version: 2, eTag: "\"2\"" })); })
        : null)
    });
    await mount(server, { draftId: ID });
    await type("legalLastName", "Hızlı");
    for (let i = 0; i < 3; i += 1) document.querySelector('[data-step-move="next"]').click();
    await until(() => !!release);
    expect(atStep()).toBe("person");
    release();
    await until(() => atStep() === "review");
    await settle();
    expect(writes(server)).toHaveLength(1);
  });

  it("stays put when the first of quick step changes cannot be saved, and asks only once", async () => {
    let release;
    const server = service({
      draft: { ...FULL },
      answers: (method) => (method === "PATCH" && !release
        ? new Promise((resolve) => { release = () => resolve(failed(500, "HCM_UNEXPECTED")); })
        : null)
    });
    await mount(server, { draftId: ID });
    await type("legalLastName", "Hızlı");
    for (let i = 0; i < 3; i += 1) document.querySelector('[data-step-move="next"]').click();
    await until(() => !!release);
    release();
    await until(() => messageKey() === "RequestFailed");
    await settle();
    await settle();

    // The clicks behind it would have been answered with a saved draft; they are dropped with the one that failed.
    expect(writes(server)).toHaveLength(1);
    expect(atStep()).toBe("person");
  });

  it("makes all six choice boxes the same widget and says the two manager sentences apart (AC-103)", async () => {
    await mount(service());
    for (const name of ["legalEntityId", "workerType", "organizationUnitId", "positionId", "contractType", "workMode"]) {
      expect(window.jQuery(control(name)).data("select2"), name).toBeTruthy();
      const box = document.querySelector(`[data-field="${name}"] .select2-selection`);
      const names = box.getAttribute("aria-labelledby").split(" ");
      expect(document.getElementById(names[0]).getAttribute("for"), name).toBe(`hcm-${name}`);
    }
    // An empty box says "Select..." as the value it holds, the same in all six: a box given a placeholder of its own is
    // drawn by the theme in the colours of a closed one.
    const fresh = ["legalEntityId", "workerType", "organizationUnitId", "positionId", "contractType", "workMode"]
      .map((name) => document.querySelector(`[data-field="${name}"] .select2-selection__rendered`));
    expect(fresh.map((box) => box.textContent)).toEqual(Array(6).fill("SelectPlaceholder"));
    expect(document.querySelectorAll("#hcmEmployeeForm .select2-selection__placeholder")).toHaveLength(0);
    expect(words.ManagerAfterPosition).not.toBe(words.ManagerNone);
    // The box says what will come into it, in every language.
    const manager = { en: "manager", tr: "Yönetici", fr: "responsable", es: "responsable", zh: "经理", ar: "المدير", ru: "Руководитель" };
    for (const [lang, word] of Object.entries(manager)) {
      expect(resx(lang).ManagerAfterPosition, lang).toContain(word);
    }
  });

  it("says the same after the save button and after a step change while a date stands refused", async () => {
    const server = service({ draft: { ...FULL } });
    await mount(server, { draftId: ID });
    await mistype("dateOfBirth", "31.02.abc");
    await stepTo("job");
    expect(atStep()).toBe("job");
    expect(messageKey()).toBe("ValidationFailed");
    await click("#hcm-form-save");
    expect(messageKey()).toBe("ValidationFailed");
    expect(window.showToast).not.toHaveBeenCalled();
  });

  it("puts the message directly above the step's content, and the two arrows side by side on a phone", () => {
    for (const open of [false, true]) {
      const holder = document.createElement("div");
      holder.innerHTML = markup("", open);
      const content = holder.querySelector(".bs-stepper-content");
      expect(content.previousElementSibling.id).toBe("hcm-form-message");
      const back = holder.querySelector('[data-step-move="previous"]');
      const forward = holder.querySelector('.bs-stepper [data-step-move="next"]');
      const skip = holder.querySelector("[data-skip]").parentElement;
      expect(back.parentElement).toBe(forward.parentElement);
      // Below the medium width the shortcut takes a whole line after the two arrows.
      expect([...skip.classList]).toEqual(expect.arrayContaining(["col-12", "col-md-auto", "order-3", "order-md-2"]));
      expect([...back.classList]).toContain("order-1");
      expect([...forward.classList]).toEqual(expect.arrayContaining(["order-2", "ms-auto"]));
    }
  });

  it("marks a value the check refuses under its field and counts it, and only says a warning (AC-106)", async () => {
    const answer = {
      ...ready, ready: false,
      errors: [{ field: "workEmail", step: 1, reason: "notReferenceable" }],
      warnings: [{ field: "probationEndDate", step: 2, reason: "overSixMonths" }]
    };
    const server = service({ draft: { ...FULL }, answers: (m, url) => (url.endsWith("/check") ? ok(answer) : null) });
    await mount(server, { draftId: ID });
    const feedback = document.querySelector('[data-field="workEmail"] [data-feedback]');
    expect(feedback.textContent).toBe(words.Reason_notReferenceable);
    expect(control("workEmail").classList.contains("is-invalid")).toBe(true);
    expect(badgeOf("person")).toBe("1");

    const line = document.getElementById("hcm-probationEndDate-warning");
    expect(line.textContent).toBe(words.Reason_overSixMonths);
    expect(inSight(line)).toBe(true);
    expect(shownBox("probationEndDate").classList.contains("is-invalid")).toBe(false);
    expect(badgeOf("job")).toBe("4 / 4");
    await stepTo("review");
    expect(document.querySelector('[data-review="warnings"]').textContent).toContain(`${words.ProbationEndDate}: ${words.Reason_overSixMonths}`);
    await type("legalLastName", "Uyarıyla");
    await click("#hcm-form-save");
    expect(server.stored.draft.legalLastName).toBe("Uyarıyla");
    // A value typed since the check is not spoken for.
    await type("probationEndDate", "2027-06-01");
    expect(line.classList.contains("d-none")).toBe(true);
  });

  it("counts a date the check refuses in its step's badge (AC-106)", async () => {
    const answer = { ...ready, ready: false, errors: [{ field: "contractEndDate", step: 2, reason: "notAfterStart" }] };
    await mount(service({ draft: { ...FULL }, answers: (m, url) => (url.endsWith("/check") ? ok(answer) : null) }), { draftId: ID });
    expect(badgeOf("job")).toBe("1");
  });

  it.each([true, false])("says that rules on an unseen date of birth are not shown, only when so (%s)", async (hidden) => {
    const answer = { ...ready, ready: true, birthDateRulesHidden: hidden };
    const server = service({
      draft: { ...FULL, dateOfBirth: null, dateOfBirthOnRecord: true },
      answers: (m, url) => (url.endsWith("/check") ? ok(answer) : null)
    });
    await mount(server, { draftId: ID });
    const byField = document.querySelector("[data-birth-rules-hidden]");
    expect(byField.textContent.trim()).toBe("BirthDateRulesHidden");
    expect(inSight(byField)).toBe(hidden);
    await stepTo("review");
    expect(inSight(document.querySelector('[data-review="birth-rules"]'))).toBe(hidden);
    expect(document.getElementById("hcm-check-result").dataset.ready).toBe("true");
  });

  const candidate = (key, selectable, type = "employee") => ({
    key, type, fullName: `Aday ${key}`, employeeNumber: null, organizationUnit: { state: "none" }, status: "Active",
    reasons: ["sameEmail"], selectable
  });

  it("warns on the first step as the draft opens, until the decision is made (AC-107)", async () => {
    let decided = false;
    const server = service({
      draft: { ...FULL },
      answers: (method, url, body, stored) => {
        if (url.endsWith("/check")) {
          return ok({ ...ready, ready: decided, candidates: [candidate("c1", true)],
            decision: decided ? { state: "differentPerson" } : { state: "required" } });
        }
        if (!url.endsWith("/similar-person-decision")) return null;
        decided = true;
        return ok({ draft: stored.draft, candidates: null });
      }
    });
    await mount(server, { draftId: ID });
    expect(writes(server)).toHaveLength(0);
    expect(inSight(warning())).toBe(true);
    expect(warning().textContent).toContain(words.SimilarFound.replace("{0}", "1"));
    expect(warning().querySelector(".alert").classList.contains("alert-warning")).toBe(true);
    expect(marks().map((mark) => mark.textContent)).toEqual([words.DecisionNeeded, words.DecisionNeeded, words.DecisionNeeded]);
    // The empty count place before the mark is not drawn, so the mark stands in line with those of the other steps.
    const places = [...document.querySelectorAll('[data-required-section-badge="review"]')];
    expect(places).toHaveLength(2);
    expect(places.every((place) => place.textContent === "" && place.classList.contains("d-none"))).toBe(true);

    await click('[data-similar-warning] [data-step-move="review"]');
    expect(atStep()).toBe("review");
    await click('input[value=""]');
    await click('[data-action="decide"]');
    await until(() => decisionKey() === "DecisionSaved");
    expect(inSight(warning())).toBe(false);
    expect(marks().every((mark) => mark.classList.contains("d-none"))).toBe(true);
  });

  it.each([
    ["samePersonAlreadyEmployed", "DecisionAlreadyEmployed", "BadgeEmployed"],
    ["samePersonOpenRequest", "DecisionOpenRequest", "BadgeOpenRequest"]
  ])("keeps a red warning for %s and still offers the other choice (AC-107)", async (decision, sentence, badge) => {
    const answer = { ...ready, ready: false, candidates: [], decision: { state: decision, candidateKey: "gone" } };
    await mount(service({ draft: { ...FULL }, answers: (m, url) => (url.endsWith("/check") ? ok(answer) : null) }), { draftId: ID });
    expect(warning().querySelector(".alert").classList.contains("alert-danger")).toBe(true);
    expect(warning().textContent).toContain(words[sentence]);
    expect(marks()[0].textContent).toBe(words[badge]);
    await stepTo("review");
    expect(document.querySelector('input[name="hcm-candidate"][value=""]')).not.toBeNull();
    expect(document.querySelector("[data-decision-state]").textContent).toBe(words[sentence]);
  });

  it.each([
    ["employee", "Active", "BadgeEmployed", "SimilarFoundEmployed"],
    ["employee", "PendingStart", "BadgeEmployed", "SimilarFoundEmployed"],
    ["employee", "Cancelled", "BadgeOpenRequest", "SimilarFound"],
    ["directory", "Active", "BadgeOpenRequest", "SimilarFound"],
    ["request", "Draft", "BadgeOpenRequest", "SimilarFound"]
  ])("names what holds the candidate: %s, %s (AC-107)", async (type, status, badge, sentence) => {
    const answer = { ...ready, ready: false, candidates: [{ ...candidate("c1", false, type), status }], decision: { state: "required" } };
    await mount(service({ draft: { ...FULL }, answers: (m, url) => (url.endsWith("/check") ? ok(answer) : null) }), { draftId: ID });
    expect(warning().textContent).toContain(words[sentence].replace("{0}", "1"));
    await stepTo("review");
    expect(document.querySelector('[data-review="candidates"] .custom-option .badge').textContent).toBe(words[badge]);
  });

  it("says nothing about similar people where the search could not be made", async () => {
    const answer = { ...ready, ready: false, candidates: [candidate("c1", true)], decision: { state: "required" }, search: { state: "temporary" } };
    await mount(service({ draft: { ...FULL }, answers: (m, url) => (url.endsWith("/check") ? ok(answer) : null) }), { draftId: ID });
    expect(inSight(warning())).toBe(false);
  });

  it("takes the old warning off the first step when the check cannot be read, and reads it again", async () => {
    let failing = false;
    const asking = { ...ready, ready: false, candidates: [candidate("c1", true)], decision: { state: "required" } };
    const server = service({ draft: { ...FULL }, answers: (m, url) => (url.endsWith("/check") ? (failing ? failed(503) : ok(asking)) : null) });
    await mount(server, { draftId: ID });
    expect(inSight(warning())).toBe(true);
    failing = true;
    await type("workEmail", "baska@example.test");
    await click("#hcm-form-save");
    await until(() => checks(server) === 2);
    await settle();
    expect(inSight(warning())).toBe(false);

    failing = false;
    await click("#hcm-form-save");
    await until(() => checks(server) === 3);
    await until(() => inSight(warning()));
  });

  it("reads the check again after the work e-mail is saved (AC-107)", async () => {
    const server = service({ draft: { ...FULL } });
    await mount(server, { draftId: ID });
    expect(checks(server)).toBe(1);
    await type("workEmail", "baska@example.test");
    await click("#hcm-form-save");
    await until(() => checks(server) === 2);
  });

  it("keeps a mark that was not saved over a step change, calls nothing ready and asks before leaving (AC-111)", async () => {
    const answer = { ...ready, ready: true, candidates: [candidate("c1", true)], decision: { state: "differentPerson" } };
    const server = service({ draft: { ...FULL }, answers: (m, url) => (url.endsWith("/check") ? ok(answer) : null) });
    await mount(server, { draftId: ID, swal: async () => ({ isConfirmed: false }) });
    await stepTo("review");
    expect(document.getElementById("hcm-check-result").textContent).toBe(words.ReviewReady);
    await click('input[value="c1"]');
    expect(document.getElementById("hcm-check-result").textContent).toBe(words.ReviewNotReady);
    expect(inSight(document.querySelector('[data-review="decision"]'))).toBe(true);
    await stepTo("person");
    await stepTo("review");
    expect(document.querySelector('input[value="c1"]').checked).toBe(true);
    expect(document.querySelector('input[value="c1"]').closest(".custom-option").classList.contains("checked")).toBe(true);
    expect(document.getElementById("hcm-check-result").textContent).toBe(words.ReviewNotReady);
    await click("#hcm-form-leave");
    expect(window.Swal.fire).toHaveBeenCalledTimes(1);
    expect(navigated).toEqual([]);
  });

  it("drops a mark that was not saved once nobody is left to decide about", async () => {
    let corrected = false;
    const asking = { ...ready, ready: false, candidates: [candidate("c1", true)], decision: { state: "required" } };
    const server = service({ draft: { ...FULL }, answers: (m, url) => (url.endsWith("/check") ? ok(corrected ? ready : asking) : null) });
    await mount(server, { draftId: ID, swal: async () => ({ isConfirmed: false }) });
    await stepTo("review");
    await click('input[name="hcm-candidate"][value=""]');
    await stepTo("person");
    corrected = true;
    await type("workEmail", "duzeltildi@example.test");
    await stepTo("review");

    await until(() => document.getElementById("hcm-check-result").textContent === words.ReviewReady);
    expect(marks().every((mark) => mark.classList.contains("d-none"))).toBe(true);
    await click("#hcm-form-leave");
    expect(window.Swal.fire).not.toHaveBeenCalled();
    expect(navigated).toEqual(["/HCM/Employees"]);
  });

  it("asks for no closed field, saves none and counts none (AC-102)", async () => {
    const server = service();
    await mount(server, { open: true });
    const closed = [...document.querySelectorAll("[data-closed-field] input, [data-closed-field] select, [data-closed-field] textarea")];
    expect(closed).toHaveLength(53);
    expect(closed.every((field) => field.disabled && !field.required && !field.name && !field.value)).toBe(true);
    expect(counter()).toBe("0 / 10");
    await type("legalFirstName", "Yapay");
    // A closed box that holds something all the same (a script, the browser's own fill) still goes nowhere.
    closed.filter((field) => field.tagName !== "SELECT").forEach((field) => { field.value = "SIZAN"; });
    await click("#hcm-form-save");
    await stepTo("personal");
    await next();
    await next();
    await next();
    expect(atStep()).toBe("review");
    // What a draft holds, and what the request says about itself; nothing named after a closed field.
    for (const request of writes(server)) {
      expect(Object.keys(request.body).filter((key) => !(key in FULL) && !["idempotencyKey", "sourceContext"].includes(key))).toEqual([]);
    }
    expect(JSON.stringify(writes(server).map((request) => request.body))).not.toContain("SIZAN");
    expect(document.querySelector("#hcm-summary").innerHTML).not.toContain("hcm-x-");
    expect(document.querySelector("#hcm-summary").textContent).not.toContain("SIZAN");
    expect(server.asked.filter((r) => /systemUser|grade|country|skill|documentType/.test(r.url))).toEqual([]);
    expect(closed.every((field) => field.disabled)).toBe(true);
  });

  it("draws a value as text, never as markup, in the review (Ek-4)", async () => {
    await mount(service({ draft: { ...FULL, legalFirstName: "<img src=x>" } }), { draftId: ID });
    await stepTo("review");
    expect(reviewValue("legalFirstName")).toBe("<img src=x>");
    expect(document.querySelector("#hcm-summary img")).toBeNull();
  });

  it("draws the step list and the review cards with the shared parts, none written by hand (Ek-4)", () => {
    const views = fs.readdirSync(path.join(webRoot, "Views", "HCM", "Employees")).filter((name) => name.startsWith("_Form"));
    for (const name of views) {
      const text = read("Views", "HCM", "Employees", name);
      expect([name, /bs-stepper-header|backbone-preview-field|style="/.test(text)]).toEqual([name, false]);
    }
    expect(read("Views", "HCM", "Employees", "_Form.cshtml")).toContain("Components/Wizard/_StepList.cshtml");
    expect(read("Views", "HCM", "Employees", "_FormStepReview.cshtml")).toContain("Components/PreviewField/_PreviewCard.cshtml");
  });

  it("goes from a review card back to its step", async () => {
    await mount(service({ draft: { ...FULL } }), { draftId: ID });
    await stepTo("review");
    await click("#hcm-review-fix-job");
    expect(atStep()).toBe("job");
  });

  it("keeps the reason of a cancellation that failed, and forgets it once one succeeds (AC-105)", async () => {
    let status = 409;
    const server = service({
      draft: { ...FULL },
      answers: (method, url) => {
        if (!url.endsWith("/cancel")) return null;
        return status === 200 ? ok({ requestStatus: "Cancelled" }) : failed(status);
      }
    });
    const boxes = [];
    let reason = "Yanlış kişi";
    await mount(server, {
      draftId: ID,
      swal: async (given) => {
        const popup = document.createElement("div");
        popup.appendChild(document.createElement("textarea"));
        given.didOpen?.(popup);
        boxes.push(popup.querySelector("textarea").value);
        return { isConfirmed: true, value: reason };
      }
    });
    const cancel = () => click('#hcm-form-actions [data-action="cancel-draft"]');
    await cancel();
    expect(window.showToast).not.toHaveBeenCalled();
    expect(messageKey()).toBe("ConflictReload");
    status = 500;
    await cancel();
    expect(window.showToast.mock.calls).toEqual([[words.DraftCancelFailed, "error"]]);
    for (const refusedStatus of [401, 403]) {
      window.showToast.mockClear();
      status = refusedStatus;
      await cancel();
      expect(window.showToast).not.toHaveBeenCalled();
      expect(messageKey()).not.toBe("");
    }
    status = 200;
    await cancel();
    await until(() => navigated.length === 1);
    reason = "Başka";
    await cancel();
    expect(boxes).toEqual(["", "Yanlış kişi", "Yanlış kişi", "Yanlış kişi", "Yanlış kişi", ""]);
  });

  it("uses one word for the request in every text that names it", () => {
    expect(resx("tr").CandidateRequest).toBe("Açık işe giriş isteği");
    const index = read("Resources", "Views", "HCM", "Employees", "EmployeeMasterIndex.tr.resx");
    expect(index).toContain("işe giriş istekleri");
    expect(`${JSON.stringify(words)}${index}`).not.toMatch(/işe alım/i);
  });

  it("has the two permission sentences in all seven languages and gives the page every text picked by state", () => {
    for (const language of languages) {
      const shared = read("Resources", `SharedResource.${language}.resx`);
      for (const key of ["NoViewPermission", "AskManagerForPermission", "ErrorOccurred"]) {
        expect([language, new RegExp(`<data name="${key}"[^>]*>\\s*<value>[^<]+</value>`).test(shared)]).toEqual([language, true]);
      }
    }
    const bridge = read("Views", "HCM", "Employees", "_FormL10n.cshtml");
    const picked = [...read("wwwroot", "assets", "js", "HCM", "Employees", "form.js")
      .matchAll(/'((?:Decision|Badge|Draft|Manager|Candidate|Match|Similar)[A-Za-z]+)'/g)].map((match) => match[1]);
    expect(picked.length).toBeGreaterThan(20);
    expect([...new Set(picked)].filter((key) => !new RegExp(`\\b${key} = Localizer\\["`).test(bridge))).toEqual([]);
  });
});
