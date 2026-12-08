# MOD-0018-FU31 DL-1 — CT kabul düzeltme turu 1, işçi raporu

- **Dal:** `feature/pss/mod-0018-fu31-warehouse-outbound-viewer-exclusion`
- **HEAD:** `515abbf6b3b4746816fa15ea5c2efb4bfd76cb12`
- **Agent Verdict:** HAZIR — 6 madde kapandı, CT kabulüne.
- Bu turun commit'leri:
  - `bf9f67944`: altı madde.
  - `515abbf6b`: AC12'de kiracı B denetimi eşitlemenin hemen arkasına alındı.
- Kapsam: 39/39 dosya, izinli listeyle aynı. Ağaç temiz. Push / PR yok.

## Maddeler

1. **AC-8**
   - Değişiklik: K-3 "bilinmeyen anahtar" kuralı ve katalog tanımı denetimi artık modülün bütün beyan anahtarlarına uygulanıyor (`PutawayPickingPackingEntitlementGrantProfile.cs`). `warehouse.` dışı bir anahtar tanım denetiminde de reddediliyor; atlanmıyor.
   - Önceki boşluk: modül koduyla beyan edilen `platform.tenants.manage` (PlatformAdmin), `GrantModuleWithKeysAsync` yolunda Admin'e veriliyordu. Tenant scope bir `goldenslim.records.read` ise `GrantModuleAsync` yolunda Admin'e veriliyordu.
   - Yeni eşitleme testleri: "başka Module" ve "silinmiş" (`AC8_a_declared_key_of_another_module_or_deleted_…`); iki yoldan namespace dışı anahtar (`AC8_a_declared_key_outside_the_warehouse_namespace_…_after_the_narrowing`).
   - Yeni profil testleri: K-3 namespace dışı (2 vaka); `WrongDefinitions` içine iki namespace dışı vaka.
2. **AC-31 (vaka 3a/3b)**
   - İki test de `SyncTenantModulesWithKeysAsync` üzerinden koşuyor.
   - Hata biriktirilirken yazılan Error günlüğünü iddia ediyorlar: `entitlement.sync.grant_failed`, `ModuleCode=putaway-picking-packing`, kategori `EntitlementPermissionSyncService`.
   - Kayıt zaten vardı; yeni günlük eklenmedi.
3. **AC-28 (iii)**
   - Yeni test: `AC28_iii_a_plan_diff_removal_writes_one_role_permission_revoked_under_its_derived_id`.
   - Senaryo: ShippingPlanner'da istenen kümede olmayan eski Module + depo satırı (`warehouse.putaway-tasks.confirm`).
   - Ölçülenler:
     - satır silinir;
     - tek bir `role_permission_revoked` yazılır; kimliği `Revoked(id, at, 0)`, alanları permissionKey, roleName, grantSource, sourceModuleCode ve grantId;
     - forwarder bir kez çağrılır (işlem 9);
     - tekrar koşuda yeni satır yazılmaz.
4. **AC-10**
   - Kiracı B'nin rolleri (Id, Name, DisplayName, Description, IsSystem, IsDeleted) ve satırları (Id, RoleId, PermissionKey, GrantSource, SourceModuleCode, AssignedAt) önce ve sonra içerik olarak birebir karşılaştırılıyor.
   - Bu denetim eşitlemenin hemen arkasında duruyor.
5. **AC-29 zamanlama**
   - "51 geç kaydedilmemiş" sayısı kaldırıldı.
   - Yeni iddialar:
     - toplam granted = 52;
     - kayıt kimlikleri tekil;
     - kimlik kümesi = her canlı depo satırı için `Granted(id, at)` + daraltılan satırın kaydı.
   - Geç kayıt sayısı serbest.
   - Mongo sınıfı 5 kez üst üste koşuldu, iki ayrı HEAD'de: `bf9f67944` ve `515abbf6b`. Her koşu 13/0/0, atlanan 0.
