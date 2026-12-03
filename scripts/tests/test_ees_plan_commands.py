"""The name scan of the planning command (`.ees/skills/plan/SKILL.md`, "Sınıf ve ad") is measured as it is written:
the command line is read from the rule text itself and run by bash against fictional lists and documents.

Dry run 2026-12-02: with a missing or an empty name list the old command printed "0" (a false clean) under the real
grep and counted every line under a shell function named grep. The rule now says that an empty or missing list gives
no number; this file holds the command to that sentence. Nothing outside a temporary folder is read or written.
"""
from __future__ import annotations

import os
import shutil
import subprocess
import tempfile
import unittest
from pathlib import Path

REPO = Path(__file__).resolve().parents[2]
SKILL = REPO / ".ees" / "skills" / "plan" / "SKILL.md"
SECTION = "## Sınıf ve ad"
LIST_SLOT = "'<özel yer>/people.md'"
FILE_SLOT = "'<dosya>'"
SENTENCE = "ad listesi boş ya da yok: ilk komut sayı vermez"
OLD_COMMAND = "grep -c -i -F -f <(sed -n 's/^[^·]*· *//p' " + LIST_SLOT + ") " + FILE_SLOT
DOCUMENT = "bir satir\nDeneme Kisi burada\nucuncu satir\n"


def name_scan(text: str) -> str:
    """The first line of the first bash block of the section: the name scan."""
    if text.count(SECTION) != 1:
        raise AssertionError(f"'{SECTION}' section {text.count(SECTION)} times, expected 1")
    body = text.split(SECTION, 1)[1].split("\n## ", 1)[0]
    block = body.split("```bash\n", 1)[1].split("```", 1)[0]
    return block.splitlines()[0].strip()


def has_utf8_locale() -> bool:
    try:
        listed = subprocess.run(["locale", "-a"], capture_output=True, text=True, timeout=30).stdout.lower()
    except (OSError, subprocess.SubprocessError):
        return False
    return "en_us.utf-8" in listed or "en_us.utf8" in listed


@unittest.skipUnless(shutil.which("bash"), "bash yok")
class NameScan(unittest.TestCase):
    def setUp(self):
        self._tmp = tempfile.TemporaryDirectory()
        self.addCleanup(self._tmp.cleanup)
        self.base = Path(self._tmp.name)
        self.command = name_scan(SKILL.read_text(encoding="utf-8"))

    def run_scan(self, names, document=DOCUMENT, command=None, shadow=True):
        """names: the list file's content, or None for no file. Returns what the command printed."""
        folder = self.base / "ozel"
        folder.mkdir(exist_ok=True)
        people = folder / "people.md"
        if names is None:
            if people.exists():
                people.unlink()
        else:
            people.write_text(names, encoding="utf-8")
        target = self.base / "belge.md"
        target.write_text(document, encoding="utf-8")
        line = (command or self.command).replace(LIST_SLOT, f"'{people}'").replace(FILE_SLOT, f"'{target}'")
        # A shell function named grep, as some tools define one: the command must not be answered by it.
        script = ("grep() { echo 999; }\n" if shadow else "") + line
        # The plain C locale, said outright: Python may hand its children a UTF-8 one, and the rule must not lean on it.
        env = {k: v for k, v in os.environ.items() if not k.startswith("LC_")}
        env.update(LANG="C", LC_ALL="C")
        done = subprocess.run(["bash", "-c", script], capture_output=True, text=True, timeout=60, env=env)
        return done.stdout.strip()

    def test_the_command_is_the_one_the_rule_text_writes(self):
        self.assertIn(LIST_SLOT, self.command)
        self.assertIn(FILE_SLOT, self.command)
        self.assertIn(SENTENCE, SKILL.read_text(encoding="utf-8"))

    def test_a_listed_name_is_counted(self):
        self.assertEqual(self.run_scan("G-01 · Deneme Kisi\n"), "1")

    def test_a_document_without_a_listed_name_gives_zero(self):
        self.assertEqual(self.run_scan("G-01 · Baska Biri\n"), "0")

    def test_an_empty_list_gives_no_number(self):
        self.assertEqual(self.run_scan(""), "")

    def test_a_missing_list_gives_no_number(self):
        self.assertEqual(self.run_scan(None), "")

    def test_a_list_without_one_usable_line_gives_no_number(self):
        self.assertEqual(self.run_scan("bozuk satir\nG-02 · \n"), "")

    def test_a_line_without_a_name_does_not_match_every_line(self):
        self.assertEqual(self.run_scan("G-02 · \nG-03 ·\nG-01 · Deneme Kisi\n"), "1")

    def test_a_shell_function_named_grep_does_not_answer(self):
        self.assertNotEqual(self.run_scan("G-01 · Deneme Kisi\n"), "999")

    def test_a_name_with_turkish_letters_in_another_case_is_counted(self):
        if not has_utf8_locale():
            self.skipTest("en_US.UTF-8 yereli yok")
        names = "G-03 · Örnek Çalışan\n"
        document = "bir satir\nÖRNEK ÇALIŞAN buyuk harfle\nörnek çalışan kucuk harfle\n"
        self.assertEqual(self.run_scan(names, document), "2")

    def test_the_old_command_fails_these_checks(self):
        # The witness: the command as it was written before gives an answer where the rule says there is none.
        self.assertEqual(self.run_scan("", command=OLD_COMMAND, shadow=False), "0")
        self.assertEqual(self.run_scan(None, command=OLD_COMMAND, shadow=False), "0")
        self.assertEqual(self.run_scan("G-01 · Deneme Kisi\n", command=OLD_COMMAND), "999")


