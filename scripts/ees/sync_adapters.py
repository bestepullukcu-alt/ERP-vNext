#!/usr/bin/env python3
"""
Generate tool adapters (Claude Code, Codex, Antigravity) from their sources in .antigravity/ (old) and .ees/ (new).

    python3 scripts/ees/sync_adapters.py           # write every adapter listed in .ees/adapters.json
    python3 scripts/ees/sync_adapters.py --check   # write nothing; exit 1 if any adapter differs from its source

Rules this script enforces (İ5-A pilot):
- The sources (.antigravity/ and .ees/) stay the only place a human edits. Every adapter carries a visible "generated" line with the
  source path and the source hash; editing an adapter by hand is drift and fails --check.
- Only what adapters.json lists may live in the managed adapter folders. Any other file there fails --check, so no
  agent, skill or rule enters a tool's automatic discovery without passing through the manifest.
- An agent source may only name skills that exist under one of the manifest's skill_roots (default
  .antigravity/skills/; the 4/4 missing-skill case on security-agent must not come back).
- Output is LF and UTF-8 on every platform; --check compares after turning CRLF into LF, so a Windows checkout
  with core.autocrlf=true is not drift. No symlinks are used anywhere.
- İ5-B: the "Çekirdek" block of AGENTS.md (between <!-- core:start --> and <!-- core:end -->) is copied to
  .claude/rules/agents-core.md, so Claude Code loads the binding rules without importing all of AGENTS.md.
  The manifest's instruction_budget also fails --check when AGENTS.md exceeds its byte limit (Antigravity truncates
  at 24000), loses a § heading or a core rule, when CLAUDE.md imports AGENTS.md, or when a listed file has a dead link.
- İ5B-FIX-03 (v4 audits, V4A-F1 / V4B-B5): a link is any inline link (also with a title or in angle brackets) or
  reference definition; an import is any '@path' outside code naming the forbidden file (also '@./AGENTS.md' or in a
  sentence); a core rule only inside an HTML comment is lost; a budget problem stops the write before any file is
  written.
- İ5B-FIX-04 (v5 quality review 4): headings and sections are read from the visible text — HTML comments removed, an
  unclosed '<!--' hiding everything after it, fenced code not read as headings — so a heading kept only inside a
  comment or a code block is lost; a required section
  ('required_sections') must appear once as a level-2 heading outside code, with at least one visible content line
  and each of its anchor sentences verbatim. Anchors are a meaningful minimum, not a guarantee of the whole text
  (that would be hash pinning); an emptied, padded or commented-out AGENTS-REFERENCE.md fails --check.
- İ5B-FIX-05 (Codex): a core rule (required_text) is read from the same visible text outside fenced code — a rule kept
  only inside a code block is an example, not a rule; inline code spans inside a rule stay readable.
- İ5B-FIX-06 (v6 audit F5): a core rule counts only on a numbered rule line at column 0 ('7. **…'), the binding place
  of the core block — an indented code block (spaces or a tab), a blockquote, a table or prose does not hold a rule —
  and the core block holds no raw HTML tag outside inline code (Codex: <pre>, <script>, <div hidden> around the
  numbered lines passed); the whole block is checked, not only the rule lines. An inline code span stays inside its
  line: a span across lines (Codex: every rule inside one double-backtick span passed) is refused.
- İ5B-FIX-07 (v7 audit): the text before core:start holds no raw HTML either (a <pre> opened there and closed after
  core:end wrapped the whole block); after the core the document is free. A required text inside a larger inline code
  span on its rule line is lost (every rule body inside one five-backtick span passed); a short code term that is the
  span itself (`TenantId`) still counts.
- İ5B-FIX-09 (v8 audit): raw HTML is read as the CommonMark opener class (an open or closing tag, a comment, a
  declaration, CDATA, a processing instruction) — '<![CDATA[' and '<?' before core:start wrapped the core too; the
  short-term exception holds only for one token without whitespace, not for a phrase that is a span of its own.
- İ5B-FIX-10 (C8 audits): a required text counts only in visible text — not in a link's destination or title, an image
  or a rule line that is a reference definition, and a rule line with link syntax the check cannot read (deeper
  nesting) proves none ("not verified"); an escaped '<' and a URI or e-mail autolink are not raw HTML (the common
  forms, not a full CommonMark parser).
- İ5B-FIX-11 (C9 follow-up): the rule list has one shape — every numbered rule line at its real position in the core, one
  consecutive block numbered 1..N after a blank line, or CORE-SHAPE and no required text is verified; an unescaped image
  opener left after the known links and images makes a rule line 'not verified' (a reference image hides its alt text).
- İ5B-FIX-12 (C10 audits): the shape is measured on the source's physical lines (the line before rule 1 really blank, so
  core:start inside or right after a title opener is refused); one range / escape rule for links and images — a '!'
  after an odd number of backslashes is text, and the link after it keeps its visible label.
- İ5B-FIX-13 (C11 follow-up): core:start stands alone on its line, and nothing is open at the end of that line, read on
  the whole source by one small scanner (open_context; the shared fence grammar; comments and inline code tracked) —
  a fence opened before the marker made the rules a code example; outside_code's own policy for imports is unchanged.
- İ5B-FIX-14 (C12 follow-up): the same scanner masks comments in place for the heading / section reader (its own fence
  grammar), the comment diagnosis, the core's view and the text before it — a literal '<!--' in a code example no
  longer swallows what follows, and a comment between two '#' no longer makes a heading.
- İ5B-FIX-15 (C13 audits): raw HTML around a required heading, section or anchor hides it — an HTML block ends at its
  own end condition (a blank line for a '<div>' block), an element at its own closing tag, and a tag the reader cannot
  read hides the rest of the file ('not verified'). Unrelated closed HTML, HTML in code, escaped '<' and autolinks stay
  allowed. Not an HTML engine: any text inside an element is not evidence.
- İ5B-FIX-16 (C14 audits): one context for comments, code and HTML — one inline lexer (an escape, then a backtick run
  and its pair of the same length, across line ends in its paragraph) for every reader, rule lines and CORE-SPAN
  included; HTML blocks read raw, paragraphs as Markdown; a raw-text element ends at its own real closing tag, and an
  outer element's closing tag inside it does not count; an inline '<!--' is a comment only when it closes in its
  paragraph. What the reader cannot read (a span past a block quote or list line, an element never closed) is 'not
  verified', never counted.
- İ5B-FIX-17 (C15 audits): a tag ends outside its quoted values, and a closing tag that would close an open element
  needs a proven plain paragraph line or an HTML block — not indented code, an unproven container, link metadata or
  link syntax the check cannot read ('not verified').
- İ5B-FIX-18 (C16 audits): a closing tag in a paragraph has CommonMark's form — no attribute, no slash, ASCII spaces
  or tabs and at most one line end; '</div x>' there is text. The closing arm of an HTML block's start line takes the
  same ASCII whitespace; openers are unchanged.
- İ5B-FIX-19 (C17 audits): in an HTML block a closing tag's name ends only at TAB, LF, FF, SPACE, '/' or '>' (HTML's
  tokenizer); '</div' followed by NBSP, VT or U+3000 is not a closing div. And whether a line starts an HTML block is
  CommonMark's own test: after a type-1 or type-6 name only SPACE, TAB, '>', '/>' or the line end; a type-7 line a
  complete open or closing tag in CommonMark's grammar, then only SPACE or TAB; an opening tag not pre / script /
  style / textarea.

- EES-BAGLAMA-01 (2026-11-16, EES owner approval in the lane-cards chat): the manifest lives in .ees/adapters.json. Three
  new manifest features, each a no-op for an item that does not use it:
  (1) "compose": a list of files (the EES role cards) placed before the source body, in order; the generated line names
      every part ("a + b + c") and the source hash covers all of them, so a card change is drift in every adapter that
      carries it;
  (2) tier: an agent source whose frontmatter says 'tier: top | standard | light' gets the tool's model fields from the
      manifest's tier_map[tool][tier]; a target that also writes those fields itself, or an unknown tier, is an
      error; a tool with no tier_map entry gets no model field (Codex and Gemini mappings are not verified yet);
  (3) instruction_budget 'max_lines': a listed file with more lines (LF, after CRLF→LF) than its limit fails --check.
  Codex round 1 (2026-11-16): validate_manifest, before any write, refuses a non-canonical source / compose / target path,
  an .ees/ item generated to a place every session loads or calls by itself (.claude/rules, .agents/rules, AGENTS.md,
  CLAUDE.md, an .agents/skills skill), a pilot entry point without the 'ees-' prefix in id, name and path, and a name used
  twice for one tool and kind; an EES frontmatter key (tier, card) is exact or an error, never silently skipped; a
  target with a tier source may not write any model field itself, mapped tool or not. Codex round 2 (blind check 3):
  the skills rules follow the target path, not the item's kind (kind is an allow-list); a source path through a symbolic
  link is refused; a quoted EES key is an error; the prefix is read on the entry's own file or folder name; one name per
  tool family ('codex+antigravity' counts as codex too); no adapter may be named CLAUDE.md or AGENTS.md at any depth.
  Codex round 2 (structural): validate_outputs checks the planned outputs themselves before the first write, in --check
  too — the real resolved path (no symbolic link in the target or its parents, inside the repository and the managed
  folders, forbidden places judged after resolution), the generated name (read back from the frontmatter or TOML), and
  the generated model fields against the tier; a target may not carry the field set its format does not use; an EES
  frontmatter key mentioned anywhere in any form other than the one exact line is an error.
  Blind check 4: every generated header line must be understood (a line the reader cannot read is an error, never
  skipped); header keys are plain names and values carry no line break or control character; paths are ASCII; the
  managed folders and the tool labels are fixed in this file (a tool writes only under its own folder); a source or a
  target that is a hard link, a source with a byte order mark and a target that is a directory are refused; one name
  per tool whatever the kind; stray files are found before the first write; each file is written to a temporary name
  and moved into place (a fresh, exclusive temporary name; '.sync-tmp' targets are reserved). Re-check: names and
  header keys are compared without letter case; 'profile' and any 'model*' key count as model fields.
  A boolean frontmatter value is written as YAML true / false (Claude Code's disable-model-invocation). A source that
  says 'card: <name>' must be composed with .ees/cards/<name>.md last, so the frontmatter and the manifest cannot disagree.
- EES rebuild (2026-11-18, owner approval "Evet, düzelt"): the script moved from .antigravity/scripts/ to scripts/ees/, so
  REGENERATE and the generated header of every adapter changed once; the EES names are English (cards in .ees/cards/,
  frontmatter keys 'card' and 'tier', tiers 'top', 'standard', 'light', tier map in .ees/standards/model-tiers.md). Every
  rule above is unchanged.
- EES rebuild, review round 3: a generated file is never an input. EES origin was read on the written source and compose
  paths only, so a generated EES copy used as a source (.claude/skills/ees-ct/SKILL.md -> .claude/rules/relay.md) carried
  the cards into an auto-loaded rule, past the 'ees-' prefix and disable-model-invocation. Now a source or compose path
  that lies in a managed folder is refused (every target lies in one, so a target is covered) (in lower case, on the one canonical spelling) by
  validate_manifest, the same on the resolved path by validate_outputs, and an input that holds a generated header line
  (a plain copy of a generated file) is refused when it is read.
- EES rebuild, review rounds 4 and 5 (P1): no text under .ees/ — no source and no generated EES copy — reaches a file a
  session loads or calls by itself, by import either. check_imports starts from every such file (an AGENTS.md, CLAUDE.md
  or CLAUDE.local.md in any folder; everything in .claude/rules/, .agents/rules/, .agents/skills/; a .claude/skills/
  SKILL.md unless it is an 'ees-' skill with disable-model-invocation: true), on disk and in the planned outputs, and
  follows every import outside code to any depth (cycles stopped). An import is the memory docs' form: '@' not after a
  word character, the path up to the first space without a backslash before it. It is refused when a path segment is
  '.ees' in any letter case, or when the path — from the importing file's folder (the docs' rule) or from the repository
  root (cautious), after './', '//', '..' and symbolic links — reaches .ees/ or a file whose generated header names an
  .ees/ source. The check reads no manifest list, so taking CLAUDE.md off instruction_budget does not switch it off. A
  path written with trailing punctuation is tried with and without it. Not followed: a file outside the repository
  ('~/', an absolute path elsewhere); there only an '.ees' segment is refused. A code span across lines is not treated
  as code (the docs do not say how such a span is read), so an import inside one is refused — the cautious side. Every
  input, the extract=core one too, goes through input_text, so a plain copy of a generated file is never a source.
- EES rebuild, blind review after round 5: the scan reads the whole text — no code span, fence, indented block,
  comment or quote hides an import any more (the reader's code grammar differed from CommonMark's and hid real
  imports); this is knowingly strict: an example import of an .ees/ path in code is refused too, write the path
  without '@'. A start file is refused when its real path is under .ees/ or its text is a generated EES copy (a symbolic
  link or a plain copy). Start files are found at any depth: an instruction file by name (AGENTS.md, AGENTS.override.md,
  CLAUDE.md, CLAUDE.local.md), anything in a .claude/rules/, .claude/commands/, .agents/rules/ or .agents/skills/
  folder, and every SKILL.md in a .claude/skills/ folder except the repository's own 'ees-' skill that only a person
  calls. A relative import is read from the importing file's folder as written and as resolved (a symbolic link), and
  from the repository root. '~' is expanded; a file outside the repository is followed too; an unreadable file is an error (exit 2). An
  EES skill's skill folder carries the 'ees-' prefix. The two cards keep a floor fixed here (CARD_FLOORS): the
  manifest may only tighten it; lines are counted with splitlines (a lone CR ends a line too).
- EES rebuild, blind review after round 6: the walk follows linked folders inside the repository (a link back to a
  folder above it is not followed twice); only ROOT/.claude/worktrees is skipped (other checkouts), and .git folders.
  A start file that is a hard link is refused (none exists in a checkout); an import path no file can have (NUL) or a
  folder that cannot be read is an error (exit 2). Every generated header in a file is read, not the first one; a
  manifest path holds no backtick and a manifest value no generated header phrase; an EES target is refused wherever
  loads_by_itself says a session loads it (nested start folders too); a budget limit is an integer (NaN, text, null
  and true / false are errors).
- Second-tool review, round 5: every character of the trailing-punctuation set an import path is also tried
  without is guarded by a test of its own; an import with a '#anchor' is also tried without the anchor. A file is visited once per (resolved folder it was reached from, real
  path), not once per real path, so a file linked into two folders is read in each folder's context; the walk still
  ends on import cycles, through links too. Its limit: two folders that resolve to the same real folder count as one,
  so a relative '..' after a linked folder is read from the first of them only.
  Known limit: EES text copied by hand into another source, without the generated header line, cannot be told apart by
  path or import; it is left to human review of the manifest and the sources.

Standard library only. Exit codes: 0 = in sync, 1 = drift, 2 = manifest or source error.
"""
from __future__ import annotations

