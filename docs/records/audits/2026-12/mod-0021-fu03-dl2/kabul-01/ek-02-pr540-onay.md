# Ek 02 — AUDIT-FU03-DL2 kabulü: #540 push kararı, main alımı ve bac14a08 onayı (2026-12-15)

`KABUL.md` (f6c1679ab) ve `ek-01-pr540.md` (764341a7d) commit edildiği için değiştirilmez; bu ek, ek-01'den sonraki üç adımı yazar.

## 1. Yerel phase1 koşulu (CT kararı)

CT · Destek (2026-12-15): yerel phase1 koşulu **sağlanmış sayılır**. Gerekçe: kalan 24 `PvgCaseIntakeTriageWebTests` kırmızısı
main `efc564020`'de de aynıdır (`kanit-540-08`) ve dalın frontend farkı 0 dosyadır. Bu kararla düzeltme #540'a push edildi
(4695844e3..764341a7d; force yok; yetki Ali'nin #540 için "Evet, PR açılsın" sözü).

## 2. Main alımı

#542 main'e birleşince (main `4d8f04c40`) #540 GitHub'da CONFLICTING oldu; çakışma yalnız append-only `execution/approvals/reviews.tsv`.
Dala `origin/main` alındı (merge `2236ce75d`, yerel append-only sürücüsü): main'in satırları önde, dalın tek satırı sonda; silinen ya
da değişen satır yok (`pack_approval.py history`: yalnız ekleme). Push 764341a7d..2236ce75d; GitHub MERGEABLE.

## 3. Paket onayı bac14a08

- Soru (Ali'nin Beste'ye gönderdiği): "MOD-0021-FU03 paketinin bac14a08 sürümünü onaylıyor musun? (sha256
  bac14a08e4f271cf7740e53c422c8d683a0a1451a19587961a135b322fbd54e6; inceleme UYGUN: docs/records/reviews/MOD-0021-FU03/2026-12-15-bac14a08-02.md)"
- Cevap (Ali'nin yazdığı, kelimesi kelimesine, CT · Destek aktarımı): "beste onaylıyorum dedı"
- `approvals.tsv` satırları:
  - `d212bae24` — HIGH, yazan GMG-ERP, onaylayan bestepullukcu-alt, kart 420bf7a1…. Notu dal onayı (S-115) biçiminde değildi:
    `check --deferred` "dal onayı satırının notunda sahip sözü yok" dedi.
  - `bb7084f34` — düzeltme satırı (aynı onay, aynı sürüm; emsal: 2026-11-30 Auth düzeltme satırı), `row --deferred` ile, not
    `onayla · CT · Destek sohbeti (aktarılan) · 2026-12-15 · …`. Önce ayrık bir deneme çalışma ağacında ölçüldü, sonra dala eklendi.
    İki satır da silinmedi (yalnız ekleme).
- `pack_approval.py check <paket> --ref bb7084f34 --deferred`: "sonuç: onaylı — HIGH · onaylayan bestepullukcu-alt · 2026-12-15 · dal
  onayı: insan adımı beklemede, modül PR'ında ölçülür (S-115)", çıkış 0. Sıkı okuma (`--deferred` olmadan) main'de ölçer; satır
  #540 Beste'nin merge'üyle main'e girince insan adımı ölçülür (CONTRACT §3.5: satırı ekleyen commit'in yazarı ≠ merge eden).
- Bu söz birleştirme izni değildir; merge Beste'dedir.

Bu kayıt commit'ten sonra değiştirilmez.
