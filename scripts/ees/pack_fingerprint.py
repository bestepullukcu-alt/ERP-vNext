#!/usr/bin/env python3
"""EES — modül paketinin onay özet değeri ve uyum dökümü (`.ees/standards/module-pack.md` MP35, MP37).

    python3 scripts/ees/pack_fingerprint.py fingerprint <paket.md>
    python3 scripts/ees/pack_fingerprint.py sheet <paket.md> [--process <process-<ad>.md>]
    python3 scripts/ees/pack_fingerprint.py diff <eski.md> <yeni.md>
    python3 scripts/ees/pack_fingerprint.py diff --base <git-ref> <paket.md>

Yalnız `pack_standard: short-v1` künyeli paketi okur. İki değer hesaplar:
- Onaya bağlı kısım (bizim onay): dosyanın tamamı; hariç: `## 1. Ne ve neden` ile `## 7. Açık kararlar` bölümlerinin
  gövdesi (başlıkları sayılır) ve künyenin `status`, `branch`, `started`, `target` satırları.
- Süreç kısmı (süreç mühendisliğinin onayı): künyenin `business_process` satırı; bölüm 4 "İşlemler" tablosunun "Adım"
  hücresi `teknik` olmayan satırları; `adım:` eki `teknik` olmayan kabul ölçütleri; bölüm 3 tablosunun ilk hücresi
  "Süreç" olan satırı. Adım taşıyan (teknik olmayan) işlem ya da ölçüt satırı yoksa süreç kısmı YOKTUR (teknik paket).
- Özet: seçilen satırlar dosya sırasıyla, her biri "\\n" ile biter, UTF-8, SHA-256. Sayılmayan: satır başı ve sonundaki
  boşluk ve sekme, art arda boşluk ve sekme (tek boşluk), boş satır, tablo hücresi kenar boşluğu, tablonun çizgi satırı
  (yalnız tablonun ikinci satırı). Başka her karakter ve satır sırası sayılır.
- Adım ifadesi: tek anahtar (`L-2`), aralık (`L-2–L-4`, iki uç aynı önekli ve ASCII rakamla biterse açılır) ya da liste
  (`L-2, L-4`). Kesin okunamayan ifade (yer tutucu, karışık biçim, ASCII olmayan rakam) BÜTÜN adımlara dokunur sayılır,
  hiçbir zaman daha azına.
- diff: birden çok değişen blok varsa eski ↔ yeni satır eşleşmesi kesin değildir; ilk ve son değişen blok arasındaki bütün
  süreç satırlarının adımları da gider (taşınan, taşınıp düzeltilen satır dahil).
- Künye: her satır düz tek satırlık değer ya da dengeli tek satırlık `[a, b]` listesi; tırnak, blok değer, çapa, takma ad,
  etiket, satır içi yorum (` #`), değer içinde `: ` (iki nokta + boşluk) ya da sonda `:`, sekme, dengesiz parantez kapalı
  hatadır. Bu yüzden "yok" biçimleri iki noktasızdır: `yok — teknik — <gerekçe>`, `yok — ek paket — <üst paket kimliği>`;
  eski `yok — teknik: …` ve `yok — ek paket: …` çıkış 2 verir. Tablo başlıkları SECTION_TABLES'ta tek yerdedir; tam
  başlık satırı (bütün hücreler, sıra, sütun sayısı) ölçülür.

Kapalı hata (fail closed): paket kesin okunamazsa (künye yok ya da kapanmıyor, `short-v1` değil, bölüm eksik, yinelenen ya da
sırasız, standartta olmayan ikinci düzey başlık, okunamayan tablo, kapanmayan kod çiti, HTML yorumu, bölüm 5'te ölçüt
biçiminde olmayan satır, `business_process` ile satırlar çelişkili, denetim karakteri ya da Unicode satır/paragraf ayırıcısı,
(Cc sınıfı, sekme ve LF hariç; CR yalnız LF'den önce), süreç kısmı varken bölüm 3'te ilk hücresi tam `Süreç` olan tek
satır yok …) standart çıktıya HİÇBİR ŞEY yazılmaz, hata standart
hataya Türkçe yazılır, çıkış 2'dir. Çıkış 0: hesaplandı (diff'te "aynı" ya da "farklı" çıktıdadır). Çıkış 1: teknik paket
için döküm istendi (teknik paket karşı tarafa gitmez). Yalnız standart kitaplık; git yalnız okunur (`git cat-file`).
Tehdit sınıfı: dikkatsiz geliştirici ya da ajan hatası; bilinçli özet çakışması ve aracın kendisinin değiştirilmesi kapsam dışı.

Şablonda olmayan yapı (onaya bağlı bölümlerde: 2–6 ve `K-`): alıntı (`>`) satırı, kod çiti, HTML bloğu (`<` ile başlayan
satır) ve sütun 0'da olmayan tablo satırı reddedilir; girintili kod çiti her yerde, künye ile bölüm 1 arasında ve bölüm 7'de
her kod çiti reddedilir (sonraki bölümü yutup hariç kısma katabilir). Dosyanın HER yerinde (künye ile bölüm 1 arası, bölüm 1
ve 7 dahil) alıntı içindeki tablo satırı (`> |`) ve HTML bloğu başlangıcı (`<div`, `</td`, `<!`, `<?`) reddedilir; düz alıntı
metni (şablon notu) geçer. Tablo yalnız şablondakiler: bölüm 3'te tek tablo
(`Kaynak`), bölüm 4'te `Nesne`, `Nesne.alan`, `Adım`, `Komut` (her biri en çok bir kez; `Adım` tam bir kez), bölüm 6'da tek
tablo (`dilim`), `K-` bölümünde en çok bir soru tablosu (`Soru | Cevap | AC | Dilim`); bölüm 1, 2 ve künyeyle bölüm 1 arasında
tablo yok; bölüm 7'de en çok bir tablo (`#`).
Bilinen sınır (karar: boşluk sayılmaz): yalnız girintiyle değişen anlam aynı özeti verir (ör. iç içe liste düzleştirilir).
Kod çiti ve alıntı onaya bağlı bölümlerde reddedildiği için oradaki anlamlı girinti (YAML/kod bloğu, alıntı içi tablo)
artık sessizce kaybolmaz; kalan sınır düz metin ve liste girintisidir.
"""

