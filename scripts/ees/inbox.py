#!/usr/bin/env python3
"""EES inbox -- a READ-ONLY look at delivered documents (rules: .ees/standards/inbox.md).

Documents another unit delivers never enter the repository. They live under the exchange root, the THIRD non-empty
line of ~/.config/ees/paths (line 1 is the record folder): <root>/in/ is the inbox, where a person (later a synced
folder) puts packages; <root>/own/ holds what EES itself wrote. This tool only reads and prints. It never creates,
changes, moves, renames or deletes anything, anywhere; it also keeps Python from writing byte-code for what it imports.

    python3 scripts/ees/inbox.py list                      what is in the inbox; new or already handled
    python3 scripts/ees/inbox.py check <package>           fingerprints first, then the class line of each file
    python3 scripts/ees/inbox.py scan <package>            secret shapes in the files that passed `check`
                                                           (<package> may also be own/<folder>: what EES wrote)
    python3 scripts/ees/inbox.py verify <path> <sha256>    <path> is relative to the exchange root and starts with in/ or own/
    python3 scripts/ees/inbox.py find <sha256>             where the file with this SHA-256 is (in/ and own/)

--paths <file> replaces ~/.config/ees/paths (tests); nothing is guessed when a line is missing.

A package is a direct child of in/: a folder (sub-folders allowed) or one regular file. What the operating system
leaves behind is ignored everywhere, but only when the file itself says so: a regular file named .DS_Store or
._<name> whose first bytes are that format's signature, or an empty .localized (.DS_Store and .localized in any
case of their letters; eight bytes are read for this and
nothing else, and only under a name that can be used). Such a file is skipped whole: not hashed, not checked, not
scanned, never recorded; `check` and `scan` say how many they skipped. A folder is never skipped, and any other name
that starts with a dot is a file like the rest: hashed, checked and scanned. A symbolic link is reported and never followed. A .zip is reported, not
opened. A package over 500 files is not read at all (the eight bytes the listing itself looks at, above, excepted).

Names. A folder or file name under the exchange root may hold only the letters a-z and A-Z, the digits, a space
and . _ - ( ) + , ' & (NAME_ALLOWED). No letter outside ASCII: a name then has one spelling, and the other unit's
naming rule asks for the same. A name with any other character, an empty name, a blank at either end of a folder or
file name, or the shape of a secret (asked of the path and of every folder name in it, as written and composed) is
not used: `list`, `check` and `scan` report such a file and do not read it, list and open nothing under such a
package name, and such a package is not a package; `verify` refuses such a path before it opens the file; the person
renames it. `find` alone also hashes a file whose name cannot be used (a file has to be hashed to be known); it says
BULUNDU only under a name that can be used. A character outside the list is printed as "?", so no row can be
forged by a name. A name is asked for exactly as the disk spells it: where the file system would also answer to
another spelling (another case, a character that composes to a letter), that spelling names nothing.
Every file is opened from the exchange root down, folder by folder, none through a link: in/ and own/ are folders
like the rest, and a folder that became a link after it was listed is refused. The two are spelled in/ and own/,
exactly: under another spelling (In/) they are missing.

Order of `check`, per file:
  1. Fingerprint. A manifest is a file named MANIFEST_SHA256.txt or MANIFEST.sha256; its lines are
     `<64 hex><two spaces or space-asterisk><name relative to the manifest's own folder>`. The ONE manifest at the
     package root is the authority; with two manifests at the root none is read and nothing is vouched for. A manifest in a sub-folder counts only when a trusted manifest lists it and it matches;
     otherwise it is not read and vouches for nothing. Every trusted manifest that lists a file must match it.
     Results: tuttu / uymuyor / listede yok (a manifest exists, no trusted one lists the file) / eksik (listed, not
     there) / manifest yok (the package has no manifest: the values are printed for the person to confirm) /
     liste dosyası (a manifest at the package root) / okunamadı (the file could not be read).
  2. Class. ONLY the first line is read, only when step 1 said tuttu or manifest yok, and in the bytes that were
     hashed: the file is not opened a second time. Two things are exact.
     (a) The line may hold only the listed characters (LINE_ALLOWED): the English and Turkish letters, a space, a
     tab, a no-break space, the printable ASCII marks and eight typographic ones (middle dot, en and em dash,
     ellipsis, the four curly quotes); a letter written as letter + mark counts as the letter, a character that
     merely composes to a listed one does not, and one byte-order mark at the very start of the file is not part
     of the line. Any other character refuses the file, whatever it
     is: the gate does not try to tell what an unlisted character is, shows as or imitates.
     (b) A label `Sınıf: <value>` or `Classification: <value>` anywhere in the line decides, with its WHOLE value:
     the rest of its field, up to the next field separator (· or |) or the end of the line, only the marks at its
     two ends taken off (a blank, a tab and . , ; * _ ` < > ! ( ) [ ] -, nothing else); every label on the line must
     name an allowed class. Case and accents are set aside in
     the label and in the value alike (Înternal is Internal). A space, a tab and a no-break space are one and the
     same blank, in the label and in the value (`Internal<tab>Use` is Internal Use); two blanks between the words
     of a value are not one, and such a value is no allowed class.
     Results: Internal / Public, uygun değil (an unlisted character; any other value: `Internal-Confidential`,
     `Internal (Confidential)`, `Internal, Gizli`; or a word of the stricter lists anywhere on the line, labelled or
     not: `Gizli · Sınıf: Internal`), etiketsiz (no label), okunamıyor (not UTF-8 text, or a first line longer than
     4096 bytes: a label further along could not be seen). The look for a stricter word comes on top of the two
     exact rules, as far as its lists go: case and accents are set aside; words written in one piece are also read
     split (ÖzelDoküman, HİZMETEÖZELDoküman, VeriNDAlar); a word that begins with NDA, PII or Özel is refused
     (NDALAR, PIIVERİSİ, ÖZELDOKÜMAN) unless it goes on as an ordinary word does (özellik, özelleştirme, özelge,
     özeleştiri). A markdown or comment wrapper around the label is ignored (`**Sınıf:** Internal`,
     `_Sınıf: Internal_`). A file that failed step 1 is never looked at for its class: okunmadı.
     WHAT THE GATE IS FOR: an honest sender's mistake (a stricter document sent by error). It is not a defence against
     a sender who hides the class on purpose: such a sender would simply write another label.
`scan` reads the body of the files that passed both steps with the detectors of scripts/scan_added_lines.py (nothing
is staged or committed; the detectors never see the delivered path, so no path can switch one off) and counts the
lines of the body that carry a class label naming anything but Internal or Public. No word list is asked there. A
line of listed characters is read as the first line is; any other line is read twice, as it is written and with
compatibility forms resolved: a symbol that resolves to letters
cannot glue itself to the label, a look-alike of the field separator cannot cut the value short. The body is not
held to the list of characters: a label hidden there on purpose (a letter glued to it, the label word split over two
lines) is not found. Values and matched text are never printed. It does not look for people's names.

The package fingerprint is the SHA-256 over the package name, the sorted (SHA-256, relative name) pairs of its
regular files (every file but the operating-system leftovers above) and what was reported and not read (links,
special files, unusable names), encoded so that no file name can imitate another pair; `list` shows its first 12 hex and marks a package GÖRÜLDÜ when a `plan: · gelen · ...` entry
of <records>/lanes/plan.md carries exactly that name and that value: the same files under another name are a new
package. An entry is a line that a line feed ends (one carriage return right before it is dropped; what follows the
last line feed is no entry); only ordinary spaces around a field are set aside.

Every row about a file starts with `dosya · `; the count line starts with `paket · ` and the verdict line with
`tarama · `, and both carry the package name as their LAST field (`ad: <name>`): no name can come before a result.

Exit codes: 0 clean; 1 something did not pass (the lines say what); 2 usage or configuration error (a malformed
SHA-256, package name or path included; a record folder or an exchange root that is missing or cannot exist, for
every command; the secret detectors missing: without them no name could be checked for the
shape of a secret, so no command runs). Malformed means the form: an empty name, a slash in a package name, a
leading dot, an absolute path. A name of the right form that cannot be used, that names nothing or that is too long
is refused with 1, and so is a file that could not be read. A usage error names no argument: what could not be read
is not repeated.
When the output cannot be written (the reader went away, the disk is full) the run ends 1 and writes no error text;
with no output stream at all a run keeps its own code, --help included. What the interpreter itself says before
the tool starts (an output that is a folder) is not the tool's.
Size, hash and class line of a document come from ONE open of the file; nothing about it is asked of its path.
The path above the exchange root is the person's own: `find` prints it only when nothing in it would be masked (a
character that does not show, a mark that composes with no letter, the field separator) and neither it nor one of
its folder names has the shape of a secret. A personal folder (/Users/<name>/) is no secret: the detectors' kind for
it is not asked, here or in a name. The settings file and the record are read without waiting: a pipe in their place
is a missing file, not a hang.

Known limits: the stricter-word look knows fixed lists (STRICT_STARTS, STRICT_ENDS, STRICT_STEMS; English, Turkish
and the common words of a few other languages in Latin letters); a class name outside them, written on the first
line without a `Sınıf:` label, is not recognised (TLP:AMBER, Limited Distribution); the gate errs on the strict
side: an ordinary title on the class line that contains a stem is refused too (Gizlilik politikası, Hassasiyet
analizi), and so is a line with a letter of another alphabet, a unit sign or a full-width form, so the first line
should carry the class and the version only; a stricter word split by a space is two words and is not found, and
one of NDA, PII, Özel in the middle of a longer word in capitals is not found either; an operating-system leftover
is told by its first bytes and nothing after them is looked at (no agent opens such a file, nothing of it enters a
record); where a file cannot be opened from the descriptor of its folder (Windows) a folder swapped for a link
after the listing is followed, and that system was not measured; the exchange root itself is taken as the person
configured it (a root replaced while a command runs is not noticed); the listing goes by path: when a folder
becomes a link between two listing calls the names in it can still be listed, and nothing of such a file is read;
a file over 64 MiB or a package over 500 files is refused, not read; .docx, .xlsx and .pdf have no readable first
line and come out okunamıyor.
"""
import sys

