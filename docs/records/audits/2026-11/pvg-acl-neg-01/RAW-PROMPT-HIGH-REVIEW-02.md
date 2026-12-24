# PROMPT İNCELEME KAYDI v1

wp: WP-0230-DL12-ACL-NEG-01
prompt: WP-0230-DL12-ACL-NEG-01 v1.1
prompt-sha256: 3b4d7ae4c92279495d241dc31b0c5d3a2d9de50107f1c67ec809ffeeefad9f26
kaynak-paketi-sha256: 58be687145b8b4caab9c3e1258237b608f8b84a02255d68eb35955cf72a2ff5c
yazar: pvg-control-tower/root
inceleyen: codex/pvg_acl_neg_high_prompt_review_01

kontrol sözleşme: tamam — execution/domains/pharmacovigilance/module-packs/MOD-0230-case-intake-triage.md içindeki AC-45 v4 ile promptun RED/GREEN şartları, sekiz kusur, ortak assertion bloğu ve ayrı E2 değerlendirmesi uyumlu. İki geçici kaynak yolu ve üç mevcut test kimliği kapsamı karşılıyor.
kontrol dosyalar: tamam — docs/records/audits/2026-11/pvg-acl-neg-01/CASE-SPEC.json içindeki sekiz kaynak parçası, yerleri, özgünlükleri, aday özetleri ve beklenen assertion'ları gerçek G bloblarıyla eşleşti. docs/records/audits/2026-11/pvg-acl-neg-01/AUTHOR-INPUT-PINS.json içindeki 10 özgün dosya ve iki saklanan ikili dosya bağlı dış girdilerle eşleşti.
kontrol ct-onayı: tamam — execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv içinde birebir READY satırı mevcut. execution/approvals/approvals.tsv ile execution/approvals/reviews.tsv, SHA256 0fe3f57a…09bb9 olan rev23 paketindeki onay ve iki incelemeyi bağlıyor. docs/records/audits/2026-11/pvg-acl-neg-01/DOR.md ve prompt, normal kayıtlı PQG0 ile ayrı Root kararlarını gerektiriyor. Hazırlık kararı dış gözlemci/kayıt koduyla sınırlı. Root bu kaynağın tamamını, özetini ve vaka kapsamını inceledikten sonra ayrı ölçüm kararı verebilir.
kontrol kabul: tamam — services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Persistence/PvgPersistenceBoundaryScanTests.cs ve services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/PvgServiceApiHostTests.cs içindeki gerçek hedefler, 16 matris aşamasının filtreleri ve TRX yollarıyla eşleşti. Her RED kendi hata çıktısına ve aynı TRX için test1/known1'e, her restore güncel derleme ve tek Passed/test0/known0'a bağlı.
kontrol durma: tamam — docs/records/audits/2026-11/pvg-acl-neg-01/DOR.md ilk beklenmeyen hata, yanlış sonuç/kimlik/assertion, skip, classifier 2/3, gözlem boşluğu veya temizlik hatasında durmayı şart koşuyor. İlk ham hata ve ayrı temizlik kaydı korunuyor. Aynı kusurun örtülü tekrarı ve tamamlanmamış çiftle sonraki vakaya geçiş yasak.
kontrol risk: tamam — docs/records/audits/2026-11/pvg-acl-neg-01/F-G-BINDING.md, gerçek ürün F ile ölçüm G arasındaki 11 metadata farkını sınırlandırıyor. .github/workflows/service-tests.yml ve rev23 AC-45'teki final Unix kaynağı/checkout bağı ayrı kanıt gerektiriyor. Bu promptun çıktısı yerel Windows teknik ölçümü olacak.

bulgu: engelleyici · kapandı · B1 — v1.0'ın başarılı restore için de çalışma zamanı yığını istemesi v1.1 satır 170 ve rapor biçiminde giderilmiş. Her iki derlemede RAW checksum, gerçek PE kimliği, eşleşen portable PDB ve belge checksum'ı, statik kaynak/IL haritası ve test DLL yolu korunuyor. Dinamik ErrorInfo/stack yalnız amaçlanan RED için isteniyor. Başarılı restore, tam özgün RAW kaynak, yeni derleme, doğru test deposu ve isimli Passed TRX/test0/known0/temizlik ile doğrulanıyor. Kural, başarılı A/B/C için yapay hata veya araç eklemeyi önlüyor. C'nin kendi içinde sınadığı AI 1→0 istisnası ve derlenmiş kaynağa bağı korunuyor. Kararı önceki görüşten bağımsız olarak yeni prompt, AC-45, gerçek C kaynağı ve tam TRX kayıtlarıyla doğruladım. Yeni açık bulgu yok.

kritik-açık: 0
engelleyici-açık: 0
karar: UYGUN

## Paket ve kaynak kimliği

Tek inceleme girdisi ACL-NEG-HIGH-REVIEW-BUNDLE-02.zip, 4.925.026 bayt, 69 benzersiz üye, SHA256 b20dc8e32d025fb70be12a1ef3c3f67e2ad93f361e9e750b9a2e612275b3cf25. Kendi özetini dışarıda tutan manifestin 68 üye kaydını boyut ve SHA256 üzerinden doğruladım. 39 kaynağın Git blob kimliklerini dosya baytlarından, üretim kaynak paketi özetini sıralı yol ve blob kimliklerinden yeniden hesapladım. 26 dış girdiyi manifestle karşılaştırdım. Önceki inceleme ve Root'un B1 kararı da bu yeni arşivde yer alıyor. 18 JSON üyesinin tam yapılarını işledim.

