# WP-MVP4-PM-01 — MVP-4: Planning `contractVersion` düzeltmesi (G-4) + SafetyStock MDM adresi

> **TASLAK — başlama kapısı KAPALI.** Program: `docs/roadmap/plans/product-from-mdm-program-2026-11-30.md`. Kod, ortam açma, commit ya da dağıtım izni değildir.

## Künye

| Alan | Değer |
|---|---|
| Paketler | `MOD-0188-demand-planning.md` (`ready-for-dev`; DL-2 "PRODUCT-MASTER açma kapısı", `:39`), `MOD-0191-safety-stock-optimization.md` (`ready-for-dev`) |
| Kimlik | Yeni MOD / FU yok. `verify_module_id.py . --check-id` MOD-0188 "Demand Planning", MOD-0191 "Safety Stock Optimization" → `OK`, çıkış 0 (2026-11-30) |
| Kapsam yargısı | **Kısım 1 kapsamda ve kodu yazılmış:** G-4, MOD-0188 DL-2'nin D5 sürüm kapısıdır (pack `:137,306`: "Main'deki tam `v1` denetimi #227 DL-2 kodunda `v1.1`e geçer"). **Kısım 2:** ayar değeri ortam işidir; kod değişikliği (başlangıç denetimi) için MOD-0191'de hangi dilimin taşıyacağı ölçülmedi — CT karar verir. FU gerekmez |
| Karar kaydı | `docs/records/decisions/2026-11/mod0188-history-unit-mode-owner-decisions-01.md` (Ali, 2026-11-17, D1-D6) |
| CT doğrulayıcı | MVP-4 CT; pack yazarı ElikPenco, onaylayan Beste; birim kararları Ali |
| Durum | **draft** |

## Kısım 1 — MOD-0188: `contractVersion` `v1` → `v1.1` (G-4)

### Bağlam (ölçülen)

