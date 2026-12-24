# MOD-0357 Toplantılar: eksik taraması ve rakip karşılaştırması (01)

Tarih: 2026-12-24 · Ölçülen sürüm: `e41ae110e` (dal `chore/ct/mg-ct-02`)
Alt ajan raporudur. Öneridir; sahip kararı ya da onay değildir.

## 1. Sonuç

Modülün iskeleti güçlü: tutanak sürümleri, karar kodları, karardan görev, devam zinciri ve açık aksiyon raporu bir arada. Okuduğum rakip belgelerinin hiçbirinde bu zincirin tamamını tek üründe görmedim.

Zayıf yer günlük kullanım. Birkaç temel akış bugün yanlış ya da yarım çalışıyor ve bunların bir kısmı hiçbir plan diliminde yok:

1. Sonradan eklenen katılımcıya davet postası gitmiyor.
2. Davet postasının gövdesinde saat UTC yazıyor. İstanbul'da 14:00 olan toplantı 11:00 görünür.
3. Devam toplantısı katılımcısız ve yersiz açılıyor.
4. Toplantı sayfasında "Kabul / Ret" düğmesi yok.
5. Yayımlanan tutanağın içeriği ekrandan düzeltilemiyor.

Önerim: 10 Ocak'a kadar yeni özellikten önce bu akışlar düzeltilsin. Üstüne yalnız yazma güvenliği (S28), oluştururken gündem (S25) ve gündem maddesine not/sonuç (S17) eklensin.

**Engel:** 27 Ekim 2026 ölçümüne göre canlıda toplantı türü sayısı 0. Tür zorunlu olduğu için bu durumda kimse toplantı açamaz (`docs/guides/operations/meetings-live-use-readiness.md`). Bugünkü canlı durum ölçülmedi.

## 2. Nasıl ölçüldü, sınırı ne

- **Yalnız kod okundu.** Servis, test, tarayıcı, canlı site çalıştırılmadı. "Bugün şöyle davranır" cümleleri koddan çıkarımdır; ekranda doğrulanmalıdır.
- Rakipler için yalnız resmî belge ve resmî kaynak kodu kullanıldı. **[O]** = sayfa açılıp okundu. **[A]** = yalnız arama özeti görüldü, sayfa açılmadı; daha zayıf kanıttır.
- "Bulunamadı", o üründe yok demek değildir; baktığım belgelerde görmedim demektir.
- Saatler kaba **tahmindir**: kod, test, 7 dil ve bağımsız inceleme dahil ajan saati. Sahibin onay bekleme süresi yoktur.

Kısaltmalar: `P` = `services/Diten.Platform/src/Diten.Platform.Application/Features/Meetings` · `CH` = `P/Handlers/CommandHandlers` · `V` = `frontend/Diten.Web/Views/Meetings` · `J` = `frontend/Diten.Web/wwwroot/assets/js/Meetings` · `Posta` = `services/Diten.Platform/src/Diten.Platform.Infrastructure/Services/MeetingInviteMailer.cs`

## 3. Eksikler

"Ocak" = 10 Ocak 2027'de · "Sonra" = hemen sonra · "İleride" = daha geç. Kaynak kodları (M1, O2…) §12'dedir.

### 3.1 Bugün yanlış ya da yarım çalışanlar

