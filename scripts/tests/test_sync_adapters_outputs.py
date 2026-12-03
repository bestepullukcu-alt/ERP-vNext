"""EES-BAGLAMA-01, Codex round 2 (structural fix) — every scenario Codex measured in rounds 1 and 2 is replayed against the
REAL generator: sync_adapters.main() in write mode, on a temporary copy of the instruction folders. A refused run must
exit 2 and leave every file of the copy byte-identical (nothing written before the check). Run by
scripts/run_phase1_gates.sh:

    python3 -m unittest discover -s scripts/tests -p 'test_*.py'

The instruction budget (link check over the whole repository) is switched off in the copy only; it has its own tests.

EES rebuild (2026-11-18): the generator lives in scripts/ees/ and the manifest's only EES items are the skills ees-ct and
ees-module-research. A case that needs an EES agent or a Codex target adds one to the copy (probe_agent): a source in
.ees/agents/ of the copy and its manifest item, nothing in the repository.
"""

from __future__ import annotations

import contextlib
import hashlib
import importlib.util
import io
import json
import os
import shutil
import subprocess
import sys
import tempfile
import unittest
from pathlib import Path

REPO = Path(__file__).resolve().parents[2]
SPEC = importlib.util.spec_from_file_location("sync_adapters", REPO / "scripts" / "ees" / "sync_adapters.py")
sa = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(sa)

COPIED = [".ees", ".antigravity/agents", ".antigravity/skills", ".antigravity/rules", ".claude/agents", ".claude/skills",
          ".claude/rules", ".codex/agents", ".agents"]
OLD_OUTPUTS = [".claude/rules/agents-core.md", ".claude/rules/localization-standard.md", ".claude/agents/l10n-agent.md",
               ".claude/agents/module-pack-author.md", ".claude/agents/security-agent.md",
               ".claude/skills/control-tower/SKILL.md", ".claude/skills/resx-check/SKILL.md",
               ".codex/agents/l10n-agent.toml", ".codex/agents/module-pack-author.toml",
               ".codex/agents/security-agent.toml", ".agents/skills/control-tower/SKILL.md",
               ".agents/skills/resx-check/SKILL.md", ".agents/rules/localization-standard.md"]


PROBE_SOURCE = "---\ntier: standard\ncard: core\n---\n\n# Probe agent\n"


def can_symlink(where: Path) -> bool:
    try:
        os.symlink(where / "nowhere", where / ".probe-link")
        os.unlink(where / ".probe-link")
        return True
    except (OSError, NotImplementedError):
        return False


