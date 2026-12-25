const fs = require("fs");
const path = require("path");

/*
 * WP-PROC-COMMON-01 DL-4 (the packs' DL-5, AC-C5 "başlık eşitliği"; BL-452 "dosya = ekran") — the six Procurement list
 * exports write their headers and status / reason / type values server-side, in the request culture, from the
 * Procurement service's own resx (the service cannot read the Web's resources). This guard keeps those copies equal to the
 * words the six screens show, in all seven tenant languages. Pattern: tests/list-export-labels-match-screen.test.js
 * (which stays unchanged — XMC-001).
 */
const repoRoot = path.resolve(__dirname, "..", "..", "..");
const LANGS = ["en", "tr", "fr", "es", "zh", "ar", "ru"];

const readResx = (file) => {
  const xml = fs.readFileSync(path.join(repoRoot, file), "utf8");
  const out = {};
  for (const m of xml.matchAll(/<data name="([^"]+)"[^>]*>\s*<value>([\s\S]*?)<\/value>/g)) {
    out[m[1]] = m[2].replace(/&lt;/g, "<").replace(/&gt;/g, ">").replace(/&quot;/g, '"').replace(/&apos;/g, "'").replace(/&amp;/g, "&");
  }
  return out;
};
const serviceFile = (dir, base, lang) => `${dir}/${lang === "en" ? `${base}.resx` : `${base}.${lang}.resx`}`;
const web = (rel, lang) => `frontend/Diten.Web/Resources/${rel}.${lang}.resx`;

