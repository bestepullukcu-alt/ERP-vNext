"""Pins every decision of scripts/hooks/command_brake.py (EES 2.4), including the bypass forms found by the
independent review of 2026-11-09 and the false positives it reported."""
import json
import pathlib
import subprocess
import sys
import unittest

ROOT = pathlib.Path(__file__).resolve().parents[2]
sys.path.insert(0, str(ROOT / "scripts" / "hooks"))
import command_brake as cb  # noqa: E402

DENY = [
    "gh pr merge 412 --merge", "cd x && gh pr merge 1", "gh -R o/r pr merge 1",
    "gh pr review 12 --approve", "gh pr review 12 -a -b ok", "gh pr review 12 -ab ok", "gh -R o/r pr review 12 --approve",
    "gh api -X PUT repos/o/r/pulls/5/merge", "gh api repos/o/r/pulls/5/merge -X PUT",
    "gh api repos/o/r/pulls/5/reviews -f event=APPROVE", "gh api repos/o/r/pulls/5/reviews -f event=approve",
    "gh api graphql -f query='mutation { mergePullRequest(input:{}) { clientMutationId } }'",
    "gh api graphql -f query='mutation { enablePullRequestAutoMerge(input:{}) { clientMutationId } }'",
    "gh api repos/o/r/branches/main/protection -X DELETE", "gh api --method=DELETE repos/o/r/branches/main/protection",
    "gh api -X PUT repos/o/r/branches/main/protection", "gh api -X PATCH repos/o/r",
    "git push --force origin feature/x", "git push -f", "git push -uf origin x", "git push --force-with-lease origin x",
    "git push origin +feature/x", "git push origin +main",
    "git push origin --delete old", "git push origin :old",
    "git push --tags", "git push --all origin", "git push --mirror origin",
    "git push origin main", "git push origin HEAD:main", "git push origin refs/heads/master", "git push origin main:main",
    'git push origin "main"', "git push origin 'main'", "git push origin main;echo ok", "git push origin main&&echo ok",
    'bash -c "git push origin main"', "git push \\\n origin main", "/usr/bin/git push origin main",
    "git -C ../other push origin main", "GIT_TRACE=1 git push origin main", "env FOO=1 git push origin main",
    "gh release create v1", "gh repo edit --visibility private",
    "killall -9 dotnet", "echo a; pkill -f dotnet", 'bash -c "pkill -f dotnet"', "nohup pkill dotnet",
    "pgrep dotnet | xargs killall", "kill $(pgrep dotnet)",
    "gh pr review 12 --approve=true", "gh api -XDELETE repos/o/r/branches/main/protection",
    "gh api -X POST repos/o/r/merges -f base=main -f head=x", "gh api -X PATCH repos/o/r/git/refs/heads/main -f sha=1",
    "gh api -X DELETE repos/o/r/git/refs/heads/feature-x", "sudo -u ali git push origin main",
    "eval 'git push origin main'", "cd ../x && git push origin main",
    "gh api -X POST repos/o/r/pulls/5/reviews --input r.json", "gh api --input b.json -X PUT repos/o/r/pulls/5/reviews/1/events",
    "gh secret set TOKEN", "gh api -X PUT repos/o/r/collaborators/someone",
]
DENY_ON_MAIN = ["git push", "git push origin", "git push origin HEAD", "git push origin @", "git push -o ci.skip origin",
                "git push 2>&1 | tail -5", "git push origin 2>&1", "git push > /tmp/log", "git push origin &> out.txt"]
ASK = [
    "git reset --hard origin/main", "git clean -fd", "git clean --force", "git branch -D old",
    "git checkout -- .", "git checkout .", "git restore .", "git stash drop",
    "printf x | xargs -I{} git push origin {}",
    "git push origin `echo main`", "gh api graphql -F query=@m.graphql", "echo 'git push origin main' | bash",
    "git -c alias.p=push p origin main", "git checkout -f other", "git switch --discard-changes x", "git reset --merge",
]
ALLOW = [
    "git push origin chore/ees/s2-guvenlik-01", "git push -u origin feature/main-menu", "git push origin HEAD",
    "gh pr view 12 --json reviews", "gh pr create --draft --title x", "git status", "kill 12345",
    "grep -n killall run_watch.sh", "git reset --soft HEAD~1", "gh api repos/o/r/branches/main",
    'git commit -m "fix push to main bug"', 'git commit -m "docs: git push -f is forbidden"',
    "git log --grep=push origin/main main", "rg 'gh pr merge' docs | head", "git restore --staged .",
    "gh api repos/o/r/pulls/5/reviews -f event=COMMENT -f body='please approve this'",
    "git push origin feature/x 2>&1 | tail -5", "gh pr merge --help", "bash scripts/dev-up.sh",
    "gh api repos/o/r/pulls/5/reviews", "gh api graphql -f query='{ viewer { login } }'",
]


class Decisions(unittest.TestCase):
    def check(self, cases, expected, branch="feature/x"):
        for c in cases:
            with self.subTest(c=c):
                v = cb.decide(c, branch=branch)
                self.assertEqual(v[0] if v else None, expected)

    def test_deny(self):
        self.check(DENY, "deny")

    def test_deny_on_main(self):
        self.check(DENY_ON_MAIN, "deny", branch="main")

    def test_ask(self):
        self.check(ASK, "ask")

    def test_allow(self):
        self.check(ALLOW, None)


