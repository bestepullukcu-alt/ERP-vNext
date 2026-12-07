# WP-MOD0188-DL3 — Talep planlama DL-3: bağlı koşu (bound-run 1.0.0) üretici kanıtları, Q-5 / Q-6 / Q-7, MOD-0190 okuma kanıtı

Tarih: 2026-12-03 · Veren: CT (WMS CT oturumu, merkez / Beste adına) · Durum: **HAZIR (CT, 2026-12-07) — §4 Karar 1–4 (QQ-1…QQ-4) ve Karar 5–8 (CCC-26…29) kararlandı; K-3 KAPALI: MOD-0191 DL-2 CT kabulü teyit edildi (SMALL-01 KABUL `08f5a0e77`, DL1-TG KABUL `e3c70b2cf`) ve CCC-80 bu işi kod kuyruğuna aldı — bu satır CT'nin "DL-3 başlar" brifidir. Dal: `feature/sce/mod-0188-dl3-bound-run-producer`, taban o günün `origin/main`'i (K-1 başta yeniden ölçülür)**

- **Modül:** MOD-0188 Demand Planning (supply-chain-execution), kiracı modülü, MVP-4, sahip Beste (paket künyesi `owner`).
- **Servis:** `Diten.PlanningService`, port **5068** — `AGENTS.md` §3 tablosu satır 82 (`origin/main` @ `9ecce653c`, ölçüldü); geçici
  servis, nihai birleşim hedefi `Diten.SupplyChainService` (paket künyesi). Gateway 5000; demand yolları `origin/main`
  `gateway/Diten.ApiGateway/ocelot.json:3-17` (`/api/v2/demand` ve `/api/v2/demand/{everything}` → `localhost:5068`, GET/POST/PUT/PATCH/
  OPTIONS/DELETE). `ocelot.json` bu WP'nin kapsamında **değildir** (paket §15 r2 K-7, AC-D30, AC-D38).
- **Paket (iki sürüm var — hangisinin bağlayıcı olduğu §0 K-1 ve §4 Karar 1):**
  - `origin/main`: `execution/domains/supply-chain-execution/module-packs/MOD-0188-demand-planning.md` **r4**, LF sha256
    `5619413d0121c0fbe6744100b730441d78947c579c9c2acdc07feb22e28095e4` (CT ölçümü 2026-12-03, `origin/main` @ `9ecce653c`).
  - Bu CT çalışma ağacı (`wms-ct-01`, ayrık HEAD `aa25421a1`): aynı yol **r5e**, LF sha256
    `c72ac6e07c42296ed29c504c637ccf0ecb9501d044f2bd8b9a6df30d15af4e81`. `main`'de değil.
- **Onay:** `origin/main` `execution/approvals/approvals.tsv` **satır 123** — bu paket yolu için **son** satır: sha `5619413d…5e4`,
  `approve`, risk HIGH, yazan `bestepullukcu-alt`, onaylayan `GMG-ERP` (Ali), 2026-11-30; commit `f033a7362`, PR #465 (birleştirme
  `8114a4392`, birleştiren `GMG-ERP`, 2026-12-01). r5e için onay satırı **yok** (bu worktree'nin `approvals.tsv`'sinde de yok).
