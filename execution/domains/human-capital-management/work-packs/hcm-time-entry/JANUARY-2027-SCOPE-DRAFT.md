# Zaman Çizelgesi (MOD-0280-FU01): 10 Ocak 2027 kapsamı

> **Taslak, onaysız, pakete sonra işlenecek.** Bu dosya module pack değildir. Kod, commit ya da dağıtım izni vermez.
> Yürürlükteki paket `execution/domains/human-capital-management/module-packs/MOD-0280-FU01-time-entry-weekly-timesheet.md`
> değişmedi (sha256 `6e95726df08bd98d274a2cf3a69b058018d349ae1f64660c0939afc9d3631472`). Çelişkide paket kazanır.

| Bilgi | Değer |
|---|---|
| Sürüm | 3 (2026-12-25). İki incelemenin bulguları (§12, §13) ve Ekim incelemesinin F-1…F-9’u (§14) işlendi |
| İnceleme | Sürüm 1 KOŞULLU: `docs/records/reviews/MOD-0280-FU01/2026-12-25-january-scope-draft.md`. Sürüm 2 KOŞULLU: aynı klasörde `2026-12-25-january-scope-draft-v2.md`. **Sürüm 3 henüz incelenmedi** |
| Dayanak | `docs/records/audits/2026-12/mod-0280-fu01-benchmark-01/REPORT.md` (`Rapor`) |
| Prototip | Kaynak `.tmp/prototip/cizelge.govde.html`; kalıcı yer `docs/roadmap/plans/timesheet-prototype-v1/` (oradaki kopya sürüm 2’nindir; bu sürümde kaynak değişti, kopya yenilenmeli). Sahip henüz görmedi; değişiklik isterse bu taslak da değişir |
| Okunan kod | HEAD `657ad9c80`; `services` ve `frontend`, sürüm 2’nin okuduğu `dc62ba182` ile aynı |
| Nasıl ölçüldü | Kod okundu; yalnız süre okuma işlevi (`J/core.js` `parseDuration`) `node` ile çağrıldı. Ekran, servis ve test çalıştırılmadı; canlıya bakılmadı |
| Saatler | Kaba tahmin: kod, test, 7 dil ve inceleme dahil ajan saati |

**Yol kısaltmaları.** `TE` = `services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry` ·
`QH` = `TE/Handlers/QueryHandlers` · `CH` = `TE/Handlers/CommandHandlers` ·
`J` = `frontend/Diten.Web/wwwroot/assets/js/TimeEntry` · `V` = `frontend/Diten.Web/Views/TimeEntry` ·
`R` = `frontend/Diten.Web/Resources/Views/TimeEntry` · `WT` = `frontend/Diten.Web/tests` ·
`ST` = `services/Diten.Platform/tests/Diten.Platform.Application.Tests/TimeEntry`.

---

## 1. Özet

Zaman Çizelgesi bugün çalışır hâlde yazılı. 10 Ocak için on küçük iş, kurulum ve uçtan uca deneme gerekir.

| Ne | Saat |
|---|---|
| K1–K8, rapordaki tahmin | 21 |
| Sonradan bulunan ekler (dilim dilim §3’te) | 5,5–7,5 |
| Kurulum ve deneme (§6) | 6 |
| **Toplam** | **32,5–34,5** |
| Paket eki yazma ve bağımsız inceleme (Ekim’den kalan maddeler dahil, §14) | 3–6, ayrıca |

İlk inceleyen 32–34 dedi. Yarım saatlik fark, onun önerdiği ve kapsama alınan onay kutusu cümlesidir (K1, kabul 8).

**En küçük hâl:** K0, K1, K2 ve K3, 14,5–16 saat; kurulum ve deneme bunun üstüne gelir. İnceleyen aynı paketi 14–15,5 buldu.

**Kapsam dışı:** izin gösterimi, eski haftayı açma, toplantı satırını sıfırlama, iki sekme çakışmasında yazılanı koruma, onay listesinde
hedef ve "eksik gün" işareti, gönderme kutusunda "Gideceği kişi" satırı, ekip toplamları (DL-6), sayaç. Bunlar "Hemen sonra"dır; prototipte o etiketle görünür (§9).

**Sahibin bilmesi gereken kalan risk:** toplu onay ve Görev Merkezi kartı, satırları ve eksik günü göstermeden onaylatır.

## 2. Sahibin yedi kararı (hepsi karar bekliyor)

| No | Soru | Öneri | Tersi seçilirse |
|---|---|---|---|
| 1 | İzinli gün çizelgede ne zaman görünsün? | İzin canlıya çıkınca, hemen sonra | 10 Ocak'a yaklaşık 10 saat eklenir ve İzin aynı gün canlı olmalıdır |
| 2 | İzinli güne saat yazılabilsin mi? | Evet; kişi uyarılır, yönetici işareti görür | Yazılamaz; önce izin düzeltilir. Karar 1'e bağlıdır |
| 3 | Yanlış toplantı ya da sayaç satırı sıfırlanabilsin mi? | Evet; neden zorunlu, eski değer iz kalır. Hemen sonra | En az 15 dakika kalır (bugünkü kural) |
| 4 | Süresi geçen hafta nasıl açılsın? | Geri gönderilen hafta onaylanana kadar açık kalır; diğerini yetkili kişi nedenle açar. Hemen sonra, **8 Şubat'tan önce** | Hepsi kilitli kalır; geç gelen ret düzeltilemez |
| 5 | Eksik hafta gönderilebilsin mi? | Evet; boş ve eksik günler tek tek yazılır | Gönderilemez. İzin görünmediği için izinli günü olan herkes takılır |
| 6 | Sayaç 10 Ocak'ta kapalı mı? | Evet | Unutulan sayaç gece yarısına kadar saat yazar; önce hukuk cevabı, gece yarısı ve çakışma işleri gerekir |
| 7 | On işin hepsi 10 Ocak'a girsin, ekip toplamları sonraya kalsın mı? | Evet | Yalnız K0, K1, K2 ve K3 (yarım kalanlar §3) |

