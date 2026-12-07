# MOD-0290 — Bitmiş Ürün (FG) onay akışı ayrı FU paketi (sahip kararı, aktarılan söz)

tarih: 2026-12-07
karar veren: sahip (Ali, GMG-ERP); söz CT · Destek ve koordinasyon oturumunca aktarıldı: "Evet, ayrı FU paketi"
kayıt eden: CT · Ürün ana verisi (mdm-ct-02)
kapsam: yalnız paket yazımı. Kod, dağıtım, push ya da PR izni değildir.

## Soru

"Bitmiş Ürün onay akışı MOD-0290 altında ayrı bir FU paketi olarak mı açılsın?"

## Dayanak (ölçüm, origin/main fa6b5d517, salt okunur alt ajan Opus 5.5)

- `FinishedGoodsController.cs` yalnız drafts, cancel-draft ve operator uçlarını taşır (:43, :52, :72). `mdm.finished-goods.submit` manifestte tanımlıdır ama hiçbir uç kullanmaz; kodda "No Finished Good identity submit exists yet" yazar (`StockFlagGate.cs:44`).
- Eksik olanlar: gönderme ucu, komut ve işleyici, karar uygulama, kurtarma, iş akışı şablonu (`product-identity-templates.json`'da FG yok), Platform tüketici listesi satırı, Auth geliştirme güven eşlemesi. Var olanlar: işlem kaydının depolaması (P1A) ve izin anahtarları.
- Kapsam MOD-0290 ana paketinde yalnız plan: §21 "Finished Good Phase 1.5 proposal — planning only" (:3450), P1 plan (:4239), onaylı yalnız P1A depolama (:4691-4697). Sahibin 9 açık kararı var (:4576-4601). Ana paketin approvals.tsv satırı yok.
- Keşif: FG MOD-0290'ın veri nesnesi (Blueprint ve SoR sahibi MOD-0290); MOD-0018-FU17 yalnız Auth izin işi.
- Neden: MVP-1 (Beste) Aktif Bitmiş Ürün gerektiriyor; bugün FG yalnız Taslak kalabiliyor.

## Karar

1. FG onay akışı MOD-0290 altında ayrı bir FU paketi olarak yazılır (FU numarası `verify_module_id.py` ön kontrolüyle belirlenir; uydurulmaz).
2. Kapsam: FG gönderme + onay/ret uygulaması + kurtarma. Geri çekme, emeklilik ve iptal sahipliği kapsam dışında.
3. MOD-0290 §21'deki 9 sahip kararı pakette kapatılır; her biri kule önerisiyle sahibe tek tek sorulur.
4. Platform ve Auth satırları (şablon, tüketici listesi, geliştirme güven eşlemesi) XMC-001 ile ayrıca sorulur.
5. Onaylayan: Ali (GMG-ERP). Sıra: ön kontrol → module-pack-author (model ve effort yazılı) → kör bağımsız inceleme → sahip onayı → kod.
6. Öncelik: süren MDM-0220-DL1 + MDM-FU07-DL1 birleştirme dalgasından (tam test ve PR) sonra. Tarih paket yazılınca verilir.
