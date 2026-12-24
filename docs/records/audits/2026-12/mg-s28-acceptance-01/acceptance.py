#!/usr/bin/env python3
"""MG-MEET-S28 acceptance check, written by the CT (S-83). Read-only; standard library; no network, no build.

usage: python3 -I -B -X utf8 acceptance.py --stage p1|p2|p3|p4 --base <commit> [--trx FILE ...]
Stages are cumulative (p3 = p1+p2+p3). It measures the static facts the pack (MOD-0357 §24.31) fixes by name.
It does NOT replace the behaviour tests: a pass here with no green TRX is not acceptance.
exit 0 = all pass · 1 = at least one red · 2 = not measurable
"""
import argparse, pathlib, re, subprocess, sys
import xml.etree.ElementTree as ET

APP = "services/Diten.Platform/src/Diten.Platform.Application/"
SRC = "services/Diten.Platform/src/"
MEET = APP + "Features/Meetings/"
CMD = MEET + "Handlers/CommandHandlers/"
TESTS = "services/Diten.Platform/tests/Diten.Platform.Application.Tests/"
WEB = "frontend/Diten.Web/"
LANGS = ["en", "tr", "fr", "es", "zh", "ar", "ru"]
HANDLERS = {
    "MeetingCommandHandlers.cs": ["CreateMeetingHandler", "UpdateMeetingHandler", "CancelMeetingHandler",
                                  "ReassignMeetingOrganizerHandler", "AddMeetingAttendeesHandler", "RemoveMeetingAttendeeHandler"],
    "AgendaItemCommandHandlers.cs": ["AddAgendaItemHandler", "UpdateAgendaItemHandler", "DeleteAgendaItemHandler", "ReorderAgendaHandler"],
    "MinutesCommandHandlers.cs": ["SaveMinutesDraftHandler", "PublishMinutesHandler", "CorrectPublishedMinutesHandler"],
    "MeetingFollowUpCommandHandlers.cs": ["ScheduleFollowUpMeetingHandler"],
    "MeetingTaskBridgeCommandHandlers.cs": ["CreateTaskFromMeetingHandler", "LinkExistingTaskHandler"],
}
PROTECTED = [APP + "Features/Tasks", APP + "Features/WorkAggregation", "services/Diten.AuthService", "gateway",
             "tests/architecture", "tests/known-failures.tsv", "execution", ".antigravity", "AGENTS.md", ".github",
             WEB + "Views/Shared/_Layout.cshtml", WEB + "Views/Archive"]
results = []


def text(path):
    p = pathlib.Path(path)
    return p.read_text(encoding="utf-8-sig") if p.is_file() else ""


def code(path):
    """Source without comments, so a name in a comment never counts."""
    return re.sub(r"(?m)(?<!:)//.*$", "", re.sub(r"/\*.*?\*/", "", text(path), flags=re.S))


def check(name, ok, detail=""):
    results.append(bool(ok))
    print(f"{'GECTI' if ok else 'KIRMIZI'} {name}{' - ' + detail if detail and not ok else ''}")


def class_body(source, name):
    m = re.search(rf"\bclass\s+{name}\b", source)
    if not m:
        return ""
    following = re.search(r"(?m)^(?:public|internal)\s+(?:sealed\s+|static\s+|abstract\s+)*(?:class|record|interface)\b", source[m.end():])
    return source[m.start(): m.end() + following.start()] if following else source[m.start():]


def files_with(pattern):
    return sorted(str(p) for p in pathlib.Path(SRC).rglob("*.cs")
                  if "/obj/" not in str(p) and "/bin/" not in str(p) and re.search(pattern, code(p)))


def resx(path):
    if not pathlib.Path(path).is_file():
        return {}
    return {d.get("name"): (d.findtext("value") or "").strip() for d in ET.parse(path).getroot().iter("data")}


def check_resx(prefix, keys):
    tables = {lang: resx(f"{prefix}.{lang}.resx") for lang in LANGS}
    for key in keys:
        bad = [lang for lang in LANGS if not tables[lang].get(key) or (lang != "en" and tables[lang][key] == tables["en"].get(key))]
        check(f"resx {key} 7 dil", not bad, "eksik ya da Ingilizce kopya: " + ",".join(bad))


def p1():
    check("MeetingWriteAccess.cs", re.search(r"public\s+sealed\s+class\s+MeetingWriteAccess\b", code(MEET + "Services/MeetingWriteAccess.cs")))
    check("MeetingSystemOrigin.cs", re.search(r"public\s+sealed\s+class\s+MeetingSystemOrigin\b", code(MEET + "Services/MeetingSystemOrigin.cs")))
    for file, names in HANDLERS.items():
        source = code(CMD + file)
        for name in names:
            check(f"{name} MeetingWriteAccess kullaniyor", "MeetingWriteAccess" in class_body(source, name))
    made = files_with(r"new\s+MeetingSystemOrigin\s*\(")
    check("isaretleyici tek dosyada", made == [CMD + "GenerateDueMeetingSeriesHandler.cs"], str(made))
    check("chain_broken uyarisi", "meetings.series.chain_broken" in code(CMD + "GenerateDueMeetingSeriesHandler.cs"))
    check("DI kaydi", re.search(r"AddScoped<[^>]*\bMeetingWriteAccess>", code(APP + "DependencyInjection.cs")))
    check("sinif duzeyi koruma testi", "CSharpSyntaxTree.ParseText" in code(TESTS + "Meetings/MeetingWriteAccessGuardSourceTests.cs"))


