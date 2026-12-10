# WP-0178-FU02-DL1 — MOD-0178-FU02 Depo Görünümü 3D, DL-1: `GET /api/warehouse/layout-view` + göz kodu ayrıştırıcısı + Find-only okuyucu

Tarih: 2026-12-07, akşam yeniden ölçüm · Veren: CT (merkez, Beste adına) · Sahip: **Beste** · Yürüten: geliştirici oturumu (MVP-5 depo, merkez)
Durum: **taslak (draft) — kod yok.** Açık kod başlama kapıları: **K-1** (künye `draft` → r4b + Ali'nin yeni onay satırı; çözüm planı §6),
**K-4** (taban, Beste) ve **K-5** (kod sırası, Beste). K-3'ün dört kararı r4b künye notuyla ve r4b onay satırıyla kesinleşir (K-1'e bağlı).
**Yayın kapısı** Y-1 (MOD-0018-FU32 Auth anahtarı `main`'de) kodlamayı bloklamaz (II-4). Bu belge kod, commit, push ya da dağıtım izni değildir.

> **Durum güncellemesi 2026-12-10 — HAZIR (kod başlayabilir; CCC-111 (5), CCC-113).** Bu blok aşağıdaki 2026-12-07 ölçümünün yerine geçer;
> çelişkide bu blok geçerlidir.
> - **K-1 KAPALI:** r4b `origin/main`'de (LF sha256 `8de8bf21cc07454a…`), onay satırı `approvals.tsv` **:158** (sha eşleşir, yazan
>   `bestepullukcu-alt`, onaylayan `GMG-ERP`, PR #500 ile 2026-12-07'de birleşti). Hattaki kopya hâlâ r4 (`eb65bba9…`, `draft`); **yetkili metin
>   `origin/main`'deki r4b'dir** (gövde r4 ile bayt-eşit). Geliştirici dala r4b paket dosyasını `origin/main`'den alır (yalnız künye farkı).
> - **K-3 KAPALI:** :158 satırının notu K-1, K-3, K-7, K-9 CT önerilerini kesinleştirir.
> - **K-4 KAPALI:** taban MVP-1 hattı (CCC-56), bugünkü uç `7e4e7ab82`.
> - **K-5 KAPALI:** Beste 2026-12-10, CCC-111 (5) "3D DL-1 başlar"; CCC-113 başlatma.
> - **Y-1:** FU32 DL-6 (a) PR #516 ile `main`'de (`0f0cba64a`); hat main'i almadığı için hattan kesilen dalda anahtar yok → AC-15'in anahtarlı
>   200 kolu ve dağıtım, hat main ile eşitlenene kadar ölçülmez (kodlamayı bloklamaz, II-4).
> - Y-2, Y-3 AÇIK (kabul / yayın adımları, kodu bloklamaz).

> **Kapı sözcükleri (bu sürümden itibaren).** **KAPALI** = kapı karşılandı, engel değil. **AÇIK** = engel sürüyor. Önceki sürümde K-1 ve Y-1
> satırlarında "KAPALI" sözcüğü "engel var" anlamında kullanılmıştı; bu sürümde düzeltildi.

- Modül: **MOD-0178-FU02 — Warehouse View 3D** (ebeveyn MOD-0178 Putaway / Picking / Packing), servis `Diten.InventoryService` (**5067**,
  AGENTS.md §3; Warehouse süreç içi), kiracı modülü. DL-1 yalnız servis + sözleşme; Web DL-2'dedir. Gateway 5000 değişmez (§15: var olan
  `/api/warehouse/{everything}` rotası); `ocelot.json` kapsam dışı.
