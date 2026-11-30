#!/usr/bin/env python3
"""EES — modül paketi standardı (`short-v1`) için YALNIZ UYARAN kontrol (.ees/standards/module-pack.md).

    python3 scripts/pack_contract_check.py [--base REF] [--root DIR] [--all] [--process-file YOL] [--plan-file YOL] [DOSYA ...]

Ne okur: yalnız künyesinde `pack_standard: short-v1` olan modül paketleri (execution/domains/*/module-packs/*.md). Künyesinde
bu alan olmayan paket HİÇ okunmaz (eski paketler muaf; ayrı liste yok), tek istisna: bu değişiklikte YENİ eklenen paket alanı
taşımıyorsa tek uyarı (U0). Gelen süreç belgesini bu araç sınamaz: yalnız paketin andığı süreç ve plan dosyasının
var olduğuna ve anılan adımların süreçte geçtiğine bakar. Belgeler depoya girmez (.ees/standards/inbox.md): yolları
`--process-file` ve `--plan-file` ile verilir (takımın `inbox.py find` ile bulduğu yol); verilmezse eski yer olan
`execution/portfolio/inputs/<mvp>/` altına bakılır.
Hangi dosyalar: DOSYA verildiyse onlar; --all ise ağaçtaki hepsi; --base REF ise REF...HEAD arasında eklenen ya da değişen;
hiçbiri yoksa çalışma ağacındaki değişiklikler.

Uyarı kodları: U0 alan unutuldu · U1 süreç bağı (`business_process: <mvp>/process-<ad> · sürüm N · adım …`; dosya
`execution/portfolio/inputs/<mvp>/process-<ad>.md` var mı, anılan her adım içinde geçiyor mu; `yok — teknik — <gerekçe>` ve
`yok — ek paket — <üst paket kimliği>` sessizdir; eski iki noktalı `yok — teknik: …` biçimi tanınmaz) · U2 plan bağı (`plan_row: <mvp>/plan · sürüm N · MUST|SHOULD|COULD`; dosya
`execution/portfolio/inputs/<mvp>/plan.md`; `plan satırı yok — <neden>` sessizdir) · U3 boyut · U4 çok dilim · U5 bölüm
başlıkları · U6 kabul ölçütü ve dilim (bölüm 7'de satırı olmayan `[AÇIK SORU` işareti dahil, MP14) · U7 geçmiş sözleşmede.
Adım ifadesi (tek anahtar, aralık, liste) scripts/ees/pack_fingerprint.py parse_steps ile okunur. Boyutta 1 KB = 1024 bayt.

Çıkış kodu HER KOŞULDA 0'dır: bu bir kapı değil, danışmadır; okunamayan dosya, bozuk künye, git hatası, yanlış argüman da uyarı
olur, kırmızı vermez. Kabul ölçütü ve dilim tablosu ikinci bir okuyucuyla değil, var olan okuyucularla okunur
(scripts/acceptance_record.py parse_pack ve scripts/pack_approval.py slices). Testin VARLIĞINI bu araç ölçmez: o teslimde
scripts/ac_coverage.py report'un işidir. CI'a bağlı değildir.
"""

from __future__ import annotations

import argparse
import glob
import importlib.util
import os
import re
import subprocess
import sys
from pathlib import Path

HERE = Path(__file__).resolve().parent
ROOT = HERE.parent
KB = 1024

COMMON_MAX = 8 * KB          # künye + bölüm 1, 2, 3, 7 — hedef (uyarı sınırı da bu)
SLICE_WARN = 10 * KB         # bir dilimin satırları; hedef 6 KB, uyarı yalnız bunun üstünde
SLICE_COUNT_MAX = 8
PACK_STANDARD = "short-v1"
PACK_STANDARD_VALUES = (PACK_STANDARD, f'"{PACK_STANDARD}"', f"'{PACK_STANDARD}'")   # tam değer, satır sonuna dek
PACK_STANDARD_LINE = re.compile(rf"(?m)^pack_standard:[ \t]*(?:{PACK_STANDARD}|\"{PACK_STANDARD}\"|'{PACK_STANDARD}')[ \t]*\r?$")
OPEN_MARK = "[AÇIK SORU"

