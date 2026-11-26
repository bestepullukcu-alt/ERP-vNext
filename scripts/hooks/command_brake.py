#!/usr/bin/env python3
"""EES 2.4 command brake -- a Claude Code PreToolUse hook (2026-11-09).

Why: the agents on a machine run under the same GitHub account as the person. Until the agents get their own
identity (EES 2.11, deferred), nothing on GitHub can tell an agent's approval or merge from the person's. This hook
stops irreversible and approval-like actions BEFORE they run (GOAL red lines R1, R3; AGENTS.md core rule 8).

Decisions (Claude Code hook protocol: JSON on stdout, exit 0):
  deny -- a person does this, not an agent: merge or approve a PR (also via `gh api`, GraphQL or auto-merge),
          push to main/master (also `HEAD`/`@` while on main), force push (`-f`, `+ref`, `--force*`), delete a
          remote branch, push tags / --all / --mirror, create a release, change repository settings or branch
          protection, kill processes by name, bulk staging (`git add -A` / `--all` / `.`), `git commit` while on
          main/master (also via `git -C <dir>`), shallow fetch/pull (`--depth`, `--shallow-since`, `--shallow-exclude`),
          skipping the git hooks (`git commit --no-verify` / `-n`) and changing `core.hooksPath`.
  ask  -- destructive local git commands; the person decides each time.
  (no output) -- everything else.

The command is tokenised with shlex, so text inside a commit message or a grep pattern is never mistaken for a
command; a pre-pass drops shell comments (an unquoted `#` at a word start, to the end of its line) and keeps quoted
operator characters inside their word. `bash -c "..."`, `env`, `nohup`, `sudo`, `xargs`, `time` wrappers, `git -C <dir>`
and the wrappers' own directory options (`env -C`/`--chdir`, `sudo -D`/`--chdir`) are followed.
Directory (C1, 2026-11-25): `cd`/`pushd`/`popd` move it for later commands of the same shell (`;`, `&&`, `||`,
`eval`, and `{ }`, `if`, loops, `case` that are neither piped nor sent to the background); a `( ... )` subshell, a
`bash -c` shell, every element of a pipeline (`|`, `|&`) and an and-or list sent to the background with `&` start
from it and their moves end with them; a command inside such an element is judged where the element took it. A leading `~`, `$HOME` or `${HOME}` is the brake's own home; `~user`, other `$VAR`,
globs, `cd -` or no operand make it unknown: the branch is unknown and the branch rules pass (fail-open)
until an absolute `cd`; `$PWD`, `$(pwd)` and `$(git rev-parse --show-toplevel)` are worked out, any other command
substitution in a directory word makes it unknown. Every branch rule (push, commit, also `git -C`) reads this directory. Leading `if`, `then`,
`elif`, `else`, `do`, `while`, `until`, `!`, `{`, `}` of a command are skipped, so the command after them is judged.
Input that cannot be parsed passes (fail-open) so that the brake never stops ordinary work, unless it holds git, gh
or kill: then it is refused (2026-11-26; a text the shell reads and the brake does not must not carry a commit).
An unquoted carriage return (a CRLF text) is refused the same way for bash and zsh, which keep it in the word; only
for the PowerShell tool does CRLF end a line.
Enabled for everyone who opens the repository by .claude/settings.json (PreToolUse for SHELL_TOOLS and DENY_MCP;
the first python3/python that is 3.7+ is chosen before it runs, never re-run; a checkout without this file passes; output is ASCII).
Known limit: a person can switch hooks off locally -- this is a net against agent habit, not against intent.
Known limits of the three local rules (2026-11-25): `git add :/`, `git add *` and `git commit -a` are not bulk-staging
matches; the branch rules do not read `--git-dir` or `GIT_DIR=` (fail-open); `cd` into a folder that does not exist yet
or is not a repository passes; a conditional `cd` (`cd x || y`, `a || cd x`, `a && cd x`) is assumed to have run, and so is every branch of
`if`/`elif`/`else` and every `case` clause, in order (the directory after the compound is the last `cd` written in it);
the two shells can also take different branches there (`pushd -n` and `popd -n` succeed in bash and fail in zsh);
a function body is judged but its `cd` does not move the directory, and a later call of the function is not followed
(the directory stays what it was); a definition is recognised also after `{`, reserved words, `!` and `time`; nested `case` patterns are not tracked; `git commit --help` on main is refused; `env -S` strings are not followed; the escapes inside a `$'...'` word are not decoded (`$'\x2dn'`);
a heredoc body line is read as a command, so a body line such as `git add .` is refused (deliberate: the body of
`bash <<EOF` does run).
Second net (owner's decision, 2026-11-26): scripts/hooks/git-pre-commit.sh, installed once per clone by
scripts/ees/git_hooks.py, refuses a commit on main/master inside git itself, whatever the command text was. This brake
stays the first, early net for commits and the only one for the gh rules; where its reading of a text fails on
`git commit` (the limits written here), the hook decides. That is why the brake refuses `--no-verify` and a changed
hooks path (also through `GIT_CONFIG_KEY_n` / `GIT_CONFIG_PARAMETERS` / `--config-env`), the ways an agent's retry
habit would switch the hook off, and asks about `git config alias.<x> ...`. Not followed (intent, not habit): an
existing git alias, an option hidden in a variable (`git commit $FLAGS`), `include.path`, `GIT_CONFIG_GLOBAL`.
Neither net stops a local merge, fast-forward, reset or `git update-ref` that moves main (no `git commit` runs).
Branch (2026-11-26): read with `git symbolic-ref` (a main without a commit yet and a tag named main do not mislead
it). An in-text `git checkout` / `git switch` puts that checkout on the named branch for the commands after it
(`git checkout -b x && git commit` from main passes, `git switch main && git commit` is refused): assumed to have
succeeded, except that creating a branch that exists already is known to fail; `git checkout <word>` counts only for
main/master or an existing local branch (else the word may be a file), `-` and `@{-1}` are the branch the text
itself left; a branch that another worktree holds cannot be checked out, the checkout stays where it is (unless
the text moved that worktree off it first, or says `--ignore-other-worktrees`); `git branch <name>` makes a branch a
later `git checkout <name>` can reach, `git branch -m <new>` renames the current one; `git checkout <word>` also
counts when exactly one remote has a branch of that name and no file has it, and `--track <remote>/<name>` makes
<name>. A line such
as `git switch main` in a here-document body moves a branch only when a shell reads that body (`bash <<EOF`), not in
a document written with `cat > file <<EOF` (it is still refused if it is a refused command). A command substitution
(`$( )`, backticks), also inside double quotes or as a here-string word, is judged as a shell of its own; a
here-document body inside it is data (the usual commit-message form), so a quote character there no longer ends the
outer quote; when its word is not quoted (`<<EOF`) the substitutions in the body are judged, the shell runs them.
A loop body is judged once, as its first pass (`for ...; do git commit; cd x; done` is not seen).
A git or gh command after a program the brake does not know (`arch -arm64 git ...`, `caffeinate gh ...`) is judged
as that command; after echo, printf, grep and the other TEXT_TOOLS the word is text. An `xargs -I{}` placeholder in
a directory word is an unknown directory. A shell fed from a pipe is asked about also by path (`| /bin/sh`, `| env sh`).
Two shells (2026-11-26): the tool runs zsh on macOS and bash elsewhere, and the two do not always end in the same
directory. Measured in bash 3.2 and zsh 5.9: where they agree the directory is followed; where they differ it is SPLIT
and `git commit` / `git push` are refused until an absolute `cd` or `git -C <absolute dir>`: the last element of a
pipeline that moved (zsh runs it in the current shell); an and-or list sent to the background whose earlier pipelines
moved (zsh sends only the last one); `chdir`, `noglob cd`, `nocorrect cd` (zsh only), `command cd` (bash only); `cd`
with an option other than -L/-P, with two operands or with `+N`; `pushd` alone on an empty stack, pushd/popd with `-n`
(except `pushd -n` alone) or another option, `popd <word>`; `time -p` (bash only) and `time` before a compound that
moved (measured: `time { true & time cd x; }` leaves zsh where it was, bash in x); after a SPLIT only `pushd <dir>` of the stack commands is
followed. A line that starts a here-document and goes on inside a multi-line quote is refused when it holds git, gh
or kill: the shells do not start the body at the same place. Not measured: bash 4/5 (Git Bash on Windows). Not
modelled: zsh-only syntax (`repeat`, the short loop forms, `&|`, `&!`, `time time`, AUTO_CD, aliases).
"""
from __future__ import annotations

