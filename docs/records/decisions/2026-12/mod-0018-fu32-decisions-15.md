# MOD-0018-FU32 — sahip kararları 15

Bu bir ek kayıttır. 01…14 numaralı kayıtlar değiştirilmez. Bu kayıt kayıt 11'i genişletir; kayıt 11'in kendisi değişmez.

- **Kaynak:** CT · Auth (Yetki kulesi).
- **Söz:** Sahip bu sözü bu sohbette doğrudan yazmadı. CT · Destek ve koordinasyon sohbeti sözü tırnak içinde aktardı (2026-12-03).
  Bu karar yalnız yayın sırasını belirler; onay değildir.
- **Kişi adı:** Yazılmaz; sahip = MOD-0018 sahibi.

## Kararlar

| # | Karar | Söz (aktarılan) | Nerede | Zaman |
|---|---|---|---|---|
| 17 | Viewer engeli (FU32 DL-0) canlıya çıkana kadar main'den **hiçbir** Platform canlı yayını yapılmaz. Kayıt 11'in kapısı yalnız #476'yı ve "DL-0 main'e girene kadar" süresini kapsıyordu. Bu karar kapsamı genişletir: main'den yapılan bütün Platform yayınları bekler, bekleme de DL-0'lı Auth **canlıda** olana kadar sürer. | «Evet, yapılmasın» | CT · Destek sohbeti, aktarılan | 2026-12-03 |

## Neden soruldu

Rev 4'ün bağımsız incelemesinde F-4 bulgusu çıktı (`docs/records/reviews/MOD-0018-FU32/2026-12-03-256feb68.md`):

- #476 (`170cc09a2`) main'de olduğu için main'den yapılan her Platform yayını `crm.account-ship-to.read` anahtarını taşır.
- Viewer'a giden yollar, DL-0'ı içeren Auth canlıya çıkana kadar açık kalır: `DefaultRolePermissionTemplate.cs:223-229` ve `EntitlementPermissionSyncService.cs:667-671`.

Soru şuydu: "Viewer engeli canlıya çıkana kadar main'den hiçbir Platform canlı yayını yapılmasın mı?"

## Sonuç ve istek

- **Sıra:** DL-0'lı Auth, Platform ile aynı anda ya da ondan önce canlıda olur.
- **Bekleme kısa kalsın:** Sahibin isteği (CT · Destek aktardı) bu yöndedir. DL-0, paketin en küçük ilk dilimi olarak ayrı tutulur. Paket onaylanınca DL-0 kendi başına koda ve PR'a gider; öteki dilimlerin kapılarını beklemez.
- **Yayın:** MVP-1 sahibi yapar. Bu kararı ona CT · Destek iletir.

Bu kayıt commit'ten sonra değiştirilmez.