import argparse
import tempfile
import bisect
import hashlib
import json
import os
import posixpath
import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]   # scripts/ees/sync_adapters.py -> the repository root
MANIFEST = ".ees/adapters.json"
SCRIPT = "scripts/ees/sync_adapters.py"
REGENERATE = f"python3 {SCRIPT}"            # printed into every generated copy's header
ANTIGRAVITY_TRIGGERS = {"always_on", "model_decision", "glob", "manual"}
TIERS = ("top", "standard", "light")
CARDS_DIR = ".ees/cards"                     # a source's 'card: <name>' is .ees/cards/<name>.md
SKILL_ROOTS = [".antigravity/skills"]   # load_manifest replaces it with the manifest's skill_roots
TIER_MAP: dict = {}                     # load_manifest replaces it with the manifest's tier_map
# EES-BAGLAMA-01 (Codex round 1): the pilot boundary is checked by validate_manifest before anything is written.
PILOT_PREFIX = "ees-"
KINDS = ("core-block", "agent", "skill", "rule")
# blind check 4: the managed folders and the tool labels are fixed here, not read from the manifest alone
MANAGED_DIRS = (".claude/agents", ".claude/skills", ".claude/rules", ".codex/agents", ".agents/skills", ".agents/rules")
TOOL_PREFIXES = {"claude-code": (".claude/",), "codex": (".codex/agents/",), "codex+antigravity": (".agents/skills/",),
                 "antigravity": (".agents/rules/",)}
HEADER_KEY = re.compile(r"[A-Za-z_][A-Za-z0-9_-]*")
CONTROL_CHARS = re.compile(r"[\x00-\x1f\x7f\u2028\u2029\ufeff]")
AUTO_LOADED_FILES = ("agents.md", "claude.md")                 # compared in lower case (case-insensitive file systems)
GENERATED_MARK = "> **Üretilmiş kopya — elle düzenlemeyin.** Kaynak: `"   # generated_line's start, in every adapter
GENERATED_PHRASE = "Üretilmiş kopya"   # no manifest value may carry it (a fake header in a description)
MODEL_KEYS = frozenset({"model", "effort", "model_reasoning_effort", "reasoning_effort", "model_provider", "profile"})


def is_model_key(key: str) -> bool:
    """Blind check 4, re-check: any key that can choose a model — the listed ones, and any key starting with 'model'."""
    low = key.lower()
    return low in MODEL_KEYS or low.startswith("model")


class ConfigError(Exception):
    pass


def rel(path: str) -> Path:
    return ROOT.joinpath(*path.split("/"))


def read_text(path: str) -> str:
    p = rel(path)
    # Codex round 2 (Y2): "No symlinks are used anywhere" is now enforced — a link in any part of a source path could
    # carry an .ees card into an old source's name and past the pilot boundary
    probe = ROOT
    for part in path.split("/"):
        probe = probe / part
        if probe.is_symlink():
            raise ConfigError(f"source path {path} goes through a symbolic link ({probe.relative_to(ROOT).as_posix()})")
    if not p.is_file():
        raise ConfigError(f"source not found: {path}")
    if p.stat().st_nlink > 1:
        raise ConfigError(f"source {path} is a hard link (another name for the same file)")
    text = p.read_text(encoding="utf-8")
    if text.startswith("\ufeff"):
        raise ConfigError(f"source {path} starts with a byte order mark; save it as UTF-8 without BOM")
    return text.replace("\r\n", "\n")


# İ5B-FIX-03 (V4A-F1): the link and import grammar of the instruction files
LINK_TITLE = r"""(?:\s+(?:"[^"\n]*"|'[^'\n]*'|\([^)\n]*\)))?"""
INLINE_LINK = re.compile(r"\]\(\s*(<[^>\n]*>|[^)\s]+)" + LINK_TITLE + r"\s*\)")
REFERENCE_DEF = re.compile(r"^ {0,3}\[[^\]\n]+\]:[ \t]*(<[^>\n]*>|\S+)" + LINK_TITLE + r"[ \t]*$", re.M)
IMPORT = re.compile(r"(?<!\w)@([^\s`]+)")
FENCE_OPEN = re.compile(r"^ {0,3}(`{3,}|~{3,})")


def visible_text(text: str) -> str:
    """İ5B-FIX-04: the text a reader sees — every HTML comment hidden; an unclosed '<!--' hides the rest. İ5B-FIX-14:
    through scan_comments with the heading reader's own fence grammar (level2_sections'): comments are masked in place
    (spaces, line ends kept) outside fences and inline code, so a literal '<!--' in a code example hides nothing and a
    comment between two '#' does not make a heading. İ5B-FIX-15: raw HTML is masked too — the HTML blocks scan_comments
    finds and the elements mask_html finds, each on the same comment-masked view. İ5B-FIX-16: one context for the
    three — the blocks scan_comments finds are read raw by mask_html, and both read code spans with the same lexer."""
    plain, spans, _, info = scan_comments(text, heading_fence_opener, heading_fence_closes)
    block = scan_comments(text, heading_fence_opener, heading_fence_closes, html_blocks=True)[0]
    element = mask_html(plain, block, info["blocks"], spans)[0]
    # a character is visible only when neither hides it: an HTML block ends at its own end condition (a blank line for
    # CommonMark's types 6 and 7), an element at its own closing tag
    return "".join(c if block[k] == c and element[k] == c else " " for k, c in enumerate(plain))


def heading_fence_opener(line: str) -> str | None:
    """The heading reader's fence grammar (level2_sections): three or more backticks or tildes after at most 3 spaces."""
    m = FENCE_OPEN.match(line)
    return m.group(1) if m else None


def heading_fence_closes(fence: str, line: str) -> bool:
    return bool(re.match(rf"^ {{0,3}}{re.escape(fence[0])}{{{len(fence)},}}[ \t]*$", line))


def outside_fenced_code(text: str) -> str:
    """İ5B-FIX-05: the text with every fenced code block removed (its fence lines too), at any indentation — a fence
    inside a list item is still a fence; a backtick fence's opening line holds no other backtick (that is an inline
    span); an unclosed fence hides the rest. Inline code spans are kept — a rule may name `TenantId`."""
    out: list[str] = []
    fence: str | None = None
    for line in text.split("\n"):
        if fence is not None:
            if fence_closes(fence, line):
                fence = None
            continue
        fence = fence_opener(line)
        if fence is None:
            out.append(line)
    return "\n".join(out)


def fence_opener(line: str) -> str | None:
    """İ5B-FIX-05's fence grammar, shared (İ5B-FIX-13): the fence a line opens — three or more backticks or tildes at any
    indentation; a backtick fence's opening line holds no other backtick (that is an inline span)."""
    m = re.match(r"^[ \t]*(`{3,}|~{3,})", line)
    return m.group(1) if m and (m.group(1)[0] == "~" or "`" not in line[m.end():]) else None


def fence_closes(fence: str, line: str) -> bool:
    """The line closes the open fence: the same character, at least as many, nothing else."""
    return bool(re.match(rf"^[ \t]*{re.escape(fence[0])}{{{len(fence)},}}[ \t]*$", line))


# İ5B-FIX-16 (C14 audits): the one inline lexer every reader of the instruction files shares — a backslash escapes an
# ASCII punctuation character; a code span is a backtick run closed by the next run of exactly the same length, in the
# same paragraph (it may cross line ends); an unmatched run is text. A paragraph ends at a blank line or at a line the
# reader knows starts a block; a block quote or list line is not read, so a pair found only past one is 'not verified'
ESCAPABLE = frozenset("!\"#$%&'()*+,-./:;<=>?@[\\]^_`{|}~")
ATX_HEADING = re.compile(r"^ {0,3}#{1,6}(?:[ \t]|$)")
BREAK_LINE = re.compile(r"^ {0,3}(?:(?:([-*_])(?:[ \t]*\1){2,})|=+|-+)[ \t]*$|^ {0,3}<!--")   # thematic, setext, comment
CONTAINER_LINE = re.compile(r"^ {0,3}(?:>|[-+*](?:[ \t]|$)|\d{1,9}[.)](?:[ \t]|$))")


def paragraph_limits(text: str, at: int, opener) -> tuple[int, int | None]:
    """İ5B-FIX-16: (where the paragraph that holds offset at ends, the first line end it crosses into a block quote or
    list line, or None). A heading line is a paragraph of its own. The fence grammar is the reader's own."""
    e = text.find("\n", at)
    first = text[text.rfind("\n", 0, at) + 1:e if e >= 0 else len(text)]
    if ATX_HEADING.match(first):
        return (e if e >= 0 else len(text)), None
    unsure = None
    while e >= 0:
        f = text.find("\n", e + 1)
        nxt = text[e + 1:f if f >= 0 else len(text)]
        if (not nxt.strip() or ATX_HEADING.match(nxt) or opener(nxt) is not None or BREAK_LINE.match(nxt)
                or html_block_start(nxt, False)):
            return e, unsure
        if unsure is None and CONTAINER_LINE.match(nxt):
            unsure = e
        e = f
    return len(text), unsure


def code_span_end(text: str, at: int, opener) -> tuple[str, int]:
    """İ5B-FIX-16: the backtick run at offset at — ('span', its end), ('text', the end of the run) or ('not verified', at)
    when its pair lies only past a line the reader does not read."""
    run = len(text[at:]) - len(text[at:].lstrip("`"))
    stop, unsure = paragraph_limits(text, at, opener)
    j = at + run
    while True:
        j = text.find("`", j, stop)
        if j < 0:
            return "text", at + run
        k = len(text[j:]) - len(text[j:].lstrip("`"))
        if k == run:
            return ("not verified", at) if unsure is not None and j > unsure else ("span", j + k)
        j += k


def html_block_end(lines: list[str], n: int, end) -> int:
    """İ5B-FIX-16: the last line of the HTML block line n starts — the line that meets its end test (types 1 and 3-5),
    or the line before the next blank line (types 6 and 7); the last line when there is none."""
    if not end(""):
        return next((m for m in range(n, len(lines)) if end(lines[m])), len(lines) - 1)
    return next((m - 1 for m in range(n + 1, len(lines)) if not lines[m].strip()), len(lines) - 1)


def comment_end_unread(text: str, start: int, end: int) -> bool:
    """İ5B-FIX-22 (C20 audits): whether HTML ends the comment opening at start before the reader's first '-->' at end —
    at once after '<!-->' or '<!--->', or at a '--!>' before it (WHATWG HTML, the comment start, start dash and end bang
    states). The reader does not follow those ends: such a comment is not verified, also with nothing hidden around it."""
    return text.startswith(("<!-->", "<!--->"), start) or "--!>" in text[start + 4:end]