| # | Eksik | Durum | Kimde var | Kullanıcıya etkisi | Öneri ve gerekçe | Saat |
|---|---|---|---|---|---|---|
| 1 | **Sonradan eklenen katılımcıya davet postası ve takvim dosyası gitmiyor.** `CH/MeetingCommandHandlers.cs:429-503` posta servisini hiç çağırmıyor | Hata. Okuduğum dilimlerde planlı değil | Outlook güncellemeyi yalnız eklenen/çıkarılana ya da herkese gönderiyor (M1) | Toplantıya salı günü eklenen kişi yalnız Görev Merkezi'ne girerse haber alır, girmezse gelmez | **Ocak.** Davet modülün ana sözüdür | 3–5 |
| 2 | **Posta gövdesinde saat UTC ve dilim yazmıyor** (`Posta:300-309`) | Hata. Planlı değil | Outlook'ta saat dilimi alanı var (M5) | 14:00 toplantısı postada 11:00 yazar; ekteki takvim dosyası ise doğrudur, kişi iki farklı saat görür | **Ocak.** Yanlış saat, davet gitmemesinden kötüdür | 3–5 |
| 3 | **Devam toplantısı yalnız düzenleyenle açılıyor.** Pencerede katılımcı, yer, açıklama yok; sunucu da kaynaktan kopyalamıyor (`CH/MeetingFollowUpCommandHandlers.cs:81-90`) | Hata. Planlı değil | Unifier'da katılımcı satırında "Include in next meeting?" (O3) | Sekiz kişilik kurulun devamında sekiz kişi yeniden aranır; #1 yüzünden hiçbirine posta gitmez | **Ocak.** Zincirin en sık adımı | 4–6 |
| 4 | **Toplantı sayfasında Kabul/Ret yok, verilmiş yanıt ekrandan değişmiyor.** API değişikliğe izin veriyor | Eksik. Planlı değil | Outlook kabul/belirsiz/ret (M2, M6); Frappe Yes/No/Maybe (E2); Oracle kabul/ret (O4) | Kişi postadaki bağlantıya basar, sayfada yanıt düğmesi bulamaz | **Ocak.** API hazır, iş ekranda | 3–4 |
| 5 | **Yayımlanan tutanağın içeriği düzeltilemiyor.** "Düzeltme Yayımla" görünür ama alanlar kilitli kalır (`J/minutes-editor.js:89-93, 102, 138`) | Hata. Planlı değil. Ekranda doğrulanmalı | Teams notu sonradan düzenlenebilir (M7) | Yanlış yazılan karar yanlış kalır; aynı içerik yeni sürüm diye yayımlanır | **Ocak.** Kayıt güveni | 3–5 |
| 6 | **"Yayımla" kaydedilmemiş değişikliği almıyor**; taslak yoksa sessizce hiçbir şey yapmıyor (`J/minutes-editor.js:303-307`) | Hata. Planlı değil | Bulunamadı | Son yazılan karar yayımlanan tutanakta çıkmaz | **Ocak.** Sessiz veri kaybı | 1–2 |
| 7 | **Saat değişince eski "Kabul" duruyor** | Hata. Planlı değil | Outlook güncelleme gönderir (M4); yanıtın sıfırlanması belgede bulunamadı | Pazartesiye evet diyen, cumaya alınan toplantıda da "Kabul" görünür | **Ocak.** §9 karar 2 | 2–3 |
| 8 | **İptal nedeni postada yok**; neden zorunlu ama yalnız sayfada görünür | Eksik. Planlı değil | Outlook iptalde mesaj eklenir (M4, M5) | "Toplantı iptal" gelir, neden iptal bilinmez | **Ocak** | 1–2 |
| 9 | **Başlık değişince haber gitmiyor**; yalnız saat ve yer değişikliği posta üretir | Eksik. Planlı değil | Outlook "Send Update" (M4) | Takvimde eski başlık kalır | **Sonra** | 1–2 |
| 10 | **Davet edilemeyen kişi sessizce atlanıyor** (`CH/MeetingCommandHandlers.cs`, oluşturma). Postası ulaşmayan kişi ise ayrıntı sayfasında rozetle gösteriliyor | Hata. Planlı değil | Bulunamadı | On kişi seçilir, sekizi eklenir, düzenleyen bilmez | **Ocak** | 2–3 |
| 11 | **Düzenle/İptal/Devret düğmeleri yetkisize de görünüyor** | Eksik. Sunucu tarafı S28, ekran tarafı planlı değil | Frappe'de katılımcı yalnız okur (E3) | Katılımcı "İptal"e basar, hata alır | **Ocak**, S28 ile | 2–3 |
| 12 | **Yazma izni olan kişi, katılmadığı toplantıyı değiştirebiliyor** | Planlı: **S28** (4 prompt), kod yok | Frappe'de yazma sahiplik ya da ayrı yetki ister (E3) | Numarayı bilen kendini ekleyip toplantıyı okuyabilir | **Ocak**, ilk iş. Güvenlik açığı | 16–24 |

### 3.2 Temel olup hiç olmayanlar ya da planlı olanlar

