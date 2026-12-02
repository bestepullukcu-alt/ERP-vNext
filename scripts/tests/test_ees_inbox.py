"""Tests of the EES inbox tool (scripts/ees/inbox.py; rules in .ees/standards/inbox.md).

Every test builds its own fictional exchange root in a temporary folder; nothing a real unit delivered is used.
Secret-shaped values are assembled at run time so that this file itself carries none.
"""
import hashlib
import importlib.util
import io
import os
import re
import shutil
import subprocess
import sys
import tempfile
import unicodedata
import unittest
import unittest.mock
from pathlib import Path

TOOL = Path(__file__).resolve().parents[1] / "ees" / "inbox.py"
spec = importlib.util.spec_from_file_location("ees_inbox", TOOL)
inbox = importlib.util.module_from_spec(spec)
spec.loader.exec_module(inbox)

INTERNAL = "Sınıf: Internal · Sürüm: 1\n# Kurgusal süreç\nAdım S-01 başvuruyu alır.\n"
DS_STORE = b"\x00\x00\x00\x01Bud1" + b"\x00" * 24          # begins the way a real .DS_Store begins
APPLE_DOUBLE = b"\x00\x05\x16\x07" + b"\x00" * 24           # begins the way a real ._<name> file begins
PUBLIC = "Classification: Public\n# Fictional plan\n"


def sha(data):
    return hashlib.sha256(data if isinstance(data, bytes) else data.encode("utf-8")).hexdigest()


class Root:
    """A fictional computer: paths file, record folder, private place, exchange root with in/ and own/."""

    def __init__(self, base):
        self.base = Path(base)
        self.records = self.base / "records"
        self.exchange = self.base / "exchange"
        self.inbox = self.exchange / "in"
        (self.records / "lanes").mkdir(parents=True)
        (self.base / "private").mkdir()
        self.inbox.mkdir(parents=True)
        (self.exchange / "own").mkdir()
        self.paths = self.base / "paths"
        self.paths.write_text(f"{self.records}\n{self.base / 'private'}\n{self.exchange}\n", encoding="utf-8")

    def put(self, relative, content):
        target = self.inbox / relative
        target.parent.mkdir(parents=True, exist_ok=True)
        target.write_bytes(content if isinstance(content, bytes) else content.encode("utf-8"))
        return target

    def manifest(self, folder, names, manifest_name="MANIFEST_SHA256.txt", separator="  ", wrong=()):
        lines = []
        for name in names:
            digest = sha((self.inbox / folder / name).read_bytes())
            if name in wrong:
                digest = "0" * 64
            lines.append(f"{digest}{separator}{name}")
        self.put(f"{folder}/{manifest_name}", "\n".join(lines) + "\n")

    def run(self, *argv):
        out = io.StringIO()
        code = inbox.main(["--paths", str(self.paths), *argv], out)
        return code, out.getvalue()

    def snapshot(self):
        seen = {}
        for folder, dirs, files in os.walk(self.base, followlinks=False):
            for name in dirs + files:
                full = os.path.join(folder, name)
                rel = os.path.relpath(full, self.base)
                info = os.lstat(full)
                if os.path.islink(full):
                    seen[rel] = ("link", os.readlink(full), info.st_mtime_ns)
                elif os.path.isdir(full):
                    seen[rel] = ("dir", None, info.st_mtime_ns)
                else:
                    seen[rel] = ("file", Path(full).read_bytes(), info.st_mtime_ns)
        return seen


class InboxCase(unittest.TestCase):
    def setUp(self):
        self._tmp = tempfile.TemporaryDirectory()
        self.addCleanup(self._tmp.cleanup)
        self.root = Root(self._tmp.name)

    def good_package(self, name="teslim-1", manifest_name="MANIFEST_SHA256.txt", separator="  "):
        self.root.put(f"{name}/surec_v0.1.md", INTERNAL)
        self.root.put(f"{name}/plan_v0.1.md", PUBLIC)
        self.root.manifest(name, ["surec_v0.1.md", "plan_v0.1.md"], manifest_name, separator)

    def link(self, target, where):
        try:
            os.symlink(target, where)
        except (OSError, NotImplementedError):
            self.skipTest("bu sistem sembolik bağlantı kuramıyor")

    def fingerprint(self, package):
        code, text = self.root.run("list")
        row = next(line for line in text.splitlines() if f"· {package} ·" in line)
        return row.split(" · ")[3]


class ListTests(InboxCase):
    def test_a_new_package_is_listed_with_its_file_count_and_fingerprint(self):
        self.good_package()
        code, text = self.root.run("list")
        self.assertEqual(code, 0)
        self.assertRegex(text, r"(?m)^YENİ · teslim-1 · 3 dosya · [0-9a-f]{12}$")
        self.assertIn("gelen kutusu: 1 yeni, 0 görüldü, 0 paket değil", text)

    def test_a_package_is_seen_only_through_a_plan_gelen_entry(self):
        self.good_package()
        mark = self.fingerprint("teslim-1")
        record = self.root.records / "lanes" / "plan.md"
        record.write_text(f"plan: · durum · 2026-12-01 10:00 · teslim-1 · {mark}\n"
                          f"takım: · gelen · 2026-12-01 10:01 · teslim-1 · {mark}\n", encoding="utf-8")
        self.assertIn("YENİ · teslim-1", self.root.run("list")[1])
        record.write_text(f"plan: · gelen · 2026-12-01 10:05 · teslim-1 · {mark} · 2 belge: 2 geçti\n", encoding="utf-8")
        code, text = self.root.run("list")
        self.assertEqual(code, 0)
        self.assertIn(f"GÖRÜLDÜ · teslim-1 · 3 dosya · {mark}", text)
        self.assertIn("gelen kutusu: 0 yeni, 1 görüldü", text)

    def test_the_same_files_under_another_name_are_a_new_package(self):
        self.good_package("teslim-1")
        self.good_package("teslim-1-kopya")
        mark = self.fingerprint("teslim-1")
        self.assertNotEqual(mark, self.fingerprint("teslim-1-kopya"))
        record = self.root.records / "lanes" / "plan.md"
        record.write_text(f"plan: · gelen · 2026-12-01 10:05 · teslim-1 · {mark} · 2 belge: 2 geçti\n", encoding="utf-8")
        text = self.root.run("list")[1]
        self.assertIn("GÖRÜLDÜ · teslim-1 · ", text)
        self.assertIn("YENİ · teslim-1-kopya · ", text)
        # an entry that names another package does not mark this one, even with its value
        record.write_text(f"plan: · gelen · 2026-12-01 10:05 · baska-ad · {mark} · 2 belge: 2 geçti\n", encoding="utf-8")
        self.assertIn("YENİ · teslim-1 · ", self.root.run("list")[1])

    def test_a_file_name_cannot_make_two_packages_look_the_same(self):
        first, second = b"Sinif: Internal\nA\n", b"Sinif: Internal\nB\n"
        other = Root(Path(self._tmp.name) / "ikinci")
        self.root.put("pk/x.md", first)
        self.root.put("pk/y.md", second)
        try:
            other.put(f"pk/x.md\n{sha(second)}  y.md", first)
        except OSError:
            self.skipTest("bu dosya sistemi satır sonlu ad kabul etmiyor")
        marks = []
        for root in (self.root, other):
            package = inbox.Package(str(root.inbox), "pk")
            package.measure()
            marks.append(package.fingerprint())
        self.assertNotEqual(marks[0], marks[1])

    def test_the_fingerprint_does_not_depend_on_how_a_reported_name_is_composed(self):
        (self.root.inbox / "pk").mkdir()
        marks = []
        for name in ("s\u00fcre\u00e7.md", "su\u0308rec\u0327.md"):       # the same name, composed and decomposed
            package = inbox.Package(str(self.root.inbox), "pk")
            package.kind, package.others = "paket", [(name, inbox.UNUSABLE)]
            marks.append(package.fingerprint())
        self.assertIsNotNone(marks[0])
        self.assertEqual(marks[0], marks[1])

    def test_a_package_name_too_long_for_a_record_entry_is_not_a_package(self):
        name = "p" * (inbox.MAX_NAME_CHARS + 1)
        self.root.put(f"{name}/belge.md", INTERNAL)
        code, text = self.root.run("list")
        self.assertEqual(code, 1)
        self.assertIn(f"UZUN AD · {'p' * 40}… · paket adı {inbox.MAX_NAME_CHARS} karakteri aşıyor", text)
        code, text = self.root.run("check", name)
        self.assertEqual(code, 1)
        self.assertTrue(text.startswith("RET · paket adı"), text)

    def test_a_package_is_new_again_when_a_dot_file_or_a_link_is_added(self):
        self.good_package()
        mark = self.fingerprint("teslim-1")
        record = self.root.records / "lanes" / "plan.md"
        record.write_text(f"plan: · gelen · 2026-12-01 10:05 · teslim-1 · {mark} · 2 belge: 2 geçti\n", encoding="utf-8")
        self.assertIn("GÖRÜLDÜ · teslim-1 · ", self.root.run("list")[1])
        self.root.put("teslim-1/.sonradan.md", INTERNAL)
        self.assertIn("YENİ · teslim-1 · ", self.root.run("list")[1])
        os.remove(self.root.inbox / "teslim-1" / ".sonradan.md")
        self.assertIn("GÖRÜLDÜ · teslim-1 · ", self.root.run("list")[1])
        outside = self.root.base / "disarida.md"
        outside.write_text(INTERNAL, encoding="utf-8")
        self.link(outside, self.root.inbox / "teslim-1" / "baglanti.md")
        self.assertIn("YENİ · teslim-1 · ", self.root.run("list")[1])

    def test_a_file_that_cannot_be_read_stops_the_package(self):
        if hasattr(os, "geteuid") and os.geteuid() == 0:
            self.skipTest("yönetici her dosyayı okur")
        self.good_package()
        locked = self.root.inbox / "teslim-1" / "plan_v0.1.md"
        os.chmod(locked, 0)
        self.addCleanup(os.chmod, locked, 0o644)
        code, text = self.root.run("list")
        self.assertEqual(code, 1)
        self.assertIn("SINIR · teslim-1 · okunamayan dosya var", text)
        # one row says so, in `check` and in `scan`
        code, text = self.root.run("check", "teslim-1")
        self.assertEqual(code, 1)
        self.assertEqual([row.split(" · ")[3:] for row in text.splitlines() if row.startswith("dosya · plan_v0.1.md · ")],
                         [["sha256 —", "liste: okunamadı", "sınıf: okunmadı"]])
        code, text = self.root.run("scan", "teslim-1")
        self.assertEqual(code, 1)
        self.assertEqual([row for row in text.splitlines() if "plan_v0.1.md" in row],
                         ["dosya · plan_v0.1.md · taranmadı (denetimi geçmedi)"])

    def test_an_empty_folder_is_not_a_package(self):
        (self.root.inbox / "bos").mkdir()
        self.root.put("yalniz-nokta/.DS_Store", DS_STORE)
        code, text = self.root.run("list")
        self.assertEqual(code, 1)
        self.assertIn("BOŞ · bos · içinde dosya yok", text)
        self.assertIn("BOŞ · yalniz-nokta · içinde dosya yok", text)
        self.assertIn("gelen kutusu: 0 yeni, 0 görüldü, 2 paket değil", text)

    def test_a_package_with_nothing_readable_says_why(self):
        self.root.put("yalniz-kotu-ad/S\u00fcre\u00e7 \u00b7 v1.md", INTERNAL)
        code, text = self.root.run("list")
        self.assertEqual(code, 1)
        self.assertIn("BOŞ · yalniz-kotu-ad · okunabilir dosya yok: 1 bağlantı, özel dosya ya da kullanılamayan ad", text)

    def test_a_changed_package_is_new_again(self):
        self.good_package()
        mark = self.fingerprint("teslim-1")
        (self.root.records / "lanes" / "plan.md").write_text(
            f"plan: · gelen · 2026-12-01 10:05 · teslim-1 · {mark} · 2 belge\n", encoding="utf-8")
        self.root.put("teslim-1/plan_v0.1.md", PUBLIC + "eklenen satır\n")
        self.assertIn("YENİ · teslim-1", self.root.run("list")[1])

    def test_dot_files_are_ignored_and_the_fingerprint_stays(self):
        self.good_package()
        before = self.fingerprint("teslim-1")
        self.root.put("teslim-1/.DS_Store", DS_STORE)
        self.root.put(".DS_Store", DS_STORE)
        self.root.put("teslim-1/._surec_v0.1.md", APPLE_DOUBLE)
        self.root.put("teslim-1/.localized", b"")
        code, text = self.root.run("list")
        self.assertEqual(code, 0)
        self.assertEqual(self.fingerprint("teslim-1"), before)
        self.assertIn("3 dosya", text)
        self.assertNotIn("DS_Store", text)

    def test_a_single_regular_file_is_a_package(self):
        self.root.put("tek-belge_v1.md", INTERNAL)
        code, text = self.root.run("list")
        self.assertEqual(code, 0)
        self.assertRegex(text, r"(?m)^YENİ · tek-belge_v1\.md · 1 dosya · [0-9a-f]{12}$")
        code, text = self.root.run("check", "tek-belge_v1.md")
        self.assertEqual(code, 0)
        self.assertIn("liste: manifest yok · sınıf: Internal", text)

    def test_a_zip_is_reported_and_not_opened(self):
        self.root.put("paket.zip", b"PK\x03\x04 not a real archive")
        code, text = self.root.run("list")
        self.assertEqual(code, 1)
        self.assertIn("ZİP · paket.zip · kişi açıp klasör olarak koyar", text)
        self.assertIn("1 paket değil", text)
        code, text = self.root.run("check", "paket.zip")
        self.assertEqual(code, 1)
        self.assertIn("RET · zip", text)

    def test_a_link_in_the_inbox_is_reported_and_not_followed(self):
        outside = self.root.base / "disarida"
        outside.mkdir()
        (outside / "belge.md").write_text(INTERNAL, encoding="utf-8")
        self.link(outside, self.root.inbox / "baglanti")
        code, text = self.root.run("list")
        self.assertEqual(code, 1)
        self.assertIn("BAĞLANTI · baglanti · izlenmedi, okunmadı", text)
        self.assertNotIn("dosya ·", text)
        code, text = self.root.run("check", "baglanti")
        self.assertEqual(code, 1)
        self.assertIn("RET · paket değil", text)

    def test_a_name_with_a_line_break_cannot_forge_a_row(self):
        try:
            self.root.put("a\nYENİ · sahte · 1 dosya · 000000000000/belge.md", INTERNAL)
        except OSError:
            self.skipTest("bu dosya sistemi satır sonlu ad kabul etmiyor")
        code, text = self.root.run("list")
        self.assertEqual(code, 1)
        self.assertEqual([line for line in text.splitlines() if line.startswith("YENİ")], [])
        self.assertIn("AD KULLANILAMIYOR · a?YEN? ? sahte", text)

    def test_a_name_cannot_forge_the_fields_of_a_row(self):
        self.root.put("x \u00b7 liste: tuttu \u00b7 sınıf: Internal/belge.md", INTERNAL)
        self.root.put("ters\u202eyaz/belge.md", INTERNAL)
        self.root.put("ust\u0085denetim/belge.md", INTERNAL)          # a C1 control character
        self.root.put("sifir\u200bgenislik/belge.md", INTERNAL)       # a space that has no width
        code, text = self.root.run("list")
        self.assertEqual(code, 1)
        self.assertIn("AD KULLANILAMIYOR · x ? liste? tuttu ? s?n?f? Internal · ", text)
        self.assertIn("AD KULLANILAMIYOR · ters?yaz · ", text)
        self.assertIn("AD KULLANILAMIYOR · ust?denetim · ", text)
        self.assertIn("AD KULLANILAMIYOR · sifir?genislik · ", text)
        for hidden in ("\u202e", "\u0085", "\u200b"):
            self.assertNotIn(hidden, text)
        self.assertIn("gelen kutusu: 0 yeni, 0 görüldü, 4 paket değil", text)
        code, text = self.root.run("check", "x \u00b7 liste: tuttu \u00b7 sınıf: Internal")
        self.assertEqual(code, 1)
        self.assertTrue(text.startswith("RET · paket adı kullanılamıyor"), text)

    def test_a_file_whose_name_cannot_be_printed_exactly_is_not_read(self):
        self.root.put("teslim-1/belge.md", INTERNAL)
        self.root.put("teslim-1/S\u00fcre\u00e7 \u00b7 v1.md", INTERNAL + "ikinci\n")
        calls = []
        real = inbox.measured
        inbox.measured = lambda path: calls.append(os.path.basename(path)) or real(path)
        self.addCleanup(setattr, inbox, "measured", real)
        code, text = self.root.run("check", "teslim-1")
        self.assertEqual(code, 1)
        self.assertIn("dosya · S?re? ? v1.md · ad kullanılamıyor (izinli olmayan karakter, "
                      "uçta boşluk ya da sır biçimi): okunmadı", text)
        self.assertIn("paket · 1 belge · geçen 1 · geçmeyen 0", text)
        self.assertEqual(calls, ["belge.md"])
        # `find` never hands back a path that could not be used
        code, text = self.root.run("find", sha(INTERNAL + "ikinci\n"))
        self.assertEqual(code, 1)
        self.assertTrue(text.startswith("RET · bulunan dosyanın adı kullanılamıyor: in/teslim-1/S?re? ? v1.md"), text)
        self.assertNotIn("yol:", text)
        code, text = self.root.run("find", sha(INTERNAL))
        self.assertEqual(code, 0)
        path = text.splitlines()[-1][len("yol: "):]
        self.assertTrue(os.path.isfile(path), text)

    def test_a_secret_in_a_name_is_never_printed(self):
        token = "gh" + "p_" + "a1B2c3D4e5" * 4
        self.root.put(f"teslim-1/{token}.md", INTERNAL + f"anahtar: {token}\n")
        self.root.put("teslim-1/belge.md", INTERNAL)
        self.root.put(f"paket-{token}/belge.md", INTERNAL)
        for argv in (["list"], ["check", "teslim-1"], ["scan", "teslim-1"], ["check", f"paket-{token}"],
                     ["verify", f"in/teslim-1/{token}.md", sha(INTERNAL)], ["find", sha(INTERNAL + f"anahtar: {token}\n")]):
            code, text = self.root.run(*argv)
            self.assertEqual(code, 1, argv)
            self.assertNotIn(token, text, argv)
        self.assertIn("(ad gizlendi: sır biçimi taşıyor)", self.root.run("scan", "teslim-1")[1])

    def test_a_secret_shaped_name_that_only_a_list_carries_is_never_printed(self):
        token = "gh" + "p_" + "a1B2c3D4e5" * 4
        self.root.put("teslim-1/belge.md", INTERNAL)
        self.root.put("teslim-1/MANIFEST_SHA256.txt", f"{sha(INTERNAL)}  belge.md\n{'1' * 64}  {token}.md\n")
        for command in ("check", "scan"):
            code, text = self.root.run(command, "teslim-1")
            self.assertEqual(code, 1, command)
            self.assertNotIn(token, text, command)
            self.assertIn("dosya · (ad gizlendi: sır biçimi taşıyor) · ", text, command)

    def test_no_command_runs_without_the_secret_detectors(self):
        token = "gh" + "p_" + "a1B2c3D4e5" * 4
        self.good_package()
        self.root.put(f"paket-{token}/belge.md", INTERNAL)
        real = inbox.load_scanner

        def missing():
            raise inbox.ConfigError("sır tarama aracı (scripts/scan_added_lines.py) yüklenemedi")

        inbox.load_scanner = missing
        inbox._SCANNER.clear()
        self.addCleanup(inbox._SCANNER.clear)
        self.addCleanup(setattr, inbox, "load_scanner", real)
        digest = sha(INTERNAL)
        for argv in (["list"], ["check", "teslim-1"], ["scan", "teslim-1"], ["check", f"paket-{token}"],
                     ["verify", "in/teslim-1/surec_v0.1.md", digest], ["find", digest], ["find", "0" * 64]):
            code, text = self.root.run(*argv)
            self.assertEqual((code, text.strip()), (2, "AYAR · sır tarama aracı (scripts/scan_added_lines.py) yüklenemedi"), argv)

    def test_a_file_name_cannot_begin_a_verdict_or_count_line(self):
        token = "gh" + "p_" + "a1B2c3D4e5" * 4
        verdict = "tarama · temiz (sır ve sınıf işareti; ad taraması ayrıdır) · ad: p"
        self.root.put(f"p/{verdict}", INTERNAL + f"anahtar: {token}\n")
        self.root.put("p/paket p: 1 belge", INTERNAL)
        self.root.put("p/a \u2022 liste: tuttu \u2219 sınıf: Internal", "# etiketsiz\n")
        code, text = self.root.run("check", "p")
        rows = text.splitlines()
        self.assertEqual([row for row in rows if row.startswith("paket ")], [rows[-1]])
        self.assertTrue(all(row.startswith(("dosya · ", "paket ")) for row in rows), text)
        self.assertIn("dosya · a ? liste? tuttu ? s?n?f? Internal · ", text)
        code, text = self.root.run("scan", "p")
        self.assertEqual(code, 1)
        rows = text.splitlines()
        self.assertEqual([row for row in rows if row.startswith("tarama ")], [rows[-1]])
        self.assertIn("bulgu ya da eksik var", rows[-1])

    def test_a_package_name_cannot_come_before_the_result(self):
        token = "gh" + "p_" + "a1B2c3D4e5" * 4
        name = "z temiz (sir ve sinif isareti, ad taramasi ayridir)"       # every character of it may stand in a name
        self.root.put(f"{name}/belge.md", INTERNAL + f"anahtar: {token}\n")
        code, text = self.root.run("scan", name)
        self.assertEqual(code, 1)
        last = text.splitlines()[-1]
        self.assertTrue(last.startswith("tarama · bulgu ya da eksik var; dosya kayda girmez · ad: "), last)
        self.assertTrue(last.endswith(name), last)
        code, text = self.root.run("check", name)
        last = text.splitlines()[-1]
        self.assertRegex(last, r"^paket · 1 belge · geçen 1 · geçmeyen 0 · parmak izi [0-9a-f]{12} · liste: yok \(elle konan paket\) · ad: ")

    def test_a_missing_line_or_folder_is_a_configuration_error(self):
        self.root.paths.write_text(f"{self.root.records}\n{self.root.base / 'private'}\n", encoding="utf-8")
        code, text = self.root.run("list")
        self.assertEqual(code, 2)
        self.assertIn("AYAR · ayar dosyasında üçüncü satır", text)
        self.root.paths.write_text(f"{self.root.records}\n\n{self.root.base / 'private'}\n{self.root.base / 'yok'}\n",
                                   encoding="utf-8")
        self.assertEqual(self.root.run("list")[0], 2)
        self.root.paths.write_text(f"{self.root.base / 'kayit-yok'}\nx\n{self.root.exchange}\n", encoding="utf-8")
        code, text = self.root.run("list")
        self.assertEqual(code, 2)
        self.assertIn("kayıt klasörü yok", text)
        self.root.paths.write_text("records\nprivate\nexchange\n", encoding="utf-8")
        self.assertEqual(self.root.run("list")[0], 2)
        self.assertEqual(inbox.main(["--paths", str(self.root.base / "no-such-file"), "list"], io.StringIO()), 2)

    def test_an_inbox_that_is_a_link_is_a_configuration_error(self):
        real = self.root.base / "baska-yer"
        real.mkdir()
        os.rmdir(self.root.inbox)
        self.link(real, self.root.inbox)
        self.assertEqual(self.root.run("list")[0], 2)

    def test_a_package_over_the_file_cap_is_refused(self):
        self.good_package()
        old = inbox.MAX_FILES
        inbox.MAX_FILES = 2
        self.addCleanup(setattr, inbox, "MAX_FILES", old)
        code, text = self.root.run("list")
        self.assertEqual(code, 1)
        self.assertIn("SINIR · teslim-1 · 2 dosyadan çok", text)
        code, text = self.root.run("check", "teslim-1")
        self.assertEqual(code, 1)
        self.assertIn("sınır · 2 dosyadan çok; paket okunmadı", text)

    def test_a_file_over_the_byte_cap_is_not_read(self):
        self.good_package()
        old = inbox.MAX_BYTES
        inbox.MAX_BYTES = 30
        self.addCleanup(setattr, inbox, "MAX_BYTES", old)
        code, text = self.root.run("check", "teslim-1")
        self.assertEqual(code, 1)
        self.assertIn("sha256 — · liste: okunamadı · sınıf: okunmadı", text)
        self.assertIn("sınır ·", text)