APOSTROPHE_RULE = "her `'` karakteri `'\\''` yazılır"          # .ees/templates/ct-record.md §5
MEASURE = "printf '%s' '<girdi>' | LC_ALL=en_US.UTF-8 wc -m"    # the entry-length command of the planning and team commands
ENTRY_SLOT = "'<girdi>'"


def as_the_rule_says(value: str) -> str:
    """A path or a text put between single quotes the way the rule writes it: every ' becomes '\\''."""
    return "'" + value.replace("'", "'\\''") + "'"


@unittest.skipUnless(shutil.which("bash"), "bash yok")
class ApostropheInAQuotedSlot(unittest.TestCase):
    """Rule round 2026-12-03: the shared record may live under a folder whose own name carries an apostrophe (Google
    Drive names the shared drives' folder `Ortak Drive'lar` on a Turkish system) and a recorded sentence may carry one
    too. The commands of the rule texts put such values between single quotes; the rule says how. The commands are
    read from the rule texts and run by bash in a temporary folder."""

    def setUp(self):
        self._tmp = tempfile.TemporaryDirectory()
        self.addCleanup(self._tmp.cleanup)
        self.folder = Path(self._tmp.name) / "Ortak Drive'lar" / "ozel"
        self.folder.mkdir(parents=True)
        self.people = self.folder / "people.md"
        self.people.write_text("G-01 · Deneme Kisi\n", encoding="utf-8")
        self.target = self.folder / "belge.md"
        self.target.write_text(DOCUMENT, encoding="utf-8")
        self.scan = name_scan(SKILL.read_text(encoding="utf-8"))

    def bash(self, line: str, locale: str = "C"):
        env = {k: v for k, v in os.environ.items() if not k.startswith("LC_")}
        env.update(LANG=locale, LC_ALL=locale)
        return subprocess.run(["bash", "-c", line], capture_output=True, text=True, timeout=60, env=env)

    def test_the_rule_is_written_where_the_commands_are(self):
        record = (REPO / ".ees" / "templates" / "ct-record.md").read_text(encoding="utf-8")
        team = (REPO / ".ees" / "skills" / "lane" / "SKILL.md").read_text(encoding="utf-8")
        plan = SKILL.read_text(encoding="utf-8")
        self.assertIn(APOSTROPHE_RULE, record)
        for name, text in (("planlama komutu", plan), ("takım komutu", team)):
            with self.subTest(text=name):
                self.assertIn(MEASURE, text)
                self.assertIn("`'` yerine `'\\''`", text.split(MEASURE, 1)[1][:120])

    def test_a_path_with_an_apostrophe_written_as_the_rule_says_is_read(self):
        line = self.scan.replace(LIST_SLOT, as_the_rule_says(str(self.people))).replace(
            FILE_SLOT, as_the_rule_says(str(self.target)))
        done = self.bash(line)
        self.assertEqual(done.stdout.strip(), "1", done.stderr)

    def test_the_same_path_written_plainly_gives_no_number(self):
        # The witness: without the rule the quote ends at the apostrophe and the command does not answer at all.
        line = self.scan.replace(LIST_SLOT, f"'{self.people}'").replace(FILE_SLOT, f"'{self.target}'")
        done = self.bash(line)
        self.assertNotEqual(done.returncode, 0)
        self.assertEqual(done.stdout.strip(), "")

    def test_an_entry_with_an_apostrophe_is_measured_whole(self):
        if not has_utf8_locale():
            self.skipTest("en_US.UTF-8 yereli yok")
        entry = "takım: · cevap · MOD-0023'ün kapsamı: ek"
        done = self.bash(MEASURE.replace(ENTRY_SLOT, as_the_rule_says(entry)), locale="en_US.UTF-8")
        self.assertEqual(done.stdout.strip(), str(len(entry)), done.stderr)
        plain = self.bash(MEASURE.replace(ENTRY_SLOT, f"'{entry}'"), locale="en_US.UTF-8")
        self.assertNotEqual(plain.stdout.strip(), str(len(entry)))   # the witness: cut at the apostrophe or refused


if __name__ == "__main__":
    unittest.main()
