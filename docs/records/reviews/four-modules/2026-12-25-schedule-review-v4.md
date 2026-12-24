# Dört modül planı sürüm 4: kısa inceleme

> Tarih: 2026-12-25. İncelenen: `docs/roadmap/plans/four-modules-prerequisites-and-schedule-2026-12-25.md` sürüm 4, sha256 `6e3d73fc…1b6a63`.
> Önceki: `2026-12-25-schedule-review-v3.md`. İnceleyen planı yazmadı. Onay değildir.
> **[Ö]** = belgeden okundu ya da Python ile hesaplandı. **[T]** = yargı ya da varsayıma dayalı tahmin. Servis, test ve ekran çalıştırılmadı; kod dosyaları açılmadı.

## Sonuç: UYGUN, bir öneri değişikliğiyle

Hesap, sıra ve metin sahibe gösterilebilir. Önceki dört bulgu kapandı. Tek önemli görüş ayrılığım öneridedir (§1). §5'teki düzeltmeler küçüktür.

## 1. Bağımsız yargı: B mi, B2 mi?

**Hedef "10 Ocak'ta gerçekten kullanılan modül" ise öneri baştan B2 olmalı.**

| | B | B2 |
|---|---|---|
| 10 Ocak'ta gerçek kullanılan | Çalışan, Toplantı, Zaman | Aynı üçü; **artı** saat değişince yeniden sorma (OC-06) ve Zaman'ın K4–K9 işleri |
| İzin | Yalnız uydurma kişilerle gösterim | Prototip |
| Pay [Ö] | 1,70 saat | 23,60 saat |
| Günde 11 saat çalışılırsa [Ö] | 7 Ocak | 6 Ocak |
| 6 Ocak'a yetişme, oran ortalaması 1,0 [T] | yaklaşık %40 | yaklaşık %50 |
| Aynı, oran ortalaması 0,9 [T] | yaklaşık %65 | yaklaşık %80 |

Son iki satır benzetimdir: günde 12 saat, onaylar zamanında, işlerin süresi rastgele oynar. Oynama payını ben seçtim; sayılar kesinlik değil, iki seçeneğin farkını gösterir.

**B2 her derdi çözmez** [Ö]. FU06 ya da sürüm 7 onayı bir gün gecikirse B de B2 de 7 Ocak'ta biter. İkisinde de asıl sınır Çalışan zinciridir.

**"B ile başla, 28 Aralık akşamı B2'ye geç" ne kaybettirir?**

- **Kod:** neredeyse hiç. 28 Aralık akşamına kadar yalnız İ DL-1'in yaklaşık 6 dakikası harcanır. 29 Aralık akşamı 3,9 saat, 30 Aralık akşamı yaklaşık 4,9 saat olur; bunlar 11 Ocak'tan sonra işe yarar [Ö].
- **Hazırlık:** asıl bedel budur [T]. İzin sürüm 16'nın yazımı ve incelemesi, DL-1 ve DL-2 iş metinleri 27–28 Aralık'a sıkışır. Aynı iki günde FU06 metni yazılıp incelenmelidir ve onun hiç payı yok.
  Sahipten de iki söz (O-12, sürüm 16) erken istenir.
- **Geçiş ölçüsü yanlış soruyu soruyor.** Plan yalnız hız 12'nin altına düşerse geçiyor. Hız iyi çıkarsa B'de kalınır; 37,15 saat yine kimsenin kullanmadığı işe gider, OC-06 ve K4–K9 beklemeye devam eder.
  Yani B2'nin gerekçesi hız değil, hedeftir.

**"Baştan B2" ne kaybettirir?** 10 Ocak'ta izin isteme ve onayın çalışır gösterimi olmaz. Gerçek izin kullanımı da ileri kayar: 36,50 saatlik İzin kodu 11 Ocak'tan sonraya kalır, iki hatta yaklaşık bir buçuk günlük iştir.
Gerçek kullanım yine DL-4, DL-16 ve Ö-7'yi bekler; bunlar B'de de yoktur.

**Önerim:**

1. Sahibe 26 Aralık'ta tek soru: "10 Ocak'ta İzin'in deneme verisiyle çalıştığını göstermek şart mı?" Evet ise B, hayır ise baştan B2.
2. Yanıt gelmezse B2 sırasıyla başlanır. İlk iki günün kodu neredeyse aynıdır; B'ye dönüş 28 Aralık akşamına kadar açıktır. Bunun için İzin sürüm 16 metni, FU06 bittikten sonra yine hazırlanır.
3. B2'de pay gerçekten kalırsa İzin DL-1 ve DL-2 başlatılır. Pay önce zinciri korumak içindir.
4. Toplantı eki OC-06'yı, Zaman eki K0–K9'u baştan kapsasın. Yoksa geçişte ikinci paket turu gerekir.

Sahip "dört modül de bitsin" demişti. B2 bunu açıkça karşılamaz; B de karşılamaz, yalnız daha az görünür. Sahibe bu cümleyle söylenmeli.

