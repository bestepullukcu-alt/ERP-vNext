"""Tests of the EES work station keeper (scripts/ees/station.py).

Every test builds its own fictional station in a temporary folder: settings, record, repository folder, state folder
and a home folder of its own (HOME points there). No real `claude` runs: the start command is a small Python script
that writes its argv and working folder to a file. The sync is a `python -c` stand-in, never record_sync.py. No
network. Names and addresses that could look personal are assembled at run time so this file carries none.
"""
import hashlib
import importlib.util
import io
import json
import os
import subprocess
import sys
import tempfile
import time
import unittest
import unittest.mock
from datetime import datetime, timedelta
from pathlib import Path

TOOL = Path(__file__).resolve().parents[1] / "ees" / "station.py"
spec = importlib.util.spec_from_file_location("ees_station", TOOL)
station = importlib.util.module_from_spec(spec)
spec.loader.exec_module(station)

CODE = "G-06"
FAKE_START = (
    "import json, os, sys\n"
    "out = os.path.join(sys.argv[1], 'launch-%d.json' % os.getpid())\n"
    "with open(out + '.tmp', 'w', encoding='utf-8') as handle:\n"
    "    json.dump({'argv': sys.argv[1:], 'cwd': os.getcwd()}, handle)\n"
    "os.replace(out + '.tmp', out)\n"
)
SYNC = "import pathlib, sys; pathlib.Path(sys.argv[1]).write_text('x'); sys.exit(int(sys.argv[2]))"


def prompt(module, kind):
    return ("`.claude/skills/ees-at/SKILL.md` dosyasını baştan sona oku ve şu komut satırı için uygula: "
            f"`/ees-at {module} {kind}`. \"Açılış\" adımlarından başla.")


def atama(code=CODE, module="MOD-0023", when="2026-12-10 09:00", rest="sahibin sözüyle"):
    return f"kule: · atama · {when} · {code} · {module} · {rest}"


def brif(text, when="2026-12-10 09:05"):
    return f"kule: · brif · {when} · {text}"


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

    def sync_exit(self, code):
        self.settings["sync"] = [sys.executable, "-c", SYNC, str(self.synced), str(code)]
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
        return [row for row in self.rows() if row[1] != "yeniden"]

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


class HappyPath(Base):
    def test_assigned_team_starts_fake_command_in_repo_with_placeholders_filled(self):
        self.st.settings["start"] = self.st.settings["start"] + ["x-{mod}-{kind}", "{unknown}"]
        self.st.save()
        self.st.lane("0023", atama(), brif("iş türü: modüle ek"))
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
        rows = self.st.starts()
        self.assertEqual(len(rows), 1)
        self.assertEqual(rows[0][:2], ["MOD-0023", "ek"])
        self.assertRegex(rows[0][3], r"^[0-9]+$")
        self.assertTrue((self.st.state / "MOD-0023.log").exists())

    def test_each_of_the_four_work_types_is_read(self):
        for phrase, word in (("sıfırdan modül", "sıfırdan"), ("yarım modül", "yarım"), ("modüle ek", "ek"),
                             ("Küçük düzeltme", "küçük")):
            text = atama(rest=f"sahibin sözüyle, {phrase}") + "\n"
            lane = station.judge("MOD-0023", text, CODE)
            self.assertEqual((lane.state, lane.kind), ("aday", word), phrase)
            in_brief = station.judge("MOD-0023", atama() + "\n" + brif(f"iş türü: {phrase}") + "\n", CODE)
            self.assertEqual((in_brief.state, in_brief.kind), ("aday", word), phrase)

    def test_last_line_without_line_feed_is_not_read(self):
        path = self.st.lane("0023", atama(), brif("modüle ek"))
        path.write_text(path.read_text(encoding="utf-8").rstrip("\n"), encoding="utf-8")
        self.assertNotStarted(self.st.run("run-once"), "MOD-0023", "kaydın son satırı bitmemiş")


