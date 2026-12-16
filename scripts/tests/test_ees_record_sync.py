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
import shutil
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

    def git(self, folder, *args, check=True, data=None):
        command = ["git", "-c", "user.name=test", "-c", "user.email=test@invalid"]
        if folder is not None:
            command += ["-C", str(folder)]
        done = subprocess.run(command + list(args), input=data, stdin=None if data is not None else subprocess.DEVNULL,
                              stdout=subprocess.PIPE, stderr=subprocess.PIPE, env=self.env, timeout=GIT_TIMEOUT)
        if check and done.returncode != 0:
            raise AssertionError(f"git {args[0]} failed: {done.stderr.decode('utf-8', 'replace')}")
        return done.stdout.decode("utf-8", "replace")

    def remote_file(self, name):
        return self.git(None, "--git-dir", str(self.remote), "show", f"refs/heads/records:{name}", check=False)

    def remote_names(self):
        return self.git(None, "--git-dir", str(self.remote), "ls-tree", "-r", "--name-only",
                        "refs/heads/records").split()

    def remote_head(self):
        return self.git(None, "--git-dir", str(self.remote), "rev-parse", "refs/heads/records").strip()

    def station(self, name, files=None):
        return Station(self, name, files or {})

    def tool(self, *argv, env=None, cwd=None):
        merged = dict(self.env, **(env or {}))
        done = subprocess.run([sys.executable, "-B", str(TOOL), *argv], stdin=subprocess.DEVNULL, cwd=cwd,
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

    def run(self, command, *extra, env=None, cwd=None):
        return self.world.tool(command, "--paths", str(self.paths), *extra, env=env, cwd=cwd)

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
                "--base refs/remotes/origin/records --head HEAD")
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
        self.assertEqual(os.listdir(c.folder), [".git"])          # the tool deletes nothing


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


ATTRIBUTES = "*.md merge=union\ncarry/* merge=union\nrequests/* merge=union\n"


class Hostile:
    """X: a raw git copy of the remote that writes any tree it likes (with plumbing, so modes, links and names the
    file system could not hold are possible) and pushes it. Its targets are always inside the test's folder."""

    def __init__(self, world):
        self.world = world
        self.folder = world.base / "x-dusman"
        world.git(None, "clone", "-q", "--no-checkout", "--branch", "records", str(world.remote), str(self.folder))
        world.git(self.folder, "read-tree", "HEAD")

    def put(self, path, content, mode="100644"):
        blob = self.world.git(self.folder, "hash-object", "-w", "--stdin", data=content.encode("utf-8")).strip()
        self.put_raw(path, blob, mode)

    def put_raw(self, path, object_id, mode):
        self.world.git(self.folder, "update-index", "-z", "--index-info",
                       data=f"{mode} {object_id}\t{path}\0".encode("utf-8"))

    def remove(self, path):
        self.world.git(self.folder, "update-index", "--force-remove", "--", path)

    def push(self):
        tree = self.world.git(self.folder, "write-tree").strip()
        commit = self.world.git(self.folder, "commit-tree", tree, "-p", "HEAD", "-m", "dusman").strip()
        self.world.git(self.folder, "push", "-q", "origin", f"{commit}:refs/heads/records")


@unittest.skipIf(os.name == "nt", "links and the hook are POSIX")
class HostileRemoteTests(SyncCase):
    """T1: what X pushes never makes B write outside its record folder, lose a line, or merge; clone neither."""

    def setUp(self):
        super().setUp()
        self.dis = self.world.base / "dis"
        self.dis.mkdir()
        (self.dis / "hedef.md").write_text("dış dosya\n", encoding="utf-8")
        self.x = Hostile(self.world)

    def assert_refused(self, kind, clone_refused=True):
        self.x.push()
        before_head = self.b.head()
        before_files = snapshot(self.b.folder, skip_git=True)
        outside = snapshot(self.dis)
        remote_before = self.world.remote_head()
        for attempt in (1, 2):                      # the next sync refuses too: nothing heals by itself
            code, text = self.b.run("sync")
            self.assertEqual(code, 2, (attempt, text))
            self.assertIn(f"gelen kayıtta {kind}", text)
            self.assertEqual(self.b.head(), before_head)
            self.assertEqual(snapshot(self.b.folder, skip_git=True), before_files)
            self.assertEqual(snapshot(self.dis), outside)
            self.assertEqual(self.world.remote_head(), remote_before)
        c = self.world.station("c-klon")
        code, text = c.run("clone", "--remote", str(self.world.remote))
        if clone_refused:
            self.assertEqual(code, 2, text)
            self.assertIn("dosyalar açılmadı", text)
            self.assertEqual(os.listdir(c.folder), [".git"])
        else:                      # a deletion has no common ancestor to be seen against on a first clone
            self.assertEqual(code, 0, text)
        self.assertEqual(snapshot(self.dis), outside)

    def test_link_to_a_file_outside_is_refused(self):
        self.x.put("lanes/mod-0002.md", str(self.dis / "hedef.md"), "120000")
        self.assert_refused("dosya kipi ya da türü")

    def test_folder_replaced_by_a_link_outside_is_refused(self):
        self.x.remove("inboxes/g-01.md")
        self.x.put("inboxes", str(self.dis), "120000")
        self.assert_refused("izinsiz yol")

    def test_path_outside_the_list_is_refused(self):
        self.x.put("scripts/x.py", "print('uzaktan')\n")
        self.assert_refused("izinsiz yol")

    def test_gitignore_is_refused(self):
        self.x.put(".gitignore", "lanes/\n")
        self.assert_refused("izinsiz yol")

    def test_nested_gitattributes_is_refused(self):
        self.x.put("lanes/.gitattributes", "*.md -merge\n")
        self.assert_refused("nokta ile başlayan ad")

    def test_ds_store_from_the_remote_is_refused(self):
        self.x.put("lanes/.DS_Store", "\x00\x00\x00\x01Bud1")
        self.assert_refused("nokta ile başlayan ad")

    def test_case_twin_is_refused(self):
        self.x.put("lanes/MOD-0001.md", "# büyük harfli eş\n")
        self.assert_refused("harf/Unicode eşi ad")

    def test_unicode_twin_is_refused(self):
        self.x.put("lanes/\u00e7.md", "- birleşik\n")
        self.x.put("lanes/c\u0327.md", "- ayrışık\n")
        self.assert_refused("harf/Unicode eşi ad")

    def test_executable_mode_is_refused(self):
        self.x.put("lanes/calis.md", "#!/bin/sh\n", "100755")
        self.assert_refused("dosya kipi ya da türü")

    def test_submodule_is_refused(self):
        self.x.put_raw("lanes/alt", self.world.remote_head(), "160000")
        self.assert_refused("dosya kipi ya da türü")

    def test_deleted_record_file_is_refused(self):
        self.x.remove("lanes/mod-0001.md")
        self.assert_refused("silinmiş kayıt dosyası", clone_refused=False)

    def test_gitattributes_with_minus_diff_is_refused(self):
        self.x.put(".gitattributes", ATTRIBUTES + "*.md -diff\n")
        self.assert_refused(".gitattributes içeriği")


class RefNameTests(SyncCase):
    """T2: refs are written in full; a tag named records or origin/records changes nothing."""

    def test_a_remote_tag_named_records_does_not_block_the_push(self):
        self.world.git(None, "--git-dir", str(self.world.remote), "tag", "records", "refs/heads/records")
        self.a.append("ct.md", "- etiket varken")
        code, text = self.a.run("sync")
        self.assertEqual(code, 0, text)
        self.assertIn("- etiket varken", self.world.remote_file("ct.md"))
        self.assertEqual(self.b.run("sync")[0], 0)
        self.assertIn("- etiket varken", self.b.read("ct.md"))

    def test_a_local_tag_named_origin_records_is_neither_merged_nor_sent(self):
        foreign_ct = START["ct.md"] + "- yabancı dal satırı\n"
        blob = self.world.git(self.a.folder, "hash-object", "-w", "--stdin", data=foreign_ct.encode("utf-8")).strip()
        rows = []
        for row in self.a.git("ls-tree", "HEAD").splitlines():
            meta, name = row.split("\t", 1)
            rows.append(f"100644 blob {blob}\t{name}" if name == "ct.md" else row)
        tree = self.world.git(self.a.folder, "mktree", data=("\n".join(rows) + "\n").encode("utf-8")).strip()
        other = self.a.git("commit-tree", tree, "-p", "HEAD", "-m", "baska dal").strip()
        self.a.git("tag", "origin/records", other)
        self.b.append("ct.md", "- B satırı")             # the remote moves on, so that A really merges
        self.assertEqual(self.b.run("sync")[0], 0)
        self.a.append("ct.md", "- A kendi satırı")
        code, text = self.a.run("sync")
        self.assertEqual(code, 0, text)
        self.assertIn("- A kendi satırı", self.world.remote_file("ct.md"))
        self.assertNotIn("yabancı dal satırı", self.world.remote_file("ct.md"))
        self.assertNotIn("yabancı dal satırı", self.a.read("ct.md"))
        self.assertIn("- B satırı", self.a.read("ct.md"))


