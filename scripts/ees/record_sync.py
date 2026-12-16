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
        repository already shares its history: init may be run again on its own copy. A folder that is no repository yet: `git init`,
        branch `records`, `.gitattributes` with the union lines, a first commit of the allowed paths, `origin`,
        then (with --scan, the scan first) `git push -u origin HEAD:records`. A folder that already is a repository
        only gets what it lacks; no history is rewritten, an `origin` pointing elsewhere is not changed (refused).
clone   the SECOND computer. The record folder must be missing (its parent existing) or empty; a folder with
        anything in it is refused and nothing in it is touched. Only the remote branch `records` is taken, then the
        empty folders lanes/, inboxes/, carry/, requests/ are made (git carries no empty folder).
sync    (1) stages ONLY ct.md, lanes/, inboxes/, carry/, requests/ and .gitattributes, each by its explicit path;
        any other changed or untracked file is left alone and only counted ("N izinsiz dosya"), never named;
        (2) one commit when something is staged (`kayıt: <station> · <date time>`); (3) `git fetch origin`,
        `git merge --no-edit origin/records`; a merge that still fails is aborted (`git merge --abort`), exit 4,
        nothing is sent; a remote `records` from another root (no common history) is not merged at all: exit 2,
        nothing sent, no file changed; (4) with --scan the command runs in the record folder before anything is sent; an exit
        other than 0, a warning count above 0 or a timeout sends nothing, exit 2; (5) `git push origin HEAD:records`;
        when a push fails, git's text is not read: `git fetch origin` probes the remote; reachable means refused
        (the other computer was first, a lock on the remote) and steps 3-5 repeat, at most 3 pushes in all, then
        exit 3 "uzak ulaşılabilir ama gönderme 3 kez reddedildi"; (6) a fetch that fails: the commit stays local,
        exit 3 "uzak depo yok ya da ağ yok". Lines removed or changed (not appended) are not blocked; sync reports them,
        on this side ("N satır silindi/değişti") and in what came from the remote ("uzaktan N satır silindi/değişti").
watch   sync in a bounded loop, in this process (no recursion; its children are git and the --scan command, which
        runs before every send as in sync). One instance per record folder: the lock .git/ees-sync.lock holds the
        pid; a lock whose pid is dead is taken over. A file `.ees-sync-stop` in the record folder ends the loop
        cleanly (the file is left for the person to remove); so does --max-minutes (a fraction is allowed, at least
        0.01). It stops at the first refusal (2) or conflict (4).
status  branch, ahead / behind against the last known remote state (no network), last successful sync, files
        waiting, lock state. No name, e-mail, remote address or full path is printed (the home folder as ~).

The record folder is --record, or else the first non-empty line of the --paths file (default ~/.config/ees/paths);
nothing is guessed when it is missing (exit 2). The folder must be the top of its own repository. Every command
works on the branch `records` only: any other branch (main, master, another name) or a detached HEAD is refused.
There is no --force, no rebase, no reset, no history rewrite, no merge of unrelated histories. Every commit the tool
makes (merge commits included) has the author and committer ees-kayit-<station code, or x> / ees-kayit@invalid,
whatever git is set to: no person's identity enters the record. Every git call and the scan have a timeout.
sync and init take the same lock as watch, so a manual sync while watch runs ends 5.

Exit codes: 0 done · 2 refused (settings, branch, scan, usage) · 3 remote not reachable (the record waits locally)
· 4 merge conflict · 5 another instance is running.

