# MOD-0357 Toplantılar: bağımsız ikinci karşılaştırma (02)

Tarih: 2026-12-25 · Kod okuması: dal `chore/ct/mg-ct-02`, `3d74e24fa` · Kaynaklara erişim: 2026-12-24 ve 2026-12-25

Alt ajan raporudur. Öneridir; sahip kararı ya da onay değildir. Önce dış kaynaklar okundu, sonra önceki tarama (01) ve prototip açıldı. Amaç önceki öneriyi doğrulamak değil, çürütmeye çalışmaktı.

## 1. Karar tablosu

| # | Karar | Sonuç | Değişiklik ya da kısa gerekçe | Kanıt gücü |
|---|---|---|---|---|
| 1 | Yalnız düzenleyen ve "tüm toplantılar" yetkilisi değiştirir, iptal eder | **DEĞİŞTİRİRİM** | İlk yarı doğru. Ama kodda "tüm toplantılar" bir **okuma** yetkisidir (`read-all`). Okuyabilen herkes iptal edebilir hâle gelmesin; ayrı "tüm toplantıları yönet" yetkisi olsun. Tutanak yazmak bu kuralın dışında kalsın | Güçlü |
| 2 | Saat değişince yanıtlar sıfırlanır | **KATILIYORUM** | Standart bunu zorunlu tutuyor. Yalnız başlangıç ya da bitiş değişince; yer değişince değil. Düzenleyenin yanıtı kalır | Güçlü |
| 3 | Geçmiş tarihe toplantı uyarıyla açılır, davet gitmez | **DEĞİŞTİRİRİM** | "Geçmiş" bitişe göre ölçülsün. 14:00'te başlayan toplantıyı 14:05'te açan kişinin davetleri gitmeli | Orta |
| 4 | Başlangıçta 4–6 tür elle girilir | **KATILIYORUM** | Biri mutlaka "Genel toplantı" olsun. Sayının kendisi için dış kanıt yok | Zayıf |
| 5 | İK birebir, gizlilik hazır olunca başlar | **KATILIYORUM** | SAP ve Oracle bu görüşmeyi genel toplantıdan ayrı, dar görünürlükle tutuyor | Orta |
| 6 | Tek toplantı gizlenemez, gizlilik türden gelir | **DEĞİŞTİRİRİM** | 10 Ocak için doğru, kalıcı kural olarak yanlış. Okunan dört takvim ürünü de (Outlook, Google, Odoo, Frappe) tek kayıtta gizliliğe izin veriyor. Tür gizliliği bitince toplantı bazında da açılsın | Güçlü |
| 7 | 1 gün önce e-posta, 15 dakika önce uygulama | **DEĞİŞTİRİRİM** | 15 dakika kalsın. Toplantı başına "1 gün önce" yerine önceki **iş günü** tek özet e-posta. Pazartesi toplantısının hatırlatması pazar günü gitmesin | Zayıf |
| 8 | Tutanak yayımlanınca yalnız bağlantı gider | **KATILIYORUM** | Google Meet ve Teams de bağlantıyla çalışıyor | Orta |
| 9 | Çevrimiçi bağlantı elle yapıştırılır | **KATILIYORUM** | Odoo da elle yapıştırmayı destekliyor. Ayrıntı ayrı ajanda | Orta |
| 10 | Dış katılımcının yalnız adı tutanağa yazılır | **KATILIYORUM** | Yanına kurum adı eklensin. Ad da kişisel veridir; hukuk görüşü alınmadı | Orta |
| 11 | Yoklama türde işaretliyse zorunlu | **KATILIYORUM** | Okunan ISO 9001 rehberi yoklamayı şart saymıyor; bu şirketin seçimidir | Orta |
| 12 | Tür değişince elle yazılan korunur | **KATILIYORUM** | Sormadan korunsun; soru penceresi yerine küçük "türünkini kullan" bağlantısı | Zayıf |
| 13 | Başlamamış toplantının tutanağı yayımlanamaz | **KATILIYORUM** | Dış ürün kanıtı **bulunamadı**. Gerekçe bizim kodumuz: yayım, toplantıyı kapatıyor. Prototip bugün yalnız uyarıyor, engellemiyor | Kod: güçlü; dış: yok |

**Sahibin ek soruları**

| Soru | Kısa cevap |
|---|---|
| Müsait olmayan kişi yeni tarih isteyebilsin mi? | Evet, ama yalnız **istek** olarak. Tarihi yalnız düzenleyen değiştirir. 10 Ocak'tan hemen sonra |
| Bu, hiyerarşiyi bozar mı? | Hayır. Kararı üst verir. Okunan hiçbir üründe kademe kısıtı bulunamadı |
| Karşı tarafın takvimini görüp boşluğa göre seçmek gerekli mi? | Evet, Outlook, Google ve Oracle'ın eski sürümünde var. Yalnız durum görünür; başlık görünmez. 10 Ocak'tan hemen sonra, **ilk iş** |
| Planlanmış görev karşı tarafa görünür mü? | Görevin kendisi görünmez. Yalnız **saat ayrılmışsa** "Belki dolu" görünür; engellemez |

## 2. Yöntem ve sınır

- **[O]**: sayfa ya da kaynak kod açıldı ve okundu. Okuma, sayfayı metne çevirip özetleyen araçla yapıldı; ekran görülmedi.
- **[Ö]**: yalnız arama özeti. Daha zayıf kanıttır.
- "Belgede yazmıyor", "üründe yok" demek değildir.
- Hiçbir ürün denenmedi. Kendi sistemimizde servis, test ve ekran çalıştırılmadı. Kod cümleleri okumaya dayanır.
- Saatler kaba tahmindir; ölçülmüş bir hıza dayanmaz.
- Kod yollarında `PA` = `services/Diten.Platform/src/Diten.Platform.Application/Features`.

## 3. Yeni tarih önerme

### 3.1 Ürünler ne yapıyor

