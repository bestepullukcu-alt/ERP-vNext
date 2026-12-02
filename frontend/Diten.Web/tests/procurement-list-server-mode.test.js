const fs = require("fs");
const path = require("path");

/*
 * WP-PROC-COMMON-01 DL-4 (the packs' DL-5: AC-C1, AC-C2, AC-C6, AC-C7; MOD-0143 AC-X1 and Y-2) — the six Procurement
 * list screens are server-mode lists of the shared factory: the table card is _ListShell (shared _TableSkeleton,
 * data-dt-data-mode="server"), the page script says createList({ dataMode: 'server' }) and declares the server export,
 * and no page filters rows in the browser. Measured on the source (the factory itself is measured by its own tests).
 */
const web = path.resolve(__dirname, "..");
const read = (rel) => fs.readFileSync(path.join(web, rel), "utf8");

const SCREENS = [
  { module: "Requisitions", list: "/api/requisitions", exportUrl: "/api/requisitions/export", filters: ["statuses"] },
  { module: "PurchaseOrders", list: "/api/purchase-orders", exportUrl: "/api/purchase-orders/export", filters: ["statuses"] },
  { module: "Grn", list: "/api/grn", exportUrl: "/api/grn/export", filters: ["statuses"] },
  { module: "InvoiceMatch", list: "/api/invoice-match/exceptions", exportUrl: "/api/invoice-match/exceptions/export", filters: ["status", "reasonCodes"] },
  { module: "Contracts", list: "/api/contracts", exportUrl: "/api/contracts/export", filters: ["statuses"] },
  { module: "Sourcing", list: "/api/sourcing/events", exportUrl: "/api/sourcing/events/export", filters: ["statuses", "types"] }
];

describe.each(SCREENS)("$module — server-mode list", ({ module, list, exportUrl, filters }) => {
  const js = () => read(`wwwroot/assets/js/Procurement/${module}/index.js`);
  const table = () => read(`Views/Procurement/${module}/_DataTable.cshtml`);

  test("the table card is the shared _ListShell in server mode (AC-C1, AC-C2)", () => {
    expect(table()).toMatch(/DataMode = "server"/);
    expect(table()).toMatch(/_ListShell\.cshtml" model="listShell"/);
    expect(table()).not.toMatch(/skeleton-row/);
  });

  test("the script is createList({ dataMode: 'server' }) with the list url and the server export (AC-C1, AC-C6)", () => {
    const src = js();
    expect(src).toMatch(/window\.DitenDataTable\.createList\(\{/);
    expect(src).toMatch(/dataMode: 'server'/);
    expect(src).toContain(`'${list}`);
    expect(src).toMatch(new RegExp(`export: \\{ mode: 'server', url: apiUrl \\+ '${exportUrl.replace(/\//g, "\\/")}'`));
    expect(src).not.toMatch(/createCrudTable|ext\.search|serverSide|ajax\.data/);
  });

  test("the filters travel by the service's parameter names, never as browser matchers (AC-C7)", () => {
    const src = js();
    const keys = [...src.matchAll(/\{ id: '[A-Za-z]+', key: '([A-Za-z]+)', kind: 'multi' \}/g)].map((m) => m[1]);
    expect(keys).toEqual(filters);
    expect(src).not.toMatch(/matches:/);
  });
});

describe("Requisitions — Lines and Need By are computed, not sort keys (MOD-0141 §8 Revizyon 6)", () => {
  test("columns 4 and 5 are orderable: false and keyed lineCount / needBy", () => {
    const src = read("wwwroot/assets/js/Procurement/Requisitions/index.js");
    expect(src).toMatch(/\{ data: 'lineCount', name: 'lineCount'/);
    expect(src).toMatch(/\{ data: 'needBy', name: 'needBy'/);
    for (const target of [4, 5]) {
      expect(src).toMatch(new RegExp(`targets: ${target},\\s*searchable: false,\\s*orderable: false`));
    }
  });
});

describe("PurchaseOrders — totalAmount is decimal text, not a sort key", () => {
  test("the amount column is orderable: false", () => {
    const src = read("wwwroot/assets/js/Procurement/PurchaseOrders/index.js");
    expect(src).toMatch(/targets: 5,[\s\S]{0,200}orderable: false/);
  });
});

describe("InvoiceMatch — the exception queue (MOD-0143 AC-X1, AC-C7; sahip kararları X-4, Q-1, Y-2)", () => {
  const src = () => read("wwwroot/assets/js/Procurement/InvoiceMatch/index.js");

  test("no delete, no bulk delete, no selection column, no bulk bar", () => {
    expect(src()).not.toMatch(/invoice-match\/invoices\/bulk/);
    expect(src()).not.toMatch(/api\/invoice-match\/invoices\/\$\{/);
    expect(src()).not.toMatch(/key: 'delete'/);
    expect(src()).not.toMatch(/\bbulk:/);
    expect(src()).not.toMatch(/dt-checkboxes/);
    expect(read("Views/Procurement/InvoiceMatch/_DataTable.cshtml")).toMatch(/HasSelection = false,/);
    expect(read("Views/Procurement/InvoiceMatch/Index.cshtml")).not.toMatch(/_BulkActionBar/);
  });

  test("Resolve is drawn only on an Open exception", () => {
    expect(src()).toMatch(/if \(statusName\(full\.status\) === 'Open' && full\.exceptionId\) \{\s*actions\.push\(\{\s*key: 'resolve'/);
  });

  test("the status filter starts on Open: first request, no saved view, and after Reset (Y-2)", () => {
    const s = src();
    expect(s).toMatch(/const DEFAULT_STATUS = \['Open'\];/);
    expect(s).toMatch(/startOnDefault \? `\$\{listUrl\}\?\$\{DEFAULT_STATUS\.map/);
    expect(s).toMatch(/if \(startOnDefault\) \{\s*this\.api\(\)\.ajax\.url\(listUrl\);\s*applyDefaultStatus\(\);/);
    expect(s).toMatch(/getElementById\('btnFilterReset'\)\?\.addEventListener\('click', \(\) => setTimeout\(applyDefaultStatus, 0\)\)/);
  });
});