sys.dont_write_bytecode = True   # before any other import: this tool leaves no .pyc behind, in the repository or elsewhere

import argparse      # noqa: E402
import hashlib       # noqa: E402
import json          # noqa: E402
import os            # noqa: E402
import re            # noqa: E402
import stat          # noqa: E402
import unicodedata   # noqa: E402
from pathlib import Path   # noqa: E402

MANIFEST_NAMES = ("MANIFEST_SHA256.txt", "MANIFEST.sha256")
MANIFEST_LOWER = {name.lower() for name in MANIFEST_NAMES}   # the file name is matched without regard to case
MAX_NAME_CHARS = 80        # a package name longer than this does not fit a 200-character record entry
MAX_FILES = 500
MAX_FIND_FILES = 5000      # `find` walks a whole store; a single package keeps the MAX_FILES cap
MAX_BYTES = 64 * 1024 * 1024
MAX_MANIFEST_BYTES = 1024 * 1024
FIRST_LINE_BYTES = 4096
READ_CHUNK = 1024 * 1024
STORES = ("in", "own")   # folders under the exchange root that `find` looks in

HEX64 = re.compile(r"^[0-9a-f]{64}$")
MANIFEST_LINE = re.compile(r"^([0-9a-fA-F]{64})(?:  | \*)(.+)$")
# every class text is compared after fold(); the word lists below are folded the same way when the module loads
# a markdown wrapper around the label (*, _, `) is not part of it; the value is the WHOLE rest of its field: it runs
# to the next field separator (· or |) or to the end of the line, and only marks at its two ends are taken off
CLASS_LABEL = re.compile(r"(?<![^\W_])(?:sinif|classification)[\s*_`]*:[\s*_`]*([^·|\r\n]*)")
WORD = re.compile(r"[^\W\d_]+")
ALLOWED_CLASSES = {"internal": "Internal", "internal use only": "Internal", "internal use": "Internal",
                   "public": "Public"}
DROPPED = {"Cc", "Cf", "Cn", "Co", "Cs", "Mn", "Mc", "Me"}      # controls, format, unassigned, private use, marks
FILLERS = "\u115f\u1160\u3164\uffa0\u0640\u2800"               # blank or only stretching: Hangul fillers, tatweel, Braille blank
HYPHENS = re.compile("[-\u2010-\u2015]")                       # a word split by a hyphen is read joined as well
DS_STORE_MAGIC = b"\x00\x00\x00\x01Bud1"                       # how a real .DS_Store begins
APPLE_DOUBLE_MAGIC = b"\x00\x05\x16\x07"                        # how a real ._<name> companion file begins
NOISE_BYTES = 8                                                # all that is read to tell such a file
WHY_UNUSABLE = "izinli olmayan karakter, uçta boşluk ya da sır biçimi"
UNUSABLE = f"ad kullanılamıyor ({WHY_UNUSABLE}): okunmadı"
RAW_STRICT_STARTS = ("nda", "pii", "özel")                     # a word that begins with one: NDAs, NDALAR, PIIVERİSİ, Özeldir
RAW_STRICT_ENDS = ("pii", "özel")                              # a word that ends with one: HİZMETEÖZEL
ORDINARY = re.compile("ozel(?:l|ge|estir)")                    # ... but not özellik, özelleştirme, özelge, özeleştiri
RAW_STRICT_STEMS = ("confiden", "konfidan", "restrict", "restreint", "restring", "reservad", "riservat",
                    "propriet", "classified", "secret", "private", "privad", "sensitiv", "embargo", "gizli", "kısıtlı",
                    "mahrem", "hassas", "dağıtılamaz", "vertraulich", "vertrouwelijk", "geheim", "poufn")   # anywhere inside a word
