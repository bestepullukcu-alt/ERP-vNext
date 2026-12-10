# MOD-0145 DL-6 — CT kabul kaydı 01 (teklif puanı, Evaluating, RfxAwarded, ödül kapanış kapısı)

- **Tarih:** 2026-12-10. **Yazan:** merkez CT (bağımsız kabul denetçisi, Beste adına). Bu kayıt push, PR ya da merge izni değildir.
- **İş:** `execution/domains/procurement/work-packs/WP-0144-0145-STATES-01-contract-and-rfx-missing-states.md` DL-2; paket
  `MOD-0145-sourcing-rfq-rfp.md` r9 (onaylı — HIGH, GMG-ERP, 2026-12-01, PR #470). Karar: CCC-111 (5).
- **Dal:** `feature/procurement/mod-0145-dl6-evaluation`, taban `93cd3489c`, commit `c5180d093` (23 dosya, +1996 / −19).
- **Yöntem:** ayrık detached LF kopyalar (uç + taban), geliştirici raporu denetçiye verilmedi; kopyalar kaldırıldı.

## Sonuç: **KABUL**

## Ölçümler

| Koşu | Uç `c5180d093` | Taban `93cd3489c` |
|---|---|---|
| Procurement Api.Tests | 972 / 0 / 0 | 925 / 0 / 0 |
| TenantArchitecture.ArchitectureTests | 232 / 0 / 0 | 232 / 0 / 0 |
| Eşzamanlılık testleri (16) | 6 tekrar, 6/6 yeşil | — |

- Kapsam: 23 dosyanın hepsi WP §5 DL-2 / paket §5 içinde; Gateway, Web, resx, `.antigravity`, başka servis yok; doğrulayıcı dosyası yok.
- Sözleşme `sourcing.openapi.yaml` 1.2.0 → 1.3.0, yalnız eklemeli; donmuş 1.2.0 kopyası `origin/main` dosyasıyla byte-aynı.
- Denetim defteri: `AwardRfxEventCommand` satırı çıktı, `Debt` 20 → 19.

## CT sabotajları (bağımsız seçim; hepsinde çapa 1, sha önce = sonra)

X1 teklif yazımı işlem dışı · X2 ödül yazımı işlem dışı · X3 `If-Match: 0` eksik sayılır · X4 puan kapanış `<` · X5 ödül kapanış `<` ·
X6 izin `award` · X7 kiracı/şirket süzgeci kaldırıldı · X8 denetim bildirimi silindi · X9 sözleşmeden `Closed` silindi · X10 fixture baytı ·
X11 doğrulayıcı eklendi · X12 ödülde gerçek saat · X13 puan kapısında gerçek saat — hepsi en az bir kırmızı.

## Bulgular

- **B-1 | DÜŞÜK |** `pack_approval.py history` ağ yokken çıkış 1 (`origin/main`'deki `ef0ff57d0`; dal `approvals/**`'a dokunmuyor). Push öncesi ağla yeniden ölçülür.
- **B-2 | DÜŞÜK |** `sourcing.openapi.yaml` `IfMatch` şemasında `minimum: 0`; AC-H7 `If-Match: -1` → 409 istiyor. Sözleşme metni davranışla çelişir; push öncesi düzeltilir (CT önerisi).
- **B-3 | DÜŞÜK |** AC metni dışında değişen iki mevcut test (`SourcingHostTests` matrisi W-1 gereği, `SourcingContract120Tests` donmuş kopya); gerekçeli, teslim notunda adıyla.
- **B-4 | DÜŞÜK (paket boşluğu) |** `Evaluating`'de ilk olmayan puan RFx sürümüne koşullu değil; eşzamanlı ödülle yarışta puan `Awarded` sonrası yazılabilir. Paket istemiyor; sahip kararı / sonraki iş.
- **B-5 | DÜŞÜK |** 1.2.0 fixture sha testi CRLF checkout'ta kırmızı olur (`.gitattributes -text` ayrı küçük iş, MOD-0144 kabulünde de açık).
- **B-6 | DÜŞÜK |** "kapanmamış RFx'te izinsiz kullanıcı 403" için ayrı satır yok; genel 403 testi ve X6 koruyor.

## Ölçülmeyenler

Web / vitest / DL-7; CI; canlı tur; güncel `origin/main` (`71b27fd50`) ile birleşik test koşusu (çakışan dosya yok, yalnız diff); Auth rol şablonu (`procurement.sourcing.evaluate`, Ali).
