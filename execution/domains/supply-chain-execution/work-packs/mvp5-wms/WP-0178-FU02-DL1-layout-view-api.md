# WP-0178-FU02-DL1 — MOD-0178-FU02 Depo Görünümü 3D, DL-1: `GET /api/warehouse/layout-view` + göz kodu ayrıştırıcısı + Find-only okuyucu

Tarih: 2026-12-07 · Veren: CT (merkez, Beste adına) · Sahip: **Beste** · Yürüten: geliştirici oturumu (MVP-5 depo, merkez)
Durum: **taslak (draft) — kod yok.** Kapanmamış kapılar: K-1 (paket künyesi `draft` → onay satırı kodu yetkilendirmiyor; ready-for-dev sürümü
ve ona yazılmış yeni onay satırı gerekir, S-49), K-3 (dört açık karar), K-4 (taban), K-5 (sıra). **Yayın kapısı** Y-1 (MOD-0018-FU32 Auth
anahtarı) kodlamayı bloklamaz. Bu belge kod, commit, push ya da dağıtım izni değildir.

- Modül: **MOD-0178-FU02 — Warehouse View 3D** (ebeveyn MOD-0178 Putaway / Picking / Packing), servis `Diten.InventoryService` (**5067**,
  AGENTS.md §3; Warehouse süreç içi), kiracı modülü. DL-1 yalnız servis + sözleşme; Web DL-2'dedir. Gateway 5000 değişmez (§15: var olan
  `/api/warehouse/{everything}` rotası); `ocelot.json` kapsam dışı.
- Paket: `execution/domains/supply-chain-execution/module-packs/MOD-0178-FU02-warehouse-view-3d.md` **r4**, LF sha256
  `eb65bba9bb5418f2ab3d276b5d5a950efc763eefe32fbd70a7ffe8c132909686` (CT ölçümü 2026-12-07, `git show origin/main:<yol> | tr -d '\r' | sha256sum`,
  `origin/main` @ `fa6b5d517`; 1130 satır). Künye **`status: draft`**, **`approval_status: pending`**.
- Onay: `origin/main` `execution/approvals/approvals.tsv` **satır 143** — sha `eb65bba9…`, `approve`, HIGH, yazan `bestepullukcu-alt`, onaylayan
  `GMG-ERP`, 2026-12-02 (yol için tek satır). İnceleme: `execution/approvals/reviews.tsv` satır 495 → `docs/records/reviews/MOD-0178/2026-12-02-eb65bba9.md`
  (**UYGUN**, açık engel 0); önceki turlar 492-494 (KOŞULLU).
- Sahip kararları: O-1…O-9, AA-17…AA-21 (paket §19.1); Ali: `ct-owner-decisions-2026-12-03-01.md` **II-2** (üç anahtar → Admin, Viewer,
  WarehouseSupervisor, ShippingPlanner, WarehouseOperator), **II-4** (DL-1 yayın şartı), **II-5** (Auth değişikliği = MOD-0018-FU32 rev 4).
- Dilim: **DL-1** (paket §23 satır 1014; §24 satır 1023), kanıt **E4**. AC-1…AC-15, AC-39…AC-42, AC-18'in sunucu satırı (`scopes[].bins`).
  Sabotaj: S-FU02-1…15, -33…-36, -38…-41, -43…-49, -52, -56…-61 (§24).
- Yetki: paket > `domain-config.md` > `AGENTS.md` > `.antigravity/`. WP ile paket çelişirse **paket geçerlidir**; çelişkiyi CT'ye yaz.

Önek: `S = services/Diten.InventoryService/src/Diten.InventoryService.`, `T = services/Diten.InventoryService/tests/Diten.InventoryService.Tests/`.

## 0. Başlama kapıları (fail-closed — biri tutmazsa kod yok)