EXEMPT = re.compile("secretar(?:iat|ies|ial|ia|y)?")           # secretary, secretariat: taken out before the stems
# The class line and every name under the exchange root are held to a short list of characters. What is not on the
# list is refused or masked; the tool does not try to tell what an unlisted character is or what it imitates.
LETTERS = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZçğıöşüâîûÇĞİÖŞÜÂÎÛ"   # English and Turkish, nothing else
DIGITS = "0123456789"
BOM = "\ufeff"                                                  # one, at the very start of a file, is not text
# a class line: the letters, a space, a tab, a no-break space, the printable ASCII marks and eight typographic ones
# (middle dot, en and em dash, ellipsis, the four curly quotes)
LINE_ALLOWED = frozenset(LETTERS + " \t\u00a0" + "".join(chr(code) for code in range(0x21, 0x7f))
                         + "\u00b7\u2013\u2014\u2026\u2018\u2019\u201c\u201d")
# a file or folder name: no letter outside ASCII, so that a name has one spelling (the other unit's naming rule too)
NAME_ALLOWED = frozenset("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ" + DIGITS + " ._-()+,'&")
NAME_PATH = NAME_ALLOWED | {"/"}                                  # ... and `/` between folders
HIDDEN = "(ad gizlendi: sır biçimi taşıyor)"
OWN_FOLDER = "home-path"   # the detectors' kind for a personal folder: it is no secret, and the exchange root lives in one
# what does not show in a printed path above the root or in a problem line, by Unicode category and not by a list of code points: control,
# format (zero width, direction, invisible operators), line and paragraph separators, private use, unassigned, surrogates
UNSEEN = {"Cc", "Cf", "Zl", "Zp", "Co", "Cn", "Cs"}
MARKS = {"Mn", "Mc", "Me"}                                      # a combining mark left over after composition
SEPARATORS = "\u00b7\u0387\u2022\u2027\u2219\u22c5\u30fb"       # the middle dot between the fields of a row, and its look-alikes
NEUTRAL_NAME = "belge.md"   # the name the detectors see instead of a delivered path
O_NOFOLLOW = getattr(os, "O_NOFOLLOW", 0)
O_BINARY = getattr(os, "O_BINARY", 0)
O_NONBLOCK = getattr(os, "O_NONBLOCK", 0)
O_DIRECTORY = getattr(os, "O_DIRECTORY", 0)
# True where a file can be opened from the descriptor of its folder (POSIX); False on Windows
FROM_FOLDER = bool(O_NOFOLLOW and O_DIRECTORY) and os.open in getattr(os, "supports_dir_fd", ())

PASS_LIST = ("tuttu", "manifest yok")


class ConfigError(Exception):
    pass


class Refused(Exception):
    pass


class UsageError(Exception):
    pass


def clean(text):
    """Text that is no name under the exchange root (the path above it, a problem line) as it may be printed: a
    character that does not show, a mark that composes with no letter and the field separator become "?"."""
    text = str(text)
    composed = nfc(text)
    stray = any(unicodedata.category(ch) in MARKS for ch in composed)
    if stray:
        text = composed      # what is still a mark after composition belongs to no letter
    return "".join("?" if (unicodedata.category(ch) in UNSEEN or ch in FILLERS or ch in SEPARATORS
                           or (stray and unicodedata.category(ch) in MARKS)) else ch for ch in text)


def nfc(text):
    return unicodedata.normalize("NFC", text)


_SCANNER = []


def detectors():
    """The secret detectors (scripts/scan_added_lines.py), loaded once. When they cannot be loaded no name can be
    checked for the shape of a secret: ConfigError, and no command runs."""
    if not _SCANNER:
        _SCANNER.append(load_scanner())
    return _SCANNER[0]


def listed(text, allowed):
    """True when text holds only characters of the list. As it is written, every character is on the list or is the
    mark of a letter written as letter + mark; composed, every character is on the list. A character that merely
    composes to a listed one (the Kelvin sign for K) is not that character: it is not on the list."""
    return (all(ch in allowed or unicodedata.category(ch) in MARKS for ch in text)
            and all(ch in allowed for ch in nfc(text)))


def named(text):
    """A name under the exchange root as it may be printed: every character that is not on the list of names as "?"
    (`/` stands between folders)."""
    return "".join(ch if ch in NAME_PATH else "?" for ch in str(text))


def shaped(text):
    """True when text, or one of the folder or file names in it, has the shape of a secret, as it is written or
    composed. The detectors' kind for a personal folder (/Users/<name>/) is no secret: the exchange root lives in one."""
    text = str(text)
    parts = {piece for form in (text, nfc(text)) for piece in (form, *re.split(r"[/\\]", form)) if piece}
    return any(finding.kind != OWN_FOLDER for part in parts for finding in detectors().scan_line(NEUTRAL_NAME, 0, part))


def shown(name, limit=None):
    """A name as it may be printed: a character outside NAME_ALLOWED as "?"; with limit, only that many characters.
    Nothing is printed of a name when the name, or what would be printed of it, has the shape of a secret, in
    whole or in one of its folder names: cutting a name can leave such a shape at its end where the whole name
    showed none, and a detector may take a "?" for part of a value."""
    name = str(name)
    piece = name if limit is None else name[:limit]
    printed = named(piece)
    if shaped(name) or shaped(printed):
        return HIDDEN
    return printed


def printable(text):
    """True for a path above the exchange root that can be printed exactly as it is: nothing in it is masked and
    neither it nor one of its folder names has the shape of a secret."""
    text = str(text)
    return clean(text) == text and not shaped(text)


def usable(name):
    """True when a name under the exchange root (relative, `/` between folders) can be printed, recorded and typed
    back exactly as it is: every character is in NAME_ALLOWED, no folder or file name in it is empty or has a blank
    at either end (a record field is trimmed), and nothing in it has the shape of a secret."""
    name = str(name)
    return (all(ch in NAME_PATH for ch in name)
            and all(part and part == part.strip() for part in name.split("/"))
            and not shaped(name))


# ------------------------------------------------------------------------------------------------------- configuration
def read_config(paths_file):
    """(record folder, exchange root) from the paths file; raises ConfigError, never guesses."""
    raw = text_of(paths_file)
    if raw is None:
        raise ConfigError("ayar dosyası okunamadı; önce kule açılmalı (/ees-ct)")
    lines = [line.strip() for line in raw.split("\n") if line.strip()]      # a line ends at a line feed, nothing else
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
    # spelled `in`, exactly: a folder the file system would also answer for (In/) is not the inbox
    try:
        there = inbox.is_dir()
    except OSError:      # a root that cannot exist (a name too long) is missing like any other
        there = False
    if os.path.islink(inbox) or not there or "in" not in on_disk(root):
        raise ConfigError("gelen klasörü yok: değişim kökünde `in/` bir klasör olmalı; kule kurar (/ees-ct)")
    return inbox


