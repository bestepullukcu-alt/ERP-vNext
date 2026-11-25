#!/usr/bin/env python3
"""EES wait hook -- a Claude Code Notification hook (matcher `permission_prompt`, see .claude/settings.json).

When a session on an EES lane branch (`lane/mod-<no>-...`) waits on a permission window, one status line is
appended to that lane's record so the coordinating chat can see the lane is waiting. The line is a status line
only: it is never a decision or an approval.

Record folder: first non-empty line of ~/.config/ees/paths; lane record: <folder>/lanes/<mod-no>.md. The hook
never creates a file or folder; it appends only to an existing lane record (a record that is a symbolic link is
skipped), and never twice in a row.

Known limits: Claude Code fires the notification only after the prompt has waited about 6 s; whether it fires for
sub-agent prompts is not documented; the end of a wait is not recorded -- the next lane entry is the sign that work
continued; other tools (e.g. Codex) have no equivalent wired. A Notification hook cannot block: this script never
raises, never prints and always exits 0.
"""
import json
import re
import subprocess
import sys
from datetime import datetime
from pathlib import Path

MARK = "kanca: · bekliyor"
LANE = re.compile(r"^lane/(mod-\d+)", re.I)


def branch_at(cwd):
    try:
        out = subprocess.run(["git", "-C", cwd, "rev-parse", "--abbrev-ref", "HEAD"],
                             capture_output=True, text=True, timeout=5)
        return out.stdout.strip()
    except Exception:
        return ""


def entry_for(payload, home, branch, now):
    """Return (record path, text to append) or None. Pure apart from reading the paths file and the record."""
    if not isinstance(payload, dict) or payload.get("notification_type") != "permission_prompt":
        return None
    m = LANE.match(branch or "")
    if not m:
        return None
    try:
        with open(Path(home) / ".config" / "ees" / "paths", encoding="utf-8") as f:
            folder = next(l.strip() for l in f if l.strip())   # first non-empty line only; later lines are not used
        if folder.startswith("~/"):
            folder = str(Path(home) / folder[2:])
        record = Path(folder) / "lanes" / (m.group(1).lower() + ".md")
        if record.is_symlink() or not record.is_file():   # a linked record could point outside the record folder
            return None
        text = record.read_text(encoding="utf-8")
    except Exception:
        return None
    last = next((l for l in reversed(text.splitlines()) if l.strip()), "")
    if last.startswith(MARK):
        return None
    line = MARK + " · " + now.strftime("%Y-%m-%d %H:%M") + " · izin penceresi\n"
    return record, ("" if not text or text.endswith("\n") else "\n") + line


def main():
    try:
        payload = json.loads(sys.stdin.buffer.read().decode("utf-8", "replace"))
        if not isinstance(payload, dict) or payload.get("notification_type") != "permission_prompt":
            return 0
        cwd = payload.get("cwd")
        if not isinstance(cwd, str) or not cwd:
            return 0
        found = entry_for(payload, Path.home(), branch_at(cwd), datetime.now())
        if found:
            with open(found[0], "a", encoding="utf-8") as f:
                f.write(found[1])
    except Exception:
        pass
    return 0


if __name__ == "__main__":
    sys.exit(main())
