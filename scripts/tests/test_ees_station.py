"""Tests of the EES work station keeper (scripts/ees/station.py) and its setup script (scripts/ees/station_setup.sh).

Every test builds its own fictional station in a temporary folder: settings, record, repository folder, state folder
and a home folder of its own (HOME points there). No real `claude` runs: the start command is a small Python script
that writes its argv, working folder, session and standard input to a file. The sync is a `python -c` stand-in, never
record_sync.py. No network: the setup test clones from a local bare repository. Names and addresses that could look
personal are assembled at run time so this file carries none.
"""
import hashlib
import importlib.util
import io
import json
import os
import shlex
import shutil
import stat
import subprocess
import sys
import tempfile
import time
import unittest
import unittest.mock
from datetime import datetime, timedelta
from pathlib import Path

TOOL = Path(__file__).resolve().parents[1] / "ees" / "station.py"
SETUP = Path(__file__).resolve().parents[1] / "ees" / "station_setup.sh"
RECORD_SYNC = Path(__file__).resolve().parents[1] / "ees" / "record_sync.py"
REPO_ROOT = Path(__file__).resolve().parents[2]
spec = importlib.util.spec_from_file_location("ees_station", TOOL)
station = importlib.util.module_from_spec(spec)
spec.loader.exec_module(station)

CODE = "G-06"
FAKE_START = (
    "import json, os, stat, sys\n"
    "out = os.path.join(sys.argv[1], 'launch-%d.json' % os.getpid())\n"
    "mine, null = os.fstat(0), os.stat(os.devnull)\n"
    "facts = {'argv': sys.argv[1:], 'cwd': os.getcwd(), 'pid': os.getpid(), 'sid': os.getsid(0),\n"
    "         'pgrp': os.getpgrp(), 'stdin_null': stat.S_ISCHR(mine.st_mode) and mine.st_rdev == null.st_rdev}\n"
    "with open(out + '.tmp', 'w', encoding='utf-8') as handle:\n"
    "    json.dump(facts, handle)\n"
    "os.replace(out + '.tmp', out)\n"
)
SYNC = ("import pathlib, sys; pathlib.Path(sys.argv[1]).write_text('x'); print('SYNC-CIKTISI-7f3a');"
        " [print(line) for line in sys.argv[3:]]; sys.exit(int(sys.argv[2]))")


def prompt(module, kind):
    return ("`.claude/skills/ees-at/SKILL.md` dosyasını baştan sona oku ve şu komut satırı için uygula: "
            f"`/ees-at {module} {kind}`. \"Açılış\" adımlarından başla.")


def atama(code=CODE, module="MOD-0023", when="2026-12-10 09:00", rest="sahibin sözüyle"):
    return f"kule: · atama · {when} · {code} · {module} · {rest}"


def brif(text, when="2026-12-10 09:05"):
    return f"kule: · brif · {when} · {text}"


def kimlik(kind="ek iş", module="MOD-0023", when="2026-12-10 09:05", name="Örnek Modül", rest=()):
    head = f"{module} {name}" if name else module
    return " · ".join([f"kule: · brif · {when} · kimlik · {head}", kind, *rest])


def wait_for(condition, seconds=15.0):
    """Polls a condition, bounded."""
    end = time.monotonic() + seconds
    while time.monotonic() < end:
        if condition():
            return True
        time.sleep(0.05)
    return condition()


class Station:
    """A fictional work station inside a temporary folder."""

    def __init__(self, base):
        self.base = Path(base)
        self.home = self.base / "home"
        self.home.mkdir()
        self.record = self.base / "record"
        (self.record / "lanes").mkdir(parents=True)
        (self.record / "ct.md").write_text(
            "kule: · sohbet açılışı · 2026-12-01 09:00 · yeni kule sohbeti açıldı, yazan: sahip (G-01)\n",
            encoding="utf-8")
        (self.record / "lanes" / "plan.md").write_text("plan: · durum · 2026-12-01 09:10 · plan açıldı\n",
                                                       encoding="utf-8")
        self.repo = self.base / "repo"
        self.repo.mkdir()
        self.state = self.home / "state" / "ees-station"
        self.out = self.base / "launched"
        self.out.mkdir()
        self.fake = self.base / "fake_start.py"
        self.fake.write_text(FAKE_START, encoding="utf-8")
        self.synced = self.base / "synced"
        self.config = self.base / "station.json"
        self.settings = {
            "code": CODE,
            "repo": str(self.repo),
            "start": [sys.executable, "-B", str(self.fake), str(self.out), "{mod}", "{kind}", "{name}", "{prompt}"],
            "max_active": 1,
            "load_limit": 12,
            "state_dir": str(self.state),
            "sync": [sys.executable, "-c", SYNC, str(self.synced), "0"],
        }
        self.save()

    def save(self):
        self.config.write_text(json.dumps(self.settings), encoding="utf-8")

    def sync_exit(self, code, *lines):
        self.settings["sync"] = [sys.executable, "-c", SYNC, str(self.synced), str(code), *lines]
        self.save()

    def lane(self, digits, *lines, name=None):
        path = self.record / "lanes" / (name or f"mod-{digits}.md")
        path.write_text("".join(line + "\n" for line in lines), encoding="utf-8")
        return path

    def env(self):
        return dict(os.environ, HOME=str(self.home), PYTHONDONTWRITEBYTECODE="1")

    def command(self, *args, load="1"):
        cmd = [sys.executable, "-B", str(TOOL), args[0], "--config", str(self.config), "--record", str(self.record)]
        if load is not None:
            cmd += ["--load", load]
        return cmd + list(args[1:])

    def run(self, *args, load="1"):
        return subprocess.run(self.command(*args, load=load), stdout=subprocess.PIPE, stderr=subprocess.STDOUT,
                              text=True, env=self.env(), timeout=120)

    def rows(self):
        path = self.state / "started.tsv"
        if not path.exists():
            return []
        return [line.split("\t") for line in path.read_text(encoding="utf-8").splitlines() if line]

    def starts(self):
        """Modules the keeper counts as started (rule 6), in the order of their last row."""
        return list(station.started_modules([tuple(row + [""] * (4 - len(row)))[:4] for row in self.rows()]))

    def launches(self, expected=1):
        wait_for(lambda: len(list(self.out.glob("launch-*.json"))) >= expected)
        return [json.loads(path.read_text(encoding="utf-8")) for path in sorted(self.out.glob("launch-*.json"))]

    def digest(self):
        found = {}
        for path in sorted(self.record.rglob("*")):
            if path.is_file():
                found[str(path.relative_to(self.record))] = hashlib.sha256(path.read_bytes()).hexdigest()
        return found


class Base(unittest.TestCase):
    def setUp(self):
        self.tmp = tempfile.TemporaryDirectory(prefix="ees-station-")
        self.addCleanup(self.tmp.cleanup)
        self.st = Station(self.tmp.name)

    def assertNotStarted(self, result, module, reason):
        self.assertEqual(result.returncode, 0, result.stdout)
        self.assertEqual(self.st.starts(), [], result.stdout)
        self.assertIn(f"{module} · başlatılmaz: {reason}", result.stdout)
        self.assertEqual(list(self.st.out.glob("launch-*.json")), [])

    def assertClean(self, text):
        """One-line messages only: no traceback, no full path."""
        self.assertNotIn("Traceback", text)
        for path in (str(self.st.base), str(Path(self.st.base).resolve()), str(Path.home())):
            self.assertNotIn(path, text)


class HappyPath(Base):
    def test_assigned_team_starts_fake_command_in_repo_with_placeholders_filled(self):
        self.st.settings["start"] = self.st.settings["start"] + ["x-{mod}-{kind}", "{unknown}"]
        self.st.save()
        self.st.lane("0023", atama(), kimlik("ek iş"))
        result = self.st.run("run-once")
        self.assertEqual(result.returncode, 0, result.stdout)
        self.assertIn("MOD-0023 · başlatılır · iş türü ek", result.stdout)
        self.assertIn("başlatıldı · MOD-0023", result.stdout)
        self.assertTrue(self.st.synced.exists(), "eşitleme komutu koşmadı")
        launches = self.st.launches()
        self.assertEqual(len(launches), 1)
        self.assertEqual(launches[0]["argv"], [str(self.st.out), "MOD-0023", "ek", "DTN-EES-AT-MOD-0023",
                                               prompt("MOD-0023", "ek"), "x-MOD-0023-ek", "{unknown}"])
        self.assertEqual(Path(launches[0]["cwd"]).resolve(), self.st.repo.resolve())
        rows = self.st.rows()
        self.assertEqual([row[3] for row in rows][0], "başlatılıyor")      # reserved before the start
        self.assertEqual(len(rows), 2)
        self.assertEqual(rows[1][:2], ["MOD-0023", "ek"])
        self.assertRegex(rows[1][3], r"^[0-9]+$")
        self.assertTrue((self.st.state / "MOD-0023.log").exists())

    def test_started_process_has_its_own_session_and_no_stdin(self):
        self.st.lane("0023", atama(), kimlik("ek iş"))
        self.assertEqual(self.st.run("run-once").returncode, 0)
        launched = self.st.launches()[0]
        # the keeper ran in this test's session; the session it starts leads its own session and group
        self.assertNotEqual(launched["sid"], os.getsid(0))
        self.assertEqual(launched["sid"], launched["pid"])
        self.assertEqual(launched["pgrp"], launched["pid"])
        self.assertTrue(launched["stdin_null"])

    def test_each_work_type_value_is_read_exactly(self):
        for value, word in (("sıfırdan modül", "sıfırdan"), ("sıfırdan iş", "sıfırdan"), ("yarım modül", "yarım"),
                            ("yarım iş", "yarım"), ("ek iş", "ek"), ("modüle ek", "ek"),
                            ("küçük düzeltme", "küçük"), ("küçük iş", "küçük")):
            lane = station.judge("MOD-0023", atama() + "\n" + kimlik(value) + "\n", CODE)
            self.assertEqual((lane.state, lane.kind), ("aday", word), value)
        for value in ("Ek iş", "ek iş yapılacak", "ek", "küçük düzeltme gerekli", "EK İŞ"):
            lane = station.judge("MOD-0023", atama() + "\n" + kimlik(value) + "\n", CODE)
            self.assertEqual((lane.state, lane.reason), ("ret", "iş türü okunamadı: kimlik girdisinde iş türü yok"),
                             value)

    def test_identity_entries_of_the_real_record_shape_are_read(self):
        lane = station.judge("MOD-0288", atama(module="MOD-0288") + "\n"
                             + "kule: · brif · 2026-12-07 15:10 · kimlik · MOD-0288 Organization, Person & Position"
                               " Directory · ek iş\n", CODE)
        self.assertEqual((lane.state, lane.kind), ("aday", "ek"))
        lane = station.judge("MOD-0251", atama(module="MOD-0251") + "\n"
                             + "kule: · brif · 2026-12-07 15:10 · kimlik · MOD-0251 Core HR / Employee Master · yarım"
                               " modül · eski paket sözleşme sayılmaz, yerini kısa paket alır\n", CODE)
        self.assertEqual((lane.state, lane.kind), ("aday", "yarım"))
        lane = station.judge("MOD-0023", atama() + "\n" + kimlik("küçük iş", name="") + "\n", CODE)
        self.assertEqual((lane.state, lane.kind), ("aday", "küçük"))

    def test_last_line_without_line_feed_is_not_read(self):
        path = self.st.lane("0023", atama(), kimlik("ek iş"))
        path.write_text(path.read_text(encoding="utf-8").rstrip("\n"), encoding="utf-8")
        self.assertNotStarted(self.st.run("run-once"), "MOD-0023", "kaydın son satırı bitmemiş")

    def test_record_starting_with_bom_is_named_not_taken_for_unassigned(self):
        path = self.st.lane("0023", atama(), kimlik("ek iş"))
        path.write_bytes(b"\xef\xbb\xbf" + path.read_bytes())
        result = self.st.run("run-once")
        self.assertNotStarted(result, "MOD-0023", "dosya BOM ile başlıyor")
        self.assertNotIn("ataması olmayan", result.stdout)


