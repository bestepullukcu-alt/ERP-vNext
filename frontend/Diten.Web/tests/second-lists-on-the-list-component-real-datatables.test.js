const fs = require("fs");
const path = require("path");
const vm = require("vm");

/*
 * SYNC S1B (CT decision 2026-11-14, steps 1–3) — a page's SECOND table on the shared list component, measured through
 * the whole browser chain: the vendored jQuery, DataTables, Buttons and ColReorder, the REAL dt-defaults.js toolbar, the
 * REAL diten-datatable.js factory and the page's REAL second-table script. Only the network and the personalization
 * client are fake.
 *
 * Each case mounts a PRIMARY list (the standard toolbar: filter, Save View, Add New — no root, as every page's own list)
 * and the page's second table in its own pane, then checks:
 *   · the wire is what it was before the move (the request, the rows, the page's callbacks);
 *   · the second table's toolbar is its own: no filter button, no Add New — and (owner decision 2026-11-14) the standard
 *     Save View button, which saves under the table's OWN page key and never touches the primary list's;
 *   · nothing the reader does on the second table reaches the primary list's buttons, and the reverse.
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

let pageListeners = [];
const unmountPreviousPage = () => {
  pageListeners.forEach(([type, fn, opts]) => document.removeEventListener(type, fn, opts));
  pageListeners = [];
};

const PRIMARY_ROWS = [{ id: "p1", name: "Alpha", kind: "x" }, { id: "p2", name: "Beta", kind: "y" }];

/**
 * Mounts the vendored chain, a primary list in #pane-primary and `secondHtml` in #pane-second; `answer(url)` gives the
 * body of every list request that is not the primary's. Returns the context and what the network saw.
 */