class CheckTests(InboxCase):
    def test_a_matching_manifest_passes_under_both_names_and_both_separators(self):
        for number, (manifest_name, separator) in enumerate(
                [("MANIFEST_SHA256.txt", "  "), ("MANIFEST.sha256", "  "), ("MANIFEST.sha256", " *")]):
            name = f"teslim-{number}"
            self.good_package(name, manifest_name, separator)
            code, text = self.root.run("check", name)
            self.assertEqual(code, 0, text)
            self.assertIn("surec_v0.1.md", text)
            self.assertEqual(text.count("liste: tuttu"), 2)
            self.assertIn("liste: liste dosyası · sınıf: —", text)
            self.assertIn("paket · 2 belge · geçen 2 · geçmeyen 0", text)
            self.assertIn("liste: var", text.splitlines()[-1])

    def test_upper_case_hex_in_a_manifest_matches(self):
        self.root.put("teslim-1/belge.md", INTERNAL)
        self.root.put("teslim-1/MANIFEST_SHA256.txt", f"{sha(INTERNAL).upper()}  belge.md\n")
        self.assertEqual(self.root.run("check", "teslim-1")[0], 0)

    def test_a_mismatching_file_is_never_opened_for_its_class_line(self):
        self.root.put("teslim-1/surec.md", INTERNAL)
        self.root.put("teslim-1/plan.md", PUBLIC)
        self.root.manifest("teslim-1", ["surec.md", "plan.md"], wrong=("surec.md",))
        looked = []
        real = inbox.first_line
        inbox.first_line = lambda head: looked.append(head) or real(head)
        self.addCleanup(setattr, inbox, "first_line", real)
        code, text = self.root.run("check", "teslim-1")
        self.assertEqual(code, 1)
        self.assertRegex(text, r"(?m)^dosya · surec\.md · \d+ bayt · sha256 [0-9a-f]{64} · liste: uymuyor · sınıf: okunmadı$")
        # the first bytes of the mismatching file were hashed, and nothing looked at them for a class
        self.assertEqual(looked, [PUBLIC.encode("utf-8")])
        self.assertIn("geçen 1 · geçmeyen 1", text)

    def test_a_file_changed_by_one_byte_mismatches(self):
        self.good_package()
        target = self.root.inbox / "teslim-1" / "plan_v0.1.md"
        data = bytearray(target.read_bytes())
        data[-2] ^= 1
        target.write_bytes(bytes(data))
        code, text = self.root.run("check", "teslim-1")
        self.assertEqual(code, 1)
        self.assertIn("plan_v0.1.md", text)
        self.assertIn("liste: uymuyor · sınıf: okunmadı", text)

    def test_a_file_no_manifest_lists_is_reported_and_not_read(self):
        self.good_package()
        self.root.put("teslim-1/sonradan-eklenen.md", INTERNAL + "sonradan\n")
        looked = []
        real = inbox.first_line
        inbox.first_line = lambda head: looked.append(head) or real(head)
        self.addCleanup(setattr, inbox, "first_line", real)
        code, text = self.root.run("check", "teslim-1")
        self.assertEqual(code, 1)
        self.assertRegex(text, r"(?m)^dosya · sonradan-eklenen\.md · .* · liste: listede yok · sınıf: okunmadı$")
        self.assertEqual(sorted(looked), sorted([INTERNAL.encode("utf-8"), PUBLIC.encode("utf-8")]))

    def test_a_listed_file_that_is_not_there_is_reported(self):
        self.good_package()
        os.remove(self.root.inbox / "teslim-1" / "plan_v0.1.md")
        code, text = self.root.run("check", "teslim-1")
        self.assertEqual(code, 1)
        self.assertIn("plan_v0.1.md · — · sha256 — · liste: eksik · sınıf: okunmadı", text)

    def test_a_package_without_a_manifest_prints_the_values_for_the_person(self):
        self.root.put("elle/surec.md", INTERNAL)
        code, text = self.root.run("check", "elle")
        self.assertEqual(code, 0)
        self.assertIn(f"surec.md · {len(INTERNAL.encode())} bayt · sha256 {sha(INTERNAL)} · liste: manifest yok · "
                      "sınıf: Internal", text)
        self.assertIn("liste: yok (elle konan paket)", text)

    def test_a_nested_manifest_counts_from_its_own_folder(self):
        self.root.put("teslim-1/cevap.md", INTERNAL)
        self.root.put("teslim-1/ornek/surec.md", INTERNAL + "örnek\n")
        self.root.put("teslim-1/ornek/plan.md", PUBLIC)
        self.root.manifest("teslim-1/ornek", ["surec.md", "plan.md"])
        self.root.manifest("teslim-1", ["cevap.md", "ornek/surec.md", "ornek/plan.md", "ornek/MANIFEST_SHA256.txt"])
        code, text = self.root.run("check", "teslim-1")
        self.assertEqual(code, 0, text)
        self.assertIn("ornek/MANIFEST_SHA256.txt", text)
        self.assertEqual(text.count("liste: tuttu"), 4)
        self.assertIn("paket · 3 belge · geçen 3 · geçmeyen 0", text)
        # the inner list alone disagrees: the file fails although the outer list still matches
        inner = self.root.inbox / "teslim-1" / "ornek" / "MANIFEST_SHA256.txt"
        inner.write_text(inner.read_text(encoding="utf-8").replace(sha(PUBLIC), "f" * 64), encoding="utf-8")
        code, text = self.root.run("check", "teslim-1")
        self.assertEqual(code, 1)
        # the changed inner list no longer matches what the root list says about it: it is not read and vouches for
        # nothing; the file still matches the root list, the package fails because of the inner list
        self.assertRegex(text, r"(?m)^dosya · ornek/MANIFEST_SHA256\.txt · .* · liste: uymuyor · sınıf: —$")
        self.assertRegex(text, r"(?m)^dosya · ornek/plan\.md · .* · liste: tuttu · sınıf: Public$")

    def test_a_manifest_in_a_sub_folder_counts_only_when_the_root_manifest_lists_it(self):
        self.root.put("teslim-1/belge.md", INTERNAL)
        self.root.manifest("teslim-1", ["belge.md"])
        self.root.put("teslim-1/alt/ek.md", INTERNAL + "sonradan eklendi\n")
        self.root.manifest("teslim-1/alt", ["ek.md"], "MANIFEST.sha256")
        code, text = self.root.run("check", "teslim-1")
        self.assertEqual(code, 1)
        self.assertRegex(text, r"(?m)^dosya · alt/MANIFEST\.sha256 · .* · liste: listede yok · sınıf: —$")
        self.assertRegex(text, r"(?m)^dosya · alt/ek\.md · .* · liste: listede yok · sınıf: okunmadı$")
        self.assertIn("paket · 2 belge · geçen 1 · geçmeyen 1", text)
        code, text = self.root.run("scan", "teslim-1")
        self.assertIn("alt/ek.md · taranmadı (denetimi geçmedi)", text)
        # a package whose only manifest sits in a sub-folder has no authority at its root
        self.root.put("teslim-2/alt/ek.md", INTERNAL)
        self.root.manifest("teslim-2/alt", ["ek.md"])
        code, text = self.root.run("check", "teslim-2")
        self.assertEqual(code, 1)
        self.assertRegex(text, r"(?m)^dosya · alt/ek\.md · .* · liste: listede yok · sınıf: okunmadı$")

    def test_two_trusted_manifests_must_agree_and_a_name_listed_twice_must_too(self):
        self.root.put("teslim-1/ornek/plan.md", PUBLIC)
        self.root.manifest("teslim-1/ornek", ["plan.md"], wrong=("plan.md",))
        self.root.manifest("teslim-1", ["ornek/plan.md", "ornek/MANIFEST_SHA256.txt"])
        code, text = self.root.run("check", "teslim-1")
        self.assertEqual(code, 1)
        self.assertRegex(text, r"(?m)^dosya · ornek/MANIFEST_SHA256\.txt · .* · liste: tuttu · sınıf: —$")
        self.assertRegex(text, r"(?m)^dosya · ornek/plan\.md · .* · liste: uymuyor · sınıf: okunmadı$")
        self.root.put("teslim-2/belge.md", INTERNAL)
        self.root.put("teslim-2/MANIFEST_SHA256.txt", f"{sha(INTERNAL)}  belge.md\n{'1' * 64}  belge.md\n")
        code, text = self.root.run("check", "teslim-2")
        self.assertEqual(code, 1)
        self.assertRegex(text, r"(?m)^dosya · belge\.md · .* · liste: uymuyor · sınıf: okunmadı$")

    def test_a_manifest_that_changed_after_its_hash_is_not_used(self):
        self.good_package()
        real = inbox.read_regular

        def changed(path, limit):
            data = real(path, limit)
            return data + b"\n" if limit == inbox.MAX_MANIFEST_BYTES and data is not None else data

        inbox.read_regular = changed
        self.addCleanup(setattr, inbox, "read_regular", real)
        code, text = self.root.run("check", "teslim-1")
        self.assertEqual(code, 1)
        self.assertIn("liste sorunu · MANIFEST_SHA256.txt: liste okunamadı", text)
        self.assertNotIn("liste: tuttu", text)

    def test_a_manifest_that_starts_with_a_byte_order_mark_is_read(self):
        self.root.put("teslim-1/belge.md", INTERNAL)
        self.root.put("teslim-1/MANIFEST.sha256", b"\xef\xbb\xbf" + f"{sha(INTERNAL)}  belge.md\r\n".encode("utf-8"))
        code, text = self.root.run("check", "teslim-1")
        self.assertEqual(code, 0, text)
        self.assertIn("liste: tuttu · sınıf: Internal", text)

    def test_two_manifests_at_the_root_vouch_for_nothing(self):
        self.root.put("teslim-1/belge.md", INTERNAL)
        self.root.manifest("teslim-1", ["belge.md"])                                  # MANIFEST_SHA256.txt, correct
        self.root.put("teslim-1/MANIFEST.sha256", f"{'0' * 64}  MANIFEST_SHA256.txt\n")  # says the other one is wrong
        calls = []
        real = inbox.read_regular
        inbox.read_regular = lambda path, limit: calls.append(os.path.basename(path)) or real(path, limit)
        self.addCleanup(setattr, inbox, "read_regular", real)
        code, text = self.root.run("check", "teslim-1")
        self.assertEqual(code, 1)
        self.assertIn("liste sorunu · paketin kökünde birden çok liste var", text)
        self.assertRegex(text, r"(?m)^dosya · belge\.md · .* · liste: listede yok · sınıf: okunmadı$")
        self.assertNotIn("liste: tuttu", text)
        self.assertEqual(calls, [])                     # neither list and no document was opened

    def test_a_manifest_over_its_byte_cap_is_not_used(self):
        self.root.put("teslim-1/belge.md", INTERNAL)
        self.root.manifest("teslim-1", ["belge.md"])
        self.assertEqual(self.root.run("check", "teslim-1")[0], 0)
        old = inbox.MAX_MANIFEST_BYTES
        inbox.MAX_MANIFEST_BYTES = 10
        self.addCleanup(setattr, inbox, "MAX_MANIFEST_BYTES", old)
        code, text = self.root.run("check", "teslim-1")
        self.assertEqual(code, 1)
        self.assertIn("liste sorunu · MANIFEST_SHA256.txt: liste okunamadı", text)
        self.assertRegex(text, r"(?m)^dosya · belge\.md · .* · liste: listede yok · sınıf: okunmadı$")

    def test_a_manifest_is_recognised_whatever_the_case_of_its_name(self):
        self.root.put("teslim-1/belge.md", INTERNAL)
        self.root.put("teslim-1/manifest_sha256.TXT", f"{'0' * 64}  belge.md\n")
        code, text = self.root.run("check", "teslim-1")
        self.assertEqual(code, 1)
        self.assertRegex(text, r"(?m)^dosya · belge\.md · .* · liste: uymuyor · sınıf: okunmadı$")
        self.assertRegex(text, r"(?m)^dosya · manifest_sha256\.TXT · .* · liste: liste dosyası · sınıf: —$")

    def test_check_says_how_many_operating_system_files_it_skipped(self):
        self.good_package()
        self.root.put("teslim-1/.DS_Store", DS_STORE)
        self.root.put("teslim-1/._plan_v0.1.md", APPLE_DOUBLE)
        for command in ("check", "scan"):
            code, text = self.root.run(command, "teslim-1")
            self.assertEqual(code, 0, text)
            self.assertIn("not · 2 işletim sistemi dosyası (.DS_Store, ._ad) sayılmadı", text)

    def test_a_leftover_is_told_by_eight_bytes_and_is_never_hashed(self):
        self.good_package()
        self.root.put("teslim-1/.DS_Store", DS_STORE + b"x" * 4096)
        self.root.put("teslim-1/._plan_v0.1.md", APPLE_DOUBLE + b"x" * 4096)
        leftovers = (".DS_Store", "._plan_v0.1.md")
        asked, hashed = [], []
        real, real_hash = inbox.read_regular, inbox.measured
        inbox.read_regular = lambda path, limit: asked.append((os.path.basename(path), limit)) or real(path, limit)
        inbox.measured = lambda path: hashed.append(os.path.basename(path)) or real_hash(path)
        self.addCleanup(setattr, inbox, "read_regular", real)
        self.addCleanup(setattr, inbox, "measured", real_hash)
        for command in ("check", "scan"):
            self.assertEqual(self.root.run(command, "teslim-1")[0], 0, command)
        self.assertEqual(self.root.run("list")[0], 0)
        self.assertEqual(inbox.NOISE_BYTES, 8)
        # read_regular hands back at most limit + 1 bytes
        self.assertEqual({limit for name, limit in asked if name in leftovers}, {inbox.NOISE_BYTES - 1})
        self.assertEqual([name for name in hashed if name in leftovers], [])
        self.assertIn("plan_v0.1.md", hashed)      # the same watch does see the documents

    def test_a_leftover_name_alone_hides_nothing(self):
        token = "gh" + "p_" + "a1B2c3D4e5" * 4
        self.root.put("teslim-1/belge.md", INTERNAL)
        # a folder with a leftover's name, and files that carry such a name but not the format's first bytes
        self.root.put("teslim-1/.DS_Store/notlar.md", INTERNAL + f"anahtar: {token}\n")
        self.root.put("teslim-1/._taslak/notlar.md", INTERNAL + f"anahtar: {token}\n")
        self.root.put("teslim-1/._yalniz.md", INTERNAL + f"anahtar: {token}\n")
        self.root.put("teslim-1/._belge.md", INTERNAL + f"anahtar: {token}\n")
        self.root.put("teslim-1/alt/.DS_Store", INTERNAL + f"anahtar: {token}\n")
        self.root.put("teslim-1/alt/.localized", "Sınıf: Confidential\n")
        code, text = self.root.run("scan", "teslim-1")
        self.assertEqual(code, 1)
        self.assertEqual(len(re.findall(r"(?m)^dosya · \S+ · uyarı [1-9]", text)), 5, text)
        self.assertIn("dosya · alt/.localized · taranmadı (denetimi geçmedi)", text)
        self.assertNotIn("işletim sistemi dosyası", text)
        self.assertNotIn(token, text)
        # the package is new again when such a file changes after it was handled
        mark = self.fingerprint("teslim-1")
        record = self.root.records / "lanes" / "plan.md"
        record.write_text(f"plan: · gelen · 2026-12-01 10:05 · teslim-1 · {mark} · 7 belge: 1 geçti\n", encoding="utf-8")
        self.assertIn("GÖRÜLDÜ · teslim-1 · ", self.root.run("list")[1])
        self.root.put("teslim-1/._taslak/notlar.md", INTERNAL + "değişti\n")
        self.assertIn("YENİ · teslim-1 · ", self.root.run("list")[1])

    def test_a_dot_named_file_is_a_document_like_any_other(self):
        token = "gh" + "p_" + "a1B2c3D4e5" * 4
        self.root.put("teslim-1/belge.md", INTERNAL)
        self.root.put("teslim-1/.gizli.md", "Sınıf: Confidential\n")
        self.root.put("teslim-1/.alt/.env", INTERNAL + f"anahtar: {token}\n")
        code, text = self.root.run("check", "teslim-1")
        self.assertEqual(code, 1)
        self.assertRegex(text, r"(?m)^dosya · \.gizli\.md · .* · sınıf: uygun değil$")
        self.assertIn("paket · 3 belge · geçen 2 · geçmeyen 1", text)
        code, text = self.root.run("scan", "teslim-1")
        self.assertEqual(code, 1)
        self.assertRegex(text, r"(?m)^dosya · \.alt/\.env · uyarı [1-9]")
        (self.root.inbox / ".noktali-paket").mkdir()
        self.root.put(".noktali-paket/belge.md", INTERNAL)
        code, text = self.root.run("list")
        self.assertEqual(code, 1)
        self.assertIn("NOKTALI AD · .noktali-paket · ", text)

    def test_a_package_over_the_file_cap_is_not_read(self):
        self.good_package()
        old = inbox.MAX_FILES
        inbox.MAX_FILES = 2
        self.addCleanup(setattr, inbox, "MAX_FILES", old)
        calls = []
        real, real_hash = inbox.read_regular, inbox.measured
        inbox.read_regular = lambda path, limit: calls.append(path) or real(path, limit)
        inbox.measured = lambda path: calls.append(path) or real_hash(path)
        self.addCleanup(setattr, inbox, "read_regular", real)
        self.addCleanup(setattr, inbox, "measured", real_hash)
        for command in (["check", "teslim-1"], ["scan", "teslim-1"], ["list"]):
            code, text = self.root.run(*command)
            self.assertEqual(code, 1)
            self.assertNotIn("sha256", text)
            self.assertNotIn("sınıf:", text)
        self.assertEqual(calls, [])       # neither hashed nor read

    def test_scan_is_not_clean_when_only_a_manifest_fails(self):
        self.root.put("teslim-1/belge.md", INTERNAL)
        self.root.manifest("teslim-1", ["belge.md"])
        self.root.put("teslim-1/alt/MANIFEST.sha256", "")
        code, text = self.root.run("scan", "teslim-1")
        self.assertEqual(code, 1)
        self.assertIn("dosya · belge.md · uyarı 0 · not 0", text)
        self.assertIn("tarama · bulgu ya da eksik var", text)

    def test_a_listed_name_outside_the_list_is_reported_once_however_it_is_composed(self):
        composed, decomposed = "s\u00fcre\u00e7.md", "su\u0308rec\u0327.md"
        # the file one way, the list the other way, in both directions: the name cannot be used, the file is
        # reported once and is not also counted as missing
        for package, on_disk, listed in (("teslim-1", decomposed, composed), ("teslim-2", composed, decomposed)):
            self.root.put(f"{package}/{on_disk}", INTERNAL)
            self.root.put(f"{package}/MANIFEST_SHA256.txt", f"{sha(INTERNAL)}  {listed}\n")
            code, text = self.root.run("check", package)
            self.assertEqual(code, 1, text)
            self.assertEqual(text.count("ad kullanılamıyor ("), 1, text)
            self.assertNotIn("eksik", text)
            self.assertNotIn("sınıf: Internal", text)

    def test_a_manifest_name_that_leaves_the_package_is_refused(self):
        (self.root.inbox.parent / "own" / "gizli.md").write_text(INTERNAL, encoding="utf-8")
        self.root.put("teslim-1/belge.md", INTERNAL)
        digest = sha(INTERNAL)
        for name in ("../../own/gizli.md", "/etc/hosts", "alt/../../x.md", "alt\\x.md", "C:\\x.md", "alt//x.md"):
            self.root.put("teslim-1/MANIFEST_SHA256.txt", f"{digest}  belge.md\n{digest}  {name}\n")
            code, text = self.root.run("check", "teslim-1")
            self.assertEqual(code, 1, name)
            self.assertIn("2. satırdaki ad reddedildi", text)
            self.assertNotIn("gizli.md", text)
            self.assertNotIn("liste: eksik", text)

    def test_a_line_that_is_not_a_manifest_line_is_reported(self):
        self.root.put("teslim-1/belge.md", INTERNAL)
        self.root.put("teslim-1/MANIFEST_SHA256.txt", f"{sha(INTERNAL)}  belge.md\nbu bir liste satırı değil\n"
                                                      f"{sha(INTERNAL)} belge.md\n")
        code, text = self.root.run("check", "teslim-1")
        self.assertEqual(code, 1)
        self.assertIn("2. satır liste biçiminde değil", text)
        self.assertIn("3. satır liste biçiminde değil", text)

    def test_only_the_first_line_decides_the_class(self):
        cases = {
            "ic.md": ("Sınıf: Internal\nmetin\n", "Internal"),
            "acik.md": ("Sınıf: Public · Sürüm: 2\n", "Public"),
            "ingilizce.md": ("Classification: Internal\n", "Internal"),
            "bas-harf.md": ("SINIF : INTERNAL\n", "Internal"),
            "basliktaki.md": ("KİME: EES · KİMDEN: örnek rol · Sınıf: Internal · 27-Nov-2026\n", "Internal"),
            "bom.md": (b"\xef\xbb\xbfS\xc4\xb1n\xc4\xb1f: Internal\r\nmetin\r\n", "Internal"),
            "gizli.md": ("Sınıf: Confidential\n", "uygun değil"),
            "kisitli.md": ("Classification: Restricted\n", "uygun değil"),
            "turkce.md": ("Sınıf: Gizli\n", "uygun değil"),
            "iki-etiket.md": ("Sınıf: Internal · Classification: Confidential\n", "uygun değil"),
            "etiketsiz.md": ("# Başlık\nSınıf: Internal\n", "etiketsiz"),
            "bos.md": ("", "etiketsiz"),
            "ikili.bin": (b"\xff\xfe\x00\x01Sinif: Internal\n", "okunamıyor"),
            "sifir.md": (b"S\x00inif: Internal\n", "okunamıyor"),
            # the WHOLE value decides: a stricter word glued to an allowed one is not an allowed class
            "bitisik.md": ("Sınıf: Internal-Confidential\n", "uygun değil"),
            "egik.md": ("Sınıf: Public/Gizli\n", "uygun değil"),
            "alt-cizgi.md": ("Sınıf: Internal_Restricted\n", "uygun değil"),
            "rakam.md": ("Sınıf: Public2\n", "uygun değil"),
            "iki-sozcuk.md": ("Sınıf: Internal Confidential\n", "uygun değil"),
            "bos-deger.md": ("Sınıf:\n", "uygun değil"),
            "nokta.md": ("Sınıf: Internal.\n", "Internal"),
            "parantez.md": ("# Plan (Classification: Public)\n", "Public"),
            "satir-basi.md": ("Sınıf: Internal\rSınıf: Confidential\r", "Internal"),
            # an allowed label does not decide alone: a stricter word anywhere on the line refuses the file
            "parantezde.md": ("Sınıf: Internal (Confidential)\n", "uygun değil"),
            "virgulle.md": ("Sınıf: Internal, Gizli\n", "uygun değil"),
            "noktali-virgul.md": ("Sınıf: Internal; Secret\n", "uygun değil"),
            "koseli.md": ("Sınıf: Internal [Restricted]\n", "uygun değil"),
            "etiketsiz-soz.md": ("Gizli · Sınıf: Internal\n", "uygun değil"),
            "baska-anahtar.md": ("Class: Confidential · Sınıf: Internal\n", "uygun değil"),
            "duzey.md": ("Classification Level: Secret · Sınıf: Internal\n", "uygun değil"),
            "tam-genislik.md": ("Sınıf\uff1a Gizli · Sınıf: Internal\n", "uygun değil"),
            "gizlilik.md": ("Gizlilik düzeyi: Gizli; Sınıf: Public\n", "uygun değil"),
            "buyuk-turkce.md": ("Sınıf: Internal · GİZLİ\n", "uygun değil"),
            "kisitli-buyuk.md": ("SINIF: INTERNAL · KISITLI\n", "uygun değil"),
            "ozel.md": ("Sınıf: Internal · Hizmete Özel\n", "uygun değil"),
            "sirket.md": ("Sınıf: Public · Proprietary\n", "uygun değil"),
            "gorunmez.md": ("Sınıf: Internal · Conf\u200bidential\n", "uygun değil"),
            "tam-genislik-deger.md": ("Sınıf: \uff29\uff4e\uff54\uff45\uff52\uff4e\uff41\uff4c\n", "uygun değil"),
            "noktali-i.md": ("SINIF: İNTERNAL\n", "Internal"),
            # a stricter word split or disguised by a character that does not show
            "soldan-saga.md": ("Sınıf: Internal · Confi\u200edential\n", "uygun değil"),
            "birlestirici.md": ("Sınıf: Internal · Confi\u034fdential\n", "uygun değil"),
            "secici.md": ("Sınıf: Internal · Confi\ufe0fdential\n", "uygun değil"),
            "gorunmez-arti.md": ("Sınıf: Internal · Confi\u2064dential\n", "uygun değil"),
            "yon.md": ("Sınıf: Internal · Confi\u202adential\n", "uygun değil"),
            "dolgu.md": ("Sınıf: Internal · Confi\u3164dential\n", "uygun değil"),
            "etiket-karakteri.md": ("Sınıf: Internal · Confi\U000e0041dential\n", "uygun değil"),
            "denetim.md": ("Sınıf: Internal · Confi\x01dential\n", "uygun değil"),
            "aksan.md": ("Sınıf: Internal · Conf\u0301idential\n", "uygun değil"),
            "kiril.md": ("Sınıf: Internal · \u0421onfidential\n", "uygun değil"),
            "bitisik-soz.md": ("Sınıf: Internal · ConfidentialData\n", "uygun değil"),
            "ekli.md": ("Sınıf: Public · Gizlidir\n", "uygun değil"),
            "ispanyolca.md": ("Sınıf: Internal · Confidencial\n", "uygun değil"),
            "almanca.md": ("Sınıf: Internal · Vertraulich\n", "uygun değil"),
            "rusca.md": ("Sınıf: Internal · секретно\n", "uygun değil"),
            "cince.md": ("Sınıf: Internal · 绝对机密\n", "uygun değil"),
            "arapca.md": ("Sınıf: Internal · سري\n", "uygun değil"),
            # an ordinary word that only resembles a stricter one does not refuse the file
            "ozellik.md": ("Sınıf: Internal · Özellik listesi\n", "Internal"),
            "sekreter.md": ("Sınıf: Public · Secretary notes\n", "Public"),
            # a wrapper around the label is not part of the value
            "kalin.md": ("**Sınıf:** Internal\n", "Internal"),
            "kalin-2.md": ("**Sınıf**: Public\n", "Public"),
            "yorum.md": ("<!-- Sınıf: Internal -->\n", "Internal"),
            "sekme.md": ("Sınıf:\tInternal\n", "Internal"),
            # a stricter word with an ending, in a compound, or split by a hyphen
            "birlesik.md": ("Sınıf: Internal · TopSecret\n", "uygun değil"),
            "cogul.md": ("Sınıf: Internal · Secrets\n", "uygun değil"),
            "zarf.md": ("Sınıf: Internal · Secretly\n", "uygun değil"),
            "ek-ozel.md": ("Sınıf: Internal · Özeldir\n", "uygun değil"),
            "ek-hassas.md": ("Sınıf: Internal · Hassastır\n", "uygun değil"),
            "hassasiyet.md": ("Sınıf: Internal · Hassasiyet\n", "uygun değil"),
            "ndas.md": ("Sınıf: Internal · NDAs\n", "uygun değil"),
            "sensitivity.md": ("Sınıf: Internal · Sensitivity\n", "uygun değil"),
            "privates.md": ("Sınıf: Internal · Privates\n", "uygun değil"),
            "tireli.md": ("Sınıf: Internal · Con-fidential\n", "uygun değil"),
            "uzatma.md": ("Sınıf: Internal · س\u0640ري\n", "uygun değil"),
            "ermeni.md": ("Sınıf: Internal · \u054fECRET\n", "uygun değil"),
            "italyanca.md": ("Sınıf: Internal · Riservato\n", "uygun değil"),
            # written in one piece, with look-alike letters, split by a control character or a line separator
            "tek-parca.md": ("Sınıf: Internal · ÖzelDoküman\n", "uygun değil"),
            "yunan-n.md": ("Sınıf: Internal · \u039dDA\n", "uygun değil"),
            "kiril-p.md": ("Sınıf: Internal · \u0420II\n", "uygun değil"),
            "tum-kiril.md": ("Sınıf: Internal · \u0420\u0406\u0406\n", "uygun değil"),
            "nel.md": ("Sınıf: Internal · Confi\u0085dential\n", "uygun değil"),
            "satir-ayirici.md": ("Sınıf: Internal · Confi\u2028dential\n", "uygun değil"),
            "sekreterya-arkasi.md": ("Sınıf: Internal · SecretariatConfidential\n", "uygun değil"),
            "sekreterya-kucuk.md": ("Sınıf: Internal · secretariatconfidential\n", "uygun değil"),
            # the whole value decides also when the second word is an ordinary one
            "tire-taslak.md": ("Sınıf: Internal-Draft\n", "uygun değil"),
            "bosluk-taslak.md": ("Sınıf: Internal Taslak\n", "uygun değil"),
            # ordinary lines that must pass
            "sekreterya.md": ("Sınıf: Internal · Secretariat notes · Secretaries\n", "Internal"),
            "birim-mikro.md": ("Sınıf: Internal · 5 \u00b5s\n", "uygun değil"),
            "birim-ohm.md": ("Sınıf: Internal · 10 k\u2126\n", "uygun değil"),
            "birim-omega.md": ("Sınıf: Internal · 10 k\u03a9 · 3 \u03bcm\n", "uygun değil"),
            "kisa-karisik.md": ("Sınıf: Internal · \u0421on\n", "uygun değil"),
            "kullanim.md": ("Classification: Internal Use Only\n", "Internal"),
            "iki-izinli.md": ("Sınıf: Internal · Classification: Public\n", "Internal"),
            "iki-izinli-ters.md": ("Classification: Public · Sınıf: Internal\n", "Internal"),
            # every label on the line counts, the second one too
            "iki-etiket-taslak.md": ("Sınıf: Internal · Sınıf: Taslak\n", "uygun değil"),
            # a markdown wrapper around the label is not part of it, whichever mark it is
            "italik.md": ("_Sınıf: Internal_\n", "Internal"),
            "ters-tirnak.md": ("`Sınıf:` Public\n", "Public"),
            "italik-etiket.md": ("_Sınıf_: Limited Distribution · Sınıf: Internal\n", "uygun değil"),
            # a run of capitals joined to the next word or to an ending
            "buyuk-tek-parca.md": ("Sınıf: Internal · ÖZELDoküman\n", "uygun değil"),
            "kisaltma-sozcuk.md": ("Sınıf: Internal · PIIVerisi\n", "uygun değil"),
            "kisaltma-ek.md": ("Sınıf: Internal · NDAlar\n", "uygun değil"),
            "kisaltma-ek-2.md": ("Sınıf: Internal · PIIler kapsamı\n", "uygun değil"),
            # a blank that is no space by its category, and a look-alike letter the Latin reading does not know
            "braille.md": ("Sınıf: Internal · Gi\u2800zli\n", "uygun değil"),
            "lisu.md": ("Sınıf: Internal · \ua4e2ecret\n", "uygun değil"),
            # all in capitals and in one piece; and two capitals before the rest of the word
            "tum-buyuk.md": ("Sınıf: Internal · ÖZELDOKÜMAN\n", "uygun değil"),
            "kisaltma-buyuk-ek.md": ("Sınıf: Internal · NDALAR\n", "uygun değil"),
            "kisaltma-buyuk-soz.md": ("Sınıf: Internal · PIIVERİSİ\n", "uygun değil"),
            "iki-buyuk.md": ("Sınıf: Internal · SEcret\n", "uygun değil"),
            # a character that does not show refuses the line whatever stands around it: nothing is read through it
            "gorunmez-bitisik.md": ("Sınıf: Internal · ÖZEL\u200bDoküman\n", "uygun değil"),
            "gorunmez-ek.md": ("Sınıf: Internal · PII\u200bler\n", "uygun değil"),
            "gorunmez-zararsiz.md": ("Sınıf: Internal · Sürüm\u200b: 3\n", "uygun değil"),
            "gorunmez-deger.md": ("Sınıf: Inter\u2060nal\n", "uygun değil"),
            "denetim-zararsiz.md": ("Sınıf: Internal · a\x01b\n", "uygun değil"),
            "satir-ayirici-zararsiz.md": ("Sınıf: Internal · a\u2028b\n", "uygun değil"),
            "paragraf-ayirici.md": ("Sınıf: Internal ·\u2029metin\n", "uygun değil"),
            "ozel-kullanim.md": ("Sınıf: Internal · not\ue000\n", "uygun değil"),
            "atanmamis.md": ("Sınıf: Internal · a\uffffb\n", "uygun değil"),
            "dolgu-zararsiz.md": ("Sınıf: Internal · a\u3164b\n", "uygun değil"),
            "artik-isaret.md": ("Sınıf: Internal · x\u0301y\n", "uygun değil"),
            "ortada-bom.md": ("Sınıf: Internal · a\ufeffb\n", "uygun değil"),
            # a letter written as letter + mark is the same letter once composed: it shows, it passes
            "ayrik-turkce.md": ("Sınıf: Internal · Su\u0308ru\u0308m: 2\n", "Internal"),
            # the value is the whole field: whatever follows the allowed word inside it, known to a list or not
            "virgul-bilinmeyen.md": ("Sınıf: Internal, TLP:RED\n", "uygun değil"),
            "parantez-bilinmeyen.md": ("Sınıf: Public (taslak)\n", "uygun değil"),
            "noktali-virgul-bilinmeyen.md": ("Sınıf: Internal; arşiv\n", "uygun değil"),
            "koseli-bilinmeyen.md": ("Sınıf: Internal [ek 2]\n", "uygun değil"),
            # marks at the two ends of the value are not part of it
            "parantez-icinde.md": ("Sınıf: (Internal)\n", "Internal"),
            "koseli-icinde.md": ("Sınıf: [Public],\n", "Public"),
            # ONE byte-order mark at the very start is let through, not two
            "cift-bom.md": (b"\xef\xbb\xbf\xef\xbb\xbfS\xc4\xb1n\xc4\xb1f: Internal\n", "uygun değil"),
            # a stricter word inside a longer word, found only by one of the two split readings
            "gomulu-ozel.md": ("Sınıf: Internal · HİZMETEÖZELDoküman\n", "uygun değil"),
            "gomulu-kisaltma.md": ("Sınıf: Internal · VeriNDAlar\n", "uygun değil"),
            "gomulu-kisaltma-2.md": ("Sınıf: Internal · RaporPIIler\n", "uygun değil"),
            "deve-ozel.md": ("Sınıf: Internal · ProjeÖzelDoküman\n", "uygun değil"),
            # the line may hold only the listed characters: a symbol, a letter of another alphabet, a look-alike of
            # the field separator refuse it, also where no word list would have noticed anything
            "simge-etiket.md": ("\u2121Sınıf: Taslak · Sınıf: Internal\n", "uygun değil"),
            "ust-rakam-etiket.md": ("\u00b2Sınıf: Taslak · Sınıf: Internal\n", "uygun değil"),
            "genis-cizgi.md": ("Sınıf: Internal \uff5c Taslak\n", "uygun değil"),
            "baska-harf.md": ("Sınıf: Internal · Caf\u00e9\n", "uygun değil"),
            "simge.md": ("Sınıf: Internal · 20 \u20ac\n", "uygun değil"),
            "baska-bosluk.md": ("Sınıf: Internal ·\u2003Sürüm: 1\n", "uygun değil"),
            # ... and what is on the list passes: a no-break space, a dash, curly quotes, a circumflex
            "kesmesiz-bosluk.md": ("Sınıf: Internal ·\u00a0Sürüm: 1\n", "Internal"),
            "uzun-tire.md": ("KİME: EES \u2013 \u201cörnek rol\u201d\u2026 · Sınıf: Internal\n", "Internal"),
            "duzeltme-isareti.md": ("Sınıf: Public · Kâğıt sürümü\n", "Public"),
            # a character that only composes to a listed one is not that character
            "kelvin.md": ("Sınıf: Internal · \u212a\n", "uygun değil"),
            # more spellings of the commonest stricter word
            "yazim-hatasi.md": ("Sınıf: Internal · Confidental\n", "uygun değil"),
            "turkce-okunus.md": ("Sınıf: Internal · KONFİDANSİYEL\n", "uygun değil"),
            "italyanca-2.md": ("Sınıf: Internal · Confidenziale\n", "uygun değil"),
            # the label word stands on its own: glued to a letter or a digit before it, it is no label
            "alt-sinif.md": ("Altsınıf: Internal\n", "etiketsiz"),
            "rakam-sinif.md": ("2Sınıf: Internal\n", "etiketsiz"),
        }
        for name, (content, _) in cases.items():
            self.root.put(f"sinif/{name}", content)
        code, text = self.root.run("check", "sinif")
        self.assertEqual(code, 1)
        for name, (_, expected) in cases.items():
            row = next(line for line in text.splitlines() if line.startswith("dosya · " + name + " · "))
            self.assertTrue(row.endswith(f"sınıf: {expected}"), row)
        good = sum(1 for _, expected in cases.values() if expected in ("Internal", "Public"))
        self.assertEqual((good, len(cases) - good), (28, 118))
        self.assertIn(f"paket · {len(cases)} belge · geçen {good} · geçmeyen {len(cases) - good}", text)

    def test_every_entry_of_the_stricter_lists_refuses_a_file(self):
        # written out here on purpose: an entry dropped from the tool's lists must turn this test red
        starts = ("NDA", "PII", "Özel")
        ends = ("MYPII", "HİZMETEÖZEL")
        stems = ("Confidential", "Konfidansiyel", "Restricted", "Diffusion restreinte",
                 "Restringido", "Reservado", "Riservato", "Proprietary", "Classified", "Secret", "Private", "Privado",
                 "Sensitive", "Embargo", "Gizli", "Kısıtlı", "Mahrem", "Hassas", "Dağıtılamaz", "Vertraulich",
                 "Vertrouwelijk", "Geheim", "Poufne")
        self.assertEqual((len(starts), len(ends), len(stems)),
                         (len(inbox.RAW_STRICT_STARTS), len(inbox.RAW_STRICT_ENDS), len(inbox.RAW_STRICT_STEMS)))
        for word in starts + ends + stems:
            self.assertTrue(inbox.plain_line(word), word)       # the list of characters alone lets each of them through
            self.assertEqual(inbox.class_of_line(f"Sınıf: Internal · {word}"), "uygun değil", word)
            self.assertEqual(inbox.class_of_line(f"{word} · Classification: Public"), "uygun değil", word)
        # a start with something written on to it, in capitals and in small letters
        for word in ("NDAs", "NDALAR", "ndalar", "PIIVERİSİ", "piiverisi", "Özeldir", "ÖZELDOKÜMAN", "özeldoküman",
                     "Özele", "Özelimiz"):
            self.assertEqual(inbox.class_of_line(f"Sınıf: Internal · {word}"), "uygun değil", word)
        # the ordinary words that begin the same way pass
        for word in ("Özellik", "ÖZELLİK LİSTESİ", "Özelleştirme", "Özelge", "Özeleştiri"):
            self.assertEqual(inbox.class_of_line(f"Sınıf: Internal · {word}"), "Internal", word)

    def test_the_class_line_holds_only_the_listed_characters(self):
        # the list itself, written out: a character added to it or taken from it must turn this test red
        letters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZçğıöşüâîûÇĞİÖŞÜÂÎÛ"
        marks = " \t\u00a0!\"#$%&'()*+,-./0123456789:;<=>?@[\\]^_`{|}~\u00b7\u2013\u2014\u2026\u2018\u2019\u201c\u201d"
        self.assertEqual(inbox.LINE_ALLOWED, frozenset(letters + marks))
        self.assertEqual(inbox.NAME_ALLOWED, frozenset("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ"
                                                       + "0123456789 ._-()+,'&"))
        for ch in sorted(inbox.LINE_ALLOWED):
            self.assertEqual(inbox.class_of_line(f"Sınıf: Internal · a{ch}b"), "Internal", hex(ord(ch)))

    def test_a_first_line_over_the_cap_decides_nothing(self):
        head = "Sınıf: Internal · "
        pad = inbox.FIRST_LINE_BYTES - len(head.encode("utf-8"))
        self.root.put("uzun/belge.md", head + "ö" * 5000)
        self.root.put("uzun/sonda.md", "x" * 5000 + " Sınıf: Internal\n")
        # an allowed label at the start and a stricter one beyond the cap: the start alone must not decide
        self.root.put("uzun/gizlenen.md", "Sınıf: Public " + "x" * 5000 + " Sınıf: Confidential\ngövde\n")
        self.root.put("uzun/sinirda.md", head + "x" * pad + "\ngövde\n")
        self.root.put("uzun/bir-fazla.md", head + "x" * (pad + 1) + "\ngövde\n")
        code, text = self.root.run("check", "uzun")
        self.assertEqual(code, 1)
        for name, wanted in (("belge.md", "okunamıyor"), ("sonda.md", "okunamıyor"), ("gizlenen.md", "okunamıyor"),
                             ("sinirda.md", "Internal"), ("bir-fazla.md", "okunamıyor")):
            self.assertRegex(text, rf"(?m)^dosya · {re.escape(name)} · .* · sınıf: {wanted}$")

    def test_a_link_inside_a_package_is_reported_and_not_followed(self):
        outside = self.root.base / "disarida.md"
        outside.write_text(INTERNAL, encoding="utf-8")
        self.root.put("teslim-1/belge.md", INTERNAL)
        before = self.fingerprint("teslim-1")
        self.link(outside, self.root.inbox / "teslim-1" / "baglanti.md")
        self.link(self.root.base, self.root.inbox / "teslim-1" / "klasor-baglantisi")
        code, text = self.root.run("check", "teslim-1")
        self.assertEqual(code, 1)
        self.assertIn("baglanti.md · bağlantı: izlenmedi", text)
        self.assertIn("klasor-baglantisi · bağlantı: izlenmedi", text)
        self.assertIn("paket · 1 belge · geçen 1", text)
        self.assertNotEqual(self.fingerprint("teslim-1"), before)   # a link added to a package is a change
        self.assertIn("2 dosya okunmadı (bağlantı, özel dosya ya da kullanılamayan ad)", self.root.run("list")[1])

    def test_an_empty_package_does_not_pass(self):
        (self.root.inbox / "bos").mkdir()
        code, text = self.root.run("check", "bos")
        self.assertEqual(code, 1)
        self.assertIn("paket · 0 belge", text)

    def test_a_folder_of_own_is_checked_and_scanned_the_same_way(self):
        folder = self.root.exchange / "own" / "mvp-1"
        folder.mkdir()
        (folder / "process-ornek-supplement-1-v1.md").write_text(INTERNAL, encoding="utf-8")
        (folder / "etiketsiz-v1.md").write_text("# taslak\n", encoding="utf-8")
        code, text = self.root.run("check", "own/mvp-1")
        self.assertEqual(code, 1)
        self.assertIn(f"process-ornek-supplement-1-v1.md · {len(INTERNAL.encode())} bayt · sha256 {sha(INTERNAL)} · "
                      "liste: manifest yok · sınıf: Internal", text)
        self.assertIn("etiketsiz-v1.md", text)
        self.assertIn("geçen 1 · geçmeyen 1", text)
        code, text = self.root.run("scan", "own/mvp-1")
        self.assertIn("process-ornek-supplement-1-v1.md · uyarı 0 · not 0", text)
        self.assertIn("etiketsiz-v1.md · taranmadı (denetimi geçmedi)", text)
        for name, wanted, start in (("own/mvp-1/etiketsiz-v1.md", 2, "KULLANIM · "), ("own/..", 2, "KULLANIM · "),
                                    ("own/.gizli", 2, "KULLANIM · "), ("own/yok", 1, "RET · ")):
            code, text = self.root.run("check", name)
            self.assertEqual(code, wanted, name)
            self.assertTrue(text.startswith(start), text)

    def test_a_package_name_must_be_a_direct_child(self):
        self.good_package()
        for name in ("../own", "teslim-1/surec_v0.1.md", ".gizli", ".."):
            code, text = self.root.run("check", name)
            self.assertEqual(code, 2, name)
            self.assertTrue(text.startswith("KULLANIM · "), text)
        code, text = self.root.run("check", "yok")
        self.assertEqual(code, 1)
        self.assertTrue(text.startswith("RET · "), text)