Known limits: the lock's pid is checked for life, not for identity (a reused pid keeps a stale lock until it ends);
on Windows the life check goes through the Win32 API and was not measured there; the scan sees only what the
command prints (`N uyarı` and `::warning` lines are counted); a scan that times out is ended with its process group
(POSIX), a process that left that group survives; a git call that times out is ended alone (its own children, such
as ssh, are not followed: git is not put in a group of its own, so it can still ask the terminal).
"""
import sys

sys.dont_write_bytecode = True   # before any other import: no .pyc left behind

import argparse      # noqa: E402
import datetime      # noqa: E402
import os            # noqa: E402
import re            # noqa: E402
import shlex         # noqa: E402
import signal        # noqa: E402
import stat          # noqa: E402
import subprocess    # noqa: E402
import time          # noqa: E402
from pathlib import Path   # noqa: E402

BRANCH = "records"
REMOTE = "origin"
REMOTE_REF = "origin/records"
ALLOWED_FILES = ("ct.md", ".gitattributes")
ALLOWED_DIRS = ("lanes/", "inboxes/", "carry/", "requests/")
ATTRIBUTE_LINES = ("*.md merge=union", "carry/* merge=union", "requests/* merge=union")
STOP_FILE = ".ees-sync-stop"
LOCK_NAME = "ees-sync.lock"
LAST_NAME = "ees-sync-last"
IDENTITY_NAME = "ees-kayit-{}"
IDENTITY_EMAIL = "ees-kayit@invalid"
LOCAL_TIMEOUT = 60          # seconds, any git call that stays on this computer
NETWORK_TIMEOUT = 120       # ls-remote, fetch, clone and push
SCAN_TIMEOUT = 600
PUSH_ATTEMPTS = 3
STALE_UNREADABLE_LOCK = 60  # seconds: a lock without a readable pid is taken over only after this
STATION_SHAPE = re.compile(r"^[A-Za-z0-9._-]{1,20}$")
SCAN_COUNT = re.compile(r"(\d+) uyar(?:ı|\\u0131)")
# what would point git somewhere else than the record folder, or put a person's identity on a commit
SCRUBBED_ENV = ("GIT_DIR", "GIT_WORK_TREE", "GIT_INDEX_FILE", "GIT_OBJECT_DIRECTORY", "GIT_COMMON_DIR",
                "GIT_ALTERNATE_OBJECT_DIRECTORIES", "GIT_NAMESPACE", "GIT_PREFIX", "GIT_AUTHOR_NAME",
                "GIT_AUTHOR_EMAIL", "GIT_COMMITTER_NAME", "GIT_COMMITTER_EMAIL", "EMAIL")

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
    return {key: value for key, value in os.environ.items() if key not in SCRUBBED_ENV}


def git_env():
    env = base_env()
    env.update(LC_ALL="C", LANGUAGE="C", GIT_TERMINAL_PROMPT="0", GIT_LITERAL_PATHSPECS="1", GIT_MERGE_AUTOEDIT="no")
    return env


def identity_args(station):
    """The tool's own identity for every commit; set for user, author and committer, so no git setting of the
    person (user.*, author.*, committer.*) can come through."""
    name = IDENTITY_NAME.format("x" if station == "?" else station)
    args = []
    for key in ("user", "author", "committer"):
        args += ["-c", f"{key}.name={name}", "-c", f"{key}.email={IDENTITY_EMAIL}"]
    return args


def git(folder, *args, timeout=LOCAL_TIMEOUT, check=True, station=None, raw=False):
    command = ["git"] + (identity_args(station) if station is not None else []) + ["-C", str(folder), *args]
    try:
        done = subprocess.run(command, stdin=subprocess.DEVNULL, stdout=subprocess.PIPE, stderr=subprocess.PIPE,
                              env=git_env(), timeout=timeout)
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
    found = git(folder, "symbolic-ref", "--quiet", "--short", "HEAD", check=False)
    name = found.out.strip()
    if found.code != 0 or not name:
        raise Stop(REFUSED, "RET · geçerli dal yok (HEAD ayrık); kayıt yalnız `records` dalında tutulur")
    if name != BRANCH:
        raise Stop(REFUSED, "RET · geçerli dal `records` değil; kayıt yalnız o dalda tutulur, hiçbir şey "
                            "değiştirilmedi")
    return name


def git_dir(folder):
    return Path(git(folder, "rev-parse", "--absolute-git-dir").out.strip())


def has_ref(folder, ref):
    return git(folder, "rev-parse", "--quiet", "--verify", f"{ref}^{{commit}}", check=False).code == 0


def head_exists(folder):
    return has_ref(folder, "HEAD")


def head(folder):
    return git(folder, "rev-parse", "HEAD").out.strip() if head_exists(folder) else None


def merge_in_progress(folder):
    return has_ref(folder, "MERGE_HEAD")


def allowed(path):
    return path in ALLOWED_FILES or path.startswith(ALLOWED_DIRS)


def changed_entries(folder):
    found = git(folder, "status", "--porcelain=v1", "-z", "--untracked-files=all", "--no-renames", raw=True)
    entries = []
    for item in found.out.split(b"\0"):
        if len(item) > 3:
            entries.append((item[:2].decode("ascii", "replace"), os.fsdecode(item[3:])))
    return entries


def staged_paths(folder):
    found = git(folder, "diff", "--cached", "--name-only", "-z", "--no-renames", raw=True)
    return [os.fsdecode(item) for item in found.out.split(b"\0") if item]


def stage(folder, only=None):
    """Stages the allowed paths that changed, each by its explicit path. Returns (izinsiz count, staged?)."""
    to_add, foreign = [], 0
    for state, path in changed_entries(folder):
        if path == STOP_FILE:
            continue
        if not allowed(path):
            foreign += 1
            continue
        if only is not None and path not in only:
            continue
        if state == "??" or state[1] != " ":      # untracked, or changed in the working tree
            to_add.append(path)
    for start in range(0, len(to_add), 200):
        git(folder, "add", "--", *to_add[start:start + 200])
    staged = staged_paths(folder)
    outside = [path for path in staged if not allowed(path)]
    if outside:
        raise Stop(REFUSED, f"RET · sahnede {len(outside)} izinsiz dosya var; kayda alınmadı, kişi sahneden çıkarır")
    return foreign, bool(staged)


def commit(folder, station, suffix=""):
    message = f"kayıt: {station} · {datetime.datetime.now().strftime('%Y-%m-%d %H:%M')}{suffix}"
    git(folder, "commit", "-q", "-m", message, station=station)


def ensure_attributes(folder):
    """Appends the union lines that .gitattributes lacks; True when the file changed."""
    target = folder / ".gitattributes"
    if target.is_symlink() or (target.exists() and not target.is_file()):
        raise Stop(REFUSED, "RET · .gitattributes düzenli bir dosya değil; dokunulmadı")
    text = target.read_text(encoding="utf-8") if target.exists() else ""
    present = {line.strip() for line in text.splitlines()}
    missing = [line for line in ATTRIBUTE_LINES if line not in present]
    if not missing:
        return False
    if text and not text.endswith("\n"):
        text += "\n"
    target.write_text(text + "".join(line + "\n" for line in missing), encoding="utf-8")
    return True


def deleted_lines(folder, revisions):
    """Lines removed or changed in `git diff <revisions>` (append-only is expected)."""
    found = git(folder, "diff", "--numstat", "--no-renames", revisions, check=False)
    total = 0
    for line in found.out.splitlines():
        parts = line.split("\t")
        if len(parts) >= 3 and parts[1].isdigit():
            total += int(parts[1])
    return total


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

    def acquire(self):
        for _ in range(3):
            try:
                fd = os.open(self.path, os.O_WRONLY | os.O_CREAT | os.O_EXCL, 0o644)
            except FileExistsError:
                if lock_state(self.path) != "bayat":
                    return False
                aside = self.path.with_name(f"{LOCK_NAME}.{os.getpid()}.bayat")
                try:
                    os.replace(self.path, aside)
                except FileNotFoundError:
                    continue
                if lock_state(aside) == "çalışıyor":   # a fresh lock was moved by mistake: put it back
                    try:
                        os.link(aside, self.path)
                    except OSError:
                        pass
                    os.unlink(aside)
                    return False
                os.unlink(aside)
                continue
            with os.fdopen(fd, "w", encoding="utf-8") as handle:
                handle.write(f"{os.getpid()}\n")
            self.held = True
            return True
        return False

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
def fetch(folder):
    return git(folder, "fetch", "--quiet", REMOTE, timeout=NETWORK_TIMEOUT, check=False).code == 0


def remote_has_records(folder, remote):
    done = git(folder, "ls-remote", "--heads", remote, BRANCH, timeout=NETWORK_TIMEOUT, check=False)
    if done.code != 0:
        raise Stop(OFFLINE, "BEKLİYOR · uzak depoya ulaşılamadı; hiçbir şey değiştirilmedi")
    return any(line.split("\t")[-1].strip() == f"refs/heads/{BRANCH}" for line in done.out.splitlines())


def merge(folder, station):
    """Merges origin/records; returns the lines the incoming change removed or changed."""
    if not has_ref(folder, REMOTE_REF):
        return 0
    if git(folder, "merge-base", "--is-ancestor", REMOTE_REF, "HEAD", check=False).code == 0:
        return 0
    before = head(folder)
    if before and git(folder, "merge-base", "HEAD", REMOTE_REF, check=False).code != 0:
        # the remote's records come from another root: not merged at all (no unrelated-history merge), not sent
        raise Stop(REFUSED, "RET · uzaktaki records başka bir kökten geliyor; birleştirilmedi, hiçbir şey "
                            "gönderilmedi", "neden: origin başka bir kayda bakıyor olabilir; kişi bakar")
    done = git(folder, "merge", "--no-edit", "-q", REMOTE_REF, station=station, check=False)
    if done.code != 0:
        if merge_in_progress(folder):
            git(folder, "merge", "--abort", check=False)
        raise Stop(CONFLICT, "ÇAKIŞMA · birleştirme yapılamadı; geri alındı, hiçbir şey gönderilmedi",
                   "neden: aynı yer iki bilgisayarda farklı değişmiş ya da birleşmeyen bir dosya; kişi çözer")
    return deleted_lines(folder, f"{before}..HEAD") if before else 0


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
    try:
        argv = shlex.split(command, posix=os.name != "nt")
    except ValueError:
        raise Stop(REFUSED, "AYAR · tarama komutu okunamadı; gönderilmedi")
    if not argv:
        raise Stop(REFUSED, "AYAR · tarama komutu boş; gönderilmedi")
    env = base_env()
    env.setdefault("PYTHONIOENCODING", "utf-8")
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


def push(folder, upstream=False):
    """True when sent. Why a push failed is not read from git's text: the caller probes the remote with fetch."""
    args = ["push", "--porcelain"] + (["-u"] if upstream else []) + [REMOTE, f"HEAD:{BRANCH}"]
    return git(folder, *args, timeout=NETWORK_TIMEOUT, check=False).code == 0


