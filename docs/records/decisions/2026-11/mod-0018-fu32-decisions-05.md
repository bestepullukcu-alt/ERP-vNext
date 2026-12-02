# MOD-0018-FU32 — sahip kararları 05

Bu bir ek kayıttır. 01…04 numaralı kayıtlar değiştirilmez.

- **Kaynak:** CT · Auth (Yetki kulesi).
- **Söz:** Sahibin bu sohbette doğrudan yazdığı sözdür.
- **Kişi adı:** Yazılmaz; sahip = MOD-0018 sahibi.

## Kararlar

| # | Karar | Söz | Nerede | Zaman |
|---|---|---|---|---|
| 6 | K-8 kapandı: hedef tarih 2026-12-18. İki seçenek vardı: 18 Aralık ya da 31 Aralık. 31 Aralık, açık kararlar gecikirse daha güvenli tarih olarak sunuldu. | "18 Aralık" | CT · Auth sohbeti, doğrudan | 2026-11-30, 16:44 ölçümünden sonra |

## Neden üçüncü sürüm

İkinci sürüm (`5ae0f834a`, sha256 `71e3b35d…`) son bakışta UYGUN çıktı. Ancak künyesi `status: draft` ve hedef tarihi TBD. Onay aracı, `draft` künyeli sürüme yazılan onay satırının kodu yetkilendirmediğini söylüyor; bu satır silinemez de. Ölçüm: MOD-0033-FU03 kayıt 02, 2026-11-30 15:29.

Üçüncü sürüm her durumda yeni bir incelemeden geçecek. Bu yüzden ikinci tur son bakışın dört DÜŞÜK bulgusu da bu sürümde kapanır (`docs/records/reviews/MOD-0018-FU32/2026-11-30-71e3b35d.md`):
- F-1: K-3 satırındaki fazla hücre;
- F-2: AC-15'te K-13'e bağlılık;
- F-3: dilim kapısı tablosunda K-12, ayrıca DL-3 için K-4 (a) var olan kiracı AC'si (AC-29);
- F-4: K-14 (b) dosyasının Repo Scope'a yazılması.

Kapsam, dilimler ve açık K soruları değişmez. Hiçbir K sorusu bu kayıtla kapanmaz; K-8 dışında hepsi açık kalır.

## Henüz izin verilmeyenler

Paket onayı yalnız sahibin üçüncü sürüme vereceği «onayla» sözüyle verilir. Kod, push ve PR bu kayıtla izinli değildir.

Bu kayıt commit'ten sonra değiştirilmez.
