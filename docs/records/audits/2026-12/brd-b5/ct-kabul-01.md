# BRD B-5 — katalog yükleyici dosya başına yakalama: CT kabul 01

- Tarih: 2026-12-10 · CT (merkez, Beste adına) · Karar: CCC-113 (1)
- Dal: `fix/platform/brd-catalog-load-per-file` @ `8cf08d394` (taban `origin/main` `f5f036a9f`)
- Kaynak bulgu: BRD canlı tur 02 B-5 — bir tohum dosyası (`mod-0290-gsku-reference.json`, `VERIFIED_GSKU_CATALOG_CONTRACT_REQUIRED`) hata verince sonraki dosyalar yüklenmiyordu.

## Sonuç: KABUL

## Kapsam (2 dosya)

- `services/Diten.Platform/src/Diten.Platform.API/Services/BusinessReferenceData/BusinessReferenceDataCatalogLoadWorker.cs` — her `LoadFromFileAsync` kendi try/catch'inde; hata `LogError(ex, "... file={File}")` ile yazılır, döngü sürer; iptal (`OperationCanceledException` + `stoppingToken`) yeniden fırlatılır; `FailOnBlockedConflicts` davranışı değişmedi; yeni özet satırı `files_total / files_failed / blocked_conflicts`. CT diff okuması: temiz.
- `services/Diten.Platform/tests/Diten.Platform.Application.Tests/BusinessReferenceData/BusinessReferenceDataCatalogLoadWorkerTests.cs` — yeni, 4 test (Moq; Mongo yok).

## Testler (`Diten.Platform.Application.Tests`, süzgeçsiz, `DITEN_TEST_MONGOD` = mongod 9.0)

| Koşu | Toplam | Başarılı | Kırmızı |
|---|---|---|---|
| Geliştirici, uç | 9718 | 9699 | 19 |
| Geliştirici, taban `f5f036a9f` | 9714 | 9695 | 19 |
| **CT, uç (bağımsız)** | **9718** | **9699** | **19** (13 dk 43 sn) |

19 kırmızı = 15 benzersiz ad; hepsi tabanda da kırmızı (AuditOutboxTemporalStorageMigration ×5, BRD VerifiedMarketOperational ×6, PlatformMongoTestLock, PlatformTestMongo, PpmAuditRetentionPolicySeed, VerifiedMarketOperationalConfiguredReferenceTenant). Yeni kırmızı yok.

## Sabotaj

| # | Sabotaj | Sonuç | Geri alma |
|---|---|---|---|
| (a) geliştirici | dosya başına catch silindi | 3/4 kırmızı | bayt-eşit |
| (b) geliştirici | log'dan dosya adı çıkarıldı | 1/4 kırmızı | bayt-eşit |
| **(c) CT** | iptal dalında `throw;` → `continue;` (iptal yutulur) | 1/4 kırmızı (`Cancellation_during_a_file_stops_the_loop`) | bayt-eşit, sha256 `9e187340adb3b9f2…` önce = sonra |

## Bulgular

- B-1 (düşük, kapsam dışı): `mod-0290-gsku-reference.json` dev'de her açılışta ERROR yazmaya devam eder; dosyanın genel yükleyiciden çıkarılması MOD-0290 sahibinin kararı.
- B-2 (düşük, bilgi): hatalı dosya başlangıcı durdurmaz; yalnız log + `files_failed`. Durdurma kuralı istenirse ayrı karar.

## Sonraki adım

Hatta alma: hat tabanlı dala cherry-pick → `--no-ff` hatta (CT kalıcı izni). `main` PR'ı (push / PR) Beste'nin ayrı onayıyla.
