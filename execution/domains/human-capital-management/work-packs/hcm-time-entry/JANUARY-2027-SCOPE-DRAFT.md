# Zaman Çizelgesi (MOD-0280-FU01): 10 Ocak 2027 kapsamı

> **Taslak, onaysız, pakete sonra işlenecek.** Bu dosya module pack değildir. Kod, commit ya da dağıtım izni vermez.
> Yürürlükteki paket `execution/domains/human-capital-management/module-packs/MOD-0280-FU01-time-entry-weekly-timesheet.md`
> değişmedi (sha256 `6e95726df08bd98d274a2cf3a69b058018d349ae1f64660c0939afc9d3631472`). Çelişkide paket kazanır.

| Bilgi | Değer |
|---|---|
| Sürüm | 2 (2026-12-25). Bağımsız incelemenin altı bulgusu işlendi (§12) |
| İnceleme | Sürüm 1 için KOŞULLU: `docs/records/reviews/MOD-0280-FU01/2026-12-25-january-scope-draft.md`. **Sürüm 2 henüz incelenmedi** |
| Dayanak | `docs/records/audits/2026-12/mod-0280-fu01-benchmark-01/REPORT.md` (`Rapor`) |
| Prototip | Kaynak `.tmp/prototip/cizelge.govde.html`; kalıcı yer `docs/roadmap/plans/timesheet-prototype-v1/` (oradaki kopya sürüm 1’indir, yenilenmeli). Sahip henüz görmedi; değişiklik isterse bu taslak da değişir |
| Okunan kod | HEAD `dc62ba182`; `services` ve `frontend` raporun okuduğu hâlle aynı |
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
| Paket eki yazma ve bağımsız inceleme | 2–4, ayrıca |

İnceleyen 32–34 dedi. Yarım saatlik fark, onun önerdiği ve kapsama alınan onay kutusu cümlesidir (K1, kabul 8).

**En küçük hâl:** K0, K1, K2 ve K3, 14,5–16 saat; kurulum ve deneme bunun üstüne gelir. İnceleyen aynı paketi 14–15,5 buldu.

**Kapsam dışı:** izin gösterimi, eski haftayı açma, toplantı satırını sıfırlama, iki sekme çakışmasında yazılanı koruma, onay listesinde
hedef ve "eksik gün" işareti, ekip toplamları (DL-6), sayaç. Bunlar "Hemen sonra"dır; prototipte o etiketle görünür (§9).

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
| 1 | K0 Kayıt sürerken yazılan süre kaybolmasın | 1–1,5 | Yok. İlk iş |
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

### K0: Kayıt sürerken yazılan süre kaybolmasın (inmez, ilk iş)

- **Bugün (kodda okundu, denenmedi):** "Taslağı kaydet" isteği gittikten sonra yanıt gelmeden başka hücreye yazılan süre silinir ve ekranda
  "Kaydedildi" yazar. Kayıttan sonra hafta sunucudan yeniden okunup satırlar baştan kurulur (`J/index.js:314-322` → `:270` → `:226-269`);
  yalnız süresiz satırlar korunur (`:251`, `:257`). Kayıt sürerken ne giriş ne düğme kilitlenir. Aynı yol gönderme (`:330`), "Katıldım" (`:380`), "Katılmadım" (`:390`) ve plandan
  doldurmada (`:460-495`) da vardır. Mevcut testlerde bunu ölçen yok.
- **Kapsam, iki kural:**
  1. **Kayıt:** istek, basıldığı andaki süreleri taşır. Yanıt gelince ekran yeniden kurulmaz; yeni sürüm numarası alınır (yanıtta zaten var,
     `TE/TimeEntryModels.cs:468-473`), arada yazılan "kaydedilmedi" olarak durur ve kişiye söylenir. Arada yazılmadıysa bugünkü yenileme sürer.
  2. **Gönder, "Katıldım", "Katılmadım", plandan doldur:** basıldığı andan yanıta kadar süre girişi kilitlidir; hafta durumu değiştiği için.