const mountPage = async (secondHtml, answer) => {
  unmountPreviousPage();
  const addListener = document.addEventListener.bind(document);
  document.addEventListener = (type, fn, opts) => { pageListeners.push([type, fn, opts]); return addListener(type, fn, opts); };
  document.body.innerHTML = '<div id="pane-primary"><div id="inlineFilterHost"><div class="collapse" id="inlineFilterCollapse">'
    + '<select id="filterKind"><option value=""></option><option value="x">x</option><option value="y">y</option></select>'
    + '<button type="button" id="btnFilterApply">Apply</button><a href="#" id="btnFilterReset">Reset</a></div></div>'
    + '<div class="card"><div class="card-datatable"><table id="dt-primary" data-dt-standard="v2" data-dt-data-mode="client" class="table border-top">'
    + "<thead><tr><th></th><th>Name</th><th>Kind</th><th>Actions</th></tr></thead></table></div></div></div>"
    + '<div id="pane-second">' + secondHtml + "</div>";

  class Modal { show() {} hide() {} static getInstance() { return null; } static getOrCreateInstance() { return new Modal(); } }
  class Tooltip { constructor() {} dispose() {} hide() {} static getInstance() { return null; } static getOrCreateInstance() { return new Tooltip(); } }
  const ctx = vm.createContext({
    window, document, navigator: window.navigator, location: window.location, console, setTimeout, clearTimeout,
    setInterval, clearInterval, requestAnimationFrame: (fn) => setTimeout(fn, 0), getComputedStyle: window.getComputedStyle.bind(window),
    bootstrap: {
      Collapse: { getOrCreateInstance: () => ({ toggle() {}, hide() {} }) },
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

  const requests = [];
  ctx.jQuery.ajaxTransport("+*", (options) => ({
    send(_headers, complete) {
      requests.push(options.url.replace(/[?&]_=\d+$/, ""));   // jQuery's cache buster is not the page's
      const body = options.url.split("?")[0] === "/primary"
        ? { isSuccessful: true, statusCode: 200, data: PRIMARY_ROWS, errors: [] }
        : answer(options.url);
      setTimeout(() => complete(200, "OK", { text: JSON.stringify(body) }, "Content-Type: application/json"), 0);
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

  let added = 0;
  const primary = await window.DitenDataTable.createList({
    tableEl: document.getElementById("dt-primary"),
    dataMode: "client",
    ajax: { url: "/primary", type: "GET" },
    toolbar: { addNewText: "Add", onAddNew: () => { added += 1; }, exportColumns: [1, 2], colvisColumns: [1, 2] },
    filters: { fields: [{ id: "filterKind", key: "kind", kind: "single" }] },
    savedView: { moduleKey: "Test", pageKey: "Primary", saveViewColumnIndexes: [1, 2], defaultVisibleColumnIndexes: [1, 2], baseOrder: [[1, "asc"]] },
    config: {
      order: [[1, "asc"]],
      columns: [{ data: "id" }, { data: "name" }, { data: "kind" }, { data: "id" }],
      columnDefs: [{ targets: 0, className: "control", orderable: false, searchable: false, render: () => "" }, { targets: -1, orderable: false, searchable: false, render: () => "" }]
    }
  });
  await until(() => document.querySelectorAll("#dt-primary tbody tr").length === PRIMARY_ROWS.length);
  await tick();
  const primaryPane = document.getElementById("pane-primary");
  const secondPane = document.getElementById("pane-second");
  return {
    ctx, run, requests, personalization, primary, primaryPane, secondPane,
    added: () => added,
    primarySaveHidden: () => primaryPane.querySelector(".dt-save-filter-btn").classList.contains("d-none"),
    primaryNames: () => [...document.querySelectorAll("#dt-primary tbody tr td:nth-child(2)")].map((td) => td.textContent)
  };
};

const tableHtml = (id, cls, headers) => `<div class="card"><div class="card-datatable"><table id="${id}" data-dt-standard="v2" class="${cls} table border-top">`
  + "<thead><tr>" + headers.map((h) => `<th>${h}</th>`).join("") + "</tr></thead></table></div></div>";

/** What every second table must leave alone, and what it must (not) have: Save View yes, a filter button / Add New no. */
const expectReadOnlyAndApart = (page, { tables = 1 } = {}) => {
  expect(page.secondPane.querySelectorAll(".dt-filter-btn").length).toBe(0);
  expect(page.secondPane.querySelectorAll(".dt-save-filter-btn").length).toBe(tables);
  expect(page.secondPane.querySelectorAll(".add-new").length).toBe(0);
  expect(page.primaryPane.querySelectorAll(".dt-filter-btn").length).toBe(1);
  expect(page.primaryPane.querySelectorAll(".dt-save-filter-btn").length).toBe(1);
  expect(page.primaryPane.querySelectorAll(".add-new").length).toBe(1);
  // the primary's filter bar stayed under the primary's toolbar
  expect(page.primaryPane.querySelector("#inlineFilterHost")).not.toBeNull();
  expect(page.secondPane.querySelector("#inlineFilterHost")).toBeNull();
};

/**
 * Owner decision 2026-11-14 — the second table's own Save View: hiding one of ITS columns shows ITS button only; the click
 * saves under ITS page key (never the primary's "Test/Primary") and hides the button again; the primary's stays hidden.
 */
const expectOwnSaveView = async (page, table, card, pageKey, columnIndex) => {
  const button = card.querySelector(".dt-save-filter-btn");
  expect(button, pageKey).not.toBeNull();
  expect(button.classList.contains("d-none"), pageKey + " clean").toBe(true);
  table.column(columnIndex).visible(false);
  await tick();
  expect(button.classList.contains("d-none"), pageKey + " dirty").toBe(false);
  expect(page.primarySaveHidden(), pageKey + " primary").toBe(true);
  const before = page.personalization.saves.length;
  button.click();
  await tick();
  expect(page.personalization.saves.slice(before)).toEqual(["CRM/" + pageKey]);
  expect(page.personalization.saves).not.toContain("Test/Primary");
  expect(button.classList.contains("d-none"), pageKey + " saved").toBe(true);
  expect(page.primarySaveHidden(), pageKey + " primary after").toBe(true);
};

describe("step 1 — CRM/PotentialThresholds: the change history (server mode)", () => {
  const HISTORY = {
    data: {
      items: [{ at: "2026-10-11T09:00:00Z", by: "u2", productId: "P1", field: "lowBelow", oldValue: "8", newValue: "10" },
        { at: "2026-10-10T09:00:00Z", by: "u3", productId: null, field: "highAbove", oldValue: "20", newValue: "25" }],
      total: 2, filteredTotal: 2, displayNames: { u2: "Ayse Demir", u3: "Can Kaya" }
    }
  };
  const mountHistory = async () => {
    const page = await mountPage(tableHtml("dt-pt-history", "datatables-pt-history", ["", "Date", "Person", "Target", "Field", "Change"]), () => HISTORY);
    page.run("wwwroot/assets/js/CRM/PotentialThresholds/history.js");
    const names = [];
    const history = window.PotentialThresholdsHistory.create({
      tableEl: document.querySelector(".datatables-pt-history"),
      root: page.secondPane,
      endpoint: "/CRM/PotentialThresholds/api",
      onNames: (n) => names.push(n),
      cells: { esc: (s) => String(s), when: (d) => "@" + d, person: (id) => "person:" + id, target: (id) => "target:" + id, field: (f) => "field:" + f, change: (a, b) => a + ">" + b }
    });
    await history.ready;
    await until(() => document.querySelectorAll("#dt-pt-history tbody tr").length === 2);
    await tick();
    return { page, history, names };
  };

  test("the request, the rows and the names are what they were", async () => {
    const { page, history, names } = await mountHistory();
    // the standard server list asks twice on load (the first page, then the baseline view the factory applies) — as every
    // server-mode createList does; no search, no order, no filter on the wire, exactly as before
    expect(page.requests.filter((u) => u.includes("/history"))).toEqual([
      "/CRM/PotentialThresholds/api/thresholds/history?start=0&length=10&draw=1",
      "/CRM/PotentialThresholds/api/thresholds/history?start=0&length=10&draw=2"]);
    expect(names.at(-1)).toEqual({ u2: "Ayse Demir", u3: "Can Kaya" });
    const cells = [...document.querySelectorAll("#dt-pt-history tbody tr:first-child td")].map((td) => td.textContent);
    expect(cells).toEqual(["", "@2026-10-11T09:00:00Z", "person:u2", "target:P1", "field:lowBelow", "8>10"]);
    expect(page.personalization.loads).toEqual(["Test/Primary", "CRM/PotentialThresholdsHistory"]);
    // reload asks the same page again, with the next draw
    history.reload();
    await until(() => page.requests.filter((u) => u.includes("/history")).length === 3);
    expect(page.requests.at(-1)).toBe("/CRM/PotentialThresholds/api/thresholds/history?start=0&length=10&draw=3");
    expect(typeof history.table.ajax.reload).toBe("function");
  });

  test("its toolbar is its own; its Save View saves under its own page key and never shows or uses the primary's", async () => {
    const { page, history } = await mountHistory();
    expectReadOnlyAndApart(page);
    expect(page.secondPane.querySelectorAll(".dt-buttons").length).toBeGreaterThan(0);   // its own Action menu / column visibility
    expect(page.primarySaveHidden()).toBe(true);
    await expectOwnSaveView(page, history.table, page.secondPane, "PotentialThresholdsHistory", 2);
    // and the primary still answers its own buttons
    page.primaryPane.querySelector(".add-new").click();
    expect(page.added()).toBe(1);
    page.primaryPane.querySelector("#filterKind").value = "y";
    page.primaryPane.querySelector("#btnFilterApply").click();
    await tick();
    expect(page.primaryNames()).toEqual(["Beta"]);
    expect(page.primarySaveHidden()).toBe(false);
    expect(document.querySelectorAll("#dt-pt-history tbody tr").length).toBe(2);
    // the primary's Apply asked the history nothing (the history's own colvis redraw is its own request)
    const historyRequests = page.requests.filter((u) => u.includes("/history")).length;
    page.primaryPane.querySelector("#btnFilterReset").click();
    await tick();
    expect(page.requests.filter((u) => u.includes("/history")).length).toBe(historyRequests);
  });
});

describe("step 2 — CRM/VisitEvidenceFlags: the rep summary (client mode)", () => {
  const SUMMARY = { data: { reps: [
    { resourceId: "r1", repName: "Ada", started: 10, flagged: 1, topFlag: "geo" },
    { resourceId: "r2", repName: "Bora", started: 8, flagged: 6, topFlag: "time" },
    { resourceId: "r3", repName: "Cem", started: 5, flagged: 3, topFlag: null }] } };
  const mountReps = async () => {
    const page = await mountPage(tableHtml("dt-vf-reps", "datatables-vf-reps", ["", "Rep", "Started", "Flagged", "Rate", "Top", "Actions"]), () => SUMMARY);
    page.run("wwwroot/assets/js/CRM/VisitEvidenceFlags/rep-summary.js");
    const summaries = [];
    const reps = [];
    window.L10n.RepsEmpty = "No reps";
    window.L10n.TabVisits = "Visits";
    const summary = window.VisitEvidenceFlagsRepSummary.create({
      tableEl: document.querySelector(".datatables-vf-reps"),
      root: page.secondPane,
      endpoint: "/CRM/VisitEvidenceFlags/api",
      onSummary: (data) => { summaries.push(data); return data.reps || []; },
      onRep: (id) => reps.push(id),
      cells: { esc: (s) => String(s), num: (n) => "#" + n, rep: (name) => "rep:" + name, rate: (s, f) => f + "/" + s, rateValue: (s, f) => f / s, topFlag: (c) => "flag:" + c }
    });
    return { page, summary, summaries, reps };
  };
  const repRequests = (page) => page.requests.filter((u) => u.includes("/summary"));
  const repNames = () => [...document.querySelectorAll("#dt-vf-reps tbody tr td:nth-child(2)")].map((td) => td.textContent);

  test("one read per new query, the whole set, sorted by the flagged count as before", async () => {
    const { page, summary, summaries } = await mountReps();
    expect(summary.table).toBeNull();                                  // nothing is built before the first query
    expect(summary.sync("?period=last30")).toBe(true);
    await until(() => document.querySelectorAll("#dt-vf-reps tbody tr").length === 3);
    await tick();
    expect(repRequests(page)).toEqual(["/CRM/VisitEvidenceFlags/api/summary?period=last30"]);   // client mode: no start / length / page size
    expect(summaries.length).toBe(1);
    expect(repNames()).toEqual(["rep:Bora", "rep:Cem", "rep:Ada"]);    // flagged, descending
    expect(page.personalization.loads).toEqual(["Test/Primary", "CRM/VisitEvidenceFlagsReps"]);
    expect(summary.sync("?period=last30")).toBe(false);                 // the same query twice reads once
    expect(summary.sync("?period=last7")).toBe(true);
    await until(() => repRequests(page).length === 2);
    expect(repRequests(page).at(-1)).toBe("/CRM/VisitEvidenceFlags/api/summary?period=last7");
  });

  test("a query that arrives while the table is being built is the one that is read last", async () => {
    const { page, summary } = await mountReps();
    summary.sync("?period=last30");
    summary.sync("?period=custom&from=2026-09-01&to=2026-09-30");
    await until(() => repRequests(page).length === 2);
    expect(repRequests(page)).toEqual(["/CRM/VisitEvidenceFlags/api/summary?period=last30", "/CRM/VisitEvidenceFlags/api/summary?period=custom&from=2026-09-01&to=2026-09-30"]);
  });

  test("its toolbar is its own with its own Save View; a rep row filters the visits; the primary list is untouched", async () => {
    const { page, summary, reps } = await mountReps();
    summary.sync("?period=last30");
    await until(() => document.querySelectorAll("#dt-vf-reps tbody tr").length === 3);
    await tick();
    expectReadOnlyAndApart(page);
    expect(page.primarySaveHidden()).toBe(true);
    await expectOwnSaveView(page, summary.table, page.secondPane, "VisitEvidenceFlagsReps", 2);
    document.querySelector("#dt-vf-reps tbody tr td:nth-child(2)").click();
    expect(reps).toEqual(["r2"]);
    page.primaryPane.querySelector("#filterKind").value = "x";
    page.primaryPane.querySelector("#btnFilterApply").click();
    await tick();
    expect(page.primaryNames()).toEqual(["Alpha"]);
    expect(repNames().length).toBe(3);
    expect(repRequests(page).length).toBe(1);
  });
});

describe("step 3 — CRM/VisitEvidenceSettings: the change history and the rep roster (server mode, a root each)", () => {
  const HISTORY = { data: { items: [{ at: "2026-10-11T09:00:00Z", scope: "tenant", scopeRef: null, by: "u2", field: "qrMode", oldValue: "off", newValue: "required" }], total: 1, filteredTotal: 1, displayNames: { u2: "Ayse Demir" } } };
  const ROSTER = { data: { items: [{ resourceId: "rep-1", displayName: "Elif" }, { resourceId: "rep-2", displayName: "Mert" }], total: 26, filteredTotal: 26 } };
  const mountSettings = async () => {
    const page = await mountPage(
      tableHtml("dt-ve-history", "datatables-ve-history", ["", "Date", "Scope", "Person", "Field", "Change"])
        + tableHtml("dt-ve-reps", "datatables-ve-reps", ["", "Rep", "Scope", "Location", "Photo", "QR", "Device"]),
      (url) => (url.includes("/roster") ? ROSTER : HISTORY));
    page.run("wwwroot/assets/js/CRM/VisitEvidenceSettings/settings-tables.js");
    const exported = [];
    window.fetch = page.ctx.fetch = async (url) => { exported.push(String(url)); return { ok: true, status: 200, headers: { get: () => null }, blob: async () => ({}), text: async () => "a,b\n1,2" }; };
    const state = { filter: { scope: "tenant" }, names: [] };
    const history = window.VisitEvidenceSettingsTables.history({
      tableEl: document.getElementById("dt-ve-history"),
      endpoint: "/api",
      onNames: (n) => state.names.push(n),
      query: () => state.filter,
      cells: { esc: (s) => String(s), when: (d) => "@" + d, person: (id) => "person:" + id, field: (f) => "field:" + f, change: (row) => row.oldValue + ">" + row.newValue, scope: (row) => "scope:" + row.scope }
    });
    const reps = window.VisitEvidenceSettingsTables.reps({
      tableEl: document.getElementById("dt-ve-reps"),
      endpoint: "/api",
      cells: { rep: (row) => "rep:" + row.displayName, scope: () => "layers", value: (row, f) => f + ":" + row.resourceId, isNew: (f) => f === "qrMode" }
    });
    const historyList = await history.ready;
    await reps.ready;
    await until(() => document.querySelectorAll("#dt-ve-history tbody tr").length === 1 && document.querySelectorAll("#dt-ve-reps tbody tr").length === 2);
    await tick();
    const of = (part) => page.requests.filter((u) => u.includes(part));
    return { page, history, reps, historyList, state, exported, of };
  };

  test("the wire of both tables: the scope filter and the list contract, the search asks the CRM, a new scope starts a new query", async () => {
    const { history, reps, state, of } = await mountSettings();
    expect(of("/policy/history?")).toEqual(["/api/policy/history?scope=tenant&start=0&length=10&draw=1", "/api/policy/history?scope=tenant&start=0&length=10&draw=2"]);
    expect(of("/roster")).toEqual(["/api/policy/reps/roster?start=0&length=10&draw=1", "/api/policy/reps/roster?start=0&length=10&draw=2"]);
    expect(state.names.at(-1)).toEqual({ u2: "Ayse Demir" });
    expect([...document.querySelectorAll("#dt-ve-history tbody tr td")].map((td) => td.textContent)).toEqual(["", "@2026-10-11T09:00:00Z", "scope:tenant", "person:u2", "field:qrMode", "off>required"]);
    expect([...document.querySelectorAll("#dt-ve-reps tbody tr:first-child td")].map((td) => td.textContent)).toEqual(["", "rep:Elif", "layers", "locationMode:rep-1", "photoMode:rep-1", "qrMode:rep-1", "antiFraudMode:rep-1"]);
    expect(document.querySelector("#dt-ve-reps tbody tr td:nth-child(6)").classList.contains("ve-col-new")).toBe(true);

    // the roster's search box asks the CRM
    reps.table.search("elif").draw();
    await until(() => of("/roster").length === 3);
    expect(of("/roster").at(-1)).toBe("/api/policy/reps/roster?start=0&length=10&search=elif&draw=3");

    // a plain reload keeps the query; a changed scope filter is a new one
    history.reload();
    await until(() => of("/policy/history?").length === 3);
    expect(of("/policy/history?").at(-1)).toBe("/api/policy/history?scope=tenant&start=0&length=10&draw=3");
    state.filter = { scope: "team", scopeRef: "t1" };
    history.reload();
    await until(() => of("/policy/history?").length === 4);
    expect(of("/policy/history?").at(-1)).toBe("/api/policy/history?scope=team&scopeRef=t1&start=0&length=10&draw=4");
    state.filter = {};
    history.reload();
    await until(() => of("/policy/history?").length === 5);
    expect(of("/policy/history?").at(-1)).toBe("/api/policy/history?start=0&length=10&draw=5");
  });

  test("the history's export is the factory's and follows the scope filter; the roster has no file export", async () => {
    const { history, historyList, state, exported, page } = await mountSettings();
    await historyList.exportToServer("csv");
    expect(exported.at(-1)).toBe("/api/policy/history/export?scope=tenant&format=csv&columns=at%2Cscope%2Cby%2Cfield%2CnewValue");
    state.filter = { scope: "team", scopeRef: "t1" };
    history.reload();
    await tick();
    await historyList.exportToServer("xlsx");
    expect(exported.at(-1)).toBe("/api/policy/history/export?scope=team&scopeRef=t1&format=xlsx&columns=at%2Cscope%2Cby%2Cfield%2CnewValue");
    expect(page.personalization.loads).toEqual(["Test/Primary", "CRM/VisitEvidenceSettingsHistory", "CRM/VisitEvidenceSettingsReps"]);
  });

  test("each table's toolbar and Save View are its own; nothing reaches the primary list or the other table", async () => {
    const { page, history, reps, of } = await mountSettings();
    expectReadOnlyAndApart(page, { tables: 2 });
    const historyCard = document.getElementById("dt-ve-history").closest(".card");
    const repsCard = document.getElementById("dt-ve-reps").closest(".card");
    expect(historyCard.querySelectorAll(".dt-buttons").length).toBeGreaterThan(0);
    expect(repsCard.querySelectorAll(".dt-buttons").length).toBeGreaterThan(0);
    expect(historyCard.querySelector(".dt-search")).toBeNull();          // the history has no search
    expect(repsCard.querySelector(".dt-search")).not.toBeNull();         // the roster has its own
    await expectOwnSaveView(page, history.table, historyCard, "VisitEvidenceSettingsHistory", 2);
    expect(repsCard.querySelector(".dt-save-filter-btn").classList.contains("d-none")).toBe(true);     // the roster's stayed hidden
    await expectOwnSaveView(page, reps.table, repsCard, "VisitEvidenceSettingsReps", 3);
    expect(page.personalization.saves).toEqual(["CRM/VisitEvidenceSettingsHistory", "CRM/VisitEvidenceSettingsReps"]);
    const before = [of("/policy/history?").length, of("/roster").length];
    page.primaryPane.querySelector("#filterKind").value = "y";
    page.primaryPane.querySelector("#btnFilterApply").click();
    await tick();
    expect(page.primaryNames()).toEqual(["Beta"]);
    expect([of("/policy/history?").length, of("/roster").length]).toEqual(before);
  });
});
