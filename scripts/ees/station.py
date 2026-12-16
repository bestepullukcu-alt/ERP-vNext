#!/usr/bin/env python3
"""EES work station keeper: starts ONE team session when the record assigns a team that has not started to this station.

A work station is a computer nobody sits at. The keeper uses no AI. Each round it syncs the EES record (a separate
tool does that: scripts/ees/record_sync.py), reads the team records (lanes/mod-<nnnn>.md) and, when a team is assigned
to THIS station's code and has not started, starts one session for it with the command the settings give. It writes
nothing into the record (lanes/, ct.md): the team writes its own entries.

    python3 scripts/ees/station.py check        what a round would decide; no sync, nothing started, nothing written
    python3 scripts/ees/station.py run-once     sync, decide, start at most one session  (--retry MOD-nnnn)
    python3 scripts/ees/station.py watch        rounds in a bounded loop; one instance; state_dir/stop ends it
    python3 scripts/ees/station.py status       code, lock, started sessions and whether each wrote to its record

Options of every command: --config <file> (default ~/.config/ees/station.json); --record <folder>, or --paths <file>
(default ~/.config/ees/paths, its first line is the record folder); --load <number> (given instead of measured).

Settings (JSON object): code (the station's code, ^[A-Z]{1,3}-[0-9]{2,4}$), repo (the code repository; sessions start
there), start (argv list; placeholders {mod} {kind} {name} {prompt}; no shell), max_active (1), load_limit (12),
state_dir (~/.local/state/ees-station), sync (argv list; default: record_sync.py next to this file with
`sync --record <record> --station <code>`). A missing or malformed file, an unknown field or no `start`: nothing is
guessed, nothing runs, exit 2.

Entries: a line that a line feed ends; fields are separated by the middle dot; `kule: · atama · <time> · <CODE> ·
<MOD-nnnn> · ...` in that fixed order. A team is started only when ALL of these hold:
  1. its file is lanes/mod-<4 digits>.md and the module of its last assignment is that same MOD-<4 digits>;
  2. the code of its LAST `kule: · atama` entry is exactly this station's code;
  3. the file holds no `takım:` entry at all (one means hand-over: a person asks for that, the keeper does not);
  4. no `kapandı`, `durdurma istendi` or `durduruldu` entry after the last assignment;
  5. after the last assignment exactly ONE `kule: · brif · <time> · kimlik · <MOD-nnnn ...> · ...` entry of this
     module, and exactly ONE of its later fields equals a work-type value (WORK_TYPES; exact, case kept);
  6. state_dir/started.tsv holds no start of the module (a reserved `başlatılıyor` row counts; a `yeniden` or
     `başlatılamadı` row takes back the rows before it);
  7. the first number of `sysctl -n vm.loadavg` is below load_limit (when it cannot be measured: no start);
  8. fewer than max_active sessions the keeper started are still alive.
At most one start per round, the oldest assignment first. From the record only the checked module id and one of the
four work-type words reach the command; no free text of the record ever does. A file whose last line has no line
feed, or a file that begins with a byte-order mark, is not read further: the team is not started and the line says so.
A round goes on when the sync exits 0, 3 or 5 (5: another instance is syncing; the record is read as it is).

state_dir holds started.tsv (module, work type, time, pid; the row is reserved with `başlatılıyor` before the start
and nothing starts when it cannot be written; a `yeniden` row is a --retry), <MOD-nnnn>.log (what the
session prints), sync.log (what the last sync printed), station.lock (pid of the running instance) and, put there by
a person, `stop`: watch ends at the next look, run-once and watch start nothing while it is there.

Exit codes: 0 done (started or not) · 2 settings, usage or file system error (one line, no traceback) · 3 sync
failed (nothing started) · 5 another instance is running. Output is short Turkish; it names no person and prints no full path (the home folder is ~).

Known limits: a pid in started.tsv that the system gave to another process later counts as a live session (the
error stops starts, it never starts twice); a sync that does not end in 600 seconds is stopped by the keeper.
"""
import sys

sys.dont_write_bytecode = True   # before any other import: the keeper leaves no .pyc behind

import argparse      # noqa: E402
import errno         # noqa: E402
import json          # noqa: E402
import math          # noqa: E402
import os            # noqa: E402
import re            # noqa: E402
import stat          # noqa: E402
import subprocess    # noqa: E402
import time          # noqa: E402
import unicodedata   # noqa: E402
from datetime import datetime, timedelta   # noqa: E402
from pathlib import Path   # noqa: E402

try:
    import fcntl     # noqa: E402
except ImportError:  # Windows: no lock, the keeper does not run
    fcntl = None

