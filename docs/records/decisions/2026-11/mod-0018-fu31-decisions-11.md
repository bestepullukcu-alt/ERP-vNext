# MOD-0018-FU31 — sahip kararları 11

Bu bir ek kayıttır. 01…10 numaralı kayıtlar değiştirilmez.

- Kaynak: CT · Auth (Yetki kulesi).
- Söz, sahibin bu sohbette doğrudan yazdığı sözdür.
- Kişi adı yazılmaz; sahip = MOD-0018 sahibi.

| # | Karar | Söz | Nerede | Zaman |
|---|---|---|---|---|
| 19 | DL-2 tasarım kaydı 02'nin iki ayrılığı kabul edildi: D-6 ve D-4/1 (aşağıda). | "Evet, ikisini kabul et" | CT · Auth sohbeti, doğrudan | 2026-11-19 10:22 |

## Kabul edilen ayrılıklar

| # | Ayrılık | Neyin yerine geçer | Neden |
|---|---|---|---|
| D-6 | Koşucunun `RowLifetime` tanımları (q10a) için yazdığı "revoked" kayıtları ve K-D onarımları `IRoleAuditRecorder.RecordOnceAsync` ile yazılır: yerel kayıt kesin, Platform'a iletim en iyi çaba. Geri çekme kayıtları yalnız yerel kalır. Q358 ve G7 bugünkü gibi iletmez. | Paketin Audited Events bölümündeki koşucu cümlesi (satır 993-997): koşucu satırları doğrudan `AuthAuditLog`'a yazılır ve iletilmez | DL-1 ile aynı kimlik ailesinde kaydı ilk yazan sahiplenir. Koşucu iletmeseydi, kaydı önce koşucunun yazdığı yarışta DL-1'in depo silmesi merkezi günlüğe hiç gitmezdi. Bu, MOD-0178 sahibinin K-1 şart 4 (b) ölçümünü ("merkezi iletim çağrılıyor", kayıt 03) bozardı |
| D-4/1 | Koşucu silmeden önce eksik "granted" kaydı yazmaz. | Tasarım kaydı 01 K-B 1. adımı, yalnız koşucu yolu için | Koşucunun sildiği satırlar FU31 eklemesi değildir: şablondan gelmiş `System` satırıdır ya da FU31'den önce genel döngüyle verilmiş `Module` satırıdır. Koşucu "granted" yazsaydı, DL-1'in ilk koşusunun aynı kaydı yazıp iletmesini önlerdi. Paketin Audited Events'i de koşucu için "granted" saymaz |

## Etkisi

- DL-2 tasarım kaydı 02 bu iki konuda pakete ve tasarım kaydı 01'e göre önceliklidir. Öbür her konuda öncelik kaydın kendi kuralına uyar.
- Paket değişmez. Kabul kaydı bu ayrılıkları anar.
- DI, `appsettings*`, dizin ve şema değişmez. `IRoleAuditRecorder` Application DI'da zaten kayıtlıdır.

Bu kayıt commit'ten sonra değiştirilmez.