class ScanTests(InboxCase):
    def test_plain_documents_are_clean(self):
        self.good_package()
        code, text = self.root.run("scan", "teslim-1")
        self.assertEqual(code, 0, text)
        self.assertIn("surec_v0.1.md · uyarı 0 · not 0", text)
        self.assertIn("tarama · temiz", text)

    def test_a_secret_shape_is_counted_and_its_value_never_printed(self):
        token = "gh" + "p_" + "a1B2c3D4e5" * 4
        self.root.put("teslim-1/belge.md", INTERNAL + f"anahtar: {token}\n")
        code, text = self.root.run("scan", "teslim-1")
        self.assertEqual(code, 1)
        self.assertRegex(text, r"(?m)^dosya · belge\.md · uyarı [1-9]\d* · not \d+")
        self.assertNotIn(token, text)
        self.assertIn("bulgu ya da eksik var; dosya kayda girmez", text)

    def test_a_key_file_name_is_not_clean_whatever_the_file_holds(self):
        self.root.put("teslim-1/belge.md", INTERNAL)
        self.root.put("teslim-1/alt/sertifika.pem", INTERNAL)
        code, text = self.root.run("scan", "teslim-1")
        self.assertEqual(code, 1)
        self.assertIn("dosya · alt/sertifika.pem · uyarı 1 · not 0", text)
        self.assertIn("dosya · belge.md · uyarı 0 · not 0", text)

    def test_a_stricter_class_label_in_the_body_is_counted(self):
        self.root.put("teslim-1/belge.md", INTERNAL + "Ek A\nSınıf: Confidential\nClassification: Restricted\n")
        code, text = self.root.run("scan", "teslim-1")
        self.assertEqual(code, 1)
        self.assertIn("gövdede Internal ya da Public olmayan sınıf etiketli satır 2", text)

    def test_a_file_that_failed_the_check_is_not_scanned(self):
        token = "gh" + "p_" + "a1B2c3D4e5" * 4
        self.root.put("teslim-1/iyi.md", INTERNAL)
        self.root.put("teslim-1/etiketsiz.md", f"# Başlık\nanahtar: {token}\n")
        self.root.put("teslim-1/uymayan.md", INTERNAL + f"anahtar: {token}\n")
        self.root.manifest("teslim-1", ["iyi.md", "etiketsiz.md", "uymayan.md"], wrong=("uymayan.md",))
        code, text = self.root.run("scan", "teslim-1")
        self.assertEqual(code, 1)
        self.assertIn("iyi.md · uyarı 0 · not 0", text)
        self.assertIn("etiketsiz.md · taranmadı (denetimi geçmedi)", text)
        self.assertIn("uymayan.md · taranmadı (denetimi geçmedi)", text)
        self.assertNotIn("uyarı 1", text)

    def test_a_delivered_path_cannot_switch_a_detector_off(self):
        token = "gh" + "p_" + "a1B2c3D4e5" * 4
        for name in ("x/wwwroot/lib/a.md", "frontend/_Reference/b.md", "wwwroot/assets/json/c.md", "tests/test_d.py"):
            self.root.put(f"teslim-1/{name}", INTERNAL + f"anahtar: {token}\n")
        code, text = self.root.run("scan", "teslim-1")
        self.assertEqual(code, 1)
        self.assertEqual(len(re.findall(r"(?m)^dosya · \S+ · uyarı [1-9]\d* · not \d+", text)), 4, text)
        self.assertNotIn(token, text)

    def test_a_stricter_label_after_a_bare_carriage_return_is_counted(self):
        self.root.put("teslim-1/belge.md", "Sınıf: Internal\rSınıf: Confidential\rmetin\r")
        self.assertEqual(self.root.run("check", "teslim-1")[0], 0)
        code, text = self.root.run("scan", "teslim-1")
        self.assertEqual(code, 1)
        self.assertIn("gövdede Internal ya da Public olmayan sınıf etiketli satır 1", text)

    def test_a_stricter_word_inside_a_longer_value_is_counted(self):
        self.root.put("teslim-1/belge.md", INTERNAL + "Sınıf: Internal-Confidential\nSınıf: çok gizli\n")
        code, text = self.root.run("scan", "teslim-1")
        self.assertEqual(code, 1)
        self.assertIn("gövdede Internal ya da Public olmayan sınıf etiketli satır 2", text)

    def test_a_file_that_changed_after_the_check_is_not_scanned(self):
        self.good_package()
        real = inbox.read_regular

        def changed(path, limit):
            data = real(path, limit)
            return data + b"x" if limit == inbox.MAX_BYTES and data is not None else data

        inbox.read_regular = changed
        self.addCleanup(setattr, inbox, "read_regular", real)
        code, text = self.root.run("scan", "teslim-1")
        self.assertEqual(code, 1)
        self.assertIn("surec_v0.1.md · taranmadı (denetimden sonra değişti)", text)
        self.assertNotIn("uyarı 0", text)

    def test_a_line_too_long_for_the_detectors_is_not_clean(self):
        limit = inbox.load_scanner().MAX_LINE
        self.root.put("teslim-1/belge.md", INTERNAL + "x" * (limit + 10) + "\n")
        code, text = self.root.run("scan", "teslim-1")
        self.assertEqual(code, 1)
        self.assertIn("dosya · belge.md · uyarı 0 · not 0 · 1 satır kısaltıldı", text)
        self.assertIn("bulgu ya da eksik var", text)

    def test_a_draft_filled_from_our_own_template_is_clean(self):
        # Dry run 2026-12-02: the template's own H section carried a line the scan counts as a class label, so every
        # draft written from it stayed out of the record. The template is read from the repository, not copied here.
        template = (TOOL.parents[2] / ".ees" / "templates" / "process-draft.md").read_text(encoding="utf-8")
        form = template.split("```markdown\n", 1)[1].split("\n```", 1)[0] + "\n"
        self.assertTrue(form.startswith("Sınıf: Internal · Sürüm: <N>\n"), form[:40])
        self.root.put("teslim-1/process-ornek-v1.md", form.replace("<N>", "1", 1))
        code, text = self.root.run("scan", "teslim-1")
        self.assertEqual(code, 0, text)
        self.assertIn("process-ornek-v1.md · uyarı 0 · not 0\n", text)
        self.assertIn("tarama · temiz", text)
        limit = f"{inbox.load_scanner().MAX_LINE:,}".replace(",", ".")
        self.assertIn(f"Hiçbir satır {limit} karakteri geçmez", template)

    def test_a_package_without_a_document_is_not_clean(self):
        self.root.put("yalniz-liste/MANIFEST_SHA256.txt", "")
        code, text = self.root.run("scan", "yalniz-liste")
        self.assertEqual(code, 1)
        self.assertIn("tarama · bulgu ya da eksik var", text)

    def test_a_stricter_label_in_the_body_is_counted_in_every_spelling(self):
        self.root.put("teslim-1/belge.md", INTERNAL + "Sınıf: Private\nSINIF: GİZLİ\nClassification\uff1a Proprietary\n"
                                                      "Sınıf: Hizmete özel\nbu satırda özel bir şey yok\n")
        code, text = self.root.run("scan", "teslim-1")
        self.assertEqual(code, 1)
        self.assertIn("gövdede Internal ya da Public olmayan sınıf etiketli satır 4", text)

    def test_a_body_label_is_counted_unless_it_names_an_allowed_class(self):
        # no word list is asked: whatever the value says, it counts when it is not exactly Internal or Public
        self.root.put("teslim-1/belge.md", INTERNAL + "Classification: Confi\u2028dential\nSınıf: ÖzelDoküman\n"
                      "Sınıf: NDAlar\nClassification: Limited Distribution\nSınıf: TLP:AMBER\nS\u200bınıf: Gizli\n"
                      "Sınıf: Internal (TLP:AMBER)\nSınıf: Public, ek\n"
                      # found only as written: a symbol that resolves to letters, a look-alike of the separator
                      "\u2121Sınıf: Gizli\nSınıf: Internal \uff5c Gizli\n"
                      "Sınıf: Internal\nClassification: Public\nSınıf: Internal Use Only\n")
        code, text = self.root.run("scan", "teslim-1")
        self.assertEqual(code, 1)
        self.assertIn("gövdede Internal ya da Public olmayan sınıf etiketli satır 10", text)
        self.root.put("temiz/belge.md", INTERNAL + "Sınıf: Internal\nClassification: Public\n"
                      "Sınıf: Internal\u00a0Use\nSınıf: Internal\u2026\n")      # allowed on a first line, allowed here
        self.assertEqual(self.root.run("scan", "temiz")[0], 0)

    def test_a_clean_scan_says_that_names_are_not_part_of_it(self):
        self.good_package()
        code, text = self.root.run("scan", "teslim-1")
        self.assertEqual(code, 0)
        self.assertIn("tarama · temiz (sır ve sınıf işareti; ad taraması ayrıdır) · ad: teslim-1", text)

    def test_scan_leaves_no_bytecode_behind(self):
        with tempfile.TemporaryDirectory() as tmp:
            tmp = Path(tmp)
            scripts = tmp / "scripts"
            (scripts / "ees").mkdir(parents=True)
            shutil.copy(TOOL, scripts / "ees" / "inbox.py")
            shutil.copy(TOOL.parents[1] / "scan_added_lines.py", scripts / "scan_added_lines.py")
            env = {key: value for key, value in os.environ.items() if key != "PYTHONDONTWRITEBYTECODE"}
            env["PYTHONPYCACHEPREFIX"] = str(tmp / "pyc")
            self.good_package()
            done = subprocess.run([sys.executable, str(scripts / "ees" / "inbox.py"), "--paths", str(self.root.paths),
                                   "scan", "teslim-1"], capture_output=True, text=True, encoding="utf-8", timeout=60,
                                  env=env)
            self.assertEqual(done.returncode, 0, done.stdout + done.stderr)
            # the interpreter caches its own start-up modules before the tool runs; what the tool imports must not
            # be cached: neither the detectors next to it nor a standard module it loads itself
            left = [path.name for path in tmp.rglob("*")
                    if path.name == "__pycache__" or (path.suffix == ".pyc" and path.name.split(".")[0] in
                                                      ("scan_added_lines", "argparse", "hashlib", "unicodedata"))]
            self.assertEqual(left, [])


