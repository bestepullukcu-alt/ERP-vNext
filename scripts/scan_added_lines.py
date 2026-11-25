#!/usr/bin/env python3
"""Added-lines scan - a WARNING-ONLY check of what a pull request adds (the repository is public).

What it checks: secret shapes (tokens, keys, passwords in connection strings / URLs / quoted or unquoted assignments),
risky new file names
(.env, key / certificate, .log, .trx), personal folder paths (/Users/<name>/, /home/<name>/, C:\\Users\\<name>), e-mail
addresses outside an allow-list and - ONLY when a list of names is supplied from outside the repository - personal
names. It never blocks: the exit code is always 0.

    python3 scripts/scan_added_lines.py --base <sha> --head <sha> [--repo .] [--summary file.md] [--names-file <path>]

Names (optional): the environment variable EES_SCAN_NAMES (entries separated by newlines or commas) and / or
--names-file <path> (one or more entries per line, same separators). A names file inside the repository is refused
(the list must never be committed). Entries shorter than 3 letters / digits are ignored. Matching is on whole tokens,
case-insensitive, Turkish letters folded on both sides (ı/İ->i, ş->s, ğ->g, ü->u, ö->o, ç->c); a line is split into
tokens at every non-letter / non-digit character (., _, -, /, @, spaces ...), at camelCase boundaries and between
letters and digits, so `ad.soyad`, `ad_soyad`, `adSoyad`, an e-mail local part or a path segment are found, but a name
inside a longer word is not. A multi-word entry matches the same tokens in a row. A name finding shows only path, line
and a masked length - never the matched text, the list or its size - and is a warning in test files too. Without a list
the scan prints one line saying the name check did NOT run. Put full names, surnames and logins in the list; a short
entry that is also a common word will be noisy. A names file is refused when it lies in the --repo path, its top level,
the main working tree or ANY worktree of the repository, decided by file identity (st_dev, st_ino of each parent), so
letter case, symlinks and relative paths do not matter.

Scope: only what the pull request ADDS. `git diff --no-renames -U0 base...head` is read; the added lines and the names
of newly added files are scanned, never the content already on the base. One noise cut keeps moved CONTENT quiet
(--no-renames shows a move as delete + add): an added line whose exact text is also removed somewhere in the same diff
is not reported. File NAMES have no move cut: every added path (a rename included) gets the risky-name and person-name
checks. A file git calls binary and larger than 1 MB is not read as text (its name is still checked); the patch read
stops at 50 MB with one notice that the scan was cut short.

Output: GitHub annotations `::warning file=<path>,line=<n>::<Turkish message>` (or `::notice`) and a summary. With a
summary file (CI: GITHUB_STEP_SUMMARY) at most 10 annotations are printed and every finding goes to the summary; a local
run without one prints every finding. A finding carries ONLY the path, the line, the kind and a masked hint
("uzunluk 32"): the matched value is never printed, logged or written, not even partly. Exit code is ALWAYS 0: a git
failure (unreachable base, shallow clone), an internal error or a console that cannot encode the output never blocks -
the scan prints a warning that it could not run.

Kinds:
  secrets   private-key (PEM header), github-token, aws-key, slack-token, google-api-key, stripe-live-key,
            anthropic-key, jwt, conn-password (`Password=` / `Pwd=` in a connection string), url-credentials
            (`scheme://user:pass@`), secret-assignment (a quoted value of >= 8 chars assigned to a name containing
            secret / token / password / pwd / apikey), secret-assignment-bare (an UNQUOTED single token of >= 8 chars
            after `:` / `=` / `:=` / `=>` - YAML, Markdown, .env, key=value, --flag=value - for a name containing
            secret / token / password / passwd / passphrase / pwd / parola / şifre / api key / private key / access
            key (not a PowerShell $variable, not a file name, not a compound ending in ttl / url / name / id / policy
            ... - BARE_NAME_SUFFIXES); the value
            must look like a credential: a letter plus a digit or one of !@#$%^&*+=?~ (8-11 chars: a digit, a lower-case
            letter and an upper-case letter or such a symbol), no code characters, no member access, no placeholder /
            reference / path / URL / fingerprint / date / version / duration / hex colour / project id, no
            `code span` with an `=` - see bare_value(); a line that already
            has a quoted, connection-string or URL literal gets no second finding)
  files     env-file (.env, not .env.example/.sample/.template), key-file (*.pfx, *.p12, *.pem, *.key), log-file (*.log),
            trx-file (*.trx) - newly added files only (moves / renames included)
  person-name  a token sequence equal to an entry of the supplied names list (see "Names" above), in added lines and
            in added file names
  names     home-path (/Users/<name>/, /home/<name>/, C:\\Users\\<name> starting a token; user / runner / someone
            allowed), email-freemail, email (any domain outside the allow-list: *.test, *.invalid, *.example,
            *.localhost, *.local, example.*, noreply addresses, the product dev domains diten.com / diten.local)
Allow-list (noise): hex digests (40 / 64), identifier-shaped values (CamelCase, UPPER_SNAKE, dotted / kebab keys),
references (${, $(, {{, {name}, <...>, $VAR, %VAR%, Configuration[, Environment., process.env), prose (a value with spaces),
paths / plain URLs, masked values (***), placeholder words (pass, password, secret, changeme).
Vendored paths are skipped (wwwroot/lib/**, frontend/_Reference/**, wwwroot/assets/json/*).
Downgraded to notice: password / secret literals in appsettings*.Development.json on a line with a development / local
marker word (dev, local, localhost, test, sample, example, changeme, placeholder - whole words); password / secret
literals, home paths and e-mail addresses in a test location (a tests / test / fixtures directory, a path segment ending
in Tests or .Tests, a file named test_*.py, *Tests.cs, *.test.* or *.spec.*) - test fixtures use fake ones on purpose.
Decision: in test locations password-like literals (connection-string passwords, scheme://user:pass@, quoted and
unquoted secret assignments) stay notices, because tests are full of fake passwords, while provider-shaped keys (PEM,
GitHub, AWS, Slack, Google, Stripe, Anthropic, JWT) and person-name findings keep the warning level everywhere.
Decision (unquoted assignments): a word list ("password", "parola" ...) blocks harmless prose such as "parola
politikası", so the unquoted check reads the VALUE's shape; the price is that a letters-only password, a password
shaped like a project id (ABC-1234) and one holding a dot, quote, bracket, ';' or backslash are not caught (bare_value()
and bare_name_skipped() list every exclusion). Measured on every tracked text file at HEAD, not only on diffs.
Stdlib only. Tests: scripts/tests/test_scan_added_lines.py.
"""

from __future__ import annotations

import argparse
import os
import re
import subprocess
import sys
import unicodedata
from collections import Counter
from dataclasses import dataclass

WARNING = "warning"
NOTICE = "notice"
MAX_ANNOTATIONS = 10
MAX_SUMMARY_ROWS = 300

