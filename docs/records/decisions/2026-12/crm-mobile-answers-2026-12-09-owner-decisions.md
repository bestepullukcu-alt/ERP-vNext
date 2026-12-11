---
status: kayıt — sahip kararları (2026-12-09)
kaynak: "Mobil Backend Beklentileri ve Cevaplar — 8 Aralık 2026" (mobil ekip, Claude Doc rev 20), "Yeni sorular" 11 ve 14
cevap belgesi: mobil ekibe Beste aracılığıyla iletildi (MOBILE-ANSWERS-2026-12-09; depoya alınmadı)
---

# CRM mobil cevapları — 9 Aralık sahip kararları

Kararlar CT · CRM oturumunda Beste tarafından verildi (2026-12-09; CT önerisi kabul). Kod ölçümleri `origin/main`
a728bdab6. Bu kayıt push, PR, birleştirme, kod ya da dağıtım izni değildir.

| # | Mobil soru | Karar | Pakette |
|---|---|---|---|
| K-FU09-7 | 11 — Uzaktan başlatılabilen üç tür (`remote-visit`, `phone`, `digital-detailing`) sabit mi; sözleşmeye "uzaktan izinli türler" alanı eklenebilir mi? | **Eklenir.** `GET api/crm/visit-execution/contract` yanıtı `remoteAllowedVisitTypes` alanını taşır. Değer, başlangıç kapısının kullandığı kümeyle aynı kaynaktan gelir (`VisitExecutionRules.RemoteExemptVisitTypes`, FU09); ikinci bir liste yazılmaz. Mobil "Uzaktan" seçeneğini bu listeye göre gösterir, listeyi koda gömmez | MOD-0155-FU09 §3.1, M-4, AC-9, S-51, Mobil notu madde 2 |
| K-FU06-21 | 14 — FU06'da sabitlenmemiş eski içerikleri kim, ne zaman kaydedecek? | **İçeriğin yazarı, FU06 canlıya çıkınca, bir kez kaydeder** (FU06 kural 2; toplu sabitleme komutu yok, K-FU06-1). Listeyi CRM ekibi `GET api/crm/knowledge/contents?filePinned=false` ile çıkarır, kiracının içerik yazarına iletir ve izler. Canlı kabul ölçümü: kiracıda bu liste boş | MOD-0162-FU06 §18, §19 |

Not (K-FU06-21): Beste "önerin gibi" diyerek onayladı. CT'nin bu soru için önerisi yalnız "yazar bir kez kaydeder, liste
FU06'da var" idi; "listeyi CRM ekibi çıkarır ve izler" ile "canlı kabulde liste boş" maddeleri CT'nin aynı öneriyi işler
hale getiren tamamlamasıdır. Sahip farklı isterse yalnız bu iki madde değişir.
