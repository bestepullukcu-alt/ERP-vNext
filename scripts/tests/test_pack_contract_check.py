"""EES — scripts/pack_contract_check.py, modül paketi standardının (`short-v1`, .ees/standards/module-pack.md) YALNIZ UYARAN
kontrolü.

Run by scripts/run_phase1_gates.sh:

    python3 -m unittest discover -s scripts/tests -p 'test_*.py'

Her kural U0..U7 için bir bozuk örnek vardır (uyarı çıkar) ve düzgün paket hiç uyarı vermez. Gelen süreç belgesini sınayan
eski U8 kaldırıldı (T-7 madde 6): bunu RemovedProcessDocumentRule ölçer. Sabotaj kanıtı bu dosyadadır:
SabotageProof her kuralı `disabled=` ile kapatır ve kuralın kendi bozuk örneğinde uyarının KAYBOLDUĞUNU gösterir; yani hiçbir
kural testi kendiliğinden yeşil değildir. Muafiyet ve çıkış kodu da üretim koduyla ölçülür: eski paket (alanı olmayan) hiç
uyarmaz; kontrol bozuk argümanda, okunamayan dosyada, olmayan tabanda ve içeride patlayan hatada da 0 döner.
Okuyucu uyumu: kabul ölçütleri scripts/acceptance_record.py parse_pack ile, dilim tablosu scripts/pack_approval.py slices ile
okunur — bu testler o iki okuyucuyu gerçekten çağırır, kopyasını değil.
"""

from __future__ import annotations

import contextlib
import importlib.util
import io
import os
import re
import shutil
import subprocess
import sys
import tempfile
import unittest
from pathlib import Path
from unittest import mock

REPO = Path(__file__).resolve().parents[2]
SPEC = importlib.util.spec_from_file_location("pack_contract_check", REPO / "scripts" / "pack_contract_check.py")
pcc = importlib.util.module_from_spec(SPEC)
sys.modules["pack_contract_check"] = pcc
SPEC.loader.exec_module(pcc)

PACK_PATH = "execution/domains/example-domain/module-packs/MOD-0999-FU02-ornek.md"
OLD_PROCESS_PATH = "execution/domains/example-domain/is-surecleri/SUR-EXM-01-ornek.md"
PROCESS_REL = "execution/portfolio/inputs/mvp-9/process-ornek.md"
PLAN_REL = "execution/portfolio/inputs/mvp-9/plan.md"
PROCESS_REF = "mvp-9/process-ornek · sürüm 3 · adım L-2–L-4"


def pack(front_extra: str = "", conditional: str = "[]", process: str = "yok — teknik — örnek", plan: str = "plan satırı yok — örnek",
         sections: dict | None = None, extra_sections: str = "", drop_front: tuple = ()) -> str:
    front = {
        "id": "MOD-0999-FU02", "name": "Örnek", "domain": "example-domain", "service": "Example.Service",
        "shell": "tenant", "golden_reference": "slim", "status": "ready-for-dev", "pack_standard": "short-v1",
        "plan_row": plan, "business_process": process, "conditional": conditional,
    }
    for k in drop_front:
        front.pop(k, None)
    s = {
        "1": "## 1. Ne ve neden\nÖrnek amaç. Roller: çalışan.\n",
        "2": "## 2. Kapsam\n- Kapsam: kayıt.\n- Kapsam dışı: arşiv → ek paket.\n",
        "3": "## 3. Bağlar\n| Kaynak | Atıf | Giren | Girmeyen |\n|---|---|---|---|\n| Süreç | yok | — | — |\n",
        "4": ("## 4. Sözleşme\n| Nesne | Tür | Açıklama | Dilim |\n|---|---|---|---|\n| `Record` | varlık | kayıt | DL-1 |\n"),
        "5": ("## 5. Acceptance Criteria\n\n- [ ] AC-1 (zorunlu) — Talep açılır · dilim: DL-1 · test: entegrasyon\n"
              "- [ ] AC-2 (zorunlu) — Başka kiracı 404 · dilim: DL-1 · test: entegrasyon\n"),
        "6": ("## 6. Teslim dilimleri\n\n| dilim | ad | kapsadığı bölümler | süreç adımı | plan | ölçütler | bağımlı | kanıt |\n"
              "|---|---|---|---|---|---|---|---|\n| DL-1 | çekirdek | Sözleşme, Acceptance Criteria | teknik | plan satırı yok | 1–2 | "
              "bağımsız | otomatik test |\n"),
        "7": "## 7. Açık kararlar\n| # | Karar | Kim | Hangi dilimi bekletir |\n|---|---|---|---|\n| 1 | örnek | rol | DL-1 |\n",
    }
    s.update(sections or {})
    head = "---\n" + "".join(f"{k}: {v}\n" for k, v in front.items()) + front_extra + "---\n"
    return head + "\n".join(s[k] for k in sorted(s)) + extra_sections


