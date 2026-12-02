# MDM-0220-DL1 — onay yolu, dağıtım dondurması ve aktarım izi için sahip kararı

tarih: 2026-11-19
karar veren: sahip, bu oturumda kendi tıklamasıyla (soru kartı, üç soru)
kayıt eden: CT · Ürün ana verisi (mdm-ct-02)
dayanak: §22 revizyonu tur 1 incelemesi docs/records/reviews/MOD-0220/2026-11-19-c3a7dcb9-son-bakis.md (F-1, F-3, F-4) ve paket yazarının ölçümü (2026-11-19): oluşturma isteği isteğe bağlı ApprovalStatus alıyor, doğrulama yok (LegalEntityModels.cs:47, :150, :250-253); sihirbaz alanı göndermiyor (wizard.js:269-302), ekrandan açılan her şirket Draft; oluşturmadan sonra değeri değiştiren komut, uç ya da onay akışı yok (LegalEntitiesController.cs:56-96, Features/Approvals'ta yok). Sonuç: DL-1 + FU-RCS-15 sonrası ekrandan açılan hiçbir yeni şirket kayıt kodu, birim ya da pozisyon alamazdı. Eski kopyalar Activate/Suspend/Archive'da belgeyi bütünüyle yazıp alanı açıkça Draft (1) yapar (RepositoryBase.cs:40-52).

## Karar 1 — onay yolu (F-4, O-1)

Seçenekler: "Şimdilik onaylı açılsın (Önerilen)" · "Onay işlemi + ekran düğmesi" · "Onay işlemi, yalnız arka uç".
Karar: "Şimdilik onaylı açılsın (Önerilen)".
Gerçek bir onay akışı gelene kadar yeni şirketler APPROVED oluşturulur; oluşturma isteğindeki onay değeri yok sayılır (tanımsız sayı yazılamaz). Bugünkü davranışın gerisine düşülmez (bugün de onay kapısı yok); 26 Kasım hedefi tutar. Gerçek onay akışı (DRAFT/SUBMITTED/REJECTED üreten) ayrı bir pakettir; o gelene kadar bu üç değer yalnız aktarım dışı eski veride ve testlerde bulunur.

## Karar 2 — dağıtım sırasında eski kopyalar (F-1)

Seçenekler: "Kısa dondurma (Önerilen)" · "Dondurma yok".
Karar: "Kısa dondurma (Önerilen)".
Canlı öncesi sayımdan tüm eski kopyalar kapanana kadar şirket oluşturma ve etkinleştirme / askıya alma / arşivleme yapılmaz (işletme talimatı; kod değişmez). Ardından yeniden sayılır; artış ya da açıkça DRAFT yazılmış etkin satır varsa canlıya çıkış durur.

## Karar 3 — aktarım izi (F-3)

Seçenekler: "Kalıcı makbuz (Önerilen)" · "En iyi çaba yeterli".
Karar: "Kalıcı makbuz (Önerilen)".
Aktarılan her şirket için MDM'de katı LegalEntity belgesinin dışında ayrı bir koleksiyona, aynı işlem içinde kalıcı makbuz yazılır; Platform'a dokunulmaz. MDM'nin kendi denetim listesi (tests/architecture/audit-ledger/Diten.MdmService.md) ve AuditTrailStandardTests sayısı buna göre güncellenir.

Bu karar kod, commit, push ya da dağıtım izni değildir.