| Ürün | Kim önerir | Düzenleyene nasıl düşer | Kabul edilince | Başkaları görür mü | Kapatma ve sınır |
|---|---|---|---|---|---|
| Outlook | Davetli; "belki" ya da "ret" ile birlikte, isteğe bağlı mesajla [K1] | Konusunda "yeni saat önerildi" yazan yanıt; bütün öneriler birlikte görülebilir [K1, K2] | Düzenleyen saati günceller ve gönderir. Resmî örnekte öneren kişinin yanıtı da "yanıtlamadı"ya döner [K2] | Belgede yazmıyor | Düzenleyen kapatabilir; varsayılan açık [K1, K3]. **Tekrarlayan toplantıda yok** [K1]. Öneri için kişi sınırı bulunamadı |
| Teams | Ayrı bir Teams belgesi bulunamadı; Outlook takvimi üzerinden | Bulunamadı | Bulunamadı | Bulunamadı | Kanal toplantısında önerinin ulaşmadığına dair kullanıcı bildirimi var [Ö, K4] |
| Google Calendar | Bütün davetliler; mesaj eklenebilir. Düzenleme yetkisi olan doğrudan değiştirir [K5] | Etkinlikte saat simgesi; e-posta yalnız "etkinlik yanıtları" açıksa [K5] | Öneriyi inceleyip kaydeder, etkinlik taşınır [K5] | Belgede yazmıyor | 200'den çok davetli ve tüm gün etkinlikte kapalı [K5]. Kapatma ayarı bulunamadı |
| Zoho Calendar (ek örnek) | Davetliler [K6] | Uygulama içi bildirim ve e-posta | Onaylanana dek saat değişmez | Mesaj düzenleyene **ve diğer katılımcılara** yazılıyor [K6] | Tüm gün etkinlikte yok; kapatma bulunamadı |
| ERPNext / Frappe | Yok. Yalnız evet, hayır, belki [K7] | – | – | – | – |
| Odoo 19 | Belgede bulunamadı. Düzenleyen boş saatlerini sunar [K8] | – | – | – | Yeniden planlama için üçüncü taraf eklenti var [Ö] |
| SAP Sales/Service Cloud | Katılımcının önerisi bulunamadı. Müşteriye seçenek sunan ayrı bir özellik var [Ö, K9] | – | – | – | Yeniden planlama yetkisi ayarla sınırlanabiliyor [K10] |
| SAP S/4, SuccessFactors | Bulunamadı | – | – | – | – |
| Oracle Fusion Sales | Yok; kabul ya da ret. Belge, uygunluğu önceden sormayı söylüyor [K11] | – | – | – | – |
| Oracle Fusion birebir görüşme | Çalışan görüşmeyi kendisi açabilir ve **tarihini değiştirebilir** [K12, K13] | – | – | Yalnız adı yazılı yönetici | Günde bir görüşme [K12] |

**Ortak standart** aynı modeli tanımlar. Katılımcı karşı öneri gönderir. Düzenleyen ya reddeder ya da toplantıyı yeniden planlar ve etkilenen herkese yeni istek yollar [K14].

### 3.2 Hiyerarşi

- Okunan hiçbir ürün belgesinde role ya da kademeye göre kısıt **bulunamadı**. Kural hep "düzenleyen karar verir".
- Oracle'da çalışan, yöneticisiyle görüşme açıp tarihini değiştirebiliyor [K12, K13]. Bu, öneriden daha ileri bir haktır.
- Doğrudan bu soruyu inceleyen araştırma **bulunamadı**. Bir Microsoft araştırma metni, üst yöneticilerin takvimlerini kapalı tuttuğunu ve sekreterlerin davetleri önce kendilerinin süzmek istediğini anlatıyor [K15]. Yani hassas nokta öneri değil, takvimin görünmesi ve davetin süzülmesidir.
- **Cevap:** Ast saati değiştirmez, yalnız sorar. Üst istemezse saat aynı kalır. Bu, telefonda "perşembe olur mu?" demenin kayıtlı hâlidir. Kademe kuralı yazmak gereksizdir; çok bölümlü toplantılarda kimin kimin üstü olduğu da belirsizdir.

### 3.3 Önerilen en sade tasarım

| Konu | Öneri |
|---|---|
| Ne | Yanıt alanında üçüncü seçenek: **"Başka saat öner"**. "Ertele" denmesin |
| Alanlar | Gün, başlangıç saati, isteğe bağlı not. Süre aynı kalır |
| Not | Serbest metin, en çok 200 karakter. Altında: "Nedenini yazmanız gerekmez; sağlık bilgisi yazmayın." Yalnız düzenleyen görür |
| Yanıt | Öneri ne kabul ne rettir. Kişi "Yanıt bekliyor – saat önerdi" görünür |
| Kim görür | Öneren ve düzenleyen. Diğerleri görmez; toplantı pazarlığa dönmez |
| Tarihi kim değiştirir | Yalnız düzenleyen. "Bu saate al" düzenleme ekranını yeni saatle **dolu açar**; düzenleyen kaydeder |
| Kabul sonrası | Herkese değişiklik haberi gider, yanıtlar sıfırlanır. Öneren kişi "Katılacak" sayılır; saati kendisi istedi. Bu nokta Outlook örneğinden bilinçli olarak ayrılır |
| Ret sonrası | "Saat değişmeyecek" haberi gider; kişi katılıp katılmayacağını yanıtlar |
| Kaç kez | Kişi başına bir açık öneri. Yenisi eskisinin yerine geçer. Reddedilince aynı saat için ikinci öneri yok; saat değişirse hak yenilenir |
| Kapalı olduğu yer | Türde "Yeni saat önerilebilir" ayarı. Günlük ve tekrarlayan toplantı, kurul ve katılımı zorunlu türler: kapalı. İK birebir: açık |
| Zorunlu toplantı | Öneri yok. Kişi "Katılamayacağım" ve not yazar. Mazereti yoklamada düzenleyen işaretler |
| Başlamış, bitmiş, iptal | Düğme görünmez |
| Büyük toplantı | Sayı sınırı koymayın; tür ayarı yeter |

"Bir öneri" ve "ret sonrası ikinci yok" kuralları ürün belgesinden gelmez; bu raporun sadelik tercihidir.

**İş büyüklüğü:** 10–16 saat (kayıt, iki eylem, haber, ekran, 7 dil, test). 01 numaralı rapordaki 8–12 saat, "belki" ile birlikte verilmişti ve fazla iyimser görünüyor.

**Bugün açık olabilecek yan kapı:** Davetin takvim dosyasında düzenleyenin gerçek e-postası var (`PA/Meetings/Services/MeetingIcsBuilder.cs:92-93`). Karşı öneriyi kapatan satır yok. Outlook kullanan davetli büyük olasılıkla şimdiden Outlook'tan saat önerebilir; öneri düzenleyenin postasına gider, sistem bilmez. Düzenleyen orada kabul ederse sistemdeki saat eski kalır. Denenmedi. Microsoft'un "karşı öneri istemiyorum" satırı [Ö, K16] bunu kapatabilir: 0,5–1 saat, 10 Ocak'a.

## 4. Takvimi görüp boşluğa göre saat seçmek

### 4.1 Ürünler

