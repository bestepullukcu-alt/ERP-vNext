const fs = require("fs");
const path = require("path");

/*
 * MOD-0040-FU02 DL-4 (AC-90; sabotage S-131) — the subscription plan screens after the record-code service took over
 * the code: optional on create (the placeholder is the suggested PLN-… code), still editable AND required on edit with
 * a reason input beside it (no separate "change the code" section — Q-24 B), the code history on the edit screen, and
 * a plan whose code predates the service staying editable with the legacy note (F-1 c). Two languages (Platform admin).
 *
 * The record-code parts are server-drawn, so this reads the views, the controller and the resx files.
 */

const repoRoot = path.resolve(__dirname, "..", "..", "..");
const web = (...p) => path.join(repoRoot, "frontend", "Diten.Web", ...p);
const read = (...p) => fs.readFileSync(web(...p), "utf8");
const view = (name) => read("Views", "Platform", "SubscriptionPlans", name);

// Razor comments explain the rule in words like "required"; the assertions are about markup only.
const withoutRazorComments = (text) => text.replace(/@\*[\s\S]*?\*@/g, "");

const FORM = withoutRazorComments(view("_Form.cshtml"));
const EDIT = withoutRazorComments(view("Edit.cshtml"));
const CONTROLLER = read("Controllers", "Platform", "SubscriptionPlansController.cs");

const LANGS = ["en", "tr"];

const readResx = (lang) => {
  const xml = read("Resources", "Views", "Platform", "SubscriptionPlans", `SubscriptionPlansIndex.${lang}.resx`);
  const entries = {};
  const re = /<data name="([^"]+)"[^>]*>\s*<value>([\s\S]*?)<\/value>\s*<\/data>/g;
  let m;
  while ((m = re.exec(xml))) {
    entries[m[1]] = m[2];
  }
  return entries;
};

const between = (text, start, end) => {
  const from = text.indexOf(start);
  expect(from, `marker not found: ${start}`).toBeGreaterThan(-1);
  const to = text.indexOf(end, from + start.length);
  expect(to, `marker not found: ${end}`).toBeGreaterThan(-1);
  return text.slice(from + start.length, to);
};

// The code column has two branches, in this order: edit, then create.
const codeColumn = between(FORM, '@Localizer["IdentitySection"]', 'asp-for="Name"');
const editBranch = between(codeColumn, "@if (isEdit)", "\n                            else");
const createBranch = codeColumn.slice(codeColumn.indexOf("\n                            else"));

const SCREEN_KEYS = [
  "RecordCodeAssignedOnSave",
  "RecordCodeSuggested",
  "RecordCodeReason",
  "RecordCodeHistory",
  "RecordCodeLegacy",
  "RecordCodeOrigin",
  "RecordCodeOriginSystem",
  "RecordCodeOriginManual",
  "RecordCodeOriginLegacy",
  "RecordCodeStatus",
  "RecordCodeStatusActive",
  "RecordCodeStatusRetired",
  "RecordCodeChangedBy",
  "RecordCodeChangedAt",
];

// reason_code → resx key: the TTY rule, without the tenant-only codes (a plan has no group prefix and no tenant).
const REASON_KEYS = {
  RECORD_CODE_REASON_REQUIRED: "RecordCodeReasonRequired",
  RECORD_CODE_MANUAL_FORMAT_INVALID: "RecordCodeManualFormatInvalid",
  RECORD_CODE_PATTERN_RESERVED: "RecordCodePatternReserved",
  RECORD_CODE_TAKEN: "RecordCodeTaken",
  RECORD_CODE_ALREADY_ASSIGNED: "RecordCodeAlreadyAssigned",
  RECORD_CODE_CONFLICT: "RecordCodeConflict",
  RECORD_CODE_LOCKED: "RecordCodeLocked",
  RECORD_CODE_UNCHANGED: "RecordCodeUnchanged",
  RECORD_CODE_IMMUTABLE: "RecordCodeImmutable",
  RECORD_CODE_COLLISION: "RecordCodeCollision",
  RECORD_CODE_NOT_ASSIGNED: "RecordCodeNotAssigned",
  RECORD_CODE_REQUEST_INVALID: "RecordCodeRequestInvalid",
  RECORD_CODE_PERMISSION_MISSING: "RecordCodePermissionMissing",
  RECORD_CODE_FORBIDDEN: "RecordCodeForbidden",
  RECORD_CODE_UNAVAILABLE: "RecordCodeUnavailable",
};