MESSAGES = {
    "private-key": "Özel anahtar başlığı (PEM)",
    "github-token": "GitHub erişim belirteci biçimi",
    "aws-key": "AWS erişim anahtarı biçimi",
    "slack-token": "Slack belirteci biçimi",
    "google-api-key": "Google API anahtarı biçimi",
    "stripe-live-key": "Stripe canlı anahtar biçimi",
    "anthropic-key": "Anthropic API anahtarı biçimi",
    "jwt": "JWT biçiminde belirteç",
    "conn-password": "Bağlantı dizesinde parola",
    "url-credentials": "URL içinde kullanıcı adı ve parola",
    "secret-assignment": "Gizli değer adına tırnaklı atama",
    "secret-assignment-bare": "Gizli değer adına tırnaksız atama",
    "env-file": "Yeni .env dosyası",
    "key-file": "Yeni anahtar / sertifika dosyası",
    "log-file": "Yeni .log dosyası",
    "trx-file": "Yeni .trx test sonuç dosyası",
    "home-path": "Mutlak ev dizini yolu (kişisel kullanıcı adı)",
    "email-freemail": "Ücretsiz posta sağlayıcısında e-posta adresi",
    "email": "İzin listesinde olmayan alan adında e-posta adresi",
    "person-name": "Kişi adı (depo dışından verilen listeden)",
}
NAME_KIND = "person-name"  # not a FAMILIES entry: its "pattern" is the supplied list (NameMatcher)

# ------------------------------------------------------------------------------------------------ pattern families
# Each family maps a kind to its regexes; group "v" (when present) is the value the allow-list and the length hint read.
# Tests switch a family off (empty list) to prove its test turns red (sabotage).
FAMILIES: dict[str, list[re.Pattern[str]]] = {
    "private-key": [re.compile(r"-----BEGIN (?:[A-Z0-9]+ )*PRIVATE KEY(?: BLOCK)?-----")],
    "github-token": [
        re.compile(r"(?<![A-Za-z0-9_])(?P<v>gh[pousr]_[A-Za-z0-9]{36,255})"),
        re.compile(r"(?<![A-Za-z0-9_])(?P<v>github_pat_[A-Za-z0-9_]{22,255})"),
    ],
    "aws-key": [re.compile(r"(?<![A-Za-z0-9])(?P<v>(?:AKIA|ASIA)[A-Z0-9]{16})(?![A-Za-z0-9])")],
    "slack-token": [re.compile(r"(?<![A-Za-z0-9])(?P<v>xox[abprs]-[A-Za-z0-9-]{10,255})")],
    "google-api-key": [re.compile(r"(?<![A-Za-z0-9])(?P<v>AIza[0-9A-Za-z_-]{35})")],
    "stripe-live-key": [re.compile(r"(?<![A-Za-z0-9])(?P<v>sk_live_[0-9A-Za-z]{10,255})")],
    "anthropic-key": [re.compile(r"(?<![A-Za-z0-9])(?P<v>sk-ant-[A-Za-z0-9_-]{20,255})")],
    "jwt": [re.compile(r"(?<![A-Za-z0-9_-])(?P<v>eyJ[A-Za-z0-9_-]{10,1024}\.[A-Za-z0-9_-]{10,2048}\.[A-Za-z0-9_-]{10,1024})")],
    # A connection string: `Password=` / `Pwd=` (no spaces) after a separator, on a line that has another `key=...;`.
    "conn-password": [re.compile(r"(?i)(?:^|[;\"'\s])(?:password|pwd)=(?P<v>[^;\"'\s]{1,256})")],
    "url-credentials": [
        re.compile(r"(?i)(?<![A-Za-z0-9+.-])[a-z][a-z0-9+.-]{1,20}://[^\s:/@\"'<>]{1,128}:(?P<v>[^\s/@\"'<>]{1,256})@")
    ],
    "secret-assignment": [
        re.compile(
            r"(?i)(?<![A-Za-z0-9])[\w.-]{0,64}(?:secret|token|passw(?:or)?d|pwd|api[_-]?key)[\w.-]{0,64}[\"']?"
            r"[ \t]{0,8}(?::=|=>|:|=)[ \t]{0,8}[@$]?(?P<q>[\"'])(?P<v>[^\"'\r\n]{8,512}?)(?P=q)"
        )
    ],
    # The unquoted twin: `name: value`, `name = value`, `NAME=value`, `- **Parola:** value`, `--password=value`. The
    # value is the WHOLE whitespace-free token after the separator, read by a lookahead capture (no backtracking into
    # it; a token holding a quote never matches), then judged by bare_value().
    "secret-assignment-bare": [
        re.compile(
            r"(?i)(?<![A-Za-z0-9])(?P<n>[\w.-]{0,64}(?:secret|token|passw(?:or)?d|passphrase|pwd|parola|[sş][iİı]fre"
            r"|api[ _-]?key|private[ _-]?key|access[ _-]?key)[\w.-]{0,64})[*\"'`]{0,2}[ \t]{0,8}(?::=|=>|:|=)\*{0,2}[ \t]{0,8}"
            r"(?=(?P<v>[^\s\"']{8,512}))(?P=v)(?!\S)"
        )
    ],
    "home-path": [
        re.compile(r"(?<![\w./-])/Users/(?P<v>[A-Za-z0-9_][A-Za-z0-9._-]{0,63})/"),
        re.compile(r"(?<![\w./-])/home/(?P<v>[A-Za-z0-9_][A-Za-z0-9._-]{0,63})/"),
        re.compile(r"(?<![\w./\\-])[A-Za-z]:(?:\\{1,2}|/)Users(?:\\{1,2}|/)(?P<v>[A-Za-z0-9_][A-Za-z0-9._-]{0,63})"),
    ],
    "email": [re.compile(r"(?<![\w.%+-])(?P<local>[A-Za-z0-9._%+-]{1,64})@(?P<v>(?:[A-Za-z0-9-]{1,63}\.){1,8}[A-Za-z]{2,24})(?![\w-])")],
    # Newly added files, by name.
    "env-file": [re.compile(r"(?i)(?:^|/)\.env(?:\.(?!(?:example|sample|template)$)[^/]+)?$")],
    "key-file": [re.compile(r"(?i)\.(?:pfx|p12|pem|key)$")],
    "log-file": [re.compile(r"(?i)\.log$")],
    "trx-file": [re.compile(r"(?i)\.trx$")],
}
FILE_KINDS = ("env-file", "key-file", "log-file", "trx-file")
# A connection-string line: some `key=value;` (bounded, so a long line without ";" stays linear).
CONN_GUARD = re.compile(r"\w=[^;]{0,256};")
MAX_LINE = 4096  # characters scanned per added line; the rest is cut and counted in the summary

SECRET_KINDS = ("private-key", "github-token", "aws-key", "slack-token", "google-api-key", "stripe-live-key",
                "anthropic-key", "jwt", "conn-password", "url-credentials", "secret-assignment",
                "secret-assignment-bare")
PROVIDER_KINDS = ("private-key", "github-token", "aws-key", "slack-token", "google-api-key", "stripe-live-key",
                  "anthropic-key", "jwt")
LITERAL_KINDS = ("conn-password", "url-credentials", "secret-assignment",  # downgradable password / secret literals
                 "secret-assignment-bare")
FIXTURE_KINDS = ("home-path", "email", "email-freemail")  # fake ones are deliberate test data: notice in test locations

ALLOWED_HOME_NAMES = {"user", "runner", "someone"}
FREEMAIL_LABELS = {"gmail", "googlemail", "outlook", "hotmail", "yahoo", "ymail", "icloud", "proton", "protonmail",
                   "aol", "gmx", "yandex", "zoho", "tutanota"}