- Paket: `execution/domains/supply-chain-execution/module-packs/MOD-0178-FU02-warehouse-view-3d.md` **r4**, LF sha256
  `eb65bba9bb5418f2ab3d276b5d5a950efc763eefe32fbd70a7ffe8c132909686` (CT ölçümü 2026-12-07 akşam, `git show origin/main:<yol> | tr -d '\r' | sha256sum`,
  `origin/main` @ **`84b0713e4`**; 1130 satır; yolun son commit'i `1a9886071`; CT zincirindeki kopya bayt-eşit). Künye satır 18 **`status: draft`**,
  satır 19 **`approval_status: pending`**.
- Onay: `origin/main` `execution/approvals/approvals.tsv` **satır 143** — sha `eb65bba9…`, `approve`, HIGH, yazan `bestepullukcu-alt`, onaylayan
  `GMG-ERP`, 2026-12-02 (yol için tek satır). İnceleme: `execution/approvals/reviews.tsv` satır 495 → `docs/records/reviews/MOD-0178/2026-12-02-eb65bba9.md`
  (**UYGUN**, satır 13; tek DÜŞÜK bulgu F-3, K-7 ile ilgili, satır 4); önceki turlar 492-494 (KOŞULLU).
- Sahip kararları: O-1…O-9 (`ct-owner-decisions-2026-12-02-02.md`; O-9 satır 16: "CT pakette önerir; paket incelemesinde kesinleşir"), AA-17…AA-21
  (paket §19.1); Ali: `ct-owner-decisions-2026-12-03-01.md` **II-2**, **II-4** (satır 10, DL-1 yayın şartı), **II-5** (satır 11, Auth = MOD-0018-FU32 rev 4);
  CCC-30 "devam" (`ct-owner-decisions-2026-12-07-01.md:40`; CT zincirinde, henüz `main`'de değil).
- Dilim: **DL-1** (paket §23 satır 1014; §24 satır 1023), kanıt **E4**. AC-1…AC-15, AC-39…AC-42, AC-18'in sunucu satırı (`scopes[].bins`).
  Sabotaj: S-FU02-1…15, -33…-36, -38…-41, -43…-49, -52, -56…-61 (§24).
- Yetki: paket > `domain-config.md` > `AGENTS.md` > `.antigravity/`. WP ile paket çelişirse **paket geçerlidir**; çelişkiyi CT'ye yaz.

Önek: `S = services/Diten.InventoryService/src/Diten.InventoryService.`, `T = services/Diten.InventoryService/tests/Diten.InventoryService.Tests/`.

## 0. Başlama kapıları (fail-closed — biri tutmazsa kod yok)

Ölçüm tabanı: `origin/main` @ `84b0713e4`, MVP-1 hattı `feature/sce/mod-0173-inventory-ledger-valuation` @ `ee02dfe11` (yerel = `origin`).

| # | Kapı | Bugün (2026-12-07 akşam) | Durum |
|---|---|---|---|
| K-1 | **Onay künyesi (S-49).** Paket künyesi `ready-for-dev` olan sürüme yazılmış son `approve` satırı | Onay aracı: §7. Künye r4'te `status: draft` + `approval_status: pending` (satır 18-19). İki ayrı engel: (i) `pack_approval.py` S-49 uyarısı (`scripts/pack_approval.py:1511-1512`: "onay satırı kodu yetkilendirmez; prompt kapısı `ready-for-dev` ister"); (ii) `ct_queue.py:1306-1322` `pack_approval_limit` `pending` değerinde her kipte durur. r4b adayı (§6) `ct_queue.pack_approval_decision(<aday>, "dispatch")` → `('ok', None)` | **AÇIK** → §6 r4b planı |
| K-2 | Registry satırı `FU-0178-FU02-REG` (paket `status_note`: "Registry satırı yok (CT ekler)") | ölçüldü: `execution/registries/**`'de `MOD-0178-FU02` satırı yok (`git grep -n "MOD-0178-FU02" origin/main -- execution/registries` → boş). Ama DCP-002 ön kontrolü geçiyor: `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0178-FU02 --name "Warehouse View 3D" --parent MOD-0178 --repo-only` → **çıkış 0**, "OK MOD-0178-FU02: proven against Blueprint/registry" | **KAPALI** (başlama kapısı olarak); satır yazımı ayrı CT kayıt işi, `execution/registries/**` kullanıcı onayı ister |
| K-3 | §19.5 DL-1 kararları: **K-1** uç adı / parametre / yanıt biçimi, **K-3** ayrıştırıcı düzeni, **K-7** Archived / Inactive davranışı, **K-9** "dolu" = `OnHand ≠ 0`. Pakette dördü de "paket incelemesi (O-9)", durum "açık" (satır 953, 955, 959, 961) | O-9 (`…-2026-12-02-02.md:16`) "paket incelemesinde kesinleşir" der; r4 incelemesi UYGUN. r4b künye notu (§6) bunu açıkça yazar: "K-1, K-3, K-7, K-9 CT önerisiyle kesinleşti"; r4b onay satırı bu metni onaylar | **AÇIK → K-1 ile birlikte kapanır** (r4b onay satırı) |
| K-4 | **Taban.** Kod MVP-5 depo alanıdır; MOD-0178 ailesinin S3 kodu ve WMS-BUNDLE **1.3.0** yalnız MVP-1 hattındadır | yeniden ölçüldü: WMS-BUNDLE `info.version` `origin/main` satır 64 **1.1.0**, hat `ee02dfe11` satır 112 **1.3.0**. Emsal okuyucu `S.Persistence/ThirdPartyLogistics/ThirdPartyWarehouseReader.cs` `main`'de **yok**, hatta var. Auth hibe profili `PutawayPickingPackingEntitlementGrantProfile.cs` artık **ikisinde de var** (önceki sürümün "hatta yok" ölçümü eskidi). Hat `origin/main`'in 218 commit önünde ve `main`'in bazı commit'lerini taşımıyor (`merge-base` `adc6d29c9`). CCC-18: hat → `main` "şimdi" | **AÇIK** (S-1, Beste) |
| K-5 | **Sıra.** FU02 DL-1 LL-4 listesinde yok (`ct-owner-decisions-2026-12-03-07.md:11`); CCC-30 "devam" dedi, sıra vermedi | CT önerisi §8 S-2 | **AÇIK** (S-2, Beste) |
| K-6 | Ölçülen üretim dosyaları değişmemiş: paket atıfları HEAD `c77022209` (§19.2 G-1…G-20) ve `7c0dfb60f` (G-21…G-27) | `S.Infrastructure/Authorization/WarehousePermissions.cs` LF sha `7bf4346ffe35…` `origin/main` `84b0713e4`'te ve hat `ee02dfe11`'de aynı. Öteki atıflar `<taban>`'da ölçülür | kod başı adımı (rapora tablo) |
| K-7 | **Gateway canlı ölçümü dilimin ilk canlı adımıdır (AC-15):** Gateway 5000 üzerinden `GET /api/warehouse/layout-view` → anahtarsız 403, anahtarlı 200; dilim boyunca `git diff -- gateway/` boş | kod yazıldıktan sonra (uç önce yok); anahtarlı 200 kolu Y-1'e bağlıdır (Auth anahtarı tanımadan modül kaydı reddedilir — II-4 okuması, koşuda ölçülmedi) | kod sonrası adım |
| K-8 | Ortam: ana checkout'ta derleme / test yok (Inventory 5067 oradan `dotnet watch` ile koşar); LF ayrık worktree; `INVENTORY_TEST_MONGO` boş → takım kendi replica set'ini açar, 27017 kullanılmaz; aynı anda tek Inventory takımı; çıktı dosyaya (boru yok) | bilinen kural | kod başı adımı |

### Yayın kapısı (kodlamayı bloklamaz)

| # | Kapı | Bugün | Durum | Kaynak |
|---|---|---|---|---|
| **Y-1** | **MOD-0018-FU32 Auth kodu `main`'de:** `warehouse.layout-view.read` Auth `KnownKeys`'e (`PutawayPickingPackingEntitlementGrantProfile.cs:74`) ve üç depo rolünün şablonuna girdi (FU32 **DL-6 (a)**; FU32 paket satır 117: "DL-6 (a) FU02 DL-1'den önce main'e girer") | FU32 rev 4.2 onaylı (`approvals.tsv:156`, sha `43130db8…`, 2026-12-03; satır PR #493 → `fa6b5d517` ile `main`'de). Künye `status: ready-for-dev`, `branch: chore/ct/auth-ct-01` (FU32 paket satır 9, 11). **Kod yok:** (1) `git log --oneline origin/main --grep=FU32` → yalnız `docs(auth)` / `docs(approval)` / `docs(review)` commit'leri ve iki birleştirme (#488, #493); (2) `origin/chore/ct/auth-ct-01` @ `ba7b994e3`, `main`'in 0 commit önünde, FU32 commit'leri aynı belge commit'leri; (3) `git log --remotes -S "warehouse.layout-view.read" -- services` → **0 commit** (hiçbir uzak dalda servis kodu yok); (4) `git grep "layout-view" origin/main -- services` → 0. **Auth kuyruğunda satır yok:** `execution/domains/platform-shared-services/work-packs/auth/CT-QUEUE.tsv` (`origin/main`) üç satır: AUTH-FU31-DL1, AUTH-FU31-DL2, AUTH-FU03-DL1 (üçü ACCEPTED); `ct-queue-registry.tsv:12` "FU32 after FU31 code" der | **AÇIK** | II-4, II-5 (Ali, 2026-12-03) |
| Y-2 | WMS-BUNDLE eklemeli sürümü CT tek yazıcı adımıyla donduruldu (K-2 numarası) | açık | **AÇIK** | paket §15, §24 "Kabul kapısı" |
| Y-3 | XMC-FU02-01 bilgi notu MOD-0173 sahibine (iki koleksiyon Find-only okunur; MOD-0173 dosyası değişmez) | açık | **AÇIK** | paket §7 |

**Y-1 ne demek:** DL-1 kodu yazılır, test edilir, kabul edilebilir ve hatta birleştirilebilir; ama **hiçbir ortama dağıtılmaz** (dev dahil),
çünkü manifest yeni anahtarı bildirince Auth profili onu tanımaz ve modül kaydını reddeder (II-4'teki okuma; koşuda ölçülmedi). Y-1 kapanınca
dağıtım + AC-15'in ortam satırı. [Ç] FU32 DL-6 "FU02'nin main'deki onay satırlı sürümüne bağlı" der (FU32 paket satır 117); r4b kendi onay satırını
alınca bu bağ r4b satırına geçer, FU32 metni değişmez.

## 1. Kapsam (paket §5 DL-1 — başka yol yok)

| # | Dosya | Değişiklik |
|---|---|---|
| F1 | `S.Domain/Rules/BinCodeLayout.cs` (**yeni**) | saf ayrıştırıcı (§8.1, AC-2, AC-3) |
| F2 | `S.Application/Features/WarehouseLayoutView/**` (**yeni**) | §10 ağacı: sorgu, işleyici, doğrulayıcı, yanıt (§4.1) |
| F3 | `S.Application/Features/Warehouse/Ports/IWarehouseLayoutReader.cs`, `…/Features/Warehouse/WarehouseLayoutViewOptions.cs` (**yeni**) | okuyucu portu; `MaxBins` (geçici **5 000**, K-4 paket kararı — DL-1 başlangıç değeri) |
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

## 6. K-1 çözüm planı — r4b (yalnız künye; paket dosyası bu WP ile değiştirilmedi)

Desen: MOD-0023-FU05 r6d (`approvals.tsv:153`, "ready-for-dev sürümü (S-49): r6c … ile aynı gövde, yalnız künye"; commit `083480368`: künye +
kısa kontrol kaydı `docs/records/reviews/MOD-0023/2026-12-03-6b1fec2b.md`). **Fark:** r6d gövdedeki tepe notunu da değiştirmişti; r4b'de
**gövde r4 ile bayt-eşit** kalır. Sonuç: gövdedeki tepe notu ("Taslak r4 (2026-12-02)", paket satır 35) ve §19.5 tablosundaki "açık" etiketleri
olduğu gibi kalır; künye ile gövde arasındaki bu fark bilinçlidir ve `status_note`'ta açıklanır (kısa kontrol bunu bulgu olarak yazabilir — S-3).

**Diff (künye, `origin/main` r4 → r4b; uzun satırların r4 metni kısaltıldı):**

```diff
@@ -18,3 +18,2 @@
-status: draft
-approval_status: pending
-revision: "r4 (2026-12-02) — bağımsız inceleme 2026-12-02-047f8849 (… r4 revision metninin devamı …)"
+status: ready-for-dev
+revision: "r4b (2026-12-07) — yalnız künye: status draft → ready-for-dev; approval_status alanı kaldırıldı; status_note güncellendi (S-49: onay satırı künyesi ready-for-dev olan sürüme yazılır; r4 eb65bba9 metni, inceleme UYGUN docs/records/reviews/MOD-0178/2026-12-02-eb65bba9.md, onay satırı execution/approvals/approvals.tsv:143 GMG-ERP — draft sürüme yazıldığı için kodu yetkilendirmez; MOD-0023-FU05 r6d emsali, approvals.tsv:153). Gövde r4 ile bayt-eşit; metin, kapsam, AC, dilim, sabotaj ve açık kararlar değişmedi. r4 (2026-12-02) — bağımsız inceleme 2026-12-02-047f8849 (… r4 revision metninin devamı aynen …)"
@@ -23 +22 @@
-status_note: "draft r4 — yalnız sahip incelemesi için; kod izni yok. r3 incelemesinin (… r4 metni …)"
+status_note: "ready-for-dev r4b — yalnız künye değişti (status draft → ready-for-dev, approval_status kaldırıldı; S-49). İçerik r4 eb65bba9 ile aynı: inceleme UYGUN (2026-12-02-eb65bba9), onay satırı approvals.tsv:143 (yazan bestepullukcu-alt, onaylayan GMG-ERP, HIGH) draft sürüme yazıldı ve kodu yetkilendirmez. Kod izni yok — r4b kısa bağımsız kontrol (CT-APR-02) + yeni onay satırı (CT-APR-01, HIGH, yazan ≠ onaylayan, onaylayan Ali / GMG-ERP) bekler. DL-1 kararları K-1, K-3, K-7, K-9 CT önerisiyle kesinleşti (O-9, ct-owner-decisions-2026-12-02-02.md:16; inceleme 2026-12-02-eb65bba9 UYGUN, K-7 için F-3 DÜŞÜK notu); §19.5 tablosu gövdede r4 metniyle kalır. Açık kalanlar K-2, K-4, K-6, K-12, her biri kendi dilim kapısına bağlı. Yayın kapısı: MOD-0018-FU32 Auth anahtarı main'e girmeden DL-1 yayına çıkmaz (II-4). Registry satırı yok (CT ekler; FU-0178-FU02-REG). branch / target: TBD — CT hattı kararı."
```

Değişmeyen künye satırları: `approver: TBD (CT-APR-01; yüksek risk)`, `branch: TBD`, `target: TBD` (onay `approvals.tsv`'den okunur; dal K-4 kararıyla
WP'ye yazılır, künyeye değil — r6d deseni).

**CT ölçümü (aday, 2026-12-07):** yukarıdaki metinle (r4 metninin devamı aynen) üretilen adayın LF sha256'sı
**`8de8bf21cc07454a6896a1e98cce9a3f1b250ba1dde673daa4416ae567519cab`**; satır sayısı 1131 → 1130 (`approval_status` satırı gitti);
künye kapanışından sonraki gövde r4 ile bayt-eşit; `ct_queue.pack_approval_decision(<aday>, "dispatch")` → `('ok', None)`. Sha yalnız bu metin için
geçerlidir; metinde tek karakter değişirse yeniden hesaplanır. Aday dosyası CT oturumunun geçici dizinindedir, depoya yazılmadı.

**Sha ve gövde eşitliği komutları (r4b commit'inden sonra, CT zincirinde):**

```bash
P=execution/domains/supply-chain-execution/module-packs/MOD-0178-FU02-warehouse-view-3d.md
git show HEAD:$P | tr -d '\r' | sha256sum                                    # yeni sha (onay satırına bu yazılır)
diff <(git show origin/main:$P | tr -d '\r' | sed '1,/^---$/d') \
     <(git show HEAD:$P        | tr -d '\r' | sed '1,/^---$/d') && echo "gövde bayt-eşit"   # künye kapanışından sonrası
git diff -U0 origin/main HEAD -- $P                                          # yalnız satır 18-20 ve 23 görünmeli
PYTHONUTF8=1 python3 scripts/pack_approval.py check $P --ref HEAD           # S-49 uyarısı olmamalı (onay satırı gelene dek "onaysız" der)
```

**Sıra:** (1) CT r4b'yi yazar ve commit eder (Beste). (2) Kısa bağımsız kontrol (CT-APR-02): yalnız künye farkı + gövde eşitliği + K-1/K-3/K-7/K-9
notunun O-9 ve UYGUN incelemeye dayandığı; kayıt `docs/records/reviews/MOD-0178/2026-12-07-<sha8>.md`, `reviews.tsv` satırı. (3) Onay satırı
(CT-APR-01; HIGH, yazan `bestepullukcu-alt`, onaylayan Ali / `GMG-ERP`; not: "ready-for-dev sürümü (S-49): r4 (eb65bba9, approvals.tsv:143) ile aynı gövde,
yalnız künye; DL-1 kararları K-1/K-3/K-7/K-9 O-9 ile kesinleşti"). (4) `main`'e PR (önce `origin/main` alınır; Ali merge commit ile birleştirir).
(5) Yeni sha ve satır numarası bu WP'nin başına yazılır; K-1 ve K-3 KAPALI olur.

## 7. Ölçüm notu — onay aracı (2026-12-07)

**Öğle koşusu** (`origin/main` @ `fa6b5d517`): birinci koşu GitHub API'ye ulaşamadı → çıkış 1; ikinci koşu **çıkış 0** — "onaylı — HIGH · onaylayan
GMG-ERP · 2026-12-02"; 1 inceleme (`claude UYGUN`); insan adımı PR #475 (açan `bestepullukcu-alt`, birleştiren `gmg-erp`); aynı çıktıda S-49 uyarısı.

**Akşam koşusu** (`PYTHONUTF8=1 python3 scripts/pack_approval.py check <paket> --ref origin/main`, `origin/main` @ `84b0713e4`): **çıkış 0** — "sonuç: onaylı — HIGH · onaylayan GMG-ERP · 2026-12-02"; ilk onay; bu sürüm için 1 inceleme `claude UYGUN` (başka sürümlere 3, UYGUN DEĞİL 0); insan adımı: satırı ekleyen `bestepullukcu-alt`, birleştiren `gmg-erp` (`a778a32a96b9`, PR #475). Çıktının ikinci satırı yine **"UYARI (S-49): paket künyesi `status: draft` — onay satırı kodu yetkilendirmez; prompt kapısı `ready-for-dev` ister"** → K-1 AÇIK. Araç `approval_status`'u okumaz; `pending` değerini dağıtım kapısı (`ct_queue.py:1306-1322`) durdurur.

## 8. Açık sorular

| # | Soru | Sahip | Öneri |
|---|---|---|---|
| S-1 | Taban (K-4): MVP-1 hattı mı (`ee02dfe11`; WMS-BUNDLE 1.3.0 ve emsal okuyucu burada), `origin/main` mı (1.1.0; okuyucu yok)? | Beste | **hat** (tek çalışma dalı; BBB-8 emsali `ct-owner-decisions-2026-12-04-11.md:19`, derleme ayrık worktree'de). Hat → `main` birleştirmesi (CCC-18) kod başlamadan biterse taban o birleştirmeyi içeren `origin/main` olur — iki yol aynı yere çıkar |
| S-2 | Kod sırası (K-5) | Beste | CT kod kuyruğunda **MOD-0190 DL-4'ün arkasına** [Ç]: FU02 DL-1 yayına FU32 DL-6 (a) `main`'e girmeden çıkamaz ve FU32'nin bugün kodu ve kuyruk satırı yok (Y-1); DL-4 ise yalnız r9e künyesini bekler. Belge işi (r4b + kontrol + onay satırı) şimdiden, paralel |
| S-3 | r4b'de gövde bayt-eşit kalsın mı (tepe notu "Taslak r4" ve §19.5 "açık" etiketleri gövdede kalır), yoksa r6d gibi tepe notu da güncellensin mi? | CT (Beste'ye bilgi) | **bayt-eşit**: kısa kontrol tek `diff` ile biter; uyumsuzluk `status_note`'ta açıklanır, gövde bir sonraki içerik revizyonunda (G-15 güncellemesiyle, II-4 notu) hizalanır |
| S-4 | r4b onay satırını Ali verir mi (HIGH, yazan ≠ onaylayan)? | Ali | evet; r4 ile aynı gövde, yalnız künye |
| S-5 | FU32 DL-6 (a) kodu (Y-1) ne zaman ve hangi kuyrukta? Bugün kod commit'i yok, Auth kuyruğunda satır yok | Ali | Auth kuyruğuna `AUTH-FU32-DL6` (ya da FU32'nin kendi dilim sırası DL-0 → … ise o sıra) satırı + tarih; kodlamayı bloklamaz, yalnız yayını |

## 9. Tahmini boyut

Belge: r4b + kısa kontrol + onay satırı ~0,5 gün. Kod: DL-1 servis + ~35 sabotaj + performans ölçümü **4-5 iş günü** (InventoryService tam takım
her koşuda uzun; sabotajlar ayrık worktree'de tek tek).