OK, SETTINGS, SYNC_FAILED, BUSY = 0, 2, 3, 5
CODE = re.compile(r"[A-Z]{1,3}-[0-9]{2,4}")            # ASCII digits only: \d would take other scripts' digits
MODULE = re.compile(r"MOD-[0-9]{4}")
LANE_FILE = re.compile(r"mod-([0-9]{4})\.md")
WHEN = re.compile(r"[0-9]{4}-[0-9]{2}-[0-9]{2} [0-9]{2}:[0-9]{2}")
STAMP = "%Y-%m-%d %H:%M:%S"
STAMP_SHAPE = re.compile(r"[0-9]{4}-[0-9]{2}-[0-9]{2} [0-9]{2}:[0-9]{2}:[0-9]{2}")
PID = re.compile(r"[0-9]{1,10}")
# a field of the identity brief entry, compared exactly (case kept, only the blanks at its ends dropped) -> work type
WORK_TYPES = {"sıfırdan modül": "sıfırdan", "sıfırdan iş": "sıfırdan", "yarım modül": "yarım", "yarım iş": "yarım",
              "ek iş": "ek", "modüle ek": "ek", "küçük düzeltme": "küçük", "küçük iş": "küçük"}
WORK_WORDS = ("sıfırdan", "yarım", "ek", "küçük")
BOM = "﻿"
ENDED = ("kapandı", "durdurma istendi", "durduruldu")
TEAM_PREFIXES = ("takım:", "takim:")                    # `TAKIM:` lowered is `takim:`
PLACEHOLDER = re.compile(r"\{(mod|kind|name|prompt)\}")
KEYS = frozenset({"code", "repo", "start", "max_active", "load_limit", "state_dir", "sync"})
DEFAULT_STATE = "~/.local/state/ees-station"
RETRY = "yeniden"                 # kind column of a --retry row
STARTING = "başlatılıyor"         # pid column of the row reserved BEFORE a start
FAILED = "başlatılamadı"          # pid column after a start that did not run: the module is a candidate again
SILENT_MINUTES = 30
SYNC_OK = (0, 3)
SYNC_SKIPPED = 5                  # the sync tool says another instance is syncing: the round goes on with the record as it is
SYNC_TIMEOUT = 600
MAX_TEXT = 4 * 1024 * 1024
MAX_SETTINGS = 1024 * 1024
SHOWN_NAME = re.compile(r"[^A-Za-z0-9._-]")
O_NOFOLLOW = getattr(os, "O_NOFOLLOW", 0)
O_NONBLOCK = getattr(os, "O_NONBLOCK", 0)


class SettingsError(Exception):
    pass


class UsageError(Exception):
    pass


class Busy(Exception):
    pass


class LaunchError(Exception):
    pass


# ------------------------------------------------------------------------------------------------------------ reading
def read_text(path, limit=MAX_TEXT):
    """(found, text). found is False when nothing is there; text is None when something is there and cannot be read
    (not a regular file, not UTF-8, larger than limit). Opening never waits: a pipe in its place does not hang."""
    try:
        fd = os.open(str(path), os.O_RDONLY | O_NONBLOCK)
    except FileNotFoundError:
        return False, None
    except OSError:
        return True, None
    with os.fdopen(fd, "rb") as handle:
        try:
            if not stat.S_ISREG(os.fstat(handle.fileno()).st_mode):
                return True, None
            data = handle.read(limit + 1)
        except OSError:
            return True, None
    if len(data) > limit:
        return True, None
    try:
        return True, data.decode("utf-8")
    except UnicodeDecodeError:
        return True, None


def expand(value, what):
    """An absolute path from a setting; `~` and `~/` mean the home folder. Nothing else is guessed."""
    if not isinstance(value, str) or not value or value != value.strip() or "\n" in value or "\x00" in value:
        raise SettingsError(f"{what}: yol yazılmamış ya da bozuk")
    if value == "~":
        path = Path.home()
    elif value.startswith("~/"):
        path = Path.home() / value[2:]
    else:
        path = Path(value)
    if not path.is_absolute():
        raise SettingsError(f"{what}: yol mutlak değil")
    return path


def argv_list(value, what):
    if (not isinstance(value, list) or not value or not all(isinstance(part, str) for part in value)
            or not value[0] or any("\x00" in part for part in value)):
        raise SettingsError(f"{what}: boş olmayan bir argv listesi olmalı (kabuk yok)")
    return list(value)


class Settings:
    def __init__(self, data):
        if not isinstance(data, dict):
            raise SettingsError("ayar dosyası bir JSON nesnesi değil")
        unknown = set(data) - KEYS
        if unknown:
            raise SettingsError(f"ayar dosyasında bilinmeyen alan var ({len(unknown)})")
        code = data.get("code")
        if not isinstance(code, str) or not CODE.fullmatch(code):
            raise SettingsError("code: istasyon kodu yok ya da biçimi ^[A-Z]{1,3}-[0-9]{2,4}$ değil")
        self.code = code
        self.repo = expand(data.get("repo"), "repo")
        if not self.repo.is_dir():
            raise SettingsError("repo: klasör yok")
        if "start" not in data:
            raise SettingsError("start yok: başlatma komutu tahmin edilmez, hiçbir şey başlatılmaz")
        self.start = argv_list(data["start"], "start")
        self.max_active = data.get("max_active", 1)
        if isinstance(self.max_active, bool) or not isinstance(self.max_active, int) or not 1 <= self.max_active <= 100:
            raise SettingsError("max_active: 1 ile 100 arasında tam sayı olmalı")
        self.load_limit = data.get("load_limit", 12)
        if (isinstance(self.load_limit, bool) or not isinstance(self.load_limit, (int, float))
                or not math.isfinite(self.load_limit) or self.load_limit <= 0):
            raise SettingsError("load_limit: sıfırdan büyük bir sayı olmalı")
        self.state_dir = expand(data.get("state_dir", DEFAULT_STATE), "state_dir")
        self.sync = argv_list(data["sync"], "sync") if "sync" in data else None


