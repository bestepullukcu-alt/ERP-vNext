const fs = require("fs");
const path = require("path");
const vm = require("vm");

/*
 * SYNC S1B (CT decision 2026-11-14, step 0) — the list component's optional scope root, measured through the whole
 * browser chain: the vendored jQuery, DataTables, Buttons and ColReorder, the REAL dt-defaults.js toolbar and the REAL
 * diten-datatable.js factory. Only the network and the personalization client are fake.
 *
 *   · two lists on ONE page, each with its own `root`: the filter button, Save View, Add New, the filter bar (host,
 *     Apply, Reset) of a list drive THAT list only — the other list's rows, buttons and saved view are untouched;
 *   · a single list WITHOUT a root behaves as before (the document is its scope);
 *   · a root that is not an element is refused.
 *
 * The two lists deliberately use the SAME default ids inside their roots (inlineFilterHost, inlineFilterCollapse,
 * btnFilterApply, btnFilterReset): what tells them apart is the root, nothing else.
 */
const repoRoot = path.resolve(__dirname, "..", "..", "..");
const web = (...p) => path.join(repoRoot, "frontend", "Diten.Web", ...p);
const read = (...p) => fs.readFileSync(web(...p), "utf8");
const until = async (predicate, ms = 10000) => {
  const end = Date.now() + ms;
  while (Date.now() < end) { if (predicate()) return; await new Promise((r) => setTimeout(r, 10)); }
  throw new Error("timed out");
};
const tick = () => new Promise((r) => setTimeout(r, 30));

const ROWS = {
  "/a": [{ id: "a1", name: "Alpha", kind: "x" }, { id: "a2", name: "Beta", kind: "y" }, { id: "a3", name: "Gamma", kind: "x" }],
  "/b": [{ id: "b1", name: "Delta", kind: "x" }, { id: "b2", name: "Epsilon", kind: "y" }]
};

const card = (key, withIds) => `<div class="card" id="root-${key}">`
  + `<div id="inlineFilterHost"${withIds ? "" : ""}><div class="collapse" id="inlineFilterCollapse">`
  + `<select id="filterKind${key}"><option value=""></option><option value="x">x</option><option value="y">y</option></select>`
  + `<button type="button" id="btnFilterApply">Apply</button><a href="#" id="btnFilterReset">Reset</a></div></div>`
  + `<div class="card-datatable"><table id="dt-${key}" data-dt-standard="v2" data-dt-data-mode="client" class="table border-top">`
  + "<thead><tr><th></th><th>Name</th><th>Kind</th><th>Actions</th></tr></thead></table></div></div>";

let pageListeners = [];
const unmountPreviousPage = () => {
  pageListeners.forEach(([type, fn, opts]) => document.removeEventListener(type, fn, opts));
  pageListeners = [];
};

