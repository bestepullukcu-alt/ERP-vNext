"""Tests of the EES record sync tool (scripts/ees/record_sync.py).

Every test builds its own fictional world in a temporary folder: a home folder, an empty global git setting, a bare
repository as the remote (no network) and two record folders, A and B, each with its own paths file. The tool runs
as a child process with HOME pointed at that world, so the real ~/.config/ees/ is never read or touched.
Secret-shaped values are assembled at run time so that this file itself carries none.
"""
import collections
import importlib.util
import io
import os
import shlex
import subprocess
import sys
import tempfile
import time
import unittest
import unittest.mock
from pathlib import Path

SCRIPTS = Path(__file__).resolve().parents[1]
TOOL = SCRIPTS / "ees" / "record_sync.py"
SCANNER = SCRIPTS / "scan_added_lines.py"
GIT_TIMEOUT = 60
TOOL_TIMEOUT = 180


class World:
    def __init__(self, base):
        self.base = Path(os.path.realpath(base))
        self.home = self.base / "ev"
        self.home.mkdir()
        self.gitconfig = self.base / "gitconfig"
        self.gitconfig.write_text("", encoding="utf-8")
        self.env = {"PATH": os.environ.get("PATH", ""), "HOME": str(self.home),
                    "GIT_CONFIG_GLOBAL": str(self.gitconfig), "GIT_CONFIG_NOSYSTEM": "1"}
        for key in ("SYSTEMROOT", "TMPDIR", "TEMP", "TMP"):
            if key in os.environ:
                self.env[key] = os.environ[key]
        self.remote = self.base / "uzak.git"
        self.git(None, "init", "-q", "--bare", str(self.remote))
        self.git(None, "--git-dir", str(self.remote), "symbolic-ref", "HEAD", "refs/heads/records")

    def git(self, folder, *args, check=True):
        command = ["git", "-c", "user.name=test", "-c", "user.email=test@invalid"]
        if folder is not None:
            command += ["-C", str(folder)]
        done = subprocess.run(command + list(args), stdin=subprocess.DEVNULL, stdout=subprocess.PIPE,
                              stderr=subprocess.PIPE, env=self.env, timeout=GIT_TIMEOUT)
        if check and done.returncode != 0:
            raise AssertionError(f"git {args[0]} failed: {done.stderr.decode('utf-8', 'replace')}")
        return done.stdout.decode("utf-8", "replace")

    def remote_file(self, name):
        return self.git(None, "--git-dir", str(self.remote), "show", f"records:{name}", check=False)

    def remote_names(self):
        return self.git(None, "--git-dir", str(self.remote), "ls-tree", "-r", "--name-only", "records").split()

    def remote_head(self):
        return self.git(None, "--git-dir", str(self.remote), "rev-parse", "records").strip()

    def station(self, name, files=None):
        return Station(self, name, files or {})

    def tool(self, *argv, env=None):
        merged = dict(self.env, **(env or {}))
        done = subprocess.run([sys.executable, "-B", str(TOOL), *argv], stdin=subprocess.DEVNULL,
                              stdout=subprocess.PIPE, stderr=subprocess.STDOUT, env=merged, timeout=TOOL_TIMEOUT)
        return done.returncode, done.stdout.decode("utf-8", "replace")


class Station:
    def __init__(self, world, name, files):
        self.world = world
        self.folder = world.base / name / "kayit"
        self.folder.mkdir(parents=True)
        self.paths = world.base / name / "paths"
        self.paths.write_text(f"{self.folder}\n", encoding="utf-8")
        for relative, text in files.items():
            self.write(relative, text)

    def run(self, command, *extra, env=None):
        return self.world.tool(command, "--paths", str(self.paths), *extra, env=env)

    def write(self, relative, text):
        target = self.folder / relative
        target.parent.mkdir(parents=True, exist_ok=True)
        target.write_text(text, encoding="utf-8")

    def append(self, relative, line):
        with open(self.folder / relative, "a", encoding="utf-8") as handle:
            handle.write(line + "\n")

    def read(self, relative):
        return (self.folder / relative).read_text(encoding="utf-8")

    def git(self, *args, check=True):
        return self.world.git(self.folder, *args, check=check)

    def head(self):
        return self.git("rev-parse", "HEAD").strip()


START = {"ct.md": "# kule kaydı\n- ilk satır\n", "lanes/mod-0001.md": "# takım\n- açıldı\n",
         "inboxes/g-01.md": "# gelen\n", "carry/not-1.txt": "taşıma\n"}


def snapshot(folder, skip_git=False):
    """Every file, folder and link under folder with its bytes and modification time."""
    seen = {}
    for parent, dirs, files in os.walk(folder, followlinks=False):
        if skip_git and os.path.samefile(parent, folder) and ".git" in dirs:
            dirs.remove(".git")
        for name in dirs + files:
            full = os.path.join(parent, name)
            info = os.lstat(full)
            content = Path(full).read_bytes() if os.path.isfile(full) and not os.path.islink(full) else None
            seen[os.path.relpath(full, folder)] = (content, info.st_mtime_ns)
    return seen


