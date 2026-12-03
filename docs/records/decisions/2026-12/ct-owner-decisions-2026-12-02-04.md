# CT sahip kararları — 2026-12-02 (4) (Beste) — MVP-4/5, D-25, MVP-6, MOD-0023-FU05, MOD-0178-FU02, #472

- **Tarih:** 2026-12-02. **Karar veren:** Beste, sohbette: "Depo ve planlama (MVP-4/5) önerilerin gibi; Satın alma menüsü (D-25) önerilerin gibi ama 10 yerinde kalmasın kaldırılsın; Lojistik ve S&OP (MVP-6) önerilerin gibi; İş akışı motoru (MOD-0023-FU05) da dediklerin gibi; 3D Depo Görünümü (MOD-0178-FU02) önerilerin gibi ama 20 için bir tane mockup sen yap; Satın alma DL-4 (#472) evet". Bu kayıt kod izni değildir; kod yalnız onaylı paketle yazılır.
- **Kaynak:** salt okunur hazırlık raporları (MVP-4/5, MVP-6, Platform; 2026-12-02), WP-PROC-COMMON-01 Revizyon 10 §11, bağımsız incelemeler `docs/records/reviews/MOD-0178/2026-12-02-8cbf01ff.md` (KOŞULLU) ve `docs/records/reviews/MOD-0023/2026-12-02-2a305583.md` (UYGUN DEĞİL).

| # | Konu | Karar |
|---|---|---|
| AA-1 | D-10 MOD-0188 karantina çözümü | Tek çözüm türü: gerekçeli "satırı hariç tut" (`Excluded`); çözen `demand.history-imports.review` sahibi ve yükleyen değil; hariç satır asla kabul edilmez; açık vaka ve dosya düzeyi engelleyici kalmayınca batch incelemeye uygun (`ApprovalBlocked` / `ValidationState` yeniden hesaplanır); denetim olayı `QuarantineRowExcluded`; AC-D03 geçerli. Paket r5. |
| AA-2 | MOD-0188 DL-3 | **Başlar** (MOD-0189 DL-2 ön koşulu). |
| AA-3 | D-11 mockup | Gerekmez; §11 yeterli; toplu kabul satır başına uçla, satır satır sonuç. |
| AA-4 | D-12 BOM patlatma | Yalnız MOD-0193 `explode` sonucu tüketilir; fire / verim yok; run başına `bomVersionId` sabit; BOM'suz ticari yolda patlatma yok. MOD-0189 yeni DL-5. |
| AA-5 | D-13 | MOD-0141 tarafına "MRP önerisinden talep" takip işi; otomatik aktarım yok, bağımsız onaylayıcı gerekçeyle manuel aktarır. MOD-0189 DL-6. |
| AA-6 | D-14 MOD-0191 | Kural DL-3'e (r8); r8 DL-2 kodu bittikten sonra birleştirilir; hata 409, mevcut öz onay kodu. |
| AA-7 | D-26 MOD-0181 | Yalnız `reject` (AwaitingApproval ve Approved+Refused dahil); `recount`, `resolve-integrity` kapsam dışı; mevcut `COUNT_SELF_APPROVAL_FORBIDDEN` (403) "onay ya da ret kararı" anlamına genişler; 7 dil metni; WMS-COUNT-BUNDLE 1.3.0 yalnız ekleme. Paket r9. |
| AA-8 | D-25 paket taşıyıcısı | `_LayoutTenantShell.cshtml` için dar Repo Scope satırı **MOD-0141**'e (D-13 revizyonuyla aynı tur); öteki beş modülün bağlantıları için sahip onayı bu kayıttır (XMC-001). |
| AA-9 | D-25 sunum farkları F-1…F-4 | Kabul. |
| AA-10 | Kullanılmayan yedi `Nav.Module.*` anahtarı | **Kaldırılır** (öneri "yerinde kalsın" idi; sahip değiştirdi). Kaldırma öncesi başka kullanım taraması zorunlu; 7 dil resx birlikte. |
| AA-11 | S-D3 MOD-0190 | Aynı anlık görüntüde beş rolün hepsi Approved → plan `Approved`; herhangi bir rol Rejected → plan hemen `Rejected` (son durum); yeniden imza yeni planla; durum değişikliği imzayla aynı işlemde denetime; yeni olay türü yok. Paket r7. |
| AA-12 | MVP-6 dal kuralı ve DL-8 | DL-8'in iki commit'i (`20aaffc78`, `9b89fd8c3`) **şimdi ayrı PR** ile main'e (merge commit); sonra MVP-6 işleri origin/main'den kısa dal (P-5 deseni). "Modül bitince tek PR" kuralından bilinçli sapma. |
| AA-13 | D-19 MOD-0192 | Kaynak, dönem başına kapasite ve kalem başına birim yük katsayısı MOD-0192'nin kendi verisi, planlamacı girer; yük = Demand v2 miktarı × katsayı; sonsuz modda aşan dönem darboğaz (Z-2). |
| AA-14 | FU05 tutar eşiği güveni (F-2) | `when` koşulunun okuduğu bağlam alanları yalnız **güvenilir tüketici başlatmasından** kabul edilir; genel (kişi) başlatmada `when` içeren tanım 400. |
| AA-15 | FU05 n'de m reddi (T-13) | **Çoğunluk:** ret, kalan adaylarla kotaya ulaşmak imkânsızlaşınca adımı reddeder; `all` modunda tek ret yeter; `any` modunda bütün adaylar reddedince ret. U-5 bu okumayla netleşir. |
| AA-16 | FU05 Auth | Auth'a yeni uç yok; doküman onayı rol dizini ayrımı ve yönetici zinciri `:n` eki Ali'ye sorulur (XMC-001). |
| AA-17 | FU02 stok miktarı (F-3) | `inventory.stock.read` olmayan kullanıcı yalnız boş / dolu görür; miktar, SKU ve lot sayısı yalnız `inventory.stock.read` ile. |
| AA-18 | FU02 K-5 | v1 tek sıra raf. |
| AA-19 | FU02 K-8 | Tek Three.js sürümü, yalnız gereken dosyalar; indirme öncesi sahip onayı. |
| AA-20 | FU02 K-10 | **CT bir mockup hazırlar** (sahip isteği). |
| AA-21 | FU02 K-11 | v1'de panelde stok durumu metni yok. |
| AA-22 | #472 | DL-4 güncellemesiyle Ali'nin onayı düşerse CT yeniden onay metnini hazırlar. |
