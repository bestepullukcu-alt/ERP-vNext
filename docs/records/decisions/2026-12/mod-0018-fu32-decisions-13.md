# MOD-0018-FU32 — sahip kararları 13

Bu bir ek kayıttır. 01…12 numaralı kayıtlar değiştirilmez.

- **Kaynak:** CT · Auth (Yetki kulesi).
- **Söz:** Sahip sözünü bu sohbette doğrudan yazmadı. CT · Destek ve koordinasyon sohbeti sözü tırnak içinde aktardı (2026-12-03).
  Bu bir kapsam kararıdır; onay değildir.
- **Kişi adı:** Yazılmaz; sahip = MOD-0018 sahibi.
- **Paket sürümü:** rev 4 taslağı, sha256 `256feb68…` (commit `6afbe34e9`). Bu sürüm onaysızdır.

## Kararlar

| # | Karar | Söz (aktarılan) | Nerede | Zaman |
|---|---|---|---|---|
| 15 | K-17 kapandı, seçenek (a). `WarehouseOperator` `crm.account.lookup-validation` almaz. C-10 yalnız `crm.account-ship-to.read` taşır. | «Hayır, almasın» | CT · Destek sohbeti, aktarılan | 2026-12-03 |

## Soru nasıl soruldu

- **Soru:** "Depo çalışanı, sevk adresine ek olarak müşteri arama iznini de alsın mı?"
- **CT önerisi:** (a), en az yetki. Gerekçe: `WarehouseOperator` sevkiyat yaratmaz ve güncellemez
  (`PutawayPickingPackingEntitlementGrantProfile.cs:94-98`).
- **Kaynak:** paket @`6afbe34e9`, satır 980.

## Bilgi

MOD-0149 paketinin 875. satırı "sevkiyat rolleri iki anahtarı birlikte alır" der. Bu metni MVP-1 sahibine CT · Destek
bilgi olarak iletir. FU32 bu paketi değiştirmez.

## Sonuç

K-17 artık C-10'u engellemez. C-10'u engelleyen tek soru K-18'dir. Sahipte açık kalanlar: K-18, K-14, K-6.

Bu kayıt commit'ten sonra değiştirilmez.
