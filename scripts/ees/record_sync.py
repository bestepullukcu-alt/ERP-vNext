#!/usr/bin/env python3
"""EES record sync -- the record folder as a copy of a PRIVATE git repository, shared by two computers.

The EES record (ct.md, lanes/*.md, inboxes/*.md, carry/*, requests/*) lives outside this repository, in the folder
named on the first line of ~/.config/ees/paths. This tool makes that folder a git repository on the branch `records`
and keeps it equal with one remote (`origin`). Record files are append-only, and two computers may add lines to the
end of the same file at the same time: `.gitattributes` gives `*.md`, `carry/*` and `requests/*` the union merge,
which keeps the lines of both sides.

    python3 scripts/ees/record_sync.py init --remote <address> [--scan <command>] [--record <folder>] [--paths <file>]
    python3 scripts/ees/record_sync.py clone --remote <address> [--record <folder>] [--paths <file>]
    python3 scripts/ees/record_sync.py sync [--scan <command>] [--record ...] [--paths ...] [--station <code>]
    python3 scripts/ees/record_sync.py watch [--interval 20] [--max-minutes 600] [--max-rounds N] [--scan <command>]
    python3 scripts/ees/record_sync.py status [--record ...] [--paths ...]

init    the FIRST computer. A remote that already holds `records` is refused ("use clone"), unless this very
        repository already shares its history: init may be run again on its own copy. A folder that is no
        repository yet: `git init`, branch `records`, the repository settings below, `.gitattributes` with exactly
        the tool's union lines, a first commit of the allowed paths, `origin`, then (with --scan, the scan first)
        the push. A folder that already is a repository only gets what it lacks; no history is rewritten, an
        `origin` pointing elsewhere is not changed (refused).
clone   the SECOND computer. The record folder must be missing (its parent existing) or empty; a folder with
        anything in it is refused and nothing in it is touched (one exception: a folder holding only the `.git` of
        an earlier clone of the same address that never got its files may be taken up again, but only after that
        `.git` was looked at without running git in it: a real folder, a config holding only the keys git init and
        this tool write and the same address, no info/attributes, alternates, config.worktree or commondir, no hook
        but the .sample files, a regular HEAD; otherwise exit 2 "yarım kopyanın içi beklenen gibi değil (N fark)"). The repository and
        its settings are made first, only refs/heads/records is fetched, the incoming tree is checked (below), and
        only then are the files written, then the empty folders lanes/, inboxes/, carry/, requests/ (git carries no
        empty folder). A refused tree leaves only `.git` in the folder: the tool deletes nothing.
sync    (1) checks the record folder (below) and stages ONLY the regular files under ct.md, lanes/, inboxes/,
        carry/, requests/ and .gitattributes, each by its explicit path (as 100644); any other file is left alone
        and only counted ("N izinsiz dosya"), never named; (2) one commit when something is staged
        (`kayıt: <station> · <date time>`); (3) fetch of refs/heads/records only, the incoming tree is checked, then
        merged without touching the working tree (MERGE below); a real conflict changes no file, exit 4, nothing is
        sent; a remote `records` from another root (no common history) is not merged at all;
        (4) with --scan the command is checked, then run in the record folder before anything is sent; an exit
        other than 0, a warning count above 0 or a timeout sends nothing, exit 2; (5) push to refs/heads/records;
        when a push fails, git's text is not read: a fetch probes the remote; reachable means refused (the other
        computer was first, a lock on the remote) and steps 3-5 repeat, at most 3 pushes in all, then exit 3
        "uzak ulaşılabilir ama gönderme 3 kez reddedildi"; (6) a fetch that fails: the commit stays local, exit 3
        "uzak depo yok ya da ağ yok". Lines removed or changed (not appended) are not blocked; sync reports them,
        on this side ("N satır silindi/değişti") and in what came from the remote ("uzaktan N satır silindi/değişti").
watch   sync in a bounded loop, in this process (no recursion; its children are git and the --scan command, which
        is checked and runs before every send as in sync). One instance per record folder: the lock
        .git/ees-sync.lock holds the pid; a lock whose pid is dead is taken over by exactly one process (the one
        that holds the takeover guard and renames the old lock away). A file `.ees-sync-stop` in the record folder ends the loop
        cleanly (the file is left for the person to remove); so does --max-minutes (a fraction is allowed, at least
        0.01). It stops at the first refusal (2) or conflict (4); a waiting round (3) does not stop it.
status  branch, ahead / behind against the last known remote state (no network), last successful sync, files
        waiting, lock state, and on a second line whether a merge note was left (yarım kalmış birleştirme notu:
        evet / hayır). No name, e-mail, remote address or full path is printed (the home folder as ~).

TREE CHECK. The same rules hold for what comes from the remote (before every merge, and in clone before any file
is written) and for what this computer would send. Any of them refuses with exit 2; nothing is merged or sent, no
record file changes; the message names the first kind of problem and its count, never a file name:
  a. a path outside the allowed list (allowed(): the one function the local staging uses too; locally such a
     file is not a problem, it is only counted and never staged);
  b. a mode other than 100644 (a link 120000, a submodule 160000, an executable 100755); locally: a link, a
     folder replaced by a link, anything but a regular file;
  c. a path part that starts with `.` (only the root `.gitattributes` is allowed; `.gitignore`, `.gitmodules`,
     `lanes/.gitattributes`, `..`, `.git` are not);
  d. two paths equal under case folding and Unicode NFC (within the tree, or against a differently written path
     of the local HEAD);
  e. a file of the common ancestor that the incoming tree lacks (a record file deleted or renamed); locally: a
     file of HEAD that is missing (the record is only added to); a first clone has no ancestor, so it cannot
     see a deletion that happened before it;
  f. a root `.gitattributes` whose bytes are not exactly the tool's.
  Locally also: a file of an allowed path with more than one name (a hard link, st_nlink > 1) is refused
  ("birden çok ada bağlı dosya"): it would write into, or read from, a file outside the record.
MERGE (S15). Chats add lines to record files with `>>` at any moment and take no lock, so no step may put a record
file back to an earlier state: `git merge`, `git reset --hard`, `git stash`, `git checkout <file>` and `merge --abort`
never run in the record folder (clone's first checkout into an empty folder is the one exception). Instead:
  1. the merged commit M is made without the working tree: the remote's commit when ours is its ancestor, else
     `git merge-tree --write-tree` (union from the checked .gitattributes) and `git commit-tree` with both parents,
     the tool's identity and the message `git merge` wrote before; a conflict there is exit 4, no file changed;
  2. for EVERY path that differs between HEAD and M, before anything is written: the local file must begin with
     its content in HEAD (H); one that does not (someone edited it in between) means no file changes in this
     round: what is local is recorded again and the merge recomputed, at
     most 3 merges per sync (MERGE_ATTEMPTS, shared by all push attempts), then exit 3 "BEKLİYOR · kayıt o sırada
     yazılıyordu", which does not stop watch;
  3. `.git/ees-merge-pending` (0600, created exclusively) gets the old HEAD and M;
  4. every changed path, reached without following a link (an open folder for each part, O_NOFOLLOW, a regular
     file with one name; a missing folder is made; a name in a folder on the way that differs from the path's
     part only in case or Unicode form refuses, exit 2, nothing written there): when N (the content in M) continues H,
     only the rest of N is appended, in one O_APPEND write (a line feed first when lines added here end without
     one); otherwise (a line the remote removed or changed, a cut-off tail included: S17 F1) N plus the lines
     added here but not recorded yet is written to a file in .git, what came to the old
     file meanwhile is added, the file is put in place with os.replace (keeping the old mode), and what is still
     written into the old file is carried to the end of the new one until nothing came for 300 ms (at most 3 s);
     a file M adds is created exclusively (made here meanwhile: handled as a file whose H is empty); a file
     edited after step 2 (no longer beginning with H) gets the three-way union of its own bytes, H and N
     (`git merge-file --union` reading open descriptors /dev/fd/N of nameless copies, never a name; refused
     where /dev/fd does not exist), no line of either side dropped) put in place the same way (S17 F2); content git
     cannot merge line by line is exit 4 naming the file, the note stays;
  5. `git read-tree M` (the index only) and `git update-ref refs/heads/records M <old HEAD>`, then the pending
     file goes. A record file that cannot be written (disk full, no permission) ends with exit 2 and one line: a
     part may have been written, a person looks; the note stays and nothing repairs that part.
  6. a sync that finds the pending file deals with it first: HEAD at M drops it; HEAD at the old commit finishes
     steps 4-5 ONLY when the note is (a) a fast-forward: the old commit is an ancestor of M and M is the remote's
     tracking commit or one of its ancestors, or (b) a merge: M has exactly two parents, the old commit first, the
     second the remote's tracking commit or an ancestor of it, and M's tree is that merge computed again (same
     merge-tree, same .gitattributes check). Checked before any file is touched; anything else is exit 4 and
     nothing changes, the note stays: a note cannot wind the branch back, drop a local commit that was not sent or
     bring in a commit the remote never had. When the note is finished, a file counts as done only where that is
     unambiguous: the rest of N found after H (append; S19: found anywhere in a file edited since, so it is
     neither written nor merged again), or the file beginning with N while not with H
     (replacement); a file edited meanwhile gets the union of step 4, so an edit never blocks the note for good
     (no endless exit 3). A finished note reports the lines the remote removed or changed like any merge; the
     lines removed or changed by every local commit a sync makes (a refresh during the merge included) are
     counted into one warning (S17 F3). A pending file that is not two full object ids is exit 2.
  git older than 2.38 (no merge-tree --write-tree) is refused before anything is done.
REPOSITORY SETTINGS, written by init and clone and restored at the start of every sync: core.symlinks=false,
core.protectHFS=true, core.protectNTFS=true, remote.origin.tagOpt=--no-tags, remote.origin.fetch limited to
refs/heads/records. Every git call carries a fixed prefix that switches off what a person's global setting could
add (signing, following tags, submodules, the ext:: transport, links, hooks, global ignore and attribute files,
fsmonitor). A git call that stays on this computer runs without the person's global and system settings at all
(GIT_CONFIG_GLOBAL is the null device, GIT_CONFIG_NOSYSTEM=1; a merge driver, filter or external diff there would
run); only the network calls (fetch, push, the remote probe) keep the global setting, for the credential helper
and ssh, under the same prefix. Settings injected through the environment (GIT_CONFIG_COUNT, GIT_CONFIG_KEY_n,
GIT_CONFIG_VALUE_n, GIT_CONFIG_PARAMETERS) are removed for every call. Refs are always written in
full (refs/heads/records, refs/remotes/origin/records): a tag named `records` or `origin/records` changes nothing.
Line counts use `git diff --text --no-textconv --no-ext-diff -U0` (the old side of every hunk), which no attribute
can hide; `--numstat` is not used, it prints "-" for a file git calls binary even with --text.
SCAN COMMAND, checked before every run: the program is an absolute path or a bare name found on the absolute
entries of PATH, its real path is outside the record folder and its file name is python, python3 or python3.N
(no env, sh, xargs, find ...); before the script only the flags -B -I -E -s -u (alone or together, -BI); the first
argument that is no flag is the script: an absolute path of an existing regular file outside the record folder; no
argument holds a blank, a tab or a line feed; every further argument (and the value of --name=value) is refused
when it is relative and names something that exists in the record folder, or absolute and inside it; -m and -c
(also inside a cluster of short flags) are refused. The scan runs with the program's absolute path and without any
environment variable whose name starts with PYTHON. A refusal names its kind (program, bayrak, betik yolu, boşluk,
kayıt klasörü içi, göreli yol).

TRUST BOUNDARY. Anyone who can write to the remote can add lines to any record file: the tool keeps the SHAPE of
the tree (no file outside the list, no link, no hidden file, no deletion, the tool's attributes) and cannot tell who
wrote a line. Remaining risk: a line removed or changed while its file stays is only reported, not refused, on
purpose: a legitimate append to a file whose last line had no line feed also shows as one changed line.

The record folder is --record, or else the first non-empty line of the --paths file (default ~/.config/ees/paths);
nothing is guessed when it is missing (exit 2). The folder must be the top of its own repository. Every command
works on the branch `records` only: any other branch (main, master, another name) or a detached HEAD is refused.
There is no --force, no rebase, no reset, no history rewrite, no merge of unrelated histories. Every commit the tool
makes (merge commits included) has the author and committer ees-kayit-<station code, or x> / ees-kayit@invalid,
whatever git is set to: no person's identity enters the record. Every git call and the scan have a timeout.
sync and init take the same lock as watch, so a manual sync while watch runs ends 5.

Exit codes: 0 done · 2 refused (settings, branch, tree check, scan, usage) · 3 remote not reachable (the record
waits locally) · 4 merge conflict · 5 another instance is running.

Known limits: the lock's pid is checked for life, not for identity (a reused pid keeps a stale lock until it ends);
a takeover guard left by a process that died during the takeover blocks takeovers for a minute, and two processes
clearing such an old guard at the same moment are not ordered; on Windows the life check goes through the Win32 API, os.devnull stands in for
/dev/null, and nothing was measured there; the scan sees only what the command prints (`N uyarı` and `::warning`
lines are counted), and a program that reads from its working folder on its own (not through an argument) is not
caught; a scan that times out is ended with its process group (POSIX), a process that left that group survives; a
git call that times out is ended alone (its own children, such as ssh, are not followed: git is not put in a group
of its own, so it can still ask the terminal). The local check refuses a hidden file in an allowed folder, with one
exception (S9): a regular file named exactly `.DS_Store` (what Finder leaves) is skipped there and never sent;
the same name coming from the remote is refused. MERGE: a writer that opened a record file before its replacement
and writes into it more than 300 ms after the last byte the tool carried over loses that write (a `>>` opens, writes
and closes in far less); on Windows a file that is open cannot be replaced (os.replace fails: exit 2, the pending
file stays) and nothing there was measured; a resumed append is recognised by finding the appended rest after H,
so a line written here with exactly the same bytes would count as that rest; a write that failed half way (disk
full) may leave a part of a line, and the next sync, which finishes the note, appends the whole rest after it (the
part stays: a person removes it); a twin name is looked for in the folder listing, so a twin made after that look
and before the write is not seen; the line-by-line merge of a file edited during a merge needs /dev/fd (macOS,
Linux): on Windows that case is refused (exit 2, the note stays) and nothing there was measured.
"""
import sys