F = c97efc9b3683f90dfa09650f9be875deb9b26cfc. G = c7d550e0d70c790dec042a941f66d596200f302c. Kayıtlarda doğrudan ebeveyn F, ağaç kimlikleri farklı. Girdilerde 11 metadata farkı, kalan 27.149 benzersiz kayıt, 321 karar dosyası (302 Markdown), iki ayrı 59'ar dosyalık yapılandırma seçimi ve 149 proje kaynak dosyası var. İki bağımsız scratch listesinin her birindeki 8 × 546 yol, boyut ve kaynak özeti ana F/G kaydıyla eşleşti. Sekiz çalışma alanında seçici 27.156 dosya/4.680 alt dizin sayıyor. Tam envanterde beş ilave TRX ve kök dizinle 27.161 dosya/4.681 dizin var. Matrisin sekiz ayrı çalışma alanı, dal ve özel çıktı yolu ile 16 ayrı TRX yolu çapraz kontrol edildi.

F'nin hedef TRX'i bir Passed, tam TRX'i 456 farklı Passed içeriyor. Hazırlık arşivindeki 456 kimlik tam kümeyle, 35 referans testi de aynı sonuçlardaki alt kümeyle birebir eşleşti. İki TRX'te de StackTrace yok. F/G girdi eşliği bu F çalışmasının kullanılmasını destekliyor. G üzerinde yeni bir tam koşu kaydı bulunmuyor. Önceki yazar indeksinin 81 yolundan iki TRX doğrudan bu pakette bulunuyor. Geri kalan 79 özgün dosyanın baytları için bu inceleme yalnız paketlenmiş indeks ve önceki ölçüm kayıtlarını okuyabildi.

## Sekiz vaka ve ölçüm sınırları

| Vaka | Kaynak satırı | Mevcut testte beklenen ilk hata |
|---|---|---|
| NEG01 | Harness 216 | A 207, Windows argümanı |
| NEG02 | Harness 218 | A 208, Unix argümanı |
| NEG03 | Harness 51 | B 243, göreli ikili yol |
| NEG04 | Harness 62 | B 233, açık 27017 |
| NEG05 | HostTests 1899 | C 1900, gerçek dizin erişim reddi |
| NEG06 | HostTests 2296 | C 1901, tarayıcının aynı dizinde erişim reddi |
| NEG07 | HostTests 1911 | C 2007, gerçek geri okuma çiftinde RawAcl |
| NEG08 | HostTests 1911 | C 2010–2013, gerçek geri okuma çiftinde ControlFlags |

Bunlar G'deki yerlerdir. Her RED kendi taze derlemesindeki assertion konumuna bağlanır. A ve B mevcut saf harness testleridir. C özel ACL fixture'ını kullanır. Vaka 7/8 gerçek geri okumanın bellek içi temsilini hedefler. Gerçek çift aynı fiziksel DACL/ControlFlags bloğundan dört sentetik vektörden önce geçer. Yalnız AI 0→1 farkına izin verilir. Sentetik 1→0 için işaret, istisna, yöntem, IL ve eşleşen PDB/kaynak doğrulaması gerekir. Finally içinde amaçlanan RED, kendisinden önceki try gövdesinin geçtiğini ispatlamaz.

Her vaka tek kusur ve tek yazıcı ile sıralı yürütülür. İlk dört vakada fixture/Mongo beklentisi 0/0. Son dördünde fixture için oluşturulma, silinme ve son yokluk pozitif kayda bağlanır, Mongo beklentisi sıfırdır. Her iki aşamada gözlemci test çocuğundan önce hazır olmalı. Süreç kimliği, başlangıç, üst süreç, dinleyici, kapanış ve gözlemci kaynaklarının bırakılması ayrı olgulardır. Kayıp olay veya gözlem boşluğu durma koşuludur. Pasif örnekleme, iki örnek arasında kalabilecek her olası kısa sürecin yokluğunu mutlak olarak kanıtlayamaz.

Literal sekiz matris kaydındaki restore/derleme/test/sınıflandırıcı dizileri, tek parça logger argümanı, çalışma dizini ve ortama özel değişiklikler karşılaştırıldı. Çocuk ortamı için 21 Git yapılandırma değişkeni, 10 anahtar ve korunan GIT_PAGER, bağlı ön kontrol kaydında yer alıyor. Çevrimdışı önbellek için 7.578 dosyanın içerik manifesti ve gerçek profiller şart. Derleme/çalışma başlangıcı veya temizliğinde sapma olduğunda görev durur.

## Kararın kapsamı

UYGUN, yukarıdaki özete sahip v1.1 promptu hakkındaki bağımsız görüştür. Kayıtlı kapı sonucu, hazırlık ve ölçüm GO'ları, 8 RED/8 restore-GREEN sonucu, bağımsız E2, final Unix CI, üretici ve operasyonel E4 ayrı karar ve kanıt gerektirir. İnceleme arşiv üyelerinin veri olarak okunmasıyla yapıldı.

İstenen inceleme modeli/effort: gpt-6.2-astra / high
Fiilî araç: Codex
Fiilî model/effort: unknown / unknown (çalışma zamanı metadatası bağımsız olarak ölçülemedi)
