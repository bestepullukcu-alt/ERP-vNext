#!/usr/bin/env python3
"""EES inbox -- a READ-ONLY look at delivered documents (rules: .ees/standards/inbox.md).

Documents another unit delivers never enter the repository. They live under the exchange root, the THIRD non-empty
line of ~/.config/ees/paths (line 1 is the record folder): <root>/in/ is the inbox, where a person (later a synced
folder) puts packages; <root>/own/ holds what EES itself wrote. This tool only reads and prints. It never creates,
changes, moves, renames or deletes anything, anywhere.

    python3 scripts/ees/inbox.py list                      what is in the inbox; new or already handled
    python3 scripts/ees/inbox.py check <package>           fingerprints first, then the class line of each file
    python3 scripts/ees/inbox.py scan <package>            secret shapes in the files that passed `check`
                                                           (<package> may also be own/<folder>: what EES wrote)
    python3 scripts/ees/inbox.py verify <path> <sha256>    <path> is relative to the exchange root (in/... or own/...)
    python3 scripts/ees/inbox.py find <sha256>             where the file with this SHA-256 is (in/ and own/)

--paths <file> replaces ~/.config/ees/paths (tests); nothing is guessed when a line is missing.

A package is a direct child of in/: a folder (sub-folders allowed) or one regular file. Names that start with a dot
(.DS_Store) are ignored everywhere. A symbolic link is reported and never followed. A .zip is reported, not opened.

Order of `check`, per file:
  1. Fingerprint. A manifest is a file named MANIFEST_SHA256.txt or MANIFEST.sha256, at any depth; its lines are
     `<64 hex><two spaces or space-asterisk><name relative to the manifest's own folder>`. Every manifest that lists
     a file must match it. Results: tuttu / uymuyor / listede yok (a manifest exists, the file is in none) / eksik
     (listed, not there) / manifest yok (the package has no manifest: the values are printed for the person to
     confirm) / liste dosyası (a manifest no other manifest lists).
  2. Class. ONLY the first line is read, and only when step 1 said tuttu or manifest yok. A label `Sınıf: <value>` or
     `Classification: <value>` anywhere in that line decides: Internal / Public, uygun değil (any other value),
     etiketsiz (no label), okunamıyor (not UTF-8 text). A file that failed step 1 is never opened for reading: okunmadı.
`scan` reads the body of the files that passed both steps with the detectors of scripts/scan_added_lines.py (nothing
is staged or committed) and counts a stricter class label in the body. Values and matched text are never printed.

The package fingerprint is the SHA-256 over the sorted lines `<sha256>  <relative name>` of its regular non-dot
files; `list` shows its first 12 hex and marks a package GÖRÜLDÜ when a `plan: · gelen · ...` entry of
<records>/lanes/plan.md carries that value.

Exit codes: 0 clean; 1 something did not pass (the lines say what); 2 usage or configuration error.

Known limits: a folder swapped for a link between two system calls is not detected (the final component of every file
is opened without following links); a file over 64 MiB or a package over 500 files is refused, not read; .docx, .xlsx
and .pdf have no readable first line and come out okunamıyor.
"""
import argparse
import codecs
import hashlib
import os
import re
import stat
import sys
import unicodedata
from pathlib import Path

MANIFEST_NAMES = ("MANIFEST_SHA256.txt", "MANIFEST.sha256")
MAX_FILES = 500
MAX_BYTES = 64 * 1024 * 1024
MAX_MANIFEST_BYTES = 1024 * 1024
FIRST_LINE_BYTES = 4096
READ_CHUNK = 1024 * 1024
STORES = ("in", "own")   # folders under the exchange root that `find` looks in

HEX64 = re.compile(r"^[0-9a-f]{64}$")
MANIFEST_LINE = re.compile(r"^([0-9a-fA-F]{64})(?:  | \*)(.+)$")
CLASS_LABEL = re.compile(r"(?i)(?<!\w)(?:s[ıi]n[ıi]f|classification)\s*:\s*([^\W\d_]+)")
ALLOWED_CLASSES = {"internal": "Internal", "public": "Public"}
STRICTER = {"confidential", "restricted", "secret", "gizli", "kısıtlı", "kisitli"}
CONTROL = re.compile(r"[\x00-\x1f\x7f  ]")
O_NOFOLLOW = getattr(os, "O_NOFOLLOW", 0)
O_BINARY = getattr(os, "O_BINARY", 0)

