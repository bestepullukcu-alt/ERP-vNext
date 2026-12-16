#!/usr/bin/env python3
"""EES record sync -- the record folder as a copy of a PRIVATE git repository, shared by two computers.

The EES record (ct.md, lanes/*.md, inboxes/*.md, carry/*) lives outside this repository, in the folder named on the
first line of ~/.config/ees/paths. This tool makes that folder a git repository on the branch `records` and keeps it
equal with one remote (`origin`). Record files are append-only, and two computers may add lines to the end of the
same file at the same time: `.gitattributes` gives `*.md` and `carry/*` the union merge, which keeps the lines of
both sides.

    python3 scripts/ees/record_sync.py init --remote <address> [--record <folder>] [--paths <file>] [--station <code>]
    python3 scripts/ees/record_sync.py sync [--scan <command>] [--record ...] [--paths ...] [--station <code>]
    python3 scripts/ees/record_sync.py watch [--interval 20] [--max-minutes 600] [--max-rounds N] [--record ...]
    python3 scripts/ees/record_sync.py status [--record ...] [--paths ...]

init    a folder that is no repository yet: `git init`, branch `records` (never main / master), `.gitattributes`
        with the two union lines, a first commit of the allowed paths, `origin`, then fetch, merge (a remote that
        already holds `records` is merged in, its history kept) and `git push -u origin HEAD:records`. A folder that
        already is a repository only gets what it lacks; no history is rewritten, an `origin` pointing elsewhere is
        not changed (refused).
sync    (1) stages ONLY ct.md, lanes/, inboxes/, carry/ and .gitattributes, each by its explicit path; any other
        changed or untracked file is left alone and only counted ("N izinsiz dosya"), never named; (2) one commit
        when something is staged (`kayıt: <station> · <date time>`); (3) `git fetch origin`, `git merge --no-edit
        origin/records`; a merge that still fails is aborted (`git merge --abort`), exit 4, nothing is sent;
        (4) with --scan the command runs in the record folder before anything is sent; an exit other than 0 or a
        warning count above 0 sends nothing, exit 2; (5) `git push origin HEAD:records`; a push refused because the
        other computer was first repeats steps 3-5, at most 3 attempts in all; (6) no network: the commit stays
        local, exit 3. Lines removed or changed (not appended) are not blocked; sync reports "N satır silindi/değişti".
watch   sync in a bounded loop, in this process (no recursion; its only child processes are git). One instance per
        record folder: the lock .git/ees-sync.lock holds the pid; a lock whose pid is dead is taken over. A file
        `.ees-sync-stop` in the record folder ends the loop cleanly (the file is left for the person to remove).
        It stops at the first refusal (2) or conflict (4): those need the person. watch takes no --scan.
status  branch, ahead / behind against the last known remote state (no network), last successful sync, files
        waiting, lock state. No name, e-mail, remote address or full path is printed (the home folder as ~).

The record folder is --record, or else the first non-empty line of the --paths file (default ~/.config/ees/paths);
nothing is guessed when it is missing (exit 2). The folder must be the top of its own repository. On main or master
every command refuses. There is no --force, no rebase, no reset, no history rewrite. When git has no user name and
e-mail, commits are made as ees-kayit / ees-kayit@invalid (no person's name). Every git call has a timeout.
sync and init take the same lock as watch, so a manual sync while watch runs ends 5.

Exit codes: 0 done · 2 refused (settings, branch, scan, usage) · 3 remote not reachable (the record waits locally)
· 4 merge conflict · 5 another instance is running.

Known limits: the lock's pid is checked for life, not for identity (a reused pid keeps a stale lock until it ends);
on Windows the life check goes through the Win32 API and was not measured there; the scan sees only what the
command prints (`N uyarı` and `::warning` lines are counted); watch sends without a scan.
"""
import sys

sys.dont_write_bytecode = True   # before any other import: no .pyc left behind

import argparse      # noqa: E402
import datetime      # noqa: E402
import os            # noqa: E402
import re            # noqa: E402
import shlex         # noqa: E402
import stat          # noqa: E402
import subprocess    # noqa: E402
import time          # noqa: E402
from pathlib import Path   # noqa: E402