def codes(warns) -> list[str]:
    return [w.code for w in warns]


def process_file(keys=("L-2", "L-3", "L-4")) -> str:
    """process-draft.md biçiminde kısa bir süreç: yalnız adım tablosu (bu araç süreç belgesinin kendisini sınamaz)."""
    out = ["Sınıf: Internal · Sürüm: 3 (taslak) · Tarih: 2026-01-02 · Süreç sahibi rolü: süreç sahibi", "", "# Örnek süreç", "",
           "## A. Adım tablosu", "| Adım anahtarı | Ne olur | Kim | Ajan | Modülün işlemi (iş diliyle) | Girdi ve çıktı | Kaydın sahibi modül |",
           "|---|---|---|---|---|---|---|"]
    out += [f"| {k} | olur | Kişi | — | işlem | x / y | MOD-0999 |" for k in keys]
    return "\n".join(out) + "\n"


class Case(unittest.TestCase):
    root: str

    def setUp(self):
        self._tmp = tempfile.TemporaryDirectory()
        self.root = self._tmp.name
        self.addCleanup(self._tmp.cleanup)

    def put(self, rel: str, text: str):
        p = Path(self.root, rel)
        p.parent.mkdir(parents=True, exist_ok=True)
        p.write_text(text, encoding="utf-8")

    def put_process(self, keys=("L-2", "L-3", "L-4")):
        self.put(PROCESS_REL, process_file(keys))

    def put_plan(self):
        self.put(PLAN_REL, "Sınıf: Internal · Sürüm: 2\n\n# Plan\n")

    def check(self, text, **kw):
        return pcc.check_pack(PACK_PATH, text, self.root, **kw)


class GoodAndExempt(Case):
    def test_good_pack_gives_no_warning(self):
        self.assertEqual(self.check(pack()), [])

    def test_good_pack_with_process_and_conditional_gives_no_warning(self):
        self.put_process()
        self.put_plan()
        text = pack(process=PROCESS_REF, plan="mvp-9/plan · sürüm 2 · MUST", conditional="[zaman]",
                    extra_sections="\n## K-zaman. Zaman\n| Soru | Cevap | AC | Dilim |\n|---|---|---|---|\n| Saat dilimi | kiracı | 1 | DL-1 |\n")
        self.assertEqual(self.check(text), [])

    def test_old_pack_is_never_read(self):
        old = pack(drop_front=("pack_standard", "plan_row", "business_process", "conditional")).replace("## 6. Teslim dilimleri", "## Revizyon")
        old += "\n[AÇIK SORU: x]\n- [ ] AC-7b (zorunlu) — bozuk\n"
        self.assertEqual(self.check(old), [])
        self.assertEqual(self.check("# başlıksız eski paket\nTBD\n"), [])
        self.assertEqual(self.check("---\nid: MOD-1\nkapanmayan künye\n"), [])        # eski paket, künyesi kapanmıyor: yine muaf

    def test_pack_standard_of_another_value_is_exempt(self):
        self.assertEqual(self.check(pack().replace("pack_standard: short-v1", "pack_standard: baska")), [])

    def test_the_old_marker_kisa_v1_is_no_longer_read(self):
        """T-7: işaret `short-v1`; eski `kisa-v1` artık yeni biçim sayılmaz (yeni eklenen pakette U0)."""
        old_marker = pack(drop_front=("plan_row",)).replace("pack_standard: short-v1", "pack_standard: kisa-v1")
        self.assertEqual(self.check(old_marker), [])
        self.assertEqual(codes(self.check(old_marker, added=True)), ["U0"])
        self.assertIn("short-v1", self.check(old_marker, added=True)[0].message)

    def test_g6_pack_standard_value_matches_exactly(self):
        """G6: bozuk künyede de değer satır sonuna dek tam eşleşir (`short-v1-other` yeni biçim sayılmaz)."""
        broken = "---\nid: MOD-0999-FU02\npack_standard: {}\n## 1. Ne ve neden\n"
        for v in ("short-v1-other", "short-v12", "\"short-v1'", "short-v1 x"):
            with self.subTest(value=v):
                self.assertEqual(self.check(broken.format(v)), [])
        for v in ("short-v1", "short-v1  ", "\"short-v1\""):
            with self.subTest(value=v):
                self.assertIn("U5", codes(self.check(broken.format(v))))
        self.assertEqual(self.check(pack().replace("pack_standard: short-v1", "pack_standard: short-v1-other")), [])
        self.assertEqual(self.check(pack().replace("pack_standard: short-v1", "pack_standard: \"short-v1'")), [])

    def test_unclosed_kunye_of_new_standard_warns(self):
        self.assertIn("U5", codes(self.check("---\nid: MOD-0999-FU02\npack_standard: short-v1\n## 1. Ne ve neden\n")))