class VerifyAndFindTests(InboxCase):
    def test_verify_matches_only_the_exact_file_under_the_root(self):
        self.good_package()
        digest = sha(INTERNAL)
        code, text = self.root.run("verify", "in/teslim-1/surec_v0.1.md", digest)
        self.assertEqual((code, text.strip()), (0, "TUTTU · in/teslim-1/surec_v0.1.md"))
        code, text = self.root.run("verify", "in/teslim-1/plan_v0.1.md", digest)
        self.assertEqual(code, 1)
        self.assertIn("UYMUYOR · in/teslim-1/plan_v0.1.md", text)
        self.assertEqual(self.root.run("verify", "in/teslim-1/yok.md", digest), (1, "RET · dosya bulunamadı\n"))
        self.assertEqual(self.root.run("verify", "in/teslim-1", digest), (1, "RET · dosya değil\n"))
        # a malformed value is a usage error (2), never a match
        for value in (digest[:12], digest.upper(), digest + "0", "z" * 64, digest + "\n", ""):
            code, text = self.root.run("verify", "in/teslim-1/surec_v0.1.md", value)
            self.assertEqual(code, 2, value)
            self.assertTrue(text.startswith("KULLANIM · SHA-256 değeri 64"), text)
            code, text = self.root.run("find", value)
            self.assertEqual(code, 2, value)
            self.assertTrue(text.startswith("KULLANIM · SHA-256 değeri 64"), text)

    def test_verify_refuses_a_name_that_could_not_be_typed_back(self):
        name = "S\u00fcre\u00e7 \u00b7 v1.md"
        self.root.put(f"teslim-1/{name}", INTERNAL)
        code, text = self.root.run("verify", f"in/teslim-1/{name}", sha(INTERNAL))
        self.assertEqual(code, 1)
        self.assertTrue(text.startswith("RET · yol kullanılamıyor"), text)
        self.assertNotIn("TUTTU", text)

    def test_verify_refuses_a_path_that_leaves_the_root(self):
        outside = self.root.base / "disarida.md"
        outside.write_text(INTERNAL, encoding="utf-8")
        digest = sha(INTERNAL)
        for path in ("../disarida.md", str(outside), "in/../../disarida.md", "in//x.md", "in\\x.md", ".gizli/x.md"):
            code, text = self.root.run("verify", path, digest)
            self.assertEqual(code, 2, path)
            self.assertTrue(text.startswith("KULLANIM · "), text)

    def test_verify_does_not_follow_a_link(self):
        outside = self.root.base / "disarida"
        outside.mkdir()
        (outside / "belge.md").write_text(INTERNAL, encoding="utf-8")
        self.link(outside / "belge.md", self.root.inbox / "dosya-baglantisi.md")
        self.link(outside, self.root.inbox / "klasor-baglantisi")
        digest = sha(INTERNAL)
        for path in ("in/dosya-baglantisi.md", "in/klasor-baglantisi/belge.md"):
            code, text = self.root.run("verify", path, digest)
            self.assertEqual(code, 1, path)
            self.assertIn("RET · yolda bağlantı var", text)

    def test_find_gives_the_path_of_the_file_with_that_sha256(self):
        self.good_package()
        (self.root.exchange / "own" / "mvp-1").mkdir()
        own = self.root.exchange / "own" / "mvp-1" / "process-ornek-supplement-1.md"
        own.write_text(INTERNAL + "ek\n", encoding="utf-8")
        code, text = self.root.run("find", sha(PUBLIC))
        self.assertEqual(code, 0)
        self.assertIn("BULUNDU · in/teslim-1/plan_v0.1.md", text)
        self.assertIn(f"yol: {os.path.realpath(self.root.inbox / 'teslim-1' / 'plan_v0.1.md')}", text)
        code, text = self.root.run("find", sha(INTERNAL + "ek\n"))
        self.assertEqual(code, 0)
        self.assertIn("BULUNDU · own/mvp-1/process-ornek-supplement-1.md", text)
        code, text = self.root.run("find", "0" * 64)
        self.assertEqual(code, 1)
        self.assertIn("BULUNAMADI", text)
        self.assertEqual(self.root.run("find", "kısa")[0], 2)

    def test_own_is_not_checked_without_the_inbox_folder(self):
        folder = self.root.exchange / "own" / "mvp-1"
        folder.mkdir()
        (folder / "ek-v1.md").write_text(INTERNAL, encoding="utf-8")
        os.rmdir(self.root.inbox)
        for argv in (["check", "own/mvp-1"], ["scan", "own/mvp-1"]):
            code, text = self.root.run(*argv)
            self.assertEqual(code, 2, argv)
            self.assertTrue(text.startswith("AYAR · gelen klasörü yok"), text)

    def test_verify_takes_only_a_path_under_in_or_own(self):
        (self.root.exchange / "kokte.md").write_text(INTERNAL, encoding="utf-8")
        (self.root.exchange / "baska").mkdir()
        (self.root.exchange / "baska" / "belge.md").write_text(INTERNAL, encoding="utf-8")
        for path in ("kokte.md", "baska/belge.md", "in", "own"):
            code, text = self.root.run("verify", path, sha(INTERNAL))
            self.assertEqual(code, 2, path)
            self.assertTrue(text.startswith("KULLANIM · yol `in/…` ya da `own/…`"), text)

    def test_verify_does_not_read_a_file_over_the_byte_cap(self):
        self.good_package()
        old = inbox.MAX_BYTES
        inbox.MAX_BYTES = 10
        self.addCleanup(setattr, inbox, "MAX_BYTES", old)
        code, text = self.root.run("verify", "in/teslim-1/surec_v0.1.md", sha(INTERNAL))
        self.assertEqual(code, 1)
        self.assertIn("RET · dosya sınırı aşıyor; okunmadı", text)

    def test_a_missing_exchange_root_is_a_configuration_error_for_verify_and_find(self):
        self.good_package()
        digest = sha(INTERNAL)
        os.rename(self.root.exchange, self.root.base / "tasinmis")
        for argv in (["find", digest], ["verify", "in/teslim-1/surec_v0.1.md", digest], ["check", "teslim-1"], ["list"]):
            code, text = self.root.run(*argv)
            self.assertEqual(code, 2, argv)
            self.assertTrue(text.startswith("AYAR · "), text)

    def test_a_special_file_is_never_read_as_a_document(self):
        if not hasattr(os, "mkfifo"):
            self.skipTest("bu sistemde adlandırılmış boru yok")
        pipe = self.root.base / "boru"
        os.mkfifo(pipe)
        self.assertIsNone(inbox.read_regular(str(pipe), 10))
        self.assertEqual(inbox.measured(str(pipe)), (None, None, -1))

    def test_find_has_its_own_file_cap(self):
        self.good_package()
        old = inbox.MAX_FILES
        inbox.MAX_FILES = 1
        self.addCleanup(setattr, inbox, "MAX_FILES", old)
        self.assertEqual(self.root.run("find", sha(PUBLIC))[0], 0)   # the package cap does not stop `find`
        old_find = inbox.MAX_FIND_FILES
        inbox.MAX_FIND_FILES = 1
        self.addCleanup(setattr, inbox, "MAX_FIND_FILES", old_find)
        code, text = self.root.run("find", sha(PUBLIC))
        self.assertEqual(code, 1)
        self.assertIn("dosyadan çok var; aranmadı", text)

    def test_find_does_not_look_through_a_link_or_outside_the_two_folders(self):
        elsewhere = self.root.exchange / "baska"
        elsewhere.mkdir()
        (elsewhere / "belge.md").write_text(INTERNAL, encoding="utf-8")
        self.link(elsewhere, self.root.inbox / "baglanti")
        self.assertEqual(self.root.run("find", sha(INTERNAL))[0], 1)

    def test_a_path_under_a_home_folder_is_no_secret(self):
        # the exchange root lives under a personal folder; the detectors' kind for that is not the shape of a secret
        for path in ("/Users/ornekkisi/EES-exchange/in/p/a.md", "/home/ornekkisi/kok/in/p/a.md"):
            self.assertTrue(inbox.detectors().scan_line("belge.md", 0, path), path)       # the detectors do speak up
            self.assertTrue(inbox.printable(path), path)
        token = "gh" + "p_" + "a1B2c3D4e5" * 4
        self.assertFalse(inbox.printable(f"/Users/ornekkisi/{token}/in/p/a.md"))

    def test_find_does_not_enter_a_store_folder_that_is_a_link(self):
        elsewhere = self.root.base / "baska-yer"
        elsewhere.mkdir()
        (elsewhere / "belge.md").write_text(INTERNAL, encoding="utf-8")
        os.rmdir(self.root.exchange / "own")
        self.link(elsewhere, self.root.exchange / "own")
        code, text = self.root.run("find", sha(INTERNAL))
        self.assertEqual(code, 1)
        self.assertIn("BULUNAMADI", text)
        code, text = self.root.run("check", "own/belge.md")
        self.assertEqual((code, text), (1, "RET · değişim kökünde `own/` klasörü yok\n"))

    def test_a_file_swapped_for_a_link_is_not_read(self):
        if not getattr(os, "O_NOFOLLOW", 0):   # the system's own flag: a tool that drops it must fail here, not skip
            self.skipTest("bu sistemde O_NOFOLLOW yok")
        outside = self.root.base / "disarida.md"
        outside.write_text(INTERNAL, encoding="utf-8")
        swapped = self.root.inbox / "degisen.md"
        self.link(outside, swapped)
        self.assertEqual(inbox.measured(str(swapped)), (None, None, -1))
        self.assertIsNone(inbox.read_regular(str(swapped), 10))
        self.assertEqual(inbox.measured(str(outside))[0], sha(INTERNAL))