def scan_comments(text: str, opener=None, closes=None,
                  html_blocks: bool = False) -> tuple[str, list[tuple[int, int]], str | None, dict]:
    """İ5B-FIX-13 / -14 / -16: one small scanner on the source as it stands — nothing deleted, no pieces joined. Returns
    (the text with every HTML comment masked in place — spaces, line ends kept —, the comments' (start, end) offsets,
    the context still open at the end, {'blocks': the HTML blocks' (first, last) lines, 'not_verified': the offset of a
    code span or comment the reader cannot read, or None}). With html_blocks the HTML blocks are masked too.

    Fences follow the reader's own grammar (opener / closes; the core's by default); inside a fence and a code span
    '<!--' is literal. İ5B-FIX-16 reads the comment by where it stands, as CommonMark does:
    - a line that starts with '<!--' is a block comment: it runs to the first '-->', and an unclosed one hides the rest
      (İ5B-FIX-04's contract; core:start's own '-->' still ends a comment opened before it);
    - an inline '<!--' is a comment only when '-->' follows in the same paragraph; otherwise it is text;
    - inside an HTML block the text is raw (no code span, escape or fence), and a '<!--' there must close in the block —
      the browser keeps an unclosed one open, so the rest is 'not verified';
    - code spans are read with the shared lexer (code_span_end). What the reader cannot read hides the rest and is
      reported 'not verified', never as hidden text.
    - İ5B-FIX-22: a comment HTML ends earlier (comment_end_unread) is 'not verified' in all three places."""
    opener, closes = opener or fence_opener, closes or fence_closes
    lines = text.split("\n")
    offs, a = [], 0
    for l in lines:
        offs.append(a)
        a += len(l) + 1
    size = len(text)
    spans: list[tuple[int, int]] = []
    blocks: list[tuple[int, int]] = []
    state: str | None = None
    nv: int | None = None
    prev_blank = True
    pos = 0

    def raw_comments(a: int, b: int) -> int | None:    # comments in raw HTML text [a, b); the offset of one left open
        i = text.find("<!--", a, b)
        while i >= 0:
            e = text.find("-->", i + 4)
            if e < 0 or e + 3 > b or comment_end_unread(text, i, e):
                return i
            spans.append((i, e + 3))
            i = text.find("<!--", e + 3, b)
        return None

    while pos < size and nv is None:
        n = bisect.bisect_right(offs, pos) - 1
        line, end_of_line = lines[n], offs[n] + len(lines[n])
        if pos == offs[n]:                                   # a line start: what block does the line open
            fence = opener(line)
            if fence is not None:
                m = next((k for k in range(n + 1, len(lines)) if closes(fence, lines[k])), None)
                if m is None:
                    state, pos = "a fenced code block", size
                    break
                pos, prev_blank = offs[m] + len(lines[m]) + 1, False
                continue
            if re.match(r"^ {0,3}<!--", line):              # a block comment
                start = offs[n] + line.index("<!--")
                e = text.find("-->", start + 4)
                if e < 0:
                    spans.append((start, size))
                    state, pos = "an HTML comment", size
                    break
                if comment_end_unread(text, start, e):
                    nv = start
                    break
                spans.append((start, e + 3))
                m = bisect.bisect_right(offs, e) - 1
                blocks.append((n, m))
                block_end = offs[m] + len(lines[m])
                nv = raw_comments(e + 3, block_end)
                pos, prev_blank = block_end + 1, False
                continue
            end = html_block_start(line, prev_blank)
            if end:
                m = html_block_end(lines, n, end)
                blocks.append((n, m))
                block_end = offs[m] + len(lines[m])
                nv = raw_comments(offs[n], block_end)
                pos, prev_blank = block_end + 1, False
                continue
        while pos < end_of_line:                             # Markdown text
            c = text[pos]
            if c == "\\" and pos + 1 < size and text[pos + 1] in ESCAPABLE:
                pos += 2
            elif c == "`":
                kind, e = code_span_end(text, pos, opener)
                if kind == "not verified":
                    nv = pos
                    break
                pos = e
            elif text.startswith("<!--", pos):
                stop, unsure = paragraph_limits(text, pos, opener)
                e = text.find("-->", pos + 4)
                if e >= 0 and e + 3 <= stop:
                    if (unsure is not None and e > unsure) or comment_end_unread(text, pos, e):
                        nv = pos
                        break
                    spans.append((pos, e + 3))
                    pos = e + 3
                else:
                    pos += 4                                 # not closed in its paragraph: text
            else:
                pos += 1
        if nv is not None:
            break
        if pos == end_of_line:                               # the line is read: go to the next one
            prev_blank, pos = not line.strip(), pos + 1
        else:                                                # a code span or comment ran into a later line
            prev_blank = False
    masked = list(text)
    hide = list(spans) + ([(offs[f], offs[l] + len(lines[l])) for f, l in blocks] if html_blocks else [])
    if nv is not None:
        hide.append((nv, size))
        state = "a code span or comment the check cannot read"
    for a, b in hide:
        for k in range(a, b):
            if masked[k] != "\n":
                masked[k] = " "
    return "".join(masked), spans, state, {"blocks": blocks, "not_verified": nv}


# İ5B-FIX-15: the HTML blocks of CommonMark the heading reader masks (scan_comments with html_blocks=True). Type 2, the
# comment, is scan_comments' own; types 1 and 3-5 end at their own marker, types 6 and 7 at a blank line.
# İ5B-FIX-19 (C17 audits): a start line's own whitespace is CommonMark's (§4.6) — SPACE or TAB only (MD_SPACE)
MD_SPACE = r"[ \t]"
HTML_TYPE1 = re.compile(rf"^ {{0,3}}<(?:script|pre|style|textarea)(?:{MD_SPACE}|>|$)", re.I)
HTML_TYPE1_END = re.compile(r"</(?:script|pre|style|textarea)>", re.I)
HTML_BLOCK_TAGS = ("address article aside base basefont blockquote body caption center col colgroup dd details dialog dir div dl dt "
                   "fieldset figcaption figure footer form frame frameset h1 h2 h3 h4 h5 h6 head header hr html iframe legend li link "
                   "main menu menuitem nav noframes ol optgroup option p param search section summary table tbody td tfoot th thead "
                   "title tr track ul").split()
# İ5B-FIX-18 (C16 audits): a closing tag's own whitespace is CommonMark's — ASCII space or tab (CLOSE_WS adds at most one
# line end inside a paragraph). Openers keep their reading; only the closing arms below take it
CLOSE_SPACE = MD_SPACE
CLOSE_WS = rf"{CLOSE_SPACE}*(?:\n{CLOSE_SPACE}*)?"
HTML_TYPE6 = re.compile(rf"^ {{0,3}}(?:<(?:{'|'.join(HTML_BLOCK_TAGS)})(?:{MD_SPACE}|/?>|$)|</(?:{'|'.join(HTML_BLOCK_TAGS)})(?:{CLOSE_SPACE}|/?>|$))", re.I)
# İ5B-FIX-17 (C15 audits): a tag's attributes, read so that a '>' inside a quoted value does not end the tag. No attribute
# grammar is added; a '<' inside a quoted value, or a quote left open, is not read (the tag is 'not verified')
TAG_ATTRS = r"""(?:\s(?:[^<>"']|"[^"<]*"|'[^'<]*')*)?"""
# İ5B-FIX-19: a type-7 start line is a complete open or closing tag in CommonMark's own grammar (§4.6, §6.6) — a tag name,
# attributes whose names start with a letter, '_' or ':' and whose values are unquoted, single- or double-quoted, SPACE or
# TAB only — followed only by SPACE or TAB; an opening tag's name is not pre, script, style or textarea (a closing tag's
# may be). This strict grammar decides
# only whether a line starts an HTML block; the inline reader keeps TAG_ATTRS. A line it refuses is paragraph text, read
# with the paragraph's own lexical rules and their declared not-verified limits
TYPE7_NAME = r"(?!(?:pre|script|style|textarea)(?![A-Za-z0-9-]))[A-Za-z][A-Za-z0-9-]*"
TYPE7_ATTR = rf"""{MD_SPACE}+[A-Za-z_:][A-Za-z0-9_.:-]*(?:{MD_SPACE}*={MD_SPACE}*(?:[^ \t\r\n"'=<>`]+|'[^'\n]*'|"[^"\n]*"))?"""
HTML_TYPE7 = re.compile(rf"^ {{0,3}}(?:<{TYPE7_NAME}(?:{TYPE7_ATTR})*{MD_SPACE}*/?>|</[A-Za-z][A-Za-z0-9-]*{MD_SPACE}*>){MD_SPACE}*$", re.I)


def html_block_start(line: str, after_blank: bool):
    """İ5B-FIX-15: the end test of the HTML block a line starts (CommonMark's start conditions 1, 3-7), or None. Type 7
    cannot interrupt a paragraph, so it starts only after a blank line."""
    if HTML_TYPE1.match(line):
        return lambda l: bool(HTML_TYPE1_END.search(l))
    if re.match(r"^ {0,3}<\?", line):
        return lambda l: "?>" in l
    if re.match(r"^ {0,3}<!\[CDATA\[", line):
        return lambda l: "]]>" in l
    if re.match(r"^ {0,3}<![A-Za-z]", line):
        return lambda l: ">" in l
    if HTML_TYPE6.match(line) or (after_blank and HTML_TYPE7.match(line)):
        return lambda l: not l.strip()        # ends at a blank line
    return None


VOID_ELEMENTS = ("area", "base", "br", "col", "embed", "hr", "img", "input", "link", "meta", "param", "source", "track", "wbr")
HTML_TAG = re.compile(rf"<(/?)([A-Za-z][A-Za-z0-9-]*){TAG_ATTRS}(/?)>")
# İ5B-FIX-18: a closing tag in a Markdown paragraph is '</name', CLOSE_WS and '>' — no attribute, no slash
CLOSING_TAG = re.compile(rf"</([A-Za-z][A-Za-z0-9-]*){CLOSE_WS}>")
# İ5B-FIX-19 (C17 audits): what ends a tag name in HTML's tokenizer — TAB, LF, FF, SPACE, '/' or '>'. Any other character
# (NBSP, VT, U+3000, a lone CR) is part of the name. CRLF is already LF when the file is read; a lone CR is not
# normalized here, so such a closing tag is refused (the model refuses more)
HTML_WS = " \t\n\f"
HTML_NAME_END = HTML_WS + "/>"
# İ5B-FIX-20 (C18 audits): the elements whose text HTML's tokenizer reads raw, from the WHATWG HTML parsing section
# (https://html.spec.whatwg.org/multipage/parsing.html — the 'in body' insertion mode and the fragment case's tokenizer
# state): RCDATA title, textarea; RAWTEXT style, xmp, iframe, noembed, noframes; script data script. Inside one only its
# own closing tag counts. noscript is RAWTEXT only when scripting is enabled, and plaintext never ends: how they read
# depends on what the check cannot know, so their opening tag is 'not verified'
RCDATA_ELEMENTS = ("title", "textarea")
RAWTEXT_ELEMENTS = ("style", "xmp", "iframe", "noembed", "noframes")
SCRIPT_DATA_ELEMENTS = ("script",)
RAW_TEXT_ELEMENTS = RCDATA_ELEMENTS + RAWTEXT_ELEMENTS + SCRIPT_DATA_ELEMENTS
UNREAD_TEXT_ELEMENTS = ("noscript", "plaintext")
# İ5B-FIX-21 (C19 audits): the elements that open foreign content (WHATWG HTML, 'the rules for parsing tokens in foreign
# content'). Inside them HTML's raw-text names are foreign elements and some HTML tags break out, so the reader cannot
# prove an HTML namespace: their opening tag is 'not verified' — a declared limit, a valid SVG is refused too
FOREIGN_ELEMENTS = ("svg", "math")
HTML_OTHER = (("<![CDATA[", "]]>"), ("<?", "?>"), ("<!", ">"))