def load_settings(path):
    found, text = read_text(path, MAX_SETTINGS)
    if text is None:
        raise SettingsError("ayar dosyası okunamadı" if found else "ayar dosyası yok")
    try:
        data = json.loads(text)
    except ValueError:
        raise SettingsError("ayar dosyası JSON değil") from None
    return Settings(data)


def record_folder(args):
    """--record, or the first line of the paths file; nothing is guessed."""
    if args.record is not None:
        return expand(args.record, "--record")
    paths = args.paths if args.paths is not None else str(Path.home() / ".config" / "ees" / "paths")
    _, text = read_text(paths, 64 * 1024)
    if text is None:
        raise SettingsError("kayıt klasörü bilinmiyor: --record ya da okunabilen bir paths dosyası gerekli")
    lines = [line.strip() for line in text.split("\n") if line.strip()]
    if not lines:
        raise SettingsError("paths dosyasında 1. satır (kayıt klasörü) yok")
    return expand(lines[0], "paths 1. satır")


def require_record(record):
    try:
        there = record is not None and record.is_dir()
    except OSError:
        there = False
    if not there:
        raise SettingsError("kayıt klasörü yok")
    return record


def shown(name):
    """A file name as it may be printed: only A-Z a-z 0-9 . _ -, anything else as ?, at most 40 characters."""
    return SHOWN_NAME.sub("?", name)[:40]


def shown_path(path):
    """A path as it may be printed: under the home folder with ~, elsewhere only its last name."""
    path = Path(path)
    try:
        rest = path.relative_to(Path.home())
    except ValueError:
        return "…/" + shown(path.name)
    parts = [shown(part) for part in rest.parts]
    return "~/" + "/".join(parts) if parts else "~"


# --------------------------------------------------------------------------------------------------------- the record
def entries(text):
    """(line, fields) of every entry: a line that a line feed ends (one carriage return before it is dropped)."""
    rows = []
    for raw in text.split("\n")[:-1]:
        if raw.endswith("\r"):
            raw = raw[:-1]
        line = unicodedata.normalize("NFC", raw)
        rows.append((line, [field.strip() for field in line.split("·")]))
    return rows


def valid_when(text):
    if not WHEN.fullmatch(text):
        return False
    try:
        datetime.strptime(text, "%Y-%m-%d %H:%M")
    except ValueError:
        return False
    return True


class Lane:
    """What one team record says. state: aday (may start) · ret (not started, reason) · başka (assigned to another
    code) · atamasız (no assignment)."""

    def __init__(self, label, state, reason=None, when=None, kind=None):
        self.label, self.state, self.reason, self.when, self.kind = label, state, reason, when, kind


def judge(module, text, code):
    """Rules 1 to 5 for one team record; module comes from the checked file name."""
    if text is None:
        return Lane(module, "ret", "kayıt dosyası okunamadı")
    if text.startswith(BOM):
        return Lane(module, "ret", "dosya BOM ile başlıyor")
    if text and not text.endswith("\n"):
        return Lane(module, "ret", "kaydın son satırı bitmemiş (satır sonu yok)")
    rows = entries(text)
    assignments = [index for index, (_, fields) in enumerate(rows)
                   if len(fields) >= 2 and fields[0] == "kule:" and fields[1] == "atama"]
    if not assignments:
        return Lane(module, "atamasız")
    last = assignments[-1]
    line, fields = rows[last]
    if len(fields) < 4:
        return Lane(module, "ret", "son atama satırı okunamadı")
    if fields[3] != code:                                                                      # rule 2
        return Lane(module, "başka")
    if len(fields) < 5 or fields[4] != module:                                                 # rule 1
        return Lane(module, "ret", "dosya adındaki modül ile atamadaki modül uyuşmuyor")
    if not valid_when(fields[2]):
        return Lane(module, "ret", "son atamanın zamanı okunamadı")
    if any(row.lstrip().lower().startswith(TEAM_PREFIXES) for row, _ in rows):                 # rule 3
        return Lane(module, "ret", "kayıtta takım girdisi var (devir: kişi ister)")
    for _, later in rows[last + 1:]:                                                           # rule 4
        if len(later) >= 2 and later[1].lower() in ENDED:
            return Lane(module, "ret", f"son atamadan sonra '{later[1].lower()}' girdisi var")
    kind, why = work_type(module, rows[last + 1:])                                             # rule 5
    if kind is None:
        return Lane(module, "ret", f"iş türü okunamadı: {why}")
    return Lane(module, "aday", when=fields[2], kind=kind)


