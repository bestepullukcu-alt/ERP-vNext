"""scripts/ees/wait_hook.py - the EES wait hook (Notification, permission_prompt).

Every run uses a temporary HOME, a temporary record folder and a temporary git repository; the developer's home and
git configuration are never read. The hook is run as a subprocess, the way Claude Code runs it.
"""

import json
import os
import pathlib
import re
import subprocess
import sys
import tempfile
import unittest

ROOT = pathlib.Path(__file__).resolve().parents[2]
HOOK = ROOT / "scripts" / "ees" / "wait_hook.py"
LINE = re.compile(r"^kanca: · bekliyor · \d{4}-\d{2}-\d{2} \d{2}:\d{2} · izin penceresi$")
EARLIER = "# mod-0220\n\ntakım: · durum · 2026-11-25 09:00 · başladı\n"


class WaitHook(unittest.TestCase):
    def setUp(self):
        self._tmp = tempfile.TemporaryDirectory()
        self.tmp = pathlib.Path(self._tmp.name)
        self.home = self.tmp / "home"
        self.records = self.tmp / "records"
        (self.records / "lanes").mkdir(parents=True)
        (self.home / ".config" / "ees").mkdir(parents=True)
        (self.home / ".config" / "ees" / "paths").write_text(
            "\n" + str(self.records) + "\n" + str(self.tmp / "private-unused") + "\n", encoding="utf-8")
        self.record = self.records / "lanes" / "mod-0220.md"
        self.record.write_text(EARLIER, encoding="utf-8")
        self.env = {**os.environ, "HOME": str(self.home), "USERPROFILE": str(self.home),
                    "GIT_CONFIG_GLOBAL": os.devnull, "GIT_CONFIG_NOSYSTEM": "1"}

    def tearDown(self):
        self._tmp.cleanup()

    def repo(self, branch):
        repo = self.tmp / ("repo-" + re.sub(r"\W", "-", branch))
        repo.mkdir()
        for args in (["init", "-q"], ["-c", "user.name=t", "-c", "user.email=t@example.invalid", "commit", "-q",
                                      "--allow-empty", "-m", "init"], ["checkout", "-q", "-b", branch]):
            subprocess.run(["git", "-C", str(repo)] + args, check=True, capture_output=True, env=self.env, timeout=20)
        return str(repo)

    def run_hook(self, stdin):
        p = subprocess.run([sys.executable, str(HOOK)], input=stdin.encode("utf-8"), capture_output=True,
                           env=self.env, timeout=20)
        self.assertEqual((p.returncode, p.stdout, p.stderr), (0, b"", b""))

    def prompt(self, cwd, kind="permission_prompt"):
        self.run_hook(json.dumps({"hook_event_name": "Notification", "notification_type": kind,
                                  "message": "Claude needs your permission", "cwd": cwd, "session_id": "s1"}))

    def listing(self):
        return sorted(str(p.relative_to(self.tmp)) for p in self.tmp.rglob("*"))

    def hook_lines(self):
        return [l for l in self.record.read_text(encoding="utf-8").splitlines() if l.startswith("kanca:")]

    def test_a_lane_prompt_appends_one_exact_line(self):
        self.prompt(self.repo("lane/mod-0220-legal-entity"))
        raw = self.record.read_bytes()
        self.assertTrue(raw.startswith(EARLIER.encode("utf-8")))
        added = raw[len(EARLIER.encode("utf-8")):].decode("utf-8")
        self.assertTrue(added.endswith("\n"))
        self.assertEqual(added.count("\n"), 1)
        self.assertRegex(added.rstrip("\n"), LINE)

    def test_b_slice_branch_uses_the_lane_record(self):
        self.prompt(self.repo("lane/mod-0220-legal-entity-dl2"))
        self.assertEqual(len(self.hook_lines()), 1)

    def test_c_non_lane_branch_changes_nothing(self):
        self.prompt(self.repo("feature/mod-0220-x"))
        self.assertEqual(self.record.read_text(encoding="utf-8"), EARLIER)

    def test_d_missing_lane_record_creates_nothing(self):
        self.record.unlink()
        cwd = self.repo("lane/mod-0220-legal-entity")
        before = self.listing()
        self.prompt(cwd)
        self.assertEqual(self.listing(), before)

    def test_e_no_duplicate_until_the_lane_writes_again(self):
        cwd = self.repo("lane/mod-0220-legal-entity")
        self.prompt(cwd)
        self.prompt(cwd)
        self.assertEqual(len(self.hook_lines()), 1)
        with open(self.record, "a", encoding="utf-8") as f:
            f.write("takım: · durum · 2026-11-25 10:00 · devam\n")
        self.prompt(cwd)
        self.assertEqual(len(self.hook_lines()), 2)

    def test_e_record_without_final_newline_gets_its_own_line(self):
        self.record.write_text(EARLIER.rstrip("\n"), encoding="utf-8")
        self.prompt(self.repo("lane/mod-0220-legal-entity"))
        lines = self.record.read_text(encoding="utf-8").splitlines()
        self.assertEqual(lines[:-1], EARLIER.rstrip("\n").splitlines())
        self.assertRegex(lines[-1], LINE)

    def test_e_linked_record_is_never_followed(self):
        outside = self.tmp / "outside.md"
        outside.write_text(EARLIER, encoding="utf-8")
        self.record.unlink()
        os.symlink(str(outside), str(self.record))
        self.prompt(self.repo("lane/mod-0220-legal-entity"))
        self.assertEqual(outside.read_text(encoding="utf-8"), EARLIER)

    def test_f_other_input_writes_nothing(self):
        cwd = self.repo("lane/mod-0220-legal-entity")
        before = self.listing()
        self.prompt(cwd, kind="idle_prompt")
        self.run_hook("")
        self.run_hook("not json")
        self.run_hook("[1, 2]")
        (self.home / ".config" / "ees" / "paths").unlink()
        self.prompt(cwd)
        self.assertEqual(self.record.read_text(encoding="utf-8"), EARLIER)
        self.assertEqual(self.listing(), [p for p in before if not p.endswith("paths")])