sys.dont_write_bytecode = True   # before any other import: no .pyc left behind

import argparse      # noqa: E402
import datetime      # noqa: E402
import os            # noqa: E402
import re            # noqa: E402
import shlex         # noqa: E402
import shutil        # noqa: E402
import signal        # noqa: E402
import stat          # noqa: E402
import subprocess    # noqa: E402
import time          # noqa: E402
import unicodedata   # noqa: E402
from pathlib import Path   # noqa: E402

BRANCH = "records"
BRANCH_REF = "refs/heads/records"
REMOTE = "origin"
REMOTE_REF = "refs/remotes/origin/records"
FETCH_SPEC = f"+{BRANCH_REF}:{REMOTE_REF}"
PUSH_SPEC = f"HEAD:{BRANCH_REF}"
ALLOWED_FILES = ("ct.md", ".gitattributes")
ALLOWED_DIRS = ("lanes/", "inboxes/", "carry/", "requests/")
ATTRIBUTE_LINES = ("*.md merge=union", "carry/* merge=union", "requests/* merge=union")
ATTRIBUTES_TEXT = "".join(line + "\n" for line in ATTRIBUTE_LINES)
FILE_MODE = "100644"
STOP_FILE = ".ees-sync-stop"
# S9: what the operating system leaves behind in this computer's folder. Only a REGULAR file of exactly this name is
# skipped locally (not a problem, not staged, never sent); a folder or a link by that name stays a problem, and in an
# incoming tree the name is refused like every other hidden file. No other name is added here.
LOCAL_JUNK = frozenset({".DS_Store"})
LOCK_NAME = "ees-sync.lock"
LAST_NAME = "ees-sync-last"
IDENTITY_NAME = "ees-kayit-{}"
IDENTITY_EMAIL = "ees-kayit@invalid"
LOCAL_TIMEOUT = 60          # seconds, any git call that stays on this computer
NETWORK_TIMEOUT = 120       # ls-remote, fetch and push
SCAN_TIMEOUT = 600
PUSH_ATTEMPTS = 3
GIT_MINIMUM = (2, 38)       # git merge-tree --write-tree
STALE_UNREADABLE_LOCK = 60  # seconds: a lock without a readable pid is taken over only after this
STATION_SHAPE = re.compile(r"^[A-Za-z0-9._-]{1,20}$")
SCAN_COUNT = re.compile(r"(\d+) uyar(?:ı|\\u0131)")
# what would point git somewhere else than the record folder, or put a person's identity on a commit
SCRUBBED_ENV = ("GIT_DIR", "GIT_WORK_TREE", "GIT_INDEX_FILE", "GIT_OBJECT_DIRECTORY", "GIT_COMMON_DIR",
                "GIT_ALTERNATE_OBJECT_DIRECTORIES", "GIT_NAMESPACE", "GIT_PREFIX", "GIT_AUTHOR_NAME",
                "GIT_AUTHOR_EMAIL", "GIT_COMMITTER_NAME", "GIT_COMMITTER_EMAIL", "EMAIL")
# before every git call: what a person's global setting could add is switched off (S4)
SAFETY = []
for _key, _value in (("commit.gpgSign", "false"), ("tag.gpgSign", "false"), ("push.followTags", "false"),
                     ("push.recurseSubmodules", "no"), ("submodule.recurse", "false"), ("protocol.ext.allow", "never"),
                     ("core.symlinks", "false"), ("core.hooksPath", os.devnull), ("core.excludesFile", os.devnull),
                     ("core.attributesFile", os.devnull), ("core.fsmonitor", "false")):
    SAFETY += ["-c", f"{_key}={_value}"]
# written by init and clone, restored at the start of every sync (S2)
REPO_SETTINGS = (("core.symlinks", "false"), ("core.protectHFS", "true"), ("core.protectNTFS", "true"),
                 ("remote.origin.tagOpt", "--no-tags"), ("remote.origin.fetch", FETCH_SPEC))
KINDS = ("izinsiz yol", "dosya kipi ya da türü", "nokta ile başlayan ad", "harf/Unicode eşi ad",
         "silinmiş kayıt dosyası", ".gitattributes içeriği")
OUTSIDE, MODE, DOTTED, TWIN, DELETED, ATTRIBUTES = KINDS

OK, REFUSED, OFFLINE, CONFLICT, BUSY = 0, 2, 3, 4, 5


class Stop(Exception):
    """Ends a command: an exit code, one result line and optional reason lines."""

    def __init__(self, code, line, *reasons):
        super().__init__(line)
        self.code = code
        self.lines = [line, *reasons]


class Result:
    def __init__(self, code, out, err):
        self.code = code      # None: the call timed out
        self.out = out
        self.err = err


# ------------------------------------------------------------------------------------------------------ processes
def base_env():
    """The environment without what would redirect git or inject settings (GIT_CONFIG_COUNT / KEY_n / VALUE_n,
    GIT_CONFIG_PARAMETERS)."""
    return {key: value for key, value in os.environ.items()
            if key not in SCRUBBED_ENV and key not in ("GIT_CONFIG_COUNT", "GIT_CONFIG_PARAMETERS")
            and not key.startswith(("GIT_CONFIG_KEY_", "GIT_CONFIG_VALUE_"))}


def git_env(network=False):
    """S12: a git call that stays on this computer runs without the person's global and system settings (a merge
    driver, a filter, an external diff there would run); only a network call (fetch, push, the remote probe)
    keeps them, for the credential helper and ssh, and the safety prefix still holds there."""
    env = base_env()
    env.update(LC_ALL="C", LANGUAGE="C", GIT_TERMINAL_PROMPT="0", GIT_LITERAL_PATHSPECS="1", GIT_MERGE_AUTOEDIT="no")
    if not network:
        env.update(GIT_CONFIG_GLOBAL=os.devnull, GIT_CONFIG_NOSYSTEM="1")
    return env


def identity_args(station):
    """The tool's own identity for every commit; set for user, author and committer, so no git setting of the
    person (user.*, author.*, committer.*) can come through."""
    name = IDENTITY_NAME.format("x" if station == "?" else station)
    args = []
    for key in ("user", "author", "committer"):
        args += ["-c", f"{key}.name={name}", "-c", f"{key}.email={IDENTITY_EMAIL}"]
    return args


def git(folder, *args, timeout=LOCAL_TIMEOUT, check=True, station=None, raw=False, data=None, network=False, fds=()):
    command = ["git", *SAFETY] + (identity_args(station) if station is not None else []) + ["-C", str(folder), *args]
    try:
        done = subprocess.run(command, input=data, stdin=None if data is not None else subprocess.DEVNULL,
                              stdout=subprocess.PIPE, stderr=subprocess.PIPE, env=git_env(network), timeout=timeout,
                              pass_fds=tuple(fds))
    except FileNotFoundError:
        raise Stop(REFUSED, "RET · git bulunamadı")
    except subprocess.TimeoutExpired:
        if check:
            raise Stop(REFUSED, f"RET · git adımı zaman aşımına uğradı ({args[0]})")
        return Result(None, b"" if raw else "", "")
    out = done.stdout if raw else done.stdout.decode("utf-8", "replace")
    result = Result(done.returncode, out, done.stderr.decode("utf-8", "replace"))
    if check and done.returncode != 0:
        raise Stop(REFUSED, f"RET · git adımı başarısız ({args[0]})")
    return result