class RealGenerator(unittest.TestCase):
    def setUp(self):
        self.tmp = tempfile.TemporaryDirectory()
        self.root = Path(self.tmp.name) / "repo"
        self.root.mkdir()
        for name in ("AGENTS.md", "CLAUDE.md"):
            shutil.copy2(REPO / name, self.root / name)
        for rel in COPIED:
            shutil.copytree(REPO / rel, self.root / rel, symlinks=True)
        self.saved = (sa.ROOT, sa.check_instruction_budget)
        sa.ROOT = self.root
        sa.check_instruction_budget = lambda manifest, planned=None: ([], [])   # 2026-12-03: main() passes the planned text

    def tearDown(self):
        sa.ROOT, sa.check_instruction_budget = self.saved
        sa.load_manifest()
        self.tmp.cleanup()

    # --- helpers -------------------------------------------------------------------------------------------------
    def snapshot(self) -> dict:
        seen = {}
        for p in sorted(self.root.rglob("*")):
            rel = p.relative_to(self.root).as_posix()
            if p.is_symlink():
                seen[rel] = "link:" + os.readlink(p)
            elif p.is_file():
                seen[rel] = hashlib.sha256(p.read_bytes()).hexdigest()
        return seen

    def run_main(self, *args: str) -> tuple[int, str]:
        argv, sys.argv = sys.argv, ["sync_adapters.py", *args]
        try:
            with contextlib.redirect_stdout(io.StringIO()) as buf:
                code = sa.main()
        finally:
            sys.argv = argv
        return code, buf.getvalue()

    def manifest(self, change) -> None:
        p = self.root / ".ees" / "adapters.json"
        data = json.loads(p.read_text(encoding="utf-8"))
        change(data)
        p.write_text(json.dumps(data, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")

    def source(self, rel: str, old: str, new: str) -> None:
        p = self.root / rel
        text = p.read_text(encoding="utf-8")
        self.assertIn(old, text)
        p.write_text(text.replace(old, new, 1), encoding="utf-8")

    def item(self, data: dict, name: str) -> dict:
        return next(i for i in data["items"] if i["id"] == name)

    def probe_agent(self) -> None:
        """An EES agent with a Claude Code and a Codex target, in the copy only: the agent-only and Codex-only rules stay
        tested on the real generator while the manifest has no EES agent."""
        src = self.root / ".ees" / "agents" / "probe.md"
        src.parent.mkdir(parents=True, exist_ok=True)
        src.write_text(PROBE_SOURCE, encoding="utf-8")
        self.manifest(lambda d: d["items"].append(
            {"id": "ees-probe", "kind": "agent", "source": ".ees/agents/probe.md", "compose": [".ees/cards/core.md"],
             "targets": [{"tool": "claude-code", "format": "markdown", "path": ".claude/agents/ees-probe.md",
                          "frontmatter": {"name": "ees-probe", "description": "d", "tools": "Read"}},
                         {"tool": "codex", "format": "codex-agent-toml", "path": ".codex/agents/ees-probe.toml",
                          "fields": {"name": "ees-probe", "description": "d"}}]}))

    def append(self, rel: str, text: str) -> None:
        p = self.root / rel
        p.write_text(p.read_text(encoding="utf-8") + text, encoding="utf-8")

    def refused(self, needle: str) -> None:
        before = self.snapshot()
        code, out = self.run_main()
        self.assertEqual(code, 2, out)
        self.assertIn(needle, out)
        self.assertEqual(self.snapshot(), before, "a file changed although the run was refused")

    # --- control -------------------------------------------------------------------------------------------------
    def test_the_copy_is_in_sync_and_a_write_changes_nothing(self):
        code, out = self.run_main("--check")
        self.assertEqual(code, 0, out)
        before = self.snapshot()
        code, out = self.run_main()
        self.assertEqual(code, 0, out)
        self.assertEqual(self.snapshot(), before)

    def test_the_old_outputs_are_generated_byte_identical(self):
        manifest = sa.load_manifest()
        planned = {t["path"]: sa.render(i, t) for i in manifest["items"] for t in i["targets"]}
        for path in OLD_OUTPUTS:
            self.assertEqual(planned[path], (REPO / path).read_bytes().decode("utf-8").replace("\r\n", "\n"), path)

    # --- Codex round 2, ENGEL 1: symbolic links in the target path -----------------------------------------------
    def test_a_target_that_is_a_symbolic_link_is_refused_before_any_write(self):
        if not can_symlink(self.root):
            self.skipTest("symbolic links are not available here")
        target = self.root / ".claude" / "skills" / "ees-ct" / "SKILL.md"
        target.unlink()
        os.symlink(Path("..") / ".." / "rules" / "agents-core.md", target)
        self.refused("symbolic link")

    def test_a_parent_folder_that_is_a_symbolic_link_is_refused_before_any_write(self):
        if not can_symlink(self.root):
            self.skipTest("symbolic links are not available here")
        agents = self.root / ".claude" / "agents"
        shutil.rmtree(agents)
        os.symlink(Path("rules"), agents)
        self.refused("symbolic link")

    # --- round 1, finding 1: forbidden targets and non-canonical paths -------------------------------------------
    def test_a_dot_slash_ees_source_is_refused(self):
        def change(d):
            d["items"].append({"id": "ees-probe", "kind": "rule", "source": "./.ees/cards/core.md",
                               "targets": [{"tool": "claude-code", "format": "markdown",
                                            "path": ".claude/rules/ees-probe.md"}]})
        self.manifest(change)
        self.refused("not a canonical repository path")

    def test_a_forbidden_target_is_refused(self):
        self.manifest(lambda d: self.item(d, "ees-ct")["targets"].append(
            {"tool": "claude-code", "format": "markdown", "path": ".claude/rules/ees-probe.md",
             "frontmatter": {"name": "ees-probe", "description": "d"}}))
        self.refused("pilot boundary")

    def test_a_codex_skill_target_is_refused(self):
        self.manifest(lambda d: self.item(d, "ees-ct")["targets"].append(
            {"tool": "codex+antigravity", "format": "markdown", "path": ".agents/skills/ees-probe/SKILL.md",
             "frontmatter": {"name": "ees-probe", "description": "d", "disable-model-invocation": True}}))
        self.refused("pilot boundary")

    # --- round 2, ENGEL 2 and round 1, finding 6: the name that is really written --------------------------------
    def test_a_name_masked_by_an_unused_fields_object_is_refused(self):
        def change(d):
            t = self.item(d, "ees-module-research")["targets"][0]
            t["frontmatter"]["name"] = "module-research"
            t["fields"] = {"name": "ees-mask"}
        self.manifest(change)
        self.refused("does not use 'fields'")

    def test_the_generated_name_is_checked_not_the_manifest(self):
        # the manifest check is bypassed on purpose: only the output check can see the real name
        real = sa.validate_manifest
        sa.validate_manifest = lambda data: None
        try:
            # the Markdown header of a skill, then the TOML header of a Codex agent
            self.manifest(lambda d: self.item(d, "ees-module-research")["targets"][0]["frontmatter"].update(
                name="module-research"))
            self.refused("lacks the 'ees-' prefix")
            self.manifest(lambda d: self.item(d, "ees-module-research")["targets"][0]["frontmatter"].update(
                name="ees-module-research"))
            self.probe_agent()
            self.manifest(lambda d: self.item(d, "ees-probe")["targets"][1]["fields"].update(name="l10n-agent"))
            self.refused("lacks the 'ees-' prefix")
        finally:
            sa.validate_manifest = real

    def test_a_generated_name_used_twice_is_refused(self):
        self.manifest(lambda d: self.item(d, "ees-module-research")["targets"][0]["frontmatter"].update(name="ees-ct"))
        real = sa.validate_manifest
        sa.validate_manifest = lambda data: None
        try:
            self.refused("is also used by")
        finally:
            sa.validate_manifest = real

    # --- round 2, finding 3 and round 1, finding 4: the frontmatter keys -----------------------------------------
    def test_a_flow_style_frontmatter_is_refused(self):
        self.probe_agent()
        self.source(".ees/agents/probe.md", "tier: standard\ncard: core", '{"tier": top, "card": core}')
        self.refused("in the frontmatter — write it once")

    def test_a_flow_style_mapping_with_other_keys_is_refused(self):
        self.probe_agent()
        self.source(".ees/agents/probe.md", "tier: standard\ncard: core", "{other: x, tier: top, card: core}")
        self.refused("in the frontmatter — write it once")

    def test_a_commented_field_is_refused(self):
        self.source(".ees/skills/module-research/SKILL.md", "tier: standard", "tier: standard # not")
        self.refused("unsupported 'tier'")

    def test_a_card_that_disagrees_with_the_manifest_is_refused(self):
        # the ees-ct source says 'card: ct'; a manifest that composes the ct card first disagrees with it
        self.manifest(lambda d: self.item(d, "ees-ct").update(compose=[".ees/cards/ct.md", ".ees/cards/core.md"]))
        self.refused("says 'card: ct'")

    # --- round 2, finding 4 and round 1, finding 5: model fields -------------------------------------------------
    def test_a_skill_target_with_its_own_model_is_refused(self):
        self.manifest(lambda d: self.item(d, "ees-ct")["targets"][0]["frontmatter"].update(model="haiku"))
        self.refused("writes model itself")

    def test_an_unmapped_tool_target_with_its_own_model_is_refused(self):
        self.probe_agent()
        self.manifest(lambda d: self.item(d, "ees-probe")["targets"][1]["fields"].update(model="test-model"))
        self.refused("writes model itself")

    def test_a_generated_model_that_differs_from_the_tier_is_refused(self):
        # bypass the render-time check: the output check alone must see the extra model field
        self.manifest(lambda d: self.item(d, "ees-ct")["targets"][0]["frontmatter"].update(model="haiku"))
        real = sa.tier_fields
        sa.tier_fields = lambda tool, tier, own, where: {}
        try:
            self.refused("differ from what tier")
        finally:
            sa.tier_fields = real

    # --- blind check 4: new variants against the same two properties ---------------------------------------------
    def test_n1_a_non_ascii_look_alike_ees_path_is_refused(self):
        # 'ſ' (U+017F) folds to 's' on a case-insensitive APFS volume
        def change(d):
            self.item(d, "localization-standard")["compose"] = [".ee\u017f/cards/core.md"]
        self.manifest(change)
        self.refused("not a canonical repository path")

    def test_n1d_n13_n14_the_managed_folders_are_fixed(self):
        for extra in (".claude/rule\u017f", ".agents/workflows", ".cursor/rules"):
            with self.subTest(extra=extra):
                self.manifest(lambda d: d["managed_dirs"].append(extra))
                self.refused("managed_dirs must be exactly")
                self.manifest(lambda d: d["managed_dirs"].remove(extra))

    def test_n2_a_target_that_is_a_hard_link_is_refused(self):
        target = self.root / ".claude" / "skills" / "ees-ct" / "SKILL.md"
        target.unlink()
        try:
            os.link(self.root / ".claude" / "rules" / "agents-core.md", target)
        except (OSError, NotImplementedError):
            self.skipTest("hard links are not available here")
        self.refused("hard link")

    def test_n3_a_source_that_is_a_hard_link_is_refused(self):
        probe = self.root / ".antigravity" / "rules" / "probe.md"
        try:
            os.link(self.root / ".ees" / "cards" / "core.md", probe)
        except (OSError, NotImplementedError):
            self.skipTest("hard links are not available here")
        self.manifest(lambda d: d["items"].append(
            {"id": "probe", "kind": "rule", "source": ".antigravity/rules/probe.md",
             "targets": [{"tool": "claude-code", "format": "markdown", "path": ".claude/rules/probe.md"}]}))
        self.refused("hard link")

    def test_n4_a_target_that_is_a_directory_is_refused(self):
        target = self.root / ".claude" / "skills" / "ees-ct" / "SKILL.md"
        target.unlink()
        target.mkdir()
        self.refused("is not a file")

    def test_n6_an_unknown_or_misplaced_tool_label_is_refused(self):
        for tool in ("Claude-Code", "claude", "codex"):
            with self.subTest(tool=tool):
                self.manifest(lambda d: self.item(d, "ees-ct")["targets"][0].update(tool=tool))
                self.refused("is unknown or does not write there")
                self.manifest(lambda d: self.item(d, "ees-ct")["targets"][0].update(tool="claude-code"))

    def test_n7_one_name_per_tool_whatever_the_kind(self):
        # a skill named like an agent of the same tool
        self.probe_agent()
        self.manifest(lambda d: self.item(d, "ees-ct")["targets"][0]["frontmatter"].update(name="ees-probe"))
        self.refused("is used by")

    def test_n8_n9_a_toml_key_that_is_not_a_plain_name_is_refused(self):
        self.probe_agent()
        for key in ('"name"', "zz = 1\n[t]\nyy", '"model"', "model "):
            with self.subTest(key=key):
                self.manifest(lambda d: self.item(d, "ees-probe")["targets"][1]["fields"].update({key: "x"}))
                self.refused("is not a plain name")
                self.manifest(lambda d: self.item(d, "ees-probe")["targets"][1]["fields"].pop(key))

    def test_n10_n11_a_yaml_key_or_value_that_could_hide_a_field_is_refused(self):
        self.manifest(lambda d: self.item(d, "ees-ct")["targets"][0]["frontmatter"].update({"model ": "haiku"}))
        self.refused("is not a plain name")
        self.manifest(lambda d: self.item(d, "ees-ct")["targets"][0]["frontmatter"].pop("model "))
        self.manifest(lambda d: self.item(d, "ees-module-research")["targets"][0]["frontmatter"].update(
            zz='"open\nclose"\n"name": module-research'))
        self.refused("without line breaks")

    def test_an_unreadable_generated_header_line_is_refused(self):
        # bypass the manifest check: the output reader alone must refuse a header line it cannot read
        self.manifest(lambda d: self.item(d, "ees-ct")["targets"][0]["frontmatter"].update({"zz ": "x"}))
        real = sa.validate_manifest
        sa.validate_manifest = lambda data: None
        try:
            self.refused("unreadable frontmatter line")
        finally:
            sa.validate_manifest = real

    def test_n12_a_source_with_a_byte_order_mark_is_refused(self):
        p = self.root / ".ees" / "skills" / "module-research" / "SKILL.md"
        p.write_bytes(b"\xef\xbb\xbf" + p.read_bytes())
        self.refused("byte order mark")

    def test_n15_a_stray_file_stops_the_run_before_any_write(self):
        (self.root / ".claude" / "agents" / "stray.md").write_text("x\n", encoding="utf-8")
        self.append(".ees/cards/ct.md", "\nSatır (değişti)\n")
        before = self.snapshot()
        code, out = self.run_main()
        self.assertEqual(code, 1, out)
        self.assertIn("nothing written", out)
        self.assertEqual(self.snapshot(), before)

    def test_f2_a_finder_ds_store_file_is_not_a_stray(self):
        for folder in (".claude/skills", ".agents/skills", ".claude/skills/ees-ct", ".claude/agents"):
            (self.root / folder / ".DS_Store").write_bytes(b"\x00\x00\x00\x01Bud1")
        code, out = self.run_main("--check")
        self.assertEqual(code, 0, out)
        self.assertNotIn("UNMANAGED", out)
        code, out = self.run_main()
        self.assertEqual(code, 0, out)
        self.assertTrue((self.root / ".claude" / "skills" / ".DS_Store").is_file())   # left alone, never deleted

    def test_f2_only_a_plain_file_named_ds_store_is_ignored(self):
        near = self.root / ".claude" / "skills" / ".DS_Store.md"
        near.write_text("x\n", encoding="utf-8")
        code, out = self.run_main("--check")
        self.assertEqual(code, 1, out)
        self.assertIn("UNMANAGED .claude/skills/.DS_Store.md", out)
        near.unlink()
        if can_symlink(self.root):
            os.symlink(self.root / "AGENTS.md", self.root / ".claude" / "skills" / ".DS_Store")
            code, out = self.run_main("--check")
            self.assertEqual(code, 1, out)
            self.assertIn("UNMANAGED .claude/skills/.DS_Store", out)

    # --- blind check 4, re-check: small gaps --------------------------------------------------------------------
    def test_x6_x12_names_and_keys_ignore_letter_case(self):
        self.manifest(lambda d: self.item(d, "ees-module-research")["targets"][0]["frontmatter"].update(name="ees-CT"))
        self.refused("is used by")
        self.manifest(lambda d: self.item(d, "ees-module-research")["targets"][0]["frontmatter"].update(
            name="ees-module-research"))
        self.manifest(lambda d: self.item(d, "ees-module-research")["targets"][0]["frontmatter"].update(
            NAME="module-research"))
        self.refused("differ only in letter case")

    def test_the_output_check_alone_compares_names_without_letter_case(self):
        self.manifest(lambda d: self.item(d, "ees-module-research")["targets"][0]["frontmatter"].update(name="ees-CT"))
        real = sa.validate_manifest
        sa.validate_manifest = lambda data: None
        try:
            self.refused("is also used by")
        finally:
            sa.validate_manifest = real

    def test_x5b_profile_counts_as_a_model_field(self):
        self.probe_agent()
        self.manifest(lambda d: self.item(d, "ees-probe")["targets"][1]["fields"].update(profile="fast"))
        self.refused("writes profile itself")

    def test_x3_a_sync_tmp_target_is_reserved(self):
        self.manifest(lambda d: self.item(d, "l10n-agent")["targets"][0].update(path=".claude/agents/l10n-agent.md.sync-tmp"))
        self.refused("reserved for the generator")

    def test_x2_x13_a_squatted_temporary_name_does_not_matter(self):
        # the old fixed '<target>.sync-tmp' name is occupied by a folder; the generator uses a fresh name instead
        skill = self.root / ".claude" / "skills" / "ees-ct"
        (skill / "SKILL.md.sync-tmp").mkdir()
        self.append(".ees/cards/ct.md", "\nSatır (değişti)\n")
        code, out = self.run_main()
        self.assertEqual(code, 0, out)          # no crash, no half write: every output is written in full
        self.assertTrue((skill / "SKILL.md.sync-tmp").is_dir())
        self.assertIn("Satır (değişti)", (skill / "SKILL.md").read_text(encoding="utf-8"))
        self.assertEqual(self.run_main("--check")[0], 0)
        self.assertEqual(list((self.root / ".claude").rglob("*.sync-tmp")),
                         [skill / "SKILL.md.sync-tmp"])   # no temporary file left

    # --- EES rebuild (2026-11-18): the new wiring on the real generator ------------------------------------------
    def test_a_stale_generated_copy_fails_the_check(self):
        # a card change without a regeneration is drift in the copy that carries the card
        self.append(".ees/cards/ct.md", "\nSatır (değişti)\n")
        code, out = self.run_main("--check")
        self.assertEqual(code, 1, out)
        self.assertIn("DRIFT .claude/skills/ees-ct/SKILL.md differs from source "
                      ".ees/cards/core.md + .ees/cards/ct.md + .ees/skills/ct/SKILL.md; run python3 scripts/ees/sync_adapters.py",
                      out)
        self.assertNotIn("DRIFT .claude/skills/ees-module-research", out)   # it carries no card

    def test_a_deleted_generated_copy_fails_the_check(self):
        # the real --check entry point: a listed target that is gone is MISSING, never a clean "OK"
        (self.root / ".claude" / "skills" / "ees-module-research" / "SKILL.md").unlink()
        code, out = self.run_main("--check")
        self.assertEqual(code, 1, out)
        self.assertIn("MISSING .claude/skills/ees-module-research/SKILL.md (source .ees/skills/module-research/SKILL.md; "
                      "run python3 scripts/ees/sync_adapters.py)", out)
        self.assertNotIn("OK ", out)

    # --- the instruction budget wired into the real --check (every merge point of main and the budget function) ---
    def real_check_with_budget(self, budget: dict) -> tuple[int, str]:
        """Regenerate the copy (budget off, as in setUp), so every generated copy matches; then make the given dict the
        copy's whole instruction budget and run the real --check with the real budget function."""
        code, out = self.run_main()
        self.assertEqual(code, 0, out)
        self.manifest(lambda d: d.update(instruction_budget=budget))
        sa.check_instruction_budget = self.saved[1]
        return self.run_main("--check")

    def budget_on_the_card(self, **limits) -> tuple[int, str]:
        return self.real_check_with_budget({"files": [{"path": ".ees/cards/core.md", **limits}]})

    def test_a_missing_instruction_file_fails_the_check(self):
        code, out = self.real_check_with_budget({"files": [{"path": ".ees/cards/absent.md", "max_bytes": 10000}]})
        self.assertEqual(code, 1, out)
        self.assertIn("MISSING .ees/cards/absent.md (instruction file)", out)
        self.assertNotIn("OK ", out)

    def test_a_warning_threshold_is_reported_without_failing_the_check(self):
        size = len((self.root / ".ees" / "cards" / "core.md").read_bytes())
        code, out = self.budget_on_the_card(max_bytes=size, warn_bytes=size - 1)
        self.assertEqual(code, 0, out)
        self.assertIn(f"WARN .ees/cards/core.md is {size} bytes; warning threshold {size - 1}", out)

    def test_a_forbidden_pattern_fails_the_check(self):
        code, out = self.budget_on_the_card(forbidden_regex=["(?m)^# "])
        self.assertEqual(code, 1, out)
        self.assertIn("FORBIDDEN .ees/cards/core.md matches '(?m)^# '", out)
        self.assertNotIn("OK ", out)

    def test_a_core_source_without_its_block_fails_the_check(self):
        code, out = self.real_check_with_budget({"files": [], "core": {"source": ".ees/cards/core.md", "required_text": []}})
        self.assertEqual(code, 1, out)
        self.assertIn("CORE .ees/cards/core.md: needs exactly one", out)
        self.assertNotIn("OK ", out)

    def test_an_oversize_card_fails_the_check_although_its_copy_matches(self):
        size = len((self.root / ".ees" / "cards" / "core.md").read_bytes())
        code, out = self.budget_on_the_card(max_bytes=size - 1)
        self.assertEqual(code, 1, out)
        self.assertIn(f"OVERSIZE .ees/cards/core.md is {size} bytes; limit {size - 1}", out)
        self.assertNotIn("DRIFT", out)
        self.assertNotIn("MISSING", out)
        self.assertNotIn("OK ", out)

    def test_an_over_long_card_fails_the_check_although_its_copy_matches(self):
        text = (self.root / ".ees" / "cards" / "core.md").read_text(encoding="utf-8")
        lines = text.count("\n") + (0 if text.endswith("\n") else 1)
        code, out = self.budget_on_the_card(max_lines=lines - 1)
        self.assertEqual(code, 1, out)
        self.assertIn(f"OVERLINES .ees/cards/core.md has {lines} lines; limit {lines - 1}", out)
        self.assertNotIn("DRIFT", out)
        self.assertNotIn("OK ", out)

    def test_a_card_within_its_budget_passes_the_check(self):
        # the control: the same fixture with the card inside its limits is green
        size = len((self.root / ".ees" / "cards" / "core.md").read_bytes())
        code, out = self.budget_on_the_card(max_bytes=size)
        self.assertEqual(code, 0, out)

    def test_a_hand_edited_generated_copy_fails_the_check(self):
        self.append(".claude/skills/ees-module-research/SKILL.md", "elle eklendi\n")
        code, out = self.run_main("--check")
        self.assertEqual(code, 1, out)
        self.assertIn("DRIFT .claude/skills/ees-module-research/SKILL.md", out)

    def test_a_tiered_agent_output_without_its_model_fields_is_refused(self):
        # the output check alone: the planned Claude Code output of a tiered agent loses the fields the tier gives
        self.probe_agent()
        real = sa.render

        def stripped(item, target):
            out = real(item, target)
            if target["path"] == ".claude/agents/ees-probe.md":
                self.assertIn("model: sonnet\neffort: medium\n", out)
                out = out.replace("model: sonnet\neffort: medium\n", "", 1)
            return out
        sa.render = stripped
        try:
            self.refused("differ from what tier 'standard' gives")
        finally:
            sa.render = real

    def test_the_output_check_alone_keeps_the_pilot_boundary(self):
        # the manifest check refuses these paths first; with it bypassed the output check must still refuse them
        real = sa.validate_manifest
        sa.validate_manifest = lambda data: None
        try:
            for tool, path in (("codex+antigravity", ".agents/skills/ees-ct/SKILL.md"),
                               ("claude-code", ".claude/rules/ees-ct.md")):
                with self.subTest(path=path):
                    self.manifest(lambda d: self.item(d, "ees-ct")["targets"].append(
                        {"tool": tool, "format": "markdown", "path": path,
                         "frontmatter": {"name": "ees-ct", "description": "d", "disable-model-invocation": True}}))
                    self.refused("would be written to")
                    self.manifest(lambda d: self.item(d, "ees-ct")["targets"].pop())
        finally:
            sa.validate_manifest = real

    def test_an_agent_with_a_tier_gets_the_mapped_model_fields(self):
        self.probe_agent()
        code, out = self.run_main()
        self.assertEqual(code, 0, out)
        claude = (self.root / ".claude" / "agents" / "ees-probe.md").read_text(encoding="utf-8")
        self.assertIn("model: sonnet\neffort: medium\n", claude)   # tier_map["claude-code"]["standard"]
        codex = (self.root / ".codex" / "agents" / "ees-probe.toml").read_text(encoding="utf-8")
        self.assertFalse(any(sa.is_model_key(line.split(" = ")[0]) for line in codex.split("developer_instructions")[0]
                             .split("\n") if " = " in line), "no verified Codex mapping: no model field")
        self.assertEqual(self.run_main("--check")[0], 0)


    # --- review round 3: a generated file is never an input (the pilot boundary through a relay) -----------------
    GENERATED = ".claude/skills/ees-ct/SKILL.md"

    def relay(self, source: str, path: str = ".claude/rules/relay.md", compose=None, frontmatter=None) -> None:
        item = {"id": "relay", "kind": "skill" if "/skills/" in path else "rule", "source": source,
                "targets": [{"tool": "claude-code", "format": "markdown", "path": path}]}
        if compose is not None:
            item["compose"] = compose
        if frontmatter is not None:
            item["targets"][0]["frontmatter"] = frontmatter
        self.manifest(lambda d: d["items"].append(item))

    def refused_in_both_modes(self, needle: str) -> None:
        self.refused(needle)                       # the write run: exit 2, nothing written
        before = self.snapshot()
        code, out = self.run_main("--check")
        self.assertEqual(code, 2, out)
        self.assertIn(needle, out)
        self.assertNotIn("OK ", out)
        self.assertEqual(self.snapshot(), before)

    def test_a_generated_ees_copy_is_no_source_for_an_auto_loaded_rule(self):
        # counter-example 1: the core and tower cards relayed into a rule every session loads
        self.relay(self.GENERATED)
        self.refused_in_both_modes("is a generated file")

    def test_a_generated_ees_copy_is_no_source_for_an_open_skill(self):
        # counter-example 2: no 'ees-' prefix, no disable-model-invocation
        self.relay(self.GENERATED, ".claude/skills/relay/SKILL.md", frontmatter={"name": "relay", "description": "d"})
        self.refused_in_both_modes("is a generated file")

    def test_a_generated_copy_is_no_compose_part(self):
        self.relay(".antigravity/rules/localization-standard.md", compose=[self.GENERATED])
        self.refused_in_both_modes("is a generated file")

    def test_an_old_generated_copy_is_no_source_either(self):
        for source in (".agents/skills/control-tower/SKILL.md", ".claude/rules/agents-core.md", ".codex/agents/l10n-agent.toml"):
            with self.subTest(source=source):
                self.relay(source)
                try:
                    self.refused_in_both_modes("is a generated file")
                finally:
                    self.manifest(lambda d: d["items"].pop())

    def test_any_file_in_a_managed_folder_is_no_source(self):
        # not only a listed target: anything the generator's folders hold (a stray, or a file still to be listed)
        (self.root / ".claude" / "skills" / "ees-ct" / "notes.md").write_text("# not listed\n", encoding="utf-8")
        for source in (".claude/skills/ees-ct/notes.md", ".agents/rules/notes.md", ".claude/agents/notes.md"):
            with self.subTest(source=source):
                self.relay(source)
                try:
                    self.refused_in_both_modes("it lies in a managed folder the generator writes")
                finally:
                    self.manifest(lambda d: d["items"].pop())

    def test_a_letter_case_variant_of_a_managed_folder_is_still_generated(self):
        for source in (".CLAUDE/skills/ees-ct/SKILL.md", ".Claude/Skills/ees-ct/SKILL.md", ".claude/skills/EES-CT/SKILL.md"):
            with self.subTest(source=source):
                self.relay(source)
                try:
                    self.refused_in_both_modes("is a generated file")
                finally:
                    self.manifest(lambda d: d["items"].pop())

    def test_a_non_canonical_spelling_of_an_input_is_refused(self):
        for source in ("./" + self.GENERATED, ".claude//skills/ees-ct/SKILL.md", "x/../" + self.GENERATED,
                       "/" + self.GENERATED, "../repo/" + self.GENERATED, ".ees//cards/core.md", "x/../.ees/cards/core.md",
                       ".ees/cards/../cards/core.md"):
            with self.subTest(source=source):
                self.relay(source)
                try:
                    self.refused_in_both_modes("not a canonical repository path")
                finally:
                    self.manifest(lambda d: d["items"].pop())

    def test_a_symbolic_link_is_no_way_into_ees_or_a_managed_folder(self):
        if not can_symlink(self.root):
            self.skipTest("symbolic links are not available here")
        rules = self.root / ".antigravity" / "rules"
        os.symlink(Path("..") / ".." / ".ees" / "cards", rules / "cards-link")
        os.symlink(Path("..") / ".." / ".claude" / "skills", rules / "skills-link")
        os.symlink(Path("..") / ".." / ".claude" / "skills" / "ees-ct" / "SKILL.md", rules / "relay.md")
        for source in (".antigravity/rules/cards-link/core.md", ".antigravity/rules/skills-link/ees-ct/SKILL.md",
                       ".antigravity/rules/relay.md"):
            with self.subTest(source=source):
                self.relay(source)
                try:
                    self.refused_in_both_modes("symbolic link")
                finally:
                    self.manifest(lambda d: d["items"].pop())

    def test_a_hard_link_to_a_generated_copy_is_no_source(self):
        try:
            os.link(self.root / ".claude" / "skills" / "ees-ct" / "SKILL.md", self.root / ".antigravity" / "rules" / "relay.md")
        except (OSError, NotImplementedError):
            self.skipTest("hard links are not available here")
        self.relay(".antigravity/rules/relay.md")
        self.refused_in_both_modes("hard link")

    def test_a_plain_copy_of_a_generated_file_is_no_source(self):
        # a copy under a source folder keeps the generated header line: it is refused as an input
        shutil.copy2(self.root / ".claude" / "skills" / "ees-ct" / "SKILL.md", self.root / ".antigravity" / "rules" / "relay.md")
        self.relay(".antigravity/rules/relay.md")
        self.refused_in_both_modes("holds a generated copy's header line")

    def test_the_output_check_alone_refuses_a_generated_input(self):
        # the manifest check and the header-line check are bypassed on purpose: the output check must refuse the same
        # relay on the resolved path
        self.relay(self.GENERATED)
        real, real_input = sa.validate_manifest, sa.input_text
        sa.validate_manifest, sa.input_text = (lambda data: None), sa.read_text
        try:
            self.refused_in_both_modes("resolves to a generated file")
        finally:
            sa.validate_manifest, sa.input_text = real, real_input


    # --- review rounds 4 and 5 (P1): no import chain from a file a session loads by itself reaches .ees/ ----------
    BOUNDARY = "pilot boundary — "

    def importer(self, text: str, path: str = ".claude/rules/imp.md", tool: str = "claude-code") -> None:
        (self.root / ".antigravity" / "rules" / "imp.md").write_text(text, encoding="utf-8")
        target = {"tool": tool, "format": "markdown", "path": path}
        if "/skills/" in path:
            target["frontmatter"] = {"name": "imp", "description": "d"}
        elif tool == "antigravity":
            target["frontmatter"] = {"trigger": "always_on"}
        self.manifest(lambda d: d["items"].append({"id": "imp", "kind": "skill" if "/skills/" in path else "rule",
                                                   "source": ".antigravity/rules/imp.md", "targets": [target]}))

    def write(self, rel: str, text: str) -> None:
        p = self.root / rel
        p.parent.mkdir(parents=True, exist_ok=True)
        p.write_text(text, encoding="utf-8")

    def allowed_in_both_modes(self) -> None:
        code, out = self.run_main()
        self.assertEqual(code, 0, out)
        code, out = self.run_main("--check")
        self.assertEqual(code, 0, out)

    def test_an_ees_import_into_an_auto_loaded_place_is_refused(self):
        forms = ("@.ees/cards/core.md\n", "Bkz. @.ees/cards/core.md.\n", "@./.ees/cards/core.md\n",
                 "@.EES/Cards/core.md\n", "@../../.ees/cards/core.md\n", "@.ees//cards/core.md\n",
                 "@x/../.ees/cards/core.md\n", "@/other/checkout/.ees/cards/core.md\n")   # the last: another worktree
        places = (("claude-code", ".claude/rules/imp.md"), ("antigravity", ".agents/rules/imp.md"),
                  ("codex+antigravity", ".agents/skills/imp/SKILL.md"), ("claude-code", ".claude/skills/imp/SKILL.md"))
        for text in forms:
            for tool, path in places:
                with self.subTest(text=text, path=path):
                    self.importer(text, path, tool)
                    try:
                        self.refused_in_both_modes(self.BOUNDARY + path + " reaches")
                    finally:
                        self.manifest(lambda d: d["items"].pop())

    def test_an_import_through_a_symbolic_link_into_ees_is_refused(self):
        if not can_symlink(self.root):
            self.skipTest("symbolic links are not available here")
        os.symlink(Path("..") / ".." / ".ees" / "cards", self.root / ".antigravity" / "rules" / "cards-link")
        self.importer("@../../.antigravity/rules/cards-link/core.md\n")
        self.refused_in_both_modes(".ees/cards/core.md under .ees/")

    def test_an_escaped_space_in_an_import_path_is_read(self):
        # Codex round 4, ENGEL-2 B: '@cards\ link/core.md' is one path (memory docs: a backslash before a space)
        if not can_symlink(self.root):
            self.skipTest("symbolic links are not available here")
        os.symlink(Path(".ees") / "cards", self.root / "cards link")
        self.append("CLAUDE.md", "\n@cards\\ link/core.md\n")
        self.refused_in_both_modes(self.BOUNDARY + "CLAUDE.md reaches .ees/cards/core.md under .ees/")

    def test_an_import_resolved_from_the_repository_root_is_refused_too(self):
        # the docs resolve from the importing file's folder; the root reading is the cautious side
        if not can_symlink(self.root):
            self.skipTest("symbolic links are not available here")
        os.symlink(Path(".ees") / "cards", self.root / "cards-link")
        self.importer("@cards-link/core.md\n")
        self.refused_in_both_modes(self.BOUNDARY + ".claude/rules/imp.md reaches .ees/cards/core.md under .ees/")

    def test_an_import_chain_into_ees_is_refused(self):
        # Codex round 4, ENGEL-2 A: CLAUDE.md -> relay.md -> .ees/; and a chain deeper than the docs' four hops
        self.write("relay.md", "@.ees/cards/core.md\n")
        self.append("CLAUDE.md", "\n@relay.md\n")
        self.refused_in_both_modes(self.BOUNDARY + "CLAUDE.md reaches an .ees/ path through @relay.md -> @.ees/cards/core.md")
        self.write("relay.md", "@hop/one.md\n")
        for k, name in enumerate(("one", "two", "three", "four", "five")):
            self.write(f"hop/{name}.md", f"@{('two', 'three', 'four', 'five', '../.ees/cards/core.md')[k]}"
                       + ("" if k == 4 else ".md") + "\n")
        self.refused_in_both_modes("@hop/one.md -> @two.md -> @three.md -> @four.md -> @five.md -> @../.ees/cards/core.md")

    def test_a_trailing_punctuation_mark_does_not_hide_an_import(self):
        self.write("relay.md", "@.ees/cards/core.md\n")
        self.append("CLAUDE.md", "\nBkz. @relay.md.\n")
        self.refused_in_both_modes("through @relay.md -> @.ees/cards/core.md")

    def test_an_import_cycle_ends(self):
        self.write("a.md", "@b.md\n")
        self.write("b.md", "@a.md\n")
        self.append("CLAUDE.md", "\n@a.md\n")
        self.allowed_in_both_modes()

    def test_an_import_of_a_generated_ees_copy_is_refused(self):
        # not asked by Codex, the same class: an EES skill's generated copy is EES text too
        self.append("CLAUDE.md", "\n@.claude/skills/ees-ct/SKILL.md\n")
        self.refused_in_both_modes(self.BOUNDARY + "CLAUDE.md reaches .claude/skills/ees-ct/SKILL.md, a generated EES copy")

    def test_an_import_of_an_old_generated_copy_is_allowed(self):
        self.append("CLAUDE.md", "\n@.claude/rules/localization-standard.md\n")
        self.allowed_in_both_modes()

    def test_every_instruction_file_by_name_is_a_starting_point(self):
        for rel in ("CLAUDE.md", "AGENTS.md", "CLAUDE.local.md", "sub/CLAUDE.md", "sub/deeper/AGENTS.md"):
            with self.subTest(rel=rel):
                p = self.root / rel
                original = p.read_text(encoding="utf-8") if p.exists() else None
                self.write(rel, (original or "") + "\n@./.ees/cards/core.md\n")
                try:
                    self.refused_in_both_modes(self.BOUNDARY + rel + " reaches an .ees/ path")
                finally:
                    if original is None:
                        p.unlink()
                    else:
                        p.write_text(original, encoding="utf-8")

    def test_the_check_does_not_depend_on_the_budget_list(self):
        # Codex round 4, ENGEL-3: taking CLAUDE.md off instruction_budget switched the import check off
        self.append("CLAUDE.md", "\n@.ees/cards/core.md\n")
        self.manifest(lambda d: d.pop("instruction_budget"))
        self.refused_in_both_modes(self.BOUNDARY + "CLAUDE.md reaches an .ees/ path")

    def test_a_pilot_skill_only_a_person_calls_may_import_ees(self):
        self.append(".ees/skills/module-research/SKILL.md", "\n@.ees/cards/core.md\n")
        self.allowed_in_both_modes()

    def test_an_import_in_a_code_span_across_lines_is_still_refused(self):
        # the docs do not say how a span across lines is read: the cautious side keeps it an import
        self.append("CLAUDE.md", "\nExample: `text\n@.ees/cards/core.md\nend`\n")
        self.refused_in_both_modes(self.BOUNDARY + "CLAUDE.md reaches an .ees/ path")

    def test_a_prose_mention_of_ees_is_allowed(self):
        self.importer("Kart `.ees/cards/core.md` dosyasındadır; .ees/cards/core.md okunur; e-posta ad@ees.example.\n")
        self.allowed_in_both_modes()

    def test_an_ees_import_inside_any_code_is_refused_knowingly_strict(self):
        # blind review after round 5, E1: the reader's code grammar hid real imports (A1-A4, M4); nothing hides one now
        bt = "`"
        forms = {"A1 double opener": f"{bt * 2}x @.ees/cards/core.md {bt}",
                 "A2 fence info string": f"{bt * 3} x{bt}y\n@.ees/cards/core.md\n{bt * 4}",
                 "A3 span across lines": f"a {bt}b\nc{bt} @.ees/cards/core.md {bt}d",
                 "A4 escaped backticks": f"\\{bt} @.ees/cards/core.md \\{bt}",
                 "fenced block": f"{bt * 3}text\n@.ees/cards/core.md\n{bt * 3}",
                 "inline code": f"{bt}@.ees/cards/core.md{bt}",
                 "indented block": "    @.ees/cards/core.md",
                 "HTML comment": "<!-- @.ees/cards/core.md -->",
                 "quote with a fence": f"> {bt * 3}\n> @.ees/cards/core.md\n> {bt * 3}"}
        for name, text in forms.items():
            with self.subTest(form=name):
                original = (self.root / "CLAUDE.md").read_text(encoding="utf-8")
                self.append("CLAUDE.md", "\n" + text + "\n")
                try:
                    self.refused_in_both_modes(self.BOUNDARY + "CLAUDE.md reaches an .ees/ path")
                finally:
                    (self.root / "CLAUDE.md").write_text(original, encoding="utf-8")
        self.importer(f"x\n{bt * 2}y @../../.ees/cards/core.md {bt}\n")   # M4: the same form in a generated rule
        self.refused_in_both_modes(self.BOUNDARY + ".claude/rules/imp.md reaches an .ees/ path")

    # --- blind review after round 5, E2: the start file itself ----------------------------------------------------
    def test_a_start_file_that_links_into_ees_is_refused(self):
        if not can_symlink(self.root):
            self.skipTest("symbolic links are not available here")
        (self.root / "sub").mkdir()
        os.symlink(Path("..") / ".ees" / "cards" / "core.md", self.root / "sub" / "CLAUDE.md")
        self.refused_in_both_modes(self.BOUNDARY + "sub/CLAUDE.md is itself .ees/cards/core.md under .ees/")

    def test_a_start_file_that_is_a_generated_ees_copy_is_refused(self):
        (self.root / "sub").mkdir()
        if can_symlink(self.root):
            os.symlink(Path("..") / ".claude" / "skills" / "ees-ct" / "SKILL.md", self.root / "sub" / "AGENTS.md")
            self.refused_in_both_modes(self.BOUNDARY + "sub/AGENTS.md is itself a generated EES copy")
            (self.root / "sub" / "AGENTS.md").unlink()
        shutil.copy2(self.root / ".claude" / "skills" / "ees-ct" / "SKILL.md", self.root / "sub" / "CLAUDE.md")
        self.refused_in_both_modes(self.BOUNDARY + "sub/CLAUDE.md is itself a generated EES copy")

    def test_a_generated_copy_with_ees_in_any_header_part_is_ees(self):
        # the header names its parts 'a + b + c'; an .ees/ part that is not the last one counts too
        mark = sa.GENERATED_MARK + ".ees/cards/core.md + .antigravity/rules/x.md` · kaynak özeti: `sha256:0` · yeniden üret: `x`\n"
        self.write("notes/relay.md", mark + "metin\n")
        self.append("CLAUDE.md", "\n@notes/relay.md\n")
        self.refused_in_both_modes("notes/relay.md, a generated EES copy")

    # --- blind review after round 5, Ö1: start files at any depth --------------------------------------------------
    def test_start_files_are_found_at_any_depth(self):
        cases = {"sub/.claude/rules/x.md": "Kurallar: @../../../.ees/cards/core.md\n",
                 ".claude/commands/k.md": "@../../.ees/cards/core.md\n",
                 "sub/.claude/commands/k.md": "@../../../.ees/cards/core.md\n",
                 "sub/.agents/rules/x.md": "@../../../.ees/cards/core.md\n",
                 "sub/.claude/skills/x/SKILL.md": "---\nname: x\ndescription: d\n---\n@../../../../.ees/cards/core.md\n",
                 "AGENTS.override.md": "@.ees/cards/core.md\n",
                 "sub/AGENTS.override.md": "@../.ees/cards/core.md\n"}
        for rel, text in cases.items():
            with self.subTest(rel=rel):
                self.write(rel, text)
                try:
                    self.refused_in_both_modes(self.BOUNDARY + rel + " reaches")
                finally:
                    (self.root / rel).unlink()

    def test_every_skill_md_is_a_start_file_except_the_repositorys_own_person_called_ees_skill(self):
        dmi = "---\nname: s\ndescription: d\ndisable-model-invocation: true\n---\n"
        open_ = "---\nname: s\ndescription: d\n---\n"
        cases = {".claude/skills/ees-open/SKILL.md": (open_, "@../../../.ees/cards/core.md"),        # prefix, model-open
                 ".claude/skills/plain/SKILL.md": (dmi, "@../../../.ees/cards/core.md"),            # person-called, no prefix
                 "sub/.claude/skills/ees-x/SKILL.md": (dmi, "@../../../../.ees/cards/core.md"),     # not this repository's own
                 ".claude/skills/ees-x/deeper/SKILL.md": (dmi, "@../../../../.ees/cards/core.md")}  # not a skill's own file
        for rel, (head, body) in cases.items():
            with self.subTest(rel=rel):
                self.write(rel, head + body + "\n")
                try:
                    self.refused_in_both_modes(self.BOUNDARY + rel + " reaches")
                finally:
                    (self.root / rel).unlink()

    def test_other_checkouts_and_git_internals_are_no_start_files(self):
        # a nested worktree is another checkout with its own generator; .git is never loaded as instructions
        self.write(".claude/worktrees/other/CLAUDE.md", "@../../../.ees/cards/core.md\n")
        self.write(".git/CLAUDE.md", "@../.ees/cards/core.md\n")
        self.allowed_in_both_modes()

    # --- imports read from every place they can mean -------------------------------------------------------------
    def test_a_home_relative_import_is_expanded(self):
        # blind review after round 5, D1: '@~/link.md' with a link in HOME to the card
        if not can_symlink(self.root):
            self.skipTest("symbolic links are not available here")
        home = Path(self.tmp.name) / "home"
        home.mkdir()
        os.symlink(self.root / ".ees" / "cards" / "core.md", home / "link.md")
        self.append("CLAUDE.md", "\n@~/link.md\n")
        saved = os.environ.get("HOME")
        os.environ["HOME"] = str(home)
        try:
            self.refused_in_both_modes(self.BOUNDARY + "CLAUDE.md reaches .ees/cards/core.md under .ees/ through @~/link.md")
        finally:
            if saved is None:
                os.environ.pop("HOME")
            else:
                os.environ["HOME"] = saved

    def test_a_file_outside_the_repository_is_followed(self):
        outside = Path(self.tmp.name) / "outside.md"
        outside.write_text("@x/../.ees/cards/core.md\n", encoding="utf-8")
        self.append("CLAUDE.md", f"\n@{outside}\n")
        self.refused_in_both_modes(f"through @{outside} -> @x/../.ees/cards/core.md")

    def test_a_linked_start_file_reads_imports_where_it_is_written_and_where_it_lives(self):
        if not can_symlink(self.root):
            self.skipTest("symbolic links are not available here")
        self.write("docs-src/CLAUDE-src.md", "@sib.md\n")
        (self.root / "sub").mkdir()
        os.symlink(Path("..") / "docs-src" / "CLAUDE-src.md", self.root / "sub" / "CLAUDE.md")
        for where in ("sub", "docs-src"):
            with self.subTest(sibling_in=where):
                self.write(f"{where}/sib.md", "@../.ees/cards/core.md\n")
                try:
                    self.refused_in_both_modes(self.BOUNDARY + "sub/CLAUDE.md reaches an .ees/ path through @sib.md")
                finally:
                    (self.root / where / "sib.md").unlink()

    def test_an_unreadable_start_file_is_an_error_not_a_crash(self):
        # blind review after round 5, D3: a traceback and exit 1; the contract is exit 2
        if hasattr(os, "geteuid") and os.geteuid() == 0:
            self.skipTest("root reads every file")
        self.write("sub/CLAUDE.md", "metin\n")
        p = self.root / "sub" / "CLAUDE.md"
        p.chmod(0)
        try:
            if os.access(p, os.R_OK):
                self.skipTest("file permissions are not enforced here")
            for args in ((), ("--check",)):     # no snapshot: the helper itself could not read the file
                code, out = self.run_main(*args)
                self.assertEqual(code, 2, out)
                self.assertIn("sub/CLAUDE.md: cannot be read", out)
        finally:
            p.chmod(0o644)

    # --- blind review after round 5, Ö3: the cards' floor is fixed in the generator ------------------------------
    def pad_card(self, lines: int = 0, size: int = 0) -> None:
        p = self.root / ".ees" / "cards" / "core.md"
        p.write_text(p.read_text(encoding="utf-8") + "satır\n" * lines + "x" * size, encoding="utf-8")

    def test_the_card_floor_holds_without_a_budget_row(self):
        text = (self.root / ".ees" / "cards" / "core.md").read_text(encoding="utf-8")
        self.pad_card(lines=71 - len(text.splitlines()))
        code, out = self.real_check_with_budget({"files": []})
        self.assertEqual(code, 1, out)
        self.assertIn("OVERLINES .ees/cards/core.md has 71 lines; limit 70", out)

    def test_the_manifest_may_only_tighten_the_card_floor(self):
        card = self.root / ".ees" / "cards" / "core.md"
        original = card.read_text(encoding="utf-8")
        looser = {"files": [{"path": ".ees/cards/core.md", "max_lines": 500, "max_bytes": 50000}]}
        self.pad_card(lines=71 - len(original.splitlines()))
        code, out = self.real_check_with_budget(looser)
        self.assertEqual(code, 1, out)
        self.assertIn("OVERLINES .ees/cards/core.md has 71 lines; limit 70", out)
        card.write_text(original, encoding="utf-8")
        self.pad_card(size=10001 - len(card.read_bytes()))
        code, out = self.run_main("--check")
        self.assertEqual(code, 1, out)
        self.assertIn("OVERSIZE .ees/cards/core.md is 10001 bytes; limit 10000", out)
        self.assertNotIn("OVERLINES", out)
    def test_an_ees_import_into_a_place_no_session_loads_by_itself_is_allowed(self):
        self.importer("@.ees/cards/core.md\n", ".claude/agents/imp.md")
        self.manifest(lambda d: self.item(d, "imp")["targets"][0].update(frontmatter={"name": "imp", "description": "d"}))
        self.manifest(lambda d: self.item(d, "imp").update(kind="agent"))
        self.allowed_in_both_modes()

    def test_a_prose_mention_of_ees_in_claude_md_is_allowed(self):
        self.append("CLAUDE.md", "\nYeni düzenin kartları .ees/cards/ altındadır; çekirdek kart `.ees/cards/core.md`.\n")
        code, out = self.real_check_with_budget({"files": [{"path": "CLAUDE.md", "max_bytes": 100000}]})
        self.assertEqual(code, 0, out)

    # --- blind review after round 6 -------------------------------------------------------------------------------
    def test_a_linked_folder_is_walked_like_a_real_one(self):
        # E1: the walk did not enter linked folders, so start files inside them were never read
        if not can_symlink(self.root):
            self.skipTest("symbolic links are not available here")
        cases = {".claude/commands": (Path("..") / ".ees" / "cards", ".claude/commands/checker.md"),
                 "sub/.claude/rules": (Path("..") / ".." / ".ees" / "cards", "sub/.claude/rules/checker.md"),
                 "sub/.claude/skills/ct": (Path("..") / ".." / ".." / ".ees" / "skills" / "ct", "sub/.claude/skills/ct/SKILL.md")}
        for link, (target, start) in cases.items():
            with self.subTest(link=link):
                (self.root / link).parent.mkdir(parents=True, exist_ok=True)
                os.symlink(target, self.root / link)
                try:
                    self.refused_in_both_modes(self.BOUNDARY + start + " is itself")
                finally:
                    (self.root / link).unlink()

    def test_a_link_back_up_the_tree_is_not_followed_twice(self):
        if not can_symlink(self.root):
            self.skipTest("symbolic links are not available here")
        (self.root / "sub").mkdir()
        os.symlink(Path(".."), self.root / "sub" / "loop")
        self.allowed_in_both_modes()

    def test_a_linked_folder_outside_the_repository_is_not_walked(self):
        # a known limit: a folder outside the repository is not walked (a link to '/' would read the whole disk)
        if not can_symlink(self.root):
            self.skipTest("symbolic links are not available here")
        outside = Path(self.tmp.name) / "outside"
        outside.mkdir()
        (outside / "CLAUDE.md").write_text("@x/../.ees/cards/core.md\n", encoding="utf-8")
        os.symlink(outside, self.root / "ext")
        self.allowed_in_both_modes()

    def test_an_unreadable_folder_is_an_error_not_a_crash(self):
        if hasattr(os, "geteuid") and os.geteuid() == 0:
            self.skipTest("root reads every folder")
        folder = self.root / "sub"
        folder.mkdir()
        folder.chmod(0)
        try:
            if os.access(folder, os.R_OK):
                self.skipTest("folder permissions are not enforced here")
            for args in ((), ("--check",)):
                code, out = self.run_main(*args)
                self.assertEqual(code, 2, out)
                self.assertIn("sub: the folder cannot be read", out)
        finally:
            folder.chmod(0o755)

    def test_only_the_repositorys_own_worktrees_folder_is_skipped(self):
        # D1: 'worktrees' was skipped at any depth
        self.write("sub/.claude/worktrees/x/CLAUDE.md", "@../../../../.ees/cards/core.md\n")
        self.refused_in_both_modes(self.BOUNDARY + "sub/.claude/worktrees/x/CLAUDE.md reaches an .ees/ path")

    def test_a_start_file_that_is_a_hard_link_is_refused(self):
        # D2: a hard link of an .ees/ file under a start file's name (no checkout holds one)
        (self.root / "sub").mkdir()
        try:
            os.link(self.root / ".ees" / "standards" / "model-tiers.md", self.root / "sub" / "CLAUDE.md")
        except (OSError, NotImplementedError):
            self.skipTest("hard links are not available here")
        self.refused_in_both_modes(self.BOUNDARY + "sub/CLAUDE.md is a hard link")

    def test_an_import_path_with_a_nul_byte_is_an_error_not_a_crash(self):
        # D3: binary data read as text gave a traceback and exit 1
        (self.root / "bin-data.md").write_bytes(b"x @~a\x00b y\n")   # '~' + NUL: the home lookup itself fails
        self.append("CLAUDE.md", "\n@bin-data.md\n")
        self.refused_in_both_modes("a path the check cannot resolve")

    def test_every_generated_header_in_a_file_is_read(self):
        # Ö1 (A10): a fake header line before the real one hid the EES origin
        fake = sa.GENERATED_MARK + ".antigravity/skills/control-tower/SKILL.md` · kaynak özeti: `sha256:0` · yeniden üret: `x`\n"
        self.write("sub/.claude/rules/relay.md", fake + (self.root / ".claude" / "skills" / "ees-ct" / "SKILL.md")
                   .read_text(encoding="utf-8"))
        self.refused_in_both_modes(self.BOUNDARY + "sub/.claude/rules/relay.md is itself a generated EES copy")

    def test_a_manifest_value_with_the_generated_header_phrase_is_refused(self):
        # Ö1 (A4): a fake header in a description came before the real one in the generated copy
        self.manifest(lambda d: self.item(d, "ees-ct")["targets"][0]["frontmatter"].update(
            description=sa.GENERATED_MARK + ".antigravity/skills/control-tower/SKILL.md`"))
        self.append("CLAUDE.md", "\n@.claude/skills/ees-ct/SKILL.md\n")
        self.refused_in_both_modes("holds the generated header phrase")

    def test_a_backtick_in_a_manifest_path_is_refused(self):
        # Ö1 (A7): a backtick ended the source name in the generated header
        self.write(".antigravity/notes/a`b.md", "# not\n")
        self.manifest(lambda d: self.item(d, "ees-ct").update(compose=[".antigravity/notes/a`b.md"]
                                                              + self.item(d, "ees-ct")["compose"]))
        self.append("CLAUDE.md", "\n@.claude/skills/ees-ct/SKILL.md\n")
        self.refused_in_both_modes("is not a canonical repository path")

    def nested_ees_target(self, d: dict) -> None:
        d["items"].append({"id": "ees-x", "kind": "skill", "source": ".ees/cards/core.md",
                           "targets": [{"tool": "claude-code", "format": "markdown",
                                        "path": ".claude/skills/ees-ct/.claude/rules/ees-x.md",
                                        "frontmatter": {"name": "ees-x", "description": "d",
                                                        "disable-model-invocation": True}}]})

    def test_an_ees_target_in_a_nested_start_folder_is_refused(self):
        # Ö1 (A6b): the manifest and output checks read only the top-level start folders
        self.manifest(self.nested_ees_target)
        self.refused_in_both_modes("pilot boundary — ees-x (.ees/) may not be generated to")

    def test_the_output_check_alone_refuses_an_ees_target_in_a_nested_start_folder(self):
        self.manifest(self.nested_ees_target)
        real = sa.validate_manifest
        sa.validate_manifest = lambda data: None
        try:
            self.refused_in_both_modes("pilot boundary — ees-x (.ees/) would be written to")
        finally:
            sa.validate_manifest = real

    def test_a_budget_limit_must_be_an_integer(self):
        # Ö2 / D4: NaN switched the floor off; text and null crashed
        for value in (float("nan"), float("inf"), "70", None, True):
            with self.subTest(value=value):
                self.manifest(lambda d: d["instruction_budget"].update(
                    files=[{"path": ".ees/cards/core.md", "max_lines": value}]))
                self.refused_in_both_modes("max_lines must be an integer")

    # --- second-tool review, round 5 ------------------------------------------------------------------------------
    TRAILING = ".,;:!?)]}>'\""   # the characters an import path is also tried without (sync_adapters.check_imports)

    def test_an_import_in_parentheses_is_followed(self):
        # F1: 'See (@audit-relay.md).' passed once ')' was no longer stripped
        self.write("audit-relay.md", "@.ees/cards/core.md\n")
        self.append("CLAUDE.md", "\nSee (@audit-relay.md).\n")
        self.refused_in_both_modes(self.BOUNDARY + "CLAUDE.md reaches an .ees/ path through @audit-relay.md -> @.ees/cards/core.md")

    def test_every_trailing_character_of_an_import_path_is_stripped(self):
        # F1: one case per character, so that dropping any one of them from the strip set turns a case red
        self.write("audit-relay.md", "@.ees/cards/core.md\n")
        original = (self.root / "CLAUDE.md").read_text(encoding="utf-8")
        for char in self.TRAILING:
            with self.subTest(char=char):
                (self.root / "CLAUDE.md").write_text(original + f"\nBkz. @audit-relay.md{char}\n", encoding="utf-8")
                try:
                    self.refused_in_both_modes("through @audit-relay.md -> @.ees/cards/core.md")
                finally:
                    (self.root / "CLAUDE.md").write_text(original, encoding="utf-8")

    def test_an_import_with_an_anchor_is_followed(self):
        # blind review after round 5: '@audit-relay.md#rules' was read as a file named 'audit-relay.md#rules'
        self.write("audit-relay.md", "@.ees/cards/core.md\n")
        self.append("CLAUDE.md", "\nSee (@audit-relay.md#rules).\n")
        self.refused_in_both_modes(self.BOUNDARY + "CLAUDE.md reaches an .ees/ path through @audit-relay.md -> @.ees/cards/core.md")

    def test_an_anchor_on_a_generated_copy_is_followed(self):
        self.append("CLAUDE.md", "\nSee @.claude/skills/ees-ct/SKILL.md#rules\n")
        self.refused_in_both_modes("a generated EES copy through @.claude/skills/ees-ct/SKILL.md")

    def two_folder_relay(self, second_next: str) -> None:
        """f1/relay.md and f2/relay.md are links to one physical shared/relay.md holding '@next.md'; CLAUDE.md imports
        f1's first. f1/next.md is plain text; f2/next.md is second_next."""
        if not can_symlink(self.root):
            self.skipTest("symbolic links are not available here")
        self.write("shared/relay.md", "@next.md\n")
        for folder in ("f1", "f2"):
            (self.root / folder).mkdir()
            os.symlink(Path("..") / "shared" / "relay.md", self.root / folder / "relay.md")
        self.write("f1/next.md", "Düz metin.\n")
        self.write("f2/next.md", second_next)
        self.append("CLAUDE.md", "\n@f1/relay.md\n@f2/relay.md\n")

    def test_a_file_linked_into_two_folders_is_read_in_each_folder(self):
        # F2 (a): the relay's real path was seen from f1, so f2's next.md (a generated EES copy) was never read
        self.two_folder_relay((self.root / ".claude" / "skills" / "ees-ct" / "SKILL.md").read_text(encoding="utf-8"))
        self.refused_in_both_modes(self.BOUNDARY + "CLAUDE.md reaches f2/next.md, a generated EES copy through "
                                   "@f2/relay.md -> @next.md")

    def test_a_plain_chain_reached_from_two_folders_is_accepted(self):
        # F2 (c)
        self.two_folder_relay("Düz metin.\n")
        self.allowed_in_both_modes()

    def test_an_import_cycle_through_two_folders_ends(self):
        # F2 (b): a cycle between two folders, and one through a link back up the tree, ends with the right answer
        self.write("a/r.md", "@../b/r.md\n")
        self.write("b/r.md", "@../a/r.md\n")
        self.append("CLAUDE.md", "\n@a/r.md\n")
        if can_symlink(self.root):
            os.symlink(Path(".."), self.root / "b" / "up")
            self.write("x.md", "@b/up/x.md\n")
            self.append("CLAUDE.md", "@x.md\n")
        self.allowed_in_both_modes()
        shutil.copy2(self.root / ".claude" / "skills" / "ees-ct" / "SKILL.md", self.root / "b" / "copy.md")
        self.write("b/r.md", "@../a/r.md\n@copy.md\n")
        self.refused_in_both_modes(self.BOUNDARY + "CLAUDE.md reaches b/copy.md, a generated EES copy through "
                                   "@a/r.md -> @../b/r.md -> @copy.md")

    # --- review round 5: every input goes through input_text ---------------------------------------------------
    def header_copy(self, extra: str = "") -> str:
        text = (self.root / ".claude" / "skills" / "ees-ct" / "SKILL.md").read_text(encoding="utf-8") + extra
        self.write(".antigravity/rules/copy.md", text)
        return ".antigravity/rules/copy.md"

    def test_a_generated_copy_is_no_core_source(self):
        # Codex round 4, ENGEL-1: extract=core read its source past the header-line check
        source = self.header_copy("\n<!-- core:start -->\n1. Probe kuralı\n<!-- core:end -->\n")
        self.manifest(lambda d: d["items"].append(
            {"id": "relay", "kind": "rule", "source": source, "extract": "core",
             "targets": [{"tool": "claude-code", "format": "markdown", "path": ".claude/rules/relay.md"}]}))
        self.refused_in_both_modes("holds a generated copy's header line")

    def test_a_plain_copy_of_a_generated_file_is_no_compose_part(self):
        # Codex round 4, ÖNEMLİ-4: the compose reading kept no test
        part = self.header_copy()
        self.relay(".antigravity/rules/localization-standard.md", compose=[part])
        self.refused_in_both_modes("holds a generated copy's header line")


class CommandLine(unittest.TestCase):
    """Blind review after round 5: one case per guard family through the real command line ('python3
    scripts/ees/sync_adapters.py --check' in a subprocess) on a temporary copy — no ROOT change, no stubbed budget. The
    copy's manifest keeps no instruction_budget rows (the copy has no docs/ for the link check); the cards' floor is in
    the script and still applies."""

    def setUp(self):
        self.tmp = tempfile.TemporaryDirectory()
        self.root = Path(self.tmp.name) / "repo"
        self.root.mkdir()
        for name in ("AGENTS.md", "CLAUDE.md"):
            shutil.copy2(REPO / name, self.root / name)
        for rel in COPIED + ["scripts/ees"]:
            shutil.copytree(REPO / rel, self.root / rel, symlinks=True)
        p = self.root / ".ees" / "adapters.json"
        data = json.loads(p.read_text(encoding="utf-8"))
        data["instruction_budget"] = {"files": []}
        p.write_text(json.dumps(data, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")

    def tearDown(self):
        self.tmp.cleanup()

    def cli(self, *args: str) -> tuple[int, str]:
        # the child stays in the test run's process group, so a runner that kills that group on a timeout kills it
        # too (a session of its own left it running); its own timeout kills it here (it starts no process itself)
        p = subprocess.Popen([sys.executable, str(self.root / "scripts" / "ees" / "sync_adapters.py"), *args],
                             cwd=self.root, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True)
        try:
            out, _ = p.communicate(timeout=120)
        except subprocess.TimeoutExpired:
            p.kill()
            p.communicate()
            self.fail("the generator did not end within 120 s")
        return p.returncode, out

    def manifest(self, change) -> None:
        p = self.root / ".ees" / "adapters.json"
        data = json.loads(p.read_text(encoding="utf-8"))
        change(data)
        p.write_text(json.dumps(data, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")

    def test_a_linked_start_folder_into_ees_is_refused(self):
        try:
            os.symlink(Path("..") / ".ees" / "cards", self.root / ".claude" / "commands")
        except (OSError, NotImplementedError):
            self.skipTest("symbolic links are not available here")
        code, out = self.cli("--check")
        self.assertEqual(code, 2, out)
        self.assertIn("pilot boundary — .claude/commands/checker.md is itself .ees/cards/checker.md under .ees/", out)

    def test_a_generated_header_phrase_in_a_manifest_value_is_refused(self):
        fake = sa.GENERATED_MARK + ".antigravity/skills/control-tower/SKILL.md`"
        self.manifest(lambda d: next(i for i in d["items"] if i["id"] == "ees-ct")["targets"][0]["frontmatter"].update(
            description=fake))
        code, out = self.cli("--check")
        self.assertEqual(code, 2, out)
        self.assertIn("holds the generated header phrase", out)

    def test_a_budget_limit_that_is_not_an_integer_is_refused(self):
        self.manifest(lambda d: d["instruction_budget"].update(
            files=[{"path": ".ees/cards/core.md", "max_lines": float("nan"), "max_bytes": float("nan")}]))
        code, out = self.cli("--check")
        self.assertEqual(code, 2, out)
        self.assertIn("max_lines must be an integer, not nan", out)

    def test_a_nested_worktrees_folder_is_scanned(self):
        p = self.root / "sub" / ".claude" / "worktrees" / "x" / "CLAUDE.md"
        p.parent.mkdir(parents=True)
        p.write_text("@../../../../.ees/cards/core.md\n", encoding="utf-8")
        code, out = self.cli("--check")
        self.assertEqual(code, 2, out)
        self.assertIn("pilot boundary — sub/.claude/worktrees/x/CLAUDE.md reaches an .ees/ path", out)

    def test_an_import_cycle_ends_on_the_command_line(self):
        # blind review after round 5: in-process, a walk that no longer ends is a hang, not a red test; the helper's
        # timeout makes it a failure
        for rel, text in (("a/r.md", "@../b/r.md\n"), ("b/r.md", "@../a/r.md\n"), ("x.md", "@b/up/x.md\n")):
            p = self.root / rel
            p.parent.mkdir(parents=True, exist_ok=True)
            p.write_text(text, encoding="utf-8")
        imports = "\n@a/r.md\n"
        try:
            os.symlink(Path(".."), self.root / "b" / "up")
            imports += "@x.md\n"
        except (OSError, NotImplementedError):
            pass
        with open(self.root / "CLAUDE.md", "a", encoding="utf-8") as f:
            f.write(imports)
        code, out = self.cli("--check")
        self.assertEqual((code, out.strip().splitlines()[-1]), (0, "OK 34 adapter(s) match their sources"), out)

    def test_the_copy_passes_the_command_line_check(self):
        code, out = self.cli("--check")
        self.assertEqual((code, out.strip().splitlines()[-1]), (0, "OK 34 adapter(s) match their sources"), out)

    def test_a_direct_ees_target_in_an_auto_loaded_place_is_refused(self):
        p = self.root / ".ees" / "adapters.json"
        data = json.loads(p.read_text(encoding="utf-8"))
        data["items"].append({"id": "ees-relay", "kind": "rule", "source": ".ees/cards/core.md",
                              "targets": [{"tool": "claude-code", "format": "markdown", "path": ".claude/rules/ees-relay.md"}]})
        p.write_text(json.dumps(data, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
        code, out = self.cli("--check")
        self.assertEqual(code, 2, out)
        self.assertIn("pilot boundary", out)

    def test_an_ees_import_is_refused(self):
        with open(self.root / "CLAUDE.md", "a", encoding="utf-8") as fh:
            fh.write("\n@.ees/cards/core.md\n")
        code, out = self.cli("--check")
        self.assertEqual(code, 2, out)
        self.assertIn("pilot boundary — CLAUDE.md reaches an .ees/ path", out)

    def test_a_start_file_linked_into_ees_is_refused(self):
        try:
            (self.root / "sub").mkdir()
            os.symlink(Path("..") / ".ees" / "cards" / "core.md", self.root / "sub" / "CLAUDE.md")
        except (OSError, NotImplementedError):
            self.skipTest("symbolic links are not available here")
        code, out = self.cli("--check")
        self.assertEqual(code, 2, out)
        self.assertIn("pilot boundary — sub/CLAUDE.md is itself .ees/cards/core.md under .ees/", out)

    def test_the_card_floor_applies_without_a_budget_row(self):
        card = self.root / ".ees" / "cards" / "core.md"
        text = card.read_text(encoding="utf-8")
        card.write_text(text + "satır\n" * (71 - len(text.splitlines())), encoding="utf-8")
        code, out = self.cli("--check")
        self.assertEqual(code, 1, out)
        self.assertIn("OVERLINES .ees/cards/core.md has 71 lines; limit 70", out)


if __name__ == "__main__":
    unittest.main()
