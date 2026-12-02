# CT sahip kararları — 2026-11-30 (6) (Beste)

- **Tarih:** 2026-11-30. **Karar veren:** Beste, sohbette (2…6 tek tek aynen, "diğerleri önerin gibi"). Bu kayıt kod izni değildir.
- **Kaynak:** MOD-0141 / 0142 / 0143 / 0145 Revizyon 2 bağımsız incelemeleri (`docs/records/reviews/MOD-014x/2026-11-30-*.md`).

| # | Konu | Karar |
|---|---|---|
| V-1 | Fatura eşleşme ekranının listesi (istisna kuyruğu mu, fatura kayıtları mı) | **AÇIK** — Beste soruyu anlamadı; yeniden anlatılacak. MOD-0143 bu karara kadar bekler. |
| V-2 | Sunucu modundaki listelerde dışa aktarma (Excel / CSV) | **Bu turda yazılır**, liste diliminin (DL-5) içinde; uç, sözleşme satırı ve dosyalar paket kapsamına açıkça girer. |
| V-3 | Teklif puanlama ne zaman başlar (MOD-0145) | Puan **yalnız kapanış tarihi geçtikten sonra** (ya da kapanış tarihi yoksa) girilebilir; ilk puan teklif kabulünü kapanış tarihinden önce kapatamaz. |
| V-4 | "Gönderen kendi talebini onaylayamaz" kuralına istisna | **Yok** (kiracı yöneticisi dahil); ikinci kullanıcı tanımlanır. |
| V-5 | Taslak siparişte tedarikçi / talep bağı | **Değiştirilemez**; sipariş silinir, yeniden açılır. |
| V-6 | Teklif puanını kim görür | Şimdilik RFQ'yu okuyabilen herkes (`procurement.sourcing.read`); gizlilik gerekirse ayrı iş. |
| V-7 | MOD-0142 ↔ MOD-0142-FU01 sırası | **Önce FU01**: FU01 DL-1 (PR #467) main'e girmeden MOD-0142'nin DL-4 ve DL-5 dilimleri başlamaz; ortak dosyalarda FU01 önce yazar. |
| V-8 | Sözleşme etkinleştirmedeki sahte `WF-` kimliği (MOD-0144) | **Kaldırılır** (R-3 ile aynı ilke); komut denetime bağlanır (R-5). |
| V-9 | R-5'in MOD-0140 DL-6'nın dokunduğu dört komuta uygulanması | **Şimdi hayır**; MOD-0140 Rev 9.5 değişmez. Bu komutların denetim borcu kendi paketlerinin sonraki revizyonunda kapanır. |

CT kararı (teknik, incelemelerin ortak F-1 bulgusu): mevcut `ValidationBehavior` doğrulayıcı hatasında **400** döner. Yeni uçlarda gövde kuralı kayıt okunduktan sonra handler içinde uygulanır ve **422** döner (sıra 403 → 404 → 409 → 422); mevcut uçlardaki 400 davranışı ölçülüp pakete "bugün 400, hedef 422, davranış değişikliği" diye yazılır.