def require_git_version():
    """S15: the merge needs `git merge-tree --write-tree` (git 2.38); measured before anything is done."""
    try:
        done = subprocess.run(["git", "--version"], stdin=subprocess.DEVNULL, stdout=subprocess.PIPE,
                              stderr=subprocess.PIPE, env=git_env(), timeout=LOCAL_TIMEOUT)
    except FileNotFoundError:
        raise Stop(REFUSED, "RET · git bulunamadı")
    except subprocess.TimeoutExpired:
        raise Stop(REFUSED, "RET · git adımı zaman aşımına uğradı (--version)")
    found = re.match(r"git version (\d+)\.(\d+)", done.stdout.decode("utf-8", "replace"))
    if not found or (int(found.group(1)), int(found.group(2))) < GIT_MINIMUM:
        raise Stop(REFUSED, "RET · git 2.38 ya da yenisi gerekir (birleştirme dosyalara dokunmadan hesaplanır); "
                            "hiçbir şey değiştirilmedi")


# ------------------------------------------------------------------------------------------------------ settings
def read_text(path):
    """A regular file's text, or None; never waits on a pipe put in its place."""
    try:
        fd = os.open(path, os.O_RDONLY | getattr(os, "O_NONBLOCK", 0) | getattr(os, "O_BINARY", 0))
    except (OSError, ValueError):
        return None
    try:
        with os.fdopen(fd, "rb") as handle:
            if not stat.S_ISREG(os.fstat(handle.fileno()).st_mode):
                return None
            return handle.read(64 * 1024).decode("utf-8")
    except (OSError, UnicodeDecodeError):
        return None


def expand(value):
    if value == "~" or value.startswith("~/"):
        value = str(Path.home() / value[2:])
    path = Path(value)
    if not path.is_absolute():
        raise Stop(REFUSED, "AYAR · kayıt klasörünün yolu mutlak değil")
    return path


def record_folder(args, must_exist=True):
    if args.record:
        value = args.record.strip()
        if not value:
            raise Stop(REFUSED, "AYAR · --record boş")
    else:
        paths = args.paths or str(Path.home() / ".config" / "ees" / "paths")
        raw = read_text(paths)
        if raw is None:
            raise Stop(REFUSED, "AYAR · ayar dosyası okunamadı; kayıt klasörü bilinmiyor, tahmin edilmez")
        lines = [line.strip() for line in raw.split("\n") if line.strip()]
        if not lines:
            raise Stop(REFUSED, "AYAR · ayar dosyası boş; kayıt klasörü bilinmiyor, tahmin edilmez")
        value = lines[0]
    folder = expand(value)
    if must_exist and not folder.is_dir():
        raise Stop(REFUSED, "AYAR · kayıt klasörü yok")
    return folder


def station_code(args):
    code = getattr(args, "station", None)
    code = (code if code is not None else os.environ.get("EES_STATION", "")).strip()
    if not code:
        return "?"
    if not STATION_SHAPE.match(code):
        raise Stop(REFUSED, "AYAR · bilgisayar kodu geçersiz (harf, rakam, . _ -; en çok 20)")
    return code


def remote_address(args):
    remote = (args.remote or "").strip()
    if not remote or remote.startswith("-") or any(ord(ch) < 32 for ch in remote):
        raise Stop(REFUSED, "KULLANIM · --remote boş ya da okunamıyor")
    return remote


def shown(folder):
    """The record folder as it may be printed: under the home folder as ~/..., elsewhere only its last name."""
    real = Path(os.path.realpath(folder))
    try:
        relative = real.relative_to(Path(os.path.realpath(Path.home())))
    except ValueError:
        return f".../{real.name}"
    text = relative.as_posix()
    return "~" if text in ("", ".") else f"~/{text}"


# ------------------------------------------------------------------------------------------------------ repository
def same_path(first, second):
    return os.path.normcase(os.path.realpath(first)) == os.path.normcase(os.path.realpath(second))


def is_repository(folder):
    """True when the folder is the top of its own repository, False when it is in none; refused when it lies
    inside another repository (the tool would write into that one)."""
    found = git(folder, "rev-parse", "--show-toplevel", check=False)
    if found.code != 0 or not found.out.strip():
        return False
    if not same_path(found.out.strip(), folder):
        raise Stop(REFUSED, "RET · kayıt klasörü başka bir git deposunun içinde; kendi deposu olmalı")
    return True


def require_repository(folder):
    if not is_repository(folder):
        raise Stop(REFUSED, "RET · kayıt klasörü git deposu değil; önce `init` (ilk bilgisayar) ya da `clone`")


def require_records_branch(folder):
    found = git(folder, "symbolic-ref", "--quiet", "HEAD", check=False)
    name = found.out.strip()
    if found.code != 0 or not name:
        raise Stop(REFUSED, "RET · geçerli dal yok (HEAD ayrık); kayıt yalnız `records` dalında tutulur")
    if name != BRANCH_REF:
        raise Stop(REFUSED, "RET · geçerli dal `records` değil; kayıt yalnız o dalda tutulur, hiçbir şey "
                            "değiştirilmedi")
    return BRANCH


def git_dir(folder):
    return Path(git(folder, "rev-parse", "--absolute-git-dir").out.strip())


def has_ref(folder, ref):
    return git(folder, "rev-parse", "--quiet", "--verify", f"{ref}^{{commit}}", check=False).code == 0


def head_exists(folder):
    return has_ref(folder, "HEAD")


def head(folder):
    return git(folder, "rev-parse", "--verify", "HEAD^{commit}").out.strip() if head_exists(folder) else None


def merge_in_progress(folder):
    return has_ref(folder, "MERGE_HEAD")


def config_values(folder, key):
    found = git(folder, "config", "--local", "--get-all", key, check=False)
    return found.out.splitlines() if found.code == 0 else []


def ensure_repo_settings(folder, remote=None):
    """S2: the repository settings, written when one is missing or different; `origin` only when it has none."""
    for key, value in REPO_SETTINGS:
        if config_values(folder, key) != [value]:
            git(folder, "config", "--local", "--replace-all", key, value)
    if remote is not None and not config_values(folder, "remote.origin.url"):
        git(folder, "config", "--local", "remote.origin.url", remote)
    for key, value in (("branch.records.remote", REMOTE), ("branch.records.merge", BRANCH_REF)):
        if config_values(folder, key) != [value]:
            git(folder, "config", "--local", "--replace-all", key, value)


def origin_url(folder):
    values = config_values(folder, "remote.origin.url")
    return values[0] if values else None


# ------------------------------------------------------------------------------------------------------ tree check
def allowed(path):
    """The one list of allowed paths: the local staging and the check of an incoming tree both ask this."""
    return path in ALLOWED_FILES or path.startswith(ALLOWED_DIRS)


def dotted(path):
    """A path part that starts with `.` (`..` and `.git` included); only the root `.gitattributes` is allowed."""
    return path != ".gitattributes" and any(part.startswith(".") or not part for part in path.split("/"))


def fold(path):
    return unicodedata.normalize("NFC", path).casefold()


def first_problem(files, attributes_ok, head_paths=(), base_paths=(), outside_is_problem=True):
    """files: {path: mode}. The first kind (in the order a-f) with its count, or None."""
    counts = dict.fromkeys(KINDS, 0)
    seen = {}
    for path, mode in files.items():
        if not allowed(path):
            if outside_is_problem:
                counts[OUTSIDE] += 1
            continue
        if mode != FILE_MODE:
            counts[MODE] += 1
        if dotted(path) or any("\udc80" <= ch <= "\udcff" for ch in path):     # a name that is not UTF-8
            counts[DOTTED] += 1
        key = fold(path)
        if key in seen and seen[key] != path:
            counts[TWIN] += 1
        seen.setdefault(key, path)
    for path in head_paths:
        key = fold(path)
        if key in seen and seen[key] != path:
            counts[TWIN] += 1
    counts[DELETED] = sum(1 for path in base_paths if path not in files)
    if not attributes_ok:
        counts[ATTRIBUTES] += 1
    for kind in KINDS:
        if counts[kind]:
            return kind, counts[kind]
    return None


def tree_files(folder, ref):
    """{path: (mode, object id)} of every entry of a commit's tree, links and submodules included."""
    found = git(folder, "ls-tree", "-r", "-z", "--full-tree", ref, raw=True)
    entries = {}
    for item in found.out.split(b"\0"):
        if not item:
            continue
        meta, _, name = item.partition(b"\t")
        parts = meta.split()
        entries[name.decode("utf-8", "surrogateescape")] = (parts[0].decode("ascii", "replace"),
                                                            parts[2].decode("ascii", "replace"))
    return entries


def check_incoming(folder, ref, base=None, where="gelen kayıtta", what="birleştirilmedi"):
    """S1 on a commit that came from the remote (or that would be sent): refuses with exit 2."""
    files = tree_files(folder, ref)
    attributes = files.get(".gitattributes")
    attributes_ok = False
    if attributes and attributes[0] == FILE_MODE:
        blob = git(folder, "cat-file", "blob", attributes[1], raw=True).out
        attributes_ok = blob == ATTRIBUTES_TEXT.encode("utf-8")
    head_paths = list(tree_files(folder, "HEAD")) if head_exists(folder) else []
    base_paths = list(tree_files(folder, base)) if base else []
    problem = first_problem({path: mode for path, (mode, _) in files.items()}, attributes_ok, head_paths, base_paths)
    if problem:
        raise Stop(REFUSED, f"RET · {where} {problem[0]}: {problem[1]} yol; {what}, hiçbir şey gönderilmedi",
                   "neden: kayıt biçimine uymayan bir şey var (bağ, gizli dosya, izinsiz yol, silme); kişi bakar")


def walk_local(folder):
    """({path: mode}, skipped) of everything in the record folder but .git, the stop file and the regular files
    named in LOCAL_JUNK (counted in `skipped`), without following a link: a regular file is 100644, a link (to a
    file or a folder) 120000, anything else `other` (a folder named in LOCAL_JUNK too, not walked into)."""
    files = {}
    skipped = 0
    linked = set()
    for parent, dirs, names in os.walk(folder, followlinks=False):
        relative = os.path.relpath(parent, folder)
        prefix = "" if relative == "." else relative.replace(os.sep, "/") + "/"
        if not prefix and ".git" in dirs:
            dirs.remove(".git")
        for name in list(dirs):
            if os.path.islink(os.path.join(parent, name)):
                files[prefix + name] = "120000"
                dirs.remove(name)
            elif name in LOCAL_JUNK:             # a folder by that name is no leftover
                files[prefix + name] = "other"
                dirs.remove(name)
        for name in names:
            path = prefix + name
            if sys.platform == "darwin":         # git on macOS precomposes names (core.precomposeUnicode)
                path = unicodedata.normalize("NFC", path)
            if path == STOP_FILE:
                continue
            info = os.lstat(os.path.join(parent, name))
            if name in LOCAL_JUNK and stat.S_ISREG(info.st_mode):
                skipped += 1
                continue
            files[path] = FILE_MODE if stat.S_ISREG(info.st_mode) else (
                "120000" if stat.S_ISLNK(info.st_mode) else "other")
            if stat.S_ISREG(info.st_mode) and info.st_nlink > 1:
                linked.add(path)
    return files, skipped, linked