def make_repo(parent, name, branch):
    """A throw-away git repository on `branch`, independent of the developer's git configuration."""
    import os
    repo = pathlib.Path(parent, name)
    repo.mkdir()
    env = {**os.environ, "GIT_CONFIG_GLOBAL": os.devnull, "GIT_CONFIG_NOSYSTEM": "1"}
    for args in (["init", "-q"], ["-c", "user.name=t", "-c", "user.email=t@example.invalid", "commit", "-q",
                                  "--allow-empty", "-m", "init"], ["branch", "-M", branch]):
        subprocess.run(["git", "-C", str(repo)] + args, check=True, capture_output=True, env=env, timeout=20)
    return str(repo)


class LocalGitRules(unittest.TestCase):
    """Bulk staging, committing on main and shallow fetch are denied (2026-11-25); the near misses pass."""

    def check(self, cases, expected, branch="feature/x"):
        for c in cases:
            with self.subTest(c=c):
                v = cb.decide(c, branch=branch)
                self.assertEqual(v[0] if v else None, expected)

    def test_bulk_git_add_is_denied(self):
        self.check(["git add -A", "git add --all", "git add .", "git add ./", "git add -Av", "git add -- .",
                    "git -C ../other add -A", "git add src/a.cs . ", 'bash -c "git add ."', "cd x && git add --all",
                    "git add --al", "git add ././", "git add ./.", "git add .//"], "deny")

    def test_explicit_git_add_is_allowed(self):
        self.check(["git add path/to/file", "git add -p file", "git add -u", "git add scripts/a.py scripts/b.py",
                    "git add ./scripts/a.py", 'git commit -m "never git add ."', "grep -r 'git add -A' docs",
                    "git add -- -A", "git add -- --all", "git add ./a/."], None)

    def test_commit_on_main_is_denied(self):
        self.check(["git commit -m x", "git commit --amend", "git commit -a -m x", "git commit",
                    'bash -c "git commit -m x"'], "deny", branch="main")
        self.check(["git commit -m x"], "deny", branch="master")
        import tempfile
        with tempfile.TemporaryDirectory() as d:   # git -C <dir> resolves the branch at <dir>, not at the session cwd
            on_main, feature = make_repo(d, "m", "main"), make_repo(d, "f", "feature/x")
            v = cb.decide("git -C " + on_main + " commit -m x", cwd=feature)
            self.assertEqual(v[0] if v else None, "deny")

    def test_commit_off_main_is_allowed(self):
        self.check(["git commit -m x", "git commit --amend", 'git commit -m "never git add ."',
                    'git commit -m "git fetch --depth 1 is bad"'], None)
        self.check(["git commit -m x"], None, branch="HEAD")   # detached HEAD
        self.check(["git commit -m x"], None, branch="")       # branch unknown: fail-open
        import tempfile
        with tempfile.TemporaryDirectory() as d:
            on_main, feature = make_repo(d, "m", "main"), make_repo(d, "f", "feature/x")
            self.assertIsNone(cb.decide("git -C " + feature + " commit -m x", cwd=on_main))

    def test_shallow_fetch_is_denied(self):
        self.check(["git fetch --depth=1", "git fetch --depth 1 origin main", "git fetch origin --depth=1",
                    "git pull --depth=1", "git fetch --shallow-since=2026-01-01", "git fetch --shallow-since 2026-01-01",
                    "git fetch --shallow-exclude=v1", "git pull --shallow-exclude v1 origin main",
                    "git -C ../other fetch --depth=1", "git fetch --dept=1", "git fetch --dep 1",
                    "git fetch --shallow-sin 2026-01-01", "git pull --shallow-e=v1"], "deny")

    def test_full_fetch_is_allowed(self):
        self.check(["git fetch", "git fetch origin", "git fetch --unshallow", "git fetch --deepen=5", "git pull",
                    "git clone --depth 1 https://example.invalid/r.git", 'grep -r "git fetch --depth" .'], None)