class EachRuleBlocks(Base):
    """Rule by rule: when one does not hold, nothing starts."""

    def test_rule2_assigned_to_another_code_not_started(self):
        self.st.lane("0023", atama(code="G-07"), kimlik("ek iş"))
        result = self.st.run("run-once")
        self.assertEqual(result.returncode, 0, result.stdout)
        self.assertEqual(self.st.starts(), [])
        self.assertIn("başka koda atanmış: 1", result.stdout)
        self.assertNotIn("MOD-0023 · başlatılır", result.stdout)

    def test_rule2_code_must_be_equal_not_a_prefix(self):
        self.st.lane("0023", atama(code="G-060"), kimlik("ek iş"))
        result = self.st.run("run-once")
        self.assertEqual(self.st.starts(), [], result.stdout)
        self.assertIn("başka koda atanmış: 1", result.stdout)

    def test_rule2_last_assignment_moved_to_another_code_not_started(self):
        self.st.lane("0023", atama(), kimlik("ek iş"), atama(code="G-07", when="2026-12-11 09:00"))
        result = self.st.run("run-once")
        self.assertEqual(self.st.starts(), [], result.stdout)
        self.assertIn("başka koda atanmış: 1", result.stdout)

    def test_rule3_team_entry_present_is_handover_not_started(self):
        self.st.lane("0023", atama(), kimlik("ek iş"),
                     "takım: · durum · 2026-12-10 10:00 · sohbet açıldı, G-02 yazıyor (sahip: hayır), ek iş")
        self.assertNotStarted(self.st.run("run-once"), "MOD-0023", "kayıtta takım girdisi var")

    def test_rule3_team_entry_before_a_reassignment_still_blocks(self):
        self.st.lane("0023", atama(code="G-02", when="2026-12-01 09:00"),
                     "takım: · durum · 2026-12-01 10:00 · sohbet açıldı, G-02 yazıyor",
                     atama(when="2026-12-10 09:00"), kimlik("ek iş"))
        self.assertNotStarted(self.st.run("run-once"), "MOD-0023", "kayıtta takım girdisi var")

    def test_rule4_closed_after_assignment_not_started(self):
        self.st.lane("0023", atama(), kimlik("ek iş"), "kule: · kapandı · 2026-12-11 09:00 · kapandı")
        self.assertNotStarted(self.st.run("run-once"), "MOD-0023", "son atamadan sonra 'kapandı' girdisi var")

    def test_rule4_stop_requested_after_assignment_not_started(self):
        self.st.lane("0023", atama(), kimlik("ek iş"), "kule: · durdurma istendi · 2026-12-11 09:00 · sahip")
        self.assertNotStarted(self.st.run("run-once"), "MOD-0023",
                              "son atamadan sonra 'durdurma istendi' girdisi var")

    def test_rule4_stopped_by_a_person_after_assignment_not_started(self):
        self.st.lane("0023", atama(), kimlik("ek iş"), "G-02 · durduruldu · 2026-12-11 09:00 · bekle")
        self.assertNotStarted(self.st.run("run-once"), "MOD-0023", "son atamadan sonra 'durduruldu' girdisi var")

    def test_rule4_closed_before_a_new_assignment_does_not_block(self):
        self.st.lane("0023", atama(), "kule: · kapandı · 2026-12-11 09:00 · eski",
                     atama(when="2026-12-12 09:00"), kimlik("küçük düzeltme", when="2026-12-12 09:01"))
        result = self.st.run("run-once")
        self.assertIn("MOD-0023 · başlatılır · iş türü küçük", result.stdout)

    def test_rule5_identity_entry_missing_not_started(self):
        self.st.lane("0023", atama(rest="sahibin sözüyle, sıfırdan modül"), brif("iş türü: modüle ek"))
        self.assertNotStarted(self.st.run("run-once"), "MOD-0023", "iş türü okunamadı: kimlik girdisi yok")

    def test_rule5_work_type_only_from_the_identity_entry(self):
        # the same value in a brief entry that is not `kimlik` is no work type
        self.st.lane("0023", atama(), brif("not · MOD-0023 Örnek · ek iş"), brif("ek iş"))
        self.assertNotStarted(self.st.run("run-once"), "MOD-0023", "iş türü okunamadı: kimlik girdisi yok")

    def test_rule5_identity_entry_of_another_module_is_not_read(self):
        self.st.lane("0023", atama(), kimlik("ek iş", module="MOD-0024"), kimlik("ek iş", module="MOD-00231"))
        self.assertNotStarted(self.st.run("run-once"), "MOD-0023", "iş türü okunamadı: kimlik girdisi yok")

    def test_rule5_identity_entry_without_work_type_not_started(self):
        self.st.lane("0023", atama(), kimlik("ilk iş karşılaştırma tablosu"))
        self.assertNotStarted(self.st.run("run-once"), "MOD-0023",
                              "iş türü okunamadı: kimlik girdisinde iş türü yok")

    def test_rule5_two_work_types_not_started(self):
        self.st.lane("0023", atama(), kimlik("ek iş", rest=("küçük düzeltme",)))
        self.assertNotStarted(self.st.run("run-once"), "MOD-0023",
                              "iş türü okunamadı: kimlik girdisinde birden çok iş türü")

    def test_rule5_two_identity_entries_not_started(self):
        self.st.lane("0023", atama(), kimlik("ek iş"), kimlik("ek iş", when="2026-12-10 09:06"))
        self.assertNotStarted(self.st.run("run-once"), "MOD-0023", "iş türü okunamadı: birden çok kimlik girdisi")

    def test_rule5_identity_entry_before_last_assignment_is_not_read(self):
        self.st.lane("0023", atama(), kimlik("ek iş"), atama(when="2026-12-11 09:00"))
        self.assertNotStarted(self.st.run("run-once"), "MOD-0023", "iş türü okunamadı: kimlik girdisi yok")

    def test_rule6_already_started_not_started_again_until_retry(self):
        self.st.lane("0023", atama(), kimlik("ek iş"))
        self.st.state.mkdir(parents=True)
        (self.st.state / "started.tsv").write_text("MOD-0023\tek\t2026-12-10 09:10:00\t999999\n", encoding="utf-8")
        result = self.st.run("run-once")
        self.assertIn("MOD-0023 · başlatılmaz: daha önce başlatıldı", result.stdout)
        self.assertEqual(list(self.st.out.glob("launch-*.json")), [])
        again = self.st.run("run-once", "--retry", "MOD-0023")
        self.assertEqual(again.returncode, 0, again.stdout)
        self.assertIn("başlatıldı · MOD-0023", again.stdout)
        self.assertEqual(len(self.st.launches()), 1)

    def test_rule6_reserved_row_counts_as_started(self):
        self.st.lane("0023", atama(), kimlik("ek iş"))
        self.st.state.mkdir(parents=True)
        (self.st.state / "started.tsv").write_text("MOD-0023\tek\t2026-12-10 09:10:00\tbaşlatılıyor\n",
                                                   encoding="utf-8")
        result = self.st.run("run-once")
        self.assertIn("MOD-0023 · başlatılmaz: daha önce başlatıldı", result.stdout)
        self.assertEqual(list(self.st.out.glob("launch-*.json")), [])

    def test_rule6_retry_refused_while_previous_session_lives(self):
        self.st.lane("0023", atama(), kimlik("ek iş"))
        self.st.state.mkdir(parents=True)
        (self.st.state / "started.tsv").write_text(f"MOD-0023\tek\t2026-12-10 09:10:00\t{os.getpid()}\n",
                                                   encoding="utf-8")
        result = self.st.run("run-once", "--retry", "MOD-0023")
        self.assertEqual(result.returncode, 2, result.stdout)
        self.assertEqual(len(self.st.rows()), 1)
        self.assertFalse(self.st.synced.exists())

    def test_rule7_high_load_not_started(self):
        self.st.lane("0023", atama(), kimlik("ek iş"))
        self.assertNotStarted(self.st.run("run-once", load="12.5"), "MOD-0023", "yük 12.50, eşik 12")

    def test_rule7_load_equal_to_limit_blocks_just_below_starts(self):
        self.st.lane("0023", atama(), kimlik("ek iş"))
        self.assertNotStarted(self.st.run("run-once", load="12"), "MOD-0023", "yük 12.00, eşik 12")
        below = self.st.run("run-once", load="11.99")
        self.assertIn("başlatıldı · MOD-0023", below.stdout)

    def test_rule7_load_not_measured_not_started(self):
        self.st.lane("0023", atama(), kimlik("ek iş"))
        out = io.StringIO()
        with unittest.mock.patch.object(station, "measure_load", return_value=None):
            code = station.main(["check", "--config", str(self.st.config), "--record", str(self.st.record)], out)
        self.assertEqual(code, 0)
        self.assertIn("MOD-0023 · başlatılmaz: yük ölçülemedi", out.getvalue())

    def test_rule8_active_session_limit_full_not_started(self):
        self.st.lane("0023", atama(), kimlik("ek iş"))
        self.st.state.mkdir(parents=True)
        # this test's own process stands for a session the keeper started earlier and that still lives
        (self.st.state / "started.tsv").write_text(f"MOD-0099\tek\t2026-12-10 08:00:00\t{os.getpid()}\n",
                                                   encoding="utf-8")
        result = self.st.run("run-once")
        self.assertIn("MOD-0023 · başlatılmaz: etkin oturum sınırı dolu (1/1)", result.stdout)
        self.assertEqual(self.st.starts(), ["MOD-0099"])

    def test_rule8_ended_session_does_not_count(self):
        ended = subprocess.Popen([sys.executable, "-c", "pass"])
        ended.wait(timeout=30)
        self.st.lane("0023", atama(), kimlik("ek iş"))
        self.st.state.mkdir(parents=True)
        (self.st.state / "started.tsv").write_text(f"MOD-0099\tek\t2026-12-10 08:00:00\t{ended.pid}\n",
                                                   encoding="utf-8")
        result = self.st.run("run-once")
        self.assertIn("başlatıldı · MOD-0023", result.stdout)

    def test_rule1_file_name_and_assignment_module_mismatch_not_started(self):
        self.st.lane("0023", atama(module="MOD-0024"), kimlik("ek iş"))
        self.assertNotStarted(self.st.run("run-once"), "MOD-0023",
                              "dosya adındaki modül ile atamadaki modül uyuşmuyor")

    def test_assignment_with_bad_time_not_started(self):
        for when in ("9:00", "2026-13-40 25:61", "2026-12-16T09:00"):
            self.st.lane("0023", atama(when=when), kimlik("ek iş"))
            self.assertNotStarted(self.st.run("run-once"), "MOD-0023", "son atamanın zamanı okunamadı")

    def test_short_assignment_line_is_named_not_a_crash(self):
        self.st.lane("0023", "kule: · atama · 2026-12-10 09:00", kimlik("ek iş"))
        result = self.st.run("run-once")
        self.assertNotStarted(result, "MOD-0023", "son atama satırı okunamadı")
        self.assertClean(result.stdout)