def check_local(folder):
    """S1 on the record folder: returns (paths to stage, izinsiz count, skipped OS files) or refuses with exit 2."""
    files, skipped, linked = walk_local(folder)
    linked = [path for path in linked if allowed(path)]
    if linked:      # S13: a hard link writes into a file outside the record (or reads it into the record)
        raise Stop(REFUSED, f"RET · kayıt klasöründe birden çok ada bağlı dosya: {len(linked)} yol; kayda alınmadı, "
                            "hiçbir şey gönderilmedi", "neden: sert bağlı dosya kaydın dışına da yazar; kişi kopyalar")
    target = folder / ".gitattributes"
    attributes_ok = files.get(".gitattributes") == FILE_MODE and target.read_bytes() == ATTRIBUTES_TEXT.encode()
    head_paths = [path for path in tree_files(folder, "HEAD")] if head_exists(folder) else []
    problem = first_problem(files, attributes_ok, head_paths, [p for p in head_paths if allowed(p)],
                            outside_is_problem=False)
    if problem:
        raise Stop(REFUSED, f"RET · kayıt klasöründe {problem[0]}: {problem[1]} yol; kayda alınmadı, hiçbir şey "
                            "gönderilmedi", "neden: kayıt yalnız eklenir; bağ, gizli dosya, harf eşi ad ve silme "
                                            "eşitlenmez; kişi düzeltir")
    stage_paths = [path for path, mode in files.items() if allowed(path)]
    return stage_paths, sum(1 for path in files if not allowed(path)), skipped


def staged_paths(folder):
    found = git(folder, "diff", "--cached", "--name-only", "-z", "--no-renames", raw=True)
    return [os.fsdecode(item) for item in found.out.split(b"\0") if item]


def stage(folder, paths):
    """Stages the given allowed paths by explicit path, as 100644, ignore rules notwithstanding."""
    for start in range(0, len(paths), 200):
        git(folder, "add", "-f", "--chmod=-x", "--", *paths[start:start + 200])
    staged = staged_paths(folder)
    outside = [path for path in staged if not allowed(path)]
    if outside:
        raise Stop(REFUSED, f"RET · sahnede {len(outside)} izinsiz dosya var; kayda alınmadı, kişi sahneden çıkarır")
    return bool(staged)


def changed_entries(folder):
    found = git(folder, "status", "--porcelain=v1", "-z", "--untracked-files=all", "--no-renames", raw=True)
    entries = []
    for item in found.out.split(b"\0"):
        if len(item) > 3:
            entries.append((item[:2].decode("ascii", "replace"), os.fsdecode(item[3:])))
    return entries


def commit(folder, station, suffix=""):
    message = f"kayıt: {station} · {datetime.datetime.now().strftime('%Y-%m-%d %H:%M')}{suffix}"
    git(folder, "commit", "-q", "-m", message, station=station)


def ensure_attributes(folder):
    """Writes the tool's exact .gitattributes when it differs; True when the file changed."""
    target = folder / ".gitattributes"
    if target.is_symlink() or (target.exists() and not target.is_file()) or \
            (target.exists() and os.lstat(target).st_nlink > 1):
        raise Stop(REFUSED, "RET · .gitattributes düzenli, tek adlı bir dosya değil; dokunulmadı")
    if target.exists() and target.read_bytes() == ATTRIBUTES_TEXT.encode("utf-8"):
        return False
    target.write_bytes(ATTRIBUTES_TEXT.encode("utf-8"))
    return True


HUNK = re.compile(rb"^@@ -\d+(?:,(\d+))? \+\d+(?:,\d+)? @@", re.MULTILINE)


def deleted_lines(folder, revisions):
    """Lines removed or changed in `git diff <revisions>`; no attribute or driver can hide them (S5). Counted from
    the old side of every hunk of a zero-context patch: `--numstat` prints "-" for a file git calls binary even with
    --text (measured with git 2.50), the patch does not. A content line cannot imitate a hunk header (it starts with
    + - space or backslash)."""
    found = git(folder, "diff", "--text", "--no-textconv", "--no-ext-diff", "--no-renames", "--no-color", "-U0",
                revisions, check=False, raw=True)
    return sum(int(count) if count else 1 for count in HUNK.findall(found.out))


def removed_here(folder):
    """Lines removed or changed on this side since the common point with the remote."""
    if not head_exists(folder) or not has_ref(folder, REMOTE_REF):
        return 0
    return deleted_lines(folder, f"{REMOTE_REF}...HEAD")


def write_last(folder):
    try:
        (git_dir(folder) / LAST_NAME).write_text(datetime.datetime.now().strftime("%Y-%m-%d %H:%M") + "\n",
                                                 encoding="utf-8")
    except OSError:
        pass


# ------------------------------------------------------------------------------------------------------ lock
def pid_alive(pid):
    if pid <= 0:
        return False
    if os.name == "nt":   # os.kill would end the process on Windows: ask the Win32 API instead
        import ctypes
        kernel = ctypes.windll.kernel32
        handle = kernel.OpenProcess(0x1000, False, pid)        # PROCESS_QUERY_LIMITED_INFORMATION
        if not handle:
            return kernel.GetLastError() == 5                   # access denied: it exists
        try:
            code = ctypes.c_ulong()
            if not kernel.GetExitCodeProcess(handle, ctypes.byref(code)):
                return True
            return code.value == 259                            # STILL_ACTIVE
        finally:
            kernel.CloseHandle(handle)
    try:
        os.kill(pid, 0)        # signal 0: a question only, nothing is sent
    except ProcessLookupError:
        return False
    except PermissionError:
        return True
    except OSError:
        return False
    return True


def lock_pid(path):
    text = read_text(path)
    if text is None:
        return None
    try:
        return int(text.strip())
    except ValueError:
        return None


def lock_state(path):
    """'yok', 'çalışıyor' or 'bayat'."""
    if not os.path.lexists(path):
        return "yok"
    pid = lock_pid(path)
    if pid is None:
        try:
            age = time.time() - os.lstat(path).st_mtime
        except OSError:
            return "yok"
        return "bayat" if age > STALE_UNREADABLE_LOCK else "çalışıyor"
    return "çalışıyor" if pid == os.getpid() or pid_alive(pid) else "bayat"


class Lock:
    def __init__(self, folder):
        self.path = git_dir(folder) / LOCK_NAME
        self.held = False

    def create(self):
        try:
            fd = os.open(self.path, os.O_WRONLY | os.O_CREAT | os.O_EXCL, 0o644)
        except FileExistsError:
            return False
        with os.fdopen(fd, "w", encoding="utf-8") as handle:
            handle.write(f"{os.getpid()}\n")
        self.held = True
        return True

    def acquire(self):
        """One winner, also over a stale lock (S7). A takeover first creates the guard `ees-sync.lock.devir` with
        O_EXCL: only its holder may move a lock, and only after it has seen, while holding the guard, that the
        lock is still stale; it moves the lock with an atomic os.rename to a name of its own and creates the new
        one with O_EXCL. Every other process counts as `another instance` (exit 5). Without the guard a process
        that judged the OLD lock stale could rename the NEW lock of the winner away (two winners: measured)."""
        if self.create():
            return True
        state = lock_state(self.path)
        if state == "yok":                       # released in between: an ordinary O_EXCL attempt again
            return self.create()
        if state != "bayat":
            return False
        guard = self.path.with_name(f"{LOCK_NAME}.devir")
        try:
            os.close(os.open(guard, os.O_WRONLY | os.O_CREAT | os.O_EXCL, 0o644))
        except FileExistsError:
            try:      # a guard left by a process that died in its few milliseconds of work is cleared after a minute
                if time.time() - os.lstat(guard).st_mtime > STALE_UNREADABLE_LOCK:
                    os.unlink(guard)
            except OSError:
                pass
            return False
        try:
            state = lock_state(self.path)
            if state != "bayat":
                return self.create() if state == "yok" else False
            aside = self.path.with_name(f"{LOCK_NAME}.{os.getpid()}.{time.time_ns()}.bayat")
            try:
                os.rename(self.path, aside)
            except OSError:
                return False
            os.unlink(aside)
            return self.create()
        finally:
            try:
                os.unlink(guard)
            except OSError:
                pass

    def release(self):
        if self.held and lock_pid(self.path) == os.getpid():
            try:
                os.unlink(self.path)
            except OSError:
                pass
        self.held = False


def take_lock(folder):
    lock = Lock(folder)
    if not lock.acquire():
        raise Stop(BUSY, "MEŞGUL · bu kayıt klasöründe başka bir eşitleme çalışıyor; bu örnek çıktı")
    return lock


# ------------------------------------------------------------------------------------------------------ network
def records_on_remote(folder, remote):
    """True / False, or None when the remote cannot be reached."""
    done = git(folder, "ls-remote", "--heads", remote, BRANCH_REF, timeout=NETWORK_TIMEOUT, check=False,
               network=True)
    if done.code != 0:
        return None
    return any(line.split("\t")[-1].strip() == BRANCH_REF for line in done.out.splitlines())


def fetch(folder):
    """'ok', 'missing' (the remote is reachable and has no records yet) or 'offline'."""
    done = git(folder, "fetch", "--quiet", "--no-tags", REMOTE, FETCH_SPEC, timeout=NETWORK_TIMEOUT, check=False,
               network=True)
    if done.code == 0:
        return "ok"
    if records_on_remote(folder, REMOTE) is False:
        return "missing"
    return "offline"


# ------------------------------------------------------------------------------------------------------ merge (S15)
# Chats add lines with `>>` at any moment and take no lock. So the merge is computed without the working tree
# (merge-tree + commit-tree) and every changed record file is then brought up to date on its own: an append at its
# end when the new content continues the recorded one, otherwise a whole new file put in place atomically, with what
# was written to the old one meanwhile carried over. No step puts a record file back to an earlier state.
NOFOLLOW = getattr(os, "O_NOFOLLOW", 0)
DIRECTORY = getattr(os, "O_DIRECTORY", 0)
BINARY = getattr(os, "O_BINARY", 0)
AT_FOLDER = os.open in os.supports_dir_fd and os.mkdir in os.supports_dir_fd
OID = re.compile(r"[0-9a-f]{40}(?:[0-9a-f]{24})?")
MERGE_MESSAGE = f"Merge remote-tracking branch '{REMOTE_REF}' into {BRANCH}"     # what `git merge` wrote before
PENDING_NAME = "ees-merge-pending"
MERGE_ATTEMPTS = 3          # merges computed in one sync while a record file is being written (all push attempts)
COPY_ROUNDS = 50            # before the swap: reads of what came to the old file meanwhile
DRAIN_STEP = 0.01           # after the swap: the old file is looked at every 10 ms ...
DRAIN_QUIET = 0.3           # ... until nothing new came for 300 ms ...
DRAIN_LIMIT = 3.0           # ... and never longer than this
WRITING = "BEKLİYOR · kayıt o sırada yazılıyordu; sonraki eşitlemede"
CONFLICT_LINE = "ÇAKIŞMA · birleştirme yapılamadı; hiçbir dosya değişmedi, hiçbir şey gönderilmedi"
UNSAFE_LINE = "RET · birleştirilecek yolda bağ, sert bağ ya da düzenli olmayan dosya var; dışarı yazılmadı, gönderilmedi"
TWIN_LINE = ("RET · birleştirilecek yol yerelde yalnız harf ya da Unicode biçimi farkıyla aynı adlı bir şeyle "
             "karşılaştı; o yola yazılmadı, gönderilmedi")
