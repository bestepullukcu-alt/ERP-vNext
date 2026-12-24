# Zaman Çizelgesi (MOD-0280-FU01): 10 Ocak 2027 kapsamı

> **Taslak, onaysız, pakete sonra işlenecek.** Bu dosya module pack değildir. Kod, commit ya da dağıtım izni vermez.
> Yürürlükteki paket `execution/domains/human-capital-management/module-packs/MOD-0280-FU01-time-entry-weekly-timesheet.md`
> değişmedi (sha256 `6e95726df08bd98d274a2cf3a69b058018d349ae1f64660c0939afc9d3631472`). Çelişkide paket kazanır.

| Bilgi | Değer |
|---|---|
| Sürüm | 1 (2026-12-25). Bağımsız inceleme yapılmadı |
| Dayanak | `docs/records/audits/2026-12/mod-0280-fu01-benchmark-01/REPORT.md` (`Rapor`) |
| Prototip | `.tmp/prototip/cizelge-prototip-v1.html`. Sahip henüz görmedi; değişiklik isterse bu taslak da değişir |
| Okunan kod | HEAD `085f8baa0`; `services` ve `frontend` raporun okuduğu hâlle aynı |
| Nasıl ölçüldü | Yalnız kod okundu. Ekran, servis ve test çalıştırılmadı; canlıya bakılmadı |
| Saatler | Kaba tahmin: kod, test, 7 dil ve inceleme dahil ajan saati |

**Yol kısaltmaları.** `TE` = `services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry` ·
`QH` = `TE/Handlers/QueryHandlers` · `CH` = `TE/Handlers/CommandHandlers` ·
`J` = `frontend/Diten.Web/wwwroot/assets/js/TimeEntry` · `V` = `frontend/Diten.Web/Views/TimeEntry` ·
`R` = `frontend/Diten.Web/Resources/Views/TimeEntry` · `WT` = `frontend/Diten.Web/tests` ·
`ST` = `services/Diten.Platform/tests/Diten.Platform.Application.Tests/TimeEntry`.

---

## 1. Özet

Zaman Çizelgesi bugün çalışır hâlde yazılı. 10 Ocak için sekiz küçük düzeltme, kurulum ve uçtan uca deneme gerekir.

| Ne | Saat |
|---|---|
| K1–K8, rapordaki tahmin | 21 |
| Bu taslakta bulunan ekler: K1'de telefon görünümü 1–2 ve düzeltme nedeni 0,5; K2'de geçersiz süre 0,5; K5'te beşinci sayfa 0,5 | 2,5–3,5 |
| Kurulum ve deneme (§6) | 6 |
| **Toplam** | **29,5–30,5** |
| Paket eki yazma ve bağımsız inceleme | 2–4, ayrıca |

Rapordaki 27 saat bu eklerden önceki sayıdır. **En küçük hâl:** K1, K2 ve K3, ekleriyle 12–13 saat; kurulum ve deneme bunun üstüne gelir.

**Kapsam dışı:** izin gösterimi, eski haftayı açma, toplantı satırını sıfırlama, çakışmada yazılanı koruma, ekip toplamları (DL-6), sayaç.
Bunlar "Hemen sonra"dır; prototipte o etiketle görünür (§9).

## 2. Sahibin yedi kararı (hepsi karar bekliyor)

