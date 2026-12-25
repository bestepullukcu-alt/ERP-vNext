# Dört modül: hangi işi hangi model yapar, kota nasıl korunur

> İstek: ürün sahibi, 2026-12-25. Dayanak: `control-tower-sop.md` §17.1 r5 (işin zorluğu modeli ve düzeyi belirler; risk ise incelemeyi).
> O tablo 5.5 sürümlerini yazar; aynı ailenin güncel 5.6 sürümü kullanılır. **Fable kullanılmaz** (S-129). Atamalar öneridir, sonuçlara göre ayarlanır.

## Ölçülen başlangıç (25 Aralık)

- Haftalık kota: %33 kullanılmış. Yenilenme: **26 Aralık 22:00** (Türkiye). Sonraki yenilenmeler 2 ve 9 Ocak 22:00 (7 günlük pencereden çıkarım). Ek kullanım kapalı.
- Bu sabahın sekiz alt ajan koşusunun bildirdiği toplam yaklaşık 1,69 milyon token'dır. En pahalı dördü (256–347 bin), uzun geçmişli ajanların yeniden çağrılmasıdır.
  Sayı aracın bildirimidir; kotanın yüzde kaçına denk geldiği ölçülmedi.

## Atama

| İş | Model | Düzey | Neden |
|---|---|---|---|
| Çalışan DL-1 (şifreleme, işlem, kiracı), DL-5 (onay ve aktifleşme) | Opus 5.6 | high | Hata pahalı, akıl yürütme ağır |
| Onay motoru (Ö-1), servis kimliği (Ö-3) | Opus 5.6 | high | Bütün modüller bunlara dayanır |
| Çalışan DL-3, DL-4, DL-6; Zaman Çizelgesi; Toplantı S28 eksik testleri | Sonnet 5.6 | high | Karmaşık ama tarifi yazılı iş |
| İzin DL-1…DL-3, DL-5…DL-9 | Sonnet 5.6 | high | Aynı |
| Çalışan DL-2, küçük izinler (Ö-5, Ö-6, Ö-9), Toplantı ve İzin ekranları, çeviri | Sonnet 5.6 | medium | Rutin, örneği var |
| Sayım, dosya karşılaştırma, biçim düzeltme | Haiku 5.5 | low | Mekanik; betikle yapılabiliyorsa model hiç kullanılmaz |
| Bağımsız inceleme | Opus 5.6 | high | Kural |
| Control Tower (bu sohbet) | Sahip seçer; öneri Opus 5.6 | high | Karar ve kontrol |

`xhigh` ve `max` yalnız sahip isterse kullanılır.

## Harcamayı azaltan kurallar

1. Yeni dilim yeni sohbette, kısa ve tam iş metniyle başlar. Uzun geçmişli ajan, geçmişi gerçekten gerekmedikçe yeniden çağrılmaz.
2. İnceleme yalnız değişen kısma bakar. Aynı metin iki kez baştan okutulmaz.
3. Daha güçlü modele yalnız hata akıl yürütmeden kaynaklanıyorsa geçilir; eksik izin ya da yanlış kapsam modelle çözülmez.
4. Test ve çıktı özetlenir; uzun günlük sohbete dökülmez. **Tasarruf için test ya da inceleme atlanmaz.**
5. İşçi alt ajan açmaz. Aynı anda üçten çok kod sohbeti olmaz.

## Eşikler

CT kotayı her sabah ve her yeni sohbetten önce ölçer, aşağıya yazar.

| Durum | Yapılacak |
|---|---|
| Yenilenmeye 3 günden çok var ve %60 geçildi | İzin hattı bekler |
| %80 geçildi | Yalnız Çalışan zinciri ve onun incelemesi sürer |
| %90 geçildi | Yeni iş başlamaz; açık iş kaydedilip durur, sahibe sorulur |

## İstenen ve kullanılan (EES raporuna girer)

| Tarih | İş | İstenen | Kullanılan | Haftalık kota, önce → sonra | Not |
|---|---|---|---|---|---|
| 25 Ara | Hazırlık ve incelemeler | — | Opus 5.6 | ölçülmedi → %33 | Başlangıç noktası |
