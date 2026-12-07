# CT sahip kararları — 2026-12-04 (01) (Beste) — MOD-0182 DL-4 FIX-01 etiket PDF dili; onay PR'ı izni

- **Tarih:** 2026-12-04. **Karar veren:** Beste, sohbette: "MOD-0182 FIX-01. Etiket PDF'inin dili B olsun MOD-0184 DL-3, MOD-0185 r3 açık sorularını tekrar sor pr açabilirsin bir de işlerimizin yüzdelerini söyle". Bu kayıt kod izni değildir; kod iş notunun §0 kapılarıyla başlar.
- **Kaynak:** `execution/domains/supply-chain-execution/work-packs/mvp5-wms/WP-0182-DL4-FIX01-label-language-nosniff.md` §2 ve §7 A-1 (commit `8d9613835`); KK-12 (`ct-owner-decisions-2026-12-03-06.md`); LL-4 (`…-07.md`), PP-2 (`…-11.md`).

| # | Konu | Karar |
|---|---|---|
| RR-1 (WP-0182-DL4-FIX-01 G-5 / A-1) | Madde 1: zh / ar etiket PDF dili | **Seçenek B** (CT önerisi): önizleme ve PDF aynı çizilen dili kullanır; cevapta `pdfLanguage` görünür; dil farkı sayfa dilinde not olarak gösterilir. Yeni yazı tipi, csproj paketi ve MOD-0176 / 0177 / 0181 ile ortak çözücü değişikliği yok. zh / ar PDF yazı tipi kararı servis genelinde tek kez verilir: **FU-0182-PDF-L10N** açılır, FU-0176-PDF-L10N ile birlikte tek karar (sahip Beste, TBD). |
| RR-2 (G-3 / G-4, CT) | Taban ve kuyruk sırası | Hat birleştirmesi bitti: CT tabanı **`9b57823f9`** (ana checkout hat dalı, 2026-12-04 00:21 ff). Kod kuyruğunda FIX-01 sıradaki iştir (LL-4, PP-2). |
| RR-3 | Onay PR'ı | Beste push / PR izni verdi: origin/main'den kısa onay dalı (AA-12 deseni), PR'ı satırın yazarı açar, birleştirme Ali'de (merge commit). İlk içerik MOD-0023-FU05 r6d (`6b1fec2b…`) inceleme + onay satırı; MOD-0185 r3 bağımsız inceleme UYGUN olunca aynı PR'a eklenir. Bu izin yalnız bu onay dalı içindir; main'e doğrudan push, force ve başka dal yok. |