FREEMAIL_DOMAINS = {"live.com", "msn.com", "me.com", "mac.com", "pm.me", "mail.ru", "mail.com"}
ALLOWED_EMAIL_TLDS = {"test", "invalid", "example", "localhost", "local"}
ALLOWED_EMAIL_DOMAINS = {"diten.com", "diten.local"}  # the product's dev domains (seed files)
FILE_EXTENSION_TLDS = {"png", "jpg", "jpeg", "gif", "svg", "webp", "ico", "js", "mjs", "css", "map", "json", "ts",
                       "cs", "md", "html", "txt", "xml", "woff", "woff2", "ttf", "min"}

HEX_DIGEST = re.compile(r"^(?:[0-9a-fA-F]{40}|[0-9a-fA-F]{64})$")
IDENTIFIER = re.compile(
    r"^(?:[A-Z][a-z]+(?:[A-Z][a-z]+)+"          # CamelCase
    r"|[a-z]+(?:[A-Z][a-z]+)+"                   # lowerCamel
    r"|[A-Z][A-Z0-9]*(?:_[A-Z0-9]+)+"            # UPPER_SNAKE
    r"|[A-Za-z]+(?:[.:][A-Za-z]+)+"              # dotted / colon keys (Jwt:Secret, auth.password.required)
    r"|[A-Za-z]+(?:[-_][A-Za-z]+)+)$"            # kebab / snake words, header names (X-Request-Id)
)
REFERENCE = re.compile(r"\$\{|\$\(|\{\{|\{[A-Za-z_][\w.]*\}|^<[^<>]+>$|^\$[A-Za-z_]\w*$|^%\w+%$|Configuration\[|Environment\.|process\.env"
                       r"|os\.environ|getenv")
PLACEHOLDER = re.compile(r"(?i)^(?:pass|password|passwd|pwd|secret|changeme)$")
MASKED = re.compile(r"^[*xX•.]+$")
PATH_OR_URL = re.compile(r"^(?:/|\./|\.\./|~/|https?://)")
DEV_SETTINGS = re.compile(r"(?i)(?:^|/)appsettings(?:\.[\w-]+)*\.development\.json$")
# Whole words only ("device", "latest", "locale" are not markers); a digit may follow (dev1).
DEV_MARKER = re.compile(r"(?i)(?<![a-z])(?:dev|development|local|localhost|test|testing|sample|example|changeme"
                        r"|placeholder)(?![a-z])")
SKIP_PATH = re.compile(r"(?:^|/)wwwroot/lib/|^frontend/_Reference/|(?:^|/)wwwroot/assets/json/[^/]+$")
# A test location: a tests / test / fixtures directory (scripts/tests/ included), a *.Tests / *.Test project, a segment
# ending in "Tests" (UnitTests/), a file test_*.py, *Tests.cs, *.test.* or *.spec.*. "Tests" is case-sensitive so that
# words like "contests/" are not test folders.
TEST_PATH = re.compile(
    r"(?i:(?:^|/)(?:tests?|fixtures)/|(?:^|/)[^/]+\.tests?/|(?:^|/)test_[^/]*\.py$|(?:^|/)[^/]+\.(?:test|spec)\.[^/]+$)"
    r"|(?:^|/)[^/]*Tests/|(?:^|/)[^/]*Tests\.cs$"
)
NOREPLY = re.compile(r"(?i)^(?:no-?reply|do-?not-?reply)(?:[+.].*)?$|noreply")

# secret-assignment-bare: a cheap line pre-check (a line without a secret-like name word skips the bare pattern) and the
# value rule of bare_value().
BARE_HINT = re.compile(r"(?i)secret|token|passw|passphrase|pwd|parola|[sş][iİı]fre|api[ _-]?key|private[ _-]?key|access[ _-]?key")
BARE_MIN = 8  # as the quoted kind: short development passwords (8-11) are the realistic leak
BARE_LONG = 12  # below this a value must also look mixed (bare_value)
BARE_HEX_COLOUR = re.compile(r"^#(?:[0-9a-fA-F]{3,4}|[0-9a-fA-F]{6}|[0-9a-fA-F]{8})$")
BARE_CODE = re.compile(r"[()\[\]{}<>;`\\]")  # calls, indexers, blocks, generics / tags, statements, escapes
# member access, optional chaining included: request.Password1, settings.SECRET_KEY, res?.concurrencyToken, a.json
BARE_MEMBER = re.compile(r"[A-Za-z_]\w*[?!]?\.[A-Za-z_$]")
BARE_FINGERPRINT = re.compile(r"(?i)^(?:sha-?(?:1|224|256|384|512)|sha3-\d{3}|md5|blake2[bs]?)[:=_-]")
BARE_REF_PREFIX = re.compile(r"(?i)^(?:\$\w+:|env:|vault:|kv:|keyvault:|ssm:|arn:|file:)")
BARE_PLACEHOLDER = re.compile(r"(?i)change[-_]?me|example|placeholder|dummy|redacted|your[-_]|x{4,}|\*{3,}|•{3,}")
BARE_PATH_SEGMENT = re.compile(r"[a-z0-9_.-]*|[A-Z]?[a-z]+")  # lower-case path parts or one plain word
BARE_STRONG_SYMBOLS = frozenset("!@#$%^&*+=?~")
BARE_DATE_LETTERS = frozenset("TZvV")  # 2026-11-25T10:00:00Z, v1.2.3: the only letters of a date / version
BARE_VERSION = re.compile(r"^v?\d+(?:\.\d+){1,3}(?:[-+][0-9A-Za-z]+(?:[.-][0-9A-Za-z]+)*)?$")  # 2.14.0-beta.1
_DUR = r"(?:P(?:\d+[YMWD])*(?:T(?:\d+(?:\.\d+)?[HMS])+)?|\d+(?:ms|[smhdw]))"
BARE_DURATION = re.compile(r"(?i)^" + _DUR + r"(?:[-+]" + _DUR + r")*$")  # ISO-8601 PT15M, PT15M-2h, 30s+5m
# This project's identifiers only (a generic word-number label such as Test-Kullanici-01 is a weak password shape and
# fires): an UPPER code of 2-5 letters, '-', 3-4 digits, optionally '-' + 1-3 UPPER letters + 1-2 digits, then any
# '-' / '_' + lower-case word or short-number parts (MOD-0188-FU02, MOD-0220-FU01-tests, BL-667, DCP-002); and the
# record code LETTERS-LETTERS-6 digits (MG-ORG-000042, RCS-001).
BARE_PROJECT_ID = re.compile(r"[A-Z]{2,5}-\d{3,4}(?:-[A-Z]{1,3}\d{1,2})?(?:[-_](?:[a-z]+|\d{1,4}))*"
                             r"|[A-Z]{2,5}-[A-Z]{2,5}-\d{6}")