def send(folder, station, notes, scan=None, upstream=False):
    """Steps 3-5 with at most PUSH_ATTEMPTS attempts. Returns (code, result line)."""
    incoming = [0]

    def note_incoming():
        if incoming[0]:
            notes.append(f"uyarı · uzaktan {incoming[0]} satır silindi/değişti (kayıt yalnız sona ekler; "
                         "engellenmedi)")

    offline = (OFFLINE, "BEKLİYOR · uzak depo yok ya da ağ yok; kayıt yerelde duruyor, sonraki eşitlemede gider")
    try:
        for _ in range(PUSH_ATTEMPTS):
            # before the first attempt and after every failed push: a fetch that works says the remote is
            # reachable, so the failure was a refusal (the other computer first, a lock on the remote): try again
            if not fetch(folder):
                return offline
            incoming[0] += merge(folder, station)
            if not upstream and has_ref(folder, REMOTE_REF) and head_exists(folder) and \
                    head(folder) == git(folder, "rev-parse", REMOTE_REF).out.strip():
                write_last(folder)
                return OK, "TAMAM · eşit; gönderilecek kayıt yok"
            if scan is not None:
                run_scan(folder, scan)
            if push(folder, upstream):
                write_last(folder)
                return OK, "TAMAM · kayıt eşitlendi ve gönderildi"
        if not fetch(folder):
            return offline
        return OFFLINE, (f"BEKLİYOR · uzak ulaşılabilir ama gönderme {PUSH_ATTEMPTS} kez reddedildi; "
                         "kayıt yerelde duruyor, sonraki eşitlemede gider")
    finally:
        note_incoming()


