# MOD-0018-FU32 — sahip kararları 08

Bu bir ek kayıttır. 01…07 numaralı kayıtlar değiştirilmez.

- **Kaynak:** CT · Auth (Yetki kulesi).
- **Söz:** Sahibin bu sohbette doğrudan yazdığı sözdür.
- **Kişi adı:** Yazılmaz; sahip = MOD-0018 sahibi.
- **Onaylı paket sürümü:** sha256 `26dbfecb…`.

## Kararlar

| # | Karar | Söz | Nerede | Zaman |
|---|---|---|---|---|
| 9 | K-12 kapandı, seçenek (c). Var olan kiracılara FU32 rolleri ve satırları Auth içinde, Q358 desenli tek seferlik bir koşucuyla ulaşır. Koşucunun üç kipi vardır: Off, DryRun, Apply. Önce DryRun ile kiracı başına ne yazılacağı kaydedilir, sonra uygulanır. Başka modüle dokunulmaz. | "Tek seferlik koşucu" | CT · Auth sohbeti, doğrudan | 2026-11-30, karar 08'den sonra |

## Ölçüm ve soru

- **Ölçüm:** Platform'da `TenantSubscriptionChangedV1` yalnız abonelik değişikliğinde yayımlanır (`TenantSubscriptionTransactionWriter.cs`). Bütün kiracılara yeniden gönderen bir araç yok. Bu yüzden (b) seçeneği başka modülde iş açardı (XMC-001).
- **CT önerisi:** (c). Desen FU31 DL-2'de (q10a koşucusu) bugün kabul aşamasındadır.
- **(a) da anlatıldı:** Eski kiracılar, hakları değişene kadar rol almaz; bu, kayıt 01'deki "var olan kiracılar dahil" sözüyle çelişir.

## Sonuç ve sonraki adım

- Seçenek (c) yeni kod ister. Pakete şunlar eklenir:
  - yeni Repo Scope satırları;
  - koşucunun kabul maddeleri (DryRun yazmaz, Apply ikinci koşuda sıfır yazma, sahipli Mongo);
  - hangi dilimde koşacağı.
- Bu bir paket revizyonudur: bağımsız inceleme ve sahibin yeni «onayla» sözü gerekir.
- Revizyon, sahibin öteki açık kararları (K-13, K-14, K-6) alındıktan sonra tek seferde yazılır.
- Üçüncü tur son bakışın üç DÜŞÜK bulgusu da aynı revizyonda kapanır.
- Ortamda kimin, ne zaman koşacağı teslim kaydına yazılır.

Bu kayıt commit'ten sonra değiştirilmez.
