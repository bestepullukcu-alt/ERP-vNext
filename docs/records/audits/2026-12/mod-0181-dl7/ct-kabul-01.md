# MOD-0181 WP-0181-DL7 (ret kararına dört göz) — CT kabul kaydı (01)

- **Tarih:** 2026-12-07. **Yazan:** merkez CT (Beste adına). Push, PR ya da merge izni değildir.
- **İş notu:** `execution/domains/supply-chain-execution/work-packs/mvp5-wms/WP-0181-DL7-reject-four-eyes.md`; kararlar AA-7 / D-26, CCC-69, CCC-78, CCC-82, CCC-83.
- **Dal:** `feature/sce/mod-0181-dl7-reject-four-eyes`, taban `584b66be2` (MVP-1 hattı, dondurma A+B dahil), uç `3d15b20f7`; worktree `C:/Users/Ali/erp-vnext-wt-0181-dl7` temiz.
- **Commit'ler:** `63632e592` (arka uç + AC-53…56), `896017b03` (Fark İzi + AC-57), `3d15b20f7` (28 + 7 resx + AC-58).
- **Sonuç:** **KABUL.** E4 canlı ölçümü hat main'e girip filo bu kodla açılınca (geliştirici koşamadı: dal filoda değil).

## Bağımsız CT ölçümü (ayrık detached LF worktree @ `3d15b20f7`, `INVENTORY_TEST_MONGO` boş)

| Koşu | Sonuç |
|---|---|
| Inventory filtresiz | 2754 / **1** / 4 atlanan. Kırmızı: `Recall.ShipmentReaderTests.At_most_eight_reads_are_in_flight` (30 okumadan biri `Unavailable`) — eşzamanlılık / zaman testi; DL-7 Recall'a dokunmuyor (`git diff 584b66be2..3d15b20f7` Recall yollarında boş); aynı test DL-7 worktree'sinde 3 kez tek başına 11/11 yeşil. Makinede aynı anda başka derleme ve test koşuları vardı → **yük altında kararsız test, DL-7 dışı** |
| Web.Tests `~CycleCount` | 96 / 0 |
| CT-SAB: `RejectCountVarianceHandler.cs` dört göz bloğu silindi | **kırmızı** 8/9 (`CycleCountRejectFourEyesTests`); geri alma sha `3e8ed2da3c058075` önce = sonra, status temiz |

Geliştirici ölçümü (CT tekrarlamadı): Web.Tests 5612 / 25 taban kırmızısı (24 `PvgCaseIntakeTriageWebTests`, 1 `ReturnDetailsBehaviorTests`, MOD-0181 dışı); vitest 6114 / 2 bilinen taban; Gateway 477/0; sözleşme 36/36; 11/11 sabotaj kırmızı; `CentralAuditDeclarationTests` 156/17 değişmedi.

## Açık

- E4 canlı tur (403 iki dilde, Fark İzi ret seçeneği) — hat birleşmesinden sonra.
- CCC-82: onay iletisi ve AC-55 (R) 201 — paketin sonraki revizyonu. CCC-83: Fark İzi yardım metni — ayrı küçük iş.
- Kararsız test `ShipmentReaderTests.At_most_eight_reads_are_in_flight` — ayrı izleme.
