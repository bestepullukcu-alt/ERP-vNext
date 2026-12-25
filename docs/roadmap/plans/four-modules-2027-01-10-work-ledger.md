# Dört modül · 10 Ocak 2027 — iş yeri defteri

> **Durum: TASLAK — öneri, onay değil.** Kod, paket, kuyruk ya da dağıtım izni vermez. Tutan: CT · Toplantılar ve
> Zaman Çizelgesi. Ölçüm: 2026-12-24, `origin/main` `86cec0052`. Hiçbir şey çalıştırılmadı; dallar git ile ölçüldü.

Kapsam (sahip, 2026-12-24): Toplantılar (MOD-0357), Zaman Çizelgesi (MOD-0280-FU01), Çalışan (MOD-0251) ve
İzin (MOD-0280-FU02) 10 Ocak 2027'ye kadar biter. Paralel çalışılabilir; ayrı klasörde yapılan iş **unutulmaz,
yeniden yapılmaz**.

Teslim listesi (veri, yetki, deneme, canlı, hukuk): `four-modules-2027-01-10-delivery-checklist.md`.

## 1. Kurallar (öneri)

1. **En çok iki kod hattı**, her hattın tek kalıcı klasörü ve tek dalı olur. Yeni iş için yeni klasör açılmaz.
2. Aynı dosyaya iki hat yazmaz. Ortak dosya gerekirse iş sıraya girer.
3. İş başlamadan bu defterin 2. bölümü okunur ve `git worktree list` ile `git for-each-ref --no-merged origin/main`
   koşulur. Aynı konuda dal varsa iş oradan sürer.
4. Bir iş, ana dala girmeden "bitti" sayılmaz. Defterde "kod yazıldı" ile "ana dalda" ayrı yazılır.
5. Hat, önceki işi incelenip birleştirilmeden sonraki işe geçmez. Birleştirme sahibin sözüyle yapılır.
6. Defteri yalnız bu CT yazar; satır, işin başında açılır ve ana dala giren commit yazılınca kapanır.

## 2. Bugün nerede ne var (ölçüldü)

| Konu | Yer | Ana dalda mı | Yapılacak |
|---|---|---|---|
| Toplantılar S28 iş metinleri ve kabul betiği | `chore/ct/mg-ct-02` | Hayır | inceleme bulguları kapanır |
| Toplantılar S28 yarım kodu | Windows makinesi | Hayır | **kullanılmaz** (sahip kararı) |
| Zaman paketi dilim tablosu | `chore/ct/hcm-time-ct-01` | Evet, aynı içerik (`a7364beb7`) | dal yeniden kullanılmaz |
| Zaman paketinin ilk inceleme kaydı (3 dosya, `17f29160`) | `hcm-time-ct-01` klasörü, **git'e hiç girmemiş** | Hayır; aynı içerik CT dalında | 2026-12-25'te CT dalına birebir kopyalandı ve commit edildi. Asılları CT dalı ana dala girene dek silinmez |
| İzin paketi, revizyon 10 | `origin/chore/ct/hcm-leave-ct-01` | Paket ve kayıtlar evet, aynı | dal yeniden kullanılmaz; kalan iki satır eski revizyon 09'un onay kaydı |
| Çalışan ve İzin ölçümü | CT oturumu, dalı ana dalla aynı | Kod yok | sahip kararı bekliyor |
| Çalışan ekran prototipi v1–v7 | `mg-ct-02` klasörü, `.tmp/prototip/` (git dışı, yalnız örnek) | Hayır; ürün kodu değil | sahip onaylayınca pakete girdi olur |
| **Onay motoru: kısıtlı içerik + İK servis yolu (MOD-0023-FU06)** | deneme deposu `lane/mod-0023-restricted-content` @ `e604ddb08` | **Hayır; asıl depoda dalı da yok** | DL-1…DL-3 kodu var (41 dosya, +3397); Çalışan onayı bunu bekler; **yeniden yazılmaz, taşınır** |

## 3. Hatlar (öneri)

> Güncel sıra: "Paralel çalışma sırası" bölümü.

| Hat | Sıra |
|---|---|
| A | Toplantılar güvenlik (S28) → tutanak kusurları → oluşturma ekranı → Zaman Çizelgesi kolaylıkları → yardım metinleri |
| B | Onay motoru ekinin taşınması → Çalışan giriş sayfaları → onay ve aktif → İzin → çizelgede izin günü |

İzin'in tür, hak ve talep dilimleri sahte çalışan verisiyle önceden yazılabilir (paket DL-1…DL-3).

## Dışa ve içe aktarma: Çalışan, İzin, Zaman Çizelgesi ve Toplantı ekranlarında dikkat edilecekler (sahip isteği, 2026-12-24)

- **Sahip isteği:** Liste tablosundaki dışa ve içe aktarma herkese açık olmaz; ayrı yetkiyle görünür. Sahip, dışa aktarmanın şimdilik yapılmamasına da açık; ileride tek bir merkezi aktarma modülü düşünülüyor.
- **Ölçülen (kod okundu, çalıştırılmadı):** Ortak tablo `toolbar.exportPermitted: false` ile Yazdır, CSV, Excel, PDF ve Kopyala girdilerini kaldırır; seçenek verilmezse izin var sayılır. Bu yüzden yeni listelerde seçenek açıkça verilir ve sunucu da aynı yetkiyi denetler.
- **Çalışan:** `mod0251.employee.export` anahtarı var; HCM servisinde dışa aktarma ucu bulunmadı; bugünkü liste ekranı yalnız süzgeç düğmelerini çiziyor.
- **Karar (sahip, 2026-12-24):** Çalışan ve İzin listelerinde 10 Ocak sürümünde dışa aktarma kapalı; açılırsa ayrı yetkiyle, ekranda ve sunucuda denetlenir.
- **Karar (sahip, 2026-12-24):** İçe aktarma sayfaya konmaz, ileride merkezi modülde yapılır; BL-441 (2026-09-24) aynen geçerli, kural değişmez. İlk çalışanlar tek tek girilir.

## Adım adım form (wizard) davranışı (yönetici isteği, sahip iletti, 2026-12-24)

- Bütün adımlar baştan açılıp görülebilir; önceki adımın bitmesi beklenmez.
- Sayaç, ortak `required-fields-tracker.js` ile aynı mantıkta dolanı sayar ("Zorunlu Alan: 3 / 10"); ikinci bir sayaç yazılmaz. Ortak sayaç formun tamamı için tek rozet çizer; adım başına rozet onda yoktur, kodda ek iş olarak ele alınır.
- Zorunlu alanı eksik adımda etiketle dolan / toplam sayısı yazar; eksik varken onaya gönderilemez, taslak kaydedilebilir.
- Çalışan ekranına uygulanır. Var olan ekranlar (örnek: Tüzel Kişi, `wizard.js` içinde `maxReachedStep` kilidi) başka modüldür; ayrı izin olmadan dokunulmaz.

## Çalışan: evrak, adres, zimmet nerede durur (CT önerisi, 2026-12-24; pakette karara bağlanır)

| Konu | Bugün (kod okundu, çalıştırılmadı) | Öneri |
|---|---|---|
| Evrak | Platform'da dosya deposu var (`IContentStorageGateway`, MOD-0262-FU01). HCM'de `EmployeeDocumentLink` tanımlı, onu kullanan uç yok. İK belge ekranı MOD-0313 yer tutucu | Dosya ortak depoda, çalışanda yalnız bağ. 10 Ocak'ta yok. E-imza (MOD-0022) ayrı iş |
| Adres, acil durum kişisi | Çalışan modelinde alan yok; `Domain` klasörlerinde ortak adres varlığı dosya adıyla bulunmadı | Çalışan modülünde, çalışana bağlı ayrı kayıt (tür, geçerlilik). Ortak adres rehberi şimdi kurulmaz; ekransız arka uç yazılmaz |
| Zimmet | MOD-0134 Fixed Assets ve MOD-0225 CMDB / Asset Management Blueprint'te var, ama hiçbirinde "çalışana verme ve geri alma" yazmıyor; servislerin `src` klasörlerinde adında "Asset" geçen dosya yok | Çalışan formuna yazılmaz. Verme / geri alma işinin yeri sahip kararı (aşağıda) |

## Prototipin sınırı (sahip, 2026-12-24)

- Prototip içerik ve davranış kaynağıdır: hangi alan, hangi adım, ne zorunlu, kim görür, ne zaman uyarır, kullanıcıya görünen metnin anlamı.
- Düğme sınıfı, HTML, renk ve yerleşim ayrıntısı prototipten kopyalanmaz; yazan ajan sistemin Golden Reference ve arayüz kurallarına göre kurar.
- Açıkça yazılacak davranışlar: adımlar serbest gezilir, ortak zorunlu alan sayacı kullanılır, eksikken taslak açık ve onaya gönderme kapalı, geri çevirme gerekçesi onay sayfasında.
- Adım adım form Golden Compact kalıbında olmadığı için bu fark pakette açıkça karara bağlanır.

## Çalışan alanları → Blueprint modülü (master 8.8, Excel'in kendisi okundu, 2026-12-24)

| Prototipteki konu | Blueprint'teki sahibi | Not |
|---|---|---|
| Kişi, istihdam, görev | MOD-0251 Core HR / Employee Master | Asıl kayıt |
| Profil ekranı, profil zenginleştirme | MOD-0298 Employee Profile Workspace | MVP ayrımı kararı: profil sayfaları MOD-0251'de yapılır |
| Birim, pozisyon | MOD-0288 | Hazır |
| Evrak ekranı / dosyanın kendisi | MOD-0313 / MOD-0262 | 0313 dosyayı kopyalamaz, bağlar |
| Elektronik imza | MOD-0022 e-Signature Service | |
| Çalışma izni, vize ve sözleşme bitiş takibi | MOD-0318 HR Compliance & Statutory Reporting | "Permit / Contract Expiry Tracker" |
| Hassas alan yetkisi | MOD-0314 | |
| Eğitim kayıtları (şirket içi) | MOD-0309 | Okul ve önceki iş geçmişi burada açıkça yazmıyor |
| Ücret, yan haklar / bordro | MOD-0316 / MOD-0279 | MOD-0289 banka kaydı şirket ve tedarikçi içindir; çalışan IBAN'ının sahibi yazmıyor |
| Masraf merkezi | MOD-0291 | |
| Vardiya, devam, izin | MOD-0280 | |
| Ayrılış, çıkış görüşmesi | MOD-0305 | |
| Adım adım form (wizard) kalıbı | MOD-0286 UI Design System & Page Pattern Governance | "Wizard Pattern Governance" sayfası |

**Blueprint'te karşılığı bulunmayanlar** (bütün sayfalarda İngilizce anahtar sözcüklerle arandı):

| Konu | CT önerisi (karar değil) |
|---|---|
| Ev adresi, acil durum kişisi, bakmakla yükümlü olunanlar | Yeni modül açılmaz; MOD-0251'in "employee legal profile" kapsamında, pakete yazılır |
| Okul ve önceki iş geçmişi | Yeni modül açılmaz; MOD-0298 "HR profile enrichments" kapsamında, sonra |
| Çalışana eşya verme ve geri alma (zimmet) | 10 Ocak'tan sonra ayrı aday olarak sahip kararına gelir; MOD kimliği uydurulmaz |
| Şube / çalışma yeri | MOD-0241 Site Management klinik araştırma merkezi içindir, uymaz. Alan "Sonra"; sahibi belirlenince açılır |

## Sonraya kalanlar

- Backlog: BL-670…BL-677. Prototip 7'nin kaynağı kalıcı olarak `docs/roadmap/plans/employee-prototype-v7/` içinde.
- **Çalışan paketinden önce okunur:** BL-071. Çalışan ile kullanıcı hesabını bağlayan alan bugün yok; kayıt, kararın ilk gerçek çalışan girilmeden verilmesini istiyor. Bu yüzden hesap bağı kapsamdan kolayca çıkarılamaz.

## Çalışan paketi kararları (MOD-0251, sürüm 6)

| Tarih | Karar | Sahibin sözü |
|---|---|---|
| 2026-12-24 | A-13: doğum tarihi, kişisel e-posta ve cep telefonu ayrı izinle korunur; bu sürümde alan şifrelemesi ve okuma izi yok. Şartlar: gerçek veriden önce disk şifrelemesi doğrulanır; ücret, kimlik ve sağlık verisi gelmeden ek şifreleme zorunlu | «Ayrı izin yeterli» |
| 2026-12-24 | A-4 İK bütün şirketleri yalnız açıkça verilen izinle görür · A-6 taslaklar listede, düzenleyen yalnız sahibi · A-10 değer listeleri ilk sürümde sabit · A-1 hesap–kişi bağı MOD-0360'ta, sonradan bağlamada ikinci onay yok · A-15 "Sistem kullanıcısı" formda kalır · A-2 onay, FU06 DL-4 ve DL-5 bitmeden açılmaz · A-5 `EMP`, grup öneki, numara ilk gönderimde · A-14 Admin kendiliğinden onaylayıcı olmaz · A-12 İzin için okuma dilimi (DL-9) yapılır · A-8 denetimde `MasterData`, Patch satırında değişen alan adı yazılmaz | «Hepsini kabul ediyorum» |
| 2026-12-24 | A-17: onay motoru, çalışan kaydının gönderiminde genel başlatma iznine değil yalnız İK'nın gönderme iznine (`mod0251.employee.submit`) bakar; MOD-0023-FU06 paketi yeni sürüm ve ayrı onay ister | «Evet, yalnız İK izni» |

Bu kararlar kod yazma ya da başka modüle dokunma (XMC-001) izni değildir.

## İzin kararları (MOD-0280-FU02; sahip «Hepsini kabul ediyorum», 2026-12-24)

Kabul kapsam kararıdır; kod, başka modül ya da paket onayı değildir.

