const fs = require("fs");
const path = require("path");
const vm = require("vm");

/*
 * MOD-0251 DL-2 — the employee list through the whole browser chain: the vendored jQuery and DataTables, the REAL
 * dt-defaults.js, diten-datatable.js factory, employee-ui.js and index.js, and the page's own filter markup.
 * Only the network is fake: jQuery.ajaxTransport for the list, fetch for the unit options.
 */
const webRoot = path.resolve(__dirname, "..");
const read = (...p) => fs.readFileSync(path.join(webRoot, ...p), "utf8");
const until = async (predicate, ms = 10000) => {
  const end = Date.now() + ms;
  while (Date.now() < end) { if (predicate()) return; await new Promise((r) => setTimeout(r, 10)); }
  throw new Error("timed out");
};
const razor = (name) => read("Views", "HCM", "Employees", name)
  .replace(/@\*[\s\S]*?\*@/g, "")
  .replace(/^@(using|inject|model)[^\n]*\n/gm, "")
  .replace(/@(?:Shared)?Localizer\["(\w+)"\]/g, "$1");

const words = {};
for (const key of [...read("Views", "HCM", "Employees", "_IndexL10n.cshtml").matchAll(/^\s+(\w+) = /gm)].map((m) => m[1])) words[key] = `L:${key}`;

const name = (value) => ({ state: "ok", name: value });
const ROWS = [
  { kind: "employee", id: "e-1", employeeNumber: "E-1", fullName: "<img src=x onerror=alert(1)>", organizationUnit: name("<b>Birim</b>"), position: name("<i>Poz</i>"), manager: name("<u>Yön</u>"), startDate: "2026-03-01", status: "Active", eTag: "\"1\"" },
  { kind: "request", id: "d-1", employeeNumber: "", fullName: "", organizationUnit: { state: "forbidden" }, position: { state: "unavailable" }, manager: { state: "none" }, startDate: null, status: "Draft", eTag: "\"1\"" },
  { kind: "employee", id: "e-2", employeeNumber: "E-2", fullName: "Yapay İki", organizationUnit: { state: "notFound" }, position: { state: "removed" }, manager: { state: "none" }, startDate: "2026-01-31", status: "SomethingNew", eTag: "\"1\"" }
];
const page = { items: ROWS, total: 3, filteredTotal: 3, directory: {} };
const ok = (data) => ({ status: 200, body: JSON.stringify({ isSuccessful: true, statusCode: 200, data, errors: [] }) });
const failed = (status, errors, extra) => ({ status, body: JSON.stringify({ isSuccessful: false, statusCode: status, data: null, errors, ...extra }) });
const UNITS = ok([{ id: "u-1", name: "Üretim" }, { id: "u-2", name: "Kalite" }]);

let pageListeners = [];
const unmount = () => {
  pageListeners.forEach(([type, fn, opts]) => document.removeEventListener(type, fn, opts));
  pageListeners = [];
};