STANDARD_HEADINGS = ["## 1. Ne ve neden", "## 2. Kapsam", "## 3. Bağlar", "## 4. Sözleşme",
                     "## 5. Acceptance Criteria", "## 6. Teslim dilimleri", "## 7. Açık kararlar"]
COMMON_SECTIONS = ("## 1. Ne ve neden", "## 2. Kapsam", "## 3. Bağlar", "## 7. Açık kararlar")
CONDITIONAL_NAMES = ("para", "zaman", "veri-degisikligi", "sozlesme-degisikligi", "yuksek-hacim", "disa-aktarma", "gozlem",
                     "hassas-veri", "ekran", "durum-akisi", "rota", "dis-sistem", "mevzuat")
TEST_KINDS = ("birim", "entegrasyon", "sözleşme", "uçtan uca", "görünüm", "canlı tur")

# pack_readiness.py'deki desenin yedeği: bu araç onu ÖNCE oradan yükler (aynı desen, ikinci kopya değil).
_HISTORY_FALLBACK = re.compile(r"(?i)(revizyon|revision|history|geçmiş|gecmis|changelog|değişiklik (kaydı|günlüğü)|"
                               r"version notes|sürüm notları|reconciliation|uzlaştırma|review findings|inceleme bulguları)")

PACK_RE = re.compile(r"(?:^|/)execution/domains/[^/]+/module-packs/[^/]+\.md$")
FENCE = re.compile(r"^(`{3,}|~{3,})")
INPUT_DIR = ("execution", "portfolio", "inputs")
MVP_PART = r"(?P<mvp>[A-Za-z0-9][A-Za-z0-9._-]*)"
PLAN_OK = re.compile(rf"^{MVP_PART}/plan · sürüm (?P<version>[1-9][0-9]*) · (MUST|SHOULD|COULD)$")
PLAN_NONE = re.compile(r"^plan satırı yok — \S")
PROCESS_REF = re.compile(rf"^{MVP_PART}/process-(?P<name>[A-Za-z0-9][A-Za-z0-9._-]*) · sürüm (?P<version>[1-9][0-9]*) · "
                         r"adım (?P<steps>\S.*)$")
PROCESS_NONE = re.compile(r"^yok — (teknik|ek paket) —(?:$| (.*)$)")
KUNYE_KEY = re.compile(r"^([A-Za-z_][A-Za-z0-9_]*):[ \t]*(.*?)[ \t]*$")
TABLE_SEP = re.compile(r"^\|(\s*:?-+:?\s*\|)+\s*$")
DL = re.compile(r"DL-\d+")
AC_LINE = re.compile(r"^- \[[ xX]\] AC-([1-9][0-9]*) \((zorunlu|isteğe bağlı)\) — (\S.*)$")
AC_DILIM = re.compile(r"· dilim: (DL-\d+)(?=\s|·|$)")
AC_TEST = re.compile(r"· test: (.+?)\s*$")


class Warn:
    def __init__(self, path: str, line: int, code: str, message: str):
        self.path, self.line, self.code, self.message = path, line, code, message

    def __repr__(self) -> str:
        return f"{self.path}:{self.line}: {self.code} {self.message}"


# --------------------------------------------------------------------------------------------------- yükleyiciler
def _load(name: str, path: Path):
    sys.dont_write_bytecode = True       # Codex turu 2 (bulgu 6): okuyucu yüklemesi önbellek dosyası yazmaz
    spec = importlib.util.spec_from_file_location(name, path)
    mod = importlib.util.module_from_spec(spec)
    sys.modules[name] = mod
    spec.loader.exec_module(mod)
    return mod


_READERS: dict = {}


def reader(name: str):
    """Var olan okuyucular: acceptance_record (kabul ölçütü), pack_approval (dilim tablosu), pack_readiness (geçmiş deseni),
    ees/pack_fingerprint (adım ifadesi)."""
    if name not in _READERS:
        _READERS[name] = _load(f"pcc_{name.replace('/', '_')}", HERE / f"{name}.py")
    return _READERS[name]