WRITE_FAILED = ("RET · kayıt dosyasına yazılamadı (disk dolu ya da izin yok); yarım parça kalmış olabilir, kişi bakar; "
                "yarım kalma notu yerinde, hiçbir şey gönderilmedi")
PENDING_BROKEN = "ÇAKIŞMA · yarım kalmış eşitleme kaydı bu depoyla tutmuyor; hiçbir dosya değişmedi"
_temporary = [0]


def unsafe():
    return Stop(REFUSED, UNSAFE_LINE, "neden: bağ izlenmez, kaydın dışına yazılmaz; kişi bakar")


def refuse_twins(names, part):
    """S16 C: a name in this folder equal to `part` under case folding and Unicode NFC but written otherwise (on a
    file system that ignores case or normalisation it would be the same file): refused, nothing is written there."""
    key = fold(part)
    if any(name != part and fold(name) == key for name in names):
        raise Stop(REFUSED, TWIN_LINE, "neden: iki ad aynı dosyaya düşebilir; kişi adlardan birini seçer")


class Parent:
    """A folder of the record, reached without following a link: an open folder (POSIX) or, where git runs on a
    system without dir_fd (Windows), a path whose every part was looked at with lstat."""

    def __init__(self, fd, path):
        self.fd, self.path = fd, path

    def open(self, name, flags, mode=0o666):
        if self.fd is None:
            return os.open(os.path.join(self.path, name), flags, mode)
        return os.open(name, flags, mode, dir_fd=self.fd)

    def lstat(self, name):
        if self.fd is None:
            return os.lstat(os.path.join(self.path, name))
        return os.stat(name, dir_fd=self.fd, follow_symlinks=False)

    def replace(self, source, name):
        if self.fd is None:
            os.replace(source, os.path.join(self.path, name))
        else:
            os.replace(source, name, dst_dir_fd=self.fd)

    def close(self):
        if self.fd is not None:
            os.close(self.fd)
            self.fd = None


def real_folder(info):
    reparse = getattr(info, "st_file_attributes", 0) & getattr(stat, "FILE_ATTRIBUTE_REPARSE_POINT", 0)
    return stat.S_ISDIR(info.st_mode) and not reparse


def open_parent(folder, path, create):
    """(Parent of the path's file, file name); (None, name) when a folder on the way is missing and create is
    False. A part that is a link or no folder refuses (exit 2)."""
    parts = path.split("/")
    if not AT_FOLDER:
        current = str(folder)
        for part in parts[:-1]:
            refuse_twins(os.listdir(current), part)
            current = os.path.join(current, part)
            try:
                info = os.lstat(current)
            except FileNotFoundError:
                if not create:
                    return None, parts[-1]
                os.mkdir(current)
                info = os.lstat(current)
            if not real_folder(info):
                raise unsafe()
        refuse_twins(os.listdir(current), parts[-1])
        return Parent(None, current), parts[-1]
    fd = os.open(str(folder), os.O_RDONLY | DIRECTORY)
    try:
        for part in parts[:-1]:
            refuse_twins(os.listdir(fd), part)
            try:
                following = os.open(part, os.O_RDONLY | DIRECTORY | NOFOLLOW, dir_fd=fd)
            except FileNotFoundError:
                if not create:
                    os.close(fd)
                    return None, parts[-1]
                try:
                    os.mkdir(part, 0o777, dir_fd=fd)
                except FileExistsError:
                    pass
                following = os.open(part, os.O_RDONLY | DIRECTORY | NOFOLLOW, dir_fd=fd)
            except OSError:          # a link (ELOOP) or a file (ENOTDIR) where a folder should be
                raise unsafe()
            os.close(fd)
            fd = following
            if not stat.S_ISDIR(os.fstat(fd).st_mode):
                raise unsafe()
        refuse_twins(os.listdir(fd), parts[-1])
        return Parent(fd, None), parts[-1]
    except BaseException:
        os.close(fd)
        raise


def open_record(parent, name):
    """A record file opened for reading and appending, never through a link; None when it does not exist."""
    if parent.fd is None:
        try:
            if not stat.S_ISREG(parent.lstat(name).st_mode):
                raise unsafe()
        except FileNotFoundError:
            return None
    try:
        fd = parent.open(name, os.O_RDWR | os.O_APPEND | NOFOLLOW | getattr(os, "O_NONBLOCK", 0) | BINARY)
    except FileNotFoundError:
        return None
    except PermissionError:          # S18 N3: no write permission (a 444 file): not a link, the file is not writable
        raise Stop(REFUSED, WRITE_FAILED)
    except OSError:
        raise unsafe()
    info = os.fstat(fd)
    if not stat.S_ISREG(info.st_mode) or info.st_nlink > 1:
        os.close(fd)
        raise unsafe()
    return fd


def read_from(fd, offset):
    """Everything of the file from offset on."""
    os.lseek(fd, offset, os.SEEK_SET)
    chunks = []
    while True:
        chunk = os.read(fd, 1 << 20)
        if not chunk:
            return b"".join(chunks)
        chunks.append(chunk)


def write_all(fd, data):
    view = memoryview(data)
    while view:
        written = os.write(fd, view)
        if written <= 0:
            raise OSError("write")
        view = view[written:]


def changed_paths(folder, old, new):
    """[(path, old blob or None, new blob)] of what changes from commit old to commit new. A deletion or a change of
    mode or type refuses (the tree check stops both earlier; this is the second net)."""
    found = git(folder, "diff-tree", "-r", "-z", "--no-renames", "--raw", old, new, raw=True)
    fields = found.out.split(b"\0")
    changes = []
    for index in range(0, len(fields) - 1, 2):
        meta, name = fields[index].decode("ascii", "replace"), fields[index + 1]
        if not meta:
            continue
        old_mode, new_mode, old_id, new_id, status = meta.lstrip(":").split()
        path = name.decode("utf-8", "surrogateescape")
        if status not in ("A", "M") or new_mode != FILE_MODE or (status == "M" and old_mode != new_mode) \
                or not allowed(path) or dotted(path):
            raise Stop(REFUSED, "RET · birleşik kayıtta silme ya da kip değişikliği var; hiçbir dosya değişmedi, "
                                "gönderilmedi", "neden: kayıt yalnız eklenir; kişi bakar")
        changes.append((path, old_id if status == "M" else None, new_id))
    return changes


def blob(folder, object_id):
    return git(folder, "cat-file", "blob", object_id, raw=True).out if object_id else b""


def plan_update(folder, old, new, resume=False):
    """C1, for every changed path before anything is written: [(path, H, N)], or None when a local file does not
    begin with its content in `old` (someone edited it in between): then no file is changed in this round. When a
    note is resumed nothing is refused here: an edited file gets the three-way union in update_file (S17 F2)."""
    plan = []
    for path, old_id, new_id in changed_paths(folder, old, new):
        recorded, merged = blob(folder, old_id), blob(folder, new_id)
        parent, name = open_parent(folder, path, create=False)
        if parent is not None:
            try:
                fd = open_record(parent, name)
                if fd is not None:
                    try:
                        local = read_from(fd, 0)
                    finally:
                        os.close(fd)
                    if not resume and not local.startswith(recorded):
                        return None
            finally:
                parent.close()
        plan.append((path, recorded, merged))
    return plan


def swap_in(source, parent, name):
    """The one atomic step of a replacement (its own function so that a test can step in)."""
    parent.replace(source, name)


def replace_file(folder, parent, name, fd, content, copied):
    """C4: `content` (the merged content plus what was added here and is not recorded yet) put in place atomically;
    what is written to the old file after its first `copied` bytes, before and after the swap, goes to the end of
    the new one."""
    mode = stat.S_IMODE(os.fstat(fd).st_mode)
    _temporary[0] += 1
    temporary = git_dir(folder) / f"ees-sync-new-{os.getpid()}-{_temporary[0]}"
    out = os.open(temporary, os.O_RDWR | os.O_CREAT | os.O_EXCL | os.O_APPEND | NOFOLLOW | BINARY, 0o600)
    swapped = False
    try:
        write_all(out, content)
        for _ in range(COPY_ROUNDS):
            more = read_from(fd, copied)
            if not more:
                break
            write_all(out, more)
            copied += len(more)
        if hasattr(os, "fchmod"):
            os.fchmod(out, mode)
        else:
            os.chmod(temporary, mode)
        os.fsync(out)
        swap_in(str(temporary), parent, name)
        swapped = True
        # a writer that opened the old file before the swap may still write into it: carried over
        deadline = time.monotonic() + DRAIN_LIMIT
        quiet = 0.0
        while time.monotonic() < deadline:
            more = read_from(fd, copied)
            if more:
                write_all(out, more)
                copied += len(more)
                quiet = 0.0
                continue
            if quiet >= DRAIN_QUIET:
                break
            time.sleep(DRAIN_STEP)
            quiet += DRAIN_STEP
    finally:
        os.close(out)
        if not swapped:
            try:
                os.unlink(temporary)
            except OSError:
                pass


def union_of(folder, path, local, recorded, merged):
    """S17 F2: the three-way union of one file (this computer's bytes, its recorded content, the merged content),
    computed by `git merge-file --union`: no line of either side is dropped. S18: git gets the three versions as
    open descriptors (/dev/fd/N), never by a name: each copy is created in .git (O_EXCL, no link followed),
    written, wound back to its start and its name removed at once, so a name changed afterwards (a link put in
    its place) cannot change what git reads. Where /dev/fd does not exist (Windows) this path is refused."""
    if not os.path.isdir(os.path.join(os.sep, "dev", "fd")):
        raise Stop(REFUSED, f"RET · {path} elle düzenlenmiş; bu sistemde dosya içi birleştirme yapılamıyor (/dev/fd "
                            "yok); yarım kalma notu yerinde, hiçbir şey gönderilmedi",
                   "neden: kişi düzenlemeyi geri alır ya da dosyayı elle birleştirir")
    _temporary[0] += 1
    stem = git_dir(folder) / f"ees-sync-3-{os.getpid()}-{_temporary[0]}"
    fds = []
    names = [f"{stem}-{suffix}" for suffix in ("yerel", "kayitli", "birlesik")]
    try:
        for target, data in zip(names, (local, recorded, merged)):
            fd = os.open(target, os.O_RDWR | os.O_CREAT | os.O_EXCL | NOFOLLOW | BINARY, 0o600)
            fds.append(fd)
            try:
                write_all(fd, data)
                os.lseek(fd, 0, os.SEEK_SET)      # /dev/fd/N shares this offset on macOS
            finally:
                os.unlink(target)                  # nameless from here on: nothing can be put in its place
        done = git(folder, "merge-file", "--union", "-p", *[f"/dev/fd/{fd}" for fd in fds], raw=True, check=False,
                   fds=fds)
    finally:
        for fd in fds:
            os.close(fd)
        for target in names:                       # whatever was put at a reserved name meanwhile (a link) goes;
            try:                                   # unlink removes the name itself, it never follows a link
                os.unlink(target)
            except OSError:
                pass
    if done.code != 0:
        raise Stop(CONFLICT, f"ÇAKIŞMA · {path} birleştirilemedi (birleşmeyen içerik); yarım kalma notu yerinde, "
                             "hiçbir şey gönderilmedi",
                   "neden: dosya elle düzenlenmiş ve satır satır birleşmiyor; kişi dosyayı düzeltip yeniden eşitler")
    return done.out