PASS_LIST = ("tuttu", "manifest yok")


class ConfigError(Exception):
    pass


class Refused(Exception):
    pass


def clean(text):
    """A name is data: control characters never reach the terminal."""
    return CONTROL.sub("?", str(text))


def nfc(text):
    return unicodedata.normalize("NFC", text)


# ------------------------------------------------------------------------------------------------------- configuration
def read_config(paths_file):
    """(record folder, exchange root) from the paths file; raises ConfigError, never guesses."""
    try:
        raw = Path(paths_file).read_text(encoding="utf-8")
    except (OSError, UnicodeDecodeError):
        raise ConfigError("ayar dosyası okunamadı; önce kule açılmalı (/ees-ct)")
    lines = [line.strip() for line in raw.splitlines() if line.strip()]
    if len(lines) < 3:
        raise ConfigError("ayar dosyasında üçüncü satır (değişim kökü) yok; kule kurar (/ees-ct)")

    def expand(value):
        if value.startswith("~/"):
            value = str(Path.home() / value[2:])
        path = Path(value)
        if not path.is_absolute():
            raise ConfigError("ayar dosyasındaki yol mutlak değil")
        return path

    return expand(lines[0]), expand(lines[2])


def inbox_of(root):
    inbox = Path(root) / "in"
    if os.path.islink(inbox) or not inbox.is_dir():
        raise ConfigError("gelen klasörü yok: değişim kökünde `in/` bir klasör olmalı; kule kurar (/ees-ct)")
    return inbox


# --------------------------------------------------------------------------------------------------------------- files
def open_nofollow(path):
    return os.open(path, os.O_RDONLY | O_NOFOLLOW | O_BINARY)


def sha256_of(path):
    """Hex SHA-256 of a regular file, read without following a link; None when it cannot be read."""
    try:
        fd = open_nofollow(path)
    except OSError:
        return None
    digest = hashlib.sha256()
    try:
        with os.fdopen(fd, "rb") as handle:
            if not stat.S_ISREG(os.fstat(handle.fileno()).st_mode):
                return None
            while True:
                chunk = handle.read(READ_CHUNK)
                if not chunk:
                    break
                digest.update(chunk)
    except OSError:
        return None
    return digest.hexdigest()


def first_line_of(path):
    """The first line as text, or None when it is not UTF-8 text. Reads at most FIRST_LINE_BYTES bytes."""
    try:
        fd = open_nofollow(path)
        with os.fdopen(fd, "rb") as handle:
            chunk = handle.read(FIRST_LINE_BYTES)
    except OSError:
        return None
    cut = b"\n" not in chunk and len(chunk) == FIRST_LINE_BYTES
    line = chunk.split(b"\n", 1)[0].rstrip(b"\r")
    if line.startswith(codecs.BOM_UTF8):
        line = line[len(codecs.BOM_UTF8):]
    if b"\x00" in line:
        return None
    try:
        return codecs.getincrementaldecoder("utf-8")().decode(line, final=not cut)
    except UnicodeDecodeError:
        return None


def class_of_line(line):
    """Internal / Public / uygun değil / etiketsiz / okunamıyor from the first line (None = not text)."""
    if line is None:
        return "okunamıyor"
    values = [m.group(1).casefold() for m in CLASS_LABEL.finditer(line)]
    if not values:
        return "etiketsiz"
    if any(v not in ALLOWED_CLASSES for v in values):
        return "uygun değil"
    return "Internal" if "internal" in values else "Public"


def walk(folder):
    """(regular non-dot files, links and special files, too_many) below folder, as sorted relative posix names."""
    files, others = [], []
    stack = [""]
    while stack:
        rel_dir = stack.pop()
        try:
            entries = sorted(os.scandir(os.path.join(folder, rel_dir) if rel_dir else folder), key=lambda e: e.name)
        except OSError:
            others.append((rel_dir or ".", "okunamayan klasör"))
            continue
        for entry in entries:
            if entry.name.startswith("."):
                continue
            rel = f"{rel_dir}/{entry.name}" if rel_dir else entry.name
            if entry.is_symlink():
                others.append((rel, "bağlantı: izlenmedi"))
            elif entry.is_dir(follow_symlinks=False):
                stack.append(rel)
            elif entry.is_file(follow_symlinks=False):
                files.append(rel)
                if len(files) > MAX_FILES:
                    return sorted(files), sorted(others), True
            else:
                others.append((rel, "özel dosya: okunmadı"))
    return sorted(files), sorted(others), False