from __future__ import annotations

import argparse
import difflib
import hashlib
import os
import re
import subprocess
import sys
import unicodedata
from dataclasses import dataclass, field

STANDARD_HEADINGS = ("## 1. Ne ve neden", "## 2. Kapsam", "## 3. Bağlar", "## 4. Sözleşme",
                     "## 5. Acceptance Criteria", "## 6. Teslim dilimleri", "## 7. Açık kararlar")
EXCLUDED_SECTIONS = ("## 1. Ne ve neden", "## 7. Açık kararlar")
ADMIN_FIELDS = frozenset({"status", "branch", "started", "target"})
OPS_HEADER = ("Adım", "İşlem (iş diliyle)", "Kim (rol)", "Uç nokta", "İzin anahtarı", "Dilim")
STOP_HEADER = ("Durak (adım anahtarı)", "Koşul", "Onaylayan rol", "Süre aşımında ne olur")
TECHNICAL = "teknik"
OPEN_MARK = "[AÇIK SORU"
MAX_RANGE = 200

WS_RUN = re.compile(r"[ \t]+")
FENCE = re.compile(r"^(`{3,}|~{3,})")
HEADING_LIKE = re.compile(r"^(#{1,6})(?:[ \t]|$)")
K_HEADING = re.compile(r"^## K-([a-z0-9]+(?:-[a-z0-9]+)*)\. \S")
FRONT_KEY = re.compile(r"^([A-Za-z_][A-Za-z0-9_]*):(?: +(.*))?$")
FLOW_LIST = re.compile(r"^\[ *(?:[A-Za-z0-9._-]+(?: *, *[A-Za-z0-9._-]+)*)? *\]$")
YAML_INDICATOR_START = tuple("[]{},&*!|>'\"%@`#")
RULE_CELL = re.compile(r"^:?-+:?$")
SETEXT_OR_BREAK = re.compile(r"^(=+|-+)$")
QUOTE_MARKERS = re.compile(r"^(?:>[ \t]*)+")
# HTML bloğu başlangıcı (CommonMark): `<!`, `<?`, `</ad` ya da `<ad` ve ardından boşluk, `>`, `/>` veya satır sonu (ASCII ad)
HTML_START = re.compile(r"^<(?:[!?]|/?[A-Za-z][A-Za-z0-9-]*(?:[ \t>]|/>|$))")
PIPELESS_RULE = re.compile(r"^\|?[ \t]*:?-+:?[ \t]*(\|[ \t]*:?-+:?[ \t]*)+\|?$")
AC_ITEM = re.compile(r"^- \[[ xX]\] AC-([1-9][0-9]*) \((zorunlu|isteğe bağlı)\) — (\S.*)$")
STEP_TAG = re.compile(r"(?:^|[ \t])·[ \t]*adım:[ \t]*(.*?)[ \t]*(?=[ \t]·[ \t]|$)")
BP_REF = re.compile(r"^(?P<mvp>[^\s/]+)/process-(?P<name>[^\s·]+) · sürüm (?P<version>\S+) · adım (?P<steps>\S.*)$")
BP_TECH = re.compile(r"^yok — teknik — \S")
BP_ADDON = re.compile(r"^yok — ek paket — \S")
# adım anahtarı: harfle başlayan önek (harf ya da ASCII rakam), tire, YALNIZ ASCII rakamlar (başka rakam biçimi → kesin değil)
KEY = re.compile(r"^(?P<prefix>[^\W\d_](?:[^\W\d_]|[0-9])*(?:-[^\W\d_](?:[^\W\d_]|[0-9])*)*)-(?P<num>[0-9]+)$")
VERSION_LINE = re.compile(r"(?:^|·)[ \t]*Sürüm:[ \t]*([^\s·]+)")
SEPARATORS = ("\u2028", "\u2029")
STOP_HEADING = "## B. Onay durakları ve eşikler"
PROCESS_ROW_NAME = "Süreç"
# Şablonun tablo başlıkları — TEK YER (.ees/templates/module-pack.md ve module-pack-conditional.md örneğiyle eşitliği test ölçer)
SECTION_TABLES = {
    "## 3. Bağlar": {"Kaynak": ("Kaynak", "Atıf", "Giren", "Girmeyen")},
    "## 4. Sözleşme": {"Nesne": ("Nesne", "Tür", "Açıklama", "Dilim"),
                       "Nesne.alan": ("Nesne.alan", "Tip", "Zorunlu", "Kural", "Dilim"),
                       "Adım": OPS_HEADER,
                       "Komut": ("Komut", "İşlem adı", "Yol ya da istisna sınıfı + gerekçe", "Dilim")},
    "## 6. Teslim dilimleri": {"dilim": ("dilim", "ad", "kapsadığı bölümler", "süreç adımı", "plan", "ölçütler",
                                         "neden çok ajan", "bağımlı", "kanıt")},
    "## 7. Açık kararlar": {"#": ("#", "Karar", "Kim", "Hangi dilimi bekletir")},
}
K_TABLE_HEADER = ("Soru", "Cevap", "AC", "Dilim")
REQUIRED_ONE = ("## 3. Bağlar", "## 6. Teslim dilimleri")   # tam bir tablo; bölüm 4'te İşlemler tam bir kez


class PackError(Exception):
    """Paket kesin okunamıyor: özet değeri üretilmez."""


class TechnicalPack(Exception):
    """Teknik paket için döküm istendi: döküm yok."""


# --------------------------------------------------------------------------------------------------- adım ifadeleri
@dataclass(frozen=True)
class Steps:
    every: bool                      # True: ifade kesin okunamadı → bütün adımlar
    keys: tuple = ()
    raw: str = ""

    def touches(self, key: str) -> bool:
        return self.every or key in self.keys


