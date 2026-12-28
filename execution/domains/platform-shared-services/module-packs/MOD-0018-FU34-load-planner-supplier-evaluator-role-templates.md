---
id: MOD-0018-FU34
name: Load Planner and Supplier Evaluator Role Templates
domain: platform-shared-services
service: Diten.AuthService
shell: none
golden_reference: none
entity_base: EntityBase
status: ready-for-dev
owner: auth-owner
branch: chore/ct/auth-ct-01
started: 2026-12-17
target: 2026-12-31
form_field_count: 0
parent: MOD-0018
consumer_module: [MOD-0185, MOD-0147]
---

# MOD-0018-FU34 — Load Planner and Supplier Evaluator Role Templates

> **Rev 1.1 — ONAY YOK — KOD İZNİ YOK.** Rev 1.1, ilk sürümün (sha256 `1390b741…`, commit `13e8e5b72`) bağımsız incelemesinin
> (`docs/records/reviews/MOD-0018-FU34/2026-12-17-1390b741.md`, KOŞULLU) beş bulgusunu kapatır (revizyon notu rev 1.1). İlk sürüm hiç
> onaylanmadı; rev 1.1 de onaysızdır ve yeni bir dar bağımsız kontrol (CT-APR-02) ister.
> Künye `ready-for-dev` yazıldı, çünkü onay aracı `status: draft` künyeli sürüme yazılan onay
> satırının kodu yetkilendirmediğini söyler (S-49, `DRAFT_WARNING` `scripts/pack_approval.py:1580`, `:1610`); onaydan sonra künye değişirse
> sha256 değişir ve onay düşer. Bu sürüm hiçbir kodu yetkilendirmez. Kod için dördü de gerekir:
> 1. bağımsız inceleme (CT-APR-02; yazandan ayrı, ipucusuz, salt okunur oturum) ve `execution/approvals/reviews.tsv` satırı, açık ENGEL yok;
> 2. sahibin (MOD-0018 sahibi) bu sürüme «onayla» sözü;
> 3. bu sürümün sha256'sına bağlı CT-APR-01 onay satırı (`execution/approvals/approvals.tsv`; yüksek risk: yetki, kiracı verisi, yeni sistem rolü);
> 4. dilimin kendi kapısı ("Açık kararlar" ilk tablosu).
>
> **Kayıt satırı (registry) ayrı sözdür.** `execution/registries/module-id-registry.md`'de `MOD-0018-FU34` satırı yoktur
> (`grep -n "MOD-0018-FU34" execution/registries/module-id-registry.md` → 0, HEAD `afc45e445`). Satır bu paketin onayıyla açılmaz; açık
> karar K-5'tir. «Onayla» sözü K-5'i kapsamaz.
>
> **Kapsamın dayanağı.** `docs/records/decisions/2026-12/mod-0018-fu34-decisions-01.md` karar 1 (12-17 listesi satır 11, CT · Destek'in
> aktardığı «Hepsi önerin gibi»): `LoadPlanner` ("Yük planlama") ve `SupplierEvaluator` ("Tedarikçi değerlendirme") tek Auth paketinde,
> iki bölüm; Yük planlama hemen, Tedarikçi değerlendirme MOD-0147 DL-3 izinleri manifestte bildirince. İçerik ve kurallar
> `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-08.md` YY-1 (rol kodu, üç anahtar, "kiracı modülü alınca uygulanır,
> var olan kiracıları Auth kulesi ölçer"), YY-2 (şablon yalnız modülün kendi izinlerini verir), YY-4 ve YY-7 (iki şablon onaylı;
> sıra önce `LoadPlanner`, sonra `SupplierEvaluator`; ikisi de Auth'taki mevcut iki işten sonra; ön koşul MOD-0147 DL-3). Tedarikçi
> değerlendirme anahtar kümesi MOD-0147 tarafında ZZ-5'tir (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-09.md:19`); Auth
> sahibinin teyidi K-3'tür. Bu kayıtlar kod, push, PR ya da kayıt satırı izni değildir.
>
> **DCP-002 kimlik notu.** 2026-12-17, HEAD `afc45e445`:
> `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0018-FU34 --name "Load Planner and Supplier Evaluator Role Templates" --parent MOD-0018`
> → `OK  MOD-0018-FU34: proven against Blueprint/registry.` (çıkış 0). Keşif: `docs/records/audits/2026-12/mod-0018-fu34/DISCOVERY.txt`
> (çıkış 3; mükerrer iş yok; MOD-0147 izinlerin kaynak modülüdür; görev bulguları Q354 ve Q477'ye tutum Implementation Notes'ta).
>
> **Golden Reference kararı.** İkisi de değil. Arka uç yetki işidir; ön yüzde yalnız iki yeni sistem rolünün adı ve açıklaması
> köprüsü eklenir. Yeni sayfa, DataTable, form ya da rota yok: `shell: none`, `golden_reference: none`, `form_field_count: 0`
> bilinçlidir (FU20 / FU30 / FU31 / FU32 deseni); `data_mode` yazılmadı, yeni liste ekranı yok. Dokunulan kayıtlar mevcut `Role`,
> `RolePermission` ve `AuthAuditLog`'dur.
>
> **Ölçüm tabanı.** Çalışma ağacı HEAD `afc45e445` (dal `chore/ct/auth-ct-01`); main `b33340d11`. `git diff --stat b33340d11 HEAD --
> services frontend gateway .github scripts` → boş: kod main ile aynıdır. Satır atıfları (ek yok) HEAD `afc45e445`'tendir; her
> dosya `git grep` / `sed -n` ile açılıp ölçüldü. Yokluk iddiaları (`RoleGrantProfile`, `LoadPlanner`, `SupplierEvaluator`) servis ve
> ön yüz ağacının tamamında `git grep -n -w` ile ölçüldü → 0 eşleşme. **Rev 1.1:** çalışma ağacı HEAD `27eea69e0`;
> `git diff --stat b33340d11 HEAD -- services frontend gateway scripts` → boş. Rev 1.1'in eklediği ve düzelttiği kod atıfları bu
> HEAD'de `git grep -n` / `sed -n` ile yeniden ölçüldü; inceleme kaydındaki `:282-290`, `:299-320` ve `:301-303` atıfları HEAD'de
> sırasıyla `:276-286`, `:291-313` ve `:291-293`'tür (aşağıda ölçülen satırlar kullanıldı).
>
> **`target: 2026-12-31`** yalnız DL-1 içindir ve CT önerisidir (K-6). DL-2'nin tarihi MOD-0147 DL-3'ün main'e girişine, DL-3'ün tarihi
> DL-1'e ve MOD-0018-FU32 DL-1'e bağlıdır. `branch` alanı paket metninin dalıdır; kod dalı dilimde açılır (öneri
> `feature/pss/mod-0018-fu34-role-templates`).

## Module Summary

İki tüketici modülün Auth'a bıraktığı hazır rol şablonunu, FU31'in hakla açılan rol yöntemiyle kapatır:

| Bölüm | Rol kodu (`Role.Name`) | Modül kodu (manifest `ModuleCode`) | Anahtarlar | Anahtar bugün kodda | Manifestte bildirilmiş mi |
|---|---|---|---|---|---|
| Yük planlama (DL-1) | `LoadPlanner` | `routing-load-planning` (`RoutingLoadPlanningManifestProvider.cs:18`) | `supplychain.loads.read`, `.create`, `.transition` (YY-1) | Var: `LoadPermissions.cs:4-6` | **Evet**: sayfa `:32`, `CREATE` `:39`, `CHANGE_STATUS` `:40`; `IsTenantAssignable: true` `:24` |
| Tedarikçi değerlendirme (DL-2) | `SupplierEvaluator` | `supplier-performance-risk` (`SupplyChainCentralAudit.cs:29`; guard girdisi `EnforcedPermissionDeclarationGuardTests.cs:34`) | `supplychain.supplier-performance.read`, `.evaluate`, `.publish` (ZZ-5; K-3) | Var, yalnız sabit: `SupplierPerformancePermissions.cs:6-8` | **Hayır**: hiçbir sağlayıcı bildirmiyor; MOD-0147 DL-3 (EN-1) bildirir |

**Davranış (iki rol için aynı).** Kiracı modülün hakkını aldığında (Platform'un kesin hak okuması) Auth, kiracıda `IsSystem = true`
rolü yoksa yaratır ve role "şablon ∩ modülün bildirdiği anahtarlar"ı `GrantSource = Module`, `SourceModuleCode = <modül kodu>` ile
verir. Hak düşünce bu satırlar silinir, rol durur. Aynı adlı sistem dışı (kiracının kendi yarattığı) rol varsa ona dokunulmaz ve bir kez
`role_provisioning_skipped` yazılır. Rol hiçbir kullanıcıya kendiliğinden atanmaz; kiracı yöneticisi rol ekranlarından atar.
Admin ve Viewer bugünkü genel kuralla aynı anahtarları alır (Admin bildirilenlerin tamamı, Viewer `read` eylemliler eksi
`ViewerAutoGrantExcludedPermissions`; K-2).

**Yöntem (K-1, CT önerisi (b)).** MOD-0018-FU32 aynı işi sayım ve geri çağırma rolleri için "ayrı kopya düzenek" olarak
tasarladı (`RoleGrantProfile` + `RoleGrantProfileSync`, FU32 Repo Scope DL-3; K-14 (b), FU32 kayıt 19 karar 21); bu düzenek bugün kodda
yok. **Sabitlenen sözleşme (rev 1.1, F-1):** FU32 **rev 5.2**, sha256
`d53a023e3db6c9312c4468519cc4e10e6a1ec9e92e2f72132c939dc91c521117`, commit `7d0b6505f`; onaysız (rev 4.2 onayı onu kapsamaz), son dar
kontrolü UYGUN (`docs/records/reviews/MOD-0018-FU32/2026-12-17-d53a023e.md`), sahibe onay kartı gitti. Bu paketteki her "FU32 sözleşmesi"
ve "FU32 Repo Scope DL-3" atfı bu sürümün metnidir; FU32'nin sonraki bir sürümü DL-3 sözleşmesini değiştirirse bu paket dar revizyonla
yeniden sabitlenir. Bu paket o sözleşmeyi aynen kullanır: iki şablon, düzeneğin iki **örneğidir** (profil dosyası başına bir modül kodu, bir rol).
K-1 (b) seçilirse düzeneği DL-1 yazar ve FU32 DL-3 yalnız kendi profillerini ekler; K-1 (a) seçilirse DL-1 FU32 DL-3'ün main'e girmesini
bekler. FU31 kodu ve dosyaları her iki seçenekte de değişmez.

**Kullanıcı.** Kiracı yöneticisi, Routing & Load Planning (ya da Supplier Performance & Risk) modülü açık olan kiracıda rol ekranlarında
"Yük planlama" ("Tedarikçi değerlendirme") rolünü kendi dilinde, açıklamasıyla görür ve kişilere verir. Rol yalnız modülün kendi
anahtarlarını taşır (YY-2): `supplychain.carriers.read`, `supplychain.shipments.read`, `procurement.suppliers.read`,
`mdm.legal-entities.read` ve `auth.users.lookup` şablona girmez; gerekiyorsa yönetici elle atar.

## Ownership and Boundaries

**Kapsam içi (MOD-0018 sahibi yazar ve kabul eder):**

- İki hakla açılan rol profili (`routing-load-planning` → `LoadPlanner`; `supplier-performance-risk` → `SupplierEvaluator`): tanımlayıcı
  denetimi, katalog tanımı denetimi, rol yaratma, aynı adlı sistem dışı rolün atlanması, hak düşüşünde geri alma, denetim satırları.
- K-1 (b) seçilirse: FU32'nin tanımladığı kopya düzenek (`RoleGrantProfile.cs`, `RoleGrantProfileSync.cs`) FU32 Repo Scope DL-3'teki
  sözleşmeyle, ilk örneği `LoadPlanner` olarak.
- Eşitleme servisinin paylaşılan dağıtım yerlerine iki profil dalı (FU31 dalı yerinde ve aynen kalır).
- İki rolün `SharedResource` görünen adı ve açıklaması (7 dil) ve üç rol ekranı köprüsündeki girişleri.
- K-4 (b) seçilirse: var olan kiracılar için koşucu dalları (DL-3).

**Kaynak modül sahiplerinin (değişmez, bu paket dokunmaz):**

- Anahtar beyanları ve manifestler: MOD-0185 (`LoadPermissions.cs`, `RoutingLoadPlanningManifestProvider.cs`), MOD-0147
  (`SupplierPerformancePermissions.cs`, DL-3'ün yeni `SupplierPerformanceManifestProvider`'ı). Bu paket SupplyChainService'e yazmaz.
- Varsayılan rol şablonu (`DefaultRolePermissionTemplate.cs`) değişmez (Q477; K-2 (a)).
- Gateway (`gateway/Diten.ApiGateway/ocelot.json`) yalnız `integration-agent`'ındır; bu paket rota istemez.
- FU31 dosyaları ve FU31 depo bölümü (`EntitlementPermissionSyncService.cs:1024-1589`) donuktur.
- FU32'nin dosyaları: FU32 DL-1 koşucusu (K-4 (b) dalları hariç) ve FU32'nin sayım / geri çağırma profilleri.

## Owned Objects

| Nesne | Yer | Not |
|---|---|---|
| `RoutingLoadPlanningEntitlementGrantProfile` (yeni, saf statik) | Auth `Application/Common/Services` | `ModuleCode = "routing-load-planning"`, bilinen küme 3 anahtar, rol `LoadPlanner`, denetim öneki `fu34-lp`, kaynak `fu34-routing-load-planning-sync` |
| `SupplierPerformanceEntitlementGrantProfile` (yeni, saf statik; DL-2) | Auth `Application/Common/Services` | `ModuleCode = "supplier-performance-risk"`, bilinen küme 3 anahtar, rol `SupplierEvaluator`, denetim öneki `fu34-se`, kaynak `fu34-supplier-performance-sync` |
| `RoleGrantProfile`, `RoleGrantTemplate`, `RoleGrantProfileAuditIds`, `RoleGrantProfileSync` (K-1 (b): DL-1 yazar; (a): FU32 DL-3'ten gelir) | Auth `Application/Common/Services` | Sözleşme FU32 Repo Scope DL-3'tür; bu paket onu değiştirmez |
| Sistem rolleri `LoadPlanner`, `SupplierEvaluator` (kiracı başına, çalışma anında) | Mongo `roles` | Yalnız hak verme yolunda yaratılır (`CreateSystemRoleIfMissingAsync`) |
| `RolePermission` satırları (`GrantSource = Module`) | Mongo `rolePermissions` | Kaynak modül kodu profil kodudur |
| Denetim satırları | Mongo `authAuditLogs` + Platform merkezi günlük (en iyi çaba) | Audited Events |

**Yazma komutu yok.** Yeni CQRS komutu, işleyici, uç ya da ekran yoktur. Yazma, hak eşitlemesinin sistem yolundadır.

## Entity Fields

Yeni varlık ya da alan yok. Kullanılan alanlar: `Role` (`Name`, `DisplayName`, `Description`, `IsSystem`, `TenantId`),
`RolePermission` (`RoleId`, `PermissionId`, `TenantId`, `GrantSource`, `SourceModuleCode`, `AssignedAt`), `AuthAuditLog`.
Rolün saklı `DisplayName` / `Description` değeri yalnız yaratılırken yazılır (FU31 emsali `EntitlementPermissionSyncService.cs:1160-1161`);
ekran sistem rolünde kaynak metni gösterir.

## Repo Scope

Kök: `services/Diten.AuthService/`. Dilim dışında hiçbir dosya değişmez (AC-15).

**DL-1 — Auth üretim kodu (Yük planlama):**

- `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/RoutingLoadPlanningEntitlementGrantProfile.cs` — **yeni**;
  bir `RoleGrantProfile` örneği. Bilinen küme tam olarak `supplychain.loads.read`, `supplychain.loads.create`,
  `supplychain.loads.transition` (Ordinal); anahtar öneki `supplychain.` (ad alanı başka SupplyChain modülleriyle paylaşılır, bu yüzden
  tanıma yalnız modül koduyladır — FU31 `AppliesTo` `PutawayPickingPackingEntitlementGrantProfile.cs:109-113` emsali); tek rol şablonu
  `LoadPlanner` = bilinen kümenin tamamı; `DisplayName = "Load Planner"`, `Description` = Authorization Convention "Açıklamalar" en değeri.
  Auth SupplyChain projesine başvurmaz; anahtarlar metin sabitidir.
- `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/RoleGrantProfile.cs` ve
  `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/RoleGrantProfileSync.cs` — **yalnız K-1 (b) seçilirse
  ve FU32 DL-3 main'de değilse yeni**; içerik FU32 paketinin Repo Scope DL-3 metnidir, **sabitlenen sürüm FU32 rev 5.2, sha256
  `d53a023e3db6c9312c4468519cc4e10e6a1ec9e92e2f72132c939dc91c521117`, commit `7d0b6505f`** (FU32 paketi satır 385-475: adlar, `BuildPlan`
  saf işlevi, `RoleGrantProfileSyncPoint` test kancası, yerel kesin + merkezi en iyi çaba denetim, silmeden önce kayıt, tamamlama ve
  onarım, Viewer daraltma adımı yok, FU31 yöntem ve türlerine başvuru yok; eşitleme servisinin kopyaya çağrıları envanterin saydığı
  fiille başlar, `ProvisionPlanAsync` / `Revoke…Async`; alıcı bağlaması "Alıcının bağlanması" paragrafı, FU32 satır 463-475). Bu paket o
  sözleşmeye alan ya da davranış eklemez. K-1 (a) seçilirse bu iki dosya DL-1'in kapsamı değildir ve DL-1 FU32 DL-3'ün main'e girmesini bekler.
- `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/EntitlementPermissionSyncService.cs` — **yalnız
  paylaşılan dağıtım yerleri; FU31 dalının koşulu ve çağrısı yerinde kalır:** `GrantModuleAsync` (`:156-182`; FU31 dalı `:170-177`),
  `GrantModuleWithKeysAsync` (`:184-334`; FU31 dalı `:209-216`), `GrantPermissionsToRolesAsync`
  (`:338-435`; FU31 dalı `:358-364`), `RevokeModuleAsync` (`:437-496`; FU31 dalı `:447-451`), `ReconciliationRoleNames` (`:99-117`)
  bir ad (`LoadPlanner`), `IsCompositeSpecialModule` (`:1017-1022`) yeni modül kodu, `SyncTenantModulesAsync`'ın geri alma hatası tutma
  koşulu (`:543`; FU31 koşulu aynen içinde kalır). FU32 DL-3 bu yerlere önce girdiyse yalnız profil listesine bir örnek eklenir.
  **`GrantModuleWithKeysAsync` içindeki dört denetim yeri (rev 1.1, F-2; HEAD `27eea69e0`'da ölçüldü).** Profil (modül koduyla tanınan,
  `AppliesTo`) dördüne de FU31'in `isWarehouseProfile` girişinin yanına "ya da" ile girer; FU31 girişi yerinde ve aynı kalır:
  1. **Boş ve yinelenen tanımlayıcı denetimi** `:224-230` (koşul `:224-226`, ret `:228-229` "rejects blank or duplicate permission
     descriptors"): beyanda boş öğe (`normalizedKeys.Count != suppliedKeys.Count`) ya da büyük-küçük harf duyarsız yinelenen öğe
     (`keySet.Count != normalizedKeys.Count`) varsa ret.
  2. **Beyan denetimi** `:244-248`: beyan boş değilse profilin küme kuralı beyanı **gönderildiği yazımla** (Ordinal) doğrular; bilinen
     kümenin dışındaki, büyük harfli ya da joker anahtar adıyla ret (FU31 `ValidateDeclaredPermissionSet`
     `PutawayPickingPackingEntitlementGrantProfile.cs:129-147` emsali). Kopya yol aynı işlevi katalog satırlarının yazımıyla ikinci kez
     çağırır (FU31 karşılığı `EntitlementPermissionSyncService.cs:1072`, FU32 sözleşmesi "tanımlayıcı ve katalog denetimi").
  3. **Katalogda özel profil tanıması** `:262-265` (`catalogContainsSpecialProfile`; FU31 girişi `:264-265`): profil kodu ve etkin modül
     katalogunda (`:251-257`: silinmemiş, `Module` normalize edilmiş haliyle profil koduna eşit) profilin `supplychain.` önekli bir
     anahtarı varsa profil "katalogda var" sayılır. Bu tanıma olmadan boş beyan `:276-286`'da reddedilmez, `GrantModuleAsync` genel
     yoluna düşer (`:284`) ve katalogdaki anahtarlar beyansız verilir.
  4. **Beyan ile etkin modül katalogu eşitliği** `:291-313` (koşul `:291-293`, eşitlik `:308`, ret `:310-311` "requires the complete
     active module descriptor set"): beyan kümesi (`keySet`, büyük-küçük harf duyarsız) etkin modül katalogunun anahtar kümesine iki
     yönde de eşit olmalıdır.
  **"Eksik anahtar" kuralı (dört yerin birlikte sonucu; FU31 ile aynı).** Bilinen kümenin bir anahtarı (ör. `supplychain.loads.transition`):
  **beyanda yok ve katalogda da yoksa** → hata yok, rol kesişimi (kalan anahtarlar) alır, anahtar ikisine birden gelince sonraki eşitleme
  ekler; **beyanda var ama etkin katalogda yoksa** → 4. yer reddeder; **katalogda var ama beyanda yoksa** → 4. yer yine reddeder.
  Beyan tamamen boşsa: etkin katalogda profilin anahtarı varken 3. yer ve `:278-281` reddeder; etkin katalogda modülün hiç anahtarı
  yokken boş beyan genel yola düşer, `GrantPermissionsToRolesAsync` boş kümede çıkar (`:353-356`) ve yazma olmaz (hata da olmaz).
  **Değişmeyen:** FU31 depo bölümü (`:1024-1589`), `WarehouseSyncPoint`, `WarehouseTestHook`, ürün profilleri yolu
  (`ReconcileSpecialProfilesAsync` `:675`, `ResolveDedicatedRolesAsync` `:891`), yapıcı imzası (`:130-146`) ve DI kaydı
  (`Application/DependencyInjection.cs:29`).

**DL-1 — testler:**

- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/RoutingLoadPlanningEntitlementGrantProfileTests.cs` — **yeni**
  (küme eşitliği, beyan kuralı, katalog tanımı, MOD-0185 kaynağıyla sürüklenme denetimi; AC-1…AC-4).
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/RoleGrantProfileSyncTests.cs` — K-1 (b)'de **yeni** (FU32
  DL-3'ün adıyla; düzeneğin birim testleri); K-1 (a)'da FU32'nindir ve yalnız `LoadPlanner` vakaları eklenir.
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/EntitlementPermissionSyncServiceTests.cs` — dağıtım vakaları
  (AC-6, AC-12).
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/EntitlementSyncConsumerTests.cs` — `Grant` olayı vakası
  (AC-10; tüketici kodu değişmez).
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/RoutingLoadPlanningPermissionOnboardingMongoTests.cs` —
  **yeni**; gerçek Mongo, emsal `PutawayPickingPackingPermissionOnboardingMongoTests.cs` (kendi mongod'u, `diten_auth_fu34_itest`; AC-9).
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Operational/ProductIdentityEntitlementReconciliationCommandContractTests.cs`
  — kapalı yazıcı envanteri: yeni dosyaların yazıcı satırları ayrı bir sabitte, gerekçe yorumuyla (emsal
  `PackCorrectionFu31DepotWriterCalls` `:426`; test `:121`, kökler `:339`); sayı kod anında ölçülür (AC-11). **Alıcı bağlaması (rev 1.1,
  F-1; FU32 rev 5.2 satır 463-475 sözleşmesi):** K-1 (b)'de DL-1 bu dosyada `:262`'deki bildirim desenine somut tür adı
  `RoleGrantProfileSync`'i, gerekçe yorumuyla, ekler (emsal: somut `UserRepository` adıyla bağlanır, yorum `:255-257`); K-1 (a)'da bu
  ekleme FU32 DL-3'ündür ve DL-1 yalnız kendi satırlarını ekler. Eşitleme servisi kopyayı bildirilmiş bir alan ya da parametre
  (`RoleGrantProfileSync _x`) üzerinden çağırır; `var x = new RoleGrantProfileSync(…)` yereli `:274` desenine girmez (tür adı
  `Repository` / `Service` / `Writer` ile bitmez), statik çağrı da bağlanmaz: ikisi de `UNCLASSIFIED` olur ve test `:133-134`'te
  kırmızı verir.

**DL-1 — Web (rol adı ve açıklaması):**

- `frontend/Diten.Web/Resources/SharedResource.en.resx`, `…tr.resx`, `…fr.resx`, `…es.resx`, `…zh.resx`, `…ar.resx`, `…ru.resx` — her
  birine `RoleName_LoadPlanner` ve `RoleDescription_LoadPlanner` (değerler Authorization Convention tablolarından; depo rol satırları
  emsali en / tr `:571-576`, öteki beş dil `:507-512`).
- `frontend/Diten.Web/Views/Governance/RoleAssignments/_IndexL10n.cshtml` (`RoleNames` `:152`),
  `frontend/Diten.Web/Views/Governance/UserRoleAssignments/_IndexL10n.cshtml` (`RoleNames` `:32`, `RoleDescriptions` `:45`),
  `frontend/Diten.Web/Views/Governance/Roles/_IndexL10n.cshtml` (`RoleNames` `:72`, `RoleDescriptions` `:82`) — `LoadPlanner` girişi.
- `frontend/Diten.Web.Tests/Governance/RoleTemplateFu34L10nGuardTests.cs` — **yeni**; emsal `WarehouseRoleNameL10nGuardTests.cs`
  (profil kaynağı `:23-24`). Beklenen rol kümesini profil dosyalarından, metinleri bu paketin tablolarından okur. FU31 guard dosyası
  değişmez (AC-13).

**DL-2 — Auth ve Web (Tedarikçi değerlendirme):**

- `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/SupplierPerformanceEntitlementGrantProfile.cs` — **yeni**;
  `ModuleCode = "supplier-performance-risk"`, bilinen küme K-3'ün kümesi (CT önerisi: `supplychain.supplier-performance.read`,
  `.evaluate`, `.publish`), rol `SupplierEvaluator`, denetim öneki `fu34-se`.
- `EntitlementPermissionSyncService.cs` — DL-1'in dağıtım yerlerine ikinci profil, `ReconciliationRoleNames` bir ad, `IsCompositeSpecialModule`.
- Testler: `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/SupplierPerformanceEntitlementGrantProfileTests.cs`
  (**yeni**), `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/SupplierPerformancePermissionOnboardingMongoTests.cs`
  (**yeni**), `RoleGrantProfileSyncTests.cs`, `EntitlementPermissionSyncServiceTests.cs` (iki profil bir arada), yazıcı envanteri.
- Web: yedi `SharedResource.{lang}.resx` dosyasına `RoleName_SupplierEvaluator` + `RoleDescription_SupplierEvaluator`; üç köprü;
  `RoleTemplateFu34L10nGuardTests.cs` ikinci rol.

**DL-3 — var olan kiracılar (K-4; CT önerisi (b)):**

- `services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Fu32ExistingTenantGrantRunner.cs` ve
  `services/Diten.AuthService/src/Diten.AuthService.Infrastructure/Authorization/Fu32ExistingTenantGrantHostedService.cs` (FU32 DL-1'in
  yeni dosyaları; bugün kodda yok) — iki profil dalı, kip ayarları `Fu34ExistingTenantRoleTemplates:RoutingLoadPlanningMode` ve
  `Fu34ExistingTenantRoleTemplates:SupplierPerformanceMode`; FU32'nin dalları ve kipleri değişmez.
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Authorization/Fu32ExistingTenantGrantRunnerTests.cs` (FU32 DL-1'in
  dosyası) — iki dal vakası (AC-23).
- Ortam başına salt okunur sayım ve koşu kaydı teslim kaydında (`docs/records/...`, dosya yeri `docs-organization` ile).

## Protected Paths

- `.antigravity/**`, `AGENTS.md`, `CLAUDE.md` — kullanıcı onayı olmadan değişmez.
- `gateway/Diten.ApiGateway/ocelot.json` — yalnız `integration-agent`.
- `execution/registries/module-id-registry.md` — K-5 sözü olmadan yazılmaz.
- `execution/approvals/approvals.tsv`, `execution/approvals/reviews.tsv` — yalnız araçla, ekleme olarak.
- `services/Diten.SupplyChainService/**`, `services/Diten.Platform/**` — başka modülün; XMC-001.
- `services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/DefaultRolePermissionTemplate.cs` — K-2 (a) ile değişmez.
- FU31 dosyaları: `PutawayPickingPackingEntitlementGrantProfile.cs`, `PutawayPickingPackingEntitlementGrantProfileTests.cs`,
  `PutawayPickingPackingPermissionOnboardingMongoTests.cs`, `frontend/Diten.Web.Tests/Governance/WarehouseRoleNameL10nGuardTests.cs`,
  `Q10aViewerOutboundReadRetraction.cs`; FU31 depo bölümü `EntitlementPermissionSyncService.cs:1024-1589`.
- Paketler: MOD-0018-FU31, MOD-0018-FU32 (K-1 (b) seçilirse FU32'nin dar revizyonu ayrı iştir), MOD-0185, MOD-0147.
- `docs/records/**` — commit'ten sonra değişmez.

## Dependencies

| Bağımlılık | Dilim | Durum (HEAD `afc45e445`) |
|---|---|---|
| Paket onayı (CT-APR-02, «onayla», CT-APR-01) | Hepsi | Yok |
| YY-7 sırası: Auth'taki mevcut iki işten sonra | DL-1 | **[Çıkarım]** iki iş `AUTH-0360FU02-DL1` (DISPATCHED) ve `AUTH-FU32-DL1`'dir (Auth CT-QUEUE); kayıt adlandırmaz, CT · Auth kuyruğu belirler |
| K-1 (a) seçilirse FU32 DL-3 main'de | DL-1 | Yok; FU32 rev 5.2 (sha256 `d53a023e…`, commit `7d0b6505f`) onaysız, son dar kontrolü UYGUN, sahibe onay kartı gitti; DL-3 kapıları açık (FU32 K-3 (2), K-3 (3), K-4, K-20) |
| K-1 (b) seçilirse sabitlenen FU32 sözleşmesi onaylı (rev 1.1, F-1) | DL-1 | Yok: FU32 rev 5.2 (sha256 `d53a023e3db6c9312c4468519cc4e10e6a1ec9e92e2f72132c939dc91c521117`) onaysız; DL-1 kapısı onu ister ("Açık kararlar") |
| K-1 (b) seçilirse FU32'nin dar revizyonu (DL-3'ün iki dosyası "yeni" değil "var") | DL-1 ile aynı dalga | Yazılmadı (Follow-up) |
| MOD-0185 manifesti üç anahtarı bildirir | DL-1 | **Var** (`RoutingLoadPlanningManifestProvider.cs:32`, `:39`, `:40`) |
| MOD-0147 DL-3: `SupplierPerformanceManifestProvider`, `ModuleCode` `supplier-performance-risk`, üç anahtar `ApiPermissions` (EN-1, EN-3) main'de | DL-2 | **Yok**: `git grep -n "supplier-performance" -- services/Diten.SupplyChainService/src/Diten.SupplyChainService.Api/ModuleRegistration` → 0; guard girdisi duruyor (`EnforcedPermissionDeclarationGuardTests.cs:33-34`) |
| K-3 (anahtar kümesi) | DL-2 | Açık |
| FU32 DL-1 main'de (koşucu dosyaları) | DL-3 | Yok (`AUTH-FU32-DL1` hazırlanıyor) |
| Platform → Auth katalog eşitlemesi ortamda çalışıyor (Q354) | Canlı kabul (AC-16, AC-21) | Ortam ayarı; ölçülmedi |
| l10n-agent'ın beş dil metni | DL-1 (`LoadPlanner`), DL-2 (`SupplierEvaluator`) | Yazılmadı |

**Kaynak modül sahiplerine bildirim (Ready-for-dev):** profil kuralı kapalıdır (FU31 K-3): modül kodu altında bilinen kümenin dışında bir
anahtar bildirilirse o kiracının o modül eşitlemesi reddedilir ve hata tutulur. MOD-0185 ya da MOD-0147 manifestine yeni bir anahtar
(ör. MOD-0147 `.risk-manage`, MOD-0147 §14) eklenmeden önce bu paketin revizyonu main'de olmalıdır. Kaynak denetimi AC-2 (iii) ve AC-17 (iii).

## Runtime Constraints

**Ne zaman koşar.** (a) `EntitlementSyncConsumer` `Grant` dalı (`TenantEntitlementAddedV1`, `TenantEntitlementEnabledV1`;
`EntitlementSyncConsumer.cs:48-58`, `:157-166`) yalnız kesin okumayla (`:102-108`); (b) `Reconcile` (`:174`) ve
`SyncTenantModulesWithKeysAsync`; (c) yeni kiracının sağlama eşitlemesi (`InternalEventsController.cs:301`); (d) `Revoke` (`:169`) ve
bayat geçiş (`RevokeStaleModulesAsync` `:614-661`) geri alır. Okuma kesin değilse hiçbir şey yazılmaz.

**Profil sırası (FU32 kopya düzeneği; FU31 depo yolunun adımları, Viewer daraltma adımı hariç).** Katalog → tanımlayıcı denetimi
(boş ya da yinelenen öğe ret; bilinen kümenin boş olmayan alt kümesi; bilinmeyen, büyük harfli ya da joker anahtar adıyla ret, Ordinal;
beyan etkin modül katalogunun anahtar kümesine eşit; beyanda ve katalogda birlikte eksik anahtar hata değil, rol kesişimi alır — Repo
Scope DL-1 "dört denetim yeri" ve "Eksik anahtar" kuralı) → katalog tanımı denetimi (`Scope = Tenant`, `Module = profil kodu`, kaynak ve eylem anahtardan; V-1) → Admin (beyanın
tamamı) ve Viewer (`read` eylemliler eksi `ViewerAutoGrantExcludedPermissions`) → sistem rolü (şablon ∩ beyan; aynı adlı sistem dışı rol
atlanır, `role_provisioning_skipped` bir kez) → denetim tamamlama. Rol yalnız verme yolunda yaratılır; geri alma rol yaratmaz.

**Admin ve Viewer için sonuç değişmez, denetim eklenir.** Bugün iki modül genel döngüdedir: Admin bildirilenlerin tamamını, Viewer `read`
eylemlileri alır (`SelectForRole` `:663-673`; döngü `:402-434`, denetimsiz `AssignAsync` `:430`, genel geri alma `RemoveByIdAsync`
`:493`). Profil aynı kümeleri verir; fark yalnız satırların artık denetlenmesidir. Profile geçişten sonraki ilk koşu, var olan
Admin / Viewer satırları için tamamlama geçişinde geç kayıt (`recordedLate = true`) yazar (FU31 davranışı).

**Var olan kiracılar (YY-1: "var olan kiracıları Auth kulesi ölçer").** Ölçüm (kod): bu iki modülün hakkını önceden almış bir kiracı rolü
yalnız sonraki kesin hak olayında alır; Auth'ta bu olayı kiracı başına tetikleyen bir koşucu yok (FU32 "Var olan kiracılar" ölçümü aynı).
Erişim kaybı yoktur: Admin anahtarları zaten tutar; eksik olan yalnız hazır roldür. Kaç kiracının etkilendiği ölçülmedi (canlı veri).
DL-3 önce ortam başına salt okunur sayar (AC-22); koşucu dalı yalnız K-4 (b) seçilirse ve sayım sıfır değilse Apply'a gider.

**Token bayatlığı.** Yeni rol satırları kullanıcı tokenına bir sonraki tokenda girer (en çok 120 dakika; FU32 K-10 (a) emsali). Rol
kendiliğinden atanmadığı için ilk etki yöneticinin atamasından sonradır.

**Fiziksel silme.** Profilin geri alma yolu FU31 / FU32 gibi fiziksel siler, her silmeden önce denetim satırı yazar (FU31 karar 7'nin
istisnası; FU32 K-11 (b) kapsamı). Bu paket istisnayı iki yeni profilin yolu için ister: «onayla» sözü bunu kapsar; kart ayrı satır gösterir.

**FU31 dokunuş sınırı.** FU31 dosyaları ve depo bölümü bayt bayt aynı kalır (AC-12).

**V-3 — paylaşılan satırlar (CT okuması, rev 1.1, F-4; FU32 rev 5.2 V-3 karşılığı, FU32 satır 430-440).** FU34, FU31'in yazdığı üç
paylaşılan satıra giriş ekler: `ReconciliationRoleNames` (FU31'in yorumu ve üç adı `:113-116`; `LoadPlanner`, DL-2'de `SupplierEvaluator`
bunların ardına), `SyncTenantModulesAsync`'ın geri alma hatası tutma koşulu (`:541-543`; FU31 yorumu ve `AppliesTo` yüklemi `:543`, FU34
profili "ya da" ile eklenir) ve `IsCompositeSpecialModule` (FU31 `AppliesTo` dalı `:1022`; FU34 modül kodu "ya da" ile eklenir). Bu
eklemeler **FU31 dokunuşu sayılmaz**: FU31'in satırı, koşulu ve çağrısı yerinde ve aynı kalır; satırlar FU31 depo bölümünün
(`:1024-1589`) dışındaki paylaşılan dağıtım satırlarıdır. Bu bir CT okumasıdır; onay kartında bilgi satırı olarak gösterilir ve bu
sürüme verilecek «onayla» sözü V-3'ü de kapsar. Sahip "bu da FU31 dokunuşudur" derse FU34 bu üç yere dokunmadan kendi dağıtımını kurmak
zorundadır ve Repo Scope DL-1 / DL-2 revizyonla değişir. Ölçüm AC-12 (i).

## Layout & Shell Contract

`shell: none`. Yeni `.cshtml` sayfası yok; yazılacak `Layout = "..."` satırı yok. Değişen üç `_IndexL10n.cshtml` kısmi görünümdür;
yalnız sözlük girişi eklenir, düzen satırı değişmez.

## Backend File Convention

CQRS komut / sorgu / işleyici / doğrulayıcı yoktur (yeni yazma komutu yok). Golden Reference klasör yapısı uygulanmaz; emsal FU31 /
FU32: hak profilleri `Application/Common/Services/{Modül}EntitlementGrantProfile.cs` (saf, statik), kalıcılık kopya düzenekte
(`RoleGrantProfileSync.cs`), eşitleme servisi yalnız dağıtır. Testler `tests/Diten.AuthService.Application.Tests/Roles/`.

## Frontend File Contract

Yeni sayfa, JS ya da CSS yok. Yalnız: yedi `SharedResource.{lang}.resx` dosyasında rol başına iki anahtar, üç `_IndexL10n.cshtml`
köprüsünde rol başına giriş, `frontend/Diten.Web.Tests/Governance/RoleTemplateFu34L10nGuardTests.cs`. Kullanıcıya görünen metin
hardcoded değildir; profil dizesi (en) yalnız rol yaratılırken saklanan değerdir.

## Validation Rules

| Kural | Nerede | Sonuç |
|---|---|---|
| Profil yalnız modül koduyla tanınır (`routing-load-planning`, `supplier-performance-risk`; normalize, büyük-küçük harf duyarsız), önekle değil | Profil `AppliesTo` | Başka SupplyChain modülü (ör. `carrier-management`, `shipment-tracking-pod`) genel döngüde kalır |
| Beyan bilinen kümenin boş olmayan alt kümesi, boş ya da yinelenen öğesiz ve etkin modül katalogunun anahtar kümesine eşit | Dört denetim yeri (`:224-230`, `:244-248`, `:262-265`, `:291-313`; Repo Scope DL-1) | Bilinmeyen / büyük harfli / joker anahtar adıyla ret; boş ya da yinelenen öğe ret; katalogda profil anahtarı varken boş beyan ret; beyan ≠ etkin katalog ret; beyanda ve katalogda birlikte eksik anahtar kabul |
| Katalog tanımı: silinmemiş, `Scope = Tenant`, `Module` = profil kodu, kaynak ve eylem anahtardan (V-1) | Katalog denetimi | Uyumsuz tanım ret |
| Rol şablonu yalnız modülün kendi anahtarları (YY-2) | Profil sabiti + AC-2 | Başka modül anahtarı profil dosyasında yok |
| Rol adı Ordinal (`LoadPlanner`, `SupplierEvaluator`); `IsSystem = false` aynı adlı rol atlanır | Rol çözümü | Sistem dışı role yazılmaz |
| Kiracı: her okuma ve yazma çağıranın `tenantId`'siyle | Düzenek | Kiracılar arası satır yok |
| İnsan rolüne verilemeyen anahtar verilmez | `DefaultRolePermissionTemplate.CanBeGrantedToHumanRole` | Bugün iki modülde böyle anahtar yok |

## Failure Path to Verify

- **Mükerrer:** aynı olay ikinci kez (yeni EventId) → yeni satır, yeni rol, yeni denetim satırı yok (deterministik kimlik). Eşzamanlı
  iki koşu → benzersiz dizin `(RoleId, PermissionId, TenantId)` ikinci eklemeyi `DuplicateRolePermissionException` ile yutar; denetim
  satırı tekildir.
- **Eksik (rev 1.1, F-2; kod `:291-313`):** `supplychain.loads.transition` **beyanda da etkin katalogda da yok** → hata yok, `LoadPlanner`
  iki anahtar alır; anahtar ikisine birden gelince sonraki eşitleme üçüncüyü ekler. Anahtar **beyanda var, etkin katalogda yok** (ör.
  Platform → Auth katalog eşitlemesi o anahtarda durdu, Q354) → eşitlik `:308` reddeder ("requires the complete active module
  descriptor set", `:310-311`); o modül için hiçbir yazma yok, hata tutulur, olay tamamlanmaz ve yeniden denenir; katalog tamamlanınca
  geçer. Anahtar **katalogda var, beyanda yok** → aynı ret. Boş beyan, etkin katalogda profil anahtarı varken → ret (`:276-282`, tanıma
  `:262-265`); etkin katalogda modülün hiç anahtarı yokken → hata ve yazma yok (genel yol, boş küme `:353-356`).
- **Bilinmeyen anahtar:** `supplychain.loads.delete` ya da `SUPPLYCHAIN.LOADS.READ` beyanı → ret; o modül için hiçbir yazma yok; hata
  tutulur ve tüketici olayı tamamlamaz (yeniden denenir). Bu kapalı kural bilinçlidir (Dependencies "bildirim").
- **Yetkisiz:** yeni uç yok; yol sistem yoludur. Rol kullanıcıya atanmadıkça kimse yeni izin almaz; `userRoles`'a yazma yoktur (AC-9, AC-11).
- **Ad çakışması:** kiracının kendi `LoadPlanner` rolü (`IsSystem = false`) → dokunulmaz, bir `role_provisioning_skipped`.
- **Kesin olmayan okuma:** Platform okuması kesin değil → yazma yok, olay yeniden denenir.
- **Yerel denetim yazım hatası:** silme yapılmaz, hata tutulur (FU31 yerel kesinlik kuralı).
- **Kiracılar arası:** A'nın eşitlemesi B'nin rollerine dokunmaz (AC-8).

## Authorization Convention

**Rol → anahtar (tek tablo; testlerin beklenen kümesi buradan gelir):**

| Rol kodu | Modül kodu | Anahtarlar (tam küme) | Şablona girmeyen (elle atanır, YY-2) | Dayanak |
|---|---|---|---|---|
| `LoadPlanner` | `routing-load-planning` | `supplychain.loads.read`, `supplychain.loads.create`, `supplychain.loads.transition` | `supplychain.carriers.read`, `supplychain.shipments.read`, `auth.users.lookup` | YY-1, YY-2; MOD-0185 §32.11 LUC-RT1 |
| `SupplierEvaluator` | `supplier-performance-risk` | K-3; CT önerisi `supplychain.supplier-performance.read`, `supplychain.supplier-performance.evaluate`, `supplychain.supplier-performance.publish` | `supplychain.supplier-performance.risk-manage` (bildirilmiyor), `procurement.suppliers.read`, `mdm.legal-entities.read` | YY-4, YY-7, ZZ-5; MOD-0147 §22.14 EA-RT1 |

**Admin / Viewer (K-2, CT önerisi (a)):** değişmez. Admin bildirilenlerin tamamı; Viewer `supplychain.loads.read` ve (DL-2'den sonra)
`supplychain.supplier-performance.read` — bugünkü genel kuralın sonucudur (`SelectForRole` `:663-673`;
`ViewerAutoGrantExcludedPermissions` `DefaultRolePermissionTemplate.cs:184-190` yalnız iki anahtar).

**Kapsam sınırı:** iki rol kiracı rolüdür; `platform.*` ya da `PlatformAdmin` kapsamlı anahtar almaz (katalog denetimi `Scope = Tenant`).
İzin biçimi `{alan}.{kaynak}.{eylem}` (`permission-key-standard`); yeni anahtar yaratılmaz.

**Görünen adlar (`RoleName_{kod}`):**

| Rol kodu | en | tr | fr / es / zh / ar / ru |
|---|---|---|---|
| `LoadPlanner` | Load Planner | Yük planlama | **Açık madde:** l10n-agent DL-1 kodundan önce yazar; bu pakette çeviri yok |
| `SupplierEvaluator` | Supplier Evaluator | Tedarikçi değerlendirme | **Açık madde:** l10n-agent DL-2 kodundan önce yazar; bu pakette çeviri yok |

**Açıklamalar (`RoleDescription_{kod}`):**

| Rol kodu | en | tr | fr / es / zh / ar / ru |
|---|---|---|---|
| `LoadPlanner` | Views and creates load plans and changes their status. | Yük planlarını görür, oluşturur ve durumlarını değiştirir. | **Açık madde:** l10n-agent DL-1 kodundan önce yazar |
| `SupplierEvaluator` | Views supplier scorecards and evaluations, creates evaluations and submits them. | Tedarikçi karnelerini ve değerlendirmelerini görür, değerlendirme oluşturur ve gönderir. | **Açık madde:** l10n-agent DL-2 kodundan önce yazar |

Beş dilin metni pakete revizyonla girer (dar inceleme) ya da l10n-agent'ın teslim kaydıyla DL'nin iş notuna; hangisi olduğu onay
kartında yazılır. Eksik bir dil varsa dilim bitmemiştir (kiracı modülü 7 dil).

**V-1 (CT varsayımı, «onayla» ile kesinleşir; rev 1.1, F-5 ile dört alana genişledi).** Profilin katalog tanımı denetimi FU31'in aynı
kuralıdır (`ValidatePermissionDefinitions`, `PutawayPickingPackingEntitlementGrantProfile.cs:163-185`; alan denetimi `:176-182`) ve her
beyan edilen anahtarın katalog satırında dört alanı **Ordinal** ister:
- `Module` = profil kodu, birebir (`routing-load-planning`, `supplier-performance-risk`; `:178`). Etkin modül katalogu süzgeci
  büyük-küçük harf duyarsızdır (`EntitlementPermissionSyncService.cs:251-257`), tanım denetimi değildir: `Routing-Load-Planning` yazılmış
  bir satır süzgeçten geçer, tanım denetiminde reddedilir. Platform `moduleCode`'u yalnız kırparak gönderir, küçültmez
  (`services/Diten.Platform/src/Diten.Platform.Infrastructure/Services/CatalogPermissionSyncService.cs:69`).
- `Scope` = `Tenant` (`:177`); Platform `scope`'u da yalnız kırparak gönderir (`CatalogPermissionSyncService.cs:70`).
- `Resource` = `supplychain.` öneki ile son nokta arasındaki kısım (`loads`, `supplier-performance`) ve `Action` = son noktadan sonrası
  (`:179-180`).

Platform'un bu iki modül için Auth katalogunda yazdığı `Module`, `Scope`, `Resource` ve `Action` değerleri ölçülmedi (dev ve canlı veri).
**Kural: DL-1 kodu (DL-2 kendi modülü için) katalog fikstüründen önce dev katalogunda bu dört alanı okur; biri farklıysa durur ve
sahibe sorar** (fikstür okunan değere uydurulmaz). Okunan değerler teslim kaydına yazılır.

**V-2 (CT varsayımı).** Türkçe adlar kayıttaki gibi küçük harfle ("Yük planlama", "Tedarikçi değerlendirme") yazıldı; mevcut depo rol adları
her kelimesi büyük harflidir ("Depo Operatörü", `SharedResource.tr.resx:573`). Sahip büyük harf isterse yalnız iki tr değeri değişir
(revizyon).

## Gateway / API Routing Decision

Gerekmez. Yeni uç yok. Canlı kabul var olan rotaları kullanır: yükler `/api/shipment-bundle/loads` ve
`/api/shipment-bundle/loads/{loadId}/transition` (`gateway/Diten.ApiGateway/ocelot.json:6647`, `:6664`; `LoadsController.cs:12`, `:15-17`);
tedarikçi performansı rotası MOD-0147 EN-6'nın `integration-agent` iş paketidir (bugün `ocelot.json`'da yok). Bu paket `ocelot.json`'a yazmaz.

## Acceptance Criteria

Ürün davranışı maddelerinin sabotajı **üretim kodunda** yapılır ve teslim kaydında "boz, kırmızı, geri koy, yeşil" biçiminde gösterilir;
testler üretim kodunu çağırır (`EntitlementPermissionSyncService`, `RoleGrantProfileSync`, iki profil, `EntitlementSyncConsumer`). Beklenen
kümeler yalnız Authorization Convention tablolarından gelir. Süreç maddeleri (AC-14, AC-15, AC-18, AC-22) onay aracını ve dal farkını ölçer.

- [ ] AC-1 (zorunlu) — DL-1 küme: `routing-load-planning` üç anahtarı bildirir, katalogda üçü varken `GrantModuleWithKeysAsync` koşar → kiracıda `IsSystem = true` `LoadPlanner` yaratılır ve tam olarak üç anahtarı `GrantSource = Module`, `SourceModuleCode = routing-load-planning` ile alır; Admin 3, Viewer 1 (`supplychain.loads.read`), kiracının öteki rolleri değişmez. Sabotaj: profilin rol şablonundan `supplychain.loads.transition` çıkarılınca kırmızı.
- [ ] AC-2 (zorunlu) — YY-2 kapsam: (i) katalogda `supplychain.carriers.read`, `supplychain.shipments.read`, `procurement.suppliers.read`, `mdm.legal-entities.read`, `auth.users.lookup` varken ve kiracı bu modüllerin hakkını da tutarken `LoadPlanner` bunların hiçbirini almaz; (ii) profil dosyasında `supplychain.loads.` dışında anahtar yok; (iii) sürüklenme: test `LoadPermissions.cs`'in metnindeki `"supplychain.loads.*"` sabitlerini okur (proje başvurusu yok) ve profilin bilinen kümesine eşit olduğunu doğrular. Sabotaj: şablona `supplychain.carriers.read` eklenince (i) ve (ii) kırmızı; profilde `supplychain.loads.create` yazımı değiştirilince (iii) kırmızı.
- [ ] AC-3 (zorunlu) — Modül koduyla tanıma: `carrier-management` (`supplychain.carriers.*`) ya da `shipment-tracking-pod` (`supplychain.shipments.*`) hakkı verilir → `LoadPlanner` yaratılmaz, o modüller genel döngüde aynen kalır. Sabotaj: `AppliesTo` `supplychain.` önekine bakacak biçimde değiştirilince kırmızı.
- [ ] AC-4 (zorunlu; rev 1.1, F-2) — Beyan kuralı, **denetim yeri başına bir test ve bir sabotaj** (FU31 AC-7 emsali). Her ret vakasında o modül için `LoadPlanner`, Admin ve Viewer'a sıfır yazma ve sıfır rol yaratımı iddia edilir. Fikstürlerin katalog satırları, hedeflenen denetimden başka hiçbir denetimin reddetmeyeceği biçimde kurulur: `Module = routing-load-planning`, `Scope = Tenant`, `Resource` / `Action` anahtardan (V-1), silinmemiş. (i) **Boş ve yinelenen öğe** (`:224-230`): etkin katalog üç anahtar; beyan üç anahtar + aynı yazımla yinelenen `supplychain.loads.read`, ayrı vakada üç anahtar + boşluk öğesi → ret "blank or duplicate". Sabotaj: profil `:224-226` koşulundan çıkarılınca kırmızı — beyan kümesi (`keySet`) üç anahtara iner, katalogla eşittir (`:308` geçer), küme kuralı tekrarı görmez, yazma olur. (ii) **Katalogda profil anahtarı varken boş beyan** (`:262-265` tanıma + `:276-282` ret): etkin katalog üç anahtar, beyan boş → ret "empty active module descriptor set". Karşı vaka: etkin katalogda modülün hiç anahtarı yokken boş beyan → hata yok, yazma yok. Sabotaj: profil `:262-265` tanımasından çıkarılınca kırmızı — boş beyan `:284`'te `GrantModuleAsync`'e düşer, çözücü katalogdaki üç anahtarı bulur ve `LoadPlanner` beyansız yaratılır. (iii) **Beyan ≠ etkin katalog** (`:291-313`): vaka A etkin katalog `read` + `create` (transition satırı yok), beyan üç anahtar; vaka B etkin katalog üç anahtar, beyan `read` + `create` → ikisi de ret "complete active module descriptor set". Kabul vakası: etkin katalog ve beyan ikisi de `read` + `create` → `LoadPlanner` iki anahtar; sonra katalog ve beyan üç anahtar → sonraki eşitleme üçüncüyü ekler. Sabotaj: profil `:291-293` koşulundan çıkarılınca A ve B kırmızı — `modulePermissions` (`:315-317`) iki anahtarlık kesişime iner, küme kuralı bilinen alt kümeyi kabul eder ve iki anahtar yazılır. (iv) **Bilinmeyen, büyük harfli ve joker anahtar** (`:244-248` + kopya yolun ikinci çağrısı): etkin katalog üç anahtar + `supplychain.loads.delete` (ve ayrı vakada + `supplychain.loads.*`), beyan katalogla aynı → eşitlik geçer, küme kuralı reddeder; büyük harf vakası: etkin katalog üç anahtar, beyan `SUPPLYCHAIN.LOADS.READ` + `create` + `transition` → eşitlik (büyük-küçük harf duyarsız) geçer, yalnız Ordinal küme kuralı reddeder. Sabotaj: profilin küme denetim **işlevi** bilinmeyeni kabul edince üç vaka kırmızı. **Yeşil kalan sabotaj (kanıt sayılmaz):** yalnız `:244-248`'deki çağrıyı kaldırmak `delete` ve joker vakalarını kızartmaz, çünkü kopya yol aynı işlevi katalog satırlarının yazımıyla ikinci kez çağırır (FU31 karşılığı `EntitlementPermissionSyncService.cs:1072`); bu sabotaj yalnız büyük harf vakasını kızartır (kopya yol katalogdaki küçük yazımı görür). Teslim kaydı iki sonucu da gösterir. (v) **Katalog tanımı** (V-1): beyan ve etkin katalog üç anahtar, bir satırın `Module` değeri `Routing-Load-Planning` (süzgeç `:251-257` geçer) ya da `Scope` değeri `PlatformAdmin` → ret. Sabotaj: tanım denetiminden `Module` Ordinal eşitliği ya da `Scope = Tenant` şartı çıkarılınca ilgili vaka kırmızı.
- [ ] AC-5 (zorunlu) — Ad çakışması: kiracıda `IsSystem = false` `LoadPlanner` varken eşitleme iki kez koşar → o role hiçbir satır yazılmaz, adı / açıklaması / izin kümesi aynen kalır, tam bir `role_provisioning_skipped` satırı (deterministik kimlik); eşitleme hata vermez, Admin / Viewer planı uygulanır. Sabotaj: rol çözümünden `IsSystem` denetimi kaldırılınca kırmızı.
- [ ] AC-6 (zorunlu) — Geri alma: (i) `Revoke` olayı ve (ii) bayat geçiş (`routing-load-planning` kesin listede yok) → `LoadPlanner`, Admin, Viewer'daki `Module` + `routing-load-planning` satırları silinir, rol durur; aynı anahtarın `Manual` satırı kalır; (iii) hak geri gelince tablo aynen geri gelir. Sabotaj: `RevokeModuleAsync` dağıtımındaki profil dalı kaldırılınca (i) kırmızı. **(ii) için ayrı fikstür (rev 1.1, F-3):** `Module` + `routing-load-planning` satırlarını **yalnız `LoadPlanner`** taşır — kiracıda Admin ve Viewer rolleri vardır ama bu modülden `Module` satırları yoktur (satırlar fikstürde doğrudan tohumlanır; FU31 testi `World`/`Seed` deseni); ardından `SyncTenantModulesWithKeysAsync` `routing-load-planning`'i içermeyen kesin listeyle koşar → `LoadPlanner`'ın `Module` satırları silinir. Sabotaj: `ReconciliationRoleNames`'ten `LoadPlanner` çıkarılınca kırmızı. Kırmızının nedeni (kod): `RevokeStaleModulesAsync` yalnız `ReconciliationRoleNames`'teki rolleri gezer (`:622`) ve bayat kodu yalnız o rollerin satırlarından çıkarır (`:631-636`); başka hiçbir rol bu kodu taşımadığı için `RevokeModuleAsync` (`:642`) hiç çağrılmaz ve satırlar kalır. İlk sürümün fikstüründe (Admin ve Viewer de aynı kodun satırlarını taşır) bu sabotaj yeşil kalırdı: bayat kod listenin ilk rolü Admin'de (`:101`) bulunur, `RevokeModuleAsync` çağrılır ve profil dalı `LoadPlanner` satırlarını da siler. (Alternatif, FU31 emsali `EntitlementPermissionSyncServiceTests.cs:2741-2742`: `ReconciliationRoleNames` girişi ve `RevokeModuleAsync` profil dalı birlikte bozulur; bu paket tek sabotajlı fikstür yolunu seçer.)
- [ ] AC-7 (zorunlu) — Denetim: rol yaratımında bir `role_created`, her eklemeden sonra bir `role_permission_granted`, her silmeden önce bir `role_permission_revoked`; kimlikler `fu34-lp` önekli deterministik, `source = fu34-routing-load-planning-sync`; her yeni yerel satır için sahte iletici tam bir kez; tekrar koşuda yeni satır ve iletim yok; yerel yazım hatasında silme yapılmaz ve hata tutulur. Sabotaj: kimlik her çağrıda yeni `Guid` yapılınca tekrar koşuda ikinci satır oluşur ve kırmızı; silme "önce silme" sırasına çevrilince çökme kancası testinde kayıtsız silme kalır ve kırmızı.
- [ ] AC-8 (zorunlu) — Kiracı yalıtımı (gerçek Mongo): A kiracısının eşitlemesi B'de aynı adlı rolü ve satırları yaratmaz, silmez, değiştirmez; A'nın bütün yeni satırlarının `TenantId`'si A'dır. Sabotaj: `RolePermission.ModuleGrant(…, tenantId, …)` kiracısı `PlatformSystemTenant.Id` yapılınca kırmızı.
- [ ] AC-9 (zorunlu) — Gerçek Mongo (`RoutingLoadPlanningPermissionOnboardingMongoTests`, `diten_auth_fu34_itest`, kendi mongod'u, 27017 yasak; sahte ya da bellek içi depo bu maddeyi kapatmaz, test atlanmaz): AC-1 sayıları, tekrar oynatma, AC-5, AC-6 geri al / geri yükle, AC-8 ve sıfır otomatik `userRoles` satırı. Sabotaj: profil dağıtımdan çıkarılınca gerçek Mongo'da `LoadPlanner` yaratılmaz ve kırmızı.
- [ ] AC-10 (zorunlu) — Olay yolu: `EntitlementSyncConsumer` `TenantEntitlementAddedV1` (`routing-load-planning`) ve kesin okuma → AC-1 sonucu; kesin olmayan okuma → hiçbir yazma yok ve olay tamamlanmaz. Tüketici kodu değişmez. **Sabotaj (rev 1.1, F-3):** `GrantPermissionsToRolesAsync` dağıtımındaki profil dalı (FU31 karşılığı `:358-364`) kaldırılınca kırmızı — modül genel döngüye düşer (`:402-434`), yalnız Admin ve Viewer satır alır, `LoadPlanner` yaratılmaz. İkinci sabotaj (kesin olmayan okuma vakası): tüketicinin kesin okuma kapısı (`EntitlementSyncConsumer.cs:103-107`) kaldırılınca olay tamamlanır (`CompleteClaimAsync` `:178`) ve "olay tamamlanmaz" iddiası kırmızı. İlk sürümün sabotajı (`GrantModuleWithKeysAsync`'teki profil dalı) yeşil kalırdı: bu profilde Viewer daraltma adımı yoktur, oradaki giriş yalnız doğrular (Repo Scope DL-1 dört denetim yeri); rol yalnız `GrantPermissionsToRolesAsync` dağıtımında yaratılır (tüketici `:165-166` → `GrantModuleWithKeysAsync` → `:333` → dağıtım).
- [ ] AC-11 (zorunlu) — Kapalı yazıcı envanteri: (i) yeni dosyaların yazıcı satırları (`AssignAsync`, `TryRemoveByIdAsync`, `CreateSystemRoleIfMissingAsync`) ayrı bir sabitte, gerekçe yorumuyla; (ii) yeni dosyalarda `UserRole` / `IUserRoleRepository` yazıcısı yok; (iii) `EntitlementPermissionSyncService.cs` satırları değiştiyse kod anında ölçülen sayıyla güncellendi; (iv) **alıcı bağlaması (rev 1.1, F-1; FU32 rev 5.2 sha256 `d53a023e…`, FU32 satır 463-475):** K-1 (b)'de `ProductIdentityEntitlementReconciliationCommandContractTests.cs:262`'deki bildirim desenine somut tür adı `RoleGrantProfileSync` gerekçe yorumuyla eklenir (K-1 (a)'da FU32 DL-3 ekler); eşitleme servisi kopyayı bildirilmiş alan ya da parametre üzerinden çağırır; yerel `new` (`:274` desenine girmez) ve statik çağrı yoktur; (v) **fiil satırı:** eşitleme servisinin kopyaya çağrıları envanterin fiil listesinde (`:293`) sayılan bir fiille başlar ve satırları `EntitlementPermissionSyncService.cs|RoleGrantProfileSync|<alan>.ProvisionPlanAsync|<sayı>` (ve geri alma için `…|<alan>.Revoke…Async|<sayı>`) biçiminde ayrı sabitte durur; sayı kod anında ölçülür. Sabotaj: profil yoluna ikinci bir `AssignAsync` çağrısı eklenince `ClosedWriterInventory_WhenAuthorityMutationCallChanges_RequiresPackCorrection` kırmızı; `:262`'ye eklenen `RoleGrantProfileSync` adı geri alınınca (ya da çağrı yerel `var x = new RoleGrantProfileSync(…)` üzerinden yapılınca) satır `UNCLASSIFIED` olur ve aynı test `:133-134`'te kırmızı.
- [ ] AC-12 (zorunlu) — Gerileme ve donuk dosyalar: (i) FU31 dosyaları ve depo bölümü (`:1024-1589`) bayt bayt aynı (dosya ve yöntem başına sha256, teslim kaydında); **ayrıca (rev 1.1, F-4) depo bölümü dışındaki üç paylaşılan satırda FU31 girişi yerinde ve aynıdır, yalnız FU34 girişi eklenmiştir** — `ReconciliationRoleNames` (FU31 yorumu ve üç adı `:113-116`), `SyncTenantModulesAsync`'ın geri alma hatası tutma koşulu (FU31 yorumu `:541-542`, `PutawayPickingPackingEntitlementGrantProfile.AppliesTo` yüklemi `:543`) ve `IsCompositeSpecialModule` (FU31 `AppliesTo` dalı `:1022`); ölçüm `git diff -U0 <taban>...HEAD -- EntitlementPermissionSyncService.cs` çıktısıdır: bu üç yerdeki her `-` satırının FU31 ifadesi (yorum, `PutawayPickingPackingEntitlementGrantProfile.…` adı ya da yüklemi) `+` tarafında aynen bulunur, yani FU31 ifadesi silinmez ya da değişmez, yalnız yanına FU34 girişi eklenir; çıktı teslim kaydında; bu eklemeler FU31 dokunuşu sayılmaz (onay kartı bilgi satırı, Ready-for-dev); (ii) `DefaultRolePermissionTemplate.cs` farksız; Görüntüleyici listeleri 44 / 2 öğe (`:120-175`, `:184-190`); (iii) FU31, FU20 / FU22 / BL-592 profil testleri, `DefaultRolePermissionTemplateTests`, `EntitlementSyncConsumerTests` değişmeden yeşil; FU32 testleri main'deyse değişmeden yeşil. Sabotaj: `SelectForRole` Viewer dalından `ViewerAutoGrantExcludedPermissions` dışlaması kaldırılınca FU31 testi kırmızı.
- [ ] AC-13 (zorunlu) — Yerelleştirme (DL-1): `RoleName_LoadPlanner` ve `RoleDescription_LoadPlanner` yedi `SharedResource.{lang}.resx` dosyasında, değerler bu paketin tablolarıyla (beş dil l10n-agent metniyle) eşit; üç köprü `LoadPlanner` girişini taşır; `RoleTemplateFu34L10nGuardTests` rol kümesini profil dosyalarından okur. Sabotaj: bir dilden `RoleName_LoadPlanner` silinince ya da bir köprüden giriş çıkarılınca kırmızı.
- [ ] AC-14 (zorunlu) — Kod kapısı: kod bu paket sürümünün CT-APR-02 incelemesi ve CT-APR-01 onay satırı main'e girdikten sonra yazılır; teslim kaydı `python3 scripts/pack_approval.py check <paket>` çıktısını (çıkış 0) ve paket sha256'sını taşır. Sabotaj: paketin bir boşlukla değiştirilmiş kopyasında `check` çıkış 0 vermez; ret çıktısı kayda yazılır.
- [ ] AC-15 (zorunlu) — Kapsam sınırı: dilim başına `git diff --name-only <taban>...HEAD` yalnız Repo Scope'taki o dilimin dosyalarını gösterir; `services/Diten.SupplyChainService`, `services/Diten.Platform`, `gateway/`, `DefaultRolePermissionTemplate.cs` ve FU31 dosyaları listede yok. Sabotaj (süreç): listeye bir SupplyChain dosyası eklenmiş dalda ölçüm farkı gösterir ve kabul durur.
- [ ] AC-16 (zorunlu, E4 canlı) — DL-1 canlı tur (Gateway 5000): önce Auth katalogunda üç `supplychain.loads.*` anahtarının varlığı ölçülür (Q354; yoksa tur "ortam ayarı" diye durur, kusur sayılmaz). MOD-0185 hakkı olan kiracıda `LoadPlanner` rol ekranlarında tr ve en arayüz dillerinde adıyla ve açıklamasıyla görünür (öteki beş dil AC-13 guard testiyle); yalnız `LoadPlanner` atanmış kullanıcı `GET /api/shipment-bundle/loads` → 200, yeni yük → başarı, bir yükü notla iptal (`/transition`) → 200 (MOD-0185 LUC-RT2); rolsüz kullanıcı → 403. Sabotaj: — (E4 gözlem kanıtı; ürün sabotajları AC-1…AC-10'dadır).
- [ ] AC-17 (zorunlu) — DL-2 küme (MOD-0147 EA-RT1): `supplier-performance-risk` K-3 kümesini bildirir → `SupplierEvaluator` tam olarak o kümeyi alır; `.risk-manage`, `procurement.suppliers.read`, `mdm.legal-entities.read` yok; MOD-0147 hakkı olmayan kiracıda rol yaratılmaz. (iii) sürüklenme: test `SupplierPerformancePermissions.cs` metnindeki sabitleri okur ve K-3 kümesiyle karşılaştırır. Sabotaj: şablondan `supplychain.supplier-performance.publish` çıkarılınca ya da `mdm.legal-entities.read` eklenince kırmızı.
- [ ] AC-18 (zorunlu, süreç) — DL-2 kapısı: DL-2'nin tabanında `SupplierPerformanceManifestProvider` vardır, `ModuleCode` `supplier-performance-risk`'tir, `ApiPermissions` K-3 kümesine eşittir ve `KnownWithoutProvider`'da `supplier-performance` girdisi yoktur (`git grep` çıktısı teslim kaydında). Sağlanmıyorsa DL-2 başlamaz. Sabotaj (süreç): kapı ölçümü MOD-0147 DL-3 öncesi tabanda koşulunca "başlamaz" sonucu verir; çıktı kayda yazılır.
- [ ] AC-19 (zorunlu) — DL-2 denetim, yalıtım ve iki profil bir arada (gerçek Mongo, `SupplierPerformancePermissionOnboardingMongoTests`): AC-5…AC-9'un `SupplierEvaluator` karşılıkları (`fu34-se`, `source = fu34-supplier-performance-sync`); iki modülün hakkı olan kiracıda iki rol, iki profilin denetim kimlikleri aynı girdi için farklı; bir modülün hak düşüşü yalnız kendi satırlarını siler; FU31 / FU32 onarım geçişleri bu satırları işlemez (`source` süzgeci). Sabotaj: `fu34-se` öneki `fu34-lp` yapılınca kimlik ayrılığı vakası kırmızı.
- [ ] AC-20 (zorunlu) — Yerelleştirme (DL-2): AC-13'ün `SupplierEvaluator` karşılığı. Sabotaj: bir dilden `RoleDescription_SupplierEvaluator` silinince kırmızı.
- [ ] AC-21 (zorunlu, E4 canlı) — DL-2 canlı tur (MOD-0147 EA-RT2; Gateway rotası EN-6 sonrası): `SupplierEvaluator` + elle atanmış `procurement.suppliers.read` ve `mdm.legal-entities.read` ile kullanıcı karne listesini görür (200), değerlendirme oluşturur ve gönderir; yalnız `SupplierEvaluator` ile kullanıcı XX-1 açıklamasını görür. Sabotaj: — (E4 gözlem; ürün sabotajı AC-17).
- [ ] AC-22 (zorunlu, süreç) — DL-3 salt okunur sayım: her ortamda (dev, test, canlı) "modül hakkı olan ve `IsSystem` `LoadPlanner` (`SupplierEvaluator`) rolü olmayan kiracı" sayısı, sorgunun metni ve tarihiyle teslim kaydında; sorgu yazmaz. Sabotaj (süreç): sorgu bilinen bir eksik kiracılı test veritabanında koşulunca sayı 1 döner; kayda yazılır.
- [ ] AC-23 (zorunlu; K-4 (b) seçilirse) — Koşucu dalları: kendi kip ayarı (Off / DryRun / Apply; tanınmayan değer Off); DryRun yazmaz; Apply = DryRun planı ve yalnız profil düzeneğinin `BuildPlan` işlevini çağırır; ikinci Apply sıfır yazma; kesin olmayan kiracı atlanır; FU32 dallarının kipleri ve sonuçları değişmez. Sabotaj: DryRun'da yazıcı çağrısı bırakılınca "DryRun yazmaz" vakası kırmızı.

## Test Expectations

| Alan | Gerekli kanıt |
|---|---|
| Profil birim | Küme eşitliği, modül koduyla tanıma, beyan kuralı (denetim yeri başına bir vaka ve bir sabotaj, AC-4 (i)…(v)), katalog tanımı, kaynak sürüklenme denetimi (AC-1…AC-4, AC-17) |
| Düzenek birim | Plan işlevi, ad çakışması, geri alma, deterministik kimlikler, çökme kancası, yerel yazım hatası (AC-5…AC-7, AC-19) |
| Tüketici | `Grant` olayı, kesin olmayan okuma (AC-10) |
| Gerçek Mongo | `diten_auth_fu34_itest`, kendi mongod'u, 27017 yasak; tekrar vakaları yeni EventId'li ikinci olaydır (AC-8, AC-9, AC-19) |
| Envanter | Kapalı yazıcı envanteri sabiti (AC-11) |
| Gerileme | FU31 bayt aynılığı, FU31 / FU20 / FU22 / BL-592 testleri, varsayılan şablon farksız (AC-12) |
| Yerelleştirme | `frontend/Diten.Web.Tests` guard testi (AC-13, AC-20) |
| Koşucu (DL-3) | Sayım kaydı; dal başına kip, DryRun yazmaz, Apply = DryRun, ikinci Apply sıfır (AC-22, AC-23) |
| Süreç | `pack_approval.py check`; dilim başına `git diff --name-only`; DL-2 kapı ölçümü (AC-14, AC-15, AC-18) |
| Canlı | Gateway 5000 üzerinden, katalog ön ölçümüyle (AC-16, AC-21) |
| Derleme / takımlar | Odaklı Auth testleri, tam AuthService takımı, Auth API Release derlemesi, Web derlemesi ve odaklı `Diten.Web.Tests`; gerçek sayılar ve önceden bilinen kırmızılar taban karşılaştırmasıyla |

**Kaynak istek eşlemesi:**

| Kaynak | İstek | Bu paketteki karşılığı |
|---|---|---|
| YY-1; MOD-0185 §32.11 LUC-RT1, LUC-RT2 | `LoadPlanner`, üç anahtar, kiracı modülü alınca; var olan kiracıları Auth ölçer | AC-1…AC-10, AC-16; DL-3 AC-22, AC-23 |
| YY-2 | Şablon yalnız modülün kendi anahtarları | AC-2, AC-17 |
| YY-4, YY-7, ZZ-5; MOD-0147 §22.14 EA-RT1, EA-RT2 | `SupplierEvaluator`, MOD-0147 DL-3'ten sonra | AC-17…AC-21; K-3 |
| Karar kaydı 01 karar 1 | Tek paket, iki bölüm; Yük planlama hemen | DL-1, DL-2 ayrımı |

Kural üretim koduyla ölçülür; her sabotaj üretim kodunu bozar, test sahtesini değil.

## Page Help (UXH-001)

Yeni sayfa yok, sayfa yardımı yok, tur gerekmez. Mevcut rol ekranlarına yalnız rol adı ve açıklaması kaynağı eklenir.

## Ready-for-dev Checklist

- [x] Golden Reference kararı yazıldı (`none`; gerekçe künye notunda).
- [x] Frontmatter zorunlu alanları dolu; `parent: MOD-0018`, `consumer_module: [MOD-0185, MOD-0147]`.
- [x] Kimlik ön kontrolü 2026-12-17 (çıkış 0; künye notu).
- [x] Layout & Shell Contract: `.cshtml` sayfası yok, yazılacak `Layout` satırı yok.
- [x] Validation Rules, Failure Path (mükerrer, eksik, yetkisiz, eşzamanlılık), Authorization Convention, Gateway kararı.
- [x] Audited Events: yeni yazma komutu yok; eşitlemenin denetim satırları yazılı.
- [x] Acceptance Criteria kimlikli; ürün maddelerinde üretim kodu sabotajı.
- [x] İlk sürüm (sha256 `1390b741…`) için CT-APR-02 bağımsız inceleme yapıldı: `docs/records/reviews/MOD-0018-FU34/2026-12-17-1390b741.md`, KOŞULLU (3 ORTA, 2 DÜŞÜK); rev 1.1 beşini kapatır (revizyon notu rev 1.1).
- [ ] Rev 1.1 için dar bağımsız kontrol (CT-APR-02) ve `reviews.tsv` satırı; açık ENGEL yok.
- [ ] Sahibin bu sürüme «onayla» sözü (V-1, V-2, V-3 ve fiziksel silme istisnası kartta ayrı satır). **Kart bilgi satırı V-3 (rev 1.1, F-4):** "FU34, FU31'in üç paylaşılan satırına giriş ekler (`EntitlementPermissionSyncService.cs:113-116`, `:541-543`, `:1022`); bu bir FU31 dokunuşu sayılmaz" (Runtime Constraints V-3; ölçüm AC-12 (i)).
- [ ] CT-APR-01 onay satırı (yüksek risk; paketi yazmamış onaylayıcı).
- [ ] K-5: kayıt satırı için ayrı söz; söz gelirse satır ayrı commit'le yazılır.
- [ ] K-1 kararı (DL-1'i engeller); K-1 (b) ise FU32'nin dar revizyonu sahibe sunuldu ve sabitlenen FU32 sürümü (rev 5.2, sha256 `d53a023e3db6c9312c4468519cc4e10e6a1ec9e92e2f72132c939dc91c521117`, ya da onun DL-3 sözleşmesini aynen taşıyan onaylı sonraki sürüm) onaylıdır (DL-1 kapısı).
- [ ] l10n-agent beş dilin adını ve açıklamasını yazdı (DL-1 için `LoadPlanner`, DL-2 için `SupplierEvaluator`).
- [ ] MOD-0185 ve MOD-0147 merkezine (CT · Destek üzerinden) kapalı anahtar kümesi bildirimi (Dependencies).
- [ ] Ekran yok, tur yok, sayfa yardımı yok (UXH-001).

## Implementation Notes

**Neden bu yöntem (K-1 ölçümü, en az kod).** Auth'ta bugün hakla açılan rol için üç yol vardır, biri tasarımdadır:

1. **Ürün profilleri yolu** (`ReconcileSpecialProfilesAsync` `:675`, `ResolveDedicatedRolesAsync` `:891-962`): aynı adlı sistem dışı rolde
   atlamak yerine fırlatır (`:926`, `:955`), rolü `UpsertSystemRoleAsync` ile kurar (`:946`) ve hiçbir satırı denetlemez (`:841`, `:852`).
   İstenen "aynı adlı sistem dışı rolün atlanması" ve "denetim" kurallarını karşılamaz. Elendi.
2. **Genel döngüye küçük tablo** (`:402-434`): en az satırdır, ama genel döngü ve genel geri alma denetimsizdir (`:430`, `:493`); rol
   yaratımı ve hibe denetimsiz kalırdı. Elendi (FU31 / FU32 denetim yöntemi; audit-trail-standard).
3. **FU31 depo yolu** (`:1024-1589`): istenen bütün kuralları taşır, ama depoya bağlıdır ve donuktur (FU32 kayıt 14 sınırı). Üçüncü bir
   kopya en çok kodu getirir. Elendi.
4. **FU32 kopya düzeneği** (tasarım; FU32 Repo Scope DL-3): FU31 kurallarını profil parametresiyle taşır. Bir profil örneği yaklaşık
   bir saf statik dosya + dağıtım satırları + yedi dil girişidir. Seçilen yol budur; açık soru yalnız düzeneği kimin önce yazacağıdır (K-1).

**Görev bulgularına tutum (keşif, `docs/roadmap/plans/mvp6-process-pilot-01/CT-QUEUE.tsv`).**

- **Q354** (2026-10-03, CONFIRMED): tohum zinciri yapılandırmayla durur; Platform iç anahtar yoksa manifest kaydını 401 ile reddeder
  ve izin eşitlemesi `Failed` döner. HEAD'de yeniden ölçüldü: `InternalModuleRegistrationController.cs:72`, `:79` (401), `:98`
  (`AuthService:InternalApiKey`); `CatalogPermissionSyncService.cs:51-56` (`LogError`, `Failed`). **Tutum:** bu paketin kapsamı değildir,
  ama şablonun ön koşuludur: rol yalnız Auth katalogunda bulunan anahtarı alır. Birim ve Mongo testleri katalogu fikstürle kurar; canlı
  turlar (AC-16, AC-21) önce katalogu ölçer, anahtar yoksa "ortam ayarı" diye durur ve bu paketin kusuru sayılmaz.
- **Q477** (2026-10-09, DONE): varsayılan roller `mdm.legal-entities.read`'i zaten tutar; rol şablonu değişikliği gerekmez. HEAD'de
  yeniden ölçüldü: `AdminModules` `legal-entity`'yi içerir (`DefaultRolePermissionTemplate.cs:66`); Viewer kuralı (`:229-235`) anahtarı
  iki listeden hiçbirinde bulmaz (`:120-175`, `:184-190`). **Tutum:** bu paket varsayılan şablonu değiştirmez (AC-12 (ii)) ve YY-2 gereği
  `mdm.legal-entities.read` / `procurement.suppliers.read` şablona girmez. Yalnız yeni rolü tutan kullanıcıda bu iki anahtar elle atanır
  ya da kullanıcı Viewer'ı da tutar; bu MOD-0147 XX-1 davranışıdır ve bu pakette değişmez.

**K-2 ölçümü (Viewer).** Genel döngü: Viewer modülün `read` eylemlilerini alır, yalnız `ViewerAutoGrantExcludedPermissions` (iki anahtar:
`warehouse.outbound-shipments.read`, `crm.account-ship-to.read`) dışlanır (`EntitlementPermissionSyncService.cs:663-673`). Ayrıca
varsayılan şablon yeni kiracının Viewer'ına katalogdaki her `Tenant` kapsamlı `read` anahtarını, hak olmadan da, sistem satırı olarak verir
(`DefaultRolePermissionTemplate.cs:229-235`); bu anahtarlar `EntitlementOnlyViewerPermissions`'ta değildir. İki modülün okumaları müşteri
kişisel verisi taşımaz (FU31 / FU32 dışlamalarının ölçütü); yük geçmişi işlemi yapan çalışanın görünen adını taşır (YY-3). CT önerisi
(a): değişiklik yok.

**Plan hizalaması.** Plan satırı verilmedi: üç dilim `plan kimliği yok` / `plan satırı yok`. Paket yeni plan MVP'si ya da yetenek
kimliği getirmez; MOD-0185 ve MOD-0147'nin Auth eşlemesidir.

**Ölçülemeyenler (bu sürüm).** Canlı ve test ortamlarında iki modülün hakkını tutan kiracı sayısı; Platform'un iki modül için Auth
katalogunda yazdığı `Module`, `Scope`, `Resource` ve `Action` değerleri (V-1, rev 1.1); FU32 DL-3'ün ne zaman main'e gireceği ve FU32
rev 5.2'nin onaylanıp onaylanmayacağı (K-1 (b) DL-1 kapısı); FU34 sabotaj hükümleri kod okumasıyla verildi, test koşulmadı; CI'nin bir SupplyChain PR'ında Auth testlerini koşup
koşmadığı (AC-2 (iii) sürüklenme denetiminin hangi PR'da kızaracağı).

## Follow-up Items

- K-1 (b) seçilirse MOD-0018-FU32 dar revizyonu: DL-3'ün `RoleGrantProfile.cs` ve `RoleGrantProfileSync.cs` satırları "yeni" değil
  "FU34 DL-1'de yazıldı" olur; FU32 AC-42 (i) dosya listesi aynı kalır. Bu paket FU32'yi değiştirmez.
- MOD-0147 `.risk-manage` (TPRM sonrası) bildirilmeden önce bu paketin revizyonu (bilinen küme, K-3).
- Kural iki yerde yaşar (FU31 depo yolu ve kopya düzenek); FU32'nin Follow-up maddesi aynen geçerli.
- K-2 (b) ya da (c) seçilirse ayrı revizyon: iki Viewer listesi ve testleri (FU32 DL-0 deseni).

## Audited Events

**Servisin denetim altyapısı bugün:** `auth-kullanici-iletimi` (yol `b`, kabul edilmiş); `auth-gunlugu` ve `auth-rbac-gunlugu` `aday`
(`tests/architecture/audit-ledger/Diten.AuthService.md:12-14`). Rol olayları `IRoleAuditRecorder.RecordOnceAsync` ile yerelde kesin,
Platform'a en iyi çaba yazılır (`IRoleAuditRecorder.cs:29-35`).

**Bu paket yeni yazma komutu eklemez ve mevcut bir yazma komutunu değiştirmez.** Değişiklik hak eşitlemesinin sistem yolundadır
(işleyiciden geçmez). Bu yolda her rol yaratımı, izin ekleme ve silme FU31 / FU32 yöntemiyle denetlenir: `role_created`
(`RoleAuditEvents.cs:18`), `role_permission_granted` (`:21`), `role_permission_revoked` (`:22`; silmeden önce),
`role_provisioning_skipped` (`:28`). Kimlikler deterministiktir: `fu34-lp` (`LoadPlanner` profili), `fu34-se` (`SupplierEvaluator`
profili); `source` alanları `fu34-routing-load-planning-sync`, `fu34-supplier-performance-sync`. İkinci koşu ikinci satır üretmez. Yeni
olay adı yoktur; Platform denetim ekranı etiketleri değişmez. Profile geçişten sonraki ilk koşu var olan Admin / Viewer satırları için
geç kayıt (`recordedLate = true`) yazar. Koşucu dalları (DL-3) DryRun'da yazmaz; Apply'da aynı olaylar aynı kimliklerle yazılır.

| Komut | Olay adı | Nesne (tür) | Yol | Önceki/sonraki ya da değişen alanlar | İstisna sınıfı + gerekçe |
|---|---|---|---|---|---|
| (yeni yazma komutu yok) | — | — | — | — | — (sayılacak komut yok; Owned Objects) |

- **Kayda yazılmayan:** token, e-posta, ad-soyad, tedarikçi ya da yük içeriği. Satırlar yalnız kimlikleri, rol adını, anahtar adını,
  kaynak modül kodunu ve tetikleyiciyi taşır.
- **Okuma denetimi:** yok; bu paket okuma ucu açmaz.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | çekirdek dilim — Yük planlama: routing-load-planning profili ve LoadPlanner sistem rolü (üç anahtar, YY-1, YY-2), dağıtım yerleri, denetim, kapalı yazıcı envanteri, 7 dilli ad ve açıklama; K-1 (b) ise FU32 sözleşmesindeki kopya düzenek; hemen (karar kaydı 01); AC-1…AC-16 | Module Summary, Ownership and Boundaries, Owned Objects, Repo Scope, Dependencies, Runtime Constraints, Validation Rules, Failure Path to Verify, Authorization Convention, Acceptance Criteria, Test Expectations, Audited Events | E4 | plan kimliği yok | plan satırı yok |
| DL-2 | Tedarikçi değerlendirme (DL-1'e dayanır): supplier-performance-risk profili ve SupplierEvaluator sistem rolü (K-3 kümesi), 7 dilli ad ve açıklama; kapı MOD-0147 DL-3'ün üç izni manifestte bildirmesi (main'de); AC-17…AC-21 | Owned Objects, Repo Scope, Dependencies, Validation Rules, Authorization Convention, Acceptance Criteria, Test Expectations, Audited Events | E4 | plan kimliği yok | plan satırı yok |
| DL-3 | var olan kiracılar (DL-1'e dayanır; FU32 K-12 deseni): ortam başına salt okunur sayım, K-4 (b) ise koşucuya iki profil dalı (kendi kipleri; SupplierEvaluator dalı DL-2'den sonra); FU32 DL-1 main'de olmadan kod başlamaz; AC-22, AC-23 | Repo Scope, Runtime Constraints, Acceptance Criteria, Test Expectations, Audited Events | E4 | plan kimliği yok | plan satırı yok |

DL-1 bu paketin çekirdek dilimidir. Sıra: DL-1 → DL-2 (MOD-0147 DL-3 main'e girince) ve DL-3 (DL-1 ve FU32 DL-1 main'de; dalın
`SupplierEvaluator` kısmı DL-2'den sonra). Paket tek «onayla» sözü ve tek CT-APR-01 satırıyla onaylanır; dilim başına onay yoktur. Her
ürün iş notu `Kapsanan dilim:` satırıyla tek dilim (ya da sahibin `whole_pack` kararıyla birden çok) taşır. Kanıt seviyesi E4: kalıcılık
(gerçek Mongo), RBAC / kiracı, denetim ve hata yolları; DL-1 ve DL-2 ayrıca canlı turla (AC-16, AC-21). Dilim başına engeller "Açık
kararlar" ilk tablosundadır.

## Açık kararlar

**Dilim kapıları:**

| Dilim | Engelleyen açık karar / bağımlılık |
|---|---|
| DL-1 | Kod kapısı (AC-14); K-1; YY-7 sırası (Auth'taki mevcut iki işten sonra); l10n-agent beş dil metni; K-1 (a) ise FU32 DL-3 main'de; K-1 (b) seçilirse, sabitlenen FU32 sürümü (ya da onun DL-3 sözleşmesini aynen taşıyan onaylı sonraki sürüm) onaylıdır — sabitlenen sürüm: FU32 rev 5.2, sha256 `d53a023e3db6c9312c4468519cc4e10e6a1ec9e92e2f72132c939dc91c521117`, commit `7d0b6505f` (rev 1.1, F-1) |
| DL-2 | Kod kapısı; DL-1 main'de; MOD-0147 DL-3 main'de (AC-18); K-3; l10n-agent beş dil metni |
| DL-3 | Kod kapısı; DL-1 main'de; FU32 DL-1 main'de; K-4. Salt okunur sayım (AC-22) K-4'ü beklemez |

**Kararlar:**

| # | Konu | Seçenekler | CT önerisi (karar değil) | Sahip | Engellediği dilim |
|---|---|---|---|---|---|
| K-1 | Hakla açılan rolün yöntemi | (a) FU32 DL-3'ün kopya düzeneğini bekle, yalnız profil örneği ekle · (b) düzeneği FU34 DL-1, FU32 Repo Scope DL-3 sözleşmesiyle aynen yazar, ilk örnek `LoadPlanner`; FU32 DL-3 yalnız kendi profillerini ekler (FU32 dar revizyonu) · (c) FU34'e ait üçüncü kopya · (d) ürün profilleri yolu | **(b):** toplam kod (a) ile aynı, ama DL-1 FU32 DL-3'ün açık kapılarını (MOD-0181 sahibinin kararları) beklemez ve karar kaydı 01'in "hemen"ini karşılar. (c) en çok kod; (d) atlama ve denetim kuralını karşılamaz (Implementation Notes) | MOD-0018 sahibi | DL-1 |
| K-2 | Viewer bu anahtarları alır mı? | (a) bugünkü kural: Viewer `supplychain.loads.read` ve `supplychain.supplier-performance.read`'i alır · (b) iki okuma `EntitlementOnlyViewerPermissions`'a: yalnız hakla gelir · (c) iki listeye de: Viewer hiçbir yoldan almaz (FU31 / FU32 DL-0 deseni) | **(a):** iki okuma müşteri kişisel verisi taşımaz; şablon kararı (YY-1, YY-2) Viewer'ı değiştirmeyi istemez; değişiklik bu paketin kapsamını büyütür. Bilgi: yük geçmişi çalışanın görünen adını taşır (YY-3) | MOD-0018 sahibi; bilgi MOD-0185 / MOD-0147 merkezi | Hiçbiri ((b) ya da (c) seçilirse revizyon) |
| K-3 | `SupplierEvaluator` anahtar kümesi | (a) `.read`, `.evaluate`, `.publish` (ZZ-5; MOD-0147 §14 v1 eşlemesi, görev ayrılığı yok) · (b) yalnız `.read` + `.evaluate`; `.publish` elle · (c) (a) + `.risk-manage` | **(a):** ZZ-5 ve MOD-0147 §14 "No separation of duty in v1"; `.risk-manage` bildirilmiyor ve onu isteyen uç yok (EN-1) | MOD-0018 sahibi; bilgi MOD-0147 merkezi | DL-2 |
| K-4 | Var olan kiracılar | (a) doğal yol: sonraki kesin hak olayı · (b) önce ortam başına salt okunur sayım, sayı sıfır değilse FU32 koşucusuna iki profil dalı (kendi kipleri) · (c) FU34'e ait ayrı koşucu | **(b):** en az kod ((c) koşucunun iskeletini yeniden yazar); erişim kaybı yok, bu yüzden sayım sıfırsa o ortamda Apply koşmaz | MOD-0018 sahibi | DL-3 (kod kısmı) |
| K-5 | Kayıt satırı (registry) `MOD-0018-FU34` | (a) satır açılır (FU32 `module-id-registry.md:96` biçimi, durum `draft`) · (b) şimdilik açılmaz | **(a)**, ayrı commit, bu paketin onayından bağımsız; kimlik ön kontrolü satırsız da geçer (çıkış 0) | MOD-0018 sahibi; yazan CT · Auth | Hiçbiri (kod); kayıt düzeni |
| K-6 | Hedef tarih | (a) DL-1 2026-12-31 · (b) başka tarih | **(a)**, yalnız DL-1; DL-2 ve DL-3 bağımlılığa göre | MOD-0018 sahibi | Onay öncesi |

## Revizyon notu — rev 1.1 (2026-12-17)

Girdi: ilk sürüm (sha256 `1390b7410da204e00c72d6ea0a79f55bd57f851a3247f337230659f1914b99ea`, commit `13e8e5b72`, 546 satır `wc -l`) ve onun
bağımsız incelemesi `docs/records/reviews/MOD-0018-FU34/2026-12-17-1390b741.md` (KOŞULLU; 3 ORTA, 2 DÜŞÜK). Kod HEAD `27eea69e0`'da
main `b33340d11` ile aynıdır (`git diff --stat b33340d11 HEAD -- services frontend gateway scripts` → boş); yeni ve düzeltilen atıflar
orada `git grep -n` / `sed -n` ile ölçüldü. Değişmeyenler: künye, dilim kimlikleri (DL-1, DL-2, DL-3), K-1…K-6'nın seçenekleri ve CT
önerileri. Bu sürüm de onaysızdır ve hiçbir kodu yetkilendirmez.

| Bulgu | Önem | Kapanış | Yer |
|---|---|---|---|
| F-1 — FU32 sözleşmesi sabitlenmemiş ve eski sürüm | ORTA | FU32 rev 5.2 (sha256 `d53a023e…`, commit `7d0b6505f`, onaysız, son dar kontrolü UYGUN) sözleşme olarak sabitlendi; DL-1 kapısına "K-1 (b) seçilirse, sabitlenen FU32 sürümü (ya da onun DL-3 sözleşmesini aynen taşıyan onaylı sonraki sürüm) onaylıdır" şartı; AC-11'e bağlama deseni (`:262` somut tür adı + gerekçe yorumu, çağrı alan ya da parametre üzerinden, yerel `new` / statik çağrı `UNCLASSIFIED`) ve `ProvisionPlanAsync` fiil satırı | Module Summary "Yöntem"; Repo Scope DL-1 (`RoleGrantProfile*.cs` maddesi, yazıcı envanteri maddesi); Dependencies (iki satır); AC-11 (iv), (v); Ready-for-dev K-1 satırı; Açık kararlar DL-1 kapısı |
| F-2 — `GrantModuleWithKeysAsync` denetim yerleri ve "eksik anahtar" anlamı | ORTA | Dört denetim yeri adıyla ve HEAD satırıyla (`:224-230`, `:244-248`, `:262-265`, `:291-313`); "eksik anahtar" kuralı açık (beyanda ve katalogda yok → hata yok; beyanda var, katalogda yok → ret; katalogda var, beyanda yok → ret; boş beyan iki durum); AC-4 denetim yeri başına (i)…(v), her biri katalog fikstürüyle ve kırmızının kod nedeniyle; yeşil kalan sabotaj (yalnız `:244-248` çağrısını kaldırmak; kopya yol ikinci kez doğrular, FU31 `:1072`) kanıt olmaktan çıkarıldı, sabotaj küme denetim işlevine taşındı (FU31 AC-7 (iv) emsali); Failure Path "Eksik" kodla uyumlu | Repo Scope DL-1; Runtime Constraints "Profil sırası"; Validation Rules satır 2; Failure Path "Eksik"; AC-4; Test Expectations "Profil birim" |
| F-3 — uygulanmayan iki sabotaj | ORTA | AC-6 (ii): `Module` + `routing-load-planning` satırlarını yalnız `LoadPlanner`'ın taşıdığı fikstür; kırmızının nedeni `:622`, `:631-636`, `:642`; AC-10: sabotaj `GrantPermissionsToRolesAsync` dağıtımına (FU31 karşılığı `:358-364`) ve tüketicinin kesin okuma kapısına (`EntitlementSyncConsumer.cs:103-107`, tamamlama `:178`) taşındı; ilk sürümün sabotajlarının neden yeşil kaldığı yazıldı | AC-6; AC-10 |
| F-4 — FU32 V-3 karşılığı yok | DÜŞÜK | FU34 V-3 (CT okuması): üç paylaşılan satıra giriş (`:113-116`, `:541-543`, `:1022`) FU31 dokunuşu sayılmaz; onay kartı bilgi satırı; AC-12 (i) bu üç yeri `git diff -U0` ile ölçer | Runtime Constraints V-3; AC-12 (i); Ready-for-dev «onayla» satırı |
| F-5 — V-1 yalnız `Resource` ve `Action` | DÜŞÜK | V-1 dört alana genişledi: `Module` (Ordinal, `PutawayPickingPackingEntitlementGrantProfile.cs:178`; süzgeç `:251-257` duyarsız), `Scope = Tenant` (`:177`), `Resource`, `Action` (`:179-180`); Platform `moduleCode` ve `scope`'u yalnız kırpar (`CatalogPermissionSyncService.cs:69-70`); kural "dev katalogunda oku, farklıysa dur ve sor"; AC-4 (v) iki alanın vakası | Authorization Convention V-1; AC-4 (v); Implementation Notes "Ölçülemeyenler" |

**Sayılar.** Bulgu 5/5 kapandı (3 ORTA, 2 DÜŞÜK). Değişen AC: 5 (AC-4, AC-6, AC-10, AC-11, AC-12); AC sayısı 23 (yeni AC yok); açık karar
sayısı 6 (K-1…K-6, değişmedi); yeni CT varsayımı 1 (V-3). İnceleme kaydının üç kod atfı HEAD'de kaymıştı: `:282-290` → `:276-286`,
`:299-320` → `:291-313`, `:301-303` → `:291-293`; paket ölçülen satırları kullanır.

**Ölçülemeyenler.** Testler koşulmadı; AC-4, AC-6 (ii) ve AC-10 sabotaj hükümleri kod okumasıyla verildi. Kopya yolun beyanı ikinci kez
katalog yazımıyla doğruladığı FU31 `:1071-1073` ve FU32 rev 5.2 sözleşmesinden (kopya `ReconcileWarehouseProfileAsync` `:1063-1103`'ü
taşır) çıkarımdır; düzenek kodda yoktur. İki modülün Auth katalogundaki `Module`, `Scope`, `Resource`, `Action` değerleri ölçülmedi (V-1).
