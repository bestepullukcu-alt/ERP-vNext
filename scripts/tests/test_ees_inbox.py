"""Tests of the EES inbox tool (scripts/ees/inbox.py; rules in .ees/standards/inbox.md).

Every test builds its own fictional exchange root in a temporary folder; nothing a real unit delivered is used.
Secret-shaped values are assembled at run time so that this file itself carries none.
"""
import hashlib
import importlib.util
import io
import os
import subprocess
import sys
import tempfile
import unittest
from pathlib import Path

TOOL = Path(__file__).resolve().parents[1] / "ees" / "inbox.py"
spec = importlib.util.spec_from_file_location("ees_inbox", TOOL)
inbox = importlib.util.module_from_spec(spec)
spec.loader.exec_module(inbox)

INTERNAL = "Sınıf: Internal · Sürüm: 1\n# Kurgusal süreç\nAdım S-01 başvuruyu alır.\n"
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
        record.write_text(f"plan: · durum · 2026-12-01 10:00 · not · {mark}\n"
                          f"takım: · gelen · 2026-12-01 10:01 · teslim-1 · {mark}\n", encoding="utf-8")
        self.assertIn("YENİ · teslim-1", self.root.run("list")[1])
        record.write_text(f"plan: · gelen · 2026-12-01 10:05 · teslim-1 · {mark} · 2 belge: 2 geçti\n", encoding="utf-8")
        code, text = self.root.run("list")
        self.assertEqual(code, 0)
        self.assertIn(f"GÖRÜLDÜ · teslim-1 · 3 dosya · {mark}", text)
        self.assertIn("gelen kutusu: 0 yeni, 1 görüldü", text)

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
        self.root.put("teslim-1/.DS_Store", b"\x00\x01finder")
        self.root.put(".DS_Store", b"\x00\x01finder")
        self.root.put("teslim-1/.gizli/not.md", INTERNAL)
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
        self.assertEqual(len([line for line in text.splitlines() if line.startswith("YENİ")]), 1)
        self.assertIn("a?YENİ", text)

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
            self.assertIn(f"paket {name}: 2 belge · geçen 2 · geçmeyen 0", text)
            self.assertIn("liste: var", text.splitlines()[-1])

    def test_upper_case_hex_in_a_manifest_matches(self):
        self.root.put("teslim-1/belge.md", INTERNAL)
        self.root.put("teslim-1/MANIFEST_SHA256.txt", f"{sha(INTERNAL).upper()}  belge.md\n")
        self.assertEqual(self.root.run("check", "teslim-1")[0], 0)

    def test_a_mismatching_file_is_never_opened_for_its_class_line(self):
        self.root.put("teslim-1/surec.md", INTERNAL)
        self.root.put("teslim-1/plan.md", PUBLIC)
        self.root.manifest("teslim-1", ["surec.md", "plan.md"], wrong=("surec.md",))
        opened = []
        real = inbox.first_line_of
        inbox.first_line_of = lambda path: opened.append(os.path.basename(path)) or real(path)
        self.addCleanup(setattr, inbox, "first_line_of", real)
        code, text = self.root.run("check", "teslim-1")
        self.assertEqual(code, 1)
        self.assertRegex(text, r"(?m)^surec\.md · \d+ bayt · sha256 [0-9a-f]{64} · liste: uymuyor · sınıf: okunmadı$")
        self.assertEqual(opened, ["plan.md"])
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
        self.root.put("teslim-1/sonradan-eklenen.md", INTERNAL)
        opened = []
        real = inbox.first_line_of
        inbox.first_line_of = lambda path: opened.append(os.path.basename(path)) or real(path)
        self.addCleanup(setattr, inbox, "first_line_of", real)
        code, text = self.root.run("check", "teslim-1")
        self.assertEqual(code, 1)
        self.assertRegex(text, r"(?m)^sonradan-eklenen\.md · .* · liste: listede yok · sınıf: okunmadı$")
        self.assertNotIn("sonradan-eklenen.md", opened)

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
        self.assertIn("paket teslim-1: 3 belge · geçen 3 · geçmeyen 0", text)
        # the inner list alone disagrees: the file fails although the outer list still matches
        inner = self.root.inbox / "teslim-1" / "ornek" / "MANIFEST_SHA256.txt"
        inner.write_text(inner.read_text(encoding="utf-8").replace(sha(PUBLIC), "f" * 64), encoding="utf-8")
        code, text = self.root.run("check", "teslim-1")
        self.assertEqual(code, 1)
        self.assertRegex(text, r"(?m)^ornek/plan\.md · .* · liste: uymuyor · sınıf: okunmadı$")
        self.assertRegex(text, r"(?m)^ornek/MANIFEST_SHA256\.txt · .* · liste: uymuyor · sınıf: —$")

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
        }
        for name, (content, _) in cases.items():
            self.root.put(f"sinif/{name}", content)
        code, text = self.root.run("check", "sinif")
        self.assertEqual(code, 1)
        for name, (_, expected) in cases.items():
            row = next(line for line in text.splitlines() if line.startswith(name + " · "))
            self.assertTrue(row.endswith(f"sınıf: {expected}"), row)
        self.assertIn("paket sinif: 14 belge · geçen 6 · geçmeyen 8", text)

    def test_a_long_first_line_is_read_only_up_to_the_cap(self):
        self.root.put("uzun/belge.md", "Sınıf: Internal · " + "ö" * 5000)
        self.root.put("uzun/sonda.md", "x" * 5000 + " Sınıf: Internal\n")
        code, text = self.root.run("check", "uzun")
        self.assertIn("belge.md", text)
        self.assertRegex(text, r"(?m)^belge\.md · .* · sınıf: Internal$")
        self.assertRegex(text, r"(?m)^sonda\.md · .* · sınıf: etiketsiz$")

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
        self.assertIn("paket teslim-1: 1 belge · geçen 1", text)
        self.assertEqual(self.fingerprint("teslim-1"), before)
        self.assertIn("2 bağlantı ya da özel dosya izlenmedi", self.root.run("list")[1])

    def test_an_empty_package_does_not_pass(self):
        (self.root.inbox / "bos").mkdir()
        code, text = self.root.run("check", "bos")
        self.assertEqual(code, 1)
        self.assertIn("paket bos: 0 belge", text)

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
        for name in ("own/mvp-1/etiketsiz-v1.md", "own/..", "own/.gizli", "own/yok"):
            code, text = self.root.run("check", name)
            self.assertEqual(code, 1, name)
            self.assertTrue(text.startswith("RET · "), text)

    def test_a_package_name_must_be_a_direct_child(self):
        self.good_package()
        for name in ("../own", "teslim-1/surec_v0.1.md", ".gizli", "..", "yok"):
            code, text = self.root.run("check", name)
            self.assertEqual(code, 1, name)
            self.assertTrue(text.startswith("RET · "), text)