def parse_steps(expr: str) -> Steps:
    """Tek anahtar, aralık (`L-2–L-4`) ya da liste (`L-2, L-4`). Kesin değilse bütün adımlar."""
    raw = expr.strip(" \t")
    every = Steps(True, (), raw)
    if not raw:
        return every
    keys: list[str] = []
    for item in raw.split(","):
        item = item.strip(" \t")
        if not item:
            return every
        if KEY.match(item):
            keys.append(item)
            continue
        if item.count("–") != 1:
            return every
        a, b = (x.strip(" \t") for x in item.split("–"))
        ma, mb = KEY.match(a), KEY.match(b)
        if not (ma and mb) or ma.group("prefix") != mb.group("prefix"):
            return every
        na, nb = ma.group("num"), mb.group("num")
        ia, ib = int(na), int(nb)
        if ib < ia or ib - ia > MAX_RANGE:
            return every
        if len(na) == len(nb):
            width = len(na)
        elif not na.startswith("0") and not nb.startswith("0"):
            width = 0
        else:
            return every
        keys += [f"{ma.group('prefix')}-{str(i).zfill(width)}" for i in range(ia, ib + 1)]
    seen: list[str] = []
    for k in keys:
        if k not in seen:
            seen.append(k)
    return Steps(False, tuple(seen), raw)


def key_order(k: str) -> tuple:
    m = KEY.match(k)
    return (m.group("prefix"), int(m.group("num")), k) if m else (k, -1, k)


# --------------------------------------------------------------------------------------------------- metin yardımcıları
def norm_text(s: str) -> str:
    return WS_RUN.sub(" ", s.strip(" \t"))


def split_cells(stripped: str) -> tuple[list[str], bool]:
    """`|` ile başlayan satırın hücreleri (kaçışlı `\\|` hücrenin içindedir) ve satırın `|` ile bitip bitmediği."""
    parts: list[str] = []
    cur: list[str] = []
    i = 1
    while i < len(stripped):
        c = stripped[i]
        if c == "\\" and i + 1 < len(stripped):
            cur.append(stripped[i:i + 2])
            i += 2
            continue
        if c == "|":
            parts.append("".join(cur))
            cur = []
        else:
            cur.append(c)
        i += 1
    rest = "".join(cur)
    trailing = rest == "" and bool(parts)
    if not trailing:
        parts.append(rest)
    return [norm_text(p) for p in parts], trailing


def canonical_row(cells: list[str], trailing: bool) -> str:
    return "|" + "|".join(cells) + ("|" if trailing else "")


def pretty(text: str) -> str:
    """Kişiye gösterim: kanonik tablo satırı `| a | b |` biçiminde (özete giren biçim değişmez)."""
    if not text.startswith("|"):
        return text
    cs, trailing = split_cells(text)
    return "| " + " | ".join(cs) + (" |" if trailing else "")


def is_rule(cells: list[str]) -> bool:
    return bool(cells) and all(RULE_CELL.match(c) for c in cells)


def sha(lines: list[str]) -> str:
    return hashlib.sha256("".join(l + "\n" for l in lines).encode("utf-8")).hexdigest()


def clean_cell(c: str) -> str:
    return re.sub(r"[*_`]", "", c).strip().casefold()


# --------------------------------------------------------------------------------------------------- paket okuma
@dataclass
class Row:
    line: int
    cells: list
    text: str                        # kanonik satır (özete giren biçim)


@dataclass
class Table:
    section: str | None
    header: list
    rows: list                       # Row; başlık ve çizgi satırı hariç


@dataclass
class Item:
    """Süreç kısmının bir satırı."""
    line: int
    text: str
    kind: str                        # künye | işlem | ölçüt | bağlar
    steps: Steps
    label: str = ""


@dataclass
class Pack:
    front: dict
    approval: list                   # [(satır no, normalize satır)]
    process: list | None             # [Item] ya da None (teknik paket)
    business_process: str
    bp_match: re.Match | None
    ops: list                        # [(Row, Steps | None)]; None = teknik
    criteria: list                   # [(satır no, AC kimliği, metin, Steps | None)]
    process_row: Row | None
    open_questions: int
    tables: list = field(default_factory=list)

    def approval_hash(self) -> str:
        return sha([t for _n, t in self.approval])

    def process_hash(self) -> str | None:
        return None if self.process is None else sha([i.text for i in self.process])


def check_table_places(tables: list) -> None:
    """Yalnız şablonun tabloları, yalnız şablondaki yerlerinde ve şablonun TAM başlık satırıyla (bütün hücreler, sıra,
    sütun sayısı): adım taşıyan satır başka tabloda saklanamaz."""
    by_sec: dict = {}
    for t in tables:
        by_sec.setdefault(t.section, []).append(t)
    for sec in REQUIRED_ONE:
        if len(by_sec.get(sec, [])) != 1:
            raise PackError(f"{sec} içinde tam bir tablo olmalı (bulunan: {len(by_sec.get(sec, []))})")
    for sec, ts in by_sec.items():
        where = sec or "künye ile bölüm 1 arası"
        if sec is not None and sec.startswith("## K-"):
            allowed = {K_TABLE_HEADER[0]: K_TABLE_HEADER}
            if len(ts) != 1:
                raise PackError(f"{sec} içinde yalnız bir soru tablosu olur ({' | '.join(K_TABLE_HEADER)})")
        else:
            allowed = SECTION_TABLES.get(sec)
        if allowed is None:
            raise PackError(f"{where} içinde tablo olmaz (şablonda yok)")
        seen: list[str] = []
        for t in ts:
            want = allowed.get(t.header[0])
            if want is None or tuple(t.header) != want:
                raise PackError(f"{where}: şablonda olmayan tablo başlığı `{' | '.join(t.header)[:80]}` "
                                f"(izinli: {' / '.join(' | '.join(h) for h in allowed.values())[:200]})")
            if t.header[0] in seen:
                raise PackError(f"{where}: `{t.header[0]}` tablosu iki kez var")
            seen.append(t.header[0])


def front_value_ok(v: str) -> bool:
    """Desteklenen tek satırlık YAML biçimi: düz değer ya da dengeli tek satırlık akış listesi (`[]`, `[para, zaman]`)."""
    if v.startswith("["):
        return bool(FLOW_LIST.match(v))
    if v.startswith(YAML_INDICATOR_START) or v.startswith(("- ", "? ", ": ")) or v in ("-", "?", ":"):
        return False                     # akış eşlemi, çapa, takma ad, etiket, blok değer, tırnak, ayrılmış imler
    if " #" in v or "\t" in v or ": " in v or v.endswith(":"):
        return False                     # satır içi yorum, sekme ya da iç içe eşlem: başka okuyucu değeri farklı keser
    if v.count("[") != v.count("]") or v.count("{") != v.count("}") or "{" in v:
        return False
    return True