def history_heading() -> re.Pattern:
    try:
        return reader("pack_readiness").HISTORY_HEADING
    except Exception:
        return _HISTORY_FALLBACK


# --------------------------------------------------------------------------------------------------- metin yardımcıları
def split_kunye(text: str) -> tuple[dict[str, str] | None, int, str | None]:
    """(alanlar, gövdenin ilk satır indeksi, sorun). Künye yoksa (None, 0, None); kapanmıyorsa (None, 0, sorun)."""
    lines = text.replace("\r\n", "\n").split("\n")
    if not lines or lines[0].strip() != "---":
        return None, 0, None
    end = next((i for i in range(1, len(lines)) if lines[i].strip() == "---"), None)
    if end is None:
        return None, 0, "künye '---' ile kapanmıyor"
    out: dict[str, str] = {}
    for l in lines[1:end]:
        m = KUNYE_KEY.match(l)
        if m and m.group(1) not in out and not l.lstrip().startswith("#"):
            out[m.group(1)] = m.group(2)
    return out, end + 1, None


def body_lines(text: str, start: int) -> list[tuple[int, str, bool]]:
    """Gövde satırları: (1 tabanlı satır no, satır, kod çiti içinde mi). Çit satırlarının kendisi çit içi sayılır."""
    out, fence = [], None
    for i, l in enumerate(text.replace("\r\n", "\n").split("\n")):
        if i < start:
            continue
        m = FENCE.match(l.strip())
        inside = fence is not None
        if fence is None and m:
            fence, inside = (m.group(1)[0], len(m.group(1))), True
        elif fence is not None and m and l.strip() == m.group(1) and m.group(1)[0] == fence[0] and len(m.group(1)) >= fence[1]:
            fence = None
        out.append((i + 1, l, inside))
    return out


def sections(lines: list[tuple[int, str, bool]]) -> list[tuple[str, int, list[tuple[int, str]]]]:
    """İkinci düzey (`## `) bölümler, çit dışında: (başlık, başlık satırı, [(satır no, satır)...])."""
    out: list[tuple[str, int, list[tuple[int, str]]]] = []
    for n, l, inside in lines:
        if not inside and re.match(r"^## ", l):
            out.append((l.rstrip(), n, []))
        elif out:
            out[-1][2].append((n, l))
    return out


def cells(row: str) -> list[str]:
    s = row.strip()
    s = s[1:-1] if s.startswith("|") and s.endswith("|") else s
    return [c.strip() for c in s.split("|")]


def data_rows(body: list[tuple[int, str]]) -> list[tuple[int, str]]:
    """Tablo veri satırları: başlık satırı (ayraç satırından hemen önceki) ve ayraç satırı hariç."""
    rows = [(n, l) for n, l in body if l.strip().startswith("|")]
    sep = lambda s: bool(TABLE_SEP.match(s.strip().replace(" ", "")))
    return [(n, l) for i, (n, l) in enumerate(rows)
            if not sep(l) and not (i + 1 < len(rows) and sep(rows[i + 1][1]))]


def size(s: str) -> int:
    return len(s.encode("utf-8")) + 1


# --------------------------------------------------------------------------------------------------- paket kuralları
class Pack:
    def __init__(self, path: str, text: str):
        self.path, self.text = path, text
        self.docs: dict[str, str | None] = {}      # depo dışındaki belgeler: {"process": yol, "plan": yol}
        self.kunye, self.body_start, self.kunye_problem = split_kunye(text)
        self.lines = body_lines(text, self.body_start) if self.kunye is not None else []
        self.sections = sections(self.lines)

    def section(self, heading: str):
        return next((s for s in self.sections if s[0] == heading), None)


def conditional_list(value: str | None) -> list[str] | None:
    if value is None:
        return None
    v = value.strip()
    if not (v.startswith("[") and v.endswith("]")):
        return None
    return [x.strip() for x in v[1:-1].split(",") if x.strip()]


