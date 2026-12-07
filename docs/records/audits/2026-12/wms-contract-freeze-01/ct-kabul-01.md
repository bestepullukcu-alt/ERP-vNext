# WMS / COUNT sözleşme dondurma — CT kabul kaydı (01)

- **Tarih:** 2026-12-07. **Yazan:** merkez CT (Beste adına). Push, PR ya da merge izni değildir.
- **Dal:** `docs/ct/wms-count-contract-freeze-01`, taban MVP-1 hattı `ee02dfe11` (COUNT 1.2.0 yalnız hatta; main 1.1.0).
- **Commit'ler:** A `b0e7ea18e` (COUNT 1.3.0, MOD-0181 D-26 / AA-7, CCC-69); B `0b96f7b0c` (WMS 1.4.0 + COUNT 1.4.0, MOD-0182 DL-3, CCC-33…36, CCC-69).
- **Kapsam (CT ölçtü):** `ee02dfe11..0b96f7b0c` 9 dosya; sözleşme yaml'ları, README, 3 fikstür, 2 sözleşme testi, Gateway sürüm sabiti testi. `ocelot.json` ve `src` farkı boş.
- **Sonuç:** **KABUL.**

## Bağımsız CT ölçümü (ayrık detached LF worktree @ `0b96f7b0c`)

| Koşu | Sonuç |
|---|---|
| `WmsCountBundleContractTests` + `WmsBundleContractTests` | 36 / 0 |
| `Diten.ApiGateway.Tests` (filtresiz) | 477 / 0 |
| CT-SAB: canlı COUNT yaml'ında `rejectCountVariance` listesinden `COUNT_SELF_APPROVAL_FORBIDDEN` silindi | **kırmızı** 1/36 — `The_1_4_0_change_is_additive_only_the_MOD_0182_DL3_scan_session_gate` (canlı dosya 1.3.0 fikstürüne karşı eklemelilik ölçülüyor; 1.3.0 testi fikstürleri karşılaştırır). Geri alma sha `65251baea7d0190a` önce = sonra, status temiz |

Ölçülmedi: InventoryService filtresiz, vitest, Web.Tests filtresiz (yalnız sözleşme/test dosyaları değişti).

## Açık (Beste)

1. A/B'nin hatta girişi (DL-7 kapısı G-1). 2. Öneksiz `scanRef` → REQUIRED mı INVALID mı (CT önerisi INVALID). 3. `approvals.tsv:148` not hücresi; MOD-0178 paket metni WMS 1.5.0 kayması (CCC-36).