class Package:
    """What one child of in/ is. kind: paket / zip / bağlantı / tür dışı."""

    def __init__(self, inbox, name):
        self.name = name
        self.path = os.path.join(inbox, name)
        self.base = self.path      # folder the relative names start from
        self.files, self.others, self.too_many = [], [], False
        self.sizes, self.hashes, self.oversize = {}, {}, []
        mode = os.lstat(self.path).st_mode
        if stat.S_ISLNK(mode):
            self.kind = "bağlantı"
        elif stat.S_ISDIR(mode):
            self.kind = "paket"
            self.files, self.others, self.too_many = walk(self.path)
        elif stat.S_ISREG(mode):
            if name.lower().endswith(".zip"):
                self.kind = "zip"
            else:
                self.kind = "paket"
                self.base = str(inbox)
                self.files = [name]
        else:
            self.kind = "tür dışı"

    def measure(self):
        """Sizes and SHA-256 of every file (a file over the cap is not read)."""
        for rel in self.files:
            full = os.path.join(self.base, rel)
            try:
                size = os.lstat(full).st_size
            except OSError:
                size = -1
            self.sizes[rel] = size
            if size > MAX_BYTES:
                self.oversize.append(rel)
                continue
            digest = sha256_of(full)
            if digest is None:
                self.others.append((rel, "okunamadı"))
            else:
                self.hashes[rel] = digest

    @property
    def limit(self):
        if self.too_many:
            return f"{MAX_FILES} dosyadan çok"
        if self.oversize:
            return f"{len(self.oversize)} dosya {MAX_BYTES // (1024 * 1024)} MiB sınırını aşıyor"
        return ""

    def fingerprint(self):
        """Hex SHA-256 over the sorted `<sha256>  <name>` lines; None when a file could not be measured."""
        if self.limit or len(self.hashes) != len(self.files):
            return None
        text = "".join(f"{self.hashes[rel]}  {nfc(rel)}\n" for rel in sorted(self.files))
        return hashlib.sha256(text.encode("utf-8")).hexdigest()


def packages(inbox):
    names = sorted(e.name for e in os.scandir(inbox) if not e.name.startswith("."))
    return [Package(str(inbox), name) for name in names]


def seen_fingerprints(records):
    """First-12 values of the `plan: · gelen · ...` entries; a missing record means nothing was handled yet."""
    if not Path(records).is_dir():
        raise ConfigError("kayıt klasörü yok; önce kule açılmalı (/ees-ct)")
    try:
        text = (Path(records) / "lanes" / "plan.md").read_text(encoding="utf-8")
    except (OSError, UnicodeDecodeError):
        return set()
    seen = set()
    for line in text.splitlines():
        fields = [field.strip() for field in line.split("·")]
        if (len(fields) >= 5 and fields[0] == "plan:" and fields[1] == "gelen"
                and re.fullmatch(r"[0-9a-f]{12}", fields[4])):   # plan: · gelen · <time> · <package> · <first 12>
            seen.add(fields[4])
    return seen


