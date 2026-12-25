# MOD-0018-FU32 — sahip kararları 07

Bu bir ek kayıttır. 01…06 numaralı kayıtlar değiştirilmez.

- **Kaynak:** CT · Auth (Yetki kulesi).
- **Söz:** Sahibin bu sohbette doğrudan yazdığı sözdür.
- **Kişi adı:** Yazılmaz; sahip = MOD-0018 sahibi.
- **Onaylı paket sürümü:** sha256 `26dbfecb…`.

## Kararlar

| # | Karar | Söz | Nerede | Zaman |
|---|---|---|---|---|
| 8 | K-10 kapandı, seçenek (a). Eşitleme rol atama sürümünü artırmaz. Token / önbellek bayatlığı en çok 120 dakika kabul edilir. Emsal: FU31 kayıt 09, K-6 (a); daha önce FU13 ve FU20. | "Evet, FU31 gibi" | CT · Auth sohbeti, doğrudan | 2026-11-30, karar 06'dan sonra |

## Soru nasıl soruldu

CT önerisi (a) idi. Gerekçe:
- hak değişikliği nadir bir olaydır;
- ek mekanizma gerekmez;
- SAP ve Oracle'da da rol değişikliği çoğunlukla bir sonraki oturumda ya da önbellek yenilenince geçerli olur.

Seçenek (b) de anlatıldı: her eşitlemede sürüm artışı, açık oturumların yenilenmesi, yeni kod ve test.

## Sonuç

K-10 "DL-1 başlamadan" gerekiyordu; artık DL-1'i engellemez. Kalan açık kararlar:
- K-12, K-13, K-14 ve K-6: MOD-0018 sahibinde;
- K-1, K-2, K-3, K-4 ve K-7: öteki modül sahiplerinde;
- K-5: yalnız bilgi.

Bu kayıt commit'ten sonra değiştirilmez.