# --------------------------------------------------------------------------------------------------------------- files
class Under(str):
    """The full path of a file that must stay under a folder: `folder` is that folder, `inside` the `/`-separated
    name below it. It is an ordinary path string to everything else."""

    def __new__(cls, folder, inside):
        self = super().__new__(cls, os.path.join(str(folder), *inside.split("/")))
        self.folder, self.inside = str(folder), inside
        return self


def parent_of(path):
    """(a descriptor of the folder that holds an `Under` path, the last name): reached from the anchor folder by
    folder, none through a link."""
    parts = path.inside.split("/")
    fd = os.open(path.folder, os.O_RDONLY | O_DIRECTORY)
    try:
        for part in parts[:-1]:
            deeper = os.open(part, os.O_RDONLY | O_DIRECTORY | O_NOFOLLOW, dir_fd=fd)
            os.close(fd)
            fd = deeper
    except OSError:
        os.close(fd)
        raise
    return fd, parts[-1]


def open_nofollow(path):
    """A read-only descriptor, opened without following a link. For an `Under` path, where the system can open a
    file from the descriptor of its folder, EVERY folder between the anchor and the file is opened that way too:
    a folder swapped for a link after it was listed is refused."""
    flags = os.O_RDONLY | O_NOFOLLOW | O_NONBLOCK | O_BINARY
    if not (FROM_FOLDER and isinstance(path, Under)):
        return os.open(path, flags)
    fd, last = parent_of(path)
    try:
        return os.open(last, flags, dir_fd=fd)
    finally:
        os.close(fd)


def mode_of(path):
    """The kind of thing an `Under` path is (st_mode): the last name is not followed and, where the system can, no
    folder on the way is reached through a link. OSError when it is not there."""
    if not (FROM_FOLDER and os.stat in os.supports_dir_fd and os.stat in os.supports_follow_symlinks):
        return os.lstat(path).st_mode
    fd, last = parent_of(path)
    try:
        return os.stat(last, dir_fd=fd, follow_symlinks=False).st_mode
    finally:
        os.close(fd)


def text_of(path, limit=MAX_MANIFEST_BYTES):
    """The text of a settings or record file (links followed: it is the person's own), or None: only a regular file
    is read, and opening never waits (a pipe put in its place does not hang the tool)."""
    try:
        with os.fdopen(os.open(path, os.O_RDONLY | O_NONBLOCK | O_BINARY), "rb") as handle:
            if not stat.S_ISREG(os.fstat(handle.fileno()).st_mode):
                return None
            return handle.read(limit).decode("utf-8")
    except (OSError, UnicodeDecodeError):
        return None


def read_regular(path, limit):
    """At most limit + 1 bytes of a regular file, opened without following a link; None when it cannot be read."""
    try:
        fd = open_nofollow(path)
    except OSError:
        return None
    try:
        with os.fdopen(fd, "rb") as handle:
            if not stat.S_ISREG(os.fstat(handle.fileno()).st_mode):
                return None
            return handle.read(limit + 1)
    except OSError:
        return None


def measured(path):
    """(hex SHA-256, the first FIRST_LINE_BYTES + 1 bytes, size) of a regular file, all from ONE open: the size is
    asked of the opened file, and the class line is later read from the very bytes that were hashed. A file over
    MAX_BYTES is not read: (None, None, size). What cannot be opened, or is no regular file: (None, None, -1)."""
    try:
        fd = open_nofollow(path)
    except OSError:
        return None, None, -1
    digest, head = hashlib.sha256(), b""
    try:
        with os.fdopen(fd, "rb") as handle:
            status = os.fstat(handle.fileno())
            if not stat.S_ISREG(status.st_mode):
                return None, None, -1
            if status.st_size > MAX_BYTES:
                return None, None, status.st_size
            while True:
                chunk = handle.read(READ_CHUNK)
                if not chunk:
                    break
                if len(head) <= FIRST_LINE_BYTES:
                    head += chunk[:FIRST_LINE_BYTES + 1 - len(head)]
                digest.update(chunk)
    except OSError:
        return None, None, -1
    return digest.hexdigest(), head, status.st_size


def first_line(chunk):
    """The first line of a file's first bytes, as text. None when it is not UTF-8 text, or when it is longer than
    FIRST_LINE_BYTES: a label further along such a line could not be seen, so nothing is decided from its start."""
    if chunk is None:
        return None
    ends = [at for at in (chunk.find(b"\n"), chunk.find(b"\r")) if at >= 0]
    if ends:
        line = chunk[:min(ends)]
    elif len(chunk) > FIRST_LINE_BYTES:
        return None
    else:
        line = chunk
    if b"\x00" in line:
        return None
    try:
        return line.decode("utf-8")
    except UnicodeDecodeError:
        return None


def fold(text):
    """Text as the class gate compares it: compatibility forms resolved, accents and every combining, format,
    control or blank filler character removed (a space, a tab and the other space characters stay one space; a
    control character or a line separator inside a word does not split it), case-folded, dotless i as i."""
    out = []
    for ch in unicodedata.normalize("NFKD", text):
        category = unicodedata.category(ch)
        if ch in " \t" or category == "Zs":
            out.append(" ")
        elif category not in DROPPED and category not in ("Zl", "Zp") and ch not in FILLERS:
            out.append(ch)
    return "".join(out).casefold().replace("ı", "i")   # the dot of a capital dotted İ went with the marks above


def fold_plain(text):
    """Text compared as it is written: only case and the marks of composed letters are set aside. No compatibility
    form is resolved and no character is dropped, so a symbol stays a symbol and a look-alike stays what it is."""
    return "".join(ch for ch in unicodedata.normalize("NFD", text)
                   if unicodedata.category(ch) not in MARKS).casefold().replace("ı", "i")


STRICT_STARTS = tuple(fold(word) for word in RAW_STRICT_STARTS)
STRICT_ENDS = tuple(fold(word) for word in RAW_STRICT_ENDS)
STRICT_STEMS = tuple(fold(stem) for stem in RAW_STRICT_STEMS)


def plain_line(line):
    """True when a class line holds nothing but LINE_ALLOWED (see listed). One byte-order mark at the very start of
    the file is not part of the line. The gate reads no other character: a line that has one is refused."""
    return listed(line[1:] if line.startswith(BOM) else line, LINE_ALLOWED)


