# MOD-0033-FU04 — kararlar 02

Bu bir ek kayıttır. Kayıt 01 değiştirilmez.

- **Kaynak:** CT · Auth (Yetki kulesi). Kararları CT · Destek ve koordinasyon sohbeti 2026-12-03'te iletti.
- **Tür:** K-1, K-4 ve K-8 CT kararıdır (teknik okuma ve sıra). Sahibe sorulmadı; gerekçeleri aşağıda. K-6'daki onaylayan kişiyi
  CT · Destek aktardı. Bu kayıt onay değildir: paket bağımsız incelemeden geçer ve sahibin kendi «onayla» sözünü ister.
- **Kişi adı:** Yazılmaz; sahip = MOD-0018 / Auth sahibi.
- **Paket sürümü:** rev 2 taslağı, sha256 `d5cb0823…` (commit `1315b3fbe`), onaysız. K satırları pakette `:594` ve sonrasında.

## Kayıt 01'deki soru metnine düzeltme

Kayıt 01 sahibe sorulan soruyu şöyle yazdı: "Tedarikçi uygunluk okuması için ayrı izin adı ve yeni küçük Auth paketi açılsın mı?"

CT · Destek 2026-12-03'te sorunun tam metnini şöyle aktardı:

> "Tedarikçi uygunluk okuması için ayrı bir izin adı (`TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER`) ve yeni küçük bir Auth paketi açılsın mı?"

Yanıt aynıdır: «Evet, açılsın». Kayıt 01'deki alıntıda ad eksikti. Bu kayıttan sonra geçerli metin yukarıdakidir.

## Kararlar

| # | Konu | Karar | Gerekçe | Karar veren | Zaman |
|---|---|---|---|---|---|
| K-1 (i) | Audience adı | `TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER`. **Kapandı.** | Ad, sahibe sorulan sorunun içindeydi ve sahip «Evet, açılsın» dedi. MOD-0140 `:375` aynı adı öneriyor. | CT (sahibin yanıtının okunuşu) | 2026-12-03 |
| K-1 (ii) | "Ayrı izin adı" ne demek | Soruda adı verilen şey servis audience'ıdır. Yeni RBAC izin anahtarı açılmaz. **Kapandı.** | Sorudaki ad bir audience literalidir, izin anahtarı biçiminde değildir. Ayrıca servis token'ı izin claim'i taşımaz (MOD-0140 `:375`). | CT | 2026-12-03 |
| K-4 | Ortak politika dosyasında sıra | Seçenek (a): önce FU03 DL-1, sonra FU04. Main'de bu dosyaya aynı anda tek değişiklik olur. Her dal, bir öncekinin birleşmesinden sonra main'den açılır. **Kapandı.** | Aynı dosyaya yedi paket dokunuyor (paket "Order" bölümü). FU04'ün AC'leri FU03'ün kapalı çift listesine dayanıyor; FU03'süz FU04 ölçülemez (inceleme c95cdc09, F-2). | CT (teknik sıra) | 2026-12-03 |
| K-6 | FU04'ü MOD-0033 adına kim onaylar | Auth sahibi, FU03'teki gibi. Onay sırası gelince ondan alınır. **Kapandı.** | FU03 emsali. | CT · Destek aktardı | 2026-12-03 |
| K-8 | Hedef tarih | Tarih yazılmaz. Pakette "FU03 DL-1 main'e girdikten sonra ölçülür" yazar; ön bilgideki `2026-12-10` önerisi kalkar. **Kapandı.** | FU04, FU03 DL-1'i bekliyor ve FU03'ün onayı sıkı okumada henüz geçersiz. Ölçüme dayanmayan bir tarih yazılmaz. | CT | 2026-12-03 |

## Açık kalanlar

- **K-2 ve K-5:** CT · Destek sahibe tek soru olarak soruyor ("yalnız SupplyChain; Treasury şimdilik dışarıda"). Yanıt ayrı bir
  kayda yazılır.
- **K-3 ve K-9:** sonra sorulur. K-3, MVP-6 sahibiyle; K-9, Procurement alıcısı ve SupplyChain istemcisi hazır olunca.
- **K-7:** CT işi. **K-10:** DL-2'de.

## Pakete yansıma

Bu kapanışlar paketin bir sonraki revizyonunda (rev 3) K tablosuna ve ön bilgiye işlenir. Rev 3, rev 2'nin dar kör incelemesinden
sonra yazılır; o inceleme şu an çalışıyor ve incelenen sha değişmesin diye paket şimdi değiştirilmez.

Bu kayıt commit'ten sonra değiştirilmez.