def mask_html(view: str, block_view: str | None = None, blocks=(), comments=()) -> tuple[str, tuple[int, str] | None]:
    """İ5B-FIX-15 / -16 (C13 and C14 audits): the heading reader's view with raw HTML elements masked in place (spaces,
    line ends kept); comments are already masked (view = scan_comments). One left-to-right reader of the source as it
    stands. Returns (the masked view, (the offset, 'tag' / 'element' / 'code') of what it cannot read, or None).

    - Inside an HTML block (blocks, from scan_comments) the text is raw: a tag is a tag, a backtick is text. Elsewhere
      Markdown goes on: escapes, code spans (the shared lexer) and fences — the heading reader's grammar, read on
      block_view, where no fence starts inside an HTML block — hold no tag. A tag never crosses its paragraph's end.
    - An element that is not void is masked from its opening tag to its own closing tag, nesting counted. A raw-text
      element (RAW_TEXT_ELEMENTS) ends at its first real closing tag — raw in a block, outside code in a
      paragraph — and no other tag inside it counts, so an outer element's closing tag inside it does not close the
      outer one. An element never closed hides the rest of the file ('element': not verified).
    - A self-closed tag of a non-void element ('<script/>', '<span/>') opens it, as in HTML. A closing tag alone and a
      void element mask only themselves; '<?', '<!X' and CDATA mask to their own end inside the paragraph or block.
    - An opener ('<x', '</x', '<!', '<?') that is not an autolink and not a tag this reader can read hides the rest of
      the file ('tag': not verified); so does a code span whose pair lies past a line it does not read ('code').
    - İ5B-FIX-17: a tag ends outside its quoted values (TAG_ATTRS). A closing tag that would close an open element or a
      raw-text element counts only in an HTML block or on a proven plain paragraph line (close_unproven); in indented
      code, in a container the reader cannot prove, in link metadata or beside link syntax it cannot read it is
      'close': not verified. A closing tag that closes nothing stays harmless.
    - İ5B-FIX-18: in a paragraph a closing tag must have CommonMark's form (CLOSING_TAG: no attribute, no slash, ASCII
      whitespace with at most one line end); otherwise its '<' is text and the reader goes on with the next character,
      so nothing inside the token is skipped. In an HTML block a browser still reads '</div x>' as a closing tag.
    - İ5B-FIX-19: in an HTML block a closing tag's name ends where HTML's tokenizer ends it (HTML_NAME_END); after
      '</div' an NBSP, VT or U+3000 is part of the name, so it closes no div. The reader goes on with the next character.
    - İ5B-FIX-20: the same for an opening tag in an HTML block — '<div' + NBSP + ' hidden>' is no div in HTML, and its
      longer name is not one the reader matches, so it is 'tag': not verified (outside a raw-text element, where a tag is
      text). The raw-text elements are HTML's own list; a noscript or plaintext opener is 'tag': not verified.
    - İ5B-FIX-21: a closing tag closes an element only at the top of the stack. One that matches an element below the
      top is 'close': not verified — HTML may ignore it (no such element in scope: a table, template, select or object
      open) or reopen a formatting element after it. An svg or math opener is 'tag': not verified (FOREIGN_ELEMENTS).
    - İ5B-FIX-22: comments (scan_comments' spans) are HTML comments only where HTML reads one. A comment starting
      inside a raw-text element (its text there, or a script escape a '</script>' still ends) or inside '<?', '<!X' or
      '<![CDATA[' may hide the real end, so it is 'code': not verified. '<?' and '<![CDATA[' end at their first '>' in
      HTML content: a '>' before the reader's end is 'tag': not verified.
    - İ5B-FIX-23: so inside a tag — an attribute value holds no comment in HTML, and a masked one can make the view show
      one long tag where HTML ends it earlier. A comment span starting inside a tag the reader reads (an opening or a
      closing one) is 'tag': not verified; a literal comment wholly inside an attribute is refused too (a declared limit).
    Not an HTML, CSS or DOM engine: an attribute is never read, so any text inside an element is not evidence (a declared
    refusal). The supported lexical rules and the explicit not-verified limits above do not establish general renderer
    equivalence."""
    block_view = view if block_view is None else block_view
    lines = view.split("\n")
    offs, a = [], 0
    for l in lines:
        offs.append(a)
        a += len(l) + 1
    size = len(view)
    in_block = [False] * len(lines)
    block_end_line = {}
    for f, l in blocks:
        for k in range(f, l + 1):
            in_block[k], block_end_line[k] = True, l
    fence_to: dict[int, int] = {}                           # Markdown fences, read where no HTML block masks a line
    fence = start = None
    for k, l in enumerate(block_view.split("\n")):
        if fence is None:
            fence = heading_fence_opener(l)
            start = k
        elif heading_fence_closes(fence, l):
            fence_to[start], fence = k + 1, None
    if fence is not None:
        fence_to[start] = len(lines)
    out = list(view)

    def mask(a: int, b: int) -> None:
        for k in range(a, min(b, size)):
            if out[k] != "\n":
                out[k] = " "

    in_fence = [False] * len(lines)
    for f, t in fence_to.items():
        for k in range(f, t):
            in_fence[k] = True

    def width(line: str) -> int:                             # the leading indentation, a tab to the next multiple of 4
        w = 0
        for ch in line:
            if ch == " ":
                w += 1
            elif ch == "\t":
                w += 4 - w % 4
            else:
                break
        return w

    def ends_paragraph(k: int) -> bool:                      # line k is not paragraph text
        l = lines[k]
        return (not l.strip() or in_block[k] or in_fence[k] or bool(ATX_HEADING.match(l)) or bool(BREAK_LINE.match(l)))

    def close_unproven(n: int, i: int) -> bool:
        """İ5B-FIX-17: a closing tag at offset i on line n (Markdown context) that would close an open element counts only
        on a proven plain paragraph line: a paragraph that does not start indented two or more columns (indented code,
        or a possible list continuation — a paragraph right after indented code is read with it, so it is refused too),
        no block quote or list line in it, not inside a link's destination or title, an image or a reference
        definition, and no link syntax the check cannot read."""
        first = n
        while first > 0 and not ends_paragraph(first - 1):
            first -= 1
        last = n
        while last + 1 < len(lines) and not ends_paragraph(last + 1):
            last += 1
        if width(lines[first]) >= 2 or any(CONTAINER_LINE.match(lines[k]) for k in range(first, last + 1)):
            return True
        para = view[offs[first]:offs[last] + len(lines[last])]
        if any(RULE_REFERENCE_DEF.match(lines[k]) for k in range(first, last + 1)) or unreadable_link(para):
            return True
        at = i - offs[first]
        return any(a <= at < b for a, b in known_spans(mask_code(para)))

    stack: list[tuple[str, int]] = []
    raw: tuple[str, int] | None = None
    raw_from = 0
    nv: tuple[int, str] | None = None
    i = 0
    while i < size:
        n = bisect.bisect_right(offs, i) - 1
        block = in_block[n]
        if i == offs[n] and not block and n in fence_to:
            i = offs[fence_to[n]] if fence_to[n] < len(lines) else size
            continue
        c = view[i]
        if not block and c == "\\" and i + 1 < size and view[i + 1] in ESCAPABLE:
            i += 2
            continue
        if not block and c == "`":
            kind, e = code_span_end(view, i, heading_fence_opener)
            if kind == "not verified":
                nv = (i, "code")
                break
            i = e
            continue
        if c != "<":
            i += 1
            continue
        if block:
            limit, unsure = offs[block_end_line[n]] + len(lines[block_end_line[n]]), None
        else:
            limit, unsure = paragraph_limits(view, i, heading_fence_opener)
        m = HTML_TAG.match(view, i)
        if m and m.end() > limit:
            m = None                                         # a tag never crosses its paragraph's or block's end
        if m and any(i < a < m.end() for a, _ in comments):
            nv = (i, "tag")                                  # İ5B-FIX-23: HTML reads no comment inside a tag
            break
        if m and m.group(1) and not block:
            valid = CLOSING_TAG.match(view, i)
            if not valid or valid.end() != m.end():          # İ5B-FIX-18: not a CommonMark closing tag — its '<' is
                i += 1                                       # text; the reader goes on with the next character
                continue
        if m and m.group(1) and block and view[m.end(2)] not in HTML_NAME_END:
            i += 1                                           # İ5B-FIX-19: HTML reads a longer name — not this closing tag
            continue
        if m and unsure is not None and m.end() > unsure:
            nv = (i, "tag")
            break
        if raw is not None:                                  # inside a raw-text element only its own close counts
            if m and m.group(1) and m.group(2).lower() == raw[0]:
                inner = next((a for a, _ in comments if raw_from <= a < i), None)
                if inner is not None:
                    nv = (inner, "code")                     # İ5B-FIX-22: a comment inside a raw-text element
                    break
                if not block and close_unproven(n, i):
                    nv = (i, "close")
                    break
                if not stack:
                    mask(raw[1], m.end())
                raw, i = None, m.end()
            else:
                i += 1
            continue
        if m:
            closing, name = m.group(1), m.group(2).lower()
            if not closing and (block and view[m.end(2)] not in HTML_NAME_END or name in UNREAD_TEXT_ELEMENTS):
                nv = (i, "tag")                              # İ5B-FIX-20: a longer name in HTML, or a mode-dependent text
                break
            if not closing and name in FOREIGN_ELEMENTS:
                nv = (i, "tag")                              # İ5B-FIX-21: foreign content — no HTML namespace proven
                break
            if closing:
                at = next((k for k in range(len(stack) - 1, -1, -1) if stack[k][0] == name), None)
                if at is not None and at != len(stack) - 1:
                    nv = (i, "close")                        # İ5B-FIX-21: below the top — HTML may ignore it or reopen
                    break
                if at is not None and not block and close_unproven(n, i):
                    nv = (i, "close")                        # it would close an element: no proof it is a real close
                    break
                if at is not None:
                    outer = stack[0][1]
                    del stack[at:]
                    if not stack:
                        mask(outer, m.end())
                elif not stack:
                    mask(i, m.end())
            elif name in VOID_ELEMENTS:
                if not stack:
                    mask(i, m.end())
            elif name in RAW_TEXT_ELEMENTS:
                raw, raw_from = (name, stack[0][1] if stack else i), m.end()
            else:
                stack.append((name, i))                      # '<x/>' of a non-void element still opens it
            i = m.end()
            continue
        other = next(((o, e) for o, e in HTML_OTHER if view.startswith(o, i) and (o != "<!" or view[i + 2:i + 3].isalpha())), None)
        if other:
            e = view.find(other[1], i + len(other[0]))
            if e >= 0 and e + len(other[1]) <= limit and (unsure is None or e < unsure):
                inner = next((a for a, _ in comments if i < a < e), None)
                if inner is not None:
                    nv = (inner, "code")                     # İ5B-FIX-22: HTML reads no comment inside it
                    break
                if other[0] in ("<?", "<![CDATA[") and view.find(">", i + len(other[0])) < e + len(other[1]) - 1:
                    nv = (i, "tag")                          # İ5B-FIX-22: HTML ends it at its first '>'
                    break
                if not stack:
                    mask(i, e + len(other[1]))
                i = e + len(other[1])
                continue
        if not block:
            link = AUTOLINK.match(view, i)
            if link:
                i = link.end()
                continue
        if RAW_HTML_OPENER.match(view, i):
            nv = (i, "tag")                                  # an opener the reader cannot read: nothing after it is evidence
            break
        i += 1
    if nv is None and (stack or raw):
        nv = (min([s for _, s in stack] + ([raw[1]] if raw else [])), "element")
    if nv is not None:
        mask(min([nv[0]] + [s for _, s in stack] + ([raw[1]] if raw else [])), size)
    return "".join(out), nv


def open_context(text: str) -> str | None:
    """İ5B-FIX-13: the context still open at the end of text (scan_comments, the core's fence grammar)."""
    return scan_comments(text)[2]


CORE_START_LINE = re.compile(r"^ {0,3}<!-- core:start -->[ \t]*$")


def core_context_problem(text: str) -> str | None:
    """İ5B-FIX-13: core:start stands alone on its physical line (at most three spaces before it — four make it code), and
    nothing is open at the end of that line, read on the whole source (open_context): a fence opened before the marker
    is still open there. An HTML comment opened before it ends at the marker's own '-->' (HTML reads it so — İ5B-FIX-04's
    contract, kept), so the rules after it stay visible. A text in front of the marker on its line is refused too (a
    declared safe refusal; the real file has the marker alone)."""
    raw = text.split("\n")
    start = next(i for i, l in enumerate(raw) if CORE_START in l)
    if not CORE_START_LINE.match(raw[start]):
        return "core:start is not alone on its physical line"
    context = open_context("\n".join(raw[:start + 1]))
    return f"core:start is inside {context} opened before it" if context else None


def heading_in_comment(heading: str, text: str) -> bool:
    """Whether '## <heading>' is written inside an HTML comment (for the message only; the check reads visible text).
    İ5B-FIX-14: the comments scan_comments finds (a '<!--' inside a code example is not one)."""
    pattern = re.compile(rf"(?m)(?:^|<!--)[ \t]*## {re.escape(heading)}(?:\s|$)")
    return any(pattern.search(text[a:b]) for a, b in scan_comments(text, heading_fence_opener, heading_fence_closes)[1])


def level2_sections(text: str) -> dict[str, list[list[str]]]:
    """{heading: [body lines, one list per occurrence]} for the '## ' headings outside fenced code; a body runs to the
    next '#'/'##' heading outside code. An unclosed fence makes the rest code (its headings are not headings)."""
    out: dict[str, list[list[str]]] = {}
    current: list[str] | None = None
    fence: str | None = None
    for line in text.split("\n"):
        if fence is not None:
            if re.match(rf"^ {{0,3}}{re.escape(fence[0])}{{{len(fence)},}}[ \t]*$", line):
                fence = None
            if current is not None:
                current.append(line)
            continue
        m = FENCE_OPEN.match(line)
        if m:
            fence = m.group(1)
            if current is not None:
                current.append(line)
            continue
        h = re.match(r"^(#{1,2})[ \t]+(.+?)[ \t#]*$", line)
        if h:
            current = None
            if h.group(1) == "##":
                current = []
                out.setdefault(h.group(2), []).append(current)
            continue
        if current is not None:
            current.append(line)
    return out


def unreadable_html(text: str) -> str:
    """İ5B-FIX-15 / -16: the reason a required text is lost when the heading reader met what it cannot read — a code span
    or comment (scan_comments), an HTML tag, or an element never closed (mask_html) — else ''."""
    plain, spans, _, info = scan_comments(text, heading_fence_opener, heading_fence_closes)
    found = [(info["not_verified"], "code")] if info["not_verified"] is not None else []
    html = mask_html(plain, scan_comments(text, heading_fence_opener, heading_fence_closes, html_blocks=True)[0], info["blocks"], spans)[1]
    if html:
        found.append(html)
    if not found:
        return ""
    at, kind = min(found)
    line = text.count(chr(10), 0, at) + 1
    return {"tag": f" (after an HTML tag at line {line} the check cannot read — not verified)",
            "element": f" (after an HTML element opened at line {line} and never closed — not verified)",
            "code": f" (after a code span or comment at line {line} the check cannot read — not verified)",
            "close": f" (after a closing tag at line {line} the check cannot read as a real close — not verified)"}[kind]


def section_problems(path: str, text: str, required: list[dict]) -> list[str]:
    """İ5B-FIX-04: every required section once, with visible content and its anchor sentences verbatim."""
    problems = []
    sections = level2_sections(visible_text(text))
    for spec in required:
        heading = spec["heading"]
        found = sections.get(heading, [])
        if len(found) != 1:
            why = ("only inside an HTML comment" if not found and heading_in_comment(heading, text) else
                   "missing" + unreadable_html(text) if not found else f"{len(found)} times")
            problems.append(f"SECTION {path} '## {heading}' {why} (AGENTS.md points readers here)")
            continue
        body = found[0]
        content = [l for l in body if l.strip() and not re.match(r"^#{1,6}[ \t]", l)]
        if not content:
            problems.append(f"SECTION {path} '## {heading}' has no visible content")
        joined = "\n".join(body)
        for anchor in spec.get("anchors", []):
            if anchor not in joined:
                problems.append(f"ANCHOR {path} '## {heading}' lost: {anchor!r}{unreadable_html(text)}")
    return problems


def link_targets(text: str) -> list[str]:
    """Every link destination: inline links (a title or angle brackets allowed) and reference definitions."""
    found = [m.group(1) for m in INLINE_LINK.finditer(text)] + [m.group(1) for m in REFERENCE_DEF.finditer(text)]
    return [t[1:-1] if t.startswith("<") and t.endswith(">") else t for t in found]


def outside_code(text: str) -> list[tuple[int, str]]:
    """(line number, text) of the lines Claude Code reads imports from: closed fenced blocks (same mark, at least the
    same length) and inline code spans are blanked; an unclosed fence hides nothing."""
    lines = text.split("\n")
    hidden: set[int] = set()
    i = 0
    while i < len(lines):
        m = FENCE_OPEN.match(lines[i])
        if not m:
            i += 1
            continue
        mark = m.group(1)
        close = next((j for j in range(i + 1, len(lines))
                      if re.match(rf"^ {{0,3}}{re.escape(mark[0])}{{{len(mark)},}}[ \t]*$", lines[j])), None)
        if close is None:
            break
        hidden.update(range(i, close + 1))
        i = close + 1
    out = []
    for n, line in enumerate(lines, start=1):
        if n - 1 in hidden:
            continue
        out.append((n, re.sub(r"(`+)(?!`).*?(?<!`)\1(?!`)", " ", line)))
    return out


