#!/usr/bin/env python3
"""EES wait hook -- a Claude Code Notification hook (matcher `permission_prompt`, see .claude/settings.json).

When a session on an EES lane branch (`lane/mod-<no>-...`) waits on a permission window, one status line is
appended to that lane's record so the coordinating chat can see the lane is waiting. The line is a status line
only: it is never a decision or an approval.

Record folder: first non-empty line of ~/.config/ees/paths; lane record: <folder>/lanes/<mod-no>.md. The hook only
ever appends ONE line to an EXISTING regular file: check and write use one descriptor, opened without O_CREAT and
with O_NOFOLLOW (a symbolic link is also refused before the open), held under an exclusive flock while the last line
is read and the line is written, so two runs at once never write twice in a row. A lock held for about 2 s means
no write. A directory fails the open (EISDIR); a FIFO fails flock (macOS) or lseek (ESPIPE) before a read.
Where fcntl is missing (Windows) there is no lock and no O_NOFOLLOW; the is_symlink() check remains.

Known limits: the notification fires only after about 6 s of waiting; sub-agent prompts are not documented; the
end of a wait is not recorded; other tools (e.g. Codex) have no equivalent. A Notification hook cannot block: this script never raises, never prints and always exits 0.
"""
import json
import os
import re
import subprocess
import sys
import time
from datetime import datetime
from pathlib import Path

try:
    import fcntl
except ImportError:   # Windows
    fcntl = None

MARK = "kanca: · bekliyor"
LANE = re.compile(r"^lane/(mod-\d+)", re.I)
FLAGS = os.O_RDWR | os.O_APPEND | getattr(os, "O_NOFOLLOW", 0) | getattr(os, "O_BINARY", 0)


def branch_at(cwd):
    try:
        out = subprocess.run(["git", "-C", cwd, "rev-parse", "--abbrev-ref", "HEAD"],
                             capture_output=True, text=True, timeout=5)
        return out.stdout.strip()
    except Exception:
        return ""


def record_for(home, branch):
    """The lane record path for `branch`, or None. Reads only the paths file."""
    m = LANE.match(branch or "")
    if not m:
        return None
    try:
        with open(Path(home) / ".config" / "ees" / "paths", encoding="utf-8") as f:
            folder = next(l.strip() for l in f if l.strip())   # first non-empty line only; later lines are not used
    except Exception:
        return None
    if folder.startswith("~/"):
        folder = str(Path(home) / folder[2:])
    return Path(folder) / "lanes" / (m.group(1).lower() + ".md")


def line_to_add(text, now):
    """Pure decision: the text to append to a record holding `text`, or None when the last line is already ours."""
    last = next((l for l in reversed(text.splitlines()) if l.strip()), "")
    if last.startswith(MARK):
        return None
    line = MARK + " · " + now.strftime("%Y-%m-%d %H:%M") + " · izin penceresi\n"
    return ("" if not text or text.endswith("\n") else "\n") + line


def _between_read_and_write():
    """Test seam: does nothing."""


def _lock(fd):
    """Exclusive lock within about 2 s (the hook's timeout is 10 s); released by close."""
    for _ in range(40):
        try:
            fcntl.flock(fd, fcntl.LOCK_EX | fcntl.LOCK_NB)
            return True
        except BlockingIOError:
            time.sleep(0.05)
    return False


def append_once(record, now):
    """Append at most one line to the existing regular file `record`; True when a line was written. Never raises."""
    try:
        if Path(record).is_symlink():
            return False
        fd = os.open(str(record), FLAGS)   # no O_CREAT: a missing record stays missing
    except Exception:
        return False
    try:
        if fcntl and not _lock(fd):
            return False
        os.lseek(fd, 0, os.SEEK_SET)   # fails on a FIFO, before a read that could block
        chunks = iter(lambda: os.read(fd, 65536), b"")
        add = line_to_add(b"".join(chunks).decode("utf-8"), now)
        if add is None:
            return False
        _between_read_and_write()
        os.write(fd, add.encode("utf-8"))   # O_APPEND: at the end, whatever was read
        return True
    except Exception:
        return False
    finally:
        os.close(fd)


def main():
    try:
        payload = json.loads(sys.stdin.buffer.read().decode("utf-8", "replace"))
        if isinstance(payload, dict) and payload.get("notification_type") == "permission_prompt":
            cwd = payload.get("cwd")
            record = record_for(Path.home(), branch_at(cwd)) if isinstance(cwd, str) and cwd else None
            if record:
                append_once(record, datetime.now())
    except Exception:
        pass
    return 0


if __name__ == "__main__":
    sys.exit(main())