def work_type(module, later_rows):
    """(word, None) or (None, reason). The ONE `kule: · brif · <time> · kimlik · <module ...> · ...` entry after the
    last assignment is read: its fourth field is exactly `kimlik`, its fifth starts with the module id followed by a
    space or the end of the field; exactly one of its later fields equals one of the WORK_TYPES values. No other
    text of the record is looked at for a work type."""
    own = re.compile(re.escape(module) + r"(?: |$)")
    identities = [fields for _, fields in later_rows
                  if len(fields) >= 5 and fields[0] == "kule:" and fields[1] == "brif" and fields[3] == "kimlik"
                  and own.match(fields[4])]
    if not identities:
        return None, "kimlik girdisi yok"
    if len(identities) > 1:
        return None, "birden çok kimlik girdisi"
    found = [WORK_TYPES[field] for field in identities[0][5:] if field in WORK_TYPES]
    if not found:
        return None, "kimlik girdisinde iş türü yok"
    if len(found) > 1:
        return None, "kimlik girdisinde birden çok iş türü"
    return found[0], None


def read_lanes(record, code):
    folder = record / "lanes"
    try:
        names = sorted(os.listdir(str(folder)))
    except FileNotFoundError:
        return []
    except OSError:
        raise SettingsError("kayıt klasöründe lanes/ okunamadı") from None
    lanes = []
    for name in names:
        lowered = name.lower()
        if not (lowered.startswith("mod-") and lowered.endswith(".md")):   # plan.md and the like are no team
            continue
        match = LANE_FILE.fullmatch(name)
        if not match:
            lanes.append(Lane(f"dosya {shown(name)}", "ret", "dosya adı lanes/mod-<4 hane>.md biçiminde değil"))
            continue
        _, text = read_text(folder / name)
        lanes.append(judge(f"MOD-{match.group(1)}", text, code))
    return lanes


def team_wrote(record, module):
    """True when the team record of module holds a `takım:` entry; None when it cannot be read."""
    if record is None:
        return None
    _, text = read_text(record / "lanes" / f"mod-{module[4:]}.md")
    if text is None:
        return None
    return any(line.lstrip().lower().startswith(TEAM_PREFIXES) for line in text.split("\n"))


# ------------------------------------------------------------------------------------------------- the keeper's state
def read_started(state_dir):
    """Rows of started.tsv whose first field is a module id: (module, kind, time, pid)."""
    found, text = read_text(state_dir / "started.tsv")
    if not found:
        return []
    if text is None:
        raise SettingsError("durum dosyası (started.tsv) okunamadı: hiçbir şey başlatılmaz")
    rows = []
    for line in text.split("\n"):
        parts = line.rstrip("\r").split("\t")
        if MODULE.fullmatch(parts[0]):
            parts += [""] * (4 - len(parts))
            rows.append(tuple(parts[:4]))
    return rows


def started_modules(rows):
    """module -> (kind, time) of its start (rule 6). A row reserved before the start (`başlatılıyor`) counts as a
    start; a `yeniden` row (--retry) and a `başlatılamadı` row (the command did not run) take back the rows before."""
    started = {}
    for module, kind, when, pid in rows:
        if kind == RETRY or pid == FAILED:
            started.pop(module, None)
        else:
            started[module] = (kind, when)
    return started


def alive(pid_text):
    """True when the process lives. Only a signal 0 is sent (it asks, it does not stop anything); a child of this
    process that ended is reaped first, so it is not counted as alive."""
    if not PID.fullmatch(pid_text or ""):
        return False
    pid = int(pid_text)
    if pid <= 0:                 # 0 or less would name a process group
        return False
    try:
        os.waitpid(pid, os.WNOHANG)
    except (ChildProcessError, OSError):
        pass
    try:
        os.kill(pid, 0)
    except ProcessLookupError:
        return False
    except PermissionError:
        return True
    except OSError:
        return False
    return True


def live_sessions(rows):
    return sorted({pid for _, kind, _, pid in rows if kind != RETRY and alive(pid)})


def append_row(state_dir, fields):
    line = "\t".join(fields) + "\n"
    fd = os.open(str(state_dir / "started.tsv"), os.O_WRONLY | os.O_CREAT | os.O_APPEND | O_NOFOLLOW, 0o600)
    with os.fdopen(fd, "w", encoding="utf-8") as handle:
        handle.write(line)
        handle.flush()
        os.fsync(handle.fileno())


def ensure_state_dir(state_dir):
    try:
        state_dir.mkdir(parents=True, exist_ok=True, mode=0o700)
    except OSError:
        raise SettingsError("durum klasörü kurulamadı") from None
    if not state_dir.is_dir():
        raise SettingsError("durum klasörü bir klasör değil")


