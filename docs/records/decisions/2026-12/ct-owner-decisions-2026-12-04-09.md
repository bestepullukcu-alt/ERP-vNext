# CT sahip kararları — 2026-12-04 (09) (Beste + CT) — MOD-0147 D-17d inceleme bulguları; MOD-0185 oluşturma satırında ad; MOD-0185 onay PR'ı

- **Tarih:** 2026-12-04.
- **Karar veren:**
  - ZZ-1, ZZ-2, ZZ-3: Beste, sohbette seçenekli yanıtla (AskUserQuestion).
  - ZZ-4, ZZ-5: CT (WW-8: satın alma sözleşmesinin tek yazıcısı merkez CT).
- Bu kayıt kod izni değildir.
- **Kaynak:**
  - `docs/records/reviews/MOD-0147/2026-12-04-fd8d4546.md` (D-17d, KOŞULLU; F-1, F-2 ÖNEMLİ)
  - `docs/records/reviews/MOD-0185/2026-12-04-590fe882.md` (r4d, UYGUN)
  - `ct-owner-decisions-2026-12-04-08.md` YY-3

| # | Konu | Karar |
|---|---|---|
| ZZ-1 (WW-6'yı netleştirir; MOD-0147 inceleme F-2) | MOD-0140 `listSuppliers` imleç düzeltmesinin kapısı | **Yalnız canlıya çıkış kapısıdır.** MOD-0147 DL-4 geliştirmesi düzeltmeyi beklemez. Düzeltme `main`'e girmeden DL-4 canlıya çıkmaz. Kapının kapanma ölçütü MOD-0140 düzeltme işinin kanıt testidir: 50'den fazla tedarikçili fikstürde her tedarikçiye tam bir kez erişilir. |
| ZZ-2 (YY-3'ü netleştirir; MOD-0185 r4d CT yorumu) | Oluşturma (Draft) satırında ad | **Evet.** Oluşturma satırı da işlemi yapanın görünen adını kayıt anında taşır. Geçmişin bütün satırları aynı biçimdedir. |
| ZZ-3 | MOD-0185 onay PR'ı | Hemen açılır. Onay satırı r4d baytlarına (`590fe882…86f4e1`) bağlanır. Karar ve inceleme kayıtları aynı PR'a girer. MOD-0147 düzeltilip dar bakıştan geçince ayrı PR'la gider. |
| ZZ-4 (CT; MOD-0147 inceleme F-1) | MOD-0147 dışa aktarma | Sınır **ortak 50 000 satırdır** (`ListExportContract.MaxRows`); üstü 413 `EXPORT_TOO_LARGE` döner. Bu, MOD-0185 TT-2 ve VV-1 emsalidir. Yazım ortak `ListExportWriter` ile yapılır: CSV'de formül önekli hücre etkisizleştirilir, XLSX'te hücreler metin olur. Formül önekli tedarikçi adıyla kabul satırı ve sabotaj eklenir. `format` ve `columns` davranışı MOD-0185 LU-25'teki gibidir. |
| ZZ-5 (CT; MOD-0147 inceleme F-4) | `SupplierEvaluator` anahtar kümesi | Şablon tam olarak şu üç anahtarı verir: `supplychain.supplier-performance.read`, `.evaluate`, `.publish`. `.risk-manage` şablona girmez: manifest bu anahtarı bildirmiyor ve onu isteyen uygulanmış bir uç yok. Bu küme YY-2 ve YY-7'den türetilmiştir; Auth kulesine bu satırla bildirilir. |
