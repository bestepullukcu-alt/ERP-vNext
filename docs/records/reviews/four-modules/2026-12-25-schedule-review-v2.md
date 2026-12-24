# Dört modül planı sürüm 2: kısa bağımsız inceleme

> Tarih: 2026-12-25. İncelenen: `docs/roadmap/plans/four-modules-prerequisites-and-schedule-2026-12-25.md` sürüm 2, sha256 `a740d6aa…ffa21c`.
> Önceki inceleme: `2026-12-25-schedule-review.md`. İnceleyen planı yazmadı. Onay değildir.
> **[Ö]** = belgeden okundu ya da Python ile hesaplandı. **[T]** = tahmin ya da yargı. Servis, test ve ekran çalıştırılmadı.

## Sonuç: KOŞULLU

B önerisi doğru ve gün tablosu sağlam. Sahibe gitmeden **üç düzeltme** gerekir (§1). Hiçbiri B'nin 6 Ocak tarihini değiştirmez.

## 1. Sahibe gitmeden düzeltilecekler

| No | Bulgu | Neden önemli | Düzeltme |
|---|---|---|---|
| 1 | **Söz listesinde Toplantı'nın iki sorusu yok** [Ö]. Taslak §12'nin 4. sorusu: saat değişikliğinin denetim günlüğüne yazılması sonraya kalsın mı (R1-D12 cümlesi). 3. sorusu: "Tüm toplantıları yönet" yetkisi kimde olsun, şirket yöneticisi kendiliğinden alsın mı | 4'e "evet" gelmezse OC-06 B'den iner. 3 cevapsızsa OC-01'in rol ataması belirsiz kalır | 26 Aralık listesinde 4. satıra ekle: "Denetim yazısı sonraya kalabilir; yönetme yetkisini şirket yöneticisi alsın" (ikisi de taslağın önerisi) |
| 2 | **"Tek sayı 12'nin altındaysa C" kuralı fazla sert** ve §3.1'deki iniş sırasıyla çelişir [Ö]. 230,10 saat için 11,5 yeter. İzin DL-13…15 inince 11,0; OC-06 da inince 10,8 | 11,5 çıkarsa plan, küçük bir iniş yeterken sahibin istediği işe giriş akışını bırakır | Üç basamak: 12 ve üstü B; yaklaşık 11–12 iniş sırasıyla B; 11'in altı C hazırlığı. Payı az olduğu için sınırda 30 Aralık'ta yeniden ölçülür |
| 3 | **C, Toplantı taslağının iniş sırasına uymuyor** [Ö]. Taslakta Meet düğmesi (OC-10a) "en son iner, sahibin isteği" diye yazılı. C onu indiriyor, daha önce inmesi gereken üç parçayı tutuyor: yanıt çubuğu, "Yayımla önce kaydeder", "başlamamış" denetimi | Sahibin istediği düğme, sebebi yazılmadan iniyor | Sıraya uy (yanıt çubuğu inerse yaklaşık aynı saat açılır) ya da ayrılma nedenini yaz |

## 2. Önceki bulgular kapandı mı

| Sürüm 1 bulgusu | Durum |
|---|---|
| "Hepsi sığmıyor" koşulsuz; hız tablosu dar | Kapandı |
| Orta seçenek yok | Kapandı (B) |
| OC-13'ün "inmez" kısmı ve öteki "inmez" işler | Kapandı; C'de de duruyor |
| Geçici çalışan kaynağının saati | Kapandı; öneriden çıktı |
| Hazır olmayan pakete gün verilmesi; İzin sürüm 16 | Kapandı; İzin 28, ekler 29 Aralık |
| Geçmiş hız, gece ve hafta sonu | Kapandı; denenmediği açıkça yazılı |
| Kabul koşusu ve yük tekrarı | Kapandı sayılır; saat dışı yazıldı, 28 Aralık'ta sayılıyor |
| Üçüncü hat ve iki işçi sınırı | Kapandı |
| Onay satırının yeri; yazan ve onaylayan ayrı kişi | Kapandı |
| %30 payın kısmen iki kez sayılması | Açık, düşük: pay duruyor, nedeni yazılmamış. Temkinli yönde |
| FU06 taşımasının yüksek olabileceği | Açık, düşük: 28 Aralık'tan sonra ölçülecek |

## 3. Gün tablosu ve toplamlar (Python)

Tablodaki sıra, her hat 12 saat alınarak yeniden oynatıldı; bağlar, izin günleri, "başka modülün işi ertesi gün" kuralı ve aynı alana iki hattın yazması denetlendi.

