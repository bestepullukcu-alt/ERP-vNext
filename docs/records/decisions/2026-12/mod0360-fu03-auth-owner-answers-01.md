# MOD-0360-FU03 — Auth kararları 01 (OD-6, KS-1, KS-5)

- **Tarih:** 2026-12-29
- **Karar veren:** Auth sahibi (paket künyesi `owner`).
- **Biçim:** kararlar kural olarak yazıldı.
- **Paket sürümü (OD-6 kararı anında):** r5, sha256 `2b8a2aeea5932e88d0a5001aa3e5a79769661bd3dc0e15632525715146b65129`. Kararlar r6'da işlendi.
- **Paket sürümü (KS-1 ve KS-5 kararı anında):** r10, sha256 `b7d8099d3a3a8fbc89c66e4d82eaf345c6e6659ad4acce2b3e392f2fdb4d4f30`. Kararlar r11'de işlendi.

## Teyit edilen üç karar (OD-6)

| # | Karar |
|---|---|
| 1 | Hesap ile kişinin bağı Auth'ta, kullanıcı kaydındaki `PersonId` alanında durur. |
| 2 | Bağ tek başına yetki vermez. |
| 3 | Bağı yazan uçlar servis belirteciyle çalışır. |

Aynı gün verilen OD-1 … OD-5 kararları ve CT'nin yorumları paketin Bölüm 20.1 tablosundadır.

## KS-1 — arama

- Arama yan yana 3 harf ister; parçalı kısa arama yapılmaz.
- Adının bütün parçaları 3 harften kısa olan kişi, tam adı yazılınca bulunabilmelidir.

## KS-5 — Ö-3 dizin servis çifti ile sıra

- Bu paketin kodu MOD-0018-FU36'dan hemen sonra girebilir.
- Ö-3'ün tarihi bu yüzden kaymaz.
- Ortak çift tablosunu aynı anda yalnız biri değiştirir; sonra giren ortak testi de günceller.
- İkisinin değiştirdiği başka bir Auth dosyası çıkarsa Ö-3 önce girer.

## Sınırlar

- Yön kararıdır; paket onayı değildir. Onay, o sürüme ait ayrı satırla verilir.
- Kod, birleştirme ya da canlıya çıkış izni değildir.
- "Belirtece yazılmaz" ve "okuma uçları iç anahtarla çalışır" cümleleri CT yorumudur; bu teyidin parçası değildir.
- Tam ad eşleşmesinin ayrıntısı, yalnız Çince metnin aranma biçimi ve çift tablosunun Ö-3'e ne zaman bırakılacağı da CT yorumudur (paket Bölüm 8.4 ve 7.5).