class SyncCase(unittest.TestCase):
    def setUp(self):
        self._tmp = tempfile.TemporaryDirectory()
        self.addCleanup(self._tmp.cleanup)
        self.world = World(self._tmp.name)
        self.a = self.world.station("a", START)
        code, text = self.a.run("init", "--remote", str(self.world.remote), "--station", "A-1")
        self.assertEqual(code, 0, text)
        self.b = self.world.station("b")
        code, text = self.b.run("clone", "--remote", str(self.world.remote))
        self.assertEqual(code, 0, text)

    def scan_script(self, body):
        script = self.world.base / "tarama.py"
        script.write_text(body, encoding="utf-8")
        return f"{shlex.quote(sys.executable)} -B {shlex.quote(str(script))}"


class InitTests(SyncCase):
    def test_init_makes_branch_records_with_union_attributes_and_pushes_it(self):
        self.assertEqual(self.a.git("symbolic-ref", "--short", "HEAD").strip(), "records")
        attributes = self.a.read(".gitattributes").splitlines()
        self.assertIn("*.md merge=union", attributes)
        self.assertIn("carry/* merge=union", attributes)
        self.assertIn("requests/* merge=union", attributes)
        branches = self.world.git(None, "--git-dir", str(self.world.remote), "branch", "--format=%(refname:short)")
        self.assertEqual(branches.split(), ["records"])
        self.assertEqual(self.world.remote_file("ct.md"), START["ct.md"])

    def test_init_is_refused_when_the_remote_already_holds_records_and_touches_nothing(self):
        for files in ({}, {"ct.md": "# başka kayıt\n", "lanes/x.md": "- x\n"}):
            c = self.world.station(f"c{len(files)}", files)
            before = snapshot(c.folder)
            code, text = c.run("init", "--remote", str(self.world.remote))
            self.assertEqual(code, 2, text)
            self.assertIn("clone", text)
            self.assertEqual(snapshot(c.folder), before)
        self.assertEqual(self.world.remote_file("ct.md"), START["ct.md"])

    def test_init_with_scan_warning_sends_nothing_and_keeps_the_local_commit(self):
        c = self.world.station("c", {"ct.md": "- ilk\n"})
        remote = self.world.base / "c-uzak.git"
        self.world.git(None, "init", "-q", "--bare", str(remote))
        scan = self.scan_script("print('added-lines-scan: 1 uyarı, 0 not')\n")
        code, text = c.run("init", "--remote", str(remote), "--scan", scan)
        self.assertEqual(code, 2, text)
        self.assertEqual(self.world.git(None, "--git-dir", str(remote), "branch", "--list"), "")
        self.assertEqual(c.git("show", "HEAD:ct.md"), "- ilk\n")
        clean = self.scan_script("print('added-lines-scan: 0 uyarı, 0 not')\n")
        code, text = c.run("init", "--remote", str(remote), "--scan", clean)
        self.assertEqual(code, 0, text)
        self.assertEqual(self.world.git(None, "--git-dir", str(remote), "show", "records:ct.md"), "- ilk\n")

    def test_init_keeps_an_existing_repository_and_its_history(self):
        c = self.world.station("c", {"ct.md": "# eski kayıt\n- 1\n"})
        c.git("init", "-q")
        c.git("symbolic-ref", "HEAD", "refs/heads/records")
        c.git("add", "--", "ct.md")
        c.git("commit", "-q", "-m", "first")
        c.append("ct.md", "- 2")
        c.git("add", "--", "ct.md")
        c.git("commit", "-q", "-m", "second")
        before = c.head()
        first = c.git("rev-list", "--max-parents=0", "HEAD").strip()
        remote = self.world.base / "c-uzak.git"
        self.world.git(None, "init", "-q", "--bare", str(remote))
        code, text = c.run("init", "--remote", str(remote))
        self.assertEqual(code, 0, text)
        self.assertEqual(c.git("symbolic-ref", "--short", "HEAD").strip(), "records")
        c.git("merge-base", "--is-ancestor", before, "HEAD")      # raises when the old head is lost
        self.assertEqual(c.git("rev-list", "--max-parents=0", "HEAD").strip(), first)
        self.assertEqual(c.read("ct.md"), "# eski kayıt\n- 1\n- 2\n")
        self.assertIn("*.md merge=union", c.read(".gitattributes"))
        code, text = c.run("init", "--remote", str(remote))      # a second init changes nothing
        self.assertEqual(code, 0, text)
        self.assertEqual(c.git("rev-list", "--count", "HEAD").strip(), "3")

    def test_init_does_not_change_an_origin_that_points_elsewhere(self):
        code, text = self.a.run("init", "--remote", str(self.world.base / "baska.git"))
        self.assertEqual(code, 2, text)
        self.assertEqual(self.a.git("remote", "get-url", "origin").strip(), str(self.world.remote))