class ModuleIds(Base):
    def test_malformed_module_ids_are_refused(self):
        self.st.lane("12", atama(module="MOD-12"), kimlik("ek iş", module="MOD-12"), name="mod-12.md")
        self.st.lane("0023", atama(module="MOD-0023; x"), kimlik("ek iş"))
        result = self.st.run("run-once")
        self.assertEqual(result.returncode, 0, result.stdout)
        self.assertIn("dosya mod-12.md · başlatılmaz: dosya adı lanes/mod-<4 hane>.md biçiminde değil", result.stdout)
        self.assertIn("MOD-0023 · başlatılmaz: dosya adındaki modül ile atamadaki modül uyuşmuyor", result.stdout)
        self.assertEqual(self.st.starts(), [])
        for bad in ("MOD-12", "MOD-0023; x", "mod-0023"):
            refused = self.st.run("run-once", "--retry", bad)
            self.assertEqual(refused.returncode, 2, refused.stdout)
        self.assertEqual(self.st.rows(), [])

    def test_command_for_refuses_unchecked_module_or_work_type(self):
        start = ["x", "{mod}", "{kind}"]
        self.assertEqual(station.command_for(start, "MOD-0023", "küçük"), ["x", "MOD-0023", "küçük"])
        for module, kind in (("MOD-12", "ek"), ("MOD-0023; x", "ek"), ("MOD-0023\n", "ek"), ("MOD-0023", "ek iş"),
                             ("MOD-0023", "sürüm"), ("MOD-0023", "$(id)")):
            with self.assertRaises(station.LaunchError, msg=(module, kind)):
                station.command_for(start, module, kind)

    def test_free_text_of_the_record_never_reaches_the_command(self):
        self.st.lane("0023",
                     atama(rest="sahibin sözüyle; ad: $(whoami) `id`"),
                     brif('serbest · "; rm -rf ~ # $(touch pwned) ${HOME} {prompt} {mod}'),
                     "devamı yeni satırda: \"; rm -rf ~ # $(touch pwned2)",
                     kimlik("ek iş", name="Ad $(whoami) `id` {name}", rest=("\"; rm -rf ~ #", "${HOME}")))
        result = self.st.run("run-once")
        self.assertEqual(result.returncode, 0, result.stdout)
        launches = self.st.launches()
        self.assertEqual(len(launches), 1, result.stdout)
        self.assertEqual(launches[0]["argv"], [str(self.st.out), "MOD-0023", "ek", "DTN-EES-AT-MOD-0023",
                                               prompt("MOD-0023", "ek")])
        joined = "\n".join(launches[0]["argv"])
        for piece in ("rm -rf", "$(", "`id`", "pwned", "${HOME}", "devamı", "whoami", "Ad "):
            self.assertNotIn(piece, joined)
        self.assertNotIn("\n", "".join(launches[0]["argv"]))
        self.assertFalse((self.st.repo / "pwned").exists())
        self.assertNotIn("rm -rf", result.stdout)


class StateFile(Base):
    def test_state_file_not_writable_starts_nothing_and_exits_2(self):
        self.st.lane("0023", atama(), kimlik("ek iş"))
        self.st.state.mkdir(parents=True)
        tsv = self.st.state / "started.tsv"
        tsv.write_text("", encoding="utf-8")
        tsv.chmod(stat.S_IRUSR)
        self.addCleanup(tsv.chmod, stat.S_IRUSR | stat.S_IWUSR)
        for _ in range(2):          # the next round does not start it either
            result = self.st.run("run-once")
            self.assertEqual(result.returncode, 2, result.stdout)
            self.assertIn("durum dosyası (started.tsv) yazılamadı: hiçbir şey başlatılmadı", result.stdout)
            self.assertClean(result.stdout)
        time.sleep(0.5)
        self.assertEqual(list(self.st.out.glob("launch-*.json")), [])

    def test_unexpected_file_system_error_is_one_line_without_path(self):
        out = io.StringIO()
        hidden = str(Path.home() / "gizli-klasor" / "dosya")
        with unittest.mock.patch.object(station, "cmd_check", side_effect=PermissionError(13, "izin yok", hidden)):
            code = station.main(["check", "--config", str(self.st.config), "--record", str(self.st.record)], out)
        self.assertEqual(code, 2)
        lines = out.getvalue().splitlines()
        self.assertEqual(len(lines), 1, lines)
        self.assertIn("PermissionError", lines[0])
        self.assertIn("~/gizli-klasor/dosya", lines[0])
        self.assertNotIn(str(Path.home()) + "/", lines[0])
        with unittest.mock.patch.object(station, "cmd_check", side_effect=OSError(5, "g/ç", "/opt/baska/yer")):
            station.main(["check", "--config", str(self.st.config), "--record", str(self.st.record)], out)
        self.assertIn("…/yer", out.getvalue())
        self.assertNotIn("/opt/baska", out.getvalue())

    def test_start_command_that_cannot_run_exits_2_and_module_stays_candidate(self):
        good = list(self.st.settings["start"])
        self.st.settings["start"] = [str(self.st.base / "olmayan-komut"), "{mod}"]
        self.st.save()
        self.st.lane("0023", atama(), kimlik("ek iş"))
        result = self.st.run("run-once")
        self.assertEqual(result.returncode, 2, result.stdout)
        self.assertIn("BAŞLATMA · başlatma komutu çalışmadı (FileNotFoundError)", result.stdout)
        self.assertClean(result.stdout)
        self.assertEqual([row[3] for row in self.st.rows()], ["başlatılıyor", "başlatılamadı"])
        self.assertEqual(self.st.starts(), [])
        self.st.settings["start"] = good
        self.st.save()
        fixed = self.st.run("run-once")
        self.assertIn("başlatıldı · MOD-0023", fixed.stdout)
        self.assertEqual(len(self.st.launches()), 1)