| No | Soru | Öneri | Tersi seçilirse |
|---|---|---|---|
| 1 | İzinli gün çizelgede ne zaman görünsün? | İzin canlıya çıkınca, hemen sonra | 10 Ocak'a yaklaşık 10 saat eklenir ve İzin aynı gün canlı olmalıdır |
| 2 | İzinli güne saat yazılabilsin mi? | Evet; kişi uyarılır, yönetici işareti görür | Yazılamaz; önce izin düzeltilir. Karar 1'e bağlıdır |
| 3 | Yanlış toplantı ya da sayaç satırı sıfırlanabilsin mi? | Evet; neden zorunlu, eski değer iz kalır. Hemen sonra | En az 15 dakika kalır (bugünkü kural) |
| 4 | Süresi geçen hafta nasıl açılsın? | Geri gönderilen hafta onaylanana kadar açık kalır; diğerini yetkili kişi nedenle açar. Hemen sonra, **8 Şubat'tan önce** | Hepsi kilitli kalır; geç gelen ret düzeltilemez |
| 5 | Eksik hafta gönderilebilsin mi? | Evet; boş ve eksik günler tek tek yazılır | Gönderilemez. İzin görünmediği için izinli günü olan herkes takılır |
| 6 | Sayaç 10 Ocak'ta kapalı mı? | Evet | Unutulan sayaç gece yarısına kadar saat yazar; önce hukuk cevabı, gece yarısı ve çakışma işleri gerekir |
| 7 | K1–K8'in hepsi 10 Ocak'a girsin, ekip toplamları sonraya kalsın mı? | Evet | Yalnız K1–K3 |