const REQUIRED_MARK = /<span class="text-danger">\*<\/span>/;
const REQUIRED_ATTRIBUTE = /\srequired(\s|\/|>)/;

describe("AC-90 — the plan screens keep the platform admin shell", () => {
  it.each(["Create.cshtml", "Edit.cshtml"])("%s carries the layout line", (name) => {
    expect(view(name)).toContain('Layout = "_LayoutPlatformAdmin";');
  });
});

describe("AC-90 — the code input on create", () => {
  it("is optional: no required attribute and no asterisk in the create branch", () => {
    expect(createBranch).toContain('asp-for="Code"');
    expect(createBranch).not.toMatch(REQUIRED_ATTRIBUTE);
    expect(createBranch).not.toMatch(REQUIRED_MARK);
  });

  it("shows the suggested PLN code as its placeholder and says a blank code is assigned on save", () => {
    expect(createBranch).toContain('placeholder="@Model.SuggestedCode"');
    expect(createBranch).toContain('@Localizer["RecordCodeAssignedOnSave"]');
    expect(createBranch).toContain('@Localizer["RecordCodeSuggested"]');
    expect(CONTROLLER).toContain("/api/platform/subscription-plans/code-preview");
  });
});

describe("AC-90 — the code input on edit", () => {
  it("stays required (an update without a code is refused as before)", () => {
    const input = (editBranch.match(/<input asp-for="Code"[^>]*>/) || [""])[0];
    expect(input).toMatch(REQUIRED_ATTRIBUTE);
    expect(editBranch).toMatch(REQUIRED_MARK);
  });

  it("is never read-only — not even for a plan whose code predates the service", () => {
    expect(codeColumn).not.toMatch(/readonly/i);
    expect(codeColumn).not.toMatch(/disabled/i);
    const legacy = between(editBranch, "@if (Model.CodeIsLegacy)", "}");
    expect(legacy).toContain('@Localizer["RecordCodeLegacy"]');
    expect(legacy).not.toContain("<input");
  });

  it("has a reason input beside it and no separate change-the-code section", () => {
    expect(FORM).toContain('<textarea asp-for="CodeReason"');
    expect(FORM).toContain('@Localizer["RecordCodeReason"]');
    expect(FORM + EDIT).not.toContain("RecordCodeChange\"");
    expect(FORM + EDIT + CONTROLLER).not.toMatch(/\bcodeChange\b/i);
    expect((FORM.match(/<form[\s>]/g) || []).length).toBe(1);
    expect(EDIT).not.toMatch(/<form[\s>]/);
  });

  it("sends the reason in the save payload, only together with a code", () => {
    const payload = between(CONTROLLER, "private static SubscriptionPlanSavePayload ToPayload", "};");
    expect(payload).toContain("Code = string.IsNullOrWhiteSpace(model.Code) ? null : model.Code");
    expect(payload).toMatch(/CodeReason = string\.IsNullOrWhiteSpace\(model\.Code\) \|\| string\.IsNullOrWhiteSpace\(model\.CodeReason\) \? null : model\.CodeReason/);
  });
});