- Kayıt sürerken düğme "Kaydediliyor…" yazar ve kapalıdır; ikinci tıklama ikinci istek göndermez. Haftadan ya da sayfadan çıkış bekletilir.
  Kayıt başarısızsa yazılanların hepsi durur.
- **Kapsam dışı:** başka sekmede değişen hafta (hemen sonra).
- **Dosyalar:** `J/index.js`, `J/core.js` (gönderilen ile ekrandaki farkı bulan saf kural), `V/_IndexL10n.cshtml`, `R/TimeEntryIndex` 7 dil.
- **Kabul:**
  1. Yanıtı geciktirilmiş kayıt sırasında başka hücreye yazılan süre ekranda kalır, "Kaydedildi" tek başına yazmaz; ikinci kayıt onu yazar.
  2. Aynı hücreye yeniden yazılırsa son yazılan kalır; odak ve imleç yerinden oynamaz.
  3. Hızlı iki tıklamada bir istek gider.
  4. Gönderme sürerken hücreye yazılamaz; gönderilen haftada ekranda görülen süreler vardır.
  5. İkinci kayıt yeni sürüm numarasıyla gider, çakışma hatası almaz.
- **Testler:** `WT/time-entry-page.test.js`; kayıt yanıtını elle bitirilen bir bekletmeyle geciktirir.
- **Sabotaj (her biri ayrı kırmızı):** yanıttan sonra haftayı koşulsuz yeniden kur; ikinci tıklama denetimini kaldır; göndermedeki kilidi
  kaldır; eski sürüm numarasını kullan.
- **Saat:** 1–1,5.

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
- **Kabul:** yukarıdaki dört yazım ve `8.30sa` reddedilir; `1,25`, `8.50`, `8.75`, `8.00` geçer; mevcut testler değişmeden yeşildir.
- **Testler:** `WT/time-entry-core.test.js`, `WT/time-entry-page.test.js`. **Sabotaj:** kuralı kaldır (8:15 geri gelir); bütün iki basamaklıları reddet.
- **Saat:** 0,5–1.

## 5. Yeni metinler (7 dil)

| Anahtar (öneri) | Türkçe | Dilim |
|---|---|---|
| `SaveInProgress` | Kaydediliyor… | K0 |
| `SubmitInProgress` | Gönderiliyor… Bitene kadar süre yazılamaz. | K0 |
| `SavedButNewer` | Kaydedildi. Kayıt sürerken yazdıklarınız duruyor ama daha kaydedilmedi; yeniden kaydedin. | K0 |
| `BusyTryAgain` | Kayıt sürüyor; bitince yeniden deneyin. | K0 |
| `ApproveBelowTarget` | Hedefin altında gün var: {günler}. | K1 |
| `HalfDay` | Yarım gün | K1, K4 |
| `ApprovalCorrectionReason` | Düzeltmenin nedeni: {neden} | K1 |
| `SubmitMissingTitle` | Haftada eksik gün var | K2 |
| `SubmitMissingEmpty` / `Short` / `Future` | {gün}: boş, hedef {hedef} / {gün}: {süre} yazıldı, hedef {hedef} / {gün}: bu gün daha gelmedi | K2 |
| `SubmitAnyway`, `BackToWeek` | Yine de gönder, Haftaya dön | K2 |
| `SubmitMissingBody` | Şu günlerde hedefin altındasınız: {günler}. İzinli ya da başka bir nedenle boşsa yine de gönderebilirsiniz. | K2 |
| `InvalidCellStops` | {gün} gününde anlaşılamayan süre var: “{yazı}”. Düzeltmeden kaydedilemez ve gönderilemez. | K2 |
| `AmbiguousDuration` | “{yazı}” iki türlü okunabilir. {saat} ya da {ondalık} yazın. | K9 |
| `PickerFinished` | Son 4 haftada biten | K3 |
| `RowAlreadyThere` | Bu iş için satır zaten var; oraya geçildi. | K6 |
| `ErrSuggestionCategoryMissing` | “İç toplantı” kategorisi kurulmamış. Toplantı eklenemedi; yetkili kişiye haber verin. | K7 |