def reject_bad_chars(text: str, what: str = "paket") -> None:
    """Cc sınıfındaki her karakter (sekme ve LF hariç; CR yalnız LF'den hemen önce) ve U+2028 / U+2029 reddedilir."""
    for i, c in enumerate(text):
        if c in ("\t", "\n"):
            continue
        if c == "\r" and text[i + 1:i + 2] == "\n":
            continue
        if c in SEPARATORS or unicodedata.category(c) == "Cc":
            line = text.count("\n", 0, i) + 1
            raise PackError(f"{what} satır {line}: denetim karakteri ya da Unicode satır ayırıcısı (U+{ord(c):04X}) var; "
                            "başka okuyucu satırları farklı böler")


def parse_pack(text: str) -> Pack:
    reject_bad_chars(text)
    if "\r" in text.replace("\r\n", ""):
        raise PackError("tek başına CR satır sonu var: satırlar kesin ayrılamıyor")
    lines = text.replace("\r\n", "\n").split("\n")
    if not lines or lines[0].strip(" \t") != "---":
        raise PackError("künye yok: ilk satır '---' olmalı")
    close = next((i for i in range(1, len(lines)) if lines[i].strip(" \t") == "---"), None)
    if close is None:
        raise PackError("künye '---' ile kapanmıyor")

    approval: list[tuple[int, str]] = [(1, "---")]
    front: dict[str, tuple[int, str]] = {}
    for i in range(1, close):
        raw = lines[i]
        n = norm_text(raw)
        if not n:
            continue
        if n.startswith("#"):
            approval.append((i + 1, n))
            continue
        if raw[:1] in (" ", "\t"):
            raise PackError(f"künye satır {i + 1}: girintili satır okunamaz (çok satırlı değer desteklenmez)")
        m = FRONT_KEY.match(raw.rstrip(" \t"))
        if not m:
            raise PackError(f"künye satır {i + 1}: 'alan: değer' biçiminde değil (iki nokta üst üsteden sonra boşluk)")
        if not front_value_ok((m.group(2) or "").strip(" ")):
            raise PackError(f"künye satır {i + 1}: değer kesin okunamıyor (desteklenen: düz tek satırlık değer ya da "
                            "`[a, b]` listesi; tırnak, blok değer `|` `>`, çapa, takma ad, etiket, satır içi yorum, "
                            "dengesiz parantez yok)")
        key = m.group(1)
        if key in front:
            raise PackError(f"künye: '{key}' alanı iki kez yazılmış")
        front[key] = (i + 1, norm_text(m.group(2) or ""))
        if key not in ADMIN_FIELDS:
            approval.append((i + 1, n))
    approval.append((close + 1, "---"))

    if front.get("pack_standard", (0, ""))[1] != "short-v1":
        raise PackError("paket `pack_standard: short-v1` değil: bu araç yalnız yeni biçimli paketi okur")
    if "business_process" not in front or not front["business_process"][1]:
        raise PackError("künyede `business_process:` yok ya da boş")

    # gövde: kod çiti, başlık, tablo
    body: list[dict] = []
    headings: list[str] = []
    fence = None
    current = None
    for i in range(close + 1, len(lines)):
        raw = lines[i]
        s = raw.strip(" \t")
        no = i + 1
        if fence is not None:
            m = FENCE.match(s)
            if m and s == m.group(1) and m.group(1)[0] == fence[0] and len(m.group(1)) >= fence[1]:
                fence = None
            body.append({"no": no, "norm": norm_text(raw), "sec": current, "fenced": True, "table": False})
            continue
        strict = current is not None and current not in EXCLUDED_SECTIONS      # onaya bağlı bölüm (2–6, K-)
        m = FENCE.match(s)
        if m and (raw[:1] in (" ", "\t") or current is None or current == "## 7. Açık kararlar"):
            raise PackError(f"satır {no}: girintili kod çiti ya da künye/bölüm 7'de kod çiti olmaz (ardından gelen bölümü "
                            "yutabilir; okuyucu başka görür)")
        if strict and m:
            raise PackError(f"satır {no}: {current} içinde kod çiti olmaz (şablonda yok; içindeki satır kesin okunamaz)")
        if strict and s.startswith(">"):
            raise PackError(f"satır {no}: {current} içinde alıntı (`>`) satırı olmaz (şablonda yok)")
        if strict and s.startswith("<"):
            raise PackError(f"satır {no}: {current} içinde HTML bloğu olmaz (şablonda yok)")
        inner = QUOTE_MARKERS.sub("", s)               # alıntı imleri soyulmuş satır (her yerde ölçülür)
        if inner != s and (inner.startswith("|") or PIPELESS_RULE.match(inner)):
            raise PackError(f"satır {no}: alıntı içinde tablo satırı olmaz (tanınan tablo değil; süreç satırı saklanabilir)")
        if HTML_START.match(inner):
            raise PackError(f"satır {no}: HTML bloğu olmaz (şablonda yok; içindeki tablo okunamaz)")
        if s.startswith("|") and raw[:1] != "|":
            raise PackError(f"satır {no}: tablo satırı sütun 0'da başlamalı (girintili tablo satırı okunamaz)")
        if m:
            if m.group(1)[0] == "`" and "`" in s[len(m.group(1)):]:
                raise PackError(f"satır {no}: kod çiti satırı belirsiz (bilgi metninde ters tırnak)")
            fence = (m.group(1)[0], len(m.group(1)))
            body.append({"no": no, "norm": norm_text(raw), "sec": current, "fenced": True, "table": False})
            continue
        if "<!--" in s or "-->" in s:
            raise PackError(f"satır {no}: HTML yorumu var; yorumun içi görünmez, paket kesin okunamaz")
        hm = HEADING_LIKE.match(s)
        if hm:
            if raw[:1] in (" ", "\t"):
                raise PackError(f"satır {no}: girintili başlık okunamaz")
            level = len(hm.group(1))
            if level == 1:
                raise PackError(f"satır {no}: birinci düzey başlık pakette olmaz")
            if level == 2:
                h = norm_text(raw)
                if h not in STANDARD_HEADINGS and not K_HEADING.match(h):
                    raise PackError(f"satır {no}: standartta olmayan ikinci düzey başlık: '{h[:60]}' "
                                    "(yalnız yedi bölüm ve `## K-<ad>. <Ad>`)")
                headings.append(h)
                current = h
                body.append({"no": no, "norm": h, "sec": h, "fenced": False, "table": False, "heading": True})
                continue
            if current in EXCLUDED_SECTIONS:
                raise PackError(f"satır {no}: bölüm 1 ve bölüm 7'de alt başlık olmaz (hariç kısım kesin sınırlanamaz)")
        if SETEXT_OR_BREAK.match(s):
            raise PackError(f"satır {no}: '{s[:12]}' başlık alt çizgisi ya da ayraç olarak okunabilir; kaldırın")
        is_table = s.startswith("|")
        if not is_table and PIPELESS_RULE.match(s):
            raise PackError(f"satır {no}: '|' ile başlamayan tablo okunamaz")
        body.append({"no": no, "norm": norm_text(raw), "sec": current, "fenced": False, "table": is_table, "raw": s})
    if fence is not None:
        raise PackError("kapanmayan kod çiti var: sonrası kesin okunamaz")

    # başlıklar: yedi bölüm tam bir kez ve sırayla; sonra yalnız K- bölümleri
    for h in STANDARD_HEADINGS:
        c = headings.count(h)
        if c == 0:
            raise PackError(f"bölüm başlığı yok: `{h}`")
        if c > 1:
            raise PackError(f"bölüm iki kez yazılmış: `{h}`")
    if tuple(headings[:7]) != STANDARD_HEADINGS:
        raise PackError("yedi bölüm sırasıyla gelmiyor ya da koşullu bölüm bölüm 7'den önce")
    k_names = [K_HEADING.match(h).group(1) for h in headings[7:]]
    if len(set(k_names)) != len(k_names):
        raise PackError("aynı koşullu bölüm iki kez yazılmış")

    # tablolar
    tables: list[Table] = []
    i = 0
    while i < len(body):
        if not body[i]["table"]:
            i += 1
            continue
        j = i
        while j < len(body) and body[j]["table"]:
            j += 1
        group = body[i:j]
        parsed = [split_cells(b["raw"]) for b in group]
        first = group[0]["no"]
        if len(group) < 2 or not is_rule(parsed[1][0]):
            raise PackError(f"satır {first}: tablo okunamadı (ikinci satır çizgi satırı değil)")
        ncols = len(parsed[0][0])
        for b, (cs, _t) in zip(group, parsed):
            if len(cs) != ncols:
                raise PackError(f"satır {b['no']}: tablo okunamadı (hücre sayısı başlıktan farklı)")
        for b, (cs, _t) in zip(group[2:], parsed[2:]):
            if is_rule(cs):
                raise PackError(f"satır {b['no']}: tabloda ikinci çizgi satırı (yalnız çizgiden oluşan veri satırı) var")
        if j < len(body) and body[j]["norm"] and not body[j].get("heading"):
            raise PackError(f"satır {body[j]['no']}: tablodan hemen sonra boş satır olmalı (satır tabloya katılabilir)")
        for k, (b, (cs, tr)) in enumerate(zip(group, parsed)):
            b["norm"] = "" if k == 1 else canonical_row(cs, tr)
        tables.append(Table(group[0]["sec"], parsed[0][0],
                            [Row(b["no"], cs, b["norm"]) for b, (cs, _t) in zip(group[2:], parsed[2:])]))
        i = j

    check_table_places(tables)

    for b in body:
        if b["norm"] and not (b["sec"] in EXCLUDED_SECTIONS and not b.get("heading")):
            approval.append((b["no"], b["norm"]))

    # süreç kısmı
    bp_line, bp_value = front["business_process"]
    bp_norm = norm_text(lines[bp_line - 1])
    bp_m = BP_REF.match(bp_value)
    if not (bp_m or BP_TECH.match(bp_value) or BP_ADDON.match(bp_value)):
        raise PackError("`business_process:` biçimi tanınmadı (<mvp>/process-<ad> · sürüm N · adım … | "
                        "yok — teknik — <gerekçe> | yok — ek paket — <üst paket kimliği>)")

    sec4 = [t for t in tables if t.section == "## 4. Sözleşme"]
    ops_tables = [t for t in sec4 if tuple(t.header) == OPS_HEADER]
    if len(ops_tables) != 1:
        raise PackError(f"bölüm 4'te 'İşlemler' tablosu tam bir kez olmalı (başlık: {' | '.join(OPS_HEADER)}); "
                        f"bulunan: {len(ops_tables)}")
    if any(t is not ops_tables[0] and clean_cell(t.header[0]) in ("adım", "adim") for t in tables):
        raise PackError("'Adım' sütunuyla başlayan ikinci bir tablo var: hangi satırların süreç kısmı olduğu kesin değil")
    ops = [(r, None if r.cells[0] == TECHNICAL else parse_steps(r.cells[0])) for r in ops_tables[0].rows]

    criteria = []
    seen_ids: set[str] = set()
    for b in body:
        if b["sec"] != "## 5. Acceptance Criteria" or b.get("heading") or not b["norm"]:
            continue
        m = AC_ITEM.match(b["norm"])
        if b["fenced"] or b["table"] or not m:
            raise PackError(f"satır {b['no']}: bölüm 5'te kabul ölçütü biçiminde olmayan satır "
                            "(`- [ ] AC-<n> (zorunlu|isteğe bağlı) — …`; ölçüt tek satırdır)")
        ac = f"AC-{m.group(1)}"
        if ac in seen_ids:
            raise PackError(f"satır {b['no']}: {ac} iki kez yazılmış")
        seen_ids.add(ac)
        tags = STEP_TAG.findall(b["norm"])
        if len(tags) == 1 and tags[0] == TECHNICAL:
            steps = None
        elif len(tags) == 1:
            steps = parse_steps(tags[0])
        else:
            steps = Steps(True, (), "(adım eki yok ya da birden çok)")
        criteria.append((b["no"], ac, b["norm"], steps))

    proc_rows = [r for t in tables if t.section == "## 3. Bağlar" for r in t.rows if r.cells[0] == PROCESS_ROW_NAME]
    if len(proc_rows) > 1:
        raise PackError("bölüm 3'te birden çok 'Süreç' satırı var")
    process_row = proc_rows[0] if proc_rows else None

    carrying = [r for r, s in ops if s is not None] + [c for c in criteria if c[3] is not None]
    if carrying and process_row is None:
        raise PackError("adım taşıyan satır var ama bölüm 3 tablosunda ilk hücresi tam `Süreç` olan satır yok "
                        "(benzer ad, büyük-küçük harf, başka alfabe ya da ayrışık Unicode biçimi kabul edilmez)")
    if bp_m and not carrying:
        raise PackError("`business_process` bir süreç anıyor ama adım taşıyan işlem ya da ölçüt yok "
                        "(teknik paketse `yok — teknik — <gerekçe>` yazılır)")
    if not bp_m and carrying:
        raise PackError("`business_process` süreç anmıyor (`yok — …`) ama adım taşıyan satır var: paket kendisiyle çelişiyor")

    process = None
    if carrying:
        items = [Item(bp_line, bp_norm, "künye", Steps(True, (), "business_process"), "business_process")]
        items += [Item(r.line, r.text, "işlem", s, r.cells[1]) for r, s in ops if s is not None]
        items += [Item(n, t, "ölçüt", s, ac) for n, ac, t, s in criteria if s is not None]
        if process_row is not None:
            items.append(Item(process_row.line, process_row.text, "bağlar", Steps(True, (), "Süreç satırı"), "Süreç"))
        process = sorted(items, key=lambda x: x.line)

    open_q = sum(1 for t in tables if t.section == "## 7. Açık kararlar" for r in t.rows if OPEN_MARK in r.text)
    return Pack({k: v for k, (_n, v) in front.items()}, approval, process, bp_norm, bp_m, ops, criteria,
                process_row, open_q, tables)


