# MOD-0018-FU31 — sahip kararları 10

Bu bir ek kayıttır. 01…09 numaralı kayıtlar değiştirilmez.

- Kaynak: CT · Auth (Yetki kulesi).
- Söz, sahibin bu sohbette doğrudan yazdığı sözdür.
- Kişi adı yazılmaz; sahip = MOD-0018 sahibi.

| # | Karar | Söz | Nerede | Zaman |
|---|---|---|---|---|
| 18 | DL-2 tasarım kaydı 02, D-9 için öneri (a) kabul edildi. DL-1'in sert silmesi (`TryRemoveByIdAsync`) satırın ömrüne bağlanır: süzgeç `IsDeleted = false` ve `AssignedAt = L` koşullarını da taşır. Değişiklik ve testi DL-2 iş paketinde yapılır. | "Evet, ekle" | CT · Auth sohbeti, doğrudan | 2026-11-19 09:52 |

## Neden soruldu

- DL-2 koşucusu satırı yumuşak siler.
- Yönetici aynı anahtarı yeniden atarsa aynı belge `Id`'si `Manual` olarak, yeni bir ömürle canlanır.
- DL-1'in sert silmesi yalnız `Id + TenantId` ile süzer. DL-1'in kendi "revoked" kaydını yazdığı an ile silme arasındaki pencerede bu sıra oluşursa, yöneticinin elle verdiği izin kayıtsız silinir.
- Bu durum yalnız DL-2 ile doğar. Bulgu, tasarım kaydı 02'nin ilk kör incelemesinden gelir (bulgu 2).

## Eklenen kapsam (yalnız DL-2 iş paketi için)

Bu üç dosya paketin DL-1 Repo Scope'undadır; DL-2 Repo Scope'unda değildir. Bu kayıtla DL-2'ye girer.

| Dosya | İzin verilen değişiklik |
|---|---|
| `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Interfaces/IRolePermissionRepository.cs` | `TryRemoveByIdAsync` imzası satırın ömrünü (`AssignedAt`) alır. Başka üye değişmez |
| `services/Diten.AuthService/src/Diten.AuthService.Persistence/Repositories/RolePermissionRepository.cs` | `TryRemoveByIdAsync` süzgecine `IsDeleted = false` ve `AssignedAt = ömür` eklenir. Başka yöntem değişmez |
| `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/EntitlementPermissionSyncService.cs` | Yalnız `TryRemoveByIdAsync` çağrı yerleri ömrü geçirir. DL-1 davranışı başka yerde değişmez |

DL-1'in testleri bu değişiklikle aynen yeşil kalmalıdır. Sahte depolardaki `TryRemoveByIdAsync` uygulamaları yalnız imzaya uyacak kadar güncellenir.

**Bağlı koşullar:**
- Yeni yazma çağrısı yoktur; yazıcı envanteri değişmez.
- DI, `appsettings*`, dizin ve şema değişmez.

Bu kayıt commit'ten sonra değiştirilmez.
