---
id: MOD-0018-FU32
name: Warehouse CRM Barcode Count Recall Role Grants
domain: platform-shared-services
service: Diten.AuthService
shell: none
golden_reference: none
entity_base: EntityBase
status: ready-for-dev
owner: auth-owner
branch: chore/ct/auth-ct-01
started: 2026-11-30
target: 2026-12-18
form_field_count: 0
parent: MOD-0018
consumer_module: [MOD-0178, MOD-0178-FU02, MOD-0182, MOD-0181, MOD-0177, MOD-0179]
---

# MOD-0018-FU32 — Warehouse CRM Barcode Count Recall Role Grants

> **Rev 4.2 — `status: ready-for-dev` ama onaylı DEĞİL; kod izni yok.** Rev 3 (sha256 `26dbfecb76ede7be…`) sahip onaylıdır
> (2026-11-30 16:55; `execution/approvals/approvals.tsv` satır 137, düzeltme satırı 142). Onay paketin tamamının sha256'sına bağlıdır
> (CT-APR-01); rev 4.2 ilk onaydan sonraki bir **içerik değişikliğidir**, rev 3'ün onayı bu sürümü kapsamaz. Rev 4 (sha256
> `256feb68…`, commit `6afbe34e9`) ve rev 4.1 (sha256 `929fe4db…`, commit `5563c625a`) onaylanmadı; bağımsız incelemeleri KOŞULLU
> döndü (`docs/records/reviews/MOD-0018-FU32/2026-12-03-256feb68.md`, `…/2026-12-03-929fe4db.md`) ve rev 4.2 onların yerine geçer.
> Rev 4.2 son metin sürümüdür (kayıt 16 "Tur sınırı"). Rev 4.2 için yeni bir
> bağımsız inceleme (CT-APR-02, yazandan ayrı oturum), sahibin bu sürüme yeni «onayla» sözü ve yeni CT-APR-01 onay satırı gerekir;
> her dilim ayrıca kendi dilim kapısını bekler ("Açık kararlar" ilk tablosu). Künye `ready-for-dev` bırakıldı, çünkü onay aracı
> `status: draft` künyeli sürüme yazılan onay satırının kodu yetkilendirmediğini söyler (S-49, `scripts/pack_approval.py:1511-1512`;
> kayıt 05 "Neden üçüncü sürüm"); onaydan sonra künye değiştirilirse sha256 değişir. `target: 2026-12-18` (K-8) DL-0…DL-4 içindir;
> DL-6'nın tarihi MOD-0178-FU02 DL-1'in sırasına bağlıdır (DL-6 (a) ondan önce main'e girer; "Açık kararlar" kapı tablosu). Paketi yazma izni sahip kararı 3'tür
> (`docs/records/decisions/2026-11/mod-0018-fu32-decisions-04.md`); o kayıt kod, push ve PR izni vermez. `branch` alanı paket
> metninin dalıdır; kod dalı dilimde ayrıca açılır (öneri `feature/pss/mod-0018-fu32-role-grants`).
>
> **Kapsamın dayanağı:** sahip kararları 01 (kapsam, iki dilim), 02 (kapsam beş dilime genişledi), 03 (MOD-0182 sahibinin T-1 / T-2
> teyidi), 04 (paket şimdi yazılır, FU31 DL-2 kabulüyle paralel; denetim ayrı alt ajan), 06…09 (K-11, K-10, K-12, K-13 kapandı),
> **10** (karar 11: `crm.account-ship-to.read` `WarehouseSupervisor`, `WarehouseOperator`, `ShippingPlanner` ve Admin'e, Viewer'a
> değil; karar 12: MOD-0178-FU02 için `warehouse.layout-view.read`, `inventory.locations.read`, `inventory.stock.read` beş role;
> MVP-1 sahibinin K-7 yanıtı "Viewer almıyor" = K-7 (a)), **11** (karar 13: #476 canlıya Viewer dışlaması main'e girmeden çıkmaz;
> Viewer dışlaması ilk dilimdir), **12** (karar 14: K-16 (a), FU31 dondurmasına tek istisna — `warehouse.layout-view.read`), **13**
> (karar 15: K-17 (a), C-10 yalnız `crm.account-ship-to.read`) ve **14** (karar 16: K-18 (a), `WarehouseOperator` açıklaması yedi
> dilde ve FU31 profil dizesinde düzeltilir; FU31'e ikinci ve son dokunuş) ve **15** (karar 17: DL-0'lı Auth canlıya çıkana kadar
> main'den hiçbir Platform canlı yayını yapılmaz; kayıt 11'i genişletir) ve **16** (karar 18: FU32, FU31 testlerinde yalnız kendi
> değişikliğinin gerektirdiği beklenen değerleri — anahtar kümeleri, rol listeleri, sayılar — günceller, DL-0 ve DL-6 için; bu test
> güncellemeleri kayıt 14'ün dokunuş sayımına girmez; FU31 üretim kodu ve davranışı değişmez; FU02 Auth testine dokunmaz):
> `docs/records/decisions/2026-11/mod-0018-fu32-decisions-01.md` … `-09.md`, `docs/records/decisions/2026-12/mod-0018-fu32-decisions-10.md` … `-16.md`. **Kapsam genişlemesi (kayıt 10):** kayıt 01
> DL-1'i yalnız `ShippingPlanner` ve `WarehouseSupervisor` için yazmıştı; karar 11 `WarehouseOperator`'ı ekler (C-10). Karar 12 yeni bir
> dilim getirir (DL-6). Kayıt 01 karar 1 "FU31 donmuş kalır" der; kayıt 12 ve 14 bu kurala iki sınırlı istisna açar ve FU31'e başka
> her dokunuşun yeni bir sahip sözü istediğini yazar (Runtime Constraints "FU31 dokunuş sınırı"). Kayıt 10…14'teki sözler CT · Destek
> sohbetinin **aktardığı** sözlerdir (kayıt 15 ve 16 da); kapsam kararıdır, onay değildir. Bu paket kapsamı başka yönde genişletmez ya da daraltmaz.
> **CT okumaları (tek liste):** paketin tek açık CT varsayımı V-1'dir (Authorization Convention, C-11…C-13). Rev 4.1'in iki CT okuması
> (kayıt 12 "23 → 24" sözünün iki durumlu test biçimi; DL-0'ın FU31 test iddialarının kayıt 14 sayımı dışında kalması) artık okuma
> değildir: ikisi de kayıt 16 karar 18'e dayanır (rev 4.2 notu).
>
> **Yöntem kaynağı.** FU31 (`execution/domains/platform-shared-services/module-packs/MOD-0018-FU31-warehouse-outbound-shipment-read-viewer-exclusion.md`,
> sha256 `07db37117210ccad…`, sahip onaylı 2026-11-16) ile aynı yöntem: hakla açılan sistem rolleri, hak profili, aynı adlı
> sistem dışı rolün atlanması, var olan kiracılarda uzlaştırma, yerel kesin + merkezi en iyi çaba denetim, kapalı yazıcı envanteri.
>
> **DCP-002 kimlik notu.** Ön kontrol rev 4, rev 4.1 ve rev 4.2'den hemen önce yeniden koşuldu (2026-12-03, üç kez):
> `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0018-FU32 --name "Warehouse CRM Barcode Count Recall Role Grants"
> --parent MOD-0018` → `OK  MOD-0018-FU32: proven against Blueprint/registry.` (çıkış 0). Keşif kayıt 01'dedir (sha256 `8ef90c8e…`,
> mükerrer iş yok). Kayıt satırı artık var: `execution/registries/module-id-registry.md:96` (`MOD-0018-FU32`, durum `draft`); K-9
> kapandı. Kayıt satırının durum hücresi bu paketin işi değildir (korunan yol).
>
> **Golden Reference kararı (Slim / Compact).** İkisi de değil. Bu FU arka uç yetki işidir; ön yüzde yalnız yeni sistem rollerinin
> adı ve açıklaması köprüsü değişir. Yeni sayfa, DataTable, form ya da ön yüz rotası yok; sayılacak form alanı olmadığı için
> `shell: none`, `golden_reference: none`, `form_field_count: 0` bilinçlidir (FU20 / FU30 / FU31 deseni); `data_mode` yazılmadı,
> çünkü yeni liste ekranı yok. Dokunulan kayıtlar mevcut `Role`, `RolePermission` ve `AuthAuditLog`'dur.
>
> **Ölçüm tabanı (rev 4).** Çalışma ağacı HEAD `9520066b4` (dal `chore/ct/auth-ct-01`); origin/main `170cc09a2` (2026-12-02 17:26).
> HEAD origin/main'in önündedir ve kodda yalnız bir test dosyası farklıdır (`git diff --stat origin/main HEAD -- services frontend
> gateway` → yalnız `OperationalSingleInstanceLockTests.cs`). FU31 DL-1 ve DL-2 kodu artık main'dedir
> (`git cat-file -e origin/main:…/PutawayPickingPackingEntitlementGrantProfile.cs` → var; q10a koşucusu
> `Q10aViewerOutboundReadRetraction.cs` var). Rev 3'ün `@576552baa` ile sabitlediği atıflar HEAD'de yeniden ölçüldü:
> `git diff --stat 576552baa HEAD` `EntitlementPermissionSyncService.cs`'te yalnız bir satırın içeriğini değiştirir (`:1263`,
> `TryRemoveByIdAsync` yeni `assignedAt` argümanı; satır kayması yok); `PutawayPickingPackingEntitlementGrantProfile.cs`,
> `DefaultRolePermissionTemplate.cs`, `RoleAuditEvents.cs`, `InternalEventsController.cs`, yazıcı envanteri test dosyası, iki
> InventoryService izin / manifest dosyası çifti ve `WarehousePermissions.cs` hiç değişmedi. Bu yüzden rev 3'teki `@576552baa`
> atıfları HEAD `9520066b4`'te de aynı satırdır ve metinde `@576552baa` eki bırakıldı. Değişen ve yeniden ölçülen: `CrmManifestProvider.cs`
> (#476 ile 208 satır; anahtar sabitleri `:66`, `:70`, ModuleCode `:74`, `ApiPermissions` `:86-91`), `SharedResource.en.resx`
> (+83 satır; depo rol satırları hâlâ `:571-576`), `RoleAssignments/_IndexL10n.cshtml` (+4 satır, `:270` sonrası; `RoleNames` hâlâ
> `:152`), `RolePermissionRepository.cs` (`TryRemoveByIdAsync` imzası). Yeni atıflar (`:` ile, ek yok) HEAD `9520066b4`'tendir.
> Kaynak paketlerden MOD-0177-FU01 ve MOD-0182 rev 3'te origin/main'den okundu (Implementation Notes); rev 4 onları yeniden okumadı.
>
> **Ölçüm tabanı (rev 4.1).** Çalışma ağacı HEAD `04cf5cf0c` (dal origin/main `a778a32a9`'u, yani #475'i aldı). `git diff --stat
> 9520066b4 HEAD -- services frontend gateway .github` → boş; `git diff --stat origin/main HEAD -- services frontend gateway` → yalnız
> `OperationalSingleInstanceLockTests.cs`. Bu yüzden rev 4'ün HEAD `9520066b4` atıfları (ek yok) HEAD `04cf5cf0c`'te de aynı satırdır;
> rev 4.1'de yeniden açılıp doğrulananlar: `EntitlementPermissionSyncService.cs:184`, `:215`, `:247`, `:575-597`, `:1096`, `:1160-1161`;
> `PutawayPickingPackingEntitlementGrantProfile.cs:96`; `PutawayPickingPackingEntitlementGrantProfileTests.cs:67-84`, `:99`, `:126-150`.
> Rev 4.1'in yeni atıfları (ek yok) HEAD `04cf5cf0c`'tendir: CI iş akışı `.github/workflows/service-tests.yml`, `PlatformSystemTenant.cs`,
> `DataSeeder.cs`, yazıcı envanterinin fiil listesi (`:293`), yedi resx dosyasının `RoleDescription_WarehouseOperator` satırları,
> guard testi `:52-59`, MOD-0178-FU02 paketinin main sürümü. Kayıt 15 eklendikten sonra HEAD `1315b3fbe` oldu; `git diff --stat
> 04cf5cf0c HEAD -- services frontend gateway .github execution/domains/supply-chain-execution execution/approvals` → boş, atıflar aynı.
>
> **Ölçüm tabanı (rev 4.2).** Çalışma ağacı HEAD `4af522fb2` (kayıt 16'nın commit'i). `git diff --stat 04cf5cf0c HEAD -- services
> frontend gateway .github scripts/pack_approval.py scripts/prompt_gate.py` → boş; rev 4.1 atıfları aynı satırdır. Rev 4.2'nin değiştirdiği
> ya da eklediği atıflar HEAD `4af522fb2`'de açılıp ölçüldü: `PutawayPickingPackingEntitlementGrantProfileTests.cs:54-61`, `:99`,
> `:126-150` (`:132`, `:133`, `:144`); `PutawayPickingPackingPermissionOnboardingMongoTests.cs:257-273` (`:267`, `:269`);
> `PutawayPickingPackingEntitlementGrantProfile.cs:83`, `:183-193`, `:196-201`; `EntitlementPermissionSyncService.cs:1089-1091`;
> `DefaultRolePermissionTemplate.cs:176`, `:180-184`; `DefaultRolePermissionTemplateTests.cs:338`, `:368`, `:375`;
> `EntitlementPermissionSyncServiceTests.cs:3020`; `.github/workflows/service-tests.yml:267-268`; `scripts/pack_approval.py` ve
> `scripts/prompt_gate.py` dilim kuralı (Teslim dilimleri "DL-0 yolu").

## Module Summary

Bu FU, beş depo / kalite modülünün Auth'a bıraktığı rol eşlemelerini tek pakette, FU31'in yöntemiyle kapatır. Kapsam sahip
kararlarıyla sabittir (kayıt 01 karar 1, kayıt 02 karar 2, kayıt 10 karar 11 ve 12, kayıt 11 karar 13):

| Dilim | Ne | Kaynak istek | Anahtar bugün kodda (HEAD `9520066b4`; `04cf5cf0c` ve `1315b3fbe`te kod aynı) | Hedef rol bugün kodda |
|---|---|---|---|---|
| DL-0 | Görüntüleyici dışlaması: `crm.account-ship-to.read` iki Viewer dışlama listesine (K-7 (a)) | Kayıt 10 (MVP-1 sahibinin K-7 yanıtı), kayıt 11 karar 13 | **Var** (#476): `CrmManifestProvider.cs:70`, `:91`; Auth'ta 0 eşleşme (`grep -rn "account-ship-to" services/Diten.AuthService` → 0) | Viewer (her kiracıda var) |
| DL-1 | CRM anahtarları `crm.account.lookup-validation` ve `crm.account-ship-to.read` → `ShippingPlanner`, `WarehouseSupervisor`; `crm.account-ship-to.read` → `WarehouseOperator` (C-10, kayıt 10 karar 11); var olan kiracılar için tek seferlik koşucu (K-12 (c)) | MOD-0178-FU01 Q-5; kayıt 10 karar 11; kayıt 08 karar 9 | İkisi de **var**: `crm.account.lookup-validation` `CrmManifestProvider.cs:66`, `:88`; `crm.account-ship-to.read` `:70`, `:91` (ModuleCode `CRM` `:74`) | Var: FU31 rolleri (`PutawayPickingPackingEntitlementGrantProfile.cs:53-55@576552baa`) |
| DL-2 | `warehouse.barcode.*` → `WarehouseOperator` (okutma, cihaz kaydı), `WarehouseSupervisor` (cihaz, ayar, etiket, aşım onayı, iz) | MOD-0182 Q-14; teyit kayıt 03 T-1, T-2 | **Yok**: `warehouse.barcode` ve `BARCODE-RFID` servislerde 0 eşleşme (HEAD ve origin/main) | Var: FU31 rolleri |
| DL-3 | Üç sayım rolü (Sayan, Sayım sorumlusu, Onaylayıcı) | MOD-0181 DL-4 kapısı, §14 | Var: 16 `cycle-count.*` anahtarı (`CycleCountPermissions.cs:12-57`, `Implemented` `:76`); manifest `CYCLE-COUNTING` (`CycleCountingManifestProvider.cs:23`) 16 ayrı anahtar bildirir | Yok |
| DL-4 | Beş geri çağırma rolü + D-4 (`crm.account.lookup-validation` dört role) | MOD-0177 §14.3; MOD-0177-FU01 §7 D-4, AC-30 | Var: 22 `recall.*` anahtarı (`RecallPermissions.cs:11-53`, `All` `:56-61`, `Implemented` `:71`); manifest `RECALL-READINESS` (`RecallReadinessManifestProvider.cs:23`) 22 ayrı anahtar bildirir | Yok |
| DL-5 | 3PL iş ortağı okuması (A-2): `mdm.business-partners.read` → MOD-0179 sahibinin adlandıracağı rol | MOD-0049-FU01 X-10, A-2; MOD-0179 X-16, Q-13 | **Yok**: `mdm.business-partners.*`, `business-partner-master` ve `THIRD-PARTY-LOGISTICS` servislerde 0 eşleşme | Tanımsız (K-2) |
| DL-6 | MOD-0178-FU02 (3D depo görünümü) izinleri: (a) `warehouse.layout-view.read` FU31 profiline (`KnownKeys` + üç depo rolü şablonu; K-16 (a), kayıt 12); (b) `inventory.locations.read`, `inventory.stock.read` → üç depo rolü (C-11…C-13). **FU02'nin main'deki onay satırlı sürümüne bağlı; DL-6 (a) FU02 DL-1'den önce main'e girer** (kapı: "Açık kararlar") | Kayıt 10 karar 12; kayıt 12 karar 14; MOD-0178-FU02 §14 rol dağılımı (main'de `execution/domains/supply-chain-execution/module-packs/MOD-0178-FU02-warehouse-view-3d.md` satır 709) ve §19.5 K-6 (satır 958) | `warehouse.layout-view.read` **yok** (`grep -rln "layout-view" services frontend --include='*.cs'` → 0; FU02 DL-1 ekler); `inventory.stock.read` `InventoryPermissions.cs:12`, `inventory.locations.read` `:20`, manifest `INVENTORY-LEDGER` (`InventoryLedgerManifestProvider.cs:34`; sayfa anahtarları `:53`, `:123`) | Var: FU31 rolleri |

**Tek yöntem, iki yapı taşı (tek öneri).**

1. **Çapraz modül hibe kuralı** (DL-1, DL-2, DL-4'ün D-4 kısmı, DL-5, DL-6 (b)): sağlayıcı modülün anahtarları, tüketici modülün sistem
   rolüne `GrantSource = Module`, `SourceModuleCode = <sağlayıcı kod>` ile verilir. Satır **yalnız iki modülün hakkı da** kesin
   okumada varken durur; rol yaratılmaz (rol tüketici profilinindir). Kural tablosu Authorization Convention "Çapraz kural tablosu"ndadır.
2. **Hakla açılan rol profili** (DL-3, DL-4): FU31 depo profilinin yöntemi (`ReconcileWarehouseProfileAsync` `EntitlementPermissionSyncService.cs:1063-1103@576552baa`,
   `ResolveWarehouseRolesAsync` `:1146-1183@576552baa`, `RevokeWarehouseModuleAsync` `:1107-1131@576552baa`) `CYCLE-COUNTING` ve
   `RECALL-READINESS` için kullanılır. **Nasıl kullanılacağı açıktır (K-14, MOD-0018 sahibi):** (a) FU31 yolu profil parametreli hale
   gelir, iki yeni profil onun örneğidir; ya da (b) FU31 kodu hiç değişmez, FU32 aynı adımlarla ayrı bir yol yazar (kayıt 01: "FU31
   donmuş kalır"). İki seçenekte de depo profilinin davranışı bit bit aynı kalır (AC-16).

Bu iki yapı taşının dışında iki küçük parça vardır: **DL-0** yalnız iki Görüntüleyici dışlama listesine bir anahtar ekler (FU31'in
Q-10a deseni; yeni yöntem yok). DL-0 paketin **en küçük ilk dilimidir**: paket onaylanınca kendi başına koda, kendi PR'ına ve yayına
gider ve DL-1…DL-6'nın hiçbir kapısını beklemez (kayıt 15 "Bekleme kısa kalsın"); kapsamı yalnız iki dışlama listesi, onların testleri
ve FU31 testlerindeki iki liste iddiasıdır — koşucu, C satırları ve profil değişikliği DL-0'a girmez. **DL-6 (a)** FU31 depo profilinin bilinen kümesine ve iki rol şablonuna bir anahtar ekler (FU31'in
K-3 kuralı: yeni anahtar = Auth profil değişikliği; K-16 (a), kayıt 12). Var olan kiracılara ulaşma **tek seferlik koşucudur** (K-12 (c), DL-1):
Q358 / q10a deseninde Off / DryRun / Apply kipli, Auth içinde; Apply kiracı başına kesin hak listesiyle yalnız çapraz kural geçişini
koşar. Depo profil yolu (FU31 yolu) koşucunun dışındadır (Runtime Constraints "Var olan kiracı koşucusu"; rev 4 incelemesi F-3); sayım
ve geri çağırma profil dalları K-14 ile rev 5'te yazılır.

**Kullanıcı:** Kiracı yöneticisi, ilgili modül hakkı açılınca yeni hazır rolleri (3 sayım, 5 geri çağırma) rol ekranlarında kendi
dilinde, açıklamasıyla görür ve kişilere elle verir. Sevkiyat planlayıcısı ve depo sorumlusu, kiracıda CRM hakkı da varsa CRM'den
alıcı seçer (MOD-0178-FU01 §8.4 çizim kapısı); depo çalışanı CRM hakkı varsa müşteri sevk adresini okur (C-10), barkod okutur ve cihaz
kaydeder; üç depo rolü 3D depo görünümünü ve (Envanter hakkı da varsa) konum ağacını ve stok miktarını görür (DL-6); kalite ekipleri
geri çağırma vakasında CRM müşterisine kayıt yazabilir (MOD-0177-FU01 §7 D-4). Görüntüleyici (Viewer) kurallarında tek değişiklik
DL-0'dır: Viewer sevk adresi anahtarını hiçbir yoldan otomatik almaz.

## Ownership and Boundaries

**Kapsam içi (MOD-0018 sahibi yazar ve kabul eder):**

- Çapraz modül hibe kuralı: saf kural tablosu, eşitlemenin kesin hak listesiyle koşan geçişi, sağlayıcı ya da tüketici hakkı
  düşünce geri alma, `EntitlementSyncConsumer`'ın `Grant` dalından çağrı.
- K-14 cevabına göre FU31 depo yolunun profil parametreli genelleşmesi ya da FU31'e dokunmayan ayrı FU32 yolu; iki yeni profil (`cycle-counting`, `recall-readiness`), sekiz yeni sistem
  rolü, aynı adlı sistem dışı rolün atlanması, var olan kiracılarda uzlaştırma (DL-4'te K-1'e bağlı), denetim satırları.
- Sekiz yeni rolün `SharedResource` görünen adı ve açıklaması (7 dil) ve üç rol ekranı köprüsünde girişleri.
- MOD-0177-FU01 AC-30 kontrolünün Auth verisi üzerindeki salt okuma sorgu biçimi (DL-4 teslim kaydında; MOD-0177-FU01 §14 "sorgunun
  biçimi Auth sahibinin").
- DL-0: `crm.account-ship-to.read`'in `DefaultRolePermissionTemplate.EntitlementOnlyViewerPermissions` ve
  `ViewerAutoGrantExcludedPermissions` listelerine girmesi (K-7 (a), kayıt 10) ve bu iki listenin kesin içeriğini iddia eden FU31
  testlerinin buna göre güncellenmesi.
- Var olan kiracılar için tek seferlik koşucu (K-12 (c), kayıt 08; DL-1): kod, testler ve ortam başına koşu talimatı.
- DL-6: FU31 depo profilinin bilinen kümesine ve `ShippingPlanner` / `WarehouseOperator` şablonuna `warehouse.layout-view.read`
  eklenmesi (K-16 (a), kayıt 12; sınırı kayıttadır) ve C-11…C-13 kuralları.
- `WarehouseOperator` rol açıklamasının yedi dilde ve FU31 profil dizesinde düzeltilmesi (K-18 (a), kayıt 14; DL-1, C-10 ile).

**Kaynak modül sahiplerinin (değişmez, bu paket dokunmaz):**

- Anahtar beyanları ve manifestler: MOD-0149 (`CrmManifestProvider.cs`, Platform; `crm.account-ship-to.read` satırı MOD-0149 §32
  DL-3b'dir), MOD-0182 (`warehouse.barcode.*`, manifest `BARCODE-RFID`), MOD-0181 (`CycleCountPermissions.cs`,
  `CycleCountingManifestProvider.cs`), MOD-0177 (`RecallPermissions.cs`, `RecallReadinessManifestProvider.cs`), MOD-0049-FU01
  (`mdm.business-partners.*`, manifest `business-partner-master`), MOD-0179 (manifest `THIRD-PARTY-LOGISTICS`), MOD-0178-FU02
  (`warehouse.layout-view.read` beyanı; `WarehousePermissions.cs`, manifest `PUTAWAY-PICKING-PACKING`), MOD-0173
  (`InventoryPermissions.cs`, `InventoryLedgerManifestProvider.cs`).
- #476'nın ve main'den yapılan her Platform sürümünün canlıya çıkışı (MVP-1 sahibi yayınlar; kayıt 11 ve kayıt 15 karar 17: DL-0'lı
  Auth canlıya çıkana kadar main'den hiçbir Platform canlı yayını yapılmaz).
- Uçlarda `[HasPermission]` zorlaması, ekranların çizim kapıları (UAS-001), MOD-0177-FU01 AC-30 kontrolünü koşmak (MVP-1 CT).

**Kapsam dışı:**

- `services/Diten.InventoryService/**`, `services/Diten.Platform/**`, `services/Diten.MdmService/**`, `services/Diten.CrmService/**`,
  Gateway, yeni ekran, gezinme, sayfa yardımı, Platform denetim ekranı etiketleri (yeni olay adı yok).
- Görüntüleyici dışlama listelerine DL-0'ın tek anahtarı dışında ekleme (K-3 (2) Q-10a desenini seçerse paket revizyonuyla); kiracının
  kendi tanımladığı rollere otomatik ekleme (kayıt 02 madde 4); kullanıcıya rol ataması; token içeriği.
- Var olan Viewer satırlarından `crm.account-ship-to.read`'in geri alınması (K-15: canlı için boş, kayıt 11; dev / test için yalnız
  ölçüm notu). Bu paket geri alma koşucusu yazmaz.
- FU31 DL-2 koşucusu (`q10a`) ve onun dosyaları, FU27, FU29, FU30 kapsamları.
- FU31'in kayıt 12 ve 14 sınırları dışındaki her dosyası ve davranışı (yeni sahip sözü ister; kayıt 14 "Sınırın kaynağı").

## Owned Objects

| Nesne | Sahip | Kesin değişmez |
|---|---|---|
| `CrossModuleRoleGrantRules` (yeni, saf tablo) | Auth `Application/Common/Services` | Kural = (sağlayıcı modül kodu, tüketici modül kodu, rol adı, anahtar kümesi). Satır yalnız iki hak da kesin okumada varken ve rol `IsSystem = true` iken; anahtar kümesi ∩ sağlayıcının etkin katalog anahtarları; rol yaratılmaz |
| Çapraz kural geçişi `ReconcileCrossModuleGrantsAsync` (yeni arayüz üyesi) | Auth `EntitlementPermissionSyncService` | Yalnız kesin hak listesiyle çağrılır (iki toplu eşitlemenin sonu ve tüketicinin `Grant` dalı); eksik satırı ekler, kuralın artık tutmadığı satırı (önce kayıt) siler; `Manual`, `System` ve başka kaynaklı satıra dokunmaz |
| Hakla açılan rol profili (K-14: genelleşmiş FU31 yolu ya da ayrı FU32 yolu) | Auth `EntitlementPermissionSyncService` + profil dosyaları | Depo profilinin bugünkü davranışı, denetim kimlikleri (`fu31-` öneki, `PutawayPickingPackingEntitlementGrantProfile.cs:216-246@576552baa`) ve testleri aynen |
| `CycleCountingEntitlementGrantProfile` (yeni) | Auth | `ModuleCode = "cycle-counting"`; bilinen küme 16 anahtar; 3 sistem rolü (Authorization Convention) |
| `RecallReadinessEntitlementGrantProfile` (yeni) | Auth | `ModuleCode = "recall-readiness"`; bilinen küme 22 anahtar; 5 sistem rolü |
| 8 yeni sistem rolü | Auth, kiracı başına sistem rolü | Kullanıcı ataması otomatik değil; aynı adlı sistem dışı rol atlanır, `role_provisioning_skipped` bir kez |
| Modül ve çapraz kaynaklı haklar | Auth | Kiracı sınırlı; `GrantSource = Module`; `SourceModuleCode` = sağlayıcı ya da profil modül kodu |
| Denetim satırları | Auth `authAuditLogs` (kesin) + Platform merkezi günlüğü (en iyi çaba) | Deterministik kimlik; öneki profil / kural başına (`fu32-cc-`, `fu32-rr-`, `fu32-x-`); tekrar, eşzamanlı ve çökme sonrası koşu ikinci satır üretmez |
| 8 `RoleName_{RoleName}` + 8 `RoleDescription_{RoleName}` × 7 dil | Web `SharedResource` | İngilizce dışı değer `en` ile aynı olamaz |
| İki Görüntüleyici dışlama listesinde `crm.account-ship-to.read` (DL-0) | Auth `DefaultRolePermissionTemplate` | `EntitlementOnlyViewerPermissions` 43 → 44, `ViewerAutoGrantExcludedPermissions` 1 → 2 (`warehouse.outbound-shipments.read`, `crm.account-ship-to.read`); başka anahtar eklenmez ya da çıkmaz; `SelectFor` yalnız `EntitlementOnlyViewerPermissions`'ı okumaya devam eder |
| Var olan kiracı koşucusu `Fu32ExistingTenantGrantRunner` + barındırılan servis (yeni, DL-1) | Auth `Persistence/Seed` + `Infrastructure/Authorization` | Kip ayarı yoksa ya da tanınmazsa Off (hiçbir şey okunmaz); DryRun hiçbir şey yazmaz ve planı raporlar; Apply kiracı başına yalnız kesin hak okumasıyla çapraz kural geçişini (`ReconcileCrossModuleGrantsAsync`) koşar — profil yolu (depo dahil), tam eşitleme ve bayat geri alma çağrılmaz; DryRun planı ve Apply aynı saf plan işlevinden gelir; kesin olmayan kiracı atlanır ve raporlanır; platform sistem kiracısı öteki kiracılar gibi yalnız kendi hak okumasıyla işlenir; ikinci Apply sıfır yazma |
| FU31 depo profilinde `warehouse.layout-view.read` (DL-6 (a), K-16 (a), kayıt 12) | Auth `PutawayPickingPackingEntitlementGrantProfile` | `KnownKeys` 23 → 24; `WarehouseSupervisor` şablonu `KnownKeys`'in kendisi olduğu için (`:83@576552baa`) kendiliğinden 24; `ShippingPlanner` 9 → 10, `WarehouseOperator` 7 → 8; başka anahtar, rol, `fu31-` kimliği değişmez |
| `WarehouseOperator` açıklaması (DL-1, K-18 (a), kayıt 14) | Auth profil dizesi (`PutawayPickingPackingEntitlementGrantProfile.cs:96`) + Web `SharedResource` × 7 | en "Confirms putaway and pick tasks and packs."; yedi dilde aynı kesim; var olan kiracıların saklı rol açıklaması değişmez (yalnız rol yaratılırken yazılır, `EntitlementPermissionSyncService.cs:1160-1161`); başka rolün açıklaması değişmez |

**Yazma komutu yok. Sorgu, uç, DTO, ön yüz rotası yok.** Yeni kalıcı varlık yok. Koşucu bir yazma komutu değil, bir sistem yoludur
(Audited Events).

## Entity Fields

Yeni varlık yok. Mevcut alanların bu paketteki değerleri:

| Nesne / alan | Değer ya da kural |
|---|---|
| `Permission.Module` | Manifest kodunun küçük harfi (`InternalPermissionsController.cs:74`): `crm`, `barcode-rfid`, `cycle-counting`, `recall-readiness`, `business-partner-master`, `inventory-ledger`, `putaway-picking-packing`; eşitleme `ModulePermissionResolver.NormalizeModuleCode` ile karşılaştırır (`ModulePermissionResolver.cs:50`) |
| `Permission.Action` | Anahtarın son kesimi (`PermissionKeyParser.cs:39-41`); `recall.lots.status.read` → eylem `read`, kaynak `lots.status` |
| `Role.Name` / `.IsSystem` | 8 yeni ad (Authorization Convention); sistem rolü; aynı adlı `IsSystem = false` rol atlanır (FU31 kuralı, `EntitlementPermissionSyncService.cs:1169-1177@576552baa`) |
| `Role.DisplayName` / `.Description` | Saklı değer İngilizce (FU31 deseni); ekran sistem rolünde kaynak eşlemesini gösterir |
| `RolePermission.TenantId` | Eşitleme çağrısının kiracısı; sabit ya da varsayılan kiracı yok |
| `RolePermission.GrantSource` / `.SourceModuleCode` | Çapraz satır: `Module` + sağlayıcı kodu (`crm`, `barcode-rfid`, `business-partner-master`, `inventory-ledger`). Profil satırı: `Module` + `cycle-counting` / `recall-readiness`; DL-6 (a) satırı `Module` + `putaway-picking-packing` (FU31 yolu) |
| `RolePermission.IsDeleted` / `.DeletedAt` | Eşitlemenin silmesi fiziksel silmedir (`RolePermissionRepository.cs` `TryRemoveByIdAsync`). **K-11 kapandı, (b) (kayıt 06 karar 7):** FU31 kaydı 02 karar 7'deki açık istisna FU32'nin yeni fiziksel silme yollarına genişler — çapraz kural satırları (genişletilmiş `RevokeModuleAsync` ve çapraz geçiş adım 4; DL-6 (b)'nin C-11…C-13 satırları da bu yoldur) ile sayım ve geri çağırma profillerinin plan ve hak düşüşü silmeleri. Silme fiziksel kalır; her silmeden önce `IRoleAuditRecorder` ile denetim satırı yazılır. İstisna başka tabloya ya da modüle genişlemez; AGENTS.md §6 genel kuralı geçerlidir |
| `AuthAuditLog` | `role_created`, `role_permission_granted`, `role_permission_revoked`, `role_provisioning_skipped` (`RoleAuditEvents.cs:18-28@576552baa`); yeni olay adı yok |

## Repo Scope

Bu planlama görevi yalnız bu paketi yazar. Sonraki, ayrı onaylı teslim aşağıdaki **joker içermeyen** listeyle sınırlıdır. "yeni"
yazılmayan dosya HEAD `04cf5cf0c`'te mevcuttur.

**DL-0 — Auth (Görüntüleyici dışlaması, K-7 (a); ilk dilim, başka K kapısı yok):**

- `services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/DefaultRolePermissionTemplate.cs` — yalnız iki liste:
  `EntitlementOnlyViewerPermissions` (`:120-172`) ve `ViewerAutoGrantExcludedPermissions` (`:180-184`) içine
  `"crm.account-ship-to.read"` ve kaynak yorumu (MOD-0018-FU32 DL-0, K-7 (a)); `ViewerAutoGrantExcludedPermissions` özet yorumundaki
  "Keep this list EXACT: one key" (`:176`) iki anahtara göre düzeltilir. `SelectFor` (`:191-233`) değişmez.
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/DefaultRolePermissionTemplateTests.cs` — kesin liste
  iddiası (`:338` çevresindeki sıralı liste, `:368` sayı 43 → 44, `:375` tek anahtarlı dizi → iki anahtar) ve yeni DL-0 testleri.
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/EntitlementPermissionSyncServiceTests.cs` — `:3020`
  kesin dizi iddiası iki anahtara; yeni DL-0 testi (CRM hak eşitlemesinde Viewer almaz, Admin alır).
- Bu üç dosyadaki değişiklik FU31'in **üretim** davranışını değiştirmez: depo profilinin `ViewerKeys`'i (`PutawayPickingPackingEntitlementGrantProfile.cs:187-193@576552baa`)
  ve ürün profili Viewer planı (`EntitlementPermissionSyncService.cs:768`) listeyi okur ama yeni anahtar onların modülünde bildirilmez.
  **Dayanak (rev 4.2):** FU31 testlerindeki beklenen değer güncellemeleri (`DefaultRolePermissionTemplateTests.cs:338`, `:368`, `:375`;
  `EntitlementPermissionSyncServiceTests.cs:3020`) kayıt 16 karar 18'e dayanır ve kayıt 14'ün dokunuş sayımına girmez (karar 18
  bunu adıyla söyler). İki liste satırı ve onların özet yorumu (`DefaultRolePermissionTemplate.cs:176`) kayıt 10'un K-7 (a) yanıtının
  ("anahtar iki Viewer dışlama listesine girer") ve kayıt 11 karar 13'ün (Viewer dışlaması ilk dilim) adıyla söylediği değişikliktir;
  DL-0 FU31'in profil dosyasına ve davranışına dokunmaz.

**DL-1 — Auth üretim kodu (çapraz modül kuralı, CRM):**

- `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/CrossModuleRoleGrantRules.cs` — **yeni**; saf tablo;
  DL-1'de C-1, C-2 ve C-10 satırları (C-10 yalnız `crm.account-ship-to.read`; K-17 (a), kayıt 13); kuralın planı saf bir işlevdir
  (eşitlemenin çapraz geçişi, koşucunun DryRun'ı ve Apply'ı aynı işlevi çağırır).
- `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/EntitlementPermissionSyncService.cs` — yeni
  `ReconcileCrossModuleGrantsAsync`; `SyncTenantModulesAsync` (`:498-554@576552baa`) ve `SyncTenantModulesWithKeysAsync`
  (`:556-610@576552baa`) sonunda çağrı (hata biriktirme, FU31 F-3 deseni); `RevokeModuleAsync` (`:437-496@576552baa`) sağlayıcı ya da
  tüketici kodunda kural satırlarını önce kayıtla siler (bugünkü genel dal yalnız Admin / Viewer'ı temizler, `:468-495@576552baa`);
  `RevokeStaleModulesAsync` (`:614-661@576552baa`) değişmez.
- `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Interfaces/IEntitlementPermissionSyncService.cs` — yeni üye
  (varsayılan gövdesiz; iki sahte sınıf mekanik güncellenir, aşağıda).
- `services/Diten.AuthService/src/Diten.AuthService.Infrastructure/Eventing/EntitlementSyncConsumer.cs` — `Grant` dalında
  (`:153-167`) modül verme ya da geri almadan sonra kesin listeyle `ReconcileCrossModuleGrantsAsync`; `Revoke` (`:168-170`) ve
  `Reconcile` (`:171-175`) dalları değişmez (`Reconcile` toplu eşitlemenin içinden geçer).

**DL-1 — Auth üretim kodu (var olan kiracı koşucusu, K-12 (c), kayıt 08 karar 9):**

- `services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Fu32ExistingTenantGrantRunner.cs` — **yeni**. Emsal
  `Q358ShipmentGrantRetractionRunner.cs` (`RunAsync` `:105-116`; Off dönüşü `:117-118`; gerçek kiracı sistem rolü sorgusu `:133-138`)
  ve q10a tanımı (`Q10aViewerOutboundReadRetraction.cs:21-28`). Kip `BaselineGrantRetraction.Mode` ve `ParseMode`'dur (`BaselineGrantRetraction.cs:33`,
  `:80-85`; tanınmayan değer Off). Kiracı listesi: Auth `roles` koleksiyonunda silinmemiş, `IsSystem = true`, `TenantId != Guid.Empty`
  Admin rolü olan kiracılar; platform sistem kiracısı (`PlatformSystemTenant.Id`) bu listededir ve kimliğine bağlı ayrı bir kural
  yoktur (Runtime Constraints adım 2). Kiracı başına hak okuması kesin değilse kiracı atlanır ve raporlanır. DryRun: kiracı başına
  çapraz kural planı (eklenecek ve silinecek satırlar) raporlanır, hiçbir koleksiyona yazılmaz, Platform'a iletim yapılmaz. Apply:
  kiracı başına yalnız `ReconcileCrossModuleGrantsAsync(tenantId, kesin liste, aktör)`; `GrantModuleWithKeysAsync`, profil yolları (depo
  dahil), tam eşitleme ve bayat geri alma geçişi çağrılmaz (Runtime Constraints "Var olan kiracı koşucusu" adım 5). Yazım, denetim ve
  silme kuralları çapraz geçişindir (koşucu doğrudan `rolePermissions` / `roles` yazmaz).
- `services/Diten.AuthService/src/Diten.AuthService.Infrastructure/Authorization/Fu32ExistingTenantGrantHostedService.cs` — **yeni**;
  emsal `Q358ShipmentGrantRetractionHostedService.cs:21-63` (ayar `Fu32ExistingTenantGrants:Mode`; yoksa Off; kesin okuma
  `:44-45`; hata türüyle günlüğe yazılır, başlangıcı durdurmaz).
- `services/Diten.AuthService/src/Diten.AuthService.Infrastructure/DependencyInjection.cs` — **yalnız** bir
  `services.AddHostedService<Authorization.Fu32ExistingTenantGrantHostedService>();` satırı (emsal `:90`). Dosyanın başka satırı değişmez.
- `appsettings*` değişmez: ayar yokken kip Off'tur; ortamda DryRun / Apply ortam değişkeniyle verilir (kim ve ne zaman: teslim kaydı).

**DL-1 — Auth testleri:**

- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/CrossModuleRoleGrantRulesTests.cs` — **yeni**.
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/EntitlementPermissionSyncServiceTests.cs`.
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/EntitlementSyncConsumerTests.cs` — `FakeSync` (`:502`) yeni
  üye ve `Grant` dalı testleri.
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/DefaultRoleTemplateOnceTests.cs` — `NoSync` (`:350`) yalnız yeni
  üye (mekanik).
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/RoleGrantsFu32MongoTests.cs` — **yeni**; sabit veritabanı
  `diten_auth_fu32_itest`; ayrı sahipli loopback Mongo, uygulama portu 27017 yasak (FU31 deseni
  `PutawayPickingPackingPermissionOnboardingMongoTests.cs:39-47@576552baa`).
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Operational/ProductIdentityEntitlementReconciliationCommandContractTests.cs`
  — kapalı yazıcı envanteri (`PackCorrectionFu31DepotWriterCalls` `:422-427@576552baa`; `FrozenWriterCalls` içindeki eşitleme satırları
  `:447-448@576552baa`) kod anında ölçülen sayıyla ve gerekçe yorumuyla; FU31 AC-27 testine (`:140-160@576552baa`) yeni profil ve kural
  dosyaları eklenir (kullanıcı-rol yazıcısı 0). Koşucu dosyası `WriterRoots` altındadır (`Persistence`, `:335-338`) ve bir yetki
  yazıcısı (eşitleme servisinin `ReconcileCrossModuleGrantsAsync` üyesi) çağırır. **Envanterin fiil listesi bugün `Reconcile`'ı
  saymaz** (`:293`: `Create|Update|Delete|Insert|Replace|Remove|Revoke|Assign|Upsert|SoftDelete|BulkWrite|FindOneAndUpdate|Increment|Reactivate|Save|Set|Activate|Deactivate|Suspend|Provision|Grant|Try|Record|Reset`);
  bu yüzden DL-1 fiil listesine `Reconcile`'ı ekler. Ölçüm (2026-12-03): `WriterRoots` altında bugün `alıcı.Reconcile…Async(` biçiminde
  çağrı 0 (`grep -rnE "\b\w+\s*\.\s*Reconcile\w*Async\s*\(" services/Diten.AuthService/src services/Diten.Platform/src/Diten.Platform.Application/Features/{Tenants,SubscriptionPlans,ModuleCatalog,ModuleRegistration,ModulePages,PlatformAdministrators} --include='*.cs' | grep -v Infrastructure`
  → 0), yani eklemenin bugün saydığı tek yeni satır koşucunun çağrısıdır; o satır, Q358 emsali gibi
  (`OwnerCorrection20261020Q358CleanupWriterCalls` `:400-405`), ayrı bir sabit ve gerekçe yorumuyla envantere girer; sayı kod anında
  ölçülür (AC-10 (iv)). Eşitleme servisinin kendi içindeki alıcısız `await ReconcileCrossModuleGrantsAsync(` çağrıları ve
  `Infrastructure`'daki tüketici çağrısı envanterin kapsamı dışında kalır (bugünkü kural).
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Authorization/Fu32ExistingTenantGrantRunnerTests.cs` — **yeni**;
  koşucunun birim ve sahipli gerçek Mongo testleri (`diten_auth_fu32_itest`; emsal
  `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Authorization/Q10aViewerOutboundReadRetractionTests.cs`,
  barındırılan servis tanım listesi iddiası `:71`, servis kurulumu `:878-879`).

**DL-1 — `WarehouseOperator` açıklaması (K-18 (a), kayıt 14 karar 16; FU31'e ikinci ve son dokunuş):**

- `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/PutawayPickingPackingEntitlementGrantProfile.cs` —
  yalnız `WarehouseOperator` `Description` dizesi (`:96`): "Confirms putaway and pick tasks and packs; does not see the ship-to
  address." → "Confirms putaway and pick tasks and packs."; anahtar, rol, görünen ad ve öteki açıklamalar değişmez.
- `frontend/Diten.Web/Resources/SharedResource.en.resx:576`, `SharedResource.tr.resx:576`, `SharedResource.fr.resx:512`,
  `SharedResource.es.resx:512`, `SharedResource.zh.resx:512`, `SharedResource.ar.resx:512`, `SharedResource.ru.resx:512` — yalnız
  `RoleDescription_WarehouseOperator` değeri. en değeri profil dizesiyle aynıdır: "Confirms putaway and pick tasks and packs."
  **Kesim kuralı (öteki altı dil):** bugünkü değer, "sevk / alıcı adresini görmez" anlamını taşıyan ikinci yan cümleyle biter ve bu yan
  cümle ilk ayırıcıyla başlar (tr, es, ru `;`; fr ` ;`; zh `；`; ar `؛`). Kesim, ayırıcı dahil ilk ayırıcıdan sonuna kadar olan kısmı
  çıkarır ve değeri dilin cümle sonu işaretiyle bitirir (zh `。`, öteki diller `.`); kalan ilk yan cümleye kelime eklenmez, çıkarılmaz.
  Bugün kesilecek kısımlar (ölçüm, HEAD `04cf5cf0c`): tr "; alıcı adresini görmez.", fr " ; ne voit pas l'adresse du destinataire.",
  es "; no ve la dirección del destinatario.", zh "；不可见收货地址。", ar "؛ لا يرى عنوان المستلم.", ru "; не видит адрес получателя.".
  Kodda altı dilin son metnini l10n-agent yazar ve doğrular (kiracı modülü, yedi dil şart; `.antigravity/rules/localization-standard.md`);
  bu paket metin değil kesim kuralı koyar. İngilizce dışı değer en ile aynı olamaz (bugünkü guard kuralı).
- `frontend/Diten.Web.Tests/Governance/WarehouseRoleNameL10nGuardTests.cs` — onaylı açıklama tablosunun `WarehouseOperator` satırı
  (`:52-59`, yedi dize); yalnız metnin kendisi değişir.
- Değişmeyen: var olan kiracıların saklı `Role.Description` değeri (rol yalnız yaratılırken yazılır, `EntitlementPermissionSyncService.cs:1160-1161`;
  ekran sistem rolünde kaynak metni gösterir), öteki roller, FU31'in öteki dosyaları. Kayıt 14: bu, FU31'e kayıt 12'den sonraki ikinci
  ve son dokunuştur.

**DL-2 — Auth (barkod):** `CrossModuleRoleGrantRules.cs` C-3, C-4 satırları; `CrossModuleRoleGrantRulesTests.cs`,
`EntitlementPermissionSyncServiceTests.cs`, `RoleGrantsFu32MongoTests.cs` barkod vakaları. Üretim kodunda başka dosya yok.

**DL-3 — Auth üretim kodu (sayım rolleri; aşağıdaki liste K-14 seçeneği (a) içindir):**

K-14 seçeneği (b) seçilirse `PutawayPickingPackingEntitlementGrantProfile.cs` ve `EntitlementPermissionSyncService.cs`'teki depo yolu
yöntemleri (`:1031-1500@576552baa`) değişmez; FU32 yolu ayrı yöntemlerle (öneri ayrı dosya `DedicatedRoleEntitlementSync.cs`, aynı
klasör) yazılır, aşağıdaki "profil parametresi" ve "profil sözleşmesine bağlanma" satırları düşer ve şu satır eklenir; AC-13 alt küme
denetimi bu satırla yapılır:

- `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/DedicatedRoleEntitlementSync.cs` — **yeni**, yalnız K-14 (b).

- `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/DedicatedRoleEntitlementProfile.cs` — **yeni**; profil
  sözleşmesi (modül kodu, bilinen küme, roller, Viewer kuralı, denetim öneki, daraltma adımı var / yok).
- `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/CycleCountingEntitlementGrantProfile.cs` — **yeni**.
- `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/PutawayPickingPackingEntitlementGrantProfile.cs` —
  yalnız profil sözleşmesine bağlanma; anahtarlar, roller, `fu31-` kimlikleri değişmez.
- `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/EntitlementPermissionSyncService.cs` — depo yolu
  yöntemlerinin profil parametresi (`:1031-1500@576552baa` aralığı); `GrantModuleAsync` (`:170`), `GrantModuleWithKeysAsync` (`:209`),
  `GrantPermissionsToRolesAsync` (`:360`), `RevokeModuleAsync` (`:447`) profil seçimi; `ReconciliationRoleNames` (`:99-117@576552baa`)
  3 ad; `IsCompositeSpecialModule` (`:1017-1022@576552baa`) yeni kod. Depo daraltma adımı (`NarrowViewerPersonalDataReadAsync`
  `:1036@576552baa`) yalnız depo profilinde koşar.

**DL-3 — testler ve Web:**

- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/CycleCountingEntitlementGrantProfileTests.cs` — **yeni**.
- `EntitlementPermissionSyncServiceTests.cs`, `RoleGrantsFu32MongoTests.cs` (sayım vakaları), yazıcı envanteri (yukarıdaki dosya).
- Değişmeden yeşil kalacak gerileme: `PutawayPickingPackingEntitlementGrantProfileTests.cs`, `PutawayPickingPackingPermissionOnboardingMongoTests.cs`,
  `ProductAbbreviationEntitlementGrantProfileTests.cs`, `ProductLegalEntityScopeEntitlementGrantProfileTests.cs`,
  `ProductIdentityLifecycleEntitlementGrantProfileTests.cs` (hepsi `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/`).
- `frontend/Diten.Web/Resources/SharedResource.en.resx`, `…tr.resx`, `…fr.resx`, `…es.resx`, `…zh.resx`, `…ar.resx`, `…ru.resx` — her
  birine 3 `RoleName_` + 3 `RoleDescription_` satırı (bugün en depo rol satırları `:571-576`).
- `frontend/Diten.Web/Views/Governance/RoleAssignments/_IndexL10n.cshtml` (`RoleNames` `:152@576552baa`),
  `frontend/Diten.Web/Views/Governance/UserRoleAssignments/_IndexL10n.cshtml` (`RoleNames` `:32@576552baa`, `RoleDescriptions` `:45@576552baa`),
  `frontend/Diten.Web/Views/Governance/Roles/_IndexL10n.cshtml` (`RoleNames` `:72@576552baa`, `RoleDescriptions` `:82@576552baa`) — giriş.
- `frontend/Diten.Web.Tests/Governance/WarehouseRoleNameL10nGuardTests.cs` — beklenen rol kümesi bugün yalnız depo profilinin kaynağından
  okunur (`:24@576552baa`); iki yeni profil kaynağı eklenir.

**DL-4 — Auth ve Web (geri çağırma rolleri, D-4):**

- `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/RecallReadinessEntitlementGrantProfile.cs` — **yeni**.
- `CrossModuleRoleGrantRules.cs` C-5…C-8 satırları; `EntitlementPermissionSyncService.cs` profil seçimi, `ReconciliationRoleNames` 5 ad,
  `IsCompositeSpecialModule`.
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/RecallReadinessEntitlementGrantProfileTests.cs` — **yeni**;
  `EntitlementPermissionSyncServiceTests.cs`, `RoleGrantsFu32MongoTests.cs` (geri çağırma ve D-4 vakaları, MOD-0177-FU01 AC-30 sorgusu), yazıcı envanteri.
- Web: yedi `SharedResource.{lang}.resx` dosyasına 5 `RoleName_` + 5 `RoleDescription_`; üç `_IndexL10n.cshtml` köprüsü; guard testi.

**DL-5 — bekler:** `CrossModuleRoleGrantRules.cs` C-9 satırı ve testleri, ya da K-2 cevabı bir MOD-0179 profil rolü gerektirirse
ayrı paket revizyonu. Dosya listesi K-2 cevabıyla kesinleşir.

**DL-6 — Auth (MOD-0178-FU02 izinleri; K-16 (a), kayıt 12; kapı "Açık kararlar" tablosunda):**

- `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/PutawayPickingPackingEntitlementGrantProfile.cs` —
  yalnız: yeni sabit `LayoutViewRead = PermissionPrefix + "layout-view.read"`; `KnownKeys`'e (`:74-75@576552baa`) katılması (öneri: ayrı
  bir `Fu02Keys` kümesi, `S3Keys` emsali `:68-71@576552baa`); `ShippingPlanner` (`:88-92@576552baa`) ve `WarehouseOperator`
  (`:97-100@576552baa`) şablonlarına eklenmesi. `WarehouseSupervisor` şablonu `KnownKeys`'tir (`:83@576552baa`), ayrı satır gerekmez.
  Admin ve Viewer profil kuralıyla alır (`AdminKeys` `:183-184`, `ViewerKeys` `:187-193`; anahtarın eylemi `read`, dışlama listesinde
  değil). Öteki anahtarlar, `PersonalDataReadKey`, rol adları ve açıklamaları, `fu31-` denetim kimlikleri değişmez.
- `CrossModuleRoleGrantRules.cs` — C-11, C-12, C-13 satırları (sağlayıcı `inventory-ledger`).
- **FU31'in iki test dosyası — yalnız beklenen değerler, iki durumlu (kayıt 12 "Testler", kayıt 16 karar 18).** İki dosya da üretim
  beyanını InventoryService kaynağından okur (`ProductionDeclaration` `PutawayPickingPackingEntitlementGrantProfileTests.cs:67-84`,
  `WarehousePermissions.Implemented`). DL-6 (a) FU02 DL-1'den önce main'e girdiği için o anda beyan hâlâ 23 anahtardır; FU02 DL-1
  anahtarı beyana koyunca 24 olur. Bu yüzden beklenen değerler **iki adlandırılmış durumdur**, durum beyanın
  `warehouse.layout-view.read`'i içerip içermediğinden okunur:

  | Durum | Beyan | Admin | Viewer | `WarehouseSupervisor` | `ShippingPlanner` | `WarehouseOperator` |
  |---|---|---|---|---|---|---|
  | 1 (bugün) | 20 çekirdek + 3 S3 = 23 | 23 = beyan | 7 = Expected20 Viewer (4) + S3 | 23 = beyan | 9 = Expected20 Planner (6) + S3 | 7 = Expected20 Operator |
  | 2 (FU02 DL-1 sonrası) | 23 + `warehouse.layout-view.read` = 24 | 24 = beyan | 8 = durum 1 + anahtar | 24 = beyan | 10 = durum 1 + anahtar | 8 = durum 1 + anahtar |

  Türetme (kayıt 10 karar 12 "beş rol", kayıt 12 "İstisnanın sınırı", kodda ölçüm): Admin ve `WarehouseSupervisor` beyanın tamamını
  alır (`AdminKeys` `PutawayPickingPackingEntitlementGrantProfile.cs:183-184`; Supervisor şablonu `KnownKeys`, `:83`); `ShippingPlanner`
  ve `WarehouseOperator` kayıt 12'nin eklediği şablon satırıyla alır (`RoleKeys` `:196-201`, şablon ∩ beyan). **Viewer alır:**
  `ViewerKeys` (`:187-193`) yalnız iki şeye bakar — eylem `read` ve anahtar `ViewerAutoGrantExcludedPermissions`'ta değil
  (`DefaultRolePermissionTemplate.cs:180-184`; bugün yalnız `warehouse.outbound-shipments.read`, DL-0'dan sonra ek olarak
  `crm.account-ship-to.read`; `warehouse.layout-view.read` hiçbir durumda listede değil). Depo yolunun Viewer planı yalnız depo
  beyanını okur (`EntitlementPermissionSyncService.cs:1089-1091`); Viewer'ın Envanter (`INVENTORY-LEDGER`) hakkı bu anahtar için
  aranmaz ve FU31 testlerinin hiçbir durumunu değiştirmez. Envanter hakkı yalnız iki `inventory.*` anahtarını belirler (genel döngü,
  DL-6 (b), V-1); onlar FU31 testlerinde yoktur. Değişen yerler:
  - `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/PutawayPickingPackingEntitlementGrantProfileTests.cs` —
    `ExpectedProduction` (`:54-61`): Viewer, `ShippingPlanner` ve `WarehouseOperator` listelerine yeni anahtar yalnız beyanda varsa
    katılır (Admin ve Supervisor zaten `declared`'dır); bilinen küme sayısı (`:99`, 23 → 24, koşulsuz: DL-6 (a) ile `KnownKeys` 24'tür);
    üretim beyanı testi (`:126-150`): `:132` sayısı, `:133` küme eşitliği ve `:144` sayı dizisi durum 1 ya da 2; beyan ikisinden birine
    birebir eşit olmalıdır, başka beyan kırmızıdır (AC-36).
  - `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/PutawayPickingPackingPermissionOnboardingMongoTests.cs` —
    üretim beyanı vakası (`:257-273`): `:269` sayı dizisi durum 1 ya da 2; `:267` iki durumlu `ExpectedProduction`'ı zaten okur.
    Bu vaka `[OwnedMongoFact]`'tir ve `auth-app` CI takımında sahipli Mongo zorunlu olduğu için koşar (`service-tests.yml:267-268`,
    `:70-71`).

  Yeni test yöntemi, yeni vaka, yeni yardımcı ve yöntem adı değişikliği yoktur (adlardaki "23" bugünkü durumun adıdır); yalnız
  beklenen değerler ve onları söyleyen iki yorum satırı (`:126`, `:257`) iki durumu anar. İki dosyanın öteki iddiaları değişmez.
  **Gerekçe:** iki dosya iki durumlu yazıldığı için FU02 DL-1 beyanı değiştirdiğinde iki test de durum 2'ye geçer ve doğru sırada
  (DL-6 (a) main'de) yeşil kalır; FU02 (MOD-0178-FU02) Auth testine dokunmaz (kayıt 16 karar 18; XMC-001).
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/Fu32DepotLayoutViewKeyTests.cs` — **yeni**; DL-6 (a)'nın
  profil iddiaları (24 anahtarlı beyanın kabulü, beş rolün kümeleri, `fu31-` kimliklerinin değişmemesi; AC-35). FU31 test dosyalarına
  yeni vaka yazılmaz (kayıt 12 "FU31'in başka hiçbir dosyasına … dokunulmaz").
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/EntitlementPermissionSyncServiceTests.cs`,
  `CrossModuleRoleGrantRulesTests.cs`, `RoleGrantsFu32MongoTests.cs` (yeni anahtarlı gerçek Mongo vakası burada; FU31'in
  `PutawayPickingPackingPermissionOnboardingMongoTests.cs` dosyasında yalnız yukarıdaki beklenen değerler değişir).
- Web: `warehouse.layout-view.read`'in Rol İzinleri ekranındaki satır adı MOD-0178-FU02'nindir (FU02 §24 dilim kapıları tablosunun DL-2
  satırı, main'de satır 1026: "Rol İzinleri satır adı (`SharedResource`)"); bu paket görünen metin eklemez.

## Protected Paths

- `.antigravity/**`, `AGENTS.md`, Blueprint çalışma kitapları, DCP'ler, backlog.
- `execution/registries/module-id-registry.md`, `execution/approvals/**` (`approvals.tsv`, `reviews.tsv`),
  `execution/domains/platform-shared-services/domain-config.md` — bu görevde.
- Bütün öteki paketler (FU31 ve MOD-0178-FU02 dahil) ve `docs/records/**`.
- Repo Scope dışındaki bütün Auth dosyaları ve Repo Scope'taki dosyaların orada yazılmayan kısımları: `DefaultRolePermissionTemplate.cs`
  (DL-0'ın iki liste satırı ve yorumu dışında; `SelectFor`, `AdminModules`, öteki listeler değişmez), token üretimi /
  yenileme, rol ve kullanıcı-rol işleyicileri (FU29 alanı), `RoleProvisioningService.cs`, `DataSeeder.cs`,
  `FullCatalogPermissionGrantService.cs`, `Persistence/DependencyInjection.cs` (`AddPersistence` parmak izi),
  `Infrastructure/DependencyInjection.cs` (DL-1'in tek `AddHostedService` satırı dışında), FU31 DL-2 koşucu dosyaları
  (`Q358ShipmentGrantRetractionRunner.cs`, `Q358ShipmentGrantRetractionHostedService.cs`, `BaselineGrantRetraction.cs`,
  `Q10aViewerOutboundReadRetraction.cs` — FU32 koşucusu onları değiştirmez, yalnız kip türünü kullanır), `RoleAuditEvents.cs`,
  `appsettings*`, gizli bilgiler.
- FU31'in dosyaları, kayıt 12 ve 14'ün sınırları dışında: `PutawayPickingPackingEntitlementGrantProfile.cs`'te DL-6 (a)'nın sabiti,
  `KnownKeys` ve iki şablon satırı ile K-18 (a)'nın tek açıklama dizesi dışında her şey; `PutawayPickingPackingEntitlementGrantProfileTests.cs`'te
  `ExpectedProduction`, `:99` ve üretim beyanı testinin beklenen değerleri dışında her şey; `PutawayPickingPackingPermissionOnboardingMongoTests.cs`'te
  üretim beyanı vakasının beklenen değerleri dışında her şey (kayıt 16 karar 18; Repo Scope DL-6); `PutawayPickingPackingAuditIds`
  ve eşitleme dosyasındaki depo yolu yöntemleri (K-14 cevabına kadar).
- `services/Diten.InventoryService/**`, `services/Diten.Platform/**` (`CrmManifestProvider.cs` dahil), `services/Diten.MdmService/**`,
  `services/Diten.CrmService/**`, `gateway/**` (`ocelot.json` yalnız `integration-agent`).
- `frontend/**` — Repo Scope'taki Web dosyaları dışında; o dosyalarda yalnız rol adı / açıklaması satırları. `_Layout.cshtml` donuk.
  `frontend/Diten.Web/Resources/Views/Platform/AuditLog/**` değişmez (yeni olay adı yok).
- Katalog / hak eşitlemesi çalıştırma, rol üyeliği, kiracı verisi, Production / Staging.

## Dependencies

| Bağımlılık | Durum (ölçüm 2026-12-03, HEAD `04cf5cf0c`) | Etki |
|---|---|---|
| MOD-0018-FU31 DL-1 ve DL-2 kodu | main'de (origin/main `170cc09a2`; profil, depo yolu, q10a koşucusu) | Bütün dilimler FU31 profil yolunun üstüne, main tabanından yazılır. FU32 q10a koşucusuna dokunmaz; kendi koşucusu ayrı dosyadır |
| `crm.account.lookup-validation` | CRM manifestinde (`CrmManifestProvider.cs:66`, `ApiPermissions` `:88`; ModuleCode `CRM` `:74`) | DL-1 bugün bu anahtarla çalışır |
| `crm.account-ship-to.read` | **Main'de** (#476, `170cc09a2`): `CrmManifestProvider.cs:70`, `ApiPermissions` `:91`. Auth'ta 0 eşleşme, yani bugünkü kodla Viewer'a iki yoldan gider: yeni kiracı şablonu (`DefaultRolePermissionTemplate.cs:223-229`; anahtar `EntitlementOnlyViewerPermissions`'ta değil) ve CRM hak eşitlemesi (`SelectForRole` Viewer dalı `EntitlementPermissionSyncService.cs:667-671`). Yalnız kod yolu ölçüldü; canlı ve dev verisi ölçülmedi | **DL-0 ilk dilimdir** (kayıt 11 karar 13): #476 canlıya DL-0 main'e girmeden çıkmaz; yayını MVP-1 sahibi yapar (karar ona CT · Destek'ten iletilir). **Kayıt 15 karar 17 (rev 4 incelemesi F-4'ü kapatır; kayıt 11'i genişletir):** #476 zaten main'dedir, yani main'den yapılan her Platform yayını anahtarı taşır; Viewer'a giden iki yol Auth'un **canlıdaki** kodudur ve DL-0'ın main'e girmesi canlı Auth'u değiştirmez. Bu yüzden canlı kapı: **DL-0'ı içeren Auth sürümü canlıdadır, Platform yayınıyla aynı anda ya da ondan önce; kapı main'den yapılan bütün Platform yayınlarını kapsar.** DL-1'in ship-to kısmı (C-1, C-2, C-10) K-7'yi artık beklemez. AC-6 (anahtar katalogda yokken hata yok) sağlamlık testi olarak kalır |
| MOD-0178-FU02 paketi (`execution/domains/supply-chain-execution/module-packs/MOD-0178-FU02-warehouse-view-3d.md`) | **Main'de** (#475, `a778a32a9`): r4, sha256 `eb65bba9…`, künye `status: draft`, `approval_status: pending`. Onay satırı var: `execution/approvals/approvals.tsv:143` (approve, HIGH, GMG-ERP, 2026-12-02). `python3 scripts/pack_approval.py check <FU02>` → "sonuç: onaylı — HIGH", çıkış 0, **S-49 uyarısıyla**: künye `draft` olduğu için bu satır FU02'ye kod izni vermez; FU02 kodu ready-for-dev künyeli bir sürüm ve ona yeni bir onay satırı ister. FU02 DL-1 `warehouse.layout-view.read`'i `WarehousePermissions.Implemented`'a ve `PUTAWAY-PICKING-PACKING` manifestinin `ApiPermissions`'ına koyar (FU02 AC-1, satır 737; DL-1 satır 1014). FU02 Auth'u yalnız DL-2 canlı turuna bağlar, DL-1'ine bağlamaz (satır 320 "DL-2 canlı tur kapısı", satır 709 ve 958 K-6, satır 1026); satır 320 ve 891 (G-15) "FU31 profili kodda yok" der, bu FU31 main'e girdiği için eskidir | **DL-6 kapısı kesin tanımı "Açık kararlar" tablosundadır;** FU02'nin kod iznini beklemez. Sıra şartı: DL-6 (a)'nın `KnownKeys` değişikliği FU02 DL-1'in manifest / `Implemented` değişikliğinden **önce** main'e girer (AC-36). Neden: depo beyanı `KnownKeys` dışında bir anahtar taşırsa `ValidateDeclaredPermissionSet` reddeder (`PutawayPickingPackingEntitlementGrantProfile.cs:124-142@576552baa`; çağrılar `EntitlementPermissionSyncService.cs:247` ve `:1072`), depo modülünün eşitlemesi hata verir ve hata biriktirilip fırlatılır (`IsCompositeSpecialModule` `:1017-1022`, `:530`; WithKeys `:575-593`), yani o kiracıda Admin / Viewer / üç rol için depo eşitlemesi durur. Ters yön sorunsuzdur: `KnownKeys`'te olup beyanda olmayan anahtar hata değildir (`:118-142@576552baa` "A missing key is not an error"; roller şablon ∩ beyanı alır, `RoleKeys` `:196-201`). Ayrıca FU31 profil testi üretim beyanını InventoryService kaynağından okur (`PutawayPickingPackingEntitlementGrantProfileTests.cs:67-84`) ve 23 sayısını sabitler (`:99`, `:132`, `:144`): FU02 DL-1, DL-6 (a)'dan önce gelirse bu test kırmızıya döner. **Sıranın koruması bu testtir (F-2):** `service-tests` iş akışı her PR'da koşar (`.github/workflows/service-tests.yml:16` `pull_request`, yol süzgeci yok), `auth-app` satırı Auth uygulama test projesinin tamamını süzgeçsiz koşar (`:70-71`, `:279-281`) ve "service-tests result" işi her takımın başarısını ister (`:424-443`; iş akışı yorumu bunu dal korumasındaki zorunlu denetim diye anar, dal koruma ayarının kendisi ölçülmedi). Yani FU02 DL-1'in PR'ı DL-6 (a)'dan önce gelirse kendi PR'ında kırmızı alır. **Bildirim satırı (bu paket FU02'yi değiştirmez):** CT · Auth, CT · Destek üzerinden MVP-1 sahibine ve FU02 CT'sine iletir — (1) FU02 DL-1'in anahtar beyanı DL-6 (a) main'e girmeden main'e girmez; (2) FU02 DL-1 kabulü `auth-app` takımının yeşil olduğunu ve DL-6 (a) commit'inin FU02 DL-1 commit'inin atası olduğunu (`git merge-base --is-ancestor`) kendi kaydına yazar; (3) FU02 satır 320 / 891'deki FU31 ölçümü eskidir |
| `inventory.locations.read`, `inventory.stock.read` (MOD-0173, `INVENTORY-LEDGER`) | Var: `InventoryPermissions.cs:12`, `:20`; yalnız `INVENTORY-LEDGER` manifesti bildirir (`InventoryLedgerManifestProvider.cs:34`, sayfa anahtarları `:53`, `:123`; öteki manifest sağlayıcılarında 0 eşleşme). Auth'ta özel profil yok (`grep -rn -i "inventory-ledger\|inventory\.stock\|inventory\.locations" services/Diten.AuthService/src` → 0) | Admin ve Viewer bunları genel döngüden zaten alır (`SelectForRole` `:663-673`: Admin modülün tamamı, Viewer `read` eylemliler; iki anahtar da `read`, dışlama listelerinde değil, `ExplicitGrantOnlyPermissions`'ta değil). Üç depo rolü için C-11…C-13 gerekir (DL-6 (b)) |
| `warehouse.barcode.*`, manifest `BARCODE-RFID` | Kodda yok (HEAD; `grep -rln "warehouse.barcode\|BARCODE-RFID" services --include='*.cs'` → 0). MOD-0182 künyesi DL-1'i "VERIFIED (3395f5cd7 …)" yazar; rev 3 ölçümünde bu commit bu klonda yoktu | **DL-2 kodu, anahtarlar ve manifest main'e girmeden yazılmaz**; anahtar adları MOD-0182 §14'ten (origin/main sürümü) |
| `cycle-count.*`, manifest `CYCLE-COUNTING` | Var (16 anahtar; dosyalar `576552baa`'dan beri değişmedi) | DL-3 kodu K-3, K-4, K-6, K-14'ü bekler; MOD-0181 DL-4 kabul kapısı bu dilimdir (MOD-0181 §24) |
| `recall.*`, manifest `RECALL-READINESS` | Var (22 anahtar; değişmedi) | DL-4 K-1, K-6, K-14 ve DL-1 / DL-3'ü bekler |
| `mdm.business-partners.*`, `business-partner-master`, `THIRD-PARTY-LOGISTICS` | Kodda yok | DL-5 bekler (K-2 ve iki modülün kodu) |
| MOD-0018-FU27 / FU29 / FU30 | Kodu yok ya da ayrı dalda | Ortak dosya: `EntitlementPermissionSyncService.cs`, `SharedResource.*.resx`, üç köprü, yazıcı envanteri. Önce birleşen kazanır; sayılar kod anında yeniden ölçülür |
| Kapalı anahtar kümeleri (sayım, geri çağırma) | FU31 K-3 kuralıyla profil beyanı bilinen kümenin alt kümesi olmalıdır; bilinmeyen anahtar profil mutasyonunu durdurur ve o modülün eşitlemesi hata verir (Runtime Constraints "Hakla açılan rol profili") | MOD-0181 ya da MOD-0177 yarın yeni bir `cycle-count.*` / `recall.*` anahtarı manifeste koyarsa, Auth profilinin bilinen kümesi aynı anda güncellenmeden o modülün bütün eşitlemesi (Admin, Viewer, roller) durur. **MOD-0181 ve MOD-0177 sahiplerine bildirilmelidir** (CT · Auth bildirir, DL-3 / DL-4 kabulünden önce): yeni anahtar = Auth profil değişikliği, aynı sürümde |
| Auth denetim defteri | `auth-kullanici-iletimi` `b`; `auth-gunlugu`, `auth-rbac-gunlugu` `aday` (`tests/architecture/audit-ledger/Diten.AuthService.md:12-14`) | Yazma komutu eklenmez; defter değişmez (Audited Events) |

## Runtime Constraints

**Kiracı izolasyonu (multi-tenancy).** Eşitleme kiracıyı yalnız çağrının `tenantId`'sinden alır; roller
`GetByNameAndTenantAsync(ad, tenantId)` ile okunur; rol-izin okuması ve silmesi `Id + TenantId` süzgeçlidir; okuma silinmemiş
satırla sınırlıdır. Sabit ya da varsayılan kiracı yok. Bu paket uç açmaz; kiracılar arası erişim bu yoldan mümkün değildir ve mevcut
uçların "başka kiracı → 404" kuralı değişmez.

**Silme (K-11 kapandı, (b); kayıt 06 karar 7).** Eşitlemenin rol-izin silmesi fiziksel silmedir. FU31 kaydı 02 karar 7'deki açık
istisna FU32'nin yeni fiziksel silme yollarına genişledi: çapraz kural satırlarının silinmesi (genişletilmiş `RevokeModuleAsync` ve
çapraz geçiş adım 4; C-1…C-13'ün hepsi) ve sayım ile geri çağırma profillerinin plan / hak düşüşü silmeleri. Silme fiziksel kalır; her
silmeden önce `IRoleAuditRecorder` ile denetim satırı yazılır. İstisna yalnız bu yollar içindir; başka tabloya ya da modüle genişlemez
ve AGENTS.md §6 genel kuralı ("silme yalnız soft delete") geçerli kalır. DL-0 silme yapmaz. DL-6 (a) FU31 depo yolunun kendi silmesini
kullanır (FU31 karar 7 zaten kapsar). Var olan kiracı koşucusu doğrudan silmez; Apply'ın silmeleri çapraz geçişindir (yalnız çapraz kural satırları).

**Görüntüleyici dışlaması (DL-0, K-7 (a)).** `crm.account-ship-to.read` iki listeye girer. Sonuç: (i) yeni kiracıda Viewer rolü
yaratılırken şablon anahtarı vermez (`DefaultRolePermissionTemplate.cs:223-229`, `DefaultRoleProvisioningRule.cs:27`: şablon yalnız
rolü yaratan çağrıda uygulanır); (ii) CRM hak eşitlemesi Viewer'a vermez (`SelectForRole` `:667-671`); (iii) Admin CRM hak
eşitlemesinde alır (`SelectForRole` Admin dalı, modülün tamamı; Admin şablonu `AdminModules` `:66` `crm` içermez, yani Admin anahtarı
CRM hakkıyla alır, şablonla almaz — bugünkü davranış, değişmez). DL-0 var olan Viewer satırlarını geri almaz (K-15).
**Canlı yayın kapısı (kayıt 11, kayıt 15 karar 17).** İki yol da Auth'un çalışan kodundadır; sızıntıyı kapatan, DL-0'ın main'e girmesi
değil, DL-0'ı içeren Auth sürümünün o ortamda çalışmasıdır. Kapı: DL-0'lı Auth canlıya çıkana kadar main'den **hiçbir** Platform canlı
yayını yapılmaz; DL-0'lı Auth, Platform ile aynı anda ya da ondan önce canlıdadır. Kapı main'den yapılan bütün Platform yayınlarını
kapsar (#476 main'de olduğu için her biri anahtarı taşır). Kayıt 11'in kendisi değişmez; kayıt 15 onu genişletir. Yayını MVP-1 sahibi
yapar; karar ona CT · Destek'ten gider.

**Çapraz kural geçişinin sırası (tek öneri).** Girdi: kiracı, **kesin** hak listesi (normalize modül kodları), aktör.

1. Katalog bir kez okunur; her kural için sağlayıcının etkin katalog anahtarları (`!IsDeleted`, `Scope = Tenant`,
   `Module = sağlayıcı kod`, `CanBeGrantedToHumanRole`, `ExplicitGrantOnlyPermissions` dışı) ∩ kural kümesi = istenen küme.
2. Rol `GetByNameAndTenantAsync(rol, tenantId)`; yoksa geçilir (rol yaratılmaz); `IsSystem = false` ise geçilir, ona hiçbir şey
   yazılmaz ve satır yazılmaz (atlama satırını tüketici profilinin kendi yolu yazar, FU31 `:1169-1177@576552baa`).
3. Sağlayıcı **ve** tüketici kesin listede ise: eksik satır `RolePermission.ModuleGrant(rol, izin, tenantId, aktör, sağlayıcı)` ile
   eklenir, sonra `role_permission_granted` kaydı (+ tamamlama geçişi, FU31 "Yerel kesinlik"). Rol aynı izni başka kaynakla taşıyorsa
   dokunulmaz (bugünkü `:424-428@576552baa` kuralı).
4. Biri listede yoksa ya da anahtar artık istenen kümede değilse: o rolde `Module` + sağlayıcı kaynaklı **ve kural kümesindeki**
   satır önce `role_permission_revoked` kaydıyla, sonra silinir. Kural dışı satıra (ör. yöneticinin elle verdiği, başka modülün) dokunulmaz.
5. Hata: bir kuralın hatası öbür kuralları durdurmaz; biriktirilir ve çağrının sonunda fırlatılır (FU31 F-3 deseni).

**Ne zaman koşar.** (a) `SyncTenantModulesAsync` ve `SyncTenantModulesWithKeysAsync` sonunda (bayat geri alma geçişinden sonra);
(b) `EntitlementSyncConsumer` `Grant` dalında, modül verme ya da geri almadan sonra, aynı kesin okumanın listesiyle
(`EntitlementSyncConsumer.cs:102`, `:157-166`); okuma kesin değilse hiçbir şey yapılmaz (`:103-108`). (c) `RevokeModuleAsync(kod)`
liste istemez: kod bir kuralın sağlayıcısı ya da tüketicisiyse o kuralın satırlarını siler (yalnız daraltır).
**Ölçüm (neden gerekli):** bugün `RevokeStaleModulesAsync` bayat kodu bütün `ReconciliationRoleNames`'te bulur ama genel
`RevokeModuleAsync` yalnız Admin / Viewer'ı temizler (`:468-495@576552baa`); CRM hakkı düşünce depo rolündeki `crm` satırı kalırdı.
Tek modüllük `GrantModuleWithKeysAsync` öbür modüllerin hakkını bilmez (`:184@576552baa`); sıra bağımsızlığını yalnız kesin listeli
çağrı sağlar (AC-2).

**Hakla açılan rol profili (DL-3, DL-4).** FU31 depo yolunun sırası aynen, profil başına: katalog → (yalnız depo) Viewer daraltma →
tanımlayıcı denetimi (bilinen kümenin boş olmayan alt kümesi; bilinmeyen, büyük harfli ya da joker anahtar ret; eksik anahtar hata
değil, roller kesişimi alır — FU31 K-3) → katalog tanımı denetimi (`Scope = Tenant`, `Module = profil kodu`) → Admin (beyanın tamamı)
ve Viewer (`read` eylemliler eksi `ViewerAutoGrantExcludedPermissions`) → sistem rolleri (şablon ∩ beyan; aynı adlı sistem dışı rol
atlanır, `role_provisioning_skipped` bir kez) → denetim tamamlama. Rol yalnız verme yolunda yaratılır; geri alma ve daraltma rol
yaratmaz. Hak düşünce Admin, Viewer ve profil rollerindeki `Module` + profil kodu satırları silinir; rol durur (FU31 davranışı).

**Var olan kiracılar (kayıt 01 madde 1; MOD-0178-FU01 Q-5: "var olan kiracılar dahil").** Kod yolu: yeni roller ve çapraz
satırlar kiracının bir kesin hak olayında kurulur — `Grant` (`TenantEntitlementAddedV1`, `TenantEntitlementEnabledV1`) ya da
`Reconcile` (`TenantEntitlementExpiryUpdatedV1`, `TenantEntitlementOverrideRemovedV1`, `TenantSubscriptionChangedV1`;
`EntitlementSyncConsumer.cs:48-58`, `:153-175`) — ya da sağlama eşitlemesinde (`InternalEventsController.cs:301`). Ölçüm: Auth'ta bu
olayları kiracı başına ya da ortam genelinde tetikleyen bir koşucu yok; olayları Platform üretir (kayıt 08: `TenantSubscriptionChangedV1`
yalnız abonelik değişikliğinde yayımlanır). Hakkı değişmeyen eski bir kiracı kendiliğinden rol ya da satır almaz. Kod yolunun eski
kiracıda çalıştığını AC-28 (DL-1), AC-29 (DL-3) ve AC-25 (DL-4) ölçer.

**Var olan kiracı koşucusu (K-12 kapandı, (c); kayıt 08 karar 9).** Auth içinde, Q358 / q10a desenli, tek seferlik koşucu
(`Fu32ExistingTenantGrantRunner`, Repo Scope DL-1). Sıra:

1. Kip okunur (`Fu32ExistingTenantGrants:Mode`; `BaselineGrantRetraction.ParseMode`, tanınmayan değer Off). Off → hiçbir şey okunmaz.
2. Kiracılar: Auth `roles` koleksiyonunda silinmemiş, `IsSystem = true`, `TenantId != Guid.Empty` Admin rolü olan kiracılar; kimliğe
   göre sıralı. **Platform sistem kiracısı (`PlatformSystemTenant.Id` = `00000000-0000-0000-0000-000000000001`, `PlatformSystemTenant.cs:16`)
   bu listededir:** tohumlayıcı o kiracıda Admin ve Viewer sistem rollerini kurar (`DataSeeder.cs:26` `DefaultTenantId`, `:1142`, `:1146`,
   `EnsureRole` `:1155-1162`) ve aynı kiracı varsayılan **iş** kiracısıdır; kimliğine bağlı bir kural yazılmaz (`PlatformSystemTenant.cs:8-11`,
   BL-521 FIX6 madde 13). Koşucu o kiracıya da yalnız kendi kesin hak okumasının söylediğini yapar: depo ve CRM hakkı yoksa plan boştur,
   varsa öteki kiracılarla aynıdır — olay yoluyla (`EntitlementSyncConsumer`) aynı sonuç (AC-33, AC-34; rev 4 incelemesi F-7).
3. Kiracı başına hak okuması (`ITenantEntitlementClient.ReadEntitledModulesWithPermissionKeysAsync`); kesin değilse kiracı atlanır,
   "bilinmiyor" diye raporlanır, hiçbir şey yazılmaz (`Q358ShipmentGrantRetractionHostedService.cs:44-45` emsali).
4. DryRun: kiracı başına çapraz kuralların eklenecek ve silinecek satır planı günlüğe ve sonuç nesnesine yazılır. Plan, çapraz
   geçişin kullandığı saf plan işlevinin çıktısıdır (`CrossModuleRoleGrantRules`; aynı katalog, aynı roller, aynı kesin liste). **Hiçbir
   koleksiyona yazılmaz, Platform'a iletim yapılmaz.**
5. Apply: kiracı başına yalnız `ReconcileCrossModuleGrantsAsync(tenantId, kesin liste, aktör)` (DL-1'in yeni arayüz üyesi); o üye
   aynı saf plan işlevini çağırıp planı uygular, yani Apply'ın yazdığı satırlar DryRun planıyla birebir aynıdır (AC-34 (i)).
   **Çağrılmayanlar:** `GrantModuleWithKeysAsync` ve bütün profil yolları (depo dahil), tam eşitleme (`SyncTenantModulesWithKeysAsync`)
   ve bayat geri alma geçişi (`:575-597`; FU32 dışı modüllerin satırlarını da değiştirebilir). Aktör `fu32-existing-tenant-runner`.
   Yazım, denetim (FU31 yerel kesinlik), silme (K-11 (b)) ve hata biriktirme çapraz geçişindir. Bir kiracının hatası öbürlerini
   durdurmaz; sonuçta başarısız kiracılar listelenir. İkinci Apply sıfır yazma yapar.
6. Başka modüle dokunulmaz (kayıt 08): koşucu yalnız Auth verisini okur ve yazar, yalnız çapraz kural satırlarında (C-1…C-13'ten
   main'de olanlar); Platform'dan yalnız hak okur.

**Depo modülü koşucunun dışındadır (rev 4 incelemesi F-3; seçim ve gerekçe).** Rev 4'te Apply, DL-6 (a) main'deyken
`putaway-picking-packing` için `GrantModuleWithKeysAsync` çağırıyordu. O çağrı FU31 depo yolunun tamamını koşar: Viewer daraltma
silmesi (`EntitlementPermissionSyncService.cs:215` → `NarrowViewerPersonalDataReadAsync` `:1036-1061`), plan fazlası silmeleri ve rol
yaratma (`ResolveWarehouseRolesAsync(…, createMissing: true, …)` `:1096`); DryRun bu dalı saymıyordu. İki yol vardı: (1) depo dalını
koşucudan çıkarmak; (2) dalı tutup DryRun'ın Apply ile birebir aynı planı çıkarmasını şart koşmak. **Seçim (1).** Gerekçe: (2), FU31 depo
yolunun planını saf bir işleve ayırmayı ister; bu, FU31 kodunda kayıt 12 ve 14'ün sınırı dışında üçüncü bir değişikliktir ve yeni sahip
sözü ister (kayıt 14 "Sınırın kaynağı"). Ayrıca (2)'de koşucu, FU32'nin değil FU31'in silme ve rol yaratma davranışını var olan
kiracılarda tetikler (Viewer daraltması q10a koşucusunun işiyle de çakışır). (1)'de koşucunun yazabildiği tek şey çapraz kural
satırlarıdır, rol yaratmaz ve FU31 satırı silmez: daha az yetki, daha az risk. Depo dalının yokluğu AC-34'te sabotajla ölçülür.

**DL-6 (a)'nın var olan kiracılara ulaşması.** Koşucu DL-6 (a)'yı taşımadığı için yol şudur: FU02 DL-1 anahtarı beyana koyduktan sonra
bir kiracıda FU31 depo yolu koştuğunda Admin, Viewer ve üç depo rolü `warehouse.layout-view.read`'i alır (eksik satırı ekler; rol
şablonu ∩ beyan). O yolu çalıştıran çağrılar ölçüldü (Auth `src`'de `SyncTenantModulesWithKeysAsync` / `GrantModuleWithKeysAsync`
çağıranları): kiracının kesin hak olayı (`EntitlementSyncConsumer.cs:165` `Grant`, `:174` `Reconcile`) ve yalnız yeni kiracının
sağlanması (`InternalEventsController.cs:301`). Hak olayı gelmeyen var olan kiracıda anahtar kendiliğinden gelmez; bu, bugün manifeste
eklenen her yeni anahtar için de böyledir. Kayıt 01 ve 08'in "var olan kiracılar dahil" ilkesine göre bu açık bir sorudur: **K-19**
(CT önerisi (b): koşucuya, rev 5'te, yalnız bu anahtarı ekleyen dar bir depo dalı — FU31 yolunu çağırmaz, silmez, rol yaratmaz, DryRun
ile aynı plan). K-19 DL-6 (a)'nın kodunu engellemez.

**Profil dilimleri (DL-3, DL-4) ve koşucu.** Kayıt 08 FU32 rollerinin de var olan kiracılara koşucuyla ulaşmasını ister. Sayım ve geri
çağırma profil yollarının biçimi K-14'e bağlıdır (FU31 yolunun genelleşmesi ya da ayrı FU32 yolu). Bu yüzden koşucunun profil dalları
rev 5'te K-14 ile birlikte yazılır, aynı kuralla: DryRun ve Apply aynı saf plan işlevini kullanır ve her dalın kendi kabul maddesi
vardır. DL-1'deki koşucu yalnız çapraz kuralları taşır.

**Hangi dilimde ve ortamda nasıl (öneri; ortamda kimin ne zaman koşacağı teslim kaydına yazılır, kayıt 08):** koşucunun kodu DL-1'de
yazılır. Apply, koşulduğu andaki main kodunun bütün çapraz kurallarını uygular; bu yüzden ortam başına her yeni çapraz kural dilimi
(DL-1, DL-2, DL-4'ün D-4 kısmı, DL-5, DL-6 (b)) yayına çıktıktan sonra bir DryRun, DryRun raporunun okunması ve bir Apply koşulur; kip
sonra yeniden Off yapılır. Her koşu teslim kaydında ortam, kip, kişi, zaman ve sonuç sayılarıyla yazılır. Koşucu DL-0'ın işi değildir
(DL-0 Viewer'a ekleme yapmaz, geri alma da yapmaz) ve DL-6 (a)'yı taşımaz (K-19).
**DL-4 istisnası:** MOD-0177 §14.3 başlığı "only new tenants" (ROLE1) der; K-1 cevaplanmadan DL-4 kodlanmaz (AC-25). Çapraz kurallar
rol yaratmadığı için C-5…C-8 yalnız var olan geri çağırma rollerine yazılır; geri çağırma rollerinin var olan kiracılarda kurulup
kurulmayacağı K-1'e ve koşucunun rev 5'teki profil dalına bağlıdır.
**DL-3 notu:** MOD-0181 §14 da "yalnız yeni kiracılar" yazar (satır 1008); kayıt 02 bu farkı sormadı; K-4. K-4 cevaplanmadan DL-3 kodlanmaz (AC-29).

**İlk geçişte geriye dönük kayıt.** Bugün `cycle-counting` ve `recall-readiness` hakkı olan kiracılarda Admin / Viewer satırları genel
döngüyle, denetimsiz yazılmıştır. Profile geçişten sonraki ilk koşuda tamamlama geçişi bu satırlar için bir kez `recordedLate` kaydı yazar
(FU31 ilk koşusu emsali).

**Token (K-10 kapandı, (a); kayıt 07 karar 8).** Eşitleme ve koşucu rol atama sürümünü artırmaz; erişim token'ı / önbellek en çok
120 dakika eski izni taşır ve bu kabul edildi (emsal FU31 kayıt 09 K-6 (a), FU13, FU20).

**Depo profiline yeni anahtar (DL-6 (a)).** FU31 K-3 kuralı: depo beyanı bilinen kümenin boş olmayan alt kümesidir, bilinmeyen anahtar
reddedilir. Bu yüzden `warehouse.layout-view.read` önce Auth'ta bilinen kümeye girer, sonra FU02 manifestine (Dependencies satırı).
Eksik anahtar hata değildir (`PutawayPickingPackingEntitlementGrantProfile.cs:118-142@576552baa`): Auth değişikliği main'de, FU02
henüz main'de değilken depo eşitlemesi bugünkü 23 anahtarla aynen sürer ve hiçbir rol yeni anahtarı almaz. FU02 DL-1 main'e girince
kiracının sonraki kesin hak olayı Admin, Viewer ve üç rolü yeni anahtarla tamamlar; olay gelmeyen var olan kiracı K-19'dedir. Ters
sıranın (FU02 DL-1 önce) koruması FU31 profil testidir ve FU02'nin kendi PR'ında koşar (Dependencies, AC-36).

**FU31 dokunuş sınırı (kayıt 12, kayıt 14, kayıt 16).** FU31'in üretim koduna ve metnine bu paketteki dokunuşlar ikidir ve sonuncusu
kayıt 14'tür: (1) DL-6 (a) — `PutawayPickingPackingEntitlementGrantProfile.cs`'te yeni sabit, `KnownKeys`'e katılması, `ShippingPlanner`
ve `WarehouseOperator` şablonlarına birer satır; (2) K-18 (a) — aynı dosyada `WarehouseOperator` açıklama dizesi, yedi resx değeri ve
guard testinin o satırı. FU31 testlerindeki beklenen değer güncellemeleri (DL-0: `DefaultRolePermissionTemplateTests.cs:338`, `:368`,
`:375`, `EntitlementPermissionSyncServiceTests.cs:3020`; DL-6: iki durumlu `PutawayPickingPackingEntitlementGrantProfileTests.cs` ve
`PutawayPickingPackingPermissionOnboardingMongoTests.cs` değerleri) kayıt 16 karar 18'e dayanır ve bu sayıma girmez. Başka her FU31
dosyası ve davranışı değişmez; K-14 (a) (FU31 depo yolunun profil parametreli genelleşmesi) yeni bir FU31 dokunuşudur ve ayrı sahip
sözü ister. DL-0'ın iki liste satırı ve `:176` yorumu kayıt 10 (K-7 (a)) ve kayıt 11 karar 13'ün adıyla söylediği değişikliktir (Repo Scope DL-0).

**Mimari sabit testler.** `AddPersistence` parmak izi (`ProductIdentityEntitlementReconciliationCommandContractTests.cs:700@576552baa`)
değişmez: bu paket `Persistence/DependencyInjection.cs`'e dokunmaz. Kapalı yazıcı envanteri (`:121@576552baa`) eşitleme dosyasındaki çağrı
sayısı değişirse kırmızı verir; satırlar kod anında ölçülüp gerekçeyle güncellenir. Yeni profil ve kural dosyaları saf statiktir:
envanterde satırları olmaz. Koşucu dosyası (`Persistence/Seed`) envanterin kök klasörlerindedir (`:335-338`) ve eşitleme servisini
çağırır: envanterin fiil listesi `Reconcile`'ı bugün saymadığı için (`:293`) DL-1 listeye `Reconcile`'ı ekler ve koşucunun satırı
Q358 emsaliyle ayrı bir sabit ve gerekçeyle girer (Repo Scope; AC-10 (iv)). Barındırılan servis `Infrastructure`'dadır (envanter kökü değil).
`Infrastructure/DependencyInjection.cs`'e yalnız bir `AddHostedService` satırı eklenir; `AddPersistence` parmak izi buna bağlı değildir.

## Layout & Shell Contract

`shell: none`. Bu FU Razor görünümü, ön yüz rotası, DataTable ya da gezinme öğesi sahiplenmez ve hiçbir `.cshtml` dosyası
oluşturmaz. Yalnız Repo Scope'taki mevcut `_IndexL10n.cshtml` köprülerine giriş eklenir. O ekranlar zaten
`Layout = "_LayoutTenantShell"` kullanır (`Views/Governance/Roles/Index.cshtml:8`, `RoleAssignments/Index.cshtml:8`,
`UserRoleAssignments/Index.cshtml:7`) ve bu değişmez. Yazılacak yeni `Layout = "..."` satırı yoktur.

## Backend File Convention

- CRUD değildir ve CQRS klasörü açmaz. `Commands/`, `Queries/`, `Handlers/CommandHandlers/`, `Handlers/QueryHandlers/`, `Validators/`
  yoktur. Profiller ve kural tablosu `Application/Common/Services` altında saf, statik eşlemedir (FU20 / FU31 deseni). Kalıcılık yalnız
  mevcut `EntitlementPermissionSyncService` üzerinden yapılır.
- Profil biçimi `PutawayPickingPackingEntitlementGrantProfile.cs:16-202@576552baa` ile aynıdır: `ModuleCode`, `PermissionPrefix`, anahtar
  sabitleri, `KnownKeys`, `DedicatedRoles` (rol adı, görünen ad, açıklama, anahtar kümesi), `AppliesTo`, `ValidateDeclaredPermissionSet`,
  `ValidatePermissionDefinitions`, `AdminKeys`, `ViewerKeys`, `RoleKeys`.
- Profil InventoryService'e proje başvurusu almaz; anahtar dizeleri Auth tarafında sabittir ve kaynak paketlerin §14'ünden ve
  manifestlerden ölçülür. İptal belirteci depo sınırına kadar taşınır.
- Var olan kiracı koşucusu Q358 / q10a dosya düzenini izler: Mongo tarafı `Persistence/Seed/Fu32ExistingTenantGrantRunner.cs`
  (statik `RunAsync`, sonuç kaydı), başlangıç tetiği `Infrastructure/Authorization/Fu32ExistingTenantGrantHostedService.cs`
  (`BackgroundService`, kendi kapsamından servis alır). CQRS komutu değildir; HTTP ucu yoktur.

## Frontend File Contract

Yeni ekran, sayfa ya da ön yüz rotası yok. Ön yüz işi sekiz yeni rolün adı ve açıklamasıdır; FU31'in kurduğu üç köprüye giriş
eklenir (Rol izinleri, Kullanıcı rolleri, Roller). Kiracı ekranı olduğu için **7 dil** (en, tr, fr, es, zh, ar, ru). Eşleme:
`Role.Name` = kod (İngilizce PascalCase) → `RoleName_{RoleName}` / `RoleDescription_{RoleName}` (`Resources/SharedResource.{lang}.resx`)
→ köprü sözlüğü. Ekran yalnız `isSystem` rolde sözlüğe bakar. İngilizce dışı değer `en` ile aynı olamaz; çeviri belirsizse teslim durur
ve MOD-0018 sahibinden kurumsal metin istenir. Değerler Authorization Convention "Görünen adlar" tablosundadır (öneri; K-3, K-6).

**Rev 4 ve 4.1'in yerelleştirme etkisi.** DL-0, DL-1'in C-10 satırı, koşucu ve DL-6 yeni rol açmaz ve kullanıcıya görünen yeni metin
anahtarı eklemez: koşucu ve barındırılan servis yalnız günlük satırı yazar (kullanıcı ekranı yok). `crm.account-ship-to.read`'in Rol İzinleri
satır adı (`Perm.Entity.ACCOUNTSHIPTO`) #476 ile yedi dilde vardır (`c3ab2776a`; `grep -c ACCOUNTSHIPTO frontend/Diten.Web/Resources/SharedResource.{en,tr,fr,es,zh,ar,ru}.resx` → her dosyada 1);
`warehouse.layout-view.read`'in satır adı MOD-0178-FU02'nindir. Tek metin değişikliği K-18 (a)'dır (kayıt 14 karar 16):
`WarehouseOperator`'ın yedi dildeki açıklaması bugün "Confirms putaway and pick tasks and packs; does not see the ship-to address."
der (`SharedResource.en.resx:576`, profil `:96`); C-10 ile rol CRM sevk adresini okuyabilir. Yalnız var olan
`RoleDescription_WarehouseOperator` anahtarının yedi değeri değişir; en "Confirms putaway and pick tasks and packs.", öteki altı dil
Repo Scope'taki kesim kuralıyla ve l10n-agent'ın metniyle. Yeni anahtar, yeni dil dosyası yok; yedi dilin hepsi aynı teslimde değişir
(biri eksikse iş bitmemiştir).

## Validation Rules

| Girdi / karar | Zorunlu | Kural | Hata |
|---|---|---|---|
| Çapraz kural | Evet | Satır yalnız sağlayıcı **ve** tüketici kesin listede, rol `IsSystem = true` ve anahtar sağlayıcının etkin kataloğunda iken | Test kırmızı |
| Çapraz kural anahtarı katalogda yok | Evet | Kesişim; hata yok (ör. barkod anahtarları MOD-0182 kodundan önce; `crm.account-ship-to.read` bugün katalogda, AC-6 sağlamlık testi olarak kalır) | Test kırmızı |
| Çapraz satırın silinmesi | Evet | Yalnız `Module` + sağlayıcı kaynaklı **ve** kural kümesindeki satır; önce denetim satırı | Test kırmızı |
| Profil beyanı | Evet | Bilinen kümenin boş olmayan alt kümesi (`Ordinal`); bilinmeyen / büyük harf / joker → ret | Profil mutasyonu yok, hata biriktirilir |
| Profil katalog tanımı | Evet | Silinmemiş; `Scope = Tenant`; `Module = profil kodu` | Aynı |
| Rol kümeleri | Evet | Authorization Convention tablosu ∩ beyan | Test kırmızı |
| Aynı adlı sistem dışı rol | Evet | Atlanır; ad, açıklama, izinler aynen; `role_provisioning_skipped` bir kez; eşitleme fırlatmaz | Test kırmızı |
| Görüntüleyici | Evet | Profilde `read` eylemliler eksi `ViewerAutoGrantExcludedPermissions`; çapraz kural Viewer'a hiçbir şey vermez; DL-0'dan sonra `crm.account-ship-to.read` Viewer'a ne şablonla ne hak eşitlemesiyle gider; dışlama listeleri DL-0'ın tek anahtarı dışında değişmez | Test kırmızı |
| Depo profiline yeni anahtar (DL-6 (a)) | Evet | `warehouse.layout-view.read` `KnownKeys`'te; beyanda yoksa hata yok (kesişim); beyanda varsa Admin, Viewer ve üç rol alır | Test kırmızı |
| Koşucu kipi | Evet | Yok / boş / tanınmayan → Off; `DryRun` → yazma yok; `Apply` → kesin okumalı kiracıda yalnız çapraz kural geçişi (DryRun planıyla aynı satırlar); depo ve öteki profil yolları çağrılmaz | Test kırmızı |
| Koşucu kiracı kümesi | Evet | Silinmemiş sistem Admin rolü olan, `TenantId != Guid.Empty` kiracılar; platform sistem kiracısı dahil ve kimliğine bağlı kural yok | Test kırmızı |
| `WarehouseOperator` açıklaması (K-18 (a)) | Evet | Yedi dilde boş olmayan, kesim kuralına uyan değer; en dışı ≠ en; profil dizesi en değeriyle aynı | Test kırmızı |
| Denetim satırı | Evet | Her rol yaratımı, ekleme ve silme için tam bir yerel satır ve bir iletim; değişiklik yoksa satır yok | Test kırmızı |
| Rol adı ve açıklaması | Evet | Her yeni rol için iki anahtar yedi dosyada boş olmayan değerle; en dışı ≠ en; üç köprüde giriş | Test kırmızı |

## Failure Path to Verify

- **Mükerrer / tekrar oynatma:** aynı eşitleme iki kez ya da aynı içerikli olay **yeni bir EventId ile** ikinci kez → rol, hak ve
  denetim satırları tekil; ikinci koşu sıfır ekleme, sıfır silme. Aynı EventId'nin ikinci teslimi gelen kutusunda `Completed` döner ve
  eşitlemeye hiç ulaşmaz (`EntitlementSyncConsumer.cs:129-135`); tekrar güvenliğini sınamaz (üçüncü tur F-2).
- **Koşucu:** DryRun iki kez → hiçbir koleksiyon değişmez; Apply iki kez → ikincisi sıfır yazma; hak okuması kesin olmayan kiracı
  atlanır ve raporlanır; kip ayarı tanınmazsa Off; depo modülü kesin listede olsa da depo yolu koşmaz (Viewer daraltması, plan
  fazlası silmesi, rol yaratma yok); platform sistem kiracısı kendi hak okumasıyla işlenir.
- **Sıra (DL-6):** Auth `KnownKeys` değişikliği FU02 DL-1'den önce main'de değilse ve FU02 beyanı yeni anahtarı taşırsa depo
  eşitlemesi reddeder (bugünkü FU31 davranışı). Koruma FU31 profil testidir; FU02 DL-1'in PR'ında `auth-app` takımıyla koşar
  (AC-36, Dependencies).
- **Sıra:** CRM önce, depo sonra (ya da tersi) verilir → sonuç aynı (AC-2).
- **Eksik anahtar:** `crm.account-ship-to.read` katalogda yok (ör. #476'dan önceki bir ortam) → yalnız `lookup-validation` yazılır,
  hata yok. Barkod anahtarları katalogda yok → DL-2 kuralı hiçbir şey yazmaz. `warehouse.layout-view.read` beyanda yok → depo
  eşitlemesi bugünkü gibi sürer.
- **Bilinmeyen profil anahtarı** (`cycle-count.counts.delete`, `RECALL.CASES.READ`, `recall.*`) → profil mutasyonu yok, hata.
- **Rol adı çakışması:** kiracıda `CycleCounter` ya da `RecallQualityLead` adlı sistem dışı rol → atlanır, öbür roller kurulur;
  çapraz kural o role hiçbir şey yazmaz.
- **Hak düştü / kapandı / süresi doldu:** sağlayıcı (CRM, barkod, Envanter) düşünce tüketici rollerindeki kural satırları; tüketici
  (depo, geri çağırma) düşünce o rollerdeki profil ve kural satırları kalkar (barkod için K-13 (a), kayıt 09). `Manual` ve `System`
  satırları kalır.
- **Hak belirsiz / ulaşılamaz:** tüketici okumayı kesin değilse ne verir ne geri alır (`EntitlementSyncConsumer.cs:103-108`); değişmez.
- **Kiracılar arası:** A kiracısının eşitlemesi B'nin rol / hak durumunu yaratmaz, silmez, değiştirmez.
- **Yetkisiz aktör:** bu paket uç açmaz; elle bağlama mevcut rol-izin ucunun bugünkü izniyle korunur.
- **Eşzamanlılık:** iki eşitleme aynı kiracıya → benzersiz dizinler + `DuplicateRolePermissionException` "zaten var" + deterministik
  denetim kimliği (FU31 AC-29 deseni).
- **Merkezi günlük erişilemez / yerel yazım başarısız:** FU31 "Yerel kesinlik" davranışı: kurulum sürer, yerel satır kesin; yerel hata
  silmeyi durdurur ve hata biriktirilir.
- **Kiracının kendi rolü** kayıt / dışa aktarma `recall.*` anahtarı taşıyor ama `lookup-validation` taşımıyor → otomatik ekleme yok;
  MOD-0177-FU01 AC-30 sorgusu o rolü "eksik" sayar (AC-26).

## Authorization Convention

- Politika: tüketici uçlarında `[Authorize]` + her eylemde `[HasPermission(...)]` (kaynak paketlerin §14'ü; `.antigravity/rules/security-jwt.md:26`).
  Aktör `tenant_user`. SuperAdmin atlaması yok. Bu paket uç açmaz, `[HasPermission]` eklemez ya da kaldırmaz.
- Biçim PKS-001 (`.antigravity/rules/permission-key-standard.md`): küçük harf, noktalı, en az 3 parça, tek sahip. Ad alanları:
  `cycle-count.*` MOD-0181 (`:103`), `warehouse.*` MOD-0178 (`:105`), `warehouse.barcode.*` MOD-0182 (`:107`), `mdm.*` MDM (`:97`);
  `crm.*` gelecek alanlar satırında (`:109`), `recall.*` §4 tablosunda satırsız (Follow-up). Bu paket anahtar tanımlamaz.
- Joker yok. `ExplicitGrantOnlyPermissions`'a anahtar eklenmez. Görüntüleyici listelerine yalnız DL-0'ın tek anahtarı girer (K-7 (a)).
- Bu paket anahtar tanımlamaz: `warehouse.layout-view.read` MOD-0178-FU02'nin anahtarıdır (PKS-001 `warehouse.*` → MOD-0178);
  DL-6 (a) onu yalnız Auth'un depo profilinde bilinen anahtar yapar.

**Çapraz kural tablosu (`CrossModuleRoleGrantRules`):**

| Kural | Sağlayıcı (kaynak kodu) | Tüketici modül | Rol | Anahtarlar | Dilim |
|---|---|---|---|---|---|
| C-1 | `crm` | `putaway-picking-packing` | `ShippingPlanner` | `crm.account.lookup-validation`, `crm.account-ship-to.read` | DL-1 |
| C-2 | `crm` | `putaway-picking-packing` | `WarehouseSupervisor` | aynı iki anahtar | DL-1 |
| C-3 | `barcode-rfid` | `putaway-picking-packing` | `WarehouseOperator` | `warehouse.barcode.scans.create`, `warehouse.barcode.devices.create` | DL-2 |
| C-4 | `barcode-rfid` | `putaway-picking-packing` | `WarehouseSupervisor` | `devices.read` / `.create` / `.update` / `.activate` / `.deactivate`, `settings.read` / `.configure`, `label-templates.read` / `.create` / `.update` / `.activate` / `.deactivate`, `label-prints.read` / `.create`, `scan-overrides.approve`, `trace.read` / `.export` (hepsi `warehouse.barcode.` önekli; 17) | DL-2 |
| C-5 | `crm` | `recall-readiness` | `RecallQualityLead` | `crm.account.lookup-validation` | DL-4 |
| C-6 | `crm` | `recall-readiness` | `RecallStockOperator` | `crm.account.lookup-validation` | DL-4 |
| C-7 | `crm` | `recall-readiness` | `RecallCustomerService` | `crm.account.lookup-validation` | DL-4 |
| C-8 | `crm` | `recall-readiness` | `RecallQualitySystemAdmin` | `crm.account.lookup-validation` | DL-4 |
| C-9 | `business-partner-master` | `third-party-logistics` (öneri) | TBD (K-2) | `mdm.business-partners.read` | DL-5 |
| C-10 | `crm` | `putaway-picking-packing` | `WarehouseOperator` | `crm.account-ship-to.read` (yalnız; K-17 (a), kayıt 13) | DL-1 |
| C-11 | `inventory-ledger` | `putaway-picking-packing` | `WarehouseSupervisor` | `inventory.locations.read`, `inventory.stock.read` | DL-6 |
| C-12 | `inventory-ledger` | `putaway-picking-packing` | `ShippingPlanner` | aynı iki anahtar | DL-6 |
| C-13 | `inventory-ledger` | `putaway-picking-packing` | `WarehouseOperator` | aynı iki anahtar | DL-6 |

C-3 / C-4 dağılımı kayıt 01 madde 2'nin sözüdür ("okutma ve cihaz kaydı" / "cihaz, ayar, etiket, aşım onayı ve iz") ve MOD-0182
sahibi bunu kayıt 03 T-2 ile uygun buldu; DL-2 bu dağılımla yazılır. `scans.create` ve `scan-events.read`'in `WarehouseSupervisor`'a
da verilmesi bir genişletme sorusudur, DL-2'yi engellemez (K-5, bilgi). `ShippingPlanner` barkod anahtarı almaz.

**DL-2 koşulu iki haktır (K-13 kapandı, (a); kayıt 09 karar 10).** Kayıt 01 madde 2 yalnız "BARCODE-RFID modül hakkı olan
kiracılarda" der; sahip bunu bilerek daralttı: koşul BARCODE-RFID **ve** depo (`putaway-picking-packing`) hakkıdır. Depo hakkı düşünce
C-3 / C-4 satırları da kalkar, roller durur (FU31 davranışı). (DL-1 ve DL-4'ün D-4 kısmında kayıtlar "CRM modül hakkı **da** olan"
der; iki hak şartı oradaki sözle aynıdır.) `RecallManagementViewer` C kuralı almaz (kayıt 02 madde 4).

**C-10 ve C-11…C-13 (kayıt 10, kayıt 13).** C-10 karar 11'in sözüdür: `WarehouseOperator` sevk adresi anahtarını alır. Kayıt 01'in DL-1
kapsamını bu rolle genişletir. MOD-0149 §32.3 "Sevkiyat rolleri iki anahtarı birlikte alır" der (MOD-0149 satır 875); **K-17 kapandı,
(a) (kayıt 13 karar 15):** `WarehouseOperator` `crm.account.lookup-validation` almaz, C-10 yalnız `crm.account-ship-to.read` taşır.
MOD-0149 metnindeki fark MVP-1 sahibine bilgi olarak gider (Follow-up). C-10'u engelleyen K yoktur (K-18 de kapandı, kayıt 14).
C-11…C-13 karar 12'nin sözüdür. Admin ve Viewer iki anahtarı bugün genel döngüden alır (Dependencies); C kuralı onları kapsamaz.

**V-1 — açık CT varsayımı (C-11…C-13'ün iki hak koşulu; rev 4 incelemesi F-8).** Kayıt 10 karar 12 "verilir" der ve koşul söylemez.
Bu paket C-11…C-13'ü öteki çapraz kurallar gibi **iki hakla** koşullar: satır yalnız `inventory-ledger` **ve** `putaway-picking-packing`
kesin okumada varken durur; Envanter hakkı olmayan kiracıda depo rollerine `inventory.*` satırı yazılmaz, Envanter hakkı düşünce
kalkar. Gerekçe: (1) Admin ve Viewer bu iki anahtarı bugün yalnız Envanter hakkıyla alır (`SelectForRole` genel döngüsü, hak listesindeki
modüller); depo rollerinin hak dışı bir modülün anahtarını taşıması, Admin'in bile taşımadığı bir yetki olurdu; (2) satırın kaynağı
`SourceModuleCode = inventory-ledger`'dır ve hak düşünce geri alma bu kaynağa göre çalışır (AC-37); koşulsuz satır, hakkı düşen
kiracıda kalırdı; (3) K-13 (a) (kayıt 09) sahibin aynı soruya verdiği cevaptır. Bu bir daraltma değil, hak modelinin kuralıdır; ama
kayıttaki söz koşulsuz olduğu için açık varsayım olarak yazıldı. Rev 4.2'ye verilecek «onayla» sözü V-1'i de kapsar; sahip
"koşulsuz" derse C-11…C-13 ve AC-37 revizyonla değişir. Ayrı bir K açılmadı.

**Görüntüleyici (ölçüm ve DL-0):** CRM, barkod ve Envanter modülleri genel döngüden geçer: Admin modülün bütün anahtarlarını, Viewer
`read` eylemlilerini alır (`SelectForRole` `:663-673@576552baa`). Barkodda Viewer altı okuma anahtarını alır, yazma anahtarlarını ve
`trace.export`'u almaz (kayıt 03 T-1). `crm.account.lookup-validation` eylemi `lookup-validation` olduğu için Viewer'a gitmez.
`crm.account-ship-to.read` eylemi `read` olduğu için, bugünkü kodla (#476 main'de) iki yoldan Görüntüleyici'ye gider: varsayılan
şablon (`DefaultRolePermissionTemplate.cs:223-229@576552baa`, anahtar `EntitlementOnlyViewerPermissions`'ta değil) ve CRM hakkı
eşitlemesi (`SelectForRole` `:667-671@576552baa`). Bu, MOD-0149'un sözüyle çelişir (anahtarı yalnız sevkiyat kullanıcısı alır,
MOD-0149 satır 388; CRM Viewer almaz, MOD-0149 K-19 satır 951). **K-7 kapandı, (a)** (kayıt 10: MVP-1 sahibinin yanıtı "Viewer almıyor";
MOD-0018 sahibinin aktarılan karar 11 sözü "Viewer almaz, çünkü adres kişisel veridir"): anahtar iki Viewer dışlama listesine girer
(DL-0, FU31 Q-10a deseni). DL-1'in ship-to kısmı (C-1, C-2, C-10) artık K-7'yi beklemez. `warehouse.layout-view.read`,
`inventory.locations.read` ve `inventory.stock.read` Viewer'a gider (kayıt 10 karar 12; dışlama listelerine girmez).

**FU31 sözüyle gerilim (bilgi).** FU31, `WarehouseOperator`'a sevkiyat okumasını (`warehouse.outbound-shipments.read`) sevk adresi
kişisel veri taşıdığı için vermedi (Q-10a; rol açıklaması "does not see the ship-to address"). Karar 11 aynı role CRM sevk adresi
okumasını verir. Bu sahibin kararıdır; açıklama metni K-18 (a) ile (kayıt 14) yedi dilde düzeltilir.

**Sayım rolleri — `cycle-count.*`, bugün 16 (`CycleCountPermissions.cs:12-57`):**

| Anahtar | Admin | Viewer | `CycleCounter` | `CycleCountSupervisor` | `CycleCountApprover` |
|---|---|---|---|---|---|
| `counts.read` | ✓ | ✓ | ✓ | ✓ | |
| `counts.create` / `.update` / `.bulk-delete` / `.cancel` | ✓ | | | ✓ | |
| `counts.record` | ✓ | | ✓ | ✓ | |
| `variances.read` | ✓ | ✓ | | ✓ | ✓ |
| `variances.recount` | ✓ | | | ✓ | ✓ |
| `variances.approve` / `.reject` / `.post` / `.resolve` | ✓ | | | | ✓ |
| `settings.read` | ✓ | ✓ | | | ✓ |
| `settings.configure` | ✓ | | | | ✓ |
| `evidence.read` | ✓ | ✓ | | | ✓ |
| `evidence.export` | ✓ | | | | ✓ |
| **Sayı** | **16** | **4** | **2** | **8** | **10** |

Kaynak: kayıt 02 madde 3 = MOD-0181 §14 (satır 1007-1009). `CycleCounter` `variances.read` almaz: kör sayım kuralı (MOD-0181 satır 484-486).
**İki çelişki, K-3'e (MOD-0181 sahibi):** (1) Viewer varsayılan okuma kuralıyla `cycle-count.variances.read` alır (şablon ve hak
eşitlemesi); kör sayımda beklenen ve fark alanlarını yalnız bu anahtar açar (MOD-0181 satır 484-486), yani Viewer üyesi kör sayımı
atlayabilir. (2) `cycle-count.variances.resolve` kayıt 02'ye göre `CycleCountApprover`'a gider (`variances.*`), oysa MOD-0181 satır 1002
"yalnız sorumlu" der. Tablo kayıt 02'yi izler; iki nokta K-3 cevabıyla birlikte kesinleşir.

**Geri çağırma rolleri — `recall.*`, bugün 22 (`RecallPermissions.cs:56-61`); kaynak MOD-0177 §14.3 (satır 1004-1011):**

| Rol (kod, öneri) | MOD-0177 adı | Anahtarlar | Sayı | + C kuralı (CRM hakkıyla) |
|---|---|---|---|---|
| `RecallQualityLead` | Kalite (QA) · geri çağırma sorumlusu | dashboard.read, trace.run, trace.export, cases.read / create / update / approve / cancel / close, effectiveness.complete, quarantine-requests.create, notifications.create, consumptions.create, drills.read, drills.run, evidence.export, settings.read | 17 | C-5 |
| `RecallStockOperator` | Depo / stok operatörü | dashboard.read, cases.read, segregations.confirm, returns.link, lots.status.read | 5 | C-6 |
| `RecallCustomerService` | Ticari / müşteri hizmetleri | dashboard.read, cases.read, notifications.create, consumptions.create | 4 | C-7 |
| `RecallQualitySystemAdmin` | Kalite sistem yöneticisi | dashboard.read, trace.run, cases.read, drills.read / manage / run, evidence.export, settings.read / manage | 9 | C-8 |
| `RecallManagementViewer` | Yönetim · salt-okunur | dashboard.read, cases.read | 2 | yok |

Admin 22; Viewer 5 (`dashboard.read`, `cases.read`, `drills.read`, `settings.read`, `lots.status.read`). C-5…C-8'in dört rolü
MOD-0177-FU01 AC-30'un saydığı kayıt / dışa aktarma anahtarlarından (`notifications.create`, `consumptions.create`, `returns.link`,
`evidence.export`, `trace.export`) en az birini taşır; `RecallManagementViewer` hiçbirini taşımaz.

**Görünen adlar — 8 rol × 7 dil (`RoleName_{RoleName}`; öneri, K-3 / K-6):**

| Kod | en | tr | fr | es | zh | ar | ru |
|---|---|---|---|---|---|---|---|
| `CycleCounter` | Cycle Counter | Sayım Personeli | Agent d'inventaire | Contador de inventario | 盘点员 | موظف الجرد | Сотрудник инвентаризации |
| `CycleCountSupervisor` | Cycle Count Supervisor | Sayım Sorumlusu | Responsable d'inventaire | Supervisor de inventario | 盘点主管 | مشرف الجرد | Руководитель инвентаризации |
| `CycleCountApprover` | Cycle Count Approver | Sayım Onaylayıcısı | Approbateur d'inventaire | Aprobador de inventario | 盘点审批人 | معتمد الجرد | Утверждающий инвентаризацию |
| `RecallQualityLead` | Recall Quality Lead | Kalite · Geri Çağırma Sorumlusu | Responsable qualité des rappels | Responsable de calidad de retiradas | 质量召回负责人 | مسؤول الجودة للاستدعاء | Ответственный по качеству за отзыв |
| `RecallStockOperator` | Recall Stock Operator | Depo / Stok Operatörü (Geri Çağırma) | Opérateur de stock (rappels) | Operario de stock (retiradas) | 库存操作员（召回） | مشغل المخزون (الاستدعاء) | Оператор склада (отзыв) |
| `RecallCustomerService` | Recall Customer Service | Ticari / Müşteri Hizmetleri (Geri Çağırma) | Service client (rappels) | Atención al cliente (retiradas) | 客户服务（召回） | خدمة العملاء (الاستدعاء) | Обслуживание клиентов (отзыв) |
| `RecallQualitySystemAdmin` | Recall Quality System Administrator | Kalite Sistem Yöneticisi (Geri Çağırma) | Administrateur du système qualité (rappels) | Administrador del sistema de calidad (retiradas) | 质量体系管理员（召回） | مدير نظام الجودة (الاستدعاء) | Администратор системы качества (отзыв) |
| `RecallManagementViewer` | Recall Management (Read-only) | Yönetim · Salt Okunur (Geri Çağırma) | Direction (lecture seule, rappels) | Dirección (solo lectura, retiradas) | 管理层（只读，召回） | الإدارة (للقراءة فقط، الاستدعاء) | Руководство (только чтение, отзыв) |

**Açıklamalar (`RoleDescription_{RoleName}`):** en değeri profilde saklı `Description`'dır. Bu taslakta en ve tr yazıldı; fr, es, zh,
ar, ru değerleri K-6 teyidiyle pakete girer ve ondan önce DL-3 / DL-4 kodu başlamaz.

| Kod | en | tr |
|---|---|---|
| `CycleCounter` | Enters counted quantities and submits counts; does not see expected quantities or variances. | Sayılan miktarı girer ve sayımı gönderir; beklenen miktarı ve farkı görmez. |
| `CycleCountSupervisor` | Plans, assigns, releases and cancels counts, records counts and requests recounts. | Sayımları planlar, atar, başlatır ve iptal eder; sayım girer ve yeniden sayım ister. |
| `CycleCountApprover` | Approves or rejects count variances, resolves corrections, manages count settings and evidence. | Sayım farklarını onaylar ya da reddeder, düzeltmeleri uzlaştırır, sayım ayarlarını ve kanıt paketini yönetir. |
| `RecallQualityLead` | Runs traces, opens and manages recall cases through approval and closure, records notifications and exports evidence. | İz çalıştırır, geri çağırma vakasını açar, onaya ve kapanışa götürür, bildirim kaydeder, kanıt dışa aktarır. |
| `RecallStockOperator` | Confirms physical segregation, links customer returns and reads lot recall status. | Fiziksel ayırmayı onaylar, müşteri iadesini bağlar, lotun geri çağırma durumunu okur. |
| `RecallCustomerService` | Records customer notifications and consumption declarations on recall cases. | Geri çağırma vakasına müşteri bildirimi ve tüketim beyanı kaydeder. |
| `RecallQualitySystemAdmin` | Manages recall drills and settings, runs traces and exports evidence. | Geri çağırma tatbikatlarını ve ayarlarını yönetir, iz çalıştırır, kanıt dışa aktarır. |
| `RecallManagementViewer` | Reads the recall dashboard and cases. | Geri çağırma panosunu ve vakalarını okur. |

## Gateway / API Routing Decision

Karar: Gateway değişikliği **gereksiz**. Bu paket uç ya da yöntem eklemez; rol adı / açıklaması işi mevcut `GET /api/roles`
yanıtındaki `name` kodunu kullanır. Kaynak modüllerin rotaları kendi `integration-agent` görevleridir. `ocelot.json`'a bu paket yazmaz.
Portlar AGENTS.md §3'tendir: Auth 5056, Inventory 5067, Gateway 5000.

## Acceptance Criteria

Ürün davranışı maddelerinin sabotajı **üretim kodunda** yapılır ve teslim kaydında "boz, kırmızı, geri koy, yeşil" biçiminde gösterilir (kural 10); bu testler üretim kodunu çağırır: `EntitlementPermissionSyncService`, `CrossModuleRoleGrantRules`, yeni profiller, `EntitlementSyncConsumer`. Beklenen kümeler yalnız bu paketin Authorization Convention tablolarından gelir. Kod kapısı ve kapsam sınırı maddeleri bunun istisnasıdır: süreç denetimidir, üretim kodunu değil onay aracını ve dal farkını ölçer; sabotajları da süreç düzeyindedir.

- [ ] AC-1 (zorunlu) — DL-1 C-1 / C-2: `putaway-picking-packing` ve `crm` kesin listede, katalogda `crm.account.lookup-validation` ve `crm.account-ship-to.read` varken `SyncTenantModulesWithKeysAsync` koşar → `ShippingPlanner` ve `WarehouseSupervisor` iki anahtarı `GrantSource = Module`, `SourceModuleCode = crm` ile alır; `WarehouseOperator` ve Viewer `crm.account.lookup-validation`'ı almaz (K-17 (a), kayıt 13); C-10 ayrı maddedir (AC-32); FU31 depo kümeleri değişmez: HEAD'deki beyanla Admin 23, Viewer 7, `WarehouseSupervisor` 23, `ShippingPlanner` 9, `WarehouseOperator` 7 (beyan `WarehousePermissions.Implemented` = S1 9 + Dl4 2 + Dl5 9 + Dl7 3 = 23, `WarehousePermissions.cs:65-91`; manifest 23 ayrı anahtar; Admin / Viewer / rol kümeleri `PutawayPickingPackingEntitlementGrantProfile.cs:77-103`, `:183-202@576552baa`; Viewer = 8 okuma eksi `warehouse.outbound-shipments.read`). Sabotaj: `SyncTenantModulesWithKeysAsync` sonundaki `ReconcileCrossModuleGrantsAsync` çağrısı kaldırılınca iki rol anahtarı almaz ve test kırmızıya döner.
- [ ] AC-2 (zorunlu) — Sıra bağımsızlığı: (i) liste `[crm, putaway-picking-packing]` ve `[putaway-picking-packing, crm]` sırasıyla; (ii) yalnız depo `Grant` olayı, kesin okuması `crm`'yi de listelerken `EntitlementSyncConsumer` ile; (iii) yalnız CRM `Grant` olayı, roller önceden kurulmuşken → üç yolda da AC-1 sonucu birebir aynıdır. Sabotaj: tüketicinin `Grant` dalındaki çapraz geçiş çağrısı kaldırılınca (ii) kırmızıya döner.
- [ ] AC-3 (zorunlu) — Koşul: (i) `crm` listede yok → depo rollerinde `crm` satırı yok; (ii) depo listede yok (roller yok) → CRM eşitlemesinden sonra kiracının rol sayısı önce / sonra eşit, hiçbir depo rolü yaratılmaz; (iii) okuma kesin değil → hiçbir yazma yok. Sabotaj: çapraz geçişte eksik rol `CreateSystemRoleIfMissingAsync` ile yaratılınca (ii) kırmızıya döner.
- [ ] AC-4 (zorunlu) — Geri alma: (i) CRM hakkı düşer (`RevokeModuleAsync("crm")` ve bayat geçiş) → iki roldeki `crm` satırları kalkar, Admin / Viewer `crm` satırları bugünkü gibi kalkar, depo satırları kalır; (ii) depo hakkı düşer, CRM kalır → iki roldeki `crm` kural satırları da kalkar, Admin'in `crm` satırları kalır; (iii) hak geri gelince tablo aynen geri gelir. Sabotaj: genel `RevokeModuleAsync` dalı çapraz kurallar için genişletilmeyince (bugünkü `:468-495@576552baa`) (i) kırmızıya döner.
- [ ] AC-5 (zorunlu) — Korunan satırlar ve roller: `ShippingPlanner`'da aynı anahtar `Manual` iken eşitleme iki kez koşar → satır aynı kimlik ve kaynakla durur; aynı adlı sistem dışı `ShippingPlanner` varken ona hiçbir `crm` satırı yazılmaz, adı / açıklaması / izin kümesi aynen kalır; kural dışı bir `crm` anahtarı (ör. `crm.account.read`) `Module` + `crm` ile `WarehouseSupervisor`'da elle konmuşsa geri almada silinmez. Sabotaj: çapraz geçişten `IsSystem` denetimi kaldırılınca sistem dışı role satır yazılır ve test kırmızıya döner.
- [ ] AC-6 (zorunlu) — Kısmi katalog: `crm.account-ship-to.read` katalogda yokken eşitleme hata vermez ve iki rol yalnız `crm.account.lookup-validation`'ı alır; anahtar kataloğa girince sonraki eşitleme ikincisini ekler. Sabotaj: kural kümesinin tamamı katalogda aranıp yoksa fırlatılınca eşitleme hata verir ve test kırmızıya döner.
- [ ] AC-7 (zorunlu) — Denetim (FU31 "Yerel kesinlik" ile aynı): her çapraz ekleme için ekleme sonrası tam bir yerel `role_permission_granted`, her silme için silmeden önce tam bir `role_permission_revoked`; kimlik `fu32-x-` önekli deterministik; her yeni yerel satır için sahte forwarder tam bir kez; tekrar koşuda yeni satır ve iletim yok; yerel yazım hatasında silme yapılmaz ve hata biriktirilir. Sabotaj: kimlik her çağrıda yeni `Guid` yapılınca tekrar koşuda ikinci satır oluşur ve test kırmızıya döner; silme sırası "önce silme" yapılınca çökme kancası testinde kayıtsız silme kalır ve test kırmızıya döner.
- [ ] AC-8 (zorunlu) — Kiracı yalıtımı (gerçek Mongo): A kiracısının eşitlemesi B'de aynı adlı rollerin ve satırların hiçbirini yaratmaz, silmez, değiştirmez; A'nın bütün yeni satırlarının `TenantId`'si A'dır. Sabotaj: çapraz geçişte `RolePermission.ModuleGrant(…, tenantId, …)` kiracısı `PlatformSystemTenant.Id` yapılınca test kırmızıya döner.
- [ ] AC-9 (zorunlu) — Gerçek Mongo testi (`diten_auth_fu32_itest`; ayrı sahipli loopback Mongo, uygulama portu 27017 yasak): AC-1 sayıları, tekrar oynatma, AC-4 geri al / geri yükle, AC-8 yalıtım ve sıfır otomatik `userRoles`; sahte ya da bellek içi depo bu maddeyi kapatmaz, test atlanmaz. Sabotaj: kural tablosundan C-2 çıkarılınca gerçek Mongo'da `WarehouseSupervisor` anahtarı almaz ve test kırmızıya döner.
- [ ] AC-10 (zorunlu) — Kullanıcı ataması yok ve kapalı envanter: (i) yazıcı envanterinde `EntitlementPermissionSyncService.cs`, `CrossModuleRoleGrantRules.cs` ve yeni profil dosyaları için `UserRole` / `IUserRoleRepository` satırı yoktur; (ii) yeni kural ve profil dosyalarında yetki yazıcısı çağrısı sıfırdır; (iii) eşitleme dosyasının satırları kod anında ölçülen sayıyla ve gerekçe yorumuyla güncellenmiştir; (iv) envanterin fiil listesi (`:293`) `Reconcile`'ı sayar ve koşucunun `ReconcileCrossModuleGrantsAsync` çağrısı ayrı sabitte, gerekçe yorumuyla bir satırdır (rev 4 incelemesi F-5). Sabotaj: eşitleme servisine `IUserRoleRepository` eklenip bir `AssignAsync` çağrısı konunca (i) ve `ClosedWriterInventory_WhenAuthorityMutationCallChanges_RequiresPackCorrection` kırmızıya döner; koşucuya ikinci bir `ReconcileCrossModuleGrantsAsync` çağrısı eklenince (iv) kırmızıya döner (fiil listesinden `Reconcile` çıkarılırsa aynı test sabitteki satırı bulamaz ve kırmızı kalır).
- [ ] AC-11 (zorunlu) — Gerileme: FU31 testleri (`PutawayPickingPackingEntitlementGrantProfileTests`, `PutawayPickingPackingPermissionOnboardingMongoTests`, FU31 AC-27 testi), FU20 / FU22 / BL-592 profil testleri, `EntitlementSyncConsumerTests`, `DefaultRolePermissionTemplateTests` (Görüntüleyici listeleri DL-0'dan sonra 44 / 2, başka öğe değişmez) ve `Bootstrap_WhenOperationalPathExists_LeavesNormalPersistenceRegistrationUnchangedAndAvoidsNormalHost` yeşil; yalnız Repo Scope'ta adı geçen iddialar değişir (DL-0: iki kesin liste iddiası; DL-6: depo profilinin sayı iddiaları), öteki FU31 testleri değişmeden yeşil; gerçek sayılar teslim kaydında. Sabotaj: `SelectForRole` Viewer dalından `ViewerAutoGrantExcludedPermissions` dışlaması kaldırılınca FU31 testi kırmızıya döner (bu paketin dokunduğu dosyada koruma sürer).
- [ ] AC-12 (zorunlu) — Kod kapısı: kod bu paket `approved` ya da `ready-for-dev` olduktan ve CT-APR-01 onay satırı main'e girdikten sonra yazılır; teslim kaydı `python3 scripts/pack_approval.py check <paket>` çıktısını (çıkış 0) ve paket sha256'sını taşır. Sabotaj: paketin bir boşlukla değiştirilmiş kopyasında `check` çıkış 0 vermez; bu ret çıktısı da kayda yazılır.
- [ ] AC-13 (zorunlu) — Kapsam sınırı: her dilimin dosya listesi o dilimin Repo Scope listesinin alt kümesidir (`git diff --name-only <taban>..HEAD` teslim kaydında); `services/Diten.InventoryService/**`, `services/Diten.Platform/**`, `gateway/**`, `DefaultRolePermissionTemplate.cs` (DL-0'ın iki liste satırı ve yorumu dışında), `RoleAuditEvents.cs`, `Persistence/DependencyInjection.cs`, `Infrastructure/DependencyInjection.cs` (DL-1'in tek `AddHostedService` satırı dışında; `git diff -U0` teslim kaydında), FU31 DL-2 koşucu dosyaları, `appsettings*` ve token üretimi değişmez. Sabotaj: listede olmayan bir dosya eklenmiş dalda karşılaştırma farkı gösterir ve teslim kabul edilmez.
- [ ] AC-14 (zorunlu) — DL-2 C-3 / C-4: `barcode-rfid` ve `putaway-picking-packing` kesin listede, katalogda MOD-0182 §14'ün 19 `warehouse.barcode.*` anahtarı varken → `WarehouseOperator` tam `scans.create` ve `devices.create`'i (2), `WarehouseSupervisor` C-4'ün 17 anahtarını (K-5 cevabıyla değişirse tablo ve test birlikte), `ShippingPlanner` hiçbirini almaz; Admin 19, Viewer altı okuma anahtarını alır ve yazma anahtarlarını ve `trace.export`'u almaz (kayıt 03 T-1, T-2). Sabotaj: C-3 kümesine `warehouse.barcode.trace.export` eklenince test kırmızıya döner.
- [ ] AC-15 (zorunlu) — DL-2 koşul ve geri alma: `barcode-rfid` listede yok → depo rollerinde barkod satırı yok; barkod hakkı düşer → iki roldeki `barcode-rfid` satırları kalkar, depo ve `crm` satırları kalır; depo hakkı düşer, barkod hakkı sürer → barkod kural satırları da kalkar, roller durur (K-13 (a), kayıt 09 karar 10). Sabotaj: `RevokeModuleAsync` kural genişletmesi yalnız `crm` sağlayıcısına sınırlanınca barkod satırları kalır ve test kırmızıya döner.
- [ ] AC-16 (zorunlu) — DL-3 FU31 koruması, K-14 hangi seçenekle kapanırsa: FU31 depo davranışı bit bit aynıdır: FU31 testlerinin tamamı değişmeden yeşil, depo denetim kimlikleri `fu31-` önekiyle aynı (`PutawayPickingPackingAuditIds` sabit vektör testi), Viewer daraltma adımı yalnız depo profilinde koşar; seçenek (b)'de ayrıca `git diff --name-only <taban>..HEAD` FU31 profil dosyasını içermez ve eşitleme dosyasındaki depo yöntemlerinin gövdeleri tabanla aynıdır (teslim kaydında yöntem başına özet). Sabotaj: depo profilinin denetim öneki `fu32-` yapılınca FU31 Mongo testi ve sabit vektör testi kırmızıya döner.
- [ ] AC-17 (zorunlu) — DL-3 küme eşitliği: `cycle-counting` kesin listedeyken eşitleme sonrası Admin 16, Viewer 4, `CycleCounter` 2, `CycleCountSupervisor` 8, `CycleCountApprover` 10 anahtarla Authorization Convention tablosuna birebir eşittir; `CycleCounter` `cycle-count.variances.read` almaz; otomatik `UserRole` satırı sıfırdır. Sabotaj: `CycleCounter` kümesine `cycle-count.variances.read` eklenince test kırmızıya döner.
- [ ] AC-18 (zorunlu) — DL-3 koşul, atlama, geri alma ve beyan kuralı: (i) hak listesinde `cycle-counting` olmayan kiracıda üç rol oluşmaz; (ii) aynı adlı sistem dışı `CycleCountApprover` atlanır, öbür iki rol kurulur, `role_provisioning_skipped` bir kez yazılır, eşitleme fırlatmaz; (iii) hak düşünce profil satırları kalkar, roller durur; (iv) bilinmeyen `cycle-count.counts.delete` → profil mutasyonu yok, hata; yalnız DL-1 anahtarlarının beyanı → hata yok, kesişim; (v) hakkı olmayan, rolleri de olmayan kiracı için `RevokeModuleAsync("cycle-counting")` ve bayat geri alma geçişi koşar → rol sayısı önce / sonra eşit. Sabotaj: geri alma yolunda `createMissing: true` verilince (v)'deki kiracıda roller oluşur ve test kırmızıya döner.
- [ ] AC-19 (zorunlu) — DL-3 denetim ve kopya (gerçek Mongo, `diten_auth_fu32_itest`): ilk eşitlemede üç `role_created` ve her eklenen izin için bir `role_permission_granted` (`fu32-cc-` önekli deterministik kimlik), ilk geçişte genel döngüyle yazılmış eski Admin / Viewer satırları için bir kez `recordedLate` kaydı; ikinci koşu ve bariyerli eşzamanlı koşu `roles`, `rolePermissions`, `authAuditLogs` sayılarını değiştirmez. Sabotaj: `role_created` kimliği rol kimliği yerine yeni `Guid` yapılınca eşzamanlı koşuda iki satır yazılır ve test kırmızıya döner.
- [ ] AC-20 (zorunlu) — DL-3 rol adı ve açıklaması, 7 dil: guard testi beklenen rol kümesini sayım profilinin kaynak dosyasından okur ve her rol için `RoleName_` ve `RoleDescription_` anahtarlarının yedi `SharedResource.{lang}.resx` dosyasında boş olmayan değerle bulunduğunu, en dışı değerin en'den farklı olduğunu, üç köprüde (açıklama için iki köprüde) giriş olduğunu iddia eder. Sabotaj: bir satır `SharedResource.ar.resx`'ten silinince ya da profile kaynaksız yeni bir rol eklenince test kırmızıya döner.
- [ ] AC-21 (zorunlu) — DL-4 küme eşitliği: `recall-readiness` kesin listedeyken Admin 22, Viewer 5, `RecallQualityLead` 17, `RecallStockOperator` 5, `RecallCustomerService` 4, `RecallQualitySystemAdmin` 9, `RecallManagementViewer` 2 anahtarla tabloya birebir eşittir; `recall.cases.approve` ve `recall.cases.close` beş rol arasında yalnız `RecallQualityLead`'dedir. Sabotaj: `RecallManagementViewer` kümesine `recall.cases.update` eklenince test kırmızıya döner.
- [ ] AC-22 (zorunlu) — DL-4 D-4 (C-5…C-8): `recall-readiness` ve `crm` kesin listede → dört rol `crm.account.lookup-validation`'ı `Module` + `crm` ile alır, `RecallManagementViewer` almaz; kiracının kendi tanımladığı ve `recall.notifications.create` taşıyan sistem dışı role hiçbir şey eklenmez; `crm` listede yoksa dört rolde `crm` satırı yoktur; CRM ya da geri çağırma hakkı düşünce kural satırları kalkar. Sabotaj: kural tablosuna `RecallManagementViewer` eklenince test kırmızıya döner.
- [ ] AC-23 (zorunlu) — DL-4 koşul, atlama, denetim: AC-18 (i)–(v) ve AC-19 ölçümleri geri çağırma profili için (`fu32-rr-` önekli kimlik; bilinmeyen anahtar örneği `recall.cases.delete`); ayrıca bilinmeyen modül kodu vakası: katalogda `recall.*` önekli anahtar bildiren `recall` ve `recall-readiness-v2` kodları eşitlenir → geri çağırma profili tetiklenmez, beş rol oluşmaz, modül genel Admin / Viewer döngüsünden geçer. Sabotaj: geri çağırma profilinin `AppliesTo`'su önek eşlemesine (`recall`) çevrilince bilinmeyen modül kodu profili tetikler ve test kırmızıya döner.
- [ ] AC-24 (zorunlu) — DL-4 rol adı ve açıklaması, 7 dil: AC-20 ölçümleri geri çağırma profilinin beş rolü için. Sabotaj: `RoleDescription_RecallQualityLead` `SharedResource.zh.resx`'te en değeriyle aynı yapılınca test kırmızıya döner.
- [ ] AC-25 (zorunlu) — DL-4 var olan kiracılar, K-1 cevabına göre: cevap "evet" ise `recall-readiness` hakkı FU32'den önce açılmış bir kiracıda sonraki kesin `Reconcile` olayı beş rolü kurar (gerçek Mongo); aynı içerikli ikinci `Reconcile` olayı **yeni bir EventId ile** işlenir ve `roles`, `rolePermissions`, `authAuditLogs` sayılarını değiştirmez (aynı EventId gelen kutusunda `Completed` döner, `EntitlementSyncConsumer.cs:129-135`, eşitlemeye ulaşmaz; üçüncü tur F-2); koşucunun geri çağırma profil dalı ve onun kabul maddesi rev 5'te K-14 ile yazılır (Runtime Constraints "Profil dilimleri ve koşucu"). Cevap "hayır" ise bu madde, ilgili tasarım ve koşucunun geri çağırma kapsamı paket revizyonuyla yeniden yazılır, DL-4 o revizyondan önce kodlanmaz. Sabotaj ("evet" için; yer `SyncTenantModulesWithKeysAsync` döngüsü, `EntitlementPermissionSyncService.cs:575-593`): döngüde `recall-readiness` modülü atlanınca var olan kiracıda roller oluşmaz ve test kırmızıya döner.
- [ ] AC-26 (zorunlu) — DL-4 MOD-0177-FU01 AC-30 uyumu: DL-4 teslim kaydı, MOD-0177-FU01 AC-30 kontrolünün Auth rol-izin verisi üzerindeki salt okuma sorgusunu (kiracı süzgeçli, `IsDeleted = false`, kayıt ve dışa aktarma anahtarlarını ayrı sayan) verir; gerçek Mongo testi aynı sorguyu koşar: FU32 rolleri ve CRM hakkı olan kiracıda sonuç 0, `recall.notifications.create` taşıyan ama `crm.account.lookup-validation` taşımayan kiracı rolünde sonuç 1 ve rol adı listede. Sabotaj: C-6 kuralı tablodan çıkarılınca sorgu `RecallStockOperator`'ı eksik sayar ve test kırmızıya döner.
- [ ] AC-27 (zorunlu) — DL-5 (K-2 cevabından sonra): `business-partner-master` ve tüketici modülü kesin listede iken MOD-0179 sahibinin adlandırdığı rol `mdm.business-partners.read`'i `Module` + `business-partner-master` ile alır; iki haktan biri düşünce satır kalkar; Viewer ve Admin genel döngü davranışını korur (MOD-0049-FU01 A-3). Sabotaj: C-9'un tüketici koşulu kaldırılınca tüketici hakkı olmayan kiracıda satır yazılır ve test kırmızıya döner.
- [ ] AC-28 (zorunlu) — DL-1 var olan kiracı (kayıt 01; MOD-0178-FU01 Q-5) (gerçek Mongo): FU32'den önceki duruma kurulmuş kiracı — `putaway-picking-packing` ve `crm` hakları, FU31 depo rolleri ve depo satırları, Admin / Viewer'da `crm` satırları var, depo rollerinde hiç `crm` satırı yok — için `EntitlementSyncConsumer` bir `TenantSubscriptionChangedV1` (`Reconcile`) olayını kesin okumayla işler → `ShippingPlanner` ve `WarehouseSupervisor` C-1 / C-2 satırlarını, `WarehouseOperator` C-10 satırını alır, rol sayısı değişmez; aynı içerikli ikinci `Reconcile` olayı **yeni bir EventId ile** işlenir ve sıfır yazma yapar (aynı EventId gelen kutusunda `Completed` döner, `EntitlementSyncConsumer.cs:129-135`, eşitlemeye ulaşmaz ve tekrar güvenliğini sınamaz; üçüncü tur F-2); aynı fikstürde bir `Grant` olayı (`TenantEntitlementEnabledV1`, `crm`) da aynı sonucu verir. Ortamdaki tetikleyici koşucudur (K-12 (c); AC-33, AC-34); bu madde olay yolunu ölçer. Sabotaj: `SyncTenantModulesWithKeysAsync` sonundaki çapraz geçiş yalnız yeni yaratılan rollere uygulanınca (var olan rol atlanınca) eski kiracıda satır yazılmaz ve test kırmızıya döner.
- [ ] AC-29 (zorunlu) — DL-3 var olan kiracılar, K-4 cevabına göre: cevap (a) ise `cycle-counting` hakkı FU32'den önce açılmış bir kiracıda sonraki kesin `Reconcile` olayı üç sayım rolünü kurar (gerçek Mongo); aynı içerikli ikinci `Reconcile` olayı **yeni bir EventId ile** işlenir ve sıfır yazma yapar (aynı EventId `EntitlementSyncConsumer.cs:129-135`'te `Completed` döner ve eşitlemeye ulaşmaz; üçüncü tur F-2). Cevap (b) ise bu madde, ilgili tasarım ve koşucunun sayım kapsamı paket revizyonuyla yeniden yazılır, DL-3 o revizyondan önce kodlanmaz. Ortamdaki tetikleyici koşucunun sayım profil dalıdır (K-12 (c); dal rev 5'te K-14 ile yazılır); bu madde olay yolunu ölçer. Sabotaj ((a) için; yer `SyncTenantModulesWithKeysAsync` döngüsü, `EntitlementPermissionSyncService.cs:575-593`): döngüde `cycle-counting` modülü atlanınca var olan kiracıda roller oluşmaz ve test kırmızıya döner.
- [ ] AC-30 (zorunlu) — DL-0 Görüntüleyici dışlaması (K-7 (a)): (i) katalogda `crm.account-ship-to.read` (Module `crm`, Scope Tenant, eylem `read`) varken `DefaultRolePermissionTemplate.SelectFor(Viewer, katalog)` anahtarı içermez, `SelectFor(Admin, katalog)` bugünkü gibi içermez (Admin şablonu `AdminModules` `:66` ile sınırlı); (ii) `crm` kesin listedeyken `GrantModuleWithKeysAsync` / `SyncTenantModulesWithKeysAsync` sonrası Viewer'da `crm.account-ship-to.read` satırı yoktur, Admin'de `Module` + `crm` satırı vardır, Viewer öteki `crm.*.read` anahtarlarını bugünkü gibi alır; (iii) `EntitlementOnlyViewerPermissions` 44 öğedir ve iki anahtarı içerir, `ViewerAutoGrantExcludedPermissions` tam olarak `{warehouse.outbound-shipments.read, crm.account-ship-to.read}`'dir; `SelectFor` gövdesi hâlâ yalnız `EntitlementOnlyViewerPermissions`'ı adlandırır (FU31 testi `DefaultRolePermissionTemplateTests.cs:373-389`). Sabotaj (üretim kodunda, ikisi ayrı ayrı): anahtar `EntitlementOnlyViewerPermissions`'tan çıkarılınca (i) kırmızıya döner; `ViewerAutoGrantExcludedPermissions`'tan çıkarılınca (ii) kırmızıya döner. İki ret çıktısı ve geri koyunca yeşil teslim kaydında.
- [ ] AC-31 (zorunlu) — DL-0 sınırı ve sırası: DL-0'ın dosya listesi tam olarak Repo Scope DL-0'ın üç dosyasıdır (`git diff --name-only`; koşucu, C satırı ve profil dosyası yok); DL-0 kendi PR'ındadır, başka bir K ya da dilim kapısını beklemez (kod kapısı AC-12 dışında) ve FU32'nin öteki dilimlerinden önce main'e girer (kayıt 11 karar 13, kayıt 15); teslim kaydı DL-0'ın main'e giriş commit'ini yazar ve bunu #476 yayınını yapan MVP-1 sahibine iletilmek üzere CT · Destek'e bildirir; bildirim canlı kapıyı da yazar: DL-0'ı içeren Auth sürümü bir ortamda çalışmadan `crm.account-ship-to.read` taşıyan Platform sürümü (main'den yapılan bütün Platform yayınları) o ortama çıkmaz; ikisi aynı anda ya da Auth önce (kayıt 15 karar 17). DL-0 var olan Viewer satırlarını silmez (K-15): `rolePermissions`'ta silme çağrısı ya da `IsDeleted` güncellemesi yoktur. Sabotaj: DL-0 dalına `EntitlementPermissionSyncService.cs`'te bir satır eklenince ad listesi karşılaştırması farkı gösterir ve teslim kabul edilmez (süreç denetimi).
- [ ] AC-32 (zorunlu) — DL-1 C-10 ve `WarehouseOperator` açıklaması (K-17 (a) kayıt 13, K-18 (a) kayıt 14): (i) `putaway-picking-packing` ve `crm` kesin listede, katalogda `crm.account-ship-to.read` varken → `WarehouseOperator` `crm.account-ship-to.read`'i `Module` + `crm` ile alır ve `crm.account.lookup-validation`'ı almaz; `crm` hakkı düşünce ya da depo hakkı düşünce C-10 satırı kalkar (AC-4 ile aynı yol); aynı adlı sistem dışı `WarehouseOperator`'a hiçbir şey yazılmaz; (ii) profil dizesi (`PutawayPickingPackingEntitlementGrantProfile.cs:96`) ve `SharedResource.en.resx` değeri "Confirms putaway and pick tasks and packs." olur; öteki altı dosyanın değeri boş değil, en'den farklı ve Repo Scope kesim kuralına uyar (bugünkü yan cümlenin ayırıcısı ve sonrası yok); guard testi (`WarehouseRoleNameL10nGuardTests.cs:52-59`) yedi yeni dizeyle yeşildir; `git diff` yalnız bu yedi değeri, profil dizesini ve guard satırlarını değiştirir; (iii) FU32'den önce yaratılmış `WarehouseOperator` rolünün saklı `Description`'ı eşitlemeden sonra değişmez (gerçek Mongo). Sabotaj: kural tablosundan C-10 çıkarılınca `WarehouseOperator` anahtarı almaz ve (i) kırmızıya döner; C-10'a `crm.account.lookup-validation` eklenince (i) kırmızıya döner; `SharedResource.ar.resx` değerine eski yan cümle geri konunca guard testi kırmızıya döner.
- [ ] AC-33 (zorunlu) — Koşucu, Off ve DryRun (K-12 (c); gerçek Mongo `diten_auth_fu32_itest`, sahipli loopback Mongo, 27017 yasak): fikstür dört kiracıdır — A (depo + CRM hakkı, FU31 rolleri, depo rollerinde `crm` satırı yok; ayrıca Admin'de hakkı artık olmayan bir FU32 dışı modülün bayat `Module` satırı ve Viewer'da FU31 daraltma adımının sileceği `System` kaynaklı `warehouse.outbound-shipments.read` satırı; kesin okumada depo beyanı `warehouse.layout-view.read`'i de içerir), B (depo + CRM hakkı, depo rollerinde C-1 / C-2 satırları zaten var; hak okuması kesin değil), C (yalnız CRM), D (`PlatformSystemTenant.Id`; A ile aynı hak ve rol durumu, bayat ve daraltma satırları olmadan). (i) Ayar yok / `""` / `"yes"` → Off: hiçbir koleksiyon okunmaz ya da yazılmaz (sahte hak istemcisi sıfır çağrı); (ii) DryRun → `roles`, `rolePermissions`, `authAuditLogs`, `auth_role_assignment_versions` (`RoleAssignmentVersionRepository.cs:17`) belge sayıları ve içerik özetleri önce / sonra aynı, sahte Platform iletimi sıfır çağrı; sonuç A ve D için C-1 / C-2 / C-10 planını (eklenecek satırlar, rol ve anahtar adıyla) listeler, B'yi "bilinmiyor" diye raporlar, C için boş plan verir; planda depo yolu satırı (`Module` + `putaway-picking-packing`) yoktur. Sabotaj: DryRun dalında Apply yolu (çapraz geçiş çağrısı) koşturulunca (ii) kırmızıya döner; kiracı süzgecine `TenantId != PlatformSystemTenant.Id` eklenince D'nin planı boş kalır ve (ii) kırmızıya döner.
- [ ] AC-34 (zorunlu) — Koşucu, Apply (aynı fikstür): (i) Apply sonrası A'da `ShippingPlanner` / `WarehouseSupervisor` C-1 / C-2, `WarehouseOperator` C-10 satırlarını alır; Apply'ın eklediği ve sildiği satır kümesi DryRun planıyla birebir aynıdır (aynı fikstürün iki kopyasında DryRun sonucu ile Apply sonrası fark karşılaştırılır) ve her satır için FU31 yerel kesinlik denetim kaydı vardır; A'daki FU32 dışı bayat Admin satırı **yerinde kalır** (koşucu tam eşitleme ve bayat geri alma koşmaz); **depo dalı yok:** A'daki Viewer `warehouse.outbound-shipments.read` satırı yerinde kalır, hiçbir rolde `Module` + `putaway-picking-packing` satırı eklenmez ya da silinmez (`warehouse.layout-view.read` dahil), hiçbir rol yaratılmaz; D'de A ile aynı C satırları yazılır; B'ye hiçbir şey yazılmaz ve sonuçta "bilinmiyor" listesindedir; C'de hiçbir depo rolü yaratılmaz; kullanıcı-rol satırı sıfır; (ii) ikinci Apply (yeni barındırılan servis koşusu) `roles`, `rolePermissions`, `authAuditLogs` sayılarını değiştirmez ve sıfır yazma raporlar; (iii) A kiracısının Apply'ı başka kiracının satırına dokunmaz. Teslim kaydı ayrıca ortam başına koşu planını yazar: ortam, kip sırası (DryRun → rapor okuma → Apply → Off), kim, ne zaman, sonuç sayıları (kayıt 08). Sabotaj: Apply kiracı başına tam eşitlemeyi (`SyncTenantModulesWithKeysAsync`) çağırınca A'daki FU32 dışı bayat Admin satırı silinir ve (i) kırmızıya döner; Apply depo modülü için `GrantModuleWithKeysAsync` çağırınca (rev 4'teki dal) A'daki Viewer satırı daraltma adımıyla silinir, roller `warehouse.layout-view.read` alır ve (i) kırmızıya döner (rev 4 incelemesi F-3); Apply kesin olmayan okumayı boş hak listesi sayınca B'deki C-1 / C-2 satırları silinir ve (i) kırmızıya döner.
- [ ] AC-35 (zorunlu) — DL-6 (a) depo profiline yeni anahtar (K-16 (a), kayıt 12; DL-6 kapısı "Açık kararlar"): (i) `ValidateDeclaredPermissionSet` bugünkü 23 anahtarlı beyanı ve `warehouse.layout-view.read` eklenmiş 24 anahtarlı beyanı kabul eder; (ii) 23 anahtarla sonuç bugünküyle aynıdır (Admin 23, Viewer 7, `WarehouseSupervisor` 23, `ShippingPlanner` 9, `WarehouseOperator` 7); 24 anahtarla Admin 24, Viewer 8, `WarehouseSupervisor` 24, `ShippingPlanner` 10, `WarehouseOperator` 8 ve yeni anahtar üç rolde ve Viewer'dadır; (iii) depo denetim kimlikleri `fu31-` önekiyle aynıdır, FU31'in öteki testleri değişmeden yeşildir, `PersonalDataReadKey` ve dışlama davranışı aynıdır; (iv) kayıt 12 ve kayıt 16 sınırı: `git diff --name-only` FU31 dosyalarından yalnız `PutawayPickingPackingEntitlementGrantProfile.cs`, `PutawayPickingPackingEntitlementGrantProfileTests.cs` ve `PutawayPickingPackingPermissionOnboardingMongoTests.cs`'i gösterir, profil dosyasındaki fark yalnız yeni sabit, `KnownKeys` ve iki şablon satırıdır (K-18 (a)'nın açıklama dizesi DL-1'dedir), profil test dosyasındaki fark yalnız `ExpectedProduction` (`:54-61`), `:99` ve üretim beyanı testinin (`:126-150`) beklenen değerleridir, Mongo test dosyasındaki fark yalnız üretim beyanı vakasının (`:257-273`) beklenen değerleridir (iki dosyada da yeni yöntem, vaka ya da yardımcı yok); yeni iddialar `Fu32DepotLayoutViewKeyTests.cs`'tedir (`git diff -U0` teslim kaydında). Sabotaj: anahtar `KnownKeys`'ten çıkarılınca 24 anahtarlı beyan reddedilir ve (i) kırmızıya döner; `WarehouseOperator` şablonundan çıkarılınca (ii) kırmızıya döner.
- [ ] AC-36 (zorunlu) — DL-6 sıra koruması (rev 4 incelemesi F-2; DL-6 tesliminde ölçülür): (i) `PutawayPickingPackingEntitlementGrantProfileTests`'in üretim beyanı testi (`:126-150`, `ExpectedProduction` `:54-61`) ve `PutawayPickingPackingPermissionOnboardingMongoTests`'in üretim beyanı vakası (`:257-273`) iki adlandırılmış durumu tanır (Repo Scope DL-6 tablosu): `Implemented` yeni anahtarı içermiyorsa 23 / 7 / 23 / 9 / 7 ve bugünkü rol listeleri, içeriyorsa 24 / 8 / 24 / 10 / 8 ve Viewer, `ShippingPlanner`, `WarehouseOperator` listelerinde yeni anahtar; üretim beyanı ikisinden birine birebir eşit olmalıdır ve DL-6 (a) ile her iki durum iki testte de yeşildir. Pozitif kontrol (yerel, geri alınır): DL-6 (a)'lı ağaçta InventoryService `WarehousePermissions.Implemented`'a `warehouse.layout-view.read` eklenince (FU02 DL-1 benzetimi) iki test de yeşildir ve Auth test dosyalarında fark yoktur; (ii) iki test `auth-app` CI takımındadır ve her PR'da süzgeçsiz koşar (`.github/workflows/service-tests.yml:16`, `:70-71`, `:279-281`, sonuç işi `:424-443`; Mongo vakası için sahipli Mongo `auth-*` takımlarında zorunludur, `:267-268`); teslim kaydı bu satırları DL-6 tabanında yeniden ölçer; (iii) teslim kaydı DL-6 (a)'nın main'e giriş commit'ini yazar ve FU02 bildirim satırını (Dependencies) CT · Destek'e iletir. **Atalık ölçümü (`git merge-base --is-ancestor <DL-6 (a) commit'i> <FU02 DL-1 commit'i>`) DL-6 tesliminde ölçülemez** (DL-6 (a) FU02 DL-1'den önce main'e girer); FU02 DL-1 kabulüne aittir ve bu paket onu FU02'ye yazmaz — bildirim satırıdır. Sabotaj (üretim kodunda, yerel ve geri alınır): (a) DL-6 (a) geri alınmış bir ağaçta InventoryService `WarehousePermissions.Implemented`'a `warehouse.layout-view.read` eklenince iki üretim beyanı testi de kırmızıya döner (yanlış sıranın FU02 PR'ında yakalandığının kanıtı); (b) DL-6 (a)'lı ağaçta beyana `KnownKeys` dışı bir anahtar (`warehouse.layout-view.export`) eklenince test kırmızıya döner. İki ret çıktısı ve geri koyunca yeşil teslim kaydında.
- [ ] AC-37 (zorunlu) — DL-6 (b) C-11…C-13 (DL-1'den sonra; iki hak koşulu V-1): `inventory-ledger` ve `putaway-picking-packing` kesin listede → `WarehouseSupervisor`, `ShippingPlanner`, `WarehouseOperator` `inventory.locations.read` ve `inventory.stock.read`'i `Module` + `inventory-ledger` ile alır; Admin ve Viewer iki anahtarı genel döngüden bugünkü gibi alır (C kuralı Admin / Viewer satırı yazmaz); `inventory-ledger` listede yoksa üç rolde `inventory-ledger` satırı yoktur; Envanter ya da depo hakkı düşünce üç roldeki kural satırları kalkar. Sabotaj: kural tablosundan C-13 çıkarılınca `WarehouseOperator` iki anahtarı almaz ve test kırmızıya döner.

## Test Expectations

| Alan | Gerekli kanıt |
|---|---|
| Görüntüleyici dışlaması (DL-0) | Şablon ve hak eşitlemesi, iki liste, ayrı ayrı iki sabotaj (AC-30, AC-31) |
| Kural birim | Kural tablosu ∩ katalog, iki koşul, `IsSystem`, kural dışı satır koruması, sıra bağımsızlığı (AC-1…AC-6, AC-14, AC-15, AC-22, AC-32, AC-37) |
| Tüketici | `EntitlementSyncConsumer` `Grant` dalı: kesin listeyle çapraz geçiş; kesin değilse yazma yok (AC-2, AC-3) |
| Profil birim | Sayım ve geri çağırma profillerinin küme eşitliği, beyan kuralı, katalog tanımı (AC-17, AC-18, AC-21, AC-23) |
| Gerçek Mongo | `diten_auth_fu32_itest`, ayrı sahipli örnek, uygulama 27017 yasak; AC-8, AC-9, AC-19, AC-25, AC-26, AC-28, AC-29, AC-33, AC-34. Tekrar vakaları yeni EventId ile ikinci olaydır (üçüncü tur F-2) |
| Koşucu | Off / DryRun / Apply; DryRun yazmaz; Apply yalnız çapraz geçiş ve DryRun planıyla aynı satırlar; depo dalı yok (sabotajla); platform sistem kiracısı dahil; ikinci Apply sıfır yazma; kesin olmayan kiracı atlanır (AC-33, AC-34) |
| Depo profili (DL-6) | 23 ve 24 anahtarlı beyan, iki durumlu iki FU31 testi (profil testi ve Mongo vakası), FU02 DL-1 benzetimiyle pozitif kontrol ve CI'daki yerleri, kayıt 12 sınırının `git diff` ölçümü (AC-35, AC-36) |
| Denetim | Yerel satır sayısı ve deterministik kimlikler, forwarder çağrı sayısı, çökme kancası, yerel yazım hatası (AC-7, AC-19, AC-23) |
| Gerileme | FU31 testlerinin tamamı (yalnız Repo Scope'ta adı geçen iddialar değişir), FU20 / FU22 / BL-592 profilleri, iki mimari sabit test, Görüntüleyici listeleri (AC-10, AC-11, AC-16, AC-35) |
| Rol adı ve açıklaması | `frontend/Diten.Web.Tests` guard testi profil kaynaklarından (AC-20, AC-24, AC-32 (ii)) |
| Süreç | `pack_approval.py check` çıktısı; dilim başına `git diff --name-only` (AC-12, AC-13, AC-31, AC-35 (iv)); DL-6 sıra koruması ve FU02 bildirimi (AC-36); canlı yayın kapısı bildirimi (AC-31, kayıt 15); koşucunun ortam başına koşu kaydı (AC-34) |
| Derleme / takımlar | Odaklı Auth testleri, tam AuthService takımı, Auth API Release derlemesi, Web derlemesi ve odaklı `Diten.Web.Tests`; gerçek sayılar ve önceden bilinen kırmızılar taban karşılaştırmasıyla |

**Kaynak istek eşlemesi (izlenebilirlik; kabul kaydı okuyucusu Acceptance Criteria bölümünde yalnız madde satırı kabul ettiği için burada):**

| Kaynak | İstek | Bu paketteki karşılığı | Kim ölçer |
|---|---|---|---|
| MOD-0178-FU01 Q-5 (satır 878) | İki CRM anahtarı `ShippingPlanner` / `WarehouseSupervisor`'a, var olan kiracılarda da | AC-1…AC-9, AC-28 (olay yolu), AC-33 / AC-34 (koşucu, K-12 (c)) | FU32 testleri; HTTP / ekran yarısı MOD-0178-FU01 AC-28 |
| Kayıt 10 karar 11; K-7 (MOD-0149 satır 388, MOD-0149 K-19 satır 951); kayıt 11 karar 13; kayıt 13 karar 15; kayıt 14 karar 16 | Sevk adresi anahtarı `WarehouseOperator`'a (yalnız o anahtar); Viewer almaz; Viewer dışlaması ilk dilim; `WarehouseOperator` açıklaması yedi dilde | AC-30, AC-31, AC-32 | FU32 testleri; #476 yayın sırası MVP-1 sahibi (K-19) |
| Kayıt 10 karar 12; kayıt 12 karar 14; MOD-0178-FU02 §14 K-6 (main'de satır 709, 958) | 3D görünüm anahtarı ve iki Envanter okuması beş role; FU31'e tek istisna | AC-35, AC-36, AC-37 | FU32 testleri; ekran yarısı MOD-0178-FU02; sıra koruması FU02 DL-1 PR'ında `auth-app` |
| MOD-0182 Q-14 (satır 1807), §14 (satır 1191-1194) | Rol şablonu; kayıt 01 ve 03 ile mevcut üç role dağıtım | AC-14, AC-15 | FU32 testleri |
| MOD-0181 §24 DL-4 kabul kapısı (satır 1479) | Auth rol şablonu WP'si | AC-16…AC-20 | FU32 testleri; MOD-0181 CT kabulde okur |
| MOD-0177 §14.3 (satır 1004-1011); MOD-0177-FU01 §7 D-4 | Beş rol; `lookup-validation` kayıt / dışa aktarma rollerine | AC-21…AC-26 | FU32 testleri; canlı geçiş kontrolü MVP-1 CT (MOD-0177-FU01 AC-30) |
| MOD-0049-FU01 X-10 / A-2 (satır 306, 949); MOD-0179 X-16 / Q-13 (satır 411, 774-776) | 3PL rolüne iş ortağı okuması | AC-27 | FU32 testleri (K-2 sonrası) |

Kural üretim koduyla ölçülür; her sabotaj üretim kodunu bozar, test sahtesini değil. Gösterilemeyen sabotajın koruması koruma sayılmaz.

## Page Help (UXH-001)

Yeni sayfa yok, sayfa yardımı yok. Bu paket mevcut rol ekranlarına yalnız rol adı ve açıklaması kaynağı ekler. Tur gerekmez.

## Ready-for-dev Checklist

- [x] Golden Reference kararı yazıldı (`none`; gerekçe künye notunda).
- [x] Frontmatter zorunlu alanları dolu; `status: ready-for-dev` (rev 4.2, onaysız; künye notu); `target` 2026-12-18 (K-8, kayıt 05; DL-6 hariç).
- [x] Layout & Shell Contract: `.cshtml` oluşturulmuyor, yazılacak `Layout` satırı yok.
- [x] Validation Rules, Failure Path to Verify (mükerrer, eksik küme, yetkisiz, eşzamanlılık), Authorization Convention ve Gateway kararı.
- [x] Audited Events: yeni yazma komutu yok; eşitlemenin denetim satırları yazılı.
- [x] Acceptance Criteria kimlikli; her maddede üretim kodu sabotajı.
- [ ] Sahibin **rev 4.2'ye** «onayla» sözü (kayıt 04: "Paket onayı yalnız sahibin «onayla» sözüyle"; rev 3'ün onayı rev 4.2'yi kapsamaz). Söz paketin tek açık CT varsayımı V-1'i de kapsar; V-1 onay kartında ayrı satır olarak gösterilir. FU31 testlerindeki beklenen değer güncellemeleri (DL-0: `DefaultRolePermissionTemplateTests.cs:338`, `:368`, `:375`, `EntitlementPermissionSyncServiceTests.cs:3020`; DL-6: iki durumlu `PutawayPickingPackingEntitlementGrantProfileTests.cs:54-61`, `:99`, `:126-150` ve `PutawayPickingPackingPermissionOnboardingMongoTests.cs:257-273`) CT okuması değildir, kayıt 16 karar 18'e dayanır ve kayıt 14'ün dokunuş sayımına girmez; onay kartında bu dayanakla tek bilgi satırı olarak gösterilir.
- [x] Kayıt satırı `MOD-0018-FU32` (K-9) main'de (`module-id-registry.md:96`); `verify_module_id.py --check-id` 2026-12-03'te yeniden koşuldu (çıkış 0).
- [ ] Rev 4.2 için yeni CT-APR-02 bağımsız inceleme (yazandan ayrı, ipucusuz, salt okunur oturum — kayıt 04 karar 5), `reviews.tsv` satırı, açık ENGEL yok. Rev 4 ve rev 4.1'in incelemeleri (`2026-12-03-256feb68`, `2026-12-03-929fe4db`; ikisi KOŞULLU) rev 4.2'yi kapsamaz.
- [ ] Rev 4.2 için yeni CT-APR-01 onay satırı (yüksek risk: yetki, kiracı verisi, Görüntüleyici dışlaması) — paketi yazmamış onaylayıcı.
- [ ] Dilim kapıları ("Açık kararlar" ilk tablosu): DL-0 ← yalnız kod kapısı, kendi PR'ı, başka dilimi beklemez (kayıt 15); DL-1 ← yalnız kod kapısı (var olan kiracı kabulü AC-28 + AC-33 / AC-34); DL-2 ← MOD-0182 kodu main'de; DL-3 ← K-3, K-4, K-6, K-14 ve rev 5 (var olan kiracı AC-29 + koşucunun profil dalı); DL-4 ← K-1, K-6, K-14, DL-1, DL-3 ve rev 5 (var olan kiracı AC-25 + koşucunun profil dalı); DL-5 ← K-2 + iki modülün kodu; DL-6 ← kod kapısı + FU02'nin onay satırlı sürümü (bugün sağlanıyor) + (b) için DL-1. K-7, K-9…K-13, K-16, K-17, K-18 kapandı (kayıt 06…14).
- [ ] MOD-0181 ve MOD-0177 sahiplerine kapalı anahtar kümesi bildirimi (Dependencies) yapıldı.
- [ ] MVP-1 sahibine (CT · Destek üzerinden) üç bildirim: (1) #476 canlıya DL-0 main'e girmeden çıkmaz (kayıt 11) ve DL-0'lı
      Auth canlıya çıkana kadar main'den hiçbir Platform canlı yayını yapılmaz (kayıt 15 karar 17); (2) MOD-0178-FU02 DL-1'in
      `warehouse.layout-view.read` beyanı DL-6 (a) main'e girmeden main'e girmez; girerse FU31 profil testi FU02'nin kendi PR'ında
      kırmızıya döner; doğru sırada (DL-6 (a) ve iki durumlu iki FU31 testi main'de) FU02 DL-1'in PR'ında `auth-app` yeşil kalır, çünkü
      iki test durum 2'ye geçer, ve FU02 Auth testine dokunmaz (kayıt 16 karar 18); FU02 DL-1 kabulü `auth-app` yeşilini ve atalık
      ölçümünü yazar (Dependencies, AC-36); (3) FU02 satır 320 / 891'in
      FU31 ölçümü eskidir; MOD-0149 satır 875 ile K-17 (a) farkı (Follow-up).
- [ ] Ekran yok, tur yok, sayfa yardımı yok (UXH-001).

## Implementation Notes

**Okunan kaynaklar (tam yol; numaralı okuma ya da `grep -n`; rev 3 HEAD `576552baa`, rev 4 HEAD `9520066b4`, rev 4.1 HEAD `04cf5cf0c`, rev 4.2 HEAD `4af522fb2`):**

1. Sahip kayıtları: `docs/records/decisions/2026-11/mod-0018-fu32-decisions-01.md` … `-09.md`, `docs/records/decisions/2026-12/mod-0018-fu32-decisions-10.md`,
   `…-11.md` (tamamı); üçüncü tur bulguları `docs/records/reviews/MOD-0018-FU32/2026-11-30-26dbfecb.md` (tamamı).
2. Yöntem: `execution/domains/platform-shared-services/module-packs/MOD-0018-FU31-warehouse-outbound-shipment-read-viewer-exclusion.md` (tamamı).
3. Kaynak paketler: MOD-0178-FU01 (`execution/domains/supply-chain-execution/module-packs/MOD-0178-FU01-outbound-form-v2.md`) satır 149, 280,
   372-377, 669-673, 878; MOD-0182 **origin/main sürümü** (2117 satır, sha256 `6838d397…`) satır 1160-1199, 1807, 2088; MOD-0181
   (`…/MOD-0181-cycle-counting.md`) satır 480-486, 983-1020, 1470-1488; MOD-0177 (`…/MOD-0177-recall-readiness.md`) satır 966-1023;
   MOD-0177-FU01 **origin/main sürümü** (1805 satır, sha256 `6181b276…`) satır 348, 1124-1144, 1187; MOD-0049-FU01
   (`execution/domains/master-data-management/module-packs/MOD-0049-FU01-business-partner-master-foundation.md`) satır 121, 306, 600-608, 949;
   MOD-0179 (`…/MOD-0179-3pl-integration.md`) satır 411, 770-778, 984, 1162; MOD-0149 (`execution/domains/commercial-suite/module-packs/MOD-0149-customer-360-account-hierarchy.md`)
   satır 367, 377-388, 801-808, 865-897.
4. Kod: `services/Diten.InventoryService/src/Diten.InventoryService.Infrastructure/Authorization/CycleCountPermissions.cs` 1-77;
   `services/Diten.InventoryService/src/Diten.InventoryService.Api/CycleCount/CycleCountingManifestProvider.cs` 1-106;
   `services/Diten.InventoryService/src/Diten.InventoryService.Infrastructure/Authorization/RecallPermissions.cs` 1-78;
   `services/Diten.InventoryService/src/Diten.InventoryService.Api/Recall/RecallReadinessManifestProvider.cs` 12-146;
   `services/Diten.Platform/src/Diten.Platform.Application/Features/Crm/SelfRegistration/CrmManifestProvider.cs` 25-92.
5. Auth: `services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/DefaultRolePermissionTemplate.cs:120-233@576552baa`
   (kayıt 03'ün `:207-213` atfı origin/main `4ff797087` tabanınındır; HEAD'de Admin kuralı `:212-215`, Viewer kuralı `:223-229`);
   `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/EntitlementPermissionSyncService.cs` 95-183, 338-500,
   556-690, 755-775, 1017-1190 (kayıt 03'ün `:576-577` ve `:666-669` atıfları HEAD'de `SelectForRole` `:663-673` ve ürün profili Viewer
   planı `:759-769`'dur); `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/PutawayPickingPackingEntitlementGrantProfile.cs` 1-248;
   `services/Diten.AuthService/src/Diten.AuthService.Infrastructure/Eventing/EntitlementSyncConsumer.cs` 95-180;
   `services/Diten.AuthService/src/Diten.AuthService.Api/Controllers/InternalEventsController.cs` 285-305;
   `services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/ModulePermissionResolver.cs` 28-105;
   `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/PermissionKeyParser.cs` 20-45;
   yazıcı envanteri `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Operational/ProductIdentityEntitlementReconciliationCommandContractTests.cs`
   121, 140-160, 398-450, 700 (kayıt 02 / görevin `:402-404` atfı HEAD'de FU31 bloğu `:416-427` ve dondurulmuş satırlar `:447-448`'dir).
6. Web: `frontend/Diten.Web/Resources/SharedResource.en.resx:571-576`; üç `_IndexL10n.cshtml` (Repo Scope satırları);
   `frontend/Diten.Web.Tests/Governance/WarehouseRoleNameL10nGuardTests.cs:20-55`.
7. Kurallar: `.antigravity/rules/permission-key-standard.md:92-109`; `.antigravity/rules/multi-tenancy.md` 1-65;
   `.antigravity/rules/security-jwt.md` 1-54; `tests/architecture/audit-ledger/Diten.AuthService.md:1-20`.
8. Rev 4 (HEAD `9520066b4`): `DefaultRolePermissionTemplate.cs` 110-261; `EntitlementPermissionSyncService.cs` 95-675, 1017-1106, 1146-1186;
   `PutawayPickingPackingEntitlementGrantProfile.cs` 1-215; `BaselineGrantRetraction.cs` 1-182; `Q10aViewerOutboundReadRetraction.cs` 1-29;
   `Q358ShipmentGrantRetractionRunner.cs` 1-215; `Q358ShipmentGrantRetractionHostedService.cs` 1-64; `Infrastructure/DependencyInjection.cs` 85-90;
   `EntitlementSyncConsumer.cs` 98-178; `CrmManifestProvider.cs` 60-95; `InventoryPermissions.cs` 12, 20; `InventoryLedgerManifestProvider.cs` 30-60, 118-126;
   `WarehousePermissions.cs` 60-91; testler `DefaultRolePermissionTemplateTests.cs` 325-392, `EntitlementPermissionSyncServiceTests.cs` 2995-3030,
   `PutawayPickingPackingEntitlementGrantProfileTests.cs` 60-165, yazıcı envanteri 326-452, 700-720; MOD-0149 paketi satır 367, 381, 388,
   873-876, 951; MOD-0178-FU02 paketi `fe9f94b1b` (PR #475 dalı; satır 22-23, 193, 320-322, 700-716, 737, 958, 1014, 1026).
9. Rev 4.1 (HEAD `04cf5cf0c`): kayıt 12, 13, 14 (tamamı); rev 4 incelemesi `docs/records/reviews/MOD-0018-FU32/2026-12-03-256feb68.md`
   (tamamı); MOD-0178-FU02 main sürümü satır 1-30, 318-322, 700-716, 737, 889-893, 956-960, 1012-1028; `execution/approvals/approvals.tsv:143`;
   `.github/workflows/service-tests.yml` 15-30, 66-74, 255-292, 424-443; `PutawayPickingPackingEntitlementGrantProfileTests.cs` 55-165;
   `PlatformSystemTenant.cs` 1-17; `DataSeeder.cs` 22-30, 1136-1162; `Q358ShipmentGrantRetractionRunner.cs` 125-145; yazıcı envanteri
   280-345, 395-452; `InternalEventsController.cs` 270-310; `EntitlementPermissionSyncService.cs` 184-186, 210-218, 245-249, 575-598,
   1094-1098, 1158-1162; yedi resx dosyasının `RoleDescription_WarehouseOperator` satırı; `WarehouseRoleNameL10nGuardTests.cs` 45-59;
   kayıt 08 ve 11'in karar bölümleri; kayıt 15 (tamamı).
10. Rev 4.2 (HEAD `4af522fb2`): kayıt 16 (tamamı); rev 4.1 incelemesi `docs/records/reviews/MOD-0018-FU32/2026-12-03-929fe4db.md`
   (tamamı); kayıt 10, 12, 13, 14'ün karar bölümleri;
   `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/PutawayPickingPackingPermissionOnboardingMongoTests.cs`
   1-80, 155-175, 230-290; `PutawayPickingPackingEntitlementGrantProfileTests.cs` 1-170; `PutawayPickingPackingEntitlementGrantProfile.cs`
   40-208; `EntitlementPermissionSyncService.cs` 1030-1100; `DefaultRolePermissionTemplate.cs` 112-235; `DefaultRolePermissionTemplateTests.cs`
   335-376; `EntitlementPermissionSyncServiceTests.cs` 3018-3021; `OwnedMongoFactAttribute.cs` 27-35 (`services/Diten.AuthService/tests/
   Diten.AuthService.Application.Tests/Persistence/`); `.github/workflows/service-tests.yml` 68-73, 265-282, 404-405; `scripts/pack_approval.py`
   37-47, 78-79, 118-124, 412-450, 1486-1507; `scripts/prompt_gate.py` 205-217, 863-890, 940-986; FU31 paketi `DefaultRolePermissionTemplate`
   satırları (`grep -n`; 146-147, 184, 229).

**Makineyle okunan desenler ve sonuçları (bu oturumda koşuldu):**

- `grep -rln "warehouse.barcode" services --include='*.cs'` → 0; `git grep -l "warehouse\.barcode" origin/main -- services` → 0;
  `git log --all -S"warehouse.barcode" -- services` → 0. MOD-0182 DL-1 commit'i `3395f5cd7` bu klonda yok.
- Rev 3: `grep -rn "account-ship-to" services --include='*.cs'` → 0. **Rev 4:** #476 ile `CrmManifestProvider.cs:70`, `:91`; Auth'ta
  `grep -rn "account-ship-to" services/Diten.AuthService frontend --include='*.cs'` → 0.
- Rev 4: `grep -rln "layout-view" services frontend --include='*.cs'` → 0; `grep -rn -i "inventory-ledger\|inventory\.stock\|inventory\.locations" services/Diten.AuthService/src` → 0;
  `grep -c ACCOUNTSHIPTO frontend/Diten.Web/Resources/SharedResource.{en,tr,fr,es,zh,ar,ru}.resx` → her dosyada 1.
- Rev 4: `grep -rln "warehouse.barcode\|BARCODE-RFID\|mdm.business-partners\|THIRD-PARTY-LOGISTICS" services --include='*.cs'` → 0 (HEAD).
- Rev 4: `IEntitlementPermissionSyncService` test sahteleri ve `DefaultRolePermissionTemplate.SelectFor` çağıranları
  (`DefaultRoleProvisioningRule.cs:27`, `ExportGrantBackfillRunner.cs:178`, `:339`).
- `grep -rln "mdm.business-partners\|THIRD-PARTY-LOGISTICS\|BARCODE-RFID" services --include='*.cs'` → 0 (HEAD ve origin/main).
- Manifestlerde ayrı anahtar sayısı: `RecallReadinessManifestProvider.cs` 22, `CycleCountingManifestProvider.cs` 16.
- `IEntitlementPermissionSyncService` uygulayıcıları: üretim 1 (`EntitlementPermissionSyncService.cs:91`), test sahtesi 2.
- Rev 4.1: `git diff --stat 9520066b4 HEAD -- services frontend gateway .github` → boş; `git diff --stat origin/main HEAD -- services
  frontend gateway` → yalnız `OperationalSingleInstanceLockTests.cs`.
- Rev 4.1: `python3 scripts/pack_approval.py check execution/domains/supply-chain-execution/module-packs/MOD-0178-FU02-warehouse-view-3d.md`
  → "UYARI (S-49): paket künyesi `status: draft` — onay satırı kodu yetkilendirmez", "sonuç: onaylı — HIGH · onaylayan GMG-ERP ·
  2026-12-02", çıkış 0; `shasum -a 256` FU02 → `eb65bba9…` (= `approvals.tsv:143`).
- Rev 4.1: Auth `src`'de `SyncTenantModulesWithKeysAsync` / `SyncTenantModulesAsync` / `GrantModuleWithKeysAsync(` çağıranları → eşitleme
  servisinin kendi döngüsü (`:579`), `InternalEventsController.cs:301` (yalnız sağlama), `EntitlementSyncConsumer.cs:165`, `:174`.
- Rev 4.1: yazıcı envanteri kökleri altında `alıcı.Reconcile…Async(` → 0 (komut Repo Scope'ta).
- Rev 4.1: `grep -rn "RoleDescription_WarehouseOperator"` yedi resx → en / tr `:576`, fr / es / zh / ar / ru `:512`; `grep -rln "does not see the ship-to"`
  `services frontend` → profil, guard testi, en resx (ve `CrmManifestProvider.cs`'te ilgisiz bir anahtar açıklaması).
- Rev 4.2: `grep -rn --include='*.cs' "ProductionDeclaration()\|ExpectedProduction(\|KnownKeys.Count" services/Diten.AuthService/tests
  frontend/Diten.Web.Tests` → yalnız iki FU31 dosyası (profil testi `:54`, `:67`, `:99`, `:131`, `:136`, `:249`; Mongo testi `:262`,
  `:267`); `grep -rln --include='*.cs' "Diten.InventoryService" services/Diten.AuthService/tests` → yalnız profil testi. Yani üretim
  beyanını okuyan Auth testi bu ikisidir; `:249` (`ValidatePermissionDefinitions`) anahtarın tanımından türettiği için iki durumda da
  değişmez.
- Rev 4.2: `pack_approval.slices(<bu paket>)` → `DL-0…DL-6` (7 dilim); `prompt_gate.slice_problems({"slices": ["DL-0"], "wp": W}, True,
  <7 dilim>, None)` → sorun yok, not "dilim: DL-0 · paketin 7 diliminden"; yedi dilim tek WP'de, `whole_pack` yok → ENGEL
  (Python ile doğrudan çağrıldı; koşulan tam araç değil, işlev).

**Çıkarımlar (ölçülmedi, işaretli):**

- Hangi kiracıda `cycle-counting` / `recall-readiness` / `crm` hakkının açık olduğu ve aynı adlı özel rol bulunduğu bilinmiyor; dev'de
  salt okunur sayım DL-3 / DL-4 dağıtımından önce bilgi olarak önerilir.
- `crm` modül kodunun Platform'daki hak kaydında da `CRM` olduğu manifestten çıkarıldı; `INVENTORY-LEDGER` için de aynı çıkarım.
- #476 bir ortama (dev / test) yayılmışsa var olan Viewer rollerinde `crm.account-ship-to.read` satırı oluşmuş olabilir; ölçülmedi (K-15).
- Koşucunun DryRun planı ile Apply sonucunun birebir aynı olması, çapraz geçişin ve DryRun'ın aynı saf plan işlevini çağırmasına
  dayanır; bu bir tasarım şartıdır (AC-34), bugünkü kodda böyle bir işlev yoktur.
- `service-tests result` işinin dal korumasında zorunlu denetim olduğu iş akışı yorumundan okundu (`service-tests.yml:424-426`); dal
  koruma ayarının kendisi ölçülmedi.
- Platform sistem kiracısının bugünkü hak listesi (depo ve CRM hakkı var mı) ölçülmedi; koşucu onu öteki kiracılar gibi kendi
  okumasıyla işler.

**Plan hizalaması.** Plan satırı verilmedi; plan çalışma kitabı depoda değil. Değer uydurulmadı: `plan kimliği yok` / `plan satırı yok`.

**Koşturulmayan:** derleme, test ve dev sunucusu (görev kuralı). Sayılar metin ölçümüdür, test çıktısı değildir. Canlı, dev ve test
ortamlarının verisi okunmadı.

**Tahmini kod süresi: ~70 saat (aşağıdaki tablonun toplamı; aralık 61–82), DL-5 hariç.**

| İş | Dilim | Saat | Gerekçe |
|---|---|---|---|
| İki listeye anahtar, iki FU31 kesin küme iddiası, şablon + eşitleme testleri, iki sabotaj, teslim kaydı | DL-0 | 2 | Tek anahtar; yöntem FU31 Q-10a'da var (emsal ölçümü aşağıda) |
| Kural tablosu, çapraz geçiş, `RevokeModuleAsync` genişletmesi, tüketici çağrısı, arayüz + iki sahte | DL-1 | 6 | Yeni yöntem; geri alma dalı ve sıra en riskli kısım |
| Denetim (FU31 yerel kesinlik yardımcılarının kural için kullanımı) | DL-1 | 2 | Yeni yazma çağrısı yok, önek parametresi |
| Birim + gerçek Mongo testleri, envanter, sabotajlar, teslim kaydı | DL-1 | 9 | AC-1…AC-13, AC-28 (var olan kiracı fikstürü +1) |
| C-10 ve K-18 (a) açıklaması 7 dilde, guard | DL-1 | 1 | Bir kural satırı; açıklama tek anahtar |
| Var olan kiracı koşucusu: saf plan işlevi, Mongo koşucusu, barındırılan servis, DI satırı, envanter satırı, Off / DryRun / Apply testleri | DL-1 | 5 | Rev 3'ün K-12 (c) için öngördüğü ~+4 saat; DryRun planının eşitlemeyle ortak işlevi +1 |
| Barkod kuralları ve testleri | DL-2 | 5 | Yöntem DL-1'de; anahtar ve manifest main'e girince |
| K-14 (a) depo yolunun profil parametreli genelleşmesi ya da (b) ayrı FU32 yolu; FU31 tam gerilemesi | DL-3 | 8 | (a) FU31 kodu kabulde, bit bit aynı davranış şartı; (b) kopya yol, gerileme riski düşer, bakım iki yerde |
| Sayım profili, birim + Mongo testleri | DL-3 | 8 | AC-17…AC-19, AC-29 (var olan kiracı fikstürü +1; üçüncü tur F-3) |
| 3 rol × 2 × 7 dil, köprüler, guard | DL-3 | 3 | Köprüler FU31'de var |
| Geri çağırma profili, D-4 kuralları, testler, MOD-0177-FU01 AC-30 sorgusu | DL-4 | 9 | AC-21…AC-26 |
| 5 rol × 2 × 7 dil, köprüler, guard | DL-4 | 4 | |
| `KnownKeys` ve iki şablon, FU31 profil testinin iki durumlu üretim beyanı vakası, sıra kapısı kaydı | DL-6 | 4 | AC-35, AC-36; FU31 testleri ve sayıları dikkat ister |
| C-11…C-13 ve testleri | DL-6 | 4 | AC-37; yöntem DL-1'de |
| DL-5 | DL-5 | TBD (3–6) | K-2 cevabı bir MOD-0179 profil rolü isterse DL-3 kadar büyür |

Toplam: DL-0 2, DL-1 23 (6 + 2 + 9 + 1 + 5), DL-2 5, DL-3 19 (8 + 8 + 3), DL-4 13 (9 + 4), DL-6 8 (4 + 4) = 70. Rev 3'ün 53 saatine
göre fark: DL-0 +2, C-10 +1, koşucu +5, DL-3 test satırı +1 (üçüncü tur F-3: rev 3 AC-29 fikstürünü saymamıştı), DL-6 +8. K-11 (b)
seçildiği için rev 3'ün "+3 saat soft delete" olasılığı düştü. K-5 genişletmesi süre değiştirmez; K-1 "hayır" ise DL-4 tasarımı ve
süresi revizyonla yeniden ölçülür; koşucunun ortamlarda koşulması (DryRun okuma, Apply) bu tabloda yoktur.
**DL-0 emsali (ölçüm, `git log --all -S`):** `ViewerAutoGrantExcludedPermissions` yalnız bir commit'te doğdu ve
`EntitlementOnlyViewerPermissions`'a FU31'in dokunduğu tek commit de odur: `75479b7e9` (2026-11-17 14:11:29, "MOD-0018-FU31 DL-1 —
warehouse outbound read Viewer exclusion and PUTAWAY-PICKING-PACKING grant profile"). Q-10a dışlaması ayrı bir dilim değildi; aynı commit
depo profilinin tamamını taşır (39 dosya, +3549 / −27; `git show --stat`: `DefaultRolePermissionTemplate.cs` 18, `DefaultRolePermissionTemplateTests.cs`
66 değişen satır). Zaman çizgisi: ilk kod commit'i `75479b7e9` 2026-11-17 14:11 → kabul kaydı `9a64f94f9` 2026-11-17 17:23 (**3 sa 12 dk**,
bütün FU31 DL-1 için) → CT dalına birleştirme `58e18b898` 2026-11-18 10:39 (sahip "Evet, birleştir") → main'e ilk giriş PR #468
birleştirmesi `333e8841f` 2026-12-02 10:36 (kabulden **~14 gün 17 sa** sonra; dal DL-2 ile aynı PR'ı bekledi) → PR #473 `52c1e48b9`
2026-12-02 15:00 (`merge-base --is-ancestor 75479b7e9 52c1e48b9` → 0). Canlıya çıkış zamanı ölçülmedi. **DL-0 tahmini (ölçüm değil):**
koddan kabule ~2 saat (yukarıdaki satır; emsalin 3 sa 12 dk'sı on kat büyük bir dilimi kapsar, DL-0 üç dosyadır); kabulden main'e süre
emsalde PR toplama yüzündendi, DL-0 kayıt 15 gereği kendi PR'ındadır — PR inceleme ve birleştirme süresi bu pakette ölçülemez;
canlı yayın MVP-1 sahibinin takvimindedir.

**Rev 4.1 tahmini değiştirmez (70 saat):** koşucunun profil ve depo dalları DL-1'den çıktı (−1), dört kiracılı fikstür, depo dalı
sabotajı ve fiil listesi satırı eklendi (+1); K-18 (a) metni zaten C-10 satırının 1 saatindeydi; iki durumlu üretim beyanı testi DL-6'nın
4 saatindeydi. K-19 (b) seçilirse koşucunun dar depo dalı rev 5'te ölçülür (öngörü ~+2 saat, ölçülmedi).

## Follow-up Items

- PKS-001 §4 tablosunda `recall.*` → MOD-0177 ve `crm.*` → MOD-0149 satırları (korunan yol, ayrı değişiklik). Sahip: `.antigravity`
  onaylayıcısı; isteği CT · Auth iletir.
- 10 ürün rolünün ve Admin / Viewer'ın 7 dilli adı / açıklaması (FU31 Follow-up ile aynı borç). Sahip: MOD-0018 sahibi.
- FU31 depo yolunun fiziksel silmesinin soft delete ile hizalanması (FU31 kaydı 02 karar 7'nin bıraktığı iz). Sahip: MOD-0018 sahibi.
  FU32'nin yeni silme yolları K-11 (b) ile aynı istisnaya girdi (kayıt 06).
- MOD-0149 §32.3 "Sevkiyat rolleri iki anahtarı birlikte alır" (satır 875) ile K-17 (a) (kayıt 13: `WarehouseOperator` yalnız sevk
  adresi anahtarını alır) arasındaki fark MOD-0149 metnine yansıtılır. Sahip: MVP-1 sahibi; bilgiyi CT · Destek iletir (kayıt 13 "Bilgi").
- FU02 DL-1 main'e girdikten sonra FU31 üretim beyanı testinin 23 anahtarlı durumu gereksizleşir; testin tek duruma indirilmesi yeni
  bir FU31 dokunuşudur ve sahip sözü ister (kayıt 14). Sahip: MOD-0018 sahibi; CT · Auth hatırlatır.
- MOD-0178-FU02 satır 320 ve 891 (G-15) "FU31 profili kodda yok" der; FU31 main'dedir. Sahip: MVP-1 sahibi; bilgiyi CT · Destek iletir.
- Dev ve test ortamlarında var olan Viewer `crm.account-ship-to.read` satırlarının salt okunur sayımı (K-15). Sahip: CT · Auth.

## Audited Events

**Servisin denetim altyapısı bugün:** `auth-kullanici-iletimi` (yol `b`, en iyi çaba) kabul edilmiş; `auth-gunlugu` ve
`auth-rbac-gunlugu` `aday` (`tests/architecture/audit-ledger/Diten.AuthService.md:12-14`).

**Bu paket yeni yazma komutu eklemez ve mevcut bir yazma komutunu değiştirmez.** Değişiklik hak eşitlemesi sistem yolundadır
(işleyiciden geçmez; FU29 onu "sistem yolu" diye kapsam dışı tutar). Bu paketten sonra çapraz kural ve iki yeni profil yolunda her rol
yaratımı, izin ekleme ve silme FU31'in yerel kesin + merkezi en iyi çaba yoluyla (`IRoleAuditRecorder.RecordOnceAsync`, deterministik
kimlik) `role_created`, `role_permission_granted`, `role_permission_revoked` ve atlanan aynı adlı sistem dışı rol için
`role_provisioning_skipped` yazar. Yeni olay adı yoktur; Platform denetim ekranı etiketleri değişmez.

**Rev 4 eklemeleri.** DL-0 bir sabit listeyi değiştirir; çalışma anında yazmaz, denetim satırı üretmez (yeni Viewer'a anahtar
verilmemesi bir yazma değildir). Var olan kiracı koşucusu bir yazma komutu değildir: DryRun yazmaz ve denetim satırı üretmez; Apply
yalnız çapraz geçişi çağırır ve her değişiklik yukarıdaki olaylarla, `fu32-x-` önekli deterministik kimliklerle yazılır (ikinci Apply
ikinci satır üretmez). Rev 4.1: K-18 (a)'nın açıklama değişikliği bir sabit metin değişikliğidir; çalışma anında yazmaz. Koşucu kendi özet satırını günlüğe yazar (kip, kiracı sayıları; kimlik ve anahtar adı dışında veri yok). DL-6 (a) FU31
depo yolunun denetimini (`fu31-` önekli) değiştirmeden kullanır; C-10…C-13 çapraz kural denetimini (`fu32-x-`) kullanır.

| Komut | Olay adı | Nesne (tür) | Yol | Önceki/sonraki ya da değişen alanlar | İstisna sınıfı + gerekçe |
|---|---|---|---|---|---|
| (yeni yazma komutu yok) | — | — | — | — | — (sayılacak komut yok; Owned Objects) |

- **Kayda yazılmayan:** token, e-posta, ad-soyad, müşteri ya da alıcı bilgisi. Satırlar yalnız kimlikleri, rol adını, anahtar adını,
  kaynak modül kodunu ve tetikleyiciyi taşır.
- **Okuma denetimi:** yok; bu paket okuma ucu açmaz.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-0 | DL-1'den bağımsız — Görüntüleyici dışlaması: crm.account-ship-to.read iki Viewer dışlama listesine (K-7 (a)); en küçük ilk dilim, kendi PR'ı, DL-1…DL-6 kapılarını beklemez; kapsam yalnız iki liste, testleri ve FU31 testlerindeki iki liste iddiası; DL-0'lı Auth canlıya çıkana kadar main'den Platform canlı yayını yok (kayıt 11, kayıt 15); AC-30, AC-31 | Module Summary, Ownership and Boundaries, Owned Objects, Repo Scope, Dependencies, Runtime Constraints, Validation Rules, Authorization Convention, Acceptance Criteria, Test Expectations | E3 | plan kimliği yok | plan satırı yok |
| DL-1 | çekirdek dilim — çapraz modül hibe kuralı ve CRM anahtarları: CrossModuleRoleGrantRules C-1 / C-2 / C-10 (C-10 yalnız ship-to, K-17 (a)), kesin listeyle çapraz geçiş, sağlayıcı ya da tüketici hakkı düşünce geri alma, tüketicinin Grant dalı, denetim, envanter (Reconcile fiili), var olan kiracı ve tek seferlik koşucu (K-12 (c); yalnız çapraz kurallar), WarehouseOperator açıklaması yedi dilde (K-18 (a)); AC-1…AC-13, AC-28, AC-32…AC-34 | Module Summary, Ownership and Boundaries, Owned Objects, Entity Fields, Repo Scope, Dependencies, Runtime Constraints, Backend File Convention, Frontend File Contract, Validation Rules, Failure Path to Verify, Authorization Convention, Acceptance Criteria, Test Expectations, Audited Events | E4 | plan kimliği yok | plan satırı yok |
| DL-2 | barkod anahtarları (DL-1'e dayanır): C-3 / C-4 kuralları WarehouseOperator ve WarehouseSupervisor için, koşul iki hak (K-13 (a)); MOD-0182 kodu main'de olmadan başlamaz; AC-14, AC-15 | Repo Scope, Dependencies, Authorization Convention, Acceptance Criteria, Test Expectations | E4 | plan kimliği yok | plan satırı yok |
| DL-3 | sayım rolleri: depo yolunun profil parametreli genelleşmesi, cycle-counting profili ve 3 sistem rolü, 7 dilli ad ve açıklama; AC-16…AC-20, AC-29 | Owned Objects, Repo Scope, Runtime Constraints, Frontend File Contract, Validation Rules, Authorization Convention, Acceptance Criteria, Test Expectations | E4 | plan kimliği yok | plan satırı yok |
| DL-4 | geri çağırma rolleri ve D-4 (DL-1 ve DL-3'e dayanır): recall-readiness profili ve 5 sistem rolü, C-5…C-8, MOD-0177-FU01 AC-30 sorgusu, 7 dilli ad ve açıklama; AC-21…AC-26 | Owned Objects, Repo Scope, Runtime Constraints, Frontend File Contract, Validation Rules, Authorization Convention, Acceptance Criteria, Test Expectations | E4 | plan kimliği yok | plan satırı yok |
| DL-5 | 3PL iş ortağı okuması (A-2), bekler: C-9 kuralı; iş ortağı ve 3PL modülleri kodda ve MOD-0179 sahibi hedef rolü adlandırınca; AC-27 | Repo Scope, Dependencies, Authorization Convention, Acceptance Criteria | E4 | plan kimliği yok | plan satırı yok |
| DL-6 | MOD-0178-FU02 izinleri, FU02'nin main'deki onay satırlı sürümüne bağlı: (a) warehouse.layout-view.read FU31 depo profiline (KnownKeys, ShippingPlanner ve WarehouseOperator şablonu; K-16 (a), kayıt 12), (b) C-11…C-13 Envanter okumaları (DL-1'e dayanır; V-1); Auth değişikliği FU02 DL-1'den önce main'e; AC-35…AC-37 | Module Summary, Owned Objects, Repo Scope, Dependencies, Runtime Constraints, Validation Rules, Failure Path to Verify, Authorization Convention, Acceptance Criteria, Test Expectations | E4 | plan kimliği yok | plan satırı yok |

DL-1 bu paketin çekirdek dilimidir. **Sıra:** DL-0 ilk ve tek başına (kayıt 11 karar 13, kayıt 15: paket onaylanınca kendi koduna,
PR'ına ve yayınına gider; DL-1…DL-6'nın hiçbir kapısını beklemez; koşucu, C satırları ve profil değişikliği DL-0'a girmez) → DL-1 → DL-2 (MOD-0182 kodu gelince)
ve DL-3 paralel → DL-4 (DL-1 ve DL-3'ten sonra) → DL-5 (bekler). DL-6 (a) DL-1'den bağımsızdır ve FU02 DL-1'den önce main'e girmelidir
(FU02 onay satırlı ve main'de, kod izni bekliyor; DL-6 (a)'yı geciktirmek sıra riskini büyütür); DL-6 (b) DL-1'e dayanır. **MVP-1 sahibinin isteği (kayıt 10, bilgi):** sevk adresi hibeleri (C-1, C-2, C-10) ile 3D izinleri (DL-6) tek Auth
değişikliğinde, #475'ten sonra. Bir iş paketi birden çok dilim alabilir (CT-APR-02); DL-1'in C-10 kısmı ile DL-6 aynı iş paketine
verilebilir. Bu paket DL-1'in C-1 / C-2 / koşucu kısmını #475'e bağlamaz; hangi birleştirmenin uygulanacağı CT dağıtımında sahibe
sorulur. Kanıt seviyesi E4: kalıcılık (gerçek Mongo), RBAC / kiracı, denetim ve hata yolları; DL-0 E3'tür (kalıcı yeni yol yok; şablon
ve eşitleme birim testleri, üretim kodu sabotajı). Dilim başına engeller "Açık kararlar" bölümünün ilk tablosundadır. **Plan
hizalaması:** plan satırı verilmedi; DL-0 ve DL-6 da plan satırına bağlanmadı (`plan satırı yok`); DL-6 yeni bir plan MVP'si getirmez,
MOD-0178-FU02'nin Auth eşlemesidir (takip paketi gerekmez; karar sahibin «onayla» sözüyle kesinleşir).

**DL-0 yolu (araçlarla uyum; ölçüm HEAD `4af522fb2`).** Paket tek «onayla» sözü ve tek CT-APR-01 onay satırıyla onaylanır; dilim başına
onay yoktur. `scripts/pack_approval.py` onay satırını paketin tamamının sha256'sına bağlar (`APPROVAL_COLUMNS` `:78-79`: `pack`,
`pack_sha256`, … `note`; dilim sütunu yok) ve CT-APR-02 için yalnız paketin bir `## Teslim dilimleri` tablosu taşımasını ve tek dilimli
olmamasını ister (`:440-445`; bu paket 7 dilim). Dilim kuralını dağıtımda `scripts/prompt_gate.py` uygular: her ürün WP isteminin
`Kapsanan dilim:` satırı (`:208-217`) paketin dilim kimlikleriyle karşılaştırılır (`slice_problems` `:967-986`, `pa.slice_rule`
`pack_approval.py:1486-1507`); ENGEL yalnız alan yoksa, paket sürümünde olmayan bir dilim yazılmışsa ya da bütün dilimler tek WP'deyse ve
onay satırında o WP için `whole_pack=<WP>` yoksa doğar. Ayrıca her yeni dağıtım bu paket sürümünün geçerli bağımsız incelemesini ister
(S-5, `check_dispatch_review` `:863`). Bu yüzden onaydan sonra DL-0 kendi WP'si (`Kapsanan dilim: DL-0`), kendi dalı ve kendi PR'ıyla
gider; `whole_pack` gerekmez ve kullanılmaz; araçlar DL-1…DL-6'nın kapılarını ("Açık kararlar" ilk tablosu) okumaz, o kapılar CT
dağıtımının paket metninden uyguladığı kurallardır ve DL-0'ı beklemeye almaz. DL-0'ın gerekli kanıtı E3'tür (AC-30, AC-31, AC-12, AC-13).

## Açık kararlar

**Dilim kapıları (hangi açık karar ya da bağımlılık hangi dilimi engeller):**

| Dilim | Engelleyen açık karar / bağımlılık |
|---|---|
| DL-0 | Yalnız kod kapısı (rev 4.2 onayı, AC-12). Başka K ya da dilim beklemez; kendi PR'ı ve yayını (kayıt 11, kayıt 15) |
| DL-1 | Yalnız kod kapısı. K kapısı yok: K-17 (kayıt 13) ve K-18 (kayıt 14) kapandı. Var olan kiracı kabulü AC-28 (olay yolu) + AC-33 / AC-34 (koşucu) |
| DL-2 | Kod kapısı; MOD-0182 anahtarları ve `BARCODE-RFID` manifesti main'de. Var olan kiracılar koşucuyla. K-5 engellemez |
| DL-3 | K-3, K-4, K-6, K-14 ve onları işleyen rev 5. Var olan kiracı AC-29 + koşucunun sayım profil dalı (rev 5) |
| DL-4 | K-1, K-6, K-14 ve rev 5; DL-1 ve DL-3. Var olan kiracı AC-25 + koşucunun geri çağırma profil dalı (rev 5) |
| DL-5 | K-2; `mdm.business-partners.*` (MOD-0049-FU01) ve `THIRD-PARTY-LOGISTICS` (MOD-0179) kodda |
| DL-6 | **Kesin kapı (rev 4 incelemesi F-1):** (1) rev 4.2'nin kod kapısı (AC-12); (2) MOD-0178-FU02'nin anahtar adını (`warehouse.layout-view.read`) ve beş rol dağılımını taşıyan sürümünün main'de, o sürümün sha256'sına bağlı bir CT-APR-01 onay satırıyla bulunması — **bugün sağlanıyor:** r4, sha256 `eb65bba9…`, `approvals.tsv:143`, `pack_approval.py check` çıkış 0; (3) (b) için DL-1 main'de. DL-6 FU02'nin **kod iznini beklemez** (FU02 künyesi `draft`; S-49 uyarısı: satır FU02 koduna izin vermez); tersine DL-6 (a) FU02 DL-1'den önce main'e girer (AC-36). FU02'nin sonraki bir sürümü anahtar adını ya da beş rol dağılımını değiştirirse DL-6 durur ve bu paket revizyonla güncellenir. K-16 kapandı (kayıt 12). K-19 DL-6 (a)'nın kodunu engellemez |

**Kararlar:**

| # | Konu | Seçenekler | CT önerisi (bu paketin önerisi; karar değil) | Sahip | Engellediği dilim |
|---|---|---|---|---|---|
| K-1 | Beş geri çağırma rolü var olan kiracılarda da açılsın mı? MOD-0177 §14.3 başlığı "only new tenants" (ROLE1) der | (a) evet, FU31 gibi hakkı olan her kiracıda · (b) hayır, yalnız yeni kiracılar | (a): MOD-0177-FU01 AC-30 canlı geçişte kiracı başına eksik rol arar; (b) bu eksikleri elle kapatmayı gerektirir. Karar MOD-0177 sahibinindir | MOD-0177 sahibi | DL-4 (TBD) |
| K-2 | A-2'de `mdm.business-partners.read` hangi role gider? MOD-0179 §14 "3PL Operatörü" adlı rol önermez (satır 774-776: Entegrasyon sorumlusu, Stok / mutabakat sorumlusu, Depo yöneticisi) | MOD-0179 §14'teki üç rolden biri ya da birkaçı · yeni bir rol | Öneri yok; rol MOD-0179 profilinin parçası olacaksa DL-5 bir profil revizyonudur | MOD-0179 sahibi | DL-5 (TBD) |
| K-3 | Sayım rolleri: (1) rol adları kesin mi? (MOD-0181 §14 "rol adları öneri"); (2) Viewer varsayılan okuma kuralıyla `cycle-count.variances.read` alır ve kör sayımı atlayabilir (MOD-0181 satır 484-486); (3) `cycle-count.variances.resolve` kayıt 02'ye göre `CycleCountApprover`'a gider, MOD-0181 satır 1002 "yalnız sorumlu" der | (1) paketteki kodlar ve 7 dilli adlar · başka adlar; (2) Viewer alır · Viewer'dan dışlanır (Q-10a deseni, `DefaultRolePermissionTemplate.cs` satırı ve MOD-0018 sahibinin kapsam sözü); (3) Onaylayıcı · Sayım sorumlusu · ikisi | (1) paketteki kodlar; (2) ve (3) için öneri yok — MOD-0181'in kuralıdır | MOD-0181 sahibi; (2) dışlama seçilirse MOD-0018 sahibi | DL-3 (TBD) |
| K-4 | MOD-0181 §14 de "yalnız yeni kiracılar" yazar (satır 1008); kayıt 02 bu farkı sormadı. FU31'de aynı fark kaynak modül sahibinin onayını istedi (FU31 K-1) | (a) FU31 gibi hakkı olan her kiracı · (b) yalnız yeni kiracılar | (a); K-3 ile birlikte MOD-0181 sahibine sorulsun | MOD-0181 sahibi; MOD-0018 sahibi | DL-3 (TBD) |
| K-5 | C-4 genişletmesi: dağılım kayıt 01 madde 2 ve kayıt 03 T-2 ile sabittir (Supervisor 17, Operator 2) ve DL-2 onunla yazılır. Soru yalnız genişletmedir: `WarehouseSupervisor`'a `scans.create` + `scan-events.read`, `WarehouseOperator`'a MOD-0182 "Depo çalışanı" önerisindeki `label-prints.read` / `.create` | (a) genişletme yok · (b) Supervisor'a iki anahtar (19) · (c) ayrıca Operator'a `label-prints.*` | Sahibin sözü gelirse ayrı paket revizyonu; gelmezse (a) yazılı kalır | MOD-0018 sahibi; bilgi MOD-0182 sahibi | Hiçbiri (bilgi; DL-2'yi engellemez) |
| K-6 | 8 rolün kodları ve fr / es / zh / ar / ru açıklamaları | Paketteki kodlar ve adlar · başka metin | Kodlar paketteki gibi; beş dilin açıklama metni DL-3 / DL-4 kodundan önce pakete girer | MOD-0018 sahibi | DL-3, DL-4 (TBD) |
| K-7 | `crm.account-ship-to.read` Görüntüleyici'ye gitsin mi? | (a) Q-10a deseni: iki Viewer dışlama listesi · (b) Görüntüleyici alır | **Kapandı 2026-12-03 (kayıt 10): (a).** MVP-1 sahibinin yanıtı "Viewer almıyor"; MOD-0018 sahibinin aktarılan karar 11 sözü "Viewer almaz, çünkü adres kişisel veridir". DL-0 olarak ilk dilim (kayıt 11). Var olan Viewer satırları K-15 | MOD-0149 tarafı (MVP-1 sahibi); MOD-0018 sahibi | — (DL-0 kapsamı) |
| K-8 | Hedef tarih | — | **Kapandı 2026-11-30 (kayıt 05 #6):** 2026-12-18 (DL-0…DL-4; DL-6 FU02 onayıyla) | MOD-0018 sahibi | Onay öncesi |
| K-9 | Kayıt satırı `MOD-0018-FU32` | — | **Kapandı:** satır main'de (`execution/registries/module-id-registry.md:96`) | CT · Auth | — |
| K-10 | Eşitlemede token bayatlığı | (a) kabul: en çok 120 dakika · (b) sürüm artışı | **Kapandı 2026-11-30 (kayıt 07 #8): (a).** Emsal FU31 kayıt 09 K-6 (a), FU13, FU20 | MOD-0018 sahibi | — |
| K-11 | FU32'nin yeni fiziksel silme yolları | (a) soft delete · (b) FU31 karar 7'nin açık istisnasının genişletilmesi | **Kapandı 2026-11-30 (kayıt 06 #7): (b).** Silme fiziksel; her silmeden önce `IRoleAuditRecorder` denetim satırı; istisna yalnız bu yollar içindir | MOD-0018 sahibi | — |
| K-12 | Var olan kiracılarda tetikleyici | (a) doğal hak olayı · (b) Platform'dan `Reconcile` · (c) Auth'ta Q358 desenli tek seferlik koşucu | **Kapandı 2026-11-30 (kayıt 08 #9): (c).** Off / DryRun / Apply; DL-1'de yalnız çapraz kurallarla yazılır, profil dalları rev 5'te K-14 ile; depo yolu koşucunun dışında (rev 4.1, F-3); ortam başına her çapraz kural diliminden sonra DryRun → Apply; kim ve ne zaman teslim kaydında (Runtime Constraints, AC-33, AC-34). Kayıt 08'in "rev 4 K-13, K-14, K-6'dan sonra tek seferde" planı için revizyon notlarına bakın | MOD-0018 sahibi | — |
| K-13 | DL-2 koşulu | (a) iki hak · (b) yalnız barkod hakkı | **Kapandı 2026-11-30 (kayıt 09 #10): (a).** Depo hakkı düşünce C-3 / C-4 satırları da kalkar (AC-15) | MOD-0018 sahibi | — |
| K-14 | Kayıt 01: "FU31 donmuş kalır; bu iş FU31'e eklenmez." Sayım ve geri çağırma profilleri FU31 depo yolunun yöntemini kullanır | (a) FU31 yolu profil parametreli hale gelir, depo profili ilk örnektir (tek kod, FU31 kodu değişir) · (b) FU31 kodu hiç değişmez, FU32 aynı adımlarla ayrı yol yazar (kopya, FU31'e dokunmaz) | Öneri yok; iki seçenekte de AC-16 FU31 davranışını korur, (b)'de ayrıca FU31 dosyalarında fark olmadığını ölçer. K-16 kapandı (kayıt 12) ve K-14'ü kapsamaz; kayıt 14 FU31'e başka her dokunuşun yeni sahip sözü istediğini yazar, yani (a) yeni bir FU31 dokunuşudur ve ayrı söz ister | MOD-0018 sahibi | DL-3, DL-4 (TBD) |
| K-15 | Var olan Viewer rollerindeki `crm.account-ship-to.read` satırlarının geri alınması (DL-0 yalnız ileriye dönüktür: eşitleme yolu satır eklemekle yetinir, kural dışında kalan satırı silmez — `GrantPermissionsToRolesAsync` `:402-434`, `RevokeModuleAsync` yalnız hak düşünce) | — | **Canlı için soru boştur (kayıt 11 karar 13):** #476 canlıya DL-0 main'e girmeden çıkmaz; kayıt 15 karar 17 ile DL-0'lı Auth canlıya çıkana kadar main'den hiçbir Platform canlı yayını yapılmaz; yayın bu iki karara uyduğu sürece canlıda #476'dan gelen Viewer satırı beklenmez. **Dev / test için yalnız ölçüm notu:** DL-0 kabulünde CT · Auth her ortamda salt okunur sayar (Viewer sistem rolü, anahtar `crm.account-ship-to.read`, `IsDeleted = false`, kaynak System ya da Module `crm`) ve sonucu teslim kaydına yazar. Satır bulunursa geri alma bu paketin kapsamı değildir; sahibe ayrı soru olarak gider (emsal FU31 q10a, `Q10aViewerOutboundReadRetraction.cs:21-28`) | MOD-0018 sahibi (canlı yayın sırası: MVP-1 sahibi) | Hiçbiri (bilgi) |
| K-16 | **FU31 dondurma istisnası (DL-6 (a)).** Kayıt 01 karar 1 "FU31 donmuş kalır; bu iş FU31'e eklenmez" der. Karar 12 `warehouse.layout-view.read`'in FU31 profiline girmesini gerektirir | (a) istisna kabul: DL-6 (a) FU31 profilini Repo Scope'taki satırlarla değiştirir; FU31'in öteki davranışı bit bit aynı (AC-35) · (b) istisna yok: FU31 kodu değişmez; FU02 anahtarı `PUTAWAY-PICKING-PACKING` manifestinde bildiremez ve başka bir modül kodu ya da sayfa düzeni seçmek zorunda kalır (MOD-0178 sahibinin işi; XMC-001) | **Kapandı 2026-12-03 (kayıt 12 karar 14): (a)**, «Evet, açılsın» (aktarılan). Tek istisna; sınırı kayıttadır: tek dosya `PutawayPickingPackingEntitlementGrantProfile.cs` (yeni sabit, `KnownKeys` 23 → 24, `ShippingPlanner` ve `WarehouseOperator` şablonlarına birer satır), FU31 testlerinde yalnız sayı iddiaları (kayıt 16 karar 18 bunu beklenen değerlere — anahtar kümeleri, rol listeleri, sayılar — genişletti); K-18 ve K-14 ayrı (Runtime Constraints "FU31 dokunuş sınırı"). (b) seçilmediği için FU02'ye yeniden tasarım yükü doğmadı | MOD-0018 sahibi; bilgi MVP-1 sahibi (FU02, XMC-001; rev 4 incelemesi F-9) | — |
| K-17 | `WarehouseOperator` `crm.account.lookup-validation`'ı da alsın mı? MOD-0149 satır 875 "Sevkiyat rolleri iki anahtarı birlikte alır" der; karar 11 bu rol için yalnız `crm.account-ship-to.read`'i söyler | (a) hayır: C-10 yalnız `crm.account-ship-to.read` · (b) evet: C-10 iki anahtar | **Kapandı 2026-12-03 (kayıt 13 karar 15): (a)**, «Hayır, almasın» (aktarılan). C-10 yalnız `crm.account-ship-to.read`; gerekçe `WarehouseOperator` sevkiyat yaratmaz ve güncellemez (`PutawayPickingPackingEntitlementGrantProfile.cs:94-98`). (a) karar 11'in harfiyen sözüydü; rev 4 C-10'u bu soruya bağlamıştı, rev 4.1'de bağ yok (rev 4 incelemesi F-6). MOD-0149 metni farkı MVP-1 sahibine bilgi (Follow-up) | MOD-0018 sahibi; bilgi MVP-1 sahibi | — |
| K-18 | `WarehouseOperator` açıklaması "…does not see the ship-to address." C-10 ile artık doğru değil | (a) açıklama düzeltilir: en "Confirms putaway and pick tasks and packs."; yedi dilde aynı kesim; FU31 profil dizesi ve guard testi · (b) değişmez | **Kapandı 2026-12-03 (kayıt 14 karar 16): (a)**, «Evet, düzeltilsin» (aktarılan). FU31'e ikinci ve son dokunuş. Repo Scope "DL-1 — `WarehouseOperator` açıklaması" (yedi resx satırı, kesim kuralı, altı dilin metni l10n-agent'ın), AC-32 (ii)–(iii). Var olan kiracıların saklı açıklaması değişmez (`EntitlementPermissionSyncService.cs:1160-1161`) | MOD-0018 sahibi | — |
| K-19 | **DL-6 (a)'nın var olan kiracılara ulaşması** (rev 4 incelemesi F-3'ün sonucu). Koşucu depo yolunu koşmaz; anahtar var olan kiracıya yalnız kiracının sonraki kesin hak olayında gelir (`EntitlementSyncConsumer.cs:165`, `:174`; sağlama yolu `InternalEventsController.cs:301` yalnız yeni kiracı). Olay gelmeyen kiracıda Admin dahil kimse 3D sayfasını açamaz (UAS-001 erişim reddi). Bugün manifeste eklenen her yeni anahtar için de durum budur | (a) doğal yol yeter · (b) koşucuya rev 5'te dar bir depo dalı: yalnız `warehouse.layout-view.read`'i, yalnız var olan `IsSystem` Admin / Viewer / üç depo rolüne, yalnız kesin okumada depo hakkı ve beyanda anahtar varken ekler; silmez, rol yaratmaz, FU31 yolunu ve FU31 dosyalarını çağırmaz / değiştirmez; DryRun ile aynı plan, kendi AC'si · (c) koşucu FU31 depo yolunun tamamını koşar | (b): kayıt 01 ve 08'in "var olan kiracılar dahil" ilkesini karşılayan seçenekler içinde en az yetkili olanıdır; (c) F-3'ün reddettiği yoldur (Viewer daraltma silmesi, rol yaratma, FU31 kodunda yeni dokunuş). (b) bu sürümde yazılmaz; seçilirse rev 5'te tasarım ve AC ile gelir | MOD-0018 sahibi; bilgi MVP-1 sahibi (FU02 DL-2 canlı turu) | DL-6'nın var olan kiracı kabulü (rev 5); DL-6 (a) kodunu engellemez |

## Revizyon notu — rev 4.2 (2026-12-03)

**Neden.** Rev 4.1 (sha256 `929fe4db…`, commit `5563c625a`) onaylanmadan bağımsız incelemeye gitti ve KOŞULLU döndü
(`docs/records/reviews/MOD-0018-FU32/2026-12-03-929fe4db.md`: 1 ÖNEMLİ, 6 DÜŞÜK). Aynı gün sahip kayıt 16 karar 18'i verdi («Evet,
güncellesin», CT · Destek'in aktardığı söz; kapsam kararı, onay değil). Rev 4.2 yalnız F-1 ve F-7'yi kapatır ve DL-0 yolunu araçlarla
ölçerek yazar; tur bütçesi buydu. Rev 4.2 son metin sürümüdür (kayıt 16 "Tur sınırı": dar incelemeden sonra yalnız KRİTİK bir bulgu yeni
sürüm açar). Rev 4.2 bir içerik değişikliğidir: yeni bağımsız inceleme (CT-APR-02), sahibin bu sürüme «onayla» sözü ve yeni CT-APR-01
onay satırı gerekir. Rev 4.1 notu geçmiş olarak durur.

**Numaralar.** DL-0…DL-6, C-1…C-13, AC-1…AC-37, K-1…K-19 korundu; yeni dilim, C, AC ya da K yok. Künye (frontmatter) değişmedi.
Değişen AC'ler: AC-35 (iv), AC-36 (i), (ii) ve sabotaj (a).

**Kapanış tablosu:**

| Madde | Kaynak | Durum | Paketteki yeri |
|---|---|---|---|
| F-1 (ÖNEMLİ) — DL-6'nın iki durumlu test çözümü eksik; FU31 Mongo testi "değişmez" yazılmıştı | Rev 4.1 incelemesi; kayıt 16 karar 18 | Kapandı | Repo Scope DL-6: iki FU31 test dosyası (profil testi `ExpectedProduction` `:54-61`, `:99`, `:126-150`; Mongo testi `:257-273`) yalnız beklenen değerlerle iki durumlu; durum tablosu (23 / 7 / 23 / 9 / 7 ↔ 24 / 8 / 24 / 10 / 8) ve kodda türetmesi (Viewer alır: `ViewerKeys` yalnız eylem `read` ve `ViewerAutoGrantExcludedPermissions`'a bakar; Envanter hakkı aranmaz); yanlış gerekçe ("FU02 DL-1'in PR'ı Auth testine dokunmak zorunda kalmaz") doğrusuyla değişti (iki test iki durumlu; FU02 Auth testine dokunmaz, karar 18); Protected Paths FU31 satırı; Runtime Constraints "FU31 dokunuş sınırı"; AC-35 (iv) üç dosya; AC-36 (i) iki test + FU02 DL-1 benzetimiyle pozitif kontrol, (ii) `service-tests.yml:267-268`; hazırlık listesi bildirim (2) ("doğru sırada `auth-app` yeşil" artık iki durumlu testlere dayanır); Test Expectations DL-6 satırı; Implementation Notes 10 (Mongo test dosyası okunan kaynaklarda) |
| F-7 (DÜŞÜK) — CT okumaları tutarsız sayılıyor; DL-0'ın FU31 test iddiaları kayıt 14 sayımında | Rev 4.1 incelemesi; kayıt 16 karar 18 | Kapandı | Künye "Kapsamın dayanağı" tek liste: açık CT varsayımı yalnız V-1; rev 4.1'in iki CT okuması kayıt 16'ya dayanır. Repo Scope DL-0 "Dayanak (rev 4.2)": test değerleri (`DefaultRolePermissionTemplateTests.cs:338`, `:368`, `:375`; `EntitlementPermissionSyncServiceTests.cs:3020`) karar 18, sayıma girmez; iki liste satırı ve `DefaultRolePermissionTemplate.cs:176` yorumu kayıt 10 (K-7 (a)) ve kayıt 11 karar 13. Runtime Constraints "FU31 dokunuş sınırı"; hazırlık listesi «onayla» satırı (onay kartında V-1 ayrı satır, FU31 test değerleri karar 18 dayanaklı tek bilgi satırı) |
| DL-0 yolu, araçlarla uyum | Görev; `scripts/pack_approval.py`, `scripts/prompt_gate.py` | Yazıldı (ölçüldü) | Teslim dilimleri "DL-0 yolu": tek «onayla» + tek onay satırı paketin sha256'sına bağlı; `Kapsanan dilim: DL-0` ENGEL'siz; `whole_pack` yok; dilim kapıları araçta değil paket metninde |
| F-2 (DÜŞÜK) — V-1 (1) gerekçesi | Rev 4.1 incelemesi | Onay notunda kabul koşulu, rev 4.2'de değişmedi | — |
| F-3 (DÜŞÜK) — `Fu02Keys` önerisi ile CoreKeys / S3Keys eşitliği | Aynı | Onay notunda kabul koşulu, rev 4.2'de değişmedi | — |
| F-4 (DÜŞÜK) — AC-31 bildirimi her ortama | Aynı | Onay notunda kabul koşulu, rev 4.2'de değişmedi | — |
| F-5 (DÜŞÜK) — K-19 (a) ile kayıt 08 karar 9 | Aynı | Onay notunda kabul koşulu, rev 4.2'de değişmedi | — |
| F-6 (DÜŞÜK) — AC-34 depo dalı sabotaj cümlesi | Aynı | Onay notunda kabul koşulu, rev 4.2'de değişmedi | — |
| Atıflar | — | Ölçüldü | Künye "Ölçüm tabanı (rev 4.2)": kod `04cf5cf0c`'ten beri aynı; değişen atıflar HEAD `4af522fb2`'de açıldı |

**Açık kalan (rev 4.2'den sonra):** rev 4.1 notundaki liste aynen geçerlidir (K-14, K-6, K-19, K-1…K-4, K-5 ve K-15 bilgi, bildirimler),
şu farkla: «onayla» ile kesinleşen tek CT varsayımı V-1'dir. F-2…F-6 onay notunda kabul koşuludur.

## Revizyon notu — rev 4.1 (2026-12-03)

**Neden.** Rev 4 (sha256 `256feb68…`, commit `6afbe34e9`) onaylanmadan bağımsız incelemeye gitti ve KOŞULLU döndü
(`docs/records/reviews/MOD-0018-FU32/2026-12-03-256feb68.md`: 4 ÖNEMLİ, 6 DÜŞÜK). Aynı gün sahip K-16, K-17, K-18'i kapattı (kayıt 12, 13,
14; CT · Destek'in aktardığı sözler, kapsam kararı) ve kayıt 15 (karar 17) ile yayın kapısını genişletti. Rev 4.1 bu dört kararı ve on bulguyu işler. Rev 4'ün yerine geçer; rev 4 notu
geçmiş olarak durur (oradaki "K-16, K-17, K-18 rev 5'te işlenir" cümlesi rev 4.1 ile geçersizdir). **Rev 5 hâlâ gerekir:** K-14 ve K-6
sahipte açık (DL-3 / DL-4 metni, sekiz rolün beş dildeki açıklamaları, koşucunun profil dalları); K-19 (b) seçilirse koşucunun dar depo
dalı da rev 5'tedir. Rev 4.1 bir içerik değişikliğidir: yeni bağımsız inceleme (CT-APR-02), sahibin bu sürüme «onayla» sözü ve yeni
CT-APR-01 onay satırı gerekir. Kod atıfları HEAD `04cf5cf0c`'te yeniden ölçüldü (künye "Ölçüm tabanı (rev 4.1)").

**Numaralar.** Dilim (DL-0…DL-6), C (C-1…C-13), AC (AC-1…AC-37) ve K-1…K-18 numaraları korundu; yeni dilim, C ya da AC yok. Yeni:
K-19 (DL-6 (a)'nın var olan kiracılara ulaşması); açık CT varsayımı V-1. Rev 4.1 taslağında yayın kapısı
için bir K satırı düşünülmüştü; kayıt 15 soruyu kapattığı için açılmadı. Bu paketin K-19'u MOD-0149'un K-19'u değildir; ikincisi metinde
"MOD-0149 K-19" diye yazılır. Değişen AC'ler: AC-1, AC-10, AC-25, AC-29, AC-31…AC-37.

**Kapanış tablosu:**

| Madde | Kaynak | Durum | Paketteki yeri |
|---|---|---|---|
| K-16 kapandı (a) | Kayıt 12 karar 14 | Kapandı | Künye "Kapsamın dayanağı"; Ownership; Owned Objects DL-6 (a) satırı; Repo Scope DL-6 (FU31 test dosyasında yalnız `:99` ve üretim beyanı testi, yeni iddialar `Fu32DepotLayoutViewKeyTests.cs`'te, FU31 Mongo testi değişmez); Protected Paths; Runtime Constraints "FU31 dokunuş sınırı"; AC-35 (iv); dilim kapıları; K-16 satırı |
| K-17 kapandı (a) | Kayıt 13 karar 15 | Kapandı | Repo Scope DL-1; C-10 satırı; Authorization Convention "C-10 ve C-11…C-13"; AC-1; AC-32 (i); dilim kapıları (DL-1'in K kapısı yok); K-17 satırı; Follow-up (MOD-0149 satır 875) |
| K-18 kapandı (a) | Kayıt 14 karar 16 | Kapandı | Repo Scope "DL-1 — `WarehouseOperator` açıklaması" (profil `:96`, yedi resx satırı en / tr `:576`, fr / es / zh / ar / ru `:512`, en metni, öteki altı dil için kesim kuralı, metni l10n-agent yazar; guard `:52-59`); Owned Objects; Frontend File Contract; Validation Rules; AC-32 (ii)–(iii); Runtime Constraints "FU31 dokunuş sınırı"; K-18 satırı |
| F-1 (ÖNEMLİ) — FU02 durumu eski, DL-6 kapısı belirsiz | Rev 4 incelemesi | Kapandı | FU02 main'de ölçüldü (r4, `eb65bba9…`, künye `draft`, `approvals.tsv:143`, `check` çıkış 0 + S-49 uyarısı); Dependencies FU02 satırı; "Açık kararlar" DL-6 kesin kapısı (FU02'nin kod iznini beklemez; anahtar adı ve rol dağılımı değişirse durur); FU02'nin Auth'u yalnız DL-2'ye bağladığı (satır 320, 709, 958, 1026) Dependencies'te |
| F-2 (ÖNEMLİ) — AC-36 DL-6 tesliminde ölçülemiyor | Aynı | Kapandı | AC-36 yeniden yazıldı: DL-6 tesliminde iki durumlu üretim beyanı testi ve onun CI'daki yeri (`service-tests.yml:16`, `:70-71`, `:279-281`, `:424-443`; her PR'da `auth-app` süzgeçsiz) ölçülür; atalık ölçümü FU02 DL-1 kabulüne ait bildirim satırıdır (Dependencies; hazırlık listesi bildirim 2); bu paket FU02'yi değiştirmez |
| F-3 (ÖNEMLİ) — koşucunun depo dalı | Aynı | Kapandı | Seçim: depo dalı koşucudan çıktı (gerekçe Runtime Constraints "Depo modülü koşucunun dışındadır": daha az yetki — rol yaratma ve FU31 silmesi yok — ve FU31'e üçüncü dokunuş yok). Apply yalnız çapraz geçiş; DryRun ile aynı saf plan; profil dalları rev 5'te K-14 ile aynı kuralla. DL-6 (a)'nın var olan kiracılara ulaşması açıkça yazıldı ve K-19 açıldı. AC-33 / AC-34 fikstürü ve depo dalı sabotajı; Owned Objects; Repo Scope; Validation Rules; Failure Path |
| F-4 (ÖNEMLİ) — yayın kapısı sızıntıyı tam kapatmıyor | Aynı; kayıt 15 karar 17 | Kapandı (kayıt 15) | Künye "Kapsamın dayanağı"; Ownership; Dependencies ship-to satırı; Runtime Constraints "Canlı yayın kapısı"; AC-31 bildirimi; hazırlık listesi bildirim 1; K-15 hücresi; Teslim dilimleri DL-0. Kayıt 11'in sözü değiştirilmedi; kayıt 15 onu genişletir |
| DL-0 en küçük ilk dilim, tek başına | Kayıt 15 "Sonuç ve istek" | Yazıldı | Module Summary; Teslim dilimleri DL-0 satırı ve sıra; dilim kapıları; AC-31; hazırlık listesi |
| DL-0 tahmini, emsal ölçümü | Kayıt 15 "Bekleme kısa kalsın" | Ölçüldü | Implementation Notes "DL-0 emsali (ölçüm) ve tahmini" |
| F-5 (DÜŞÜK) — envanter `Reconcile`'ı saymıyor | Aynı | Kapandı | Repo Scope yazıcı envanteri (fiil listesine `Reconcile`; bugün kökler altında 0 eşleşme, ölçüm komutu yazılı); Runtime Constraints "Mimari sabit testler"; AC-10 (iv) |
| F-6 (DÜŞÜK) — C-10 K-17'ye bağlıydı | Aynı | Kapandı | K-17 kapandı (a); C-10 satırı ve dilim kapısı bağsız; K-17 satırı notu |
| F-7 (DÜŞÜK) — platform sistem kiracısı | Aynı | Kapandı | Runtime Constraints adım 2 (kiracı dahil; aynı zamanda varsayılan iş kiracısı; kimliğe bağlı kural yok, `PlatformSystemTenant.cs:8-11`); Repo Scope koşucu; Owned Objects; Validation Rules "Koşucu kiracı kümesi"; AC-33 / AC-34 kiracı D ve sabotajı |
| F-8 (DÜŞÜK) — C-11…C-13 iki hak koşulu | Aynı | Kapandı (varsayım; teyit «onayla» ile) | Authorization Convention "V-1"; AC-37; hazırlık listesi (onay kartında ayrı satır). Ayrı K açılmadı: gerekçe hak modelidir (Admin / Viewer da yalnız hakla alır; geri alma kaynağa bağlı; K-13 (a) emsali) |
| F-9 (DÜŞÜK) — K-16 (b)'de MVP-1 bilgisi yok | Aynı | Kapandı | K-16 satırı sahip sütunu "bilgi MVP-1 sahibi"; K-16 (a) kapandığı için FU02'ye yeniden tasarım yükü doğmadı |
| F-10 (DÜŞÜK) — okunan kaynak numaraları sırasız | Aynı | Kapandı | Implementation Notes 1…9 sıralı; 9 rev 4.1 okumaları |
| Kod atıfları yeniden ölçüldü | — | — | Künye "Ölçüm tabanı (rev 4.1)"; Implementation Notes 9 ve makineyle okunan desenler |
| Kayıt 12 "23 → 24" sözünün iki durumlu okuması | Kayıt 12 "Testler" | CT okuması | Repo Scope DL-6; AC-36 (i); hazırlık listesi (onay kartında ayrı satır) |
| DL-0'ın FU31 test iddiaları kayıt 14 sayımında değil | Kayıt 10, 14 | CT okuması | Repo Scope DL-0; Runtime Constraints "FU31 dokunuş sınırı" |

**Açık kalan (rev 4.1'den sonra):** K-14 ve K-6 (MOD-0018 sahibi; DL-3 / DL-4; rev 5), K-19 (MOD-0018 sahibi; DL-6'nın var olan
kiracı kabulü), K-1, K-2, K-3, K-4 (öteki modül sahipleri), K-5 ve K-15 (bilgi). V-1 ve iki CT
okuması «onayla» ile kesinleşir. Bildirimler (CT · Destek üzerinden MVP-1 sahibine): canlı kapı (kayıt 15), FU02 DL-1 sırası ve `auth-app`, FU02
satır 320 / 891, MOD-0149 satır 875.

## Revizyon notu — rev 4 (2026-12-03)

**Neden.** Rev 3 (sha256 `26dbfecb…`) 2026-11-30'da sahip onaylı. Onaydan sonra sahip K-11, K-10, K-12, K-13'ü (kayıt 06…09), CT ·
Destek'in aktardığı sözlerle K-7'yi ve kapsamı (kayıt 10) ve yayın sırasını (kayıt 11) kapattı. Kayıt 08, rev 4'ün K-14 ve K-6
cevaplarından **sonra** tek seferde yazılmasını planlamıştı. Rev 4 şimdi, K-14 ve K-6 sahipte açıkken yazıldı: kayıt 10 ve 11 yeni bir
ilk dilim (DL-0) ve #475'e bağlı yeni bir dilim (DL-6) getirdi ve DL-0'ın #476 yayınından önce main'e girmesi gerekiyor. **K-14 ve K-6
cevaplanınca rev 5 gerekir** (DL-3 / DL-4 metni, sekiz rolün beş dildeki açıklamaları); K-16, K-17, K-18 cevapları da rev 5'te
işlenir. Rev 4 bir içerik değişikliğidir: yeni bağımsız inceleme (CT-APR-02), sahibin yeni «onayla» sözü ve yeni CT-APR-01 onay satırı
gerekir. Kayıt 10 ve 11 aktarılan sözlerdir; rev 4'e verilecek doğrudan «onayla» sözü onları da kapsar.

**Numaralar.** Rev 3'ün dilim kimlikleri (DL-1…DL-5), C kuralları (C-1…C-9), AC'ler (AC-1…AC-29) ve K'ler (K-1…K-14) korundu. Yeni:
DL-0, DL-6; C-10…C-13; AC-30…AC-37; K-15…K-18. Bu paketin AC-30'u, MOD-0177-FU01'in AC-30'u değildir; ikincisi metinde her yerde
"MOD-0177-FU01 AC-30" diye yazılır.

**Kapanış tablosu:**

| Madde | Kaynak | Paketteki yeri |
|---|---|---|
| K-11 kapandı (b) | Kayıt 06 karar 7 | Entity Fields `IsDeleted`; Runtime Constraints "Silme"; K-11 satırı; dilim kapıları (K-11 artık hiçbir dilimi engellemez) |
| K-10 kapandı (a) | Kayıt 07 karar 8 | Runtime Constraints "Token"; K-10 satırı |
| K-12 kapandı (c) — tek seferlik koşucu | Kayıt 08 karar 9 | Module Summary; Ownership; Owned Objects; Repo Scope "DL-1 — var olan kiracı koşucusu" ve testler; Protected Paths (`Infrastructure/DependencyInjection.cs` tek satır); Runtime Constraints "Var olan kiracı koşucusu" ve "hangi dilimde ve ortamda nasıl"; Backend File Convention; Validation Rules "Koşucu kipi"; Failure Path "Koşucu"; AC-33 (DryRun yazmaz, Off), AC-34 (Apply, ikinci Apply sıfır yazma, sahipli Mongo, ortam başına kim / ne zaman teslim kaydında); Audited Events; tahmin; K-12 satırı. Emsal: `Q358ShipmentGrantRetractionRunner.cs:105-138`, `Q358ShipmentGrantRetractionHostedService.cs:21-63`, `Q10aViewerOutboundReadRetraction.cs:21-28`, `Infrastructure/DependencyInjection.cs:90` |
| K-13 kapandı (a); AC-15 | Kayıt 09 karar 10 | Authorization Convention "DL-2 koşulu iki haktır"; AC-15 (tek kol); Failure Path; K-13 satırı |
| K-7 kapandı (a) — DL-0 ilk dilim | Kayıt 10 (MVP-1 yanıtı, karar 11), kayıt 11 karar 13 | Module Summary DL-0 satırı; Ownership; Owned Objects; Repo Scope DL-0; Protected Paths; Dependencies ship-to satırı; Runtime Constraints "Görüntüleyici dışlaması"; Validation Rules; Authorization Convention "Görüntüleyici"; AC-30, AC-31; Teslim dilimleri DL-0; K-7 satırı |
| Var olan Viewer satırları | Kayıt 11 "Sonuç" | K-15 (canlı için boş; dev / test ölçüm notu); Follow-up |
| `WarehouseOperator` sevk adresi; kapsam dayanağı | Kayıt 10 karar 11 | Künye "Kapsamın dayanağı"; C-10; AC-32; K-17 (MOD-0149 satır 875 ile fark), K-18 (açıklama metni) |
| MOD-0178-FU02 izinleri, DL-6 | Kayıt 10 karar 12 | Module Summary DL-6; Owned Objects; Repo Scope DL-6; Dependencies (FU02 satırı, sıra şartı, eksik anahtar hata değil, FU31 testinin InventoryService kaynağını okuması; Envanter satırı); Runtime Constraints "Depo profiline yeni anahtar"; C-11…C-13; AC-35, AC-36, AC-37; Teslim dilimleri DL-6; K-16 (FU31 dondurma istisnası) |
| Üçüncü tur F-1 | `docs/records/reviews/MOD-0018-FU32/2026-11-30-26dbfecb.md` | Hazırlık listesi dilim kapıları maddesi, Runtime Constraints "Var olan kiracılar" (AC-25, AC-28, AC-29 birlikte), dilim kapıları tablosu ve K-12 satırı artık bütün var olan kiracı AC'lerini ve koşucuyu anar |
| Üçüncü tur F-2 | Aynı | Dilim kabulünde kapanır; kabul maddesi olarak yazıldı: AC-25, AC-28, AC-29 tekrar kolu yeni EventId ile ikinci `Reconcile`; AC-25 / AC-29 sabotaj yeri `SyncTenantModulesWithKeysAsync` döngüsü (`EntitlementPermissionSyncService.cs:575-593`); Failure Path "Mükerrer"; Test Expectations "Gerçek Mongo" |
| Üçüncü tur F-3 | Aynı | Tahmin tablosu DL-3 test satırı 7 → 8 (AC-29 fikstürü); toplam yeniden hesaplandı |
| Kod atıfları yeniden ölçüldü | — | Künye "Ölçüm tabanı (rev 4)"; Implementation Notes madde 8 ve makineyle okunan desenler |
| K-9 kapandı | `module-id-registry.md:96` | Künye DCP-002 notu; hazırlık listesi; K-9 satırı |
| Yerelleştirme | — | Frontend File Contract "Rev 4'ün yerelleştirme etkisi": yeni rol yok, yeni görünen metin yok; tek olası değişiklik K-18 |

**Açık kalan (rev 4'ten sonra):** K-14 ve K-6 (MOD-0018 sahibi; DL-3 / DL-4), K-16, K-17, K-18 (MOD-0018 sahibi; DL-6 ve C-10),
K-1, K-2, K-3, K-4 (öteki modül sahipleri), K-5 ve K-15 (bilgi). MOD-0178-FU02 onayı (DL-6). #476'nın canlı yayını MVP-1 sahibindedir
(kayıt 11; CT · Destek iletir).
