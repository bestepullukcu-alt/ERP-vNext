# WP-0148-P4 — MOD-0148 Supplier Portal P4: katalog manifesti (tek sağlayıcı, iki `Tenant` izin anahtarı, kayıt, test)

Tarih: 2026-12-07 · Veren: CT (merkez, Beste adına) · Sahip: **Beste** (FF-1) · Yürüten: geliştirici oturumu
Durum: **HAZIR (ready-for-dev) — CT yeniden ölçümü 2026-12-07, `origin/main` @ `971652cb7`** (ilk ölçüm `fa6b5d517`): K-1 paket LF sha
`dab26a67…12e6` = `approvals.tsv` satır 101 (`approve`, bu yolun son satırı) ve CT-APR-02 `reviews.tsv` satır 392 (**UYGUN**); K-2 Auth tarafı (P1,
DL-2.0 PR #466) ve FU01 DL-1 (PR #483) `main`'de; K-3 MOD-0360-FU01 DL-2 başlamadı; K-4 sahiplik ve sıra (FF-1, FF-2, **CCC-70: kod kuyruğunda 3.**);
K-5 `supplier-portal` sağlayıcısı / sabiti `main`'de yok; K-6 Web etiket defteri ve grup adı ölçüldü; K-7 kısa dal (AA-12, CCC-72). **S-1 kapandı
(CCC-9):** grup adının 7 dil satırı bu işe girdi — aile **`Nav.Module.SUPPLIERPORTAL`** (kodda ölçüldü, K-6). **Yeni açık S-6** (Web guard'ının
`PagelessUntil` girdisi, XMC-001): kodu bekletmez, F6 commit'ini ve **push'u bekletir** (§6).

- Modül: **MOD-0148 — Supplier Portal**, servis `Diten.SupplyChainService` (5066, AGENTS.md §3 satır 80), kiracı modülü (7 dil). Gateway 5000 ve
  `ocelot.json` bu WP'nin kapsamında **değildir** (uç yok, rota yok).
- **2026-12-07 kararları:** `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-07-01.md` **CCC-9** (satır 19: "MOD-0148 P4 Rol İzinleri grup
  adı — 7 dil satırı bu işe eklenir (BBB-3 emsali, dar kapsam genişletme)"), **CCC-70** (satır 80: kod kuyruğu "DL1-TG → 0181 DL-7 → **P4 portal
  manifesti** → …"), **CCC-72** (satır 82: iş başına kısa dal). CCC-59…CCC-72 yalnız CT zincirinde (`22934b08d`); CCC-9 `origin/main`'de de var
  (`971652cb7`, aynı satır).
- Paket: `execution/domains/supply-chain-execution/module-packs/MOD-0148-supplier-portal.md`, LF sha256
  `dab26a6728a0c2198856bc9cd02e3149dce100d2efe6ec0af50d233bf0d312e6` (CT ölçümü 2026-12-07: `git show origin/main:<yol> | tr -d '\r' | sha256sum`,
  `origin/main` @ `fa6b5d517`; bu CT çalışma ağacında aynı bayt; 670 satır). Künye `status: ready-for-dev`.
- Onay: `origin/main` `execution/approvals/approvals.tsv` **satır 101** — sha `dab26a67…12e6`, `approve`, risk **HIGH**, yazan `gmg-10`,
  onaylayan `bestepullukcu-alt`, 2026-11-17, not "yalnız DL-1, DL-2; P4 öteki §0.0 kapılarından muaf; her §0.0 kapısı, start-on-mock yok"
  (satır commit'i `56fa0e49e`; `main`'e PR #451 ile girdi, merge `bd5a2c851`, 2026-11-18). Bu yol için önceki satırlar 3 ve 22 eski baytlara
  bağlı. İnceleme (CT-APR-02): `execution/approvals/reviews.tsv` satır 392 → `docs/records/reviews/MOD-0148/2026-11-17-dab26a67.md` (**UYGUN**, açık engel 0).
- Karar kayıtları: `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-02-09.md` **FF-1** (modül merkezde devralındı; sahip kararları
  Beste'nin) ve **FF-2** (sıra: (1) P4 → (2) MOD-0360-FU01 DL-1 → (3) FU01 DL-2 → (4) servis kimliği sorusu; ikisi de `main`'de);
  paketin sahip kararları `docs/records/decisions/2026-11/mod0148-dc03-consumer-owner-decisions-2026-11-15.md` (P1…P4, 2026-11-16 yanıtları F-2…F-4);
  dal deseni `ct-owner-decisions-2026-12-02-04.md` **AA-12** (MVP-6 işleri `origin/main`'den kısa dal).
- Adım: **P4** (paket §0.0 "DC-03 consumer rules" madde P4, satır 127-146; "Teslim dilimleri" notu satır 664-667: P4 DL-1'in ilk parçasıdır, DL-1'in
  öteki kapılarından önce). Kabul: §16 P4 maddesi (satır 571-573), §0.0 test listesi **T-0148-V1-CAT-01** (satır 290-294); §18 hazırlık listesinin iki açık P4 maddesi (satır 598-599). Kanıt seviyesi: birim testi + sabotaj
  (E2); katalog kaydı ayrıca (aşağıda §4.3).
- Yetki: paket > `domain-config.md` > `AGENTS.md` > `.antigravity/`. WP ile paket çelişirse **paket geçerlidir**; çelişkiyi CT'ye yaz,
  kendin çözme. Bu WP push, PR, `.antigravity/**`, `ocelot.json` ya da Auth değişikliği izni değildir.

Önek: `S = services/Diten.SupplyChainService/src/Diten.SupplyChainService.`, `T = services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests/`.

## 0. Başlama kapıları (fail-closed — biri tutmazsa kod yok)

CT ölçümü 2026-12-07; taban `origin/main` @ `fa6b5d517` (2026-12-04 15:02 +0300). Satır numaraları bu commit'tendir.
**Yeniden ölçüm 2026-12-07 (öğleden sonra), `origin/main` @ `971652cb7` (PR #501 birleşmesi, 15:27 +0300):** K-1…K-5 sonuçları değişmedi;
kanıtlar maddelerin altında "971652cb7" diye işaretli. Satır numaraları aksi yazılmadıkça bu commit'te de geçerlidir.

1. **K-1 — Paket sha'sı, onay ve inceleme satırı.** `git show HEAD:execution/domains/supply-chain-execution/module-packs/MOD-0148-supplier-portal.md | tr -d '\r' | sha256sum`
   → `dab26a67…12e6`; raporun ilk satırına yaz. `approvals.tsv`'de bu yolun **son** satırı: 2. sütun `dab26a67…`, 3. sütun `approve` (bugün satır 101);
   `reviews.tsv`'de aynı sha için satır (bugün 392, **UYGUN**). Sha farklıysa ya da aynı yol için sonradan başka satır yazılmışsa **dur**.
   CT ölçümü: **karşılandı**. `python3 scripts/pack_approval.py check <paket> --ref origin/main` 170 sn'de bitmedi, durduruldu — **ölçülmedi**;
   satırlar elle okundu (WP-0147-DL3 K-2 ile aynı durum).
   **971652cb7:** sha `dab26a6728a0c219…d312e6` (670 satır); bu yolun satırları 3, 22, 101 — son satır 101 `approve`; `reviews.tsv:392` aynı sha.
   **Karşılandı.** `pack_approval.py` bugün koşulmadı — **ölçülmedi**.
2. **K-2 — Auth tarafı önce (P1, XMC-001).** İki anahtar Auth'un otomatik verme yollarının dışında olmalı:
   `services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/ExplicitGrantOnlyPermissions.cs:116` (`SupplierPortalRead`), `:122`
   (`SupplierPortalSubmit`), küme `:124-131`. `main`'e commit `264533f21` (MOD-0360-FU01 DL-2.0, AC-28) ile, PR #466 (merge `11633db7e`, 2026-12-01)
   üzerinden girdi; onay `approvals.tsv:112` (MOD-0360-FU01 r4, onaylayan Ali). CT ölçümü: **karşılandı**. Dalda doğrula (çıkış 0):
   `git merge-base --is-ancestor 11633db7e HEAD`.
   **971652cb7:** `11633db7e` (#466 DL-2.0), `264533f21` ve `bf76872fb` (#483 FU01 DL-1) `main`'in atası (`--is-ancestor` → 0); sabitler
   `ExplicitGrantOnlyPermissions.cs:116`, `:122`, küme `:130`. **Karşılandı.**
3. **K-3 — MOD-0360-FU01 DL-2 başlamadı.** P4, FU01 DL-2'den önce `main`'de olmalı (paket satır 132-133). CT ölçümü (`origin/main`): Auth'ta
   tedarikçi giriş kapısı (`/api/supplier-auth/*`) yok; `main`'deki FU01 işi DL-1 (PR #483, merge `bf76872fb`) ve DL-2.0'dır. **Karşılandı.**
   FU01 DL-2 bu WP'nin dalı `main`'e girmeden başlarsa **dur**, CT'ye yaz (sıra FF-2).
   **971652cb7:** `git grep supplier-auth origin/main -- services/Diten.AuthService/src` boş. **Karşılandı.**
4. **K-4 — Sahiplik ve sıra.** FF-1 (merkez devraldı) ve FF-2 madde (1) (P4 ilk iş) `main`'de. Paket §14 "tek yazıcı" (manifest ve kompozisyon
   satırı) MVP-6 CT'dir; FF-1 ile modül merkez CT'ye geçti — bu WP'yi veren CT, `Program.cs`'teki **tek satırı** bu iş için yetkilendirir
   (başka satır yok). **Karşılandı.** **2026-12-07 — CCC-70:** kod kuyruğunda P4 **3.** sıradadır (DL1-TG → 0181 DL-7 → P4); CT "başla"
   demeden kod yazılmaz (sıra kapısı).
5. **K-5 — Çakışma yok.** `origin/main`'de `S.Api/ModuleRegistration/` altında `ModuleCode = "supplier-portal"` veren sağlayıcı yok;
   `supplychain.supplier-portal.*` sabiti SupplyChain'de yok (`git grep -i "supplier-portal\|SupplierPortal" origin/main -- services/Diten.SupplyChainService`
   boş). Slug kaynağı: `execution/registries/module-id-registry.md:367` (`MOD-0148 | Supplier Portal | supplier-portal`). **Karşılandı.**
   Not: kayıt defteri satırının durum hücresi hâlâ `draft` / "NOT ready-for-dev" der; paket (`ready-for-dev`, onaylı) üstündür — defter
   düzeltmesi bu WP'nin işi değildir (S-4). **971652cb7:** `git grep -i "supplier-portal\|SupplierPortal" origin/main -- services/Diten.SupplyChainService`
   boş. **Karşılandı.**
6. **K-6 — Web: rol ekranı etiketleri ve grup adı (2026-12-07 kodda yeniden ölçüldü, `origin/main` `971652cb7`).**
   - **Fiiller (köprü kuralı):** yeni fiil **yok**. `read` ve `submit` köprüde (`frontend/Diten.Web/Views/Governance/RoleAssignments/_IndexL10n.cshtml:169`,
     `:199`), `ActionVerb_Read` / `ActionVerb_Submit` 7 `RoleAssignmentsIndex.{dil}.resx`'in hepsinde birer kez (sayıldı), `perm-label.js:54`
     `submit` ailesinde. → `_IndexL10n.cshtml`, `RoleAssignmentsIndex.*.resx`, `perm-label.js` **değişmez**.
   - **Satır adı:** anahtarın kaynağı (`supplier-portal`) manifestin `ModuleCode`'u ile aynı → `PermLabel.split` satır kodu `''` = satır grubun
     kendisidir; `Perm.Entity.*` gerekmez (`role-assignments-label-ledger.test.js:288-295`, `platform.tasks.read` örneği). Defter
     (`docs/roadmap/backlog/role-permission-label-ledger.md`) ve tavanı **değişmez**.
   - **Defterin anahtarları görmesi için koşul (yeni):** defter testi yalnız `new ModuleManifestPermission(` çağrılarını okur (`:166`; sabit
     `Class.Member` biçimi `:136-151` ile çözülür). Hedef türlü `new(…)` (`MrpManifestProvider.cs:18-24` deseni) okunmaz → anahtarlar ölçümden
     düşer, test boşa yeşil kalır. Bu yüzden §2.1 açık kurucu ister.
   - **Grup adı (CCC-9):** Rol İzinleri grup başlığı `ModuleLabel` katmanlarından gelir: katalog adı → **resx `Nav.Module.{KOD}`** → kiracı adı →
     `Perm.Module.{KOD}` (`frontend/Diten.Web/wwwroot/assets/js/Governance/RoleAssignments/module-label.js:46-52`); köprü `Nav.Module.*`'u önekle
     toplar (`_IndexL10n.cshtml:7-13`, `:40-44`). `Perm.Module.*` yalnız menü adı ile grup adı farklı olduğunda kullanılır (ADR-001 §2; bugün
     `tasks`) — burada menü yok, fark yok. **Aile: `SharedResource.{en,tr,fr,es,zh,ar,ru}.resx` → `Nav.Module.SUPPLIERPORTAL`** (bugün 0 dilde var).
     Ayrıca **zorunludur**: `frontend/Diten.Web.Tests/Navigation/NavManifestL10nGuardTests.cs:41-52` `services/**/*ManifestProvider.cs`'teki
     **her** modül için `Nav.Module.{KOD}`'u 7 dilde ister (boş, anahtar adının yankısı olmayan değer) — sağlayıcı eklenip resx eklenmezse
     Web.Tests kırmızı. Emsal sayfasız modüller: `Nav.Module.MRPREPLENISHMENT`, `Nav.Module.SAFETYSTOCKOPTIMIZATION` (`SharedResource.en.resx:1331-1332`, 7 dilde).
   - **Sayfasız sağlayıcı için guard girdisi (yeni, S-6):** aynı dosyanın `Every_manifest_provider_in_the_repo_is_parsed_and_yields_a_module_code_and_pages`
     testi (`:168-185`) sayfası olmayan sağlayıcıyı `PagelessUntil` (`:189-197`) girdisi yoksa **kırmızı** yapar. P4 `Pages: []` olduğundan
     `["supplier-portal"]` girdisi gerekir. Paylaşılan Web guard dosyasıdır → XMC-001 (emsal girdi "MOD-0180 … XMC-001 Beste 2026-11-13", `:191-193`).
     Not: MVP-1 hattında (`ee02dfe11`) bu dosyanın `PagelessUntil`'ı bir girdi fazladır (`THIRD-PARTY-LOGISTICS`, `:195`) — `main` → hat
     birleştirmesinde bu blokta çakışma beklenir [Ç]; birleştirmeyi yapan iki girdiyi de tutar.
   Geliştirici dilim başı ve sonunda Web.Tests + iki vitest'i koşar (§4.4); beklenmeyen kırmızıda **dur**, CT'ye yaz (XMC-001).
7. **K-7 — Kısa dal (AA-12, CCC-72).** Dal **CT tarafından** `origin/main`'den açılır; önerilen ad **`feature/sce/mod-0148-p4-catalog-manifest`** (S-2),
   taban **`971652cb7`** (2026-12-07 ölçümü) ya da CT'nin dalı açtığı andaki daha yeni `origin/main` commit'i. P4 MVP-1 hattının hiçbir değişikliğine
   bağlı değildir (dosyaları `main`'de bayt-eşit: `Program.cs`, `EnforcedPermissionDeclarationGuardTests.cs`, `CentralAuditDeclarationTests.cs`) →
   hattın ucundan **açılmaz**. Doğrula (çıkış 0): `git merge-base --is-ancestor bd5a2c851 HEAD`
   (onay satırı) ve K-2'deki komut. Dal ana checkout'un hat dalı (`feature/sce/mod-0173-inventory-ledger-valuation`) **değildir**; paket künyesindeki
   eski `feature/sce/mod-0148-supplier-portal` de kullanılmaz.
8. **K-8 — Ortam.** Ana checkout'ta derleme / test **yok** (Inventory 5067 oradan `dotnet watch` ile koşar). Derleme, test ve sabotaj **ayrık LF
   worktree**'de: `git -c core.autocrlf=false worktree add --detach <yol> <commit>`; kanıt `git ls-files --eol` örneğinde `w/lf` (CRLF kopyada
   DocsPathGuard ve sözleşme özetleri yanlış kırmızı verir). Bu iş MongoDB gerektirmez (T-0148-V1-CAT-01 saf birim testi); dilim sonu SupplyChain
   takımının **tamamı** koşulacağı için SupplyChain ortam tarifi WP-0184-DL3 §0 K-6'daki gibidir (sekiz değişken, tek üyeli replica set, port 27022+,
   yalnız loopback; 27017 kullanılmaz; `INVENTORY_TEST_MONGO` boş). Aynı anda tek test koşusu.
9. **K-9 — Dilim başı taban koşusu** (§4.4) koşulmadan kod yazılmaz; taban kırmızıları adıyla rapora, aynı gün `main`'de ölçülerek ayrılır.
10. **K-10 — Paketi oku (satır numaralarıyla, özet yetmez):** §0.0 tablo 41-58, "Still gates" 59-72, P1 81-93, P4 127-146; §5 Repo Scope (Phase B yol listesi)
    419-431; §14 507-525; §16 P4 571-573; CAT-01 290-294; §18 598-599; "Teslim dilimleri" 655-670. Kural: `.antigravity/rules/module-self-registration-standard.md`
    §2d (satır 85-97: `ApiPermissions`, kapsam tam `"Tenant"`, ilk itişte doğru olmalı — Auth kapsamı düşürmez). Emsal:
    `services/Diten.PlanningService/src/Diten.PlanningService.Api/ModuleRegistration/MrpManifestProvider.cs` (sayfasız manifest, `ApiPermissions`).

## 1. Kapsam

### 1.1 İzinli dosyalar (paket satır 135-138 ve 426-429 — başka yol yok)

| # | Dosya | Değişiklik |
|---|---|---|
| F1 | `S.Api/ModuleRegistration/SupplierPortalManifestProvider.cs` (yeni) | Tek sağlayıcı (§2.1) |
| F2 | `S.Infrastructure/Features/SupplierPortal/SupplierPortalPermissions.cs` (yeni) | İki `public const string` (§2.2); yer emsali `S.Infrastructure/Features/Carriers/CarrierPermissions.cs`, paket Phase B yolu `src/**/Features/SupplierPortal/**` |
| F3 | `S.Api/Program.cs` | **Tek satır** `builder.Services.AddSingleton<IModuleManifestProvider, SupplierPortalManifestProvider>();` — `:157` (Claims) satırından sonra, `if (demandSeed is not null)` bloğunun **dışında**, kısa gerekçe yorumuyla (MOD-0148 P4, sayfasız; K-4) |
| F4 | `T/SupplierPortal/SupplierPortalManifestProviderTests.cs` (yeni) | T-0148-V1-CAT-01 (§3) |
| F5 | `frontend/Diten.Web/Resources/SharedResource.{en,tr,fr,es,zh,ar,ru}.resx` | **CCC-9:** her dosyaya **tek** `<data name="Nav.Module.SUPPLIERPORTAL" xml:space="preserve">` satırı, var olan `Nav.Module.*` bloğuna (emsal `Nav.Module.SAFETYSTOCKOPTIMIZATION` satırının yanı, en `:1332`; dil dosyalarında satır no farklı — örn. zh `:1273`). Başka girdi değişmez (§2.4) |
| F6 | `frontend/Diten.Web.Tests/Navigation/NavManifestL10nGuardTests.cs` | **Yalnız S-6 onayıyla:** `PagelessUntil` sözlüğüne (`:189-197`) tek girdi `["supplier-portal"] = "MOD-0148 Supplier Portal v1 sayfasız: P4 yalnız iki ApiPermissions anahtarı (paket §0.0 P4, §14); ekran v1 kapsamında yok"` + üstünde kaynak yorumu (WP ve karar no). Başka satır değişmez |

Dosya adları öneridir; yer ve sayı bağlar. Ad değişirse rapora yazılır. F5 paket listesinde (satır 135-138, 426-429) yoktur: **CCC-9 sahip kararıyla
bilinçli dar genişletmedir** (BBB-3 emsali). F6 de paket listesinde yoktur; K-6'daki guard sağlayıcıyla birlikte onu zorunlu kılar → S-6.

**Değişmez (bağlayıcı):** controller, handler, rota, `[HasPermission]`, `.review` anahtarı (paket satır 138); öteki manifest sağlayıcıları;
`T/ModuleRegistration/EnforcedPermissionDeclarationGuardTests.cs` (bu adımda değişmesi gerekmez — §5 not); `T/CentralAudit/**`;
`services/Diten.AuthService/**` (P1 Auth'un işidir, K-2'de bitti); `services/Diten.Building.Blocks/**`; sözleşmeler (`docs/analysis/contracts/**`,
`supplier-performance.openapi.yaml`); `frontend/**` — **F5 ve F6 dışında** (özellikle `_IndexL10n.cshtml`, `RoleAssignmentsIndex.*.resx`,
`perm-label.js`, `module-label.js`, `docs/roadmap/backlog/role-permission-label-ledger.md`, `Perm.Module.*` / `Perm.Entity.*` girdileri; K-6);
`gateway/**`, `ocelot.json`; `.antigravity/**`; paket ve kayıt defteri.

**XMC-001:** başka modülün dosyasında (Carrier, Loads, Returns, Claims, S&OP, Capacity, Shipment, SupplierPerformance, Auth, Platform, Web) kırmızı
ya da değişiklik gerekirse **dur**, CT'ye yaz.

### 1.2 Kapsam dışı

DL-1 ve DL-2'nin bütün işi (uçlar, `actor_type` / `amr` / `binding_rev` denetimleri, depo, denetim kaydı); CAT-01'in ters yönü (DL-1'in ilk
`[HasPermission]` ucuyla gelir, paket satır 293-294); ekran ve 7 dil ekran metni (paket: v1'de ekran yok); rol şablonu / tohum (paket satır 520-521:
"No role seed for portal keys"); katalog kaydının canlı ölçümü (§4.3 — FU01 DL-2'nin ortamında); dev'e dağıtım.

## 2. Üretim kodu

### 2.1 Sağlayıcı (F1) — değerler

Paketin bağladığı değerler (satır 130-131, 290-292): `ModuleCode = "supplier-portal"`, `IsTenantAssignable = true`, `Pages` **boş**,
`ApiPermissions` = tam iki öğe, ikisinin de `Scope = "Tenant"`. Paketin bağlamadığı, emsalden alınan değerler (CT önerisi, SOFT metadata —
Platform bir kez tohumlar, sonra operatörün; `ModuleManifestDocument.cs` başlık yorumu):

| Alan | Değer | Kaynak |
|---|---|---|
| `ModuleName` | `SupplierPortal` | emsal deseni (PascalCase) |
| `DisplayName` | `Supplier Portal` | paket başlığı / kayıt defteri |
| `Domain` | `SupplyChainExecution` | SupplyChain sağlayıcılarının hepsi (`CarrierManagementManifestProvider.cs:16`) |
| `Service` | `DitenSupplyChainService` | aynı (`:17`) |
| `ModuleVersion` | `1.0.0` | aynı |
| `SortOrder` | `460` | SCE dizisi 390…450 (Shipment 390, Carrier 400, Loads 410, Returns 420, Claims 430, S&OP 440, Capacity 450); sonraki boş onluk |
| `Icon` | `bx-store` | öneri; SOFT |
| `IsBaseline` | `false` | kiracı ataması gerekir |
| `ApiPermissions[0]` | `new ModuleManifestPermission(SupplierPortalPermissions.Read, "Read supplier portal", Scope: "Tenant")` | §14; **açık kurucu** (K-6: defter testi `new(` görmez; emsal `SupplierOnboardingManifestProvider.cs:44-45`) |
| `ApiPermissions[1]` | `new ModuleManifestPermission(SupplierPortalPermissions.Submit, "Submit on supplier portal", Scope: "Tenant")` | §14; aynı |
| `ModuleCode` yazımı | **düz metin** `ModuleCode: "supplier-portal"` (başka sınıfın sabiti değil) | Web guard'ı ayrıştırıcısı yalnız düz metni ya da aynı dosyadaki `const string … = "…"`'yi çözer (`NavManifestL10nGuardTests.cs:294-300`, `:361-375`) |

Sağlayıcı anahtarları **F2 sabitlerinden** okur (ayrı özel metin yok; Carrier'daki kayma riskini burada baştan kapatır). Sınıf yorumu: MOD-0148 P4,
§2d istisnası (paket satır 138-141: anahtarlar §14'te tanımlı, DL-1'den itibaren uygulanır; P4 sırasında hiçbir controller uygulamaz), K-2 (Auth
önce), kapsamın ilk itişte doğru olması gerektiği.

### 2.2 Sabitler (F2)

`SupplierPortalPermissions.Read = "supplychain.supplier-portal.read"`, `SupplierPortalPermissions.Submit = "supplychain.supplier-portal.submit"`.
**Yalnız bu iki sabit** — `.review` yok (paket satır 138, 291). Metin Auth'taki karşılıklarıyla (`ExplicitGrantOnlyPermissions.cs:116`, `:122`) bayt
bayt aynıdır; bu eşitlik testte ölçülür (§3 CAT-01 (f)), çünkü fark olursa Auth'un otomatik verme yasağı yeni anahtarı kapsamaz.

### 2.3 Kayıt (F3)

Tek `AddSingleton` satırı; `ModuleRegistrationHostedService` (`Program.cs:165`) kayıtlı her sağlayıcıyı Platform'a iter (best-effort; boş yapılandırmada
uyarı yazar ve döner). Sayfa olmadığı için "ölü gezinme" kuralı (`Program.cs:158-159` yorumu) bu sağlayıcıya uygulanmaz; satır `demandSeed`
koşulunun **dışında** durur. `ComposedFeatureControllerFilter` (`Program.cs:233-270`) controller süzer; SupplierPortal'da controller olmadığı için
etkisi yoktur.

### 2.4 Grup adı — 7 dil (F5, CCC-9)

Tek anahtar `Nav.Module.SUPPLIERPORTAL`, 7 dilde birlikte; bir dil eksikse iş bitmemiştir (Çekirdek 4). Değer önerisi (son metni l10n kuralı ve
sahip belirler; `l10n-agent` ile yazılabilir): en "Supplier Portal", tr "Tedarikçi Portalı", fr "Portail fournisseurs", es "Portal de proveedores",
zh "供应商门户", ar "بوابة الموردين", ru "Портал поставщиков". İngilizceyle aynı bırakılmış değer olmaz (en dışında); değer anahtar adını
yankılamaz (`NavManifestL10nGuardTests.cs:143-155`, "MISSING" / "ECHOES THE KEY"). XML kaçışı ve dosyanın satır sonu biçimi korunur (dosya başına bir satır,
`git diff --stat` her resx'te `+1`). Aynı anahtar ikinci kez eklenmez (yinelenen satır taraması §4.4).

## 3. Test — T-0148-V1-CAT-01 (F4; MongoDB gerekmez)

Her madde kendi `[Fact]`'i; yorum `// CAT-01 (x)`. Sabitler **yansıtmayla** okunur (`SupplierPortalPermissions`'ın `public const string` alanları).

| # | Önerilen ad | İddia |
|---|---|---|
| (a) | `Cat01a_Identity_is_supplier_portal_tenant_assignable_with_no_pages` | `ModuleCode = "supplier-portal"`, `IsTenantAssignable = true`, `IsBaseline = false`, `Pages` boş (paket satır 290-292) |
| (b) | `Cat01b_ApiPermissions_are_exactly_read_and_submit` | `ApiPermissions` null değil; anahtar kümesi = `{ supplychain.supplier-portal.read, supplychain.supplier-portal.submit }` (sıra bağımsız, ordinal), sayı 2, yinelenen yok |
| (c) | `Cat01c_Every_ApiPermission_scope_is_Tenant` | her öğenin `Scope`'u ordinal olarak tam `"Tenant"` (§2d: başka değer atlanır ya da yanlış kapsamla kalıcı olur) |
| (d) | `Cat01d_No_review_key` | hiçbir anahtar `.review` ile bitmez; yansıyan sabitlerde de yok |
| (e) | `Cat01e_Reflected_constants_equal_declared_keys` | yansıyan sabit sayısı 2; sabit kümesi = (b) kümesi (iki yön) |
| (f) | `Cat01f_Keys_match_Auth_explicit_grant_only_spelling` | (b)'deki iki metin, Auth kaynak dosyasındaki `SupplierPortalRead` / `SupplierPortalSubmit` değerleriyle ordinal eşit — dosya **metin olarak** okunur (repo kökünden göreli yol; derleme bağımlılığı eklenmez; emsal `T/CentralAudit/CentralAuditDeclarationTests.cs:36`, `:111` `RepositoryRoot()` deseni) |
| (g) | `Cat01g_Provider_is_composed_once` | gerçek `Program.cs` host'unda `IModuleManifestProvider` kayıtları arasında **tam bir** `SupplierPortalManifestProvider`. Host, var olan kompozisyon guard'ının fikstürüyle kurulur (`T/CompositionRootGuardTests.cs:39` `IClassFixture<CompositionRootGuardTests.Host>`, aynı koleksiyon `:33`; emsal iddia `:104-109`); değişken `SUPPLYCHAIN_COMPOSITION_GUARD_MONGO_URI` (`:41`; boşsa guard **kırmızıdır**, atlanmaz — `:28`). Yeni ortam değişkeni eklenmez |

(g) fikstürü yeniden kullanmak için `CompositionRootGuardTests.cs`'i değiştirmek gerekirse (ör. `Host` erişilebilir değilse) **dur**, CT'ye yaz (F4 dışında dosya yok).

## 4. Sabotaj ve ölçüm

### 4.1 Sabotajlar (hepsi **üretim koduna**; ayrık worktree; commit'e girmez)

Her biri: değişiklik → kırmızı test adı + çıktı özeti → **bayt-eşit geri al** (dosyanın LF sha256'sı önce = sonra) → yeşil; `git status` temiz.
Testin kendi kopyasını bozmak sabotaj sayılmaz (Çekirdek 10).

| # | Üretim dosyası | Geçici değişiklik | Kırmızı olması gereken |
|---|---|---|---|
| CAT-S1 | F1 | `ApiPermissions`'tan `.submit` öğesi çıkarılır (paket satır 292) | (b), (e) |
| CAT-S2 | F1 | `.read` öğesinin kapsamı `"PlatformAdmin"` (paket satır 292) | (c) |
| CAT-S3 | F2 + F1 | üçüncü sabit `Review = "supplychain.supplier-portal.review"` ve manifeste eklenir | (b), (d), (e) |
| CAT-S4 | F1 | `ModuleCode = "supplier-portals"` | (a) |
| CAT-S5 | F1 | bir sayfa eklenir (`/SupplyChain/SupplierPortal`) | (a) |
| CAT-S6 | F2 | `Submit` metni `supplychain.supplier-portal.send` | (f) (ve (b)) |
| CAT-S7 | F3 | `AddSingleton` satırı kaldırılır | (g) |
| CAT-S8 | F5 (`ar`) | `Nav.Module.SUPPLIERPORTAL` satırı silinir | Web.Tests `Every_manifest_module_has_a_Nav_Module_key_in_all_seven_languages` ("ar: MISSING") |
| CAT-S9 | F5 (`tr`) | değer `Nav.Module.SUPPLIERPORTAL` (anahtarın yankısı) | aynı test ("ECHOES THE KEY") |
| CAT-S10 | F1 | `ApiPermissions[1]` `.submit` → `supplychain.supplier-portal.approve` (defterde/köprüde olmayan fiil) | vitest `role-assignments-label-ledger` "every verb … said in seven languages or named in the ledger" — **ön koşul:** `approve` köprüde varsa (`_IndexL10n.cshtml`) kırmızı çıkmaz; geliştirici köprüde **olmayan** bir fiil seçer ve adını rapora yazar. Amaç: defterin P4 anahtarlarını gerçekten okuduğunun kanıtı (K-6 açık kurucu) |

Beklenen yan kırmızılar (bilgi, rapora adıyla): CAT-S5 `role-assignments-label-ledger` vitest'ini kırmızı yapabilir (yeni sayfa satırı) ve
`A_pageless_exception_expires_the_moment_its_manifest_declares_a_page` (F6 girdisi süresi doldu) kırmızı olur; bunlar hedef testin kırmızısının
yerine geçmez. CAT-S10 (b), (e), (f)'yi de kırmızı yapar.

### 4.2 AC → kanıt (paket §16 P4, §0.0 CAT-01)

| Ölçüt | Kanıt |
|---|---|
| Manifest tam iki anahtar, kapsam `Tenant`, `.review` yok, kimlik değerleri | (a)…(e) yeşil; CAT-S1…CAT-S5 |
| Auth yasağı aynı anahtarları kapsar | (f) yeşil; CAT-S6; K-2 |
| Kompozisyonda tek kayıt | (g) yeşil; CAT-S7 |
| `main`'de, CT-APR-01'den sonra, FU01 DL-2'den önce | K-1, K-3; push / PR / birleştirme anı (S-3) |
| Katalog kaydı: iki anahtar `Tenant`, otomatik verme yok | §4.3 — bu WP'nin kod kabulünü bekletmez; FU01 DL-2'nin kapısıdır |
| Rol İzinleri grup adı 7 dilde (CCC-9) | `NavManifestL10nGuardTests` (iki test) yeşil; CAT-S8, CAT-S9; `resx-check` (kiracı, 7 dil) raporu |
| Rol ekranı fiil / satır adı | `role-assignments-label-ledger` + `role-assignments-module-label` vitest yeşil, defter tavanı aynı; CAT-S10 |

### 4.3 Katalog kaydı (paket satır 141-142: "a record from the environment where MOD-0360-FU01 DL-2 measures the catalog")

P4 kodu `main`'e girip dev ortamı çalıştıktan sonra, FU01 DL-2'nin ölçtüğü ortamda: Auth kataloğunda iki anahtar, kapsam `Tenant`, modül
`supplier-portal`; Admin / Viewer şablonu ve SuperAdmin tam katalog yolunda **yok**. Kaydı CT (ya da FU01 DL-2 yürütücüsü) yazar; yer
`docs/records/audits/<yyyy-aa>/mod0148-p4-catalog-<tarih>.md` (CT önerisi, `docs-organization`). Geliştirici filo başlatmaz.

### 4.4 Ölçüm komutları (filtresiz; en fazla 2 tam koşu: dilim başı + dilim sonu)

- **SupplyChain:** `dotnet test services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests` (`~filter` yok; K-8 ortamı; çıktı dosyaya,
  boruya verilmez). Sabotaj koşuları hedef test adıyla süzülebilir; kabul koşusu filtresizdir.
- **Web (K-6):** `frontend/Diten.Web` içinde `npx vitest run tests/role-assignments-label-ledger.test.js tests/role-assignments-module-label.test.js`
  dilim başı ve sonu — yeşil. `dotnet test frontend/Diten.Web.Tests` (**filtresiz**; F5 / F6 nedeniyle artık zorunlu) dilim başı ve sonu.
- **resx:** `resx-check` (kiracı bağlamı, 7 dil) raporu teslim kaydına; yinelenen anahtar taraması: her `SharedResource.{dil}.resx`'te
  `Nav.Module.SUPPLIERPORTAL` tam **1** kez (MVP-1 hattı dersi `d5b8c80ce`: birleştirme sessizce satır yineleyebilir).
- **Mimari:** `dotnet test tests/architecture/TenantArchitecture.ArchitectureTests` — dilim başı ve sonu sayıları; yeni kırmızı yok.
- **Kapsam kanıtı:** `git diff --name-only <taban>..<dilim-sonu>` yalnız F1…F6 (F6 yalnız S-6 onayıyla); resx'lerde `--stat` her dosyada `+1`; `git diff <taban>..<dilim-sonu> -- S.Api/Program.cs` tek eklenen
  satır (+ yorum).

## 5. Kurallar

- **Kiracı (Çekirdek 2):** bu adım veri okumaz / yazmaz. Kapsam `Tenant` (kiracıya atanabilir anahtar); `PlatformAdmin` yasak.
- **Yetki (Çekirdek 3):** uç yok. `EnforcedPermissionDeclarationGuardTests.Declared()` yalnız `Pages`'i okur (`:127-130`); `ApiPermissions` onun
  gözünde yoktur. P4'te uygulanan anahtar olmadığından guard yeşil kalır. **Not (DL-1 için, bu WP'de değişmez):** DL-1'in ilk `[HasPermission]` ucu
  `supplier-portal` alanında "enforced but undeclared" kırmızısı verir; DL-1 iş notu guard'ın `ApiPermissions`'ı da okumasını kapsamına almalı (CT notu).
- **Dil (Çekirdek 4):** tek yeni kullanıcı metni Rol İzinleri grup adıdır: `Nav.Module.SUPPLIERPORTAL`, 7 dilde (F5, §2.4, CCC-9). `DisplayName`
  ve izin görünen adları katalog verisidir (SOFT metadata).
- **Korunan yollar (Çekirdek 6):** `.antigravity/**`, `ocelot.json`, `_Layout.cshtml`, Archive, `services/Diten.Building.Blocks/**` dokunulmaz.
- **Git (GIT-002):** `main`'e commit / push yok; stage **yalnız açık dosya yoluyla**; hook / imza atlanmaz; yıkıcı komut yok. Yerel commit serbest,
  ileti `feat(sce): MOD-0148 P4 — …`. **Push ve PR yok** — Beste'nin açık onayıyla, öncesinde `origin/main` birleştirmesi (merge commit) ve K-1 / K-2 /
  K-3 yeniden ölçümü. Anahtarlar itildikten sonra kalıcıdır (Auth silmez, kapsam düşürmez — paket satır 144-146): push öncesi (b) ve (c) son kez okunur.
- **Commit sırası (öneri):** (1) F2 + F1 + F4 — sağlayıcı, sabitler, test; (2) F3 — kompozisyon satırı + (g); (3) F5 — 7 resx (CCC-9);
  (4) F6 — guard girdisi (yalnız S-6 onayıyla). Her commit derlenir; (1)'den (4)'e kadar Web.Tests kırmızısı beklenir, (4)'ten sonra yeşil.

## 6. Açık sorular

| # | Soru | Sahip | Durum / öneri |
|---|---|---|---|
| S-1 | Rol İzinleri ekranında `supplier-portal` grubunun adı: SharedResource'ta `Nav.Module.SUPPLIERPORTAL` yok (sayfasız emsaller `Nav.Module.MRPREPLENISHMENT`, `Nav.Module.SAFETYSTOCKOPTIMIZATION` var). Eklenmezse grup başlığı her dilde kodun insanlaştırılmış hali ("Supplier Portal") görünür; test kırmızısı olmaz (`role-assignments-module-label.test.js` bunu bekler) ama Türkçe ekranda İngilizce kalır (Çekirdek 4). Paketin P4 listesi resx'i saymaz | Beste | **KAPANDI — CCC-9 (2026-12-07):** "7 dil satırı bu işe eklenir (BBB-3 emsali, dar kapsam genişletme)". Aile kodda ölçüldü: `Nav.Module.SUPPLIERPORTAL` (K-6) → F5, §2.4. Ek bulgu: aynı anahtar Web guard'ı için de zorunludur (K-6); "test kırmızısı olmaz" cümlesi yalnız `role-assignments-module-label.test.js` için doğruydu |
| S-2 | Dal adı `feature/sce/mod-0148-p4-catalog-manifest`, taban `origin/main` (2026-12-07: `971652cb7`) | CT | öneri (AA-12 + CCC-72); CT dalı açınca kesinleşir |
| S-6 | **Web guard girdisi (F6, XMC-001):** sayfasız `supplier-portal` sağlayıcısı `NavManifestL10nGuardTests.Every_manifest_provider_in_the_repo_is_parsed_and_yields_a_module_code_and_pages`'i `PagelessUntil["supplier-portal"]` girdisi olmadan kırmızı yapar (K-6). Paylaşılan Web test dosyası; paket listesinde yok; CCC-9 yalnız resx satırını adlandırır | Beste | **KAPANDI — evet (CCC-77, Beste 2026-12-07):** tek girdi + kaynak yorumu; F6 serbest. Eski metin: CT önerisi: **evet**, tek girdi + kaynak yorumu (MOD-0180 / MOD-0189 / MOD-0191 emsalleri aynı dosyada; MOD-0180'inki "XMC-001 Beste 2026-11-13"). Girdinin metni "v1 sayfasız" der; MOD-0148 ileride ekran getirirse guard girdinin silinmesini kendisi ister (`A_pageless_exception_expires…`). Karar gelene dek F1-F5 commit'leri sürer; **F6 ve push yapılmaz** |
| S-3 | Push / PR: AA-12 kısa dalı için push izni, PR'ı kim açar, birleştirme kimde (merge commit). Paket P4'ün FU01 DL-2'den **önce** `main`'de olmasını ister | Beste; birleştiren Ali (GMG-ERP) | **TBD** — CT önerisi: RR-3 deseni (yazar açar, Ali birleştirir); FU01 DL-2 iş notu "P4 `main`'de" kapısını taşır |
| S-4 | `execution/registries/module-id-registry.md:367` MOD-0148 satırı `draft` / "NOT ready-for-dev" diyor; paket `ready-for-dev` ve onaylı | CT | bu WP'yi bekletmez; defter düzeltmesi ayrı CT kayıt işi |
| S-5 | Paket künyesindeki `owner`, `status_note` ve §14 "single writer = MVP-6 CT" metni FF-1'den önceki durumu anlatır | CT | FF-1: bir sonraki paket revizyonunda; sha değişeceği için ayrı onay ister. Bu WP K-4'te yorumu yazdı |

## 7. Teslim raporu (bu sırayla)

1. Paket sha256 (K-1), onay satırı (satır no + sha), inceleme satırı; `<taban>` ve iki `merge-base --is-ancestor` çıktısı (K-2, K-7); dal adı.
2. K-3 yeniden ölçümü (FU01 DL-2 başladı mı).
3. Ortam: worktree yolları ve LF kanıtı; SupplyChain değişkenlerinin adları (değer değil).
4. Commit listesi (SHA + ileti) ve `git diff --stat <taban>..<dilim-sonu>`.
5. Takım sayıları dilim başı / sonu: SupplyChain, mimari, label-ledger vitest (geçen / kalan / atlanan); kırmızılar adıyla; taban kırmızılarının `main` ölçümü.
6. CAT-01 (a)…(g) — test adı + sonuç, ayrı satırlar.
7. Sabotaj tablosu CAT-S1…CAT-S7: dosya, değişiklik, kırmızı test adı + çıktı özeti, yan kırmızılar, geri alma sha256 (önce = sonra), geri yeşil.
8. Sağlayıcının son değerleri (§2.1 tablosu, uygulanan haliyle).
8a. F5: 7 dilin son değerleri; `resx-check` raporu; yinelenen anahtar taraması; Web.Tests ve iki vitest başta / sonda; F6 (S-6 onayının kaynağıyla).
9. XMC-001 bulguları; açık noktalar ve CT'ye sorular.

## 8. Kural haritası (AGENTS.md §6.1)

- **Daima:** `multi-tenancy`, `security-jwt`, `git-safety`, `code-style`, `docs-organization`, `cross-module-change-consent`.
- **Kayıt / izin:** `module-self-registration-standard` (§2d), `permission-key-standard`.
- **Test / kanıt:** `status-reporting-and-evidence`, `dev-runbook`.

Dosyalar `.antigravity/rules/<ad>.md`; okumak serbest, yazmak yasak.

- **Dil:** `localization-standard` (kiracı modülü, 7 dil); `resx-check` becerisi.

**Tahmini boyut:** 4 dosya (2 yeni üretim, 1 satır kompozisyon, 1 yeni test) + 7 resx'te birer satır + (S-6 ile) guard'da bir girdi; ~60 satır
üretim + ~120 satır test; yarım gün + Web.Tests / vitest koşuları (~1-2 saat).
