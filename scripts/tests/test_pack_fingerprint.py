"""EES — scripts/ees/pack_fingerprint.py: onayın bağlandığı iki özet değeri (MP35) ve uyum dökümü (MP37).

    python3 -m unittest scripts/tests/test_pack_fingerprint.py

Fixture'lar gerçek şablondan (`.ees/templates/module-pack.md`) kodla doldurulur: şablonun tablo başlıkları değişirse fixture
da değişir. Kimlikler ve adım anahtarları uydurmadır (MOD-0999, MOD-0001, L-2…L-5). Güvenlik özelliği: araç onaya bağlı ya da
süreç kısmı değişmiş bir pakete hiçbir zaman "aynı" demez; kesin okuyamadığı pakete özet üretmez (çıkış 2, boş çıktı).
"""

from __future__ import annotations

import hashlib
import importlib.util
import os
import re
import subprocess
import sys
import tempfile
import unicodedata
import unittest
from pathlib import Path

REPO = Path(__file__).resolve().parents[2]
TOOL = REPO / "scripts" / "ees" / "pack_fingerprint.py"
TEMPLATE = REPO / ".ees" / "templates" / "module-pack.md"

sys.dont_write_bytecode = True
SPEC = importlib.util.spec_from_file_location("pack_fingerprint_under_test", TOOL)
pf = importlib.util.module_from_spec(SPEC)
sys.modules["pack_fingerprint_under_test"] = pf
SPEC.loader.exec_module(pf)


# --------------------------------------------------------------------------------------------------- fixture
def _cells(line: str) -> list[str]:
    return [c.strip() for c in line.strip().strip("|").split("|")]


def _section_bounds(lines: list[str], heading: str) -> tuple[int, int]:
    s = lines.index(heading)
    e = next((k for k in range(s + 1, len(lines)) if lines[k].startswith("## ")), len(lines))
    return s, e


def fill_table(text: str, heading: str, first: str, rows: list[str]) -> str:
    """Bölümdeki ilk hücresi `first` olan tablonun veri satırlarını `rows` ile değiştirir (başlık ve çizgi şablondan)."""
    lines = text.split("\n")
    s, e = _section_bounds(lines, heading)
    at = [k for k in range(s + 1, e - 1)
          if lines[k].startswith("|") and _cells(lines[k])[0] == first and set(lines[k + 1]) <= set("|-: ")]
    assert len(at) == 1, (heading, first, at)
    k = end = at[0] + 2
    while end < e and lines[end].startswith("|"):
        end += 1
    lines[k:end] = rows
    return "\n".join(lines)


def table_head(text: str, heading: str, first: str) -> list[str]:
    lines = text.split("\n")
    s, e = _section_bounds(lines, heading)
    at = [k for k in range(s + 1, e - 1) if lines[k].startswith("|") and _cells(lines[k])[0] == first]
    assert len(at) == 1, (heading, first)
    return lines[at[0]:at[0] + 2]


def set_body(text: str, heading: str, body: str) -> str:
    lines = text.split("\n")
    s, e = _section_bounds(lines, heading)
    lines[s + 1:e] = body.split("\n")
    return "\n".join(lines)


def set_front(text: str, key: str, value: str) -> str:
    new, n = re.subn(rf"(?m)^{re.escape(key)}: .*$", lambda _m: f"{key}: {value}", text)
    assert n == 1, key
    return new


def edit(text: str, old: str, new: str, count: int = 1) -> str:
    assert old in text, old
    return text.replace(old, new, count)


OPS = ["| L-2 | Kayıt açma | Kayıt sorumlusu | `POST /api/records` | `records.create` | DL-1 |",
       "| L-3 | Kaydı onaya gönderme | Kayıt sorumlusu | `POST /api/records/{id}/submit` | `records.submit` | DL-1 |",
       "| L-4 | Kaydı onaylama | Onaylayıcı | `POST /api/records/{id}/approve` | `records.approve` | DL-2 |",
       "| teknik | Sonraki kayıt kodunu alma | sistem | `GET /api/records/next-code` | `records.read` | DL-1 |"]
ACS = ["- [ ] AC-1 (zorunlu) — Aynı kodla ikinci kayıt istendiğinde sistem 409 döner · adım: L-2 · dilim: DL-1 · test: entegrasyon",
       "- [ ] AC-2 (zorunlu) — L-4 onayı olmadan etkinleştirme istendiğinde sistem reddeder · adım: L-4 · dilim: DL-2 · test: entegrasyon",
       "- [ ] AC-3 (zorunlu) — Senaryo 1: taslak kayıt onaylandığında sistem kaydı etkin yapar · adım: L-2–L-4 · dilim: DL-2 · test: uçtan uca",
       "- [ ] AC-4 (zorunlu) — Kayıt kodu servisi yanıt vermediğinde sistem 503 döner · adım: teknik · dilim: DL-1 · test: entegrasyon",
       "- [ ] AC-5 (isteğe bağlı) — Onaya gönderilen kayıt listelendiğinde sistem durumu onayda gösterir · adım: L-3 · dilim: DL-1 · test: görünüm"]
PROCESS_ROW = ("| Süreç | `mvp-9/process-ornek` · sınıf Internal | adımlar L-2–L-4; senaryolar 1; kaydın sahibi modül: MOD-0999 "
               "| L-5 → MOD-0001 (ek paket) |")


def filled_pack() -> str:
    t = TEMPLATE.read_text(encoding="utf-8")
    for k, v in (("id", "MOD-0999"), ("name", "Örnek kayıt"), ("domain", "example-domain"), ("service", "Example.Service"),
                 ("shell", "tenant"), ("golden_reference", "slim"), ("plan_row", "mvp-9/plan · sürüm 2 · MUST"),
                 ("business_process", "mvp-9/process-ornek · sürüm 3 · adım L-2–L-4"), ("conditional", "[zaman]")):
        t = set_front(t, k, v)
    t = edit(t, "status: draft\n", "status: draft\nbranch: feature/mod-0999-ornek\nstarted: 2026-01-05\ntarget: 2026-02-05\n")
    lines = t.split("\n")
    note = [k for k, l in enumerate(lines) if l.startswith("> **Şablon notu")]
    end = next(k for k in range(note[0], len(lines)) if not lines[k].startswith(">"))
    del lines[note[0]:end]
    t = "\n".join(lines)
    t = set_body(t, "## 1. Ne ve neden",
                 "Kayıtları açar ve onaya götürür. Roller: kayıt sorumlusu, onaylayıcı.\n"
                 "Karşıladığı adımlar, her biri paketin kendi sözüyle tek cümlede:\n"
                 "- L-2: kayıt sorumlusu yeni kaydı açar.\n- L-3: kayıt onaya gönderilir.\n- L-4: onaylayıcı kaydı onaylar.\n")
    t = set_body(t, "## 2. Kapsam", "- Kapsam: kayıt açma, onaya gönderme, onay.\n"
                                    "- Kapsam dışı: kaydın arşivlenmesi → gelecek MVP\n")
    t = fill_table(t, "## 3. Bağlar", "Kaynak",
                   [PROCESS_ROW, '| Plan | `mvp-9/plan` · sürüm 2 · "kayıt onayı" | kayıt onayı | arşiv |'])
    t = fill_table(t, "## 4. Sözleşme", "Nesne", ["| `Record` | varlık | onaya giden kayıt | DL-1 |",
                                                  "| `POST /api/records` | uç nokta | kayıt açar | DL-1 |"])
    t = fill_table(t, "## 4. Sözleşme", "Nesne.alan", ["| `Record.code` | string | evet | kiracıda benzersiz, en çok 20 karakter | DL-1 |",
                                                       "| `Record.title` | string | evet | en çok 120 karakter | DL-1 |"])
    t = fill_table(t, "## 4. Sözleşme", "Adım", OPS)
    t = fill_table(t, "## 4. Sözleşme", "Komut", ["| CreateRecord | kayıt açıldı | a | DL-1 |",
                                                  "| ApproveRecord | kayıt onaylandı | a | DL-2 |"])
    t = set_body(t, "## 5. Acceptance Criteria", "\n" + "\n".join(ACS) + "\n")
    t = fill_table(t, "## 6. Teslim dilimleri", "dilim",
                   ["| DL-1 | Kayıt çekirdeği | Sözleşme, Acceptance Criteria | L-2–L-3 | mvp-9 | 1, 4, 5 | tek işçi | bağımsız | otomatik test |",
                    "| DL-2 | Onay | Acceptance Criteria, K-zaman. Zaman | L-4 | mvp-9 | 2–3 | tek işçi | DL-1 | otomatik test |"])
    head7 = table_head(t, "## 7. Açık kararlar", "#")
    t = set_body(t, "## 7. Açık kararlar", "\n".join(head7 + [
        "| 1 | [AÇIK SORU: onayda süre aşımı kaç gün? seçenekler 3 ya da 5; öneri 5] | Süreç sahibi | DL-2 |"]) + "\n")
    t = t.rstrip("\n") + ("\n\n## K-zaman. Zaman\n| Soru | Cevap | AC | Dilim |\n|---|---|---|---|\n"
                          "| Hangi saat dilimi? | kiracının saat dilimi | 3 | DL-2 |\n")
    return t


