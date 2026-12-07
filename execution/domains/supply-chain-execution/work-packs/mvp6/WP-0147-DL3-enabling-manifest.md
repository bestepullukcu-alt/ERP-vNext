# WP-0147-DL3 — MOD-0147 Supplier Performance & Risk DL-3: etkinleştirme (manifest sağlayıcısı, üç izin anahtarı, rol satır adı)

Tarih: 2026-12-04 (güncelleme 2026-12-07) · Veren: CT (merkez, Beste adına) · Sahip: **Beste** (MM-1)
Durum: **TASLAK — kod yok. 2026-12-07 güncellemesi:** K-7 **kapandı** (CCC-70: kod kuyruğunda 6. sıra); K-6 iş notu **yazıldı**
(`WP-0147-ROUTE-01-supplier-performance-gateway.md`, aynı klasör; rotanın kendisi henüz yok); K-5 **AÇIK** (canlı üçlü kaydı ve MOD-0140 DL-4
yok — giriş kapısı, paket gereği kod bunu bekler); **K-9 kararlandı: (B) D-17f paket revizyonu** (CCC-76, 2026-12-07); DL-3, D-17f onayını ve K-5'i bekler.
Ölçüm tabanı: `origin/main` `971652cb7`, MVP-1 hattı `ee02dfe11`, CT zinciri `22934b08d`.

- Modül: **MOD-0147 — Supplier Performance & Risk**, servis `Diten.SupplyChainService` (5066, AGENTS.md §3), **kiracı modülü** (7 dil).
  Gateway 5000; `ocelot.json` bu WP'nin kapsamında **değildir** (EN-6: ayrı `integration-agent` iş paketi).
- Paket: `execution/domains/supply-chain-execution/module-packs/MOD-0147-supplier-performance-risk.md` **D-17e**, LF sha256
  `7d7ce0505e25d7290b49874f2c5c539f84599aaffc817d9be46647625408395a` (CT ölçümü 2026-12-04: `origin/main` @ `fa6b5d517`, 1229 satır;
  2026-12-07 yeniden: `origin/main` @ `971652cb7` aynı sha, aynı satır sayısı).
- Onay: `origin/main` `execution/approvals/approvals.tsv` **satır 155** — sha `7d7ce050…5408395a`, `approve`, risk **HIGH**, yazan
  `bestepullukcu-alt`, onaylayan `GMG-ERP` (Ali), 2026-12-04, not "D-17e: DL-3, DL-4; DL-1, DL-2 main'de; rol şablonu Auth kulesinin
  paketinde (YY-7)". Bu yol için son satırdır (önceki satırlar 2, 21, 25 eski baytlara bağlı). İnceleme: `reviews.tsv` satır 521 →
  `docs/records/reviews/MOD-0147/2026-12-04-7d7ce050.md` (**UYGUN**; üç DÜŞÜK bulgu F-1…F-3, bu WP'nin §5'inde kapanır).
- Kararlar: YY-2, YY-4, YY-7 (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-08.md`); ZZ-1, ZZ-4, ZZ-5
  (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-09.md`); WW-1…WW-12 (`…-04-06.md`); LL-4 (`…-12-03-07.md`); NN-7, NN-10
  (`…-12-03-09.md`); **CCC-70, CCC-71, CCC-72** (`…-12-07-01.md` — yalnız CT zincirinde `22934b08d`; `origin/main`'deki aynı dosya CCC-58'de biter).
  NN-7 B: "kod enabling kapıları kapanınca (DL-3 etkinleştirme → DL-4)".
- Dilim: **DL-3** (paket "Teslim dilimleri" satır 1213), kanıt seviyesi **E4** (Gateway üzerinden, EA-7). Kapsar: §22.2 EN-1…EN-8
  (satır 769-780), §22.6 EA-1…EA-8 (867-881), §22.8 DL-3 dosyaları (925-929), §22.10 DL-3 kapıları (956-978), §14 ve §15 D-17 notları
  (609-611, 618-619). Dilim notu 1222-1225.
- Yetki: paket > `domain-config.md` > `AGENTS.md` > `.antigravity/`. WP ile paket çelişirse **paket geçerlidir**; çelişkiyi CT'ye yaz,
  kendin çözme. Bu WP push, PR, `.antigravity/**`, `ocelot.json` ya da Auth değişikliği izni değildir.

## 0. Başlama kapıları (fail-closed — biri tutmazsa kod yok)