const mount = async ({ list = () => ok(page), units = UNITS, canView = true } = {}) => {
  unmount();
  const addListener = document.addEventListener.bind(document);
  document.addEventListener = (type, fn, opts) => { pageListeners.push([type, fn, opts]); return addListener(type, fn, opts); };
  document.documentElement.setAttribute("lang", "tr");
  const headings = ["", "EmployeeNumber", "FullName", "OrganizationUnit", "Position", "Manager", "StartDate", "Status", "Actions"];
  document.body.innerHTML = razor("_Filter.cshtml")
    + `<div id="hcm-employee-registry-page" data-can-view="${canView}"><div id="hcm-registry-error" class="d-none"></div><div id="hcm-directory-message" class="d-none"></div>`
    + '<div class="card"><div class="card-datatable"><table id="dt-employees" data-dt-standard="v2" data-dt-data-mode="server" class="datatables-employees table border-top"><thead><tr>'
    + headings.map((h) => `<th>${h}</th>`).join("") + "</tr></thead></table></div></div></div>";

  class Modal { show() {} hide() {} static getInstance() { return null; } static getOrCreateInstance() { return new Modal(); } }
  class Tooltip { dispose() {} hide() {} static getInstance() { return null; } static getOrCreateInstance() { return new Tooltip(); } }
  const went = [];
  const location = { assign: (url) => went.push(url), href: "http://localhost/HCM/Employees", pathname: "/HCM/Employees", search: "" };
  window.L10n = words;
  const ctx = vm.createContext({
    window, document, navigator: window.navigator, console, setTimeout, clearTimeout,
    setInterval, clearInterval, requestAnimationFrame: (fn) => setTimeout(fn, 0), getComputedStyle: window.getComputedStyle.bind(window),
    bootstrap: {
      Collapse: { getOrCreateInstance: () => ({ toggle() {}, hide() {} }) },
      Offcanvas: { getOrCreateInstance: () => ({ show() {}, hide() {} }), getInstance: () => null },
      Modal, Tooltip
    }
  });
  // The page's script reads window.location and window.HcmEmployeeUi: a window of its own, over the real one.
  const pageWindow = new Proxy(window, {
    get: (target, key) => (key === "location" ? location : Reflect.get(target, key)),
    set: (target, key, value) => Reflect.set(target, key, value)
  });
  ctx.location = location;
  window.bootstrap = ctx.bootstrap;
  Object.getOwnPropertyNames(window).filter((k) => /^[A-Z]/.test(k) && typeof window[k] === "function" && !(k in ctx)).forEach((k) => { ctx[k] = window[k]; });
  ctx.self = ctx;
  ctx.Intl = Intl;
  const run = (rel) => vm.runInContext(read(...rel.split("/")), ctx, { filename: rel });
  run("wwwroot/assets/vendor/libs/jquery/jquery.js");
  ctx.$ = ctx.jQuery = ctx.window.jQuery || ctx.jQuery;
  run("wwwroot/assets/vendor/libs/datatables-bs5/datatables-bootstrap5.js");
  ctx.DataTable = ctx.DataTable || ctx.jQuery.fn.dataTable;
  run("wwwroot/assets/vendor/libs/datatables-buttons/buttons.colVis.js");
  run("wwwroot/assets/vendor/libs/datatables-colreorder-bs5/dataTables.colReorder.min.js");
  run("wwwroot/assets/js/dt-defaults.js");
  run("wwwroot/assets/js/diten-datatable.js");

  const requests = [];
  ctx.jQuery.ajaxTransport("+*", (options) => ({
    send(_headers, complete) {
      // Read at send time: this is the address the browser would ask for.
      requests.push(options.url);
      const answer = list(options.url);
      setTimeout(() => complete(answer.status, answer.status === 200 ? "OK" : "Error", { text: answer.body }, "Content-Type: application/json"), 0);
    },
    abort() {}
  }));
  const fetched = [];
  ctx.fetch = async (url, init) => {
    fetched.push({ url: String(url), headers: init?.headers });
    return { ok: units.status === 200, status: units.status, text: async () => units.body };
  };
  ctx.HcmWindow = pageWindow;
  run("wwwroot/assets/js/HCM/Employees/employee-ui.js");
  const scoped = `(function (window) { ${read("wwwroot", "assets", "js", "HCM", "Employees", "index.js")}\n })(HcmWindow);`;
  vm.runInContext(scoped, ctx, { filename: "index.js" });

  const screen = window.HcmEmployeeRegistry;
  await screen.init();
  await until(() => requests.length > 0);
  await new Promise((r) => setTimeout(r, 60));
  const table = () => ctx.jQuery("#dt-employees").DataTable();
  return { ctx, screen, table, requests, fetched, went };
};