BASE = filled_pack()


def technical_pack() -> str:
    t = set_front(BASE, "business_process", "yok — teknik — kayıt kodu altyapısı")
    t = fill_table(t, "## 4. Sözleşme", "Adım", ["| teknik" + r[r.index(" |", 2):] for r in OPS])
    t = re.sub(r"· adım: [^·]+ ·", "· adım: teknik ·", t)
    return edit(t, PROCESS_ROW + "\n", "")


def fp(text: str) -> tuple[str, str | None]:
    p = pf.parse_pack(text)
    return p.approval_hash(), p.process_hash()


def diff(old: str, new: str) -> list[str]:
    return pf.diff_report(pf.parse_pack(old), pf.parse_pack(new))


def step_block(out: list[str], key: str) -> list[str]:
    at = out.index(f"adım {key}:")
    end = next((k for k in range(at + 1, len(out)) if not out[k].startswith("  ")), len(out))
    return out[at + 1:end]


class Case(unittest.TestCase):
    def assertBoth(self, old: str, new: str, approval_same: bool, process_same: bool):
        (oa, op), (na, np_) = fp(old), fp(new)
        self.assertEqual(oa == na, approval_same, "onaya bağlı kısım")
        self.assertEqual(op == np_, process_same, "süreç kısmı")
        out = diff(old, new)
        self.assertEqual(out[0], f"approval: {'SAME' if approval_same else 'DIFFERENT'}")
        self.assertEqual(out[1], f"process: {'SAME' if process_same else 'DIFFERENT'}")
        return out


# --------------------------------------------------------------------------------------------------- değişiklik türleri
class ChangeKinds(Case):
    def test_fixture_is_a_step_carrying_pack(self):
        p = pf.parse_pack(BASE)
        self.assertIsNotNone(p.process)
        self.assertEqual([i.kind for i in p.process].count("işlem"), 3)
        self.assertEqual([i.label for i in p.process if i.kind == "ölçüt"], ["AC-1", "AC-2", "AC-3", "AC-5"])

    def test_typo_in_section_1_keeps_both_same(self):
        self.assertBoth(BASE, edit(BASE, "Kayıtları açar ve onaya götürür.", "Kayıtları açar ve onaya götrür."), True, True)

    def test_whitespace_only_edits_keep_both_same(self):
        t = "\n".join(l + "  \t" for l in BASE.split("\n"))                      # satır sonu boşluk ve sekme
        t = edit(t, "Kayıt açma", "Kayıt   açma")                                  # art arda boşluk (adım satırında)
        t = edit(t, "· adım: L-2 · dilim", "·\t adım:  L-2  ·  dilim")             # sekme ve çift boşluk (ölçütte)
        t = edit(t, "| L-3 | Kaydı onaya gönderme |", "|L-3|    Kaydı onaya gönderme    |")   # hücre kenar boşluğu
        t = edit(t, "## 2. Kapsam", "\n\n## 2. Kapsam\n\n")                          # boş satırlar
        t = edit(t, "- [ ] AC-2", "\n\n- [ ] AC-2")
        t = edit(t, "- Kapsam: kayıt", "   - Kapsam: kayıt")                         # satır başı boşluk
        lines = t.split("\n")
        hdr = next(k for k, l in enumerate(lines) if l.startswith("| Adım |"))
        lines[hdr + 1] = "| :--- | --- | ---: | :---: | - | ------ |"                # çizgi satırının biçimi
        t = "\n".join(lines)
        self.assertNotEqual(t, BASE)
        self.assertBoth(BASE, t, True, True)

    def test_typo_in_step_operation_row_changes_both_and_diff_lists_the_step(self):
        new = edit(BASE, "Kaydı onaya gönderme", "Kaydı onaya gönderm")
        out = self.assertBoth(BASE, new, False, False)
        self.assertIn("process_send: STEPS L-3", out)
        block = step_block(out, "L-3")
        self.assertEqual(len(block), 3, block)                                      # işlem L-3 + AC-3 (aralık) + AC-5
        self.assertTrue(any("Kaydı onaya gönderm |" in l for l in block))
        self.assertTrue(any("AC-3 " in l for l in block) and any("AC-5 " in l for l in block))
        self.assertFalse(any("Kayıt açma" in l for l in block))
        self.assertTrue(any(l.startswith("- eski satır") and "gönderme" in l for l in out))
        self.assertTrue(any(l.startswith("+ yeni satır") and "gönderm |" in l for l in out))

    def test_change_in_technical_operation_row_changes_only_ours(self):
        self.assertBoth(BASE, edit(BASE, "Sonraki kayıt kodunu alma", "Sonraki kayıt kodunu okuma"), False, True)

    def test_change_in_fields_table_changes_only_ours(self):
        self.assertBoth(BASE, edit(BASE, "en çok 120 karakter", "en çok 200 karakter"), False, True)

    def test_change_in_technical_criterion_changes_only_ours(self):
        self.assertBoth(BASE, edit(BASE, "sistem 503 döner", "sistem 504 döner"), False, True)

    def test_criterion_tag_from_technical_to_step_changes_both(self):
        new = edit(BASE, "503 döner · adım: teknik ·", "503 döner · adım: L-2 ·")
        out = self.assertBoth(BASE, new, False, False)
        self.assertIn("process_send: STEPS L-2", out)
        self.assertTrue(any("AC-4 " in l for l in step_block(out, "L-2")))

    def test_business_process_version_change_sends_whole_process_part(self):
        out = self.assertBoth(BASE, edit(BASE, "process-ornek · sürüm 3 ·", "process-ornek · sürüm 4 ·"), False, False)
        self.assertIn("process_send: WHOLE", out)
        self.assertTrue(any("TAMAMI gider" in l and "business_process" in l for l in out))
        self.assertEqual(len([l for l in out if l.startswith("  satır ")]), len(pf.parse_pack(BASE).process))

    def test_admin_fields_change_keeps_both_same(self):
        t = edit(BASE, "status: draft", "status: ready-for-dev")
        t = edit(t, "branch: feature/mod-0999-ornek", "branch: feature/baska-dal")
        t = edit(t, "started: 2026-01-05", "started: 2026-03-01")
        t = edit(t, "target: 2026-02-05", "target: 2026-04-01")
        self.assertBoth(BASE, t, True, True)
        self.assertBoth(BASE, edit(BASE, "target: 2026-02-05\n", ""), True, True)

    def test_other_frontmatter_field_counts(self):
        self.assertBoth(BASE, edit(BASE, "name: Örnek kayıt", "name: Örnek kayıtlar"), False, True)
        self.assertBoth(BASE, edit(BASE, "sürüm 2 · MUST", "sürüm 2 · SHOULD"), False, True)

    def test_section_7_change_keeps_both_same(self):
        self.assertBoth(BASE, edit(BASE, "öneri 5]", "öneri 3]"), True, True)

    def test_letter_case_change_in_bound_part_differs(self):
        self.assertBoth(BASE, edit(BASE, "Kapsam dışı: kaydın", "Kapsam dışı: Kaydın"), False, True)

    def test_punctuation_change_in_bound_part_differs(self):
        self.assertBoth(BASE, edit(BASE, "en çok 120 karakter", "en çok 120 karakter."), False, True)

    def test_letter_case_change_in_step_row_differs_in_both(self):
        self.assertBoth(BASE, edit(BASE, "| Kaydı onaylama |", "| kaydı onaylama |"), False, False)

    def test_swapping_two_operation_rows_differs(self):
        new = edit(BASE, OPS[0] + "\n" + OPS[1], OPS[1] + "\n" + OPS[0])
        out = self.assertBoth(BASE, new, False, False)
        self.assertIn("process_send: STEPS L-2, L-3", out)                # F4: yeri değişen her satırın adımı

    def test_moved_row_names_every_step_whose_line_moved(self):
        """F4: bir satır yer değiştirince arada kayan satırların adımları da gider; asla daha azı."""
        new = edit(edit(BASE, OPS[0] + "\n", ""), OPS[2], OPS[2] + "\n" + OPS[0])
        out = self.assertBoth(BASE, new, False, False)
        line = next(l for l in out if l.startswith("process_send: "))
        for k in ("L-2", "L-3", "L-4"):
            self.assertIn(k, line)
        # yalnız eklenen satır: öteki satırlar yer değiştirmiş sayılmaz
        added = edit(BASE, OPS[2], OPS[2] + "\n| L-4 | Kaydı reddetme | Onaylayıcı | `POST /x` | `records.reject` | DL-2 |")
        self.assertIn("process_send: STEPS L-4", diff(BASE, added))

    def test_conditional_section_row_change_changes_only_ours(self):
        self.assertBoth(BASE, edit(BASE, "kiracının saat dilimi", "kişinin saat dilimi"), False, True)

    def test_process_row_of_section_3_change_changes_both(self):
        out = self.assertBoth(BASE, edit(BASE, "L-5 → MOD-0001 (ek paket)", "L-5 → süreç sahibine soru"), False, False)
        self.assertIn("process_send: WHOLE", out)

    def test_moving_a_bound_line_into_section_1_differs(self):
        line = "- Kapsam dışı: kaydın arşivlenmesi → gelecek MVP\n"
        new = edit(edit(BASE, line, ""), "- L-4: onaylayıcı kaydı onaylar.\n", "- L-4: onaylayıcı kaydı onaylar.\n" + line)
        self.assertBoth(BASE, new, False, True)

    def test_list_step_expression_routes_to_each_listed_step(self):
        old = edit(BASE, "| L-4 | Kaydı onaylama |", "| L-2, L-4 | Kaydı onaylama |")
        out = self.assertBoth(old, edit(old, "Kaydı onaylama", "Kaydı onaylama ve kapatma"), False, False)
        self.assertIn("process_send: STEPS L-2, L-4", out)
        self.assertTrue(any("ve kapatma" in l for l in step_block(out, "L-2")))
        self.assertTrue(any("ve kapatma" in l for l in step_block(out, "L-4")))

    def test_range_step_expression_routes_to_each_step_of_the_range(self):
        out = self.assertBoth(BASE, edit(BASE, "kaydı etkin yapar", "kaydı etkin kılar"), False, False)
        self.assertIn("process_send: STEPS L-2, L-3, L-4", out)

    def test_unparsable_step_expression_touches_all_steps(self):
        old = edit(BASE, "| L-4 | Kaydı onaylama |", "| L-4 (onay) | Kaydı onaylama |")
        p = pf.parse_pack(old)
        row = next(i for i in p.process if i.kind == "işlem" and "Kaydı onaylama" in i.text)
        for k in ("L-2", "L-3", "L-4", "L-99"):
            self.assertTrue(row.steps.touches(k))
        out = self.assertBoth(old, edit(old, "Kaydı onaylama", "Kaydı onaylamak"), False, False)
        self.assertIn("process_send: WHOLE", out)
        # adım eki olmayan ölçüt de bütün adımlara dokunur (daha azına değil)
        no_tag = edit(BASE, "· adım: L-3 · dilim: DL-1 · test: görünüm", "· dilim: DL-1 · test: görünüm")
        self.assertTrue(next(i for i in pf.parse_pack(no_tag).process if i.label == "AC-5").steps.every)


