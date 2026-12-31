---
id: MOD-0018-FU33
name: Procurement Approval Role and Explicit Grants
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
consumer_module: [MOD-0141, MOD-0145]
---

# MOD-0018-FU33 — Procurement Approval Role and Explicit Grants

> **Sürüm: rev 1.1 (2026-12-17). Onaysız.** İlk sürümün (sha256 `7e10b51a…`, commit `6973440c6`) bağımsız incelemesindeki
> beş bulguyu kapatır (`docs/records/reviews/MOD-0018-FU33/2026-12-17-7e10b51a.md`; kapanış tablosu "Revizyon notu — rev 1.1").
> Bu sürümün de CT-APR-02 incelemesi, «onayla» sözü ve CT-APR-01 satırı yoktur.
>
> **ONAY YOK, KOD İZNİ YOK.** Künyeye `ready-for-dev` yazıldı. Nedeni: onay aracına göre `status: draft` künyeli sürüme yazılan onay
> satırı kodu yetkilendirmez (S-49, `DRAFT_WARNING`, `scripts/pack_approval.py:1580`, `:1610`). Onaydan sonra künye değişirse sha256
> değişir ve onay düşer. Bu sürüm hiçbir kodu yetkilendirmez. Kod için dördü de gerekir:
> 1. bağımsız inceleme (CT-APR-02; yazandan ayrı, ipucusuz, salt okunur oturum) ve `execution/approvals/reviews.tsv` satırı, açık ENGEL yok;
> 2. sahibin (MOD-0018 sahibi) bu sürüme «onayla» sözü;
> 3. bu sürümün sha256'sına bağlı CT-APR-01 onay satırı (`execution/approvals/approvals.tsv`; yüksek risk: yetki, otomatik verme yolları, yeni sistem rolü);
> 4. dilimin kendi kapısı ("Açık kararlar" ilk tablosu).
>
> **Kod, Satın Alma izinleri Auth'a bildirdikten sonra başlar** (12-17 listesi satır 10). Bu cümlenin dilim başına okunuşu K-4'tür:
> CT önerisi, DL-1 için "bildirmek" = iki anahtarı tanımlayan Satın Alma paketlerinin onaylı olması (bugün sağlanıyor, Dependencies);
> DL-2 için = iki Satın Alma manifestinin anahtarları main'de bildirmesi. DL-1'in manifestten **önce** dağıtılması zorunludur (yön kaydı
> 01 madde 3); bu yüzden DL-1 için okunuş (b) seçilemez (K-4).
>
> **Kayıt satırı (registry) ayrı sözdür.** `execution/registries/module-id-registry.md`'de `MOD-0018-FU33` satırı yoktur
> (`grep -n "MOD-0018-FU33" execution/registries/module-id-registry.md` → 0). Satır bu paketin onayıyla açılmaz; açık karar K-5'tir.
> «Onayla» sözü K-5'i kapsamaz.
>
> **Kapsamın dayanağı.**
> - `docs/records/decisions/2026-12/mod-0018-fu33-decisions-01.md` (yön kaydı 01, 2026-12-01; CT · Destek'in aktardığı «Evet, öyle olsun»):
>   iki onay anahtarı `ExplicitGrantOnlyPermissions`'a girer; rol ayrı bir MOD-0018 FU ile eklenir; Auth sürümü, iki anahtarı bildiren
>   Procurement sürümünden önce her ortamda dağıtılır; liste var olan satırı silmez; emsal MOD-0140 `read-tenant-wide` sırası.
> - 12-17 listesi satır 10 (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-17-01.md`, CT · Destek'in dalında, commit
>   `eb0224d3e`, dal `chore/ct/owner-decisions-2026-12-17`; bu dalda ve main'de yok; CT · Destek'in aktardığı «Hepsi önerin gibi»):
>   "Auth paketi MOD-0018-FU33, rol kodu `ProcurementManager`; paket şimdi, kod Satın Alma izinleri Auth'a bildirdikten sonra".
> - Rolün kendisi ve iki anahtarın role ait olması Satın Alma tarafının kararıdır: R-1 (`docs/records/decisions/2026-11/ct-owner-decisions-2026-11-30-05.md:17`)
>   ve H-1 (MOD-0141 Revizyon 5; `MOD-0141-requisition-purchase-orders.md:63`, `:171`, `:276`).
>
> Bu kayıtlar kod, push, PR ya da kayıt satırı izni değildir.
>
> **DCP-002 kimlik notu.** 2026-12-17, kod tabanı main `b33340d11`:
> `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0018-FU33 --name "Procurement Approval Role and Explicit Grants" --parent MOD-0018`
> → `OK  MOD-0018-FU33: proven against Blueprint/registry.` (çıkış 0). Keşif: `docs/records/audits/2026-12/mod-0018-fu33/DISCOVERY.txt`
> (sha256 `f29bc233…`, çıkış 3). Mükerrer iş yok. MOD-0358 sınırı Ownership and Boundaries'te. Yön kaydı 01 aynı sonucu 2026-12-01'de almıştı.
>
> **Golden Reference kararı.** İkisi de değil. Arka uç yetki işidir; ön yüzde yalnız yeni sistem rolünün adı ve açıklaması eklenir.
> Yeni sayfa, DataTable, form ya da rota yok. Bu yüzden `shell: none`, `golden_reference: none`, `form_field_count: 0` bilinçli seçimdir
> (FU20 / FU30 / FU31 / FU32 / FU34 deseni). `data_mode` yazılmadı, çünkü yeni liste ekranı yok. Dokunulan kayıtlar mevcut `Permission`
> (salt okuma), `Role`, `RolePermission` ve `AuthAuditLog`'dur.
>
> **Ölçüm tabanı.** CT dalı `chore/ct/auth-ct-01`. Ölçüm sırasında HEAD `13e8e5b72` → `760333e9e` ilerledi; aradaki commit'ler yalnız
> başka paket ve kayıt dosyalarıdır. `git diff --stat b33340d11 HEAD -- services frontend gateway scripts .github` → boş, yani kod
> main `b33340d11` ile aynıdır. Satır atıfları bu koddandır; her dosya `git grep` / `sed -n` ile açılıp ölçüldü. Yokluk iddiaları servis ve
> ön yüz ağacının tamamında `git grep -n -w` ile ölçüldü: `ProcurementManager` → 0; `services/Diten.AuthService/src` altında `procurement` → 0.
>
> **`target: 2026-12-31`** yalnız DL-1 içindir ve CT önerisidir (V-2). DL-2'nin tarihi iki Satın Alma manifestinin main'e girişine bağlıdır.
> `branch` alanı paket metninin dalıdır; kod dalı dilimde açılır (öneri `feature/pss/mod-0018-fu33-procurement-approval`).

## Module Summary

İki Satın Alma onay iznini otomatik verme yollarından çıkarır ve onları taşıyacak `ProcurementManager` ("Satın Alma Yöneticisi")
sistem rolünü kurar:

| Anahtar | Tanımlayan paket (onaylı sürüm) | Uç (main) | Manifestte bildirilmiş mi (main) | Auth katalogunda |
|---|---|---|---|---|
| `procurement.requisitions.approve` | MOD-0141 Revizyon 2 (R-1; `:61`), onaylı r8 | `RequisitionsController.cs:140` (onay), `:156` (red) | **Hayır** (Procurement'ın tek manifesti `procurement-suppliers`, `SupplierOnboardingManifestProvider.cs:15`) | Yok (manifest yok; Auth seed'inde yok) |
| `procurement.sourcing.evaluate` | MOD-0145 Revizyon 2 (M-5, R-1; `:63`), onaylı r9 | `SourcingController.cs:169` | **Hayır** | Yok |

**DL-1 (iki anahtar, yalnız açık atama).** İki anahtar `ExplicitGrantOnlyPermissions`'a girer; her biri için gerekçeli bir `const`
yazılır (desen PR #466, `264533f21`). Bundan sonra üç otomatik yol bu iki anahtarı hiçbir role vermez:
- varsayılan rol şablonu (`DefaultRolePermissionTemplate.cs:204`);
- SuperAdmin tam katalog yolu (`FullCatalogPermissionGrantService.cs:39-46`);
- modül hak eşitlemesi (`EntitlementPermissionSyncService.cs:349-351`).

Yalnız bir kişinin açık atamasıyla verilirler (`POST api/roles/{id}/permissions`, `RolesController.cs:73`;
`AssignPermissionCommandHandler.cs:81-94`). Auth sürümü, iki anahtarı manifestte bildiren Procurement sürümünden **önce** her ortamda
dağıtılır. Liste var olan satırı silmez (sınıf açıklaması, `ExplicitGrantOnlyPermissions.cs:38-40`).

**DL-2 (rol).** Kiracı Satın Alma modüllerinin hakkını aldığında Auth, kiracıda `IsSystem = true` `ProcurementManager` rolünü yaratır ve
role K-2'nin otomatik kümesini verir. İki onay anahtarı role otomatik **girmez** (K-1, CT önerisi (a)). Kiracı yöneticisi onları rol
ekranından role açıkça ekler; rolü kişilere de açıkça atar. Rol hiçbir kullanıcıya kendiliğinden atanmaz.

**Kullanıcı.** Kiracı yöneticisi rol ekranlarında "Satın Alma Yöneticisi" rolünü kendi dilinde, açıklamasıyla görür. Talep onayı ve
teklif puanlama iznini role kendisi ekler ve rolü kişilere verir. Talebi gönderen kişi kendi talebini yine onaylayamaz (MOD-0141 dört
göz, `REQUISITION_SELF_APPROVAL_FORBIDDEN`). Bu paket o kuralı değiştirmez.

## Ownership and Boundaries

**Kapsam içi (MOD-0018 sahibi yazar ve kabul eder):**

- `ExplicitGrantOnlyPermissions.cs`'e iki gerekçeli `const` ve `Keys` kümesine iki ekleme (DL-1). Bu yalnız eklemedir: var olan 15 anahtarın
  hiçbir satırı değişmez.
- Üç otomatik yolun iki anahtarı vermediğini ve açık atamanın verdiğini gösteren testler; sayı sabitleyen iki testte 15 → 17 (DL-1).
- Dağıtım sırası kanıtı ve ortam başına SuperAdmin / Admin satırı ölçümü (DL-1 süreç maddeleri).
- `ProcurementManager` sistem rolü: iki hak profili (K-3), dağıtım yerleri, denetim, 7 dilli ad ve açıklama, rol ekranı köprüleri (DL-2).

**Kapsam dışı:**

- **MOD-0358 Delegated Authority & Approval Limits** (`planned`, management-governance; registry `:206`). Onayın tutar limiti, yetki devri,
  vekâlet, geçici yetki ve istisna MOD-0358'in SoR'udur. FU33 yalnız ikili RBAC iznini ve rolü kurar; **limit ve yetki devri kurmaz**,
  rol ya da izin üzerinde tutar, süre ya da vekil alanı açmaz. MOD-0358 geldiğinde onay kararı izinle **birlikte** limit politikasına da
  bakabilir; bu, MOD-0358 ile Procurement'ın işidir. MOD-0358 sahibine bilgi verilir (XMC-001; Follow-up).
- **Satın Alma kodu ve paketleri** (Beste'nin hattı): uçlar, `[HasPermission]` satırları, manifestler (`RequisitionPurchaseOrdersManifestProvider`,
  `SourcingManifestProvider`), dört göz kuralı, MOD-0141 ve MOD-0145 metni. Bu paket Satın Alma dosyalarına yazmaz (XMC-001).
- **Procurement `PermissionAuthorizationHandler` SuperAdmin kısayolu** (`PermissionAuthorizationHandler.cs:11-15`). SuperAdmin izin claim'ine
  bakılmadan geçer. Liste SuperAdmin'e yeni kalıcı satır yazılmasını engeller, ama uçta SuperAdmin'i durdurmaz. Paket kapsamı dışında;
  Follow-up.
- Varsayılan rol şablonu (`DefaultRolePermissionTemplate.cs`) içerik olarak değişmez; Admin ve Viewer kuralları aynen kalır.
- Gateway (`gateway/Diten.ApiGateway/ocelot.json`) yalnız `integration-agent`'ındır; bu paket rota istemez.
- FU31 dosyaları ve FU31 depo bölümü (`EntitlementPermissionSyncService.cs:1024-1589`) donuktur.

## Owned Objects

| Nesne | Yer | Not |
|---|---|---|
| `ExplicitGrantOnlyPermissions.ProcurementRequisitionsApprove` = `"procurement.requisitions.approve"` (yeni `const`; ad CT önerisi) | Auth `Domain/Authorization/ExplicitGrantOnlyPermissions.cs` | DL-1; gerekçe yorumu Authorization Convention'da |
| `ExplicitGrantOnlyPermissions.ProcurementSourcingEvaluate` = `"procurement.sourcing.evaluate"` (yeni `const`) | aynı dosya | DL-1 |
| `ProcurementRequisitionPoEntitlementGrantProfile` (yeni, saf statik; K-3 (a)) | Auth `Application/Common/Services` | DL-2; `ModuleCode = "procurement-requisition-po"` (V-1), anahtar öneki `procurement.` (K-7 CT önerisi (c); kaynaklar `requisitions` ve `purchase-orders`), rol `ProcurementManager`, denetim öneki `fu33-rp`, kaynak `fu33-procurement-requisition-po-sync` |
| `ProcurementSourcingEntitlementGrantProfile` (yeni, saf statik; K-3 (a)) | Auth `Application/Common/Services` | DL-2; `ModuleCode = "procurement-sourcing"` (V-1), anahtar öneki `procurement.` (K-7 CT önerisi (c); kaynak `sourcing`), rol `ProcurementManager`, denetim öneki `fu33-src`, kaynak `fu33-procurement-sourcing-sync` |
| Sistem rolü `ProcurementManager` (kiracı başına, çalışma anında) | Mongo `roles` | Yalnız hak verme yolunda yaratılır (`CreateSystemRoleIfMissingAsync`, `IRoleRepository.cs:19`) |
| `RolePermission` satırları (`GrantSource = Module`) | Mongo `rolePermissions` | Kaynak modül kodu profil kodudur; açık atamanın `Manual` satırları bu paketin yazdığı satır değildir |
| Denetim satırları | Mongo `authAuditLogs` + Platform merkezi günlük (en iyi çaba) | Audited Events |

**Yazma komutu yok.** Yeni CQRS komutu, işleyici, uç ya da ekran yoktur. DL-1 statik bir listeyi değiştirir. DL-2'nin yazması hak
eşitlemesinin sistem yolundadır. Açık atama mevcut `AssignPermissionCommand` ile yapılır ve bu paket onu değiştirmez.

## Entity Fields

Yeni varlık ya da alan yok. Kullanılan alanlar:
- `Permission` (`Key`, `Module`, `Scope`, `IsDeleted`; salt okuma);
- `Role` (`Name`, `DisplayName`, `Description`, `IsSystem`, `TenantId`);
- `RolePermission` (`RoleId`, `PermissionId`, `TenantId`, `GrantSource`, `SourceModuleCode`, `AssignedAt`);
- `AuthAuditLog`.

Rolün saklı `DisplayName` / `Description` değeri yalnız yaratılırken yazılır (FU31 emsali `EntitlementPermissionSyncService.cs:1160-1161`).
Ekran sistem rolünde kaynak metni gösterir.

## Repo Scope

Kök: `services/Diten.AuthService/` ve DL-2 için `frontend/Diten.Web/`. Dilim dışında hiçbir dosya değişmez (AC-10, AC-21).

**DL-1 — Auth üretim kodu:**

- `services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/ExplicitGrantOnlyPermissions.cs` — iki yeni `const`. Her biri
  gerekçeli XML yorumu taşır; desen `SupplierPortalRead` / `SupplierPortalSubmit` (`:108-122`). `Keys` kümesine (`:124-131`) iki ad
  eklenir. Var olan satırlar ve sınıf açıklaması (`:3-7`) değişmez. Üç okuyucu (`DefaultRolePermissionTemplate.cs:204`,
  `FullCatalogPermissionGrantService.cs:39`, `EntitlementPermissionSyncService.cs:350`) değişmez.

**DL-1 — testler:**

- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/ProcurementApprovalExplicitGrantPermissionTests.cs` — **yeni**.
  Emsal `SupplierPortalExplicitGrantPermissionTests.cs` (vakalar `:54`, `:95`, `:118`, `:151`); üretim sınıflarını elle yazılmış depolar
  üzerinden çağırır. Kapsadığı maddeler: AC-1…AC-5.
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Users/AccountKindTests.cs` — yorum satırı (`:59` sonrası), test adı
  (`:61`, "fifteen" → "seventeen"), iki `Contains` satırı, sayı (`:81`, 15 → 17).
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/SupplierPortalExplicitGrantPermissionTests.cs:65` — yalnız sayı
  15 → 17 ve bir satır yorum. Dosya MOD-0360-FU01'in testidir, ama Auth projesindedir; başka satırı değişmez.

**DL-2 — Auth üretim kodu (K-3 (a) ile):**

**Sabitlenen rol düzeneği sözleşmesi (rev 1.1, F-1).** Bu paketteki her "FU32 sözleşmesi", "FU32 Repo Scope DL-3" ve "FU34 düzeneği"
atfı şu iki sürümün metnidir:
- MOD-0018-FU32 **rev 5.2**, sha256 `d53a023e3db6c9312c4468519cc4e10e6a1ec9e92e2f72132c939dc91c521117`, commit `7d0b6505f` (onaysız);
  sözleşme Repo Scope DL-3, `RoleGrantProfile` (modül kodu, anahtar öneki, bilinen küme, roller, denetim öneki, denetim kaynağı adı; FU32 `:397`);
- MOD-0018-FU34 **rev 1.1**, sha256 `67d12298e5ca3c806c3c77d74aff3eee4b9e9a8a7b29a8e61c56e87538c6b21e`, commit `c42d90f9d` (onaysız);
  FU32 rev 5.2'yi sabitler (FU34 `:85-89`) ve "profil dosyası başına bir modül kodu, bir rol" der (FU34 `:89`).

DL-2 kodu ancak sabitlenen sürüm ya da aynı sözleşmeyi taşıyan onaylı sonraki sürüm main'deyken başlar. Sonraki sürüm sözleşmeyi
değiştirirse bu paket dar revizyonla yeniden sabitlenir. İki profilin bu sözleşmeye oturuşu açık karar K-7'dir (Implementation Notes
"K-7 ölçümü"); K-7 DL-2'den önce FU32 / FU34 sahibine sorulur.

- `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/ProcurementRequisitionPoEntitlementGrantProfile.cs` — **yeni**;
  bir `RoleGrantProfile` örneği (sözleşme: yukarıda sabitlenen FU32 rev 5.2 Repo Scope DL-3; FU34 rev 1.1 K-1). Anahtar öneki
  `procurement.` (K-7 CT önerisi (c)); bu önek altında iki kaynak vardır: `requisitions` ve `purchase-orders`.
  - Bilinen küme, `procurement-requisition-po` manifestinin main'de bildirdiği anahtarların tamamıdır (DL-2 başında ölçülür; AC-19).
    İki ExplicitGrantOnly anahtarı da bu kümededir, çünkü beyan denetimi süzgeçten önce koşar (`EntitlementPermissionSyncService.cs:244-248`,
    süzgeç `:349-351`).
  - Tek rol şablonu `ProcurementManager` = K-2 kümesinin bu modüle düşen kısmı. Şablonda ExplicitGrantOnly anahtarı yoktur (AC-11 (ii)).
  - `DisplayName = "Procurement Manager"`; `Description` = Authorization Convention "Açıklamalar" en değeri.
  - Auth, Procurement projesine başvurmaz; anahtarlar metin sabitidir.
- `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/ProcurementSourcingEntitlementGrantProfile.cs` — **yeni**;
  aynı biçim, `procurement-sourcing`; anahtar öneki `procurement.` (K-7 CT önerisi (c)), kaynak `sourcing`.
- `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/EntitlementPermissionSyncService.cs` — yalnız paylaşılan
  dağıtım yerleri; FU31 dalının koşulu ve çağrısı yerinde kalır. Yerler:
  - `GrantModuleAsync` (`:156-182`), `GrantModuleWithKeysAsync` (`:184-336`), `GrantPermissionsToRolesAsync` (`:338-435`),
    `RevokeModuleAsync` (`:437-496`);
  - `ReconciliationRoleNames` (`:99-117`) için bir ad (`ProcurementManager`);
  - `IsCompositeSpecialModule` (`:1017-1022`) için iki modül kodu;
  - `SyncTenantModulesAsync`'ın geri alma hatası tutma koşulu (`:543`).

  FU32 DL-3 ya da FU34 DL-1 bu yerlere önce girdiyse yalnız profil listesine iki örnek eklenir. Süzgeç (`:349-351`) değişmez ve profil
  dağıtımından önce kalır.
- `RoleGrantProfile.cs` / `RoleGrantProfileSync.cs` bu paketin dosyası değildir; sabitlenen FU32 rev 5.2 / FU34 rev 1.1 sözleşmesiyle
  ya da aynı sözleşmeyi taşıyan onaylı sonraki sürümle main'de olmaları DL-2 kapısıdır (Dependencies).

**DL-2 — testler:**

- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/ProcurementManagerEntitlementGrantProfileTests.cs` — **yeni**
  (iki profilin küme eşitliği, şablonun ExplicitGrantOnly ile kesişmemesi, modül koduyla tanıma, manifest sürüklenme denetimi; AC-11, AC-19).
- `RoleGrantProfileSyncTests.cs` (FU32 / FU34'ün dosyası) — iki profilin tek role yazdığı vakalar (AC-12).
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/EntitlementPermissionSyncServiceTests.cs` — dağıtım vakaları (AC-12, AC-13).
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/ProcurementManagerRoleMongoTests.cs` — **yeni**. Gerçek Mongo
  kullanır; emsal `PutawayPickingPackingPermissionOnboardingMongoTests.cs` (kendi mongod'u, `diten_auth_fu33_itest`; AC-16).
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Operational/ProductIdentityEntitlementReconciliationCommandContractTests.cs`
  — kapalı yazıcı envanteri; yeni dosyaların yazıcı satırları ayrı bir sabitte, gerekçe yorumuyla (AC-17).

**DL-2 — Web (rol adı ve açıklaması):**

- `frontend/Diten.Web/Resources/SharedResource.en.resx`, `…tr.resx`, `…fr.resx`, `…es.resx`, `…zh.resx`, `…ar.resx`, `…ru.resx` — her birine
  `RoleName_ProcurementManager` ve `RoleDescription_ProcurementManager`. Emsal depo rol satırları: en / tr `:573-576`, öteki beş dil `:509-512`.
- `ProcurementManager` girişi üç köprüye eklenir:
  - `frontend/Diten.Web/Views/Governance/RoleAssignments/_IndexL10n.cshtml` (`RoleNames` `:152`);
  - `frontend/Diten.Web/Views/Governance/UserRoleAssignments/_IndexL10n.cshtml` (`RoleNames` `:32`, `RoleDescriptions` `:45`);
  - `frontend/Diten.Web/Views/Governance/Roles/_IndexL10n.cshtml` (`RoleNames` `:72`, `RoleDescriptions` `:82`).
- `frontend/Diten.Web.Tests/Governance/ProcurementManagerRoleL10nGuardTests.cs` — **yeni**; emsal `WarehouseRoleNameL10nGuardTests.cs`
  (profil kaynağı `:23-24`). FU31 guard dosyası değişmez (AC-18).

## Protected Paths

- `.antigravity/**`, `AGENTS.md`, `CLAUDE.md` — kullanıcı onayı olmadan değişmez.
- `gateway/Diten.ApiGateway/ocelot.json` — yalnız `integration-agent`.
- `execution/registries/module-id-registry.md` — K-5 sözü olmadan yazılmaz.
- `execution/approvals/approvals.tsv`, `execution/approvals/reviews.tsv` — yalnız araçla, ekleme olarak.
- `services/Diten.ProcurementService/**`, `services/Diten.Platform/**` — başka modülün; XMC-001. SuperAdmin kısayolu da buna dahildir.
- `services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/DefaultRolePermissionTemplate.cs` — değişmez.
- `ExplicitGrantOnlyPermissions.cs`'in var olan 15 anahtarı ve sınıf açıklaması — değişmez; yalnız ekleme (AC-1).
- FU31 dosyaları (`PutawayPickingPackingEntitlementGrantProfile.cs`, testleri, `WarehouseRoleNameL10nGuardTests.cs`) ve FU31 depo bölümü
  `EntitlementPermissionSyncService.cs:1024-1589`.
- Paketler: MOD-0141, MOD-0145 (Satın Alma hattı; XMC-001), MOD-0018-FU32, MOD-0018-FU34, MOD-0358.
- `docs/records/**` — commit'ten sonra değişmez.

## Dependencies

| Bağımlılık | Dilim | Durum (kod main `b33340d11`) |
|---|---|---|
| Paket onayı (CT-APR-02, «onayla», CT-APR-01) | Hepsi | Yok |
| İki anahtarı tanımlayan Satın Alma paketleri onaylı | DL-1 (K-4 (a)) | **Var.** MOD-0141 r8, sha256 `7ac4fb1a…`, `approvals.tsv:129`; MOD-0145 r9, `4360c0e7…`, `approvals.tsv:133`. İkisi için de `python3 scripts/pack_approval.py check` → "onaylı — HIGH · onaylayan GMG-ERP · 2026-12-01", çıkış 0 |
| Rol kodu | DL-2 | **Var:** `ProcurementManager` (12-17 satır 10). MOD-0141 `:487` ve MOD-0145 `:427` "rolün koddaki adı Ali'den teyit edilir" maddesini açık tutuyor; Satın Alma paketlerine yansıtmak Beste'nin işidir (Follow-up) |
| `procurement-requisition-po` manifesti iki anahtarı ve K-2 kümesini bildirir (MOD-0141 DL-8 / DL-10) | DL-2 | **Yok.** `RequisitionPurchaseOrdersManifestProvider.cs` main'de yok, yalnız hat dalında (`aa3ea53d3`; `ModuleCode` `:18`). O dalda `requisitions.approve` yok, `purchase-orders.approve` sayfa eylemi olarak var (`:130`) |
| `procurement-sourcing` manifesti `evaluate`'i bildirir (MOD-0145 DL-7) | DL-2 | **Yok.** `SourcingManifestProvider.cs` yalnız hat dalında (`ModuleCode` `:17`); `evaluate` yok |
| `RoleGrantProfile` düzeneği main'de (K-3 (a)), sabitlenen sözleşmeyle: FU32 rev 5.2 (sha256 `d53a023e3db6c9312c4468519cc4e10e6a1ec9e92e2f72132c939dc91c521117`, commit `7d0b6505f`) ve FU34 rev 1.1 (sha256 `67d12298e5ca3c806c3c77d74aff3eee4b9e9a8a7b29a8e61c56e87538c6b21e`, commit `c42d90f9d`) — ya da aynı sözleşmeyi taşıyan onaylı sonraki sürüm | DL-2 | **Yok.** Düzenek kodda yok. İki sürüm de onaysız (ölçüm: dosya sha256'ları bu dalda yukarıdaki değerler; son commit'ler `7d0b6505f`, `c42d90f9d`). FU34 K-1 açık. Rev 1.1 öncesi atıf (FU34 ilk sürüm `1390b741`, sha'sız "FU32 rev 5") geçersizdir (F-1) |
| K-7: iki profilin sabitlenen sözleşmeye oturuşu (FU32 / FU34 sahibinin cevabı) | DL-2 | **Yok.** Soru DL-2'den önce sorulur (Açık kararlar) |
| MOD-0141 DL-9 (`close`, `cancel` uçları) | DL-2 (K-2 kümesi) | **Yok:** `PurchaseOrdersController.cs`'de `close` / `cancel` `[HasPermission]` yok. Küme yalnız bildirilen anahtarla kesişir; eksik anahtar hata değildir |
| l10n-agent'ın beş dil metni, bu paketin tablosuna revizyonla girmiş ve o sürüm onaylı (F-4, revizyon yolu) | DL-2 | Yazılmadı |
| Platform → Auth katalog eşitlemesi ortamda çalışıyor (Q354) | Canlı kabul (AC-20) | Ortam ayarı; ölçülmedi |

