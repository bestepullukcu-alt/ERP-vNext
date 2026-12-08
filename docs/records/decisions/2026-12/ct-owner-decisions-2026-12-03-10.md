# CT sahip kararları — 2026-12-03 (10) (Beste) — MOD-0147 D-17 mockup BRIEF açık soruları (Q-1…Q-13)

- **Tarih:** 2026-12-03. **Karar veren:** Beste, sohbette: "1 öneri gibi 2 öneri gibi 3 öneri gibi 4 öneri gibi 5 gözüksün 6 öneri gibi 7 öneri gibi 8 kullanıcı seçsin 9 öneri gibi 10 öneri gibi 11 öneri gibi 12 mockup kapsamında senin ekleme istediğin bir şey varsa ekleyebilirsin 13 öneri gibi". Bu kayıt kod izni değildir; kapsam D-17 paket revizyonuna (NN-7 B) yazılır, bağımsız inceleme ve Ali (GMG-ERP) onay satırı ister (NN-9).
- **Kaynak:** `execution/domains/supply-chain-execution/work-packs/mockups/supplier-performance/BRIEF-MOD-0147-supplier-scorecard.md` §10 (commit `ef78f2e0c`); `ct-owner-decisions-2026-12-03-08.md` (MM-1), `-09.md` (NN-6…NN-9).

| # | Konu | Karar |
|---|---|---|
| OO-1 (Q-1) | Değerlendirme formunda tedarikçi seçici kaynağı | Tam tedarikçi listesi (`listSuppliers`); değerlendirme yapan rol tedarikçi okuma iznini alır (var olan anahtar, yeni anahtar uydurulmaz). OnHold / Blocked / Inactive tedarikçiler de seçilebilir. |
| OO-2 (Q-2) | Tedarikçi adı | Ekranda MOD-0140'tan okunarak gösterilir; karneye / değerlendirmeye kopyalanmaz. |
| OO-3 (Q-3) | Karne listesi sayfalama / dışa aktarma | Servise sunucu tarafı sayfalama eklenir (sözleşme ek sürümü); standart DataTable; sunucu tarafı CSV dışa aktarma (BL-452 emsali). |
| OO-4 (Q-4) | Risk bandı özet kartları | v1'de yok; yalnız bant süzgeci. Özet ucu sonraki revizyon. |
| OO-5 (Q-5) | `CANCELLED` durumu | **Süzgeçte görünür** (CT önerisinden farklı; Beste). |
| OO-6 (Q-6) | Puanlama politikası sürümü | Karne detayında bilgi satırı; sözleşmeye alan eklenir. |
| OO-7 (Q-7) | Not / açıklama | Yanıtlarda döner (sözleşme ek sürümü); ekranda okunur. |
| OO-8 (Q-8) | `submittedAt` | **Kullanıcı seçer** (CT önerisinden farklı; Beste). Varsayılan, alt/üst sınır ve gelecek tarih kuralı revizyonda paket ile hizalanır. |
| OO-9 (Q-9) | Formda puan önizlemesi | Evet, "önizleme" etiketiyle; kesin puan sunucudan. |
| OO-10 (Q-10) | 409 DUPLICATE_EVALUATION | Yanıta mevcut kaydın kimliği eklenir; ekranda "Mevcut değerlendirmeyi aç" bağlantısı. |
| OO-11 (Q-11) | Sayfa yapısı | İki ayrı sayfa (Karneler, Değerlendirmeler); menü Satın Alma → Tedarikçiler altında; rota ve sayfa anahtarını CT revizyonda önerir. |
| OO-12 (Q-12) | K-168…K-170 kaynak eksik | Mockup kapsamı esas alınır; CT gerekli gördüğü eklemeyi yapabilir. CT eklemeleri: (a) karne detayında "Bu tedarikçinin önceki dönem karneleri" bölümü — var olan liste ucunun tedarikçi süzgeciyle, yeni uç yok; (b) değerlendirme detayından ilgili karneye ve karneden kaynak değerlendirmeye bağlantı. Risk kısmı ve yeni metrik eklenmez (MOD-0216 sonrası). |
| OO-13 (Q-13) | Oluşturma için ek izinler eksikse | "Yeni değerlendirme" düğmesi gizlenir (UAS-001 ile uyumlu); sunucu yine 403 döner. |