BRANCH = "records"
REMOTE = "origin"
REMOTE_REF = "origin/records"
FORBIDDEN_BRANCHES = ("main", "master")
ALLOWED_FILES = ("ct.md", ".gitattributes")
ALLOWED_DIRS = ("lanes/", "inboxes/", "carry/")
ATTRIBUTE_LINES = ("*.md merge=union", "carry/* merge=union")
STOP_FILE = ".ees-sync-stop"
LOCK_NAME = "ees-sync.lock"
LAST_NAME = "ees-sync-last"
FALLBACK_IDENTITY = ("ees-kayit", "ees-kayit@invalid")
LOCAL_TIMEOUT = 60          # seconds, any git call that stays on this computer
NETWORK_TIMEOUT = 120       # fetch and push
SCAN_TIMEOUT = 600
PUSH_ATTEMPTS = 3
STALE_UNREADABLE_LOCK = 60  # seconds: a lock without a readable pid is taken over only after this
STATION_SHAPE = re.compile(r"^[A-Za-z0-9._-]{1,20}$")
SCAN_COUNT = re.compile(r"(\d+) uyar(?:ı|\\u0131)")
# what would point git somewhere else than the record folder when the tool runs from inside another git command
SCRUBBED_ENV = ("GIT_DIR", "GIT_WORK_TREE", "GIT_INDEX_FILE", "GIT_OBJECT_DIRECTORY", "GIT_COMMON_DIR",
                "GIT_ALTERNATE_OBJECT_DIRECTORIES", "GIT_NAMESPACE", "GIT_PREFIX")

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
    env = {key: value for key, value in os.environ.items() if key not in SCRUBBED_ENV}
    return env


def git_env():
    env = base_env()
    env.update(LC_ALL="C", LANGUAGE="C", GIT_TERMINAL_PROMPT="0", GIT_LITERAL_PATHSPECS="1", GIT_MERGE_AUTOEDIT="no")
    return env


def git(folder, *args, timeout=LOCAL_TIMEOUT, check=True, identity=None, raw=False):
    command = ["git"]
    if identity:
        command += ["-c", f"user.name={identity[0]}", "-c", f"user.email={identity[1]}"]
    command += ["-C", str(folder), *args]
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


def record_folder(args):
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
    if not folder.is_dir():
        raise Stop(REFUSED, "AYAR · kayıt klasörü yok")
    return folder


def station_code(args):
    code = args.station if args.station is not None else os.environ.get("EES_STATION", "")
    code = code.strip()
    if not code:
        return "?"
    if not STATION_SHAPE.match(code):
        raise Stop(REFUSED, "AYAR · bilgisayar kodu geçersiz (harf, rakam, . _ -; en çok 20)")
    return code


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
        raise Stop(REFUSED, "RET · kayıt klasörü git deposu değil; önce `record_sync.py init --remote <adres>`")


def current_branch(folder):
    found = git(folder, "symbolic-ref", "--quiet", "--short", "HEAD", check=False)
    name = found.out.strip()
    if found.code != 0 or not name:
        raise Stop(REFUSED, "RET · geçerli dal yok (HEAD ayrık); kayıt bir dalda tutulur")
    if name in FORBIDDEN_BRANCHES:
        raise Stop(REFUSED, f"RET · geçerli dal {name}: kayıt bu dalda tutulmaz; hiçbir şey değiştirilmedi")
    return name


def git_dir(folder):
    return Path(git(folder, "rev-parse", "--absolute-git-dir").out.strip())


def has_ref(folder, ref):
    return git(folder, "rev-parse", "--quiet", "--verify", f"{ref}^{{commit}}", check=False).code == 0


def head_exists(folder):
    return has_ref(folder, "HEAD")


def merge_in_progress(folder):
    return has_ref(folder, "MERGE_HEAD")


def identity(folder):
    name = git(folder, "config", "--get", "user.name", check=False).out.strip()
    email = git(folder, "config", "--get", "user.email", check=False).out.strip()
    return None if name and email else FALLBACK_IDENTITY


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
    git(folder, "commit", "-q", "-m", message, identity=identity(folder))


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


def removed_lines(folder):
    """Lines removed or changed on this side since the common point with the remote (append-only is expected)."""
    if not head_exists(folder) or not has_ref(folder, REMOTE_REF):
        return 0
    found = git(folder, "diff", "--numstat", "--no-renames", f"{REMOTE_REF}...HEAD", check=False)
    total = 0
    for line in found.out.splitlines():
        parts = line.split("\t")
        if len(parts) >= 3 and parts[1].isdigit():
            total += int(parts[1])
    return total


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


