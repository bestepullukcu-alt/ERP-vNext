#!/bin/sh
# EES-HOOK main-commit-guard 1
# Installed as <git hooks folder>/pre-commit by scripts/ees/git_hooks.py; source: scripts/hooks/git-pre-commit.sh.
# No commit on main/master (AGENTS.md core rule 8). Git itself is asked, at the moment of the commit, which branch the
# checkout is on, so the answer holds whatever the command text looked like and whichever tool or person ran it.
# The name is compared without regard to case: on a file system that ignores case (macOS, Windows) a branch named
# Main shares its file with main. Every other branch and a detached HEAD pass.
# `git commit --no-verify` skips every hook: a person's choice (the command brake refuses that flag for agents).
# Only `git commit` runs this hook: a merge, a fast-forward, a reset or `git update-ref` can still move main.
# Nothing but the shell and git is used: no other program has to be on PATH (git puts its own folder there for a hook).
# A detached HEAD is exit status 1 of `git symbolic-ref -q`; any other failure means the branch could not be read, and
# then the commit is refused rather than let through.
ref=$(git symbolic-ref -q HEAD 2>/dev/null)
status=$?
if [ "$status" -eq 1 ]; then
	exit 0
fi
if [ "$status" -ne 0 ]; then
	printf '%s\n' "EES: dal okunamadı (git symbolic-ref hata verdi); kayıt durduruldu." >&2
	exit 1
fi
case "$ref" in
refs/heads/[Mm][Aa][Ii][Nn] | refs/heads/[Mm][Aa][Ss][Tt][Ee][Rr])
	printf '%s\n' "EES: ana dalda kayıtlı değişiklik (commit) yapılmaz. Kendi dalınıza geçin: git switch -c <dal>" >&2
	exit 1
	;;
esac
exit 0