| # | Eksik | Durum | Kimde var | Kullanıcıya etkisi | Öneri ve gerekçe | Saat |
|---|---|---|---|---|---|---|
| 13 | **Oluştururken gündem yok**; şablon ancak kayıttan sonra tarayıcı sayfayı açınca yazılıyor | Planlı: **S25** | Teams (M7); ERPNext gündem tablosu (E4) | Davet gündemsiz gider; seri ve Görev Merkezi toplantıları şablonsuz kalır | **Ocak** | 8–12 |
| 14 | **Gündem maddesi düzenlenemiyor, sıralanamıyor.** API var, ekran yok | Yarım; ekran planı bulunamadı | ERPNext sıralı gündem (E1) | Yazım hatasını düzeltmek için madde silinip yeniden eklenir | **Ocak**, S25 ile | 2–4 |
| 15 | **Tutanakta madde notu ve sonucu yok**; yalnız karar yazılıyor | Planlı: **S17** | Unifier satır (O1); ERPNext tutanak satırı (E4); Teams (M7) | "Bütçe konuşuldu, karar çıkmadı" yazacak yer yok | **Ocak**. Tutanak onsuz eksik | 8–12 |
| 16 | **Tutanak kimseye gönderilmiyor, PDF yok** | R1 kapsamı dışı bırakılmış | Unifier son adımda katılımcılara kopya (O2) | Katılımcı kendi bakmazsa kararı öğrenmez | Haber postası **Sonra**; PDF **İleride** | 4–6; PDF 8–12 |
| 17 | **Hatırlatma yok** | Katılımcı için hiç yok. S26 yalnız düzenleyene, açık hazırlık için | Outlook varsayılan 15 dk (M5); Frappe sabah postası (E2); Oracle (O4); SAP mobil 15/60 dk (S2) | Üç hafta önce kabul eden kişi unutur | **Sonra.** Arka plan işleri canlıda büyük olasılıkla kapalı (BL-536); o açılmadan çalışmaz. O zamana dek takvim dosyasına alarm eklemek ucuz çözüm: 1–2 saat, **Ocak** | 6–10 |
| 18 | **Davet ederken meşgul / izinli / başka toplantısı var uyarısı yok** | Planlı: Dalga 8, yalnız uyarı (§5.7) | Outlook Scheduling Assistant (M3) | İzinli müdür toplantıya çağrılır, gün gelince anlaşılır | "Başka toplantısı var" **Sonra**; izin uyarısı İzin modülü gelince | 6–10 + 4–6 |
| 19 | **Bitiş kendiliğinden dolmuyor, süre seçimi yok** | Planlı: **S22** (S22-1), yalnız türün varsayılan süresinden; formda süre seçimi planlı değil | Outlook toplantıyı otomatik kısaltır (M1) | Her toplantıda iki tarih-saat girilir | **Ocak.** Kısa formun şartı | 1–2 |
| 20 | **Geçmiş tarih sessizce kabul ediliyor** | Hiç yok | Frappe geçmişi engellemiyor (E3); diğerlerinde bulunamadı | Yanlış ay seçilir; davet kartı da görünmez, çünkü geçmiş toplantı listelenmez | **Ocak**, engel değil uyarı | 1–2 |
| 21 | **Zorunlu / isteğe bağlı katılımcı** | Planlı: **S27** | Outlook (M1), Dynamics (M8), SAP (S1) | Bilgi için çağrılan da gelmeyince eksik sayılır | **Sonra** | 8–12 |
| 22 | **Maddeyi sunan ve süresi** | Planlı: **S27** | Okuduğum belgelerde alan olarak bulunamadı | 60 dakikaya 95 dakikalık gündem sığdırılır | **Sonra** | #21 içinde |
| 23 | **Gizli toplantı** | Planlı: **S15**, yalnız tür düzeyinde | Outlook toplantı bazında (M9); Frappe Private/Public (E2); Oracle Private (O5) | "Tüm toplantıları gör" izni olan, İK görüşmesini de görür | İK birebir görüşmeleri başlayacaksa **Ocak**, yoksa **Sonra** | 16–24 |
| 24 | **Hazırlık işleri** oluştururken | Planlı: **S26** | Teams notunda görev (M7) | Hazırlık, toplantı açıldıktan sonra tek tek girilir | **Sonra**. Bugün ayrıntı sayfasından görev açılabiliyor | 8–12 |
| 25 | **Oluştururken tekrar** | Planlı: **S23**, S21 (günlük) | Outlook (M1), Frappe (E2), SAP (S2), Oracle (O5) | Haftalık toplantı için ayrı ekrana ve ayrı yetkiye gidilir | **Sonra**. Arka plan işi şart | 10–14 |
| 26 | **"Yalnız bu / bundan sonrakiler / tümü"** | Hiç yok. Seri değişikliği yalnız gelecekte üretileceklere işler; seriyi silmek açılmış toplantıları iptal etmez | Outlook üç seçenek (M5); Teams tek/seri (M7) | Seri salıdan çarşambaya alınır, takvimdeki dört toplantı salıda kalır | **Sonra**, #25 ile birlikte tasarlanmalı | 12–18 |
| 27 | **Toplantı kendi serisini göstermiyor** | Hiç yok; toplantıda seri bilgisi saklanmıyor | Teams "View series" (M7) | Kullanıcı bunun tekrarlayan olduğunu bilmez | **Sonra**, #26'nın ön şartı | 3–4 |
| 28 | **Çevrimiçi bağlantı ayrı alan değil**; "Yer"e yazılıyor, tıklanmıyor | Yarım | Outlook/Teams düğmesi (M1), Dynamics (M8), Frappe Meet (E2), Oracle Teams/Zoom (O4) | Bağlantı kopyalanıp tarayıcıya yapıştırılır; hem oda hem bağlantı yazılamaz | Ayrı alan + "Katıl" düğmesi **Ocak**; otomatik bağlantı üretme **İleride** | 3–5; tümleşme 30+ |
| 29 | **Dış katılımcı** | R1 kapsamı dışı | Frappe e-posta ile katılımcı (E5); SAP kişi/çalışan (S1); Oracle kişi (O4) | Denetçi ya da tedarikçi listede ve yoklamada olamaz | **İleride**; kişisel veri kararı ister. Ara çözüm: tutanakta serbest "Dış katılımcılar" satırı, 2–3 saat | 14–20 |
| 30 | **Ek dosya** | Dosya saklama işini bekliyor | Outlook (M1), Unifier (O1), Oracle (O4), SAP (S1) | Sunum ayrı postayla gönderilir | **Sonra**; ortak dosya saklama hazır sayılıyor, doğrulanmalı | 8–12 |
| 31 | **Vekil düzenleyen** | API başka düzenleyeni kabul ediyor, ekran her zaman boş gönderiyor (`J/form.js`) | Outlook vekil "adına" açar (M10) | Asistan toplantıyı kendi adına açar, sonra devreder | **Sonra** | 4–6 |
| 32 | **Devir sessiz ve onaysız.** Eski düzenleyen ile katılımcılar haber almaz, önceki düzenleyen hiçbir yerde görünmez | Yarım. S27-8 yeni düzenleyeni katılımcı yapar | Outlook: yeni kişi kabul edene dek geçmez (M11) | Kime soracağını bilen kalmaz | Görünürlük ve haber **Sonra**; kabul adımı önermiyorum, işten ayrılan kişide devri kilitler | 2–3 |
| 33 | **Düzenleyen yanıttan haber almıyor**; Outlook'tan verilen yanıt sisteme dönmüyor | Hiç yok | Outlook yanıtları izler (M1) | Outlook'ta "Kabul" diyen, sistemde "Bekliyor" kalır | Ret için uygulama içi haber **Sonra**; posta yanıtını içeri alma **İleride** | 2–3; 20+ |
| 34 | **"Belki", ret notu, yeni saat önerme** | Hiç yok | Outlook (M6), Frappe "Maybe" (E2) | Emin olmayan yanıt vermez, "Bekliyor" kalır | Ret notu **Sonra**; diğerleri **İleride** | 2–3; 8–12 |
| 35 | **Etkisiz ayarlar**: Kalite Kaydı, E-İmza Gerektirir, Katılım Zorunlu işaretlenir, hiçbir şey olmaz | Planlı: **S14**, S16, S18 | Uygulanamaz | Kalite sorumlusu tutanağın imzalandığını sanır | S14 **Ocak**; S16, S18 **Sonra** | 3–5 |
| 36 | **Ekran saatleri tutarsız**: liste tarayıcı saatini, takvim kiracı saatini kullanıyor. Seri saati UTC'de hesaplanıyor | Hiç yok | Outlook (M5) | Yurt dışındaki kullanıcı aynı toplantıyı iki saatte görür; yaz saati uygulayan ülkede seri bir saat kayar | **Sonra**. Türkiye içi kullanım etkilenmez | 5–8 |

