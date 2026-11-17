const fs = require("fs");
const path = require("path");
const vm = require("node:vm");

/*
 * MOD-0049-FU01 DL-2 (WP-0049-FU01-DL2 K-7) — the Business Partner screen's own script, measured as it ships.
 *
 *  - AC-22: Deactivate / Activate ask for a reason of 10..500 characters in the Premium confirmation (MOD-0013); a short
 *    or missing reason is refused in the dialog and never sent; the primary button is marked data-dt-primary="chord"
 *    (BL-586: a consequential action answers Ctrl+Enter, never a bare Enter); there is no window.confirm.
 *  - AC-20: the row menu offers Edit / Deactivate only on an Active partner and only with the permission; Activate only
 *    on an Inactive one.
 *  - CT-1: a refusal is said with this screen's sentence for its code; a code without one gets the general sentence —
 *    MDM's English `errors` never reaches the reader.
 */

const webRoot = path.resolve(__dirname, "..");
const read = (...parts) => fs.readFileSync(path.join(webRoot, ...parts), "utf8");
const SCRIPT = read("wwwroot", "assets", "js", "MasterData", "BusinessPartners", "index.js");
const BRIDGE = read("wwwroot", "assets", "js", "shared", "diten-refusal.js");
const L10N = read("wwwroot", "assets", "js", "MasterData", "BusinessPartners", "index.l10n.js");

/**
 * Every label answers "L:{key}", so a test can see WHICH resource a sentence came from. A lookup under no key at all
 * (the bridge asking for the sentence of a code that is not in the map) answers nothing, as a real dictionary does.
 */
const labels = () => new Proxy({}, { get: (_, key) => (typeof key === "string" && key !== "undefined" ? `L:${key}` : undefined) });

/** Runs the shipped index.js against an isolated DOM double. */
const load = ({ flags = {}, fetch } = {}) => {
  const confirms = [];
  const toasts = [];
  const warnings = [];
  const register = { getAttribute: (name) => (flags[name.replace("data-", "")] ? "true" : "false") };
  const token = { value: "TOKEN-1" };
  const document = {
    documentElement: { lang: "tr" },
    getElementById: (id) => (id === "businessPartnerRegister" ? register : null),
    querySelector: (selector) => (selector.includes("__RequestVerificationToken") ? token : null),
    addEventListener: () => {}
  };
  const console = { warn: (...args) => warnings.push(args), error: () => {} };
  const window = {
    L10n: labels(),
    console, // the shared refusal bridge warns through the window's console
    showConfirm: (title, callback, options) => confirms.push({ title, callback, options }),
    showToast: (text, kind) => toasts.push({ text, kind })
  };
  const context = {
    window, document, fetch, Intl, Date, Number, String, Array, Object, JSON, Boolean, encodeURIComponent, console
  };
  // The bridge and the code → key map are the shipped ones.
  vm.runInNewContext(`${BRIDGE}`, context);
  vm.runInNewContext(`${L10N.replace("const payload = document.getElementById('businesspartners-l10n');", "const payload = null;")}`, context);
  window.L10n = labels();
  vm.runInNewContext(`${SCRIPT}\n;globalThis.__list = BusinessPartnersList;`, context);
  return { list: context.__list, confirms, toasts, warnings, window };
};

const reason = (length) => "x".repeat(length);