def u1_process(p: Pack, root: str) -> list[Warn]:
    v = p.kunye.get("business_process")
    if v is None or not v.strip():
        return [Warn(p.path, 1, "U1", "künyede `business_process:` yok (<mvp>/process-<ad> · sürüm N · adım …, "
                                      "ya da yok — teknik — <gerekçe>, ya da yok — ek paket — <üst paket kimliği>)")]
    v = re.sub(r"[ \t]+", " ", v.strip())
    none = PROCESS_NONE.match(v)
    if none:
        what = "gerekçe" if none.group(1) == "teknik" else "üst paket kimliği"
        return [] if (none.group(2) or "").strip() else [Warn(p.path, 1, "U1", f"`yok — {none.group(1)} —` {what} yazılmamış")]
    m = PROCESS_REF.match(v)
    if not m:
        return [Warn(p.path, 1, "U1", f"`business_process:` biçimi tanınmadı: '{v[:60]}' (<mvp>/process-<ad> · sürüm N · "
                                      "adım X-a–X-b | yok — teknik — … | yok — ek paket — …)")]
    rel = "/".join(INPUT_DIR + (m.group("mvp"), f"process-{m.group('name')}.md"))
    given = p.docs.get("process")
    path = given or os.path.join(root, *rel.split("/"))
    if not os.path.isfile(path):
        if given:
            return [Warn(p.path, 1, "U1", "--process-file ile verilen süreç dosyası yok")]
        return [Warn(p.path, 1, "U1", f"anılan süreç dosyası yok: {rel} (belge depo dışındaysa yolu --process-file ile verin)")]
    if given:
        rel = f"{m.group('mvp')}/process-{m.group('name')}"      # verilen yol çıktıya yazılmaz: kayıttaki ad yazılır
    try:
        steps = reader("ees/pack_fingerprint").parse_steps(m.group("steps"))
    except Exception as e:
        return [Warn(p.path, 1, "U1", f"adım okuyucusu yüklenemedi ({type(e).__name__}); adımlar ölçülmedi")]
    if steps.every:
        return [Warn(p.path, 1, "U1", f"adım ifadesi okunamadı: '{m.group('steps')[:40]}' (tek anahtar, aralık `L-2–L-4` "
                                      "ya da liste `L-2, L-4`)")]
    try:
        text = Path(path).read_text(encoding="utf-8")
    except (OSError, UnicodeDecodeError) as e:
        return [Warn(p.path, 1, "U1", f"süreç dosyası okunamadı: {rel} ({type(e).__name__})")]
    missing = [k for k in steps.keys if not re.search(rf"(?<![\w-]){re.escape(k)}(?!\w)", text)]
    if missing:
        return [Warn(p.path, 1, "U1", f"anılan adım süreç dosyasında geçmiyor ({rel}): {', '.join(missing[:8])}")]
    return []


def u2_plan(p: Pack, root: str) -> list[Warn]:
    v = p.kunye.get("plan_row")
    if v is None or not v.strip():
        return [Warn(p.path, 1, "U2", "künyede `plan_row:` yok (<mvp>/plan · sürüm N · MUST|SHOULD|COULD, ya da "
                                      "plan satırı yok — <neden>)")]
    v = re.sub(r"[ \t]+", " ", v.strip())
    if PLAN_NONE.match(v):
        return []
    m = PLAN_OK.match(v)
    if not m:
        return [Warn(p.path, 1, "U2", f"`plan_row:` biçimi tanınmadı: '{v[:60]}' (<mvp>/plan · sürüm N · MUST|SHOULD|COULD)")]
    rel = "/".join(INPUT_DIR + (m.group("mvp"), "plan.md"))
    given = p.docs.get("plan")
    if given:
        return [] if os.path.isfile(given) else [Warn(p.path, 1, "U2", "--plan-file ile verilen plan dosyası yok")]
    if not os.path.isfile(os.path.join(root, *rel.split("/"))):
        return [Warn(p.path, 1, "U2", f"anılan plan dosyası yok: {rel} (belge depo dışındaysa yolu --plan-file ile verin)")]
    return []