/** Mounts a page with the lists named in `keys`; `rooted` says whether each list is handed its own root. */
const mount = async (keys, rooted) => {
  unmountPreviousPage();
  const addListener = document.addEventListener.bind(document);
  document.addEventListener = (type, fn, opts) => { pageListeners.push([type, fn, opts]); return addListener(type, fn, opts); };
  document.body.innerHTML = keys.map((k) => card(k)).join("");

  class Modal { show() {} hide() {} static getInstance() { return null; } static getOrCreateInstance() { return new Modal(); } }
  class Tooltip { constructor() {} dispose() {} hide() {} static getInstance() { return null; } static getOrCreateInstance() { return new Tooltip(); } }
  const collapses = [];
  const ctx = vm.createContext({
    window, document, navigator: window.navigator, location: window.location, console, setTimeout, clearTimeout,
    setInterval, clearInterval, requestAnimationFrame: (fn) => setTimeout(fn, 0), getComputedStyle: window.getComputedStyle.bind(window),
    bootstrap: {
      Collapse: { getOrCreateInstance: (el) => ({ toggle() { collapses.push(["toggle", el]); }, hide() { collapses.push(["hide", el]); } }) },
      Offcanvas: { getOrCreateInstance: () => ({ show() {}, hide() {} }), getInstance: () => null },
      Modal, Tooltip
    }
  });
  window.bootstrap = ctx.bootstrap;
  Object.getOwnPropertyNames(window).filter((k) => /^[A-Z]/.test(k) && typeof window[k] === "function" && !(k in ctx)).forEach((k) => { ctx[k] = window[k]; });
  ctx.self = ctx;
  const run = (rel) => vm.runInContext(read(...rel.split("/")), ctx, { filename: rel });
  run("wwwroot/assets/vendor/libs/jquery/jquery.js");
  ctx.$ = ctx.jQuery = ctx.window.jQuery || ctx.jQuery;
  run("wwwroot/assets/vendor/libs/datatables-bs5/datatables-bootstrap5.js");
  ctx.DataTable = ctx.DataTable || ctx.jQuery.fn.dataTable;
  run("wwwroot/assets/vendor/libs/datatables-buttons/buttons.colVis.js");
  run("wwwroot/assets/vendor/libs/datatables-colreorder-bs5/dataTables.colReorder.min.js");
  run("wwwroot/assets/js/dt-defaults.js");
  run("wwwroot/assets/js/diten-datatable.js");

  ctx.jQuery.ajaxTransport("+*", (options) => ({
    send(_headers, complete) {
      const body = JSON.stringify({ isSuccessful: true, statusCode: 200, data: ROWS[options.url.split("?")[0]] || [], errors: [] });
      setTimeout(() => complete(200, "OK", { text: body }, "Content-Type: application/json"), 0);
    },
    abort() {}
  }));
  window.showToast = () => {};
  window.CurrentLanguage = "en";
  window.CurrentUser = { tenantId: "t-1" };
  window.L10n = { Actions: "Actions", AddNew: "Add", Filter: "Filter", SaveView: "Save view", RecordSaved: "Saved", Reset: "Reset" };
  window.Permissions = { has: () => true };
  const personalization = { loads: [], saves: [] };
  window.personalizationClient = {
    getViews: async (moduleKey, pageKey) => { personalization.loads.push(moduleKey + "/" + pageKey); return []; },
    saveView: async (payload) => { personalization.saves.push(payload.moduleKey + "/" + payload.pageKey); return payload; }
  };

  const added = {};
  const lists = {};
  for (const key of keys) {
    added[key] = 0;
    lists[key] = await window.DitenDataTable.createList(Object.assign({
      tableEl: document.getElementById("dt-" + key),
      dataMode: "client",
      ajax: { url: "/" + key, type: "GET" },
      toolbar: { addNewText: "Add " + key, onAddNew: () => { added[key] += 1; }, exportColumns: [1, 2], colvisColumns: [1, 2] },
      filters: { fields: [{ id: "filterKind" + key, key: "kind", kind: "single" }] },
      savedView: { moduleKey: "Test", pageKey: "List-" + key, saveViewColumnIndexes: [1, 2], defaultVisibleColumnIndexes: [1, 2], baseOrder: [[1, "asc"]] },
      config: {
        order: [[1, "asc"]],
        columns: [{ data: "id" }, { data: "name" }, { data: "kind" }, { data: "id" }],
        columnDefs: [{ targets: 0, className: "control", orderable: false, searchable: false, render: () => "" }, { targets: -1, orderable: false, searchable: false, render: () => "" }]
      }
    }, rooted ? { root: document.getElementById("root-" + key) } : {}));
  }
  await until(() => keys.every((k) => document.querySelectorAll("#dt-" + k + " tbody tr").length === ROWS["/" + k].length));
  await tick();
  const root = (key) => document.getElementById("root-" + key);
  const names = (key) => [...document.querySelectorAll("#dt-" + key + " tbody tr td:nth-child(2)")].map((td) => td.textContent);
  const saveHidden = (key) => root(key).querySelector(".dt-save-filter-btn").classList.contains("d-none");
  return { lists, added, personalization, collapses, root, names, saveHidden };
};

