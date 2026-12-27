# PVG-M1-05 · MOD-0232 MedDRA Coding — sahip karar taslağı

**Durum: öneri / Ali’nin yanıtı ve ilgili sahip teyitleri bekleniyor.** D1–D4 yalnız bu belgenin karar etiketleridir; yeni modül kimliği değildir. Önerilen repo yeri: `docs/roadmap/plans/pvg-owner-decisions-2026-12-21/`. Gelecek kararları anlattığı için roadmap seçilmiştir; onaylanmış karar kaydı değildir. Bu çalışma paket onayı, owner künyesi değişikliği, kod, sözlük alımı/içe aktarımı veya operasyon izni vermez.

## Okunan kaynaklar ve ölçüm sınırı

Repo incelemesi main `5e0fa0f0af764cd2d38f29028dc91d3b3e48d2e9` nesnelerine sabittir; frozen CT `7b53574c449e0b8c031df1e0d4749b1b0e9f18cd` kuyruğu ayrıca okunmuştur. Aşağıdaki R kimliklerinin tam path, commit, blob, SHA-256 ve satırları eşlik eden `M1-05-SOURCES.json` içindedir. Çalışma ağacındaki dosya bu nesnelerin yerine kaynak sayılmamıştır.

- **R1–R3:** mevcut MOD-0232 pack (1–35, 186–278), PVG domain-config (271–328), PVG’ye ait tam slug’lı DCP-004 (274–299, 358–365, 410–414, 552–565). Pack `ready-for-dev`, `owner: TBD`; yalnız operasyonel olmayan sınıf kütüphanesi sözleşme/test kapısı açıktır. Operasyon kapısı kapalıdır. Aynı DCP-004 numarasını taşıyan diğer dosyalar PVG otoritesi sayılmamıştır.
- **R4:** 2026-08-09 tarihli OD-5 (117–151) ve OD-7 (194–218). MSSO kaynak tercihi, değişmez snapshot, açık sürüm bağı, eklemeli recode ve lisans kapsamındaki kiracılar ilk kez burada önerilmiyor: mevcut karardır. MOD-0232 için buy/partner eğilimi de korunur. Eski kayıttaki 29.0/current ve draft ifadeleri tarihli bağlamdır; sonraki pack’in sınırlı build/test durumunu geri almaz.
- **R5–R6/R11:** keşif kaydı 45–64 ve main/CT kuyruk satırı 6. 20 Ekim 2026 sahip kararıyla MOD-0231/0232 paket sahibi **AT rol etiketi** olarak atanmıştır; kuyruk bunu taşır. Pack künyesinin TBD kalması, onay satırı gerektiren ayrı güncellemenin henüz yapılmadığını gösterir; geçmiş atamanın yokluğu değildir. AT herhangi bir kişiye eşlenmemiştir.
- **R7–R9:** mevcut domain/application sözleşmeleri ve in-memory servis okundu. Açık dictionary/CODESET sürüm referansı, governance bayrağı, MOD-0231 kaynak/lifecycle referansı, tenant/actor/permission/field/audit-intent guard’ları vardır. Bunlar gerçek lisans doğrulama, sözlük yükleyici, kalıcı denetim veya onaylı klinik iş akışı teslimatı kanıtı değildir. In-memory önerilen terimi günceller; geçmişi koruyan operasyonel recode sistemi olduğu sonucu çıkarılmaz. Testler bu çalışmada koşulmadı.
- **R10:** Blueprint master 8.8, `Blueprint_Data` satır 233 (A/F/G/Q: MOD-0232 / MedDRA Coding / W-4 / Buy/Partner; L/M/V: CODESET, dictionary-version ve coded-term SoR). Git bytes üstünde stdlib XML okumasıdır. Yeni aday/mükerrer kimlik önerilmiyor; MOD-0231 upstream, MOD-0234 downstream ve CODESET bağımlılıktır. Tek ilk kapsam: mevcut MOD-0232 için lisans ve sürüm yönetişimi kararlarını somutlaştırmak.