class SettingsAndSync(Base):
    def test_missing_start_exits_2_and_nothing_runs(self):
        del self.st.settings["start"]
        self.st.save()
        self.st.lane("0023", atama(), kimlik("ek iş"))
        result = self.st.run("run-once")
        self.assertEqual(result.returncode, 2, result.stdout)
        self.assertIn("AYAR · start yok", result.stdout)
        self.assertFalse(self.st.synced.exists())
        self.assertFalse(self.st.state.exists())
        self.assertEqual(list(self.st.out.glob("launch-*.json")), [])

    def test_bad_settings_exit_2(self):
        for change in ({"code": "G6"}, {"code": "G-06\n"}, {"start": "claude -p"}, {"start": []},
                       {"max_active": True}, {"load_limit": 0}, {"repo": "relative/repo"}, {"surprise": 1},
                       {"repo": str(self.st.base / "missing")}):
            settings = dict(self.st.settings, **change)
            self.st.config.write_text(json.dumps(settings), encoding="utf-8")
            result = self.st.run("run-once")
            self.assertEqual(result.returncode, 2, (change, result.stdout))
        self.st.config.unlink()
        self.assertEqual(self.st.run("check").returncode, 2)
        self.st.config.write_text("{not json", encoding="utf-8")
        self.assertEqual(self.st.run("check").returncode, 2)
        self.assertFalse(self.st.synced.exists())

    def test_record_folder_from_paths_file_first_line(self):
        self.st.lane("0023", atama(), kimlik("ek iş"))
        paths = self.st.base / "paths"
        paths.write_text(f"{self.st.record}\n{self.st.base / 'private'}\n{self.st.base / 'exchange'}\n",
                         encoding="utf-8")
        cmd = [sys.executable, "-B", str(TOOL), "check", "--config", str(self.st.config), "--paths", str(paths),
               "--load", "1"]
        result = subprocess.run(cmd, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True,
                                env=self.st.env(), timeout=60)
        self.assertEqual(result.returncode, 0, result.stdout)
        self.assertIn("MOD-0023 · başlatılır", result.stdout)

    def test_sync_exit_4_or_2_starts_nothing_and_exits_3(self):
        self.st.lane("0023", atama(), kimlik("ek iş"))
        for code in (4, 2):
            self.st.sync_exit(code)
            result = self.st.run("run-once")
            self.assertEqual(result.returncode, 3, result.stdout)
            self.assertIn(f"eşitleme başarısız (çıkış {code})", result.stdout)
            self.assertEqual(self.st.starts(), [])
        self.assertTrue(self.st.synced.exists())

    def test_sync_exit_3_goes_on(self):
        self.st.sync_exit(3)
        self.st.lane("0023", atama(), kimlik("ek iş"))
        result = self.st.run("run-once")
        self.assertEqual(result.returncode, 0, result.stdout)
        self.assertIn("başlatıldı · MOD-0023", result.stdout)

    def test_sync_exit_5_is_skipped_and_the_round_goes_on(self):
        self.st.sync_exit(5)
        self.st.lane("0023", atama(), kimlik("ek iş"))
        result = self.st.run("run-once")
        self.assertEqual(result.returncode, 0, result.stdout)
        self.assertIn("eşitleme atlandı (başka örnek eşitliyor)", result.stdout)
        self.assertIn("başlatıldı · MOD-0023", result.stdout)

    def test_sync_output_goes_to_sync_log_not_to_the_screen(self):
        self.st.lane("0023", atama(), kimlik("ek iş"))
        result = self.st.run("run-once")
        self.assertNotIn("SYNC-CIKTISI-7f3a", result.stdout)
        self.assertIn("SYNC-CIKTISI-7f3a", (self.st.state / "sync.log").read_text(encoding="utf-8"))

    def test_check_neither_syncs_nor_starts_nor_writes(self):
        self.st.lane("0023", atama(), kimlik("ek iş"))
        self.st.lane("0024", atama(code="G-07", module="MOD-0024"), kimlik("ek iş", module="MOD-0024"))
        result = self.st.run("check")
        self.assertEqual(result.returncode, 0, result.stdout)
        self.assertIn("MOD-0023 · başlatılır · iş türü ek", result.stdout)
        self.assertIn("başka koda atanmış: 1", result.stdout)
        self.assertFalse(self.st.synced.exists())
        self.assertFalse(self.st.state.exists())
        self.assertEqual(list(self.st.out.glob("launch-*.json")), [])

    def test_record_bytes_unchanged_by_keeper(self):
        self.st.lane("0023", atama(), kimlik("ek iş"))
        self.st.lane("0024", atama(module="MOD-0024", when="2026-12-11 09:00"),
                     kimlik("küçük düzeltme", module="MOD-0024", when="2026-12-11 09:01"))
        before = self.st.digest()
        for args in (("check",), ("run-once",), ("status",), ("run-once",)):
            self.st.run(*args)
        self.st.launches(expected=2)
        self.assertEqual(self.st.digest(), before)


class Rounds(Base):
    def test_one_start_per_round_oldest_assignment_first(self):
        self.st.settings["max_active"] = 5
        self.st.save()
        self.st.lane("0023", atama(when="2026-12-12 09:00"), kimlik("ek iş", when="2026-12-12 09:01"))
        self.st.lane("0024", atama(module="MOD-0024", when="2026-12-10 09:00"),
                     kimlik("küçük düzeltme", module="MOD-0024"))
        first = self.st.run("run-once")
        self.assertIn("MOD-0023 · başlatılmaz: bu turda en eski atama önce (MOD-0024)", first.stdout)
        self.assertEqual(self.st.starts(), ["MOD-0024"])
        second = self.st.run("run-once")
        self.assertIn("başlatıldı · MOD-0023", second.stdout)
        self.assertEqual(self.st.starts(), ["MOD-0024", "MOD-0023"])
        self.assertEqual(len(self.st.launches(expected=2)), 2)

    def test_watch_max_rounds_ends(self):
        result = self.st.run("watch", "--interval", "1", "--max-rounds", "2")
        self.assertEqual(result.returncode, 0, result.stdout)
        self.assertIn("izleme bitti · 2 tur · 0 başlatma · tur sınırı", result.stdout)
        self.assertEqual((self.st.state / "station.lock").read_text(encoding="utf-8"), "")

    def test_watch_max_starts_stops_starting_but_loop_goes_on(self):
        self.st.settings["max_active"] = 5
        self.st.save()
        self.st.lane("0023", atama(), kimlik("ek iş"))
        self.st.lane("0024", atama(module="MOD-0024", when="2026-12-11 09:00"),
                     kimlik("küçük düzeltme", module="MOD-0024", when="2026-12-11 09:01"))
        result = self.st.run("watch", "--interval", "1", "--max-rounds", "3", "--max-starts", "1")
        self.assertEqual(result.returncode, 0, result.stdout)
        self.assertIn("izleme bitti · 3 tur · 1 başlatma · tur sınırı", result.stdout)
        self.assertIn("MOD-0024 · başlatılmaz: bu izlemenin başlatma sınırı doldu", result.stdout)
        self.assertEqual(self.st.starts(), ["MOD-0023"])

    def test_stop_file_present_watch_and_run_once_start_nothing(self):
        self.st.lane("0023", atama(), kimlik("ek iş"))
        self.st.state.mkdir(parents=True)
        (self.st.state / "stop").write_text("", encoding="utf-8")
        result = self.st.run("watch", "--interval", "1", "--max-rounds", "3")
        self.assertEqual(result.returncode, 0, result.stdout)
        self.assertIn("izleme bitti · 0 tur · 0 başlatma · durdurma dosyası görüldü", result.stdout)
        once = self.st.run("run-once")
        self.assertEqual(once.returncode, 0, once.stdout)
        self.assertIn("durdurma dosyası var", once.stdout)
        self.assertFalse(self.st.synced.exists())
        self.assertEqual(self.st.starts(), [])

    def test_second_instance_exits_5_and_stop_file_ends_running_watch(self):
        first = subprocess.Popen(self.st.command("watch", "--interval", "1", "--max-minutes", "2"),
                                 stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, env=self.st.env())
        try:
            lock = self.st.state / "station.lock"
            self.assertTrue(wait_for(lambda: lock.exists() and lock.read_text(encoding="utf-8").strip() == str(first.pid)),
                            "izleme kilidi almadı")
            second = self.st.run("watch", "--interval", "1", "--max-rounds", "1")
            self.assertEqual(second.returncode, 5, second.stdout)
            self.assertIn(f"pid {first.pid}", second.stdout)
            once = self.st.run("run-once")
            self.assertEqual(once.returncode, 5, once.stdout)
            (self.st.state / "stop").write_text("", encoding="utf-8")
            out, _ = first.communicate(timeout=30)
            self.assertEqual(first.returncode, 0, out)
            self.assertIn("durdurma dosyası görüldü", out)
        finally:
            if first.poll() is None:      # only this test's own child, by its handle
                first.terminate()
                first.wait(timeout=30)
            if first.stdout:
                first.stdout.close()

    def test_lock_of_a_dead_pid_is_taken(self):
        ended = subprocess.Popen([sys.executable, "-c", "pass"])
        ended.wait(timeout=30)
        self.st.state.mkdir(parents=True)
        (self.st.state / "station.lock").write_text(f"{ended.pid}\n", encoding="utf-8")
        result = self.st.run("run-once")
        self.assertEqual(result.returncode, 0, result.stdout)


class Status(Base):
    def test_status_shows_silent_start_and_leaks_no_name_or_path(self):
        person = "Ay" + "şe Ör" + "nek"
        address = "ayse.ornek" + "@" + "firma-ornek.test"
        self.st.lane("0023", atama(rest=f"sahibin sözüyle; {person} {address}"), kimlik("ek iş"))
        self.st.lane("0024", atama(module="MOD-0024"), kimlik("küçük düzeltme", module="MOD-0024"),
                     f"takım: · durum · 2026-12-10 10:00 · sohbet açıldı, {person} yazıyor")
        ended = subprocess.Popen([sys.executable, "-c", "pass"])
        ended.wait(timeout=30)
        old = (datetime.now() - timedelta(hours=2)).strftime("%Y-%m-%d %H:%M:%S")
        fresh = datetime.now().strftime("%Y-%m-%d %H:%M:%S")
        self.st.state.mkdir(parents=True)
        (self.st.state / "started.tsv").write_text(
            f"MOD-0023\tek\t{old}\tbaşlatılıyor\nMOD-0023\tek\t{old}\t{ended.pid}\n"
            f"MOD-0024\tküçük\t{old}\t{os.getpid()}\n"
            f"MOD-0025\tek\t{fresh}\t{ended.pid}\nMOD-0026\tek\t{old}\tbaşlatılıyor\n"
            f"MOD-0027\tek\t{old}\tbaşlatılıyor\nMOD-0027\tek\t{old}\tbaşlatılamadı\n", encoding="utf-8")
        result = self.st.run("status", load=None)
        self.assertEqual(result.returncode, 0, result.stdout)
        lines = result.stdout.splitlines()
        first = [line for line in lines if "MOD-0023" in line]
        self.assertEqual(len(first), 1, first)
        self.assertIn("süreç: bitti", first[0])
        self.assertIn("takım girdisi: yok · başlatıldı ama kayda yazmadı: kişi baksın", first[0])
        second = next(line for line in lines if "MOD-0024" in line)
        self.assertIn("süreç: yaşıyor · takım girdisi: var", second)
        third = next(line for line in lines if "MOD-0025" in line)
        self.assertNotIn("kişi baksın", third)
        fourth = next(line for line in lines if "MOD-0026" in line)
        self.assertEqual(fourth, "MOD-0026 · başlatılıyor · sonucu bilinmiyor: kişi bakmalı")
        fifth = next(line for line in lines if "MOD-0027" in line)
        self.assertTrue(fifth.startswith("başlatılamadı · MOD-0027"), fifth)
        self.assertIn("kod · G-06", result.stdout)
        self.assertIn("durum klasörü · ~/state/ees-station", result.stdout)
        for leak in (person, address, "@"):
            self.assertNotIn(leak, result.stdout)
        self.assertClean(result.stdout)