class SyncTests(SyncCase):
    def test_a_line_added_on_a_is_seen_on_b_after_sync(self):
        self.a.append("ct.md", "- A ekledi")
        code, text = self.a.run("sync")
        self.assertEqual(code, 0, text)
        code, text = self.b.run("sync")
        self.assertEqual(code, 0, text)
        self.assertIn("- A ekledi\n", self.b.read("ct.md"))

    def test_same_file_appends_on_both_keep_every_line_exactly_once(self):
        self.a.append("ct.md", "- A satırı")
        self.b.append("ct.md", "- B satırı")
        self.assertEqual(self.a.run("sync")[0], 0)
        code, text = self.b.run("sync")
        self.assertEqual(code, 0, text)
        code, text = self.a.run("sync")
        self.assertEqual(code, 0, text)
        for station in (self.a, self.b):
            lines = collections.Counter(station.read("ct.md").splitlines())
            for line in ("# kule kaydı", "- ilk satır", "- A satırı", "- B satırı"):
                self.assertEqual(lines[line], 1, (line, station.read("ct.md")))
            self.assertEqual(sum(lines.values()), 4)
        self.assertEqual(self.a.read("ct.md"), self.b.read("ct.md"))

    def test_push_race_b_first_then_a_retries_and_succeeds(self):
        counter = self.world.base / "sayac"
        body = (
            "import subprocess, sys\n"
            f"counter = {str(counter)!r}\n"
            "try:\n    n = int(open(counter).read())\nexcept OSError:\n    n = 0\n"
            "open(counter, 'w').write(str(n + 1))\n"
            "if n == 0:\n"
            f"    open({str(self.b.folder / 'ct.md')!r}, 'a').write('- B önce\\n')\n"
            f"    subprocess.run([sys.executable, '-B', {str(TOOL)!r}, 'sync', '--paths', {str(self.b.paths)!r}],"
            " check=True, timeout=120, stdout=subprocess.DEVNULL)\n"
            "print('added-lines-scan: 0 uyarı, 0 not')\n")
        self.a.append("ct.md", "- A sonra")
        code, text = self.a.run("sync", "--scan", self.scan_script(body))
        self.assertEqual(code, 0, text)
        self.assertEqual(counter.read_text(), "2")          # rejected once, sent on the second attempt
        remote = self.world.remote_file("ct.md")
        self.assertIn("- B önce\n", remote)
        self.assertIn("- A sonra\n", remote)

    def test_push_race_gives_up_after_three_attempts_with_exit_3(self):
        counter = self.world.base / "sayac"
        body = (
            "import subprocess, sys\n"
            f"counter = {str(counter)!r}\n"
            "try:\n    n = int(open(counter).read())\nexcept OSError:\n    n = 0\n"
            "open(counter, 'w').write(str(n + 1))\n"
            f"open({str(self.b.folder / 'ct.md')!r}, 'a').write('- B %d\\n' % n)\n"
            f"subprocess.run([sys.executable, '-B', {str(TOOL)!r}, 'sync', '--paths', {str(self.b.paths)!r}],"
            " check=True, timeout=120, stdout=subprocess.DEVNULL)\n")
        self.a.append("ct.md", "- A hiç gidemez")
        code, text = self.a.run("sync", "--scan", self.scan_script(body))
        self.assertEqual(code, 3, text)
        self.assertEqual(counter.read_text(), "3")
        self.assertNotIn("ağ yok", text)
        self.assertNotIn("- A hiç gidemez", self.world.remote_file("ct.md"))
        self.assertEqual(self.a.git("status", "--porcelain"), "")       # the commit waits locally

    def test_unallowed_file_is_not_committed_nor_sent_and_only_counted(self):
        self.a.write("notlar-gizli.txt", "kişisel not\n")
        self.a.write("ozel/istek-1.md", "# istek\n")
        self.a.append("lanes/mod-0001.md", "- takım satırı")
        code, text = self.a.run("sync")
        self.assertEqual(code, 0, text)
        self.assertIn("2 izinsiz dosya", text)
        self.assertNotIn("notlar-gizli", text)
        self.assertNotIn("istek-1", text)
        names = self.world.remote_names()
        self.assertNotIn("notlar-gizli.txt", names)
        self.assertNotIn("ozel/istek-1.md", names)
        self.assertIn("- takım satırı", self.world.remote_file("lanes/mod-0001.md"))
        self.assertIn("?? notlar-gizli.txt", self.a.git("status", "--porcelain", "--untracked-files=all"))

    def test_scan_warning_sends_nothing_and_keeps_the_local_commit(self):
        before = self.world.remote_head()
        self.a.append("ct.md", "- taranacak satır")
        scan = self.scan_script("print('added-lines-scan: 1 uyarı, 0 not')\n")
        code, text = self.a.run("sync", "--scan", scan)
        self.assertEqual(code, 2, text)
        self.assertEqual(self.world.remote_head(), before)
        self.assertEqual(self.a.git("status", "--porcelain"), "")
        self.assertIn("- taranacak satır", self.a.git("show", "HEAD:ct.md"))

    def test_scan_annotation_or_nonzero_exit_sends_nothing(self):
        before = self.world.remote_head()
        self.a.append("ct.md", "- satır")
        for body in ("print('::warning file=ct.md,line=3::bulgu')\n", "import sys\nsys.exit(1)\n"):
            code, text = self.a.run("sync", "--scan", self.scan_script(body))
            self.assertEqual(code, 2, text)
            self.assertEqual(self.world.remote_head(), before)
        code, text = self.a.run("sync", "--scan", self.scan_script("print('added-lines-scan: 0 uyarı, 0 not')\n"))
        self.assertEqual(code, 0, text)
        self.assertIn("- satır", self.world.remote_file("ct.md"))

    def test_real_added_lines_scan_blocks_a_secret_shaped_line_and_passes_a_clean_one(self):
        scan = (f"{shlex.quote(sys.executable)} -B {shlex.quote(str(SCANNER))} "
                "--base origin/records --head HEAD")
        token = "gh" + "p_" + "Ab1" * 12
        self.a.append("ct.md", f"- anahtar {token}")
        code, text = self.a.run("sync", "--scan", scan)
        self.assertEqual(code, 2, text)
        self.assertNotIn(token, self.world.remote_file("ct.md"))
        self.assertNotIn(token, text)
        self.b.append("ct.md", "- temiz satır")
        code, text = self.b.run("sync", "--scan", scan)
        self.assertEqual(code, 0, text)
        self.assertIn("- temiz satır", self.world.remote_file("ct.md"))

    def test_no_remote_exit_3_keeps_the_record_locally_and_sends_it_when_back(self):
        hidden = self.world.base / "uzak-gizli.git"
        os.rename(self.world.remote, hidden)
        self.a.append("ct.md", "- ağsız satır")
        code, text = self.a.run("sync")
        self.assertEqual(code, 3, text)
        self.assertEqual(self.a.git("status", "--porcelain"), "")
        self.assertIn("- ağsız satır", self.a.git("show", "HEAD:ct.md"))
        os.rename(hidden, self.world.remote)
        code, text = self.a.run("sync")
        self.assertEqual(code, 0, text)
        self.assertIn("- ağsız satır", self.world.remote_file("ct.md"))
        self.assertEqual(self.b.run("sync")[0], 0)
        self.assertIn("- ağsız satır", self.b.read("ct.md"))

    def test_removed_or_changed_lines_are_reported_but_not_blocked(self):
        self.a.write("ct.md", "# kule kaydı DEĞİŞTİ\n")      # one line changed, one line removed
        code, text = self.a.run("sync")
        self.assertEqual(code, 0, text)
        self.assertIn("2 satır silindi/değişti", text)
        self.assertEqual(self.world.remote_file("ct.md"), "# kule kaydı DEĞİŞTİ\n")
        self.a.append("ct.md", "- yalnız ekleme")
        code, text = self.a.run("sync")
        self.assertEqual(code, 0, text)
        self.assertNotIn("silindi", text)

    def test_conflict_union_cannot_solve_aborts_with_exit_4_and_sends_nothing(self):
        self.a.write("lanes/veri.txt", "ortak\n")
        self.assertEqual(self.a.run("sync")[0], 0)
        self.assertEqual(self.b.run("sync")[0], 0)
        self.a.write("lanes/veri.txt", "A değiştirdi\n")
        self.b.write("lanes/veri.txt", "B değiştirdi\n")
        self.assertEqual(self.a.run("sync")[0], 0)
        before = self.world.remote_head()
        code, text = self.b.run("sync")
        self.assertEqual(code, 4, text)
        self.assertEqual(self.world.remote_head(), before)
        self.assertEqual(self.b.git("rev-parse", "--verify", "--quiet", "MERGE_HEAD", check=False), "")
        self.assertEqual(self.b.read("lanes/veri.txt"), "B değiştirdi\n")

    def test_commit_message_carries_the_station_code_and_no_person_identity(self):
        self.a.append("ct.md", "- kodlu")
        code, text = self.a.run("sync", env={"EES_STATION": "G-02"})
        self.assertEqual(code, 0, text)
        subject = self.a.git("log", "-1", "--format=%s", "--no-merges").strip()
        self.assertTrue(subject.startswith("kayıt: G-02 · "), subject)
        self.assertEqual(self.a.git("log", "-1", "--format=%an <%ae>").strip(), "ees-kayit-G-02 <ees-kayit@invalid>")
        self.a.append("ct.md", "- kodsuz")
        self.assertEqual(self.a.run("sync")[0], 0)
        self.assertTrue(self.a.git("log", "-1", "--format=%s").startswith("kayıt: ? · "))
        self.a.append("ct.md", "- yanlış kod")
        self.assertEqual(self.a.run("sync", "--station", "ad soyad")[0], 2)