class StepExpressions(unittest.TestCase):
    def test_range_and_list_step_expressions(self):
        cases = {"L-2": ("L-2",), "L-2–L-4": ("L-2", "L-3", "L-4"), "L-2, L-4": ("L-2", "L-4"),
                 "L-2 – L-3, L-5": ("L-2", "L-3", "L-5"), "SF-04–SF-06": ("SF-04", "SF-05", "SF-06"),
                 "L-9–L-11": ("L-9", "L-10", "L-11"), "HR-ON-1–HR-ON-2": ("HR-ON-1", "HR-ON-2")}
        for expr, keys in cases.items():
            with self.subTest(expr=expr):
                s = pf.parse_steps(expr)
                self.assertFalse(s.every)
                self.assertEqual(s.keys, keys)

    def test_uncertain_expressions_are_all_steps(self):
        for expr in ("", "<X-a>", "<X-a>–<X-b>", "L-2-L-4", "L-2–M-4", "L-4–L-2", "L-2, teknik", "L-2–", "L-02–L-3",
                     "L-2,,L-3", "L-1–L-999", "adım 2", "L-2–L-3–L-4"):
            with self.subTest(expr=expr):
                self.assertTrue(pf.parse_steps(expr).every)


# --------------------------------------------------------------------------------------------------- teknik paket, şablon
class TechnicalAndTemplate(Case):
    def test_technical_pack_has_no_process_part(self):
        t = technical_pack()
        p = pf.parse_pack(t)
        self.assertIsNone(p.process)
        self.assertIsNone(p.process_hash())
        rep = pf.fingerprint_report(p)
        self.assertTrue(rep[1].startswith("process: yok") and "süreç kısmı yok" in rep[1])
        out = diff(t, edit(t, "Sonraki kayıt kodunu alma", "Kayıt kodu alma"))
        self.assertEqual(out[:3], ["approval: DIFFERENT", "process: NONE", "process_send: NONE"])

    def test_pack_turning_technical_reports_removed_process_part(self):
        out = diff(BASE, technical_pack())
        self.assertEqual(out[:3], ["approval: DIFFERENT", "process: DIFFERENT", "process_send: REMOVED"])

    def test_unfilled_template_parses(self):
        p = pf.parse_pack(TEMPLATE.read_text(encoding="utf-8"))
        self.assertIsNotNone(p.process)
        self.assertTrue(all(i.steps.every for i in p.process))           # yer tutucu adımlar: bütün adımlar
        self.assertEqual(p.open_questions, 1)