import json
import os
import re
import shlex
import subprocess
import sys

SEPARATORS = {";", "&&", "||", "|", "&", "(", ")", "|&", ";;"}
OPS = ("&>>", "<<<", ";;", "&&", "||", "|&", ">>", "<<", ">&", "<&", "&>", ">|", ";", "&", "|", "(", ")", "<", ">")
PIPES = {"|", "|&"}
HEADS = {"then", "elif", "else", "do", "!"}
OPENERS = {"{", "if", "while", "until", "for", "select", "case"}
CLOSERS = {"}", "fi", "done", "esac"}
HIDE = {c: chr(0xE000 + i) for i, c in enumerate("();&|<>\n")}   # private-use placeholders for quoted operators
QUOTE = chr(0xE0FB)   # a quote character inside a $'...' word
SHOW = {**{ord(v): k for k, v in HIDE.items()}, ord(QUOTE): "'"}
NL = chr(0xE0FF)   # an unquoted newline, until pieces() decides whether it ends a command
UNKNOWN = object()   # a directory the brake cannot know (`cd ~/x`, `cd "$D"`, `cd -`): its branch is unknown
SPLIT = object()     # a directory bash and zsh do not agree on: commit and push are refused until an absolute `cd`
SPLIT_REASON = ("Bu noktada dizin kabuğa göre değişir (bash ve zsh aynı yere varmaz); dizini mutlak yolla `cd` ile "
                "ya da `git -C <dizin>` ile yeniden verin.")
UNREADABLE = ("Here-document satırı çok satırlı tırnakla sürüyor; kabuklar gövdeyi aynı yerden başlatmaz. "
              "Tırnağı aynı satırda kapatın ya da komutu bölün.")
CARRIAGE = ("Komutta satır başı karakteri (CR, Windows satır sonu) var; bash ve zsh onu sözcüğün parçası okur "
            "(`cd` hedefi bozulur, komut yerinde kalır). Satır sonlarını LF yapın.")
HOOKS_PATH = "Git kanca yolunu (core.hooksPath) değiştirmek bir insan kararıdır; ana dal kancası orada durur."
UNPARSED = ("Fren bu komutu okuyamadı (kapanmayan tırnak ya da parantez); içinde git, gh ya da kill var. "
            "Tırnakları dengeleyin ya da mesajı dosyadan verin (git commit -F <dosya>).")
PRECOMMAND = {"builtin", "command", "noglob", "nocorrect"}
# Programs whose arguments are text to print or to search for: a `git` word among them is not a command. After any
# other program the brake does not know (`arch -arm64 git ...`, `caffeinate gh ...`) the git or gh command is judged.
TEXT_TOOLS = {"echo", "printf", "man", "which", "type", "whereis", "help", "tldr", "grep", "egrep", "fgrep", "rg", "ag",
              "sed", "awk"}
TOP, HERE = chr(0xE0FD), chr(0xE0FC)   # `$(git rev-parse --show-toplevel)` and `$(pwd)` as the start of a directory word
KNOWN_SUBST = ((re.compile(r"\s*git\s+rev-parse\s+--show-toplevel\s*"), TOP), (re.compile(r"\s*pwd(\s+-[LP])?\s*"), HERE))
HEREDOC = re.compile(r"<<(-?)[ \t]*(?:'([^'\n]*)'|\"([^\"\n]*)\"|\\?([^\s;&|<>()'\"]+))")
WRAPPERS = {"env", "nohup", "sudo", "time", "command", "exec", "nice", "stdbuf", "timeout"}
VALUE_OPTS = {"sudo": {"-u", "-g", "-h", "-p", "-C", "-D", "-r", "-t", "-U", "--chdir"},
              "env": {"-u", "-C", "-S", "--chdir"},
              "xargs": {"-I", "-n", "-P", "-L", "-s", "-d", "-E", "-a"}, "nice": {"-n"}}
DIR_OPTS = {"env": ("-C", "--chdir"), "sudo": ("-D", "--chdir")}
SHELLS = {"bash", "sh", "zsh", "dash"}
MAIN = {"main", "master"}   # compared in lower case: on a file system that ignores case `Main` is main
GH_MUTATIONS = re.compile(r"\b(mergePullRequest|addPullRequestReview|submitPullRequestReview|enablePullRequestAutoMerge|"
                          r"updateBranchProtectionRule|deleteBranchProtectionRule|createBranchProtectionRule|"
                          r"updateRepository|deleteRepository|archiveRepository)\b")
DENY_MCP = {"mcp__ccd_pr__set_auto_merge"}
# Every tool that runs a shell command from tool_input.command: the Bash tool, the desktop app's Terminal panel,
# the background Monitor and the Windows PowerShell tool. .claude/settings.json registers the hook for each of them
# (scripts/tests/test_command_brake.py keeps the two in step).
SHELL_TOOLS = {"Bash", "Monitor", "PowerShell", "mcp__terminal__run_in_terminal"}


def git_out(cwd, *args) -> str:
    """One line from git in `cwd`; "" when it fails."""
    try:
        out = subprocess.run(["git", *args], cwd=cwd or None, capture_output=True, text=True, timeout=5)
        return out.stdout.strip() if out.returncode == 0 else ""
    except Exception:
        return ""


def held_elsewhere(top: str, name: str, switched: dict) -> bool:
    """Whether branch `name` is checked out in another worktree of the checkout at `top`, counting the switches this
    text made before (`switched`: a worktree the text moved off the branch no longer holds it)."""
    moved = {os.path.realpath(k): v for k, v in switched.items()}
    path = None
    for line in git_out(top, "worktree", "list", "--porcelain").splitlines():
        if line.startswith("worktree "):
            path = os.path.realpath(line[len("worktree "):])
            if path != os.path.realpath(top) and moved.get(path) == name:
                return True
        elif line == "branch refs/heads/" + name and path and path != os.path.realpath(top) and path not in moved:
            return True
    return False


def current_branch(cwd: str | None) -> str:
    """The branch checked out in `cwd`; "" when detached or not a repository. `symbolic-ref` also names a branch
    that has no commit yet and is not misled by a tag of the same name (`rev-parse --abbrev-ref HEAD` prints `HEAD`
    and `heads/main` there)."""
    ref = git_out(cwd, "symbolic-ref", "-q", "HEAD")
    return ref[len("refs/heads/"):] if ref.startswith("refs/heads/") else ""