def forbidden_imports(text: str, names: list[str]) -> list[tuple[int, str]]:
    """(line, '@token') for every import outside code whose file name is one of names (case-insensitive: a
    case-insensitive file system resolves '@agents.md' to AGENTS.md)."""
    wanted = {n.lower() for n in names}
    hits = []
    for n, line in outside_code(text):
        for m in IMPORT.finditer(line):
            token = m.group(1).split("#", 1)[0].rstrip(".,;:!?)]}>'\"")
            if token.rsplit("/", 1)[-1].lower() in wanted:
                hits.append((n, "@" + m.group(1)))
    return hits


INSTRUCTION_NAMES = AUTO_LOADED_FILES + ("claude.local.md", "agents.override.md")   # by name, any folder (lower case)
START_FOLDERS = ((".claude", "rules"), (".claude", "commands"), (".agents", "rules"), (".agents", "skills"))
PILOT_SKILL_LINE = re.compile(r"(?m)^disable-model-invocation: true$")
CARD_FLOORS = {".ees/cards/core.md": (70, 10000), ".ees/cards/ct.md": (90, 10000)}   # (lines, bytes); owner limits


def loads_by_itself(path: str, text_of) -> bool:
    """P1: a file a session loads or calls by itself, at any depth — an instruction file by name, anything inside a
    .claude/rules, .claude/commands, .agents/rules or .agents/skills folder, and every SKILL.md inside a .claude/skills
    folder except the repository's own '.claude/skills/ees-<x>/SKILL.md' that only a person calls (disable-model-invocation:
    true). text_of(path) gives the file's text (planned or on disk)."""
    parts = path.lower().split("/")
    if parts[-1] in INSTRUCTION_NAMES:
        return True
    for k in range(len(parts) - 1):
        if tuple(parts[k:k + 2]) in START_FOLDERS:
            return True
        if (parts[k], parts[k + 1]) == (".claude", "skills") and parts[-1] == "skill.md":
            if len(parts) == 4 and parts[2].startswith(PILOT_PREFIX):   # only the repository's own .claude/skills/<x>/
                text = text_of(path) or ""
                head = text[4:text.find("\n---\n", 4)] if text.startswith("---\n") and "\n---\n" in text[4:] else ""
                return not PILOT_SKILL_LINE.search(head)
            return True
    return False


def import_paths(line: str) -> list[str]:
    """Review round 5: the import paths on one line (check_imports reads every line, code too), as the Claude Code
    memory docs read them — '@' not after
    a word character, then the path up to the first space that has no backslash before it ('\\ ' is a space) or a
    backtick."""
    out = []
    for m in re.finditer(r"(?<!\w)@", line):
        i, path = m.end(), []
        while i < len(line) and not line[i].isspace() and line[i] != "`":
            if line[i] == "\\" and line[i + 1:i + 2] == " ":
                path.append(" ")
                i += 2
            else:
                path.append(line[i])
                i += 1
        if path:
            out.append("".join(path))
    return out


def generated_from_ees(text: str) -> bool:
    """Review round 5: the text is a generated copy whose header names an .ees/ source (a card or an EES skill)."""
    # every header in the text counts, not the first one (a fake header before the real one hid it)
    return any(is_ees(part.strip()) for m in re.finditer(re.escape(GENERATED_MARK) + r"([^`\n]*)`", text)
               for part in m.group(1).split(" + "))


def check_imports(planned: list) -> None:
    """P1: every file a session loads or calls by itself (loads_by_itself, found anywhere in the repository and among the
    planned outputs) is refused when its real path is under .ees/ or its text is a generated EES copy; from each, every
    import in the whole text is followed to any depth (cycles stopped) and refused when it reaches .ees/ or a generated
    EES copy. Planned outputs are read as they will be written; an unreadable file is an error."""
    root_real = Path(os.path.realpath(ROOT))

    def in_repo(real: str) -> str | None:
        try:
            return Path(real).relative_to(root_real).as_posix()
        except ValueError:
            return None

    # exact keys: on a case-sensitive file system 'X.md' and 'x.md' are two files, and each is read as itself
    overlay = {os.path.realpath(ROOT.joinpath(*t["path"].split("/"))): content for _, t, content in planned}

    def text_at(real: str) -> str | None:
        if real in overlay:
            return overlay[real]
        if not os.path.isfile(real):
            return None
        try:
            data = Path(real).read_bytes()
        except OSError as e:
            shown = in_repo(real) or real
            raise ConfigError(f"{shown}: cannot be read ({e.strerror}); the pilot boundary check reads every file a "
                              "session may load") from None
        return data.decode("utf-8", "replace").replace("\r\n", "\n")

    def text_of(rel: str) -> str | None:
        return text_at(os.path.realpath(ROOT.joinpath(*rel.split("/"))))

    starts: set[str] = {t["path"] for _, t, _ in planned}   # a planned output that is not written yet counts too
    # the walk follows a linked folder inside the repository (its files sit at the link's path, where a session finds
    # them); a link to a folder already on the way down is not followed again; .git folders and the repository's own
    # .claude/worktrees (other checkouts) are skipped
    folders = [("", str(root_real), frozenset({str(root_real)}))]
    while folders:
        rel_dir, real_dir, above = folders.pop()
        try:
            entries = sorted(os.scandir(ROOT.joinpath(*rel_dir.split("/")) if rel_dir else ROOT), key=lambda e: e.name)
        except OSError as e:
            raise ConfigError(f"{rel_dir or '.'}: the folder cannot be read ({e.strerror}); the pilot boundary check "
                              "reads every folder a session may load from") from None
        for entry in entries:
            rel = f"{rel_dir}/{entry.name}" if rel_dir else entry.name
            if entry.is_dir(follow_symlinks=True):
                if entry.name == ".git" or rel == ".claude/worktrees":
                    continue
                real = os.path.realpath(entry.path)
                if in_repo(real) is None or real in above:
                    continue
                folders.append((rel, real, above | {real}))
            elif entry.is_file(follow_symlinks=True):
                starts.add(rel)
    for start in sorted(starts):
        if not loads_by_itself(start, text_of):
            continue
        real = os.path.realpath(ROOT.joinpath(*start.split("/")))
        text = text_at(real)
        if text is None:
            continue
        where = in_repo(real)
        if where is not None and is_ees(where):
            raise ConfigError(f"pilot boundary — {start} is itself {where} under .ees/; a session loads or calls it by itself")
        if generated_from_ees(text):
            raise ConfigError(f"pilot boundary — {start} is itself a generated EES copy; a session loads or calls it by "
                              "itself")
        if os.path.isfile(real) and os.stat(real).st_nlink > 1:
            raise ConfigError(f"pilot boundary — {start} is a hard link (another name for a file elsewhere, perhaps under "
                              ".ees/); a session loads or calls it by itself")
        # a visit is (the resolved folder the file was reached from, the file's real path): one physical file reached
        # through links in two folders is read once per folder, since its relative imports resolve there
        logical_start = str(ROOT.joinpath(*start.split("/")))
        seen = {(os.path.realpath(os.path.dirname(logical_start)), real)}
        stack = [(logical_start, real, text, [])]
        while stack:
            logical, current, text, chain = stack.pop()   # a path is read from where it is written and where it lives
            for line in text.split("\n"):
                for written in import_paths(line):
                    bare = written.split("#", 1)[0]   # '@file.md#heading' is read as the file too (fail closed)
                    for path in dict.fromkeys(p for p in (written, written.rstrip(".,;:!?)]}>'\""), bare,
                                                          bare.rstrip(".,;:!?)]}>'\"")) if p):
                        hop = chain + ["@" + path]
                        why = "an .ees/ path" if any(seg.lower() == ".ees" for seg in re.split(r"[/\\]", path)) else None
                        for base in dict.fromkeys((os.path.dirname(logical), os.path.dirname(current), str(ROOT))):
                            if why:
                                break
                            try:
                                written_at = os.path.normpath(os.path.join(base, os.path.expanduser(path)))
                                target = os.path.realpath(written_at)
                                where = in_repo(target)
                                sub = None if where is not None and is_ees(where) else text_at(target)
                            except (ValueError, OSError) as e:   # a NUL byte (binary data read as text), a bad name
                                shown = ascii(" -> ".join(hop))[:160]   # binary data stays readable in the message
                                raise ConfigError(f"pilot boundary — {start} imports {shown}, a path the check cannot "
                                                  f"resolve ({e}); a session loads or calls it by itself") from None
                            if where is not None and is_ees(where):
                                why = f"{where} under .ees/"
                                break
                            if sub is None:
                                continue
                            if generated_from_ees(sub):
                                why = f"{where or target}, a generated EES copy"
                                break
                            visit = (os.path.realpath(os.path.dirname(written_at)), target)
                            if visit not in seen:   # finite pairs of real folders and files: an import cycle ends
                                seen.add(visit)
                                stack.append((written_at, target, sub, hop))
                        if why:
                            raise ConfigError(f"pilot boundary — {start} reaches {why} through {' -> '.join(hop)}; a "
                                              "session loads or calls it by itself")


def split_frontmatter(text: str) -> tuple[str | None, str]:
    """Return (frontmatter block without the --- lines, body). Frontmatter must start on line 1."""
    if not text.startswith("---\n"):
        return None, text
    end = text.find("\n---\n", 4)
    if end == -1:
        raise ConfigError("frontmatter opened with --- but never closed")
    return text[4:end], text[end + 5:]


def frontmatter_list(block: str, key: str) -> list[str]:
    m = re.search(rf"(?m)^{re.escape(key)}:\s*(.*)$", block or "")
    if not m or not m.group(1).strip():
        return []
    return [s.strip() for s in m.group(1).split(",") if s.strip()]


def source_hash(text: str) -> str:
    return hashlib.sha256(text.encode("utf-8")).hexdigest()[:12]


def yaml_scalar(value: str) -> str:
    # Plain tokens stay unquoted (trigger: glob, model: sonnet) so that a tool reading the header naively still
    # sees the documented form; everything else is double-quoted.
    if re.fullmatch(r"[A-Za-z][A-Za-z0-9_.-]*", value) and value.lower() not in {"true", "false", "null", "yes", "no", "on", "off"}:
        return value
    return '"' + value.replace("\\", "\\\\").replace('"', '\\"') + '"'


def emit_frontmatter(fields: dict) -> str:
    lines = ["---"]
    for key, value in fields.items():
        if isinstance(value, bool):
            lines.append(f"{key}: {'true' if value else 'false'}")
        elif isinstance(value, list):
            lines.append(f"{key}:")
            lines.extend(f"  - {yaml_scalar(str(v))}" for v in value)
        else:
            lines.append(f"{key}: {yaml_scalar(str(value))}")
    lines.append("---")
    return "\n".join(lines) + "\n"


def generated_line(source: str, digest: str) -> str:
    return (f"> **Üretilmiş kopya — elle düzenlemeyin.** Kaynak: `{source}` · kaynak özeti: `sha256:{digest}` · "
            f"yeniden üret: `{REGENERATE}`\n")


def toml_basic(value: str) -> str:
    return '"' + value.replace("\\", "\\\\").replace('"', '\\"') + '"'


CORE_START, CORE_END = "<!-- core:start -->", "<!-- core:end -->"
CORE_RULE_LINE = re.compile(r"^\d{1,2}\. \S")   # İ5B-FIX-06: '7. **Modül ve kimlik …' at column 0
# İ5B-FIX-09 (v8 audit): the CommonMark raw-HTML openers as a class, not as listed examples — an open tag '<x', a
# closing tag '</x', a comment '<!--', a declaration '<!X', CDATA '<![CDATA[' and a processing instruction '<?'; each
# can also open an HTML block that wraps what follows. Read after comments, fences (before the core) and inline code are
# taken out, so an HTML comment, a fenced example and a tag shown in code stay allowed.
RAW_HTML_OPENER = re.compile(r"<(?:[A-Za-z]|/[A-Za-z]|!--|![A-Za-z]|!\[CDATA\[|\?)")
# İ5B-FIX-10 (C8 audits): not raw HTML — an escaped '<' (İ5B-FIX-16: read by the shared lexer, ESCAPABLE), and a URI
# or an e-mail address in angle brackets is an autolink. The common forms only, not a full CommonMark parser.
AUTOLINK = re.compile(r"<[A-Za-z][A-Za-z0-9+.\-]{1,31}:[^\s<>]*>"
                      r"|<[A-Za-z0-9.!#$%&'*+/=?^_`{|}~\-]+@[A-Za-z0-9](?:[A-Za-z0-9\-]{0,61}[A-Za-z0-9])?"
                      r"(?:\.[A-Za-z0-9](?:[A-Za-z0-9\-]{0,61}[A-Za-z0-9])?)*>")