# The name side: a PowerShell variable ($name, $script:name, $env:name) is not a literal assignment, and a name whose
# LAST part is one of these words names something about the secret, not the secret (token_ttl, secrets_commit,
# tokenUrl, password-policy); plural forms included.
BARE_PS_VARIABLE = re.compile(r"\$(?:\w+:)?$")
# A name that is a file name (PlatformServiceTokenValidator.cs:25=... is a file:line reference, not an assignment).
BARE_NAME_EXTENSIONS = FILE_EXTENSION_TLDS | {"py", "ps1", "psm1", "sh", "yml", "yaml", "tsv", "csv", "sql", "cshtml",
                                              "razor", "csproj", "props", "config", "toml", "ini", "resx", "env"}
BARE_NAME_SUFFIXES = frozenset({
    "ttl", "count", "expiry", "expires", "expiration", "lifetime", "timeout", "url", "uri", "name", "id", "type",
    "path", "file", "length", "size", "policy", "format", "header", "field", "endpoint", "scope", "lib", "commit",
    "version"})


@dataclass(frozen=True)
class Finding:
    path: str
    line: int  # 0 = the file itself (a newly added file's name)
    kind: str
    severity: str
    hint: str  # masked: a length or a fixed word, never a character of the value


class GitError(Exception):
    pass


# ------------------------------------------------------------------------------------------------------- git input
def git(repo: str, *args: str) -> bytes:
    result = subprocess.run(["git", "-C", repo, "-c", "core.quotePath=false", "-c", "core.attributesFile=" + os.devnull,
                             *args],
                            stdout=subprocess.PIPE, stderr=subprocess.PIPE, check=False)
    if result.returncode != 0:
        raise GitError(f"git {args[0]} çıkış kodu {result.returncode}")
    return result.stdout


def unquote_path(raw: str) -> str:
    """git's C-style quoted path ("a\\tb") -> text; an unquoted path is returned as is."""
    if not (len(raw) >= 2 and raw[0] == '"' and raw[-1] == '"'):
        return raw
    out = bytearray()
    body = raw[1:-1].encode("utf-8", "surrogateescape")
    i = 0
    simple = {ord("n"): 10, ord("t"): 9, ord("r"): 13, ord('"'): 34, ord("\\"): 92, ord("a"): 7, ord("b"): 8,
              ord("f"): 12, ord("v"): 11}
    while i < len(body):
        c = body[i]
        if c == 92 and i + 1 < len(body):
            n = body[i + 1]
            if i + 4 <= len(body) and all(48 <= x <= 55 for x in body[i + 1:i + 4]):
                out.append(int(body[i + 1:i + 4].decode(), 8))
                i += 4
                continue
            out.append(simple.get(n, n))
            i += 2
            continue
        out.append(c)
        i += 1
    return out.decode("utf-8", "replace")


HUNK = re.compile(r"^@@ -\d+(?:,(\d+))? \+(\d+)(?:,(\d+))? @@")


def parse_patch(text, skip: set[str] | frozenset = frozenset()) -> tuple[list[tuple[str, int, str]], set[str]]:
    """-U0 patch (a string, or an iterable of lines) -> (added lines [(path, line, text)], removed line texts). Hunk line
    counts decide where a hunk ends, so an added line that itself starts with '++' is never read as a file header.
    Lines of the paths in `skip` (large binary files) are not kept."""
    added: list[tuple[str, int, str]] = []
    removed: set[str] = set()
    path = None
    old_left = new_left = 0
    line_no = 0
    lines = text.split("\n") if isinstance(text, str) else text
    for raw in lines:
        if old_left > 0 or new_left > 0:
            if raw.startswith("+"):
                if path is not None and path not in skip:
                    added.append((path, line_no, raw[1:]))
                line_no += 1
                new_left -= 1
            elif raw.startswith("-"):
                if path not in skip:
                    removed.add(raw[1:].strip())
                old_left -= 1
            elif raw.startswith("\\"):
                pass
            else:  # context line (not expected with -U0) - keep counts honest
                old_left -= 1
                new_left -= 1
                line_no += 1
            continue
        if raw.startswith("+++ "):
            target = raw[4:].rstrip("\r")
            if target == "/dev/null":
                path = None
            else:
                target = unquote_path(target)
                path = target[2:] if target.startswith("b/") else target
            continue
        m = HUNK.match(raw)
        if m:
            old_left = int(m.group(1)) if m.group(1) is not None else 1
            line_no = int(m.group(2))
            new_left = int(m.group(3)) if m.group(3) is not None else 1
    return added, removed


def parse_raw(data: bytes) -> list[str]:
    """`git diff --raw -z --no-abbrev` -> EVERY newly added path, moved ones included: a file NAME is checked even when
    its content equals a deleted file's (a rename into `.env` or into a person's name is new). Only content has a move
    cut (drop_moved_lines)."""
    return [path for path, _ in raw_entries(data, "A")]


def raw_entries(data: bytes, status_wanted: str) -> list[tuple[str, str]]:
    """`git diff --raw -z --no-abbrev` -> [(path, new blob id)] of one status (A = added, M = modified ...)."""
    parts = data.split(b"\0")
    found: list[tuple[str, str]] = []
    i = 0
    while i + 1 < len(parts):
        meta = parts[i].decode("utf-8", "replace")
        if not meta.startswith(":"):
            i += 1
            continue
        fields = meta[1:].split()
        path = parts[i + 1].decode("utf-8", "replace")
        i += 2
        if len(fields) < 5:
            continue
        if fields[4][:1] == status_wanted:
            found.append((path, fields[3]))
    return found


# --text: a PR-added `.gitattributes` with -diff, or a NUL byte, must not turn added lines into "Binary files differ".
PATCH_ARGS = ("diff", "--no-renames", "--text", "--no-color", "--no-ext-diff", "--no-textconv", "-U0")
MAX_PATCH_BYTES = 50 * 1024 * 1024  # the patch read is cut here (memory); one notice says the scan was cut short
READ_CHUNK = 64 * 1024  # longest piece of one patch line kept in memory; the rest of a longer line is dropped
BINARY_SKIP_BYTES = 1024 * 1024  # a file git calls binary AND larger than this is not read as text


def large_binary_paths(repo: str, rng: str, raw: bytes) -> set[str]:
    """Paths `git diff --numstat` calls binary ('-' counts) whose new blob is larger than BINARY_SKIP_BYTES. A SMALL
    binary is still read with --text: a PR-added `-diff` attribute or a NUL byte must not hide a short added line."""
    numstat = git(repo, "diff", "--no-renames", "--numstat", "-z", rng, "--")
    binary = set()
    for entry in numstat.split(b"\0"):
        cols = entry.split(b"\t", 2)
        if len(cols) == 3 and cols[0] == b"-" and cols[1] == b"-":
            binary.add(cols[2].decode("utf-8", "replace"))
    if not binary:
        return set()
    blobs = [(p, b) for status in ("A", "M", "T") for p, b in raw_entries(raw, status) if p in binary]
    if not blobs:
        return set()
    proc = subprocess.run(["git", "-C", repo, "cat-file", "--batch-check=%(objectname) %(objectsize)"],
                          input="".join(b + "\n" for _, b in blobs).encode(), stdout=subprocess.PIPE,
                          stderr=subprocess.PIPE, check=False)
    sizes = {}
    for line in proc.stdout.decode("utf-8", "replace").splitlines():
        parts = line.split()
        if len(parts) == 2 and parts[1].isdigit():
            sizes[parts[0]] = int(parts[1])
    return {p for p, b in blobs if sizes.get(b, 0) > BINARY_SKIP_BYTES}


