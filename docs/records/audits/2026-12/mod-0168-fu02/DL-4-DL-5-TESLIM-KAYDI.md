# MOD-0168-FU02 — DL-4 ve DL-5 teslim kaydı (2026-12-29)

Paket: `execution/domains/commercial-suite/module-packs/` altındaki MOD-0168-FU02, onaylı sürüm. Paket metni değişmedi;
pakete göre alınan kararlar burada yazılıdır.

## Teslim edilen

- **DL-4 (CRM):** Sipariş belgesi satan olarak distribütörü yazar. Her nüsha alıcısının dilinde basılır.
- **DL-5 (Platform):** Dış ön sipariş e-postasının dipnotu 7 dilde belgeyle aynı cümleyi kullanır. Depo iletim e-postasında
  temsilcinin adı vardır; eczane e-postasında yoktur. 26 şablon 1.0.0'dan 1.1.0'a yükselir; elle değiştirilmiş şablona dokunulmaz.

## Pakete göre kararlar

| Konu | Paket | Teslim |
|---|---|---|
| Satanın adı | e-postada yeni değişken öngörülür | Değişken eklenmedi. E-posta "satan distribütör" der, ad ekteki belgededir (AC-18) |
| Eski sipariş | AC-4: e-posta bugünküyle aynı | İstisna: dipnotun ikinci cümlesi eski siparişi de doğru anlatır; es, zh, ru'da depo sözcüğü düzeltildi |
| Arapça ve Çince belge | AC-20: Arapça nüsha sağdan sola | Geçici: ar ve zh alıcıya belge İngilizce ve notla basılır, e-posta ar / zh kalır. AC-20'nin bu yarısı açık; kalıcı yazı tipi işine bağlıdır |
| Platform izni (XMC-001) | istenmedi | İş sahibi 2026-12-29'da verdi; yalnız DL-5 dosyaları |

## Yayın

1. DL-4 ve DL-5 birlikte yayımlanır; önce Platform, sonra CRM.
2. Platform açılışında `notification.template.seed` günlüğü okunur; `KeptModified` 0'dan büyükse o şablonlar elle gözden geçirilir.
   Kiracının kendi şablonu ayrıca aranır.
3. Yayından önce sayılır: bekleyen ön sipariş e-postaları; ülkesi ar / zh dilli şirketin `transmission_failed` durumunda ve
   saklı belgesi olan siparişleri.

## Açık kalan

- Web'in ön sipariş yardım ve sütun metinleri (fatura cümlesi; es, zh, ru'da depo sözcüğü): DL-6.
- Dipnot çevirileri ana dil konuşanınca gözden geçirilmedi.
- Belge ile e-posta aynı cümleyi kullanır; belgenin İngilizce basıldığı ar ve zh'de cümle anlamca aynıdır.
