# CT sahip kararları — 2026-12-02 (5) (Beste) — MOD-0023-FU05, MOD-0188 r5, onay turları, sayım "Yeniden dene"

- **Tarih:** 2026-12-02. **Karar veren:** Beste, sohbette: "hepsi önerin gibi". Bu kayıt kod izni değildir.
- **Kaynak:** bağımsız incelemeler `docs/records/reviews/MOD-0023/2026-12-02-3eb075f7.md`, `docs/records/reviews/MOD-0188/2026-12-02-a434d2d8.md`, `docs/records/reviews/MOD-0181/2026-12-02-12c98829.md` ve `-746afb6f.md`; paket açık noktaları T-14, T-16, T-17, R5-1…R5-3, Ö-R9-1, Ö-R9-2.

| # | Konu | Karar |
|---|---|---|
| BB-1 | FU05 T-16 "herhangi biri" | `decision` yazılmamış adım bugünkü tek ortak görev (ilk onay ya da ilk ret sonucu belirler); açık `decision.mode: any` aday başına görev, biri onaylarsa geçer, bütün adaylar reddedince ret; rol onaycısı yalnız `decision` yazılmamış adımda. |
| BB-2 | FU05 T-14 paralel adımda süre dolması | Örnek `TimedOut`; açık kardeş görevler aynı işlemde kapanır. |
| BB-3 | FU05 T-17 ilk onaydan sonra güvenilir iptal | İptal edilebilir: tüketicinin bildiği görevden bağımsız olarak örnek ve açık görevler kapanır (iptal örnek düzeyinde çözülür; sözleşme biçimi değişmez). |
| BB-4 | MOD-0188 R5-2 karantina ekranı | Talep planlama ekranları işine (D-11) eklenir. |
| BB-5 | MOD-0188 R5-3 hariç satırlı batch | Hariç satırlar sayılmaz; başka uyarı yoksa `Validated`. |
| BB-6 | MOD-0188 hariç satırlı hafta (inceleme F-1) | Hiçbir zaman `Verified*` değil; düzeltilmiş satır yeni yüklemeyle gelene kadar "eksik kabul" (`IncompleteAcceptance`). |
| BB-7 | Onay turları (R5-1, Ö-R9-2) | MOD-0188 r5, DL-3 ile aynı onay turunda; MOD-0181 r9, D-26 kodundan hemen önce. |
| BB-8 | Sayım Fark İzi "Yeniden dene" (Ö-R9-1) | Canlı turda ölçülür; doğrulanırsa düzeltme planına küçük madde (D-31). |