### 3.3 Liste, ayrıntı, rapor ve tür ekranı

| # | Eksik | Durum | Kimde var | Etki | Öneri ve gerekçe | Saat |
|---|---|---|---|---|---|---|
| 37 | Yoklama sonucu ayrıntı sayfasında yok | Saklanıyor, görünmüyor | Teams yoklama raporu (M12) | Kim gelmişti sorusu için tutanak açılır | **Ocak**; veri hazır | 1 |
| 38 | Raporda aksiyon sorumlusu ve kararı veren yok | Sunucu gönderiyor, ekran çizmiyor | Bulunamadı | "8 geciken iş" görünür, kimde olduğu görünmez | **Ocak**, S28'in maske kuralıyla birlikte | 1–2 |
| 39 | Bağlı görevde sorumlu, tarih, durum yok | Yalnız başlık | Unifier bekleyen/tamamlanan/iptal (O1) | İş bitti mi diye her görev açılır | **Ocak**; görev okuma yetkisi uygulanarak | 2–3 |
| 40 | Listede durum süzgeci, yer, "yanıtım", tutanak durumu yok | Hiç yok | Bulunamadı | Tutanağı yazılmamış toplantılar bulunamaz | Durum süzgeci ve tutanak durumu **Ocak** | 3–4 |
| 41 | Yalnız düzenleme izni olan, katılımcı arayamıyor (arama oluşturma izni istiyor) | Hata | Uygulanamaz | Katılımcı ekle penceresi boş kalır | **Ocak** | 1 |
| 42 | Eski tutanak sürümünün içeriği açılmıyor | Yarım | Bulunamadı | Düzeltmede neyin değiştiği görülmez | **Sonra** | 2–4 |
| 43 | Raporda yayımlanmamış tutanak ve iptal sayısı yok | Hiç yok | Bulunamadı | Yönetici eksik tutanağı fark etmez | **Sonra** | 2–3 |
| 44 | Tür pasife alınamıyor, açıklaması yok; ana/alt tür yok | Ana/alt tür planlı: **S19, S20**. Pasif bulunamadı | Bulunamadı | Kullanılmayan tür seçimde kalır | **Sonra** | 2–3 (+16–24) |
| 45 | Takvimden toplantı açılamıyor, sürükleyip ertelenemiyor | Hiç yok | Outlook takvimden toplantı (M1) | Boş saate tıklamak çalışmaz | Boş saate tıkla-aç **Sonra** | 2–4 |
| 46 | Dil: "Düzenleyen" / "Organizatör" karışık; "aktif bir tenant kullanıcısı", "kadans", "Bu dilimde" geçiyor | Hata | Uygulanamaz | Kullanıcı anlamaz | **Ocak**, 7 dilde | 1–2 |

## 4. Alan zinciri

⚠A = girilip (ya da saklanıp) görünmüyor. ⚠B = görünüp ya da API'de olup ekrandan girilemiyor. ⚠C = girilip etkisiz.

### Toplantı