const CASES = [
  {
    name: "Requisitions (MOD-0141)",
    service: ["services/Diten.ProcurementService/src/Diten.ProcurementService.Api/Resources", "RequisitionExport"],
    screen: { r: "Views/Procurement/Requisitions/RequisitionsIndex", s: "SharedResource" },
    map: {
      Title: ["r", "RequisitionsTitle"],
      RequisitionId: ["r", "RequisitionId"],
      Status: ["s", "Status"],
      LineCount: ["r", "LineCount"],
      NeedBy: ["r", "NeedBy"],
      StatusDraft: ["r", "StatusDraft"],
      StatusSubmitted: ["r", "StatusSubmitted"],
      StatusApproved: ["r", "StatusApproved"],
      StatusRejected: ["r", "StatusRejected"],
      StatusConverted: ["r", "StatusConverted"],
      StatusCancelled: ["r", "StatusCancelled"]
    }
  },
  {
    name: "PurchaseOrders (MOD-0141)",
    service: ["services/Diten.ProcurementService/src/Diten.ProcurementService.Api/Resources", "PurchaseOrderExport"],
    screen: { p: "Views/Procurement/PurchaseOrders/PurchaseOrdersIndex", s: "SharedResource" },
    map: {
      Title: ["p", "PurchaseOrdersTitle"],
      PoId: ["p", "PoId"],
      SupplierId: ["p", "SupplierId"],
      Status: ["s", "Status"],
      TotalAmount: ["p", "TotalAmount"],
      Currency: ["p", "Currency"],
      StatusDraft: ["p", "StatusDraft"],
      StatusApproved: ["p", "StatusApproved"],
      StatusPartiallyReceived: ["p", "StatusPartiallyReceived"],
      StatusReceived: ["p", "StatusReceived"],
      StatusClosed: ["p", "StatusClosed"],
      StatusCancelled: ["p", "StatusCancelled"]
    }
  },
  {
    name: "Grn (MOD-0142)",
    service: ["services/Diten.ProcurementService/src/Diten.ProcurementService.Api/Resources", "GrnExport"],
    screen: { g: "Views/Procurement/Grn/GrnIndex", s: "SharedResource" },
    map: {
      Title: ["g", "GrnTitle"],
      GrnId: ["g", "GrnId"],
      PoId: ["g", "PoId"],
      ReceivedAt: ["g", "ReceivedAt"],
      Status: ["s", "Status"],
      StatusDraft: ["g", "StatusDraft"],
      StatusPosted: ["g", "StatusPosted"],
      StatusReversed: ["g", "StatusReversed"]
    }
  },
  {
    name: "InvoiceMatch exception queue (MOD-0143)",
    service: ["services/Diten.ProcurementService/src/Diten.ProcurementService.Api/Resources", "MatchExceptionExport"],
    screen: { i: "Views/Procurement/InvoiceMatch/InvoiceMatchIndex", s: "SharedResource" },
    map: {
      Title: ["i", "InvoiceMatchTitle"],
      InvoiceId: ["i", "InvoiceId"],
      PoId: ["i", "PoId"],
      ReasonCode: ["i", "ReasonCode"],
      Status: ["s", "Status"],
      ReasonQtyMismatch: ["i", "ReasonQtyMismatch"],
      ReasonPriceMismatch: ["i", "ReasonPriceMismatch"],
      ReasonAmountMismatch: ["i", "ReasonAmountMismatch"],
      ReasonNoReceipt: ["i", "ReasonNoReceipt"],
      ReasonNoPo: ["i", "ReasonNoPo"],
      ReasonDuplicateInvoice: ["i", "ReasonDuplicateInvoice"],
      ReasonCurrencyMismatch: ["i", "ReasonCurrencyMismatch"],
      StatusOpen: ["i", "ExStatusOpen"],
      StatusResolved: ["i", "ExStatusResolved"]
    }
  },
  {
    name: "Contracts (MOD-0144)",
    service: ["services/Diten.ProcurementService/src/Diten.ProcurementService.Api/Resources", "ContractExport"],
    screen: { c: "Views/Procurement/Contracts/ContractsIndex", s: "SharedResource" },
    map: {
      Title: ["c", "ContractsTitle"],
      ContractId: ["c", "ContractId"],
      SupplierId: ["c", "SupplierId"],
      ContractTitle: ["c", "ContractTitle"],
      Status: ["s", "Status"],
      EffectiveFrom: ["c", "EffectiveFrom"],
      StatusDraft: ["c", "StatusDraft"],
      StatusInReview: ["c", "StatusInReview"],
      StatusActive: ["c", "StatusActive"],
      StatusExpired: ["c", "StatusExpired"],
      StatusTerminated: ["c", "StatusTerminated"]
    }
  },
  {
    name: "Sourcing (MOD-0145)",
    service: ["services/Diten.ProcurementService/src/Diten.ProcurementService.Api/Resources", "RfxEventExport"],
    screen: { o: "Views/Procurement/Sourcing/SourcingIndex", s: "SharedResource" },
    map: {
      Title: ["o", "SourcingTitle"],
      RfxId: ["o", "RfxId"],
      Type: ["o", "Type"],
      RfxTitle: ["o", "RfxTitle"],
      Status: ["s", "Status"],
      ClosesAt: ["o", "ClosesAt"],
      TypeRFQ: ["o", "TypeRFQ"],
      TypeRFP: ["o", "TypeRFP"],
      TypeRFI: ["o", "TypeRFI"],
      StatusDraft: ["o", "StatusDraft"],
      StatusPublished: ["o", "StatusPublished"],
      StatusEvaluating: ["o", "StatusEvaluating"],
      StatusAwarded: ["o", "StatusAwarded"],
      StatusCancelled: ["o", "StatusCancelled"],
      StatusClosed: ["o", "StatusClosed"]
    }
  }
];

describe.each(CASES)("$name: the file's words are the screen's words", ({ service, screen, map }) => {
  test.each(LANGS)("%s — every key present, non-empty, equal to the screen", (lang) => {
    const svc = readResx(serviceFile(service[0], service[1], lang));
    const src = Object.fromEntries(Object.entries(screen).map(([k, rel]) => [k, readResx(web(rel, lang))]));
    expect(Object.keys(svc).sort()).toEqual(Object.keys(map).sort());
    for (const [key, [from, screenKey]] of Object.entries(map)) {
      expect(svc[key], `${lang} ${key}`).toBeTruthy();
      expect(svc[key], `${lang} ${key} differs from the screen's ${screenKey}`).toBe(src[from][screenKey]);
    }
  });
});
