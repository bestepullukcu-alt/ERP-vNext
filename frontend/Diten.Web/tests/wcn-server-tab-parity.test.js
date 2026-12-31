const fs = require("fs");
const path = require("path");
const { loadScript } = require("./load-script");

/*
 * MOD-0024-FU01 AC-20 — THE SCREEN'S HALF OF ONE RULE.
 *
 * The server writes `tab` and `segment` on every work item (WorkItemTabClassifier), and this screen still computes its
 * own (mock-data.js). Both are measured against ONE table of cases: this file reads the very file the server's test
 * reads (WorkItemTabClassifierTests), so a rule moved on one side turns the other side red.
 *
 * What is asked here is the screen's PRODUCTION code, in the order the screen applies it: map the item, then a terminal
 * item is History whatever tab it was given (app.js `inTab`), and only İşlerim has segments.
 */
const scriptRoot = "wwwroot/assets/js/WorkCenterNext/";
const CASES_PATH = path.resolve(
  __dirname, "../../..",
  "services/Diten.Platform/tests/Diten.Platform.Application.Tests/WorkAggregation/Fixtures/work-item-tab-cases.json"
);
// Read while the file is collected: a table that is missing or unreadable fails the run instead of skipping it.
const CASES = JSON.parse(fs.readFileSync(CASES_PATH, "utf8"));

const screenAnswer = (item) => {
  const data = global.WorkCenterNextData;
  const presented = data.toPresentation(Object.assign({
    fixtureKind: "workItem",
    id: "11111111-1111-1111-1111-111111111111",
    executionState: "notStarted",
    title: { kind: "display", text: "Deneme işi", locale: "und" },
    nativeStatus: { code: "Open", label: { kind: "display", text: "Open", locale: "und" } },
    source: { providerCode: "tasks", providerContractVersion: "1.0", objectType: "task", objectId: "1" },
    workItemCapabilities: [],
    actions: []
  }, item), { provenance: "api" });
  const tab = data.isTerminal(presented) ? "history" : presented.tab;
  return { tab, segment: tab === "islerim" ? data.segmentFor(presented) : null };
};

describe("server and screen put a work item in the same tab and segment", () => {
  beforeEach(() => {
    delete global.WCN;
    delete global.WorkCenterNextData;
    loadScript(scriptRoot + "l10n.js");
    Object.assign(global.WCN, { t: (key) => key, tn: (key) => key });
    document.body.innerHTML = '<div id="wcnApp" data-wcn-fixtures=""></div>';
    loadScript(scriptRoot + "fixture-contract.js");
    loadScript(scriptRoot + "mock-data.js");
  });

  it("reads a table that is not empty and names every tab and every segment", () => {
    expect(CASES.length).toBeGreaterThan(20);
    expect([...new Set(CASES.map((c) => c.tab))].sort())
      .toEqual(["baslattiklarim", "havuz", "history", "inbox", "islerim"]);
    expect([...new Set(CASES.map((c) => c.segment).filter(Boolean))].sort())
      .toEqual(["aktif", "bekleyen", "planli"]);
  });

  it.each(CASES.map((c) => [c.name, c]))("%s", (_name, c) => {
    expect(screenAnswer(c.item)).toEqual({ tab: c.tab, segment: c.segment });
  });
});