10 Ocak kodunu yalnız **karar 5 ve 7** etkiler (karar 1'in tersi dışında). Karar 6 bir ayardır. 2, 3 ve 4 sonraya kalabilir.

## 3. Sıra ve bağlar

| Sıra | Dilim | Saat | Bağ |
|---|---|---|---|
| 1 | K0 Kayıt sürerken ve hafta yüklenirken yazılan süre kaybolmasın | 1–1,5 | Yok. İlk iş |
| 2 | K1 Onaylayanın göreceği hafta | 6,5–7,5 | Yok |
| 3 | K2 Eksik gün uyarısı ve geçersiz süre | 4 | Karar 5; K0 ile aynı dosya |
| 4 | K3 Biten görevler listede | 3 | Yok |
| 5 | K9 “8.30” yazımı | 0,5–1 | K2’nin geçersiz süre kuralını kullanır |
| 6 | K7 Doğru kategori mesajı | 1 | Yok |
| 7 | K8 İlk tıklama | 2 | K0 ve K2 ile aynı dosya (`J/index.js`); arkalarından yazılır |
| 8 | K6 Plan ve elle satır | 1 | K8 ile aynı dosya |
| 9 | K4 Telefonda not ve tatil adı | 3 | K1’in gün görünümü varsa ortak parça kullanılır |
| 10 | K5 Yazılı yardım | 4,5 | En son: metin, biten ekranı anlatır |
| | **Kod toplamı** | **26,5–28,5** | |

**Süre yetmezse iniş sırası:** önce K5, sonra K4, K6, K8, K7, K9. **K0, K1, K2 ve K3 inmez**; bunlar yetişmezse çizelge 10 Ocak'ta
gösterilmez. K5 inerse yardım, uygulama dışında bir sayfalık yazıyla verilir. Yarım kalan dilim çıkmaz.

**Yalnız K0–K3 çıkarsa yarım kalan:** telefonda çalışan not yazamaz, tatil adını göremez. "8.30" yazan yine 8:15 kaydeder, yalnız yuvarlama
notu çıkar. İlk tıklama kaybolabilir. Plandan alınan göreve elle satır eklenince bütün kayıt reddedilir. Kategori yoksa yanlış mesaj çıkar.

**Her dilim için kurallar:** yeni metin 7 dilde (en, tr, fr, es, zh, ar, ru). Yeni sorgu kiracıyla sınırlıdır; yetki anahtarı eklenmez.
Test üretim kodunu çalıştırır. Aşağıdaki sabotaj uygulanınca ilgili test kırmızı olmalıdır. Yeni uç, port ve `ocelot.json` değişikliği yok.

## 4. Dilimler

### K0: Kayıt sürerken ve hafta yüklenirken yazılan süre kaybolmasın (inmez, ilk iş)

- **Bugün (kodda okundu, denenmedi):** "Taslağı kaydet" isteği gittikten sonra yanıt gelmeden başka hücreye yazılan süre silinir ve ekranda
  "Kaydedildi" yazar. Kayıttan sonra hafta sunucudan yeniden okunup satırlar baştan kurulur (`J/index.js:314-322` → `:270` → `:226-269`);
  yalnız süresiz satırlar korunur (`:251`, `:257`). Kayıt sürerken ne giriş ne düğme kilitlenir. Aynı yol gönderme (`:330`), "Katıldım" (`:380`), "Katılmadım" (`:390`) ve plandan
  doldurmada (`:460-495`) da vardır. Mevcut testlerde bunu ölçen yok.
  **Aynı kayıp hafta değiştirirken de var:** kaydedilecek bir şey yokken "Sonraki"ye basılır, yanıt gelmeden süre yazılırsa yeni hafta gelince
  yazı sorulmadan silinir. "Kaydedilmemiş değişiklik var mı?" sorusu yalnız tıklama anında sorulur (`goToWeek`, `J/index.js:275`; tarayıcının
  geri/ileri düğmesi `:283`); `load` girişi kilitlemez ve yanıtta satırları baştan kurar (`:226-269`).
- **Kapsam, üç kural:**
  1. **Kayıt:** istek, basıldığı andaki süreleri taşır. Yanıt gelince ekran yeniden kurulmaz; yeni sürüm numarası alınır (yanıtta zaten var,
     `TE/TimeEntryModels.cs:468-473`), arada yazılan "kaydedilmedi" olarak durur ve kişiye söylenir. Arada yazılmadıysa bugünkü yenileme sürer.
  2. **Gönder, "Katıldım", "Katılmadım", plandan doldur:** basıldığı andan yanıta kadar süre girişi kilitlidir; hafta durumu değiştiği için.
  3. **Hafta yükleme:** her `load` çağrısı (Önceki, Bu hafta, Sonraki, tarayıcının geri/ileri düğmesi, yeniden yükleme) yanıta kadar süre
     girişini, notu ve satır eklemeyi kilitler. Yükleme başarısızsa kilit kalkar, eski hafta durur. İki istek üst üste binerse son istenen hafta açılır.
- Kilitliyken ekranda nedeni yazar ("Hafta yükleniyor… Bitene kadar süre yazılamaz."). Kayıt sürerken düğme "Kaydediliyor…" yazar ve kapalıdır; ikinci tıklama ikinci istek göndermez. Haftadan ya da sayfadan çıkış bekletilir.
  Kayıt başarısızsa yazılanların hepsi durur.
- **Kapsam dışı:** başka sekmede değişen hafta (hemen sonra).
- **Dosyalar:** `J/index.js`, `J/core.js` (gönderilen ile ekrandaki farkı bulan saf kural), `V/_IndexL10n.cshtml`, `R/TimeEntryIndex` 7 dil.
- **Kabul:**
  1. Yanıtı geciktirilmiş kayıt sırasında başka hücreye yazılan süre ekranda kalır, "Kaydedildi" tek başına yazmaz; ikinci kayıt onu yazar.
  2. Aynı hücreye yeniden yazılırsa son yazılan kalır; odak ve imleç yerinden oynamaz.
  3. Hızlı iki tıklamada bir istek gider.
  4. Gönderme sürerken hücreye yazılamaz; gönderilen haftada ekranda görülen süreler vardır.
  5. İkinci kayıt yeni sürüm numarasıyla gider, çakışma hatası almaz.
  6. Hafta yanıtı geciktirilmişken süre hücresine yazılamaz ve nedeni görünür; yeni hafta gelince giriş açılır. Geri/ileri düğmesinde de aynıdır.
  7. Hafta yüklenemezse giriş yeniden açılır; önceki haftanın satırları ekranda kalır.
- **Testler:** `WT/time-entry-page.test.js`; kayıt ve hafta yanıtını elle bitirilen bir bekletmeyle geciktirir.
- **Sabotaj (her biri ayrı kırmızı):** yanıttan sonra haftayı koşulsuz yeniden kur; ikinci tıklama denetimini kaldır; göndermedeki kilidi
  kaldır; eski sürüm numarasını kullan; hafta yüklemedeki kilidi kaldır; kilidi yalnız düğmelerden kaldırıp geri/ileri yolunda unut; başarısız
  yüklemede kilidi bırak.
- **Prototipte:** "Durum" → "Kayıt ve yükleme yavaş". Kaydetme, gönderme, hafta değiştirme, "Katıldım", "Katılmadım" ve plan alma denenir;
  "Bugünkü ekran"da aynı adımlar kaybı gösterir.
- **Saat:** 1–1,5 (ikinci inceleyen, üçüncü kuralın bu saate sığdığını söyledi).

### K1: Onaylayan ne onayladığını görsün

- **Bugün:** kategori yerine kod yazıyor (`J/Approvals/details.js:48-51`). Not yalnız fare üstüne gelince çıkıyor (`:122`). Günlük
  hedef sunucudan geliyor ama yazılmıyor. **Yeni bulgu:** onay sayfasında yalnız tablo var; `V/Approvals/Details.cshtml:42` tabloyu
  `time-entry-grid-host` içine koyuyor ve o sınıf 768 pikselin altında gizleniyor (`backbone-custom.css:8470`). Gün görünümü yalnız
  çalışanın sayfasında (`V/Index.cshtml:72`). Koda göre telefondaki yönetici hiç satır görmez; gerçek telefonda denenmedi.
  **Yeni bulgu:** çalışanın yazdığı düzeltme nedeni sunucudan geliyor (`TE/TimeEntryModels.cs:355` ve `:520`), onay sayfası göstermiyor.
- **Kapsam:** kategori adı; hücrenin altında açık not; hedef satırı; tatil adı; düzeltme nedeni; "Değişenler"de de kategori adı; telefonda
  gün gün görünüm; başlıkta ve listede `2026-W53` yanında tarihler; onay kutusunda hedefin altındaki günler.
- **Kapsam dışı (hemen sonra):** listede hedef ve "eksik gün" işareti, Görev Merkezi kartı, toplu onay kuralı.
- **Dosyalar:** `TE/TimeEntryModels.cs` (onay haftasına kategori listesi), `QH/GetApprovalWeekHandler.cs`, `V/Approvals/Details.cshtml`,
  `V/Approvals/_IndexL10n.cshtml`, `J/Approvals/details.js`, `J/Approvals/index.js`, `J/core.js`, `R/Approvals/ApprovalsIndex` 7 dil, `backbone-custom.css`.
- **Tasarım:** tarayıcı kategori listesini kendisi çağıramaz: o uç `timesheets.read` ister, onaylayanda yalnız `approvals.read` olabilir.
  Adı yalnız sunucuya bırakmak da yetmez: "Önerilenleri kur" yalnız **çeviri anahtarı** kaydeder, ad metni boştur
  (`CH/InstallRecommendedWorkCategoriesHandler.cs:59-68`); yedi dilli ad Web'deki `R/TimeEntryIndex` dosyasındadır. Bu yüzden sunucu, haftada
  geçen kategorilerin kodunu, ad metnini **ve** çeviri anahtarını verir (kapatılmışlar dahil). Sayfa sırayla ad metnini, sonra anahtarın
  çevirisini, en son kodu yazar. Bu kural bugün çizelgede var (`J/index.js:141-150`); `J/core.js`'e alınıp iki sayfada kullanılır. Not
  `textContent` ile basılır.
- **Arife:** tam gün tatilin adı gelir. Yarım günde sunucu adı boş verir (`Features/WorkingHours/WorkingHoursProvider.cs:307-315`); ekran
  yalnız "Yarım gün" yazar. Adı istenirse korunan `WorkingHours` kodu değişir; bu taslağa alınmadı.
- **Kabul:**
  1. Üç örnekte de ad görünür: adı elle yazılmış, önerilenlerden kurulmuş (yalnız anahtarı olan) ve kapatılmış kategori. Dil değişince
     önerilen kategorinin adı da değişir.
  2. Yalnız `approvals.read` yetkisi olan kişi kategori adını görür.
  3. Not, fareyle üstüne gelmeden okunur; içindeki HTML çalışmaz.
  4. Hedef satırı tatilde boş, yarım günde yarımdır; 1 Ocak'ta "Yılbaşı", arifede yalnız
     "Yarım gün" yazar.
  5. Düzeltme haftasında neden ve değişen satırlar birlikte görünür.
  6. 375 piksel genişlikte satır, not ve hedef görünür; sayfa yana taşmaz.
  7. Başka kiracının haftası 404 döner (bugünkü davranış korunur).
  8. Onay kutusu hedefin altındaki günleri sayar; onaylamayı engellemez. Kutunun gövdesi düz yazıdır.
- **Testler:** `ST/TimesheetApprovalHttpMongoTests.cs`, `WT/time-entry-t2b-admin.test.js`.
- **Sabotaj:** çeviri anahtarını yok say; kapalı kategorileri listeden düş; notu yeniden `title` yap; düzeltme nedenini sil; telefondaki gün
  görünümünü kaldır; hedef satırını kaldır; kiracı sınırını kaldır (404 testi kırmızı olmalı).
- **Saat:** 4 (rapor) + 1–2 telefon + 0,5 düzeltme nedeni + 0,5 önerilen kategori adı + 0,5 onay kutusu = 6,5–7,5.

### K2: Eksik günleri söyle, geçersiz süreyi sakla (karar 5, karar bekliyor)

- **Bugün:** gönderme yalnız genel bir soru soruyor (`J/index.js:330-341`). Anlaşılamayan süre ("abc") yalnız kutuda duruyor, sayfanın
  durumuna yazılmıyor (`:553-563`). Bu yüzden hem "Onaya gönder" hem "Taslağı kaydet" (başka hücre değişmişse) eski değeri yazıyor, yazı ve
  kırmızı işaret kayboluyor. Tablo yeniden çizilince de aynı şey oluyor.
- **Kapsam:**
  - **Eksik gün:** onay kutusu boş, eksik ve daha gelmemiş iş günlerini tarih ve gün adıyla sayar. Düğmeler "Haftaya dön" ve "Yine de gönder".
    Hiç hedefi olmayan haftada uyarı çıkmaz.
  - **Geçersiz süre:** yazılan yazı sayfanın durumunda tutulur. Hücre işaretli kalır; kaydetme, gönderme, "Katıldım", "Katılmadım" ve
    plandan doldurmanın kaydı başlamaz, kişi o hücreye götürülür. Yeniden çizim, gün değiştirme ve bilgisayar/telefon görünümü yazıyı silmez. Haftadan çıkarken sorulur. "Çok
    küçük" süre ("5dk") için bugünkü kural değişmez: eski değer kalır ve söylenir.
- **Kapsam dışı:** sunucuda engel. Eksik gün yalnız uyarıdır.
- **Dosyalar:** `J/core.js` (saf hesap), `J/index.js`, `V/_IndexL10n.cshtml`, `R/TimeEntryIndex` 7 dil.
- **Tasarım:** günler tek cümlede, düz yazıyla sayılır. Alt alta liste HTML gövde ister; onu kullananlar
  `WT/global-confirm-text-is-text.test.js:392` içinde tek tek sayılıdır, o teste dokunulmaz.
- **Kabul:**
  1. 8 Ocak Cuma günü perşembe ve cuma boşsa ikisi yazılır, hafta yine gönderilir.
  2. 6 Ocak Çarşamba günü gönderilirse kalan iki gün "daha gelmedi" diye yazılır.
  3. Hafta sonu ve tam gün tatil sayılmaz; yarım günde hedef yarımdır.
  4. Hesap ekrandaki, daha kaydedilmemiş süreleri de sayar.
  5. Bir hücrede "abc" varken başka hücre değiştirilip "Taslağı kaydet"e basılırsa istek gitmez; "abc", kırmızı işaret ve öteki süre kalır.
     Aynısı "Onaya gönder", "Katıldım" ve plandan doldurma için de geçerlidir.
  6. "abc" yazılıyken tablo yeniden çizilir ya da gün değiştirilirse yazı ve işaret durur; düzeltilince kayıt geçer.
- **Testler:** `WT/time-entry-core.test.js`, `WT/time-entry-page.test.js`.
- **Sabotaj:** hafta sonunu da say; gelmemiş günü atla; geçersiz yazıyı durumdan sil; denetimi yalnız kaydetmeden, sonra yalnız göndermeden kaldır.
- **Saat:** 3 + 0,5 gönderme + 0,5 taslak ve yeniden çizim = 4.

### K3: Son dört haftada biten görevler listede

- **Bugün:** listeye yalnız açık görevler ve yakında zaman yazılanlar giriyor (`TE/Adapters/TaskGatewayAdapter.cs:78-92`). Görevi salı
  kapatan kişi cuma o göreve yazamıyor; oysa kaydetme bunu kabul ediyor.
- **Kapsam:** kişinin kendisine atanmış, tamamlanma tarihi düzenleme penceresinde (bu hafta ve önceki 4 hafta) olan görevler
  "Son 4 haftada biten" başlığıyla, açıkların altında gelir. Biten ama daha önce zaman yazılmış görev de aynı başlıktadır, yalnız bir kez.
  Pencereden önce biten ama yakında zaman yazılmış görev bugünkü gibi listede kalır.
- **Kapsam dışı:** iptal edilen görev; başkasına devredilen görev. İkisi yalnız daha önce zaman yazıldıysa görünür.
- **Dosyalar:** `TE/Adapters/TaskGatewayAdapter.cs`, `QH/GetTimeEntryTaskOptionsHandler.cs`, `TE/TimeEntryModels.cs`, `J/index.js`,
  `V/_IndexL10n.cshtml`, `R/TimeEntryIndex` 7 dil. Görev Merkezi kodu değişmez, yalnız okunur.
- **Kabul:**
  1. 5 Ocak'ta biten görev 8 Ocak'ta listededir ve kaydedilir.
  2. Pencerenin ilk pazartesisinde biten vardır, bir gün önce biten yoktur. Sınır kiracının yerel gününe göredir.
  3. Okuma yetkisi kalkan görev listeye girmez.
  4. 50 sınırında önce açıklar gelir; dışarıda kalan biten görev aramayla bulunur ve ekranda "aramak için yazın" yazar.
- **Testler:** `ST/TimeEntryT2aReadHttpMongoTests.cs`. Buradaki `Assert.DoesNotContain(ownDone, ids)` (`:267`) bugünkü kuralı
  koruyor; **bilerek değişir** ve iki teste bölünür: pencere içinde var, dışında yok.
- **Sabotaj:** tarih sınırını kaldır; okuma denetimini kaldır; bitenleri açıkların önüne al; tekrar edeni ayıklama.
- **Saat:** 3.

### K4: Telefonda not ve tatil adı

- **Bugün:** çalışanın gün görünümünde not düğmesi ve tatilin adı yok.
- **Kapsam:** satırın altında not ve "Not" düğmesi; gün başlığında tam gün tatilin adı, yarım günde yalnız "Yarım gün" (ad
  sunucudan gelmiyor, K1). "Yarım gün" bilgisayardaki tabloda da yazar; bugün orada yalnız gölgeyle belli oluyor. Not o satırın yerinde ya da küçük pencerede
  açılır, sayfanın altında değil; kapanınca odak düğmeye döner.
- **Dosyalar:** `J/index.js`, `backbone-custom.css`, `V/_IndexL10n.cshtml`, `R/TimeEntryIndex` 7 dil ("Yarım gün").
- **Kabul:** 375 pikselde not yazılır, kaydedilir ve yeniden açınca görünür; 1 Ocak'ta "Yılbaşı", arifede "Yarım gün" yazar; Arapçada düzen bozulmaz.
- **Testler:** `WT/time-entry-page.test.js`. **Sabotaj:** gün görünümünden notu kaldır; tatil adı yerine "Tatil" yaz.
- **Saat:** 3.

### K5: Yazılı yardım

- **Kapsam:** rapor dört sayfa diyor, defterde **beş** kod var: `MYTIMESHEET`, `TIMEAPPROVALS`, `TIMEAPPROVALDETAIL` (menüde yok),
  `TIMECATEGORIES`, `TIMESETTINGS`.
- **Bugün:** onay ayrıntısı sayfası kendi yardım kodunu yazmıyor (`V/Approvals/Details.cshtml:5-11`); sayfanın kodu ancak menüden
  çözülebilir, bu sayfa menüde yok. Büyük olasılıkla Onaylar listesinin yardımı açılır ya da hiç açılmaz; denenmedi.
- **Yardımda mutlaka yazılacaklar:** süre nasıl yazılır ("8.30" değil, 8:30 ya da 8,5); unutulan gün için "Geri çek", onaydan sonra "Düzeltme iste"; onaylı hafta
  düzeltme onaylanana kadar geçerlidir; yanlış "Katıldım" en az 15 dakika kalır; bütün hafta izinliyse gönderme gerekmez; onaylayan
  ayrıldıysa geri çekip yeniden gönderilir; tatilde yazılan saat fazla mesai hesabı değildir; havuz pozisyonunda genel müdürden başka biri olmalıdır.
- **Dosyalar:** `frontend/Diten.Web/Resources/PageHelpResource.{7 dil}.resx`, `frontend/Diten.Web/Services/Help/PageHelpCatalog.cs`,
  `V/Approvals/Details.cshtml` (sayfa kodu `TIMEAPPROVALDETAIL`), `docs/roadmap/backlog/page-help-ledger.md` (beş satır düşer, sayaç ve
  tavan beş azalır). İlk üçü paketin §5 kapsamında yok; izin §7'de.
- **Kabul:** beş sayfada "?" **kendi** yardımını açar (onay ayrıntısı listeninkini değil); 7 dil doludur; olmayan bir düğme anlatılmaz.
- **Testler:** `WT/page-help-ledger.test.js`, `WT/page-help-rule-contract.test.js`. **Sabotaj:** bir dilde bir adımı sil; defterden satır silmeden metin ekle.
- **Saat:** 4 + 0,5.

### K6: Plandan gelen satır ile elle satır tek satırdır

- **Bugün:** "Görev satırı" yalnız elle açılmış satıra bakıyor (`J/index.js:500-520`); sunucu iki satırı aynı hücre sayıp bütün kaydı
  reddediyor (`TE/Validators/SaveTimeEntriesValidator.cs:56-70`).
- **Kapsam:** aynı görevin plan satırı varsa yenisi açılmaz, var olana gidilir ve söylenir. Sunucu kuralı değişmez.
- **Dosyalar:** `J/index.js`, `V/_IndexL10n.cshtml`, `R/TimeEntryIndex` 7 dil.
- **Kabul:** plandan alınan göreve elle satır eklenince tek satır kalır ve kayıt olur; sayaç ve toplantı satırı ayrı kalır.
- **Testler:** `WT/time-entry-page.test.js`. **Sabotaj:** yalnız elle satıra bak. **Saat:** 1.

### K7: Kategori yoksa doğru neden

- **Bugün:** kategori kurulmadan "Katıldım" denince "Bu görev kullanılamaz" yazıyor (`CH/AcceptTimeSuggestionHandler.cs:112-119`).
- **Kapsam:** yeni kod `TIME_SUGGESTION_CATEGORY_MISSING` ve metni: "“İç toplantı” kategorisi kurulmamış. Toplantı eklenemedi; yetkili
  kişiye haber verin." Kategori kapalıysa bugünkü "etkin değil" mesajı kalır.
- **Dosyalar:** `TE/TimeEntryModels.cs`, `CH/AcceptTimeSuggestionHandler.cs`, `J/core.js`, `V/_IndexL10n.cshtml` (hata metinleri oradan
  geçer, `:129`), `R/TimeEntryIndex` 7 dil.
- **Kabul:** hata sonrası öneri listede durur, kategori kurulunca kabul edilir.
- **Testler:** `ST/TimeSuggestionHttpMongoTests.cs`; yeni test ister. `ST/TimeEntryAdminHttpMongoTests.cs:164` ve
  `ST/TimeEntryTaskGateHttpMongoTests.cs` eski kodu **okunamayan görev** için bekler; o cevap değişmez;
  `WT/time-entry-reason-code-bridge.test.js` yeni kodu kendiliğinden ister.
- **Sabotaj:** eski kodu geri koy; `core.js` eşlemesini sil. **Saat:** 1.

### K8: "Taslağı kaydet" ilk tıklamada çalışsın

- **Bugün (kodda okundu, tarayıcıda denenmedi):** iki ayrı neden var. Düğme kapalı başlıyor (`J/index.js:1200`) ve süre yazarken
  değil, hücreden çıkınca açılıyor. Hücreden çıkınca da alt düğmeler yeniden çiziliyor (`:1193-1201`, `:1445`); basılan düğme o anda değişiyor.
- **Kapsam:** düğme yazarken açılır; alt düğmeler yeniden çizilmez, yalnız durumları değişir. Önce tarayıcıda denenir; hata görülmezse
  yalnız test eklenir, süre düşer.
- **Dosyalar:** `J/index.js`.
- **Kabul:** süre yazıp doğrudan düğmeye basınca tek tıklamada bir kayıt isteği gider; aynı şey "Onaya gönder" için de geçerlidir.
- **Testler:** `WT/time-entry-page.test.js` (düğmenin aynı düğme kaldığını da ölçer) ve elle deneme. **Sabotaj:** düğmeyi yalnız hücreden
  çıkınca aç; alt düğmeleri yeniden çiz. **Saat:** 2.

### K9: "8.30" tahmin edilmez

- **Bugün (işlev çağrılarak ölçüldü):** `8.30` ve `8,30` → 8:15, `1.30` → 1:15, `2.30` → 2:15, `8.45` → 8:30. Ekranda yalnız yuvarlama notu çıkıyor.
- **Tek kural (öneri):** nokta ya da virgülden sonra **iki basamak** varsa yalnız `00`, `25`, `50` ve `75` kabul edilir. Ötekiler reddedilir ve
  "“8.30” iki türlü okunabilir. 8:30 ya da 8,5 yazın." yazılır. Hücre K2'nin geçersiz süre kuralıyla kalır: yazı silinmez, kayıt durur.
- **Neden 8:30 saymıyoruz:** paket `1,5` ve `1.5` yazımını ondalık sayıyor (§21.2 U5) ve mevcut test `1,25` → 1:15 bekliyor
  (`WT/time-entry-core.test.js:20`). `8.30`'u saat:dakika, `8.25`'i ondalık okumak aynı yazımı iki anlama bağlar. Reddetmek yanlış saati
  hiç yazmaz ve paketin yazımlarını bozmaz.
- **Değişmeyen:** `1,5`, `8.3` gibi tek basamaklılar, `8:30`, `90dk`. `8.50` 8:30 olarak okunur ve hücrede öyle görünür.
- **Dosyalar:** `J/core.js`, `J/index.js`, `V/_IndexL10n.cshtml`, `R/TimeEntryIndex` 7 dil. Aynı işlev toplantı süresini düzeltme alanında da kullanılır (`J/index.js:1373`).
- **Kabul:** yukarıdaki dört yazım ve `8.30sa` reddedilir; `8.80` de reddedilir ve genel metni gösterir ("8:80" önerilmez); `1,25`, `8.50`, `8.75`, `8.00` geçer; mevcut testler değişmeden yeşildir.
- **Testler:** `WT/time-entry-core.test.js`, `WT/time-entry-page.test.js`. **Sabotaj:** kuralı kaldır (8:15 geri gelir); bütün iki basamaklıları reddet.
- **Saat:** 0,5–1.

## 5. Yeni metinler (7 dil)

| Anahtar (öneri) | Türkçe | Dilim |
|---|---|---|
| `SaveInProgress` | Kaydediliyor… | K0 |
| `SubmitInProgress` | Gönderiliyor… Bitene kadar süre yazılamaz. | K0 |
| `SavedButNewer` | Kaydedildi. Kayıt sürerken yazdıklarınız duruyor ama daha kaydedilmedi; yeniden kaydedin. | K0 |
| `BusyTryAgain` / `BusyLoading` | Kayıt sürüyor; bitince yeniden deneyin. / Hafta yükleniyor; bitince yeniden deneyin. | K0 |
| `WeekLoading` | Hafta yükleniyor… Bitene kadar süre yazılamaz. | K0 |
| `SaveLocked` | Kaydediliyor… Bitene kadar süre yazılamaz. | K0 |
| `ApproveBelowTarget` | Hedefin altında gün var: {günler}. | K1 |
| `HalfDay` | Yarım gün | K1, K4 |
| `ApprovalCorrectionReason` | Düzeltmenin nedeni: {neden} | K1 |
| `SubmitMissingTitle` | Haftada eksik gün var | K2 |
| `SubmitMissingEmpty` / `Short` / `Future` | {gün}: boş, hedef {hedef} / {gün}: {süre} yazıldı, hedef {hedef} / {gün}: bu gün daha gelmedi | K2 |
| `SubmitAnyway`, `BackToWeek` | Yine de gönder, Haftaya dön | K2 |
| `SubmitMissingBody` | Şu günlerde hedefin altındasınız: {günler}. İzinli ya da başka bir nedenle boşsa yine de gönderebilirsiniz. | K2 |
| `InvalidCellStops` | {gün} gününde anlaşılamayan süre var: “{yazı}”. Düzeltmeden kaydedilemez ve gönderilemez. | K2 |
| `AmbiguousDuration` | “{yazı}” iki türlü okunabilir. {saat} ya da {ondalık} yazın. (dakika 60’tan küçükse) | K9 |
| `AmbiguousDurationGeneric` | “{yazı}” iki türlü okunabilir. Saati 8:30 ya da 8,5 gibi yazın. (`8.80` gibi, saat:dakika karşılığı yoksa) | K9 |
| `PickerFinished` | Son 4 haftada biten | K3 |
| `RowAlreadyThere` | Bu iş için satır zaten var; oraya geçildi. | K6 |
| `ErrSuggestionCategoryMissing` | “İç toplantı” kategorisi kurulmamış. Toplantı eklenemedi; yetkili kişiye haber verin. | K7 |

## 6. Kurulum ve deneme (6 saat, kod yok)

Bu bölüm elle izlenir. Her adımda kim yapar, nerede yapar ve ne görmesi gerekir yazılıdır. İzinler koddan ölçüldü; **canlıdaki roller, ayarlar
ve veriler okunmadı**. 6 saat, organizasyon ve takvim verisi hazırsa yeterlidir. Pozisyonlar, yönetici bağları ya da takvim eksikse süre artar;
eksik önceden bilinmediği için saat verilmedi. Bu yüzden 3, 4 ve 5. adımlara önce bakılır.

### 6.1 Roller

Dört rol birbirine eklenir; bir kişide birden çok rol olabilir. Son sütun o sayfadaki seçim listelerinin (lookup) istediği izindir.

| Rol | Kendi izinleri | Listeler için ek izin |
|---|---|---|
| **Çalışan** | `time-entry.timesheets.read`, `time-entry.timesheets.update` | Yok. Görev listesi `timesheets.update`, kategori listesi `timesheets.read` ile gelir |
| **Onaylayan** (yöneticiler ve havuzdakiler) | Çalışan + `time-entry.approvals.read` + `platform.workflow.tasks.approve`, `platform.workflow.tasks.reject` | Yok |
| **Zaman yetkilisi** (en az iki kişi) | `time-entry.settings.manage`, `time-entry.weeks.reopen` | `platform.positions.read` (havuz pozisyonu listesi) ve `mdm.legal-entities.read` (şirket listesi) |
| **Kategori yetkilisi** | `time-entry.categories.manage` | Yok |

Kanıt: `services/Diten.Platform/src/Diten.Platform.API/Controllers/TimeEntryController.cs:43-215`; listeler
`frontend/Diten.Web/Controllers/TimeEntryController.cs:199-205` üzerinden `PositionsController.cs:20-21` ve `LegalEntitiesController.cs:34-35`.

- Zaman yetkilisinde iki liste izni yoksa Ayarlar sayfası açılır ama uyarı verir: pozisyon seçilemez, şirket adları gelmez (`J/Settings/index.js:282-306`).
- Onaylayanda iki `platform.workflow.tasks.*` izni yoksa haftayı görür, karar veremez. Bu izinler başka iş akışı onaylarında da geçerlidir;
  yalnız gerçekten onay verenlere verilir. Kiracı yöneticisi bugünkü koda göre bunları role ekleyebilir (`SeedOwnedTenantScopeKeys.cs:64-65`); canlıda denenmedi.
- Havuzdaki kişi zaman yetkilisi değildir; ona **Onaylayan** rolü gerekir. Kimse kendi haftasını onaylayamaz ve açamaz.
- `weeks.reopen` için bugün ekran yoktur, yalnız uç vardır. "Haftayı aç" ekranı 8 Şubat'tan önce çıkar.

**Kendiliğinden verilen izinler.** Modül kiracıya açılınca `Admin` rolü modülün **altı** izninin hepsini, `Viewer` rolü iki okuma iznini
(`timesheets.read`, `approvals.read`) alır (`EntitlementPermissionSyncService.cs:660-674`). Yani her `Admin` ayarları ve eski hafta açmayı da alır.
Bu izinler elle kaldırılamaz, sistem 409 verir (`RevokePermissionCommandHandler.cs:60-61`). Bunları istemediğiniz kişiyi `Admin` rolünden çıkarmak gerekir.
İki `platform.workflow.tasks.*` izni ve iki liste izni bu modülle **gelmez**.

### 6.2 Adımlar

| No | Kim | Ne yapılır | Doğru olduğu nasıl anlaşılır |
|---|---|---|---|
| 1 | Sistem sorumlusu | Önce Platform, sonra Web yayınlanır (BL-484). Modül kiracıya açılır | Menüde Zaman Çizelgem, Zaman Çizelgesi Onayları, İş Kategorileri ve Zaman Kaydı Ayarları izni olana görünür |
| 2 | Platform yöneticisi | "Kiracılar" düzenleme sayfasında **ülke** ve **saat dilimi** girilir. Boş bırakılan saat dilimi UTC olur | 00:30'da "bugün" doğru gündür. Türkiye ve İsviçre aynı kiracıdaysa tek saat dilimi geçerlidir (paket §20) |
| 3 | Platform yöneticisi (`platform.working-calendar.manage`, `…activate`; bu izinler kiracı rolüne verilemez) | "Çalışma Takvimleri"nde ülkenin **2026 ve 2027** takvimleri yüklenir ve etkinleştirilir | Çizelgede 1 Ocak "Yılbaşı" yazar, hafta sonunun hedefi boştur. Hafta sonu 8:00 hedef yazıyorsa ülke ya da takvim eksiktir |
| 4 | Organizasyon yetkilisi (`platform.positions.*`, `platform.position-assignments.*`) | "Pozisyonlar"da her pozisyonun bağlı olduğu üst pozisyon, "Pozisyon Atamaları"nda herkesin **asıl** görevi girilir | 6.3'teki denetim |
| 5 | Aynı kişi | Yedek onaylayan pozisyonu açılır; **genel müdürden başka** en az bir kişi atanır | Tek kişi genel müdürse kendi haftasını gönderemez |
| 6 | Kiracı yöneticisi | 6.1'deki roller verilir; `Admin` ve `Viewer` rollerinde kimler olduğuna bakılır | Çalışan yalnız kendi sayfasını görür |
| 7 | Kategori yetkilisi | İş Kategorileri → "Önerilenleri kur". "İç toplantı" açık kalır | Çizelgede kategori listesi dolar |
| 8 | Zaman yetkilisi | Zaman Kaydı Ayarları → havuz pozisyonu seçilir. Haftalık hatırlatma ve bütün şirketlerde sayaç **kapalı** kalır | "Havuz kaydedildi." yazar, yeniden açınca seçim durur |
| 9 | Sistem sorumlusu | 6.4'teki arka plan işi ayarı yapılır; e-posta gönderimi açıktır (`Smtp:Enabled` ana ayarda kapalıdır) | 6.5'teki deneme |
| 10 | Bir çalışan ve bir yönetici | 6.5'teki uçtan uca deneme, bilgisayarda ve gerçek telefonda | Bütün satırlar geçer |

- **Ülke boşsa** takvim hiç sorulmaz: hafta sonu ve tatil iş günü sayılır (`Features/WorkingHours/WorkingHoursProvider.cs:195-200` ve `ResolveDayKindAsync`), K2 yanlış yere "boş gün" der.
- **Günlük hedef 8 saattir ve değiştirecek ekran yoktur.** Kodda yalnız varsayılanı var (`Domain/Entities/Tenant.cs:66`), yazan yer bulunmadı. Şirketin
  günü 8 saat değilse K2 uyarısı ve hedef satırı yanlış olur; canlıdan önce sahibe sorulur, gerekiyorsa ayrı iştir.

### 6.3 Yönetici bağı denetimi

Gönderilen haftayı kimin alacağı şu sırayla bulunur (`TE/Services/ApproverResolver.cs`): kişinin asıl pozisyonunun üstündeki kişi; orası boşsa bir
üst; en üste kadar kimse yoksa havuz; havuz da boşsa hafta **gönderilemez**.

1. Pozisyon Atamaları listesinden ilk kullanacak herkesin **bir** asıl görevi olduğuna bakın.
2. Her birinin pozisyonunu açın; üst pozisyon dolu ve doğru mu? Pozisyon ayrıntısı yönetici zincirini gösterir (izni `platform.organization.read-manager-chain`).
3. Üstü olmayan kişileri (genel müdür) yazın; bunlar havuza düşer.
4. Bulunan her onaylayanda Onaylayan rolü var mı? Yoksa hafta ona gider ama karar veremez. **Sistem bunu gönderirken denetlemez.**
5. Hafta gönderildikten sonra yönetici değişirse hafta eski kişide kalır; geri çekip yeniden göndermek gerekir.

### 6.4 Üç arka plan işi

Paket §21.3 "Go-live: three job flags must be on" diyor. Bu taslak 10 Ocak için **birini** açar. Bu bir sapmadır (§8, 13. satır) ve sahibin onayını ister.

| İş (`Diten.Platform.MOD-0280.` ile başlar) | Ne yapar | 10 Ocak | Neden |
|---|---|---|---|
| `TimesheetDecisionSweepJob`, 15 dakikada bir | Görev Merkezi'nde verilen kararı haftaya işler | **Açık, gerekli** | Kapalıysa karar kaybolmaz ama biri haftayı ya da onay listesini açana kadar bekler. Göreve işlenen süre ve "onaylandı / geri gönderildi" e-postası da o ana kadar gecikir |
| `TimerMidnightCloseJob`, 15 dakikada bir | Unutulan sayacı gece yarısında kapatır, sabah e-posta atar | Kapalı kalabilir | Bütün şirketlerde sayaç kapalıysa yapacağı iş yoktur. **Sayaç açılmadan önce** açılır ve F-1 (§14) çözülür |
| `TimesheetReminderJob`, saat başı | Pazartesi 09:00'dan sonra eksik haftayı hatırlatır | Kapalı kalabilir | "Haftalık hatırlatma" kapalıyken e-posta atmaz. İzin görünmeden açılırsa izindeki kişiye de gider. Ayar açık, iş kapalıysa Ayarlar sayfası uyarır |

**Bir işin çalışması için üç anahtar birlikte açık olmalı:** `BackgroundJobs:Enabled`, `BackgroundJobs:RegisterStandardJobs` ve
`BackgroundJobs:EnabledJobs` içinde işin kendi adı. Ana ayar dosyasında birincisi **kapalı**, ikincisi açık, üçüncüsü boş
(`services/Diten.Platform/src/Diten.Platform.API/appsettings.json:53-63`).

`Enabled` bütün Platform'un ortak anahtarıdır. Başka modülün işini kendiliğinden başlatmaz, çünkü her iş kendi adını da ister
(`PlatformRecurringJobRegistrar.cs`). Ama canlı ayarda önceden adı yazılmış işler o anda çalışmaya başlar. Bu yüzden açmadan önce canlıdaki
`EnabledJobs` listesi okunur; yalnız istenen adlar kalır. Canlı ayar bu taslakta okunmadı.

**E-posta tekrarı ayrı bir iştir:** e-posta ilk kez işlemin içinde gönderilir. Başarısız olursa yeniden denemeyi `Diten.Platform.MOD-0027.EmailDispatchJob`
yapar; o kapalıysa e-posta bir daha denenmez (`QueueEmailNotificationHandler.cs:94,374-376`). Açılması önerilir, bildirim modülünün kararıdır.

### 6.5 İlk gönderim ve onay denemesi

Deneme kaydı uydurma verili ayrı bir kiracıda yapılır. Yapılamıyorsa hangi haftanın deneme olduğu yazılır; onaylı hafta silinemez.

| No | Yapılan | Beklenen |
|---|---|---|
| 1 | Çalışan görev ve kategori satırı ekler, süre ve not yazar, kaydeder | "Kaydedildi"; sayfa yenilenince aynı süre ve not |
| 2 | Bir gün boş bırakıp gönderir | Boş gün adıyla yazılır; "Yine de gönder" çalışır |
| 3 | Bantta onaylayanın adına bakar | 6.3'te bulunan kişi |
| 4 | Yönetici e-postasına ve listesine bakar | E-posta ve satır gelir; başka kişinin listesinde yoktur |
| 5 | Çalışan geri çeker, düzeltir, yeniden gönderir | Hafta taslak olur, sonra yeniden listeye gelir. Aynı gün ikinci "gönderildi" e-postası **gelmez**; kural budur |
| 6 | Yönetici telefonda açar, nedenle geri gönderir | Satır, not ve hedef görünür; çalışan nedeni bantta ve e-postada okur |
| 7 | Çalışan yeniden gönderir, yönetici **Görev Merkezi'nden** onaylar; kimse çizelge sayfalarını açmaz | En geç 15 dakika içinde onay e-postası gelir ve süre göreve işlenir. Gelmezse 6.4 çalışmıyordur |
| 8 | Çalışan "Düzeltme iste" der, değiştirir, gönderir; yönetici onaylar | Onay ekranında neden ve değişen satır; yeni sürüm geçerli olur |
| 9 | Genel müdür haftasını gönderir | Havuzdaki kişiye gider |
| 10 | İzni olmayan biri sayfanın adresini yazar | "Yetkiniz yok"; sayfa iskeleti görünmez |

**E-posta dili:** kişinin tercih ettiği dil, yoksa kiracının dili, o da yoksa İngilizcedir (`TE/Services/TimeEntryNotifier.cs:270`). Paket "kiracının dili"
diyor; o cümle eskidir (F-5). E-postayı denerken beklenen dil budur.

**Canlı kullanımdan önce hukuk (paket §22, kod işi değil, saat verilmedi):** bunlar başlamaya engel değil, canlıya engeldir. Cevaplar yazılı olmalı.

- **Herkes için:** KVKK hukuki dayanağı, çalışan aydınlatma metni ve VERBİS kaydı; Türkiye–İsviçre arasında veri aktarımı; Türkiye'de başlangıç ve bitiş
  saati tutma yükümlülüğü; şirkete göre saklama süresi; çizelgenin GxP kaydı sayılıp sayılmadığı.
- **İsviçre şirketleri:** çizelge yasal çalışma süresi kaydı değildir ve öyle sunulmaz; çalışanlara danışma; kişisel veri etki değerlendirmesi.
- **Sayaç:** İsviçre'de §22'nin 1–3 ve 6. maddeleri cevaplanmadan açılmaz; öteki şirkette dayanak, ayarın nedenine yazılır.

Cevap 10 Ocak'a yetişmezse uydurma verili gösterim yapılabilir; gerçek çalışan verisi girilmez.

Canlı rol, ayar ve arka plan işi değişikliği sahibin ayrı izniyle yapılır; bu taslak o izni vermez.

## 7. Gereken izinler

| Ne | Neden | Kim |
|---|---|---|
| Pakete yeni revizyon ve yeni onay satırı | On dilim paketin dilimlerinde yok. Onay, paketin **o günkü** metnine verilir | Sahip |
| Hukuk cevapları (§6) | Paket §22 canlıdan önce istiyor | Sahip ve hukuk danışmanı |
| `PageHelpResource` (7 dil), `PageHelpCatalog.cs`, `page-help-ledger.md` | K5; paketin §5 kapsamında yok. Toplantı ve İzin işleri de aynı dosyalara ve sayaca yazıyor, sıra gerekir | Kule / sahip |
| `backbone-custom.css` | Ortak dosya; yalnız `.time-entry-*` kuralları | Kule |
| Canlı ayarlar, roller, ülke, saat dilimi, takvim | §6 | Sahip |
| 10 Ocak’ta üç arka plan işinden yalnız birini açmak | Paketten sapma, §6.4 ve §8 | Sahip |

Başka modülün kodu, `ocelot.json`, `_Layout.cshtml` ve `.antigravity/**` değişmez.

## 8. Paketle çelişkiler

| No | Paket | Bu taslak | Önerilen çözüm |
|---|---|---|---|
| 1 | Görev listesi açık ve yakında yazılmış görevlerdir; test de bunu koruyor | K3 bitenleri ekler | Kural ve test birlikte değişir |
| 2 | §23 ve §27 dilimlerinde bu işler yok | On yeni dilim | Yeni revizyon, sonra onay |
| 3 | §12'de kategori eksikliği için ayrı kod yok | K7 yeni kod ister | §12'ye satır eklenir |
| 4 | §4.2 ve §12: süre 15–960 dakika | Karar 3: 0 olabilir | Yalnız toplantı ve sayaç satırı için, nedenle. Hemen sonra |
| 5 | §12 ve §16: hafta pencere içinde ya da yeniden açılmış olmalı | Karar 4: geri gönderilen hafta açık kalır | Üçüncü durum yazılır. Hemen sonra |
| 6 | §5.2'de "Haftayı aç" ekranı yok; uç var | Karar 4 ekran ister | Ekran eklenir. Hemen sonra |
| 7 | §20: izin kapsam dışı; İzin paketi de `Features/TimeEntry` yolunu koruyor | Karar 1 ve 2 | İş sahipsiz; iki pakete de ek gerekir |
| 8 | §21.2 toplu onay işaretleri | "İzinli güne saat" işareti eklenir | İşaretli hafta toplu onaylanmaz kuralı aynı kalır |
| 9 | §27 DL-6 onay satırı bekliyor diyor; `execution/approvals/approvals.tsv:77` satırı var ama paketin eski hâlinin özetini taşıyor (`120caffe…`, bugün `6e95726d…`) | Karar 7 DL-6'yı sonraya bırakır | Paket metni düzeltilir; yeni revizyonun onayı yeni metne verilir |
| 10 | §5 yardım dosyalarını saymıyor | K5 onlara yazar | Kapsama eklenir, izin §7 |
| 11 | §21.2 U5 ondalık yazımı kabul ediyor, iki basamaklıyı ayırmıyor | K9 `8.30` gibi yazımları reddeder | U5'e bir cümle eklenir |
| 12 | Kayıt sırasında yazma, geçersiz hücre ve telefonda onay için kural yok; onay verisinde kategori adı alanları yok | K0, K1, K2 | §3, §12 ve §16'ya madde eklenir |
| 13 | §21.3: canlıda **üç** arka plan işi açık olmalı | 10 Ocak'ta yalnız karar işleyen iş açık; sayaç ve hatırlatma kapalı olduğu için öteki ikisi kapalı (§6.4) | Kural koşullu yazılır: karar işi her zaman; gece yarısı işi sayaçtan, hatırlatma işi hatırlatma ayarından **önce** açılır |
| 14 | §14 `time-entry.*` ve karar izinlerini sayıyor; hangi role verileceği ve liste izinleri yok | §6.1 dört rolü ve ek izinleri yazar | §14'e rol tablosu eklenir (F-8) |
| 15 | §16 D3, §3.3, §3.4, §8, §21.3 N7 ve başka yerlerde kodun gerisinde kalan cümleler | Kod doğru, metin eski | §14'teki tabloya göre paket metni düzeltilir |

## 9. Bu taslakta bulunan yeni durumlar

| Durum | Bugün | Ne zaman |
|---|---|---|
| Kayıt sürerken yazılan süre siliniyor, "Kaydedildi" yazıyor | Sessiz veri kaybı | 10 Ocak, K0, inmez |
| Hafta yüklenirken yazılan süre siliniyor | Sorulmadan kaybolur | 10 Ocak, K0, inmez |
| Kiracının ülkesi boşsa hafta sonu da iş günü sayılıyor | Söylenmiyor | 10 Ocak, kurulum adımı 2 |
| Günlük hedef 8 saat, değiştirecek ekran yok | Şirketin günü farklıysa hedef yanlış | 10 Ocak'tan önce sahibe sorulur; gerekirse ayrı iş |
| Onaylayanın karar yetkisi yoksa hafta yine ona gidiyor | Gönderirken denetlenmiyor | 10 Ocak, kurulum denetimi 6.3 |
| Gönderme kutusunda "Gideceği kişi" satırı | Yok; kişi ancak gönderdikten sonra bantta görür | Hemen sonra |
| "8.30" 8:15 kaydediliyor | Yalnız yuvarlama notu | 10 Ocak, K9 |
| Önerilen kategorinin yalnız çeviri anahtarı var | Onaylayan kod görür | 10 Ocak, K1 |
| Arifenin adı sunucudan gelmiyor | Yalnız yarım gün bilgisi | 10 Ocak "Yarım gün"; ad ayrı iş |
| Telefonda onay sayfasında satır görünmüyor (koddan) | Tablo gizli, yerine bir şey yok | 10 Ocak, K1 |
| Düzeltme nedenini onaylayan görmüyor | Yazılıyor, gösterilmiyor | 10 Ocak, K1 |
| Geçersiz süre varken gönderme ya da taslak kaydı | Eski değer yazılır, yazı kaybolur | 10 Ocak, K2 |
| Beşinci yardım sayfası | Rapor dört diyordu | 10 Ocak, K5 |
| Havuzda yalnız genel müdür varsa | Haftasını gönderemez | 10 Ocak, kurulum; ekranda uyarı sonra |
| Tek yetkili kişi **kendi** eski haftasını açamaz (başkasınınkini açar) | Kural doğru | Kurulumda iki kişi |
| Hafta açma yetkisi olup onay sayfasını göremeyen kişi | "Haftayı aç" o sayfada olacak | Hemen sonra; iki yetki birlikte verilir |
| Onaylayan, hafta beklerken ayrıldı | Hafta eski kişiyi bekler | Yardımda 10 Ocak; bant hemen sonra |
| İki sekmede çakışma: hata yolunda sayfa kendiliğinden yenilenmiyor (`J/index.js:309-318`) | Yazılan ekranda durur ama kaydedilemez, yenileyince gider. Rapor B10'dan biraz farklı | Hemen sonra |
| Süre silinince not da gider | Söylenmiyor | Hemen sonra |
| Devredilen ve iptal edilen görev listede yok | Önceki sahibi saatini yazamaz | Hemen sonra, sahibe sorulur |
| Kategori açıklaması ve "İş sayılır" | Kategori sayfası dışında görünmüyor; hesabı etkilemiyor | Açıklama hemen sonra; "İş sayılır" DL-6 |
| Onay listesi ve Görev Merkezi kartı eksik haftayı göstermiyor | Toplu onayda fark edilmez | Hemen sonra |
| Düzeltmede yalnız not değiştiyse | "Değişenler" yazmaz, yalnız dakikaya bakar (`TE/Services/ApprovalWeekFacts.cs`) | Hemen sonra |
| Rapor B8: toplantı kabulü yarıda kesilirse öneri "kabul" olur, satırı oluşmaz | Nadir | Hemen sonra, 3 saat |
| Rapor B11: geri çekmede onay açık kalabilir | Nadir | Hemen sonra, 4 saat |
| Takvim yanıt vermezse çizelge günü iş günü sayar, İzin durur | Aynı gün iki sayfada farklı görünebilir | "İzinli gün" işinde karara bağlanır |

**8 Şubat 2027 sınırı:** 4–10 Ocak haftası o gün kilitlenir. "Reddedilen hafta açık kalsın" ve "Haftayı aç" bu tarihten önce çıkmalıdır.

## 10. Alanlar: nerede giriliyor, nerede görünüyor

| Alan | Giriliyor | Görünüyor |
|---|---|---|
| Görev, kategori | Çizelge, satır ekleme | Çizelge; onay ayrıntısı (kategori adı K1 ile) |
| Süre | Gün hücresi | Çizelge, onay listesi ve ayrıntısı; onaydan sonra görev |
| Not | Hücrenin "Not"u; telefonda K4 ile | Çizelge; onaylayanda açıkça K1 ile |
| Toplantı süresi düzeltmesi ve nedeni | Hücre penceresi | Çizelge ve onay ayrıntısı, ölçülen değerle |
| Düzeltme isteme nedeni | Onaylı hafta | Çizelge; onaylayanda K1 ile |
| Geri gönderme nedeni | Onay ayrıntısı | Çizelgede bant, çalışana e-posta |
| Kategori kodu, etiketi, sırası | Zaman kategorileri | Liste; seçim listesi |
| Kategori açıklaması, "İş sayılır" | Zaman kategorileri | Yalnız o sayfa |
| Havuz, hatırlatma, sayaç ve nedeni | Ayarlar | Onaylayan seçimi, e-posta, sayaç düğmesi |
| Hedef, tatil adı | Girilmez; takvimden gelir | Çizelge; telefonda K4, onaylayanda K1 ile |
| İzin | İzin sayfası | Hemen sonra |

Prototipteki "Alan listesi" aynı bilgiyi alan alan gösterir.

## 11. Açık kalanlar

1. Sahibin prototipi görmesi ve yedi karar.
2. Telefonda onay sayfası, ilk tıklama, kayıt sürerken ve hafta yüklenirken yazma ve onay ayrıntısında açılan yardım gerçek tarayıcıda denenmeli; hepsi koddan okundu.
3. Canlıdaki roller, ayarlar, ülke, saat dilimi, takvim, yönetici bağları ve arka plan işleri okunmadı.
4. Şirketin günlük çalışma süresi 8 saat mi? Değilse hedef için ayrı iş gerekir (§6.2).
5. Sürüm 3'ün bağımsız incelemesi.
6. Hukuk cevapları (§6).
7. Paketin §14'te açık görünen maddeleri.

## 12. Bağımsız incelemenin bulguları ve cevabı (sürüm 1)

| Bulgu | Kodda doğru mu? | Sonuç |
|---|---|---|
| B1 kayıt sürerken yazılan silinir | Doğru | K0: ilk iş, inmez |
| B2 geçersiz süre taslakta da kaybolur | Doğru | K2 genişledi |
| B3 önerilen kategoride ad boş | Doğru | K1 tasarımı değişti: metin ve çeviri anahtarı birlikte gelir |
| B4 "8.30" → 8:15 | Doğru, işlev çağrılarak ölçüldü | K9. İnceleyen "8:30 mu demek istediniz?" uyarısı önerdi; tek ve kesin kural için ret seçildi |
| B5 arife adı gelmez | Doğru | Kapsama alınmadı; "Yarım gün" yazılır, prototip düzeldi |
| B6 izin ve dosya listesi eksik | Doğru | K2, K3, K5, K6, K7 dosyaları, §5, §7 ve §8 tamamlandı; günler tek cümlede |
| Saat, sabotaj, K3 başlığı, hukuk, B8 ve B11 | Doğru | §1, §3, §4, §6, §7, §9 |
| Prototipte K1 etiketli iki fazlalık | Doğru | Onay kutusu cümlesi K1'e alındı (+0,5). Listede "toplam / hedef" "Hemen sonra" oldu |

## 13. Kapanış incelemesinin bulguları ve cevabı (sürüm 2)

| Bulgu | Kodda doğru mu? | Sonuç |
|---|---|---|
| Y1 üç arka plan işi | Doğru; üç anahtar gerekiyor | §6.4 ve §8 satır 13. Bir düzeltme: ana anahtar başka modülün işini kendiliğinden açmaz, her iş kendi adını ister; canlı liste yine de önce okunur |
| Y2 rol dağılımı ve kendiliğinden verilen izinler | Doğru | §6.1; liste izinleri de ölçüldü |
| Y3 hafta yüklenirken yazılan silinir | Doğru | K0'ın üçüncü kuralı; prototipte denenir |
| Y4 kopya bilgisi, §9 tablosu, `8.80` metni | Doğru | Başlık, §9 ve §5 düzeldi |
| Kurulum sırası | Doğru; ikisi eksikti | §6.2. Ek ölçüm: ülke boşsa takvim hiç sorulmaz; günlük hedefi değiştiren ekran yok |
| Prototipte "Gideceği kişi" taslakta yok | Doğru | §1 ve §9'a "Hemen sonra" olarak yazıldı |
| Prototipte üç kilit denenemiyor | Doğru | "Katıldım", "Katılmadım" ve plan alma "Kayıt ve yükleme yavaş" durumunda kilitlenir. Alınan plan artık üründeki gibi hemen kaydedilir |

## 14. Ekim incelemesi (17f29160): F-1…F-9 bugün ne durumda?

Kaynak: `docs/records/reviews/MOD-0280-FU01/2026-10-22-17f29160.md` ve `2026-10-22-17f29160-ct-karsilastirma-01.md`. Bugünkü paket (`6e95726d…`) ve kod okunarak
karşılaştırıldı. 11 Kasım'daki UYGUN sonucu yalnız DL-6'yı kapsar, bu maddeleri kapatmaz.

| Madde | Bugün | Ölçülen | 10 Ocak'ı etkiler mi? |
|---|---|---|---|
| F-1 sabah bildirimi | **Açık** | Paket §16 D3 hâlâ "tam bir bildirim" diyor. Gece yarısından sonra sayfa işten önce açılırsa sayaç `Notify: false` ile kapanır, bildirim hiç gitmez (`TE/Services/TimerReadModel.cs:62`). Testler iki yolu ayrı ölçüyor, bu sırayı ölçmüyor | **Koşullu:** sayaç kapalıysa hayır. Sayaç açılmadan önce kapanmalı |
| F-2 kayıt anahtarları | **Açık** | Paket §2.4 ve §16 D1 her kayıtta `UserId` istiyor; kategori, ayar ve görev toplamı kiracı kaydıdır, `UserId` taşımaz | Hayır, metin |
| F-3 onay anahtarı | **Açık** | Paket §3.3 ve §8 `…:{revision}` yazıyor; kod gönderim sayısını da ekliyor (`TE/Services/TimesheetApprovalService.cs:143-149`). Doğrusu kod | Hayır, metin |
| F-4 uç listesi | **Açık** | Paket §3.4 `POST /admin/weeks/{weekId}/reopen` diyor; kod `POST admin/weeks/reopen` ve gövdede kişi ile hafta istiyor (`TimeEntryController.cs:142`). `task-options` ve `categories/manage` listede yok | Hayır. "Haftayı aç" ekranından (8 Şubat) önce düzelmeli |
| F-5 e-posta dili | **Açık** | Paket N7 "kiracının dili" diyor; kod kişinin dilini kullanıyor | **Evet, kurulum bilgisi.** §6.5'te doğrusu yazıldı; paket cümlesi açık |
| F-6 takvimin kimliği | **Kısmen kapandı** | C-4 notu MOD-0362'ye geçişi anıyor; bağımlılık tabloları hâlâ `CAND-CAP-0010` diyor | Hayır, metin |
| F-7 açık borçlara bağ | **Açık** | Paket §20 hiçbir BL numarası vermiyor. Defterde BL-479, 483, 484 ve 488 kısmen kapalı; 486 ve 489 açık | Kod olarak hayır. BL-484'ün yayın sırası §6.2'de |
| F-8 kurulum sırası ve roller | **Açık** (pakette) | Pakette tek sıra ve rol tablosu yok | **Evet.** İçeriği §6'da yazıldı; pakete taşınınca kapanır |
| F-9 kanıt ve kabul kutuları | **Açık** | §27'deki kabul commit'leri Ekim'de incelenen pakette de vardı; kabul kutuları hâlâ boş | Hayır, ama paket yeniden onaylanırken sorulur |

**Özet:** dokuz maddenin hiçbiri tam kapanmadı; sekizi açık, biri (F-6) kısmen kapalı. 10 Ocak'ı F-5 ve F-8 doğrudan, F-1 yalnız sayaç açılırsa etkiler.

**Paket revizyonuna yazılacak iş (kod değil; F-1'in testi ayrıca):**

1. F-1: §16 D3 daraltılır: "bildirim, sayacı arka plan işi kapatırsa gider; sayfa önce kapatırsa yalnız ekranda görünür". Sayaç açılacaksa "önce sayfa, sonra iş"
   sırasını ölçen test eklenir. Bu test 10 Ocak saatlerinde **yoktur**.
2. F-2: kişi kayıtları ile kiracı kayıtlarının anahtarı ayrı yazılır.
3. F-3 ve F-4: anahtar ve uç listesi koda göre düzeltilir.
4. F-5: dil sırası kişi → kiracı → İngilizce olarak yazılır.
5. F-6: `CAND-CAP-0008`, `CAND-CAP-0010` ve MOD-0362 ilişkisi §26'da tek satırda yazılır.
6. F-7: §20'ye açık BL maddelerinin numaraları eklenir.
7. F-8: §6.1–§6.5 pakete taşınır.
8. F-9: her kabul kutusunun yanına kanıtı ya da "ölçülmedi" yazılır.
