# Dört modül planı sürüm 3: kapanış incelemesi

> Tarih: 2026-12-25. İncelenen: `docs/roadmap/plans/four-modules-prerequisites-and-schedule-2026-12-25.md` sürüm 3, sha256 `b243827b…713ce4`.
> Önceki: `2026-12-25-schedule-review-v2.md`. İnceleyen planı yazmadı. Onay değildir.
> **[Ö]** = belgeden okundu ya da Python ile hesaplandı. **[T]** = yargı ya da tahmin. Servis, test ve ekran çalıştırılmadı; kod dosyaları açılmadı.

## Sonuç: KOŞULLU

Hesap, sıra ve B önerisi sağlam. Önceki üç düzeltme kapandı. **Sahibe gitmeden dört metin düzeltmesi gerekir;** hiçbiri saat ya da gün değiştirmez.

| No | Düzeltme | Önem |
|---|---|---|
| D-1 | "Ne yapamaz" listesi eksik; §1'deki maddeler eklensin | Yüksek |
| D-2 | İzin satırı fazla iyimser: "baştan sona gösterilir" sözü, verinin elle yüklenmesine bağlı (§1, §4) | Yüksek |
| D-3 | MOD-0290-FU08'in 30 Aralık sabahı ana dalda olması B'nin koşulu, ama söz listesinde bu birleştirmenin izni yok (§5) | Orta |
| D-4 | Ö-1a en az listeye ait değil; eskimiş üç cümle düzelsin (§5, §6) | Orta |

## 1. B gerçekleşirse 10 Ocak'ta kullanıcı neyi yapamaz

Planın §3.1 tablosu **doğru ama eksik**. "Planda yok" yazanlar eklenmeli. Kaynak: modüllerin kendi paketi ve kapsam taslağı [Ö].