class RecordTrust(Base):
    """Whoever can write to the record repository can put any file into the record folder: nothing is followed."""

    def test_lane_file_linked_outside_the_record_is_not_started_and_others_go_on(self):
        outside = self.st.base / "outside.md"
        outside.write_text(atama() + "\n" + kimlik("ek iş") + "\n", encoding="utf-8")
        os.symlink(str(outside), str(self.st.record / "lanes" / "mod-0023.md"))
        self.st.lane("0024", atama(module="MOD-0024"), kimlik("küçük iş", module="MOD-0024"))
        result = self.st.run("run-once")
        self.assertEqual(result.returncode, 0, result.stdout)
        self.assertIn("MOD-0023 · başlatılmaz: dosya sembolik bağ (ya da olağan dosya değil)", result.stdout)
        self.assertIn("başlatıldı · MOD-0024", result.stdout)
        self.assertEqual(self.st.starts(), ["MOD-0024"])

    def test_lane_that_is_a_pipe_is_not_read(self):
        os.mkfifo(str(self.st.record / "lanes" / "mod-0023.md"))
        result = self.st.run("check")
        self.assertEqual(result.returncode, 0, result.stdout)
        self.assertIn("MOD-0023 · başlatılmaz: dosya sembolik bağ (ya da olağan dosya değil)", result.stdout)

    def test_lanes_folder_that_is_a_link_gives_no_decision_exit_2(self):
        outside = self.st.base / "outside-lanes"
        outside.mkdir()
        (outside / "mod-0023.md").write_text(atama() + "\n" + kimlik("ek iş") + "\n", encoding="utf-8")
        real = self.st.record / "lanes"
        for path in real.iterdir():
            path.unlink()
        real.rmdir()
        os.symlink(str(outside), str(real))
        for command in ("check", "run-once"):
            result = self.st.run(command)
            self.assertEqual(result.returncode, 2, result.stdout)
            self.assertIn("kayıt klasöründe lanes sembolik bağ", result.stdout)
            self.assertClean(result.stdout)
        self.assertEqual(self.st.starts(), [])

    def test_status_does_not_follow_a_linked_lane(self):
        outside = self.st.base / "outside.md"
        outside.write_text("takım: · durum · 2026-12-10 10:00 · sahte\n", encoding="utf-8")
        os.symlink(str(outside), str(self.st.record / "lanes" / "mod-0023.md"))
        self.st.state.mkdir(parents=True)
        (self.st.state / "started.tsv").write_text("MOD-0023\tek\t2026-12-10 09:10:00\t999999\n", encoding="utf-8")
        result = self.st.run("status", load=None)
        self.assertIn("takım girdisi: okunamadı", result.stdout)


class SyncLog(Base):
    def test_sync_log_keeps_every_round_with_a_header(self):
        self.st.lane("0023", atama(code="G-07"), kimlik("ek iş"))
        for _ in range(2):
            self.assertEqual(self.st.run("run-once").returncode, 0)
        log = (self.st.state / "sync.log").read_text(encoding="utf-8")
        headers = [line for line in log.splitlines() if line.startswith("== ")]
        self.assertEqual(len(headers), 2, log)
        self.assertRegex(headers[0], r"^== [0-9]{4}-[0-9]{2}-[0-9]{2} [0-9]{2}:[0-9]{2}:[0-9]{2} · çıkış 0$")
        self.assertEqual(log.count("SYNC-CIKTISI-7f3a"), 2)

    def test_sync_log_over_one_megabyte_moves_to_dot_one(self):
        self.st.state.mkdir(parents=True)
        old = b"x" * (1024 * 1024 + 10)
        (self.st.state / "sync.log").write_bytes(old)
        (self.st.state / "sync.log.1").write_bytes(b"older")
        self.assertEqual(self.st.run("run-once").returncode, 0)
        self.assertEqual((self.st.state / "sync.log.1").read_bytes(), old)
        fresh = (self.st.state / "sync.log").read_text(encoding="utf-8")
        self.assertTrue(fresh.startswith("== "), fresh[:40])
        self.assertLess(len(fresh), 1000)

    def test_warning_lines_are_counted_not_copied_and_status_shows_them(self):
        self.st.sync_exit(0, "UYARI · gizli-gibi-metin-1", "RET · gizli-gibi-metin-2", "  UYARI içeride değil",
                          "bilgi · olağan")
        self.st.lane("0023", atama(), kimlik("ek iş"))
        result = self.st.run("run-once")
        self.assertEqual(result.returncode, 0, result.stdout)
        self.assertIn("eşitleme uyarı verdi (2 satır): sync.log", result.stdout)
        self.assertNotIn("gizli-gibi-metin", result.stdout)
        self.assertIn("gizli-gibi-metin-1", (self.st.state / "sync.log").read_text(encoding="utf-8"))
        status = self.st.run("status", load=None)
        self.assertRegex(status.stdout, r"son eşitleme · [0-9-]+ [0-9:]+ · çıkış 0 · uyarı 2")

    def test_warning_note_also_when_the_sync_fails(self):
        self.st.sync_exit(4, "RET · tarama bulgusu")
        result = self.st.run("run-once")
        self.assertEqual(result.returncode, 3, result.stdout)
        self.assertIn("eşitleme uyarı verdi (1 satır): sync.log", result.stdout)
        status = self.st.run("status", load=None)
        self.assertIn("çıkış 4 · uyarı 1", status.stdout)


class WarningsAnyCase(Base):
    def test_lower_case_warning_of_the_sync_tool_is_counted(self):
        self.st.sync_exit(0, "uyarı · uzaktan 2 satır silindi/değişti (kayıt yalnız sona ekler; engellenmedi)")
        result = self.st.run("run-once")
        self.assertIn("eşitleme uyarı verdi (1 satır): sync.log", result.stdout)
        self.assertNotIn("uzaktan 2 satır", result.stdout)
        self.assertIn("çıkış 0 · uyarı 1", self.st.run("status", load=None).stdout)

    def test_each_case_form_counts_and_lookalikes_do_not(self):
        counted = ["uyarı · a", "Uyarı · b", "UYARI · c", "ret · d", "Ret: e", "RET", "uyarı"]
        not_counted = ["retry · f", "uyarılar · g", "  uyarı · girintili", "bilgi · uyarı yok", "returned"]
        self.st.sync_exit(0, *(counted + not_counted))
        result = self.st.run("run-once")
        self.assertIn(f"eşitleme uyarı verdi ({len(counted)} satır): sync.log", result.stdout)

    @unittest.skipUnless(RECORD_SYNC.exists(), "scripts/ees/record_sync.py bu ağaçta yok (başka işçinin işi): "
                                               "gerçek araçla uyarı sayımı birleştirme kopyasında koşar")
    def test_real_sync_tool_warning_after_a_remote_line_removal_is_counted(self):
        env = self.st.env()
        tool = [sys.executable, "-B", str(RECORD_SYNC)]

        def run(*args):
            done = subprocess.run(tool + list(args), stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True,
                                  env=env, timeout=120)
            return done

        remote = self.st.base / "remote.git"
        subprocess.run(["git", "init", "-q", "--bare", str(remote)], check=True, env=env, timeout=60)
        owner = self.st.base / "owner"
        (owner / "lanes").mkdir(parents=True)
        (owner / "ct.md").write_text("kule: · a · 2026-12-01 09:00 · bir\nkule: · a · 2026-12-01 09:01 · iki\n",
                                     encoding="utf-8")
        (owner / "lanes" / "plan.md").write_text("plan: · durum · 2026-12-01 09:10 · plan\n", encoding="utf-8")
        sent = run("init", "--remote", str(remote), "--record", str(owner), "--station", "G-01")
        self.assertEqual(sent.returncode, 0, sent.stdout)
        here = self.st.base / "station-record"
        cloned = run("clone", "--remote", str(remote), "--record", str(here))
        self.assertEqual(cloned.returncode, 0, cloned.stdout)
        (owner / "ct.md").write_text("kule: · a · 2026-12-01 09:00 · bir\n", encoding="utf-8")    # a line removed
        pushed = run("sync", "--record", str(owner), "--station", "G-01")
        self.assertEqual(pushed.returncode, 0, pushed.stdout)
        self.st.record = here
        self.st.settings["sync"] = tool + ["sync", "--record", str(here), "--station", CODE]
        self.st.save()
        result = self.st.run("run-once")
        self.assertIn("eşitleme uyarı verdi (", result.stdout)
        status = self.st.run("status", load=None).stdout
        self.assertRegex(status, r"uyarı [1-9][0-9]*")
        self.assertIn("uzaktan", (self.st.state / "sync.log").read_text(encoding="utf-8"))


