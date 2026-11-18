const fs = require("fs");
const path = require("path");

/*
 * MOD-0040-FU02 DL-4 (AC-84; sabotage S-125) — the task type screens after the record-code service took over the
 * code: an optional code on create (required only where no system code can be given), a read-only code on edit with
 * its own "change the code" section, the code history on the details screen, and the seven-language texts.
 *
 * The screens are server-drawn (no script was added), so this reads the views, the controller and the resx files.
 */

const repoRoot = path.resolve(__dirname, "..", "..", "..");
const web = (...p) => path.join(repoRoot, "frontend", "Diten.Web", ...p);
const read = (...p) => fs.readFileSync(web(...p), "utf8");
const view = (name) => read("Views", "Tasks", "TaskTypes", name);

// Razor comments explain the rule in words like "required"; the assertions are about markup only.
const withoutRazorComments = (text) => text.replace(/@\*[\s\S]*?\*@/g, "");

const FORM = withoutRazorComments(view("_Form.cshtml"));
const EDIT = withoutRazorComments(view("Edit.cshtml"));
const DETAILS = withoutRazorComments(view("Details.cshtml"));
const CONTROLLER = read("Controllers", "TaskTypesController.cs");

const LANGS = ["en", "tr", "fr", "es", "zh", "ar", "ru"];

const readResx = (lang) => {
  const xml = read("Resources", "Views", "Tasks", "TaskTypes", `TaskTypesIndex.${lang}.resx`);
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

/*
 * The code column of the form has three branches, in this order: edit (read-only), CodeRequired (no group prefix —
 * a typed code is demanded), and the ordinary create (optional). The reason input below it has two.
 */
const codeColumn = between(FORM, '@Localizer["IdentitySection"]', 'asp-for="Name"');
const editBranch = between(codeColumn, "@if (isEdit)", "else if (Model.CodeRequired)");
const requiredBranch = between(codeColumn, "else if (Model.CodeRequired)", "\n                            else");
const optionalBranch = codeColumn.slice(
  codeColumn.indexOf("\n                            else", codeColumn.indexOf("else if (Model.CodeRequired)"))
);
const reasonBlock = between(FORM, "@if (!isEdit)", 'asp-for="Description"');
const reasonRequiredBranch = between(reasonBlock, "@if (Model.CodeRequired)", "else");
const reasonOptionalBranch = reasonBlock.slice(
  reasonBlock.indexOf("else", reasonBlock.indexOf("@if (Model.CodeRequired)"))
);

const SCREEN_KEYS = [
  "RecordCodeAssignedOnSave",
  "RecordCodeSuggested",
  "RecordCodeReason",
  "RecordCodeHistory",
  "RecordCodeLegacy",
  "RecordCodeChange",
  "RecordCodeManualRequired",
  "RecordCodeNewCode",
  "RecordCodeOrigin",
  "RecordCodeOriginSystem",
  "RecordCodeOriginManual",
  "RecordCodeStatus",
  "RecordCodeStatusActive",
  "RecordCodeStatusRetired",
  "RecordCodeChangedBy",
  "RecordCodeChangedAt",
];

// reason_code → resx key, as pack §11 lists them for the TTY family.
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
  GROUP_PREFIX_MISSING: "RecordCodeGroupPrefixMissing",
  GROUP_PREFIX_MISMATCH: "RecordCodeGroupPrefixMismatch",
  RECORD_CODE_TENANT_NOT_ACTIVE: "RecordCodeTenantNotActive",
};

const REQUIRED_MARK = /<span class="text-danger">\*<\/span>/;
const REQUIRED_ATTRIBUTE = /\srequired(\s|\/|>)/;

describe("AC-84 — the task type screens keep their tenant shell", () => {
  it.each(["Create.cshtml", "Edit.cshtml", "Details.cshtml", "Index.cshtml"])("%s carries the layout line", (name) => {
    expect(view(name)).toContain('Layout = "_LayoutTenantShell";');
  });
});