**Satın Alma hattına bildirim (Ready-for-dev; XMC-001).** İki şey bildirilir:
1. MOD-0141 DL-8 / DL-10 ve MOD-0145 DL-7 manifest sürümleri, her ortamda FU33 DL-1 çalışır olmadan dağıtılmaz.
2. DL-2 profilleri kapalı kümedir (FU31 K-3): iki manifeste bilinen kümenin dışında bir anahtar eklenirse o kiracının o modül eşitlemesi
   reddedilir. Bu yüzden önce bu paketin revizyonu main'e girer.

Bugün iki Satın Alma paketinde `ExplicitGrantOnlyPermissions` ya da dağıtım sırası maddesi yoktur (`MOD-0141` ve `MOD-0145` metninde
`ExplicitGrantOnly` → 0). Bunu pakete yazmak Beste'nin işidir (Follow-up).

**Bildirimin kaydı (rev 1.1, F-3).** Bildirim yalnız Ready-for-dev listesinde kalmaz; iki kayıt DL-1 kapısıdır ("Açık kararlar" ilk
tablosu): (1) bildirimin CT · Destek üzerinden Satın Alma hattına gittiğini gösteren kayıt (tarih, kayıt yolu); (2) Satın Alma hattının
(Beste) bildirimi aldığını yazdığı kayıt (tarih, kayıt yolu). FU33 onay beklerken Satın Alma'nın manifest sürümleri ilerleyebilir; bu
yüzden bildirim paket onayını beklemeden gönderilebilir. Onay kartı bildirimin durumunu bilgi satırı olarak gösterir (Ready-for-dev).
Ölçüm 2026-12-17: `git grep -c ExplicitGrantOnly` iki Satın Alma paketinde → eşleşme yok (çıkış 1).