class UnknownOutcome(Base):
    def test_start_with_unknown_outcome_counts_as_active_until_retry(self):
        self.st.lane("0023", atama(), kimlik("ek iş"))
        self.st.state.mkdir(parents=True)
        (self.st.state / "started.tsv").write_text("MOD-0099\tek\t2026-12-10 08:00:00\tbaşlatılıyor\n",
                                                   encoding="utf-8")
        blocked = self.st.run("run-once")
        self.assertIn("MOD-0023 · başlatılmaz: etkin oturum sınırı dolu (1/1)", blocked.stdout)
        self.assertEqual(list(self.st.out.glob("launch-*.json")), [])
        status = self.st.run("status", load=None).stdout
        self.assertIn("MOD-0099 · başlatılıyor · sonucu bilinmiyor: kişi bakmalı", status.splitlines())
        settled = self.st.run("run-once", "--retry", "MOD-0099")       # the person's word settles it
        self.assertEqual(settled.returncode, 0, settled.stdout)
        self.assertIn("başlatıldı · MOD-0023", settled.stdout)
        self.assertEqual(self.st.rows()[0], ["MOD-0099", "ek", "2026-12-10 08:00:00", "başlatılıyor"])

    def test_pid_that_cannot_be_written_after_start_exits_2_and_blocks_further_starts(self):
        self.st.lane("0023", atama(), kimlik("ek iş"))
        self.st.lane("0024", atama(module="MOD-0024", when="2026-12-11 09:00"),
                     kimlik("ek iş", module="MOD-0024", when="2026-12-11 09:01"))
        real = station.append_row

        def no_pid_row(state_dir, fields):
            if fields[3] in (station.STARTING, station.FAILED, "-"):
                return real(state_dir, fields)
            raise OSError(28, "yer yok", str(state_dir / "started.tsv"))

        out = io.StringIO()
        with unittest.mock.patch.object(station, "append_row", side_effect=no_pid_row):
            code = station.main(["run-once", "--config", str(self.st.config), "--record", str(self.st.record),
                                 "--load", "1"], out)
        self.assertEqual(code, 2, out.getvalue())
        self.assertRegex(out.getvalue(), r"MOD-0023 başlatıldı \(pid [0-9]+\) ama pid durum dosyasına yazılamadı: "
                                         r"kişi baksın")
        self.assertEqual(len(self.st.launches()), 1)
        self.assertEqual([row[3] for row in self.st.rows()], ["başlatılıyor"])
        after = self.st.run("run-once")
        self.assertIn("MOD-0024 · başlatılmaz: etkin oturum sınırı dolu (1/1)", after.stdout)
        self.assertEqual(len(self.st.launches()), 1)


RUN_WITH_SHORT_TIMEOUT = (
    "import importlib.util, sys\n"
    "spec = importlib.util.spec_from_file_location('ees_station_run', sys.argv[1])\n"
    "module = importlib.util.module_from_spec(spec)\n"
    "spec.loader.exec_module(module)\n"
    "module.SYNC_TIMEOUT = 1\n"
    "sys.exit(module.main(sys.argv[2:]))\n")


class SyncTimeout(Base):
    def test_sync_over_the_time_limit_is_stopped_and_nothing_starts(self):
        pid_file = self.st.base / "sync.pid"
        self.st.settings["sync"] = [sys.executable, "-c",
                                    "import os, pathlib, sys, time; pathlib.Path(sys.argv[1]).write_text(str(os.getpid()));"
                                    " time.sleep(12)", str(pid_file)]
        self.st.save()
        self.st.lane("0023", atama(), kimlik("ek iş"))
        bystander = subprocess.Popen([sys.executable, "-c", "import time; time.sleep(60)"])
        try:
            started = time.monotonic()
            result = subprocess.run([sys.executable, "-B", "-c", RUN_WITH_SHORT_TIMEOUT, str(TOOL), "run-once",
                                     "--config", str(self.st.config), "--record", str(self.st.record), "--load", "1"],
                                    stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, env=self.st.env(),
                                    timeout=10)                       # never waits for the 12-second sync
            self.assertLess(time.monotonic() - started, 10)
            self.assertEqual(result.returncode, 3, result.stdout)
            self.assertIn("eşitleme başarısız (eşitleme zaman aşımına uğradı): bu turda başlatılmadı", result.stdout)
            self.assertEqual(self.st.starts(), [])
            sync_pid = int(pid_file.read_text(encoding="utf-8"))
            self.assertFalse(station.alive(str(sync_pid)), "eşitleme süreci durdurulmadı")
            self.assertIsNone(bystander.poll(), "başka süreç durduruldu")
        finally:
            bystander.terminate()                 # only this test's own child, by its handle
            bystander.wait(timeout=30)


class DefaultSyncScans(Base):
    def settings(self, **extra):
        data = {key: value for key, value in self.st.settings.items() if key != "sync"}
        data.update(extra)
        return station.Settings(data)

    def test_default_sync_command_always_carries_scan_with_absolute_scanner(self):
        command = station.sync_command(self.settings(), self.st.record)
        self.assertEqual(command[:3], [sys.executable, "-B", str(TOOL.parent.resolve() / "record_sync.py")])
        self.assertEqual(command[3:8], ["sync", "--record", str(self.st.record), "--station", CODE])
        self.assertEqual(command[8], "--scan")
        scan = shlex.split(command[9])
        self.assertEqual(scan[:2], [sys.executable, "-B"])
        self.assertTrue(Path(scan[2]).is_absolute())
        self.assertEqual(Path(scan[2]), (REPO_ROOT / "scripts" / "scan_added_lines.py").resolve())
        self.assertEqual(scan[3:], ["--base", "refs/remotes/origin/records", "--head", "HEAD"])
        own = station.sync_command(self.settings(scan="benim-tarayicim --sıkı"), self.st.record)
        self.assertEqual(own[-2:], ["--scan", "benim-tarayicim --sıkı"])

    def test_explicit_sync_list_is_used_as_given(self):
        self.assertEqual(station.sync_command(self.settings(sync=["x", "y"]), self.st.record), ["x", "y"])

    def test_no_scanner_and_no_scan_setting_runs_no_sync_and_exits_2(self):
        self.st.settings.pop("sync")
        self.st.save()
        self.st.lane("0023", atama(), kimlik("ek iş"))
        out = io.StringIO()
        with unittest.mock.patch.object(station, "scanner_path", return_value=self.st.base / "yok.py"), \
                unittest.mock.patch.object(station.subprocess, "run", side_effect=AssertionError("eşitleme koştu")):
            code = station.main(["run-once", "--config", str(self.st.config), "--record", str(self.st.record),
                                 "--load", "1"], out)
        self.assertEqual(code, 2, out.getvalue())
        self.assertIn("tarama aracı yok: taranmadan gönderilmez", out.getvalue())
        self.assertEqual(self.st.starts(), [])
        self.assertEqual(list(self.st.out.glob("launch-*.json")), [])

    def test_bad_scan_setting_exit_2(self):
        self.st.settings["scan"] = ["liste", "değil"]
        self.st.save()
        self.assertEqual(self.st.run("check").returncode, 2)


class RecordSetting(Base):
    def run_without_record_option(self, *extra):
        cmd = [sys.executable, "-B", str(TOOL), "check", "--config", str(self.st.config), "--load", "1", *extra]
        return subprocess.run(cmd, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, env=self.st.env(),
                              timeout=60)

    def test_record_setting_is_used_and_paths_file_is_not_read(self):
        self.st.lane("0023", atama(), kimlik("ek iş"))
        other = self.st.base / "other-record"
        (other / "lanes").mkdir(parents=True)
        (other / "lanes" / "mod-0077.md").write_text(atama(module="MOD-0077") + "\n"
                                                     + kimlik("ek iş", module="MOD-0077") + "\n", encoding="utf-8")
        paths = self.st.base / "paths"
        paths.write_text(f"{other}\n", encoding="utf-8")
        self.st.settings["record"] = str(self.st.record)
        self.st.save()
        for extra in ((), ("--paths", str(paths)), ("--paths", str(self.st.base / "olmayan-paths"))):
            result = self.run_without_record_option(*extra)
            self.assertEqual(result.returncode, 0, (extra, result.stdout))
            self.assertIn("MOD-0023 · başlatılır", result.stdout)
            self.assertNotIn("MOD-0077", result.stdout)
        option = self.run_without_record_option("--record", str(other))      # the command line is above all
        self.assertIn("MOD-0077 · başlatılır", option.stdout)

    def test_relative_or_tilde_record_setting_is_refused(self):
        for value in ("record", "./record", "~/.config/ees/records", ""):
            self.st.settings["record"] = value
            self.st.save()
            result = self.st.run("check")
            self.assertEqual(result.returncode, 2, (value, result.stdout))
            self.assertIn("AYAR · record", result.stdout)


class StopFile(Base):
    def test_dangling_link_as_stop_file_stops_watch_and_run_once(self):
        self.st.lane("0023", atama(), kimlik("ek iş"))
        self.st.state.mkdir(parents=True)
        os.symlink(str(self.st.base / "hicbir-yer"), str(self.st.state / "stop"))
        watch = self.st.run("watch", "--interval", "1", "--max-rounds", "2")
        self.assertIn("durdurma dosyası görüldü", watch.stdout)
        once = self.st.run("run-once")
        self.assertIn("durdurma dosyası var", once.stdout)
        check = self.st.run("check")
        self.assertIn("MOD-0023 · başlatılmaz: durdurma dosyası var", check.stdout)
        self.assertEqual(self.st.starts(), [])
        self.assertFalse(self.st.synced.exists())


LEFTOVER = ("Kurulum hiçbir şeyi silmez; yarım kalmış bir kurulumdan kalan klasörü başka bir ada siz taşıyın, "
            "sonra yeniden çalıştırın.")
CLONE_FAILED = ("Erişim sorunuysa düzelince aynı komutu yeniden çalıştırın; adres değiştiyse ya da klasör doluysa "
                "kalan klasörü başka bir ada siz taşıyın.")
TRUST = ("Kayıt deposuna yazabilen herkes bu istasyonda iş başlattırabilir: depoya yazma iznini yalnız sahibin ve "
         "istasyonun hesabına verin.")