class DirectoryScope(unittest.TestCase):
    """The branch rules read the branch of the directory the command really runs in (review finding C1, 2026-11-25):
    real repositories, <T>/main on main and <T>/feature a linked worktree on feature/test; every escape is denied and
    its mirror image passes."""

    @classmethod
    def setUpClass(cls):
        import os, tempfile
        cls._tmp = tempfile.TemporaryDirectory()
        cls.T = cls._tmp.name
        if any(ch.isspace() for ch in cls.T):
            raise unittest.SkipTest("temporary folder with whitespace; the command templates are unquoted")
        cls.M = make_repo(cls.T, "main", "main")
        cls.F = str(pathlib.Path(cls.T, "feature"))
        env = {**os.environ, "GIT_CONFIG_GLOBAL": os.devnull, "GIT_CONFIG_NOSYSTEM": "1"}
        subprocess.run(["git", "-C", cls.M, "worktree", "add", "-q", "-b", "feature/test", cls.F], check=True,
                       capture_output=True, env=env, timeout=20)

    @classmethod
    def tearDownClass(cls):
        cls._tmp.cleanup()

    def judge(self, where, command):
        cwd = {"M": self.M, "F": self.F, "T": self.T}[where]
        v = cb.decide(command.format(M=self.M, F=self.F), cwd=cwd)
        return v[0] if v else None

    def check(self, cases):
        for where, command, expected in cases:
            with self.subTest(cwd=where, c=command):
                self.assertEqual(self.judge(where, command), expected)

    def test_fixture_branches(self):
        self.assertEqual((cb.current_branch(self.M), cb.current_branch(self.F)), ("main", "feature/test"))

    def test_repro_a_cd_double_dash_reaches_main(self):
        self.check([("F", "cd -- {M} && git commit -m x", "deny"), ("M", "cd -- {F} && git commit -m x", None)])

    def test_repro_b_subshell_cd_does_not_leak(self):
        self.check([("M", "(cd {F} && git status) ; git commit -m x", "deny"),
                    ("M", "(cd {F});git commit -m x", "deny"),
                    ("F", "(cd {M} && git status) ; git commit -m x", None)])

    def test_repro_c_nested_shell_cd_does_not_leak(self):
        self.check([("F", "sh -c 'cd {M} && git status'; git commit -m x", None),
                    ("F", 'bash -c "cd {M}"; git commit -m x', None),
                    ("M", "sh -c 'cd {F} && git status'; git commit -m x", "deny")])

    def test_cd_forms(self):
        self.check([
            ("F", "cd -P {M} && git commit -m x", "deny"), ("M", "cd -P {F} && git commit -m x", None),
            ("F", "cd -L -- {M} && git commit -m x", "deny"), ("M", "cd -L -- {F} && git commit -m x", None),
            ("F", "cd {M}; git commit -m x", "deny"), ("M", "cd {F}; git commit -m x", None),
            ("F", "cd {M} && git commit -m x", "deny"), ("M", "cd {F} && git commit -m x", None),
            ("T", "cd main && git commit -m x", "deny"), ("T", "cd feature && git commit -m x", None),
            ("T", "((cd feature); cd main && git commit -m x)", "deny"),
            ("T", "((cd main); cd feature && git commit -m x)", None),
            ("F", 'bash -c "cd {M} && git commit -m x"', "deny"), ("M", 'bash -c "cd {F} && git commit -m x"', None),
            ("F", "{{ cd {M}; git commit -m x; }}", "deny"), ("M", "{{ cd {F}; git commit -m x; }}", None),
            ("M", "cd {F} | cat; git commit -m x", "deny"), ("F", "cd {M} | cat; git commit -m x", None),
            ("M", "cd {F} & git commit -m x", "deny"), ("F", "cd {M} & git commit -m x", None),
            ("F", "pushd {M} && git commit -m x", "deny"), ("M", "pushd {F} && git commit -m x", None),
            ("M", "pushd {F}; popd; git commit -m x", "deny"), ("F", "pushd {M}; popd; git commit -m x", None),
            ("F", "command cd {M} && git commit -m x", "deny"), ("F", "eval 'cd {M}'; git commit -m x", "deny"),
            ("F", "cd {M} || exit 1; git commit -m x", "deny"),       # `||`: the cd counts as done
            ("F", "cd ~ ; cd {M} && git commit -m x", "deny"),       # an absolute cd makes it known again
            ("F", 'cd "$D" && git -C {M} commit -m x', "deny"),
        ])

    def test_unknown_directory_fails_open(self):
        self.check([("M", c, None) for c in (
            "cd ~/x && git commit -m x", 'cd "$D" && git commit -m x', "cd - && git commit -m x",
            "cd && git commit -m x", "cd $(pwd) && git commit -m x", "cd `pwd` && git commit -m x",
            "cd -P && git commit -m x", "cd ~/x && git push", "cd {F} && cd ../$X && git push origin HEAD")])

    def test_quoted_paren_does_not_close_the_subshell(self):
        self.check([("F", '(cd {M}; echo ")"; git commit -m x)', "deny"), ("M", '(cd {F}; echo ")"; git commit -m x)', None),
                    ("M", "(cd {F}; echo '('); git commit -m x", "deny")])

    def test_wrapper_directory_options(self):
        self.check([
            ("F", "env -C {M} git commit -m x", "deny"), ("F", "env --chdir={M} git commit -m x", "deny"),
            ("F", "env --chdir {M} git push", "deny"), ("F", "env -C{M} git commit -m x", "deny"),
            ("F", "sudo -D {M} git commit -m x", "deny"), ("F", "env -C {M} bash -c 'git commit -m x'", "deny"),
            ("M", "env -C {F} git commit -m x", None), ("M", "env --chdir={F} git push", None),
            ("M", "env --chdir {F} git push", None), ("M", "sudo -D {F} git commit -m x", None),
            ("M", "env -C {F} bash -c 'git commit -m x'", None), ("M", "env -C ~other git commit -m x", None),
        ])

    # {D} is the other worktree. OUTSIDE: the command after the shape runs in the session's directory.
    OUTSIDE = ["{{ cd {D}; }} | cat; ", "{{ cd {D}; }} & wait; ", "while true; do cd {D}; break; done | cat; ",
               "if true; then cd {D}; fi | cat; ", "for d in x; do cd {D}; done & wait; ",
               "case x in x) cd {D} ;; esac | cat; ", "cd {D} && git status & wait; ", "cat /dev/null | cd {D}; ",
               "until false; do cd {D}; break; done | cat; ", "if true; then cd {D}; else :; fi & wait; "]
    # INSIDE: the command runs in {D}; PERSIST: a compound that is neither piped nor sent to the background keeps it
    INSIDE = ["cat f | {{ cd {D}; GIT; }}", "{{ cd {D}; GIT; }} | cat", "{{ cd {D}; GIT; }} & wait",
              "while true; do cd {D}; GIT; break; done | cat"]
    PERSIST = ["{{ cd {D}; }}; ", "if true; then cd {D}; fi; ", "for d in a; do cd {D}; done; ",
               "while true; do cd {D}; break; done; ", "case x in x) cd {D} ;; esac; ", "{{ cd {D}; }} && ",
               "{{ {{ cd {D}; }}; }}; "]

    def both(self, shapes, git, judged_in_d):
        """Each shape from both sessions: the escape (the real target is main) is denied, the mirror image passes.
        {D} is the other worktree, {S} the session's own."""
        for shape in shapes:
            c = shape.replace("GIT", git) if "GIT" in shape else shape + git
            on_m, on_f = c.replace("{D}", "{F}").replace("{S}", "{M}"), c.replace("{D}", "{M}").replace("{S}", "{F}")
            if judged_in_d:
                self.check([("F", on_f, "deny"), ("M", on_m, None)])
            else:
                self.check([("M", on_m, "deny"), ("F", on_f, None)])

    def test_reviewer_compound_in_a_pipeline(self):
        self.check([("M", "{{ cd ../feature; }} | cat; git commit -m audit", "deny"),
                    ("F", "{{ cd ../main; }} | cat; git commit -m audit", None),
                    ("M", "{{ cd ../feature; }} & wait; git commit -m audit", "deny"),
                    ("F", "{{ cd ../main; }} & wait; git commit -m audit", None)])

    def test_piped_or_backgrounded_compound_runs_apart(self):
        for git in ("git commit -m x", "git push", "git push origin HEAD"):
            self.both(self.OUTSIDE, git, judged_in_d=False)

    def test_command_inside_a_piped_compound_is_judged_inside(self):
        for git in ("git commit -m x", "git push"):
            self.both(self.INSIDE, git, judged_in_d=True)

    def test_compound_in_the_current_shell_keeps_its_cd(self):
        for git in ("git commit -m x", "git push"):
            self.both(self.PERSIST, git, judged_in_d=True)

    def test_nested_compounds(self):
        self.check([("M", "{{ {{ cd {F}; }} | cat; git commit -m x; }}", "deny"),
                    ("F", "{{ {{ cd {M}; }} | cat; git commit -m x; }}", None),
                    ("F", "( {{ cd {M}; }}; git commit -m x ) ; git status", "deny"),
                    ("M", "( {{ cd {F}; }}; git commit -m x ) ; git status", None),
                    ("M", "( {{ cd {F}; }}; git status ) ; git commit -m y", "deny"),
                    ("F", "( {{ cd {M}; }}; git status ) ; git commit -m y", None),
                    ("M", "if true; then {{ cd {F}; }} | cat; fi; git commit -m x", "deny"),
                    ("F", "if true; then {{ cd {M}; }} | cat; fi; git commit -m x", None)])

    # Case patterns, the directory stack and function definitions (2026-11-26 ground-truth check). Same {D} convention.
    CASE_PERSIST = ["case x in x) cd {D} ;; esac; ", "case x in x|y) cd {D};; esac; ", "case x in (x|y) cd {D};; esac; ",
                    "case x in y|x) cd {D};; esac; ", "case x in a) : ;; b|x) cd {D} ;; esac; ",
                    "case x in\n(x|y)\ncd {D}\n;;\nesac\n"]
    CASE_OUTSIDE = ["case x in y|x) cd {D};; esac | cat; ", "case x in (x|y) cd {D};; esac & wait; ",
                    "{{ case x in x|y) cd {D};; esac; }} | cat; ", "case x in a) : ;; b|x) cd {D} ;; esac | cat; "]
    STACK_OUTSIDE = ["popd; ", "pushd; ", "{{ pushd {D}; }} & wait; popd; ", "pushd {D}; popd; ", "pushd {D}; pushd; ",
                     "pushd {D} && popd && ", "pushd {D}; popd; popd; "]
    STACK_INSIDE = ["cd {D}; popd; ", "cd {D}; pushd; ", "pushd {D}; pushd; pushd; ", "pushd {D}; (popd); "]
    FUNCTIONS = ["f() {{ cd {D}; }}; f | cat; ", "f() {{ cd {D}; }}; ", "f() ( cd {D} ); ", "function f {{ cd {D}; }}; ",
                 "function f() {{ cd {D}; }}; ", "f ()\n{{\ncd {D}\n}}\n", "function f\n{{ cd {D}; }}\n"]

    def test_case_pattern_alternatives_are_not_pipes(self):
        for git in ("git commit -m x", "git push"):
            self.both(self.CASE_PERSIST, git, judged_in_d=True)
            self.both(self.CASE_OUTSIDE, git, judged_in_d=False)

    def test_directory_stack_is_the_real_one(self):
        for git in ("git commit -m x", "git push"):
            self.both(self.STACK_OUTSIDE, git, judged_in_d=False)
            self.both(self.STACK_INSIDE, git, judged_in_d=True)
        self.check([("F", "pushd {M}; bash -c 'popd; git commit -m x'", "deny"),   # a new shell: its own, empty stack
                    ("M", "pushd {F}; bash -c 'popd; git commit -m x'", None)])

    def test_function_definition_does_not_move_the_directory(self):
        for git in ("git commit -m x", "git push"):
            self.both(self.FUNCTIONS, git, judged_in_d=False)

    def test_command_inside_a_function_body_is_still_judged(self):
        self.check([("F", "f() {{ git push origin main; }}", "deny"), ("F", "function f {{ gh pr merge 1; }}", "deny"),
                    ("F", "f() ( git add -A )", "deny"), ("F", "f() {{ cd {M}; git commit -m x; }}", "deny"),
                    ("M", "f() {{ cd {F}; git commit -m x; }}", None), ("F", "f() {{ git status; }}; f", None)])

    # Directory-stack rotation, indexes and -n (bash semantics on the tracked stack), and function definitions in
    # nested positions (2026-11-26, second ground-truth check).
    ROTATE_OUTSIDE = ["pushd {D}; pushd +1; ", "pushd {D}; popd +0; ", "pushd {D}; pushd {S}; popd +1; ",
                      "pushd {D}; popd -1; ", "pushd +1; ", "popd +1; ", "pushd {D}; pushd -0; ",
                      "pushd {D}; pushd +5; popd; ", "pushd {D}; popd +7; popd; ", "popd -3; ", "pushd -n {D}; ",
                      "(pushd {D}; pushd +1; pushd +1); ", "bash -c 'pushd {D}; pushd +1; GIT'"]
    ROTATE_INSIDE = ["pushd {D}; pushd +0; ", "pushd {D}; pushd {S}; pushd +1; ", "pushd {D}; popd -0; ",
                     "pushd {D}; pushd {S}; pushd +2; popd; popd; ", "pushd {D}; popd -n; ", "pushd -n {D}; pushd; ",
                     "pushd -n {D}; popd; ", "pushd {D}; (pushd +1); ", "bash -c 'pushd {D}; pushd +1; pushd +1; GIT'",
                     "pushd {D}; pushd {S}; pushd -1; "]
    NESTED_FUNCTIONS = ["{{ f() {{ cd {D}; }}; }}; ", "if true; then f() {{ cd {D}; }}; fi; ",
                        "while true; do f() {{ cd {D}; }}; break; done; ", "! f() {{ cd {D}; }}; ",
                        "time f() {{ cd {D}; }}; ", "{{ function f {{ cd {D}; }}; }}; ", "f() {{ g() {{ cd {D}; }}; }}; ",
                        "(f() {{ cd {D}; }}); ", "bash -c 'f() {{ cd {D}; }}; GIT'", "case x in x) f() {{ cd {D}; }} ;; esac; ",
                        "if true; then function f() {{ cd {D}; }}; fi; ", "{{ f() ( cd {D} ); }}; "]

    def test_directory_stack_rotation_and_indexes(self):
        for git in ("git commit -m x", "git push"):
            self.both(self.ROTATE_OUTSIDE, git, judged_in_d=False)
            self.both(self.ROTATE_INSIDE, git, judged_in_d=True)

    def test_function_definition_in_a_nested_position(self):
        for git in ("git commit -m x", "git push"):
            self.both(self.NESTED_FUNCTIONS, git, judged_in_d=False)

    def test_denied_command_in_a_nested_function_body(self):
        self.check([("F", "if true; then f() {{ git push origin main; }}; fi", "deny"),
                    ("F", "{{ g() {{ f() {{ gh pr merge 1; }}; }}; }}", "deny"), ("F", "time f() {{ git add -A; }}", "deny"),
                    ("F", "! function f {{ git push --force origin x; }}", "deny"),
                    ("F", "while true; do f() {{ cd {M}; git commit -m x; }}; break; done", "deny"),
                    ("M", "while true; do f() {{ cd {F}; git commit -m x; }}; break; done", None)])

    def test_time_keyword_is_a_head_word(self):
        self.check([("M", "time {{ f() {{ cd {F}; }}; }}; git commit -m x", "deny"),
                    ("F", "time {{ f() {{ cd {M}; }}; }}; git commit -m x", None),
                    ("M", "time ! f() {{ cd {F}; }}; git commit -m x", "deny"),
                    ("F", "time cd {M}; git commit -m x", "deny"), ("M", "time cd {F}; git commit -m x", None),
                    ("F", "time -p pushd {M}; git commit -m x", "deny"),
                    ("F", "time {{ cd {M}; }}; git commit -m x", "deny"),
                    ("M", "time git status; git commit -m x", "deny"), ("F", "time git status; git commit -m x", None)])

    def test_a_newline_after_an_operator_continues_the_command(self):
        # the reviewer's third look: a newline right after `|` ended the pipeline for the brake
        self.check([("M", "cat /dev/null |\n{{ cd {F}; }}; git commit -m x", "deny"),
                    ("F", "cat /dev/null |\n{{ cd {M}; }}; git commit -m x", None),
                    ("M", "cat /dev/null | # note\n{{ cd {F}; }}; git commit -m x", "deny"),
                    ("M", "true &&\ncd {F}; git commit -m x", None), ("F", "false ||\ncd {M}; git commit -m x", "deny"),
                    ("F", "{{ cd {M}; }} |\ncat\ngit commit -m x", None), ("F", "cd {M} &&\ntrue\ngit commit -m x", "deny"),
                    ("M", "cd {F}\ngit commit -m x", None), ("M", "cd {F} \\\n&& git commit -m x", None),
                    ("M", "git \\\ncommit -m x", "deny"), ("F", "git \\\ncommit -m x", None),
                    ("M", "cat <<EOF |\nx\nEOF\n{{ cd {F}; }}; git commit -m x", "deny")])

    def test_pushd_n_without_an_operand_moves_nothing(self):
        self.check([("M", "pushd {F}; pushd -n; git commit -m x", None), ("F", "pushd {M}; pushd -n; git commit -m x", "deny")])

    def test_push_on_main_follows_the_directory(self):
        for c in DENY_ON_MAIN:
            self.check([("F", "cd {M} && " + c, "deny"), ("M", "(cd {F}); " + c, "deny"),
                        ("M", "sh -c 'cd {F}'; " + c, "deny"), ("M", "cd {F} && " + c, None),
                        ("F", "(cd {M}); " + c, None)])
        self.check([("F", "cd -- {M} && git push origin HEAD", "deny"), ("M", "cd -- {F} && git push origin HEAD", None)])

    def test_home_paths_are_judged_in_the_real_directory(self):
        import os
        from unittest import mock
        with mock.patch.dict(os.environ, {"HOME": self.T}):   # HOME = the fixture folder, never the developer's
            self.check([
                ("F", "cd ~/main && git commit -m x", "deny"), ("F", "git -C ~/main commit -m x", "deny"),
                ("F", 'cd "$HOME/main" && git commit -m x', "deny"), ("F", "cd ${{HOME}}/main && git push", "deny"),
                ("F", "cd ~ && cd main && git commit -m x", "deny"),
                ("M", "cd ~/feature && git commit -m x", None), ("M", "git -C ~/feature commit -m x", None),
                ("M", 'cd "$HOME/feature" && git push', None),
            ])

    def test_other_homes_and_variables_stay_unknown(self):
        import os
        from unittest import mock
        with mock.patch.dict(os.environ, {"HOME": self.T}):
            self.check([("M", c, None) for c in (
                "cd ~other/x && git commit -m x", 'cd "$D" && git commit -m x', "cd $HOMEX/main && git commit -m x",
                "cd ~/$X && git commit -m x", "git -C ~other/main commit -m x")])