class RefusalTests(SyncCase):
    def test_any_branch_but_records_or_a_detached_head_is_refused_by_every_command(self):
        for name in ("main", "master", "kayit-diger", "ayrik"):
            m = self.world.station(f"m-{name}", {"ct.md": "- x\n"})
            m.git("init", "-q")
            m.git("symbolic-ref", "HEAD", f"refs/heads/{name}")
            m.git("add", "--", "ct.md")
            m.git("commit", "-q", "-m", "x")
            m.git("remote", "add", "origin", str(self.world.remote))
            if name == "ayrik":
                m.git("checkout", "-q", "--detach")
            before = m.head()
            m.append("ct.md", "- y")
            for argv in (("sync",), ("status",), ("watch", "--max-rounds", "1", "--interval", "1"),
                         ("init", "--remote", str(self.world.remote))):
                code, text = m.run(*argv)
                self.assertEqual(code, 2, (name, argv, text))
                self.assertIn("RET · ", text)
            self.assertEqual(m.head(), before)
            self.assertFalse((m.folder / ".gitattributes").exists())
        self.assertEqual(self.world.remote_file("ct.md"), START["ct.md"])

    def test_missing_or_empty_paths_file_is_refused(self):
        missing = self.world.base / "yok" / "paths"
        code, text = self.world.tool("sync", "--paths", str(missing))
        self.assertEqual(code, 2, text)
        empty = self.world.base / "bos-paths"
        empty.write_text("\n  \n", encoding="utf-8")
        for command in ("sync", "status", "watch"):
            code, text = self.world.tool(command, "--paths", str(empty))
            self.assertEqual(code, 2, text)
        code, text = self.world.tool("init", "--remote", str(self.world.remote), "--paths", str(empty))
        self.assertEqual(code, 2, text)

    def test_default_paths_file_is_read_under_home_and_its_absence_refused(self):
        code, text = self.world.tool("sync")          # HOME is the fictional one: no ~/.config/ees/paths there
        self.assertEqual(code, 2, text)
        settings = self.world.home / ".config" / "ees"
        settings.mkdir(parents=True)
        (settings / "paths").write_text(f"{self.a.folder}\n", encoding="utf-8")
        code, text = self.world.tool("status")
        self.assertEqual(code, 0, text)

    def test_folder_inside_another_repository_is_refused(self):
        inner = self.a.folder / "lanes" / "ic"
        inner.mkdir()
        code, text = self.world.tool("status", "--record", str(inner))
        self.assertEqual(code, 2, text)
        code, text = self.world.tool("init", "--remote", str(self.world.remote), "--record", str(inner))
        self.assertEqual(code, 2, text)
        self.assertFalse((inner / ".git").exists())


