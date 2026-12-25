# MOD-0018-FU32 — sahip kararları 10

Bu bir ek kayıttır. 01…09 numaralı kayıtlar değiştirilmez.

- **Kaynak:** CT · Auth (Yetki kulesi).
- **Söz:** Sahibin sözü bu sohbette doğrudan yazılmadı. CT · Destek ve koordinasyon sohbeti sözü tırnak içinde aktardı
  (2026-12-03). Aktarılan söz bir kapsam kararıdır; onay değildir. Paketin yeni sürümü yine bağımsız inceleme ve sahibin
  kendi «onayla» sözünü ister.
- **Kişi adı:** Yazılmaz; sahip = MOD-0018 sahibi. CRM (MOD-0149) ve MOD-0178 tarafının yanıtı "MVP-1 sahibi" diye anılır.
- **Onaylı paket sürümü:** sha256 `26dbfecb…`. Kayıtlar 06…09 bu sürüme göre yazıldı.

## Kararlar

| # | Karar | Söz (aktarılan) | Nerede | Zaman |
|---|---|---|---|---|
| 11 | Sevk adresi izni `crm.account-ship-to.read` şu rollere verilir: `WarehouseSupervisor`, `WarehouseOperator`, `ShippingPlanner` ve Admin. Viewer almaz, çünkü adres kişisel veridir. `WarehouseOperator` kayıt 01'in kapsamında yoktu; bu söz DL-1'in kapsamını o rolle genişletir. | «Evet, öyle verilsin» | CT · Destek sohbeti, aktarılan | 2026-12-03 |
| 12 | MOD-0178-FU02 (3D depo görünümü, PR #475; o paket henüz onaylı değil) için şu anahtarlar verilir: `warehouse.layout-view.read`, `inventory.locations.read` ve `inventory.stock.read`. Alacak roller: Admin, Viewer, `WarehouseSupervisor`, `ShippingPlanner` ve `WarehouseOperator`. | «Evet, verilsin» | CT · Destek sohbeti, aktarılan | 2026-12-03 |

## Öteki tarafların yanıtları (aktarılan)

- **Rol adı:** İstekteki "WarehouseManager" adlı rol kodda yok. MVP-1 sahibinin yanıtı: bu ad `WarehouseSupervisor` demektir
  (2026-12-03). Sevk adresi için geçerli liste karar 11'deki listedir.
- **K-7:** MVP-1 sahibinin yanıtı "Viewer almıyor"dur. Bu, K-7'nin (a) seçeneğidir (Q-10a deseni): anahtar iki Viewer dışlama
  listesine girer.
- **Tek değişiklik:** MVP-1 sahibi, sevk adresi hibeleri ile 3D ekran izinlerinin aynı Auth değişikliğinde olmasını istedi.
  Bu değişiklik #475'ten sonra gelir.

## Ölçüm

Taban `origin/main` `170cc09a2`. Ayrıntı CT · Auth ölçüm notundadır.

- **`crm.account-ship-to.read`:**
  - Platform CRM manifestinde bildiriliyor (`CrmManifestProvider.cs:70`, `:91`); Auth kodunda hiç geçmiyor.
  - Bugünkü kodla Viewer'a iki yoldan gider: CRM hak eşitlemesinde `SelectForRole` Viewer dalı, yeni kiracıda
    `DefaultRolePermissionTemplate.cs:223-229`.
  - Kod yolu ölçüldü; canlı veri ölçülmedi.
- **`warehouse.layout-view.read`:**
  - FU02 bu anahtarı `PUTAWAY-PICKING-PACKING` manifestine ekler.
  - FU31 profili, bildirilen anahtarlar kendi `KnownKeys` kümesinin dışındaysa reddeder
    (`ValidateDeclaredPermissionSet`; `EntitlementPermissionSyncService.cs:247`, `:1072`).
  - Bu yüzden Auth'taki değişiklik FU02'nin manifest değişikliğinden önce main'e girmelidir.
- **İki `inventory.*` anahtarı:**
  - `INVENTORY-LEDGER` modülünde bildiriliyor (`InventoryLedgerManifestProvider.cs:53`, `:123`).
  - Admin ve Viewer genel döngüden alır. Üç depo rolü için çapraz modül kuralı gerekir.

## Açık kalan ve sahibe sorulacak

- **FU31 dondurması:** Kayıt 01 karar 1 "FU31 donmuş kalır; bu iş FU31'e eklenmez" der. Karar 12, `warehouse.layout-view.read`
  anahtarının FU31 profiline (`KnownKeys` ve üç rolün şablonu) girmesini gerektirir; bu, FU31'in onaylı kodunu değiştirir.
  Aktarılan «Evet, verilsin» sözü bu istisnayı adıyla söylemiyor. Paket bunu yeni bir K satırıyla sorar.
- **#476 yayını:** Viewer dışlaması gelmeden #476 canlıya çıkacak mı? Karar sahiptedir; bu kayıt yalnız soruyu not eder.

Bu kayıt commit'ten sonra değiştirilmez.