# --------------------------------------------------------------------------------------------------- komutlar
def read_text(path: str) -> str:
    try:
        with open(path, "rb") as f:
            data = f.read()
    except OSError as e:
        raise PackError(f"dosya okunamadı: {path} ({type(e).__name__})")
    try:
        return data.decode("utf-8")
    except UnicodeDecodeError:
        raise PackError(f"dosya UTF-8 değil: {path}")


def fingerprint_report(p: Pack) -> list[str]:
    out = [f"approval: {p.approval_hash()} · {len(p.approval)} satır"]
    if p.process is None:
        out.append("process: yok · süreç kısmı yok (teknik paket: adım taşıyan işlem ya da ölçüt satırı yok)")
    else:
        out.append(f"process: {p.process_hash()} · {len(p.process)} satır")
    return out


def all_step_keys(p: Pack) -> list[str]:
    keys: set[str] = set()
    if p.bp_match:
        keys.update(parse_steps(p.bp_match.group("steps")).keys)
    for i in p.process or []:
        keys.update(i.steps.keys)
    return sorted(keys, key=key_order)


def rows_of_step(p: Pack, key: str) -> list[Item]:
    return [i for i in (p.process or []) if i.kind in ("işlem", "ölçüt") and i.steps.touches(key)]


def diff_report(old: Pack, new: Pack) -> list[str]:
    out: list[str] = []
    whole, reason, affected = False, "", []
    a_same = old.approval_hash() == new.approval_hash()
    out.append(f"approval: {'SAME' if a_same else 'DIFFERENT'}")
    oh, nh = old.process_hash(), new.process_hash()
    if oh is None and nh is None:
        out += ["process: NONE", "process_send: NONE"]
    elif oh == nh:
        out += ["process: SAME", "process_send: NONE"]
    else:
        out.append("process: DIFFERENT")
        if nh is None:
            out.append("process_send: REMOVED")
        else:
            if oh is None:
                whole, reason = True, "eski dosyada süreç kısmı yoktu"
            else:
                ot, nt = [i.text for i in old.process], [i.text for i in new.process]
                changed: list[Item] = []
                sm = difflib.SequenceMatcher(None, ot, nt, autojunk=False)
                blocks = [op for op in sm.get_opcodes() if op[0] != "equal"]
                for tag, i1, i2, j1, j2 in blocks:
                    changed += old.process[i1:i2] + new.process[j1:j2]
                # Birden çok değişen blok varsa eski ↔ yeni satır eşleşmesi kesin değildir (düzeltilmiş bir satır başka
                # yere taşınmış olabilir): ilk ve son değişen blok arasındaki BÜTÜN satırlar da gider (asla daha azı).
                if len(blocks) > 1:
                    changed += old.process[blocks[0][1]:blocks[-1][2]] + new.process[blocks[0][3]:blocks[-1][4]]
                if any(c.kind == "künye" for c in changed):
                    whole, reason = True, "business_process satırı değişti (süreç adı, sürüm ya da adımlar)"
                elif any(c.steps.every for c in changed):
                    c = next(c for c in changed if c.steps.every)
                    whole, reason = True, (f"değişen satırın adımı kesin okunamadı ya da satır bütün adımlara bağlı "
                                           f"(satır {c.line}: {c.steps.raw[:40]})")
                else:
                    affected = sorted({k for c in changed for k in c.steps.keys}, key=key_order)
            out.append("process_send: WHOLE" if whole else "process_send: STEPS " + ", ".join(affected))

    out.append("")
    if a_same:
        out.append("Onaya bağlı kısım aynı: kimseye sorulmaz.")
    else:
        out.append("Onaya bağlı kısımda değişen satırlar (eski → yeni):")
        ot, nt = [t for _n, t in old.approval], [t for _n, t in new.approval]
        sm = difflib.SequenceMatcher(None, ot, nt, autojunk=False)
        for tag, i1, i2, j1, j2 in sm.get_opcodes():
            if tag == "equal":
                continue
            out += [f"- eski satır {n}: {pretty(t)}" for n, t in old.approval[i1:i2]]
            out += [f"+ yeni satır {n}: {pretty(t)}" for n, t in new.approval[j1:j2]]
    out.append("")
    if oh is None and nh is None:
        out.append("Süreç kısmı iki dosyada da yok (teknik paket): karşı tarafa gitmez.")
    elif oh == nh:
        out.append("Süreç kısmı aynı: süreç mühendisliğine sorulmaz.")
    elif nh is None:
        out.append("Süreç kısmı yeni dosyada YOK (paket teknik oldu): onaylanmış süreç kısmı kalktı; karşı tarafa bildirilir.")
    elif whole:
        out.append(f"Süreç kısmının TAMAMI gider. Neden: {reason}.")
        out += [f"  satır {i.line}: {pretty(i.text)}" for i in new.process]
    else:
        out.append("Süreç kısmında değişen adımlar; her adımın yeni dosyadaki bütün işlem satırları ve ölçütleri:")
        for k in affected:
            out.append(f"adım {k}:")
            rows = rows_of_step(new, k)
            out += [f"  satır {i.line}: {pretty(i.text)}" for i in rows] or ["  (yeni dosyada bu adımın satırı yok)"]
    return out