# ------------------------------------------------------------------------------------------------------ commands
def notes_for(foreign, removed):
    notes = []
    if foreign:
        notes.append(f"uyarı · {foreign} izinsiz dosya eklenmedi (yalnız ct.md, lanes/, inboxes/, carry/, "
                     "requests/, .gitattributes eşitlenir)")
    if removed:
        notes.append(f"uyarı · {removed} satır silindi/değişti (kayıt yalnız sona ekler; engellenmedi)")
    return notes


USE_CLONE = "RET · uzakta kayıt var: bu bilgisayarda `clone` kullanın; hiçbir şey değiştirilmedi"


def cmd_init(folder, args, notes):
    remote = remote_address(args)
    station = station_code(args)
    repository = is_repository(folder)
    if repository:
        require_records_branch(folder)
        url = git(folder, "remote", "get-url", REMOTE, check=False)
        if url.code == 0 and url.out.strip() != remote:
            raise Stop(REFUSED, "RET · origin başka bir adrese bakıyor; değiştirilmedi")
        has_origin = url.code == 0
    if remote_has_records(folder, remote):
        # only init run again on the repository that already shares the remote's history may go on
        if not repository or not has_origin or not head_exists(folder):
            raise Stop(REFUSED, USE_CLONE)
        if not fetch(folder):
            raise Stop(OFFLINE, "BEKLİYOR · uzak depoya ulaşılamadı; hiçbir şey değiştirilmedi")
        if git(folder, "merge-base", "HEAD", REMOTE_REF, check=False).code != 0:
            raise Stop(REFUSED, USE_CLONE)
    if not repository:
        git(folder, "init", "-q")
        git(folder, "symbolic-ref", "HEAD", f"refs/heads/{BRANCH}")
    require_records_branch(folder)
    lock = take_lock(folder)
    try:
        if merge_in_progress(folder):
            raise Stop(CONFLICT, "ÇAKIŞMA · yarım kalmış bir birleştirme var; kişi çözer")
        attributes_changed = ensure_attributes(folder)
        if not head_exists(folder):
            foreign, staged = stage(folder)
            notes.extend(notes_for(foreign, 0))
            if not staged:
                raise Stop(REFUSED, "RET · ilk kayıt için dosya yok; hiçbir şey gönderilmedi")
            commit(folder, station, " · ilk kayıt")
        elif attributes_changed:
            stage(folder, only={".gitattributes"})
            commit(folder, station, " · .gitattributes")
        if git(folder, "remote", "get-url", REMOTE, check=False).code != 0:
            git(folder, "remote", "add", REMOTE, remote)
        code, line = send(folder, station, notes, scan=args.scan, upstream=True)
        if code == OK:
            line = ("TAMAM · kayıt deposu kuruldu (dal records) ve gönderildi" if not repository
                    else "TAMAM · kayıt deposu zaten vardı; eksikler tamamlandı, geçmiş korunarak gönderildi")
        raise Stop(code, line)
    finally:
        lock.release()