## Runtime Constraints

**Bugünkü durum (ölçüm, kod).** İki uç main'dedir (MOD-0141 DL-7 `7829a05ac`, MOD-0145 DL-6 `c5180d093`). Anahtarlar hiçbir manifestte
yoktur, bu yüzden Auth katalogunda yoktur. Açık atama yolu katalogda olmayan izni kiracı bağlamında 403 ile reddeder
(`AssignPermissionCommandHandler.cs:65-69`). Sonuç: bugün bu iki ucu yalnız SuperAdmin geçer (`PermissionAuthorizationHandler.cs:11-15`).
Ortamlardaki katalog ölçülmedi (AC-8 (i) ölçer).

**DL-1 dağıtım sırası (yön kaydı 01 madde 3; MOD-0140 `:352`, `:521` emsali).** Her ortamda (dev, test, canlı) sıra şudur:
1. FU33 DL-1'i taşıyan Auth sürümü dağıtılır ve çalışır;
2. ancak sonra, iki anahtardan birini manifestte bildiren ilk Procurement sürümü dağıtılır.

Sıra ters olursa Platform eşitlemesi anahtarı kataloğa ekler ve iki yol onu kalıcı satır olarak yazar: tam katalog yolu SuperAdmin'e,
modül eşitlemesi (sayfa eylemiyse) Admin'e. Auth sonradan gelse bile bu satırlar **geri alınmaz**, çünkü liste var olan satırı silmez.
Bu yüzden Procurement dağıtımından sonra satırlar ölçülür; bulunan satır rol ekranından elle kaldırılır (denetimli yol) ve kayda
yazılır (AC-8).

**DL-2 ne zaman koşar.** FU34 / FU32 düzeneğinin dört yolu aynen geçerlidir:
- (a) `EntitlementSyncConsumer` `Grant` dalı, yalnız kesin okumayla;
- (b) `Reconcile` ve `SyncTenantModulesWithKeysAsync`;
- (c) yeni kiracının sağlama eşitlemesi;
- (d) `Revoke` ve bayat geçiş (`RevokeStaleModulesAsync` `:614`) geri alır.

Okuma kesin değilse hiçbir şey yazılmaz.

**İki profil, tek rol.** İki modül aynı rolü besler. Her profil yalnız kendi `SourceModuleCode` satırlarını ekler ve siler. Rol, ilk profil
yaratır; ikincisi var olan `IsSystem` rolü kullanır (`CreateSystemRoleIfMissingAsync` tekrar güvenlidir). Bir modülün hakkı düşünce
yalnız onun satırları silinir; rol durur. Sabitlenen sözleşme (FU32 rev 5.2, FU34 rev 1.1) iki profilin aynı rol adını paylaşmasını
ne açıkça izin verir ne yasaklar; bu, DL-2'den **önce** FU32 / FU34 sahibine sorulan açık karar K-7'dir (rev 1.1, F-1; ölçüm Implementation
Notes "K-7 ölçümü"). K-7'nin cevabı gelmeden DL-2 başlamaz; hiçbir seçenek uymazsa K-3 (b) sorulur.

**Açık atama satırları.** Kiracı yöneticisinin role eklediği iki anahtar `GrantSource = Manual` satırıdır (`AssignPermissionCommandHandler.cs:81-82`).
Profil bu satırları ne ekler ne siler. Hak düşüşü ve yeniden eşitleme onları korur; genel geri alma yalnız `Module` satırlarını siler
(AC-13). Rol silinmez, bu yüzden Manual satırlar rolle birlikte kalır.

**Admin ve Viewer.** İki modül profile geçince Admin ve Viewer satırları profil tarafından planlanır. Sonuç bugünkü genel kuralla aynıdır:
- Admin bildirilenlerin tamamını alır, eksi ExplicitGrantOnly;
- Viewer `read` eylemlileri alır, eksi `ViewerAutoGrantExcludedPermissions`.

Fark, satırların artık denetlenmesidir (FU34 "Admin ve Viewer" maddesi).

**Var olan kiracılar.** İki modül kodu main'de hiçbir manifestte yoktur; bu yüzden kiracıların bugün bu kodlarla hakkı olması beklenmez.
Bu bir çıkarımdır, ölçülmedi. DL-2 her ortamda salt okunur sayar (AC-22). Sayı sıfır değilse koşucu ayrı karar ister (Follow-up).

**Token bayatlığı.** Yeni rol ve izin satırları kullanıcı tokenına bir sonraki tokenda girer (en çok 120 dakika; FU32 K-10 (a) emsali).

**Fiziksel silme.** Profilin geri alma yolu FU31 / FU32 / FU34 gibi fiziksel siler ve her silmeden önce denetim satırı yazar. Bu paket
istisnayı yalnız iki yeni profilin yolu için ister. «Onayla» sözü bunu kapsar; kart ayrı satır gösterir.

## Layout & Shell Contract

`shell: none`. Yeni `.cshtml` sayfası yok; yazılacak `Layout = "..."` satırı yok. Değişen üç `_IndexL10n.cshtml` kısmi görünümdür;
yalnız sözlük girişi eklenir, düzen satırı değişmez.

## Backend File Convention

CQRS komut / sorgu / işleyici / doğrulayıcı yoktur (yeni yazma komutu yok). Golden Reference klasör yapısı uygulanmaz.
- DL-1 emsali PR #466: `Domain/Authorization/ExplicitGrantOnlyPermissions.cs`'e `const` + `Keys`.
- DL-2 emsali FU31 / FU32 / FU34: hak profilleri `Application/Common/Services/{Modül}EntitlementGrantProfile.cs` (saf, statik); kalıcılık
  düzenekte; eşitleme servisi yalnız dağıtır.

Testler `tests/Diten.AuthService.Application.Tests/Roles/` ve `Users/` altındadır.

## Frontend File Contract

Yeni sayfa, JS ya da CSS yok. Yalnız DL-2'de şunlar değişir:
- yedi `SharedResource.{lang}.resx` dosyasında iki anahtar;
- üç `_IndexL10n.cshtml` köprüsünde giriş;
- `frontend/Diten.Web.Tests/Governance/ProcurementManagerRoleL10nGuardTests.cs`.

