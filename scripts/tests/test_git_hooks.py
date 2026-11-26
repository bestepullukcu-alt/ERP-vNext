"""scripts/ees/git_hooks.py and scripts/hooks/git-pre-commit.sh - the git hook behind the command brake.

Every test builds its own temporary repository and really runs `git commit` in it; the developer's git configuration
and home are never read, and nothing is installed into this checkout.
"""

import os
import pathlib
import shutil
import stat
import subprocess
import sys
import tempfile
import unittest

ROOT = pathlib.Path(__file__).resolve().parents[2]
TOOL = ROOT / "scripts" / "ees" / "git_hooks.py"
SOURCE = ROOT / "scripts" / "hooks" / "git-pre-commit.sh"
sys.path.insert(0, str(ROOT / "scripts" / "ees"))
import git_hooks  # noqa: E402


class GitHooks(unittest.TestCase):
    def setUp(self):
        self._tmp = tempfile.TemporaryDirectory()
        self.tmp = pathlib.Path(os.path.realpath(self._tmp.name))
        self.env = {**os.environ, "GIT_CONFIG_GLOBAL": os.devnull, "GIT_CONFIG_NOSYSTEM": "1", "HOME": str(self.tmp),
                    "GIT_AUTHOR_NAME": "t", "GIT_AUTHOR_EMAIL": "t@example.invalid",
                    "GIT_COMMITTER_NAME": "t", "GIT_COMMITTER_EMAIL": "t@example.invalid"}
        for name in ("GIT_DIR", "GIT_WORK_TREE", "GIT_INDEX_FILE"):   # a test run from inside a git hook
            self.env.pop(name, None)
        self.repo = self.make("repo")

    def tearDown(self):
        self._tmp.cleanup()

    def git(self, repo, *args, check=True):
        p = subprocess.run(["git", "-C", str(repo), *args], capture_output=True, text=True, env=self.env, timeout=30)
        if check and p.returncode:
            raise AssertionError("git %s: %s" % (" ".join(args), p.stderr))
        return p

    def make(self, name, commit=True):
        repo = self.tmp / name
        repo.mkdir()
        self.git(repo, "init", "-q")
        self.git(repo, "symbolic-ref", "HEAD", "refs/heads/main")
        if commit:
            self.git(repo, "commit", "-q", "--allow-empty", "-m", "init")   # no hook yet
        return repo

    def tool(self, action, repo=None):
        p = subprocess.run([sys.executable, str(TOOL), action, str(repo or self.repo)], capture_output=True, text=True,
                           env=self.env, timeout=30, encoding="utf-8")
        return p.returncode, p.stdout.strip()

    def commit(self, repo, *extra):
        return self.git(repo, "commit", "-q", "--allow-empty", "-m", "x", *extra, check=False)

    def count(self, repo, ref="HEAD"):
        return int(self.git(repo, "rev-list", "--count", ref).stdout.strip())

    def hook(self, repo=None):
        return pathlib.Path(repo or self.repo, ".git", "hooks", "pre-commit")

    # ---- the hook itself -------------------------------------------------------------------------------------
    def test_commit_on_main_is_refused_and_nothing_is_recorded(self):
        self.assertEqual(self.tool("install"), (0, git_hooks.STATES["ok"]))
        before = self.count(self.repo)
        p = self.commit(self.repo)
        self.assertNotEqual(p.returncode, 0)
        self.assertIn("EES: ana dalda", p.stderr)
        self.assertEqual(self.count(self.repo), before)

    def test_commit_on_another_branch_passes(self):
        self.tool("install")
        self.git(self.repo, "checkout", "-q", "-b", "feature/x")
        self.assertEqual(self.commit(self.repo).returncode, 0)
        self.assertEqual(self.count(self.repo), 2)

    def test_master_is_refused_and_detached_head_passes(self):
        self.tool("install")
        self.git(self.repo, "branch", "-M", "master")
        self.assertNotEqual(self.commit(self.repo).returncode, 0)
        self.git(self.repo, "checkout", "-q", "--detach")
        self.assertEqual(self.commit(self.repo).returncode, 0)

    def test_branch_name_is_compared_without_regard_to_case(self):
        # fourth audit look: on a file system that ignores case, refs/heads/Main is the file of refs/heads/main
        self.tool("install")
        for name in ("Main", "MAIN", "Master"):
            self.git(self.repo, "symbolic-ref", "HEAD", "refs/heads/" + name)
            p = self.commit(self.repo)
            self.assertNotEqual(p.returncode, 0, name)
            self.assertIn("EES: ana dalda", p.stderr)
        self.git(self.repo, "symbolic-ref", "HEAD", "refs/heads/maintenance")
        self.assertEqual(self.commit(self.repo).returncode, 0)

    def test_the_hook_needs_no_program_on_path(self):
        # fifth audit look: the hook called `tr`; with a PATH that lacks it the name check was empty and the commit passed
        if os.name == "nt":
            self.skipTest("POSIX paths")
        self.tool("install")
        git = shutil.which("git")
        other = self.tmp / "wt"
        self.git(self.repo, "worktree", "add", "-q", "-b", "feature/wt", str(other))
        for path in ("/bin:/sbin", "/nonexistent", "", "/sbin"):
            env = {**self.env, "PATH": path}
            run = lambda repo: subprocess.run([git, "-C", str(repo), "commit", "-q", "--allow-empty", "-m", "x"],
                                              capture_output=True, text=True, env=env, timeout=30)
            before = self.count(self.repo, "main")
            p = run(self.repo)
            self.assertNotEqual(p.returncode, 0, path)
            self.assertIn("EES: ana dalda", p.stderr, path)
            self.assertEqual(self.count(self.repo, "main"), before, path)
            self.assertEqual(run(other).returncode, 0, path)        # and ordinary work still passes

    def test_a_branch_that_cannot_be_read_refuses_the_commit(self):
        # the script alone, with a stand-in `git`: status 1 is a detached HEAD (pass), any other failure refuses
        if os.name == "nt":
            self.skipTest("needs /bin/sh")
        stub = self.tmp / "stub"
        stub.mkdir()
        for answer, status, expected in (("", 1, 0), ("", 128, 1), ("", 127, 1), ("refs/heads/main", 0, 1),
                                         ("refs/heads/MASTER", 0, 1), ("refs/heads/feature/main", 0, 0),
                                         ("refs/heads/mainline", 0, 0), ("refs/heads/x", 0, 0)):
            (stub / "git").write_text("#!/bin/sh\nprintf '%%s\\n' '%s'\nexit %d\n" % (answer, status), encoding="utf-8")
            (stub / "git").chmod(0o755)
            p = subprocess.run(["/bin/sh", str(SOURCE)], capture_output=True, text=True, env={"PATH": str(stub)}, timeout=30)
            self.assertEqual(p.returncode, expected, (answer, status, p.stderr))

    def test_the_hook_uses_only_the_shell_and_git(self):
        code = [l for l in SOURCE.read_text(encoding="utf-8").splitlines() if l.strip() and not l.lstrip().startswith("#")]
        words = {w for l in code for w in l.replace("$(", " ").replace(")", " ").replace(";", " ").split()}
        self.assertFalse(words & {"tr", "sed", "awk", "grep", "cut", "basename", "dirname", "cat", "head", "tail", "expr"})

    def test_first_commit_of_a_main_without_commits_is_refused(self):
        fresh = self.make("fresh", commit=False)
        self.assertEqual(self.tool("install", fresh)[0], 0)
        self.assertNotEqual(self.commit(fresh).returncode, 0)
        self.assertNotEqual(self.git(fresh, "rev-parse", "--verify", "-q", "HEAD", check=False).returncode, 0)

    def test_one_copy_serves_every_worktree(self):
        self.tool("install")
        other = self.tmp / "wt"
        self.git(self.repo, "worktree", "add", "-q", "-b", "feature/wt", str(other))
        self.assertEqual(self.commit(other).returncode, 0)        # the worktree is on its own branch
        self.assertNotEqual(self.commit(self.repo).returncode, 0)  # the first checkout is still on main
        self.assertEqual(self.tool("check", other), (0, git_hooks.STATES["ok"]))   # seen from the worktree too
        self.git(self.repo, "checkout", "-q", "-b", "side")
        self.git(other, "checkout", "-q", "main")                 # now the worktree holds main
        self.assertNotEqual(self.commit(other).returncode, 0)
        self.assertEqual(self.commit(self.repo).returncode, 0)

    def test_the_directory_of_the_command_does_not_matter(self):
        # what the command brake has to work out from text, git knows: a commit started from elsewhere with -C
        self.tool("install")
        other = self.tmp / "wt"
        self.git(self.repo, "worktree", "add", "-q", "-b", "feature/wt", str(other))
        p = subprocess.run("cd %s && true | cd %s; git -C %s commit -q --allow-empty -m x" % (other, other, self.repo),
                           shell=True, capture_output=True, text=True, env=self.env, timeout=30)
        self.assertNotEqual(p.returncode, 0)
        self.assertIn("EES: ana dalda", p.stderr)

    def test_no_verify_skips_the_hook(self):
        # a written limit: every git hook can be skipped by a person; the brake refuses the flag for agents
        self.tool("install")
        self.assertEqual(self.commit(self.repo, "--no-verify").returncode, 0)

    # ---- install and check -----------------------------------------------------------------------------------
    def test_check_before_and_after_install(self):
        self.assertEqual(self.tool("check"), (1, git_hooks.STATES["missing"]))
        self.assertFalse(self.hook().exists())                     # check writes nothing
        self.assertEqual(self.tool("install"), (0, git_hooks.STATES["ok"]))
        self.assertEqual(self.tool("check"), (0, git_hooks.STATES["ok"]))
        self.assertEqual(self.hook().read_bytes(), SOURCE.read_bytes().replace(b"\r\n", b"\n"))
        if os.name != "nt":
            self.assertTrue(self.hook().stat().st_mode & stat.S_IXUSR)

    def test_install_twice_changes_nothing(self):
        self.tool("install")
        first = self.hook().stat().st_mtime_ns
        self.assertEqual(self.tool("install"), (0, git_hooks.STATES["ok"]))
        self.assertEqual(self.hook().stat().st_mtime_ns, first)

    def test_a_hook_this_tool_did_not_write_is_left_alone(self):
        self.hook().write_text("#!/bin/sh\necho mine\n", encoding="utf-8")
        self.assertEqual(self.tool("check"), (1, git_hooks.STATES["foreign"]))
        self.assertEqual(self.tool("install"), (2, git_hooks.STATES["foreign"]))
        self.assertEqual(self.hook().read_text(encoding="utf-8"), "#!/bin/sh\necho mine\n")

    def test_a_symlink_is_left_alone(self):
        if os.name == "nt":
            self.skipTest("symlinks need a privilege on Windows")
        elsewhere = self.tmp / "elsewhere.sh"
        elsewhere.write_text(SOURCE.read_text(encoding="utf-8"), encoding="utf-8")
        self.hook().symlink_to(elsewhere)
        self.assertEqual(self.tool("install"), (2, git_hooks.STATES["foreign"]))
        self.assertTrue(self.hook().is_symlink())

    def test_an_earlier_version_is_stale_and_replaced(self):
        import hashlib
        self.tool("install")
        earlier = self.hook().read_bytes() + b"# an earlier version\n"
        self.hook().write_bytes(earlier)
        known, git_hooks.OLDER = git_hooks.OLDER, (hashlib.sha256(earlier).hexdigest(),)
        try:
            self.assertEqual(git_hooks.state(str(self.repo)), "stale")
            self.assertEqual(git_hooks.install(str(self.repo)), "ok")
        finally:
            git_hooks.OLDER = known
        self.assertEqual(self.tool("check"), (0, git_hooks.STATES["ok"]))

    def test_a_copy_changed_by_hand_is_left_alone(self):
        # fourth audit look: a hook that carries the marker line but is not a known version is a person's file
        self.tool("install")
        mine = self.hook().read_bytes() + b"echo my own addition\n"
        self.hook().write_bytes(mine)
        self.assertEqual(self.tool("check"), (1, git_hooks.STATES["edited"]))
        self.assertEqual(self.tool("install"), (2, git_hooks.STATES["edited"]))
        self.assertEqual(self.hook().read_bytes(), mine)

    def test_a_hook_that_only_mentions_the_marker_is_left_alone(self):
        theirs = "#!/bin/sh\n# replaces the old %s 1 hook\necho theirs\n" % git_hooks.MARKER
        self.hook().write_text(theirs, encoding="utf-8")
        self.assertEqual(self.tool("install"), (2, git_hooks.STATES["foreign"]))
        self.assertEqual(self.hook().read_text(encoding="utf-8"), theirs)

    def test_a_crlf_copy_is_not_reported_as_installed(self):
        # git cannot run `#!/bin/sh\r`: every commit would fail; check must not say TAMAM
        self.hook().write_bytes(SOURCE.read_bytes().replace(b"\r\n", b"\n").replace(b"\n", b"\r\n"))
        self.hook().chmod(0o755)
        self.assertEqual(self.tool("check")[0], 1)
        self.assertNotEqual(self.tool("check")[1], git_hooks.STATES["ok"])

    def test_a_folder_named_pre_commit_is_left_alone(self):
        self.hook().mkdir()
        self.assertEqual(self.tool("check"), (1, git_hooks.STATES["foreign"]))
        self.assertEqual(self.tool("install"), (2, git_hooks.STATES["foreign"]))
        self.assertTrue(self.hook().is_dir())

    def test_a_hooks_folder_inside_the_git_folder_is_used(self):
        mine = self.repo / ".git" / "myhooks"
        mine.mkdir()
        self.git(self.repo, "config", "core.hooksPath", str(mine))
        self.assertEqual(self.tool("install"), (0, git_hooks.STATES["ok"]))
        self.assertTrue((mine / "pre-commit").is_file())            # where git looks
        self.assertFalse(self.hook().exists())
        self.assertNotEqual(self.commit(self.repo).returncode, 0)

    def test_a_copy_that_lost_its_executable_bit_is_stale(self):
        if os.name == "nt":
            self.skipTest("no executable bit on Windows")
        self.tool("install")
        self.hook().chmod(0o644)
        self.assertEqual(self.commit(self.repo).returncode, 0)     # git ignores a hook it cannot execute
        self.assertEqual(self.tool("check"), (1, git_hooks.STATES["stale"]))
        self.assertEqual(self.tool("install"), (0, git_hooks.STATES["ok"]))
        self.assertNotEqual(self.commit(self.repo).returncode, 0)

    def test_a_hooks_folder_outside_the_git_folder_is_refused(self):
        inside_tree, shared = self.repo / "hooks-in-tree", self.tmp / "shared-hooks"
        for folder in (inside_tree, shared):
            folder.mkdir()
            self.git(self.repo, "config", "core.hooksPath", str(folder))
            self.assertEqual(self.tool("check"), (1, git_hooks.STATES["elsewhere"]))
            self.assertEqual(self.tool("install"), (2, git_hooks.STATES["elsewhere"]))
            self.assertEqual(list(folder.iterdir()), [])
        self.git(self.repo, "config", "core.hooksPath", str(self.repo / ".git" / "hooks"))   # the default, written out
        self.assertEqual(self.tool("install"), (0, git_hooks.STATES["ok"]))

    def test_a_relative_hooks_path_is_refused(self):
        # the reviewer's fourth look: with `core.hooksPath=.git/hooks` git looks for hooks from each working tree's
        # own top folder; the first checkout finds the hook, a linked working tree does not, and a commit on main
        # made there went through while `check` said TAMAM
        other = self.tmp / "wt"
        self.git(self.repo, "checkout", "-q", "-b", "feature/x")
        self.git(self.repo, "worktree", "add", "-q", str(other), "main")
        for value in (".git/hooks", "hooks", "./.git/hooks"):
            self.git(self.repo, "config", "core.hooksPath", value)
            self.assertEqual(self.tool("check"), (1, git_hooks.STATES["relative"]), value)
            self.assertEqual(self.tool("install"), (2, git_hooks.STATES["relative"]), value)
            self.assertEqual(self.tool("check", other), (1, git_hooks.STATES["relative"]), value)
            self.assertFalse(self.hook().exists(), value)
        self.git(self.repo, "config", "--unset", "core.hooksPath")
        self.assertEqual(self.tool("install"), (0, git_hooks.STATES["ok"]))
        before = self.count(self.repo, "main")
        p = subprocess.run('D=../wt; cd "$D"; git commit -q --allow-empty -m x', shell=True, capture_output=True, text=True,
                           env=self.env, cwd=str(self.repo), timeout=30)   # the reviewer's text
        self.assertIn("EES: ana dalda", p.stderr)
        self.assertEqual(self.count(self.repo, "main"), before)
        self.assertEqual(self.commit(self.repo).returncode, 0)   # the first checkout is on feature/x

    def test_working_trees_that_do_not_share_one_hooks_folder(self):
        # a per-worktree setting: the hook of the first checkout would not run in the other working tree
        self.tool("install")
        other = self.tmp / "wt"
        self.git(self.repo, "worktree", "add", "-q", "-b", "feature/wt", str(other))
        self.assertEqual(self.tool("check"), (0, git_hooks.STATES["ok"]))
        own = self.tmp / "own-hooks"
        own.mkdir()
        self.git(self.repo, "config", "extensions.worktreeConfig", "true")
        self.git(other, "config", "--worktree", "core.hooksPath", str(own))
        self.assertEqual(self.tool("check"), (1, git_hooks.STATES["elsewhere"]))
        self.assertEqual(self.tool("check", other), (1, git_hooks.STATES["elsewhere"]))
        self.assertEqual(self.tool("install"), (2, git_hooks.STATES["elsewhere"]))
        self.assertEqual(list(own.iterdir()), [])
        # also when the other folder lies inside the git folder: two folders are still not one
        inner = self.repo / ".git" / "zz-hooks"
        inner.mkdir()
        self.git(other, "config", "--worktree", "core.hooksPath", str(inner))
        self.assertEqual(self.tool("check"), (1, git_hooks.STATES["elsewhere"]))
        self.assertEqual(self.tool("install"), (2, git_hooks.STATES["elsewhere"]))
        self.assertEqual(list(inner.iterdir()), [])

    def test_a_leftover_folder_that_is_no_working_tree_any_more_is_skipped(self):
        # seventh audit look: git still lists the folder, but its `.git` link is gone (a cleaned-up scratch tree);
        # one such leftover made check answer "DEPO DEĞİL" for the whole clone
        other = self.tmp / "wt"
        self.git(self.repo, "worktree", "add", "-q", "-b", "feature/wt", str(other))
        (other / ".git").unlink()
        self.assertEqual(self.tool("check"), (1, git_hooks.STATES["missing"]))
        self.assertEqual(self.tool("install"), (0, git_hooks.STATES["ok"]))
        self.assertNotEqual(self.commit(self.repo).returncode, 0)
        # and a listed folder that now holds another repository is not this clone's working tree either
        another = self.tmp / "wt2"
        self.git(self.repo, "worktree", "add", "-q", "-b", "feature/wt2", str(another))
        (another / ".git").unlink()
        self.git(another, "init", "-q")
        self.assertEqual(self.tool("check"), (0, git_hooks.STATES["ok"]))

    def test_the_path_given_is_asked_itself(self):
        # a working tree moved without `git worktree repair`, with its own hooks setting: git lists the old path only
        if os.name == "nt":
            self.skipTest("moves an open folder")
        self.tool("install")
        other, moved, own = self.tmp / "wt", self.tmp / "wt-moved", self.tmp / "own-hooks"
        own.mkdir()
        self.git(self.repo, "worktree", "add", "-q", "-b", "feature/wt", str(other))
        self.git(self.repo, "config", "extensions.worktreeConfig", "true")
        self.git(other, "config", "--worktree", "core.hooksPath", str(own))
        other.rename(moved)
        self.assertEqual(self.tool("check", moved), (1, git_hooks.STATES["elsewhere"]))
        self.assertEqual(self.tool("install", moved), (2, git_hooks.STATES["elsewhere"]))

    def test_the_spelling_of_the_path_does_not_hide_a_working_tree(self):
        # eighth audit look: on a file system that ignores letter case the clone was given as `.../REPO`; its linked
        # trees came back from git in their real spelling, were taken for another clone's and skipped, and with them
        # a linked tree's own hooks setting: install answered TAMAM while that tree could commit on main
        wrong = self.repo.parent / self.repo.name.upper()
        if not wrong.exists():
            self.skipTest("this file system tells letter case apart")
        other, own = self.tmp / "wt", self.tmp / "own-hooks"
        own.mkdir()
        self.git(self.repo, "checkout", "-q", "-b", "feature/x")
        self.git(self.repo, "worktree", "add", "-q", str(other), "main")
        self.git(self.repo, "config", "extensions.worktreeConfig", "true")
        self.git(other, "config", "--worktree", "core.hooksPath", str(own))
        for path in (self.repo, wrong, pathlib.Path(str(self.repo).upper()), pathlib.Path(str(self.repo).lower())):
            if path.exists():
                self.assertEqual(self.tool("check", path), (1, git_hooks.STATES["elsewhere"]), path)
                self.assertEqual(self.tool("install", path), (2, git_hooks.STATES["elsewhere"]), path)
        self.assertFalse(self.hook().exists())
        self.git(other, "config", "--worktree", "--unset", "core.hooksPath")
        self.assertEqual(self.tool("install", wrong), (0, git_hooks.STATES["ok"]))   # an ordinary clone, oddly spelled
        self.assertEqual(self.tool("check", self.repo), (0, git_hooks.STATES["ok"]))
        self.assertNotEqual(self.commit(other).returncode, 0)

    def test_a_working_tree_whose_folder_is_gone_is_skipped(self):
        import shutil as _shutil
        other = self.tmp / "wt"
        self.git(self.repo, "worktree", "add", "-q", "-b", "feature/wt", str(other))
        _shutil.rmtree(str(other))
        self.assertEqual(self.tool("install"), (0, git_hooks.STATES["ok"]))

    def test_install_does_not_change_git_configuration(self):
        before = self.git(self.repo, "config", "--list", "--local").stdout
        self.tool("install")
        self.assertEqual(self.git(self.repo, "config", "--list", "--local").stdout, before)

    def test_outside_a_repository(self):
        plain = self.tmp / "plain"
        plain.mkdir()
        self.assertEqual(self.tool("check", plain), (1, git_hooks.STATES["norepo"]))
        self.assertEqual(self.tool("install", plain), (2, git_hooks.STATES["norepo"]))
        self.assertEqual(list(plain.iterdir()), [])

    def test_the_source_has_lf_line_ends_and_the_marker(self):
        raw = SOURCE.read_bytes()
        self.assertTrue(raw.startswith(b"#!/bin/sh\n"))
        self.assertIn(git_hooks.MARKER.encode(), raw)
        self.assertEqual(git_hooks.wanted(), raw.decode("utf-8").replace("\r\n", "\n"))

    def test_usage(self):
        p = subprocess.run([sys.executable, str(TOOL), "remove"], capture_output=True, text=True, env=self.env, timeout=30)
        self.assertEqual(p.returncode, 2)


if __name__ == "__main__":
    unittest.main()