1. Geçen yıldan kalan izin ayrı "Açılış devri" alanına girilir.
2. Yöneticisi olmayanın iznini, ayarlarda seçilen İK pozisyonu onaylar.
3. İK'nın çalışan adına izin girmesi 10 Ocak'tan hemen sonra.
4. İK bekleyen ve başlamamış izni de neden seçerek iptal edebilir.
5. Geçmişe dönük izin en çok 30 gün geriye; "Geçmişe dönük" etiketi.
6. Çalışan ret nedenini görür (hazır liste).
7. Onaylayan kalan günü görür, iptalde haber alır.
8. Sonradan tatil ilan edilirse İK etkilenen izinleri listeden görür, günü "iade et" ile geri verir; sayıyı sistem hesaplar.
9. Her izin türüne "tek talepte en çok gün" yazılabilir; boşsa sınır yok.
10. Devir sınırı boşsa kalan günlerin hepsi devreder.
11. 10 Ocak'ta tam ve yarım gün; saatlik izin hemen sonra. İzin türünün birimi (gün/saat) alanı şimdiden vardır, yalnız "gün" seçilir.
12. İK yetkilisi kendi hakkına ve kendi iznine İK işlemi yapamaz; başka bir İK yetkilisi yapar (en az iki yetkili).
13. Onay gerektirmeyen izinde yöneticiye haber gider ve kişinin adını görür.
14. Onaydan sonra takvim değişip düşecek gün artarsa bakiyeden kendiliğinden düşülmez; İK uyarılır.
15. Hak girilmiş türde "bakiyeden düşer" değiştirilemez.
16. Yol izni tek talepte en çok 4 gün; yıllık sınır hukuka sorulur.
17. Ret nedenlerine "Süre uzun, daha kısa isteyin" eklenir. Yönetici ve İK talebin gününü değiştiremez.
18. İzinden erken dönüş (kalan günlerin iadesi) 10 Ocak'tan hemen sonra.

19. Üstünde kimse olmayanın iznini onaylayan pozisyon şirkete göre seçilir; grubun ayrıca yedek pozisyonu vardır. Sıra:
    yönetici → üst yönetici → şirketin pozisyonu → grup yedeği; hiçbiri yoksa gönderme durur, kendiliğinden onay yok.
    (Sahip «Kabul ediyorum», 2026-12-24; 2. maddeyi genişletir.)
    Karşılaştırma onaydan SONRA yapıldı (2026-12-24): ERPNext'te bölüm bir şirkete aittir, önce çalışanın onaycısı sonra
    bölümün ilk onaycısı (sayfa okundu); SAP'de tüzel kişiliğe göre ayrı onaycı (yalnız arama özeti; PDF okunamadı);
    Microsoft'ta iş akışı koşullarında "Company" alanı var, onaycı yoksa ne olduğu sayfada yok; Oracle'da bu iki konu
    bulunamadı. Grup yedeğinin birebir karşılığı hiçbirinde bulunmadı: bu bizim tasarımımızdır.
    Kodda ölçüldü: pozisyon bir birime, birim bir şirkete bağlıdır (ikisi de zorunlu); pozisyonun şirketi buradan bulunur.
    Pozisyon başka şirketteki bir pozisyona rapor edebilir. Çalışanın şirketi birincil pozisyonundan gelir.
20. İlk sürümde İK yetkilisi bütün şirketleri görür, şirkete göre süzer; şirkete göre daraltma sonra. (Aynı kabul.)
21. İK için bakiyeler İznim ve Bütün talepler'in yanındaki sekmededir; "Kalan" sütunu öndedir (sahip denemesi, 2026-12-24).

Paket revizyon 11 soruları (sahip «Hepsini kabul ediyorum», 2026-12-24):

22. Türler, Haklar ve bakiyeler, Ayarlar ekranları Blueprint'te yok; yazılı istisnayla yapılır, değişiklik talebi hazırlanır
    (gönderilmesi ayrıca sorulur).
23. Görev Merkezi kartında da ret nedeni hazır listeden seçilir (Ö-8 ile aynı değişiklik; başka modül, izni ayrıca). O zamana
    kadar neden izin ayrıntı sayfasında seçilir.
24. Takvim sonradan değişince gün iadesi listenin sonunda; süre yetmezse 10 Ocak'tan hemen sonra.
25. Hesabı çalışan kaydına bağlı olmayan İK yetkilisi izin hakkı giremez. Bu yüzden ilk bağlanacak hesaplar İK'nınkilerdir.
26. Eski "Time, Attendance & Leave" menüsü gizlenir, silinmez.
27. Yıllık izinden düşen toplu izin 10 Ocak'tan hemen sonra.
28. Şirkete göre onaycı şimdi yalnız İzin'de; Zaman Çizelgesi'ne dokunulmaz, sonra ortaklaştırılır.
29. (O-12) Görev Merkezi kartında yalnız «Onayla» ve izin sayfasının bağlantısı kalır; ret izin sayfasında, listeden nedenle yapılır. (Sahip «Evet, yalnız Onayla», 2026-12-25.)
30. Karttan devredilemez. Tek onaylayan yoksa talep onu bekler; bu bedel sahibe söylendi. (Aynı söz.)

## Toplantı: "Meeting Creation Catalogue" nerede (2026-12-24)

- Ham dosya sahibin gösterdiği iki klasörde bulunamadı (`ERP vNext Documents`, `EES-yonetici`; adında RELEASED geçenler
  açılmadı, eski `.doc` dosyalarının içi okunmadı).
- İçeriğinin özeti ve yönetici kararları depoda: `docs/roadmap/plans/post-closure-program-2026-10-12.md` §5.6–§5.7
  (`826150ef4`) ve `docs/roadmap/plans/meetings-mod0357-work-list-2026-10-27.md`. Prototip için bu yeter.
- 46 satırın kendisi yalnız katalog yüklenirken gerekir; o zaman sahipten istenir.
- `Task_Type_Catalogue_v3.1.xlsx` içindeki `MeetingTypes` sayfasında 23 toplantı türü ve gündem şablonları var; bu
  46 alt türlük liste DEĞİLDİR, gündem satırları için kaynaktır.

## Paralel çalışma sırası (sahip isteği, 2026-12-24)

> §3 "Hatlar" önerisinin yerine geçer. Öneridir; kod, dağıtım ya da başka modüle dokunma izni vermez. Her kod işi kendi paketinin «onayla» sözünü, başka modül işleri ayrıca XMC-001 iznini bekler. Aynı anda en çok iki kod hattı.

| Sıra | Masa (sahip + CT, kod yok) | Kod hattı 1 | Kod hattı 2 |
|---|---|---|---|
| 1 | İzin: tarama, iş kuralları, prototip | Çalışan DL-1 | Onay motoru eki (Ö-1): taşıma, sonra DL-4 ve DL-5 |
| 2 | İzin: paket düzeltmesi ve inceleme | Çalışan DL-2, sonra DL-3 (Ö-3'ün dizin çiftini ve Ö-4a'yı bekler) | Önce Ö-6, Ö-9, Ö-3 ve Ö-4a; sonra Ö-7 ve öbür küçük işler |
| 3 | Toplantı: oluşturma ekranı ve tutanak kusurları, prototip | Çalışan DL-4…DL-9 | İzin'in çalışan bilgisi beklemeyen dilimleri |
| 4 | Zaman Çizelgesi: kullanım kolaylığı, yardım metni | İzin'in kalan dilimleri | Toplantı ekranı, Zaman Çizelgesi, çizelgede izin günü |
| 5 | Dört modülün birlikte denenmesi, sunum hazırlığı | düzeltmeler | düzeltmeler |

- **Toplantı güvenlik düzeltmesi (S28)** hazır iş olarak bekler: hatlardan biri inceleme ya da karar beklerken araya girer. Önce inceleme bulguları kapanır ve ayrı «onayla» istenir.
- İki hat aynı servisin aynı dosyalarına yazmaz. Platform'a dokunan işler (Ö-1, İzin, Toplantı) aynı anda iki hatta yürümez, ya da dosya listeleri önce karşılaştırılır.
- Hat işi bitirince önce inceleme ve kayıt, sonra sıradaki iş.
- Takvim günü yazılmadı: Çalışan DL-1'in gerçek süresi ölçülünce yazılır.

### İki bilgisayar (sahip isteği, 2026-12-24)

Sahibin evinde bir Windows bilgisayarı var; sahibin söylediğine göre i9-13900, 32 GB bellek, RTX 4070 (ölçülmedi). Uzun süren kod işleri orada, Remote Control ile yönetilerek yürüyecek.

| Bilgisayar | İş |
|---|---|
| Mac (8 GB) | Bu CT sohbeti, prototipler, paketler, incelemeler, kayıtlar |
| Windows (32 GB) | Kod hattı 1 ve 2: yazma, derleme, test, yerel servisler |

- **Hat sayısı ikide kalır.** İlk iki parça sorunsuz bitip bellek ve test süresi ölçülünce, dosyaları çakışmayan üçüncü hat (Toplantı) sahibe önerilir. Asıl sınır yalnız bellek değil: işler birbirini bekliyor ve aynı dosyalara dokunuyor.
- **Geçiş sırası:** (1) hazırlık denetimi: depo, .NET, Node, MongoDB, boş disk; (2) hiçbir şey değiştirmeden bir servisin derlenmesi ve testi, süresi yazılır; (3) ancak ondan sonra kod.
- **Taşıma yolu GitHub'dır.** Paket ve bu defter bugün yalnız Mac'teki `chore/ct/mg-ct-02` dalında; Windows'un görmesi için dalın gönderilmesi gerekir ve bu ayrıca sahibin sözünü ister. Dosya elle taşınmaz, aynı dala iki bilgisayardan yazılmaz.
- Onay motoru eki (Ö-1) yalnız Mac'teki deneme deposunda; Windows'ta taşınacaksa önce onun da GitHub'a gönderilmesi gerekir (ayrı izin).
- Parola, anahtar ve yerel ayar dosyalarını o bilgisayara yalnız sahip koyar; sohbete ya da depoya yazılmaz.
- Windows'taki eski yarım S28 kodu **silinmez ve kullanılmaz**; yeni iş ayrı klasör ve daldan başlar.
- Uzun iş sırasında bilgisayar uykuya geçmemeli, uygulama açık kalmalı.

## Unutulmayacaklar (sahip isteği, 2026-12-24)

| İş | Ne zaman | Bitti sayılması için | Durum |
|---|---|---|---|
| Windows bilgisayarının özellikleri ve hazırlığı: eski kayıtlarda işlemci/bellek bilgisi bulunamadı, bilgisayarda ölçülecek | 2026-12-24 akşamı, o bilgisayar açılınca | işlemci, bellek, boş disk, kurulu araçlar ve bir derleme + test süresi bu deftere yazıldı | açık |
| İzin: takvimdeki şirket kapanışı ve telafi günü (MOD-0362 istisnaları) prototipte yok | prototip sahibe gösterilmeden | ikisi de örnekle deneniyor, gün sayısı doğru | bitti: prototip 2, tarayıcıda denendi |
| İzin: yıllık izinden düşen toplu izin hiçbir modülde yok; takvimdeki kapanış bakiyeden düşmez | rakip taraması bitince | kapsam kararı sahipten alındı | karar verildi: hemen sonra (İzin kararı 27) |
| İzin: takvim istisnaları birleşmiyor, yalnız en dar kapsamlı olan geçerli (MOD-0362-FU03, bilerek); birim istisnası şirket kapanışını gizler | İzin paketi yazılırken | pakette uyarı var; takvim değişecekse ayrı izin istendi | açık |
| İzin: takvim sonradan değişince İzin'e haber gitmiyor; onaylı izinlerin yeniden sayımı pakette bulunamadı | İzin paketi yazılırken | pakette davranış ve kabul maddesi var | açık |
| İzin: yarım gün seçimi formda göze çarpmıyor (alan adı "Gün", çok günlük izinde kapalı); sahip bulamadı | prototip yeniden gösterilmeden | tam gün / yarım gün seçimi formda baştan görünür | bitti: prototip 2, tarayıcıda denendi |
| İzin: saatlik izin pakette, prototipte ve ilk taramada yok (sahip sordu, 2026-12-24) | rakip taraması bitince | kapsam ve zaman kararı sahipten alındı | karar verildi: hemen sonra (İzin kararı 11) |
| İzin prototip 2'nin sahibe soruları: tek İK yetkilisinin hakkını kim girer; onaysız izinde yöneticiye haber ve ad; onaydan sonra gün artarsa ne olur; yol izninde yıllık tavan (İK/hukuk); hak girilmiş türün kilitlenmesi | İzin paketi yazılmadan | beşinin de kararı burada yazılı | karar verildi (İzin kararları 12–16); yol izninin yıllık sınırı hukuka sorulacak |

## Kendiliğinden gelen Çalışan rolü (sahip isteği 2026-12-24; ayrıntı CT önerisi, sahip onayı bekliyor)

- **Sahibin isteği:** yeni kişi eklenince izin isteme yetkisi elle verilmeden gelsin; şirket dışı kullanıcıya gelmesin.
- **Ölçülen (kod okundu, çalıştırılmadı):** kullanıcıda `AccountKind` var: `Unknown`, `Human`, `Service`, `Supplier`. Kullanıcı ekleme formunda ilk üçü seçiliyor; boş bırakılırsa `Unknown`. `Human` "çalışan" demek değil. `Supplier` hesabına rol atanamıyor (MOD-0360-FU01). Hazır "Çalışan" rolü yok.
- **Öneri:** ölçüt hesap türü değil, hesabın çalışan kaydına bağlı ve çalışanın etkin olması. Bağ kurulunca hazır Çalışan rolü verilir, çalışma bitince geri alınır; elle verilen rollere dokunulmaz. Bağı olmayana İznim menüsü çizilmez.
- **Rol yalnız kişinin kendi işini açar:** izninde istek, görme, iptal; ayrıca yalnız kendisine düşen onayları okuma. İK yetkileri elle verilir. Zaman Çizelgesi ve Toplantı temel yetkileri aynı role eklenebilir (ayrıca kararlaştırılır).
- **Benzer ürünler:** Oracle kişi türüne göre kendiliğinden rol verir, ayrılınca geri alabilir; Microsoft pozisyona bağlı otomatik rol kuralı sunar; ERPNext'te çalışan rolü için hesabın çalışan kaydına bağlı olması gerekir (forum kaydı); SAP çalışan ile dış kullanıcıyı ayrı türde tutar.
- **Bağımlılık:** hesap–kişi bağı (Ö-7, MOD-0360), rol atama (MOD-0018), BL-008, BL-071. Başka modüllere dokunur: sahibin ayrı izni gerekir (XMC-001).
- **Açık:** dışarıdan çalışan (danışman, taşeron) çalışan kaydına alınırsa rolü alsın mı.
- **Yapacak kişi (sahip önerisi, 2026-12-24):** kullanıcı tarafında AI hesaplarını hazırlayan ekip üyesi; hesap–kişi bağı (Ö-7) ve Çalışan rolü ona devredilir. Karşı taraf kabul edene kadar iş **bizde açık** sayılır. Bizde kalan: Çalışan modülünün bu uçları çağırması (DL-8, DL-9). Ö-3 ve Ö-6 da kimlik servisinin aynı dosyalarına dokunur; sıra birlikte kararlaştırılır.
- **Devir kabul edildi (sahip aktarımı, 2026-12-24):** Ö-7 hesap–kişi bağı ve Çalışan rolü kimlik tarafında yapılır; bizde yeniden yazılmaz. Bitiş günü, dalı ve sözleşme cevabı henüz yok. Kimlik servisinin aynı dosyalarına dokunan Ö-3 ve Ö-6 onunla aynı anda yazılmaz; sıra onunla kararlaştırılır.