def slice_sizes(p: Pack) -> dict[str, int]:
    """Dilim → o dilimin satırlarının baytı: bölüm 4 ve koşullu bölümlerin tablo satırları (son hücre DL-n) + bölüm 5'te
    `· dilim: DL-n` taşıyan ölçüt satırları."""
    out: dict[str, int] = {}
    for title, _n, body in p.sections:
        if title.startswith("## 4.") or title.startswith("## K-"):
            for _ln, l in data_rows(body):
                for d in set(DL.findall(cells(l)[-1] if cells(l) else "")):
                    out[d] = out.get(d, 0) + size(l)
        elif title == "## 5. Acceptance Criteria":
            for _ln, l in body:
                m = AC_LINE.match(l.strip())
                d = AC_DILIM.search(l) if m else None
                if d:
                    out[d.group(1)] = out.get(d.group(1), 0) + size(l)
    return out


def u3_size(p: Pack, root: str) -> list[Warn]:
    w = []
    common = len("\n".join(p.text.replace("\r\n", "\n").split("\n")[:p.body_start]).encode("utf-8"))
    for title, _n, body in p.sections:
        if title in COMMON_SECTIONS:
            common += size(title) + sum(size(l) for _ln, l in body)
    if common > COMMON_MAX:
        w.append(Warn(p.path, 1, "U3", f"ortak kısım (künye + bölüm 1, 2, 3, 7) {common} bayt > {COMMON_MAX} (8 KB)"))
    for d, n in sorted(slice_sizes(p).items()):
        if n > SLICE_WARN:
            w.append(Warn(p.path, 1, "U3", f"{d} satırları {n} bayt > {SLICE_WARN} (10 KB; hedef 6 KB): "
                                           "dilimi bölmeyi ya da ölçütleri sadeleştirmeyi düşün"))
    return w


def slice_table_ids(p: Pack) -> list[str]:
    s = p.section("## 6. Teslim dilimleri")
    if not s:
        return []
    return [cells(l)[0] for _n, l in data_rows(s[2]) if cells(l) and DL.fullmatch(cells(l)[0])]


def u4_slices(p: Pack, root: str) -> list[Warn]:
    ids = slice_table_ids(p)
    if len(ids) > SLICE_COUNT_MAX:
        return [Warn(p.path, 1, "U4", f"{len(ids)} dilim > {SLICE_COUNT_MAX}: takip paketine bölmeyi düşün")]
    return []


def u5_sections(p: Pack, root: str) -> list[Warn]:
    w, titles = [], [(t, n) for t, n, _b in p.sections]
    found = [t for t, _n in titles]
    for want in STANDARD_HEADINGS:
        if want not in found:
            near = next((t for t in found if t.split(" ", 2)[:2] == want.split(" ", 2)[:2]), None)
            w.append(Warn(p.path, 1, "U5", f"başlık yok ya da farklı: `{want}`" + (f" (bulunan: `{near}`)" if near else "")))
    std_found = [t for t in found if t in STANDARD_HEADINGS]
    if std_found != [h for h in STANDARD_HEADINGS if h in std_found]:
        w.append(Warn(p.path, 1, "U5", "yedi çekirdek bölümün sırası standarttakinden farklı"))
    for t, n in titles:
        if t not in STANDARD_HEADINGS and not t.startswith("## K-"):
            w.append(Warn(p.path, n, "U5", f"standartta olmayan ikinci düzey başlık: `{t}` (yalnız yedi çekirdek bölüm ve `## K-<ad>.`)"))
    conds = conditional_list(p.kunye.get("conditional"))
    if conds is None:
        w.append(Warn(p.path, 1, "U5", "künyede `conditional: [...]` yok ya da liste biçiminde değil (hiçbiri yoksa `[]`)"))
        conds = []
    k_found = [(re.match(r"^## K-([a-z0-9-]+)\.", t), n) for t, n in titles if t.startswith("## K-")]
    k_names = []
    for m, n in k_found:
        if not m:
            w.append(Warn(p.path, n, "U5", "koşullu bölüm başlığı `## K-<ad>. <Ad>` biçiminde değil"))
        else:
            k_names.append(m.group(1))
    for c in conds:
        if c not in CONDITIONAL_NAMES:
            w.append(Warn(p.path, 1, "U5", f"`conditional:` listesinde bilinmeyen bölüm adı: {c}"))
        elif c not in k_names:
            w.append(Warn(p.path, 1, "U5", f"`conditional:` listesindeki `{c}` için `## K-{c}.` başlığı yok"))
    for k in k_names:
        if k not in conds:
            w.append(Warn(p.path, 1, "U5", f"`## K-{k}.` bölümü var ama künyedeki `conditional:` listesinde yok"))
    if [k for k in k_names if k in conds] != [c for c in conds if c in k_names]:
        w.append(Warn(p.path, 1, "U5", "koşullu bölümlerin sırası `conditional:` listesindekinden farklı"))
    return w


