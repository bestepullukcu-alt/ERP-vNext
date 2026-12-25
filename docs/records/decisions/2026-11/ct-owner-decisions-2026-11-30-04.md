# CT sahip kararları — 2026-11-30 (4) (Beste)

- **Tarih:** 2026-11-30. **Karar veren:** Beste, sohbette: "hepsi önerin gibi". Bu kayıt kod, push ya da PR izni değildir.

## 1. MOD-0190 r4 incelemesinin iki orta bulgusu

| # | Konu | Karar |
|---|---|---|
| S-1 | Kaynağı `Invalidated` olan imzalı planın işareti yalnız izinli kullanıcının ilk okumasında konuyor (servis kimliği yok) | **(a)** Pencere **sahip kabulü** olarak pakete yazılır; AC eklenir (görüntüleme işareti tetikler, işaret tektir, işaretli plan sonraki adıma girmez); "zero writes" ifadesi düzeltilir. MDM / Auth servis kimliği gelince pencere kapatılır. |
| S-2 | `Superseded` talep planına yeni capture | **(a)** Açık bir hata koduyla **reddedilir**; mevcut imzalar geçerli kalır; "usable" ifadesi mevcut imzalarla sınırlanır. MOD-0188 değişmez. |

İki düşük bulgu (H-1 kapsamı, hata önceliği) CT tarafından r5'te kapatılır.

## 2. MVP-2 Satın alma — beş karar (kaynak: paket yazarı raporu 2026-11-30)

| # | Konu | Karar |
|---|---|---|
| M-1 | İşleme kapalı tedarikçi red kodu | **`SUPPLIER_NOT_ELIGIBLE`** (422). MOD-0140 Rev 9.4 bu adla kalır. |
| M-2 | Talep onayı (MOD-0141) | MOD-0023 gelene kadar modül içinde basit **Onayla / Reddet**; talebi gönderen kendi talebini onaylayamaz; reddedilen talep kapalı kalır. |
| M-3 | Liste ekranları | Sunucu moduna taşıma ortak düzeltmenin **son dilimi**. Ortak `personalization-client.js` kaynaklı doğrulayıcı satırı **bilinen sapma** olarak kaydedilir; kaydetmeyen "Düzenle" eylemi gizlenir. |
| M-4 | Sözleşmede para birimi boş | Şimdi **reddedilir**; MDM bağlantısı gelince MDM'den okunur. |
| M-5 | Teklif puanı | Ayrı izin **`procurement.sourcing.evaluate`**. MOD-0141…0145 revizyonlarını **Ali** onaylar; paket başına **tek** revizyon. |

## 3. M-1 düzeltmesi — red kodunun adı (Beste, 2026-11-30, "önerin gibi")

MOD-0140 Rev 9.4 incelemesi (F-1) `SUPPLIER_NOT_ELIGIBLE` adının hat dalında AuthService / MOD-0360-FU01 tarafından başka bir kural için kullanıldığını gösterdi. **M-1 değişti:** Satın almanın red kodu **`SUPPLIER_NOT_TRANSACTABLE`** (422). Auth koduna dokunulmaz. Rev 9.5 bu adla yazılır; iş paketleri ve MOD-0141…0145 revizyonları aynı adı kullanır.
