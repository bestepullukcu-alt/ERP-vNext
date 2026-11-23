const fs = require("fs");
const path = require("path");
const vm = require("node:vm");

/*
 * MOD-0049-FU01 FIX-03 (Beste 2026-11-23) — the Business Partner screens brought to the product's standard, measured on the
 * shipped scripts:
 *
 *  - History is the Work Center "Activity" timeline: one `.wcn-audit-item` per event with an avatar, the person, what
 *    happened, the changes and a relative time (Intl, in the interface language). An actor that is only an id is the
 *    unknown person — no id is drawn.
 *  - The form's contacts are a standard DataTable (client mode, fed from the form's own list) and one contact is added /
 *    edited in the side panel; the request still carries { contactId, type, name, email, phone }.
 */

const webRoot = path.resolve(__dirname, "..");
const read = (...parts) => fs.readFileSync(path.join(webRoot, ...parts), "utf8");
const INDEX = read("wwwroot", "assets", "js", "MasterData", "BusinessPartners", "index.js");
const FORM = read("wwwroot", "assets", "js", "MasterData", "BusinessPartners", "form.js");
const BRIDGE = read("wwwroot", "assets", "js", "shared", "diten-refusal.js");

const labels = () => new Proxy({}, { get: (_, key) => (typeof key === "string" && key !== "undefined" ? `L:${key}` : undefined) });

const loadIndex = () => {
  const document = {
    documentElement: { lang: "en" },
    getElementById: () => null,
    querySelector: () => null,
    addEventListener: () => {}
  };
  const window = { L10n: labels(), console: { warn: () => {}, error: () => {} } };
  const context = { window, document, Intl, Date, console: window.console };
  vm.runInNewContext(BRIDGE, context);
  vm.runInNewContext(`${INDEX}\n;globalThis.__list = BusinessPartnersList;`, context);
  return context.__list;
};

describe("FIX-03: History is the Work Center activity timeline", () => {
  const now = Date.parse("2026-11-23T12:00:00Z");

  test("an event is one timeline entry: avatar, person, event, changes, reason and a relative time", () => {
    const list = loadIndex();
    const html = list.historyEntry({
      eventType: "updated",
      actor: "Beste Pullu",
      occurredAt: "2026-11-23T09:00:00Z",
      valuesBefore: { City: "Izmir" },
      valuesAfter: { City: "Istanbul" },
      reason: "moved"
    }, now);
    const host = document.createElement("ul");
    host.innerHTML = html;
    const item = host.querySelector("li.wcn-audit-item[data-bp-history-entry]");
    expect(item).not.toBeNull();
    expect(item.querySelector(".diten-opt-avatar.wcn-audit-avatar").textContent).toBe("BP");
    expect(item.querySelector(".wcn-audit-author").textContent).toBe("Beste Pullu");
    expect(item.querySelector(".wcn-audit-text").textContent).toBe("L:Event_updated");
    expect(item.querySelector("[data-bp-history-change]").textContent).toBe("L:City: Izmir → Istanbul");
    expect(item.querySelector(".wcn-audit-reason").textContent).toBe("L:HistoryReason: moved");
    const time = item.querySelector(".wcn-audit-meta time");
    expect(time.getAttribute("datetime")).toBe("2026-11-23T09:00:00Z");
    expect(time.textContent).toBe(new Intl.RelativeTimeFormat("en", { numeric: "auto" }).format(-3, "hour"));
    // No comment box: a business partner has no comments.
    expect(host.querySelector("textarea, input, button, form")).toBeNull();
  });

  test("an actor that is only an id is the unknown person, drawn with the glyph avatar and never the id", () => {
    const list = loadIndex();
    const id = "7a7a7a7a-1111-2222-3333-444444444444";
    const html = list.historyEntry({ eventType: "created", actor: id, occurredAt: "2026-11-20T12:00:00Z" }, now);
    expect(html).not.toContain(id);
    const host = document.createElement("ul");
    host.innerHTML = html;
    expect(host.querySelector(".wcn-audit-author").textContent).toBe("L:HistoryActorUnknown");
    expect(host.querySelector(".wcn-audit-avatar.diten-opt-avatar--glyph i.bx-user")).not.toBeNull();
    expect(host.querySelector(".wcn-audit-meta time").textContent)
      .toBe(new Intl.RelativeTimeFormat("en", { numeric: "auto" }).format(-3, "day"));
  });
});