def merge(folder, unrelated=False):
    if not has_ref(folder, REMOTE_REF):
        return
    if git(folder, "merge-base", "--is-ancestor", REMOTE_REF, "HEAD", check=False).code == 0:
        return
    args = ["merge", "--no-edit", "-q"]
    if unrelated and git(folder, "merge-base", "HEAD", REMOTE_REF, check=False).code != 0:
        args.append("--allow-unrelated-histories")   # init only: a remote that already holds the record
    done = git(folder, *args, REMOTE_REF, identity=identity(folder), check=False)
    if done.code != 0:
        if merge_in_progress(folder):
            git(folder, "merge", "--abort", check=False)
        raise Stop(CONFLICT, "ÇAKIŞMA · birleştirme yapılamadı; geri alındı, hiçbir şey gönderilmedi",
                   "neden: aynı yer iki bilgisayarda farklı değişmiş ya da birleşmeyen bir dosya; kişi çözer")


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
        done = subprocess.run(argv, cwd=str(folder), stdin=subprocess.DEVNULL, stdout=subprocess.PIPE,
                              stderr=subprocess.STDOUT, env=env, timeout=SCAN_TIMEOUT)
    except subprocess.TimeoutExpired:
        raise Stop(REFUSED, "RET · tarama zaman aşımına uğradı; gönderilmedi, kayıt yerelde duruyor")
    except OSError:
        raise Stop(REFUSED, "RET · tarama komutu çalıştırılamadı; gönderilmedi, kayıt yerelde duruyor")
    text = done.stdout.decode("utf-8", "replace")
    annotations = sum(1 for line in text.splitlines() if line.startswith("::warning"))
    counted = max([int(found) for found in SCAN_COUNT.findall(text)] or [0])
    warnings = max(annotations, counted)
    if done.returncode != 0 or warnings > 0:
        raise Stop(REFUSED, "RET · tarama geçmedi; hiçbir şey gönderilmedi, kayıt yerelde duruyor",
                   f"neden: tarama çıkışı {done.returncode}, {warnings} uyarı (ayrıntı: komutu kayıt klasöründe koşun)")


def push(folder, upstream=False):
    """'sent', 'race' (the other computer was first) or 'offline'."""
    args = ["push", "--porcelain"] + (["-u"] if upstream else []) + [REMOTE, f"HEAD:{BRANCH}"]
    done = git(folder, *args, timeout=NETWORK_TIMEOUT, check=False)
    if done.code == 0:
        return "sent"
    if done.code is not None and "[rejected]" in done.out + done.err:
        return "race"
    return "offline"


def send(folder, scan=None, unrelated=False, upstream=False):
    """Steps 3-5 with at most PUSH_ATTEMPTS attempts. Returns (code, result line)."""
    for _ in range(PUSH_ATTEMPTS):
        if not fetch(folder):
            return OFFLINE, "BEKLİYOR · uzak depoya ulaşılamadı; kayıt yerelde duruyor, sonraki eşitlemede gider"
        merge(folder, unrelated)
        if not upstream and has_ref(folder, REMOTE_REF) and head_exists(folder) and \
                git(folder, "rev-parse", "HEAD").out.strip() == git(folder, "rev-parse", REMOTE_REF).out.strip():
            write_last(folder)
            return OK, "TAMAM · eşit; gönderilecek kayıt yok"
        if scan is not None:
            run_scan(folder, scan)
        result = push(folder, upstream)
        if result == "sent":
            write_last(folder)
            return OK, "TAMAM · kayıt eşitlendi ve gönderildi"
        if result == "offline":
            return OFFLINE, "BEKLİYOR · gönderilemedi (uzak depo yok ya da ağ yok); kayıt yerelde duruyor"
    return OFFLINE, (f"BEKLİYOR · gönderme {PUSH_ATTEMPTS} kez reddedildi (öteki bilgisayar da gönderiyor); "
                     "kayıt yerelde duruyor, sonraki eşitlemede gider")


# ------------------------------------------------------------------------------------------------------ commands
def notes_for(foreign, removed):
    notes = []
    if foreign:
        notes.append(f"uyarı · {foreign} izinsiz dosya eklenmedi (yalnız ct.md, lanes/, inboxes/, carry/, "
                     ".gitattributes eşitlenir)")
    if removed:
        notes.append(f"uyarı · {removed} satır silindi/değişti (kayıt yalnız sona ekler; engellenmedi)")
    return notes


