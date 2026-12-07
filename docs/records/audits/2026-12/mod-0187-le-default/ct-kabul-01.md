# MOD-0187 — "Talep Ekle" tüzel kişilik varsayılanı: CT kabul kaydı (01)

- **Tarih:** 2026-12-07 (iş 2026-12-04). **Yazan:** merkez CT (Beste adına). Bu kayıt push, PR ya da merge izni değildir.
- **Yetki:** `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-11.md` BBB-3 (XMC-001 onayı).
- **Commit:** `e16def18a` (detached, taban MVP-1 hattı `f60f16965`); hatta `ee02dfe11` ile `--no-ff` birleştirildi.
- **Sonuç:** **KABUL.**

## Ölçümler

| Ne | Sonuç |
|---|---|
| Değişen dosyalar | `Claims/index.js` (+5; `openCreate` içinde `reset()` sonrası form tüzel kişiliği `legalEntityScope`'a, yalnız listede varsa) + yeni vitest `claims-create-opens-on-page-company.test.js` (5 test). Emsal: MOD-0186 `adc6d29c9`. |
| Düzenleme penceresi | Yok (CU-SCR-02, yalnız oluşturma); 5. test satır eylemlerini sabitliyor. |
| Sabotaj | Düzeltme satırı silindi → 3 kırmızı; geri alma sha256 eşit. |
| CT koşusu, hat `ee02dfe11` (filtresiz) | vitest 344/346 dosya, 2 bilinen kırmızı (`dialog-one-implementation`, `wcn-dialog-one-language`); Diten.Web.Tests 5559 / 25 kırmızı (24 `PvgCaseIntakeTriageWebTests` + 1 `ReturnDetailsBehaviorTests`) — bilinen küme. |
| Canlı (2026-12-07, filo `ee02dfe11`) | Süzgeç GMG + Uygula → "Talep Ekle" penceresi GMG ile açıldı. |

## Yan bulgu ve düzeltme (CT hatası)

- Geliştirici koşusunda bilinen kümenin dışında 32 Web.Tests kırmızısı ve vitest `diten-tags` "en contains duplicate keys" görüldü.
- Kök neden: CT'nin `origin/main` birleştirmesi `0b74681fe` (2026-12-04), iki taraftaki aynı `Perm.Entity.SUPPLIERBINDINGS` satırını (main `44c8121ef`, hat `af23a4e12`, MOD-0360-FU01 DL-1) farklı yerlerde kendiliğinden birleştirip 7 `SharedResource.*.resx`'te çift bıraktı. Birleştirme sonrası Web takımı koşulmadığı için o gün görülmedi.
- Düzeltme: `d5b8c80ce` (hat) — sondaki kopya silindi; 7 dosyada tekrarlanan anahtar 0. Yukarıdaki CT koşusu bu düzeltmeden sonradır.
- Ders: hat birleştirmesinden sonra Web.Tests + vitest koşulur (yalnız çakışan dosyalara bakmak yetmez).