class RuleCases(Case):
    """Her kural için bir bozuk örnek: (kod, metin, kök'te süreç dosyası var mı)."""

    def bad_cases(self):
        many = "".join(f"| DL-{i} | s | Sözleşme, Acceptance Criteria | teknik | plan satırı yok | 1 | bağımsız | otomatik test |\n" for i in range(2, 10))
        big_rows = "".join(f"| `Alan{i}` | varlık | {'x' * 200} | DL-1 |\n" for i in range(60))
        return {
            "U1": pack(drop_front=("business_process",)),
            "U1b": pack(process="yok — teknik —"),
            "U1c": pack(process="mvp-9/process-yok · sürüm 3 · adım L-2"),     # süreç dosyası yok
            "U1d": pack(process="her şey serbest"),
            "U1e": pack(process="SUR-HCM-01 adım 1-3"),                         # eski biçim artık tanınmaz
            "U1f": pack(process="mvp-9/process-ornek · sürüm 3 · adım L-2–L-5"),   # L-5 süreçte yok
            "U1g": pack(process="mvp-9/process-ornek · sürüm 3 · adım <X-a>"),     # adım ifadesi okunamıyor
            "U1h": pack(process="yok — ek paket —"),
            "U1i": pack(process="yok — teknik: eski iki noktalı biçim"),        # artık "yok" biçimi değil
            "U2": pack(drop_front=("plan_row",)),
            "U2b": pack(plan="v32 · BLK-07-MVP2 · ÖNEMLİ"),
            "U2c": pack(plan="mvp-8/plan · sürüm 2 · MUST"),                    # plan dosyası yok
            "U2d": pack(plan="mvp-9/plan · MUST"),                              # sürüm yok
            "U3": pack(sections={"4": "## 4. Sözleşme\n| Nesne | Tür | Açıklama | Dilim |\n|---|---|---|---|\n" + big_rows}),
            "U3b": pack(sections={"2": "## 2. Kapsam\n" + ("- uzun kapsam satırı " + "x" * 100 + "\n") * 90}),
            "U4": pack(sections={"6": pack().split("## 6. Teslim dilimleri")[1].split("## 7.")[0].join(["## 6. Teslim dilimleri", ""]).rstrip("\n") + "\n" + many + "\n"}),
            "U5": pack().replace("## 3. Bağlar", "## 3. Bağlantılar"),
            "U5b": pack(conditional="[zaman]"),                                 # listede var, başlık yok
            "U5c": pack(extra_sections="\n## K-zaman. Zaman\n| Soru | Cevap | AC | Dilim |\n|---|---|---|---|\n"),   # başlık var, listede yok
            "U5d": pack().replace("## 7. Açık kararlar", "## 7. Açık kararlar\n").replace("## 2. Kapsam", "## 2. Kapsam", 1) + "\n## Ekler\nx\n",
            "U6": pack().replace(" · dilim: DL-1 · test: entegrasyon\n- [ ] AC-2", "\n- [ ] AC-2", 1),
            "U6b": pack().replace("· dilim: DL-1 · test: entegrasyon\n", "· dilim: DL-7 · test: entegrasyon\n", 1),
            "U6c": pack().replace("test: entegrasyon\n- [ ] AC-2", "test: elle bakılır\n- [ ] AC-2", 1),
            "U6d": pack().replace("- [ ] AC-1 (zorunlu)", "- [ ] AC-1b (zorunlu)", 1),                  # okuyucu okuyamaz
            "U6e": pack().replace("| DL-1 | çekirdek | Sözleşme, Acceptance Criteria | teknik", "| DL-1 | çekirdek | Sözleşme, Acceptance Criteria | yok", 1),
            "U6f": pack(sections={"2": "## 2. Kapsam\n- Kapsam: [AÇIK SORU: hangi kayıtlar?]\n"}).replace("| 1 | örnek | rol | DL-1 |\n", ""),
            "U7": pack(extra_sections="\n## Revizyon geçmişi\nx\n"),
        }

    def expected(self, key):
        return key[:2]

    def setUp(self):
        super().setUp()
        self.put_process()                  # U1f/U1g ölçülsün diye süreç dosyası var; U1c ve U2c başka dosyayı anar
        self.put_plan()

    def test_each_bad_example_warns_with_its_own_code(self):
        for key, text in self.bad_cases().items():
            with self.subTest(key=key):
                self.assertIn(self.expected(key), codes(self.check(text)), key)

    def test_each_bad_example_gives_nothing_but_warnings_and_never_raises(self):
        for key, text in self.bad_cases().items():
            with self.subTest(key=key):
                for w in self.check(text):
                    self.assertTrue(w.message)

    def test_unreadable_slice_table_names_the_faulty_cell(self):
        text = pack().replace("| DL-1 | çekirdek | Sözleşme, Acceptance Criteria |", "| DL-1 | çekirdek | Sözleşme, Zaman |")
        msg = " ".join(w.message for w in self.check(text) if w.code == "U6")
        self.assertIn("kusurlu: 'Zaman'", msg)

    def test_open_question_with_a_row_in_section_7_is_clean(self):
        text = pack(sections={"2": "## 2. Kapsam\n- Kapsam: [AÇIK SORU: hangi kayıtlar?] (bölüm 7 karar 1)\n"})
        self.assertNotIn("U6", codes(self.check(text)))

    def test_tbd_is_no_longer_the_mark(self):
        """MP14: tek işaret `[AÇIK SORU`; tek başına `TBD` U6 vermez (eski işaret)."""
        text = pack(sections={"2": "## 2. Kapsam\n- Kapsam: TBD\n"}).replace("| 1 | örnek | rol | DL-1 |\n", "")
        self.assertNotIn("U6", codes(self.check(text)))