def cmd_init(folder, args, notes):
    remote = (args.remote or "").strip()
    if not remote or any(ord(ch) < 32 for ch in remote):
        raise Stop(REFUSED, "KULLANIM · --remote boş ya da okunamıyor")
    station = station_code(args)
    created = False
    if not is_repository(folder):
        git(folder, "init", "-q")
        git(folder, "symbolic-ref", "HEAD", f"refs/heads/{BRANCH}")
        created = True
    current_branch(folder)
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
        url = git(folder, "remote", "get-url", REMOTE, check=False)
        if url.code != 0:
            git(folder, "remote", "add", REMOTE, remote)
        elif url.out.strip() != remote:
            raise Stop(REFUSED, "RET · origin başka bir adrese bakıyor; değiştirilmedi")
        code, line = send(folder, unrelated=True, upstream=True)
        if code == OK:
            line = ("TAMAM · kayıt deposu kuruldu (dal records) ve gönderildi" if created
                    else "TAMAM · kayıt deposu zaten vardı; eksikler tamamlandı, geçmiş korunarak gönderildi")
        raise Stop(code, line)
    finally:
        lock.release()


def sync_once(folder, args, notes):
    require_repository(folder)
    current_branch(folder)
    if merge_in_progress(folder):
        raise Stop(CONFLICT, "ÇAKIŞMA · yarım kalmış bir birleştirme var; kişi çözer")
    station = station_code(args)
    foreign, staged = stage(folder)
    if staged:
        commit(folder, station)
    notes.extend(notes_for(foreign, removed_lines(folder)))
    code, line = send(folder, scan=getattr(args, "scan", None))
    raise Stop(code, line)


def cmd_sync(folder, args, notes):
    require_repository(folder)
    current_branch(folder)
    lock = take_lock(folder)
    try:
        sync_once(folder, args, notes)
    finally:
        lock.release()


def cmd_watch(folder, args, out):
    if not 1 <= args.interval <= 3600 or not 1 <= args.max_minutes <= 1440 or \
            (args.max_rounds is not None and not 1 <= args.max_rounds <= 100000):
        raise Stop(REFUSED, "KULLANIM · --interval 1-3600 sn, --max-minutes 1-1440, --max-rounds 1-100000")
    require_repository(folder)
    current_branch(folder)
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
    branch = current_branch(folder)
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
    parser = Parser(description="EES kayıt eşitleme: kayıt klasörü özel bir git deposunun `records` dalı",
                    epilog="Çıkış: 0 tamam · 2 reddedildi · 3 uzak yok (yerelde bekliyor) · 4 çakışma · "
                           "5 başka örnek çalışıyor.")
    sub = parser.add_subparsers(dest="command", required=True, parser_class=Parser)
    init = sub.add_parser("init", parents=[common], help="kayıt klasörünü depo yapar ya da eksiklerini tamamlar")
    init.add_argument("--remote", required=True, help="uzak deponun adresi")
    init.add_argument("--station", help="bilgisayar kodu (yoksa EES_STATION, o da yoksa ?)")
    sync = sub.add_parser("sync", parents=[common], help="kaydet, birleştir, tara, gönder")
    sync.add_argument("--scan", help="göndermeden önce kayıt klasöründe çalışan tarama komutu")
    sync.add_argument("--station", help="bilgisayar kodu (yoksa EES_STATION, o da yoksa ?)")
    watch = sub.add_parser("watch", parents=[common], help="sınırlı döngüde sync")
    watch.add_argument("--interval", type=int, default=20, help="turlar arası saniye (varsayılan 20)")
    watch.add_argument("--max-minutes", type=int, default=600, help="en uzun süre, dakika (varsayılan 600)")
    watch.add_argument("--max-rounds", type=int, default=None, help="en çok tur")
    watch.add_argument("--station", help="bilgisayar kodu (yoksa EES_STATION, o da yoksa ?)")
    sub.add_parser("status", parents=[common], help="dal, uzakla fark, son eşitleme, bekleyen, kilit")
    return parser


def main(argv=None, out=None):
    out = out or sys.stdout
    notes = []
    try:
        args = build_parser().parse_args(argv)
        folder = record_folder(args)
        if args.command == "init":
            cmd_init(folder, args, notes)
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
