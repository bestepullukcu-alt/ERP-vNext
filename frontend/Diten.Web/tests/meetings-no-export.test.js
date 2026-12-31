const fs = require("fs");
const path = require("path");
const vm = require("vm");
const { loadScript } = require("./load-script");

/*
 * MOD-0357 S53 P2 (DL-53) — export is closed. Two things are read off the REAL files:
 *  R-4: the report screen holds no export button, menu or download (the real views and script are read, the same shape
 *       as meeting-report-markup-contract.test.js).
 *  R-5: the three Meetings lists hand createCrudTable a toolbar with no Print / CSV / Excel / PDF / Copy entry and no
 *       menu that would carry them. CSV and Excel are read from that definition: in client mode they are DataTables' own
 *       html5 buttons, so looking for them in the DOM would prove nothing.
 */

const web = (...parts) => path.resolve(__dirname, "..", ...parts);
const read = (...parts) => fs.readFileSync(web(...parts), "utf8");

const REPORT = {
  "_Filter.cshtml": read("Views", "Meetings", "Report", "_Filter.cshtml"),
  "Index.cshtml": read("Views", "Meetings", "Report", "Index.cshtml"),
  "Report/index.js": read("wwwroot", "assets", "js", "Meetings", "Report", "index.js")
};

describe("MOD-0357 S53 P2: the report screen offers no file", () => {
  test("CONTROL — the same texts hold the filter form and its submit button", () => {
    expect(REPORT["_Filter.cshtml"]).toContain('id="reportFilterForm"');
    expect(REPORT["_Filter.cshtml"]).toContain('<button type="submit"');
    expect(REPORT["Report/index.js"]).toContain("reportFilterForm");
  });

  test.each(Object.keys(REPORT))("%s holds no export button, menu or download", (name) => {
    const marks = [
      "data-mr-export", "dropdown", "bx-download", "report/export", "downloadExport",
      "ExportButton", "ExportCsv", "ExportJson", "ExportSnapshotNote"
    ];

    expect(marks.filter((mark) => REPORT[name].includes(mark))).toEqual([]);
  });
});

const LISTS = [
  { name: "Meetings", script: "index.js", global: "MeetingsList", table: "datatables-meetings", filter: true },
  { name: "Types", script: "types/index.js", global: "MeetingTypesList", table: "datatables-meeting-types", filter: true },
  { name: "Series", script: "series/index.js", global: "MeetingSeriesList", table: "datatables-meeting-series", filter: false }
];

const all = (buttons) => (buttons || []).flatMap((button) => [button, ...all(button.buttons)]);
const toolbar = (features) => all((features || []).flatMap((group) => group.buttons || []));
const has = (button, className) => String(button.className || "").split(" ").includes(className);
const fileKinds = ["print", "csv", "csvHtml5", "excel", "excelHtml5", "pdf", "pdfHtml5", "copy", "copyHtml5", "xlsx"];
const fileEntries = (features) => toolbar(features)
  .map((button) => button.attr?.["data-export-format"] || button.extend)
  .filter((kind) => fileKinds.includes(kind));

/** A chainable stand-in for the DataTables handle: the page may call anything on it, nothing happens. */
const anything = () => {
  const handle = new Proxy(function () {}, {
    get: (_target, key) => (key === "then" ? undefined : handle),
    apply: () => handle
  });
  return handle;
};

/** Runs one list's real script and returns the toolbar it asked for and the arguments it built it with. */
const mount = async (list) => {
  document.body.innerHTML = `<table class="${list.table}"></table>`;
  const real = window.DtDefaults.exportButtons;
  let args = null;
  let config = null;
  window.DtDefaults.exportButtons = (...given) => { args = given; return real(...given); };
  window.DitenDataTable = { createCrudTable: (options) => { config = options; return anything(); } };
  window.MeetingsApi = {
    lookupTypes: async () => ({ ok: true, data: [] }),
    listAll: async () => ({ ok: true, data: [] })
  };

  try {
    const file = web("wwwroot", "assets", "js", "Meetings", ...list.script.split("/"));
    vm.runInThisContext(`${fs.readFileSync(file, "utf8")}\n;window.__list = ${list.global};`, { filename: file });
    window.__list.init();
    for (let i = 0; i < 200 && !config; i += 1) { await new Promise((resolve) => setTimeout(resolve, 5)); }
  } finally {
    window.DtDefaults.exportButtons = real;
  }

  expect(config, `${list.name} never asked for its table`).not.toBeNull();
  return { buttons: config.config.buttons, args, real };   // the pages hand the toolbar over as options.config.buttons
};

describe("MOD-0357 S53 P2: the three Meetings lists offer no file", () => {
  beforeAll(() => {
    loadScript("wwwroot/assets/vendor/libs/jquery/jquery.js");
    window.$ = window.jQuery;
    // dt-defaults.js reads DataTable.Responsive while it loads (datatable-language-one-delivery-path.test.js:70).
    window.DataTable = { Responsive: { display: { modal: () => {} } } };
    loadScript("wwwroot/assets/js/dt-defaults.js");
  });

  test.each(LISTS)("$name: no file entry and no menu for one; column menu, Add and the filter stay", async (list) => {
    const { buttons, args, real } = await mount(list);
    const drawn = toolbar(buttons);

    expect(fileEntries(buttons)).toEqual([]);
    expect(drawn.filter((b) => has(b, "dt-export-collection-btn"))).toEqual([]);
    expect(drawn.filter((b) => b.extend === "colvis")).toHaveLength(1);
    expect(drawn.filter((b) => has(b, "add-new"))).toHaveLength(1);
    expect(drawn.filter((b) => has(b, "dt-filter-btn"))).toHaveLength(list.filter ? 1 : 0);

    // CONTROL — the very same call without exportPermitted holds all five, so the emptiness above is that option's work.
    const [text, attr, extra, options] = args;
    const open = real(text, attr, extra, { ...options, exportPermitted: undefined });
    expect(fileEntries(open)).toEqual(["print", "csv", "excel", "pdf", "copy"]);
  });
});