def update_file(folder, path, recorded, merged, resume):
    """C2-C5 for one path. In an ordinary round the local file begins with its recorded content (H): the rest of the
    merged content (N) is appended when N continues H, otherwise N plus what was added here replaces the file (so
    a line the remote removed is removed here too, S17 F1). Only when a note is resumed may a file count as done
    (the appended rest found after H, or the file beginning with N when N does not continue H). A file edited in
    between (not by appending) gets the three-way union of its three versions (S17 F2)."""
    parent, name = open_parent(folder, path, create=True)
    try:
        fd = open_record(parent, name)
        if fd is None:
            try:
                fd = parent.open(name, os.O_WRONLY | os.O_CREAT | os.O_EXCL | os.O_APPEND | NOFOLLOW | BINARY)
            except FileExistsError:          # made here in between: its content counts as added here
                fd, recorded = open_record(parent, name), b""
                if fd is None:
                    raise unsafe()
            else:
                try:
                    write_all(fd, merged)
                finally:
                    os.close(fd)
                return
        try:
            local = read_from(fd, 0)
            appending = merged.startswith(recorded)
            if local.startswith(recorded):
                if not appending:
                    replace_file(folder, parent, name, fd, merged + local[len(recorded):], len(local))
                    return
                added = merged[len(recorded):]
                if resume and local.find(added, len(recorded)) >= 0:
                    return                   # appended before the interruption
                data = added
                if len(local) > len(recorded) and not added.startswith(b"\n"):
                    size = os.fstat(fd).st_size
                    if read_from(fd, size - 1)[:1] != b"\n":
                        data = b"\n" + added
                write_all(fd, data)
            elif resume and not appending and local.startswith(merged):
                return                       # replaced before the interruption
            elif resume and appending and local.find(merged[len(recorded):]) >= 0:
                return                       # S19: appended before the interruption, edited since: not again
            else:
                replace_file(folder, parent, name, fd, union_of(folder, path, local, recorded, merged), len(local))
        finally:
            os.close(fd)
    finally:
        parent.close()


def pending_path(folder):
    return git_dir(folder) / PENDING_NAME


def write_pending(folder, old, new):
    try:
        fd = os.open(pending_path(folder), os.O_WRONLY | os.O_CREAT | os.O_EXCL | NOFOLLOW | BINARY, 0o600)
    except FileExistsError:
        raise Stop(CONFLICT, PENDING_BROKEN)
    try:
        write_all(fd, f"{old}\n{new}\n".encode("ascii"))
        os.fsync(fd)
    finally:
        os.close(fd)


def finish_merge(folder, old, new):
    """The index (not the files) and the branch to the merged commit, then the pending note goes."""
    git(folder, "read-tree", new)
    git(folder, "update-ref", "-m", "ees-kayit: birleştirme", BRANCH_REF, new, old)
    os.unlink(pending_path(folder))


def apply_merge(folder, old, new, plan, resume=False):
    if not resume:
        write_pending(folder, old, new)
    try:
        for path, recorded, merged in plan:
            update_file(folder, path, recorded, merged, resume)
    except OSError:
        # S16 D: no repair of a part written before the error; the note stays for the next sync or a person
        raise Stop(REFUSED, WRITE_FAILED)
    finish_merge(folder, old, new)


def is_ancestor(folder, first, second):
    """True when first is second or one of its ancestors."""
    return git(folder, "merge-base", "--is-ancestor", first, second, check=False).code == 0


def parents(folder, commit_id):
    found = git(folder, "rev-list", "--parents", "-n", "1", commit_id, check=False)
    words = found.out.split()
    return words[1:] if found.code == 0 and words and words[0] == commit_id else None


def note_fits(folder, old, new):
    """S16 A: the note may only finish what this tool would have made from the old commit and the remote's
    history: a fast-forward to the remote (or an ancestor of it), or the merge of the old commit with the remote
    (or an ancestor of it) whose tree is that merge computed again. Nothing that drops a local commit, winds the
    branch back or brings a commit the remote never had."""
    if not has_ref(folder, REMOTE_REF) or not has_ref(folder, new):
        return False
    if is_ancestor(folder, old, new) and is_ancestor(folder, new, REMOTE_REF):
        return True
    found = parents(folder, new)
    if found is None or len(found) != 2 or found[0] != old or not is_ancestor(folder, found[1], REMOTE_REF):
        return False
    try:
        tree = merge_tree(folder, old, found[1])
    except Stop:
        return False
    return tree == git(folder, "rev-parse", "--verify", f"{new}^{{tree}}").out.strip()


def finish_pending(folder):
    """D: a merge that was cut off is finished before anything else (HEAD still at the old commit), or its note is
    dropped (HEAD already at the merged one); a note that does not fit (S16 A) is for a person (exit 4), checked
    before any file is touched. Returns the lines the finished merge removed or changed (S16 B)."""
    path = pending_path(folder)
    if not os.path.lexists(path):
        return 0
    text = read_text(path)
    ids = text.split("\n") if text else []
    if len(ids) != 3 or ids[2] or not all(OID.fullmatch(value) for value in ids[:2]):
        raise Stop(REFUSED, "RET · yarım kalmış eşitleme kaydı okunamadı; hiçbir dosya değişmedi",
                   "neden: kişi .git/ees-merge-pending dosyasına bakar")
    old, new = ids[:2]
    now = head(folder)
    if now == new:
        os.unlink(path)
        return 0
    if now != old or not note_fits(folder, old, new):
        raise Stop(CONFLICT, PENDING_BROKEN, "neden: not ne ileri sarma ne de uzakla birleştirme; kişi bakar")
    check_incoming(folder, new, where="yarım kalmış birleştirmede", what="tamamlanmadı")
    plan = plan_update(folder, old, new, resume=True)
    apply_merge(folder, old, new, plan, resume=True)
    return deleted_lines(folder, f"{old}..{new}")


def refresh_local(folder, station):
    """Records what was written in between; returns the lines that commit removed or changed (S17 F3)."""
    before = head(folder)
    paths, _, _ = check_local(folder)
    if not stage(folder, paths):
        return 0
    commit(folder, station)
    return deleted_lines(folder, f"{before}..HEAD") if before else 0


def merge_tree(folder, ours, theirs):
    """The merged tree of two commits, computed without the working tree (union from the checked .gitattributes)."""
    attributes = folder / ".gitattributes"
    if attributes.is_symlink() or not attributes.is_file() or attributes.read_bytes() != ATTRIBUTES_TEXT.encode():
        raise Stop(REFUSED, f"RET · kayıt klasöründe {ATTRIBUTES}: 1 yol; birleştirilmedi, hiçbir şey gönderilmedi")
    done = git(folder, "merge-tree", "--write-tree", ours, theirs, check=False)
    if done.code == 1:
        raise Stop(CONFLICT, CONFLICT_LINE,
                   "neden: aynı yer iki bilgisayarda farklı değişmiş ya da birleşmeyen bir dosya; kişi çözer")
    tree = done.out.split("\n", 1)[0].strip()
    if done.code != 0 or not OID.fullmatch(tree):
        raise Stop(REFUSED, "RET · git adımı başarısız (merge-tree)")
    return tree


def merged_commit(folder, station, before):
    """The commit the branch moves to: the remote's when it only adds to ours, else a merge commit made without
    the working tree (`merge-tree --write-tree`, union from .gitattributes, then `commit-tree`)."""
    if git(folder, "merge-base", "--is-ancestor", before, REMOTE_REF, check=False).code == 0:
        return git(folder, "rev-parse", "--verify", f"{REMOTE_REF}^{{commit}}").out.strip()
    theirs = git(folder, "rev-parse", "--verify", f"{REMOTE_REF}^{{commit}}").out.strip()
    tree = merge_tree(folder, before, theirs)
    return git(folder, "commit-tree", tree, "-p", before, "-p", theirs, "-m", MERGE_MESSAGE,
               station=station).out.strip()


def merge(folder, station, counts):
    """Checks the incoming tree, then merges it into the files one by one; returns the lines the incoming change
    removed or changed. counts["attempts"]: merges computed in this sync, shared by all push attempts (E);
    counts["local"]: lines removed or changed by this sync's own local commits (S17 F3)."""
    if not has_ref(folder, REMOTE_REF):
        return 0
    while True:
        before = head(folder)
        if before is None:
            raise Stop(REFUSED, "RET · yerel kayıt yok; birleştirilmedi")
        found = git(folder, "merge-base", "HEAD", REMOTE_REF, check=False)
        if found.code != 0:
            # the remote's records come from another root: not merged at all (no unrelated-history merge), not sent
            raise Stop(REFUSED, "RET · uzaktaki records başka bir kökten geliyor; birleştirilmedi, hiçbir şey "
                                "gönderilmedi", "neden: origin başka bir kayda bakıyor olabilir; kişi bakar")
        check_incoming(folder, REMOTE_REF, found.out.strip())
        if git(folder, "merge-base", "--is-ancestor", REMOTE_REF, "HEAD", check=False).code == 0:
            return 0
        new = merged_commit(folder, station, before)
        plan = plan_update(folder, before, new)
        if plan is not None:
            break
        counts["attempts"] += 1
        if counts["attempts"] >= MERGE_ATTEMPTS:
            raise Stop(OFFLINE, WRITING)
        counts["local"] += refresh_local(folder, station)   # what was written in between, recorded and counted
    apply_merge(folder, before, new, plan)
    return deleted_lines(folder, f"{before}..{new}")


SCAN_PATH_REFUSED = "RET · tarama komutunda kayıt klasörü içi ya da göreli yol: mutlak yol verin; gönderilmedi"
PYTHON_NAME = re.compile(r"python(?:3(?:\.\d+)?)?" + (r"(?:\.exe)?" if os.name == "nt" else ""))
PYTHON_FLAGS = frozenset("BIEsu")         # the only interpreter flags before the script
BLANKS = (" ", "\t", "\n", "\r", "\v", "\f")


def scan_refused(kind):
    return Stop(REFUSED, SCAN_PATH_REFUSED, f"neden türü: {kind}")


def inside(folder, path):
    real, top = os.path.realpath(path), os.path.realpath(folder)
    return os.path.normcase(real) == os.path.normcase(top) or \
        os.path.normcase(real).startswith(os.path.normcase(top) + os.sep)