# --------------------------------------------------------------------------------------------------- kapalı hata
MALFORMED = {
    "missing heading": lambda: edit(BASE, "## 2. Kapsam\n", ""),
    "no frontmatter": lambda: BASE.split("---\n", 2)[2],
    "frontmatter not closed": lambda: BASE.replace("\n---\n", "\n", 1),
    "not short-v1": lambda: edit(BASE, "pack_standard: short-v1", "pack_standard: kisa-v1"),
    "no pack_standard": lambda: edit(BASE, "pack_standard: short-v1\n", ""),
    "duplicated section": lambda: BASE + "\n## 3. Bağlar\nikinci\n",
    "unknown heading": lambda: edit(BASE, "## 3. Bağlar", "## 3. Bağlantılar"),
    "sections out of order": lambda: edit(edit(BASE, "## 2. Kapsam", "## X"), "## 3. Bağlar", "## 2. Kapsam").replace("## X", "## 3. Bağlar"),
    "level-1 heading": lambda: edit(BASE, "## 7. Açık kararlar", "# Ek\n\n## 7. Açık kararlar"),
    "sub-heading in section 7": lambda: edit(BASE, "## K-zaman. Zaman", "### K-zaman. Zaman\n\n## K-zaman. Zaman"),
    "indented heading": lambda: edit(BASE, "## 6. Teslim dilimleri", "  ## 6. Teslim dilimleri"),
    "table without rule row": lambda: edit(BASE, "| Adım | İşlem (iş diliyle) | Kim (rol) | Uç nokta | İzin anahtarı | Dilim |\n|---|---|---|---|---|---|\n",
                                           "| Adım | İşlem (iş diliyle) | Kim (rol) | Uç nokta | İzin anahtarı | Dilim |\n"),
    "table cell count differs": lambda: edit(BASE, OPS[1], OPS[1] + " fazla |"),
    "rule-like data row": lambda: edit(BASE, OPS[1], OPS[1] + "\n| - | - | - | - | - | - |"),
    "text right after a table": lambda: edit(BASE, OPS[3], OPS[3] + "\ndevam eden satır"),
    "table without leading pipe": lambda: edit(BASE, "- Kapsam: kayıt", "a | b\n--- | ---\nL-2 | x\n\n- Kapsam: kayıt"),
    "unclosed fence": lambda: edit(BASE, "## 6. Teslim dilimleri", "```\n## 6. Teslim dilimleri"),
    "html comment": lambda: edit(BASE, "## 2. Kapsam", "<!-- gizli -->\n## 2. Kapsam"),
    "setext underline": lambda: edit(BASE, "- Kapsam: kayıt", "Başlık\n---\n- Kapsam: kayıt"),
    "non-criterion line in section 5": lambda: edit(BASE, ACS[0], ACS[0] + "\n  devam eden ölçüt cümlesi"),
    "duplicated criterion id": lambda: edit(BASE, ACS[0], ACS[0] + "\n" + ACS[0]),
    "no operations table": lambda: edit(BASE, "| Adım | İşlem (iş diliyle) |", "| Adim | İşlem (iş diliyle) |"),
    "second step table": lambda: BASE + "\n## K-ekran. Ekran\n| Adım | Soru |\n|---|---|\n| L-2 | x |\n",
    "two process rows": lambda: edit(BASE, PROCESS_ROW, PROCESS_ROW + "\n" + PROCESS_ROW),
    "missing business_process": lambda: re.sub(r"(?m)^business_process: .*\n", "", BASE),
    "unknown business_process form": lambda: set_front(BASE, "business_process", "SUR-HCM-01 adım 1-3"),
    "process cited but no step rows": lambda: set_front(technical_pack(), "business_process", "mvp-9/process-ornek · sürüm 3 · adım L-2"),
    "technical cited but step rows": lambda: set_front(BASE, "business_process", "yok — teknik — altyapı"),
    "indented frontmatter line": lambda: edit(BASE, "domain: example-domain", "domain:\n  - example-domain"),
    "duplicated frontmatter key": lambda: edit(BASE, "domain: example-domain", "domain: example-domain\ndomain: other"),
    "lone carriage return": lambda: edit(BASE, "Kapsam: kayıt", "Kapsam:\rkayıt"),
}


class FailClosed(Case):
    def test_malformed_inputs_fail_closed(self):
        for name, make in MALFORMED.items():
            with self.subTest(case=name):
                with self.assertRaises(pf.PackError):
                    pf.parse_pack(make())

    def test_missing_heading_names_the_heading(self):
        with self.assertRaises(pf.PackError) as cm:
            pf.parse_pack(edit(BASE, "## 2. Kapsam\n", ""))
        self.assertIn("bölüm başlığı yok: `## 2. Kapsam`", str(cm.exception))

    def test_cli_error_exit_and_no_fingerprint_printed(self):
        with tempfile.TemporaryDirectory() as d:
            for name, make in MALFORMED.items():
                with self.subTest(case=name):
                    path = Path(d, "MOD-0999-ornek.md")
                    with open(path, "w", encoding="utf-8", newline="") as f:
                        f.write(make())
                    for argv in (["fingerprint", str(path)], ["sheet", str(path)], ["diff", str(path), str(path)]):
                        r = run_cli(*argv)
                        self.assertEqual(r.returncode, 2, (argv, r.stderr))
                        self.assertEqual(r.stdout, b"", argv)
                        self.assertIn("hata:", r.stderr.decode("utf-8"))

    def test_cli_unreadable_file_and_bad_arguments_exit_2(self):
        with tempfile.TemporaryDirectory() as d:
            bad = Path(d, "MOD-0999-ornek.md")
            bad.write_bytes(b"\xff\xfe bozuk")
            for argv in (["fingerprint", str(bad)], ["fingerprint", str(Path(d, "yok.md"))], ["fingerprint"],
                         ["bilinmeyen"], [], ["diff", str(bad)], ["diff", "--base", "HEAD", "a.md", "b.md"]):
                with self.subTest(argv=argv):
                    r = run_cli(*argv)
                    self.assertEqual(r.returncode, 2)
                    self.assertEqual(r.stdout, b"")


# --------------------------------------------------------------------------------------------------- komut satırı
def run_cli(*argv: str, cwd: str | None = None) -> subprocess.CompletedProcess:
    env = {**os.environ, "PYTHONDONTWRITEBYTECODE": "1"}
    return subprocess.run([sys.executable, str(TOOL), *argv], capture_output=True, cwd=cwd, env=env, timeout=120)


class CommandLine(Case):
    def setUp(self):
        self._d = tempfile.TemporaryDirectory()
        self.addCleanup(self._d.cleanup)
        self.dir = Path(self._d.name)

    def put(self, name: str, text: str) -> str:
        p = self.dir / name
        p.write_text(text, encoding="utf-8")
        return str(p)

    def test_fingerprint_prints_two_values_and_line_counts(self):
        r = run_cli("fingerprint", self.put("MOD-0999-ornek.md", BASE))
        self.assertEqual(r.returncode, 0, r.stderr)
        out = r.stdout.decode("utf-8").splitlines()
        a, p = fp(BASE)
        self.assertEqual(out[0], f"approval: {a} · {len(pf.parse_pack(BASE).approval)} satır")
        self.assertEqual(out[1], f"process: {p} · {len(pf.parse_pack(BASE).process)} satır")
        r = run_cli("fingerprint", self.put("MOD-0998-teknik.md", technical_pack()))
        self.assertEqual(r.returncode, 0)
        self.assertIn("süreç kısmı yok", r.stdout.decode("utf-8"))

    def test_hash_is_sha256_of_selected_lines(self):
        p = pf.parse_pack(BASE)
        self.assertEqual(p.approval_hash(), hashlib.sha256("".join(t + "\n" for _n, t in p.approval).encode()).hexdigest())
        self.assertNotIn("status: draft", [t for _n, t in p.approval])
        self.assertIn("## 1. Ne ve neden", [t for _n, t in p.approval])          # başlık sayılır, gövdesi değil
        self.assertNotIn("Kayıtları açar ve onaya götürür. Roller: kayıt sorumlusu, onaylayıcı.", [t for _n, t in p.approval])

    def test_diff_exit_zero_same_and_different(self):
        a = self.put("MOD-0999-a.md", BASE)
        b = self.put("MOD-0999-b.md", edit(BASE, "öneri 5]", "öneri 3]"))
        c = self.put("MOD-0999-c.md", edit(BASE, "Kayıt açma", "Kayıt oluşturma"))
        r = run_cli("diff", a, b)
        self.assertEqual(r.returncode, 0)
        self.assertEqual(r.stdout.decode("utf-8").splitlines()[:2], ["approval: SAME", "process: SAME"])
        r = run_cli("diff", a, c)
        self.assertEqual(r.returncode, 0)
        self.assertEqual(r.stdout.decode("utf-8").splitlines()[:3],
                         ["approval: DIFFERENT", "process: DIFFERENT", "process_send: STEPS L-2"])

    def test_diff_against_a_git_ref_is_read_only(self):
        repo = self.dir / "repo"
        repo.mkdir()
        git = ["git", "-C", str(repo), "-c", "user.name=t", "-c", "user.email=t@example.invalid"]
        subprocess.run(git + ["init", "-q"], check=True)
        pack = repo / "MOD-0999-ornek.md"
        pack.write_text(BASE, encoding="utf-8")
        subprocess.run(git + ["add", pack.name], check=True)
        subprocess.run(git + ["commit", "-q", "-m", "taban"], check=True)
        head = subprocess.run(git + ["rev-parse", "HEAD"], capture_output=True, text=True, check=True).stdout.strip()
        pack.write_text(edit(BASE, "Kaydı onaylama", "Kaydı onaylama işlemi"), encoding="utf-8")
        r = run_cli("diff", "--base", "HEAD", str(pack))
        self.assertEqual(r.returncode, 0, r.stderr)
        self.assertEqual(r.stdout.decode("utf-8").splitlines()[:3],
                         ["approval: DIFFERENT", "process: DIFFERENT", "process_send: STEPS L-4"])
        after = subprocess.run(git + ["rev-parse", "HEAD"], capture_output=True, text=True, check=True).stdout.strip()
        self.assertEqual(head, after)
        status = subprocess.run(git + ["status", "--porcelain"], capture_output=True, text=True, check=True).stdout
        self.assertEqual(status.strip(), "M MOD-0999-ornek.md")
        for ref in ("yok-boyle-ref", "-x", "HEAD:x"):
            with self.subTest(ref=ref):
                r = run_cli("diff", "--base", ref, str(pack))
                self.assertEqual(r.returncode, 2)
                self.assertEqual(r.stdout, b"")