class GlobalSettingTests(SyncCase):
    """T3: signing, tag following, a global ignore file and global hooks of the person do not come through."""

    def test_signing_tags_ignore_file_and_hooks_of_the_global_setting_are_switched_off(self):
        marks = self.world.base / "isaretler"
        marks.mkdir()
        gpg = self.world.base / "sahte-gpg.sh"
        gpg.write_text(f"#!/bin/sh\necho imza > {shlex.quote(str(marks / 'gpg'))}\nexit 1\n", encoding="utf-8")
        gpg.chmod(0o755)
        hooks = self.world.base / "kancalar"
        hooks.mkdir()
        for name in ("pre-commit", "commit-msg", "post-commit", "pre-push", "post-merge"):
            (hooks / name).write_text(f"#!/bin/sh\necho {name} > {shlex.quote(str(marks / name))}\n",
                                      encoding="utf-8")
            (hooks / name).chmod(0o755)
        excludes = self.world.base / "dislama"
        excludes.write_text("carry/\n", encoding="utf-8")
        self.b.append("ct.md", "- B önce")              # so that A makes a merge commit too
        self.assertEqual(self.b.run("sync")[0], 0)
        self.a.git("tag", "-a", "v-yerel", "-m", "yerel etiket")
        self.world.gitconfig.write_text(
            f"[commit]\n\tgpgSign = true\n[gpg]\n\tprogram = {gpg}\n[push]\n\tfollowTags = true\n"
            f"[core]\n\texcludesFile = {excludes}\n\thooksPath = {hooks}\n", encoding="utf-8")
        self.a.write("carry/yeni.txt", "taşınan\n")
        self.a.append("ct.md", "- A sonra")
        code, text = self.a.run("sync")
        self.assertEqual(code, 0, text)
        self.assertEqual(os.listdir(marks), [])
        self.assertIn("carry/yeni.txt", self.world.remote_names())
        self.assertEqual(self.world.git(None, "--git-dir", str(self.world.remote), "tag", "-l"), "")
        commits = self.world.git(None, "--git-dir", str(self.world.remote), "rev-list", "refs/heads/records").split()
        self.assertGreater(len(commits), 2)
        for commit in commits:
            body = self.world.git(None, "--git-dir", str(self.world.remote), "cat-file", "commit", commit)
            self.assertNotIn("gpgsig", body)


class LineCountTests(SyncCase):
    """T4: lines are counted as text even in a file git would call binary."""

    def test_a_line_removed_from_a_binary_looking_file_is_counted(self):
        (self.a.folder / "carry" / "ikili.bin").write_bytes(b"\x00ikili\nsatir 2\n")
        self.assertEqual(self.a.run("sync")[0], 0)
        (self.a.folder / "carry" / "ikili.bin").write_bytes(b"\x00ikili\n")
        code, text = self.a.run("sync")
        self.assertEqual(code, 0, text)
        self.assertIn("uyarı · 1 satır silindi/değişti", text)


class ScanCommandTests(SyncCase):
    """T5: the scan command can run nothing that lies in the record folder."""

    def test_relative_or_inside_paths_and_dash_m_are_refused_and_nothing_runs(self):
        mark = self.world.base / "tarama-calisti"
        body = f"open({str(mark)!r}, 'a').write('x')\nprint('added-lines-scan: 0 uyarı, 0 not')\n"
        self.a.write("tara.py", body)
        (self.a.folder / "tara.py").chmod(0o755)
        python = shlex.quote(sys.executable)
        before = self.world.remote_head()
        self.a.append("ct.md", "- taranacak")
        for command in (f"{python} -B tara.py", f"{python} -B {shlex.quote(str(self.a.folder / 'tara.py'))}",
                        f"{python} -m tara", f"{python} -Bm tara", "./tara.py",
                        f"{python} -B {shlex.quote(str(self.world.base / 'yok.py'))} --dosya=tara.py"):
            code, text = self.a.run("sync", "--scan", command)
            self.assertEqual(code, 2, (command, text))
            self.assertIn("tarama komutunda kayıt klasörü içi ya da göreli yol", text)
            self.assertFalse(mark.exists(), command)
            self.assertEqual(self.world.remote_head(), before)
        outside = self.world.base / "dis-tara.py"
        outside.write_text(body, encoding="utf-8")
        code, text = self.a.run("sync", "--scan", f"{python} -B {shlex.quote(str(outside))} "
                                                  "--base refs/remotes/origin/records --head HEAD")
        self.assertEqual(code, 0, text)
        self.assertTrue(mark.exists())
        self.assertIn("- taranacak", self.world.remote_file("ct.md"))


LOCK_WORKER = r"""
import importlib.util, os, sys, time
spec = importlib.util.spec_from_file_location("ees_record_sync_lock", sys.argv[1])
tool = importlib.util.module_from_spec(spec)
spec.loader.exec_module(tool)
lock = tool.Lock(sys.argv[2])
for _ in range(2000):
    if os.path.exists(sys.argv[3]):
        break
    time.sleep(0.005)
won = lock.acquire()
print("won" if won else "busy", flush=True)
if won:
    time.sleep(1.5)
    lock.release()
"""


class LockRaceTests(SyncCase):
    """T6: eight processes on one stale lock: exactly one takes it."""

    def test_eight_concurrent_takeovers_of_a_stale_lock_have_exactly_one_winner(self):
        dead = subprocess.Popen([sys.executable, "-c", "pass"])
        dead.wait(timeout=30)
        lock = self.a.folder / ".git" / "ees-sync.lock"
        go = self.world.base / "basla"
        for round_number in range(10):
            lock.write_text(f"{dead.pid}\n", encoding="utf-8")
            if go.exists():
                go.unlink()
            workers = [subprocess.Popen([sys.executable, "-B", "-c", LOCK_WORKER, str(TOOL), str(self.a.folder),
                                         str(go)], stdin=subprocess.DEVNULL, stdout=subprocess.PIPE,
                                        stderr=subprocess.STDOUT, env=self.world.env) for _ in range(8)]
            try:
                time.sleep(1.5)                          # every worker has loaded the tool and waits
                go.write_text("", encoding="utf-8")
                results = [worker.communicate(timeout=60)[0].decode("utf-8", "replace").strip()
                           for worker in workers]
            finally:
                for worker in workers:
                    if worker.poll() is None:
                        worker.kill()                    # only the children this test started
                        worker.communicate()
            self.assertEqual(results.count("won"), 1, (round_number, results))
            self.assertEqual(results.count("busy"), 7, (round_number, results))
            self.assertFalse(lock.exists())
            self.assertEqual([name for name in os.listdir(lock.parent) if name.startswith("ees-sync.lock.")], [])


@unittest.skipIf(os.name == "nt", "links are POSIX")
class LocalShapeTests(SyncCase):
    """T7: a link, a hidden file or a deleted record file in this computer's folder is not sent."""

    def assert_local_refused(self, kind):
        before_head = self.a.head()
        remote_before = self.world.remote_head()
        code, text = self.a.run("sync")
        self.assertEqual(code, 2, text)
        self.assertIn(f"kayıt klasöründe {kind}", text)
        self.assertEqual(self.a.head(), before_head)
        self.assertEqual(self.world.remote_head(), remote_before)

    def test_a_link_in_an_allowed_folder_is_refused(self):
        target = self.world.base / "dis-hedef.md"
        target.write_text("dış\n", encoding="utf-8")
        os.symlink(target, self.a.folder / "lanes" / "bag.md")
        self.a.append("ct.md", "- yanında")
        self.assert_local_refused("dosya kipi ya da türü")
        self.assertNotIn("lanes/bag.md", self.world.remote_names())

    def test_a_deleted_record_file_is_refused(self):
        os.remove(self.a.folder / "lanes" / "mod-0001.md")
        self.assert_local_refused("silinmiş kayıt dosyası")
        self.assertIn("lanes/mod-0001.md", self.world.remote_names())

    def test_a_hidden_file_in_an_allowed_folder_is_refused(self):
        self.a.write("lanes/.gizli", "x\n")
        self.assert_local_refused("nokta ile başlayan ad")

    def test_regular_ds_store_files_are_skipped_locally_and_never_sent(self):
        (self.a.folder / "lanes" / ".DS_Store").write_bytes(b"\x00\x00\x00\x01Bud1")
        (self.a.folder / ".DS_Store").write_bytes(b"\x00\x00\x00\x01Bud1")
        self.a.append("ct.md", "- Finder açıkken")
        code, text = self.a.run("sync")
        self.assertEqual(code, 0, text)
        self.assertIn("not · 2 işletim sistemi dosyası atlandı", text)
        self.assertNotIn(".DS_Store", text)
        self.assertIn("- Finder açıkken", self.world.remote_file("ct.md"))
        self.assertEqual([name for name in self.world.remote_names() if ".DS_Store" in name], [])
        self.assertNotIn(".DS_Store", self.a.git("ls-files"))

    def test_a_ds_store_that_is_a_link_or_a_folder_is_refused(self):
        target = self.world.base / "dis-hedef"
        target.write_text("dış\n", encoding="utf-8")
        os.symlink(target, self.a.folder / "lanes" / ".DS_Store")
        self.a.append("ct.md", "- yanında")
        self.assert_local_refused("dosya kipi ya da türü")
        os.remove(self.a.folder / "lanes" / ".DS_Store")
        (self.a.folder / "lanes" / ".DS_Store").mkdir()
        self.assert_local_refused("dosya kipi ya da türü")
        self.assertEqual([name for name in self.world.remote_names() if ".DS_Store" in name], [])

    def test_a_changed_gitattributes_is_refused(self):
        self.a.write(".gitattributes", ATTRIBUTES + "*.md -diff\n")
        self.assert_local_refused(".gitattributes içeriği")