class CommentsAndQuotes(unittest.TestCase):
    """A `#` comment hides only the rest of its own line; quoted operator characters are words (2026-11-25 audit)."""

    def check(self, cases, expected, branch="feature/x"):
        for c in cases:
            with self.subTest(c=c):
                v = cb.decide(c, branch=branch)
                self.assertEqual(v[0] if v else None, expected)

    def test_comment_does_not_hide_later_lines_on_main(self):
        self.check(["# stage\ngit add .\ngit commit -m y", "git status # note\ngit commit -m x",
                    "echo a#b; git commit -m x", "git log --grep=#12; git commit -m x"], "deny", branch="main")

    def test_comment_line_before_a_denied_command(self):
        self.check(["# step\ngh pr merge 1", "# step\ngit push origin main", "# x\ngit add -A",
                    "# x\ngit fetch --depth=1"], "deny")

    def test_quote_characters_inside_a_comment(self):
        self.check(["# don't\ngit push origin main", '# say "hi\ngh pr merge 1', "# a `b\ngit add -A",
                    "# $(x\ngit push --force origin x"], "deny")

    def test_trailing_comment_after_a_denied_command(self):
        self.check(["git push origin main # ok", "gh pr merge 1 # later", "git add -A #all"], "deny")

    def test_innocent_comments_pass(self):
        self.check(["# build\ndotnet build\n# test\ndotnet test", "git status # don't worry\ngit log -1",
                    'echo "#"; git status', 'git commit -m "fix #12"', "git log --grep=#12", "echo a#b",
                    "echo '#'; git status", "echo \\#; git status", "# git push origin main\ngit status"], None)

    def test_quoted_operators_are_words(self):
        self.check(['echo ";" ; git commit -m x', "echo ')' ; git commit -m x"], "deny", branch="main")
        self.check(['git commit -m "a; git push origin main"', 'git commit -m "x) y (z"', 'echo "(" && git status',
                    "git commit -m 'a | git push origin main'", "echo \\; git push origin main",
                    'git commit -m "a && gh pr merge 1"'], None)