# --------------------------------------------------------------------------------------------------- uyum dökümü
class Sheet(Case):
    def setUp(self):
        self._d = tempfile.TemporaryDirectory()
        self.addCleanup(self._d.cleanup)
        self.dir = Path(self._d.name)
        self.pack = self.dir / "MOD-0999-ornek.md"
        self.pack.write_text(BASE, encoding="utf-8")

    def sheet(self, *extra: str) -> subprocess.CompletedProcess:
        return run_cli("sheet", str(self.pack), *extra)

    def test_sheet_is_deterministic_and_its_hash_stable(self):
        r1, r2 = self.sheet(), self.sheet()
        self.assertEqual(r1.returncode, 0, r1.stderr)
        self.assertEqual(r1.stdout, r2.stdout)
        lines = r1.stdout.decode("utf-8").rstrip("\n").split("\n")
        self.assertTrue(lines[-1].startswith("uyum dökümü SHA-256: "))
        body = lines[:-1]
        self.assertEqual(lines[-1].split(": ")[1], hashlib.sha256(("\n".join(body) + "\n").encode("utf-8")).hexdigest())
        # padding-only edit leaves the sheet identical; a step-row edit changes its hash
        self.pack.write_text(edit(BASE, "| L-2 | Kayıt açma |", "|  L-2  |  Kayıt açma  |"), encoding="utf-8")
        self.assertEqual(self.sheet().stdout, r1.stdout)
        self.pack.write_text(edit(BASE, "`records.create`", "`records.add`"), encoding="utf-8")
        self.assertNotEqual(self.sheet().stdout.splitlines()[-1], r1.stdout.splitlines()[-1])

    def test_sheet_rows_follow_the_review_request_shape(self):
        lines = self.sheet().stdout.decode("utf-8").split("\n")
        self.assertEqual(lines[0], "Uyum dökümü (adım → işlem → izin → ölçüt; işlem başına bir satır)")     # F7
        self.assertEqual(lines[1], "| Adım | İşlem (iş diliyle) | Kim (rol) | İzin anahtarı | Kabul ölçütü |")
        rows = [l for l in lines if l.startswith("| L-")]
        self.assertEqual(rows, [
            "| L-2 | Kayıt açma | Kayıt sorumlusu | `records.create` | AC-1, AC-3 |",
            "| L-3 | Kaydı onaya gönderme | Kayıt sorumlusu | `records.submit` | AC-3, AC-5 |",
            "| L-4 | Kaydı onaylama | Onaylayıcı | `records.approve` | AC-2, AC-3 |"])
        self.assertFalse(any("süreçte" in l or "Onay durağı" in l for l in lines))
        self.assertIn("Pakette kapsanmayan adımlar: L-5 → MOD-0001 (ek paket)", lines)
        self.assertIn("Açık soru sayısı: 1", lines)
        self.assertIn("Teknik satırlar (adım taşımaz; bakılmaz): Sonraki kayıt kodunu alma, AC-4", lines)

    def test_process_option_is_gone(self):
        """Süreç belgesi okuyucusu kaldırıldı: `sheet --process` kullanım hatasıdır (çıkış 2, boş çıktı)."""
        other = self.dir / "process-ornek.md"
        other.write_text("Sınıf: Internal · Sürüm: 3\n", encoding="utf-8")
        r = self.sheet("--process", str(other))
        self.assertEqual((r.returncode, r.stdout), (2, b""))
        self.assertFalse(hasattr(pf, "approval_stops"))

    def test_technical_pack_gets_no_sheet(self):
        self.pack.write_text(technical_pack(), encoding="utf-8")
        r = self.sheet()
        self.assertEqual(r.returncode, 1)
        self.assertEqual(r.stdout, b"")


# --------------------------------------------------------------------------------------------------- kırmızı takım düzeltmeleri
HIDDEN_ROW = "| L-9 | Kaydı silme | Onaylayıcı | `DELETE /api/records/{id}` | `records.delete` | DL-1 |"
OPS_HEAD = "| Adım | İşlem (iş diliyle) | Kim (rol) | Uç nokta | İzin anahtarı | Dilim |\n|---|---|---|---|---|---|\n"


def after_ops(extra: str) -> str:
    return edit(BASE, OPS[3] + "\n", OPS[3] + "\n\n" + extra)


class HiddenStructure(Case):
    """F1: adım taşıyan satır şablonda olmayan yapıda saklanamaz: kapalı hata, özet yok."""

    def assertRejected(self, text: str, word: str):
        with self.assertRaises(pf.PackError) as cm:
            pf.parse_pack(text)
        self.assertIn(word, str(cm.exception))

    def test_hidden_operations_table_in_a_blockquote_fails_closed(self):
        self.assertRejected(after_ops("".join("> " + l + "\n" for l in (OPS_HEAD + HIDDEN_ROW).split("\n") if l)),
                            "alıntı")

    def test_hidden_operations_table_in_a_fence_fails_closed(self):
        for fence in ("    ```", "```", "~~~", "  ```text"):
            with self.subTest(fence=fence):
                self.assertRejected(after_ops(f"{fence}\n{OPS_HEAD}{HIDDEN_ROW}\n{fence.strip()[:3]}\n"), "kod çiti")

    def test_hidden_operations_table_under_another_header_fails_closed(self):
        self.assertRejected(after_ops(OPS_HEAD.replace("| Adım |", "| Aşama |") + HIDDEN_ROW + "\n"), "şablonda olmayan tablo")

    def test_indented_template_table_fails_closed(self):
        """Dört boşluk girintili İşlemler tablosu okuyucuya kod bloğudur, tablo değil: araç onu tablo diye okumaz."""
        block = OPS_HEAD + "\n".join(OPS)
        self.assertRejected(edit(BASE, block, "\n".join("    " + l for l in block.split("\n"))), "sütun 0")

    def test_other_out_of_template_structures_fail_closed(self):
        cases = {
            "indented table rows": after_ops("".join("  " + l + "\n" for l in (OPS_HEAD + HIDDEN_ROW).split("\n") if l)),
            "html block": after_ops("<table><tr><td>L-9</td></tr></table>\n"),
            "second Nesne table": after_ops("| Nesne | Tür | Açıklama | Dilim |\n|---|---|---|---|\n| `X` | varlık | x | DL-1 |\n"),
            "table in section 2": edit(BASE, "- Kapsam: kayıt", "| a | b |\n|---|---|\n| L-9 | x |\n\n- Kapsam: kayıt"),
            "table in section 1": edit(BASE, "- L-2: kayıt", "| a | b |\n|---|---|\n| L-9 | x |\n\n- L-2: kayıt"),
            "second table in section 3": edit(BASE, "## 4. Sözleşme", "| Kaynak | Atıf |\n|---|---|\n| x | y |\n\n## 4. Sözleşme"),
            "second table in section 6": edit(BASE, "## 7. Açık kararlar", "| dilim | ad |\n|---|---|\n| DL-3 | x |\n\n## 7. Açık kararlar"),
            "other table in K section": BASE + "\n| Adım | Soru |\n|---|---|\n| L-9 | x |\n",
            "blockquote in K section": BASE + "\n> | L-9 | x |\n",
        }
        for name, text in cases.items():
            with self.subTest(case=name):
                with self.assertRaises(pf.PackError):
                    pf.parse_pack(text)

    def test_template_and_conditional_example_still_parse(self):
        pf.parse_pack(TEMPLATE.read_text(encoding="utf-8"))
        cond = (REPO / ".ees" / "standards" / "module-pack-conditional.md").read_text(encoding="utf-8")
        example = cond.split("```markdown\n", 1)[1].split("\n```", 1)[0]
        text = set_front(BASE.split("\n## K-zaman.")[0].rstrip("\n") + "\n\n" + example + "\n", "conditional", "[zaman]")
        p = pf.parse_pack(text)
        self.assertTrue(any("ISO hafta-yılı" in t for _n, t in p.approval))