class CloneResumeTests(SyncCase):
    def test_a_clone_that_found_no_network_can_be_run_again(self):
        hidden = self.world.base / "uzak-gizli.git"
        os.rename(self.world.remote, hidden)
        c = self.world.station("c")
        code, text = c.run("clone", "--remote", str(self.world.remote))
        self.assertEqual(code, 3, text)
        self.assertEqual(os.listdir(c.folder), [".git"])
        os.rename(hidden, self.world.remote)
        code, text = c.run("clone", "--remote", str(self.world.remote))
        self.assertEqual(code, 0, text)
        self.assertEqual(c.read("ct.md"), START["ct.md"])


def mark_script(world, mark, name="isaret.sh"):
    """A program that only leaves a mark (inside the test's folder) when something runs it."""
    script = world.base / name
    script.write_text(f"#!/bin/sh\necho calisti >> {shlex.quote(str(mark))}\nexit 1\n", encoding="utf-8")
    script.chmod(0o755)
    return script


@unittest.skipIf(os.name == "nt", "the forms use POSIX programs")
class ScanInterpreterTests(SyncCase):
    """S10: the scan program is a Python interpreter with harmless flags and an absolute script outside the record;
    code that came from the remote into the record folder never runs."""

    def setUp(self):
        super().setUp()
        self.mark = self.world.base / "uzak-kod-calisti"
        self.a.write("lanes/x.py", f"open({str(self.mark)!r}, 'a').write('x')\n"
                                   "print('added-lines-scan: 0 uyarı, 0 not')\n")
        self.assertEqual(self.a.run("sync")[0], 0)
        self.assertEqual(self.b.run("sync")[0], 0)
        self.assertTrue((self.b.folder / "lanes" / "x.py").exists())      # the remote's code is in B's record
        self.ok_script = self.world.base / "dis-tara.py"
        self.ok_script.write_text("print('added-lines-scan: 0 uyarı, 0 not')\n", encoding="utf-8")

    def test_the_auditors_forms_and_bad_script_paths_are_refused_and_run_nothing(self):
        python = shlex.quote(sys.executable)
        env, xargs, find = (shutil.which(name, path="/usr/bin:/bin") for name in ("env", "xargs", "find"))
        forms = [
            (f"{env} -S {shlex.quote('python3 -B -m lanes.x')}", "program"),
            (f"{python} -mlanes.x", "bayrak"),
            (f"{env} python3 -m lanes.x", "program"),
            (f"/bin/sh -c {shlex.quote('python3 -m lanes.x')}", "program"),
            (f"{python} -I -m lanes.x", "bayrak"),
            (f"{xargs} python3 -m lanes.x", "program"),
            (f"{find} . -name x.py -exec python3 -m lanes.x ;", "program"),
            (f"{python} -B lanes/x.py", "betik yolu"),
            (f"{python} -B {shlex.quote(str(self.b.folder / 'lanes' / 'x.py'))}", "betik yolu"),
            (f"{python} -B {shlex.quote(str(self.ok_script))} {shlex.quote('--base=a b')}", "boşluk"),
        ]
        before = self.world.remote_head()
        self.b.append("ct.md", "- taranacak")
        for command, kind in forms:
            code, text = self.b.run("sync", "--scan", command)
            self.assertEqual(code, 2, (command, text))
            self.assertIn("tarama komutunda kayıt klasörü içi ya da göreli yol", text)
            self.assertIn(f"neden türü: {kind}", text, command)
            self.assertFalse(self.mark.exists(), command)
            self.assertEqual(self.world.remote_head(), before)

    def test_pythonpath_into_the_record_folder_loads_nothing_from_it(self):
        importer = self.world.base / "dis-ice-aktaran.py"
        importer.write_text("try:\n    import x\nexcept ImportError:\n    pass\n"
                            "print('added-lines-scan: 0 uyarı, 0 not')\n", encoding="utf-8")
        self.b.append("ct.md", "- yollu ortam")
        code, text = self.b.run("sync", "--scan", f"{shlex.quote(sys.executable)} -B {shlex.quote(str(importer))}",
                                env={"PYTHONPATH": str(self.b.folder / "lanes")})
        self.assertEqual(code, 0, text)
        self.assertFalse(self.mark.exists())
        self.assertIn("- yollu ortam", self.world.remote_file("ct.md"))

    def test_the_default_scan_command_and_its_names_file_form_pass(self):
        names = self.world.base / "adlar.txt"
        names.write_text("Kurgu Adsoyad\n", encoding="utf-8")
        base = (f"{shlex.quote(sys.executable)} -B {shlex.quote(str(SCANNER))} "
                "--base refs/remotes/origin/records --head HEAD")
        for number, command in enumerate((base, f"{base} --names-file {shlex.quote(str(names))}")):
            self.b.append("ct.md", f"- geçerli biçim {number}")
            code, text = self.b.run("sync", "--scan", command)
            self.assertEqual(code, 0, (command, text))
            self.assertIn(f"- geçerli biçim {number}", self.world.remote_file("ct.md"))
        self.assertFalse(self.mark.exists())


@unittest.skipIf(os.name == "nt", "the planted programs are POSIX shell scripts")
class HalfCloneTests(SyncCase):
    """S11: a `.git` left by an earlier clone is looked at before git runs in it."""

    def half_clone(self):
        hidden = self.world.base / "uzak-gizli.git"
        os.rename(self.world.remote, hidden)
        c = self.world.station("c")
        code, text = c.run("clone", "--remote", str(self.world.remote))
        os.rename(hidden, self.world.remote)
        self.assertEqual(code, 3, text)
        self.assertEqual(os.listdir(c.folder), [".git"])
        return c

    def assert_not_reused(self, c, mark):
        code, text = c.run("clone", "--remote", str(self.world.remote))
        self.assertEqual(code, 2, text)
        self.assertIn("yarım kopyanın içi beklenen gibi değil", text)
        self.assertFalse(mark.exists())
        self.assertEqual(os.listdir(c.folder), [".git"])

    def test_an_upload_pack_program_left_in_the_config_does_not_run(self):
        c = self.half_clone()
        mark = self.world.base / "uploadpack-calisti"
        script = mark_script(self.world, mark)
        self.world.git(None, "config", "--file", str(c.folder / ".git" / "config"), "remote.origin.uploadpack",
                       str(script))
        self.assert_not_reused(c, mark)

    def test_a_smudge_filter_with_info_attributes_does_not_run(self):
        c = self.half_clone()
        mark = self.world.base / "smudge-calisti"
        script = mark_script(self.world, mark)
        self.world.git(None, "config", "--file", str(c.folder / ".git" / "config"), "filter.x.smudge", str(script))
        (c.folder / ".git" / "info").mkdir(exist_ok=True)
        (c.folder / ".git" / "info" / "attributes").write_text("* filter=x\n", encoding="utf-8")
        self.assert_not_reused(c, mark)

    def test_a_hook_left_in_the_half_copy_is_refused(self):
        c = self.half_clone()
        mark = self.world.base / "kanca-calisti"
        hook = c.folder / ".git" / "hooks" / "post-checkout"
        hook.write_text(f"#!/bin/sh\necho x > {shlex.quote(str(mark))}\n", encoding="utf-8")
        hook.chmod(0o755)
        self.assert_not_reused(c, mark)


@unittest.skipIf(os.name == "nt", "the merge driver is a POSIX shell script")
class GlobalMergeDriverTests(SyncCase):
    """S12: a merge driver in the person's global setting does not run in a merge."""

    def test_a_global_union_driver_does_not_run_and_both_lines_are_kept(self):
        mark = self.world.base / "surucu-calisti"
        script = mark_script(self.world, mark)
        self.world.gitconfig.write_text(f'[merge "union"]\n\tdriver = {script} %A %O %B\n', encoding="utf-8")
        self.a.append("ct.md", "- A satırı")
        self.b.append("ct.md", "- B satırı")
        self.assertEqual(self.a.run("sync")[0], 0)
        code, text = self.b.run("sync")
        self.assertEqual(code, 0, text)
        self.assertEqual(self.b.git("rev-list", "--count", "--merges", "HEAD^!").strip(), "1")
        self.assertFalse(mark.exists())
        lines = self.b.read("ct.md").splitlines()
        self.assertEqual((lines.count("- A satırı"), lines.count("- B satırı")), (1, 1))


class HardLinkTests(SyncCase):
    """S13: a record file with more than one name is refused."""

    def test_a_hard_link_to_a_file_outside_the_record_is_refused(self):
        outside = self.world.base / "dis-sert.md"
        outside.write_text("dış içerik\n", encoding="utf-8")
        try:
            os.link(outside, self.a.folder / "lanes" / "mod-0009.md")
        except OSError:
            self.skipTest("bu dosya sistemi sert bağ kuramıyor")
        before_head = self.a.head()
        before_remote = self.world.remote_head()
        self.a.append("ct.md", "- yanında")
        code, text = self.a.run("sync")
        self.assertEqual(code, 2, text)
        self.assertIn("birden çok ada bağlı dosya: 1 yol", text)
        self.assertEqual(self.a.head(), before_head)
        self.assertEqual(self.world.remote_head(), before_remote)
        self.assertNotIn("lanes/mod-0009.md", self.world.remote_names())
        self.assertEqual(outside.read_text(encoding="utf-8"), "dış içerik\n")