CT ölçümü 2026-12-04; taban `origin/main` @ `fa6b5d517`, çalışma dalı `feature/sce/mod-0173-inventory-ledger-valuation` @ `fc350594e`.
**2026-12-07 yeniden ölçüm:** `origin/main` @ `971652cb7`, MVP-1 hattı @ `ee02dfe11` (hat `main`'in 218 commit önünde, 70 gerisinde). Değişen
maddeler aşağıda "2026-12-07" diye işaretlidir.

**Kodun canlı kanıttan önce yazılıp yazılamayacağı (paket ne diyor):** **Yazılamaz.** Künye satır 32-33: "no enabling change (manifest provider,
permission definition, Gateway route) before the §0.0 enabling gates"; §0.0 satır 77-99 ("Still gates…" satır 89) bu kapıları sayar (Gateway üzerinden gerçek 200 /
404 `UNKNOWN_SUPPLIER` / 403 kaydı — "a frozen contract alone is not enough" — ve MOD-0140 DL-4 `main`'de); EN-8 (satır 780): "§0.0 etkinleştirme
kapıları DL-3'ün **giriş** kapısıdır"; NN-7 B: "kod enabling kapıları kapanınca". DL-1'deki "start on mock" istisnası (§0.0 satır 62-75) yalnız
DL-1 kodu içindir; DL-3'e uzanmaz. Gevşetme paket revizyonu ister (O-WP-147-1). Not: EA-7'deki canlı üçlü, MOD-0140'ın **uygunluk ucu**
(`/api/suppliers/{id}/eligibility`, Gateway'de bugün var — `ocelot.json:630-638` → 5065) üzerinden alınır; DL-3'ün rotasına bağlı değildir, döngü yok.

1. **K-1 — Paket sha'sı.** `git show HEAD:execution/domains/supply-chain-execution/module-packs/MOD-0147-supplier-performance-risk.md | tr -d '\r' | sha256sum`
   → `7d7ce050…5408395a`; raporun ilk satırına yaz. Farklıysa **dur**. Ölçüm: `origin/main`'de eşit (**karşılandı**).
2. **K-2 — Onay satırı.** `approvals.tsv`'de bu yol için **son** satır: 2. sütun `7d7ce050…`, 3. sütun `approve` (bugün satır 155;
   **karşılandı**). Ek ölçüm: `python3 scripts/pack_approval.py check execution/domains/supply-chain-execution/module-packs/MOD-0147-supplier-performance-risk.md --ref <dal başı>`
   → çıkış 0 (CT 2026-12-04'te `--ref origin/main` ile koştu; 10 dakikada bitmedi, durduruldu — **ölçülmedi**; satır elle okundu.
   Geliştirici dilim başında koşar, sonucu rapora yazar). Sonradan aynı yol için başka satır yazılmışsa **dur**.
   **2026-12-07:** `origin/main` `971652cb7`'de bu yolun satırları 2, 21, 25, 155; son satır 155 `approve` — **karşılandı**. CT zinciri HEAD'inde
   (`22934b08d`) satır 155 **yok** (zincir `main`'in gerisinde): onay ölçümü yalnız `main` (ya da dalın tabanı) üzerinden yapılır.
   `pack_approval.py check` bugün de koşulmadı — **ölçülmedi**.
3. **K-3 — Çalışma dalı ve ev deseni (EN-4, 22.10).** Tek çalışma dalı `feature/sce/mod-0173-inventory-ledger-valuation` (ana checkout
   `C:\Users\Ali\erp-vnext`; **yeni dal yok**). Ölçüm: `git merge-base --is-ancestor 5b855c675 HEAD` → 0 (**karşılandı**: dalda var,
   `origin/main`'de yok — `--is-ancestor 5b855c675 origin/main` → 1). Dal `origin/main` `fa6b5d517`'yi içerir (geride 0, ileride 217).
   Dalda `SupplierPerformanceController.cs` eylemleri `[HasPermission(SupplierPerformancePermissions.…)]` taşır (dal `:22`, `:27`, …);
   `origin/main`'de hâlâ `SupplierPerformancePermission(…)` (`:20-42`). DL-3 bunu yeniden yazmaz.
   **2026-12-07 — dal kuralı değişti (CCC-72):** "tek çalışma dalı" yalnız MVP-1 hattı içindir; her iş **kısa dal** alır, `origin/main`'den ya da
   bağlı olduğu dalın ucundan. Ölçüm: `5b855c675` hâlâ **yalnız hatta** (`--is-ancestor 5b855c675 origin/main` → 1; hat `ee02dfe11` → 0).
   **Önerilen dal:** `feature/sce/mod-0147-dl3-enabling` — (a) MVP-1 hattı `main`'e birleşmişse (CCC-18 hat PR'ı) **`origin/main`'den**;
   (b) birleşmemişse **hattın ucundan** (bugün `ee02dfe11`), çünkü DL-3 ev desenine bağlıdır (EN-4). Dalı CT açar; dal başında
   `git merge-base --is-ancestor 5b855c675 HEAD` → 0 olmalı. Ana checkout'un hat dalına doğrudan yazılmaz.
4. **K-4 — Başlangıç durumu (yeniden ölç; biri farklıysa dur ve CT'ye yaz).**
   - `S.Api/ModuleRegistration/` altında `SupplierPerformanceManifestProvider.cs` **yok**; hiçbir sağlayıcı `supplychain.supplier-performance.*` bildirmiyor.
   - `T/ModuleRegistration/EnforcedPermissionDeclarationGuardTests.cs:34` → `["supplier-performance"] = ("supplier-performance-risk", "provider ships with the enabling change")`.
   - `S.Application/Common/SupplyChainCentralAudit.cs:28` yorum "no manifest provider yet", `:29` `SupplierPerformanceModule = "supplier-performance-risk"`.
   - `S.Api/Program.cs:148-163` sağlayıcı kayıtları (yedi `AddSingleton<IModuleManifestProvider, …>`).
   - `S.Infrastructure/Features/SupplierPerformance/SupplierPerformancePermissions.cs:6-8` üç sabit.
   - `W/Resources/SharedResource.{7 dil}.resx`: `Perm.Entity.SUPPLIERPERFORMANCE` **yok**; her dilde 46 `Perm.Entity.*` girdisi.
5. **K-5 — §0.0 etkinleştirme kapıları (EN-8: DL-3'ün giriş kapısı; 22.10 satır 963-968).**
   - SUPPLIER sözleşmesi donmuş: `docs/analysis/contracts/supplier.openapi.yaml:30-31` `version: 1.4.0`, `x-status: FROZEN` — **karşılandı**.
   - MOD-0140 DL-3 uygunluk ucu `main`'de: `services/Diten.ProcurementService/src/Diten.ProcurementService.Api/Controllers/SuppliersController.cs:51`
     `[HttpGet("{supplierId}/eligibility")]` — **karşılandı**.
   - Gateway üzerinden canlı 200 / 404 `UNKNOWN_SUPPLIER` / 403 kaydı (Natig P2 üçlüsü; plan M7) — **AÇIK**.
   - MOD-0140 DL-4 `main`'de — **AÇIK**: `git grep -c LEGAL_ENTITY_LOOKUP_FORBIDDEN origin/main -- services/Diten.ProcurementService/src` → 0
     eşleşme (yalnız test fikstürü `supplier-v1.3.0.openapi.yaml`'da geçer). NN-6: DL-4 Ali'nin S-3 şablonunu bekler.
   - Değerlendiren rolde `mdm.legal-entities.read` — çalışma zamanı verisi, **ölçülmedi** (EA-7 hazırlığında CT ölçer).
   - **2026-12-07 yeniden ölçüm (`origin/main` `971652cb7`):** SUPPLIER `1.4.0` / `FROZEN` (`supplier.openapi.yaml:30-31`) — karşılandı; uygunluk
     ucu `SuppliersController.cs:51` — karşılandı; `git grep -c LEGAL_ENTITY_LOOKUP_FORBIDDEN origin/main -- services/Diten.ProcurementService/src`
     → **0** (DL-4 yok; `origin/*` dallarında MOD-0140 DL-4 dalı, `execution/**`'da DL-4 iş notu bulunmadı); canlı üçlü kaydı — `docs/records/**`
     (audits, acceptance-reports; "canli"/"live" adlı dosyalar ve `UNKNOWN_SUPPLIER` geçen kayıtlar) taramasında **bulunamadı**. NN-6: DL-4 Ali'nin
     S-3 şablonunu bekler — şablonun durumu **ölçülmedi** (karar kayıtlarında NN-6 dışında iz yok). **K-5 AÇIK; kapı olarak kalır.**
6. **K-6 — Gateway rotası (EN-6, EA-5).** `git grep supplier-performance origin/main -- gateway/` → **eşleşme yok** (2026-12-07 `971652cb7`'de de).
   **2026-12-07:** `integration-agent` iş notu **yazıldı** → `execution/domains/supply-chain-execution/work-packs/mvp6/WP-0147-ROUTE-01-supplier-performance-gateway.md`
   (tek rota `/api/supplier-performance/{everything}` → 5066, GET / POST / OPTIONS; yeni test dosyası; `OcelotConfigurationTests` değişmez — 5066
   kümede). Rota da etkinleştirme değişikliğinin parçasıdır (künye satır 32-33): o WP'nin kodu da K-5'i bekler. **İş notu: karşılandı; rota: AÇIK.**
   Rota yazılmadan EA-5 ve EA-7 koşamaz. DL-3 kodunun yazılması rotayı beklemez (EA-5 rota WP'sinde koşar; DL-3 kabulü §7 adım 2'ye göre KOŞULLU).
7. **K-7 — Kod sırası.** **2026-12-07: KAPANDI — CCC-70** (CCC-54'ün yerine; LL-4 / NN-10 kuyruğunu geçersiz kılar): "DL1-TG (sürüyor) →
   0181 DL-7 → P4 portal manifesti → 0190 DL-4 (#501 birleşince) → 0182 DL-3 → **0147 DL-3** → 0190 seçici → Hasar BRD → 3D DL-1 … Kod işleri tek
   sırada." DL-3'ün yeri **6.**; önündeki beş iş bitip CT "başla" demeden kod yazılmaz (sıra kapısı; K-5'ten bağımsız — ikisi de tutmalı).
   Eski ölçüm (LL-4 kuyruğu, 2026-12-04) tarihseldir.
8. **K-8 — Geliştiren ve taban.** Geliştiren merkez (WW-12); iş notu, dal ve taban CT'den (bu WP). **Karşılandı.**
9. **K-9 — Paket dosya listesi ↔ üretim testleri (2026-12-07, YENİ, AÇIK — Beste kararı).** Paket 22.8 DL-3 dosyalarıyla (A1-A3, T1-T2, L1)
   yapılan bir DL-3 **dört var olan testi kırmızıya çevirir** (ölçüm `origin/main` `971652cb7`; dört dosya MVP-1 hattında `ee02dfe11` bayt-eşit,
   yalnız (c) farklı — hatta bir `PagelessUntil` girdisi fazla):
   - (a) `T/SupplierPerformance/SupplierPerformanceCompositionTests.cs:31-39` `ProductionHost_ShouldMapTheSixOperationsAndRegisterNoManifestForMod0147`:
     `:37` MOD-0147 sağlayıcısı **yok** der, `:38` adında "SupplierPerformance" geçen hiçbir `IModuleManifestProvider` türü **yok** der → A1 + A2 ile kırmızı.
   - (b) `T/CentralAudit/CentralAuditDeclarationTests.cs:26-35`: modül kümesi elle yazılmış yedi sağlayıcı + `KnownWithoutProvider` değerleri; T1
     girdiyi silince MOD-0147 komutlarının `SourceModule`'ü (`supplier-performance-risk`) kümede olmaz → `Every_write_command_is_marked_and_names_a_manifest_module…`
     kırmızı. Diziye `new SupplierPerformanceManifestProvider()` eklenmesi gerekir.
   - (c) `frontend/Diten.Web.Tests/Navigation/NavManifestL10nGuardTests.cs` `services/**/*ManifestProvider.cs`'in hepsini okur (`:284-289`):
     `Every_manifest_module_has_a_Nav_Module_key_in_all_seven_languages` (`:41-52`) **`Nav.Module.SUPPLIERPERFORMANCERISK`**'ı 7 dilde ister (bugün
     0 dilde var); `Every_manifest_provider_in_the_repo_is_parsed_and_yields_a_module_code_and_pages` (`:168-185`) sayfasız sağlayıcı için
     `PagelessUntil` (`:189-197`) girdisi ister. Paket `Nav.Module.SUPPLIERPERFORMANCERISK`'ı DL-4'e (KU-2, satır 787) koyar ve DL-3'te `Pages: []`
     ister → paket metniyle DL-3 bu takımda yeşil olamaz.
   - (d) Aynı guard'ın ayrıştırıcısı `ModuleCode:`'u yalnız `"literal"` ya da **aynı dosyadaki** `const string X = "…"` olarak çözer (`:294-300`,
     `:361-375`); `SupplyChainCentralAudit.SupplierPerformanceModule` (noktalı başka sınıf sabiti) boş çözülür → "no ModuleCode parsed" kırmızı.
     Bu paketle çelişki **değildir**: EN-1 "`ModuleCode` = `supplier-performance-risk`, yani `SupplyChainCentralAudit.SupplierPerformanceModule`" der;
     §1.1 EN-1 satırı 2026-12-07'de buna göre düzeltildi (sağlayıcıda düz metin, eşitliği EA-1 ölçer).
   Seçenekler (Beste): **(A)** karar kaydıyla dar genişletme (CCC-9 / BBB-3 emsali): DL-3 izinli dosyalarına (a), (b), (c) ve
   `SharedResource.{7 dil}.resx`'te `Nav.Module.SUPPLIERPERFORMANCERISK` eklenir; (c) için XMC-001 onayı (paylaşılan Web guard'ı; emsal MOD-0180
   girdisi "XMC-001 Beste 2026-11-13"). **(B)** paket revizyonu D-17f (O-WP-147-3 ile birlikte; yeni CT-APR-02 + onay satırı). **CT önerisi: (B)** —
   DL-3 zaten K-5'i ve kuyruk sırasını bekliyor; D-17f F-1…F-3 için zaten planlı; paketin "sahip olunan dosyalar" listesi bağlayıcıdır ve DL-4'ün
   KU-2 metni de (`Nav.Module` DL-4'te) aynı revizyonda hizalanır. Karar gelene dek DL-3 kodu yazılmaz.
10. **Ortam:** ana checkout'ta derleme / test **yok** (Inventory 5067 oradan `dotnet watch` ile koşar). Derleme, test ve sabotaj **ayrık
   (detached) worktree**'de, **LF** checkout ile (`git -c core.autocrlf=false worktree add --detach …`). SupplyChain takımı kendi mongod'unu
   açmaz: sekiz değişken (`scripts/test-env/supplychain-ci-mongo.sh:30-39`; MOD-0147 testleri `MOD0183_TEST_MONGO`'yu okur,
   `T/SupplierPerformance/SupplierPerformanceMongo.cs:14`) tek üyeli replica set'e (`C:/Program Files/MongoDB/Server/9.0/bin/mongod.exe`,
   `--replSet`, port **27022+**, yalnız loopback) bağlanır. 27017 kullanılmaz. Aynı anda tek SupplyChain koşusu.
11. **Dilim başı taban koşusu** (§6.3) koşulmadan kod yazılmaz; taban kırmızıları adıyla rapora, aynı gün `main`'de ölçülerek ayrılır.

## 1. Kapsam

### 1.1 Kurallar → uygulama yeri

Önek `S = services/Diten.SupplyChainService/src/Diten.SupplyChainService.`, `T = services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests`,
`W = frontend/Diten.Web`.

| Kural | Uygulama yeri |
|---|---|
| EN-1 sağlayıcı | Yeni `S.Api/ModuleRegistration/SupplierPerformanceManifestProvider.cs`; emsal `CarrierManagementManifestProvider.cs:11-39`. `ModuleCode: "supplier-performance-risk"` — **düz metin** (2026-12-07 düzeltmesi; eski metin "sabitin kendisi" idi): Web guard'ı başka sınıfın sabitini çözemez (K-9 (d)); değerin `SupplyChainCentralAudit.SupplierPerformanceModule` ile eşitliğini EA-1 ölçer (paket EN-1 "yani" eşitliği); `Domain` = `Procurement` (`Nav.Domain.PROCUREMENT` 7 dilde var); `Service` diğer SupplyChain sağlayıcılarıyla aynı; `IsTenantAssignable: true`; **`Pages: []`** (emsal `MrpManifestProvider.cs:16`); `ApiPermissions` = tam olarak `SupplierPerformancePermissions.Read`, `.Evaluate`, `.Publish`, **açık kurucuyla** `new ModuleManifestPermission(SupplierPerformancePermissions.Read, "…", Scope: "Tenant")` (emsal `SupplierOnboardingManifestProvider.cs:44-45`). Hedef türlü `new(…)` (Mrp deseni) **kullanılmaz**: rol ekranı defter testi yalnız `new ModuleManifestPermission(` çağrılarını okur (`W/tests/role-assignments-label-ledger.test.js:166`), `new(` ile anahtarlar ölçümden düşer ve EA-4 boşa yeşil olur. `.risk-manage` **yok** |
| EN-2 kompozisyon | `S.Api/Program.cs` — yalnız bir `builder.Services.AddSingleton<IModuleManifestProvider, SupplierPerformanceManifestProvider>();` satırı, `:148-163` bloğuna |
| EN-3 CI koruması | `T/ModuleRegistration/EnforcedPermissionDeclarationGuardTests.cs:34` girdisi silinir (başka satır değişmez); `SupplyChainCentralAudit.cs:28` yorumu güncellenir, `:29` değeri **değişmez** |
| EN-4 ev deseni | Dalda var (K-3); dokunulmaz. EA-6 yalnız ölçülür |
| EN-5 rol satır adı | `W/Resources/SharedResource.{en,tr,fr,es,zh,ar,ru}.resx` — yalnız `Perm.Entity.{KOD}` girdisi. **[Çıkarım]** KOD = `SUPPLIERPERFORMANCE`; son kodu `PermLabel.split` verir, `W/tests/role-assignments-label-ledger.test.js` ölçer. Fiil aileleri hazır (`perm-label.js:54` `publish`, `:57` `evaluate`); defter tavanı değişmez |
| EN-6 Gateway | **Bu WP değil** — ayrı `integration-agent` WP: `WP-0147-ROUTE-01-supplier-performance-gateway.md` (K-6) |
| (K-9) | Grup başlığı ve Web guard'ı: `Nav.Module.SUPPLIERPERFORMANCERISK` (7 dil), `NavManifestL10nGuardTests.PagelessUntil` girdisi, `SupplierPerformanceCompositionTests.cs:37-38`, `CentralAuditDeclarationTests.cs:26-30` — **paket listesinde yok; K-9 kararına bağlı**. Karar (A) gelirse §1.2'ye eklenir; (B) gelirse D-17f'nin dosya listesine |
| EN-7 atama | Kod yok: izinler Roller → İzinler ile elle; kiracıya MOD-0147 ataması canlı turda bir adım (EA-7) |
| EN-8 sonuç | DL-3'ten sonra uçlar Gateway'de izni olana açık; menüde MOD-0147 girdisi **yok** (sayfa yok) |

**İzin anahtarlarının manifestte tanımlanması bu dilimin işidir** (EN-1, EN-3; paket §22.14 satır 1078 "Dilim yeri DL-3'tür, çünkü
anahtarları DL-3'ün sağlayıcısı bildirir"; satır 1099 "Kapı: DL-3 bu üç anahtarı `supplier-performance-risk` manifestinde `ApiPermissions`
olarak tanımlar ve `main`'e çıkar"). YY-4 / YY-7'deki `SupplierEvaluator` şablonunun **tek ön koşulu** budur; DL-3 `main`'e girince
RT kapısı kapanır (§7 adım 3).

### 1.2 İzinli dosyalar (paket 22.8, satır 925-929)

| # | Dosya | DL-3 değişikliği |
|---|---|---|
| A1 | `S.Api/ModuleRegistration/SupplierPerformanceManifestProvider.cs` (yeni) | EN-1 |
| A2 | `S.Api/Program.cs` | yalnız EN-2 satırı |
| A3 | `S.Application/Common/SupplyChainCentralAudit.cs` | yalnız `:28` yorumu |
| T1 | `T/ModuleRegistration/EnforcedPermissionDeclarationGuardTests.cs` | yalnız `:34` girdisinin silinmesi |
| T2 | `T/ModuleRegistration/SupplierPerformanceManifestProviderTests.cs` (yeni) | EA-1, EA-2 |
| L1 | `W/Resources/SharedResource.{en,tr,fr,es,zh,ar,ru}.resx` | yalnız `Perm.Entity.SUPPLIERPERFORMANCE` (7 dil) |

**Değişmez (bağlayıcı):** `SupplierPerformanceController.cs`, `SupplierPerformanceContextMiddleware.cs`, `SupplierPerformancePermissions.cs`
(dosya başı yorumu `:2-3` "provider ships with the enabling change" eskir; **dokunma**, rapora gözlem olarak yaz — 22.8'de yok);
sözleşme `docs/analysis/contracts/supplier-performance.openapi.yaml`; bütün DL-1 / DL-2 kaynakları ve testleri; `SharedResource`'taki
`ExportTooLarge` ve diğer bütün girdiler (§5 F-1); `ocelot.json`, `gateway/**`; `.antigravity/**`; `_Layout.cshtml`.

**XMC-001 (dokunmadan önce sor):** Auth servisi (`SupplierEvaluator` şablonu, `DefaultRolePermissionTemplate.cs`, entitlement profilleri);
Procurement servisi ve MOD-0140 dosyaları (imleç düzeltmesi dahil); Platform navigasyon kodu; `perm-label.js`, `_IndexL10n.cshtml`,
`RoleAssignmentsIndex.*.resx` (fiiller hazır; değişmesi gerekirse **dur**); MOD-0148 ve diğer SupplyChain modüllerinin sağlayıcıları.

### 1.3 Kapsam dışı

- Menü girdisi, sayfalar, eylemler ve `Nav.*` anahtarları (DL-4, KU-2); bütün ekran, resx sayfa kümeleri ve dışa aktarma (DL-4).
- Gateway rotası ve `OcelotConfigurationTests` (EN-6, EA-5 — `integration-agent` WP).
- **RT — `SupplierEvaluator` rol şablonu** (paket 22.14 satır 1077: "DL-3 ve DL-4 iş notları RT'yi kapsamaz"; Auth kulesi, YY-7, ZZ-5).
- `.risk-manage` anahtarı, risk kayıtları (MOD-0216 TPRM sonrası).
- MOD-0140 `listSuppliers` imleç düzeltmesi (ZZ-1; ayrı merkez işi).
- Sözleşme halefi 1.1.0 (DL-4, XX-2); görünen kayıt kodu (WW-9).

## 2. Yetki ([HasPermission])

- Uçların yetkisi K-3'te dalda olan ev `[HasPermission]` desenidir (5b855c675): `.read` dört GET, `.evaluate` oluşturma, `.publish`
  gönderim. DL-3 eşlemeyi **değiştirmez**; yalnız anahtarları manifestte bildirir. EA-6 desen testinin
  (`T/SupplierPerformance/SupplierPerformancePermissionConventionTests.cs`, dalda) yeşil kaldığını ölçer.
- Manifestte bildirilen küme ile uygulanan küme **birebir** aynı olmalıdır: üç anahtar; fazlası (`.risk-manage`) ya da eksiği kırmızı
  (EA-1, EA-3).
- UAS-001 bu dilimde sayfa olmadığından uygulanmaz; menüde ölü bağlantı olmaması `Pages: []` ile sağlanır (EA-7 son cümlesi).
- `IsTenantAssignable: true`: anahtarlar kiracıya yalnız modül ataması (entitlement) ile ulaşır; SupplyChain modülleri Admin taban
  listesinde değildir (`DefaultRolePermissionTemplate.cs:66`, yalnız okunur).

## 3. Kiracı izolasyonu

- DL-3 yalnız kompozisyondur (22.9 satır 950); sorgu, depo ya da kapsam süzgecine dokunmaz. Var olan izolasyon testleri (T-0147-ISO-*,
  kiracı / şirket dışı 404) **değişmeden yeşil** kalır (EA-8).
- Sabit ya da varsayılan kiracı yazılmaz; sağlayıcı kiracıdan bağımsız katalog bilgisidir.
- EA-7'de MOD-0147 atanmamış kiracının kullanıcısı rol ekranında bu üç anahtarı **görmemeli**; görürse **dur** ve CT'ye yaz (gözlem;
  ölçütü Auth / Platform'undur, XMC-001).

## 4. 7 dil (kiracı modülü)

- Tek görünen metin: rol ekranı satır adı `Perm.Entity.SUPPLIERPERFORMANCE`, **7 dilde birlikte** (en, tr, fr, es, zh, ar, ru). Bir dil
  eksikse dilim bitmemiştir (EA-4).
- Değer önerisi (son metni l10n kuralı ve sahip belirler): en "Supplier performance", tr "Tedarikçi performansı", fr "Performance des
  fournisseurs", es "Rendimiento de proveedores", zh "供应商绩效", ar "أداء الموردين", ru "Эффективность поставщиков". İngilizceyle aynı
  bırakılmış değer olmaz (`resx-check` raporu teslim kaydına).
- Menü anahtarları (`Nav.Module.SUPPLIERPERFORMANCERISK` vb.) paket metnine göre DL-3'te **eklenmez** (sayfa yok; DL-4 KU-2). **2026-12-07:**
  `NavManifestL10nGuardTests` sağlayıcı olan her modül için `Nav.Module.{KOD}`'u 7 dilde ister ve aynı anahtar Rol İzinleri ekranında grup
  başlığıdır (`W/Views/Governance/RoleAssignments/_IndexL10n.cshtml:7-13` `NavModulePrefix`; `module-label.js:48` katman 2) → K-9 kararına bağlı.
  Öneri değerler (K-9 (A) seçilirse; son metin l10n kuralı ve sahip): en "Supplier Performance", tr "Tedarikçi Performansı", fr "Performance des
  fournisseurs", es "Rendimiento de proveedores", zh "供应商绩效", ar "أداء الموردين", ru "Эффективность поставщиков" (WW-1: Satın Alma grubunda
  "Tedarikçi Performansı").

## 5. İnceleme bulgularının kapanışı (F-1…F-3, `2026-12-04-7d7ce050.md`)

Üçü de DL-4 metnine (KU-9, KU-18, O-147-6, §18) ilişkin DÜŞÜK bulgulardır; paketin onaylı baytları değişmez. Bu WP bulguları **CT'nin
bağlayıcı okuması** olarak kapatır ve DL-4 iş notuna taşır; paket metninin hizalanması bir sonraki paket revizyonundadır (O-WP-147-3).
Kapanış kural değiştirmez: F-1 ZZ-4 ile aynı davranıştır (413 → `EXPORT_TOO_LARGE`, ileti ortak fabrikadan), F-2 yalnız atıftır, F-3 ZZ-1
kapısını izlenir kılar.

| # | Bulgu | Madde (bu WP) | Kabul ölçütü |
|---|---|---|---|
| F-1 | KU-18 `ErrExportTooLarge` ekliyor; 413'ü ortak liste fabrikası gösteriyor | **F1-a (DL-3):** DL-3 hiçbir dışa aktarma anahtarı eklemez; `SharedResource`'ta yalnız `Perm.Entity.SUPPLIERPERFORMANCE` eklenir. **F1-b (DL-4'e taşınır, bağlayıcı):** 413 iletisi ortak `SharedResource` anahtarı **`ExportTooLarge`**'tır (`W/wwwroot/assets/js/diten-datatable.js:1281` `showToast('ExportTooLarge', 'warning')`; `origin/main`'de 7 dilde var: en/tr `:1097`, fr/es `:1033`, zh/ar/ru `:1032`). `ErrExportTooLarge` KU-18 öneri listesinden **çıkar**; sayfa resx'lerine eklenmez | F1-a: `git diff --stat <başı>..<sonu> -- frontend/Diten.Web/Resources/` yalnız 7 `SharedResource.*.resx`, her birinde +1 `<data>` (`Perm.Entity.SUPPLIERPERFORMANCE`), `ExportTooLarge` değeri bayt-eşit. F1-b: DL-4 iş notu bu maddeyi KA-11 / KA-18 satırına yazar; DL-4 sonunda `git grep -c ErrExportTooLarge -- frontend` → 0 ve 413 vakası ortak `ExportTooLarge` tostunu gösterir |
| F-2 | KU-9'da iki atıf yanlış | **Düzeltilmiş atıflar** (`origin/main` `fa6b5d517`'de ölçüldü): Web adaptörü emsali `frontend/Diten.Web/Controllers/CRM/PotentialThresholdsController.cs:116-150` (`HistoryExport`; 413 `:131-135`, `ListExportWriter.Write` `:148`, `ListExportContract.FileName` `:149`) — paketteki `:114-134` yerine. "XLSX'te her hücre metin": `services/Diten.Building.Blocks/src/Diten.BuildingBlocks.ListExport/ListExportWriter.cs:48-62` (metin biçimi `"@"` `:48`, `:52`, `:61`; değer yazımı `:62`) — paketteki `:62` yerine. `NeutralizeFormula` `:79-86`, `CsvField` `:88-90` doğru | DL-4 iş notu bu atıfları kullanır; DL-4 başında CT `git show <taban>:<dosya> \| sed -n '116,150p;48,62p'` ile yeniden ölçer, kayma varsa yeni satırları rapora yazar. DL-3 kodu bu dosyalara dokunmaz (`git diff --name-only` §1.2 dışında dosya yok) |
| F-3 | O-147-6 "Pakette" sütunu "KU-10, 22.10" diyor; canlıya çıkış kapısı işaret kutusu olarak izlenmiyor | **F3-a:** O-147-6'nın doğru yeri "KU-10, 22.7 sonu" (paket satır 912-918); 22.10'da değildir (satır 978). **F3-b:** canlıya çıkış kapıları bu WP'nin §8 listesinde işaretsiz kutu olarak izlenir; madde DL-4 iş notuna aynen taşınır | §8'de kutu var ve **işaretsiz**; CT kutuyu yalnız MOD-0140 kanıt testinin adı + yeşil koşusu + `main` commit'iyle işaretler (ZZ-1 kapanma ölçütü: 50'den fazla tedarikçili fikstürde imleçle bütün sayfalar okununca her tedarikçiye tam bir kez erişilir). DL-4 iş notunda aynı kutu yoksa DL-4 iş notu taslaktan çıkmaz |

## 6. Test, sabotaj ve ölçüm

### 6.1 AC → test eşlemesi (paket 22.6, satır 874-881)

| AC | Ölçülecek | Test yeri / kim |
|---|---|---|
| EA-1 | EN-1 alanları birebir; `ModuleCode` = `SupplyChainCentralAudit.SupplierPerformanceModule`; `Domain` = `Procurement`; `IsTenantAssignable` true; `Pages` boş; `ApiPermissions` **tam olarak** üç anahtar (sıra bağımsız küme eşitliği; `.risk-manage` yok) | T2 |
| EA-2 | Kompozisyon: üretim kapsayıcısında sağlayıcı **bir kez** kayıtlı; `ModuleRegistrationHostedService` onu okur | T2 (üretim `Program` host'u; `SUPPLYCHAIN_COMPOSITION_GUARD_MONGO_URI` deseni) |
| EA-3 | `KnownWithoutProvider`'da `supplier-performance` yok; `Every_enforced_key_is_declared_by_its_module_provider` yeşil | T1 |
| EA-4 | Rol ekranı defter testi yeşil, tavan değişmedi; satır adı 7 dilde | `W/tests/role-assignments-label-ledger.test.js` (vitest) + Web.Tests resx eşliği |
| EA-5 | Rota, yöntemler (GET, POST, OPTIONS), 5066 | **`WP-0147-ROUTE-01`** (integration-agent; RT-1…RT-6, sabotaj SP-S7 "rotayı silmek kırmızı") — bu WP'de koşmaz; raporda "EA-5: Gateway WP'sinde" |
| EA-6 | Ev `[HasPermission]` desen testi yeşil (EN-4) | `SupplierPerformancePermissionConventionTests` (dalda) |
| EA-7 | Canlı (E4, Gateway 5000): §0.0 Natig P2 üçlüsü kayıtlı; MOD-0147 atanmış kiracıda `.read`'li kullanıcı `GET /api/supplier-performance/scorecards` → 200, `.read`'siz → 403; menüde MOD-0147 girdisi yok | canlı tur (§7 adım 2); geliştirici filo başlatmaz |
| EA-8 | Gerileme: SupplyChain takımı **filtresiz**; T-0147-V1-*, T-0147-RP-*, T-0147-ISO-* yeşil | §6.3 |

### 6.2 Sabotaj tablosu (üretim kodunda; her biri bir satırı kırmızıya çevirmeli)

| S | Geçici değişiklik | Kırmızıya dönmesi gereken |
|---|---|---|
| S-EA-1 | Sağlayıcıda `ModuleCode`'u başka değere çevir | EA-1 |
| S-EA-1b | `ApiPermissions`'a `supplychain.supplier-performance.risk-manage` ekle | EA-1 (küme eşitliği) |
| S-EA-2 | `Program.cs`'teki `AddSingleton` satırını sil | EA-2 |
| S-EA-3 | Sağlayıcıdan `.publish`'i çıkar | EA-3 (uygulanan anahtar bildirilmemiş) ve EA-1 |
| S-EA-3b | `KnownWithoutProvider` girdisini geri koy (sağlayıcı dururken) | EA-3 (girdi kendini geçersiz kılar, `:60-71`) |
| S-EA-4 | Bir dilden (ör. `ar`) `Perm.Entity.SUPPLIERPERFORMANCE`'ı sil | EA-4 |
| S-EA-6 | Bir eylemi modül özniteliğine geri çevir | EA-6 |

Her biri: değişiklik + kırmızı test adı + çıktı özeti → **bayt-eşit geri al** (sha256) → yeşil; `git status` temiz. Hiçbiri commit'e
girmez; ayrık worktree'de.

### 6.3 Ölçüm komutları (filtresiz; proje başına en fazla 2 tam koşu: dilim başı + dilim sonu)

- **SupplyChain:** `dotnet test services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests` (`~filter` yok; §0 madde 10 değişkenleri; çıktı dosyaya, boru yok).
- **Web.Tests:** `dotnet test frontend/Diten.Web.Tests` (resx eşliği; `NavManifestL10nGuardTests` — 2026-12-07: paket metniyle **kırmızı olur**,
  K-9; kararla gelen dosyalarla yeşil olmalı). Hat birleştirmesinden sonra resx'te yinelenen satır taraması (MVP-1 hattı dersi, `d5b8c80ce`).
- **vitest:** `frontend/Diten.Web/tests/role-assignments-label-ledger.test.js`, `role-assignments-perm-label.test.js`.
- **resx:** `resx-check` (kiracı bağlamı, 7 dil) raporu teslim kaydına.
- **Kapsam kanıtı:** `git diff --name-only <başı>..<sonu>` — yalnız §1.2 tablosu (A1-A3, T1-T2, L1).
- **Sözleşme değişmedi:** `git diff --stat <başı>..<sonu> -- docs/analysis/contracts/` boş.

## 7. Kabul sırası ve sonrası

1. Kod + birim / kompozisyon testleri + sabotajlar (EA-1…EA-4, EA-6, EA-8) dalda yerel commit'lerle; iletiler `feat(sce): MOD-0147 DL-3 — …`.
2. Gateway WP'si (K-6, `WP-0147-ROUTE-01`, kendi kısa dalı `feature/sce/mod-0147-route-01`) yeşil olunca EA-5 orada, EA-7 canlı turda (E4).
   DL-3 kabulü EA-5 ve EA-7 kayıtlanana dek **KOŞULLU** kalır.
3. DL-3 `main`'e girince CT, Auth kulesine RT kapısının kapandığını ZZ-5 satırıyla bildirir (anahtarlar manifestte; şablon kümesi üç
   anahtar, `.risk-manage` yok). Şablonu Auth yazar; bu WP Auth'a kod yazmaz.
4. DL-4 iş notu yalnız DL-3 birleştikten sonra açılır (NN-7 B; 22.10 satır 971) ve §5 F1-b, F2, F3-b'yi taşır.

## 8. Canlıya çıkış kapıları (izleme; giriş kapısı değildir)

- [ ] **DL-3 canlı:** EA-5 (`integration-agent` WP) yeşil ve EA-7 E4 kaydı alındı.
- [ ] **DL-4 canlıya çıkış (WW-6, ZZ-1; F-3):** MOD-0140 `listSuppliers` imleç düzeltmesinin kanıt testi `main`'de yeşil — 50'den fazla
  tedarikçili fikstürde imleçle bütün sayfalar okununca her tedarikçiye tam bir kez erişilir. Kanıt: test adı, koşu çıktısı, `main` commit'i.
  DL-4 geliştirmesi ve kabulü (KA-1…KA-21) bunu beklemez; DL-3'ü etkilemez (DL-3'te seçici yok).

## 9. Kurallar

- **Git:** `main`'e commit / push yok; **push ve PR yok** (modül sonunda ayrı onayla); stage yalnız açık dosya yoluyla; `--no-verify`
  yok; yıkıcı git komutu yok; push / PR öncesi `origin/main` alınır.
- **AUD-001:** DL-3 yeni yazma komutu eklemez; §21 tablosu değişmez (22.9).
- **Kayıt kodu (RCS-001):** yeni kayıt türü yok.

## 10. Açık sorular

| # | Soru | CT önerisi | Sahip | Durum |
|---|---|---|---|---|
| O-WP-147-1 | K-5: MOD-0140 DL-4 `main`'de değil ve Gateway canlı üçlüsü kayıtlı değil; DL-3 kodu bunları bekler mi, yoksa yalnız EA-7 (canlı) mı bekler? | Paket EN-8 ve 22.10'a göre bekler (fail-closed). Gevşetme paket revizyonu ister | Beste | TBD |
| O-WP-147-2 | Gateway rotası için `integration-agent` WP'sini kim, ne zaman açar (K-6)? | CT açar; DL-3 koduyla paralel yazılabilir, EA-5 orada | CT / Beste | **kapandı (2026-12-07, CCC-71):** `WP-0147-ROUTE-01-supplier-performance-gateway.md` yazıldı; kodu K-5'i ve CCC-70 sırasını bekler |
| O-WP-147-3 | F-1 / F-2 / F-3 paket metnine (KU-9, KU-18, O-147-6, §18) ne zaman işlenir? | DL-4 öncesi küçük revizyon (D-17f) + dar bakış; o zamana dek bu WP'nin §5'i bağlayıcı okuma | CT (paket yazarı) / Beste | TBD |
| O-WP-147-4 | K-7: LL-4 kuyruğunda MOD-0191 DL-2 … MOD-0185 DL-2 dalda görünmüyor; DL-3 sırası ne zaman açılır? | CT kuyruk ölçümünü kayda yazar; sıra açılınca bu WP "hazır" olur | CT / Beste | **kapandı (2026-12-07, CCC-70):** 6. sıra (DL1-TG → 0181 DL-7 → P4 → 0190 DL-4 → 0182 DL-3 → 0147 DL-3) |
| O-WP-147-5 | `Perm.Entity.SUPPLIERPERFORMANCE` son kodu ve 7 dil metni | Kod `PermLabel.split` ölçümüyle; metin §4 önerisi, `l10n-agent` ile | CT / Beste | TBD |
| O-WP-147-6 | `SupplierPerformancePermissions.cs:2-3` eskiyen yorum 22.8'de yok | Dokunulmaz; D-17f'de dosya listesine eklenir ya da olduğu gibi kalır | CT | TBD |
| O-WP-147-7 | Auth (`SupplierEvaluator`, RT) | Kapsam dışı (XMC-001); Auth kulesi YY-7 sırasıyla, DL-3 `main`'e girdikten sonra | Ali (GMG-ERP) / Auth kulesi | karara bağlı (YY-7, ZZ-5) |
| O-WP-147-8 | **K-9:** paket 22.8 DL-3 dosya listesi dört üretim testini kırmızıya çevirir (`SupplierPerformanceCompositionTests.cs:37-38`, `CentralAuditDeclarationTests.cs:26-35`, `NavManifestL10nGuardTests` `Nav.Module` + `PagelessUntil`). (A) karar kaydıyla dar genişletme (+ XMC-001 Web guard'ı) mı, (B) D-17f paket revizyonu mu? | **(B)**, O-WP-147-3 ile aynı revizyon; DL-3 zaten K-5'i bekliyor | Beste | **KAPANDI — (B) D-17f (CCC-76, Beste 2026-12-07)** |
| O-WP-147-9 | Dal (CCC-72): `feature/sce/mod-0147-dl3-enabling`; taban hat `main`'e girmişse `origin/main`, girmemişse MVP-1 hattının ucu (EN-4, `5b855c675`) | K-3 2026-12-07 maddesi | CT | öneri; CT dalı açınca kesinleşir |
| O-WP-147-10 | Rota ile DL-3'ün birleştirme sırası (rota önce girerse uçlar Gateway'de anahtarsız açılır) | Aynı gün ya da rota hemen ardından; ikisi de K-5 sonrası (`WP-0147-ROUTE-01` O-R-2) | Beste | TBD |

## 11. Rapor

1. Paket sha'sı (K-1), onay satırı (K-2, `pack_approval.py check` çıktısı), K-3…K-7 ölçümleri, dilim başı HEAD.
2. Ortam: mongod (port, replica set, değişkenler), ayrık worktree yolu, LF kanıtı.
3. Commit listesi (SHA + ileti).
4. Takım sayıları: SupplyChain, Web.Tests, vitest (önce / sonra; kırmızılar adıyla; taban kırmızıları `main` ölçümüyle).
5. AC tablosu EA-1…EA-8 — test adı + sonuç; EA-5 "Gateway WP'sinde", EA-7 "canlı turda".
6. Sabotaj tablosu (değişiklik, kırmızı test + çıktı, geri alma sha256, yeşil).
7. `git diff --name-only` ve `--stat` kanıtları; F1-a ölçümü (yalnız `Perm.Entity` satırı); sözleşme değişmedi.
8. Açık noktalar ve CT'ye sorular (XMC-001 gözlemleri, O-WP-147-6 yorumu).