def stop_file(settings):
    return settings.state_dir / "stop"


class Lock:
    """One instance: an exclusive lock on state_dir/station.lock that holds the pid. The system releases the lock when
    its process ends, so the lock of a dead pid is taken."""

    def __init__(self, state_dir):
        self.path = state_dir / "station.lock"
        self.fd = None

    def __enter__(self):
        if fcntl is None:
            raise SettingsError("bu sistemde kilit yok: bekçi çalışmaz")
        try:
            fd = os.open(str(self.path), os.O_RDWR | os.O_CREAT | O_NOFOLLOW, 0o600)
        except OSError:
            raise SettingsError("kilit dosyası açılamadı") from None
        try:
            fcntl.flock(fd, fcntl.LOCK_EX | fcntl.LOCK_NB)
        except OSError as error:
            holder = ""
            try:
                holder = os.read(fd, 32).decode("ascii", "replace").strip()
            except OSError:
                pass
            os.close(fd)
            if error.errno in (errno.EAGAIN, errno.EWOULDBLOCK, errno.EACCES):
                raise Busy(holder if PID.fullmatch(holder) else "") from None
            raise SettingsError("kilit alınamadı") from None
        os.ftruncate(fd, 0)
        os.write(fd, f"{os.getpid()}\n".encode("ascii"))
        self.fd = fd
        return self

    def __exit__(self, *_):
        if self.fd is not None:
            try:
                os.ftruncate(self.fd, 0)      # a clean end leaves no pid behind
            except OSError:
                pass
            os.close(self.fd)
            self.fd = None
        return False


# ----------------------------------------------------------------------------------------------------- load and count
def measure_load():
    """First number of `sysctl -n vm.loadavg`; None when it cannot be measured."""
    try:
        done = subprocess.run(["sysctl", "-n", "vm.loadavg"], stdin=subprocess.DEVNULL, stdout=subprocess.PIPE,
                              stderr=subprocess.DEVNULL, timeout=10, check=False)
    except (OSError, subprocess.SubprocessError):
        return None
    if done.returncode != 0:
        return None
    match = re.search(r"[0-9]+(?:\.[0-9]+)?", done.stdout.decode("ascii", "replace"))
    return float(match.group(0)) if match else None


class Decision:
    def __init__(self):
        self.lines = []        # (label, None for "başlatılır" | reason, kind)
        self.chosen = None
        self.other = 0
        self.unassigned = 0

    def text(self):
        out = []
        for label, reason, kind in self.lines:
            out.append(f"{label} · başlatılır · iş türü {kind}" if reason is None else f"{label} · başlatılmaz: {reason}")
        out.append(f"başka koda atanmış: {self.other}")
        if self.unassigned:
            out.append(f"ataması olmayan: {self.unassigned}")
        if not self.lines and not self.other and not self.unassigned:
            out.append("takım kaydı yok")
        return out


def decide(lanes, started, load, load_limit, live, max_active, halt=None):
    """Rules 6 to 8 on top of what judge() said; at most one start, the oldest assignment first."""
    decision = Decision()
    candidates = []
    for lane in lanes:
        if lane.state == "başka":
            decision.other += 1
        elif lane.state == "atamasız":
            decision.unassigned += 1
        elif lane.state == "ret":
            decision.lines.append((lane.label, lane.reason, None))
        elif lane.label in started:                                                            # rule 6
            decision.lines.append((lane.label, f"daha önce başlatıldı ({started[lane.label][1] or '?'});"
                                               f" yeniden denemek için run-once --retry {lane.label}", None))
        else:
            candidates.append(lane)
    candidates.sort(key=lambda lane: (lane.when, lane.label))
    if halt is None:
        if load is None:                                                                       # rule 7
            halt = "yük ölçülemedi"
        elif load >= load_limit:
            halt = f"yük {load:.2f}, eşik {load_limit:g}"
        elif len(live) >= max_active:                                                          # rule 8
            halt = f"etkin oturum sınırı dolu ({len(live)}/{max_active})"
    for index, lane in enumerate(candidates):
        if halt is not None:
            decision.lines.append((lane.label, halt, None))
        elif index == 0:
            decision.chosen = lane
            decision.lines.append((lane.label, None, lane.kind))
        else:
            decision.lines.append((lane.label, f"bu turda en eski atama önce ({candidates[0].label})", None))
    decision.lines.sort(key=lambda line: line[0])
    return decision


# ---------------------------------------------------------------------------------------------------- sync and start
def prompt_for(module, kind):
    return ("`.claude/skills/ees-at/SKILL.md` dosyasını baştan sona oku ve şu komut satırı için uygula: "
            "`/ees-at " + module + " " + kind + "`. \"Açılış\" adımlarından başla.")