def approval_stops(proc_text: str) -> dict | None:
    """process-draft.md biçimindeki tam `## B. Onay durakları ve eşikler` bölümünün TEK tablosu → {adım: metin}.
    Biçim tutmazsa (başlık yok ya da iki kez, başlık satırı farklı, bölümde ikinci tablo, okunamayan adım) None (→ `süreçte`)."""
    lines = proc_text.replace("\r\n", "\n").split("\n")
    fence = None
    clean: list[str] = []
    for l in lines:
        s = l.strip(" \t")
        m = FENCE.match(s)
        if fence is None and m:
            fence = m.group(1)
            continue
        if fence is not None:
            if m and s == m.group(1) and m.group(1)[0] == fence[0] and len(m.group(1)) >= len(fence):
                fence = None
            continue
        clean.append(s)
    at = [k for k, s in enumerate(clean) if norm_text(s) == STOP_HEADING]
    if len(at) != 1:
        return None
    end = next((k for k in range(at[0] + 1, len(clean)) if re.match(r"^#{1,2}[ \t]", clean[k])), len(clean))
    section = clean[at[0] + 1:end]
    k = 0
    while k < len(section) and not section[k]:
        k += 1
    block = []
    while k < len(section) and section[k].startswith("|"):
        block.append(split_cells(section[k])[0])
        k += 1
    if any(l.startswith("|") or "|" in l for l in section[k:]):
        return None                      # bölümde ikinci tablo ya da tablo benzeri satır: hangisi geçerli, kesin değil
    if len(block) < 2 or tuple(block[0]) != STOP_HEADER or not is_rule(block[1]):
        return None
    stops: dict[str, list[str]] = {}
    for cs in block[2:]:
        if len(cs) != len(STOP_HEADER) or is_rule(cs):
            return None
        if not any(cs):
            continue
        st = parse_steps(cs[0])
        if st.every:
            return None                  # durak adımı kesin okunamadı: tahmin yok
        for key in st.keys:
            stops.setdefault(key, []).append(f"{cs[1]} · onaylayan: {cs[2]} · süre aşımında: {cs[3]}")
    return {k: " / ".join(v) for k, v in stops.items()}