describe("AC-90 — the code history on the edit screen", () => {
  const section = between(EDIT, 'id="subscriptionPlanCodeHistory"', "</section>");

  it("lists code, origin, status, reason, person and time", () => {
    expect(section).toContain('@Localizer["RecordCodeHistory"]');
    for (const key of ["Code", "RecordCodeOrigin", "RecordCodeStatus", "RecordCodeReason", "RecordCodeChangedBy", "RecordCodeChangedAt"]) {
      expect(section).toContain(`<th>@Localizer["${key}"]</th>`);
    }
    expect(section).toContain("@foreach (var row in Model.CodeHistory)");
    expect(CONTROLLER).toContain("/api/platform/subscription-plans/{id}/code-history");
  });

  it("prints a Legacy origin through RecordCodeOriginLegacy, never the raw enum name", () => {
    expect(section).toContain('"Legacy" => Localizer["RecordCodeOriginLegacy"].Value');
    expect(section).toContain('Localizer["RecordCodeOriginSystem"]');
    expect(section).toContain('Localizer["RecordCodeOriginManual"]');
    expect(section).not.toMatch(/>\s*@row\.Origin\s*</);
    expect(section).not.toMatch(/>\s*@row\.Status\s*</);
  });

  it("shows the legacy note in place of the table for a plan with no history", () => {
    const legacy = between(section, "@if (Model.CodeIsLegacy)", "else if");
    expect(legacy).toContain('@Localizer["RecordCodeLegacy"]');
    expect(legacy).not.toContain("<table");
    expect(CONTROLLER).toContain('payload?.ReasonCode == "RECORD_CODE_NOT_ASSIGNED"');
  });
});

describe("AC-90 — a mapped reason_code is shown localized, never as the service's English sentence", () => {
  it.each(Object.entries(REASON_KEYS))("%s → %s", (reasonCode, key) => {
    expect(CONTROLLER).toContain(`["${reasonCode}"] = "${key}"`);
  });

  it("the mapping is consulted before the envelope's errors[]", () => {
    const extract = between(CONTROLLER, "private async Task<List<string>> ExtractGatewayErrorsAsync", "private static SubscriptionPlanEditViewModel ToEditModel");
    const mapped = extract.indexOf("ReasonCodeMessages.TryGetValue");
    const raw = extract.indexOf("payload?.Errors");
    expect(mapped).toBeGreaterThan(-1);
    expect(raw).toBeGreaterThan(mapped);
  });
});

describe("AC-90 — the texts exist in both languages", () => {
  const english = readResx("en");
  const turkish = readResx("tr");
  const keys = [...SCREEN_KEYS, ...Object.values(REASON_KEYS)];

  it.each(LANGS)("%s carries every record-code key with a value", (lang) => {
    const entries = readResx(lang);
    for (const key of keys) {
      expect(entries[key], `${lang}:${key}`).toBeTruthy();
      expect(entries[key].trim(), `${lang}:${key}`).not.toBe(key);
    }
  });

  it("tr is a translation, not the English text", () => {
    for (const key of keys) {
      expect(turkish[key], `tr:${key} is still the English text`).not.toBe(english[key]);
    }
  });

  it("the legacy note says what changing a legacy code does", () => {
    expect(turkish.RecordCodeLegacy).toContain("kod geçmişine yazılır");
    expect(turkish.RecordCodeLegacy).toContain("bir daha kullanılamaz");
  });

  it("every key the views print exists in the resx", () => {
    const printed = new Set();
    for (const text of [FORM, EDIT]) {
      for (const match of text.matchAll(/Localizer\["(RecordCode[A-Za-z]+)"\]/g)) {
        printed.add(match[1]);
      }
    }
    expect(printed.size).toBeGreaterThan(0);
    for (const key of printed) {
      expect(english[key], `en:${key}`).toBeTruthy();
      expect(turkish[key], `tr:${key}`).toBeTruthy();
    }
  });
});

describe("AC-90 — the list screen is not part of this change", () => {
  it("Index.cshtml exists and names no record-code text", () => {
    expect(fs.existsSync(web("Views", "Platform", "SubscriptionPlans", "Index.cshtml"))).toBe(true);
    expect(view("Index.cshtml")).not.toContain("RecordCode");
  });
});
