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
        sa.check_instruction_budget = lambda manifest: ([], [])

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

    def test_an_ees_import_in_code_or_a_prose_mention_is_allowed(self):
        self.importer("Kart `.ees/cards/core.md` dosyasındadır; .ees/cards/core.md okunur.\n\n"
                      "```text\n@.ees/cards/core.md\n```\n\nSatır içi kod: `@.ees/cards/core.md`.\n")
        self.allowed_in_both_modes()

    def test_an_ees_import_into_a_place_no_session_loads_by_itself_is_allowed(self):
        self.importer("@.ees/cards/core.md\n", ".claude/agents/imp.md")
        self.manifest(lambda d: self.item(d, "imp")["targets"][0].update(frontmatter={"name": "imp", "description": "d"}))
        self.manifest(lambda d: self.item(d, "imp").update(kind="agent"))
        self.allowed_in_both_modes()

    def test_a_prose_mention_of_ees_in_claude_md_is_allowed(self):
        self.append("CLAUDE.md", "\nYeni düzenin kartları .ees/cards/ altındadır; `@.ees/cards/core.md` örnektir.\n")
        code, out = self.real_check_with_budget({"files": [{"path": "CLAUDE.md", "max_bytes": 100000}]})
        self.assertEqual(code, 0, out)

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

if __name__ == "__main__":
    unittest.main()