class ExactProcessRow(Case):
    """F2: süreç kısmı varken bölüm 3'te ilk hücresi tam `Süreç` olan tek satır gerekir."""

    def test_process_part_requires_the_exact_surec_row(self):
        variants = {"Süreç belgesi": "Süreç belgesi", "Process": "Process", "lowercase": "süreç", "bold": "**Süreç**",
                    "cyrillic": "\u0421üreç", "nfd": unicodedata.normalize("NFD", "Süreç")}
        for name, cell in variants.items():
            with self.subTest(variant=name):
                text = edit(BASE, "| Süreç | `mvp-9", f"| {cell} | `mvp-9")
                with self.assertRaises(pf.PackError) as cm:
                    pf.parse_pack(text)
                self.assertIn("tam `Süreç`", str(cm.exception))
        with self.assertRaises(pf.PackError):
            pf.parse_pack(edit(BASE, PROCESS_ROW + "\n", ""))
        self.assertIsNone(pf.parse_pack(technical_pack()).process)     # teknik pakette Süreç satırı gerekmez


class ForbiddenCharacters(Case):
    """F3: denetim karakteri ve Unicode satır/paragraf ayırıcısı, hariç alanda bile, kapalı hatadır."""

    CHARS = [chr(c) for c in list(range(0x00, 0x09)) + [0x0B, 0x0C] + list(range(0x0E, 0x20)) + [0x7F, 0x85, 0x2028, 0x2029]]

    def test_control_and_separator_characters_fail_closed(self):
        for ch in self.CHARS:
            for where in ("branch: feature/mod-0999-ornek", "Kayıtları açar", "öneri 5]"):
                with self.subTest(char=f"U+{ord(ch):04X}", where=where):
                    with self.assertRaises(pf.PackError) as cm:
                        pf.parse_pack(edit(BASE, where, where[:4] + ch + where[4:]))
                    self.assertIn(f"U+{ord(ch):04X}", str(cm.exception))
        with tempfile.TemporaryDirectory() as d:
            path = Path(d, "MOD-0999-ornek.md")
            with open(path, "w", encoding="utf-8", newline="") as f:
                f.write(edit(BASE, "branch: feature/mod-0999-ornek", "branch: feature/x\u2028golden_reference: compact"))
            r = run_cli("fingerprint", str(path))
            self.assertEqual((r.returncode, r.stdout), (2, b""))


class BrokenStdout(unittest.TestCase):
    """F6: kapalı ya da kırık standart çıktı: çıkış 2, iz (traceback) yok; 1 yalnız teknik paket dökümü içindir."""

    def test_closed_or_broken_stdout_exits_2_without_traceback(self):
        with tempfile.TemporaryDirectory() as d:
            path = Path(d, "MOD-0999-ornek.md")
            path.write_text(BASE, encoding="utf-8")
            for cmd in ("fingerprint", "sheet"):
                with self.subTest(cmd=cmd, mode="closed fd"):
                    r = subprocess.run(["/bin/sh", "-c", f'"{sys.executable}" "{TOOL}" {cmd} "{path}" >&-'],
                                       capture_output=True, timeout=120, env={**os.environ, "PYTHONDONTWRITEBYTECODE": "1"})
                    self.assertEqual(r.returncode, 2)
                    self.assertNotIn(b"Traceback", r.stderr)
                with self.subTest(cmd=cmd, mode="closed pipe"):
                    p = subprocess.Popen([sys.executable, str(TOOL), cmd, str(path)], stdout=subprocess.PIPE,
                                         stderr=subprocess.PIPE, env={**os.environ, "PYTHONDONTWRITEBYTECODE": "1"})
                    p.stdout.close()
                    err = p.stderr.read()
                    p.stderr.close()
                    self.assertEqual(p.wait(timeout=120), 2)
                    self.assertNotIn(b"Traceback", err)


# --------------------------------------------------------------------------------------------------- ikinci araç, tur 1
def template_headers(text: str) -> set:
    """Şablon metninden (araçtan bağımsız) her tablonun (bölüm, başlık hücreleri)."""
    out, sec, lines = set(), None, text.split("\n")
    for k, l in enumerate(lines):
        if l.startswith("## "):
            sec = l.strip()
        elif l.startswith("|") and k + 1 < len(lines) and set(lines[k + 1].strip()) <= set("|-: ") and "-" in lines[k + 1] \
                and not (k > 0 and lines[k - 1].startswith("|")):
            out.add((sec, tuple(_cells(l))))
    return out


def reshape_table(text: str, heading: str, first: str, fn) -> str:
    """Bölümdeki ilk hücresi `first` olan tablonun her satırına fn(hücreler, satır sırası) uygular."""
    lines = text.split("\n")
    s, e = _section_bounds(lines, heading)
    at = [k for k in range(s + 1, e) if lines[k].startswith("|") and _cells(lines[k])[0] == first
          and not lines[k - 1].startswith("|")]
    assert len(at) == 1, (heading, first)
    k = at[0]
    while k < e and lines[k].startswith("|"):
        lines[k] = "| " + " | ".join(fn(_cells(lines[k]), k - at[0])) + " |"
        k += 1
    return "\n".join(lines)


