---
id: MOD-0018-FU36
name: Employee Explicit-Grant Permission Keys
domain: platform-shared-services
service: Diten.AuthService
shell: none
golden_reference: none
entity_base: EntityBase
status: draft
owner: auth-owner
branch: chore/ct/auth-ct-01
started: 2026-12-25
target: "TBD — K-1, K-2 ve K-3 sıra kararlarından ve onaydan sonra; MOD-0251 DL-2'den önce main'de olmalı"
form_field_count: 0
parent: MOD-0018
consumer_module: [MOD-0251]
risk: "HIGH — yetki: üç yeni izin anahtarı kataloğa girer ve otomatik verme yollarının dışında tutulur; anahtarlardan biri tüm kiracının çalışan kişisel verisini açar; tohum (seed) her ortamda çalışır"
---

# MOD-0018-FU36 — Employee Explicit-Grant Permission Keys

> **Sürüm: rev 1.0 taslak (2026-12-25). ONAY YOK, KOD İZNİ YOK.** Künye `status: draft`. Onay aracı `draft` künyeli sürüme yazılan
> onay satırının kodu yetkilendirmediğini söyler (S-49, `DRAFT_WARNING`, `scripts/pack_approval.py`). Onaydan önce künye `ready-for-dev`
> yapılır; künye değişince sha256 değişir. Kod için dördü de gerekir:
> 1. bağımsız inceleme (CT-APR-02; yazandan ayrı, ipucusuz, salt okunur oturum) ve `execution/approvals/reviews.tsv` satırı, açık ENGEL yok;
> 2. sahibin (MOD-0018 sahibi) bu sürüme «onayla» sözü;
> 3. bu sürümün sha256'sına bağlı CT-APR-01 onay satırı (`execution/approvals/approvals.tsv`; yüksek risk: yetki, kiracı verisi; paketi
>    yazmamış, `high: evet` onaylayıcı);
> 4. dilimin kendi kapısı ("Açık kararlar" ilk tablosu: sıra kararları K-1, K-2, K-3 ve kaynak kararı K-6).
>
> **Kapsamın dayanağı.**
> - MOD-0251 **sürüm 9** (`execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md@e261e547c`,
>   sha256 `3eea05dece5dfb7f55169641bd60b9d7a8d9a5c55821773758d87493a6a68536`, dal `chore/ct/mg-ct-03`; main'de yok). **Bu kaynak
>   onaysızdır** (`@e261e547c:27`: "iki onaylayanın bu sürüme «onayla» sözü ve onay satırı olmadan kod yazılmaz"). İzin isteğinin
>   dayanağı kaynağın onayı değil, sahibin kararıdır:
>   - A-4 (`MOD-0251…md@e261e547c:1073`, sahip 2026-12-24): "Evet, yalnız açıkça verilen izinle. `cancel-any-draft` da kalsın";
>   - çalışma defteri `docs/roadmap/plans/four-modules-2027-01-10-work-ledger.md@bbcf42ba2:283` (sha256 `384e0c63…`): "Ö-6: evet. Üç izin
>     kataloğa girer, hiçbir role kendiliğinden verilmez."
>   İstek satırları: Ö-6 `@e261e547c:247`; izin tablosu `:577-579`; rol başına izin `:582-594` ("kiracı kendi rolüne verir, hazır rol
>   açılmaz"); A-14 `:599-600`; kiracı geneli kuralı `:312`; uçlar `:619`, `:622-623`; AC-24 `:653`; AC-51 `:680`; hesap bağı çağrısı `:291`.
>   **Kaynak sürüm değişirse bu paket yeniden ölçülür** (K-6).
> - Sahip sözü «İkisi de başlasın» (CT · Destek aktarımı, 2026-12-25): yalnız bu paket taslağının izni. Kod, commit, push ya da kayıt satırı
>   izni değildir.
>
> **DCP-002 kimlik notu.** 2026-12-25, kod tabanı origin/main `bbcf42ba2`:
> `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0018-FU36 --name "Employee Explicit-Grant Permission Keys" --parent MOD-0018`
> → `OK  MOD-0018-FU36: proven against Blueprint/registry.` (çıkış 0; CT · Auth koştu, bu yazar yeniden koşmadı).
> `git log --all --oneline -S "MOD-0018-FU36"` → boş. Keşif: `docs/records/audits/2026-12/mod-0018-fu36/DISCOVERY.txt` (sha256 `09306d1d…`,
> rapor-sha256 `35d35efa…` (`:1217`), çıkış 3 (`:1216`), main `bbcf42ba2`'de koştu; dosya bu dalda henüz commit'lenmedi). İki bulgu ve
> kararları: Implementation Notes "Keşif bulguları". Mükerrer iş yok. `execution/registries/module-id-registry.md`'de `MOD-0018-FU36`
> satırı yok (`grep -c` → 0); satır bu paketin onayıyla açılmaz (K-5).
>
> **Golden Reference kararı.** İkisi de değil. İş, Auth'un izin kataloğu ve yetki listesidir; yeni sayfa, DataTable, form, rota yok. Var
> olan rol izinleri ekranına yalnız iki fiil etiketi eklenir. `shell: none`, `golden_reference: none`, `form_field_count: 0` bilinçlidir
> (FU31 / FU33 / FU35 deseni); `data_mode` yazılmadı, yeni liste ekranı yok.
>
> **Ölçüm tabanı.** Çalışma ağacı dal `chore/ct/auth-ct-01`, HEAD `771d9f227`. Kod tabanı origin/main `bbcf42ba28b096ea7d4790b836c984aad5b23c3b`.
> `git diff HEAD origin/main -- services/Diten.AuthService` → boş: Auth kodu dalda ve main'de aynı. Bütün kod atıfları
> `git show origin/main:<yol>` ile **main**'den ölçüldü ve `dosya@bbcf42ba2:satır` biçimindedir (tam yollar Repo Scope'ta). FU32 / FU33
> paket atıfları bu dalın HEAD'indendir (`@771d9f227`). Test, derleme, `mongod` koşulmadı (sahip makineyi kullanıyor); test gerektiren
> her karar DL-1 işçisinin adımıdır ve öyle yazıldı. Ölçülemeyenler en sondadır.

## Module Summary

Üç yeni Auth izin anahtarı, **yalnız açık atamayla**:

| Anahtar | MOD-0251'de ne açar (`@e261e547c`) | `const` adı (V-1, CT önerisi) |
|---|---|---|
| `mod0251.employee.read-tenant-wide` | Bütün şirketlerde çalışma; `/me` dışındaki her kullanıcı ucunda ve onaylayıcı adaylığında öteki iznin yanında gerekir (`:577`, `:312`, `:599`) | `EmployeeReadTenantWide` |
| `mod0251.employee.cancel-any-draft` | Başkasının taslağını ve takılı isteğini nedenle iptal, `POST /drafts/{id}/cancel-any` (`:578`, `:619`) | `EmployeeCancelAnyDraft` |
| `mod0251.employee.link-account` | Profilden hesap arama ve bağlama, `POST /{id}/account-link`, `GET /{id}/account-options` (`:579`, `:622-623`) | `EmployeeLinkAccount` |

Tek dilim (DL-1) dört şey yapar:
1. Üç anahtar `ExplicitGrantOnlyPermissions`'a gerekçeli birer `const` ile girer ve `Keys` kümesine eklenir.
2. Üç anahtar Auth'un açılış tohumundaki kataloğa (`DataSeeder.BuildCanonicalPermissions`, mod0251 bloğu) girer. Kiracı kapsamlıdır
   (`Scope = Tenant`), modül kodu `mod0251`, kaynak `employee`. Tohumun mod0251 rol listelerine (`Mod0251AdminGrantKeys`,
   `Mod0251ViewerGrantKeys`) **girmez**.
3. Kapsam taban dosyası (`permission-scope-baseline.csv`) üç satır alır (ölçüm: Implementation Notes "Kapsam taban dosyası").
4. Rol izinleri ekranı iki yeni fiili (`cancel-any-draft`, `link-account`) yedi dilde söyler (ölçüm: "Yerelleştirme ölçümü").

**Hiçbir hazır role kendiliğinden verilmez:** SuperAdmin, Admin, Viewer dahil. Kiracı yöneticisi anahtarları kendi rolüne rol ekranından
elle verir. Hazır İK rolü açılmaz (MOD-0251 `:582`).

**Kullanıcı.** Kiracı yöneticisi rol izinleri ekranında "Çalışan" satırında üç yeni izni kendi dilinde görür: "Görüntüle" + "Tüm kiracı"
işareti, "Herhangi Bir Taslağı İptal Et", "Hesap Bağla" (tr). İK uzmanı, onaylayıcısı ve süreç sahibi rollerini kendisi kurar.

**Bilinen sonuç (kabul edilmiş tasarım).** MOD-0251 DL-2 ile birlikte HCM her kullanıcı ucunda `read-tenant-wide` arar (`:312`). Bu paket o
anahtarı kimseye vermediği için, izin elle verilene kadar Admin ve Viewer (geliştirme ortamının tohum kiracısında 14 mod0251 anahtarlı
Admin dahil) çalışan listesini **boş** görür ve onaylayıcı adayı olmaz. Bu MOD-0251'in A-14 kararıdır (`:599-600`), hata değildir. SuperAdmin
de (platform hesabı dahil) anahtarı ancak açık atamayla alır (Implementation Notes "SuperAdmin ölçümü").

## Ownership and Boundaries

**Kapsam içi (MOD-0018 sahibi yazar ve kabul eder):**

- `ExplicitGrantOnlyPermissions.cs`'e üç gerekçeli `const` ve `Keys` kümesine bir satır ekleme. Yalnız ekleme: var olan anahtarların
  hiçbir satırı değişmez.
- `DataSeeder.cs`'in `BuildCanonicalPermissions` bloğuna bir yorum ve üç katalog satırı. Yalnız ekleme.
- `permission-scope-baseline.csv`'ye üç satır.
- Rol izinleri ekranının fiil köprüsüne iki giriş ve yedi `RoleAssignmentsIndex.{lang}.resx` dosyasına ikişer satır.
- Testler: anahtar kümesi, üç otomatik yol, açık atama, tohum kataloğu, tohum rol listeleri, gerçek Mongo'da tohum, sayı sabitleyen iki test.

**Kapsam dışı (değişmez):**

- **MOD-0251 ve HCM kodu** (`services/Diten.HcmService/**`): uçların `[HasPermission]` satırları, kiracı geneli denetimi, MOD-0251 paketi.
  Bu paket HCM'e yazmaz (XMC-001).
- **Modül manifesti** `services/Diten.Platform/src/Diten.Platform.Application/Features/HumanCapital/SelfRegistration/HcmEmployeeMasterManifestProvider.cs`
  (MOD-0251 Ö-9): başka modülün dosyasıdır (XMC-001); bu paket ona dokunmaz. Auth'un manifestsiz çalıştığı ölçüldü (Dependencies).
- **Ö-7 hesap–kişi bağı ve Çalışan rolü:** başka ekip üyesine devredildi (`work-ledger.md@bbcf42ba2:234`). Bu paket bağı, rolü ya da
  kullanıcı kaydını değiştirmez.
- **Ö-3** (servis kitleleri, onaylayıcı adayları ucu): MOD-0251'in ayrı Auth isteğidir; bu pakette değildir.
- Varsayılan rol şablonu (`DefaultRolePermissionTemplate.cs`), tam katalog servisi, hak eşitlemesi, açık atama işleyicisi: içerik olarak
  değişmez; üçü `Keys`'i zaten okur.
- Tohumun mod0251 rol listeleri ve atama yöntemleri (`DataSeeder.cs@bbcf42ba2:33-56`, `:1221-1245`): değişmez.
- Rol ekranının etiket kuralı (`perm-label.js`) ve etiket defteri (`docs/roadmap/backlog/role-permission-label-ledger.md`): değişmez.
- Canlı ortam: bu paket canlıya elle hiçbir şey yazmaz. Kiracı rollerine canlıda izin vermek ayrı sahip iznidir (K-7).
- Gateway (`ocelot.json`): rota istenmez.

## Owned Objects

| Nesne | Yer | Not |
|---|---|---|
| `ExplicitGrantOnlyPermissions.EmployeeReadTenantWide` = `"mod0251.employee.read-tenant-wide"` | Auth `Domain/Authorization/ExplicitGrantOnlyPermissions.cs` | Gerekçe yorumu Authorization Convention'da |
| `ExplicitGrantOnlyPermissions.EmployeeCancelAnyDraft` = `"mod0251.employee.cancel-any-draft"` | aynı dosya | aynı |
| `ExplicitGrantOnlyPermissions.EmployeeLinkAccount` = `"mod0251.employee.link-account"` | aynı dosya | aynı |
| Üç katalog satırı (`Permission`, `IsSystem = true`, `Scope = Tenant`, `Module = mod0251`) | Auth `Persistence/Seed/DataSeeder.cs` → Mongo `permissions` | Açılışta, yoksa eklenir (`DataSeeder.cs@bbcf42ba2:240-245`) |
| Üç kapsam taban satırı (`,0`) | `tests/…/Authorization/permission-scope-baseline.csv` | Test girdisi |
| İki fiil köprüsü girişi ve `ActionVerb_CancelAnyDraft`, `ActionVerb_LinkAccount` (7 dil) | Web `Views/Governance/RoleAssignments/_IndexL10n.cshtml`, `Resources/Views/Governance/RoleAssignments/RoleAssignmentsIndex.{lang}.resx` | Kullanıcıya görünen metin |

**Yazma komutu yok.** Yeni CQRS komutu, işleyici, uç ya da ekran yoktur. Bu paket hiçbir `RolePermission` satırı yazmaz. Anahtarların
açık ataması var olan `AssignPermissionCommand` yoludur (`POST api/roles/{id}/permissions`); bu paket onu değiştirmez.

## Entity Fields

Yeni varlık ya da alan yok. Künyedeki `EntityBase` FU33 / FU35 desenidir. Dokunulan tek kalıcı nesne var olan `Permission`'dır; o
`GlobalEntityBase`'dir (`Permission.cs@bbcf42ba2:18`), yani kiracısız global katalog satırıdır. Kullanılan alanlar: `Key`, `Module`,
`Resource`, `Action`, `DisplayName`, `Description`, `IsSystem`, `Scope`. Anahtar ham argümanlardan küçük harfle kurulur, `Resource` /
`Action` biçim düzelticiden geçer, `Scope` modülden türetilir (`Permission.cs@bbcf42ba2:52-63`): `ClassifyScope("mod0251")` → `Tenant`,
çünkü `PlatformAdminModules` yalnız `platform` ve `reference-data`'dır (`DefaultRolePermissionTemplate.cs@bbcf42ba2:44-45`, `:91-92`).

## Repo Scope

Kök: `services/Diten.AuthService/` ve `frontend/Diten.Web/`. Dilim dışında hiçbir dosya değişmez (AC-13). Teslim kaydı
(`docs/records/**`) kapsam ölçümüne girmez: ölçüm `git diff --name-only <taban>...HEAD -- . ':(exclude)docs/records'` komutudur
(FU35 deseni).

**Auth üretim kodu:**

- `services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/ExplicitGrantOnlyPermissions.cs`
  - Üç `const`, son `const`'tan (`ContactReadAll`, `@bbcf42ba2:132-136`) sonra. Her biri İngilizce gerekçeli XML yorumu taşır (öz:
    Authorization Convention). Desen `LeaveAdminRequestsRead` / `LeaveEntitlementsRead` (`:89-100`).
  - `Keys` kümesine (`:138-145`) **yeni bir satır**, son satırın (`:144`) **önüne** eklenir, tam metni:
    `            EmployeeReadTenantWide, EmployeeCancelAnyDraft, EmployeeLinkAccount,` (12 boşluk). Böylece var olan satır değişmez,
    fark yalnız eklemedir (AC-1 (v)). Bu satır S-1 sabotajının çapasıdır.
  - Sınıf açıklaması (`:3-7`) ve var olan satırlar değişmez.