| Ürün | Ne var | Varsayılan görünen | Gizleme |
|---|---|---|---|
| Outlook | Kişi başına satır; dolu, belirsiz ve çalışma saati dışı ayrı renkte; otomatik seçme [K17]. Telefonda herkes uygunsa yeşil gösterge [Ö, K18] | Yalnız dolu/boş [K19, uzman sitesi] | Kişi paylaşımı kapatabilir [K19]. Özel kaydın ayrıntısını yalnız kişi ve katılanlar görür [K20] |
| Microsoft öneri servisi | Ortak saat önerir; çalışma saatine uyar. **Bilinmeyen** kişiyi boş saymaz, yüzde 49 sayar [K21] | Durum: boş, belirsiz, dolu, ofis dışı [K22] | – |
| Google | "Zaman bul"; en çok 50 kişi [K23] | Yönetici belirler: hiç, yalnız dolu/boş, tümü [K24] | Kişi kendi ayarını değiştirir ve bu üstün gelir [K24] |
| Oracle E-Business (eski) | Kişilerin tek tek ve **birlikte** uygunluğu [K25] | Metni yalnız takvime erişimi olan görür | "Dolu/boş göster" seçimi |
| Oracle Fusion Sales | Bulunamadı; uygunluğu önceden kontrol edin diyor [K11] | – | – |
| Odoo | Uygun olmayan katılımcı uyarısı [K26] | Gizli kayıt "Meşgul" görünür [K26] | Kayıt bazında |
| ERPNext randevu | Yalnız başka randevulara ve tatil listesine bakar; görev ve izne bakmaz [K27] | – | – |
| SAP | Dahili katılımcı uygunluğu bulunamadı | – | – |

Üst kademenin takvimini kademeye göre ayrıca koruyan ürün **bulunamadı**. Koruma kişinin kendi ayarıyla yapılıyor.

### 4.2 Görevler meşgul sayılıyor mu

| Ürün | Durum |
|---|---|
| Google | Saati olmayan görev her zaman gizli. Saatli görev varsayılan olarak gizli; kişi "Meşgul" yaparsa başkasına dolu görünür, ayrıntısı görünmez [K28, K29]. Odak zamanı, çakışan toplantıları kendiliğinden reddedebilir [K30] |
| Outlook | Görev takvime sürüklenince etkinlik olur; dolu mu boş mu olduğu sayfada yazmıyor [K31]. Kullanıcılar, Planner görevlerinin kendilerini "meşgul" gösterip takvimi kapattığından yakınıyor [K32, topluluk] |
| Odoo | Yalnız "meşgul" işaretli takvim kayıtları sayılıyor. **Reddedilmiş toplantı da dolu sayılıyor** [K33] |
| Oracle E-Business | Kayıtta dolu/boş seçilir. Görevin takvimde görünmesi uygulamaya göre değişir [K25] |
| ERPNext, SAP | Görev hesaba katılmıyor [K27]; SAP'de bulunamadı |

### 4.3 Bizde hangi veri var

| Veri | Durum | Yer |
|---|---|---|
| Toplantılar | Hazır. Reddedilen ve iptal edilen sayılmaz; yanıtlanmamış olan sayılır | `PA/WorkAggregation/Calendar/CalendarMeetingReader.cs:41-63` |
| Görev saat bloğu | Hazır. **Yalnız `PlannedStartAt` + `PlannedDurationMinutes`** gerçek saat bloğudur | `TaskItem.cs:165-182`; `GetMyWorkCalendarHandler.cs:71-75` |
| Bloğu kim yazar | Yalnız görevi üstlenen kişi. İki blok çakışırsa engel, toplantıyla çakışırsa yalnız uyarı | `PA/Tasks/Handlers/CommandHandlers/TaskItemTransitionHandlers.cs:1546-1550, 1595-1617` |
| Süre verilmezse | Tahmini süre, o da yoksa 60 dakika. 60 dakika varsayım olabilir | `PA/Tasks/Services/TaskPlanBlockRules.cs:18-37` |
| `PlannedDate` | Yalnız gün planı; saat değil | `TaskItem.cs:162-163` |
| `DueAt`, `StartAt` | Son tarih ve başlangıç tarihi; takvim hesabına blok olarak girmiyor | `TaskItem.cs:159-160` |
| Görevde gizlilik alanı | `TaskItem` içinde bulunamadı. Bu yüzden başkasına görev başlığı hiç verilmemeli | arama |
| Çalışma saati, tatil | Hazır; çok kişi için tek sorgu var. Bugün herkese şirketin varsayılan saati döner | `PA/WorkingHours/IWorkingHoursProvider.cs:27-43, 108-113` |
| Öğle arası | Yok. Günün tek başlangıç ve bitişi var | aynı dosya `:105-106` |
| Yarım gün tatil | İşaret var, ama çalışma penceresi kısalmıyor | aynı dosya `:75-79` |
| Kişinin saat dilimi | Bu hesapta yok; şirket dilimi kullanılıyor | aynı dosya `:91-95` |
| İzin | Kodda izin talebi kaydı bulunamadı; İzin paketi henüz yazılıyor | arama |
| Saha ziyaretleri | Saatli kayıt var, ama ayrı serviste ve kişi bağı metin | `PlannedVisit.cs:46-66` |
| Gizli toplantı | Pakette kural hazır: başkasına yalnız "meşgul"; kod yok | MOD-0357 paketi S15-9 |

Mevcut takvim ucu yalnız **kişinin kendi** takvimini verir (`GetMyWorkCalendarHandler.cs:17-19`). Başkası için ayrı, yalnız durum dönen yeni bir okuma gerekir. Mevcut uç genişletilmemeli.

### 4.4 "Boş" yazmak yanıltır

Kişinin Outlook ya da Google takvimindeki işler bizde yok. Bu yüzden "Boş" ya da yeşil tik kullanılmasın. Metin: **"Sistemde çakışma görünmüyor"**. Ekranın altında bir kez: "Outlook ve Google takvimleri dahil değildir." Microsoft'un "bilinmiyor" durumunu boş saymaması aynı düşüncenin kanıtıdır [K21].

### 4.5 Neyi nasıl sayalım

| Durum | Karşı tarafa görünen | "İlk ortak saat" |
|---|---|---|
| Kabul edilmiş ya da kendi düzenlediği toplantı | Dolu | Atlar |
| Gizli toplantı | Dolu. Gizli olduğu belli edilmez | Atlar |
| Onaylı izin (gün ya da yarım gün) | **Müsait değil**. "İzinli" yazılmaz | Atlar |
| Saat ayrılmış görev | Belki dolu. Başlık yok | Önce atlar; başka saat yoksa işaretli önerir |
| Yanıtlanmamış davet | Belki dolu | Aynı |
| Reddedilmiş davet, iptal edilmiş toplantı | Hiç | Saymaz |
| Yalnız son tarihi olan görev | Hiç | Saymaz |
| Yalnız günü planlı ya da bütün günlük iş | Hiç. Kişi kendi takviminde görür | Saymaz |
| Tamamlanmış ya da iptal edilmiş görev | Hiç | Saymaz |
| İsteğe bağlı çağrılan kişi | Durumu görünür | Engel sayılmaz (S27 gelince) |
| Kişinin isteğe bağlı olduğu toplantı | Belki dolu | Önce atlar (S27 gelince) |
| Tekrarlayan toplantı | Açılmış olanlar dolu. Henüz üretilmemiş tekrarlar görünmez | Yalnız açılmışları atlar |
| Çalışma saati dışı, hafta sonu, tatil | Çalışma saati dışı | Atlar; elle seçilebilir |
| Yarım gün tatil | Uyarı | Pencere düzelene dek o günü atlar |
| Öğle arası | Veri yok | Uydurulmaz. Şirket ayarı sonra: 3–5 saat |
| Toplantılar arası boşluk | Yok | Arka arkaya izin verilir; tampon ayarı sonra |
| Farklı saat dilimi | Şirket dilimi, adı yazılı | Kişisel çalışma saati gelince düzelir |