def split_ops(tok: str) -> list[str]:
    """shlex glues neighbouring operator characters (`);`, `&&(`, `((`): split them, longest operator first."""
    if not tok or set(tok) - set("();<>|&"):
        return [tok]
    out = []
    while tok:
        op = next((o for o in OPS if tok.startswith(o)), tok[0])
        out.append(op)
        tok = tok[len(op):]
    return out


class Unreadable(ValueError):
    """Text that bash and zsh do not read the same way: no single reading to judge."""


def read_bodies(command: str, i: int, pending: list, bodies: list) -> int:
    """Read the here-document bodies of `pending` from position `i` on; return the position after the last one."""
    for word, tabs in pending:
        lines = []
        while i < len(command):
            end = command.find("\n", i)
            end = len(command) if end < 0 else end
            line, i = command[i:end], end + 1
            if (line.lstrip("\t") if tabs else line) == word:
                break
            lines.append(line)
        bodies.append("\n".join(lines))
    return i


def expansions(body: str) -> str:
    """The command substitutions in the body of a here-document whose word is not quoted (the shell runs them),
    one per line."""
    out, i = [], 0
    while i < len(body):
        if body[i] == "\\":
            i += 2
        elif body.startswith("$(", i) and not body.startswith("$((", i):
            j, inner = substitution(body, i + 2)
            out += [body[i:j]] if inner is not None else []
            i = j
        elif body[i] == "`" and body.find("`", i + 1) > 0:
            j = body.find("`", i + 1)
            out.append(body[i:j + 1])
            i = j + 1
        else:
            i += 1
    return "\n".join(out)


def substitution(command: str, i: int):
    """`i` is just after `$(`: (the position after its closing `)`, its text without here-document bodies). Inner
    quotes, nested parentheses, `$(( ))` and here-document bodies are read over, so a quote character in the body of
    `"$(cat <<'EOF' ... EOF)"` does not end the outer quote; of a body whose word is not quoted the command
    substitutions are kept (the shell runs them). (len(command), None) when it never closes."""
    depth, quote, pending, quoted, text = 1, "", [], [], []
    while i < len(command):
        c = command[i]
        if quote:
            if c == "\\" and quote == '"' and i + 1 < len(command):
                text.append(command[i:i + 2])
                i += 2
                continue
            quote = "" if c == quote else quote
        elif c == "\\" and i + 1 < len(command):
            text.append(command[i:i + 2])
            i += 2
            continue
        elif c in "'\"":
            quote = c
        elif command.startswith("$((", i) and command.find("))", i) > 0:
            j = command.find("))", i) + 2
            text.append(command[i:j])
            i = j
            continue
        elif command.startswith("<<", i) and not command.startswith("<<<", i) and HEREDOC.match(command, i):
            m = HEREDOC.match(command, i)
            pending.append((m.group(2) or m.group(3) or m.group(4) or "", m.group(1) == "-"))
            quoted.append(m.group(4) is None or "\\" in m.group(0))
            text.append(m.group(0))
            i += len(m.group(0))
            continue
        elif c == "\n" and pending:
            got: list = []
            i = read_bodies(command, i + 1, pending, got)
            text.append("\n" + "".join(expansions(b) + "\n" for b, q in zip(got, quoted) if not q))
            pending, quoted = [], []
            continue
        elif c == "(":
            depth += 1
        elif c == ")":
            depth -= 1
            if depth == 0:
                return i + 1, "".join(text)
        text.append(c)
        i += 1
    return len(command), None


def prepare(command: str, bodies: list | None = None, subs: list | None = None) -> str:
    """Quote-aware pre-pass: drop shell comments (an unquoted `#` at the start of a word, up to the end of its line)
    and hide quoted or backslash-escaped operator characters and newlines behind placeholders, so that only unquoted
    ones are operators. `#` inside quotes or a word (`a#b`, `--grep=#12`, `\\#`) stays. Each here-document body is
    cut out into `bodies` and left as a marker after its `<<WORD`; backslash-newline joins lines; an unquoted carriage
    return is Unreadable (decide() turns CRLF into LF for PowerShell only). A body
    starts after the end of its line. A line that starts a here-document and goes on inside a multi-line quote is
    Unreadable: zsh 5.9 starts the body after the quote's last line, bash 3.2 sometimes on the next line, inside the
    quote (measured 2026-11-26)."""
    bodies, subs = [] if bodies is None else bodies, [] if subs is None else subs
    out, i, quote, word_start, pending = [], 0, "", True, []
    while i < len(command):
        c = command[i]
        if quote != "'" and c == "`":   # the old form of a command substitution: judged the same way
            j = i + 1
            while j < len(command) and command[j] != "`":
                j += 2 if command[j] == "\\" else 1
            if j < len(command):
                subs.append(command[i + 1:j].replace("\\`", "`"))
                out.append(chr(0xE200 + len(subs) - 1))
                i, word_start = j + 1, False
                continue
        if quote != "'" and command.startswith("$(", i) and not command.startswith("$((", i):
            # a command substitution, also inside double quotes: its text is judged as a shell of its own (pieces()),
            # the word keeps a `$` (unknown to the brake) or, for the two the brake can work out, their placeholder
            j, inner = substitution(command, i + 2)
            if inner is not None:
                known = next((ph for rx, ph in KNOWN_SUBST if rx.fullmatch(inner)), None)
                if known is None:
                    subs.append(inner)
                out.append(known or chr(0xE200 + len(subs) - 1))
                i, word_start = j, False
                continue
        if quote:
            if c == "\n" and pending:
                raise Unreadable(UNREADABLE)
            if c == "\\" and quote == '"' and i + 1 < len(command):
                out += [c, HIDE.get(command[i + 1], command[i + 1])]
                i += 2
                continue
            quote = "" if c == quote else quote
            out.append(HIDE.get(c, c))
        elif c == "\\" and i + 1 < len(command):
            nxt = command[i + 1]
            out.append(HIDE[nxt] if nxt in HIDE and nxt != "\n" else c + nxt)
            word_start = False
            i += 2
            continue
        elif c == "#" and word_start:
            while i < len(command) and command[i] != "\n":
                i += 1
            continue
        elif c == "$" and command[i + 1:i + 2] == '"':   # $"..." is a double-quoted string
            i += 1
            continue
        elif c == "$" and command[i + 1:i + 2] == "'":   # $'...': one word; \' inside it does not end it
            j, word = i + 2, []
            while j < len(command) and command[j] != "'":
                k = j + 1 if command[j] == "\\" and j + 1 < len(command) else j
                word.append(QUOTE if command[k] == "'" else HIDE.get(command[k], command[k]))
                j = k + 1
            if j < len(command):
                out.append("'" + "".join(word) + "'")
                i, word_start = j + 1, False
                continue
            out.append(c)   # never closed: left as it is, the text is then unreadable
        elif c == "\r":   # bash and zsh keep it in the word (`cd x\r` fails); only PowerShell ends a line with CRLF
            raise Unreadable(CARRIAGE)
        elif command.startswith("<<<", i):   # a here-string: its word follows and is read like any other word
            out.append("<<<")
            i, word_start = i + 3, True
            continue
        elif command.startswith("<<", i) and not command.startswith("<<<", i):
            m = HEREDOC.match(command, i)
            if m:   # a here-document: its body starts on the next line
                pending.append((m.group(2) or m.group(3) or m.group(4) or "", m.group(1) == "-"))
                out.append(m.group(0) + " " + chr(0xE100 + len(bodies) + len(pending) - 1) + " ")
                i, word_start = i + len(m.group(0)), False
                continue
            out.append(c)
        elif c == "\n" and pending:
            out.append(c)
            i, pending, word_start = read_bodies(command, i + 1, pending, bodies), [], True
            continue
        else:
            quote = c if c in "'\"" else ""
            word_start = c in " \t\n();&|<>"
            out.append(c)
        i += 1
    return "".join(out)