sys.path.insert(0, str(ROOT / "scripts" / "ees"))
import wait_hook  # noqa: E402


class Races(unittest.TestCase):
    """Review findings C4/C5 (2026-11-25): simultaneous runs, a record that vanishes, a record swapped for a link.
    The append function is called directly; only temporary folders are used."""

    NOW = __import__("datetime").datetime(2026, 11, 25, 10, 0)
    setUp, tearDown, repo, run_hook = WaitHook.setUp, WaitHook.tearDown, WaitHook.repo, WaitHook.run_hook
    prompt, listing, hook_lines = WaitHook.prompt, WaitHook.listing, WaitHook.hook_lines

    def test_h_simultaneous_runs_write_one_line(self):
        # Deterministic: the seam between read and write probes the record's lock. A run that holds the lock is alone
        # (the others wait in flock) and goes on. A run without a lock waits until every run has read the record, so
        # without the lock all N runs read the same last line and all N write.
        if wait_hook.fcntl is None:
            self.skipTest("no fcntl: the hook takes no lock on this platform")
        import threading
        from unittest import mock
        fcntl, n = wait_hook.fcntl, 8
        start, read_all, probe = threading.Barrier(n), threading.Barrier(n, timeout=30), threading.Lock()

        def seam():
            with probe:
                fd = os.open(str(self.record), os.O_RDONLY)
                try:
                    fcntl.flock(fd, fcntl.LOCK_EX | fcntl.LOCK_NB)
                except OSError:
                    return   # the record is locked by this run
                finally:
                    os.close(fd)
            try:
                read_all.wait()
            except threading.BrokenBarrierError:
                pass

        results = []

        def run():
            start.wait()
            results.append(wait_hook.append_once(self.record, self.NOW))

        with mock.patch.object(wait_hook, "_between_read_and_write", seam):
            threads = [threading.Thread(target=run) for _ in range(n)]
            for t in threads:
                t.start()
            for t in threads:
                t.join(60)
        self.assertEqual((len(results), results.count(True)), (n, 1))
        self.assertEqual(len(self.hook_lines()), 1)

    def test_i_record_gone_before_the_open_creates_nothing(self):
        record = wait_hook.record_for(self.home, "lane/mod-0220-x")
        self.assertEqual(record, self.record)
        self.record.unlink()
        before = self.listing()
        self.assertFalse(wait_hook.append_once(record, self.NOW))
        (self.records / "lanes").rmdir()
        self.assertFalse(wait_hook.append_once(record, self.NOW))
        self.assertEqual(self.listing(), [p for p in before if p != os.path.join("records", "lanes")])

    def test_j_link_swapped_in_after_a_run_is_never_followed(self):
        cwd = self.repo("lane/mod-0220-legal-entity")
        self.prompt(cwd)
        self.assertEqual(len(self.hook_lines()), 1)
        outside = self.tmp / "outside.md"
        outside.write_bytes(EARLIER.encode("utf-8"))
        self.record.unlink()
        os.symlink(str(outside), str(self.record))
        self.prompt(cwd)
        self.assertFalse(wait_hook.append_once(self.record, self.NOW))
        self.assertEqual(outside.read_bytes(), EARLIER.encode("utf-8"))
        self.assertTrue(self.record.is_symlink())

    def test_j_no_follow_holds_when_the_link_appears_after_the_check(self):
        if not getattr(os, "O_NOFOLLOW", 0):
            self.skipTest("no O_NOFOLLOW on this platform")
        from unittest import mock
        outside = self.tmp / "outside.md"
        outside.write_bytes(EARLIER.encode("utf-8"))
        self.record.unlink()
        os.symlink(str(outside), str(self.record))
        with mock.patch.object(pathlib.Path, "is_symlink", return_value=False):   # the check saw a regular file
            self.assertFalse(wait_hook.append_once(self.record, self.NOW))
        self.assertEqual(outside.read_bytes(), EARLIER.encode("utf-8"))

    def test_k_record_that_is_a_directory(self):
        self.record.unlink()
        self.record.mkdir()
        before = self.listing()
        self.assertFalse(wait_hook.append_once(self.record, self.NOW))
        self.prompt(self.repo("lane/mod-0220-legal-entity"))
        self.assertEqual([p for p in self.listing() if not p.startswith("repo-")], before)

    def test_m_a_held_lock_means_no_write_within_5_s(self):
        if wait_hook.fcntl is None:
            self.skipTest("no fcntl: the hook takes no lock on this platform")
        import time
        cwd = self.repo("lane/mod-0220-legal-entity")
        payload = json.dumps({"hook_event_name": "Notification", "notification_type": "permission_prompt", "cwd": cwd})
        fd = os.open(str(self.record), os.O_RDONLY)
        try:
            wait_hook.fcntl.flock(fd, wait_hook.fcntl.LOCK_EX)   # another holder that never lets go
            began = time.monotonic()
            try:
                p = subprocess.run([sys.executable, str(HOOK)], input=payload.encode("utf-8"), capture_output=True,
                                   env=self.env, timeout=5)
            except subprocess.TimeoutExpired:
                self.fail("the hook waited on the lock for 5 s")
            self.assertLess(time.monotonic() - began, 5)
            self.assertEqual((p.returncode, p.stdout, p.stderr), (0, b"", b""))
        finally:
            os.close(fd)
        self.assertEqual(self.record.read_text(encoding="utf-8"), EARLIER)

    def test_n_a_fifo_record_gets_nothing_and_does_not_hang(self):
        if not hasattr(os, "mkfifo"):
            self.skipTest("no FIFOs on this platform")
        import threading
        from unittest import mock
        self.record.unlink()
        os.mkfifo(str(self.record))
        # macOS flock refuses a FIFO; without the lock step (no fcntl, or Linux, where flock accepts one) the lseek
        # (ESPIPE) stops the hook before a read that would wait forever
        for no_lock in (False, True):
            with self.subTest(no_lock=no_lock), mock.patch.object(wait_hook, "fcntl", None if no_lock else wait_hook.fcntl):
                results = []
                t = threading.Thread(target=lambda: results.append(wait_hook.append_once(self.record, self.NOW)),
                                     daemon=True)
                t.start()
                t.join(5)
                self.assertFalse(t.is_alive(), "the hook blocked on a FIFO")
                self.assertEqual(results, [False])

    def test_l_decision_is_pure(self):
        self.assertIsNone(wait_hook.line_to_add(EARLIER + "kanca: · bekliyor · x\n\n", self.NOW))
        self.assertEqual(wait_hook.line_to_add("a", self.NOW), "\nkanca: · bekliyor · 2026-11-25 10:00 · izin penceresi\n")