class LinkForms(Case):
    """U1 ve U2 yeni yer ve biçimde; kökte süreç ve plan dosyası test başında yoktur."""

    def test_process_link_new_place_and_form(self):
        """U1: dosya execution/portfolio/inputs/<mvp>/process-<ad>.md; anılan her adım dosyada geçer."""
        text = pack(process=PROCESS_REF)
        self.assertIn("anılan süreç dosyası yok", " ".join(w.message for w in self.check(text) if w.code == "U1"))
        self.put_process()
        self.assertEqual([w for w in self.check(text) if w.code == "U1"], [])
        for steps in ("L-3", "L-2, L-4", "L-2–L-4", "L-2 – L-3, L-4"):
            with self.subTest(steps=steps):
                v = f"mvp-9/process-ornek · sürüm 3 · adım {steps}"
                self.assertEqual([w for w in self.check(pack(process=v)) if w.code == "U1"], [])
        self.put_process(keys=("L-2", "L-20", "L-4"))                   # L-3 yok; L-20 L-2'nin kopyası sayılmaz
        msgs = [w.message for w in self.check(text) if w.code == "U1"]
        self.assertEqual(len(msgs), 1)
        self.assertIn("L-3", msgs[0])
        self.assertNotIn("L-2,", msgs[0])
        self.put_process(keys=("L-20", "L-3", "L-4"))
        self.assertIn("L-2", " ".join(w.message for w in self.check(text) if w.code == "U1"))

    def test_plan_link_new_place_and_form(self):
        text = pack(plan="mvp-9/plan · sürüm 2 · SHOULD")
        self.assertIn("anılan plan dosyası yok", " ".join(w.message for w in self.check(text) if w.code == "U2"))
        self.put_plan()
        self.assertEqual([w for w in self.check(text) if w.code == "U2"], [])
        for bad in ("mvp-9/plan · sürüm 2 · ÖNEMLİ", "mvp-9/plan · sürüm N · MUST", "v32 · BLK-07-MVP2 · MUST"):
            with self.subTest(plan=bad):
                self.assertIn("U2", codes(self.check(pack(plan=bad))))

    def test_documents_outside_the_repository_are_given_as_files(self):
        """Belge depoya girmez: süreç ve plan yolu verilir; verilen yol çıktıya yazılmaz."""
        outside = tempfile.mkdtemp()
        self.addCleanup(shutil.rmtree, outside, True)
        process, plan = os.path.join(outside, "gelen-surec.md"), os.path.join(outside, "gelen-plan.md")
        Path(process).write_text(process_file(), encoding="utf-8")
        Path(plan).write_text("Sınıf: Internal · Sürüm: 2\n", encoding="utf-8")
        text = pack(process=PROCESS_REF, plan="mvp-9/plan · sürüm 2 · SHOULD")
        hint = " ".join(w.message for w in self.check(text))
        self.assertIn("--process-file", hint)
        self.assertIn("--plan-file", hint)
        docs = {"process": process, "plan": plan}
        self.assertEqual([w for w in self.check(text, docs=docs) if w.code in ("U1", "U2")], [])
        Path(process).write_text(process_file(keys=("L-2", "L-4")), encoding="utf-8")
        msgs = [w.message for w in self.check(text, docs=docs) if w.code == "U1"]
        self.assertEqual(len(msgs), 1)
        self.assertIn("L-3", msgs[0])
        self.assertIn("(mvp-9/process-ornek)", msgs[0])
        self.assertNotIn(outside, msgs[0])
        gone = {"process": os.path.join(outside, "yok.md"), "plan": os.path.join(outside, "yok-plan.md")}
        self.assertEqual(sorted(w.message for w in self.check(text, docs=gone) if w.code in ("U1", "U2")),
                         ["--plan-file ile verilen plan dosyası yok", "--process-file ile verilen süreç dosyası yok"])
        self.put(PACK_PATH, text)
        warns, read = pcc.run(["--root", self.root, "--process-file", process, "--plan-file", plan, PACK_PATH])
        self.assertEqual(read, 1)
        self.assertEqual([w.message for w in warns if w.code == "U2"], [])
        self.assertIn("L-3", " ".join(w.message for w in warns if w.code == "U1"))

    def test_none_forms_are_valid_and_silent(self):
        for v in ("yok — ek paket — MOD-0001", "yok — teknik — kayıt kodu servisi"):
            self.assertEqual([w for w in self.check(pack(process=v)) if w.code == "U1"], [], v)
        for v in ("yok — ek paket: MOD-0001", "yok — teknik: kayıt kodu servisi", "yok — teknik —gerekçe"):   # eski / bozuk
            with self.subTest(old=v):
                msgs = [w.message for w in self.check(pack(process=v)) if w.code == "U1"]
                self.assertEqual(len(msgs), 1)
                self.assertIn("biçimi tanınmadı", msgs[0])
        self.assertEqual([w for w in self.check(pack(plan="plan satırı yok — teknik iş")) if w.code == "U2"], [])
        self.assertIn("U1", codes(self.check(pack(process="yok — takip paketi: üst paketin süreci"))))   # eski biçim