describe("AC-84 — the code input on create", () => {
  it("is optional in an aligned tenant: no required, no data-required, no asterisk", () => {
    expect(optionalBranch).toContain('asp-for="Code"');
    expect(optionalBranch).not.toMatch(REQUIRED_ATTRIBUTE);
    expect(optionalBranch).not.toContain("data-required");
    expect(optionalBranch).not.toMatch(REQUIRED_MARK);
  });

  it("shows the suggested code as its placeholder and says a blank code is assigned on save", () => {
    expect(optionalBranch).toContain('placeholder="@Model.SuggestedCode"');
    expect(optionalBranch).toContain('@Localizer["RecordCodeAssignedOnSave"]');
    expect(optionalBranch).toContain('@Localizer["RecordCodeSuggested"]');
  });

  it("is required only in the CodeRequired branch — with the asterisk and no placeholder", () => {
    expect(requiredBranch).toContain('asp-for="Code"');
    expect(requiredBranch).toMatch(REQUIRED_ATTRIBUTE);
    expect(requiredBranch).toContain('data-required="true"');
    expect(requiredBranch).toMatch(REQUIRED_MARK);
    expect(requiredBranch).not.toContain("placeholder=");
  });

  it("the whole form marks the code input required exactly once (the CodeRequired branch)", () => {
    const codeInputs = codeColumn.match(/<input asp-for="Code"[^>]*>/g) || [];
    expect(codeInputs).toHaveLength(3);
    expect(codeInputs.filter((input) => REQUIRED_ATTRIBUTE.test(input))).toHaveLength(1);
    expect(codeInputs.filter((input) => input.includes("data-required"))).toHaveLength(1);
  });

  it("demands the reason and shows the warning in the CodeRequired branch only", () => {
    expect(reasonRequiredBranch).toContain('@Localizer["RecordCodeManualRequired"]');
    expect(reasonRequiredBranch).toContain('asp-for="CodeReason"');
    expect(reasonRequiredBranch).toMatch(REQUIRED_ATTRIBUTE);
    expect(reasonRequiredBranch).toMatch(REQUIRED_MARK);

    expect(reasonOptionalBranch).toContain('asp-for="CodeReason"');
    expect(reasonOptionalBranch).not.toMatch(REQUIRED_ATTRIBUTE);
    expect(reasonOptionalBranch).not.toMatch(REQUIRED_MARK);
    expect(reasonOptionalBranch).not.toContain("RecordCodeManualRequired");
  });

  it("sends the reason only together with a typed code", () => {
    const payload = between(CONTROLLER, "private static object ToCreatePayload", "};");
    expect(payload).toContain("code = Nullable(model.Code)");
    expect(payload).toMatch(/codeReason = string\.IsNullOrWhiteSpace\(model\.Code\) \? null : Nullable\(model\.CodeReason\)/);
  });
});

describe("AC-84 — the edit screen", () => {
  it("keeps the code read-only on the ordinary form", () => {
    expect(editBranch).toMatch(/<input asp-for="Code"[^>]*\sreadonly/);
    expect(editBranch).not.toMatch(REQUIRED_ATTRIBUTE);
  });

  it('has its own "change the code" form posting to Edit/{id}/Code with the anti-forgery token', () => {
    const section = between(EDIT, 'id="taskTypeCodeChange"', "</section>");
    expect(section).toContain('@Localizer["RecordCodeChange"]');
    expect(section).toMatch(/<form asp-controller="TaskTypes" asp-action="ChangeCode" asp-route-id="@Model\.Id" method="post">/);
    expect(section).toContain("@Html.AntiForgeryToken()");
    expect(section).toContain('name="NewCode"');
    expect(section).toContain('name="Reason"');
    expect(section).toContain('<input type="hidden" name="ExpectedCurrentCode" value="@Model.Code" />');
    expect(section).toContain('<input type="hidden" name="ExpectedVersion" value="@Model.Version" />');

    const action = between(CONTROLLER, '[HttpPost("Edit/{id:guid}/Code")]', "public async Task<IActionResult> ChangeCode(");
    expect(action).toContain("[ValidateAntiForgeryToken]");
    expect(CONTROLLER).toContain("{ApiPath}/{id}/code\"");
  });

  it("shows the legacy note instead of the change form for a code that predates the service", () => {
    const section = between(EDIT, 'id="taskTypeCodeChange"', "</section>");
    const legacy = between(section, "@if (Model.CodeIsLegacy)", "else");
    expect(legacy).toContain('@Localizer["RecordCodeLegacy"]');
    expect(legacy).not.toContain("<form");
  });
});