# İ5B-FIX-10: an inline link's destination and title, an image and a reference definition render no rule text. The
# title is read by its own delimiters with escapes (a '(en, tr)' inside a quoted title stays inside it); a destination
# may hold one level of balanced parentheses and a label one level of brackets — deeper nesting is a declared limit.
_LABEL = r"\[(?:[^\[\]\\]|\\.|\[(?:[^\[\]\\]|\\.)*\])*\]"
_DEST = r"(?:<(?:[^<>\n\\]|\\.)*>|(?:[^\s()<>\\]|\\.|\((?:[^\s()<>\\]|\\.)*\))*)"
_TITLE = r"""(?:"(?:[^"\\]|\\.)*"|'(?:[^'\\]|\\.)*'|\((?:[^()\\]|\\.)*\))"""
LINK_METADATA = re.compile(rf"(!?){_LABEL}(\(\s*{_DEST}(?:\s+{_TITLE})?\s*\))")
RULE_REFERENCE_DEF = re.compile(rf"^ {{0,3}}{_LABEL}:\s*{_DEST}(?:\s+{_TITLE})?\s*$")
METADATA_HIDDEN = " (only inside a link's destination or title, an image or a reference definition)"
NOT_VERIFIED = " (on a rule line with link syntax the check cannot read — not verified)"


def code_spans(text: str, opener=None) -> tuple[list[tuple[int, int]], int | None]:
    """İ5B-FIX-16: the code spans of text, read left to right with the shared lexer (an escape first, then a backtick
    run and its pair, code_span_end), and the offset of a run the lexer cannot read, or None. Every reader that needs
    code spans takes them from here — the rule-line readers, CORE-SPAN, and through the same lexer html_scan."""
    out, i = [], 0
    while i < len(text):
        if text[i] == "\\" and i + 1 < len(text) and text[i + 1] in ESCAPABLE:
            i += 2
        elif text[i] == "`":
            kind, e = code_span_end(text, i, opener or fence_opener)
            if kind == "not verified":
                return out, i
            if kind == "span":
                out.append((i, e))
            i = e
        else:
            i += 1
    return out, None


def mask_code(line: str) -> str:
    """İ5B-FIX-16: the line with its code spans (code_spans) written as 'x', the same length."""
    for a, b in code_spans(line)[0]:
        line = line[:a] + "x" * (b - a) + line[b:]
    return line


def html_scan(text: str) -> str:
    """The text the raw-HTML opener check reads: inline code, escaped characters and autolinks taken out (İ5B-FIX-10).
    İ5B-FIX-16 (Claude Denetim001 C14-F1): code spans and escapes through the shared lexer (code_span_end, the core's
    fence grammar), read left to right — an escaped or unpaired backtick opens no span, so a tag after it is found. A
    span the lexer cannot read is left as text: its tags are found (the core refuses them)."""
    out = list(text)
    i = 0
    while i < len(text):
        if text[i] == "\\" and i + 1 < len(text) and text[i + 1] in ESCAPABLE:
            out[i] = out[i + 1] = " "
            i += 2
        elif text[i] == "`":
            kind, e = code_span_end(text, i, fence_opener)
            if kind == "span":
                for k in range(i, e):
                    if out[k] != "\n":
                        out[k] = " "
                i = e
            else:
                i += len(text[i:]) - len(text[i:].lstrip("`"))
        else:
            link = AUTOLINK.match(text, i) if text[i] == "<" else None
            if link:
                out[i:link.end()] = " " * (link.end() - i)
                i = link.end()
            else:
                i += 1
    return "".join(out)


def known_spans(masked: str) -> list[tuple[int, int]]:
    """İ5B-FIX-12 (Codex Denetim001 C10-F2): the one range rule both readers use for the links and images the check
    knows. An image only when its '!' has an even number of backslashes before it (none included): hidden whole. A '!'
    after an odd number is escaped text, so what follows is a link: only its '(destination "title")' is hidden."""
    out = []
    for m in LINK_METADATA.finditer(masked):
        before = len(masked[:m.start()]) - len(masked[:m.start()].rstrip("\\"))
        out.append((m.start(), m.end()) if m.group(1) and before % 2 == 0 else (m.start(2), m.end(2)))
    return out


def link_metadata(line: str) -> list[tuple[int, int]]:
    """İ5B-FIX-10: the ranges of a rule line that render no text — a link's '(destination "title")', a whole image, and
    the whole line when what follows the number is a reference definition. Inline code is read first and holds none."""
    masked = mask_code(line)
    marker = CORE_RULE_LINE.match(masked)
    if marker and RULE_REFERENCE_DEF.match(masked[marker.end() - 1:]):
        return [(0, len(line))]
    return known_spans(masked)


UNESCAPED_LINK_OPENER = re.compile(r"(?<!\\)(?:\\\\)*(?:!\[|\]\()")


def unreadable_link(line: str) -> bool:
    """İ5B-FIX-10 (Codex): a '](' left on the rule line after inline code and the links and images the check reads are
    taken out — deeper nesting than one level is valid CommonMark the check does not read, so the line proves no
    required text (a refusal, never a pass). A deep link whose visible label holds the rule is refused too.
    İ5B-FIX-11 (Codex, Claude Denetim001 EK-02): an image opener '![' left the same way — a reference image (full,
    collapsed, shortcut) or one inside a visible link label hides its alt text. A known image is taken out whole; of a
    known link only its '(destination "title")', so an image inside its visible label is still found. A '![' or '](' after
    an odd number of backslashes is escaped text and stays allowed; an undefined literal '![x]' is refused too."""
    masked = mask_code(line)
    out, at = [], 0
    for a, b in known_spans(masked):      # İ5B-FIX-12: the same ranges and escape rule as link_metadata
        out += [masked[at:a], " " * (b - a)]
        at = b
    return bool(UNESCAPED_LINK_OPENER.search("".join(out) + masked[at:]))


def core_shape_problem(text: str) -> str | None:
    """İ5B-FIX-11 (Codex, C9 follow-up): the one shape the check reads — every numbered rule line of the core, at its real
    position, in one consecutive block numbered 1..N, after a blank line. A title opened before a rule line (directly or
    through an indented bridge) made that line text of the title, invisible, with write / check 0 / 0; any other shape is
    refused, not interpreted: a loose list, a continuation line between two numbered rules and a second numbered list are
    refused too. A line after the last rule is not part of the block and is not judged here."""
    # İ5B-FIX-12 (Codex Denetim001 C10-F1, Codex root): measured on the source's physical lines, not on extract_core's
    # block — the block loses its edges, so core:start inside a title, or right after a title opener, looked like a
    # block that starts with rule 1. The line before rule 1 must be really blank (the marker line is not)
    raw = text.split("\n")
    start = next(i for i, l in enumerate(raw) if CORE_START in l)
    end = next(i for i, l in enumerate(raw) if CORE_END in l)
    at = [i for i in range(start + 1, end + 1) if CORE_RULE_LINE.match(raw[i])]
    if not at:
        return "no numbered rule line"
    gaps = [i for i, j in zip(at, at[1:]) if j != i + 1]
    if gaps:
        return f"a line between rule {raw[gaps[0]].split('.')[0]} and the next numbered line"
    numbers = [int(raw[i].split(".")[0]) for i in at]
    if numbers != list(range(1, len(at) + 1)):
        return f"numbered {', '.join(map(str, numbers[:12]))}, not 1..{len(at)}"
    if raw[at[0] - 1].strip():
        return "the physical line before rule 1 is not blank"
    return None


def on_rule_line(needle: str, line: str) -> bool:
    """İ5B-FIX-07 (v7 audit): a required text counts on a rule line only where no larger inline code span holds it — a
    rule wrapped whole in a code span is shown, not stated. A short code term (`TenantId`) is the span itself, with or
    without its backticks, and still counts; a text that carries its own short spans crosses them and is not inside.
    İ5B-FIX-10: nor where it touches a link's destination or title, an image or a reference definition, nor on a line
    with link syntax the check cannot read."""
    if needle in line and unreadable_link(line):
        return False
    spans = [(a, b, line[a:b].strip("`")) for a, b in code_spans(line)[0]]
    hidden = link_metadata(line)
    start = line.find(needle)
    while start != -1:
        end = start + len(needle)
        # İ5B-FIX-09: the short-term exception holds only for one token without whitespace (`TenantId`,
        # `.antigravity/AGENTS-REFERENCE.md`); a natural-language phrase that is a span of its own is shown, not stated
        if all(not (a <= start and end <= b) or (inner == needle.strip("`") and not any(c.isspace() for c in inner))
               for a, b, inner in spans) and all(end <= a or b <= start for a, b in hidden):
            return True
        start = line.find(needle, start + 1)
    return False


def in_link_metadata(needle: str, line: str) -> bool:
    """İ5B-FIX-10: some occurrence of needle on the line touches link metadata (for the CORE-RULE message only)."""
    hidden = link_metadata(line)
    start = line.find(needle)
    while start != -1:
        if any(not (start + len(needle) <= a or b <= start) for a, b in hidden):
            return True
        start = line.find(needle, start + 1)
    return False


def extract_core(source: str) -> str:
    """İ5-B: the compact core block of AGENTS.md, without its markers."""
    text = input_text(source)   # review round 5: a generated copy is no core source either
    if text.count(CORE_START) != 1 or text.count(CORE_END) != 1 or text.index(CORE_START) > text.index(CORE_END):
        raise ConfigError(f"{source}: needs exactly one {CORE_START} … {CORE_END} block")
    return text.split(CORE_START, 1)[1].split(CORE_END, 1)[0].strip("\n") + "\n"


def ees_key(block: str | None, key: str, source: str) -> str | None:
    """EES-BAGLAMA-01 (Codex round 1): an EES frontmatter key is present or absent, never silently unreadable — any line
    that names the key (any case, any indent) must be exactly 'key: value' with a lower-case token, no comment or quote."""
    # Codex round 2 (finding 3): presence is the word anywhere in the frontmatter (flow style, quotes, any case), not a
    # line-start pattern; the one supported form is a single line 'key: value' — everything else is an error
    text = block or ""
    mentions = re.findall(rf"(?<![\w-]){key}(?![\w-])", text, re.I)
    if not mentions:
        return None
    exact = re.findall(rf"(?m)^{key}: ([a-z][a-z0-9-]*)$", text)
    if len(mentions) != 1 or len(exact) != 1:
        raise ConfigError(f"{source}: unsupported '{key}' in the frontmatter — write it once, exactly '{key}: <value>' on "
                          "its own line (no flow style, comment, quote, indent or upper case)")
    return exact[0]


def source_tier(block: str | None, source: str) -> str | None:
    tier = ees_key(block, "tier", source)
    if tier is not None and tier not in TIERS:
        raise ConfigError(f"{source}: unknown tier '{tier}' (one of {', '.join(TIERS)})")
    return tier


def tier_fields(tool: str, tier: str | None, own: dict, where: str) -> dict:
    """EES-BAGLAMA-01: the tool's model fields for the source's tier; nothing when the tool has no mapping."""
    if tier is None:
        return {}
    fields = ((TIER_MAP.get(tool) or {}).get(tier) or {}) if tool else {}
    # Codex round 1: the target may not write a model field itself, whether or not the tool has a mapping
    clash = sorted(k for k in own if k in fields or is_model_key(k))
    if clash:
        raise ConfigError(f"{where}: writes {', '.join(clash)} itself although the source has a tier (tier_map decides)")
    return dict(fields)


def render(item: dict, target: dict) -> str:
    source = item["source"]
    text = extract_core(source) if item.get("extract") == "core" else input_text(source)
    block, body = split_frontmatter(text)
    body = body.lstrip("\n")
    parts = item.get("compose") or []
    if parts:
        # EES-BAGLAMA-01: the role cards first, then the source body; the hash covers every part
        cards = [input_text(p) for p in parts]
        body = "\n".join(c.rstrip("\n") + "\n" for c in cards) + "\n" + body
        digest = source_hash("".join(cards) + text)
        source = " + ".join(parts + [source])
    else:
        digest = source_hash(text)
    card = ees_key(block, "card", item["source"])
    if card and (not parts or parts[-1] != f"{CARDS_DIR}/{card}.md"):
        raise ConfigError(f"{item['source']}: says 'card: {card}' but the manifest composes {parts or 'no card'}")
    tier = source_tier(block, item["source"])
    # Codex round 2 (finding 4): a tier forbids the target's own model fields for every kind; only an agent gets mapped
    # fields (a skill runs in the session that calls it)
    tool_for_map = target["tool"] if item["kind"] == "agent" else None
    fmt = target.get("format")

    if item["kind"] == "agent":
        missing = [s for s in frontmatter_list(block, "skills")
                   if not any(rel(f"{r}/{s}/SKILL.md").is_file() for r in SKILL_ROOTS)]
        if missing:
            raise ConfigError(f"{source} names skills that do not exist under {' or '.join(r + '/' for r in SKILL_ROOTS)}: "
                              f"{', '.join(missing)}")

    if fmt == "codex-agent-toml":
        fields = dict(target.get("fields") or {})
        fields.update(tier_fields(tool_for_map, tier, fields, target["path"]))
        for key in ("name", "description"):
            if not str(fields.get(key, "")).strip():
                raise ConfigError(f"{target['path']}: codex agent needs a non-empty '{key}'")
        instructions = generated_line(source, digest) + "\n" + body
        if "'''" in instructions:
            raise ConfigError(f"{source}: body contains ''' and cannot be a TOML literal string")
        out = [f"# Generated by {SCRIPT} from {source} (sha256:{digest}). Do not edit.",
               f"# Regenerate: {REGENERATE}"]
        out += [f"{k} = {toml_basic(str(v))}" for k, v in fields.items()]
        out.append("developer_instructions = '''")
        out.append(instructions.rstrip("\n"))
        out.append("'''")
        return "\n".join(out) + "\n"

    if fmt != "markdown":
        raise ConfigError(f"{target['path']}: unknown format '{fmt}'")

    fm = target.get("frontmatter")
    if isinstance(fm, dict):
        fm = {**fm, **tier_fields(tool_for_map, tier, fm, target["path"])}
    elif tier is not None and fm == "from-source":
        raise ConfigError(f"{target['path']}: a source with a tier needs a frontmatter dict in the manifest")
    if fm == "from-source":
        if block is None:
            raise ConfigError(f"{source}: target asks for the source frontmatter but the source has none")
        head = "---\n" + block + "\n---\n"
    elif isinstance(fm, dict):
        if target["tool"] == "claude-code" and item["kind"] == "agent":
            for key in ("name", "description"):
                if not str(fm.get(key, "")).strip():
                    raise ConfigError(f"{target['path']}: Claude Code agent needs a non-empty '{key}'")
        if target["tool"] == "antigravity":
            if fm.get("trigger") not in ANTIGRAVITY_TRIGGERS:
                raise ConfigError(f"{target['path']}: Antigravity silently drops a rule without a valid trigger")
            if fm["trigger"] == "glob" and not (fm.get("globs") or fm.get("glob")):
                raise ConfigError(f"{target['path']}: trigger 'glob' needs 'globs'")
        head = emit_frontmatter(fm)
    else:
        head = ""
    return (head + "\n" if head else "") + generated_line(source, digest) + "\n" + body.rstrip("\n") + "\n"