def split_joined(text):
    """Two readings of text for words written in one piece. Both put a space before a capital that follows a small
    letter (ÖzelDoküman: Özel Doküman). The first also puts one before a capital that ends a run of capitals and
    begins a word (HİZMETEÖZELDoküman: HİZMETEÖZEL Doküman); the second before a small letter that follows two
    capitals (VeriNDAlar: Veri NDA lar)."""
    words, endings = [], []
    for at, ch in enumerate(text):
        before = text[at - 1] if at else ""
        after = text[at + 1] if at + 1 < len(text) else ""
        if ch.isupper() and (before.islower() or (before.isupper() and after.islower())):
            words.append(" ")
        if (ch.isupper() and before.islower()) or (ch.islower() and before.isupper() and at >= 2
                                                   and text[at - 2].isupper()):
            endings.append(" ")
        words.append(ch)
        endings.append(ch)
    return "".join(words), "".join(endings)


def stricter(folded):
    """True when folded text carries a stricter class word: a word that begins with one of STRICT_STARTS (unless it
    goes on as an ordinary word does) or ends with one of STRICT_ENDS, or one of STRICT_STEMS inside a word
    (secretary and its forms taken out first). A helper on top of the exact rules: it knows what its lists know."""
    for text in (folded, HYPHENS.sub("", folded)):
        for word in WORD.findall(text):
            probe = EXEMPT.sub("", word)
            if (any(stem in probe for stem in STRICT_STEMS)
                    or (probe.startswith(STRICT_STARTS) and not ORDINARY.match(probe))
                    or probe.endswith(STRICT_ENDS)):
                return True
    return False


def label_values(folded):
    """Every class value a folded line names, whole: `internal-confidential`, `internal (confidential)` and
    `internal, gizli` are each one value, and none of them is internal."""
    return [m.group(1).strip(" \t.,;*_`<>!()[]-") for m in CLASS_LABEL.finditer(folded)]


def class_of_line(line):
    """Internal / Public / uygun değil / etiketsiz / okunamıyor from the first line (None = not readable).
    Exact: the line holds only LINE_ALLOWED, and every label on it names an allowed class, whole. On top of that, as
    far as the word lists go: a stricter word anywhere on the line refuses it too."""
    if line is None:
        return "okunamıyor"
    folded = fold(line)
    values = label_values(folded)
    if not values:
        return "etiketsiz"
    if (not plain_line(line) or any(v not in ALLOWED_CLASSES for v in values) or stricter(folded)
            or any(stricter(fold(reading)) for reading in split_joined(line))):
        return "uygun değil"
    return "Internal" if "Internal" in {ALLOWED_CLASSES[v] for v in values} else "Public"


def other_labels(lines):
    """How many of these lines carry a class label that names anything but an allowed class. A line of listed
    characters is read as the first line is. Any other line is read twice, as it is written and with compatibility
    forms resolved, and counts when either reading has such a label: a symbol that resolves to letters cannot glue
    itself to the label, a look-alike of the field separator cannot cut the value short. No word list is asked: a
    value that is not exactly Internal or Public counts."""
    def readings(line):
        return (fold(line),) if plain_line(line) else (fold(line), fold_plain(line))

    return sum(1 for line in lines
               if any(value not in ALLOWED_CLASSES for reading in readings(line) for value in label_values(reading)))


def is_noise(path, name):
    """True for what the operating system leaves in a folder, told by the file itself and not by its name alone: a
    regular .DS_Store or ._<name> that begins with its format's signature, or an empty .localized."""
    low = name.lower()
    if low == ".localized":
        wanted = b""
    elif low == ".ds_store":
        wanted = DS_STORE_MAGIC
    elif name.startswith("._"):
        wanted = APPLE_DOUBLE_MAGIC
    else:
        return False
    head = read_regular(path, NOISE_BYTES - 1)        # at most NOISE_BYTES bytes
    if head is None:
        return False
    return head == b"" if wanted == b"" else head.startswith(wanted)


def walk(folder, cap=None):
    """(regular non-dot files, links and special files, too_many, skipped dot names) below folder, as sorted relative
    posix names. folder is an `Under` path: what is read here (eight bytes of a leftover) is opened from its anchor."""
    cap = MAX_FILES if cap is None else cap
    files, others, hidden = [], [], 0
    stack = [""]
    while stack:
        rel_dir = stack.pop()
        try:
            entries = sorted(os.scandir(os.path.join(folder, rel_dir) if rel_dir else folder), key=lambda e: e.name)
        except OSError:
            others.append((rel_dir or ".", "okunamayan klasör"))
            continue
        for entry in entries:
            rel = f"{rel_dir}/{entry.name}" if rel_dir else entry.name
            if (entry.name.startswith(".") and not entry.is_symlink() and entry.is_file(follow_symlinks=False)
                    and usable(rel) and is_noise(Under(folder.folder, f"{folder.inside}/{rel}"), entry.name)):
                hidden += 1
                continue
            if entry.is_symlink():
                others.append((rel, "bağlantı: izlenmedi"))
            elif entry.is_dir(follow_symlinks=False):
                stack.append(rel)
            elif entry.is_file(follow_symlinks=False):
                files.append(rel)
                if len(files) > cap:
                    return sorted(files), sorted(others), True, hidden
            else:
                others.append((rel, "özel dosya: okunmadı"))
    return sorted(files), sorted(others), False, hidden


class Package:
    """What one child of in/ is. kind: paket / zip / bağlantı / tür dışı."""

    def __init__(self, inbox, name):
        self.name = name
        self.store = str(inbox)    # in/ or own/
        # every file is opened from the exchange root down, folder by folder: in/ and own/ are folders like the rest
        self.anchor, self.store_name = os.path.split(self.store)
        self.path = os.path.join(inbox, name)
        self.base = self.path      # folder the relative names start from
        self.files, self.others, self.too_many, self.hidden = [], [], False, 0
        self.sizes, self.hashes, self.heads, self.oversize = {}, {}, {}, []
        mode = mode_of(Under(self.anchor, f"{self.store_name}/{name}"))
        if stat.S_ISLNK(mode):
            self.kind = "bağlantı"
        elif stat.S_ISDIR(mode):
            self.kind = "paket"
            found, self.others, self.too_many, self.hidden = walk(Under(self.anchor, f"{self.store_name}/{name}"))
            for rel in found:      # a name that cannot be printed exactly is reported, never read
                if usable(rel):
                    self.files.append(rel)
                else:
                    self.others.append((rel, UNUSABLE))
            self.others.sort()
        elif stat.S_ISREG(mode):
            if name.lower().endswith(".zip"):
                self.kind = "zip"
            else:
                self.kind = "paket"
                self.base = str(inbox)
                self.files = [name]
        else:
            self.kind = "tür dışı"

    def full(self, rel):
        """The path of one of the package's files, to be opened from the exchange root down."""
        inside = rel if self.base == self.store else f"{self.name}/{rel}"
        return Under(self.anchor, f"{self.store_name}/{inside}")

    def measure(self):
        """Sizes, SHA-256 and first bytes of every file, each from one open (a file over the cap is not read; a
        package over the file cap not at all)."""
        if self.too_many:
            return
        for rel in self.files:
            digest, head, size = measured(self.full(rel))
            self.sizes[rel] = size
            if size > MAX_BYTES:
                self.oversize.append(rel)
                continue
            if digest is not None:      # an unreadable file has no hash: its row says okunamadı, nothing passes
                self.hashes[rel] = digest
                self.heads[rel] = head

    @property
    def limit(self):
        if self.too_many:
            return f"{MAX_FILES} dosyadan çok"
        if self.oversize:
            return f"{len(self.oversize)} dosya {MAX_BYTES // (1024 * 1024)} MiB sınırını aşıyor"
        return ""

    def fingerprint(self):
        """Hex SHA-256 over the package name, the sorted (SHA-256, name) pairs and what was reported and not read,
        written as one JSON text; None when a file could not be measured. The name is part of it: the same files under another name are another package."""
        if self.limit or len(self.hashes) != len(self.files):
            return None
        # JSON keeps every name inside its own string: a name with a line break cannot imitate another pair
        text = json.dumps([self.name, [[self.hashes[rel], rel] for rel in sorted(self.files)],
                           sorted([nfc(rel), why] for rel, why in self.others)])   # a link added later is a change
        return hashlib.sha256(text.encode("ascii")).hexdigest()