class ScanTests(InboxCase):
    def test_plain_documents_are_clean(self):
        self.good_package()
        code, text = self.root.run("scan", "teslim-1")
        self.assertEqual(code, 0, text)
        self.assertIn("surec_v0.1.md · uyarı 0 · not 0", text)
        self.assertIn("tarama teslim-1: temiz", text)

    def test_a_secret_shape_is_counted_and_its_value_never_printed(self):
        token = "gh" + "p_" + "a1B2c3D4e5" * 4
        self.root.put("teslim-1/belge.md", INTERNAL + f"anahtar: {token}\n")
        code, text = self.root.run("scan", "teslim-1")
        self.assertEqual(code, 1)
        self.assertRegex(text, r"(?m)^belge\.md · uyarı [1-9]\d* · not \d+")
        self.assertNotIn(token, text)
        self.assertIn("bulgu ya da eksik var; dosya kayda girmez", text)

    def test_a_stricter_class_label_in_the_body_is_counted(self):
        self.root.put("teslim-1/belge.md", INTERNAL + "Ek A\nSınıf: Confidential\nClassification: Restricted\n")
        code, text = self.root.run("scan", "teslim-1")
        self.assertEqual(code, 1)
        self.assertIn("gövdede sıkı sınıf işareti 2", text)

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