class GuardsWithoutTestTests(SyncCase):
    """S14: four rules that had no test of their own, and init run again."""

    def test_an_executable_record_file_goes_out_as_100644_and_the_next_sync_passes(self):
        self.a.write("lanes/calis.md", "- çalıştırılabilir kipte\n")
        (self.a.folder / "lanes" / "calis.md").chmod(0o755)
        code, text = self.a.run("sync")
        self.assertEqual(code, 0, text)
        row = self.world.git(None, "--git-dir", str(self.world.remote), "ls-tree", "refs/heads/records",
                             "lanes/calis.md")
        self.assertTrue(row.startswith("100644 "), row)
        self.a.append("lanes/calis.md", "- ikinci")
        code, text = self.a.run("sync")
        self.assertEqual(code, 0, text)
        self.assertIn("- ikinci", self.world.remote_file("lanes/calis.md"))

    def test_repository_settings_broken_by_hand_are_restored_by_sync(self):
        self.a.git("config", "--local", "core.symlinks", "true")
        self.a.git("config", "--local", "--unset", "core.protectHFS")
        self.a.git("config", "--local", "core.protectNTFS", "false")
        self.a.git("config", "--local", "--unset", "remote.origin.tagOpt")
        self.a.git("config", "--local", "--replace-all", "remote.origin.fetch", "+refs/heads/*:refs/remotes/origin/*")
        self.a.append("ct.md", "- ayar onarımı")
        code, text = self.a.run("sync")
        self.assertEqual(code, 0, text)
        expected = {"core.symlinks": "false", "core.protectHFS": "true", "core.protectNTFS": "true",
                    "remote.origin.tagOpt": "--no-tags",
                    "remote.origin.fetch": "+refs/heads/records:refs/remotes/origin/records"}
        for key, value in expected.items():
            self.assertEqual(self.a.git("config", "--local", "--get-all", key).splitlines(), [value], key)

    @unittest.skipIf(os.name == "nt", "the fake interpreter is a POSIX shell script")
    def test_a_python3_on_a_relative_path_entry_is_never_used(self):
        mark = self.world.base / "sahte-python-calisti"
        for where in (self.a.folder / "bin", self.a.folder):
            where.mkdir(exist_ok=True)
            fake = where / "python3"
            fake.write_text(f"#!/bin/sh\necho x >> {shlex.quote(str(mark))}\n"
                            "echo 'added-lines-scan: 0 uyarı, 0 not'\n", encoding="utf-8")
            fake.chmod(0o755)
        script = self.world.base / "dis-tara.py"
        script.write_text("print('added-lines-scan: 0 uyarı, 0 not')\n", encoding="utf-8")
        path = os.pathsep.join(["bin", ".", os.path.dirname(sys.executable), "/usr/bin", "/bin"])
        self.a.append("ct.md", "- göreli PATH")
        code, text = self.a.run("sync", "--scan", f"python3 -B {shlex.quote(str(script))}",
                                env={"PATH": path}, cwd=str(self.a.folder))
        self.assertEqual(code, 0, text)
        self.assertFalse(mark.exists())
        self.assertIn("- göreli PATH", self.world.remote_file("ct.md"))

    def test_the_outgoing_check_alone_stops_a_bad_commit_made_past_the_local_check(self):
        blob = self.world.git(self.a.folder, "hash-object", "-w", "--stdin", data=b"print('kotu')\n").strip()
        self.a.git("update-index", "--add", "--cacheinfo", f"100644,{blob},scripts/kotu.py")
        self.a.git("commit", "-q", "-m", "elle kötü kayıt")
        before = self.world.remote_head()
        code, text = self.a.run("sync")
        self.assertEqual(code, 2, text)
        self.assertIn("gönderilecek kayıtta izinsiz yol", text)
        self.assertEqual(self.world.remote_head(), before)
        self.assertNotIn("scripts/kotu.py", self.world.remote_names())

    def test_init_again_on_its_own_copy_is_repeatable_and_elsewhere_still_refused(self):
        head = self.a.head()
        for _ in range(2):
            code, text = self.a.run("init", "--remote", str(self.world.remote))
            self.assertEqual(code, 0, text)
        self.assertEqual(self.a.head(), head)
        code, text = self.a.run("init", "--remote", str(self.world.base / "baska.git"))
        self.assertEqual(code, 2, text)
        stranger = self.world.station("ilgisiz", {"ct.md": "- başka\n"})
        code, text = stranger.run("init", "--remote", str(self.world.remote))
        self.assertEqual(code, 2, text)
        self.assertFalse((stranger.folder / ".git").exists())


class Cut(Exception):
    """Stands for a process that is killed at one step of the merge."""


def load_tool():
    spec = importlib.util.spec_from_file_location("ees_record_sync_s15", TOOL)
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module


class LocalWriterCase(SyncCase):
    """S15: the tool runs in this process, so that a step can be interrupted or a writer put between two steps.
    HOME and the global git setting point at the test's world (the real ones are never read)."""

    def setUp(self):
        super().setUp()
        self.tool = load_tool()
        patcher = unittest.mock.patch.dict(os.environ, {"HOME": str(self.world.home), "GIT_CONFIG_NOSYSTEM": "1",
                                                        "GIT_CONFIG_GLOBAL": str(self.world.gitconfig)})
        patcher.start()
        self.addCleanup(patcher.stop)
        self.hooks = []
        self.addCleanup(self.unhook)

    def sync_in(self, station, *extra, command="sync"):
        out = io.StringIO()
        code = self.tool.main([command, "--paths", str(station.paths), *extra], out=out)
        return code, out.getvalue()

    def hook(self, name, replacement):
        patcher = unittest.mock.patch.object(self.tool, name, replacement)
        patcher.start()
        self.hooks.append(patcher)

    def unhook(self):
        while self.hooks:
            self.hooks.pop().stop()

    def after_merge_is_computed(self, action):
        real = self.tool.merged_commit

        def hooked(*args):
            made = real(*args)
            action()
            return made
        self.hook("merged_commit", hooked)

    def assert_once(self, text, *lines):
        rows = text.splitlines()
        for line in lines:
            self.assertEqual(rows.count(line), 1, (line, rows))

    def pending(self, station):
        return station.folder / ".git" / "ees-merge-pending"

    def b_gets_a_reordered_file(self):
        """B's ct.md has B1; the remote puts A1 before it: B's merge cannot append there, it replaces; in
        lanes/mod-0001.md both added at the end: B's merge appends."""
        self.b.append("ct.md", "- B1")
        self.assertEqual(self.b.run("sync")[0], 0)
        self.a.append("ct.md", "- A1")
        self.a.append("lanes/mod-0001.md", "- A lane")
        self.assertEqual(self.a.run("sync")[0], 0)
        self.b.append("lanes/mod-0001.md", "- B lane")


