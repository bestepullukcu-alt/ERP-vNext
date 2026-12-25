# Ali'nin yanıtları — ürün etkinleştirme, A-1, Auth davranışları (2026-12-01)

- **Kaynak:** Ali'nin Beste'ye mesajı (sohbete Beste aktardı, 2026-12-01). Bu kayıt kod izni değildir.

| # | Konu | Ali'nin kararı / bilgisi |
|---|---|---|
| A-1 | Ürün etkinleştirmenin kiracı bazında açılması | Öneri doğru yön; **MOD-0290-FU04 revizyonu** olarak planlanıyor. Ek şartlar: (1) şablonu olmayan kiracıda gönderim hiçbir kayıt açmadan reddedilir; yarışta da kilit bırakılır (bugün Platform 404/409 dönerse kalem kalıcı kilitleniyor; geri alma yalnız 400/403'te var). (2) `ApproverPositionId` kalkar; onaycı kiracının ITEM-ACTIVATION şablonunun adımında tanımlanır. Platform'da servis kimliğiyle şablon / yayım okuyan uç ayrı bir **MOD-0023** işi. |
| A-2 | Ara yol (akışı yayında servis genelinde açmak) | **Yapılmayacak.** Açılırsa şablonu ya da onaycısı olmayan her kiracıda gönderilen kalem kalıcı kilitleniyor; iptal ya da zaman aşımı yok. |
| A-3 | Tarihler | FU04 revizyonu onaya **2026-12-04**, MDM kodu **2026-12-09**; Platform ucunun tarihi ayrıca gelecek. |
| A-4 | Yayında elle kurulacaklar | Platform `TrustedWorkflowStartAuthorization` satırı (Diten.MDM / ITEM-ACTIVATION), Auth servis istemci kaydı, MDM servis kimliği ayarları, her kiracıda şablon kurulumu. Akış tamamen HTTP üzerinden. |
| A-5 | `mdm.product-master.read` (A-1 işi) | Kabul. Kod MDM kulesinin onay satırı PR'ında gelir (3 satır + FU06 kodu, modül 1.4.0). **#465 birleşince** PR açılır; 2026-12-03 tutuyor. Canlı sırası: önce Auth, en son MDM. |
| A-6 | Kurulum aracının dayandığı Auth davranışları | Değiştiren iş yok. Not: rolde aynı izin modül hakkıyla zaten varsa açık atama **409 PermissionAlreadyGranted**; araç 409'u "zaten var" kabul etmeli. |
| A-7 | Yayın soruları (test kiracısı, workflow modül hakkı, çalışan commit, güven ayarları) | Ali ayrıca dönecek. |

Sonuç: süreç testinde aktif ürün gerektiren koşular (P-03 dahil) yayında FU04 + MOD-0023 ucu gelene kadar bekler; ayar değişikliği yapılmaz.