def read_patch_lines(stream, stats: dict):
    """Patch lines from a byte stream, decoded; a line longer than READ_CHUNK keeps only its start; reading stops at
    MAX_PATCH_BYTES (stats["patch_cut"] = True)."""
    total = 0
    while True:
        chunk = stream.readline(READ_CHUNK)
        if not chunk:
            return
        total += len(chunk)
        if not chunk.endswith(b"\n"):  # a very long line: drop the rest of it
            while True:
                more = stream.readline(READ_CHUNK)
                total += len(more)
                if not more or more.endswith(b"\n") or total > MAX_PATCH_BYTES:
                    break
        if total > MAX_PATCH_BYTES:
            stats["patch_cut"] = True
            return
        yield chunk.rstrip(b"\n").decode("utf-8", "replace")


def collect(repo: str, base: str, head: str, stats: dict | None = None) -> tuple[list[tuple[str, int, str]], list[str]]:
    """stats (optional) receives "patch_cut" (the MAX_PATCH_BYTES cap was hit) and "binary_skipped" (large binaries)."""
    stats = {} if stats is None else stats
    rng = f"{base}...{head}"
    raw = git(repo, "diff", "--no-renames", "--raw", "-z", "--no-abbrev", rng, "--")
    skip = large_binary_paths(repo, rng, raw)
    stats["binary_skipped"] = len(skip)
    cmd = ["git", "-C", repo, "-c", "core.quotePath=false", "-c", "core.attributesFile=" + os.devnull, *PATCH_ARGS,
           rng, "--"]
    proc = subprocess.Popen(cmd, stdout=subprocess.PIPE, stderr=subprocess.DEVNULL)
    try:
        added, removed = parse_patch(read_patch_lines(proc.stdout, stats), skip)
    finally:
        if stats.get("patch_cut"):
            proc.kill()
        proc.stdout.close()
        code = proc.wait()
    if code != 0 and not stats.get("patch_cut"):
        raise GitError(f"git diff çıkış kodu {code}")
    return drop_moved_lines(added, removed), parse_raw(raw)


def drop_moved_lines(added: list[tuple[str, int, str]], removed: set[str]) -> list[tuple[str, int, str]]:
    """Move cut (lines): an added line whose exact text is also removed in the same diff already existed."""
    return [(p, n, t) for p, n, t in added if t.strip() == "" or t.strip() not in removed]


# ------------------------------------------------------------------------------------------------- names (optional)
NAMES_ENV = "EES_SCAN_NAMES"
MIN_NAME_CHARS = 3
TURKISH_FOLD = str.maketrans({"ı": "i", "İ": "i", "I": "i", "ş": "s", "Ş": "s", "ğ": "g", "Ğ": "g", "ü": "u", "Ü": "u",
                              "ö": "o", "Ö": "o", "ç": "c", "Ç": "c"})
ALNUM_RUN = re.compile(r"[^\W_]+")  # letters / digits (Unicode); every other character splits


def fold(piece: str) -> str:
    """Case-insensitive, Turkish letters (and other combining accents) folded: 'Şükrü' and 'SUKRU' -> 'sukru'."""
    decomposed = unicodedata.normalize("NFKD", piece.translate(TURKISH_FOLD))
    return "".join(ch for ch in decomposed if not unicodedata.combining(ch)).casefold()


def split_camel(run: str) -> list[str]:
    """One letter / digit run -> its pieces at camelCase (adSoyad, XMLParser) and letter / digit boundaries."""
    pieces: list[str] = []
    start = 0
    for i in range(1, len(run)):
        prev, cur = run[i - 1], run[i]
        nxt = run[i + 1] if i + 1 < len(run) else ""
        if ((prev.islower() and cur.isupper()) or (prev.isdigit() != cur.isdigit())
                or (prev.isupper() and cur.isupper() and nxt.islower())):
            pieces.append(run[start:i])
            start = i
    pieces.append(run[start:])
    return pieces


def strip_marks(text: str) -> str:
    """Decompose and drop combining marks BEFORE tokenising: a stray U+0307 (what 'İ'.lower() leaves outside the Turkish
    locale) or another accent must not split a word into pieces."""
    return "".join(ch for ch in unicodedata.normalize("NFKD", text) if not unicodedata.combining(ch))


def name_tokens(text: str) -> list[tuple[str, int, int]]:
    """Text -> [(folded token, length, run number)] in order; pieces of one letter / digit run share a number."""
    out: list[tuple[str, int, int]] = []
    for run_no, run in enumerate(ALNUM_RUN.findall(strip_marks(text))):
        for piece in split_camel(run):
            out.append((fold(piece), len(piece), run_no))
    return out


MAX_JOIN = 6  # pieces of one run joined when comparing with an entry written as one word


class NameMatcher:
    """Whole-token matching of a names list. A multi-token entry ('Ad Soyad', 'ad.soyad') matches those tokens in a row;
    an entry also matches whole pieces of ONE identifier joined ('adSoyad', 'AdSoyad85' for 'Ad Soyad' or 'adsoyad').
    A match always starts and ends on a token boundary, so a name inside a longer word never matches."""

    def __init__(self, entries: list[tuple[str, ...]]) -> None:
        self._by_first: dict[str, list[tuple[str, ...]]] = {}
        self._joined: set[str] = set()
        for entry in entries:
            self._by_first.setdefault(entry[0], []).append(entry)
            self._joined.add("".join(entry))

    def find(self, text: str) -> int | None:
        """The original length of the first matched name in text, or None. Never returns the text itself."""
        tokens = name_tokens(text)
        words = [t for t, _, _ in tokens]
        for i, word in enumerate(words):
            for entry in self._by_first.get(word, ()):
                if tuple(words[i:i + len(entry)]) == entry:
                    return sum(n for _, n, _ in tokens[i:i + len(entry)])
            joined, length = "", 0
            for j in range(i, min(i + MAX_JOIN, len(tokens))):
                if tokens[j][2] != tokens[i][2]:
                    break
                joined += tokens[j][0]
                length += tokens[j][1]
                if joined in self._joined:
                    return length
        return None


def parse_names(raw: str) -> tuple[list[tuple[str, ...]], bool]:
    """Raw list text -> (entries as folded token tuples, whether any entry was ignored as too short)."""
    entries: list[tuple[str, ...]] = []
    short = False
    for item in re.split(r"[\n,]", raw):
        item = item.strip()
        if not item:
            continue
        tokens = tuple(t for t, _, _ in name_tokens(item))
        if sum(len(t) for t in tokens) < MIN_NAME_CHARS:
            short = True
            continue
        entries.append(tokens)
    return entries, short


def worktree_paths(repo: str) -> list[str]:
    """Every working tree of the repository (`git worktree list --porcelain`): the main one and all linked ones."""
    try:
        listing = git(repo, "worktree", "list", "--porcelain").decode("utf-8", "replace")
    except (GitError, OSError):
        return []
    return [line[len("worktree "):] for line in listing.splitlines() if line.startswith("worktree ")]