- **İncelemeler:** r4 → `execution/approvals/reviews.tsv:434` (`origin/main`) → `docs/records/reviews/MOD-0188/2026-11-30-5619413d.md`
  (**UYGUN**, 2 düşük: F-1 başlıksız / doğrulanamayan şirketin AC-D38'de kodu yok; F-2 MOD-0190 §26.4 çapraz notu). r5e →
  `docs/records/reviews/MOD-0188/2026-12-02-c72ac6e0.md` (**UYGUN**, bulgu yok, "kısmi inceleme"); satırı yalnız bu worktree'de
  (`reviews.tsv:483`), `main`'de değil.
- **Sahip kararları:** `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-02-04.md` **AA-2** ("MOD-0188 DL-3 **başlar**, MOD-0189
  DL-2 ön koşulu"; `main`'de); `ct-owner-decisions-2026-12-02-05.md` **BB-7** ("MOD-0188 r5, DL-3 ile aynı onay turunda"),
  `ct-owner-decisions-2026-12-02-07.md` **DD-6**, `ct-owner-decisions-2026-12-03-07.md` **LL-4** (kod sırası) — bu üçü yalnız bu worktree'de
  (ölçüldü: `origin/main` `docs/records/decisions/2026-12/` listesinde `-02-05` ve sonrası yok). DL-3 içeriği: `docs/records/decisions/2026-11/`
  `ct-owner-decisions-2026-11-30-02.md` madde 1 (Q-5…Q-8) ve `ct-owner-decisions-2026-11-30-03.md` §2 (D-4). Sözleşme:
  `execution/domains/supply-chain-execution/work-packs/WP-MOD0189-BOUND-RUN-CONTRACT.md` 1.0.0 FROZEN (K-1…K-12; §2 bağ kaydı, §7 tarihsel
  okuma sınırı, §9 olaylar).
- **Dilim:** DL-3 (paket `Teslim dilimleri`, r4 satır 44 / r5e satır 129). **Kanıt seviyesi:** HIGH (aynı satırın kanıt hücresi). Kabul
  ölçütleri **AC-D30…AC-D38**. DL-3 DL-1'e dayanır; DL-1 / DL-2'nin onaylı kapsamını (AC-D01…AC-D29) yeniden açmaz (r4 satır 50).
- **Dil:** DL-3'te ekran yok. Yeni kullanıcı metni çıkarsa 7 dil şarttır (kiracı modülü); çıkması beklenmez.
- **Yetki sırası:** paket > `domain-config.md` > `AGENTS.md` > `.antigravity/`. WP ile paket çelişirse **paket geçerlidir**; çelişkiyi CT'ye
  yaz, kendin çözme.

Bu belge kod, commit, push, PR ya da dağıtım izni değildir.

## 0. Başlama kapıları (fail-closed — biri tutmazsa kod yok)

Ölçüm tabanı: `origin/main` `9ecce653c` (2026-12-03). Satır numaraları bu commit'tendir; dilim başında yeniden ölçülür.

**Güncelleme 2026-12-07 (CT, `origin/main` @ `fa6b5d517`, 2026-12-04 15:02 +0300; salt-okunur `git show` / `git diff`):**

| Kapı | Ölçüm (komut → sonuç) | Durum |
|---|---|---|
| K-1 | `git show fa6b5d517:<paket> \| tr -d '\r' \| sha256sum` → `5619413d…5e4` (r4); `approvals.tsv`'de bu yolun son satırı **123** (`5619413d…`, `approve`, HIGH; önceki satır 104 eski baytlara bağlı). Bu CT çalışma ağacında paket hâlâ r5e `c72ac6e0…`, onay satırı yok (QQ-1: r5e onay satırı olmadan `main`'e girmez). Not: bu çalışma ağacının `approvals.tsv`'sinde satır 123 **yok** (yalnız satır 104) — CT zinciri bu dosyada `main`'in gerisinde; dal `origin/main`'den açılacağı için K-1'i etkilemez | **tutar** (r4) |
| K-2 | QQ-1 (r4) ve QQ-2 (`origin/main`'den kısa dal) kararlandı — `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-12.md`; kayıt yalnız CT zincirinde, `main`'de değil (`main`'e taşınması CT kayıt işi) | **tutar** |
| K-3 | LL-4 kaydı (`ct-owner-decisions-2026-12-03-07.md`) artık `main`'de; BB-7 (`-02-05`), DD-6 (`-02-07`) de `main`'de. LL-4 ön koşulları: hat birleştirmesi bitti (RR-2, `ct-owner-decisions-2026-12-04-01.md`, taban `9b57823f9`); MOD-0182 DL-4 FIX-01 birleşti ve canlı turu yazıldı (SS-9 `ddf17b87a`; `8ded6cb23`); MOD-0186 DL-6 CT kabulü (WP-0184-DL3 durum satırı, K-2). Sıradaki halka **MOD-0191 DL-2**: kod teslim edildi (`8c3717457`, `4eb67cd8d`); CT kabul kaydı DL-2 dalında görüldü (`50f3a9c20`, 2026-12-07, KABUL — KOŞULLU), CT teyidi ve "DL-3 başlar" brifi yok. Ayrıca Beste 2026-12-04'te MOD-0184 DL-3'ü "sıradaki kod işi" dedi (WP-0184-DL3 S-1); iki DL-3'ün sırası CT brifinde yazılır | **kapalı (2026-12-07, CCC-80; durum satırı)** |
| K-4 | `git diff --stat 9ecce653c fa6b5d517 -- services/Diten.PlanningService gateway/Diten.ApiGateway/ocelot.json` → **boş**; aynı aralıkta `services/Diten.PlanningService/contracts` ve `docs/analysis/contracts/demand.openapi.yaml` de boş. §1 ve §2'deki bütün satır atıfları `fa6b5d517`'de geçerli; `ocelot.json:3-17` demand rotaları aynı (→ `localhost:5068`) | **tutar** |
| K-5 | QQ-3: sayım geliştiricinin kendi test veritabanında; paylaşılan veriyle sayım canlı turda. Kayıt yeri §4 Karar 6'ya bağlı (açık) — sayım koşulabilir, kaydın yolu kararla kesinleşir | **tutar** (yer: Karar 6) |
| K-6 | `AGENTS.md:82` Planning Service **5068** (`fa6b5d517`); Mongo test korumaları yerinde: `HistoryImportMongoIntegrationTests.cs:16` (değişken yoksa atla), `:59` (port 31994–39994, `rs-mod0188`); `AcceptedDemandHistoryMongoIntegrationTests.cs:31` (PlanningService farkı boş olduğundan aynı) | **tutar** |
| K-7 | Dilim başı taban koşusu geliştiricinin ilk adımıdır; CT ölçemez | dilim başında |
| K-8 | Paket r4 baytları `fa6b5d517`'de aynı (K-1) → satır numaraları geçerli; örnek: 44 DL-3 satırı, 212 `demand.plans.consume`, 303 r3/r4 AC başlığı, 315 ortak kanıt bölüşümü. Sözleşme `WP-MOD0189-BOUND-RUN-CONTRACT.md` `main`'de | **tutar** |

Sonuç: K-1, K-2, K-4, K-5, K-6, K-8 tutar; **K-3 açık**; §4 Karar 5–8 açık. Bu nedenle durum **TASLAK** kalır; "hazır" yalnız Karar 5–8
sahipçe kapanınca ve K-3 CT brifiyle açılınca yazılır. Dal (QQ-2): CT önerisi `feature/sce/mod-0188-dl3-bound-run-producer`, taban CT'nin
"DL-3 başlar" dediği gündeki `origin/main` (bugün `fa6b5d517`); doğrulama `git merge-base --is-ancestor 8114a4392 HEAD` (r4 onay satırının PR #465
birleştirmesi) çıkış 0.

1. **K-1 — Bağlayıcı paket sürümü: dal HEAD'indeki paket sha'sı = `approvals.tsv`'de bu yolun son satırının 2. sütunu, 3. sütun `approve`.**
   Ölçüm: `git show HEAD:execution/domains/supply-chain-execution/module-packs/MOD-0188-demand-planning.md | tr -d '\r' | sha256sum` ve
   `approvals.tsv`'de bu yolun son satırı. Raporun ilk satırına iki değeri ve satır numarasını yaz. **Eşleşmiyorsa dur.**
   - Bugün `origin/main`: paket r4 `5619413d…` = satır 123 → **tutar** (r4 için).
   - Bugün bu worktree: paket r5e `c72ac6e0…`, onay satırı yok → **tutmaz**.
   - r5e künyesinin `status_note`'u: "r5e main'e girince r4 onayı dosyanın sha256'sına uymaz ve bütün dilimler yeniden onay ister" ve BB-7
     (r5 / r5e, DL-3 ile aynı onay turu). Yani r5e onay satırı olmadan `main`'e girerse K-1 DL-3 dahil **bütün dilimler** için kırmızıya
     döner. Hangi sürümle başlanacağı **§4 Karar 1 — KARARLANDI: r4 (QQ-1)**.
   - DL-3 metni iki sürümde aynıdır (CT ölçümü: `diff` r4 → r5e; r4'ten kalkan satırlar yalnız künye `revision` / `status_note`, §3'te bir
     madde ve §14'te üç DL-4 izin satırı; AC-D30…AC-D38, §15 r2/r3/r4 maddeleri, §17 r2 paragrafı ve §18 r3/r4 kapıları bayt-eşit taşınmış,
     yalnız satır numaraları kaymış). Bu ölçüm onayın yerine geçmez.
2. **K-2 — §4 Karar 1 (paket sürümü) ve Karar 2 (dal) kapandı** (Beste). Açıksa **dur**.
3. **K-3 — Kod kuyruğu sırası (LL-4, Beste 2026-12-03):** önce bekleyen hat birleştirmesi ve MOD-0182 DL-4 FIX-01; sonra MOD-0186 DL-6 →
   MOD-0191 DL-2 → **MOD-0188 DL-3** → MOD-0189 DL-2 → … Sıra CT brifinde "DL-3 başlar" diye yazılmadan kod yok. (LL-4 kaydı henüz yalnız
   bu worktree'de; `main`'e girmesi CT kayıt işidir.)
4. **K-4 — Kod tabanı değişmedi:** `git diff --stat 9ecce653c <dal tabanı> -- services/Diten.PlanningService gateway/Diten.ApiGateway/ocelot.json`
   boş olmalı. Değilse §1 ölçümü ve bu WP'deki satır numaraları yeniden ölçülür, fark rapora; kapsam etkileniyorsa **dur**, CT'ye yaz.
5. **K-5 — Q-6 sayım ortamı (yalnız §2 iş 7'nin kapısı):** §4 Karar 3 kapanmadan sayım koşulmaz ve `warehouseId` biçimine dokunulmaz
   (paket §15 r3: "sonucu yazılmadan üretici taslağına dokunulmaz"). Öteki işleri bekletmez.
6. **K-6 — Ortam:**
   - Ana checkout'ta (`C:\Users\Ali\erp-vnext`) derleme / test **yok**; derleme, test ve sabotaj **ayrık (detached) worktree**'de, LF checkout ile
     (`git -c core.autocrlf=false worktree add --detach …`).
   - Gerçek Mongo testleri yalnız `MOD0188_TEST_MONGO_URI` ile: tek üyeli replica set `rs-mod0188`, yalnız loopback, port **31994–39994**
     (testlerin kendi koruması: `AcceptedDemandHistoryMongoIntegrationTests.cs:31`, `HistoryImportMongoIntegrationTests.cs:59`). **27017–27021
     kullanılmaz**; paylaşılan geliştirme Mongo'suna hiçbir test bağlanmaz. Değişken yoksa Mongo testleri atlanır
     (`HistoryImportMongoIntegrationTests.cs:16`) — atlanan Mongo testiyle kabul yok; koşan / atlanan sayısı rapora.
   - Aynı anda tek test koşusu. Platform ve Auth test takımları bu dilimde **koşulmaz** (DL-3 onlara dokunmaz).
7. **K-7 — Dilim başı taban koşusu** (§6.3) koşulmadan kod yazılmaz; taban kırmızıları adıyla rapora, aynı gün `main`'de ölçülerek ayrılır.
8. **K-8 — Paketi oku (r4 satır numaraları; r5e'de aynı metin, satırlar §0 K-1'deki kaymayla):** `Teslim dilimleri` 44, 46-50; §4 Invalidation
   satırı 89; §14 `demand.plans.consume` satırı 212, r2/r3 paragrafı 217, r4 üçüncü tüketici paragrafı 219; §15 r2/r3/r4 maddeleri 259-265;
   §16 AC-D30…AC-D38 ve ortak kanıt bölüşümü 303-315; §17 r2/r3/r4 paragrafı 341; §18 r3/r4 kapıları 366-375; §19 satır 385; §20 tablolar
   405-434. Sözleşme `WP-MOD0189-BOUND-RUN-CONTRACT.md` §2, §7, §9 tamamı.

## 1. Ölçüm — DL-3 kodda ne kadar var

**Kapsam:** `origin/main` `9ecce653c` ve ana checkout HEAD `dcb3685a1` (`feature/sce/mod-0173-inventory-ledger-valuation`), salt-okunur
`git show` / `git grep`. `git diff --stat origin/main dcb3685a1 -- services/Diten.PlanningService` **boş** (iki uçta PlanningService bayt-eşit);
`ocelot.json` iki uçta farklı (57+ / 440−) ama demand rotaları ana checkout'ta da satır 4-15'te aynı. Bu worktree HEAD'i (`aa25421a1`) ile
`origin/main` arasında PlanningService farkı yok. Uzak dallar (`origin/feature/sce/mod-0188-*`, `mod-0189-*` ve adında `dl3` geçen 22 dal)
bağ okuyucu izine (`boundrun`, `IBound`, `RunBinding`, `BindingReader`) tarandı: **eşleşme yok**. Bağ alanları
(`demandExpectedRowCount`, bağ kaydı) PlanningService'te yok; `DemandRevisionId` yalnız MRP fikstür hesabında geçer
(`Application/Features/Mrp/MrpFixtureNetting.cs:14`, `:26`).

Önek `P = services/Diten.PlanningService/src/Diten.PlanningService.` · `T = services/Diten.PlanningService/tests/Diten.PlanningService.Cycles.Tests/`

| AC | Bugün kodda (origin/main = dcb3685a1) | Durum |
|---|---|---|
| AC-D30 (K-7) | Bağsız `Superseded` içerik kapalı: `P Persistence/Features/DemandPlanning/PublishedSnapshotPageReader.cs:109` (`State != Published` → `StateDenied`) → 409 (`P Application/…/RevisionReads/Handlers/QueryHandlers/RevisionReadFailure.cs:10`); test `T PublishedSnapshotPageMongoIntegrationTests.cs:228`, `T RevisionReadApiMongoIntegrationTests.cs:161`. `runId` parametresi, bağ okuyucu seam'i ve bağlı tarihsel okuma **yok**. Taslak: `services/Diten.PlanningService/contracts/drafts/demand-v2.openapi.yaml:392-393` "Superseded content remains closed" | **kısmen** — negatif kol var, seam kolu yok |
| AC-D31 (K-10) | Satır sayfası en çok 500 (`PublishedSnapshotPageReader.cs:18`, `:48`), denetim sayfası en çok 200 (`InvalidatedHistoryReader.cs:15`, `:167`); varsayılanlar 200 / 100 (`P Api/Features/DemandPlanning/RevisionReadController.cs:61`, `:88`); imzalı (HMAC) cursor, ömür 30 dk (`PublishedSnapshotPageReader.cs:19`, `:152`, `:162`; `InvalidatedHistoryReader.cs:192`, `:202`); aralık dışı → `InvalidCursor` → 409 (`RevisionReadFailure.cs:11`). Testler: 31. dakika `T PublishedSnapshotPageMongoIntegrationTests.cs:221`, denetim 201 `T RevisionReadApiMongoIntegrationTests.cs:216`. Cursor'da `runId` / seri / `demandIntegrity` bağı ve `demandExpectedRowCount` denetimi **yok** | **kısmen** |
| AC-D32 (K-9, A-7) | Olay şeması eski adlar + zorunlu `businessImpact`: `contracts/drafts/demand-v2.events.schema.json:154`, `:163-166`, `:173-177`; outbox çevirisi eski adlara: `P Persistence/Features/DemandPlanning/DemandRevisionOutboxPayload.cs:100-103`, `businessImpact` olaya yazılır `:54`, `:74`; test eski adları ve `businessImpact`'i **ister**: `T DemandOutboxSchemaTests.cs:64-65`, `:71`, `:79-81`. API sözlüğü zaten yeni adlarda (`demand-v2.openapi.yaml:1044`, `:1173`; `P Application/Features/DemandPlanning/InternalInvalidationContracts.cs:6-9`). Repo genelinde bu adların PlanningService dışı tüketicisi yok (`git grep`, `execution/` ve `docs/records/` hariç) | **yok** |
| AC-D33 (Q-7) | Kayıtta iş etkisi zorunlu: `P Persistence/Features/DemandPlanning/InvalidationMongoStore.cs:58-64` (`MaterialImpactMissing`), kayda yazım `:183`, olaya geçiş `:201`; test `T DemandOutboxSchemaTests.cs:88` (`Invalidate_WithoutVerifiedBusinessImpact_LeavesNoDecisionOrEvent`) | **kısmen** — "AC-D32 sonrası kayıtta var, olayda yok" testi ve sabotajı yok |
| AC-D34 (K-3) | Üretici depo kimliğini metin taşır (`P Application/Features/DemandPlanning/InternalSnapshotReadContracts.cs:18` `string WarehouseId`; taslak `demand-v2.openapi.yaml:102` `minLength: 1`). Üreticinin özette yeniden biçimlendirmediğini ölçen test bulunmadı (kısmi tarama: yalnız `warehouseId`/`WarehouseId` `git grep`) | **yok** (test) |
| AC-D35 (Q-6) | Ölçüm kaydı **yok** (`docs/records/**` taraması: yalnız karar ve inceleme kayıtları geçiyor) | **yok** |
| AC-D36 (Q-5) | Kullanıcı kolu: dört okuma ucu `[HasPermission("demand.plans.consume")]` (`RevisionReadController.cs:13`, `:26`, `:39`, `:52`). Servis içi sistem aktörü okuması **yok** | **kısmen** |
| AC-D37 (A-8) | (a) seam **yok**. (b) Gerçek Mongo altyapısı var (yukarıdaki K-6 korumaları; `T PublishedRevisionMongoIntegrationTests.cs`, `T DemandRevisionOutboxDeliveryMongoTests.cs`). Yarış / rollback / yeniden başlatma / özet bozulması / olay kaybı vakalarından hangilerinin bugün yeşil olduğu **ölçülmedi** (test gövdeleri okunmadı — kısmi inceleme) | **kısmen / ölçülmedi** |
| AC-D38 (D-4) | Uçlar ve izin var (`RevisionReadController.cs:12-49`), `Superseded` içerik kapalı (AC-D30 satırı). **Ancak** üretimde bütün okuma yetki kaynakları "Unconfigured": `P Api/Features/DemandPlanning/DemandPlanningServiceCollectionExtensions.cs:118` (`UnconfiguredSnapshotReadAuthority` — `SourceAvailable=false`, `P Infrastructure/Features/DemandPlanning/UnconfiguredSnapshotReadAuthority.cs:6-12`), `:120`, `:122`. **CT çıkarımı:** gerçek Gateway üzerinden izinli kullanıcının `Published` okuması bugün 503 döner (`RevisionReadFailure.cs:12`, `:20`); HTTP testleri yetki kaynağını test ikiziyle verir (`T RevisionReadHttpMongoIntegrationTests.cs:45-51`) | **kısmen** — §4 Karar 4 |

**Özet:** DL-3'ün **yeni** parçaları: bağ okuyucu seam'i + test ikizi + bağlı tarihsel okuma yolu (servis içi, HTTP'siz), cursor'un `runId`'ye
bağlanması ve `demandExpectedRowCount` denetimi, servis içi sistem aktörü okuması, olay şeması / outbox sözlük uyumu (A-7), Q-6 sayım
kaydı. Bugün **var olan** ve DL-3'te yalnız AC'ye bağlanıp sabotajla kanıtlanacak parçalar: bağsız `Superseded` kapalılığı, sayfa sınırları,
30 dk cursor, kayıttaki zorunlu iş etkisi, kullanıcı izni.

## 2. Kapsam

### 2.1 İşler (paket r4 §15 r2/r3/r4, §16 AC-D30…AC-D38, §17 r2/r3/r4)

Dosya yerleri §1 ölçümündendir; yeni dosya adları **geliştiricinin** seçimidir ve rapora yazılır (aşağıdaki adlar yer tarifidir, ad değil).

1. **Bağ okuyucu seam'i (K-7; AC-D30, AC-D37 (a)):** `P Application/Features/DemandPlanning/` altında servis içi arayüz: `runId` + Tenant +
   LegalEntity + istenen seri için MOD-0189 bağını döner — alanlar sözleşme §2 adlarıyla (`demandRevisionId`, `planningCycleId`,
   `demandStateVersion`, `demandContentVersion`, `demandIntegrity`, `demandExpectedRowCount`, `skuId`, `warehouseId`). Cevap türleri en az:
   bağ var, bağ yok, uyuşmazlık, kapsam iptal. **HTTP ucu ve Gateway rotası yok** (`/api/v2/demand/{everything}` altına eklenen her uç
   dışarı açılır — paket §15 r2 K-7). Üretim kaydı: `DemandPlanningServiceCollectionExtensions.cs:118-123` desenindeki gibi "Unconfigured"
   (her zaman "bağ yok", fail-closed) uygulama — CT önerisi, §4 Karar 5. Mongo'dan okuyan gerçek uygulama **MOD-0189 DL-2'nindir**.
2. **Bağlı tarihsel okuma (sözleşme §7 madde 2-6; AC-D30, AC-D31, AC-D37 (a)):** servis içi okuyucu; her sayfa öncesi seam'e yeniden sorar;
   bağ yok / uyuşmaz / iptal / seri dışı → içerik yok; yalnız bağdaki seri; satır toplamı ≠ `demandExpectedRowCount` → kısmi sayfa yok.
   Cursor ayrıca `runId`, `demandRevisionId`, seri ve `demandIntegrity`'ye bağlanır; başka run'ın cursor'u reddedilir. Sınırlar mevcut
   değerlerle aynı (500 / 200, 30 dk; `PublishedSnapshotPageReader.cs:18-19`). Mevcut `Published` okuma yolu (`:44-57`, `:109`) **davranış
   değiştirmez**; `RevisionReadController` değişmez (HTTP'den `Superseded` içerik yok).
3. **Okuyan aktör (Q-5; AC-D36):** kullanıcı isteği içinde izin kullanıcıdan (bugünkü `[HasPermission]`); istek dışı okumada servis içi sistem
   aktörü yalnız bağdaki seriyi okur; ayrı servis token'ı kabul eden uç **yok**. Denetimde kimlik UUID (sözleşme §7 madde 7).
4. **Olay sözlüğü (K-9, A-7; AC-D32):** `demand-v2.events.schema.json:163-166` → `IdentityOrScope`, `CalendarTimeUnitOrQuantity`,
   `SourceMethodOrPolicy`, `ContentIntegrity`; `businessImpact` `required`'dan (`:154`) ve `properties`'ten (`:173-177`) çıkar;
   `DemandRevisionOutboxPayload.cs:100-103` aynı adları yazar, `:54` / `:74` `businessImpact`'i olaya koymaz; `InvalidationMongoStore.cs:201`
   çağrısı buna göre. `T DemandOutboxSchemaTests.cs:64-65`, `:71`, `:79-81` yeni sözlüğe döner (eski ad ve `businessImpact` artık **reddedilir**).
   Demand v2 DRAFT kalır (`2.0.0-draft.1`), dondurulmaz (paket §15 r2 son madde).
5. **Kayıttaki iş etkisi (Q-7; AC-D33):** `InvalidationMongoStore.cs:58-64` ve `:183` **değişmez**; yeni test: iş 4 sonrası kayıtta iş etkisi
   durur, olayda yoktur; boşsa geçersiz kılma reddedilir, kayıt ve olay yazılmaz.
6. **Depo kimliği (K-3; AC-D34):** "ortak test": UUID'ye çözülemeyen metin `warehouseId` satırı kapalı hata verir (bağlı okumada sınır);
   özet doğrulamasında üretici depo kimliğini yeniden biçimlendirmez (`demand-v2.openapi.yaml:27`, `:54-56` sıralama / özet metin sırasına
   bağlı).
7. **Q-6 sayımı ve kolu (AC-D35; kapı K-5):** paket §15 r3 (1)-(4) ve r4 (a)-(d) aynen: salt-okunur, koleksiyon başına adet; ortam adıyla
   (ad, Mongo adresi + port, veritabanı, paylaşılan mı, verinin kaynağı). Aday koleksiyonlar (`warehouseId` taşıyan MOD-0188 kayıtları;
   CT çıkarımı, sayımda doğrulanır): `mod0188_accepted_history_rows`, `mod0188_published_revision_parts`,
   `mod0188_published_revision_manifests` (seri kapsamı), gerekirse `mod0188_manual_draft_series` (`P Persistence/Features/DemandPlanning/`
   `DemandPlanningMongoContext.cs:47`, `:92`, `:89`, `:68`). Sıfır → `demand-v2.openapi.yaml:102` `format: uuid` + yazımda doğrulama;
   sıfır değil → taslak ve yazım yolu değişmez. İki kolda da mevcut revizyonların `digest`'i önce = sonra. Kayıt yeri §4 Karar 6.
8. **MOD-0190 okuma kanıtı (D-4; AC-D38):** izinli kullanıcı `X-Legal-Entity-Id` ile `Published` güncel / durum / manifest okur; izinsiz
   (yalnız izleyen dahil) 403; kapsam dışı boş 404; `Superseded` manifest ve satır sayfası içerik vermez (`runId` ya da başka parametreyle de);
   durum okuması `Superseded` / `Invalidated` gösterir, satır taşımaz. Kod değişikliği beklenmez (§1); kanıt yolu §4 Karar 4.
9. **Kanıt dosyası:** CT önerisi `services/Diten.PlanningService/tests/MOD0188-dl3-bound-run-producer-evidence.md` (mevcut
   `tests/MOD0188-*-evidence.md` deseni). AC → test adı → sonuç; sabotaj tablosu; Q-6 kaydına bağlantı.

### 2.2 İzinli dosyalar (CT çıkarımı; paket §5 Repo Scope içinde)

`services/Diten.PlanningService/src/**` içinde yalnız `Features/DemandPlanning` klasörleri (Application, Infrastructure, Persistence, Api'de
yalnız DI kaydı `DemandPlanningServiceCollectionExtensions.cs`); `services/Diten.PlanningService/contracts/drafts/demand-v2.events.schema.json`;
`demand-v2.openapi.yaml` **yalnız** Q-6 sıfır kolunda satır 102; `services/Diten.PlanningService/tests/Diten.PlanningService.Cycles.Tests/**`;
iş 9'daki kanıt dosyası; Q-6 ölçüm kaydı (§4 Karar 6). Bunların dışında dosya → **dur**, CT'ye yaz.

**Değişmez (bağlayıcı):** `RevisionReadController.cs` (yeni uç yok); `InvalidationMongoStore.cs:58-64`, `:183`; FROZEN
`docs/analysis/contracts/demand.openapi.yaml` (v1); `gateway/**` ve `ocelot.json`; `Features/Mrp/**` (MOD-0189 kodu); `.antigravity/**`;
`AGENTS.md`; `frontend/**`; `services/Diten.SupplyChainService/**`; Building.Blocks; Platform / Auth / MDM servisleri.

**XMC-001 (dokunmadan önce sor):** MOD-0189 (`Features/Mrp/**`, MRP testleri), MOD-0190 (`Diten.SupplyChainService`), Auth izin şablonları
(`demand.plans.consume` ataması MOD-0190 H-1 devridir — paket §14 r4 (g)). Birinde kırmızı ya da düzeltme gerekirse **dur**, kanıtla CT'ye yaz.

### 2.3 Kapsam dışı

MOD-0189 DL-2 (kalıcı bağ kaydı, seam'in Mongo uygulaması, AC-BR18: gerçek Mongo `runId`–`demandRevisionId` karışması ve kapsam iptali);
`Superseded` içerik okuma yolunun **açılması** (A-8: iki yarı da yeşil olmadan açılmaz); DL-4 / DL-5 (karantina çözümü, düzeltme yüklemesi;
r5–r5e eklemeleri); Demand v2 üretici dondurması / yayımı (merkez); gerçek yetki kaynağı bağlantıları ("Unconfigured" sınıfların yerine
canlı okuyucu — §4 Karar 4 aksini demedikçe); rol / izin şablonu ataması; dev'e dağıtım; Gateway rotası.

## 3. Ortak kanıt bölüşümü (paket r4 satır 50 ve 315; MOD-0189 paketinde aynı cümle)

DL-3 üretici tarafını **bağ okuyucu seam'i ile** kanıtlar (bağı test ikizi verir, kalıcı bağ gerekmez). Seam kanıtları: **AC-D30, AC-D31,
AC-D34, AC-D36, AC-D37**. Bunlar yeşil olmadan MOD-0189 DL-2 başlamaz (MOD-0189 r4 §18 satır 306; AA-2). MOD-0189'un yarısı AC-BR18'dir.

## 4. Kararlar (1–4 KARARLANDI — Beste 2026-12-03, `ct-owner-decisions-2026-12-03-12.md` QQ-1…QQ-4; 5–8 KARARLANDI — Beste 2026-12-07, `ct-owner-decisions-2026-12-07-01.md` CCC-26…CCC-29)

1. **Bağlayıcı paket sürümü — KARARLANDI (QQ-1): kod r4 ile başlar; r5e onay satırı DL-3 kabul / PR turunda.** r4 (`5619413d…`, satır 123, `main`'de) onaylı; r5e (`c72ac6e0…`) onaysız ve yalnız bu worktree'de; BB-7
   "r5, DL-3 ile aynı onay turunda". Seçenekler:
   - (a) **DL-3 r4 ile:** dalda paket r4 kalır (K-1 bugün tutar). r5e, DL-3 dalı `main`'e girene kadar `main`'e alınmaz; r5e onay satırı ayrı
     turda bütün dilimleri yeniden onaylar. Risk: BB-7'deki "aynı tur" ile zamanlama ayrışır.
   - (b) **Önce r5e onayı:** r5e (inceleme UYGUN) için Ali (`GMG-ERP`) onay satırı + kayıt PR'ı `main`'e; DL-3 `c72ac6e0…` sha'sıyla başlar
     (K-1 yeni satıra göre). Risk: DL-3 onay bekler; r5e DL-4 / DL-5 metni de onaylanmış olur (kod izni ayrı).
   - (c) **BB-7 harfiyen:** DL-3 kodu r4 ile başlar; r5e onay satırı DL-3'ün kabul / PR turunda verilir; r5e `main`'e DL-3 PR'ından önce
     girerse K-1 kırmızıdır ve DL-3 durur.
   CT önerisi yok; karar sahibin.
2. **Dal — KARARLANDI (QQ-2): origin/main'den kısa dal (AA-12 / P-5 deseni).** Kaynaklarda MOD-0188 / MVP-4 için geçerli dal kuralı bulunamadı:
   - AA-12 (`ct-owner-decisions-2026-12-02-04.md`) yalnız **MVP-6** için "origin/main'den kısa dal (P-5 deseni)"; P-5
     (`docs/records/decisions/2026-11/ct-owner-decisions-2026-11-30-03.md:28`) yalnız **MVP-2** için.
   - Paket künyesi `branch: feature/sce/mod-0188-demand-planning` (uzakta `9bd834404`, 2026-10-15, `origin/main`'in atası — eski).
   - WP-MOD0191-DL2 §6 (MVP-4 emsali): taban `origin/main`, dal paket künyesindeki ad.
   - WP-0186-DL6 K-2 (2026-11-27 metni): tek çalışma dalı `feature/sce/mod-0173-inventory-ledger-valuation` — AA-12 bunu yalnız MVP-6 için
     değiştirdi; LL-4'teki "hat birleştirmesi" bu hatla ilgili olabilir (CT çıkarımı, doğrulanmadı).
   Seçenekler: (a) künyedeki dal adı, `origin/main`'den yeniden; (b) `origin/main`'den kısa dal (AA-12 / P-5 deseninin MVP-4'e uzatılması —
   yeni karar ister); (c) tek çalışma hattı. Push / PR izni bu seçimden bağımsız olarak ayrıca istenir.
3. **Q-6 sayım ortamı — KARARLANDI (QQ-3): geliştiricinin kendi test veritabanı; paylaşılan veriyle sayım canlı turda.** Paket §15 r4 (c) paylaşılan geliştirme Mongo'sunda yalnız salt-okunur sayıma izin verir, (b) yalnız fixture
   üzerindeki sayımı ölçüm saymaz. Bu brifin ortam kuralı "Mongo 27017 kullanılmaz". PlanningService `appsettings.json:9-11`'de bağlantı
   dizesi boş, veritabanı adı `DitenERP`; paylaşılan geliştirme Mongo'sunun adresi / portu repoda yok (ölçüldü). Seçenekler: (a) sayımı
   Beste / Ali'nin adını verdiği ortamda, adı verilen kişinin koşması (geliştirici paylaşılan Mongo'ya bağlanmaz); (b) geliştiriciye salt-okunur
   tek sorgu izni (ortam adıyla); (c) Q-6'yı DL-3 kabulünden ayırmak — paket AC-D35'i DL-3'e koyduğu için paket revizyonu ister.
4. **AC-D38'in kanıt yolu — KARARLANDI (QQ-4): süreç içi HTTP host; Gateway kolu canlı turda; gerçek yetki kaynağı ayrı revizyon.** Üretimde okuma yetki kaynakları "Unconfigured" (§1); gerçek Gateway'de izinli okuma bugün 503'tür (CT
   çıkarımı). Seçenekler: (a) AC-D38 süreç içi HTTP host + test yetki kaynağıyla (`RevisionReadHttpMongoIntegrationTests` deseni) kanıtlanır;
   Gateway kolu "canlı turda" (WP-0186-DL6 RC-8 deseni), kabul o zamana dek KOŞULLU; (b) DL-3'e gerçek yetki kaynağı eklenir — paket
   kapsamında yazılı değil, paket revizyonu ister. İnceleme r4 F-1 (başlıksız / doğrulanamayan şirketin kodu yok) aynı kararda ele alınır:
   CT önerisi bugünkü davranışın ölçülüp rapora yazılması, yeni kod eklenmemesi.
5. **Seam'in üretim kaydı — KARARLANDI (CCC-26): geçici "bağ yok" uygulaması.** "Unconfigured" (her zaman "bağ yok") uygulama DL-3'te kaydedilir; MOD-0189 DL-2 gerçek
   uygulamayla değiştirir. Gerekçe: `Superseded` içerik yolu A-8 tamamlanmadan üretimde kapalı kalır.
6. **Q-6 ölçüm kaydının yeri — KARARLANDI (CCC-27): aşağıdaki CT önerisi.** (`docs-organization` beş sorusu; `docs/` köküne konmaz). CT önerisi:
   `docs/records/audits/2026-12/mod0188-q6-warehouseid-uuid-count-<tarih>.md`.
7. **Gateway negatif testi (DL-3 kanıt hücresi "Gateway / HTTP negatif testi") — KARARLANDI (CCC-28): (a) ve (b) ikisi birden.** (a) Süreç içi HTTP host + `ocelot.json:11-17`
   rota ölçümü (yeni uç eklenmediğinin `git diff` kanıtı); (b) gerçek Gateway 5000 üzerinden canlı turda. Geliştirici filo başlatmaz.
8. **Onay satırı notu (gözlem) — KARARLANDI (CCC-29): onay satırına dokunulmaz, not DL-3 kabul kaydına yazılır; r5e satırı doğru notu taşır.** r4 `Teslim dilimleri` (r4 satır 48) onay satırının `note` alanına "DL-1 / DL-2 sınır cümleleri (tablo altı)
   bağlayıcıdır; başlık listesi kapsamı genişletmez" yazılmasını ister; `approvals.tsv:123`'ün `note` alanı "onay bekliyor — Ali (GMG-ERP);
   sahip kararları …" der, bu cümleyi taşımaz (onay PR #465'in `GMG-ERP` tarafından birleştirilmesiyle verildi). DL-3 kapsamını değiştirmez;
   düzeltme gerekip gerekmediği Beste / Ali kararı.

## 5. Kurallar

- **Kiracı:** her okuma `TenantId` + LegalEntity ile; başka kiracı / şirket boş 404 (mevcut `NotFound` eşlemesi). Sabit / varsayılan kiracı yok.
  Silme yok.
- **Yetki:** yeni uç yok. Mevcut `[HasPermission]`ler değişmez. Servis token'ı kabul eden uç açılmaz.
- **Dil:** yeni kullanıcı metni beklenmez; çıkarsa 7 dil.
- **Sözleşme:** Demand v1 FROZEN dokunulmaz; v2 DRAFT kalır, dondurma merkezindir.
- **Denetim (AUD-001):** DL-3 yeni yazma komutu eklemez (CT çıkarımı); eklerse `tests/architecture/audit-ledger/Diten.PlanningService.md`
  satırı ve gerekçe rapora.
- **Saat:** yeni kodda `TimeProvider` (mevcut okuyucular gibi: `PublishedSnapshotPageReader.cs:15`).
- **Git:** `main`'e commit / push yok; stage yalnız açık dosya yoluyla; `--no-verify` yok; yıkıcı git komutu yok. Yerel commit serbest; ileti
  `feat(sce): MOD-0188 DL-3 — …`. **Push ve PR yalnız kullanıcının açık onayıyla**; push öncesi `origin/main` birleştirilir ve K-1 / K-4 yeniden
  ölçülür.

## 6. Test, sabotaj ve ölçüm

### 6.1 AC → test eşlemesi

| AC | Ölçülecek | Yer |
|---|---|---|
| AC-D30 | seam "bağ yok", "başka run'ın bağı", "seri dışı" → içerik yok; HTTP'den `runId` ya da başka parametreyle `Superseded` içerik yok; yeni uç yok | yeni seam testleri + mevcut `PublishedSnapshotPageMongoIntegrationTests.cs:228` |
| AC-D31 | satır 501 ve denetim 201 reddi; varsayılan 200 / 100; 31. dakika, bozuk imza ve başka run'ın cursor'u reddi; toplam ≠ `demandExpectedRowCount` → kısmi sayfa yok | yeni bağlı okuma testleri + mevcut `:221`, `RevisionReadApiMongoIntegrationTests.cs:216` |
| AC-D32 | şema `reasonCategory` kümesi = API `impactCode` kümesi; olayda `businessImpact` yok; outbox aynı adları yazar | `DemandOutboxSchemaTests.cs` (güncellenir) |
| AC-D33 | boş iş etkisi → ret, kayıt / olay yok; AC-D32 sonrası kayıtta var, olayda yok | `DemandOutboxSchemaTests.cs:88` + yeni vaka |
| AC-D34 | UUID olmayan metin `warehouseId` → kapalı hata; özet baytları depo kimliği yeniden biçimlendirilmeden | yeni test |
| AC-D35 | ölçüm kaydı (ortam adıyla); sıfır kolunda `format: uuid` + yazım reddi; iki kolda `digest` önce = sonra | kayıt + yeni test |
| AC-D36 | izinsiz kullanıcı 403; kapsam dışı 404; sistem aktörü yalnız bağdaki seri; servis token'ı kabul eden uç yok | yeni test + uç taraması |
| AC-D37 | (a) seam uyuşmazlık / iptal / yokluk → içerik yok, seam her sayfa öncesi sorulur; (b) gerçek geçici Mongo: yayın yarışı ve rollback, yeniden başlatma, özet bozulması, olay kaybı | yeni seam testleri; (b) önce mevcut testlerde ölçülür, eksik vaka eklenir |
| AC-D38 | §2.1 iş 8 vakaları | §4 Karar 4'e göre |

### 6.2 Sabotaj (her biri: geçici değişiklik → kırmızı test adı + çıktı → bayt-eşit geri al (sha256) → yeşil; commit'e girmez; ayrık worktree)

| S | Geçici değişiklik | Kırmızıya dönmesi gereken |
|---|---|---|
| S-1 | seam her istekte "bağ var" döner (paket §17 r4) | AC-D30, AC-D37 (a) |
| S-2 | `PublishedSnapshotPageReader.cs:109` durum kapısı kaldırılır | AC-D30, AC-D38 |
| S-3 | satır sınırı 501'e / denetim sınırı 201'e çıkarılır | AC-D31 |
| S-4 | cursor'dan `runId` bağı ya da süre denetimi çıkarılır | AC-D31 |
| S-5 | `demandExpectedRowCount` denetimi kaldırılır | AC-D31 |
| S-6 | outbox çevirisi eski ada döndürülür (paket §17 r2 (4)) | AC-D32 |
| S-7 | `InvalidationMongoStore.cs:59` iş etkisi koşulu kaldırılır | AC-D33 |
| S-8 | özet hesabında depo kimliği yeniden biçimlendirilir | AC-D34, AC-D35 (`digest` eşitliği) |
| S-9 | (yalnız sıfır kolunda) yazımdaki UUID doğrulaması kaldırılır | AC-D35 |
| S-10 | sistem aktörünün seri sınırı kaldırılır | AC-D36 |
| S-11 | okuma ucundan `[HasPermission]` kaldırılır ya da izin denetimi atlanır | AC-D36, AC-D38 |
| S-12 | seam her sayfa öncesi değil yalnız ilk sayfada sorulur | AC-D37 (a) |

### 6.3 Ölçüm komutları (filtresiz; en fazla 2 tam koşu: dilim başı + dilim sonu)

- `dotnet test services/Diten.PlanningService/tests/Diten.PlanningService.Cycles.Tests` (`~filter` yok; `MOD0188_TEST_MONGO_URI` K-6'daki gibi).
  PlanningService'in tek test projesi budur (`origin/main` `tests/` listesi).
- Kapsam kanıtı: `git diff --name-only <başı>..<sonu>` — §2.2 dışında dosya yok; `git diff --stat <başı>..<sonu> -- gateway/ docs/analysis/contracts/demand.openapi.yaml`
  boş; `RevisionReadController.cs` değişmedi.
- Sözleşme: `tr -d '\r' < services/Diten.PlanningService/contracts/drafts/demand-v2.events.schema.json | sha256sum` önce / sonra.

## 7. Teslim raporu

1. Paket sha'sı ve onay satırı (satır no) — K-1; §4 Karar 1'in hangi seçenekle uygulandığı; dal ve taban (K-4 çıktısı); dilim başı HEAD.
2. Ortam: `MOD0188_TEST_MONGO_URI` (port, replica set adı), ayrık worktree yolu, LF checkout kanıtı.
3. Commit listesi (SHA + ileti).
4. Takım sayıları önce / sonra (koşan, atlanan, kırmızılar adıyla; taban kırmızıları `main` ölçümüyle).
5. AC tablosu AC-D30…AC-D38 — test adı + sonuç; AC-D38 ve Gateway kolu §4 Karar 4 / 7'ye göre ayrı satır.
6. Sabotaj tablosu (değişiklik, kırmızı test + çıktı özeti, geri alma sha256, yeşil).
7. Q-6: ölçüm kaydının yolu, ortam(lar), koleksiyon başına adet, uygulanan kol.
8. Seam arayüzünün ve yeni okuyucunun dosya / tür adları (MOD-0189 DL-2 brifine girer).
9. Açık noktalar ve CT'ye sorular (XMC-001 bulguları; r4 inceleme F-1 / F-2 durumu).