class EachRuleBlocks(Base):
    """Rule by rule: when one does not hold, nothing starts."""

    def test_rule2_assigned_to_another_code_not_started(self):
        self.st.lane("0023", atama(code="G-07"), brif("modüle ek"))
        result = self.st.run("run-once")
        self.assertEqual(result.returncode, 0, result.stdout)
        self.assertEqual(self.st.starts(), [])
        self.assertIn("başka koda atanmış: 1", result.stdout)
        self.assertNotIn("MOD-0023 · başlatılır", result.stdout)

    def test_rule2_last_assignment_moved_to_another_code_not_started(self):
        self.st.lane("0023", atama(), brif("modüle ek"), atama(code="G-07", when="2026-12-11 09:00"))
        result = self.st.run("run-once")
        self.assertEqual(self.st.starts(), [], result.stdout)
        self.assertIn("başka koda atanmış: 1", result.stdout)

    def test_rule3_team_entry_present_is_handover_not_started(self):
        self.st.lane("0023", atama(), brif("modüle ek"),
                     "takım: · durum · 2026-12-10 10:00 · sohbet açıldı, G-02 yazıyor (sahip: hayır), ek iş")
        self.assertNotStarted(self.st.run("run-once"), "MOD-0023", "kayıtta takım girdisi var")

    def test_rule4_closed_after_assignment_not_started(self):
        self.st.lane("0023", atama(), brif("modüle ek"), "kule: · kapandı · 2026-12-11 09:00 · kapandı")
        self.assertNotStarted(self.st.run("run-once"), "MOD-0023", "son atamadan sonra 'kapandı' girdisi var")

    def test_rule4_stop_requested_after_assignment_not_started(self):
        self.st.lane("0023", atama(), brif("modüle ek"), "kule: · durdurma istendi · 2026-12-11 09:00 · sahip")
        self.assertNotStarted(self.st.run("run-once"), "MOD-0023",
                              "son atamadan sonra 'durdurma istendi' girdisi var")

    def test_rule4_stopped_by_a_person_after_assignment_not_started(self):
        self.st.lane("0023", atama(), brif("modüle ek"), "G-02 · durduruldu · 2026-12-11 09:00 · bekle")
        self.assertNotStarted(self.st.run("run-once"), "MOD-0023", "son atamadan sonra 'durduruldu' girdisi var")

    def test_rule4_closed_before_a_new_assignment_does_not_block(self):
        self.st.lane("0023", atama(), "kule: · kapandı · 2026-12-11 09:00 · eski",
                     atama(when="2026-12-12 09:00"), brif("küçük düzeltme", when="2026-12-12 09:01"))
        result = self.st.run("run-once")
        self.assertIn("MOD-0023 · başlatılır · iş türü küçük", result.stdout)

    def test_rule5_work_type_missing_not_started(self):
        self.st.lane("0023", atama(), brif("ilk iş karşılaştırma tablosu"))
        self.assertNotStarted(self.st.run("run-once"), "MOD-0023", "iş türü okunamadı")

    def test_rule5_two_work_types_not_started(self):
        self.st.lane("0023", atama(), brif("modüle ek"), brif("küçük düzeltme", when="2026-12-10 09:06"))
        self.assertNotStarted(self.st.run("run-once"), "MOD-0023", "iş türü okunamadı (birden çok)")

    def test_rule5_work_type_before_last_assignment_is_not_read(self):
        self.st.lane("0023", atama(), brif("modüle ek"), atama(when="2026-12-11 09:00"))
        self.assertNotStarted(self.st.run("run-once"), "MOD-0023", "iş türü okunamadı")

    def test_rule6_already_started_not_started_again_until_retry(self):
        self.st.lane("0023", atama(), brif("modüle ek"))
        self.st.state.mkdir(parents=True)
        (self.st.state / "started.tsv").write_text("MOD-0023\tek\t2026-12-10 09:10:00\t999999\n", encoding="utf-8")
        result = self.st.run("run-once")
        self.assertIn("MOD-0023 · başlatılmaz: daha önce başlatıldı", result.stdout)
        self.assertEqual(len(self.st.starts()), 1)
        self.assertEqual(list(self.st.out.glob("launch-*.json")), [])
        again = self.st.run("run-once", "--retry", "MOD-0023")
        self.assertEqual(again.returncode, 0, again.stdout)
        self.assertIn("başlatıldı · MOD-0023", again.stdout)
        self.assertEqual(len(self.st.launches()), 1)

    def test_rule6_retry_refused_while_previous_session_lives(self):
        self.st.lane("0023", atama(), brif("modüle ek"))
        self.st.state.mkdir(parents=True)
        (self.st.state / "started.tsv").write_text(f"MOD-0023\tek\t2026-12-10 09:10:00\t{os.getpid()}\n",
                                                   encoding="utf-8")
        result = self.st.run("run-once", "--retry", "MOD-0023")
        self.assertEqual(result.returncode, 2, result.stdout)
        self.assertEqual(len(self.st.rows()), 1)
        self.assertFalse(self.st.synced.exists())

    def test_rule7_high_load_not_started(self):
        self.st.lane("0023", atama(), brif("modüle ek"))
        self.assertNotStarted(self.st.run("run-once", load="12.5"), "MOD-0023", "yük 12.50, eşik 12")

    def test_rule7_load_not_measured_not_started(self):
        self.st.lane("0023", atama(), brif("modüle ek"))
        out = io.StringIO()
        with unittest.mock.patch.object(station, "measure_load", return_value=None):
            code = station.main(["check", "--config", str(self.st.config), "--record", str(self.st.record)], out)
        self.assertEqual(code, 0)
        self.assertIn("MOD-0023 · başlatılmaz: yük ölçülemedi", out.getvalue())

    def test_rule8_active_session_limit_full_not_started(self):
        self.st.lane("0023", atama(), brif("modüle ek"))
        self.st.state.mkdir(parents=True)
        # this test's own process stands for a session the keeper started earlier and that still lives
        (self.st.state / "started.tsv").write_text(f"MOD-0099\tek\t2026-12-10 08:00:00\t{os.getpid()}\n",
                                                   encoding="utf-8")
        result = self.st.run("run-once")
        self.assertIn("MOD-0023 · başlatılmaz: etkin oturum sınırı dolu (1/1)", result.stdout)
        self.assertEqual([row[0] for row in self.st.starts()], ["MOD-0099"])

    def test_rule8_ended_session_does_not_count(self):
        ended = subprocess.Popen([sys.executable, "-c", "pass"])
        ended.wait(timeout=30)
        self.st.lane("0023", atama(), brif("modüle ek"))
        self.st.state.mkdir(parents=True)
        (self.st.state / "started.tsv").write_text(f"MOD-0099\tek\t2026-12-10 08:00:00\t{ended.pid}\n",
                                                   encoding="utf-8")
        result = self.st.run("run-once")
        self.assertIn("başlatıldı · MOD-0023", result.stdout)

    def test_rule1_file_name_and_assignment_module_mismatch_not_started(self):
        self.st.lane("0023", atama(module="MOD-0024"), brif("modüle ek"))
        self.assertNotStarted(self.st.run("run-once"), "MOD-0023",
                              "dosya adındaki modül ile atamadaki modül uyuşmuyor")