class ReservedWords(unittest.TestCase):
    """A command after `if`, `then`, `elif`, `else`, `do`, `while`, `until` or `!` is judged like any other (2026-11-25)."""

    def check(self, cases, expected, branch="feature/x"):
        for c in cases:
            with self.subTest(c=c):
                v = cb.decide(c, branch=branch)
                self.assertEqual(v[0] if v else None, expected)

    def test_command_after_a_reserved_word_is_denied(self):
        self.check(["if true; then gh pr merge 1; fi", "if git push origin main; then echo ok; fi",
                    "if false; then :; elif git add -A; then :; fi", "while git fetch --depth=1; do :; done",
                    "until git push --force origin x; do sleep 1; done", "for b in x; do git push origin main; done",
                    "! git push origin main", "if true; then ! gh pr review 1 --approve; fi",
                    "while true; do pkill dotnet; done", "case x in a) git push origin main ;; esac"], "deny")
        self.check(["if false; then :; else git commit -m x; fi", "! git commit -m x"], "deny", branch="main")
        self.check(["if true; then git reset --hard; fi", "while :; do git clean -fd; done"], "ask")

    def test_innocent_commands_after_reserved_words_pass(self):
        self.check(["if true; then git status; fi", 'while read l; do echo "$l"; done',
                    'for f in a b; do git add "$f"; done', "! grep -q x f", "if git diff --quiet; then echo clean; fi",
                    "case x in a) git status ;; esac", 'git commit -m "if x then git push origin main"',
                    "until git push origin feature/x; do sleep 1; done", "echo then git push origin main",
                    "if true; then git commit -m x; fi"], None)