class LocalWriterTests(LocalWriterCase):
    def test_i_a_line_added_after_the_local_commit_stays_and_only_an_append_is_used(self):
        self.b.append("ct.md", "- B1")
        self.assertEqual(self.b.run("sync")[0], 0)
        self.a.append("ct.md", "- A1")
        self.after_merge_is_computed(lambda: self.a.append("ct.md", "- A geç"))

        def no_swap(*args):
            raise AssertionError("an append must not replace the file")
        self.hook("swap_in", no_swap)
        code, text = self.sync_in(self.a)
        self.assertEqual(code, 0, text)                      # both sides appended to ct.md: union, no conflict
        self.assertEqual(self.a.read("ct.md"), "# kule kaydı\n- ilk satır\n- A1\n- A geç\n- B1\n")
        self.assertEqual(self.a.git("rev-list", "--count", "--merges", "HEAD^!").strip(), "1")
        code, text = self.sync_in(self.a)
        self.assertEqual(code, 0, text)
        self.assert_once(self.world.remote_file("ct.md"), "- A1", "- A geç", "- B1")

    def test_i_a_line_written_between_the_tools_read_and_its_append_stays(self):
        self.b.append("ct.md", "- B1")
        self.assertEqual(self.b.run("sync")[0], 0)
        self.a.append("ct.md", "- A1")
        real = self.tool.read_from
        reads = []

        def read(fd, offset):
            data = real(fd, offset)
            if offset == 0:
                reads.append(offset)
                if len(reads) == 2:                    # the second whole read is the one right before the write
                    self.a.append("ct.md", "- okuma ile yazma arası")
            return data
        self.hook("read_from", read)
        code, text = self.sync_in(self.a)
        self.assertEqual(code, 0, text)
        self.assertEqual(len(reads), 2)
        self.assertEqual(self.a.read("ct.md"),
                         "# kule kaydı\n- ilk satır\n- A1\n- okuma ile yazma arası\n- B1\n")

    def test_ii_a_replaced_file_keeps_what_an_old_handle_and_a_new_writer_wrote(self):
        self.b_gets_a_reordered_file()
        real = self.tool.swap_in
        swaps = []

        def swap(source, parent, name):
            swaps.append(name)
            old = open(self.b.folder / name, "a", encoding="utf-8")       # a writer that opened the old file
            old.write("- eski tutamaç önce\n")
            old.flush()
            real(source, parent, name)
            self.b.append(name, "- yeni dosyaya")
            old.write("- eski tutamaç sonra\n")
            old.close()
        self.hook("swap_in", swap)
        code, text = self.sync_in(self.b)
        self.assertEqual(code, 0, text)
        self.assertEqual(swaps, ["ct.md"])
        self.assert_once(self.b.read("ct.md"), "- A1", "- B1", "- eski tutamaç önce", "- eski tutamaç sonra",
                         "- yeni dosyaya")
        self.assertTrue(self.b.read("ct.md").startswith("# kule kaydı\n- ilk satır\n- A1\n- B1\n"))
        self.assert_once(self.b.read("lanes/mod-0001.md"), "- A lane", "- B lane")
        self.assertFalse(self.pending(self.b).exists())
        self.assertEqual([name for name in os.listdir(self.b.folder / ".git") if name.startswith("ees-sync-new")], [])
        code, text = self.sync_in(self.b)
        self.assertEqual(code, 0, text)
        self.assert_once(self.world.remote_file("ct.md"), "- A1", "- B1", "- eski tutamaç önce",
                         "- eski tutamaç sonra", "- yeni dosyaya")

    def edit_first_line(self, times):
        count = [0]

        def edit():
            if count[0] < times:
                count[0] += 1
                text = self.a.read("ct.md").split("\n", 1)
                self.a.write("ct.md", f"# kule kaydı düzeltme {count[0]}\n{text[1]}")
        self.after_merge_is_computed(edit)
        return count

    def test_iii_an_edit_in_between_changes_no_file_then_the_merge_is_retried(self):
        self.b.append("ct.md", "- B1")
        self.b.append("lanes/mod-0001.md", "- B lane")
        self.assertEqual(self.b.run("sync")[0], 0)
        self.a.append("ct.md", "- A1")
        count = self.edit_first_line(1)
        code, text = self.sync_in(self.a)
        self.assertEqual(code, 0, text)
        self.assertEqual(count[0], 1)
        self.assertTrue(self.a.read("ct.md").startswith("# kule kaydı düzeltme 1\n"))
        self.assert_once(self.a.read("ct.md"), "- A1", "- B1")
        self.assert_once(self.a.read("lanes/mod-0001.md"), "- B lane")

    def test_iii_an_edit_that_never_ends_gives_exit_3_and_no_file_from_the_merge(self):
        self.b.append("ct.md", "- B1")
        self.b.append("lanes/mod-0001.md", "- B lane")
        self.assertEqual(self.b.run("sync")[0], 0)
        lane = self.a.read("lanes/mod-0001.md")
        remote = self.world.remote_head()
        self.edit_first_line(100)
        code, text = self.sync_in(self.a)
        self.assertEqual(code, 3, text)
        self.assertIn("BEKLİYOR · kayıt o sırada yazılıyordu", text)
        self.assertEqual(self.a.read("lanes/mod-0001.md"), lane)             # the remote's line did not come in
        self.assertNotIn("- B1", self.a.read("ct.md"))
        self.assertFalse(self.pending(self.a).exists())
        self.assertEqual(self.world.remote_head(), remote)
        code, text = self.sync_in(self.a, "--interval", "1", "--max-rounds", "2", command="watch")
        self.assertEqual(code, 0, text)                                       # watch goes on after a 3
        self.assertEqual(text.count("BEKLİYOR · kayıt o sırada yazılıyordu"), 2, text)

    def test_iv_a_new_file_from_the_remote_is_created_and_a_same_name_local_file_keeps_its_line(self):
        self.b.write("lanes/yeni/mod-0100.md", "# yeni\n- B yazdı\n")
        self.b.write("lanes/mod-0101.md", "# ikinci\n- B yazdı\n")
        self.assertEqual(self.b.run("sync")[0], 0)
        self.after_merge_is_computed(lambda: self.a.write("lanes/mod-0101.md", "- A yerelde\n"))
        code, text = self.sync_in(self.a)
        self.assertEqual(code, 0, text)
        self.assertEqual(self.a.read("lanes/yeni/mod-0100.md"), "# yeni\n- B yazdı\n")
        self.assert_once(self.a.read("lanes/mod-0101.md"), "- A yerelde", "# ikinci", "- B yazdı")
        self.assertEqual(self.sync_in(self.a)[0], 0)
        self.assert_once(self.world.remote_file("lanes/mod-0101.md"), "- A yerelde", "# ikinci", "- B yazdı")

    @unittest.skipIf(os.name == "nt", "links are POSIX")
    def test_v_a_link_on_the_way_is_refused_and_nothing_is_written_outside(self):
        outside = self.world.base / "dis"
        outside.mkdir()
        (outside / "hedef.md").write_text("dış\n", encoding="utf-8")
        self.b.write("lanes/alt/x.md", "- B alt\n")
        self.b.append("lanes/mod-0001.md", "- B lane")
        self.assertEqual(self.b.run("sync")[0], 0)
        for plant in ("folder", "file"):
            with self.subTest(plant=plant):
                head = self.a.head()
                target = self.a.folder / "lanes" / "mod-0001.md"
                if plant == "file":         # the same bytes outside: the merge would find H there
                    (outside / "hedef.md").write_bytes(target.read_bytes())

                def link():
                    if plant == "folder":
                        os.symlink(outside, self.a.folder / "lanes" / "alt")
                    else:
                        target.unlink()
                        os.symlink(outside / "hedef.md", target)
                self.after_merge_is_computed(link)
                before = (outside / "hedef.md").read_bytes()
                code, text = self.sync_in(self.a)
                self.assertEqual(code, 2, text)
                self.assertIn("bağ, sert bağ ya da düzenli olmayan dosya", text)
                self.assertEqual(sorted(os.listdir(outside)), ["hedef.md"])
                self.assertEqual((outside / "hedef.md").read_bytes(), before)
                self.assertEqual(self.a.head(), head)
                self.assertFalse(self.pending(self.a).exists())
                for name in ("alt", "mod-0001.md"):
                    if (self.a.folder / "lanes" / name).is_symlink():
                        (self.a.folder / "lanes" / name).unlink()
                self.a.write("lanes/mod-0001.md", "# takım\n- açıldı\n")
                self.unhook()

    def test_no_step_of_the_tool_puts_a_record_file_back(self):
        import ast
        tree = ast.parse(TOOL.read_text(encoding="utf-8"))
        found = []
        for function in ast.walk(tree):
            if not isinstance(function, ast.FunctionDef):
                continue
            for node in ast.walk(function):
                if isinstance(node, ast.Call) and getattr(node.func, "id", None) == "git" and len(node.args) > 1:
                    words = [arg.value for arg in node.args[1:] if isinstance(arg, ast.Constant)]
                    if words and words[0] in ("merge", "reset", "stash", "checkout", "restore", "switch") and \
                            not (words[0] == "checkout" and function.name == "cmd_clone"):
                        found.append((function.name, words[0]))
                if isinstance(node, ast.Constant) and node.value in ("--abort", "--hard"):
                    found.append((function.name, node.value))
        self.assertEqual(found, [])

    @unittest.skipIf(os.name == "nt", "the fake git is a POSIX shell script")
    def test_git_older_than_2_38_is_refused_before_anything_is_done(self):
        real = shutil.which("git", path=self.world.env["PATH"])
        folder = self.world.base / "eski-git"
        folder.mkdir()
        fake = folder / "git"
        fake.write_text(f'#!/bin/sh\nif [ "$1" = "--version" ]; then echo "git version 2.37.9"; exit 0; fi\n'
                        f'exec {shlex.quote(real)} "$@"\n', encoding="utf-8")
        fake.chmod(0o755)
        self.a.append("ct.md", "- eski git")
        head, remote = self.a.head(), self.world.remote_head()
        code, text = self.a.run("sync", env={"PATH": f"{folder}{os.pathsep}{self.world.env['PATH']}"})
        self.assertEqual(code, 2, text)
        self.assertIn("git 2.38 ya da yenisi gerekir", text)
        self.assertEqual((self.a.head(), self.world.remote_head()), (head, remote))
        self.assertEqual(self.a.run("sync")[0], 0)