def p2():
    models, api = code(MEET + "MeetingModels.cs"), "\n".join(code(p) for p in pathlib.Path(WEB + "wwwroot/assets/js/Meetings").rglob("api.js"))
    for value in ("MEETING_CREATE_CONFLICT", "MEETING_CREATOR_CANNOT_VIEW", "MEETING_FOLLOW_UP_CONFLICT"):
        check(f"neden kodu {value}", value in models and value in api, "sabit ya da kopru yok")
    check_resx(WEB + "Resources/Views/Meetings/MeetingsIndex", ["ErrorCreateConflict", "ErrorCreatorCannotView", "ErrorFollowUpConflict"])
    passed = files_with(r"\bRequireCreatorCanView\s*:")
    check("RequireCreatorCanView tek dosyada geciliyor", passed == [CMD + "MeetingFollowUpCommandHandlers.cs"], str(passed))
    check("HTTP test konagi", pathlib.Path(TESTS + "Meetings/MeetingAccessHttpMongoHost.cs").is_file())


def p3():
    schema = code("services/Diten.Platform/src/Diten.Platform.Infrastructure/Persistence/Schema/PlatformSchemaManifest.Meetings.cs")
    check("tekil dizin", "ux_meeting_agenda_items_tenant_meeting_carried_link" in schema)
    repos = [code(p) for p in pathlib.Path(SRC).rglob("IMeetingRepositories.cs")]
    body = re.search(r"interface\s+IAgendaItemRepository\b.*?(?=\binterface\b|\Z)", repos[0] if repos else "", re.S)
    check("IAgendaItemRepository.TryCreateAsync", body and "TryCreateAsync" in body.group(0))
    passed = files_with(r"\bPreAcceptedUserId\s*:")
    check("PreAcceptedUserId tek dosyada geciliyor", passed == [CMD + "MeetingFollowUpCommandHandlers.cs"], str(passed))


def p4():
    models = "\n".join(code(p) for p in pathlib.Path(MEET).rglob("MeetingReportModels.cs"))
    check("rapor modeli Guid? CurrentMeetingId", re.search(r"Guid\?\s+CurrentMeetingId", models))
    check("MEETING_NOT_ACCESSIBLE", "MEETING_NOT_ACCESSIBLE" in models)
    placeholders = code(MEET + "Services/MeetingReportExportPlaceholders.cs")
    check("disa aktarim metinleri 7 dil", placeholders and all(f'"{lang}"' in placeholders for lang in LANGS))
    check_resx(WEB + "Resources/Views/Meetings/Report/MeetingReportIndex", ["ActionTaskNotAccessible", "ActionCurrentMeetingNotAccessible"])
    check("cozumleyici CanView", any("CanView" in code(p) for p in pathlib.Path(MEET).rglob("MeetingRelatedRecordResolver.cs")))
    check("yazma matrisi testi", pathlib.Path(TESTS + "Meetings/MeetingWriteMatrixHttpMongoTests.cs").is_file())


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--stage", choices=["p1", "p2", "p3", "p4"], required=True)
    ap.add_argument("--base", required=True)
    ap.add_argument("--trx", nargs="*", default=[])
    args = ap.parse_args()
    if not pathlib.Path(MEET).is_dir():
        print("OLCULEMEDI: calisma agaci kokunde kos"); return 2
    diff = subprocess.run(["git", "diff", "--name-only", args.base, "--", *PROTECTED], capture_output=True, text=True)
    new = subprocess.run(["git", "ls-files", "--others", "--exclude-standard", "--", *PROTECTED], capture_output=True, text=True)
    if diff.returncode or new.returncode:
        print("OLCULEMEDI: " + (diff.stderr or new.stderr).strip()); return 2
    touched = (diff.stdout + new.stdout).split()
    check("korunan yollar degismedi", not touched, ", ".join(touched[:5]))
    for stage in (p1, p2, p3, p4)[: int(args.stage[1])]:
        stage()
    for path in args.trx:
        try:
            c = next(e for e in ET.parse(path).getroot().iter() if e.tag.endswith("}Counters"))
        except (OSError, ET.ParseError, StopIteration):
            print(f"OLCULEMEDI: {path}"); return 2
        ok = int(c.get("total")) > 0 and int(c.get("passed")) == int(c.get("total"))
        check(f"TRX {pathlib.Path(path).name}", ok, f"toplam {c.get('total')} gecen {c.get('passed')}")
    print(f"sonuc: {results.count(True)} gecti, {results.count(False)} kirmizi")
    return 0 if all(results) else 1


if __name__ == "__main__":
    sys.exit(main())