6. **SyncTenantModulesAsync**
   - Depo modülünün bayat geri alma hatası artık biriktiriliyor ve geçişten sonra atılıyor (`RevokeStaleModulesAsync`'e `failures` ve `PutawayPickingPackingEntitlementGrantProfile.AppliesTo` veriliyor).
   - Öbür modüllerin geri alma hatası eskisi gibi yalnız loglanıyor. Ürün LE profili de dahil; bu paketin kapsamı dışında kaldı.
   - Yeni test: `Sync_by_codes_returns_the_depot_revoke_failure_and_the_rows_stay`.
     - Yerel revoked kaydı başarısız olur.
     - Çağrı hata döner; 57 depo satırı kalır; goldenslim verilir; `entitlement.sync.revoke_failed` günlüğü yazılır.
     - Sağlam koşu satırları kayıtla kaldırır.

## Sabotajlar (boz → kırmızı → geri koy → yeşil; ağaç her satırdan sonra temiz)

| Sabotaj | Madde | Kırmızı testler |
|---|---|---|
| R1-1a: K-3 süzgeci yeniden yalnız `warehouse.` | 1 | profil `AC8_…_by_the_set_rule` ×2 (platform.tenants.manage, goldenslim.records.read); eşitleme `AC8_…outside…_after_the_narrowing` ×2 (WithKeys, GrantModuleAsync) — 4 |
| R1-1b: tanım denetimi yeniden yalnız `warehouse.` | 1 | profil `AC8_a_wrong_catalog_definition_is_refused` (outside-namespace-platform-admin, outside-namespace-tenant) — 2. Eşitleme testleri bu sabotajda K-3 tarafından korunuyor. |
| R1-1c: ikisi birden (295548e8f'deki kod) | 1 | R1-1a ve R1-1b'nin altı testi — 6 |
| R1-1d: depo kodu `:252` eşitlik bloğundan çıkarılır | 1 | `AC8_a_declared_key_of_another_module_or_deleted_…` (other-module, deleted), `AC7_iii_…` — 3 |
| R1-2: biriktirme döngüsündeki `LogError` kaldırılır | 2 | `AC31_case3_a_failed_local_revoked_record_…`, `AC31_case3_a_failed_local_granted_record_…` — 2 |
| R1-3: plan farkı silmesi kayıtsız (`TryRemoveByIdAsync` tek başına) | 3 | `AC28_iii_a_plan_diff_removal_…` — 1 |
| R1-4: daraltma bütün kiracılarda silen `RemoveByPermissionIdAsync`'i çağırır (yalnız AC12 koşuldu) | 4 | `AC12_real_mongo_…`, satır 209 = kiracı B satır içeriği iddiası — 1 |
| AC29-granted: granted kimliği her çağrıda yeni Guid | 5 | `AC29_concurrent_…`, `AC12_…`, `AC31_crashes_…`, `E1_…` — 4 |
| R1-6: dönüşüm yolu hatayı yine yutar | 6 | `Sync_by_codes_returns_the_depot_revoke_failure_and_the_rows_stay` — 1 |

Değişen satırlara bağlı eski sabotajlar yeniden koşuldu, hepsi kırmızı → yeşil:
- AC7-iii: 3 kırmızı
- AC7-iv: 13
- AC8: 6 (anchor yenilendi: tanım döngüsü boşaltılır)
- AC10: AC12 tek başına koşuldu; satır 164/211 (A'nın tablosu boş)
- AC23: 2
- AC28-1: 8
- AC29-revoked: 8
- AC30-ep: 6
- AC31-3: 4 (yeni `Sync_by_codes_…` dahil)
- AC31-5: 3

### Ölçüm notları
- R1-4'ün ilk biçimi yalnız rol aramasının kiracı süzgecini ters çeviriyordu. AC12, kiracı A'nın tablosunda kırmızı oldu; B'ye hiç yazılmadı, çünkü bütün yazmalar kiracıyla süzülü. Bu, B denetimini kanıtlamadığı için sabotaj yeniden tanımlandı.
- AC10, bütün sınıfla koşulunca başka testlerin yanlış kiracıda bıraktığı satırlar fikstürün indeks kurulumunu bozdu. Bu yüzden yalnız AC12 ile koşuldu.

## DOĞRULA (HEAD bf9f67944)
- **V1:** ilk koşu 1580/5/0. Beş kırmızı `ServiceClientOperationalProvisioning*` (anonim pipe, `SECRET_OUTPUT_UNSUPPORTED_PLATFORM`); bu dosyalarda bu dalın değişikliği yok.
  - Aynı testler tek başına: 91/0/0.
  - V1 yeniden: 1585/0/0.
  - Sonuç: kararsız, bu işten bağımsız.
- **V2:** 3042/0/0 (önceki 3032 + 10 yeni test satırı).
- **V4 (Web filtresi):** build 0 hata, 97/0/0.
- `515abbf6b` yalnız Mongo test sınıfında bir iddiayı yukarı taşıdı. O sınıf 5 kez 13/0/0 koştu. V1, V2 ve V4 bu commit'te yeniden koşulmadı.

## Düzeltilmeyen, bilinen maddeler (CT listesi)
WarehouseTestHook; l10n guard'ın const'tan beklenen küme kurması; AC-26 (iii)'nin B'de koşmayan daraltma yarısı; tamamlama geçişinin ~150 gidiş-dönüşü; AC-30 (iv) "email" alt dizesi. Dokunulmadı.