class WatchTests(SyncCase):
    def test_watch_max_rounds_2_ends_after_two_rounds(self):
        self.a.append("ct.md", "- izlenen")
        code, text = self.a.run("watch", "--interval", "1", "--max-rounds", "2")
        self.assertEqual(code, 0, text)
        self.assertIn("tur 1 · ", text)
        self.assertIn("tur 2 · ", text)
        self.assertNotIn("tur 3", text)
        self.assertIn("- izlenen", self.world.remote_file("ct.md"))
        self.assertFalse((self.a.folder / ".git" / "ees-sync.lock").exists())

    def test_second_instance_exits_5_and_the_stop_file_ends_the_first(self):
        lock = self.a.folder / ".git" / "ees-sync.lock"
        first = subprocess.Popen([sys.executable, "-B", str(TOOL), "watch", "--paths", str(self.a.paths),
                                  "--interval", "1", "--max-rounds", "500", "--max-minutes", "3"],
                                 stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.STDOUT,
                                 env=self.world.env)
        try:
            for _ in range(300):
                if lock.exists():
                    break
                time.sleep(0.05)
            self.assertTrue(lock.exists())
            self.assertEqual(lock.read_text().strip(), str(first.pid))
            code, text = self.a.run("watch", "--interval", "1", "--max-rounds", "1")
            self.assertEqual(code, 5, text)
            code, text = self.a.run("sync")
            self.assertEqual(code, 5, text)
            code, text = self.a.run("status")
            self.assertIn("kilit çalışıyor", text)
            (self.a.folder / ".ees-sync-stop").write_text("", encoding="utf-8")
            output, _ = first.communicate(timeout=60)
        finally:
            if first.poll() is None:
                first.kill()            # only the child this test started, by its own handle
                first.communicate()
        self.assertEqual(first.returncode, 0, output)
        self.assertIn("durdurma dosyası görüldü", output.decode("utf-8", "replace"))
        self.assertFalse(lock.exists())

    def test_stale_lock_of_a_dead_pid_is_taken_over(self):
        dead = subprocess.Popen([sys.executable, "-c", "pass"])
        dead.wait(timeout=30)
        lock = self.a.folder / ".git" / "ees-sync.lock"
        lock.write_text(f"{dead.pid}\n", encoding="utf-8")
        code, text = self.a.run("watch", "--interval", "1", "--max-rounds", "1")
        self.assertEqual(code, 0, text)
        self.assertFalse(lock.exists())


