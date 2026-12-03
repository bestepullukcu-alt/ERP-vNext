# CT kayıtları — 2026-12-03 (01) — Ali'nin rol kararları ve EE-1 düzeltmesi

- **Tarih:** 2026-12-03. **Kaynak:** Ali'nin Beste'ye iki mesajı (Beste sohbete aktardı). Bu kayıt kod izni değildir.

| # | Konu | Kayıt |
|---|---|---|
| II-1 | `crm.account-ship-to.read` (EE-1) | Ali kabul etti: depo rolleri ve Admin alır, Viewer almaz. **EE-1 düzeltmesi:** EE-1'de yazan "WarehouseManager" main'de yoktur; doğru rol `WarehouseSupervisor`'dır (`PutawayPickingPackingEntitlementGrantProfile.cs:53`). Geçerli liste: WarehouseSupervisor, WarehouseOperator, ShippingPlanner, Admin. Auth işi Ali'nin sonraki işler listesinde. |
| II-2 | 3D depo ekranı izinleri (MOD-0178-FU02) | Ali kabul etti: `warehouse.layout-view.read`, `inventory.locations.read`, `inventory.stock.read` → Admin, Viewer, WarehouseSupervisor, ShippingPlanner, WarehouseOperator. Auth tarafı #475 birleşince başlar. |
| II-3 | #476 (MOD-0149 DL-3, sevk adresi okuma) | Main'de, birleştirme commit'i `170cc09a2`. MOD-0178-FU01 DL-3 B parçasının (CRM U-4 `ship-to`) kod kapısı açıldı; canlı turu II-1 izninin Auth'ta verilmesini bekler. |
| II-4 | MOD-0178-FU02 DL-1 sıra şartı (Ali, 2026-12-03) | Kabul. `warehouse.layout-view.read` PUTAWAY-PICKING-PACKING manifestine girer; Auth hibe profili kapalıdır ve bilmediği anahtarı adıyla reddeder (`PutawayPickingPackingEntitlementGrantProfile.cs:74` `KnownKeys`, `ValidateDeclaredPermissionSet`; CT origin/main `a778a32a9`'de okudu, koşuda ölçülmedi). **Şart:** FU02 DL-1 yayına, anahtar MOD-0018-FU32 rev 4 ile Auth `KnownKeys`'e ve üç depo rolünün şablonuna girip main'e birleşmeden çıkmaz. Paket r4 (onaylı, #475) değişmez; şart DL-1 iş notunun (WP) kapılarına ve CT kabul listesine yazılır. Paketteki G-15 ölçümü (profil kodda yok) eski HEAD'e aittir; FU31 #468 ile profil main'de. Sonraki paket revizyonunda G-15 güncellenir. |
