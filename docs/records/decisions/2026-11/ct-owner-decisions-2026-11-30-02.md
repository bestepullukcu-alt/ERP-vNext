# CT sahip kararları — 2026-11-30 (2) (Beste)

- **Tarih:** 2026-11-30. **Karar veren:** Beste, sohbette: "hepsi önerin gibi, PR açabilirsin"; "filoyu kapat"; test kiracısı "kalsın".
- Bu kayıt kod izni değildir (madde 6 ve 7 açık işlem izinleridir).

| # | Konu | Karar (CT önerisi kabul) |
|---|---|---|
| 1 | Demand v2 açık soruları (`demand-v2-open-questions-plain-2026-11-27.md`) | **Q-1** ayrı `runVersion` (yalnız durum geçişinde +1); **Q-2** MOD-0189'a dilim tablosu: DL-1 bugünkü kapsam, DL-2 bağlı koşu, DL-3 izleme ekranı, DL-4 teslim süresi ekranı; **Q-3** 409 / 503 / 404 / 422 ve önerilen kod adları; **Q-4** anlık hesap ucu `mrp.runs.read` altında önizleme olarak kalır; **Q-5** okuyan = istek içindeyse kullanıcı, değilse servis içi sistem aktörü; **Q-6** önce geçersiz UUID sayımı, sıfırsa `format: uuid` + yazımda doğrulama; **Q-7** iş etkisi kayıtta kalır, yalnız olaydan çıkar; **Q-8** üretici kanıtları yeni DL-3'te (A-7 aynı dilim); **G-2** `demandPlanVersion` = `contentVersion`; **G-3** yeni sözleşme sürümü yok, `sourceChecksum` önekli metin `MOD0188-CANONICAL-2/SHA-256:<digest>`; **G-4** Gateway üzerinden kullanıcı token'ı, `demand.plans.consume`; **G-6** `Superseded` → imza geçerli + bilgi, `Invalidated` → işaret + yeniden imza; **A-5** denetim alan listesi uygun. |
| 2 | MOD-0179 DL-2 XMC-001 | Onaylandı: X-6(a) Gateway +7, X-7 kayıt kodu öneki `TPX`, X-8 merkezi denetim +11, X-5' SSOR koleksiyon satırı, X-15' `Perm.Entity` satır adları. Q-14 CT kararı: yol b. Sıra: 0180 DL-5 → 0182 DL-4 → 0179 DL-2. |
| 3 | Ürün verisi (plan `product-from-mdm-program-2026-11-30.md` §8) | **B-1** seçici stoklanabilir satırı seçtirir (Item, SKU ya da Bitmiş Ürün); `itemId` + `skuId` birlikte dolar; **B-2** Brand / Model B tüketicilere kapalı kalır; **B-3** mal kabulde `Item` seviyesi şimdi (MOD-0142-FU02 adayı; kimlik ön kontrolüyle açılır); **B-4** MVP-2'yi merkezi ekip yürütür; **B-5** seçici önce, servis doğrulaması sonra. |
| 4 | Nil korelasyon kuralı | İadelerde (MOD-0186) de kökü kuran create'te reddedilir; MOD-0186 DL-6'ya ek (paket notu / revizyon CT). |
| 5 | Test kiracısı CT Test AC15 | Kalır (sonraki çok kiracılı testler için); veri silinmez. |
| 6 | Hatta alma | Filo kapatılır; CT doğrulaması VERIFIED olan üç iş MVP-1 hattına alınır: WP-0018-FIX-01 (`f729afec1`), satın alma manifestleri (`269fbf5d4` + `a72c574d4`, birlikte), MOD-0147 izin sertleştirmesi (`5b855c675`). P9C (`7172faafe`) üst commit'inin kabulünü bekler. |
| 7 | Docs PR | CT zincirindeki main'de olmayan kayıtlar için yeni docs PR'ı açılır (push ve PR izni); MOD-0187 r2 (`18c65871`) ve MOD-0185 r2 (`02ac2e24`) onay satırları Ali'ye (yazar CT). |