describe("AC-84 — the details screen", () => {
  const section = between(DETAILS, 'id="taskTypeCodeHistory"', "bx-toggle-left");

  it("lists the code history: code, origin, status, reason, person, time", () => {
    expect(section).toContain('@Localizer["RecordCodeHistory"]');
    for (const key of ["Code", "RecordCodeOrigin", "RecordCodeStatus", "RecordCodeReason", "RecordCodeChangedBy", "RecordCodeChangedAt"]) {
      expect(section).toContain(`<th>@Localizer["${key}"]</th>`);
    }
    expect(section).toContain("@foreach (var row in Model.CodeHistory)");
  });

  it("prints origin and status through the resx, never the raw enum name", () => {
    expect(section).toContain('Localizer["RecordCodeOriginSystem"]');
    expect(section).toContain('Localizer["RecordCodeOriginManual"]');
    expect(section).toContain('Localizer["RecordCodeStatusActive"]');
    expect(section).toContain('Localizer["RecordCodeStatusRetired"]');
    expect(section).not.toMatch(/>\s*@row\.Origin\s*</);
    expect(section).not.toMatch(/>\s*@row\.Status\s*</);
  });

  it("shows the legacy note for a type whose code has no history", () => {
    const legacy = between(section, "@if (Model.CodeIsLegacy)", "else if");
    expect(legacy).toContain('@Localizer["RecordCodeLegacy"]');
    expect(CONTROLLER).toContain('payload?.ReasonCode == "RECORD_CODE_NOT_ASSIGNED"');
  });
});

describe("AC-84 — a mapped reason_code is shown localized, never as the service's English sentence", () => {
  it.each(Object.entries(REASON_KEYS))("%s → %s", (reasonCode, key) => {
    expect(CONTROLLER).toContain(`["${reasonCode}"] = "${key}"`);
  });

  it("the mapping is consulted before the envelope's errors[]", () => {
    const extract = between(CONTROLLER, "private async Task<List<string>> ExtractGatewayErrorsAsync", "private bool AddAuthHeaders");
    const mapped = extract.indexOf("ReasonCodeMessages.TryGetValue");
    const raw = extract.indexOf("payload?.Errors");
    expect(mapped).toBeGreaterThan(-1);
    expect(raw).toBeGreaterThan(mapped);
  });
});

describe("AC-84 — the texts exist in all seven languages", () => {
  const english = readResx("en");
  const keys = [...SCREEN_KEYS, ...Object.values(REASON_KEYS)];

  it.each(LANGS)("%s carries every record-code key with a value", (lang) => {
    const entries = readResx(lang);
    for (const key of keys) {
      expect(entries[key], `${lang}:${key}`).toBeTruthy();
      expect(entries[key].trim(), `${lang}:${key}`).not.toBe(key);
    }
  });

  it.each(LANGS.filter((lang) => lang !== "en"))("%s is a translation, not the English text", (lang) => {
    const entries = readResx(lang);
    for (const key of keys) {
      expect(entries[key], `${lang}:${key} is still the English text`).not.toBe(english[key]);
    }
  });

  it("every key the views print exists in the resx", () => {
    const printed = new Set();
    for (const text of [FORM, EDIT, DETAILS]) {
      for (const match of text.matchAll(/Localizer\["(RecordCode[A-Za-z]+)"\]/g)) {
        printed.add(match[1]);
      }
    }
    expect(printed.size).toBeGreaterThan(0);
    for (const key of printed) {
      expect(english[key], `en:${key}`).toBeTruthy();
    }
  });
});

describe("AC-84 — the list screen is not part of this change", () => {
  it.each([
    ["Views", "Tasks", "TaskTypes", "Index.cshtml"],
    ["Views", "Tasks", "TaskTypes", "_DataTable.cshtml"],
    ["Views", "Tasks", "TaskTypes", "_Filter.cshtml"],
    ["wwwroot", "assets", "js", "Tasks", "TaskTypes", "index.js"],
  ])("%s/%s/%s/%s exists and names no record-code text", (...parts) => {
    expect(fs.existsSync(web(...parts))).toBe(true);
    expect(read(...parts)).not.toContain("RecordCode");
  });
});