def sheet_lines(p: Pack, proc_path: str | None) -> list[str]:
    if p.process is None:
        raise TechnicalPack()
    stops = None
    if proc_path is not None:
        want = f"process-{p.bp_match.group('name')}.md"
        if os.path.basename(proc_path) != want:
            raise PackError(f"--process dosyası pakette anılan süreç değil: beklenen ad {want}")
        proc_text = read_text(proc_path)
        reject_bad_chars(proc_text, "süreç belgesi")
        versions = VERSION_LINE.findall(next((l for l in proc_text.split("\n") if l.strip()), ""))
        if len(versions) > 1:
            raise PackError("süreç belgesinin ilk satırında birden çok `Sürüm:` var: sürüm kesin okunamıyor")
        version = versions[0] if versions else None
        if version is not None and version != p.bp_match.group("version"):
            raise PackError(f"süreç belgesinin sürümü ({version}) künyedeki sürümle "
                            f"({p.bp_match.group('version')}) aynı değil")
        stops = approval_stops(proc_text) if version is not None else None

    def stop_cell(key: str) -> str:
        if stops is None:
            return "süreçte"
        return stops.get(key, "yok")

    declared = parse_steps(p.bp_match.group("steps"))
    keys = list(declared.keys)
    for k in all_step_keys(p):
        if k not in keys:
            keys.append(k)
    note = None
    if stops is not None:
        unmatched = sorted((k for k in stops if k not in keys), key=key_order)
        if unmatched:
            stops = None
            note = (f"Not: süreç belgesindeki onay durağı anahtarı paketin adımlarıyla birebir eşleşmedi: "
                    f"{', '.join(unmatched)}; onay durağı sütunu `süreçte` yazıldı.")
    out = ["Uyum dökümü (adım → işlem → izin → ölçüt; işlem başına bir satır)",
           "| Adım | İşlem (iş diliyle) | Kim (rol) | İzin anahtarı | Onay durağı | Kabul ölçütü |",
           "|---|---|---|---|---|---|"]
    for k in keys:
        acs = [ac for _n, ac, _t, s in p.criteria if s is not None and not s.every and k in s.keys]
        ac_cell = ", ".join(acs) if acs else "yok"
        ops = [r for r, s in p.ops if s is not None and not s.every and k in s.keys]
        for r in ops:
            out.append(f"| {k} | {r.cells[1]} | {r.cells[2]} | {r.cells[4]} | {stop_cell(k)} | {ac_cell} |")
        if not ops:
            out.append(f"| {k} | (işlem satırı yok) | — | — | {stop_cell(k)} | {ac_cell} |")
    unknown_ops = [r for r, s in p.ops if s is not None and s.every]
    unknown_acs = [ac for _n, ac, _t, s in p.criteria if s is not None and s.every]
    for r in unknown_ops:
        out.append(f"| {r.cells[0]} (adım okunamadı → bütün adımlar) | {r.cells[1]} | {r.cells[2]} | {r.cells[4]} | "
                   f"süreçte | {', '.join(unknown_acs) or 'yok'} |")
    if unknown_acs and not unknown_ops:
        out.append(f"| (adım okunamadı → bütün adımlar) | (işlem satırı yok) | — | — | süreçte | {', '.join(unknown_acs)} |")
    if note:
        out.append(note)
    if p.process_row is None:
        uncovered = "Süreç satırı yok"
    else:
        uncovered = p.process_row.cells[3] if len(p.process_row.cells) > 3 else "Süreç satırında 'Girmeyen' hücresi yok"
    out.append(f"Pakette kapsanmayan adımlar: {uncovered}")
    out.append(f"Açık soru sayısı: {p.open_questions}")
    tech = [r.cells[1] for r, s in p.ops if s is None] + [ac for _n, ac, _t, s in p.criteria if s is None]
    out.append(f"Teknik satırlar (adım taşımaz; bakılmaz): {', '.join(tech) if tech else 'yok'}")
    return out