def command_for(start, module, kind):
    """The start argv with its placeholders filled; only a checked module id and a work-type word go in."""
    if not MODULE.fullmatch(module) or kind not in WORK_WORDS:
        raise LaunchError("modül ya da iş türü doğrulanmadı")
    values = {"mod": module, "kind": kind, "name": f"DTN-EES-AT-{module}", "prompt": prompt_for(module, kind)}
    return [PLACEHOLDER.sub(lambda match: values[match.group(1)], part) for part in start]


def launch(settings, module, kind):
    """The row is reserved BEFORE the start: when started.tsv cannot be written nothing starts (a start that could
    not be recorded would be started again next round). A start that did not run adds a `başlatılamadı` row: the
    module is a candidate again once the command is fixed. Earlier rows are never removed."""
    argv = command_for(settings.start, module, kind)
    stamp = datetime.now().strftime(STAMP)
    try:
        append_row(settings.state_dir, (module, kind, stamp, STARTING))
    except OSError:
        raise SettingsError("durum dosyası (started.tsv) yazılamadı: hiçbir şey başlatılmadı") from None

    def failed(reason):
        try:
            append_row(settings.state_dir, (module, kind, stamp, FAILED))
        except OSError:      # the reserved row stays: the module is not started again (the safe side)
            reason += "; başlatılamadı satırı yazılamadı, modül yeniden denenmez (--retry)"
        return LaunchError(reason)

    try:
        log = os.open(str(settings.state_dir / f"{module}.log"),
                      os.O_WRONLY | os.O_CREAT | os.O_APPEND | O_NOFOLLOW, 0o600)
    except OSError:
        raise failed("oturum günlüğü açılamadı") from None
    try:
        process = subprocess.Popen(argv, cwd=str(settings.repo), shell=False, start_new_session=True,
                                   stdin=subprocess.DEVNULL, stdout=log, stderr=log, close_fds=True)
    except OSError as error:
        raise failed(f"başlatma komutu çalışmadı ({type(error).__name__})") from None
    finally:
        os.close(log)
    try:
        append_row(settings.state_dir, (module, kind, stamp, str(process.pid)))
    except OSError:
        raise SettingsError(f"{module} başlatıldı (pid {process.pid}) ama pid durum dosyasına yazılamadı: kişi baksın") from None
    return process.pid


def sync_command(settings, record):
    if settings.sync is not None:
        return list(settings.sync)
    tool = Path(__file__).resolve().parent / "record_sync.py"
    return [sys.executable, str(tool), "sync", "--record", str(record), "--station", settings.code]


def run_sync(settings, record):
    """(exit code, None) or (None, reason). What the sync prints goes to state_dir/sync.log, not to the output."""
    try:
        log = os.open(str(settings.state_dir / "sync.log"), os.O_WRONLY | os.O_CREAT | os.O_TRUNC | O_NOFOLLOW, 0o600)
    except OSError:
        return None, "eşitleme günlüğü açılamadı"
    try:
        done = subprocess.run(sync_command(settings, record), stdin=subprocess.DEVNULL, stdout=log, stderr=log,
                              shell=False, timeout=SYNC_TIMEOUT, check=False)
    except subprocess.TimeoutExpired:
        return None, "eşitleme zaman aşımına uğradı"
    except OSError:
        return None, "eşitleme komutu çalıştırılamadı"
    finally:
        os.close(log)
    return done.returncode, None


class Round:
    def __init__(self, code=OK, lines=(), notes=(), started=None):
        self.code, self.lines, self.notes, self.started = code, list(lines), list(notes), started


def one_round(settings, record, load, may_start=True):
    """Sync, decide, start at most one session. The caller holds the lock and has made state_dir."""
    if stop_file(settings).exists():
        return Round(notes=["durdurma dosyası var: bu turda eşitleme ve başlatma yok"])
    code, why = run_sync(settings, record)
    notes = []
    if code == SYNC_SKIPPED:
        notes.append("eşitleme atlandı (başka örnek eşitliyor): karar kayıttaki hâliyle sürer")
    elif code not in SYNC_OK:
        reason = why if code is None else f"çıkış {code}"
        return Round(SYNC_FAILED, notes=[f"eşitleme başarısız ({reason}): bu turda başlatılmadı"])
    require_record(record)
    lanes = read_lanes(record, settings.code)
    rows = read_started(settings.state_dir)
    measured = load if load is not None else measure_load()
    decision = decide(lanes, started_modules(rows), measured, settings.load_limit, live_sessions(rows),
                      settings.max_active, None if may_start else "bu izlemenin başlatma sınırı doldu")
    if decision.chosen is None:
        return Round(lines=decision.text(), notes=notes)
    module, kind = decision.chosen.label, decision.chosen.kind
    pid = launch(settings, module, kind)
    return Round(lines=decision.text(), notes=notes + [f"başlatıldı · {module} · iş türü {kind} · pid {pid}"],
                 started=module)


# ----------------------------------------------------------------------------------------------------------- commands
def say(out, text):
    print(text, file=out, flush=True)