- `services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/DataSeeder.cs`
  - **Yalnız** `BuildCanonicalPermissions` bloğunda, `:661` (`view_status_history` satırı) ile `:662` (`data_quality` satırı) arasına bir
    yorum ve üç satır (V-2, CT önerisi):

    ```csharp
            // MOD-0018-FU36 (MOD-0251 Ö-6; owner decision A-4, 2026-12-24) — three EXPLICIT-GRANT-ONLY keys
            // (ExplicitGrantOnlyPermissions): seeded into the catalog so an authorized person can assign them. They are NOT in
            // Mod0251AdminGrantKeys / Mod0251ViewerGrantKeys, and no automatic pathway grants them.
            new("mod0251", "employee", "read-tenant-wide", "Read Employees Tenant-Wide", "Permission to work with MOD-0251 employee records in every legal entity of the tenant (explicit grant only; never granted automatically)"),
            new("mod0251", "employee", "cancel-any-draft", "Cancel Any Employee Draft", "Permission to cancel another user's MOD-0251 employee draft or stalled hire request with a reason (explicit grant only; never granted automatically)"),
            new("mod0251", "employee", "link-account", "Link Employee Account", "Permission to search for and link a user account to a MOD-0251 employee from the profile (explicit grant only; never granted automatically)"),
    ```

  - `Mod0251AdminGrantKeys` (`:33-49`), `Mod0251ViewerGrantKeys` (`:51-56`), `AssignMod0251ModuleGrantsAsync` (`:1221-1233`),
    `AssignModuleGrantsAsync` (`:1247-1275`) ve dosyanın başka hiçbir satırı değişmez. `DataSeeder.cs` farkında `-` ile başlayan satır yoktur.

**Auth testleri** (`services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/`):

- `Roles/EmployeeExplicitGrantPermissionTests.cs` — **yeni.** Emsal `Roles/LeaveExplicitGrantPermissionTests.cs` (şablon ve küme,
  `@bbcf42ba2:29-73`); üç otomatik yol ve açık atama için `Roles/SupplierPortalExplicitGrantPermissionTests.cs` vakaları (a) `:70-90`,
  (b) `:92-113`, (c) `:115-144`, (d) `:146-185` ve elle yazılmış depoları (`:187-266`; Moq yok). Anahtarlar testte harfiyen yazılır, `const`'tan
  okunmaz. Kapsadığı maddeler: AC-1…AC-5.
- `Authorization/EmployeeExplicitGrantPermissionSeedTests.cs` — **yeni.** Emsal `Authorization/AccountContactReadAllPermissionSeedTests.cs`
  (`@bbcf42ba2:13-70`, üretim tohum kataloğunu okur) ve tohum listesini yansıma (reflection) ile okuyan
  `Authorization/BrandsExportPermissionSeedTests.cs:43-45`. Kapsadığı maddeler: AC-6, AC-7.
