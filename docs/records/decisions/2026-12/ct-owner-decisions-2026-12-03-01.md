# CT kayıtları — 2026-12-03 (01) — Ali'nin rol kararları ve EE-1 düzeltmesi

- **Tarih:** 2026-12-03. **Kaynak:** Ali'nin Beste'ye iki mesajı (Beste sohbete aktardı). Bu kayıt kod izni değildir.

| # | Konu | Kayıt |
|---|---|---|
| II-1 | `crm.account-ship-to.read` (EE-1) | Ali kabul etti: depo rolleri ve Admin alır, Viewer almaz. **EE-1 düzeltmesi:** EE-1'de yazan "WarehouseManager" main'de yoktur; doğru rol `WarehouseSupervisor`'dır (`PutawayPickingPackingEntitlementGrantProfile.cs:53`). Geçerli liste: WarehouseSupervisor, WarehouseOperator, ShippingPlanner, Admin. Auth işi Ali'nin sonraki işler listesinde. |
| II-2 | 3D depo ekranı izinleri (MOD-0178-FU02) | Ali kabul etti: `warehouse.layout-view.read`, `inventory.locations.read`, `inventory.stock.read` → Admin, Viewer, WarehouseSupervisor, ShippingPlanner, WarehouseOperator. Auth tarafı #475 birleşince başlar. |
| II-3 | #476 (MOD-0149 DL-3, sevk adresi okuma) | Main'de, birleştirme commit'i `170cc09a2`. MOD-0178-FU01 DL-3 B parçasının (CRM U-4 `ship-to`) kod kapısı açıldı; canlı turu II-1 izninin Auth'ta verilmesini bekler. |