## 6. Kurulum ve deneme (6 saat, kod yok)

1. "Önerilenleri kur" ile kategoriler kurulur; "İç toplantı" açık kalır.
2. Zaman yöneticisi havuzu seçilir. Pozisyonda **genel müdürden başka** biri olmalıdır; tek kişi genel müdürse haftasını gönderemez.
3. `time-entry.*` yetkileri rollere elle verilir. Kararı veren kişide `platform.workflow.tasks.approve` ve `…reject` de olmalıdır.
   Eski hafta açma yetkisi en az iki kişide olur; kimse kendi haftasını açamaz.
4. Onay sonucunu işleyen `Diten.Platform.MOD-0280.TimesheetDecisionSweepJob` açılır. Hatırlatma ve gece yarısı işleri kapalı kalır.
5. Haftalık hatırlatma ve bütün şirketlerde sayaç kapalı bırakılır.
6. Bir çalışan ve bir yöneticiyle bilgisayarda ve gerçek telefonda deneme: giriş, not, gönderme, geri çekme, ret, düzeltme, onay.

**Canlı kullanımdan önce hukuk (paket §22, kod işi değil, saat verilmedi):** bunlar başlamaya engel değil, canlıya engeldir. Cevaplar yazılı olmalı.

- **Herkes için:** KVKK hukuki dayanağı, çalışan aydınlatma metni ve VERBİS kaydı; Türkiye–İsviçre arasında veri aktarımı; Türkiye'de başlangıç ve bitiş
  saati tutma yükümlülüğü; şirkete göre saklama süresi; çizelgenin GxP kaydı sayılıp sayılmadığı.
- **İsviçre şirketleri:** çizelge yasal çalışma süresi kaydı değildir ve öyle sunulmaz; çalışanlara danışma; kişisel veri etki değerlendirmesi.
- **Sayaç:** İsviçre'de §22'nin 1–3 ve 6. maddeleri cevaplanmadan açılmaz; öteki şirkette dayanak, ayarın nedenine yazılır.

Cevap 10 Ocak'a yetişmezse uydurma verili gösterim yapılabilir; gerçek çalışan verisi girilmez.

Canlı rol, ayar ve arka plan işi değişikliği sahibin ayrı izniyle yapılır.

## 7. Gereken izinler

| Ne | Neden | Kim |
|---|---|---|
| Pakete yeni revizyon ve yeni onay satırı | On dilim paketin dilimlerinde yok. Onay, paketin **o günkü** metnine verilir | Sahip |
| Hukuk cevapları (§6) | Paket §22 canlıdan önce istiyor | Sahip ve hukuk danışmanı |
| `PageHelpResource` (7 dil), `PageHelpCatalog.cs`, `page-help-ledger.md` | K5; paketin §5 kapsamında yok. Toplantı ve İzin işleri de aynı dosyalara ve sayaca yazıyor, sıra gerekir | Kule / sahip |
| `backbone-custom.css` | Ortak dosya; yalnız `.time-entry-*` kuralları | Kule |
| Canlı ayarlar | §6 | Sahip |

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

## 9. Bu taslakta bulunan yeni durumlar

| Durum | Bugün | Ne zaman |
|---|---|---|
| Kayıt sürerken yazılan süre siliniyor, "Kaydedildi" yazıyor | Sessiz veri kaybı | 10 Ocak, K0, inmez |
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
2. Telefonda onay sayfası, ilk tıklama, kayıt sürerken yazma ve onay ayrıntısında açılan yardım gerçek tarayıcıda denenmeli; hepsi koddan okundu.
3. Canlıdaki roller, ayarlar ve arka plan işleri bilinmiyor.
4. Sürüm 2'nin bağımsız incelemesi.
5. Hukuk cevapları (§6).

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