def pieces(command: str) -> list:
    """Simple commands (lists of words) and the operators between them (strings), in order. Redirections and their
    targets are dropped; comments are removed; quoted operator characters stay inside their word."""
    bodies: list = []
    subs: list = []
    text = prepare(command, bodies, subs).replace("\\\n", "").replace("\n", " " + NL + " ")
    lex = shlex.shlex(text, posix=True, punctuation_chars=True)
    lex.whitespace_split = True
    lex.commenters = ""
    out, cur, skip_next = [], [], False
    for tok in (t for raw in lex for t in split_ops(raw)):
        if len(tok) == 1 and 0xE100 <= ord(tok) < 0xE200:   # a here-document body, judged where it stands
            fed = strip_wrappers(list(cur))   # the command it feeds: a shell runs it, anything else takes it as data
            out.append(("heredoc", bodies[ord(tok) - 0xE100] if ord(tok) - 0xE100 < len(bodies) else "",
                        bool(fed) and os.path.basename(fed[0]) in SHELLS))
            continue
        for ch in [ch for ch in tok if 0xE200 <= ord(ch) < 0xE300]:   # command substitutions inside this word
            out.append(("subst", subs[ord(ch) - 0xE200] if ord(ch) - 0xE200 < len(subs) else ""))
            tok = tok.replace(ch, "$")
        if tok == NL:   # a newline ends a command, except right after `|`, `|&`, `&&`, `||`
            last = next((x for x in reversed(out) if not isinstance(x, tuple)), None)
            if cur or last not in ("|", "|&", "&&", "||"):
                tok = ";"
            else:
                continue
        if skip_next:
            skip_next = False
            if tok not in SEPARATORS:
                continue
        if set(tok) <= set("<>&") and ("<" in tok or ">" in tok):   # redirection: drop it, its target, its fd
            if cur and cur[-1].isdigit():
                cur.pop()
            skip_next = not tok.endswith("&") or tok in (">&", "<&")
            if tok in (">&", "<&", "&>", "&>>", ">", ">>", "<", "<<", "<<<", ">|"):
                skip_next = True
            continue
        if tok in SEPARATORS:
            out += [cur, tok] if cur else [tok]
            cur = []
        else:
            cur.append(tok.translate(SHOW))
    return out + [cur] if cur else out


def segments(command: str) -> list[list[str]]:
    return [p for p in pieces(command) if isinstance(p, list)]


def resolve(base, operand: str):
    """The directory that `cd <operand>` (or `git -C <operand>`) reaches from `base`; UNKNOWN when only the shell
    knows it (`~user`, `$VAR`, backticks, globs, `-`, no operand). A leading `~`, `$HOME` or `${HOME}` is this
    process's home."""
    home = re.match(r"(~|\$HOME|\$\{HOME\})(?=/|$)", operand)
    if home:
        operand = os.path.expanduser("~") + operand[home.end():]
    here = re.match(r"(\$PWD|\$\{PWD\}|" + TOP + "|" + HERE + r")(?=/|$)", operand)
    if here:   # `$PWD`, `$(pwd)`, `$(git rev-parse --show-toplevel)`: where the shell is, or the top of its checkout
        if base is UNKNOWN or base is SPLIT:
            return base
        root = base or os.getcwd()
        root = (git_out(root, "rev-parse", "--show-toplevel") or root) if here.group(1) == TOP else root
        operand = root + operand[here.end():]
    if not operand or operand == "-" or re.search(r"[~$`*?\[]", operand):
        return UNKNOWN
    if os.path.isabs(operand):
        return operand
    return base if base is UNKNOWN or base is SPLIT else os.path.join(base or os.getcwd(), operand)


def same(a, b) -> bool:
    """Whether two (directory, stack) states are the same place (`x/.` and `x` are)."""
    norm = lambda d: os.path.normpath(d) if isinstance(d, str) else d
    return norm(a[0]) == norm(b[0]) and a[1] == b[1]


def strip_wrappers(argv: list[str], dirs: list | None = None) -> list[str]:
    """The command under the wrappers; the change-directory options of `env` (-C, --chdir) and `sudo` (-D, --chdir)
    are added to `dirs` in order."""
    dirs = [] if dirs is None else dirs
    while argv:
        head = os.path.basename(argv[0])
        if re.match(r"^[A-Za-z_][A-Za-z0-9_]*=", argv[0]):      # VAR=value prefix
            argv = argv[1:]
        elif head in WRAPPERS or head == "xargs":
            argv = argv[1:]
            while argv and argv[0].startswith("-"):                # wrapper options (and their values)
                opt, chdir = argv[0], DIR_OPTS.get(head, ())
                takes_value = opt in VALUE_OPTS.get(head, set())
                if opt in chdir and len(argv) > 1:
                    dirs.append(argv[1])
                elif chdir and (opt.startswith(chdir[1] + "=") or (opt.startswith(chdir[0]) and len(opt) > 2)):
                    dirs.append(opt.split("=", 1)[1] if opt.startswith("--") else opt[2:])
                argv = argv[2:] if takes_value else argv[1:]
            if head == "timeout" and argv and re.match(r"^\d", argv[0]):
                argv = argv[1:]
        else:
            break
    return argv


