# MOD-0187 B-6 — CT kabul kaydı 01 (Hasar Talepleri sevkiyat okuyucusu 3.4.0 satır alanları)

- **Tarih:** 2026-12-10. **Yazan:** merkez CT (bağımsız kabul denetçisi, Beste adına). Bu kayıt push, PR ya da merge izni değildir.
- **Karar:** CCC-112 (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-07-01.md`). Bulgu, WP-0187-BRD-01 canlı tur 02'de görüldü.
- **Dal:** `fix/sce/mod-0187-claims-shipment-line-fields`, taban `origin/main` `f5f036a9f`, commit `7431c1f44`.
- **Yöntem:** ayrık detached LF kopya (kaldırıldı). Geliştirici worktree'sine ve ana checkout'a dokunulmadı.

## Sonuç: **KABUL**

## Kapsam

| Kontrol | Sonuç |
|---|---|
| `git diff --name-only f5f036a9f..7431c1f44` | 2 dosya: `ClaimReferenceReader.cs` (+6 / −2), `ClaimReferenceTests.cs` (+26) |
| Sözleşme | değişmedi. `ShipmentLine` (`additionalProperties: false`) 5 zorunlu + 6 isteğe bağlı alan taşır; okuyucunun `OptionalLineTexts` listesi bu 6 adla birebir aynı |
| Tür | her isteğe bağlı alan string ya da null (`type: [string, 'null']` ile uyumlu); tanımsız ya da yinelenen anahtar `ClaimWire.Object` ile reddedilir |
| Tutarlılık | `ReturnReferenceReader.cs` :23, :30 ile aynı ad listesi ve aynı denetim |

## Testler (süzgeçsiz)

SupplyChain tam takımı, kendi replica set'i 27022'de: 1132 başarılı / 0 başarısız / 1 atlanan (`ClaimReplayTests.Receipt_TwoIndependentTestProcesses_DurableRecovery`, kodda sabit Skip). Geliştiricinin sayıları aynı.

## Sabotajlar (CT, geliştiricininkilerden bağımsız)

| # | Değişiklik | Kırmızı |
|---|---|---|
| S1 | satırda her anahtara izin | `Reader_ShipmentLineUndefinedKey_StaysMalformed502` |
| S2 | `fromLocationId` listeden çıkarıldı | `Reader_Shipment340LineFields_ClaimCreateSucceeds` ×2 |
| S3 | null reddedildi | `…ClaimCreateSucceeds` ×2 |
| S4 | tür denetimi kapalı | `Reader_Shipment340LineFieldWrongType_IsMalformed502` ×5 |
| S5 | son alan denetlenmiyor | `…WrongType_IsMalformed502(issueTransactionId)` |

Hepsinde dosyanın sha256'sı önce ve sonra aynı: `c1f44ceb…3b06`.

## Bulgular (hepsi DÜŞÜK)

- **B-1:** `fefoBypassReason` için sözleşmedeki 10–1000 uzunluk sınırı okuyucuda denetlenmiyor. Bu bilinçli bir tercih ve Returns okuyucusuyla tutarlı.
- **B-2:** yanlış tür testi yalnız sayı değeri kullanıyor; nesne, dizi ve bool ayrıca ölçülmüyor. `Text` kontrolü yalnız String'i kabul ettiği için risk düşük.
- **B-3:** başarı, okuyucu ve `ValidateCreate` düzeyinde ölçülüyor; uçtan uca 201 canlı tur 02'nin tekrarında ölçülecek.
- **Bilgi:** sevkiyat kökünde tanımsız anahtarlar zaten kabul ediliyor; sıkı denetim yalnız satır düzeyinde.

## Sıradaki adım

`--no-ff` ile MVP-1 hattına birleştirilir (CCC-112 (1)). Hasar Talebi kaydı canlı turda yeniden denenir. Push ve PR ayrıca sorulur.