def on_disk(folder):
    """The names a folder really holds, as the disk spells them. A name is asked for exactly: where the file system
    would also answer to another spelling (another case, another composition of a letter), that spelling names
    nothing here."""
    try:
        return {entry.name for entry in os.scandir(folder)}
    except OSError:
        return set()


def package_names(inbox):
    """The names of the children of in/, sorted. A leftover of the operating system (under a name that can be used)
    is no child. Nothing is opened under a name that cannot be used."""
    return sorted(entry.name for entry in os.scandir(inbox)
                  if not (entry.name.startswith(".") and not entry.is_symlink() and entry.is_file(follow_symlinks=False)
                          and usable(entry.name)
                          and is_noise(Under(os.path.dirname(str(inbox)), f"{os.path.basename(str(inbox))}/{entry.name}"),
                                       entry.name)))


def records_of(records):
    """The record folder, which must exist for EVERY command: the tower sets it up before any document is looked
    at, and a settings file that names no usable record folder is not a setting to work from."""
    try:
        kept = Path(records).is_dir()
    except OSError:      # a folder that cannot exist (a name too long) is missing like any other
        kept = False
    if not kept:
        raise ConfigError("kayıt klasörü yok; önce kule açılmalı (/ees-ct)")
    return Path(records)


def seen_fingerprints(records):
    """(package name, first 12) pairs of the `plan: · gelen · ...` entries; a missing record means nothing was
    handled yet."""
    records_of(records)
    text = text_of(Path(records) / "lanes" / "plan.md", MAX_BYTES)
    if text is None:
        return set()
    seen = set()
    for line in text.split("\n")[:-1]:      # an entry is a line that a line feed ends; what follows the last one is none
        if line.endswith("\r"):          # one carriage return right before the line feed is not part of the line
            line = line[:-1]
        # only ordinary spaces around a field are set aside: the name and the value are compared exactly
        fields = [field.strip(" ") for field in line.split("·")]
        if len(fields) >= 5 and fields[0] == "plan:" and fields[1] == "gelen":
            seen.add((fields[3], fields[4]))      # plan: · gelen · <time> · <package> · <first 12>
    return seen


# ----------------------------------------------------------------------------------------------------------- manifests
def manifest_entries(pkg):
    """({relative name: set of expected SHA-256}, problems, every manifest file, the trusted manifest files).
    A manifest at the package root is trusted. One in a sub-folder is trusted only when a trusted manifest lists it
    and it matches; an untrusted manifest is not read and vouches for nothing. Call after pkg.measure()."""
    expected, problems, trusted = {}, [], []
    manifests = sorted((rel for rel in pkg.files if rel.rsplit("/", 1)[-1].lower() in MANIFEST_LOWER),
                       key=lambda rel: (rel.count("/"), rel))
    if sum(1 for rel in manifests if "/" not in rel) > 1:
        # two lists at the root: which one is the authority cannot be told, so neither is read
        return expected, ["paketin kökünde birden çok liste var: hangisi esas belli değil, hiçbiri okunmadı"], manifests, trusted
    for rel in manifests:
        digest = pkg.hashes.get(rel)
        if "/" in rel and expected.get(nfc(rel)) != {digest}:
            continue
        trusted.append(rel)
        folder = rel.rsplit("/", 1)[0] + "/" if "/" in rel else ""
        data = read_regular(pkg.full(rel), MAX_MANIFEST_BYTES)
        text = None
        if data is not None and len(data) <= MAX_MANIFEST_BYTES and hashlib.sha256(data).hexdigest() == digest:
            try:
                text = data.decode("utf-8")
            except UnicodeDecodeError:
                text = None
        if text is None:
            problems.append(f"{rel}: liste okunamadı")
            continue
        if text.startswith("\ufeff"):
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
    return expected, problems, manifests, trusted


def checked(pkg):
    """Rows (name, size, sha256, list result, class result, is a manifest), problems, whether a manifest exists.
    The class line of a document is looked at only after its list result, and in the bytes that were hashed: the
    file is not opened a second time. A manifest is a list, never a document."""
    pkg.measure()
    if pkg.too_many:           # over the file cap: nothing is hashed, no class line is read
        return [], [], False
    expected, problems, manifests, trusted = manifest_entries(pkg)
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
            listed = "liste dosyası" if rel in trusted else "listede yok"
        elif not manifests:
            listed = "manifest yok"
        else:
            listed = "listede yok"
        if is_manifest:
            klass = "—"
        elif listed in PASS_LIST:
            klass = class_of_line(first_line(pkg.heads.get(rel)))
        else:
            klass = "okunmadı"
        rows.append((rel, pkg.sizes.get(rel, -1), digest, listed, klass, is_manifest))
    listed_elsewhere = {nfc(rel) for rel, _why in pkg.others}      # there, but reported and not read
    for key in sorted(expected):
        if key not in present and key not in listed_elsewhere:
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
    inbox = inbox_of(root)   # the exchange root and in/ must exist for every command, own/ included
    store, _, rest = name.partition("/")
    if store == "own" and rest:
        base, name = os.path.join(os.path.realpath(root), "own"), rest
        if os.path.islink(base) or not os.path.isdir(base) or "own" not in on_disk(os.path.realpath(root)):
            raise Refused("değişim kökünde `own/` klasörü yok")
    else:
        base = str(inbox)
    if not name or "/" in name or "\\" in name or name.startswith(".") or name in (".", ".."):
        raise UsageError("paket adı gelen klasörünün (ya da `own/`'un) doğrudan çocuğu olmalı")
    if len(name) > MAX_NAME_CHARS:
        raise Refused(f"paket adı {MAX_NAME_CHARS} karakteri aşıyor; kişi kısa adla koyar")
    if not usable(name):
        raise Refused(f"paket adı kullanılamıyor ({WHY_UNUSABLE}); kişi adını düzeltir")
    if name not in on_disk(base):      # exactly as the disk spells it, whatever the file system would also answer to
        raise Refused("bu adda paket yok")
    try:
        pkg = Package(base, name)
    except OSError:
        raise Refused("bu adda paket yok")
    if pkg.kind == "zip":
        raise Refused("zip: kişi açıp klasör olarak koyar")
    if pkg.kind != "paket":
        raise Refused(f"paket değil ({pkg.kind}): okunmadı")
    return pkg