def check_instruction_budget(manifest: dict, planned: dict[str, str] | None = None) -> tuple[list[str], list[str]]:
    """İ5-B: size budget, required headings and core rules, forbidden patterns and dead links in the instruction files.
    Returns (problems, warnings).

    `planned` maps a generated target's path to the text this run would write there. Such a file is measured as it
    WOULD be written, not as it lies on disk (rule round 2026-12-03): measured on disk, an adapter that grew past its
    limit was written first and refused afterwards, and from then on the oversize (or missing) file on disk stopped the
    very run that would have repaired it. A difference between disk and plan is DRIFT, reported by main()."""
    planned = planned or {}
    budget = manifest.get("instruction_budget") or {}
    problems: list[str] = []
    warnings: list[str] = []
    specs = [dict(spec) for spec in budget.get("files", [])]
    for path, (max_lines, max_bytes) in CARD_FLOORS.items():   # the cards' floor: the manifest may only tighten it
        spec = next((x for x in specs if x["path"] == path), None)
        if spec is None:
            specs.append({"path": path, "max_lines": max_lines, "max_bytes": max_bytes})
        else:
            spec["max_lines"] = min(spec.get("max_lines", max_lines), max_lines)
            spec["max_bytes"] = min(spec.get("max_bytes", max_bytes), max_bytes)
    for spec in specs:
        path = spec["path"]
        if path in planned:
            raw = planned[path].encode("utf-8").replace(b"\r\n", b"\n")
        else:
            p = rel(path)
            if not p.is_file():
                problems.append(f"MISSING {path} (instruction file)")
                continue
            raw = p.read_bytes().replace(b"\r\n", b"\n")
        text = raw.decode("utf-8")
        size = len(raw)
        lines = len(text.splitlines())   # a lone CR (or another line separator) ends a line too
        if lines > spec.get("max_lines", 10 ** 9):
            problems.append(f"OVERLINES {path} has {lines} lines; limit {spec['max_lines']}")
        if size > spec.get("max_bytes", 10 ** 9):
            note = " (Antigravity truncates AGENTS.md at 24000)" if path == "AGENTS.md" else ""
            problems.append(f"OVERSIZE {path} is {size} bytes; limit {spec['max_bytes']}{note}")
        elif size > spec.get("warn_bytes", 10 ** 9):
            warnings.append(f"WARN {path} is {size} bytes; warning threshold {spec['warn_bytes']}")
        # İ5B-FIX-04 (Codex): a required heading is a level-2 heading of the visible text outside fenced code — one kept
        # only inside an HTML comment or a code block is lost (the same reader as required_sections)
        heads = list(level2_sections(visible_text(text)))
        for heading in spec.get("required_headings", []):
            if not any(h == heading or (h.startswith(heading) and h[len(heading)].isspace()) for h in heads):
                hidden = (" (only inside an HTML comment)" if heading_in_comment(heading, text) else
                          (unreadable_html(text) or " (only inside a code block)") if re.search(rf"(?m)^## {re.escape(heading)}(?:\s|$)", text) else "")
                problems.append(f"HEADING {path} lost '## {heading}'{hidden} (AGENTS.md §-references would break)")
        problems += section_problems(path, text, spec.get("required_sections", []))
        for pattern in spec.get("forbidden_regex", []):
            if re.search(pattern, text):
                problems.append(f"FORBIDDEN {path} matches {pattern!r}")
        for line, token in forbidden_imports(text, spec.get("forbidden_import", [])):
            problems.append(f"FORBIDDEN {path}:{line} imports {token} (only the core block is loaded; see adapters.json)")
    core = budget.get("core")
    if core:
        try:
            block = extract_core(core["source"])
        except ConfigError as e:
            problems.append(f"CORE {e}")
        else:
            visible, comments, _, core_scan = scan_comments(block)   # İ5B-FIX-14: comments masked outside fences (the core's grammar)
            ruled = outside_fenced_code(visible)      # İ5B-FIX-05: a rule only inside a fence is not a rule
            # İ5B-FIX-06 (F5): only a numbered rule line at column 0 is a binding place, and no raw HTML anywhere in it
            # İ5B-FIX-16: the shared lexer, on the block with only its comments masked — the core view hides what follows a
            # span the lexer cannot read, and that span is itself the problem to report
            only_comments = "".join(" " if any(x <= k < y for x, y in comments) and ch != "\n" else ch for k, ch in enumerate(block))
            found, unread = code_spans(only_comments)
            spans = [only_comments[a:b] for a, b in found if "\n" in only_comments[a:b]] + ([only_comments[unread:unread + 30]] if unread is not None else [])
            if spans:
                problems.append(f"CORE-SPAN {core['source']} core block holds an inline code span across lines "
                                f"({spans[0][:30]!r}…) — a rule inside code is not a rule")
            tags = [m.group(0) for m in RAW_HTML_OPENER.finditer(html_scan(visible))]
            if tags:
                problems.append(f"CORE-HTML {core['source']} core block holds raw HTML outside inline code ({', '.join(t[:20] for t in tags[:3])}) "
                                "— a rule inside HTML is not a rule")
            # İ5B-FIX-07 (v7 audit): a container opened before core:start wraps the block the check reads — the text
            # from the start of the file to core:start holds no raw HTML either (after the core the document is free)
            intro = read_text(core["source"]).split(CORE_START, 1)[0]
            outer = [m.group(0) for m in RAW_HTML_OPENER.finditer(html_scan(outside_fenced_code(scan_comments(intro)[0])))]
            if outer:
                problems.append(f"CORE-HTML {core['source']} before the core block holds raw HTML outside inline code "
                                f"({', '.join(t[:20] for t in outer[:3])}) — a container around the core hides its rules")
            rule_lines = [l for l in ruled.split("\n") if CORE_RULE_LINE.match(l)]
            shape = core_shape_problem(read_text(core["source"]))   # İ5B-FIX-12: the source's physical lines
            context = core_context_problem(read_text(core["source"]))   # İ5B-FIX-13: the context at core:start
            if context:
                problems.append(f"CORE-CONTEXT {core['source']} {context} — no required text is verified")
            if shape:
                problems.append(f"CORE-SHAPE {core['source']} the numbered rule lines are not one consecutive list 1..N after "
                                f"a blank line ({shape}) — no required text is verified")
            for needle in core.get("required_text", []):
                if not any(on_rule_line(needle, l) for l in rule_lines):
                    hidden = (" (after a code span or comment the check cannot read — not verified)"
                              if core_scan["not_verified"] is not None and needle in block[core_scan["not_verified"]:] else
                              NOT_VERIFIED if any(needle in l and unreadable_link(l) for l in rule_lines) else
                              METADATA_HIDDEN if any(in_link_metadata(needle, l) for l in rule_lines) else
                              " (only inside inline code)" if any(needle in l for l in rule_lines) else
                              " (not on a numbered core rule line)" if needle in ruled else
                              " (only inside a code block)" if needle in visible else
                              " (only inside an HTML comment)" if needle in block else "")
                    problems.append(f"CORE-RULE {core['source']} core block lost: {needle!r}{hidden}")
    for path in budget.get("link_check", []):
        p = rel(path)
        if not p.is_file():
            # İ5B-FIX-01 (independent audit 2026-10-17, finding 02): a listed file that is gone is a problem, not a file
            # to skip — deleting .antigravity/AGENTS-REFERENCE.md would otherwise lose the moved text with a clean check.
            problems.append(f"MISSING {path} (link_check)")
            continue
        for target in link_targets(p.read_text(encoding="utf-8")):
            if not target or re.match(r"(https?:|mailto:|#)", target):
                continue
            if not (p.parent / target.split("#", 1)[0]).exists():
                problems.append(f"DEADLINK {path} -> {target}")
    return problems, warnings


def canonical(path, where: str) -> str:
    """A repository path in its one written form: no './', '..', '//', trailing '/', backslash, backtick (it ends the
    source name in a generated header) or absolute path."""
    if (not isinstance(path, str) or not path or not path.isascii() or CONTROL_CHARS.search(path) or "\\" in path
            or "`" in path or path.startswith("/") or re.match(r"^[A-Za-z]:", path) or posixpath.normpath(path) != path
            or path.split("/")[0] == ".."):
        raise ConfigError(f"{MANIFEST}: {where} {path!r} is not a canonical repository path")
    return path


def is_ees(path: str) -> bool:
    return path.lower().startswith(".ees/")


def generated_input(path: str) -> str | None:
    """Review round 3: why an input path (source or compose part) is a generated file, or None. Compared in lower case, as
    the boundary is (case-insensitive file systems); the path is already canonical."""
    low = path.lower()
    if any(low == d or low.startswith(d + "/") for d in MANAGED_DIRS):
        return "it lies in a managed folder the generator writes"
    return None


def input_text(path: str) -> str:
    """Review round 3: an input as read_text gives it, refused when it holds a generated header line (a copy of an
    adapter would carry its cards and its origin out of the pilot boundary under a source's name)."""
    text = read_text(path)
    if GENERATED_MARK in text:
        raise ConfigError(f"{path}: holds a generated copy's header line; a source is never generated — use the file it was "
                          "generated from")
    return text


def target_name(item: dict, target: dict) -> str | None:
    fm = target.get("frontmatter")
    if isinstance(target.get("fields"), dict):
        return target["fields"].get("name")
    if isinstance(fm, dict):
        return fm.get("name")
    if fm == "from-source":
        m = re.search(r"(?m)^name:[ \t]*(\S+)[ \t]*$", split_frontmatter(read_text(item["source"]))[0] or "")
        return m.group(1) if m else None
    return None


def validate_manifest(data: dict) -> None:
    """Everything that must hold before a single adapter is written (EES-BAGLAMA-01 adds the pilot boundary)."""
    if tuple(data.get("managed_dirs", ())) != MANAGED_DIRS:
        raise ConfigError(f"{MANIFEST}: managed_dirs must be exactly {list(MANAGED_DIRS)} (fixed in the generator)")
    paths = [t["path"] for i in data["items"] for t in i["targets"]]
    if len(paths) != len(set(paths)):
        raise ConfigError(f"{MANIFEST}: two targets share one path")
    for p in paths:
        if not any(p.startswith(d + "/") for d in data["managed_dirs"]):
            raise ConfigError(f"{MANIFEST}: target {p} is outside managed_dirs")
    names: dict = {}
    for item in data["items"]:
        if item.get("kind") not in KINDS:
            raise ConfigError(f"{MANIFEST}: item {item.get('id')} has unknown kind {item.get('kind')!r} (one of {', '.join(KINDS)})")
        canonical(item["source"], f"item {item.get('id')} source")
        parts = item.get("compose", [])
        if not isinstance(parts, list):
            raise ConfigError(f"{MANIFEST}: item {item.get('id')} compose must be a list")
        for part in parts:
            canonical(part, f"item {item.get('id')} compose part")
        # review round 3: a generated file is never an input — its origin (.ees/ or not) would be lost
        for role, inp in [("source", item["source"])] + [("compose part", p) for p in parts]:
            why = generated_input(inp)
            if why:
                raise ConfigError(f"{MANIFEST}: item {item.get('id')} {role} {inp} is a generated file ({why}); a source is "
                                  "never generated — use the file it was generated from")
        ees = is_ees(item["source"]) or any(is_ees(p) for p in parts)
        if ees and item.get("extract") == "core":
            raise ConfigError(f"{MANIFEST}: pilot boundary — the always-loaded core block may not come from .ees/")
        for t in item["targets"]:
            path = canonical(t["path"], f"item {item.get('id')} target")
            prefixes = TOOL_PREFIXES.get(t.get("tool"))
            if not prefixes or not path.startswith(prefixes):
                raise ConfigError(f"{MANIFEST}: {path}: tool {t.get('tool')!r} is unknown or does not write there "
                                  f"(allowed: {TOOL_PREFIXES})")
            if path.endswith(".sync-tmp"):
                raise ConfigError(f"{MANIFEST}: {path}: the '.sync-tmp' ending is reserved for the generator")
            for field in ("frontmatter", "fields"):
                values = t.get(field)
                if isinstance(values, dict) and len({str(k).lower() for k in values}) != len(values):
                    raise ConfigError(f"{MANIFEST}: {path}: {field} has two keys that differ only in letter case")
                if isinstance(values, dict):
                    for k, v in values.items():
                        if not HEADER_KEY.fullmatch(str(k)):
                            raise ConfigError(f"{MANIFEST}: {path}: {field} key {k!r} is not a plain name")
                        for x in (v if isinstance(v, list) else [v]):
                            if not isinstance(x, (str, bool)) or (isinstance(x, str) and CONTROL_CHARS.search(x)):
                                raise ConfigError(f"{MANIFEST}: {path}: {field}.{k} must be text without line breaks or "
                                                  "control characters (or true / false)")
                            if isinstance(x, str) and GENERATED_PHRASE.lower() in x.lower():
                                raise ConfigError(f"{MANIFEST}: {path}: {field}.{k} holds the generated header phrase "
                                                  f"'{GENERATED_PHRASE}'; only the generator writes it")
            unused = {"markdown": "fields", "codex-agent-toml": "frontmatter"}.get(t.get("format"))
            if unused and unused in t:
                raise ConfigError(f"{MANIFEST}: {path}: format {t['format']} does not use '{unused}' — remove it")
            low = path.lower()
            leaf = low.rsplit("/", 1)[-1]
            if leaf in AUTO_LOADED_FILES:
                raise ConfigError(f"{MANIFEST}: {path}: no adapter is generated under the name of a file tools load by itself")
            head = emit_frontmatter(t["frontmatter"]) if isinstance(t.get("frontmatter"), dict) else None
            if ees and loads_by_itself(path, lambda _p: head):   # any start place, nested start folders too
                raise ConfigError(f"{MANIFEST}: pilot boundary — {item.get('id')} (.ees/) may not be generated to {path}, "
                                  "which a session loads or calls by itself")
            name = target_name(item, t)
            if ees and "/skills/" in low and \
                    (not isinstance(t.get("frontmatter"), dict) or t["frontmatter"].get("disable-model-invocation") is not True):
                raise ConfigError(f"{MANIFEST}: {path}: a pilot skill must not be called by the model itself "
                                  "(disable-model-invocation: true)")
            if ees:
                if t.get("frontmatter") == "from-source":
                    raise ConfigError(f"{MANIFEST}: {path}: an .ees/ item writes its frontmatter in the manifest")
                segments = path.split("/")
                entry = segments[-2] if segments[-1] == "SKILL.md" else segments[-1]
                if not (str(item.get("id", "")).startswith(PILOT_PREFIX) and str(name or "").startswith(PILOT_PREFIX)
                        and entry.startswith(PILOT_PREFIX)):
                    raise ConfigError(f"{MANIFEST}: {path}: a pilot entry point needs the '{PILOT_PREFIX}' prefix in its id, "
                                      f"name ({name!r}) and path")
                if low.startswith(".claude/skills/") and not segments[2].lower().startswith(PILOT_PREFIX):
                    raise ConfigError(f"{MANIFEST}: {path}: a pilot skill lives in its own '{PILOT_PREFIX}' skill folder, not "
                                      f"in {segments[2]!r}")
            if name:
                for tool in t["tool"].split("+"):   # 'codex+antigravity' shares the name space of 'codex'
                    key = (tool, str(name).lower())   # one name per tool, whatever the kind or letter case
                    if key in names and names[key] != item.get("id"):
                        raise ConfigError(f"{MANIFEST}: name {name!r} ({tool} {item['kind']}) is used by {names[key]} and "
                                          f"{item.get('id')}")
                    names[key] = item.get("id")