def checked_scan(folder, command):
    """S6 + S10: the scan command as it may run, with its program as an absolute path; refuses with exit 2.
    The program is a Python interpreter (python, python3, python3.N), followed only by the flags -B -I -E -s -u,
    then the script: an absolute path of an existing regular file outside the record folder. No argument holds a
    blank. Every argument is then held to the S6 rules."""
    try:
        argv = shlex.split(command, posix=os.name != "nt")
    except ValueError:
        raise Stop(REFUSED, "AYAR · tarama komutu okunamadı; gönderilmedi")
    if not argv:
        raise Stop(REFUSED, "AYAR · tarama komutu boş; gönderilmedi")
    program = argv[0]
    if not os.path.isabs(program):
        if os.sep in program or (os.altsep and os.altsep in program):
            raise scan_refused("program")
        search = os.pathsep.join(entry for entry in os.environ.get("PATH", "").split(os.pathsep)
                                 if os.path.isabs(entry))
        program = shutil.which(program, path=search)
        if program is None:
            raise scan_refused("program")
    if inside(folder, program) or not PYTHON_NAME.fullmatch(os.path.basename(os.path.realpath(program))):
        raise scan_refused("program")
    position = 1
    while position < len(argv) and argv[position].startswith("-"):
        flags = argv[position][1:]
        if not flags or not set(flags) <= PYTHON_FLAGS:      # -, --x, -m, -c, -X, -W, -S, -i, -mlanes.x ...
            raise scan_refused("bayrak")
        position += 1
    if position >= len(argv):
        raise scan_refused("betik yolu")
    script = argv[position]
    if not os.path.isabs(script) or not os.path.isfile(script) or inside(folder, script):
        raise scan_refused("betik yolu")
    if any(blank in argument for argument in argv for blank in BLANKS):
        raise scan_refused("boşluk")
    for argument in argv[1:]:
        if argument.startswith("-") and not argument.startswith("--") and \
                any(flag in argument[1:] for flag in "mc"):
            raise scan_refused("bayrak")
        values = [argument]
        if argument.startswith("--") and "=" in argument:
            values.append(argument.split("=", 1)[1])
        for value in values:
            if not value:
                continue
            if os.path.isabs(value):
                if inside(folder, value):
                    raise scan_refused("kayıt klasörü içi")
            elif os.path.lexists(os.path.join(folder, value)):
                raise scan_refused("göreli yol")
    return [program, *argv[1:]]


def end_scan(process):
    """Ends the scan command this tool started, with the process group it leads (POSIX), and reaps it."""
    try:
        if os.name != "nt":
            os.killpg(process.pid, signal.SIGKILL)
        else:
            process.kill()
    except OSError:
        process.kill()
    try:
        process.communicate(timeout=10)
    except subprocess.TimeoutExpired:
        pass


def run_scan(folder, command):
    argv = checked_scan(folder, command)
    # S10e: nothing of the environment may point the interpreter at a module of the record folder
    env = {key: value for key, value in base_env().items() if not key.upper().startswith("PYTHON")}
    try:
        # its own process group (POSIX), so that a timeout ends the command and whatever it started, nothing else
        process = subprocess.Popen(argv, cwd=str(folder), stdin=subprocess.DEVNULL, stdout=subprocess.PIPE,
                                   stderr=subprocess.STDOUT, env=env, start_new_session=os.name != "nt")
    except OSError:
        raise Stop(REFUSED, "RET · tarama komutu çalıştırılamadı; gönderilmedi, kayıt yerelde duruyor")
    try:
        output, _ = process.communicate(timeout=SCAN_TIMEOUT)
    except subprocess.TimeoutExpired:
        end_scan(process)
        raise Stop(REFUSED, "RET · tarama zaman aşımına uğradı; gönderilmedi, kayıt yerelde duruyor")
    text = output.decode("utf-8", "replace")
    annotations = sum(1 for line in text.splitlines() if line.startswith("::warning"))
    counted = max([int(found) for found in SCAN_COUNT.findall(text)] or [0])
    warnings = max(annotations, counted)
    if process.returncode != 0 or warnings > 0:
        raise Stop(REFUSED, "RET · tarama geçmedi; hiçbir şey gönderilmedi, kayıt yerelde duruyor",
                   f"neden: tarama çıkışı {process.returncode}, {warnings} uyarı (ayrıntı: komutu kayıt klasöründe koşun)")


def push(folder):
    """True when sent. Why a push failed is not read from git's text: the caller probes the remote with fetch."""
    return git(folder, "push", "--porcelain", "--no-follow-tags", REMOTE, PUSH_SPEC,
               timeout=NETWORK_TIMEOUT, check=False, network=True).code == 0


def incoming_note(count):
    return f"uyarı · uzaktan {count} satır silindi/değişti (kayıt yalnız sona ekler; engellenmedi)"


def local_note(count):
    return f"uyarı · {count} satır silindi/değişti (kayıt yalnız sona ekler; engellenmedi)"


def send(folder, station, notes, scan=None, counts=None):
    """Steps 3-5 with at most PUSH_ATTEMPTS attempts. Returns (code, result line)."""
    incoming = [0]
    counts = counts if counts is not None else {"local": 0}
    counts.setdefault("attempts", 0)
    offline = (OFFLINE, "BEKLİYOR · uzak depo yok ya da ağ yok; kayıt yerelde duruyor, sonraki eşitlemede gider")
    try:
        for _ in range(PUSH_ATTEMPTS):
            # before the first attempt and after every failed push: a fetch that works says the remote is
            # reachable, so the failure was a refusal (the other computer first, a lock on the remote): try again
            state = fetch(folder)
            if state == "offline":
                return offline
            if state == "ok":
                incoming[0] += merge(folder, station, counts)
                if head_exists(folder) and head(folder) == git(folder, "rev-parse", REMOTE_REF).out.strip():
                    write_last(folder)
                    return OK, "TAMAM · eşit; gönderilecek kayıt yok"
            check_incoming(folder, "HEAD", where="gönderilecek kayıtta", what="gönderilmedi")   # same rules outgoing
            if scan is not None:
                run_scan(folder, scan)
            if push(folder):
                write_last(folder)
                return OK, "TAMAM · kayıt eşitlendi ve gönderildi"
        if fetch(folder) == "offline":
            return offline
        return OFFLINE, (f"BEKLİYOR · uzak ulaşılabilir ama gönderme {PUSH_ATTEMPTS} kez reddedildi; "
                         "kayıt yerelde duruyor, sonraki eşitlemede gider")
    finally:
        if incoming[0]:
            notes.append(incoming_note(incoming[0]))
        if counts["local"]:
            notes.append(local_note(counts["local"]))


# ------------------------------------------------------------------------------------------------------ commands
def notes_for(foreign, removed, skipped=0):
    notes = []
    if skipped:
        notes.append(f"not · {skipped} işletim sistemi dosyası atlandı")
    if foreign:
        notes.append(f"uyarı · {foreign} izinsiz dosya eklenmedi (yalnız ct.md, lanes/, inboxes/, carry/, "
                     "requests/, .gitattributes eşitlenir)")
    if removed:
        notes.append(local_note(removed))
    return notes


USE_CLONE = "RET · uzakta kayıt var: bu bilgisayarda `clone` kullanın; hiçbir şey değiştirilmedi"
UNREACHABLE = "BEKLİYOR · uzak depoya ulaşılamadı; hiçbir şey değiştirilmedi"


def cmd_init(folder, args, notes):
    remote = remote_address(args)
    station = station_code(args)
    repository = is_repository(folder)
    url = None
    if repository:
        require_records_branch(folder)
        url = origin_url(folder)
        if url is not None and url != remote:
            raise Stop(REFUSED, "RET · origin başka bir adrese bakıyor; değiştirilmedi")
    present = records_on_remote(folder, remote)
    if present is None:
        raise Stop(OFFLINE, UNREACHABLE)
    if present:
        # only init run again on its own copy, which already shares the remote's history, may go on
        if not repository or url is None or not head_exists(folder):
            raise Stop(REFUSED, USE_CLONE)
        state = fetch(folder)
        if state == "offline":
            raise Stop(OFFLINE, UNREACHABLE)
        if state != "ok" or git(folder, "merge-base", "HEAD", REMOTE_REF, check=False).code != 0:
            raise Stop(REFUSED, USE_CLONE)
    if not repository:
        git(folder, "init", "-q")
        git(folder, "symbolic-ref", "HEAD", BRANCH_REF)
    require_records_branch(folder)
    lock = take_lock(folder)
    try:
        if merge_in_progress(folder):
            raise Stop(CONFLICT, "ÇAKIŞMA · yarım kalmış bir birleştirme var; kişi çözer")
        ensure_repo_settings(folder, remote)
        if head_exists(folder):
            resumed = finish_pending(folder)
            if resumed:
                notes.append(incoming_note(resumed))
        attributes_changed = ensure_attributes(folder)
        paths, foreign, skipped = check_local(folder)
        if not head_exists(folder):
            notes.extend(notes_for(foreign, 0, skipped))
            if not stage(folder, paths):
                raise Stop(REFUSED, "RET · ilk kayıt için dosya yok; hiçbir şey gönderilmedi")
            commit(folder, station, " · ilk kayıt")
        elif attributes_changed:
            stage(folder, [".gitattributes"])
            commit(folder, station, " · .gitattributes")
        code, line = send(folder, station, notes, scan=args.scan)
        if code == OK:
            line = ("TAMAM · kayıt deposu kuruldu (dal records) ve gönderildi" if not repository
                    else "TAMAM · kayıt deposu zaten vardı; eksikler tamamlandı, geçmiş korunarak gönderildi")
        raise Stop(code, line)
    finally:
        lock.release()


# what `git init` and this tool write into a repository's config; a half copy holding anything else is not reused
HALF_CLONE_KEYS = frozenset({
    "core.repositoryformatversion", "core.filemode", "core.bare", "core.logallrefupdates", "core.ignorecase",
    "core.precomposeunicode", "core.symlinks", "core.protecthfs", "core.protectntfs", "remote.origin.url",
    "remote.origin.fetch", "remote.origin.tagopt", "branch.records.remote", "branch.records.merge"})
HALF_CLONE_ABSENT = ("info/attributes", "objects/info/alternates", "objects/info/http-alternates", "config.worktree",
                     "commondir")


def half_clone_differences(folder, remote):
    """S11: how far the `.git` an earlier clone left behind differs from what git init and this tool write. Nothing
    is run in that repository: its config is read as a plain file (`git config --file ... --list -z`, no includes,
    from the file system root), the rest is looked at with lstat."""
    top = folder / ".git"
    if top.is_symlink() or not top.is_dir():
        return 1
    differences = 0
    config = top / "config"
    if config.is_symlink() or not config.is_file():
        differences += 1
    else:
        listed = git(Path(folder.anchor or os.sep), "config", "--file", str(config), "--list", "-z", raw=True,
                     check=False)
        if listed.code != 0:
            differences += 1
        urls = []
        for item in listed.out.split(b"\0"):
            if not item:
                continue
            key, _, value = item.decode("utf-8", "replace").partition("\n")
            if key.lower() == "remote.origin.url":
                urls.append(value)
            if key.lower() not in HALF_CLONE_KEYS:
                differences += 1
        if urls != [remote]:
            differences += 1
    for relative in HALF_CLONE_ABSENT:
        if os.path.lexists(top / relative):
            differences += 1
    hooks = top / "hooks"
    if os.path.lexists(hooks):
        if hooks.is_symlink() or not hooks.is_dir():
            differences += 1
        else:
            for entry in os.scandir(hooks):
                if not entry.name.endswith(".sample") or not entry.is_file(follow_symlinks=False):
                    differences += 1
    head_file = top / "HEAD"
    if head_file.is_symlink() or not head_file.is_file():
        differences += 1
    return differences