# ----------------------------------------------------------------------------------------------------------- manifests
def manifest_entries(pkg):
    """({relative name: set of expected SHA-256}, problems, manifest files) from every manifest of the package."""
    expected, problems, manifests = {}, [], []
    for rel in pkg.files:
        if rel.rsplit("/", 1)[-1] not in MANIFEST_NAMES:
            continue
        manifests.append(rel)
        folder = rel.rsplit("/", 1)[0] + "/" if "/" in rel else ""
        full = os.path.join(pkg.base, rel)
        try:
            if os.lstat(full).st_size > MAX_MANIFEST_BYTES:
                raise ValueError
            fd = open_nofollow(full)
            with os.fdopen(fd, "rb") as handle:
                text = handle.read(MAX_MANIFEST_BYTES + 1).decode("utf-8")
        except (OSError, ValueError):
            problems.append(f"{rel}: liste okunamadı")
            continue
        if text.startswith("﻿"):
            text = text[1:]
        for number, raw in enumerate(text.splitlines(), 1):
            line = raw.rstrip("\r")
            if not line.strip():
                continue
            match = MANIFEST_LINE.match(line)
            if not match:
                problems.append(f"{rel}: {number}. satır liste biçiminde değil")
                continue
            name = match.group(2)
            if name.startswith("./"):
                name = name[2:]
            parts = name.split("/")
            if (name.startswith("/") or "\\" in name or re.match(r"^[A-Za-z]:", name)
                    or any(part in ("", ".", "..") for part in parts)):
                problems.append(f"{rel}: {number}. satırdaki ad reddedildi (mutlak ya da üst klasör)")
                continue
            expected.setdefault(nfc(folder + name), set()).add(match.group(1).lower())
    return expected, problems, manifests


def checked(pkg):
    """Rows (name, size, sha256, list result, class result, is a manifest), problems, whether a manifest exists.
    The class line of a document is read only after its list result; a manifest is a list, never a document."""
    pkg.measure()
    expected, problems, manifests = manifest_entries(pkg)
    present = {nfc(rel) for rel in pkg.files}
    rows = []
    for rel in pkg.files:
        digest = pkg.hashes.get(rel)
        key = nfc(rel)
        is_manifest = rel in manifests
        if digest is None:
            listed = "okunamadı"
        elif key in expected:
            listed = "tuttu" if expected[key] == {digest} else "uymuyor"
        elif is_manifest:
            listed = "liste dosyası"
        elif not manifests:
            listed = "manifest yok"
        else:
            listed = "listede yok"
        if is_manifest:
            klass = "—"
        elif listed in PASS_LIST:
            klass = class_of_line(first_line_of(os.path.join(pkg.base, rel)))
        else:
            klass = "okunmadı"
        rows.append((rel, pkg.sizes.get(rel, -1), digest, listed, klass, is_manifest))
    for key in sorted(expected):
        if key not in present:
            rows.append((key, -1, None, "eksik", "okunmadı", False))
    return rows, problems, bool(manifests)


def passed(row):
    """A document passes with a good list result and an allowed class; a manifest passes unless it mismatches."""
    if row[5]:
        return row[3] in ("tuttu", "liste dosyası")
    return row[3] in PASS_LIST and row[4] in ALLOWED_CLASSES.values()


# ------------------------------------------------------------------------------------------------------------ commands
def find_package(root, name):
    """A package of in/ by its name; `own/<folder>` names a folder EES itself wrote (checked the same way)."""
    store, _, rest = name.partition("/")
    if store == "own" and rest:
        base, name = os.path.join(os.path.realpath(root), "own"), rest
        if os.path.islink(base) or not os.path.isdir(base):
            raise Refused("değişim kökünde `own/` klasörü yok")
    else:
        base = str(inbox_of(root))
    if not name or "/" in name or "\\" in name or name.startswith(".") or name in (".", ".."):
        raise Refused("paket adı gelen klasörünün (ya da `own/`'un) doğrudan çocuğu olmalı")
    if not os.path.lexists(os.path.join(base, name)):
        raise Refused("bu adda paket yok")
    pkg = Package(base, name)
    if pkg.kind == "zip":
        raise Refused("zip: kişi açıp klasör olarak koyar")
    if pkg.kind != "paket":
        raise Refused(f"paket değil ({pkg.kind}): okunmadı")
    return pkg