class Protocol(unittest.TestCase):
    def run_hook(self, payload):
        p = subprocess.run([sys.executable, str(ROOT / "scripts" / "hooks" / "command_brake.py")],
                           input=payload, capture_output=True, text=True, timeout=10)
        return p.returncode, p.stdout

    def decision(self, tool, tool_input):
        rc, out = self.run_hook(json.dumps({"tool_name": tool, "tool_input": tool_input}))
        self.assertEqual(rc, 0)
        return json.loads(out)["hookSpecificOutput"]["permissionDecision"] if out else None

    def test_deny_and_ask_json(self):
        self.assertEqual(self.decision("Bash", {"command": "gh pr merge 1"}), "deny")
        self.assertEqual(self.decision("Bash", {"command": "git clean -fd"}), "ask")

    def test_every_shell_tool_is_braked(self):
        for tool in ("Bash", "Monitor", "PowerShell", "mcp__terminal__run_in_terminal"):
            self.assertEqual(self.decision(tool, {"command": "gh pr merge 1 --merge"}), "deny", tool)
            self.assertIsNone(self.decision(tool, {"command": "git status"}), tool)
        self.assertEqual(self.run_hook(json.dumps({"tool_name": "Monitor", "tool_input": "x"})), (0, ""))

    def test_auto_merge_tool_is_denied(self):
        self.assertEqual(self.decision("mcp__ccd_pr__set_auto_merge", {}), "deny")

    def test_other_tools_and_bad_input_pass(self):
        self.assertIsNone(self.decision("Read", {}))
        self.assertEqual(self.run_hook("not json"), (0, ""))
        self.assertEqual(self.run_hook("[1, 2]"), (0, ""))