Kullanıcıya görünen metin hardcoded değildir. Profil dizesi (en) yalnız rol yaratılırken saklanan değerdir. İzin etiketleri için yeni
fiil gerekmez: `approve` ve `evaluate` köprüde vardır (MOD-0141 `:275`, MOD-0145 `:220`).

## Validation Rules

| Kural | Nerede | Sonuç |
|---|---|---|
| İki anahtar `Keys`'te, büyük-küçük harf duyarsız (`OrdinalIgnoreCase`, `:125`) | `ExplicitGrantOnlyPermissions` | `PROCUREMENT.REQUISITIONS.APPROVE` de süzülür |
| Kardeş anahtarlar listede değil (`procurement.requisitions.read`, `.submit`, `procurement.sourcing.award`, `procurement.purchase-orders.approve`) | aynı | Kardeşler bugünkü gibi otomatik yollardan gider (K-6) |
| Otomatik yolların hiçbiri iki anahtarı yazmaz | `:204`, `:39`, `:350` | Satır yok, bilgi günlüğü (tam katalog) |
| Açık atama kiracı bağlamında katalogda olmayan izni reddeder | `AssignPermissionCommandHandler.cs:65-69` | Manifest gelmeden açık atama 403 |
| Profil yalnız modül koduyla tanınır (`procurement-requisition-po`, `procurement-sourcing`; normalize, Ordinal), önekle değil | Profil `AppliesTo` | `procurement-suppliers` genel döngüde kalır |
| Beyan bilinen kümenin boş olmayan alt kümesi | Tanımlayıcı denetimi | Bilinmeyen anahtar adıyla ret; eksik anahtar kabul |
| Rol şablonu ExplicitGrantOnly ile kesişmez | Profil sabiti + AC-11 (ii) | Statik guard |
| Rol adı Ordinal `ProcurementManager`; `IsSystem = false` aynı adlı rol atlanır | Rol çözümü | Kiracının kendi rolüne yazılmaz |
| Kiracı: her okuma ve yazma çağıranın `tenantId`'siyle | Düzenek | Kiracılar arası satır yok |

## Failure Path to Verify

- **Mükerrer:** aynı olay ikinci kez gelirse (yeni EventId) yeni satır, yeni rol, yeni denetim satırı oluşmaz. Eşzamanlı iki koşuda benzersiz
  dizin `(RoleId, PermissionId, TenantId)` ikinci eklemeyi reddeder ve denetim satırı tekil kalır. Açık atamada aynı anahtar ikinci kez
  verilirse 409 `PermissionAlreadyGranted` döner ve denetim satırı yazılmaz (`AssignPermissionCommandHandler.cs:75-77`, `:84-86`).
- **Eksik:** manifest `close` / `cancel` bildirmezse hata olmaz; rol bildirilenlerle kesişimi alır. Katalogda anahtar yoksa açık atama 403 döner.
- **Bilinmeyen anahtar:** manifest bilinen küme dışı bir anahtar bildirirse o modülün eşitlemesi reddedilir, hiçbir yazma olmaz, hata tutulur
  (kapalı kural; Dependencies bildirimi).
- **Yetkisiz:** yeni uç yok. `requisitions.approve` claim'i olmayan kullanıcı onay ucunda 403 alır (MOD-0141'in uç davranışı). İstisna
  SuperAdmin'dir: claim olmadan geçer (Follow-up). Rol atanmadan kimse yeni izin almaz; `userRoles`'a yazma yoktur.
- **Sıra bozulması:** Procurement manifesti Auth DL-1'den önce dağıtılırsa SuperAdmin (ve sayfa eylemiyse Admin) satırları oluşur ve
  kendiliğinden silinmez. AC-8 ölçer; kayıtla elle kaldırılır.
- **Ad çakışması:** kiracının kendi `ProcurementManager` rolü (`IsSystem = false`) varsa dokunulmaz ve bir `role_provisioning_skipped` yazılır.
- **Kesin olmayan okuma:** Platform okuması kesin değilse yazma olmaz ve olay yeniden denenir.
- **Kiracılar arası:** A'nın eşitlemesi B'nin rollerine dokunmaz (AC-16).

## Authorization Convention

**İki `const` (DL-1; gerekçe yorumu kod için zorunlu, metin CT önerisi).**

| `const` | Anahtar | Gerekçe (XML yorumunun özü) |
|---|---|---|
| `ProcurementRequisitionsApprove` | `procurement.requisitions.approve` | MOD-0018-FU33 (MOD-0141 R-1). Talep onayı ve reddi şirketin harcamasına karar verir. Dört göz kuralı kişinin kendi talebini onaylamasını durdurur, ama geniş dağıtımı durdurmaz. Modül eşitlemesi anahtarı her kiracı Admin'ine, tam katalog yolu SuperAdmin'e verirse onay yetkisi rol tasarımıyla değil, modül hakkıyla dağılır. Anahtar, Procurement onu bildirmeden önce listeye girer; bu yüzden hiçbir otomatik yol onu vermez ve bir kişi açıkça verir (Auth sahibi, yön kaydı 01, 2026-12-01). |
| `ProcurementSourcingEvaluate` | `procurement.sourcing.evaluate` | MOD-0018-FU33 (MOD-0145 M-5, R-1). Teklif puanı ödül kararını yönlendirir. Gerekçe aynıdır: yalnız açık atamayla (aynı kayıt). |

`Keys` kümesine iki ad eklenir. Toplam 17 olur.

**Rol → anahtar (tek tablo; testlerin beklenen kümesi buradan gelir):**

| Rol kodu | Otomatik küme (profil, `GrantSource = Module`; K-2 CT önerisi) | Yalnız açık atamayla role eklenen (K-1 (a)) | Şablona girmeyen | Dayanak |
|---|---|---|---|---|
| `ProcurementManager` (`procurement-requisition-po`) | `procurement.requisitions.read`, `procurement.purchase-orders.read`, `procurement.purchase-orders.approve`, `procurement.purchase-orders.close`, `procurement.purchase-orders.cancel` | `procurement.requisitions.approve` | `create`, `update`, `submit`, `delete`, `bulk-delete` (talep ve sipariş) | R-1; H-1 (MOD-0141 `:63`, `:276`); okumalar K-2 |
| `ProcurementManager` (`procurement-sourcing`) | `procurement.sourcing.read` | `procurement.sourcing.evaluate` | `create`, `publish`, `bid`, `award`, `delete`, `bulk-delete` | R-1; M-5 (MOD-0145 `:63`); okuma K-2 |

Paketlerin söylediği şunlardır:
- iki onay anahtarı Satın Alma Yöneticisi rolündedir (R-1);
- `close`, `cancel` ve red, `procurement.purchase-orders.approve`'u taşıyan roldedir, yani Satın Alma Yöneticisi'ndedir (H-1).

Okuma anahtarları paketlerde yazılı değildir; CT önerisidir (K-2). Gerekçe: onay düğmesi Details sayfasında çizilir ve sayfa `read` ister
(MOD-0141 `:221`, `:274`; MOD-0145 `:174`).

**Admin / Viewer:** iki onay anahtarını almazlar (DL-1). Öteki anahtarlarda bugünkü genel kural geçerlidir. `purchase-orders.approve` bugün
sayfa eylemi olarak Admin'e gider (hat dalı manifesti `:130`); bu paket bunu değiştirmez (K-6).