def slice_hint(p: Pack) -> str:
    """Okunamayan dilim tablosunda hangi hücrenin kusurlu olduğunu söyler (okuyucu yalnız 'okunamadı' der)."""
    s = p.section("## 6. Teslim dilimleri")
    if not s:
        return " (bölüm 6 yok)"
    titles = {re.sub(r"^\d+(\.\d+)*\.?\s*", "", t[3:].strip()).lower() for t, _n, _b in p.sections}
    bad = []
    for _n, l in data_rows(s[2]):
        c = cells(l)
        if len(c) > 2:
            bad += [f"'{x}'" for x in (y.strip() for y in c[2].split(",")) if x.lower() not in titles]
        bad += [f"boş/—/yok hücre ({c[0]})" for x in c if re.fullmatch(r"(?i)\s*(-|—|tbd|todo|\.\.\.|…|yok|n/?a)?\s*", x)]
    return f"; kusurlu: {', '.join(bad[:4])}" if bad else ""


def u6_criteria(p: Pack, root: str) -> list[Warn]:
    w: list[Warn] = []
    idv = (p.kunye.get("id") or "").strip()
    try:
        crit, bad, old = reader("acceptance_record").parse_pack(p.text, idv)
    except Exception as e:
        return [Warn(p.path, 1, "U6", f"kabul ölçütü okuyucusu paketi okuyamadı ({type(e).__name__})")]
    for b in bad:
        if "künyede tek id" in b or "künyede tek status" in b:
            continue            # kimlik ve durum onay anının işi; taslak paket bunlarla uyarılmaz
        w.append(Warn(p.path, 1, "U6", f"kabul ölçütü okuyucusu: {b}"))
    if old and not bad:
        w.append(Warn(p.path, 1, "U6", "kabul ölçütü okuyucusu bölümde `AC-n (zorunlu|isteğe bağlı)` maddesi bulamadı"))
    try:
        slices = reader("pack_approval").slices(p.text)
    except Exception as e:
        slices = None
        w.append(Warn(p.path, 1, "U6", f"dilim tablosu okuyucusu hata verdi ({type(e).__name__})"))
    else:
        if slices is None:
            w.append(Warn(p.path, 1, "U6", "dilim tablosu eski onay aracının okuyucusuyla (pack_approval.slices) okunamıyor: "
                                           "başlık `## 6. Teslim dilimleri`, ilk sütun DL-n, üçüncü sütun paketin başlık adları, "
                                           "hücre boş / — / yok olmaz" + slice_hint(p)))
    sec = p.section("## 5. Acceptance Criteria")
    for n, l in (sec[2] if sec else []):
        m = AC_LINE.match(l.strip())
        if not m or m.group(2) != "zorunlu":
            continue
        d, t = AC_DILIM.search(l), AC_TEST.search(l)
        if not d:
            w.append(Warn(p.path, n, "U6", f"AC-{m.group(1)}: `· dilim: DL-n` eki yok"))
        elif slices is not None and d.group(1) not in slices:
            w.append(Warn(p.path, n, "U6", f"AC-{m.group(1)}: {d.group(1)} dilim tablosunda yok"))
        if not t:
            w.append(Warn(p.path, n, "U6", f"AC-{m.group(1)}: `· test: <tür>` eki yok"))
        elif t.group(1).strip() not in TEST_KINDS:
            w.append(Warn(p.path, n, "U6", f"AC-{m.group(1)}: test türü tanınmadı '{t.group(1)[:30]}' ({', '.join(TEST_KINDS)})"))
    # MP14: satırı olmayan açık soru işareti
    open_rows = data_rows(p.section("## 7. Açık kararlar")[2]) if p.section("## 7. Açık kararlar") else []
    if not open_rows:
        for title, _n, body in p.sections:
            if title == "## 7. Açık kararlar":
                continue
            for ln, l in body:
                if OPEN_MARK in l:
                    w.append(Warn(p.path, ln, "U6", "`[AÇIK SORU: …]` var ama bölüm 7'de açık karar satırı yok (MP14)"))
                    break
    return w