**Kısmi inceleme:** CT’nin ilk üç keşif sorgusundaki openpyxl/exit 2 engeli, mevcut bundled Python + openpyxl 3.1.5 ile kurulum yapılmadan giderildi. CT’nin tek yeniden koşusunda üç rapor kendi içinde “çıkış 3 / inceleme gerekli” bildirdi; kabuk aracı exit 1 gösterdiğinden bunlar eşitlenmedi. CT aktarımına göre MedDRA sonucu blueprint 1 / registry 1 / pack 1 / task 2 ve mevcut MOD-0232’dir; 686 satır, 643 referanslı raporun bildirilen SHA-256 değeri `421edd95c6d406c4b65c121a123c37e6166a7fcf28663d1c4115f68e5d730943` olarak alınmıştır. Bu yazar rapor bytes’ını bağımsız doğrulamadı; UI’da ayrıntılı referans çıktısı kesildiği için tüm referanslar okunmuş sayılmaz. Eski dalların karışık durum künyeleri güncel main izni sayılmadı; kanonik main pack ayrıca doğrudan okundu. Blueprint satırının doğrudan ölçümü geçerlidir; geniş referans incelemesi kısmi kalır. Fiilî model ve effort: **unknown / unmeasured**. Lisans sözleşmesi/abonelik durumu, ücret, müşteri uygunluğu ve çalışan import ölçülmedi.

## D1 — lisans sahibi ve izin verilen kullanım

**Tek öneri:** OD-5’in MSSO kaynak kararını koruyarak NY/Hukuk hesap verebilirliğinde kuruluş ve kiracı bazında lisans uygunluk dosyası tamamlanmalı; üretim kullanımından önce MSSO’dan yazılı teyit ve imzalı sözleşme kanıtı alınmalıdır. Üretici/SaaS sağlayıcısının system-developer lisansı müşterinin üretim lisansı yerine sayılmamalıdır. Hukuk matrisi; sağlayıcı, sponsor/CRO, her kiracının tüzel kuruluşu, kullanılan dataset/sürüm/dil ve izinli saklama, arama, gösterim, export, cache ve yedekleme kapsamını eşlemelidir. Yenileme/sona erme sırasında erişim ve yasal arşiv/geri yükleme işlemi ayrıca karara bağlanmalıdır; bu belge yıl cinsinden saklama süresi koymaz.