- **A/B tablosu: ihlal yok** [Ö]. Bağ, izin günü ve aynı alan çakışması 0. Günlük ve biriken sayıların 14 satırı da tutuyor.
- **C tablosu: ihlal yok** [Ö]. 28 Aralık'ın 20 saati doğru: İ DL-3, DL-2'yi bekler. OC-11a 1 saat sayılınca toplam 152,50 tutuyor; bu kısaltma tabloda yazmıyor, bir dipnot ister.
- **Toplamlar tutuyor** [Ö]: A 269,60 · B 230,10 (Ç 61,10, Ö 53,45, İ 46,30, T 56,75, Z 12,50) · C 152,50. Zincirler 65,65 ve 78,65. İniş 9,80. Üst uç 279.
- **Hız tablosu** [Ö]: kendi sıralayıcımla 18 hücreden denetlenen A ve B'nin 12'si; 11'i aynı, biri (A, 8 saat, 0,6) bir gün geç (8 Oca). Önemsiz.
- **Onay gecikmesi:** 1, 2, 3 gün için 7, 7, 8 Ocak buldum; plan 7, 8, 9 diyor. Plan temkinli; düzeltme gerekmez.
- **Platform'da iki hat** [Ö]: A tablosunda yaklaşık 45 saat iki hat Platform'da yan yana yazar. Klasörler ayrı, ama ortak kayıt dosyaları aynı olabilir. En uzunları: 30 Ara OC-01 ile
  Ö-1; 31 Ara OC-02 ile Ö-4b ve İ DL-3 ile Ö-4b; 2 Oca OC-03 ile İ DL-5; 5 Oca OC-06 ile İ DL-11. §6'daki çakışma listesi önce bunlar için yazılsın. Dosya düzeyinde ölçmedim.

30 Aralık akşamı C'ye dönülürse o güne dek C'de olmayan yaklaşık 25 saat harcanmış olur; C için yaklaşık 82 saat kalır ve 6 Ocak'a yine sığar [Ö: hesap].

## 4. 26 Aralık listesi tam ve en az mı

- **Tam değil:** §1'in 1. bulgusu. Başka eksik bulmadım. A-17 kararı 24 Aralık'ta verilmiş; yeniden sorulmaması doğru.
- **En az değil, bir satır:** 6. satır (Zaman) 26 Aralık'ı gerektirmez; B'de K1–K3 2 Ocak'ta başlar. 28 Aralık'a kalabilir. Tek cümle olduğu için kalması da zararsızdır.
- **29 Aralık'taki sekiz «onayla» aynı sabah gerekmez** [Ö]. B sırasına göre:

| En geç | Onay |
|---|---|
| 29 Aralık sabahı | Ö-1, Ö-3 (iki ek) |
| 30 Aralık sabahı | Ö-4, Ö-10, Toplantı |
| 31 Aralık sabahı | Ö-2 |
| 2 Ocak sabahı | Zaman |

  Bu ayrım sahibin yükünü böler ve metni henüz yazılmamış eklere zaman verir. C'ye dönüş açık kalsın diye Toplantı yine 29'unda istenebilir.
- Ö-7'nin gününü kimlik tarafına sormak 26 Aralık'ta yapılmalı; plan bunu 29 Aralık öğlen ölçüyor, sorulacağı gün yazmıyor (§6, madde 7).

## 5. "Önce İzin deneme ekranları insin" farkı

**Doğru; önceki önerimi geri alıyorum.** Zaman taslağı K1–K3 için "inmez; yetişmezse çizelge 10 Ocak'ta gösterilmez" diyor [Ö]. İzin ekranları ise B'de yalnız deneme verisiyle
çalışır, inmesi gerçek bir işi durdurmaz [T]. DL-15, DL-14, DL-13 sırası bağlara uyuyor: DL-15 öteki ikisini bekler [Ö].

İki not:
- İnerse B tablosundaki "hak ve bakiye ekranları baştan sona gösterilir" sözü düşer; sahibe o gün söylenmeli. DL-15 beş sayfanın son denetimlerini de taşır; onsuz İzin ekranları bitmiş sayılmaz.
- Yetmezse, bağı olan İzin işlerinin tamamı da inebilir: B 183,15 saate, gereken tek sayı 9,2'ye düşer [Ö]. İşe giriş akışını bırakmadan önce bu seçenek sahibe sunulmalı.

## 6. Doğrulanmayanlar

Hız oranı, Windows, kimlik tarafının günü ve Platform dosya çakışmaları ölçülmedi. Toplantı ve Zaman taslaklarının saatleri yeniden tahmin edilmedi.