class StatusTests(SyncCase):
    def test_status_prints_no_name_email_or_full_path(self):
        name, email = "Ornek Kullanici", "ornek.kullanici@example.test"
        self.a.git("config", "user.name", name)
        self.a.git("config", "user.email", email)
        self.a.append("ct.md", "- kişili kayıt")
        self.a.write("notlar.txt", "x\n")
        self.assertEqual(self.a.run("sync")[0], 0)
        self.a.append("ct.md", "- bekleyen")
        code, text = self.a.run("status")
        self.assertEqual(code, 0, text)
        self.assertIn("dal records", text)
        self.assertIn("bekleyen 1 dosya (izinsiz 1)", text)
        self.assertIn("son eşitleme 2", text)
        self.assertIn("kilit yok", text)
        for leak in (name, "Ornek", email, str(self.world.base), str(self.world.remote), str(self.a.folder)):
            self.assertNotIn(leak, text)
        moved = self.world.home / "kayitlar"
        os.rename(self.a.folder, moved)
        code, text = self.world.tool("status", "--record", str(moved))
        self.assertEqual(code, 0, text)
        self.assertIn("klasör ~/kayitlar", text)
        self.assertNotIn(str(self.world.base), text)


class CloneTests(SyncCase):
    def test_clone_into_an_empty_folder_takes_only_records_and_makes_the_empty_folders(self):
        self.assertEqual(self.b.read("ct.md"), START["ct.md"])
        self.assertEqual(self.b.read("lanes/mod-0001.md"), START["lanes/mod-0001.md"])
        self.assertEqual(self.b.git("symbolic-ref", "--short", "HEAD").strip(), "records")
        self.assertEqual(self.b.git("branch", "-r", "--format=%(refname:short)").split(), ["origin/records"])
        for name in ("lanes", "inboxes", "carry", "requests"):
            self.assertTrue((self.b.folder / name).is_dir(), name)
        self.assertEqual(self.b.git("status", "--porcelain"), "")

    def test_clone_into_a_missing_folder_sees_the_lines_of_a(self):
        self.a.append("ct.md", "- A yazdı")
        self.assertEqual(self.a.run("sync")[0], 0)
        target = self.world.base / "d" / "yeni-kayit"
        (self.world.base / "d").mkdir()
        code, text = self.world.tool("clone", "--remote", str(self.world.remote), "--record", str(target))
        self.assertEqual(code, 0, text)
        self.assertIn("- A yazdı\n", (target / "ct.md").read_text(encoding="utf-8"))
        self.assertTrue((target / "requests").is_dir())

    def test_clone_into_a_full_folder_is_refused_and_every_byte_stays(self):
        c = self.world.station("c", {"ct.md": "# kendi kaydım\n", "notlar.txt": "not\n"})
        before = snapshot(c.folder)
        code, text = c.run("clone", "--remote", str(self.world.remote))
        self.assertEqual(code, 2, text)
        self.assertEqual(snapshot(c.folder), before)
        self.assertFalse((c.folder / ".git").exists())

    def test_clone_from_a_remote_without_records_is_refused(self):
        empty = self.world.base / "bos-uzak.git"
        self.world.git(None, "init", "-q", "--bare", str(empty))
        c = self.world.station("c")
        code, text = c.run("clone", "--remote", str(empty))
        self.assertEqual(code, 2, text)
        self.assertFalse((c.folder / ".git").exists())


