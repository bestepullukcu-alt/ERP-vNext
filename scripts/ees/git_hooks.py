#!/usr/bin/env python3
"""EES git hooks -- the second net behind the command brake (owner's decision, 2026-11-26).

The command brake reads a command's text and works out where the shell will be; that is a net against agent habit,
not a proof. The `pre-commit` hook asks git itself, at the moment of the commit: on main/master the commit is refused,
for every tool and every person, whatever the text looked like.

    python3 scripts/ees/git_hooks.py check      read-only; exit 0 = installed and current, 1 = not
    python3 scripts/ees/git_hooks.py install    writes <git hooks folder>/pre-commit; a person runs it, once per clone

One copy serves every worktree of the clone (git's hooks folder is shared). `install`:
  - never overwrites a hook this tool did not write (exit 2: a person decides),
  - never changes git configuration,
  - writes only into the hooks folder git uses, and only when that folder lies inside the clone's own git folder
    (the default `hooks`, or a `core.hooksPath` inside it); a hooks folder somewhere else (`core.hooksPath` pointing
    into the working tree or at a folder shared between repositories) is refused (exit 2),
  - replaces only a file it knows: this version, or an earlier version listed in OLDER; a copy that carries the
    marker line but was changed by hand is left alone like any other person's hook,
  - writes the hook with LF line ends (a CRLF checkout of the source must not break `#!/bin/sh`).
The installed file is a full copy, so a worktree on an older branch is covered too; after the source changes,
`check` says "eski" until `install` is run again.

Known limits: `git commit --no-verify` skips every hook (the brake refuses that flag for agents); only `git commit`
runs pre-commit, so a merge, a fast-forward, a reset or `git update-ref` can still move main (the same scope as the
brake's rule); a person can delete the file or switch hooks off through git configuration, an alias or an
environment variable (intent, not habit; the brake refuses the usual spellings); `check` reads the file, it cannot
see a hook switched off that way.
"""
from __future__ import annotations

import hashlib
import os
import pathlib
import subprocess
import sys
import tempfile

MARKER = "EES-HOOK main-commit-guard"
OLDER: tuple = ()   # sha256 of earlier released versions of the hook text: only these are replaced as "eski"
SOURCE = pathlib.Path(__file__).resolve().parents[1] / "hooks" / "git-pre-commit.sh"
STATES = {
    "ok": "TAMAM ana dal kancası kurulu ve güncel",
    "missing": "EKSİK ana dal kancası kurulu değil; kişi bir kez koşar: python3 scripts/ees/git_hooks.py install",
    "stale": "ESKİ ana dal kancası kurulu ama kaynağıyla aynı değil; kişi yeniden koşar: python3 scripts/ees/git_hooks.py install",
    "foreign": "YABANCI kanca klasöründe bu aracın yazmadığı bir pre-commit var; üzerine yazılmaz, kişi karar verir",
    "edited": "DEĞİŞMİŞ ana dal kancası elle değiştirilmiş; üzerine yazılmaz, kişi karar verir (dosyayı silip yeniden kurabilir)",
    "elsewhere": "BAŞKA YER kanca klasörü deponun kendi git klasöründe değil (core.hooksPath); oraya yazılmaz, kişi karar verir",
    "norepo": "DEPO DEĞİL burada bir git deposu yok",
}


def git(repo: str, *args: str) -> str:
    try:
        out = subprocess.run(["git", "-C", repo, *args], capture_output=True, text=True, timeout=20)
    except Exception:
        return ""
    return out.stdout.strip() if out.returncode == 0 else ""


def wanted() -> str:
    """The hook text to install: the source with LF line ends."""
    return SOURCE.read_text(encoding="utf-8").replace("\r\n", "\n")


def target(repo: str):
    """(path of the pre-commit file, True when its folder lies inside the clone's own git folder) or (None, False)."""
    hooks, common = git(repo, "rev-parse", "--git-path", "hooks"), git(repo, "rev-parse", "--git-common-dir")
    if not hooks or not common:
        return None, False
    absolute = lambda p: os.path.realpath(p if os.path.isabs(p) else os.path.join(repo, p))
    hooks, common = absolute(hooks), absolute(common)
    return pathlib.Path(hooks, "pre-commit"), os.path.commonpath([hooks, common]) == common


def state(repo: str) -> str:
    path, inside = target(repo)
    if path is None:
        return "norepo"
    if not inside:
        return "elsewhere"
    if not os.path.lexists(str(path)):
        return "missing"
    if path.is_symlink() or not path.is_file():
        return "foreign"
    try:
        raw = path.read_bytes()   # bytes: a CRLF copy is not the hook, git cannot run it
    except OSError:
        return "foreign"
    if raw.split(b"\n")[1:2] != wanted().encode("utf-8").split(b"\n")[1:2]:   # the marker line, where this tool writes it
        return "foreign"
    executable = os.name == "nt" or os.access(str(path), os.X_OK)   # git for Windows does not need the bit
    if raw == wanted().encode("utf-8"):
        return "ok" if executable else "stale"
    return "stale" if hashlib.sha256(raw).hexdigest() in OLDER else "edited"


def install(repo: str) -> str:
    """Write the hook when it is missing or stale; return the state afterwards."""
    before = state(repo)
    if before not in ("missing", "stale"):
        return before
    path, _ = target(repo)
    path.parent.mkdir(parents=True, exist_ok=True)
    fd, tmp = tempfile.mkstemp(prefix=".pre-commit.", dir=str(path.parent))
    try:
        with os.fdopen(fd, "w", encoding="utf-8", newline="\n") as fh:
            fh.write(wanted())
        os.chmod(tmp, 0o755)
        os.replace(tmp, str(path))
    except Exception:
        if os.path.exists(tmp):
            os.unlink(tmp)
        raise
    return state(repo)


def main(argv: list[str]) -> int:
    if len(argv) < 2 or argv[1] not in ("check", "install") or len(argv) > 3:
        print("kullanım: git_hooks.py check|install [depo klasörü]", file=sys.stderr)
        return 2
    repo = argv[2] if len(argv) == 3 else os.getcwd()
    result = install(repo) if argv[1] == "install" else state(repo)
    out = STATES[result]
    try:
        print(out)
    except UnicodeEncodeError:   # a console that cannot print Turkish letters: the state word still gets through
        print(out.encode("ascii", "replace").decode("ascii"))
    if result == "ok":
        return 0
    return 2 if argv[1] == "install" and result in ("foreign", "edited", "elsewhere", "norepo") else 1


if __name__ == "__main__":
    sys.exit(main(sys.argv))