class ExactnessTests(InboxCase):
    """What the second independent look found (2026-12-01): each guard here is exact, none reads through a spelling."""

    OUTSIDE = PUBLIC + "dışarıdaki\n"

    def token(self):
        return "gh" + "p_" + "a1B2c3D4e5" * 4

    def can_walk(self):
        # the system's own abilities, not the tool's switch: a tool that stops walking must fail these tests, not skip
        if not (getattr(os, "O_NOFOLLOW", 0) and getattr(os, "O_DIRECTORY", 0)
                and os.open in getattr(os, "supports_dir_fd", ())):
            self.skipTest("bu sistem dosyayı klasörünün tanıtıcısından açamıyor")

    def swap(self, folder):
        """Puts a link to a folder outside the exchange root where `folder` was; that folder holds its own belge.md."""
        outside = self.root.base / "disarida"
        outside.mkdir()
        (outside / "belge.md").write_text(self.OUTSIDE, encoding="utf-8")
        os.rename(folder, self.root.base / "eski")
        self.link(outside, folder)

    def test_a_character_that_does_not_show_is_masked_whatever_its_kind(self):
        samples = {"denetim": "\x01", "biçim": "\u2063", "satır ayırıcı": "\u2028", "paragraf ayırıcı": "\u2029",
                   "özel kullanım": "\ue000", "atanmamış": "\uffff", "yarım çift": "\udcff", "dolgu": "\u3164",
                   "alan ayırıcı": "\u00b7"}
        for kind, ch in samples.items():
            self.assertEqual(inbox.clean(f"a{ch}b"), "a?b", kind)
            self.assertFalse(inbox.usable(f"a{ch}b.md"), kind)
        # a letter handed over as letter + mark shows: it stays, and the name is usable
        self.assertEqual(inbox.clean("Su\u0308rec\u0327.md"), "Su\u0308rec\u0327.md")
        self.assertEqual(inbox.clean("q\u0301x"), "q?x")          # a mark that composes with no letter is masked

    def test_a_name_that_could_not_be_typed_back_is_reported_and_not_read(self):
        self.root.put("teslim-1/belge.md", INTERNAL)
        odd = {"a\u2063b.md": (INTERNAL + "görünmez\n", 1)}
        if os.sep == "/":      # elsewhere a backslash is the folder separator, not a character of the name
            odd["a\\b.md"] = (INTERNAL + "ters\n", 2)
        for name, (content, _code) in odd.items():
            self.root.put(f"teslim-1/{name}", content)
        try:                   # a blank at the end of a folder name in the middle of the path
            self.root.put("teslim-1/alt /c.md", INTERNAL + "boşluk\n")
            odd["alt /c.md"] = (INTERNAL + "boşluk\n", 1)
        except OSError:
            pass
        code, text = self.root.run("check", "teslim-1")
        self.assertEqual(code, 1)
        self.assertIn("paket · 1 belge · geçen 1 · geçmeyen 0", text)
        self.assertEqual(text.count("ad kullanılamıyor ("), len(odd))
        self.assertNotIn("\u2063", text)
        for name, (content, verify_code) in odd.items():
            code, text = self.root.run("find", sha(content))
            self.assertEqual(code, 1, name)
            self.assertTrue(text.startswith("RET · bulunan dosyanın adı kullanılamıyor"), text)
            self.assertNotIn("BULUNDU", text)
            code, text = self.root.run("verify", f"in/teslim-1/{name}", sha(content))
            self.assertEqual(code, verify_code, name)
            self.assertNotIn("TUTTU", text)

    def test_a_package_name_with_a_blank_at_either_end_is_not_a_package(self):
        made = []
        for name in ("paket ", " paket"):
            try:
                self.root.put(f"{name}/belge.md", INTERNAL)
                made.append(name)
            except OSError:
                pass
        if not made:
            self.skipTest("bu dosya sistemi ucunda boşluk olan ad kabul etmiyor")
        code, text = self.root.run("list")
        self.assertEqual(code, 1)
        self.assertEqual(text.count("AD KULLANILAMIYOR · "), len(made))
        self.assertNotIn("YENİ", text)
        for name in made:
            code, text = self.root.run("check", name)
            self.assertEqual(code, 1, name)
            self.assertTrue(text.startswith("RET · paket adı kullanılamıyor"), text)

    def test_a_space_a_tab_and_a_no_break_space_are_one_and_the_same_blank(self):
        nbsp = chr(0xa0)
        lines = {
            "a.md": ("Sınıf: Internal\tUse", "Internal"),
            "b.md": ("Sınıf\t: Internal", "Internal"),
            "c.md": ("Sınıf:" + nbsp + "Internal" + nbsp + "Use\tOnly", "Internal"),
            "d.md": ("Classification" + nbsp + ":\tPublic\t", "Public"),
            "e.md": ("Sınıf: Internal  Use", "uygun değil"),          # two blanks are not one
            "f.md": ("Sınıf: Internal\t Use", "uygun değil"),
            "g.md": ("Sınıf: Internal" + nbsp + "\tUse Only", "uygun değil"),
        }
        for name, (first, _wanted) in lines.items():
            self.root.put(f"teslim-1/{name}", first + "\nmetin\n")
        text = self.root.run("check", "teslim-1")[1]
        for name, (_first, wanted) in lines.items():
            row = next(line for line in text.splitlines() if line.startswith(f"dosya · {name} · "))
            self.assertTrue(row.endswith(f"sınıf: {wanted}"), row)
        # the body is read the same way: an allowed value with a tab in it is allowed, a label with a tab before
        # its colon is a label
        self.root.put("teslim-2/a.md", "Sınıf: Internal\nSınıf: Internal\tUse Only\n")
        self.root.put("teslim-3/a.md", "Sınıf: Internal\nSınıf\t: Taslak\n")
        self.assertEqual(self.root.run("scan", "teslim-2")[0], 0)
        code, text = self.root.run("scan", "teslim-3")
        self.assertEqual(code, 1)
        self.assertIn("sınıf etiketli satır 1", text)

    def test_only_the_listed_marks_are_taken_off_the_ends_of_a_value(self):
        taken_off = ".,;*_`<>!()[]-"
        marks = [chr(code) for code in range(0x21, 0x7f) if not chr(code).isalnum()]
        for at, mark in enumerate(marks):
            self.root.put(f"teslim-1/s{at:02d}.md", f"Sınıf: Internal{mark}\nmetin\n")
        for at, mark in enumerate(taken_off):
            self.root.put(f"teslim-1/b{at:02d}.md", f"Sınıf: {mark}Internal{mark}\nmetin\n")
        text = self.root.run("check", "teslim-1")[1]
        rows = {line.split(" · ")[1]: line for line in text.splitlines() if line.startswith("dosya · ")}
        for at, mark in enumerate(marks):
            # `|` ends the field, so the value before it is whole; every other mark outside the list stays in the value
            wanted = "Internal" if mark in taken_off or mark == "|" else "uygun değil"
            self.assertTrue(rows[f"s{at:02d}.md"].endswith(f"sınıf: {wanted}"), (mark, rows[f"s{at:02d}.md"]))
        for at, mark in enumerate(taken_off):
            self.assertTrue(rows[f"b{at:02d}.md"].endswith("sınıf: Internal"), (mark, rows[f"b{at:02d}.md"]))

    def test_a_record_entry_is_one_line_and_its_fields_are_compared_exactly(self):
        names = ["p1", "p2", "p3", "p4", "p5", "p6"]
        for name in names:
            self.root.put(f"{name}/belge.md", INTERNAL + name + "\n")
        mark = {name: self.fingerprint(name) for name in names}
        unit, nbsp, nel, line_sep = chr(0x1f), chr(0xa0), chr(0x85), chr(0x2028)
        record = self.root.records / "lanes" / "plan.md"
        record.write_bytes("".join([
            f"plan: · gelen · t ·   p1   ·   {mark['p1']}   · 1 belge: 1 geçti\r\n",        # ordinary spaces, CRLF
            f"plan: · gelen · t · {unit}p2{unit} · {mark['p2']} · 1 belge: 1 geçti\n",        # a control character
            f"plan: · gelen · t ·\tp3 · {mark['p3']} · 1 belge: 1 geçti\n",                  # a tab
            f"plan: · gelen · t · {nbsp}p4 · {mark['p4']} · 1 belge: 1 geçti\n",              # a no-break space
            f"plan: · gelen · t · p5 · {mark['p5']}{nel} · 1 belge: 1 geçti\n",               # after the value
            f"not: {line_sep}plan: · gelen · t · p6 · {mark['p6']} · 1 belge: 1 geçti\n",     # no new line begins here
        ]).encode("utf-8"))
        text = self.root.run("list")[1]
        self.assertIn("GÖRÜLDÜ · p1 · ", text)
        for name in names[1:]:
            self.assertIn(f"YENİ · {name} · ", text)

    def test_a_record_entry_ends_at_a_line_feed_and_one_carriage_return_before_it_is_dropped(self):
        names = ["q1", "q2", "q3", "q4", "q5"]
        for name in names:
            self.root.put(f"{name}/belge.md", INTERNAL + name + "\n")
        mark = {name: self.fingerprint(name) for name in names}
        record = self.root.records / "lanes" / "plan.md"
        record.write_bytes("".join([
            f"plan: · gelen · t · q1 · {mark['q1']}\r\n",          # one carriage return before the line feed
            f"plan: · gelen · t · q2 · {mark['q2']}\r\r\n",       # two: the second one belongs to the value
            f"plan: · gelen · t · q3 · {mark['q3']}\n",
            f"plan: · gelen · t · q4 · {mark['q4']} · 1 belge\r\n",
            f"plan: · gelen · t · q5 · {mark['q5']}",               # no line feed after it: no entry
        ]).encode("utf-8"))
        text = self.root.run("list")[1]
        for name in ("q1", "q3", "q4"):
            self.assertIn(f"GÖRÜLDÜ · {name} · ", text)
        for name in ("q2", "q5"):
            self.assertIn(f"YENİ · {name} · ", text)
        record.write_bytes(f"plan: · gelen · t · q5 · {mark['q5']}\r".encode("utf-8"))   # a carriage return alone ends nothing
        self.assertIn("YENİ · q5 · ", self.root.run("list")[1])

    def test_a_root_that_cannot_exist_is_a_configuration_error(self):
        long_root = "/tmp/" + "a" * 300 + "/exchange"
        self.root.paths.write_text(f"{self.root.records}\n{self.root.base / 'private'}\n{long_root}\n", encoding="utf-8")
        for argv in (("list",), ("check", "teslim-1"), ("scan", "teslim-1"), ("find", "0" * 64),
                     ("verify", "in/teslim-1/belge.md", "0" * 64)):
            code, text = self.root.run(*argv)
            self.assertEqual(code, 2, argv)
            self.assertTrue(text.startswith("AYAR · gelen klasörü yok"), text)
        long_records = "/tmp/" + "b" * 300 + "/records"
        self.root.paths.write_text(f"{long_records}\n{self.root.base / 'private'}\n{self.root.exchange}\n", encoding="utf-8")
        self.root.put("teslim-1/belge.md", INTERNAL)
        commands = (("list",), ("check", "teslim-1"), ("scan", "teslim-1"), ("find", sha(INTERNAL)),
                    ("verify", "in/teslim-1/belge.md", sha(INTERNAL)))
        for argv in commands:      # every command, not only the one that reads the record
            code, text = self.root.run(*argv)
            self.assertEqual(code, 2, argv)
            self.assertTrue(text.startswith("AYAR · kayıt klasörü yok"), text)
        missing = self.root.base / "yok-kayit"
        self.root.paths.write_text(f"{missing}\n{self.root.base / 'private'}\n{self.root.exchange}\n", encoding="utf-8")
        for argv in commands:
            code, text = self.root.run(*argv)
            self.assertEqual(code, 2, argv)
            self.assertTrue(text.startswith("AYAR · kayıt klasörü yok"), text)

    def test_the_settings_file_is_split_at_line_feeds_only(self):
        odd = self.root.base / ("kok" + chr(0x2028) + "x")
        try:
            (odd / "in").mkdir(parents=True)
        except OSError:
            self.skipTest("bu dosya sistemi bu adı kabul etmiyor")
        (odd / "in" / "p1").mkdir()
        (odd / "in" / "p1" / "belge.md").write_text(INTERNAL, encoding="utf-8")
        self.root.paths.write_text(f"{self.root.records}\n{self.root.base / 'private'}\n{odd}\n", encoding="utf-8")
        code, text = self.root.run("list")
        self.assertEqual(code, 0, text)
        self.assertIn("YENİ · p1 · ", text)

    def test_verify_says_a_file_that_cannot_be_read_was_not_read(self):
        target = self.root.put("teslim-1/belge.md", INTERNAL)
        real = inbox.measured
        with unittest.mock.patch.object(inbox, "measured", lambda path: (None, None, -1)):
            code, text = self.root.run("verify", "in/teslim-1/belge.md", sha(INTERNAL))
        self.assertEqual(code, 1)
        self.assertTrue(text.startswith("RET · dosya okunamadı"), text)
        self.assertNotIn("UYMUYOR", text)
        self.assertEqual(real(inbox.Under(str(self.root.exchange), "in/teslim-1/belge.md"))[0], sha(INTERNAL))
        self.assertTrue(target.exists())

    def test_a_package_over_the_file_cap_is_not_read_but_for_the_eight_bytes_of_a_leftover_name(self):
        for at in range(inbox.MAX_FILES):
            self.root.put(f"cok/f{at:03d}.md", INTERNAL)
        self.root.put("cok/._rapor.md", INTERNAL)      # an ordinary text under a leftover's name
        opened = []
        real = inbox.read_regular

        def spy(path, limit):
            opened.append((str(path).rsplit("/", 1)[-1], limit))
            return real(path, limit)

        with unittest.mock.patch.object(inbox, "read_regular", spy), \
                unittest.mock.patch.object(inbox, "measured", side_effect=AssertionError("no file is measured")):
            code, text = self.root.run("check", "cok")
        self.assertEqual(code, 1)
        self.assertIn("sınır · 500 dosyadan çok; paket okunmadı", text)
        self.assertEqual(opened, [("._rapor.md", inbox.NOISE_BYTES - 1)])

    def test_the_two_folders_are_spelled_in_and_own_exactly(self):
        content = INTERNAL + "own altında\n"
        (self.root.exchange / "own" / "mvp-1").mkdir()
        (self.root.exchange / "own" / "mvp-1" / "ek.md").write_text(content, encoding="utf-8")
        self.assertEqual(self.root.run("check", "own/mvp-1")[0], 0)
        os.rename(self.root.exchange / "own", self.root.exchange / "Own")
        code, text = self.root.run("check", "own/mvp-1")
        self.assertEqual(code, 1)
        self.assertTrue(text.startswith("RET · değişim kökünde `own/` klasörü yok"), text)
        code, text = self.root.run("find", sha(content))
        self.assertEqual(code, 1)
        self.assertTrue(text.startswith("BULUNAMADI"), text)
        os.rename(self.root.exchange / "in", self.root.exchange / "In")
        for argv in (("list",), ("check", "teslim-1"), ("scan", "teslim-1"), ("find", sha(content)),
                     ("verify", "in/teslim-1/belge.md", sha(content))):
            code, text = self.root.run(*argv)
            self.assertEqual(code, 2, argv)
            self.assertTrue(text.startswith("AYAR · gelen klasörü yok"), text)

    def test_find_alone_hashes_a_file_under_a_package_name_that_cannot_be_used(self):
        # the stated exception: `find` has to hash a file to know it; it never hands such a name back as found
        content = INTERNAL + "adı kullanılamayan paketin içinde\n"
        self.root.put("teslim#1/belge.md", content)
        code, text = self.root.run("find", sha(content))
        self.assertEqual(code, 1)
        self.assertTrue(text.startswith("RET · bulunan dosyanın adı kullanılamıyor: in/teslim?1/belge.md"), text)
        self.assertNotIn("BULUNDU", text)
        self.assertNotIn("yol:", text)
        for command in ("check", "scan"):      # the two that would read it refuse the name before anything is opened
            code, text = self.root.run(command, "teslim#1")
            self.assertEqual(code, 1, command)
            self.assertTrue(text.startswith("RET · paket adı kullanılamıyor"), text)
        code, text = self.root.run("verify", "in/teslim#1/belge.md", sha(content))
        self.assertEqual(code, 1)
        self.assertTrue(text.startswith("RET · yol kullanılamıyor"), text)

    def test_find_prints_no_path_that_could_not_be_printed_exactly(self):
        for folder in (self.token(), "kok\u200bx"):
            root = Root(os.path.join(self._tmp.name, "ust", folder))
            root.put("teslim-1/belge.md", INTERNAL)
            code, text = root.run("find", sha(INTERNAL))
            self.assertEqual(code, 1, folder)
            self.assertTrue(text.startswith("RET · değişim kökünün yolu aynen yazdırılamıyor"), text)
            for hidden in (self.token(), "\u200b", "yol:", "BULUNDU"):
                self.assertNotIn(hidden, text)

    def test_a_mistyped_argument_is_never_repeated(self):
        self.good_package()
        token = self.token()
        for argv in (["check", "teslim-1", token], ["yanlis", token], ["check", "teslim-1", "--bilinmeyen=" + token],
                     [token]):
            code, text = self.root.run(*argv)
            self.assertEqual(code, 2, argv)
            self.assertTrue(text.startswith("KULLANIM · komut ya da argüman okunamadı"), text)
            self.assertNotIn(token, text)
        done = subprocess.run([sys.executable, str(TOOL), "--paths", str(self.root.paths), "check", "teslim-1", token],
                              capture_output=True, text=True, encoding="utf-8", timeout=60)
        self.assertEqual(done.returncode, 2)
        self.assertNotIn(token, done.stdout + done.stderr)

    def test_a_reader_that_went_away_is_not_a_crash(self):
        if os.name == "nt":
            self.skipTest("kapalı boru bu sistemde başka türlü bildirilir")
        self.good_package()
        for flags in ([], ["-u"]):
            for argv in (["list"], ["check", "teslim-1"], ["scan", "teslim-1"],
                         ["verify", "in/teslim-1/plan_v0.1.md", sha(PUBLIC)], ["find", sha(PUBLIC)],
                         ["--help"], ["list", "-h"]):
                read_end, write_end = os.pipe()
                os.close(read_end)
                try:
                    done = subprocess.run([sys.executable, *flags, str(TOOL), "--paths", str(self.root.paths), *argv],
                                          stdout=write_end, stderr=subprocess.PIPE, text=True, encoding="utf-8",
                                          timeout=60)
                finally:
                    os.close(write_end)
                self.assertEqual((done.returncode, done.stderr), (1, ""), (flags, argv))

    def test_a_stream_that_cannot_take_the_output_is_not_a_crash(self):
        self.good_package()

        class Full:
            encoding = "utf-8"

            def write(self, text):
                raise OSError(28, "No space left on device")

            def flush(self):
                raise OSError(28, "No space left on device")

            def fileno(self):
                raise ValueError("no descriptor")

        real = sys.stdout
        sys.stdout = Full()
        try:
            code = inbox.run(["--paths", str(self.root.paths), "list"])
        finally:
            sys.stdout = real
        self.assertEqual(code, 1)

    def test_a_run_without_an_output_stream_keeps_its_code(self):
        if os.name == "nt":
            self.skipTest("bu sistemde çıktı tanıtıcısı böyle kapatılamıyor")
        self.good_package()
        for argv, wanted in ((["list"], 0), (["check", "yok"], 1), (["find", "zz"], 2)):
            done = subprocess.run([sys.executable, str(TOOL), "--paths", str(self.root.paths), *argv],
                                  preexec_fn=lambda: os.close(1), stderr=subprocess.PIPE, text=True, encoding="utf-8",
                                  timeout=60)
            self.assertEqual((done.returncode, done.stderr), (wanted, ""), argv)

    def test_a_name_cut_short_shows_no_secret_either(self):
        key = "AK" + "IA" + "QWERTYUIOPASDFGH"
        long_name = "x-" * 10 + key + "ZZZZ" + "-" * 60        # cut at 40 characters, it ends with the key
        odd_name = "x-" * 20 + key + "ZZZZ" + " "              # cut at 60, the same
        made = []
        for name in (long_name, odd_name):
            # the whole name does not have the shape, the piece that would be printed has
            self.assertFalse(inbox.detectors().scan_line("belge.md", 0, name))
            try:
                self.root.put(f"{name}/belge.md", INTERNAL)
                made.append(name)
            except OSError:
                pass
        self.assertTrue(inbox.detectors().scan_line("belge.md", 0, long_name[:40]))
        self.assertTrue(inbox.detectors().scan_line("belge.md", 0, odd_name[:60]))
        if not made:
            self.skipTest("bu dosya sistemi bu adları kabul etmiyor")
        # a name whose secret lies across the cut: the piece alone shows no shape, and half a secret is not printed
        across = "x-" * 25 + key + "-" * 20       # a name with a secret is cut at 60 characters
        self.assertTrue(inbox.detectors().scan_line("belge.md", 0, across))
        self.assertFalse(inbox.detectors().scan_line("belge.md", 0, across[:60]))
        try:
            self.root.put(f"{across}/belge.md", INTERNAL)
            made.append(across)
        except OSError:
            pass
        code, text = self.root.run("list")
        self.assertEqual(code, 1)
        self.assertNotIn(key, text)
        self.assertNotIn(key[:8], text)
        self.assertEqual(text.count("(ad gizlendi: sır biçimi taşıyor)"), len(made))

    def test_nothing_about_a_document_is_asked_of_its_path(self):
        self.good_package()
        pkg = inbox.Package(str(self.root.inbox), "teslim-1")       # the listing; from here on only opened files count
        real = (os.stat, os.lstat)

        def refuse(*args, **kwargs):
            raise AssertionError("bir yol soruldu")

        os.stat = os.lstat = refuse
        try:
            rows, _problems, _has_list = inbox.checked(pkg)
        finally:
            os.stat, os.lstat = real
        self.assertEqual({row[0]: row[1] for row in rows if not row[5]},
                         {"surec_v0.1.md": len(INTERNAL.encode("utf-8")), "plan_v0.1.md": len(PUBLIC.encode("utf-8"))})

    def test_find_hands_back_a_copy_whose_name_can_be_used(self):
        self.root.put("teslim-1/S\u00fcre\u00e7 \u00b7 v1.md", INTERNAL)      # found first, cannot be typed back
        self.root.put("teslim-2/belge.md", INTERNAL)
        code, text = self.root.run("find", sha(INTERNAL))
        self.assertEqual(code, 0, text)
        self.assertTrue(text.startswith("BULUNDU · in/teslim-2/belge.md\n"), text)

    def test_a_name_holds_only_the_listed_characters(self):
        good = ("Surec plani (v2) + ek, A&B'nin notu_1-2.md", "alt/Kagit.md", ".gizli-degil")
        bad = ("a:b.md", "a*b.md", "a?b.md", "a#b.md", "a=b.md", "a;b.md", "a\\b.md", "a\tb.md", "a\u00a0b.md",
               "caf\u00e9.md", "k\u03a9.md", "\uff41.md", "x\u0301.md", "a\u034fb.md", "a\ufe0fb.md", "a\u20ddb.md",
               "a\u00b7b.md", "a\uff65b.md", "a|b.md", "alt//b.md", "alt /b.md", " b.md", "b.md ", "a\u212a.md",
               "\u212a ", "S\u00fcre\u00e7.md", "su\u0308rec\u0327.md", "K\u00e2\u011f\u0131t.md")
        for name in good:
            self.assertTrue(inbox.usable(name), ascii(name))
            self.assertEqual(inbox.shown(name), name)       # printed as it stands on the disk
        for name in bad:
            self.assertFalse(inbox.usable(name), ascii(name))
            self.assertTrue(set(inbox.shown(name)) <= inbox.NAME_ALLOWED | {"/", "?"}, ascii(name))
        # a character that only composes to a listed one is masked, not printed as the listed one
        self.assertEqual((inbox.shown("a\u212a.md"), inbox.shown("\u212a ")), ("a?.md", "? "))
        self.root.put("teslim-1/belge.md", INTERNAL)
        self.root.put("teslim-1/a=b.md", INTERNAL + "eşittir\n")
        code, text = self.root.run("check", "teslim-1")
        self.assertEqual(code, 1)
        self.assertIn("dosya · a?b.md · ad kullanılamıyor (izinli olmayan karakter, uçta boşluk ya da sır biçimi): okunmadı", text)
        self.assertEqual(self.root.run("find", sha(INTERNAL + "eşittir\n"))[0], 1)

    def test_a_name_shows_no_secret_in_a_folder_name_or_once_it_is_masked(self):
        value = "Abcd" + "1234" + "xyz9"
        folder = "tok" + "en=" + value                    # a folder name with the shape of a secret
        masked = "tok" + "en=" + "\x1c" + value[:10]       # no such shape as it stands; it has one once the control is masked
        scan = inbox.detectors().scan_line
        self.assertTrue(scan("belge.md", 0, folder))
        self.assertFalse(scan("belge.md", 0, f"{folder}/a.md"))      # ... which the path as a whole does not show
        self.assertFalse(scan("belge.md", 0, masked))
        self.assertTrue(scan("belge.md", 0, inbox.clean(masked)))
        for name in (f"{folder}/a.md", f"in/p/{folder}/a.md"):
            self.assertEqual(inbox.shown(name), "(ad gizlendi: sır biçimi taşıyor)", ascii(name))
            self.assertFalse(inbox.usable(name), ascii(name))
        for name in (masked, f"alt/{masked}"):       # a name is masked down to the listed characters: no shape is left
            self.assertFalse(scan("belge.md", 0, inbox.shown(name)), ascii(name))
            self.assertFalse(inbox.usable(name), ascii(name))
        self.assertFalse(inbox.printable(f"/tmp/{folder}/kok/in/p/a.md"))
        self.assertFalse(inbox.printable(f"/tmp/{masked}/kok"))
        self.root.put(f"p/{folder}/a.md", INTERNAL)
        self.root.put("p/belge.md", PUBLIC)
        for argv in (["check", "p"], ["scan", "p"], ["find", sha(INTERNAL)], ["verify", f"in/p/{folder}/a.md", sha(INTERNAL)]):
            code, text = self.root.run(*argv)
            self.assertEqual(code, 1, argv)
            self.assertNotIn(value, text, argv)
        # the same folder name above the exchange root
        root = Root(os.path.join(self._tmp.name, "ust", folder, "kok"))
        root.put("teslim-1/belge.md", INTERNAL)
        code, text = root.run("find", sha(INTERNAL))
        self.assertEqual(code, 1)
        self.assertNotIn(value, text)
        self.assertTrue(text.startswith("RET · değişim kökünün yolu aynen yazdırılamıyor"), text)

    def test_a_name_is_asked_for_a_secret_as_it_would_be_printed_too(self):
        class Marked:      # a detector that takes a "?" for part of a value, as a class of printable characters would
            @staticmethod
            def scan_line(path, number, text):
                return [type("Bulgu", (), {"kind": "sahte-anahtar"})] if "x?y" in text else []

        real = inbox.detectors
        inbox.detectors = lambda: Marked
        self.addCleanup(setattr, inbox, "detectors", real)
        self.assertEqual(inbox.shown("ax\u00e9yb.md"), "(ad gizlendi: sır biçimi taşıyor)")      # printed, it would read ax?yb.md
        self.assertEqual(inbox.shown("ax\u00e9zb.md"), "ax?zb.md")

    def test_the_store_folder_swapped_for_a_link_is_not_followed(self):
        self.can_walk()
        self.root.put("teslim-1/belge.md", INTERNAL)
        pkg = inbox.Package(str(self.root.inbox), "teslim-1")       # the listing
        outside = self.root.base / "disarida-in"
        (outside / "teslim-1").mkdir(parents=True)
        (outside / "teslim-1" / "belge.md").write_text(self.OUTSIDE, encoding="utf-8")
        os.rename(self.root.inbox, self.root.base / "eski-in")
        self.link(outside, self.root.inbox)
        rows, _problems, _has_list = inbox.checked(pkg)
        self.assertEqual([row[:4] for row in rows], [("belge.md", -1, None, "okunamadı")])
        code, text = self.root.run("find", sha(self.OUTSIDE))      # and a command that starts now refuses the setup
        self.assertEqual((code, text.startswith("AYAR · gelen klasörü yok")), (2, True), text)

    def test_what_is_read_while_listing_is_opened_from_the_root_down(self):
        self.good_package()
        self.root.put("teslim-1/.DS_Store", DS_STORE)
        self.root.put(".DS_Store", DS_STORE)
        asked = []
        real = inbox.is_noise
        inbox.is_noise = lambda path, name: asked.append(path) or real(path, name)
        self.addCleanup(setattr, inbox, "is_noise", real)
        for argv in (["list"], ["check", "teslim-1"], ["find", sha(PUBLIC)]):
            self.assertEqual(self.root.run(*argv)[0], 0, argv)
        self.assertGreaterEqual(len(asked), 4)
        root = os.path.realpath(self.root.exchange)
        for path in asked:
            self.assertIsInstance(path, inbox.Under)
            self.assertEqual((os.path.realpath(path.folder), path.inside.split("/")[0]), (root, "in"), path)

    def test_help_ends_zero_with_no_stream_to_write_to(self):
        if os.name == "nt":
            self.skipTest("bu sistemde çıktı tanıtıcıları böyle kapatılamıyor")
        self.good_package()

        def no_streams():
            os.close(1)
            os.close(2)

        for argv, wanted in ((["--help"], 0), (["list", "-h"], 0), (["list"], 0), (["find", "zz"], 2)):
            done = subprocess.run([sys.executable, str(TOOL), "--paths", str(self.root.paths), *argv],
                                  preexec_fn=no_streams, timeout=60)
            self.assertEqual(done.returncode, wanted, argv)

    def test_a_listed_link_is_reported_once_and_not_as_missing(self):
        outside = self.root.base / "disarida.md"
        outside.write_text(INTERNAL, encoding="utf-8")
        self.root.put("teslim-1/belge.md", INTERNAL)
        self.link(outside, self.root.inbox / "teslim-1" / "bag.md")
        self.root.put("teslim-1/MANIFEST_SHA256.txt", f"{sha(INTERNAL)}  belge.md\n{sha(INTERNAL)}  bag.md\n")
        code, text = self.root.run("check", "teslim-1")
        self.assertEqual(code, 1)
        self.assertEqual([row for row in text.splitlines() if "bag.md" in row], ["dosya · bag.md · bağlantı: izlenmedi"])
        self.assertNotIn("eksik", text)

    def test_a_leftover_under_a_name_that_cannot_be_used_is_reported_not_skipped(self):
        key = "AK" + "IA" + "QWERTYUIOPASDFGH"
        self.root.put("teslim-1/belge.md", INTERNAL)
        self.root.put(f"teslim-1/._{key}", APPLE_DOUBLE)
        self.root.put("teslim-1/._a=b", APPLE_DOUBLE)
        self.root.put("teslim-1/._plan", APPLE_DOUBLE)              # a leftover under an ordinary name: skipped
        asked = []
        real = inbox.is_noise
        inbox.is_noise = lambda path, name: asked.append(name) or real(path, name)
        self.addCleanup(setattr, inbox, "is_noise", real)
        code, text = self.root.run("check", "teslim-1")
        self.assertEqual(code, 1)
        self.assertEqual(asked, ["._plan"])                          # not one byte of the other two is read
        self.assertEqual(text.count("ad kullanılamıyor ("), 2)
        self.assertIn("not · 1 işletim sistemi dosyası", text)
        self.assertNotIn(key, text)

    def test_the_kind_of_a_package_is_asked_from_the_root_down(self):
        self.can_walk()
        self.root.put("teslim-1/belge.md", INTERNAL)
        outside = self.root.base / "disarida-in"
        (outside / "teslim-1").mkdir(parents=True)
        os.rename(self.root.inbox, self.root.base / "eski-in")
        self.link(outside, self.root.inbox)
        with self.assertRaises(OSError):
            inbox.Package(str(self.root.inbox), "teslim-1")

    def test_a_pipe_in_the_place_of_a_settings_file_does_not_hang_the_tool(self):
        if not hasattr(os, "mkfifo"):
            self.skipTest("bu sistemde adlandırılmış boru yok")
        pipe = self.root.base / "boru-ayar"
        os.mkfifo(pipe)
        done = subprocess.run([sys.executable, str(TOOL), "--paths", str(pipe), "list"], capture_output=True, text=True,
                              encoding="utf-8", timeout=30)
        self.assertEqual((done.returncode, done.stdout.startswith("AYAR · ayar dosyası okunamadı")), (2, True), done.stdout)
        self.good_package()
        os.mkfifo(self.root.records / "lanes" / "plan.md")
        done = subprocess.run([sys.executable, str(TOOL), "--paths", str(self.root.paths), "list"], capture_output=True,
                              text=True, encoding="utf-8", timeout=30)
        self.assertEqual(done.returncode, 0, done.stdout + done.stderr)
        self.assertIn("YENİ · teslim-1", done.stdout)

    def test_a_name_is_asked_for_exactly_as_the_disk_spells_it(self):
        # where the file system also answers to another spelling (another case, a character that composes to a
        # letter), that spelling names nothing: the disk's own name is what is checked
        self.good_package()
        self.root.put("\u212aelvin-paket/belge.md", INTERNAL)
        self.root.put("teslim-1/\u212aey.md", INTERNAL + "kelvin\n")
        for name in ("TESLIM-1", "Teslim-1", "Kelvin-paket"):
            self.assertEqual(self.root.run("check", name), (1, "RET · bu adda paket yok\n"), name)
            self.assertEqual(self.root.run("scan", name), (1, "RET · bu adda paket yok\n"), name)
        for path, content in (("in/TESLIM-1/surec_v0.1.md", INTERNAL), ("in/teslim-1/SUREC_V0.1.MD", INTERNAL),
                              ("in/teslim-1/Key.md", INTERNAL + "kelvin\n")):
            self.assertEqual(self.root.run("verify", path, sha(content)), (1, "RET · dosya bulunamadı\n"), path)
        code, text = self.root.run("verify", "in/teslim-1/surec_v0.1.md", sha(INTERNAL))
        self.assertEqual((code, text), (0, "TUTTU · in/teslim-1/surec_v0.1.md\n"))
        code, text = self.root.run("list")
        self.assertIn("AD KULLANILAMIYOR · ?elvin-paket · ", text)

    def test_nothing_is_opened_under_a_package_name_that_cannot_be_used(self):
        self.root.put("\u212aapp/._a", APPLE_DOUBLE)
        self.root.put("\u212aapp/belge.md", INTERNAL)
        self.root.put("a=b/belge.md", INTERNAL)
        self.root.put("._a=b", APPLE_DOUBLE)              # a leftover right under in/, under a name that cannot be used
        opened = []
        real = inbox.open_nofollow
        inbox.open_nofollow = lambda path: opened.append(str(path)) or real(path)
        self.addCleanup(setattr, inbox, "open_nofollow", real)
        code, text = self.root.run("list")
        self.assertEqual(code, 1)
        self.assertEqual(text.count("AD KULLANILAMIYOR · "), 3)
        self.assertEqual(opened, [])

    def test_a_secret_is_also_looked_for_in_the_composed_text(self):
        key = "AK" + "IA" + "QWERTYUIOPASDFGH"
        written = key + "U\u0308"                        # as written no shape; composed, the key ends where the letter begins
        scan = inbox.detectors().scan_line
        self.assertFalse(scan("belge.md", 0, written))
        self.assertTrue(scan("belge.md", 0, unicodedata.normalize("NFC", written)))
        self.assertTrue(inbox.shaped(written))
        self.assertFalse(inbox.printable(f"/tmp/{written}/kok/in/p/a.md"))
        self.root.put(f"{written}/belge.md", INTERNAL)
        (self.root.records / "lanes" / "plan.md").write_text(
            "plan: · gelen · 2026-12-02 10:00 · (ad gizlendi: sır biçimi taşıyor) · 000000000000 · 1 belge: 1 geçti\n",
            encoding="utf-8")
        code, text = self.root.run("list")
        self.assertEqual((code, text.count("AD KULLANILAMIYOR · "), "GÖRÜLDÜ" in text), (1, 1, False), text)
        self.assertNotIn(key, text)

    def test_a_document_is_opened_once_for_its_hash_and_its_class_line(self):
        self.good_package()
        opened = []
        real = inbox.open_nofollow
        inbox.open_nofollow = lambda path: opened.append(os.path.basename(path)) or real(path)
        self.addCleanup(setattr, inbox, "open_nofollow", real)
        self.assertEqual(self.root.run("check", "teslim-1")[0], 0)
        self.assertEqual((opened.count("surec_v0.1.md"), opened.count("plan_v0.1.md")), (1, 1))

    def test_a_folder_swapped_for_a_link_after_the_listing_is_not_followed(self):
        self.can_walk()
        self.root.put("teslim-1/alt/belge.md", INTERNAL)
        pkg = inbox.Package(str(self.root.inbox), "teslim-1")       # the listing
        self.swap(self.root.inbox / "teslim-1" / "alt")
        rows, _problems, _has_list = inbox.checked(pkg)
        self.assertEqual([row[:5] for row in rows], [("alt/belge.md", -1, None, "okunamadı", "okunmadı")])
        self.assertIsNone(inbox.read_regular(pkg.full("alt/belge.md"), 10))
        # a path that is only a string is followed: what refuses the link is the walk down from the store folder
        self.assertIsNotNone(inbox.read_regular(os.path.join(pkg.base, "alt", "belge.md"), 10))

    def test_a_package_folder_swapped_for_a_link_is_not_followed(self):
        self.can_walk()
        self.root.put("teslim-1/belge.md", INTERNAL)
        pkg = inbox.Package(str(self.root.inbox), "teslim-1")
        self.swap(self.root.inbox / "teslim-1")
        rows, _problems, _has_list = inbox.checked(pkg)
        self.assertEqual([row[:4] for row in rows], [("belge.md", -1, None, "okunamadı")])

    def test_verify_does_not_follow_a_folder_swapped_after_its_look(self):
        self.can_walk()
        self.root.put("teslim-1/alt/belge.md", INTERNAL)
        real = inbox.resolve_inside

        def look_then_swap(root, relative):
            full = real(root, relative)
            self.swap(self.root.inbox / "teslim-1" / "alt")
            return full

        inbox.resolve_inside = look_then_swap
        self.addCleanup(setattr, inbox, "resolve_inside", real)
        code, text = self.root.run("verify", "in/teslim-1/alt/belge.md", sha(self.OUTSIDE))
        self.assertEqual(code, 1)
        self.assertNotIn("TUTTU", text)

    def test_find_does_not_follow_a_folder_swapped_after_the_listing(self):
        self.can_walk()
        self.root.put("teslim-1/alt/belge.md", INTERNAL)
        real = inbox.walk
        done = []

        def list_then_swap(folder, cap=None):
            found = real(folder, cap)
            if not done:
                done.append(self.swap(self.root.inbox / "teslim-1" / "alt"))
            return found

        inbox.walk = list_then_swap
        self.addCleanup(setattr, inbox, "walk", real)
        code, text = self.root.run("find", sha(self.OUTSIDE))
        self.assertEqual(code, 1)
        self.assertIn("BULUNAMADI", text)

    def test_find_does_not_follow_the_store_folder_swapped_after_the_listing(self):
        self.can_walk()
        self.root.put("teslim-1/belge.md", INTERNAL)
        outside = self.root.base / "disarida-in"
        (outside / "teslim-1").mkdir(parents=True)
        (outside / "teslim-1" / "belge.md").write_text(self.OUTSIDE, encoding="utf-8")
        real = inbox.walk
        done = []

        def list_then_swap(folder, cap=None):
            found = real(folder, cap)
            if not done:
                os.rename(self.root.inbox, self.root.base / "eski-in")
                self.link(outside, self.root.inbox)
                done.append(True)
            return found

        inbox.walk = list_then_swap
        self.addCleanup(setattr, inbox, "walk", real)
        code, text = self.root.run("find", sha(self.OUTSIDE))
        self.assertEqual(code, 1)
        self.assertIn("BULUNAMADI", text)

    def test_a_folder_that_cannot_be_listed_ends_the_run_without_a_result(self):
        if os.name == "nt" or (hasattr(os, "geteuid") and os.geteuid() == 0):
            self.skipTest("bu kullanıcı her klasörü okur")
        self.good_package()
        os.chmod(self.root.inbox, 0)
        self.addCleanup(os.chmod, self.root.inbox, 0o755)
        self.assertEqual(self.root.run("list"), (1, "RET · dosya sistemi hatası: okuma yarıda kaldı, sonuç geçersiz\n"))

    def test_find_does_not_hash_a_file_over_the_byte_cap(self):
        self.good_package()
        old = inbox.MAX_BYTES
        inbox.MAX_BYTES = len(PUBLIC.encode("utf-8")) - 1
        self.addCleanup(setattr, inbox, "MAX_BYTES", old)
        code, text = self.root.run("find", sha(PUBLIC))
        self.assertEqual(code, 1)
        self.assertIn("BULUNAMADI", text)