def cmd_list(records, root, out):
    inbox = inbox_of(root)
    seen = seen_fingerprints(records)
    new = old = other = 0
    for pkg in packages(inbox):
        name = clean(pkg.name)
        if pkg.kind == "zip":
            other += 1
            print(f"ZİP · {name} · kişi açıp klasör olarak koyar", file=out)
            continue
        if pkg.kind != "paket":
            other += 1
            print(f"{'BAĞLANTI' if pkg.kind == 'bağlantı' else 'TÜR DIŞI'} · {name} · izlenmedi, okunmadı", file=out)
            continue
        pkg.measure()
        mark = pkg.fingerprint()
        if mark is None:
            other += 1
            print(f"SINIR · {name} · {pkg.limit or 'okunamayan dosya var'}", file=out)
            continue
        note = f" · {len(pkg.others)} bağlantı ya da özel dosya izlenmedi" if pkg.others else ""
        if mark[:12] in seen:
            old += 1
            print(f"GÖRÜLDÜ · {name} · {len(pkg.files)} dosya · {mark[:12]}{note}", file=out)
        else:
            new += 1
            print(f"YENİ · {name} · {len(pkg.files)} dosya · {mark[:12]}{note}", file=out)
    print(f"gelen kutusu: {new} yeni, {old} görüldü, {other} paket değil", file=out)
    return 1 if other else 0


def cmd_check(root, name, out):
    pkg = find_package(root, name)
    rows, problems, has_list = checked(pkg)
    for rel, size, digest, listed, klass, _is_manifest in rows:
        size_text = f"{size} bayt" if size >= 0 else "—"
        print(f"{clean(rel)} · {size_text} · sha256 {digest or '—'} · liste: {listed} · sınıf: {klass}", file=out)
    for rel, why in pkg.others:
        print(f"{clean(rel)} · {why}", file=out)
    for problem in problems:
        print(f"liste sorunu · {clean(problem)}", file=out)
    if pkg.limit:
        print(f"sınır · {pkg.limit}; paket okunmadı", file=out)
    documents = [row for row in rows if not row[5]]
    good = sum(1 for row in documents if passed(row))
    lists_ok = all(passed(row) for row in rows if row[5])
    mark = pkg.fingerprint()
    print(f"paket {clean(pkg.name)}: {len(documents)} belge · geçen {good} · geçmeyen {len(documents) - good} · "
          f"parmak izi {mark[:12] if mark else '—'} · liste: {'var' if has_list else 'yok (elle konan paket)'}", file=out)
    clean_run = bool(documents) and good == len(documents) and lists_ok and not (pkg.others or problems or pkg.limit)
    return 0 if clean_run else 1


def load_scanner():
    here = Path(__file__).resolve()
    sys.path.insert(0, str(here.parents[1]))
    try:
        import scan_added_lines   # the same detectors the push-time scan uses
    except Exception:
        raise ConfigError("sır tarama aracı (scripts/scan_added_lines.py) yüklenemedi")
    finally:
        sys.path.pop(0)
    return scan_added_lines


def cmd_scan(root, name, out):
    pkg = find_package(root, name)
    rows, problems, _has_list = checked(pkg)
    scanner = load_scanner()
    dirty = bool(problems or pkg.others or pkg.limit) or not any(not row[5] for row in rows)
    for row in rows:
        rel = row[0]
        if row[5]:
            dirty = dirty or not passed(row)
            continue
        if not passed(row):
            dirty = True
            print(f"{clean(rel)} · taranmadı (denetimi geçmedi)", file=out)
            continue
        try:
            fd = open_nofollow(os.path.join(pkg.base, rel))
            with os.fdopen(fd, "rb") as handle:
                text = handle.read(MAX_BYTES + 1).decode("utf-8")
        except (OSError, UnicodeDecodeError):
            dirty = True
            print(f"{clean(rel)} · taranmadı (okunamıyor)", file=out)
            continue
        lines = text.splitlines()
        stats = {}
        findings = scanner.scan([(rel, n, line) for n, line in enumerate(lines, 1)], [rel], stats)
        warnings = sum(1 for f in findings if f.severity == scanner.WARNING)
        notices = len(findings) - warnings
        cut = stats.get("truncated", 0)
        strict = sum(1 for line in lines[1:] for m in CLASS_LABEL.finditer(line) if m.group(1).casefold() in STRICTER)
        if warnings or notices or cut or strict:
            dirty = True
        extra = (f" · {cut} satır kısaltıldı" if cut else "") + (f" · gövdede sıkı sınıf işareti {strict}" if strict else "")
        print(f"{clean(rel)} · uyarı {warnings} · not {notices}{extra}", file=out)
    print(f"tarama {clean(pkg.name)}: {'bulgu ya da eksik var; dosya kayda girmez' if dirty else 'temiz'}", file=out)
    return 1 if dirty else 0