def cmd_clone(folder, args):
    remote = remote_address(args)
    if folder.is_symlink() or (os.path.lexists(folder) and not folder.is_dir()):
        raise Stop(REFUSED, "RET · kayıt klasörünün yerinde klasör olmayan bir şey var; dokunulmadı")
    resume = False
    if folder.is_dir():
        names = os.listdir(folder)
        if names == [".git"]:
            # an earlier clone that never got its files: looked at BEFORE any git command runs in it
            differences = half_clone_differences(folder, remote)
            if differences:
                raise Stop(REFUSED, f"RET · yarım kopyanın içi beklenen gibi değil ({differences} fark); hiçbir şey "
                                    "çalıştırılmadı, hiçbir şey silinmedi", "neden: kişi klasöre bakar")
        if names == [".git"] and is_repository(folder) and not head_exists(folder) and origin_url(folder) == remote:
            resume = True
        elif names:
            raise Stop(REFUSED, "RET · kayıt klasörü dolu; clone yalnız boş ya da olmayan klasöre alır, hiçbir "
                                "dosyaya dokunulmadı")
    elif not folder.parent.is_dir():
        raise Stop(REFUSED, "AYAR · kayıt klasörünün üst klasörü yok; tahmin edilmez")
    else:
        folder.mkdir()
    if not resume:
        git(folder, "init", "-q")
        git(folder, "symbolic-ref", "HEAD", BRANCH_REF)
    ensure_repo_settings(folder, remote)
    state = fetch(folder)
    if state == "offline":
        raise Stop(OFFLINE, "BEKLİYOR · uzak depoya ulaşılamadı; klasörde yalnız .git var, `clone` yeniden "
                            "koşulabilir")
    if state == "missing" or not has_ref(folder, REMOTE_REF):
        raise Stop(REFUSED, "RET · uzakta `records` dalı yok; önce ilk bilgisayarda `init`; klasörde yalnız .git "
                            "kaldı (araç silmez)")
    try:
        check_incoming(folder, REMOTE_REF, what="dosyalar açılmadı")
    except Stop as refused:
        raise Stop(REFUSED, refused.lines[0],
                   "neden: klasörde yalnız .git kaldı (araç silmez); uzak düzelince `clone` yeniden koşulabilir")
    tip = git(folder, "rev-parse", "--verify", f"{REMOTE_REF}^{{commit}}").out.strip()
    git(folder, "update-ref", BRANCH_REF, tip, "")      # creates the branch; refuses when it already exists
    git(folder, "checkout", "-q", "HEAD", "--", ".")
    for name in ALLOWED_DIRS:
        (folder / name.rstrip("/")).mkdir(exist_ok=True)
    write_last(folder)
    raise Stop(OK, "TAMAM · uzak kayıt alındı (dal records)")


def sync_once(folder, args, notes):
    require_repository(folder)
    require_records_branch(folder)
    if merge_in_progress(folder):
        raise Stop(CONFLICT, "ÇAKIŞMA · yarım kalmış bir birleştirme var; kişi çözer")
    station = station_code(args)
    ensure_repo_settings(folder)
    resumed = finish_pending(folder)            # before anything is recorded: HEAD must still be where it was cut
    if resumed:
        notes.append(incoming_note(resumed))
    paths, foreign, skipped = check_local(folder)
    if stage(folder, paths):
        commit(folder, station)
    notes.extend(notes_for(foreign, 0, skipped))
    # S17 F3: the local count goes on with every commit this sync makes later (a refresh during the merge)
    counts = {"local": removed_here(folder), "attempts": 0}
    code, line = send(folder, station, notes, scan=args.scan, counts=counts)
    raise Stop(code, line)


def cmd_sync(folder, args, notes):
    require_repository(folder)
    require_records_branch(folder)
    lock = take_lock(folder)
    try:
        sync_once(folder, args, notes)
    finally:
        lock.release()


def cmd_watch(folder, args, out):
    if not 1 <= args.interval <= 3600 or not 0.01 <= args.max_minutes <= 1440 or \
            (args.max_rounds is not None and not 1 <= args.max_rounds <= 100000):
        raise Stop(REFUSED, "KULLANIM · --interval 1-3600 sn, --max-minutes 0.01-1440, --max-rounds 1-100000")
    require_repository(folder)
    require_records_branch(folder)
    lock = take_lock(folder)
    stop_file = folder / STOP_FILE
    deadline = time.monotonic() + args.max_minutes * 60
    rounds = 0
    try:
        while True:
            if os.path.lexists(stop_file):
                raise Stop(OK, f"TAMAM · durdurma dosyası görüldü; izleme bitti ({rounds} tur)",
                           "not: dosya silinmedi; yeniden başlatmadan önce kişi siler")
            if time.monotonic() >= deadline:
                raise Stop(OK, f"TAMAM · süre doldu; izleme bitti ({rounds} tur)")
            rounds += 1
            notes = []
            try:
                sync_once(folder, args, notes)
            except Stop as done:
                code, lines = done.code, done.lines
            print(f"tur {rounds} · {lines[0]}", file=out)
            for line in lines[1:] + notes:
                print(line, file=out)
            out.flush()
            if code in (REFUSED, CONFLICT):
                raise Stop(code, f"RET · izleme durdu ({rounds}. turda): kişi bakmalı")
            if args.max_rounds is not None and rounds >= args.max_rounds:
                raise Stop(OK, f"TAMAM · izleme bitti ({rounds} tur)")
            waited = 0.0
            while waited < args.interval and not os.path.lexists(stop_file) and time.monotonic() < deadline:
                step = min(1.0, args.interval - waited)
                time.sleep(step)
                waited += step
    finally:
        lock.release()


def cmd_status(folder):
    require_repository(folder)
    branch = require_records_branch(folder)
    if not has_ref(folder, REMOTE_REF) or not head_exists(folder):
        difference = "uzak dal henüz bilinmiyor"
    else:
        counts = git(folder, "rev-list", "--left-right", "--count", f"HEAD...{REMOTE_REF}").out.split()
        difference = f"ileride {counts[0]}, geride {counts[1]} (son bilinen uzak durumu; ağa çıkılmadı)"
    remote = "var" if origin_url(folder) else "yok"
    last = read_text(git_dir(folder) / LAST_NAME)
    last = last.strip() if last and re.match(r"^\d{4}-\d{2}-\d{2} \d{2}:\d{2}\s*$", last) else "hiç"
    waiting, foreign = 0, 0
    for _, path in changed_entries(folder):
        if path == STOP_FILE:
            continue
        if allowed(path):
            waiting += 1
        else:
            foreign += 1
    lock = lock_state(git_dir(folder) / LOCK_NAME)
    raise Stop(OK, f"DURUM · dal {branch} · uzak {remote} · {difference} · son eşitleme {last} · "
                   f"bekleyen {waiting} dosya (izinsiz {foreign}) · kilit {lock} · klasör {shown(folder)}",
               f"yarım kalmış birleştirme notu: {'evet' if os.path.lexists(pending_path(folder)) else 'hayır'}")


class Parser(argparse.ArgumentParser):
    """A usage error names no argument value (it could be anything) and ends 2 like the other refusals."""

    def error(self, message):
        raise Stop(REFUSED, "KULLANIM · komut ya da argüman okunamadı; `record_sync.py --help` komutları gösterir")


def build_parser():
    common = argparse.ArgumentParser(add_help=False)
    common.add_argument("--record", help="kayıt klasörü (verilmezse ayar dosyasının 1. satırı)")
    common.add_argument("--paths", help="ayar dosyası (varsayılan ~/.config/ees/paths)")
    station = argparse.ArgumentParser(add_help=False)
    station.add_argument("--station", help="bilgisayar kodu (yoksa EES_STATION, o da yoksa ?)")
    scan = argparse.ArgumentParser(add_help=False)
    scan.add_argument("--scan", help="göndermeden önce kayıt klasöründe çalışan tarama komutu; program ve yollar "
                                     "mutlak, kayıt klasörünün dışında")
    parser = Parser(description="EES kayıt eşitleme: kayıt klasörü özel bir git deposunun `records` dalı",
                    epilog="Çıkış: 0 tamam · 2 reddedildi · 3 uzak yok (yerelde bekliyor) · 4 çakışma · "
                           "5 başka örnek çalışıyor.")
    sub = parser.add_subparsers(dest="command", required=True, parser_class=Parser)
    init = sub.add_parser("init", parents=[common, station, scan],
                          help="ilk bilgisayar: kayıt klasörünü depo yapar ya da eksiklerini tamamlar; "
                               "aynı geçmişi paylaşan kendi kopyasında yeniden koşulabilir")
    init.add_argument("--remote", required=True, help="uzak deponun adresi")
    clone = sub.add_parser("clone", parents=[common], help="ikinci bilgisayar: uzak kaydı boş klasöre alır")
    clone.add_argument("--remote", required=True, help="uzak deponun adresi")
    sub.add_parser("sync", parents=[common, station, scan], help="kaydet, birleştir, tara, gönder")
    watch = sub.add_parser("watch", parents=[common, station, scan], help="sınırlı döngüde sync")
    watch.add_argument("--interval", type=int, default=20, help="turlar arası saniye (varsayılan 20)")
    watch.add_argument("--max-minutes", type=float, default=600,
                       help="en uzun süre, dakika; kesirli olabilir (varsayılan 600, en az 0.01)")
    watch.add_argument("--max-rounds", type=int, default=None, help="en çok tur")
    sub.add_parser("status", parents=[common], help="dal, uzakla fark, son eşitleme, bekleyen, kilit")
    return parser


def main(argv=None, out=None):
    out = out or sys.stdout
    notes = []
    try:
        args = build_parser().parse_args(argv)
        if args.command != "status":
            require_git_version()
        folder = record_folder(args, must_exist=args.command != "clone")
        if args.command == "init":
            cmd_init(folder, args, notes)
        elif args.command == "clone":
            cmd_clone(folder, args)
        elif args.command == "sync":
            cmd_sync(folder, args, notes)
        elif args.command == "watch":
            cmd_watch(folder, args, out)
        else:
            cmd_status(folder)
        raise Stop(OK, "TAMAM")
    except Stop as done:
        for line in done.lines + notes:
            print(line, file=out)
        return done.code
    except OSError:
        print("RET · dosya sistemi hatası; sonuç geçersiz", file=out)
        return REFUSED


if __name__ == "__main__":
    for stream in (sys.stdout, sys.stderr):
        if hasattr(stream, "reconfigure"):
            stream.reconfigure(encoding="utf-8", errors="replace")
    sys.exit(main())