class ReadOnlyTests(InboxCase):
    def test_no_command_changes_anything_on_disk(self):
        self.good_package()
        self.root.put("elle/belge.md", INTERNAL)
        self.root.put("bozuk/belge.md", "# etiketsiz\n")
        self.root.put("bozuk/MANIFEST.sha256", f"{'0' * 64}  belge.md\n")
        self.root.put("paket.zip", b"PK")
        (self.root.records / "lanes" / "plan.md").write_text("plan: · durum · 2026-12-01 10:00 · açıldı\n", encoding="utf-8")
        before = self.root.snapshot()
        digest = sha(INTERNAL)
        for argv in (["list"], ["check", "teslim-1"], ["check", "elle"], ["check", "bozuk"], ["check", "paket.zip"],
                     ["scan", "teslim-1"], ["scan", "bozuk"], ["verify", "in/elle/belge.md", digest],
                     ["verify", "in/yok.md", digest], ["find", digest], ["find", "0" * 64]):
            self.root.run(*argv)
        self.assertEqual(self.root.snapshot(), before)

    def test_the_command_line_returns_the_same_codes(self):
        self.good_package()
        base = [sys.executable, str(TOOL), "--paths", str(self.root.paths)]
        done = subprocess.run(base + ["list"], capture_output=True, text=True, encoding="utf-8", timeout=60)
        self.assertEqual(done.returncode, 0, done.stderr)
        self.assertIn("YENİ · teslim-1", done.stdout)
        self.assertEqual(subprocess.run(base + ["check", "yok"], capture_output=True, timeout=60).returncode, 1)
        self.assertEqual(subprocess.run(base + ["check", "../x"], capture_output=True, timeout=60).returncode, 2)
        self.assertEqual(subprocess.run(base + ["verify", "in/x", "zz"], capture_output=True, timeout=60).returncode, 2)
        self.assertEqual(subprocess.run(base + ["find", "zz"], capture_output=True, timeout=60).returncode, 2)
        done = subprocess.run(base + ["--help"], capture_output=True, text=True, encoding="utf-8", timeout=60)
        self.assertEqual(done.returncode, 0)
        for words in ("Çıkış kodu: 0 temiz", "önce parmak izi", "bu SHA-256'lı dosya"):
            self.assertIn(words, done.stdout)
        done = subprocess.run(base + ["verify", "--help"], capture_output=True, text=True, encoding="utf-8", timeout=60)
        self.assertIn("in/… ya da own/…", done.stdout)
        self.assertEqual(subprocess.run(base, capture_output=True, timeout=60).returncode, 2)
        self.assertEqual(subprocess.run(base + ["sil", "x"], capture_output=True, timeout=60).returncode, 2)


if __name__ == "__main__":
    unittest.main()