class ModuleIds(Base):
    def test_malformed_module_ids_are_refused(self):
        self.st.lane("12", atama(module="MOD-12"), brif("modüle ek"), name="mod-12.md")
        self.st.lane("0023", atama(module="MOD-0023; x"), brif("modüle ek"))
        result = self.st.run("run-once")
        self.assertEqual(result.returncode, 0, result.stdout)
        self.assertIn("dosya mod-12.md · başlatılmaz: dosya adı lanes/mod-<4 hane>.md biçiminde değil", result.stdout)
        self.assertIn("MOD-0023 · başlatılmaz: dosya adındaki modül ile atamadaki modül uyuşmuyor", result.stdout)
        self.assertEqual(self.st.starts(), [])
        for bad in ("MOD-12", "MOD-0023; x", "mod-0023"):
            refused = self.st.run("run-once", "--retry", bad)
            self.assertEqual(refused.returncode, 2, refused.stdout)
        self.assertEqual(self.st.rows(), [])

    def test_free_text_of_the_record_never_reaches_the_command(self):
        self.st.lane("0023",
                     atama(rest="sahibin sözüyle; ad: $(whoami) `id`"),
                     brif('iş türü: modüle ek · "; rm -rf ~ # $(touch pwned) ${HOME} {prompt} {mod}'),
                     "devamı yeni satırda: \"; rm -rf ~ # $(touch pwned2)",
                     brif("belge · {name} · sürüm 1", when="2026-12-10 09:07"))
        result = self.st.run("run-once")
        self.assertEqual(result.returncode, 0, result.stdout)
        launches = self.st.launches()
        self.assertEqual(len(launches), 1, result.stdout)
        self.assertEqual(launches[0]["argv"], [str(self.st.out), "MOD-0023", "ek", "DTN-EES-AT-MOD-0023",
                                               prompt("MOD-0023", "ek")])
        joined = "\n".join(launches[0]["argv"])
        for piece in ("rm -rf", "$(", "`id`", "pwned", "${HOME}", "devamı", "whoami", "sürüm"):
            self.assertNotIn(piece, joined)
        self.assertNotIn("\n", "".join(launches[0]["argv"]))
        self.assertFalse((self.st.repo / "pwned").exists())
        self.assertNotIn("rm -rf", result.stdout)