class FixRoundTests(SyncCase):
    def test_requests_folder_is_synced_and_appends_on_both_are_kept(self):
        self.a.write("requests/istek-1.md", "# istek\n")
        self.a.write("requests/istek-2.txt", "ortak\n")
        self.assertEqual(self.a.run("sync")[0], 0)
        self.assertEqual(self.b.run("sync")[0], 0)
        self.a.append("requests/istek-2.txt", "A")
        self.b.append("requests/istek-2.txt", "B")
        self.assertEqual(self.a.run("sync")[0], 0)
        code, text = self.b.run("sync")
        self.assertEqual(code, 0, text)
        self.assertEqual(sorted(self.b.read("requests/istek-2.txt").splitlines()), ["A", "B", "ortak"])
        self.assertIn("requests/istek-1.md", self.world.remote_names())

    def test_commits_and_merge_commits_carry_the_tool_identity_even_when_git_has_a_person(self):
        self.world.gitconfig.write_text(
            "[user]\n\tname = Ornek Kullanici\n\temail = ornek.kullanici@example.test\n"
            "[author]\n\tname = Ornek Yazar\n\temail = ornek.yazar@example.test\n"
            "[committer]\n\tname = Ornek Isleyen\n\temail = ornek.isleyen@example.test\n", encoding="utf-8")
        person = {"GIT_AUTHOR_NAME": "Ornek Ortam", "GIT_COMMITTER_EMAIL": "ornek.ortam@example.test"}
        self.a.append("ct.md", "- A")
        self.assertEqual(self.a.run("sync", "--station", "A-1", env=person)[0], 0)
        self.b.append("ct.md", "- B")
        code, text = self.b.run("sync", env=person)
        self.assertEqual(code, 0, text)
        self.assertEqual(self.b.git("rev-list", "--count", "--merges", "HEAD^!").strip(), "1")
        fmt = "--format=%an <%ae> | %cn <%ce>"
        self.assertEqual(self.b.git("log", "-1", fmt, "HEAD").strip(),
                         "ees-kayit-x <ees-kayit@invalid> | ees-kayit-x <ees-kayit@invalid>")
        self.assertEqual(self.b.git("log", "-1", fmt, "HEAD^1").strip(),
                         "ees-kayit-x <ees-kayit@invalid> | ees-kayit-x <ees-kayit@invalid>")
        self.assertEqual(self.b.git("log", "-1", fmt, "HEAD^2").strip(),
                         "ees-kayit-A-1 <ees-kayit@invalid> | ees-kayit-A-1 <ees-kayit@invalid>")
        every = self.world.git(None, "--git-dir", str(self.world.remote), "log", "records", "--format=%an%ae%cn%ce")
        self.assertNotIn("Ornek", every)
        self.assertNotIn("example.test", every)

    def test_lines_removed_or_changed_by_the_remote_are_reported_on_arrival(self):
        self.a.write("ct.md", "# kule kaydı DEĞİŞTİ\n")
        self.assertEqual(self.a.run("sync")[0], 0)
        code, text = self.b.run("sync")
        self.assertEqual(code, 0, text)
        self.assertIn("uzaktan 2 satır silindi/değişti", text)
        self.assertEqual(self.b.read("ct.md"), "# kule kaydı DEĞİŞTİ\n")
        self.a.append("ct.md", "- yalnız ekleme")
        self.assertEqual(self.a.run("sync")[0], 0)
        code, text = self.b.run("sync")
        self.assertEqual(code, 0, text)
        self.assertNotIn("silindi", text)

    def test_watch_runs_the_scan_before_every_send_and_stops_on_a_warning(self):
        before = self.world.remote_head()
        self.a.append("ct.md", "- izlenen ama taranan")
        scan = self.scan_script("print('added-lines-scan: 1 uyarı, 0 not')\n")
        code, text = self.a.run("watch", "--interval", "1", "--max-rounds", "3", "--scan", scan)
        self.assertEqual(code, 2, text)
        self.assertIn("tur 1 · RET · tarama geçmedi", text)
        self.assertNotIn("tur 2", text)
        self.assertEqual(self.world.remote_head(), before)
        clean = self.scan_script("print('added-lines-scan: 0 uyarı, 0 not')\n")
        code, text = self.a.run("watch", "--interval", "1", "--max-rounds", "1", "--scan", clean)
        self.assertEqual(code, 0, text)
        self.assertIn("- izlenen ama taranan", self.world.remote_file("ct.md"))


def alive(pid):
    try:
        os.kill(pid, 0)          # signal 0: a question only
    except ProcessLookupError:
        return False
    except PermissionError:
        return True
    return True