**Görev neden kesin dolu değil?** Planı kişi kendisi koyar ve taşıyabilir. Kesin dolu saysak, gününü görevle dolduran kişi hiç toplantıya çağrılamaz; Planner yakınması tam budur [K32]. Hiç saymasak kişinin planı görünmez olur. Orta yol "Belki dolu"dur. Tek etiket kullanmak, bunun görev mi yanıtlanmamış davet mi olduğunu da sızdırmaz.

**"İzinli" yazılsın mı?** Prototip "O gün izinli" gösteriyor (`toplanti.govde.html:123`). Outlook'ta "ofis dışı" ayrı bir durumdur [K22], yani örneği var. Yine de öneri "Müsait değil": toplantı kurmak için yeterli, İK bilgisini gereksiz yere dağıtmaz. Hukuki değerlendirme yapılmadı.

### 4.6 En sade tasarım

1. Tarih, saat ve kişi seçilince **her kişinin yanında tek satır durum**. Kaydetmeyi engellemez (§5.7 ile uyumlu).
2. **"Uygun saat bul"** düğmesi: önümüzdeki 10 iş gününden, 15 dakikalık adımla **üç öneri**. Biri seçilince form dolar.
3. Büyük kişi–gün tablosu ilk sürümde yok. Telefonda okunmaz ve en pahalı parçadır. Üç öneri telefonda üç kart olur.
4. Yalnız toplantı açabilen, yalnız **forma eklediği** kişileri sorar; en çok 50 kişi ve 10 iş günü. Kişi seçmeden takvim gezilemez.
5. Yanıt yalnız kişi, durum ve zaman aralığı taşır. Başlık, tür, düzenleyen ve neden sunucudan hiç çıkmaz.
6. Kademeye göre kural yok. İstenirse sonra: "Müsaitliğimi gösterme" ayarı; başkası "Bilinmiyor" görür (2–3 saat).

| Parça | Zaman | Saat |
|---|---|---|
| Kişi başına durum | Hemen sonra, ilk iş | 8–12 |
| Uygun saat bul (üç öneri) | Hemen ardından | 6–10 |
| İzin bilgisinin eklenmesi | İzin modülü gelince | 3–5 |
| Kişi–gün tablosu | İhtiyaç kanıtlanırsa | 12–18 |

**Neden 10 Ocak değil?** Davet, yanlış saat ve yazma güvenliği hataları önce gelir. İzin verisi yok, gizli toplantı kodu yok. Ayrıca bu ekran ilk kez başkasının zamanını gösterecek; aceleye gelmemeli.

**Yeni tarih önerme ile ilişkisi:** Biri ötekini gereksiz kılmaz. Uygun saat bulma önerilerin sayısını azaltır. Ama dış takvimleri görmediğimiz için kişi yine "o saatte müşterideyim" diyebilmelidir. Önce uygun saat, sonra öneri.

## 5. On üç karar: lehte ve aleyhte kanıt

**1. Kim değiştirir.**
Lehte: Outlook'ta davetli ayrıntıyı değiştiremez [K34]. Frappe'de katılımcı yalnız okur [K7]. SAP'de değişikliği düzenleyen ve sahibiyle sınırlayan ayar var [K10].
Aleyhte: Odoo'da katılımcılar varsayılan olarak düzenleyebiliyor [K26]. Google'da düzenleme yetkisi verilen davetli saati değiştirir [K5]. SAP'de kısıt varsayılan değildir ve sürükle-bırakta uygulanamıyor [K10].
Gerekçe: Bizim kodda yazma "düzenle" izni ister, ama S28 taslağı katılımcıyı ve `read-all` sahibini de yeterli sayıyor (paket R1-D15). `read-all` açıkça okuma için tanımlı (`PA/Meetings/MeetingModels.cs:22-25`). Denetçiye verilen bu yetki, "düzenle" izniyle birleşince her toplantıyı iptal ettirir. Tutanak yazma ayrı izinlidir (`minutes-write`) ve öyle kalmalı; yoksa kurul sekreteri tutanak yazamaz.

**2. Yanıtların sıfırlanması.**
Lehte: Takvim standardı, başlangıç, bitiş, süre ya da tekrar değişince düzenleyen dışındaki yanıtların sıfırlanmasını **zorunlu** tutuyor; yer değişikliğini isteğe bırakıyor [K35]. Microsoft örneğinde yanıt "yanıtlamadı"ya dönüyor [K2]. Google için yalnız kullanıcı bildirimi var [Ö, K36].
Aleyhte: Frappe sıfırlamıyor [K7]. Odoo tek toplantıda açık sıfırlama göstermiyor, tekrarlayanda sıfırlıyor [K26].
Not: Bizim takvim dosyası **her** değişiklikte yanıtı "bekliyor" yazıyor (`MeetingIcsBuilder.cs:98-101`). Yalnız yer değişince Outlook yeniden sorar, sistemde "Kabul" kalır. İkisi aynı kurala bağlanmalı.

**3. Geçmiş tarih.**
Lehte: Frappe geçmiş tarihi engellemiyor [K7]. Odoo başlamış toplantı için davet göndermiyor [K37]. Google için aynı bilgi arama özetinde çıktı, sayfada doğrulanamadı [Ö].
Aleyhte: Odoo'nun başlangıca bakan kuralı, "şimdi toplanıyoruz" durumunda daveti engeller.
Gerekçe: Bitişi geçmişse davet yok; sürüyorsa davet var.

**4. Dört ile altı tür.**
Lehte: Tür bizde zorunlu, katalog hazır değil. ERPNext kalite toplantısında tür alanı yok [K38]; okunan takvim belgelerinde de zorunlu bir tür kataloğu görülmedi. Yani engeli biz koyuyoruz, hafif tutmalıyız.
Aleyhte: Sonradan katalog gelince elle girilen türlerin eşlenmesi gerekir. Sayı için kanıt yok.

**5. İK birebir.**
Lehte: SAP'de özel not yalnız yazana görünür; eski yöneticinin geçmişi yeni yöneticiden gizlenebilir [K39]. Oracle'da yönetici, yalnız adı yazılıysa görür [K13].
Aleyhte: Oracle'da ek yetkili yönetici ve İK geniş erişime sahip [K13]; mutlak gizlilik beklenmemeli.
Gerekçe: Gizlilik olmadan görüşmenin varlığı bile görünür.