class RepoSettings(unittest.TestCase):
    def settings(self):
        return json.loads((ROOT / ".claude" / "settings.json").read_text(encoding="utf-8"))

    def test_g_registered_for_permission_prompts(self):
        commands = [h.get("command", "") for e in self.settings().get("hooks", {}).get("Notification", [])
                    if e.get("matcher") == "permission_prompt" for h in e.get("hooks", [])]
        hits = [c for c in commands if "scripts/ees/wait_hook.py" in c]
        self.assertEqual(len(hits), 1, commands)
        self.assertRegex(hits[0], r"^\[ -f \"\$CLAUDE_PROJECT_DIR/scripts/ees/wait_hook\.py\" \] \|\| exit 0;")
        self.assertIn("for p in python3 python; do", hits[0])      # same interpreter choice as the command brake
        self.assertTrue(hits[0].rstrip().endswith("; exit 0"))      # no usable Python: silent, never an error

    def test_g_secret_reads_are_denied(self):
        deny = self.settings().get("permissions", {}).get("deny", [])
        for rule in ("Read(**/.env)", "Read(**/appsettings.Development.local.json)", "Read(~/.ssh/**)",
                     "Read(~/.microsoft/usersecrets/**)"):
            self.assertIn(rule, deny)


if __name__ == "__main__":
    unittest.main()
