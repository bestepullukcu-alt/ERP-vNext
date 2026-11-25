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
          main/master (also via `git -C <dir>`), shallow fetch/pull (`--depth`, `--shallow-since`, `--shallow-exclude`).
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
backticks, globs, `cd -` or no operand make it unknown: the branch is unknown and the branch rules pass (fail-open)
until an absolute `cd`. Every branch rule (push, commit, also `git -C`) reads this directory. Leading `if`, `then`,
`elif`, `else`, `do`, `while`, `until`, `!`, `{`, `}` of a command are skipped, so the command after them is judged.
Input that cannot be parsed passes (fail-open) so that the brake never stops ordinary work.
Enabled for everyone who opens the repository by .claude/settings.json (PreToolUse for SHELL_TOOLS and DENY_MCP;
the first python3/python that is 3.7+ is chosen before it runs, never re-run; a checkout without this file passes; output is ASCII).
Known limit: a person can switch hooks off locally -- this is a net against agent habit, not against intent.
Known limits of the three local rules (2026-11-25): `git add :/`, `git add *` and `git commit -a` are not bulk-staging
matches; the branch rules do not read `--git-dir` or `GIT_DIR=` (fail-open); `cd` into a folder that does not exist yet
or is not a repository passes; a conditional `cd` (`cd x || y`, `a || cd x`, `a && cd x`) is assumed to have run, and so is every branch of
`if`/`elif`/`else` and every `case` clause, in order (the directory after the compound is the last `cd` written in it);
`pushd`/`popd` follow bash 3.2 on the tracked stack (rotation, indexes, `-n`);
a function body is judged but its `cd` does not move the directory, and a later call of the function is not followed
(the directory stays what it was); a definition is recognised also after `{`, reserved words, `!` and `time`; zsh runs the last element of a pipeline in the
current shell, the brake does not (bash without lastpipe does not either); nested `case` patterns are not tracked; `git commit --help` on main is refused; `env -S` strings are not followed; an escaped quote inside `$'...'` ends the quote for the brake;
a heredoc body line is read as a command, so a body line such as `git add .` is refused (deliberate: the body of
`bash <<EOF` does run).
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
SHOW = {ord(v): k for k, v in HIDE.items()}
NL = chr(0xE0FF)   # an unquoted newline, until pieces() decides whether it ends a command
UNKNOWN = object()   # a directory the brake cannot know (`cd ~/x`, `cd "$D"`, `cd -`): its branch is unknown
WRAPPERS = {"env", "nohup", "sudo", "time", "command", "exec", "nice", "stdbuf", "timeout"}
VALUE_OPTS = {"sudo": {"-u", "-g", "-h", "-p", "-C", "-D", "-r", "-t", "-U", "--chdir"},
              "env": {"-u", "-C", "-S", "--chdir"},
              "xargs": {"-I", "-n", "-P", "-L", "-s", "-d", "-E", "-a"}, "nice": {"-n"}}
DIR_OPTS = {"env": ("-C", "--chdir"), "sudo": ("-D", "--chdir")}
SHELLS = {"bash", "sh", "zsh", "dash"}
MAIN = {"main", "master"}
GH_MUTATIONS = re.compile(r"\b(mergePullRequest|addPullRequestReview|submitPullRequestReview|enablePullRequestAutoMerge|"
                          r"updateBranchProtectionRule|deleteBranchProtectionRule|createBranchProtectionRule|"
                          r"updateRepository|deleteRepository|archiveRepository)\b")
DENY_MCP = {"mcp__ccd_pr__set_auto_merge"}
# Every tool that runs a shell command from tool_input.command: the Bash tool, the desktop app's Terminal panel,
# the background Monitor and the Windows PowerShell tool. .claude/settings.json registers the hook for each of them
# (scripts/tests/test_command_brake.py keeps the two in step).
SHELL_TOOLS = {"Bash", "Monitor", "PowerShell", "mcp__terminal__run_in_terminal"}


def current_branch(cwd: str | None) -> str:
    try:
        out = subprocess.run(["git", "rev-parse", "--abbrev-ref", "HEAD"], cwd=cwd or None,
                             capture_output=True, text=True, timeout=5)
        return out.stdout.strip()
    except Exception:
        return ""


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


