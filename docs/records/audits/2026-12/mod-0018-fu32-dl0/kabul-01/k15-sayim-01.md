# K-15 sayımı 01 — AUTH-FU32-DL0 (salt okunur)

- Paket: MOD-0018-FU32 K-15 satırı ("Dev / test için yalnız ölçüm notu"). Sayılan: Viewer sistem rolü (`roles`: `Name = Viewer`,
  `IsSystem = true`, `IsDeleted = false`), anahtar `crm.account-ship-to.read` (`permissions.Key`), `rolePermissions.IsDeleted = false`;
  sonuç kaynağa göre (`GrantSource`, `SourceModuleCode`) ayrılır.
- Sorgu: `k15-sayim-01.js` (bu dizinde). Yalnız `find`, `countDocuments`, `aggregate` kullanır; yazma yok.
- Koşan: CT · Auth, 2026-12-07, `mongosh --quiet mongodb://127.0.0.1:27017/diten_auth_v3 k15-sayim-01.js`.

## Sonuç

| Ortam | Durum | Viewer satırı (silinmemiş) | Not |
|---|---|---|---|
| Yerel geliştirme (bu Mac, `diten_auth_v3`) | ölçüldü | 0 | Anahtar katalogda yok (`permissions`'ta `crm.account-ship-to.read` belgesi 0; öteki `crm.*` anahtarları 104, toplam 707). #476 bu veritabanına yansımamış. Viewer sistem rolü 1, kiracı 1. Bütün rollerde bu anahtarın satırı 0. |
| Ortak dev / test | ölçülmedi | — | CT · Auth'un bu oturumdan bu ortamların veritabanına erişimi yok. Sahip ya da ortam sahibi aynı sorguyu koşabilir. |
| Canlı | ölçülmedi | — | Erişim yok. Paket K-15: canlı için soru boştur (kayıt 11 karar 13, kayıt 15 karar 17); #476 canlıya DL-0'dan önce çıkmaz. |

Ham çıktı:

```
{
  db: 'diten_auth_v3',
  key: 'crm.account-ship-to.read',
  permission_docs: [],
  viewer_system_roles: 1,
  viewer_tenants: 1,
  viewer_rows_not_deleted_by_source: [],
  viewer_rows_not_deleted_total: 0,
  viewer_rows_soft_deleted: 0,
  all_roles_rows_not_deleted: 0
}
2026-12-07T08:03:42Z
```

Satır bulunsaydı geri alma bu paketin kapsamı değildi (sahibe ayrı soru, emsal FU31 q10a).