def cmd_clone(folder, args):
    remote = remote_address(args)
    if folder.is_symlink() or (os.path.lexists(folder) and not folder.is_dir()):
        raise Stop(REFUSED, "RET · kayıt klasörünün yerinde klasör olmayan bir şey var; dokunulmadı")
    if folder.is_dir():
        if any(True for _ in os.scandir(folder)):
            raise Stop(REFUSED, "RET · kayıt klasörü dolu; clone yalnız boş ya da olmayan klasöre alır, hiçbir "
                                "dosyaya dokunulmadı")
    elif not folder.parent.is_dir():
        raise Stop(REFUSED, "AYAR · kayıt klasörünün üst klasörü yok; tahmin edilmez")
    done = git(folder.parent, "clone", "--quiet", "--branch", BRANCH, "--single-branch", "--no-tags", "--", remote,
               str(folder), timeout=NETWORK_TIMEOUT, check=False)
    if done.code != 0:
        if done.code is not None and "not found in upstream" in done.err:
            raise Stop(REFUSED, "RET · uzakta `records` dalı yok; önce ilk bilgisayarda `init`")
        raise Stop(OFFLINE, "BEKLİYOR · uzak depoya ulaşılamadı; kayıt alınmadı")
    require_records_branch(folder)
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
    foreign, staged = stage(folder)
    if staged:
        commit(folder, station)
    notes.extend(notes_for(foreign, removed_here(folder)))
    code, line = send(folder, station, notes, scan=args.scan)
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
    remote = "var" if git(folder, "remote", "get-url", REMOTE, check=False).code == 0 else "yok"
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
                   f"bekleyen {waiting} dosya (izinsiz {foreign}) · kilit {lock} · klasör {shown(folder)}")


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
    scan.add_argument("--scan", help="göndermeden önce kayıt klasöründe çalışan tarama komutu")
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