**Gerekçe / ölçülen dış dayanak:** system-developer türü test kullanımı içindir. MSSO’nun 20 Mayıs 2026 paylaşım açıklaması yıllık yenileme, abonelik sona erince ortamdan kaldırma ve kuruluşlar arası paylaşım sınırlarını anlatır; EDC-vendor istisnası otomatik SaaS üretim izni olarak yorumlanamaz. Hangi senaryonun Diten’e uyduğu Hukuk/MSSO teyidine bağlıdır. [MSSO abonelik türleri](https://www.meddra.org/subscription/subscription-form), [MSSO paylaşım açıklaması](https://files.meddra.org/www/Website%20Files/Welcome%20Pages/001418%20Statement%20on%20MedDRA%20Data%20Sharing.pdf).

**SAP/Oracle karşılığı:** Oracle’ın sözlük yükleme özelliği lisans uygunluğu kanıtı değildir; SAP için de bu incelemede lisans eşdeğeri doğrulanmadı. Bu karar ürün karşılaştırmasından değil MSSO şartlarının teyidinden çıkar.

**Karar veren / bağımlılık:** Ali iş yönünü teyit eder; mevcut NY/Hukuk sorumluluğu ve MSSO lisans uygunluğu esastır. Lisans türü, tüzel kapsam, izin matrisi ve sona erme prosedürü **TBD / onay bekliyor**.

**Ali’ye soru:** “NY/Hukuk’un MSSO’dan kuruluş + kiracı üretim kullanım kapsamını yazılı teyit ettirmesi ve bu kanıt olmadan operasyon kapısının kapalı kalması önerisini kabul ediyor musunuz?”

## D2 — içe aktarma yürütücüsü ve sorumluluk ayrımı

**Tek öneri:** AT paket koordinasyonunu sürdürsün; PVG teknik uygulama/operasyon rolü içe aktarmayı yürütsün; PVG-QPPV veya açıkça yetkilendirdiği klinik sahip ve QA içeriğin kullanım/aktivasyon kabulünü versin; NY/Hukuk lisans hesabını taşısın. Teknik yürütücü kendi yüklediği sürümü tek başına üretime açmamalıdır. Rol kişileri, yedekleri ve yetki devri Ali tarafından ayrıca adlandırılmalıdır; AT’nin teknik veya klinik kişi olduğu varsayılmıyor.

Gelecek onaylı iş paketindeki import kanıtı; yetkili orijinal kaynak, abonelik kanıtı referansı, sürüm/dil/güncelleme kimliği, dosya SHA-256, kontrollü loader yapılandırması, bütünlük/hiyerarşi ve reddetme kontrolleri, güvenli audit/correlation ve başarısız yüklemede aktivasyon olmamasını kapsamalıdır. Lisanslı terim/kod/hiyerarşi kaynak, fixture, seed, belge veya log’a eklenmez. Bunlar yürütülmüş kontroller değil, kabul önerisidir.

**Gerekçe / ürün karşılığı:** Oracle Argus Safety 2026.1.01 Dictionary Loader yerel sözlük ZIP’inden sürümü türetir ve yükleme sonucu/log üretir. Kaynak dosya ile sürüm eşleşmesinin kontrol edilmesine somut örnektir; Diten için Oracle kurulumu veya satın alma kararı değildir. [Oracle Dictionary Loader](https://docs.oracle.com/en/industries/life-sciences/argus-safety/2026.1.01/aadmn/load-meddra-or-meddra-j-dictionary-argus-console.html). SAP Phrase Management aktif/pasif kütüphane ve import ayrımı **genel kontrol analojisidir**; doğrudan SAP MedDRA/PV eşdeğeri doğrulanmadı. [SAP Phrase Management](https://help.sap.com/docs/SAP_S4HANA_ON-PREMISE/ff6d35a34fbe4bea99e4ac41b0d5db03/2302ba53422bb54ce10000000a174cb4.html).

**Karar veren / bağımlılık:** Ali rol/delegasyonu; PVG-QPPV ve QA kabul ölçütlerini; teknik sahip uygulanabilirliği teyit eder. D1, CODESET sözleşmesi, lisanslı güvenli ortam ve ayrı onaylı import iş paketi bağımlılıktır. Teknik yürütücü, QA ve QPPV delegesi **TBD**.

**Ali’ye soru:** “AT koordinasyonu, PVG teknik rolünün import yürütmesi, QPPV/klinik delege + QA’nın aktivasyon kabulü ve NY/Hukuk’un lisans hesabı ayrımını kabul ediyor musunuz; bu üç yürütme/kabul rolünü kimler üstlensin?”

## D3 — değişmez sürüm, aktivasyon ve recode

**Tek öneri:** OD-5’in değişmez, açık sürümlü snapshot kuralını; aday yükleme → teknik doğrulama → QA + QPPV/klinik delege kabulü → yetkili kiracı için aktivasyon şeklinde somutlaştırın. Sürüm/dil yanında kaynak dosya özeti ve güncelleme kimliği tutulsun. Yeni yayın otomatik üretim aktivasyonu değildir. Her eski case/assignment özgün sürüm bağını korusun; yeniden kodlama ayrıca gerekçeli, kapsamı belirli, ön izleme/diff’i incelenmiş, onaylı ve eklemeli kayıt olsun. Rollback aktif sürüm işaretini önceki onaylı ve lisansça hâlâ kullanılabilir snapshot’a döndürsün; yapılmış klinik kararlar silinmesin/üzerine yazılmasın. Başarısız geri dönüş erişimi kapatsın ve istisna incelemesine gitsin. Eski sözlük saklama/okuma hakkı D1’e bağlıdır; “immutable” lisans süresiz saklamaya hak vermez.

**Gerekçe / ölçülen dış dayanak:** MSSO resmî arama özeti 29.1/Eylül 2026’yı ve 17 Eylül tarihli güncellenmiş İngilizce paket duyurusunu gösterdi; bu, yalnız sürüm numarasının dosya kimliğini her durumda anlatmadığına dayalı öneridir. “En son küresel sürüm” veya Diten’in seçilmiş üretim sürümü ölçülmedi. [MSSO sürüm belgeleri](https://www.meddra.org/how-to-use/support-documentation/english?current=true), [29.1 İngilizce güncelleme duyurusu](https://www.meddra.org/news-and-events/news/updated-version-meddra-291-english-now-available).

**SAP/Oracle karşılığı:** Oracle recode’da view-only ve update çalıştırma loglarını ayırır; update bakım moduna, bakım modu global admin yetkisine bağlıdır. QA/QPPV çift kabulü **Diten önerisidir**, Oracle belgesinde böyle bir klinik onay zinciri ölçülmedi. [Oracle recode kontrolleri](https://docs.oracle.com/en/industries/life-sciences/argus-safety/2026.1.01/aeoas/self-service-dictionary-management-updates.html). SAP’nin değişiklik geçerliliği/kayıtları genel analojidir; klinik recode eşdeğerliği değildir (D2’deki SAP kaynağı).

**Karar veren / bağımlılık:** PVG-QPPV/klinik delege + QA klinik geçişi, teknik sahip uygulanabilirliği, NY/Hukuk eski/yeni kullanım hakkını teyit eder; Ali iş politikasını kabul eder. CODESET version/validation arayüzü, MOD-0231 source-term/lifecycle, audit/evidence/workflow ve MOD-0234 tüketim sözleşmeleri açık bağımlılıktır. Hedef sürüm/dil, geçiş tarihi, etkilenecek case kapsamı, kabul eşiği ve rollback yetkilileri **TBD**; düzenleyici takvim veya otomatik toplu recode uydurulmadı.

**Ali’ye soru:** “QA + QPPV kabulüyle kontrollü aktivasyon, eski case sürümlerinin korunması ve ayrı onaylı eklemeli recode politikasını kabul ediyor musunuz?”

## D4 — AT geçmiş atamasının devamı ve paket sahibi kaydı

**Tek öneri:** 20 Ekim kararındaki AT rolünün paket sahibi olarak devamını Ali’ye teyit ettirin; klinik iş sahipliğini PVG-QPPV/delegesine açıkça ayırın. Sonrasında yalnız ayrı onaylı governance adımında pack künyesindeki TBD → AT uyumu ve gereken `pack_approval.py` onay satırı ele alınsın. Bu taslak pack’i veya kuyruğu değiştirmez.

**Gerekçe / SAP–Oracle sınırı:** sahiplik tercihi R5:59 ve R6/R11:6’daki Diten karar devamlılığına dayanır. SAP/Oracle ürün yönetici rollerinden AT adlı insan veya Diten paketsahibi sonucu çıkarılamaz. Oracle’ın global admin rolü teknik yetkidir; QPPV veya Diten iş sahibi ataması değildir.

**Karar veren / bağımlılık:** Ali geçmiş AT rolünün devamını ve PVG-QPPV delegasyonunu teyit eder; AT’nin kabulü ve pack governance onayı ayrı önkoşuldur. Kişi eşlemesi ve delegasyon **TBD**.

**Ali’ye soru:** “20 Ekim’de atanmış AT rolü MOD-0232 paket sahibi olarak devam etsin mi; klinik iş sahipliğini PVG-QPPV’ye veya adlandıracağınız yetkili delegeye vermeyi teyit ediyor musunuz?”

## Yanıt ve kapanış sınırı

Kısa yanıt biçimi: `D1 kabul/değiştir; D2 kabul/değiştir + teknik/QA/klinik rol sahipleri; D3 kabul/değiştir; D4 AT devam/alternatif + QPPV delegasyonu`. Hiçbir yanıt verilmiş sayılmamıştır. D1–D4 kabul edilse bile MSSO/Hukuk teyidi, teknik/klinik kabul ölçümleri, güncel keşif kanıtı, CODESET ve diğer bağımlı sözleşmeler ile ayrı paket/operasyon kapıları kapanmadan operasyon açılmaz. MOD-0231 ve operasyon karar taslakları sonraki işlerdir.

Web erişim tarihi **2026-12-21 UTC**. MSSO HTML ve SAP tam sayfa açılımları metin vermedi; ilgili içerik resmî alan adı arama özetinden, MSSO paylaşım PDF’i ve Oracle sayfaları okunabilir birincil metinden ölçüldü. Tam imzalı lisans metni görülmedi. Ayrıntılı erişim sınırları W1–W8 manifestinde kayıtlıdır; hiçbir sözlük verisi veya özel örnek indirilmedi.