class VerifyAndFindTests(InboxCase):
    def test_verify_matches_only_the_exact_file_under_the_root(self):
        self.good_package()
        digest = sha(INTERNAL)
        code, text = self.root.run("verify", "in/teslim-1/surec_v0.1.md", digest)
        self.assertEqual((code, text.strip()), (0, "TUTTU · in/teslim-1/surec_v0.1.md"))
        code, text = self.root.run("verify", "in/teslim-1/plan_v0.1.md", digest)
        self.assertEqual(code, 1)
        self.assertIn("UYMUYOR · in/teslim-1/plan_v0.1.md", text)
        self.assertEqual(self.root.run("verify", "in/teslim-1/yok.md", digest)[0], 1)
        self.assertEqual(self.root.run("verify", "in/teslim-1", digest)[0], 1)
        for value in (digest[:12], digest.upper(), digest + "0", "z" * 64):
            code, text = self.root.run("verify", "in/teslim-1/surec_v0.1.md", value)
            self.assertEqual(code, 1, value)
            self.assertTrue(text.startswith("RET · SHA-256 değeri 64"), text)
            code, text = self.root.run("find", value)
            self.assertEqual(code, 1, value)
            self.assertTrue(text.startswith("RET · SHA-256 değeri 64"), text)

    def test_verify_refuses_a_path_that_leaves_the_root(self):
        outside = self.root.base / "disarida.md"
        outside.write_text(INTERNAL, encoding="utf-8")
        digest = sha(INTERNAL)
        for path in ("../disarida.md", str(outside), "in/../../disarida.md", "in//x.md", "in\\x.md", ".gizli/x.md"):
            code, text = self.root.run("verify", path, digest)
            self.assertEqual(code, 1, path)
            self.assertTrue(text.startswith("RET · "), text)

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
        self.assertEqual(self.root.run("find", "kısa")[0], 1)

    def test_find_does_not_look_through_a_link_or_outside_the_two_folders(self):
        elsewhere = self.root.exchange / "baska"
        elsewhere.mkdir()
        (elsewhere / "belge.md").write_text(INTERNAL, encoding="utf-8")
        self.link(elsewhere, self.root.inbox / "baglanti")
        self.assertEqual(self.root.run("find", sha(INTERNAL))[0], 1)

    def test_find_does_not_enter_a_store_folder_that_is_a_link(self):
        elsewhere = self.root.base / "baska-yer"
        elsewhere.mkdir()
        (elsewhere / "belge.md").write_text(INTERNAL, encoding="utf-8")
        os.rmdir(self.root.exchange / "own")
        self.link(elsewhere, self.root.exchange / "own")
        code, text = self.root.run("find", sha(INTERNAL))
        self.assertEqual(code, 1)
        self.assertIn("BULUNAMADI", text)
        self.assertEqual(self.root.run("check", "own/belge.md")[0], 1)

    def test_a_file_swapped_for_a_link_is_not_read(self):
        if not inbox.O_NOFOLLOW:
            self.skipTest("bu sistemde O_NOFOLLOW yok")
        outside = self.root.base / "disarida.md"
        outside.write_text(INTERNAL, encoding="utf-8")
        swapped = self.root.inbox / "degisen.md"
        self.link(outside, swapped)
        self.assertIsNone(inbox.sha256_of(str(swapped)))
        self.assertIsNone(inbox.first_line_of(str(swapped)))
        self.assertEqual(inbox.sha256_of(str(outside)), sha(INTERNAL))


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
        self.assertEqual(subprocess.run(base, capture_output=True, timeout=60).returncode, 2)
        self.assertEqual(subprocess.run(base + ["sil", "x"], capture_output=True, timeout=60).returncode, 2)


if __name__ == "__main__":
    unittest.main()
