# CT sahip kararları — 2026-12-01 (9) (Beste)

- **Tarih:** 2026-12-01. **Karar veren:** Beste, sohbette: "Önerilerin gibi starter planına ekle hepsini". Bu kayıt kod izni değildir.
- **Kaynak:** bağımsız incelemeler `docs/records/reviews/MOD-0141/2026-12-01-f83faebf.md` F-1, `docs/records/reviews/MOD-0143/2026-12-01-63d5a9c3.md` F-1.

| # | Paket | Konu | Karar |
|---|---|---|---|
| L-1 | MOD-0141 (MOD-0142) | Kapatma / iptal sayımında FU01 durumları (H-6, J-1) | **ManuallyResolved** (sonlanmış) taslak mal kabul **sayılmaz** (stok hareketi yapmayacak). Çözüm bekleyen (InProgress, CompensationBlocked vb.) taslak sayılmaya devam eder; çözülünce engel kalkar. |
| L-2 | MOD-0141, MOD-0143 | Kapanmadan önce girilmiş ama eşleştirilmemiş fatura | Siparişte eşleştirilmemiş (Captured) fatura ya da açık istisna varken **sipariş kapatılamaz (409)**; kod adı CT önerisi. Duyurulacak iş kuralı: "sipariş kapatılmadan önce faturası girilmiş **ve eşleştirilmiş** olmalıdır." |

Yerel geliştirme sistemi (bilgi): Platform > Abonelik Planları > Starter planına MVP-5 depo modülleri (WAVE-PLANNING, PUTAWAY-PICKING-PACKING, CYCLE-COUNTING, BARCODE-RFID, THIRD-PARTY-LOGISTICS) ve satın alma modülleri (PROCUREMENT-REQUISITION-PO, PROCUREMENT-GRN, PROCUREMENT-INVOICE-MATCH, PROCUREMENT-CONTRACTS, PROCUREMENT-SOURCING) eklenir (Beste onayı); yerelde iki kiracı etkilenir (Grand Medical Group, CT Test). Yayın kapsam dışı.