## Kapanış temizliği (sahip isteği, 2026-12-24)

Modül ana dala girip sahip kabul etmeden "bitti" denmez; bu liste kapanmadan da iş kapanmış sayılmaz. Her satır silinmeden önce içine bakılır; başkasının dosyası ya da kaydedilmemiş iş varsa silinmez, sorulur.

| Ne | Nerede | Ne zaman kalkar | Kalkmadan önce |
|---|---|---|---|
| Çalışan prototipinin bütün sürümleri | `mg-ct-02` klasörü, `.tmp/prototip/` | Çalışan kabul edilince | — |
| Prototip 7 kaynağı | `docs/roadmap/plans/employee-prototype-v7/` | Çalışan kabul edilince | BL-670…BL-677 "Tasarım" satırları gerçek ekrana çevrilir; alan listesi kayıtların kendisinde yazılı kalır |
| Prototipi gösteren geçici sunucu | bu sohbetin arka plan görevi | Prototip incelemesi bitince | — |
| İzin prototipi | `mg-ct-02` klasörü, `.tmp/prototip/izin*`, `kur-izin.py` | İzin kabul edilince | — |
| Toplantı ve Zaman Çizelgesi'nin olası prototipleri | aynı düzen | Kendi modülü kabul edilince | Bu tabloya satırı yazılır |
| İşçi klasörleri ve dalları | bu defterin "nerede ne var" tablosu | Dal ana dala girince | Kaydedilmemiş ve gönderilmemiş iş denetlenir |
| Bu defter | bu dosya | Dört modül bitince | Yaşayan maddeler backlog'a taşınır |

**Kalkmaz:** inceleme, karar ve kabul kayıtları (`docs/records/`), module pack'ler, backlog. EES'e verilecek takılma dosyası teslim edilip tartışılana dek durur.

## Gece çalışması (24→25 Aralık 2026)

Sahip: «boş kalma, gerekli işlemleri yap, benden cevap ve onay bekleme»; Toplantı kararlarını sabah verecek. Bu söz paket
«onayla»sı, push, PR, merge ya da başka modül izni sayılmaz.

- İzin paketi rev 12 bağımsız incelemesi KOŞULLU (16 bulgu); düzeltme sürüyor, sonra yeniden inceleme.
- İzin kararı 23'ün süresi yanlış dayanağa bağlıydı (Ö-8 kapsamıyor). Karar 14 bekliyor: liste gelene dek karttan ret kapalı mı?
- Toplantı: 13 karar bekliyor; Ocak kapsamı taslağı ayrı dosyaya yazılıyor. Yürürlükteki MOD-0357 paketi onayı düşmesin diye
  değiştirilmiyor.
- Çalışan DL-1 iş metni rev 6'ya göre yenilenecek ve incelenecek; kod Beste'nin ve sahibin onayını bekler.
- Zaman Çizelgesi taraması sırada. Windows hazırlığı: `windows-machine-setup-2026-12-25.md`.

Gece sonu durumu (25 Aralık; hepsi okuma ve belge işi, ürün kodu değişmedi, push yok):

