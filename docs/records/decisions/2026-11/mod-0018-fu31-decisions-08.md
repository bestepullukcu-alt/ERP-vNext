# MOD-0018-FU31 — sahip kararları 08

Bu bir ek kayıttır. 01…07 numaralı kayıtlar değiştirilmez.

- Kaynak: CT · Auth (Yetki kulesi).
- Söz, sahibin bu sohbette doğrudan yazdığı sözdür.
- Kişi adı yazılmaz; sahip = MOD-0018 sahibi.

| # | Karar | Söz | Nerede | Zaman |
|---|---|---|---|---|
| 16 | DL-1 dosya kapsamına iki Auth dosyası, yalnız okuma ekiyle girer (aşağıda). Paket değişmez. | "Evet, kabul et" | CT · Auth sohbeti, doğrudan | 2026-11-17 11:28 |

## Neden

- Tasarım kaydı 01 (`mod-0018-fu31-dl1-design-01.md`, F-1 tasarımı ve F-3) yerel denetim günlüğünü okumayı gerektirir:
  - kimliğiyle bir kaydın varlığı (K-B nesil seçimi, K-C taraması),
  - kiracının `role_permission_retraction_not_applied` kayıtları (K-D onarımı).
- Bugün `IAuthAuditService` yalnız yazar: `WriteEmptyRoleLoginAsync`, `WriteAsync`, `WriteOnceAsync` (`IAuthAuditService.cs:5-19`). Okuma üyesi yoktur.
- İki dosya paketin Repo Scope listesinde yoktur ve Protected Paths "Repo Scope dışındaki bütün Auth dosyaları"nı korur. Bu yüzden ek sahip kararıyla girer.

## Eklenen kapsam (yalnız DL-1 ve DL-2 için)

| Dosya | İzin verilen değişiklik |
|---|---|
| `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Interfaces/IAuthAuditService.cs` | Yalnız ekleme: tasarım kaydı 01'in istediği okuma üyeleri (kimlikle varlık, olay adı + kiracıyla liste). Her üye **varsayılan gövdeyle** girer: `=> throw new NotSupportedException(…)` (aynı dosyadaki `WriteOnceAsync` deseni, `:18-19`). Mevcut üyeler değişmez |
| `services/Diten.AuthService/src/Diten.AuthService.Persistence/Repositories/AuthAuditService.cs` | Yalnız ekleme: bu üyelerin uygulaması. Mevcut yöntemler değişmez. Sorgu var olan dizinleri kullanır (`MongoDbIndexConfigurations.cs:86-89`); yeni dizin, şema ya da koleksiyon yok |

**Bağlı koşullar:**
- `AddPersistence` parmak izi, DI kaydı ve `appsettings*` değişmez.
- Yeni yazma çağrısı yoktur; yazıcı envanteri bu iki dosya için değişmez.
- `EntitlementPermissionSyncService` kurucusuna `IAuthAuditService` eklenebilir. Bu, paketin saydığı aynı beş test yerinde mekanik kurucu güncellemesidir; yeni test yeri açmaz.
- Okuma üyeleri kiracı sınırlıdır: liste sorgusu `TenantId` süzgeci olmadan çalışmaz.
- AC-17'nin "dosya listesi Repo Scope'un alt kümesidir" ölçümü, bu iki dosya için bu kayda bakar.

Bu kayıt commit'ten sonra değiştirilmez.