def u7_history(p: Pack, root: str) -> list[Warn]:
    pat, w = history_heading(), []
    for n, l, inside in p.lines:
        if not inside and re.match(r"^#{2,3} ", l) and pat.search(l):
            w.append(Warn(p.path, n, "U7", f"geçmiş/revizyon/inceleme başlığı sözleşmede: `{l.strip()[:50]}` (yeri kararlar/*.karar.md)"))
    return w


PACK_RULES = {"U1": u1_process, "U2": u2_plan, "U3": u3_size, "U4": u4_slices, "U5": u5_sections, "U6": u6_criteria,
              "U7": u7_history}


def check_pack(path: str, text: str, root: str = str(ROOT), added: bool = False, disabled: frozenset = frozenset(),
               docs: dict | None = None) -> list[Warn]:
    """Bir paket dosyasının uyarıları. `disabled`: sabotaj testi için kapatılan kural kodları. `docs`: depo dışındaki
    süreç ve plan dosyasının yolu ({"process": …, "plan": …})."""
    p = Pack(path, text)
    p.docs = docs or {}
    if p.kunye_problem:           # künye kapanmıyorsa alan okunamaz; yalnız yeni standardı anan dosya uyarılır, eski paket muaf
        return [Warn(path, 1, "U5", p.kunye_problem)] if PACK_STANDARD_LINE.search(text) else []
    standard = (p.kunye or {}).get("pack_standard", "").strip()
    if p.kunye is None or standard not in PACK_STANDARD_VALUES:
        if added and "U0" not in disabled:
            return [Warn(path, 1, "U0", f"yeni eklenen pakette künyede `pack_standard: {PACK_STANDARD}` yok: yeni paket "
                                        ".ees/standards/module-pack.md ile yazılır (eski biçimde kalması bilinçliyse yok "
                                        "sayılabilir)")]
        return []
    out: list[Warn] = []
    for code, fn in PACK_RULES.items():
        if code not in disabled:
            out += fn(p, root)
    return out


# --------------------------------------------------------------------------------------------------- dosya seçimi
def git(root: str, *args: str) -> str | None:
    try:
        r = subprocess.run(["git", "-C", root, *args], capture_output=True, text=True, timeout=60)
    except Exception:
        return None
    return r.stdout if r.returncode == 0 else None


def select(root: str, paths: list[str], base: str | None, everything: bool) -> tuple[list[tuple[str, bool]], list[Warn]]:
    """[(kökten göreli yol, yeni mi)], ön uyarılar."""
    pre: list[Warn] = []
    if paths:
        return [(os.path.relpath(os.path.abspath(p), root) if os.path.isabs(p) or os.path.exists(p) else p, False) for p in paths], pre
    if everything:
        found = glob.glob(os.path.join(root, "execution", "domains", "*", "module-packs", "*.md"))
        return [(os.path.relpath(f, root), False) for f in sorted(found)], pre
    if base is not None:
        out = git(root, "diff", "--name-status", "--diff-filter=AM", f"{base}...HEAD") if base.strip() else None
        if out is None:
            pre.append(Warn("-", 1, "U0", f"taban '{base[:40]}' çözülemedi (taban yok): değişen dosyalar ölçülemedi, kontrol atlandı"))
            return [], pre
        res = []
        for l in out.splitlines():
            st, _, f = l.partition("\t")
            res.append((f, st.startswith("A")))
        return res, pre
    out = git(root, "status", "--porcelain", "--untracked-files=all")
    if out is None:
        pre.append(Warn("-", 1, "U0", "git durumu okunamadı: değişen dosyalar ölçülemedi, kontrol atlandı"))
        return [], pre
    res = []
    for l in out.splitlines():
        st, f = l[:2], l[3:].strip().strip('"')
        res.append((f, "A" in st or "?" in st))
    return res, pre