def cmd_list(records, root, out):
    inbox = inbox_of(root)
    seen = seen_fingerprints(records)
    new = old = other = 0
    for package_name in package_names(inbox):
        if not usable(package_name):      # nothing under such a name is listed, opened or measured
            other += 1
            print(f"AD KULLANILAMIYOR · {shown(package_name, 60)} · {WHY_UNUSABLE}; kişi adını düzeltir", file=out)
            continue
        pkg = Package(str(inbox), package_name)
        name = pkg.name
        if pkg.kind == "zip":
            other += 1
            print(f"ZİP · {name} · kişi açıp klasör olarak koyar", file=out)
            continue
        if pkg.kind != "paket":
            other += 1
            print(f"{'BAĞLANTI' if pkg.kind == 'bağlantı' else 'TÜR DIŞI'} · {name} · izlenmedi, okunmadı", file=out)
            continue
        if pkg.name.startswith("."):
            other += 1
            print(f"NOKTALI AD · {name} · noktayla başlayan ad paket olamaz; kişi adını düzeltir", file=out)
            continue
        if len(pkg.name) > MAX_NAME_CHARS:
            other += 1
            print(f"UZUN AD · {shown(pkg.name, 40)}… · paket adı {MAX_NAME_CHARS} karakteri aşıyor; kişi kısa adla koyar", file=out)
            continue
        if not pkg.files and not pkg.too_many:
            other += 1
            why = (f"okunabilir dosya yok: {len(pkg.others)} bağlantı, özel dosya ya da kullanılamayan ad"
                   if pkg.others else "içinde dosya yok")
            print(f"BOŞ · {name} · {why}", file=out)
            continue
        pkg.measure()
        mark = pkg.fingerprint()
        if mark is None:
            other += 1
            print(f"SINIR · {name} · {pkg.limit or 'okunamayan dosya var'}", file=out)
            continue
        note = f" · {len(pkg.others)} dosya okunmadı (bağlantı, özel dosya ya da kullanılamayan ad)" if pkg.others else ""
        if (pkg.name, mark[:12]) in seen:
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
        print(f"dosya · {shown(rel)} · {size_text} · sha256 {digest or '—'} · liste: {listed} · sınıf: {klass}", file=out)
    for rel, why in pkg.others:
        print(f"dosya · {shown(rel)} · {why}", file=out)
    for problem in problems:
        print(f"liste sorunu · {clean(problem)}", file=out)
    if pkg.limit:
        print(f"sınır · {pkg.limit}; paket okunmadı", file=out)
    if pkg.hidden:
        print(f"not · {pkg.hidden} işletim sistemi dosyası (.DS_Store, ._ad) sayılmadı", file=out)
    documents = [row for row in rows if not row[5]]
    good = sum(1 for row in documents if passed(row))
    lists_ok = all(passed(row) for row in rows if row[5])
    mark = pkg.fingerprint()
    print(f"paket · {len(documents)} belge · geçen {good} · geçmeyen {len(documents) - good} · "
          f"parmak izi {mark[:12] if mark else '—'} · liste: {'var' if has_list else 'yok (elle konan paket)'} · "
          f"ad: {clean(pkg.name)}", file=out)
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
    scanner = detectors()
    dirty = bool(problems or pkg.others or pkg.limit) or not any(not row[5] for row in rows)
    for rel, why in pkg.others:
        print(f"dosya · {shown(rel)} · taranmadı ({why})", file=out)
    for row in rows:
        rel = row[0]
        if row[5]:
            dirty = dirty or not passed(row)
            continue
        if not passed(row):
            dirty = True
            print(f"dosya · {shown(rel)} · taranmadı (denetimi geçmedi)", file=out)   # the name may come from a list
            continue
        data = read_regular(pkg.full(rel), MAX_BYTES)
        text = None
        if data is not None and len(data) <= MAX_BYTES:
            if hashlib.sha256(data).hexdigest() != row[2]:
                dirty = True
                print(f"dosya · {shown(rel)} · taranmadı (denetimden sonra değişti)", file=out)
                continue
            try:
                text = data.decode("utf-8")
            except UnicodeDecodeError:
                text = None
        if text is None:
            dirty = True
            print(f"dosya · {shown(rel)} · taranmadı (okunamıyor)", file=out)
            continue
        lines = text.splitlines()
        stats = {}
        # the detectors get a neutral path (a delivered path could match one of their skip rules) and the bare
        # file name (their file-name rules still apply)
        findings = scanner.scan([(NEUTRAL_NAME, n, line) for n, line in enumerate(lines, 1)],
                                [rel.rsplit("/", 1)[-1]], stats)
        warnings = sum(1 for f in findings if f.severity == scanner.WARNING)
        notices = len(findings) - warnings
        cut = stats.get("truncated", 0)
        strict = other_labels(lines[1:])
        if warnings or notices or cut or strict:
            dirty = True
        extra = ((f" · {cut} satır kısaltıldı" if cut else "")
                 + (f" · gövdede Internal ya da Public olmayan sınıf etiketli satır {strict}" if strict else ""))
        print(f"dosya · {shown(rel)} · uyarı {warnings} · not {notices}{extra}", file=out)
    if pkg.hidden:
        print(f"not · {pkg.hidden} işletim sistemi dosyası (.DS_Store, ._ad) sayılmadı", file=out)
    verdict = "bulgu ya da eksik var; dosya kayda girmez" if dirty else "temiz (sır ve sınıf işareti; ad taraması ayrıdır)"
    print(f"tarama · {verdict} · ad: {clean(pkg.name)}", file=out)
    return 1 if dirty else 0


def relative_form(relative):
    """A path is taken only when it is relative to the exchange root and starts with in/ or own/."""
    if (not relative or relative.startswith("/") or "\\" in relative or re.match(r"^[A-Za-z]:", relative)
            or any(part in ("", ".", "..") for part in relative.split("/"))):
        raise UsageError("yol değişim köküne göreli olmalı; mutlak yol ve üst klasör reddedilir")
    if relative.split("/")[0] not in STORES or "/" not in relative:
        raise UsageError("yol `in/…` ya da `own/…` ile başlamalı")