class Brake:
    def __init__(self, cwd: str | None, branch: str | None):
        self.cwd, self.branch_override = cwd, branch
        self.stack: tuple = ()   # pushd stack
        self.switched: dict = {}   # checkout top-level -> the branch an earlier `git checkout` / `git switch` of this text put it on
        self.left: dict = {}       # checkout top-level -> the branch that switch left (`git switch -` goes back to it)
        self.created: dict = {}    # checkout top-level -> branches an earlier `git branch <name>` of this text made

    def branch(self, cwd) -> str:
        if self.branch_override is not None:   # test seam: one branch everywhere
            return self.branch_override
        if cwd is UNKNOWN or cwd is SPLIT:
            return ""   # unknown directory, unknown branch: the branch rules pass (fail-open); SPLIT is refused in git()
        if self.switched:
            top = git_out(cwd, "rev-parse", "--show-toplevel")
            if top in self.switched:
                return self.switched[top]
        return current_branch(cwd)

    def switch(self, sub: str, rest: list[str], cwd):
        """An in-text `git checkout` / `git switch` puts that checkout on another branch for the commands after it
        (`git checkout -b x && git commit` from main is a commit on x; `git switch main && git commit` is one on
        main). It is assumed to have succeeded, except that creating a branch that already exists is known to fail.
        `git checkout <word>` counts only when the word is main/master or an existing local branch (else it may be
        a file); paths after `--`, a commit, a tag or a remote branch leave the branch as it was."""
        if cwd is UNKNOWN or cwd is SPLIT or self.branch_override is not None:
            return
        top = git_out(cwd, "rev-parse", "--show-toplevel")
        if not top:
            return
        create = ("-b", "-B", "--orphan") if sub == "checkout" else ("-c", "-C", "--create", "--force-create", "--orphan")
        name, made, pos, paths, i = None, False, [], False, 0
        while i < len(rest):
            a = rest[i]
            if a == "--":
                paths = True
                break
            opt, _, val = a.partition("=")
            cluster = None if a.startswith("--") else re.fullmatch(
                r"-([A-Za-z]*?)([%s])(.*)" % ("bB" if sub == "checkout" else "cC"), a)
            if cluster:   # `-b x`, `-bx`, `-qb x`: the new branch's name is the rest of the word, or the next word
                value = cluster.group(3) or (rest[i + 1] if i + 1 < len(rest) else "")
                if value:
                    name, made = value, cluster.group(2) in "bc"
                i += 1 if cluster.group(3) else 2
                continue
            if a in create and i + 1 < len(rest):
                name, made, i = rest[i + 1], a not in ("-B", "-C", "--force-create"), i + 2
                continue
            if opt in create and val:
                name, made = val, opt != "--force-create"
            elif a in ("--detach", "-d"):
                name = ""
            elif a == "-" or not a.startswith("-"):
                pos.append(a)
            i += 1
        exists = lambda n: n in self.created.get(top, ()) or bool(
            git_out(top, "rev-parse", "--verify", "--quiet", "refs/heads/" + n))
        remote = lambda n: len(git_out(top, "for-each-ref", "--format=%(refname)", "refs/remotes/*/" + n).split())
        if name is None:
            if not pos or (sub == "checkout" and (paths or len(pos) > 1)):
                return
            word = pos[0]
            if word in ("-", "@{-1}"):   # the branch before this one: the one an earlier switch of this text left, else git's own
                ref = git_out(top, "rev-parse", "--symbolic-full-name", "@{-1}")
                name = self.left[top] if top in self.left else ref[len("refs/heads/"):] if ref.startswith("refs/heads/") else None
            elif any(a in ("-t", "--track") or a.startswith("--track=") for a in rest) and "/" in word and git_out(
                    top, "rev-parse", "--verify", "--quiet", "refs/remotes/" + word):
                name = word.split("/", 1)[1]   # `--track origin/x`: a new local branch x
            elif sub == "switch" or word.lower() in MAIN or exists(word):
                name = word
            elif remote(word) == 1 and not os.path.lexists(os.path.join(cwd, word)):
                name = word   # no local branch, no file of that name, one remote branch: git makes the local branch
        elif made and name and exists(name):
            return   # `-b <existing branch>` fails: the checkout stays where it is
        if made and name:
            self.created.setdefault(top, set()).add(name)   # a later `git checkout <name>` of the text finds it
        if name and "--ignore-other-worktrees" not in rest and held_elsewhere(top, name, self.switched):
            return   # another worktree has that branch: git refuses, the checkout stays where it is
        if name is not None:
            self.left[top], self.switched[top] = self.branch(cwd), name

    def branched(self, rest: list[str], cwd):
        """An in-text `git branch <name>` makes a branch that a later `git checkout <name>` of the text can reach;
        `git branch -m <new>` renames the branch the checkout is on. Listing and deleting forms change nothing."""
        if cwd is UNKNOWN or cwd is SPLIT or self.branch_override is not None:
            return
        top = git_out(cwd, "rev-parse", "--show-toplevel")
        flags, pos = [a for a in rest if a.startswith("-")], [a for a in rest if not a.startswith("-")]
        other = ("-d", "-D", "-l", "-a", "-r", "-u", "-v", "-vv", "--delete", "--list", "--all", "--remotes", "--show-current",
                 "--merged", "--no-merged", "--contains", "--no-contains", "--unset-upstream", "--edit-description")
        if not top or not pos or any(f in other or f.startswith(("--set-upstream-to", "--points-at")) for f in flags):
            return
        if any(f in ("-m", "-M", "--move") for f in flags) and (len(pos) == 1 or pos[0] == self.branch(cwd)):
            self.left[top], self.switched[top] = self.branch(cwd), pos[-1]
        elif any(f in ("-m", "-M", "--move", "-c", "-C", "--copy") for f in flags):
            self.created.setdefault(top, set()).add(pos[-1])
        else:
            self.created.setdefault(top, set()).add(pos[0])

    @staticmethod
    def skips_hooks(rest: list[str]) -> bool:
        """`git commit --no-verify` / `-n`, also inside a cluster (`-anm x`); the value of -m, -F, -C, -c, -t and of
        the long options that take one is not an option."""
        valued = ("--message", "--file", "--reuse-message", "--reedit-message", "--template", "--author", "--date",
                  "--cleanup", "--fixup", "--squash", "--pathspec-from-file", "--trailer")
        i = 0
        while i < len(rest):
            a = rest[i]
            if a == "--":
                break
            if a.startswith("--"):
                opt = a.split("=", 1)[0]
                if len(opt) >= 9 and "--no-verify".startswith(opt):   # git takes unique prefixes: `--no-veri`
                    return True
                i += 1 if opt in valued and "=" not in a else 0
            elif a.startswith("-") and len(a) > 1:
                for k, ch in enumerate(a[1:], 1):
                    if ch == "n":
                        return True
                    if ch in "mFCct":   # its value: the rest of the word, or the next word
                        i += 1 if k == len(a) - 1 else 0
                        break
                    if ch in "Su":      # an optional value, attached
                        break
            i += 1
        return False

    def split(self):
        """From here bash and zsh are not in the same directory, and their directory stacks are not the same."""
        self.cwd, self.stack = SPLIT, None

    def chdir(self, words: list[str]):
        """`cd` / `pushd` / `popd` in the current shell. What bash 3.2 and zsh 5.9 do differently (measured
        2026-11-26) is SPLIT: an option other than `-L`, `-P` (`-q`, `-s` are zsh's, `-e`, `-@` newer bash's, `-1` is
        a zsh stack entry), `cd +1` (zsh: a stack entry), `cd a b` (bash 3.2 goes to a, zsh rewrites the path)."""
        name, args = words[0], words[1:]
        if name in ("pushd", "popd"):
            self.stack_op(name, args)
            return
        while args and args[0].startswith("-") and args[0] != "-":
            opt = args.pop(0)
            if opt == "--":
                break
            if not re.fullmatch(r"-[LP]+", opt):
                return self.split()
        if len(args) == 1 and not args[0].startswith("+"):
            self.cwd = resolve(self.cwd, args[0])
        elif args:
            self.split()
        else:
            self.cwd = UNKNOWN   # `cd` alone

    def stack_op(self, name: str, args: list[str]):
        """pushd/popd on dirs = [current] + stack, top first. Each tool call is a fresh shell, so the tracked stack
        is the real one. An error (empty stack, index out of range) changes nothing. Followed where bash 3.2 and
        zsh 5.9 agree (measured 2026-11-26): `pushd <dir>`, `pushd` on a stack that is not empty, `popd`, `+N`/`-N`,
        and `pushd -n` alone (moves nothing). Everything else is SPLIT (`-n` with an operand or with `popd` and other
        options, `pushd` alone on an empty stack: zsh goes home, two operands, `popd <word>`), and so is every stack
        command after a SPLIT except `pushd <dir>`."""
        if name == "pushd" and args == ["-n"]:
            return
        plain = name == "pushd" and len(args) == 1 and not re.match(r"[-+]", args[0])
        if self.stack is None:
            self.cwd = resolve(self.cwd, args[0]) if plain else SPLIT
            return
        index = len(args) == 1 and re.fullmatch(r"[+-]\d+", args[0])
        if not (plain or index or not args) or (name == "pushd" and not args and not self.stack):
            return self.split()
        dirs, i = [self.cwd] + list(self.stack[::-1]), None
        if index:
            n = int(args[0][1:])
            i = n if args[0][0] == "+" else len(dirs) - 1 - n
            if not 0 <= i < len(dirs):
                return   # index out of range
        if name == "pushd":
            if not args:
                dirs[0], dirs[1] = dirs[1], dirs[0]   # swap the top two
            elif index:
                dirs = dirs[i:] + dirs[:i]   # rotate: entry i becomes the current directory
            else:
                dirs.insert(0, resolve(self.cwd, args[0]))
        else:
            if len(dirs) < 2:
                return   # directory stack empty
            del dirs[i or 0]
        self.cwd, self.stack = dirs[0], tuple(dirs[:0:-1])

    # ---- git -------------------------------------------------------------------------------------------------
    def git(self, args: list[str], cwd: str | None):
        i = 0
        while i < len(args) and args[i].startswith("-"):
            if args[i] in ("-C", "-c", "--git-dir", "--work-tree", "--namespace") and i + 1 < len(args):
                if args[i] == "-c" and args[i + 1].startswith("alias."):
                    return "ask", "git takma adı (alias) tanımlayan komut ne yapacağını gizler."
                if args[i] == "-c" and args[i + 1].lower().startswith("core.hookspath"):
                    return "deny", HOOKS_PATH
                if args[i] == "-C" and args[i + 1]:   # `git -C ""` stays where it is
                    cwd = resolve(cwd, args[i + 1])
                i += 2
            else:
                i += 1
        if i >= len(args):
            return None
        sub, rest = args[i], args[i + 1:]
        if cwd is SPLIT and sub in ("commit", "push"):
            return "deny", SPLIT_REASON
        if sub == "push":
            return self.push(rest, cwd)
        if sub == "add" and self.bulk_add(rest):
            return "deny", "Toplu ekleme (git add -A / --all / .) yasak; dosyaları açık yollarıyla ekleyin."
        if sub == "commit" and self.skips_hooks(rest):
            return "deny", "Kancaları atlayarak kayıt (--no-verify, -n) bir insan kararıdır; ana dal kancası ikinci ağdır."
        if sub == "config" and any(a.lower().startswith("alias.") for a in rest[:-1]):
            return "ask", "git takma adı (alias) tanımlayan komut ne yapacağını gizler."
        if sub == "config" and any(a.lower() == "core.hookspath" for a in rest) and (
                rest[-1].lower() != "core.hookspath" or any(a in ("--unset", "--unset-all", "unset") for a in rest)):
            return "deny", HOOKS_PATH
        if sub == "commit" and self.branch(cwd).lower() in MAIN:
            return "deny", "Ana dalda kayıtlı değişiklik (commit) yapılmaz; kendi dalınızda yapın."
        if sub == "branch":
            self.branched(rest, cwd)
        if sub in ("fetch", "pull") and self.shallow(rest):
            return "deny", "Sığ fetch ortak klonu sığ yapar; derinlik parametresi olmadan çekin."
        if sub in ("checkout", "switch"):
            self.switch(sub, rest, cwd)
        if sub == "reset" and ("--hard" in rest or "--merge" in rest):
            return "ask", "git reset --hard kaydedilmemiş işi siler."
        if sub == "clean" and any(a == "--force" or (re.match(r"^-[a-zA-Z]+$", a) and "f" in a) for a in rest):
            return "ask", "git clean izlenmeyen dosyaları siler."
        if sub == "branch" and ("-D" in rest or ("--delete" in rest and "--force" in rest)):
            return "ask", "git branch -D birleşmemiş dalı siler."
        if sub in ("checkout", "switch") and any(a in ("-f", "--force", "--discard-changes") for a in rest):
            return "ask", "git " + sub + " zorlamalı geçiş kaydedilmemiş değişiklikleri siler."
        if sub in ("checkout", "restore") and "." in rest and "--staged" not in rest:
            return "ask", "git " + sub + " . kaydedilmemiş değişiklikleri siler."
        if sub == "stash" and rest[:1] and rest[0] in ("drop", "clear"):
            return "ask", "Saklanan değişiklikleri siler; başka oturumların da olabilir."
        return None

    @staticmethod
    def bulk_add(rest: list[str]) -> bool:
        options_done = False
        for a in rest:
            if a == "--" and not options_done:
                options_done = True
            elif not options_done and ((len(a) >= 3 and "--all".startswith(a))      # git takes `--al` for `--all`
                                       or (re.match(r"^-[a-zA-Z]+$", a) and "A" in a)):
                return True
            elif a and (options_done or not a.startswith("-")) and os.path.normpath(a) == ".":   # `.`, `./`, `././`
                return True
        return False

    @staticmethod
    def shallow(rest: list[str]) -> bool:
        for a in rest:
            opt = a.split("=", 1)[0]    # git takes unique prefixes of long options: `--dept`, `--shallow-s`
            if (len(opt) >= 5 and "--depth".startswith(opt)) or (
                    len(opt) >= 11 and ("--shallow-since".startswith(opt) or "--shallow-exclude".startswith(opt))):
                return True
        return False

    def push(self, rest: list[str], cwd: str | None):
        positional, i = [], 0
        while i < len(rest):
            a = rest[i]
            if a in ("--force", "--force-if-includes") or a.startswith("--force-with-lease"):
                return "deny", "Zorla gönderme (force push) geri alınamaz (R1)."
            if a in ("--delete", "-d"):
                return "deny", "Uzak dalı silmek geri alınamaz (R1)."
            if a in ("--tags", "--follow-tags"):
                return "deny", "Etiket göndermek sürüm sayılır (R1)."
            if a in ("--all", "--mirror", "--branches"):
                return "deny", "Bütün dalları göndermek ana dalı da kapsar (R1)."
            if a in ("-o", "--push-option", "--repo", "--receive-pack", "--exec"):
                i += 2
                continue
            if re.match(r"^-[a-zA-Z]+$", a):
                if "f" in a:
                    return "deny", "Zorla gönderme (force push) geri alınamaz (R1)."
                if "d" in a:
                    return "deny", "Uzak dalı silmek geri alınamaz (R1)."
            elif not a.startswith("-"):
                positional.append(a)
            i += 1
        refspecs = positional[1:]
        if not refspecs:
            if self.branch(cwd).lower() in MAIN:
                return "deny", "Ana daldayken git push ana dala gönderir; yasak (AGENTS.md çekirdek 8)."
            return None
        for spec in refspecs:
            if spec.startswith("+"):
                return "deny", "'+' önekli gönderme zorla göndermedir (R1)."
            if "{}" in spec or "$" in spec or "`" in spec:
                return "ask", "Gönderilecek dal komut çalışınca belli oluyor; ana dal olabilir."
            src, _, dst = spec.partition(":")
            if spec.startswith(":"):
                return "deny", "Uzak dalı silmek geri alınamaz (R1)."
            target = dst if dst else src
            if target in ("HEAD", "@"):
                target = self.branch(cwd)
            target = re.sub(r"^refs/heads/", "", target)
            if target.lower() in MAIN:
                return "deny", "Ana dala doğrudan gönderme yasak (AGENTS.md çekirdek 8)."
        return None

    # ---- gh --------------------------------------------------------------------------------------------------
    def gh(self, args: list[str]):
        i = 0
        while i < len(args) and args[i].startswith("-"):
            i += 2 if args[i] in ("-R", "--repo", "--hostname") else 1
        words = args[i:]
        if "--help" in words or "-h" in words:
            return None
        if words[:1] == ["secret"] and words[1:2] and words[1] in ("set", "delete", "remove"):
            return "deny", "Depo sırlarını değiştirmek bir insan kararıdır."
        if words[:2] == ["pr", "merge"]:
            return "deny", "PR birleştirmek: birleştirmeyi bir insan yapar (R1)."
        if words[:2] == ["pr", "review"] and any(
                w.startswith("--approve") or (re.match(r"^-[a-zA-Z]+$", w) and "a" in w) for w in words[2:]):
            return "deny", "PR onaylamak: onayı insan kendi hesabıyla verir (R3)."
        if words[:2] == ["release", "create"]:
            return "deny", "Sürüm oluşturmak bir insan kararıdır (R1, R2)."
        if words[:1] == ["repo"] and words[1:2] and words[1] in ("edit", "delete", "archive", "rename"):
            return "deny", "Depo ayarını değiştirmek bir insan kararıdır."
        if words[:1] == ["api"]:
            return self.gh_api(words[1:])
        return None

    def gh_api(self, args: list[str]):
        method, paths, payload = "GET", [], " ".join(args)
        i = 0
        while i < len(args):
            a = args[i]
            if a in ("-X", "--method") and i + 1 < len(args):
                method = args[i + 1].upper(); i += 2; continue
            if a.startswith("-X") and len(a) > 2:
                method = a[2:].upper(); i += 1; continue
            if a.startswith("--method="):
                method = a.split("=", 1)[1].upper(); i += 1; continue
            if not a.startswith("-"):
                paths.append(a)
            i += 1
        if re.search(r"query=@", payload) and any(p == "graphql" for p in paths):
            return "ask", "GraphQL isteği dosyadan geliyor; ne yaptığı görünmüyor."
        if GH_MUTATIONS.search(payload):
            return "deny", "API ile birleştirme, onay ya da koruma değişikliği bir insan işidir (R1, R3)."
        if re.search(r"event\s*=\s*approve", payload, re.I):
            return "deny", "API ile PR onaylamak: onayı insan verir (R3)."
        for p in paths:
            if re.search(r"/pulls/\d+/merge\b", p):
                return "deny", "API ile PR birleştirmek: birleştirmeyi bir insan yapar (R1)."
            if method != "GET" and re.search(r"/(branches/[^/]+/protection|rulesets)", p):
                return "deny", "Dal korumasını değiştirmek bir insan kararıdır."
            if method in ("PATCH", "DELETE", "PUT") and re.fullmatch(r"/?repos/[^/]+/[^/]+/?", p):
                return "deny", "Depo ayarını değiştirmek bir insan kararıdır."
            if re.search(r"/pulls/\d+/reviews/\d+/events", p) and method != "GET":
                return "deny", "API ile incelemeyi onaya çevirmek: onayı insan verir (R3)."
            if re.search(r"/pulls/\d+/reviews/?$", p) and method != "GET" and "--input" in args:
                return "deny", "Dosyadan gönderilen inceleme onay olabilir: onayı insan verir (R3)."
            if method != "GET" and re.search(r"/(collaborators|actions/permissions|actions/secrets|secrets|hooks|keys)\b", p):
                return "deny", "Depo erişimini ya da ayarlarını değiştirmek bir insan kararıdır."
            if method == "POST" and re.search(r"repos/[^/]+/[^/]+/merges/?$", p):
                return "deny", "API ile dalları birleştirmek bir insan işidir (R1)."
            if method != "GET" and re.search(r"/git/refs/", p):
                if method == "DELETE" or re.search(r"(?i)/git/refs/heads/(main|master)\b", p):
                    return "deny", "API ile dalı silmek ya da ana dalı değiştirmek geri alınamaz (R1)."
        return None

    # ---- one argv --------------------------------------------------------------------------------------------
    def argv(self, argv: list[str], depth: int = 0):
        dirs: list = []
        argv = strip_wrappers(argv, dirs)
        if not argv:
            return None
        cwd = self.cwd
        for d in dirs:   # `env -C <dir>`, `sudo -D <dir>`: the command runs there
            cwd = resolve(cwd, d)
        prog = os.path.basename(argv[0])
        if prog == "eval" and depth < 3:
            return self.command(" ".join(argv[1:]), depth + 1)
        if prog in SHELLS and depth < 3:
            for j, a in enumerate(argv[1:], 1):
                if a == "-c" or (re.match(r"^-[a-zA-Z]+$", a) and "c" in a):
                    if j + 1 < len(argv):
                        return self.nested(argv[j + 1], depth, cwd)
        if prog in ("killall", "pkill"):
            return "deny", "Adla süreç öldürmek başka işleri de durdurur; PID ile ve yalnız kendi sürecini durdur."
        if prog == "kill" and any("pgrep" in a for a in argv[1:]):
            return "deny", "Adla bulunan süreçleri öldürmek başka işleri de durdurur."
        if prog == "git":
            return self.git(argv[1:], cwd)
        if prog == "gh":
            return self.gh(argv[1:])
        if prog not in TEXT_TOOLS:   # a wrapper the brake does not know: the git or gh command inside it is judged
            for j in range(1, len(argv)):
                if os.path.basename(argv[j]) in ("git", "gh"):
                    here, self.cwd = self.cwd, cwd
                    try:
                        return self.argv(argv[j:], depth)
                    finally:
                        self.cwd = here
        return None

    def nested(self, command: str, depth: int, cwd=None):
        """A new shell (`bash -c`, a here-document body): it starts here with an empty stack; its moves stay inside."""
        if depth >= 3:
            return None
        outer = self.cwd, self.stack
        self.cwd, self.stack = (outer[0] if cwd is None else cwd), ()
        try:
            return self.command(command, depth + 1)
        finally:
            self.cwd, self.stack = outer

    def command(self, command: str, depth: int = 0):
        piped = None   # a shell fed from a pipe: ask, unless something else in the command is denied
        if re.search(r"\|&?\s*(?:(?:sudo|env|command|exec|nohup)\s+)*(?:[\w./~-]*/)?(?:bash|sh|zsh|dash)\b(?!\s+\S+\.sh)"
                     r"|\b(?:bash|sh|zsh|dash)\s*<<<", command) and depth == 0:
            if re.search(r"\b(git|gh)\b", command):
                piped = "ask", "Kabuğa borudan verilen komut görünmüyor; ne yaptığını siz onaylayın."
        if re.search(r"(?i)(GIT_CONFIG_(KEY_\d+|PARAMETERS)\s*=|--config-env[= ])[^\n;|&]*core\.hookspath", command):
            return "deny", HOOKS_PATH   # the same change through git's environment variables
        if re.search(r"\bkill\b[^;&|\n]*(\$\(|`)\s*pgrep\b", command):
            return "deny", "Adla bulunan süreçleri öldürmek başka işleri de durdurur."
        try:
            items = pieces(command)
        except ValueError as e:   # not readable (unbalanced quotes), or the shells read it differently (Unreadable):
            # refuse what the brake judges, let ordinary work through (the shell fails on most of it anyway)
            if re.search(r"\b(git|gh|kill|pkill|killall)\b", command):
                return "deny", e.args[0] if isinstance(e, Unreadable) else UNPARSED
            return piped
        # One frame per nesting level: `(` (a subshell, restored at `)`) or a compound command (`{`, `if`, a loop,
        # `case`: same shell). Each frame remembers the state at the start of its current and-or list and pipeline.
        # A pipeline element or a list sent to the background with `&` runs in a subshell: at `|` the next element
        # starts from the pipeline's start state, a pipeline of several elements leaves that state behind it, and
        # `&` restores the list's start state. zsh runs the LAST element in the current shell: when that element
        # moved, the two shells part and the directory is SPLIT.
        found, state = piped, lambda: (self.cwd, self.stack)
        frames = [{"kind": "", "list": state(), "pipe": state(), "multi": False}]
        case_pattern = False

        def restore(st):
            self.cwd, self.stack = st

        def end_pipeline(f):
            if f["multi"]:
                last = state()
                restore(f["pipe"])
                if not same(last, f["pipe"]):
                    self.split()
            f["multi"], f["pipe"] = False, state()

        def push(kind, timed=False):
            nonlocal body
            frames.append({"kind": kind, "list": state(), "pipe": state(), "multi": False, "saved": state(),
                           "body": body, "timed": timed})
            body = False

        body, k = False, -1   # body: the next `{`/`(` is a function body, which does not run where it is defined
        while k + 1 < len(items):
            k += 1
            seg, f = items[k], frames[-1]
            if isinstance(seg, tuple):   # a here-document body or a command substitution: a shell of its own
                tracked = dict(self.switched), dict(self.left)
                v = self.nested(seg[1], depth)
                if seg[0] == "heredoc" and not seg[2]:   # data for `cat`, a file, a message: a `git switch` line
                    self.switched, self.left = tracked   # in it is refused or passed as before but moves no branch
                if v and v[0] == "deny":
                    return v
                found = found or v
                continue
            if isinstance(seg, str):   # an operator
                if seg in PIPES and case_pattern and f["kind"] == "case":
                    continue   # `a|b)`: pattern alternatives, not a pipe
                if seg in PIPES:
                    f["multi"] = True
                    restore(f["pipe"])
                elif seg in ("&&", "||"):
                    end_pipeline(f)
                elif seg in (";", ";;", "&"):
                    if seg == "&":   # bash sends the whole and-or list to the background, zsh only its last pipeline
                        before_last, f["multi"] = f["pipe"], False
                        restore(f["list"])
                        if not same(before_last, f["list"]):
                            self.split()
                    else:
                        end_pipeline(f)
                    f["list"] = f["pipe"] = state()
                    case_pattern = case_pattern or (seg == ";;" and f["kind"] == "case")
                elif seg == "(" and not case_pattern:
                    push("(")   # a subshell, also as a function body: restored at `)`
                elif seg == ")" and case_pattern and f["kind"] == "case":
                    case_pattern = False   # end of a case pattern, not of a subshell
                elif seg == ")" and any(x["kind"] == "(" for x in frames):
                    while frames[-1]["kind"] != "(":
                        frames.pop()
                    restore(frames.pop()["saved"])
                continue
            judge = not case_pattern
            body = body and seg[:1] == ["{"]
            timed = time_p = False
            while True:   # head words, then perhaps a function header, then the rest from its head again
                while seg and (seg[0] in HEADS | OPENERS | CLOSERS or seg[0] == "time"):   # head words of a command only
                    head, seg = seg[0], seg[1:]
                    if head == "time":   # the `time` keyword runs a simple command in the same shell; `-p` is bash's
                        timed = True
                        if seg[:1] == ["-p"]:
                            seg, time_p = seg[1:], True
                        continue
                    if head in CLOSERS and len(frames) > 1 and frames[-1]["kind"] not in ("", "("):
                        end_pipeline(frames[-1])
                        case_pattern = False
                        closed = frames.pop()
                        if closed["body"]:   # a function body: judged, but its `cd` is not applied at definition
                            restore(closed["saved"])
                        elif closed["timed"] and not same(state(), closed["saved"]):
                            self.split()   # `time { ... }`: zsh does not always run the compound in the current shell
                    elif head in OPENERS:
                        push(head, timed)
                        timed = False
                        if head in ("for", "select", "case"):   # `for x in ...`, `case x in pat`: no command here
                            judge, case_pattern = False, head == "case"
                            break
                fn = seg
                if judge and fn[:1] == ["function"] and len(fn) > 1:   # `function name { ...`, `function name() {`
                    body, seg = True, fn[2:]
                    if not seg and items[k + 1:k + 3] == ["(", ")"]:
                        k += 2
                    if not seg:
                        judge = False
                        break
                    continue   # the rest (`{ cd x`) is read again from its head
                if judge and len(fn) == 1 and items[k + 1:k + 3] == ["(", ")"] and re.fullmatch(r"[^\s$`'\"=]+", fn[0]):
                    body, k, judge = True, k + 2, False   # `name() { ... }`, `name() ( ... )`, also after `{`, `!`, `time`
                break
            if not judge:
                continue
            words, one_shell = seg, False
            while words and (words[0] in PRECOMMAND or re.match(r"^[A-Za-z_][A-Za-z0-9_]*=", words[0])):
                one_shell = one_shell or words[0] in PRECOMMAND - {"builtin"}
                words = words[2:] if words[:2] == ["command", "-p"] else words[1:]
            if words and words[0] == "chdir":   # zsh's other name for `cd`; bash has no such command
                words, one_shell = ["cd"] + words[1:], True
            if words and words[0] in ("cd", "pushd", "popd"):
                self.chdir(words)
                if one_shell or time_p:   # `command cd`, `time -p cd` move bash only; `noglob cd`, `nocorrect cd`, `chdir` zsh only
                    self.split()
                continue
            v = self.argv(seg, depth)
            if v and v[0] == "deny":
                return v
            if v and found is None:
                found = v
        for f in reversed(frames):   # the text ends here (`eval "a | cd x"` goes on in the same shell)
            end_pipeline(f)
        return found


