# MOD-0018-FU32 — sahip kararları 06

Bu bir ek kayıttır. 01…05 numaralı kayıtlar değiştirilmez.

- **Kaynak:** CT · Auth (Yetki kulesi).
- **Söz:** Sahibin bu sohbette doğrudan yazdığı sözdür.
- **Kişi adı:** Yazılmaz; sahip = MOD-0018 sahibi.
- **Onaylı paket sürümü:** sha256 `26dbfecb76ede7be87af80d48efde3307b81ec7f405dac75d4320813ec1c2783` (onay satırı `8481c07ea`, 2026-11-30 16:55).

## Kararlar

| # | Karar | Söz | Nerede | Zaman |
|---|---|---|---|---|
| 7 | K-11 kapandı, seçenek (b): FU31 kayıt 02 karar 7'deki açık istisna FU32'nin yeni fiziksel silme yollarına genişler. Bu yollar şunlardır: çapraz kural satırları (genişletilmiş `RevokeModuleAsync` ve çapraz geçiş adım 4) ile sayım ve geri çağırma profillerinin plan ve hak düşüşü silmeleri. Silme fiziksel kalır. Her silmeden önce `IRoleAuditRecorder` ile denetim satırı yazılır. | "Evet, FU31 gibi" | CT · Auth sohbeti, doğrudan | 2026-11-30, 16:55 onayından sonra |

## Soru nasıl soruldu

CT önerisi (b) idi. Gerekçe:
- aynı `rolePermissions` tablosu eşitlemede bugün bu yolla çalışıyor;
- silinmiş satırı geri getiren mantık bu düzene göre kurulu;
- SAP ve Oracle'da da rol yetkisi geri alınınca atama satırı kaldırılır, iz denetim kaydında kalır.

Seçenek (a) da anlatıldı: aynı tabloda iki silme davranışı, canlandırma kuralı, paket revizyonu.

## Kapsam sınırı

- Bu istisna yalnız FU32 paketinin K-11 satırında sayılan yollar içindir.
- Başka tabloya ya da başka modüle genişlemez.
- AGENTS.md §6'daki genel kural ("silme yalnız soft delete") geçerli kalır. Bu kayıt o kuralın sahip dayanaklı ve adlandırılmış bir istisnasıdır.

## Sonuç

K-11, DL-1…DL-5'in ortak kapısıydı; artık hiçbir dilimi engellemez. Öteki K soruları açıktır.

Bu kayıt commit'ten sonra değiştirilmez.