**6. Tek toplantıda gizlilik.**
Lehte: Unutma ve gelişigüzel gizleme riski azalır; gizlilik kuralı tek yerden yönetilir.
Aleyhte: Outlook [K20], Google [K28], Odoo [K26] ve Frappe [K40] tek kayıtta izin veriyor. Genel türde yapılan bir satın alma ya da disiplin görüşmesi için sahte "gizli tür" açılmaya başlanır.
Gerekçe: Pakette toplantıda da gizlilik alanı zaten planlı (R1-D5). S15 bitince yalnız **oluştururken** işaretlenebilen kutu 3–5 saattir.

**7. Hatırlatma.**
Lehte: Microsoft örneğinde 15 dakika var [K2]. Oracle'da süre seçiliyor [K11].
Aleyhte: Varsayılan "1 gün önce e-posta" hiçbir üründe **bulunamadı**. Frappe sabah tek özet gönderiyor [K7]. Google'da bildirim tamamen kişiseldir [K41].
Gerekçe: Günde altı toplantısı olan kişi altı e-posta alır. Tek özet aynı işi görür. Arka plan işleri açılana dek takvim dosyasındaki 15 dakika uyarısı yeter.

**8. Tutanakta yalnız bağlantı.**
Lehte: Google Meet notları bağlantıyla gönderir [K42]. Teams özetine kuruluş içindeki davetliler bağlantıyla ulaşır [K43].
Aleyhte: Google e-postasında kısa özet ve sonraki adımlar da var [K42]; Teams isteğe bağlı olarak özeti postayla paylaştırır [K43]. Yalnız bağlantı daha az okunabilir.
Gerekçe: Karar postada dolaşmasın. Kişinin üstüne iş düştüyse postada "size 2 iş atandı" sayısı yazılabilir.

**9. Çevrimiçi bağlantı.** Lehte: Odoo'da adres yapıştırılabiliyor [K8]. Aleyhte: Odoo, Outlook ve Frappe bağlantı da üretebiliyor [K3, K8, K40]. Ayrı ajan inceliyor.

**10. Dış katılımcı.**
Lehte: Kalite rehberi katılımcı kaydını "yararlı yardım" sayıyor, şart değil [K44].
Aleyhte: Oracle dış kişiye davet gönderir [K11]; Teams özetini dış kişiye postayla paylaşabilir [K43]. Bizde denetçi haberi elle alır.
Gerekçe: Ad ve kurum, "kim vardı" sorusuna yeter.

**11. Yoklama.**
Lehte: Rehbere göre tek başına imza listesi uygunluk kanıtı değildir ve özel katılımcı şartı yoktur [K44]. Her türde zorunluluk gereksiz yük olur.
Aleyhte: Unutulan işaret eksik kayda yol açar; kalite türlerinde varsayılan açık olmalı.
Sınır: Standardın kendisi okunmadı; kaynak bir danışmanlık sayfasıdır. 2026 baskısı farklı olabilir. Şirketin kalite sorumlusu doğrulamalı.

**12. Tür değişince koruma.**
Lehte: Frappe'de "yalnız boşsa doldur" alan ayarı var [Ö, K45]. Doğrudan toplantı ürünü örneği **bulunamadı**.
Aleyhte: Eski türden kalan gündem fark edilmeyebilir. Bu yüzden türün önerisi küçük bir bağlantıyla sunulmalı.

**13. Başlamamış toplantının tutanağı.**
Lehte: Yayım, toplantıyı "Tamamlandı" yapar, yoklamayı katılımcıya yazar ve zaman kaydına haber verir (`PA/Meetings/Handlers/CommandHandlers/MinutesCommandHandlers.cs:211-307`). Bugün başlangıç kontrolü yok. Yarınki toplantı yanlışlıkla kapanır ve artık değiştirilemez.
Aleyhte: Toplantı erkene alınıp yapılmış olabilir. Çözüm: önce saat düzeltilir. Taslak yazmak serbest kalır; Diligent gibi araçlar taslağı gündemden önceden hazırlar [Ö, K46].
Gerekçe: Kontrol sunucuda olmalı: 1–2 saat. Prototipteki pencere yalnız uyarı veriyor (`toplanti.govde.html:416`).

## 6. Önceki 46 maddede olmayan eksikler

| Sıra | Eksik | Örnek | Öneri | Ne zaman | Saat |
|---|---|---|---|---|---|
| 1 | **İptal ya da ertelenen toplantı aynı bilgilerle yeniden açılamıyor.** Sistem eskisini bulup "kaydedildi" diyor, davet gitmiyor | Pazartesi 10:00 toplantısı iptal edilir. Vazgeçilir, aynısı açılır. İptal edilmiş eski kayıt döner. Cuma'ya alınan toplantının eski saatine yenisi açılınca da Cuma'daki kayıt döner | Tekrar koruması yalnız çift tıklamayı yakalasın; iptal ve saat değişikliği anahtarı serbest bıraksın | **Ocak** | 2–3 |
| 2 | **Okuma yetkisi, değiştirme yetkisi gibi kullanılıyor** | "Hepsini gör" verilen denetçi, düzenleme izniyle müdürün toplantısını iptal eder | Ayrı yönetme yetkisi; S28 içinde | **Ocak** | 1–3 |
| 3 | **Outlook'tan saat önerme yan kapısı** (§3.3) | Davetli Outlook'ta "yeni saat öner"e basar; sistem bilmez | Takvim dosyasına kapatma satırı; önce dene | **Ocak** | 0,5–1 |
| 4 | **Yer değişince iki yerde iki yanıt** | Oda değişir; Outlook yeniden sorar, sistem "Kabul" gösterir | Karar 2 ile aynı kural | **Ocak** | 1 |
| 5 | **"Yapılmadı" sonucu yok** | Kimse gelmez. Toplantı ay sonunda hâlâ "Planlandı" görünür; tek çıkış iptaldir ve herkese iptal haberi gider | "Yapılmadı" + kısa neden; haber gitmez | Hemen sonra | 3–5 |
| 6 | **Çağrılmadan gelen kişi yoklamaya yazılamıyor** | Toplantıya uğrayan üretim şefi listede yok (`MinutesCommandHandlers.cs:140-143`) | Tutanakta "gelen kişi ekle"; davet gitmez | Hemen sonra | 2–4 |
| 7 | **Ayrılan düzenleyenin toplantıları sahipsiz** | İşten ayrılanın sekiz toplantısı ve serisi durur; kimse uyarılmaz | Yetkili ekranında "düzenleyeni pasif" süzgeci ve toplu devir | Hemen sonra | 4–6 |
| 8 | **Bitmiş toplantıya yanıt verilebiliyor** | Salı bitmiş toplantıya çarşamba "Katılacak" denir (`MeetingCommandHandlers.cs:593-634`) | Bitişten sonra yanıt kapansın | Hemen sonra | 1 |
| 9 | **Gerçek başlangıç ve bitiş yok** | 60 dakikalık toplantı 100 dakika sürer; zaman kaydı 60 önerir (`TimeEntry/Adapters/MeetingGatewayAdapter.cs:37-43`) | Tutanakta isteğe bağlı gerçek saat | Sonra | 3–5 |
| 10 | **Toplantı kopyalama yok** | Aynı sekiz kişiyle bağımsız ikinci toplantı baştan girilir | "Kopyala": kişi, yer, gündem dolu; tarih boş | Sonra | 2–4 |
| 11 | **Birimi topluca çağırma yok** | 14 kişilik kalite ekibi tek tek seçilir | Birim seç, kişiler listeye açılsın, çıkarılabilsin | Sonra | 4–6 |
| 12 | **Tutanağa "itirazım var" yolu yok** | Katılımcı kararın yanlış yazıldığını görür, yalnız telefon eder | Düzenleyene düzeltme isteği notu. Kurul onayı bir sonraki toplantıda yapılır [K47] | Sonra | 4–6 |