class SettingsAndSync(Base):
    def test_missing_start_exits_2_and_nothing_runs(self):
        del self.st.settings["start"]
        self.st.save()
        self.st.lane("0023", atama(), brif("modüle ek"))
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
        self.st.lane("0023", atama(), brif("modüle ek"))
        paths = self.st.base / "paths"
        paths.write_text(f"{self.st.record}\n{self.st.base / 'private'}\n{self.st.base / 'exchange'}\n",
                         encoding="utf-8")
        cmd = [sys.executable, "-B", str(TOOL), "check", "--config", str(self.st.config), "--paths", str(paths),
               "--load", "1"]
        result = subprocess.run(cmd, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True,
                                env=self.st.env(), timeout=60)
        self.assertEqual(result.returncode, 0, result.stdout)
        self.assertIn("MOD-0023 · başlatılır", result.stdout)

    def test_sync_exit_4_starts_nothing_and_exits_3(self):
        self.st.sync_exit(4)
        self.st.lane("0023", atama(), brif("modüle ek"))
        result = self.st.run("run-once")
        self.assertEqual(result.returncode, 3, result.stdout)
        self.assertIn("eşitleme başarısız (çıkış 4)", result.stdout)
        self.assertTrue(self.st.synced.exists())
        self.assertEqual(self.st.starts(), [])

    def test_sync_exit_3_goes_on(self):
        self.st.sync_exit(3)
        self.st.lane("0023", atama(), brif("modüle ek"))
        result = self.st.run("run-once")
        self.assertEqual(result.returncode, 0, result.stdout)
        self.assertIn("başlatıldı · MOD-0023", result.stdout)

    def test_check_neither_syncs_nor_starts_nor_writes(self):
        self.st.lane("0023", atama(), brif("modüle ek"))
        self.st.lane("0024", atama(code="G-07", module="MOD-0024"), brif("modüle ek"))
        result = self.st.run("check")
        self.assertEqual(result.returncode, 0, result.stdout)
        self.assertIn("MOD-0023 · başlatılır · iş türü ek", result.stdout)
        self.assertIn("başka koda atanmış: 1", result.stdout)
        self.assertFalse(self.st.synced.exists())
        self.assertFalse(self.st.state.exists())
        self.assertEqual(list(self.st.out.glob("launch-*.json")), [])

    def test_record_bytes_unchanged_by_keeper(self):
        self.st.lane("0023", atama(), brif("modüle ek"))
        self.st.lane("0024", atama(module="MOD-0024", when="2026-12-11 09:00"), brif("küçük düzeltme"))
        before = self.st.digest()
        for args in (("check",), ("run-once",), ("status",), ("run-once",)):
            self.st.run(*args)
        self.st.launches(expected=2)
        self.assertEqual(self.st.digest(), before)