def decide(command: str, cwd: str | None = None, branch: str | None = None, crlf: bool = False):
    """`crlf`: the text is PowerShell's, where CRLF ends a line; bash and zsh keep the CR in the word."""
    return Brake(cwd, branch).command(command.replace("\r\n", "\n") if crlf else command)


def main() -> int:
    try:   # bytes in, decoded as UTF-8: a Windows ANSI code page (cp1252) must not change what is read
        data = json.loads(sys.stdin.buffer.read().decode("utf-8", "replace"))
    except Exception:
        return 0
    if not isinstance(data, dict):
        return 0
    tool = data.get("tool_name")
    if tool in DENY_MCP:
        verdict = ("deny", "Otomatik birleştirmeyi bir insan açar (R1).")
    elif tool in SHELL_TOOLS:
        tool_input = data.get("tool_input")
        tool_input = tool_input if isinstance(tool_input, dict) else {}
        verdict = decide(str(tool_input.get("command") or ""), tool_input.get("cwd") or data.get("cwd"),
                         crlf=tool == "PowerShell")
    else:
        return 0
    if verdict is None:
        return 0
    decision, reason = verdict
    print(json.dumps({"hookSpecificOutput": {
        "hookEventName": "PreToolUse",
        "permissionDecision": decision,
        "permissionDecisionReason": "EES komut freni: " + reason,
    }}, ensure_ascii=True))   # ASCII only: the decision survives any stdout encoding (Codex R1-1, cp1252)
    return 0


if __name__ == "__main__":
    sys.exit(main())