def git_old_text(ref: str, path: str) -> str:
    if not ref or ref.startswith("-") or ":" in ref or any(c.isspace() for c in ref):
        raise PackError(f"git kaydı okunamaz biçimde: '{ref[:40]}'")
    real = os.path.realpath(path)
    try:
        top = subprocess.run(["git", "-C", os.path.dirname(real), "rev-parse", "--show-toplevel"],
                             capture_output=True, timeout=60)
    except (OSError, subprocess.SubprocessError) as e:
        raise PackError(f"git çalıştırılamadı ({type(e).__name__})")
    if top.returncode != 0:
        raise PackError(f"dosya bir git deposunda değil: {path}")
    root = os.path.realpath(top.stdout.decode("utf-8", "replace").strip())
    rel = os.path.relpath(real, root).replace(os.sep, "/")
    try:
        r = subprocess.run(["git", "-C", root, "cat-file", "blob", f"{ref}:{rel}"], capture_output=True, timeout=60)
    except (OSError, subprocess.SubprocessError) as e:
        raise PackError(f"git çalıştırılamadı ({type(e).__name__})")
    if r.returncode != 0:
        raise PackError(f"'{ref}' kaydında {rel} okunamadı")
    try:
        return r.stdout.decode("utf-8")
    except UnicodeDecodeError:
        raise PackError(f"'{ref}' kaydındaki {rel} UTF-8 değil")


class Parser(argparse.ArgumentParser):
    def error(self, message):
        raise PackError(f"argüman: {message}")


def build_parser() -> Parser:
    ap = Parser(prog="pack_fingerprint.py", description="Modül paketinin iki özet değeri (MP35) ve uyum dökümü (MP37).")
    sub = ap.add_subparsers(dest="cmd", parser_class=Parser)
    f = sub.add_parser("fingerprint", help="iki özet değeri")
    f.add_argument("pack")
    s = sub.add_parser("sheet", help="süreç mühendisliğine giden uyum dökümü ve kendi özet değeri")
    s.add_argument("pack")
    s.add_argument("--process")
    d = sub.add_parser("diff", help="iki sürüm: aynı mı, kime ne gider")
    d.add_argument("paths", nargs="+")
    d.add_argument("--base")
    return ap


def run(argv: list[str]) -> list[str]:
    a = build_parser().parse_args(argv)
    if a.cmd == "fingerprint":
        return fingerprint_report(parse_pack(read_text(a.pack)))
    if a.cmd == "sheet":
        lines = sheet_lines(parse_pack(read_text(a.pack)), a.process)
        return lines + [f"uyum dökümü SHA-256: {sha(lines)}"]
    if a.cmd == "diff":
        if a.base is not None:
            if len(a.paths) != 1:
                raise PackError("argüman: --base ile tek paket yolu verilir")
            return diff_report(parse_pack(git_old_text(a.base, a.paths[0])), parse_pack(read_text(a.paths[0])))
        if len(a.paths) != 2:
            raise PackError("argüman: diff iki dosya ister (eski yeni) ya da --base <ref> <paket>")
        return diff_report(parse_pack(read_text(a.paths[0])), parse_pack(read_text(a.paths[1])))
    raise PackError("argüman: komut gerekli (fingerprint | sheet | diff)")


def _say_err(msg: str) -> None:
    try:
        if sys.stderr is not None:
            sys.stderr.write(msg)
            sys.stderr.flush()
    except Exception:
        pass


def _silence_stdout() -> None:
    """Kapalı ya da kırık standart çıktı: çıkışta yeniden yazma denemesi iz (traceback) basmasın."""
    try:
        fd = os.open(os.devnull, os.O_WRONLY)
        os.dup2(fd, 1)
        os.close(fd)
    except OSError:
        pass


def main(argv: list[str] | None = None) -> int:
    sys.dont_write_bytecode = True
    try:
        out = run(sys.argv[1:] if argv is None else argv)
    except PackError as e:
        _say_err(f"hata: {e}\n")
        return 2
    except TechnicalPack:
        _say_err("teknik paket: süreç kısmı yok, uyum dökümü üretilmez (teknik paket karşı tarafa gitmez)\n")
        return 1
    except SystemExit as e:              # yalnız -h / --help (yardım yazıldı)
        return 0 if e.code in (0, None) else 2
    except Exception as e:               # beklenmeyen hata da kapalıdır: yarım çıktı yok
        _say_err(f"hata: beklenmeyen hata, özet üretilmedi ({type(e).__name__}: {str(e)[:120]})\n")
        return 2
    data = ("\n".join(out) + "\n").encode("utf-8")
    try:
        if sys.stdout is None:
            raise OSError("standart çıktı kapalı")
        sys.stdout.buffer.write(data)
        sys.stdout.flush()
    except Exception as e:               # kapalı boru, kapalı çıktı: çıkış 2 (1 teknik paket içindir)
        _silence_stdout()
        _say_err(f"hata: standart çıktıya yazılamadı ({type(e).__name__})\n")
        return 2
    return 0


if __name__ == "__main__":
    sys.exit(main())