afterEach(() => {
  unmount();
  delete window.HcmEmployeeRegistry;
  delete window.HcmEmployeeUi;
  delete window.L10n;
  document.body.innerHTML = "";
});

const cells = () => [...document.querySelectorAll("#dt-employees tbody tr")].map((tr) => [...tr.querySelectorAll("td")].map((td) => td.textContent.trim()));
const errorBox = () => document.getElementById("hcm-registry-error");

describe("HCM employee list", () => {
  it("bridges the name of the column order, which the list lets the reader change", () => {
    expect(read("Views", "HCM", "Employees", "_IndexL10n.cshtml")).toContain('ColumnOrder = SharedLocalizer["ColumnOrder"].Value,');
  });

  it("asks the service for one page and draws every state without markup from a name", async () => {
    const { requests } = await mount();
    await until(() => cells().length === 3);

    expect(requests[0].startsWith("/HCM/Employees/api?")).toBe(true);
    expect(requests[0]).toContain("start=0");
    expect(requests[0]).toContain("orderBy=fullName");
    expect(requests[0]).toContain("orderDir=asc");

    expect(document.querySelectorAll("#dt-employees tbody img, #dt-employees tbody b, #dt-employees tbody i:not(.bx):not(.icon-base), #dt-employees tbody u")).toHaveLength(0);
    const [first, second, third] = cells();
    expect(first[2]).toBe("<img src=x onerror=alert(1)>");
    expect(first[3]).toBe("<b>Birim</b>");
    expect(first[4]).toBe("<i>Poz</i>");
    expect(first[5]).toBe("<u>Yön</u>");
    expect(first[6]).toBe("01.03.2026");
    expect(first[7]).toBe("L:StatusActive");
    expect(second[1]).toBe("L:NumberOnApproval");
    expect(second[2]).toBe("L:UnnamedDraft");
    expect(second[3]).toBe("L:NameForbidden");
    expect(second[4]).toBe("L:NameUnavailable");
    expect(third[3]).toBe("L:NameNotFound");
    expect(third[4]).toBe("L:NameRemoved");
    expect(third[7]).toBe("");
    expect(second[5]).toBe("L:NoManager");
    // The name opens what the row's action opens.
    expect([...document.querySelectorAll("#dt-employees tbody td a.text-break")].map((a) => a.getAttribute("href")))
      .toEqual(["/HCM/Employees/Details/e-1", "/HCM/Employees/Requests/d-1", "/HCM/Employees/Details/e-2"]);
    expect(document.querySelector("#dt-employees .dt-checkboxes")).toBeNull();
    expect(document.querySelector(".add-new")).toBeNull();
  });

  it("draws no link on a name for a reader who may not open it", async () => {
    await mount({ canView: false });
    await until(() => cells().length === 3);

    expect(document.querySelector("#dt-employees tbody td a.text-break")).toBeNull();
  });

  it.each([
    [{ organizationUnits: "ok", positions: "forbidden" }, "L:NameForbidden: platform.positions.read"],
    [{ organizationUnits: "forbidden", positions: "forbidden" }, "L:NameForbidden: platform.organization-units.read, platform.positions.read"],
    [{ organizationUnits: "unavailable", positions: "ok" }, ""]
  ])("names the permission that is missing for %j", async (directory, message) => {
    await mount({ list: () => ok({ ...page, directory }) });
    await until(() => cells().length === 3);

    const box = document.getElementById("hcm-directory-message");
    expect(box.textContent).toBe(message);
    expect(box.classList.contains("d-none")).toBe(message === "");
  });

  it("opens the profile of an employee and the summary of a request", async () => {
    const { went } = await mount();
    await until(() => document.querySelectorAll("#dt-employees .js-quick-view").length === 3);

    document.querySelectorAll("#dt-employees .js-quick-view")[0].click();
    document.querySelectorAll("#dt-employees .js-quick-view")[1].click();

    expect(went).toEqual(["/HCM/Employees/Details/e-1", "/HCM/Employees/Requests/d-1"]);
    expect(document.body.innerHTML).not.toContain('"/HCM/Employees/e-1"');
  });

  it("sends the search with no bare apostrophe", async () => {
    const { table, requests } = await mount();
    await until(() => cells().length === 3);

    table().search("O'Brien's").draw();
    await until(() => requests.length > 1);

    const last = requests[requests.length - 1];
    expect(last).toContain("search=O%27Brien%27s");
    expect(last).not.toContain("'");
  });

  it("sends the applied filters by key, a multiple one repeated", async () => {
    const { ctx, requests } = await mount();
    await until(() => document.querySelectorAll("#filterUnit option").length === 2);

    ctx.jQuery("#filterStatus").val(["Draft", "Active"]);
    ctx.jQuery("#filterUnit").val(["u-2"]);
    ctx.jQuery("#filterView").val("approval");
    document.getElementById("btnFilterApply").click();
    await until(() => requests.length > 1);

    const last = requests[requests.length - 1];
    expect(last).toContain("status=Draft&status=Active");
    expect(last).toContain("organizationUnitId=u-2");
    expect(last).toContain("view=approval");
  });

  it("reads the unit options as the array the service answers, with the caller's headers", async () => {
    const { fetched } = await mount();
    await until(() => document.querySelectorAll("#filterUnit option").length === 2);

    expect([...document.querySelectorAll("#filterUnit option")].map((o) => o.textContent)).toEqual(["Üretim", "Kalite"]);
    expect(fetched.map((f) => f.url)).toContain("/HCM/Employees/api/organization-units");
    expect(fetched[0].headers).toBeDefined();
  });

  it.each([[403, "L:UnitFilterForbidden"], [503, "L:UnitFilterUnavailable"], [500, "L:UnitFilterUnavailable"]])(
    "says why the units cannot be offered on %i instead of an empty list", async (status, sentence) => {
      await mount({ units: failed(status, ["Forbidden"]) });
      const message = document.getElementById("hcm-unit-filter-message");
      await until(() => message.textContent !== "");

      expect(message.textContent).toBe(sentence);
      expect(message.classList.contains("d-none")).toBe(false);
      expect(document.querySelector("#filterUnit").closest(".filter-chip").classList.contains("d-none")).toBe(true);
    });

  it.each([
    [500, ["HCM_PROTECTED_FIELD_UNREADABLE"], "L:ErrorProtectedUnreadable"],
    [503, ["HCM_DEPENDENCY_UNAVAILABLE"], "L:ErrorDependency"],
    [400, ["Length must be between 1 and 100."], "L:ErrorBadRequest"],
    [403, undefined, "L:ErrorForbidden"],
    [401, ["Server sentence."], "L:ErrorUnauthorized"],
    [500, ["HCM_SOMETHING_NEW"], "L:ErrorServer"],
    [503, undefined, "L:ErrorUnavailable"]
  ])("writes its own sentence for %i %j", async (status, errors, sentence) => {
    await mount({ list: () => failed(status, errors, { message: "HCM draft dependency unavailable." }) });
    await until(() => errorBox().textContent !== "");

    expect(errorBox().textContent).toBe(sentence);
    for (const secret of ["HCM draft dependency unavailable.", "HCM_", "Length must be", String(status)]) {
      expect(document.body.textContent).not.toContain(secret);
    }
  });

  it("offers no file of the list and no way to a create form", async () => {
    await mount();
    await until(() => cells().length === 3);
    document.querySelectorAll(".dt-export-collection-btn, .buttons-collection").forEach((button) => button.click());
    await new Promise((r) => setTimeout(r, 40));

    expect(document.querySelectorAll(".buttons-csv, .buttons-excel, .buttons-pdf, .buttons-print, .dt-export-csv, .dt-export-excel, .dt-export-pdf, .dt-export-print")).toHaveLength(0);
    const source = read("wwwroot", "assets", "js", "HCM", "Employees", "index.js");
    expect(source).toContain("exportPermitted: false");
    expect(source).toContain("addNewText: ''");
    expect(source).not.toMatch(/Employees\/Create|btnCreate|addButton|createUrl/i);
    const views = fs.readdirSync(path.join(webRoot, "Views", "HCM", "Employees"));
    expect(views.filter((file) => /^(Create|_Draft)/.test(file))).toEqual([]);
  });

  it("asks for both keys before it draws any of the three pages", () => {
    const controller = read("Controllers", "HCM", "EmployeesController.cs");
    for (const [view, key] of [["Index.cshtml", "mod0251.employee.search"], ["Details.cshtml", "mod0251.employee.view"], ["Request.cshtml", "mod0251.employee.view"]]) {
      const source = read("Views", "HCM", "Employees", view);
      expect(source).toContain('Layout = "_LayoutTenantShell"');
      const gate = source.indexOf("PermissionClaims.HasPermission");
      expect(source).toContain(`HasPermission(User, "${key}")`);
      expect(source).toContain('HasPermission(User, "mod0251.employee.read-tenant-wide")');
      expect(source.indexOf("<div")).toBeGreaterThan(gate);
      expect(source).toContain("_AccessDenied");
      expect(source).not.toMatch(/Permission denied|>\s*403/);
    }
    expect(controller).toContain('"mod0251.employee.read-tenant-wide"');
    expect(controller).not.toMatch(/\[HttpGet\("\{employeeId:guid\}"\)\]|\[HttpGet\("Create"\)\]/);
  });

  it("has the same, filled keys in all seven languages and says kiracı in Turkish", () => {
    for (const resource of ["EmployeeMasterIndex", "EmployeeMasterDetail"]) {
      const entries = (lang) => [...read("Resources", "Views", "HCM", "Employees", `${resource}.${lang}.resx`)
        .matchAll(/<data name="(\w+)"[^>]*>\s*<value>([\s\S]*?)<\/value>/g)].map((m) => [m[1], m[2]]);
      const english = entries("en").map(([key]) => key).sort();
      for (const lang of ["tr", "fr", "es", "zh", "ar", "ru"]) {
        const found = entries(lang);
        expect(found.map(([key]) => key).sort(), `${resource}.${lang}`).toEqual(english);
        expect(found.filter(([, value]) => !value.trim()), `${resource}.${lang}`).toEqual([]);
      }
      expect(entries("tr").filter(([, value]) => /tenant/i.test(value))).toEqual([]);
    }
  });

  it("explains the employee screens in all seven languages", () => {
    const keys = ["Purpose", "Audience", "Step1Title", "Step1", "Step2Title", "Step2", "Step3Title", "Step3"];
    for (const lang of ["en", "tr", "fr", "es", "zh", "ar", "ru"]) {
      const help = read("Resources", `PageHelpResource.${lang}.resx`);
      const missing = keys.filter((key) => !new RegExp(`<data name="Help\\.EMPLOYEEMASTER\\.${key}"[^>]*>\\s*<value>\\s*[^<\\s]`).test(help));
      expect(missing, lang).toEqual([]);
    }
  });

  it("uses the pack's word for a start that is awaited, apart from the ready view", () => {
    const word = (lang, key) => read("Resources", "Views", "HCM", "Employees", `EmployeeMasterIndex.${lang}.resx`)
      .match(new RegExp(`<data name="${key}"[^>]*>\\s*<value>([^<]*)</value>`))[1];
    expect(word("tr", "StatusPendingStart")).toBe("Başlangıcı bekliyor");
    for (const lang of ["en", "tr", "fr", "es", "zh", "ar", "ru"]) {
      expect(word(lang, "StatusPendingStart"), lang).not.toBe(word(lang, "ViewStartingSoon"));
    }
  });
});