1 numaranın dayanağı: anahtar düzenleyen, tür, başlangıç, bitiş ve başlıktan üretilir (`MeetingIdempotencyKeyResolver.cs:9-22`). Arama iptal durumuna bakmaz (`MeetingRepositories.cs:150-164`). Anahtar güncellemede yenilenmez (`MeetingCommandHandlers.cs:263-268`). Eski kayıt bulunursa davet gönderilmez (`:151-200`). Ekranda denenmedi.

## 7. Sorulmadan bulunan durumlar

| Aşama | Durum | Örnek | Öneri | Ne zaman |
|---|---|---|---|---|
| İsteme | Kendi saatiniz de dolu | Ayşe, kendi planlı işinin üstüne toplantı koyar | Düzenleyenin satırı da listede görünsün | Hemen sonra |
| İsteme | Kişi tatil ülkesinde | Yurt dışı birimde o gün resmî tatildir | Kişinin birim takvimi kullanılsın; veri var | Hemen sonra |
| İsteme | Uygun ortak saat yok | 12 kişi, 10 günde boş saat çıkmaz | "En az çakışan saat: 2 kişi dolu" önerisi | Hemen sonra |
| İsteme | Durum bakıldıktan sonra değişti | Selin 10:00'da uygundu, kaydederken doldu | Kaydederken bir kez daha bak, yalnız uyar | Hemen sonra |
| İsteme | Takvim merakı | Biri, müdürün gününü adım adım tarar | Yalnız seçilen kişiler ve 10 iş günü | Hemen sonra |
| İsteme | Gün aşan toplantı | 23:00–01:00 vardiya toplantısı | İki güne de dolu say | Hemen sonra |
| Yanıt | Vekil yanıt verir | Asistan, müdür adına kabul eder | Vekil yetkisi ve "adına" kaydı. Outlook'ta vekil var [K48] | Sonra |
| Yanıt | Hiç yanıt yok | Sekiz kişinin beşi susar | Yanıtsızlara tek hatırlatma düğmesi | Hemen sonra |
| Yanıt | Kabul ettikten sonra izin alır | Can kabul eder, izni sonra onaylanır | Düzenleyene "Can o gün müsait değil" | İzin modülü gelince |
| Yanıt | Kilit kişi reddeder | Karar verecek müdür gelmez, toplantı boşa yapılır | Reddi düzenleyene hemen haber ver | Hemen sonra |
| Değişiklik | Aynı gün iki değişiklik | Saat 14, 15, sonra 16 olur; üç posta | Son saat vurgulu; gönderimden önce "8 kişiye gidecek" | Hemen sonra |
| Değişiklik | Eski yanıt yeni saate denk gelir | Kişi eski postadaki kabul düğmesine basar | Yanıt hangi saate verildiğini taşısın; eskiyse yeniden sorsun | Sonra |
| Değişiklik | Görev planı toplantının altında kalır | Toplantı, Murat'ın planlı işinin saatine alınır | Kişiye "planınızla çakışıyor" uyarısı; veri var | Hemen sonra |
| Vekâlet | Düzenleyen o gün hasta | Toplantı 09:00'da, kimse iptal edemez | Yönetme yetkilisi iptal eder; vekil düzenleyen sonra | Ocak / sonra |
| Vekâlet | Yerine başkası gelir | Can, yerine Elif'i yollar | "Yerime şu kişi" isteği; düzenleyen ekler | Sonra |
| Geç kalma | 15 dakika geç gelir | Kerem ilk kararda yoktur | Yoklamada kısa not alanı; ayrı durum açma | Sonra |
| Uzama | Sonraki toplantı kayar | 10:00–11:00 toplantısı 11:30'da biter | Bitişi uzatınca çakışanı göster | Sonra |
| Erken bitiş | Kalan saat dolu görünür | 60 dakikalık toplantı 20 dakikada biter | "Şimdi bitir" düğmesi | Sonra |
| Gelmeme | Gelmeyene iş verildi | Kerem yoktu, üç iş üstüne yazıldı | İş haberinde toplantı ve karar bağlantısı | Hemen sonra |
| Ayrılan çalışan | Katılımcı pasif oldu | Listede kalır, yoklama "eksik" der | Pasif kişi işaretlensin, yoklamayı kilitlemesin | Hemen sonra |
| Ayrılan çalışan | Açık işleri kalır | Karardan doğan iş sahipsiz | Raporda "sorumlusu pasif" süzgeci | Sonra |
| Oda | Aynı oda iki kez | İki toplantı da "Büyük salon" yazar | Önce aynı yer adı ve saatte uyarı; oda kaydı ileride | Sonra |
| Oda | Oda küçük | 6 kişilik odaya 14 kişi çağrılır | Oda kaydı gelince kapasite uyarısı | İleride |
| Tekrar | Tatile denk gelir | Pazartesi serisi bayrama düşer | Üretirken uyar; kendiliğinden kaydırma | Sonra |
| Tekrar | Henüz üretilmemiş tekrar görünmez | Şubat serisi yok sanılır, üstüne toplantı konur | Uygunlukta "tekrar henüz açılmadı" notu | Sonra |
| Tutanak | Hazırlayan ile düzenleyen farklı | Müdür düzenler, asistan yazar | Tutanak yazma izni ayrı kalsın; yazan görünsün | Ocak |
| Tutanak | İki kişi aynı anda yazar | Ayşe ile Can birlikte kaydeder | İkinciye yazdığını kaybettirmeyen uyarı | Hemen sonra |
| Tutanak | Gizli bir madde | Genel kurulda ücret konuşulur | Ayrı gizli toplantı; madde bazlı gizlilik yok | Karar 6 ile |
| İş takibi | İş toplantıdan önce bitmeliydi | Son tarih, sonraki toplantıdan sonra | "Sonraki toplantıdan önce" uyarısı | Sonra |
| İş takibi | Karar değişti, iş kaldı | Düzeltilen tutanakta karar silinir, görev sürer | Bağlı işi göster ve sor; kendiliğinden silme | Hemen sonra |
| İptal | Toplantı başlamışken iptal | 10:05'te iptal edilir, gelenler bekler | Uygulama içi anlık haber | Hemen sonra |
| İptal | Hazırlık işleri açık kalır | Sunum görevi yine de yapılır | İptalde bağlı açık işleri listele | Hemen sonra |
| İptal | Açık öneriler | Üç saat önerisi bekliyordur | İptalle birlikte kapanır | Öneriyle birlikte |