def cmd_check(settings, record, load, out):
    require_record(record)
    rows = read_started(settings.state_dir)
    measured = load if load is not None else measure_load()
    halt = "durdurma dosyası var" if stop_file(settings).exists() else None
    decision = decide(read_lanes(record, settings.code), started_modules(rows), measured, settings.load_limit,
                      live_sessions(rows), settings.max_active, halt)
    say(out, f"istasyon · {settings.code} · kontrol: eşitleme yok, başlatma yok")
    for line in decision.text():
        say(out, line)
    return OK


def cmd_run_once(settings, record, load, retry, out):
    ensure_state_dir(settings.state_dir)
    with Lock(settings.state_dir):
        if retry is not None:
            rows = read_started(settings.state_dir)
            running = [pid for module, kind, _, pid in rows if module == retry and kind != RETRY and alive(pid)]
            if running:
                raise UsageError(f"{retry} için önceki oturum hâlâ çalışıyor (pid {running[-1]}): yeniden deneme yazılmadı")
            append_row(settings.state_dir, (retry, RETRY, datetime.now().strftime(STAMP), "-"))
            say(out, f"yeniden deneme yazıldı · {retry}")
        result = one_round(settings, record, load)
        for line in result.lines + result.notes:
            say(out, line)
        return result.code


def pause(until, stop):
    """Sleep until the monotonic time until, looking for the stop file twice a second; bounded by until."""
    while True:
        left = until - time.monotonic()
        if left <= 0 or stop.exists():
            return
        time.sleep(min(0.5, left))


def cmd_watch(settings, record, load, args, out):
    if not 1 <= args.interval <= 3600:
        raise UsageError("--interval 1 ile 3600 saniye arasında olmalı")
    if not 1 <= args.max_minutes <= 10080:
        raise UsageError("--max-minutes 1 ile 10080 arasında olmalı")
    if args.max_rounds is not None and args.max_rounds < 1:
        raise UsageError("--max-rounds en az 1 olmalı")
    if args.max_starts < 0:
        raise UsageError("--max-starts eksi olamaz")
    ensure_state_dir(settings.state_dir)
    stop = stop_file(settings)
    with Lock(settings.state_dir):
        deadline = time.monotonic() + args.max_minutes * 60
        rounds = starts = 0
        previous = None
        why = "süre sınırı"
        limit = f" · en çok {args.max_rounds} tur" if args.max_rounds is not None else ""
        say(out, f"izleme başladı · {settings.code} · aralık {args.interval} sn · en çok {args.max_minutes} dk{limit}"
                 f" · en çok {args.max_starts} başlatma")
        while True:
            if stop.exists():
                why = "durdurma dosyası görüldü"
                break
            if args.max_rounds is not None and rounds >= args.max_rounds:
                why = "tur sınırı"
                break
            if time.monotonic() >= deadline:
                why = "süre sınırı"
                break
            rounds += 1
            result = one_round(settings, record, load, may_start=starts < args.max_starts)
            stamp = datetime.now().strftime("%H:%M")
            if result.lines and result.lines != previous:       # a decision is printed when it changed
                for line in result.lines:
                    say(out, f"[{stamp}] {line}")
                previous = result.lines
            for note in result.notes:
                say(out, f"[{stamp}] {note}")
            if result.started is not None:
                starts += 1
            if args.max_rounds is not None and rounds >= args.max_rounds:
                why = "tur sınırı"
                break
            pause(min(deadline, time.monotonic() + args.interval), stop)
        say(out, f"izleme bitti · {rounds} tur · {starts} başlatma · {why}")
        return OK


def cmd_status(settings, record, out):
    say(out, f"kod · {settings.code}")
    _, held = read_text(settings.state_dir / "station.lock", 64)
    holder = (held or "").strip()
    if not PID.fullmatch(holder):
        say(out, "kilit · yok")
    elif alive(holder):
        say(out, f"kilit · var (pid {holder} çalışıyor)")
    else:
        say(out, f"kilit · boşta (pid {holder} çalışmıyor)")
    say(out, "durdurma dosyası · " + ("var: başlatma yapılmaz" if stop_file(settings).exists() else "yok"))
    say(out, f"durum klasörü · {shown_path(settings.state_dir)}")
    try:
        record = require_record(record)
    except SettingsError:
        record = None
        say(out, "kayıt · okunamadı: takım girdileri ölçülmedi")
    latest = {}                       # one line per module: its last row tells where it stands
    for row in read_started(settings.state_dir):
        latest.pop(row[0], None)
        latest[row[0]] = row
    now = datetime.now()
    any_start = False
    for module, kind, when, pid in latest.values():
        when_shown = when if STAMP_SHAPE.fullmatch(when) else "?"
        if kind == RETRY:
            say(out, f"yeniden deneme · {module} · {when_shown}")
            continue
        if pid == FAILED:
            say(out, f"başlatılamadı · {module} · {when_shown} · yeniden aday")
            continue
        any_start = True
        wrote = team_wrote(record, module)
        process = "pid yazılmadı (başlatma yarım kaldı)" if pid == STARTING else ("yaşıyor" if alive(pid) else "bitti")
        line = (f"başlatılan · {module} · {kind if kind in WORK_WORDS else '?'} · {when_shown}"
                f" · süreç: {process}"
                f" · takım girdisi: {'var' if wrote else ('okunamadı' if wrote is None else 'yok')}")
        try:
            silent = now - datetime.strptime(when, STAMP) >= timedelta(minutes=SILENT_MINUTES)
        except ValueError:
            silent = True
        if wrote is False and silent:
            line += " · başlatıldı ama kayda yazmadı: kişi baksın"
        say(out, line)
    if not any_start:
        say(out, "başlatılan · yok")
    return OK