class Setup(unittest.TestCase):
    """scripts/ees/station_setup.sh, always with a temporary --home; the clone comes from a local bare repository."""

    def setUp(self):
        self.tmp = tempfile.TemporaryDirectory(prefix="ees-setup-")
        self.addCleanup(self.tmp.cleanup)
        self.base = Path(self.tmp.name)
        self.home = self.base / "home"
        self.home.mkdir()
        self.ees = self.home / ".config" / "ees"
        # a narrow PATH: python3 of this test and the system folders; no claude can be found by accident
        tools = self.base / "tools"
        tools.mkdir()
        os.symlink(sys.executable, str(tools / "python3"))
        self.path = os.pathsep.join([str(tools), "/usr/bin", "/bin", "/usr/sbin", "/sbin"])
        if shutil.which("claude", path=self.path):
            self.skipTest("bu bilgisayarın sistem klasörlerinde claude var: dar PATH kurulamadı")
        self.env = dict(os.environ, HOME=str(self.home), PATH=self.path, PYTHONDONTWRITEBYTECODE="1",
                        GIT_CONFIG_NOSYSTEM="1", GIT_TERMINAL_PROMPT="0")
        self.script = SETUP
        self.screen = "/usr/bin/screen" if os.access("/usr/bin/screen", os.X_OK) else shutil.which("screen",
                                                                                                    path=self.path)

    def setup(self, code, remote, *extra, home_option=True):
        home = ["--home", str(self.home)] if home_option else []      # without it the script uses HOME (temporary)
        return subprocess.run(["bash", str(self.script), code, str(remote), *home, *extra],
                              stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, env=self.env, timeout=120)

    def fake_claude(self, path=None, mode=0o755):
        path = Path(path or self.base / "fake-bin" / "claude")
        path.parent.mkdir(parents=True, exist_ok=True)
        path.write_text("#!/bin/sh\nexit 0\n", encoding="utf-8")      # never run: the setup only checks it
        path.chmod(mode)
        return path

    def stub_clone_layout(self):
        """A copy of the setup script in a temporary repository layout whose record_sync.py behaves as the tool's
        clone does on the points the setup relies on: a folder with anything but `.git` is refused; the repository is
        made first and only then the records branch fetched, so a failed clone leaves only `.git`; nothing deleted."""
        layout = self.base / "layout"
        (layout / "scripts" / "ees").mkdir(parents=True)
        shutil.copy2(str(SETUP), str(layout / "scripts" / "ees" / "station_setup.sh"))
        (layout / "scripts" / "ees" / "record_sync.py").write_text(
            "import os, subprocess, sys\n"
            "args = sys.argv[1:]\n"
            "assert args[0] == 'clone'\n"
            "remote, record = args[args.index('--remote') + 1], args[args.index('--record') + 1]\n"
            "os.makedirs(record, exist_ok=True)\n"
            "if set(os.listdir(record)) - {'.git'}:\n"
            "    sys.exit(2)\n"
            "git = lambda *a: subprocess.run(['git', '-C', record, *a]).returncode\n"
            "if git('init', '-q') or git('fetch', '-q', remote, 'refs/heads/records:refs/remotes/origin/records'):\n"
            "    sys.exit(3)\n"
            "sys.exit(git('checkout', '-q', '-B', 'records', 'refs/remotes/origin/records'))\n",
            encoding="utf-8")
        self.script = layout / "scripts" / "ees" / "station_setup.sh"
        return layout

    def snapshot(self):
        return {str(path.relative_to(self.home)): (path.is_dir(), stat.S_IMODE(os.lstat(str(path)).st_mode),
                                                   path.read_bytes() if path.is_file() else None)
                for path in sorted(self.home.rglob("*"))}

    def mode(self, path):
        return stat.S_IMODE(os.lstat(str(path)).st_mode)

    def empty_remote(self, name="remote.git"):
        remote = self.base / name
        subprocess.run(["git", "init", "-q", "--bare", str(remote)], check=True, env=self.env, timeout=60)
        return remote

    def remote_with_records_branch(self, remote=None):
        """A records branch pushed by hand: for the stub layout only (the real tool refuses this tree)."""
        remote = remote or self.empty_remote()
        work = self.base / "work"
        subprocess.run(["git", "init", "-q", str(work)], check=True, env=self.env, timeout=60)
        (work / "ct.md").write_text("kule: · sohbet açılışı · 2026-12-01 09:00 · deneme\n", encoding="utf-8")
        who = ["-c", "user.name=EES deneme", "-c", "user.email=" + "deneme" + "@" + "ornek.invalid"]
        for args in (["add", "--", "ct.md"], who + ["commit", "-q", "-m", "kayıt"],
                     ["push", "-q", str(remote), "HEAD:refs/heads/records"]):
            subprocess.run(["git", "-C", str(work)] + args, check=True, env=self.env, timeout=60)
        return remote

    def remote_by_record_sync_init(self, remote=None):
        """The owner's first computer, the tool's own way: a record folder (ct.md, lanes/plan.md) sent with
        `record_sync.py init` to a bare repository, so the remote follows the tool's tree rules."""
        remote = remote or self.empty_remote("owner-remote.git")
        owner = self.base / "owner-record"
        (owner / "lanes").mkdir(parents=True)
        (owner / "ct.md").write_text("kule: · sohbet açılışı · 2026-12-01 09:00 · deneme\n", encoding="utf-8")
        (owner / "lanes" / "plan.md").write_text("plan: · durum · 2026-12-01 09:10 · plan açıldı\n", encoding="utf-8")
        sent = subprocess.run([sys.executable, "-B", str(RECORD_SYNC), "init", "--remote", str(remote),
                               "--record", str(owner), "--station", "G-01"], stdout=subprocess.PIPE,
                              stderr=subprocess.STDOUT, text=True, env=self.env, timeout=120)
        self.assertEqual(sent.returncode, 0, sent.stdout)
        return remote

    def test_bad_code_is_refused_and_nothing_is_made(self):
        for code in ("g-06", "G-06x", "G6", "ABCD-01", "G-06\n"):
            result = self.setup(code, self.base / "remote.git")
            self.assertNotEqual(result.returncode, 0, (code, result.stdout))
            self.assertIn("DUR · istasyon kodu biçimi", result.stdout)
            self.assertEqual(self.snapshot(), {}, code)

    def test_existing_paths_station_json_or_records_stops_and_changes_nothing(self):
        for name, make, leftover_line in (
                ("paths", lambda p: p.write_text("~/kayit\n", encoding="utf-8"), False),
                ("station.json", lambda p: p.write_text("{}\n", encoding="utf-8"), False),
                ("records", lambda p: p.mkdir(), True),                       # empty: no .git, not a leftover clone
                ("records", lambda p: os.symlink(str(self.base / "hicbir-yer"), str(p)), True)):
            self.ees.mkdir(parents=True, exist_ok=True)
            for leftover in list(self.ees.iterdir()):
                (leftover.unlink() if leftover.is_symlink() or leftover.is_file() else leftover.rmdir())
            make(self.ees / name)
            before = self.snapshot()
            result = self.setup("G-06", self.base / "remote.git")
            self.assertNotEqual(result.returncode, 0, (name, result.stdout))
            self.assertIn(f"bu bilgisayarda düzen kurulu görünüyor (<--home>/.config/ees/{name} var)", result.stdout)
            self.assertEqual(LEFTOVER in result.stdout, leftover_line, (name, result.stdout))
            self.assertEqual(self.snapshot(), before, name)

    def leftover_clone(self, extra=None, git_link=False, records_link=False, settings=False):
        """<home>/.config/ees/records as a first clone that did not finish may leave it, with one thing changed."""
        self.ees.mkdir(parents=True)
        target = self.base / "elsewhere-records" if records_link else self.ees / "records"
        target.mkdir(parents=True)
        if git_link:
            (self.base / "elsewhere-git").mkdir()
            os.symlink(str(self.base / "elsewhere-git"), str(target / ".git"))
        else:
            (target / ".git").mkdir()
        if extra:
            (target / extra).write_text("x\n", encoding="utf-8")
        if records_link:
            os.symlink(str(target), str(self.ees / "records"))
        if settings:
            (self.ees / "station.json").write_text("{}\n", encoding="utf-8")

    def assert_stops_untouched(self, expected):
        before = self.snapshot()
        result = self.setup("G-06", self.base / "remote.git")
        self.assertNotEqual(result.returncode, 0, result.stdout)
        self.assertIn(expected, result.stdout)
        self.assertNotIn("yeniden deneniyor", result.stdout)
        self.assertEqual(self.snapshot(), before)

    def test_leftover_with_another_entry_beside_git_stops(self):
        self.leftover_clone(extra="ct.md")
        self.assert_stops_untouched(LEFTOVER)

    def test_leftover_whose_git_is_a_link_stops(self):
        self.leftover_clone(git_link=True)
        self.assert_stops_untouched(LEFTOVER)

    def test_records_that_is_a_link_to_a_git_only_folder_stops(self):
        self.leftover_clone(records_link=True)
        self.assert_stops_untouched(LEFTOVER)

    def test_git_only_records_with_station_json_present_stops(self):
        self.leftover_clone(settings=True)
        self.assert_stops_untouched("(<--home>/.config/ees/station.json var)")

    def test_failed_clone_writes_no_paths_and_deletes_nothing(self):
        # runs in every tree: here the clone fails because the remote is missing (or record_sync.py is not there yet)
        result = self.setup("G-06", self.base / "olmayan-uzak.git")
        self.assertNotEqual(result.returncode, 0, result.stdout)
        self.assertIn("kayıt deposu kopyalanamadı", result.stdout)
        self.assertIn(CLONE_FAILED, result.stdout)
        self.assertNotIn(LEFTOVER, result.stdout)
        self.assertFalse(os.path.lexists(str(self.ees / "paths")))
        self.assertFalse(os.path.lexists(str(self.ees / "station.json")))
        self.assertEqual(self.mode(self.ees), 0o700)
        self.assertEqual(self.mode(self.ees / "private"), 0o700)

    def assert_first_clone_fails_then_same_command_succeeds(self, fix_remote):
        remote = self.empty_remote("late-remote.git")            # no records branch yet
        first = self.setup("G-06", remote)
        self.assertNotEqual(first.returncode, 0, first.stdout)
        self.assertIn(CLONE_FAILED, first.stdout)
        self.assertFalse(os.path.lexists(str(self.ees / "paths")))
        self.assertFalse(os.path.lexists(str(self.ees / "station.json")))
        self.assertEqual({path.name for path in (self.ees / "records").iterdir()}, {".git"})
        fix_remote(remote)                                        # the owner sends the record
        second = self.setup("G-06", remote)
        self.assertEqual(second.returncode, 0, second.stdout)
        self.assertIn("3/7 · yarım kalmış kopya bulundu (yalnız .git): yeniden deneniyor", second.stdout)
        self.assertTrue((self.ees / "paths").is_file())
        self.assertTrue((self.ees / "station.json").is_file())
        self.assertTrue((self.ees / "records" / "ct.md").is_file())

    def test_stub_clone_leftover_is_retried_by_the_same_command(self):
        self.stub_clone_layout()
        self.assert_first_clone_fails_then_same_command_succeeds(self.remote_with_records_branch)

    @unittest.skipUnless(RECORD_SYNC.exists(), "scripts/ees/record_sync.py bu ağaçta yok (başka işçinin işi): "
                                               "gerçek kopyalama adımı birleştirme kopyasında koşar")
    def test_real_clone_leftover_is_retried_by_the_same_command(self):
        self.assert_first_clone_fails_then_same_command_succeeds(self.remote_by_record_sync_init)

    def test_existing_folder_keeps_its_mode(self):
        self.ees.mkdir(parents=True)
        self.ees.chmod(0o755)
        self.setup("G-06", self.base / "olmayan-uzak.git")
        self.assertEqual(self.mode(self.ees), 0o755)
        self.assertEqual(self.mode(self.ees / "private"), 0o700)

    def discovery_line(self, result):
        return next(line for line in result.stdout.splitlines() if line.startswith("2/7 · araçlar:"))

    def test_bad_claude_option_stops_before_anything_is_written(self):
        not_executable = self.fake_claude(self.base / "plain" / "claude", mode=0o644)
        folder = self.base / "a-folder"
        folder.mkdir()
        for value in ("claude", "bin/claude", str(self.base / "olmayan" / "claude"), str(not_executable), str(folder)):
            result = self.setup("G-06", self.base / "remote.git", "--claude", value)
            self.assertNotEqual(result.returncode, 0, (value, result.stdout))
            self.assertIn("Claude komut satırı aracı bulunamadı: --claude mutlak ve çalıştırılabilir bir dosya olmalı",
                          result.stdout)
            self.assertEqual(self.snapshot(), {}, value)

    def test_tools_found_in_order_claude_option_path_then_home_local_bin(self):
        given = self.fake_claude()
        line = self.discovery_line(self.setup("G-06", self.base / "remote.git", "--claude", str(given)))
        self.assertEqual(line, f"2/7 · araçlar: claude {given} · screen {self.screen}")
        line = self.discovery_line(self.setup("G-06", self.base / "remote.git"))
        self.assertEqual(line, f"2/7 · araçlar: claude bulunamadı · screen {self.screen}")
        local = self.fake_claude(self.home / ".local" / "bin" / "claude")
        line = self.discovery_line(self.setup("G-06", self.base / "remote.git"))
        self.assertEqual(line, f"2/7 · araçlar: claude {local} · screen {self.screen}")

    def check_with(self, settings_path):
        return subprocess.run([sys.executable, "-B", str(TOOL), "check", "--config", str(settings_path), "--load", "1"],
                              stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, env=self.env, timeout=60)

    def assert_set_up(self, result, repo):
        self.assertEqual(result.returncode, 0, result.stdout)
        self.assertEqual((self.ees / "paths").read_text(encoding="utf-8"),
                         "~/.config/ees/records\n~/.config/ees/private\n~/EES-exchange\n")
        self.assertEqual(self.mode(self.ees), 0o700)
        self.assertEqual(self.mode(self.ees / "private"), 0o700)
        self.assertEqual(self.mode(self.ees / "station.json"), 0o600)
        self.assertTrue((self.home / "EES-exchange").is_dir())
        self.assertTrue((self.ees / "records").is_dir())
        settings = json.loads((self.ees / "station.json").read_text(encoding="utf-8"))
        base = {"code": "G-06", "repo": str(Path(repo).resolve()),
                "state_dir": str(self.home / ".local" / "state" / "ees-station"), "record": str(self.ees / "records")}
        self.assertEqual({key: settings[key] for key in base if key in settings}, base)
        return settings, result.stdout.strip().splitlines()

    def closing_lines(self, claude_shown, config_shown, home_shown):
        awake = "caffeinate -i " if shutil.which("caffeinate", path=self.path) else ""
        return [
            f"Bir kez yapın: kod deposu klasöründe {claude_shown} --remote-control kurulum-denemesi komutunu "
            "çalıştırın; klasöre güven ve uzaktan kumanda sorularına evet deyin, /exit ile çıkın (bu yapılmadan "
            "bekçinin açtığı oturum görünmeden takılır).",
            f"Bekçiyi başlatmak için kod deposu klasöründe: {awake}python3 -B scripts/ees/station.py watch "
            f"--config {config_shown}",
            f"Durdurmak için: {home_shown}/.local/state/ees-station/stop dosyasını oluşturun (bekçi sonraki bakışta "
            "çıkar).",
            "Oturumlar elle izin kipinde açılır: sorular ve izin istekleri size (telefonunuzdaki ya da öbür "
            "bilgisayarınızdaki Claude) gelir; siz cevaplamadan iş ilerlemez.",
            TRUST]

    def assert_start_written(self, result, repo, claude):
        settings, lines = self.assert_set_up(result, repo)
        self.assertEqual(settings["start"], [self.screen, "-D", "-m", "-S", "{name}", str(claude), "-n", "{name}",
                                             "--remote-control", "{name}", "--permission-mode", "default", "{prompt}"])
        self.assertEqual(len(settings["start"]), 13)
        config = str(self.ees / "station.json")      # a temporary path with no character printf %q would escape
        self.assertEqual(lines[-6:], self.closing_lines(str(claude), config, "<--home>") + [
            "Başlatma komutu ayarlandı: bekçi, bu istasyonun koduna atanmış işi görünce bir oturum açar."])
        check = self.check_with(self.ees / "station.json")
        self.assertEqual(check.returncode, 0, check.stdout)
        self.assertNotIn("start yok", check.stdout)

    def test_stub_clone_claude_option_writes_the_thirteen_part_start(self):
        layout = self.stub_clone_layout()
        claude = self.fake_claude()
        self.assert_start_written(self.setup("G-06", self.remote_with_records_branch(), "--claude", str(claude)),
                                  layout, claude)

    def test_stub_clone_claude_in_home_local_bin_is_written(self):
        layout = self.stub_clone_layout()
        local = self.fake_claude(self.home / ".local" / "bin" / "claude")
        self.assert_start_written(self.setup("G-06", self.remote_with_records_branch()), layout, local)

    def test_stub_clone_without_claude_writes_no_start_and_says_what_is_missing(self):
        layout = self.stub_clone_layout()
        settings, lines = self.assert_set_up(self.setup("G-06", self.remote_with_records_branch()), layout)
        self.assertNotIn("start", settings)
        # even without the tool the one-time trust step and the manual permission mode are said (claude by name)
        self.assertEqual(lines[-6:], self.closing_lines("claude", str(self.ees / "station.json"), "<--home>") + [
            "Claude komut satırı aracı (claude) bulunamadı: bekçi hiçbir şey başlatmaz"])
        check = self.check_with(self.ees / "station.json")
        self.assertEqual(check.returncode, 2, check.stdout)
        self.assertIn("start yok", check.stdout)

    def test_config_or_ees_folder_as_a_link_stops_and_nothing_changes(self):
        target = self.base / "link-target"
        target.mkdir()
        (target / "icerik.txt").write_text("x\n", encoding="utf-8")
        for link, made in ((self.home / ".config", None), (self.ees, self.home / ".config")):
            for path in list(self.home.iterdir()):
                (path.unlink() if path.is_symlink() else shutil.rmtree(str(path)))
            if made:
                made.mkdir()
            os.symlink(str(target), str(link))
            before, target_before = self.snapshot(), sorted(os.listdir(str(target)))
            result = self.setup("G-06", self.base / "remote.git")
            self.assertNotEqual(result.returncode, 0, result.stdout)
            self.assertIn("sembolik bağ: hiçbir şey yazılmadı", result.stdout)
            self.assertEqual(self.snapshot(), before, str(link))
            self.assertEqual(sorted(os.listdir(str(target))), target_before)

    def test_exchange_folder_is_made_700(self):
        self.setup("G-06", self.base / "olmayan-uzak.git")
        self.assertEqual(self.mode(self.home / "EES-exchange"), 0o700)

    def test_without_home_option_output_writes_the_home_folder_as_tilde(self):
        self.stub_clone_layout()
        local = self.fake_claude(self.home / ".local" / "bin" / "claude")
        result = self.setup("G-06", self.remote_with_records_branch(), home_option=False)
        self.assertEqual(result.returncode, 0, result.stdout)
        for full in (str(self.home), str(self.home.resolve())):
            self.assertNotIn(full, result.stdout)
        lines = result.stdout.strip().splitlines()
        self.assertIn(f"2/7 · araçlar: claude ~/.local/bin/claude · screen {self.screen}", lines)
        self.assertEqual(lines[-6:], self.closing_lines("~/.local/bin/claude", "~/.config/ees/station.json", "~") + [
            "Başlatma komutu ayarlandı: bekçi, bu istasyonun koduna atanmış işi görünce bir oturum açar."])
        settings = json.loads((self.ees / "station.json").read_text(encoding="utf-8"))
        self.assertEqual(settings["start"][5], str(local))                 # what is written stays absolute
        self.assertEqual(settings["record"], str(self.ees / "records"))

    @unittest.skipUnless(RECORD_SYNC.exists(), "scripts/ees/record_sync.py bu ağaçta yok (başka işçinin işi): "
                                               "gerçek kopyalama adımı birleştirme kopyasında koşar")
    def test_happy_path_with_real_record_sync_writes_the_start(self):
        claude = self.fake_claude()
        self.assert_start_written(self.setup("G-06", self.remote_by_record_sync_init(), "--claude", str(claude)),
                                  REPO_ROOT, claude)


if __name__ == "__main__":
    unittest.main()
