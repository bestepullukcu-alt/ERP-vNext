# CT sahip kararları — 2026-12-02 (8) (Beste) — CRM ship-to izni, D-08, D-28b, D-09

- **Tarih:** 2026-12-02. **Karar veren:** Beste, soru formunda. Bu kayıt kod izni değildir.
- **Kaynak:** CRM'in U-4 mesajı (CRM-ACCOUNT-LOOKUP 1.1.0, PR #476); MVP-1 küçük işler hazırlık raporu (D-08, D-09, D-28b).

| # | Konu | Karar |
|---|---|---|
| EE-1 | `crm.account-ship-to.read` depo rolleri | WarehouseManager, WarehouseOperator, ShippingPlanner ve Admin alır; **Viewer almaz** (adres kişisel veri). Rol ataması Auth'ta Ali ile, CRM'e bildirilir (XMC-001). |
| EE-2 | D-08 karantina belge eki | **Gerçek dosya yükleme.** Belge yönetimi (DMS, MOD-0029) gerekir; iş D-08 küçük iş kapsamından çıkar, ayrı paket / takip işi olarak ele alınır (MOD-0175 ve MOD-0029 kapsam kontrolü önce). |
| EE-3 | D-28b FEFO sürümü | FEFO-BUNDLE **1.5.0** (yalnız ekleme); hangi `UserRef` üyelerinin ad taşıdığı changelog'a yazılır. "Başla" bu kararla verildi (N-2, N-3 kapsamı). |
| EE-4 | D-09 RECALL | **Yeni alan, RECALL 1.12.0** (`returnId` ve kaynak alanları, yalnız ekleme; 1.11.0 MOD-0177-FU01 DL-3'e ayrılı kalır); eski yanlış etiketli bağlar okuma anında düzelir, veri göçü yok. |