def repo_roots(repo: str) -> list[str]:
    """The --repo path, its top level, the main working tree (common-dir parent) and every worktree of the repository."""
    roots = {repo}
    for args in (("rev-parse", "--show-toplevel"), ("rev-parse", "--path-format=absolute", "--git-common-dir")):
        try:
            value = git(repo, *args).decode("utf-8", "replace").strip()
        except (GitError, OSError):
            continue
        if value:
            roots.add(os.path.dirname(os.path.realpath(value)) if args[-1] == "--git-common-dir" else value)
    roots.update(worktree_paths(repo))
    return sorted(roots)


def file_identity(path: str) -> tuple[int, int] | None:
    try:
        st = os.stat(path)
    except (OSError, ValueError):
        return None
    return st.st_dev, st.st_ino


def inside_any(path: str, roots: list[str]) -> bool:
    """Whether path is (in) one of roots, decided by FILE IDENTITY, not by spelling: each parent of the resolved path
    is compared by (st_dev, st_ino) with each root, so a different letter case on a case-insensitive file system, a
    symlink or a relative path cannot slip a file inside the repository past the check."""
    ids = {i for i in (file_identity(r) for r in roots) if i is not None}
    current = os.path.realpath(os.path.abspath(path))
    while True:
        if file_identity(current) in ids:
            return True
        parent = os.path.dirname(current)
        if parent == current:
            return False
        current = parent


def load_names(env_value: str | None, names_file: str | None, repo: str, out) -> NameMatcher | None:
    """The supplied list (environment and / or file outside the repository) -> a matcher, or None when no usable list.
    Messages never carry an entry, the list size or the file's path."""
    raw = env_value or ""
    if names_file:
        real = os.path.realpath(names_file)
        if inside_any(real, repo_roots(repo)):
            print("::warning title=added-lines-scan::Ad listesi dosyası deponun içinde: reddedildi ve okunmadı. "
                  "Listeyi depo dışında tutun (--names-file depo dışı bir yol olmalı).", file=out)
        else:
            try:
                with open(real, encoding="utf-8-sig") as fh:
                    raw += "\n" + fh.read()
            except (OSError, UnicodeError):
                print("::warning title=added-lines-scan::Ad listesi dosyası okunamadı.", file=out)
    entries, short = parse_names(raw)
    if short:
        print(f"::notice title=added-lines-scan::{MIN_NAME_CHARS} karakterden kısa ad girişleri yok sayıldı.", file=out)
    return NameMatcher(entries) if entries else None


NAMES_NOT_RUN = ("Kişi adı denetimi ÇALIŞMADI: kullanılabilir ad listesi verilmedi (EES_SCAN_NAMES ya da --names-file). "
                 "Yeşil sonuç 'kişi adı yok' demek değildir.")
NAMES_RAN = "Kişi adı denetimi çalıştı (liste depo dışından)."


# ----------------------------------------------------------------------------------------------------- the checks
def allowed_value(value: str) -> bool:
    v = value.strip()
    return (v == "" or bool(HEX_DIGEST.match(v)) or bool(IDENTIFIER.match(v)) or bool(REFERENCE.search(v))
            or bool(MASKED.match(v)) or bool(PLACEHOLDER.match(v)) or bool(PATH_OR_URL.match(v))
            or any(ch.isspace() for ch in v))


def bare_value(raw: str) -> str | None:
    """The value of an UNQUOTED secret assignment if it looks like a credential, else None.

    Rule: after cutting Markdown / prose wrapping (one trailing ',' or '.', a trailing '**', a `backtick` pair) the token
    has >= BARE_MIN (8) characters and
      - contains a letter AND (a digit OR one of ! @ # $ % ^ & * + = ? ~)  - plain words and sentences never fire;
      - does not start with = : > & * ! |  (a comparison `==`, a YAML anchor / alias / tag, a pipe);
      - is not allow-listed by allowed_value() (hex digests 40 / 64, identifier shapes, ${...} $(...) {{ }} <...> $VAR
        %VAR% Configuration[ Environment. process.env os.environ getenv, *** masks, placeholder words, leading / ./ ../
        ~/ http(s)://);
      - holds no code character ( ) [ ] { } < > ; ` \\ and no member access (request.Password1, res?.token2,
        file.json); is not a `code span` holding an '=' before another character (an expression; `abc==` padding stays);
      - is not a placeholder (changeme, example, placeholder, dummy, redacted, your-..., xxxx, ***, •••);
      - is not a URL (://), a labelled reference (env: vault: kv: keyvault: ssm: arn: file: or a PowerShell
        $scope: variable such as $env: / $script:), a labelled
        fingerprint (sha256: sha1- md5: ...), a lower-case relative path (config/secrets/prod2) or a date / version
        (its only letters T / Z / v), a version (2.14.0-beta.1), an ISO-8601 / short duration (PT15M, PT15M-2h, 30s) or
        a hex colour (#1a2b3c4d). A hex value has NO exemption, on purpose: after a secret name (password:, token:,
        api_key:) it fires under the normal 8-11 / 12+ conditions (weak passwords use only a-f too); a commit id is
        excused by its NAME (secrets_commit, token_id, ..._version - bare_name_skipped);
      - is not one of this project's identifiers (BARE_PROJECT_ID: MOD-0188-FU02, MOD-0220-FU01-tests, MG-ORG-000042);
        generic word-number labels (Test-Kullanici-01, Admin-2024) are NOT excluded: they are weak-password shapes;
      - when shorter than BARE_LONG (8-11 characters) also has a digit AND a lower-case letter AND (an upper-case letter
        OR one of the symbols above): the realistic short password (a capital, letters, digits, often a symbol) fires,
        while short ids and labels do not - MOD-0220, IDX10223: (a log error code), a lower-case label-01b, version12,
        v1.2.3-rc1, a short commit id. Measured: without this condition the root..HEAD history gave 6 such
        non-credential findings (one label, five log error codes); with it, 0.
    Deliberately missed: a value of letters only (no digit, no symbol), one holding a dot before a letter, a quote, a
    ';', a bracket or a backslash, one in parentheses in prose, one longer than 512 characters, one written on the line
    after its name; in 8-11 characters also one without an upper-case letter and without a symbol (abc12345). Not
    excluded (they fire): an unlabelled hex of 16+ digits or a UUID, a capitalised word plus a number (Version12).
    The name side (PowerShell variables, file names, non-secret compounds) is bare_name_skipped()."""
    v = raw
    if v[-1:] in (",", "."):
        v = v[:-1]
    if v.endswith("**"):
        v = v[:-2]
    code_span = len(v) >= 2 and v[0] == "`" and v[-1] == "`"
    if code_span:
        v = v[1:-1]
    if len(v) < BARE_MIN or v[0] in "=:>&*!|":
        return None
    if code_span and re.search(r"=[^=]", v):  # `a=b` in backticks is an expression / a command, not a value
        return None
    if (allowed_value(v) or BARE_CODE.search(v) or BARE_MEMBER.search(v) or BARE_PLACEHOLDER.search(v)
            or "://" in v or BARE_REF_PREFIX.match(v) or BARE_FINGERPRINT.match(v) or BARE_HEX_COLOUR.match(v)):
        return None
    if BARE_VERSION.match(v) or BARE_DURATION.match(v):
        return None
    if BARE_PROJECT_ID.fullmatch(v):
        return None
    if "/" in v and all(BARE_PATH_SEGMENT.fullmatch(seg) for seg in v.split("/")):
        return None
    letters = [ch for ch in v if ch.isalpha()]
    if not letters or (len(letters) <= 3 and all(ch in BARE_DATE_LETTERS for ch in letters)):
        return None
    digit = any(ch.isdigit() for ch in v)
    symbol = any(ch in BARE_STRONG_SYMBOLS for ch in v)
    if not (digit or symbol):
        return None
    if len(v) < BARE_LONG and not (digit and any(ch.islower() for ch in v)
                                   and (any(ch.isupper() for ch in v) or symbol)):
        return None
    return v


