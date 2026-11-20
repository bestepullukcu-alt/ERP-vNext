# MOD-0186 İadeler — korelasyon "C yolu" sahip kararı (2026-11-20)

Sahip: Beste (MVP-6 hattı, 2026-11-17'den beri). Kayıt: MVP-1 / MVP-5 CT oturumu.

## Neden

CT bağımsız incelemesi (2026-11-20, main `2de950edc`): Gateway gelen `X-Correlation-Id`'yi kabul etmez, kendi değerini üretir
(`gateway/Diten.ApiGateway/Observability/EdgeCorrelation.cs:17`). İade adaptörü yazma isteklerinde sevkiyatın `lifecycleCorrelationId`'sini
bu başlıkla gönderir (`SupplyChainReturnsController.cs:17,26,30`); servis sevkiyat köküyle karşılaştırır (`ReturnRepository.cs:31,71,109`,
`ReturnReceiptCoordinator.cs:50`). Sonuç (çıkarım, canlıda ölçülmedi): Gateway arkasında her oluşturma ve geçiş 409
`CORRELATION_ROOT_MISMATCH` alır; testler sahte servis yankısı (`ReturnsClaimsHttpHost.cs:43`) yüzünden yakalamaz. Aynı gün canlı MOD-0183
turu (CT, 2026-11-20) C yolunun sevkiyatlarda Gateway arkasında çalıştığını ölçtü (oluşturma 201, üç geçiş 200, POD 201).

## Karar (Beste, 2026-11-20 — "tamam iadelere de uygula")

MOD-0183 r11'deki C yolu iadelere uygulanır:
1. İade kaydının korelasyon kökünü servis belirler: oluşturmada servisin aldığı değer (Gateway'in ürettiği `X-Correlation-Id`).
2. Sonraki komutlarda, §34 Received yolunda ve tekrar isteğinde istek korelasyonu sevkiyat köküyle karşılaştırılmaz; yalnız iz olarak
   loglanır. `CORRELATION_ROOT_MISMATCH` iade uçlarından kalkar (sabit Loads için kalır).
3. Web adaptörü her işlemde kendi UUID'sini gönderir; sevkiyat kökünü okumaz.
4. İade olayları ve audit saklı iade kökünü taşır; sevkiyata bağ `ShipmentId` üzerindendir (ek belge :76 "inherited Shipment root" kuralı
   bilinçli olarak değişir — CT-APR-02'de teyit edilir).

## Sonuç işler

- Paket: MOD-0186 r11 (yeni §36, AC RC-1…RC-9, dilim DL-6); bağımsız inceleme (CT-APR-02) ve onay satırı (CT-APR-01) gerekir.
- Sözleşme: SHIPMENT-BUNDLE yeni sürümü + `returns-semantics` ek belgesinin yeni sürümü (sürüm türü CT kararı); DL-6 bunlar hatta gelmeden
  birleşmez.
- 0187 (Hasar talepleri) ve 0185 (Yükler) aynı desen için incelemede (`LoadRepository.cs:17,45`).