- `origin/main` `e51672524`, `services/Diten.PlanningService/src/Diten.PlanningService.Api/Features/DemandPlanning/LiveHistoryImportReferences.cs`:
  - `:19-22` `DemandPlanning:HistoryUnitMode` kurucuda denetlenir (`SingleUnitInterim` ya da `ProductMasterV1`); sınıf scoped kayıtlıdır (`DemandPlanningServiceCollectionExtensions.cs:143`), yani eksik ayar ilk istekte hata verir. Pack `:135` başlangıç doğrulamasını DL-2'ye yazar.
  - `:60` yalnız `Gsku` / `Lsku` kabul edilir; `:61,67` SKU varlığı Model A uçlarından okunur (`api/gskus/{id}`, `api/lskus/{id}`).
  - `:71-73` `SingleUnitInterim`: ürün ana verisi sözleşmesi hiç çağrılmaz, `UnitVerificationPending: true`.
  - `:75-79` `getSku`, `:80-82` `getSkuUom`; her ikisinde `contractVersion` tam `"v1"` beklenir. MDM `"v1.1"` yazar (`Diten.MdmService.Application/Features/ProductMaster/ProductMasterContract.cs:18`) → `ProductMasterV1` modunda **her satır geçersiz** sayılır.
  - `:83` `baseUomId` zorunlu okunur (MDM temel birimsiz kayıtta göndermez — Inventory'deki M-1 ile aynı durum).
  - `:106-109` çağıranın Bearer token'ı iletilir.
- Varsayılan ayar: `Diten.PlanningService.Api/appsettings.json:15` `HistoryUnitMode: SingleUnitInterim`.
- **PR #227** (OPEN, taslak; dal `origin/feature/sce/mod-0188-product-master-uom` `d722bed97`, 2026-11-11; taban `9166569ba`, 9 commit, 31 dosya, +743 / −44; `origin/main` o tabandan 914 commit ileride): aynı dosyada denetim `"v1.1"`e geçmiş (`:83,86`), `lifecycleStatus == Active` denetimi ve dönüşüm kodu eklenmiş. Seviye kabulü aynı (yalnız Gsku / Lsku, `:63`).
- Kapılar (pack `:96,106,136`, karar D1): `ProductMasterV1` paylaşılan ya da kiracıya hizmet veren ortamda yalnız **v1.1 dondurma kaydı + canlı tüketici kanıtı + ayrı kayıtlı sahip açma kararı** birlikte varsa açılır. Dönüşüm kuralları (D6) ayrı pack revizyonudur; #227'nin dönüşüm kodu kapalı kalır.

### Kapsam ve karar

Bu WP yeni kod önermez; **hangi yolla ilerleneceğini** karara bağlar:

| Yol | Ne | Artı / eksi |
|---|---|---|
| A (öneri) | #227'den yalnız DL-2 parçası dar bir dal olarak çıkarılır: D5 (`v1.1` tam eşitlik, eksik / başka sürüm ret), başlangıçta ayar denetimi, `SingleUnitInterim` seçiliyken taslak tüketici çağrısını engelleyen sınır, D2 uyarı regresyonu, testler ve sabotajlar. Dönüşüm kodu alınmaz | Küçük, D6'yı beklemez; #227 ile aynı dosyada çakışma riski → MVP-4 kulesiyle birlikte yapılır |
| B | #227 güncellenip bütün olarak sürdürülür | Tek PR; ama dönüşüm kodu D6 onayı olmadan main'e girer (kapalı da olsa) ve 914 commit'lik fark kapanmalıdır |

Kısım 1'in **kod** kapısı G-1 / G-2 / G-3 değildir: testler Prism ya da MDM'nin biçim kodundan üretilen gövdelerle koşar. **Modu açmak** ayrı iştir ve G-1 + G-2 + sahip kararına bağlıdır (program Bölüm 5).

### Kabul kriterleri (pack DL-2'den; yeni kriter eklenmedi)

- AC-1: `getSku` ve `getSkuUom` yanıtlarının her birinde `contractVersion` tam `v1.1` değilse (eksik dahil) satır kapalı hatayla reddedilir; iş kararı ya da çevrim seçimi sürüm metnine göre dallanmaz (D5).
- AC-2: `HistoryUnitMode` ayarı yoksa servis **başlangıçta** açık hatayla durur; ilk isteğe ertelenmez (pack `:135`).
- AC-3: Ayar açıkça `SingleUnitInterim` iken ürün ana verisi sözleşmesine çağrı yapılmaz (pack `:304` sabotaj 3).
- AC-4: Varsayılan yapılandırma `SingleUnitInterim` kalır; `appsettings.json` değişmez.
- AC-5: D2 uyarısı (eski satırda görünür uyarı) güncel temel birim eşleşse de kalkmaz.
- AC-6: Canlı kabul ilan edilmez; teslim raporu "kod hazır, mod kapalı" der.

### Sabotajlar (pack `:304`)

| # | Değişiklik | Kırmızı olması gereken |
|---|---|---|
| S1 | Eksik ayarda başlangıç hatası koruması kaldırılır | başlangıç testi |
| S2 | `v1.1` tam eşitlik denetimi gevşetilir (ör. `StartsWith("v1")`) | D5 testi |
| S3 | `SingleUnitInterim` seçiliyken tüketici çağrısını engelleyen sınır kaldırılır | çağrı sınırı testi |

### Açık noktalar (kısım 1)

- O-1: Sahip kararı dört seviye diyor (GSKU, LSKU, Bitmiş Ürün, Item); Planning geçmişi yalnız Gsku / Lsku kabul ediyor ve varlığı Model A uçlarından okuyor. Bitmiş Ürün ve Item kabulü MOD-0188 pack revizyonu ister (program B-7).
- O-2: `baseUomId` yokluğu (temel birimsiz kayıt) bugün "geçersiz satır" olur; istenen davranış bu mu, ayrı karantina nedeni mi — MVP-4 kulesi.
- O-3: 1.1.0 dondurulunca `contractVersion` değeri değişirse (program A-5) D5 kapısı yeniden gözden geçirilir (karar D5'in kendi notu).
- O-4: `IProductMasterV1Reader` hâlâ `UnconfiguredFrozenContractReaders`'a bağlı (`DemandPlanningServiceCollectionExtensions.cs:146-147`); MOD-0189 MRP tarafı bu ölçümde okunmadı.

## Kısım 2 — MOD-0191: SafetyStock MDM adresi

### Bağlam (ölçülen, `origin/main` `e51672524`)

- `services/Diten.SafetyStockService/src/Diten.SafetyStockService.Api/appsettings.json:8-11`: `Mdm:LegalEntitiesUrl` ve `Mdm:ProductMasterUrl` boş. Depoda `appsettings.Development.json` yok.
- `Program.cs:92-97`: `ISkuBaseUomReader` → `ProductMasterBaseUomReader`; adres geçerli mutlak URL değilse `BaseAddress` **hiç atanmaz** ve başlangıçta hata verilmez (`:94-95`).
- `Infrastructure/ProductMasterBaseUomReader.cs`: `:12-14` çağıranın Bearer'ı zorunlu; `:15` göreli yol `api/product-master/skus/{skuId}` (`level` yok); `:18` 404 → null; `:19-20` 200 dışı her durum `InvalidOperationException("PRODUCT-MASTER is unavailable.")`; `:27-29` `lifecycleStatus == Active` ve dolu `baseUomId` ister.
- Yol göreli olduğu için ayar **kök adres** olmalıdır (ör. Gateway kökü `http://localhost:5000/`). `README.md:14` "PRODUCT-MASTER base URL for `getSku`" der; `…/api/product-master/` verilirse yol iki kez yazılır. Test `tests/Diten.SafetyStockService.Read.Tests/ProductMasterBaseUomReaderTests.cs:31` kök adres kullanır (`http://127.0.0.1:5059/`).
- `level` gönderilmez: v1.0'da `level` zorunlu (`product-master-bundle.v1.0.openapi.yaml:50`), v1.1'de isteğe bağlı. Okuyucu v1.1 davranışına dayanır.
- Dört başlatma betiğinde SafetyStock'un adı geçmiyor (`git grep -n SafetyStock -- run_all.sh run_watch.sh run-diten.sh watch-diten.ps1` boş); filoda nasıl başlatıldığı ölçülmedi.

### Kapsam

| # | İş | Dosyalar | Not |
|---|---|---|---|
| 1 | Ortam değeri: `Mdm__ProductMasterUrl` ve `Mdm__LegalEntitiesUrl` filo / dev ortamında verilir (Gateway kökü) | Ortam yapılandırması; depo dosyası değil | `appsettings.json` boş kalır (ortama özgü değer kaynağa yazılmaz). Başlatma betiklerine satır eklemek paylaşılan dosya değişikliğidir (XMC-001: sorulur) |
| 2 | README düzeltmesi: değerin kök adres olduğu ve örneği | `services/Diten.SafetyStockService/README.md` | Belge; davranış değişmez |
| 3 | (Karar K-d1) Başlangıç denetimi: adres boş ya da geçersizse servis açık hatayla durur ya da uç açık bir "yapılandırılmadı" 503'ü döner | `Program.cs`, test | Davranış değişikliği → MOD-0191 dilim onayı ister |
| 4 | Tüketici testi: MDM'nin gerçek `getSku` gövdesi (biçim kodundan) okuyucuya verilir; `level`'siz çağrının v1.1'de çözüldüğü kanıtlanır | `tests/Diten.SafetyStockService.Read.Tests/` | — |
| 5 | Canlı kanıt: manuel miktar kaydında aktif SKU'nun temel birimi MDM'den okunur; anahtarsız kullanıcıda davranış kaydedilir | CT | G-1 sonrası |

### Başlama kapısı (kısım 2)

- **G-1** (çağıranın token'ı iletilir; anahtar yoksa MDM 403 → okuyucu "unavailable").
- Safety stock rollerine `mdm.product-master.read` (program A-3; MOD-0191 pack `:712` S-9 açık maddesi aynı konuyu sayar).
- G-2: `level`'siz `getSku` taslak davranıştır; "taslak okuma kabulü" MOD-0191 için kayda geçmelidir (pack `:582`).
- A-2: Ali kullanıcı token'ı iletimini istemezse G-3.

### Kabul kriterleri (kısım 2)

- AC-7: Ortamda adres verildiğinde aktif ve temel birimi olan SKU için okuyucu birimi döner; kayıt `BaseUomId` ile yazılır.
- AC-8: SKU yok / Active değil / temel birimi yok → null (bugünkü davranış); MDM 403 / 5xx → erişilemezlik, kayıt yazılmaz.
- AC-9: README'deki örnek değerle yol tam olarak `/api/product-master/skus/{id}` olur (çift önek yok) — testle gösterilir.
- AC-10 (K-d1 seçilirse): adres boşken servis davranışı açık ve testlidir.

| # | Sabotaj | Kırmızı olması gereken |
|---|---|---|
| S4 | Okuyucudan `lifecycleStatus == Active` denetimi kaldırılır | AC-8 |
| S5 | Göreli yol `skus/{id}` yapılır (önek düşer) | AC-9 |
| S6 | (K-d1) başlangıç denetimi kaldırılır | AC-10 |

## Yapılmayacaklar

- `services/Diten.MdmService/**`, sözleşme dosyaları, `ocelot.json`, `.antigravity/**` değişmez.
- `HistoryUnitMode` varsayılanı değişmez; `ProductMasterV1` hiçbir ortamda açılmaz (ayrı sahip kararı).
- #227'nin dönüşüm kodu bu WP ile main'e alınmaz (D6).
- Push, PR, `main`'e commit yok; stage yalnız açık yolla. PR #227'nin dalına bu WP'den yazılmaz.

## Büyüklük

**Kısım 1: küçük** (yol A; tek dosyada denetim + başlangıç denetimi + testler; iş #227'de büyük ölçüde yazılı). **Kısım 2: küçük** (ortam değeri, README, 1-2 test; K-d1 seçilirse küçük bir kod dilimi). Süre tahmini verilmedi.

## Açık noktalar (ortak)

- O-5: PR #227'nin sahibi ve bugünkü durumu MVP-4 kulesinden öğrenilir (GitHub: OPEN, taslak, son güncelleme 2026-11-11).
- O-6: SafetyStock filoda hangi betikle, hangi ortam değerleriyle başlatılıyor — ölçülmedi.
- O-7: Program çağrı metni kısım 1'in kapısını G-1 olarak anıyordu; ölçüme göre kod G'lerden bağımsız, modu açmak G-1 + G-2 + sahip kararıdır.
