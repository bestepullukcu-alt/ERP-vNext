# MOD-0182 WP-0182-DL3 — CT kabul kaydı (02): D-2(b) metin eşlemesi ve hatta alma

- **Tarih:** 2026-12-08. **Yazan:** merkez CT (Beste adına). Önceki kayıt: `ct-kabul-01.md` (KABUL — KOŞULLU, `0d61857fa`).
- **Kararlar:** CCC-86 (XMC-001 izni, 0178/0181 Web eşlemesi), CCC-87, CCC-88, CCC-96 (CONSUMED / INVALID metinleri servisten).
- **Yeni commitler:** `870359a51` (REQUIRED eşlemesi: `WarehouseProxy`, `CycleCountProxy`, `CycleCountsController` + CountSheet
  ailesi), `c64876cf3` (CONSUMED / INVALID: 3 aile × 7 dil = 42 resx satırı, servis `BarcodeText.*.resx` değerleri birebir).
- **Sonuç:** **KABUL.** 01'in 1. koşulu (D-2(b) metni ekranda yok) kapandı; 2. ve 3. maddeler CCC-87 / CCC-88 ile karara bağlandı.
  Kalan tek açık: canlı tur (1)–(6), hat → main birleşmesinden sonra.

## Bağımsız CT ölçümü

Ayrık detached LF worktree @ `c64876cf3`.

- `0d61857fa..c64876cf3` Web dışında 0 dosya; resx'te silinen satır 0; `frontend/Diten.Web/Resources/**` yinelenen anahtarlı dosya 0.
- Web.Tests (`Warehouse|CycleCount` süzgeci): **704 / 0**.
- CT-S1: `CountSheet.tr.resx` CONSUMED metni değiştirildi → kırmızı `DL3_the_scan_session_refusal_maps_to_its_key_in_all_seven_languages_of_the_count_sheet`;
  sha256 önce = sonra `eee90c19…`, `git status` temiz, worktree kaldırıldı.
- Servis okuması: onay kapısının INVALID nedenleri (`ScanSessionFault`: NoOwnEvent, StepMissing, StepNotTaken, OtherBin, TooOld)
  `Error.BARCODE_SESSION_INVALID.Gate` metninin ("kullanıcı, görev, lokasyon ya da süre") kapsamında.

**Geliştirici ölçümü (CT tekrarlamadı):** 7 sabotajın 7'si kırmızı; tam Web.Tests 5599 / 25 kırmızı (taban küme:
`PvgCaseIntakeTriageWebTests` 24, `ReturnDetailsBehaviorTests` 1); vitest 2 kırmızı (yol ayıracı; taban olduğu ölçülmedi, hat
birleşmesinden sonra CT ölçer).

## Bilinen sınır (not)

`WarehouseProxy.KeyFor` Activity / Exceptions / Integration / Packing / Outbound ekranlarında da kullanılır; bu ekranlar okutma
kodlarını almaz (kod yalnız onay uçlarından döner). Alırlarsa ailelerinde metin olmadığı için anahtar adı görünür. İş yok; not.

## Hatta alma (2026-12-08)

- `--no-ff` birleştirme: hat `b47e216bf` → **`0aac57353`** (standing CT onayı). Birleşik ağaç CT'nin ölçtüğü `c64876cf3` ağacıyla
  birebir aynı (`git diff` boş).
- vitest taban ölçümü: `dialog-one-implementation` ve `wcn-dialog-one-language` hat tabanı `b47e216bf`'de de 2 / 2 kırmızı (yol ayıracı)
  → taban; bu dilimle ilgisiz.
