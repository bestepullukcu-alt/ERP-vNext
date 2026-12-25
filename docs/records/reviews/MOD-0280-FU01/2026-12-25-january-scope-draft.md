# Zaman Çizelgesi 10 Ocak kapsam taslağı: bağımsız inceleme

**Tarih:** 2026-12-25 · **Sonuç: KOŞULLU.** Taslağın hata tespitleri doğru. Sahibin onayına gitmeden önce aşağıdaki
B1–B6 taslağa yazılmalı. En önemlisi B1: listede olmayan bir veri kaybı.

| İncelenen | sha256 |
|---|---|
| `execution/domains/human-capital-management/work-packs/hcm-time-entry/JANUARY-2027-SCOPE-DRAFT.md` | `2aed1c450dd337b1e719940615a33e544607ecdf00e0127985aa6e4aae596399` |
| `docs/roadmap/plans/timesheet-prototype-v1/cizelge.govde.html` | `b02af65da1b4905b015c76d59037e7bc0b2225e07fd0831cda071022c5b47031` |
| Paket MOD-0280-FU01 | `6e95726d…` (taslaktakiyle aynı) |

**Nasıl incelendi:** kod, testler, paket, rapor, prototip, Toplantı taslağı ve İzin paketi okundu. Servis, test ve tarayıcı
çalıştırılmadı. Tek istisna: "8.30" sonucu için `core.js` içindeki süre okuma işlevi `node` ile çağrıldı. "Okundu" yazan hiçbir şey
ekranda denenmedi. Prototip de yalnız koddan okundu.

Kısaltmalar taslaktakiyle aynı: `TE`, `QH`, `CH`, `J`, `V`, `R`, `WT`, `ST`.

## 1. Onaydan önce düzeltilecekler