## 2. Önceki bulgular

| Bulgu | Durum |
|---|---|
| D-1 "Yapamaz" listesi | Kapandı; §4'teki küçük ekler kaldı |
| D-2 İzin satırı, elle veri | Kapandı (§3.8) |
| D-3 FU08 birleştirme sözü | Kapandı (29 Aralık) |
| D-4 Ö-1a ve eskimiş cümleler | Kapandı |
| FU06 eşiği | Kapandı; birleştirmenin kayacağı yazılı |

## 3. Hesap denetimi (Python)

- **Toplamlar** [Ö]: A 290,40 · B 238,30 (Ç 68,30, Ö 65,50, İ 36,50, T 52,75, Z 15,25) · B2 216,40 (Ç 68,30, Ö 63,85, T 56,75, Z 27,50) · C 148,90. Hepsi tutuyor. Zincirler 77,75 ve 85,85.
- **Günler** [Ö]: A/B ve C tablolarının günlük ve biriken sayıları aynı. Bağ, izin günü ve aynı alan ihlali 0. Hiçbir hat 12 saati aşmıyor.
- **B2'nin gün tablosu planda yok.** Kendi sıralamamla 6 Ocak'ta, son iş Ö-4c 9,45'inci saatte bitiyor; planla aynı. B2 seçilirse gün tablosu yazılmalı.
- **Hız** [Ö]: günde 11,5 ve 11 saatte B 7, B2 6 Ocak; 10,5'te B2 7 Ocak. Plan ile aynı.
- **Onay gecikmesi** [Ö]: FU06, sürüm 7 ya da hepsi 1, 2, 3 gün gecikirse 7, 8, 9 Ocak. Plan ile aynı.
- **Çalışan sürüm 7'nin saatleri** ek taslağıyla aynı: DL-4 +1,5–2,5; DL-5 +2–3,5; DL-6 +0,5–1 [Ö]. Eki ben incelemedim.
- **Küçük:** Ö-3'ün beşinci çifti (yaklaşık 1 saat) B'de de gerekmez; onu yalnız Ç DL-9 ve İ DL-4 bekler, ikisi de A'dadır. Çıkarılırsa B 237,30 saat, pay 2,70 olur.
  Tek nedeni Ö-7'den önce Ö-3'ün bitmesidir; bu da yalnız A içindir.

**B2'nin ön koşulları doğru** [Ö]. Ö-1, Ö-2, Ö-4, Ö-5, Ö-6, Ö-9, Ö-10 ve E-5 Çalışan içindir, kalır. Ö-3'ün ilk dört çifti kalır; dördüncüsünü Ö-4c bekler. Beşinci çift, P-5, P-7 ve deneme verisi iner. Ö-7 ve Ö-8 yalnız A'dadır.

## 4. "Yapamaz" tablosu

**Dürüst ve büyük ölçüde eksiksiz.** Önemli bir eksik bulmadım. "Bugün de böyle" sütununu canlı ekranda ya da kodda doğrulamadım.

Eklenecek küçükler [Ö]:

- **Çalışan:** onaylayan, onay sayfasında bilgi isteyemez ve onayı devredemez (DL-5'in kapsam dışı satırı).
- **Toplantı:** devam toplantısında kişi çıkarılamaz, yer ve açıklama taşınmaz (OC-11). Gündem maddesi düzenlenemez, silinip yeniden eklenir (OC-12).
- **Zaman:** devredilen ya da iptal edilen görev listede yoktur; süre silinince not da gider.
- **B2 sütunu yok.** Tablo yalnız "A'da" diyor. B2'de OC-06 ve K4–K9 satırları "Var" olur, İzin'in bütün satırları "ekran yok" olur. Sahip B2'yi seçecekse bu sütun şart.

## 5. 26 Aralık'ın altı sözü en az mı

**27 Aralık sabahı başlamak için evet; altısından çıkarılacak yok.** Ama liste olduğundan hafif görünüyor:

- **Beş söz daha 27 Aralık sabahı gerekiyor:** Ö-9, Ö-5, S28, Ö-1b, Ö-1c. İkinci hat Ö-6'yı yaklaşık 2,6 saatte bitirir, sonra Ö-9 sözünü bekler [Ö]. Sahibe "26 Aralık'ta altı, ertesi sabah beş" denmeli;
  sabah yanıt veremeyecekse on biri birlikte istensin.
- **6. söz (CT dalını gönderme):** depo herkese açık. Ö-1a için istenen sır, e-posta ve kişi adı taraması bu dal için de yapılsın ve söze yazılsın. Plan bunu yazmıyor.
- **Eksik soru:** §1'deki tek soru. Yanıtı 27 Aralık'taki iki sözü değiştirir: "OC-06 insin" ve O-12'nin aceleliği.

## 6. Doğrulanmayanlar

Hız oranı, Windows, FU08'in ve kimlik tarafının günü, gerçek kod çakışması, "bugün de böyle" sözleri. §1'deki yüzdeler varsayıma dayanır.