# --------------------------------------------------------------------------------------------------------------- main
class Parser(argparse.ArgumentParser):
    """A usage error names no argument: what could not be read is not repeated."""

    def error(self, message):
        raise UsageError("komut ya da argüman okunamadı; `station.py --help` komutları gösterir")


def load_value(text):
    try:
        value = float(text)
    except ValueError:
        raise argparse.ArgumentTypeError("sayı değil") from None
    if not math.isfinite(value) or value < 0:
        raise argparse.ArgumentTypeError("sayı değil")
    return value


def parser():
    common = argparse.ArgumentParser(add_help=False)
    common.add_argument("--config", default=None, help="ayar dosyası (varsayılan ~/.config/ees/station.json)")
    common.add_argument("--record", default=None, help="kayıt klasörü (verilmezse paths dosyasının 1. satırı)")
    common.add_argument("--paths", default=None, help="paths dosyası (varsayılan ~/.config/ees/paths)")
    common.add_argument("--load", type=load_value, default=None, help="yük ölçülmez, bu sayı kullanılır")
    main_parser = Parser(description="EES iş istasyonu bekçisi: yapay zekâ kullanmaz; atanmış takım için tek oturum başlatır",
                         epilog="Çıkış: 0 tamam · 2 ayar ya da kullanım hatası · 3 eşitleme başarısız · 5 başka örnek çalışıyor.")
    sub = main_parser.add_subparsers(dest="command", required=True)
    sub.add_parser("check", parents=[common], help="eşitlemeden, başlatmadan her takım için karar")
    once = sub.add_parser("run-once", parents=[common], help="eşitle, karar ver, en çok bir oturum başlat")
    once.add_argument("--retry", default=None, help="MOD-nnnn: daha önce başlatılmış modülü yeniden dene")
    watch = sub.add_parser("watch", parents=[common], help="sınırlı döngü; tek örnek; state_dir/stop ile biter")
    watch.add_argument("--interval", type=int, default=30)
    watch.add_argument("--max-minutes", type=int, default=720)
    watch.add_argument("--max-rounds", type=int, default=None)
    watch.add_argument("--max-starts", type=int, default=2)
    sub.add_parser("status", parents=[common], help="kod, kilit, başlatılanlar")
    return main_parser


def main(argv=None, out=None):
    out = out or sys.stdout
    try:
        args = parser().parse_args(argv)
        if args.command == "run-once" and args.retry is not None and not MODULE.fullmatch(args.retry):
            raise UsageError("--retry MOD-<4 hane> biçiminde olmalı")
        config = args.config if args.config is not None else str(Path.home() / ".config" / "ees" / "station.json")
        settings = load_settings(config)
        if args.command == "status":
            try:
                record = record_folder(args)
            except SettingsError:
                record = None
            return cmd_status(settings, record, out)
        record = record_folder(args)
        if args.command == "check":
            return cmd_check(settings, record, args.load, out)
        if args.command == "run-once":
            return cmd_run_once(settings, record, args.load, args.retry, out)
        return cmd_watch(settings, record, args.load, args, out)
    except SettingsError as error:
        say(out, f"AYAR · {error}")
        return SETTINGS
    except UsageError as error:
        say(out, f"KULLANIM · {error}")
        return SETTINGS
    except LaunchError as error:
        say(out, f"BAŞLATMA · {error}")
        return SETTINGS
    except Busy as error:
        holder = f" (pid {error.args[0]})" if error.args and error.args[0] else ""
        say(out, f"MEŞGUL · başka bir bekçi örneği çalışıyor{holder}: bu örnek çıkıyor")
        return BUSY
    except OSError as error:          # one Turkish line, no traceback, no full path
        where = f" · {shown_path(str(error.filename))}" if getattr(error, "filename", None) else ""
        say(out, f"DOSYA · dosya sistemi hatası ({type(error).__name__}){where}: iş yarıda kaldı, başlatma yok")
        return SETTINGS
    except Exception as error:        # noqa: BLE001 - no command ever prints a traceback
        say(out, f"HATA · beklenmeyen hata ({type(error).__name__}): iş yarıda kaldı")
        return SETTINGS


if __name__ == "__main__":
    for stream in (sys.stdout, sys.stderr):
        if hasattr(stream, "reconfigure"):
            stream.reconfigure(encoding="utf-8", errors="replace")
    sys.exit(main())