class RepoSettings(unittest.TestCase):
    """The brake is on for everyone who opens the repository: .claude/settings.json registers it as a PreToolUse hook
    for Bash and the auto-merge tool, and the registered command, run the way Claude Code runs it, denies a merge."""

    def hooks(self):
        settings = json.loads((ROOT / ".claude" / "settings.json").read_text(encoding="utf-8"))
        return [(e.get("matcher", ""), h) for e in settings.get("hooks", {}).get("PreToolUse", [])
                for h in e.get("hooks", []) if h.get("type") == "command" and "scripts/hooks/command_brake.py" in h.get("command", "")]

    def entries(self):
        return [(m, h["command"]) for m, h in self.hooks()]

    def run_registered(self, payload, env_extra=None, path=None):
        """Every registered command, run the way Claude Code runs it: bash -c, the hook's own timeout."""
        import os
        hooks = self.hooks()
        self.assertTrue(hooks, "command_brake.py is not a PreToolUse hook in .claude/settings.json")
        env = {**os.environ, "CLAUDE_PROJECT_DIR": str(ROOT), **(env_extra or {})}
        if path is not None:
            env["PATH"] = path
        import shutil
        bash = shutil.which("bash")
        if not bash:
            self.skipTest("no bash on this machine (Claude Code runs hooks with bash; CI has it)")
        return [subprocess.run([bash, "-c", h["command"]], input=payload.encode("utf-8"), capture_output=True,
                               timeout=h["timeout"], env=env) for _, h in hooks]

    def decision_of(self, p):
        self.assertEqual(p.returncode, 0, p.stderr)
        self.assertTrue(p.stdout, "the brake printed nothing")
        return json.loads(p.stdout)["hookSpecificOutput"]["permissionDecision"]

    def test_hook_is_synchronous_with_a_real_timeout(self):
        # an async hook's decision blocks nothing; a tiny timeout kills the brake before it answers (Codex R1-2)
        for _, h in self.hooks():
            self.assertFalse(h.get("async"), "the brake must not be async")
            self.assertFalse(h.get("asyncRewake"), "the brake must not run in the background (Codex R2-2)")
            self.assertTrue(isinstance(h.get("timeout"), (int, float)) and 5 <= h["timeout"] <= 30, h.get("timeout"))

    def test_decision_survives_a_non_utf8_console(self):
        # Codex R1-1: under cp1252 the Turkish reason raised UnicodeEncodeError and the decision was lost
        payload = json.dumps({"tool_name": "Bash", "tool_input": {"command": "gh pr merge 1 --merge"}}, ensure_ascii=False)
        cp1252 = {"PYTHONIOENCODING": "cp1252", "PYTHONUTF8": "0", "LC_ALL": "C"}
        for p in self.run_registered(payload, cp1252):
            self.assertEqual(self.decision_of(p), "deny")
            p.stdout.decode("ascii")   # the decision itself is plain ASCII
        # input side: UTF-8 bytes that cp1252 cannot decode (Á = C3 81) must not make the brake pass a push to main
        payload = json.dumps({"tool_name": "Bash", "tool_input": {"command": "echo Á 中文 && git push origin main"}},
                             ensure_ascii=False)
        for p in self.run_registered(payload, cp1252):
            self.assertEqual(self.decision_of(p), "deny")

    def test_a_failing_brake_runs_once_and_stays_failed(self):
        # exec: when the script itself fails, the next interpreter must not re-run it on an empty stdin and hide it
        import tempfile
        with tempfile.TemporaryDirectory() as d:
            fake = pathlib.Path(d, "scripts", "hooks", "command_brake.py")
            fake.parent.mkdir(parents=True)
            fake.write_text("import pathlib, sys\nwith open(pathlib.Path(__file__).with_name('runs'), 'a') as f:\n"
                            "    f.write('x')\nsys.exit(1)\n")
            for p in self.run_registered("{}", {"CLAUDE_PROJECT_DIR": d}):
                self.assertNotEqual(p.returncode, 0)
            self.assertEqual(fake.with_name("runs").read_text(), "x" * len(self.hooks()))

    def test_no_usable_python_passes_with_a_warning(self):
        import os, tempfile
        with tempfile.TemporaryDirectory() as d:
            for name in ("python3", "python"):
                stub = pathlib.Path(d, name)
                stub.write_text("#!/bin/sh\nexit 1\n")
                stub.chmod(0o755)
            for p in self.run_registered("{}", path=d + os.pathsep + os.environ.get("PATH", "")):
                # exit 0 stderr is not shown in the normal flow; systemMessage is (Codex R2-1). No decision: it passes.
                self.assertEqual(p.returncode, 0, p.stderr)
                out = json.loads(p.stdout)
                self.assertIn("brake is off", out.get("systemMessage", ""))
                self.assertNotIn("hookSpecificOutput", out)

    def test_probe_requires_python_3_7(self):
        # the real probe expression from the registered command, run with a controlled sys.version_info (Codex R2-3)
        import re
        for _, command in self.entries():
            # exactly one probe, and it is the one whose success execs the brake
            probes = re.findall(r"\"\$p\" -c '([^']*)' </dev/null >/dev/null 2>&1 && exec \"\$p\" ", command)
            self.assertEqual(len(probes), 1, "the registered command must hold exactly one probe that guards exec")
            self.assertEqual(len(re.findall(r"version_info", command)), 1, "a second version probe would go untested")
            probe = probes[0]
            for version, ok in (((3, 6, 15), False), ((3, 7, 0), True), ((3, 12, 1), True), ((2, 7, 18), False)):
                code = f"import sys; sys.version_info = {version!r}; exec({probe!r})"
                rc = subprocess.run([sys.executable, "-c", code], capture_output=True, timeout=20).returncode
                self.assertEqual(rc == 0, ok, f"probe on {version}: exit {rc}")

    def test_broken_python3_falls_back_before_reading_input(self):
        # a python3 that exists but does not run (the Windows Store alias), or runs but is older than 3.7, must not eat
        # stdin or end the brake: the next interpreter answers
        for body in ("cat >/dev/null\nexit 49\n",
                     'case "$*" in *version_info*) exit 1;; esac\ncat >/dev/null\nexit 0\n'):
            with self.subTest(stub=body.splitlines()[0]):
                self.fallback_case(body)

    def fallback_case(self, body):
        import os, tempfile
        payload = json.dumps({"tool_name": "Bash", "tool_input": {"command": "gh pr merge 1 --merge"}})
        with tempfile.TemporaryDirectory() as d:
            stub = pathlib.Path(d, "python3")
            stub.write_text("#!/bin/sh\n" + body)
            stub.chmod(0o755)
            try:
                os.symlink(sys.executable, pathlib.Path(d, "python"))
            except (OSError, NotImplementedError):
                self.skipTest("no symlinks on this machine")
            for p in self.run_registered(payload, path=d + os.pathsep + os.environ.get("PATH", "")):
                self.assertEqual(self.decision_of(p), "deny")

    def test_registered_for_every_braked_tool(self):
        import re
        entries = self.entries()
        self.assertTrue(entries, "command_brake.py is not a PreToolUse hook in .claude/settings.json")
        covers = lambda m, tool: m in ("", "*") or re.fullmatch(m, tool) is not None   # "" and "*" mean every tool
        for tool in sorted(cb.SHELL_TOOLS | cb.DENY_MCP):
            self.assertTrue(any(covers(m, tool) for m, _ in entries), f"no brake matcher covers {tool}")

    def test_checkout_without_the_script_passes(self):
        import tempfile
        payload = json.dumps({"tool_name": "Bash", "tool_input": {"command": "git status"}})
        with tempfile.TemporaryDirectory() as empty:
            for p in self.run_registered(payload, {"CLAUDE_PROJECT_DIR": empty}):
                self.assertEqual((p.returncode, p.stdout), (0, b""), p.stderr)

    def test_registered_command_denies_a_merge(self):
        payload = json.dumps({"tool_name": "Bash", "tool_input": {"command": "gh pr merge 1 --merge"}})
        for p in self.run_registered(payload):
            self.assertEqual(self.decision_of(p), "deny")


if __name__ == "__main__":
    unittest.main()