def bare_name_skipped(name: str, before: str) -> bool:
    """The name side of secret-assignment-bare: True for a PowerShell variable ($x / $script:x / $env:x - `before` is
    the text left of the name), for a file name (Name.cs, x.ps1) and for a compound whose last part is a BARE_NAME_SUFFIXES word (token_ttl, tokenUrl,
    secrets-commit). db_password, api_token, client_secret, secret_key, accessToken end in a secret word or 'key':
    they stay."""
    if BARE_PS_VARIABLE.search(before):
        return True
    dotted = name.rsplit(".", 1)
    if len(dotted) == 2 and dotted[0] and dotted[1].lower() in BARE_NAME_EXTENSIONS:
        return True
    parts = [p for p in re.split(r"[\s_.-]+", name) if p]
    if not parts:
        return False
    last = split_camel(parts[-1])[-1].lower()
    return last in BARE_NAME_SUFFIXES or (last.endswith("s") and last[:-1] in BARE_NAME_SUFFIXES)


def email_kind(local: str, domain: str) -> str | None:
    d = domain.lower().rstrip(".")
    labels = d.split(".")
    if labels[-1] in FILE_EXTENSION_TLDS:
        return None
    if NOREPLY.search(local) or any(NOREPLY.search(label) for label in labels) or labels[-1] in ALLOWED_EMAIL_TLDS or "example" in labels[:-1] \
            or d in ALLOWED_EMAIL_DOMAINS or any(d.endswith("." + a) for a in ALLOWED_EMAIL_DOMAINS):
        return None
    if d in FREEMAIL_DOMAINS or any(label in FREEMAIL_LABELS for label in labels[:-1]):
        return "email-freemail"
    return "email"


def is_test_path(path: str) -> bool:
    return bool(TEST_PATH.search(path))


def scan_line(path: str, line_no: int, text: str, names: NameMatcher | None = None) -> list[Finding]:
    found: dict[str, Finding] = {}
    dev_line = bool(DEV_SETTINGS.search(path)) and bool(DEV_MARKER.search(text))
    test_path = is_test_path(path)

    def add(kind: str, hint: str) -> None:
        if kind in found:
            return
        severity = WARNING
        if kind in LITERAL_KINDS and (dev_line or test_path):
            severity = NOTICE
        elif kind in FIXTURE_KINDS and test_path:
            severity = NOTICE
        found[kind] = Finding(path, line_no, kind, severity, hint)

    for kind in PROVIDER_KINDS:
        for rx in FAMILIES[kind]:
            m = rx.search(text)
            if m:
                value = m.group("v") if "v" in rx.groupindex else m.group(0)
                add(kind, f"uzunluk {len(value)}")
                break
    specific = bool(found)

    if not specific:
        if ";" in text and CONN_GUARD.search(text):
            for rx in FAMILIES["conn-password"]:
                for m in rx.finditer(text):
                    if not allowed_value(m.group("v")):
                        add("conn-password", f"uzunluk {len(m.group('v'))}")
                        break
        for rx in FAMILIES["url-credentials"]:
            for m in rx.finditer(text):
                if not allowed_value(m.group("v")):
                    add("url-credentials", f"uzunluk {len(m.group('v'))}")
                    break
        for rx in FAMILIES["secret-assignment"]:
            for m in rx.finditer(text):
                if not allowed_value(m.group("v")):
                    add("secret-assignment", f"uzunluk {len(m.group('v'))}")
                    break
        # One literal finding per line: a line already reported as a quoted / connection-string / URL literal (same
        # severity rules) gets no second, unquoted one.
        if not any(k in found for k in ("conn-password", "url-credentials", "secret-assignment")) \
                and BARE_HINT.search(text):
            for rx in FAMILIES["secret-assignment-bare"]:
                for m in rx.finditer(text):
                    if bare_name_skipped(m.group("n"), text[max(0, m.start() - 80):m.start()]):
                        continue
                    value = bare_value(m.group("v"))
                    if value is not None:
                        add("secret-assignment-bare", f"uzunluk {len(value)}")
                        break

    for rx in FAMILIES["home-path"]:
        for m in rx.finditer(text):
            if m.group("v").lower() not in ALLOWED_HOME_NAMES:
                add("home-path", f"kullanıcı adı uzunluğu {len(m.group('v'))}")
                break

    for rx in FAMILIES["email"]:
        for m in rx.finditer(text):
            kind = email_kind(m.group("local"), m.group("v"))
            if kind:
                add(kind, f"uzunluk {len(m.group(0))}")

    if names is not None:
        length = names.find(text)
        if length is not None:
            add(NAME_KIND, f"uzunluk {length}")  # a warning everywhere: a real name in a fixture is the case to catch
    return list(found.values())


def file_kind(path: str) -> str | None:
    for kind in FILE_KINDS:
        if any(rx.search(path) for rx in FAMILIES[kind]):
            return kind
    return None


def scan(added: list[tuple[str, int, str]], new_files: list[str], stats: dict | None = None,
         names: NameMatcher | None = None) -> list[Finding]:
    """stats (optional) receives "truncated": the added lines longer than MAX_LINE (only their start is scanned).
    names (optional): the supplied names list; also read against the names of newly added files."""
    findings: list[Finding] = []
    truncated = 0
    for path in new_files:
        if SKIP_PATH.search(path):
            continue
        kind = file_kind(path)
        if kind:
            findings.append(Finding(path, 0, kind, WARNING, "dosya adı"))
        if names is not None and names.find(path) is not None:
            findings.append(Finding(path, 0, NAME_KIND, WARNING, "dosya adı"))
    for path, line_no, text in added:
        if SKIP_PATH.search(path):
            continue
        if len(text) > MAX_LINE:
            truncated += 1
            text = text[:MAX_LINE]
        findings.extend(scan_line(path, line_no, text, names))
    if stats is not None:
        stats["truncated"] = truncated
    return findings


# ---------------------------------------------------------------------------------------------------------- output
CONTROL = re.compile(r"[\x00-\x1f\x7f]")


def clean_path(path: str) -> str:
    return CONTROL.sub("", path)


def md_path(path: str) -> str:
    """A path as Markdown table text: control characters dropped, backslashes / backticks / pipes escaped."""
    return clean_path(path).replace("\\", "\\\\").replace("`", "\\`").replace("|", "\\|")


def esc_data(s: str) -> str:
    return s.replace("%", "%25").replace("\r", "%0D").replace("\n", "%0A")


def esc_prop(s: str) -> str:
    return esc_data(s).replace(":", "%3A").replace(",", "%2C")


