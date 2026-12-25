# CT sahip kararları — 2026-12-04 (10) (Beste) — MOD-0140 `listSuppliers` imleç düzeltmesi: yol ve onay biçimi

- **Tarih:** 2026-12-04.
- **Karar veren:** Beste, sohbette seçenekli yanıtla (AskUserQuestion). Sorular sade dille ve seçeneklerin bedeliyle soruldu.
- Bu kayıt push, PR ya da merge izni değildir.
- **Kaynak:**
  - `execution/domains/procurement/work-packs/WP-0140-CURSOR-FIX-01-list-suppliers-cursor.md` (taslak; açık sorular K-1, K-2)
  - `ct-owner-decisions-2026-12-04-09.md` ZZ-1 (yalnız canlıya çıkış kapısı)
  - Kök neden: `SupplierQueryHandlers.cs:19-22` listeyi `Name`, `SupplierId` sırasıyla diziyor; `:25-28` sonraki sayfayı yalnız `SupplierId` ile süzüyor (origin/main `fa6b5d517`)

| # | Konu | Karar |
|---|---|---|
| AAA-1 (iş notu K-2) | Düzeltme yolu | **B — ad sırası kalır.** Liste `Name`, sonra `SupplierId` sırasıyla gelmeye devam eder. Sonraki sayfa imleci iki alanı birlikte taşır (ad + kod), süzgeç aynı ikili sırayı kullanır. Seçenek A (yalnız kod sırası) seçilmedi. Sonuçları: SUPPLIER sözleşmesinde imlecin anlamı için eklemeli sürüm gerekir (sürüm numarası ve metni iş notunda, sözleşme yazıcısı merkez CT — WW-8). Listeyi tüketen ekipler (MOD-0148, MOD-0119, MOD-0289 ve Inventory karantina seçicisi) sürüm notuyla bilgilendirilir; Inventory için XMC-001 bildirimi. |
| AAA-2 (iş notu K-1) | Onay biçimi | **Karar kaydı yeter.** Paket (MOD-0140 Rev 9.5, §20 `:755` "Bu pack düzeltmez") revize edilmez. Kodlama yetkisi ZZ-1 + bu kayıt + iş notudur. CT notu: bu, "onaylı paket olmadan kod yok" kuralının sahip kararıyla bilinçli istisnasıdır. Kapsam yalnız imleç/sıralama düzeltmesi, kapanış testi ve sözleşmenin eklemeli metnidir; başka davranış değişikliği bu istisnaya giremez. |
