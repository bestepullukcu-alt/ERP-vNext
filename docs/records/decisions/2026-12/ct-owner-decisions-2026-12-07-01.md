# CT sahip kararları — 2026-12-07 (01) (Beste) — UUID elle giriş alanlarının "ara ve listeden seç" seçicisine çevrilmesi

- **Tarih:** 2026-12-07.
- **Karar veren:** Beste, sohbette seçenekli yanıtla (AskUserQuestion). Bu kayıt push, PR ya da merge izni değildir.
- **Tetikleyen:** Beste'nin canlı ekran geri bildirimi: `/SupplyChain/Claims` "Yeni Talep" penceresi sevkiyatı UUID olarak elle istiyor ("Sevkiyatın UUID değerini girin"); kullanıcı için zor.
- **CT ölçümü (MVP-1 hattı `ee02dfe11`, `*.tr.resx`):** Aynı desen Hasar Talepleri (MOD-0187, sevkiyat), Yükler (MOD-0185, taşıyıcı + sevkiyatlar + liste süzgeci "Taşıyıcı Kimliği (UUID)"), Kapasite Planları (MOD-0192, plan), S&OP Planları (MOD-0190, plan + senaryo) ekranlarında var. Emsal çözüm: MOD-0186 İadeler uygun-sevkiyat seçicisi (paket r10 §35.3; Web `GET /SupplyChain/Returns/api/eligible-shipments` → `queryShipments` 3.5.0).
- **Paket engeli:** MOD-0187 paketi `shipmentId`'yi `{"type":"string","format":"uuid"}` tanımlar ve ":195 … paging/sorting/search … may [not] be invented" der; seçici paket kapsamı dışındadır.

| # | Konu | Karar |
|---|---|---|
| CCC-1 | Yetki yolu | **Karar kaydı + iş notu yeter** (AAA-2 / BBB-7 emsali, bilinçli istisna). Paket metinleri (0187, 0185, 0192, 0190) bir sonraki revizyonda hizalanır; o paketler için `pack_approval.py` bu değişiklikte istisnayı taşır ve PR açıklamasında belirtilir. Kapsam yalnız: UUID metin kutusunun, var olan okuma sözleşmeleri (ör. `queryShipments`, taşıyıcı/plan listeleri) üzerinden çalışan "ara ve listeden seç" seçicisine çevrilmesi, Web adaptörü, 7 dil metni ve testleri. Servis sözleşmesi değişmez; yeni servis ucu bu istisnaya girmez (gerekirse ayrı karar). |
| CCC-2 | Sıra | **MOD-0184 DL-3'ten hemen sonra** önce Hasar Talepleri (MOD-0187) seçicisi; Yükler MOD-0185 DL-3'e, Kapasite / S&OP MOD-0190 / MOD-0192 sıradaki işlerine ek olarak girer. |
| CCC-3 | Hasar Talebi "Kanıt Referansları" | **Şimdi metin, sonra dosya.** Bugün alan serbest metin (paket §631, §305: yalnız referans, yükleme yok, arama ucu yok). **Şimdi:** yardım metni ne yazılacağını örnekle söyler (tutanak no, CMR / irsaliye no, fotoğraf dosya adı), 7 dil; Hasar Talepleri seçici işine eklenir, sözleşme değişmez. **Sonra:** MOD-0262-FU01 belge deposu main'e girince ayrı işte "Dosya ekle" (referans = belge kimliği); o iş paket revizyonu ister, bu istisnaya girmez. |