def generated_header(content: str, fmt: str) -> dict:
    """Codex round 2: read back the keys the generator really wrote — the Markdown frontmatter or the TOML lines before
    developer_instructions — so the checks see what a tool will load, not what the manifest says."""
    keys: dict = {}
    if fmt == "codex-agent-toml":
        head = content.split("developer_instructions = " + "'" * 3, 1)[0]
        for line in head.split("\n"):
            if not line or line.startswith("# "):
                continue
            m = re.fullmatch(r'([A-Za-z_][A-Za-z0-9_-]*) = "((?:[^"\\]|\\.)*)"', line)
            if not m:
                raise ConfigError(f"unreadable TOML header line {line!r}")
            if m.group(1).lower() in {k.lower() for k in keys}:
                raise ConfigError(f"key {m.group(1)!r} written twice (case-insensitive)")
            keys[m.group(1)] = m.group(2).replace('\\"', '"').replace("\\\\", "\\")
        return keys
    if not content.startswith("---\n"):
        return keys
    block = content[4:content.find("\n---\n", 4)]
    for line in block.split("\n"):
        if re.fullmatch(r"  - \S.*", line):
            continue                      # an item of the list key above (paths of a rule)
        m = re.fullmatch(r"([A-Za-z_][A-Za-z0-9_-]*):(?: (.*))?", line)
        if not m:
            raise ConfigError(f"unreadable frontmatter line {line!r}")
        value = (m.group(2) or "").strip()
        if len(value) >= 2 and value[0] == value[-1] == '"':
            value = value[1:-1].replace('\\"', '"').replace("\\\\", "\\")
        if m.group(1).lower() in {k.lower() for k in keys}:
            raise ConfigError(f"key {m.group(1)!r} written twice (case-insensitive)")
        keys[m.group(1)] = value
    return keys


def validate_outputs(manifest: dict, planned: list) -> None:
    """Codex round 2 (structural): every output is checked as it will really be written, before the first write.
    (a) the real path: no symbolic link in the target or any parent, the resolved path inside the repository and inside a
        managed folder, and for an .ees item the forbidden places judged on the resolved path; (b) the real name: read
        from the generated text, 'ees-' for a pilot entry point, one name per tool family and kind; (c) the model: when
        the source has a tier, the generated model fields are exactly the ones the tier gives (none for a skill)."""
    root_real = Path(os.path.realpath(ROOT))
    managed_real = [Path(os.path.realpath(ROOT.joinpath(*d.split("/")))) for d in manifest["managed_dirs"]]
    names: dict = {}

    def resolved(path: str, what: str) -> str:
        real = Path(os.path.realpath(ROOT.joinpath(*path.split("/"))))
        try:
            return real.relative_to(root_real).as_posix()
        except ValueError:
            raise ConfigError(f"{path}: the {what} resolves outside the repository ({real})") from None

    # review round 3: the inputs on their resolved paths — never in a managed folder (every target lies in one)
    managed_low = {m.relative_to(root_real).as_posix().lower() for m in managed_real if root_real in m.parents}
    for item in {id(i): i for i, _, _ in planned}.values():
        for inp in [item["source"]] + list(item.get("compose", [])):
            low = resolved(inp, "input").lower()
            if any(low == m or low.startswith(m + "/") for m in managed_low):
                raise ConfigError(f"{inp}: an input of {item.get('id')} resolves to a generated file ({low}); a source is "
                                  "never generated")
    for item, target, content in planned:
        path = target["path"]
        probe = ROOT
        for part in path.split("/"):
            probe = probe / part
            if probe.is_symlink():
                raise ConfigError(f"{path}: the target goes through a symbolic link ({probe.relative_to(ROOT).as_posix()})")
        full = ROOT.joinpath(*path.split("/"))
        if full.exists() and not full.is_file():
            raise ConfigError(f"{path}: the target exists and is not a file")
        if full.is_file() and full.stat().st_nlink > 1:
            raise ConfigError(f"{path}: the target is a hard link (another name for the same file)")
        real = Path(os.path.realpath(full))
        try:
            real_rel = real.relative_to(root_real).as_posix()
        except ValueError:
            raise ConfigError(f"{path}: the target resolves outside the repository ({real})") from None
        if not any(m in real.parents for m in managed_real):
            raise ConfigError(f"{path}: the target resolves outside the managed folders ({real_rel})")
        low = real_rel.lower()
        ees = is_ees(item["source"]) or any(is_ees(p) for p in item.get("compose", []))
        if low.rsplit("/", 1)[-1] in AUTO_LOADED_FILES:
            raise ConfigError(f"{path}: the target resolves to a file tools load by itself ({real_rel})")
        if ees and loads_by_itself(real_rel, lambda _p: content):   # the planned text decides a pilot skill
            raise ConfigError(f"pilot boundary — {item.get('id')} (.ees/) would be written to {real_rel}, which a session "
                              "loads or calls by itself")
        try:
            header = generated_header(content, target.get("format", ""))
        except ConfigError as e:
            raise ConfigError(f"{path}: {e}") from None
        name = next((v for k, v in header.items() if k.lower() == "name"), None)
        if ees and not str(name or "").startswith(PILOT_PREFIX):
            raise ConfigError(f"{path}: the generated name {name!r} lacks the '{PILOT_PREFIX}' prefix of a pilot entry point")
        if name:
            for tool in target["tool"].split("+"):
                key = (tool, name.lower())
                if key in names and names[key] != item.get("id"):
                    raise ConfigError(f"{path}: the generated name {name!r} ({tool}) is also used by {names[key]}")
                names[key] = item.get("id")
        block = split_frontmatter(read_text(item["source"]))[0] if item.get("extract") != "core" else None
        tier = source_tier(block, item["source"])
        if tier is not None:
            want = ((TIER_MAP.get(target["tool"]) or {}).get(tier) or {}) if item["kind"] == "agent" else {}
            have = {k: v for k, v in header.items() if is_model_key(k)}
            if have != {k: str(v) for k, v in want.items()}:
                raise ConfigError(f"{path}: model fields {have} differ from what tier '{tier}' gives ({want})")


def check_budget_types(data: dict) -> None:
    """Blind review after round 6, Ö2/D4: a budget limit is an integer — NaN, Infinity, text, null or true / false would
    switch the comparison off or crash it."""
    for spec in (data.get("instruction_budget") or {}).get("files", []):
        for key in ("max_lines", "max_bytes", "warn_bytes"):
            if key in spec and type(spec[key]) is not int:
                raise ConfigError(f"{MANIFEST}: instruction_budget {spec.get('path')!r} {key} must be an integer, not "
                                  f"{spec[key]!r}")


def load_manifest() -> dict:
    try:
        data = json.loads(read_text(MANIFEST))
    except json.JSONDecodeError as e:
        raise ConfigError(f"{MANIFEST}: invalid JSON ({e})") from e
    validate_manifest(data)
    check_budget_types(data)
    global SKILL_ROOTS, TIER_MAP
    SKILL_ROOTS = list(data.get("skill_roots") or [".antigravity/skills"])
    TIER_MAP = data.get("tier_map") or {}
    for tool, tiers in TIER_MAP.items():
        if tool == "about":
            continue
        unknown = sorted(set(tiers) - set(TIERS))
        if unknown:
            raise ConfigError(f"{MANIFEST}: tier_map.{tool} has unknown tier {', '.join(unknown)}")
    return data


def main() -> int:
    if hasattr(sys.stdout, "reconfigure"):
        sys.stdout.reconfigure(encoding="utf-8", errors="replace")
    parser = argparse.ArgumentParser(description="Generate or check tool adapters listed in .ees/adapters.json")
    parser.add_argument("--check", action="store_true", help="write nothing; exit 1 on any difference")
    args = parser.parse_args()

    try:
        manifest = load_manifest()
        planned = [(item, t, render(item, t)) for item in manifest["items"] for t in item["targets"]]
        validate_outputs(manifest, planned)   # Codex round 2: on the real outputs, before anything is written
        check_imports(planned)                # review round 5 (P1): no import chain from a self-loaded file into .ees/
        expected = {t["path"]: (" + ".join(item.get("compose", []) + [item["source"]]), content)
                    for item, t, content in planned}
    except (ConfigError, KeyError) as e:
        print(f"ERROR {e}")
        return 2

    # İ5B-FIX-03 (V4B-B5): the instruction budget is read before anything is written — a budget problem writes nothing.
    # Rule round 2026-12-03: a generated target is measured as this run would write it, so an oversize adapter is
    # refused BEFORE the write and an oversize or missing adapter on disk no longer stops the run that repairs it.
    budget_problems, budget_warnings = check_instruction_budget(
        manifest, {path: content for path, (_, content) in expected.items()})
    if budget_problems and not args.check:
        for line in budget_warnings + budget_problems:
            print(line)
        print(f"FAIL {len(budget_problems)} instruction budget problem(s); nothing written")
        return 1
    problems: list[str] = []
    # blind check 4: stray files are found before the first write, so a refused run writes nothing
    for managed in manifest["managed_dirs"]:
        base = rel(managed)
        if not base.is_dir():
            continue
        for f in sorted(p for p in base.rglob("*") if p.is_file() or p.is_symlink()):
            r = f.relative_to(ROOT).as_posix()
            # F2: macOS Finder writes .DS_Store into folders it shows; a plain file of that name is not an instruction
            if r not in expected and not (f.name == ".DS_Store" and f.is_file() and not f.is_symlink()):
                problems.append(f"UNMANAGED {r} is in a tool discovery folder but not in {MANIFEST}")
    if problems and not args.check:
        for line in problems:
            print(line)
        print(f"FAIL {len(problems)} adapter problem(s); nothing written")
        return 1
    for path, (source, content) in expected.items():
        target = rel(path)
        if args.check:
            if not target.is_file():
                problems.append(f"MISSING {path} (source {source}; run {REGENERATE})")
            elif target.read_text(encoding="utf-8").replace("\r\n", "\n") != content:
                problems.append(f"DRIFT {path} differs from source {source}; run {REGENERATE}")
        else:
            target.parent.mkdir(parents=True, exist_ok=True)
            fd, tmp = tempfile.mkstemp(dir=target.parent, prefix=".", suffix=".sync-tmp")   # O_EXCL: a fresh name
            try:
                with os.fdopen(fd, "w", encoding="utf-8", newline="\n") as fh:
                    fh.write(content)
                os.replace(tmp, target)   # a new file: never written through a link that appeared after the check
            except BaseException:
                if os.path.exists(tmp):
                    os.unlink(tmp)
                raise
            print(f"wrote {path}")

    problems += budget_problems
    for line in budget_warnings:
        print(line)
    for line in problems:
        print(line)
    if problems:
        print(f"FAIL {len(problems)} adapter problem(s)")
        return 1
    print(f"OK {len(expected)} adapter(s) match their sources")
    return 0


if __name__ == "__main__":
    sys.exit(main())