def resolve_inside(root, relative):
    """The file's full path when every component under the real root exists, is no link and the last is a file.
    This look is for the message; the read itself opens every folder again, none through a link (open_nofollow)."""
    relative_form(relative)
    current = os.path.realpath(root)
    for part in relative.split("/"):
        if part not in on_disk(current):      # exactly as the disk spells it
            raise Refused("dosya bulunamadı")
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
    if not HEX64.fullmatch(wanted):
        raise UsageError("SHA-256 değeri 64 küçük harfli onaltılık hane olmalı")
    inbox_of(root)   # a missing exchange root is a configuration error, not "file not found"
    relative_form(relative)    # a malformed path is a usage error, whatever else is wrong with it
    if not usable(relative):   # what could not be printed exactly could not be typed back: no TUTTU for it
        raise Refused(f"yol kullanılamıyor ({WHY_UNUSABLE}); kişi adını düzeltir")
    resolve_inside(root, relative)
    digest, _head, size = measured(Under(os.path.realpath(root), relative))
    if size > MAX_BYTES:
        raise Refused("dosya sınırı aşıyor; okunmadı")
    if digest is None:      # it became a link or could not be read after the look: nothing was compared
        raise Refused("dosya okunamadı")
    if digest != wanted:
        print(f"UYMUYOR · {shown(relative)} · belge okunmaz, kişiye söylenir", file=out)
        return 1
    print(f"TUTTU · {shown(relative)}", file=out)
    return 0


def cmd_find(root, wanted, out):
    if not HEX64.fullmatch(wanted):
        raise UsageError("SHA-256 değeri 64 küçük harfli onaltılık hane olmalı")
    inbox_of(root)   # a missing exchange root is a configuration error, not "not found"
    base = os.path.realpath(root)
    hits = []
    for store in STORES:
        folder = os.path.join(base, store)
        if os.path.islink(folder) or not os.path.isdir(folder) or store not in on_disk(base):
            continue
        files, _others, too_many, _hidden = walk(Under(base, store), MAX_FIND_FILES)
        if too_many:
            raise Refused(f"{store}/ altında {MAX_FIND_FILES} dosyadan çok var; aranmadı (kişi eskileri arşivler)")
        for rel in files:
            full = Under(base, f"{store}/{rel}")
            if measured(full)[0] == wanted:      # a file over the byte cap has no hash here: it is not read
                hits.append((f"{store}/{rel}", full))
    if not hits:
        print("BULUNAMADI · bu bilgisayarda bu özetle belge yok; belge okunmaz, kişiye söylenir", file=out)
        return 1
    named = [hit for hit in hits if usable(hit[0])]      # the same bytes under a name that can be used, if any
    if not named:
        # the path could not be printed exactly, so it could not be used: the reader must not guess it
        print(f"RET · bulunan dosyanın adı kullanılamıyor: {shown(hits[0][0])}; kişi adını düzeltir", file=out)
        return 1
    relative, full = named[0]
    if not printable(full):
        # the folders above the exchange root are printed too: a name up there is data like any other
        print("RET · değişim kökünün yolu aynen yazdırılamıyor (gösterilemeyen karakter ya da sır biçimi); "
              "kişi klasör adını düzeltir", file=out)
        return 1
    print(f"BULUNDU · {relative}", file=out)
    print(f"yol: {full}", file=out)
    return 0


class Parser(argparse.ArgumentParser):
    """argparse repeats the argument it could not read, and a mistyped argument can be anything. This one names
    no value: the error is a usage error like the others."""

    def error(self, message):
        raise UsageError("komut ya da argüman okunamadı; `inbox.py --help` komutları gösterir")

    def _print_message(self, message, file=None):
        stream = file if file is not None else sys.stdout      # help; with no output stream there is nothing to do
        if message and stream is not None:
            stream.write(message)


def main(argv=None, out=None):
    out = out or sys.stdout
    parser = Parser(
        description="EES gelen kutusu: salt okunur (.ees/standards/inbox.md)",
        epilog="Çıkış kodu: 0 temiz · 1 geçmeyen var (satırlar nedenini yazar) · 2 ayar ya da kullanım hatası.")
    parser.add_argument("--paths", default=str(Path.home() / ".config" / "ees" / "paths"),
                        help="ayar dosyası (varsayılan ~/.config/ees/paths)")
    sub = parser.add_subparsers(dest="command", required=True)
    sub.add_parser("list", help="gelen kutusundaki paketler: YENİ ya da GÖRÜLDÜ")
    for name, text in (("check", "önce parmak izi, sonra her dosyanın sınıf satırı"),
                       ("scan", "denetimi geçen dosyalarda sır biçimi ve gövdede sıkı sınıf işareti")):
        sub.add_parser(name, help=text).add_argument("package", help="in/ altındaki paketin adı ya da own/<klasör>")
    verify = sub.add_parser("verify", help="dosya bu SHA-256 ile tutuyor mu")
    verify.add_argument("path", help="değişim köküne göreli yol: in/… ya da own/…")
    verify.add_argument("sha256", help="64 küçük harfli onaltılık hane")
    sub.add_parser("find", help="bu SHA-256'lı dosya in/ ya da own/ altında nerede"
                   ).add_argument("sha256", help="64 küçük harfli onaltılık hane")
    try:
        args = parser.parse_args(argv)
        records, root = read_config(args.paths)
        records_of(records)   # every command needs the two folders of the settings file, not only `list`
        detectors()   # every command prints names; none runs without the check for the shape of a secret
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
    except UsageError as error:
        print(f"KULLANIM · {error}", file=out)
        return 2
    except Refused as error:
        print(f"RET · {error}", file=out)
        return 1
    except (OSError, UnicodeError):
        print("RET · dosya sistemi hatası: okuma yarıda kaldı, sonuç geçersiz", file=out)
        return 1


def run(argv=None):
    """main() for the command line. A stream that cannot take the output (the reader went away, the disk is full) is
    not a crash: nothing more is written to it, no error text either, and the run ends 1 because its result was not
    delivered. With no output stream at all the run keeps its own code."""
    try:
        try:
            code = main(argv)
        except SystemExit as stop:      # --help prints and leaves this way; what it printed is flushed below
            code = stop.code if isinstance(stop.code, int) else 0
        if sys.stdout is not None:
            sys.stdout.flush()
    except OSError:
        try:      # what is still buffered must not be flushed into the same stream when the interpreter exits
            os.dup2(os.open(os.devnull, os.O_WRONLY), sys.stdout.fileno())
        except (OSError, ValueError, AttributeError):
            pass
        return 1
    return code


if __name__ == "__main__":
    for stream in (sys.stdout, sys.stderr):
        if hasattr(stream, "reconfigure"):
            stream.reconfigure(encoding="utf-8", errors="replace")
    sys.exit(run())
