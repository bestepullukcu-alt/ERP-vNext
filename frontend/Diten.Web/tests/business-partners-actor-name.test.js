const fs = require("fs");
const path = require("path");
const vm = require("node:vm");

/*
 * WEB-ACTOR-NAME-01 (Beste 2026-11-23) — the Business Partner history names its people. MDM's trail carries only the actor's
 * user id; the Web's history door adds `actorName` (AuthService display-label, the reader's tenant) and the timeline draws it.
 * An id the door could not name stays "unknown user" and the id is never drawn. Measured on the shipped index.js.
 */

const webRoot = path.resolve(__dirname, "..");
const read = (...parts) => fs.readFileSync(path.join(webRoot, ...parts), "utf8");
const INDEX = read("wwwroot", "assets", "js", "MasterData", "BusinessPartners", "index.js");
const BRIDGE = read("wwwroot", "assets", "js", "shared", "diten-refusal.js");

const labels = () => new Proxy({}, { get: (_, key) => (typeof key === "string" && key !== "undefined" ? `L:${key}` : undefined) });

const loadIndex = () => {
  const document = { documentElement: { lang: "en" }, getElementById: () => null, querySelector: () => null, addEventListener: () => {} };
  const window = { L10n: labels(), console: { warn: () => {}, error: () => {} } };
  const context = { window, document, Intl, Date, console: window.console };
  vm.runInNewContext(BRIDGE, context);
  vm.runInNewContext(`${INDEX}\n;globalThis.__list = BusinessPartnersList;`, context);
  return context.__list;
};

const draw = (html) => {
  const host = document.createElement("ul");
  host.innerHTML = html;
  return host;
};

describe("WEB-ACTOR-NAME-01: the history names the actor", () => {
  const now = Date.parse("2026-11-23T12:00:00Z");
  const id = "3c9a1f2e-7b4d-4e61-9a2c-5d8e0f1a2b3c";

  test("an id the door named is drawn as the name, with its initials, and the id nowhere", () => {
    const html = loadIndex().historyEntry({ eventType: "updated", actor: id, actorName: "Ayşe Yılmaz", occurredAt: "2026-11-23T09:00:00Z" }, now);
    expect(html).not.toContain(id);
    const host = draw(html);
    expect(host.querySelector(".wcn-audit-author").textContent).toBe("Ayşe Yılmaz");
    expect(host.querySelector(".diten-opt-avatar.wcn-audit-avatar").textContent).toBe("AY");
    expect(host.querySelector(".diten-opt-avatar--glyph")).toBeNull();
  });

  test("an id the door could not name is the unknown user, never the id", () => {
    for (const entry of [{ actor: id }, { actor: id, actorName: "" }, { actor: id, actorName: id }]) {
      const html = loadIndex().historyEntry({ eventType: "created", occurredAt: "2026-11-20T12:00:00Z", ...entry }, now);
      expect(html).not.toContain(id);
      const host = draw(html);
      expect(host.querySelector(".wcn-audit-author").textContent).toBe("L:HistoryActorUnknown");
      expect(host.querySelector(".wcn-audit-avatar.diten-opt-avatar--glyph i.bx-user")).not.toBeNull();
    }
  });

  test("an actor MDM already sent as a name stays that name", () => {
    const host = draw(loadIndex().historyEntry({ eventType: "created", actor: "Beste Pullu", occurredAt: "2026-11-20T12:00:00Z" }, now));
    expect(host.querySelector(".wcn-audit-author").textContent).toBe("Beste Pullu");
  });
});
