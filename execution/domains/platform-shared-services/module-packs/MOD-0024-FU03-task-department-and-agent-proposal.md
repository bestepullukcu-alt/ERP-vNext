---
id: MOD-0024-FU03
name: Task Department And Agent Proposal
parent: MOD-0024
parent_name: Task & Checklist Engine
governance_identity: MOD-0024 (Work Center / Görev Merkezi çalışma alanı; Blueprint 8.7 CAND-CAP-0006'yı MOD-0024'e kattı)
siblings: MOD-0024-FU01 (Work Center read contract) · MOD-0024-FU02 (Görev Talebi ekranı; başka ekibin paketi) · MOD-0024-FU04 (bağlayıcı sunucusu; öneri araçları bu paketin komutlarını çağırır) · MOD-0024-WC1 · MOD-0024-WC1B
charter: DCP-004
domain: platform-shared-services
service: Diten.Platform
shell: tenant
golden_reference: none (yeni liste ekranı yok; var olan görev formu, Görev Merkezi ve İş Raporu ekranlarına ekleme)
entity_base: BaseEntity (yeni koleksiyon yok; TaskItem, TaskTemplate, TaskRecurrenceRule, TaskFieldDefinition, TaskComment, OrganizationUnit — hepsi TenantScopedEntity — alan alır)
form_field_count: 1 (görev formuna yalnız Departman eklenir; üç ek alan kiracının alan tanımıdır)
status: ready-for-dev
revision: "r18 (2026-12-30) — r17 incelemesinin iki bulgusu işlendi, yalnız AC-14 ve AC-74 ile test satırları değişti (DL-2): F-8 gönderilmeyen departman güncellemede korunur; F-9 kaydedilen departman formda geri okunur. Öteki bütün satırlar r17 ile aynı (§19.18). A-20, A-21 ve A-23 açık (yalnız DL-5 ve sonrası). r18 incelenmedi, onay satırı yok"
runtime_code_allowed: false
risk: "HIGH — yeni izin anahtarı, servis hesabına kapalı komut kuralı ve her görev açma yolunda zorunlu alan. CT-APR-01: izin + güvenlik + kiracı = yüksek risk."
owner: Görev Merkezi sahibi (GMG-ERP)
reviewer: bağımsız inceleme (CT-APR-02); yazan hesap `bestepullukcu-alt`, onaylayan `GMG-ERP`
branch: docs/platform/mod0024-fu03-pack-01
started: 2026-12-26
target: TBD
measured_at: origin/main c47c22d7f (2026-12-29)
---

# MOD-0024-FU03 — Görev departmanı ve ajan önerisi

> **`ready-for-dev`, yalnız DL-1, DL-2, DL-3 ve DL-9 için; tek başına kod izni vermez.** Sıra: bu sürümün bağımsız incelemesi (CT-APR-02) → aynı sürüme GMG-ERP onay satırı (CT-APR-01, yüksek risk) → ayrı kod izni → kod.
> `runtime_code_allowed: false` bunu söyler. DL-4 … DL-8 hazır **değildir**; açık kararlar §20.1'dedir. Onay satırının notuna tek satır olarak aynen yazılır:
> «Yalnız DL-1, DL-2, DL-3 ve DL-9. DL-4, DL-5, DL-6, DL-7 ve DL-8 yeni inceleme ve ayrı onay ister. DL-9 (toplantı parçası) kodu, Toplantı modülünün işleri ana dala girmeden başlamaz; zamanı ayrıca bildirilir.»
>
> **Ne getirir.** (1) Her görevde zorunlu bir **departman** alanı. (2) Servis hesabının (ajanın) açtığı iş, atamayı
> yapan kişi onaylayana kadar **öneri** olarak durur; onaydan sonra sıradan bir atama olur. (3) Üç ek alan ve alan tanımında **"Kim değiştirebilir"** izni.
> (4) Öneri e-postası, İş Raporu'nda departman kırılımı ve süzgeci.
>
> **Neden bu sıra.** Departman tek başına işe yarar ve ajana bağlı değildir; önce o çıkar. Öneri kısmı, başka bir
> paketin (ajan hesabı) vereceği bilgi olmadan başlayamaz.
>
> **Girdi notu.** Ekran çizimi (C, D, E, F, G, H) ve sahip brifi depo dışındadır; metinleri kopyalanmadı. Örneklerdeki
> "LAB-013" ve kişi adları çizimdeki uydurma adlardır. Kod iddiaları c47c22d7f üzerinde okundu; hiçbir şey derlenmedi,
> hiçbir test koşulmadı. Çizim r6'dan eskidir: "Kabul et"i işi yapacak kişide gösterir (§18, DL-6 ön koşulu).
>
> **İnceleme kaydı.** r6 (`e88a8fef`), bağımsız inceleme, 2026-12-29: DL-1 UYGUN · DL-2, DL-3, DL-4, DL-6, DL-7, DL-8 KOŞULLU · DL-5 UYGUN DEĞİL. Bulgular B-1 … B-14
> r7'de işlendi (yerleri §19.7). r8 A-9 ve A-13'ü, r9 A-8, A-10, A-12, A-14 ve A-15'i işler; r9 (`68b5f3df`), bağımsız inceleme, 2026-12-29: DL-1 UYGUN · DL-2 ve DL-3'te açık kalan yalnız MOD-0024-FU02 dosya sırası · DL-4 … DL-8 KOŞULLU · ENGEL yok. Bulgular r10'da işlendi (§19.11); r11 beş metni kodla eşitledi (§19.12). r11 (`594b39dc`), bağımsız dar inceleme, 2026-12-29: DL-1 UYGUN · DL-1 … DL-3 geliştirmeye hazır duruma geçebilir (DL-2 ve DL-3 kodu §7'deki dosya sırasını bekler) · DL-5'te E-1 … E-3 (kayıt: `docs/records/reviews/MOD-0024-FU03/2026-12-29-594b39dc.md`). Bulgular r12'de işlendi (§19.13); r13 (`c523b814`), bağımsız fark kontrolü, 2026-12-29: DL-1, DL-2 ve DL-3 UYGUN · DL-4 … DL-8 KOŞULLU; açık kalan F-2 r14'te kapandı (CT-25). r16 (`e6c4e333`), bağımsız inceleme, 2026-12-30: DL-3 ve DL-9'da içerik bulgusu yok · DL-1 ve DL-2 KOŞULLU (F-1 … F-6). Bulgular r17'de işlendi (§19.18). r17 (`f49bc415`), bağımsız fark kontrolü, 2026-12-30: DL-1, DL-3 ve DL-9 UYGUN · DL-2 KOŞULLU (F-8, F-9). İkisi r18'de işlendi (AC-14, AC-74); r18 incelenmedi. r7 → r9 farkı §19.10'dadır.

## 0. Kimlik Geçidi ve Ev Kararı

| Kontrol | Sonuç | Kanıt |
|---|---|---|
| `verify_module_id.py . --check-id MOD-0024-FU03 --name "Task Department And Agent Proposal" --parent MOD-0024` | OK | 2026-12-26; yeniden 2026-12-29. Taslak önce FU02 numarasıyla açılmıştı; o numara Görev Talebi ekranınındır (defterde satırı olmadığı için araç yakalamadı), aynı gün FU03'e taşındı |
| `verify_module_id.py . --discover` ("Task Department", "Agent Proposal", "Task Proposal") | var olan paket yok | aynı |

**Ev kararı.** Görevin sahibi MOD-0024'tür. Departman ve öneri görevin kendi alanlarıdır; yeni kayıt sahibi (SoR) doğmaz.
Ayrı alt paket, çünkü yeni izin anahtarı, yeni komutlar ve ajana kapalı komut kuralı gelir. FU01 salt okumadır ve
yeniden açılmaz.

## 1. Module Summary

- **Departman:** görevin hangi iş alanına ait olduğu (Kalite Yönetimi, Ruhsatlandırma…). Organizasyon biriminden **ayrı**
  alandır; seçilince birim değişmez. Birimin varsayılan departmanından dolu gelir, elle değiştirilebilir.
- **Ajan önerisi:** servis hesabı görev **atamaz**, önerir. Öneri önce **atamayı yapan kişiye** (onaycı; CT-12) gider:
  "Onayla ve ata" ya da "Reddet". Onaydan önce iş kimsenin değildir ve önerilen kişinin listesine düşmez. Onaydan sonra
  sıradan atamadır: kişi "Kabul et", havuz "Üzerime al" der. Reddin nedeni zorunludur; ajan kendi önerisinin nedenini ve yazılan açıklamayı okur (SK-24).
- **Ajan asla** iş atayamaz, üzerine alamaz, onaylayamaz, kapatamaz, silemez.

### 1.1 Sahip kararları (2026-12-25 … 2026-12-30)