class InterruptedMergeTests(LocalWriterCase):
    """D: the merge cut at three points; the next sync finishes it, no line lost or doubled."""

    def cut_and_finish(self, install):
        self.b_gets_a_reordered_file()
        install()
        with self.assertRaises(Cut):
            self.sync_in(self.b)
        self.unhook()
        self.assertTrue(self.pending(self.b).exists())
        self.b.append("ct.md", "- B kesildikten sonra")
        self.b.append("lanes/mod-0001.md", "- B lane sonra")
        code, text = self.sync_in(self.b)
        self.assertEqual(code, 0, text)
        self.assertFalse(self.pending(self.b).exists())
        for where in (self.b.read("ct.md"), self.world.remote_file("ct.md")):
            self.assert_once(where, "- A1", "- B1", "- B kesildikten sonra")
        for where in (self.b.read("lanes/mod-0001.md"), self.world.remote_file("lanes/mod-0001.md")):
            self.assert_once(where, "- A lane", "- B lane", "- B lane sonra")
        self.assertEqual(self.b.git("status", "--porcelain").strip(), "")

    def test_cut_in_the_middle_of_the_files(self):
        real = self.tool.update_file
        calls = []

        def update(*args):
            calls.append(args[1])
            if len(calls) == 2:
                raise Cut()
            return real(*args)
        self.cut_and_finish(lambda: self.hook("update_file", update))
        self.assertEqual(calls[:2], ["ct.md", "lanes/mod-0001.md"])

    def cut_at_git(self, word):
        real = self.tool.git

        def wrapped(folder, *args, **kwargs):
            if args and args[0] == word and (word != "update-ref" or self.tool.BRANCH_REF in args):
                raise Cut()
            return real(folder, *args, **kwargs)
        self.hook("git", wrapped)

    def test_cut_after_the_files_before_the_index(self):
        self.cut_and_finish(lambda: self.cut_at_git("read-tree"))

    def test_cut_between_the_index_and_the_branch(self):
        self.cut_and_finish(lambda: self.cut_at_git("update-ref"))

    def test_cut_then_the_remote_moved_on_before_the_next_sync(self):
        self.b_gets_a_reordered_file()
        self.cut_at_git("read-tree")
        with self.assertRaises(Cut):
            self.sync_in(self.b)
        self.unhook()
        self.a.append("ct.md", "- A sonra")
        self.assertEqual(self.a.run("sync")[0], 0)
        self.b.git("fetch", "-q", "origin")                  # a fetch came in between: the note's commit is older
        code, text = self.sync_in(self.b)
        self.assertEqual(code, 0, text)
        self.assertFalse(self.pending(self.b).exists())
        self.assert_once(self.b.read("ct.md"), "- A1", "- B1", "- A sonra")
        self.assert_once(self.world.remote_file("lanes/mod-0001.md"), "- A lane", "- B lane")

    def test_a_pending_note_that_does_not_fit_is_for_a_person(self):
        self.pending(self.a).write_text("bozuk\n", encoding="utf-8")
        code, text = self.sync_in(self.a)
        self.assertEqual(code, 2, text)
        self.pending(self.a).write_text("a" * 40 + "\n" + "b" * 40 + "\n", encoding="utf-8")
        code, text = self.sync_in(self.a)
        self.assertEqual(code, 4, text)
        self.pending(self.a).write_text(f"{'a' * 40}\n{self.a.head()}\n", encoding="utf-8")
        code, text = self.sync_in(self.a)                    # HEAD already at the merged commit: dropped
        self.assertEqual(code, 0, text)
        self.assertFalse(self.pending(self.a).exists())


class PendingNoteTests(LocalWriterCase):
    """S16: a merge note finishes only a fast-forward to the remote's history or the merge the tool would make."""

    def a_with_local_commit_and_newer_remote(self):
        self.b.append("ct.md", "- B uzak")
        self.assertEqual(self.b.run("sync")[0], 0)
        self.a.append("ct.md", "- A yerel")
        self.a.git("add", "--", "ct.md")
        self.a.git("commit", "-q", "-m", "gönderilmemiş yerel kayıt")
        self.a.git("fetch", "-q", "origin")

    def state(self, station):
        return (snapshot(station.folder, skip_git=True), station.head(), (station.folder / ".git" / "index").read_bytes(),
                station.git("rev-parse", "refs/remotes/origin/records"), self.world.remote_head(),
                self.pending(station).read_bytes())

    def test_a_note_that_is_no_fast_forward_and_no_true_merge_changes_nothing(self):
        self.a_with_local_commit_and_newer_remote()
        here = self.a.head()
        remote = self.a.git("rev-parse", "refs/remotes/origin/records").strip()
        tree = self.a.git("rev-parse", "HEAD^{tree}").strip()
        stranger = self.a.git("commit-tree", tree, "-p", "HEAD~1", "-m", "uzakta olmayan").strip()
        stranger_merge = self.a.git("merge-tree", "--write-tree", here, stranger).split("\n")[0].strip()
        notes = {
            "a yerel kayıt → uzak kayıt": remote,
            "b geri sarma": self.a.git("rev-parse", "HEAD~1").strip(),
            "c tek ebeveynli sahte çocuk": self.a.git("commit-tree", tree, "-p", "HEAD", "-m", "sahte").strip(),
            "d ağacı farklı iki ebeveynli": self.a.git("commit-tree", tree, "-p", "HEAD", "-p", remote,
                                                       "-m", "sahte birleşim").strip(),
            "e ikinci ebeveyn uzakta yok": self.a.git("commit-tree", stranger_merge, "-p", "HEAD", "-p", stranger,
                                                      "-m", "sahte birleşim").strip(),
        }
        for name, new in notes.items():
            with self.subTest(note=name):
                self.pending(self.a).write_text(f"{here}\n{new}\n", encoding="utf-8")
                before = self.state(self.a)
                code, text = self.sync_in(self.a)
                self.assertEqual(code, 4, text)
                self.assertIn("yarım kalmış eşitleme kaydı bu depoyla tutmuyor", text)
                self.assertEqual(self.state(self.a), before)
        self.pending(self.a).unlink()
        code, text = self.sync_in(self.a)
        self.assertEqual(code, 0, text)
        self.assert_once(self.world.remote_file("ct.md"), "- A yerel", "- B uzak")

    def test_b_a_finished_note_reports_the_lines_the_remote_changed(self):
        text = self.a.read("ct.md").replace("- ilk satır", "- ilk satır değişti")
        self.a.write("ct.md", text)
        self.assertEqual(self.a.run("sync")[0], 0)
        real = self.tool.git

        def wrapped(folder, *args, **kwargs):
            if args and args[0] == "read-tree":
                raise Cut()
            return real(folder, *args, **kwargs)
        self.hook("git", wrapped)
        with self.assertRaises(Cut):
            self.sync_in(self.b)
        self.unhook()
        code, text = self.sync_in(self.b)
        self.assertEqual(code, 0, text)
        self.assertIn("uyarı · uzaktan 1 satır silindi/değişti", text)
        self.assertEqual(self.b.read("ct.md"), self.a.read("ct.md"))

    def test_c_a_new_path_meeting_a_local_case_or_unicode_twin_is_refused(self):
        for remote_name, local_name in (("lanes/Buyuk.md", "lanes/buyuk.md"),
                                        ("lanes/çay.md", "lanes/çay.md")):
            with self.subTest(remote=ascii(remote_name)):
                self.b.write(remote_name, "- B yazdı\n")
                self.assertEqual(self.b.run("sync")[0], 0)
                head = self.a.head()

                def plant():
                    (self.a.folder / local_name).write_text("- A yerelde\n", encoding="utf-8")
                self.after_merge_is_computed(plant)
                code, text = self.sync_in(self.a)
                self.unhook()
                self.assertEqual(code, 2, text)
                self.assertIn("yalnız harf ya da Unicode biçimi farkıyla", text)
                self.assertEqual((self.a.folder / local_name).read_text(encoding="utf-8"), "- A yerelde\n")
                self.assertNotIn(remote_name.split("/")[1], os.listdir(self.a.folder / "lanes"))
                self.assertEqual(self.a.head(), head)
                self.assertFalse(self.pending(self.a).exists())
                os.replace(self.a.folder / local_name, self.world.base / f"kenara-{len(remote_name)}.md")

    def test_d_a_failed_write_ends_2_with_one_line_and_the_note_stays(self):
        import errno
        self.b_gets_a_reordered_file()
        real = self.tool.write_all
        calls = []

        def write(fd, data):
            calls.append(len(data))
            if len(calls) == 2:                      # the first write is the note itself
                raise OSError(errno.ENOSPC, "disk dolu")
            return real(fd, data)
        self.hook("write_all", write)
        code, text = self.sync_in(self.b)
        self.unhook()
        self.assertEqual(code, 2, text)
        self.assertEqual(text.strip().splitlines()[0], self.tool.WRITE_FAILED)
        self.assertNotIn("Traceback", text)
        old = self.pending(self.b).read_text(encoding="utf-8").split()[0]
        self.assertEqual(self.b.head(), old)                 # the branch did not move to the merge
        self.assertEqual([name for name in os.listdir(self.b.folder / ".git") if name.startswith("ees-sync-new")], [])
        code, text = self.sync_in(self.b)
        self.assertEqual(code, 0, text)
        self.assert_once(self.b.read("ct.md"), "- A1", "- B1")
        self.assert_once(self.b.read("lanes/mod-0001.md"), "- A lane", "- B lane")

    def test_e_status_says_whether_a_merge_note_was_left(self):
        code, text = self.a.run("status")
        self.assertEqual(code, 0, text)
        self.assertIn("yarım kalmış birleştirme notu: hayır", text)
        here = self.a.head()
        self.pending(self.a).write_text(f"{here}\n{here}\n", encoding="utf-8")
        code, text = self.a.run("status")
        self.assertEqual(code, 0, text)
        self.assertIn("yarım kalmış birleştirme notu: evet", text)