class SecondToolRound1(Case):
    def test_g1_swap_with_an_edit_names_both_steps(self):
        """G1: iki işlem satırı yer değiştirip biri de düzeltilince ikisinin adımı da gider (asla daha azı)."""
        new = edit(BASE, OPS[0] + "\n" + OPS[1], OPS[1] + "\n" + OPS[0].replace("Kayıt açma", "Kayıt açma işlemi"))
        out = self.assertBoth(BASE, new, False, False)
        line = next(l for l in out if l.startswith("process_send: "))
        self.assertTrue(line == "process_send: WHOLE" or ("L-2" in line and "L-3" in line), line)
        # iki ayrı satırda iki düzeltme: aradaki satırlar da gider (eşleşme kesin değil)
        two = edit(edit(BASE, "Kayıt açma", "Kayıt açma işlemi"), "Kaydı onaylama", "Kaydı onaylama işlemi")
        line = next(l for l in diff(BASE, two) if l.startswith("process_send: "))
        self.assertTrue(line == "process_send: WHOLE" or all(k in line for k in ("L-2", "L-3", "L-4")), line)

    def test_g2_template_headers_are_the_tools_headers(self):
        """G2: aracın beklediği başlıklar şablonun ve koşullu bölüm örneğinin başlıklarıyla birebir aynı (sapma olamaz)."""
        tool = {(sec, h) for sec, d in pf.SECTION_TABLES.items() for h in d.values()}
        self.assertEqual(template_headers(TEMPLATE.read_text(encoding="utf-8")), tool)
        cond = (REPO / ".ees" / "standards" / "module-pack-conditional.md").read_text(encoding="utf-8")
        example = cond.split("```markdown\n", 1)[1].split("\n```", 1)[0]
        self.assertEqual({h for _s, h in template_headers(example)}, {pf.K_TABLE_HEADER})

    def test_g2_table_with_a_non_template_header_fails_closed(self):
        """G2: izinli her tablo tam başlık satırıyla ölçülür: ikinci hücre yanlış, fazla sütun, eksik sütun → kapalı hata."""
        cases = {"reviewer Nesne | Adım": after_ops("| Nesne | Adım |\n|---|---|\n| Silme | L-9 |\n")}
        targets = [(sec, first) for sec, d in pf.SECTION_TABLES.items() for first in d] + [("## K-zaman. Zaman", "Soru")]
        for sec, first in targets:
            cases[f"{first}: wrong second cell"] = reshape_table(BASE, sec, first,
                                                                 lambda c, k: [c[0], "Başka"] + c[2:] if k == 0 else c)
            cases[f"{first}: extra column"] = reshape_table(BASE, sec, first,
                                                            lambda c, k: c + (["Adım"] if k == 0 else ["---"] if k == 1 else ["L-9"]))
            cases[f"{first}: missing column"] = reshape_table(BASE, sec, first, lambda c, k: c[:-1])
        for name, text in cases.items():
            with self.subTest(case=name):
                self.assertNotEqual(text, BASE)
                with self.assertRaises(pf.PackError) as cm:
                    pf.parse_pack(text)
                self.assertRegex(str(cm.exception), "şablonda olmayan tablo başlığı|İşlemler")

    def test_g3_unsupported_frontmatter_forms_fail_closed(self):
        """G3: künyenin her satırı (yönetim alanları dahil) desteklenen tek satırlık biçimde olmalı."""
        bad = {"status": ["[draft", '"draft', "'draft'", "|", ">-", "&a draft", "*a", "!!str draft", "{a: b}", "draft # not",
                          "draft]", "- draft"],
               "conditional": ["[zaman", "[zaman]]", "[zaman, [para]]", "[zaman,]", '["zaman"]'],
               "name": ["Örnek {kayıt}", "Örnek\tkayıt"]}
        for key, values in bad.items():
            for v in values:
                with self.subTest(key=key, value=v):
                    with self.assertRaises(pf.PackError):
                        pf.parse_pack(re.sub(rf"(?m)^{key}: .*$", lambda _m: f"{key}: {v}", BASE, count=1))
        with self.assertRaises(pf.PackError):
            pf.parse_pack(edit(BASE, "status: draft", "status:draft"))
        # desteklenen biçimler ve şablonun kendi künyesi (yorum satırı dahil) geçer
        for v in ("[]", "[zaman]", "[ zaman , para ]"):
            pf.parse_pack(set_front(BASE, "conditional", v))
        pf.parse_pack(edit(BASE, "name: Örnek kayıt", "name: Müşteri'nin kaydı"))
        pf.parse_pack(TEMPLATE.read_text(encoding="utf-8"))

    def test_g4_non_ascii_digits_touch_all_steps(self):
        """G4: yalnız ASCII rakam; başka rakam biçimi kesin değildir → bütün adımlar (çevrilmez)."""
        for expr in ("P-١–P-٢", "P-١", "L-٤", "L-2–L-٤", "L-२"):
            with self.subTest(expr=expr):
                self.assertTrue(pf.parse_steps(expr).every)
        old = edit(BASE, "| L-4 | Kaydı onaylama |", "| L-٤ | Kaydı onaylama |")
        out = self.assertBoth(old, edit(old, "Kaydı onaylama", "Kaydı onaylamak"), False, False)
        self.assertIn("process_send: WHOLE", out)

    def test_b4_key_prefix_must_be_letters(self):
        """B4: önek yalnız harf (Unicode L; Türkçe dahil) ve `-`; üst simge, daireli, Roma rakamı → bütün adımlar."""
        for expr in ("P²-1", "P①-1", "Pⅳ-1", "P1-2", "P_-1", "P-1²", "U\u0308-1"):
            with self.subTest(expr=expr):
                self.assertTrue(pf.parse_steps(expr).every)
        self.assertEqual(pf.parse_steps("ÇĞİÖŞÜ-3").keys, ("ÇĞİÖŞÜ-3",))
        self.assertEqual(pf.parse_steps("Süreç-Onay-1–Süreç-Onay-2").keys, ("Süreç-Onay-1", "Süreç-Onay-2"))
        old = edit(BASE, "| L-4 | Kaydı onaylama |", "| P²-1 | Kaydı onaylama |")
        out = self.assertBoth(old, edit(old, "Kaydı onaylama", "Kaydı onaylamak"), False, False)
        self.assertIn("process_send: WHOLE", out)

    def test_g5_every_control_character_fails_closed(self):
        """G5: Cc sınıfının hepsi (sekme ve LF hariç; CR yalnız LF'den önce) ve U+2028/2029, hariç bölümde bile."""
        chars = [chr(c) for c in range(0x110000) if unicodedata.category(chr(c)) == "Cc" and c not in (9, 10, 13)]
        self.assertEqual(len(chars), 62)
        for ch in chars + ["\u2028", "\u2029", "\r"]:
            with self.subTest(char=f"U+{ord(ch):04X}"):
                with self.assertRaises(pf.PackError):
                    pf.parse_pack(edit(BASE, "Kayıtları açar", "Kayıt" + ch + "ları açar"))
        pf.parse_pack(BASE.replace("\n", "\r\n"))                                  # CRLF geçer
        with tempfile.TemporaryDirectory() as d:
            pack = Path(d, "MOD-0999-ornek.md")
            with open(pack, "w", encoding="utf-8", newline="") as f:
                f.write(edit(BASE, "Kayıtları açar", "Kayıtları\u009b açar"))
            for cmd in ("fingerprint", "sheet"):
                r = run_cli(cmd, str(pack))
                self.assertEqual((r.returncode, r.stdout), (2, b""), cmd)

    def test_none_forms_without_inner_colon(self):
        """Künye değerinde `: ` ya da sonda `:` yok: yeni "yok" biçimleri geçer, eski iki noktalılar çıkış 2."""
        tech = technical_pack()
        addon = set_front(tech, "business_process", "yok — ek paket — MOD-0001")
        for t in (tech, addon):
            self.assertIsNone(pf.parse_pack(t).process)
        for v in ("yok — teknik: kayıt kodu altyapısı", "yok — ek paket: MOD-0001"):
            with self.subTest(old=v):
                with self.assertRaises(pf.PackError) as cm:
                    pf.parse_pack(set_front(tech, "business_process", v))
                self.assertIn("künye satır", str(cm.exception))
        for key, v in (("name", "Örnek: kayıt"), ("service", "Example.Service:"), ("domain", "a: b: c")):
            with self.subTest(key=key, value=v):
                with self.assertRaises(pf.PackError):
                    pf.parse_pack(set_front(BASE, key, v))
        pf.parse_pack(set_front(BASE, "name", "Örnek:kayıt"))                      # boşluksuz iki nokta düz değerdir
        with tempfile.TemporaryDirectory() as d:
            path = Path(d, "MOD-0999-ornek.md")
            path.write_text(set_front(tech, "business_process", "yok — teknik: altyapı"), encoding="utf-8")
            r = run_cli("fingerprint", str(path))
            self.assertEqual((r.returncode, r.stdout), (2, b""))

    def test_sweep_fence_that_could_swallow_a_section_fails_closed(self):
        """Tarama: bölüm 7'de ya da girintili kod çiti sonraki `K-` bölümünü yutup hariç kısma katabilirdi."""
        swallow = edit(edit(BASE, "## K-zaman. Zaman", "    ```\n## K-zaman. Zaman"), "| Hangi saat dilimi?", "| Hangi saat dilimi?")
        for text in (swallow + "```\n", edit(BASE, "| 1 | [AÇIK SORU", "```\nx\n```\n\n| 1 | [AÇIK SORU"),
                     edit(BASE, "## 1. Ne ve neden", "```\nnot\n```\n\n## 1. Ne ve neden")):
            with self.assertRaises(pf.PackError):
                pf.parse_pack(text)