class SabotageProof(Case):
    """Her kuralı kapat → kendi bozuk örneğindeki uyarı kaybolur (kural testi kendiliğinden yeşil değil)."""

    def test_disabling_a_rule_removes_exactly_its_warning(self):
        bad = RuleCases("test_each_bad_example_warns_with_its_own_code").bad_cases()
        for key, text in bad.items():
            code = key[:2]
            with self.subTest(key=key):
                self.assertIn(code, codes(pcc.check_pack(PACK_PATH, text, self.root)))
                self.assertNotIn(code, codes(pcc.check_pack(PACK_PATH, text, self.root, disabled=frozenset({code}))))

    def test_u0_sabotage(self):
        text = pack(drop_front=("pack_standard",))
        self.assertEqual(codes(pcc.check_pack(PACK_PATH, text, self.root, added=True)), ["U0"])
        self.assertEqual(pcc.check_pack(PACK_PATH, text, self.root, added=True, disabled=frozenset({"U0"})), [])

    def test_step_reader_is_the_fingerprint_tools(self):
        """U1 adım ifadesini kendisi okumaz: scripts/ees/pack_fingerprint.py parse_steps çağrılır."""
        self.put_process(keys=("L-2",))
        text = pack(process="mvp-9/process-ornek · sürüm 3 · adım L-2")
        self.assertEqual([w for w in self.check(text) if w.code == "U1"], [])
        fake = pcc.reader("ees/pack_fingerprint").Steps(False, ("L-9",), "L-9")
        with mock.patch.object(pcc.reader("ees/pack_fingerprint"), "parse_steps", return_value=fake):
            self.assertIn("L-9", " ".join(w.message for w in self.check(text) if w.code == "U1"))

    def test_readers_are_the_production_ones(self):
        """U6 kendi okuyucusunu yazmaz: ana daldaki iki okuyucu çağrılır. Okuyucu bozulursa uyarı da bozulur."""
        text = pack()
        with mock.patch.object(pcc.reader("pack_approval"), "slices", return_value=None):
            self.assertIn("U6", codes(self.check(text)))
        with mock.patch.object(pcc.reader("acceptance_record"), "parse_pack",
                               return_value=({}, ["paket: AC biçimine uymayan madde var: 'x'"], False)):
            self.assertIn("U6", codes(self.check(text)))


