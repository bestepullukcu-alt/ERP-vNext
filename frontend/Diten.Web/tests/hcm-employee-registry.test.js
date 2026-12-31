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
  // A clock that only goes forward, and one more look at the end: the wall clock can jump.
  const end = performance.now() + ms;
  while (performance.now() < end) { if (predicate()) return; await new Promise((r) => setTimeout(r, 10)); }
  if (predicate()) return;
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

// The list and its filter as the application draws them (kept in step by EmployeeReadMarkupTests); every text is its key.
const drawn = (name) => fs.readFileSync(path.join(webRoot, "..", "Diten.Web.Tests", "HCM", "Fixtures", `${name}.html`), "utf8")
  .replace(/<partial [^>]*\/>/g, "");
const COMPANIES = [{ id: "c-1", name: "Birinci Şirket" }, { id: "c-2", name: "<b>İkinci</b>" }];

const mount = async ({ list = () => ok(page), units = UNITS, canView = true, canCreate = false, account = false, companies = true } = {}) => {
  unmount();
  const addListener = document.addEventListener.bind(document);
  document.addEventListener = (type, fn, opts) => { pageListeners.push([type, fn, opts]); return addListener(type, fn, opts); };
  document.documentElement.setAttribute("lang", "tr");
  const host = new DOMParser().parseFromString(drawn(account ? "employee-list-open" : "employee-list-closed"), "text/html");
  const registry = host.getElementById("hcm-employee-registry-page");
  registry.setAttribute("data-can-view", String(canView));
  registry.setAttribute("data-can-create", String(canCreate));
  if (!companies) { registry.setAttribute("data-can-read-companies", "false"); host.getElementById("filterCompany")?.closest(".filter-chip").remove(); }
  document.body.innerHTML = host.body.innerHTML;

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
    return { ok: units.status === 200, status: units.status, redirected: !!units.redirected, url: units.url || "", text: async () => units.body };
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
// The cell of a column, told by the column's name: the row starts with the row control.
const at = (name) => window.HcmEmployeeRegistry._test.columns.findIndex((column) => column.name === name);

describe("HCM employee list", () => {
  it("keeps only the name and the actions on a narrow screen, as the reference list does, and breaks no word", async () => {
    await mount();
    const { columns, columnDefs } = window.HcmEmployeeRegistry._test;
    const always = columnDefs.filter((def) => /(^| )all( |$)/.test(def.className || "")).map((def) => def.targets);
    expect(columns[2].name).toBe("fullName");
    expect(always).toEqual([2, -1]);
    // The status goes under the row only after the other columns have.
    expect(columnDefs.find((def) => def.targets === at("status")).responsivePriority).toBe(3);
    const header = read("Views", "HCM", "Employees", "_DataTable.cshtml");
    expect([...header.matchAll(/Localizer\["(\w+)"\]\.Value, CssClass = "all"/g)].map((m) => m[1])).toEqual(["FullName"]);
    expect([...document.querySelectorAll("#dt-employees tbody td .text-break")]).toHaveLength(0);
  });

  it("says that there is no manager only for a row that has a position", async () => {
    const none = { state: "none" };
    await mount({ list: () => ok({ ...page, items: [{ ...ROWS[0], id: "d-2", position: none, manager: none }, { ...ROWS[0], manager: none }] }) });
    await until(() => document.querySelectorAll("#dt-employees tbody tr").length === 2);

    const cellsOf = (name) => [...document.querySelectorAll("#dt-employees tbody tr")].map((tr) => tr.querySelectorAll("td")[at(name)].textContent);
    expect(cellsOf("position")).toEqual(["—", "<i>Poz</i>"]);
    expect(cellsOf("manager")).toEqual(["—", "L:NoManager"]);
  });

  it("says the status under the name on a phone, and not twice in the detail of a row", async () => {
    await mount({ canCreate: true });
    const { columnDefs, statusBadge } = window.HcmEmployeeRegistry._test;
    const drawName = (row) => columnDefs.find((def) => def.targets === at("fullName")).render(row.fullName, "display", row);
    const holder = document.createElement("div");
    holder.innerHTML = drawName({ id: "e-1", kind: "employee", fullName: "Yapay Bir", status: "Active" });

    const under = holder.querySelector("[data-narrow-status]");
    expect([...under.classList]).toEqual(["d-block", "d-sm-none", "mt-1"]);
    expect(under.innerHTML).toBe(statusBadge("Active"));
    expect(under.textContent).toBe("L:StatusActive");
    // Sorting and searching read the name alone.
    expect(columnDefs.find((def) => def.targets === at("fullName")).render("Yapay Bir", "sort", { fullName: "Yapay Bir", status: "Active" })).toBe("Yapay Bir");

    // The detail window draws the same cell; the status column says it there.
    const modal = document.createElement("div");
    modal.innerHTML = `<div class="modal-body">${holder.innerHTML}</div>`;
    document.body.appendChild(modal);
    modal.dispatchEvent(new window.Event("show.bs.modal", { bubbles: true }));
    expect(modal.querySelector("[data-narrow-status]")).toBeNull();
    expect(modal.textContent).toContain("Yapay Bir");
    // Only the window that opens is touched: the rows of the list keep theirs.
    expect(document.querySelectorAll("#dt-employees tbody [data-narrow-status]").length).toBeGreaterThan(0);
    modal.remove();
  });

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
    // The name is the first thing of its cell; on a phone the status stands under it.
    const names = () => [...document.querySelectorAll("#dt-employees tbody tr")]
      .map((tr) => tr.querySelectorAll("td")[at("fullName")].firstElementChild.textContent);
    expect(names()[0]).toBe("<img src=x onerror=alert(1)>");
    expect(first[at("organizationUnit")]).toBe("<b>Birim</b>");
    expect(first[at("position")]).toBe("<i>Poz</i>");
    expect(first[at("manager")]).toBe("<u>Yön</u>");
    expect(first[at("startDate")]).toBe("01.03.2026");
    expect(first[at("status")]).toBe("L:StatusActive");
    expect(second[at("employeeNumber")]).toBe("L:NumberOnApproval");
    expect(names()[1]).toBe("L:UnnamedDraft");
    expect(second[at("organizationUnit")]).toBe("L:NameForbidden");
    expect(second[at("position")]).toBe("L:NameUnavailable");
    expect(third[at("organizationUnit")]).toBe("L:NameNotFound");
    expect(third[at("position")]).toBe("L:NameRemoved");
    expect(third[at("status")]).toBe("");
    expect(second[at("manager")]).toBe("L:NoManager");
    // The name opens what the row's action opens.
    expect([...document.querySelectorAll("#dt-employees tbody td a[href^=\"/HCM/\"]")].map((a) => a.getAttribute("href")))
      .toEqual(["/HCM/Employees/Details/e-1", "/HCM/Employees/Requests/d-1", "/HCM/Employees/Details/e-2"]);
    expect(document.querySelector("#dt-employees .dt-checkboxes")).toBeNull();
    expect(document.querySelector(".add-new")).toBeNull();
  });

  it("draws no link on a name for a reader who may not open it", async () => {
    await mount({ canView: false });
    await until(() => cells().length === 3);

    expect(document.querySelector("#dt-employees tbody td a[href^=\"/HCM/\"]")).toBeNull();
  });

  it.each([
    [{ organizationUnits: "ok", positions: "forbidden" }],
    [{ organizationUnits: "forbidden", positions: "forbidden" }]
  ])("says a missing permission in the cell only and names none for %j", async (directory) => {
    await mount({ list: () => ok({ ...page, directory }) });
    await until(() => cells().length === 3);

    expect(document.getElementById("hcm-directory-message")).toBeNull();
    expect(cells()[1][at("organizationUnit")]).toBe("L:NameForbidden");
    expect(document.body.textContent).not.toMatch(/(platform|mdm|mod0251)\.[a-z]/);
  });

  const withCompany = () => ({
    ...page,
    legalEntityOptions: COMPANIES,
    items: [{ ...ROWS[0], legalEntity: name("Birinci Şirket") }, { ...ROWS[1], legalEntity: { state: "unavailable" } }, { ...ROWS[2], legalEntity: { state: "forbidden" } }]
  });

  it("writes the company of a row and offers the companies the service answers", async () => {
    await mount({ list: () => ok(withCompany()) });
    await until(() => cells().length === 3);

    expect(cells().map((row) => row[at("legalEntity")])).toEqual(["Birinci Şirket", "L:NameUnavailable", "L:NameForbidden"]);
    const options = [...document.querySelectorAll("#filterCompany option")];
    expect(options.map((o) => [o.value, o.textContent])).toEqual([["c-1", "Birinci Şirket"], ["c-2", "<b>İkinci</b>"]]);
    expect(document.querySelector("#filterCompany").closest(".filter-chip").classList.contains("d-none")).toBe(false);
  });

  it("filters by company at the service, a multiple one repeated, and keeps every offer", async () => {
    const { ctx, requests } = await mount({ list: () => ok(withCompany()) });
    await until(() => cells().length === 3);

    ctx.jQuery("#filterCompany").val(["c-1", "c-2"]);
    document.getElementById("btnFilterApply").click();
    await until(() => requests.length > 1);

    expect(requests[requests.length - 1]).toContain("legalEntityId=c-1&legalEntityId=c-2");
    await until(() => cells().length === 3);
    expect(document.querySelectorAll("#filterCompany option")).toHaveLength(2);
    expect([...document.querySelectorAll("#filterCompany option:checked")].map((o) => o.value)).toEqual(["c-1", "c-2"]);
  });

  it("asks again without the company when the service can no longer name the companies", async () => {
    let readable = true;
    const { ctx, requests } = await mount({ list: () => ok(readable ? withCompany() : { ...page, legalEntityOptions: null }) });
    await until(() => cells().length === 3);

    readable = false;
    const before = requests.length;
    ctx.jQuery("#filterCompany").val(["c-1"]);
    document.getElementById("btnFilterApply").click();
    await until(() => requests.length > before + 1);

    expect(requests[before]).toContain("legalEntityId=c-1");
    expect(requests[requests.length - 1]).not.toContain("legalEntityId");
  });

  /* What the box shows and what is asked for are the same, also when the companies could not be named for a while. */
  const viewByCompany = () => {
    window.personalizationClient = { getViews: async () => [{ id: "v-1", isDefault: true, viewDefinition: { filters: { legalEntityId: ["c-1"] } } }] };
  };
  // Waits until the list has stopped asking; a list that never stops is the failure.
  const settled = async (requests) => {
    for (let turn = 0; turn < 12; turn += 1) {
      const seen = requests.length;
      await new Promise((resolve) => setTimeout(resolve, 150));
      if (requests.length === seen) return seen;
    }
    throw new Error(`the list keeps asking: ${requests.length} requests`);
  };
  const boxed = (ctx) => ctx.jQuery("#filterCompany").val();
  const hidden = () => document.querySelector("#filterCompany").closest(".filter-chip").classList.contains("d-none");

  it("shows the company of a saved view in the box it filters by", async () => {
    viewByCompany();
    try {
      const { ctx, requests } = await mount({ list: () => ok(withCompany()) });
      await until(() => cells().length === 3);
      await settled(requests);

      expect(boxed(ctx)).toEqual(["c-1"]);
      expect(requests.every((url) => url.includes("legalEntityId=c-1"))).toBe(true);
    } finally {
      delete window.personalizationClient;
    }
  });

  it("writes the applied company into the box when companies can be named again, and asks once more for it", async () => {
    viewByCompany();
    let readable = false;
    try {
      const { ctx, requests, table } = await mount({ list: () => ok(readable ? withCompany() : { ...page, legalEntityOptions: null }) });
      await settled(requests);
      expect(requests[requests.length - 1]).not.toContain("legalEntityId");
      expect(hidden()).toBe(true);

      readable = true;
      const before = requests.length;
      table().ajax.reload();
      await settled(requests);

      // The reload itself leaves the company out; the one that follows carries it.
      expect(requests.slice(before).map((url) => url.includes("legalEntityId=c-1"))).toEqual([false, true]);
      expect(boxed(ctx)).toEqual(["c-1"]);
      expect(hidden()).toBe(false);
    } finally {
      delete window.personalizationClient;
    }
  });

  // The one extra request fails; the service is then without names once and well again: the filter must come back.
  it("brings the company filter back after the extra request got no list", async () => {
    viewByCompany();
    let mode = "unnamed";
    let dropped = false;
    const unnamed = { ...page, legalEntityOptions: null };
    const list = (url) => {
      const carried = url.includes("legalEntityId");
      if (mode === "unnamed") return ok(unnamed);
      if (mode === "extra fails" && carried) return { status: 500, body: {} };
      if (mode === "well again" && carried && !dropped) { dropped = true; return ok(unnamed); }
      return ok(withCompany());
    };
    try {
      const { ctx, requests, table } = await mount({ list });
      await settled(requests);
      mode = "extra fails";
      table().ajax.reload();
      await settled(requests);

      mode = "well again";
      table().ajax.reload();
      await settled(requests);

      expect(requests[requests.length - 1]).toContain("legalEntityId=c-1");
      expect(boxed(ctx)).toEqual(["c-1"]);
      expect(hidden()).toBe(false);
    } finally {
      delete window.personalizationClient;
    }
  });

  it("stops asking where companies are named only for a list that is not filtered by one", async () => {
    viewByCompany();
    try {
      const { requests } = await mount({ list: (url) => ok(url.includes("legalEntityId") ? { ...page, legalEntityOptions: null } : withCompany()) });
      await settled(requests);

      expect(requests[requests.length - 1]).not.toContain("legalEntityId");
      expect(hidden()).toBe(true);
    } finally {
      delete window.personalizationClient;
    }
  });

  it("offers no company filter when the service answers none, and drops one that was carried along", async () => {
    const { screen, requests } = await mount({ list: () => ok({ ...page, legalEntityOptions: null }) });
    await until(() => cells().length === 3);

    expect(document.querySelector("#filterCompany").closest(".filter-chip").classList.contains("d-none")).toBe(true);
    const settings = { url: "/HCM/Employees/api?start=0&legalEntityId=c-1&legalEntityId=c-2&status=Draft" };
    screen._test.prepareRequest(null, settings);
    expect(settings.url).toBe("/HCM/Employees/api?start=0&status=Draft");
    expect(requests[0]).not.toContain("legalEntityId");
  });

  it("opens the list without a company filter for a reader who may not see companies, the column saying so", async () => {
    const list = () => ok({ ...page, legalEntityOptions: null, items: [{ ...ROWS[0], legalEntity: { state: "forbidden" } }] });
    await mount({ list, companies: false });
    await until(() => cells().length === 1);

    expect(document.getElementById("filterCompany")).toBeNull();
    expect(cells()[0][at("legalEntity")]).toBe("L:NameForbidden");
  });

  it("has the account column only with the setting on, with nothing in it yet", async () => {
    const without = await mount();
    await until(() => cells().length === 3);
    expect(at("account")).toBe(-1);
    expect(without.table().columns().count()).toBe(10);

    const { table } = await mount({ account: true });
    await until(() => cells().length === 3);
    expect(at("account")).toBe(at("status") - 1);
    expect(table().columns().count()).toBe(11);
    // It is there to be chosen; it is not shown before there is something to show.
    expect(table().column("account:name").visible()).toBe(false);
  });

  it("writes a dash for the number of a request that was closed before it got one", async () => {
    await mount({ list: () => ok({ ...page, items: [{ ...ROWS[1], status: "Cancelled" }] }) });
    await until(() => cells().length === 1);

    expect(cells()[0][at("employeeNumber")]).toBe("—");
  });

  /* A view holds its columns by number: one saved before the columns changed would hide the wrong one. */
  it.each([[false, "EmployeeList"], [true, "EmployeeListWithAccount"]])("asks for a saved view under the name of its own columns (account column: %s)", async (account, key) => {
    const asked = [];
    window.personalizationClient = {
      getViews: async (moduleKey, pageKey) => {
        asked.push([moduleKey, pageKey]);
        return pageKey === "Employees" ? [{ id: "old", isDefault: true, viewDefinition: { colVis: { 3: false } } }] : [];
      }
    };
    try {
      const { table } = await mount({ account });
      await until(() => cells().length === 3);

      expect(asked).toEqual([["HCM", key]]);
      expect(table().column(at("legalEntity")).visible()).toBe(true);
    } finally {
      delete window.personalizationClient;
    }
  });

  it("lets the employee number be moved, and neither the first nor the last column", async () => {
    const { table } = await mount();
    await until(() => cells().length === 3);

    // What the column order works on, read from the built table.
    const movable = table().columns(table().settings()[0]._colReorder.c.columns).indexes().toArray();
    expect(movable).toEqual([1, 2, 3, 4, 5, 6, 7, 8]);
    expect(at("employeeNumber")).toBe(1);
    expect(at("action")).toBe(9);
  });

  it("opens with a saved view that filters by company for a reader who may not see companies, and does not send it", async () => {
    window.personalizationClient = {
      getViews: async () => [{ id: "v-1", isDefault: true, viewDefinition: { filters: { legalEntityId: ["c-1"], status: ["Draft"] } } }]
    };
    try {
      const { requests } = await mount({ companies: false, list: () => ok({ ...page, legalEntityOptions: null }) });
      await until(() => cells().length === 3);

      // The view itself was taken: its other filter is in the request.
      expect(requests[0]).toContain("status=Draft");
      expect(requests.every((url) => !url.includes("legalEntityId"))).toBe(true);
      expect(errorBox().textContent).toBe("");
    } finally {
      delete window.personalizationClient;
    }
  });

  it.each([
    [() => ok({ ...page, items: [], total: 0, filteredTotal: 0 }), "L:DtEmptyTable"],
    [() => ok({ ...page, items: [], total: 5, filteredTotal: 0 }), "L:DtZeroRecords"]
  ])("writes the page's own sentence in an empty list", async (list, sentence) => {
    await mount({ list });
    await until(() => document.querySelector("#dt-employees tbody td")?.textContent.trim() === sentence);
    const bridge = read("Views", "HCM", "Employees", "_IndexL10n.cshtml");
    expect(bridge).toContain('DtEmptyTable = Localizer["EmptyState"].Value,');
    expect(bridge).toContain('DtZeroRecords = Localizer["FilteredEmptyState"].Value,');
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

  it.each([[403, ["L:NameForbidden", "L:AskManagerForPermission"]], [503, ["L:UnitFilterUnavailable"]], [500, ["L:UnitFilterUnavailable"]]])(
    "says why the units cannot be offered on %i instead of an empty list", async (status, sentences) => {
      await mount({ units: failed(status, ["Forbidden"]) });
      const message = document.getElementById("hcm-unit-filter-message");
      await until(() => message.textContent !== "");

      // One sentence under the other, none glued to the next.
      expect([...message.querySelectorAll(":scope > .d-block")].map((line) => line.textContent)).toEqual(sentences);
      expect(message.textContent).toBe(sentences.join(""));
      expect(message.classList.contains("d-none")).toBe(false);
      expect(document.querySelector("#filterUnit").closest(".filter-chip").classList.contains("d-none")).toBe(true);
    });

  it("says that the session is over when the list or its units end on the sign-in page", async () => {
    const page = { status: 200, redirected: true, url: "http://localhost/account/login?ReturnUrl=%2F", body: "\n<!DOCTYPE html><html></html>" };
    await mount({ units: page });
    const units = document.getElementById("hcm-unit-filter-message");
    await until(() => units.textContent !== "");
    expect(units.textContent).toBe("L:ErrorUnauthorized");

    await mount({ list: () => page });
    await until(() => errorBox().textContent !== "");
    expect(errorBox().textContent).toBe("L:ErrorUnauthorized");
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

  it("offers no file of the list, and the new-record button only with both keys (Ek-14)", async () => {
    await mount();
    await until(() => cells().length === 3);
    document.querySelectorAll(".dt-export-collection-btn, .buttons-collection").forEach((button) => button.click());
    await new Promise((r) => setTimeout(r, 40));
    expect(document.querySelectorAll(".buttons-csv, .buttons-excel, .buttons-pdf, .buttons-print, .dt-export-csv, .dt-export-excel, .dt-export-pdf, .dt-export-print")).toHaveLength(0);
    expect(read("wwwroot", "assets", "js", "HCM", "Employees", "index.js")).toContain("exportPermitted: false");
    expect(document.querySelector(".add-new")).toBeNull();

    const { went } = await mount({ canCreate: true });
    await until(() => document.querySelector(".add-new") !== null);
    expect(document.querySelector(".add-new").textContent).toContain("L:NewEmployee");
    document.querySelector(".add-new").click();
    expect(went).toEqual(["/HCM/Employees/Create"]);

    const view = read("Views", "HCM", "Employees", "Index.cshtml");
    const rule = view.slice(view.indexOf("var canCreate ="), view.indexOf("}", view.indexOf("var canCreate =")));
    expect(rule).toContain('HasPermission(User, "mod0251.employee.create_draft")');
    expect(rule).toContain('HasPermission(User, "mod0251.employee.read-tenant-wide")');
    expect(rule).toContain("&&");
  });

  it("opens the caller's own draft in the form and everyone else's request in its summary (Ek-14)", async () => {
    const draft = (id, isOwnDraft) => ({ ...ROWS[1], id, fullName: `Taslak ${id}`, isOwnDraft });
    const rows = [draft("mine", true), draft("theirs", false), { ...ROWS[0], isOwnDraft: false }];
    const list = () => ok({ ...page, items: rows });
    const links = () => [...document.querySelectorAll("#dt-employees tbody td a[href^=\"/HCM/\"]")].map((a) => a.getAttribute("href")).sort();

    const { went } = await mount({ list, canCreate: true });
    await until(() => cells().length === 3);
    expect(links()).toEqual(["/HCM/Employees/Details/e-1", "/HCM/Employees/Edit/mine", "/HCM/Employees/Requests/theirs"]);
    document.querySelector('#dt-employees .js-quick-view[data-id="mine"]').click();
    expect(went).toEqual(["/HCM/Employees/Edit/mine"]);

    // Without the key of the form the own draft is read like any other request.
    await mount({ list, canCreate: false });
    await until(() => cells().length === 3);
    expect(links()).toEqual(["/HCM/Employees/Details/e-1", "/HCM/Employees/Requests/mine", "/HCM/Employees/Requests/theirs"]);

    // The key of the form alone opens the own draft and nothing else.
    await mount({ list, canCreate: true, canView: false });
    await until(() => cells().length === 3);
    expect(links()).toEqual(["/HCM/Employees/Edit/mine"]);
  });

  it("asks for both keys before it draws any of the five pages", () => {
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
    for (const view of ["Create.cshtml", "Edit.cshtml"]) {
      const source = read("Views", "HCM", "Employees", view);
      expect(source).toContain('Layout = "_LayoutTenantShell"');
      const gate = source.indexOf("PermissionClaims.HasPermission");
      expect(source).toContain('HasPermission(User, "mod0251.employee.create_draft")');
      expect(source).toContain('HasPermission(User, "mod0251.employee.read-tenant-wide")');
      expect(source.indexOf('<partial name="~/Views/HCM/Employees/_Form.cshtml"')).toBeGreaterThan(source.indexOf("return;"));
      expect(source.indexOf("return;")).toBeGreaterThan(gate);
      expect(source).toContain("_AccessDenied");
    }
    expect(controller).toContain('"mod0251.employee.read-tenant-wide"');
    expect(controller).not.toMatch(/\[HttpGet\("\{employeeId:guid\}"\)\]/);
  });

  // localization-standard: what a button or an action says is in title case, in the languages that have letter cases.
  // Short joining words stay small, as in the shared "Back to List".
  it("writes every button and action of the employee screens in title case", () => {
    const buttons = {
      EmployeeDraftCreate: ["CancelDraft", "CancelDraftKeep", "Fix", "Leave", "Next", "Previous", "Reload", "SaveDecision", "SaveDraft",
        "SeeRecords", "SkipToReview", "UnsavedChangesConfirm", "UnsavedChangesStay", "AddPerson", "AddSchool", "AddJob", "AddSkill",
        "AddLanguage", "AddCertificate", "AddFile"],
      EmployeeMasterDetail: ["CancelDraft", "CancelDraftKeep", "HistoryMore"],
      EmployeeMasterIndex: ["NewEmployee", "EditDraft", "ViewRequest", "ViewProfile"]
    };
    const small = {
      en: ["a", "and", "in", "of", "on", "the", "to"], tr: ["ve"], fr: ["de", "et", "la", "le", "les", "sur", "un", "une", "à"],
      es: ["a", "de", "e", "el", "en", "la", "los"], ru: ["в", "и", "к"]
    };
    const lower = [];
    for (const [resource, keys] of Object.entries(buttons)) {
      for (const lang of Object.keys(small)) {
        const xml = read("Resources", "Views", "HCM", "Employees", `${resource}.${lang}.resx`);
        for (const key of keys) {
          const value = new RegExp(`<data name="${key}"[^>]*>\\s*<value>([\\s\\S]*?)</value>`).exec(xml)[1];
          value.split(/[\s,]+/).filter(Boolean).forEach((word, index) => {
            const first = word[0];
            if (first !== first.toLocaleUpperCase(lang) && (index === 0 || !small[lang].includes(word))) lower.push(`${lang} ${key}: ${word}`);
          });
        }
      }
    }
    expect(lower).toEqual([]);
  });

  it("has the same, filled keys in all seven languages and says kiracı in Turkish", () => {
    for (const resource of ["EmployeeMasterIndex", "EmployeeMasterDetail", "EmployeeDraftCreate"]) {
      const entries = (lang) => [...read("Resources", "Views", "HCM", "Employees", `${resource}.${lang}.resx`)
        .matchAll(/<data name="(\w+)"[^>]*>\s*<value>([\s\S]*?)<\/value>/g)].map((m) => [m[1], m[2]]);
      const english = entries("en").map(([key]) => key).sort();
      for (const lang of ["tr", "fr", "es", "zh", "ar", "ru"]) {
        const found = entries(lang);
        expect(found.map(([key]) => key).sort(), `${resource}.${lang}`).toEqual(english);
        expect(found.filter(([, value]) => !value.trim()), `${resource}.${lang}`).toEqual([]);
      }
      expect(entries("tr").filter(([, value]) => /tenant/i.test(value))).toEqual([]);
      // No sentence of the screens writes the name of a permission, in any of the seven.
      for (const lang of ["en", "tr", "fr", "es", "zh", "ar", "ru"]) {
        expect(entries(lang).filter(([, value]) => /(mod0251|mdm|platform)\./i.test(value)), `${resource}.${lang}`).toEqual([]);
      }
    }
  });

  it("says a shared word the same way on the form, the list and the profile, in all seven languages", () => {
    // Left apart on purpose: the form's word for an unread name stands for a unit and a company too, and the two cancel
    // windows are two windows.
    const apart = ["CancelDraftKeep", "CancelDraftText", "CancelReason", "CancelReasonInvalid"];
    const entries = (resource, lang) => new Map([...read("Resources", "Views", "HCM", "Employees", `${resource}.${lang}.resx`)
      .matchAll(/<data name="([\w.]+)"[^>]*>\s*<value>([\s\S]*?)<\/value>/g)].map((m) => [m[1], m[2]]));
    const differing = new Map();
    for (const lang of ["en", "tr", "fr", "es", "zh", "ar", "ru"]) {
      const screens = ["EmployeeDraftCreate", "EmployeeMasterDetail", "EmployeeMasterIndex"].map((resource) => entries(resource, lang));
      for (const key of new Set(screens.flatMap((words) => [...words.keys()]))) {
        const said = new Set(screens.filter((words) => words.has(key)).map((words) => words.get(key)));
        if (said.size > 1) differing.set(key, [...(differing.get(key) || []), lang]);
      }
    }
    expect([...differing].filter(([key]) => !apart.includes(key))).toEqual([]);
    // A word kept apart that no longer differs in any language has no place in the list.
    expect(apart.filter((key) => !differing.has(key))).toEqual([]);
  });

  it("explains the employee screens in all seven languages", () => {
    const keys = ["Purpose", "Audience", "Step1Title", "Step1", "Step2Title", "Step2", "Step3Title", "Step3"];
    for (const lang of ["en", "tr", "fr", "es", "zh", "ar", "ru"]) {
      const help = read("Resources", `PageHelpResource.${lang}.resx`);
      const missing = keys.filter((key) => !new RegExp(`<data name="Help\\.EMPLOYEEMASTER\\.${key}"[^>]*>\\s*<value>\\s*[^<\\s]`).test(help));
      expect(missing, lang).toEqual([]);
      const form = [...keys, "Step4Title", "Step4"]
        .filter((key) => !new RegExp(`<data name="Help\\.EMPLOYEEFORM\\.${key}"[^>]*>\\s*<value>\\s*[^<\\s]`).test(help));
      expect(form, lang).toEqual([]);
      expect(read("Resources", `SharedResource.${lang}.resx`)).toMatch(/<data name="Nav\.Page\.EMPLOYEEFORM"[^>]*>\s*<value>[^<\s]/);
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