10 Ocak kodunu yalnız **karar 5 ve 7** etkiler (karar 1'in tersi dışında). Karar 6 bir ayardır. 2, 3 ve 4 sonraya kalabilir.

## 3. Sıra ve bağlar

| Sıra | Dilim | Saat | Bağ |
|---|---|---|---|
| 1 | K1 Onaylayanın göreceği hafta | 5,5–6,5 | Yok |
| 2 | K2 Göndermeden önce uyarı | 3,5 | Karar 5 |
| 3 | K3 Biten görevler listede | 3 | Yok |
| 4 | K7 Doğru kategori mesajı | 1 | Yok |
| 5 | K8 İlk tıklama | 2 | K2 ile aynı dosya (`J/index.js`); arka arkaya yazılır |
| 6 | K6 Plan ve elle satır | 1 | K8 ile aynı dosya |
| 7 | K4 Telefonda not ve tatil adı | 3 | K1'in gün görünümü varsa ortak parça kullanılır |
| 8 | K5 Yazılı yardım | 4,5 | En son: metin, biten ekranı anlatır |

**Süre yetmezse iniş sırası:** önce K5, sonra K4, K6, K8, K7. K1, K2 ve K3 inmez; bunlar yetişmezse çizelge 10 Ocak'ta gösterilmez.
K5 inerse 10 Ocak'ta yardım, uygulama dışında bir sayfalık yazıyla verilir. Yarım kalan dilim çıkmaz.

**Her dilim için kurallar:** yeni metin 7 dilde (en, tr, fr, es, zh, ar, ru). Yeni sorgu kiracıyla sınırlıdır; yetki anahtarı eklenmez.
Test üretim kodunu çalıştırır. Aşağıdaki sabotaj uygulanınca ilgili test kırmızı olmalıdır. Yeni uç, port ve `ocelot.json` değişikliği yok.

## 4. Dilimler

### K1: Onaylayan ne onayladığını görsün

- **Bugün:** kategori yerine kod yazıyor (`J/Approvals/details.js:48-51`). Not yalnız fare üstüne gelince çıkıyor (`:122`). Günlük
  hedef sunucudan geliyor ama yazılmıyor. **Yeni bulgu:** onay sayfasında yalnız tablo var; `V/Approvals/Details.cshtml:42` tabloyu
  `time-entry-grid-host` içine koyuyor ve o sınıf 768 pikselin altında gizleniyor (`backbone-custom.css:8470`). Gün görünümü yalnız
  çalışanın sayfasında (`V/Index.cshtml:72`). Koda göre telefondaki yönetici hiç satır görmez; gerçek telefonda denenmedi.
  **Yeni bulgu:** çalışanın yazdığı düzeltme nedeni sunucudan geliyor (`TE/TimeEntryModels.cs:355` ve `:520`), onay sayfası göstermiyor.
- **Kapsam:** kategori adı; hücrenin altında açık not; hedef satırı; tatil adı; düzeltme nedeni; "Değişenler"de de kategori adı; telefonda
  gün gün görünüm; başlıkta ham `2026-W53` yanında tarihler.
- **Kapsam dışı:** listede "eksik gün" işareti, Görev Merkezi kartı, toplu onay kuralı.
- **Dosyalar:** `TE/TimeEntryModels.cs` (onay satırına kategori adı), `QH/GetApprovalWeekHandler.cs`, `TE/Services/ApprovalWeekFacts.cs`,
  `V/Approvals/Details.cshtml`, `J/Approvals/details.js`, `J/core.js`, `R/Approvals` 7 dil, `backbone-custom.css`.
- **Tasarım:** adı sunucu ekler, kapatılmış kategoriler dahil. Tarayıcı kategori listesini kendisi çağıramaz: o uç
  `timesheets.read` ister, onaylayanda yalnız `approvals.read` olabilir. Ad bulunamazsa kod yazılır. Not `textContent` ile basılır.
- **Kabul:**
  1. Kapatılmış kategorinin satırında ad görünür.
  2. Yalnız `approvals.read` yetkisi olan kişi kategori adını görür.
  3. Not, fareyle üstüne gelmeden okunur; içindeki HTML çalışmaz.
  4. Hedef satırı tatilde boş, yarım günde yarımdır; 1 Ocak'ta "Yılbaşı" yazar.
  5. Düzeltme haftasında neden ve değişen satırlar birlikte görünür.
  6. 375 piksel genişlikte satır, not ve hedef görünür; sayfa yana taşmaz.
  7. Başka kiracının haftası 404 döner (bugünkü davranış korunur).
- **Testler:** `ST/TimesheetApprovalHttpMongoTests.cs`, `WT/time-entry-t2b-admin.test.js`.
- **Sabotaj:** kategori adını kod yap; kapalı kategorileri listeden düş; notu yeniden `title` yap; düzeltme nedenini sil.
- **Saat:** 4 (rapor) + 1–2 telefon + 0,5 düzeltme nedeni.

### K2: Göndermeden önce eksik günleri söyle (karar 5, karar bekliyor)

- **Bugün:** gönderme yalnız genel bir soru soruyor (`J/index.js:330-341`). **Yeni bulgu:** hücrede anlaşılamayan süre ("abc") varken
  gönderilirse, kayıtlı eski değer uyarısız gidebilir; önce testle kanıtlanır.
- **Kapsam:** onay kutusu boş, eksik ve daha gelmemiş iş günlerini tarih ve gün adıyla sayar. Düğmeler "Haftaya dön" ve "Yine de
  gönder". Anlaşılamayan süre varsa göndermez, hücreye götürür. Hiç hedefi olmayan hafta için uyarı çıkmaz.
- **Kapsam dışı:** sunucuda engel. Kural yalnız uyarıdır.
- **Dosyalar:** `J/core.js` (saf hesap), `J/index.js`, `R/TimeEntryIndex` 7 dil.
- **Kabul:**
  1. 8 Ocak Cuma günü perşembe ve cuma boşsa ikisi yazılır, hafta yine gönderilir.
  2. 6 Ocak Çarşamba günü gönderilirse kalan iki gün "daha gelmedi" diye yazılır.
  3. Hafta sonu ve tam gün tatil sayılmaz; yarım günde hedef yarımdır.
  4. Hesap ekrandaki, daha kaydedilmemiş süreleri de sayar.
  5. "abc" yazılı hücre varken gönderme isteği gitmez.
- **Testler:** `WT/time-entry-core.test.js`, `WT/time-entry-page.test.js`.
- **Sabotaj:** hafta sonunu da say; gelmemiş günü atla; geçersiz hücre denetimini kaldır.
- **Saat:** 3 + 0,5.

### K3: Son dört haftada biten görevler listede

- **Bugün:** listeye yalnız açık görevler ve yakında zaman yazılanlar giriyor (`TE/Adapters/TaskGatewayAdapter.cs:78-92`). Görevi salı
  kapatan kişi cuma o göreve yazamıyor; oysa kaydetme bunu kabul ediyor.
- **Kapsam:** kişinin kendisine atanmış, tamamlanma tarihi düzenleme penceresinde (bu hafta ve önceki 4 hafta) olan görevler
  "Son 4 haftada biten" başlığıyla, açıkların altında gelir.
- **Kapsam dışı:** iptal edilen görev; başkasına devredilen görev. İkisi yalnız daha önce zaman yazıldıysa görünür.
- **Dosyalar:** `TE/Adapters/TaskGatewayAdapter.cs`, `QH/GetTimeEntryTaskOptionsHandler.cs`, `TE/TimeEntryModels.cs`, `J/index.js`,
  `R/TimeEntryIndex` 7 dil. Görev Merkezi kodu değişmez, yalnız okunur.
- **Kabul:**
  1. 5 Ocak'ta biten görev 8 Ocak'ta listededir ve kaydedilir.
  2. Pencerenin ilk pazartesisinde biten vardır, bir gün önce biten yoktur. Sınır kiracının yerel gününe göredir.
  3. Okuma yetkisi kalkan görev listeye girmez.
  4. 50 sınırında önce açıklar gelir; dışarıda kalan biten görev aramayla bulunur ve ekranda "aramak için yazın" yazar.
- **Testler:** `ST/TimeEntryT2aReadHttpMongoTests.cs`. Buradaki `Assert.DoesNotContain(ownDone, ids)` (`:267`) bugünkü kuralı
  koruyor; **bilerek değişir** ve iki teste bölünür: pencere içinde var, dışında yok.
- **Sabotaj:** tarih sınırını kaldır; okuma denetimini kaldır; bitenleri açıkların önüne al.
- **Saat:** 3.

### K4: Telefonda not ve tatil adı

- **Bugün:** çalışanın gün görünümünde not düğmesi ve tatilin adı yok.
- **Kapsam:** satırın altında not ve "Not" düğmesi; gün başlığında tatil adı ve "yarım gün". Not o satırın yerinde ya da küçük pencerede
  açılır, sayfanın altında değil; kapanınca odak düğmeye döner.
- **Dosyalar:** `J/index.js`, `backbone-custom.css`, gerekirse `R/TimeEntryIndex` 7 dil.
- **Kabul:** 375 pikselde not yazılır, kaydedilir ve yeniden açınca görünür; 1 Ocak'ta "Yılbaşı" yazar; Arapçada düzen bozulmaz.
- **Testler:** `WT/time-entry-page.test.js`. **Sabotaj:** gün görünümünden notu kaldır; tatil adı yerine "Tatil" yaz.
- **Saat:** 3.

### K5: Yazılı yardım

- **Kapsam:** rapor dört sayfa diyor, defterde **beş** kod var: `MYTIMESHEET`, `TIMEAPPROVALS`, `TIMEAPPROVALDETAIL` (menüde yok),
  `TIMECATEGORIES`, `TIMESETTINGS`.
- **Yardımda mutlaka yazılacaklar:** süre nasıl yazılır; unutulan gün için "Geri çek", onaydan sonra "Düzeltme iste"; onaylı hafta
  düzeltme onaylanana kadar geçerlidir; yanlış "Katıldım" en az 15 dakika kalır; bütün hafta izinliyse gönderme gerekmez; onaylayan
  ayrıldıysa geri çekip yeniden gönderilir; tatilde yazılan saat fazla mesai hesabı değildir; havuz pozisyonunda genel müdürden başka biri olmalıdır.
- **Dosyalar:** `frontend/Diten.Web/Resources/PageHelpResource.{7 dil}.resx`, `frontend/Diten.Web/Services/Help/PageHelpCatalog.cs`,
  `docs/roadmap/backlog/page-help-ledger.md` (beş satır düşer, sayaç ve tavan beş azalır).
- **Kabul:** beş sayfada "?" açılır; 7 dil doludur; olmayan bir düğme anlatılmaz.
- **Testler:** `WT/page-help-ledger.test.js`, `WT/page-help-rule-contract.test.js`. **Sabotaj:** bir dilde bir adımı sil; defterden satır silmeden metin ekle.
- **Saat:** 4 + 0,5.

### K6: Plandan gelen satır ile elle satır tek satırdır

- **Bugün:** "Görev satırı" yalnız elle açılmış satıra bakıyor (`J/index.js:500-520`); sunucu iki satırı aynı hücre sayıp bütün kaydı
  reddediyor (`TE/Validators/SaveTimeEntriesValidator.cs:56-70`).
- **Kapsam:** aynı görevin plan satırı varsa yenisi açılmaz, var olana gidilir ve söylenir. Sunucu kuralı değişmez.
- **Dosyalar:** `J/index.js`, `R/TimeEntryIndex` 7 dil.
- **Kabul:** plandan alınan göreve elle satır eklenince tek satır kalır ve kayıt olur; sayaç ve toplantı satırı ayrı kalır.
- **Testler:** `WT/time-entry-page.test.js`. **Sabotaj:** yalnız elle satıra bak. **Saat:** 1.

### K7: Kategori yoksa doğru neden

- **Bugün:** kategori kurulmadan "Katıldım" denince "Bu görev kullanılamaz" yazıyor (`CH/AcceptTimeSuggestionHandler.cs:112-119`).
- **Kapsam:** yeni kod `TIME_SUGGESTION_CATEGORY_MISSING` ve metni: "“İç toplantı” kategorisi kurulmamış. Toplantı eklenemedi; yetkili
  kişiye haber verin." Kategori kapalıysa bugünkü "etkin değil" mesajı kalır.
- **Dosyalar:** `TE/TimeEntryModels.cs`, `CH/AcceptTimeSuggestionHandler.cs`, `J/core.js`, `R/TimeEntryIndex` 7 dil.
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

## 5. Yeni metinler (7 dil)

| Anahtar (öneri) | Türkçe | Dilim |
|---|---|---|
| `ApprovalTargetRow` | Hedef | K1 |
| `ApprovalCorrectionReason` | Düzeltmenin nedeni: {neden} | K1 |
| `SubmitMissingTitle` | Haftada eksik gün var | K2 |
| `SubmitMissingEmpty` / `Short` / `Future` | {gün}: boş, hedef {hedef} / {gün}: {süre} yazıldı, hedef {hedef} / {gün}: bu gün daha gelmedi | K2 |
| `SubmitAnyway`, `BackToWeek` | Yine de gönder, Haftaya dön | K2 |
| `SubmitInvalidCell` | {gün} gününde anlaşılamayan süre var. | K2 |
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

Canlı rol, ayar ve arka plan işi değişikliği sahibin ayrı izniyle yapılır.

## 7. Gereken izinler

| Ne | Neden | Kim |
|---|---|---|
| Pakete yeni revizyon ve yeni onay satırı | K1–K8 paketin dilimlerinde yok; paket değişince sha değişir | Sahip |
| Ortak yardım dosyaları ve `page-help-ledger.md` | K5; başka modüller de aynı anda yazıyor, sıra gerekir | Kule / sahip |
| `backbone-custom.css` | Ortak dosya; yalnız `.time-entry-*` kuralları | Kule |
| Canlı ayarlar | §6 | Sahip |

Başka modülün kodu, `ocelot.json`, `_Layout.cshtml` ve `.antigravity/**` değişmez.

## 8. Paketle çelişkiler

| No | Paket | Bu taslak | Önerilen çözüm |
|---|---|---|---|
| 1 | Görev listesi açık ve yakında yazılmış görevlerdir; test de bunu koruyor | K3 bitenleri ekler | Kural ve test birlikte değişir |
| 2 | §23 ve §27 dilimlerinde K1–K8 yok | Sekiz yeni dilim | Yeni revizyon, sonra onay |
| 3 | §12'de kategori eksikliği için ayrı kod yok | K7 yeni kod ister | §12'ye satır eklenir |
| 4 | §4.2 ve §12: süre 15–960 dakika | Karar 3: 0 olabilir | Yalnız toplantı ve sayaç satırı için, nedenle. Hemen sonra |
| 5 | §12 ve §16: hafta pencere içinde ya da yeniden açılmış olmalı | Karar 4: geri gönderilen hafta açık kalır | Üçüncü durum yazılır. Hemen sonra |
| 6 | §5.2'de "Haftayı aç" ekranı yok; uç var | Karar 4 ekran ister | Ekran eklenir. Hemen sonra |
| 7 | §20: izin kapsam dışı; İzin paketi de `Features/TimeEntry` yolunu koruyor | Karar 1 ve 2 | İş sahipsiz; iki pakete de ek gerekir |
| 8 | §21.2 toplu onay işaretleri | "İzinli güne saat" işareti eklenir | İşaretli hafta toplu onaylanmaz kuralı aynı kalır |
| 9 | §27 DL-6 onay satırı bekliyor diyor; `execution/approvals/approvals.tsv:77` satırı var | Karar 7 DL-6'yı sonraya bırakır | Paket metni düzeltilir |

## 9. Bu taslakta bulunan yeni durumlar

| Durum | Bugün | Ne zaman |
|---|---|---|
| Telefonda onay sayfasında satır görünmüyor (koddan) | Tablo gizli, yerine bir şey yok | 10 Ocak, K1 |
| Düzeltme nedenini onaylayan görmüyor | Yazılıyor, gösterilmiyor | 10 Ocak, K1 |
| Geçersiz süre varken gönderme | Eski değer gidebilir | 10 Ocak, K2 |
| Beşinci yardım sayfası | Rapor dört diyordu | 10 Ocak, K5 |
| Havuzda yalnız genel müdür varsa | Haftasını gönderemez | 10 Ocak, kurulum; ekranda uyarı sonra |
| Tek yetkili kişi kendi eski haftasını açamaz | Kural doğru | Kurulumda iki kişi |
| Hafta açma yetkisi olup onay sayfasını göremeyen kişi | "Haftayı aç" o sayfada olacak | Hemen sonra; iki yetki birlikte verilir |
| Onaylayan, hafta beklerken ayrıldı | Hafta eski kişiyi bekler | Yardımda 10 Ocak; bant hemen sonra |
| İki sekmede çakışma: hata yolunda sayfa kendiliğinden yenilenmiyor (`J/index.js:309-318`) | Yazılan ekranda durur ama kaydedilemez, yenileyince gider. Rapor B10'dan biraz farklı | Hemen sonra |
| Süre silinince not da gider | Söylenmiyor | Hemen sonra |
| Devredilen ve iptal edilen görev listede yok | Önceki sahibi saatini yazamaz | Hemen sonra, sahibe sorulur |
| Kategori açıklaması ve "İş sayılır" | Kategori sayfası dışında görünmüyor; hesabı etkilemiyor | Açıklama hemen sonra; "İş sayılır" DL-6 |
| Onay listesi ve Görev Merkezi kartı eksik haftayı göstermiyor | Toplu onayda fark edilmez | Hemen sonra |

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
2. Telefonda onay sayfası ve ilk tıklama gerçek tarayıcıda denenmeli; ikisi de yalnız koddan okundu.
3. Canlıdaki roller, ayarlar ve arka plan işleri bilinmiyor.
4. Bu taslağın bağımsız incelemesi.