## 8. Önceki raporla (01) farklar

| Konu | 01 ne diyordu | Bu tarama |
|---|---|---|
| Kapsam | Kaynak listesinde Google Calendar, Odoo, takvim standartları, kurul araçları ve ISO yok | Eklendi. Karar 1, 2, 3 ve 6'nın kanıtı bu kaynaklarla değişti |
| Yanıtın sıfırlanması (#7) | "Belgede bulunamadı" | Bulundu: standart ve Microsoft örneği [K2, K35] |
| Yeni saat önerme (#34) | "İleride", tek satır; "belki" ile birlikte 8–12 saat | Ayrı iş ve hemen sonra. Outlook'un tekrar yasağı ve kapatma ayarı atlanmıştı. Outlook yan kapısı hiç yazılmamıştı |
| Kim değiştirir (karar 1) | "Tüm toplantılar yetkilisi" kabul edildi | Bunun okuma yetkisi olduğu atlanmış |
| Geçmiş tarih (karar 3) | "Davet gönderilmeden" | Sürmekte olan toplantı düşünülmemiş |
| Tek toplantıda gizlilik (karar 6) | Outlook ve Oracle'ın izin verdiği yazılmış, öneri yine "hayır" | Dört üründe var; "şimdilik" yerine tarihli bir sonraki adım olmalı |
| Hatırlatma (karar 7) | 1 gün önce e-posta | Dayanağı gösterilmemiş; okunan ürünlerde yok |
| Uygunluk (#18) | Yalnız uyarı, 6–10 + 4–6 saat | Görev blokları, saha ziyaretleri, dış takvim yanılgısı ve hazır çalışma saati servisi yazılmamış |
| SAP birebir (S3) | Sayfa boş gelmişti [A] | Eğitim sayfası okundu: özel not yalnız yazana, kapanınca kilitli kayıt [K39] |
| Teams özeti | Okunmamış | Erişim ve dış paylaşım kuralı okundu [K43] |
| Devir (#32) | Yeni kişi kabul edene dek geçmez | Doğru. Ek sınır: klasik Outlook desteklemiyor; ayrılan çalışan durumu sayfada yok [K49] |

01'in kod bulgularından yalnız bu raporda satırı verilenler yeniden okundu. 46 maddenin tamamı doğrulanmadı.

## 9. Ne zaman

**10 Ocak 2027'ye kesin**

1. 01'in ilk üç grubu: yazma güvenliği, davet/saat/yanıt hataları, devam toplantısı ve tutanak hataları.
2. Kısa form, oluştururken gündem, madde notu (01'deki sıra 4–6).
3. **Yeni:** aynı bilgilerle yeniden açma hatası; okuma ve yönetme yetkisinin ayrılması; başlamamış toplantıda yayım engeli; Outlook karşı önerisini kapatma; yer değişince yanıt uyumu. Toplam 5,5–10 saat.
4. "Genel toplantı" dahil 4–6 tür (veri işi).

**Yer açmak için Ocak'tan çıkarılacaklar:** raporda sorumlu sütunu (#38), bağlı görevde ayrıntı (#39), liste süzgeçleri (#40). Toplam 6–9 saat. İşi durdurmazlar. Böylece 01'in 76–119 saatlik tahmini aşağı yukarı aynı kalır. Yine sıkışırsa 01'in dediği gibi önce madde notu çıkar.

**Hemen sonra, bu sırayla**

1. Kişi başına uygunluk durumu (8–12)
2. Uygun saat bul (6–10)
3. Yeni saat önerme (10–16)
4. Ret notu ve düzenleyene ret haberi (3–5)
5. Tutanak yayım haberi (01: 4–6)
6. Hatırlatma; önce arka plan işleri açılmalı (01: 6–10)
7. #38, #39, #40 ve §6'daki 5–8
8. İK birebir istenirse gizlilik (S15), ardından tek toplantıda gizlilik (3–5)

**Gerek yok**

- Kademeye göre öneri ya da takvim kısıtı
- Önerinin kendiliğinden kabulü; herkese açık öneri ve oylama
- Görevi kesin dolu saymak; görev ya da toplantı başlığını göstermek
- Büyük takvim tablosu (ihtiyaç kanıtlanana dek)
- Uydurma öğle arası
- "Geç kaldı" için ayrı durum

**Şimdi değil:** Outlook ve Google dolu/boş bilgisini almak. Uygunluğu gerçekten güvenilir yapacak iş budur; bağlantı ajanının sonucuna bağlıdır.

**01'den fark, tek cümle:** Ocak listesine beş küçük doğruluk ve yetki işi girer, üç görünürlük işi çıkar; uygunluk ve saat önerme "sonra/ileride"den "hemen sonra"nın başına gelir.

## 10. Kanıtın zayıf olduğu yerler

- SAP'nin yardım sayfaları yine sınırlı okundu. "Bulunamadı", "yok" demek değildir. K10 "ziyaret" kaydını anlatır; başlığı randevuyu da kapsar.
- Önerileri diğer davetlilerin görüp görmediği Outlook ve Google belgelerinde yazmıyor.
- Outlook'un varsayılan dolu/boş ayarı uzman sitesinden; Microsoft sayfası bulunamadı.
- Hiyerarşi için doğrudan araştırma yok; sonuç, ürünlerde kısıt bulunmamasına dayanır.
- ISO 9001'in kendisi okunmadı.
- Karar 4, 7, 12 ve 13 için doğrudan ürün kanıtı zayıf ya da yok.
- Diligent bilgisi pazarlama ve blog sayfalarından.
- Outlook yan kapısı (§3.3) ve yeniden açma hatası (§6, 1) denenmeli.

## 11. Kaynaklar

Erişim: 2026-12-24 ve 2026-12-25.

- K1 [O] https://support.microsoft.com/en-us/outlook/calendar/propose-a-new-meeting-time-in-outlook — önerme, kabul, kapatma, tekrar sınırı
- K2 [O] https://learn.microsoft.com/en-us/graph/outlook-calendar-meeting-proposals — uçtan uca örnek; kabul sonrası yanıt durumu
- K3 [O] https://learn.microsoft.com/en-us/graph/api/resources/event?view=graph-rest-1.0 — öneri varsayılanı, çevrimiçi toplantı alanları
- K4 [Ö] https://techcommunity.microsoft.com/discussions/microsoftteams/decliningproposing-new-meeting-times-for-meetings-managed-via-teams-channel-cale/3592631
- K5 [O] https://support.google.com/a/users/answer/9283119?hl=en — önerme, inceleme, 200 kişi sınırı
- K6 [O] https://www.zoho.com/calendar/help/event-time-proposal.html
- K7 [O] https://raw.githubusercontent.com/frappe/frappe/develop/frappe/desk/doctype/event/event.py — yanıt, yetki, sabah özeti, geçmiş tarih
- K8 [O, son bölümü okunmadı] https://www.odoo.com/documentation/19.0/applications/productivity/calendar.html
- K9 [Ö; sayfa açıldı, içerik boş geldi] https://www.sap.com/products/crm/cx-ai-toolkit-smart-scheduling.html
- K10 [O] https://userapps.support.sap.com/sap/support/knowledge/en/3747857 — yeniden planlamayı sınırlama
- K11 [O] https://docs.oracle.com/en/cloud/saas/sales/fadsu/create-an-appointment.html
- K12 [O] https://docs.oracle.com/en/cloud/saas/human-resources/fauat/schedule-a-check-in-with-your-manager.html
- K13 [O] https://docs.oracle.com/en/cloud/saas/talent-management/faupm/check-in-documents.html — tarih değiştirme, görünürlük
- K14 [O, §3.2.7–3.2.8] https://www.rfc-editor.org/rfc/rfc5546.html — karşı öneri ve reddi
- K15 [O] https://www.microsoft.com/en-us/research/wp-content/uploads/2016/02/paper.doc — takvim kullanımı araştırması; eski çalışma
- K16 [Ö] https://msdn.microsoft.com/en-us/library/8fcaed94-cfc7-4881-83cd-36317969711d — karşı öneriyi kapatan takvim satırı
- K17 [O] https://support.microsoft.com/en-us/outlook/use-the-scheduling-assistant-and-room-finder-for-meetings-in-outlook
- K18 [Ö] https://support.microsoft.com/en-us/outlook/how-do-i-use-the-the-scheduling-assistant-to-find-meeting-times
- K19 [O, uzman sitesi] https://office365itpros.com/2021/09/21/allow-other-office365-users-see-calendar-availability/
- K20 [O] https://support.microsoft.com/office/make-an-appointment-or-meeting-private-dc3898f0-22f5-45c6-8cc8-b4d4db84111d
- K21 [O] https://learn.microsoft.com/en-us/graph/api/user-findmeetingtimes?view=graph-rest-1.0 — bilinmeyen durumun ağırlığı
- K22 [O] https://learn.microsoft.com/en-us/graph/api/calendar-getschedule?view=graph-rest-1.0 — durum türleri
- K23 [O] https://support.google.com/calendar/answer/6294878?hl=EN
- K24 [O] https://knowledge.workspace.google.com/admin/calendar/set-google-calendar-sharing-options
- K25 [O] https://docs.oracle.com/cd/E18727_01/doc.121/e13407/T87077T87089.htm — E-Business Suite, Fusion değil
- K26 [O] https://raw.githubusercontent.com/odoo/odoo/19.0/addons/calendar/models/calendar_event.py
- K27 [O] https://raw.githubusercontent.com/frappe/erpnext/develop/erpnext/crm/doctype/appointment/appointment.py
- K28 [O] https://support.google.com/calendar/answer/34580?hl=en — etkinlik ve görev görünürlüğü
- K29 [O] https://support.google.com/calendar/answer/9901136?hl=en — görevde boş/meşgul seçimi
- K30 [O] https://support.google.com/calendar/answer/11190973?hl=en — odak zamanı
- K31 [O] https://support.microsoft.com/topic/2146bc92-2d5c-407f-a619-2b2e372b2ca2
- K32 [O, topluluk yazısı] https://techcommunity.microsoft.com/discussions/planner/planner-tasks-blocking-my-outlook-calendar---how-to-change-to-%E2%80%9Cfree%E2%80%9D/4467804
- K33 [O] https://raw.githubusercontent.com/odoo/odoo/19.0/addons/calendar/models/res_partner.py
- K34 [O] https://support.microsoft.com/en-us/office/change-an-appointment-meeting-or-event-29b44f7a-8938-4b99-b98d-3efcf45f7613
- K35 [O, §3.2.8] https://www.rfc-editor.org/rfc/rfc6638.html — yeniden planlamada yanıtın sıfırlanması
- K36 [Ö, kullanıcı bildirimi] https://community.airtable.com/automations-8/update-gcal-event-when-record-changes-without-resetting-rsvp-s-27411
- K37 [O] https://raw.githubusercontent.com/odoo/odoo/19.0/addons/calendar/models/calendar_attendee.py
- K38 [O] https://raw.githubusercontent.com/frappe/erpnext/develop/erpnext/quality_management/doctype/quality_meeting/quality_meeting.json
- K39 [O] https://learning.sap.com/courses/sap-successfactors-performance-and-goals-academy/using-continuous-performance-management-to-increase-work-performance_f2cc6dae-28cb-4862-b2eb-9b496fed7139
- K40 [O] https://raw.githubusercontent.com/frappe/frappe/develop/frappe/desk/doctype/event/event.json
- K41 [O] https://support.google.com/calendar/answer/37242?hl=en
- K42 [O] https://support.google.com/meet/answer/14754931?hl=en
- K43 [O] https://support.microsoft.com/en-us/teams/meetings/recap-in-microsoft-teams
- K44 [O, danışmanlık sitesi] https://9001simplified.com/learn/iso-9001-management-review.php
- K45 [Ö; sayfa açılamadı, 404] https://docs.frappe.io/framework-git/doctypes/fields.md
- K46 [Ö, pazarlama sayfası] https://www.diligent.com/en-gb/features/boards/boards-minutes
- K47 [O, blog] https://www.diligent.com/gb/resources/blog/approval-of-minutes
- K48 [O] https://learn.microsoft.com/en-us/graph/outlook-get-shared-events-calendars — vekilin yanıtlaması
- K49 [O] https://support.microsoft.com/en-us/outlook/calendar/change-the-meeting-organizer

**Bakılıp sonuç alınamayanlar**

- Oracle Unifier toplantı tutanağı [O] https://docs.oracle.com/cd/F50962_01/English/User_Guides/proj_controls/10281352.htm — tutanağı koordinatör yazar, proje müdürü inceler; saat önerme ve katılımcı kaydı yazmıyor.
- Oracle Aconex toplantı tutanağı: bulunamadı.
- SAP S/4 genel toplantı ya da tutanak ekranı: bulunamadı.
- Google'ın geçmiş etkinlikte davet göndermediği: arama özetinde var, açılan sayfada yok (https://support.google.com/calendar/answer/37161?hl=en).