| Modül | Durum | Bekleyen |
|---|---|---|
| Çalışan | Paket sürüm 6 (`c6cfa1f8`) incelemesi UYGUN. İş metinleri UYGUN: DL-1 v0.5, DL-2 v0.4, DL-3 v0.3, DL-4 v0.2. Sürüm 7 eki UYGUN; DL-4'ten önce ayrı «onayla» ister | Beste'nin onayı ve sahibin yeni «onayla»sı. PR 576 birleştirmesi kodun şartı değildir (S-115); ayrıca sorulur |
| İzin | Paket rev 15 (`adb7ff27`) incelemesi UYGUN; F-105 ve F-106 kapandı; 35–58 saat | Tek karar (O-12: kartta yalnız «Onayla» kalsın mı), rev 16 ve kısa inceleme, «onayla» |
| Toplantı | İki karşılaştırma, Google Meet raporu, prototip v2, kapsam taslağı sürüm 6 (sürüm 5'ten küçük farkı ayrıca incelenmedi). S28 iş metinleri UYGUN: P1 v0.3, P2–P4 v0.4. Dağıtımda başlıkla birlikte P1'in yük kuralına şu cümle eklenir: "Yük düşmediği için yineleme yapılamıyorsa test 'doğrulanmadı' yazılır, commit atılmaz ve CT'ye bildirilir." Başlık değişince dört inceleme kaydı yenilenir | 16 karar, tür kuralı, pakete ek, «onayla»; S28 ayrı «onayla» |
| Zaman Çizelgesi | Ocak taslağı sürüm 3 UYGUN, prototip v1 tarayıcıda denendi (kurulumla 32,5–34,5 saat; en az 14,5–16, kurulum hariç; paket eki ayrıca 3–6). Kayıt sürerken yazılan sürenin silinmesi (K0) ilk ve ertelenmez iş. | 7 karar, şirketin günlük çalışma süresi, pakete ek, «onayla» |
| Ön koşullar (başka modüller) | Sekiz taslak incelendi, bulgular işlendi (son küçük düzeltmeler ayrıca incelenmedi). Takvim sürüm 5: öneri B2 (İzin kodu 11 Ocak sonrası), sahip seçecek | Sahibin sözleri `owner-permissions-xmc001.md`; kimlik tarafına mesaj `o7-account-person-link.md` |

Toplantı ajan saati: A 43,5–70 (inceleyen 47–74,5), paket işiyle 49,5–82 (inceleyen 53–86,5); iniş sırası taslakta.
İzin gününün çizelgede görünmesi bu defterde plandaydı; Zaman Çizelgesi raporu İzin canlıya çıktıktan sonrayı öneriyor (sahip kararı).

## Sahip kararları (25 Aralık 2026 ve sonrası)

1. **10 Ocak kapsamı: B2** (sahip «Evet, prototip yeter», 25 Aralık). İzin'in kodu 11 Ocak'tan sonra yazılır; sunumda etiketli prototip gösterilir.
   Çalışan, Toplantı ve Zaman Çizelgesi B2 kapsamıyla 10 Ocak'a yapılır. Bu söz hiçbir paketin «onayla»sı, kod, push ya da başka modül izni değildir.
2. **"Başlamak için" listesi** (sahip «1. başlamak için bekledıklerın okey», 25 Aralık; liste aynı günkü durum raporunun 1. grubu):
   - Çalışan paketi sürüm 6 (`c6cfa1f8`): sahip onayladı. Onay satırı ve kod, Beste'nin kendi onayını bekler.
   - Ö-6: evet. Üç izin kataloğa girer, hiçbir role kendiliğinden verilmez.
   - Gece ve hafta sonu kod yazılabilir. Windows kurulur.
   - CT dalı `chore/ct/mg-ct-02` GitHub'a gönderilir (yalnız bu dal; PR, merge ve öteki dallar değil).
3. **Plan ve gerçekleşen** (sahip isteği, 25 Aralık): `four-modules-plan-vs-actual-2026-12-25.md`. Her aşama başlayınca ve bitince doldurulur; iş bitince
   sahibe karşılaştırma gösterilir, sonra dosya kaldırılır.
4. **EES'e takılma notu** (sahip hatırlattı, 25 Aralık): `employee-lessons-for-ees-2026-12-24.md` yeni bir takılma yaşandıkça güncellenir; işler bitince verilir.
5. **Takvim tasarımında sorun var** (sahip, 25 Aralık: "sonra bakarız, sen boşken"). Hangi takvim ekranı ve hangi sorun olduğu söylenmedi. Hatlar beklerken sahibe
   sorulur ya da ekran görüntüsü istenir.
6. **İkinci onay geldi** (25 Aralık, sahip aktardı): "MOD-0251 c6cfa1f8 onaylıyorum". Onay satırı `a2fc4d719`; işçi dalı `feature/hcm/mod-0251-dl1-r1`.
7. **Windows** (25 Aralık, o bilgisayarın raporu): i9-12900, 31,7 GB bellek, C: 324 GB boş; WSL yoktu. Sahip kurulumu onayladı, sürüyor.
8. **Windows'taki eski sohbetler** (sahip ekran görüntüsü, 25 Aralık): İzin ve devamsızlık (4 dal), Çalışan kaydı (2), Toplantılar (2). GitHub'a gitmemiş iş kalıp
   kalmadığı bilinmiyor; salt okunur döküm istendi. Döküm gelene dek o klasörler silinmez.
9. Sahibin izlediği plan sayfası: `four-modules-plan-tracker.html`; her aşamada güncellenir.
10. **6. madde geçersiz.** Beste'nin yazılı yanıtı onay değil, değişiklik isteğidir (25 Aralık): üç kişisel alan şifreli saklansın, anahtarlı arama özeti, anahtarın yeri ve değişimi,
    yeni süre; ayrıca canlıda replica set ölçümü ve disk şifrelemesi doğrulaması. Onay satırı iptal edildi, HCM-EMP-DL1 BLOCKED. A-13'ün değişmesi sahibin sözünü bekler.
11. **Kod işleri ayrı alt sohbette yürür** (sahip isteği, 25 Aralık): sahip açıp izler. Bağımsız inceleme ve kısa ölçümler alt ajanda kalır. Aynı anda en çok iki kod sohbeti.
12. **Windows · CT Toplantılar dökümü** (25 Aralık, o sohbetin beyanı): S28'in dört adımının kodu yazılmış (`feature/mg/mod-0357-s28-access` @ `45cc4c82b`). P2 ve P3 bağımsız
    doğrulanmış; P4 doğrulanmamış, 751/751 test işçi beyanı. S13 yardım (`079e62c45`) ve S14 (`428467487`) da yazılmış, tarayıcı ölçümü eksik. Hepsi yalnız o bilgisayarda;
    son kayıt 2 Kasım. "Yarım, kullanılmaz" kararı bu bilgi yokken verilmişti; sahibe yeniden sorulacak. Karar gelene dek S28 yeniden yazılmaz.
13. **S28'in yazılmış kodu kullanılır** (sahip, 25 Aralık: "yazılmış olanı kullanalım"); 27. satırdaki "kullanılmaz" kararının yerine geçer. Tarama sonrası yalnız `feature/mg/mod-0357-s28-access`
    GitHub'a gönderilir. Sonra bugünkü iş metinlerine (P1 v0.3, P2–P4 v0.4) göre bağımsız kontrol; eksik kalan tamamlanır, baştan yazılmaz. PR ve birleştirme ayrıca sorulur.
14. **Yönetim biçimi** (sahip önerisi, 25 Aralık; CT görüşü verildi, ayrıntı kesinleşecek): Windows'taki sohbetler işe devam eder, onlarla sahip değil bu CT konuşur; Mac'te Çalışan için
    benzer yapı kurulur. CT'nin şartları: tek plan bu defter; bir iş tek yerde; aynı anda en çok iki kod sohbeti; izin ve onay yalnız sahibin sözüyle; İzin sohbeti 11 Ocak'a dek bekler.

15. **Windows ölçüldü** (25 Aralık, oradaki sohbetin raporu; WSL Ubuntu 22.04): HCM derleme 3,4 sn, HCM test 2 sn (61/61), mimari test 10,8 sn (261/261), Platform hızlı koşu 105,8 sn
    (7.588 geçti, 18 kırmızı, en çok 6,7 GB). WSL'e 15 GB ayrılmış; aynı anda iki ağır iş tahmini, denenmedi. Depo `/home/dev/ERP-vNext`, `main`.
    18 kırmızının nedeni: MongoDB isteyen üç test sınıfında `Mongo` etiketi yok (o sohbetin teşhisi). İşlerin kabulünde bu 18'i tabandan gelen diye ayrı yazılır; düzeltmesi
    Platform test sahibinindir.
16. **İzin'i paralel yürütme** (sahip sordu, 25 Aralık): 1. karar Windows ölçülmeden verilmişti. Üç hatlı senaryo hesaplanıyor (`leave-third-lane-scenario-2026-12-25.md`). Sonuç gelip sahip karar
    verene dek 1. karar (B2) geçerlidir. Hazırlık için gereken: O-12 kararı, sürüm 16, kısa inceleme, iki onay.
17. **O-12: evet** (sahip «Evet, yalnız Onayla», 25 Aralık) → İzin kararları 29 ve 30. Sürüm 16 yazılıyor (parçalar O, A, D). MOD-0024'ün beş dosyasına dokunma izni ayrıca sorulur.
18. **S28 dalı GitHub'da** (`45cc4c82b`); `chore/ct/mg-ct-01` da (`b6f832aa0`). İkisi de taramada temiz (o sohbetin beyanı). Ana dalla deneme birleştirmesi çakışmasız (ölçüldü, 25 Aralık).
    Bağımsız kod incelemesi sürüyor. S13 ve S14 dalları hâlâ yalnız Windows'ta.
19. Bu sohbetin yeni adı: "CT · Dört Modül (Çalışan, İzin, Toplantı, Zaman Çizelgesi)" (sahip isteği, 25 Aralık).

20. **A-13 değişti: üç alan şifreli saklanır** (sahip «önerin ok», 25 Aralık; soru: "Üç bilgi şifreli saklansın mı?"). 24 Aralık'taki «ayrı izin yeterli» sözünün yerine geçer; `view_sensitive` izni kalır.
    Paket sürüm 8'e, inceleme bulgularıyla birlikte işlenir. A-18 (anahtarı kim saklar) hâlâ sahibi bekler. Bu söz sürüm 8'in «onayla»sı değildir.
21. **Çalışan'ın kodu Windows'ta yazılır** (sahip kararı CT'ye bıraktı, 25 Aralık). Yeni ve ayrı sohbet, WSL içindeki temiz depo; Mac plan ve kontrol yapar. İş metni Windows yollarıyla yenilenir (DL-1 v0.7).
    Mac'teki `hcm-emp-dl1-r1` worktree'si kullanılmaz; kapanış temizliğine girer.
22. **Yazılmış S28 kodunun incelemesi: KOŞULLU** (25 Aralık; yalnız okuma, test koşulmadı). Üretim kodunda düzeltilecek hata bulunmadı; eksik testler ve P4'ün yeniden koşulup doğrulanması kaldı.
    Kalan iş tahmini 11–22 saat; planda S28 için 18 saat vardı. **Saat kazancı kesin değil**; üç hat senaryosundaki 6–10 saat varsayımı bu aralığın altında kalır.
    Yayın kapısı: canlıda mükerrer taşınmış gündem satırı varsa servis açılmaz; önce sayım gerekir, sayım sahibin ayrı iznine bağlıdır.
23. **Üçüncü hat** (İzin, deneme verisiyle, 29 Aralık) sahibe soruldu; yanıt bekleniyor.
24. **İzin paketi sürüm 16 (`3f9a2275…`) bağımsız incelemede UYGUN** (25 Aralık). Sahibin ve ikinci kişinin «onayla»sı bekleniyor; ikinci onay yalnız kendi yazısıyla sayılır. DL-4 ayrıca MOD-0024 iznini bekler.
25. **Windows'ta iki ağır test birlikte ölçüldü** (o sohbetin raporu, 25 Aralık): 106,3 ve 106,1 sn; birlikte en yüksek 5,2 GB (sınır 15); testlerin kendi süresi yaklaşık %14 uzadı; yalnız bilinen 18 kırmızı.
    Derleme önceden yapıldı; aynı anda derleme ve üç koşu ölçülmedi. Üçüncü hattın bellek ölçümü koşulu karşılandı; kalan: hız ölçümü (28 Aralık akşamı), İzin'in iki onayı, sahibin üçüncü hat sözü.
26. **Üçüncü hat: evet** (sahip «Evet, açılsın», 25 Aralık). İzin, 29 Aralık'ta Windows'ta ayrı bir kod sohbetinde, yalnız deneme verisiyle yazılır. İki işçi sınırına (S-99/S-117) yalnız bu iş için istisnadır; 1, 11 ve 14. kararların İzin'i erteleyen kısmı buna göre değişir.
    Koşullar: (1) sürüm 16'ya 28 Aralık akşamına dek iki «onayla»; (2) o akşam Çalışan ve Toplantı plandan geride değil; (3) Çalışan bir gün geri kalırsa İzin durur, sunumda prototip; (4) ayrı dal, canlıya açılmaz, 7 Ocak birleştirmesine girmez.
    Ağır test aynı anda en çok iki. Bu söz sürüm 16'nın «onayla»sı değildir; gerçek kullanım için gün sözü yoktur.
27. **Çalışan paketi sürüm 8 (`200ee8f0…`) son incelemede UYGUN; DL-1 v0.7 UYGUN** (25 Aralık; derleme ve test koşulmadı). İki «onayla» bekleniyor, hedef 26 Aralık akşamı. Açık düşük: F-60 (uyarı, DL-1 iş metnine eklenir), F-61.
    DL-1 v0.7'nin boş alanları onaydan sonra dolar; dolunca kapı biçiminde yeni inceleme kaydı gerekir.
28. İkinci onaylayandan bir şey gerektiğinde sahibe iletilecek hazır metin verilir; bekleyen onaylar her raporda hatırlatılır (sahip isteği, 25 Aralık).
29. **İkinci onay yalnız kritik pakette** (sahip kararı, 25 Aralık): ikinci onaylayan yalnız gerçekten inceleyeceği kritik paketi onaylar; PR'ları o onaylar (açan onaylayamaz); kalan paketlerde sahibin «onayla»sı yeter. Kritik sayılan: Çalışan sürüm 8. İzin sürüm 16'da yalnız sahip.
    **Açık engel:** `scripts/pack_approval.py` HIGH pakette yazan ile onaylayanın farklı kişi olmasını ister; İzin sürüm 16 HIGH ölçülüyor (ölçüldü). Önerilen yol: ikinci onaylayanın kendi yazısıyla bir kerelik genel sözü. O söz gelmeden onun adına satır yazılmaz; araç ve kural değiştirilmedi.
30. **Model ve token kontrollü seçilir** (sahip isteği, 25 Aralık): tablo ve kota eşikleri `four-modules-model-and-token-plan-2026-12-25.md`. Her iş metnine istenen model ve düzey yazılır; bitişteki karşılaştırma EES raporuna girer.
31. İzin DL-1 ve DL-2 iş metni taslakları (v0.2) yazıldı; incelenmedi, dağıtılamaz. Açık: kuyruk satırları eski dilimi anlatıyor, kanıt betiği yok, önceki yıl hakkının sonradan girilmesi. Yazan ajan yasak olmasına karşın `~/.claude` altındaki kendi komut çıktısını bir kez okudu (kendi bildirdi).
32. **Çalışan paketi sürüm 8 (`200ee8f0…`): sahip onayladı** («Evet, onaylıyorum», 25 Aralık 10:38'den hemen önce; soru: "Çalışan paketinin 8. sürümünü (200ee8f0) onaylıyor musunuz?"). İnceleme satırı yazıldı (kaydın yalnız biçimi düzeltildi).
    Onay satırı **yazılmadı**: ikinci onaylayanın kendi yazısı beklenir (hedef 26 Aralık akşamı). O gelmeden kod başlamaz.
33. **İzin paketi sürüm 16 (`3f9a2275…`): sahip onayladı** («Evet, onaylıyorum», 25 Aralık 10:40; soru, pakette listelenen platform dosyalarına yazma iznini açıkça içeriyordu). Canlıya çıkış ve MOD-0024 dosyaları dahil değil.
    İnceleme satırı yazıldı. Onay satırı **yazılmadı**: araç HIGH pakette ikinci kişi ister; onun kendi yazdığı genel söz (29. madde) ya da bu pakete onayı beklenir. Kod en erken 29 Aralık, 26. maddedeki koşullarla.
34. **Ölçüm günlüğü tek elde toplanır** (sahip isteği, 25 Aralık): Windows'taki üç sohbet kendi alt sohbetlerinin bilgisini toplar, kuleye gönderir; günlüğe yalnız kule yazar. Windows'ta yeni sohbet gerekirse ve buradan açılamazsa sahip elle açar.
35. Windows Toplantılar kulesi alt sohbet listesini gönderdi (2 işçi, 44 alt ajan; ölçüm günlüğünde). S28 P3 ve P4 için istenen düzey high idi, oturum bugün medium gösteriyor; hangisiyle koştuğu bilinmiyor. P4 testleri ve sabotajları zaten yeniden koşulacak.
36. **Windows'ta yazılmış İzin DL-1 kodu var** (o kulenin dökümü, 25 Aralık): dal `chore/ct/hcm-leave-ct-02` @ `26bd53743`, 26 kayıt GitHub'da yok; işçi dalı `feature/hcm/wp-0280-fu02-dl1-r1` @ `d2e1878fc` içinde. Paket sürüm 11'e göre yazıldı; o DL-1 izin türlerini ve hakları birlikte kapsar (yeni DL-1 ile DL-2'nin konusu). Kullanılabilirliği görülmedi.
    Rev 11 bulguları sürüm 16'da: F-144 karşılanmış (uç `leave.entitlements.read` ister); F-145 metinle ele alınmış (kartın kendi yazılarında ad yok, talep eden alanı Görev Merkezi'nindir; onaylayan kimin istediğini görür); **F-143 sürüm 16'da açıkça yazılı değil**, sekmeli ekran iş metinlerinde (DL-11…DL-15) koşul olarak yazılıp kodda denenecek.
37. **Windows'ta yazılmış Çalışan kodu var** (o kulenin dökümü, 25 Aralık): dal `chore/ct/hcm-employee-ct-01` @ `a10fd8fa1`, 55 kayıt GitHub'da yok. Taslak oluşturma: arka uç, ekran, geçit; 2 Kasım'da bağımsız doğrulama PASS (beyan). Eski paket sürümüne göre yazıldı. Kendisinin açık bulguları: N-1…N-4, F-4, F-5, F-12; Y-3 (gerçek kiracıda kişi kaydını yazan yol yok, MOD-0288) ayrıca ölçülmeli.
38. **Boş hat bırakılmaz** (sahip isteği, 25 Aralık): onay beklenirken Windows sohbetlerine salt okuma ve ölçme verilir. Bugün: Çalışan ve İzin yazılmış kodu yeni paketle karşılaştırır, Toplantılar S28 dalının testlerini koşar. Yeni ürün kodu yazılmaz.
39. **S28 eksikleri bugün başlar** (sahip «Evet başlasın», 25 Aralık; kapsam F-1…F-7 ve F-9; push, PR, birleştirme ve canlı dahil değil). Windows Toplantılar kulesine iletildi; işçi ayrı görünür sohbet, Sonnet 5.6 high.
40. **Plandaki gün en geç gündür** (sahip, aynı söz): hat boşsa ve ön koşul tamsa iş öne alınır; onay, kontrol ve kota eşikleri atlanmaz.
41. **Çalışan paketi sürüm 8, ikinci onay geldi** (25 Aralık, ikinci onaylayanın kendi yazısı). Koşullar: F-60 DL-1 birleşmeden kapanır; DL-1 canlıya çıkmadan A-18, replica set ölçümü, eski kayıt sayımı ve disk şifrelemesinin doğrulanması biter. F-60, DL-1 metni v0.8'e h-3 adımı ve Ek-5 olarak girdi.
42. **İkinci onaylayan prosedür için genel söz vermedi:** yüksek riskli her pakette sürümü kendisi görür; paketler günde bir kez toplu, bir sayfalık özet ve özetle (sha) gider, yanıt bir iş günü. 7. karar buna göre daralır; İzin sürüm 16 onun yazısını bekler.
43. **Hesap–kişi bağı** onun tarafında, hedef 4 Ocak: paket 28 Aralık'ta gelir, sahip 30 Aralık'a kadar onaylar, aynı servisteki iki işimiz 30 Aralık'ta ana dalda olur. **MOD-0033-FU05:** Auth satırını onlar alabilir; MDM ucu ve Platform okuyucusunun yazarı yazılı istenir.
44. **Onay motoru belgeleri alındı** (sahip «Evet AL», Ö-1b): `docs/platform/mod-0023-fu06-restricted-content` @ `d650ced2c`, iki belge, kaynakla birebir aynı, yalnız yerel.
45. **S28 eksikleri:** sahip Windows'taki sohbette de onayladı; iş orada yürüyor.
46. **Kota:** cumartesi 22:00'ye kadar hazır işler öne alınır; sonrasında günlük sınır konur (sahip, 25 Aralık).
47. **Görev Merkezi takvimi ve panosu (kanban) tasarımı plana girdi**, acil değil (sahip, 25 Aralık). Takvim Toplantı'yla ortak bileşendir (`shared/diten-calendar.js`); eski kayıtlar BL-015 ve BL-451. Önce sahibin fikirleri ve prototip; kod dört modülün işini geciktirmez.
48. **Yazılmış eski kod:** Çalışan `a10fd8fa1` en çok 1,25–3,25 saat, İzin `d2e1878fc` 0,75–1,75 saat kazandırır (kulelerin tahmini). Dallar birleştirilmez, seçili parça alınır.
49. **Çalışan DL-1 başlangıç dalı gönderildi** (sahip «Evet, gönder», 25 Aralık): `feature/hcm/mod-0251-dl1-r2` @ `ac6c96423`; paket, inceleme kayıtları, onay satırları; kod yok. Sonraki gönderimler ayrıca sorulur.
50. **PR 577** sahip tarafından onaylandı (25 Aralık); kodunu CT incelemedi, salt okunur kontrol sırada.
51. **İzin paketi sürüm 16, ikinci onay geldi** (25 Aralık, kendi yazısı): sayılan Diten.Platform dosyaları için XMC-001 izni dahil, R-5 ve R-10 kabul, MOD-0024 hariç. Koşul: L-1…L-9 canlıya çıkmadan yanıtlanır.
52. **MOD-0033-FU05:** Auth satırını ikinci onaylayanın ekibi yazar, hedef 4 Ocak. İstekleri: paket ve onay satırları 28 Aralık'a kadar ana dala girsin; onlar birleşene kadar `ServiceIdentityTokenAudiencePolicy.cs` dosyasına başka satır girmesin. **Çatışma:** planda ilk üç servis çiftimiz 29–30 Aralık'ta o dosyaya giriyor ve hesap–kişi bağı için iki işimizin 30 Aralık'ta ana dalda olması isteniyor. Öneri: FU05 30 Aralık'a çekilsin; olmazsa ilk üç çift önce girsin. Yanıt bekleniyor.
53. **O dalın PR'ını ikinci onaylayan açar, sahip birleştirir:** onay satırlarında yazan `bestepullukcu-alt` (PR'ı açan, S-115 F-5), onaylayan `GMG-ERP`. Dal ana dalla çakışmıyor (22 belge, FU32, FU33, FU34 kayıtları da içinde).
54. **MOD-0023-FU06 sürüm 2** yazıldı (`53d64dcd`, yerel dal @ `d4d1bc00a`), bağımsız incelemede; numara sözü (Ö-1c) bekliyor.
55. **İlerleme ölçüsü** (rapor için tahmin): hazırlık %20, kod ve test %65, birleştirme ve deneme %15; modüller plan saatiyle tartılır (233,2 saat, şifreleme dahil). 25 Aralık: Çalışan 18, Toplantı 22, Zaman 14, ortak işler 10, genel yaklaşık 16; İzin 19 (10 Ocak hesabının dışında).
56. **S28 için Zaman Çizelgesi test konağına tek satır** (sahip «İzin veriyorum. Yapabilirsin, sorun yok.», 25 Aralık): yalnız `TimeEntryTestHost.cs`, `MeetingWriteAccess` kaydı. Neden: S28 birleşik koşuda dört Zaman Çizelgesi testini kırdı.
57. **Ö-1c, FU06 numarası gizli içerikte kalır** (sahip «sen kontrol etsen sorun yok», 25 Aralık; kararı CT'nin önerisine bıraktı). İptal kuralının yeni numarasını ön sipariş ekibi ayırır; belgelerini düzeltmek ayrı söz ister (Ö-1d).
58. **Çalışan DL-1 kodunu başlatma sözü** sahip tarafından Windows'taki Çalışan sohbetine de yazıldı (sahibin beyanı, 25 Aralık).
59. **MOD-0023-FU06 sürüm 2 incelemede UYGUN DEĞİL** (1 engel, 5 orta, 4 düşük); sürüm 3 yazılıyor.
60. **Mobil uygulamaya Gmail ve Google Chat** (mobil geliştiricinin isteği, 25 Aralık): mobil iş onda kalır, dört modülü etkilemez; Meet bağlantısını sistemin üretmesi ayrı iştir (24–36 saat tahmin, 10 Ocak sonrası). Sorular gönderildi, yanıt bekleniyor.
61. **PR 577 sahip tarafından birleştirildi** (ana dal `b0b6c0e02`). CT okuması: durdurucu bulgu yok, üç not ön sipariş ekibine iletilecek. CT, Çalışan DL-1 ve S28 dallarıyla deneme birleştirmesi çakışmasız.
62. **Mobil Gmail ve Chat, geliştiricinin yanıtı** (25 Aralık): yalnız iOS; `gmail.modify` yerine `gmail.readonly` ve `gmail.send`; yazışma telefonda saklanmaz (beyan); iOS kodu yazıldı, denenmedi; web ekranı kapsam dışı. Kayıt, Workspace paketi ve tek kurum bilgisi gelince başlar. **Çalışan modülüne not:** işten ayrılışta yalnız ERP hesabını kapatmak Google erişimini kesmez; ayrılış işi yazılırken kontrol listesine girer (10 Ocak kapsamı dışında).
63. **MOD-0023-FU06 sürüm 3** yazıldı (`d9a39a60`, yerel), fark incelemesinde. İşe giriş onayı için 15,5–25 saat (sürüm 2'de 12,5–20): plan saatiyle yaklaşık +5,2; şifrelemeden sonra kalan ~6,8 saatlik pay ~1,6 saate iner (tahmin). Erken başlanan işlerin kazancı bu hesaba girmedi.
64. **MOD-0149-FU03 için üç izin isteği** (müşteri ve hekim önerisi, 25 Aralık). CT önerisi: üçüne koşullu evet; paket taslak, istekler henüz pakette yok, kod paket onayından sonra başlar. Ölçüldü (`origin/main`): `deeplink` olan eylemsiz görevde ne işlem alanı ne kaynak kartı düğme çiziyor (`app.js:4982`, `:2735`), yani "Aç" isteği gerçek bir boşluk; İzin kartı "Onayla" taşıdığı için etkilenmez. **Çakışma:** aynı onay motoru dosyalarına FU06, aynı izin kataloğuna Ö-6 yazıyor; sıra FU06, sonra bu iş. Sahibin kararı bekleniyor.
65. **MOD-0023-FU06 sürüm 3 incelemede UYGUN** (`d9a39a60`); sahibin ve ikinci onaylayanın «onayla»sı gerekir (YÜKSEK risk). Taşınacak üç not: F-11 DL-5 iş metnine (şablon da sürüm de yoksa kısıtlı say), F-12 zamanlı işin işletim iznine, F-13 **İzin'in açılış listesine "FU06 DL-8 yeşil"**.
66. **Yönlendirme:** sahibin eski modüllerine gelen istekler "CT - Support and Coordination" sohbetine iletilir (sahip, 25 Aralık). MOD-0149-FU03'ün üç isteği oraya geçti; FU06'nın motor dosyaları ana dala girince o sohbete yazılır.
67. **MOD-0023-FU06 sürüm 3 (`d9a39a60`): sahip onayladı** (25 Aralık, 4003ab53: «Onayla ve gönder»); karar 3 evet, 5 (a), 6 hayır, 7 11 Ocak'tan sonra; karar 4 ayrı sorulur. Dal GitHub'da (`c310579d0`, inceleme satırı ekli). **Onay satırı ikinci onaylayanın kendi yazısından sonra yazılır.** Beklenen: ikinci onaylayan.
68. **S28 işçisi başladı** (25 Aralık, kendi beyanı): `mg-s28-02`, `feature/mg/mod-0357-s28-completion` @ `6bd33e827`, klasör temiz, Sonnet 5.6; düzey adı doğrulanamadı.
69. **Mobil Gmail/Chat:** izin listesi uygulamada tamam (mobil ekip beyanı); kayıt iki bilgiyi bekliyor: Workspace paketi, temsilci mailleri aynı Workspace'te mi.
70. **Çalışan DL-2 v0.5 (`e9475e41`) ve DL-3 v0.4 (`21e2749f`) metinleri incelemede UYGUN** (Windows'ta, yerel). CT kararları: iptal sürümü özetle taşınır, çizilmez; şirket adı kullanıcının yetkisiyle MDM'den, okunamazsa profil yine açılır; `SimilarPersonMatcher` yeni ve tek kopya. **Sahipten beklenen:** `unauthorized-surface.test.js` ve `page-help-ledger.md` içinde yalnız Çalışan satırları için izin. DL-1 kod sohbetini sahip masaüstünden açacak (uygulama uzaktan iki kez reddetti).
71. **İki ortak dosyaya dar izin** (sahip, 25 Aralık, 4003ab53: «İzin veriyorum»): Çalışan DL-2/DL-3, `frontend/Diten.Web/tests/unauthorized-surface.test.js` içinde yalnız Çalışan ekranlarının satırı ve `docs/roadmap/backlog/page-help-ledger.md` içinde yalnız yardım metni yazılan Çalışan satırı ile ona bağlı tavan azalması. Başka satır, kural değişikliği ve tavan artışı kapsam dışı.
72. **Kod sohbetleri:** ilgili kule açar, yönetir, iş bitince arşivler; sahibe elle açtırılmaz (sahip, 25 Aralık). Uygulama, sahip Remote Control'den çalışırken yeni sohbet açtırmıyor (üç ret); Windows ekranından yazılan iletiyle denenecek.
73. **İzin metinleri, CT kararı (25 Aralık):** DL-19'da şirket geçersizse 404; pozisyon bilinmiyorsa 404, arşivli ya da kapalıysa 409. DL-1, DL-2 ve DL-19'da eş zamanlı kaydın kaybedeni 409 alır (yalnız 112 ya da etiketli, sonucu belli commit); kesinti 503, bilinmeyen sonuç bugünkü gibi. Paket değişmedi; metinlerin yalnız farkı yeniden incelenir.
74. **Çalışan DL-1 kod sohbeti açıldı** (sahibin beyanı, 25 Aralık; "Çalışan DL-1 · kod"). Klasör, dal, HEAD, model ve düzey doğrulaması kuleden bekleniyor. Kuleler açtıkları kod sohbetinin Remote Control'ünü mümkünse kendileri açar (sahip isteği).
75. **DL-1 başlangıcı kulece doğrulandı:** dal ve HEAD `ac6c96423`, temiz; metin ve paket özeti tuttu; Opus 5.6, ilk 8 çağrı medium, sonrası high; kod henüz yok. Kod sohbeti, sahip kuleye doğrudan yazınca ve başka klasör verilmeyince açıldı. DL-2 v0.6 ve DL-3 v0.5 UYGUN.
76. **Çalışan DL-2/DL-3 için CT okuması (kabul):** bozuk şifreli kayıtta özet 500'ü yalnız kod, `RequestStatus` ve `eTag` taşır; yetkili süreç sahibi bu durumda da nedenle iptal edebilir. Dayanak: paket sürüm 8, satır 370 ve 406.
77. **Mobil Gmail/Chat, sahibin yanıtı (25 Aralık):** paket Google Workspace Business Starter (Flexible). Temsilcilerin çoğunun şirket Google hesabı olmayabilir; bölüm onlarda kapalı kalabilir. Sahibin iki koşulu: kişisel Gmail bağlanmasın; şirketin adresi ve Google ayarı koda sabit yazılmasın, başka kiracı bizimkini kullanmasın. Google belgesi "Internal" kaydı kurum üyeleriyle sınırlar; Starter'ı ne adıyla sayar ne dışlar. Çok kurumlu kayıt ayrı doğrulama ister; ikinci kiracıdan önce karar gerekir. Mobil ekibe soruldu.
78. **İzin DL-3 öncesi küçük web değişikliği (CT: uygun; sahibin izni bekleniyor):** rol ekranının okuduğu `Perm.Entity.REQUESTS` adı `SharedResource`'un 7 dil dosyasında (dil başına bir satır); `role-permission-label-ledger.md`'den `esign.requests.read` satırı ve iki sayı (96 → 95). E-İmza satırının yalnız görünen adı değişir. Paket sürüm 16'da kalır; işi İzin hattı ayrı dalda yapar.
79. **Mobil Google (25 Aralık):** uygulamada şirket bilgisi sabit değil, ama kiracı ve Client ID derlemede veriliyor. "Internal" kayda başlanabilir. Kiracıya göre ayar ucu ikinci kiracıdan önce gerekir; destek kulesinin listesine iletildi. Açık soru (sahip): ERP mail adresleri Google adresleriyle birebir aynı mı; farklı hesap engeli buna bağlı.
80. **Ölçüm 11:43 (kule beyanı):** S28'de A1–G2 testleri yazıldı, yeni ve değişen sınıflar 244/244, 35 sabotajın 34'ü beklenen kırmızıyı verdi, son sonuç tahmini 13:15; Çalışan DL-1 okuma adımında, taban yeşil, kod yok; İzin DL-1, DL-2, DL-19 metinleri hazır, DL-3 ikinci incelemede. Tahmini ilerleme: Çalışan %19, Toplantı %25, Zaman %14, ortak işler %12, İzin %20; 10 Ocak işlerinin geneli ~%18 (plan saatiyle ağırlıklı, İzin hariç).
81. **Düzeltme (79):** kiracıya göre Google ayarı ucu destek kulesinin işi değil (sahip, 25 Aralık); listesinden çıkarılması istendi. Hangi sohbetin işi olduğunu sahip biliyor ve oraya kendisi verecek. Bu iş dört modülün kapsamında değildir.
82. **Düzeltme (80), S28 sabotajları:** 35/35 koştu; 34'ü adı verilen satırda kırmızı, 20 numara (seri devri) kendi satırında yeşil kaldı, başka 4 testte kırmızı verdi. Bu, incelemenin F-1'idir; işçinin yeni A1 testi kapatmalı. Kabul koşulu: 20'nin yeni testle bağımsız yeniden koşusu. Toplantılar 751/751 (kule beyanı).
83. **Zaman Çizelgesi'nin yedi kararı verildi** (sahip, 25 Aralık, 4003ab53: «önerilerin hepsini kabul ediyorum. 10 kararda uygun»), hepsi öneri yönünde: J-5 eksik hafta gönderilir, eksik günler tek tek yazılır; J-7 on iş (K0–K9) girer, ekip toplamları (DL-6) sonraya; J-6 sayaç 10 Ocak'ta kapalı; J-1 izin günü, İzin canlıya çıkınca; J-2 izinli güne yazılabilir, uyarı ve işaret; J-3 satır nedenle sıfırlanır, 10 Ocak'tan hemen sonra; J-4 geri gönderilen açık kalır, ötekini yetkili açar, 8 Şubat'tan önce. **Günlük çalışma süresi 8 saat.** Bu söz paketin «onayla»sı değildir.
84. **İzin'in ilk kodu öne alındı** (aynı söz; 26. maddedeki 29 Aralık tarihi değişti): DL-1, Toplantı S28 test işi (bağımsız denetim ve bütün Platform koşusu dahil) bitince başlar. Öteki koşullar aynen: ayrı dal, örnek kişiler, canlıya ve 7 Ocak birleştirmesine girmez, Çalışan bir gün gecikirse İzin durur, aynı anda en çok iki ağır test.
85. **"Talepler" adı için izin verildi** (aynı söz; 78. maddedeki kapsam): 7 `SharedResource` dosyasına dil başına bir satır, `role-permission-label-ledger.md`'den bir satır ve iki sayı. Push, PR ve birleştirme ayrıca sorulur.
86. **Zaman Çizelgesi paketi yeni sürüm (`82286dfc`)** kararlarla yazıldı: 45 bloğun 45'i işlendi; onaysız, bağımsız incelemede. Kod 27,75–30,5 saat, kurulum 6 saat (tahmin).
87. **Mobil Google (sahip, 25 Aralık):** çalışanların bir kısmı Google yerine Yandex mail kullanıyor; "ERP adresi = Google adresi" engeli konmayacak. Google hesabı olmayan, uygulamanın kalanını kullanır. Yandex bağlantısı istenirse ayrı iştir.
88. **Google kaydı ertelendi** (sahip, 25 Aralık: şimdi zaman ayırmak istemiyor, ara ara hatırlatılsın). Yapılacak: proje, iki servis, Internal, izin listesi, iOS ve Android kimliği, Chat ayarı; sonra iki Client ID mobil ekibe. Yalnız mobil Gmail/Chat denemesini bekletir, dört modülü ve 10 Ocak'ı etkilemez.
89. **Zaman Çizelgesi paketi `82286dfc`: inceleme KOŞULLU** (engel yok, 4 orta, 4 düşük; F-10…F-17). Asıl konu: yazılan sürenin kaybolduğu birkaç yol daha kapsanmalı. Yeni sürüm yazılıyor, saat artar; sonra fark incelemesi ve «onayla».
90. **Ölçüm 11:57 (kule beyanı):** Çalışan DL-1'in 16 adımından 5'i bitti (4 yerel commit, HCM 71/71), kaba bitiş 12:45–14:00, inceleme hariç; plan tahmini 12,5–19,5 saatti. S28 işçisi 14/20 sabotajda, beş koşul ~13:15. İzin DL-1 başlangıç dalı hazır, kapı koşuyor; Ö-6, Ö-4 ve S28-P1 DL-1 için gerekmiyor (paket 1105–1106). Tahmini ilerleme: Çalışan %24, Toplantı %26, Zaman %15, ortak %12, İzin %21; genel ~%20 (İzin hariç).
91. **Zaman Çizelgesi paketi `adec0bc8`:** F-10…F-17 işlendi, üç kayıp yolu daha bulundu; kod 31,25–35,5 saat (önce 27,75–30,5). Fark incelemesinde, onaysız. Plan saatiyle boş pay bu artışla sıfırın altına iner; Çalışan DL-1'in ölçülen hızı bunu karşılayabilir, DL-1 bitince yeniden hesaplanır. Sahibe soru: haftalık hatırlatma 10 Ocak'ta kapalı kalsın mı (öneri evet).
92. **İzin DL-1 kapısı 11:59:** tek engel klasör yolu (Windows/WSL); WSL'de yeniden koşulacak. Kod, S28 bitince.
93. **Ö-9 izni (sahip, 25 Aralık: «birinci karar okey»):** Çalışan sayfalarının menü ve izin listesi için Platform modül kaydında değişiklik; sayfa menüde yalnız arama yetkisi olana görünür. Push, PR, birleştirme ve canlı ayrıca sorulur. Ö-5 (saat dilimi) ve haftalık hatırlatma açık: sahip gerekçe sordu.
94. **Zaman Çizelgesi paketi `adec0bc8`: inceleme KOŞULLU** (engel yok, 1 orta, 1 düşük; F-18, F-19: yalnız test tarifi). F-10…F-17 kapandı. Yazar düzeltiyor, sonra kısa fark incelemesi ve sahibin «onayla»sı.
95. **Zaman Çizelgesi paketi `ef626ee5`:** F-18 ve F-19 işlendi (yalnız test tarifi; kapsam ve saat aynı). Fark incelemesinde, onaysız.
96. **Zaman Çizelgesi paketi `ef626ee5`: bağımsız inceleme UYGUN** (yalnız 1 düşük, F-20: T-39 test tarifi; DL-8 iş metnine yazılacak). Sahibin «onayla»sına sunuldu; sonra ikinci onaylayan. Hiçbir test koşulmadı.
97. **Toplantı S28 P5 teslim (işçi beyanı):** yerel `923e3ec7b`, Toplantılar testleri 781/781 (önce 751), 20/20 sabotaj kırmızı→yeşil, ürün hatası bulunmadı, ürün kodu değişmedi. Sabotajsız kalan satırlar ve ana klasörde yanlışlıkla bir test koşusu var; bağımsız denetim Toplantılar kulesinde. Kabul edilmedi.
98. **Saat dilimi (sahip, 25 Aralık):** şirket başına saat isteniyor; küçükse ikinci onaylayandan izin alınıp burada yapılsın, boş kalma durumuna da bakılsın. Ölçüm: şirket kaydında (MOD-0220) alan yok, iş BL-628 olarak açık ("küçük" yazıyor, Zaman Çizelgesi ve takvim etkisi orada ölçülmemiş). Kiracı ayarı kayıtta isteğe bağlı, boşsa UTC yazılıyor. Kapsam ve izin sahibe soruldu.
99. **FU06 sürüm 3 (`d9a39a60`) ikinci onaylayan tarafından onaylandı** (25 Aralık, kendi yazısı); onay satırı FU06 dalında yerel, push sorulacak. Notları: (1) F-11 → DL-5 iş metni, F-12 → zamanlı işin işletim izni, F-13 → İzin'in açılış listesi. (2) Karar 4 izni istenirken **ikinci onaylayana da sorulur**, önce sayım sonucu gösterilir: iş CRM ve ön siparişin yarım kalan onaylarını da kapatır. (3) FU06 kodu ana dala girince ona haber verilir; MOD-0023-FU07 ondan sonra yazılır. (4) İK servisinin iş akışı belirteci izni, MOD-0033-FU05 ana dala girdikten **sonra** eklenir (`ServiceIdentityTokenAudiencePolicy` çakışması).
100. **İzin DL-5 iş metni hazır** (`96bf1467`, Windows yerel `d94cc0333`, kule beyanı): iki tur inceleme, son iki düzeltme yeniden okunmadı; koşu yok, dağıtımdan önce kısa okuma gerekir. İzin'in canlı açılışına eklenenler (10 Ocak değil): onaycı rolüne üç izin elle verilir; Görev Merkezi sayfa dilini göndermeli (MOD-0024, ayrı izin); yöneticinin yayımladığı onay tanımı İzin'in onaycılarının yerine geçebilir (açık risk).
101. **Şirket başına saat dilimi öne alındı** (sahip, 25 Aralık: İspanya, Polonya, Belarus, Özbekistan da kullanacak; şirket modülünü kendisi yaptı). Ölçüm: şirket kaydı (MOD-0220) ve kiracı kaydı git geçmişinde sahibin hesabında; ikinci onaylayan yalnız paket sürümünü onaylar. Saat tek yerde çözülüyor (`WorkingHoursProvider`) ve kişinin şirketi orada zaten biliniyor, bu yüzden iş 98. maddede sanılandan küçük. Yeni bulgu: tatiller de kiracının ülkesinden okunuyor; İspanya'daki çalışana Türkiye tatili düşer (şirkete özel takvim girilmediyse). Şirketin ülkesi kayıtta zaten zorunlu. Taslak: `four-modules-prereq-drafts/o11-company-time-zone.md`. Çalışan paketi "kiracı saat dilimi" diyor (satır 321, AC-68); değişirse yeni sürüm ve iki onay gerekir. Kod izni verilmedi.
102. **"Talepler" adı Görevler'de de görünür** (`platform.tasks.requests.create`, MOD-0024); madde 78 ve 85 yalnız E-İmza'yı anıyordu. Sahibe soruldu; sözü gelmeden iş başlamaz. Kuyruk satırı açılacak, kapıdan geçecek. İzin DL-1 ilk iletisi hazır, fark okuması istendi.
103. **Sahip 2–14 arası kararları kabul etti** (25 Aralık, 4003ab53: «Hepsini kabul ediyorum»), hepsi öneri yönünde:
   - **Zaman Çizelgesi paketi `ef626ee5` sahip onayı;** haftalık hatırlatma 10 Ocak'ta kapalı. Onay satırı ikinci onaylayanın kendi yazısından sonra.
   - **Toplantı:** (1) düzenleyen ile "tüm toplantıları yönet" yetkisi olan değiştirir ve iptal eder; yetki şirket yöneticisine, başkasına elle. (2) saat değişince yanıtlar sıfırlanır, yalnız yer değişince sıfırlanmaz. (3) bitmiş toplantı uyarıyla girilir, davet gitmez. (4) 4–6 tür elle girilir, biri "Genel toplantı". (7) takvimde 15 dakika uyarı, günlük özet sonra. (9) Meet bağlantısı şimdi "Yer" alanında ve "Meet'i aç" düğmesi; ayrı alan ve üretim sonra. (13) başlamamış toplantının tutanağı yayımlanamaz, taslak yazılır. Saat değişikliğinin denetim yazısı sonraya kalır.
   - **E-5a: evet.** Kayıtlı görünüm aranan çalışan adını saklamaz (MOD-0286); kural metni E-5b ayrıca sorulur.
   - **Push izni (yalnız dal):** FU06 dalının onay satırı; Çalışan DL-2/DL-3 iş metinlerinin dalı. PR, birleştirme ve canlı değil.
   - **"Talepler"** adı Görevler'in `platform.tasks.requests.create` satırında da görünebilir.
   Ö-5 (kiracı saat dilimi) bu sözün dışında: yerine şirket başına saat işi geldi (madde 101), izni ayrıca sorulur.
104. **Ö-11 şirket başına saat, taslak `df8d2f25`** (kod okuması; test ve bağımsız inceleme yok). 10 Ocak için D1–D4: 8,75–13,5 saat (Ö-5'in kendi 1–1,5 saati hariç); hepsi D1–D9: 16,75–27. MOD-0220, MOD-0251 (sürüm 9) ve MOD-0280-FU01 yeni sürüm, MOD-0024 ek ister. Bu yüzden **Zaman `ef626ee5` ikinci onaylayana gönderilmedi**; saat cümleleri düzeltilince üç paket birlikte gider. Tatil ülkesi (D5) dört ülkenin 2027 takvimi girilmeden açılmaz, hedef mart başından önce. Yan bulgular: şirket ekranının ülke listesi tohumunda Belarus ve Özbekistan yok (D1'de); tekrarlayan toplantı ve görev 28 Mart 2027'den sonra İspanya ve Polonya'da 1 saat kayar (D9). K4–K9'un inmesi önerildi; karar DL-1'in ölçülen hızından sonra.
105. **"Talepler" işi** `WP-0280-FU02-DL3-ETIKET` adıyla kuyrukta (PLANNED); kapı HIGH istiyor ve başlangıç commit'i İzin sürüm 16 belgelerini taşıyor, PR'da ele alınacak.
106. **Çalışan DL-2/DL-3 metin dalı gönderilmedi:** dalda uzakta olmayan 57 eski commit var; bazılarında yerel kullanıcı yolu ve kişi/hesap adı bulundu (sır yok). Dal gönderilmez. DL-1 bitince yalnız iki son metin, main'den açılan küçük dalla, sahibe yeniden sorularak gider. DL-1 kod dalında aynı commit'lerin olup olmadığı DL-1 bitiş raporunda ölçülecek.
107. **Çalışan DL-1 (kule beyanı):** a–j adımları bitti, 13 yerel commit; k, l, m ve sabotajlar sürüyor. İş metni kusuru: web testini istiyor (satır 212) ama ağı yasaklıyor (221), WSL'de paketler yok. `npm ci --ignore-scripts` (148 kilitli paket, hepsi resmî npm deposu) için sahibin sözü istendi. S28: bütün Platform 10120 testte 3 kırmızı, üçü ana dalda da var; denetim sürüyor.
108. **Şirket başına saat kararları** (sahip, 25 Aralık: «1 evet … 2 mart başından önce … 3 de tamam»): D1–D4 10 Ocak işlerine girer, saati şirket kaydını düzenleyen girer; tatil ülkesi (D5) mart başından önce; süre yetmezse önce Zaman K4–K9 iner. Canlıya şirket saatini ve dört ülkenin 2027 tatillerini **sahip kendisi girecek**, ne gireceğini biz hazırlarız. Paket onayları ve kod izni ayrıca. Web test paketleri (`npm ci`) sözü açıkça verilmedi, yeniden soruluyor.
109. **Canlı veri Excel ile** (sahip önerisi, 25 Aralık): canlıyı yöneten kişi mevcut kayıtları Excel verir, sahip tamamlar, o yükler. Kapsam: kiracı saat/ülke, şirketler, birimler, pozisyonlar, atamalar, takvimler, toplantı türleri, roller. Çalışan kişisel bilgisi (doğum tarihi, telefon, özel e-posta) Excel'e girmez; çalışan ekrandan girilir, başka yetkili onaylar. Yükleme uygulamanın kendi yolundan, doğrudan veritabanına yazmadan. Dosyalar depoya konmaz. Yükleme yolu soruldu.
110. **Ö-11 taslağı `df8d2f25`: inceleme KOŞULLU** (engel yok, 7 orta, 5 düşük). Daha basit yol bulundu: saat, Platform'daki var olan şirket başına Zaman ayarına (`LegalEntityTimeSetting`) eklenir; 4,75–7,5 saat (taslak 8,75–13,5), MOD-0220 sürümü gerekmez. Bedel: alan şirket kartında değil Zaman ayarında; BL-628'in şirket kartı kısmı açık kalır. Sahibe soruldu; yanıtla sürüm 2 yazılacak. Şirket saatleri canlıya 08.00–21.00 (İstanbul) arasında girilsin (F-6).
111. **Şirket saati Zaman Kaydı Ayarları'nda durur** (sahip, 25 Aralık: «Zaman Kaydı Ayarları»); 108. maddenin "şirket kaydını düzenleyen girer" cümlesi bununla değişti. BL-628'in şirket kartı kısmı açık kalır. Web test paketleri (`npm ci`) hâlâ yanıtsız, koşulmaz.
112. **Web test paketleri izni** (sahip, 25 Aralık: «Evet, indirilsin»): Çalışan DL-1, DL-2 ve DL-3 kod klasörlerinde birer kez `npm ci --ignore-scripts`, yalnız resmî npm deposu ve kilitli 148 paket.
113. **"Talepler" işi 12:30'da başladı** (kule beyanı): kapı çıkış 0, yerel dal `fix/web/role-permission-label-requests`, 8 dosya, push yok. İzin DL-1 ilk iletisi, ETIKET ve DL-5 fark okuması UYGUN; DL-1 S28'in kapanmasını ve bu işin bitmesini bekler.
114. **Beş ülkenin 2027 tatil listesi hazır** (`four-modules-prereq-drafts/holidays-2027-five-countries.md`; web kaynakları, ülke sorumlusu doğrulamadı). 10 Ocak'tan sonra dört ülkede ilk ülke çapı tatil 8 Mart 2027 (BY, UZ); ES ve PL'de 15 Mart'a kadar yok. Ülke tatili işi (D5) en geç **5 Mart Cuma** canlıda olmalı. Özbekistan'ın dinî bayramları ve ek günleri kesin değil.
115. **Çalışan DL-1 yazımı (kule beyanı):** a–m adımlarının hepsi yerel commit'li (`491936d1a`, 12:31; başlangıç 11:35, yaklaşık 56 dakika; plan tahmini 12,5–19,5 saat). Kalan: web testleri, sabotajlar, son koşular, bağımsız inceleme; süre tahminleri inceleme bitmeden değiştirilmez. `npm ci` sözünü sahip o sohbette de verdi. DL-2 iş metni v0.7 `de785298` UYGUN (yerel `23ae32a5b`).
116. **Ö-11 sürüm 2 ve Zaman Çizelgesi yeni sürümü yazıldı** (yeni dilim DL-11, F-20 ve saat cümleleri; hatırlatma "sahip kabul etti" diye düzeltildi). 10 Ocak için 5,75–9 saat (tahmin; Ö-5 ve inceleme hariç). DL-11 K0'dan önce iner (aynı dosyalar). Bağımsız incelemede, onaysız. MOD-0251 sürüm 9'un cümleleri taslakta; pakete DL-1 kabul edilince işlenir.
117. **"Canlı veri düzeni" sohbeti açıldı** (sahip, 25 Aralık; `local_096632dd…`, dal bu daldan). Şirket, birim, pozisyon, atama ve rolleri sahiple birlikte baştan düzenler; Blueprint ve var olan modüllere bakarak yapı önerir. Kalıcı danışmandır: yeni modül gelince hangi rol, birim ya da pozisyona ekleneceği orada konuşulur. Denetim burada; Excel yüklenmeden önce buradan geçer. 2 Ocak yapı, 4 Ocak Excel, 8 Ocak'tan önce yükleme.
118. **Ö-11 D0'a ek:** şirket ekranının para birimi tohumunda BYN ve UZS yok (Canlı veri düzeni buldu; origin/main). Para birimi zorunlu olduğundan BY ve UZ ile aynı işte eklenir; süren inceleme bitince taslağa işlenir. Canlı liste Excel'den sayılır. Ayrıca bir pozisyonda aynı tarihte tek birincil kişi olabilir: aynı işi yapan on kişi on pozisyon ister.
119. **Ö-11 v2 ve Zaman `38d4125f`: KOŞULLU** (engel yok; F-21, F-13 orta; F-14, F-22…F-25 düşük). Kararlar: BY, UZ, BYN, UZS koda değil **canlıda ekrandan** eklenir (Excel işiyle), tohum değişmez, böylece elle eklenmiş değer düşmez; sayaç 10 Ocak'ta kapalı olduğundan F-23 bilinen sınır yazılır. Yazar düzeltiyor.
120. **"Talepler" adı bitti (kule denetledi):** yerel `d31a743ad`, dal `fix/web/role-permission-label-requests`, 8 dosya, 7 dil, defter testi 28/28; web testleri 5788 geçti, 2 kaldı (değişiklikten önce de kalıyordu). Ekranda görülmedi, ayrı doğrulayıcı koşmadı, push yok. PR, sahibin izniyle güncel ana daldan açılan küçük dalla, öteki küçük işlerle birlikte istenecek.
121. **Canlı veri haritası taslağı okundu** (`live-data-structure-2027-01.md`, dal `claude/canli-veri-duzeni-e21172` @ `7c2020190`, sahip onaylamadı): sıra ve üç grup uygun. Veri planını etkileyen iki kural: şirket kısa kodu (2–5 büyük harf) birimlerden **önce** kesinleşir, numara verildikten sonra değiştirilmez; modül şirkete değil kurumun tamamına açılır, ayrım rol ve kişiyle yapılır.
122. **Canlıyı yalnız okuma** (sahip önerdi, 25 Aralık): Canlı veri sohbetinin yerleşik tarayıcısında girişi sahip yapar; sohbet yalnız A grubundaki listeleri okur, hiçbir şeyi değiştirmez, parola yazmaz. Başlamadan önce sahibin sözü o sohbette alınır. Bu sohbette canlıyı açma yasağı sürer.
123. **Ö-11 v3 (`dbb7008b`), MOD-0024 eki (`3d89eb50`), Zaman `4a13b38a`:** bulgular işlendi, fark incelemesinde. 10 Ocak için 5,5–8,5 saat. **119. madde düzeltmesi:** ülke/para birimi ekrandan eklenince, canlıda katalog yüklemesi açıksa ilk yeniden başlatma tohumu geri yayımlar ve eklenenler silinir; canlı değer bilinmiyor, sorulacak. **Tuzak:** ortak listede "Yayındakinden oluştur" boş taslak açar; yalnız yeni satırlar yayımlanırsa listenin kalanı düşer. Tam liste yüklenir, gönderen ile onaylayan ayrı kişidir.
124. **Canlı veri soruları pazartesiye (28 Aralık) kadar sahipte** (sahip, 25 Aralık: iş yükü). O güne kadar yeni soru sorulmaz; 2 Ocak yapı, 4 Ocak Excel hedefleri değişmedi. Pazartesi tek adımla hatırlatılır.
125. **Zaman `4a13b38a`, Ö-11 v3 `dbb7008b`, MOD-0024 eki `3d89eb50`: bağımsız inceleme UYGUN.** Sahip onayı isteniyor. İki tuzak kodda doğrulandı. F-15 (düşük): taslak ayrıntısındaki "Seed Draft from Published" yayındaki değerleri kopyalar; D0 yolu bu düğme + yeni satırlar + sayı denetimi (eski + 2) olur, D0 yapılırken taslağa işlenir. Canlıdaki yükleyici ayarı öğrenilmeden ülke/para birimi girilmez.
126. **Sahip onayı (25 Aralık 12:46, «Evet, onaylıyorum»):** Zaman Çizelgesi paketi `4a13b38a` ve MOD-0024 şirket saati eki `3d89eb50`. Ek, MOD-0024 paketine işlendi (§22 maddeler ve yeni §23); işleme farkı bağımsız okunur, sonra iki paket birlikte ikinci onaylayana gider. Onay push, PR ya da canlı izni değildir. DL-1 kod sohbeti 12:44'te "kullanıcı durdurdu" kaydıyla durmuş; sahipten orada devam sözü istendi.
127. **MOD-0024 paketi `a8cbf441`: UYGUN** (F-1…F-6 kapandı; teslim dilimi tablosu §24: DL-1 iç uç, DL-2 kişinin şirket saati). İnceleme satırları yazıldı. Zaman `4a13b38a` ve MOD-0024 `a8cbf441` ikinci onaya birlikte gidiyor. Onay satırları yalnız onun kendi yazısı gelince eklenir.
128. **Çalışan DL-1 kodu bitti, kabul değil** (kule bildirdi): `feature/hcm/mod-0251-dl1-r2` @ `8b7b52c75`, yalnız yerel, 17 commit, 208 dosya. Kod sohbetinin raporu: HCM 258/258, mimari 261/261, web 18/18, sabotaj 63/63; yaklaşık 72 dk. İki bağımsız denetçi yeniden koşuyor. 57 eski commit bu dalda yok; taban commit'indeki 3 yol ve 3 ad eşleşmesi push'tan önce ayıklanır. İkinci onay için Zaman `4a13b38a` ve MOD-0024 `a8cbf441` metni sahibe verildi (dal `3fef58f85` gönderildi).
129. **Toplantı S28 bağımsız denetimi: KOŞULLU, engel yok** (kule bildirdi). Bir eski test içerik yerine tür adı karşılaştırıyor (hiçbir şey ölçmüyor); o ve beş küçük bulgu düzeltiliyor, bütün Platform testi yeni commit'te yeniden koşacak. Denetçi 38 sabotajın 37'sini yakalattı. Yeni tahmin 14:15; İzin DL-1 o zamana kadar bekler. Paket eki sürüm 1 KOŞULLU, sürüm 2 yazılıyor.
130. **İkinci onaylayanın yanıtı (25 Aralık 13:04):** MOD-0024 `a8cbf441` onaylı (kendi yazısı), onay satırı yazıldı. MOD-0280-FU01 `4a13b38a` içeriğine itiraz yok; §5.5 başlığındaki virgül yüzünden dilim tablosu hiç okunamıyordu (bizde doğrulandı: önce hiç, sonra 11 dilim). Dört yerde düzeltildi, yeni sürüm `a5180089`; kısa inceleme ve yeni onayı gerekiyor. **Ders:** paket ikinci onaya gitmeden `pack_readiness.py` koşulur (0 ENGEL). **Canlı koşulu:** her şirketin saat dilimi dolu olmalı; CRM'in "bugün"ü (MOD-0155-FU11) şirketin ülkesinden gelecek, boş kalan şirkette iki ekran farklı gün gösterebilir.
131. **Zaman `a5180089`: UYGUN**, 11 dilim okunuyor, hazırlık denetimi 0 ENGEL; ikinci onaya gidiyor. F-27: paketin andığı bu defter ve `o11-company-time-zone.md`, paketle aynı PR'da ya da önce ana dala girer.
132. **Çalışan DL-1 denetimi 1. tur: KOŞULLU, engel yok** (iki denetçi; HCM 258/258, mimari 261/261, 7 örnek sabotaj kırmızı; web yeniden koşulmadı). 8 madde düzeltiliyor. Kararlar: AC-85'in çalışan/geçmiş HTTP koşusu DL-2'ye geçer; yenileme komutunun denetim satırı onaylı metinden sapıyor, sürüm 9'da iki onaylayana gösterilir, o zamana kadar komut canlıda çalıştırılmaz; web vekili günlüğü DL-2, PATCH durum denetimi DL-4 şartı. **Çalışan sürüm 9 yazımı başladı** (saat dilimi cümleleri + bunlar).
133. **Çalışan sürüm 9 taslağı `91dda181`** (onaylı değil; hazırlık 0 ENGEL). Yeni AC-92 ve AC-93 (DL-2), yenileme komutunun günlüğünde `CorrelationId` şartı. Bağımsız incelemede. Bilinen sonuç: yenileme yasağı sürerken canlıda eski anahtar çıkarılamaz; ortak denetim kaydına alan ekleme işi ayrıca planlanır.
134. **Çalışan sürüm 9 `91dda181` incelemesi: KOŞULLU** (engel yok, F-62…F-67 orta, F-68…F-71 düşük). Hepsi işleniyor. PATCH durum denetimi DL-4'ten DL-3'e öne alınır (madde 132'yi değiştirir); yenileme yasağının kalkma yolu ve MOD-0021 işi yazılır.
135. **Çalışan sürüm 9 `84faca06`:** F-60…F-71 işlendi, ikinci incelemede. DL-1'e üç yeni küçük şart (yenileme satırına `EntityId`, partiye özgü `CorrelationId`, dağıtım belgesine canlı yasağı) kuleye iletildi. Ortak günlük süzgeci (BL-517) sorguyu zaten kesiyor; kalan açık özel durum metni ve kesme işareti (DL-2). Yeni açık karar A-19: ortak denetim kaydına alan ekleme işinin sahibi, canlıdan önce. DL-2 iş metni AC-93'e, DL-3 metni AC-94'e göre güncellenmeden dağıtılmaz. Saat tahmini 48,25–74,5.
136. **Toplantı paket eki sürüm 3 `ab566e72`: bağımsız inceleme UYGUN** (kule; dal `chore/ct/mg-ct-01`, yalnız yerel; S29–S37). Kod tahmini 38–61,5 saat, S28 ve paket işi dahil 58–95,5. Sahibe iki karar, üç dosya izni ve test paketi indirme izni soruluyor. Ek S28 kapanınca pakete işlenir; sahip ve ikinci kişi onayı bir kez, son sürüme istenir. İlk kayacaklar: S35, yanıt çubuğu, kişilerin taşınması.
137. **Zaman Çizelgesi `a5180089` ikinci onaylayanca da onaylandı** (kendi yazısı); dal onay satırı yazıldı. Koşul: bu defter ve `o11-company-time-zone.md` paketle aynı PR'da ya da önce ana dala girer. Sıradaki: MOD-0280-FU01 DL-11 (ayar alanı), MOD-0024 DL-1 ve DL-2, sonra K0. İş metni hazırlanıyor.
138. **Toplantı kararları (sahip, «önerilerine katılıyorum», 25 Aralık):** davetli kendini çıkaramaz, "katılmıyorum" der; geçmişe düzeltilen toplantıda yanıtlar sıfırlanmaz; üç dosya izni (rol ekranı sözlüğü S30, bir Zaman Çizelgesi testi S36, Görev Merkezi bekleyen davet sayacı S31); Toplantı kod klasörlerinde `npm ci --ignore-scripts`, yalnız registry.npmjs.org, kilit dosyasındaki paketler, klasör başına bir kez. Paketin son sürümü için onay ayrıca istenir; push izni değildir.
139. **Çalışan sürüm 9 `84faca06` 2. tur: KOŞULLU** (engel yok; F-72 orta, F-73 ve F-74 düşük). Düzeltiliyor.
140. **Çalışan sürüm 9 `3eea05de`: bağımsız inceleme UYGUN** (3. tur). Sahip onayı isteniyor, sonra ikinci onay. F-75 (düşük) DL-3 iş metnine girer: yarış koşusunda okuma işlem dışında yapılır.
141. **Sahip onayı (25 Aralık, «Evet, onaylıyorum»):** Çalışan paketi sürüm 9 `3eea05de`. İkinci onaya gidiyor; onay satırı yalnız onun kendi yazısıyla eklenir. Push, PR ve canlı izni değildir.
142. **Canlı veri dosyası geldi** (25 Aralık; sahibin bilgisayarında, depoya konmaz). Yalnız sayımlar: 33 şirket, **17 ülke** (plan beş ülkeye göreydi), 49 birim, 89 pozisyon (28'i taslak, 74'ü boş), 19 atama, 8 rol, 20 kullanıcı. 25 şirket birimsiz. BY ve UZ şirketleri canlıda zaten var. Dosyada olmayanlar: para birimi, şirket saat dilimi, ülke/para birimi listeleri. Tutarsızlık: rol sayfasındaki kullanıcı sayıları kullanıcı listesinden büyük; 4 atamanın kullanıcısı listede yok. Dosya "CT · Canlı Veri ve Kurum Yapısı" sohbetine devredilir. Ö-11 her ülkenin saatini destekler; tatil listesi önce 10 Ocak'ta kullanacak ülkeler için.
143. **Şirket saati iş metinleri v0.1 yazıldı** (dört metin: DL11A → M24DL1 → M24DL2 → DL11B; tahmin 6,5–10 saat, incelemesiz). Ana dal `911ed3a72` bu dala alındı; onaylı dört paketin sha'sı değişmedi. Karar: CZ-6 "kim değiştirdi" adı var olan `IUserDisplayNameResolver` ile gösterilir; `GetLegalEntityTimeSettingListHandler.cs` paketin dosya listesinde yok, tek satırlık paket düzeltmesi bir sonraki toplu onaya konur, yalnız DL11B'yi bekletir. DL11A'yı boş duran İzin kulesi yürütebilir. Web test paketi izni DL11B öncesi istenir.
144. **Canlı veri analizi (o sohbet, kod okumasıyla):** "Kod" alanı kısa kodun kendisi; 31 şirkette yeni birim/pozisyon numarası verilmez, numara vermiş iki şirketin kodu değişmez. Ataması olan dört şirket var (TR, ES, BY, UZ); 10 Ocak önerisi bunlar, pazartesi sahibe sorulur. TR-2026 ve TR-2027 takvimi yok, 10 Ocak için şart. Saat dilimi bütün aktif şirketlere girilir (madde 130 daraltılmaz), öneri tablosunu o sohbet hazırlar.
145. **Toplantı eki sürüm 4 `fc2e4278`: UYGUN** (kule). Karar: düzenleyenin saati okunamazsa davet postası yine gider, kurumun saati dilim adıyla yazılır; takvim eki kesin anı taşır. `GetMyWorkCalendarHandler.cs`: önce şirket saati (MOD-0024 DL-2), sonra S31. S28 düzeltilmiş hâli: Platform 10120 testte yeni kırmızı 0 (3 eski); son denetim sürüyor.
146. **Sahip kararı (25 Aralık): bütün şirketler sisteme girer**, dört şirketle sınırlı değil (madde 144'teki öneriyi değiştirir). Sahip önce altyapıyı, sonra kullanıcıları girer, sonra Çalışan kayıtlarına bağlanır. Kısa kodlar bütün aktif şirketlerde birimlerden önce düzeltilir (numara vermiş ikisi hariç); birim ve pozisyonlar şablonla üretilir. Toplantı izinleri (madde 138) o sohbette de sahipçe yazıldı.
147. **Çalışan sürüm 9 `3eea05de` ikinci onaylayanca da onaylandı** (kendi yazısı); dal onay satırı yazıldı. Koşullar: sürüm 8 koşulları; anahtar yenileme komutunun canlıda yapısal günlükle çalışması ayrıca sorulur; A-19'un sahibi canlıdan önce belli olur; F-75 cümlesi DL-3 iş metnine girer.
148. **Genel söz önerisi (sahip istedi, 25 Aralık):** dört modülün ve MOD-0024 eklerinin yeni sürümlerinde kod sahibin onayıyla dalda başlasın, ikinci kişi PR'da görsün; kimlik/yetki paketleri, FU06 karar 4 ve canlı hariç. Metin sahibe verildi; ikinci onaylayanın sözü gelene kadar bugünkü yol sürer.
149. **Şirket saati iş metinleri v0.1 incelendi:** üçü KOŞULLU, DL11B UYGUN DEĞİL (2 engel, 5 yüksek). Düzeltiliyor. İnceleyen, reddedilen iki aramayla örtüşen iki dar arama yaptı ve bildirdi; ayar dosyası açılmadı.
150. **Onay kaydı düzeltmesi:** `chore/ct/mg-ct-02` dalında bir onay satırının saati yerinde değiştirilmişti; dosya "yalnız ekleme" olduğu için araç o dalda hiçbir onayı geçirmiyor. Kayıtlar `chore/ct/mg-ct-03` dalında satır değiştirmeden yeniden kuruldu; içerik aynı, yalnız o satırın saati ilk yazıldığı gibi 13:28 (doğrusu 13:20). MOD-0251 `3eea05de` inceleme satırı da eksikti (kayıttaki bir satırı araç okuyamıyordu); onay satırıyla birlikte eklendi. Eski dal kullanılmaz.
151. **Onay motoru (MOD-0023-FU06) öne alınabilir:** sürüm 3 iki onaylı; 29 Aralık tarihi onayı bekliyordu. Kod yalnız Mac'teki deneme deposunda; Windows'a geçmesi için dalın GitHub'a gönderilmesi sahipten ayrıca istenecek.
152. **Genel söz geldi (ikinci onaylayanın kendi yazısı, 25 Aralık); madde 148'in yerine geçer.** MOD-0251, MOD-0357, MOD-0280-FU01, MOD-0280-FU02 ve bunların MOD-0024 eklerinin yeni sürümlerinde kod, sahibin onayıyla kendi dalında başlar; sürüm PR'da incelenir. 11 Ocak 2027'ye kadar geçerli, geri alınabilir. Sınırlar: (a) bağımsız inceleme UYGUN ve `pack_readiness` 0 ENGEL olmadan kod başlamaz; (b) **kişisel veri, şifreleme, yetki, kiracı ayrımı ya da silme kuralı değişen sürüm kod başlamadan önce yine sorulur**; (c) her yeni sürümde kısa haber: dal ve commit, sha256, farkın özeti, inceleme sonucu; (d) onay satırı notunda "genel söze dayanır; ikinci onaylayan bu sürümü henüz okumadı, PR'da inceleyecek" anlamı yazar; (e) ana dala alma izni değildir; (f) MOD-0033, MOD-0018, FU06 karar 4 ve canlı kapsam dışı; (g) önceki koşullar geçerli, anahtar yenileme komutu canlıda ayrıca yazılı kabul ister.
153. `chore/ct/mg-ct-03` dalında MOD-0251, MOD-0024 ve MOD-0280-FU01 onay denetimi geçti (HIGH, insan adımı PR'da). Şirket saati iş metinleri v0.2 yazılıyor.
154. **S28 kapandı** (kule raporu, 13:54): `cd77542f7`, dal `feature/mg/mod-0357-s28-completion` yerel; Toplantı 781/781, 10 sabotajın 10'u kırmızı, bütün Platform 10120 testte yeni kırmızı 0 (3 eski). Taban `b321fb4b6`; güncel ana dalla birleşik koşu ve F-8 mükerrer sayımı PR'dan önce kalır. İzin DL-1 koşulu kalktı.
155. **EES çakışması:** deneme deposunda MOD-0023 AT sohbeti yeniden açıldı; FU06 ile aynı iş. `e604ddb08` 14 Aralık'tan beri değişmedi. Sahibe önerildi: onay motoru kodu burada kalsın, EES orada kod yazmasın; metin verildi.
156. **Şirket saati iş metinleri v0.2 yazıldı** (bütün bulgular işlendi beyanı); ikinci bağımsız inceleme başlatıldı. Kalan CT işleri: DL11B için küçük paket düzeltmesi (kişi adı alanı), kuyruk kaydı ve keşif raporu, sahibe DL11B öncesi web test paketi izni.
157. **Çalışan DL-2 v0.8 `67826d0d` ve DL-3 v0.6 `23acb2d0` iş metinleri UYGUN** (kule; `6abb69958`, yerel, kapı koşulmadı). Kararlar: Ö-9 ayrı küçük görev, DL-2 kabulünden önce; Ö-5 yanıt alanı `timeZoneId`. **Açık iş, gerçek çalışan verisinden önce:** MOD-0286 kayıtlı görünüm aranan adı yazıyor (kule beyanı, doğrulanmadı); kanıt gelince Destek sohbetine metin verilir. DL-1 düzeltmeleri commit'li, son koşular ve ikinci denetim bekliyor.
158. **EES'in MOD-0024 işi (dört küçük düzeltme) serbest; önceki "MOD-0024 dışarıda kalsın" sözü fazla genişti, geri alındı.** Ölçüm: `WorkCenterNext/app.js`, `quick-create.js`, `Tasks/form-page.js`, `TaskRepositories.cs` 10 Ocak'a kadarki planlarımızda yok (`quick-create.js:73` ocak sonunda D8). Uzak durulacaklar metinde sayıldı; en önemlisi MOD-0024 paket dosyası: değişirse `a8cbf441` onayı düşer. MOD-0023-FU06 sınırı sürer.
159. **MOD-0286 kayıtlı görünüm bulgusu kodda doğrulandı** (`diten-datatable.js:474-494, 530-543`): arama metni görünümle birlikte sunucuya yazılıyor. Gerçek çalışan verisinden önce kapanacak; metin Destek sohbeti için sahibe verildi. **Çalışan DL-1** `f13820bdf`: HCM 299/299, mimari 261/261 (beyan); iki bağımsız denetçi çalışıyor, web testini denetçi koşacak.
160. **MOD-0286 düzeltmesini CT · Destek yürütür:** paket taslağı ve inceleme en geç 3 Ocak, kod ve ana dal 10 Ocak'tan ve ilk gerçek çalışan verisinden önce. Yol: sayfa bazında "arama metni kaydedilmesin" seçeneği; eski görünümlerdeki metin için sahip kararı orada istenecek. Çalışan listesinde seçeneğin açılması ve testi Çalışan kulesinde.
161. **Şirket saati iş metinleri v0.2 incelendi:** DL11A, M24DL1, M24DL2 UYGUN; DL11B KOŞULLU (1 yüksek: ayar okunamazsa çalışan sayaç "kapalı" görünür). Karar: okuma hatası gizlenmez, `StopTimerHandler` durdurmadan sonraki hatayı yakalar; bu dosya da DL11B'nin beklenen paket düzeltmesine girer. Küçük bulgular v0.3'te. İlk üç parça paket düzeltmesini beklemez.
162. **Şirket saati kodunun dağıtımı için ana dal kaydı gerekiyor:** `hcm-time-entry` kuyruğu `origin/main`'deki `ct-queue-registry.tsv`'de yok; kapı bu yüzden dağıtım vermez. Yol: küçük belge PR'ı (kuyruk kaydı ve dosyası, bu defter, `o11-company-time-zone.md`); ikinci onaylayanın "defter ve o11 önce ana dala girsin" koşulunu da karşılar. Sahibin PR izni istenecek. Keşif raporu yazılıyor.
163. **Sahip: «Gönder ve PR aç» (25 Aralık).** `chore/ct/mg-ct-03` @ `48ce483d0` GitHub'da. Belge PR'ı için dal `docs/hcm/time-queue-registration` hazırlandı (kuyruk kaydı, bu defter, Ö-11 belgeleri).
164. **İş metinleri v0.3 ve Zaman paketi düzeltme taslağı yazıldı.** Taslak: "kim değiştirdi" adını göstermek kişisel veridir; genel sözün istisnasına girer, ikinci onaylayana kod başlamadan önce sorulur (yalnız DL11B bekler).
165. **İzin DL-1:** denetimlerde engel yok (kule); kod sohbeti açılacak. PR öncesi birleşik koşuda `LeaveTestHost` Toplantı servislerini kaydederse `MeetingWriteAccess` kaydı ister.
166. **Çalışan DL-1 ikinci denetim, ara sonuç:** engel/yüksek yok; HCM 299/299, mimari 261/261, web 18/18, 8/8 örnek sabotaj kırmızı. Bir orta bulgu kaldı (AC-88: özet anahtarı yenilenirken kayıtta yanlış anahtar sürümü); küçük tur sürüyor, kabul edilmedi.
167. **Çalışan sonraki paket sürümü:** özeti duran, şifreli metni silinmiş alan "okunamıyor" hatası verir, yenileme kaydı atlar. Şifreleme kuralı olduğundan ikinci onaylayana önce sorulur; ilk gerçek veriden önce kapanır, DL-1'i bekletmez. **İzin DL-1 kod sohbeti** sahibin Windows'ta o sohbete yazacağı cümleyi bekliyor.
168. **Windows yük ölçümü (25 Aralık, 10 dakika):** bellek 31,7 GB'ın ortalama 23,2, en çok 24,7 GB'ı dolu; işlemci ortalama %28 (3 dakikalık, geçici). Bir ağır test derlemeyle 6,2 GB. **Yeni sınır: 3 kod sohbeti, 1 ağır test** (önce 2); ikincisi yalnız ilkinin derlemesi bitmiş ve en az 10 GB boşsa. Üç kuleye yazıldı.
169. **Toplantı paketi yeni sürüm `dfa344a1`** (kule; yerel `14bbf7f58`, hazırlık 0 ENGEL, 26 dilim): tam bağımsız inceleme sürüyor. Kişisel veri, yetki ve silme yetkisi değiştiği için genel sözün dışında; UYGUN çıkınca sahip onayı, sonra ikinci onaylayan, sonra kod. S28 kod sohbetinin yeri boş.
170. **Şirket saati keşif raporları hazır** (`docs/records/audits/2026-12/hcm-time-entry-discovery-01/`): aynı işi yapan başka dal ya da paket bulunmadı; komşular MOD-0357 S31 ve EES'in dört dosyası. Raporlardaki paket sahibi adı paketin künyesinden gelir (zaten depoda).
171. **İzin DL-1 kod sohbeti 25 Aralık 14:14'te açıldı** (sahip kuleye doğrudan yazdı). Model Opus 5.6, düzey high; plan Sonnet 5.6 high idi, kota 26 Aralık 22:00'de yenileneceği için bu parçada değiştirilmedi. Önce 0. adım (kapı), sonra kod. İlk ağır testi Çalışan DL-1 kapanış koşusunu bekler; koşu bitince İzin kulesine haber verilecek.
172. **Çalışan sürüm 10 taslağı `5445d759` UYGUN** (kule; yerel, pakete girmedi). Tek konu: şifreli metni silinmiş alan "okunamıyor" der, yenileme atlar (AC-95). Şifreleme kuralı; sahip ve ikinci onaylayan onayı MOD-0357 yeni sürümüyle birlikte tek metinde istenecek. DL-2 sürüm 9 ile başlar, AC-95 onaydan sonra eklenir. DL-1 düzeltmesi `7e414bd31`, sabotajlar koşuyor.
173. **Çalışan sürüm 10, beş konu:** kişisel veri (koruyucu yönde) ve şifreleme değişiyor; yetki, kiracı ayrımı, silme kuralı değişmiyor. Bilinen sınır (telefon, geçmiş) bütünlük özetiyle kapatılabilir, kaba 2–4 saat; sahibe seçenek olarak sunulacak. Açık soru, gerçek veriden önce: kalıcı silme/saklama kuralı pakette yok. Kulenin yerel dalı gönderilmeyecek (kullanıcı yolu, kişi adı); taslak farkla alınıp sha ile doğrulanacak.
174. **Çalışan sürüm 10 taslağı bu dala alındı**, sha256 `5445d759…` ve inceleme kaydı `a8d45450…` birebir doğrulandı; onaylı paket (sürüm 9) değişmedi.
175. **İzin DL-1 kapısı WSL'de ilk koşuda geçmedi** (ortam: openpyxl yok, `__pycache__` ağacı kirletti); kule var olan sürümleri ayrı klasöre kopyaladı, indirme yok. WSL'de kapı için: `PYTHONPATH=/home/dev/ct-tools-py PYTHONDONTWRITEBYTECODE=1`. Kapı yeniden koşuyor, kod yok.
