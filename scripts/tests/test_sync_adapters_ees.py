"""EES-BAGLAMA-01 (2026-11-16) — the EES cards are wired through sync_adapters without touching what every existing
session loads by itself. Each test names the rule it guards. EES rebuild (2026-11-18): the generator lives in
scripts/ees/, the EES names are English (.ees/cards/, 'card', 'tier', top / standard / light) and the manifest carries
two pilot skills, ees-ct and ees-module-research; the cases that used the old pilot agents now use those two skills or an
in-memory EES agent (probe_agent). Run by scripts/run_phase1_gates.sh:

    python3 -m unittest discover -s scripts/tests -p 'test_*.py'
"""

from __future__ import annotations

import importlib.util
import json
import tempfile
import unittest
from pathlib import Path

REPO = Path(__file__).resolve().parents[2]
SPEC = importlib.util.spec_from_file_location("sync_adapters", REPO / "scripts" / "ees" / "sync_adapters.py")
sa = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(sa)

CARD_LIMITS = {"core": (70, 10000), "ct": (90, 10000)}   # (max_lines, max_bytes): owner 2026-11-16; ct = old tower card
OLD_ITEMS = {"agents-core", "l10n-agent", "security-agent", "module-pack-author", "resx-check", "control-tower",
             "localization-standard"}   # the 13 adapters from before the wiring
EES_SKILLS = {   # id -> (source, compose, the one target)
    "ees-ct": (".ees/skills/ct/SKILL.md", [".ees/cards/core.md", ".ees/cards/ct.md"], ".claude/skills/ees-ct/SKILL.md"),
    "ees-module-research": (".ees/skills/module-research/SKILL.md", [], ".claude/skills/ees-module-research/SKILL.md"),
    "ees-plan": (".ees/skills/plan/SKILL.md", [".ees/cards/core.md"], ".claude/skills/ees-plan/SKILL.md"),
    "ees-inbox": (".ees/skills/inbox/SKILL.md", [".ees/cards/core.md"], ".claude/skills/ees-inbox/SKILL.md"),
    "ees-at": (".ees/skills/lane/SKILL.md", [".ees/cards/core.md", ".ees/cards/lane.md"], ".claude/skills/ees-at/SKILL.md"),
    "ees-live-check": (".ees/skills/live-check/SKILL.md", [], ".claude/skills/ees-live-check/SKILL.md"),
}
EES_AGENTS = {"ees-analyst", "ees-pack-author", "ees-auditor", "ees-worker", "ees-security-auditor", "ees-l10n",
              "ees-integration", "ees-docs"}   # heading 5 (2026-11-25)


def from_ees(item: dict) -> bool:
    return sa.is_ees(item["source"]) or any(sa.is_ees(p) for p in item.get("compose", []))


def probe_agent(data: dict) -> dict:
    """An EES agent with a Claude Code and a Codex target, in memory only (validate_manifest reads no source for a
    manifest frontmatter): the agent-only and Codex-only rules stay tested while the manifest has no EES agent."""
    item = {"id": "ees-probe", "kind": "agent", "source": ".ees/agents/probe.md", "compose": [".ees/cards/core.md"],
            "targets": [{"tool": "claude-code", "format": "markdown", "path": ".claude/agents/ees-probe.md",
                         "frontmatter": {"name": "ees-probe", "description": "d", "tools": "Read"}},
                        {"tool": "codex", "format": "codex-agent-toml", "path": ".codex/agents/ees-probe.toml",
                         "fields": {"name": "ees-probe", "description": "d"}}]}
    data["items"].append(item)
    return item