**Kapsam sınırı:** rol kiracı rolüdür; `platform.*` ya da `PlatformAdmin` kapsamlı anahtar almaz. İzin biçimi `{alan}.{kaynak}.{eylem}`
(`permission-key-standard`; `approve` Tier 2, `:134`; `evaluate` Tier 3, MOD-0145'te kayıtlı). Bu paket yeni anahtar yaratmaz.

**Görünen ad (`RoleName_ProcurementManager`) ve açıklama (`RoleDescription_ProcurementManager`):**

| Dil | Ad | Açıklama |
|---|---|---|
| en | Procurement Manager | Approves, rejects, closes and cancels purchase orders. Purchase requisition approval and supplier bid scoring are added to this role only by explicit assignment. |
| tr | Satın Alma Yöneticisi | Satın alma siparişlerini onaylar, reddeder, kapatır ve iptal eder. Satın alma talebi onayı ve tedarikçi teklifi puanlama izni bu role yalnız açık atamayla eklenir. |
| fr, es, zh, ar, ru | **Açık madde:** l10n-agent yazar; metin bu tabloya revizyonla girer. Bu sürümde çeviri yok | **Açık madde:** l10n-agent yazar; metin bu tabloya revizyonla girer |

**Beş dilin bağlanma yolu: revizyon yolu (rev 1.1, F-4).** l10n-agent fr, es, zh, ar ve ru ad ve açıklamasını yazar; metin bu tabloya
paketin revizyonuyla girer ve revizyon dar inceleme (CT-APR-02) alır. Yedi dilin tamamı bu tabloda ve onaylı sürümde olmadan DL-2 başlamaz
("Açık kararlar" DL-2 kapısı). l10n-agent teslim kaydının yalnız DL-2 iş notuna girmesi yolu kapalıdır: AC-18 ve guard testi yedi değeri
onaylı paketten alır (emsal `WarehouseRoleNameL10nGuardTests.cs:21` yedi dil, `:26-32` onaylı paket tablosu). Eksik bir dil varsa dilim bitmemiştir (kiracı modülü, 7 dil).
Açıklama K-1 ya da K-2'den farklı bir seçimle değişirse en ve tr de revizyonla değişir.

**V-1 (CT varsayımı).** Modül kodları `procurement-requisition-po` ve `procurement-sourcing` hat dalındaki manifestlerden okundu
(`aa3ea53d3`; MOD-0141 `:520`, MOD-0145 `:439` aynı değerleri anar); main'de değiller. DL-2 başında main'deki manifestten yeniden
ölçülür. Farklıysa profil sabiti main'e uyar ve sahibe bilgi verilir.

## Gateway / API Routing Decision

Gerekmez. Yeni uç yok. Canlı kabul var olan rotaları kullanır: `/api/requisitions/{requisitionId}/approve`,
`/api/sourcing/events/{rfxId}/bids/{bidId}/evaluation` (Procurement 5065, keşif "Gateway `requisitions` ve `sourcing` → 5065") ve
`/api/roles/{id}/permissions` (Auth 5056). Bu paket `ocelot.json`'a yazmaz.

## Acceptance Criteria

Ürün davranışı maddelerinin sabotajı **üretim kodunda** yapılır. Teslim kaydında "boz, kırmızı, geri koy, yeşil" biçiminde gösterilir.
Testler üretim kodunu çağırır: `DefaultRolePermissionTemplate`, `FullCatalogPermissionGrantService`, `EntitlementPermissionSyncService`,
`AssignPermissionCommandHandler`, iki profil ve düzenek. Beklenen kümeler yalnız Authorization Convention tablolarından gelir. Süreç
maddeleri (AC-8, AC-9, AC-10, AC-19, AC-21, AC-22) onay aracını, dal farkını ve ortam ölçümünü ölçer.

**DL-1:**

- [ ] AC-1 (zorunlu) — Liste:
  - (i) `ProcurementRequisitionsApprove` ve `ProcurementSourcingEvaluate` tam adlarıyla vardır;
  - (ii) `Keys` ikisini büyük-küçük harf duyarsız içerir;
  - (iii) `Keys.Count == 17`;
  - (iv) kardeşler içermez: `procurement.requisitions.read`, `procurement.requisitions.submit`, `procurement.sourcing.award`,
    `procurement.purchase-orders.approve`;
  - (v) dosya farkı yalnız eklemedir: `git diff` çıktısında `-` ile başlayan satır yok.

  Sabotaj (AC-1): `Keys`'ten `ProcurementSourcingEvaluate` çıkarılınca (ii) ve (iii) kırmızı.
- [ ] AC-2 (zorunlu) — Varsayılan şablon: katalogda iki anahtar ve kardeşi `procurement.requisitions.read` varken (`Scope = Tenant`)
  `SelectFor` SuperAdmin, Admin ve Viewer için iki anahtarı döndürmez. Kardeş bugünkü kurala göre SuperAdmin'de ve Viewer'da kalır.
  Sabotaj (AC-2): `DefaultRolePermissionTemplate.cs:204`'teki `!ExplicitGrantOnlyPermissions.Keys.Contains(p.Key)` kaldırılınca SuperAdmin vakası kırmızı.
- [ ] AC-3 (zorunlu) — Tam katalog: `GrantToFullCatalogRolesAsync` iki anahtar için satır yazmaz; kardeş için yazar. Sabotaj:
  `FullCatalogPermissionGrantService.cs:39-46` erken dönüşü kaldırılınca kırmızı.
- [ ] AC-4 (zorunlu) — Modül eşitlemesi: `GrantModuleWithKeysAsync` iki modülü işler:
  - `procurement-requisition-po`, beyan `procurement.requisitions.read`, `procurement.requisitions.approve`, `procurement.purchase-orders.approve`;
  - `procurement-sourcing`, beyan `procurement.sourcing.read`, `procurement.sourcing.evaluate`.

  Sonuç: Admin iki onay anahtarını almaz, kardeşleri alır; Viewer yalnız `read`'leri alır. Sabotaj (AC-4): `EntitlementPermissionSyncService.cs:349-351`
  süzgeci kaldırılınca Admin vakası kırmızı.
- [ ] AC-5 (zorunlu) — Açık atama. **Fikstür (rev 1.1, F-2 (a)):** kiracının `Admin` rolü. `Admin`, `RevokeModuleAsync`'ın genel yolunun
  gezdiği iki rolden biridir (`TargetRoleNames` = Admin, Viewer, `EntitlementPermissionSyncService.cs:96-97`; döngü `:468-476`). Aynı
  `Admin` rolünde ayrıca `procurement-requisition-po` kaynaklı bir `Module` satırı (`procurement.requisitions.read`) vardır.
  - (i) `AssignPermissionCommandHandler` iki anahtarı `Admin` rolüne verir: 204, `GrantSource = Manual` satırı, aktör kişi, tam bir
    `role_permission_granted`;
  - (ii) aynı atama ikinci kez 409 döner ve yeni denetim satırı yazılmaz;
  - (iii) `RevokeModuleAsync(tenant, "procurement-requisition-po", …)` (DL-1'de bu kod genel yoldan gider: PPM, depo profili ve ürün
    profili değildir, `:441-466`) `Module` satırını siler, iki Manual satırı silmez; ardından yeniden eşitleme de Manual satırları silmez.

  Sabotaj (AC-5): işleyiciye ExplicitGrantOnly reddi eklenince (i) kırmızı. `RevokeModuleAsync`'ta silme süzgecinin **tamamı** kaldırılır
  (`:486-488`'deki `.Where(rp => rp.GrantSource == GrantSource.Module && string.Equals(rp.SourceModuleCode, code, …))` silinir; `toRemove`
  gezilen rolün bütün satırları olur). Kırmızının nedeni koddadır: döngü `Admin`'i gezer (`:468-476`, `:479`), `GetByRoleAsync` rolün bütün
  satırlarını okur (`:481`), süzgeçsiz `toRemove` iki Manual satırı da içerir ve `RemoveByIdAsync` (`:493`) onları siler; (iii)'ün "Manual
  satır kalır" doğrulaması kırmızıya döner. Yalnız `GrantSource` koşulunu kaldırmak yetmez: Manual satırın `SourceModuleCode`'u `null`'dır
  (`RolePermission.ManualGrant`, `RolePermission.cs:49-50`), `:487-488`'deki `string.Equals(null, code)` yanlış döner ve satır yine kalır.
- [ ] AC-6 (zorunlu) — Gerileme:
  - var olan ExplicitGrantOnly testleri değişmeden yeşil: `SupplierPortalExplicitGrantPermissionTests` (yalnız `:65` sayısı),
    `LeaveExplicitGrantPermissionTests`, `DoctorInsightsPermissionSeedTests`, `KnowledgePermissionSeedTests`, `DefaultRolePermissionTemplateTests`;
  - `AccountKindTests` yalnız Repo Scope'taki satırlarla değişir.

  Sabotaj (AC-6): var olan bir anahtar (`leave.sync-runs.read`) `Keys`'ten çıkarılınca `LeaveExplicitGrantPermissionTests` kırmızı.
- [ ] AC-7 (zorunlu) — Kapalı yazıcı envanteri değişmez: DL-1 yeni yazıcı çağrısı eklemez. `ProductIdentityEntitlementReconciliationCommandContractTests`
  değişmeden yeşil. **Sabotaj yok; bu madde gerileme kanıtıdır (rev 1.1, F-2 (b)).** Gerekçe: DL-1'in tek üretim dosyası
  `ExplicitGrantOnlyPermissions.cs` Domain projesindedir. Envanterin taradığı kökler (`WriterRoots`,
  `ProductIdentityEntitlementReconciliationCommandContractTests.cs:339-349`; Auth için `:341-342`) Application, Api ve Persistence'tır,
  Domain değildir. Domain projesinin hiç `ProjectReference`'ı yoktur (`Diten.AuthService.Domain.csproj` → 0), yazıcı arayüzleri ise
  Application'dadır (`IRolePermissionRepository.cs`, `IRoleRepository.cs:5`, `Application/Common/Interfaces/`). Bu yüzden Domain'deki bir
  yazıcı çağrısı derlenmez; derlense bile taranmaz. DL-1'in dokunabileceği taranan bir üretim dosyası yoktur (AC-10 kapsamı); taranan bir
  dosyada kurulacak sabotaj DL-1'in değil, envanterin kendi gücünü ölçer ve o güç AC-17 sabotajında zaten gösterilir.
- [ ] AC-8 (zorunlu, süreç) — Dağıtım sırası, her ortam için (dev, test, canlı) teslim kaydında:
  - (i) DL-1 dağıtımından önce salt okunur ölçüm: katalogda iki anahtar var mı? Varsa hangi rollerde satırı var (`GrantSource`'la birlikte)?
  - (ii) DL-1 Auth sürümünün dağıtım zamanı, iki anahtardan birini bildiren ilk Procurement sürümünün dağıtım zamanından öncedir;
  - (iii) Procurement dağıtımından sonra varsayılan kiracının SuperAdmin rolünde ve her kiracının Admin rolünde iki anahtar için `System` ya da
    `Module` satırı **yoktur**. Bulunan satır rol ekranından denetimli yolla kaldırılır ve kayda yazılır.

  Sorgu metni ve tarih kayıtta yer alır; sorgu yazmaz. Sabotaj (AC-8, süreç): (iii) sorgusu, SuperAdmin satırı tohumlanmış bir test
  veritabanında koşulunca 1 döner; çıktı kayda yazılır.
- [ ] AC-9 (zorunlu, süreç) — Kod kapısı: kod, bu paket sürümünün CT-APR-02 incelemesi ve CT-APR-01 onay satırı main'e girdikten sonra
  yazılır. Teslim kaydı `python3 scripts/pack_approval.py check <paket>` çıktısını (çıkış 0) ve paket sha256'sını taşır. Sabotaj (AC-9): paketin
  bir boşlukla değiştirilmiş kopyasında `check` çıkış 0 vermez; ret çıktısı kayda yazılır.
- [ ] AC-10 (zorunlu, süreç) — DL-1 kapsamı: `git diff --name-only <taban>...HEAD` yalnız DL-1 Repo Scope dosyalarını gösterir. Listede
  `services/Diten.ProcurementService`, `services/Diten.Platform`, `gateway/`, `DefaultRolePermissionTemplate.cs`, `frontend/` yoktur.
  Sabotaj (AC-10, süreç): listeye bir Procurement dosyası eklenmiş dalda ölçüm farkı gösterir ve kabul durur.

**DL-2:**

- [ ] AC-11 (zorunlu) — Rol ve küme:
  - (i) `procurement-requisition-po` K-2 kümesini ve `requisitions.approve`'u bildirir, katalogda hepsi vardır, `GrantModuleWithKeysAsync`
    koşar. Kiracıda `IsSystem = true` `ProcurementManager` yaratılır. Rol tam olarak tablodaki otomatik kümeyi alır (`GrantSource = Module`,
    `SourceModuleCode = procurement-requisition-po`). `procurement.requisitions.approve` almaz.
  - (ii) Statik guard: iki profilin şablonu `ExplicitGrantOnlyPermissions.Keys` ile kesişmez.
  - (iii) Kiracının öteki rolleri değişmez.

  Sabotaj (AC-11): şablondan `procurement.purchase-orders.close` çıkarılınca (i) kırmızı; şablona `procurement.requisitions.approve` eklenince (ii) kırmızı.
- [ ] AC-12 (zorunlu) — İki profil, tek rol:
  - iki modülün hakkı olan kiracıda tek `ProcurementManager` olur; satırlar iki kaynaktan gelir;
  - `procurement-sourcing` hakkı düşünce yalnız `SourceModuleCode = procurement-sourcing` `Module` satırları silinir; rol ve
    `procurement-requisition-po` satırları kalır;
  - hak geri gelince tablo aynen geri gelir.

  Sabotaj (AC-12): geri alma `RoleId`'ye göre (kaynak süzgeci olmadan) silecek biçime getirilince kırmızı.
- [ ] AC-13 (zorunlu) — Açık ekleme rolde kalır:
  - yönetici `POST api/roles/{id}/permissions` ile `procurement.requisitions.approve`'u `ProcurementManager`'a ekler: 204, Manual satır,
    `role_permission_granted`;
  - ardından yeniden eşitleme, hak düşüşü ve hak dönüşü Manual satırı değiştirmez.

  Sabotaj (AC-13): profil uygulaması "rolde yalnız şablon kalsın" diye Manual satırları da budayacak biçime getirilince kırmızı.
- [ ] AC-14 (zorunlu) — Ad çakışması: kiracıda `IsSystem = false` `ProcurementManager` varken eşitleme iki kez koşar. O role hiçbir satır
  yazılmaz; adı, açıklaması ve izinleri aynen kalır; tam bir `role_provisioning_skipped` yazılır. Eşitleme hata vermez. Sabotaj (AC-14): rol
  çözümünden `IsSystem` denetimi kaldırılınca kırmızı.
- [ ] AC-15 (zorunlu) — Denetim:
  - rol yaratımında bir `role_created`;
  - her eklemeden sonra bir `role_permission_granted`;
  - her silmeden önce bir `role_permission_revoked`;
  - kimlikler `fu33-rp` / `fu33-src` önekli ve deterministik; `source` = `fu33-procurement-requisition-po-sync` / `fu33-procurement-sourcing-sync`;
  - aynı girdi için iki profilin kimlikleri farklıdır;
  - tekrar koşuda yeni satır yoktur;
  - yerel yazım hatasında silme yapılmaz.

  Sabotaj (AC-15): kimlik her çağrıda yeni `Guid` yapılınca tekrar koşuda ikinci satır oluşur ve kırmızı; `fu33-src` öneki `fu33-rp` yapılınca
  kimlik ayrılığı vakası kırmızı.
- [ ] AC-16 (zorunlu) — Gerçek Mongo ve kiracı yalıtımı (`ProcurementManagerRoleMongoTests`, `diten_auth_fu33_itest`, kendi mongod'u,
  27017 yasak; sahte ya da bellek içi depo bu maddeyi kapatmaz; test atlanmaz). Kapsam: AC-11 sayıları, tekrar oynatma, AC-12, AC-13,
  AC-14. A kiracısının eşitlemesi B'de satır yaratmaz, silmez, değiştirmez; A'nın yeni satırlarının `TenantId`'si A'dır. Sabotaj (AC-16):
  `RolePermission.ModuleGrant(…, tenantId, …)` kiracısı `PlatformSystemTenant.Id` yapılınca kırmızı.
- [ ] AC-17 (zorunlu) — Otomatik kullanıcı ataması yok:
  - sıfır `userRoles` yazması;
  - yeni dosyaların yazıcı satırları (`AssignAsync`, `TryRemoveByIdAsync`, `CreateSystemRoleIfMissingAsync`) envanterde ayrı sabitte,
    gerekçe yorumuyla.

  Sabotaj (AC-17): profil yoluna ikinci bir `AssignAsync` çağrısı eklenince `ClosedWriterInventory_WhenAuthorityMutationCallChanges_RequiresPackCorrection` kırmızı.
- [ ] AC-18 (zorunlu) — Yerelleştirme:
  - `RoleName_ProcurementManager` ve `RoleDescription_ProcurementManager` yedi `SharedResource.{lang}.resx` dosyasında, değerler bu paketin
    tablosuyla eşit; yedi değer bu paketin onaylı sürümündeki tablodan gelir (beş dil l10n-agent metni, revizyon yolu, F-4);
  - üç köprü girişi taşır;
  - `ProcurementManagerRoleL10nGuardTests` rol adını profil dosyalarından okur.

  Sabotaj (AC-18): bir dilden `RoleDescription_ProcurementManager` silinince ya da bir köprüden giriş çıkarılınca kırmızı.
- [ ] AC-19 (zorunlu, süreç + birim) — DL-2 kapısı ve sürüklenme:
  - (i) DL-2'nin tabanında iki manifest dosyası vardır; `ModuleCode` değerleri V-1 ile aynıdır; `requisitions.approve` ve `sourcing.evaluate`
    bildirilmiştir (`git grep` çıktısı teslim kaydında). Sağlanmıyorsa DL-2 başlamaz.
  - (ii) Birim testi iki manifest dosyasının metnindeki `"procurement.*"` anahtarlarını okur (proje başvurusu yok) ve profilin bilinen
    kümesine eşit olduğunu doğrular.

  Sabotaj (AC-19): (i) ölçümü bugünkü tabanda koşulunca "başlamaz" verir; (ii) profilde bir anahtarın yazımı değiştirilince kırmızı.
- [ ] AC-20 (zorunlu, E4 canlı) — DL-2 canlı tur (Gateway 5000). Önce Auth katalogunda iki anahtarın varlığı ölçülür (Q354; yoksa tur
  "ortam ayarı" diye durur). Adımlar:
  - `ProcurementManager` rol ekranlarında tr ve en arayüz dillerinde adıyla ve açıklamasıyla görünür;
  - yalnız `ProcurementManager` atanmış, açık ekleme yapılmamış kullanıcı onay ucunda 403 alır;
  - yönetici `requisitions.approve`'u role ekler; kullanıcı yeni token alınca başka kullanıcının `Submitted` talebini onaylar (200);
  - kendi talebinde 403 `REQUISITION_SELF_APPROVAL_FORBIDDEN` alır;
  - teklif puanında aynı iki adım (`sourcing.evaluate`).

  SuperAdmin ile ölçüm yapılmaz (kısayol, Follow-up). Sabotaj (AC-20): — (E4 gözlem kanıtı; ürün sabotajları AC-11…AC-17'dedir).
- [ ] AC-21 (zorunlu) — Gerileme ve donuk dosyalar:
  - (i) FU31 dosyaları ve depo bölümü bayt bayt aynı (sha256 teslim kaydında);
  - (ii) `DefaultRolePermissionTemplate.cs` ve `ExplicitGrantOnlyPermissions.cs` DL-2'de farksız;
  - (iii) FU31 / FU34 / FU32 (main'deyse) profil testleri ve DL-1 testleri değişmeden yeşil;
  - (iv) `git diff --name-only` yalnız DL-2 Repo Scope dosyaları.

  Sabotaj (AC-21): `SelectForRole` Viewer dalından `ViewerAutoGrantExcludedPermissions` dışlaması kaldırılınca FU31 testi kırmızı.
- [ ] AC-22 (zorunlu, süreç) — Var olan kiracılar: her ortamda "iki modül kodundan birinin hakkı olan ve `IsSystem` `ProcurementManager`
  rolü olmayan kiracı" sayısı, sorgu metni ve tarihiyle teslim kaydına yazılır; sorgu yazmaz. Sayı sıfır değilse sahibe sorulur
  (Follow-up). Sabotaj (AC-22, süreç): sorgu bilinen bir eksik kiracılı test veritabanında koşulunca 1 döner.

## Test Expectations

| Alan | Gerekli kanıt |
|---|---|
| Liste birim | Tam adlar, büyük-küçük harf, sayı 17, kardeşler dışarıda, yalnız ekleme (AC-1) |
| Üç otomatik yol | Varsayılan şablon, tam katalog, modül eşitlemesi; elle yazılmış depolar üzerinden üretim sınıfları (AC-2…AC-4) |
| Açık yol | `AssignPermissionCommandHandler` verir, 409 tekrar, Manual satır geri almada kalır (AC-5, AC-13) |
| Gerileme | Var olan ExplicitGrantOnly testleri, FU31 bayt aynılığı, varsayılan şablon farksız (AC-6, AC-21) |
| Profil birim | Küme eşitliği, şablon ∩ ExplicitGrantOnly = boş, modül koduyla tanıma, manifest sürüklenmesi (AC-11, AC-19) |
| Düzenek birim | İki profil tek rol, ad çakışması, geri alma, deterministik kimlikler (AC-12, AC-14, AC-15) |
| Gerçek Mongo | `diten_auth_fu33_itest`, kendi mongod'u, 27017 yasak; tekrar vakaları yeni EventId'li ikinci olaydır (AC-16) |
| Envanter | Kapalı yazıcı envanteri (AC-7, AC-17) |
| Yerelleştirme | `frontend/Diten.Web.Tests` guard testi (AC-18) |
| Süreç | `pack_approval.py check`; dilim başına `git diff --name-only`; dağıtım sırası ve satır ölçümü; DL-2 kapı ölçümü; kiracı sayımı (AC-8, AC-9, AC-10, AC-19, AC-22) |
| Canlı | Gateway 5000 üzerinden, katalog ön ölçümüyle, iki ayrı kullanıcı (AC-20) |
| Derleme / takımlar | Odaklı Auth testleri, tam AuthService takımı, Auth API Release derlemesi. DL-2'de ayrıca Web derlemesi ve odaklı `Diten.Web.Tests`. Gerçek sayılar ve önceden bilinen kırmızılar taban karşılaştırmasıyla raporlanır |

**Kaynak istek eşlemesi:**

| Kaynak | İstek | Bu paketteki karşılığı |
|---|---|---|
| Yön kaydı 01 madde 2 | İki anahtar `ExplicitGrantOnlyPermissions`'a; rol ayrı FU | DL-1 AC-1…AC-7; DL-2 |
| Yön kaydı 01 madde 3 | Auth her ortamda Procurement'tan önce; liste satır silmez | AC-8; Runtime Constraints |
| Yön kaydı 01 "Açık" | MOD-0358 sınırı; rolün izin kümesi Satın Alma'dan | Ownership and Boundaries; K-2 |
| 12-17 satır 10 | Rol kodu `ProcurementManager`; paket şimdi, kod Satın Alma bildirdikten sonra | Künye; K-4 |
| R-1, H-1, M-5 (Satın Alma) | İki onay anahtarı ve `close` / `cancel` / red Satın Alma Yöneticisi rolünde | Authorization Convention; AC-11, AC-13, AC-20 |

Kural üretim koduyla ölçülür; her sabotaj üretim kodunu bozar, test sahtesini değil.

## Page Help (UXH-001)

Yeni sayfa yok, sayfa yardımı yok, tur gerekmez. Mevcut rol ekranlarına yalnız rol adı ve açıklaması kaynağı eklenir.

## Ready-for-dev Checklist

- [x] Golden Reference kararı yazıldı (`none`; gerekçe künye notunda).
- [x] Frontmatter zorunlu alanları dolu; `parent: MOD-0018`, `consumer_module: [MOD-0141, MOD-0145]`.
- [x] Kimlik ön kontrolü 2026-12-17 (çıkış 0; künye notu).
- [x] Layout & Shell Contract: `.cshtml` sayfası yok, yazılacak `Layout` satırı yok.
- [x] Validation Rules, Failure Path (mükerrer, eksik, yetkisiz, eşzamanlılık, sıra bozulması), Authorization Convention, Gateway kararı.
- [x] Audited Events: yeni yazma komutu yok; eşitlemenin denetim satırları yazılı.
- [x] Acceptance Criteria kimlikli; ürün maddelerinde üretim kodu sabotajı.
- [x] MOD-0358 sınırı yazıldı (limit ve yetki devri yok).
- [ ] Bağımsız inceleme (CT-APR-02) ve `reviews.tsv` satırı; açık ENGEL yok.
- [ ] Sahibin bu sürüme «onayla» sözü. V-1, V-2 ve fiziksel silme istisnası kartta ayrı satırdır. Kartta ayrıca bir **bilgi satırı**
  vardır (rev 1.1, F-3): Satın Alma hattına bildirimin durumu — gönderildi mi, Satın Alma aldı mı (tarih ve kayıt yolu; yoksa
  "gönderilmedi" / "alınmadı"). Bilgi satırıdır; «onayla» sözünü koşula bağlamaz, DL-1 kapısı ise iki kaydı ister.
- [ ] CT-APR-01 onay satırı (yüksek risk; paketi yazmamış onaylayıcı).
- [ ] K-4 kararı (DL-1'i engeller).
- [ ] K-1, K-2, K-3 kararları (DL-2'yi engeller).
- [ ] K-7: FU32 / FU34 sahibinin iki profilin sabitlenen sözleşmeye oturuşuna cevabı (DL-2'yi engeller; DL-2'den önce sorulur).
- [ ] K-5: kayıt satırı için ayrı söz; söz gelirse satır ayrı commit'le yazılır.
- [ ] l10n-agent beş dilin adını ve açıklamasını yazdı ve metin bu paketin tablosuna revizyonla, dar incelemeyle girdi (DL-2; F-4 revizyon yolu).
- [ ] Satın Alma hattına (CT · Destek üzerinden) dağıtım sırası ve kapalı küme bildirimi: gönderildi kaydı ve Satın Alma'nın aldı kaydı (Dependencies; DL-1 kapısı, F-3).
- [ ] MOD-0358 sahibine bilgi (XMC-001).

## Implementation Notes

**Neden iki anahtar açık atamaya, rol ayrı dilime.** Liste ile rol iki farklı zamana bağlıdır:
- Liste, anahtarlar kataloğa girmeden **önce** her ortamda çalışmalıdır. Sonradan gelirse var olan satırı silmez (MOD-0140 `:352`).
- Rol ise anahtarların manifestte bildirilmesine bağlıdır, çünkü profil bildirilen anahtarla kesişir.

Tek dilim olsaydı liste manifesti beklerdi ve sıra kuralı bozulurdu. Bu yüzden iki dilim var.

**K-1 ölçümü: süzgecin yeri.** `GrantPermissionsToRolesAsync` iki ExplicitGrantOnly anahtarını **bütün** profil dallarından önce süzer
(`:349-351`; FU31 dalı `:360`, ürün profilleri `:366`, genel döngü `:402`). Bu yüzden hak eşitlemesinden gelen hiçbir rol, FU34 / FU32
düzeneğiyle kurulan rol dahil, bu anahtarları alamaz. K-1 (a) bugünkü kodla uyumludur. K-1 (b) şunları ister:
- süzgeç için tek rollük bir istisna;
- sınıf açıklamasının (`:3-7`: "Only an authorized person's explicit role-permission assignment may grant one") değişmesi;
- PR #466 testlerinin (c) maddesinin ayrık bir vakayla yeniden düşünülmesi.

Yön kaydı 01'in ilk kapsam önerisi "roller iki anahtarı otomatik almaz" der.

**K-3 ölçümü (rol düzeneği).** Auth'ta hakla açılan rol için bugün üç yol vardır. Dördüncüsü tasarımdadır (FU34 Implementation Notes):
1. Ürün profilleri yolu: aynı adlı sistem dışı rolde atlamak yerine fırlatır (`:926`, `:955`) ve satırları denetlemez.
2. Genel döngüye küçük tablo: denetimsizdir (`:430`, `:493`).
3. FU31 depo yolu: depoya bağlı ve donuktur.
4. FU32 / FU34 `RoleGrantProfile` düzeneği.

FU33 dördüncüyü kullanır (K-3 (a)), çünkü FU34 ile aynı yoldur ve dördüncü bir düzenek getirmez. Bedeli kapalı kümedir: profil, iki
Satın Alma modülünün **bütün** bildirilen anahtarlarını bilmelidir. Satın Alma hattı her yeni anahtar için önce bu paketin revizyonunu ister.
Satın Alma modülleri hâlâ dilim alıyor (MOD-0141 DL-8…DL-10, MOD-0145 DL-7); bu bedel FU34'teki tek modüllük durumdan büyüktür. K-3 (b)
bu bedeli kaldırır, ama yeni kod getirir.

**K-7 ölçümü: iki profil sabitlenen sözleşmeye oturuyor mu (rev 1.1, F-1).** Sözleşme: FU32 rev 5.2 `:397` — `RoleGrantProfile`
alanları modül kodu, **tek** anahtar öneki, bilinen küme, roller, denetim öneki, denetim kaynağı adı; FU34 rev 1.1 `:89` — "profil dosyası
başına bir modül kodu, bir rol". İki soru ayrı ölçüldü:
1. **Önek.** `procurement-requisition-po` iki kaynağı kapsar: `procurement.requisitions.*` ve `procurement.purchase-orders.*` (hat dalı
   `aa3ea53d3`, `RequisitionPurchaseOrdersManifestProvider.cs:34`, `:86`). Önek "kaynak öneki" okunursa (`procurement.requisitions.`)
   profil iki önek ister ve sözleşmeye **uymaz**. Önek "alan ad alanı" okunursa (`procurement.`) tek önek yeter ve **uyar**. Emsal kod
   ikinci okunuşu taşır: FU32 profil biçimini FU31'e bağlar (FU32 `:921`); FU31'de `PermissionPrefix = "warehouse."`
   (`PutawayPickingPackingEntitlementGrantProfile.cs:19`) birçok kaynağı kapsar (`:22-42`) ve kaynak, önekten sonraki parçadır (`:174`).
   FU32'nin kendi sayım modülü de dört kaynak taşır (`cycle-count.counts`, `.variances`, `.settings`, `.evidence`;
   `CycleCountPermissions.cs:12-57`). Katalog anahtarı `{module}.{resource}.{action}` biçimindedir (`Permission.cs:52`, `:58`):
   `procurement.purchase-orders.approve` için kaynak `purchase-orders`'tır. **Önek değerleri (CT önerisi):** `procurement-requisition-po`
   → `procurement.`; `procurement-sourcing` → `procurement.`. İki profil aynı öneki paylaşır; tanıma yalnız modül koduyladır (FU32 `:419`),
   önek yönlendirme yapmaz. Bu bir CT okumasıdır; sözleşme metni önekin anlamını yazmaz. (a) okunuşunda değerler
   `procurement.requisitions.` + `procurement.purchase-orders.` ve `procurement.sourcing.` olur.
2. **İki profil, tek rol.** FU33'ün her profil dosyası bir modül kodu ve bir rol taşır; FU34 `:89` harfiyen sağlanır. Ama sözleşme iki
   profilin **aynı rol adını** paylaşmasını ne izin ne yasak olarak yazar (FU32 rev 5.2 ve FU34 rev 1.1 metninde bunu düzenleyen madde
   yok; `git grep -n -i -E "iki profil|aynı rol|tek rol"` eşleşmeleri ya ayrı rollere ya başka işe aittir, ör. FU34 AC-19 `:451`
   "iki modülün hakkı olan kiracıda iki rol"). Kopyalanan FU31 adımları kaynağa göre çalışır: plan yalnız kendi
   `SourceModuleCode` satırlarını siler (`EntitlementPermissionSyncService.cs:1200`, `IsSourceGrant` `:1540-1542`), rolde başka kaynaktan
   gelen satırı olduğu gibi bırakır (`:1208`), hak düşüşü yalnız kaynak satırlarını siler (`RevokeSourceGrantsAsync` `:1133-1141`). Bu
   yüzden satır düzeyinde çakışma beklenmez (çıkarım; düzenek kodda yok). **Uyup uymadığı ölçülemez**, çünkü sözleşme üç noktayı yazmaz:
   (i) rolü hangi profil yaratır ve `role_created` hangi denetim önekiyle yazılır (ilk koşan); (ii) saklanan `DisplayName` / `Description`
   ilk yaratanınkidir, iki profil aynı dizeyi taşımalıdır; (iii) ad çakışmasında her profil kendi `role_provisioning_skipped` satırını
   yazar, iki modülü olan kiracıda iki satır olur (FU31'in "recorded once" kuralı `:1145` tek profil içindir).
3. **(b) bölme ölçümü.** `procurement-requisition-po`'yu önek başına iki profile bölmek aynı modül kodunu iki profile verir. İkisi aynı
   `SourceModuleCode` ile yazar; `:1200` süzgeci profile değil kaynak koduna baktığı için biri ötekinin satırlarını "fazla" sayıp siler.

Sonuç: (1) CT okumasıyla uyar, (2) sözleşmenin sustuğu yerdir. İkisi birlikte K-7 olarak DL-2'den önce FU32 / FU34 sahibine sorulur.

**Plan hizalaması.** Plan satırı verilmedi: iki dilim `plan kimliği yok` / `plan satırı yok`. Paket yeni plan MVP'si ya da yetenek kimliği
getirmez; MOD-0141 ve MOD-0145'in Auth eşlemesidir.

**Ölçülemeyenler (bu sürüm):**
- Ortamlarda Auth katalogunda iki anahtarın bugün olup olmadığı ve SuperAdmin satırı (AC-8 (i) ölçer).
- İki modül koduyla hakkı olan kiracı sayısı (AC-22).
- `RoleGrantProfile` düzeneğinin iki profili tek role bağlamayı çalışırken nasıl taşıdığı. Düzenek kodda yok; sözleşme metni ve emsal
  kod ölçüldü ("K-7 ölçümü"); davranışın kendisi ancak düzenek main'e girince ölçülür.
- Satın Alma manifestlerinin main'e ne zaman gireceği ve hangi anahtarları sayfa eylemi, hangilerini `ApiPermissions` olarak bildireceği.
- CI'nin bir Procurement PR'ında Auth testlerini koşup koşmadığı (AC-19 (ii) sürüklenmesinin hangi PR'da kızaracağı).

## Follow-up Items

- **SuperAdmin kısayolu (yön kaydı 01 bulgusu; Satın Alma sahibi, XMC-001).** `PermissionAuthorizationHandler.cs:11-15` SuperAdmin'i claim'e
  bakmadan geçirir. Liste SuperAdmin'e kalıcı satır yazılmasını önler, ama onay ve puan uçlarını SuperAdmin'e kapatmaz. Emsal çözüm
  MOD-0140 F-1 (a)'dır (`MOD-0140-supplier-onboarding.md:467`): uç `[HasPermission]`'a ek olarak `User.HasClaim("permission", …)` denetler.
  Ortak işleyiciye dokunulmaz. Karar ve iş Satın Alma hattınındır; CT · Destek sonraki işler listesine yazdı. Bu paket bunu yapmaz.
- **Satın Alma paketlerine dağıtım sırası (Beste).** MOD-0141 DL-8 / DL-10 ve MOD-0145 DL-7'ye kapı maddesi: FU33 DL-1 her ortamda önce.
  Rol kodu `ProcurementManager` MOD-0141 `:487` ve MOD-0145 `:427`'ye yazılır.
- **MOD-0358'e bilgi.** FU33 ikili RBAC'tır. Tutar limiti, yetki devri ve vekâlet MOD-0358 geldiğinde onay kararına eklenir; FU33'ün rolü ve
  anahtarı değişmeden kalır.
- **K-6 (b) seçilirse** ayrı FU ya da bu paketin revizyonu: `procurement.purchase-orders.approve` (ve gerekirse `close` / `cancel`)
  listeye; yeni sahip sözü gerekir.
- **Var olan kiracılar.** AC-22 sayısı sıfır değilse koşucu dalı (FU32 DL-1 koşucusu; FU34 K-4 deseni).
- **Bilgi (Satın Alma).** Bugün iki ucu sıradan kullanıcı çalıştıramaz (anahtar katalogda yok; Runtime Constraints). Canlı kullanım manifestleri bekler.

## Audited Events

**Servisin denetim altyapısı bugün:** `auth-kullanici-iletimi` (yol `b`, kabul edilmiş); `auth-gunlugu` ve `auth-rbac-gunlugu` `aday`
(`tests/architecture/audit-ledger/Diten.AuthService.md:12-14`). Rol olayları `IRoleAuditRecorder` ile yerelde kesin, Platform'a en iyi
çaba yazılır.

**Bu paket yeni yazma komutu eklemez ve mevcut bir yazma komutunu değiştirmez.**
- DL-1 statik bir listeyi değiştirir; kendisi kayıt üretmez.
- İki anahtarın açık ataması mevcut `AssignPermissionCommand` yoludur. O yol zaten `role_permission_granted` yazar
  (`AssignPermissionCommandHandler.cs:94-95`, `RecordAsync` çağrısı, rev 1.1 F-5; `RoleAuditEvents.cs:21`); bu paket onu değiştirmez.
- DL-2'nin yazması hak eşitlemesinin sistem yolundadır ve FU31 / FU32 / FU34 yöntemiyle denetlenir:
  - `role_created` (`RoleAuditEvents.cs:18`);
  - `role_permission_granted` (`:21`);
  - `role_permission_revoked` (`:22`; silmeden önce);
  - `role_provisioning_skipped` (`:28`).

  Kimlikler deterministiktir: `fu33-rp`, `fu33-src`. `source` alanları `fu33-procurement-requisition-po-sync` ve
  `fu33-procurement-sourcing-sync`'tir. İkinci koşu ikinci satır üretmez.

Yeni olay adı yoktur; Platform denetim ekranı etiketleri değişmez. Profile geçişten sonraki ilk koşu, var olan Admin / Viewer satırları için
geç kayıt (`recordedLate = true`) yazar.

| Komut | Olay adı | Nesne (tür) | Yol | Önceki/sonraki ya da değişen alanlar | İstisna sınıfı + gerekçe |
|---|---|---|---|---|---|
| (yeni yazma komutu yok) | — | — | — | — | — (sayılacak komut yok; Owned Objects) |

- **Kayda yazılmayan:** token, e-posta, ad-soyad, talep, sipariş ya da teklif içeriği. Satırlar yalnız kimlikleri, rol adını, anahtar adını,
  kaynak modül kodunu ve tetikleyiciyi taşır.
- **Okuma denetimi:** yok; bu paket okuma ucu açmaz.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | çekirdek dilim — iki anahtar (procurement.requisitions.approve, procurement.sourcing.evaluate) ExplicitGrantOnlyPermissions'a, anahtar başına gerekçeli const (PR #466 deseni); üç otomatik yol vermez, açık atama verir; Auth sürümü her ortamda iki anahtarı bildiren Procurement sürümünden önce dağıtılır; AC-1…AC-10 | Module Summary, Ownership and Boundaries, Owned Objects, Repo Scope, Dependencies, Runtime Constraints, Validation Rules, Failure Path to Verify, Authorization Convention, Acceptance Criteria, Test Expectations, Audited Events | E4 | plan kimliği yok | plan satırı yok |
| DL-2 | ProcurementManager sistem rolü (DL-1'e dayanır): iki hak profili, K-2 otomatik kümesi, iki onay anahtarı yalnız açık atamayla role eklenir, rol kişilere yalnız açık atamayla verilir; 7 dilli ad ve açıklama; kapı iki Satın Alma manifestinin anahtarları main'de bildirmesi ve RoleGrantProfile düzeneğinin main'de olması; AC-11…AC-22 | Owned Objects, Repo Scope, Dependencies, Runtime Constraints, Validation Rules, Failure Path to Verify, Authorization Convention, Acceptance Criteria, Test Expectations, Audited Events | E4 | plan kimliği yok | plan satırı yok |

DL-1 bu paketin çekirdek dilimidir. Sıra:
- DL-1 her ortamda, iki anahtarı bildiren ilk Procurement sürümünden önce dağıtılır.
- DL-2, DL-1 main'de ve iki manifest ile düzenek main'deyken başlar.

Paket tek «onayla» sözü ve tek CT-APR-01 satırıyla onaylanır; dilim başına onay yoktur. Her ürün iş notu `Kapsanan dilim:` satırıyla tek
dilim taşır. Kanıt seviyesi E4'tür: kalıcılık, RBAC / kiracı, denetim ve hata yolları. DL-1 ayrıca ortam başına dağıtım sırası kaydı
(AC-8), DL-2 canlı tur (AC-20) ister. Dilim başına engeller "Açık kararlar" ilk tablosundadır.

## Açık kararlar

**Dilim kapıları:**

| Dilim | Engelleyen açık karar / bağımlılık |
|---|---|
| DL-1 | Kod kapısı (AC-9); K-4; Satın Alma bildirim kaydı (rev 1.1, F-3): bildirimin CT · Destek üzerinden Satın Alma hattına gittiğini ve Satın Alma hattının (Beste) aldığını gösteren iki kayıt (tarih ve kayıt yolu), DL-1 kodundan önce teslim kaydında. Dağıtım kapısı: Procurement manifest sürümünden önce, her ortamda (AC-8) |
| DL-2 | Kod kapısı; DL-1 main'de; K-1, K-2, K-3, K-7; iki manifest main'de ve iki anahtarı bildiriyor (AC-19); K-3 (a) ise `RoleGrantProfile` düzeneği main'de (FU34 DL-1 ya da FU32 DL-3): sabitlenen sürüm — FU32 rev 5.2 (sha256 `d53a023e3db6c9312c4468519cc4e10e6a1ec9e92e2f72132c939dc91c521117`, commit `7d0b6505f`) ve FU34 rev 1.1 (sha256 `67d12298e5ca3c806c3c77d74aff3eee4b9e9a8a7b29a8e61c56e87538c6b21e`, commit `c42d90f9d`) — ya da aynı sözleşmeyi taşıyan onaylı sonraki sürüm main'de; yedi dil paket tablosunda, onaylı sürümde (F-4; l10n-agent beş dil metni) |

**Kararlar:**

| # | Konu | Seçenekler | CT önerisi (karar değil) | Sahip | Engellediği dilim |
|---|---|---|---|---|---|
| K-1 | İki onay anahtarı `ProcurementManager`'a nasıl girer? | (a) Otomatik girmez. Yönetici role açıkça ekler; rol öteki anahtarları otomatik alır · (b) Dar istisna: sistem yolu iki anahtarı yalnız `IsSystem` `ProcurementManager` rolüne yazar (süzgeç ve sınıf açıklaması değişir) · (c) Rol hiçbir anahtarı otomatik almaz | **(a):** yön kaydı 01 "roller iki anahtarı otomatik almaz"; süzgeç bugün bütün profillerden önce (`:349-351`); listenin tek kuralı korunur. Bedel: kiracı başına iki tıklama | MOD-0018 sahibi | DL-2 |
| K-2 | Rolün otomatik izin kümesi (okuma ve yazma) | (a) `procurement.requisitions.read`, `procurement.purchase-orders.read`, `.approve`, `.close`, `.cancel`, `procurement.sourcing.read` · (b) yalnız paketlerin andığı yazma anahtarları (`purchase-orders.approve`, `.close`, `.cancel`), okumalar elle · (c) başka küme | **(a):** H-1 yazma anahtarlarını rol verir; onay düğmesi Details sayfasındadır ve `read` ister. Paketler okuma anahtarını yazmaz; yön kaydı 01 "küme Satın Alma paketlerinden gelir" der | Beste tanımlar (Satın Alma paket sahibi); MOD-0018 sahibi teyit eder | DL-2 |
| K-3 | Rol düzeneği | (a) FU32 / FU34 `RoleGrantProfile`: iki profil, tek rol, kapalı küme · (b) FU33'e ait küçük düzenek: rolü yaratır, şablonu ekler, Admin / Viewer'a ve beyana dokunmaz (açık küme) · (c) varsayılan şablon + var olan kiracılar için koşucu | **(a):** Auth'ta hakla açılan rol için tek yol kalır; denetim ve kiracı kuralları hazır. Bedel: kapalı küme Satın Alma'nın her yeni anahtarında Auth revizyonu ister (Implementation Notes). (a) iki profili tek role bağlayamıyorsa DL-2 durur ve (b) sorulur | MOD-0018 sahibi | DL-2 |
| K-4 | "Kod, Satın Alma izinleri Auth'a bildirdikten sonra" cümlesinin okunuşu | (a) DL-1: anahtarları tanımlayan Satın Alma paketleri onaylı (bugün sağlanıyor); DL-2: iki manifest main'de · (b) iki dilim de manifesti bekler | **(a):** (b) DL-1'i manifestten sonraya iter. Bu, yön kaydı 01 madde 3'ün "Auth önce" kuralını bozar ve SuperAdmin satırını kalıcı yapar | MOD-0018 sahibi | DL-1 |
| K-5 | Kayıt satırı (registry) `MOD-0018-FU33` | (a) satır açılır (FU32 `module-id-registry.md:96` biçimi, durum `draft`) · (b) şimdilik açılmaz | **(a)**, ayrı commit, bu paketin onayından bağımsız; kimlik ön kontrolü satırsız da geçer (çıkış 0) | MOD-0018 sahibi; yazan CT · Auth | Hiçbiri (kod); kayıt düzeni |
| K-6 | `procurement.purchase-orders.approve` (ve `close`, `cancel`) da yalnız açık atamayla mı? | (a) Hayır; FU33 yalnız iki anahtar. Satın Alma'ya bilgi verilir · (b) Evet; ayrı söz ve revizyon | **(a):** sahibin sözü iki anahtarı kapsar. Hat dalı manifesti sipariş onayını sayfa eylemi olarak bildiriyor (`:130`), yani bugünkü kural onu Admin'e verir. Bu bir tutarlılık sorusudur ve Satın Alma'nın görüşünü ister | MOD-0018 sahibi; görüş Beste | Hiçbiri ((b) seçilirse revizyon) |
| K-7 | İki profil sabitlenen rol düzeneği sözleşmesine (FU32 rev 5.2, FU34 rev 1.1) nasıl oturur: iki kaynaklı `procurement-requisition-po` profilinin öneki ve iki profilin tek role (`ProcurementManager`) yazması (rev 1.1, F-1) | (a) Sözleşme genişlemesi: FU32 / FU34 revizyonu profil başına iki (ya da daha çok) anahtar önekine ve birden çok profilin aynı rol adını paylaşmasına açıkça izin verir · (b) İki ayrı profil, aynı rol: `procurement-requisition-po` önek başına iki profile bölünür (`procurement.requisitions.`, `procurement.purchase-orders.`) · (c) Başka yol: tek önek `procurement.` (alan ad alanı; FU31 `warehouse.`, FU32 `cycle-count.` emsali), sözleşme metni değişmez; FU32 / FU34 sahibi "iki profil, tek rol"ü ve üç noktayı (rol yaratımı ve `role_created`, saklanan ad / açıklama, profil başına `role_provisioning_skipped`) yazılı teyit eder | **(c):** sözleşme revizyonu istemez; önek okunuşu sözleşmenin bağlandığı FU31 profil biçimiyle aynıdır; satır planı kaynağa göre olduğu için iki profil birbirinin satırını silmez (Implementation Notes "K-7 ölçümü"). (b) aynı modül kodunu iki profile verir ve iki profil birbirinin satırını siler. (c) teyidi gelmezse (a) sorulur; o da olmazsa K-3 (b) | FU32 / FU34 sahibi (iki paketin künyesi `owner: auth-owner`); soran CT · Auth | DL-2 (DL-2'den önce sorulur) |

**CT varsayımları («onayla» ile kesinleşir):**

- V-1: modül kodları (Authorization Convention).
- V-2: `target: 2026-12-31` yalnız DL-1 için.
- V-3: rol adı "Satın Alma Yöneticisi"; kayıtlardaki yazımla aynıdır (R-1, 12-17 satır 10) ve depo rollerinin büyük harf düzenine uyar.

## Revizyon notu — rev 1.1 (2026-12-17)

Girdi: ilk sürüm (sha256 `7e10b51aa6817f2b290ac2193ff2996ce0d50be21fe465a8ca06eea928bb099c`, commit `6973440c6`) ve onun bağımsız
incelemesi `docs/records/reviews/MOD-0018-FU33/2026-12-17-7e10b51a.md` (sonuç KOŞULLU; 2 ORTA, 3 DÜŞÜK). Kod tabanı main `b33340d11`
ile aynıdır; atıflar `git grep -n` / `sed -n` ile yeniden ölçüldü. Bu sürüm onaysızdır ve hiçbir kodu yetkilendirmez.

| Bulgu | Önem | Kapanış | Satırlar (bu sürüm) |
|---|---|---|---|
| F-1 | ORTA | Rol düzeneği FU32 rev 5.2 (`d53a023e…`, `7d0b6505f`) ve FU34 rev 1.1 (`67d12298…`, `c42d90f9d`) olarak sabitlendi. Kapı: "sabitlenen sürüm ya da aynı sözleşmeyi taşıyan onaylı sonraki sürüm main'de". Önek ve "iki profil, tek rol" ölçüldü: önek, `procurement.` okunuşuyla uyar (CT okuması); "iki profil, tek rol" konusunda sözleşme susar. İkisi, DL-2'den önce FU32 / FU34 sahibine sorulan yeni açık karar K-7 oldu (CT önerisi (c)). İki profilin önek değerleri yazıldı | Owned Objects :131-132; Repo Scope DL-2 :174-187, :195, :206-207; Dependencies :254-255; Runtime Constraints :300-302; Implementation Notes "K-7 ölçümü" :669-696; Ready-for-dev :635; DL-2 kapısı :776; K-7 :788 |
| F-2 | ORTA | (a) AC-5 fikstürü Manual satırı `Admin` rolüne koyar. Sabotaj silme süzgecinin tamamını kaldırır; kırmızının nedeni koddan gösterildi (`EntitlementPermissionSyncService.cs:468-476`, `:479-481`, `:486-489`, `:493`; `RolePermission.cs:49-50`). (b) AC-7 "sabotaj yok, gerileme kanıtı" olarak gerekçelendi: DL-1'in tek üretim dosyası Domain'dedir; envanter kökleri Domain'i taramaz (`:339-349`); Domain'in `ProjectReference`'ı yoktur, yazıcı arayüzleri Application'dadır | AC-5 :460-474; AC-7 :481-488 |
| F-3 | DÜŞÜK | Satın Alma bildiriminin gittiğini ve Satın Alma'nın aldığını gösteren iki kayıt DL-1 kapısı oldu; onay kartına bilgi satırı eklendi | Dependencies "Bildirimin kaydı" :268-272; Ready-for-dev :629-631, :638; DL-1 kapısı :775 |
| F-4 | DÜŞÜK | Beş dilin bağlanma yolu "revizyon yolu" seçildi: metin paket tablosuna revizyonla girer ve dar inceleme alır. DL-2 kapısı: "yedi dil paket tablosunda, onaylı sürümde". Beş dilin metni yazılmadı; l10n-agent açık madde olarak kalır | Dependencies :257; Authorization Convention :413, :415-420; AC-18 :553; Ready-for-dev :637; DL-2 kapısı :776 |
| F-5 | DÜŞÜK | Atıf `AssignPermissionCommandHandler.cs:94-95` olarak düzeltildi (`RecordAsync` çağrısı `:94`'te başlar) | Audited Events :732-733 |

**Değişmeyenler:** künye (frontmatter), dilim kimlikleri DL-1 / DL-2, K-1…K-6'nın seçenekleri ve CT önerileri. Eklenen tek karar K-7'dir.

**Bu sürümde ölçülemeyenler:** düzenek çalışırken iki profilin tek rolü nasıl paylaştığı (düzenek kodda yok); FU32 / FU34 sahibinin K-7
cevabı; Satın Alma bildiriminin gönderilip alındığı (kayıt yok); beş dilin metni (l10n-agent).