class Rounds(Base):
    def test_one_start_per_round_oldest_assignment_first(self):
        self.st.settings["max_active"] = 5
        self.st.save()
        self.st.lane("0023", atama(when="2026-12-12 09:00"), brif("modüle ek", when="2026-12-12 09:01"))
        self.st.lane("0024", atama(module="MOD-0024", when="2026-12-10 09:00"), brif("küçük düzeltme"))
        first = self.st.run("run-once")
        self.assertIn("MOD-0023 · başlatılmaz: bu turda en eski atama önce (MOD-0024)", first.stdout)
        self.assertEqual([row[0] for row in self.st.starts()], ["MOD-0024"])
        second = self.st.run("run-once")
        self.assertIn("başlatıldı · MOD-0023", second.stdout)
        self.assertEqual([row[0] for row in self.st.starts()], ["MOD-0024", "MOD-0023"])
        self.assertEqual(len(self.st.launches(expected=2)), 2)

    def test_watch_max_rounds_ends(self):
        result = self.st.run("watch", "--interval", "1", "--max-rounds", "2")
        self.assertEqual(result.returncode, 0, result.stdout)
        self.assertIn("izleme bitti · 2 tur · 0 başlatma · tur sınırı", result.stdout)
        self.assertEqual((self.st.state / "station.lock").read_text(encoding="utf-8"), "")

    def test_watch_max_starts_stops_starting_but_loop_goes_on(self):
        self.st.settings["max_active"] = 5
        self.st.save()
        self.st.lane("0023", atama(), brif("modüle ek"))
        self.st.lane("0024", atama(module="MOD-0024", when="2026-12-11 09:00"), brif("küçük düzeltme"))
        result = self.st.run("watch", "--interval", "1", "--max-rounds", "3", "--max-starts", "1")
        self.assertEqual(result.returncode, 0, result.stdout)
        self.assertIn("izleme bitti · 3 tur · 1 başlatma · tur sınırı", result.stdout)
        self.assertIn("MOD-0024 · başlatılmaz: bu izlemenin başlatma sınırı doldu", result.stdout)
        self.assertEqual([row[0] for row in self.st.starts()], ["MOD-0023"])

    def test_stop_file_present_watch_and_run_once_start_nothing(self):
        self.st.lane("0023", atama(), brif("modüle ek"))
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
        self.st.lane("0023", atama(rest=f"sahibin sözüyle; {person} {address}"), brif("modüle ek"))
        self.st.lane("0024", atama(module="MOD-0024"), brif("küçük düzeltme"),
                     f"takım: · durum · 2026-12-10 10:00 · sohbet açıldı, {person} yazıyor")
        ended = subprocess.Popen([sys.executable, "-c", "pass"])
        ended.wait(timeout=30)
        old = (datetime.now() - timedelta(hours=2)).strftime("%Y-%m-%d %H:%M:%S")
        fresh = datetime.now().strftime("%Y-%m-%d %H:%M:%S")
        self.st.state.mkdir(parents=True)
        (self.st.state / "started.tsv").write_text(
            f"MOD-0023\tek\t{old}\t{ended.pid}\nMOD-0024\tküçük\t{old}\t{os.getpid()}\n"
            f"MOD-0025\tek\t{fresh}\t{ended.pid}\n", encoding="utf-8")
        result = self.st.run("status", load=None)
        self.assertEqual(result.returncode, 0, result.stdout)
        lines = result.stdout.splitlines()
        first = next(line for line in lines if "MOD-0023" in line)
        self.assertIn("süreç: bitti", first)
        self.assertIn("takım girdisi: yok · başlatıldı ama kayda yazmadı: kişi baksın", first)
        second = next(line for line in lines if "MOD-0024" in line)
        self.assertIn("süreç: yaşıyor · takım girdisi: var", second)
        third = next(line for line in lines if "MOD-0025" in line)
        self.assertNotIn("kişi baksın", third)
        self.assertIn("kod · G-06", result.stdout)
        self.assertIn("durum klasörü · ~/state/ees-station", result.stdout)
        for leak in (person, address, "@", str(self.st.base), str(Path(self.st.base).resolve()), str(Path.home())):
            self.assertNotIn(leak, result.stdout)


if __name__ == "__main__":
    unittest.main()