| Alan | Nerede giriliyor | Nerede saklanıyor | Nerede görünüyor | İşaret |
|---|---|---|---|---|
| Başlık | Oluştur, düzenle, devam penceresi | `Meeting.Title` | Liste, takvim, ayrıntı, posta, rapor | |
| Toplantı türü | Oluştur, düzenle, devam | `MeetingTypeId` | Liste, ayrıntı, posta | |
| Başlangıç, bitiş | Oluştur, düzenle, devam | `StartAt`, `EndAt` | Her yerde | Postada UTC (#2) |
| Yer | Oluştur, düzenle, seri. **Devam penceresinde yok** | `Location` | Ayrıntı, posta, takvim dosyası; listede yok | Uzunluk sınırı yalnız tarayıcıda |
| Açıklama | Oluştur, düzenle. Devam ve seride yok | `Description` | Yalnız ayrıntı | Posta ve takvim dosyasında yok |
| Düzenleyen | Oluştururken girilemez; seride ve devirde seçilir | `OrganizerUserId` | Liste, ayrıntı, posta | ⚠B |
| Önceki düzenleyen | Devirde otomatik | `PreviousOrganizerUserId` | Hiçbir yerde | ⚠A |
| Katılımcılar | Oluştur, ayrıntı, seri. Devam penceresinde yok | `MeetingAttendee.UserId` | Ayrıntı, tutanak | Liste yalnız "ben katılımcı mıyım" gösterir |
| Yanıt | Görev Merkezi kartı, takvim sol paneli | `InvitationResponse` | Ayrıntı, rapor oranı | Ayrıntıda görünür, orada girilemez ⚠B |
| Posta ulaşmadı | Otomatik | `MailUndeliveredAt` | Ayrıntıda rozet | |
| Yoklama | Tutanak | `AttendanceStatus` (yayımda) | Tutanak, rapor | Ayrıntıda yok ⚠A |
| Devamı olduğu toplantı | Oluştur (sonradan değişmez), devam penceresi | `FollowUpOfMeetingId` | Ayrıntı | Oluşturdan seçilirse açık işler taşınmaz; yalnız devam penceresi taşır |
| İptal nedeni | İptal penceresi | `CancellationReason` | Ayrıntı | Postada yok ⚠A |
| Durum | Otomatik | `Lifecycle` | Liste, ayrıntı | Süzgeç yok |
| Seri bağı, gizlilik, çevrimiçi bağlantı, hatırlatma, ek, kayıt kodu | Yok | Yok | Yok | Hiç yok |

Ortak kural görünen kayıt kodunu istiyor (RCS-001). Toplantıda kod alanı görmedim; kuralın bu eski kayda uygulanıp uygulanmayacağı Control Tower'a sorulmalı.

### Gündem, tutanak, karar, aksiyon

| Alan | Nerede giriliyor | Nerede saklanıyor | Nerede görünüyor | İşaret |
|---|---|---|---|---|
| Gündem metni | Ayrıntıda ekle/sil | `AgendaItem.Text` | Ayrıntı | Düzenleme ekranı yok ⚠B |
| Gündem sırası | Yok (API'de var) | `SortOrder` | Ayrıntıda sıra | ⚠B |
| Önceki toplantıdan taşınan | Devamda otomatik | `CarriedFromMeetingId`, `RecordLinkId` | Ayrıntı | |
| Gündem, tutanak ekranında | – | – | Yok | Tutanak gündeme bakmadan yazılıyor |
| Karar metni, karar veren | Tutanak | `Decisions[]` | Tutanak, rapor | Karar veren raporda yok ⚠A |
| Düzeltme nedeni | Düzeltme penceresi | `CorrectionReason` | Sürüm geçmişi | İçerik düzeltilemiyor (#5) |
| Aksiyon: başlık, sorumlu, tarih | Ayrıntı ve karar satırı penceresi | Görev kaydı + bağ | Bağlı Görevler, rapor | Bağlı Görevler'de yalnız başlık; raporda sorumlu yok ⚠A |

### Seri ve tür

| Alan | Nerede giriliyor | Nerede saklanıyor | Nerede görünüyor | İşaret |
|---|---|---|---|---|
| Ad, tür, sıklık | Seri formu | `MeetingSeries` | Seri listesi | Günlük yok |
| Aralık, düzenleyen, bitiş | Seri formu | `Interval`, `OrganizerUserId`, `EndsAt` | Yalnız formda | Listede yok ⚠A |
| Hazırlık süresi (gün) | Seri formu | `LeadTimeDays` | Form | Adı yanıltıcı: toplantının kaç gün önce açılacağıdır |
| Gündem şablonu | Tür formu | `AgendaTemplate` | Tür formu; yalnız formdan açılan toplantıda | Seri ve Görev Merkezi'nde uygulanmıyor |
| Varsayılan aksiyon görev türü | Tür formu | `DefaultActionTaskTypeId` | Tür formu | Görev penceresinde kullanıcıya söylenmiyor |
| Kalite Kaydı, E-İmza Gerektirir, Katılım Zorunlu | Tür formu | Üç ayrı alan | Tür listesi | ⚠C |

## 5. Ekran ekran karşılaştırma

| Ekran | Bizde | Rakipte öne çıkan | Sonuç |
|---|---|---|---|
| Oluşturma | 6 alan + katılımcı + devamı | Outlook: tek form, süre, tekrar, oda, bağlantı (M1) | Biz daha dar; en kısa yol da bizde daha uzun (iki tarih-saat) |
| Düzenle, ertele, iptal | Tek form; iptal nedeni zorunlu | Outlook: iptalde mesaj, kime haber gideceği (M1, M4) | Nedeni zorunlu tutmamız iyi, iletmememiz kötü |
| Liste, takvim | Liste + ay/hafta/gün | Outlook takvimi | Takvim salt okunur; durum süzgeci yok |
| Ayrıntı | Gündem, görev, katılımcı, zincir | Teams: not ve görev bir arada (M7) | Yapı iyi; yanıt ve yetki eksik |
| Davet ve yanıt | Posta + takvim dosyası + kart | Outlook: belirsiz, not, saat önerme (M6) | Temel sağlam; #1, #2, #4 düzelmeli |
| Tekrar | Ayrı ekran ve yetki | Outlook üç seçenek (M5); Oracle E-Business'ta da aynı üçlü (O6) | En büyük yapısal açık |
| Gündem | Şablon, taşıma | ERPNext düz metin (E4); Unifier "standing agenda item" (O3) | Taşıma bizde güçlü; oluştururken yok |
| Hazırlık | Ayrıntıdan görev | Teams (M7) | S26 bizi öne geçirir |
| Katılım | Katıldı/Katılmadı/Mazeretli | Unifier "In Attendance?" (O3); Teams otomatik rapor (M12) | Yeterli |
| Tutanak | Sürümlü, yayımlı | ERPNext madde notu (E4); Unifier iş akışı (O1) | Sürümleme güçlü; not yok |
| Karar ve aksiyon | Karar kodu + görev bağı | Unifier satırdan otomatik iş (O1) | Biz önde; sorumlu görünmeli |
| Takip | Zincir + açık iş taşıma | Unifier (O1, O3) | Taşıma güçlü; katılımcı taşınmıyor |
| Tür, ayar | Şablon + etkisiz bayraklar | Bulunamadı | S14 ile dürüstleşmeli |
| Rapor | Oran, karar, açık/geciken iş | Teams yalnız yoklama (M12) | Biz önde; sorumlu sütunu eksik |

**SAP notu:** SAP'de genel amaçlı kurul toplantısı ve tutanak ekranı bulunamadı. Bulunan iki şey satış randevusu (S1, S2) ile yönetici–çalışan birebir görüşmesidir (S3); ikincisinde konu listesi, özel not ve kapanınca kilitlenen geçmiş var.

## 6. 10 Ocak için en küçük kullanışlı kapsam

Hedef cümle: *Kullanıcı bir dakikada toplantı açar, herkese doğru saatle haber gider, toplantıda not ve karar yazılır, işler sahibine düşer.*

| Sıra | İş | Saat |
|---|---|---|
| 1 | S28 yazma güvenliği + yetkisiz düğmeler (#11, #12) | 18–27 |
| 2 | Davet, saat ve yanıt: #1, #2, #4, #7, #8, #10, takvim alarmı | 15–24 |
| 3 | Devam toplantısı ve tutanak hataları: #3, #5, #6 | 8–13 |
| 4 | Kısa form: süre, çevrimiçi bağlantı, geçmiş tarih uyarısı (#19, #20, #28) | 5–9 |
| 5 | S25 gündem + düzenle/sırala (#13, #14) | 10–16 |
| 6 | S17 madde notu ve sonucu (#15) | 8–12 |
| 7 | S14 + küçük görünürlük işleri (#35, #37–#41, #46) | 12–18 |
| | **Toplam (tahmin)** | **76–119** |

Dört modül iki kod hattını paylaştığı için bu üst sınıra yakındır. Sıkışırsa önce 6, sonra 5 çıkar; 1–3 çıkmaz. S15, İK birebir görüşmeleri başlayacaksa eklenir (+16–24).

Kod dışı şartlar: en az birkaç toplantı türü girilmesi, pozisyonu olmayan kullanıcıların tamamlanması, posta ayarının canlıda denenmesi.

**Sıra notu:** sahip S28'i ilk sıraya aldı; öneri buna uyuyor. Hata düzeltmeleri hiçbir dilimde olmadığı için S28'in arkasına yeni bir dilim açılması gerekir. Dilim ekleme sahibin onayına bağlıdır.

## 7. Oluşturma formu: tek sayfa

**Öneri: tek sayfa kısa form + kapalı "Daha fazla" bölümleri. Adımlı form değil.**

Gerekçe: çoğu toplantı beş bilgiyle açılır; adımlı form herkese her seferinde fazladan tıklama yükler. Outlook da alanları tek formda veriyor (M1). Adımlı form, alanları birbirine bağlı uzun kayıtlar (ör. çalışan) için doğrudur.

- **Hep açık:** Başlık*, Tür* (tek tür varsa seçili), Tarih* + Başlangıç* + Süre (30/45/60/90/özel; bitiş yazılı görünür), Katılımcılar, Yer, Çevrimiçi bağlantı.
- **Kapalı, dolu olunca özeti görünür:** Gündem (*"4 madde, şablondan"*), Açıklama, Devamı olduğu toplantı. Sonraki sürümde: Tekrar, Hazırlık işleri, Ekler.
- **Altta:** "Kaydet ve davet gönder" + *"8 kişiye davet gidecek"*.

Tür zorunlu gündem ya da zorunlu katılım isterse ilgili bölüm kendiliğinden açılır. Form uzamaz, kural da kaçmaz.

## 8. Prototipte çizilecek ekranlar

(S) = 10 Ocak sonrası; çizilir ama "sonra" diye işaretlenir.

1. **Toplantılar – liste:** Başlık, tür, başlangıç, süre, düzenleyen, yanıtım, durum, tutanak durumu. Süzgeç: dönem, tür, düzenleyen, benim olduklarım, durum. Boş durum: "Önce toplantı türü gerekli".
2. **Toplantılar – takvim:** ay/hafta/gün; başlık, saat, yanıt rengi; bekleyen davetler paneli; (S) boş saate tıkla-aç.
3. **Yeni toplantı:** §7'deki alanlar. Uyarılar: geçmiş tarih, davet edilemeyen kişi, (S) "başka toplantısı var / izinli / meşgul". (S) Zorunlu/isteğe bağlı, tekrar, hazırlık işi (başlık, sorumlu, tarih), ek, adına açılan düzenleyen.
4. **Düzenle / ertele:** aynı alanlar; eski ve yeni saat yan yana; kime haber gideceği; yanıtların sıfırlanacağı bilgisi.
5. **İptal penceresi:** neden*, haber gidecek kişi sayısı, nedenin postada yazacağı bilgisi, bağlı açık işler.
6. **Toplantı ayrıntısı,** üç görünüm (düzenleyen, katılımcı, yalnız okuyan): başlık, tür, durum, tarih-saat ve dilimi, yer, "Katıl" düğmesi, düzenleyen, açıklama, iptal nedeni, önceki/sonraki toplantı; **yanıt çubuğu** (Kabul, Ret, yanıtı değiştir); gündem (ekle, düzenle, sırala, taşınan rozeti); katılımcılar (yanıt, yoklama, posta ulaşmadı); bağlı işler (başlık, sorumlu, tarih, durum); tutanak durumu.
7. **Düzenleyeni değiştir penceresi:** yeni düzenleyen*, not, kime haber gideceği.
8. **Tutanak:** yoklama; her gündem maddesinde not ve sonuç; kararlar (metin, karar veren, işe dönüştür); taslak/yayımlandı; kaydedilmemiş değişiklik uyarısı; **düzeltme kipi** (alanlar açık, neden*); sürüm geçmişi; ara çözüm olarak "Dış katılımcılar" satırı.
9. **İş oluştur penceresi:** başlık*, sorumlu*, son tarih, hangi karardan geldiği.
10. **Devam toplantısı penceresi:** başlık, tür, tarih, saat, süre, yer; katılımcılar (öncekiler seçili gelir); taşınacak açık işler (işaretli liste).
11. **Tekrar (S):** sıklık, aralık, haftanın günleri, bitiş; sonraki beş tarih; değişiklikte "Yalnız bu / Bundan sonrakiler / Tümü".
12. **Toplantı türleri – liste ve form:** ad, açıklama, gündem şablonu, varsayılan aksiyon görev türü, üç ayar ("henüz etkin değil" notuyla); (S) ana/alt tür, gizli, pasif.
13. **Rapor:** toplantı sayısı, katılım oranı, karar, açık ve geciken iş, (S) yayımlanmamış tutanak; karar tablosu (karar veren, tarih); iş tablosu (sorumlu, tarih, durum, geldiği toplantı).
14. **Postalar:** davet, değişiklik (eski → yeni saat), iptal (nedenle), katılımcıdan çıkarma, düzenleyen değişti; (S) hatırlatma, tutanak yayımlandı. Hepsinde yerel saat ve dilim adı.

## 9. Sahibin vereceği kararlar

| # | Karar | Önerim | Tersi seçilirse |
|---|---|---|---|
| 1 | Toplantıyı kim değiştirip iptal edebilir? Bugünkü plan (S28), düzenleme izni olan her katılımcıya da izin verir | Yalnız düzenleyen ve "tüm toplantılar" yetkilisi; katılımcı yalnız yanıt verir | Bir katılımcı, müdürün toplantısını iptal edebilir |
| 2 | Saat değişince verilen yanıtlar sıfırlansın mı? | Evet, yeniden sorulsun | Eski "Kabul"ler yeni saat için geçerliymiş gibi görünür |
| 3 | Geçmiş tarihli toplantı açılabilsin mi? | Evet, uyarıyla ve davet gönderilmeden; tutanağı sonradan girmek için | Yapılmış toplantı kayda geçirilemez |
| 4 | 10 Ocak için türler elle mi girilsin? Önceki karar "bekle" idi | 4–6 tür elle girilsin | Katalog yetişmezse 10 Ocak'ta kimse toplantı açamaz |
| 5 | İK birebir görüşmeleri 10 Ocak'ta başlayacak mı? | Gizlilik (S15) bitene dek başlamasın | Ya S15 öne alınır (+16–24 saat) ya da görüşme başlıklarını yetkili herkes görür |
| 6 | Tür gizli olmasa da tek bir toplantı "özel" yapılabilsin mi? | Şimdilik hayır, türden yönetilsin | Esneklik artar; neyin gizli olduğunu kişi belirler, unutma riski doğar |
| 7 | Hatırlatma ne zaman, nereden? | 1 gün önce posta, 15 dakika önce uygulama içi; kişi kapatabilsin | Hatırlatma yoksa unutma sürer; herkese zorunlu olursa posta yükü artar |
| 8 | Tutanak yayımlanınca katılımcılara haber gitsin mi? | Evet, yalnız bağlantı; içerik postaya yazılmasın | Kararlar okunmaz; içerik yazılırsa gizli bilgi postada dolaşır |
| 9 | Çevrimiçi bağlantı elle mi yapıştırılsın, sistem mi üretsin? | Şimdi elle; üretim ileride | Tümleşme 30+ saat ve dış hizmet izni ister, 10 Ocak'a yetişmez |
| 10 | Dış katılımcının ad ve e-postası saklansın mı? | Şimdilik yalnız tutanakta ad satırı | Kişisel veri saklama ve silme kuralı gerekir |

Yeniden sorulmayanlar: uyarı olur, engel olmaz (§5.7); tekrar yalnız seri yetkilisinde (Q9); hazırlık bitmese de toplantı yapılır (S26).

## 10. Teknik ad – ekran adı

| Teknik ad | Bugünkü ekran adı | Önerilen |
|---|---|---|
| Meeting | Toplantı | aynı |
| MeetingType | Toplantı Türü | aynı |
| OrganizerUserId | Düzenleyen / Organizatör (karışık) | Düzenleyen |
| MeetingAttendee | Katılımcı | aynı |
| InvitationResponse: Pending / Accepted / Declined | Davet yanıtı | Yanıt bekliyor / Katılacak / Katılmayacak |
| AttendanceStatus | Katıldı / Katılmadı / Mazeretli | aynı |
| Lifecycle: Scheduled / Cancelled / Completed | Durum | Planlandı / İptal / Tamamlandı |
| Location | Yer (bağlantı da buraya) | Yer + Çevrimiçi bağlantı |
| AgendaItem | Gündem | Gündem maddesi |
| MeetingMinutesVersion | Tutanak, Taslak / Yayımlandı vN | aynı |
| Decision | Karar | aynı |
| ActionReference, RecordLink | Bağlı Görevler, Aksiyon kaydı | Toplantıdan çıkan işler |
| FollowUpOfMeetingId | Devamı Olduğu Toplantı | Önceki toplantı |
| MeetingSeries | Toplantı Serileri | Tekrarlayan toplantılar |
| LeadTimeDays | Hazırlık süresi (gün) | Kaç gün önceden takvime konsun |
| ChainAsFollowUp | Devam toplantısı olarak zincirle | Açık işleri sonrakine taşı |
| IsQualityRecord / RequiresESignature / AttendanceMandatory | Kalite Kaydı / E-İmza Gerektirir / Katılım Zorunlu | aynı + "henüz etkin değil" |

## 11. Bağlayıcı kararlarla gerilim (yalnız not)

- §5.7 bazı işleri tür yüklemesinden **önce** istiyor; §6 kapsamı bunların tümünü 10 Ocak'a sığdırmıyor. Karar 4 bu yüzden soruldu.
- Gizlilik planı tür düzeyinde; Outlook ve Oracle tek toplantıda da izin veriyor. Plan korunması önerildi (karar 6).
- Tekrar yalnız seri yetkilisinde (Q9); rakiplerde herkeste. Öneri getirilmedi.
- §5.7 meşguliyette yalnız uyarı istiyor; #18 buna uyuyor. Gizli toplantı başkasına yalnız "meşgul" görünmeli (S15-9).

## 12. Kaynaklar

**Microsoft**
- M1 [O] https://support.microsoft.com/en-us/outlook/calendar/schedule-a-meeting-or-event-in-outlook
- M2 [O] https://support.microsoft.com/en-us/outlook/attendees-can-see-others-responses-to-a-meeting-invitation
- M3 [O] https://support.microsoft.com/en-us/outlook/use-the-scheduling-assistant-and-room-finder-for-meetings-in-outlook (meşgul, belirsiz, çalışma saati dışı; izinli gösterimi bu sayfada yazmıyor)
- M4 [O] https://support.microsoft.com/en-us/office/update-or-cancel-a-meeting-you-organized-c6d5a9ba-fc38-4c54-9375-a77bdbc7cc30
- M5 [O] https://support.microsoft.com/en-us/outlook/create-modify-or-delete-a-meeting-request-or-appointment-in-outlook-on-the-web
- M6 [O] https://support.microsoft.com/en-us/outlook/calendar/propose-a-new-meeting-time-in-outlook
- M7 [O] https://support.microsoft.com/en-us/teams/meetings/take-meeting-notes-in-microsoft-teams
- M8 [O, yalnız sütun adları] https://learn.microsoft.com/en-us/power-apps/developer/data-platform/reference/entities/appointment (isteğe bağlı katılımcı, çevrimiçi toplantı ve bağlantısı, tüm gün, "Out of Office" durumu)
- M9 [O] https://support.microsoft.com/en-us/outlook/calendar/make-an-appointment-or-meeting-private
- M10 [O] https://support.microsoft.com/en-us/outlook/sharing/share-and-access-a-calendar-with-edit-or-delegate-permissions-in-outlook
- M11 [O] https://support.microsoft.com/en-us/outlook/calendar/change-the-meeting-organizer
- M12 [A] https://support.microsoft.com/en-us/teams/meetings/manage-meeting-attendance-reports-in-microsoft-teams

**ERPNext / Frappe**
- E1 [A] https://docs.frappe.io/erpnext/user/manual/en/quality_meeting
- E2 [O] https://raw.githubusercontent.com/frappe/frappe/develop/frappe/desk/doctype/event/event.json
- E3 [O] https://raw.githubusercontent.com/frappe/frappe/develop/frappe/desk/doctype/event/event.py
- E4 [O] https://raw.githubusercontent.com/frappe/erpnext/develop/erpnext/quality_management/doctype/quality_meeting/quality_meeting.json · https://raw.githubusercontent.com/frappe/erpnext/develop/erpnext/quality_management/doctype/quality_meeting_agenda/quality_meeting_agenda.json · https://raw.githubusercontent.com/frappe/erpnext/develop/erpnext/quality_management/doctype/quality_meeting_minutes/quality_meeting_minutes.json
- E5 [O] https://raw.githubusercontent.com/frappe/frappe/develop/frappe/desk/doctype/event_participants/event_participants.json

**Oracle**
- O1 [O] Unifier https://docs.oracle.com/cd/F50962_01/English/User_Guides/proj_controls/10281352.htm
- O2 [A] Unifier https://docs.oracle.com/cd/F74686_01/English/User_Guides/user_bp/unifier_bp_user.pdf
- O3 [A] Unifier Essentials https://docs.oracle.com/cd/F46346_01/English/user/user_guide/10296643.htm (alanlar arama özetinden; özet birden çok kılavuzu birleştirdiği için sayfa eşleşmesi kesin değil)
- O4 [O] Fusion Sales https://docs.oracle.com/en/cloud/saas/sales/fadsu/create-an-appointment.html
- O5 [A] Fusion Sales https://docs.oracle.com/en/cloud/saas/sales/faaps/op-internalservicerequests-srid-child-activities-post.html
- O6 [A] E-Business Suite (Fusion değil) https://docs.oracle.com/cd/E18727_01/doc.121/e13407/T87077T87089.htm

**SAP**
- S1 [A] https://help.sap.com/docs/CX_NG_SALES/ea5ff8b9460a43cb8765a3c07d3421fe/1e23b9b3c2d44b3395a070019d43130c.html (sayfa açıldı, içerik boş geldi)
- S2 [A] Tekrar https://help.sap.com/doc/300d71dc3d2141fb8941453f95b85541/CSS_SHIP/en-US/CX_NG_CSS_SalesSolGuide.pdf · mobil hatırlatma https://help.sap.com/doc/41fddcfe2a0c4e009fb5d08ec8bf5620/CSS_SHIP/en-US/CX_NG_CSS_SalesMobileApps_1.pdf
- S3 [A] https://help.sap.com/docs/successfactors-performance-and-goals/using-continuous-performance-management/continuous-performance-management-overview (sayfa açıldı, içerik boş geldi)

## 13. Doğrulanamayanlar

- Hiçbir bulgu ekranda denenmedi. Önce #2 ve #5 denenmeli.
- Canlı durum (tür sayısı, posta ayarı, arka plan işleri) 27 Ekim tarihli belgedendir.
- İptalde bağlı görev sahiplerine haber (paketin K7 kuralı) yalnız Toplantılar işleyicilerinde arandı, bulunamadı; başka yerde olabilir.
- S28 için başka bir makinede yarım kod olduğu biliniyor; görülmedi, bu dalda yok.
- SAP sayfaları okunamadı; SAP satırları arama özetine dayanır. SAP'de gizli randevu bulunamadı.
- Oracle Fusion'da vekil düzenleyen ve uygun saat bulma bulunamadı. Unifier'da hatırlatma bulunamadı.
- Outlook'un geçmiş tarih uyarısı ve meşguliyette onaylı izin gösterimi resmî sayfada bulunamadı.