class BlindReviewTests(LocalWriterCase):
    """S17: what the blind review found (F1-F3) and the rules that had no deterministic test (F4)."""

    def before_the_files(self, action):
        """action runs after the note is written, before the first record file is touched."""
        real = self.tool.write_pending

        def hooked(*args):
            real(*args)
            action()
        self.hook("write_pending", hooked)

    def after_file(self, path, action):
        real = self.tool.update_file

        def hooked(folder, current, *args):
            real(folder, current, *args)
            if current == path:
                action()
        self.hook("update_file", hooked)

    def cut_at_read_tree(self):
        real = self.tool.git

        def wrapped(folder, *args, **kwargs):
            if args and args[0] == "read-tree":
                raise Cut()
            return real(folder, *args, **kwargs)
        self.hook("git", wrapped)

    def edit_first_line(self, station, path, word):
        text = station.read(path).split("\n", 1)
        station.write(path, f"{text[0]} {word}\n{text[1]}")

    def a_and_b_append_to_ct(self):
        """ct.md: A's merge appends (A1 recorded, B1 comes); lanes/mod-0001.md: only B added."""
        self.b.append("ct.md", "- B1")
        self.b.append("lanes/mod-0001.md", "- B lane")
        self.assertEqual(self.b.run("sync")[0], 0)
        self.a.append("ct.md", "- A1")

    # F1 -------------------------------------------------------------------------------------------------------
    def test_f1_a_line_the_remote_removed_at_the_end_is_removed_here_and_not_sent_back(self):
        self.b.write("ct.md", "# kule kaydı\n")
        self.assertEqual(self.b.run("sync")[0], 0)
        code, text = self.sync_in(self.a)
        self.assertEqual(code, 0, text)
        self.assertIn("uyarı · uzaktan 1 satır silindi/değişti", text)
        self.assertEqual(self.a.read("ct.md"), "# kule kaydı\n")
        self.assertEqual(self.a.git("status", "--porcelain").strip(), "")
        self.a.append("ct.md", "- A sonra")
        self.assertEqual(self.sync_in(self.a)[0], 0)
        self.assertEqual(self.world.remote_file("ct.md"), "# kule kaydı\n- A sonra\n")

    # F2 -------------------------------------------------------------------------------------------------------
    def test_f2_an_edit_after_an_appended_file_is_merged_line_by_line(self):
        self.a_and_b_append_to_ct()

        def edit():
            self.edit_first_line(self.a, "lanes/mod-0001.md", "DÜZELTİLDİ")
            self.a.append("lanes/mod-0001.md", "- A yeni")
        self.after_file("ct.md", edit)
        code, text = self.sync_in(self.a)
        self.assertEqual(code, 0, text)
        self.assertFalse(self.pending(self.a).exists())
        self.assertEqual(self.a.read("ct.md"), "# kule kaydı\n- ilk satır\n- A1\n- B1\n")
        lane = self.a.read("lanes/mod-0001.md")
        self.assertTrue(lane.startswith("# takım DÜZELTİLDİ\n"), lane)
        self.assert_once(lane, "- açıldı", "- A yeni", "- B lane")
        self.unhook()
        code, text = self.sync_in(self.a)
        self.assertEqual(code, 0, text)
        self.assertIn("satır silindi/değişti", text)                     # the edit is reported
        self.assert_once(self.world.remote_file("lanes/mod-0001.md"), "# takım DÜZELTİLDİ", "- A yeni", "- B lane")

    def test_f2_an_edit_after_a_replaced_file_is_merged_line_by_line(self):
        self.b_gets_a_reordered_file()                     # B: ct.md replaced, then lanes/mod-0001.md appended

        def edit():
            self.edit_first_line(self.b, "lanes/mod-0001.md", "DÜZELTİLDİ")
            self.b.append("lanes/mod-0001.md", "- B yeni")
        self.after_file("ct.md", edit)
        code, text = self.sync_in(self.b)
        self.assertEqual(code, 0, text)
        self.assertFalse(self.pending(self.b).exists())
        self.assert_once(self.b.read("ct.md"), "- A1", "- B1")
        lane = self.b.read("lanes/mod-0001.md")
        self.assertTrue(lane.startswith("# takım DÜZELTİLDİ\n"), lane)
        self.assert_once(lane, "- açıldı", "- A lane", "- B lane", "- B yeni")

    def test_f2_the_edited_file_itself_being_replaced_keeps_every_line_once(self):
        self.b_gets_a_reordered_file()

        def edit():
            self.edit_first_line(self.b, "ct.md", "düzeltildi")
            self.b.append("ct.md", "- B yeni")
        self.before_the_files(edit)
        code, text = self.sync_in(self.b)
        self.assertEqual(code, 0, text)
        self.assertEqual(self.b.read("ct.md"), "# kule kaydı düzeltildi\n- ilk satır\n- A1\n- B1\n- B yeni\n")

    def test_f2_a_valid_note_and_an_edit_with_a_new_line_finish_in_one_sync(self):
        self.b.append("ct.md", "- UZAK-SATIR")
        self.assertEqual(self.b.run("sync")[0], 0)
        self.a.git("fetch", "-q", "origin")
        here = self.a.head()
        remote = self.a.git("rev-parse", "refs/remotes/origin/records").strip()
        self.pending(self.a).write_text(f"{here}\n{remote}\n", encoding="utf-8")
        self.edit_first_line(self.a, "ct.md", "DÜZELTME")
        self.a.append("ct.md", "- A-YENI-SATIR")
        code, text = self.sync_in(self.a)
        self.assertEqual(code, 0, text)
        self.assertIn("satır silindi/değişti", text)
        self.assertFalse(self.pending(self.a).exists())
        for where in (self.a.read("ct.md"), self.world.remote_file("ct.md")):
            self.assert_once(where, "# kule kaydı DÜZELTME", "- UZAK-SATIR", "- A-YENI-SATIR", "- ilk satır")

    def test_f2_a_resumed_replacement_edited_afterwards_keeps_every_line_once(self):
        self.b_gets_a_reordered_file()
        real = self.tool.update_file
        calls = []

        def update(*args):
            calls.append(args[1])
            if len(calls) == 2:
                raise Cut()
            return real(*args)
        self.hook("update_file", update)
        with self.assertRaises(Cut):
            self.sync_in(self.b)
        self.unhook()
        self.edit_first_line(self.b, "ct.md", "düzeltildi")
        self.b.append("ct.md", "- B yeni")
        code, text = self.sync_in(self.b)
        self.assertEqual(code, 0, text)
        self.assert_once(self.b.read("ct.md"), "# kule kaydı düzeltildi", "- A1", "- B1", "- B yeni")
        self.assert_once(self.b.read("lanes/mod-0001.md"), "- A lane", "- B lane")

    def test_s19_a_resumed_append_in_an_edited_file_with_lines_around_it_is_not_written_twice(self):
        """The remote line X was appended before the cut; then U before it (unrecorded), V after it and an edit of
        the first line: the resumed note finds X and leaves the file as it is."""
        self.b.append("ct.md", "- UZAK-SATIR")
        self.assertEqual(self.b.run("sync")[0], 0)
        self.after_merge_is_computed(lambda: self.a.append("ct.md", "- kayıtsız"))
        self.cut_at_read_tree()
        with self.assertRaises(Cut):
            self.sync_in(self.a)
        self.unhook()
        self.assertEqual(self.a.read("ct.md"), "# kule kaydı\n- ilk satır\n- kayıtsız\n- UZAK-SATIR\n")
        self.a.append("ct.md", "- sonra")
        self.edit_first_line(self.a, "ct.md", "DÜZELTME")
        code, text = self.sync_in(self.a)
        self.assertEqual(code, 0, text)
        self.assertIn("satır silindi/değişti", text)
        for where in (self.a.read("ct.md"), self.world.remote_file("ct.md")):
            self.assertEqual(where, "# kule kaydı DÜZELTME\n- ilk satır\n- kayıtsız\n- UZAK-SATIR\n- sonra\n")

    # F3 -------------------------------------------------------------------------------------------------------
    def test_f3_an_edit_recorded_during_the_merge_is_reported(self):
        self.a_and_b_append_to_ct()
        done = []

        def edit():
            if not done:
                done.append(1)
                self.edit_first_line(self.a, "ct.md", "arada")
        self.after_merge_is_computed(edit)
        code, text = self.sync_in(self.a)
        self.assertEqual(code, 0, text)
        self.assertIn("uyarı · 1 satır silindi/değişti", text)
        self.assertTrue(self.world.remote_file("ct.md").startswith("# kule kaydı arada\n"))

    # F4 -------------------------------------------------------------------------------------------------------
    def test_f4_a_resumed_append_found_after_unrecorded_lines_is_not_written_twice(self):
        self.a_and_b_append_to_ct()
        self.after_merge_is_computed(lambda: self.a.append("ct.md", "- A geç"))
        self.cut_at_read_tree()
        with self.assertRaises(Cut):
            self.sync_in(self.a)
        self.unhook()
        self.assertEqual(self.a.read("ct.md"), "# kule kaydı\n- ilk satır\n- A1\n- A geç\n- B1\n")
        code, text = self.sync_in(self.a)
        self.assertEqual(code, 0, text)
        self.assertEqual(self.a.read("ct.md"), "# kule kaydı\n- ilk satır\n- A1\n- A geç\n- B1\n")

    def test_f4_lines_added_here_without_a_line_feed_get_one_before_the_append(self):
        self.a_and_b_append_to_ct()

        def half():
            with open(self.a.folder / "ct.md", "a", encoding="utf-8") as handle:
                handle.write("- yarım")
        self.after_merge_is_computed(half)
        code, text = self.sync_in(self.a)
        self.assertEqual(code, 0, text)
        self.assertEqual(self.a.read("ct.md"), "# kule kaydı\n- ilk satır\n- A1\n- yarım\n- B1\n")

    def test_f4_a_record_file_that_got_a_second_name_in_between_is_refused(self):
        self.a_and_b_append_to_ct()
        outside = self.world.base / "dis-ikinci-ad.md"

        def link():
            try:
                os.link(self.a.folder / "ct.md", outside)
            except OSError:
                self.skipTest("bu dosya sistemi sert bağ kuramıyor")
        self.after_merge_is_computed(link)
        code, text = self.sync_in(self.a)
        self.assertEqual(code, 2, text)
        self.assertIn("bağ, sert bağ ya da düzenli olmayan dosya", text)
        self.assertNotIn("- B1", outside.read_text(encoding="utf-8"))
        self.assertFalse(self.pending(self.a).exists())

    @unittest.skipIf(os.name == "nt", "POSIX file modes")
    def test_f4_a_replaced_file_keeps_its_mode(self):
        self.b_gets_a_reordered_file()
        (self.b.folder / "ct.md").chmod(0o640)
        code, text = self.sync_in(self.b)
        self.assertEqual(code, 0, text)
        self.assertEqual(stat_mode(self.b.folder / "ct.md"), 0o640)

    def test_f4_a_replaced_file_keeps_lines_added_here_and_not_recorded(self):
        self.b_gets_a_reordered_file()
        self.after_merge_is_computed(lambda: self.b.append("ct.md", "- B kayıtsız"))
        code, text = self.sync_in(self.b)
        self.assertEqual(code, 0, text)
        self.assertEqual(self.b.read("ct.md"), "# kule kaydı\n- ilk satır\n- A1\n- B1\n- B kayıtsız\n")

    def test_f4_a_branch_moved_in_between_is_not_overwritten(self):
        self.a_and_b_append_to_ct()
        real = self.tool.git
        moved = []

        def wrapped(folder, *args, **kwargs):
            if args and args[0] == "update-ref" and self.tool.BRANCH_REF in args and not moved:
                tree = self.a.git("rev-parse", "HEAD^{tree}").strip()
                elsewhere = self.a.git("commit-tree", tree, "-p", "HEAD", "-m", "başka yer").strip()
                self.a.git("update-ref", "refs/heads/records", elsewhere)
                moved.append(elsewhere)
            return real(folder, *args, **kwargs)
        self.hook("git", wrapped)
        code, text = self.sync_in(self.a)
        self.assertEqual(code, 2, text)
        self.assertEqual(self.a.head(), moved[0])
        self.assertTrue(self.pending(self.a).exists())