def resolve_inside(root, relative):
    """The file's full path when every component under the real root exists, is no link and the last is a file."""
    if (not relative or relative.startswith("/") or "\\" in relative or re.match(r"^[A-Za-z]:", relative)
            or any(part in ("", "..") or part.startswith(".") for part in relative.split("/"))):
        raise Refused("yol değişim köküne göreli olmalı; mutlak yol, üst klasör ve noktalı ad reddedilir")
    current = os.path.realpath(root)
    for part in relative.split("/"):
        current = os.path.join(current, part)
        try:
            mode = os.lstat(current).st_mode
        except OSError:
            raise Refused("dosya bulunamadı")
        if stat.S_ISLNK(mode):
            raise Refused("yolda bağlantı var: izlenmedi")
    if not stat.S_ISREG(mode):
        raise Refused("dosya değil")
    return current


def cmd_verify(root, relative, wanted, out):
    if not HEX64.match(wanted):
        raise Refused("SHA-256 değeri 64 küçük harfli onaltılık hane olmalı")
    full = resolve_inside(root, relative)
    if os.lstat(full).st_size > MAX_BYTES:
        raise Refused("dosya sınırı aşıyor; okunmadı")
    if sha256_of(full) != wanted:
        print(f"UYMUYOR · {clean(relative)} · belge okunmaz, kişiye söylenir", file=out)
        return 1
    print(f"TUTTU · {clean(relative)}", file=out)
    return 0


def cmd_find(root, wanted, out):
    if not HEX64.match(wanted):
        raise Refused("SHA-256 değeri 64 küçük harfli onaltılık hane olmalı")
    base = os.path.realpath(root)
    hits = []
    for store in STORES:
        folder = os.path.join(base, store)
        if os.path.islink(folder) or not os.path.isdir(folder):
            continue
        files, _others, too_many = walk(folder)
        if too_many:
            raise Refused(f"{store}/ altında {MAX_FILES} dosyadan çok var; aranmadı")
        for rel in files:
            full = os.path.join(folder, rel)
            try:
                if os.lstat(full).st_size > MAX_BYTES:
                    continue
            except OSError:
                continue
            if sha256_of(full) == wanted:
                hits.append((f"{store}/{rel}", full))
    if not hits:
        print("BULUNAMADI · bu bilgisayarda bu özetle belge yok; belge okunmaz, kişiye söylenir", file=out)
        return 1
    relative, full = hits[0]
    print(f"BULUNDU · {clean(relative)}", file=out)
    print(f"yol: {clean(full)}", file=out)
    return 0


def main(argv=None, out=None):
    out = out or sys.stdout
    parser = argparse.ArgumentParser(description="EES gelen kutusu: salt okunur (.ees/standards/inbox.md)")
    parser.add_argument("--paths", default=str(Path.home() / ".config" / "ees" / "paths"),
                        help="ayar dosyası (varsayılan ~/.config/ees/paths)")
    sub = parser.add_subparsers(dest="command", required=True)
    sub.add_parser("list")
    for name in ("check", "scan"):
        sub.add_parser(name).add_argument("package")
    verify = sub.add_parser("verify")
    verify.add_argument("path")
    verify.add_argument("sha256")
    sub.add_parser("find").add_argument("sha256")
    args = parser.parse_args(argv)
    try:
        records, root = read_config(args.paths)
        if args.command == "list":
            return cmd_list(records, root, out)
        if args.command == "check":
            return cmd_check(root, args.package, out)
        if args.command == "scan":
            return cmd_scan(root, args.package, out)
        if args.command == "verify":
            return cmd_verify(root, args.path, args.sha256, out)
        return cmd_find(root, args.sha256, out)
    except ConfigError as error:
        print(f"AYAR · {error}", file=out)
        return 2
    except Refused as error:
        print(f"RET · {error}", file=out)
        return 1
    except OSError:
        print("RET · dosya sistemi hatası: okuma yarıda kaldı, sonuç geçersiz", file=out)
        return 1


if __name__ == "__main__":
    for stream in (sys.stdout, sys.stderr):
        if hasattr(stream, "reconfigure"):
            stream.reconfigure(encoding="utf-8", errors="replace")
    sys.exit(main())