| no | Karar |
|---|---|
| SK-1 | Ek standarttaki altı çelişkide önerilen hâl geçerlidir. Kabul / ret (SK-13'ten sonra: onay / ret) **tek yerde**, sağdaki kartta durur. Kullanıcı detay paneli salt okunur kalır. Ret nedeni görev detayının bugünkü davranışını izler. Grafik kalır; "Belli değil" en alttaki çubuktur. Yeni Görev departmanı sorar ve bu alan birimden ayrıdır. |
| SK-2 | Departman düzenleme sayfasında da değiştirilebilir. |
| SK-3 | Departmanı boş eski görevde tablo sütununda "Belli değil" yazar, liste satırında etiket çizilmez. |
| SK-4 | "Kim değiştirebilir" kendi kartında durur ("Değiştirme yetkisi"). Sınıflandırma kartındaki "hiçbir yetki kararı üretilmez" notu aynen kalır. |
| SK-5 | Departman Görev Şablonu formunda da zorunludur. Bugünkü "Departman burada belirlenmez" notu kalkar. Yinelenen kural departman yazıyorsa kural kazanır; boşsa şablonunki geçer. |
| SK-6 | Ajanın birimin tüm görevlerini görmesi isteniyor. **SK-16 ile kapandı.** |
| SK-7 | Departmanı bulunamayan görev ilk dönemde açılır, "Belli değil" görünür; birimlerin varsayılanları dolunca zorunlu olur (2026-12-26). |
| SK-8 | Havuzdaki öneriyi bir kişi reddederse öneri herkes için kapanır; ret nedeni Geçmiş'te görünür (2026-12-26). **SK-13 ile daraldı:** havuz öneriyi onaydan önce görmez; tek reddi onaycı verir, sonucu aynıdır. |
| SK-9 | Bekleyen ve reddedilen öneriler İş Raporu'na **girer** (2026-12-26). |
| SK-10 | Görev Merkezi süzgecinde "Belli değil" seçilebilir (2026-12-26). |
| SK-11 | Ajan yalnız kendisine tanımlanan birimlere öneri gönderebilir (2026-12-26). SK-14 alt birimleri ekler. |
| SK-12 | Görevdeki departman kutusunda 21 ad çıkar: bugünkü 19 ve İş Geliştirme ile Yönetim. Görev Tipleri ekranı 19 adla kalır (2026-12-26). |
| SK-13 | Ajan yalnız öneri yazar; **atamayı yapan kişi önce onaylar** (2026-12-28/29). |
| SK-14 | Ajan, öneriyi kendi biriminin ve alt birimlerinin insanlarına yapabilir (2026-12-28/29). |
| SK-15 | Öneride kanıt metni zorunludur; bitiş tarihi ve "doğrulandı" işareti isteğe bağlıdır (2026-12-28/29). |
| SK-16 | Ajan yalnız kendi önerilerini görür; izni varsa biriminin işlerini de (2026-12-28/29). |
| SK-17 | Ajan başına en çok **21 bekleyen öneri**; kabul de ret de anında yer açar (2026-12-28/29). |
| SK-18 | Ajanın sahibi ayrılırsa ajanın girişi ve önerisi durur (2026-12-28/29). |
| SK-19 | Ajan ekrana giriş yapabilir ve yorum yazabilir; gerekli listeler sınırlanmadan **canlıda ajan açılmaz** (2026-12-28/29). Ayrıca kapatılan oturumun erişimini **anında** kesen denetim canlıda olmadan ajan açılmaz (MOD-0360-FU04 SK-21, 2026-12-29). |
| SK-20 | Goal Hub'a bağlantı değişiklikleri 30 gün önceden haber verilir (2026-12-28/29). |
| SK-21 | (A-9) Öneri herkesin değil, **yalnız** önerilen kişiye görev atama yetkisi olan **amirinin** gelen kutusuna düşer; amir yoksa ajanın sahibinin. O kişi isterse işi atar. Önerilen kişi ve öteki çalışanlar öneriyi onaydan önce gelen kutusunda görmez. Ajanın sahibi kendisine önerilen işi de onaylayabilir (2026-12-29). **Amirden sonraki sıra SK-26 ile değişti; son cümle geçerlidir (SK-27).** |
| SK-22 | (A-13) Yetkili başka bir yönetici öneriyi **her zaman** devralabilir; devralma kayda geçer. Kimse kendisine önerilen işi devralamaz (2026-12-29). |
| SK-23 | (A-12) Onaylanan görev geri çevrilirse **onaylayan** kişiye döner, ajana değil (2026-12-29). |
| SK-24 | (A-14) Ajan ret nedenini **ve** yazılan açıklamayı görür; yalnız kendi önerisinde. Ret ekranı yazan kişiye bunu söyler (2026-12-29). |
| SK-25 | (A-15) Önerilen kişi öneriyi onaydan önce **hiçbir yerden** görmez: gelen kutusu, bağlantı, İş Raporu, arama ve bildirim dahil (2026-12-29). |
| SK-26 | (A-19) Amirde görev atama izni yoksa öneri **aynı birimde** izinli bir yöneticiye gider; o da yoksa öneri **açılmaz** ve nedeni ajana açıkça yazılır. SK-21'deki "amir yoksa ajanın sahibine" adımı ve izinsiz amirden bir üst amire çıkma kalktı (2026-12-30). |
| SK-27 | (A-22) Ajan bir işi **kendi sahibine** önerirse öneri sahibin kendi gelen kutusuna düşer ve onu kendisi onaylar ya da reddeder. SK-26'daki sıranın tek istisnasıdır (2026-12-30). |

**Platform ve Görev sahibinin (GMG-ERP) kararları, 2026-12-29 ve 2026-12-30** — soru yanıtıdır, paket onayı değildir:

| no | Karar |
|---|---|
| PK-1 | (A-1) 19 maddelik liste aynen kalır; departman listesine "İş Geliştirme" ve "Yönetim" eklenir. |
| PK-2 | (A-7) Bugünkü kabul kuralı kalır; planlanmış görev kabulden sonra "Planlandı" durumunda kalır (N-4, AC-43). |
| PK-3 | DL-5, Auth kod sırasında MOD-0360-FU04'ün içine ya da hemen arkasına yerleşir (§7). |
| PK-4 | (A-8) Denetim olayı gönderilemezse işlem **durmaz**. Şart: ayarın kendisinde kimin, ne zaman, hangi değerden hangi değere değiştirdiği kalır; denetim olayı ayarla **aynı veritabanı yazımında** giden kutusuna yazılır; gönderilemezse servis yeniden başlasa da kaybolmadan yeniden denenir ve alarm verir. |
| PK-5 | (A-10) Üç ek de girer: (a) ajanın son başlık ve açıklaması ayrı saklanır; (b) gözden geçireni onaycı onay anında seçer; (c) doğrulanmamış resmî tarih süre sayacını başlatmaz, doğrulanana kadar ekranda "Doğrulanmadı" yazar ve kimin doğrulayacağı bellidir. |
| PK-6 | (A-16, 2026-12-30) İzin sorusu ucu eklenir. Uç yalnız **evet / hayır** döner, yalnız **aynı kiracının** hesabı için yanıt verir; Platform onu **kendi servis kimliğiyle** çağırır, ortak iç anahtar bu uçta geçmez. Yanıt alınamazsa öneri o amire düşmez. Amirin izni yoksa sıra, birimde görev atama izni olan bir yöneticidedir. Yeni servis kimliği satırı, kod başlamadan **ayrı onay** alır. İş sahibi aynı sırayı onayladı (SK-26). |
| PK-7 | (A-17, 2026-12-30) Doğrulama hakkının devri CT-25'teki gibidir. Birimde izinli yönetici de yoksa tarih "Doğrulanmadı" **kalır** ve bütün görevleri yönetme izni olan kişiye bildirim gider. Kimin ne zaman doğruladığı kayda geçer. |
| PK-8 | (A-18, 2026-12-30) Resmî son tarih süre sayacını başlatmaz (CT-26). Resmî tarih bitiş tarihinden **önceyse** ekranda uyarı çıkar. |
| PK-9 | (2026-12-30) Bu paket, `quick-create.js` ve `app.js` sırasında MOD-0024-FU02'den **önce** girer. İki şart: (a) departman göndermeyen ekran ve servisler çalışmaya devam eder, sıkı kural kapalı kalır; (b) Toplantı pencerelerine ve koduna dokunan parça (DL-9), Toplantı modülünün işleri ana dala girdikten sonra başlar; zamanı ayrıca bildirilir. |

### 1.2 CT kararları (teknik seçimler; sahip sözü değildir)

| no | Karar | Kısa neden |
|---|---|---|
| CT-1 | Eski görev düzenlenirken departman atanan kişinin biriminden dolu gelir; bilinmiyorsa kullanıcı seçer. Toplu dönüştürme yazılmaz. | Tahminle doldurulan eski veri, boş veriden kötüdür. |
| CT-2 | Departman **metin kodu** olarak saklanır, enum olarak değil; liste yazma anında kapanır. | Enum alanı, listede olmayan eski bir değerde ("QA") tüm listeyi 500'e düşürmüştü (2026-08-26). `TaskType.FunctionCode` bu yüzden metindir: `services/Diten.Platform/src/Diten.Platform.Domain/Entities/Tasks/TaskSupportingEntities.cs:620`. |
| CT-3 | İstekte departman **yoksa** (null) çağıran bu alanı bilmiyor demektir: oluşturmada sunucu doldurur, güncellemede değer korunur. **Boş metin** ("") gelirse kullanıcı boş bırakmış demektir: 400. | Eski mobil / dış çağıran ile boş bırakan kullanıcı ayrılır. |
| CT-4 | Atama, yeniden atama, kabul ve havuzdan alma departmanı değiştirmez. | Departman işin alanıdır, işi yapanın değil. |
| CT-5 | Departman hiçbir okuma ya da yazma yetkisi vermez. | Yetki kapsamı birimdedir. |
| CT-6 | Bekleyen öneri var olan "talep" (`Offered`) hedefini **onaycıya** yöneltilmiş olarak kullanır; önerilen kişi ya da havuz `Proposal` içinde durur. Onay, görevi `Person` ya da `PositionPool` yapar. `IsRequest` kapalı kalır. | `Offered` = "birine soruldu, kimsenin değil": gelen kutusu, okuma ve sahipsizlik kuralı hazırdır. Onay ayrı komuttur, çünkü bugünkü kabul, kabul edeni işin sahibi yapar. |
| CT-7 | Servis hesabı `POST /api/v1/tasks` çağırırsa 403 alır; öneri yalnız kendi ucundan açılır. İstek sessizce öneriye çevrilmez. | Normal oluşturma kendine atama ve onay gibi önerinin taşıyamayacağı alanlar kabul eder. |
| CT-8 | Reddedilen öneri kapanır (`Cancelled`); onaycının Geçmiş'inde görünür. Ajan aynı öneriyi yeniden gönderemez. | İnsan taleplerinde ret sonrası iş gönderene döner; ajanda bu, aynı soruyu tekrar sordurur. |
| CT-9 | Ajanın GOAL numarası istek gövdesinden okunmaz; sunucudaki ajan kaydından (MOD-0360-FU04 iç ucu) gelir. | Ajan başka bir ajanın adına öneri açamasın. |
| CT-10 | Bekleyen öneri raporda "açık", reddedilen "iptal" olarak sayılır; rapora öneri için ayrı kural yazılmaz. | SK-9'un en yalın karşılığı: kayıt durumu ne ise rapor onu sayar. |
| CT-11 | Tanımlı birim, altındaki birimleri de kapsar. Kişide aktif pozisyonunun birimine, havuzda pozisyonun birimine bakılır. Liste boşsa ajan hiç kimseye öneri gönderemez. Silinen, arşivlenen ya da bulunamayan birim kimseyi kapsamaz. Birim listesi istekten değil, sunucudaki ajan kaydından okunur; yanıt önbelleğe alınmaz. | Unutulan tanım, herkese açık kapı olmasın. |
| CT-12 | **Onaycı** sunucuda bulunur, ajan seçemez. **Önce tek istisna (SK-27):** hedef **kişi**, ajanın sahibiyse (`AgentOwnerUserId`; öneri açılırken sunucudaki ajan kaydından okunur) onaycı odur, aşağıdaki sıra işlemez. Havuz hedefinde istisna yoktur. Öteki önerilerde sıra: (1) **amir:** kişiye öneride kişinin amiri, havuzda pozisyonun bağlı olduğu üst pozisyon; koltuk boşsa var olan kuralla bir üst koltuk. (2) Amir yoksa ya da uygun değilse **birimdeki izinli yönetici:** işin biriminde etkin koltuğu olan, uygun kişi; birden çoksa kimlik sırasındaki ilki. (3) O da yoksa öneri açılmaz: ajan 409 `TASK_PROPOSAL_ASSIGNER_UNAVAILABLE` ve nedeni okur (amirde ve birimde görev atama izni olan kimse yok); metinde kişi adı yazmaz. İzinsiz amirden üst amire çıkılmaz, ajanın sahibine düşmez. "Uygun": izin sorusuna "evet" yanıtı var (CT-23), kapsamı hedefi içeriyor, hedefin kendisi değil (SK-27 hariç; havuzda: üyesi değil). | SK-26, SK-27, PK-6. Atayamayan amirin kutusuna düşen öneri orada kalır ve 21 yerden birini tutar. Yürüyüş `services/Diten.Platform/src/Diten.Platform.Application/Contracts/ILineManagerResolver.cs:39`'dadır; ikincisi yazılmaz. |
| CT-13 | Onay, onaycının **kendi atamasıdır**: insanın atama denetimi (`ITaskAssignmentGuard`) onay anında onaycı için koşar. Ajanın birim sınırı (CT-11) ayrıca ve önce, öneri açılırken koşar. | Öneri yolu, onaycının ekranda yapamayacağı bir atamayı yaptırmasın. |
| CT-14 | 21 sınırı sayaçla değil **yer numarasıyla** tutulur: bekleyen öneri 1–21 arası bir numara taşır, tekil indeks aynı ajanın iki önerisine aynı numarayı vermez. Karar verilince ya da görev silinince kayıt indeksten kendiliğinden düşer. | Say-sonra-yaz, eşzamanlı iki öneride sınırı aşar; ayrı sayaç da zamanla kayar. |
| CT-15 | Sahibi ayrılan ajanın **bekleyen** önerileri kapanmaz; onaycı karar verebilir. Yeni öneri, düzeltme, kapanış önerisi ve not durur. | SK-18 ajanı durdurur; insanın önündeki iş kaybolmasın. |
| CT-16 | E-postadaki departman adı Platform'daki 7 dilli etiket tablosundan gelir; ekran etiketleriyle eşitliğini test ölçer (§19.3). (A-11: CT kararı, 2026-12-29.) | Servis, Web'in dil dosyalarını okuyamaz; aynı desen öncelik adında kullanılıyor. |
| CT-17 | Öneriden doğan görevde **isteyen**, onaylayan kişidir (`Proposal.DecidedByUserId`). Geri verme, iptal, yeniden atama, tamamlandı / üstlenildi / yorum bildirimi, ek yönetimi ve gözden geçirme toplantısı ona bakar. `CreatedByUserId` ajan kalır: kaydı kimin yazdığını söyler. Kural tek işlevdedir: `TaskRequesterPolicy.RequesterOf(görev)`. (SK-23.) | Onay, onaycının kendi atamasıdır (CT-13). İnsanın geri verdiği iş bir insana döner. |
| CT-18 | Bekleyen öneri tek kişiye **kilitlenmez**. (a) Kayıtlı onaycıdan başka, onaycı bulucunun (CT-12) karar anında verdiği kişi de karar verir. Hedefin kendisi bu yoldan karar veremez; ajanın sahibi kendisine önerileni yalnız kayıtlı onaycı olduğunda onaylar. (b) SK-22: `platform.tasks.assign` izni olan ve kapsamı hedefi içeren biri öneriyi istediği an **devralır**; koşul aranmaz, eski onaycının onayı gerekmez. Öneri eski onaycının kutusundan çıkar, devralanınkine girer; devralma geçiş kaydındadır. Hedefin kendisi devralamaz, ajanın sahibi olsa da. Havuz hedefinde "hedefin kendisi", o pozisyonu etkin taşıyan herkestir; devralamaz. Eski onaycıya ayrı bildirim gitmez; devralma geçiş kaydında görünür. | "Yönetici" ayrı bir kayıt değildir; bugünkü atama kuralında yetki, izin ve kapsamdır (§19.8). |
| CT-19 | Servis hesabı ne onaycı ne hedef olur. Ajanın sahibi **kendisine** önerilen işi onaylar (SK-27); bu kendi ataması sayılır (`SelfAssigned`): kapsam ve ayrı kabul aranmaz. Atama izninin ayrıca aranıp aranmayacağı **açık sorudur (A-23)**. Ajanın birim sınırı (CT-11) ve 21 sınırı bu öneride de geçerlidir. Bekleyen öneride onaycı olduğu için resmî tarihi de o doğrular (CT-25). Geçiş kaydında kendi onayı olduğu yazar (§21). Başka bir yetkili öneriyi devralırsa (SK-22) sahibi artık karar veremez. | Kendine iş vermek bugün de kapsam sormaz (`services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/Services/TaskAssignmentGuard.cs`, `CheckTargetAsync`). |
| CT-20 | Yinelenen öneri **ajan hesabı + dış anahtar** ile tanınır; GOAL numarası anahtara girmez. Silinmiş önerinin anahtarı yeniden kullanılamaz. | Numara ajan kaydında değişebilir, hesap kimliği değişmez. Silmek de bir karardır. |
| CT-21 | Öneride üç sabit alan (§12.1), alan tanımının "Kim değiştirebilir" izni **aranmadan** yazılır; onaycı değeri görerek karar verir. Onaydan sonraki her değişiklik izne bağlıdır. Kiracının başka zorunlu alanları öneride aranmaz; görev ilk düzenlemede sorar. | O izin bir insana verilir, ajan tavanında yoktur; aransaydı ajan resmî son tarih öneremezdi. |
| CT-22 | **CT yorumu (2026-12-29):** atama yetkisi birden çok kişideyse öneri yalnız **amirin** kutusuna düşer; ötekiler kutularında görmez, isterlerse devralır. Amir koltuğunda birden çok uygun kişi varsa kimlik sırasındaki ilki alır. | Bugünkü kuralda aynı şirkette atama izni olan herkes o kişiye iş atayabilir (§19.8); hepsine düşseydi SK-21 bozulurdu. |
| CT-23 | Adayın atama izni Auth'a sorulur (PK-6, §5.2). "Evet" yalnız şu demektir: bu kiracının etkin bir insan hesabı ve `platform.tasks.assign` izni var. Kapalı hesap, servis hesabı, başka kiracının hesabı ve var olmayan kimlik aynı "hayır"ı alır; neden ayrıca söylenmez. Kapsamı Platform kendi kuralıyla ölçer: kapsam bulucuya "şu kişi için" soran yol eklenir, kural kopyalanmaz. **Yanıt yoksa** kimse uygun sayılmaz: öneri açılmaz (503), ajan sonra yeniden dener. | Adayın izni kaynağından sorulur; Platform'daki izin bağlamı çağıranındır (`services/Diten.Platform/src/Diten.Platform.Application/Contracts/IActorPermissionContext.cs:23`). Yanıtsızlık "izinli yok" demek değildir; ayrı kod taşır. |
| CT-24 | **Onaydan önce hedefe kapalı.** Kural tek işlevdedir (`TaskProposalVisibility.HiddenFrom`): karar "kabul" değilse öneri, önerilen kişiye ve önerilen havuzun üyelerine yoktur; detay ve bağlı uçlar 404, listeler ve sayılar onsuzdur. "Bütün görevleri oku" izni de açmaz. İstisna: öneri beklerken kişi `OfferedToUserId` ise, karardan sonra `DecidedByUserId` ise. **Reddedilen** öneri de kapalı kalır: hiç onaylanmamıştır. Bekleyen ya da reddedilen öneri başka göreve öncül olarak bağlanamaz (409 `TASK_PROPOSAL_DECISION_REQUIRED`); bağımlılık satırı ve engel metni de `HiddenFrom`'u sorar. Öteki okuyucuların bugünkü okuması değişmez. | SK-25. Okuma kuralı izin veren yolların toplamıdır (`services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/Services/TaskReadAccessPolicy.cs:178`, `:223`, `:248`); bu kural hepsinden **önce** sorulur. |
| CT-25 | **Resmî tarihi doğrulayan:** karar beklerken onaycı (CT-18), onaydan sonra onaylayan kişi (isteyen, CT-17). Ajanın işareti **beyandır**: saklanır ve "Ajan doğruladığını bildirdi" diye yazılır, ama "Doğrulandı" yalnız insan doğrulayınca yazar. Tarih değişirse doğrulama düşer. Onaylayanın hesabı kapalıysa doğrulama hakkı, görevi yeniden atayan son kişiye geçer: kaynak, `TaskTransition` içinde `Kind = Reassigned` olan son satırın `ActorUserId`'si. Geri verme orada `Returned`'dır, bu yüzden sayılmaz. Yeniden atayan, önerilen kişinin kendisi ya da önerilen havuzun üyesiyse sayılmaz. Öyle biri yoksa ya da onun hesabı da kapalıysa, `platform.tasks.assign` izni olan ve kapsamı işin birimini içeren herhangi bir insan doğrular (önerilen kişi, önerilen havuzun üyesi, işi tutan ve servis hesabı hariç); ekranda "Doğrulayacak: atama yetkisi olan yönetici" yazar. İşin biriminde böyle bir yönetici hiç yoksa tarih "Doğrulanmadı" kalır ve bildirim gider (PK-7, AC-69; alıcı A-21). Hesabın kapalı olduğu Auth'a sorulur (A-20) ve yalnız tarih doğrulanmamışken sorulur; okunamazsa hak onaylayanda kalır. | PK-5 c, PK-7. Ajan kendi önerisini onaylayamadığı gibi kendi tarihini de doğrulamış sayılmaz. |
| CT-26 | Süre durumu yalnız bitiş tarihinden (`DueAt`) hesaplanır (`services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/Providers/TaskWorkItemProvider.cs:650`, `:1304`). Resmî son tarih bu hesaba girmez; doğrulanınca da kendiliğinden sayaç başlatmaz. Ajan `dueAt` gönderirse sayaç ondan başlar; `dueAt` resmî tarihle aynı ve tarih doğrulanmamışsa onay penceresi bunu söyler. Resmî tarih bitiş tarihinden önceyse (gün olarak) ekranda uyarı çıkar; onayı ve kaydı durdurmaz. | PK-5 c, PK-8. Doğrulanan tarihten sayaç istenirse ayrı karar. |
| CT-27 | Alan tanımı kaydı, denetim olayıyla **aynı işlemde** yazılır; Platform'un var olan işlem içi giden kutusu kullanılır, yenisi yazılmaz (§19.9). Olay **saklanamazsa** ayar da kaydedilmez (503): aynı yazımın sonucudur. Olay **gönderilemezse** ayar kayıtlı kalır, işlem durmaz. | PK-4. |
| CT-28 | **Ajan onaycıyı hiç öğrenmez** (CT seçimi, 2026-12-29). Bekleyen öneride insan yorumunun yazar adı ajana dönmez ve yorum bildirimi ajana gitmez. Yorum metni döner. Öneri karara bağlandıktan sonra da ajanın gördüğü yanıtta insan yorumunun yazar adı dönmez. Hangi alanların boş döndüğü §14'tedir. **Kalan sınır:** insanın yorum metnine kendi yazdığı ad süzülmez. | Yazar adı yorumla birlikte saklanır; bu yüzden servis hesabına dönen yanıtta boşaltılır (`services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/Handlers/CommandHandlers/TaskCommentHandlers.cs:118`). |

## 2. Ownership and Boundaries

**Sahiplik.** Görev Merkezi ve görev alanı GMG-ERP'nindir. Paketi yazma izni verdi; onayı o verir. Organizasyon birimi
kaydı da Platform'dadır (MOD-0288 alanı); buraya bir alan ve amir bulucuya pozisyondan soran ikinci bir yöntem eklenir (DL-5).
AuthService'te yalnız §5.2'deki dosyalar değişir (DL-5); sahibinin onayı gerekir (XMC-001).

**Kapsam dışı (ayrı paketler; numarası olmayanın numarası yazılmaz):**

| İş | Paket |
|---|---|
| İzin ekranı ve OAuth (çizim A) | MOD-0017-FU02 |
| Ajan hesabı (çizim B): GOAL numarası, ajanın sahibi, departmanı, öneri gönderebileceği birimler, görme kapsamı; sahibi ayrılan ajanın **girişinin** durması (SK-18) | MOD-0360-FU04 |
| Bağlayıcı sunucusu, okuma ve öneri araçları; ajanın bağlayıcıdan kendi önerilerini ya da biriminin işlerini görmesi (SK-16) | MOD-0024-FU04 |
| Belge aktarımı | numarası yok |
| "İlgili departmanlar", departmana açılan havuz | numarası yok |
| Ekranda ajanın görme kapsamı ve "İşlerim" listesinin ajan için sınırlanması (SK-19); ajanın ekranda kendi yorumunu düzeltmesi, geri çekmesi ve soru yanıtlaması | MOD-0024'te ayrı takip paketi (numarası yok; MOD-0024-FU04 §7 önerdi) |

**Aynı dosyalarda çalışan işler.** PR #584 (`app.js`) ve PR #592 (`quick-create.js`, gönderirken düğme kilidi) 2026-12-26'da ana dala girdi; bu
paketin dalları onlardan sonraki ana daldan açılır ve düğme kilidi korunur. MOD-0024-FU02 (Görev Talebi ekranı) da `quick-create.js` ve `app.js`'i
değiştirir: aynı anda tek dal; bu paket **önce** girer (PK-9). Sıra DL-1, DL-2 ve DL-3 içindir; DL-9 bu iki dosyaya dokunmaz. DL-1 `app.js`'te yalnız geçmiş cümlesini değiştirir. FU01 de aynı projeksiyon dosyalarına dokunur (§7).

## 3. Owned Objects

Yeni koleksiyon ve yeni aggregate yok. Genişleyen kayıtlar §4'te.

**Yazma komutları — yeni:** `CreateTaskProposalCommand`, `UpdateTaskProposalCommand`, `ApproveTaskProposalCommand`, `TakeOverTaskProposalCommand`,
`RejectTaskProposalCommand`, `VerifyTaskProposalDeadlineCommand`, `SuggestTaskClosureCommand`, `DismissTaskClosureSuggestionCommand`.

**Yazma komutları — değişen** (isteyen kuralı CT-17 ile değişen iptal, geri verme ve yeniden atama dahil; olayları bugünkü gibidir): `TransitionTaskItemCommand`, `ReturnTaskItemCommand`, `ReassignTaskItemCommand`, `CreateTaskItemCommand`, `UpdateTaskItemCommand`, `AcceptTaskItemCommand`,
`DeclineTaskOfferCommand`, `CreateTaskItemFromTemplateCommand`, `GenerateDueRecurringTasksCommand`,
`CreateTaskFromMeetingCommand`, `CreateTaskTemplateCommand`, `UpdateTaskTemplateCommand`,
`CreateTaskRecurrenceRuleCommand`, `UpdateTaskRecurrenceRuleCommand`, `CreateTaskFieldDefinitionCommand`,
`UpdateTaskFieldDefinitionCommand`, `AddTaskCommentCommand`, `CreateOrganizationUnitCommand`, `UpdateOrganizationUnitCommand`.

### 3.1 Departman listesi

Kaynak, var olan 19 değerlik `TaskFunctionCode` listesidir
(`services/Diten.Platform/src/Diten.Platform.Domain/Enums/Tasks/TaskEnums.cs:451`): QUA, RA, PV, MFG, SCM, RND, COM, FIN, HR,
LEG, PRC, ITG, ISM, FAC, EHS, PPM, CORP, CTY, MED. Çizimde olup listede **olmayan** iki değer: İş Geliştirme ve Yönetim.
`CORP` "Kurumsal İletişim"dir, Yönetim değildir.

**Karar (SK-12, PK-1).** `TaskFunctionCode` 19'da kalır. Yeni `TaskDepartmentCodes` listesi ondan **türetilir** ve iki
değer ekler: `BD` (İş Geliştirme), `MGT` (Yönetim); toplam 21. Neden enum'a eklenmiyor: 19'luk liste karşı tarafın
şablonundan alıntıdır (`execution/portfolio/delivery-capability-packs/DCP-005-task-document-reference.md:167`) ve bir test
yirminci değeri bilerek yasaklar (`services/Diten.Platform/tests/Diten.Platform.Application.Tests/Tasks/TaskTypeTests.cs:96`).
Bu yolla görev tipi ve belge sözleşmesi değişmez.

**Etiketler.** 19 etiket 7 dilde hazırdır (`FunctionCode{KOD}`, `TaskTypesIndex.{dil}.resx`). İki yeni etiket aynı dosyaya
eklenir; bütün ekranlar etiketi buradan okur, kopya liste yazılmaz.

## 4. Entity Fields

| Kayıt | Yeni alan | Tür | Zorunlu | Not |
|---|---|---|---|---|
| `TaskItem` | `DepartmentCode` | `string?` | yeni görevde evet (kural §12) | Depoda boş kalabilir: eski görev. Okunamayan değer boş sayılır, hata vermez. |
| `TaskItem` | `Proposal` | gömülü, `null` | hayır | Yalnız ajan önerisinde dolu. **Değişmez kayıt** (`init`); bütün olarak değiştirilir. |
| `TaskItem` | `ClosureSuggestion` | gömülü, `null` | hayır | Ajanın "bitti" önerisi. Durumu değiştirmez. |
| `TaskTemplate` | `DefaultDepartmentCode` | `string?` | formda evet (SK-5) | Eski şablon boş okunur; ilk kaydetmede sorulur. |
| `TaskRecurrenceRule` | `DepartmentCode` | `string?` | hayır | Doluysa şablonunkini ezer. |
| `OrganizationUnit` | `DefaultDepartmentCode` | `string?` | hayır | Birimin varsayılan departmanı. |
| `TaskFieldDefinition` | `RequiredWhenFieldCode` | `string?` | hayır | "Şu alan doluysa bu alan zorunlu." |
| `TaskFieldDefinition` | `PermissionChanges` | liste, boş | hayır | PK-4. Yalnız eklenir: `At`, `ByUserId`, `ByName`, `Field` (`Edit` / `View`), `From`, `To`. Eski tanım boş okunur. |
| `TaskComment` | `AuthorIsAgent` | `bool` | varsayılan `false` | Yazıldığı andaki bilgi; hesap sonra değişse de değişmez. |

`Proposal` alanları: `GoalNumber`, `ExternalKey` (ör. 013-0042), `AgentUserId`, `AgentCode` (ör. LAB-013),
`AgentOwnerUserId`, `TargetUserId?` ya da `TargetPositionId?` (tam biri), `EvidenceText` (**zorunlu**, 1–300; SK-15),
`OfficialDeadlineVerified?` (`bool`; ajanın beyanı, boş = belirtilmedi), `DeadlineVerifiedAt?`, `DeadlineVerifiedByUserId?` (insan doğrulaması, CT-25), `AgentTitle` ve `AgentDescription?` (ajanın son metni, PK-5 a), `ReviewRequested` (`bool`, PK-5 b), `PendingSlot` (1–21), `ProposedAt`, `UpdatedAt?`,
`Decision` (`Pending` / `Accepted` / `Rejected`), `DecidedAt?`, `DecidedByUserId?`, `RejectReasonCode?`, `RejectReasonText?` (≤ 500; ajan kendi önerisinde okur, SK-24).
Onaycı `Proposal`'a yazılmaz: bekleyen öneride `TaskItem.OfferedToUserId`, karardan sonra `DecidedByUserId`'dir. "Doğrulandı" işareti
resmî son tarihe aittir; tarih yoksa işaret kabul edilmez.
`ClosureSuggestion` alanları: `Reason` (≤ 500), `SuggestedAt`, `AgentUserId`, `DismissedAt?`, `DismissedByUserId?`.

Ret neden kodları: `NotOurs` (Bizim işimiz değil), `AlreadyDone` (Zaten yapıldı), `Duplicate` (Mükerrer),
`InsufficientInformation` (Bilgi yetersiz), `Other` (Diğer).

**Alan adı uyarısı.** `TaskItem` alan adında "Approval" / "Approved" geçemez; bir test bunu ölçer
(`services/Diten.Platform/tests/Diten.Platform.Application.Tests/Tasks/TaskApprovalGateTests.cs:134`).

**İndeks.** `task_items` için iki kısmi tekil indeks ve bir okuma indeksi; işleyici tekillik ihlalini **indeks adıyla** ayırır:

| Anahtar | Koşul | Ne sağlar |
|---|---|---|
| `TenantId + Proposal.AgentUserId + Proposal.ExternalKey` | `Proposal.ExternalKey` türü string (`$type`); silinmiş kayıt **dahildir** | aynı öneri iki kez açılmaz (CT-20) |
| `TenantId + Proposal.AgentUserId + Proposal.PendingSlot` | `Proposal.Decision = Pending` ve `IsDeleted = false` | ajan başına en çok 21 bekleyen (CT-14) |
| `TenantId + Proposal.DecidedByUserId + Lifecycle` (tekil değil) | aynı `$type` koşulu | karar verenin listeleri (§19.2) |

Departman için indeks eklenmez (süzgeçler var olan indeksler üzerinden çalışır; ölçüm gerekirse sonra).

**Üç ek alan** `TaskItem`'a yazılmaz; kiracının **alan tanımı** olarak açılır ve var olan `FieldValues` içinde durur. Kodları **sabittir** (tanımı yönetici açar, kodu buradan alır):
`official_deadline` (`Date`, resmî son tarih), `governing_document` (`Text`, belge numarası), `deadline_rationale` (`Text`, gerekçe). Öneri bunları yalnız koddan tanır.

## 5. Repo Scope

Dosyalar dilim başına. `PA` = `services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks`,
`PD` = `services/Diten.Platform/src/Diten.Platform.Domain`, `PI` = `services/Diten.Platform/src/Diten.Platform.Infrastructure`,
`W` = `frontend/Diten.Web`. "7 resx" = en, tr, fr, es, zh, ar, ru.

| Dilim | Sunucu | Web |
|---|---|---|
| DL-1 | `PD` TaskItem, OrganizationUnit, TaskFieldDiff, TaskFieldChange · yeni `PA/Services/TaskDepartmentCodes.cs`, `PA/Services/TaskDepartmentResolver.cs` · `PA/TaskModels.cs` · CreateTaskItemHandler, TaskItemWriteHandlers, TaskItemMapper, kişi ve pozisyon arama işleyicileri · TenantOrganization sözleşme, doğrulayıcı ve işleyicileri | `Views/Tasks/_Form.cshtml`, `Tasks/form.js`, `Tasks/form-page.js`, `Tasks/api.js` (yalnız yeni hata kodlarının cümlesi; bu dosya toplantı sayfalarında da yüklenir) · `Views/Tasks/_IndexL10n.cshtml` ve `Tasks/index.l10n.js` (21 departman adı; form ve Görev Merkezi buradan okur) · `WorkCenterNext/app.js` (yalnız geçmiş cümlesi, AC-72) · `Views/Organization/OrganizationUnits/Form.cshtml` + JS · yeni `Services/TaskDepartmentOptions.cs` · `TasksIndex`, `TaskTypesIndex`, `OrganizationUnitsIndex` ve `WorkCenterNextIndex` (`AuditFieldDepartment`) 7 resx · `Resources/PageHelpResource` 7 resx (TASKCREATE, TASKEDIT) ve `docs/roadmap/backlog/page-help-ledger.md` |
| DL-2 | TaskTemplate, TaskRecurrenceRule ve komutları · CreateTaskItemFromTemplateHandler, GenerateDueRecurringTasksHandler · `tests/architecture/audit-ledger/Diten.Platform.md` | `_QuickCreateOffcanvas.cshtml`, `WorkCenterNext/quick-create.js`, `WorkCenterNext/app.js` (üç oluşturma yolu) · `Views/Tasks/Templates/_Form.cshtml`, `Views/Tasks/RecurrenceRules/_Form.cshtml` + ViewModel + JS · `Controllers/TaskTemplatesController.cs` ve `Controllers/TaskRecurrenceRulesController.cs` (`ToCreatePayload`, `ToUpdatePayload`: gövdeyi alan alan kurarlar) · 7 resx |
| DL-9 | `Features/Meetings`: MeetingModels, MeetingTaskBridgeCommandHandlers ve komutu · `tests/architecture/audit-ledger/Diten.Platform.md` | `Meetings/task-from-meeting-dialog.js`, onu açan `Views/Meetings/Details.cshtml` ve `Views/Meetings/MinutesEditor/Index.cshtml` (departman listesi), `Views/Meetings/_IndexL10n.cshtml` · `MeetingsIndex` 7 resx |
| DL-3 | TaskWorkItemProvider, WorkAggregationModels · WorkReportModels, WorkReportTally, WorkReportRepository, WorkReportExportSerializer, üç rapor işleyicisi, TasksController | `WorkCenterNext/app.js`, `mock-data.js`, `fixture-contract.js` · `Views/Tasks/WorkReport.cshtml`, `Tasks/WorkReport/index.js` · 7 resx · `Resources/PageHelpResource` 7 resx (WORKCENTER) ve `docs/roadmap/backlog/page-help-ledger.md` |
| DL-4 | TaskFieldDefinition, TaskFieldDefinitionHandlers, TaskFieldDefinitionService, TaskManifestProvider, `PA/TaskModels.cs` · yeni `PA/Services/TaskFieldDefinitionAuditIntent.cs` · `ITaskFieldDefinitionRepository` ve deposu (işlem içi oluştur ve güncelle) · `Contracts/Audit/TransactionOwnedAuditCommands.cs` (iki komut) · `PI/Services/Audit` AuditOutboxProcessor, AuditOutboxWorkerOptions, AuditOutboxRepository ve ileti kaydı (yeniden kuyruğa alma) · API: yeni sağlık denetimi ve sayaç (§19.9) · `tests/architecture/audit-ledger/Diten.Platform.md` | `Views/Tasks/FieldDefinitions/_Form.cshtml` + ViewModel + denetleyici + JS (değişiklik geçmişi dahil) · `Tasks/form.js` · 7 resx |
| DL-5 | yeni öneri komutları, işleyicileri, doğrulayıcıları · yeni `PA/Services/TaskProposalPolicy.cs` (onaycı, devralma, birim sınırı, bekleyen sınırı sabiti) · yeni `PA/Services/TaskRequesterPolicy.cs` (CT-17) ve onu soran yerler (§19.2 listesi) · AcceptTaskItemHandler, DeclineTaskOfferHandler (bekleyen öneriyi reddeder) · TaskWriteGate, yeni `PA/Services/TaskProposalVisibility.cs` (CT-24) · TaskReadAccessPolicy (karar verenin okuması; hedefe kapalılık), WorkReportRepository ve üç rapor işleyicisi (aynı kural süzgeçte), TaskRequestService ve TaskItemMapper (onaycı ajana verilmez) · TaskWorkItemProvider (yalnız liste kaynağı, bekleyen öneride düğme kapatma ve servis hesabına dönen yanıtta kişi adı ve kimliğini boşaltma, CT-28), GetTaskMentionCandidatesHandler (servis hesabına boş liste), TaskCommentHandlers (yorum bildiriminin alıcıları), TaskRequestHandlers · WorkItemsController (kapı), GlobalExceptionHandler (kapının 403'ü) · TaskTransitionCodes, TasksController, TaskNotificationService (onay anında var olan atama bildirimi) · `ILineManagerResolver` ve `LineManagerResolver` (pozisyondan soran yöntem), TaskSeatDirectory (birimin etkin koltuk sahipleri) · `ITaskAssignmentScopeResolver` (verilen kişi için soran yol) · izin sorusu istemcisi (kendi servis kimliğiyle) · yeni çağıran kimliği dikişi, ajan kimliği istemcisi ve servis hesabı kapısı · `PI` şema bildirimi, depo · **AuthService:** §5.2 | — |
| DL-6 | TaskWorkItemProvider (öneri bloğu, eylemler), TaskWorkItemActionDispatcher | `WorkCenterNext/app.js`, `mock-data.js`, `task-detail-resolver.js`, `fixture-contract.js` · 7 resx |
| DL-7 | TaskNotificationService, `PA/Services/TaskEmailContent.cs` (departman adı), TaskManifestProvider, `PI` NotificationTemplateSeed, NotificationEventSeed · TaskDueSoonSweepJob (doğrulanmamış tarih adımı, AC-69) | 7 resx (olay adı) |
| DL-8 | kapanış önerisi komutları, TaskCommentHandlers (iç uç sorusu, ajan işareti), servis hesabı kapısının açık listesi, TaskWorkItemProvider | `WorkCenterNext/app.js` · 7 resx |

### 5.1 Görev açma yolları (kodda sayıldı)

Sunucuda `new TaskItem` **tek** yerdedir
(`services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/Handlers/CommandHandlers/CreateTaskItemHandler.cs:379`).
Ona gelen yollar:

| no | Yol | Bugün | Bu paketle | Dilim |
|---|---|---|---|---|
| Y-1 | Tam sayfa form | `form-page.js` | alan sorulur | DL-1 |
| Y-2 | Hızlı görev paneli | `quick-create.js` | alan sorulur | DL-2 |
| Y-3 | Alt görev paneli | `app.js` ~6073 | alan sorulur; üst görevden dolu gelir | DL-2 |
| Y-4 | Hızlı alt görev satırı | `app.js` ~9134 | sorulmaz; üst görevden miras | DL-2 |
| Y-5 | Ajanda / not üzerinden kendime görev | `app.js` ~10134 | sorulmaz; kişinin biriminden | DL-2 |
| Y-6 | Toplantı (hazırlık, gündem, karar: üç an, tek komut) | `MeetingTaskBridgeCommandHandlers.cs` ~206 | pencerede sorulur | DL-9 |
| Y-7 | Şablondan görev | `CreateTaskItemFromTemplateHandler.cs` | şablondan | DL-2 |
| Y-8 | Yinelenen kural, şablonlu | `GenerateDueRecurringTasksHandler.cs` ~196 | kural, yoksa şablon | DL-2 |
| Y-9 | Yinelenen kural, şablonsuz | aynı dosya ~212 | kural, yoksa birim | DL-2 |
| Y-10 | Gateway üzerinden doğrudan `POST /api/v1/tasks` (mobil / dış çağıran) | `gateway/Diten.ApiGateway/ocelot.json:2087` | sunucu doldurur (§12) | DL-1 |
| Y-11 | Ajan önerisi | yok | yeni uç | DL-5 |

Modül köprüsünden (CRM, MDM ve benzeri) `TaskItem` açılmaz; onlar yalnız iş kalemi gösterir. Web'de şablondan görev açan
bir istemci işlevi vardır (`frontend/Diten.Web/wwwroot/assets/js/Tasks/api.js:646`), onu çağıran ekran bulunamadı.

### 5.2 DL-5'in Auth dosyaları ve sabit test kayıtları

Üretim: `ExplicitGrantOnlyPermissions.cs` (tek anahtar), `AgentPermissionCeiling.cs` (MOD-0360-FU04 DL-1 kurar; tek anahtar), `ServiceIdentityTokenAudiencePolicy.cs` (yeni hedef adı ve `Diten.Platform` için **tek** yeni satır) ve `services/Diten.AuthService/src/Diten.AuthService.Api/Controllers/InternalUsersController.cs`:
yeni salt okunur uç `GET /internal/users/permission-check?tenantId=&permission=&ids=` ve sorgusu. Sorulan her kimlik için yalnız `evet` ya da `hayır` döner; ad, durum, hesap türü ve neden dönmez (CT-23). Bir çağrıda en çok 50 kimlik; fazlası 400. Kimlikler ve sonuç günlüğe yazılmaz.
**Kimlik (PK-6):** çağıran, Platform'un kendi servis kimliğiyle alınmış ve bu uca hedeflenmiş belirteci taşır; kiracı belirteçtekiyle aynı değilse 403. `X-Internal-Api-Key` bu uçta **geçmez**. Eşleşme tablosu kapalıdır (`services/Diten.AuthService/src/Diten.AuthService.Application/Features/ServiceIdentityTokens/ServiceIdentityTokenAudiencePolicy.cs:31-39`);
yeni satır kendi onayı olan bir kod değişikliğidir (örnek: MOD-0033-FU05) ve DL-5 kodu başlamadan onaylanır. Alıcı tarafın belirteç doğrulaması da DL-5'in Auth dosyalarındadır.
İzin, girişte belirtece yazılanla **aynı** işlevlerden hesaplanır (`services/Diten.AuthService/src/Diten.AuthService.Application/Features/Auth/Handlers/CommandHandlers/LoginCommandHandler.cs:246-257`). Sorulabilecek anahtar listesi kapalıdır: yalnız `platform.tasks.assign`. `TA` =
`services/Diten.AuthService/tests/Diten.AuthService.Application.Tests`. "Beklenen" kod okunarak çıkarıldı, test koşulmadı.

| Sabit kayıt | Beklenen değişiklik | Neden |
|---|---|---|
| `TA/Users/AccountKindTests.cs` (tam sayı; test adı da sayıyı taşır, 2026-12-30'da 20) | **+1 satır**, sayı bir artar | yeni anahtar yalnız açıkça verilir |
| `AgentPermissionCeilingTests` (MOD-0360-FU04 AC-42) | **+1 anahtar** | ajan bu anahtarı kullanabilmelidir |
| `TA/Roles/DefaultRolePermissionTemplateTests.cs` | **+1 test**: anahtar hiçbir varsayılan role gitmez | `platform.tasks.requests.create` örneği (`:738-755`) |
| `TA/ServiceIdentityTokens/ServiceIdentityTokenAudiencePolicyTests.cs` | **+1 eşleşme** (ve yeni hedef adı); öteki eşleşmeler aynı | izin sorusu ucunun servis kimliği (PK-6) |
| `TA/Operational/ProductIdentityEntitlementReconciliationCommandContractTests.cs`: kapalı yazıcı listesi ve `AddPersistence` özeti | **0 satır**, özet aynı | sabit liste değişikliği depo çağrısı ve kayıt eklemez |
| `TA/Authorization/permission-scope-baseline.csv` | **0 satır** | dosya yalnız `DataSeeder`'ın ektiği anahtarları taşır; hiçbir `platform.tasks.*` anahtarı orada ekilmez, Platform manifestinden gelir. Satır eklenirse test "artık ekilmiyor" diye düşer |
| `TA/Authorization/AccessGovernanceManifestSeedParityTests.cs`, `ApiOnlyKeys` | **0 satır** | yalnız `access-governance` modülünün ekilen anahtarlarını sayar |

Yedisi da DL-5'in kapsamındadır. Kural: satırlar **elle ve gerekçesiyle** eklenir, liste yeniden üretilmez, var olan satır değişmez; dilim onayı sahip düzeltmesi
sayılır. "0 satır" yazan bir kayıt kırmızı olursa dilim **durur** ve fark Auth sahibine yazılır. DL-4'ün anahtarı Auth dosyasına dokunmaz.

## 6. Protected Paths

- `gateway/Diten.ApiGateway/ocelot.json`: dokunulmaz (§15).
- `.antigravity/**`, `_Layout.cshtml`, arşiv: dokunulmaz.
- `services/Diten.AuthService/**`: yalnız DL-5'te ve yalnız §5.2'deki dosyalar, sahibinin onayıyla.
- `execution/portfolio/delivery-capability-packs/DCP-005-task-document-reference.md`: dokunulmaz (PK-1).
- Sınıflandırma kartının notu (`ClassificationNotEnforcedHint`): metni değişmez (SK-4).

## 7. Dependencies

| Dilim | Neye bağlı | Durum |
|---|---|---|
| DL-1 | iki yeni departman kodu ; `app.js` için MOD-0024-FU02 ile sıra | kapandı (SK-12, PK-1); sıra yazıldı: bu paket önce (PK-9) |
| DL-2, DL-3 | DL-1 (ana dalda); `app.js` ve `quick-create.js` için MOD-0024-FU02 ile sıra | #584 ve #592 birleşti; sıra yazıldı: bu paket önce (PK-9) |
| **DL-9** | DL-1; Toplantı modülünün `Features/Meetings` ve toplantı pencerelerine dokunan işleri ana dalda (PK-9 b) | **bekliyor**; zamanı ayrıca bildirilir. DL-1, DL-2 ve DL-3 bunu beklemez |
| DL-3, DL-6 | MOD-0024-FU01: aynı `TaskWorkItemProvider` ve projeksiyon. FU01'in sunucu sekme kuralı önce birleşirse öneri kuralı **iki yere** (tarayıcı ve sunucu) yazılır; sonra birleşirse FU01 kendi dalında alır. | FU01 bu tabanda `draft` |
| DL-4 | başka dilime bağlı değil. Denetim giden kutusu ortak altyapıdır; dokunuşu GMG-ERP onayında adıyla geçer (§18). İşlem, kopya kümesi olan Mongo ister; bugün abonelik ve kayıt kodu komutları da ister | A-8 kapandı (PK-4) |
| **DL-5** | **MOD-0360-FU04 DL-1 + DL-2:** oturum anahtarında yalnız hesap türü (`account_kind`); GOAL numarası, ajan kodu, sahibi ve öneri gönderebileceği **birim listesi** Auth'un iç ucundan. DL-5 hesap türünü ve ajan bilgisini bu iki kaynaktan sorar | **bekliyor**: iki dilim ana dala girince |
| DL-5 | DL-1 (departman) ve DL-4 (resmî son tarih alanı; "doğrulandı" işareti ona aittir) | — |
| DL-5 | A-20 (hesap etkin mi sorusu), A-23 (sahibin kendi onayında atama izni) | yanıt bekliyor |
| DL-5 | izin sorusu ucunun yeni servis kimliği satırı (PK-6) | ayrı onay bekliyor |
| DL-5 | DL-9 ile aynı dosya: `MeetingTaskBridgeCommandHandlers` (gözden geçirme toplantısı, §19.2); PK-9 b burada da geçerlidir | DL-9'dan sonra |
| DL-6 | DL-5; onay akışına göre yenilenmiş çizim | çizim yok |
| DL-7, DL-8 | DL-5; DL-7 ayrıca A-21 (bildirimin alıcısı) | A-21 yanıt bekliyor |

**Engel neyi durdurur.** DL-1 … DL-4 ve DL-9 ajandan bağımsızdır; başlama sırası ve koşulları §22.2'dedir. DL-5 ve sonrası, ajan hesabı paketi bilgiyi
verene kadar başlamaz. DL-5 çağıranın hesap türünü oturum anahtarındaki `account_kind` alanından okur.

**Auth kod sırası (PK-3).** Tek öneri: FU36 → Ö-3 dizin çifti → MOD-0017-FU02 DL-0 → MOD-0360-FU03 → MOD-0017-FU02 DL-1 → MOD-0360-FU04 DL-1 → DL-2 →
**bu paketin DL-5'i** → MOD-0360-FU04 DL-3 ve sonrası. DL-2'den önce olamaz (hesap türü ve iç uç oradan gelir); DL-3'ü beklemesi gerekmez. Kural: aynı anda tek Auth
kod dalı; sonraki dal ana dalı alıp başlar. MOD-0024-FU04 DL-4 aynı üç Auth dosyasına dokunur ve DL-5'ten sonradır.

**MOD-0024-FU04 ile sözleşme.** O paketin istedikleri ve buradaki yeri: 21 sınırı AC-44 · kanıt metni, isteğe bağlı tarih ve işaret AC-45 · yineleme AC-28 · onaycının ajana verilmemesi AC-54.
O paketin r12 sürümü (`f066fa75`) r6 ile uyumludur. r7 ve r9 … r17'nin getirdiği ve o pakette **yazılması gereken** (bu paket yazmaz, bildirilir):

- Yinelenen anahtar silinmiş bir öneriye aitse yanıt 409 `TASK_PROPOSAL_DECIDED`'dır; ilk öneri dönmez.
- Sabit alan kodları §12.1'dedir. Kiracıda tanım yoksa resmî son tarih taşıyan öneri 400 alır; araç bunu önceden `functions` gibi bildirebilir.
- `workitem_add_note`: ajan kimliği okunamazsa 503, sahibi ayrılmışsa 403 (DL-8, AC-57).
- `came_back`: onaylanmış öneriden doğan iş geri verilince onaycıya döner (SK-23). O paketteki "sahip yanıtı bekleniyor" kaydı düşer.
- Ret: ajan kendi önerisinde `RejectReasonCode` yanında `RejectReasonText`'i de okur (SK-24). Araç onu **ayrı alanda, veri olarak** verir; insan yazısıdır, talimat sayılmaz.
- Ajanın kendi son metni `Proposal.AgentTitle` / `AgentDescription`'dır (PK-5 a); o paketin metin kuralı buradan okur.
- `review_required` yalnız `reviewRequired` işaretidir; gözden geçireni onaycı seçer (PK-5 b).
- `official_deadline_status` ajanın beyanıdır; insan doğrulaması ayrı alandadır (CT-25).
- `task_type`, `start_at`, `estimate_hours` ve `tags` §12.1'de karşılanır. Resmî son tarih gönderilirken `governing_document` ve `deadline_rationale` zorunludur; o paketin §3.3 tablosuna ikisi de yazılır. `checklist` ve `watcher_keys` taşınmaz, 400 alır.
- `country`, `product` ve `procedure` bu uçta **yoktur**, gönderilirse 400 alır. MOD-0024-FU04'ün yazma dilimi (DL-5) yazılmadan önce iki tablo (o paketin §3.3'ü ile buradaki §12.1) eşitlenir.
- `comments` içindeki `author_key`: öneriden doğan işte insan yorumunda boş döner, karardan sonra da (CT-28). `watcher_keys` de bu işte boş döner (§14).
- Geri verilen iş onaylayandayken `owner_key` ve `proposed_assignee_key` boş döner; `came_back` doğrudur (CT-28).
- Onaycı bulunamadığında ve izin sorusu yanıtsız kaldığında ajana dönen kodlar farklıdır: ilki kalıcı rettir ve nedeni yazar (409, SK-26), ikincisi 503 (yeniden dene).

**Haber verme (SK-20).** Bağlayıcı canlıda açıldıktan sonra §10'daki ajan uçlarında, alanlarında ya da hata kodlarında ajanı kıran değişiklik Goal Hub'a 30 gün önceden yazılır.
Yeni isteğe bağlı alan ve güvenlik düzeltmesi beklemez (MOD-0024-FU04 KR-8 ile aynı). Bildirimi kimin göndereceği kararda yoktur; öneri: ürün sahibi. Değişikliği yazan dilim, tarihini PR'a yazar.

**Eski istemci ve mobil etkisi.** Zorunlu alan, alanı bilmeyen çağıranı **kırmaz**: sunucu birimden doldurur, dolduramazsa
ilk dönemde boş kaydeder (§12, "sıkı kural" anahtarı). Mobil uygulama da aynı kurala girer (Y-10).

## 8. Runtime Constraints

- **Kiracı.** Departman çözücü birim, pozisyon ve kural kayıtlarını yalnız kiracı süzgeçli depolardan okur. Öneri okuma ve
  yazmada başka kiracı 404 alır.
- **Güncelleme çakışması.** Onay, ret, düzeltme ve kapanış önerisi `ExpectedVersion` ile çalışır; eski sürüm 409 alır.
  Böylece insan, ajanın az önce değiştirdiği öneriyi görmeden onaylayamaz.
- **Eski belge.** Yeni alanların hiçbiri için göç yazılmaz; alanı olmayan belge olduğu gibi okunur.
- **Yinelenen görev süpürmesi.** Departman bulunamazsa görev **yine üretilir** (alan boş, uyarı günlüğü). Reddetmek dönemi
  tüketir ve görev bir daha üretilmez.
- **Test çiftleri.** `Proposal` değişmez kayıt olmalıdır: test deposu görevi özellik özellik kopyalar, değişebilen gömülü
  nesne iki kopyada ortak kalır ve sürüm testlerini yanlış yeşil yapar.
- **Bekleyen sınırı.** Sıra: yineleme denetimi → 21 sınırı → yazma. Boş en küçük numara denenir; numara çakışırsa liste yeniden okunur, en çok 21 kez.
  Sınır dolu ajanın **var olan** önerisi yinelenirse sınır hatası değil, ilk öneri döner. Sınır günlük değildir.
- **Ajan kimliği.** Her öneri, düzeltme, kapanış önerisi **ve notta** (DL-8) iç uca sorulur; yanıt önbelleğe alınmaz. 404, kodu ne olursa olsun, 403'tür; 503 ve zaman aşımı 503'tür.
- **Aday bilgisi okunamazsa** (izin ya da hesap sorusu): 503; öneri açılmaz, kimsenin kutusuna düşmez. Yanıt önbelleğe alınmaz. "Hayır" alan hedefse 400, onaycı adayıysa atlanır. Birimde aday 50'den çoksa çağrı bölünür; bir parça yanıtsızsa sonuç yanıtsızdır. İstemci hatayı boş listeye ya da "hayır"a çevirmez.
- **Doğrulayacak kişi (CT-25).** Bu soru öneri açmadaki gibi 503 üretmez: hesabın etkin olup olmadığı okunamazsa hak onaylayanda kalır ve görev okunur. Onaydan sonra ve yalnız tarih doğrulanmamışken, onaylayan ile son yeniden atayan tek çağrıda sorulur; listede çağrı 50 kimlikte bölünür. Soru A-20'dedir; atama izni sorusu bunun yerine kullanılmaz.

## 9. Layout & Shell Contract

Yeni sayfa yok. Dokunulan sayfaların kabuğu değişmez: kiracı sayfaları bugünkü `Layout` satırlarını (`_LayoutTenantShell`)
korur. `_Layout.cshtml` kullanılmaz ve değişmez.

Ekran ikonları ve renkleri: departman `bx-buildings`, ajan `bx-bot`; birincil renk kabuğun değişkeninden gelir.
Sağdan sola dilde (ar) LAB-013 ve 013-0042 gibi kodlar yönleri bozulmadan yazılır (`<bdi>`).

## 10. Backend File Convention

Klasör ve adlar Tasks modülünün bugünkü düzenini izler: `Commands/`, `Handlers/CommandHandlers/`, `Handlers/QueryHandlers/`,
`Validators/`, `Services/`, DTO'lar `TaskModels.cs`. Komut kayıt (`sealed record`), işleyici adı `{Fiil}{Nesne}Handler`,
doğrulayıcı adı `{Fiil}{Nesne}Validator`.

Yeni uçlar (`TasksController`):

| Uç | Komut | İzin | Çağıran |
|---|---|---|---|
| `POST /api/v1/tasks/proposals` | `CreateTaskProposalCommand` | `platform.tasks.proposals.create` | yalnız servis hesabı |
| `PUT /api/v1/tasks/{id}/proposal` | `UpdateTaskProposalCommand` | `platform.tasks.proposals.create` | yalnız öneren ajan |
| `POST /api/v1/tasks/{id}/proposal/approve` | `ApproveTaskProposalCommand` (`reviewRequired`, `reviewerUserId`; §12) | `platform.tasks.assign` (sahibin kendi işinde A-23) | onaycı (CT-18) |
| `POST /api/v1/tasks/{id}/proposal/reject` | `RejectTaskProposalCommand` | `platform.tasks.update` | onaycı (CT-18) |
| `POST /api/v1/tasks/{id}/proposal/take-over` | `TakeOverTaskProposalCommand` | `platform.tasks.assign` | kapsamı hedefi içeren kişi; hedefin kendisi ve servis hesabı değil |
| `POST /api/v1/tasks/{id}/proposal/verify-deadline` | `VerifyTaskProposalDeadlineCommand` | `platform.tasks.update` | doğrulayacak kişi (CT-25; son yolda ayrıca `platform.tasks.assign` ve kapsam); servis hesabı değil |
| `POST /api/v1/tasks/{id}/closure-suggestion` | `SuggestTaskClosureCommand` | `platform.tasks.proposals.create` | öneren ajan |
| `POST /api/v1/tasks/{id}/closure-suggestion/dismiss` | `DismissTaskClosureSuggestionCommand` | `platform.tasks.update` | görevi taşıyan |

**Onaydan sonra yeni uç yoktur:** kişi var olan `accept`, havuz var olan `claim`, bitirme var olan `complete` ucudur.
**Onaydan önce** görev üstündeki bütün yazmalar 409 `TASK_PROPOSAL_DECISION_REQUIRED` döner. Kural yazma kapısındadır (`services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/Services/TaskWriteGate.cs`): bekleyen öneride `Change` ve
`Administer` türleri kapalıdır; düzenleme, alt görev, kontrol listesi, ek, bağımlılık, planlama, başlatma, gözden geçirme, süre ve toplantı köprüsü böylece kapanır. Kendi denetimini taşıyan dört yol aynı
işlevi kendisi sorar: `accept` (talep dalı), `decline`, `withdraw`, `offer` (`services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/Handlers/CommandHandlers/TaskRequestHandlers.cs`).
Açık kalanlar: onay, ret, devralma, tarih doğrulama, ajanın düzeltmesi, silme (tekli ve toplu; kapıda kendi türünü alır, bugünkü izniyle), yorum ve kişisel işaretler (not, erteleme, sabitleme). Silinen öneri 21 sınırında
sayılmaz, anahtarı yeniden kullanılamaz (CT-20).
Onaycı da yorum yazabilir: yazma kapısındaki "önce yanıtla" kuralı bekleyen öneride `Comment` türünü kapatmaz; insan talebinde bugünkü gibi kapatır.

DTO kuralı: var olan kayıtlara yeni alanlar **sona ve isteğe bağlı** eklenir.

## 11. Frontend File Contract

Yeni görünüm dosyası yok. Bileşen kuralları:

- **Departman seçimi (Y-1, Y-2, Y-3, Y-6):** select2, zorunlu, `Atama` kartında kişiden sonra. Alt metin: "Biriminizden
  geldi" / "… biriminden geldi" / "Pozisyonun biriminden geldi" / "… birimi belli değil. Departmanı siz seçin." Elle
  değişince "Birimden gelen: … / Geri al". Kişi değişirse: kullanıcı elle değiştirmediyse alan yeniden dolar;
  değiştirdiyse seçimi korunur, alt metin yeni birimi gösterir.
- **Zorunlu departman denetimi yalnız kendi ekranındadır (PK-9 a):** tam sayfada `Tasks/form-page.js`. Ortak `validateDraft` departman aramaz; ortak `buildCreatePayload`, taslakta departman yoksa `departmentCode` anahtarını **hiç yazmaz** (boş metin ya da null da yazmaz).
- **Geçmiş satırı:** departman değişikliği alanın ve iki departmanın **adını** okuyucunun dilinde yazar; kod görünmez. Boş ya da listede olmayan değer için var olan `AuditFieldEmpty` metni kullanılır.
- **Şablon ve kural formu:** formda boş bırakılan departman gövdeye **boş metin** olarak yazılır, null olarak değil: form bağlayıcısı boş alanı null okur, sunucu ise null'ı "dokunma" sayar (§12).
- **Düzenleme sayfası:** atama alanları bugünkü gibi gizli kalır (`frontend/Diten.Web/Views/Tasks/_Form.cshtml:138`);
  departman bu gizli bloğun **dışında** durur, yoksa SK-2 çalışmaz.
- **Görev Merkezi listesi:** bekleyen öneride "Ajan önerisi" rozeti; departman etiketi yalnız doluysa.
- **Görev Merkezi tablosu:** "Departman" sütunu Başlık'tan hemen sonra (çizim C). Sütun numaraları kayar: görünürlük
  dizisi iki yerde (`app.js:232`, `app.js:11256`), sütun menüsü (`app.js:1468`) ve dışa aktarma listeleri (`app.js` ~7103) birlikte
  değişir.
- **Süzgeç:** Departman çoklu seçim; son seçenek "Belli değil" (SK-10).
- **"Ajan önerisi" süzgeç çipi:** sayısı sıfırsa çizilmez; var olan davranış (`frontend/Diten.Web/wwwroot/assets/js/WorkCenterNext/app.js:1333-1339`).
- **Sekme:** bekleyen öneri **onaycının Gelen Kutusu**'nda durur; önerilen kişide ve havuzda görünmez. Onayladığı iş onaycının **Başlattıklarım**, reddettiği öneri **Geçmiş** sekmesindedir. Onaydan sonra iş bugünkü yerine düşer:
  kişide Gelen Kutusu, havuzda Havuz. Bugün `pendingOffer` Havuz'a gider
  (`frontend/Diten.Web/wwwroot/assets/js/WorkCenterNext/mock-data.js:234`); kural yalnız **öneriler** için değişir, insan
  talepleri bugünkü yerinde kalır.
- **Detay:** "Ajan önerisi" bilgi kartı solda (öneren ajan, sahibi, GOAL numarası, önerilen kişi ya da havuz, kanıt metni, resmî son tarih
  ve durumu ("Resmî tarih" maddesi), öneri tarihi); "Onayla ve ata" ile "Reddet" **yalnız** sağdaki işlem kartında (SK-1). Devralabilecek kişiye aynı kartta tek düğme: "Devral". Onaydan
  sonra kart tek satıra iner: "LAB-013 önerdi, 12 Ocak'ta … onayladı."
- **Durum şeritleri:** "Öneri 10:42'de güncellendi. Son hâlini görüyorsunuz." · "Bu öneriyi … 10:47'de onayladı." ·
  "Bu öneri reddedildi. Neden: …"
- **Ret penceresi:** neden seçimi + açıklama; açıklama yalnız "Diğer"de zorunlu. Açıklama kutusunun altında, yazmadan önce görünen not: "Seçtiğiniz nedeni ve bu açıklamayı ajan da görür. Kişisel bilgi yazmayın." (SK-24)
- **Resmî tarih (PK-5 c):** insan doğrulayana kadar tarihin yanında "Doğrulanmadı" ve "Doğrulayacak: {ad}" yazar; ajan işaretlediyse altında "Ajan doğruladığını bildirdi". Etiket görev listesinde ve detayda, onaydan **sonra da** görünür; bilgi kartı tek satıra inince kaybolmaz.
  Doğrulayacak kişiye tek düğme: "Tarihi doğruladım". Sonra: "Doğrulandı, {ad}, {tarih}". Onaylayanın da son atayanın da hesabı kapalıysa ya da son atayan yoksa: "Doğrulayacak: atama yetkisi olan yönetici" (CT-25); düğme o durumda atama izni ve kapsamı olan kişiye çizilir (önerilen kişi, önerilen havuzun üyesi, işi tutan ve servis hesabı hariç). Birimde böyle biri de yoksa etiket "Doğrulanmadı" kalır, "Doğrulayacak" satırı çizilmez.
  Resmî tarih bitiş tarihinden **önceyse** onay penceresinde ve detayda uyarı: "Resmî son tarih, bitiş tarihinden önce." Gün olarak karşılaştırılır; işlemi durdurmaz (PK-8).
- **Onay penceresi (PK-5 b):** ajan gözden geçirme istediyse "Gözden geçiren" seçimi açılır; onaycı kişi seçer ya da "Gözden geçirme gerekmiyor"u işaretler. Bitiş tarihi resmî tarihle aynı ve tarih doğrulanmamışsa pencere bunu söyler (CT-26).
- **Alan tanımı, "Kim değiştirebilir" kartı (PK-4):** son beş değişiklik: kim, ne zaman, neyden neye. Eski değişikliği olmayan tanımda bölüm çizilmez.
- **Kapanış önerisi:** sarı kutu, "Tamamla" ve "Henüz bitmedi". "Tamamla" var olan tamamlama akışını açar; onay, kontrol
  listesi ve kapanış nedeni kuralları atlanmaz.
- **İş Raporu:** kırılım seçeneği "Departman", süzgeç "Departman"; "Belli değil" grafikte en altta. Bekleyen öneri "açık", reddedilen "iptal" sayılır (SK-9).

## 12. Validation Rules

| Alan | Kural | Yanıt |
|---|---|---|
| `departmentCode` (oluştur) | null → sunucu doldurur; "" → red; listede yoksa red | 400 `TASK_DEPARTMENT_REQUIRED` / `TASK_DEPARTMENT_INVALID` |
| `departmentCode` (güncelle) | null → dokunma; "" → red; listede yoksa red | aynı |
| Kod okuma | baş/son boşluk ve küçük harf düzeltilir; **sayı metni kabul edilmez** | 400 `TASK_DEPARTMENT_INVALID` |
| Şablon departmanı | null → kabul, değer değişmez (yenide boş); "" → red; listede yoksa red. Form her zaman sorar (SK-5) | 400 `TASK_DEPARTMENT_REQUIRED` / `TASK_DEPARTMENT_INVALID` |
| Kural ve birim departmanı | isteğe bağlı; "" temizler, null dokunmaz | listede yoksa 400 |
| Öneri isteği | alan tablosu §12.1 | 400 `TASK_PROPOSAL_INVALID`; hangi alan olduğu yazılır |
| Öneri: bekleyen sayısı | ajan başına en çok 21 (CT-14) | 409 `TASK_PROPOSAL_PENDING_LIMIT`; sınır ve bekleyen sayısı yanıttadır |
| Onay: onaycının atama hakkı | bugünkü atama denetimi (CT-13) | bugünkü yanıtlar (403; 400 `TASK_ASSIGNEE_NOT_ASSIGNABLE` ailesi); öneri beklemede kalır |
| Öneri: hedef kişi | aktif pozisyonu ve ulaşılabilir hesabı olmalı (taleplerdeki kural) | taleplerdeki yanıt |
| Öneri: hedef ya da onaycı adayı servis hesabı | hedefse red; onaycı adayıysa atlanır (CT-19) | 400, "ulaşılamayan kişi" ile aynı yanıt |
| Öneri: hedefin birimi | ajana tanımlı birimlerden biri ya da onun altı (CT-11); açarken ve hedefi düzeltirken | 403 `TASK_PROPOSAL_TARGET_NOT_ALLOWED` |
| Ret nedeni | beş koddan biri; `Other` ise açıklama zorunlu | 400 `TASK_PROPOSAL_REASON_REQUIRED` |
| Onay: gözden geçiren | ajan istediyse onaycı kişi seçer ya da `reviewRequired: false` gönderir; seçilen kişi bugünkü gözden geçiren kuralına uyar, servis hesabı ve önerilen kişi olamaz | 400 `REVIEW_REVIEWER_REQUIRED` (bugünkü kod); öneri beklemede kalır |
| Tarih doğrulama | resmî son tarih doluyken; doğrulayacak kişi (CT-25) | tarih yoksa 400 `TASK_PROPOSAL_INVALID`; başkası 403, okuyamayan 404 |
| Kapanış önerisi gerekçesi | zorunlu, ≤ 500 | 400 `TASK_CLOSURE_SUGGESTION_INVALID` |
| `editPermission` (alan tanımı) | null → dokunma; "" → kısıt kalkar; `platform.tasks.*` listesinden | 400 `TASK_FIELD_PERMISSION_INVALID` |
| `requiredWhenFieldCode` | var olan, etkin, kendisi olmayan alan | 400 |

### 12.1 Öneri isteğinin alanları

Hepsi baştaki ve sondaki boşluk atılarak ölçülür; tabloda olmayan alan gönderilirse 400. Düzeltmede gönderilmeyen alan değişmez; `externalKey` düzeltilemez.

| Alan | Zorunlu | Kural |
|---|---|---|
| `externalKey` | evet | 1–60; harf, rakam, `.`, `_`, `-` |
| `title` | evet | 1–200 (bugünkü görev sınırı) |
| `description` | hayır | ≤ 4000 (bugünkü görev sınırı) |
| `departmentCode` | evet | 21 koddan biri |
| `targetUserId` / `targetPositionId` | tam biri | kişi ya da havuz; birim sınırı CT-11 |
| `evidenceText` | evet | 1–300 (SK-15) |
| `priority` | hayır | yoksa bugünkü varsayılan |
| `dueAt` | hayır | tarih (SK-15) |
| `officialDeadline` → `official_deadline` | hayır | tarih |
| `governingDocument` → `governing_document` | resmî son tarih doluysa | 1–200 |
| `deadlineRationale` → `deadline_rationale` | resmî son tarih doluysa | 1–2000 (bugünkü alan sınırı) |
| `officialDeadlineVerified` | hayır | `true` / `false` / yok; yalnız resmî son tarih doluyken; ajanın beyanıdır (CT-25) |
| `reviewRequired` | hayır | `true` / `false`; yoksa `false`. Gözden geçirenin adı istekte **yoktur**, gönderilirse 400 |
| `taskTypeCode` | hayır | var olan **etkin** görev türü kodu; değilse 400 `TASK_PROPOSAL_INVALID`. Yalnız ajan önerisi ucunun yeni kuralıdır; insanın görev açma kuralı değişmez |
| `startAt` | hayır | geçerli tarih |
| `estimateHours` | hayır | ≥ 0 |
| `tags` | hayır | bugünkü sınır |

Ajan adı, GOAL numarası, onaycı, durum ve bekleyen numarası istekte **yoktur**; sunucu yazar.

**Kiracıda tanım yoksa.** Üç koddan biri tanımlı değilse, etkin değilse ya da türü §4'tekinden farklıysa: o alanı taşımayan öneri açılır; taşıyan öneri 400 `TASK_PROPOSAL_INVALID` alır ve yanıt alanı
adıyla söyler. Değer sessizce atılmaz, tanım kendiliğinden açılmaz.

**Doldurma sırası (sunucu).** İstekteki değer → (alt görevse) üst görevin departmanı → yinelenen kuralın → şablonun → atanan
kişinin ya da havuz pozisyonunun biriminin varsayılanı → bulunamadı. Şirketler arası talepte alıcının birimi gönderene
**söylenmez**; alan boş gelir ve gönderen seçer.

**"Sıkı kural" anahtarı.** `Tasks:Department:RequireResolved`, varsayılan **kapalı**. Kapalıyken bulunamadı → görev boş
departmanla açılır, günlük yazılır. Açıkken → 400 `TASK_DEPARTMENT_REQUIRED` (yinelenen görev süpürmesi hariç). Web formu
iki durumda da departmansız kaydetmez. Birimlerin varsayılanları dolunca açılır (SK-7). Bu paketin hiçbir dilimi anahtarı açmaz (PK-9 a).

**Sayı metni neden yazıldı.** Var olan okuyucu `Enum.TryParse` kullanır
(`services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/Services/TaskTypeRules.cs:59`); bu işlev "99" gibi sayıları
da kabul eder (kod okuması; çalıştırılmadı). Departman kontrolü ada göre yapılır.

**Yazamadığı alanı gören kişi.** Sunucu, yazma izni olmayan alanı içeren isteği tümüyle reddeder, gönderilmezse eski değeri
korur (`services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/Services/TaskFieldDefinitionService.cs:120`, `:193`).
Bu yüzden form bu alanı salt okunur çizer **ve göndermez**. Formun bunu bilmesi için tanım listesi, çağırana göre `canEdit`
döner.

## 13. Failure Path to Verify

| Durum | Beklenen |
|---|---|
| Aynı ajan + aynı dış anahtar ikinci kez (eşzamanlı dahil) | Tek kayıt; ikinci çağrı 200 ile ilkinin kimliğini ve durumunu alır. İlki **silinmişse** 409 `TASK_PROPOSAL_DECIDED` |
| Onay ve ret aynı anda gönderilir | Biri 204, diğeri 409; tek karar kalır |
| Onaylanmış havuz işini iki kişi aynı anda alır | bugünkü kural: biri 204, diğeri 409 |
| Ajan düzeltirken onaycı onaylar | Sürümü eski olan 409 alır; onaycı yeni hâli görür |
| Ajan karardan sonra düzeltmek ister | 409 `TASK_PROPOSAL_DECIDED` |
| Ajan onay / ret / accept / claim / assign / complete / cancel / delete çağırır | 403 `TASK_AGENT_ACTION_FORBIDDEN`; izinleri ne olursa olsun |
| İnsan hesabı öneri ucunu çağırır; hesap türü bilinmiyor | 403 (kapalı-başarısız) |
| Ajan, tanımlı birimlerinin dışına öneri açar ya da birim listesi boştur | 403 `TASK_PROPOSAL_TARGET_NOT_ALLOWED`; görev oluşmaz |
| Ajan kimliği ya da birim listesi okunamıyor | 503; görev oluşmaz (kapalı-başarısız) |
| İç uç 404 der: ajan değil, hesabı kapalı ya da **sahibi ayrılmış** (SK-18) | 403; görev oluşmaz. Bekleyen önerileri durur, onaycı karar verebilir (CT-15) |
| 21 öneri beklerken 22. öneri; 20 beklerken aynı anda iki öneri | 409 `TASK_PROPOSAL_PENDING_LIMIT`; ikinci durumda tam biri açılır |
| Onaycı olmayan biri (önerilen kişi dahil; CT-18'deki kişiler hariç) onaylar ya da reddeder | okuyamıyorsa 404, okuyorsa 403 `TASK_PROPOSAL_NOT_ASSIGNER`; öneri değişmez |
| Hedef ajanın sahibi değil; amirin atama izni yok, hesabı kapalı ya da kapsamı hedefi içermiyor | atlanır; işin birimindeki izinli yöneticiye bakılır (CT-12) |
| İzin sorusu yanıtsız kalır (Auth kapalı, zaman aşımı, 5xx) | 503; öneri açılmaz, amire de yöneticiye de düşmez, 21 yerden birini tutmaz; ajan yeniden dener |
| Amir uygun değil ya da yok, birimde izinli yönetici de yok | 409 `TASK_PROPOSAL_ASSIGNER_UNAVAILABLE`; öneri açılmaz, 21 yerden birini tutmaz; yanıt nedeni yazar, kişi adı taşımaz (SK-26) |
| Hedef ajanın sahibi | öneri onun gelen kutusuna düşer; amire ve birimdeki yöneticiye bakılmaz (SK-27) |
| Onaylayanın ve son atayanın hesabı kapalı, birimde izinli yönetici yok | tarih "Doğrulanmadı" kalır; görev başına **bir** bildirim gider (AC-69) |
| Onaycı **öneri açıldıktan sonra** ayrılır, iznini yitirir ya da kapsamı hedefi içermez | öneri kilitlenmez: bugünkü onaycı karar verir ya da yetkili biri devralır (CT-18); ajan düzeltirken hedef değiştiyse ya da kayıtlı onaycı artık uygun değilse onaycı yeniden bulunur; yoksa devralan kalır |
| İki kişi aynı anda devralır; biri devralırken onaycı karar verir | tam biri geçer, diğeri 409 |
| Öneriden doğan iş geri verilir | onaylayan kişiye döner; ajana hiçbir durumda dönmez |
| Önerilen kişi ya da havuz üyesi bekleyen ya da reddedilmiş öneriyi bağlantıyla açar | 404, olmayan görevle aynı yanıt; listede ve sayıda yok (CT-24) |
| Kabul edilmemiş öneri başka göreve öncül olarak bağlanır | okuyamıyorsa 404, okuyorsa 409 `TASK_PROPOSAL_DECISION_REQUIRED`; bağ yazılmaz |
| Alan tanımı kaydedilir, denetim olayı **saklanamaz** | 503; ayar da değişmez (CT-27) |
| Alan tanımı kaydedilir, denetim olayı **gönderilemez** | 204; ayar kayıtlıdır, olay giden kutusunda bekler, yeniden denenir, alarm verir |
| Doğrulanmış tarihi ajan ya da izinli kişi değiştirir | tarih yeniden "Doğrulanmadı" olur |
| Başka kiracının ya da **başka ajanın** önerisi, ajan uçlarında | 404 |
| Yetkisi olmayan okuyucu | düğme çizilmez (UAS-001); uç 403 |
| Birimin varsayılanı listede olmayan bir kod (elle yazılmış veri) | boş sayılır; form açılır |

## 14. Authorization Convention

- **Yeni anahtarlar (PKS-001):**
  - `platform.tasks.proposals.create`: öneri açma, düzeltme, kapanış önerisi. **Yalnız açıkça verilir**
    (`services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/ExplicitGrantOnlyPermissions.cs:66`, taleplerdeki örnek).
  - `platform.tasks.official-deadline.change`: "Resmî son tarihi değiştirme". Sıradan kiracı anahtarı; alan tanımında
    "İzin" listesinden seçilir.
- **Var olan anahtarlar:** onay `platform.tasks.assign`, ret `platform.tasks.update`, kabul `platform.tasks.update`, havuzdan alma `platform.tasks.claim`,
  alan tanımı `platform.tasks.field-definitions.manage`, şablon ve kural kendi yönetim anahtarları.
- **Servis hesabı kapısı.** İzinden **bağımsız** ikinci kural: çağıran servis hesabıysa Platform'un Tasks, Workflow, Meetings, TimeEntry ve SavedViews yazma komutları **kapalıdır**. Açık liste DL-5'te
  iki komuttur (öneri aç, öneri düzelt); DL-8 iki komut daha ekler (kapanış öner, not yaz). Kural iki yerde sorulur, tek işlevde yazılır:
  - komut hattında (MediatR davranışı; doğrulamadan önce). Yeni eklenen komut kendiliğinden kapalı doğar;
  - `WorkItemsController.DispatchAction`'da (`services/Diten.Platform/src/Diten.Platform.API/Controllers/WorkItemsController.cs:175`), dağıtıcı seçilmeden önce: uzak modüle giden dağıtıcı komut hattından geçmez.

  Kapı hesap türüne bakar, yani ajan olmayan servis hesabını da kapsar (MOD-0360-FU04 CT-4). Öneri uçları yalnız türü "servis" yazan hesaba açıktır; insan ve türü yazmayan hesap 403 alır (AC-26). Ajanın
  ekrandaki öbür kişisel eylemlerini (kendi yorumunu düzeltme, geri çekme, soru yanıtlama) açık listeye SK-19'un ekran işi, görme kapsamıyla birlikte ekler.
- **Ajan kendi önerisine karar veremez.** Onay, ret, kabul ve havuzdan alma servis hesabına kapalıdır (yukarıdaki kapı); onaycı karar verir (SK-13).
- **Karar veren okumayı sürdürür.** Okuma kuralına tek dal eklenir: `Proposal.DecidedByUserId`, kararı ne olursa olsun. Yoksa amir olmayan onaycı (birimdeki izinli yönetici, devralan) ne atadığı işi ne reddettiği öneriyi görebilir. Aynı kişi "görevi görebilenler" listesine de girer (`services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/Services/TaskReadAccessPolicy.cs:368`, `ResolveDataLegCandidatesAsync`); `HiddenFrom` bu listeden önerilen kişiyi ve havuz üyelerini çıkarır.
- **Onaycının kimliği ajana verilmez, karardan sonra da (CT-28).** Bekleyen öneride `OfferedToUserId` yalnız onaycıya döner; "talebi gönderen görür" kuralı (`TaskRequestPolicy.MaySeeAddressee`) öneride ajana uygulanmaz.
  Bu, servis hesabı olan **her** okuyucu için geçerlidir ve hem adı hem kimliği kapsar. Öneriden doğan işte servis hesabına dönen yanıtta insan kimliği yalnız önerilen hedefte, işi tutan ya da kabulü beklenen kişide ve gözden geçirende bulunur.
  Bu kişi karar verenin kendisiyse ve önerilen hedef değilse alan boş döner (geri verilen iş dahil). Karar veren, isteyen, doğrulayan, doğrulayacak kişi, **bütün** geçiş satırlarının ad alanı, `SELF_APPROVED` kodu ve yorumdaki bahsetme listesi boştur; `mention-candidates` servis hesabına boş liste döner.
  Kararın kendisi, zamanı ve metinler döner. Ajanın sahibi dahil insana dönen yanıt değişmez.
- **Yorum (CT-28).** Ajanın kendi yazmadığı yorum ajana metniyle ve zamanıyla, yazar adı boş döner; beklerken ve karardan sonra. Bekleyen öneride "yorum yazıldı" bildiriminin alıcılarından ajan çıkarılır: kaydı açan, izleyen ya da önceki yorumcu olması fark etmez. İnsana dönen yanıt değişmez.
- **Ajana yetki vermek iki kişilik iştir.** Öneri anahtarı bu paketin yüksek riskli onayıyla doğar (yazan ≠ onaylayan). Canlıda anahtarı bir ajana veren ile
  bunu onaylayan da ayrı kişilerdir; kullanıma alma kaydına iki ad yazılır.
- **Veri sahibinin kabulü.** Ajan yalnız öneri kaydı, not ve kapanış önerisi yazar; başka iş verisine yazamaz. Bu üç yazma için görev verisinin sahibi olan
  GMG-ERP'nin kabulü paketin onay satırıyla birlikte alınır.
- **Çalışma modeli.** Ajan bir insanın oturumuyla değil, **kendi hesabıyla** girer (sahip kararı, MOD-0360-FU04 SK-1): kaydı kimin yaptığı açık kalır, sahibinin yetkileri ajana geçmez. Oturum ve
  belirteç kuralları MOD-0360-FU04 ile MOD-0360-FU02'dedir.
- **"Kim değiştirebilir":** "Herkes" ya da "Seçilen izni olanlar". Kural sunucuda zaten vardır (`EditPermission`,
  `services/Diten.Platform/src/Diten.Platform.Domain/Entities/Tasks/TaskSupportingEntities.cs:301`); ekranı yoktur.
- Not yazma var olan kuralı izler; ajan yalnız okuyabildiği göreve not yazar. İki yol vardır: **bağlayıcı**, kendi ucundan ve dar
  okuma anahtarıyla yalnız ajanın kendi önerisine (MOD-0024-FU04 DL-6); **ekran**, bugünkü `platform.tasks.read` ile (SK-19). Bu anahtar ajana ancak MOD-0360-FU04 DL-6 ile gider.
- **Canlı kapısı (SK-19).** Bu paketin hiçbir dilimi canlıda ajan açmaz. Ajan, MOD-0360-FU04 §18'deki "canlıda açılış" listesi bitmeden açılmaz; liste burada yinelenmez. Oturum kuralları da
  oradadır (MOD-0360-FU04 SK-21). Öneri anahtarı canlıda hiçbir hesaba, **DL-5 ve DL-6 birlikte canlıda olmadan** verilmez: DL-6'dan önce onaycının karar düğmesi yoktur.

## 15. Gateway / API Routing Decision

Yeni rota **gerekmez**: `/api/v1/tasks` ve `/api/v1/tasks/{everything}` tanımlıdır
(`gateway/Diten.ApiGateway/ocelot.json:2087`, `gateway/Diten.ApiGateway/ocelot.json:2106`). `ocelot.json` değişmez,
integration-agent görevi yok. Web, tarayıcıdan servise değil kendi vekil uçlarına gider.

## 16. Acceptance Criteria

- [ ] AC-1 (zorunlu) — Geçerli departmanla açılan görev kodu saklar, detay ve liste aynı kodu döner; organizasyon birimi departmandan etkilenmez.
- [ ] AC-2 (zorunlu) — Listede olmayan kod ve sayı metni ("99") 400 `TASK_DEPARTMENT_INVALID` alır; görev oluşmaz.
- [ ] AC-3 (zorunlu) — Boş metin 400 `TASK_DEPARTMENT_REQUIRED` alır; web formu göndermeden "Departman seçin." der.
- [ ] AC-4 (zorunlu) — Alanı göndermeyen çağıranda departman atananın biriminden, havuzda pozisyonun biriminden gelir; ikisi de yoksa görev boş departmanla açılır (sıkı kural kapalı).
- [ ] AC-5 (zorunlu) — Sıkı kural açıkken aynı istek 400 alır; yinelenen görev süpürmesi yine görev üretir.
- [ ] AC-6 (zorunlu) — Yeniden atama, kabul ve havuzdan alma departmanı değiştirmez.
- [ ] AC-7 (zorunlu) — Düzenlemede departman değişir ve etkinlik akışında tek `department` satırı oluşur; alan gönderilmezse değer korunur.
- [ ] AC-8 (zorunlu) — Organizasyon birimi formu varsayılan departmanı kaydeder; alanı bilmeyen güncelleme onu silmez, boş metin siler.
- [ ] AC-9 (zorunlu) — Departman çözümü başka kiracının birimini kullanmaz; başka kiracının görevi 404 döner.
- [ ] AC-10 (zorunlu) — Formda departman birimden dolu gelir; elle değişince "Birimden gelen: … / Geri al" görünür ve geri alır; elle seçilen değer kişi değişince ezilmez.
- [ ] AC-11 (zorunlu) — Departmanı olmayan ya da tanınmayan değer taşıyan eski görev hatasız okunur ve boş sayılır.
- [ ] AC-12 (zorunlu) — 21 departman adı ve paketin bütün yeni metinleri 7 dilde vardır; hiçbiri İngilizcenin kopyası değildir (kod ve özel ad hariç).
- [ ] AC-13 (zorunlu) — Hızlı panel ve alt görev paneli departmanı sorar; hızlı alt görev üst görevin departmanını, ajandadan açılan görev kişinin birimininkini alır.
- [ ] AC-14 (zorunlu) — Görev Şablonu **formu** departmansız kaydetmez; boş metin 400 alır, alanı hiç göndermeyen çağıran bugünkü gibi kaydeder (PK-9 a). Departmanı olan şablon, alan gönderilmeden güncellenirse departman **korunur**. "Departman burada belirlenmez" notu 7 dilde ve formda kalmaz.
- [ ] AC-15 (zorunlu) — Yinelenen kuralın departmanı şablonunkini ezer; kural boşsa şablonunki, şablon yoksa birimin varsayılanı geçer.
- [ ] AC-16 (zorunlu) — Toplantıdan açılan görev, üç anda da (hazırlık, gündem, karar) seçilen departmanı taşır.
- [ ] AC-17 (zorunlu) — Görev Merkezi tablosunda Departman sütunu vardır, boşta "Belli değil" yazar; liste satırında boş departman için etiket çizilmez; sütun menüsü ve dışa aktarma doğru sütunu açar.
- [ ] AC-18 (zorunlu) — Departman süzgeci çoklu seçer ve "Belli değil"i de süzer.
- [ ] AC-19 (zorunlu) — İş Raporu departmana göre kırılır; grupların toplamı genel toplama eşittir; "Belli değil" en alttadır.
- [ ] AC-20 (zorunlu) — Rapor departman süzgeci tablo, detay listesi ve CSV'de aynı görev kümesini verir; tanınmayan kod 400 alır.
- [ ] AC-21 (zorunlu) — Alan tanımını açıp hiçbir şeye dokunmadan kaydetmek var olan görme ve değiştirme kısıtını silmez.
- [ ] AC-22 (zorunlu) — İzni olmayan kişi alanı salt okunur görür, görevin başka alanlarını kaydedebilir ve kısıtlı değer korunur; değeri elle gönderirse 400 alır.
- [ ] AC-23 (zorunlu) — Resmî son tarih doluyken belge numarası ya da gerekçe boşsa kayıt 400 alır; tarih boşken ikisi de istenmez.
- [ ] AC-24 (zorunlu) — "Kim değiştirebilir" kendi kartındadır, listede olmayan izin anahtarı reddedilir; sınıflandırma kartının notu değişmemiştir.
- [ ] AC-25 (zorunlu) — Servis hesabı kişiye ya da havuza öneri açar; öneri `Pending` durur ve **yalnız onaycının** iş listesindedir, kimseye atanmış değildir. Kimlerde görünmediği AC-59'dadır.
- [ ] AC-26 (zorunlu) — İnsan hesabı ve türü bilinmeyen hesap öneri ucundan 403 alır; servis hesabı normal görev açma ucundan 403 alır.
- [ ] AC-27 (zorunlu) — Servis hesabı, bütün izinleri taşısa bile, açık listedeki iki komut (DL-8'den sonra dört) dışındaki hiçbir Tasks, Workflow, Meetings, TimeEntry ve SavedViews yazma komutunu çalıştıramaz; `WorkItemsController.DispatchAction` her sağlayıcıda (uzak modül dahil) 403 döner ve uzak modüle istek gitmez. İnsan hesabı etkilenmez.
- [ ] AC-28 (zorunlu) — Aynı ajanın aynı dış anahtarla gelen ikinci (ve eşzamanlı) önerisi yeni kayıt açmaz, ajanın GOAL numarası arada değişse de; ilk öneri silinmişse 409 `TASK_PROPOSAL_DECIDED` alır. Başka ajanda ve başka kiracıda aynı anahtar serbesttir; GOAL numarası gövdeden okunmaz.
- [ ] AC-29 (zorunlu) — Onay; kararı, onaylayanı ve hedefi **aynı yazımda** kaydeder: kişi önerisi o kişinin kabulünü bekleyen atama, havuz önerisi alınmayı bekleyen havuz işi olur; departman, tarih ve hedef ajanın önerdiği kalır. Eşzamanlı onay ve retten tam biri geçer, diğeri 409 alır.
- [ ] AC-30 (zorunlu) — Neden seçilmeden ret olmaz; "Diğer"de açıklama zorunludur; reddedilen öneri kapanır. Öneren ajan **neden kodunu ve açıklamayı** okur; açıklama kendi alanında, değiştirilmeden, başka metne eklenmeden gelir. Başka ajan aynı öneride 404 alır; açıklama denetim kaydına, günlüğe ve e-postaya yazılmaz. Reddeden kişi (ajanın sahibi ve devralan dahil) öneriyi ve açıklamayı okumayı sürdürür; öneri onun iş listesinde kapalı iş olarak döner.
- [ ] AC-31 (zorunlu) — Ajan öneriyi karardan önce düzeltebilir, karardan sonra 409 alır; eski hâli gören onaycının onayı 409 alır. Düzeltmede hedef değişmediyse ve kayıtlı onaycı uygunsa öneri devralanda kalır.
- [ ] AC-32 (zorunlu) — Başka kiracının önerisi okuma, düzeltme, onay, ret ve devralmada; başka ajanın önerisi düzeltmede 404 döner.
- [ ] AC-33 (zorunlu) — Bekleyen öneri İş Raporu'nda "açık", reddedilen "iptal", onaylanan kendi durumunda sayılır; tablo, detay listesi ve CSV aynı sayıyı verir.
- [ ] AC-34 (zorunlu) — Bekleyen öneri onaycının Gelen Kutusu'nda görünür, Havuz'da görünmez; onayladığı iş "Başlattıklarım", reddettiği öneri "Geçmiş" sekmesindedir. Öneri yoksa "Ajan önerisi" çipi çizilmez; insan taleplerinin yeri değişmez.
- [ ] AC-35 (zorunlu) — Detayda "Onayla ve ata" ile "Reddet" yalnız sağdaki kartta ve yalnız onaycıya, "Devral" yalnız devralabilecek kişiye çizilir; kanıt metni görünür; onaydan sonra bilgi kartı tek satırdır.
- [ ] AC-36 (zorunlu) — Ret penceresi klavyeyle kullanılır, hatayı alanın yanında gösterir, açılınca odak ilk alandadır ve 7 dilde, gönderilmeden **önce** görünen "Seçtiğiniz nedeni ve bu açıklamayı ajan da görür. Kişisel bilgi yazmayın." notunu taşır.
- [ ] AC-37 (zorunlu) — Öneri e-postası yalnız onaycıya gider; görev adı, önerilen kişi ya da havuz, departman ve varsa bitiş tarihini taşır; tek düğmesi "Öneriyi aç"tır, onay / ret bağlantısı yoktur. Önerilen kişiye e-posta ancak onaydan sonra, var olan "görev atandı" olayıyla gider.
- [ ] AC-38 (zorunlu) — Kapanış önerisi görevin durumunu değiştirmez; görevi yalnız insan bitirir ve bitirme kuralları atlanmaz; "Henüz bitmedi" kutuyu kapatır.
- [ ] AC-39 (zorunlu) — Ajanın notu "Ajan" işareti taşır; işaret, not yazılırken iç ucun verdiği yanıttan gelir, belirteçten ya da istekten değil. İnsan notu işaret taşımaz ve iç uca sorulmaz; hesap türü sonradan değişse de eski notun işareti değişmez.
- [ ] AC-40 (zorunlu) — Paketin bütün yazma komutları §21'deki yolla iz bırakır; denetim defterine yeni borç satırı eklenmez.
- [ ] AC-41 (zorunlu) — WORKCENTER, TASKCREATE ve TASKEDIT sayfalarının yardım metni 7 dilde yazılır ve borç defterinden düşer.
- [ ] AC-42 (zorunlu) — Ajan yalnız tanımlı birimlerine ve onların altına (kişi ya da havuz) öneri açar; dışarıya, boş listeyle, düzeltmede dışarı taşıyarak ve **başka kiracının birimindeki** hedefle 403 alır (listede o birimin kimliği yazılı olsa da); insan hesabının görev açma kuralı değişmez.
- [ ] AC-43 (zorunlu) — Onaylanmış öneriden doğan kişi görevi kabul edilince: "Açık" görev "Devam ediyor" olur; kişi kabulden **önce** planladıysa görev **"Planlandı" kalır**, plan günü, saati ve süresi silinmez, kabul işareti yazılır. Aynı iki sonuç insanın atadığı görevde de geçerlidir.
- [ ] AC-44 (zorunlu) — 21 öneri beklerken 22. öneri 409 `TASK_PROPOSAL_PENDING_LIMIT` alır ve görev oluşmaz; biri **onaylanınca** da **reddedilince** de aynı anda yeni öneri açılır. 20 beklerken eşzamanlı iki öneriden tam biri açılır. Başka ajanın ve başka kiracının önerileri sayılmaz; dolu ajanın yinelenen anahtarı ilk öneriyi döndürür.
- [ ] AC-45 (zorunlu) — Kanıt metni olmayan ya da boşluktan oluşan öneri 400 alır; bitiş tarihsiz ve işaretsiz öneri açılır; "doğrulandı", "doğrulanmadı" ve "belirtilmedi" ayrı ayrı saklanır ve okunur; resmî tarihsiz işaret 400 alır.
- [ ] AC-46 (zorunlu) — Sahibi ayrılan ajan öneri açamaz ve düzeltemez (403); önceden bekleyen önerisi durur ve onaycı karar verebilir.
- [ ] AC-47 (zorunlu) — Hedef ajanın sahibi değilse (o durum AC-75) onaycı sunucuda CT-12 sırasıyla bulunur ve istek onaycı adı taşıyamaz: "evet" alan ve kapsamı hedefi içeren amir; amir koltuğu boşsa bir üst koltuk; amir uygun değilse işin birimindeki izinli yönetici. İzinsiz amire öneri düşmez. İzin sorusu yanıtsızsa 503 döner, görev oluşmaz ve öneri hiç kimsenin listesinde yoktur. Havuzda aynı sıra pozisyonun üst koltuğundan başlar. CT-18'deki kişilerden başkası karar veremez. Karar anında atama hakkı hedefi kapsamayan onaycının onayı reddedilir ve öneri bekler. Birimde izinli yönetici de yoksa, bir üst amirin ya da hedef olmayan ajan sahibinin izni olsa da öneri açılmaz: 409 `TASK_PROPOSAL_ASSIGNER_UNAVAILABLE`, görev oluşmaz, 21 yerden biri tutulmaz; yanıt nedeni açıkça yazar ve kişi adı taşımaz.
- [ ] AC-48 (zorunlu) — Bekleyen öneride silme dışındaki **bütün** `Change` ve `Administer` yazmaları ile `accept`, `decline`, `withdraw`, `offer` 409 `TASK_PROPOSAL_DECISION_REQUIRED` alır ve kayıt değişmez; süre kaydı ve toplantı köprüsü de kapalıdır. Onaydan sonra hepsi bugünkü kuralla çalışır, tek farkla: "isteyen" onaylayandır (AC-51). Bekleyen öneride onaycının yorumu 2xx alır, insan talebinde 409 kalır.
- [ ] AC-49 (zorunlu) — Öneri e-postasındaki departman adı, kiracının dilinde ve o dildeki ekran etiketiyle birebir aynıdır (21 ad × 7 dil); bilinmeyen dil İngilizce okur; departmanı boş öneride satır çizilmez, ham kod hiçbir zaman yazılmaz.
- [ ] AC-50 (zorunlu) — DL-5'in Auth değişikliği §5.2'deki tabloyla birebirdir: dört kayıt birer artar, üç kayıt değişmeden yeşildir. `permission-check` ucu kimlik belirteci olmayan, başka uca hedeflenmiş belirteç taşıyan ve yalnız ortak iç anahtar gönderen çağrıya 401, belirteçtekinden farklı kiracıya 403, listede olmayan izin anahtarına ve 50'den çok kimliğe 400 döner. Yanıt kimlik başına yalnız evet / hayırdır: kapalı, servis, başka kiracıdaki ve var olmayan hesap aynı "hayır"ı alır. Kimlikleri ve sonucu günlüğe yazmaz ve girişte belirtece yazılan izinle aynı sonucu verir; öneri anahtarı hiçbir varsayılan role ve otomatik eşitlemeye gitmez.
- [ ] AC-51 (zorunlu) — Öneriden doğan görevde isteyen onaylayan kişidir: geri verilen iş **onun** olur ve kabulünü bekler, iptal ve yeniden atama hakkı ondadır, "tamamlandı" ve "üstlenildi" bildirimi ona gider, iş onun başlattıkları arasında döner. Ajan hiçbir geçişten sonra işin sahibi olmaz, bu bildirimleri almaz. Geri veren, onaylayanın kendisiyse bugünkü "ayrı isteyen yok" yanıtı döner. Ajansız görevlerde hiçbir şey değişmez.
- [ ] AC-52 (zorunlu) — Kayıtlı onaycı ayrıldıktan ya da koltuk el değiştirdikten sonra, bulucunun o anda verdiği kişi öneriyi onaylar ve reddeder; hedefin kendisi bu yoldan karar veremez; karar onun adıyla yazılır, atama hakkı onun için ölçülür.
- [ ] AC-53 (zorunlu) — Atama izni olan ve kapsamı hedefi içeren biri, kayıtlı onaycı yerinde ve yetkiliyken de öneriyi devralır ve karar verir. Öneri eski onaycının iş listesinden çıkar, yalnız devralanınkinde kalır; geçiş kaydında eski onaycı, yeni onaycı ve zaman vardır. İzni olmayan, kapsamı hedefi içermeyen, servis hesabı ve **hedefin kendisi** (ajanın sahibi ya da yönetici olsa da) devralamaz; havuz üyesi devralamaz. Eşzamanlı iki devralmadan tam biri geçer; devralma ile onay ya da ret aynı anda gelirse tam biri geçer.
- [ ] AC-54 (zorunlu) — Önerinin onaycısı ve karar vereni ajana hiçbir yanıtta (görev detayı, iş listesi, etkinlik akışı, öneri uçları) verilmez, **karardan sonra da**; onaycının kendisi görür. Onaycı ya da başka insan yorum yazınca ajan metni okur, yazar adı boştur: beklerken, onaydan sonra ve retten sonra. İş geri verilip onaylayana döndüğünde, onaylayan görevi düzenlediğinde ve aday listesi istendiğinde de ajan onaylayanın adını ve kimliğini görmez; ajanın sahibi görür. Öneri bloğundaki sahip adı ve kimliği insana döner, servis hesabına boş döner. Bekleyen öneride yorum bildirimi ajana gitmez. İnsan okuyucu yazar adını görmeyi sürdürür; insan talebinde gönderen, sorduğu kişiyi görmeyi sürdürür.
- [ ] AC-55 (zorunlu) — Öneri isteği §12.1'e uyar: her alanın sınırı ve zorunluluğu ayrı ölçülür, tabloda olmayan alan 400 alır. Bilinmeyen ya da etkin olmayan görev türü kodu öneride 400 alır; insanın görev açmasında tür kuralı değişmez. Tanımı olmayan kiracıda üç sabit alanı taşımayan öneri açılır, taşıyan 400 alır ve alan adı yanıttadır. "Kim değiştirebilir" izni kısıtlı olsa da öneri resmî son tarihi yazar; onaydan sonra izinsiz kişi değiştiremez.
- [ ] AC-56 (zorunlu) — Bekleyen öneride sunucu hiçbir okuyucuya kabul, ret (talep), geri çek, yeniden öner, yeniden ata, iptal, planla ya da başlat düğmesi göndermez; onaydan sonra düğmeler bugünkü gibidir ve "isteyen" düğmeleri onaylayana gelir.
- [ ] AC-57 (zorunlu) — Kapanış önerisi yalnız ajanın kendi önerisinden doğmuş görev içindir; başka ajanın ve başka kiracının görevi 404 döner. Sahibi ayrılan ajanın kapanış önerisi ve notu 403, iç uç okunamazsa ikisi de 503 alır ve hiçbir şey yazılmaz.
- [ ] AC-58 (zorunlu) — Servis hesabı hedef gösterilirse öneri 400 alır; onaycı adayı servis hesabıysa atlanır; hesap sorusu yanıtsızsa 503; "hayır" alan kimlik hedefse 400, onaycı adayıysa atlanır (hedefte sorulan soru A-20'dedir). Ajanın sahibine önerilen iş AC-75'tedir.
- [ ] AC-59 (zorunlu) — Bekleyen öneri, onaycı dışında **hiç kimsenin** iş listesinde (kendi listesi ve ekip listesi) yoktur. Ayrı ayrı ölçülür: önerilen kişi (AC-75'teki sahip hariç), havuz üyesi, aynı birimden çalışan, aynı şirkette atama izni olan başka biri, aynı amir koltuğundaki ikinci kişi, bir üst amir, birimdeki öteki izinli yönetici, onaycı olmayan ajan sahibi. Onaydan sonra iş yalnız önerilen kişinin listesine (ya da havuza) ve onaylayanın başlattıklarına düşer.
- [ ] AC-60 (zorunlu) — Onaycı onaylayınca iş önerilen kişiye **onaycının ataması** olarak geçer: atama kaydında atayan onaycıdır, kişi bugünkü gibi kabul eder. Önerilen kişinin departmanı ile görevin departman kodu farklı olsa da onaycı değişmez: onu kişinin amir zinciri belirler.
- [ ] AC-61 (zorunlu) — Alan tanımı kaydında ayar, değişiklik geçmişi ve denetim olayı **tek işlemde** yazılır: olay satırı yazılamazsa ayar ve geçmiş de değişmez (503). Denetim günlüğü kapalıyken kayıt 204 döner ve ayar değişmiştir; olay giden kutusundadır. Bir kayıt tek olay üretir.
- [ ] AC-62 (zorunlu) — Gönderilemeyen olay kaybolmaz: Platform yeniden başlasa da satır durur, art arda beş hatadan sonra da yeniden denenir ve günlük açılınca merkezi günlüğe **tam bir kez** düşer. Bu sürede sağlık denetimi `Degraded` olur, sayaç sıfırdan büyüktür ve hata günlüğü yazılır; teslimden sonra üçü de normale döner. İş komutları bu sürede çalışır. Bin satırlık yığın yeniden denenirken yeni olay bugünkü sürede teslim edilir; doğrulama hatası veren satır yeniden denenmez. Kalıcı hatalı satır denetimi `Degraded` yapmaz, `audit_outbox_dead_count`'ta görünür.
- [ ] AC-63 (zorunlu) — Görme ya da değiştirme izni değişince tanımın geçmişine kim, ne zaman, eski ve yeni değer eklenir ve ekranda görünür; izne dokunmayan kayıt satır eklemez; geçmiş hiçbir istekle değiştirilemez ve silinemez.
- [ ] AC-64 (zorunlu) — Önerilen kişi ve önerilen havuzun üyesi, **kabul edilmemiş** öneriyi (bekleyen ve reddedilen) hiçbir yerden görmez: detay ve göreve bağlı bütün okuma uçları 404; iş listesi, ekip listesi, İş Raporu tablosu, detay listesi, CSV, görev arama, @bahsetme, bağımlılık satırı, engel metni, süre kaydı ve takvim seçimleri onsuzdur; ona bildirim ve e-posta gitmez. Aynı birimi kapsayan yetki ve "bütün görevleri oku" izni sonucu değiştirmez. Kişi beklerken onaycının, karardan sonra karar verenin kendisiyse görür. Kabul edilmemiş öneri öncül olarak bağlanamaz (409). Onay anında hepsi bugünkü gibi açılır; öteki okuyucular etkilenmez.
- [ ] AC-65 (zorunlu) — Ajanın son başlığı ve açıklaması öneriyle birlikte ayrı saklanır; ajan düzeltince yenilenir, insan görevi düzeltince ve karardan sonra değişmez.
- [ ] AC-66 (zorunlu) — Ajan gözden geçirme isteyebilir, gözden geçireni yazamaz (400). İstenmişse onay, kişi seçilmeden ya da "gerekmiyor" denmeden 400 alır ve öneri bekler; seçilen kişi onayla **aynı yazımda** göreve geçer. Servis hesabı ve önerilen kişi seçilemez.
- [ ] AC-67 (zorunlu) — Resmî tarih, ajan `true` gönderse de, insan doğrulayana kadar "doğrulanmadı"dır ve doğrulayacak kişi insana dönen yanıttadır (ajana verilmez, AC-54): beklerken onaycı, onaydan sonra onaylayan. Bu kişi varken yalnız o doğrular; ajan ve başkası doğrulayamaz. Önerilen kişi yalnız onaycının kendisiyse doğrular (CT-19). Onaylayanın hesabı kapalıysa hak, görevi yeniden atayan son kişidedir; işi geri veren, önerilen kişinin kendisi ve önerilen havuzun üyesi bu sayılmaz. Öyle biri yoksa ya da onun hesabı da kapalıysa `platform.tasks.assign` izni olan ve kapsamı işin birimini içeren her insan doğrulayabilir; izinsiz, kapsam dışı, önerilen kişi, önerilen havuzun üyesi, işi tutan ve servis hesabı doğrulayamaz. Hesap durumu okunamazsa hak onaylayanda kalır ve okuma hata vermez; tarih doğrulanmışsa hesap durumu sorulmaz. Doğrulama kim ve ne zaman ile saklanır, tarih değişince düşer. Bitiş tarihi olmayan öneride süre durumu, resmî tarih dolu ve doğrulanmış olsa da boştur.
- [ ] AC-68 (zorunlu) — Ekranda "Doğrulanmadı" ve "Doğrulayacak: {ad}" listede ve detayda, onaydan önce **ve sonra** görünür; "Tarihi doğruladım" yalnız doğrulayabilecek kişiye çizilir; onaylayan da son atayan da yoksa "Doğrulayacak: atama yetkisi olan yönetici" yazar ve düğme önerilen kişiye, önerilen havuzun üyesine ve işi tutana çizilmez; onay penceresi gözden geçirme istenmişse seçimi sorar, bitiş tarihi doğrulanmamış resmî tarihle aynıysa bunu söyler. 7 dilde.
- [ ] AC-69 (zorunlu) — Onaylayanın ve son atayanın hesabı kapalıyken işin biriminde izinli yönetici yoksa tarih "Doğrulanmadı" kalır ve A-21'deki alıcıya görev ve tarih başına **bir** bildirim gider; tarama yinelenince ikincisi gitmez, tarih değişince yeniden gidebilir. Birimde izinli yönetici varsa, tarih doğrulanmışsa ya da soru yanıtsızsa bildirim gitmez (yanıtsızsa sonraki turda yeniden bakılır). Metin 7 dildedir; kanıt metnini ve kişi adını taşımaz.
- [ ] AC-70 (zorunlu) — Resmî son tarih bitiş tarihinden önceyse onay penceresi ve detay uyarır; aynı günse, sonraysa ya da biri boşsa bu uyarı çıkmaz. Uyarı onayı durdurmaz ve süre sayacını değiştirmez. 7 dilde.
- [ ] AC-71 (zorunlu) — DL-1 ana daldayken, departman göndermeyen bugünkü her görev açma ve güncelleme yolu (§5.1: hızlı panel, alt görev, ajanda, toplantı, şablon, yinelenen kural, doğrudan çağrı) bugünkü yanıtı alır; departman bulunursa sunucu doldurur, bulunamazsa görev boş departmanla açılır. "Sıkı kural" anahtarı hiçbir ayar dosyasında açık gelmez.
- [ ] AC-72 (zorunlu) — Departmanı değişen görevin geçmiş satırı "Departman" etiketini ve eski ile yeni departmanın adını okuyucunun dilinde yazar; "QUA" gibi kod ve `AuditFieldDepartment` gibi anahtar metni hiçbir dilde görünmez. Boş ve tanınmayan eski değer `AuditFieldEmpty` ile yazılır. Başka alanların satırı değişmez.
- [ ] AC-73 (zorunlu) — DL-1 ana daldayken hızlı panel, alt görev paneli, hızlı alt görev ve ajanda, departman sormadan görev açar: ortak denetim departman yüzünden durdurmaz ve giden istekte `departmentCode` anahtarı yoktur. Tam sayfa form ise departmansız göndermez.
- [ ] AC-74 (zorunlu) — Şablon ve yinelenen kural formunda seçilen departman, açma ve düzenlemede Gateway'e giden gövdede vardır ve kayıt yeniden açılınca formda dolu gelir. Kuralda temizlenen departman boş metin olarak gider ve kayıttan silinir; departmanı olan kural, alan gönderilmeden güncellenirse departman **korunur**.
- [ ] AC-75 (zorunlu) — Ajan bir işi kendi sahibine önerirse öneri yalnız sahibin gelen kutusundadır; amirinin ya da birimdeki yöneticinin izni olsa da onlara düşmez. Sahibi onaylayınca iş kabul beklemeden onundur ve kapsam sorulmaz; reddederse öneri kapanır. Geçiş kaydında yapan sahibin kendisidir, satır `SELF_APPROVED` taşır, atama kaydında atayan ve atanan aynı kişidir; servis hesabına dönen yanıtta bu kod yoktur. Başka bir ajanın sahibi hedefse ve hedef havuzsa olağan sıra (AC-47) işler; ajanın kendisi onaylayamaz. (Atama izninin aranması A-23'tedir.)

## 17. Test Expectations

Her ölçüt bir test ve bir sabotajla eşleşir. Sabotaj, üretim koduna geçici olarak yazılır; test kırmızı olmalıdır. Test
sınıfı adları yenidir (yoksa yazılacak) ya da var olan sınıfa eklenir. "Mongo" = gerçek veritabanı testi.

### 17.1 Ölçüt, test ve sabotaj tablosu

| Ölçüt | Test | Sabotaj |
|---|---|---|
| AC-1 | `TaskDepartmentHttpMongoTests`: aç, oku, birimi karşılaştır | işleyicide alanı göreve yazma |
| AC-2 | `TaskDepartmentCodesTests`: "99", "NOPE", " qua " | ad kontrolünü `Enum.TryParse`'a çevir |
| AC-3 | `TaskDepartmentHttpMongoTests` + `tasks-form-department.test.js` | boş metni null say |
| AC-4 | `TaskDepartmentResolverTests`: kişi, havuz, bulunamadı | havuz dalını sil |
| AC-5 | `TaskDepartmentResolverTests` + `TaskRecurrenceGenerationTests` | süpürme istisnasını kaldır |
| AC-6 | `TaskDepartmentHttpMongoTests`: üç eylemden sonra aynı kod | kabulde departmanı alıcının biriminden yaz |
| AC-7 | `TaskFieldHistoryTests` + güncelleme HTTP testi | null geleni boş diye yaz |
| AC-8 | `OrganizationUnitDefaultDepartmentTests` | null geleni alana ata |
| AC-9 | `TaskDepartmentTenantIsolationMongoTests`: iki kiracı, aynı pozisyon adı | birim okumasından kiracı süzgecini çıkar |
| AC-10 | `tasks-form-department.test.js`: doldur, değiştir, geri al, kişi değiştir | kişi değişiminde elle seçimi ez |
| AC-11 | `TaskDepartmentLegacyMongoTests`: alansız ve "QA" yazılı belge | alanı enum türüne çevir |
| AC-12 | `task-department-l10n.test.js` + `tasks-localization.test.js` | bir dilde `BD` etiketini sil |
| AC-13 | `tasks-quick-create.test.js`, `wcn-subtask-panel-fields.test.js`, `wcn-subtask-department.test.js` | üst görevin kodunu isteğe koyma |
| AC-14 | `TaskTemplateChainCrudTests` (açmada ve güncellemede: alan yok, boş, geçerli; departmanı olan şablonu alansız güncelle, yeniden oku) + `task-template-department.test.js` | formdan zorunluluğu çıkar; boş metni kabul et; alanı göndermeyene 400 döndür; güncellemede null geleni alana ata (ayrı koşular) |
| AC-15 | `TaskRecurrenceGenerationTests`: dört birleşim | şablonu kuralın önüne al |
| AC-16 | `MeetingTaskBridgeDepartmentTests`: üç an | köprüde alanı null geçir |
| AC-17 | `wcn-department-column.test.js`: sütun, boş değer, menü, dışa aktarma | görünürlük dizisinde kaymayı unut |
| AC-18 | `wcn-department-column.test.js`: süzgeç | "Belli değil" dalını sil |
| AC-19 | `WorkReportTallyTests` + `work-report-screen.test.js` | boş kodlu satırı gruptan düşür |
| AC-20 | `WorkReportFilterTests`, `WorkReportItemsTests`, `WorkReportExportTests` | `IsEmpty` içine yeni alanı koyma |
| AC-21 | `TaskFieldDefinitionManagementTests` + `task-field-definitions-screen.test.js` | null geleni "kısıt yok" diye yaz |
| AC-22 | `TaskFieldAuthorizationTests` + `tasks-custom-fields.test.js` | formda salt okunur alanı da gönder |
| AC-23 | `TaskFieldDefinitionServiceTests`: üç durum | koşullu zorunluluğu atla |
| AC-24 | `task-field-definitions-screen.test.js` + yönetim testi | anahtar listesi kontrolünü sil |
| AC-25 | `TaskProposalHttpMongoTests`: kişi ve havuz; onaycının listesi | öneriyi açarken hedefi doğrudan `Person` yap |
| AC-26 | `TaskProposalActorTests`: insan, bilinmeyen, servis | bilinmeyeni servis say |
| AC-27 | `ServiceAccountCommandGateTests`: beş alanın komut türlerini derlemeden okur, hepsini **gerçek boru hattından** gönderir; `ServiceAccountDispatchGateTests`: dört dağıtıcı, uzak modül sahte istemciyle | (1) kapıyı boru hattından çıkar; (2) `DispatchAction`'daki soruyu sil; (3) bir komutu açık listeye ekle |
| AC-28 | `TaskProposalDuplicateMongoTests`: art arda, eşzamanlı, silinmiş, numarası değişmiş ajan, iki ajan, iki kiracı, gövdede sahte numara | tekil indeksi kaldır; yineleme okumasından silinmişleri çıkar (ayrı koşu) |
| AC-29 | `TaskProposalDecisionMongoTests`: kişi, havuz, eşzamanlı onay ve ret | kararı ikinci bir yazımla kaydet |
| AC-30 | `TaskProposalRejectTests` + `TaskProposalDeciderReadMongoTests`: amir, sahibi, devralan, öneren ajan, başka ajan | "Diğer" açıklama kontrolünü sil; okuma dalını yalnız "kabul"e daralt; açıklamayı öneren ajandan gizle; açıklamayı denetim kaydına yaz (ayrı koşular) |
| AC-31 | `TaskProposalDecisionMongoTests`: düzeltme, eski sürüm, devralmadan sonra düzeltme | düzeltmede sürümü artırma; onaycıyı her düzeltmede yeniden bul (ayrı koşu) |
| AC-32 | `TaskProposalTenantIsolationMongoTests`: beş uç, iki kiracı, iki ajan | bir ucu kiracı süzgeçsiz oku; ajan karşılaştırmasını sil (ayrı koşu) |
| AC-33 | `WorkReportProposalCountMongoTests`: üç durum, üç çıktı | bekleyen öneriyi rapor süzgecinden düşür |
| AC-34 | `wcn-agent-proposal-list.test.js` (üç sekme) + sağlayıcı sözleşme örneği | öneri kuralını bütün `pendingOffer`'a uygula; onaylananı "Başlattıklarım" kaynağından çıkar (ayrı koşu) |
| AC-35 | `wcn-agent-proposal-detail.test.js` | bilgi kartına ikinci "Onayla ve ata" koy; "Devral"ı herkese çiz (ayrı koşu) |
| AC-36 | `wcn-agent-proposal-reject.test.js` + ekran kanıtı | hatayı yalnız bildirimle göster; bir dilde alt metni sil (ayrı koşu) |
| AC-37 | `TaskNotificationTemplateTests` + `TaskProposedEmailTests` | öneri açılırken "atandı" olayını da gönder |
| AC-38 | `TaskClosureSuggestionTests` + `wcn-closure-suggestion.test.js` | öneride durumu `Done` yap |
| AC-39 | `TaskCommentAgentMarkTests` + `wcn-activity-events.test.js` | işareti okuma anında hesapla; işareti belirteçteki hesap türünden yaz (ayrı koşu) |
| AC-40 | `AuditTrailStandardTests` + öneri başına `task_transitions` okuması | bir işleyicide `Declare` çağrısını sil |
| AC-41 | `page-help-ledger.test.js` | bir dilde `Purpose` metnini sil |
| AC-42 | `TaskProposalTargetScopeMongoTests`: birim içi, alt birim, dışarı, boş liste, düzeltme, havuz, başka kiracının birimi | boş listeyi "sınırsız" say; birim okumasından kiracı süzgecini çıkar (ayrı koşu) |
| AC-43 | `TaskProposalAcceptLifecycleMongoTests`: onayla → kabul; onayla → planla → kabul; aynı ikisi insan atamasıyla | `services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/Handlers/CommandHandlers/TaskItemTransitionHandlers.cs:111`'deki "yalnız `Open` ise" koşulunu kaldır: planlı görev `InProgress` olur, test kırmızı |
| AC-44 | `TaskProposalPendingLimitMongoTests`: 21/22, onay, ret, silme, eşzamanlı 20+2, iki ajan, iki kiracı, dolu + yineleme | (1) yer indeksini kaldır; (2) indeks koşulundan `Decision`'ı çıkar; (3) sınırı yinelemeden önce sor |
| AC-45 | `TaskProposalValidationTests` | kanıt zorunluluğunu sil; boş işareti `false` yaz (ayrı koşu) |
| AC-46 | `TaskProposalOwnerLeftTests`: sahte iç uç 404 | 404'ü "bilinmiyor, devam et" say |
| AC-47 | `TaskProposalAssignerTests` (izinli amir, boş koltuk, izinsiz amir + birimde izinli yönetici, birden çok yönetici, kapsam dışı yönetici, kapalı hesap, havuz, yanıtsız soru; izinli kimse yok: izinli üst amir ve hedef olmayan izinli ajan sahibi varken de 409, görev yok, neden metni) + `TaskProposalDecisionMongoTests` (başkası, kapsam dışı) | izin sorusunu sil: izinsiz amir onaycı olur; yönetici adımını sil; son adımda üst amire çık; son adımda ajanın sahibine düşür; neden metnini boş bırak; yanıtsızlığı "hayır" say; yanıtsızlığı "evet" say; atama denetimini onaydan çıkar; onaycı karşılaştırmasını sil (ayrı koşular) |
| AC-48 | `TaskProposalPendingWriteGateTests`: görev kimliği taşıyan yazma uçlarını `TasksController`'dan **yansımayla** okur, hepsini onaydan önce ve sonra gönderir; açık kalanlar kapalı listedir (§10). Süre ve toplantı köprüsü ayrı satır | yazma kapısındaki öneri dalını sil; `withdraw`'daki soruyu sil; silmeyi de kapat; `Comment` ayrımını sil; ayrımı insan talebine de uygula (ayrı koşular) |
| AC-49 | `TaskDepartmentEmailLabelContractTests`: `TaskTypesIndex.{dil}.resx`'i okur (`OrganizationUnitL10nContractTests` örneği) + `TaskProposedEmailTests` | Arapça `RA` adını değiştir; bilinmeyen kodda kodu yaz (ayrı koşu) |
| AC-50 | §5.2'deki yedi test sınıfı + `InternalUserPermissionCheckTests` | anahtarı `ExplicitGrantOnlyPermissions`'tan çıkar; uçta etkin izin yerine ham rol iznini döndür; kiracı süzgecini sil; ortak iç anahtarı kabul et; belirtecin hedefini sorma; yanıta hesap durumunu ekle (ayrı koşular) |
| AC-51 | `TaskProposalRequesterMongoTests`: geri ver, iptal, yeniden ata, bitir, havuzdan al; aynı beşi ajansız görevde · `TaskRequesterPolicySourceTests`: "isteyen" soran hiçbir üretim satırı `CreatedByUserId`'yi doğrudan okumaz (izinli satırlar kapalı liste) | geri vermede `RequesterOf` yerine `CreatedByUserId` yaz: iade edilen işin sahibi ajan olur, test kırmızı |
| AC-52 | `TaskProposalAssignerTests`: ayrılan onaycı, el değiştiren koltuk, sonradan bulunan kişi hedefin kendisi | yalnız kayıtlı onaycıyı kabul et; bulucu yolunda hedef denetimini sil (ayrı koşu) |
| AC-53 | `TaskProposalTakeOverMongoTests`: onaycı yerindeyken, izinsiz, kapsam dışı, hedefin kendisi, hedef ajanın sahibi, havuz üyesi, servis, eşzamanlı (iki devralma; devralma ile onay; devralma ile ret); iki kişinin listesi önce ve sonra | kapsam denetimini sil; hedef istisnasını sil; havuz kolunu sil; geçiş kaydını yazma; `OfferedToUserId`'yi değiştirme (ayrı koşular) |
| AC-54 | `TaskProposalAddresseeVisibilityTests`: ajan, onaycı, birimden okuyan; insan talebi; beklerken, onaydan ve retten sonra · `TaskProposalCommentPrivacyTests`: onaycının yorumu (üç an), ajanın ve insanın yanıtı; geri verilen iş, onaylayanın düzenlemesi, aday listesi, bahsetme listesi (ajan ve sahibi); bildirim alıcıları (ajan kaydı açan, izleyen, önceki yorumcu) | `MaySeeAddressee`'deki öneri dalını sil; yazar adını ajana döndür; ad gizlemeyi yalnız beklerken uygula; geçiş kaydında karar verenin adını döndür; geri verilen işte atananı ajana döndür; yalnız karar satırının adını boşalt; aday listesini ajana aç; öneri bloğundaki sahibi servis hesabına döndür; ajanı yorum bildiriminin alıcılarında bırak (ayrı koşular) |
| AC-55 | `TaskProposalValidationTests` (alan başına sınır; bilinmeyen ve etkin olmayan tür; aynı türle insanın görevi açılır) + `TaskProposalFieldDefinitionMongoTests` (tanımlı, tanımsız, etkin değil, yanlış tür, kısıtlı) | tanımsız alanı sessizce at; izin denetimini öneride koş; tür denetimini sil; tür denetimini insanın görev açmasına da koy (ayrı koşular) |
| AC-56 | `TaskProposalActionProjectionTests`: onaycı, ajan, birimden okuyan; önce ve sonra (önerilen kişi onaydan önce okuyamaz, AC-64) | bekleyen öneri dalını sil |
| AC-57 | `TaskClosureSuggestionTests` + `TaskCommentAgentMarkTests`: iki kiracı, iki ajan, sahte iç uç 404 ve 503 | ajan karşılaştırmasını sil; 503'te notu yine de yaz (ayrı koşu) |
| AC-58 | `TaskProposalAccountKindTests` | hesap türü denetimini sil; istemcide hatayı boş listeye çevir; "hayır" alan kimliği uygun say (ayrı koşular) |
| AC-59 | `TaskProposalInboxAudienceMongoTests`: gerçek `work-items/mine` ile yedi okuyucu, iki liste, önce ve sonra | bekleyen öneriyi ekip listesine al; liste okumasındaki alıcı koşulunu atama iznine çevir; hedefi `AssigneeUserId`'ye de yaz (ayrı koşular) |
| AC-60 | `TaskProposalDecisionMongoTests`: atama kaydı; departmanı farklı kişi | atayan olarak ajanı yaz; onaycıyı görevin departman kodundan ara (ayrı koşu) |
| AC-61 | `TaskFieldDefinitionAuditTransactionMongoTests`: olay yazımı düşürülür; günlük kapalı; bir kayıt bir olay · `TransactionOwnedAuditCommandGuardTests` | olayı işlemden sonra yaz; komuttan işlem içi işaretini kaldır (ayrı koşular) |
| AC-62 | `AuditOutboxRequeueMongoTests`: beş hata, yeni işleyici örneğiyle (yeniden başlatma), sonra düzelen günlük; bin satırlık yığın + yeni olay; doğrulama hatası · `AuditOutboxHealthCheckTests` | yeniden kuyruğa almayı sil; sağlık denetimini hep `Healthy` yap; sayaçtan beklemeye alınanları çıkar; tekrar denetimini sil: iki olay düşer; yeniden denenenleri yeni satırlardan önce al; doğrulama hatasını `Retryable` say (ayrı koşular) |
| AC-63 | `TaskFieldDefinitionManagementTests` + `task-field-definitions-screen.test.js` | eski değeri yazma; geçmişi istekten al (ayrı koşular) |
| AC-64 | `TaskProposalTargetBlindMongoTests`: okuma uçlarını denetleyicilerden **yansımayla** okur; okuyucular: önerilen kişi, birimi kapsayan önerilen kişi, "bütün görevleri oku" izinli önerilen kişi, havuz üyesi, onaycı olan önerilen kişi; bekleyen, reddedilen, onaylanan | kuralı toplu okumadan çıkar; rapor süzgecinden çıkar; okuma izni dalından sonraya taşı; reddedileni aç; havuz kolunu sil; kuralı bağımlılık satırından çıkar (ayrı koşular) |
| AC-65 | `TaskProposalAgentTextMongoTests` | insan düzeltmesinde ajan metnini de yenile |
| AC-66 | `TaskProposalReviewerTests` + `TaskProposalDecisionMongoTests` | zorunluluğu sil; gözden geçireni ikinci yazımla kaydet; önerilen kişiyi kabul et (ayrı koşular) |
| AC-67 | `TaskProposalDeadlineVerificationMongoTests`: onaylayan açık, kapalı; son atayan açık, kapalı, yok, önerilen kişinin kendisi, önerilen havuzun üyesi; son atayan yokken izinli ve kapsamlı, izinsiz, kapsam dışı, önerilen kişi, önerilen havuzun üyesi, işi tutan, servis; araya giren geri verme; sahte iç uç 503; doğrulanmış tarihte çağrı sayısı sıfır | ajanın beyanını doğrulama say; doğrulayanı sorma; kapalı hesapta hakkı devretme; geri vereni son atayan say; kapalı son atayanı kabul et; önerilen kişiyi son atayan say; havuz üyesini son atayan say; son yolda izni sorma; son yolda kapsamı sorma; son yolda önerilen kişiyi kabul et; son yolda havuz üyesini kabul et; son yolda işi tutanı kabul et; okunamayan hesabı kapalı say; doğrulanmış tarihte de sor; tarih değişince doğrulamayı koru; süre hesabına resmî tarihi kat (ayrı koşular) |
| AC-68 | `wcn-agent-proposal-deadline.test.js` + ekran kanıtı | onaydan sonra etiketi gizle; düğmeyi herkese çiz; yönetici metnini boş ad olarak çiz; son yolda düğmeyi işi tutana çiz; aynı tarih uyarısını sil (ayrı koşular) |
| AC-69 | `TaskProposalDeadlineOrphanNotificationMongoTests`: yönetici var, yok; soru yanıtsız; ikinci tur; tarih değişti; doğrulanmış | yönetici sorusunu sil; tekrar işaretini yazma; yanıtsızlığı "yok" say (ayrı koşular) |
| AC-70 | `wcn-agent-proposal-deadline.test.js`: önce, aynı gün, sonra, biri boş, saat farkı | karşılaştırmayı ters çevir; aynı günde de uyar; saatle karşılaştır (ayrı koşular) |
| AC-71 | `TaskDepartmentOmittedCallerMongoTests`: §5.1'deki yollar, alan yok; ayar dosyası okuması | işleyicide null'a 400 döndür; anahtarın varsayılanını aç (ayrı koşular) |
| AC-72 | `wcn-history-department.test.js`: gerçek `app.js` ve 7 dil dosyası; ad, boş, tanınmayan · `workcenter-next-l10n-key-guard.test.js` | adı çevirmeden kodu yaz; bir dilde `AuditFieldDepartment` anahtarını sil (ayrı koşular) |
| AC-73 | `tasks-department-shared-payload.test.js`: gerçek `form.js`, `quick-create.js` ve `app.js` ile dört yolun gönderdiği istek; `form-page.js` ile tam sayfa | departman zorunluluğunu `validateDraft`'a taşı; `buildCreatePayload`'a `departmentCode: ''` yaz; tam sayfadaki denetimi sil (ayrı koşular) |
| AC-74 | `TaskTemplateDepartmentFormTests` ve `TaskRecurrenceRuleDepartmentFormTests` (`frontend/Diten.Web.Tests`, gerçek gövde kurucuyla; `TaskTypeConcurrencyFormTests` örneği; ayrıca Gateway yanıtından form modeline ve formdaki alana geri okuma) + `TaskRecurrenceRuleCrudTests` (boş metin siler; alansız güncelleme korur; detay yanıtı departmanı taşır) ve `TaskTemplateChainCrudTests` (detay yanıtı departmanı taşır) | alanı `ToCreatePayload`'dan çıkar; alanı `ToUpdatePayload`'dan çıkar; temizlenen değeri null gönder; kural güncellemesinde null geleni alana ata; sunucunun detay yanıtından alanı çıkar; form modelinden alanı çıkar; `_Form.cshtml`'de alanın bağını sil. Hepsi şablon ve kural için ayrı ayrı (ayrı koşular) |
| AC-75 | `TaskProposalOwnerSelfApprovalMongoTests`: hedef sahip (izinli amir varken), başka ajanın sahibi, sahibin üyesi olduğu havuz, onay, ret, devralınmış öneri, ajanın onay denemesi | sahip dalını sil: öneri amire düşer; dalı her ajanın sahibine aç; dalı havuza da aç; onaydan sonra kabul beklet; kapsam sor; `SELF_APPROVED` yazma; kodu servis hesabına da döndür (ayrı koşular) |

### 17.2 Bilerek değişecek var olan testler (kapalı liste ve tür testleri arandı)

| Test | Neden | Dilim |
|---|---|---|
| `Tasks/TaskFieldHistoryTests.cs:96` (tam 10 değişiklik) | `department` kodu eklenir → 11 | DL-1 |
| `WorkAggregation/WorkflowProductIdentityWorkItemContractTests.cs:102` | projeksiyona yeni alan: "bilerek yok" listesine yazılır | DL-3, DL-6, DL-8 |
| `Tasks/WorkReportExportTests.cs:483` (CSV başlığı) | yeni sütun | DL-3 |
| `Tasks/TaskTransitionLogTests.cs:46` ve `:321` | yedi yeni geçiş türü: her biri için senaryo ve kod | DL-5, DL-8 |
| `Audit/AuditOutboxWorkerTests.cs:87` (beş hatadan sonra `DeadLetter`) | satır durumu aynı kalır; yeniden kuyruğa alınabilir işareti eklenir | DL-4 |
| `Audit/TransactionOwnedAuditCommandGuardTests.cs:26` | iki komut kapalı listeye girer | DL-4 |
| `Tasks/TaskNotificationTemplateTests.cs:29` | `platform.tasks.proposed` listeye eklenir | DL-7 |
| Auth'un sabit kayıtları | §5.2 tablosu | DL-5 |
| `AuditTrailStandardTests` Platform sayıları (borç 139, istisna 5) | borç 129, istisna 6 (§21) | DL-2, DL-4, DL-8, DL-9 (borçtan düşen: DL-2 altı, DL-4 iki, DL-8 bir, DL-9 bir; istisna DL-2'de bir artar) |
| `docs/roadmap/backlog/page-help-ledger.md` sayıları | üç satır düşer ve başlıktaki kiracı tavanı aynı sayıda azalır | DL-1 (TASKCREATE, TASKEDIT), DL-3 (WORKCENTER) |
| `tasks-department-shared-payload.test.js` (DL-1 yazar) | hızlı panel, alt görev paneli ve hızlı alt görev artık departman gönderir; ajanda göndermez | DL-2 |
| Web: `work-report-layout.test.js:255` (seçici listesi), `workcenter-next-fixture-contract.test.js`, `task-transition-contract.test.js`, `tasks-form-grid-structure.test.js` | yeni süzgeç, yeni alan, yeni kod, yeni form hücresi | DL-1, DL-3, DL-5 |

`TaskTypeTests.cs:96` (19'luk liste) **değişmez** (PK-1). `TaskWorkItemKanbanTargetStatusTests.cs:60` planlı görevin kabulde yerinde kaldığını kart için
zaten ölçer; işleyicinin kendisini ve öneri yolunu AC-43 ölçer.

Gerçek ortam kanıtı: sayfa ekranları 1440 / 768 / 390 genişlikte, açık ve koyu temada, Arapça sağdan sola; çizimle yan yana.

## 18. Ready-for-dev Checklist

- [x] A-1 (PK-1), A-6 (SK-16) ve A-7 (PK-2) kapandı (2026-12-29).
- [ ] **İlk onay notu yalnız DL-1, DL-2, DL-3 ve DL-9'u açar.** Hazır not, tek satır: «Yalnız DL-1, DL-2, DL-3 ve DL-9. DL-4, DL-5, DL-6, DL-7 ve DL-8 yeni inceleme ve ayrı onay ister. DL-9 (toplantı parçası) kodu, Toplantı modülünün işleri ana dala girmeden başlamaz; zamanı ayrıca bildirilir.»
- [x] İlk üç dilim için "geliştirmeye hazır" kararı verildi (iş sahibi, 2026-12-29); DL-9 o üçünden DL-2'nin ayrılan parçasıdır. DL-5 … DL-8 ayrıca aşağıdaki maddeleri bekler.
- [x] A-16, A-17 ve A-18 yanıtlandı (PK-6, PK-7, PK-8; 2026-12-30). A-9, A-10, A-12 … A-15 2026-12-29'da kapanmıştı.
- [ ] DL-9 için: Toplantı modülünün işleri ana dalda; başlama zamanı ayrıca bildirildi (PK-9 b).
- [ ] DL-5 ve sonrası için: MOD-0360-FU04 DL-1 ve DL-2 ana dalda; A-20 ve A-23 yanıtlandı.
- [ ] DL-5 kodu başlamadan: izin sorusu ucunun yeni servis kimliği satırı **ayrıca** onaylandı (PK-6).
- [ ] DL-7 için: A-21 yanıtlandı. DL-7 canlıya çıkmadan: bildirimi üreten taramanın o ortamda çalıştığı doğrulandı.
- [x] DL-4 için: A-8 kapandı (PK-4, 2026-12-29).
- [ ] DL-4 için: ortak denetim giden kutusuna dokunuş (yeniden kuyruğa alma, sağlık denetimi, sayaç) GMG-ERP onayında adıyla geçer; iki komutun işlem içi listeye ve deftere girmesi CT kararıdır (AUD-001 §4.4).
- [ ] DL-4 canlıya çıkmadan: alarmın kime gideceği yazıldı. Sağlık denetimi ve sayaç izleme aracına bağlandı.
- [ ] DL-6 için: onay akışını gösteren çizim (onaycının gelen kutusu, "Onayla ve ata", "Devral", ret penceresinin metni, kanıt metni, "Doğrulanmadı" etiketi ve "Tarihi doğruladım", gözden geçiren seçimi).
- [x] DL-7 için: A-11 kapandı (CT kararı, 2026-12-29).
- [ ] MOD-0024-FU04'ün §7'de sayılan satırları güncellendi (on üç madde).
- [ ] DL-5 canlıya çıkmadan: canlıda ajan olmayan servis hesabının görev, onay, toplantı, süre ya da kayıtlı görünüm yazıp yazmadığı ölçüldü (kapı onları da kapsar).
- [ ] Öneri anahtarı verilmeden: DL-5 ve DL-6 canlıda; MOD-0360-FU04 "canlıda açılış" listesi bitti.
- [ ] Dal gönderilmeden önce tek commit'e indirildi.
- [x] Öneri kurallarında sahip kararı var (SK-9, SK-13 … SK-27).
- [ ] Bağımsız inceleme (CT-APR-02) ve GMG-ERP onay satırı (CT-APR-01).
- [x] PR #584 ve #592 birleşti (2026-12-26).
- [x] MOD-0024-FU02 ile `quick-create.js` ve `app.js` sırası yazıldı: bu paket önce (PK-9, 2026-12-30).
- [ ] AuthService dokunuşu (§5.2) için sahibinin onayı; onay notu şunu yazar: «Sabit kayıtlarda satırlar elle ve gerekçesiyle eklenir (DL-5, §5.2); dilim onayı sahip düzeltmesi sayılır.»
- [ ] Amir bulucuya eklenen yöntem (MOD-0288 alanı, Platform) GMG-ERP onayında adıyla geçer.
- [ ] Denetim defterindeki sayı değişikliği (borç 139 → 129, istisna 5 → 6) CT kararıyla kabul edildi.

## 19. Implementation Notes

### 19.1 Kodda bulunan ve işi etkileyen noktalar

| no | Bulgu | Sonuç |
|---|---|---|
| N-1 | Kural: alan tanımını kaydetmek var olan görme ve değiştirme kısıtını korur; okuma yanıtı ikisini de döndürür. | DL-4 (AC-21) |
| N-2 | Şablonlu yinelenen kuralda görevin birimini şablon yolu belirler (`services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/Handlers/CommandHandlers/CreateTaskItemFromTemplateHandler.cs:62`). | Birim kapsam dışı (§20). Departman kuralın kendisinden taşınır; AC-15 dört birleşimi ölçer. |
| N-3 | Bugünkü "Departman burada belirlenmez… yinelenen kurala aittir" notu var, ama yinelenen kural formunda birim ya da departman alanı yok. | DL-2 kural formuna departman ekler |
| N-4 | Kabul, yalnız **"Açık"** görevi "Devam ediyor" yapar (`services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/Handlers/CommandHandlers/TaskItemTransitionHandlers.cs:111`; talepte `:216`). Kişi kabulden önce planlayabilir; o görev kabulden sonra "Planlandı" kalır ve ayrıca başlatılır. Havuzdan alma durumu hiç değiştirmez. Çizimdeki "Açık durumuna alır" cümlesi iki durumda da yanlıştır. | PK-2: kural değişmez; AC-43 ölçer, çizim düzelir |
| N-5 | Organizasyon biriminde "birim tipi: Departman" diye bir seçenek zaten var. Yeni alanın etiketi "Varsayılan departman" olur; tip alanıyla karışmasın diye altına bir cümle yazılır. | DL-1 |
| N-6 | Hesap türünün kaynağı AuthService'tir (`services/Diten.AuthService/src/Diten.AuthService.Domain/Enums/AccountKind.cs:17`). DL-5 hesap türünü oturum anahtarındaki `account_kind` alanından, ajan bilgisini Auth'un iç ucundan sorar; kendi tahminini yazmaz. | §7; kaynağı MOD-0360-FU04 DL-1 ve DL-2 |

### 19.2 Öneri akışı

| Adım | Kayıt | Görev |
|---|---|---|
| Ajan önerir | `Proposal.Decision = Pending`, hedef `Proposal` içinde | `Offered`, `OfferedToUserId` = onaycı; sahipsiz; birim = hedefin birimi |
| Ajan düzeltir | `UpdatedAt`, `AgentTitle`, `AgentDescription` | sürüm artar; hedef değiştiyse ya da kayıtlı onaycı artık uygun değilse onaycı yeniden bulunur; yoksa devralan kalır; geçiş `ProposalUpdated` |
| Yetkili biri devralır | değişmez | `OfferedToUserId` = devralan; sürüm artar; geçiş `ProposalTakenOver` (eski ve yeni onaycı) |
| Tarih doğrulanır | `DeadlineVerifiedAt`, `DeadlineVerifiedByUserId` | sürüm artar; geçiş `ProposalDeadlineVerified`. Onaydan önce de sonra da olur |
| Onaycı onaylar | `Accepted`, kim, ne zaman | kişi → `Person`, kabul bekler (onaycının kendisiyse `SelfAssigned`, CT-19); havuz → `PositionPool`. Atama kaydında atayan onaycıdır; "görev atandı" bildirimi gider; geçiş `ProposalApproved` (kendi onayında `ReasonCode` = `SELF_APPROVED`). Seçilen gözden geçiren aynı yazımda göreve geçer (PK-5 b). **Departman ajanın önerdiği kalır.** |
| Kişi kabul eder / havuzdan alınır | değişmez | bugünkü kabul ve alma (N-4) |
| İş geri verilir | değişmez | iş **onaylayana** döner ve kabulünü bekler (CT-17) |
| Onaycı reddeder | `Rejected`, neden | `Cancelled`, `OfferedToUserId` boş; geçiş `ProposalRejected` |

Yeni geçiş türleri sona eklenir (numara kaydedildiği için sıra değişmez): `ProposalUpdated`, `ProposalTakenOver`, `ProposalApproved`,
`ProposalRejected`, `ClosureSuggested`, `ClosureSuggestionDismissed`, `ProposalDeadlineVerified`. Kapanış önerisi yalnız ajanın **kendi** önerisinden doğmuş görev için açılır;
aynı anda tek açık öneri olur. Görev bitince açık öneri kendiliğinden kapanır.

**"İsteyen"i soran yerler (CT-17; c47c22d7f'de sayıldı).** Hepsi `RequesterOf`'a geçer, öneri taşımayan görevde sonuç aynıdır:

| Yer | Soru |
|---|---|
| `services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/Handlers/CommandHandlers/TaskItemTransitionHandlers.cs:533`, `:978`, `:2173-2207`, `:2331` | iptal hakkı, tamamlandı bildirimi, geri verme, yeniden atama |
| `services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/Handlers/CommandHandlers/ClaimTaskItemHandler.cs:135`, `services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/Handlers/CommandHandlers/TaskCommentHandlers.cs:162` | üstlenildi ve yorum bildirimi |
| `services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/Attachments/TaskAttachmentHandlers.cs:45` | ek yönetimi |
| `services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/Providers/TaskWorkItemProvider.cs:505`, `:1122`, `:1239`, `:2040`, `:2609-2611`; `services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/Providers/TaskApprovalSourceResolver.cs:101` | başlatan satırı, düğmeler, ekranda isteyen adı |
| `services/Diten.Platform/src/Diten.Platform.Application/Features/Meetings/Handlers/CommandHandlers/MeetingTaskBridgeCommandHandlers.cs:426` | gözden geçirme toplantısı |
| `services/Diten.Platform/src/Diten.Platform.Infrastructure/Persistence/Repositories/WorkReportRepository.cs:576` | raporda "kendi işlerim" kapsamı (karar veren eklenir) |

`CreatedByUserId` okumayı sürdüren: ajanın kendi önerisini okuması, talep kuralları (`TaskRequestPolicy`; öneride `IsRequest` kapalıdır) ve kaydı açanın izi.

**Karar verenin listeleri.** Bugünkü "başlattıklarım" okuması kaydı açana bakar ve kapanmış işi dışlar (`services/Diten.Platform/src/Diten.Platform.Infrastructure/Persistence/Repositories/TaskRepositories.cs:125-134`). Yanına iki okuma eklenir: onayladıkları (kapanmamış; "Başlattıklarım"
satırı sayılır) ve reddettikleri (kapalı; eylemsiz, "Geçmiş"). Onayladığı iş bitince "Başlattıklarım"dan bugünkü gibi düşer.

**Devralacak kişi öneriyi nerede görür.** Kapsamı hedefin birimini içeren kişi görevi bugünkü kuralla zaten okur (`services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/Services/TaskReadAccessPolicy.cs:314-324`); bekleyen öneriler İş Raporu'nun listesindedir (SK-9). Ayrı bir
"onaycısı ayrılan öneriler" listesi ve uyarısı **yoktur** (§20). Önerilen kişi bu yoldan da okuyamaz (CT-24).

Talep kurallarından öneriye **geçmeyenler:** ret sonrası işin gönderene dönmesi, "geri çek" ve "yeniden öner" (ajana
kapalı), gönderenin talep izni.

### 19.3 E-posta

Yeni olay `platform.tasks.proposed`; şablon 7 dilde, "görev atandı" e-postasının kabuğuyla. Alıcı: yalnız onaycı. Görevin
bildirim tercihi ve ana anahtar geçerlidir. Metinde ajan adı, görev adı, önerilen kişi ya da havuz, departman ve varsa bitiş tarihi vardır;
kanıt metni **yazılmaz**.

**Departman adı nereden gelir (CT-16; koddan ölçüldü).** E-posta bugün kişinin değil **kiracının** diliyle, tek gönderimle gider
(`services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/Services/TaskNotificationService.cs:42-53`).

| Kaynak | Ölçüm | Sonuç |
|---|---|---|
| Web dil dosyaları (`TaskTypesIndex.{dil}.resx`) | 19 ad 7 dilde var; dosya Web'dedir, Platform çalışırken okuyamaz | ekranın kaynağı kalır |
| Referans verisi | görev departmanı seti yok. `department-type` müşteri kişisinin bölümüdür (beş değer; yazım şablonunda yalnız en ve tr) | kullanılmaz |
| Platform'daki etiket tablosu | öncelik adı bugün böyle gelir: `services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/Services/TaskEmailContent.cs:21` | **öneri** |

Tek öneri: aynı sınıfa `DepartmentLabel(kod, dil)`. Bedeli 21 × 7 adın ikinci kopyasıdır; AC-49'un testi Web dosyalarını okuyup eşitliği ölçer, bu yüzden biri
değişip öteki kalamaz. Kiracı kendi departman listesini yazabilir hâle gelirse (§20) iki kopya birlikte referans verisine taşınır.

### 19.4 Ortak okuma

Projeksiyona iki blok eklenir: `departmentCode` ve `proposal` (durum, ajan kodu, sahibi, numara, önerilen kişi ya da havuz, kanıt metni,
ajanın beyanı, insan doğrulaması ve doğrulayacak kişi, tarihler, karar, ret nedeni). Ret açıklaması görevi okuyan insana ve **öneren** ajana döner, başka servis hesabına dönmez; onaycı ve karar veren ajana karardan sonra da verilmez (AC-54), bu yüzden ajana "doğrulayacak kişi" de
verilmez. Öneri bloğundaki **sahip bilgisi** (ajanın sahibi: ad ve kimlik) yalnız insana döner, servis hesabına boş döner (CT seçimi, 2026-12-29). FU01'in sekme kuralı bu alanı okur (§7).

### 19.5 Page Help (UXH-001)

- Yazılacak: `Help.WORKCENTER.*`, `Help.TASKCREATE.*`, `Help.TASKEDIT.*` (`Purpose`, `Audience`, en çok 5 adım) 7 dilde.
  TASKCREATE ve TASKEDIT DL-1'de, WORKCENTER DL-3'te yazılır; satırları defterdedir (`docs/roadmap/backlog/page-help-ledger.md:229`, `:232`, `:267`).
- TASKTEMPLATES, TASKRECURRENCERULES, TASKFIELDDEFINITIONS, TASKWORKREPORT, ORGANIZATIONUNITS borçta kalır; bu paket borcu
  büyütmez.
- Tur gerekmiyor.

### 19.6 Plan kaynağı

Plan satırı bu taslağa verilmedi; tabloya "plan satırı yok" yazıldı, değer uydurulmadı.

### 19.7 r6 incelemesinin bulguları

Hepsi c47c22d7f kodunda okundu; reddedilen bulgu yok.

| Bulgu | Yer |
|---|---|
| B-1 iade edilen iş | CT-17, §19.2, AC-51 |
| B-2 onaycı kilidi | CT-18, §10, §13, AC-52, AC-53 |
| B-3 karar verenin okuması | §14, §19.2, AC-30, AC-34 |
| B-4 servis hesabı kapısı | §14, AC-27 |
| B-5 yineleme anahtarı | CT-20, §4, AC-28 |
| B-6 bekleyen öneride yazmalar | §10, AC-48 |
| B-7 alan tablosu | §12.1, CT-21, AC-55 |
| B-8 canlı kapısı | SK-19, §14, §18 |
| B-9 ret nedeni | §11, AC-30, AC-36, A-14 |
| B-10 not ve iç uç | §8, AC-39, AC-57 (not komutu ajana DL-8'de açılır) |
| B-11 servis hesabı, sahibin kendi işi | CT-19, §5.2, AC-58 |
| B-12 onaycının kimliği | §14, AC-54 |
| B-13 dilim sınırı | AC-32, AC-46, AC-57 (DL-8); AC-56 (DL-5) |
| B-14 başka kiracının birimi | AC-42 |

### 19.8 Bugünkü "kim kime iş atar" kuralı (ölçüldü)

Kod 5435b5a6e'de okundu (bu dosyalar c47c22d7f ile aynıdır); çalıştırılmadı.

| Soru | Bugünkü kural | Yer |
|---|---|---|
| İzin | `platform.tasks.assign` | `services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/Services/TaskAssignmentGuard.cs:106` |
| Hedef uygun mu | etkin pozisyonu olmalı, birimi arşivde olmamalı | `services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/Services/TaskAssigneeEligibility.cs:47-71` |
| Kapsam | şu dört yoldan **biri** yeter: aynı tüzel kişi · hedefin pozisyonu amir zincirinde altımda (şirket sınırını aşabilir) · hedefin birimi benim birimim ya da altı · pozisyon benim pozisyonum | `services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/Services/TaskAssignmentScopeResolver.cs:112-116` |
| Birim, pozisyon ve tüzel kişi bilgisi | etkin pozisyon atamalarından; tüzel kişi birimin kaydından alınır ve ana veriden doğrulanır | `services/Diten.Platform/src/Diten.Platform.Application/Authorization/OrgDataScopeResolver.cs:50-115`, `:241-277` |
| Amir | kişinin ilk etkin koltuğu → `ReportsToPositionId` → o koltuktakiler; boşsa bir üst, en çok 32 | `services/Diten.Platform/src/Diten.Platform.Application/Features/OrganizationSeats/LineManagerResolver.cs:51-89` |
| Departman | **bakılmaz.** Departman yetki vermez (CT-5) | — |

**Sahip kuralına (SK-21) oturan:** etkin pozisyondaki amirin kapsamı, zincirde altındaki kişiyi içerir (araya arşivlenmiş pozisyon girmedikçe). Amirin işi atayabilmesi için eksik kalabilecek tek şey **izindir**.

**Oturmayan üç yer ve bu paketteki karşılığı:**

1. Aynı şirkette atama izni olan herkes o kişiye iş atayabilir. "Atayabilen" ölçüsü tek başına alıcıyı belirlemez; alıcı CT-12 sırasıyla seçilir (CT-22).
2. Amir bulucu amirin **kim** olduğunu, Auth izninin **olup olmadığını** söyler (CT-23). İzni olmayan amir atlanır ve birimdeki izinli yöneticiye bakılır (CT-12).
3. Kural departman tanımaz. "O departmandaki yetkili", önerilen kişinin amiri, o atayamıyorsa birimindeki izinli yöneticidir (SK-26); görevin departman kodu onaycıyı değiştirmez (AC-60).

**Bugünkü gelen kutusuyla fark.** Talep (`Offered`) bugün yalnız yöneltildiği kişinin listesine düşer (`services/Diten.Platform/src/Diten.Platform.Infrastructure/Persistence/Repositories/TaskRepositories.cs:153-165`) ve ekip listesine girmez; öneri bunu değiştirmeden kullanır.
Yeni olan: alıcının CT-12 sırasıyla bulunması ve sekmenin Havuz yerine Gelen Kutusu olması (DL-6).

**Görev detayı ayrı kuraldır.** Okuma izni olan ve kapsamı görevin birimini içeren kişi görevi bağlantıdan, rapor izni varsa İş Raporu'ndan okur (`services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/Services/TaskReadAccessPolicy.cs:314-324`). Önerilen kişi onaydan önce bu iki yoldan
da okuyamaz (SK-25, CT-24).

### 19.9 Denetim olayı ayarla aynı yazımda (PK-4; koddan ölçüldü, çalıştırılmadı)

| Parça | Bugünkü düzen | Yer |
|---|---|---|
| Aynı yazım | işleyici, iş verisini ve denetim olayını tek Mongo işleminde yazar | örnek işleyici `services/Diten.Platform/src/Diten.Platform.Application/Features/RecordCodes/Handlers/CommandHandlers/AlignRecordCodeGroupPrefixHandler.cs:104`, `:166` |
| Tek giriş | `CanonicalTransactionalAuditOutboxWriter`: aktörü doğrular, yükü kurar | `services/Diten.Platform/src/Diten.Platform.Application/Features/Audit/CanonicalTransactionalAuditOutboxWriter.cs:41` |
| Saklama | `audit_outbox`, işlem oturumuyla; teslim edilemeyecek yük hiç yazılmaz | `services/Diten.Platform/src/Diten.Platform.Infrastructure/Persistence/Repositories/AuditOutboxRepository.cs:59`, `:78` |
| Teslim | arka plan işi 5 saniyede bir okur; satır veritabanındadır, yeniden başlatma onu etkilemez | `services/Diten.Platform/src/Diten.Platform.Infrastructure/Services/Audit/AuditOutboxWorker.cs:7`, `services/Diten.Platform/src/Diten.Platform.Infrastructure/Services/Audit/AuditOutboxWorkerOptions.cs:6-10` |
| Yeniden deneme | en çok 5 deneme (30 saniyeden başlayan artan ara), sonra `DeadLetter`; satır silinmez | `services/Diten.Platform/src/Diten.Platform.Infrastructure/Persistence/Repositories/AuditOutboxRepository.cs:319`, `services/Diten.Platform/src/Diten.Platform.Infrastructure/Services/Audit/AuditOutboxProcessor.cs:149` |
| Alarm | günlük satırı | `services/Diten.Platform/src/Diten.Platform.Infrastructure/Services/Audit/AuditOutboxProcessor.cs:163` |

**DL-4'ün eklediği** (yeni giden kutusu yazılmaz):

- `CreateTaskFieldDefinitionCommand` ve `UpdateTaskFieldDefinitionCommand` işlem içi denetime geçer: `TaskFieldDefinitionAuditIntent.EnqueueAsync`, kategori `Tasks`; depo aynı işlem oturumunu alır. Merkezi boru bu iki komutu atlar, çift olay doğmaz.
- **Yeniden kuyruğa alma:** geçici hatayla `DeadLetter` olan satır `Retryable` işareti alır ve saatte bir yeniden denenir, sayı sınırı yoktur. Yük eşleme ve kayıt doğrulama (`ValidateAppend`) hatası kalıcıdır, `Retryable` olmaz. İşareti olmayan eski satırlara dokunulmaz. Aynı olay iki kez düşmez (var olan tekrar anahtarı). Yeniden denenen satır yeni olayların önüne geçmez: her turda önce bekleyen yeni satırlar alınır, yeniden deneme yalnız boş kalan yerleri kullanır. Saatlik tur satır başına tek denemedir; deneme sayacı buna göre açıkça ele alınır.
- **Alarm:** yeni sağlık denetimi `audit-outbox`; hiçbir zaman `Unhealthy` olmaz, servis trafikten düşmez. `Degraded` iki durumda olur: en eski bekleyen 15 dakikayı geçince ya da `Retryable` satır varken. Kalıcı hatalı ve işaretsiz eski satırlar ayrı sayaçta (`audit_outbox_dead_count`) gösterilir; yalnız sayı artınca hata günlüğü yazılır. Teslim bekleyenlerin sayacı `audit_outbox_undelivered_count`'tur. Örnek: `services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit.Core/CentralAuditHealthCheck.cs:12`.

Yeniden kuyruğa alma ve alarm bütün Platform denetim olaylarına yarar; bu yüzden ortak altyapı dokunuşu olarak ayrıca onaylanır (§18). Tanımın silinmesi bu pakette değişmez: izin seçimi yapmaz.

### 19.10 r7 → r9 farkı (dar inceleme için)

| Konu | Değişen yer | Dilim |
|---|---|---|
| A-9, A-13 (r8) | SK-21, SK-22, CT-12, CT-18, CT-19, CT-22, CT-23, §5.2, §13, §19.8, AC-25, AC-47, AC-50, AC-53, AC-59, AC-60 | DL-5 |
| Soru A-12 | SK-23, CT-17, §7 | DL-5 |
| Soru A-14 | SK-24, §4, §11, §19.4, AC-30, AC-36 | DL-5, DL-6 |
| Soru A-15 | SK-25, CT-24, §13, §19.2, §19.8, AC-56 (test), AC-64 | DL-5 |
| Soru A-8 | PK-4, CT-27, §4, §5, §11, §13, §17.2, §19.9, §21, AC-61 … AC-63 | DL-4 |
| A-10 a, b, c | PK-5, CT-25, CT-26, §4, §10 … §12.1, §19.2, §21, AC-65 … AC-68, AC-35 | DL-5, DL-6 |
| Boyut | §22, §22.1 | DL-4, DL-5, DL-6 |

DL-1, DL-2 ve DL-3'ün dosya, bağımlılık, ölçüt, test, dilim ve boyut satırları değişmedi.

### 19.11 r9 → r10 farkı

| Bulgu | Değişen yer | Dilim |
|---|---|---|
| D-1, D-2 | §19.9, AC-62 | DL-4 |
| D-3, D-4 | CT-24, §13, AC-64 | DL-5 |
| D-5 | CT-18, AC-52 | DL-5 |
| D-6, D-7, D-8 | CT-25, CT-26, §11, AC-67, AC-68, A-17, A-18 | DL-5, DL-6 |
| D-9 | §13, §19.2, AC-31 | DL-5 |
| D-10 | §11, AC-36 | DL-6 |
| C-1 | §7, §12.1, §18 | DL-5 |
| C-2 | §5.2, §8, AC-50, AC-58 | DL-5 |
| C-3 | CT-12, CT-18, AC-53 | DL-5 |
| C-4 | §10, AC-48 | DL-5 |
| C-5 | §14 | DL-5 |

DL-1, DL-2 ve DL-3'ün satırları değişmedi.

### 19.12 r10 → r11 farkı

Beşi de CT seçimidir (2026-12-29); sahip kararı değildir.

| Konu | Değişen yer | Dilim |
|---|---|---|
| Yorumda yazar adı, yorum bildirimi, karardan sonra onaycı | CT-28, §5, §7, §14, §19.4, AC-54 | DL-5 |
| Doğrulama hakkının devri: kaynak ve okunamama | CT-25, §8, AC-67, A-17 | DL-5 |
| `taskTypeCode`: yalnız öneri ucunda etkin tür | §12.1, AC-55 | DL-5 |
| `startAt`: geçerli tarih | §12.1 | DL-5 |
| `country`, `product`, `procedure` | §7, §18 | DL-5 |

DL-1, DL-2 ve DL-3'ün satırları değişmedi.

### 19.13 r11 → r12 farkı

| Bulgu | Değişen yer | Dilim |
|---|---|---|
| E-1 servis hesabına dönen yanıtta insan kimliği | CT-28, §5, §7, §14, AC-54 | DL-5 |
| E-2 doğrulamanın son yolu | CT-25, §10, §11, AC-67, AC-68, A-17 | DL-5, DL-6 |
| E-3 son atayanın kaynağı | CT-25 | DL-5 |
| MOD-0024-FU02 dosya sırası | §7, §18 | DL-2, DL-3 |

DL-1, DL-2 ve DL-3'ün dilim, ölçüt ve test satırları değişmedi.

### 19.14 r12 → r13 farkı

| Konu | Değişen yer | Dilim |
|---|---|---|
| Künye `ready-for-dev`, yalnız DL-1 … DL-3; hazır onay notu | künye, giriş, §18, kimlik kaydı | DL-1, DL-2, DL-3 |
| Doğrulamanın son yolunda hariç tutulanlar (CT seçimi) | CT-25, §11, AC-67, AC-68, A-17 | DL-5, DL-6 |
| Sahip bilgisi yalnız insana döner (CT seçimi) | §19.4, AC-54 | DL-5 |

DL-1, DL-2 ve DL-3'ün dilim, ölçüt ve test satırları değişmedi.

### 19.15 r13 → r14 farkı

| Konu | Değişen yer | Dilim |
|---|---|---|
| PK-6 izin sorusu ucu, onaycı sırası, yanıtsızlık, servis kimliği | SK-21 (işaret), CT-12, CT-23, §5, §5.2, §7, §8, §13, §18, §19.8, AC-47, AC-50, AC-58, AC-59 | DL-5 |
| PK-7 doğrulama hakkı ve bildirim | CT-25, §5, §8, §11, §13, AC-67, AC-69 | DL-5, DL-6, DL-7 |
| PK-8 tarih uyarısı | CT-26, §11, AC-70 | DL-6 |
| PK-9 dosya sırası ve iki şart | giriş, §2, §7, §12, §18, §22.2, AC-14, AC-71 | DL-1, DL-2 |
| F-2 (r13 kontrolü): havuz üyesi son atayan sayılmaz | CT-25, AC-67 | DL-5 |
| Açılan sorular | A-19, A-20, A-21 | DL-5, DL-7 |

DL-1'in AC-1 … AC-12'si ve DL-3'ün satırları değişmedi. Alıntı yapılan kod dosyaları b773832ca'da yeniden karşılaştırıldı: `ExplicitGrantOnlyPermissions.cs` dışında c47c22d7f ile aynıdır.

### 19.16 r14 → r15 farkı

| Konu | Değişen yer | Dilim |
|---|---|---|
| DL-2 bölündü: AC-16 ve toplantı dosyaları DL-9'a geçti; onay notu | künye, giriş, PK-9, §2, §5, §5.1, §7, §17.2, §18, §22 | DL-2, DL-9 |
| Toplantı köprüsüne DL-5 de dokunur; sırası yazıldı | §7, §22.2 | DL-5 |
| A-19 tek karar: amirde izin yoksa sıra | SK-21 (işaret), PK-6, CT-12, §13, §18, §19.8, §20.1, AC-47 | DL-5 |
| Yalnız gereği yazan cümleler | CT-23, CT-28, §7, §12.1, §14, §18, N-2, N-6, §19.8, §20 | DL-5; ötekilerde anlam aynı |

DL-1 ve DL-3'ün dilim, ölçüt ve test satırları değişmedi. AC-13 … AC-16'nın metni ve test satırları da değişmedi; yalnız AC-16'nın dilimi değişti.

### 19.17 r15 → r16 farkı

| Konu | Değişen yer | Dilim |
|---|---|---|
| A-19 kapandı: SK-26 | SK-21, SK-26, PK-6, CT-12, §7, §13, §14, §18, §19.8, §20.1, §22.2, AC-47 ve testi | DL-5 |
| Bu kararın açtığı soru | A-22; CT-19, AC-58 | DL-5 |

DL-1, DL-2, DL-3 ve DL-9'un dilim, dosya, ölçüt ve test satırları değişmedi.

### 19.18 r16 → r17 farkı

| Konu | Değişen yer | Dilim |
|---|---|---|
| F-1 geçmişte departman adı | §5, §11, AC-72, `app.js` sırası (§2, §7, §22.2) | DL-1 |
| F-2 form gövdesi | §5, §11, AC-74 | DL-2 |
| F-3 denetim defteri | §5, §17.2, §22 | DL-2 |
| F-4 ortak form işlevi | §11, §17.2, AC-73 | DL-1, DL-2 |
| F-5 yardım metni ve borç defteri | §5, §17.2, §19.5 | DL-1, DL-3 |
| F-6 yalnız karar ve tarih | §1.1, CT-22, §18 | — |
| A-22 kapandı: SK-27; açılan soru A-23 | SK-21, SK-27, CT-12, CT-19, §7, §10, §13, §14, §18, §19.2, §21, AC-47, AC-58, AC-59, AC-75 | DL-5 |

Onay notu değişmedi.

## 20. Follow-up Items

- Yinelenen kuralın organizasyon biriminin şablon yolunda da göreve yazılması (N-2): ayrı iş.
- İlgili departmanlar; departmana açılan havuz (numarası yok).
- Kiracının kendi departman listesini yazabilmesi: bugün liste kodda sabittir.
- Görev tipi formundaki 19'luk kopya liste ve eskimiş "şimdilik serbest metin" ipucu.
- Gelen Kutusu'nda e-posta içinden onay / ret: bilerek yok; istenirse ayrı güvenlik kararı.
- Onaycısı ayrılmış bekleyen öneriler için liste ya da uyarı; ilk sürümde İş Raporu'ndan bulunur.

### 20.1 Açık kararlar

Kapananlar: A-1 (SK-12, PK-1), A-2 … A-5 (SK-7 … SK-10), A-6 (SK-16), A-7 (PK-2), A-9 (SK-21), A-13 (SK-22), A-8 (PK-4), A-10 (PK-5), A-12 (SK-23), A-14 (SK-24), A-15 (SK-25), A-11 (CT kararı, 2026-12-29: evet; teknik karar), A-16 (PK-6), A-17 (PK-7), A-18 (PK-8), A-19 (SK-26), A-22 (SK-27).

| no | Soru (örnekle) | Öneri | Kim | Neyi durdurur |
|---|---|---|---|---|
| A-20 | İzin sorusu ucu ikinci bir evet / hayır sorusunu da yanıtlasın mı: "bu hesap, bu kiracının etkin bir insan hesabı mı?" Örnek: ajan bir servis hesabına iş önerirse reddedilsin; müdür ayrıldıysa tarih doğrulama hakkı başkasına geçsin. Atama izni sorusu bunu söylemez: izni olmayan bir çalışan da "hayır" alır. | Evet; yanıt yine yalnız evet / hayır, kimlik ve kiracı kuralı aynı. **Yanıt bekliyor.** | GMG-ERP | DL-5 |
| A-21 | "Bütün görevleri yönetme izni olan kişi" (PK-7) hangi izindir ve nasıl bulunur? Bugünkü izin listesinde bu adla bir anahtar yok; en yakını `platform.tasks.read-all` yalnız **okuma** iznidir. Örnek: birimde yönetici kalmadı, tarih doğrulanmadı; bildirim kime gitsin? | Yeni anahtar açılmasın: alıcı, `platform.tasks.read-all` izni olan etkin koltuk sahipleridir; izin sorusu ucu bu ikinci anahtarı da kabul eder. Alıcı işi yeniden atatır, izni varsa tarihi kendi doğrular. **Yanıt bekliyor.** | GMG-ERP | DL-7 |
| A-23 | Ajanın sahibi kendisine önerilen işi onaylarken (SK-27) **görev atama izni** de aransın mı? Var olan kurallar iki ayrı yanıt veriyor: insan kendine görev açarken atama izni ve kapsam aranmaz (`services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/Services/TaskAssignmentGuard.cs`, `CheckTargetAsync`); onay ucu ise bu pakette `platform.tasks.assign` ister (§10). Örnek: ajanın sahibi, atama izni olmayan bir çalışan; ajan ona "raporu hazırla" diye önerdi. | Aranmasın: insanın kendine görev açmasıyla aynı kural olur, SK-27 her sahip için çalışır. O zaman onay ucu `platform.tasks.update` ister, atama izni ve kapsam işleyicide yalnız hedef **başkasıysa** (kişi ya da havuz) sorulur. "Aransın" seçilirse izni olmayan sahibin önerisi CT-12'nin olağan sırasına girer. **Yanıt bekliyor.** | iş sahibi ve GMG-ERP | DL-5 |

## 21. Audited Events

Yol **c** = var olan görev etkinlik izi (`gorev-etkinlik-akisi`: işleyici `TaskItem.Declare` çağırır). Yol **a** = Platform
merkezi günlüğü. Servisin denetim altyapısı vardır (`tests/architecture/audit-ledger/Diten.Platform.md`).

| Komut | Olay adı | Nesne (tür) | Yol | Önceki/sonraki ya da değişen alanlar | İstisna sınıfı + gerekçe |
|---|---|---|---|---|---|
| CreateTaskItemCommand | created | TaskItem | c | — | — |
| UpdateTaskItemCommand | edited | TaskItem | c | `department` dahil alan farkı | — |
| AcceptTaskItemCommand | accepted | TaskItem | c | kabul eden (bugünkü) | — |
| DeclineTaskOfferCommand | declined | TaskItem | c | bugünkü; bekleyen öneride çalışmaz | — |
| TransitionTaskItemCommand | bugünkü olaylar | TaskItem | c | bugünkü | — |
| ReturnTaskItemCommand | returned | TaskItem | c | bugünkü; yeni sahip = isteyen (CT-17) | — |
| ReassignTaskItemCommand | bugünkü olay | TaskItem | c | bugünkü | — |
| CreateTaskProposalCommand | created | TaskItem | c | öneren ajan, numara | — |
| UpdateTaskProposalCommand | proposalUpdated | TaskItem | c | alan farkı | — |
| TakeOverTaskProposalCommand | proposalTakenOver | TaskItem | c | eski ve yeni onaycı | — |
| ApproveTaskProposalCommand | proposalApproved | TaskItem | c | onaylayan, hedef; onaylayan hedefin kendisiyse `ReasonCode` = `SELF_APPROVED` | — |
| RejectTaskProposalCommand | proposalRejected | TaskItem | c | neden kodu | — |
| VerifyTaskProposalDeadlineCommand | proposalDeadlineVerified | TaskItem | c | doğrulayan, tarih | — |
| SuggestTaskClosureCommand | closureSuggested | TaskItem | c | — | — |
| DismissTaskClosureSuggestionCommand | closureSuggestionDismissed | TaskItem | c | — | — |
| CreateTaskItemFromTemplateCommand | task.created-from-template | TaskItem | a | şablon kimliği | — |
| CreateTaskFromMeetingCommand | task.created-from-meeting | TaskItem | a | toplantı kimliği | — |
| GenerateDueRecurringTasksCommand | — | — | — | — | İ2 — zamanlayıcının tetikleyicisidir; ürettiği her görev `CreateTaskItemCommand` ile iz bırakır |
| CreateTaskTemplateCommand | task-template.created | TaskTemplate | a | Name, DefaultDepartmentCode | — |
| UpdateTaskTemplateCommand | task-template.updated | TaskTemplate | a | aynı, önce/sonra | — |
| CreateTaskRecurrenceRuleCommand | task-recurrence-rule.created | TaskRecurrenceRule | a | Name, DepartmentCode | — |
| UpdateTaskRecurrenceRuleCommand | task-recurrence-rule.updated | TaskRecurrenceRule | a | aynı, önce/sonra | — |
| CreateTaskFieldDefinitionCommand | task-field-definition.created | TaskFieldDefinition | a | Code, EditPermission, ViewPermission; iz `platform-islem-ici` (CT-27) | — |
| UpdateTaskFieldDefinitionCommand | task-field-definition.updated | TaskFieldDefinition | a | aynı, önce/sonra; iz `platform-islem-ici` (CT-27) | — |
| AddTaskCommentCommand | task-comment.added | TaskComment | a | görev kimliği, ajan işareti | — |
| CreateOrganizationUnitCommand | bugünkü olay | OrganizationUnit | a | DefaultDepartmentCode eklenir | — |
| UpdateOrganizationUnitCommand | bugünkü olay | OrganizationUnit | a | DefaultDepartmentCode, önce/sonra | — |

**Deftere etkisi.** Bugün borçta duran on komut kapanır: şablon (2), kural (2), alan tanımı (2), not (1), şablondan görev (1),
toplantıdan görev (1), süpürme (1; istisnaya geçer). Borç 139 → 129, istisna 5 → 6. Sayı değişikliği CT kararıdır.

**Kayda yazılmayan:** not metni, ret açıklaması, kanıt metni, kişi adı ve e-posta. Modülün bu pakette dokunulmayan diğer
yazma komutları defterdeki bugünkü yerinde kalır.

## 22. Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | Departman çekirdeği: görevde alan, birimde varsayılan, tam sayfa form (AC-1 … AC-12, AC-71 … AC-73) | Entity Fields, Validation Rules, Frontend File Contract, Audited Events | E3 HTTP + Mongo, E4 ekran | plan kimliği yok | plan satırı yok |
| DL-2 | Diğer görev açma yolları: hızlı panel, alt görev, ajanda, şablon, yinelenen kural (AC-13 … AC-15, AC-74) | Repo Scope, Validation Rules, Frontend File Contract, Audited Events | E3 HTTP + Mongo, E4 ekran | plan kimliği yok | plan satırı yok |
| DL-9 | Toplantıdan açılan görevde departman; DL-2'den ayrılan parça (AC-16) | Repo Scope, Validation Rules, Frontend File Contract, Audited Events | E3 HTTP + Mongo, E4 ekran | plan kimliği yok | plan satırı yok |
| DL-3 | Görev Merkezi sütunu ve süzgeci, İş Raporu kırılımı (AC-17 … AC-20) | Frontend File Contract, Test Expectations | E3 HTTP + Mongo, E4 ekran | plan kimliği yok | plan satırı yok |
| DL-4 | Kim değiştirebilir ve üç ek alan; DL-1'den bağımsız (AC-21 … AC-24, AC-61 … AC-63) | Authorization Convention, Validation Rules, Frontend File Contract, Audited Events | E3 HTTP + Mongo, E4 ekran | plan kimliği yok | plan satırı yok |
| DL-5 | Ajan önerisi sunucusu, onay adımı ve servis hesabı kapısı (AC-25 … AC-33, AC-42 … AC-48, AC-50 … AC-56, AC-58 … AC-60, AC-64 … AC-67, AC-75) | Authorization Convention, Failure Path to Verify, Backend File Convention, Audited Events | E3 HTTP + Mongo | plan kimliği yok | plan satırı yok |
| DL-6 | Öneri ekranları: liste, detay, onay, ret (AC-34 … AC-36, AC-68, AC-70) | Frontend File Contract, Test Expectations | E4 ekran, çizimle yan yana | plan kimliği yok | plan satırı yok |
| DL-7 | Öneri e-postası ve doğrulanmamış tarih bildirimi (AC-37, AC-49, AC-69) | Implementation Notes, Test Expectations | E3 HTTP + Mongo, gelen kutusunda görüntü | plan kimliği yok | plan satırı yok |
| DL-8 | Kapanış önerisi ve notta Ajan işareti (AC-38, AC-39, AC-57) | Implementation Notes, Frontend File Contract, Audited Events | E3 HTTP + Mongo, E4 ekran | plan kimliği yok | plan satırı yok |

Sıra bağımlılık sırasıdır: önce departman, sonra ajan. DL-2, DL-3 ve DL-9 birbirini beklemez (§22.2). Toplantı parçasının numarası DL-9'dur: denetim araçları yalnız `DL-n` biçimini okur, öteki dilimlerin numarası da kaymaz. Her dilim ayrı PR'dır ve tek başına yayına çıkabilir.

AC-40 ve AC-41 bütün dilimlerde geçerlidir: her dilim kendi komutunun izini ve kendi sayfasının yardım metnini getirir.

### 22.1 Boyut, süre ve geri alma

**Bu sayılar tahmindir, ölçüm değildir.** Boyut, dokunulan dosya listesinden kestirildi (7 dil dosyaları dahil). Süre, bir
kodlama ajanının yazma, derleme ve test turlarıdır; büyük bölümü derleme ve test beklemesidir (tur başına 1,5–2 dakika
**varsayıldı**, ölçülmedi). İnceleme, onay, canlı deneme ve bekleme **dahil değildir**.

| Dilim | Dosya | Satır (test dahil) | Süre | Geri alma |
|---|---|---|---|---|
| DL-1 | ~65 | ~2.250 | 55–90 dk | Kod geri alınır; kayıtlı kodlar belgede kalır, eski kod tanımadığı alanı atlar (`UnknownFieldToleranceMongoTests` bunu görev belgesi için ölçüyor) |
| DL-2 | ~42 | ~1.350 | 25–45 dk | Kod geri alınır; şablon ve kuraldaki değer okunmaz |
| DL-9 | ~18 | ~350 | 10–20 dk | Kod geri alınır; toplantıdan açılan görevde departmanı yine sunucu doldurur (AC-71) |
| DL-3 | ~43 | ~1.400 | 25–50 dk | Kod geri alınır; veri yazmaz |
| DL-4 | ~40 | ~2.000 | 50–95 dk | Kod geri alınır; alan tanımları, kısıtları ve değişiklik geçmişi belgede kalır. Giden kutusundaki satırlar bugünkü beş denemeyle sürer |
| DL-5 | ~80 | ~6.200 | 150–255 dk | Önce izin geri alınır (yeni öneri durur), bekleyen önerilerin **hepsi** karara bağlanır, onaylanmış açık işler ya biter ya da bir insanın açtığı görevle değiştirilir; sonra kod. Eski kod öneri kurallarını (onaycı, isteyen) bilmez. İndeksler ve Auth'un okuma ucu kalabilir |
| DL-6 | ~22 | ~1.800 | 35–60 dk | Kod geri alınır; bekleyen öneri onaycının Havuz sekmesinde eylemsiz görünür (AC-56). Önce öneri izni geri alınır |
| DL-7 | ~14 | ~950 | 20–45 dk | Olay kapatılır |
| DL-8 | ~22 | ~1.050 | 25–45 dk | Kod geri alınır; açık kapanış önerisi görünmez olur, ajan not yazamaz |

**Boyut sınırı (CT önerisi).** Dilim, tablodaki dosya ya da satır sayısını **dörtte birden çok** aşarsa kod durur, fark yazılır ve bölünüp bölünmeyeceği sorulur; sessizce büyümez. Üretilmiş dosya sayılmaz. DL-5 tek PR için büyüktür: kendi onayına gidecek sürümde
bölünmesi (Auth ucu ve servis kimliği · öneri ve onay · görünürlük ve kapı) değerlendirilir.

### 22.2 Hangi dilim ne zaman başlar

Her dilim için ortak koşul: bu sürümün incelemesi, GMG-ERP onay satırı ve ayrı kod izni.

| Dilim | Ortak koşuldan sonra başlar mı | Beklediği |
|---|---|---|
| DL-1 | **evet, ilk o** | başka bir şey beklemez |
| DL-2 | **evet, DL-1 ana dala girince** | Toplantı modülünü **beklemez**; onun dosyalarına dokunmaz |
| DL-3 | **evet, DL-1 ana dala girince** | DL-2'yi **beklemez**: sütun, süzgeç ve rapor görevdeki alanı okur; o alanı DL-1 yazar |
| DL-9 | hayır | DL-1 ve Toplantı modülünün işleri ana dalda (PK-9 b); zamanı ayrıca bildirilir |
| DL-4 | hayır | yeni inceleme ve kendi onay notu; başka dilimi beklemez |
| DL-5 | hayır | DL-1, DL-4, DL-9; MOD-0360-FU04 DL-1 ve DL-2; A-20, A-23; servis kimliği satırının ayrı onayı |
| DL-6 | hayır | DL-5; onay akışının çizimi |
| DL-7 | hayır | DL-5; A-21 |
| DL-8 | hayır | DL-5 |

**DL-2 ve DL-9 ana dala girene kadar ne olur.** Hızlı panel, alt görev, şablon ve yinelenen kural (DL-2) ile toplantı (DL-9) departmanı sormaz ama çalışır: sunucu, atananın biriminden doldurur; bulamazsa görev boş departmanla açılır ve DL-3'te "Belli değil" görünür (AC-71).

**`app.js`:** DL-1 (yalnız geçmiş cümlesi), DL-2 ve DL-3 dokunur; aynı anda tek dal, sonra giren ana dalı alıp başlar. DL-1 zaten ilktir; CT önerisi: sonra DL-2, sonra DL-3. MOD-0024-FU02 bu dosya için üçünü de bekler (PK-9).