| # | Kapı | Bugün (2026-12-07) | Kapanınca |
|---|---|---|---|
| K-1 | **Onay künyesi (S-49).** Paket künyesi `ready-for-dev` olan sürüme yazılmış son `approve` satırı | **KAPALI.** `pack_approval.py check <paket> --ref origin/main` (2026-12-07, ikinci koşu): **çıkış 0, "onaylı — HIGH · onaylayan GMG-ERP · 2026-12-02"** (inceleme `claude UYGUN`; insan adımı: PR #475 açan `bestepullukcu-alt`, birleştiren `gmg-erp`), **ama** "UYARI (S-49): paket künyesi `status: draft` — onay satırı kodu yetkilendirmez; prompt kapısı `ready-for-dev` ister. Onay satırını künyesi ready-for-dev olan sürüme yazın" (ayrıntı: §6 ölçüm notu). Emsal: MOD-0023-FU05 r6d (`approvals.tsv:153`, r6c `:149`'un yalnız-künye sürümü), MOD-0147 S-49, MOD-0180 r11 | **r4b (yalnız künye):** `status: draft` → `ready-for-dev`, `approval_status` alanı kaldırılır (paket standardında yok; `ct_queue.py` `pack_approval_limit` `approved` dışı her değerde durur), `status_note` güncellenir; gövde r4 ile bayt-eşit. → kısa bağımsız kontrol (CT-APR-02) → yeni satır (CT-APR-01; HIGH, yazan ≠ onaylayan, onaylayan Ali / `GMG-ERP`) → `main`'e PR. Yeni sha bu WP'ye yazılır |
| K-2 | Registry satırı `FU-0178-FU02-REG` (paket `status_note`: "Registry satırı yok (CT ekler)") | açık; `execution/registries/**` CT / kullanıcı onayı ister | satır yolu |
| K-3 | §19.5 DL-1 kararları: **K-1** uç adı / parametre / yanıt biçimi, **K-3** ayrıştırıcı düzeni, **K-7** Archived / Inactive davranışı, **K-9** "dolu" = `OnHand ≠ 0`. Dördü de "paket incelemesi (O-9)"nin; UYGUN inceleme `eb65bba9` bunları okudu | paket tablosunda "açık"; CT okuması: UYGUN inceleme + onay satırı CT önerilerini kesinleştirir (O-9) — r4b'nin künye notuna "K-1, K-3, K-7, K-9 kapandı: CT önerisi aynen (O-9, inceleme 2026-12-02-eb65bba9)" yazılır mı? (S-3) | karar satırı |
| K-4 | **Taban.** Kod MVP-5 depo alanıdır; MOD-0178 ailesinin S3 kodu ve WMS-BUNDLE **1.3.0** yalnız MVP-1 hattındadır | ölçüldü: `origin/main`'de WMS-BUNDLE `info.version` **1.1.0** (satır 64); CT zinciri / hat HEAD'inde **1.3.0** (satır 112). Emsal okuyucu `S.Persistence/ThirdPartyLogistics/ThirdPartyWarehouseReader.cs` `main`'de **yok**, hatta var. Auth hibe profili `PutawayPickingPackingEntitlementGrantProfile.cs` ise `main`'de var, hatta yok | Öneri: tek çalışma dalı `feature/sce/mod-0173-inventory-ledger-valuation`, taban **CT'nin verdiği hat HEAD'i** (WP-0182-DL4-FIX01 G-3 deseni); O-1 "MVP-1 hattı beklenmez" = hat birleştirmesini beklemez (S-1) |
| K-5 | **Sıra.** FU02 DL-1 LL-4 listesinde yok (`ct-owner-decisions-2026-12-03-07.md:11`) | **TBD** (S-2) | Beste'nin sırası |
| K-6 | Ölçülen üretim dosyaları değişmemiş: paket atıfları HEAD `c77022209` (§19.2 G-1…G-20) ve `7c0dfb60f` (G-21…G-27) | `S.Infrastructure/Authorization/WarehousePermissions.cs` LF sha `7bf4346ffe35…` hem `origin/main`'de hem hat HEAD'inde aynı; `Implemented` satır 91 (paket atfıyla aynı). Öteki atıflar `<taban>`'da ölçülür | rapora tablo |
| K-7 | **Gateway canlı ölçümü dilimin ilk adımıdır (AC-15):** Gateway 5000 üzerinden `GET /api/warehouse/layout-view` → anahtarsız 403, anahtarlı 200; dilim boyunca `git diff -- gateway/` boş | kod yazıldıktan sonraki ilk canlı adım (uç önce yok) — sıra paketteki gibi | rapor |
| K-8 | Ortam: ana checkout'ta derleme / test yok (Inventory 5067 oradan `dotnet watch` ile koşar); LF ayrık worktree; `INVENTORY_TEST_MONGO` boş → takım kendi replica set'ini açar, 27017 kullanılmaz; aynı anda tek Inventory takımı; çıktı dosyaya (boru yok) | bilinen kural | worktree yolları + `git ls-files --eol` örneği |

### Yayın kapısı (kodlamayı bloklamaz)

| # | Kapı | Bugün | Kaynak |
|---|---|---|---|
| **Y-1** | **MOD-0018-FU32 rev 4.2 Auth kodu `main`'de:** `warehouse.layout-view.read` Auth `KnownKeys`'e (`PutawayPickingPackingEntitlementGrantProfile.cs:74`) ve üç depo rolünün şablonuna girdi | **KAPALI.** FU32 rev 4.2 onaylı (`approvals.tsv:156`, sha `43130db8…`, PR #493 → `fa6b5d517`); **kodu yok**: `git grep "layout-view" origin/main -- services` → 0 sonuç. Profil kapalıdır, bilmediği anahtarı adıyla reddeder (`ValidateDeclaredPermissionSet`) | II-4 (Ali, 2026-12-03): "FU02 DL-1 yayına … main'e birleşmeden çıkmaz"; II-5 |
| Y-2 | WMS-BUNDLE eklemeli sürümü CT tek yazıcı adımıyla donduruldu (K-2 numarası) | açık | paket §15, §24 "Kabul kapısı" |
| Y-3 | XMC-FU02-01 bilgi notu MOD-0173 sahibine (iki koleksiyon Find-only okunur; MOD-0173 dosyası değişmez) | açık | paket §7 |

**Y-1 ne demek:** DL-1 kodu yazılır, test edilir, kabul edilebilir ve hatta birleştirilebilir; ama **hiçbir ortama dağıtılmaz** (dev dahil),
çünkü manifest yeni anahtarı bildirince Auth profili onu tanımaz ve modül kaydını reddeder (II-4'teki okuma; koşuda ölçülmedi). Y-1 kapanınca
dağıtım + AC-15'in ortam satırı.

## 1. Kapsam (paket §5 DL-1 — başka yol yok)

| # | Dosya | Değişiklik |
|---|---|---|
| F1 | `S.Domain/Rules/BinCodeLayout.cs` (**yeni**) | saf ayrıştırıcı (§8.1, AC-2, AC-3) |
| F2 | `S.Application/Features/WarehouseLayoutView/**` (**yeni**) | §10 ağacı: sorgu, işleyici, doğrulayıcı, yanıt (§4.1) |
| F3 | `S.Application/Features/Warehouse/Ports/IWarehouseLayoutReader.cs`, `…/Features/Warehouse/WarehouseLayoutViewOptions.cs` (**yeni**) | okuyucu portu; `MaxBins` (geçici **5 000**, K-4) |
| F4 | `S.Persistence/Warehouse/WarehouseLayoutReads.cs` (**yeni**) | yalnız `Find` / `Aggregate` / `CountDocuments`; `$out` / `$merge` yok (AC-10); emsal `ThirdPartyWarehouseReader.cs:10-55` |
| F5 | `S.Api/Controllers/Warehouse/WarehouseLayoutViewController.cs` (**yeni**) | yalnız GET; `[HasPermission(WarehousePermissions.LayoutViewRead)]`; `inventory.stock.read` iddiası denetleyicide (AA-17, AC-39); `Cache-Control: no-store` (AC-42) |
| F6 | `S.Infrastructure/Authorization/WarehousePermissions.cs` | `LayoutViewRead` sabiti; `Implemented`'e ekleme (`:91`) |
| F7 | `S.Api/Warehouse/PutawayPickingPackingManifestProvider.cs` | anahtar DL-1'de `ApiPermissions` (Tenant) — sayfasız ilk dilim; sayfa DL-2'de |
| F8 | Warehouse DI kayıt uzantısı (dosya adı dilim başında ölçülür) | okuyucu + seçenek kaydı |
| F9 | `T/Warehouse/**` | DL-1 testleri; `WmsBundleContractTests.cs:455`, `WarehouseRegistrationTests.cs:100` yalnız yeni yol / anahtar için genişler |
| — | `docs/analysis/contracts/wms-bundle.openapi.yaml` | **geliştirici yazmaz** — CT tek yazıcı adımı (Y-2) |

**Değişmez (paket §6):** `ocelot.json` ve `gateway/**`; LOCATION (`LocationsController.cs`, `Features/Locations/**`, `LocationRepository.cs`,
`LocationHierarchyRules.cs`, `location.openapi.yaml`); defter (`InventoryLedgerRepository.cs`, `InventoryController.cs`, INVENTORY-BUNDLE);
`**/Traceability/**`, ürün ana verisi; MOD-0178'in var olan özellikleri ve altı denetleyicisi; `services/Diten.AuthService/**` (Y-1 Ali'nin
FU32 işidir); `frontend/**` (DL-2); `.antigravity/**`, `execution/registries/**`, `execution/approvals/**`.
**XMC-001:** MOD-0173 / MOD-0173-FU02 dosyasında değişiklik gerekirse (ör. indeks) **dur**, CT'ye yaz (§4.2 XMC indeks isteği yolu).
**Üretim hatası:** başka modülün kodunda hata görülürse dilim durur, kanıtla CT'ye.

## 2. Kabul ölçütleri → test (paket §16 satır 731-780, §17 satır 783-812)

| AC | Konu (özet; metin paketteki) | Test yeri / türü |
|---|---|---|
| AC-1 | yalnız GET, `[HasPermission]`, anahtarsız 403 + okuyucu çağrılmaz | `AuthorizationGuardTests` + denetleyici testi |
| AC-2, AC-3 | `BinCodeLayout` katı düzen, gidiş-dönüş, ret tablosu; `placed[]` / `unplaced[]`, sayı eşitlikleri | birim |
| AC-4, AC-5 | doluluk `OnHand ≠ 0`, `LocationId ∈ ağaç`; `stockOnNonBin[]`, ağaç dışı stok | gerçek replica set |
| AC-6, AC-41 | durum süzgeci; Archived depo / bölge 404, Inactive 200 + uyarı, `scopes[]` Archived dışlar | gerçek replica set |
| AC-7, AC-40 | kiracı / şirket 404 `UNKNOWN_LOCATION` (Location kolu), bakiye kolu ayrı | iki kiracı / iki şirket fikstürü |
| AC-8 | 400 `INVALID_REQUEST`; sorguda `tenantId` / `legalEntityId` → 400; başlık ≠ token → 403 `CROSS_LE_FORBIDDEN` (ara katman `InventoryScopeResolutionMiddleware.cs`) | denetleyici + çağrı sayaçlı okuyucu sahtesi |
| AC-9 | `MaxBins` aşımı → `requiresScope: true`, okuma yok | çağrı sayacı |
| AC-10 | hiçbir şey yazmaz | mimari test (emsal `BarcodeArchitectureTests.cs:250-253`) |
| AC-11 | `null` yok, tel tipleri | serileştirme testi |
| AC-12 | WMS-BUNDLE yeni sürümü yolu ve şemayı taşır; additive bekçisi yeşil | sözleşme testi (Y-2'den sonra) |
| AC-13 | §8.7 ölçümleri (1k / 10k / 50k; p50 / p95; `explain`; bayt) kabul kaydında | ölçüm betiği, CI'ya bağlanmaz |
| AC-14 | `asOf` = okuma başlangıcı (UTC) | belge + test |
| AC-15 | Gateway canlı (K-7) | canlı |
| AC-39 | `inventory.stock.read` yoksa `stockDetail: false`, `occ` yok | anahtarlı / anahtarsız iddia testi |
| AC-42 | `Cache-Control: no-store` | denetleyici testi |
| AC-18 (sunucu satırı) | `scopes[].bins` alt ağaç sayısı | gerçek replica set |

Sabotajlar: §24 sabotaj listesi DL-1 satırları (yukarıda); her biri üretim satırında, ayrık worktree'de, geri alma LF sha256 önce = sonra; testin
kendi kopyasını bozmak sabotaj sayılmaz (Çekirdek 10). Tablo K-1 kapanınca (r4b) satır numaralarıyla tam yazılır.

## 3. Kurallar

- **Kiracı (Çekirdek 2):** her okuma `TenantId` + `LegalEntityId`; başka kiracı / şirket 404; üretim kodunda sabit kiracı yok.
- **Yetki (Çekirdek 3):** yeni anahtar `warehouse.layout-view.read` (PKS-001 yeni satır gerekmez — paket §14); `[HasPermission]` her eylemde.
- **Dil (Çekirdek 4):** DL-1'de kullanıcıya görünen metin yok (Web DL-2).
- **Denetim:** uç okuma yapar; olay, merkezi denetim kaydı yazılmaz (AC-10) — paket §21.
- **Git (GIT-002):** `main`'e commit / push yok; açık dosya yoluyla stage; yerel commit `feat(wms): MOD-0178-FU02 DL-1 — …`; push / PR Beste'nin onayıyla.

## 4. Ölçüm komutları

- InventoryService takımı **filtresiz** (taban + son; servise dokunulduğu için bütün takım — paket §17); mimari takım; `Diten.InventoryService` build.
- Kapsam kanıtı: `git diff --stat <taban>..<dilim-sonu>` yalnız §1 yolları; `git diff -- gateway/` boş.

## 5. Teslim raporu (sırayla)

1. Paket sha (r4b) + onay satırı; taban ve `merge-base`. 2. K-6 sha tablosu. 3. Ortam. 4. Commit listesi + `diff --stat`. 5. Takım sayıları
(taban / son; kırmızılar adıyla, taban kırmızılarının aynı gün ölçümü). 6. AC tablosu. 7. Sabotaj tablosu. 8. AC-13 ölçümleri. 9. Y-1…Y-3 durumu
(yayın yapılmadı beyanı). 10. Açık noktalar.

## 6. Ölçüm notu — onay aracı (2026-12-07)

`PYTHONUTF8=1 python3 scripts/pack_approval.py check execution/domains/supply-chain-execution/module-packs/MOD-0178-FU02-warehouse-view-3d.md --ref origin/main`,
CT zinciri worktree'si `wms-ct-01`. Birinci koşu (~8 dk 17 sn): S-49 uyarısı + GitHub API'ye ulaşılamadığı için "onay dosyası güvenilmez — hiçbir
onay geçmez", çıkış 1 (`approvals.tsv`'nin `fb2eb2c36129` ve `a945eecdbec4` değişikliklerinin PR birleştirmesi olduğu sorgulanamadı). `gh api`
ardından erişilebilir oldu (`fb2eb2c36…` → PR #487). İkinci koşu: **çıkış 0** — "onaylı — HIGH · onaylayan GMG-ERP · 2026-12-02"; risk HIGH
(ilk onay); bu sürüm için 1 inceleme (`claude UYGUN`); insan adımı PR #475 (açan `bestepullukcu-alt`, birleştiren `gmg-erp`). Aynı çıktıda S-49 uyarısı
yine var: araç satırı geçerli sayar, ama künye `draft` iken satır kodu yetkilendirmez ve prompt kapısı `ready-for-dev` ister → K-1 açık.

## 7. Açık sorular

| # | Soru | Sahip | Öneri |
|---|---|---|---|
| S-1 | Taban: MVP-1 hattı mı (`feature/sce/mod-0173-inventory-ledger-valuation`, WMS-BUNDLE 1.3.0 burada), `origin/main` mı (1.1.0; 1.2.0 / 1.3.0 yok)? | Beste | hat; WMS-BUNDLE sürüm numarası hat üzerindeki sıradan verilir (K-2 / Y-2) |
| S-2 | Kod sırası: LL-4'ün neresine? | Beste | LL-4 listesinin sonuna; belge işi (r4b + onay) şimdiden |
| S-3 | K-1, K-3, K-7, K-9 r4b künye notunda "kapandı (O-9, UYGUN inceleme)" diye yazılsın mı? | CT | evet; gövde değişmez |
| S-4 | r4b onay satırını Ali verir mi (HIGH, yazan ≠ onaylayan)? | Ali | evet; r4 ile aynı gövde, yalnız künye |
| S-5 | FU32 kodu (Y-1) ne zaman `main`'de? | Ali | tarih bilgisi |

## 8. Tahmini boyut

Belge: r4b + kısa kontrol + onay satırı ~0,5 gün. Kod: DL-1 servis + ~35 sabotaj + performans ölçümü **4-5 iş günü** (InventoryService tam takım
her koşuda uzun; sabotajlar ayrık worktree'de tek tek).