class PilotBoundary(unittest.TestCase):
    """Codex round 1, finding 1: every case runs the generator's own pre-write validation, not a helper of this file."""

    def setUp(self):
        self.manifest = sa.load_manifest()

    def broken(self, change) -> dict:
        data = json.loads(json.dumps(self.manifest))
        change(data)
        return data

    def item(self, data: dict, name: str) -> dict:
        return next(i for i in data["items"] if i["id"] == name)

    def refused(self, change, needle: str):
        with self.assertRaises(sa.ConfigError) as ctx:
            sa.validate_manifest(self.broken(change))
        self.assertIn(needle, str(ctx.exception))

    def test_the_manifest_lives_in_ees(self):
        self.assertEqual(sa.MANIFEST, ".ees/adapters.json")
        self.assertFalse((REPO / ".antigravity" / "adapters.json").exists(), "two manifests would disagree")

    def test_the_real_manifest_passes_the_validation(self):
        sa.validate_manifest(self.manifest)

    def test_a_rules_target_from_ees_is_refused(self):
        self.refused(lambda d: self.item(d, "ees-ct")["targets"].append(
            {"tool": "claude-code", "format": "markdown", "path": ".claude/rules/ees-core.md"}), "pilot boundary")
        self.refused(lambda d: probe_agent(d)["targets"].append(
            {"tool": "claude-code", "format": "markdown", "path": ".claude/rules/ees-core.md"}), "pilot boundary")

    def test_a_dot_slash_source_is_refused(self):
        # Codex: './.ees/kartlar/cekirdek.md' (now .ees/cards/core.md) passed the old text-prefix test and was written to
        # .claude/rules
        def change(d):
            d["items"].append({"id": "ees-probe", "kind": "rule", "source": "./.ees/cards/core.md",
                               "targets": [{"tool": "claude-code", "format": "markdown", "path": ".claude/rules/ees-probe.md"}]})
        self.refused(change, "not a canonical repository path")

    def test_a_card_hidden_in_compose_still_counts_as_ees(self):
        def change(d):
            d["items"].append({"id": "probe", "kind": "rule", "source": ".antigravity/rules/localization-standard.md",
                               "compose": [".ees/cards/core.md"],
                               "targets": [{"tool": "claude-code", "format": "markdown", "path": ".claude/rules/probe.md"}]})
        self.refused(change, "pilot boundary")

    def test_an_upper_case_ees_path_still_counts_as_ees(self):
        # a case-insensitive file system serves .EES/ as .ees/: the boundary compares without letter case
        for source, compose in ((".EES/cards/core.md", []), (".antigravity/rules/localization-standard.md",
                                                               [".EES/cards/core.md"])):
            with self.subTest(source=source, compose=compose):
                self.refused(lambda d: d["items"].append(
                    {"id": "x", "kind": "rule", "source": source, "compose": compose,
                     "targets": [{"tool": "claude-code", "format": "markdown", "path": ".claude/rules/x.md"}]}),
                    "pilot boundary")

    def test_a_codex_skill_target_is_refused(self):
        self.refused(lambda d: self.item(d, "ees-ct")["targets"].append(
            {"tool": "codex+antigravity", "format": "markdown", "path": ".agents/skills/ees-ct/SKILL.md",
             "frontmatter": {"name": "ees-ct", "description": "d", "disable-model-invocation": True}}), "pilot boundary")

    def test_a_pilot_name_without_the_prefix_is_refused(self):
        # Codex: id and paths kept, the real name fields set to an old name
        self.refused(lambda d: self.item(d, "ees-module-research")["targets"][0]["frontmatter"].update(
            name="module-research"), "prefix")

        def change(d):
            for t in probe_agent(d)["targets"]:
                (t.get("frontmatter") or t.get("fields"))["name"] = "l10n-agent"
        self.refused(change, "prefix")

    def test_a_name_used_twice_for_one_tool_is_refused(self):
        self.refused(lambda d: self.item(d, "ees-module-research")["targets"][0]["frontmatter"].update(name="ees-ct"),
                     "is used by")

    def test_a_pilot_skill_open_to_the_model_is_refused(self):
        # a model-open ees- SKILL.md is a place a session calls by itself: the pilot boundary refuses it (round 7); any
        # other file in a skills folder still needs disable-model-invocation itself
        for name in EES_SKILLS:
            with self.subTest(name=name):
                self.refused(lambda d: self.item(d, name)["targets"][0]["frontmatter"].update(
                    {"disable-model-invocation": False}), "pilot boundary")
                self.refused(lambda d: self.item(d, name)["targets"][0]["frontmatter"].pop("disable-model-invocation"),
                             "pilot boundary")
                self.refused(lambda d: self.item(d, name)["targets"][0].update(
                    path=f".claude/skills/{name}/notes.md",
                    frontmatter={"name": name, "description": "d", "disable-model-invocation": False}),
                    "disable-model-invocation")

    def test_skill_rules_follow_the_target_path_not_the_kind(self):
        # blind check 3, Y1: an .ees 'agent' item sent to a skills folder escaped both skill rules
        self.refused(lambda d: probe_agent(d)["targets"].append(
            {"tool": "codex+antigravity", "format": "markdown", "path": ".agents/skills/ees-x/SKILL.md",
             "frontmatter": {"name": "ees-probe", "description": "d"}}), "pilot boundary")
        self.refused(lambda d: probe_agent(d)["targets"].append(
            {"tool": "claude-code", "format": "markdown", "path": ".claude/skills/ees-x/SKILL.md",
             "frontmatter": {"name": "ees-x", "description": "d"}}), "pilot boundary")
        self.refused(lambda d: probe_agent(d)["targets"].append(
            {"tool": "claude-code", "format": "markdown", "path": ".claude/skills/ees-x/notes.md",
             "frontmatter": {"name": "ees-x", "description": "d"}}), "disable-model-invocation")

    def test_a_pilot_skill_lives_in_its_own_ees_skill_folder(self):
        # blind review after round 5, Ö2: the prefix was read on the file name only
        self.refused(lambda d: d["items"].append(
            {"id": "ees-ref", "kind": "skill", "source": ".ees/cards/core.md",
             "targets": [{"tool": "claude-code", "format": "markdown", "path": ".claude/skills/control-tower/ees-ref.md",
                          "frontmatter": {"name": "ees-ref", "description": "d", "disable-model-invocation": True}}]}),
            "a pilot skill lives in its own 'ees-' skill folder")

    def test_an_ees_core_block_is_refused_whatever_its_target(self):
        # the always-loaded core block never comes from .ees/, also when the target itself is not auto-loaded
        self.refused(lambda d: d["items"].append(
            {"id": "ees-core", "kind": "core-block", "source": ".ees/cards/core.md", "extract": "core",
             "targets": [{"tool": "claude-code", "format": "markdown", "path": ".claude/agents/ees-core.md",
                          "frontmatter": {"name": "ees-core", "description": "d"}}]}),
            "the always-loaded core block may not come from .ees/")

    def test_an_unknown_kind_is_refused(self):
        self.refused(lambda d: self.item(d, "ees-ct").update(kind="helper"), "unknown kind")

    def test_the_prefix_is_read_on_the_entry_name(self):
        # Y4: '/ees-' anywhere in the path was enough
        self.refused(lambda d: self.item(d, "ees-ct")["targets"][0].update(path=".claude/skills/ees-dir/ct/notes.md"),
                     "prefix")
        self.refused(lambda d: self.item(d, "ees-ct")["targets"][0].update(path=".claude/skills/ees-dir/ct/SKILL.md"),
                     "pilot boundary")   # a nested SKILL.md is a start file (round 7)
        self.refused(lambda d: probe_agent(d)["targets"][0].update(path=".claude/agents/ees-dir/probe.md"), "prefix")

    def test_codex_and_codex_antigravity_share_one_name_space(self):
        def change(d):
            # the old control-tower skill is generated for 'codex+antigravity'; a 'codex' agent of the same name clashes
            d["items"].append({"id": "y", "kind": "agent", "source": ".antigravity/agents/integration-agent.md",
                               "targets": [{"tool": "codex", "format": "codex-agent-toml", "path": ".codex/agents/y.toml",
                                            "fields": {"name": "control-tower", "description": "d"}}]})
        self.refused(change, "is used by")

    def test_no_adapter_is_named_like_a_file_tools_load(self):
        def change(d):
            self.item(d, "l10n-agent")["targets"][0]["path"] = ".claude/agents/sub/CLAUDE.md"
        self.refused(change, "load by itself")

    def test_a_refused_manifest_writes_nothing(self):
        import contextlib
        import io
        import sys
        tmp = tempfile.TemporaryDirectory()
        self.addCleanup(tmp.cleanup)
        bad = Path(tmp.name) / "adapters.json"
        data = self.broken(lambda d: self.item(d, "ees-ct")["targets"].append(
            {"tool": "claude-code", "format": "markdown", "path": ".claude/rules/ees-core.md"}))
        bad.write_text(json.dumps(data), encoding="utf-8")
        out = Path(tmp.name) / "out"
        targets = {t["path"] for i in data["items"] for t in i["targets"]}
        real = sa.rel
        sa.rel = lambda p: bad if p == sa.MANIFEST else (out / p if p in targets else real(p))
        argv, sys.argv = sys.argv, ["sync_adapters.py"]
        try:
            with contextlib.redirect_stdout(io.StringIO()) as buf:
                code = sa.main()
        finally:
            sys.argv = argv
            sa.rel = real
            sa.load_manifest()
        self.assertEqual(code, 2, buf.getvalue())
        self.assertIn("pilot boundary", buf.getvalue())
        self.assertFalse(out.exists() and any(out.rglob("*")), "an adapter was written despite a refused manifest")

    def test_old_sources_carry_no_tier(self):
        # a tier in an old source would change an old adapter's model field on the next regeneration
        for item in self.manifest["items"]:
            if not from_ees(item):
                block, _ = sa.split_frontmatter(sa.read_text(item["source"]) if item.get("extract") != "core" else "")
                self.assertIsNone(sa.source_tier(block, item["source"]), item["id"])

    def test_old_adapters_keep_their_old_source(self):
        items = {i["id"]: i for i in self.manifest["items"]}
        self.assertTrue(OLD_ITEMS <= set(items))
        for name in OLD_ITEMS:
            self.assertFalse(from_ees(items[name]), name)

    def test_every_card_has_its_line_and_byte_budget(self):
        files = {f["path"]: f for f in self.manifest["instruction_budget"]["files"]}
        for card, (lines, size) in CARD_LIMITS.items():
            spec = files.get(f".ees/cards/{card}.md")
            self.assertIsNotNone(spec, card)
            self.assertEqual((spec.get("max_lines"), spec.get("max_bytes")), (lines, size), card)
        # every card an item composes has a budget, so no card grows unmeasured
        for item in self.manifest["items"]:
            for part in item.get("compose", []):
                self.assertIn(part, files, f"{item['id']} composes {part} without a budget")

    # --- EES rebuild (2026-11-18): the new wiring itself ---------------------------------------------------------
    def test_the_generator_lives_in_scripts_ees(self):
        self.assertEqual(Path(sa.__file__).resolve(), REPO / "scripts" / "ees" / "sync_adapters.py")
        self.assertEqual(sa.ROOT, REPO)
        self.assertEqual(sa.REGENERATE, "python3 scripts/ees/sync_adapters.py")
        self.assertFalse((REPO / ".antigravity" / "scripts" / "sync_adapters.py").exists(), "two generators would disagree")

    def test_the_two_pilot_skills_are_wired_as_decided(self):
        items = {i["id"]: i for i in self.manifest["items"]}
        self.assertEqual({i for i in items if from_ees(items[i])}, set(EES_SKILLS) | EES_AGENTS)
        for name, (source, compose, path) in EES_SKILLS.items():
            with self.subTest(name=name):
                item = items[name]
                self.assertEqual((item["kind"], item["source"], item.get("compose", [])), ("skill", source, compose))
                # one Claude Code target only: Codex and Gemini read the sources directly
                self.assertEqual([(t["tool"], t["path"]) for t in item["targets"]], [("claude-code", path)])
                fm = item["targets"][0]["frontmatter"]
                self.assertEqual(fm["name"], name)
                self.assertIs(fm["disable-model-invocation"], True)
                self.assertFalse(any(sa.is_model_key(k) for k in fm), "a skill's model comes from no field")
        self.assertIn(".ees/skills", self.manifest["skill_roots"])

    def test_the_tier_map_uses_the_english_tiers(self):
        self.assertEqual(sa.TIERS, ("top", "standard", "light"))
        tier_map = self.manifest["tier_map"]
        self.assertIn(".ees/standards/model-tiers.md", tier_map["about"])
        for tool, tiers in tier_map.items():
            if tool != "about":
                self.assertEqual(set(tiers), set(sa.TIERS), tool)

    def test_the_ees_sources_say_card_and_tier_in_agreement_with_the_manifest(self):
        items = {i["id"]: i for i in self.manifest["items"]}
        for name in EES_SKILLS:
            item = items[name]
            block = sa.split_frontmatter(sa.read_text(item["source"]))[0]
            self.assertIn(sa.source_tier(block, item["source"]), sa.TIERS, name)
            card = sa.ees_key(block, "card", item["source"])
            if card:
                self.assertEqual(item["compose"][-1], f".ees/cards/{card}.md", name)
            sa.render(item, item["targets"][0])   # the generator's own agreement check passes

    def test_the_ct_card_must_be_composed_last(self):
        # the ees-ct source says 'card: ct': a manifest that puts the ct card anywhere but last disagrees with it
        item = json.loads(json.dumps(next(i for i in self.manifest["items"] if i["id"] == "ees-ct")))
        self.assertEqual(sa.ees_key(sa.split_frontmatter(sa.read_text(item["source"]))[0], "card", item["source"]), "ct")
        for compose in ([".ees/cards/ct.md", ".ees/cards/core.md"], [".ees/cards/core.md"], []):
            with self.subTest(compose=compose):
                item["compose"] = compose
                with self.assertRaises(sa.ConfigError) as ctx:
                    sa.render(item, item["targets"][0])
                self.assertIn("says 'card: ct'", str(ctx.exception))


