# MOD-0018-FU32 — kayıt 03 (dış teyit)

Bu bir ek kayıttır. 01 ve 02 numaralı kayıtlar değiştirilmez.

- **Kaynak:** CT · Auth (Yetki kulesi).
- **Tür:** MOD-0018 sahip kararı değil. Bu, MOD-0182 sahibinin teyididir; metin MOD-0018 sahibi aracılığıyla Destek oturumundan geldi.
- **Kişi adı:** Yazılmaz.

| # | Teyit | Kimden | Nasıl geldi | Zaman |
|---|---|---|---|---|
| T-1 | Görüntüleyici'nin altı barkod okuma anahtarını (`warehouse.barcode.scan-events.read`, `devices.read`, `settings.read`, `label-templates.read`, `label-prints.read`, `trace.read`) varsayılan okuma kuralıyla alması kabul. Ayrı Auth işi gerekmez. Yazma anahtarları ve `trace.export` Görüntüleyici'ye gitmez. | MOD-0182 sahibi | MOD-0018 sahibinin aktarımı, Destek oturumu üzerinden | 2026-11-16 |
| T-2 | FU32 DL-2 dağılımı (`WarehouseOperator` / `WarehouseSupervisor`) uygun. Ayrı Kalite / Denetçi rolü gerekmez; `trace.export` `WarehouseSupervisor`'da kalır. | MOD-0182 sahibi | Aynı | 2026-11-16 |

**Teyidin gerekçesi (MOD-0182 sahibinin):**
- Okutma olayı ve iz kaydında görünen tek kişisel veri, okutan ya da sorumlu çalışanın adıdır.
- Müşteri ya da alıcı verisi yoktur. FU31'deki sevkiyat okumasından farkı budur.
- Bu adlar görev atamalarında da zaten görünür (MOD-0182 §14 notu).

**Ölçüm dayanağı:**
- Varsayılan şablon kuralı: `DefaultRolePermissionTemplate.cs:207-213`.
- Modül eşitlemesi: `EntitlementPermissionSyncService.cs:576-577`, `:666-669`.
- Barkod anahtarları ölçüm anında kodda yoktu (`origin/main` `4ff797087`); ölçüm kural okumasıdır.

**Etkisi:**
- Kayıt 02'deki MOD-0182 sorusu kapandı.
- Açık kalanlar: MOD-0177 (var olan kiracılar), MOD-0179 (A-2 hedef rol), MOD-0181 (rol adları).

Bu kayıt commit'ten sonra değiştirilmez.