class RemovedProcessDocumentRule(Case):
    """T-7 madde 6: gelen süreç belgesini sınayan uyarı (U8: başlıklar, adım sayısı, boyut) bütünüyle kalktı."""

    def test_no_process_document_rule_remains(self):
        self.assertFalse(hasattr(pcc, "check_process"))
        self.assertNotIn("U8", pcc.PACK_RULES)
        src = (REPO / "scripts" / "pack_contract_check.py").read_text(encoding="utf-8")
        self.assertNotIn("is-surecleri", src)
        self.assertNotIn("SUR-", src)

    def test_old_and_new_process_documents_are_never_read(self):
        bad = "# süreç\n" + "\n".join(["x" * 100] * 200)              # eskiden U3 + U8 verirdi
        self.put(OLD_PROCESS_PATH, bad)
        self.put(PROCESS_REL, bad)
        warns, read = pcc.run(["--root", self.root, "--all"])
        self.assertEqual((warns, read), ([], 0))
        warns, read = pcc.run(["--root", self.root, OLD_PROCESS_PATH, PROCESS_REL])
        self.assertEqual((warns, read), ([], 0))

    def test_a_badly_shaped_process_document_does_not_warn_the_pack(self):
        self.put(PROCESS_REL, "L-2 L-3 L-4\n")                          # başlıksız, tablosuz: yalnız adımlar geçiyor
        self.assertEqual(self.check(pack(process=PROCESS_REF)), [])


