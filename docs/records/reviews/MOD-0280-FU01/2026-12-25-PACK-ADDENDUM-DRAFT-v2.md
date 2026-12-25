# Zaman Çizelgesi paket eki taslağı, ikinci hâl: kapanış incelemesi

**Tarih:** 2026-12-25 · **Sonuç: UYGUN**, üç küçük metin düzeltmesiyle (§3). B1–B10 kapandı. Bu kayıt paket onayı değildir: sahibin yedi
kararı, yeni paket sürümünün incelemesi ve onay satırı ayrıca gerekir.

| İncelenen | sha256 |
|---|---|
| `execution/domains/human-capital-management/work-packs/hcm-time-entry/PACK-ADDENDUM-DRAFT.md` | `0b83971f4595a87e1022c085a8672d2327fd7de89715198ec502e5a4d9b3debe` |
| Paket MOD-0280-FU01 (değişmedi) | `6e95726df08bd98d274a2cf3a69b058018d349ae1f64660c0939afc9d3631472` |

Yalnız `f7f43f59…` sürümünden bu yana değişen yerlere bakıldı. Test ve bozma testi koşulmadı; kırmızı olacakları koddan çıkarıldı.
Ek ve ters kararlar, paketin depo dışındaki geçici kopyasına işlenerek ölçüldü.

## 1. Sorulan dört şey

**Üç kiracı süzgeci ayrı ayrı kırmızı olur mu? Evet.** Yazar haklı: süzgeç iki değil üçtür (hafta, onay görevi, atama kaydı). Her düzenekte
yalnız bir kayıt B kiracısındadır; o kaydın süzgeci kalkınca kalan iki okuma A'da kaydı bulur ve cevap 404 yerine 200 olur. Aradaki karar
çekme adımı bekleyen karar bulmadığı için sonucu değiştirmez. Öteki düzenekler 404 kalır.

**Kategori düzeneği?** Doğru yönde, ama kırmızı olması garanti değil (C1).

**Ters kararlar?** Yedi kararın her biri tek başına işlendi; bütün eski parçalar bir kez bulundu.
- J-5: "yine de gönder", "yalnız uyarı" ve "sunucu engeli kapsam dışı" sözlerinden kalan yok. Dosyalar, 409 kodu, köprü testi ve geri alma yazılı. "16 test dosyası" sayısı doğru.
- J-6: DL-11 (T-49, K10, K11) dosyası, kabulü, bozma testi ve bağımlılığıyla yazılı. Şirket kapatılınca sayacın durduğu koda uyuyor.
- J-7: K4–K9, DL-9 ve DL-10'dan söz eden cümle kalmıyor. `8.30` için paket artık bugünkü davranışı (8:15) söylüyor.

**Toplam ve test adı?** DL-8 15,75–18 + DL-9 7,5–8 + DL-10 4,5 = 27,75–30,5; +6 = **33,75–36,5**. Doğru. §5.0'daki ters karar toplamları da doğru.
**Test adı 44'tür; yazar haklı.** İlk kayıttaki 34 benim sayım hatamdı: arama kalıbım kısa adları atladı. 44'ünün her biri tek bir test dosyasında var.

## 2. B1–B10

| Bulgu | Durum |
|---|---|
| B1 | Kapandı; C1 ve C2 ile tamamlanır |
| B2, B3 | Kapandı. Kilitler, üst üste yükleme, kaydedilmemiş değer ve K3 sayfa testi eklendi |
| B4 | Kapandı; C3'e bakın |
| B5 | Kapandı. "At most one", gece yarısından hemen sonra, N6 ile aynı |
| B6–B10 | Kapandı. 45 bloğun eski metinlerinin hepsi pakette bir kez var |

## 3. Kalan üç küçük nokta

**C1. Kategori düzeneği sıraya bağlı.** İki kiracıda da `X` kodu varsa ve süzgeç kalkarsa, `GetByCodeAsync` ilk bulduğunu döndürür; A'nın kaydı
önce yazılmışsa test yeşil kalır. *Düzeltme:* B'nin kaydı önce yazılsın; ayrıca yalnız B'de olan bir kod A'nın satırında kullanılsın ve
ekranda ad değil kod beklensin.

**C2. T-42'de "drop the read check" yeni okumada kırmızı olmaz.** Kişi, kendisine atanmış görevi her zaman okur (`TaskReadAccessPolicy.cs`,
atanan kişi kuralı). Bu bozma yalnız eski yolu, yani saat yazılmış ama devredilmiş görevi (`recentHidden`) kırmızı yapar. *Düzeltme:* "saat
yazılmış görevler yolunda" diye yazılsın; yeni okumayı kiracı ve atanan kişi bozmaları zaten ölçüyor.

**C3. İki karar birden dönerse cümleler çakışır.** Ek, "farklar toplanır" diyor; saat için doğru, metin için değil. J-5 + J-7'de bir parça
(E-32), J-6 + J-7'de dört parça (E-28, E-29, E-30, E-40), J-1 + J-2'de bir parça (E-33) artık bulunmuyor. *Düzeltme:* §5.0'a "birden çok
karar dönerse bu parçalar elle birleştirilir ve yeniden ölçülür" cümlesi eklensin.

## 4. Ölçülmeyen

J-5, J-6 ve ek testlerin saatleri kaba tahmindir. J-6 için gösterilen Aralık raporu satırları bu turda açılmadı.