def annotation(f: Finding) -> str:
    where = f"file={esc_prop(clean_path(f.path))}" + (f",line={f.line}" if f.line > 0 else "")
    msg = f"[{f.kind}] {MESSAGES[f.kind]} ({f.hint}). Değer gösterilmez; gerçekse silin, anahtarsa iptal edip yenileyin."
    return f"::{f.severity} {where},title=added-lines-scan::{esc_data(msg)}"


PATCH_CUT = ("Tarama yarıda kesildi: değişiklik metni {mb} MB sınırını aştı; sınırdan sonraki eklenen satırlar "
             "taranmadı.")


def report(findings: list[Finding], out, summary_path: str | None, truncated: int = 0, names_ran: bool = False,
           patch_cut: bool = False, binary_skipped: int = 0) -> None:
    """With a summary file (CI) at most MAX_ANNOTATIONS annotations, the rest in the summary; without one (a local
    run) every finding is printed, masked."""
    names_line = NAMES_RAN if names_ran else NAMES_NOT_RUN
    print(f"::notice title=added-lines-scan::{names_line}", file=out)
    if patch_cut:
        print("::notice title=added-lines-scan::" + PATCH_CUT.format(mb=MAX_PATCH_BYTES // (1024 * 1024)), file=out)
    shown = findings[:MAX_ANNOTATIONS] if summary_path else findings
    for f in shown:
        print(annotation(f), file=out)
    if len(findings) > len(shown):
        print(f"::notice title=added-lines-scan::{len(findings) - MAX_ANNOTATIONS} bulgu daha var; tamamı iş adımı "
              "özetinde (step summary).", file=out)
    warnings = sum(1 for f in findings if f.severity == WARNING)
    notices = len(findings) - warnings
    kinds = Counter(f.kind for f in findings)
    by_kind = ", ".join(f"{k}={n}" for k, n in sorted(kinds.items())) or "-"
    cut = f" {truncated} satır kısaltıldı (ilk {MAX_LINE} karakter tarandı)." if truncated else ""
    if binary_skipped:
        cut += (f" {binary_skipped} büyük ikili dosyanın içeriği okunmadı "
                f"({BINARY_SKIP_BYTES // (1024 * 1024)} MB üstü; adları denetlendi).")
    print(f"added-lines-scan: {warnings} uyarı, {notices} not (yalnız eklenen satırlar; engellemez). Türler: {by_kind}."
          + cut, file=out)
    if summary_path:
        try:
            with open(summary_path, "a", encoding="utf-8") as fh:
                fh.write(f"### added-lines-scan\n\n{warnings} uyarı, {notices} not — yalnız eklenen satırlar, "
                         "uyarı amaçlı; değerler gösterilmez." + cut + "\n\n" + names_line + "\n\n")
                if findings:
                    fh.write("| Tür | Sayı |\n|---|---|\n")
                    for k, n in sorted(kinds.items()):
                        fh.write(f"| {k} | {n} |\n")
                    fh.write("\n| Dosya | Satır | Tür | Düzey | İpucu |\n|---|---|---|---|---|\n")
                    for f in findings[:MAX_SUMMARY_ROWS]:
                        fh.write(f"| {md_path(f.path)} | {f.line or '-'} | {f.kind} | {f.severity} | {f.hint} |\n")
                    if len(findings) > MAX_SUMMARY_ROWS:
                        fh.write(f"\n… {len(findings) - MAX_SUMMARY_ROWS} satır daha.\n")
        except OSError:
            print("::warning title=added-lines-scan::Özet dosyası yazılamadı.", file=out)


class QuietParser(argparse.ArgumentParser):
    """A usage error must not echo the arguments (a path may carry a name): exit 2 without printing them."""

    def error(self, message: str):  # noqa: ARG002 - the message quotes argv
        raise SystemExit(2)


def main(argv: list[str] | None = None, out=None, env=None) -> int:
    out = out or sys.stdout
    env = os.environ if env is None else env
    parser = QuietParser(
        description="WARNING-ONLY scan of the lines (and new file names) a pull request adds: secret shapes, risky file "
                    "names, personal folder paths, e-mail addresses and - only when a names list is supplied from "
                    f"outside the repository ({NAMES_ENV} or --names-file) - personal names. Always exits 0. "
                    "In test locations password-like literals (connection-string passwords, scheme://user:pass@, quoted "
                    "and unquoted secret assignments) are notices, while provider-shaped keys (PEM, GitHub, AWS, Slack, "
                    "Google, Stripe, Anthropic, JWT) stay warnings everywhere. "
                    "Put full names, surnames and logins in the names list; a short entry that is also a common word "
                    "will be noisy.")
    parser.add_argument("--base", required=True, help="base commit (the diff is base...head)")
    parser.add_argument("--head", required=True, help="head commit")
    parser.add_argument("--repo", default=".", help="repository path (default: .)")
    parser.add_argument("--summary", default=env.get("GITHUB_STEP_SUMMARY"), help="Markdown summary file to append to")
    parser.add_argument("--names-file", default=None,
                        help=f"names list OUTSIDE the repository (newline / comma separated); adds to ${NAMES_ENV}")
    try:
        args = parser.parse_args(argv)
    except SystemExit as exc:  # a usage error (or --help) must not block either
        if exc.code not in (0, None):
            print("::warning title=added-lines-scan::Tarama çalışamadı (geçersiz argüman); engellenmez.", file=out)
        return 0
    try:
        if not args.base or not args.head or args.base.startswith("-") or args.head.startswith("-"):
            raise GitError("geçersiz --base / --head")
        names = load_names(env.get(NAMES_ENV), args.names_file, args.repo, out)
        stats: dict = {}
        added, new_files = collect(args.repo, args.base, args.head, stats)
        findings = scan(added, new_files, stats, names)
        report(findings, out, args.summary, stats.get("truncated", 0), names_ran=names is not None,
               patch_cut=bool(stats.get("patch_cut")), binary_skipped=stats.get("binary_skipped", 0))
    except GitError as exc:
        safe_print(f"::warning title=added-lines-scan::Tarama çalışamadı ({exc}); bu PR denetlenmedi, engellenmez.", out)
    except Exception as exc:  # noqa: BLE001 - never block a pull request
        safe_print(f"::warning title=added-lines-scan::Tarama çalışamadı (iç hata: {type(exc).__name__}); engellenmez.",
                   out)
    return 0


def safe_print(text: str, out) -> None:
    """A last-resort message that cannot raise (a console that cannot encode it gets an escaped copy, or nothing)."""
    try:
        print(text, file=out)
    except Exception:  # noqa: BLE001
        try:
            print(text.encode("ascii", "backslashreplace").decode("ascii"), file=out)
        except Exception:  # noqa: BLE001
            pass


def safe_streams() -> None:
    """stdout / stderr that cannot fail on a character the console encoding lacks (PYTHONIOENCODING=ascii, cp1252)."""
    for stream in (sys.stdout, sys.stderr):
        try:
            stream.reconfigure(errors="backslashreplace")
        except Exception:  # noqa: BLE001 - not a TextIOWrapper: leave it
            pass


def run_cli() -> int:
    """The command line: never a non-zero exit, whatever happens (the handler does not re-raise)."""
    try:
        safe_streams()
        main()
    except BaseException:  # noqa: BLE001 - SystemExit / KeyboardInterrupt included: this check never blocks
        pass
    return 0


if __name__ == "__main__":
    sys.exit(run_cli())