def prepare(command: str, bodies: list | None = None) -> str:
    """Quote-aware pre-pass: drop shell comments (an unquoted `#` at the start of a word, up to the end of its line)
    and hide quoted or backslash-escaped operator characters and newlines behind placeholders, so that only unquoted
    ones are operators. `#` inside quotes or a word (`a#b`, `--grep=#12`, `\\#`) stays. Each here-document body is
    cut out into `bodies` and left as a marker after its `<<WORD`; CRLF is LF; backslash-newline joins lines."""
    command, bodies = command.replace("\r\n", "\n"), [] if bodies is None else bodies
    out, i, quote, word_start, pending = [], 0, "", True, []
    while i < len(command):
        c = command[i]
        if quote:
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
        elif command.startswith("<<", i) and not command.startswith("<<<", i):
            m = re.match(r"<<(-?)[ \t]*(?:'([^'\n]*)'|\"([^\"\n]*)\"|\\?([^\s;&|<>()'\"]+))", command[i:])
            if m:   # a here-document: its body starts on the next line
                pending.append((m.group(2) or m.group(3) or m.group(4) or "", m.group(1) == "-"))
                out.append(m.group(0) + " " + chr(0xE100 + len(bodies) + len(pending) - 1) + " ")
                i, word_start = i + len(m.group(0)), False
                continue
            out.append(c)
        elif c == "\n" and pending:
            out.append(c)
            i += 1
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
            pending, word_start = [], True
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
    text = prepare(command, bodies).replace("\\\n", "").replace("\n", " " + NL + " ")
    lex = shlex.shlex(text, posix=True, punctuation_chars=True)
    lex.whitespace_split = True
    lex.commenters = ""
    out, cur, skip_next = [], [], False
    for tok in (t for raw in lex for t in split_ops(raw)):
        if len(tok) == 1 and 0xE100 <= ord(tok) < 0xE200:   # a here-document body, judged where it stands
            out.append(("heredoc", bodies[ord(tok) - 0xE100] if ord(tok) - 0xE100 < len(bodies) else ""))
            continue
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
    if not operand or operand == "-" or re.search(r"[~$`*?\[]", operand):
        return UNKNOWN
    if os.path.isabs(operand):
        return operand
    return UNKNOWN if base is UNKNOWN else os.path.join(base or os.getcwd(), operand)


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

    def branch(self, cwd) -> str:
        if self.branch_override is not None:   # test seam: one branch everywhere
            return self.branch_override
        if cwd is UNKNOWN:
            return ""   # unknown directory, unknown branch: the branch rules pass (fail-open)
        return current_branch(cwd)

    def chdir(self, words: list[str]):
        """`cd` / `pushd` / `popd` in the current shell."""
        name, args = words[0], words[1:]
        if name in ("pushd", "popd"):
            self.stack_op(name, args)
            return
        while args and args[0].startswith("-") and args[0] != "-":
            opt = args.pop(0)
            if opt == "--":
                break
            if not re.fullmatch(r"-[LPe@]+", opt):
                args = []   # an option the brake does not know: directory unknown
                break
        self.cwd = resolve(self.cwd, args[0]) if len(args) == 1 and not args[0].startswith("+") else UNKNOWN

    def stack_op(self, name: str, args: list[str]):
        """bash's pushd/popd on dirs = [current] + stack, top first. Each tool call is a fresh shell, so the tracked
        stack is the real one. An error (empty stack, index out of range) changes nothing, as in bash."""
        nocd = "-n" in args   # -n: the stack changes, the directory does not (bash 3.2, measured with `dirs -l -p`)
        args = [a for a in args if a != "-n"]
        dirs = [self.cwd] + list(self.stack[::-1])
        arg = args[0] if len(args) == 1 else None
        index = re.fullmatch(r"[+-]\d+", arg or "")
        if len(args) > 1 or (arg and arg.startswith("-") and not index):
            self.cwd, self.stack = UNKNOWN, ()   # not modelled: `--`, other options
            return
        i = None
        if index:
            n = int(arg[1:])
            i = n if arg[0] == "+" else len(dirs) - 1 - n
            if not 0 <= i < len(dirs):
                return   # index out of range
        if name == "pushd":
            if arg is None:
                if len(dirs) > 1 and not nocd:   # swap the top two; `pushd -n` alone does nothing
                    dirs[0], dirs[1] = dirs[1], dirs[0]
            elif i is not None:   # rotate: entry i becomes the current directory (with -n only the stack turns)
                dirs = dirs[:1] + (dirs[i:] + dirs[:i])[1:] if nocd else dirs[i:] + dirs[:i]
            else:
                dirs.insert(1 if nocd else 0, resolve(self.cwd, arg))
        else:
            if len(dirs) < 2 or (arg and not index):
                return   # directory stack empty, or `popd <word>`: an error
            i = 0 if i is None else i
            del dirs[max(i, 1) if nocd else i]   # `popd -n` and `popd -n +0` remove the stack top
        self.cwd, self.stack = dirs[0], tuple(dirs[:0:-1])

    # ---- git -------------------------------------------------------------------------------------------------
    def git(self, args: list[str], cwd: str | None):
        i = 0
        while i < len(args) and args[i].startswith("-"):
            if args[i] in ("-C", "-c", "--git-dir", "--work-tree", "--namespace") and i + 1 < len(args):
                if args[i] == "-c" and args[i + 1].startswith("alias."):
                    return "ask", "git takma adı (alias) tanımlayan komut ne yapacağını gizler."
                if args[i] == "-C" and args[i + 1]:   # `git -C ""` stays where it is
                    cwd = resolve(cwd, args[i + 1])
                i += 2
            else:
                i += 1
        if i >= len(args):
            return None
        sub, rest = args[i], args[i + 1:]
        if sub == "push":
            return self.push(rest, cwd)
        if sub == "add" and self.bulk_add(rest):
            return "deny", "Toplu ekleme (git add -A / --all / .) yasak; dosyaları açık yollarıyla ekleyin."
        if sub == "commit" and self.branch(cwd) in MAIN:
            return "deny", "Ana dalda kayıtlı değişiklik (commit) yapılmaz; kendi dalınızda yapın."
        if sub in ("fetch", "pull") and self.shallow(rest):
            return "deny", "Sığ fetch ortak klonu sığ yapar; derinlik parametresi olmadan çekin."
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
            if self.branch(cwd) in MAIN:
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
            if target in MAIN:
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
                if method == "DELETE" or re.search(r"/git/refs/heads/(main|master)\b", p):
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
        if re.search(r"\|\s*(?:sudo\s+)?(?:bash|sh|zsh|dash)\b(?!\s+\S+\.sh)|\b(?:bash|sh|zsh|dash)\s*<<<", command) and depth == 0:
            if re.search(r"\b(git|gh)\b", command):
                return "ask", "Kabuğa borudan verilen komut görünmüyor; ne yaptığını siz onaylayın."
        if re.search(r"\bkill\b[^;&|\n]*(\$\(|`)\s*pgrep\b", command):
            return "deny", "Adla bulunan süreçleri öldürmek başka işleri de durdurur."
        try:
            items = pieces(command)
        except ValueError:
            return None  # unbalanced quotes: let it through, the shell would fail anyway
        # One frame per nesting level: `(` (a subshell, restored at `)`) or a compound command (`{`, `if`, a loop,
        # `case`: same shell). Each frame remembers the state at the start of its current and-or list and pipeline.
        # A pipeline element or a list sent to the background with `&` runs in a subshell: at `|` the next element
        # starts from the pipeline's start state, a pipeline of several elements leaves that state behind it, and
        # `&` restores the list's start state.
        found, state = None, lambda: (self.cwd, self.stack)
        frames = [{"kind": "", "list": state(), "pipe": state(), "multi": False}]
        case_pattern = False

        def restore(st):
            self.cwd, self.stack = st

        def end_pipeline(f):
            if f["multi"]:
                restore(f["pipe"])
            f["multi"], f["pipe"] = False, state()

        def push(kind):
            nonlocal body
            frames.append({"kind": kind, "list": state(), "pipe": state(), "multi": False, "saved": state(),
                           "body": body})
            body = False

        body, k = False, -1   # body: the next `{`/`(` is a function body, which does not run where it is defined
        while k + 1 < len(items):
            k += 1
            seg, f = items[k], frames[-1]
            if isinstance(seg, tuple):   # a here-document body: read as commands of a new shell (`bash <<EOF`)
                v = self.nested(seg[1], depth)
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
                    end_pipeline(f)
                    if seg == "&":
                        restore(f["list"])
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
            while True:   # head words, then perhaps a function header, then the rest from its head again
                while seg and (seg[0] in HEADS | OPENERS | CLOSERS or seg[0] == "time"):   # head words of a command only
                    head, seg = seg[0], seg[1:]
                    if head == "time":   # the `time` keyword runs what follows in the same shell
                        seg = seg[1:] if seg[:1] == ["-p"] else seg
                        continue
                    if head in CLOSERS and len(frames) > 1 and frames[-1]["kind"] not in ("", "("):
                        end_pipeline(frames[-1])
                        case_pattern = False
                        closed = frames.pop()
                        if closed["body"]:   # a function body: judged, but its `cd` is not applied at definition
                            restore(closed["saved"])
                    elif head in OPENERS:
                        push(head)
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
            words = seg
            while words and (words[0] in ("builtin", "command") or re.match(r"^[A-Za-z_][A-Za-z0-9_]*=", words[0])):
                words = words[1:]
            if words and words[0] in ("cd", "pushd", "popd"):
                self.chdir(words)
                continue
            v = self.argv(seg, depth)
            if v and v[0] == "deny":
                return v
            if v and found is None:
                found = v
        return found


def decide(command: str, cwd: str | None = None, branch: str | None = None):
    return Brake(cwd, branch).command(command)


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
        verdict = decide(str(tool_input.get("command") or ""), tool_input.get("cwd") or data.get("cwd"))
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