class Parser(argparse.ArgumentParser):
    def error(self, message):           # çıkış 0 kuralı: yanlış argüman da uyarıdır
        raise ValueError(message)


def run(argv: list[str]) -> tuple[list[Warn], int]:
    ap = Parser(prog="pack_contract_check.py", add_help=True)
    ap.add_argument("paths", nargs="*")
    ap.add_argument("--base")
    ap.add_argument("--root", default=str(ROOT))
    ap.add_argument("--all", action="store_true", dest="everything")
    ap.add_argument("--process-file")
    ap.add_argument("--plan-file")
    a = ap.parse_args(argv)
    docs = {"process": a.process_file, "plan": a.plan_file}
    warns: list[Warn] = []
    files, pre = select(a.root, a.paths, a.base, a.everything)
    warns += pre
    read = 0
    for rel, added in files:
        rel = rel.replace(os.sep, "/")
        if not PACK_RE.search(rel):
            continue
        try:
            text = Path(os.path.join(a.root, rel)).read_text(encoding="utf-8")
        except (OSError, UnicodeDecodeError) as e:
            warns.append(Warn(rel, 1, "U5", f"dosya okunamadı ({type(e).__name__})"))
            continue
        read += 1
        warns += check_pack(rel, text, a.root, added, docs=docs)
    return warns, read


def emit(w: Warn) -> str:
    if os.environ.get("GITHUB_ACTIONS") == "true":
        return f"::warning file={w.path},line={w.line}::{w.code} {w.message}"
    return f"uyarı {w.path}:{w.line}: {w.code} {w.message}"


def _say(line: str) -> None:
    """Codex turu 2 (bulgu 5): yazdırma da çıkış kodunu değiştiremez — kodlanamayan karakter yerine '?', kapalı boru sessiz."""
    try:
        print(line)
    except UnicodeEncodeError:
        enc = getattr(sys.stdout, "encoding", None) or "ascii"
        print(line.encode(enc, errors="replace").decode(enc, errors="replace"))


def main(argv: list[str] | None = None) -> int:
    sys.dont_write_bytecode = True
    if hasattr(sys.stdout, "reconfigure"):
        try:
            sys.stdout.reconfigure(errors="replace")
        except (ValueError, OSError):
            pass
    try:
        warns, read = run(sys.argv[1:] if argv is None else argv)
    except SystemExit:
        warns, read = [], 0
    except BaseException as e:           # kontrol hiçbir koşulda kırmızı vermez
        warns, read = [Warn("-", 1, "U0", f"kontrol tamamlanamadı: {type(e).__name__}: {str(e)[:120]}")], 0
    try:
        for w in warns:
            _say(emit(w))
        _say(f"pack_contract_check: {read} dosya okundu, {len(warns)} uyarı (yalnız uyarı; çıkış 0)")
        if sys.stdout is not None:        # kapalı çıktıda (>&-) sys.stdout None'dır: yazacak yer yok, çıkış yine 0
            sys.stdout.flush()
    except Exception:
        try:                              # okuyan taraf kapandı: kalan çıktıyı at, çıkış yine 0
            devnull = os.open(os.devnull, os.O_WRONLY)
            os.dup2(devnull, 1)
        except Exception:
            pass
    return 0


if __name__ == "__main__":
    sys.exit(main())