describe("FIX-03: the form's contacts are a standard DataTable with a side panel", () => {
  let table;
  let shown;
  let hidden;

  const setup = (stored) => {
    document.documentElement.lang = "en";
    document.body.innerHTML = `
      <form id="businessPartnerForm" data-mode="edit" data-id="p1" data-version="3">
        <input name="__RequestVerificationToken" value="T" />
        <input id="bpLegalName" value="Aspen Lojistik" /><input id="bpShortName" value="Aspen" /><input id="bpTaxNumber" value="" />
        <select id="bpCountry"><option value="TR" selected>TR</option></select>
        <input id="bpCity" value="Istanbul" /><input id="bpDistrict" value="" /><input id="bpAddressLine" value="" /><input id="bpPostalCode" value="" />
        <section id="businessPartnerContacts" data-max="10">
          <div class="invalid-feedback d-block d-none" data-error-for="contacts"></div>
          <div class="card"><table id="dt-businesspartner-contacts" data-dt-standard="v2" data-dt-data-mode="client"></table></div>
        </section>
      </form>
      <div class="offcanvas offcanvas-end" id="offcanvasBusinessPartnerContact">
        <h5 id="offcanvasBusinessPartnerContactLabel" data-title-add="ADD" data-title-edit="EDIT"></h5>
        <div id="businessPartnerContactAlert" class="d-none"></div>
        <form id="formBusinessPartnerContact">
          <select id="bpContactType"><option value="Integration">I</option><option value="Operations">O</option></select>
          <input id="bpContactName" /><input id="bpContactEmail" /><input id="bpContactPhone" />
        </form>
        <button id="btnSaveContact" data-dt-primary="enter" type="button"></button>
      </div>
      <script id="businesspartner-contacts" type="application/json">${JSON.stringify(stored)}</script>`;
    table = null;
    shown = 0;
    hidden = 0;
    window.L10n = labels();
    window.fetch = () => new Promise(() => {});
    window.bootstrap = { Offcanvas: { getOrCreateInstance: () => ({ show: () => { shown += 1; }, hide: () => { hidden += 1; } }) } };
    window.DitenDataTable = {
      renderActions: (actions) => actions.map((a) => `<a data-row-action="${a.key}" data-id="${a.attrs["data-id"]}"></a>`).join(""),
      createList: async (options) => {
        table = options;
        return { dt: { ajax: { reload: () => {} }, button: () => ({ enable: () => {} }) } };
      }
    };
    // The shipped form.js, run in this page (indirect eval = global scope), without its DOMContentLoaded hook.
    (0, eval)(`${FORM.replace("document.addEventListener('DOMContentLoaded', () => { BusinessPartnerForm.init(); });", "")}\n;globalThis.__form = BusinessPartnerForm;`);
    const form = globalThis.__form;
    form.init();
    return form;
  };

  const rows = () => {
    let data = null;
    table.config && table.ajax({}, (answer) => { data = answer.data; });
    return data;
  };

  test("the table is the shared list component (createList) in client mode, fed from the form's list", () => {
    setup([{ contactId: "c1", type: "Operations", name: "Ops Desk", email: "ops@aspen.example", phone: null }]);
    expect(table.tableEl.id).toBe("dt-businesspartner-contacts");
    expect(table.dataMode).toBe("client");
    expect(typeof table.ajax).toBe("function");
    expect(rows()).toHaveLength(1);
    expect(table.config.buttons[0].className).toContain("add-new");
  });

  test("add in the panel → a row, and the request carries exactly the contact shape it always carried", () => {
    const form = setup([{ contactId: "c1", type: "Operations", name: "Ops Desk", email: "ops@aspen.example", phone: null }]);
    table.config.buttons[0].action();
    expect(shown).toBe(1);
    expect(document.getElementById("offcanvasBusinessPartnerContactLabel").textContent).toBe("ADD");
    document.getElementById("bpContactType").value = "Integration";
    document.getElementById("bpContactName").value = "  EDI Team ";
    document.getElementById("bpContactPhone").value = "+90 212 000 00 00";
    document.getElementById("btnSaveContact").click();
    expect(hidden).toBe(1);
    expect(rows()).toHaveLength(2);
    expect(form.buildPayload().contacts).toEqual([
      { contactId: "c1", type: "Operations", name: "Ops Desk", email: "ops@aspen.example", phone: null },
      { contactId: null, type: "Integration", name: "EDI Team", email: null, phone: "+90 212 000 00 00" }
    ]);
  });

  test("edit opens the panel with the contact; a bad contact is refused in the panel and nothing changes", () => {
    const form = setup([{ contactId: "c1", type: "Operations", name: "Ops Desk", email: "ops@aspen.example", phone: null }]);
    const uid = rows()[0].uid;
    table.actions.onRowAction.editContact({ id: uid });
    expect(document.getElementById("offcanvasBusinessPartnerContactLabel").textContent).toBe("EDIT");
    expect(document.getElementById("bpContactName").value).toBe("Ops Desk");
    document.getElementById("bpContactEmail").value = "";
    document.getElementById("btnSaveContact").click();
    expect(document.getElementById("businessPartnerContactAlert").textContent).toBe("L:ContactRule");
    expect(hidden).toBe(0);
    expect(form.buildPayload().contacts[0].email).toBe("ops@aspen.example");

    table.actions.onRowAction.removeContact({ id: uid });
    expect(form.buildPayload().contacts).toEqual([]);
  });
});
