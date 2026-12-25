# MOD-0018-FU31 — sahip kararları 09

Bu bir ek kayıttır. 01…08 numaralı kayıtlar değiştirilmez.

- Kaynak: CT · Auth (Yetki kulesi).
- Söz, sahibin bu sohbette doğrudan yazdığı sözdür.
- Kişi adı yazılmaz; sahip = MOD-0018 sahibi.

| # | Karar | Söz | Nerede | Zaman |
|---|---|---|---|---|
| 17 | Paketin "DL-1 başlamadan" bağımlılıklı üç açık kararında (paket Açık kararlar K-6, K-7, K-12) paketin (a) önerisi kabul edildi. | "Önerileri kabul et" | CT · Auth sohbeti, doğrudan | 2026-11-17 12:30 |

## Kabul edilen seçenekler

| Karar | Seçenek | Anlamı |
|---|---|---|
| K-6 | (a) | Eşitleme rol atama sürümünü artırmaz. Token / önbellek bayatlığı en çok 120 dakika kabul edilir (FU13; FU20 emsali). DL-2 koşucusu `Apply`'da sürümü zaten artırır |
| K-7 | (a) | Bu paket `supplychain.shipments.read` (MVP-6 anahtarı) vermez. Ad alanı MVP-6'nındır (PKS-001 §4) |
| K-12 | (a) | Elle atama 409 davranışı belgelenir, kod değişmez. Var olan `Module` satırı varken `AssignPermissionCommand` 409 `PermissionAlreadyGranted` döner (AC-15). (b) FU29'un işleyicisine dokunurdu |

## Kaynak ve etkisi

- Kararlar paketin Açık kararlar tablosundadır; paket değişmez.
- Ready-for-dev Checklist'teki "K-6, K-7, K-12 teyit edildi" maddesi bu kayıtla karşılanır.
- Bu kararlar, DL-1 promptunun ikinci bağımsız incelemesi (2026-11-17) açık olduklarını gösterince sahibe soruldu.

Bu kayıt commit'ten sonra değiştirilmez.