| Modül | Yapamaz | Planda |
|---|---|---|
| Çalışan | Görev Merkezi kartından onaylayamaz; hesabını kendi kaydına bağlayamaz | Var |
| | **Çalışanları toplu yükleyemez** (içe aktarma yok). Herkes tek tek girilir, her birini ikinci kişi onaylar. 9–10 Ocak veri girişinin yükü budur | **Yok** |
| | Onaylanmış kaydı değiştiremez: pozisyon, birim ve sözleşme değişikliği yok. Yanlış ad ya da doğum tarihi A-3 işiyle de düzelmez | **Yok** |
| | İşten ayrılışı işleyemez; evrak, kimlik no, ücret, banka, adres ve zimmet giremez; listeyi dışa aktaramaz | **Yok** |
| İzin | Hiç kimse gerçek izin isteyemez | Var |
| | İK ekranları (bütün talepler, izin türleri ve onaylayan ayarı, hak ve bakiye) yok | Var; "onaylayan ayarı" yazılmamış |
| | **Deneme için izin türü, onaylayan ve hak ekrandan girilemez;** veri elle, uç üzerinden yüklenir. Yüklenmezse gösterim yapılamaz | **Yok** |
| | E-posta haberi gitmez (DL-9 yalnız A'da) | **Yok** |
| Toplantı | Sistem Meet bağlantısı üretmez; iptal postasında neden yazmaz | Var |
| | İptal edilen toplantıyı aynı bilgilerle yeniden açamaz; başlığı ya da saati değiştirmesi gerekir | **Yok** |
| | Tek bir toplantıyı gizli işaretleyemez; İK birebir görüşmesi açılmamalı | **Yok** |
| | Kişinin dolu olup olmadığını göremez; değişiklik ya da iptal postası gitmezse ekran söylemez; sayfalarda yazılı yardım yok | **Yok** |
| Zaman | Yardım ve telefonda not yok; "8.30" 8:15 okunur; ilk tıklama; izinli gün görünmez | Var |
| | **Plandan gelen göreve elle satır eklerse bütün kayıt reddedilir** (K6). Kategori yoksa yanlış mesaj görür (K7) | **Yok** |
| | Süresi geçmiş hafta geri gönderilirse düzeltemez (taslak bunu 8 Şubat'tan önceye koyuyor); ekip toplamlarını göremez | **Yok** |

**Dürüst mü?** En önemli sınır, "kimse gerçek izin isteyemez", kalın ve açık yazılmış. Saklama görmedim. Ama sahip bu tabloyla karar verirse Çalışan'ı olduğundan geniş sanar.
İzin satırındaki "açılışta İK kalan günleri girer" cümlesi 10 Ocak'ı anlatmaz; gerçek açılış içindir, öyle yazılmalı.

## 2. Önceki üç düzeltme

| Düzeltme | Durum |
|---|---|
| Toplantı'nın iki sorusu | Kapandı (27 Aralık) |
| "12 altı → C" eşiği | Kapandı. Basamaklar doğru: 11,8 · 11,3 · 9,9 · 7,4 [Ö] |
| C'de Meet düğmesi | Kapandı; Toplantı'nın iniş sırasına uyuyor |

## 3. Hesap denetimi (Python)

- **Toplamlar tutuyor** [Ö]: A 283,20 · B 235,10 (Ç 61,10, Ö 65,50, İ 36,50, T 56,75, Z 15,25) · C 148,90. Günlük ve biriken sayıların hepsi aynı.
- **Kapasite** [Ö]: iki hat × 10 gün × 12 = 240. Hiçbir hat 12 saati aşmıyor. B'den sonra 4,90 saat kalır. Bu pay, bir işin yarım gününden az; "Orta" sözü iyimser sınırdadır [T].
- **Bağlar ve izin günleri** [Ö]: A, B ve C'de bitmeyen işin üstüne başlayan iş yok; izninden önce başlayan yok. Aynı alana iki hattın yazması 0.
- **Küçük:** Ö-10, beklediği Ö-3 MDM çiftiyle aynı gün (30 Aralık) yazılıyor; planın "başka alandaki iş ertesi gün" kuralına uymaz. Aynı hatta, sonra geldiği için zararı yok; bir dipnot yeter.
- **Bitiş tablosu** [Ö]: A ve B'nin 18 hücresinden 17'si kendi sıralayıcımla aynı; A (12 saat, 0,6) bende 5 Ocak, planda 6 Ocak. Önemsiz. C'nin yalnız 12 saat ve 1,0 hücresini denetledim.
- **Bütün onaylar gecikirse** [Ö]: 7, 8, 9 Ocak; aynı.

**FU06 onayı gecikirse** [Ö]: 76,90 saat doğru. 30 Aralık → 6 Ocak, 31 Aralık → 7, 2 Ocak → 8. 3 ve 4 Ocak için 8 ve 9 buldum; plan 9 ve 10 diyor, temkinli.
Asıl eşik **30 Aralık sabahıdır**. §4, onay 31 Aralık sabahı gelirse B'yi sürdürüyor; oysa o durumda B 7 Ocak'ta, birleştirme günü biter. §4'e "31 Aralık'ta gelirse birleştirme 8 Ocak'a kayar" diye yazılmalı.

## 4. Dosya ölçümü ve İzin'in inmesi

**§3.5 inandırıcı mı? Belge düzeyinde evet.** B için yan yana süreyi yaklaşık 41 saat buldum; plan 41,10 diyor [Ö]. En uzun çiftleri taslakların dosya listeleriyle karşılaştırdım; ek bir ortak satır bulmadım.
Toplantı işleri kendi klasöründe, Ö-1 onay motorunda, Ö-4 kişi rehberinde kalıyor. Rol ekranında İzin ayrı bir dosyaya (`SharedResource`) yazıyor.
Sınırı: kod ölçümü değildir. Ö-4 ve Ö-10 eklerinin son dosya listesi henüz onaylı değil. Plan bunu kabul ediyor. "Çakışma yok" yerine "**listelerde** çakışma yok" demek doğrudur; kısa cevap ve risk tablosu böyle düzeltilsin.
Her iş başlarken gerçek dosya listesinin karşılaştırılması kuralı korunmalı.

**DL-13, 14, 15'in inmesi en az zararlı mı? Evet** [T]. İçeride kalsa B 244,90 saat ve 7 Ocak olur [Ö]. Kullanılan ya da kullanılacak bir işlev kaybolmaz; öteki adaylar (K0–K3, OC işleri, onay akışı) gerçek kullanımı keser.
İki bedeli var:
1. İzin türleri, onaylayan ayarı ve haklar için ekran kalmaz; deneme verisi elle yüklenir. Bu iş saatlere yazılmamış.
2. DL-15 beş sayfanın son denetimini taşır; İzin "bitti" sayılamaz. Plan bunu söylüyor.

Yer açılırsa ilk iş DL-14 olsun: tür ve onaylayan girişini ekrana taşır. Plandaki sıra da DL-14 ile başlıyor.

Sahibin bilmesi gereken bir şey daha: B'de İzin'e giden 37,15 saat 10 Ocak'ta kimsenin işini görmez. Hepsi inerse pay 4,90'dan yaklaşık 42 saate çıkar [Ö]. Plan bunu yalnız dar zamanda soruyor; bugün de bir cümleyle söylenmeli.

## 5. 26 Aralık söz listesi en az mı

**Neredeyse.** Yedi satır var, ama ayrı ayrı sayınca yaklaşık **on dört söz** eder. Sahibe "yedi" değil bu sayı söylenmeli.

| Satır | Hüküm |
|---|---|
| 1, 2, 3, 4 | Gerekli; 27 Aralık'ın işleri bunlara bağlı |
| 5 (O-12) | Gerekli; sürüm 16 28 Aralık sabahına yetişsin diye |
| 6: Ö-1b, Ö-1c | Gerekli; FU06 metni bunlarla yazılır |
| 6: **Ö-1a** | **En azdan değil** [Ö]. İki belge yerel dala alınır, gönderme gerektirmez. "Gelmezse FU06 yetişmez" Ö-1a için doğru değil. Kodun tek kopyası bu bilgisayarda olduğu için yedek yine de önemli; ama 16 commit'i herkese açar ve kişi adı taraması yapılmadı. Ayrı satırda, acele ettirmeden sorulmalı |
| 7 | Gerekli; üç ayrı karardır, "toplu yanıt yok" kuralına göre ayrılmalı |

**Eksik söz:** MOD-0290-FU08'in ana dala alınması. Birleştirme sahibin izni ve ikinci kişiyi ister. 29 Aralık listesine girsin: "FU08 30 Aralık sabahına kadar birleştirilsin." Gelmezse B 236,75 saat olur, tarih değişmez; ama aynı uç iki kez yazılır.

## 6. Ö-3 → Ö-7 sırası

**Uyumlu** [Ö]. `o7-account-person-link.md` artık "Ö-6, Ö-3'ün tamamı, sonra Ö-7" diyor; mesaj 30 Aralık hedefini ve 4 Ocak tarihini yazıyor. Plan ile aynı.
Ö-7 4–7 Ocak'ta gelirse A 9 Ocak'ta, 8 Ocak'ta gelirse 10 Ocak'ta biter; plan ile aynı [Ö]. B ve C etkilenmez.

Bu yüzden planda üç cümle eskidi:
- §3.6: "Düzeltilecek belge: o7 … bu sıra geçersizdir." Kalksın.
- 26 Aralık listesinin altı: "Y-7 bulgusu düzeltildikten sonra". Mesajın iki eksiği de (dosya yolu, son gün) giderilmiş.
- "Sahibin sözleri" başı: "dört küçük düzeltmeden sonra gösterilebilir". Ö-9, Ö-1b ve Ö-8 düzeltilmiş, E-5b listeden çıkarılmış. Düzeltilmiş metin ayrıca incelenmedi.

Açık kalan: bağlama uçları servis belirteciyle açılacaksa Ö-3'e bir çift daha girer. Bu karar 29 Aralık'tan önce gerekir; mesaj soruyu açık bir tarihle sormuyor. "Hangisini istersiniz, 28 Aralık'a kadar yazar mısınız?" cümlesi eklensin.

## 7. Doğrulanmayanlar

Hız oranı, Windows, FU08'in günü, kimlik tarafının günü ve gerçek kod çakışması. Saatler yeniden tahmin edilmedi.