@unittest.skipIf(os.name == "nt", "the hook is a POSIX shell script")
class SecondRoundTests(SyncCase):
    def reject_pushes(self, accepted_after):
        """A pre-receive hook on the bare remote that refuses the first `accepted_after` pushes."""
        counter = self.world.base / "kanca-sayac"
        hook = self.world.remote / "hooks" / "pre-receive"
        hook.write_text(f"#!/bin/sh\nc={shlex.quote(str(counter))}\nn=0\n[ -f \"$c\" ] && n=$(cat \"$c\")\n"
                        "echo $((n + 1)) > \"$c\"\n"
                        f"[ \"$n\" -ge {accepted_after} ] && exit 0\necho kanca-ret >&2\nexit 1\n", encoding="utf-8")
        hook.chmod(0o755)
        return counter

    def test_a_push_refused_once_by_the_remote_is_retried_and_sent(self):
        counter = self.reject_pushes(1)
        self.a.append("ct.md", "- kancadan geçen")
        code, text = self.a.run("sync")
        self.assertEqual(code, 0, text)
        self.assertEqual(counter.read_text().strip(), "2")
        self.assertIn("- kancadan geçen", self.world.remote_file("ct.md"))

    def test_a_remote_that_refuses_every_push_gets_three_attempts_then_exit_3_without_saying_no_network(self):
        counter = self.reject_pushes(99)
        before = self.world.remote_head()
        self.a.append("ct.md", "- hep reddedilen")
        code, text = self.a.run("sync")
        self.assertEqual(code, 3, text)
        self.assertEqual(counter.read_text().strip(), "3")
        self.assertIn("uzak ulaşılabilir ama gönderme 3 kez reddedildi", text)
        self.assertNotIn("ağ yok", text)
        self.assertEqual(self.world.remote_head(), before)
        self.assertEqual(self.a.git("status", "--porcelain"), "")
        self.assertIn("- hep reddedilen", self.a.git("show", "HEAD:ct.md"))

    def test_an_unallowed_file_staged_by_hand_stops_sync_and_watch_and_enters_no_commit(self):
        self.a.write("gizli.txt", "gizli\n")
        self.a.git("add", "--", "gizli.txt")
        self.a.append("ct.md", "- yanında satır")
        before = self.a.head()
        remote_before = self.world.remote_head()
        code, text = self.a.run("sync")
        self.assertEqual(code, 2, text)
        self.assertIn("sahnede 1 izinsiz dosya", text)
        code, text = self.a.run("watch", "--interval", "1", "--max-rounds", "3")
        self.assertEqual(code, 2, text)
        self.assertIn("tur 1 · RET · sahnede 1 izinsiz dosya", text)
        self.assertNotIn("tur 2", text)
        self.assertEqual(self.a.head(), before)
        self.assertNotIn("gizli.txt", self.a.git("ls-tree", "-r", "--name-only", "HEAD").split())
        self.assertEqual(self.world.remote_head(), remote_before)
        self.assertNotIn("gizli.txt", self.world.remote_names())

    def test_a_remote_records_from_another_root_is_not_merged_nor_sent_and_files_stay(self):
        stranger = self.world.station("x", {"ct.md": "# yabancı kayıt\n"})
        foreign = self.world.base / "yabanci.git"
        self.world.git(None, "init", "-q", "--bare", str(foreign))
        self.assertEqual(stranger.run("init", "--remote", str(foreign))[0], 0)
        foreign_head = self.world.git(None, "--git-dir", str(foreign), "rev-parse", "records").strip()
        self.a.git("remote", "set-url", "origin", str(foreign))
        self.a.append("ct.md", "- A satırı")
        before = snapshot(self.a.folder, skip_git=True)
        code, text = self.a.run("sync")
        self.assertEqual(code, 2, text)
        self.assertIn("başka bir kökten", text)
        self.assertEqual(snapshot(self.a.folder, skip_git=True), before)
        self.assertEqual(self.world.git(None, "--git-dir", str(foreign), "rev-parse", "records").strip(), foreign_head)
        self.assertEqual(self.a.git("rev-parse", "--verify", "--quiet", "MERGE_HEAD", check=False), "")
        self.assertEqual(self.a.git("rev-list", "--count", "--merges", "HEAD").strip(), "0")

    def test_watch_ends_cleanly_when_max_minutes_runs_out(self):
        started = time.monotonic()
        code, text = self.a.run("watch", "--interval", "1", "--max-minutes", "0.03")
        self.assertEqual(code, 0, text)
        self.assertIn("süre doldu; izleme bitti", text)
        self.assertIn("tur 1 · ", text)
        self.assertLess(time.monotonic() - started, 60)
        self.assertFalse((self.a.folder / ".git" / "ees-sync.lock").exists())
        code, text = self.a.run("watch", "--max-minutes", "0.001")
        self.assertEqual(code, 2, text)

    def test_a_scan_that_times_out_sends_nothing_exit_2_and_leaves_no_process(self):
        spec = importlib.util.spec_from_file_location("ees_record_sync_under_test", TOOL)
        tool = importlib.util.module_from_spec(spec)
        spec.loader.exec_module(tool)
        pids = self.world.base / "tarama-pid"
        scan = self.scan_script(
            "import os, subprocess, sys, time\n"
            "child = subprocess.Popen([sys.executable, '-c', 'import time; time.sleep(40)'])\n"
            f"open({str(pids)!r}, 'w').write('%d %d' % (os.getpid(), child.pid))\n"
            "time.sleep(15)\n"
            "print('added-lines-scan: 0 uyarı, 0 not')\n")
        before = self.world.remote_head()
        self.a.append("ct.md", "- taraması uzun süren")
        out = io.StringIO()
        started = time.monotonic()
        with unittest.mock.patch.dict(os.environ, self.world.env, clear=True), \
                unittest.mock.patch.object(tool, "SCAN_TIMEOUT", 3):
            code = tool.main(["sync", "--paths", str(self.a.paths), "--scan", scan], out)
        self.assertEqual(code, 2, out.getvalue())
        self.assertIn("tarama zaman aşımına uğradı", out.getvalue())
        self.assertLess(time.monotonic() - started, 10)      # the command and its child were ended, not waited for
        self.assertEqual(self.world.remote_head(), before)
        self.assertTrue(pids.exists())
        started_pids = [int(value) for value in pids.read_text().split()]
        for _ in range(50):
            if not any(alive(pid) for pid in started_pids):
                break
            time.sleep(0.1)
        self.assertFalse(any(alive(pid) for pid in started_pids), started_pids)


if __name__ == "__main__":
    unittest.main()
