const fs = require("fs");
const path = require("path");

/*
 * MOD-0357 S28-6 — the screen and the exported file say the SAME words for a task the reader may not read and a current
 * meeting the reader may not view. The screen takes them from the Report resx (`ActionTaskNotAccessible`,
 * `ActionCurrentMeetingNotAccessible`); the file takes them from Diten.Platform's MeetingReportExportPlaceholders.cs.
 * The two live in different services with no shared runtime l10n, so this test reads BOTH real files as text and holds
 * them to one sentence per key and language (the pattern of meeting-report-export-disclaimer-consistency.test.js).
 * The task sentence is also the value of MeetingsIndex's `LinkedTaskNotAccessible`: one wording for one idea.
 */

const repoRoot = path.resolve(__dirname, "..", "..", "..");
const RESX_DIR = path.join(repoRoot, "frontend", "Diten.Web", "Resources", "Views", "Meetings");
const REPORT_RESX_DIR = path.join(RESX_DIR, "Report");
const PLACEHOLDERS_CS = path.join(
  repoRoot, "services", "Diten.Platform", "src", "Diten.Platform.Application",
  "Features", "Meetings", "Services", "MeetingReportExportPlaceholders.cs"
);

const LANGUAGES = ["en", "tr", "fr", "es", "zh", "ar", "ru"];

function resxValue(dir, file, key) {
  const text = fs.readFileSync(path.join(dir, file), "utf8");
  const match = text.match(new RegExp(`<data name="${key}"[^>]*><value>([^<]*)</value>`));
  if (!match) {
    throw new Error(`${key} not found in ${file}`);
  }
  return match[1];
}

function fileTexts(language) {
  const text = fs.readFileSync(PLACEHOLDERS_CS, "utf8");
  const match = text.match(new RegExp(`\\["${language}"\\]\\s*=\\s*new\\("([^"]*)",\\s*"([^"]*)"\\)`));
  if (!match) {
    throw new Error(`["${language}"] entry not found in MeetingReportExportPlaceholders.cs`);
  }
  return { task: match[1], meeting: match[2] };
}

describe("MOD-0357 S28-6: the export's placeholder sentences equal the screen's, in all seven languages", () => {
  it.each(LANGUAGES)("%s: the task sentence is the same on the screen and in the file", (language) => {
    const screen = resxValue(REPORT_RESX_DIR, `MeetingReportIndex.${language}.resx`, "ActionTaskNotAccessible");

    expect(screen.length).toBeGreaterThan(0);
    expect(fileTexts(language).task).toBe(screen);
  });

  it.each(LANGUAGES)("%s: the current-meeting sentence is the same on the screen and in the file", (language) => {
    const screen = resxValue(REPORT_RESX_DIR, `MeetingReportIndex.${language}.resx`, "ActionCurrentMeetingNotAccessible");

    expect(screen.length).toBeGreaterThan(0);
    expect(fileTexts(language).meeting).toBe(screen);
  });

  it.each(LANGUAGES)("%s: the task sentence is the one the Meetings screen already shows for a linked task", (language) => {
    const report = resxValue(REPORT_RESX_DIR, `MeetingReportIndex.${language}.resx`, "ActionTaskNotAccessible");
    const meetings = resxValue(RESX_DIR, `MeetingsIndex.${language}.resx`, "LinkedTaskNotAccessible");

    expect(report).toBe(meetings);
  });

  it.each(LANGUAGES.filter((language) => language !== "en"))("%s: neither sentence is the English copy", (language) => {
    const english = { task: fileTexts("en").task, meeting: fileTexts("en").meeting };
    const own = fileTexts(language);

    expect(own.task).not.toBe(english.task);
    expect(own.meeting).not.toBe(english.meeting);
  });
});