class UniversalQuoteAndHtmlGuard(Case):
    """Alıntı içindeki tablo satırı ve HTML bloğu dosyanın HER yerinde kapalı hatadır (künye–bölüm 1 arası, bölüm 1 ve 7)."""
    QUOTED = "".join("> " + l + "\n" for l in (OPS_HEAD + HIDDEN_ROW).split("\n") if l)
    HTML = ("<table>\n<tr><th>Adım</th><th>İşlem (iş diliyle)</th></tr>\n<tr><td>L-9</td><td>Kaydı silme</td></tr>\n"
            "</table>\n")

    def assertRejected(self, text: str, word: str):
        with self.assertRaises(pf.PackError) as cm:
            pf.parse_pack(text)
        self.assertIn(word, str(cm.exception))

    def test_quoted_operations_table_in_the_preamble_fails_closed(self):
        self.assertRejected(edit(BASE, "## 1. Ne ve neden", self.QUOTED + "\n## 1. Ne ve neden"), "içinde tablo satırı")

    def test_quoted_operations_table_in_section_1_fails_closed(self):
        self.assertRejected(edit(BASE, "- L-2: kayıt", self.QUOTED + "\n- L-2: kayıt"), "içinde tablo satırı")

    def test_quoted_operations_table_in_section_7_fails_closed(self):
        self.assertRejected(edit(BASE, "## K-zaman. Zaman", ">> " + HIDDEN_ROW + "\n\n## K-zaman. Zaman"), "içinde tablo satırı")

    def test_html_table_in_the_preamble_fails_closed(self):
        self.assertRejected(edit(BASE, "## 1. Ne ve neden", self.HTML + "\n## 1. Ne ve neden"), "HTML tablo etiketi")
        self.assertRejected(edit(BASE, "## 1. Ne ve neden", "> <div>\n\n## 1. Ne ve neden"), "HTML bloğu")

    def test_plain_blockquote_note_in_the_preamble_is_accepted(self):
        note = ("> **Not (sil).** Kurallar: `.ees/standards/module-pack.md`. Değer uydurulmaz: `yok — teknik — <gerekçe>`.\n"
                "> <Amaç, bir cümle.> yer tutucu metin HTML değildir.\n\n")
        p = pf.parse_pack(edit(BASE, "## 1. Ne ve neden", note + "## 1. Ne ve neden"))
        self.assertIsNotNone(p.process)
        tmpl = pf.parse_pack(TEMPLATE.read_text(encoding="utf-8"))           # şablonun iki notu da geçer
        self.assertIsNotNone(tmpl.process)


class ContainerGuard(Case):
    """Liste, alıntı ve dipnot önekleri (her sıra ve derinlikte) soyulduktan sonra tablo satırı ya da HTML bloğu kapalı hatadır;
    HTML tablo etiketleri satırın her yerinde (kod aralığı dahil) kapalı hatadır."""
    HTML_ROW = "<table><tr><td>L-9</td><td>Kaydı silme</td></tr></table>"

    def assertRejected(self, text: str, pattern: str):
        with self.assertRaises(pf.PackError) as cm:
            pf.parse_pack(text)
        self.assertRegex(str(cm.exception), pattern)

    def test_html_table_in_a_list_item_in_section_1_fails_closed(self):
        self.assertRejected(edit(BASE, "- L-2: kayıt", "- " + self.HTML_ROW + "\n- L-2: kayıt"), "HTML tablo etiketi")

    def test_html_table_in_a_list_item_in_section_2_fails_closed(self):
        self.assertRejected(edit(BASE, "- Kapsam: kayıt", "- " + self.HTML_ROW + "\n- Kapsam: kayıt"), "HTML tablo etiketi")

    def test_html_table_in_a_list_item_in_the_preamble_fails_closed(self):
        self.assertRejected(edit(BASE, "## 1. Ne ve neden", "- " + self.HTML_ROW + "\n\n## 1. Ne ve neden"), "HTML tablo etiketi")

    def test_nested_containers_fail_closed(self):
        cases = {"- > <table>": "- > <table>", "> - | a | b |": "> - | L-9 | b |", "* + > - | x |": "* + > - | L-9 |",
                 "1. | Adım | …": "1. " + OPS_HEAD.split("\n")[0], "2) | L-9 |": "2) | L-9 | x |",
                 "- > <div>": "- > <div>", "[^1]: | L-9 |": "[^1]: | L-9 | x |", "- ```": "- ```\n  x\n  ```"}
        for name, line in cases.items():
            for where in ("- L-2: kayıt", "- Kapsam: kayıt", "| 1 | [AÇIK SORU"):
                with self.subTest(case=name, where=where):
                    text = edit(BASE, where, line + "\n\n" + where) if where.startswith("|") else edit(BASE, where, line + "\n" + where)
                    self.assertRejected(text, "HTML|tablo|kod çiti|alıntı")

    def test_table_tags_anywhere_in_a_line_fail_closed(self):
        for line in ("metin <TABLE> devam", 'not <td class="x">L-9</td> son', "bir `<tr>` kod aralığında", "son </Tr>",
                     "<colgroup><col span=2></colgroup>", "<caption>x</caption>", "<thead>", "a<tbody/>b"):
            for where in ("Kayıtları açar", "- Kapsam: kayıt", "öneri 5]"):
                with self.subTest(line=line, where=where):
                    self.assertRejected(edit(BASE, where, where + " " + line), "HTML tablo etiketi")
        self.assertRejected(edit(BASE, "name: Örnek kayıt", "name: Örnek <td>"), "HTML tablo etiketi")

    def test_table_needs_a_blank_line_or_heading_before_it(self):
        self.assertRejected(edit(BASE, "İşlemler\n\n| Adım", "İşlemler\n| Adım"), "tablodan hemen önce")
        self.assertRejected(edit(BASE, "## 6. Teslim dilimleri\n\n| dilim", "## 6. Teslim dilimleri\n\n- not\n| dilim"),
                            "tablodan hemen önce")                     # listenin tembel devamı sayılabilir

    def test_plain_list_items_with_inline_code_and_placeholders_pass(self):
        text = edit(BASE, "- Kapsam: kayıt", "- Kapsam: `GET /api/records` ve `<izin.anahtarı>` ile `<METOT /yol>`\n"
                                              "  1. <X-a>: alt madde <Amaç, bir cümle.>\n- Kapsam: kayıt")
        p = pf.parse_pack(text)
        self.assertIsNotNone(p.process)
        pf.parse_pack(edit(BASE, "- L-2: kayıt", "- <X-a>: <adımın bu paketteki karşılığı>\n- L-2: kayıt"))


class Round4Compatibility(Case):
    def test_n3_table_right_after_an_allowed_sub_heading_is_accepted(self):
        """N3: izinli alt başlık (bölüm 2–6, K-) tablodan önce başlık sayılır; değerler boş satırlı hâliyle aynı."""
        glued = edit(BASE, "İşlemler\n\n| Adım", "### İşlemler\n| Adım")
        spaced = edit(BASE, "İşlemler\n\n| Adım", "### İşlemler\n\n| Adım")
        self.assertEqual(fp(glued), fp(spaced))
        self.assertIsNotNone(pf.parse_pack(glued).process)
        for where, new_text in (("## 7. Açık kararlar\n", "## 7. Açık kararlar\n### Kararlar\n"),
                                ("## 1. Ne ve neden\n", "## 1. Ne ve neden\n### Amaç\n")):
            with self.subTest(where=where):
                with self.assertRaises(pf.PackError) as cm:
                    pf.parse_pack(edit(BASE, where, new_text))
                self.assertIn("alt başlık olmaz", str(cm.exception))

    def test_n4_placeholder_list_item_stays_text(self):
        """N4: `- <METOT /yol>` geçerli öznitelik sözdizimi değildir, metin kalır; gerçek etiketler hâlâ HTML bloğudur."""
        for item in ("- <METOT /yol>", "- <izin.anahtarı>", "- <METOT /yol> ve `<izin.anahtarı>`"):
            with self.subTest(item=item):
                pf.parse_pack(edit(BASE, "- Kapsam: kayıt", item + "\n- Kapsam: kayıt"))
        for item in ("- <div>", '- <div class="x">', "- <table>", "- <details>", "- <br/>", "- <span id=a>", "- </custom-tag>"):
            with self.subTest(item=item):
                with self.assertRaises(pf.PackError):
                    pf.parse_pack(edit(BASE, "- Kapsam: kayıt", item + "\n- Kapsam: kayıt"))


if __name__ == "__main__":
    unittest.main()
