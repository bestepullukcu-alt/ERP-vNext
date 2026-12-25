# CT sahip kararları — 2026-12-01 (8) (Beste)

- **Tarih:** 2026-12-01. **Karar veren:** Beste, sohbette: "önerin gibi". Bu kayıt kod izni değildir.
- **Kaynak:** MOD-0141 Rev 5, MOD-0142 Rev 7, MOD-0143 Rev 6, MOD-0144 Rev 7, MOD-0145 Rev 7 taslaklarının (`696b69c0a`) açık soruları.

| # | Paket | Konu | Karar |
|---|---|---|---|
| J-1 | MOD-0141 | Süren (taslak / InProgress) mal kabul varken sipariş kapatma | **Reddedilir (409)**; kod adı CT önerisi (`PO_HAS_PENDING_RECEIPTS`). |
| J-2 | MOD-0143 | H-5 kapsamı: taslak (Draft) siparişe fatura; kapalı / iptal siparişin açık istisnasının onayı | İkisi de **422** (`PO_NOT_INVOICEABLE`, ad CT önerisi); kapalı / iptal siparişin istisnası yalnız **reddedilebilir**. |
| J-3 | MOD-0142, MOD-0143 | Tek seferlik bakım işlerinin (G-1 bağlama, Q-2 kapatma) denetim izi | İş raporu + dilim kabul kaydı yeterli; merkezi günlüğe kayıt yazılmaz (MOD-0143'te istisnadaki `ResolvedBy` bakım işareti kalır). |
| J-4 | MOD-0144 | Closed (ödülsüz) RFx'e sözleşme bağlama | **Reddedilir**; yalnız Awarded ve ödülü aynı tedarikçiye giden RFx (D-02 dar okuması kalır). |

İş kuralı (ekiplere duyurulacak etki): sipariş kapatılmadan önce faturası girilmiş olmalıdır; kapatılan siparişe fatura yakalanamaz (H-5, J-2).