class Features(unittest.TestCase):
    def setUp(self):
        sa.load_manifest()
        self.tmp = tempfile.TemporaryDirectory()
        self.real_rel = sa.rel
        self.tier_map = sa.TIER_MAP

    def tearDown(self):
        sa.rel = self.real_rel
        sa.TIER_MAP = self.tier_map
        self.tmp.cleanup()

    def files(self, **texts: str):
        """Serve the given repo paths from a temporary folder (keys use __ for /)."""
        paths = {}
        for key, text in texts.items():
            p = Path(self.tmp.name) / key
            p.write_text(text, encoding="utf-8")
            paths[key.replace("__", "/")] = p
        sa.rel = lambda path: paths.get(path) or self.real_rel(path)

    def test_too_many_lines_in_a_card_fails(self):
        self.files(**{".ees__cards__x.md": "a\n" * 4})
        budget = {"instruction_budget": {"files": [{"path": ".ees/cards/x.md", "max_lines": 3}]}}
        self.assertEqual(sa.check_instruction_budget(budget)[0], ["OVERLINES .ees/cards/x.md has 4 lines; limit 3"])

    def test_too_many_bytes_in_a_card_fails(self):
        self.files(**{".ees__cards__x.md": "a" * 11})
        budget = {"instruction_budget": {"files": [{"path": ".ees/cards/x.md", "max_bytes": 10}]}}
        self.assertEqual(sa.check_instruction_budget(budget)[0], ["OVERSIZE .ees/cards/x.md is 11 bytes; limit 10"])

    def test_a_lone_carriage_return_ends_a_line(self):
        # blind review after round 5, D2: 'rule\r' * 80 counted as one line
        p = Path(self.tmp.name) / "cr.md"
        p.write_bytes(b"a\rb\rc\rd\r")
        sa.rel = lambda path: p if path == "x.md" else self.real_rel(path)
        budget = {"instruction_budget": {"files": [{"path": "x.md", "max_lines": 3}]}}
        self.assertIn("OVERLINES x.md has 4 lines; limit 3", sa.check_instruction_budget(budget)[0])

    def test_line_count_ignores_windows_line_ends(self):
        p = Path(self.tmp.name) / "crlf.md"
        p.write_bytes(b"a\r\nb\r\nc\r\n")
        sa.rel = lambda path: p if path == "x.md" else self.real_rel(path)
        budget = {"instruction_budget": {"files": [{"path": "x.md", "max_lines": 3, "max_bytes": 6}]}}
        self.assertEqual(sa.check_instruction_budget(budget), ([], []))

    def test_composed_cards_come_first_and_are_named(self):
        self.files(c1="# Kart 1\n", c2="# Kart 2\n", src="---\ntier: standard\n---\n\nGövde\n")
        item = {"id": "x", "kind": "agent", "source": "src", "compose": ["c1", "c2"]}
        out = sa.render(item, {"tool": "other", "format": "markdown", "path": "p"})
        self.assertIn("Kaynak: `c1 + c2 + src`", out)
        self.assertLess(out.index("# Kart 1"), out.index("# Kart 2"))
        self.assertLess(out.index("# Kart 2"), out.index("Gövde"))
        self.assertNotIn("tier", out)

    def test_a_card_change_changes_every_adapter_that_carries_it(self):
        item = {"id": "x", "kind": "agent", "source": "src", "compose": ["c1"]}
        target = {"tool": "other", "format": "markdown", "path": "p"}
        self.files(c1="# Kart\n", src="Gövde\n")
        before = sa.render(item, target)
        self.files(c1="# Kart (değişti)\n", src="Gövde\n")
        after = sa.render(item, target)
        self.assertNotEqual(before.split("sha256:")[1][:12], after.split("sha256:")[1][:12])

    def test_tier_becomes_the_tools_model_fields(self):
        self.files(src="---\ntier: top\n---\nGövde\n")
        sa.TIER_MAP = {"claude-code": {"top": {"model": "opus", "effort": "high"}}}
        item = {"id": "x", "kind": "agent", "source": "src"}
        out = sa.render(item, {"tool": "claude-code", "format": "markdown", "path": ".claude/agents/x.md",
                               "frontmatter": {"name": "x", "description": "d"}})
        self.assertIn("model: opus\neffort: high\n", out)
        codex = sa.render(item, {"tool": "codex", "format": "codex-agent-toml", "path": ".codex/agents/x.toml",
                                 "fields": {"name": "x", "description": "d"}})
        self.assertNotIn("model", codex.split("developer_instructions")[0])   # no verified Codex mapping: no field

    def test_a_commented_tier_or_card_line_fails(self):
        # Codex: 'seviye: cok-ust # typo', 'kart: denetci # selected role' and 'seviye: standart # note' were skipped
        # (the keys are 'tier' and 'card' since the EES rebuild)
        for front in ("tier: very-top # typo", "tier: standard # note", "card: checker # selected role",
                      "Tier: top", "  tier: top", 'tier: "top"', "tier: top\ntier: light"):
            self.files(c1="# Kart\n", src=f"---\n{front}\n---\nGövde\n")
            with self.assertRaises(sa.ConfigError, msg=front):
                sa.render({"id": "x", "kind": "agent", "source": "src", "compose": ["c1"]},
                          {"tool": "other", "format": "markdown", "path": "p"})

    def test_a_quoted_ees_key_fails(self):
        for front in ('"tier": top', "'card': checker", "{tier: top}"):
            self.files(c1="# Kart\n", src=f"---\n{front}\n---\nGövde\n")
            with self.assertRaises(sa.ConfigError, msg=front):
                sa.render({"id": "x", "kind": "agent", "source": "src", "compose": ["c1"]},
                          {"tool": "other", "format": "markdown", "path": "p"})

    def test_a_source_through_a_symbolic_link_fails(self):
        import os
        root = Path(self.tmp.name) / "repo"
        (root / ".ees").mkdir(parents=True)
        (root / ".ees" / "kart.md").write_text("# Kart\n", encoding="utf-8")
        (root / "old").mkdir()
        try:
            os.symlink(root / ".ees" / "kart.md", root / "old" / "sneaky.md")
        except (OSError, NotImplementedError):
            self.skipTest("symbolic links are not available here")
        real_root, sa.ROOT = sa.ROOT, root
        sa.rel = lambda p: root.joinpath(*p.split("/"))
        try:
            with self.assertRaises(sa.ConfigError):
                sa.read_text("old/sneaky.md")
            self.assertEqual(sa.read_text(".ees/kart.md"), "# Kart\n")
        finally:
            sa.ROOT = real_root

    def test_an_unmapped_tool_target_may_not_write_its_own_model(self):
        # Codex: Codex has no mapping, so model = "test-model" in fields went into the TOML unchecked
        self.files(src="---\ntier: standard\n---\nGövde\n")
        sa.TIER_MAP = {"claude-code": {"standard": {"model": "sonnet"}}}
        with self.assertRaises(sa.ConfigError):
            sa.render({"id": "x", "kind": "agent", "source": "src"},
                      {"tool": "codex", "format": "codex-agent-toml", "path": "p",
                       "fields": {"name": "x", "description": "d", "model": "test-model"}})

    def test_a_target_that_writes_its_own_model_beside_a_tier_fails(self):
        self.files(src="---\ntier: top\n---\nGövde\n")
        sa.TIER_MAP = {"claude-code": {"top": {"model": "opus"}}}
        with self.assertRaises(sa.ConfigError):
            sa.render({"id": "x", "kind": "agent", "source": "src"},
                      {"tool": "claude-code", "format": "markdown", "path": "p",
                       "frontmatter": {"name": "x", "description": "d", "model": "haiku"}})

    def test_a_card_field_that_disagrees_with_the_manifest_fails(self):
        self.files(**{"c1": "# Kart\n", "src": "---\ncard: checker\n---\nGövde\n"})
        with self.assertRaises(sa.ConfigError):
            sa.render({"id": "x", "kind": "agent", "source": "src", "compose": ["c1"]},
                      {"tool": "other", "format": "markdown", "path": "p"})

    def test_an_unknown_tier_fails(self):
        for tier in ("very-top", "ust", "standart", "hafif"):   # the old Turkish tiers are unknown now
            with self.subTest(tier=tier):
                self.files(src=f"---\ntier: {tier}\n---\nGövde\n")
                with self.assertRaises(sa.ConfigError):
                    sa.render({"id": "x", "kind": "agent", "source": "src"},
                              {"tool": "other", "format": "markdown", "path": "p"})

    def test_an_unknown_tier_in_the_tier_map_fails(self):
        # every tool of the tier map is read, not only claude-code (an unverified Codex or Gemini entry included)
        saved = sa.read_text
        for tool in ("claude-code", "codex", "gemini"):
            with self.subTest(tool=tool):
                tier_map = {"claude-code": {"top": {"model": "opus"}}, tool: {"ust": {}}}
                sa.read_text = lambda path: json.dumps({**json.loads(saved(path)), "tier_map": tier_map}) \
                    if path == sa.MANIFEST else saved(path)
                try:
                    with self.assertRaises(sa.ConfigError) as ctx:
                        sa.load_manifest()
                    self.assertIn(f"tier_map.{tool} has unknown tier ust", str(ctx.exception))
                finally:
                    sa.read_text = saved

    def test_a_skill_tier_switches_no_model(self):
        self.files(src="---\ntier: top\n---\nGövde\n")
        sa.TIER_MAP = {"claude-code": {"top": {"model": "opus"}}}
        out = sa.render({"id": "x", "kind": "skill", "source": "src"},
                        {"tool": "claude-code", "format": "markdown", "path": "p",
                         "frontmatter": {"name": "x", "description": "d", "disable-model-invocation": True}})
        self.assertNotIn("model", out.split("---")[1].replace("disable-model-invocation", ""))
        self.assertIn("disable-model-invocation: true\n", out)


if __name__ == "__main__":
    unittest.main()