class ExitCodeIsAlwaysZero(Case):
    def run_main(self, argv, env=None):
        buf = io.StringIO()
        with contextlib.redirect_stdout(buf), mock.patch.dict(os.environ, env or {}, clear=False):
            code = pcc.main(argv)
        return code, buf.getvalue()

    def write_pack(self, text):
        p = Path(self.root, PACK_PATH)
        p.parent.mkdir(parents=True, exist_ok=True)
        p.write_text(text, encoding="utf-8")

    def test_bad_pack_still_exits_zero_and_prints_the_warning(self):
        self.write_pack(pack(drop_front=("plan_row",)))
        code, out = self.run_main(["--root", self.root, "--all"])
        self.assertEqual(code, 0)
        self.assertIn("U2", out)
        self.assertIn("1 uyarı", out)

    def test_github_actions_format(self):
        self.write_pack(pack(drop_front=("plan_row",)))
        code, out = self.run_main(["--root", self.root, "--all"], {"GITHUB_ACTIONS": "true"})
        self.assertEqual(code, 0)
        self.assertIn(f"::warning file={PACK_PATH},line=1::U2", out)

    def test_bad_arguments_exit_zero(self):
        for argv in (["--bilinmeyen"], ["--base"], ["--root"], ["-h"]):
            with self.subTest(argv=argv):
                self.assertEqual(self.run_main(argv)[0], 0)

    def test_unreadable_files_exit_zero_with_a_warning(self):
        d = Path(self.root, PACK_PATH)
        d.mkdir(parents=True)                                   # dizin dosya gibi okunamaz
        code, out = self.run_main(["--root", self.root, "--all"])
        self.assertEqual(code, 0)
        self.assertIn("okunamadı", out)
        d.rmdir()
        d.write_bytes(b"\xff\xfe\x00bozuk")                      # geçersiz UTF-8
        code, out = self.run_main(["--root", self.root, "--all"])
        self.assertEqual(code, 0)
        self.assertIn("okunamadı", out)

    def test_internal_crash_exits_zero(self):
        with mock.patch.object(pcc, "run", side_effect=RuntimeError("patladı")):
            code, out = self.run_main([])
        self.assertEqual(code, 0)
        self.assertIn("tamamlanamadı", out)

    def test_missing_base_warns_and_exits_zero(self):
        subprocess.run(["git", "init", "-q", self.root], check=True)
        code, out = self.run_main(["--root", self.root, "--base", "yok-boyle-bir-ref"])
        self.assertEqual(code, 0)
        self.assertIn("taban yok", out)

    def test_script_run_as_a_program_exits_zero(self):
        r = subprocess.run([sys.executable, str(REPO / "scripts" / "pack_contract_check.py"), "--bilinmeyen"],
                           capture_output=True, text=True)
        self.assertEqual(r.returncode, 0)


class GitSelection(Case):
    """--base: yalnız bu değişiklikte eklenen ya da değişen dosyalar; yeni pakette alan yoksa U0, eski paket sessiz."""

    def sh(self, *a):
        subprocess.run(["git", "-C", self.root, "-c", "user.name=t", "-c", "user.email=t@t", *a], check=True, capture_output=True)

    def test_new_pack_without_field_gets_u0_and_touched_old_pack_stays_silent(self):
        self.sh("init", "-q", "-b", "main")
        old = Path(self.root, "execution/domains/example-domain/module-packs/MOD-0001-eski.md")
        old.parent.mkdir(parents=True)
        old.write_text("---\nid: MOD-0001\n---\n## Revizyon\n[AÇIK SORU: x]\n", encoding="utf-8")
        self.sh("add", str(old.relative_to(self.root)))
        self.sh("commit", "-q", "-m", "taban")
        self.sh("checkout", "-q", "-b", "dal")
        old.write_text("---\nid: MOD-0001\n---\n## Revizyon\n[AÇIK SORU: x] ve küçük düzeltme\n", encoding="utf-8")
        new = old.parent / "MOD-0002-yeni.md"
        new.write_text("---\nid: MOD-0002\n---\n## 1. Ne ve neden\n", encoding="utf-8")
        good = old.parent / "MOD-0003-iyi.md"
        good.write_text(pack().replace("MOD-0999-FU02", "MOD-0003"), encoding="utf-8")
        self.sh("add", "-A")
        self.sh("commit", "-q", "-m", "dal")
        warns, read = pcc.run(["--root", self.root, "--base", "main"])
        self.assertEqual(read, 3)
        self.assertEqual([(w.path.split("/")[-1], w.code) for w in warns], [("MOD-0002-yeni.md", "U0")])