**B1. Kayıt sürerken yazılan süre sessizce kayboluyor (listede yok, 10 Ocak'a girmeli).** Okundu, denenmedi.
"Taslağı kaydet"e basıldıktan sonra yanıt gelmeden başka hücreye yazılan süre silinir ve "Kaydedildi" yazar. Neden: `save()` kayıttan
sonra haftayı sunucudan yeniden kurar (`J/index.js`, `save` → `reload` → `load`); yalnız süresi boş satırlar korunur. Kayıt sürerken
giriş ve düğmeler kilitlenmez. Aynı yol toplantı "Katıldım" kabulünde de var. Mevcut testlerde bunu ölçen yok.
*Çözüm:* K8'e ekleyin: kayıt sürerken yazılan korunur ya da giriş kilitlenir; ikinci tıklama ikinci istek göndermez. Test:
geciktirilmiş kayıt sırasında yazılan değer kalır. Sabotaj: korumayı kaldır. **+1–1,5 saat.** B1, K1–K3 gibi inmez iş sayılmalı;
taslakta K8 süre yetmezse iniyor.

**B2. K2 geçersiz süreyi yalnız gönderirken ele alıyor.** Okundu. "abc" yazılı hücre "Taslağı kaydet"te de sessizce eski
değere döner (başka hücre değişmişse). Tablo yeniden çizilince de yazı ve kırmızı işaret kaybolur; ekrandaki hücreye bakan bir denetim
bunu göremez. Prototip doğrusunu yapıyor: yazıyı ayrı tutuyor, kaydı da durduruyor.
*Çözüm:* geçersiz yazı sayfanın durumunda tutulur; kabul 5 "Kaydet" ve yeniden çizimi de kapsar. **+0,5 saat.**

**B3. K1'in "adı sunucu ekler" tasarımı önerilen kategorilerde çalışmaz.** "Önerilenleri kur" yalnız çeviri anahtarı kaydeder; etiket
metni boştur (`InstallRecommendedWorkCategoriesHandler`). Yedi dilli ad Web'deki `R/TimeEntryIndex` dosyasındadır. Taslaktaki "ad
bulunamazsa kod yazılır" kuralı yüzünden onaylayan yine kod görür ve K1 kabul 1–2 düşer.
*Çözüm:* sunucu etiket metnini ve anahtarı döndürür, onay sayfası adı kendi dil köprüsünde çözer. `V/Approvals/_IndexL10n.cshtml` K1
dosyalarına eklenir. Teste "önerilenlerden kurulan kategori" örneği konur. **+0,5 saat.**

**B4. "8.30" yazan 8:15 kaydediyor (yanlış saat, listede yok).** İşlev çağrılarak görüldü: `8.30` ve `8,30` → 8:15, `1.30` → 1:15,
`2.30` → 2:15. Nokta ve virgül ondalık okunuyor; ekranda yalnız "8:15'e yuvarlandı" notu çıkıyor. Paket `1.5` ve `1,5` yazımını
istiyor (§21.2 U5), bu yüzden kural değişmemeli. *Çözüm:* `,30` `.30` `.15` `.45` gibi yazımlarda "8:30 mu demek istediniz?" uyarısı ve
K5'te bir cümle. Prototipte bu uyarı yok. **+0,5–1 saat.**

**B5. Arife adı gelmiyor.** Yarım günde sunucu tatil adını boş döndürür (`Features/WorkingHours/WorkingHoursProvider.cs`). Prototip adı
gösteriyor. *Çözüm:* K1 ve K4 yarım günde yalnız "yarım gün" yazar, prototip düzeltilir. Ad istenirse çalışma saatleri kodu değişir;
bu yol pakette korunuyor ve ayrı izin ister.

**B6. İzin ve dosya listesi eksik.**

- K5 dosyaları (`PageHelpResource`, `PageHelpCatalog.cs`, `page-help-ledger.md`) paketin §5 kapsamında yok. Taslak §7'de izin diyor,
  §8 çelişki listesinde yok.
- K5'e `V/Approvals/Details.cshtml` eklenmeli. Sayfa kendi yardım kodunu yazmıyor; büyük olasılıkla Onaylar listesinin yardımını açar.
- K2'nin gün listesi: ortak onay kutusu düz metin alır. Alt alta liste için `subtextHtml` gerekir ve onu kullananlar
  `WT/global-confirm-text-is-text.test.js` içinde tek tek sayılır. Ya bu test dosyası kapsama girer ya da günler tek cümlede yazılır.
  "Haftaya dön" düğme metni destekleniyor.
- Yeni metinler için `V/_IndexL10n.cshtml` (K2, K3, K6) ve hata metni köprüsü (K7) listede yok.
- §5'teki `ApprovalTargetRow` gereksiz; onay sayfasında `RowTarget` zaten var.

## 2. K1–K8 doğrulaması (hepsi kod okuması)

| İddia | Sonuç |
|---|---|
| K1: kod yazıyor, not yalnız `title`, hedef gösterilmiyor | Doğru (`J/Approvals/details.js:48-51`, `:122`) |
| Telefonda onay sayfası satır göstermiyor | Doğru. Tablo 768 pikselin altında gizli, gün görünümü yok. Onayla düğmesi görünür: yönetici satırları görmeden onaylayabilir |
| Onaylayan düzeltme nedenini görmüyor | Doğru. Sunucu gönderiyor, sayfa kullanmıyor |
| Geçersiz süreyle gönderince eski değer gidiyor | Doğru; kapsamı daha geniş (B2) |
| K3: biten görev listede yok, kaydetme kabul ediyor | Doğru. Değişecek test de gerçekten var |
| K4: telefonda not ve tatil adı yok | Doğru |
| K5: beş yardım kodu | Doğru |
| K6: plan ve elle satır çakışınca kayıt reddediliyor | Doğru |
| K7: yanlış kategori mesajı | Doğru |
| K8: ilk tıklama kaybolabilir | Kod bunu destekliyor; tarayıcıda denenmeli |
| Havuzda yalnız genel müdür varsa gönderemez | Doğru. Onaylayan aranırken kişinin kendisi çıkarılıyor |
| Eski hafta için iki yetkili | Doğru, ama yalnız yetkilinin **kendi** haftası için. Başkasının haftasını tek yetkili açar |
| 8 Şubat kilidi ve örnek tarihler | Doğru |

## 3. Saat ve testler

| | Taslak | Önerilen |
|---|---|---|
| K1–K8 ve 6 saat kurulum | 29,5–30,5 | **32–34** |
| Yalnız K1–K3 (kurulum hariç) | 12–13 | **14–15,5** (B1, B2, B3 ile) |

Taslağın toplamı doğru. Eklenenler kaba tahmindir. Paket revizyonu ve bağımsız kod incelemesi iki sütunda da yok.

Kabul maddeleri çoğunlukla ölçülebilir. Eksik sabotajlar:

- K1: telefondaki gün görünümünü kaldır; hedef satırını kaldır; kiracı sınırını kaldır (404 testi kırmızı olmalı).
- K2: geçersiz yazıyı durumdan sil.
- K3: biten ama daha önce zaman yazılmış görev hangi başlıkta çıkacak, yazılmalı.

7 dil, yetki ve kiracı kuralı taslakta var. Yeni yetki anahtarı gerekmiyor.

## 4. Paketle çelişkiler

- §8 md. 9 eksik. `approvals.tsv:77` satırı paketin **eski** hâlinin özetini taşıyor (`120caffe…`); bugünkü `6e95726d…`. Aradaki fark
  tek not satırı (C-4), kural değişmemiş. Yine de yeni revizyon onayı bugünkü metne verilmeli.
- Pakete madde olarak girmeli: telefonda onay görünümü, geçersiz hücre kuralı, B1'in koruması, onay verisine eklenen kategori alanları.
- Paket §22'deki hukuk soruları canlıdan önce doğrulanmalı diyor. Taslak hukuk cevabını yalnız sayaç için anıyor; §6 ve §7'ye ön koşul
  olarak yazılmalı.

## 5. Yalnız K1–K3 çıkarsa ne yarım kalır

- Telefonda çalışan not yazamaz; tatil adını göremez.
- "Kaydet" ilk tıklamada çalışmayabilir (K8). B1 ayrıca alınmazsa yazılan süre kaybolur.
- Plandan alınan göreve elle satır eklenince bütün kayıt reddedilir. Kategori yoksa yanlış mesaj çıkar. Uygulamada yardım olmaz.

**K1–K8 çıksa da kalan riskler:**

- Toplu onay ve Görev Merkezi kartı satırları ve eksik günü göstermeden onaylatır. Taslak bunu sonraya bırakıyor; sahibe açıkça söylenmeli.
- Düzeltmede yalnız not değiştiyse "Değişenler" bunu yazmaz; yalnız dakika karşılaştırılıyor.
- Raporun B8 maddesi (toplantı kabulü yarıda kesilirse öneri "kabul" olur, satır oluşmaz) ve B11 taslakta hiç anılmıyor. Nadir, ama
  "hemen sonra" listesine yazılmalı.

## 6. Prototip

Yedi karar, K1–K8 etiketleri, "hemen sonra" işleri, telefon görünümü ve gönderme kutusu taslakla uyumlu. Alan listesi her alanın
girildiği ve göründüğü yeri veriyor; taslak §10 ile çelişen satır bulunmadı. Farklar:

1. Arife adı üründe gelmez (B5).
2. Prototip K1 etiketiyle iki şey daha gösteriyor: onay listesinde "toplam / hedef" (satır 237) ve onay kutusunda "hedefin altında gün
   var" cümlesi. İkisi de taslak K1 kapsamında yok. Ya kapsama ve saate girmeli ya da "hemen sonra" etiketi almalı. Onay kutusundaki
   cümle ucuz ve yanlış onayı azaltır; alınmasını öneririm.
3. Geçersiz sürede prototip kaydı da durduruyor, taslak yalnız göndermeyi (B2).
4. Taslak prototipi `.tmp/` altında gösteriyor; kalıcı yer `docs/roadmap/plans/timesheet-prototype-v1/`. Oradaki `kur-cizelge.py`
   `.tmp` konumuna göre yazılmış; bulunduğu yerden çalışmaz (okundu).

## 7. Toplantı ve İzin ile çakışma

- **Toplantı:** aynı ürün dosyasına yazan dilim bulunmadı. Toplantı taslağı `ST/TimesheetNotificationHttpMongoTests.cs` içindeki bir
  testi değiştirmek istiyor; K1–K8 o dosyaya dokunmuyor. Yardım dosyaları ve defter sayacı iki işte de yazılıyor: sıra gerekir.
- **İzin:** İzin paketi `Features/TimeEntry` ve `Features/WorkingHours` yollarını koruyor; kod çakışması yok. Yardım dosyaları yine ortak.
- **Kural farkı:** takvim yanıt vermezse çizelge günü iş günü sayar, İzin ise durur. Aynı gün iki sayfada farklı görünebilir;
  "izinli gün" işi yazılırken karara bağlanmalı.
- İzinli günün çizelgede gösterilmesi iki pakette de sahipsiz. Taslak bunu doğru söylüyor.

## 8. Denenmeyen ve bilinmeyenler

Telefonda onay sayfası, ilk tıklama ve B1 gerçek tarayıcıda denenmeli. Canlıdaki roller, ayarlar ve arka plan işleri bilinmiyor.
Onay ayrıntısında bugün hangi yardımın açıldığı yalnız koddan çıkarıldı.
