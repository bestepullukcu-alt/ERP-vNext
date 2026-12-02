# CT sahip kararları — 2026-12-01 (1) (Beste)

- **Tarih:** 2026-12-01. **Karar veren:** Beste, sohbette: "8 karar önerin gibi olsun", "Alinin mdm paketleri onayını da yap", "Admin rolüne de izni yap", "Yanıtı olduğu gibi gönder", "Ct zinciri için yerel etiketlere izin veriyorum". Bu kayıt kod izni değildir.
- **Kaynak:** satın alma Revizyon 3 incelemeleri (`docs/records/reviews/MOD-014x/2026-11-30-*.md`), süreç fark analizi (yeni konuşma, `karar-listesi.md`, Beste'nin yerel klasörü; depoda değil).

## 1. Satın alma — Revizyon 3 açık soruları

| # | Konu | Karar |
|---|---|---|
| W-1 | MOD-0145: RFQ kazananı seçimi (award) | Puanlama gibi **yalnız kapanış tarihi geçtikten sonra** (ya da kapanış tarihi yoksa); aksi 409. MOD-0145'e dar ek; yeniden inceleme gerekir. |
| W-2 | MOD-0142: DL-2 ve DL-3'ün web dosyaları | FU01 DL-3'ü **beklemeden** yazabilir; ortak dosyada FU01 önce birleşmişse onun üstüne yazılır (V-7 korunur). |
| W-3 | MOD-0142: GRN dışa aktarma sözleşme satırı | **Bu paketin DL-5'ine** girer (V-2 ile aynı ilke). |
| W-4 | MOD-0144: süre dolumu kuralları | İncelemedeki **ilk iki kural kabul**. |
| W-5 | MOD-0144: çıkmaz durumlar | `Expired` sözleşme **feshedilebilir**; `InReview` sözleşme **Draft'a geri çekilebilir**. |
| V-1 | MOD-0143: fatura eşleştirme ekranının listesi | **İstisna kuyruğu** (yalnız uyuşmayan faturalar); bütün faturalar listesi ayrı iş. 30 Kasım (6) kaydındaki V-1 "AÇIK" bu satırla kapanır. |

Fark analizinden işe alınanlar (sahibi CT):

- K-090, K-158, K-225: onaysız siparişe mal kabul **422** ile reddedilir; sipariş satırı doğrulanır → MOD-0142 revizyonu.
- K-159: mal kabul sipariş durumunu (`PartiallyReceived` / `Received`) günceller → MOD-0142 revizyonu.
- K-160: sipariş kapatma ve iptal → MOD-0141'in sonraki revizyonu (Revizyon 3 onaylanana kadar açılmaz).
- K-117: tedarikçi ekranından belge ekleme / onaya gönderme → önce CT koddan ölçer, sonra `WP-PROC-COMMON-01`.

## 2. MDM paketleri (Ali'nin onay isteği)

Beste üç paketi onaylar (2026-12-01):

- MOD-0220 §22 revizyonu, `0227b308` (whole_pack=MDM-0220-DL1)
- MOD-0290-FU07 rev 7, `6237e54f`
- MOD-0290-FU08, `910a0f92`

Yöntem: onay satırlarını Ali'nin kulesi yazar (yazar `GMG-ERP`, onaylayan Beste `bestepullukcu-alt`), PR'ı Ali açar, Beste merge commit ile birleştirir (`pack_approval.py` PR açan = satır yazarı, açan ≠ birleştiren). CT bu satırları yazmaz.

## 3. Yerel geliştirme ortamı — Admin rolü

Canlı tur için yerel geliştirme sisteminde (localhost:5001) Admin rolüne satın alma ve dalga (wave) izinleri verilir. Yayındaki ortam ve başka kiracı bu kararın kapsamında değildir.

## 4. Süreç testi — fark analizi kararları

Yeni konuşmaya gönderilen yedi madde (toplu kabul, istisnalarla; MVP eşlemesi kayıtlardaki gibi — MVP-4: MOD-0188, 0189, 0191; MVP-6: MOD-0183…0187, 0190, 0192; kalite modülleri tek başlık "MVP dışı, ertelendi, bilgi"; K-182 / K-192 MOD-0188 AC-D07 açma kapısı; belgeyle çelişen 14 kararda karar geçerli; ilk süreç P-03).

## 5. MOD-0190 S&OP imzaları (K-217, K-218, K-219)

| # | Konu | Karar |
|---|---|---|
| S-D1 | İmza rolü yetkisi | **Rol başına izin**: kişi yalnız izni olduğu rol adına imza atar. |
| S-D2 | Görev ayrılığı | Aynı kişi aynı anlık görüntüde **en çok bir rol** imzalar. |
| S-D3 | Plan durumu | **AÇIK — öneri:** beş rolün hepsi Approved → plan `Approved`; herhangi bir Rejected → plan `Rejected`. Beste onaylayınca kapanır. |

İş notu: `execution/domains/supply-chain-execution/work-packs/mvp6/WP-0190-SIGNOFF-SOD-01-role-permission-and-plan-state.md`.

## 6. CT zinciri

Yerel etiket `ct-chain-2026-12-01` → `2067d1287` (push yok, dal yok).