- `Roles/EmployeeExplicitGrantSeedMongoTests.cs` — **yeni**, gerçek Mongo. Emsal `Roles/DefaultRoleTemplateOnceTests.cs`
  (`[Trait("Category", "Mongo")]`, `AccountKindAcceptance.AuthTestHost`, kendi geçici `mongod`'u; `@bbcf42ba2:19-37`, taze veritabanı `:221`).
  27017 yasak; sahte ya da bellek içi depo bu maddeyi kapatmaz; test atlanmaz. Kapsadığı madde: AC-8.
- `Authorization/permission-scope-baseline.csv` — üç satır: `mod0251.employee.cancel-any-draft,0` (`attach_evidence` `:147`'den sonra),
  `mod0251.employee.link-account,0` ve `mod0251.employee.read-tenant-wide,0` (`export` `:152`'den sonra). Sıra önerisidir; test sırayı ölçmez.
- `Users/AccountKindTests.cs` — yorum bloğuna (`:55-61`) bir satır, test adı (`:63`, "seventeen" → yeni sayının İngilizce adı), üç
  `Contains` satırı, sayı (`:85`). Sayı kuralı: AC-11.
- `Roles/SupplierPortalExplicitGrantPermissionTests.cs:65` — yalnız sayı ve bir satır yorum. Dosya MOD-0360-FU01'in testidir ama Auth
  projesindedir; başka satırı değişmez.

**Web (rol izinleri ekranı fiilleri):**

- `frontend/Diten.Web/Views/Governance/RoleAssignments/_IndexL10n.cshtml` — `ActionVerbs` sözlüğüne (`@bbcf42ba2:167-302`) iki giriş:
  `["cancel-any-draft"] = Localizer["ActionVerb_CancelAnyDraft"].Value` (öneri yer `["cancel"]` `:200`'ün yanı) ve
  `["link-account"] = Localizer["ActionVerb_LinkAccount"].Value` (öneri yer `["link"]` `:260`'ın yanı). Başka sözlük değişmez.
- `frontend/Diten.Web/Resources/Views/Governance/RoleAssignments/RoleAssignmentsIndex.{en,tr,fr,es,zh,ar,ru}.resx` — her birine
  `ActionVerb_CancelAnyDraft` ve `ActionVerb_LinkAccount` (değerler Authorization Convention "Fiil etiketleri"). Öneri yer: `ActionVerb_Cancel`
  ve `ActionVerb_Link` satırlarının yanı (tr `:86`, `:132`).
- Etiket defteri (`docs/roadmap/backlog/role-permission-label-ledger.md`) değişmez: defter fiil satırı taşıyamaz (Implementation Notes).

## Protected Paths

- `.antigravity/**`, `AGENTS.md`, `CLAUDE.md` — kullanıcı onayı olmadan değişmez.
- `gateway/Diten.ApiGateway/ocelot.json` — yalnız `integration-agent`.
- `execution/registries/module-id-registry.md` — K-5 sözü olmadan yazılmaz.
- `execution/approvals/approvals.tsv`, `execution/approvals/reviews.tsv` — yalnız araçla, ekleme olarak.
- `services/Diten.HcmService/**`, `services/Diten.Platform/**` (`HcmEmployeeMasterManifestProvider.cs` dahil) — başka modülün; XMC-001.
- `services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/DefaultRolePermissionTemplate.cs`,
  `…/Application/Common/Services/FullCatalogPermissionGrantService.cs`, `…/Application/Common/Services/EntitlementPermissionSyncService.cs`,
  `…/Application/Features/Roles/Handlers/CommandHandlers/AssignPermissionCommandHandler.cs` — değişmez. Bir istisna: S-6 sabotajı
  `AssignPermissionCommandHandler.cs`'e geçici olarak uygulanır ve geri alınır; teslim farkında bu dosya yoktur.
- `DataSeeder.cs`'in katalog bloğu dışındaki her satırı; özellikle `Mod0251AdminGrantKeys`, `Mod0251ViewerGrantKeys` ve mod0251 atama
  yöntemleri (S-2 ve S-3 sabotajları bunlara geçici uygulanır ve geri alınır).
- `ExplicitGrantOnlyPermissions.cs`'in var olan anahtarları ve sınıf açıklaması.
- `frontend/Diten.Web/wwwroot/assets/js/Governance/RoleAssignments/perm-label.js`, `docs/roadmap/backlog/role-permission-label-ledger.md`.
- Paketler: MOD-0251 (HCM hattı), MOD-0018-FU32, MOD-0018-FU33, MOD-0149-FU03.
- `docs/records/**` — commit'ten sonra değişmez.

## Dependencies

| Bağımlılık | Durum (main `bbcf42ba2`) |
|---|---|
| Paket onayı (CT-APR-02, «onayla», CT-APR-01) | Yok |
| Sahip kararı: üç anahtar, yalnız açık atama | **Var:** A-4 (`MOD-0251…md@e261e547c:1073`) ve defter `@bbcf42ba2:283`. Kaynak paketin kendisi onaysız (K-6) |
| Ö-7 ile sıra (aynı kimlik servisi dosyaları; `work-ledger.md@bbcf42ba2:233-234`) | **Karar yok** (K-1) |
| FU33 DL-1 ile sıra (aynı `ExplicitGrantOnlyPermissions.cs`, aynı iki sayı testi) | Plan: önce FU32 / FU33, sonra FU36. FU33 `rev 1.1` (sha256 `8c42a907…`) bu dalda onaylı (`approvals.tsv@771d9f227:180`, 2026-12-18); main'de onay satırı ve kodu yok. FU36'nın FU33'ü bekleyip beklemediği K-2 |
| FU32 ile sıra | FU32 `ExplicitGrantOnlyPermissions`'a anahtar eklemez (`MOD-0018-FU32…md@771d9f227:1027`), `DataSeeder.cs`'i değiştirmez (`:605` yasak listesi). Tek ortak dosya `RoleAssignments/_IndexL10n.cshtml`: FU32 `RoleNames` sözlüğüne, FU36 `ActionVerbs` sözlüğüne yazar (`:103`, `:483`); yalnız metin birleşmesi |
| MOD-0149-FU03 ile sıra (aynı katalog dosyası) | **Karar yok** (K-3). FU03 taslağı `DataSeeder.cs`'e dört satır yazar (`MOD-0149-FU03…md@f0e2f6fbb:335`, `:393`); defter "sıra FU06, sonra bu iş… sahibin kararı bekleniyor" (`work-ledger.md@bbcf42ba2:374`) |
| HCM manifesti (MOD-0251 Ö-9) | **DL-1 için gerekmez.** Ölçüm: tohum satırı manifest beklemeden yazılır (`DataSeeder.cs@bbcf42ba2:240-245`); tohum satırı `IsSystem = true` (`Permission.cs@bbcf42ba2:62`) ve katalog silme eşitlemesi sistem satırını silmez (`InternalPermissionsController.cs@bbcf42ba2:177`, `:202`); açık atama yalnız katalog satırı ve kiracı kapsamı ister (`AssignPermissionCommandHandler.cs@bbcf42ba2:51`, `:65-69`). Bugünkü manifest yalnız `view` ve `create_draft` bildirir (`HcmEmployeeMasterManifestProvider.cs@bbcf42ba2:21-22`). Ö-9 ile tek bağ dağıtım sırasıdır (Runtime Constraints) |
| MOD-0251 DL-2 / DL-3 / DL-8 bu anahtarları bekler | Tersi yönde bağımlılık: MOD-0251 Ö-6 satırı (`@e261e547c:247`) bu paketi DL-2, DL-3, DL-8'in önüne koyar. Bugün HCM kodunda üç anahtar yok (`git grep` `services/` → 0) |
| l10n-agent'ın beş dil metni (fr, es, zh, ar, ru) | Yazılmadı; yolu K-4 |
| Gerçek Mongo test ana makinesi | Var: `AccountKindAcceptance.AuthTestHost` (kendi `mongod`'u). CI satırı: `service-tests.yml@bbcf42ba2:71` (Auth Application testleri) |

## Runtime Constraints

**Var olan kiracılar ve var olan veritabanı (ölçüm, kod).** Auth her açılışta tohumu koşar ve tohum her ortamda çalışır ("this is the
SYSTEM seed only: permissions, roles, role templates and grants, in every environment", `DataSeeder.cs@bbcf42ba2:135-139`). DL-1'li Auth
sürümünün ilk açılışında:
1. **Katalog:** üç satır, anahtarı yoksa eklenir; varsa dokunulmaz (`:240-245`). İkinci açılış yeni satır eklemez (idempotent).
2. **Tohum kiracısının hazır rolleri** (`00000000-…-0001`; `:26`): SuperAdmin, Admin, Viewer şablonu **yalnız yaratıldıkları açılışta**
   alır (`AssignBaselineAsync` `:1191-1219`; `DefaultRoleProvisioningRule.GrantsFor` var olan role boş döner,
   `DefaultRoleProvisioningRule.cs@bbcf42ba2:26-27`). Var olan rollere bu yoldan bir şey eklenmez.
3. **Tohumun mod0251 ataması** (`AssignMod0251ModuleGrantsAsync`, `:1221-1233`) **her açılışta** koşar ve var olan Admin / Viewer'a eksik
   satırı ekler (`AssignModuleGrantsAsync` `:1247-1275`, ekleme `:1273`). Süzgeci yalnız anahtar listesidir; `ExplicitGrantOnlyPermissions`'a
   **bakmaz**. Üç anahtar listelerde olmadığı için eklenmez. Bu yüzden listeler AC-7 ile korunur: bir anahtar listeye girerse sonraki
   açılışta her ortamın tohum kiracısında Admin / Viewer'a `Module` satırı yazılır ve liste onu durdurmaz (S-2, S-3).
4. **Öteki kiracılar:** tohumun öteki adımları sabit listelerle çalışır ve mod0251 taşımaz (`git grep -i mod0251` Auth `src` → yalnız
   `DataSeeder.cs`). Yeni kiracı rolleri şablonla kurulur; şablon listeyi okur (`DefaultRolePermissionTemplate.cs@bbcf42ba2:203-205`).

Sonuç: **katalog satırı eklenir, kimsenin rolü değişmez.** AC-8 bunu gerçek Mongo'da ölçer. Kiracılar izni rol ekranından elle verir.

**Eşzamanlı açılış.** İki Auth aynı anda açılırsa ikisi de "yok" görüp ekleyebilir; anahtar dizini benzersizdir
(`PermissionRepository.cs@bbcf42ba2:29` yorumu) ve ikinci ekleme reddedilir. Tohum adımları tek `try` içindedir; hata o örnekte kalan
adımları atlar ve tür adıyla yazılır (`DataSeeder.cs@bbcf42ba2:208-212`); öteki örnek tamamlar. Bu, var olan 14 mod0251 satırı ve bütün
katalog için bugünkü davranıştır; bu paket değiştirmez.

**Dağıtım sırası (FU33 / MOD-0140 deseni).** Her ortamda (dev, test, canlı) FU36'lı Auth sürümü, HCM manifestinde (Ö-9) üç anahtardan
birini bildiren ilk Platform sürümünden **önce** dağıtılır. Neden: sıra ters olursa ve tohum satırı yoksa Platform eşitlemesi anahtarı
yeni satır olarak yaratır, tam katalog yolu onu SuperAdmin'e verir (`InternalPermissionsController.cs@bbcf42ba2:80-96`) ve hak eşitlemesi
sayfa eylemiyse Admin'e verir. Liste sonradan gelse bile var olan satırı silmez (sınıf açıklaması, `ExplicitGrantOnlyPermissions.cs@bbcf42ba2:3-7`;
FU33 aynı kuralı yazar). FU36 tohum satırını ve listeyi **aynı** sürümde taşıdığı için Auth tarafında aradaki bir boşluk yoktur. AC-15 ölçer.

**Modül etiketinin oynaması (bilgi, bu paketin sonucu değil).** Ö-9 manifesti üç anahtarı `HCM-EMPLOYEE-MASTER` koduyla bildirirse eşitleme
var olan satırın `Module`'ünü `hcm-employee-master` yapar (`InternalPermissionsController.cs@bbcf42ba2:140-143`), tohum her açılışta
`mod0251`'e geri çeker (`DataSeeder.cs@bbcf42ba2:994-1013`). Bu bugün `view` ve `create_draft` için de geçerlidir. Kapsam (`Scope`) bundan
etkilenmez. Ö-9 sahibine bilgi (Follow-up).

**HCM'de bilinen sonuç.** Module Summary "Bilinen sonuç". HCM'nin izin işleyicisi yalnız tam claim eşleşmesine bakar; SuperAdmin kısayolu
ya da joker yoktur (`HcmService.Infrastructure/Authorization/PermissionAuthorizationHandler.cs@bbcf42ba2:12-30`). Yani anahtarsız SuperAdmin
de HCM'de anahtarsız kullanıcı gibi davranılır (MOD-0251'in kurduğu kurala göre boş liste / 404).

**Token bayatlığı.** Elle verilen izin kullanıcının tokenına bir sonraki tokenda girer (açık atama rol sürümünü artırır,
`AssignPermissionCommandHandler.cs@bbcf42ba2:89-90`).

## Layout & Shell Contract

`shell: none`. Yeni `.cshtml` sayfası yok; yazılacak `Layout = "..."` satırı yok. Değişen `RoleAssignments/_IndexL10n.cshtml` kısmi
görünümdür; yalnız `ActionVerbs` sözlüğüne iki giriş eklenir, düzen satırı yoktur ve değişmez.

## Backend File Convention

CQRS komut / sorgu / işleyici / doğrulayıcı yoktur (yeni yazma komutu yok). Golden Reference klasör yapısı uygulanmaz. Emsaller:
- liste: `Domain/Authorization/ExplicitGrantOnlyPermissions.cs`'e `const` + `Keys` (PR #466 deseni; MOD-0280-FU02 DL-0, MOD-0149-FU02);
- katalog: `Persistence/Seed/DataSeeder.cs` `BuildCanonicalPermissions` satırı (MOD-0149-FU02 `crm.account.read-all`, `@bbcf42ba2:521-524`).

Testler `tests/Diten.AuthService.Application.Tests/Roles/`, `Authorization/` ve `Users/` altındadır.

## Frontend File Contract

Yeni sayfa, JS ya da CSS yok. Yalnız rol izinleri ekranının fiil köprüsü (`_IndexL10n.cshtml`, iki giriş) ve yedi
`RoleAssignmentsIndex.{lang}.resx` dosyası (ikişer anahtar) değişir. Kullanıcıya görünen metin hardcoded değildir. Tohumdaki İngilizce
`DisplayName` / `Description` yalnız katalog meta verisidir; ekran etiketi anahtardan türetir, saklı `DisplayName`'i göstermez
(`wwwroot/assets/js/Governance/RoleAssignments/index.js@bbcf42ba2:52`).

## Validation Rules

| Kural | Nerede | Sonuç |
|---|---|---|
| Üç anahtar `Keys`'te, büyük-küçük harf duyarsız | `ExplicitGrantOnlyPermissions.Keys` (`OrdinalIgnoreCase`, `@bbcf42ba2:139`) | `MOD0251.EMPLOYEE.LINK-ACCOUNT` de süzülür |
| Kardeşler listede değil (`mod0251.employee.view`, `.search`, `.approve`, `.change_status`, `.create_draft`) | aynı | Kardeşler bugünkü gibi kalır |
| Anahtar biçimi: küçük harf, `-` ayraçlı, üç bölüm | `permission-key-standard.md` §1; Tier 3 eylem MOD-0251'de kayıtlı (§5) | Üç anahtar uyar; var olan alt çizgili 14 anahtar yeniden adlandırılmaz (MOD-0251 `:565`) |
| Kapsam `Tenant` | `ClassifyScope("mod0251")` | Kiracı rolüne açıkça atanabilir (`IsTenantAssignable`, `DefaultRolePermissionTemplate.cs@bbcf42ba2:253-255`) |
| İnsan rolüne verilebilir | `CanBeGrantedToHumanRole` (`:262`) | Üç anahtar insan dışı listede değil; açık atama 403 vermez |
| Otomatik yolların hiçbiri yazmaz | şablon `:204`, tam katalog `FullCatalogPermissionGrantService.cs@bbcf42ba2:39-46`, hak eşitlemesi `EntitlementPermissionSyncService.cs@bbcf42ba2:349-351` | Satır yok |
| Tohum mod0251 listeleri ∩ `Keys` = ∅ | AC-7 (tohum listeleri listeyi okumaz) | Statik ve davranış testi |
| Kiracı | açık atama çağıranın kiracısıyla yazar (`AssignPermissionCommandHandler.cs@bbcf42ba2:47`, `:81-82`) | Kiracılar arası satır yok; başka kiracının rolü 404 |

## Failure Path to Verify

- **Mükerrer:** Auth ikinci kez açılır → yeni katalog satırı yok (AC-8). Aynı anahtar aynı role ikinci kez açıkça verilir → 409
  `PermissionAlreadyGranted`, denetim satırı yok (`AssignPermissionCommandHandler.cs@bbcf42ba2:75-77`, `:84-86`).
- **Eksik:** katalog satırı yoksa (ör. eski Auth sürümü) açık atama kiracı bağlamında 403 `PermissionNotTenantAssignable` döner (`:65-69`).
  FU36 dağıtıldıktan sonra bu yol kapanır.
- **Yetkisiz:** rol ekranında izin vermek var olan yetkiyi ister (bu paket değiştirmez). HCM tarafında anahtarsız kullanıcının
  davranışı MOD-0251'indir (boş liste, 404).
- **Eşzamanlılık:** iki Auth aynı anda açılır → benzersiz anahtar dizini ikinci eklemeyi reddeder (Runtime Constraints). İki yönetici
  aynı anda aynı izni verir → biri 204, öteki 409 (`:79-87`).
- **Sıra bozulması:** Ö-9 manifesti FU36'dan önce dağıtılır → SuperAdmin / Admin satırı oluşabilir ve kendiliğinden silinmez. AC-15 ölçer;
  bulunan satır rol ekranından denetimli yolla kaldırılır ve kayda yazılır.
- **Tohum listesine sızma:** bir anahtar `Mod0251AdminGrantKeys` ya da `Mod0251ViewerGrantKeys`'e eklenir → AC-7 ve AC-8 kırmızı (S-2, S-3).
- **Kiracılar arası:** A kiracısında verilen izin B'nin rollerine dokunmaz (AC-5 (iii)).

## Authorization Convention

**Üç `const` (gerekçe yorumu kod için zorunlu; metin CT önerisi, İngilizce, var olan yorumların dilinde).**

| `const` | Anahtar | Gerekçe (XML yorumunun özü) |
|---|---|---|
| `EmployeeReadTenantWide` | `mod0251.employee.read-tenant-wide` | MOD-0018-FU36 (MOD-0251 Ö-6, A-4) — working with employee records in every legal entity of the tenant. MOD-0251 asks for it on every user endpoint beside the function key and for HR approver candidacy; it reads the personal data of the whole tenant's workforce. If the default role template, the SuperAdmin full-catalog path or the module-entitlement sync handed it out, every Admin and Viewer would read every employee and become an approver candidate. A person grants it explicitly (owner decision A-4, 2026-12-24). |
| `EmployeeCancelAnyDraft` | `mod0251.employee.cancel-any-draft` | MOD-0018-FU36 (MOD-0251 Ö-6, A-4) — cancelling ANOTHER user's employee draft or stalled hire request, with a reason (HR process owner). It overrides draft ownership, so by explicit assignment only (same decision). |
| `EmployeeLinkAccount` | `mod0251.employee.link-account` | MOD-0018-FU36 (MOD-0251 Ö-6, A-4) — linking a user account to an employee from the profile. The link decides whose employment record a login is tied to; by explicit assignment only (same decision). |

`Keys` kümesine üç ad eklenir. Toplam = taban + 3 (AC-11).

**Rol → anahtar (beklenen kümeler buradan gelir):**

| Rol | Üç anahtardan aldığı | Nasıl |
|---|---|---|
| SuperAdmin (tohum kiracısı; platform hesabı aynı kiracıda) | Hiçbiri | Şablon `Keys`'i süzer (`:204`, `:210`); tam katalog yolu süzer (`:39`); token yalnız rol satırlarından kurulur |
| Admin (her kiracı) | Hiçbiri | Şablon: `mod0251` `AdminModules`'te değil (`:66`) ve liste süzer; tohum mod0251 listesinde yok; hak eşitlemesi süzer |
| Viewer (her kiracı) | Hiçbiri | Şablon: eylem `read` değil (`:231`) ve liste süzer; tohum mod0251 listesinde yok |
| Kiracının kendi rolleri (İK uzmanı, onaylayıcısı, süreç sahibi — MOD-0251 `:584-594`) | Kiracı yöneticisinin verdikleri | Yalnız `POST api/roles/{id}/permissions` (`GrantSource = Manual`) |

**Kapsam sınırı:** anahtarlar kiracı kapsamlıdır; `platform.*` değildir. Platform bağlamındaki açık atama kiracı-kapsam denetiminden
muaftır (`AssignPermissionCommandHandler.cs@bbcf42ba2:65`); bu da bir kişinin açık atamasıdır ve paket onu değiştirmez.

**Fiil etiketleri (rol izinleri ekranı; `RoleAssignmentsIndex.{lang}.resx`):**

| Anahtar (resx) | Köprü kodu | en | tr | fr, es, zh, ar, ru |
|---|---|---|---|---|
| `ActionVerb_CancelAnyDraft` | `cancel-any-draft` | Cancel Any Draft | Herhangi Bir Taslağı İptal Et | **Açık madde:** l10n-agent yazar (K-4); İngilizce kopya olamaz |
| `ActionVerb_LinkAccount` | `link-account` | Link Account | Hesap Bağla | **Açık madde:** l10n-agent yazar (K-4) |

`read-tenant-wide` yeni anahtar istemez: ekran onu "read" fiili + "Tüm kiracı" işareti olarak ayırır (`perm-label.js@bbcf42ba2:126`,
`:240-244`; `ScopeLabel_TenantWide`, `_IndexL10n.cshtml@bbcf42ba2:101-103`). Satır adı "Çalışan" (`Nav.Page.EMPLOYEE`,
`SharedResource.tr.resx@bbcf42ba2:974`) zaten vardır. Kiracı ekranı olduğu için 7 dil zorunludur (`localization-standard.md` §1);
bir dil eksikse dilim bitmemiştir.

## Gateway / API Routing Decision

Gerekmez. Yeni uç yok. Açık atama var olan `POST /api/roles/{id}/permissions` (Auth) rotasını kullanır. Bu paket `ocelot.json`'a yazmaz.

## Acceptance Criteria

Ürün davranışı maddelerinin sabotajı **üretim kodunda** yapılır ve teslim kaydında "çapa bir kez · taban yeşil · boz · adı verilen test
kırmızı · geri koy · yeşil" biçiminde gösterilir. Her sabotajın çapası uygulanmadan önce `grep -c -x -F '<tam satır>' <dosya>` (ya da
belirtilen `grep -c`) ile **1** ölçülür; 1 değilse sabotaj uygulanmaz, işçi durur ve sorar. Testler üretim sınıflarını çağırır:
`ExplicitGrantOnlyPermissions`, `DefaultRolePermissionTemplate`, `FullCatalogPermissionGrantService`, `EntitlementPermissionSyncService`,
`AssignPermissionCommandHandler`, `DataSeeder`. Beklenen kümeler yalnız Authorization Convention tablolarından gelir.

**DL-1:**

- [ ] AC-1 (zorunlu) — Liste:
  - (i) `EmployeeReadTenantWide`, `EmployeeCancelAnyDraft`, `EmployeeLinkAccount` tam adları ve değerleriyle vardır;
  - (ii) `Keys` üçünü büyük-küçük harf duyarsız içerir;
  - (iii) `Keys.Count == taban + 3` (AC-11);
  - (iv) kardeşleri içermez: `mod0251.employee.view`, `.search`, `.approve`, `.change_status`, `.create_draft`;
  - (v) `ExplicitGrantOnlyPermissions.cs` farkında `-` ile başlayan satır yoktur.

  **S-1 (zorunlu):** çapa `            EmployeeReadTenantWide, EmployeeCancelAnyDraft, EmployeeLinkAccount,` (tam satır) →
  `            EmployeeReadTenantWide, EmployeeCancelAnyDraft,` yapılır. Beklenen kırmızı: (ii) ve (iii), AC-11'in iki sayı testi, AC-2…AC-4'ün
  `link-account` vakaları, AC-6'nın "explicit grant only" vakası.
- [ ] AC-2 (zorunlu) — Varsayılan şablon: `SelectFor` SuperAdmin, Admin ve Viewer için üç anahtarı döndürmez. Vaka boş geçmesin diye
  Leave emsalindeki gibi (`LeaveExplicitGrantPermissionTests.cs@bbcf42ba2:15-24`, `:33-50`) anahtarlar Admin'in eriştiği bir modülle
  (`moduleOverride: "access-governance"`, `Scope = Tenant`) kurulur; yanındaki sıradan kardeş SuperAdmin ve Admin'de **vardır**. Viewer
  vakası bugün eylem kuralıyla zaten kapalıdır (eylem `read` değil); bu vaka listeyi değil şablonu korur ve teslim kaydında böyle yazılır.
  Ayrıca üretim tohum kataloğuyla (`DataSeeder.BuildCanonicalPermissions()`) üç rolün hiçbiri üç anahtarı almaz. S-1 SuperAdmin ve Admin
  vakalarını kırmızı yapar.
- [ ] AC-3 (zorunlu) — Tam katalog: `GrantToFullCatalogRolesAsync` üç anahtar için satır yazmaz; kardeş için yazar (emsal
  `SupplierPortalExplicitGrantPermissionTests.cs@bbcf42ba2:92-113`). S-1 `link-account` vakasını kırmızı yapar.
- [ ] AC-4 (zorunlu) — Hak eşitlemesi: `GrantModuleWithKeysAsync(tenant, "hcm-employee-master", [view, create_draft, üç anahtar])` Admin'e
  ve Viewer'a üç anahtarı vermez; kardeş en az Admin'e gider (kontrol vakası; tam sonuç üretim davranışından ölçülür, emsal `:115-144`).
  S-1 `link-account` vakasını kırmızı yapar.
- [ ] AC-5 (zorunlu) — Açık atama:
  - (i) `AssignPermissionCommandHandler` her anahtarı kiracının bir rolüne verir: 204, `GrantSource = Manual` satırı, aktör kişi, tam bir
    `role_permission_granted` (emsal `:146-185`);
  - (ii) aynı atama ikinci kez 409 döner, yeni denetim satırı yazılmaz;
  - (iii) A kiracısının bağlamında B kiracısının rol kimliğiyle atama 404 döner ve satır yazılmaz.

  **S-6:** çapa `        var held = await _rolePermissionRepository.GetByRoleAsync(request.RoleId, _tenantContext.TenantId, ct);`
  (`AssignPermissionCommandHandler.cs@bbcf42ba2:75`, ölçüldü: 1) önüne `ExplicitGrantOnlyPermissions.Keys.Contains(permission!.Key)` ise
  403 döndüren bir satır eklenir → (i) kırmızı. Geri alınır; teslim farkında bu dosya yoktur.
- [ ] AC-6 (zorunlu) — Tohum kataloğu: her anahtar `BuildCanonicalPermissions()`'ta **tek** satırdır; `Scope = Tenant`, `Module = "mod0251"`,
  `Resource = "employee"`, `Action` = `read-tenant-wide` / `cancel-any-draft` / `link-account`, `IsSystem = true`, açıklama boş değil ve Türkçe
  harf içermez, `CanBeGrantedToHumanRole` doğru, anahtar `Keys`'te (emsal `AccountContactReadAllPermissionSeedTests.cs@bbcf42ba2:21-44`).
  **S-4:** çapa `"link-account"` (`grep -c '"link-account"' DataSeeder.cs` → 1) taşıyan katalog satırı silinir → bu vaka (`Assert.Single`),
  `PermissionScopePreservationTests.Baseline_covers_every_seeded_permission_and_nothing_else` ("in baseline but no longer seeded") ve AC-8
  kırmızı.
- [ ] AC-7 (zorunlu) — Tohum rol listeleri: yansıma ile okunan `Mod0251AdminGrantKeys` ve `Mod0251ViewerGrantKeys`
  (`BindingFlags.NonPublic | BindingFlags.Static`, emsal `BrandsExportPermissionSeedTests.cs@bbcf42ba2:43-45`):
  - (i) ikisinin de `ExplicitGrantOnlyPermissions.Keys` ile kesişimi boştur;
  - (ii) içerikleri bugünkü 14 ve 3 anahtarla tam eşittir (`DataSeeder.cs@bbcf42ba2:35-48`, `:53-55`).

  **S-2 (zorunlu):** çapa `        "mod0251.data_quality.resolve"` (tam satır, `:48`; ölçüldü: 1) →
  `        "mod0251.data_quality.resolve",` + yeni satır `        "mod0251.employee.read-tenant-wide"` → (i) Admin vakası ve AC-8 kırmızı.
  **S-3:** çapa `        "mod0251.employee.view_status_history"` (tam satır, `:55`; ölçüldü: 1; `:46`'daki virgüllü satır tam satır
  eşleşmesine girmez) → virgül + yeni satır `        "mod0251.employee.cancel-any-draft"` → (i) Viewer vakası ve AC-8 kırmızı.
- [ ] AC-8 (zorunlu, gerçek Mongo) — Var olan veritabanında tohum (`EmployeeExplicitGrantSeedMongoTests`, kendi `mongod`'u, 27017 yasak):
  - (i) taze veritabanında `DataSeeder.SeedAsync` bir kez: tohum kiracısının SuperAdmin, Admin ve Viewer rollerinde üç anahtar için
    `rolePermissions` satırı yoktur; Admin'de 14, Viewer'da 3 mod0251 `Module` satırı vardır (kontrol);
  - (ii) üç `permissions` belgesi silinir (FU36 öncesi katalog), her rolün izin kimliği kümesi kaydedilir; `SeedAsync` ikinci kez:
    üç satır yeniden ve **birer kez** vardır (`IsSystem`, `Scope = Tenant`), her rolün izin kimliği kümesi değişmemiştir, üç anahtar için
    satır yoktur;
  - (iii) `SeedAsync` üçüncü kez: `permissions` ve `rolePermissions` belge sayıları değişmez.

  Ön koşul (ii)'nin kümesi başka bir tohum adımıyla değişirse işçi durur ve bunu kayda yazar (Ölçülemeyenler). S-2, S-3, S-4 bu maddeyi
  kırmızı yapar.
- [ ] AC-9 (zorunlu) — Kapsam taban dosyası: üç satır `,0` ile eklenir; `PermissionScopePreservationTests`'in iki testi yeşildir.
  **İşçinin ilk adımı** (Implementation Notes "Kapsam taban dosyası"): katalog satırları eklenip CSV eklenmeden odaklı koşu →
  `Baseline_covers_every_seeded_permission_and_nothing_else` kırmızı ve "seeded but not in baseline" listesinde tam bu üç anahtar; çıktı
  kayda yazılır; sonra CSV ile yeşil.
- [ ] AC-10 (zorunlu) — Yerelleştirme: köprüde iki giriş; yedi resx'te iki anahtar; en ve tr değerleri bu paketin tablosuyla eşit; beş dil
  dolu ve en ile aynı değil. Vitest `frontend/Diten.Web/tests/role-assignments-label-ledger.test.js` yeşil; adıyla: "the catalog's verbs
  are all said today: the ledger carries no verb" (`@bbcf42ba2:359-363`), "every bridged verb has its words in all seven languages, and the
  six others are not English copies" (`:345-357`), "every ActionVerbs key is the display form…" (`:330-335`), "every bridged verb … resolves
  to a family" (`:337-343`). Etiket defteri dosyası farksız.
  **S-5:** çapa `RoleAssignmentsIndex.ru.resx`'teki `ActionVerb_LinkAccount` satırı (`grep -c 'ActionVerb_LinkAccount' …ru.resx` → 1) silinir →
  yukarıdaki iki test kırmızı.
- [ ] AC-11 (zorunlu) — Sayı kuralı: işçi **başlangıçta** tabanı ölçer: `N = AccountKindTests.cs`'teki `Assert.Equal(N, ExplicitGrantOnlyPermissions.Keys.Count)`
  ile `SupplierPortalExplicitGrantPermissionTests.cs`'teki aynı satır (ikisi eşit olmalı) ve `Keys` başlatıcısındaki ad sayısı. Yeni değer
  **N + 3**'tür. Beklenen iki durum:
  - FU33 DL-1 main'e girmişse (iki `Procurement…` `const`'u var): **19 → 22**;
  - girmemişse: **17 → 20**.

  Başka bir N ölçülürse (üçüncü bir iş anahtar eklemiş) işçi durur ve sorar. İki testte yalnız sayı, test adı (sayının İngilizce adı), bir
  yorum satırı ve `AccountKindTests`'te üç `Contains` satırı değişir. S-1 iki testi kırmızı yapar.
- [ ] AC-12 (zorunlu) — Gerileme: var olan ExplicitGrantOnly testleri değişmeden yeşil (`LeaveExplicitGrantPermissionTests`,
  `SupplierPortalExplicitGrantPermissionTests` yalnız `:65` ile, `DoctorInsightsPermissionSeedTests`, `KnowledgePermissionSeedTests`,
  `AccountContactReadAllPermissionSeedTests`, `DefaultRolePermissionTemplateTests`); `PermissionSegmentNormalizerTests`,
  `PermissionModuleAttributionGuardTests`, `DefaultRoleTemplateOnceTests` yeşil. Tam AuthService takımı, Auth API Release derlemesi ve tam
  Vitest koşusu; gerçek sayılar ve önceden bilinen kırmızılar taban karşılaştırmasıyla raporlanır.
- [ ] AC-13 (zorunlu, süreç) — Kapsam: `git diff --name-only <taban>...HEAD -- . ':(exclude)docs/records'` yalnız Repo Scope dosyalarını
  gösterir. Listede `services/Diten.HcmService`, `services/Diten.Platform`, `gateway/`, `DefaultRolePermissionTemplate.cs`,
  `AssignPermissionCommandHandler.cs`, `perm-label.js`, `role-permission-label-ledger.md` yoktur. `ExplicitGrantOnlyPermissions.cs` ve
  `DataSeeder.cs` farklarında `-` satırı yoktur. Sabotaj (süreç): listeye bir HCM dosyası eklenmiş dalda ölçüm farkı gösterir ve kabul durur.
- [ ] AC-14 (zorunlu, süreç) — Kod kapısı: kod, bu paket sürümünün CT-APR-02 incelemesi ve CT-APR-01 onay satırı main'e girdikten ve
  "Açık kararlar" DL-1 kapısı kapandıktan sonra yazılır. Teslim kaydı `python3 scripts/pack_approval.py check <paket>` çıktısını (çıkış 0),
  paket sha256'sını ve K-1, K-2, K-3, K-6 kararlarının kayıt yolunu taşır. Sabotaj (süreç): paketin bir boşlukla değiştirilmiş kopyasında
  `check` çıkış 0 vermez; ret çıktısı kayda yazılır.
- [ ] AC-15 (zorunlu, süreç) — Dağıtım sırası ve salt okunur ölçüm, her ortam için ayrı satır:
  - (i) FU36'lı Auth sürümünün dağıtım zamanı, Ö-9 manifestinde üç anahtardan birini bildiren ilk Platform sürümününkinden öncedir
    (böyle bir sürüm yoksa "yok" yazılır);
  - (ii) dağıtımdan sonra salt okunur sorgu: `permissions`'ta üç anahtar birer kez, `IsSystem = true`, `Scope = 0`; hiçbir kiracının
    SuperAdmin / Admin / Viewer rolünde üç anahtar için `System` ya da `Module` satırı yoktur.

  Sorgu metni ve tarih kayıtta yer alır; sorgu yazmaz. Canlı ortamda ölçüm yalnız sahibin ayrı izniyle yapılır; paket canlıya yazmaz.
  Sabotaj (süreç): (ii) sorgusu, Admin satırı tohumlanmış bir test veritabanında koşulunca 1 döner; çıktı kayda yazılır.

## Test Expectations

| Alan | Gerekli kanıt |
|---|---|
| Liste birim | Tam adlar, büyük-küçük harf, sayı taban + 3, kardeşler dışarıda, yalnız ekleme (AC-1, AC-11) |
| Üç otomatik yol | Şablon, tam katalog, hak eşitlemesi; elle yazılmış depolar üzerinden üretim sınıfları (AC-2…AC-4) |
| Açık yol | Verir, 409 tekrar, kiracılar arası 404 (AC-5) |
| Tohum birim | Katalog satırı biçimi; mod0251 listeleri ∩ `Keys` = ∅, listeler aynen (AC-6, AC-7) |
| Gerçek Mongo | Taze ve var olan veritabanında tohum; rol satırı yok, idempotent (AC-8) |
| Kapsam tabanı | Kırmızı-önce koşu, sonra yeşil (AC-9) |
| Yerelleştirme | Vitest etiket defteri testi (AC-10) |
| Gerileme | Var olan liste ve tohum testleri, tam Auth takımı, Release derlemesi, tam Vitest (AC-12) |
| Süreç | Kapsam farkı, onay aracı, dağıtım sırası ve ortam ölçümü (AC-13…AC-15) |

Kural üretim koduyla ölçülür; her sabotaj üretim kodunu bozar, test sahtesini değil. Sabotajlar S-1…S-6: zorunlu olanlar S-1 ve S-2
(görev metni); S-3…S-6 AC-6, AC-7, AC-10 ve AC-5'in boş geçmediğini gösterir.

## Page Help (UXH-001)

Yeni sayfa yok, sayfa yardımı yok, tur gerekmez. Var olan rol izinleri ekranına yalnız iki fiil etiketi eklenir.

## Ready-for-dev Checklist

- [x] Golden Reference kararı yazıldı (`none`; gerekçe künye notunda).
- [x] Frontmatter zorunlu alanları dolu; `parent: MOD-0018`, `consumer_module: [MOD-0251]`, `risk` yazılı.
- [x] Kimlik ön kontrolü 2026-12-25 (çıkış 0) ve keşif (çıkış 3; iki bulgunun kararı Implementation Notes'ta).
- [x] Layout & Shell Contract: `.cshtml` sayfası yok, yazılacak `Layout` satırı yok.
- [x] Validation Rules, Failure Path (mükerrer, eksik, yetkisiz, eşzamanlılık, sıra bozulması), Authorization Convention, Gateway kararı.
- [x] Audited Events: yeni yazma komutu yok; açık atamanın var olan denetim satırı yazılı.
- [x] Acceptance Criteria kimlikli; ürün maddelerinde üretim kodu sabotajı, çapa kuralı yazılı.
- [ ] Künye `ready-for-dev` yapılır (S-49), sonra bağımsız inceleme (CT-APR-02) ve `reviews.tsv` satırı; açık ENGEL yok.
- [ ] Sahibin bu sürüme «onayla» sözü. V-1, V-2, V-3 kartta ayrı satırdır.
- [ ] CT-APR-01 onay satırı (yüksek risk; paketi yazmamış onaylayıcı).
- [ ] K-1, K-2, K-3, K-6 kararları (DL-1'i engeller).
- [ ] K-4 kararı ve beş dil metni (DL-1'in AC-10'unu engeller).
- [ ] K-5: kayıt satırı için ayrı söz.
- [ ] Bilgi notları gönderildi (Follow-up): FU33 sahibi (sayı), MOD-0149-FU03 sahibi (CSV), Ö-9 sahibi (dağıtım sırası), MOD-0251 sahibi.

## Implementation Notes

**SuperAdmin ölçümü (görev sorusu: anahtarları başka bir yoldan alıyor mu?).** Auth'ta bir role izin giden her yol tek tek açıldı:

| Yol | SuperAdmin'e (ve öteki hazır rollere) gider mi? | Kanıt |
|---|---|---|
| Varsayılan şablon (yeni rol / yeni kiracı / tohum ilk açılış) | SuperAdmin tam katalog alır, **eksi `Keys`**. Liste olmasaydı üç anahtar SuperAdmin'e giderdi (Admin'e `AdminModules` dışında olduğu için, Viewer'a eylem `read` olmadığı için gitmezdi) | `DefaultRolePermissionTemplate.cs@bbcf42ba2:203-210`, `:218-235`, `:66` |
| Tam katalog yolu (Platform eşitlemesinin ilk yaratması / yeniden etkinleştirmesi) | Hayır, liste süzer. Tohum satırı ekleme bu yolu çağırmaz | `FullCatalogPermissionGrantService.cs@bbcf42ba2:39-46`; `InternalPermissionsController.cs@bbcf42ba2:80-96`, `:110-117` |
| Hak eşitlemesi | Hayır, liste süzer. Ayrıca `HCM-EMPLOYEE-MASTER` kodu `hcm-employee-master` modülünü arar, tohum satırları `mod0251`'dir (çıkarım: bugün bu yoldan seçilmezler) | `EntitlementPermissionSyncService.cs@bbcf42ba2:349-351`; `ModulePermissionResolver.cs@bbcf42ba2:36-37`, `:93-103` |
| Tohumun mod0251 ataması | SuperAdmin'e hiç dokunmaz; Admin / Viewer'a yalnız listedeki anahtarları verir; `Keys`'e bakmaz | `DataSeeder.cs@bbcf42ba2:1161-1162`, `:1221-1275` |
| Joker / "tüm izinler" | Yok. Token izinleri rol satırlarından okunur | `PlatformLoginCommandHandler.cs@bbcf42ba2:135-139`; `LoginCommandHandler.cs@bbcf42ba2:248`; `git grep '"\*"'` Auth `src` → 0 |
| Platform kapsamı | Anahtarlar `Tenant` kapsamlıdır; platform-admin değildir | `Permission.cs@bbcf42ba2:63`; `DefaultRolePermissionTemplate.cs@bbcf42ba2:44-45` |
| HCM uç denetimi | SuperAdmin kısayolu yok; yalnız tam claim | `HcmService…/PermissionAuthorizationHandler.cs@bbcf42ba2:12-30` |

Sonuç: liste girdikten sonra SuperAdmin üç anahtarı **yalnız açık atamayla** alır. Kapatılan tek gerçek açık varsayılan şablonun
SuperAdmin dalıdır (ve gelecekteki Ö-9 sonrası tam katalog / hak eşitlemesi yolları). Bilinen sonuç: geliştirme ortamının
SuperAdmin hesabı da MOD-0251 ekranlarını ancak elle verilen izinle görür (Procurement'taki gibi bir SuperAdmin kısayolu HCM'de
yoktur; FU33'ün Follow-up'ındaki sorun burada yoktur).

**Kapsam taban dosyası (`permission-scope-baseline.csv`) gerekli mi?** Ölçüldü (kod okuma): **gerekli.** Dosyayı okuyan test
`Authorization/PermissionScopePreservationTests.cs`. `Baseline_covers_every_seeded_permission_and_nothing_else` (`@bbcf42ba2:51-69`)
üretim tohum kataloğundaki her anahtarı dosyada arar; eksik anahtar "seeded but not in baseline" ile kırmızıdır. Dosya başlığı da yeni
anahtarın kapsamının yazılarak eklenmesini ister (CSV `:1-15`). Test koşulmadı; kesin kanıt DL-1 işçisinin ilk adımıdır (AC-9).

**Yerelleştirme ölçümü (izin adları resx'ten mi?).** Rol izinleri ekranı saklı `DisplayName`'i değil anahtarı okur: satır adı, fiil ve
kapsam işareti köprüden gelir, köprüde olmayan fiil İngilizce sözcüklere çevrilir (`perm-label.js@bbcf42ba2:26-28`, `:170-173`,
`:262-293`). `cancel-any-draft` ve `link-account` köprüde yoktur (`_IndexL10n.cshtml@bbcf42ba2:167-302`'de yalnız `cancel` `:200` ve
`link` `:260`), yani Türkçe ekranda "Cancel Any Draft" ve "Link Account" çıkardı. Daha önemlisi Vitest
`role-assignments-label-ledger.test.js` tohum kataloğunu `DataSeeder.cs`'ten okur (`@bbcf42ba2:122-132`) ve "the catalog's verbs are all
said today: the ledger carries no verb" (`:359-363`) her fiilin yedi dilde söylenmesini ister; defter fiil satırı taşıyamaz (defter
başlığı `Tavan: fiil 0`, `role-permission-label-ledger.md@bbcf42ba2:5`). `web-js-tests` iş akışı her PR'da koşar (`.github/workflows/web-js-tests.yml@bbcf42ba2:10-15`)
ve dosya başlığına göre main'de zorunlu denetimdir (`:6-7`). Bu yüzden yerelleştirme tohum satırlarıyla **aynı dilimde** gelir; ayrı
dilim main'i kırmızı bırakırdı. `read-tenant-wide` yeni metin istemez (Authorization Convention).

**Neden tek dilim.** Liste, katalog satırı, kapsam tabanı ve fiil etiketi aynı testlere bağlıdır: katalog satırı CSV'siz Auth takımını,
fiilsiz Vitest'i kırmızı yapar; liste katalogdan sonra gelirse ara sürümde şablon SuperAdmin'e verirdi. Hepsi DL-1'dedir.

**Keşif bulguları (DCP-002, `DISCOVERY.txt`, iki bulgu).**
1. `MOD-0018-FU33-procurement-approval-role-explicit-grants.md` (paket bulgusu, `:28`). **Karar: mükerrer değil, sıra bağı.** Aynı açık-atama
   desenidir ama başka anahtarlar (`procurement.*`) ve başka kaynak (MOD-0141 / MOD-0145). Ortak dosyalar `ExplicitGrantOnlyPermissions.cs`,
   `AccountKindTests.cs`, `SupplierPortalExplicitGrantPermissionTests.cs:65`. Sıra K-2; sayı kuralı AC-11.
2. `docs/roadmap/plans/mvp6-process-pilot-01/CT-QUEUE.tsv` Q241 (görev bulgusu, `:30`): MOD-0183 gateway rotaları ve izin anahtarları
   erişilebilirliği, durumu "NOT RUN". **Karar: ilgisiz.** Başka modül (sevkiyat izleme), başka anahtarlar; eşleşme yalnız "permission keys"
   sözcüklerindendir. İşlem yok.

**Kaynak paketteki satır kayması (bilgi).** MOD-0251 sürüm 9 var olan 14 anahtarı `DataSeeder.cs:34-57` (`:247`) ve `:34-50` (`:565`)
diye anar; main `bbcf42ba2`'de listeler `:33-49` ve `:51-56`, katalog satırları `:650-663`'tedir. İçerik aynıdır.

**Ö-3 / Ö-7 ve "aynı dosyalar".** Defter Ö-3 ve Ö-6'nın Ö-7 ile kimlik servisinin aynı dosyalarına dokunduğunu söyler (`:233-234`). Ö-6'nın
(bu paketin) dosyaları ölçüldü: Repo Scope. Ö-3 ve Ö-7'nin paketi ya da dalı yok ("Bitiş günü, dalı ve sözleşme cevabı henüz yok", `:234`),
bu yüzden ortak dosya listesi ölçülemedi. Ö-7'nin Çalışan rolü bir sistem rolüyse `DataSeeder.cs` ve rol testlerine dokunması olası
(çıkarım). K-1.

**Plan hizalaması.** Plan satırı verilmedi: dilim `plan kimliği yok` / `plan satırı yok`. Bağlam: dört modül çalışma defteri
(`four-modules-2027-01-10-work-ledger.md@bbcf42ba2`), MOD-0251 hedefi 2027-01-10 (`MOD-0251…md@e261e547c:14`). Paket yeni plan MVP'si ya
da yetenek kimliği getirmez; MOD-0251 Ö-6'nın Auth karşılığıdır.

**Tahmin.** MOD-0251 Ö-6 satırı 1–2 saat der (`:247`). Bu paket ona gerçek Mongo testi ve yerelleştirme ekler; yeni tahmin yazılmadı.

## Follow-up Items

- **FU33 sahibine bilgi (aynı Auth sahibi).** FU33 rev 1.1 metni `Keys.Count` için 15 → 17 der (`MOD-0018-FU33…md@771d9f227:104`, `:239`,
  AC-1 (iii) `:443`); main bugün 17'dir (MOD-0149-FU02 iki anahtar ekledi). FU33 DL-1 başlamadan sayı satırları dar revizyonla 17 → 19
  olmalı; FU36 FU33'ten önce girerse FU33 de "taban + 2" kuralıyla yazar.
- **MOD-0149-FU03 sahibine bilgi (XMC-001, yalnız bilgi).** FU03 `DataSeeder.cs`'e dört katalog satırı yazar (`@f0e2f6fbb:393`) ama paket
  metninde `permission-scope-baseline.csv` ve rol ekranı fiilleri yok (`grep` → 0). Aynı iki test onu da kırmızı yapar.
- **Ö-9 (HCM manifesti) sahibine bilgi.** Manifest üç anahtardan birini bildirecekse önce her ortamda FU36'lı Auth (Runtime Constraints);
  modül etiketinin `mod0251` ↔ `hcm-employee-master` oynaması `view` / `create_draft` için bugün de var.
- **MOD-0251 sahibine bilgi.** Anahtar adları sürüm 9 tablosundan alındı (`:577-579`); onaylı sürüm farklı yazarsa önce bu paket
  revizyonu (K-6). Kaynak satır kayması (Implementation Notes).
- **Canlıda kiracı rollerine izin verme** (K-7): hangi kiracıda, kimin rolüne, kim verir. Paketin dışındadır.

## Audited Events

**Servisin denetim altyapısı bugün:** `auth-kullanici-iletimi` (yol `b`, kabul edilmiş); `auth-gunlugu` ve `auth-rbac-gunlugu` `aday`
(`tests/architecture/audit-ledger/Diten.AuthService.md@bbcf42ba2:12-14`). Rol izni olayları `IRbacAuditRecorder` ile yazılır.

**Bu paket yeni yazma komutu eklemez ve var olan bir yazma komutunu değiştirmez.**
- Liste değişikliği ve katalog satırları kendileri denetim kaydı üretmez; tohumun katalog eklemesi bugün de denetimsizdir (var olan 14
  mod0251 satırıyla aynı). Bu bir komut değildir, sistem açılışıdır.
- Üç anahtarın açık ataması var olan `AssignPermissionCommand` yoludur; o yol `role_permission_granted` yazar
  (`AssignPermissionCommandHandler.cs@bbcf42ba2:94-95`; `RoleAuditEvents.cs@bbcf42ba2:21`). Kayıt rol adını, izin kimliğini ve izin
  anahtarını taşır. Bu yolun izi `aday`dır; bu paket yeni borç eklemez, var olanı da kapatmaz.

| Komut | Olay adı | Nesne (tür) | Yol | Önceki/sonraki ya da değişen alanlar | İstisna sınıfı + gerekçe |
|---|---|---|---|---|---|
| (yeni yazma komutu yok) | — | — | — | — | — (sayılacak komut yok; Owned Objects) |

- **Kayda yazılmayan:** token, e-posta, ad-soyad, çalışan verisi. Açık atama satırı yalnız kimlikleri, rol adını ve izin anahtarını taşır.
- **Okuma denetimi:** yok; bu paket okuma ucu açmaz.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | çekirdek dilim — üç anahtar (`mod0251.employee.read-tenant-wide`, `.cancel-any-draft`, `.link-account`) `ExplicitGrantOnlyPermissions`'a gerekçeli `const` ile ve Auth tohum kataloğuna (`Tenant`, `mod0251`); tohumun Admin / Viewer listelerine girmez; hiçbir hazır role kendiliğinden gitmez, yalnız açık atamayla; kapsam taban dosyası üç satır; rol izinleri ekranında iki fiil 7 dilde; AC-1…AC-15 | Module Summary, Ownership and Boundaries, Owned Objects, Entity Fields, Repo Scope, Dependencies, Runtime Constraints, Frontend File Contract, Validation Rules, Failure Path to Verify, Authorization Convention, Acceptance Criteria, Test Expectations, Audited Events | E4 | plan kimliği yok | plan satırı yok |

DL-1 bu paketin tek ve çekirdek dilimidir (Implementation Notes "Neden tek dilim"). Kanıt seviyesi E4: kalıcılık (gerçek Mongo tohum),
RBAC / kiracı, denetim ve hata yolları; ayrıca ortam başına dağıtım sırası ve salt okunur ölçüm (AC-15). Paket tek «onayla» sözü ve tek
CT-APR-01 satırıyla onaylanır. İş notu `Kapsanan dilim: DL-1` satırı taşır. Dilimin engelleri "Açık kararlar" ilk tablosundadır.

## Açık kararlar

**Dilim kapısı:**

| Dilim | Engelleyen açık karar / bağımlılık |
|---|---|
| DL-1 | Kod kapısı (AC-14); K-1 (Ö-7 ile sıra); K-2 (FU33 ile sıra); K-3 (MOD-0149-FU03 ile sıra); K-6 (onaysız kaynak); K-4 ve beş dil metni (AC-10). Dağıtım kapısı: Ö-9 manifest sürümünden önce, her ortamda (AC-15) |

**Kararlar:**

| # | Konu | Seçenekler | CT önerisi (karar değil) | Sahip | Engellediği dilim |
|---|---|---|---|---|---|
| K-1 | Ö-7 (hesap–kişi bağı ve Çalışan rolü, başka ekip üyesine devredildi) ile sıra. Defter: "Kimlik servisinin aynı dosyalarına dokunan Ö-3 ve Ö-6 onunla aynı anda yazılmaz; sıra onunla kararlaştırılır" (`work-ledger.md@bbcf42ba2:233-234`) | (a) FU36 önce, Ö-7 sonra · (b) Ö-7 önce · (c) aynı anda, ortak dosya listesi önceden yazılarak | **(a):** FU36 küçüktür, yalnız ekleme yapar, MOD-0251 DL-2 / DL-3 / DL-8'in önündedir; Ö-7'nin dosyaları, dalı ve bitiş günü bilinmiyor (`:234`). Karar Ö-7'yi devralan kişiyle birlikte verilir | **TBD** (MOD-0018 sahibi ile Ö-7'yi devralan ekip üyesi) | DL-1 |
| K-2 | FU33 DL-1 ile sıra. Plan: önce FU32 / FU33, sonra FU36. Soru: FU33 DL-1 hazır değilse FU36 bekler mi? | (a) Bekler · (b) Beklemez; sayı kuralı (AC-11) iki durumu taşır, FU33 sonra "taban + 2" ile yazar | **(b):** FU33 DL-1'in kendi kapıları var (Satın Alma bildirim kayıtları, K-4; FU33 `:775`), MOD-0251 hedefi 2027-01-10. FU32 bu dosyalara yazmaz (Dependencies) | **TBD** (MOD-0018 sahibi) | DL-1 |
| K-3 | MOD-0149-FU03 ile sıra (aynı `DataSeeder.cs` katalog bloğu; defter "sıra FU06, sonra bu iş… Sahibin kararı bekleniyor", `work-ledger.md@bbcf42ba2:374`) | (a) FU36 önce · (b) FU03 önce | **(a):** FU03 zaten FU06'yı bekliyor; FU36 bağımsız ve küçük. Çakışma yalnız metin birleşmesidir (farklı satırlar) | **TBD** (sahip; FU03 hattı görüş verir) | DL-1 |
| K-4 | Beş dilin (fr, es, zh, ar, ru) fiil metni nasıl bağlanır | (a) DL-1 içinde l10n-agent yazar; en ve tr bu paketten; Vitest "İngilizce kopya değil" ve "yedi dil" denetler · (b) metin önce bu pakete revizyonla girer (FU33 F-4 yolu) | **(a):** FU33'te revizyon yolunun nedeni, korumanın değerleri onaylı paketten okumasıydı; burada koruma değeri paketten okumaz, varlık ve İngilizce-olmamayı ölçer | MOD-0018 sahibi | DL-1 (AC-10) |
| K-5 | Kayıt satırı `MOD-0018-FU36` (registry) | (a) satır açılır (FU32 `module-id-registry.md:96` biçimi, durum `draft`), ayrı commit · (b) şimdilik açılmaz | **(a)**, bu paketin onayından bağımsız; kimlik ön kontrolü satırsız da geçer | MOD-0018 sahibi; yazan CT · Auth | Hiçbiri (kod) |
| K-6 | Kaynak MOD-0251 sürüm 9 onaysız | (a) FU36 kodu A-4 ve defter `:283` sözüyle başlar; MOD-0251'in onaylı sürümü anahtar adını, sayısını ya da "yalnız açık atama" kuralını değiştirirse önce FU36 revizyonu · (b) FU36 kodu MOD-0251'in onaylı sürümünü bekler | **(a):** izin isteği sahip kararına dayanır, paket onayına değil; anahtar adları A-4'te ve dört MOD-0251 sürümünde aynı (çıkarım: yalnız sürüm 9 ölçüldü) | **TBD** (MOD-0018 sahibi; MOD-0251 sahibi görüş verir) | DL-1 |
| K-7 | Canlıda kiracı rollerine üç iznin elle verilmesi | Kim, hangi kiracıda, ne zaman | Paket dışıdır; MOD-0251'in "Kullanıma alma notu" (`@e261e547c:601-602`) ile birlikte ayrı sahip izniyle | **TBD** | Hiçbiri (kod); canlı kullanım |

**CT varsayımları («onayla» ile kesinleşir):**

- V-1: `const` adları `EmployeeReadTenantWide`, `EmployeeCancelAnyDraft`, `EmployeeLinkAccount` ve gerekçe yorumlarının özü.
- V-2: tohum satırlarının İngilizce `DisplayName` / `Description` metni ve yeri (`:661`'den sonra).
- V-3: fiil etiketlerinin en ve tr metni ("Cancel Any Draft" / "Herhangi Bir Taslağı İptal Et", "Link Account" / "Hesap Bağla").

## Ölçülemeyenler

- **Test koşusu yok.** Kapsam tabanının ve yerelleştirmenin gerekliliği kod okumasıyla ölçüldü; kırmızı-önce kanıtı DL-1 işçisinin ilk
  adımıdır (AC-9, AC-10). AC-8'in ön koşulu (ikinci tohum koşusunda başka bir adımın rol kümesini değiştirmemesi) koşulmadan ölçülemedi.
- **Ö-3 ve Ö-7'nin dosya listesi ve takvimi:** paket ve dal yok (`work-ledger.md@bbcf42ba2:234`).
- **Başka dallarda `ExplicitGrantOnlyPermissions`'a anahtar ekleyen iş:** yalnız FU33, FU32 ve MOD-0149-FU03 paket metinleri okundu; öteki
  dallar taranmadı. AC-11'in "başka N ölçülürse dur" kuralı bunu kapatır.
- **Ortamların bugünkü kataloğu ve rolleri** (dev, test, canlı): üç anahtar bugün bir ortamda var mı (beklenmez: hiçbir manifest
  bildirmiyor, tohumda yok — çıkarım). AC-15 (ii) ölçer.
- **HCM'nin `read-tenant-wide` denetimini MOD-0251'in yazdığı gibi kurup kurmayacağı:** kod main'de yok (`git grep` → 0); MOD-0251'in işidir.
- **MOD-0251 sürüm 9'un onaylanıp onaylanmayacağı ve anahtar adlarının kalıp kalmayacağı** (K-6). Önceki sürümler bu paket için okunmadı.
- **Beş dilin metni** (K-4).
- **CI'nin `[Trait("Category", "Mongo")]` testlerini Auth PR'ında süzüp süzmediği:** `service-tests.yml`'de süzgeç satırı görülmedi
  (`:71` Auth projesi satırı), iş akışının tamamı okunmadı.