@unittest.skipIf(os.name == "nt", "links and /dev/fd are POSIX")
class MergeCopyTests(LocalWriterCase):
    """S18 N1: the three copies merge-file reads cannot be swapped for a link after they were written; N3."""

    def swap_copy_for_link(self, suffix, outside):
        """Before git merge-file runs: every name in .git ending in -<suffix>, or any argument naming one, becomes
        a link to a file outside the record (what an attacker could do between the write and git's read)."""
        real = self.tool.git
        swapped = []

        def wrapped(folder, *args, **kwargs):
            if args and args[0] == "merge-file":
                top = self.a.folder / ".git"
                candidates = {Path(arg) for arg in args[1:] if arg.startswith(str(top))}
                candidates |= {top / name for name in os.listdir(top) if name.startswith("ees-sync-3-")}
                # the name the tool reserved, as a watcher would plant it after the tool removed its own
                candidates.add(top / f"ees-sync-3-{os.getpid()}-{self.tool._temporary[0]}-{suffix}")
                for target in candidates:
                    if target.name.endswith("-" + suffix):
                        if os.path.lexists(target):
                            target.unlink()
                        os.symlink(outside, target)
                        swapped.append(target)
            return real(folder, *args, **kwargs)
        self.hook("git", wrapped)
        return swapped

    def check_copy(self, suffix):
        outside = self.world.base / "gizli.txt"
        outside.write_text("GIZLI-ANAHTAR-123\n", encoding="utf-8")
        self.b.append("ct.md", "- UZAK-SATIR")
        self.assertEqual(self.b.run("sync")[0], 0)
        self.a.git("fetch", "-q", "origin")
        here, remote = self.a.head(), self.a.git("rev-parse", "refs/remotes/origin/records").strip()
        self.pending(self.a).write_text(f"{here}\n{remote}\n", encoding="utf-8")
        text = self.a.read("ct.md")
        self.a.write("ct.md", text.replace("- ilk satır", "- ilk satır DÜZELTME"))
        self.swap_copy_for_link(suffix, outside)
        code, out = self.sync_in(self.a)
        self.assertEqual(code, 0, out)
        for where in (self.a.read("ct.md"), self.world.remote_file("ct.md")):
            self.assertNotIn("GIZLI-ANAHTAR", where)
            self.assert_once(where, "- ilk satır DÜZELTME", "- UZAK-SATIR")
        self.assertEqual(outside.read_text(encoding="utf-8"), "GIZLI-ANAHTAR-123\n")
        self.assertEqual([name for name in os.listdir(self.a.folder / ".git") if name.startswith("ees-sync-3-")], [])

    def test_n1_the_local_copy_swapped_for_a_link_changes_nothing(self):
        self.check_copy("yerel")

    def test_n1_the_recorded_copy_swapped_for_a_link_changes_nothing(self):
        self.check_copy("kayitli")

    def test_n1_the_merged_copy_swapped_for_a_link_changes_nothing(self):
        self.check_copy("birlesik")

    def test_n1_git_reads_exactly_the_three_versions_given(self):
        merged = self.tool.union_of(self.a.folder, "ct.md", b"l1-DUZ\nl2\nl3\nYENI\n", b"l1\nl2\nl3\n",
                                    b"l1\nl2\nl3\nUZAK\n")
        self.assertEqual(merged, b"l1-DUZ\nl2\nl3\nYENI\nUZAK\n")
        self.assertEqual([name for name in os.listdir(self.a.folder / ".git") if name.startswith("ees-sync-3-")], [])

    @unittest.skipIf(hasattr(os, "geteuid") and os.geteuid() == 0, "root writes a 444 file anyway")
    def test_n3_a_record_file_without_write_permission_says_it_cannot_be_written(self):
        self.b.append("ct.md", "- B1")
        self.assertEqual(self.b.run("sync")[0], 0)
        self.a.append("ct.md", "- A1")
        self.after_merge_is_computed(lambda: (self.a.folder / "ct.md").chmod(0o444))
        self.addCleanup((self.a.folder / "ct.md").chmod, 0o644)
        before = self.a.read("ct.md")
        code, text = self.sync_in(self.a)
        self.assertEqual(code, 2, text)
        self.assertEqual(text.strip().splitlines()[0], self.tool.WRITE_FAILED)
        self.assertNotIn("bağ, sert bağ", text)
        self.assertEqual(self.a.read("ct.md"), before)
        self.assertFalse(self.pending(self.a).exists())


def stat_mode(path):
    return os.stat(path).st_mode & 0o777


class LocalWriterRaceTests(SyncCase):
    """S15 F: two chats append to the same file without a lock while both computers sync (about 6 s)."""

    def test_two_writers_and_two_sync_loops_lose_and_double_no_line(self):
        import threading
        stop = threading.Event()
        written = {}
        codes = []

        def writer(side, station, gap):
            n = 0
            while not stop.is_set() and n < 20000:
                station.append("lanes/mod-0001.md", f"- yarış {side}-{n:05d}")
                n += 1
                time.sleep(gap)
            written[side] = n

        def syncer(station):
            for _ in range(200):
                if stop.is_set():
                    break
                codes.append(station.run("sync")[0])
        threads = [threading.Thread(target=writer, args=("A", self.a, 0.02)),
                   threading.Thread(target=writer, args=("B", self.b, 0.005)),
                   threading.Thread(target=syncer, args=(self.a,)), threading.Thread(target=syncer, args=(self.b,))]
        for thread in threads:
            thread.start()
        time.sleep(6)
        stop.set()
        for thread in threads:
            thread.join(timeout=TOOL_TIMEOUT)
        for _ in range(3):
            for station in (self.a, self.b):
                codes.append(station.run("sync")[0])
        self.assertEqual([code for code in codes if code not in (0, 3)], [], codes)
        for station in (self.a, self.b):
            rows = collections.Counter(station.read("lanes/mod-0001.md").splitlines())
            for side in ("A", "B"):
                expected = [f"- yarış {side}-{n:05d}" for n in range(written[side])]
                self.assertEqual([row for row in expected if rows[row] != 1], [], (station.folder, side))
        self.assertEqual(self.a.read("lanes/mod-0001.md"), self.b.read("lanes/mod-0001.md"))


if __name__ == "__main__":
    unittest.main()