describe("AC-22: deactivate / activate ask for a reason of 10 to 500 characters", () => {
  test.each(["deactivate", "activate"])("%s opens the Premium confirmation with a required reason box", (action) => {
    const { list, confirms } = load();
    list.openStatusDialog({ action, id: "p1", version: 3 });

    expect(confirms).toHaveLength(1);
    const { title, options } = confirms[0];
    expect(title).toBe(action === "deactivate" ? "L:DeactivateTitle" : "L:ActivateTitle");
    expect(options.showInput).toBe(true);
    expect(options.inputType).toBeUndefined(); // prose: the shared confirmation's default textarea
    expect(options.inputRequired).toBe(true);
    expect(options.inputLabel).toBe("L:ReasonLabel");
    expect(options.inputValidationMessage).toBe("L:ReasonLength");
    expect(options.inputAttributes).toEqual({ maxlength: 500 });
    expect(typeof options.inputValidator).toBe("function");
    expect(options.confirmButtonText).toBe(action === "deactivate" ? "L:Deactivate" : "L:Activate");
  });

  test.each([
    ["nothing", undefined], ["an empty box", ""], ["spaces only", " ".repeat(40)],
    ["9 characters", reason(9)], ["9 characters padded with spaces", `  ${reason(9)}   `], ["501 characters", reason(501)]
  ])("the dialog refuses %s with the reason sentence", (_label, value) => {
    const { list, confirms } = load();
    list.openStatusDialog({ action: "deactivate", id: "p1", version: 3 });
    expect(confirms[0].options.inputValidator(value)).toBe("L:ReasonLength");
  });

  test.each([["10 characters", reason(10)], ["500 characters", reason(500)], ["a sentence", "No longer used by logistics."]])(
    "the dialog accepts %s", (_label, value) => {
      const { list, confirms } = load();
      list.openStatusDialog({ action: "activate", id: "p1", version: 3 });
      expect(confirms[0].options.inputValidator(value)).toBeNull();
    });

  test("a reason that is too short is never sent, even if the dialog's own check was bypassed", async () => {
    const calls = [];
    const { list, confirms, toasts } = load({ fetch: async (...args) => { calls.push(args); return { ok: true, json: async () => ({}) }; } });
    list.openStatusDialog({ action: "deactivate", id: "p1", version: 3 });

    await confirms[0].callback("too short");
    await confirms[0].callback(undefined);

    expect(calls).toHaveLength(0);
    expect(toasts).toEqual([{ text: "L:ReasonLength", kind: "error" }, { text: "L:ReasonLength", kind: "error" }]);
  });

  test("an accepted reason is posted to the same-origin proxy with the version and the anti-forgery token", async () => {
    const calls = [];
    let done = 0;
    const { list, confirms, toasts } = load({ fetch: async (...args) => { calls.push(args); return { ok: true, json: async () => ({}) }; } });
    list.openStatusDialog({ action: "deactivate", id: "p 1", version: "3", onDone: () => { done += 1; } });

    await confirms[0].callback("  No longer used by logistics.  ");

    expect(calls).toHaveLength(1);
    const [url, request] = calls[0];
    expect(url).toBe("/MasterData/BusinessPartners/api/p%201/deactivate");
    expect(request.method).toBe("POST");
    expect(request.credentials).toBe("same-origin");
    expect(request.headers.RequestVerificationToken).toBe("TOKEN-1");
    expect(JSON.parse(request.body)).toEqual({ reason: "No longer used by logistics.", expectedVersion: 3 });
    expect(toasts).toEqual([{ text: "L:Deactivated", kind: "success" }]);
    expect(done).toBe(1);
  });

  test("the primary button is marked chord when the dialog opens (BL-586)", () => {
    const { list } = load();
    const attributes = {};
    const confirmButton = { setAttribute: (name, value) => { attributes[name] = value; } };
    const popup = { querySelector: (selector) => (selector === ".swal2-confirm" ? confirmButton : null) };

    list.statusDialogOptions("deactivate").didOpen(popup);
    expect(attributes).toEqual({ "data-dt-primary": "chord" });
    const again = {};
    list.statusDialogOptions("activate").didOpen({ querySelector: () => ({ setAttribute: (name, value) => { again[name] = value; } }) });
    expect(again).toEqual({ "data-dt-primary": "chord" });
  });

  test("the script never asks through the browser's own dialogs", () => {
    expect(SCRIPT).not.toMatch(/window\.confirm|(?<![.\w])confirm\(|(?<![.\w])alert\(|(?<![.\w])prompt\(/);
    expect(SCRIPT).toContain("window.showConfirm?.(title");
  });
});

describe("AC-22 / CT-1: a refused status change is said in the screen's own words", () => {
  const refuse = (body, status = 409) => async () => ({ ok: false, status, json: async () => body });

  test("a known code is said with its Error.{CODE} sentence, not MDM's English", async () => {
    const { list, confirms, toasts } = load({
      fetch: refuse({ isSuccessful: false, errors: ["The business partner has changed since it was loaded."], errorCodes: [{ code: "MDM_BP_VERSION_CONFLICT" }] })
    });
    list.openStatusDialog({ action: "deactivate", id: "p1", version: 3 });
    await confirms[0].callback(reason(12));
    expect(toasts).toEqual([{ text: "L:Error.MDM_BP_VERSION_CONFLICT", kind: "error" }]);
  });

  test("a code the screen has no sentence for gets the general sentence and a console warning", async () => {
    const { list, confirms, toasts, warnings } = load({
      fetch: refuse({ isSuccessful: false, errors: ["Some new technical English."], errorCodes: [{ code: "MDM_BP_SOMETHING_NEW" }] }, 400)
    });
    list.openStatusDialog({ action: "activate", id: "p1", version: 3 });
    await confirms[0].callback(reason(12));
    expect(toasts).toEqual([{ text: "L:ErrorOccurred", kind: "error" }]);
    expect(JSON.stringify(toasts)).not.toContain("technical English");
    expect(warnings).toHaveLength(1);
  });

  test("a refusal this application made itself (local) is said as it arrived", () => {
    const { list } = load();
    expect(list.refusalSentence({ success: false, errors: ["Bu işlem için yetkiniz yok."], local: true })).toBe("Bu işlem için yetkiniz yok.");
  });

  test("an answer that is not JSON at all gets the general sentence", async () => {
    const { list, confirms, toasts } = load({ fetch: async () => ({ ok: false, status: 502, json: async () => { throw new Error("not json"); } }) });
    list.openStatusDialog({ action: "deactivate", id: "p1", version: 3 });
    await confirms[0].callback(reason(12));
    expect(toasts).toEqual([{ text: "L:ErrorOccurred", kind: "error" }]);
  });
});

describe("AC-20: the row menu offers only what the reader may do, and Edit only on an active partner", () => {
  const all = { "can-update": true, "can-deactivate": true, "can-activate": true };
  const menu = (flags, status) => load({ flags }).list.renderActions({ id: "p1", status, version: 1 });

  test("an active partner, every permission: View, Edit, Deactivate — no Activate", () => {
    const html = menu(all, "Active");
    expect(html).toContain('href="/MasterData/BusinessPartners/Details/p1"');
    expect(html).toContain('href="/MasterData/BusinessPartners/Edit/p1"');
    expect(html).toContain('data-row-action="deactivate"');
    expect(html).not.toContain('data-row-action="activate"');
  });

  test("an inactive partner, every permission: View and Activate — no Edit, no Deactivate", () => {
    const html = menu(all, "Inactive");
    expect(html).toContain('href="/MasterData/BusinessPartners/Details/p1"');
    expect(html).not.toContain("/Edit/");
    expect(html).not.toContain('data-row-action="deactivate"');
    expect(html).toContain('data-row-action="activate"');
  });

  test.each(["Active", "Inactive"])("a reader with read only gets View alone on an %s partner", (status) => {
    const html = menu({}, status);
    expect(html).toContain("/Details/p1");
    expect(html).not.toMatch(/\/Edit\/|data-row-action="(deactivate|activate)"/);
  });

  test("there is no delete and no role entry in the menu, whatever the permissions", () => {
    const html = menu(all, "Active") + menu(all, "Inactive");
    expect(html).not.toMatch(/delete|trash|role/i);
  });

  test("the register is the list component in server mode, the file entries follow the export permission", () => {
    const withExport = load({ flags: { "can-export": true, "can-create": true } }).list.buildListOptions();
    expect(withExport.dataMode).toBe("server");
    expect(withExport.ajax.url).toBe("/MasterData/BusinessPartners/api");
    expect(withExport.export).toEqual({ mode: "server", url: "/MasterData/BusinessPartners/api/export", fileName: "business-partners" });
    expect(withExport.toolbar.exportPermitted).toBe(true);
    expect(withExport.toolbar.addNewText).toBe("L:AddNew");
    // The tax number column (6) is shown masked and is never an export column.
    expect(withExport.config.columns[6].data).toBe("taxNumberMasked");
    expect(withExport.toolbar.exportColumns).not.toContain(6);
    expect(withExport.bulk).toBeUndefined();

    const readOnly = load().list.buildListOptions();
    expect(readOnly.toolbar.exportPermitted).toBe(false);
    expect(readOnly.toolbar.addNewText).toBe("");
  });
});