class RepositoryAndTemplate(unittest.TestCase):
    def test_no_old_pack_on_this_tree_warns(self):
        """Ağaçtaki eski paketlerin hiçbiri alan taşımıyor → ilk koşu sıfır uyarı (muafiyet künyeden gelir)."""
        warns, read = pcc.run(["--all"])
        self.assertGreater(read, 100)
        exempt = []
        for w in warns:
            if PACK_RE_OLD(w.path) and "pack_standard: short-v1" not in (REPO / w.path).read_text(encoding="utf-8"):
                exempt.append(w)
        self.assertEqual(exempt, [])

    def test_template_headings_match_the_standard_and_template_reads_through_the_old_readers(self):
        text = (REPO / ".ees" / "templates" / "module-pack.md").read_text(encoding="utf-8")
        heads = [l.rstrip() for l in text.split("\n") if l.startswith("## ")]
        self.assertEqual(heads, pcc.STANDARD_HEADINGS)
        for field in ("pack_standard", "plan_row", "business_process", "conditional"):
            self.assertRegex(text, rf"(?m)^{field}:")
        self.assertIsNotNone(pcc.reader("pack_approval").slices(text), "dilim tablosu şablonda okunamıyor")
        crit, bad, old = pcc.reader("acceptance_record").parse_pack(text.replace("MOD-<nnnn>[-FU<nn>]", "MOD-0001").replace("status: draft", "status: ready-for-dev"), "MOD-0001")
        self.assertFalse(old)
        self.assertEqual([b for b in bad if "künyede" not in b], [])
        self.assertGreaterEqual(len(crit), 2)


def PACK_RE_OLD(path: str) -> bool:
    return bool(pcc.PACK_RE.search(path)) and (REPO / path).is_file()


class OutputSafety(unittest.TestCase):
    """Codex turu 2 (bulgu 5, 6): yazdırma ve okuyucu yüklemesi de "çıkış 0, dosya yazmaz" sözünü bozamaz."""
    SCRIPT = str(Path(__file__).resolve().parents[2] / "scripts" / "pack_contract_check.py")

    def run_check(self, env_extra: dict, **kw) -> subprocess.CompletedProcess:
        env = {**os.environ, **env_extra}
        env.pop("PYTHONDONTWRITEBYTECODE", None)
        return subprocess.run([sys.executable, self.SCRIPT, "--all"], env=env, cwd=str(Path(self.SCRIPT).parents[1]),
                              capture_output=True, **kw)

    def test_an_ascii_terminal_still_exits_zero(self):
        self.assertEqual(self.run_check({"PYTHONIOENCODING": "ascii"}).returncode, 0)

    def test_a_closed_pipe_still_exits_zero(self):
        p = subprocess.Popen([sys.executable, self.SCRIPT, "--all"], stdout=subprocess.PIPE, stderr=subprocess.PIPE,
                             cwd=str(Path(self.SCRIPT).parents[1]))
        p.stdout.close()                 # the reader goes away before the first line
        p.stderr.read()
        self.assertEqual(p.wait(timeout=600), 0)

    def test_a_closed_stdout_exits_zero_without_traceback(self):
        """F6: `>&-` ile kapalı standart çıktı: sys.stdout None'dır; çıkış yine 0, iz yok."""
        r = subprocess.run(["/bin/sh", "-c", f'"{sys.executable}" "{self.SCRIPT}" --all >&-'], capture_output=True,
                           cwd=str(Path(self.SCRIPT).parents[1]), timeout=600)
        self.assertEqual(r.returncode, 0)
        self.assertNotIn(b"Traceback", r.stderr)

    def test_no_bytecode_is_written(self):
        with tempfile.TemporaryDirectory() as cache:
            self.assertEqual(self.run_check({"PYTHONPYCACHEPREFIX": cache}).returncode, 0)
            written = [p for p in Path(cache).rglob("*.pyc")
                       if any(n in p.name for n in ("pack_readiness", "acceptance_record", "pack_approval", "pcc_"))]
            self.assertEqual(written, [])


if __name__ == "__main__":
    unittest.main()