describe("two lists on one page, each in its own root", () => {
  test("every list has its own toolbar and its own filter bar under it", async () => {
    const page = await mount(["a", "b"], true);
    ["a", "b"].forEach((key) => {
      const r = page.root(key);
      expect(r.querySelectorAll(".dt-filter-btn").length, key).toBe(1);
      expect(r.querySelectorAll(".dt-save-filter-btn").length, key).toBe(1);
      expect(r.querySelectorAll(".add-new").length, key).toBe(1);
      // the filter host was moved under THIS list's toolbar row — it is still inside its root, after the toolbar
      const host = r.querySelector("#inlineFilterHost");
      const toolbarRow = r.querySelector(".dt-filter-btn").closest(".dt-layout-row") || r.querySelector(".dt-filter-btn").closest(".row");
      expect(host.previousElementSibling, key).toBe(toolbarRow);
      expect(page.saveHidden(key), key).toBe(true);
    });
    expect(page.personalization.loads).toEqual(["Test/List-a", "Test/List-b"]);
  });

  test("Add New, the filter button, Apply, Save View and Reset of one list drive that list only", async () => {
    const page = await mount(["a", "b"], true);
    const a = page.root("a");
    const b = page.root("b");

    b.querySelector(".add-new").click();
    expect(page.added).toEqual({ a: 0, b: 1 });
    a.querySelector(".add-new").click();
    expect(page.added).toEqual({ a: 1, b: 1 });

    // the filter button opens ITS list's collapse
    b.querySelector(".dt-filter-btn").click();
    expect(page.collapses.at(-1)).toEqual(["toggle", b.querySelector("#inlineFilterCollapse")]);

    // B's filter, B's Apply: B's rows change, A's do not; only B's Save View shows
    b.querySelector("#filterKindb").value = "y";
    b.querySelector("#btnFilterApply").click();
    await tick();
    expect(page.names("b")).toEqual(["Epsilon"]);
    expect(page.names("a")).toEqual(["Alpha", "Beta", "Gamma"]);
    expect(page.saveHidden("b")).toBe(false);
    expect(page.saveHidden("a")).toBe(true);
    expect(page.lists.b.appliedFilters.kind).toBe("y");
    expect(page.lists.a.appliedFilters.kind || "").toBe("");

    // B's Save View stores B's page key, hides B's button; A is not saved
    b.querySelector(".dt-save-filter-btn").click();
    await tick();
    expect(page.personalization.saves).toEqual(["Test/List-b"]);
    expect(page.saveHidden("b")).toBe(true);

    // A's Apply filters A; B keeps its own filter
    a.querySelector("#filterKinda").value = "x";
    a.querySelector("#btnFilterApply").click();
    await tick();
    expect(page.names("a")).toEqual(["Alpha", "Gamma"]);
    expect(page.names("b")).toEqual(["Epsilon"]);
    expect(page.saveHidden("a")).toBe(false);
    expect(page.saveHidden("b")).toBe(true);

    // B's Reset brings B back to its baseline; A stays filtered
    b.querySelector("#btnFilterReset").click();
    await tick();
    expect(page.names("b")).toEqual(["Delta", "Epsilon"]);
    expect(page.names("a")).toEqual(["Alpha", "Gamma"]);
  });
});

describe("a single list without a root", () => {
  test("behaves as before: the document is its scope", async () => {
    const page = await mount(["a"], false);
    const a = page.root("a");
    expect(document.querySelectorAll(".dt-filter-btn").length).toBe(1);
    a.querySelector(".add-new").click();
    expect(page.added).toEqual({ a: 1 });
    expect(page.saveHidden("a")).toBe(true);
    a.querySelector("#filterKinda").value = "x";
    document.getElementById("btnFilterApply").click();
    await tick();
    expect(page.names("a")).toEqual(["Alpha", "Gamma"]);
    expect(page.saveHidden("a")).toBe(false);
    document.getElementById("btnFilterReset").click();
    await tick();
    expect(page.names("a")).toEqual(["Alpha", "Beta", "Gamma"]);
    expect(page.saveHidden("a")).toBe(true);
  });

  test("a root that is not an element is refused", async () => {
    await mount(["a"], false);
    await expect(window.DitenDataTable.createList({ tableEl: document.getElementById("dt-a"), dataMode: "client", root: "#root-a" }))
      .rejects.toThrow("root must be an element");
  });
});

describe("no page hands a root today except a page with a second list", () => {
  test("every createList caller is listed; a root is given only where the page has more than one list", () => {
    const callers = [];
    const walk = (dir) => fs.readdirSync(dir, { withFileTypes: true }).forEach((entry) => {
      const full = path.join(dir, entry.name);
      if (entry.isDirectory()) { if (entry.name !== "vendor") { walk(full); } return; }
      if (!entry.name.endsWith(".js") || entry.name === "diten-datatable.js") { return; }
      const text = fs.readFileSync(full, "utf8").split("\n").filter((line) => !/^\s*(\/\/|\*|\/\*)/.test(line)).join("\n");
      if (!/\.createList\(\s*\{/.test(text)) { return; }
      callers.push({ file: path.relative(web("wwwroot", "assets", "js"), full).replace(/\\/g, "/"), rooted: /\n\s*root:\s/.test(text) });
    });
    walk(web("wwwroot", "assets", "js"));
    expect(callers.length).toBeGreaterThanOrEqual(50);
    expect(callers.filter((c) => c.rooted).map((c) => c.file).sort()).toEqual(ROOTED_CALLERS);
  });
});

/** The pages whose SECOND list stands on createList with its own root (SYNC S1B steps 1–3). Grows only with such a page. */
const ROOTED_CALLERS = ["CRM/PotentialThresholds/history.js", "CRM/PotentialThresholds/index.js", "CRM/VisitEvidenceFlags/index.js", "CRM/VisitEvidenceFlags/rep-summary.js", "CRM/VisitEvidenceSettings/settings-tables.js"];
